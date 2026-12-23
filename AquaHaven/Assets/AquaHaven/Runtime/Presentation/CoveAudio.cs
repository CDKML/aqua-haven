using UnityEngine;

namespace AquaHaven
{
    // One instance per tank. Gains are trims before the shared mixer faders.
    // Performance: every source is created once by the builder (no runtime allocation), pitched cues
    // round-robin over a fixed pool of voices. The music sources keep one timeline for the whole tank.
    public sealed class CoveAudio : MonoBehaviour
    {
        [SerializeField] AudioSource ambient, effects, ui, music, undertow, chomperWarning;
        [Tooltip("Pooled voices for pitched cues; each pickup takes the next one so its pitch never bends another")]
        [SerializeField] AudioSource[] voices;
        [SerializeField] AudioClip pellet, nibble, pearl, growth, aura, shell;
        [SerializeField] AudioClip click, confirm, back;
        [SerializeField] AudioClip chomperEntrance, chomperTap, chomperLunge, encounterClear;
        [Tooltip("Bloo (#49): inflating as Chomper closes in, and the shove; the shove wins over a tap at the same moment")]
        [SerializeField] AudioClip blooInflate, blooRepel;
        [SerializeField] AudioClip starveWarning, fishLost, enemyLoss, adventureRetry;
        [Tooltip("Eelshade (#179): two falling notes as it coils, the same two rising as Lumi is free")]
        [SerializeField] AudioClip eelCoil, eelRelease;
        [Tooltip("Momo (#280): joining, and letting go of a pellet")]
        [SerializeField] AudioClip momoJoin, momoDrop;
        [Tooltip("Reefcrab (#196): both claws on the gate, and the last one coming loose")]
        [SerializeField] AudioClip crabGrip, crabRelease;
        [Tooltip("The daily shell opening (#254), the first look at a new aquarium (#253), and a stronger Chomper in place of his usual warning (#255)")]
        [SerializeField] AudioClip dailyShell, newAquarium, strongEnemy;
        AudioClip usualWarning;
        [Tooltip("Calm loops of the other tanks (#198); the Cove and Sunlit Cove play the music source's own clip. Same length and tempo as Undertow")]
        [SerializeField] AudioClip forestMusic, kingdomMusic;

        [Header("Coin chime (#20)")]
        [SerializeField, Range(0, 1)] float coinGain = .34f;
        [Tooltip("Pickups closer together than this build a chain that climbs a major pentatonic scale")]
        [SerializeField, Min(0)] float chainWindow = .7f;
        [SerializeField, Range(0, 12)] int chainCap = 5;
        [Tooltip("Random detune per pickup, as a fraction of pitch")]
        [SerializeField, Range(0, .1f)] float detune = .025f;

        [Header("Music ducking (#21)")]
        [Tooltip("Music level during notifications and key encounter cues")]
        [SerializeField, Range(0, 1)] float duckDepth = .55f;
        [SerializeField, Min(0)] float duckHold = .6f, duckRelease = 1.2f;

        float nextCoin, nextBite, nextGulp, nextLink, nextChomperTap, lastCoin = -10, duckedAt = -100, musicLevel;
        const float RetreatFadeDuration = 4;
        const float AfterglowReduction = .32f;
        AquariumSimulation simulation;
        ChomperPhase musicPhase;
        float warningDuration, intensity, warningFrom, retreatFrom, retreatElapsed = RetreatFadeDuration;
        double scheduledMusicStart = double.NegativeInfinity;
        bool hasUndertow, startMusicOnResume, warningStarted;
        int chain, voice;
        readonly float[] levels = { 1, 1, 1 };
        bool rememberLevels;
        // A tap impact waits one frame so a Bloo shove landing at the same moment can take its place (#49).
        const float RepelPriority = .2f;
        int pendingTap = -1;
        // Tap impacts actually played; tests use it to check a shove takes their place.
        public int TapCues { get; private set; }
        float tapsMutedUntil;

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

