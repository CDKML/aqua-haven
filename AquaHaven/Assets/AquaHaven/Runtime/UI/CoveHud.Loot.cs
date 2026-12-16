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
        int lootShown = -1;
        float lootPopAt = -10;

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
            var c = game.Simulation.Chomper;
            int coins = c.Phase == ChomperPhase.Active ? c.loot / Mathf.Max(1, rules.Value) : 0;
            bool show = coins > 0;
            if (lootBadge.gameObject.activeSelf != show) lootBadge.gameObject.SetActive(show);
            if (!show)
            {
                lootShown = 0;
                return;
            }
            if (coins != lootShown)
            {
                if (coins > lootShown) lootPopAt = Time.unscaledTime;
                lootShown = coins;
                lootCount.text = coins.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            var area = (RectTransform)lootBadge.parent;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(area, view.AboveChomper(c.pos), canvasCamera, out var at))
                lootBadge.localPosition = at;
            float t = (Time.unscaledTime - lootPopAt) * 4;
            lootBadge.localScale = Vector3.one * (state.reducedMotion || t >= 1 ? 1 : 1 + .3f * Mathf.Sin(t * Mathf.PI));
        }
    }
}
