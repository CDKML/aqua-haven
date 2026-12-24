using UnityEngine;

namespace AquaHaven
{
    public enum Experiment { Ecosystem, Classic }

    [CreateAssetMenu(menuName = "AquaHaven/Cove balance")]
    public sealed class CoveBalance : ScriptableObject
    {
        [Header("Shop")]
        [SerializeField, Min(0)] int startingCoins = 100;
        [SerializeField, Min(1)] int foodPrice = 5, goldiePrice = 75;
        [Tooltip("Each Goldie past goldieGrowthFrom costs this many times the one before (#256)")]
        [SerializeField, Range(1, 2)] float goldieGrowth = 1.2f;
        [SerializeField, Min(0)] int goldieGrowthFrom = 2;
        [SerializeField, Range(3, 30)] int capacity = 12;
        [Tooltip("Coins given on arriving in a new aquarium for the first time (#253)")]
        [SerializeField, Min(0)] int arrivalGift = 100;
        [Header("Food limit (#54, #114)")]
        [Tooltip("Pellets that can be in the water at once, per upgrade level; the first is the start. One pellet at " +
                 "first, so feeding a growing tank is a small struggle that each upgrade eases")]
        [SerializeField] int[] foodLimits = { 1, 2, 3, 4, 5, 6, 8 };
        [Tooltip("Coins for each upgrade, from level 0 to 1, 1 to 2 and so on")]
        [SerializeField] int[] foodUpgradePrices = { 25, 50, 200, 600, 1500, 3500 };
        [Tooltip("Richer food (#322): how many times longer a fish stays full at each level. It also needs that many times fewer meals to grow")]
        [SerializeField] UpgradeTrack meals = new UpgradeTrack(new[] { 1, 1.2f, 1.45f, 1.75f, 2.1f }, new[] { 100, 450, 1800, 5000 });
        [Header("Food and hunger")]
        [SerializeField, Min(1)] float foodLifetime = 12, fullBellySeconds = 75;
        [SerializeField, Range(.01f, 1)] float nutrition = .35f;
        [Tooltip("Seconds an uneaten pellet lies on the sand before it vanishes; a fish already reaching for it can still eat it (#52)")]
        [SerializeField, Min(Step)] float foodOnSandSeconds = .5f;
        const float Step = 1f / 60;
        [Header("Goldie")]
        [SerializeField, Min(.1f)] float swimSpeed = 1.15f, chaseSpeed = 3.8f;
        [SerializeField, Min(1)] int adultMeals = 3, evolvedMeals = 6;
        [SerializeField, Min(0)] float adultAge = 0, evolvedAge = 0;
        [Header("Rewards")]
        [SerializeField, Min(1)] int coinValue = 15;
        [SerializeField, Min(.25f)] float productionPeriod = 8, floorLifetime = 10;
        [SerializeField] bool firstMealBonus = true;
        [Tooltip("Chance that a coin from a fully grown, content Goldie is a pearl instead (#27)")]
        [SerializeField, Range(0, 1)] float pearlChance = .125f;
        [Tooltip("A pearl is worth this many coins")]
        [SerializeField, Min(1)] int pearlCoins = 4;

        [Header("Sunken treasure (#28)")]
        [Tooltip("Seconds of play between treasures, picked from this range")]
        [SerializeField] Vector2 treasureGap = new Vector2(75, 150);
        [Tooltip("Coins a treasure pays")]
        [SerializeField, Min(1)] int treasureCoins = 120;
        [Tooltip("Seconds it rests on the sand before fading")]
        [SerializeField, Min(1)] float treasureLife = 8;
        [SerializeField, Min(.1f)] float treasureSink = .7f;
        [Tooltip("Extra reach of a tap around the shell, which is larger than a coin")]
        [SerializeField, Min(0)] float treasureReach = .3f;

