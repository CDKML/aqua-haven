using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Pause menu redesign (#89). The main panel holds the three primary actions, stacked and large: Resume,
    // Save & exit and Main menu. Below a gap sit Settings and a separated, muted-red Restart that asks for a
    // second tap. Settings is a second panel in the same place: Sound, Share play data, Motion, Privacy Policy and a Developer row
    // (Speed, Goldie 2D/3D) in development builds only. Every action is at most two taps from pausing.
    // Built at runtime from the prefab's existing buttons, like the exit button before it, so the HUD prefab
    // needs no rebuild.
    public sealed partial class CoveHud
    {
        const float PlateWidth = 826, PlateHeight = 700, Wide = 560, Small = 270, Column = 145;
        static readonly Color DangerFace = new Color(.43f, .16f, .2f, 1), Cream = new Color(1, .94f, .82f, 1);
        RectTransform mainPlate, settingsPlate;
        Button settings, back;
        Text developer;

        public bool SettingsShowing => settingsPlate && settingsPlate.gameObject.activeSelf;

        void ArrangeMenu()
        {
            mainPlate = (RectTransform)restart.transform.parent;
            mainPlate.sizeDelta = new Vector2(PlateWidth, PlateHeight);
            Text title = null, paused = null;
            foreach (Transform child in mainPlate)
            {
                var text = child.GetComponent<Text>();
                if (!text || text == motionNote) continue;
                if (text.text == "PAUSED") paused = text;
                else if (!title) title = text;
            }
            if (InForest) title.text = Say("Emerald Forest");
            else if (InKingdom) title.text = Say("Forgotten Kingdom");
            Place(title, 0, 272);
            Place(paused, 0, 206);

            settings = Instantiate(restart, mainPlate);
            settings.name = "Settings";
            settings.onClick = new Button.ButtonClickedEvent();
            settings.GetComponentInChildren<Text>().text = Say("Settings");
            settings.onClick.AddListener(() => ShowSettings(true));

            // The primary actions, stacked; Save & exit is absent on iOS, and Main menu moves up into its place.
            float y = 112;
            foreach (var button in new[] { resume, quit, home })
            {
                if (!button.gameObject.activeSelf) continue;
                Shape(button, Wide, button == resume ? 112 : 100, 0, y);
                y -= button == resume ? 116 : 108;
            }
            var howTo = Instantiate(settings, mainPlate);
            howTo.name = "How to play";
            howTo.onClick = new Button.ButtonClickedEvent();
            howTo.GetComponentInChildren<Text>().text = Say("How to play");
            howTo.onClick.AddListener(OpenHelp);
            Shape(settings, 236, 92, -248, -238);
            Shape(howTo, 236, 92, 0, -238);
            Shape(restart, 236, 92, 248, -238);
            var face = restart.transform.Find("Face");
            if (face) face.GetComponent<Image>().color = DangerFace;
            restart.GetComponentInChildren<Text>().color = Cream;

            BuildSettings(title);
        }

        void BuildSettings(Text title)
        {
            settingsPlate = Instantiate(mainPlate.gameObject, mainPlate.parent).GetComponent<RectTransform>();
            settingsPlate.name = "Settings panel";
            // Keep only the plate and its title; the buttons move over from the main panel below.
            foreach (Transform child in settingsPlate)
                if (child.name != title.name || child.GetSiblingIndex() != title.transform.GetSiblingIndex())
                    Destroy(child.gameObject);
            settingsPlate.GetChild(title.transform.GetSiblingIndex()).GetComponent<Text>().text = Say("Settings");

            foreach (var moved in new Component[] { sound, motion, motionNote, speed, model })
                moved.transform.SetParent(settingsPlate, false);
            Shape(sound, Wide, 92, 0, 178);
            share = Instantiate(sound, settingsPlate);
            share.name = "Share play data";
            share.onClick = new Button.ButtonClickedEvent();
            share.onClick.AddListener(game.ToggleShareData);
            Shape(share, Wide, 92, 0, 80);
            Shape(motion, Wide, 92, 0, -18);
            Place(motionNote, 0, -84);

            bool debug = speed.gameObject.activeSelf || model.gameObject.activeSelf;
            if (debug)
            {
                developer = Instantiate(motionNote, settingsPlate);
                developer.name = "Developer";
                developer.text = Say("DEVELOPER");
                developer.fontStyle = FontStyle.Bold;
                developer.color = new Color(.96f, .78f, .3f, 1);
                Place(developer, 0, -122);
                Shape(speed, Small, 80, -Column, -178);
                Shape(model, Small, 80, Column, -178);
            }
            float footerY = debug ? -276 : -186;
            var privacy = Instantiate(sound, settingsPlate);
            privacy.name = "Privacy Policy";
            privacy.onClick = new Button.ButtonClickedEvent();
            privacy.GetComponentInChildren<Text>().text = Say("Privacy Policy");
            privacy.onClick.AddListener(OpenPrivacyPolicy);
            Shape(privacy, 340, 96, -110, footerY);

            back = Instantiate(resume, settingsPlate);
            back.name = "Back";
            back.onClick = new Button.ButtonClickedEvent();
            back.GetComponentInChildren<Text>().text = Say("Back");
            back.onClick.AddListener(() => ShowSettings(false));
            Shape(back, 200, 96, 180, footerY);
            settingsPlate.gameObject.SetActive(false);
            BuildShare(title);
        }

        void ShowSettings(bool active)
        {
            game.Sound.Click();
            settingsPlate.gameObject.SetActive(active);
            mainPlate.gameObject.SetActive(!active);
            if (active) MenuLabels();
        }

        // Resizes a menu button and its face together (the face is inset 10 x 14 inside the shadow plate).
        static void Shape(Button button, float width, float height, float x, float y)
        {
            var box = (RectTransform)button.transform;
            box.sizeDelta = new Vector2(width, height);
            box.anchoredPosition = new Vector2(x, y);
            var face = button.transform.Find("Face") as RectTransform;
            if (face) face.sizeDelta = new Vector2(width - 10, height - 14);
            var label = button.GetComponentInChildren<Text>();
            if (label) label.rectTransform.sizeDelta = new Vector2(width - 26, label.rectTransform.sizeDelta.y);
        }

        static void Place(Graphic graphic, float x, float y)
        {
            if (graphic) graphic.rectTransform.anchoredPosition = new Vector2(x, y);
        }
    }
}
