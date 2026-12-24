using UnityEngine;
using UnityEngine.UI;
using static AquaHaven.Words;

namespace AquaHaven
{
    // Momo in the shop (#280): her slot in the row and her tab among the upgrades, both copied from Bloo's.
    public sealed partial class CoveHud
    {
        const int MomoTab = 5;
        Button momo;

        void BuildMomo()
        {
            momo = Instantiate(bloo, bloo.transform.parent);
            momo.name = "Buy Momo";
            momo.transform.SetSiblingIndex(bloo.transform.GetSiblingIndex() + 1);
            momo.onClick = new Button.ButtonClickedEvent();
            momo.onClick.AddListener(game.BuyMomo);
            momo.GetComponentInChildren<Text>(true).text = $"Momo   {rules.MomoPrice}";
            Redraw(momo);
            momo.gameObject.SetActive(false);

            System.Array.Resize(ref goalPictures, (int)Pic.Momo + 1);
            goalPictures[(int)Pic.Momo] = view.MomoPortrait;

            if (!upgradeShop) return;
            var blooTab = upgradeTabs[3];
            System.Array.Resize(ref upgradeTabs, MomoTab + 1);
            var tab = upgradeTabs[MomoTab] = Instantiate(blooTab, blooTab.transform.parent);
            tab.name = "Momo tab";
            tab.onClick = new Button.ButtonClickedEvent();
            tab.GetComponentInChildren<Text>(true).text = "Momo";
            Redraw(tab);
            System.Array.Resize(ref upgradeSprites, (int)Upgrade.Meals + 1);
            upgradeSprites[(int)Upgrade.MomoSpeed] = upgradeSprites[(int)Upgrade.MomoRest] = upgradeSprites[(int)Upgrade.MomoSense] = view.MomoPortrait;
            upgradeSprites[(int)Upgrade.Meals] = Picture(Pic.Grown);
        }

        // Her lesson (#295): she shows whom she feeds, then what it costs, then how she can help more.
        string MomoLesson(AquariumSimulation sim, out Vector2? spot, out RectTransform control)
        {
            spot = null;
            control = null;
            if (state.momoLesson == AquariumSimulation.MomoCosts) return Say("Each meal costs {0} coins, the same as when you feed them", rules.Food);
            if (state.momoLesson == AquariumSimulation.MomoGrows)
            {
                if (upgrades && upgrades.gameObject.activeInHierarchy) control = (RectTransform)upgrades.transform;
                handSide = -1;
                return Say("Fish that are only a little hungry are up to you. Upgrade Momo and she helps them too");
            }
            if (state.balance < rules.Food)
            {
                spot = LooseCoin();
                return Say("Momo buys food with your coins. Pick one up for her");
            }
            if (sim.MomoGuest != null) spot = sim.MomoGuest.pos + Vector2.up * 1.65f;
            lookOnly = true;
            if (sim.MomoGuest != null) return Say("This fish is very hungry. Momo is bringing it food!");
            return Say("Momo feeds fish that are very hungry, all by herself. Watch!");
        }

        // Her picture where Bloo's was.
        void Redraw(Button copy)
        {
            var bloos = Picture(Pic.Bloo);
            foreach (var image in copy.GetComponentsInChildren<Image>(true)) if (image.sprite == bloos) image.sprite = view.MomoPortrait;
        }
    }
}