        [Header("M2 experiment")]
        [SerializeField] Experiment variant;
        [SerializeField, Min(1)] int lumiPrice = 100, koroPrice = 125;
        [Header("Helper upgrades (#25, #114)")]
        [Tooltip("Lumi's ring radius in tank units")]
        [SerializeField] UpgradeTrack lumiRadius = new UpgradeTrack(new[] { 2.5f, 3.4f, 4.3f, 5.2f }, new[] { 120, 800, 3500 });
        [Tooltip("Extra coin production inside Lumi's ring, as a fraction")]
        [SerializeField] UpgradeTrack lumiBoost = new UpgradeTrack(new[] { .2f, .25f, .3f, .35f, .4f, .45f }, new[] { 120, 500, 1500, 4000, 9000 });
        [Tooltip("Koro's swimming speed in tank units per second")]
        [SerializeField] UpgradeTrack koroSpeed = new UpgradeTrack(new[] { 4, 5, 6.25f, 7.5f, 8.75f, 10 }, new[] { 150, 500, 1500, 4000, 9000 });
        [Tooltip("Seconds Koro spends picking up each coin")]
        [SerializeField] UpgradeTrack koroPickup = new UpgradeTrack(new[] { 1, .75f, .5f, .3f, .2f, .1f }, new[] { 150, 500, 1500, 4000, 9000 });
        [Tooltip("1: Koro swims to where a falling coin will land and waits under it; 0: only once it is on the sand")]
        [SerializeField] UpgradeTrack koroSense = new UpgradeTrack(new[] { 0f, 1 }, new[] { 2000 });
        [Header("Reef restoration (#13)")]
        [Tooltip("Reef stages restored at each level: sea grass, the arch and coral fan, then the kelp and sponges")]
        [SerializeField] UpgradeTrack reef = new UpgradeTrack(new[] { 0f, 1, 2, 3 }, new[] { 120, 600, 2000 });
        [Tooltip("Emerald Forest (#166): how much further Lumi's glow reaches for each stage regrown")]
        [SerializeField, Min(0)] float kelpReach = .4f;
        [Tooltip("Forgotten Kingdom (#194): how much faster Koro moves for each stage restored, as a share of its speed")]
        [SerializeField, Min(0)] float palacePath = .2f;
        [Tooltip("Sunlit Cove (#323): how much longer fish stay full once the sea grass is back, as a share")]
        [SerializeField, Min(0)] float reefFull = .25f;
        [Tooltip("Sunlit Cove (#323): how much faster Goldies make coins once the coral fan is back, as a share")]
        [SerializeField, Min(0)] float reefCoins = .2f;
        [Tooltip("Sunlit Cove (#323): how much slower Chomper swims once the kelp is back, as a share")]
        [SerializeField, Range(0, .9f)] float reefDrag = .25f;
        [Header("Lumi drift")]
        [Tooltip("Half-width and half-height of Lumi's figure-eight drift; zero keeps Lumi still")]
        [SerializeField] Vector2 lumiRoam = new Vector2(3.2f, .55f);
        [SerializeField, Min(0)] float lumiLapSeconds = 30;

