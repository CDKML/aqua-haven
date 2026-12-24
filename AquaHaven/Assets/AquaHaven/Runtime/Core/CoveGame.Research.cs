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
        // The phone says when one is finished, also with the game closed (#366).
        public static INotices Notices;
        float researchLook = 5;
        bool researchTold;

        void OpenResearch()
        {
            Research = new Research(store != null);
            ReadPurses(store != null ? Application.persistentDataPath : null);
            ApplyResearch();
            if (store != null) Notices ??= new PhoneNotices();
            PlanNotice();
            Simulation.TulaFound += _ => sound.ShellOpens();
        }

        void ApplyResearch()
        {
            // The practice tank is the same for everyone.
            Simulation.Studied = Practicing ? 0 : Research.Done;
            view.CoinLife = Simulation.CoinLife;
        }

        // Research works in every aquarium, and the player chooses which one pays (#353).
        public GameMode Payer { get; private set; }
        Purses purses;

        public void ReadPurses(string folder)
        {
            purses = new Purses(folder, rules.Variant);
            Payer = Mode;
        }

        // An aquarium's coins, or Purses.None when it was never played.
        public int Purse(GameMode mode) => mode != Mode ? purses.Coins(mode)
            : store != null && !tankSaved[(int)mode] ? Purses.None : Simulation.State.balance;

        bool ResearchWaits => !Research.Complete && !Research.Running;
        public bool CanPay => ResearchWaits && Purse(Payer) >= Research.Price;

        public bool CanResearch
        {
            get
            {
                if (!ResearchWaits) return false;
                for (int i = 0; i < GameModes.Count; i++) if (Purse((GameMode)i) >= Research.Price) return true;
                return false;
            }
        }

        // The window opens on the aquarium played last, or on the richest when that one cannot pay.
        public void SuggestPayer()
        {
            Payer = Mode;
            if (CanPay) return;
            for (int i = 0; i < GameModes.Count; i++) if (Purse((GameMode)i) > Purse(Payer)) Payer = (GameMode)i;
        }

        public void ChoosePayer(GameMode mode)
        {
            sound.Click();
            Payer = mode;
            hud.PayerChosen();
        }

        bool PayResearch(int price)
        {
            if (!CanPay) return false;
            if (Payer != Mode) return purses.Pay(Payer, price);
            Simulation.State.balance -= price;
            Save();
            return true;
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
            else if (!Research.Complete && !Research.Running)
            {
                bool paid = PayResearch(Research.Price);
                sound.Purchase(paid);
                if (paid)
                {
                    Research.Start(now);
                    // Asked here, where it is clear what it is for.
                    Notices?.Ask();
                }
                else hud.ResearchTooDear();
            }
            PlanNotice();
        }

        // Also on every launch: the language, the clock or a restarted phone may have changed it.
        void PlanNotice()
        {
            if (Notices == null) return;
            long left = Research.Left(ResearchNow);
            if (left > 0) Notices.Plan(Say("Research"), Say("Research ready!"),
                Say("{0} \u00b7 Tap to collect", CoveHud.StudyName((Study)Research.Done)), left);
            else Notices.Cancel();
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
