using NUnit.Framework;
using UnityEngine;

namespace AquaHaven.Tests
{
    // Rare pearls (#27): only fully grown, content Goldies make them, at the configured rate; each pays several coins,
    // to taps and Koro alike, and is saved with the tank.
    public sealed class PearlTests
    {
        CoveBalance rules;
        AquariumSimulation sim;
        TankState State => sim.State;
        Goldie Fish => State.fish[0];

        [SetUp] public void Init()
        {
            rules = ScriptableObject.CreateInstance<CoveBalance>();
            sim = new AquariumSimulation(rules, null, Experiment.Ecosystem);
            Fish.stage = 2;
            Fish.fullness = 1;
        }

        [TearDown] public void Cleanup() => Object.DestroyImmediate(rules);

        // Makes `count` coins one at a time and returns how many were pearls; every coin is cleared after it is counted.
        int Pearls(int count)
        {
            int pearls = 0;
            for (int made = 0; made < count; made++)
            {
                Fish.fullness = Mathf.Max(Fish.fullness, .9f);
                Fish.production = rules.Period;
                sim.Tick();
                for (int i = 0; i < State.coins.Length; i++)
                {
                    if (!State.coins[i].active) continue;
                    if (State.coins[i].tier == Drop.Pearl) pearls++;
                    State.coins[i].active = false;
                }
            }
            return pearls;
        }

        [Test] public void GrownContentGoldiesMakePearlsAtTheConfiguredRate()
        {
            int pearls = Pearls(2000);
            float rate = pearls / 2000f;
            Assert.That(rate, Is.InRange(rules.PearlChance * .7f, rules.PearlChance * 1.3f), $"{pearls} pearls");
        }

        [Test] public void YoungGoldiesNeverMakePearls()
        {
            Fish.stage = 1;
            Assert.Zero(Pearls(400));
        }

        [Test] public void HungryOrFrightenedGoldiesNeverMakePearls()
        {
            int pearls = 0;
            for (int made = 0; made < 300; made++)
            {
                Fish.fullness = 0;
                Fish.scared = made % 2 == 0 ? 0 : 5;
                Fish.production = rules.Period;
                sim.Tick();
                for (int i = 0; i < State.coins.Length; i++)
                {
                    if (State.coins[i].active && State.coins[i].tier == Drop.Pearl) pearls++;
                    State.coins[i].active = false;
                }
            }
            Assert.Zero(pearls);
        }

        Drop Pearl(out int slot)
        {
            while (true)
            {
                Fish.fullness = 1;
                Fish.production = rules.Period;
                sim.Tick();
                for (int i = 0; i < State.coins.Length; i++)
                {
                    if (!State.coins[i].active) continue;
                    if (State.coins[i].tier == Drop.Pearl)
                    {
                        slot = i;
                        return State.coins[i];
                    }
                    State.coins[i].active = false;
                }
            }
        }

        [Test] public void APearlPaysSeveralCoins()
        {
            var pearl = Pearl(out int slot);
            int balance = State.balance, earned = State.earned, collected = State.collected;
            Assert.True(sim.TryCollect(slot, pearl.pickupId));
            Assert.AreEqual(balance + rules.PearlValue, State.balance);
            Assert.AreEqual(earned + rules.PearlValue, State.earned);
            Assert.AreEqual(collected + 1, State.collected, "one pickup");
            Assert.AreEqual(rules.PearlValue, sim.LastPickupValue);
            Assert.True(sim.LastPickupPearl);
            Assert.Greater(rules.PearlValue, rules.Value);
        }

        [Test] public void AReusedSlotIsACoinAgain()
        {
            Pearl(out int slot);
            State.coins[slot].active = false;
            Fish.stage = 1;
            Fish.production = rules.Period;
            sim.Tick();
            Assert.True(State.coins[slot].active);
            Assert.AreEqual(0, State.coins[slot].tier);
        }

        [Test] public void KoroCatchesPearlsToo()
        {
            State.koro = true;
            var pearl = Pearl(out int slot);
            Fish.stage = 1;
            State.koroX = pearl.pos.x;
            int balance = State.balance;
            for (int i = 0; i < 2000 && State.coins[slot].active; i++) sim.Tick();
            Assert.False(State.coins[slot].active);
            Assert.GreaterOrEqual(State.balance - balance, rules.PearlValue);
        }

        [Test] public void PearlsAreSavedAndChecked()
        {
            Pearl(out int slot);
            var copy = JsonUtility.FromJson<TankState>(JsonUtility.ToJson(State));
            Assert.True(copy.Valid());
            Assert.AreEqual(Drop.Pearl, copy.coins[slot].tier);
            copy.coins[slot].tier = 7;
            Assert.False(copy.Valid());
        }
    }
}
