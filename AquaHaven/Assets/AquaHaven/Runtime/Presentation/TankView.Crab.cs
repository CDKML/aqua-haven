using UnityEngine;

namespace AquaHaven
{
    // Reefcrab's view (#196): he walks in, grips the shell gate, and each pose shows which claws hold it. The raised
    // orange claws are the targets, so the poses tell the story with sound off or Reduced motion on. Also Koro's trip
    // through the gate's passage.
    public sealed partial class TankView
    {
        [SerializeField] Sprite crabWalk, crabBoth, crabLeft, crabRight, crabStartled;
        SpriteRenderer crab, crabRing;
        float crabJolt;

        // The middles of the gate and the mosaic on the plate, from KingdomLayout.
        static readonly Vector2 GatePlate = new Vector2(1488, 586);
        const float MosaicPlate = 508;
        // The right claw and room for a finger, from his middle, in world units.
        const float ClawReach = 1.95f;

        public void CrabHit() => crabJolt = 1;
        // The pose on screen, or null while he is away, and whether the ring closing on the gate shows (test hooks).
        public string CrabPose => crab && crab.enabled ? crab.sprite.name : null;
        public bool CrabRingShown => crabRing && crabRing.enabled;

        // Like ToTank, but free to leave the playable area, for things that stand beyond it.
        public Vector2 ToTankFree(Vector2 p) =>
            new Vector2((p.x - play.center.x) * 16 / play.width, (p.y - play.center.y) * 6 / play.height);

        // Tells the rules where the painting puts the gate and the mosaic. Reefcrab moves in a little where a notch or
        // the screen edge would cover his right claw.
        public void PlaceGate(AquariumSimulation sim)
        {
            if (play.width <= 0 || viewport.x <= 0) return;
            var gate = new Vector2(GatePlate.x / PlateW * viewport.x, (1 - GatePlate.y / PlateH) * viewport.y);
            sim.GateDoor = Mathf.Clamp(ToTankFree(gate).x, -7.8f, 7.8f);
            sim.MosaicDoor = Mathf.Clamp(ToTankFree(new Vector2(MosaicPlate / PlateW * viewport.x, 0)).x, -7.8f, 7.8f);
            gate.x = Mathf.Min(gate.x, safe.xMax - ClawReach * viewport.y / 10);
            sim.GateAt = ToTankFree(gate);
        }

        // Koro shrinks into one door and grows out of the other; Reduced motion just hides Koro in between.
        void DrawPassage(TankState state)
        {
            float t = state.koroInside > 0 && rules.KoroPassage > 0 ? Mathf.Clamp01(state.koroInside / rules.KoroPassage) : 0;
            float size = 1;
            if (t > 0)
            {
                bool emerging = t < .4f;
                size = state.reducedMotion ? 0 : emerging ? 1 - t / .4f : Mathf.Clamp01((t - .6f) / .4f);
                if (emerging) koro.transform.position = World(new Vector2(state.koroExit, -3));
            }
            koro.enabled = size > 0;
            koro.transform.localScale = new Vector3(size, size, 1);
        }

        public void DrawCrab(AquariumSimulation sim, float dt)
        {
            var c = sim.Crab;
            bool show = c.Phase != CrabPhase.Idle && crabWalk && crabBoth && crabLeft && crabRight && crabStartled;
            if (!crab)
            {
                if (!show) return;
                crab = new GameObject("Reefcrab").AddComponent<SpriteRenderer>();
                crab.transform.SetParent(transform, false);
                crab.sortingLayerID = lumi.sortingLayerID;
                crab.sortingOrder = lumi.sortingOrder + 1;
                crabRing = new GameObject("Reefcrab ring").AddComponent<SpriteRenderer>();
                crabRing.transform.SetParent(transform, false);
                crabRing.sprite = Hoop(128);
                crabRing.sortingLayerID = lumi.sortingLayerID;
                crabRing.sortingOrder = lumi.sortingOrder;
            }
            crab.enabled = show;
            crabJolt = Mathf.Max(0, crabJolt - dt * 5);
            bool calm = sim.State.reducedMotion;
            float windup = sim.CrabWindup;
            // A warm ring closes on the gate before he grabs it, as it does on Lumi for Eelshade.
            crabRing.enabled = show && windup > 0;
            if (!show) return;
            var at = World(sim.CrabPos);
            if (crabRing.enabled)
            {
                float ring = (calm ? 4.2f : Mathf.Lerp(6.4f, 3.4f, windup)) / crabRing.sprite.bounds.size.x;
                crabRing.transform.position = at + Vector3.back * .2f;
                crabRing.transform.localScale = new Vector3(ring, ring, 1);
                var tint = ThreatRing;
                tint.a = calm ? .35f + .65f * windup : Mathf.Clamp01(windup * 5);
                crabRing.color = tint;
            }
            bool gripping = c.Phase == CrabPhase.Gripping, reeling = gripping && c.stagger > 0;
            crab.sprite = reeling || (c.Phase == CrabPhase.Leaving && c.beaten) ? crabStartled
                : !gripping ? crabWalk
                : c.LeftHolds && c.RightHolds ? crabBoth : c.LeftHolds ? crabLeft : crabRight;
            bool walking = !gripping && windup <= 0;
            float hop = calm || !walking ? 0 : .16f * Mathf.Abs(Mathf.Sin(clock * 9));
            float shake = calm ? 0 : reeling ? 5 * Mathf.Sin(clock * 38) : windup > 0 ? 2.5f * Mathf.Sin(clock * 45)
                : walking ? 4 * Mathf.Sin(clock * 9) : 0;
            float squash = calm ? 0 : .1f * crabJolt + .08f * windup;
            crab.transform.position = at + Vector3.up * hop + Vector3.back * .3f;
            crab.transform.localScale = new Vector3(1 + squash, 1 - squash, 1) * AquariumSimulation.CrabSize;
            crab.transform.localRotation = Quaternion.Euler(0, 0, shake);
            crab.color = Color.Lerp(Color.Lerp(Color.white, ThreatTint, .5f * windup), new Color(1, .85f, .7f), calm ? 0 : crabJolt);
        }
    }
}