        [Header("Chomper encounter (M3, #43)")]
        [Tooltip("Seconds of warning before Chomper swims in")]
        [SerializeField, Min(0)] float chomperWarning = 3;
        [Tooltip("Taps to drive Chomper off")]
        [SerializeField, Min(1)] int chomperHealth = 8;
        [Tooltip("Taps faster than this count once, so mashing does not trivialise the encounter")]
        [SerializeField, Min(0)] float chomperTapCooldown = .12f;
        [SerializeField, Min(.1f)] float chomperSpeed = 2.2f, chomperRetreatSpeed = 6;
        [Tooltip("Chomper lunges at its target within this distance, then waits the cooldown")]
        [SerializeField, Min(.1f)] float chomperLungeRange = .9f;
        [SerializeField, Min(0)] float chomperLungeCooldown = 2.5f;
        [Tooltip("Seconds between choices of the most vulnerable fish")]
        [SerializeField, Min(Step)] float chomperRetarget = 1;
        [Tooltip("Cove: a bitten fish flees and makes no coins for this long; it is never hurt")]
        [SerializeField, Min(0)] float chomperScare = 3;
        [Tooltip("Chomper eats pellets and takes coins within this distance of it")]
        [SerializeField, Min(0)] float chomperStealRadius = .7f;
        [Tooltip("Seconds a new coin is safe from Chomper, so the player can grab it first (#95)")]
        [SerializeField, Min(0)] float chomperStealGrace = .8f;
        [Tooltip("Sideways speed of a coin made next to Chomper, popping it out of his reach (#95)")]
        [SerializeField, Min(0)] float coinPopSpeed = 2.6f;
        [Tooltip("Widest sideways speed of the coins Chomper spills when driven off (#95)")]
        [SerializeField, Min(0)] float lootSpillSpeed = 2.4f;
        [Tooltip("A tap this close to Chomper hits it instead of dropping food")]
        [SerializeField, Min(.1f)] float chomperHitRadius = 1.2f;
        [Tooltip("Cove: Chomper leaves on its own after this long, keeping what it stole")]
        [SerializeField, Min(1)] float chomperCoveLeave = 20;
        [Tooltip("Seconds between encounters after the first, chosen at random in this range")]
        [SerializeField] Vector2 chomperGap = new Vector2(180, 300);
        [Header("Visitors grow stronger, adventures only (#255)")]
        [Tooltip("Seconds between Chomper's visits in an adventure, and how much shorter the wait gets per step of power")]
        [SerializeField] Vector2 adventureChomperGap = new Vector2(60, 100);
        [SerializeField, Range(0, .1f)] float gapShrink = .05f;
        [Tooltip("Power rises by one with every visit up to this, and a visitor is fierce from fierceFrom on")]
        [SerializeField, Min(0)] int threatMax = 6;
        [SerializeField, Min(1)] int fierceFrom = 2;
        [Tooltip("Per step of power: extra hits Chomper takes, how much faster he swims, and coins he drops when driven off")]
        [SerializeField, Min(0)] int powerHealth = 2;
        [SerializeField, Range(0, .2f)] float powerSpeed = .1f;
        [SerializeField, Min(0)] int powerBounty = 1;
        [Tooltip("From this power on, every other visit brings two Chompers, each with this share of the hits (#279)")]
        [SerializeField, Min(1)] int pairFrom = 3;
        [SerializeField, Range(.3f, 1)] float pairHealth = .6f;
        [Tooltip("How much of a full belly a fierce Chomper's bite costs a fish")]
        [SerializeField, Range(0, 1)] float fierceBite = .25f;
        [Tooltip("Per step of power: how much faster Eelshade's marker swings, and how much sooner Reefcrab crushes his catch")]
        [SerializeField, Range(0, .2f)] float powerSpin = .06f;
        [SerializeField, Range(0, .1f)] float powerCrush = .05f;

        [Header("Eelshade, Emerald Forest (#179)")]
        [Tooltip("Seconds of play before its first visit, once Lumi's bonus has been seen")]
        [SerializeField, Min(0)] float eelFirst = 25;
        [Tooltip("Seconds from its arrival until it coils around Lumi, wind-up included")]
        [SerializeField, Min(.1f)] float eelApproach = 3.8f;
        [Tooltip("The last part of the approach: it stops beside Lumi, draws back and darts in (#183)")]
        [SerializeField, Min(0)] float eelWindup = 1.1f;
        [Tooltip("Width in degrees of the arc each tap has to meet; one entry per hit needed (#200)")]
        [SerializeField] float[] eelArcs = { 72, 56, 44 };
        [Tooltip("Degrees per second the marker swings, and how much faster after each hit")]
        [SerializeField, Min(1)] float eelSpin = 140, eelSpinPerHit = 15;
        [Tooltip("Coiled this long, it no longer keeps Chomper away")]
        [SerializeField, Min(0)] float eelPatience = 20;
        [Tooltip("Its body on the way in, and the ring once coiled: a tap there never feeds")]
        [SerializeField, Min(.1f)] float eelHitRadius = 1.4f, eelTapRadius = 2.1f, eelLeaveSpeed = 5;
        [Tooltip("Seconds until the next tap counts")]
        [SerializeField, Min(0)] float eelTapCooldown = .25f;
        [Tooltip("How far up and down it weaves on the way in")]
        [SerializeField, Min(0)] float eelWeave = 1.2f;
        [Tooltip("Seconds between visits after the first, chosen at random in this range")]
        [SerializeField] Vector2 eelGap = new Vector2(35, 60);

