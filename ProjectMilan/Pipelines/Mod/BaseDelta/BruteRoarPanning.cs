using System;
using System.IO;
using BankConverter.Bnk.Hirc;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal.BinaryConverters;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Mod.BaseDelta
{
    /// <summary>
    /// Stops the Brute's roar from switching sides at long range. Looks like a bug in LE3 and ME3's design of this audio
    /// </summary>
    internal static class BruteRoarPanning
    {
        private const string LogCategory = "Milan-BruteRoar";
        internal const string PackageName = "SFXPawn_Brute";
        private const string BankPath = "Wwise_Crt_Reap_Brute_SFX.Wwise_Crt_Reap_Brute_SFX";

        /// <summary>
        /// Distant roar layer, played by voc_entrance and voc_rage_02
        /// </summary>
        private const uint DistantRoarSoundId = 627035384;

        /// <summary>
        /// The distant roar's attenuation
        /// </summary>
        private const uint DistantRoarAttenuationId = 10050138;

        /// <summary>
        /// Vanilla is 65-70. 25 is narrow enough to keep the channels from cancelling but wide enough to barely lose volume
        /// </summary>
        private const float Spread = 25f;

        private const int SpreadCurveSlot = 5;
        private const int CurveSlotCount = 7;
        private const byte PositionOnly = 1;

        /// <summary>
        /// Post-compile hook for SFXPawn_Brute
        /// </summary>
        internal static void Apply(IMEPackage package)
        {
            var bankExport = package.FindExport(BankPath);
            if (bankExport == null)
            {
                throw new InvalidDataException($"{package.FileNameNoExtension} has no {BankPath}.");
            }

            ObjectBinary.EditBinary<WwiseBank>(bankExport, bank => Patch(bank.BnkFile));
            MilanLog.Information($"Narrowed brute distance roar spread to {Spread} in {BankPath}", customPrefix: LogCategory);
        }

        /// <summary>
        /// Patches the bytes for the brute bank
        /// </summary>
        internal static void Patch(byte[] bnk)
        {
            var objects = SplashStartSoundRouting.ReadHirc(bnk, BankPath);
            if (!objects.TryGetValue(DistantRoarSoundId, out var sound) || sound.Type != HircType.Sound)
            {
                throw new InvalidDataException($"{BankPath} has no Sound {DistantRoarSoundId}.");
            }
            if (!objects.TryGetValue(DistantRoarAttenuationId, out var attenuation) || attenuation.Type != HircType.Attenuation)
            {
                throw new InvalidDataException($"{BankPath} has no Attenuation {DistantRoarAttenuationId}.");
            }

            // Make brute's facing direction no longer turn the channels
            int bits3D = GetSoundBits3DOffset(bnk, sound.Start);
            bnk[bits3D] = (byte)((bnk[bits3D] & ~3) | PositionOnly);

            SetSpread(bnk, attenuation.Start);
        }

        /// <summary>
        /// Gets the 3D flags byte of a v134 Sound whose id starts at start
        /// </summary>
        private static int GetSoundBits3DOffset(byte[] bnk, int start)
        {
            // OverrideBusId (4), DirectParentID (4), flags (1)
            int at = SplashStartSoundRouting.GetSoundBusOffset(bnk, start) + 9;

            // Props: count, then an id byte and a 4-byte value each. Ranged props have a min and a max.
            at += 1 + 5 * bnk[at];
            at += 1 + 9 * bnk[at];

            // Positioning flags: bit 0 overrides parent, bit 1 has 3D params
            if ((bnk[at] & 3) != 3)
            {
                throw new InvalidDataException($"{BankPath}: distant roar has no 3D positioning!");
            }
            return at + 1;
        }

        /// <summary>
        /// Sets every point of the attenuation's spread curve
        /// </summary>
        private static void SetSpread(byte[] bnk, int start)
        {
            // Id (4), cone flag (1), cone params (20) if it's set
            int at = start + 4;
            at += bnk[at] != 0 ? 21 : 1;

            int spreadCurve = (sbyte)bnk[at + SpreadCurveSlot];
            int curveCount = bnk[at + CurveSlotCount];
            at += CurveSlotCount + 1;
            if (spreadCurve < 0 || spreadCurve >= curveCount)
            {
                throw new InvalidDataException($"{BankPath}: the distant roar's attenuation has no spread curve.");
            }

            // Curve: scaling (1), point count (2), then distance (4), value (4), interpolation (4) per point
            for (int i = 0; i < spreadCurve; i++)
            {
                at += 3 + 12 * BitConverter.ToUInt16(bnk, at + 1);
            }
            int pointCount = BitConverter.ToUInt16(bnk, at + 1);
            for (int i = 0; i < pointCount; i++)
            {
                BitConverter.TryWriteBytes(bnk.AsSpan(at + 3 + 12 * i + 4), Spread);
            }
        }
    }
}
