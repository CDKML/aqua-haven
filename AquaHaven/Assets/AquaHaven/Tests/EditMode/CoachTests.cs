using NUnit.Framework;

namespace AquaHaven.Tests
{
    // Issue #35: first-time players are shown each purchase once, when they can first afford it.
    public sealed class CoachTests
    {
        const int Capacity = 30, Price = 75, LumiPrice = 200, KoroPrice = 150;

        static CoachTarget Next(int fish, int balance, bool unlocked = false, bool lumi = false, bool koro = false) =>
            Coach.Next(fish, Capacity, balance, Price, unlocked, lumi, LumiPrice, koro, KoroPrice);

        [Test] public void SecondGoldieIsPointedOutOnceAffordable()
        {
            Assert.AreEqual(CoachTarget.None, Next(1, Price - 1));
            Assert.AreEqual(CoachTarget.Goldie, Next(1, Price));
            Assert.AreEqual(CoachTarget.None, Next(2, 1000), "never again after the first purchase");
        }

        [Test] public void FullTankNeverPointsAtGoldie() =>
            Assert.AreEqual(CoachTarget.None, Coach.Next(1, 1, 1000, Price, false, false, LumiPrice, false, KoroPrice));

        [Test] public void HelpersFollowInOrderWhenUnlockedAndAffordable()
        {
            Assert.AreEqual(CoachTarget.None, Next(3, 1000), "locked helpers are not shown");
            Assert.AreEqual(CoachTarget.None, Next(3, LumiPrice - 1, unlocked: true));
            Assert.AreEqual(CoachTarget.Lumi, Next(3, LumiPrice, unlocked: true));
            Assert.AreEqual(CoachTarget.None, Next(3, KoroPrice - 1, unlocked: true, lumi: true));
            Assert.AreEqual(CoachTarget.Koro, Next(3, KoroPrice, unlocked: true, lumi: true));
            Assert.AreEqual(CoachTarget.None, Next(3, 1000, unlocked: true, lumi: true, koro: true));
        }

        // #46: Bloo, offered once Chomper has shown up, is pointed out after the other helpers.
        [Test] public void BlooIsPointedOutOnceUnlockedAndAffordable()
        {
            const int BlooPrice = 300;
            CoachTarget Bloo(int balance, bool unlocked, bool bought = false) =>
                Coach.Next(3, Capacity, balance, Price, true, true, LumiPrice, true, KoroPrice, true, unlocked, bought, BlooPrice);
            Assert.AreEqual(CoachTarget.None, Bloo(1000, false), "not before Chomper has appeared");
            Assert.AreEqual(CoachTarget.None, Bloo(BlooPrice - 1, true));
            Assert.AreEqual(CoachTarget.Bloo, Bloo(BlooPrice, true));
            Assert.AreEqual(CoachTarget.None, Bloo(1000, true, bought: true), "never again once bought");
            Assert.AreEqual(CoachTarget.Lumi, Coach.Next(3, Capacity, 1000, Price, true, false, LumiPrice, false, KoroPrice,
                true, true, false, BlooPrice), "earlier helpers come first");
        }
        [Test] public void KoroWaitsForLumi() =>
            Assert.AreEqual(CoachTarget.None, Next(3, KoroPrice, unlocked: true), "Lumi first, even if only Koro is affordable");

        [Test] public void EveryTargetHasAHint()
        {
            Assert.IsNull(Coach.Hint(CoachTarget.None));
            foreach (var t in new[] { CoachTarget.Goldie, CoachTarget.Lumi, CoachTarget.Koro, CoachTarget.Bloo })
                Assert.IsNotEmpty(Coach.Hint(t));
        }

        [Test] public void PulseStaysInRangeAndHoldsStillUnderReducedMotion()
        {
            for (float t = 0; t < 3; t += .05f)
            {
                float p = Coach.Pulse(t, .08f, false);
                Assert.That(p, Is.InRange(0f, .08f));
                Assert.AreEqual(0, Coach.Pulse(t, .08f, true));
            }
        }
    }
}
