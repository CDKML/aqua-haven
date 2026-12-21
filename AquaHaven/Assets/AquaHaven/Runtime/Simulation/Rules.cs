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

        // 0 above the Hungry line; rises through Hungry and the empty-belly grace period; 1 once starving.
        // The last 70% of the ramp is the grace countdown, so the tint deepens right before the fish starves.
        public static float Warning(float fullness, float emptyFor, float starveAfter)
        {
            if (fullness > HungryAt) return 0;
            if (fullness > 0) return .3f * (1 - fullness / HungryAt);
            return starveAfter <= 0 ? 1 : .3f + .7f * Mathf.Clamp01(emptyFor / starveAfter);
        }

        // Hidden appetite (#10): a fish eats only below its threshold, which sits above the Peckish cue so a fish
        // starts eating again before its hunger bubble shows. Each fish's threshold is shifted by up to ±spread,
        // derived from its id (no RNG draw, so replays and saves are unchanged), so feeding can't be timed exactly.
        public static float EatsBelow(int fishId, float eatsBelow, float spread) =>
            Mathf.Clamp01(eatsBelow + spread * (2 * Unit(fishId) - 1));

        public static bool SeeksFood(float fullness, float threshold, bool fullFishIgnoreFood) =>
            !fullFishIgnoreFood || fullness < threshold;

        // Deterministic 0..1 from an integer (integer hash: identical on every platform).
        static float Unit(int id)
        {
            uint h = unchecked((uint)id * 2654435761u);
            h ^= h >> 15;
            h = unchecked(h * 2246822519u);
            h ^= h >> 13;
            return (h & 0xFFFF) / 65535f;
        }
    }

    // Floor coins pulse in their final seconds so the player can tell they are about to vanish.
    // Fish body tint. A muted, cooler body while peckish; a warm coral wash once hungry that deepens through
    // the grace period; and a slow red pulse while starving (a steady red under Reduced motion). Warm against
    // the blue water, and always paired with the droop and the hunger bubble so colour is never the only cue.
    public static class FishTint
    {
        public static Color Of(float need, float warning, bool starving, float time, bool reducedMotion,
            Color peckish, Color hungry, Color starvingColor, float pulseRate)
        {
            Color tint = Color.Lerp(Color.white, peckish, need);
            tint = Color.Lerp(tint, hungry, warning);
            if (!starving) return tint;
            float pulse = reducedMotion || pulseRate <= 0 ? 1 : .5f + .5f * Mathf.Sin(2 * Mathf.PI * pulseRate * time);
            return Color.Lerp(hungry, starvingColor, pulse);
        }
    }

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

    // Sound rules (#20, #21), pure so they can be tested without audio hardware.
    public static class SoundRules
    {
        // Pickups within the window build a chain; each link climbs the chime one step of a major pentatonic scale,
        // up to the cap, so overlapping notes always stay consonant.
        public static int Chain(int previous, float sinceLast, float window, int cap) =>
            sinceLast <= window ? Mathf.Min(previous + 1, cap) : 0;

        static readonly int[] Pentatonic = { 0, 2, 4, 7, 9 };

        // Semitones above the base note for a chain link: root, 2nd, 3rd, 5th, 6th, then the next octave.
        public static int Steps(int chain) => chain <= 0 ? 0 : 12 * (chain / 5) + Pentatonic[chain % 5];

        // The chain's scale step; a lone pickup (chain 0) also gets a small detune (random01 in 0..1, spread as a
        // fraction) for variety, while chained notes stay in tune so a quick sweep never beats against itself.
        // atTop counts pickups in a row at the cap: every other one drops a fourth (octave, then the fifth below it),
        // so a long sweep rings a two-note chime instead of repeating one alarm-like note.
        public static float Pitch(int chain, float random01, float spread, int atTop = 0) =>
            Mathf.Pow(2, (Steps(chain) - (atTop % 2 == 1 ? 5 : 0)) / 12f) * (chain > 0 ? 1 : 1 + spread * (2 * random01 - 1));

        // Music level multiplier after a notification: held at depth, then eased back to 1 over release.
        public static float Duck(float sinceEvent, float hold, float release, float depth)
        {
            if (sinceEvent < 0) return 1;
            if (sinceEvent <= hold) return depth;
            if (release <= 0) return 1;
            return Mathf.Lerp(depth, 1, Mathf.SmoothStep(0, 1, (sinceEvent - hold) / release));
        }
    }

    // Pellets on the sand fade out over their grace period; Reduced motion keeps them steady until they go (#52).
    public static class PelletFade
    {
        public static float Alpha(float onSand, float grace, bool reducedMotion) =>
            reducedMotion || grace <= 0 ? 1 : Mathf.Clamp01(1 - onSand / grace);
    }

    public enum SoundChannel { Music, Effects, Ambience }

    // Player volume settings (#9): a 0-1 slider level to mixer decibels, muted at the bottom.
    public static class VolumeRules
    {
        public const float Muted = -80;

        // 20*log10 keeps the slider perceptually even; below 1% the channel is silent.
        public static float Decibels(float level) => level <= .01f ? Muted : 20 * Mathf.Log10(Mathf.Min(1, level));

        public static string Key(SoundChannel channel) => "AquaHaven.Volume." + channel;

        // Exposed mixer parameters each channel drives; Effects also carries the UI taps.
        public static string[] Parameters(SoundChannel channel) =>
            channel == SoundChannel.Music ? MusicParameters : channel == SoundChannel.Effects ? EffectParameters : AmbientParameters;

        static readonly string[] MusicParameters = { "MusicVolume" }, EffectParameters = { "SfxVolume", "UiVolume" },
            AmbientParameters = { "AmbientVolume" };
    }

    // Chomper's encounter (#43): Idle until triggered, a telegraphed Warning, Active hunting, then Retreating off screen.
    public enum ChomperPhase { Idle, Warning, Active, Retreating }
}
