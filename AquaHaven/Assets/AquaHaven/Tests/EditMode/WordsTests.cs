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
            "Goldie", "Goldies", "Lumi", "Koro", "Bloo", "Momo", "Aqua Haven", "Goldie  2D", "X", "Adventure", "Cove",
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
            foreach (string words in new[] { CoveHud.AgeText, CoveHud.ShareText, CoveHud.UpdateTitle, CoveHud.UpdateText, "Update now", "Later",
                CoveHud.JoinText, CoveHud.ScoreText, CoveHud.NameText, CoveHud.NameRefused, CoveHud.ReportText, CoveHud.BoardProblem,
                "Username (optional)", "Username", "Your username", "Save", "Report", "Hide this username?", "Hide", "Hide and report", "You" })
                if (!Words.Has(language, words)) missing.Add(words);
            Assert.IsEmpty(missing);
        }

        [TestCaseSource(nameof(Translations))]
        public void TranslationsKeepTheirNumbers(Language language)
        {
            foreach (var pair in Words.ListOf(language))
            {
                Assert.IsNotEmpty(pair.Value, pair.Key);
                foreach (string form in pair.Value.Split('|'))
                foreach (string number in new[] { "{0}", "{1}", "{2}", "{3}" })
                    Assert.AreEqual(pair.Key.Contains(number), form.Contains(number), pair.Key);
            }
        }

        // Text saved in the wrong encoding turns one accented letter into two odd ones.
        [Test] public void NoTextIsGarbled()
        {
            var garbled = new List<string>();
            foreach (string file in Directory.GetFiles("Assets/AquaHaven/Runtime", "*.cs", SearchOption.AllDirectories))
                foreach (Match odd in Regex.Matches(File.ReadAllText(file), @"[\u00C2\u00C3][\u0080-\u00BF]|\u00E2[\u0080-\u00BF\u20AC\u2020]|\uFFFD"))
                    garbled.Add(Path.GetFileName(file) + " at " + odd.Index);
            Assert.IsEmpty(garbled);
        }

        [Test] public void TheGameSpeaksThePhonesLanguageOrEnglish()
        {
            Assert.AreEqual(Language.Spanish, Words.FromSystem(SystemLanguage.Spanish));
            Assert.AreEqual(Language.Italian, Words.FromSystem(SystemLanguage.Italian));
            Assert.AreEqual(Language.English, Words.FromSystem(SystemLanguage.English));
            Assert.AreEqual(Language.English, Words.FromSystem(SystemLanguage.Japanese));
        }

        [Test] public void SaysTheSameTextInEachLanguage()
        {
            Assert.AreEqual("4 s left", Words.Say("{0} s left", 4));
            Words.Language = Language.Spanish;
            Assert.AreEqual("Quedan 4 s", Words.Say("{0} s left", 4));
            Assert.AreEqual("Not a text", Words.Say("Not a text"), "falls back to English");
        }

        [Test] public void OneAndManyReadDifferently()
        {
            Words.Language = Language.Italian;
            Assert.AreEqual("Manca 1 s", Words.Say("{0} s left", 1));
            Assert.AreEqual("Mancano 3 s", Words.Say("{0} s left", 3));
            Assert.AreEqual("Ogni spinta vale 1 tocco", Words.Say("Each shove counts as {0} taps", "1"), "numbers already written out count too");
            Assert.AreEqual("Ogni spinta vale 1,5 tocchi", Words.Say("Each shove counts as {0} taps", "1,5"));
        }

        [Test] public void NumbersAreWrittenAsEachLanguageDoes()
        {
            Assert.AreEqual("8,850", 8850.ToString("N0", Words.Numbers));
            Words.Language = Language.Italian;
            Assert.AreEqual("8.850", 8850.ToString("N0", Words.Numbers));
            Assert.AreEqual("2,5", 2.5f.ToString("0.##", Words.Numbers));
        }

        // Every language says every text the others do, and nothing left over from an old version.
        [TestCaseSource(nameof(Translations))]
        public void LanguagesHaveTheSameTexts(Language language)
        {
            CollectionAssert.AreEquivalent(Words.Spanish.Keys, Words.ListOf(language).Keys);
        }
    }
}
