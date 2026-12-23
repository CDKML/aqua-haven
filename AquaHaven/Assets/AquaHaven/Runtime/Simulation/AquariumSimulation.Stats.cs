using System;
using System.Collections.Generic;

namespace AquaHaven
{
    // Play stats and the Cove win (#80). Pure rules on the fixed clock, saved with the tank.
    // History is sampled every statEvery seconds; when it fills, every other sample is dropped and the
    // interval doubles, so a tank of any age keeps at most MaxSamples points and a constant save size.
    public sealed partial class AquariumSimulation
    {
        public const int MaxSamples = 120;
        public const float FirstSampleEvery = 30;
        public const int FinalStage = 2;

        // Raised once when the Cove tank is full of fully grown Goldies, until the player keeps playing.
        public event Action Won;
        bool winRaised;

        // A full tank in which every Goldie has reached its final stage, in either mode (#101). Adventure's win, the
        // Sanctuary goal, also needs the whole reef restored (#13); see SanctuaryReached.
        public bool TankComplete
        {
            get
            {
                if (State.fish.Count < rules.Capacity) return false;
                foreach (var f in State.fish) if (f.stage < FinalStage) return false;
                return true;
            }
        }

        // The win: a complete tank, with the reef fully restored in Adventure (always so in the Cove).
        public bool SanctuaryReached => TankComplete && ReefRestored;

        public int GrownCount
        {
            get
            {
                int grown = 0;
                foreach (var f in State.fish) if (f.stage >= FinalStage) grown++;
                return grown;
            }
        }

        // After the win screen: the tank carries on indefinitely and never shows it again.
        public void KeepPlaying()
        {
            State.won = true;
            winRaised = false;
        }

        void UpdateStats()
        {
            State.playTime += Step;
            if (State.coinHistory.Count == 0 || (State.statClock += Step) >= State.statEvery - Step / 2)
            {
                if (State.coinHistory.Count > 0) State.statClock = Math.Max(0, State.statClock - State.statEvery);
                Sample();
            }
            if (!State.won && !winRaised && SanctuaryReached)
            {
                winRaised = true;
                Won?.Invoke();
            }
        }

        void Sample()
        {
            if (State.coinHistory.Count >= MaxSamples)
            {
                Halve(State.coinHistory);
                Halve(State.fishHistory);
                Halve(State.grownHistory);
                State.statEvery *= 2;
            }
            if (State.coinHistory.Count == 0) State.statStart = State.playTime;
            State.coinHistory.Add(State.earned);
            State.fishHistory.Add(State.fish.Count);
            State.grownHistory.Add(GrownCount);
        }

        // Keeps samples 0, 2, 4…, so sample k still sits at k * statEvery once the interval doubles.
        static void Halve(List<int> samples)
        {
            int kept = 0;
            for (int i = 0; i < samples.Count; i += 2) samples[kept++] = samples[i];
            samples.RemoveRange(kept, samples.Count - kept);
        }
    }
}
