using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The research window (#326), from a button on the start screen that says how long is left and carries a dot when
    // there is something to do. One row per investigation: finished, running, next, or still locked further down the road.
    public sealed partial class CoveHud
    {
        const float StudyTop = 206, StudyStep = 110;
        GameObject researchPanel, researchDot;
        Button research, researchGo;
        Image[] studyPictures, studyLocks;
        Text[] studyNames, studyNotes, studyStates;

        public bool ResearchShowing => researchPanel && researchPanel.activeSelf;
        public bool ResearchOffered => research && research.gameObject.activeSelf;
        public bool ResearchDotShowing => researchDot && researchDot.activeSelf;
        public string ResearchLabel => research.GetComponentInChildren<Text>().text;
        public string StudyText(int row) => $"{studyNames[row].text} | {studyNotes[row].text} | {StudyState(row)}";
        string StudyState(int row) => row == game.Research.Done && researchGo.gameObject.activeSelf
            ? researchGo.GetComponentInChildren<Text>().text : studyStates[row].text;
        public void PressResearch() => game.Investigate();

        void BuildResearch(Text title)
        {
            var plate = Question("Research window", title, "Research", "Start an investigation and come back later. It goes on while the game is closed.",
                870, 372, 304, 44);
            researchPanel = plate.parent.gameObject;
            plate.Find("Explanation").GetComponent<Text>().fontSize = 26;
            int rows = Research.Minutes.Length;
            studyPictures = new Image[rows];
            studyLocks = new Image[rows];
            studyNames = new Text[rows];
            studyNotes = new Text[rows];
            studyStates = new Text[rows];
            for (int i = 0; i < rows; i++)
            {
                float y = StudyTop - i * StudyStep;
                studyPictures[i] = Picture("Study", plate, StudyPicture((Study)i), -415, y, 88, 88);
                studyPictures[i].preserveAspect = true;
                studyLocks[i] = Picture("Lock", plate, padlock ? padlock : padlock = Padlock(128), -378, y - 26, 44, 44);
                studyNames[i] = Caption(plate, "", -65, y + 19, 580, 42, 32);
                studyNotes[i] = Caption(plate, "", -65, y - 21, 580, 36, 25);
                studyNames[i].alignment = studyNotes[i].alignment = TextAnchor.MiddleLeft;
                studyStates[i] = Caption(plate, "", 365, y, 220, 48, 30);
            }
            ShareButton(plate, "Start", 220, 88, 365, StudyTop, PressResearch);
            Gold(plate);
            researchGo = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
            ShareButton(plate, "Got it", 300, 88, 0, -368, () => { game.Sound.Click(); ShowResearch(false); });

            if (!upgradeBadge) return;
            researchDot = Instantiate(upgradeBadge, research.transform);
            var box = (RectTransform)researchDot.transform;
            box.anchorMin = box.anchorMax = Vector2.one;
            box.pivot = new Vector2(.5f, .5f);
            box.anchoredPosition = new Vector2(-14, -12);
            box.sizeDelta = new Vector2(38, 38);
            if (researchDot.TryGetComponent(out Image image)) image.color = TabDot;
        }

        // Made with the start screen, before the button it copies turns red.
        void ResearchButton() => research = StartButton("Research", Say("Research"), () => { game.Sound.Click(); ShowResearch(true); });

        public void ShowResearch(bool active)
        {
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

        static string StudyName(Study study) => study switch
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
            string label = ready ? Say("Research ready!") : known.Running ? Say("Research: {0}", Research.Duration(left)) : Say("Research");
            var text = research.GetComponentInChildren<Text>();
            if (text.text != label) text.text = label;
            if (researchDot && researchDot.activeSelf != go) researchDot.SetActive(go);
            if (!ResearchShowing) return;
            for (int i = 0; i < studyNames.Length; i++)
            {
                bool ahead = i > known.Done;
                studyLocks[i].enabled = ahead;
                studyPictures[i].color = ahead ? LockedTint : Color.white;
                studyNames[i].color = new Color(Cream.r, Cream.g, Cream.b, ahead ? .6f : 1);
                studyNotes[i].color = new Color(Cream.r, Cream.g, Cream.b, ahead ? .5f : .85f);
                Set(studyNames[i], StudyName((Study)i));
                Set(studyNotes[i], StudyNote((Study)i));
                Set(studyStates[i], i < known.Done ? Say("Done") : ahead ? Research.Duration(Research.Minutes[i] * 60L)
                    : go ? "" : Research.Duration(left));
            }
            if (researchGo.gameObject.activeSelf != go) researchGo.gameObject.SetActive(go);
            if (!go) return;
            ((RectTransform)researchGo.transform).anchoredPosition = new Vector2(365, StudyTop - known.Done * StudyStep);
            Set(researchGo.GetComponentInChildren<Text>(), ready ? Say("Collect") : Say("Start: {0}", Research.Duration(Research.Minutes[known.Done] * 60L)));
        }

        static void Set(Text text, string words)
        {
            if (text.text != words) text.text = words;
        }
    }
}
