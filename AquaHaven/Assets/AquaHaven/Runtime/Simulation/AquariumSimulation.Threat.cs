using UnityEngine;

namespace AquaHaven
{
    // Visitors come back stronger (#255). Each one gains a step of power with every visit to an aquarium, and Chomper
    // starts a step higher in each new one. From FierceFrom on he is fierce: the game says so before he arrives, and his
    // bite costs a fish part of its meal. Relaxed Cove never changes: nothing there is in a hurry. Everything follows
    // from the visits already saved, so a tank keeps its strength when it is loaded.
    public sealed partial class AquariumSimulation
    {
        int Power(int visits, int start) => Mode.IsAdventure() ? Mathf.Min(visits + start, rules.ThreatMax) : 0;

        public int ChomperPower => Power(State.chomper.count, Mode == GameMode.Kingdom ? 2 : Mode == GameMode.Forest ? 1 : 0);
        public int EelPower => Power(State.eel.count, 0);
        public int CrabPower => Power(State.crab.count, 0);
        public bool Fierce(int power) => Mode.IsAdventure() && power >= rules.FierceFrom;

        public int ChomperHealth => rules.ChomperHealth + rules.PowerHealth * ChomperPower;
        float ChomperSpeed => rules.ChomperSpeed * (1 + rules.PowerSpeed * ChomperPower);
        // Coins he drops on top of what he stole.
        int ChomperBounty => rules.PowerBounty * ChomperPower;
        float NextChomper() => Mode.IsAdventure() ? rules.AdventureChomperGap(RandomUnit(), ChomperPower) : rules.ChomperGap(RandomUnit());

        // Fierce, Eelshade needs one more well-timed tap and Reefcrab one more broken grip.
        public int EelHits => rules.EelHits + (Fierce(EelPower) ? 1 : 0);
        public int CrabGrips => rules.CrabGrips + (Fierce(CrabPower) ? 1 : 0);
        public float CrabCrush => rules.CrabCrush * (1 - rules.PowerCrush * CrabPower);

        // The next Goldie's price (#256).
        public int GoldiePrice => rules.PriceFor(State.fish.Count);
    }
}