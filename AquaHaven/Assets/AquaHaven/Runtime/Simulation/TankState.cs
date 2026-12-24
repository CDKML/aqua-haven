using System;
using System.Collections.Generic;
using UnityEngine;

namespace AquaHaven
{
    [Serializable]
    public sealed class TankState
    {
        public int version = 1;
        public int balance, seed = 391, collected;
        public bool firstMeal, reducedMotion;
        public bool lumi, koro, linkSeen;
        public float koroX, lumiTime, lumiBonus;
        // Derived from lumiTime every tick; not saved.
        [NonSerialized] public Vector2 lumiPos = LumiPosition;
        public int cooldownTicks, koroPickups;
        public long lastPickup;
        // Centre of Lumi's drift.
        public static readonly Vector2 LumiPosition = new Vector2(0, 1.45f);
        public List<Goldie> fish = new List<Goldie>(30);
        public Drop[] food = new Drop[16], coins = new Drop[64];
        public Encounter chomper = new Encounter();
        // The second Chomper of a pair (#279). While both hunt, chomper is the one the game follows.
        public Encounter mate = new Encounter();
        // Eelshade in Emerald Forest (#179).
        public EelVisit eel = new EelVisit();
        // Reefcrab at the shell gate (#196), and Koro's way through it: seconds left inside, the exit, trips so far.
        public CrabVisit crab = new CrabVisit();
        public float koroInside, koroExit;
        public int koroPassages;
        // What each visitor's strength leaves out (#306), and whether this tank has settled it; older saves do so once.
        public Calm chomperCalm = new Calm(), eelCalm = new Calm(), crabCalm = new Calm();
        public int threatVersion;
        // Bloo, the defender (#48): owned, where it swims, seconds until it can inflate again, inflations so far.
        public bool bloo;
        public Vector2 blooPos;
        public float blooCooldown;
        public int blooRepels;
        // Play stats for the win screen (#80): seconds played, coins earned in total, and samples of the
        // coins earned so far, Goldies and grown Goldies taken every statEvery seconds (sample k at k * statEvery).
        // statStart is the play time of sample 0 (later than 0 for tanks saved before #80).
        // won is set once the player has seen the win screen and chose to keep playing.
        public float playTime, statStart, statClock, statEvery = AquariumSimulation.FirstSampleEvery;
        public int earned;
        public List<int> coinHistory = new List<int>(), fishHistory = new List<int>(), grownHistory = new List<int>();
        public bool won;
        // Adventure missions (#84): completed so far, whether this tank has started them (older saves catch up once),
        // and how many times Chomper was driven off.
        public int mission, drivenOff;
        // The goal board (#109): one bit per goal done, and the board version this tank has caught up to.
        public int goals, goalVersion;
        // Goals done whose reward the player has not taken yet (#282), one bit each.
        public int owed;
        // Sunken treasure (#28): the shell, if one is in the tank; seconds of play until the next (0: not yet scheduled);
        // how many were taken.
        public Drop treasure;
        public float treasureIn;
        public int treasures;
        // The keepsake's power (#271): seconds of play until it is ready, seconds the lantern still shines, times used.
        public float keepsakeIn, lantern;
        public int keepsakeUses;
        // Food limit level (#54): how many upgrades were bought.
        public int foodLevel;
        // Richer food (#322); older saves start at 0.
        public int mealsLevel;
        // Helper upgrade levels (#25, #114); older saves start them at 0.
        public int koroSpeedLevel, koroPickupLevel, koroSenseLevel, lumiRadiusLevel, lumiBoostLevel;
        // Reef stages restored in Adventure (#13); older saves start bare.
        public int reefLevel;
        // Bloo's upgrade levels (#165); older saves start them at 0.
        public int blooRangeLevel, blooRechargeLevel, blooPowerLevel;
        // Momo, who feeds the fish (#280): owned, where she swims, seconds she still rests, meals so far, upgrade levels.
        public bool momo;
        public Vector2 momoPos;
        public float momoRest;
        public int momoMeals, momoSpeedLevel, momoRestLevel, momoSenseLevel;
        // How much of her lesson the player has seen (#295); older saves get it on their next visit.
        public int momoLesson;
        public bool missionsStarted;
        // Rounds finished in this aquarium and the permanent upgrades chosen (#332), one level per Boon.
        public int round;
        public int[] boons = new int[AquariumSimulation.BoonCount];
        // The clock ran faster than normal at some point (test builds only), so this tank sets no best time (#300).
        public bool hurried;
        // The first steps (#245): the step a new player is on (0: none), and the coins collected when Earn began.
        public int guide, guideCoins;

