using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // The upgrade shop (#114): a panel over the frozen tank with the balance, a tab per group that has something open
    // (Food, Koro, Lumi, Bloo, Reef, Momo) and a row per upgrade. Groups still to come show dimmed with a padlock (#333). Each row says what the next level changes, now → next, and its price
    // pill buys it; a dim pill can't be afforded yet, a padlock waits for another upgrade (CoveHud.Locks), and "Max" means the top level. Text changes only on open, on a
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
            new[] { Upgrade.Food, Upgrade.Meals },
            new[] { Upgrade.KoroSpeed, Upgrade.KoroPickup, Upgrade.KoroSense },
            new[] { Upgrade.LumiRadius, Upgrade.LumiBoost },
            new[] { Upgrade.BlooRange, Upgrade.BlooRecharge, Upgrade.BlooPower },
            new[] { Upgrade.Reef },
            new[] { Upgrade.MomoSense, Upgrade.MomoSpeed, Upgrade.MomoRest },
        };
        static readonly Color TabChosen = new Color(.96f, .78f, .3f), TabOther = new Color(1, .94f, .82f);
        // Dark ink on the mint pill; faded while the player is short of coins.
        static readonly Color PriceReady = new Color(.07f, .22f, .29f), PriceShort = new Color(.07f, .22f, .29f, .45f);
        // Matches the builder's tab spacing.
        const float TabStep = 236;
        const int ReefTab = 4;
        int upgradeTab;
        // A dot on every tab that has something to buy right now (#320).
        GameObject[] tabDots;
        // What is still to come (#333): a padlock on the tab, and rows that say what opens them.
        GameObject[] tabLocks;
        static readonly Color TabAhead = new Color(.45f, .55f, .6f);
        // The level each row is on (#322), at the right of its name.
        Text[] upgradeLevels;
        static readonly Color TabDot = new Color(.93f, .33f, .27f);
        public bool UpgradeTabDot(int tab) => tabDots != null && tabDots[tab].activeSelf;

        public bool UpgradesShowing => upgradeShop && upgradeShop.activeSelf;
        public int UpgradeTab => upgradeTab;
        public bool UpgradeTabShowing(int tab) => upgradeTabs[tab].gameObject.activeSelf;
        public bool UpgradeTabLocked(int tab) => tabLocks != null && tabLocks[tab].activeSelf;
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
        public bool UpgradeRowAffordable(int row) => lockedRows != null && lockedRows[row].ready;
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
            // Momo's lesson sends the player to her tab (#295).
            if (state.momoLesson == AquariumSimulation.MomoGrows && TabOpen(MomoTab)) upgradeTab = MomoTab;
            // Reopen on the last tab while it still has something; otherwise the first that does.
            if (!TabOpen(upgradeTab))
                for (int i = 0; i < TabUpgrades.Length; i++)
                    if (TabOpen(i)) { upgradeTab = i; break; }
            DrawShop();
        }

        public void UpgradeBought(Upgrade upgrade) => DrawShop();

        void ChooseTab(int tab)
        {
            if (!TabOpen(tab) && !TabComing(tab)) return;
            upgradeTab = tab;
            DrawShop();
        }

        bool TabOpen(int tab)
        {
            foreach (var upgrade in TabUpgrades[tab]) if (game.Simulation.UpgradeOpen(upgrade)) return true;
            return false;
        }

        // Not open yet, but this aquarium will have it.
        bool TabComing(int tab) => game.Simulation.Ecosystem && !TabOpen(tab) && tab > 0 && (tab != ReefTab || game.Simulation.Mode.IsAdventure());

        // What opens a tab still to come: a goal, or buying the helper it belongs to.
        string Opener(int tab)
        {
            var sim = game.Simulation;
            var (unlock, ready, name) = tab switch
            {
                1 => (MissionUnlock.Koro, sim.KoroUnlocked, "Koro"),
                2 => (MissionUnlock.Lumi, sim.LumiUnlocked, "Lumi"),
                3 => (MissionUnlock.Bloo, sim.BlooUnlocked, "Bloo"),
                ReefTab => (MissionUnlock.Chomper, false, ""),
                _ => (MissionUnlock.Momo, sim.MomoUnlocked, "Momo"),
            };
            if (ready) return Say("First: buy {0}", name);
            for (int i = 0; sim.Missions != null && i < sim.Missions.Count; i++)
                if ((sim.Missions[i].grants & unlock) != 0) return Say("First: {0}", Say(sim.Missions[i].goal));
            return Say("Comes later, as your aquarium grows");
        }

        void DrawTabLocks()
        {
            if (tabLocks == null)
            {
                tabLocks = new GameObject[upgradeTabs.Length];
                for (int i = 0; i < tabLocks.Length; i++)
                {
                    var badge = Picture("Lock", upgradeTabs[i].transform, padlock ? padlock : padlock = Padlock(128), 0, 0, 46, 46);
                    badge.rectTransform.anchorMin = badge.rectTransform.anchorMax = Vector2.one;
                    badge.rectTransform.anchoredPosition = new Vector2(-14, -12);
                    tabLocks[i] = badge.gameObject;
                }
            }
            for (int i = 0; i < tabLocks.Length; i++) tabLocks[i].SetActive(TabComing(i));
        }

        void DrawLevel(int row, Upgrade upgrade, int level)
        {
            if (upgradeLevels == null)
            {
                upgradeLevels = new Text[upgradeRows.Length];
                for (int i = 0; i < upgradeLevels.Length; i++)
                {
                    var text = upgradeLevels[i] = Instantiate(upgradeNames[i], upgradeNames[i].transform.parent);
                    text.name = "Level";
                    // Clear of the longest names.
                    text.rectTransform.anchoredPosition += new Vector2(56, 0);
                    text.alignment = TextAnchor.MiddleRight;
                    text.fontSize = text.resizeTextMaxSize = Mathf.RoundToInt(upgradeNames[i].fontSize * .75f);
                    text.color = new Color(text.color.r, text.color.g, text.color.b, .75f);
                }
            }
            // Restoring already says its stage.
            upgradeLevels[row].text = upgrade == Upgrade.Reef ? "" : Say("Level {0} / {1}", level, rules.UpgradeLevels(upgrade) - 1);
        }

        bool TabAffordable(int tab)
        {
            foreach (var upgrade in TabUpgrades[tab]) if (game.Simulation.CanAffordUpgrade(upgrade)) return true;
            return false;
        }

        void DrawTabDots()
        {
            if (!upgradeBadge) return;
            if (tabDots == null)
            {
                tabDots = new GameObject[upgradeTabs.Length];
                for (int i = 0; i < tabDots.Length; i++)
                {
                    var dot = tabDots[i] = Instantiate(upgradeBadge, upgradeTabs[i].transform);
                    dot.name = "Affordable";
                    var box = (RectTransform)dot.transform;
                    box.anchorMin = box.anchorMax = Vector2.one;
                    box.pivot = new Vector2(.5f, .5f);
                    box.anchoredPosition = new Vector2(-14, -12);
                    box.sizeDelta = new Vector2(34, 34);
                    if (!dot.TryGetComponent(out Image image)) continue;
                    image.color = TabDot;
                    image.raycastTarget = false;
                }
            }
            for (int i = 0; i < tabDots.Length; i++) tabDots[i].SetActive(TabAffordable(i));
        }

        void DrawShop()
        {
            if (lockedRows == null) BuildLocks();
            DrawTabDots();
            DrawTabLocks();
            var sim = game.Simulation;
            upgradeWallet.text = state.balance.ToString("N0", Numbers);
            int shown = 0;
            for (int i = 0; i < upgradeTabs.Length; i++) if (TabOpen(i) || TabComing(i)) shown++;
            int slot = 0;
            // Six tabs only fit a little closer together (#280).
            float step = shown > 5 ? 200 : TabStep;
            tabScale = step / TabStep;
            for (int i = 0; i < upgradeTabs.Length; i++)
            {
                bool open = TabOpen(i), coming = TabComing(i);
                SetTabLock(i, coming);
                upgradeTabs[i].gameObject.SetActive(open || coming);
                if (!open && !coming) continue;
                var rect = (RectTransform)upgradeTabs[i].transform;
                rect.anchoredPosition = new Vector2((slot++ - (shown - 1) * .5f) * step, rect.anchoredPosition.y);
                rect.localScale = Vector3.one * tabScale;
                upgradeTabs[i].targetGraphic.color = i == upgradeTab ? TabChosen : open ? TabOther : TabAhead;
            }
            var list = TabUpgrades[upgradeTab];
            string opener = TabComing(upgradeTab) ? Opener(upgradeTab) : null;
            for (int row = 0; row < upgradeRows.Length; row++)
            {
                bool used = row < list.Length && (opener != null || sim.UpgradeOpen(list[row]));
                upgradeRows[row].SetActive(used);
                if (!used) continue;
                var upgrade = list[row];
                int level = sim.Level(upgrade), price = sim.UpgradePrice(upgrade);
                upgradeIcons[row].sprite = upgradeSprites[(int)upgrade];
                bool kelp = InForest && upgrade == Upgrade.Reef, palace = InKingdom && upgrade == Upgrade.Reef;
                upgradeNames[row].text = kelp ? Say("Regrow the forest") : palace ? Say("Restore the palace") : UpgradeName(upgrade);
                upgradeDetails[row].text = kelp ? ForestStage(level, rules.KelpReach)
                    : palace ? KingdomStage(level, rules.PalacePath)
                    : InKingdom && upgrade == Upgrade.KoroSpeed ? SpeedDetail(level, price <= 0, sim.PalacePath) : InForest && upgrade == Upgrade.LumiRadius
                    ? GlowDetail(level, price <= 0, sim.KelpReach) : UpgradeDetail(rules, upgrade, level);
                // Locked, the row says what opens it (#322).
                if (sim.UpgradeLock(upgrade) is { } need) upgradeDetails[row].text = Say("Unlocks with {0}, level {1}", UpgradeName(need.upgrade), need.level);
                if (opener != null) upgradeDetails[row].text = opener;
                DrawLevel(row, upgrade, level);
                upgradePrices[row].text = price > 0 ? price.ToString(Numbers) : upgrade == Upgrade.Reef ? Say("Done") : Say("Max");
                bool shut = opener != null || sim.UpgradeLock(upgrade) != null, affordable = !shut && sim.CanAffordUpgrade(upgrade);
                upgradePrices[row].color = affordable || price <= 0 ? PriceReady : PriceShort;
                SetLock(row, upgrade, shut, affordable, price > 0);
            }
        }

        public static string UpgradeName(Upgrade upgrade) => upgrade switch
        {
            Upgrade.Food => Say("Food limit"),
            Upgrade.Meals => Say("Richer food"),
            Upgrade.KoroSpeed or Upgrade.MomoSpeed => Say("Swim speed"),
            Upgrade.MomoRest => Say("Rest between meals"),
            Upgrade.MomoSense => Say("Notices hunger"),
            Upgrade.KoroPickup => Say("Pickup time"),
            Upgrade.KoroSense => Say("Landing sense"),
            Upgrade.LumiRadius => Say("Glow size"),
            Upgrade.Reef => Say("Restore the reef"),
            Upgrade.BlooRange => Say("Guard range"),
            Upgrade.BlooRecharge => Say("Recharge"),
            Upgrade.BlooPower => Say("Shove power"),
            _ => Say("Coin boost"),
        };

        // What buying the next level changes, now → next; at the top level, just the value.
        public static string UpgradeDetail(CoveBalance rules, Upgrade upgrade, int level)
        {
            bool top = rules.UpgradePrice(upgrade, level) <= 0;
            float now = rules.UpgradeValue(upgrade, level), next = rules.UpgradeValue(upgrade, level + 1);
            switch (upgrade)
            {
                case Upgrade.Food:
                    return !top ? Say("{0} → {1} pellets in the water at once", Number(now), Number(next))
                        : now == 1 ? Say("{0} pellet in the water at once", Number(now))
                        : Say("{0} pellets in the water at once", Number(now));
                case Upgrade.Meals:
                    return top ? Say("Full for {0} s, fewer meals to grow", Number(now))
                        : Say("Full for {0} → {1} s, fewer meals to grow", Number(now), Number(next));
                case Upgrade.MomoRest:
                    return top ? Say("{0} s between meals", Number(now)) : Say("{0} → {1} s between meals", Number(now), Number(next));
                case Upgrade.MomoSense:
                    return Say("Also feeds fish that are only a little hungry");
                case Upgrade.KoroSpeed:
                case Upgrade.MomoSpeed:
                    return top ? Say("{0} units/s", Number(now)) : Say("{0} → {1} units/s", Number(now), Number(next));
                case Upgrade.KoroPickup:
                    return top ? Say("{0} s per coin", Number(now)) : Say("{0} → {1} s per coin", Number(now), Number(next));
                case Upgrade.KoroSense:
                    return top ? Say("Waits where each coin will land") : Say("Moves before the coin lands");
                case Upgrade.Reef:
                    return ReefStage(level, rules);
                case Upgrade.BlooRange:
                    return top ? Say("Guard radius {0}", Number(now)) : Say("Guard radius {0} → {1}", Number(now), Number(next));
                case Upgrade.BlooRecharge:
                    return top ? Say("{0} s between shoves", Number(now)) : Say("{0} → {1} s between shoves", Number(now), Number(next));
                case Upgrade.BlooPower:
                    return top ? Say("Each shove counts as {0} taps", Number(now)) : Say("Each shove counts as {0} → {1} taps", Number(now), Number(next));
                case Upgrade.LumiRadius:
                    return top ? Say("Ring radius {0}", Number(now)) : Say("Ring radius {0} → {1}", Number(now), Number(next));
                default:
                    return top ? Say("+{0} coins in the ring", Percent(now)) : Say("+{0} → +{1} coins in the ring", Percent(now), Percent(next));
            }
        }

        // The next stage to regrow, in the order the tank shows them (TankView.Plants), and what it does (#323). Once all
        // is back, the row sums it up.
        static string ReefStage(int restored, CoveBalance rules) => restored switch
        {
            0 => Say("1/3 Sea grass: fish stay full {0} longer", Percent(rules.ReefFull)),
            1 => Say("2/3 Coral fan: coins come {0} faster", Percent(rules.ReefCoins)),
            2 => Say("3/3 Kelp: Chomper swims {0} slower", Percent(rules.ReefDrag)),
            _ => Say("Fullness +{0}, coins +{1}, Chomper -{2}", Percent(rules.ReefFull), Percent(rules.ReefCoins), Percent(rules.ReefDrag)),
        };

        // Emerald Forest (#166): every stage also carries Lumi's glow further.
        public static string ForestStage(int restored, float reach) => restored switch
        {
            0 => Say("1/3 Jade fronds: Lumi's glow +{0}", Number(reach)),
            1 => Say("2/3 Amber rosette: Lumi's glow +{0}", Number(reach)),
            2 => Say("3/3 Sun kelp: Lumi's glow +{0}", Number(reach)),
            _ => Say("Fully regrown: Lumi's glow +{0}", Number(reach * restored)),
        };

        // Forgotten Kingdom (#194): every piece also speeds Koro up.
        public static string KingdomStage(int restored, float path) => restored switch
        {
            0 => Say("1/3 Shell gate: Koro +{0} speed", Percent(path)),
            1 => Say("2/3 Royal mosaic: Koro +{0} and a shortcut", Percent(path)),
            2 => Say("3/3 Rose coral: Koro +{0} speed", Percent(path)),
            _ => Say("Fully restored: Koro +{0} speed", Percent(path * restored)),
        };

        // Koro's speed as it is in this tank, with what the restored palace adds.
        string SpeedDetail(int level, bool top, float path)
        {
            float now = rules.UpgradeValue(Upgrade.KoroSpeed, level) * path, next = rules.UpgradeValue(Upgrade.KoroSpeed, level + 1) * path;
            return top ? Say("{0} units/s", Number(now)) : Say("{0} → {1} units/s", Number(now), Number(next));
        }

        // The ring as it is in this tank, with what the regrown forest adds.
        string GlowDetail(int level, bool top, float kelp)
        {
            float now = rules.UpgradeValue(Upgrade.LumiRadius, level) + kelp, next = rules.UpgradeValue(Upgrade.LumiRadius, level + 1) + kelp;
            return top ? Say("Ring radius {0}", Number(now)) : Say("Ring radius {0} → {1}", Number(now), Number(next));
        }

        static string Number(float value) => value.ToString("0.##", Numbers);
        static string Percent(float value) => Mathf.RoundToInt(value * 100).ToString(Numbers) + "%";
    }
}
