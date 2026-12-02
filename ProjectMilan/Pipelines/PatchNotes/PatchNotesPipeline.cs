using System.Text;
using LegendaryExplorerCore.Helpers;
using LegendaryExplorerCore.Packages;
using LegendaryExplorerCore.Unreal;
using ProjectMilanCore;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.PatchNotes;

/// <summary>
/// Handles injection of patch notes into the build
/// </summary>
internal static class PatchNotesPipeline
{
    private const string LogCategory = "MILAN-PatchNotes";

    /// <summary>
    /// Raise when the notes change and players should see them again
    /// </summary>
    private const int NotesVersion = 46;

    /// <summary>
    /// Opened by Read Full Notes. Set to empty to hide the button
    /// </summary>
    private const string FullNotesUrl = "https://me3tweaks.com/blog/modding/lmp-patch-notes";

    #region Strings
    private static readonly LocalizedString NotesTitle = new()
    {
        [MELocalization.INT] = "LMP 1.1 Patch Notes",
    };

    // "# " starts a heading, "- " a bullet, and a blank line separates sections
    private static readonly LocalizedString NotesBody = new()
    {
        [MELocalization.INT] = """
            The following are the highlights of the Legendary Edition Multiplayer 1.1 update. For the full list of changes, please see the full patch notes.

            # New
            - You can now split the omni-key in the Keybindings options menu
            - New 'Direct Buy' store that lets you purchase exactly what you want
            - New Credits Multiplier in Accessibility options that lets you speed up credit gain for those who want to grind less
            - New 'Regeneration Module' gear
            - New Firestorm and Grenade Launcher heavy weapons
            - New Challenges 'Alliance Mastery' and 'Synthetic Mastery'
            - New community-submitted banners
            - New screen effect strength controls for Adrenaline Rush, Marksman, Stimulant Pack, Devastator Mode, and Biotic Focus

            # Changes
            - Retreive objective lets you run with the object natively
            - Quick match has preference setting that lets you opt-in to expanded lobbies
            - Expanded lobbies now scale up in difficulty the more players are in the match

            # Fixes
            - Performance improvements on Firebase Giant Hazard
            - Volus Shield Boost no longer breaks other players ability to perform actions
            - Challenge progression is fixed
            - Phantom off-host now gets same damage reduction as on-host
            - Visual improvements to multiple maps
            - Various small fixes
            - Stability improvements
            """,
    };
    #endregion

    /// <summary>
    /// Patches the defaults for patch notes to use our new data
    /// </summary>
    internal static void ApplyToMPCommon(IMEPackage mpCommon)
    {
        var defaultsName = $"SFXGameContent_Milan.Default__SFXGUI_MilanPatchNotes";
        var defaults = mpCommon.FindExport(defaultsName);
        var props = defaults.GetProperties();
        props.AddOrReplaceProp(new IntProperty(NotesVersion, "nNotesVersion"));
        props.AddOrReplaceProp(new StringRefProperty(MilanPipelinesShared.AssignTLK(NotesTitle), "srNotesTitle"));
        props.AddOrReplaceProp(new StringRefProperty(MilanPipelinesShared.AssignTLK(ToHtml(NotesBody)), "srNotesBody"));
        props.AddOrReplaceProp(new StrProperty(FullNotesUrl, "sNotesURL"));
        defaults.WriteProperties(props);
        MilanLog.Information($"Wrote patch notes version {NotesVersion}", customPrefix: LogCategory);
    }

    /// <summary>
    /// Converts each language's notes to the HTML
    /// </summary>
    private static LocalizedString ToHtml(LocalizedString notes)
    {
        var html = new LocalizedString();
        foreach (var (language, text) in notes)
        {
            html[language] = ConvertToSFHTML(text);
        }
        return html;
    }

    /// <summary>
    /// Converts text to its HTML version which is what scaleform can show
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    private static string ConvertToSFHTML(string text)
    {
        var html = new StringBuilder();
        foreach (var rawLine in text.ReplaceLineEndings("\n").Trim().Split('\n'))
        {
            var line = rawLine.Trim();
            if (html.Length > 0)
            {
                html.Append("<br>");
            }

            if (line.StartsWith("# "))
            {
                // Use custom font face for headings
                html.Append("<font face=\"BioMass Shared\" size=\"20\" color=\"#FFFFFF\">").Append(Escape(line[2..].Trim())).Append("</font>");
            }
            else if (line.StartsWith("- "))
            {
                html.Append("• ").Append(Escape(line[2..].Trim()));
            }
            else
            {
                html.Append(Escape(line));
            }
        }
        return html.ToString();
    }

    /// <summary>
    /// Helper for escaping strings the game will interpret
    /// </summary>
    /// <param name="text"></param>
    /// <returns></returns>
    private static string Escape(string text)
    {
        return text.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
