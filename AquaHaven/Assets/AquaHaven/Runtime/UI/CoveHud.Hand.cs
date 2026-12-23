using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // The hand that shows where to touch (#287): its fingertip taps the very spot and a ring spreads from it. It reaches in
    // from below, or from above near the bottom of the screen, and leans away from what it must not cover.
    public sealed partial class CoveHud
    {
        [Header("Where to touch (#287)")]
        [SerializeField] Sprite tapHand, tapRingPicture;
        const float HandSize = 170, HandLean = 25, HandLift = 26, TapEvery = 1.1f, TapRing = 120;
        // The fingertip in the picture, as measured by its author (Documentation/TapGuide).
        static readonly Vector2 Fingertip = new Vector2(.3828125f, .953125f);
        RectTransform hand;
        Image tapRing;
        // 1: the hand comes from the right, -1: from the left.
        int handSide = 1;

        public bool HandShowing => hand && hand.gameObject.activeSelf;
        // Where the ring spreads from: the spot to touch, on the screen (test hook).
        public Vector2 HandTarget => RectTransformUtility.WorldToScreenPoint(uiCamera, tapRing.transform.position);

        void BuildHand()
        {
            tapRing = Picture("Tap ring", transform, tapRingPicture, 0, 0, TapRing, TapRing);
            hand = Picture("Hand", transform, tapHand, 0, 0, HandSize, HandSize).rectTransform;
            hand.pivot = Fingertip;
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
    }
}
