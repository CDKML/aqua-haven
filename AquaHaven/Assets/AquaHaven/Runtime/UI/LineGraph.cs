using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // A small line chart for the win screen (#80): up to two series over the same time axis, a soft fill under
    // the first, and three faint gridlines. The mesh is rebuilt only when Plot is called, never per frame.
    [RequireComponent(typeof(CanvasRenderer))]
    public sealed class LineGraph : MaskableGraphic
    {
        [SerializeField, Min(1)] float thickness = 5;
        [Tooltip("Colour of the second series; the first uses the Graphic colour")]
        [SerializeField] Color second = new Color(.96f, .78f, .3f);
        [SerializeField] Color grid = new Color(1, .96f, .86f, .14f);
        readonly List<float> first = new List<float>(), other = new List<float>();
        float top = 1;

        public int Points => first.Count;
        public float Top => top;

        // Values are drawn from 0 at the bottom to top at the top, spread evenly across the width.
        public void Plot(IReadOnlyList<float> a, IReadOnlyList<float> b, float max)
        {
            first.Clear();
            other.Clear();
            if (a != null) for (int i = 0; i < a.Count; i++) first.Add(a[i]);
            if (b != null) for (int i = 0; i < b.Count; i++) other.Add(b[i]);
            top = max > 0 ? max : 1;
            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            for (int g = 1; g <= 3; g++)
            {
                float y = r.yMin + r.height * g / 4;
                Quad(vh, new Vector2(r.xMin, y), new Vector2(r.xMax, y), 1.5f, grid);
            }
            if (first.Count == 0) return;
            var fill = color;
            fill.a *= .18f;
            for (int i = 0; i + 1 < Count(first); i++)
            {
                Vector2 p = At(r, first, i), q = At(r, first, i + 1);
                int v = vh.currentVertCount;
                vh.AddVert(new Vector3(p.x, r.yMin), fill, Vector4.zero);
                vh.AddVert(p, fill, Vector4.zero);
                vh.AddVert(q, fill, Vector4.zero);
                vh.AddVert(new Vector3(q.x, r.yMin), fill, Vector4.zero);
                vh.AddTriangle(v, v + 1, v + 2);
                vh.AddTriangle(v, v + 2, v + 3);
            }
            Line(vh, r, other, second);
            Line(vh, r, first, color);
        }

        // A single sample still draws: as a flat line across the whole width.
        static int Count(List<float> values) => values.Count == 1 ? 2 : values.Count;

        Vector2 At(Rect r, List<float> values, int i)
        {
            int n = Count(values);
            float v = values[Mathf.Min(i, values.Count - 1)];
            return new Vector2(r.xMin + r.width * i / (n - 1), r.yMin + r.height * Mathf.Clamp01(v / top));
        }

        void Line(VertexHelper vh, Rect r, List<float> values, Color tint)
        {
            for (int i = 0; i + 1 < Count(values) && values.Count > 0; i++)
                Quad(vh, At(r, values, i), At(r, values, i + 1), thickness, tint);
        }

        static void Quad(VertexHelper vh, Vector2 a, Vector2 b, float width, Color tint)
        {
            Vector2 along = b - a;
            if (along.sqrMagnitude < 1e-6f) return;
            // Extend each segment by half the width so consecutive segments overlap at the joints.
            Vector2 dir = along.normalized, n = new Vector2(-dir.y, dir.x) * (width / 2);
            a -= dir * (width / 2);
            b += dir * (width / 2);
            int v = vh.currentVertCount;
            vh.AddVert(a - n, tint, Vector4.zero);
            vh.AddVert(a + n, tint, Vector4.zero);
            vh.AddVert(b + n, tint, Vector4.zero);
            vh.AddVert(b - n, tint, Vector4.zero);
            vh.AddTriangle(v, v + 1, v + 2);
            vh.AddTriangle(v, v + 2, v + 3);
        }
    }
}
