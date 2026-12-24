using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Misc.ME3Tweaks;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Packages.NetIndexing;

namespace ProjectMilanCore.NetIndexing
{
    /// <summary>
    /// A vanilla LE3 linker, with one canonical net index per object
    /// </summary>
    public sealed class VanillaLinkerInfo
    {
        private readonly byte[] _payload;
        private readonly int _objectOffset;
        private readonly int _objectLength;
        private readonly int _objectCount;
        private readonly Lazy<Dictionary<string, int>> _objects;

        internal VanillaLinkerInfo(string name, int maxNetIndex, int maxDeclaredCount, IReadOnlyList<(Guid Guid, int Count, DeclarationSource Source)> declarations, bool hasObjectMap, byte[] payload, int objectOffset, int objectLength, int objectCount)
        {
            Name = name;
            MaxNetIndex = maxNetIndex;
            MaxDeclaredCount = maxDeclaredCount;
            Declarations = declarations;
            HasObjectMap = hasObjectMap;
            _payload = payload;
            _objectOffset = objectOffset;
            _objectLength = objectLength;
            _objectCount = objectCount;
            _objects = new Lazy<Dictionary<string, int>>(ReadObjects, LazyThreadSafetyMode.ExecutionAndPublication);
        }

        public string Name { get; }

        /// <summary>
        /// Highest canonical net index, or -1
        /// </summary>
        public int MaxNetIndex { get; }

        /// <summary>
        /// Largest vanilla declared count, or -1
        /// </summary>
        public int MaxDeclaredCount { get; }

        /// <summary>
        /// Distinct vanilla declarations of this linker
        /// </summary>
        public IReadOnlyList<(Guid Guid, int Count, DeclarationSource Source)> Declarations { get; }

        /// <summary>
        /// True if the object map is stored (linker is a forced export somewhere)
        /// </summary>
        public bool HasObjectMap { get; }

        /// <summary>
        /// Number of objects in the stored map
        /// </summary>
        public int ObjectCount => _objectCount;

        /// <summary>
        /// Canonical net index of a linker-qualified key. -1 if vanilla never numbers it.
        /// </summary>
        public bool TryGetNetIndex(string key, out int netIndex)
        {
            if (!HasObjectMap)
            {
                netIndex = -1;
                return false;
            }

            return _objects.Value.TryGetValue(key, out netIndex);
        }

        /// <summary>
        /// Every key and canonical net index in the stored map
        /// </summary>
        public IEnumerable<KeyValuePair<string, int>> Objects => HasObjectMap ? _objects.Value : [];

        private Dictionary<string, int> ReadObjects()
        {
            var map = new Dictionary<string, int>(_objectCount, StringComparer.OrdinalIgnoreCase);
            if (_objectCount == 0)
            {
                return map;
            }

            using var reader = new BinaryReader(new MemoryStream(_payload, _objectOffset, _objectLength, writable: false), Encoding.UTF8);
            string previous = "";
            for (int i = 0; i < _objectCount; i++)
            {
                int shared = reader.Read7BitEncodedInt();
                string key = string.Concat(previous.AsSpan(0, shared), reader.ReadString());
                map[key] = reader.Read7BitEncodedInt() - 1; // Stored +1
                previous = key;
            }

            return map;
        }
    }

    /// <summary>
    /// Canonical vanilla LE3 net indexes (VanillaNetIndex.bin), from --build-vanilla-netindex-cache
    /// </summary>
    public sealed class VanillaNetIndexCache
    {
        public static ReadOnlySpan<byte> Magic => "LMNI"u8;

        /// <summary>
        /// Bump when the encoding changes
        /// </summary>
        public const int FORMAT_VERSION = 2;

        /// <summary>
        /// Bump when the builder's resolution rules change
        /// </summary>
        public const int RULES_VERSION = 2;

        public const string FileName = "VanillaNetIndex.bin";
        public const string OverridesFileName = "VanillaNetIndexOverrides.txt";
        public const string RegenerateHint = "Regenerate it with --build-vanilla-netindex-cache.";

        public static string CachePath => Path.Combine(MilanShared.PipelineRoot, "Finalize", FileName);

        private static readonly Lazy<VanillaNetIndexCache> _shared = new(Load, LazyThreadSafetyMode.ExecutionAndPublication);

        /// <summary>
        /// The cache, loaded once per process
        /// </summary>
        public static VanillaNetIndexCache Shared => _shared.Value;