        // Moving a sound slider plays its channel alone, although the pause menu keeps the tank silent (#200): the music
        // or the water for a moment, or coin notes for the effects.
        const float PreviewTime = 1.6f, PreviewGap = .24f;
        SoundChannel previewing;
        float previewUntil, nextPreview;
        bool previewOn;
        // The channel being played for a slider, or null (test hook), and the coin notes played for Effects.
        public SoundChannel? Previewing => previewOn ? previewing : (SoundChannel?)null;
        public int PreviewNotes { get; private set; }

        public void Preview(SoundChannel channel)
        {
            if (!simulation.Paused) return;
            if (previewOn && previewing != channel) EndPreview();
            previewUntil = Time.unscaledTime + PreviewTime;
            if (channel == SoundChannel.Effects && Time.unscaledTime >= nextPreview)
            {
                nextPreview = Time.unscaledTime + PreviewGap;
                Pitched(pearl, coinGain, PreviewNotes++ % 2 == 0 ? 1 : 1.25f);
            }
            if (previewOn) return;
            previewOn = true;
            previewing = channel;
            if (channel == SoundChannel.Music) ResumeMusic();
            else if (channel == SoundChannel.Ambience) ambient.UnPause();
            StartCoroutine(PreviewRuns());
        }

        System.Collections.IEnumerator PreviewRuns()
        {
            while (previewOn && Time.unscaledTime < previewUntil) yield return null;
            EndPreview();
        }

