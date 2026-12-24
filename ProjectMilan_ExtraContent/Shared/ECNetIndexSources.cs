namespace ProjectMilan_ExtraContent.Shared
{
    /// <summary>
    /// Registry which holds where each EC output package came from, since they can get renamed. This is needed for conformance
    /// </summary>
    internal static class ECNetIndexSources
    {
        private static readonly Dictionary<string, string> Sources = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Records that destpath originally came from sourcePath
        /// </summary>
        internal static void Register(string destPath, string sourcePath)
        {
            lock (Sources)
            {
                Sources[Path.GetFullPath(destPath)] = Path.GetFullPath(sourcePath);
            }
        }

        /// <summary>
        /// Follows a registered package that was moved
        /// </summary>
        internal static void Move(string oldPath, string newPath)
        {
            lock (Sources)
            {
                if (Sources.Remove(Path.GetFullPath(oldPath), out var source))
                {
                    Sources[Path.GetFullPath(newPath)] = source;
                }
            }
        }

        /// <summary>
        /// Checks where a destination package was sourced from
        /// </summary>
        internal static bool TryGetSource(string destPath, out string sourcePath)
        {
            lock (Sources)
            {
                return Sources.TryGetValue(Path.GetFullPath(destPath), out sourcePath!);
            }
        }
    }
}
