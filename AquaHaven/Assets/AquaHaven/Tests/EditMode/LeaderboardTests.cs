using System.Collections.Generic;
using NUnit.Framework;

namespace AquaHaven.Tests
{
    public sealed class FakeBoards : IBoards
    {
        public readonly List<(GameMode mode, long time)> sent = new List<(GameMode, long)>();
        readonly Dictionary<GameMode, long> accepted = new Dictionary<GameMode, long>();
        public int asked, quiet, opened;
        public bool online = true;
        public bool Available { get; set; } = true;
        public BoardStatus Status { get; set; }
        public void Join(bool ask)
        {
            if (ask) asked++;
            else quiet++;
            Status = BoardStatus.Joining;
        }
        public void Send(GameMode mode, long milliseconds)
        {
            sent.Add((mode, milliseconds));
            if (online) accepted[mode] = milliseconds;
        }
        public long Accepted(GameMode mode) => accepted.TryGetValue(mode, out long time) ? time : 0;
        public void Open() => opened++;
    }

    // The leaderboard's rules (#300), without Google.
    public sealed class LeaderboardTests
    {
        FakeBoards boards;
        BestTimes best;
        Leaderboard board;

        [SetUp] public void Make()
        {
            boards = new FakeBoards();
            best = new BestTimes(false);
            board = new Leaderboard(boards, best, false);
        }

        void Join()
        {
            board.Show();
            boards.Status = BoardStatus.Ready;
            board.Look();
        }

        [Test] public void NothingRunsBeforeThePlayerJoins()
        {
            best.Record(GameMode.Adventure, 2400);
            board.Resume();
            board.Look();
            boards.Status = BoardStatus.Ready;
            board.Look();
            Assert.Zero(boards.asked + boards.quiet + boards.opened + boards.sent.Count);
        }

        [Test] public void JoiningSendsTheBestTimesOnceAndOpensTheBoards()
        {
            best.Record(GameMode.Adventure, 2400.5f);
            best.Record(GameMode.Cove, 100);
            board.Show();
            Assert.True(board.Waiting);
            board.Look();
            Assert.False(board.Joined, "Google has not answered yet");
            boards.Status = BoardStatus.Ready;
            board.Look();
            Assert.True(board.Joined);
            Assert.AreEqual(1, boards.opened);
            board.Look();
            board.Look();
            CollectionAssert.AreEqual(new[] { (GameMode.Adventure, 2400500L) }, boards.sent, "in milliseconds, without the relaxed Cove");
            best.Record(GameMode.Adventure, 2000);
            board.Look();
            Assert.AreEqual((GameMode.Adventure, 2000000L), boards.sent[1], "a better time follows by itself");
        }

        [Test] public void ARefusalJoinsNothingAndCanBeTriedAgain()
        {
            best.Record(GameMode.Forest, 900);
            board.Show();
            boards.Status = BoardStatus.Failed;
            board.Look();
            Assert.False(board.Joined || board.Waiting);
            Assert.True(board.Problem);
            Assert.Zero(boards.sent.Count + boards.opened);
            Join();
            Assert.True(board.Joined);
            Assert.False(board.Problem);
        }

        [Test] public void WithoutAConnectionATimeIsTriedOncePerRun()
        {
            boards.online = false;
            best.Record(GameMode.Kingdom, 1800);
            Join();
            for (int i = 0; i < 20; i++) board.Look();
            Assert.AreEqual(1, boards.sent.Count);
        }

        [Test] public void NothingIsSentAfterLeaving()
        {
            Join();
            board.Leave();
            best.Record(GameMode.Adventure, 2400);
            board.Look();
            Assert.Zero(boards.sent.Count);
            Join();
            Assert.AreEqual(1, boards.sent.Count, "joining again sends it");
        }

        [Test] public void LeavingWhileJoiningCancelsIt()
        {
            board.Show();
            board.Leave();
            boards.Status = BoardStatus.Ready;
            board.Look();
            Assert.False(board.Joined);
            Assert.Zero(boards.opened);
        }

        [Test] public void WithoutTheServiceNothingHappens()
        {
            boards.Available = false;
            board.Show();
            Assert.False(board.Waiting);
            Assert.Zero(boards.asked);
            Assert.False(new Leaderboard(null, best, false).Available);
        }
    }
}