        public bool Valid()
        {
            if (version != 1 || balance < 0 || collected < 0 || fish == null ||
                fish.Count > 30 || food?.Length != 16 || coins?.Length != 64) return false;
            for (int i = 0; i < fish.Count; i++)
            {
                Goldie f = fish[i];
                if (f == null || f.id != i+1 || f.species != "goldie" || !Inside(f.pos) || !Inside(f.goal) ||
                    f.stage < 0 || f.stage > 2 || f.meals < 0 || !(f.fullness >= 0 && f.fullness <= 1) ||
                    !TimeValid(f.age) || !TimeValid(f.production) || !TimeValid(f.chew) || !TimeValid(f.empty) ||
                    !TimeValid(f.scared)) return false;
            }
            if (!TimeValid(lumiTime) || !TimeValid(lumiBonus)) return false;
            if (chomper == null || !chomper.Valid(fish.Count) || mate == null || !mate.Valid(fish.Count)) return false;
            if (eel == null || !eel.Valid()) return false;
            if (crab == null || !crab.Valid(fish.Count) || !TimeValid(koroInside) || !(Mathf.Abs(koroExit) <= 8) || koroPassages < 0) return false;
            if (threatVersion < 0 || chomperCalm == null || !chomperCalm.Valid() || eelCalm == null || !eelCalm.Valid() ||
                crabCalm == null || !crabCalm.Valid()) return false;
            if (!Inside(blooPos) || !TimeValid(blooCooldown) || blooRepels < 0) return false;
            if (mission < 0 || mission > 64 || drivenOff < 0 || goals < 0 || goalVersion < 0 || owed < 0) return false;
            if (round < 0 || boons == null) return false;
            foreach (int level in boons) if (!LevelValid(level)) return false;
            if (guide < 0 || guide > (int)GuideStep.Goals || guideCoins < 0) return false;
            if (!LevelValid(foodLevel) || !LevelValid(mealsLevel) || !LevelValid(koroSpeedLevel) || !LevelValid(koroPickupLevel) ||
                !LevelValid(koroSenseLevel) || !LevelValid(lumiRadiusLevel) || !LevelValid(lumiBoostLevel) ||
                !LevelValid(reefLevel) || !LevelValid(blooRangeLevel) || !LevelValid(blooRechargeLevel) ||
                !LevelValid(blooPowerLevel) || !LevelValid(momoSpeedLevel) || !LevelValid(momoRestLevel) || !LevelValid(momoSenseLevel)) return false;
            if (!Inside(momoPos) || !TimeValid(momoRest) || momoMeals < 0 || momoLesson < 0) return false;
            if (!TimeValid(keepsakeIn) || !TimeValid(lantern) || keepsakeUses < 0) return false;
            if (!TimeValid(treasureIn) || treasures < 0 || (treasure.active && (!Inside(treasure.pos) || !TimeValid(treasure.age) ||
                !TimeValid(treasure.floor)))) return false;
            if (!TimeValid(playTime) || !TimeValid(statStart) || statStart > playTime || !TimeValid(statClock) || !(statEvery > 0 && statEvery < 1e8f) || earned < 0 ||
                coinHistory == null || fishHistory == null || grownHistory == null ||
                coinHistory.Count > AquariumSimulation.MaxSamples || fishHistory.Count != coinHistory.Count ||
                grownHistory.Count != coinHistory.Count) return false;
            if (!(Mathf.Abs(koroX) <= 8) || cooldownTicks < 0 || lastPickup < 0 || koroPickups < 0) return false;
            foreach (Drop d in food)
                if (d.active && (!Inside(d.pos) || !TimeValid(d.age) || d.owner < 0 || d.owner > fish.Count)) return false;
            foreach (Drop d in coins)
                if (d.active && (!Inside(d.pos) || !TimeValid(d.age) || !TimeValid(d.floor) || !(Mathf.Abs(d.drift) <= 10) ||
                    d.tier < 0 || d.tier > Drop.Pearl)) return false;
            return true;
        }

