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

        // The window's one button: collects what is ready, or starts the next.
        public void Investigate()
        {
            long now = ResearchNow;
            if (Research.Collect(now))
            {
                sound.Win();
                ApplyResearch();
            }
            else if (Research.Start(now)) sound.Purchase(true);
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
