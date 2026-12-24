using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Keeps the start screen to its six cards (#347). The leaderboard is a trophy in the corner, and one button beside it
    // opens a small menu with everything that is not a place to play: how to play, the language, leaving, and the test option.
    public sealed partial class CoveHud
    {
        const float CornerSize = 92, CornerStep = 108, CornerY = 372, SmallHeight = 150, SmallY = -262, StartMenuStep = 108;
        GameObject startMenu;
        Button startMenuButton;

        public bool StartMenuShowing => startMenu && startMenu.activeSelf;

        void BuildCorner()
        {
            leaderboard = CornerButton("Leaderboard", MenuIcons.Trophy, OpenLeaderboard);
            startMenuButton = CornerButton("Start menu", MenuIcons.Bars, () => { game.Sound.Click(); ShowStartMenu(true); });
        }

        Button CornerButton(string name, Sprite icon, UnityEngine.Events.UnityAction action)
        {
            var button = Instantiate(restart, start.transform);
            button.name = name;
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(action);
            var label = button.GetComponentInChildren<Text>();
            label.text = "";
            Shape(button, CornerSize, CornerSize, 0, CornerY);
            Picture("Icon", button.transform, icon, 0, 2, 52, 52).color = label.color;
            return button;
        }

        void BuildStartMenu(Text title)
        {
            bool test = Debug.isDebugBuild;
            int rows = 2 + (test ? 1 : 0) + (CanExit ? 1 : 0), row = 0;
            float height = 290 + rows * StartMenuStep, top = height * .5f;
            var plate = Question("Start menu window", title, "Menu", "", height, top - 74, 0, 10);
            startMenu = plate.parent.gameObject;

            Button Add(string name, string words, UnityEngine.Events.UnityAction action)
            {
                ShareButton(plate, words, Wide, 92, 0, top - 186 - row++ * StartMenuStep, action);
                var button = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
                button.name = name;
                return button;
            }

            var how = Add("How to play", "How to play", OpenHelp);
            Beside(how, MenuIcons.Question, how.GetComponentInChildren<Text>().color, 46);
            var language = Add("Language", "Language", () => { game.Sound.Click(); ShowLanguages(true); });
            language.GetComponentInChildren<Text>().text = Words.Name(Words.Language);
            Beside(language, globe ? globe : globe = Globe(64), Color.white, 50);
            if (test)
            {
                allTanks = Add("All tanks", "Test: open all", game.ToggleAllTanks);
                allTanks.GetComponentInChildren<Text>().text = game.AllTanksOpen ? Say("Test: lock tanks") : Say("Test: open all");
            }
            if (CanExit)
            {
                var exit = Add("Exit", "Exit game", game.Quit);
                exit.transform.Find("Face").GetComponent<Image>().color = DangerFace;
                exit.GetComponentInChildren<Text>().color = Cream;
                Beside(exit, MenuIcons.Door, Cream, 46);
            }
            ShareButton(plate, "Close", 300, 88, 0, 72 - top, () => { game.Sound.Click(); ShowStartMenu(false); });
        }

        public void ShowStartMenu(bool active) => ShowQuestion(startMenu, active);

        // Above the right end of the aquariums, so they stay as clear of a notch as those.
        void PlaceCorner(float fit)
        {
            leaderboard.gameObject.SetActive(game.OffersLeaderboard);
            float x = (CardStep + CardWidth * .5f) * fit - CornerSize * .5f;
            ((RectTransform)startMenuButton.transform).anchoredPosition = new Vector2(x, CornerY);
            ((RectTransform)leaderboard.transform).anchoredPosition = new Vector2(x - CornerStep, CornerY);
        }

        // The second row: a picture on the left, its name and a line or two beside it. A copy of the Relaxed Cove card.
        Button SmallCard(string name, string title, UnityEngine.Events.UnityAction action, out Text note, out Image picture)
        {
            var card = Instantiate(cove, start.transform);
            card.name = name;
            card.onClick = new Button.ButtonClickedEvent();
            card.onClick.AddListener(action);
            var texts = card.GetComponentsInChildren<Text>(true);
            texts[0].text = title;
            Place(texts[0], 62, 34, 344, 48, 38);
            note = texts[1];
            note.text = "";
            Place(note, 62, -24, 344, 68, 27);
            texts[2].gameObject.SetActive(false);
            picture = card.targetGraphic.transform.Find("Picture").GetComponent<Image>();
            return card;
        }

        // Under the aquariums, in the same columns. A new player starts with the game itself, so only the Cove is there.
        void PlaceSmallCards(bool offered, float fit)
        {
            shellCard.gameObject.SetActive(offered);
            research.gameObject.SetActive(offered);
            var cards = new[] { cove, shellCard, research };
            for (int i = 0; i < cards.Length; i++)
            {
                var box = (RectTransform)cards[i].transform;
                box.localScale = Vector3.one * fit;
                box.anchoredPosition = new Vector2(offered ? (i - 1) * CardStep * fit : 0, SmallY);
            }
        }
    }
}