        [Header("The shell gate and Reefcrab, Forgotten Kingdom (#196)")]
        [Tooltip("Seconds Koro spends inside the passage between the gate and the mosaic")]
        [SerializeField, Min(0)] float koroPassage = .4f;
        [Tooltip("Seconds of play before his first visit, once the gate is restored")]
        [SerializeField, Min(0)] float crabFirst = 20;
        [Tooltip("Seconds from his arrival until he grips the gate, and the last part of it spent winding up")]
        [SerializeField, Min(.1f)] float crabApproach = 5, crabWindup = 1.2f;
        [Tooltip("How close to his middle a Goldie has to swim to be grabbed (#209)")]
        [SerializeField, Min(.1f)] float crabReach = 2.6f;
        [Tooltip("Seconds to free a grabbed Goldie before it is lost")]
        [SerializeField, Min(.1f)] float crabCrush = 4;
        [Tooltip("Hits on the claw that holds a Goldie before it opens")]
        [SerializeField, Min(1)] int crabPry = 3;
        [Tooltip("Seconds after gripping the gate, or after a grab ends, before he reaches for a Goldie")]
        [SerializeField, Min(0)] float crabGrabRest = 3;
        [Tooltip("How often both claws must be loose at once to drive him off")]
        [SerializeField, Min(1)] int crabGrips = 3;
        [Tooltip("Seconds until a claw that was hit grabs again, how much sooner after each broken grip, and the shortest")]
        [SerializeField, Min(.1f)] float crabRegrab = 1.1f, crabRegrabFaster = .2f, crabRegrabShortest = .6f;
        [Tooltip("Seconds he reels after a broken grip")]
        [SerializeField, Min(.1f)] float crabStagger = .7f;
        [Tooltip("How close to the middle of a claw a hit has to land, and his whole body: a tap there never feeds")]
        [SerializeField, Min(.1f)] float crabClawRadius = .75f, crabHitRadius = 1.3f, crabLeaveSpeed = 5;
        [Tooltip("Seconds between visits after the first, chosen at random in this range")]
        [SerializeField] Vector2 crabGap = new Vector2(35, 60);

        [Header("Bloo defender (M3, #48)")]
        [Tooltip("Price; Bloo can be bought once Chomper has appeared")]
        [SerializeField, Min(1)] int blooPrice = 200;
        [Tooltip("Bloo inflates when Chomper comes within this distance of it, at each guard range level (#165)")]
        [SerializeField] UpgradeTrack blooRange = new UpgradeTrack(new[] { 1.8f, 2.2f, 2.6f, 3 }, new[] { 150, 1000, 4000 });
        [Tooltip("Seconds between inflations, at each recharge level (#165)")]
        [SerializeField] UpgradeTrack blooRecharge = new UpgradeTrack(new[] { 4, 3.4f, 2.8f, 2.2f }, new[] { 150, 1000, 4000 });
        [Tooltip("Taps' worth of damage per inflation, counting toward driving Chomper off, at each power level (#165). " +
                 "Even at the top, driving him off takes three shoves, so tapping still pays")]
        [SerializeField] UpgradeTrack blooPower = new UpgradeTrack(new[] { 2f, 3 }, new[] { 3000 });
        [Tooltip("How far past Bloo's radius an inflation pushes Chomper")]
        [SerializeField, Min(0)] float blooKnockback = 2.5f;
        [Tooltip("Seconds the knockback slide takes; Chomper eases out to the pushed position instead of jumping (#88)")]
        [SerializeField, Range(0, 1)] float blooKnockTime = .25f;
        [Tooltip("Seconds Chomper can't lunge after an inflation")]
        [SerializeField, Min(0)] float blooStun = 1.5f;
        [Tooltip("Bloo's swimming speed while it follows the fish")]
        [SerializeField, Min(.1f)] float blooSpeed = 1.6f;
        [Tooltip("How far Bloo keeps from the fish it guards, on Chomper's side (above the school when calm)")]
        [SerializeField, Min(0)] float blooGuardGap = 1.8f;

