using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace AquaHaven
{
    public readonly struct ScoreRow
    {
        public readonly int Rank;
        public readonly string Id, Name;
        public readonly long Score;

        public ScoreRow(int rank, string id, string name, long score)
        {
            Rank = rank;
            Id = id;
            Name = name;
            Score = score;
        }
    }

    // The online table of scores (#324). Tests use their own. Every call may fail, for example without a connection.
    public interface IScoreboard
    {
        // False where there is no such service, and until its table is set up.
        bool Available { get; }
        // Signs in without an account of any kind; the answer is the player's id.
        Task<string> Join();
        Task Rename(string name);
        Task Send(long score);
        Task<List<ScoreRow>> Top(int count);
        // Null while the player has no score.
        Task<ScoreRow?> Mine();
    }

    // The player's place in it. Nothing of the service runs until the player joins, and nothing is sent after leaving,
    // except to take the name away.
    public sealed class Leaderboard
    {
        public const int Shown = 50;
        const string JoinedKey = "AquaHaven.Scores.Joined", NameKey = "AquaHaven.Scores.Name", SentKey = "AquaHaven.Scores.Sent",
            NamedKey = "AquaHaven.Scores.Named", HiddenKey = "AquaHaven.Scores.Hidden", LeavingKey = "AquaHaven.Scores.Leaving";
        readonly IScoreboard board;
        readonly PlayerPoints points;
        readonly bool remember;
        readonly List<string> hidden = new List<string>();
        long sent;
        // Whether the service has the current name, and whether it still has one it should forget.
        bool named, leaving;
        // Raised by leaving, so an answer that comes later changes nothing.
        int turn;

        public bool Available => board != null && board.Available;
        public bool Joined { get; private set; }
        public bool Busy { get; private set; }
        // The last attempt failed.
        public bool Problem { get; private set; }
        // Empty for a player who gave none.
        public string Name { get; private set; } = "";
        public string Id { get; private set; } = "";
        public IReadOnlyList<ScoreRow> Rows { get; private set; } = new List<ScoreRow>();
        public ScoreRow? Mine { get; private set; }

        // Isolated runs (tests) keep it in memory only.
        public Leaderboard(IScoreboard board, PlayerPoints points, bool remember)
        {
            this.board = board;
            this.points = points;
            this.remember = remember;
            if (!remember) return;
            Joined = PlayerPrefs.GetInt(JoinedKey) == 1;
            leaving = PlayerPrefs.GetInt(LeavingKey) == 1;
            named = PlayerPrefs.GetInt(NamedKey) == 1;
            Name = PlayerPrefs.GetString(NameKey);
            long.TryParse(PlayerPrefs.GetString(SentKey), out sent);
            foreach (string id in PlayerPrefs.GetString(HiddenKey).Split(',')) if (id != "") hidden.Add(id);
        }

        // At launch: a score or a name that could not go out earlier can go now.
        public void Resume()
        {
            if (!Available) return;
            if (leaving) Forget();
            else if (Joined && (!named || points.Total > sent)) Refresh(false);
        }

        // An empty name is fine; an unsuitable one is refused.
        public bool Join(string typed)
        {
            string name = PlayerNames.Tidy(typed);
            if (!Available || Joined || Busy || !Accepts(name)) return false;
            Name = name;
            named = false;
            // Perhaps another player id than last time.
            sent = 0;
            Refresh(true);
            return true;
        }

        public bool Rename(string typed)
        {
            string name = PlayerNames.Tidy(typed);
            if (!Joined || Busy || !Accepts(name)) return false;
            if (name != Name)
            {
                Name = name;
                named = false;
                Save();
            }
            Refresh(true);
            return true;
        }

        static bool Accepts(string name) => name == "" || PlayerNames.Suitable(name);

        // After a finished round.
        public void ScoreMayHaveGrown()
        {
            if (Available && Joined && points.Total > sent) Refresh(false);
        }

        public void Open()
        {
            if (Available && Joined) Refresh(true);
        }

        // Signs in, sends what the service does not have yet, and fetches the table when someone looks at it.
        async void Refresh(bool table)
        {
            if (Busy) return;
            Busy = true;
            Problem = false;
            int mine = turn;
            try
            {
                string id = await board.Join();
                if (mine != turn) return;
                Id = id;
                Joined = true;
                leaving = false;
                Save();
                if (!named)
                {
                    await board.Rename(PlayerNames.ToService(Name));
                    if (mine != turn) return;
                    named = true;
                    Save();
                }
                long total = points.Total;
                if (total > sent)
                {
                    await board.Send(total);
                    if (mine != turn) return;
                    sent = total;
                    Save();
                }
                if (!table) return;
                var rows = await board.Top(Shown);
                var own = await board.Mine();
                if (mine != turn) return;
                Rows = rows;
                Mine = own;
            }
            catch (Exception e)
            {
                // Never stops the game. Unity's own errors come as exceptions of several kinds.
                Debug.Log("Leaderboard: " + e.Message);
                if (mine == turn) Problem = true;
            }
            finally
            {
                if (mine == turn) Busy = false;
            }
        }

        public void Leave()
        {
            bool had = Joined || Busy;
            turn++;
            Joined = Busy = Problem = named = false;
            Name = "";
            Rows = new List<ScoreRow>();
            Mine = null;
            leaving = had;
            Save();
            if (had && Available) Forget();
        }

        // Takes the name off the table. Without a connection the next launch tries again.
        async void Forget()
        {
            int mine = turn;
            try
            {
                await board.Join();
                if (mine != turn || Joined) return;
                await board.Rename(PlayerNames.Nobody);
                if (mine != turn || Joined) return;
                leaving = false;
                Save();
            }
            catch (Exception e) { Debug.Log("Leaderboard: " + e.Message); }
        }

        // What to show for a row: empty for a player without a name, and for one this player has hidden.
        public string NameOf(ScoreRow row) => row.Id == Id ? Name : hidden.Contains(row.Id) ? "" : PlayerNames.FromService(row.Name);

        public void Hide(string id)
        {
            if (string.IsNullOrEmpty(id) || hidden.Contains(id)) return;
            hidden.Add(id);
            Save();
        }

        void Save()
        {
            if (!remember) return;
            PlayerPrefs.SetInt(JoinedKey, Joined ? 1 : 0);
            PlayerPrefs.SetInt(LeavingKey, leaving ? 1 : 0);
            PlayerPrefs.SetInt(NamedKey, named ? 1 : 0);
            PlayerPrefs.SetString(NameKey, Name);
            PlayerPrefs.SetString(SentKey, sent.ToString(System.Globalization.CultureInfo.InvariantCulture));
            PlayerPrefs.SetString(HiddenKey, string.Join(",", hidden));
            PlayerPrefs.Save();
        }
    }
}
