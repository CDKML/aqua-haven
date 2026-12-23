using UnityEngine;

namespace AquaHaven
{
    // Koro's movement (#85, #212): steps that keep pace with the ground covered, a lean into the run, a happy hop with
    // both claws up for a coin, and while there is nothing to fetch, slow breaths and now and then a tuck into the
    // shell. View only. Reduced motion shows the plain picture.
    public sealed partial class TankView
    {
        const float HopTime = .4f, HopHeight = .32f;
        // Radians of waddle per unit of floor, and the fastest it may go, so an upgraded Koro scurries without a blur.
        const float Stride = 5.5f, FastestStride = 21;
        const float DuckEvery = 6.5f, DuckTime = 1.1f;
        // Where the feet are, as a share of half the picture's height: squashing keeps them on the sand.
        const float KoroFeet = .82f;
        [SerializeField] Sprite koroStepA, koroStepB, koroGrab, koroTuck;
        [SerializeField] Sprite koroLeftUp, koroRightOut, koroBoth;
        Sprite koroPlain;
        float koroLast, koroWalk, koroStep, koroLean, koroIdle;
        bool koroSeen;

        // 0 standing to 1 walking (test hook).
        public float KoroWalking => koroWalk;
        public string KoroPose => koro.sprite.name;

        void DrawKoro(TankState state, float dt)
        {
            if (!koroPlain) koroPlain = koro.sprite;
            var pose = koroPlain;
            snap = Mathf.Max(0, snap - dt);
            if (dt > 0)
            {
                float speed = (state.koroX - koroLast) / dt;
                // The first frame, and a trip through the shell gate, are not steps.
                if (!koroSeen || state.koroInside > 0 || Mathf.Abs(state.koroX - koroLast) > 1) speed = 0;
                koroSeen = true;
                koroLast = state.koroX;
                bool moving = Mathf.Abs(speed) > .05f;
                koroWalk = Mathf.MoveTowards(koroWalk, moving ? 1 : 0, 7 * dt);
                koroStep = (koroStep + Mathf.Min(Mathf.Abs(speed) * Stride, FastestStride) * dt) % (2 * Mathf.PI);
                koroLean = Mathf.MoveTowards(koroLean, Mathf.Clamp(speed * -3, -8, 8), 60 * dt);
                koroIdle = moving || snap > 0 ? 0 : koroIdle + dt;
            }
            var at = World(new Vector2(state.koroX, -3));
            float tilt = 0, tall = 1, lift = 0;
            if (!state.reducedMotion)
            {
                float step = Mathf.Sin(koroStep);
                lift = .09f * koroWalk * Mathf.Abs(step);
                tilt = koroWalk * 5 * step + koroLean;
                if (koroWalk > .5f) pose = step > 0 ? koroStepA : koroStepB;
                if (snap > 0)
                {
                    pose = koroGrab;
                    float t = 1 - snap / HopTime;
                    lift += HopHeight * Mathf.Sin(t * Mathf.PI);
                    // Tall on the way up, flat on the way down.
                    tall += .17f * Mathf.Sin(t * 2 * Mathf.PI);
                }
                float still = 1 - koroWalk, beat = koroIdle % DuckEvery - (DuckEvery - DuckTime);
                // One eye wanders, the other follows, then they settle separately before the tuck.
                if (pose == koroPlain && koroLeftUp && koroRightOut && koroBoth)
                {
                    float idle = koroIdle % DuckEvery;
                    if (idle >= 1.6f && idle < 2.85f)
                    {
                        bool leftFirst = koroIdle % (2 * DuckEvery) < DuckEvery;
                        if (idle >= 1.9f && idle < 2.55f) pose = koroBoth;
                        else pose = (idle < 1.9f) == leftFirst ? koroLeftUp : koroRightOut;
                    }
                }
                tall += .025f * still * Mathf.Sin(clock * 2.4f);
                if (beat > 0)
                {
                    float duck = Mathf.Sin(beat / DuckTime * Mathf.PI);
                    tall -= .08f * still * duck * duck;
                    if (koroWalk < .5f && duck > .45f) pose = koroTuck;
                    tilt += 4 * still * duck * Mathf.Sin(beat / DuckTime * 4 * Mathf.PI);
                }
            }
            if (pose && koro.sprite != pose) koro.sprite = pose;
            lift -= koro.sprite.bounds.extents.y * KoroFeet * (1 - tall);
            koro.transform.position = at + Vector3.up * lift;
            koro.transform.localRotation = Quaternion.Euler(0, 0, tilt);
            // Keeps roughly the same volume.
            koro.transform.localScale = new Vector3(2 - tall, tall, 1);
            DrawPassage(state);
        }
    }
}