        private readonly Dictionary<string, VanillaLinkerInfo> _linkers;
        private readonly HashSet<string> _localizedLinkers;
        private readonly HashSet<string> _localizationFileLinkers;

        private VanillaNetIndexCache(Dictionary<string, VanillaLinkerInfo> linkers, HashSet<string> localizedLinkers,
            HashSet<string> localizationFileLinkers, IReadOnlyList<(string Linker, string Key, int NetIndex)> overrides)
        {
            _linkers = linkers;
            _localizedLinkers = localizedLinkers;
            _localizationFileLinkers = localizationFileLinkers;
            Overrides = overrides;
        }

        public int SourceFileCount { get; private init; }

        /// <summary>
        /// True if generated from the LE3 backup
        /// </summary>
        public bool SourceWasBackup { get; private init; }

        /// <summary>
        /// Every non-localized linker
        /// </summary>
        public IReadOnlyCollection<string> LinkerNames => _linkers.Keys;

        /// <summary>
        /// Objects whose canonical index differs from some vanilla file's, sorted by linker then key
        /// </summary>
        public IReadOnlyList<(string Linker, string Key, int NetIndex)> Overrides { get; }

        public bool TryGetLinker(string linker, out VanillaLinkerInfo info) => _linkers.TryGetValue(linker, out info!);

        /// <summary>
        /// True if the linker has a LocalizedResource object. Server-side only
        /// </summary>
        public bool IsLocalizedLinker(string linker) => _localizedLinkers.Contains(linker);

        public IReadOnlyCollection<string> LocalizedLinkers => _localizedLinkers;

        /// <summary>
        /// True for a localization file's own linker, count 0
        /// </summary>
        public bool IsLocalizationFileLinker(string linker) => _localizationFileLinkers.Contains(linker);

        /// <summary>
        /// Loads the cache. Throws if missing, outdated, or the LE3 file set changed.
        /// </summary>
        public static VanillaNetIndexCache Load()
        {
            string path = CachePath;
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"The vanilla net index cache {path} does not exist. {RegenerateHint}", path);
            }

            byte[] file = File.ReadAllBytes(path);
            using var stream = new MemoryStream(file, writable: false);
            using var reader = new BinaryReader(stream, Encoding.UTF8);

            if (file.Length < Magic.Length || !reader.ReadBytes(Magic.Length).AsSpan().SequenceEqual(Magic))
            {
                throw new InvalidDataException($"{path} is not a vanilla net index cache. {RegenerateHint}");
            }

            int format = reader.ReadInt32();
            if (format != FORMAT_VERSION)
            {
                throw new InvalidDataException($"{path} has format version {format}, but this build reads {FORMAT_VERSION}. {RegenerateHint}");
            }

            int rules = reader.ReadInt32();
            if (rules != RULES_VERSION)
            {
                throw new InvalidDataException($"{path} was resolved with rules version {rules}, but this build uses {RULES_VERSION}. {RegenerateHint}");
            }

            byte[] fingerprint = reader.ReadBytes(32);
            int fileCount = reader.ReadInt32();
            bool wasBackup = reader.ReadByte() == 1;
            int payloadLength = reader.ReadInt32();

            var source = ResolveSource();
            byte[] current = ComputeFingerprint(source.Files);
            if (!fingerprint.AsSpan().SequenceEqual(current))
            {
                throw new InvalidDataException(
                    $"{path} was generated from {fileCount} LE3 packages ({(wasBackup ? "backup" : "live install")}), but the LE3 source at {source.Root} " +
                    $"({(source.IsBackup ? "backup" : "live install")}) has {source.Files.Count} packages with different paths or sizes. {RegenerateHint}");
            }

            byte[] payload = new byte[payloadLength];
            using (var brotli = new BrotliStream(new MemoryStream(file, (int)stream.Position, file.Length - (int)stream.Position, writable: false), CompressionMode.Decompress))
            {
                brotli.ReadExactly(payload);
            }

