using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

namespace ObraDinnSubtitleLanguageTag
{
    internal enum SpokenLanguage
    {
        Russian,
        Hindi,
        Formosan,
        Swedish,
        Danish,
        ItalianWord,
        GermanWord
    }

    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.custom.obradinn.subtitlelanguagetag";
        public const string PluginName = "Subtitle Language Tag";
        public const string PluginVersion = "1.0.0";

        internal static ManualLogSource Log;

        internal static ConfigEntry<bool> CfgEnabled;
        internal static ConfigEntry<bool> CfgTagForeignWordsInEnglish;
        internal static ConfigEntry<string> CfgTagLanguageMode;

        internal static ConfigEntry<string> CfgZhRussian;
        internal static ConfigEntry<string> CfgZhHindi;
        internal static ConfigEntry<string> CfgZhFormosan;
        internal static ConfigEntry<string> CfgZhSwedish;
        internal static ConfigEntry<string> CfgZhDanish;
        internal static ConfigEntry<string> CfgZhItalianWord;
        internal static ConfigEntry<string> CfgZhGermanWord;

        internal static ConfigEntry<string> CfgEnRussian;
        internal static ConfigEntry<string> CfgEnHindi;
        internal static ConfigEntry<string> CfgEnFormosan;
        internal static ConfigEntry<string> CfgEnSwedish;
        internal static ConfigEntry<string> CfgEnDanish;
        internal static ConfigEntry<string> CfgEnItalianWord;
        internal static ConfigEntry<string> CfgEnGermanWord;

        private static readonly FieldInfo StringsDictField = AccessTools.Field(typeof(Lang), "stringsDict");
        private static readonly FieldInfo LangPackField = AccessTools.Field(typeof(Lang), "langPack");

        // All 29 pure non-English spoken lines + 2 English lines containing explicit foreign words
        private static readonly Dictionary<string, SpokenLanguage> DialogLanguageMap = new Dictionary<string, SpokenLanguage>
        {
            // Russian (3 lines)
            { "dialog_d1_m0_am", SpokenLanguage.Russian },
            { "dialog_d1_m0_ar", SpokenLanguage.Russian },
            { "dialog_d3_m1_aa", SpokenLanguage.Russian },

            // Hindi (3 lines)
            { "dialog_d1_m0_aa", SpokenLanguage.Hindi },
            { "dialog_d1_m0_ba", SpokenLanguage.Hindi },
            { "dialog_d1_m0_ca", SpokenLanguage.Hindi },

            // Formosan / Taiwanese Hokkien (20 lines)
            { "dialog_d2_m1_da", SpokenLanguage.Formosan },
            { "dialog_d2_m1_ea", SpokenLanguage.Formosan },
            { "dialog_d2_m2_ca", SpokenLanguage.Formosan },
            { "dialog_d2_m2_da", SpokenLanguage.Formosan },
            { "dialog_d3_m0_ga", SpokenLanguage.Formosan },
            { "dialog_d3_m0_ha", SpokenLanguage.Formosan },
            { "dialog_d3_m0_ia", SpokenLanguage.Formosan },
            { "dialog_d3_m0_ja", SpokenLanguage.Formosan },
            { "dialog_d3_m1_ca", SpokenLanguage.Formosan },
            { "dialog_d3_m1_da", SpokenLanguage.Formosan },
            { "dialog_d3_m1_ia", SpokenLanguage.Formosan },
            { "dialog_d3_m2_ar", SpokenLanguage.Formosan },
            { "dialog_d3_m3_aa", SpokenLanguage.Formosan },
            { "dialog_d3_m3_ba", SpokenLanguage.Formosan },
            { "dialog_d3_m4_aa", SpokenLanguage.Formosan },
            { "dialog_d4_m0_ea", SpokenLanguage.Formosan },
            { "dialog_d4_m0_fa", SpokenLanguage.Formosan },
            { "dialog_d4_m0_ga", SpokenLanguage.Formosan },
            { "dialog_d4_m0_ha", SpokenLanguage.Formosan },
            { "dialog_d4_m0_ia", SpokenLanguage.Formosan },

            // Swedish (2 lines)
            { "dialog_d4_m3_ka", SpokenLanguage.Swedish },
            { "dialog_d7_m0_ca", SpokenLanguage.Swedish },

            // Danish (1 line)
            { "dialog_d5_m2_a5", SpokenLanguage.Danish },

            // English sentences containing an explicit foreign word (2 lines, optional)
            { "dialog_d2_m0_fa", SpokenLanguage.ItalianWord }, // "Signor Nichols, is that you?"
            { "dialog_d8_m0_ea", SpokenLanguage.GermanWord }   // "Verdammt! The beast is dead?"
        };

