using UnityEngine;

namespace AquaHaven
{
    public enum Experiment { Ecosystem, Classic }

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

        [Header("M2 experiment")]
        [SerializeField] Experiment variant;
        [SerializeField, Min(1)] int lumiPrice = 100, koroPrice = 125;
        [SerializeField, Min(.1f)] float auraRadius = 4.6f;
        [SerializeField, Range(0, 1)] float rateBonus = .25f;
        [SerializeField, Min(.1f)] float koroSpeed = 4, pickupInterval = 1;

        public Experiment Variant => variant;
        public int LumiPrice => lumiPrice;
        public int KoroPrice => koroPrice;
        public float Radius => auraRadius;
        public float BonusRate => rateBonus;
        public float KoroSpeed => koroSpeed;
        public float Interval => pickupInterval;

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
