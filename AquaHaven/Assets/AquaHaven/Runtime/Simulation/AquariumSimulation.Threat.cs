using UnityEngine;

namespace AquaHaven
{
    // Visitors come back stronger (#255). Each one gains a step of power with every visit to an aquarium, and Chomper
    // starts a step higher in each new one. From FierceFrom on he is fierce: the game says so before he arrives, and his
    // bite costs a fish part of its meal. Relaxed Cove never changes: nothing there is in a hurry. Everything follows
    // from what the tank has saved, so it keeps its strength when it is loaded.
    // Starting over must never be the best way on (#306): each Goldie lost makes the next visits a step weaker, and the
    // visits of older saves, from before visitors grew, do not count.
    public sealed partial class AquariumSimulation
    {
        public const int ThreatVersion = 1;

        int Power(int visits, Calm calm, int start) => Mode.IsAdventure() ? Mathf.Min(Counted(visits, calm) + start, rules.ThreatMax) : 0;
        static int Counted(int visits, Calm calm) => Mathf.Max(0, visits - calm.visits);

        // Called once, for a tank from before strength was settled.
        void ForgetOldVisits()
        {
            State.chomperCalm.visits = State.chomper.count;
            State.eelCalm.visits = State.eel.count;
            State.crabCalm.visits = State.crab.count;
        }

        void MournGoldie()
        {
            State.chomperCalm.lost++;
            State.eelCalm.lost++;
            State.crabCalm.lost++;
        }

        // As a visit begins, so nobody changes strength while in the tank. Visits beyond the strongest are dropped first,
        // or the losses would not be felt.
        void Settle(Calm calm, int visits, int start)
        {
            if (calm.lost == 0) return;
            calm.visits = Mathf.Min(visits, Mathf.Max(calm.visits, visits + start - rules.ThreatMax) + calm.lost);
            calm.lost = 0;
        }

        int ChomperStart => (Mode == GameMode.Kingdom ? 2 : Mode == GameMode.Forest ? 1 : 0) + State.round;
        public int ChomperPower => Power(State.chomper.count, State.chomperCalm, ChomperStart);
        public int EelPower => Power(State.eel.count, State.eelCalm, State.round);
        public int CrabPower => Power(State.crab.count, State.crabCalm, State.round);
        public bool Fierce(int power) => Mode.IsAdventure() && power >= rules.FierceFrom;

        public int ChomperHealth => rules.ChomperHealth + rules.PowerHealth * ChomperPower + RoundHealth;
        float ChomperSpeed => rules.ChomperSpeed * (1 + rules.PowerSpeed * ChomperPower) * KelpDrag;
        // Strong enough, he brings another on every other visit (#279): known from the visits, never from chance.
        public bool PairDue
        {
            get
            {
                int over = Counted(State.chomper.count, State.chomperCalm) + ChomperStart - rules.PairFrom;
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
        // On his first visit there is twice the time to free a Goldie, while the lesson is read (#321).
        public float CrabCrush => rules.CrabCrush * (1 - rules.PowerCrush * CrabPower) * (State.crab.count == 0 ? 2 : 1);

        // The next Goldie's price (#256).
        public int GoldiePrice => rules.PriceFor(State.fish.Count);
    }
}