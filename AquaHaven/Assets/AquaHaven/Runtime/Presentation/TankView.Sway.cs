using UnityEngine;

namespace AquaHaven
{
    // Lumi's tentacles and Bloo's tail (#85) bend while the rest of the picture keeps its shape. View only; Reduced
    // motion holds both still.
    public sealed partial class TankView
    {
        static readonly int SwayProperty = Shader.PropertyToID("_Sway"), PartProperty = Shader.PropertyToID("_Part");
        // In the pictures' UV: Lumi's tentacles hang below her bell, Bloo's tail starts left of his body.
        static readonly Vector4 Tentacles = new Vector4(.39f, .27f, 0, 2.2f), Tail = new Vector4(.245f, .15f, 1, .9f);
        [SerializeField] Material sway;
        MaterialPropertyBlock swayBlock;
        float lumiPhase, lumiTrail, lumiReach, blooPhase, blooPace;

        // How far the loose parts swing this frame, in UV (test hooks).
        public float LumiSwing { get; private set; }
        public float BlooSwing { get; private set; }

        void SwayPart(SpriteRenderer creature, Vector4 part, float phase, float swing, float bend)
        {
            if (!sway) return;
            if (creature.sharedMaterial != sway) creature.sharedMaterial = sway;
            swayBlock ??= new MaterialPropertyBlock();
            creature.GetPropertyBlock(swayBlock);
            swayBlock.SetVector(SwayProperty, new Vector4(phase, swing, bend, 0));
            swayBlock.SetVector(PartProperty, part);
            creature.SetPropertyBlock(swayBlock);
        }

        // Lazy while she drifts, livelier while her glow helps a fish, and frantic in Eelshade's coils. The tentacles trail
        // behind the way she drifts. drift: her speed across the tank.
        void SwayLumi(TankState state, bool caught, float drift, float dt)
        {
            float effort = caught ? 1 : .35f * ringGlow;
            lumiReach = Mathf.MoveTowards(lumiReach, Mathf.Lerp(.035f, .06f, effort), .1f * dt);
            lumiPhase = Mathf.Repeat(lumiPhase + Mathf.Lerp(2.2f, 11, effort * effort) * dt, 2 * Mathf.PI);
            lumiTrail = Mathf.MoveTowards(lumiTrail, Mathf.Clamp(drift * .05f, -.05f, .05f), .12f * dt);
            LumiSwing = state.reducedMotion ? 0 : lumiReach;
            SwayPart(lumi, Tentacles, lumiPhase, LumiSwing, state.reducedMotion ? 0 : lumiTrail);
        }

        // Bloo's tail beats with his speed, and rests while he is puffed up.
        void SwayBloo(float speed, bool still, float dt)
        {
            blooPace = Mathf.MoveTowards(blooPace, Mathf.Clamp01(speed / 2.5f), 3 * dt);
            blooPhase = Mathf.Repeat(blooPhase + Mathf.Lerp(3.2f, 15, blooPace) * dt, 2 * Mathf.PI);
            BlooSwing = still ? 0 : Mathf.Lerp(.022f, .05f, blooPace);
            SwayPart(bloo, Tail, blooPhase, BlooSwing, 0);
        }
    }
}
