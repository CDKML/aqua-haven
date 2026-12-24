using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The research window (#326), from a card on the start screen that says how long is left and carries a dot when
    // there is something to do. Starting one costs coins (#347). One row per investigation: finished, running, next, or still locked further down the road.
    public sealed partial class CoveHud
    {
        const float StudyTop = 150, StudyStep = 100, DearTime = 4;
        static readonly Color StudyDear = new Color(.66f, .68f, .62f);
        GameObject researchPanel, researchDot;
        Button research, researchGo;
        Image researchPicture, researchFace;
        Color researchGold;
        Text researchNote, researchWords;
        Image[] studyPictures, studyLocks, studyCoins;
        Text[] studyNames, studyNotes, studyStates, studyPrices;
        float researchDearAt = -9;

        public bool ResearchShowing => researchPanel && researchPanel.activeSelf;
        public bool ResearchOffered => research && research.gameObject.activeSelf;
        public bool ResearchDotShowing => researchDot && researchDot.activeSelf;
        public string ResearchLabel => researchNote.text;
        public string ResearchWords => researchWords.text;
        public string StudyPrice(int row) => studyPrices[row].enabled ? studyPrices[row].text : null;
        public string StudyText(int row) => $"{studyNames[row].text} | {studyNotes[row].text} | {StudyState(row)}";
        string StudyState(int row) => row == game.Research.Done && researchGo.gameObject.activeSelf
            ? researchGo.GetComponentInChildren<Text>().text : studyStates[row].text;
        public void PressResearch() => game.Investigate();

        void BuildResearch(Text title)
        {
            var plate = Question("Research window", title, "Research", "", 880, 380, 312, 44);
            researchPanel = plate.parent.gameObject;
            researchWords = plate.Find("Explanation").GetComponent<Text>();
            researchWords.fontSize = researchWords.resizeTextMaxSize = 26;
            BuildPayers(plate);
            int rows = Research.Minutes.Length;
            studyPictures = new Image[rows];
            studyLocks = new Image[rows];
            studyNames = new Text[rows];
            studyNotes = new Text[rows];
            studyStates = new Text[rows];
            studyPrices = new Text[rows];
            studyCoins = new Image[rows];
            for (int i = 0; i < rows; i++)
            {
                float y = StudyTop - i * StudyStep;
                studyPictures[i] = Picture("Study", plate, StudyPicture((Study)i), -415, y, 82, 82);
                studyPictures[i].preserveAspect = true;
                studyLocks[i] = Picture("Lock", plate, padlock ? padlock : padlock = Padlock(128), -378, y - 26, 44, 44);
                studyNames[i] = Caption(plate, "", -65, y + 19, 580, 42, 32);
                studyNotes[i] = Caption(plate, "", -65, y - 21, 580, 36, 25);
                studyNames[i].alignment = studyNotes[i].alignment = TextAnchor.MiddleLeft;
                studyStates[i] = Caption(plate, "", 365, y, 220, 48, 30);
            }
            ShareButton(plate, "Start", 236, 96, 365, StudyTop, PressResearch);
            Gold(plate);
            researchGo = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
            researchFace = researchGo.transform.Find("Face").GetComponent<Image>();
            researchGold = researchFace.color;
            // After the button, so the price is readable on it.
            for (int i = 0; i < rows; i++)
            {
                float y = StudyTop - i * StudyStep - 22;
                studyCoins[i] = Picture("Price coin", plate, Picture(Pic.Coin), 322, y, 34, 34);
                studyPrices[i] = Caption(plate, "", 396, y, 104, 40, 29);
                studyPrices[i].alignment = TextAnchor.MiddleLeft;
                studyPrices[i].fontStyle = FontStyle.Bold;
            }
            ShareButton(plate, "Got it", 300, 88, 0, -376, () => { game.Sound.Click(); ShowResearch(false); });

            research = SmallCard("Research", Say("Research"), () => { game.Sound.Click(); ShowResearch(true); }, out researchNote, out researchPicture);
            if (!upgradeBadge) return;
            researchDot = Instantiate(upgradeBadge, research.transform);
            var box = (RectTransform)researchDot.transform;
            box.anchorMin = box.anchorMax = Vector2.one;
            box.pivot = new Vector2(.5f, .5f);
            box.anchoredPosition = new Vector2(-14, -12);
            box.sizeDelta = new Vector2(38, 38);
            if (researchDot.TryGetComponent(out Image image)) image.color = TabDot;
        }

        // The coins do not reach: say so where the player is looking.
        public void ResearchTooDear() => researchDearAt = Time.unscaledTime;

        public void PayerChosen()
        {
            researchDearAt = -9;
            DrawResearch();
        }

        static string TankName(GameMode mode) => mode switch
        {
            GameMode.Adventure => Say("Sunlit Cove"),
            GameMode.Forest => Say("Emerald Forest"),
            GameMode.Kingdom => Say("Forgotten Kingdom"),
            _ => Say("Relaxed Cove"),
        };

        public void ShowResearch(bool active)
        {
            researchDearAt = -9;
            if (active) game.SuggestPayer();
            ShowQuestion(researchPanel, active);
            DrawResearch();
        }

        Sprite StudyPicture(Study study) => study switch
        {
            Study.Currents => Picture(Pic.Coin),
            Study.Pearls => Picture(Pic.FullGrown),
            Study.Tula => view.TulaPortrait,
            Study.Maps => view.KeepsakeSprite((int)Keepsake.Chest),
            _ => view.KeepsakeSprite((int)Keepsake.Lantern),
        };

        public static string StudyName(Study study) => study switch
        {
            Study.Currents => Say("Slow currents"),
            Study.Pearls => Say("Pearl lore"),
            Study.Tula => Say("New friend: Tula the turtle"),
            Study.Maps => Say("Old maps"),
            _ => Say("Keepsake workshop"),
        };

        static string StudyNote(Study study) => study switch
        {
            Study.Currents => Say("Coins stay on the sand 50% longer"),
            Study.Pearls => Say("Grown Goldies make pearls twice as often"),
            Study.Tula => Say("She digs up pearls and calms frightened fish"),
            Study.Maps => Say("Sunken treasure comes much more often"),
            _ => Say("Keepsakes are ready again in half the time"),
        };

        void DrawResearch()
        {
            if (!AtStart || !ResearchOffered) return;
            var known = game.Research;
            long now = CoveGame.ResearchNow, left = known.Left(now);
            bool ready = known.Ready(now), go = ready || (!known.Running && !known.Complete);
            var study = (Study)Mathf.Min(known.Done, Research.Minutes.Length - 1);
            Set(researchNote, ready ? Say("Research ready!") : known.Complete ? Say("Done")
                : known.Running ? StudyName(study) + "  \u00b7  " + Research.Clock(left) : StudyName(study));
            researchPicture.sprite = StudyPicture(study);
            // Only when a tap would do something.
            bool dot = ready || game.CanResearch;
            if (researchDot && researchDot.activeSelf != dot) researchDot.SetActive(dot);
            if (!ResearchShowing) return;
            float dear = Time.unscaledTime - researchDearAt;
            bool paying = !known.Running && !known.Complete;
            DrawPayers(paying, 1 - Mathf.Clamp01(dear / WalletShakes));
            Set(researchWords, dear < DearTime ? Say("Not enough coins in {0} yet. Play a little more and come back!", TankName(game.Payer))
                : Say(paying && PayersShown > 1 ? "Works in all your aquariums. Choose which one pays:"
                    : "Works in all your aquariums. It goes on while the game is closed."));
            // With nothing to pay, the words take the middle of the free space.
            researchWords.rectTransform.anchoredPosition = new Vector2(0, paying ? 312 : 270);
            researchWords.color = dear < DearTime ? WalletShort : Cream;
            for (int i = 0; i < studyNames.Length; i++)
            {
                bool ahead = i > known.Done, priced = ahead || (i == known.Done && !known.Running);
                studyPrices[i].enabled = studyCoins[i].enabled = priced;
                if (priced) Set(studyPrices[i], Research.Prices[i].ToString("N0", Numbers));
                studyPrices[i].color = ahead ? new Color(Cream.r, Cream.g, Cream.b, .6f) : researchGo.GetComponentInChildren<Text>(true).color;
                studyCoins[i].color = ahead ? new Color(1, 1, 1, .6f) : Color.white;
                studyStates[i].rectTransform.anchoredPosition = new Vector2(365, StudyTop - i * StudyStep + (priced ? 20 : 0));
                studyLocks[i].enabled = ahead;
                studyPictures[i].color = ahead ? LockedTint : Color.white;
                studyNames[i].color = new Color(Cream.r, Cream.g, Cream.b, ahead ? .6f : 1);
                studyNotes[i].color = new Color(Cream.r, Cream.g, Cream.b, ahead ? .5f : .85f);
                Set(studyNames[i], StudyName((Study)i));
                Set(studyNotes[i], StudyNote((Study)i));
                Set(studyStates[i], i < known.Done ? Say("Done") : ahead ? Research.Duration(Research.Minutes[i] * 60L)
                    : go ? "" : Research.Clock(left));
            }
            if (researchGo.gameObject.activeSelf != go) researchGo.gameObject.SetActive(go);
            if (!go) return;
            ((RectTransform)researchGo.transform).anchoredPosition = new Vector2(365, StudyTop - known.Done * StudyStep);
            researchFace.color = ready || game.CanPay ? researchGold : StudyDear;
            var label = researchGo.GetComponentInChildren<Text>();
            label.rectTransform.anchoredPosition = new Vector2(0, ready ? 2 : 18);
            label.fontSize = label.resizeTextMaxSize = ready ? 32 : 26;
            Set(label, ready ? Say("Collect") : Say("Start: {0}", Research.Duration(Research.Minutes[known.Done] * 60L)));
        }

        static void Set(Text text, string words)
        {
            if (text.text != words) text.text = words;
        }
    }
}
