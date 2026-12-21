namespace AquaHaven
{
    // Player-facing modes chosen on the start screen (#29, DECISIONS #42). Each keeps its own save.
    // Forest is the second Adventure tank (#166): the same rules as Adventure, its own save, goals and scenery.
    // PlayerPrefs keep the number: add new modes at the end.
    public enum GameMode { Cove, Adventure, Forest }

    public static class GameModes
    {
        public const int Count = 3;

        // The tanks with goals, real stakes and a habitat to restore.
        public static bool IsAdventure(this GameMode mode) => mode != GameMode.Cove;
    }
}
