using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Food limit upgrade (#54): a chip above the Feed button showing the limit now and next, and its price. It appears
    // once a Goldie has grown up and leaves when the limit is at its top. It dims while the player cannot afford it.
    public sealed partial class CoveHud
    {
        [Header("Food limit (#54)")]
        [SerializeField] Button foodUpgrade;
        [SerializeField] Text foodUpgradeLabel, foodUpgradePrice;
        int foodShownLevel = -1;

        public bool FoodUpgradeShowing => foodUpgrade && foodUpgrade.gameObject.activeSelf;
        public string FoodUpgradeText => foodUpgradeLabel ? $"{foodUpgradeLabel.text} | {foodUpgradePrice.text}" : "";
        public void PressFoodUpgrade() => game.BuyFoodUpgrade();

        void BindFood()
        {
            if (foodUpgrade) foodUpgrade.onClick.AddListener(game.BuyFoodUpgrade);
        }

        void DrawFoodUpgrade()
        {
            if (!foodUpgrade) return;
            var sim = game.Simulation;
            int price = sim.FoodUpgradePrice;
            bool show = price > 0 && sim.FoodUpgradeOpen;
            if (foodUpgrade.gameObject.activeSelf != show) foodUpgrade.gameObject.SetActive(show);
            if (!show) return;
            if (foodShownLevel != state.foodLevel)
            {
                foodShownLevel = state.foodLevel;
                foodUpgradeLabel.text = $"Food {sim.FoodLimit} → {rules.FoodLimit(state.foodLevel + 1)}";
                foodUpgradePrice.text = price.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }
            bool affordable = state.balance >= price;
            if (foodUpgrade.interactable != affordable) foodUpgrade.interactable = affordable;
        }
    }
}
