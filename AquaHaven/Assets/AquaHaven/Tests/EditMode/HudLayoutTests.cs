using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Issue #2: the bottom hint must never overlap the Feed or + Goldie buttons.
    public sealed class HudLayoutTests
    {
        // Scene layout (CoveBuilder): Feed 285 wide centred 173 from the left; + Goldie 378 wide centred 220 from the right.
        const float FeedEnd = 173 + 285 / 2f, BuyFromRight = 220 + 378 / 2f, Hint = 562, Min = .55f;

        static float Scale(float width, out bool raise) =>
            HudLayout.HintScale(width, FeedEnd, width - BuyFromRight, Hint, Min, out raise);

        static void AssertClear(float width)
        {
            float scale = Scale(width, out bool raise);
            Assert.LessOrEqual(scale, 1);
            if (raise)
            {
                Assert.LessOrEqual(Hint * scale, width - 2 * HudLayout.Gap, "raised hint fits the width");
                return;
            }
            Assert.GreaterOrEqual(scale, Min);
            float half = Hint * scale / 2, centre = width / 2;
            Assert.GreaterOrEqual(centre - half, FeedEnd + HudLayout.Gap - .01f, $"clears Feed at width {width}");
            Assert.LessOrEqual(centre + half, width - BuyFromRight - HudLayout.Gap + .01f, $"clears + Goldie at width {width}");
        }

        [TestCase(1600)] [TestCase(1800)] [TestCase(2200)] [TestCase(1200)] [TestCase(1000)] [TestCase(700)]
        public void HintNeverOverlapsButtons(float width) => AssertClear(width);

        [Test] public void WideScreensKeepFullSizeInRow()
        {
            Assert.AreEqual(1, Scale(1600, out bool raise));
            Assert.False(raise, "16:9 keeps the hint between the buttons");
            Assert.AreEqual(1, Scale(2200, out raise));
            Assert.False(raise);
        }

        [Test] public void NarrowViewsShrinkThenLift()
        {
            float shrunk = Scale(1200, out bool raise);
            Assert.False(raise);
            Assert.Less(shrunk, 1);
            Assert.AreEqual(1, Scale(1000, out raise), 1e-5f);
            Assert.True(raise, "the narrow editor view from the bug report lifts the hint above the buttons");
        }

        [Test] public void SpanAndTopMatchAnchoredRects()
        {
            var go = new GameObject("rect", typeof(RectTransform));
            try
            {
                var rect = (RectTransform)go.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(1, 0);
                rect.pivot = new Vector2(.5f, .5f);
                rect.sizeDelta = new Vector2(378, 121);
                rect.anchoredPosition = new Vector2(-220, 83);
                Vector2 span = HudLayout.Span(rect, 1600);
                Assert.AreEqual(1600 - 409, span.x, 1e-3f);
                Assert.AreEqual(1600 - 31, span.y, 1e-3f);
                Assert.AreEqual(143.5f, HudLayout.Top(rect), 1e-3f);
            }
            finally { Object.DestroyImmediate(go); }
        }
    }
}
