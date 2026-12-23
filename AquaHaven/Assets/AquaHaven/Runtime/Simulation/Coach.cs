using static AquaHaven.Words;

namespace AquaHaven
{
    public enum CoachTarget { None, Goldie, Lumi, Koro, Bloo, Momo }

    // First-time guidance, derived only from the saved tank so it needs no extra settings: each purchase
    // is pointed out the first time it becomes affordable and never again once made.
    public static class Coach
    {
        public static CoachTarget Next(int fish, int capacity, int balance, int price, bool helpersUnlocked,
            bool lumi, int lumiPrice, bool koro, int koroPrice, bool koroUnlocked = true,
            bool blooUnlocked = false, bool bloo = false, int blooPrice = 0,
            bool momoUnlocked = false, bool momo = false, int momoPrice = 0)
        {
            if (fish == 1 && fish < capacity && balance >= price) return CoachTarget.Goldie;
            if (fish < 2 || !helpersUnlocked) return CoachTarget.None;
            if (!lumi) return balance >= lumiPrice ? CoachTarget.Lumi : CoachTarget.None;
            if (!koro && koroUnlocked && balance >= koroPrice) return CoachTarget.Koro;
            // Bloo unlocks once Chomper has shown up, so this points at him after the first encounter (#46).
            if (!bloo && blooUnlocked && balance >= blooPrice) return CoachTarget.Bloo;
            if (!momo && momoUnlocked && balance >= momoPrice) return CoachTarget.Momo;
            return CoachTarget.None;
        }

        public static string Hint(CoachTarget target)
        {
            switch (target)
            {
                case CoachTarget.Goldie: return Say("Buy another Goldie up here");
                case CoachTarget.Lumi: return Say("You can afford Lumi: faster coins");
                case CoachTarget.Koro: return Say("You can afford Koro: it collects coins");
                case CoachTarget.Bloo: return Say("You can afford Bloo: it fights Chomper");
                case CoachTarget.Momo: return Say("You can afford Momo: she feeds your fish");
                default: return null;
            }
        }

        // Highlight pulse: scale offset in [0, amplitude]; still under Reduced motion.
        public static float Pulse(float time, float amplitude, bool reducedMotion) =>
            reducedMotion ? 0 : amplitude * (.5f + .5f * UnityEngine.Mathf.Sin(time * 4.2f));
    }
}
