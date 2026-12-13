using UnityEngine;

namespace AquaHaven
{
    public sealed class GoldieView : MonoBehaviour
    {
        [SerializeField] SpriteRenderer body, tail, wing, signal, boost;
        public void Mark(bool boosted) => boost.enabled = boosted;
        [SerializeField] Sprite[] stages;
        [SerializeField] Sprite heart, hungry;
        [SerializeField] Transform portrait;
        [SerializeField] GameObject meshPrefab;
        Transform mesh;
        Vector3 last;
        float facing = 1, turn = 1, joy, pop, growth, size;
        bool placed;
        // Muted, cooler body as hunger rises: restrained, readable at gameplay scale.
        static readonly Color Famished = new Color(.74f, .78f, .86f, 1);
        static readonly Color Faint = new Color(.62f, .66f, .74f, 1);
        const float PeckishAlpha = .5f;
        float stroke, droop;

        public void Eat() => joy = .85f;
        public void Produce() => pop = .38f;
        public void Grow() => growth = 1;

        public void Show(Goldie f, Vector3 pos, float time, float dt, bool simple, bool useMesh,
            Appetite appetite, float need)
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
            stroke += dt * 5 * (1 + f.boost) * (starving ? .45f : 1);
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
            transform.position = pos + new Vector3(-facing * recoil * .16f, wave * .036f - droop * .14f * size);
            portrait.localScale = new Vector3(flip * size * (1 - puff), size * (1 + puff), 1);
            portrait.localRotation = Quaternion.Euler(0, 0, facing * (wave * 3 + recoil * 8 - droop * 15));
            body.sprite = stages[f.stage];
            tail.transform.localRotation = Quaternion.Euler(0, 0, wave * 11);
            tail.transform.localScale = new Vector3((.94f + wave * .085f) * (f.stage == 2 ? 1.17f : 1), 1, 1);
            wing.transform.localRotation = Quaternion.Euler(0, 0, simple ? 0 : Mathf.Sin(phase - .85f) * 16);
            boost.transform.localPosition = new Vector3(-.6f * facing * size, .85f * size, -1);
            // Heart after a meal; otherwise a faint bubble when peckish, a full bobbing bubble when hungry
            // and a quicker bob when starving.
            bool asking = appetite <= Appetite.Peckish;
            signal.enabled = joy > 0 || asking;
            signal.sprite = joy > 0 ? heart : hungry;
            bool urgent = joy <= 0 && appetite <= Appetite.Hungry;
            signal.color = new Color(1, 1, 1, joy > 0 || urgent ? 1 : PeckishAlpha);
            signal.transform.localScale = Vector3.one * (joy > 0 || urgent ? 1 : .8f);
            float bob = urgent && !simple ? .07f * Mathf.Sin(time * (starving ? 8 : 4) + f.id) : 0;
            signal.transform.localPosition = Vector3.up * (size * .93f + .3f + bob + (joy > 0 && !simple ? (.85f-joy)*.38f : 0));
            Color tint = Color.Lerp(Color.Lerp(Color.white, Famished, need), Faint, droop);
            body.color = tail.color = wing.color = tint;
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
