using System;
using UnityEngine;

namespace AquaHaven
{
    // The upgrade shop (#114): one level at a time, bought with the tank's coins and saved with it. Food opens once
    // the tank needs more than one pellet; a helper's upgrades open once that helper is owned (PROGRESSION.md).
    public sealed partial class AquariumSimulation
    {
        public const int UpgradeCount = (int)Upgrade.MomoSense + 1;

        public int Level(Upgrade upgrade) => LevelSlot(upgrade);

        // Coins for the next level, or 0 at the top.
        public int UpgradePrice(Upgrade upgrade) => rules.UpgradePrice(upgrade, Level(upgrade));

        public float UpgradeValue(Upgrade upgrade) => rules.UpgradeValue(upgrade, Level(upgrade));

        public bool UpgradeOpen(Upgrade upgrade) => upgrade switch
        {
            Upgrade.Food => FoodUpgradeOpen,
            Upgrade.LumiRadius or Upgrade.LumiBoost => Ecosystem && State.lumi,
            Upgrade.Reef => Mode.IsAdventure() && Granted(MissionUnlock.Chomper),
            Upgrade.BlooRange or Upgrade.BlooRecharge or Upgrade.BlooPower => BlooOwned,
            Upgrade.MomoSpeed or Upgrade.MomoRest or Upgrade.MomoSense => Ecosystem && State.momo,
            _ => Ecosystem && State.koro,
        };

        // Open and not yet at its top level.
        public bool UpgradeOnSale(Upgrade upgrade) => UpgradeOpen(upgrade) && UpgradePrice(upgrade) > 0;

        public bool CanAffordUpgrade(Upgrade upgrade) => UpgradeOnSale(upgrade) && State.balance >= UpgradePrice(upgrade);

        public bool BuyUpgrade(Upgrade upgrade)
        {
            if (Paused || !CanAffordUpgrade(upgrade)) return false;
            State.balance -= UpgradePrice(upgrade);
            LevelSlot(upgrade)++;
            return true;
        }

        // Reef restoration (#13): an Adventure tank starts with its plants gone and buys them back, one stage at a
        // time, once Chomper's visits begin; the Cove always has its full reef. Sanctuary needs the whole reef.
        public const int ReefStageCount = 3;
        public int ReefStages => Mode.IsAdventure() ? Math.Min(Level(Upgrade.Reef), ReefStageCount) : ReefStageCount;
        public bool ReefRestored => ReefStages >= ReefStageCount;

        // The helpers at the tank's levels.
        float KoroSpeed => UpgradeValue(Upgrade.KoroSpeed) * PalacePath;
        float KoroPickup => UpgradeValue(Upgrade.KoroPickup);
        bool KoroSense => UpgradeValue(Upgrade.KoroSense) > 0;
        // In Emerald Forest the regrown kelp carries Lumi's glow further, a little with each stage (#166).
        public float KelpReach => Mode == GameMode.Forest ? rules.KelpReach * ReefStages : 0;
        // In the Forgotten Kingdom each restored piece clears Koro's way along the floor (#194): 1 is its usual speed.
        public float PalacePath => Mode == GameMode.Kingdom ? 1 + rules.PalacePath * ReefStages : 1;
        public float LumiRadius => UpgradeValue(Upgrade.LumiRadius) + KelpReach;
        public float LumiBoost => UpgradeValue(Upgrade.LumiBoost);
        public float BlooRadius => UpgradeValue(Upgrade.BlooRange);
        float BlooCooldown => UpgradeValue(Upgrade.BlooRecharge);
        int BlooDamage => Mathf.RoundToInt(UpgradeValue(Upgrade.BlooPower));

        ref int LevelSlot(Upgrade upgrade)
        {
            switch (upgrade)
            {
                case Upgrade.KoroSpeed: return ref State.koroSpeedLevel;
                case Upgrade.KoroPickup: return ref State.koroPickupLevel;
                case Upgrade.KoroSense: return ref State.koroSenseLevel;
                case Upgrade.LumiRadius: return ref State.lumiRadiusLevel;
                case Upgrade.LumiBoost: return ref State.lumiBoostLevel;
                case Upgrade.Reef: return ref State.reefLevel;
                case Upgrade.BlooRange: return ref State.blooRangeLevel;
                case Upgrade.BlooRecharge: return ref State.blooRechargeLevel;
                case Upgrade.BlooPower: return ref State.blooPowerLevel;
                case Upgrade.MomoSpeed: return ref State.momoSpeedLevel;
                case Upgrade.MomoRest: return ref State.momoRestLevel;
                case Upgrade.MomoSense: return ref State.momoSenseLevel;
                default: return ref State.foodLevel;
            }
        }
    }
}
