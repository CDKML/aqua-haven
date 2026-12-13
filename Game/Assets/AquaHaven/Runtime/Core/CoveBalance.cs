using UnityEngine;

namespace AquaHaven
{
    [CreateAssetMenu(menuName = "Aqua Haven/Cove balance")]
    public sealed class CoveBalance : ScriptableObject
    {
        [Header("Shop")]
        [SerializeField, Min(0)] int startingCoins = 100;
        [SerializeField, Min(1)] int foodPrice = 5, goldiePrice = 75;
        [SerializeField, Range(3, 30)] int capacity = 12;
        [Header("Food and hunger")]
        [SerializeField, Min(1)] float foodLifetime = 12, fullBellySeconds = 75;
        [SerializeField, Range(.01f, 1)] float nutrition = .35f;
        [Header("Goldie")]
        [SerializeField, Min(.1f)] float swimSpeed = 1.15f, chaseSpeed = 3.8f;
        [SerializeField, Min(1)] int adultMeals = 3, evolvedMeals = 6;
        [SerializeField, Min(0)] float adultAge = 45, evolvedAge = 90;
        [Header("Rewards")]
        [SerializeField, Min(1)] int coinValue = 15;
        [SerializeField, Min(.25f)] float productionPeriod = 8, floorLifetime = 10;
        [SerializeField] bool firstMealBonus = true;

        public int Start => startingCoins;
        public int Food => foodPrice;
        public int Price => goldiePrice;
        public int Capacity => capacity;
        public float FoodLife => foodLifetime;
        public float DrainTime => fullBellySeconds;
        public float Nutrition => nutrition;
        public float Speed => swimSpeed;
        public float Chase => chaseSpeed;
        public int Meals(int stage) => stage == 1 ? adultMeals : Mathf.Max(adultMeals + 1, evolvedMeals);
        public float Age(int stage) => stage == 1 ? adultAge : Mathf.Max(adultAge, evolvedAge);
        public int Value => coinValue;
        public float Period => productionPeriod;
        public float FloorLife => floorLifetime;
        public bool Bonus => firstMealBonus;
    }
}
