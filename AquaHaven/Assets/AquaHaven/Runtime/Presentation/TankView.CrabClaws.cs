using UnityEngine;

namespace AquaHaven
{
    // How to beat Reefcrab, shown without words (#349). Over each claw, one dot for every hit it still takes. A hit
    // lights a dot, which drains until the claw grabs on again: hit the other claw before that and both dots stay, otherwise
    // it goes out. A pulsing ring marks the claw to hit, and hurries while the other one is loose; around a loose claw the
    // ring closes as its time runs out. A claw with a Goldie shows its own marks instead (DrawCatch).
    public sealed partial class TankView
    {
        const int MaxClawPips = 6;
        const float ClawPipLift = 1.18f, ClawPipStep = .42f, ClawPipPop = .35f, ClawRing = 1.75f, BeatenPips = .7f;
        static readonly Color ClawGold = new Color(1, .82f, .3f), ClawCalm = new Color(1, .96f, .85f, .75f);

        sealed class ClawMarks
        {
            public readonly SpriteRenderer[] dots = new SpriteRenderer[MaxClawPips], edges = new SpriteRenderer[MaxClawPips];
            public SpriteRenderer ring;
            // Shown and lit last frame, and how long ago the last one was lit.
            public int shown, lit;
            public float since = 9;
        }

        // The claw on the screen's left, then the one on its right.
        readonly ClawMarks[] clawMarks = { new ClawMarks(), new ClawMarks() };

        // Test hooks; side -1 is the left claw.
        public int ClawPips(int side) => clawMarks[side < 0 ? 0 : 1].shown;
        public int ClawPipsLit(int side) => clawMarks[side < 0 ? 0 : 1].lit;
        public bool ClawRingShown(int side) => clawMarks[side < 0 ? 0 : 1].ring && clawMarks[side < 0 ? 0 : 1].ring.enabled;

        void DrawClaws(AquariumSimulation sim, float dt)
        {
            var c = sim.Crab;
            // A moment longer once he is beaten, so the last pair is seen.
            bool beaten = c.Phase == CrabPhase.Leaving && c.beaten && c.timer < BeatenPips;
            for (int i = 0; i < 2; i++)
            {
                int side = i == 0 ? -1 : 1;
                var marks = clawMarks[i];
                if (crab.enabled && (c.Phase == CrabPhase.Gripping || beaten) && !(c.held > 0 && c.heldBy == side)) DrawClaw(sim, c, side, marks, beaten, dt);
                else HideClaw(marks);
            }
        }

        static void HideClaw(ClawMarks marks)
        {
            marks.shown = marks.lit = 0;
            if (marks.ring) marks.ring.enabled = false;
            for (int i = 0; i < MaxClawPips; i++) if (marks.dots[i]) marks.dots[i].enabled = marks.edges[i].enabled = false;
        }

        void DrawClaw(AquariumSimulation sim, CrabVisit c, int side, ClawMarks marks, bool beaten, float dt)
        {
            bool calm = sim.State.reducedMotion, reels = beaten || c.stagger > 0;
            float loose = side < 0 ? c.left : c.right, other = side < 0 ? c.right : c.left;
            // How much is left of the time in which the other claw has to follow.
            float time = reels ? 0 : Mathf.Clamp01(loose / rules.CrabRegrab(c.broken));
            int count = Mathf.Min(sim.CrabGrips, MaxClawPips), lit = Mathf.Min(count, c.broken + (time > 0 ? 1 : 0));
            if (marks.shown == 0) marks.lit = lit;
            marks.since = lit > marks.lit ? 0 : marks.since + dt;
            marks.shown = count;
            marks.lit = lit;

            var claw = World(sim.CrabClaw(side));
            float beat = calm ? .5f : .5f + .5f * Mathf.Sin(clock * (other > 0 ? 17 : 5));
            if (!marks.ring)
            {
                marks.ring = new GameObject("Claw ring").AddComponent<SpriteRenderer>();
                marks.ring.transform.SetParent(transform, false);
                marks.ring.sprite = crabRing.sprite;
                marks.ring.sortingLayerID = lumi.sortingLayerID;
                marks.ring.sortingOrder = lumi.sortingOrder + 2;
            }
            marks.ring.enabled = !reels;
            marks.ring.transform.position = claw + Vector3.back * .4f;
            float size = time > 0 ? Mathf.Lerp(.55f, ClawRing, time) : ClawRing + (other > 0 ? .3f : .12f) * beat;
            marks.ring.transform.localScale = Vector3.one * (size / marks.ring.sprite.bounds.size.x);
            // Gold: hit this one now. Pale: a claw that holds, or one already loose.
            marks.ring.color = time <= 0 && other > 0 ? ClawGold : ClawCalm;

            pipSprite ??= Dot(32);
            float step = Mathf.Min(ClawPipStep, 2.1f / count), pop = calm ? 0 : Mathf.Clamp01(1 - marks.since / ClawPipPop);
            for (int i = 0; i < MaxClawPips; i++)
            {
                if (i >= count)
                {
                    if (marks.dots[i]) marks.dots[i].enabled = marks.edges[i].enabled = false;
                    continue;
                }
                if (!marks.dots[i])
                {
                    marks.edges[i] = TimingDot("Claw dot edge", 4);
                    marks.dots[i] = TimingDot("Claw dot", 5);
                }
                bool draining = i == c.broken && time > 0, on = i < lit;
                // Both dots of a pair jump when it is won.
                bool jumps = i == lit - 1 && marks.since < ClawPipPop || reels && i == c.broken - 1;
                float swell = !jumps || calm ? 1 : reels ? 1.25f : 1 + .6f * pop;
                var at = claw + new Vector3((i - (count - 1) * .5f) * step, ClawPipLift, -.5f);
                marks.edges[i].enabled = marks.dots[i].enabled = true;
                marks.edges[i].transform.position = at;
                marks.dots[i].transform.position = at + Vector3.back * .01f;
                marks.edges[i].transform.localScale = Vector3.one * (step * .95f * swell / DotSize);
                marks.dots[i].transform.localScale = Vector3.one * (step * .68f * swell * (draining ? Mathf.Lerp(.2f, 1, time) : 1) / DotSize);
                marks.edges[i].color = HitMarkEdge;
                marks.dots[i].color = on ? ClawGold : HitMarkEmpty;
            }
        }
    }
}
