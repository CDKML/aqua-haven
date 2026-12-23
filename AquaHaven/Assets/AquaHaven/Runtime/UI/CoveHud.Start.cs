using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The start screen (#29, #217): the three Adventure tanks in a row, in the order they open, each with its painting.
    // A tank still to be earned is dark and padlocked and says what opens it. The relaxed Cove sits on a line of its own
    // below, then Exit. Built from the prefab's two mode cards, so older scenes need no rebuild.
    public sealed partial class CoveHud
    {
        const float CardStep = 530, CardWidth = 500, CardHeight = 400, CardY = 54;
        // Kept free on each side of the row, and at least this far from a notch or camera hole.
        const float CardMargin = 60, CardGap = 16;
        static readonly Color LockedTint = new Color(.3f, .36f, .42f);
        static Sprite padlock;
        readonly System.Collections.Generic.List<Button> footer = new System.Collections.Generic.List<Button>();
        Button forest, kingdom, allTanks;
        Text forestAction, kingdomAction;
        float fittedTo;

        void BuildStart()
        {
            var labels = new System.Collections.Generic.List<Text>();
            foreach (Transform child in start.transform)
                if (child.TryGetComponent(out Text label)) labels.Add(label);
            if (labels.Count > 1)
            {
                labels[0].rectTransform.anchoredPosition = new Vector2(0, 372);
                labels[1].rectTransform.anchoredPosition = new Vector2(0, 298);
                labels[1].text = Say("Choose your aquarium");
            }
            forest = TankCard("Forest mode", GameMode.Forest, out forestAction);
            kingdom = TankCard("Kingdom mode", GameMode.Kingdom, out kingdomAction);
            PictureCard(adventure, Say("Sunlit Cove"), GameMode.Adventure);
            PictureCard(forest, Say("Emerald Forest"), GameMode.Forest);
            PictureCard(kingdom, Say("Forgotten Kingdom"), GameMode.Kingdom);
            CoveBar();
            bool test = Debug.isDebugBuild;
            if (CanExit) StartButton("Exit", Say("Exit game"), game.Quit);
            if (test) allTanks = StartButton("All tanks", Say("Test: open all"), game.ToggleAllTanks);
            StartButton("How to play", Say("How to play"), OpenHelp);
            LanguageButton();
            for (int i = 0; i < footer.Count; i++)
                ((RectTransform)footer[i].transform).anchoredPosition = new Vector2((i - (footer.Count - 1) * .5f) * 330, -350);
        }

        Button TankCard(string name, GameMode mode, out Text action)
        {
            var card = Instantiate(adventure, start.transform);
            card.name = name;
            card.onClick = new Button.ButtonClickedEvent();
            card.onClick.AddListener(() => game.Choose(mode));
            action = card.GetComponentsInChildren<Text>(true)[2];
            return card;
        }

        void PictureCard(Button card, string title, GameMode mode)
        {
            Shape(card, CardWidth, CardHeight, 0, CardY);
            var texts = card.GetComponentsInChildren<Text>(true);
            texts[0].text = title;
            Place(texts[0], 0, -84, CardWidth - 50, 56, 42);
            texts[1].gameObject.SetActive(false);
            Place(texts[2], 0, -145, CardWidth - 50, 44, 29);
            var face = card.targetGraphic as Image;
            // The card's own rounded shape cuts the painting to size, over a dark rim that keeps its edge smooth.
            var rim = Picture("Rim", face.transform, face.sprite, 0, 68, CardWidth - 30, 230);
            rim.type = face.type;
            rim.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier;
            rim.color = new Color(.06f, .18f, .24f);
            var frame = Picture("Frame", face.transform, face.sprite, 0, 68, CardWidth - 38, 222);
            frame.type = face.type;
            frame.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier;
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            var sprite = view.Painting(mode);
            float width = CardWidth - 38;
            Picture("Painting", frame.transform, sprite, 0, 0, width, sprite ? width * sprite.rect.height / sprite.rect.width : 222);
            var badge = Picture("Lock", face.transform, padlock ? padlock : padlock = Padlock(128), 0, 68, 124, 124);
            badge.gameObject.SetActive(false);
        }

        // One wide line: what it is on the left, New tank or Continue on the right.
        void CoveBar()
        {
            Shape(cove, CoveBarWidth, 118, 0, -230);
            var texts = cove.GetComponentsInChildren<Text>(true);
            texts[0].text = Say("Relaxed Cove");
            texts[1].text = Say("Cozy and endless. No fish is ever lost.");
            Place(texts[0], -120, 22, 540, 48, 36);
            Place(texts[1], -120, -22, 540, 36, 25);
            Place(texts[2], 270, 0, 250, 50, 30);
            texts[0].alignment = texts[1].alignment = TextAnchor.MiddleLeft;
            cove.targetGraphic.color = adventure.targetGraphic.color;
        }

        // Leaves the game from the start screen (#164). Absent on iOS, like Save & exit.
        public bool CanExit => quit.gameObject.activeSelf;

        Button StartButton(string name, string text, UnityEngine.Events.UnityAction action)
        {
            var button = Instantiate(restart, start.transform);
            button.name = name;
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(action);
            button.GetComponentInChildren<Text>().text = text;
            Shape(button, 310, 80, 0, -350);
            footer.Add(button);
            return button;
        }

        static void Lock(Button card, bool locked)
        {
            card.interactable = !locked;
            var face = card.targetGraphic.transform;
            face.Find("Lock").gameObject.SetActive(locked);
            face.Find("Frame/Painting").GetComponent<Image>().color = locked ? LockedTint : Color.white;
        }

        static void Place(Text text, float x, float y, float width, float height, int size)
        {
            text.rectTransform.anchoredPosition = new Vector2(x, y);
            text.rectTransform.sizeDelta = new Vector2(width, height);
            text.fontSize = text.resizeTextMaxSize = size;
            text.resizeTextMinSize = size * 2 / 3;
        }

        static Image Picture(string name, Transform parent, Sprite sprite, float x, float y, float width, float height)
        {
            var image = new GameObject(name, typeof(RectTransform)).AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            var box = image.rectTransform;
            box.SetParent(parent, false);
            box.sizeDelta = new Vector2(width, height);
            box.anchoredPosition = new Vector2(x, y);
            return image;
        }

        // A cream padlock with a dark outline, drawn from three rounded shapes.
        static Sprite Padlock(int size)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[size * size];
            Color fill = new Color(1, .82f, .3f), edge = new Color(.04f, .14f, .2f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                // In units of the picture's height, from its centre.
                var p = new Vector2((x + .5f) / size - .5f, (y + .5f) / size - .5f);
                float body = Rounded(p - new Vector2(0, -.16f), new Vector2(.29f, .22f), .07f);
                var q = p - new Vector2(0, .14f);
                float shackle = Mathf.Abs(q.y > 0 ? q.magnitude - .18f : Mathf.Max(Mathf.Abs(Mathf.Abs(q.x) - .18f), 0)) - .05f;
                if (q.y < -.12f) shackle = 1;
                float shape = Mathf.Min(body, shackle);
                float hole = Mathf.Min((p - new Vector2(0, -.12f)).magnitude - .055f, Rounded(p - new Vector2(0, -.2f), new Vector2(.025f, .07f), .02f));
                var color = Color.Lerp(edge, fill, Mathf.Clamp01(.5f - shape * size) * Mathf.Clamp01(.5f + hole * size));
                color.a = Mathf.Clamp01(.5f - (shape - .035f) * size);
                pixels[y * size + x] = color;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), size);
        }

        static float Rounded(Vector2 p, Vector2 half, float corner)
        {
            var d = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - half + Vector2.one * corner;
            return Vector2.Max(d, Vector2.zero).magnitude + Mathf.Min(Mathf.Max(d.x, d.y), 0) - corner;
        }

        // Three cards fit a wide phone; narrower screens, and those with a notch or camera hole, shrink them together.
        // They stay centred, clear of the wider side. Fits again when the phone turns.
        void FitCards()
        {
            float screen = ((RectTransform)start.transform).rect.width;
            float width = screen - 2 * Mathf.Max(CardMargin, screen * view.SideInset + CardGap);
            // The shell comes with the first aquarium, so a new player starts with the game itself (#254).
            bool shell = false;
            foreach (bool saved in tanksSaved) shell |= saved;
            if (width == fittedTo) return;
            fittedTo = width;
            var cards = new[] { adventure, forest, kingdom };
            float row = (cards.Length - 1) * CardStep + CardWidth;
            float fit = width > 0 ? Mathf.Min(1, width / row) : 1;
            for (int i = 0; i < cards.Length; i++)
            {
                var box = (RectTransform)cards[i].transform;
                box.localScale = Vector3.one * fit;
                box.anchoredPosition = new Vector2((i - (cards.Length - 1) * .5f) * CardStep * fit, CardY);
            }
            PlaceShell(shell, fit);
        }
    }
}
