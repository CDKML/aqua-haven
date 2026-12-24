using System.IO;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Any saved aquarium can pay for research (#353).
    public sealed class PursesTests
    {
        string folder;

        [SetUp] public void MakeFolder()
        {
            folder = Path.Combine(Application.temporaryCachePath, "purses-" + System.Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
        }

        [TearDown] public void RemoveFolder() => Directory.Delete(folder, true);

        TankStore Tank(GameMode mode) => new TankStore(folder, Experiment.Ecosystem, mode);

        [Test] public void ASavedAquariumPaysAndKeepsTheRest()
        {
            var state = new TankState { balance = 500, reefLevel = 2 };
            Assert.True(Tank(GameMode.Forest).Save(state));
            var purses = new Purses(folder, Experiment.Ecosystem);
            Assert.AreEqual(500, purses.Coins(GameMode.Forest));
            Assert.AreEqual(Purses.None, purses.Coins(GameMode.Kingdom), "never played");
            Assert.True(purses.Pay(GameMode.Forest, 150));
            Assert.AreEqual(350, purses.Coins(GameMode.Forest));
            var saved = Tank(GameMode.Forest).Load();
            Assert.AreEqual(350, saved.balance);
            Assert.AreEqual(2, saved.reefLevel, "nothing else changes");
        }

        [Test] public void NothingIsTakenWhenItDoesNotReach()
        {
            Tank(GameMode.Forest).Save(new TankState { balance = 149 });
            var purses = new Purses(folder, Experiment.Ecosystem);
            Assert.False(purses.Pay(GameMode.Forest, 150));
            Assert.False(purses.Pay(GameMode.Kingdom, 1));
            Assert.AreEqual(149, Tank(GameMode.Forest).Load().balance);
            Assert.False(Tank(GameMode.Kingdom).Exists, "no aquarium appears from nowhere");
            Assert.AreEqual(Purses.None, new Purses(null, Experiment.Ecosystem).Coins(GameMode.Forest));
        }
    }
}
