using System;
using UnityEngine;

namespace AquaHaven
{
    // Momo, who feeds the fish (#280). She swims to the hungriest one and drops a pellet beside it, for the usual price of
    // food, then rests a moment. Her pellets do not count against the player's food limit. While Chomper hunts she hides,
    // so the player still has the tank to look after. One Momo per tank.
    public sealed partial class AquariumSimulation
    {
        // She lets go of the pellet beside the fish, on the side she comes from, and hides in a corner.
        const float MomoReach = .4f, MomoAbove = .4f, MomoAside = 1.5f, MomoWatches = .6f;
        static readonly Vector2 MomoCorner = new Vector2(-6.4f, -2.3f);
        public event Action<Goldie> MomoFed;

        public bool MomoUnlocked => Ecosystem && (State.momo || (missions != null ? Granted(MissionUnlock.Momo) : State.lumi && State.koro));
        public bool MomoHiding => State.momo && (State.chomper.Phase == ChomperPhase.Active || State.mate.Phase == ChomperPhase.Active);
        // On her way to a fish with a pellet in her paws.
        public bool MomoCarrying { get; private set; }

        public bool BuyMomo()
        {
            if (!BuyHelper(ref State.momo, rules.MomoPrice, MomoUnlocked)) return false;
            State.momoPos = MomoIdle();
            State.momoRest = 0;
            return true;
        }

        void UpdateMomo()
        {
            State.momoRest = Mathf.Max(0, State.momoRest - Step);
            // She stays a moment to watch the fish she just fed.
            if (!MomoHiding && State.momoRest > UpgradeValue(Upgrade.MomoRest) - MomoWatches) return;
            var fish = MomoHiding ? null : MomoGuest();
            MomoCarrying = fish != null && State.momoRest <= 0 && State.balance >= rules.Food;
            var to = MomoHiding ? MomoCorner : fish != null ? Beside(fish) : MomoIdle();
            State.momoPos = Vector2.MoveTowards(State.momoPos, to, UpgradeValue(Upgrade.MomoSpeed) * Step);
            if (!MomoCarrying || (State.momoPos - to).sqrMagnitude > MomoReach * MomoReach) return;
            int slot = SpawnAt(State.food, Vector2.MoveTowards(State.momoPos, fish.pos, .7f));
            if (slot < 0) return;
            State.balance -= rules.Food;
            State.food[slot].tier = Drop.Served;
            State.food[slot].owner = fish.id;
            State.momoRest = UpgradeValue(Upgrade.MomoRest);
            State.momoMeals++;
            MomoCarrying = false;
            MomoFed?.Invoke(fish);
        }

        // The hungriest fish that would eat now and has no pellet on the way; the lowest id when two are alike.
        Goldie MomoGuest()
        {
            Goldie best = null;
            foreach (var f in State.fish)
                if (f.fullness <= rules.MomoServesBelow && f.chew <= 0 && f.scared <= 0 && WantsFood(f) && !CrabHolds(f) &&
                    Target(f.id) < 0 && (best == null || f.fullness < best.fullness)) best = f;
            return best;
        }

        Vector2 Beside(Goldie f) => new Vector2(Mathf.Clamp(f.pos.x + (State.momoPos.x < f.pos.x ? -MomoAside : MomoAside), -7, 7), Mathf.Clamp(f.pos.y + MomoAbove, -2.6f, 2.6f));

        // Waiting, she drifts slowly from side to side above the sand.
        Vector2 MomoIdle() => new Vector2(3.5f * Mathf.Sin(State.playTime * .25f), -1.4f + .4f * Mathf.Sin(State.playTime * .6f));
    }
}
