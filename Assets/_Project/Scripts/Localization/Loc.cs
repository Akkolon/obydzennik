using System;
using System.Collections.Generic;
using UnityEngine;

namespace Obydzennik
{
    public static class Loc
    {
        public const string ResourcePath = "Localization/strings";

        private static readonly int LanguageCount = Enum.GetValues(typeof(Language)).Length;
        private static Dictionary<string, string[]> table;

        public static event Action Changed;

        public static Language Current => GameSettings.Language;

        public static IReadOnlyDictionary<string, string[]> Table => table ??= Load();

        public static void SetLanguage(Language language)
        {
            if (language == GameSettings.Language) return;
            GameSettings.Language = language;
            Changed?.Invoke();
        }

        public static string Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key)) return string.Empty;
            if (!Table.TryGetValue(key.Trim(), out var values)) return key;
            var value = values[(int)Current];
            if (!string.IsNullOrEmpty(value)) return value;
            value = values[(int)Language.Russian];
            return string.IsNullOrEmpty(value) ? key : value;
        }

        public static string Format(string key, params object[] args)
        {
            var pattern = Get(key);
            try
            {
                return string.Format(pattern, args);
            }
            catch (FormatException)
            {
                Debug.LogWarning($"Loc: неверный формат строки '{key}'");
                return pattern;
            }
        }

        public static bool Has(string key) => !string.IsNullOrWhiteSpace(key) && Table.ContainsKey(key.Trim());

        public static void Reload()
        {
            table = null;
            Changed?.Invoke();
        }

        private static Dictionary<string, string[]> Load()
        {
            var result = new Dictionary<string, string[]>();
            var asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
            {
                Debug.LogError($"Loc: не найден файл Resources/{ResourcePath}.txt");
                return result;
            }

            var lines = asset.text.Split('\n');
            for (var i = 1; i < lines.Length; i++)
            {
                var line = lines[i].TrimEnd('\r');
                if (string.IsNullOrWhiteSpace(line) || line.StartsWith("#")) continue;
                var cells = line.Split('\t');
                var key = cells[0].Trim();
                if (key.Length == 0) continue;
                var values = new string[LanguageCount];
                for (var l = 0; l < LanguageCount; l++)
                {
                    values[l] = l + 1 < cells.Length ? cells[l + 1].Trim().Replace("\\n", "\n") : string.Empty;
                }

                if (result.ContainsKey(key)) Debug.LogWarning($"Loc: ключ '{key}' встречается дважды");
                result[key] = values;
            }

            return result;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            table = null;
            Changed = null;
        }
    }
}
