using System.Globalization;
using LegendaryExplorerCore.Coalesced;
using LegendaryExplorerCore.Packages;
using ProjectMilan.Pipelines.Startups;
using ProjectMilanCore;
using ProjectMilanCore.Utility;

namespace ProjectMilan.Pipelines.Credits
{
    /// <summary>
    /// Flashing credit for Milan credits
    /// </summary>
    internal readonly struct MilanCredit
    {
        /// <summary>
        /// Title of the credit
        /// </summary>
        public LocalizedString Title { get; }

        /// <summary>
        /// Non-localized list of names. Null for a title-only card
        /// </summary>
        public LocalizedString? Names { get; }

        /// <summary>
        /// Seconds from the start of the credits to show this one
        /// </summary>
        public float StartTime { get; init; }

        /// <summary>
        /// Seconds after the previous credit before this one fades in
        /// </summary>
        public float DelayTime { get; init; } = 1.0f;

        /// <summary>
        /// Columns to split the names into, up to 3
        /// </summary>
        public int Columns { get; init; } = 1;

        /// <summary>
        /// Creates a Milan Credit from a localized title and an optional list of non-localized names
        /// </summary>
        /// <param name="title"></param>
        /// <param name="names"></param>
        public MilanCredit(LocalizedString title, params string[] names)
        {
            Title = title;
            // During TLK build INT copies to other languages
            Names = names.Length == 0 ? null : new LocalizedString { [MELocalization.INT] = string.Join("\n", names) };
        }

        /// <summary>
        /// Milan credit with a localized title and subtitle
        /// </summary>
        /// <param name="title"></param>
        /// <param name="subtitle"></param>
        public MilanCredit(LocalizedString title, LocalizedString subtitle)
        {
            Title = title;
            Names = subtitle;
        }

        /// <summary>
        /// Assigns the TLK strings and returns the config entry for this credit
        /// </summary>
        public string ToConfigValue()
        {
            var title = MilanPipelinesShared.AssignTLK(Title);
            var names = Names == null ? "" : MilanPipelinesShared.AssignTLK(Names).ToString(CultureInfo.InvariantCulture);
            var timing = StartTime > 0 ? $"StartTime={StartTime.ToString(CultureInfo.InvariantCulture)}"
                : $"DelayTime={DelayTime.ToString(CultureInfo.InvariantCulture)}";
            var columns = Columns > 1 ? $", Columns={Columns}" : "";
            return $"(Type=CREDIT_Flashing, Title={title}, Names={names}, {timing}{columns})";
        }
    }

    /// <summary>
    /// Generates the credits for our custom credits subclass
    /// </summary>
    internal static class CreditsPipeline
    {
        private const string LOG_CATEGORY = "MILAN-Credits";
        private const string CreditsProperty = "milancredits";

        #region Strings
        private static readonly LocalizedString LegendaryEditionMultiplayerTitle = new()
        {
            [MELocalization.INT] = "Legendary Edition Multiplayer",
            [MELocalization.DEU] = "Legendary Edition Multiplayer",
            [MELocalization.ESN] = "Legendary Edition Multiplayer",
            [MELocalization.FRA] = "Multijoueurs Édition Légendaire",
            [MELocalization.ITA] = "Multigiocatore della Legendary Edition",
            [MELocalization.POL] = "Tryb wieloosobowy Edycji Legendarnej",
            [MELocalization.RUS] = "Legendary Edition Multiplayer",
            [MELocalization.JPN] = "Legendary Edition Multiplayer",
        };

        private static readonly LocalizedString BroughtToYouBy = new()
        {
            [MELocalization.INT] = "Brought to you by ME3Tweaks",
            [MELocalization.DEU] = "Präsentiert von ME3Tweaks",
            [MELocalization.ESN] = "Presentada a usted por ME3Tweaks",
            [MELocalization.FRA] = "Présenté par ME3Tweaks",
            [MELocalization.ITA] = "Presentato da ME3Tweaks",
            [MELocalization.POL] = "Zrealizowane przez ME3Tweaks",
            [MELocalization.RUS] = "Сделано командой ME3Tweaks",
            [MELocalization.JPN] = "制作　ME3Tweaks",
        };

        private static readonly LocalizedString ProjectLeadTitle = new()
        {
            [MELocalization.INT] = "Project Lead",
            [MELocalization.DEU] = "Projektleitung",
            [MELocalization.ESN] = "Líder del proyecto",
            [MELocalization.FRA] = "Chef projet",
            [MELocalization.ITA] = "Capo del progetto",
            [MELocalization.POL] = "Kierownik projektu",
            [MELocalization.RUS] = "Руководитель проекта",
            [MELocalization.JPN] = "プロジェクトリード",
        };

