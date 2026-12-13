using UnityEngine;

namespace AquaHaven
{
    // One instance per tank. Gains are trims before the shared mixer faders.
    public sealed class CoveAudio : MonoBehaviour
    {
        [SerializeField] AudioSource ambient, effects, ui, music;
        [SerializeField] AudioClip pellet, nibble, pearl, growth, aura, shell;
        [SerializeField] AudioClip click, confirm, back;
        float nextCoin, nextBite, nextLink;

        public void Bind(AquariumSimulation simulation)
        {
            simulation.Ate += OnBite;
            simulation.Collected += OnCoin;
            simulation.Grew += OnGrowth;
            simulation.AuraChanged += OnLink;
            simulation.KoroCollected += OnKoro;
            ambient.Play();
            if (music.clip) music.Play();
        }

        public void Feed() => effects.PlayOneShot(pellet, .55f);
        public void Purchase(bool success) => ui.PlayOneShot(success ? confirm : back, .55f);
        public void Click() => ui.PlayOneShot(click, .55f);

        public void Pause(bool paused)
        {
            if (paused)
            {
                ambient.Pause();
                music.Pause();
                effects.Stop();
            }
            else
            {
                ambient.UnPause();
                music.UnPause();
            }
        }

        void OnBite(Goldie fish) => Limited(nibble, .5f, ref nextBite, .09f);
        void OnCoin(Vector2 position) => Limited(pearl, .48f, ref nextCoin, .075f);
        void OnGrowth(Goldie fish) => effects.PlayOneShot(growth, .62f);
        void OnKoro() => effects.PlayOneShot(shell, .2f);

        void OnLink(Goldie fish)
        {
            if (fish.boost > 0) Limited(aura, .32f, ref nextLink, 4);
        }

        void Limited(AudioClip sound, float gain, ref float next, float interval)
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + interval;
            effects.PlayOneShot(sound, gain);
        }
    }
}
