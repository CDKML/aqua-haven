using UnityEngine;

namespace AquaHaven
{
    // One instance per tank. Gains are trims before the shared mixer faders.
    // Performance: every source is created once by the builder (no runtime allocation), pitched cues
    // round-robin over a fixed pool of voices, and Update only runs while the music is ducking.
    public sealed class CoveAudio : MonoBehaviour
    {
        [SerializeField] AudioSource ambient, effects, ui, music;
        [Tooltip("Pooled voices for pitched cues; each pickup takes the next one so its pitch never bends another")]
        [SerializeField] AudioSource[] voices;
        [SerializeField] AudioClip pellet, nibble, pearl, growth, aura, shell;
        [SerializeField] AudioClip click, confirm, back;

        [Header("Coin chime (#20)")]
        [SerializeField, Range(0, 1)] float coinGain = .34f;
        [Tooltip("Pickups closer together than this build a chain that rises a semitone per link")]
        [SerializeField, Min(0)] float chainWindow = .7f;
        [SerializeField, Range(0, 12)] int chainCap = 5;
        [Tooltip("Random detune per pickup, as a fraction of pitch")]
        [SerializeField, Range(0, .1f)] float detune = .025f;

        [Header("Music ducking (#21)")]
        [Tooltip("Music level while a notification plays (growth, a purchase)")]
        [SerializeField, Range(0, 1)] float duckDepth = .55f;
        [SerializeField, Min(0)] float duckHold = .6f, duckRelease = 1.2f;

        float nextCoin, nextBite, nextLink, lastCoin = -10, duckedAt = -100, musicLevel;
        int chain, voice;
        readonly float[] levels = { 1, 1, 1 };
        bool rememberLevels;

        // Player volume (#9) is app-wide, kept in PlayerPrefs rather than a tank save.
        // Isolated runs (tests) start at full volume and never write the player's settings.
        public void LoadVolumes(bool remember)
        {
            rememberLevels = remember;
            for (int i = 0; i < levels.Length; i++)
                levels[i] = remember ? Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeRules.Key((SoundChannel)i), 1)) : 1;
        }

        // The mixer ignores parameter changes made during Awake, so the game applies them from Start.
        public void ApplyVolumes()
        {
            for (int i = 0; i < levels.Length; i++) ApplyVolume((SoundChannel)i);
        }

        public float Volume(SoundChannel channel) => levels[(int)channel];

        public void SetVolume(SoundChannel channel, float level)
        {
            levels[(int)channel] = Mathf.Clamp01(level);
            ApplyVolume(channel);
            if (rememberLevels) PlayerPrefs.SetFloat(VolumeRules.Key(channel), levels[(int)channel]);
        }

        public void SaveVolumes()
        {
            if (rememberLevels) PlayerPrefs.Save();
        }

        void ApplyVolume(SoundChannel channel)
        {
            var group = music.outputAudioMixerGroup;
            if (!group) return;
            float decibels = VolumeRules.Decibels(levels[(int)channel]);
            foreach (string parameter in VolumeRules.Parameters(channel)) group.audioMixer.SetFloat(parameter, decibels);
        }

        public void Bind(AquariumSimulation simulation)
        {
            simulation.Ate += OnBite;
            simulation.Collected += OnCoin;
            simulation.Grew += OnGrowth;
            simulation.AuraChanged += OnLink;
            simulation.KoroCollected += OnKoro;
            musicLevel = music.volume;
            enabled = false;
            ambient.Play();
            if (music.clip) music.Play();
        }

        public void Feed() => effects.PlayOneShot(pellet, .55f);
        public void Click() => ui.PlayOneShot(click, .55f);

        public void Purchase(bool success)
        {
            ui.PlayOneShot(success ? confirm : back, .55f);
            if (success) Duck();
        }

        public void Pause(bool paused)
        {
            if (paused)
            {
                ambient.Pause();
                music.Pause();
                effects.Stop();
                foreach (var v in voices) v.Stop();
            }
            else
            {
                ambient.UnPause();
                music.UnPause();
            }
        }

        void OnBite(Goldie fish) => Limited(nibble, .5f, ref nextBite, .09f);
        void OnKoro() => effects.PlayOneShot(shell, .28f);

        void OnGrowth(Goldie fish)
        {
            effects.PlayOneShot(growth, .62f);
            Duck();
        }

        void OnLink(Goldie fish)
        {
            if (fish.boost > 0) Limited(aura, .32f, ref nextLink, 4);
        }

        // Quieter than before, slightly detuned each time, rising for quick chains; throttled for bursts.
        void OnCoin(Vector2 position)
        {
            float now = Time.unscaledTime;
            if (now < nextCoin) return;
            nextCoin = now + .075f;
            chain = SoundRules.Chain(chain, now - lastCoin, chainWindow, chainCap);
            lastCoin = now;
            if (voices == null || voices.Length == 0)
            {
                effects.PlayOneShot(pearl, coinGain);
                return;
            }
            var source = voices[voice];
            voice = (voice + 1) % voices.Length;
            source.pitch = SoundRules.Pitch(chain, Random.value, detune);
            source.PlayOneShot(pearl, coinGain);
        }

        void Limited(AudioClip sound, float gain, ref float next, float interval)
        {
            if (Time.unscaledTime < next) return;
            next = Time.unscaledTime + interval;
            effects.PlayOneShot(sound, gain);
        }

        void Duck()
        {
            if (!music.clip) return;
            duckedAt = Time.unscaledTime;
            enabled = true;
        }

        void Update()
        {
            float since = Time.unscaledTime - duckedAt;
            music.volume = musicLevel * SoundRules.Duck(since, duckHold, duckRelease, duckDepth);
            if (since > duckHold + duckRelease) enabled = false;
        }
    }
}