        private static readonly LocalizedString TexturesTitle = new()
        {
            [MELocalization.INT] = "Textures",
            [MELocalization.DEU] = "Texturen",
            [MELocalization.ESN] = "Texturas",
            [MELocalization.FRA] = "Textures",
            [MELocalization.ITA] = "Texture",
            [MELocalization.POL] = "Tekstury",
            [MELocalization.RUS] = "Текстуры",
            [MELocalization.JPN] = "テクスチャ",
        };

        private static readonly LocalizedString ModelingTitle = new()
        {
            [MELocalization.INT] = "Modeling",
            [MELocalization.DEU] = "Modellierung",
            [MELocalization.ESN] = "Modelado",
            [MELocalization.FRA] = "Modélisation",
            [MELocalization.ITA] = "Modelli",
            [MELocalization.POL] = "Modelowanie 3D",
            [MELocalization.RUS] = "Модели",
            [MELocalization.JPN] = "モデリング",
        };

        private static readonly LocalizedString AudioTitle = new()
        {
            [MELocalization.INT] = "Audio",
            [MELocalization.DEU] = "Audio",
            [MELocalization.ESN] = "Audio",
            [MELocalization.FRA] = "Audio",
            [MELocalization.ITA] = "Audio",
            [MELocalization.POL] = "Dźwięk",
            [MELocalization.RUS] = "Аудио",
            [MELocalization.JPN] = "オーディオ",
        };

        private static readonly LocalizedString UserInterfaceTitle = new()
        {
            [MELocalization.INT] = "User Interface",
            [MELocalization.DEU] = "Benutzeroberfläche",
            [MELocalization.ESN] = "Interfaz de usuario",
            [MELocalization.FRA] = "Interface utilisateur",
            [MELocalization.ITA] = "Interfaccia utente",
            [MELocalization.POL] = "Interfejs użytkownika",
            [MELocalization.RUS] = "Пользовательский интерфейс",
            [MELocalization.JPN] = "ユーザーインターフェイス",
        };

        private static readonly LocalizedString TechnicalTitle = new()
        {
            [MELocalization.INT] = "Technical",
            [MELocalization.DEU] = "Technisch",
            [MELocalization.ESN] = "Técnico",
            [MELocalization.FRA] = "Technicités",
            [MELocalization.ITA] = "Comparto tecnico",
            [MELocalization.POL] = "Prace techniczne",
            [MELocalization.RUS] = "Техническая разработка",
            [MELocalization.JPN] = "技術",
        };

        private static readonly LocalizedString InfrastructureTitle = new()
        {
            [MELocalization.INT] = "Infrastructure",
            [MELocalization.DEU] = "Infrastruktur",
            [MELocalization.ESN] = "Infraestructura",
            [MELocalization.FRA] = "Infrastructure",
            [MELocalization.ITA] = "Infrastruttura",
            [MELocalization.POL] = "Infrastruktura",
            [MELocalization.RUS] = "Инфрастуктура",
            [MELocalization.JPN] = "インフラ",
        };

        private static readonly LocalizedString ReverseEngineeringTitle = new()
        {
            [MELocalization.INT] = "Reverse Engineering",
            [MELocalization.DEU] = "Reverse Engineering",
            [MELocalization.ESN] = "Ingeniería inversa",
            [MELocalization.FRA] = "Ingénierie inverse",
            [MELocalization.ITA] = "Reverse engineering",
            [MELocalization.POL] = "Inżynieria wsteczna",
            [MELocalization.RUS] = "Реверс-инженеринг",
            [MELocalization.JPN] = "リバースエンジニアリング",
        };

        private static readonly LocalizedString PlaytestingTitle = new()
        {
            [MELocalization.INT] = "Playtesting",
            [MELocalization.DEU] = "Spieltests",
            [MELocalization.ESN] = "Playtesting",
            [MELocalization.FRA] = "Playtesters",
            [MELocalization.ITA] = "Playtesting",
            [MELocalization.POL] = "Testy rozgrywki",
            [MELocalization.RUS] = "Тестирование",
            [MELocalization.JPN] = "プレイテスト",
        };

        private static readonly LocalizedString LocalizationRussianTitle = new()
        {
            [MELocalization.INT] = "Localization - Russian",
            [MELocalization.DEU] = "Lokalisierung - Russisch",
            [MELocalization.ESN] = "Localización - Ruso",
            [MELocalization.FRA] = "Localisation - Russe",
            [MELocalization.ITA] = "Localizzazione - Russo",
            [MELocalization.POL] = "Tłumaczenie na rosyjski",
            [MELocalization.RUS] = "Локализация - Русский",
            [MELocalization.JPN] = "ローカライズ - ロシア語",
        };

