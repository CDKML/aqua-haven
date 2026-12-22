using UnityEngine;

namespace AquaHaven
{
    // The timing ring over Eelshade's coil (#200): a dark track, the bright arc to hit and a marker swinging along it.
    // Only the upper half is used, so the finger that taps never covers it (#217). It
    // turns green on a hit and red on a miss. The marker moves under Reduced motion too, because it is the game itself;
    // only the flash and the shake go.
    public sealed partial class TankView
    {
        // In world units, like the art. The rules' tap radius reaches a little past the ring.
        const float TimingRadius = 1.6f, TimingWidth = .3f;
        const int ArcPoints = 40, TrackPoints = 72;
        static readonly Color TrackColor = new Color(.03f, .12f, .16f, .78f), ArcColor = new Color(1, .82f, .3f),
            GoodColor = new Color(.45f, 1, .6f), BadColor = new Color(1, .35f, .3f);
        LineRenderer timingTrack, timingArc;
        SpriteRenderer timingMarker, timingMarkerEdge;
        readonly Vector3[] arcLine = new Vector3[ArcPoints], trackLine = new Vector3[TrackPoints];
        float timingGood, timingBad;

        public void EelMissed() => timingBad = 1;
        // The ring is on screen (test hook).
        public bool TimingShown => timingArc && timingArc.enabled;

        void DrawTiming(AquariumSimulation sim, float dt)
        {
            var e = sim.Eel;
            bool show = e.Phase == EelPhase.Coiled;
            if (!timingArc)
            {
                if (!show) return;
                timingTrack = TimingLine("Timing track", TrackPoints, TimingWidth + .1f, 2);
                timingTrack.numCapVertices = 8;
                timingArc = TimingLine("Timing arc", ArcPoints, TimingWidth, 3);
                pipSprite ??= Dot(32);
                timingMarkerEdge = TimingDot("Timing marker edge", 4);
                timingMarker = TimingDot("Timing marker", 5);
            }
            timingTrack.enabled = timingArc.enabled = timingMarker.enabled = timingMarkerEdge.enabled = show;
            timingGood = Mathf.Max(0, timingGood - dt * 3);
            timingBad = Mathf.Max(0, timingBad - dt * 2.2f);
            if (!show) return;
            bool calm = sim.State.reducedMotion;
            var center = World(e.pos) + Vector3.back * .4f;
            if (!calm) center.x += .12f * timingBad * Mathf.Sin(clock * 60);
            for (int i = 0; i < TrackPoints; i++) trackLine[i] = center + OnRing(i * 180f / (TrackPoints - 1));
            timingTrack.SetPositions(trackLine);
            float arc = sim.EelArc;
            for (int i = 0; i < ArcPoints; i++)
                arcLine[i] = center + OnRing(e.arcAt + arc * (i / (ArcPoints - 1f) - .5f)) + Vector3.back * .01f;
            timingArc.SetPositions(arcLine);
            var color = Color.Lerp(Color.Lerp(ArcColor, GoodColor, timingGood), BadColor, timingBad);
            // The arc lights up while the marker crosses it.
            if (!calm && sim.EelInArc) color = Color.Lerp(color, Color.white, .45f);
            timingArc.startColor = timingArc.endColor = color;
            var at = center + OnRing(e.angle) + Vector3.back * .02f;
            timingMarkerEdge.transform.position = at;
            timingMarker.transform.position = at + Vector3.back * .01f;
            float size = 1 / DotSize;
            timingMarkerEdge.transform.localScale = Vector3.one * (.58f * size);
            timingMarker.transform.localScale = Vector3.one * (.42f * size);
            timingMarkerEdge.color = new Color(.03f, .12f, .16f);
            timingMarker.color = Color.white;
        }

        static Vector3 OnRing(float degrees)
        {
            float a = degrees * Mathf.Deg2Rad;
            return new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * TimingRadius;
        }

        LineRenderer TimingLine(string name, int points, float width, int above)
        {
            var line = new GameObject(name).AddComponent<LineRenderer>();
            line.transform.SetParent(transform, false);
            line.sharedMaterial = koro.sharedMaterial;
            line.useWorldSpace = true;
            line.positionCount = points;
            line.startWidth = line.endWidth = width;
            line.startColor = line.endColor = TrackColor;
            line.sortingLayerID = lumi.sortingLayerID;
            line.sortingOrder = lumi.sortingOrder + above;
            return line;
        }

        SpriteRenderer TimingDot(string name, int above, Sprite skin = null)
        {
            var dot = new GameObject(name).AddComponent<SpriteRenderer>();
            dot.transform.SetParent(transform, false);
            dot.sprite = skin ? skin : pipSprite;
            dot.sortingLayerID = lumi.sortingLayerID;
            dot.sortingOrder = lumi.sortingOrder + above;
            return dot;
        }
    }
}
