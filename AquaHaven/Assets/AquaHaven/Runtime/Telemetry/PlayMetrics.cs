using UnityEngine;

namespace AquaHaven
{
    // Turns one tank's play into a few events (#216, #236), listed in Documentation/TELEMETRY.md. Frequent things such as
    // meals and coins are only counted, and sent as totals when a stretch of play ends. Counting starts when the player
    // shares, so nothing from before a yes is ever included. It only listens: it never changes the simulation.
    public sealed class PlayMetrics
    {
        // Parameter names, as defined in the Unity Dashboard.
        const string Tank = "tank", TankSeconds = "tankSeconds", FishCount = "fishCount", Balance = "balance", EnemyName = "enemy";
        const string Chomper = "Chomper", Eelshade = "Eelshade", Reefcrab = "Reefcrab", NoEnemy = "none";
        const int Enemies = 3;
        readonly ITelemetry telemetry;
        readonly AquariumSimulation simulation;
        readonly string tank;
        readonly float[] arrived = new float[Enemies];
        // Totals since the stretch began.
        int meals, coins, bought, grown, lost, saved, faded, wasted, treasuresMissed;
        // Where the tank's own counters stood when the stretch began.
        int earned, koroPickups, treasures;
        // The visit in progress. Only one enemy comes at a time.
        int hits, misses, stolen;
        float began;

        // True during a stretch of play that is being recorded.
        public bool Recording { get; private set; }

        public PlayMetrics(ITelemetry telemetry, AquariumSimulation simulation)
        {
            this.telemetry = telemetry;
            this.simulation = simulation;
            tank = simulation.Mode.ToString();
            simulation.Ate += _ => meals++;
            simulation.Collected += _ => coins++;
            simulation.Grew += _ => grown++;
            simulation.Starved += f => Lost("starved", f);
            simulation.Crushed += f => Lost("crushed", f);
            simulation.Rescued += _ => saved++;
            simulation.CoinFaded += () => faded++;
            simulation.FoodWasted += () => wasted++;
            simulation.TreasureLost += () => treasuresMissed++;
            simulation.ChomperHit += () => hits++;
            simulation.EelHit += () => hits++;
            simulation.CrabHit += () => hits++;
            simulation.EelMissed += () => misses++;
            simulation.EelGlanced += () => misses++;
            simulation.CrabGlanced += () => misses++;
            simulation.CoinStolen += _ => stolen++;
            simulation.MissionCompleted += OnMissionCompleted;
            simulation.Won += () => Finished("restored");
            simulation.Stranded += () => Finished("noFish");
            simulation.ChomperChanged += OnChomper;
            simulation.EelChanged += OnEel;
            simulation.CrabChanged += OnCrab;
        }

        TankState State => simulation.State;
        int Seconds => Mathf.RoundToInt(State.playTime);

        // Called every frame while the tank is running. Starts a stretch of play, or drops it when sharing stops.
        public void Playing()
        {
            bool sharing = telemetry.Choice == ShareChoice.Yes;
            if (Recording == sharing) return;
            Recording = sharing;
            if (!sharing) return;
            meals = coins = bought = grown = lost = saved = faded = wasted = treasuresMissed = hits = misses = stolen = 0;
            earned = State.earned;
            koroPickups = State.koroPickups;
            treasures = State.treasures;
            began = State.playTime;
            for (int i = 0; i < Enemies; i++) arrived[i] = began;
            telemetry.Record("tankStarted", (Tank, tank), (TankSeconds, Seconds), (FishCount, State.fish.Count),
                ("goalsDone", simulation.DoneCount), (Balance, State.balance));
        }

