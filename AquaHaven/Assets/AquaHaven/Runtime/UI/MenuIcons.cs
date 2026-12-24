using System.Collections.Generic;
using UnityEngine;

namespace AquaHaven
{
    // White line icons for the pause menu (#277), drawn once from short strokes, so they need no asset and take any colour.
    public static class MenuIcons
    {
        const int Size = 96;
        const float Half = .055f;
        static readonly Dictionary<string, Sprite> made = new Dictionary<string, Sprite>();

        public static Sprite Play => Get("Play", p =>
        {
            // Inside all three edges of a triangle that points right.
            float slope = Mathf.Abs(p.y) * .86f + (p.x - .36f) * .5f;
            return Mathf.Max(slope, -.3f - p.x);
        });

        public static Sprite Gear => Get("Gear", p =>
        {
            float r = p.magnitude, teeth = Mathf.Clamp(Mathf.Cos(Mathf.Atan2(p.y, p.x) * 8) * 2.5f, -1, 1);
            return Mathf.Max(r - .37f - .06f * teeth, .16f - r);
        });

        // A doorway with an arrow leading out.
        public static Sprite Door => Get("Door", p => Mathf.Min(
            Lines(p, new Vector2(-.02f, .36f), new Vector2(-.36f, .36f), new Vector2(-.36f, -.36f), new Vector2(-.02f, -.36f)),
            Mathf.Min(Lines(p, new Vector2(-.12f, 0), new Vector2(.4f, 0)),
                Lines(p, new Vector2(.22f, .18f), new Vector2(.4f, 0), new Vector2(.22f, -.18f)))));

        public static Sprite Question => Get("Question", p => Mathf.Min(
            Lines(p, new Vector2(-.2f, .2f), new Vector2(-.14f, .32f), new Vector2(0, .38f), new Vector2(.14f, .32f), new Vector2(.2f, .2f),
                new Vector2(.14f, .07f), new Vector2(0, -.02f), new Vector2(0, -.15f)),
            (p - new Vector2(0, -.35f)).magnitude - .07f));

        public static Sprite Bars => Get("Bars", p => Mathf.Min(Lines(p, new Vector2(-.34f, 0), new Vector2(.34f, 0)),
            Mathf.Min(Lines(p, new Vector2(-.34f, .26f), new Vector2(.34f, .26f)), Lines(p, new Vector2(-.34f, -.26f), new Vector2(.34f, -.26f)))));

        // A cup with two handles on a foot.
        public static Sprite Trophy => Get("Trophy", p =>
        {
            float x = Mathf.Abs(p.x), side = p.y > .12f ? .23f : .23f * Mathf.Sqrt(Mathf.Clamp01((p.y + .12f) / .24f));
            float cup = Mathf.Max(Mathf.Max(p.y - .4f, -.12f - p.y), x - side);
            float handle = Mathf.Max(Mathf.Abs((new Vector2(x, p.y) - new Vector2(.24f, .2f)).magnitude - .15f) - .035f, .2f - x);
            float stem = Mathf.Max(x - .045f, Mathf.Abs(p.y + .2f) - .12f), foot = Mathf.Max(x - .2f, Mathf.Abs(p.y + .36f) - .05f);
            return Mathf.Min(Mathf.Min(cup, handle), Mathf.Min(stem, foot));
        });

        static float Lines(Vector2 p, params Vector2[] points)
        {
            float near = 1;
            for (int i = 1; i < points.Length; i++)
            {
                Vector2 line = points[i] - points[i - 1], away = p - points[i - 1];
                float along = Mathf.Clamp01(Vector2.Dot(away, line) / line.sqrMagnitude);
                near = Mathf.Min(near, (away - line * along).magnitude);
            }
            return near - Half;
        }

        // shape gives the distance to the edge, negative inside, with the picture from -0.5 to 0.5.
        static Sprite Get(string name, System.Func<Vector2, float> shape)
        {
            if (made.TryGetValue(name, out var sprite) && sprite) return sprite;
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = name };
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            for (int x = 0; x < Size; x++)
            {
                float edge = shape(new Vector2((x + .5f) / Size - .5f, (y + .5f) / Size - .5f));
                pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(255 * Mathf.Clamp01(.5f - edge * Size)));
            }
            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            return made[name] = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(.5f, .5f), Size);
        }
    }
}
