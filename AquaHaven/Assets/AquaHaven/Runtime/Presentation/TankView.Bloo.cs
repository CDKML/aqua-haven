using UnityEngine;

namespace AquaHaven
{
    // Bloo's view (#49), from the concept sheet: swim, inflate and repel poses, the shove crescent,
    // and a protection ring shown only while Chomper threatens. Reads the simulation every frame; writes
    // only transforms, sprites and colours on fixed renderers, so it allocates nothing.
    public sealed partial class TankView
    {
        // Width of Bloo's 512 px canvas in tank units; the swim body, tail included, is then about 1.6 across.
        const float BlooCanvas = 2.2f, ShoveTime = .45f, PuffTime = .18f;
        [SerializeField] SpriteRenderer bloo, blooRing, blooShove;
        [SerializeField] Sprite blooSwim, blooPuff;
        float blooFacing = 1, blooTilt, puff, shoveAge = ShoveTime, ringShow;
        Vector2 blooLast, shoveDir = Vector2.right, shoveFrom;
        Color blooRingBase;
        bool blooRingCached;

        // Repel: Bloo leans into the shove and one crescent of water leaves it toward Chomper.
        public void BlooRepel(AquariumSimulation sim)
        {
            shoveAge = 0;
            puff = 1;
            Vector2 toward = sim.Chomper.pos - sim.State.blooPos;
            shoveDir = toward.sqrMagnitude > .0001f ? toward.normalized : Vector2.right * blooFacing;
            shoveFrom = sim.State.blooPos;
            if (Mathf.Abs(shoveDir.x) > .05f) blooFacing = Mathf.Sign(shoveDir.x);
        }

        // True while the inflated sprite shows: braced for Chomper, or just after a shove.
        public bool BlooPuffed => bloo && bloo.enabled && bloo.sprite == blooPuff;
        public bool BlooShoveVisible => blooShove && blooShove.enabled;
        public bool BlooRingVisible => blooRing && blooRing.enabled;

        public void DrawBloo(AquariumSimulation sim, float dt)
        {
            if (!bloo || !blooRing || !blooShove) return;
            var state = sim.State;
            bool calm = state.reducedMotion;
            bloo.enabled = sim.BlooOwned;
            shoveAge = Mathf.Min(ShoveTime, shoveAge + dt);
            var phase = sim.Chomper.Phase;
            bool danger = bloo.enabled && (phase == ChomperPhase.Warning || phase == ChomperPhase.Active);
            ringShow = Mathf.MoveTowards(ringShow, danger ? 1 : 0, dt * 2.5f);
            blooRing.enabled = bloo.enabled && ringShow > 0;
            blooShove.enabled = bloo.enabled && shoveAge < ShoveTime;
            if (!bloo.enabled) return;

            float unit = ToWorldUnit();
            Vector2 at = state.blooPos;
            // Face Chomper during an attack, otherwise the way Bloo swims; keep the facing while nearly still.
            float dx = phase == ChomperPhase.Active ? sim.Chomper.pos.x - at.x : at.x - blooLast.x;
            if (Mathf.Abs(dx) > (phase == ChomperPhase.Active ? .05f : .0005f)) blooFacing = Mathf.Sign(dx);
            float speed = dt > 0 && (at - blooLast).sqrMagnitude < 1 ? (at - blooLast).magnitude / dt : 0;
            blooLast = at;

            bool shoving = shoveAge < ShoveTime;
            bool puffed = sim.BlooBraced || shoving;
            var sprite = puffed ? blooPuff : blooSwim;
            if (bloo.sprite != sprite)
            {
                bloo.sprite = sprite;
                if (puffed) puff = 1;
            }
            puff = Mathf.Max(0, puff - dt / PuffTime);
            // A short pop on inflating, a gentle bob while swimming; reduced motion keeps only the pose change.
            float pop = calm ? 0 : .12f * Mathf.Sin(puff * Mathf.PI);
            float bob = calm || puffed ? 0 : .04f * Mathf.Sin(clock * 3.1f);
            float scale = BlooCanvas * unit / bloo.sprite.bounds.size.x * (1 + pop);
            bloo.transform.position = World(at + Vector2.up * bob) + Vector3.back * .4f;
            bloo.transform.localScale = new Vector3(blooFacing * scale, scale, 1);
            float lean = calm ? 0 : shoving ? -10 * (1 - shoveAge / ShoveTime) : 4 * Mathf.Sin(clock * 3.1f + .8f);
            blooTilt = Mathf.MoveTowards(blooTilt, lean, 60 * dt);
            bloo.transform.localRotation = Quaternion.Euler(0, 0, blooFacing * blooTilt);
            SwayBloo(speed, calm || puffed, dt);
            // Recharging Bloo is slightly dimmed, the same cue as Chomper's tap cooldown.
            var tint = Color.Lerp(Color.white, new Color(.78f, .8f, .9f), .4f * sim.BlooRecharge);
            tint.a = 1;
            bloo.color = tint;

            if (blooRing.enabled)
            {
                if (!blooRingCached)
                {
                    blooRingBase = blooRing.color;
                    blooRingCached = true;
                }
                float size = 2 * sim.BlooRadius * unit / blooRing.sprite.bounds.size.x;
                blooRing.transform.position = World(at) + Vector3.back * .1f;
                blooRing.transform.localScale = new Vector3(size, size, 1);
                // Restrained like Lumi's ring: faint while Bloo recharges, a little brighter when ready.
                var ring = blooRingBase;
                ring.a = blooRingBase.a * ringShow * Mathf.Lerp(1.15f, .45f, sim.BlooRecharge);
                blooRing.color = ring;
            }

            if (blooShove.enabled)
            {
                float t = shoveAge / ShoveTime;
                float travel = calm ? 1.1f : Mathf.Lerp(.9f, 1.9f, t);
                blooShove.transform.position = World(shoveFrom + shoveDir * travel) + Vector3.back * .6f;
                float s = 1.4f * unit / blooShove.sprite.bounds.size.x * (calm ? 1 : Mathf.Lerp(.8f, 1.15f, t));
                blooShove.transform.localScale = new Vector3(s, s, 1);
                blooShove.transform.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(shoveDir.y, shoveDir.x) * Mathf.Rad2Deg);
                blooShove.color = new Color(1, 1, 1, 1 - t * t * t);
            }
        }
    }
}
