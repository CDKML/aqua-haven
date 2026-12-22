using UnityEngine;

namespace AquaHaven
{
    // Turns one tank's play into a few events (#216), listed in Documentation/TELEMETRY.md. Frequent things such as
    // meals and coins are only counted, and sent as totals when a stretch of play ends. Counting starts when the player
    // shares, so nothing from before a yes is ever included. It only listens: it never changes the simulation.
    public sealed class PlayMetrics
    {
        // Parameter names, as defined in the Unity Dashboard.
        const string Tank = "tank", TankSeconds = "tankSeconds";
        const int Enemies = 3;
        readonly ITelemetry telemetry;
        readonly AquariumSimulation simulation;
        readonly string tank;
        readonly float[] arrived = new float[Enemies];
        int meals, coins, bought, grown, lost;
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
            simulation.Starved += _ => Lost("starved");
            simulation.Crushed += _ => Lost("crushed");
            simulation.MissionCompleted += OnMissionCompleted;
            simulation.Won += () => Finished("restored");
            simulation.Stranded += () => Finished("noFish");
            simulation.ChomperChanged += OnChomper;
            simulation.EelChanged += OnEel;
            simulation.CrabChanged += OnCrab;
        }

        int Seconds => Mathf.RoundToInt(simulation.State.playTime);

        // Called every frame while the tank is running. Starts a stretch of play, or drops it when sharing stops.
        public void Playing()
        {
            bool sharing = telemetry.Choice == ShareChoice.Yes;
            if (Recording == sharing) return;
            Recording = sharing;
            if (!sharing) return;
            meals = coins = bought = grown = lost = 0;
            began = simulation.State.playTime;
            for (int i = 0; i < Enemies; i++) arrived[i] = began;
            telemetry.Record("tankStarted", (Tank, tank), (TankSeconds, Seconds), ("fishCount", simulation.State.fish.Count),
                ("goalsDone", simulation.DoneCount));
        }

        // The stretch is over: the app was hidden or closed, or the player went to another screen.
        public void Leave(string reason)
        {
            if (!Recording) return;
            Recording = false;
            if (telemetry.Choice != ShareChoice.Yes) return;
            telemetry.Record("tankLeft", (Tank, tank), (TankSeconds, Seconds), ("reason", reason),
                ("playSeconds", Mathf.RoundToInt(simulation.State.playTime - began)), ("meals", meals), ("coins", coins),
                ("fishBought", bought), ("fishGrown", grown), ("fishLost", lost),
                ("fishCount", simulation.State.fish.Count), ("goalsDone", simulation.DoneCount));
            telemetry.Flush();
        }

        public void BoughtGoldie() => bought++;

        // A helper, at level 1, or an upgrade at its new level.
        public void Bought(string item, int level) => Record("itemBought", ("item", item), ("level", level));

        void OnMissionCompleted(int index) => Record("goalCompleted", ("goal", index + 1), ("goalsDone", simulation.DoneCount));

        void Lost(string cause)
        {
            lost++;
            Record("goldieLost", ("reason", cause), ("fishCount", simulation.State.fish.Count));
        }

        void Finished(string result) => Record("tankFinished", ("result", result));

        void OnChomper(ChomperPhase phase)
        {
            if (phase == ChomperPhase.Warning) Arrived(0);
            else if (phase == ChomperPhase.Retreating) Left(0, "Chomper", simulation.Chomper.health <= 0);
        }

        void OnEel(EelPhase from, EelPhase to)
        {
            if (to == EelPhase.Approaching) Arrived(1);
            else if (to == EelPhase.Leaving) Left(1, "Eelshade", simulation.Eel.health <= 0);
        }

        void OnCrab(CrabPhase from, CrabPhase to)
        {
            if (to == CrabPhase.Approaching) Arrived(2);
            else if (to == CrabPhase.Leaving) Left(2, "Reefcrab", simulation.Crab.beaten);
        }

        void Arrived(int enemy) => arrived[enemy] = simulation.State.playTime;

        void Left(int enemy, string name, bool beaten) => Record("enemyVisit", ("enemy", name), ("beaten", beaten),
            ("visitSeconds", Mathf.RoundToInt(simulation.State.playTime - arrived[enemy])));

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
