using LegendaryExplorerCore.Kismet;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using LegendaryExplorerCore.Unreal.ObjectInfo;
using ProjectMilanCore;

namespace ProjectMilan.Pipelines.Levels
{
    /// <summary>
    /// Makes the intro dropship's Kismet run on every machine so clients see it idle and fly off at wave start. Originally this depended on MatineeActor, which doesn't seem very reliable in LE
    /// Also on Ocean and Road it straight up did not work.
    /// </summary>
    internal static class InsertionDropshipFix
    {
        private const string WaveStartEventClass = "SFXSeqEvt_HordeWaveStart";

        private static readonly HashSet<string> DropshipChainClasses = ["SeqAct_Interp", "SeqAct_Log", "SeqAct_Destroy"];

        public static void Apply(IMEPackage package, string logCategory)
        {
            foreach (var waveStart in package.Exports.Where(x => !x.IsDefaultObject && x.ClassName == WaveStartEventClass).ToList())
            {
                var chain = GetReachableNodes(waveStart);
                var idleInterps = chain.Where(IsIdleInterp).Select(x => x.UIndex).ToHashSet();
                if (idleInterps.Count == 0 || chain.Any(x => !DropshipChainClasses.Contains(x.ClassName)))
                {
                    // Not the dropship, e.g. hazard wave logic
                    continue;
                }

                // SFXWave_Horde.BeginWave already fires this on clients, the engine just drops events that are not client side
                waveStart.WriteProperty(new BoolProperty(true, "bClientSideOnly"));
                var interps = chain.Where(x => x.ClassName == "SeqAct_Interp").ToList();
                foreach (var interp in interps)
                {
                    interp.WriteProperty(new BoolProperty(true, "bClientSideOnly"));
                }

                // The level loaded event that starts the idle loop
                var levelLoadedCount = 0;
                foreach (var levelLoaded in package.Exports.Where(x => !x.IsDefaultObject && x.ClassName == "SeqEvent_LevelLoaded"))
                {
                    var loadedChain = GetReachableNodes(levelLoaded);
                    if (!loadedChain.Any(x => idleInterps.Contains(x.UIndex)))
                    {
                        continue;
                    }
                    levelLoaded.WriteProperty(new BoolProperty(true, "bClientSideOnly"));
                    levelLoadedCount++;
                }

                MilanLog.Information($"  {package.FileNameNoExtension}: intro dropship Kismet patched for client side", customPrefix: logCategory);
            }
        }

        /// <summary>
        /// Checks if the given sequence node is an interp that loops.
        /// </summary>
        private static bool IsIdleInterp(ExportEntry node)
        {
            if (node.ClassName != "SeqAct_Interp" || node.GetProperty<BoolProperty>("bLooping")?.Value != true)
            {
                return false;
            }
            return KismetHelper.GetVariableLinksOfNode(node)
                .SelectMany(x => x.LinkedNodes.OfType<ExportEntry>())
                .Select(x => x.GetProperty<ObjectProperty>("ObjValue")?.ResolveToEntry(node.FileRef))
                .OfType<ExportEntry>()
                .Any(x => x.IsA("SkeletalMeshActor"));
        }

        /// <summary>
        /// Returns all SequenceOps reachable through output links from the given node
        /// </summary>
        private static List<ExportEntry> GetReachableNodes(ExportEntry start)
        {
            var result = new List<ExportEntry>();
            var visited = new HashSet<int> { start.UIndex };
            var queue = new Queue<ExportEntry>([start]);
            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                foreach (var link in KismetHelper.GetOutputLinksOfNode(node).SelectMany(x => x))
                {
                    if (link.LinkedOp is not ExportEntry next || !visited.Add(next.UIndex))
                    {
                        continue;
                    }
                    result.Add(next);
                    queue.Enqueue(next);
                }
            }
            return result;
        }
    }
}
