using System;
using UnityEngine;

namespace AquaHaven
{
    // Attack music (#330): each enemy has a rock theme. Its start leads into a loop, and its end plays once as the enemy
    // leaves. The aquarium's own loop keeps running underneath, silent, and comes back afterwards.
    public sealed partial class CoveAudio
    {
        [Serializable]
        public struct Theme
        {
            public AudioClip start, loop, end;
            [Range(0, 1)] public float gain;
        }

        [Header("Attack music (#330)")]
        [Tooltip("Chomper, Eelshade and Reefcrab, in that order")]
        [SerializeField] Theme[] themes;
        [SerializeField] AudioSource attackLoop;

        // Ahead of the audio clock, so that a start and its loop are scheduled together.
        const double Soon = .05;
        const float Crossfade = .1f, CalmReturns = 3, ShortestStart = .15f;
        AudioSource attackStart, attackEnd;
        int theme = -1;
        double loopAt, heldBeforeLoop;
        float loopGain, startGain, endGain, attack, attackFade = 1, lastGain;
        bool attackHeld;

        // Test hooks: whose theme plays (-1 for none), and whether it has reached its loop.
        public int AttackTheme => theme;
        public bool AttackLooping => theme >= 0 && AudioSettings.dspTime >= loopAt;

        bool Attacking(int enemy) => enemy switch
        {
            0 => simulation.Chomper.Phase is ChomperPhase.Warning or ChomperPhase.Active,
            1 => simulation.Eel.Phase is EelPhase.Approaching or EelPhase.Coiled,
            _ => simulation.Crab.Phase is CrabPhase.Approaching or CrabPhase.Gripping
        };

        int Attacker()
        {
            // The theme that is playing stays while anyone attacks: a second enemy never restarts the music.
            for (int i = 0; i < themes.Length; i++)
                if (Attacking(i)) return theme >= 0 ? theme : i;
            return -1;
        }

        // Only the themes of the enemies that visit this tank are in memory. They load in the background.
        void PrepareAttack()
        {
            attackStart = AttackSource("Attack start");
            attackEnd = AttackSource("Attack end");
            int visitor = simulation.Mode == GameMode.Forest ? 1 : simulation.Mode == GameMode.Kingdom ? 2 : 0;
            for (int i = 0; i < themes.Length; i++)
                foreach (var clip in new[] { themes[i].start, themes[i].loop, themes[i].end })
                    if (!clip) continue;
                    else if (i == 0 || i == visitor) clip.LoadAudioData();
                    else clip.UnloadAudioData();
        }

        AudioSource AttackSource(string title)
        {
            var child = new GameObject(title);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0;
            source.volume = 0;
            source.outputAudioMixerGroup = attackLoop.outputAudioMixerGroup;
            return source;
        }

        static bool Loaded(AudioClip clip) => clip && clip.loadState == AudioDataLoadState.Loaded;

        void BeginAttack(int enemy)
        {
            var next = themes[enemy];
            if (!Loaded(next.start) || !Loaded(next.loop) || !Loaded(next.end)) return;
            theme = enemy;
            attackStart.Stop();
            attackLoop.Stop();
            attackStart.clip = next.start;
            attackLoop.clip = next.loop;
            // The loop falls on Chomper's entrance. A tank opened in the middle of an attack goes straight to it.
            float left = enemy == 0
                ? simulation.Chomper.Phase == ChomperPhase.Warning ? Mathf.Max(0, warningDuration - simulation.Chomper.timer) : 0
                : (enemy == 1 ? simulation.Eel.Phase == EelPhase.Approaching : simulation.Crab.Phase == CrabPhase.Approaching) ? next.start.length : 0;
            startGain = left >= next.start.length - Crossfade ? 1 : 0;
            loopGain = left > ShortestStart ? 1 : 0;
            attackFade = Mathf.Max(1, left);
            Schedule(left);
        }

        // Plays the last part of the start, then the loop, on the same clock.
        void Schedule(double left)
        {
            double now = AudioSettings.dspTime + Soon;
            var clip = attackStart.clip;
            double lead = Math.Min(left, clip.length);
            if (lead > ShortestStart)
            {
                attackStart.timeSamples = Mathf.Clamp((int)Math.Round((clip.length - lead) * clip.frequency), 0, clip.samples - 1);
                attackStart.PlayScheduled(now + left - lead);
            }
            attackLoop.timeSamples = 0;
            loopAt = now + left;
            attackLoop.PlayScheduled(loopAt);
        }

        void EndAttack()
        {
            // An enemy that leaves before the loop only fades out.
            if (AttackLooping)
            {
                attackEnd.clip = themes[theme].end;
                endGain = 0;
                attackEnd.Play();
            }
            else attackLoop.Stop();
            theme = -1;
        }

        void HoldAttack()
        {
            if (attackHeld) return;
            attackHeld = true;
            heldBeforeLoop = theme >= 0 ? Math.Max(0, loopAt - AudioSettings.dspTime) : 0;
            if (heldBeforeLoop > 0)
            {
                attackStart.Stop();
                attackLoop.Stop();
            }
            attackStart.Pause();
            attackLoop.Pause();
            attackEnd.Pause();
        }

        void ResumeAttack()
        {
            if (!attackHeld) return;
            attackHeld = false;
            attackEnd.UnPause();
            if (heldBeforeLoop > 0) Schedule(heldBeforeLoop);
            else
            {
                attackStart.UnPause();
                attackLoop.UnPause();
            }
            heldBeforeLoop = 0;
        }

        // True while something still changes; between the changes of an attack nothing runs each frame.
        bool UpdateAttack(float seconds)
        {
            int wanted = Attacker();
            if (wanted >= 0 && theme < 0) BeginAttack(wanted);
            else if (wanted < 0 && theme >= 0) EndAttack();
            bool on = theme >= 0;
            attack = Mathf.MoveTowards(attack, on ? 1 : 0, seconds / (on ? attackFade : CalmReturns));
            startGain = Mathf.MoveTowards(startGain, on ? 1 : 0, seconds / Crossfade);
            loopGain = Mathf.MoveTowards(loopGain, on ? 1 : 0, seconds / Crossfade);
            endGain = Mathf.MoveTowards(endGain, on ? 0 : 1, seconds / Crossfade);
            if (on)
            {
                if (endGain == 0) attackEnd.Stop();
                return attack < 1 || loopGain < 1 || startGain < 1 || endGain > 0;
            }
            if (startGain == 0) attackStart.Stop();
            if (loopGain == 0) attackLoop.Stop();
            return attack > 0 || startGain > 0 || loopGain > 0 || endGain < 1 || wanted >= 0;
        }

        void ApplyMusicMix(float duck)
        {
            float level = musicLevel * duck;
            music.volume = level * (1 - Mathf.SmoothStep(0, 1, attack));
            if (theme >= 0) lastGain = themes[theme].gain;
            float gain = level * lastGain;
            attackStart.volume = gain * startGain;
            attackLoop.volume = gain * loopGain;
            attackEnd.volume = gain * endGain;
        }
    }
}
