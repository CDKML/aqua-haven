using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // What comes after a restored aquarium (#253, #259). The win screen's gold button opens a painting that fills the
    // screen: the way into the aquarium that just opened. A plate over its dark lower part says who lives there, what there
    // is to restore and which gift waits. After the last aquarium the painting shows all three restored places together.
    public sealed partial class CoveHud
    {
        [Tooltip("The way to Emerald Forest, the way to the Forgotten Kingdom, and all three restored (#259)")]
        [SerializeField] Sprite[] journeys;
        const float OnwardWidth = 1500, OnwardHeight = 344, OnwardSides = 50;
        // The paintings keep their landmarks on a screen at least this wide for its height.
        const float WideScreen = 16 / 9f;
        GameObject onward;
        RectTransform onwardScene, onwardPlate;

        public bool OnwardShowing => onward && onward.activeSelf;

        void BuildOnward(Text title)
        {
            var next = CoveGame.NextTank(game.Simulation.Mode);
            string heading = next == GameMode.Kingdom ? "The Forgotten Kingdom is open!"
                : next == GameMode.Forest ? "Emerald Forest is open!" : "All three aquariums are alive again!";
            var plate = Question("Onward", title, heading, "", OnwardHeight, 122, 0, 10);
            onward = plate.parent.gameObject;
            // Solid behind the painting, in the colour its lower edge fades to.
            onward.GetComponent<Image>().color = next == GameMode.Forest ? new Color(0, .33f, .35f)
                : next == GameMode.Kingdom ? new Color(0, .24f, .26f) : new Color(.04f, .29f, .41f);
            var painting = Picture("Painting", onward.transform, journeys[next == GameMode.Forest ? 0 : next == GameMode.Kingdom ? 1 : 2], 0, 0, 0, 0);
            painting.transform.SetAsFirstSibling();
            onwardScene = painting.rectTransform;
            onwardScene.anchorMin = onwardScene.anchorMax = onwardScene.pivot = new Vector2(.5f, 1);
            onwardPlate = (RectTransform)plate;
            onwardPlate.sizeDelta = new Vector2(OnwardWidth, OnwardHeight);
            onwardPlate.anchorMin = onwardPlate.anchorMax = onwardPlate.pivot = new Vector2(.5f, 0);
            onwardPlate.anchoredPosition = new Vector2(0, 26);
            var glass = plate.GetComponent<Image>();
            glass.color = new Color(glass.color.r, glass.color.g, glass.color.b, .86f);
            if (next == null)
            {
                Caption(plate, "You brought every reef back to life. Visit them whenever you like.", 0, 30, 1300, 80, 36);
                ShareButton(plate, "Keep playing", 460, 110, 0, -92, game.KeepPlaying);
                Gold(plate);
                return;
            }
            bool palace = next == GameMode.Kingdom;
            var reasons = new[]
            {
                (view.Visitor(next.Value), palace ? "Reefcrab guards the shell gate" : "Eelshade is after Lumi's light"),
                (Picture(Pic.Reef), palace ? "Restore a sunken palace" : "Regrow a sunken forest"),
                (Picture(Pic.Coin), "A gift to start with: {0} coins"),
            };
            for (int i = 0; i < reasons.Length; i++)
            {
                float x = (i - 1) * 480;
                Picture("Reason", plate, reasons[i].Item1, x - 172, 30, 110, 100).preserveAspect = true;
                var words = Caption(plate, "", x + 56, 30, 320, 90, 32);
                words.text = Say(reasons[i].Item2, rules.ArrivalGift);
                words.alignment = TextAnchor.MiddleLeft;
            }
            ShareButton(plate, "Stay here", 330, 104, -260, -94, () => { game.Sound.Click(); ShowOnward(false); });
            ShareButton(plate, "Dive in!", 460, 116, 180, -92, game.EnterNext);
            Gold(plate);
        }

        // The last button added gets the main button's colour.
        void Gold(Transform plate) => plate.GetChild(plate.childCount - 1).Find("Face").GetComponent<Image>().color =
            resume.transform.Find("Face").GetComponent<Image>().color;

        public void ShowOnward(bool active)
        {
            ShowQuestion(onward, active);
            DrawOnward();
        }

        // Fits the painting to the screen, where it drifts slowly closer and back; with Reduced motion it stays still.
        void DrawOnward()
        {
            if (!OnwardShowing) return;
            var screen = ((RectTransform)onward.transform).rect;
            if (screen.width <= 0 || screen.height <= 0) return;
            var art = onwardScene.GetComponent<Image>().sprite.rect;
            float shape = art.width / art.height;
            // Wide screens are filled. On narrow ones it keeps its sides and stops above the bottom, behind the plate.
            float height = Mathf.Max(Mathf.Min(screen.height, screen.width / WideScreen), screen.width / shape);
            float width = height * shape;
            onwardScene.sizeDelta = new Vector2(width, height);
            // The arch of the Cove stands at the left edge; the queen of the Kingdom painting stands nearer the middle.
            bool arch = CoveGame.NextTank(game.Simulation.Mode) != GameMode.Kingdom;
            onwardScene.anchoredPosition = new Vector2(arch ? (width - screen.width) * .35f : 0, 0);
            onwardScene.localScale = Vector3.one * (state.reducedMotion ? 1 : 1.02f - .02f * Mathf.Cos(Time.unscaledTime * .35f));
            // Clear of a notch or camera hole on either side.
            float room = screen.width * (1 - 2 * view.SideInset) - 2 * OnwardSides;
            onwardPlate.localScale = Vector3.one * Mathf.Min(1, room / OnwardWidth);
        }
    }
}
