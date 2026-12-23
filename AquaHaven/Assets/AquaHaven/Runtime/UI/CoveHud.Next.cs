using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // What comes after a restored aquarium (#253). The win screen's gold button opens this window: a large picture of the
    // aquarium that just opened, slowly drifting, with who lives there, what there is to restore and a gift to start with.
    // After the last one it shows all three restored places together. Built from the pause menu's pieces.
    public sealed partial class CoveHud
    {
        const float NextWidth = 930, NextPicture = 330;
        GameObject onward;
        RectTransform onwardScene;

        public bool OnwardShowing => onward && onward.activeSelf;

        void BuildOnward(Text title)
        {
            var next = CoveGame.NextTank(game.Simulation.Mode);
            string heading = next == GameMode.Kingdom ? "The Forgotten Kingdom is open!"
                : next == GameMode.Forest ? "Emerald Forest is open!" : "All three aquariums are alive again!";
            var plate = Question("Onward", title, heading, "", 820, 360, 0, 10);
            onward = plate.parent.gameObject;
            if (next == null)
            {
                var places = new[] { GameMode.Adventure, GameMode.Forest, GameMode.Kingdom };
                for (int i = 0; i < places.Length; i++) Scene(plate, view.Painting(places[i]), (i - 1) * 316, 140, 298, NextPicture);
                Caption(plate, "You brought every reef back to life. Visit them whenever you like.",
                    0, -130, 860, 110, 36);
                ShareButton(plate, "Keep playing", 400, 110, 0, -320, game.KeepPlaying);
                Gold(plate);
                return;
            }
            onwardScene = Scene(plate, view.Painting(next.Value), 0, 140, NextWidth, NextPicture);
            bool palace = next == GameMode.Kingdom;
            var reasons = new[]
            {
                (view.Visitor(next.Value), palace ? "Reefcrab guards the shell gate" : "Eelshade is after Lumi's light"),
                (Picture(Pic.Reef), palace ? "Restore a sunken palace" : "Regrow a sunken forest"),
                (Picture(Pic.Coin), "A gift to start with: {0} coins"),
            };
            for (int i = 0; i < reasons.Length; i++)
            {
                float x = (i - 1) * 310;
                Picture("Reason", plate, reasons[i].Item1, x, -88, 110, 100).preserveAspect = true;
                Caption(plate, "", x, -182, 290, 84, 30).text = Say(reasons[i].Item2, rules.ArrivalGift);
            }
            ShareButton(plate, "Stay here", 330, 104, -260, -324, () => { game.Sound.Click(); ShowOnward(false); });
            ShareButton(plate, "Dive in!", 460, 116, 180, -324, game.EnterNext);
            Gold(plate);
        }

        // The last button added gets the main button's colour.
        void Gold(Transform plate) => plate.GetChild(plate.childCount - 1).Find("Face").GetComponent<Image>().color =
            resume.transform.Find("Face").GetComponent<Image>().color;

        // A painting cut to size with the cards' rounded corners. Returns the painting, which is a little larger than its frame.
        RectTransform Scene(Transform parent, Sprite painting, float x, float y, float width, float height)
        {
            var face = adventure.targetGraphic as Image;
            var rim = Picture("Rim", parent, face.sprite, x, y, width + 8, height + 8);
            rim.type = face.type;
            rim.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier;
            rim.color = Cream;
            var frame = Picture("Frame", parent, face.sprite, x, y, width, height);
            frame.type = face.type;
            frame.pixelsPerUnitMultiplier = face.pixelsPerUnitMultiplier;
            frame.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            float shape = painting ? painting.rect.width / painting.rect.height : 1;
            float wide = Mathf.Max(width, height * shape) * 1.12f;
            return Picture("Painting", frame.transform, painting, 0, 0, wide, wide / shape).rectTransform;
        }

        public void ShowOnward(bool active) => ShowQuestion(onward, active);

        // The picture drifts slowly from side to side, like looking around; with Reduced motion it stays still.
        void DrawOnward()
        {
            if (!OnwardShowing || !onwardScene || state.reducedMotion) return;
            onwardScene.anchoredPosition = new Vector2(.045f * NextWidth * Mathf.Sin(Time.unscaledTime * .5f), 0);
        }
    }
}
