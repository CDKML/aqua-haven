using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AquaHaven
{
    // Locked upgrades (#342). A row that waits for another one is dark, with a padlock where its price would be, so it never
    // looks like something the player could buy. A tap shakes the padlock and lights up the upgrade that opens it. When a row
    // opens, the padlock rattles and bursts, and the row lights up. With Reduced motion only the light changes.
    public sealed partial class CoveHud
    {
        const float LockRattle = .4f, LockBurst = .75f, LockShakes = .4f, NeedGlow = 1.1f, WalletShakes = .4f, TabPop = .5f;
        const int LockSparks = 10;
        static readonly Color RowShut = new Color(.56f, .65f, .71f), PillShut = new Color(.2f, .33f, .4f), IconShut = new Color(.45f, .5f, .55f),
            PillShort = new Color(.6f, .68f, .68f), LockGold = new Color(1, .82f, .3f), WalletShort = new Color(1, .5f, .42f);

        sealed class LockedRow
        {
            public Upgrade upgrade;
            public bool shut, ready, priced, burst;
            public float opensAt = -9, shakesAt = -9, glowsAt = -9;
            public Image plate, pill, badge, flash;
            public Color plateColor, pillColor, iconColor;
            public Image[] sparks;
        }

        LockedRow[] lockedRows;
        // Seen locked since the game was opened: what opens later gets its moment.
        readonly HashSet<Upgrade> seenLocked = new HashSet<Upgrade>();
        readonly HashSet<int> seenComing = new HashSet<int>();
        float[] tabOpensAt;
        float tabScale = 1, walletShakesAt = -9;
        Color shopWalletColor;
        Vector2 shopWalletHome;

        // Test hooks.
        public bool UpgradeRowLocked(int row) => lockedRows != null && lockedRows[row].badge.enabled;
        public bool UpgradeRowOpening(int row) => lockedRows != null && Time.unscaledTime - lockedRows[row].opensAt < LockRattle + LockBurst;
        public bool UpgradeRowPointedAt(int row) => lockedRows != null && Time.unscaledTime - lockedRows[row].glowsAt < NeedGlow;

        void BuildLocks()
        {
            tabOpensAt = new float[upgradeTabs.Length];
            for (int i = 0; i < tabOpensAt.Length; i++) tabOpensAt[i] = -9;
            shopWalletColor = upgradeWallet.color;
            shopWalletHome = upgradeWallet.rectTransform.anchoredPosition;
            lockedRows = new LockedRow[upgradeRows.Length];
            for (int i = 0; i < lockedRows.Length; i++)
            {
                var r = lockedRows[i] = new LockedRow { upgrade = (Upgrade)(-1) };
                r.plate = upgradeRows[i].GetComponent<Image>();
                r.pill = (Image)upgradeBuys[i].targetGraphic;
                r.plateColor = r.plate ? r.plate.color : Color.white;
                r.pillColor = r.pill.color;
                r.iconColor = upgradeIcons[i].color;
                if (r.plate)
                {
                    // Lights the row while it opens or is pointed at.
                    r.flash = Picture("Light", upgradeRows[i].transform, r.plate.sprite, 0, 0, 0, 0);
                    r.flash.type = r.plate.type;
                    r.flash.pixelsPerUnitMultiplier = r.plate.pixelsPerUnitMultiplier;
                    var box = r.flash.rectTransform;
                    box.anchorMin = Vector2.zero;
                    box.anchorMax = Vector2.one;
                    box.offsetMin = box.offsetMax = Vector2.zero;
                    r.flash.enabled = false;
                    // Behind the words, so they stay readable.
                    box.SetAsFirstSibling();
                }
                r.badge = Picture("Lock", r.pill.transform, padlock ? padlock : padlock = Padlock(128), 0, 0, 74, 74);
                r.sparks = new Image[LockSparks];
                for (int s = 0; s < LockSparks; s++)
                {
                    var spark = r.sparks[s] = Picture("Spark", r.pill.transform, null, 0, 0, 26, 26);
                    spark.color = s % 2 == 0 ? LockGold : Cream;
                    spark.transform.localRotation = Quaternion.Euler(0, 0, 45);
                    spark.enabled = false;
                }
            }
        }

        // Called for every row each time the shop is drawn.
        void SetLock(int row, Upgrade upgrade, bool shut, bool ready, bool priced)
        {
            var r = lockedRows[row];
            if (r.upgrade != upgrade) r.opensAt = r.shakesAt = r.glowsAt = -9;
            r.upgrade = upgrade;
            if (shut) seenLocked.Add(upgrade);
            else if (seenLocked.Remove(upgrade))
            {
                r.opensAt = Time.unscaledTime;
                r.burst = false;
            }
            (r.shut, r.ready, r.priced) = (shut, ready, priced);
            // A tap on a locked row, or on one that costs too much, answers with why.
            upgradeBuys[row].interactable = priced;
            PaintLock(row);
        }

        // A new group of upgrades: its tab jumps the next time the shop shows it.
        void SetTabLock(int tab, bool coming)
        {
            if (coming) seenComing.Add(tab);
            else if (TabOpen(tab) && seenComing.Remove(tab)) tabOpensAt[tab] = Time.unscaledTime;
        }

        // A purchase that could not be made: say why where the player is looking.
        public void UpgradeRefused(Upgrade upgrade)
        {
            if (lockedRows == null) return;
            var need = game.Simulation.UpgradeLock(upgrade);
            bool shut = false;
            foreach (var r in lockedRows)
                if (r.upgrade == upgrade && r.shut)
                {
                    r.shakesAt = Time.unscaledTime;
                    shut = true;
                }
            if (!shut) walletShakesAt = Time.unscaledTime;
            else if (need.HasValue)
                for (int i = 0; i < lockedRows.Length; i++)
                    if (upgradeRows[i].activeSelf && lockedRows[i].upgrade == need.Value.upgrade) lockedRows[i].glowsAt = Time.unscaledTime;
        }

        // Each frame while the shop is open.
        void DrawLocks()
        {
            if (lockedRows == null || !UpgradesShowing) return;
            for (int i = 0; i < lockedRows.Length; i++) if (upgradeRows[i].activeSelf) PaintLock(i);
            bool calm = state.reducedMotion;
            float lacking = 1 - Mathf.Clamp01((Time.unscaledTime - walletShakesAt) / WalletShakes);
            upgradeWallet.color = Color.Lerp(shopWalletColor, WalletShort, lacking * 2);
            upgradeWallet.rectTransform.anchoredPosition = shopWalletHome + Vector2.right * (calm ? 0 : 9 * lacking * Mathf.Sin(Time.unscaledTime * 55));
            for (int i = 0; i < upgradeTabs.Length; i++)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - tabOpensAt[i]) / TabPop);
                upgradeTabs[i].transform.localScale = Vector3.one * (tabScale * (1 + (calm ? 0 : .16f * Mathf.Sin(t * Mathf.PI))));
            }
        }

        void PaintLock(int row)
        {
            var r = lockedRows[row];
            bool calm = state.reducedMotion;
            float now = Time.unscaledTime, opening = now - r.opensAt, after = opening - LockRattle;
            bool rattles = !r.shut && opening < LockRattle, bursts = !r.shut && after >= 0 && after < LockBurst;
            bool shut = r.shut || rattles;
            float t = bursts ? after / LockBurst : 1;
            if (bursts && !r.burst)
            {
                r.burst = true;
                game.Sound.ShellOpens();
            }
            if (r.plate) r.plate.color = shut ? r.plateColor * RowShut : r.plateColor;
            r.pill.color = shut ? PillShut : r.priced && !r.ready ? r.pillColor * PillShort : r.pillColor;
            upgradeIcons[row].color = shut ? r.iconColor * IconShut : r.iconColor;
            upgradePrices[row].enabled = !shut;
            upgradePrices[row].transform.parent.GetChild(0).gameObject.SetActive(!shut && r.priced);

            // The padlock: shaken by a tap, rattling before it opens, then gone with a jump.
            float shake = 1 - Mathf.Clamp01((now - r.shakesAt) / LockShakes);
            if (rattles) shake = Mathf.Max(shake, opening / LockRattle);
            float gone = Mathf.Clamp01(t * 2.2f);
            r.badge.enabled = shut || bursts && gone < 1;
            r.badge.color = new Color(1, 1, 1, shut ? 1 : 1 - gone);
            r.badge.transform.localScale = Vector3.one * (calm ? 1 : shut ? 1 + .12f * shake : 1 + 1.1f * gone);
            r.badge.transform.localRotation = Quaternion.Euler(0, 0, calm ? 0 : 16 * shake * Mathf.Sin(now * 48));
            for (int i = 0; i < r.sparks.Length; i++)
            {
                var spark = r.sparks[i];
                spark.enabled = bursts && !calm;
                if (!spark.enabled) continue;
                float turn = (i + .5f) / r.sparks.Length * 2 * Mathf.PI, far = (1 - (1 - t) * (1 - t)) * (i % 2 == 0 ? 190 : 130);
                spark.rectTransform.anchoredPosition = new Vector2(Mathf.Cos(turn) * far, Mathf.Sin(turn) * far * .7f);
                spark.transform.localScale = Vector3.one * (1 - t);
            }

            float bounce = bursts && !calm ? .035f * Mathf.Sin(Mathf.Clamp01(t * 1.6f) * Mathf.PI) : 0;
            float pointed = Mathf.Clamp01((now - r.glowsAt) / NeedGlow);
            if (!calm && pointed < 1) bounce += .02f * Mathf.Sin(pointed * 3 * Mathf.PI) * (1 - pointed);
            upgradeRows[row].transform.localScale = Vector3.one * (1 + bounce);
            if (!r.flash) return;
            float light = Mathf.Max(bursts ? 1 - t : 0, pointed < 1 ? .9f * (.5f + .5f * Mathf.Cos(pointed * 4 * Mathf.PI)) * (1 - pointed * .5f) : 0);
            r.flash.enabled = light > 0;
            r.flash.color = new Color(LockGold.r, LockGold.g, LockGold.b, light);
        }
    }
}
