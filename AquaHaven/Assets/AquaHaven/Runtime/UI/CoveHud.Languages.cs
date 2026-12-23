using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The list of languages (#249), opened from the start screen. The button carries a globe and the language in use, and
    // the list names each language in its own words, so it can be found from any other.
    public sealed partial class CoveHud
    {
        const float LanguageWidth = 400, LanguageHeight = 92, LanguageStep = 108;
        static Sprite globe;
        GameObject languages;
        readonly List<Button> languageButtons = new List<Button>(Words.Count);

        public bool LanguagesShowing => languages && languages.activeSelf;

        void BuildLanguages(Text title)
        {
            // Two columns; the plate grows with the list.
            int rows = (Words.Count + 1) / 2;
            float height = 300 + rows * LanguageStep, top = height * .5f;
            var plate = Question("Languages", title, "Language", "", height, top - 74, 0, 10);
            languages = plate.parent.gameObject;
            for (int i = 0; i < Words.Count; i++)
            {
                var language = (Language)i;
                bool alone = i == Words.Count - 1 && i % 2 == 0;
                ShareButton(plate, Words.Name(language), LanguageWidth, LanguageHeight, alone ? 0 : i % 2 == 0 ? -215 : 215,
                    top - 190 - i / 2 * LanguageStep, () => game.ChooseLanguage(language));
                var button = plate.GetChild(plate.childCount - 1).GetComponent<Button>();
                languageButtons.Add(button);
                // The one in use is gold, like the main button of the pause menu.
                if (language == Words.Language) button.transform.Find("Face").GetComponent<Image>().color =
                    resume.transform.Find("Face").GetComponent<Image>().color;
            }
            ShareButton(plate, "Close", 300, 88, 0, 72 - top, () => { game.Sound.Click(); ShowLanguages(false); });
        }

        public void ShowLanguages(bool active) => ShowQuestion(languages, active);

        void LanguageButton()
        {
            var button = StartButton("Language", Words.Name(Words.Language), () => { game.Sound.Click(); ShowLanguages(true); });
            Picture("Globe", button.transform, globe ? globe : globe = Globe(64), -112, 2, 44, 44);
            var label = button.GetComponentInChildren<Text>().rectTransform;
            label.sizeDelta = new Vector2(200, label.sizeDelta.y);
            label.anchoredPosition += new Vector2(24, 0);
        }

        // A circle with its equator, two parallels and two meridians.
        static Sprite Globe(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                var p = new Vector2((x + .5f) / size - .5f, (y + .5f) / size - .5f);
                const float radius = .44f, half = .028f;
                float edge = p.magnitude - radius;
                float width = Mathf.Sqrt(Mathf.Max(0, radius * radius - p.y * p.y));
                float line = Mathf.Min(Mathf.Abs(p.x), Mathf.Abs(Mathf.Abs(p.x) - width * .52f));
                line = Mathf.Min(line, Mathf.Min(Mathf.Abs(p.y), Mathf.Abs(Mathf.Abs(p.y) - .22f)));
                float shape = Mathf.Min(Mathf.Abs(edge), Mathf.Max(line, edge)) - half;
                pixels[y * size + x] = new Color(.09f, .22f, .3f, Mathf.Clamp01(.5f - shape * size));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }
    }
}
