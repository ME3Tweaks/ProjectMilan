using LegendaryExplorerCore.Coalesced;
using ProjectMilanCore;

namespace ProjectMilan_ExtraContent.Reinforcements
{
    public static class ReinforcementsShared
    {
        /// <summary>
        /// Writes SFXEngine <c>sfxuniqueids</c> entries into whichever
        /// <see cref="MilanPipelinesShared.ConfigBundle"/> is currently active.
        /// 
        /// <para/>
        /// Engine assigns every kit, power, weapon and mod an integer ID from this list.
        /// Save data and replicated character records only carry that integer, and names that are not
        /// in the list map to 0 (which every reader interprets as "unset").
        /// 
        /// <para/>
        /// Kit missing from this list still appears in the kit menu and its lobby stunt actor spawns,
        /// because the stunt actor uses the record's <c>KitName</c> directly, but the replicated PRI reports
        /// kit ID as 0, so <c>GetCharacterKit()</c> falls back to the default player kit and then the match spawns
        /// that kit's archetype instead.
        /// </summary>
        public static void RegisterUniqueID(string name)
        {
            MilanPipelinesShared.ConfigBundle
                .GetAsset("BioEngine")
                .GetOrAddSection("sfxgame.sfxengine")
                .AddEntry(new CoalesceProperty("sfxuniqueids", new CoalesceValue(name, CoalesceParseAction.AddUnique)));
        }
    }
}
