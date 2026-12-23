namespace AquaHaven
{
    // The food limit (#54, #114): only so many pellets can be in the water at once, one at first; upgrades raise it.
    // The upgrade opens once the tank has more than one mouth to feed: a second Goldie, or a grown one.
    public sealed partial class AquariumSimulation
    {
        public int FoodLimit => rules.FoodLimit(State.foodLevel);

        public int FoodInWater
        {
            get
            {
                int count = 0;
                foreach (var d in State.food) if (d.active && d.tier != Drop.Served) count++;
                return count;
            }
        }

        public bool FoodFull => FoodInWater >= FoodLimit;

        // Coins for the next level, or 0 when the limit is at its top.
        public int FoodUpgradePrice => UpgradePrice(Upgrade.Food);

        public bool FoodUpgradeOpen
        {
            get
            {
                if (State.foodLevel > 0 || State.fish.Count > 1) return true;
                foreach (var f in State.fish) if (f.stage > 0) return true;
                return false;
            }
        }

        public bool BuyFoodUpgrade() => BuyUpgrade(Upgrade.Food);
    }
}
