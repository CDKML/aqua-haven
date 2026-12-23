using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Food at a glance (#114): one pip per pellet the limit allows, along the bottom of the Feed button. A bright pip
    // is a pellet you can still drop; a faded one is in the water. In the bottom-right corner, mirroring Feed (#152), the Upgrades button opens the shop
    // once anything is on sale, with a gold badge while the player can afford something.
    public sealed partial class CoveHud
    {
        [Header("Food pips (#114)")]
        [Tooltip("Pips on the Feed button, left to right; as many as the highest food limit")]
        [SerializeField] Image[] foodPips;
        [Header("Upgrades button (#114)")]
        [SerializeField] Button upgrades;
        [Tooltip("Gold dot on the Upgrades button while an upgrade is affordable")]
        [SerializeField] GameObject upgradeBadge;
        int pipLimit = -1, pipFree = -1;
        // Matches the builder's pip spacing.
        const float PipStep = 31;
        static readonly Color PipReady = Color.white, PipUsed = new Color(1, 1, 1, .3f);

        public int FoodPipsShown => pipLimit;
        public int FoodPipsReady => pipFree;
        public bool UpgradesButtonShowing => upgrades && upgrades.gameObject.activeSelf;
        public bool UpgradeBadgeShowing => upgradeBadge && upgradeBadge.activeSelf;

        void BindFood()
        {
            if (upgrades) upgrades.onClick.AddListener(() => game.ShowUpgrades(true));
        }

        void DrawFood()
        {
            DrawFoodPips();
            if (!upgrades) return;
            var sim = game.Simulation;
            bool onSale = false, affordable = false;
            for (int i = 0; i < AquariumSimulation.UpgradeCount; i++)
            {
                var upgrade = (Upgrade)i;
                onSale |= sim.UpgradeOnSale(upgrade);
                affordable |= sim.CanAffordUpgrade(upgrade);
            }
            onSale &= !sim.Guiding;
            if (upgrades.gameObject.activeSelf != onSale) upgrades.gameObject.SetActive(onSale);
            if (upgradeBadge && upgradeBadge.activeSelf != affordable) upgradeBadge.SetActive(affordable);
        }

        void DrawFoodPips()
        {
            if (foodPips == null || foodPips.Length == 0) return;
            var sim = game.Simulation;
            int limit = Mathf.Min(sim.FoodLimit, foodPips.Length);
            int free = Mathf.Max(0, limit - sim.FoodInWater);
            if (limit == pipLimit && free == pipFree) return;
            if (limit != pipLimit)
                for (int i = 0; i < foodPips.Length; i++)
                {
                    bool shown = i < limit;
                    if (foodPips[i].gameObject.activeSelf != shown) foodPips[i].gameObject.SetActive(shown);
                    var rect = foodPips[i].rectTransform;
                    rect.anchoredPosition = new Vector2((i - (limit - 1) * .5f) * PipStep, rect.anchoredPosition.y);
                }
            pipLimit = limit;
            pipFree = free;
            for (int i = 0; i < limit; i++) foodPips[i].color = i < free ? PipReady : PipUsed;
        }
    }
}
