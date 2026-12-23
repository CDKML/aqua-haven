using System;
using UnityEngine;
using CDKGames.Mobile;

public static class KitCheck
{
    static int checks;
    static void Check(bool ok)
    {
        checks++;
        if (!ok) throw new Exception("Mobile Kit check failed at " + checks);
    }

    public static void Run()
    {
        const string profile = "kit-test";
        var go = new GameObject();
        try
        {
            var times = new BestTimes(profile);
            Check(!times.Record("a", float.NaN) && !times.Record("a", 0));
            Check(times.Record("a", 12) && !times.Record("a", 12) && !times.Record("a", 15));
            Check(times.Record("a", 9) && new BestTimes(profile).Read("a") == 9);
            Check(times.Read("b") == 0 && new BestTimes("other-test").Read("a") == 0);
            var daily = new DailyRewards(profile, 2, 75, 150);
            var day = new DateTime(2028, 2, 28, 23, 59, 0);
            Check(daily.Claim(day, out int item) == 75 && item == 0);
            daily = new DailyRewards(profile, 2, 75, 150);
            Check(daily.Claim(day, out item) == 0 && item == -1);
            Check(daily.Claim(day.AddMinutes(1), out item) == 75 && item == 1);
            Check(daily.Claim(day.AddDays(10), out item) == 150 && item == -1 && daily.Unlocked == 2);
            Check(daily.Ready(day));
            var mix = new MusicBlend();
            mix.Transition(true, 2);
            mix.Tick(1);
            Check(mix.Intensity == .5f);
            mix.Transition(false, 4);
            mix.Tick(0);
            Check(mix.Intensity == .5f);
            mix.Tick(2);
            Check(mix.Intensity == .25f);
            mix.Transition(true, 1);
            mix.Tick(2);
            var bed = go.AddComponent<AudioSource>();
            var layer = go.AddComponent<AudioSource>();
            mix.Apply(bed, layer, .5f);
            Check(Mathf.Approximately(bed.volume, .34f) && layer.volume == .5f);
            mix.Transition(false, 0);
            Check(mix.Intensity == 0);
            int before = Haptics.Sent;
            Haptics.Pulse(10, 90);
            Check(Haptics.Sent == before + 1);
            Debug.Log("MOBILE_KIT_PASS " + checks);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(go);
            PlayerPrefs.DeleteKey("CDK.Time.8.kit-test.a");
            PlayerPrefs.DeleteKey("CDK.Daily.kit-test.Day");
            PlayerPrefs.DeleteKey("CDK.Daily.kit-test.Count");
            PlayerPrefs.Save();
        }
    }
}
