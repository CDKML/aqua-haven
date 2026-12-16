using UnityEngine;

namespace AquaHaven
{
    // Pure layout rule for the bottom hint bar, so it never covers the Feed or + Goldie buttons.
    public static class HudLayout
    {
        public const float Gap = 12;

        // available: safe-area width. leftEnd / rightStart: where the left button ends and the right
        // button starts, measured from the left edge. Returns the hint scale; raise is true when the
        // centred gap is too small and the hint should sit above the button row instead.
        public static float HintScale(float available, float leftEnd, float rightStart, float hintWidth,
            float minScale, out bool raise)
        {
            float half = available / 2;
            float room = 2 * (Mathf.Min(half - leftEnd, rightStart - half) - Gap);
            float fit = room / hintWidth;
            raise = fit < minScale;
            return Mathf.Min(1, raise ? (available - 2 * Gap) / hintWidth : fit);
        }

        // Shop row (#49): count slots, slotWidth wide and step apart, centred on the screen between the balance
        // (ending at leftEnd) and the pause button (starting at rightStart). Returns the scale that fits them
        // with a Gap on both sides; 1 when they already fit. Slot i sits at (i - (count - 1) / 2) * step * scale.
        public static float ShopScale(float available, float leftEnd, float rightStart, float slotWidth, float step, int count)
        {
            float half = available / 2;
            float room = 2 * (Mathf.Min(half - leftEnd, rightStart - half) - Gap);
            float row = (count - 1) * step + slotWidth;
            return row <= 0 ? 1 : Mathf.Clamp(room / row, .1f, 1);
        }

        public static float ShopSlot(int index, int count, float step, float scale) => (index - (count - 1) * .5f) * step * scale;

        // Horizontal extent of a point-anchored RectTransform inside a parent of the given width.
        public static Vector2 Span(RectTransform rect, float parentWidth)
        {
            float left = rect.anchorMin.x * parentWidth + rect.anchoredPosition.x - rect.sizeDelta.x * rect.pivot.x;
            return new Vector2(left, left + rect.sizeDelta.x);
        }

        // Top edge of a bottom-anchored RectTransform, measured up from the parent's bottom.
        public static float Top(RectTransform rect) =>
            rect.anchoredPosition.y + rect.sizeDelta.y * (1 - rect.pivot.y);
    }
}
