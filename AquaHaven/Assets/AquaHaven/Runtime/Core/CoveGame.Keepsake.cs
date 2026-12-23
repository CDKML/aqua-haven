using UnityEngine;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Tapping the keepsake on show uses its power (#271). Words always say what it did, or why it did nothing.
    public sealed partial class CoveGame
    {
        // Seconds of play before the first hint, so it does not meet the welcome messages.
        const float KeepsakeHint = 8;
        float keepsakeHintIn = KeepsakeHint;

        // What each keepsake does, for the shell's window and the message in the tank.
        public static string PowerOf(Keepsake keepsake) => keepsake switch
        {
            Keepsake.Lantern => Say("All your fish make coins faster for a while"),
            Keepsake.Float => Say("Collects every loose coin"),
            Keepsake.Starfish => Say("Feeds your hungriest fish"),
            Keepsake.Wheel => Say("Pushes an enemy away"),
            Keepsake.Bottle => Say("Brings you a few coins"),
            Keepsake.Chest => Say("Brings a sunken treasure"),
            Keepsake.Crown => Say("Feeds every hungry fish"),
            _ => "",
        };

        static string NothingToDo(Keepsake keepsake) => keepsake switch
        {
            Keepsake.Lantern => Say("It helps once a Goldie has grown"),
            Keepsake.Float => Say("There are no loose coins right now"),
            Keepsake.Wheel => Say("There is no enemy right now"),
            Keepsake.Chest => Say("A treasure is already here"),
            _ => Say("Nobody is hungry right now"),
        };

        // True when the press landed on the keepsake, so it never also feeds.
        public bool TapKeepsake(Vector2 screen)
        {
            if (Simulation.Paused || Simulation.Guiding || !view.TouchesKeepsake(screen)) return false;
            var keepsake = Simulation.Keepsake;
            switch (Simulation.UseKeepsake())
            {
                case KeepsakeUse.Used:
                    sound.ShellOpens();
                    view.KeepsakeUsed();
                    Haptics.Pulse(28, 140);
                    if (keepsake == Keepsake.Bottle) hud.Reward(view.KeepsakeAt, AquariumSimulation.BottleCoins);
                    hud.Notify(PowerOf(keepsake), 3);
                    dirty = true;
                    break;
                case KeepsakeUse.Resting:
                    hud.Notify(Say("Resting. Ready again in {0} s", Mathf.CeilToInt(Simulation.KeepsakeLeft)), 2);
                    break;
                default:
                    hud.Notify(NothingToDo(keepsake), 2);
                    break;
            }
            return true;
        }

        void DrawKeepsake(float dt)
        {
            Simulation.Keepsake = (Keepsake)view.Keepsake;
            view.DrawKeepsake(Simulation, dt);
            // Until the first use in this aquarium, one hint per visit, given when a tap would do something.
            if (keepsakeHintIn <= 0 || Simulation.State.keepsakeUses > 0 || !Simulation.KeepsakeHelps) return;
            if ((keepsakeHintIn -= dt) <= 0) hud.Notify(Say("Your keepsake is glowing. Tap it!"), 4);
        }
    }
}
