using UnityEngine;

namespace CDKGames.Mobile
{
    // Both loops stay running. Only their gains change.
    public sealed class MusicBlend
    {
        float from, target, elapsed, duration;
        public float Intensity { get; private set; }

        public void Transition(bool danger, float seconds)
        {
            float next = danger ? 1 : 0;
            if (next == target && seconds > 0) return;
            from = Intensity;
            target = next;
            elapsed = 0;
            duration = seconds;
            if (!(duration > 0)) Intensity = target;
        }

        public void Tick(float delta)
        {
            if (!(delta > 0) || Intensity == target) return;
            elapsed += delta;
            Intensity = Mathf.SmoothStep(from, target, elapsed / duration);
        }

        public void Apply(AudioSource bed, AudioSource layer, float volume, float reduction = .32f)
        {
            float gain = Mathf.Clamp01(volume);
            bed.volume = gain * (1 - Mathf.Clamp01(reduction) * Intensity);
            layer.volume = gain * Intensity;
        }
    }
}
