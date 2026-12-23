using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Chomper's loot badge (#95): a coin and a count pinned above him while he carries stolen coins,
    // so the player knows there is something to win back. It pops a little each time the count goes up.
    public sealed partial class CoveHud
    {
        [Header("Chomper loot (#95)")]
        [SerializeField] RectTransform lootBadge;
        Text lootCount;
        // The second one, for a pair, is a copy made when it is first needed (#279).
        RectTransform mateBadge;
        Text mateCount;
        readonly int[] lootShown = { -1, -1 };
        readonly float[] lootPopAt = { -10, -10 };

        public bool LootBadgeShowing => lootBadge && lootBadge.gameObject.activeSelf;
        public string LootBadgeText => lootCount ? lootCount.text : "";
        // The notice line while it shows, else null (test hook).
        public string Notice => Time.unscaledTime < noticeUntil ? notice : null;

        void BindLoot()
        {
            if (!lootBadge) return;
            lootCount = lootBadge.Find("Count").GetComponent<Text>();
            lootBadge.gameObject.SetActive(false);
            canvasCamera ??= GetComponentInParent<Canvas>().worldCamera;
        }

        void DrawLoot()
        {
            if (!lootBadge) return;
            var sim = game.Simulation;
            DrawLoot(0, sim.Chomper, lootBadge, lootCount);
            if (!mateBadge)
            {
                if (sim.Mate.Phase != ChomperPhase.Active) return;
                mateBadge = Instantiate(lootBadge, lootBadge.parent);
                mateCount = mateBadge.Find("Count").GetComponent<Text>();
            }
            DrawLoot(1, sim.Mate, mateBadge, mateCount);
        }

        void DrawLoot(int i, Encounter c, RectTransform badge, Text count)
        {
            int coins = c.Phase == ChomperPhase.Active ? c.loot / Mathf.Max(1, rules.Value) : 0;
            bool show = coins > 0;
            if (badge.gameObject.activeSelf != show) badge.gameObject.SetActive(show);
            if (!show)
            {
                lootShown[i] = 0;
                return;
            }
            if (coins != lootShown[i])
            {
                if (coins > lootShown[i]) lootPopAt[i] = Time.unscaledTime;
                lootShown[i] = coins;
                count.text = coins.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            var area = (RectTransform)badge.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, view.AboveChomper(c.pos), canvasCamera, out var at))
                badge.localPosition = at;
            float t = (Time.unscaledTime - lootPopAt[i]) * 4;
            badge.localScale = Vector3.one * (state.reducedMotion || t >= 1 ? 1 : 1 + .3f * Mathf.Sin(t * Mathf.PI));
        }
    }
}
