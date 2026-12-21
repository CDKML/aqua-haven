using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // The upgrade shop (#114): a panel over the frozen tank with the balance, a tab per group that has something open
    // (Food, Koro, Lumi, Bloo, Reef) and a row per upgrade. Each row says what the next level changes, now → next, and its price
    // pill buys it; a dim pill can't be afforded yet, and "Max" means the top level. Text changes only on open, on a
    // tab press and on a purchase.
    public sealed partial class CoveHud
    {
        [Header("Upgrade shop (#114)")]
        [SerializeField] GameObject upgradeShop;
        [SerializeField] Text upgradeWallet;
        [SerializeField] Button upgradeClose;
        [Tooltip("Food, Koro, Lumi, Bloo and Reef tabs")]
        [SerializeField] Button[] upgradeTabs;
        [Tooltip("Row slots, top to bottom")]
        [SerializeField] GameObject[] upgradeRows;
        [SerializeField] Image[] upgradeIcons;
        [SerializeField] Text[] upgradeNames, upgradeDetails, upgradePrices;
        [SerializeField] Button[] upgradeBuys;
        [Tooltip("Row icons, in Upgrade order")]
        [SerializeField] Sprite[] upgradeSprites;

        static readonly Upgrade[][] TabUpgrades =
        {
            new[] { Upgrade.Food },
            new[] { Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense },
            new[] { Upgrade.LumiRadius, Upgrade.LumiBoost },
            new[] { Upgrade.BlooRange, Upgrade.BlooRecharge, Upgrade.BlooPower },
            new[] { Upgrade.Reef },
        };
        static readonly Color TabChosen = new Color(.96f, .78f, .3f), TabOther = new Color(1, .94f, .82f);
        // Dark ink on the mint pill; faded while the player is short of coins.
        static readonly Color PriceReady = new Color(.07f, .22f, .29f), PriceShort = new Color(.07f, .22f, .29f, .45f);
        // Matches the builder's tab spacing.
        const float TabStep = 236;
        int upgradeTab;

        public bool UpgradesShowing => upgradeShop && upgradeShop.activeSelf;
        public int UpgradeTab => upgradeTab;
        public bool UpgradeTabShowing(int tab) => upgradeTabs[tab].gameObject.activeSelf;
        public int UpgradeRowsShown
        {
            get
            {
                int count = 0;
                foreach (var row in upgradeRows) if (row.activeSelf) count++;
                return count;
            }
        }
        public string UpgradeRowText(int row) => $"{upgradeNames[row].text} | {upgradeDetails[row].text} | {upgradePrices[row].text}";
        public bool UpgradeRowAffordable(int row) => upgradeBuys[row].interactable;
        public void PressUpgrades() => game.ShowUpgrades(true);
        public void PressUpgradeClose() => game.ShowUpgrades(false);
        public void PressUpgradeTab(int tab) => ChooseTab(tab);
        public void PressUpgradeBuy(int row) => game.BuyUpgrade(TabUpgrades[upgradeTab][row]);

        void BindUpgrades()
        {
            if (!upgradeShop) return;
            upgradeClose.onClick.AddListener(() => game.ShowUpgrades(false));
            for (int i = 0; i < upgradeTabs.Length; i++)
            {
                int tab = i;
                upgradeTabs[i].onClick.AddListener(() => { game.Sound.Click(); ChooseTab(tab); });
            }
            for (int i = 0; i < upgradeBuys.Length; i++)
            {
                int row = i;
                upgradeBuys[i].onClick.AddListener(() => PressUpgradeBuy(row));
            }
            upgradeShop.SetActive(false);
        }

        public void ShowUpgrades(bool active)
        {
            if (!upgradeShop) return;
            upgradeShop.SetActive(active);
            if (!active) return;
            // Reopen on the last tab while it still has something; otherwise the first that does.
            if (!TabOpen(upgradeTab))
                for (int i = 0; i < TabUpgrades.Length; i++)
                    if (TabOpen(i)) { upgradeTab = i; break; }
            DrawShop();
        }

        public void UpgradeBought(Upgrade upgrade) => DrawShop();

        void ChooseTab(int tab)
        {
            if (!TabOpen(tab)) return;
            upgradeTab = tab;
            DrawShop();
        }

        bool TabOpen(int tab)
        {
            foreach (var upgrade in TabUpgrades[tab]) if (game.Simulation.UpgradeOpen(upgrade)) return true;
            return false;
        }

        void DrawShop()
        {
            var sim = game.Simulation;
            upgradeWallet.text = state.balance.ToString("N0", CultureInfo.InvariantCulture);
            int shown = 0;
            for (int i = 0; i < upgradeTabs.Length; i++) if (TabOpen(i)) shown++;
            int slot = 0;
            for (int i = 0; i < upgradeTabs.Length; i++)
            {
                bool open = TabOpen(i);
                upgradeTabs[i].gameObject.SetActive(open);
                if (!open) continue;
                var rect = (RectTransform)upgradeTabs[i].transform;
                rect.anchoredPosition = new Vector2((slot++ - (shown - 1) * .5f) * TabStep, rect.anchoredPosition.y);
                upgradeTabs[i].targetGraphic.color = i == upgradeTab ? TabChosen : TabOther;
            }
            var list = TabUpgrades[upgradeTab];
            for (int row = 0; row < upgradeRows.Length; row++)
            {
                bool used = row < list.Length && sim.UpgradeOpen(list[row]);
                upgradeRows[row].SetActive(used);
                if (!used) continue;
                var upgrade = list[row];
                int level = sim.Level(upgrade), price = sim.UpgradePrice(upgrade);
                upgradeIcons[row].sprite = upgradeSprites[(int)upgrade];
                bool kelp = InForest && upgrade == Upgrade.Reef, palace = InKingdom && upgrade == Upgrade.Reef;
                upgradeNames[row].text = kelp ? "Regrow the forest" : palace ? "Restore the palace" : UpgradeName(upgrade);
                upgradeDetails[row].text = kelp ? ForestStage(level, rules.KelpReach)
                    : palace ? KingdomStage(level, rules.PalacePath)
                    : InKingdom && upgrade == Upgrade.KoroSpeed ? SpeedDetail(level, price <= 0, sim.PalacePath) : InForest && upgrade == Upgrade.LumiRadius
                    ? GlowDetail(level, price <= 0, sim.KelpReach) : UpgradeDetail(rules, upgrade, level);
                upgradePrices[row].text = price > 0 ? price.ToString(CultureInfo.InvariantCulture) : upgrade == Upgrade.Reef ? "Done" : "Max";
                // The coin beside the price goes away at the top level.
                upgradePrices[row].transform.parent.GetChild(0).gameObject.SetActive(price > 0);
                bool affordable = sim.CanAffordUpgrade(upgrade);
                upgradeBuys[row].interactable = affordable;
                upgradePrices[row].color = affordable || price <= 0 ? PriceReady : PriceShort;
            }
        }

        public static string UpgradeName(Upgrade upgrade) => upgrade switch
        {
            Upgrade.Food => "Food limit",
            Upgrade.KoroSpeed => "Swim speed",
            Upgrade.KoroPickup => "Pickup time",
            Upgrade.KoroSense => "Landing sense",
            Upgrade.LumiRadius => "Glow size",
            Upgrade.Reef => "Restore the reef",
            Upgrade.BlooRange => "Guard range",
            Upgrade.BlooRecharge => "Recharge",
            Upgrade.BlooPower => "Shove power",
            _ => "Coin boost",
        };

        // What buying the next level changes, now → next; at the top level, just the value.
        public static string UpgradeDetail(CoveBalance rules, Upgrade upgrade, int level)
        {
            bool top = rules.UpgradePrice(upgrade, level) <= 0;
            float now = rules.UpgradeValue(upgrade, level), next = rules.UpgradeValue(upgrade, level + 1);
            switch (upgrade)
            {
                case Upgrade.Food:
                    return top ? $"{Number(now)} {Pellets(now)} in the water at once"
                        : $"{Number(now)} → {Number(next)} pellets in the water at once";
                case Upgrade.KoroSpeed:
                    return top ? $"{Number(now)} units/s" : $"{Number(now)} → {Number(next)} units/s";
                case Upgrade.KoroPickup:
                    return top ? $"{Number(now)} s per coin" : $"{Number(now)} → {Number(next)} s per coin";
                case Upgrade.KoroSense:
                    return top ? "Waits where each coin will land" : "Moves before the coin lands";
                case Upgrade.Reef:
                    return ReefStage(level);
                case Upgrade.BlooRange:
                    return top ? $"Guard radius {Number(now)}" : $"Guard radius {Number(now)} → {Number(next)}";
                case Upgrade.BlooRecharge:
                    return top ? $"{Number(now)} s between shoves" : $"{Number(now)} → {Number(next)} s between shoves";
                case Upgrade.BlooPower:
                    return top ? $"Each shove counts as {Number(now)} taps" : $"Each shove counts as {Number(now)} → {Number(next)} taps";
                case Upgrade.LumiRadius:
                    return top ? $"Ring radius {Number(now)}" : $"Ring radius {Number(now)} → {Number(next)}";
                default:
                    return top ? $"+{Percent(now)} coins in the ring" : $"+{Percent(now)} → +{Percent(next)} coins in the ring";
            }
        }

        // The next stage to regrow, in the order the tank shows them (TankView.Plants).
        static string ReefStage(int restored) => restored switch
        {
            0 => "Stage 1 of 3: grow sea grass on the sand",
            1 => "Stage 2 of 3: grow a coral fan by the arch",
            2 => "Stage 3 of 3: grow the kelp and sponges",
            _ => "The reef is fully restored",
        };

        // Emerald Forest (#166): every stage also carries Lumi's glow further.
        public static string ForestStage(int restored, float reach) => restored switch
        {
            0 => $"Stage 1 of 3: jade fronds. Lumi's glow +{Number(reach)}",
            1 => $"Stage 2 of 3: amber rosette. Lumi's glow +{Number(reach)}",
            2 => $"Stage 3 of 3: sun kelp. Lumi's glow +{Number(reach)}",
            _ => "The forest is fully regrown",
        };

        // Forgotten Kingdom (#194): every piece also speeds Koro up.
        public static string KingdomStage(int restored, float path) => restored switch
        {
            0 => $"Stage 1 of 3: royal mosaic. Koro +{Percent(path)} speed",
            1 => $"Stage 2 of 3: rose coral. Koro +{Percent(path)} speed",
            2 => $"Stage 3 of 3: shell gate. Koro +{Percent(path)}, a shortcut",
            _ => "The palace is fully restored",
        };

        // Koro's speed as it is in this tank, with what the restored palace adds.
        string SpeedDetail(int level, bool top, float path)
        {
            float now = rules.UpgradeValue(Upgrade.KoroSpeed, level) * path, next = rules.UpgradeValue(Upgrade.KoroSpeed, level + 1) * path;
            return top ? $"{Number(now)} units/s" : $"{Number(now)} → {Number(next)} units/s";
        }

        // The ring as it is in this tank, with what the regrown forest adds.
        string GlowDetail(int level, bool top, float kelp)
        {
            float now = rules.UpgradeValue(Upgrade.LumiRadius, level) + kelp, next = rules.UpgradeValue(Upgrade.LumiRadius, level + 1) + kelp;
            return top ? $"Ring radius {Number(now)}" : $"Ring radius {Number(now)} → {Number(next)}";
        }

        static string Pellets(float count) => count == 1 ? "pellet" : "pellets";
        static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
        static string Percent(float value) => Mathf.RoundToInt(value * 100).ToString(CultureInfo.InvariantCulture) + "%";
    }
}
