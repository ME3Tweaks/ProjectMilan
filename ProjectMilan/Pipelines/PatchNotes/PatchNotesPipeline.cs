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
        [MELocalization.JPN] = "LMP 1.1 パッチノート",
        [MELocalization.POL] = "Lista zmian LMP 1.1",
        [MELocalization.FRA] = "LMP 1.1 Notes de patch",
        [MELocalization.RUS] = "Список изменений LMP 1.1",
        [MELocalization.DEU] = "LMP 1.1 Patchnotes",
        [MELocalization.ESN] = "LMP 1.1 Notas del parche",
        [MELocalization.ITA] = "LMP 1.1 Note sulla patch",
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
            - Retrieve objective lets you run with the object natively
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
        [MELocalization.JPN] = "Legendary Edition Multiplayer 1.1 アップデートの主な内容です。すべての変更点は、パッチノートの全文をご覧ください。\n\n# 新機能\n- キーバインディングの設定で、「使う／身を隠す／ダッシュ」を兼ねるキーを別々のキーに分けられるようになりました。\n- 欲しい物を選んで買える「個別購入」ストアを追加しました。\n- アクセシビリティのオプションに「クレジット倍率」を追加しました。稼ぎの手間を減らしたいプレイヤー向けのクレジットを早く貯められる機能です。\n- 新しいギア「リジェネレーションモジュール」を追加しました。\n- 新しいヘビーウェポン「ファイアストーム」と「グレネードランチャー」を追加しました。\n- 新しいチャレンジ「連合スキル」と「機械生命体スキル」を追加しました。\n- コミュニティから寄せられた新しいバナーを追加しました。\n- アドレナリンラッシュ、マークスマン、興奮剤パック、デバステーターモード、バイオティックフォーカスの画面エフェクトの強さを調整できるようになりました。\n\n# 変更点\n- 「奪取」の目標で、目標物を持ったまま走れる機能を標準で搭載しました。\n- クイックマッチに、拡張ロビーも検索する設定を追加しました。\n- 拡張ロビーでは、マッチのプレイヤーが多いほど難易度が上がるようになりました。\n\n# 修正\n- ファイアベース：ジャイアント (ハザード) のパフォーマンスを改善しました。\n- ヴォルスのシールドブーストで、他のプレイヤーが行動できなくなる問題を修正しました。\n- チャレンジの進行状況の不具合を修正しました。\n- ホスト以外のプレイヤーでも、ファントムのダメージ軽減がホストと同じになるようにしました。\n- 複数のマップの見た目を改善しました。\n- 細かな修正\n- 安定性を向上",
        [MELocalization.POL] = "Poniżej przedstawiono najważniejsze zmiany w aktualizacji 1.1 trybu wieloosobowego Edycji Legendarnej. Pełną listę zmian znajdziesz w szczegółowych informacjach o aktualizacji.\n\n# Nowości\n- Możliwość rozdzielenia funkcji klawisza wielofunkcyjnego w opcjach przypisania klawiszy\n- Nowy sklep \"Zakup bezpośredni\", w którym możesz kupić dokładnie to, czego potrzebujesz\n- Nowy mnożnik kredytów w opcjach ułatwień dostępu, pozwalający szybciej zdobywać kredyty graczom, którzy chcą poświęcać mniej czasu na ich gromadzenie\n- Nowe wyposażenie \"Moduł regeneracji\"\n- Nowa broń ciężka: Ognista Burza i Granatnik\n- Nowe wyzwania: \"Mistrzostwo Przymierza\" i \"Mistrzostwo Syntetyków\"\n- Nowe banery nadesłane przez społeczność\n- Nowe opcje regulacji intensywności efektów ekranowych Skoku Adrenaliny, Strzelca Wyborowego, Pakietu Stymulantów, Trybu Niszczyciela i Skupienia Biotycznego\n\n# Zmiany\n- Podczas realizacji celu polegającego na odzyskaniu przedmiotu można teraz normalnie biec z przedmiotem\n- W ustawieniach szybkiego meczu można teraz uwzględnić rozszerzone lobby\n- Poziom trudności w rozszerzonych lobby wzrasta wraz z liczbą graczy w meczu\n\n# Poprawki\n- Poprawiono wydajność na mapie Baza Olbrzym (zagrożenie)\n- Wzmocnienie tarcz volusów nie uniemożliwia już innym graczom wykonywania czynności\n- Naprawiono naliczanie postępów w wyzwaniach\n- Duchy u graczy niebędących gospodarzami mają teraz taką samą redukcję obrażeń jak u gospodarza\n- Poprawki wizualne na wielu mapach\n- Różne drobne poprawki\n- Poprawki stabilności",
        [MELocalization.FRA] = "Ce qui suit sont les principaux changements de la mise à jour 1.1 de Legendary Edition Multiplayer. Pour la liste de changements complète, veuillez consulter les notes de patch complètes.\n\n# Nouveautés\n- La touche d'action universelle peut désormais être répartie dans le menu d'options des touches clavier\n- Nouveau magasin 'Achat direct' qui vous permet d'acheter exactement ce que vous voulez\n- Nouveau multiplicateur de crédits dans les options d'accessibilité pour gagner des crédits plus vite et progresser rapidement\n- Nouvel équipement 'Module de régénération'\n- Nouvelles armes lourdes, le Firestorm et le lance-grenades\n- Nouveaux défis 'Maîtrise de l'Alliance' et 'Maîtrise des synthétiques'\n- Nouvelles bannières de la communauté\n- Nouveaux contrôles d'intensité pour les effets d'écran pour Montée d'adrénaline, Tireur d'élite, Sac de stimulants, Mode dévastateur, et Concentration biotique\n\n# Changements\n- Saisir un objectif vous laisse courir avec l'objet directement\n- Les parties rapides ont un paramètre de préférence pour vous laisser inclure les salles agrandies\n- Les salles agrandies voient à présent la difficulté augmenter proportionnellement au nombre de joueurs en jeu\n\n# Réparations\n- Améliorations de performance sur Géant enflammé\n- La recharge de bouclier Volus n'empêche plus les autres joueurs de réaliser des actions\n- La progression des défis est réparée\n- Les Fantômes clients reçoivent désormais la même réduction de dégât que l'hébergeur\n- Améliorations visuelles sur plusieurs cartes\n- Petites réparations diverses\n- Améliorations de stabilité",
        [MELocalization.RUS] = "Ниже указаны ключевые изменения в обновлении Legendary Edition Multiplayer 1.1. Полную информацию можно узнать в списке изменений.\n\n# Новшества\n- Теперь вы можете разделить омни-клавишу в меню назначения клавиш\n- Новый магазин 'Прямая покупка' позволяет купить именно то, что вы хотите\n- Новая опция 'Множитель кредитов' в меню Специальных возможностей позволяет ускорить получение кредитов тем, кто желает быстрее прокачиваться\n- Новое снаряжение 'Модуль регенерации'\n- Новое тяжелое оружие — Огнемет и Гранатомет\n- Новые Испытания — 'Мастерство Альянса' и 'Мастерство синтетиков'\n- Новые баннеры от сообщества\n- Новые опции для настройки интенсивности экранных эффектов таких умений как Выброс адреналина, Снайпер, Комплект стимуляторов, Режим опустошителя и Биотический фокус\n\n# Изменения\n- Бег с ношением объекта теперь доступен по умолчанию\n- Быстрая игра имеет настройку, позволяющую попасть в расширенные лобби\n- Расширенные лобби теперь масштабируют сложность под количество игроков\n\n# Исправления\n- Улучшена производительность на Опорной Базе \"Великан\" (Опасная версия)\n- Усиление Щита Волуса более не препятствует использованию других способностей\n- Исправлен прогресс испытаний\n- Фантомы получают одинаково сниженный урон как от хоста, так и от других игроков\n- Визуальные улучшения на некоторых картах\n- Множество небольших исправлений\n- Улучшения стабильности",
        [MELocalization.DEU] = "Das Folgende sind die Highlights des Legendary Edition Multiplayer 1.1 Updates. Für die vollständige Liste der Änderungen siehe die vollständigen Patchnotes.\n\n# Neu \n- Die Omni-Taste kann jetzt in den Tastenbelegungsoptionen aufgeteilt werden. \n- Neuer Direktkauf-Shop, mit dem du genau das kaufen kannst, was du willst.\n- Neuer Creditsmultiplikator in den Barrierefreiheitsoptionen, mit dem du den Credits-Erwerb beschleunigen kannst, wenn du weniger grinden möchtest.\n- Neue Ausrüstung: \"Regenerationsmodul\". \n- Neue schwere Waffen: \"Firestorm\" und \"Granatwerfer\". \n- Neue Herausforderungen: \"Allianz-Meisterschaft\" und \"Synthetiker-Meisterschaft\". \n- Neue, von der Community eingereichte Banner. \n- Neue Einstellungen für die Stärke der Bildschirmeffekte von Adrenalinstoß, Scharfschütze, Stimulans-Pack, Verwüstermodus und Biotischer Konzentration.\n\n# Änderungen \n- Beim Missionsziel \"Bergen\" kannst du den Gegenstand jetzt tragen und gleichzeitig sprinten.\n- Schnellspiel hat jetzt eine Präferenz-Einstellung, mit der du dich für erweiterte Lobbys entscheiden kannst.\n- Erweiterte Lobbys werden jetzt mit zunehmender Spielerzahl entsprechend schwieriger. \n\n# Fehlerbehebungen \n- Leistungsverbesserungen auf Feuerstellung Gigant Hazard.\n- Der Schild-Boost der Volus verhindert nicht länger, dass andere Spieler Aktionen ausführen können. \n- Der Fortschritt bei Herausforderungen funktioniert jetzt korrekt. \n- Phantome erhalten jetzt auch als Nicht-Host dieselbe Schadensreduzierung wie als Host.\n- Visuelle Verbesserungen an mehreren Karten. \n- Diverse kleinere Fehlerbehebungen. \n- Verbesserungen der Spielstabilität.",
        [MELocalization.ESN] = "A seguir se detallan los aspectos más destacados de la actualización 1.1 de Legendary Edition Multiplayer. Para consultar la lista completa de cambios, consulta las notas completas del parche.\n\n# Novedades\n- Ahora puedes dividir la tecla «omni» en el menú de opciones de asignación de teclas\n- Nueva tienda compra directa que te permite adquirir exactamente lo que deseas\n- Nuevo multiplicador de créditos en las opciones de accesibilidad que te permite acelerar la obtención de créditos para aquellos que quieran dedicar menos tiempo a ello\n- Nuevo equipo: \"Módulo de regeneración\"\n- Nuevas armas pesadas: \"Firestorm\" y \"Lanzagranadas\"\n- Nuevos desafíos: «Maestría en Alianza» y «Maestría con sintéticos».\n- Nuevos banners creados por la comunidad.\n- Nuevos controles de intensidad de los efectos en pantalla para «Subida de adrenalina\", \"Tirador\", \"Paquete estimulantes\", \"Modo Devastador\" y \"Concentración biótica\".\n\n# Cambios\n- \"Recuperar objetivo\" te permite correr con el objeto de forma nativa.\n- La partida rápida cuenta con una configuración de preferencias que te permite optar por lobby ampliado.\n- La dificultad de lobby ampliado ahora aumenta a medida que hay más jugadores en la partida\n\n# Correcciones\n- Mejoras de rendimiento en \"Base artillera Gigante Hazard\"\n- La mejora de escudo de Volus ya no impide que otros jugadores realicen acciones\n- Se ha arreglado el progreso de los desafíos\n- El Fantasma fuera del host ahora recibe la misma reducción de daño que cuando está en el host\n- Se han realizado mejoras visuales en varios mapas\n- Varias correcciones menores\n- Mejoras de estabilidad",
        [MELocalization.ITA] = "Di seguito sono riportate le novità principali dell'aggiornamento 1.1 de \"Legendary Edition Multiplayer\". Per l'elenco completo delle modifiche, consulta le note della patch complete.\n\n# Novità\n- Ora è possibile separare l'omni-tasto nel menu delle opzioni Comandi\n- Nuovo negozio \"Acquisto diretto\" che permette di comprare esattamente ciò che desideri\n- Nuovo Moltiplicatore crediti nelle opzioni Accessibilità per velocizzare l'ottenimento dei crediti ed evitare il grinding eccessivo\n- Nuovo equipaggiamento \"Modulo di rigenerazione\"\n- Nuove armi pesanti Firestorm e Lanciagranate\n- Nuove sfide \"Maestria Alleanza\" e \"Maestria sintetica\"\n- Nuovi stendardi fatti dalla community\n- Nuovi controlli per l'intensità degli effetti visivi su Scarica di adrenalina, Tiratore scelto, Pacchetto stimolante, Modalità devastatore e Concentrazione biotica\n\n# Modifiche\n- L'obiettivo Recupero ora permette di correre con l'oggetto in modo nativo\n- Partita veloce dispone di un'impostazione di preferenza per aderire alle sale d'attesa espanse\n- La difficoltà delle sale d'attesa espanse ora aumenta proporzionalmente al numero di giocatori in partita\n\n# Correzioni\n- Miglioramenti alle prestazioni su Base Gigante (Pericolo)\n- Potenziamento scudi dei volus non impedisce più agli altri giocatori di eseguire azioni\n- Risolti i problemi di progressione delle sfide\n- La Fantasma fuori host ora ottiene la stessa riduzione dei danni di quando è sull'host\n- Miglioramenti grafici a diverse mappe\n- Varie correzioni minori\n- Miglioramenti alla stabilità",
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
