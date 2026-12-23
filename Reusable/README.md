# CDK Games Mobile Kit · 0.1.0

Start a new Unity 6 game with local records, daily gifts, layered music and optional Android feedback. This folder travels on its own. AquaHaven still runs its original code.

## Install in another game

1. Copy only `com.cdkgames.mobile` into the new project's `Packages/` folder, next to manifest.json. Keep the package folder name and its .meta files.
2. If your scripts use an assembly definition, add a reference to `CDKGames.Mobile`. Import `using CDKGames.Mobile;` in the scripts that need it.
3. Choose stable profile, level and reward track IDs. Use one reward track ID per player and reward schedule. Never put personal information into those keys.
4. To check a fresh import on Windows, run the following from the extracted kit root with a licensed Unity editor. The command creates a new temporary project and prints its path.

```powershell
./Checks/Run.ps1 -Unity 'C:/Program Files/Unity/Hub/Editor/6000.3.15f1/Editor/Unity.exe'
```

## Race game example

```csharp
using CDKGames.Mobile;
using UnityEngine;

public sealed class RaceFeedback : MonoBehaviour
{
    [SerializeField] AudioSource cruise, chase;
    [SerializeField] bool vibration;
    readonly BestTimes records = new BestTimes("slot1");
    readonly DailyRewards rewards = new DailyRewards("slot1.paint", 7, 75, 150);
    readonly MusicBlend music = new MusicBlend();

    void Start()
    {
        music.Apply(cruise, chase, .7f);
        double start = AudioSettings.dspTime + .25;
        cruise.PlayScheduled(start);
        chase.PlayScheduled(start);
    }

    public void OnPursuit(bool active) => music.Transition(active, active ? 3f : 4f);

    void Update()
    {
        music.Tick(Time.deltaTime);
        music.Apply(cruise, chase, .7f);
    }

    public bool Finish(string trackId, float seconds)
    {
        bool improved = records.Record(trackId, seconds);
        if (improved && vibration) Haptics.Pulse(18, 90);
        return improved;
    }

    public int OpenGift(out int paintIndex) => rewards.Claim(System.DateTime.Now, out paintIndex);
}
```

| Feature | What the next game supplies | Behavior to check |
| --- | --- | --- |
| BestTimes | A stable level ID and elapsed seconds | Read returns 0 until the first valid run. Only faster positive times below 100 million seconds replace it. Call at finish, outside the frame loop. |
| DailyRewards | A local date, ordered item list and wallet | Claim returns currency and a zero-based unlock index, or −1 for no item. A duplicate returns 0. Missing days cost nothing. Any different date qualifies, including clock rollback. |
| MusicBlend | Two distinct looping AudioSources, Play On Awake off, equal-length aligned stems | Start once together. A warning raises the second layer and reduces the first by 32% at full intensity. Reversals start at the current gain. Test on speakers for clipping and tune the master gain. |
| Haptics | A player toggle and Android build define CDK_MOBILE_HAPTICS | Disabled by default. Without the define or outside Android, positive pulses only increment Sent. Review the merged VIBRATE permission and test on hardware before shipping. |

Local records and daily progress use PlayerPrefs. Run calls on Unity's main thread. The wallet and unlocked item presentation belong to the game. A claim and wallet credit are separate writes. For valuable rewards, use an authoritative transactional system. These local values can be edited. No online services, analytics, art or music files are bundled.

## Updating

Keep a copy of the exact package version in each game. Test upgrades against a disposable save before replacing the embedded folder. Changes to save keys or reward order need a migration. The checks folder lives outside the package and stays out of player builds.
