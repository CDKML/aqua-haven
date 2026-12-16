namespace AquaHaven
{
    public enum CoachTarget { None, Goldie, Lumi, Koro }

    // First-time guidance, derived only from the saved tank so it needs no extra settings: each purchase
    // is pointed out the first time it becomes affordable and never again once made.
    public static class Coach
    {
        public static CoachTarget Next(int fish, int capacity, int balance, int price, bool helpersUnlocked,
            bool lumi, int lumiPrice, bool koro, int koroPrice, bool koroUnlocked = true)
        {
            if (fish == 1 && fish < capacity && balance >= price) return CoachTarget.Goldie;
            if (fish < 2 || !helpersUnlocked) return CoachTarget.None;
            if (!lumi) return balance >= lumiPrice ? CoachTarget.Lumi : CoachTarget.None;
            if (!koro && koroUnlocked && balance >= koroPrice) return CoachTarget.Koro;
            return CoachTarget.None;
        }

        public static string Hint(CoachTarget target)
        {
            switch (target)
            {
                case CoachTarget.Goldie: return "Buy another Goldie up here";
                case CoachTarget.Lumi: return "You can afford Lumi: faster coins";
                case CoachTarget.Koro: return "You can afford Koro: it collects coins";
                default: return null;
            }
        }

        // Highlight pulse: scale offset in [0, amplitude]; still under Reduced motion.
        public static float Pulse(float time, float amplitude, bool reducedMotion) =>
            reducedMotion ? 0 : amplitude * (.5f + .5f * UnityEngine.Mathf.Sin(time * 4.2f));
    }
}
