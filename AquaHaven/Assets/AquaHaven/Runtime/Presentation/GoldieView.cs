using UnityEngine;

namespace AquaHaven
{
    public sealed class GoldieView : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body, tail, wing, signal, boost;
        void Awake()
        {
            boost.sprite = CoinSign.Get(.42f);
            boost.color = Color.white;
        }

        public void Mark(bool boosted) => boost.enabled = boosted;
        [SerializeField] Sprite[] stages;
        [SerializeField] Sprite heart, hungry;
        [SerializeField] Transform portrait;
        [SerializeField] GameObject meshPrefab;
        Transform mesh;
        Vector3 last;
        float facing = 1, turn = 1, joy, pop, growth, size;
        bool placed;
        const float PeckishAlpha = .5f;
        float stroke, droop;
        // Starving pose and bubble colour, from CoveBalance (#69).
        float droopDegrees = 35, sag = .3f;
        Color starvingBubble = new Color(1, .42f, .36f, 1);

        public void Starving(float degrees, float sagFraction, Color bubble)
        {
            droopDegrees = degrees;
            sag = sagFraction;
            starvingBubble = bubble;
        }

        // Reused for a new fish after a death (#7): start from its own size and pose, with no leftover cue.
        public void Revive()
        {
            placed = false;
            joy = growth = pop = droop = 0;
        }

        // Starvation death (#93), after Codex's GoldieLoss study: the fish is already gone from the simulation;
        // this view plays its last pose out. It stops, turns belly-up by 0.69 s, drains to grey by 0.77 s,
        // drifts up about a body length and fades from 0.82 to 1.5 s. Reduced motion: a 0.34 s fade in place.
        public const float DeathTime = 1.5f, CalmDeathTime = .34f;
        const float FlipEnd = .69f, GreyEnd = .77f, FadeStart = .82f;
        static readonly Color DeathGrey = new Color(.66f, .68f, .7f, 1);
        float dyingFor = -1, deathSpan, deathRise, deathHeight, deathTilt;
        Vector3 deathFrom;
        Color deathTint;
        bool deathCalm;
        // Lost to an enemy (#98): knocked back about a third of its length, then gone much sooner, while TankView lets
        // bubbles rise from it.
        public const float CrushTime = .63f;
        const float RecoilEnd = .105f, CrushFade = .14f, Recoil = .3f;
        Vector3 deathPush;
        bool crushed;
        public bool Crushed => Dying && crushed;

        public bool Dying => dyingFor >= 0;
        // 0 at the loss, 1 when the fish is gone (test hook).
        public float DeathProgress => Dying ? Mathf.Clamp01(dyingFor / deathSpan) : 0;
        public float Alpha => body.color.a;
        public bool BellyUp => portrait.localScale.y < 0;

        // away: the direction from the enemy, one body length long.
        public void Crush(Vector3 away, bool simple)
        {
            Die(0, simple);
            crushed = true;
            deathPush = simple ? Vector3.zero : away * Recoil;
            if (!simple) deathSpan = CrushTime;
        }

        public void Die(float rise, bool simple)
        {
            crushed = false;
            dyingFor = 0;
            deathCalm = simple;
            deathSpan = simple ? CalmDeathTime : DeathTime;
            deathRise = simple ? 0 : rise;
            deathFrom = transform.position;
            deathHeight = portrait.localScale.y;
            deathTilt = portrait.localEulerAngles.z;
            deathTint = body.color;
            signal.enabled = boost.enabled = false;
            if (mesh) mesh.gameObject.SetActive(false);
            body.enabled = tail.enabled = wing.enabled = true;
        }

