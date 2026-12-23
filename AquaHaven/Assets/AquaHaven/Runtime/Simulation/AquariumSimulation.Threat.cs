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

        int ChomperStart => Mode == GameMode.Kingdom ? 2 : Mode == GameMode.Forest ? 1 : 0;
        public int ChomperPower => Power(State.chomper.count, ChomperStart);
        public int EelPower => Power(State.eel.count, 0);
        public int CrabPower => Power(State.crab.count, 0);
        public bool Fierce(int power) => Mode.IsAdventure() && power >= rules.FierceFrom;

        public int ChomperHealth => rules.ChomperHealth + rules.PowerHealth * ChomperPower;
        float ChomperSpeed => rules.ChomperSpeed * (1 + rules.PowerSpeed * ChomperPower);
        // Strong enough, he brings another on every other visit (#279): known from the visits, never from chance.
        public bool PairDue
        {
            get
            {
                int over = State.chomper.count + ChomperStart - rules.PairFrom;
                return Mode.IsAdventure() && over >= 0 && over % 2 == 0;
            }
        }

        public Encounter Mate => State.mate;
        // Two are on their way or hunting.
        public bool Paired => State.mate.Phase == ChomperPhase.Warning || State.mate.Phase == ChomperPhase.Active;
        public int HealthOf(Encounter c) => c.full > 0 ? c.full : ChomperHealth;
        Encounter Other(Encounter c) => c == State.chomper ? State.mate : State.chomper;

        // The hunting Chomper closest to a point; the first one when only he, or nobody, hunts.
        Encounter NearestChomper(Vector2 p) => State.mate.Phase == ChomperPhase.Active &&
            (State.chomper.Phase != ChomperPhase.Active ||
             (State.mate.pos - p).sqrMagnitude < (State.chomper.pos - p).sqrMagnitude) ? State.mate : State.chomper;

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