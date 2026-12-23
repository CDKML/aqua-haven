using System;
using UnityEngine;

namespace AquaHaven
{
    // Saved by number: add new steps at the end.
    public enum GuideStep { None, Feed, Collect, Grow, Earn, Buy, Goals }

    // The first steps of a new player (#245), one thing at a time: feed Goldie, take its coin, grow it up, earn a little,
    // buy a second one, see the goals. Each step waits for the player, however long that takes. Food is free, coins do not
    // fade and nobody goes hungry meanwhile. After it, the first Adventure stays gentle until Lumi's glow has been used.
    public sealed partial class AquariumSimulation
    {
        public const int GuideCoins = 2, GuideReward = 50;
        // Hungry enough to eat at once and to show the bubble.
        const float GuideFullness = .2f;
        // The first steps are over, with their reward paid.
        public event Action GuideFinished;
        public GuideStep Guide => (GuideStep)State.guide;
        public bool Guiding => State.guide != 0;

        // No fish weakens from hunger yet: during the first steps, and in the Sunlit Cove Adventure until the first link.
        // The danger then starts together with Chomper's visits.
        public bool Gentle => Guiding || (Mode == GameMode.Adventure && missions != null && !Granted(MissionUnlock.Chomper));
        // While gentle, an empty fish waits here, well short of starving.
        float GentleEmpty => rules.StarveAfter * .5f;

        public void StartGuide() => State.guide = (int)GuideStep.Feed;
        public void SkipGuide() => State.guide = 0;

        // The last step ends when the player has seen the goals.
        public void GoalsSeen()
        {
            if (Guide == GuideStep.Goals) FinishGuide();
        }

        void FinishGuide()
        {
            State.guide = 0;
            State.balance = (int)Math.Min(int.MaxValue, (long)State.balance + GuideReward);
            GuideFinished?.Invoke();
        }

        // Meals still to go before the first Goldie grows, and coins to take in the Earn step.
        public int GuideLeft => Guide == GuideStep.Grow && State.fish.Count > 0
            ? Mathf.Max(1, rules.Meals(1) - State.fish[0].meals) : Mathf.Max(0, State.guideCoins + GuideCoins - State.collected);

        void UpdateGuide()
        {
            if (!Guiding || State.fish.Count == 0) return;
            var first = State.fish[0];
            switch (Guide)
            {
                case GuideStep.Feed:
                    first.fullness = Mathf.Min(first.fullness, GuideFullness);
                    if (State.firstMeal) Next();
                    return;
                case GuideStep.Collect:
                    if (State.collected > 0) Next();
                    else if (!Any(State.coins)) Produce(first);
                    return;
                case GuideStep.Grow:
                    if (first.stage > 0)
                    {
                        State.guideCoins = State.collected;
                        Next();
                        return;
                    }
                    first.fullness = Mathf.Min(first.fullness, GuideFullness);
                    // It grows with its last meal, without the usual wait.
                    if (first.meals >= rules.Meals(1)) first.age = Mathf.Max(first.age, rules.Age(1));
                    return;
                case GuideStep.Earn:
                    if (GuideLeft == 0) Next();
                    else Hurry(first);
                    return;
                case GuideStep.Buy:
                    if (State.fish.Count > 1)
                    {
                        if (missions != null) Next();
                        else FinishGuide();
                    }
                    else if (!CanBuy) Hurry(first);
                    return;
            }
        }

        void Next() => State.guide++;

        // A coin every couple of seconds while there is none to take.
        void Hurry(Goldie f)
        {
            if (!Any(State.coins)) f.production += Step * 4;
        }

        // Whether a pellet dropped now has a fish that wants it.
        public bool SomeoneEats
        {
            get
            {
                foreach (var f in State.fish) if (WantsFood(f)) return true;
                return false;
            }
        }

        bool WantsFood(Goldie f) => LearnsTheGlow(f) ||
            Hunger.SeeksFood(f.fullness, Hunger.EatsBelow(f.id, rules.EatsBelow, rules.AppetiteSpread), rules.FullFishIgnoreFood);

        // In an Adventure, a grown Goldie in Lumi's glow always takes the pellet that teaches what the glow does.
        bool LearnsTheGlow(Goldie f) => missions != null && State.lumi && !State.linkSeen && f.stage > 0 && f.boost > 0;
    }
}
