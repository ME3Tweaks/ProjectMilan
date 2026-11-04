using System.Diagnostics;

using LegendaryExplorerCore.Packages;

using ProjectMilan;

using ProjectMilanCore;
using ProjectMilanCore.Config;
using ProjectMilanCore.Textures;

namespace ProjectMilan_ExtraContent.Reinforcements.Common;

public static class KitImageUtils
{
    /// <summary>
    /// Package file that stores the kit selection images.
    /// </summary>
    internal const string KIT_IMAGE_PACKAGE = "SFXKitImages_Reinforcements";

    /// <summary>
    /// Top-level package export in <see cref="KIT_IMAGE_PACKAGE"/>.
    /// </summary>
    internal const string KIT_IMAGE_PACKAGE_EXPORT = "GUI_MPImages_Reinforcements";

    /// <summary>
    /// Kit's image object path, used for config.
    /// (For example, <c>GUI_MPImages_Reinforcements.VanguardProthean</c>).
    /// </summary>
    internal static string GetKitImageObjectPath(string kitName) => $"{KIT_IMAGE_PACKAGE_EXPORT}.{kitName}";

    private static IMEPackage? _kitImagePackage;
    internal static IMEPackage KitImagePackage
    {
        get
        {
            if (_kitImagePackage is null)
            {
                string path = Path.Combine(MilanPipelinesShared.OutputModPath, @"CookedPCConsole", $"{KIT_IMAGE_PACKAGE}.pcc");
                _kitImagePackage = MEPackageHandler.CreateAndOpenPackage(path, MEGame.LE3);
                Debug.Assert(_kitImagePackage is not null);
            }
            return _kitImagePackage;
        }
    }

    /// <summary>
    /// Imports <c>Images/(kitName).{dds|tga|png}</c> into <see cref="KIT_IMAGE_PACKAGE"/>
    /// and dynamic-load-maps it for the config.
    /// </summary>
    /// <returns>Image IFP, or <c>null</c> if there was no source image.</returns>
    internal static string? RegisterKitImage(string kitName)
    {
        string imagesDir = Path.Combine(MilanShared.ExtraContentPipelineRoot, "Reinforcements", "Images");
        string? sourceImage = GUITextureImporter.FindImage(imagesDir, kitName);

        if (sourceImage is null)
        {
            MilanLog.Error($"No kit image found for {kitName} in {imagesDir}");
            return null;
        }

        IEntry parent = KitImagePackage.CreatePackageExport(KIT_IMAGE_PACKAGE_EXPORT);
        ExportEntry texture = GUITextureImporter.AddGUITexture(KitImagePackage, parent, kitName, sourceImage);

        DynamicLoadMappingRegistration.RegisterDynamicLoadMapping(texture.InstancedFullPath, KIT_IMAGE_PACKAGE);
        MilanLog.Information($"Added kit image {texture.InstancedFullPath} ({KIT_IMAGE_PACKAGE}.pcc)");

        return texture.InstancedFullPath;
    }

    /// <summary>
    /// Saves and closes the kit image package.
    /// Needs to be called before the licensee runs so the images get stamped too.
    /// </summary>
    internal static void SavePackage()
    {
        if (_kitImagePackage?.Exports.Count > 0)
        {
            _kitImagePackage.Save(diskIOSyncLock: MilanShared.DiskIOSyncLock);
        }

        _kitImagePackage?.Dispose();
        _kitImagePackage = null;
    }
}
