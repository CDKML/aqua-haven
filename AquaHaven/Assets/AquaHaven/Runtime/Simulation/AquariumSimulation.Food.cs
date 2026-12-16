namespace AquaHaven
{
    // The food limit (#54): only so many pellets can be in the water at once; upgrades raise it. The upgrade opens once
    // a Goldie has grown up, when the tank first needs more food than a single fish does.
    public sealed partial class AquariumSimulation
    {
        public int FoodLimit => rules.FoodLimit(State.foodLevel);

        public int FoodInWater
        {
            get
            {
                int count = 0;
                foreach (var d in State.food) if (d.active) count++;
                return count;
            }
        }

        public bool FoodFull => FoodInWater >= FoodLimit;

        // Coins for the next level, or 0 when the limit is at its top.
        public int FoodUpgradePrice => rules.FoodUpgradePrice(State.foodLevel);

        public bool FoodUpgradeOpen
        {
            get
            {
                if (State.foodLevel > 0) return true;
                foreach (var f in State.fish) if (f.stage > 0) return true;
                return false;
            }
        }

        public bool BuyFoodUpgrade()
        {
            int price = FoodUpgradePrice;
            if (Paused || price <= 0 || !FoodUpgradeOpen || State.balance < price) return false;
            State.balance -= price;
            State.foodLevel++;
            return true;
        }
    }
}
