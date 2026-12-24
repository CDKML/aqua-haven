# Leaderboard plan

> **Replaced on 24 December 2026 (#324).** The owner chose a table inside the game with Unity Leaderboards. See [LEADERBOARD_SETUP.md](LEADERBOARD_SETUP.md).

Proposal from 23 December 2026, asked for by the owner. Step 1 is built in 0.2.6. The owner chose Google Play Games, built in 0.2.7 and switched on in 0.2.9: see [PLAY_GAMES_SETUP.md](PLAY_GAMES_SETUP.md).

## What to rank

**Recommended: the fastest time to restore an aquarium.** One board for each Adventure aquarium.

- The game already counts play time and shows it on the win screen. Pausing stops the clock, and time away from the game doesn't count.
- It has a clear end, so nobody wins by leaving the phone on.
- A new try is a reason to restart a finished aquarium, which today has little left to do.

| Alternative | Why not first |
| --- | --- |
| Most coins earned | Grows forever: whoever plays longest wins |
| Most Chompers driven off | The same, and it rewards staying in danger |
| A weekly challenge with equal rules | The fairest and most exciting, but a new mode. A good second step |

**Two things to accept.** Rewards from the daily shell help a little, so two times are not perfectly equal. And the time is counted on the phone, so a determined cheater can send a false one. A lower limit on each board catches the absurd ones.

**Kept gentle.** The board is only on the win screen and in the menu. It never interrupts play, never costs or gives coins, and the game is complete without it.

## Which service

| | Google Play Games and Game Center | Unity Leaderboards |
| --- | --- | --- |
| Android and iPhone on one board | No, one each | **Yes** |
| Names | The player's existing game profile; nothing for us to moderate | We must create names and handle offensive ones |
| Friends | **Yes** | No |
| Daily and weekly boards | **Automatic on Google Play** | To set up |
| Price | No fee found in Google's documentation | [Free "for a limited time"](https://unity.com/products/gaming-services/pricing); later price unknown |
| New phone | **The score stays with the profile** | Lost, unless we add accounts |

**Recommended: Google Play Games now, Game Center if the iPhone version comes.** The game talks to one small interface, so each system has its own service behind it.

## Privacy

This changes more than a normal feature, so it needs the owner's approval before any release has it.

- [Google says](https://developer.android.com/games/pgs/data-collection) its library **automatically** collects the player's gamer name and picture, usage analytics and diagnostics. Scores are added when they are sent.
- The library normally signs in by itself when the game starts. **Recommended:** start it only after the player taps "Join the leaderboard". Google advises starting it at every launch, so first test whether waiting works properly.
- Data safety and the English and Spanish policy must be updated before rollout. They currently say no play data is sent without a yes from someone aged 16 or over. The owner also decides whether that age limit applies here.
- Players can delete their Play Games data in their Google profile.

## Steps

1. **Done in 0.2.6: on the phone only, no privacy effect.** Save the time at the moment of victory, keep the best one for each aquarium, and show "New best time!" on the win screen. Test builds with the developer speed never count.
2. **Owner, in Play Console.** Set up Play Games Services, link the app's signing key, create the boards and add testers. A board's order ("smaller is better") can't be changed once published.
3. **In the game.** The button, the sign-in and the boards. Without a connection or Google Play the button is hidden, and a score earned offline is sent later.
4. **Before rollout.** Data safety, policy, a check of the finished build's permissions, and a test with a copy installed from Google Play.

## For iPhone

Apple's own [Unity plug-in](https://github.com/apple/unityplugins) has to be compiled with Xcode on a Mac and needs iOS 15.6; the project targets 15.0. A small bridge of our own, compiled with the game, may be simpler. Decide this with the [iPhone version](IOS_PUBLISHING.md).