        private Harmony _harmony;

        private void Awake()
        {
            Log = Logger;

            CfgEnabled = Config.Bind("General", "Enabled", true,
                "是否启用非英语字幕语种标注 / Enable subtitle language tags.");

            CfgTagForeignWordsInEnglish = Config.Bind("General", "TagForeignWordsInEnglish", true,
                "是否也标注夹杂外语词汇的英语句子（Signor 意大利语 / Verdammt 德语）");

            CfgTagLanguageMode = Config.Bind("General", "TagLanguageMode", "auto",
                "标注文字语言：auto（跟随游戏语言）、zh（强制中文标注）、en（强制英文标注）");

            // All default Chinese characters below are verified present in both vanilla fonts and ObraDinn-CN_Refined subset fonts.
            CfgZhRussian     = Config.Bind("ChineseTags", "Russian",     "（俄语）",     "俄语标注文字");
            CfgZhHindi       = Config.Bind("ChineseTags", "Hindi",       "（印地语）",   "印地语标注文字");
            CfgZhFormosan    = Config.Bind("ChineseTags", "Formosan",    "（台湾话）",   "台湾闽南语（福尔摩莎）标注文字");
            CfgZhSwedish     = Config.Bind("ChineseTags", "Swedish",     "（瑞典语）",   "瑞典语标注文字");
            CfgZhDanish      = Config.Bind("ChineseTags", "Danish",      "（丹麦语）",   "丹麦语标注文字");
            CfgZhItalianWord = Config.Bind("ChineseTags", "ItalianWord", "（意大利语词）", "夹杂意大利语词汇标注文字");
            CfgZhGermanWord  = Config.Bind("ChineseTags", "GermanWord",  "（德语词）",   "夹杂德语词汇标注文字");

            CfgEnRussian     = Config.Bind("EnglishTags", "Russian",     "(Russian) ",          "Russian tag");
            CfgEnHindi       = Config.Bind("EnglishTags", "Hindi",       "(Hindi) ",            "Hindi tag");
            CfgEnFormosan    = Config.Bind("EnglishTags", "Formosan",    "(Formosan Hokkien) ", "Formosan Hokkien tag");
            CfgEnSwedish     = Config.Bind("EnglishTags", "Swedish",     "(Swedish) ",          "Swedish tag");
            CfgEnDanish      = Config.Bind("EnglishTags", "Danish",      "(Danish) ",           "Danish tag");
            CfgEnItalianWord = Config.Bind("EnglishTags", "ItalianWord", "(Italian word) ",     "Italian word tag");
            CfgEnGermanWord  = Config.Bind("EnglishTags", "GermanWord",  "(German word) ",      "German word tag");

            _harmony = new Harmony(PluginGuid);
            _harmony.PatchAll(typeof(LangLoadPatch));

            Log.LogInfo(PluginName + " " + PluginVersion + " loaded!");

            // In case Lang was already loaded before Awake
            if (Lang.isLoaded)
            {
                ApplyTags();
            }
        }

