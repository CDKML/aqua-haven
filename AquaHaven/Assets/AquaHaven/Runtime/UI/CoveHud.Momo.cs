using UnityEngine;
using UnityEngine.UI;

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
            System.Array.Resize(ref upgradeSprites, (int)Upgrade.MomoRest + 1);
            upgradeSprites[(int)Upgrade.MomoSpeed] = upgradeSprites[(int)Upgrade.MomoRest] = view.MomoPortrait;
        }

        // Her picture where Bloo's was.
        void Redraw(Button copy)
        {
            var bloos = Picture(Pic.Bloo);
            foreach (var image in copy.GetComponentsInChildren<Image>(true)) if (image.sprite == bloos) image.sprite = view.MomoPortrait;
        }
    }
}
