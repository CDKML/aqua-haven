using UnityEngine;

namespace AquaHaven
{
    // The leaderboard (#324) is offered on the start screen and the win screen, to players who said they are 16 or over:
    // the same limit as for play data (#216).
    public sealed partial class CoveGame
    {
        const float BoardLook = .25f;
        public static IScoreboard Boards;
        float boardLookIn;

        public PlayerPoints Points { get; private set; }
        public Leaderboard Leaderboard { get; private set; }
        public bool OffersLeaderboard => Leaderboard.Available && Telemetry != null && Telemetry.Age == AgeAnswer.SixteenOrOver;

        void OpenLeaderboard()
        {
            if (store != null) Boards ??= new UnityScoreboard();
            Points = new PlayerPoints(Best, store != null);
            Leaderboard = new Leaderboard(Boards, Points, store != null);
            if (OffersLeaderboard) Leaderboard.Resume();
        }

        void CountRound()
        {
            if (Practicing || Simulation.State.hurried) return;
            Points.Finished(Simulation.Mode, Simulation.State.round + 1);
            if (OffersLeaderboard) Leaderboard.ScoreMayHaveGrown();
        }

        void LookAtLeaderboard()
        {
            hud.LiftForKeyboard(Time.unscaledDeltaTime);
            if ((boardLookIn -= Time.unscaledDeltaTime) > 0) return;
            boardLookIn = BoardLook;
            hud.DrawLeaderboard();
        }

        public void LeaveLeaderboard()
        {
            Leaderboard.Leave();
            hud.ShowLeaderboard(false);
        }
    }
}
