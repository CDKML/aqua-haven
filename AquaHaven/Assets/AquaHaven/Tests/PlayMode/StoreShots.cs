using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace AquaHaven.Tests
{
    // Stages the six Google Play captures at 1920 x 1080 in Local/Store-<name>.png. Not a check of the game: it only runs
    // with AQUAHAVEN_STORE_SHOTS=1. Tools/StoreShots.ps1 runs it and redraws the listing images.
    public sealed class StoreShots
    {
        CoveGame game;
        TankView view;
        AquariumSimulation sim;
        TankState State => game.Simulation.State;

        [SetUp] public void OnlyOnRequest()
        {
            if (System.Environment.GetEnvironmentVariable("AQUAHAVEN_STORE_SHOTS") != "1") Assert.Ignore("Store captures only");
        }

        [TearDown] public void Restore()
        {
            CoveGame.IsolateSaves = false;
            CoveGame.Launched = false;
            CoveGame.Mode = GameMode.Cove;
        }

        // x and y place each Goldie, z is its stage.
        IEnumerator Open(GameMode mode, params Vector3[] fish)
        {
            CoveGame.IsolateSaves = true;
            CoveGame.Launched = true;
            CoveGame.Mode = mode;
            yield return SceneManager.LoadSceneAsync("SunlitCove");
            yield return null;
            game = Object.FindFirstObjectByType<CoveGame>();
            view = Object.FindFirstObjectByType<TankView>();
            sim = game.Simulation;
            sim.EncountersEnabled = false;
            State.balance = 5000;
            while (State.fish.Count < fish.Length) Assert.True(sim.Buy());
            Place(fish);
            for (int i = 0; i < State.coins.Length; i++) State.coins[i].active = false;
        }

        void Place(Vector3[] fish)
        {
            for (int i = 0; i < fish.Length; i++)
            {
                var f = State.fish[i];
                f.stage = (int)fish[i].z;
                f.fullness = 1;
                f.pos = fish[i];
                f.goal = f.pos + new Vector2(i % 2 == 0 ? 1.5f : -1.5f, .1f);
            }
        }

        void Coin(int i, float x, float y, int tier = 0) => State.coins[i] = new Drop
        {
            active = true, pos = new Vector2(x, y), age = 1, floor = y <= -3 ? .5f : 0, pickupId = ++State.lastPickup, tier = tier
        };

        IEnumerator Shoot(string name)
        {
            sim.Paused = true;
            view.Draw(State, 1);
            yield return CovePlayTests.Capture("Store-" + name, 1920, 1080);
        }

        [UnityTest] public IEnumerator Aquarium()
        {
            yield return Open(GameMode.Cove, new Vector3(-5.2f, 1.2f, 2), new Vector3(3.6f, 1.9f, 1), new Vector3(-3.4f, -1.2f, 1),
                new Vector3(5.6f, -.6f, 2), new Vector3(1.6f, -1.3f, 0), new Vector3(-6.4f, -.6f, 0));
            State.lumi = State.koro = State.linkSeen = true;
            Coin(0, 2.9f, -3, Drop.Pearl);
            Coin(1, 5.2f, -2);
            State.balance = 940;
            yield return new WaitForSeconds(.5f);
            yield return Shoot("01-aquarium");
        }

        [UnityTest] public IEnumerator Growth()
        {
            yield return Open(GameMode.Cove, new Vector3(-1, .4f, 0), new Vector3(4.4f, 1.4f, 1), new Vector3(-5, -1, 0));
            var hero = State.fish[0];
            hero.age = 54.5f;
            hero.meals = 3;
            State.balance = 420;
            for (int i = 0; i < 400 && hero.stage == 0; i++) yield return null;
            Assert.AreEqual(1, hero.stage);
            Coin(0, 1.2f, -1.2f);
            Assert.True(sim.Sweep(State.coins[0].pos, State.coins[0].pos, .54f));
            yield return new WaitForSeconds(.2f);
            yield return Shoot("02-growth");
        }

        [UnityTest] public IEnumerator Teamwork()
        {
            yield return Open(GameMode.Cove, new Vector3(-1.1f, -.3f, 1), new Vector3(4.8f, 1.2f, 2), new Vector3(-5.4f, .2f, 1));
            State.lumi = State.koro = State.linkSeen = true;
            State.fish[0].goal = new Vector2(1, -.3f);
            Coin(0, 1.6f, -3);
            Coin(1, 3.2f, -3);
            State.balance = 640;
            yield return new WaitForSeconds(.35f);
            yield return Shoot("03-teamwork");
        }

        [UnityTest] public IEnumerator Chomper()
        {
            yield return Open(GameMode.Cove, new Vector3(-4.6f, 1.4f, 1), new Vector3(-6, -.8f, 0), new Vector3(-3.2f, -1.4f, 2));
            foreach (var f in State.fish) f.goal = f.pos + Vector2.left;
            State.balance = 860;
            sim.EncountersEnabled = true;
            var c = sim.Chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = 1;
            c.pos = new Vector2(1.8f, .2f);
            c.retarget = 1000;
            c.lungeCooldown = 999;
            c.loot = 75;
            yield return null;
            yield return null;
            Assert.True(sim.HitChomper(c.pos));
            yield return new WaitForSecondsRealtime(.4f);
            yield return Shoot("04-chomper");
        }

        [UnityTest] public IEnumerator Bloo()
        {
            yield return Open(GameMode.Cove, new Vector3(-3.4f, -.8f, 1), new Vector3(-6, 1.6f, 1), new Vector3(5.6f, 2.2f, 0));
            sim.EncountersEnabled = true;
            State.koro = State.bloo = true;
            State.balance = 980;
            var c = sim.Chomper;
            c.phase = (int)ChomperPhase.Active;
            c.health = 8;
            c.pos = new Vector2(3.4f, 0);
            c.target = State.fish[0].id;
            c.retarget = 1000;
            c.lungeCooldown = 999;
            c.timer = 0;
            for (int i = 0; i < 600 && State.blooRepels == 0; i++) yield return null;
            Assert.AreEqual(1, State.blooRepels);
            yield return new WaitForSecondsRealtime(.15f);
            yield return Shoot("05-bloo");
        }

        // Goals met by the staging pause the game behind their introductions.
        IEnumerator PassGoals(float seconds)
        {
            for (float t = 0; t < seconds; t += Time.unscaledDeltaTime)
            {
                if (sim.Paused) game.ContinueMission();
                yield return null;
            }
        }

        [UnityTest] public IEnumerator Adventure()
        {
            var fish = new[] { new Vector3(-4.4f, .4f, 2), new Vector3(3.4f, 1.2f, 1), new Vector3(-1.4f, -1.2f, 1), new Vector3(4.8f, -1, 0) };
            yield return Open(GameMode.Forest, fish);
            State.goals |= 1 << 1;
            State.lumi = State.koro = State.linkSeen = true;
            State.reefLevel = 3;
            yield return PassGoals(5);
            Assert.AreEqual(3, view.PlantsShown);
            // They swam about meanwhile.
            Place(fish);
            yield return new WaitForSeconds(.4f);
            Coin(0, 1.4f, -3);
            Coin(1, -5.4f, -3, Drop.Pearl);
            State.balance = 760;
            yield return Shoot("06-adventure");
        }
        [UnityTest] public IEnumerator Store356()
        {
            var previous = Words.Language;
            bool guided = CoveGame.Guided;
            int rate = Time.captureFramerate;
            try
            {
                Time.captureFramerate = 30;
                CoveGame.Guided = true;
                foreach (var language in new[] { Language.English, Language.Spanish })
                {
                    Words.Language = language;
                    string tag = "Listing-" + language + "-";
                    var fish = new[] { new Vector3(-3.55f, .75f, 2), new Vector3(5.5f, 1.4f, 1), new Vector3(-.45f, -1.2f, 1),
                        new Vector3(5, -1, 2), new Vector3(-5.4f, -1.6f, 0) };
                    yield return Open(GameMode.Adventure, fish);
                    State.lumi = State.koro = State.linkSeen = true;
                    State.balance = 945;
                    State.reefLevel = 3;
                    State.goals |= 1 << 1;
                    yield return PassGoals(5);
                    // The balance turns coral for a moment after coins are spent.
                    State.balance = 945;
                    yield return PassGoals(1.6f);
                    Place(fish);
                    Coin(0, 3, -2, Drop.Pearl);
                    Coin(1, -3, -2);
                    State.balance = 945;
                    yield return Shoot(tag + "1");

                    yield return Open(GameMode.Cove, new Vector3(2.4f, 0, 1), new Vector3(-5, 1, 2), new Vector3(-3, -1, 0));
                    State.fish[0].goal = new Vector2(6, 0);
                    yield return new WaitForSeconds(.45f);
                    sim.EncountersEnabled = true;
                    State.drivenOff = 2;
                    var c = sim.Chomper;
                    c.phase = (int)ChomperPhase.Active;
                    c.health = 3;
                    c.pos = new Vector2(1.05f, 0);
                    c.target = State.fish[0].id;
                    c.retarget = c.lungeCooldown = 999;
                    c.loot = 75;
                    sim.Paused = true;
                    yield return null;
                    view.ChomperLunge(c, State.fish[0].pos);
                    for (int i = 0; i < 4; i++)
                        yield return CovePlayTests.Capture(tag + "2-" + i, 1920, 1080);

                    yield return Open(GameMode.Cove, new Vector3(-5, 1.2f, 2), new Vector3(3, -.8f, 1), new Vector3(-.6f, .6f, 0));
                    State.lumi = State.koro = State.bloo = State.linkSeen = State.momo = true;
                    State.momoLesson = AquariumSimulation.MomoKnown;
                    State.blooPos = new Vector2(4.5f, 1.45f);
                    State.momoPos = new Vector2(-4, -1);
                    State.balance = 740;
                    Coin(0, 1.5f, -3);
                    yield return new WaitForSeconds(.3f);
                    yield return Shoot(tag + "3");

                    yield return Open(GameMode.Kingdom, new Vector3(-3, .7f, 2), new Vector3(2, .5f, 1), new Vector3(-5, -1, 0));
                    State.reefLevel = 3;
                    State.koroPassages = 1;
                    State.chomper.count = 1;
                    State.chomper.nextIn = 1000;
                    sim.EncountersEnabled = true;
                    sim.Crab.phase = (int)CrabPhase.Gripping;
                    sim.Crab.grabIn = 100;
                    yield return PassGoals(.55f);
                    yield return Shoot(tag + "4");

                    var friends = new[] { new Vector3(-2.7f, 1.2f, 2), new Vector3(5, 1.5f, 1), new Vector3(-3.1f, -1.5f, 0), new Vector3(5.2f, -1.3f, 2) };
                    yield return Open(GameMode.Adventure, friends);
                    State.koro = State.linkSeen = true;
                    State.reefLevel = 3;
                    State.goals |= 1 << 1;
                    sim.Studied = (int)Study.Tula + 1;
                    State.balance = 1120;
                    yield return PassGoals(5);
                    State.balance = 1120;
                    yield return PassGoals(1.6f);
                    Place(friends);
                    typeof(AquariumSimulation).GetProperty(nameof(sim.TulaPos)).SetValue(sim, new Vector2(1.1f, -.4f));
                    Coin(0, 2.3f, -3, Drop.Pearl);
                    yield return Shoot(tag + "6");
                    Assert.True(view.TulaShowing);

                    yield return Open(GameMode.Adventure, fish);
                    var hud = Object.FindFirstObjectByType<CoveHud>();
                    State.balance = 860;
                    hud.PressUpgrades();
                    yield return new WaitForSecondsRealtime(.55f);
                    yield return CovePlayTests.Capture(tag + "5", 1920, 1080);

                    CoveGame.Launched = false;
                    yield return SceneManager.LoadSceneAsync("SunlitCove");
                    yield return null;
                    game = Object.FindFirstObjectByType<CoveGame>();
                    hud = Object.FindFirstObjectByType<CoveHud>();
                    Assert.False(game.OffersLeaderboard);
                    State.balance = 950;
                    string folder = System.IO.Path.Combine(Application.temporaryCachePath, "Store356");
                    System.IO.Directory.CreateDirectory(folder);
                    foreach (var mode in new[] { GameMode.Cove, GameMode.Forest, GameMode.Kingdom })
                        Assert.True(new TankStore(folder, Experiment.Ecosystem, mode).Save(new TankState { balance = 750 + 250 * (int)mode }));
                    game.ReadPurses(folder);
                    hud.ShowStart(true, new[] { true, true, true, true }, true, true);
                    yield return new WaitForSecondsRealtime(.5f);
                    // The footer of the signed build: the editor adds " dev".
                    foreach (var label in Object.FindObjectsByType<UnityEngine.UI.Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                        if (label.text == CoveHud.VersionText) label.text = "v" + Application.version;
                    yield return CovePlayTests.Capture(tag + "7", 1920, 1080);
                }
            }
            finally
            {
                Time.captureFramerate = rate;
                CoveGame.Guided = guided;
                Words.Language = previous;
            }
        }

    }
}
