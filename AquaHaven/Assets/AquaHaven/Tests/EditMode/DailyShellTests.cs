using System;
using NUnit.Framework;

namespace AquaHaven.Tests
{
    // The daily shell (#254).
    public sealed class DailyShellTests
    {
        [Test] public void OpensOnceADayAndMissedDaysCostNothing()
        {
            var shell = new DailyShell(false);
            Assert.True(shell.Ready(100));
            Assert.AreEqual(DailyShell.Gift, shell.Open(100));
            Assert.AreEqual(0, shell.Shown);
            Assert.False(shell.Ready(100));
            Assert.AreEqual(0, shell.Open(100), "one a day");
            Assert.AreEqual(DailyShell.Gift, shell.Open(130), "a month later it carries on");
            Assert.AreEqual(2, shell.Found);
            Assert.AreEqual(1, shell.Shown, "the new keepsake is on show");
            Assert.AreEqual(2 * DailyShell.Gift, shell.TakeCoins());
            Assert.AreEqual(0, shell.TakeCoins(), "paid once");
        }

        [Test] public void AfterTheLastKeepsakeItStillHoldsCoins()
        {
            var shell = new DailyShell(false);
            for (int day = 0; day < DailyShell.Names.Length; day++) shell.Open(day);
            Assert.True(shell.Complete);
            Assert.AreEqual(DailyShell.FullGift, shell.Open(50));
            Assert.AreEqual(DailyShell.Names.Length, shell.Found);
        }

        [Test] public void AWrongClockNeverLocksIt()
        {
            var shell = new DailyShell(false);
            shell.Open(DailyShell.DayOf(new DateTime(2090, 1, 1)));
            Assert.True(shell.Ready(DailyShell.DayOf(new DateTime(2026, 12, 24))));
            int day = DailyShell.DayOf(new DateTime(2026, 12, 24, 23, 59, 0));
            Assert.AreEqual(day + 1, DailyShell.DayOf(new DateTime(2026, 12, 25, 0, 1, 0)), "midnight on the player's clock");
        }

        [Test] public void OnlyFoundKeepsakesCanBeShown()
        {
            var shell = new DailyShell(false);
            shell.Open(1);
            shell.Show(3);
            Assert.AreEqual(0, shell.Shown);
            shell.Show(0);
            Assert.AreEqual(DailyShell.None, shell.Shown, "a second tap puts it away");
            shell.Show(0);
            Assert.AreEqual(0, shell.Shown);
        }
    }
}
