using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;
using Unity.Services.Authentication;
using UnityEngine;
using UnityEngine.TestTools;

namespace AquaHaven.Tests
{
    // Talks to Unity's real service and its test table (#324), so it runs only when asked for by name. It joins as a new player,
    // who is deleted afterwards; the score stays in the test table without a name.
    public sealed class RealLeaderboard
    {
        // The editor counts as a test build, but the game never offers the table there.
        sealed class InEditor : IScoreboard
        {
            readonly UnityScoreboard real = new UnityScoreboard();
            public bool Available => true;
            public Task<string> Join() => real.Join();
            public Task Rename(string name) => real.Rename(name);
            public Task Send(long score) => real.Send(score);
            public Task<List<ScoreRow>> Top(int count) => real.Top(count);
            public Task<ScoreRow?> Mine() => real.Mine();
        }

        static IEnumerator Until(Func<bool> done, string what)
        {
            for (float end = Time.realtimeSinceStartup + 30; !done(); )
            {
                if (Time.realtimeSinceStartup > end) Assert.Fail("Took too long: " + what);
                yield return null;
            }
        }

        [UnityTest, Explicit] public IEnumerator JoinsScoresRenamesAndLeaves()
        {
            Assert.True(Debug.isDebugBuild, "only the test table");
            var service = new InEditor();
            var points = new PlayerPoints(new BestTimes(false), false);
            var board = new Leaderboard(service, points, false);

            Assert.True(board.Join("Reef Tester"));
            yield return Until(() => !board.Busy, "joining");
            Assert.False(board.Problem, "joins");
            Assert.True(board.Joined);
            Assert.IsNotEmpty(board.Id);
            Assert.IsNull(board.Mine, "no score yet");

            points.Finished(GameMode.Adventure, 2);
            board.Open();
            yield return Until(() => !board.Busy, "sending the score");
            Assert.False(board.Problem, "sends the score");
            Assert.AreEqual(2000, board.Mine.Value.Score);
            Assert.GreaterOrEqual(board.Mine.Value.Rank, 1);
            Assert.AreEqual("Reef Tester", PlayerNames.FromService(board.Mine.Value.Name));
            Debug.Log($"Real leaderboard: place {board.Mine.Value.Rank}, {board.Rows.Count} rows, name {board.Mine.Value.Name}");

            Assert.True(board.Rename("Coral King"));
            yield return Until(() => !board.Busy, "renaming");
            Assert.False(board.Problem, "renames");
            Assert.AreEqual("Coral King", PlayerNames.FromService(board.Mine.Value.Name), "the table shows the new name");

            board.Leave();
            Task<ScoreRow?> left = null;
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForSecondsRealtime(1);
                left = service.Mine();
                yield return Until(() => left.IsCompleted, "looking after leaving");
                if (PlayerNames.FromService(left.Result.Value.Name) == "") break;
            }
            Assert.IsEmpty(PlayerNames.FromService(left.Result.Value.Name), "leaving takes the name away");

            var delete = AuthenticationService.Instance.DeleteAccountAsync();
            yield return Until(() => delete.IsCompleted, "deleting the test player");
            Assert.IsNull(delete.Exception);
        }
    }
}