        private void OnDestroy()
        {
            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
            }
        }

        private static bool ShouldUseChineseTags(string langCode)
        {
            string mode = (CfgTagLanguageMode.Value ?? "auto").Trim().ToLowerInvariant();
            if (mode == "zh") return true;
            if (mode == "en") return false;
            return !string.IsNullOrEmpty(langCode) && langCode.StartsWith("zh", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetTagText(SpokenLanguage lang, bool useChinese)
        {
            if (useChinese)
            {
                switch (lang)
                {
                    case SpokenLanguage.Russian:     return CfgZhRussian.Value;
                    case SpokenLanguage.Hindi:       return CfgZhHindi.Value;
                    case SpokenLanguage.Formosan:    return CfgZhFormosan.Value;
                    case SpokenLanguage.Swedish:     return CfgZhSwedish.Value;
                    case SpokenLanguage.Danish:      return CfgZhDanish.Value;
                    case SpokenLanguage.ItalianWord: return CfgZhItalianWord.Value;
                    case SpokenLanguage.GermanWord:  return CfgZhGermanWord.Value;
                }
            }
            else
            {
                switch (lang)
                {
                    case SpokenLanguage.Russian:     return CfgEnRussian.Value;
                    case SpokenLanguage.Hindi:       return CfgEnHindi.Value;
                    case SpokenLanguage.Formosan:    return CfgEnFormosan.Value;
                    case SpokenLanguage.Swedish:     return CfgEnSwedish.Value;
                    case SpokenLanguage.Danish:      return CfgEnDanish.Value;
                    case SpokenLanguage.ItalianWord: return CfgEnItalianWord.Value;
                    case SpokenLanguage.GermanWord:  return CfgEnGermanWord.Value;
                }
            }
            return string.Empty;
        }

        internal static void ApplyTags()
        {
            if (CfgEnabled == null || !CfgEnabled.Value)
            {
                return;
            }

            if (StringsDictField == null)
            {
                Log.LogError("Could not find Lang.stringsDict via reflection.");
                return;
            }

            var stringsDict = StringsDictField.GetValue(null) as Dictionary<string, string>;
            if (stringsDict == null || stringsDict.Count == 0)
            {
                return;
            }

            string langCode = string.Empty;
            if (LangPackField != null)
            {
                var pack = LangPackField.GetValue(null) as LangPack;
                if (pack != null && pack.code != null)
                {
                    langCode = pack.code;
                }
            }

            bool useChinese = ShouldUseChineseTags(langCode);
            bool includeForeignWords = CfgTagForeignWordsInEnglish.Value;
            int taggedCount = 0;

            foreach (KeyValuePair<string, SpokenLanguage> kv in DialogLanguageMap)
            {
                SpokenLanguage spoken = kv.Value;
                if (!includeForeignWords &&
                    (spoken == SpokenLanguage.ItalianWord || spoken == SpokenLanguage.GermanWord))
                {
                    continue;
                }

                string original;
                if (!stringsDict.TryGetValue(kv.Key, out original) || string.IsNullOrEmpty(original))
                {
                    continue;
                }

                string tag = GetTagText(spoken, useChinese);
                if (string.IsNullOrEmpty(tag))
                {
                    continue;
                }

                int pipeIndex = original.IndexOf('|');
                if (pipeIndex >= 0)
                {
                    // Bilingual format: "<Foreign Original> | <Translation>"
                    // Place tag right in front of the translation part.
                    string left = original.Substring(0, pipeIndex).TrimEnd();
                    string right = original.Substring(pipeIndex + 1).TrimStart();
                    if (!right.StartsWith(tag, StringComparison.Ordinal))
                    {
                        stringsDict[kv.Key] = left + " | " + tag + right;
                        taggedCount++;
                    }
                }
                else
                {
                    // Monolingual format (e.g., pure Chinese pack or English line with foreign word)
                    if (!original.StartsWith(tag, StringComparison.Ordinal))
                    {
                        stringsDict[kv.Key] = tag + original;
                        taggedCount++;
                    }
                }
            }

            Log.LogInfo(string.Format("Applied language tags to {0} subtitle lines (game lang='{1}', zhTags={2}).",
                taggedCount, langCode, useChinese));
        }

        [HarmonyPatch(typeof(Lang), "Load", new[] { typeof(string) })]
        internal static class LangLoadPatch
        {
            [HarmonyPostfix]
            private static void Postfix()
            {
                try
                {
                    ApplyTags();
                }
                catch (Exception ex)
                {
                    if (Log != null)
                    {
                        Log.LogError("Failed to apply subtitle language tags: " + ex);
                    }
                }
            }
        }
    }
}
