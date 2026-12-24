namespace AquaHaven
{
    // The coins of the saved aquariums (#353), so that any of them can pay for research from the start screen. The one in
    // play keeps its own; the others are read once, because they only change when they are played.
    public sealed class Purses
    {
        public const int None = -1;
        readonly TankStore[] stores = new TankStore[GameModes.Count];
        readonly int[] coins = new int[GameModes.Count];

        // Without a folder (tests) there are no other aquariums.
        public Purses(string folder, Experiment variant)
        {
            for (int i = 0; i < stores.Length; i++)
            {
                stores[i] = folder == null ? null : new TankStore(folder, variant, (GameMode)i);
                coins[i] = stores[i]?.Load()?.balance ?? None;
            }
        }

        public int Coins(GameMode mode) => coins[(int)mode];

        // Takes the coins from the saved aquarium; false, with nothing changed, when it cannot.
        public bool Pay(GameMode mode, int price)
        {
            var state = stores[(int)mode]?.Load();
            if (state == null || state.balance < price) return false;
            state.balance -= price;
            if (!stores[(int)mode].Save(state)) return false;
            coins[(int)mode] = state.balance;
            return true;
        }
    }
}