        private static readonly LocalizedString LocalizationSpanishTitle = new()
        {
            [MELocalization.INT] = "Localization - Spanish",
            [MELocalization.DEU] = "Lokalisierung - Spanisch",
            [MELocalization.ESN] = "Localización - Español",
            [MELocalization.FRA] = "Localisation - Espagnol",
            [MELocalization.ITA] = "Localizzazione - Spagnolo",
            [MELocalization.POL] = "Tłumaczenie na hiszpański",
            [MELocalization.RUS] = "Локализация - Испанский",
            [MELocalization.JPN] = "ローカライズ - スペイン語",
        };

        private static readonly LocalizedString LocalizationGermanTitle = new()
        {
            [MELocalization.INT] = "Localization - German",
            [MELocalization.DEU] = "Lokalisierung - Deutsch",
            [MELocalization.ESN] = "Localización - Alemán",
            [MELocalization.FRA] = "Localisation - Allemand",
            [MELocalization.ITA] = "Localizzazione - Tedesco",
            [MELocalization.POL] = "Tłumaczenie na niemiecki",
            [MELocalization.RUS] = "Локализация - Немецкий",
            [MELocalization.JPN] = "ローカライズ - ドイツ語",
        };

        private static readonly LocalizedString LocalizationPolishTitle = new()
        {
            [MELocalization.INT] = "Localization - Polish",
            [MELocalization.DEU] = "Lokalisierung - Polnisch",
            [MELocalization.ESN] = "Localización - Polaco",
            [MELocalization.FRA] = "Localisation - Polonais",
            [MELocalization.ITA] = "Localizzazione - Polacco",
            [MELocalization.POL] = "Tłumaczenie na polski",
            [MELocalization.RUS] = "Локализация - Польский",
            [MELocalization.JPN] = "ローカライズ - ポーランド語",
        };

        private static readonly LocalizedString LocalizationItalianTitle = new()
        {
            [MELocalization.INT] = "Localization - Italian",
            [MELocalization.DEU] = "Lokalisierung - Italienisch",
            [MELocalization.ESN] = "Localización - Italiano",
            [MELocalization.FRA] = "Localisation - Italien",
            [MELocalization.ITA] = "Localizzazione - Italiano",
            [MELocalization.POL] = "Tłumaczenie na włoski",
            [MELocalization.RUS] = "Локализация - Итальянский",
            [MELocalization.JPN] = "ローカライズ - イタリア語",
        };

        private static readonly LocalizedString LocalizationJapaneseTitle = new()
        {
            [MELocalization.INT] = "Localization - Japanese",
            [MELocalization.DEU] = "Lokalisierung - Japanisch",
            [MELocalization.ESN] = "Localización - Japonés",
            [MELocalization.FRA] = "Localisation - Japonais",
            [MELocalization.ITA] = "Localizzazione - Giapponese",
            [MELocalization.POL] = "Tłumaczenie na japoński",
            [MELocalization.RUS] = "Локализация - Японский",
            [MELocalization.JPN] = "ローカライズ - 日本語",
        };

        private static readonly LocalizedString LocalizationFrenchTitle = new()
        {
            [MELocalization.INT] = "Localization - French",
            [MELocalization.DEU] = "Lokalisierung - Französisch",
            [MELocalization.ESN] = "Localización - Francés",
            [MELocalization.FRA] = "Localisation - Français",
            [MELocalization.ITA] = "Localizzazione - Francese",
            [MELocalization.POL] = "Tłumaczenie na francuski",
            [MELocalization.RUS] = "Локализация - Французский",
            [MELocalization.JPN] = "ローカライズ - フランス語",
        };

        private static readonly LocalizedString UnofficialPatchTitle = new()
        {
            [MELocalization.INT] = "MP Unofficial Bugfix and Consistency Patch (Mass Effect 3)",
            [MELocalization.RUS] = "Неофициальный патч с исправлением ошибок и согласованности сетевой игры (Mass Effect 3)",
            [MELocalization.FRA] = "MP Unofficial Bugfix and Consistency Patch (Mass Effect 3)",
            [MELocalization.POL] = "Nieoficjalna łatka trybu wieloosobowego poprawiająca błędy i spójność (Mass Effect 3)",
            [MELocalization.DEU] = "MP Unofficial Bugfix and Consistency Patch (Mass Effect 3)",
            [MELocalization.ESN] = "MP Unofficial Bugfix and Consistency Patch (Mass Effect 3)",
            [MELocalization.JPN] = "Mass Effect 3 Multiplayer 非公式バグ修正と整合性修正パッチ",
            [MELocalization.ITA] = "Patch non ufficiale per la correzione di bug e la coerenza in modalità multigiocatore (Mass Effect 3)",
        };

