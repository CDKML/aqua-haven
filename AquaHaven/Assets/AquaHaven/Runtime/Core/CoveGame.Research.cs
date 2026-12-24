using System;
using UnityEngine;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Research (#326) in the game: what is finished works in the tank at once, and a word says when one is ready.
    public sealed partial class CoveGame
    {
        public Research Research { get; private set; }
        // Tests move the clock on.
        public static long ClockAhead { get; set; }
        public static long ResearchNow => Research.SecondsOf(DateTime.UtcNow) + ClockAhead;
        float researchLook = 5;
        bool researchTold;

        void OpenResearch()
        {
            Research = new Research(store != null);
            ApplyResearch();
            Simulation.TulaFound += _ => sound.ShellOpens();
        }

        void ApplyResearch()
        {
            // The practice tank is the same for everyone.
            Simulation.Studied = Practicing ? 0 : Research.Done;
            view.CoinLife = Simulation.CoinLife;
        }

        // Research is for all aquariums; the one played last, which waits behind the start screen, pays for it (#347).
        public int ResearchPurse => Simulation.State.balance;
        public bool CanResearch => !Research.Complete && !Research.Running && ResearchPurse >= Research.Price;

        // The window's one button: collects what is ready, or starts the next.
        public void Investigate()
        {
            long now = ResearchNow;
            if (Research.Collect(now))
            {
                sound.Win();
                ApplyResearch();
            }
            else if (!Research.Complete && !Research.Running)
            {
                int price = Research.Price;
                bool paid = CanResearch && Research.Start(now);
                sound.Purchase(paid);
                if (!paid)
                {
                    hud.ResearchTooDear();
                    return;
                }
                Simulation.State.balance -= price;
                Save();
            }
        }

        void WatchResearch(float dt)
        {
            if (researchTold || hud.AtStart || Practicing || (researchLook -= dt) > 0) return;
            researchLook = 5;
            if (!Research.Ready(ResearchNow)) return;
            researchTold = true;
            hud.Notify(Say("Your research is ready! Collect it on the start screen"), 5);
        }
    }
}
