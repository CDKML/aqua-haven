using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;

namespace AquaHaven.Tests
{
    public sealed class FakeScoreboard : IScoreboard
    {
        public readonly List<long> sent = new List<long>();
        public readonly List<string> names = new List<string>();
        public int joins, reads;
        public bool online = true;
        // Set to keep the player waiting for the sign-in.
        public TaskCompletionSource<string> wait;
        public bool Available { get; set; } = true;
        public Task<string> Join()
        {
            joins++;
            return wait != null ? wait.Task : online ? Task.FromResult("me") : Task.FromException<string>(new Exception("offline"));
        }
        public Task Rename(string name) { names.Add(name); return Task.CompletedTask; }
        public Task Send(long score) { sent.Add(score); return Task.CompletedTask; }
        public Task<List<ScoreRow>> Top(int count)
        {
            reads++;
            return Task.FromResult(new List<ScoreRow> { new ScoreRow(1, "a", "Reef_Fan#12345", 9000), new ScoreRow(2, "b", "Sh1t#777", 10) });
        }
        public Task<ScoreRow?> Mine() => Task.FromResult<ScoreRow?>(sent.Count == 0 ? (ScoreRow?)null : new ScoreRow(3, "me", "Player#1", sent[sent.Count - 1]));
    }

    // The leaderboard's rules (#324), without Unity's service.
    public sealed class LeaderboardTests
    {
        FakeScoreboard service;
        BestTimes best;
        PlayerPoints points;
        Leaderboard board;

        [SetUp] public void Make()
        {
            service = new FakeScoreboard();
            best = new BestTimes(false);
            points = new PlayerPoints(best, false);
            board = new Leaderboard(service, points, false);
        }

        [Test] public void NothingRunsBeforeThePlayerJoins()
        {
            points.Finished(GameMode.Adventure, 2);
            board.Resume();
            board.Open();
            board.ScoreMayHaveGrown();
            Assert.Zero(service.joins + service.sent.Count + service.names.Count + service.reads);
        }

        [Test] public void JoiningSendsNameAndScoreAndReadsTheTable()
        {
            points.Finished(GameMode.Adventure, 2);
            Assert.True(board.Join("  Coral   King "));
            Assert.True(board.Joined);
            Assert.AreEqual("Coral King", board.Name);
            CollectionAssert.AreEqual(new[] { "Coral_King" }, service.names, "the service takes no spaces");
            CollectionAssert.AreEqual(new[] { 2000L }, service.sent);
            Assert.AreEqual(2, board.Rows.Count);
            Assert.AreEqual(3, board.Mine.Value.Rank);
            board.Open();
            Assert.AreEqual(1, service.sent.Count, "the same score goes out once");
            points.Finished(GameMode.Forest, 1);
            board.ScoreMayHaveGrown();
            Assert.AreEqual(3000, service.sent[1]);
        }

        [Test] public void ANameIsOptionalAndCanChange()
        {
            Assert.True(board.Join(""));
            Assert.AreEqual(PlayerNames.Nobody, service.names[0]);
            Assert.False(board.Rename("ab"));
            Assert.False(board.Rename("puta madre"));
            Assert.True(board.Rename("Nemo"));
            Assert.AreEqual("Nemo", service.names[1]);
            Assert.AreEqual(2, service.names.Count);
        }

        [Test] public void WithoutAConnectionNobodyJoinsAndItCanBeTriedAgain()
        {
            service.online = false;
            points.Finished(GameMode.Adventure, 1);
            Assert.True(board.Join("Nemo"));
            Assert.False(board.Joined || board.Busy);
            Assert.True(board.Problem);
            service.online = true;
            Assert.True(board.Join("Nemo"));
            Assert.True(board.Joined);
            Assert.False(board.Problem);
        }

        [Test] public void LeavingTakesTheNameAwayAndSendsNothingMore()
        {
            points.Finished(GameMode.Adventure, 1);
            board.Join("Nemo");
            board.Leave();
            Assert.False(board.Joined);
            Assert.AreEqual(PlayerNames.Nobody, service.names[1]);
            points.Finished(GameMode.Adventure, 5);
            board.ScoreMayHaveGrown();
            board.Open();
            Assert.AreEqual(1, service.sent.Count);
            Assert.Zero(board.Rows.Count);
        }

        [Test] public void LeavingWhileJoiningCancelsIt()
        {
            points.Finished(GameMode.Adventure, 1);
            service.wait = new TaskCompletionSource<string>();
            board.Join("Nemo");
            Assert.True(board.Busy);
            board.Leave();
            service.wait.SetResult("me");
            Assert.False(board.Joined || board.Busy);
            Assert.Zero(service.sent.Count);
            CollectionAssert.DoesNotContain(service.names, "Nemo");
        }

        [Test] public void OtherNamesAreCheckedAndCanBeHidden()
        {
            board.Join("");
            Assert.AreEqual("Reef Fan", board.NameOf(board.Rows[0]));
            Assert.AreEqual("", board.NameOf(board.Rows[1]), "never shown, wherever it came from");
            board.Hide("a");
            Assert.AreEqual("", board.NameOf(board.Rows[0]));
        }

        [Test] public void WithoutTheServiceNothingHappens()
        {
            service.Available = false;
            Assert.False(board.Join("Nemo"));
            Assert.Zero(service.joins);
            Assert.False(new Leaderboard(null, points, false).Available);
        }

        [TestCase("Nemo", true)] [TestCase("Reef Fan 7", true)] [TestCase("Señor Pez", true)] [TestCase("Bass Player", true)] [TestCase("Class-A", true)]
        [TestCase("ab", false)] [TestCase("a name that is too long", false)] [TestCase("<b>Nemo", false)] [TestCase("F u c k", false)]
        [TestCase("5h1t", false)] [TestCase("Cabrón", false)] [TestCase("big ass", false)]
        public void NamesOthersCanRead(string name, bool fine) => Assert.AreEqual(fine, PlayerNames.Suitable(name));

        [Test] public void TheScoreGrowsWithRoundsAndSpeed()
        {
            Assert.Zero(points.Total);
            best.Record(GameMode.Adventure, 600);
            Assert.AreEqual(1500, points.Total, "a best time from an older version counts as a round");
            points.Finished(GameMode.Adventure, 3);
            points.Finished(GameMode.Adventure, 2);
            Assert.AreEqual(3500, points.Total, "it never goes down");
            best.Record(GameMode.Adventure, 300);
            Assert.AreEqual(3667, points.Total);
            points.Finished(GameMode.Kingdom, 1);
            points.Finished(GameMode.Cove, 1);
            Assert.AreEqual(4667, points.Total, "the relaxed Cove has no rounds");
        }
    }
}
