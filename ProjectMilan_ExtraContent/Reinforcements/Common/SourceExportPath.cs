namespace ProjectMilan_ExtraContent.Reinforcements.Common
{
    public enum ESourceExportOrigin
    {
        /// <summary>
        /// Base LE3 / DLCs installation.
        /// </summary>
        LE3,
        /// <summary>
        /// Pre-built / pre-ported DLC_MOD_ProjectMilan layout.
        /// </summary>
        Milan,
        /// <summary>
        /// Asset shipped with the pipeline code.
        /// </summary>
        Pipeline,
    }

    public record SourceExportPath
    {
        public required string Package { get; set; }
        public required string Export { get; set; }
        public required ESourceExportOrigin Origin { get; set; }
    }
}
