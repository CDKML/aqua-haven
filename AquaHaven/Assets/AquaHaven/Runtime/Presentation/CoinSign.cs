using UnityEngine;

namespace AquaHaven
{
    // The sign over a fish that Lumi's glow helps (#245): a plus and a coin on a dark tag. It replaced a pair of arrows that
    // testers could not read. The tag keeps it from looking like a coin to pick up.
    public static class CoinSign
    {
        static Sprite sign;

        // height: in world units, the same for every fish.
        public static Sprite Get(float height)
        {
            if (sign) return sign;
            const int w = 112, h = 64;
            var texture = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color32[w * h];
            Color tag = new Color(.06f, .2f, .28f), cream = new Color(1, .94f, .82f), gold = new Color(1, .8f, .25f),
                rim = new Color(.8f, .5f, .1f);
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                var p = new Vector2(x + .5f, y + .5f);
                // A rounded tag; everything else sits on it.
                float dx = Mathf.Max(Mathf.Abs(p.x - w * .5f) - (w - h) * .5f, 0);
                float outside = new Vector2(dx, p.y - h * .5f).magnitude - (h * .5f - 1);
                var plus = new Vector2(Mathf.Abs(p.x - 32), Mathf.Abs(p.y - 32));
                float cross = Mathf.Min(Mathf.Max(plus.x - 14, plus.y - 4.5f), Mathf.Max(plus.x - 4.5f, plus.y - 14));
                float coin = (p - new Vector2(78, 32)).magnitude;
                var color = Color.Lerp(tag, cream, Mathf.Clamp01(.5f - cross));
                color = Color.Lerp(color, rim, Mathf.Clamp01(23.5f - coin));
                color = Color.Lerp(color, gold, Mathf.Clamp01(18.5f - coin));
                color.a = Mathf.Clamp01(.5f - outside);
                pixels[y * w + x] = color;
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return sign = Sprite.Create(texture, new Rect(0, 0, w, h), new Vector2(.5f, .5f), h / height);
        }
    }
}