        static bool Inside(Vector2 p) => Mathf.Abs(p.x) <= 8 && Mathf.Abs(p.y) <= 3;
        static bool TimeValid(float t) => t >= 0 && t < 1e8f;
        static bool LevelValid(int level) => level >= 0 && level <= 16;
    }

    [Serializable]
    public sealed class Goldie
    {
        public string species = "goldie";
        public Vector2 pos, goal;
        public int id, stage, meals;
        public float age, fullness = .55f, production, chew;
        // Seconds spent completely empty; resets on any meal.
        public float empty;
        // Seconds left fleeing Chomper (#43): no food, no coin production.
        public float scared;
        // Adventure starvation (#7): a persistent favourite never dies; warned is set while its death countdown shows.
        public bool persistent, warned;
        [NonSerialized] public float boost;
        public bool Hungry => fullness <= Hunger.HungryAt;
    }

    // Visits that no longer count towards a visitor's strength, and Goldies lost since its last visit began (#306).
    [Serializable]
    public sealed class Calm
    {
        public int visits, lost;
        public bool Valid() => visits >= 0 && lost >= 0;
    }

    // Chomper's encounter (#43). Older saves load the defaults: idle, no encounter yet.
    [Serializable]
    public sealed class Encounter
    {
        public int phase, health, target, loot, count, side;
        // Hits he arrived with (#279); 0 in older saves.
        public int full;
        public float timer, hitCooldown, lungeCooldown, retarget, nextIn;
        public Vector2 pos;
        // Bloo's knockback slide (#88): eases from knockFrom to knockTo over knockSpan seconds; knockTime is what is left.
        public Vector2 knockFrom, knockTo;
        public float knockTime, knockSpan;

        public ChomperPhase Phase => (ChomperPhase)phase;

        public bool Valid(int fishCount) =>
            phase >= 0 && phase <= (int)ChomperPhase.Retreating && health >= 0 && health <= 999 && full >= 0 && full <= 999 && loot >= 0 &&
            count >= 0 && target >= 0 && target <= fishCount && side >= -1 && side <= 1 &&
            Mathf.Abs(pos.x) <= 11 && Mathf.Abs(pos.y) <= 3 && Time(timer) && Time(hitCooldown) &&
            Time(lungeCooldown) && retarget < 1e8f && retarget > -1 && Time(nextIn) &&
            Time(knockTime) && knockSpan >= 0 && knockSpan <= 10 && knockTime <= knockSpan &&
            Mathf.Abs(knockTo.x) <= 11 && Mathf.Abs(knockTo.y) <= 3 && Mathf.Abs(knockFrom.x) <= 11 && Mathf.Abs(knockFrom.y) <= 3;

        static bool Time(float t) => t >= 0 && t < 1e8f;
    }

    [Serializable]
    public struct Drop
    {
        public bool active;
        public long pickupId;
        public Vector2 pos;
        public int owner;
        public float age, floor;
        // Sideways speed that eases to zero: a coin popping away from Chomper or spilling from him (#95).
        public float drift;
        // What the coin is (#27): 0 a coin, Pearl a rare pearl from a fully grown, content Goldie.
        public int tier;
        public const int Pearl = 1;
        // A pellet from Momo (#280), which does not count against the player's food limit.
        public const int Served = 2;
    }
}
