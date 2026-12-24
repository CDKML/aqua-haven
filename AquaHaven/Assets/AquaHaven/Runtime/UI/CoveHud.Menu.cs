using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The pause menu (#89, #277). Resume is large and gold; under it three cards with a picture each: change aquarium,
    // settings and how to play. Save & exit stands apart at the bottom, the only red one, with a door. Settings is a second
    // panel in the same place: sound, language, animations, play data, the privacy policy and Restart, which erases the
    // aquarium and asks for a second tap; development builds add a row (Speed, Goldie 2D/3D).
    // Built at runtime from the prefab's existing buttons, like the exit button before it, so the HUD prefab
    // needs no rebuild.
    public sealed partial class CoveHud
    {
        const float PlateWidth = 826, PlateHeight = 700, Wide = 560, Small = 270, Column = 145, HalfRow = 370, RowX = 193;
        static readonly Color DangerFace = new Color(.43f, .16f, .2f, 1), Cream = new Color(1, .94f, .82f, 1);
        RectTransform mainPlate, settingsPlate;
        Button settings, back;
        Text developer;

        public bool SettingsShowing => settingsPlate && settingsPlate.gameObject.activeInHierarchy;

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

            Shape(resume, 780, 116, 0, 108);
            home.GetComponentInChildren<Text>().text = Say("Change aquarium");
            var howTo = Instantiate(settings, mainPlate);
            howTo.name = "How to play";
            howTo.onClick = new Button.ButtonClickedEvent();
            howTo.GetComponentInChildren<Text>().text = Say("How to play");
            howTo.onClick.AddListener(OpenHelp);
            // Absent on iOS.
            Shape(quit, 440, 92, 0, -264);
            quit.transform.Find("Face").GetComponent<Image>().color = DangerFace;
            quit.GetComponentInChildren<Text>().color = Cream;
            var face = restart.transform.Find("Face");
            if (face) face.GetComponent<Image>().color = DangerFace;
            restart.GetComponentInChildren<Text>().color = Cream;

            BuildSettings(title);
            // After the panels that copy these buttons.
            var ink = resume.GetComponentInChildren<Text>().color;
            Card(home, Picture(Pic.Goldie), Color.white, 108, -265);
            Card(settings, MenuIcons.Gear, ink, 66, 0);
            Card(howTo, MenuIcons.Question, ink, 66, 265);
            Beside(resume, MenuIcons.Play, ink, 46);
            Beside(quit, MenuIcons.Door, Cream, 46);
        }

        // A square button: its picture above its name, which may take two lines.
        void Card(Button button, Sprite picture, Color color, float size, float x)
        {
            Shape(button, 250, 180, x, -72);
            Picture("Icon", button.transform, picture, 0, 30, size, size).color = color;
            var label = button.GetComponentInChildren<Text>();
            label.rectTransform.sizeDelta = new Vector2(224, 62);
            label.rectTransform.anchoredPosition = new Vector2(0, -46);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.resizeTextForBestFit = true;
            label.resizeTextMaxSize = 30;
            label.resizeTextMinSize = 16;
        }

        // A small picture at the left end of a wide button.
        void Beside(Button button, Sprite picture, Color color, float size)
        {
            float width = ((RectTransform)button.transform).sizeDelta.x;
            Picture("Icon", button.transform, picture, 62 - width * .5f, 2, size, size).color = color;
            var label = button.GetComponentInChildren<Text>().rectTransform;
            label.sizeDelta = new Vector2(width - 190, label.sizeDelta.y);
        }

        void CalmRestart()
        {
            confirmRestart = false;
            restart.GetComponentInChildren<Text>().text = RestartWords("Restart aquarium");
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

            foreach (var moved in new Component[] { sound, motion, motionNote, speed, model, restart })
                moved.transform.SetParent(settingsPlate, false);
            Shape(sound, HalfRow, 92, -RowX, 170);
            var language = Instantiate(sound, settingsPlate);
            language.name = "Change language";
            language.onClick = new Button.ButtonClickedEvent();
            language.GetComponentInChildren<Text>().text = Words.Name(Words.Language);
            language.onClick.AddListener(() => { game.Sound.Click(); ShowLanguages(true); });
            Shape(language, HalfRow, 92, RowX, 170);
            Beside(language, globe ? globe : globe = Globe(64), Color.white, 50);
            share = Instantiate(sound, settingsPlate);
            share.name = "Share play data";
            share.onClick = new Button.ButtonClickedEvent();
            share.onClick.AddListener(game.ToggleShareData);
            Shape(share, HalfRow, 92, RowX, 66);
            Place(motionNote, 0, 0);

            bool debug = speed.gameObject.activeSelf || model.gameObject.activeSelf;
            if (debug)
            {
                developer = Instantiate(motionNote, settingsPlate);
                developer.name = "Developer";
                developer.text = Say("DEVELOPER");
                developer.fontStyle = FontStyle.Bold;
                developer.color = new Color(.96f, .78f, .3f, 1);
                Place(developer, 0, -38);
                Shape(speed, Small, 80, -Column, -92);
                Shape(model, Small, 80, Column, -92);
            }
            float footerY = -274;
            Shape(restart, Wide, 92, 0, debug ? -178 : -110);
            var privacy = Instantiate(sound, settingsPlate);
            privacy.name = "Privacy Policy";
            privacy.onClick = new Button.ButtonClickedEvent();
            privacy.GetComponentInChildren<Text>().text = Say("Privacy Policy");
            privacy.onClick.AddListener(OpenPrivacyPolicy);
            Shape(privacy, HalfRow, 96, -RowX, footerY);

            back = Instantiate(resume, settingsPlate);
            back.name = "Back";
            back.onClick = new Button.ButtonClickedEvent();
            back.GetComponentInChildren<Text>().text = Say("Back");
            back.onClick.AddListener(() => ShowSettings(false));
            Shape(back, HalfRow, 96, RowX, footerY);
            settingsPlate.gameObject.SetActive(false);
            BuildShare(title);
            BuildUpdate(title);
            BuildLeaderboard(title);
            BuildPractised(title);
            BuildRound(title);
        }

        public void ShowSettings(bool active)
        {
            game.Sound.Click();
            CalmRestart();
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