        // The stretch is over: the app was hidden or closed, or the player went to another screen.
        public void Leave(string reason)
        {
            if (!Recording) return;
            Recording = false;
            if (telemetry.Choice != ShareChoice.Yes) return;
            telemetry.Record("tankLeft", (Tank, tank), (TankSeconds, Seconds), ("reason", reason),
                ("playSeconds", Mathf.RoundToInt(State.playTime - began)), ("meals", meals), ("coins", coins),
                ("fishBought", bought), ("fishGrown", grown), ("fishLost", lost),
                (FishCount, State.fish.Count), ("goalsDone", simulation.DoneCount), (Balance, State.balance),
                ("coinsEarned", State.earned - earned), ("coinsMissed", faded), ("koroCoins", State.koroPickups - koroPickups),
                ("foodWasted", wasted), ("treasures", State.treasures - treasures), ("treasuresMissed", treasuresMissed),
                ("fishSaved", saved), ("hungryFish", HungryFish()), (EnemyName, EnemyHere()));
            telemetry.Flush();
        }

        public void BoughtGoldie()
        {
            bought++;
            Record("goldieBought", (FishCount, State.fish.Count), (Balance, State.balance));
        }

        // A helper, at level 1, or an upgrade at its new level. Unity keeps the name "item" for itself and rejects text in it.
        public void Bought(string item, int level) => Record("itemBought", ("boughtItem", item), ("level", level),
            (Balance, State.balance));

        void OnMissionCompleted(int index) => Record("goalCompleted", ("goal", index + 1), ("goalsDone", simulation.DoneCount),
            (FishCount, State.fish.Count), (Balance, State.balance));

        void Lost(string cause, Goldie fish)
        {
            lost++;
            Record("goldieLost", ("reason", cause), (FishCount, State.fish.Count), ("fishStage", fish.stage + 1),
                (Balance, State.balance), (EnemyName, EnemyHere()));
        }

        void Finished(string result) => Record("tankFinished", ("result", result));

        void OnChomper(ChomperPhase phase)
        {
            if (phase == ChomperPhase.Warning) Arrived(0);
            else if (phase == ChomperPhase.Retreating) Left(0, Chomper, simulation.Chomper.health <= 0);
        }

        void OnEel(EelPhase from, EelPhase to)
        {
            if (to == EelPhase.Approaching) Arrived(1);
            else if (to == EelPhase.Leaving) Left(1, Eelshade, simulation.Eel.health <= 0);
        }

        void OnCrab(CrabPhase from, CrabPhase to)
        {
            if (to == CrabPhase.Approaching) Arrived(2);
            else if (to == CrabPhase.Leaving) Left(2, Reefcrab, simulation.Crab.beaten);
        }

        void Arrived(int enemy)
        {
            arrived[enemy] = State.playTime;
            hits = misses = stolen = 0;
        }

        void Left(int enemy, string name, bool beaten) => Record("enemyVisit", (EnemyName, name), ("beaten", beaten),
            ("visitSeconds", Mathf.RoundToInt(State.playTime - arrived[enemy])), ("hits", hits), ("misses", misses),
            ("coinsStolen", stolen), ("blooOwned", State.bloo));

        // The enemy in the tank, not counting one on its way out.
        string EnemyHere() =>
            simulation.Chomper.Phase == ChomperPhase.Warning || simulation.Chomper.Phase == ChomperPhase.Active ? Chomper :
            simulation.Eel.Phase == EelPhase.Approaching || simulation.Eel.Phase == EelPhase.Coiled ? Eelshade :
            simulation.Crab.Phase == CrabPhase.Approaching || simulation.Crab.Phase == CrabPhase.Gripping ? Reefcrab : NoEnemy;

        int HungryFish()
        {
            int hungry = 0;
            foreach (var f in State.fish) if (f.Hungry) hungry++;
            return hungry;
        }

        void Record(string name, params (string key, object value)[] values)
        {
            if (!Recording || telemetry.Choice != ShareChoice.Yes) return;
            var all = new (string, object)[values.Length + 2];
            all[0] = (Tank, tank);
            all[1] = (TankSeconds, Seconds);
            values.CopyTo(all, 2);
            telemetry.Record(name, all);
        }
    }
}
