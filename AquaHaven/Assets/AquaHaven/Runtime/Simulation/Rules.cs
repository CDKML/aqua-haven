using UnityEngine;

namespace AquaHaven
{
    public enum Appetite { Starving, Hungry, Peckish, Content, Sated }

    // Pure hunger rules shared by the simulation and the fish cue.
    public static class Hunger
    {
        // Production slows at or below this fullness (GAME_DESIGN: hunger slows production).
        public const float HungryAt = .22f;

        // Starving: the belly has been empty for starveAfter seconds. Hungry is the warning stage before it.
        public static bool IsStarving(float emptyFor, float starveAfter) => emptyFor >= starveAfter;

        public static Appetite Of(float fullness, float emptyFor, float starveAfter, float peckishBelow, float satedAt)
        {
            if (fullness <= 0 && IsStarving(emptyFor, starveAfter)) return Appetite.Starving;
            if (fullness <= HungryAt) return Appetite.Hungry;
            if (fullness < peckishBelow) return Appetite.Peckish;
            return fullness >= satedAt ? Appetite.Sated : Appetite.Content;
        }

        // 0 when at or above the peckish line, 1 when empty. Drives the subtle body tint.
        public static float Need(float fullness, float peckishBelow) =>
            peckishBelow <= 0 ? 0 : Mathf.Clamp01(1 - fullness / peckishBelow);

        // Proposal, off by default: sated fish leave pellets for hungrier fish.
        public static bool SeeksFood(float fullness, float satedAt, bool satedIgnoresFood) =>
            !satedIgnoresFood || fullness < satedAt;
    }

    // Floor coins pulse in their final seconds so the player can tell they are about to vanish.
    public static class CoinExpiry
    {
        public static bool Warning(float floorTime, float life, float warning) =>
            floorTime > 0 && warning > 0 && life - floorTime <= warning;

        // 1 = fully visible. The pulse starts bright and doubles its rate by the end of the window.
        // Reduced motion replaces the pulse with a steady fade.
        public static float Alpha(float floorTime, float life, float warning, float rate, float dim, bool reducedMotion)
        {
            if (!Warning(floorTime, life, warning)) return 1;
            float remaining = Mathf.Max(0, life - floorTime);
            if (reducedMotion) return Mathf.Lerp(dim, 1, remaining / warning);
            float elapsed = warning - remaining;
            float phase = rate * (elapsed + elapsed * elapsed / (2 * warning));
            return dim + (1 - dim) * (.5f + .5f * Mathf.Cos(2 * Mathf.PI * phase));
        }
    }

    // Lumi drifts in a slow figure-eight around its home, carrying the aura with it.
    public static class LumiPath
    {
        public static Vector2 At(float time, Vector2 roam, float lap)
        {
            if (lap <= 0) return TankState.LumiPosition;
            float a = 2 * Mathf.PI * time / lap;
            return TankState.LumiPosition + new Vector2(roam.x * Mathf.Sin(a), roam.y * Mathf.Sin(2 * a));
        }
    }
}
