namespace AquaHaven
{
    // The upgrade shop (#114): one level at a time, bought with the tank's coins and saved with it. Food opens once
    // the tank needs more than one pellet; a helper's upgrades open once that helper is owned (PROGRESSION.md).
    public sealed partial class AquariumSimulation
    {
        public const int UpgradeCount = (int)Upgrade.LumiBoost + 1;

        public int Level(Upgrade upgrade) => LevelSlot(upgrade);

        // Coins for the next level, or 0 at the top.
        public int UpgradePrice(Upgrade upgrade) => rules.UpgradePrice(upgrade, Level(upgrade));

        public float UpgradeValue(Upgrade upgrade) => rules.UpgradeValue(upgrade, Level(upgrade));

        public bool UpgradeOpen(Upgrade upgrade) => upgrade switch
        {
            Upgrade.Food => FoodUpgradeOpen,
            Upgrade.LumiRadius or Upgrade.LumiBoost => Ecosystem && State.lumi,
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

        // The helpers at the tank's levels.
        float KoroSpeed => UpgradeValue(Upgrade.KoroSpeed);
        float KoroPickup => UpgradeValue(Upgrade.KoroPickup);
        bool KoroSense => UpgradeValue(Upgrade.KoroSense) > 0;
        public float LumiRadius => UpgradeValue(Upgrade.LumiRadius);
        public float LumiBoost => UpgradeValue(Upgrade.LumiBoost);

        ref int LevelSlot(Upgrade upgrade)
        {
            switch (upgrade)
            {
                case Upgrade.KoroSpeed: return ref State.koroSpeedLevel;
                case Upgrade.KoroPickup: return ref State.koroPickupLevel;
                case Upgrade.KoroSense: return ref State.koroSenseLevel;
                case Upgrade.LumiRadius: return ref State.lumiRadiusLevel;
                case Upgrade.LumiBoost: return ref State.lumiBoostLevel;
                default: return ref State.foodLevel;
            }
        }
    }
}
