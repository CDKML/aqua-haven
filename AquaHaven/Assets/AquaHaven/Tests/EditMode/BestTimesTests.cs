using NUnit.Framework;

namespace AquaHaven.Tests
{
    // Best times (#300).
    public sealed class BestTimesTests
    {
        [Test] public void OnlyAFasterVictoryIsABestTime()
        {
            var times = new BestTimes(false);
            Assert.Zero(times.Of(GameMode.Adventure));
            Assert.True(times.Record(GameMode.Adventure, 2400), "the first one counts");
            Assert.False(times.Record(GameMode.Adventure, 2400), "the same win shown again");
            Assert.False(times.Record(GameMode.Adventure, 3000));
            Assert.AreEqual(2400, times.Of(GameMode.Adventure));
            Assert.True(times.Record(GameMode.Adventure, 2100));
            Assert.AreEqual(2100, times.Of(GameMode.Adventure));
        }

        [Test] public void EachAquariumHasItsOwn()
        {
            var times = new BestTimes(false);
            times.Record(GameMode.Forest, 900);
            Assert.Zero(times.Of(GameMode.Adventure));
            Assert.True(times.Record(GameMode.Kingdom, 1800));
            Assert.AreEqual(900, times.Of(GameMode.Forest));
        }

        [TestCase(0)]
        [TestCase(-5)]
        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void ImpossibleTimesAreIgnored(float seconds) => Assert.False(new BestTimes(false).Record(GameMode.Cove, seconds));
    }
}
