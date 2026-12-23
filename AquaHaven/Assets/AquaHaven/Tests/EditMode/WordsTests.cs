using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven.Tests
{
    // Every text the player can read has a translation (#244).
    public sealed class WordsTests
    {
        // Samples the game overwrites before anyone sees them, and names that stay the same.
        static readonly HashSet<string> NotTranslated = new HashSet<string>
        {
            "Goldie", "Goldies", "Lumi", "Koro", "Bloo", "Aqua Haven", "Goldie  2D", "X", "Adventure", "ADVENTURE", "Cove",
            "Choose how to play", "Motion", "Speed", "Raise 3 Goldies    1 / 3", "1 → 2 pellets in the water at once",
            "Cozy and endless. Raise your fish at your own pace; none is ever lost.",
            "The Sunlit Cove story: guard your fish from Chomper and restore the reef.",
        };

        [TearDown] public void English() => Words.Language = Language.English;

        static IEnumerable<Language> Translations()
        {
            for (int i = 1; i < Words.Count; i++) yield return (Language)i;
        }

        [TestCaseSource(nameof(Translations))]
        public void EveryTextInTheCodeIsTranslated(Language language)
        {
            var missing = new List<string>();
            int found = 0;
            foreach (string file in Directory.GetFiles("Assets/AquaHaven/Runtime", "*.cs", SearchOption.AllDirectories))
                foreach (Match said in Regex.Matches(File.ReadAllText(file), @"\bSay\(""((?:[^""\\]|\\.)*)"""))
                {
                    found++;
                    string english = Regex.Unescape(said.Groups[1].Value);
                    if (english != "..." && !Words.Has(language, english)) missing.Add(Path.GetFileName(file) + ": " + english);
                }
            Assert.Greater(found, 100);
            Assert.IsEmpty(missing);
        }

        [TestCaseSource(nameof(Translations))]
        public void EveryTextInTheHudAndTheGoalsIsTranslated(Language language)
        {
            var missing = new List<string>();
            var hud = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/AquaHaven/Content/Prefabs/HUD.prefab");
            foreach (var text in hud.GetComponentsInChildren<Text>(true))
                if (Regex.IsMatch(text.text, "[A-Za-z]") && !NotTranslated.Contains(text.text) && !Words.Has(language, text.text))
                    missing.Add("HUD: " + text.text);
            foreach (string id in AssetDatabase.FindAssets("t:MissionList"))
            {
                var goals = AssetDatabase.LoadAssetAtPath<MissionList>(AssetDatabase.GUIDToAssetPath(id));
                for (int i = 0; i < goals.Count; i++)
                    foreach (string words in new[] { goals[i].goal, goals[i].tip })
                        if (!string.IsNullOrEmpty(words) && !Words.Has(language, words)) missing.Add(goals.name + ": " + words);
            }
            foreach (string words in new[] { CoveHud.AgeText, CoveHud.ShareText })
                if (!Words.Has(language, words)) missing.Add(words);
            Assert.IsEmpty(missing);
        }

        [Test] public void TranslationsKeepTheirNumbers()
        {
            foreach (var pair in Words.Spanish)
            {
                Assert.IsNotEmpty(pair.Value, pair.Key);
                foreach (string number in new[] { "{0}", "{1}", "{2}", "{3}" })
                    Assert.AreEqual(pair.Key.Contains(number), pair.Value.Contains(number), pair.Key);
            }
        }

        [Test] public void TheGameSpeaksThePhonesLanguageOrEnglish()
        {
            Assert.AreEqual(Language.Spanish, Words.FromSystem(SystemLanguage.Spanish));
            Assert.AreEqual(Language.English, Words.FromSystem(SystemLanguage.English));
            Assert.AreEqual(Language.English, Words.FromSystem(SystemLanguage.Japanese));
        }

        [Test] public void SaysTheSameTextInEachLanguage()
        {
            Assert.AreEqual("4 s left", Words.Say("{0} s left", 4));
            Words.Language = Language.Spanish;
            Assert.AreEqual("Quedan 4 s", Words.Say("{0} s left", 4));
            Assert.AreEqual("Not a text", Words.Say("Not a text"), "falls back to English");
            Assert.AreEqual(Language.English, Words.Next(Language.Spanish), "the button comes back around");
        }
    }
}