        // Advances the death; true once it has finished and the view can go back to the pool.
        public bool Fade(float dt)
        {
            dyingFor += dt;
            float t = dyingFor;
            if (crushed && !deathCalm)
            {
                float hit = Mathf.Clamp01(t / RecoilEnd), left = 1 - Mathf.Clamp01((t - CrushFade) / (deathSpan - CrushFade));
                transform.position = deathFrom + deathPush * (1 - (1 - hit) * (1 - hit));
                var pale = Color.Lerp(deathTint, DeathGrey, Mathf.Clamp01(t / CrushFade));
                pale.a = left;
                body.color = tail.color = wing.color = pale;
                if (t < deathSpan) return false;
                dyingFor = -1;
                return true;
            }
            float flip = deathCalm ? 0 : Mathf.SmoothStep(0, 1, t / FlipEnd);
            var scale = portrait.localScale;
            portrait.localScale = new Vector3(scale.x, deathHeight * Mathf.Cos(flip * Mathf.PI), 1);
            portrait.localRotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(deathTilt, 0, flip));
            float k = Mathf.Clamp01(t / deathSpan);
            transform.position = deathFrom + Vector3.up * (deathRise * (1 - (1 - k) * (1 - k)));
            var color = Color.Lerp(deathTint, DeathGrey, deathCalm ? 1 : Mathf.Clamp01(t / GreyEnd));
            color.a = deathCalm ? 1 - k : t < FadeStart ? 1 : 1 - Mathf.Clamp01((t - FadeStart) / (deathSpan - FadeStart));
            body.color = tail.color = wing.color = color;
            if (t < deathSpan) return false;
            dyingFor = -1;
            return true;
        }

        // Fright after Chomper's lunge (#85): 1 while scared, easing to 0 over its last CalmTime seconds (test hook).
        public float Fright { get; private set; }
        const float CalmTime = .8f;
        static readonly Color Pale = new Color(.62f, .76f, 1);

        public void Eat() => joy = .85f;
        public void Produce() => pop = .38f;
        public void Grow() => growth = 1;

        public void Show(Goldie f, Vector3 pos, float time, float dt, bool simple, bool useMesh,
            Appetite appetite, Color tint)
        {
            float wanted = f.stage == 0 ? .6f : f.stage == 1 ? 1 : 1.4f;
            if (!placed || simple) size = wanted;
            size = Mathf.MoveTowards(size, wanted, dt * .9f);
            if (placed && Mathf.Abs(pos.x - last.x) > .0001f) facing = Mathf.Sign(pos.x - last.x);
            placed = true;
            last = pos;
            turn = simple ? facing : Mathf.MoveTowards(turn, facing, 8 * dt);
            // Fins beat faster inside Lumi's ring (strength made visible) and slow right down when starving.
            bool starving = appetite == Appetite.Starving;
            // A bitten fish panics while it is scared and makes no coins: fins race, it trembles and blanches.
            Fright = Mathf.Clamp01(f.scared / CalmTime);
            stroke += dt * 5 * (1 + f.boost) * (starving ? .45f : 1) * (1 + 1.6f * Fright);
            float phase = stroke + f.id * 2;
            // Starving pose: nose tips down and the fish sags a little in the water.
            droop = simple ? (starving ? 1 : 0) : Mathf.MoveTowards(droop, starving ? 1 : 0, 1.5f * dt);
            float wave = simple ? 0 : Mathf.Sin(phase);
            joy = Mathf.Max(0, joy - dt);
            growth = Mathf.Max(0, growth - dt);
            pop = Mathf.Max(0, pop - dt);
            float recoil = simple ? 0 : Mathf.Sin(pop / .38f * Mathf.PI);
            float puff = simple ? 0 : .12f * recoil + .09f * Mathf.Sin(growth * Mathf.PI) +
                .065f * Mathf.Sin(f.chew * 15);
            float flip = Mathf.Sign(turn) * Mathf.Lerp(.36f, 1, Mathf.Abs(turn));
            float shiver = simple ? 0 : .045f * Fright * size * Mathf.Sin(time * 55 + f.id * 1.7f);
            transform.position = pos + new Vector3(-facing * recoil * .16f + shiver, wave * .036f - droop * sag * size);
            portrait.localScale = new Vector3(flip * size * (1 - puff), size * (1 + puff), 1);
            // Tilt follows the drawn side (turn), not the swim direction, so a fish mid-turn never droops nose-up.
            portrait.localRotation = Quaternion.Euler(0, 0, Mathf.Sign(turn) * (wave * 3 + recoil * 8 - droop * droopDegrees));
            body.sprite = stages[f.stage];
            tail.transform.localRotation = Quaternion.Euler(0, 0, wave * 11);
            tail.transform.localScale = new Vector3((.94f + wave * .085f) * (f.stage == 2 ? 1.17f : 1), 1, 1);
            wing.transform.localRotation = Quaternion.Euler(0, 0, simple ? 0 : Mathf.Sin(phase - .85f) * 16);
            boost.transform.localPosition = new Vector3(-.6f * facing * size, .85f * size, -1);
            // Heart after a meal; otherwise a faint bubble when peckish, a full bobbing bubble when hungry
            // and a quicker bob when starving.
            bool asking = appetite <= Appetite.Peckish;
            // In Adventure the death countdown above the fish replaces its hunger bubble (#7); the rescue heart still shows.
            signal.enabled = joy > 0 || (asking && !f.warned);
            signal.sprite = joy > 0 ? heart : hungry;
            bool urgent = joy <= 0 && appetite <= Appetite.Hungry;
            signal.color = joy <= 0 && starving ? starvingBubble
                : new Color(1, 1, 1, joy > 0 || urgent ? 1 : PeckishAlpha);
            signal.transform.localScale = Vector3.one * (joy > 0 || urgent ? 1 : .8f);
            float bob = urgent && !simple ? .07f * Mathf.Sin(time * (starving ? 8 : 4) + f.id) : 0;
            signal.transform.localPosition = Vector3.up * (size * .93f + .3f + bob + (joy > 0 && !simple ? (.85f-joy)*.38f : 0));
            body.color = tail.color = wing.color = Color.Lerp(tint, tint * Pale, .85f * Fright);
            body.enabled = tail.enabled = wing.enabled = !useMesh;
            if (useMesh && !mesh) mesh = Instantiate(meshPrefab, portrait).transform;
            if (mesh)
            {
                if (mesh.gameObject.activeSelf != useMesh) mesh.gameObject.SetActive(useMesh);
                mesh.localRotation = Quaternion.Euler(0, wave * 11, 0);
            }
        }
    }
}
