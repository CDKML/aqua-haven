using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The play data question (#216): asked once on the start screen, and again from Settings when sharing is turned on,
    // so nobody agrees without seeing what is sent. Both answers look the same and neither is chosen for the player.
    // A neutral age question comes first, once, and only players who say 16 or over are asked about play data.
    // Built from the pause menu's pieces, so the HUD prefab needs no rebuild.
    public sealed partial class CoveHud
    {
        public const string ShareText =
            "May we see how you play, to make the game better?\n\n" +
            "If you agree, the game sends goals, fish, coins and time played, with a device ID, phone details and your " +
            "rough location, to Unity, who process it for us.\n\n" +
            "The game is the same either way. You can stop in Settings, which also asks Unity to erase what was sent.";
        public const string AgeText = "Your answer stays on this device. The game is the same either way.";
        GameObject sharePanel, agePanel;
        Button share;

        public bool ShareShowing => sharePanel && sharePanel.activeSelf;
        public bool AgeShowing => agePanel && agePanel.activeSelf;

        void BuildShare(Text title)
        {
            var plate = Question("Share question", title, "Help improve AquaHaven?", ShareText, PlateHeight, 272, 62, 330);
            sharePanel = plate.parent.gameObject;
            ShareButton(plate, "No thanks", 400, 104, -215, -166, () => game.ShareData(false));
            ShareButton(plate, "Share play data", 400, 104, 215, -166, () => game.ShareData(true));
            ShareButton(plate, "Read the privacy policy", 480, 84, 0, -276, OpenPrivacyPolicy);

            plate = Question("Age question", title, "How old are you?", AgeText, 440, 136, 36, 90);
            agePanel = plate.parent.gameObject;
            ShareButton(plate, "Under 16", 400, 104, -215, -110, () => game.AnswerAge(false));
            ShareButton(plate, "16 or over", 400, 104, 215, -110, () => game.AnswerAge(true));
        }

        // A hidden full screen panel with a plate, a heading and a text. Returns the plate, for its buttons.
        Transform Question(string name, Text title, string asked, string words, float height, float headingY, float bodyY,
            float bodyHeight)
        {
            var panel = new GameObject(name, typeof(RectTransform));
            var screen = (RectTransform)panel.transform;
            screen.SetParent(start.transform.parent, false);
            screen.anchorMin = Vector2.zero;
            screen.anchorMax = Vector2.one;
            screen.offsetMin = screen.offsetMax = Vector2.zero;
            // Dims and blocks the screen behind it.
            panel.AddComponent<Image>().color = new Color(.036f, .14f, .22f, .93f);
            var source = mainPlate.GetComponent<Image>();
            var plate = Picture("Plate", screen, source.sprite, 0, 0, 1000, height);
            plate.type = source.type;
            plate.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            plate.color = source.color;

            var heading = Instantiate(title, plate.transform);
            heading.name = "Heading";
            heading.text = Say(asked);
            Place(heading, 0, headingY);
            var body = Instantiate(motionNote, plate.transform);
            body.name = "Explanation";
            body.text = Say(words);
            body.rectTransform.sizeDelta = new Vector2(880, bodyHeight);
            body.fontSize = body.resizeTextMaxSize = 29;
            body.resizeTextMinSize = 20;
            body.resizeTextForBestFit = true;
            body.color = Cream;
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            Place(body, 0, bodyY);
            panel.SetActive(false);
            return plate.transform;
        }

        void ShareButton(Transform plate, string text, float width, float height, float x, float y,
            UnityEngine.Events.UnityAction action)
        {
            var button = Instantiate(sound, plate);
            button.name = text;
            button.onClick = new Button.ButtonClickedEvent();
            button.GetComponentInChildren<Text>().text = Say(text);
            button.onClick.AddListener(action);
            Shape(button, width, height, x, y);
        }

        public void ShowShare(bool active) => ShowQuestion(sharePanel, active);

        public void ShowAge(bool active)
        {
            ShowQuestion(agePanel, active);
            // The answer decides whether the start screen offers the leaderboard (#300).
            fittedTo = -1;
        }

        void ShowQuestion(GameObject panel, bool active)
        {
            panel.SetActive(active);
            // Above whichever screen asked.
            if (active) panel.transform.SetAsLastSibling();
            else MenuLabels();
        }

        void OpenPrivacyPolicy()
        {
            game.Sound.Click();
            Application.OpenURL("https://cdkml.github.io/aquahaven-privacy/");
        }
    }
}
