using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace AquaHaven
{
    // Saved by number: add new languages at the end.
    public enum Language { English, Spanish }

    // Every text the player reads (#244). The English text is written where it is used, as Say("..."), and is also the
    // key to its translation. A new language needs a word list like Words.Spanish.cs, its name in the enum, a case in
    // ListOf, Name and FromSystem, and nothing else; WordsTests fails while a text lacks a translation. Numbers go in
    // as {0}, {1}.
    public static partial class Words
    {
        public const int Count = 2;
        // English until the game sets it, so tests read the same words on any computer.
        public static Language Language { get; set; }

        static Dictionary<string, string> ListOf(Language language) => language switch
        {
            Language.Spanish => Spanish,
            _ => null,
        };

        // What each language calls itself, for the button that changes it.
        public static string Name(Language language) => language switch
        {
            Language.Spanish => "Español",
            _ => "English",
        };

        public static Language Next(Language language) => (Language)(((int)language + 1) % Count);

        // The phone's language when the game speaks it, English otherwise.
        public static Language FromSystem(SystemLanguage system) => system switch
        {
            SystemLanguage.Spanish or SystemLanguage.Catalan or SystemLanguage.Basque => Language.Spanish,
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

        public static string Say(string english, params object[] values) =>
            string.Format(CultureInfo.InvariantCulture, Say(english), values);
    }
}
