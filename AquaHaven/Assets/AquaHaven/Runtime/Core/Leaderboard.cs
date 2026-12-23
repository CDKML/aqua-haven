using UnityEngine;

namespace AquaHaven
{
    // PlayBoards.java uses the same numbers.
    public enum BoardStatus { Idle, Joining, Ready, Failed }

    // An online service with one board of best times per Adventure aquarium (#300). Tests use their own.
    public interface IBoards
    {
        // False where there is no such service, and until its boards are set up.
        bool Available { get; }
        BoardStatus Status { get; }
        // ask: the player is waiting for it, so the service may show its own sign-in.
        void Join(bool ask);
        void Send(GameMode mode, long milliseconds);
        // The last time the service took for this aquarium in this run, or 0.
        long Accepted(GameMode mode);
        void Open();
    }

    // The player's place in it. Nothing of the service runs until the player joins, and nothing is sent after leaving.
    public sealed class Leaderboard
    {
        const string JoinedKey = "AquaHaven.Boards.Joined", SentKey = "AquaHaven.Boards.Sent.";
        readonly IBoards boards;
        readonly BestTimes best;
        readonly bool remember;
        // The best time the service has, and the last one tried in this run, by GameMode.
        readonly long[] sent = new long[GameModes.Count], tried = new long[GameModes.Count];
        bool opening;

        public bool Available => boards != null && boards.Available;
        public bool Joined { get; private set; }
        public bool Waiting => opening;
        // The last attempt to join or to open the boards failed.
        public bool Problem { get; private set; }

        // Isolated runs (tests) keep it in memory only.
        public Leaderboard(IBoards boards, BestTimes best, bool remember)
        {
            this.boards = boards;
            this.best = best;
            this.remember = remember;
            if (!remember) return;
            Joined = PlayerPrefs.GetInt(JoinedKey) == 1;
            for (int i = 0; i < sent.Length; i++) long.TryParse(PlayerPrefs.GetString(SentKey + i), out sent[i]);
        }

        // At launch, for players who joined earlier: a time earned offline can go out now.
        public void Resume()
        {
            if (Available && Joined && boards.Status == BoardStatus.Idle) boards.Join(false);
        }

        // Joins if needed, then opens the boards.
        public void Show()
        {
            if (!Available || opening) return;
            Problem = false;
            opening = true;
            // Perhaps another profile than last time, so it gets every time again.
            if (!Joined) System.Array.Clear(sent, 0, sent.Length);
            if (!Joined || boards.Status != BoardStatus.Ready) boards.Join(true);
        }

        // The player closed the window; an answer that comes later changes nothing.
        public void Cancel() => opening = Problem = false;

        public void Leave()
        {
            Joined = opening = Problem = false;
            Save();
        }

        // Called now and then, because the service answers in its own time.
        public void Look()
        {
            if (!Available || (!Joined && !opening)) return;
            var status = boards.Status;
            if (opening && status == BoardStatus.Failed)
            {
                opening = false;
                Problem = true;
            }
            if (status != BoardStatus.Ready) return;
            if (opening)
            {
                opening = false;
                Joined = true;
                System.Array.Clear(tried, 0, tried.Length);
                Save();
                boards.Open();
            }
            for (int i = 0; i < sent.Length; i++) Send((GameMode)i);
        }

        void Send(GameMode mode)
        {
            long time = (long)(best.Of(mode) * 1000.0);
            int i = (int)mode;
            if (!mode.IsAdventure() || time <= 0 || time == sent[i]) return;
            if (boards.Accepted(mode) == time)
            {
                sent[i] = time;
                Save();
            }
            // Once per run; without a connection the next launch tries again.
            else if (tried[i] != time)
            {
                tried[i] = time;
                boards.Send(mode, time);
            }
        }

        void Save()
        {
            if (!remember) return;
            PlayerPrefs.SetInt(JoinedKey, Joined ? 1 : 0);
            for (int i = 0; i < sent.Length; i++) PlayerPrefs.SetString(SentKey + i, sent[i].ToString());
            PlayerPrefs.Save();
        }
    }
}
