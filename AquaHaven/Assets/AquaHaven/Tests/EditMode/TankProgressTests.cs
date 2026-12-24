using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // #306: aquariums saved by 0.1.86 keep what they opened, and a locked card knows what is still missing.
    public sealed class TankProgressTests
    {
        // The fields that 0.1.86 did not write.
        static readonly string[] Newer = { "mate", "owed", "keepsakeIn", "lantern", "keepsakeUses", "momo", "momoPos", "momoRest",
            "momoMeals", "momoSpeedLevel", "momoRestLevel", "momoSenseLevel", "momoLesson", "hurried", "guide", "guideCoins", "full",
            "chomperCalm", "eelCalm", "crabCalm", "threatVersion", "mealsLevel" };
        CoveBalance rules;
        MissionList list;
        string dir;

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            list = ScriptableObject.CreateInstance<MissionList>();
            dir = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), System.Guid.NewGuid().ToString())).FullName;
        }

        [TearDown] public void Cleanup()
        {
            Object.DestroyImmediate(rules);
            Object.DestroyImmediate(list);
            Directory.Delete(dir, true);
        }

        // A tank run by the real rules until every goal it can meet is done, with the given fully grown fish and reef.
        TankState Played(int grown, int reef)
        {
            var sim = new AquariumSimulation(rules, null, Experiment.Ecosystem, GameMode.Adventure) { Missions = list };
            sim.State.balance = 1000000;
            while (sim.Buy()) { }
            for (int i = 0; i < sim.State.fish.Count; i++) sim.State.fish[i].stage = i < grown ? 2 : 1;
            sim.State.lumi = sim.State.koro = sim.State.linkSeen = true;
            sim.State.koroPickups = 50;
            sim.State.reefLevel = reef;
            for (int i = 0; i < 20; i++) sim.Tick();
            return sim.State;
        }

        TankState FromOldSave(TankState state)
        {
            string json = JsonUtility.ToJson(state);
            foreach (string field in Newer)
            {
                string before = json;
                json = Regex.Replace(json, "\"" + field + "\":(\\{(?:[^{}]|\\{[^{}]*\\})*\\}|[^,{}]+)(,|(?=\\}))", "");
                Assert.AreNotEqual(before, json, field + " was in the save");
            }
            json = json.Replace(",}", "}");
            File.WriteAllText(Path.Combine(dir, TankStore.FileName(Experiment.Ecosystem, GameMode.Adventure)), json);
            var loaded = new TankStore(dir, Experiment.Ecosystem, GameMode.Adventure).Load();
            Assert.NotNull(loaded, "the old save loads");
            return loaded;
        }

        AquariumSimulation Enter(TankState saved) =>
            new AquariumSimulation(rules, saved, Experiment.Ecosystem, GameMode.Adventure) { Missions = list, HoldRewards = true };

        [Test] public void AnAquariumFinishedInAnOlderVersionOpensTheNextOne()
        {
            var finished = Played(rules.Capacity, 3);
            Assert.AreEqual(rules.Capacity, finished.fish.Count);
            var old = FromOldSave(finished);
            Assert.False(old.won, "finished, but the win screen was never answered");
            Assert.True(TankProgress.Restored(old, list));
            Assert.False(TankProgress.OnlyLastLeft(old, list));
            // Entering it in this version changes nothing.
            var sim = Enter(old);
            for (int i = 0; i < 100; i++) sim.Tick();
            Assert.True(TankProgress.Restored(sim.State, list));
        }

        [Test] public void AnAquariumOneGoalShortSaysWhatIsMissing()
        {
            var old = FromOldSave(Played(rules.Capacity - 3, 2));
            Assert.False(TankProgress.Restored(old, list), "the last goal is still open");
            Assert.True(TankProgress.OnlyLastLeft(old, list), "the bonus goal does not count");
            Assert.AreEqual(rules.Capacity - 3, TankProgress.FullyGrown(old));
            Assert.AreEqual(2, TankProgress.Regrown(old));
            // Finishing it in this version opens the way.
            var sim = Enter(old);
            bool won = false;
            sim.Won += () => won = true;
            foreach (var f in sim.State.fish) f.stage = 2;
            sim.State.reefLevel = 3;
            for (int i = 0; i < 20; i++) sim.Tick();
            Assert.True(won && TankProgress.Restored(sim.State, list));
        }

        // 0.1.86 counted visits that never made anyone stronger. They used to arrive all at once, with the strongest pairs.
        [Test] public void OldVisitsDoNotMakeVisitorsStronger()
        {
            var played = Played(6, 1);
            played.chomper.count = 30;
            played.eel.count = played.crab.count = 12;
            var old = FromOldSave(played);
            var sim = Enter(old);
            Assert.Zero(sim.ChomperPower);
            Assert.Zero(sim.EelPower + sim.CrabPower);
            Assert.False(sim.PairDue);
            Assert.AreEqual(rules.ChomperHealth, sim.ChomperHealth);
            // From here on he grows as in a new tank, and loading again forgets nothing.
            sim.State.chomper.count += rules.FierceFrom;
            Assert.True(sim.Fierce(sim.ChomperPower));
            Assert.AreEqual(rules.FierceFrom, Enter(JsonUtility.FromJson<TankState>(JsonUtility.ToJson(sim.State))).ChomperPower);
        }

        [Test] public void ANewAquariumIsNotNearTheEnd()
        {
            var state = Enter(null).State;
            Assert.False(TankProgress.Restored(state, list) || TankProgress.OnlyLastLeft(state, list));
            Assert.Zero(TankProgress.Done(state, list));
        }
    }
}
