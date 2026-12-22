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
    private const int NotesVersion = 62;

    /// <summary>
    /// Opened by Read Full Notes. Set to empty to hide the button
    /// </summary>
    private const string FullNotesUrl = "https://me3tweaks.com/blog/modding/lmp-patch-notes";

    #region Strings
    private static readonly LocalizedString NotesTitle = new()
    {
        [MELocalization.INT] = "LMP 1.1.1 Patch Notes",
        [MELocalization.JPN] = "LMP 1.1.1 パッチノート",
        [MELocalization.POL] = "Lista zmian LMP 1.1.1",
        [MELocalization.FRA] = "LMP 1.1.1 Notes de patch",
        [MELocalization.RUS] = "Список изменений LMP 1.1.1",
        [MELocalization.DEU] = "LMP 1.1.1 Patchnotes",
        [MELocalization.ESN] = "LMP 1.1.1 Notas del parche",
        [MELocalization.ITA] = "LMP 1.1.1 Note sulla patch",
    };

    // "# " starts a heading, "- " a bullet, and a blank line separates sections
    private static readonly LocalizedString NotesBody = new()
    {
        [MELocalization.INT] = """
            The following are the highlights of the Legendary Edition Multiplayer 1.1.1 update. For the full list of changes, please see the full patch notes.

            # New
            - Teammate healing now provides points to players, including Shield Boost, Supply Pylon, Geth Turret, and Medigel Transmitter

            # Changes
            - Gameplay calculations are now tuned to scale to 60fps so high FPS hosts are less punishing
            - Medigel Transmitter now heals living teammates in range, and has a beam transmission effect
            - Improvements to several UIs for expanded player counts

            # Fixes
            - Controller camera turning while running, aim assist adhesion is now consistent across different framerates
            - Enemies that get stuck in areas that they cannot move will be killed after 30 seconds
            - Biotic Charge/Havoc Strike no longer breaks clients on Rio when flying over water pits
            - Praetorians no longer reselect target while shooting lasers ("butt lasers")
            - Shuttles should animate reliably now
            """,
        [MELocalization.RUS] = "Ниже представлены основные нововведения обновления 1.1.1 для многопользовательского режима в Legendary Edition. Полный список изменений можно найти в примечаниях к обновлению.\n\n# Новое\n- Теперь за лечение союзников игроки получают очки (это касается использования таких объектов, как «Усилитель Щита», «Пилон Снабжения», «Турель Гетов» и «Передатчик Панацелина»).\n\n# Изменения\n- Игровые расчеты теперь адаптированы для работы при 60fps, что снижает негативные эффекты при игре на хосте с высоким FPS.\n- «Передатчик Панацелина» теперь лечит находящихся рядом союзников; добавлен визуальный эффект передачи в виде луча.\n- Улучшены некоторые элементы интерфейса для корректного отображения при увеличении количества игроков.\n\n# Исправления\n- Исправлена работа камеры при использовании геймпада во время бега; работа системы помощи при прицеливании теперь стабильна независимо от частоты кадров.\n- Враги, застрявшие в недоступных для перемещения зонах, теперь автоматически устраняются через 30 секунд.\n- Биотический Рывок/Удар Опустошителя больше не приводит к ошибкам у клиентов при перемещении над водными препятствиями на карте Рио.\n- Преторианцы больше не меняют цель во время стрельбы лазером (\"кормовые лазеры\").\n- Анимация челноков теперь должна воспроизводиться корректно.",
        [MELocalization.POL] = "Poniżej przedstawiono najważniejsze zmiany w aktualizacji 1.1.1 Legendary Edition Multiplayer. Pełną listę zmian znajdziesz w szczegółowych informacjach o aktualizacji.\n\n# Nowe\n- Leczenie sojuszników przyznaje teraz punkty graczom, w tym Wzmocnienie Tarcz, Pylon Zaopatrzenia, Wieżyczkę Gethów oraz Nadajnik Medi-żelu\n\n# Zmiany\n- Obliczenia rozgrywki są teraz skalowane do 60 kl./s, dzięki czemu gracze u gospodarzy z wysokimi FPS-ami nie są karani tak mocno\n- Nadajnik medi-żelu leczy teraz żywych sojuszników w zasięgu i ma efekt przesyłu wiązki\n- Poprawki kilku interfejsów pod kątem zwiększonej liczby graczy\n\n# Poprawki\n- Obrót kamery podczas biegu oraz przywieranie wspomagania celowania są teraz spójne przy różnych liczbach klatek na sekundę\n- Wrogowie, którzy utkną w miejscach uniemożliwiających ruch, zostaną wyeliminowani po 30 sekundach\n- Szarża biotyczna / Uderzenie Spustoszenia nie psuje już klientów na Rio podczas przelotu nad zbiornikami wodnymi\n- Pretorianie nie wybierają już ponownie celu podczas strzelania laserami (\"lasery z tyłka\")\n- Promy powinny być animowane teraz bez problemu",
        [MELocalization.ITA] = "Le seguenti modifiche rappresentano le principali novità dell'aggiornamento 1.1.1 della versione Multigiocatore Edizione Leggendaria. Per visualizzare l'elenco completo, consulta le note di aggiornamento.\n\n# Novità\n- Curare gli alleati ora assegna punti ai giocatori, in particolare con Bonus scudo, Pilone di supporto, Torretta geth e Trasmettitore medigel\n\n# Modifiche\n- I calcoli di gioco sono ora ottimizzati per funzionare fino a 60 fotogrammi al secondo, in modo che le partite ospitate da server con frame rate elevati risultino meno difficili\n- Il Trasmettitore di medigel ora cura gli alleati nel raggio d’azione, con un effetto di trasmissione a laser\n- Miglioramenti all’interfaccia per le partite con un numero maggiore di giocatori\n\n# Correzioni\n- La telecamera con controller è ora più stabile a diversi frame al secondo per quanto riguarda la rotazione durante la corsa e l’adesione alla mira assistita\n- I nemici bloccati in zone impraticabili vengono ora eliminati dopo 30 secondi\n- La Carica biotica e il Colpo devastante non causano più il crash del client su Rio quando volano sopra i pozzi d’acqua\n- I Pretoriani non riselezionano più un bersaglio mentre sparano con i loro laser\n- Le navette dovrebbero ora animarsi correttamente",
        [MELocalization.FRA] = "Les changements suivants sont les principales nouveautés de la mise à jour 1.1.1 du Multijoueurs Édition Légendaire. Pour voir la liste complète, veuillez consulter les notes complètes.\n\n# Nouveau\n- Soigner les alliés donne désormais des points aux joueurs, notamment avec Bonus de bouclier, Pylon de soutien, Tourelle geth, et Transmetteur médigel\n\n# Changements\n- Les calculs de jeu sont à présent prévus pour fonctionner jusqu'à 60 images par seconde, afin que les parties des hébergeurs à taux d'images élevés soient moins difficiles\n- Le Transmetteur médigel soigne désormais les alliés à portée, avec un effet de transmission en laser\n- Améliorations d'interface pour les parties avec nombre de joueurs agrandi\n\n# Réparations\n- La caméra sur manette est désormais plus constante à des nombres d'images par seconde différents pour ce qui est de tourner en courant et de l'adhésion en visée assistée\n- Les ennemis coincés dans des zones impratiquables sont désormais tués après 30 secondes\n- La Charge biotique et la Frappe dévastatrice ne cassent plus les clients sur Rio quand ils volent au-dessus des puits d'eau\n- Les Prétoriens ne resélectionnent plus une cible tout en tirant leurs lasers\n- Les navettes devraient à présent s'animer correctement",
        [MELocalization.DEU] = "Das Folgende sind die Highlights des Legendary Edition Multiplayer 1.1.1 Updates. Für die vollständige Liste der Änderungen siehe die vollständigen Patchnotes.\n\n# Neu\n- Heilung von Teammitgliedern gewährt Spielern nun Punkte. Dies gilt unter anderem für Schildverstärker, Nachschubpylon, Geth-Geschütz und Medigel-Absich.-override.\n\n# Änderungen\n- Gameplay-Berechnungen wurden angepasst, um mit 60 FPS zu skalieren. Dadurch wirken sich hohe Bildraten von Hosts weniger nachteilig auf andere Spieler aus.\n- Medigel-Absich.-override heilt nun lebende Teammitglieder innerhalb seiner Reichweite und verfügt über einen Strahlübertragungseffekt.\n- Mehrere Benutzeroberflächen wurden für eine größere Anzahl von Spielern optimiert.\n\n# Fehlerbehebungen\n- Das Drehen der Kamera mit einem Controller während des Laufens sowie die Zielhilfe beim Anvisieren von Gegnern verhalten sich nun unabhängig von der Bildrate einheitlich.\n- Gegner, die in Bereichen feststecken, aus denen sie sich nicht bewegen können, werden nach 30 Sekunden getötet.\n- Biotischer Sturmangriff und Chaos-Schlag führen nicht länger dazu, dass die Clients auf Rio abstürzen, wenn Spieler über Wassergruben fliegen.\n- Prätorianer wählen während des Abfeuerns ihrer Laser nicht länger ein neues Ziel aus (\"Hintern-Laser\").\n- Shuttles sollten ihre Animationen nun zuverlässig abspielen.",
        [MELocalization.JPN] = "下記は「Legendary Edition Multiplayer アップデート1.1.1」の主なハイライトです。全ての変更点はパッチノートをご確認ください。\n\n# 新規\n- 仲間を回復させるスキル（シールドブースト、ゲスタレット、サプライパイロン、メディジェルセーフオーバーライド）がスコアを与えるようになりました。\n\n# 変更点\n- 高FPSのホストがプレイヤー全員の不利にならないよう、全てのゲームプレイ上の計算を60FPSの基準にあわせました。\n- メディジェルセーフオーバーライドが有効距離内にいる戦闘中の仲間を回復させるようになり、回復ビームエフェクトを追加しました。\n- 拡張ロビーのプレイヤー数にあわせてUIを改善しました。\n\n# 修正点\n- 走行中のコントローラーのカメラ回転や照準の吸い付きを全てのフレームレートで一貫させました。\n- 動けなくなった敵が30秒後自動的に消滅されるようになりました。\n- バイオティックチャージ／ハヴォックストライクがファイアベース：リオの水路を飛び越えるときにクライアント側で発生するバグを修正しました。\n- プラエトリアンはレーザー攻撃中、ターゲットを変更しなくなったため、後ろからレーザー攻撃「通称：尻レーザー」ができなくなりました。\n- シャトルのアニメーションを改善しました。",
        [MELocalization.ESN] = "Estos son los aspectos más destacados de la actualización 1.1.1 de Legendary Edition Multiplayer. Para consultar la lista completa de cambios, consulta las notas completas del parche.\n\n# Novedades\n- Ahora, cuando se cura a un compañero de equipo, los jugadores obtienen puntos, incluyendo la Mejora de escudo, el Suministrar emisor, la Torreta Geth y el Transmisor de Medigel\n\n# Cambios\n- Los cálculos del juego se han ajustado para que puedan escalar hasta 60 fps, lo que reduce la desventaja de los hosts con alto FPS\n- El Transmisor de medigel ahora cura a los compañeros vivos que se encuentren dentro de su radio y tiene un efecto de transmisión\n- Mejoras en varias interfaces para un número de jugadores ampliado\n\n# Correcciones\n- El giro de la cámara con el controlador mientras corres y la adhesión ahora son uniformes con diferentes FPS\n- Los enemigos que queden atrapados en zonas de las que no puedan salir, serán eliminados al cabo de 30 segundos.\n- Carga biótica y Ataque Estrago ya no rompen a los clientes en Río al sobrevolar los canales de agua.\n- Los pretorianos ya no pueden volver a seleccionar un objetivo mientras disparan láseres (también conocidos como \"láseres de trasero\")\n- Ahora las lanzaderas deberían animarse correctamente.",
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