        [Header("Momo, who feeds the fish (#280)")]
        [Tooltip("Price; in Adventure a goal unlocks her")]
        [SerializeField, Min(1)] int momoPrice = 300;
        [Tooltip("Her swimming speed at each level")]
        [SerializeField] UpgradeTrack momoSpeed = new UpgradeTrack(new[] { 1.8f, 2.6f, 3.6f, 5 }, new[] { 200, 1000, 4000 });
        [Tooltip("Seconds she rests after each meal, at each level")]
        [SerializeField] UpgradeTrack momoRest = new UpgradeTrack(new[] { 5, 3.5f, 2, .8f }, new[] { 200, 1000, 4000 });
        [Tooltip("She feeds fish at or below this fullness: only the very hungry, then also the ones with a faint bubble (#295)")]
        [SerializeField] UpgradeTrack momoSense = new UpgradeTrack(new[] { .32f, .5f }, new[] { 400 });

        [Header("Hunger cue")]
        [Tooltip("Fish below this fullness show a faint hunger bubble and a muted body tint")]
        [SerializeField, Range(Hunger.HungryAt, 1)] float peckishBelow = .5f;
        [SerializeField, Range(Hunger.HungryAt, 1)] float satedAt = .9f;
        [Tooltip("Hidden appetite: fish ignore pellets until their fullness drops below their threshold")]
        [SerializeField] bool fullFishIgnoreFood = true;
        [Tooltip("Hidden appetite threshold; never shown. Kept above the Peckish line so fish eat before the bubble shows")]
        [SerializeField, Range(Hunger.HungryAt, 1)] float eatsBelow = .65f;
        [Tooltip("Each fish's threshold differs by up to this much, so feeding can't be timed exactly")]
        [SerializeField, Range(0, .2f)] float appetiteSpread = .05f;
        [Tooltip("Seconds a fish can stay empty before it starves; the Hungry stage is the warning")]
        [SerializeField, Min(0)] float starvingAfterSeconds = 10;
        [Tooltip("Soft sandbox consequence: a starving fish wanders listlessly at this fraction of its speed (no death, per GAME_DESIGN)")]
        [SerializeField, Range(.1f, 1)] float starvingSwimFactor = .5f;
        [Tooltip("Adventure only (#7): seconds a fish can stay empty before it dies. The countdown shown above the fish runs " +
            "from the moment it starves (starvingAfterSeconds) to this, so it is always longer than that threshold")]
        [SerializeField, Min(1)] float adventureStarveDeathSeconds = 30;
        [Tooltip("Body tint while peckish: muted and slightly cool")]
        [SerializeField] Color peckishTint = new Color(.74f, .78f, .86f, 1);
        [Tooltip("Warm warning wash once hungry; it deepens through the grace period")]
        [SerializeField] Color hungryTint = new Color(1, .62f, .55f, 1);
        [Tooltip("Starving tint; the body pulses between the hungry and this colour. Dark and dull, so a starving " +
                 "fish stands out from bright orange tankmates as well as from the blue water (#69)")]
        [SerializeField] Color starvingTint = new Color(.62f, .34f, .28f, 1);
        [Tooltip("Pulses per second while starving; Reduced motion holds the starving tint steady")]
        [SerializeField, Min(0)] float starvingPulseRate = 1.2f;
        [Tooltip("How far a starving fish tips nose-down, in degrees")]
        [SerializeField, Range(0, 60)] float starvingDroop = 35;
        [Tooltip("How far a starving fish sags in the water, as a fraction of its size")]
        [SerializeField, Range(0, .6f)] float starvingSag = .3f;
        [Tooltip("Food bubble colour while starving, so it differs from the white hungry bubble")]
        [SerializeField] Color starvingBubble = new Color(1, .42f, .36f, 1);

        [Header("Coin expiry warning")]
        [SerializeField, Min(0)] float coinWarningSeconds = 3;
        [Tooltip("Pulses per second at the start of the warning; doubles by the end")]
        [SerializeField, Min(.1f)] float coinPulseRate = 2.5f;
        [SerializeField, Range(0, 1)] float coinDimAlpha = .25f;

