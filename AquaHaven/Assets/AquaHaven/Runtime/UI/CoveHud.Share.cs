using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // The play data question (#216): asked once on the start screen, and again from Settings when sharing is turned on,
    // so nobody agrees without seeing what is sent. Both answers look the same and neither is chosen for the player.
    // Built from the pause menu's pieces, so the HUD prefab needs no rebuild.
    public sealed partial class CoveHud
    {
        public const string ShareText =
            "May we see how you play, to make the game better?\n\n" +
            "If you agree, the game sends goals, fish, coins and time played, with a device ID, phone details and your " +
            "rough location, to Unity, who process it for us.\n\n" +
            "The game is the same either way. You can stop in Settings, which also asks Unity to erase what was sent.";
        GameObject sharePanel;
        Button share;

        public bool ShareShowing => sharePanel && sharePanel.activeSelf;

        void BuildShare(Text title)
        {
            sharePanel = new GameObject("Share question", typeof(RectTransform));
            var screen = (RectTransform)sharePanel.transform;
            screen.SetParent(start.transform.parent, false);
            screen.anchorMin = Vector2.zero;
            screen.anchorMax = Vector2.one;
            screen.offsetMin = screen.offsetMax = Vector2.zero;
            // Dims and blocks the screen behind it.
            sharePanel.AddComponent<Image>().color = new Color(.036f, .14f, .22f, .93f);
            var source = mainPlate.GetComponent<Image>();
            var plate = Picture("Plate", screen, source.sprite, 0, 0, 1000, PlateHeight);
            plate.type = source.type;
            plate.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
            plate.color = source.color;

            var heading = Instantiate(title, plate.transform);
            heading.name = "Heading";
            heading.text = "Help improve AquaHaven?";
            Place(heading, 0, 272);
            var body = Instantiate(motionNote, plate.transform);
            body.name = "Explanation";
            body.text = ShareText;
            body.rectTransform.sizeDelta = new Vector2(880, 330);
            body.resizeTextForBestFit = false;
            body.fontSize = 29;
            body.color = Cream;
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            Place(body, 0, 62);

            ShareButton(plate.transform, "No thanks", 400, 104, -215, -166, () => game.ShareData(false));
            ShareButton(plate.transform, "Share play data", 400, 104, 215, -166, () => game.ShareData(true));
            ShareButton(plate.transform, "Read the privacy policy", 480, 84, 0, -276, OpenPrivacyPolicy);
            sharePanel.SetActive(false);
        }

        void ShareButton(Transform plate, string text, float width, float height, float x, float y,
            UnityEngine.Events.UnityAction action)
        {
            var button = Instantiate(sound, plate);
            button.name = text;
            button.onClick = new Button.ButtonClickedEvent();
            button.GetComponentInChildren<Text>().text = text;
            button.onClick.AddListener(action);
            Shape(button, width, height, x, y);
        }

        public void ShowShare(bool active)
        {
            sharePanel.SetActive(active);
            // Above whichever screen asked.
            if (active) sharePanel.transform.SetAsLastSibling();
            else MenuLabels();
        }

        void OpenPrivacyPolicy()
        {
            game.Sound.Click();
            Application.OpenURL("https://cdkml.github.io/aquahaven-privacy/");
        }
    }
}
