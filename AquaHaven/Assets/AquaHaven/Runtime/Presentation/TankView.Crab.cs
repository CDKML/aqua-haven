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
        // The right claw with its ring and dots, from his middle, in world units.
        const float ClawReach = 2.25f;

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
            var scale = koro.transform.localScale;
            koro.transform.localScale = new Vector3(scale.x * size, scale.y * size, 1);
        }

        const int MaxHitMarks = 6;
        readonly SpriteRenderer[] hitMarks = new SpriteRenderer[MaxHitMarks], hitEdges = new SpriteRenderer[MaxHitMarks];
        static readonly Color HitMarkEmpty = new Color(.16f, .3f, .36f), HitMarkEdge = new Color(.03f, .12f, .16f);
        // Whether the ring and hit marks around a caught Goldie show (test hook).
        public bool CatchShown => hitMarks[0] && hitMarks[0].enabled && CrabRingShown;

        void HideHitMarks()
        {
            for (int i = 0; i < MaxHitMarks; i++) if (hitMarks[i]) hitMarks[i].enabled = hitEdges[i].enabled = false;
        }

        // A Goldie in his claw (#209): a ring closes on it as time runs out, and one mark above it fills with every hit.
        void DrawCatch(AquariumSimulation sim)
        {
            HideHitMarks();
            var c = sim.Crab;
            if (c.held == 0) return;
            float left = sim.CrushLeft;
            var claw = World(sim.CrabClaw(c.heldBy));
            crabRing.enabled = true;
            crabRing.transform.position = claw + Vector3.back * .4f;
            float ring = Mathf.Lerp(1.7f, 4.2f, left) / crabRing.sprite.bounds.size.x;
            crabRing.transform.localScale = new Vector3(ring, ring, 1);
            crabRing.color = Color.Lerp(BadColor, ThreatRing, left);
            pipSprite ??= Dot(32);
            int n = Mathf.Min(sim.PryHits, MaxHitMarks);
            for (int i = 0; i < n; i++)
            {
                if (!hitMarks[i])
                {
                    hitEdges[i] = TimingDot("Hit mark edge", 4);
                    hitMarks[i] = TimingDot("Hit mark", 5);
                }
                var at = claw + new Vector3((i - (n - 1) * .5f) * .5f, 1.35f, -.5f);
                hitEdges[i].enabled = hitMarks[i].enabled = true;
                hitEdges[i].transform.position = at;
                hitMarks[i].transform.position = at + Vector3.back * .01f;
                hitEdges[i].transform.localScale = Vector3.one * (.44f / DotSize);
                hitMarks[i].transform.localScale = Vector3.one * (.3f / DotSize);
                hitEdges[i].color = HitMarkEdge;
                hitMarks[i].color = i < c.pried ? Color.white : HitMarkEmpty;
            }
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
            if (!show)
            {
                HideHitMarks();
                foreach (var marks in clawMarks) HideClaw(marks);
                return;
            }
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
            DrawCatch(sim);
            DrawClaws(sim, dt);
            bool gripping = c.Phase == CrabPhase.Gripping, reeling = gripping && c.stagger > 0;
            bool fierce = sim.Fierce(sim.CrabPower);
            crab.sprite = reeling || (c.Phase == CrabPhase.Leaving && c.beaten) ? Look(crabStartled, 8, fierce)
                : !gripping ? Look(crabWalk, 4, fierce)
                : c.LeftHolds && c.RightHolds ? Look(crabBoth, 5, fierce)
                : c.LeftHolds ? Look(crabLeft, 6, fierce) : Look(crabRight, 7, fierce);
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
