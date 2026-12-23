using System;
using UnityEngine;

namespace AquaHaven
{
    // Adventure starvation (#7). In Adventure only, a fish that stays empty past the starving threshold shows a
    // countdown; feeding it in time rescues it, otherwise it dies at StarveDeath seconds empty. Persistent
    // favourites and the Cove sandbox are never at risk, and nothing runs offline: the clock only advances in play.
    public sealed partial class AquariumSimulation
    {
        public event Action<Goldie> StarveWarned, Rescued, Starved;
        // Raised once when an Adventure tank has no fish and cannot afford another one, even with every coin in the water.
        public event Action Stranded;
        bool strandRaised;

        public bool CanStarve(Goldie f) => Mode.IsAdventure() && !f.persistent;

        // Seconds until this fish dies, or a negative value while it is not in danger.
        public float TimeLeft(Goldie f) =>
            CanStarve(f) && Starving(f) ? Mathf.Max(0, rules.StarveDeath - f.empty) : -1;

        public bool IsStranded
        {
            get
            {
                if (!Mode.IsAdventure() || State.fish.Count > 0) return false;
                long reachable = State.balance;
                foreach (var c in State.coins) if (c.active) reachable += rules.ValueOf(c);
                return reachable < GoldiePrice;
            }
        }

        void UpdateStarvation()
        {
            if (!Mode.IsAdventure()) return;
            for (int i = State.fish.Count - 1; i >= 0; i--)
            {
                var f = State.fish[i];
                if (!CanStarve(f) || !Starving(f)) continue;
                if (!f.warned)
                {
                    f.warned = true;
                    StarveWarned?.Invoke(f);
                }
                if (f.empty >= rules.StarveDeath) Remove(i);
            }
            if (!strandRaised && IsStranded)
            {
                strandRaised = true;
                Stranded?.Invoke();
            }
        }

        // Fish ids are list positions + 1, used by food reservations, Chomper's target and Reefcrab's catch: shift them down.
        void Remove(int index, bool crushed = false)
        {
            var dead = State.fish[index];
            int id = dead.id;
            State.fish.RemoveAt(index);
            for (int k = index; k < State.fish.Count; k++) State.fish[k].id = k + 1;
            for (int i = 0; i < State.food.Length; i++)
            {
                ref Drop d = ref State.food[i];
                if (d.owner == id) d.owner = 0;
                else if (d.owner > id) d.owner--;
            }
            foreach (var c in new[] { State.chomper, State.mate })
            {
                if (c.target == id)
                {
                    c.target = 0;
                    c.retarget = 0;
                }
                else if (c.target > id) c.target--;
            }
            var crab = State.crab;
            if (crab.held == id) LetGo(crab);
            else if (crab.held > id) crab.held--;
            MournGoldie();
            (crushed ? Crushed : Starved)?.Invoke(dead);
        }
    }
}