            return Parse(payload, fileCount, wasBackup);
        }

        private static VanillaNetIndexCache Parse(byte[] payload, int fileCount, bool wasBackup)
        {
            using var reader = new BinaryReader(new MemoryStream(payload, writable: false), Encoding.UTF8);

            int linkerCount = reader.Read7BitEncodedInt();
            var names = new string[linkerCount];
            for (int i = 0; i < linkerCount; i++)
            {
                names[i] = reader.ReadString();
            }

            var records = new (int MaxNet, int MaxDeclared, (Guid, int, DeclarationSource)[] Declarations, bool HasMap, int ObjectCount, int ObjectLength)[linkerCount];
            for (int i = 0; i < linkerCount; i++)
            {
                int maxNet = reader.Read7BitEncodedInt() - 1;
                int maxDeclared = reader.Read7BitEncodedInt() - 1;
                var declarations = new (Guid, int, DeclarationSource)[reader.Read7BitEncodedInt()];
                for (int d = 0; d < declarations.Length; d++)
                {
                    var guid = new Guid(reader.ReadBytes(16));
                    int count = reader.Read7BitEncodedInt() - 1;
                    declarations[d] = (guid, count, (DeclarationSource)reader.ReadByte());
                }

                bool hasMap = reader.ReadBoolean();
                int objectCount = 0, objectLength = 0;
                if (hasMap)
                {
                    objectCount = reader.Read7BitEncodedInt();
                    objectLength = reader.Read7BitEncodedInt();
                }

                records[i] = (maxNet, maxDeclared, declarations, hasMap, objectCount, objectLength);
            }

            var localized = ReadNameSet(reader);
            var localizationFiles = ReadNameSet(reader);

            var overrides = new (string Linker, string Key, int NetIndex)[reader.Read7BitEncodedInt()];
            string previousLinker = "", previousKey = "";
            for (int i = 0; i < overrides.Length; i++)
            {
                string linker = names[reader.Read7BitEncodedInt()];
                if (!ReferenceEquals(linker, previousLinker))
                {
                    previousKey = "";
                }
                int shared = reader.Read7BitEncodedInt();
                string key = string.Concat(previousKey.AsSpan(0, shared), reader.ReadString());
                overrides[i] = (linker, key, reader.Read7BitEncodedInt());
                previousLinker = linker;
                previousKey = key;
            }

            // Object blocks follow, in linker order
            int offset = (int)reader.BaseStream.Position;
            var linkers = new Dictionary<string, VanillaLinkerInfo>(linkerCount, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < linkerCount; i++)
            {
                var r = records[i];
                linkers[names[i]] = new VanillaLinkerInfo(names[i], r.MaxNet, r.MaxDeclared, r.Declarations, r.HasMap, payload, offset, r.ObjectLength, r.ObjectCount);
                offset += r.ObjectLength;
            }

            return new VanillaNetIndexCache(linkers, localized, localizationFiles, overrides)
            {
                SourceFileCount = fileCount,
                SourceWasBackup = wasBackup
            };
        }

        private static HashSet<string> ReadNameSet(BinaryReader reader)
        {
            int count = reader.Read7BitEncodedInt();
            var set = new HashSet<string>(count, StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < count; i++)
            {
                set.Add(reader.ReadString());
            }
            return set;
        }

        public readonly record struct VanillaSourceFile(string RelativePath, string FullPath, long Size);

        public sealed record VanillaSource(string Root, bool IsBackup, IReadOnlyList<VanillaSourceFile> Files);

        /// <summary>
        /// The LE3 files the game loads, from the backup if there is one
        /// </summary>
        public static VanillaSource ResolveSource()
        {
            string? backup = ME3TweaksBackups.GetGameBackupPath(MEGame.LE3);
            bool isBackup = backup != null && Directory.Exists(backup);
            string? root = isBackup ? backup : LE3Directory.DefaultGamePath;
            if (string.IsNullOrEmpty(root) || !Directory.Exists(root))
            {
                throw new DirectoryNotFoundException("Could not find an LE3 backup or install to read the vanilla package set from.");
            }

            var files = MELoadedFiles.GetFilesLoadedInGame(MEGame.LE3, forceReload: true, gameRootOverride: root, includeModDLC: false)
                .Values
                .Where(p => Path.GetExtension(p).ToLowerInvariant() is ".pcc" or ".upk")
                .Select(p => new VanillaSourceFile(Path.GetRelativePath(root, p), p, new FileInfo(p).Length))
                .OrderBy(f => f.RelativePath, StringComparer.OrdinalIgnoreCase)
                .ToList();
            return new VanillaSource(root, isBackup, files);
        }

        /// <summary>
        /// SHA-256 of each file's relative path and size
        /// </summary>
        public static byte[] ComputeFingerprint(IReadOnlyList<VanillaSourceFile> files)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach (string line in files
                         .Select(f => $"{f.RelativePath.Replace('\\', '/').ToLowerInvariant()}|{f.Size}\n")
                         .Order(StringComparer.Ordinal))
            {
                hash.AppendData(Encoding.UTF8.GetBytes(line));
            }

            return hash.GetHashAndReset();
        }
    }
}
