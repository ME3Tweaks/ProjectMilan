using System.IO.Compression;
using System.Text;
using ProjectMilanCore.NetIndexing;
using static ProjectMilanCore.NetIndexing.VanillaNetIndexCache;

namespace ProjectMilan.Pipelines.Finalize
{
    /// <summary>
    /// Writes VanillaNetIndex.bin. Deterministic output.
    /// </summary>
    internal static class VanillaNetIndexCacheWriter
    {
        internal static byte[] Serialize(VanillaNetIndexResolution resolution, VanillaSource source)
        {
            byte[] payload = SerializePayload(resolution);

            using var output = new MemoryStream();
            using (var writer = new BinaryWriter(output, Encoding.UTF8, leaveOpen: true))
            {
                writer.Write(Magic);
                writer.Write(FORMAT_VERSION);
                writer.Write(RULES_VERSION);
                writer.Write(ComputeFingerprint(source.Files));
                writer.Write(source.Files.Count);
                writer.Write((byte)(source.IsBackup ? 1 : 0));
                writer.Write(payload.Length);
            }

            using (var brotli = new BrotliStream(output, CompressionLevel.SmallestSize, leaveOpen: true))
            {
                brotli.Write(payload);
            }

            return output.ToArray();
        }

        private static byte[] SerializePayload(VanillaNetIndexResolution resolution)
        {
            var linkers = resolution.Linkers;
            var indexOf = new Dictionary<string, int>(linkers.Count, StringComparer.OrdinalIgnoreCase);

            using var payload = new MemoryStream();
            using var writer = new BinaryWriter(payload, Encoding.UTF8, leaveOpen: true);

            writer.Write7BitEncodedInt(linkers.Count);
            for (int i = 0; i < linkers.Count; i++)
            {
                indexOf[linkers[i].Name] = i;
                writer.Write(linkers[i].Name);
            }

            // Blocks first
            var blocks = new byte[linkers.Count][];
            for (int i = 0; i < linkers.Count; i++)
            {
                if (!linkers[i].HasObjectMap)
                {
                    continue;
                }

                using var block = new MemoryStream();
                using var blockWriter = new BinaryWriter(block, Encoding.UTF8, leaveOpen: true);
                string previous = "";
                foreach (var (key, netIndex) in linkers[i].Objects)
                {
                    WriteKey(blockWriter, previous, key);
                    blockWriter.Write7BitEncodedInt(netIndex + 1);
                    previous = key;
                }

                blockWriter.Flush();
                blocks[i] = block.ToArray();
            }

            for (int i = 0; i < linkers.Count; i++)
            {
                var linker = linkers[i];
                writer.Write7BitEncodedInt(linker.MaxNetIndex + 1);
                writer.Write7BitEncodedInt(linker.MaxDeclaredCount + 1);
                writer.Write7BitEncodedInt(linker.Declarations.Count);
                foreach (var (guid, count, declarationSource) in linker.Declarations)
                {
                    writer.Write(guid.ToByteArray());
                    writer.Write7BitEncodedInt(count + 1);
                    writer.Write((byte)declarationSource);
                }

                writer.Write(linker.HasObjectMap);
                if (linker.HasObjectMap)
                {
                    writer.Write7BitEncodedInt(linker.Objects.Count);
                    writer.Write7BitEncodedInt(blocks[i].Length);
                }
            }

            WriteNameSet(writer, resolution.LocalizedLinkers);
            WriteNameSet(writer, resolution.LocalizationFileLinkers);

            writer.Write7BitEncodedInt(resolution.Overrides.Count);
            string previousLinker = "", previousKey = "";
            foreach (var o in resolution.Overrides)
            {
                writer.Write7BitEncodedInt(indexOf[o.Linker]);
                if (!string.Equals(o.Linker, previousLinker, StringComparison.OrdinalIgnoreCase))
                {
                    previousKey = "";
                }
                WriteKey(writer, previousKey, o.Key);
                writer.Write7BitEncodedInt(o.NetIndex);
                previousLinker = o.Linker;
                previousKey = o.Key;
            }

            foreach (var block in blocks)
            {
                if (block != null)
                {
                    writer.Write(block);
                }
            }

            writer.Flush();
            return payload.ToArray();
        }

        private static void WriteKey(BinaryWriter writer, string previous, string key)
        {
            int shared = 0;
            int max = Math.Min(previous.Length, key.Length);
            while (shared < max && previous[shared] == key[shared])
            {
                shared++;
            }
            writer.Write7BitEncodedInt(shared);
            writer.Write(key.Substring(shared));
        }

        private static void WriteNameSet(BinaryWriter writer, IReadOnlyList<string> names)
        {
            writer.Write7BitEncodedInt(names.Count);
            foreach (string name in names)
            {
                writer.Write(name);
            }
        }
    }
}
