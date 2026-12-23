using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // The hand that shows where to touch (#287): its fingertip taps the very spot and a ring spreads from it. It reaches in
    // from below, or from above near the bottom of the screen, and leans away from what it must not cover.
    public sealed partial class CoveHud
    {
        const float HandSize = 150, HandLean = 25, HandLift = 26, TapEvery = 1.1f, TapRing = 120;
        // How far up the fingertip is in the picture.
        const float FingertipAt = .97f;
        static readonly Color HandInk = new Color(.04f, .14f, .2f), HandGlove = new Color(1, .97f, .9f), HandCuff = new Color(1, .82f, .3f);
        static Sprite handPicture, ringPicture;
        RectTransform hand;
        Image tapRing;
        // 1: the hand comes from the right, -1: from the left.
        int handSide = 1;

        public bool HandShowing => hand && hand.gameObject.activeSelf;
        // Where the ring spreads from: the spot to touch, on the screen (test hook).
        public Vector2 HandTarget => RectTransformUtility.WorldToScreenPoint(uiCamera, tapRing.transform.position);

        void BuildHand()
        {
            tapRing = Picture("Tap ring", transform, ringPicture ? ringPicture : ringPicture = DrawRing(), 0, 0, TapRing, TapRing);
            hand = Picture("Hand", transform, handPicture ? handPicture : handPicture = DrawHand(), 0, 0, HandSize, HandSize).rectTransform;
            hand.pivot = new Vector2(.5f, FingertipAt);
            ShowHand(false);
        }

        void ShowHand(bool active)
        {
            if (hand.gameObject.activeSelf == active) return;
            hand.gameObject.SetActive(active);
            tapRing.gameObject.SetActive(active);
        }

        // spot is in the safe area's own coordinates.
        void PlaceHand(Vector2 spot)
        {
            bool calm = state.reducedMotion, low = spot.y < safe.rect.yMin + HandSize * 2;
            // Down in the first third of each beat, then the ring spreads while the finger lifts.
            float beat = Mathf.Repeat(Time.unscaledTime / TapEvery, 1), lift = calm ? 0 : beat < .3f ? 1 - Mathf.SmoothStep(0, 1, beat / .3f)
                : Mathf.SmoothStep(0, 1, (beat - .45f) / .4f);
            var turn = Quaternion.Euler(0, 0, handSide * (low ? 180 - HandLean : HandLean));
            hand.localRotation = turn;
            hand.localPosition = spot + (Vector2)(turn * Vector3.down) * (HandLift * lift);
            float size = 1 + .08f * lift;
            hand.localScale = new Vector3(handSide * size, size, 1);
            float spread = calm ? .6f : Mathf.Clamp01((beat - .28f) / .6f);
            tapRing.rectTransform.localPosition = spot;
            tapRing.rectTransform.localScale = Vector3.one * Mathf.Lerp(.25f, 1, spread);
            tapRing.color = new Color(1, 1, 1, calm ? .8f : beat < .28f ? 0 : 1 - spread);
        }

        // Water beside a fish: close enough for it to notice the food, with the hand on the far side.
        Vector2 BesideFish(Goldie f)
        {
            handSide = f.pos.x > 2 ? -1 : 1;
            return new Vector2(f.pos.x + handSide * 1.3f, Mathf.Min(2.4f, f.pos.y + .6f));
        }

        // A cartoon glove with the index finger up.
        static Sprite DrawHand()
        {
            static Vector2 At(float x, float y) => new Vector2(x, y);
            var s = new Sketch(192, 192, HandInk, .025f);
            s.Fill(HandCuff, p => Sketch.Rod(p, At(-.02f, -.41f), At(.2f, -.41f), .06f, .06f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(-.05f, -.24f), At(-.2f, -.05f), .08f, .06f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(.08f, -.12f), At(.09f, -.2f), .19f, .165f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(.31f, -.02f), At(.27f, -.14f), .06f, .06f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(.22f, .05f), At(.2f, -.1f), .066f, .06f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(.115f, .08f), At(.11f, -.1f), .068f, .06f));
            s.Fill(HandGlove, p => Sketch.Rod(p, At(0, .39f), At(-.01f, -.12f), .075f, .08f));
            // The palm again without its outline, so the fingers grow out of it.
            s.Fill(HandGlove, p => Sketch.Rod(p, At(.06f, -.17f), At(.12f, -.18f), .13f, .13f), false);
            return s.Finish("Hand", new Vector2(.5f, FingertipAt));
        }

        static Sprite DrawRing() => new Sketch(128, 128, HandInk, .02f)
            .Fill(HandCuff, p => Mathf.Abs(p.magnitude - .42f) - .035f).Finish("Tap ring", new Vector2(.5f, .5f));
    }
}