        private static readonly LocalizedString OriginalGameCreditsTitle = new()
        {
            [MELocalization.INT] = "Original Game Credits",
            [MELocalization.JPN] = "オリジナル版のクレジット",
            [MELocalization.POL] = "Twórcy oryginalnej gry",
            [MELocalization.FRA] = "Crédits du jeu original",
            [MELocalization.RUS] = "Оригинальные титры игры",
            [MELocalization.DEU] = "Original-Spielcredits",
            [MELocalization.ESN] = "Créditos del juego originales",
            [MELocalization.ITA] = "Crediti della versione originale",
        };
        #endregion

        /// <summary>
        /// Our team, in display order
        /// </summary>
        private static readonly List<MilanCredit> TeamCredits =
        [
            new(LegendaryEditionMultiplayerTitle, BroughtToYouBy) { StartTime = 1.5f },
            new(ProjectLeadTitle, "Mgamerz"),
            new(TexturesTitle, "Audemus", "starkgate", "Stumpy"),
            new(ModelingTitle, "Stumpy", "naNuke", "clericofshadows"),
            new(AudioTitle, "HenBagle"),
            new(UserInterfaceTitle, "DropTheSquid", "Stumpy", "Mgamerz"),
            new(TechnicalTitle, "SirCxyrtyx", "DropTheSquid", "Stumpy", "naNuke", "HenBagle", "Benefactor", "Kinkojiro", "Mgamerz", "Scottina", "d00t") { Columns = 2 },
            new(InfrastructureTitle, "d00t", "Mgamerz", "Stumpy"),
            new(ReverseEngineeringTitle, "d00t", "Mgamerz", "SirCxyrtyx"),
            new(PlaytestingTitle, "Ody", "Synthian", "beccatoria", "RedLightningN7S", "Herobrine24", "Aznitrous", "Dolphin", "Khaar", "Jenya", "Bibet", "Padme4000", "Voingous", "Evenflow", "Fulicia", "Twilistere") { Columns = 2 },
            new(LocalizationRussianTitle, "ArcViolon"),
            new(LocalizationSpanishTitle, "Stumpy"),
            new(LocalizationGermanTitle, "Herobrine24"),
            new(LocalizationPolishTitle, "Rey"),
            new(LocalizationItalianTitle, "Krozt", "Supremax", "Pampelmo", "Falco"),
            new(LocalizationJapaneseTitle, "Akazonae36"),
            new(LocalizationFrenchTitle, "Loadingue"),
            new(UnofficialPatchTitle, "EyeSpy"),
        ];

        public static void RunPipeline()
        {
            var credits = new List<MilanCredit>(TeamCredits);
            // Add custom appended credits here
            credits.AddRange(ReadImageCredits());
            // Separator credit
            credits.Add(new MilanCredit(OriginalGameCreditsTitle));

            var section = MilanPipelinesShared.ConfigBundle.GetAsset("BioCredits").GetOrAddSection("sfxgamecontent_milan.sfxgui_credits_milan");
            section.Remove(CreditsProperty);
            var property = new CoalesceProperty(CreditsProperty);
            foreach (var credit in credits)
            {
                property.Add(new CoalesceValue(credit.ToConfigValue(), CoalesceParseAction.AddUnique));
            }
            section.AddEntry(property);
            MilanPipelinesShared.CommitConfigBundle();
            MilanLog.Information($"Added {credits.Count} credit(s)", customPrefix: LOG_CATEGORY);
        }

        /// <summary>
        /// Reads the Credits.txt files for banner images
        /// </summary>
        private static List<MilanCredit> ReadImageCredits()
        {
            var imageCredits = new List<MilanCredit>();
            if (!Directory.Exists(ImagePackageBuilder.SourceRoot))
            {
                return imageCredits;
            }

            foreach (var file in Directory.EnumerateFiles(ImagePackageBuilder.SourceRoot, ImagePackageBuilder.CreditsFileName, SearchOption.AllDirectories).Order(StringComparer.OrdinalIgnoreCase))
            {
                var relativePath = Path.GetRelativePath(ImagePackageBuilder.SourceRoot, file);
                var lines = File.ReadAllLines(file).Select(x => x.Trim()).Where(x => x.Length > 0).ToList();
                if (lines.Count < 2)
                {
                    MilanLog.Error($"Skipping {relativePath}, malformed credits file", customPrefix: LOG_CATEGORY);
                    continue;
                }

                // First line is title, remaining is names
                // Need to update this later for localizations of title
                MilanLog.Information($"Credits from {relativePath}: {lines[0]} ({lines.Count - 1} name(s))", customPrefix: LOG_CATEGORY);
                imageCredits.Add(new MilanCredit(new LocalizedString { [MELocalization.INT] = lines[0] }, lines.Skip(1).ToArray()));
            }

            return imageCredits;
        }
    }
}
