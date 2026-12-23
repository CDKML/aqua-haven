using UnityEngine;

namespace AquaHaven
{
    // The leaderboard (#300) is offered on the start screen and the win screen, to players who said they are 16 or over:
    // the same limit as for play data (#216).
    public sealed partial class CoveGame
    {
        const float BoardLook = .5f;
        public static IBoards Boards;
        float boardLookIn;

        public Leaderboard Leaderboard { get; private set; }
        public bool OffersLeaderboard => Leaderboard.Available && Telemetry != null && Telemetry.Age == AgeAnswer.SixteenOrOver;

        void OpenLeaderboard()
        {
            if (store != null) Boards ??= new PlayBoards();
            Leaderboard = new Leaderboard(Boards, Best, store != null);
            if (OffersLeaderboard) Leaderboard.Resume();
        }

        void LookAtLeaderboard()
        {
            if ((boardLookIn -= Time.unscaledDeltaTime) > 0 || !OffersLeaderboard) return;
            boardLookIn = BoardLook;
            bool joined = Leaderboard.Joined;
            Leaderboard.Look();
            if (Leaderboard.Joined != joined && hud.LeaderboardShowing) hud.ShowLeaderboard(true);
            hud.DrawLeaderboard();
        }

        public void JoinLeaderboard()
        {
            sound.Click();
            Leaderboard.Show();
            hud.DrawLeaderboard();
        }

        public void LeaveLeaderboard()
        {
            sound.Click();
            Leaderboard.Leave();
            hud.ShowLeaderboard(false);
        }
    }
}