        // Silences the channel again, unless play has resumed and wants it anyway.
        public void EndPreview()
        {
            if (!previewOn) return;
            previewOn = false;
            StopAllCoroutines();
            if (!simulation.Paused) return;
            if (previewing == SoundChannel.Music) HoldMusic();
            else if (previewing == SoundChannel.Ambience) ambient.Pause();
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

        public void Bind(AquariumSimulation simulation, float warningDuration)
        {
            this.simulation = simulation;
            simulation.Ate += OnBite;
            simulation.Collected += OnCoin;
            simulation.Grew += OnGrowth;
            simulation.AuraChanged += OnLink;
            simulation.KoroCollected += OnKoro;
            simulation.ChomperChanged += OnChomperChanged;
            simulation.ChomperHit += OnChomperHit;
            simulation.Scared += OnChomperLunge;
            simulation.BlooBracing += OnBlooBracing;
            simulation.BlooRepelled += OnBlooRepelled;
            // Sunken treasure (#28): a shimmer as it arrives, a bright chime and a high coin when taken.
            simulation.TreasureArrived += _ => effects.PlayOneShot(aura, .5f);
            simulation.TreasureCollected += _ =>
            {
                effects.PlayOneShot(growth, .55f);
                effects.PlayOneShot(pearl, coinGain * 1.3f);
            };
            simulation.CoinStolen += OnCoinStolen;
            simulation.EelChanged += OnEelChanged;
            simulation.EelHit += OnEelHit;
            simulation.EelMissed += OnEelMissed;
            simulation.CrabChanged += OnCrabChanged;
            simulation.CrabLatched += OnCrabLatched;
            simulation.CrabBroke += OnCrabBroke;
            simulation.CrabHit += OnEelHit;
            // Each tank has its own calm loop (#198). They do not preload: this one is loaded before the scheduled start
            // below, and the others, one of which may have played in the last tank, give their memory back.
            var shared = music.clip;
            var own = simulation.Mode == GameMode.Forest ? forestMusic : simulation.Mode == GameMode.Kingdom ? kingdomMusic : shared;
            if (own) music.clip = own;
            Release(shared);
            Release(forestMusic);
            Release(kingdomMusic);
            if (music.clip) music.clip.LoadAudioData();
            musicPhase = simulation.Chomper.Phase;
            musicLevel = music.volume;
            hasUndertow = music.clip && undertow && undertow.clip;
            if (hasUndertow)
            {
                this.warningDuration = warningDuration;
                intensity = musicPhase == ChomperPhase.Active ? 1 :
                    musicPhase == ChomperPhase.Warning ? WarningIntensity() : 0;
            }
            ApplyMusicMix(1);
            enabled = musicPhase == ChomperPhase.Warning;
            ambient.Play();
            StartMusic();
        }

        void Release(AudioClip loop)
        {
            if (loop && loop != music.clip) loop.UnloadAudioData();
        }

        void StartMusic()
        {
            if (hasUndertow)
            {
                scheduledMusicStart = AudioSettings.dspTime + .1;
                music.PlayScheduled(scheduledMusicStart);
                undertow.PlayScheduled(scheduledMusicStart);
            }
            else if (music.clip) music.Play();
        }

        void OnDestroy()
        {
            if (simulation == null) return;
            simulation.ChomperChanged -= OnChomperChanged;
            simulation.ChomperHit -= OnChomperHit;
            simulation.Scared -= OnChomperLunge;
            simulation.BlooBracing -= OnBlooBracing;
            simulation.BlooRepelled -= OnBlooRepelled;
            simulation.CoinStolen -= OnCoinStolen;
            simulation.EelChanged -= OnEelChanged;
            simulation.EelHit -= OnEelHit;
            simulation.EelMissed -= OnEelMissed;
            simulation.CrabChanged -= OnCrabChanged;
            simulation.CrabLatched -= OnCrabLatched;
            simulation.CrabBroke -= OnCrabBroke;
            simulation.CrabHit -= OnEelHit;
        }

        public void Feed() => effects.PlayOneShot(pellet, .55f);
        public void MomoJoins() => effects.PlayOneShot(momoJoin, .6f);
        public void MomoFeeds() => effects.PlayOneShot(momoDrop, .4f);
        public void Click() => ui.PlayOneShot(click, .55f);

        // The win screen (#80): the growth flourish, louder, with the music ducked under it.
        public void Win()
        {
            effects.PlayOneShot(growth, .8f);
            Duck();
        }

        // Adventure starvation (#7), Codex auditions: a fish starts its countdown, a fish is lost, the Adventure restarts.
        // A reef stage growing back (#13): the treasure chime over a soft growth swell.
        public void ReefGrows()
        {
            effects.PlayOneShot(aura, .5f);
            effects.PlayOneShot(growth, .4f);
        }

        public void StarveWarning() => effects.PlayOneShot(starveWarning, .6f);

        public void FishLost()
        {
            effects.PlayOneShot(fishLost, .7f);
            Duck();
        }

        // A Goldie lost to an enemy (#98): a thump and falling bubbles, in place of the starvation cue.
        public int EnemyLossCues { get; private set; }

        public void EnemyLoss()
        {
            EnemyLossCues++;
            effects.PlayOneShot(enemyLoss, .7f);
            Duck();
        }

        public void ShellOpens() => effects.PlayOneShot(dailyShell, .6f);

        public void Arrive()
        {
            effects.PlayOneShot(newAquarium, .6f);
            Duck();
        }

        public void Retry() => ui.PlayOneShot(adventureRetry, .6f);

        public void Purchase(bool success)
        {
            ui.PlayOneShot(success ? confirm : back, .55f);
            if (success) Duck();
        }

        public void Pause(bool paused)
        {
            EndPreview();
            if (paused)
            {
                ambient.Pause();
                StopChomperWarning();
                HoldMusic();
                effects.Stop();
                foreach (var v in voices) v.Stop();
            }
            else
            {
                ambient.UnPause();
                ResumeMusic();
            }
        }

        void HoldMusic()
        {
            if (scheduledMusicStart > AudioSettings.dspTime)
            {
                // A pause before the first sample cancels both scheduled starts.
                music.Stop();
                undertow.Stop();
                scheduledMusicStart = double.NegativeInfinity;
                startMusicOnResume = true;
                return;
            }
            music.Pause();
            if (hasUndertow) undertow.Pause();
        }

        void ResumeMusic()
        {
            if (startMusicOnResume)
            {
                startMusicOnResume = false;
                StartMusic();
                return;
            }
            music.UnPause();
            if (hasUndertow) undertow.UnPause();
        }

        void OnBite(Goldie fish) => Limited(nibble, .5f, ref nextBite, .09f);
        // Chomper snatching a coin (#95): the nibble, lower and heavier, on a voice so its pitch bends nothing else.
        void OnCoinStolen(Vector2 from)
        {
            if (Time.unscaledTime < nextGulp) return;
            nextGulp = Time.unscaledTime + .12f;
            Pitched(nibble, .75f, .68f);
        }

        // A cue at another pitch, on a pooled voice so it bends nothing else.
        void Pitched(AudioClip sound, float gain, float pitch)
        {
            if (voices == null || voices.Length == 0)
            {
                effects.PlayOneShot(sound, gain);
                return;
            }
            var source = voices[voice];
            voice = (voice + 1) % voices.Length;
            source.pitch = pitch;
            source.PlayOneShot(sound, gain);
        }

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

        // Quieter than before; a lone pickup is slightly detuned, a quick chain climbs a pentatonic scale in tune (#152).
        // Pickups in a row at the top of the chain, so the top note alternates (#152).
        int atTop;

        // A goal's coin reaching the purse (#292): the pickup note, climbing with each one.
        public void CoinLands() => Chime(false);

        // A rare pearl (#27) rings brighter: the coin note a fourth higher with a soft chime over it.
        void OnCoin(Vector2 position) => Chime(simulation != null && simulation.LastPickupPearl);

        void Chime(bool rare)
        {
            float now = Time.unscaledTime;
            if (now < nextCoin) return;
            nextCoin = now + .075f;
            int before = chain;
            chain = SoundRules.Chain(chain, now - lastCoin, chainWindow, chainCap);
            atTop = chain > 0 && chain == chainCap && before == chainCap ? atTop + 1 : 0;
            lastCoin = now;
            if (rare) effects.PlayOneShot(growth, .32f);
            if (voices == null || voices.Length == 0)
            {
                effects.PlayOneShot(pearl, coinGain);
                return;
            }
            var source = voices[voice];
            voice = (voice + 1) % voices.Length;
            source.pitch = SoundRules.Pitch(chain, Random.value, detune, atTop) * (rare ? 1.335f : 1);
            source.PlayOneShot(pearl, rare ? coinGain * 1.2f : coinGain);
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

        void OnChomperChanged(ChomperPhase phase)
        {
            if (phase != ChomperPhase.Warning) StopChomperWarning();
            if (phase == ChomperPhase.Warning) warningFrom = intensity;
            if ((musicPhase is ChomperPhase.Warning or ChomperPhase.Active) &&
                (phase is ChomperPhase.Retreating or ChomperPhase.Idle))
            {
                retreatFrom = intensity;
                retreatElapsed = 0;
            }
            if (phase == ChomperPhase.Active && chomperEntrance) effects.PlayOneShot(chomperEntrance, .62f);
            if (phase == ChomperPhase.Retreating && encounterClear)
            {
                effects.PlayOneShot(encounterClear, .62f);
                Duck();
            }
            musicPhase = phase;
            enabled = true;
        }

        void OnChomperHit()
        {
            if (!chomperTap || Time.unscaledTime < tapsMutedUntil) return;
            pendingTap = Time.frameCount;
            enabled = true;
        }

        // An octave up: at its own pitch the tap sits below what a phone speaker plays (#183).
        void OnEelHit()
        {
            if (chomperTap) Pitched(chomperTap, 1, 2);
        }

        // The tap again, low and dull: that one did nothing.
        void OnEelMissed() => Pitched(back, .8f, .7f);

        // Eelshade cues actually started; tests check that each step of a visit has one.
        public int EelCues { get; private set; }
        // The coil notes a fourth lower announce him.
        const float EelArrivalPitch = .75f;

        void OnEelChanged(EelPhase from, EelPhase to)
        {
            if (to == EelPhase.Approaching && eelCoil)
            {
                Pitched(eelCoil, .8f, EelArrivalPitch);
                EelCues++;
                Duck();
            }
            if (to == EelPhase.Coiled && eelCoil)
            {
                effects.PlayOneShot(eelCoil, 1);
                EelCues++;
                Duck();
            }
            if (from != EelPhase.Coiled) return;
            if (eelRelease)
            {
                effects.PlayOneShot(eelRelease, 1);
                EelCues++;
                Duck();
            }
            // The fish link again at once; the release already says so.
            nextLink = Time.unscaledTime + 4;
        }

        // Reefcrab cues actually started (test hook).
        public int CrabCues { get; private set; }

        void CrabCue(AudioClip clip, float pitch)
        {
            if (!clip) return;
            if (pitch == 1) effects.PlayOneShot(clip, 1);
            else Pitched(clip, .8f, pitch);
            CrabCues++;
            Duck();
        }

        // His grip a fourth lower announces him, as Eelshade's coil does.
        void OnCrabChanged(CrabPhase from, CrabPhase to)
        {
            if (to == CrabPhase.Approaching) CrabCue(crabGrip, EelArrivalPitch);
            else if (to == CrabPhase.Leaving && !simulation.Crab.beaten) CrabCue(crabRelease, 1);
        }

        void OnCrabLatched() => CrabCue(crabGrip, 1);
        void OnCrabBroke() => CrabCue(crabRelease, 1);

        void OnBlooBracing()
        {
            if (blooInflate) effects.PlayOneShot(blooInflate, .5f);
        }

        void OnBlooRepelled()
        {
            pendingTap = -1;
            tapsMutedUntil = Time.unscaledTime + RepelPriority;
            if (!blooRepel) return;
            effects.PlayOneShot(blooRepel, .7f);
            Duck();
        }

        void OnChomperLunge(Goldie fish)
        {
            if (chomperLunge) effects.PlayOneShot(chomperLunge, .62f);
        }

        void UpdateChomperWarning()
        {
            if (warningStarted || !chomperWarning || !chomperWarning.clip || simulation.Paused) return;
            warningStarted = true;
            if (!usualWarning) usualWarning = chomperWarning.clip;
            var clip = chomperWarning.clip = strongEnemy && simulation.Fierce(simulation.ChomperPower) ? strongEnemy : usualWarning;
            // A saved or paused warning resumes at the corresponding point in the telegraph.
            int sample = Mathf.Max(0, Mathf.FloorToInt(simulation.Chomper.timer * clip.frequency));
            if (sample >= clip.samples) return;
            chomperWarning.timeSamples = sample;
            chomperWarning.Play();
            Duck();
        }

        void StopChomperWarning()
        {
            if (!warningStarted) return;
            chomperWarning.Stop();
            warningStarted = false;
        }

        float WarningIntensity()
        {
            float progress = warningDuration > 0 ? simulation.Chomper.timer / warningDuration : 1;
            return Mathf.SmoothStep(warningFrom, 1, progress);
        }

        void ApplyMusicMix(float duck)
        {
            music.volume = musicLevel * duck * (1 - AfterglowReduction * intensity);
            if (hasUndertow) undertow.volume = musicLevel * duck * intensity;
        }

        void Update()
        {
            if (pendingTap >= 0 && Time.frameCount > pendingTap)
            {
                pendingTap = -1;
                float before = nextChomperTap;
                Limited(chomperTap, .65f, ref nextChomperTap, .075f);
                if (nextChomperTap != before) TapCues++;
            }
            if (musicPhase == ChomperPhase.Warning) UpdateChomperWarning();
            if (hasUndertow && !simulation.Paused)
            {
                switch (musicPhase)
                {
                    case ChomperPhase.Warning:
                        intensity = WarningIntensity();
                        break;
                    case ChomperPhase.Active:
                        intensity = 1;
                        break;
                    default:
                        retreatElapsed = Mathf.Min(RetreatFadeDuration, retreatElapsed + Time.unscaledDeltaTime);
                        intensity = Mathf.SmoothStep(retreatFrom, 0, retreatElapsed / RetreatFadeDuration);
                        break;
                }
            }
            float since = Time.unscaledTime - duckedAt;
            ApplyMusicMix(SoundRules.Duck(since, duckHold, duckRelease, duckDepth));
            enabled = pendingTap >= 0 || since < duckHold + duckRelease || musicPhase == ChomperPhase.Warning ||
                hasUndertow && (musicPhase == ChomperPhase.Active ? intensity < 1 : retreatElapsed < RetreatFadeDuration);
        }
    }
}
