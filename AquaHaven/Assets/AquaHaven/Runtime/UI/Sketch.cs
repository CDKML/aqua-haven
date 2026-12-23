using UnityEngine;

namespace AquaHaven
{
    // Draws small cartoon pictures in code from ellipses and round rods with a dark outline, so they need no asset.
    // Coordinates run from the middle; the picture is 1 high.
    public sealed class Sketch
    {
        readonly int wide, high;
        readonly Color ink;
        readonly float outline;
        readonly Color[] pixels;

        public Sketch(int wide, int high, Color ink, float outline)
        {
            this.wide = wide;
            this.high = high;
            this.ink = ink;
            this.outline = outline;
            pixels = new Color[wide * high];
        }

        // shape gives the distance to the edge, negative inside.
        public Sketch Fill(Color color, System.Func<Vector2, float> shape, bool outlined = true)
        {
            for (int y = 0; y < high; y++)
            for (int x = 0; x < wide; x++)
            {
                float edge = shape(new Vector2((x + .5f - wide * .5f) / high, (y + .5f) / high - .5f));
                ref Color pixel = ref pixels[y * wide + x];
                if (outlined) Blend(ref pixel, ink, .5f - (edge - outline) * high);
                Blend(ref pixel, color, .5f - edge * high);
            }
            return this;
        }

        public Sprite Finish(string name, Vector2 pivot)
        {
            var texture = new Texture2D(wide, high, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, name = name };
            texture.SetPixels(pixels);
            texture.Apply(true, true);
            var sprite = Sprite.Create(texture, new Rect(0, 0, wide, high), pivot, high, 0, SpriteMeshType.FullRect);
            sprite.name = name;
            return sprite;
        }

        static void Blend(ref Color under, Color over, float share)
        {
            share = Mathf.Clamp01(share);
            if (share <= 0) return;
            float alpha = share + under.a * (1 - share);
            var mixed = (over * share + under * (under.a * (1 - share))) / alpha;
            mixed.a = alpha;
            under = mixed;
        }

        public static float Ellipse(Vector2 p, Vector2 centre, Vector2 radius)
        {
            var away = p - centre;
            return (new Vector2(away.x / radius.x, away.y / radius.y).magnitude - 1) * Mathf.Min(radius.x, radius.y);
        }

        // A rod with round ends, thicker at one side.
        public static float Rod(Vector2 p, Vector2 from, Vector2 to, float thickFrom, float thickTo)
        {
            Vector2 line = to - from, away = p - from;
            float along = Mathf.Clamp01(Vector2.Dot(away, line) / line.sqrMagnitude);
            return (away - line * along).magnitude - Mathf.Lerp(thickFrom, thickTo, along);
        }
    }
}
