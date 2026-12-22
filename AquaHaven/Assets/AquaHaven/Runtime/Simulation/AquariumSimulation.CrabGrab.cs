using System;
using UnityEngine;

namespace AquaHaven
{
    // Reefcrab's grab (#209). While he grips the gate he snatches a Goldie that swims within reach with the nearer claw.
    // Enough hits on that claw free it, and the claw is then loose like any other; otherwise the Goldie is lost for good.
    // One at a time, with a pause between, and never a persistent favourite.
    public sealed partial class AquariumSimulation
    {
        // Caught in a claw, freed from it, and lost to it.
        public event Action<Goldie> CrabGrabbed, CrabFreed, Crushed;

        // How fast a claw pulls its catch in, and how long a freed Goldie keeps darting away.
        const float GrabPull = 9, FreedDart = 1.5f;
        // The catch makes its claw a bigger target.
        const float HeldTap = 1.4f;

        public bool CrabHolds(Goldie f) => State.crab.held > 0 && State.crab.held == f.id;
        // 1 as he grabs, 0 when the Goldie is lost.
        public float CrushLeft => State.crab.held > 0 && rules.CrabCrush > 0 ? Mathf.Clamp01(State.crab.crushIn / rules.CrabCrush) : 0;
        public int PryHits => rules.CrabPry;

        float ClawTap(CrabVisit c, int side) => rules.CrabClawRadius * (c.held > 0 && c.heldBy == side ? HeldTap : 1);

        // A held Goldie may sit slightly outside the water he stands beside; its saved place must stay inside.
        Vector2 HeldAt(int side)
        {
            var at = CrabClaw(side);
            return new Vector2(Mathf.Clamp(at.x, -8, 8), Mathf.Clamp(at.y, -3, 3));
        }

        void UpdateGrab(CrabVisit c)
        {
            if (c.held > 0)
            {
                var fish = State.fish[c.held - 1];
                fish.pos = Vector2.MoveTowards(fish.pos, HeldAt(c.heldBy), GrabPull * Step);
                fish.scared = Mathf.Max(fish.scared, FreedDart);
                if ((c.crushIn -= Step) > 0) return;
                int index = c.held - 1;
                LetGo(c);
                c.grabIn = rules.CrabGrabRest;
                Remove(index, true);
                return;
            }
            if ((c.grabIn = Mathf.Max(0, c.grabIn - Step)) > 0) return;
            Goldie prey = null;
            float best = rules.CrabReach * rules.CrabReach;
            foreach (var f in State.fish)
            {
                float far = Vector2.Scale(f.pos - CrabPos, TankScale).sqrMagnitude;
                if (far > best || !CanStarve(f) || ClawFor(c, f) == 0) continue;
                best = far;
                prey = f;
            }
            if (prey == null) return;
            c.heldBy = ClawFor(c, prey);
            c.held = prey.id;
            c.pried = 0;
            c.crushIn = rules.CrabCrush;
            prey.scared = FreedDart;
            for (int i = 0; i < State.food.Length; i++)
                if (State.food[i].owner == prey.id) State.food[i].owner = 0;
            CrabGrabbed?.Invoke(prey);
        }

        // The nearer claw, or the other one while that one is loose; 0 when neither can grab.
        int ClawFor(CrabVisit c, Goldie f)
        {
            int near = f.pos.x <= CrabPos.x ? -1 : 1;
            if (near < 0 ? c.LeftHolds : c.RightHolds) return near;
            return (near < 0 ? c.RightHolds : c.LeftHolds) ? -near : 0;
        }

        // A hit on the claw that holds a Goldie. True once it opens.
        bool Pry(CrabVisit c)
        {
            if (++c.pried < rules.CrabPry)
            {
                CrabHit?.Invoke();
                return false;
            }
            var fish = State.fish[c.held - 1];
            LetGo(c);
            c.grabIn = rules.CrabGrabRest;
            // It darts well clear of him, towards the open water.
            fish.goal = new Vector2(Mathf.Clamp(fish.pos.x - 6, -6.5f, 6.5f), Mathf.Clamp(fish.pos.y + 2, -2.3f, 2.3f));
            fish.scared = FreedDart;
            CrabFreed?.Invoke(fish);
            return true;
        }

        static void LetGo(CrabVisit c)
        {
            c.held = c.heldBy = c.pried = 0;
            c.crushIn = 0;
        }
    }
}
