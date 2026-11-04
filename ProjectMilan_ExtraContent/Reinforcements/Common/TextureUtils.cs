using LegendaryExplorerCore.GameFilesystem;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using LegendaryExplorerCore.Unreal.Classes;

using ProjectMilan;

namespace ProjectMilan_ExtraContent.Reinforcements.Common;

public static class TextureUtils
{
    /// <summary>
    /// Pulls the encoded mip bytes out of the source TFCs and stores them package-local,
    /// so that extra-content texture mover can relocate them into the pack's own texture cache.
    /// </summary>
    public static void NormalizePortedTextures(IMEPackage package)
    {
        string me3Cooked = MEDirectories.GetCookedPath(MEGame.LE3);
        string me3Root = MEDirectories.GetDefaultGamePath(MEGame.LE3);
        string gameRoot = Directory.GetParent(me3Root)!.FullName;
        string lmpRoot = Path.Combine(gameRoot, "LMP");

        List<string> tfcFiles = Directory.EnumerateFiles(gameRoot, "*.tfc", SearchOption.AllDirectories)
            .OrderByDescending(p => p.Contains(@"\ME3\", StringComparison.OrdinalIgnoreCase))
            .ToList();

        MilanLog.Information($"NormalizePortedTextures - found {tfcFiles.Count} TFC files under {gameRoot}");

        int countNormalizedTextures = 0;
        int countNormalizedMips = 0;
        int countFailures = 0;

        foreach (ExportEntry texture in package.Exports.Where(e => e.IsTexture()).ToList())
        {
            if (texture.ClassName is not ("Texture2D" or "LightMapTexture2D" or "ShadowMapTexture2D"))
            {
                continue;
            }

            UTexture2D bin;
            try
            {
                bin = (UTexture2D)ObjectBinary.From(texture);
            }
            catch
            {
                continue;
            }

            bool changed = false;

            string? cacheName = texture.GetProperty<NameProperty>("TextureFileCacheName")?.Value.Instanced;

            foreach (UTexture2D.Texture2DMipMap mip in bin.Mips)
            {
                if (mip.StorageType == StorageTypes.empty || mip.IsLocallyStored)
                {
                    continue;
                }

                byte[]? data = null;
                foreach (string root in new[] { me3Root, lmpRoot })
                {
                    try
                    {
                        data = Texture2D.GetTextureData(MEGame.LE3, null, mip.StorageType, decompress: true,
                            mip.UncompressedSize, mip.CompressedSize, mip.DataOffset, cacheName, root, tfcFiles);

                        if (data is { Length: > 0 })
                        {
                            break;
                        }
                    }
                    catch (Exception)
                    {
                        // ...
                    }

                    data = null;
                }

                if (data is null || data.Length == 0)
                {
                    countFailures++;
                    continue;
                }

                mip.Mip = data;
                mip.StorageType = StorageTypes.pccUnc;
                mip.DataOffset = 0;
                mip.UncompressedSize = data.Length;
                mip.CompressedSize = data.Length;
                changed = true;

                countNormalizedMips++;
            }

            if (!changed)
            {
                continue;
            }

            texture.WriteBinary(bin);

            PropertyCollection props = texture.GetProperties();
            props.RemoveNamedProperty("TFCFileGuid");
            props.RemoveNamedProperty("TextureFileCacheName");
            texture.WriteProperties(props);

            countNormalizedTextures++;
        }

        MilanLog.Information($"NormalizePortedTextures -" +
            $" normalized {countNormalizedTextures} textures ({countNormalizedMips} mips);" +
            $" {countFailures} mips could not be read from the source TFCs");
    }
}
