using UnityEngine;
using UnityEngine.SceneManagement;

namespace AquaHaven
{
    // The tutorial again, whenever the player likes (#304): a fresh Sunlit Cove to practise in, from the first pellet to
    // Lumi's light. It is never saved, sets no best time and opens nothing, so the player's own aquariums stay as they are.
    public sealed partial class CoveGame
    {
        // Long enough to see the big coin come out of the light.
        const float PracticeRest = 2.5f;
        public static bool Practicing { get; private set; }
        static GameMode cameFrom;
        static bool calm;
        float practised;

        public void Practice()
        {
            sound.Click();
            Save();
            RememberGuided();
            metrics?.Leave("switched");
            if (!Practicing) cameFrom = Mode;
            calm = Simulation.State.reducedMotion;
            Practicing = Launched = true;
            Mode = GameMode.Adventure;
            store = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // Back to the start screen, with the aquarium the player came from.
        public void EndPractice()
        {
            sound.Click();
            ForgetPractice();
            Mode = cameFrom;
            Launched = false;
            store = null;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public static void ForgetPractice() => Practicing = false;

        void BeginPractice()
        {
            Simulation.State.reducedMotion = calm;
            Simulation.StartGuide();
        }

        void LookAtPractice()
        {
            if (!Practicing || Simulation.Paused) return;
            var state = Simulation.State;
            // Nobody has to save up for her here.
            if (Simulation.LumiUnlocked && !state.lumi) state.balance = Mathf.Max(state.balance, rules.LumiPrice);
            if (!state.linkSeen || (practised += Time.unscaledDeltaTime) < PracticeRest) return;
            water.Cancel();
            Simulation.Paused = true;
            sound.Purchase(true);
            hud.ShowPractised(true);
        }
    }
}
