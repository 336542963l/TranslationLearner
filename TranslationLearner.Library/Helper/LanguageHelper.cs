using System.Collections.Generic;
using System.Linq;

namespace TranslationLearner.Library.Helpers
{
    public static class LanguageHelper
    {
        public static readonly Dictionary<string, string> Languages = new()
        {
            { "en", "English" },
            { "zh-CN", "中文(简体)" },
            { "zh-TW", "中文(繁體)" },
            { "ja", "日本語" },
            { "ko", "한국어" },
            { "fr", "Français" },
            { "de", "Deutsch" },
            { "es", "Español" },
            { "ru", "Русский" },
            { "ar", "العربية" },
            { "it", "Italiano" },
            { "pt", "Português" }
        };

        public static string GetLanguageName(string code)
        {
            return Languages.TryGetValue(code, out var name) ? name : code;
        }

        public static string[] GetLanguageCodes()
        {
            return Languages.Keys.ToArray();
        }

        public static string[] GetLanguageNames()
        {
            return Languages.Values.ToArray();
        }

        public static string GetCodeFromName(string name)
        {
            return Languages.FirstOrDefault(x => x.Value == name).Key ?? "en";
        }

        public static bool IsValidLanguageCode(string code)
        {
            return Languages.ContainsKey(code);
        }

        public static bool IsValidLanguageName(string name)
        {
            return Languages.ContainsValue(name);
        }
    }
}