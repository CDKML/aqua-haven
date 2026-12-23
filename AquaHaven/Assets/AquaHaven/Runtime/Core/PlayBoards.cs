using UnityEngine;

namespace AquaHaven
{
    // Google Play Games (#300), through Plugins/Android/PlayBoards.java. Not there in the Editor, nor while the ids below
    // are empty: then the build leaves Google's library out as well (PlayGamesLibrary.cs).
    public sealed class PlayBoards : IBoards
    {
        // From Play Console: Grow users > Play Games Services. Every installed copy contains them, so they are no secret.
        public static readonly string ProjectId = "320963480526", CoveBoard = "CgkIzpeo16sJEAIQAA",
            ForestBoard = "CgkIzpeo16sJEAIQAQ", KingdomBoard = "CgkIzpeo16sJEAIQAg";

        public static bool SetUp => ProjectId != "" && CoveBoard != "" && ForestBoard != "" && KingdomBoard != "";

        static string Board(GameMode mode) => mode switch
        {
            GameMode.Adventure => CoveBoard,
            GameMode.Forest => ForestBoard,
            GameMode.Kingdom => KingdomBoard,
            _ => "",
        };

#if UNITY_ANDROID && !UNITY_EDITOR
        const string Bridge = "com.cdkgames.aquahaven.PlayBoards";
        bool broken;

        public bool Available => SetUp && !broken;
        public BoardStatus Status => (BoardStatus)Ask<int>("status", (int)BoardStatus.Failed);
        public void Join(bool ask) => Tell("join", ask);
        public void Send(GameMode mode, long milliseconds) => Tell("send", Board(mode), milliseconds);
        public long Accepted(GameMode mode) => Ask<long>("accepted", 0, Board(mode));
        public void Open() => Tell("open");

        T Ask<T>(string what, T otherwise, params object[] values)
        {
            if (!Available) return otherwise;
            try
            {
                using var play = new AndroidJavaClass(Bridge);
                return play.CallStatic<T>(what, values);
            }
            catch (System.Exception e)
            {
                Fail(e);
                return otherwise;
            }
        }

        void Tell(string what, params object[] values)
        {
            if (!Available) return;
            try
            {
                using var player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = player.GetStatic<AndroidJavaObject>("currentActivity");
                using var play = new AndroidJavaClass(Bridge);
                var all = new object[values.Length + 1];
                all[0] = activity;
                values.CopyTo(all, 1);
                play.CallStatic(what, all);
            }
            catch (System.Exception e) { Fail(e); }
        }

        void Fail(System.Exception e)
        {
            Debug.LogWarning("Leaderboard unavailable: " + e.Message);
            broken = true;
        }
#else
        public bool Available => false;
        public BoardStatus Status => BoardStatus.Idle;
        public void Join(bool ask) { }
        public void Send(GameMode mode, long milliseconds) { }
        public long Accepted(GameMode mode) => 0;
        public void Open() { }
#endif
    }
}