        public Experiment Variant => variant;
        public int LumiPrice => lumiPrice;
        public int KoroPrice => koroPrice;
        // Level 0 of each helper upgrade; the simulation reads the tank's own levels.
        public float Radius => UpgradeValue(Upgrade.LumiRadius, 0);
        public float BonusRate => UpgradeValue(Upgrade.LumiBoost, 0);
        public float KoroSpeed => UpgradeValue(Upgrade.KoroSpeed, 0);
        public float Interval => UpgradeValue(Upgrade.KoroPickup, 0);
        public Vector2 LumiRoam => lumiRoam;
        public float LumiLap => lumiLapSeconds;
        public float PeckishBelow => peckishBelow;
        public float SatedAt => Mathf.Max(peckishBelow, satedAt);
        public bool FullFishIgnoreFood => fullFishIgnoreFood;
        // Never below the Peckish line: a fish always eats before its hunger bubble shows.
        public float EatsBelow => Mathf.Clamp(eatsBelow, peckishBelow + appetiteSpread, 1);
        public float AppetiteSpread => appetiteSpread;
        public float StarveAfter => starvingAfterSeconds;
        public float StarvingSwim => starvingSwimFactor;
        public float StarveDeath => Mathf.Max(starvingAfterSeconds + 1, adventureStarveDeathSeconds);
        public Color PeckishTint => peckishTint;
        public Color HungryTint => hungryTint;
        public Color StarvingTint => starvingTint;
        public float StarvingPulse => starvingPulseRate;
        public float StarvingDroop => starvingDroop;
        public float StarvingSag => starvingSag;
        public Color StarvingBubble => starvingBubble;
        public float CoinWarning => Mathf.Min(coinWarningSeconds, floorLifetime);
        public float CoinPulse => coinPulseRate;
        public float CoinDim => coinDimAlpha;

        public int Start => startingCoins;
        public int ArrivalGift => arrivalGift;
        public int Food => foodPrice;
        // Never below one pellet; levels past the table keep its last value.
        public int FoodLimit(int level) => foodLimits == null || foodLimits.Length == 0 ? 16
            : Mathf.Max(1, foodLimits[Mathf.Clamp(level, 0, foodLimits.Length - 1)]);
        public int FoodLevels => Mathf.Min(foodLimits?.Length ?? 1, (foodUpgradePrices?.Length ?? 0) + 1);
        public int FoodUpgradePrice(int level) => level < 0 || level + 1 >= FoodLevels ? 0 : Mathf.Max(1, foodUpgradePrices[level]);

        // The upgrade shop (#114): levels, the value at a level and the coins for the next one (0 at the top).
        public int UpgradeLevels(Upgrade upgrade) => upgrade == Upgrade.Food ? FoodLevels : Track(upgrade).Levels;
        public int UpgradePrice(Upgrade upgrade, int level) =>
            upgrade == Upgrade.Food ? FoodUpgradePrice(level) : Track(upgrade).Price(level);
        public float UpgradeValue(Upgrade upgrade, int level) => upgrade switch
        {
            Upgrade.Food => FoodLimit(level),
            Upgrade.Meals => fullBellySeconds * MealFactor(level),
            Upgrade.LumiRadius => Mathf.Max(.1f, lumiRadius.Value(level, 2.5f)),
            Upgrade.LumiBoost => Mathf.Clamp01(lumiBoost.Value(level, .25f)),
            Upgrade.KoroSpeed => Mathf.Max(.1f, koroSpeed.Value(level, 4)),
            Upgrade.KoroPickup => Mathf.Max(0, koroPickup.Value(level, 1)),
            Upgrade.Reef => reef.Value(level, level),
            Upgrade.BlooRange => Mathf.Max(.1f, blooRange.Value(level, 1.8f)),
            Upgrade.BlooRecharge => Mathf.Max(Step, blooRecharge.Value(level, 4)),
            Upgrade.BlooPower => Mathf.Max(0, blooPower.Value(level, 2)),
            Upgrade.MomoSpeed => Mathf.Max(.1f, momoSpeed.Value(level, 1.8f)),
            Upgrade.MomoRest => Mathf.Max(Step, momoRest.Value(level, 5)),
            Upgrade.MomoSense => Mathf.Clamp(momoSense.Value(level, .32f), Hunger.HungryAt, 1),
            _ => koroSense.Value(level, 0),
        };

        float MealFactor(int level) => Mathf.Max(1, meals.Value(level, 1));

