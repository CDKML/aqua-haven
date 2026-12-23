using System;
using UnityEngine;

namespace AquaHaven
{
    // Momo, who feeds the fish (#280). She swims to the hungriest one and throws it a pellet, for the usual price of food,
    // then rests a moment. At first she only helps fish that are very hungry; an upgrade makes her notice sooner (#295). Her
    // pellets do not count against the player's food limit. While Chomper hunts she hides, so the player still has the tank
    // to look after. One Momo per tank.
    public sealed partial class AquariumSimulation
    {
        // She throws from beside the fish, on the side she comes from, and hides in a corner.
        const float MomoReach = .5f, MomoAbove = .5f, MomoAside = 2.1f, MomoWatches = .8f, MomoHurry = 2.4f;
        // Seconds from the wind-up until the pellet reaches the fish.
        public const float MomoThrowTime = .65f;
        // Her lesson (#295): she shows it once, then what it costs, then what the player can do.
        public const int MomoShows = 0, MomoCosts = 1, MomoGrows = 2, MomoKnown = 3;
        const float MomoCostsTime = 5, MomoGrowsTime = 9;
        public static readonly Vector2 MomoCorner = new Vector2(-6.4f, -2.3f);
        public event Action<Goldie> MomoThrew, MomoFed;
        float momoThrow, momoLessonTime;
        Vector2 momoVelocity;

        public bool MomoUnlocked => Ecosystem && (State.momo || (missions != null ? Granted(MissionUnlock.Momo) : State.lumi && State.koro));
        public bool MomoHiding => State.momo && (State.chomper.Phase == ChomperPhase.Active || State.mate.Phase == ChomperPhase.Active);
        // On her way to a fish with a pellet in her paws.
        public bool MomoCarrying { get; private set; }
        // The fish she is looking after now, or null.
        public Goldie MomoGuest { get; private set; }
        // From 0, winding up, to 1, when the pellet arrives; -1 when she is not throwing.
        public float MomoThrowing => momoThrow > 0 ? 1 - momoThrow / MomoThrowTime : -1;
        public Vector2 MomoVelocity => momoVelocity;

        public bool BuyMomo()
        {
            if (!BuyHelper(ref State.momo, rules.MomoPrice, MomoUnlocked)) return false;
            // She swims in from the side.
            State.momoPos = new Vector2(-7.8f, -.6f);
            State.momoRest = 0;
            return true;
        }

        void UpdateMomo()
        {
            State.momoRest = Mathf.Max(0, State.momoRest - Step);
            TeachMomo();
            if (MomoHiding || MomoGuest == null || !State.fish.Contains(MomoGuest) || !CanServe(MomoGuest))
            {
                // Nothing is paid for a throw cut short.
                momoThrow = 0;
                MomoGuest = MomoHiding ? null : HungriestGuest();
            }
            var fish = MomoGuest;
            bool ready = fish != null && State.momoRest <= 0 && State.balance >= rules.Food;
            MomoCarrying = ready && momoThrow <= 0;
            bool watches = !MomoHiding && State.momoRest > UpgradeValue(Upgrade.MomoRest) - MomoWatches;
            var to = MomoHiding ? MomoCorner : fish != null ? Beside(fish) : MomoIdle();
            Swim(watches || momoThrow > 0 ? State.momoPos : to, UpgradeValue(Upgrade.MomoSpeed) * (MomoHiding ? MomoHurry : 1));
            if (!ready)
            {
                momoThrow = 0;
                return;
            }
            if (momoThrow <= 0)
            {
                if ((State.momoPos - to).sqrMagnitude > MomoReach * MomoReach) return;
                momoThrow = MomoThrowTime;
                MomoThrew?.Invoke(fish);
                return;
            }
            momoThrow -= Step;
            if (momoThrow > 0) return;
            momoThrow = 0;
            int slot = SpawnAt(State.food, fish.pos);
            if (slot < 0) return;
            State.balance -= rules.Food;
            State.food[slot].tier = Drop.Served;
            State.food[slot].owner = fish.id;
            State.momoRest = UpgradeValue(Upgrade.MomoRest);
            State.momoMeals++;
            if (State.momoLesson == MomoShows) NextMomoLesson();
            MomoGuest = null;
            MomoFed?.Invoke(fish);
        }

        // She picks up speed and slows down again instead of starting and stopping dead.
        void Swim(Vector2 to, float speed)
        {
            var wish = Vector2.ClampMagnitude((to - State.momoPos) * 4, speed);
            momoVelocity = Vector2.MoveTowards(momoVelocity, wish, speed * 4 * Step);
            var at = State.momoPos + momoVelocity * Step;
            State.momoPos = new Vector2(Mathf.Clamp(at.x, -7.8f, 7.8f), Mathf.Clamp(at.y, -2.8f, 2.8f));
        }

        bool CanServe(Goldie f) => f.chew <= 0 && f.scared <= 0 && WantsFood(f) && !CrabHolds(f) && Target(f.id) < 0;

        // The hungriest fish that would eat now and has no pellet on the way; the lowest id when two are alike.
        Goldie HungriestGuest()
        {
            Goldie best = null;
            foreach (var f in State.fish)
                if (f.fullness <= UpgradeValue(Upgrade.MomoSense) && CanServe(f) && (best == null || f.fullness < best.fullness)) best = f;
            return best;
        }

        Vector2 Beside(Goldie f)
        {
            float side = State.momoPos.x < f.pos.x ? -1 : 1;
            // Near the glass she goes around to the open side.
            if (Mathf.Abs(f.pos.x + side * MomoAside) > 7.4f) side = -side;
            return new Vector2(f.pos.x + side * MomoAside, Mathf.Clamp(f.pos.y + MomoAbove, -2.4f, 2.4f));
        }

        // Waiting, she drifts slowly from side to side above the sand.
        Vector2 MomoIdle() => new Vector2(3.5f * Mathf.Sin(State.playTime * .25f), -1.2f + .5f * Mathf.Sin(State.playTime * .6f));

        // Once per tank, in quiet water. For her first meal one fish gets very hungry, so the player sees what she waits for.
        void TeachMomo()
        {
            if (State.momoLesson >= MomoKnown || !MomoLessonQuiet) return;
            if (State.momoLesson == MomoShows)
            {
                if (MomoGuest != null || State.momoRest > 0 || State.balance < rules.Food) return;
                Goldie pupil = null;
                foreach (var f in State.fish)
                    if (f.chew <= 0 && f.scared <= 0 && !CrabHolds(f) && Target(f.id) < 0 && (pupil == null || f.fullness < pupil.fullness)) pupil = f;
                if (pupil != null) pupil.fullness = Mathf.Min(pupil.fullness, GuideFullness);
                return;
            }
            momoLessonTime += Step;
            if (momoLessonTime >= (State.momoLesson == MomoCosts ? MomoCostsTime : MomoGrowsTime)) NextMomoLesson();
        }

        public bool MomoLessonQuiet => State.chomper.Phase == ChomperPhase.Idle && State.mate.Phase == ChomperPhase.Idle &&
            Eel.Phase == EelPhase.Idle && Crab.Phase == CrabPhase.Idle;

        void NextMomoLesson()
        {
            State.momoLesson++;
            momoLessonTime = 0;
        }

        // The player found the upgrades the lesson points at.
        public void UpgradesSeen()
        {
            if (State.momo && State.momoLesson == MomoGrows) NextMomoLesson();
        }
    }
}
