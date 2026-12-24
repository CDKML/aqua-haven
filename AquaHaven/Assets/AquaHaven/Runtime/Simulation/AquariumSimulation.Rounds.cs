using System.Collections.Generic;
using UnityEngine;

namespace AquaHaven
{
    // Permanent upgrades (#332), one level at a time. Saved by number: add new ones at the end.
    public enum Boon { Savings, Shoal, Koro, Lumi, Bloo, Momo, Scales, Bellies, Taps }

    // Rounds (#332): once an aquarium is restored it can begin again with one more permanent upgrade, and all of them are
    // there from the first second. Each aquarium has its own. Visitors begin each round a step stronger and Chomper takes
    // a little more, so a round stays a game. A restart before the aquarium is restored keeps them but adds none.
    public sealed partial class AquariumSimulation
    {
        public const int BoonCount = (int)Boon.Taps + 1, BoonsOffered = 3, SavingsCoins = 250, MostRoundHealth = 10;
        const float ScalesWorth = .2f, BelliesLast = .25f;

        // The helpers, coins and shoals come early in the row; what is passed over comes round again.
        static readonly Boon[] BoonOrder =
            { Boon.Koro, Boon.Savings, Boon.Scales, Boon.Lumi, Boon.Shoal, Boon.Taps, Boon.Bloo, Boon.Bellies, Boon.Momo };

        public static int BoonTop(Boon boon) => boon switch
        {
            Boon.Savings or Boon.Shoal or Boon.Bellies => 3,
            Boon.Scales => 4,
            Boon.Taps => 2,
            _ => 1,
        };

        public static int BoonLevel(TankState state, Boon boon) => (int)boon < state.boons.Length ? state.boons[(int)boon] : 0;
        public int BoonLevel(Boon boon) => BoonLevel(State, boon);
        // The first round is 1.
        public int Round => State.round + 1;

        // Permanent upgrade levels not chosen yet.
        public int BoonsLeft
        {
            get
            {
                int left = 0;
                foreach (var boon in BoonOrder) left += Mathf.Max(0, BoonTop(boon) - BoonLevel(boon));
                return left;
            }
        }

        // Restored, with something still to choose: the next round can begin. The win screen opens a moment before the last
        // goal is marked done.
        public bool RoundReady => Mode.IsAdventure() && missions != null && BoonsLeft > 0 && (SanctuaryReached || TankProgress.Restored(State, missions));

        // The upgrades to choose from: always the same ones in the same round, so there is nothing to reroll.
        public List<Boon> BoonOffer()
        {
            var offer = new List<Boon>(BoonsOffered);
            for (int i = 0; i < BoonOrder.Length && offer.Count < BoonsOffered; i++)
            {
                var boon = BoonOrder[(State.round * BoonsOffered + i) % BoonOrder.Length];
                if (BoonLevel(boon) < BoonTop(boon)) offer.Add(boon);
            }
            return offer;
        }

        // The aquarium to begin again with: everything permanent stays, and a new round adds what was chosen.
        public TankState Again(Boon? chosen)
        {
            var sim = new AquariumSimulation(rules, null, Ecosystem ? Experiment.Ecosystem : Experiment.Classic, Mode);
            var next = sim.State;
            next.reducedMotion = State.reducedMotion;
            next.round = State.round;
            next.boons = new int[BoonCount];
            for (int i = 0; i < BoonCount; i++) next.boons[i] = BoonLevel((Boon)i);
            if (chosen is { } boon && RoundReady && BoonLevel(boon) < BoonTop(boon))
            {
                next.boons[(int)boon]++;
                next.round++;
            }
            sim.Endow();
            return next;
        }

        void Endow()
        {
            State.balance += SavingsCoins * BoonLevel(Boon.Savings);
            State.koro = BoonLevel(Boon.Koro) > 0;
            State.lumi = BoonLevel(Boon.Lumi) > 0;
            State.momo = BoonLevel(Boon.Momo) > 0;
            if (State.momo) State.momoLesson = MomoKnown;
            for (int i = 0; i < BoonLevel(Boon.Shoal); i++)
            {
                AddFish(Destination());
                var fish = State.fish[State.fish.Count - 1];
                fish.stage = 1;
                fish.meals = MealsToGrow(1);
                fish.age = rules.Age(1);
            }
            State.bloo = BoonLevel(Boon.Bloo) > 0;
            if (State.bloo) State.blooPos = Guarded();
        }

        int Worth(in Drop coin) => Mathf.RoundToInt(rules.ValueOf(coin) * (1 + ScalesWorth * BoonLevel(Boon.Scales)));
        float FullFor => UpgradeValue(Upgrade.Meals) * (1 + BelliesLast * BoonLevel(Boon.Bellies)) * GrassFull;
        int TapPower => 1 + BoonLevel(Boon.Taps);
        int RoundHealth => Mathf.Min(MostRoundHealth, rules.PowerHealth * State.round);

        // What a permanent upgrade gives at a level, for the window that offers it.
        public static float BoonValue(Boon boon, int level) => boon switch
        {
            Boon.Savings => SavingsCoins * level,
            Boon.Scales => ScalesWorth * level,
            Boon.Bellies => BelliesLast * level,
            Boon.Taps => 1 + level,
            _ => level,
        };
    }
}