        // The progression (#322): each upgrade follows the one before it in its tab. The upgrade it follows, and the level
        // that one has to reach first. Once open it stays open (#342). Food is its own start.
        public (Upgrade upgrade, int level) UpgradeNeeds(Upgrade upgrade)
        {
            var (leader, ahead) = upgrade switch
            {
                Upgrade.Meals => (Upgrade.Food, 0),
                Upgrade.KoroPickup => (Upgrade.KoroSpeed, 0),
                Upgrade.KoroSense => (Upgrade.KoroPickup, 1),
                Upgrade.LumiBoost => (Upgrade.LumiRadius, 0),
                Upgrade.BlooRecharge => (Upgrade.BlooRange, 0),
                Upgrade.BlooPower => (Upgrade.BlooRecharge, 1),
                Upgrade.MomoSpeed => (Upgrade.MomoSense, 0),
                Upgrade.MomoRest => (Upgrade.MomoSpeed, 0),
                _ => (upgrade, 0),
            };
            return leader == upgrade ? (upgrade, 0) : (leader, Mathf.Min(1 + ahead, UpgradeLevels(leader) - 1));
        }

        UpgradeTrack Track(Upgrade upgrade) => upgrade switch
        {
            Upgrade.LumiRadius => lumiRadius,
            Upgrade.LumiBoost => lumiBoost,
            Upgrade.KoroSpeed => koroSpeed,
            Upgrade.KoroPickup => koroPickup,
            Upgrade.Reef => reef,
            Upgrade.BlooRange => blooRange,
            Upgrade.BlooRecharge => blooRecharge,
            Upgrade.BlooPower => blooPower,
            Upgrade.MomoSpeed => momoSpeed,
            Upgrade.MomoRest => momoRest,
            Upgrade.MomoSense => momoSense,
            Upgrade.Meals => meals,
            _ => koroSense,
        };
        public int Price => goldiePrice;
        // The next Goldie's price with this many in the tank, in steps of 5. Fewer fish make it cheaper again.
        public int PriceFor(int owned) => Mathf.Max(goldiePrice,
            Mathf.RoundToInt(goldiePrice * Mathf.Pow(goldieGrowth, Mathf.Max(0, owned - goldieGrowthFrom)) / 5) * 5);
        public int ThreatMax => threatMax;
        public int FierceFrom => fierceFrom;
        public int PowerHealth => powerHealth;
        public int PairFrom => pairFrom;
        public float PairHealth => pairHealth;
        public float PowerSpeed => powerSpeed;
        public int PowerBounty => powerBounty;
        public float FierceBite => fierceBite;
        public float PowerSpin => powerSpin;
        public float PowerCrush => powerCrush;
        public float AdventureChomperGap(float random01, int power) => Mathf.Max(.4f, 1 - gapShrink * power) *
            Mathf.Lerp(Mathf.Min(adventureChomperGap.x, adventureChomperGap.y), Mathf.Max(adventureChomperGap.x, adventureChomperGap.y), random01);
        public int Capacity => capacity;
        public float FoodLife => foodLifetime;
        public float FoodOnSand => foodOnSandSeconds;
        public float ChomperWarning => chomperWarning;
        public int ChomperHealth => chomperHealth;
        public float ChomperTapCooldown => chomperTapCooldown;
        public float ChomperSpeed => chomperSpeed;
        public float ChomperRetreatSpeed => chomperRetreatSpeed;
        public float ChomperLungeRange => chomperLungeRange;
        public float ChomperLungeCooldown => chomperLungeCooldown;
        public float ChomperRetarget => chomperRetarget;
        public float ChomperScare => chomperScare;
        public float ChomperStealRadius => chomperStealRadius;
        public float ChomperStealGrace => chomperStealGrace;
        public float CoinPopSpeed => coinPopSpeed;
        public float LootSpillSpeed => lootSpillSpeed;
        public float ChomperHitRadius => chomperHitRadius;
        public float ChomperCoveLeave => chomperCoveLeave;
        public int BlooPrice => blooPrice;
        public int MomoPrice => momoPrice;
        public float KelpReach => kelpReach;
        public float PalacePath => palacePath;
        public float ReefFull => reefFull;
        public float ReefCoins => reefCoins;
        public float ReefDrag => reefDrag;
        public float KoroPassage => koroPassage;
        public float CrabFirst => crabFirst;
        public float CrabApproach => crabApproach;
        public float CrabWindup => Mathf.Min(crabWindup, crabApproach);
        public float CrabReach => crabReach;
        public float CrabCrush => crabCrush;
        public int CrabPry => crabPry;
        public float CrabGrabRest => crabGrabRest;
        public int CrabGrips => crabGrips;
        public float CrabRegrab(int broken) => Mathf.Max(crabRegrabShortest, crabRegrab - crabRegrabFaster * broken);
        public float CrabStagger => crabStagger;
        public float CrabClawRadius => crabClawRadius;
        public float CrabHitRadius => crabHitRadius;
        public float CrabLeaveSpeed => crabLeaveSpeed;
        public float CrabGap(float random01) => Mathf.Lerp(Mathf.Min(crabGap.x, crabGap.y), Mathf.Max(crabGap.x, crabGap.y), random01);
        public float EelFirst => eelFirst;
        public float EelApproach => eelApproach;
        public float EelWindup => Mathf.Min(eelWindup, eelApproach);
        public int EelHits => Mathf.Max(1, eelArcs?.Length ?? 1);
        public float EelArc(int hits) => eelArcs == null || eelArcs.Length == 0 ? 90 : eelArcs[Mathf.Clamp(hits, 0, eelArcs.Length - 1)];
        public float EelPatience => eelPatience;
        public float EelHitRadius => eelHitRadius;
        public float EelTapRadius => eelTapRadius;
        public float EelTapCooldown => eelTapCooldown;
        public float EelWeave => eelWeave;
        public float EelSpin(int hits) => eelSpin + eelSpinPerHit * hits;
        public float EelLeaveSpeed => eelLeaveSpeed;
        public float EelGap(float random01) => Mathf.Lerp(Mathf.Min(eelGap.x, eelGap.y), Mathf.Max(eelGap.x, eelGap.y), random01);
        public float BlooRadius => UpgradeValue(Upgrade.BlooRange, 0);
        public float BlooCooldown => UpgradeValue(Upgrade.BlooRecharge, 0);
        public int BlooDamage => Mathf.RoundToInt(UpgradeValue(Upgrade.BlooPower, 0));
        public float BlooKnockback => blooKnockback;
        public float BlooKnockTime => blooKnockTime;
        public float BlooStun => blooStun;
        public float BlooSpeed => blooSpeed;
        public float BlooGuardGap => blooGuardGap;
        public float ChomperGap(float random01) => Mathf.Lerp(Mathf.Min(chomperGap.x, chomperGap.y), Mathf.Max(chomperGap.x, chomperGap.y), random01);
        public float DrainTime => fullBellySeconds;
        public float Nutrition => nutrition;
        public float Speed => swimSpeed;
        public float Chase => chaseSpeed;
        public int Meals(int stage) => stage == 1 ? adultMeals : Mathf.Max(adultMeals + 1, evolvedMeals);
        // With richer food fish eat less often, so they also grow with fewer meals and take no longer (#322).
        public int Meals(int stage, int level) => level <= 0 ? Meals(stage)
            : Mathf.Max(stage, Mathf.RoundToInt(Meals(stage) / MealFactor(level)));
        public float Age(int stage) => stage == 1 ? adultAge : Mathf.Max(adultAge, evolvedAge);
        public int Value => coinValue;
        public float PearlChance => pearlChance;
        public int PearlValue => coinValue * pearlCoins;
        public int ValueOf(in Drop drop) => drop.tier == Drop.Pearl ? PearlValue : coinValue;
        public float TreasureGap(float random01) =>
            Mathf.Lerp(Mathf.Min(treasureGap.x, treasureGap.y), Mathf.Max(treasureGap.x, treasureGap.y), random01);
        public int TreasureCoins => treasureCoins;
        public float TreasureLife => treasureLife;
        public float TreasureSink => treasureSink;
        public float TreasureReach => treasureReach;
        public float Period => productionPeriod;
        public float FloorLife => floorLifetime;
        public bool Bonus => firstMealBonus;
    }
}
