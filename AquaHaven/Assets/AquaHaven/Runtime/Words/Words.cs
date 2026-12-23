using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace AquaHaven
{
    // Saved by number: add new languages at the end.
    public enum Language { English, Spanish, Italian }

    // Every text the player reads (#244). The English text is written where it is used, as Say("..."), and is also the
    // key to its translation. A new language needs a word list like Words.Spanish.cs, its name in the enum, a case in
    // ListOf, Name, FromSystem and, for other plurals, FormOf; WordsTests fails while a text lacks a translation. Numbers
    // go in as {0}, {1}. A translation that changes with its first number gives each form in order, split by |.
    public static partial class Words
    {
        public const int Count = 3;
        // English until the game sets it, so tests read the same words on any computer.
        public static Language Language { get; set; }

        public static Dictionary<string, string> ListOf(Language language) => language switch
        {
            Language.Spanish => Spanish,
            Language.Italian => Italian,
            _ => null,
        };

        // What each language calls itself, for the button that changes it.
        public static string Name(Language language) => language switch
        {
            Language.Spanish => "Español",
            Language.Italian => "Italiano",
            _ => "English",
        };

        // How numbers are written: 1,234.5 in English and 1.234,5 in the others so far. Not the phone's own setting, so one
        // screen never mixes the two.
        static readonly NumberFormatInfo Comma = new NumberFormatInfo { NumberGroupSeparator = ".", NumberDecimalSeparator = "," };
        public static NumberFormatInfo Numbers => Language == Language.English ? NumberFormatInfo.InvariantInfo : Comma;

        // Which plural form a number takes: one and many here. Polish or Russian would have three.
        static int FormOf(Language language, decimal number) => language switch
        {
            _ => number == 1 ? 0 : 1,
        };

        // The phone's language when the game speaks it, English otherwise.
        public static Language FromSystem(SystemLanguage system) => system switch
        {
            SystemLanguage.Spanish or SystemLanguage.Catalan or SystemLanguage.Basque => Language.Spanish,
            SystemLanguage.Italian => Language.Italian,
            _ => Language.English,
        };

        public static bool Has(Language language, string english)
        {
            var list = ListOf(language);
            return list == null || list.ContainsKey(english);
        }

        // Texts said without a translation, for tests.
        public static readonly HashSet<string> Untranslated = new HashSet<string>();

        public static string Say(string english)
        {
            var list = ListOf(Language);
            if (list == null || string.IsNullOrEmpty(english)) return english;
            if (list.TryGetValue(english, out string said)) return said;
            Untranslated.Add(english);
            return english;
        }

        public static string Say(string english, params object[] values)
        {
            string said = Say(english);
            if (Language != Language.English && said.Contains("|")) said = Form(said, values);
            return string.Format(Numbers, said, values);
        }

        static string Form(string said, object[] values)
        {
            var forms = said.Split('|');
            string first = System.Convert.ToString(values[0], Numbers);
            int form = decimal.TryParse(first, NumberStyles.Number, Numbers, out decimal number)
                ? FormOf(Language, number) : forms.Length - 1;
            return forms[System.Math.Min(form, forms.Length - 1)];
        }
    }
}
