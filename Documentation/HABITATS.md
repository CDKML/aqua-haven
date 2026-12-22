# Beyond Sunlit Cove

**M8 proposal · [#146](https://github.com/CDKML/aqua-haven/issues/146)**

Open [Habitats.html](Habitats.html) locally from a checkout. Choose a habitat and tap the marked targets in landscape. Practice has no deadline. The challenge gives six seconds. **See a miss** resolves immediately with any partial progress. Reset or switch tanks to start fresh. The playfield is 848 × 477 at full size.

These are four independent Adventure studies. They reuse the [gallery paintings](IMAGE_INDEX.md#future-habitat-concepts) and Unity sprites with original inline vector enemies. The study shows the player input and outcome. It does not simulate production, helper AI, progression or saves. The timer, scale and penalties are provisional. Keep the existing Sunlit Cove ending and [multi-tank economy](https://github.com/CDKML/aqua-haven/issues/26) separate until tested.

## What makes a tank worth restoring?

| Aquarium | Proposed restoration reward | What threatens it | What the player learns |
| --- | --- | --- | --- |
| Emerald Forest | Regrow two kelp beds. When Lumi visits one, its fronds show where her bonus reaches. | Eelshade coils around Lumi and pauses only her bonus. Three well-timed taps free her: a marker swings over her and each tap must land while it crosses a shrinking arc. A mistimed tap starts over, and he stays until beaten (#200). | Recognize the difference between boosted and ordinary production. |
| Forgotten Kingdom | Repair the shell arch to open a shortcut for Koro along the floor. | Reefcrab grips the arch. Tap each claw once in either order. For this trial a miss pauses Koro for three seconds. In the full tank, test closing just the shortcut instead. | Split attention between two targets. Never charge for the same repair twice. |
| Amethyst Caverns | Restore a pearl nursery. A new crystal facet records each evolution discovered here. | Bubble Thief siphons loose coins. Save any subset by collecting them. Pearls and banked currency stay safe. | Choose what to pick up first. Compare with Chomper and drop the encounter if players find it repetitive. |
| Midnight Abyss | Relight a pair of vent beacons to show the direction of the next dive. | Duskwing, a new ray, marks one Adventure Goldie. Tap Bloo, then the shield on the dive line. A miss takes that fish. | Read a trajectory and intercept it instead of tapping the attacker. |

## First test for Claude

Start with Emerald Forest after the Cove restoration playtest. Keep the current tank rules and use one encounter with Lumi present. Compare the same setup with and without the kelp response. Ask players which helper lost its ability, what still worked and how they knew it returned. Advance only if at least four of five first-time testers can explain all three without coaching. If the eel hides Lumi, move the coil toward the edge of her ring before changing the timer.

- Use the existing warning lead-in. Pair the broken ring with a descending two-note cue and restore it with the notes reversed. Test muted and with Reduced Motion. The browser study is silent.
- Keep the first Duskwing practice harmless. In a later live encounter reserve a ready Bloo for the entire warning or provide a direct rescue tap. Never offer an unavoidable lethal strike. The study assumes Bloo is available and shows two Goldies.
- Follow [the loss handoff](GOLDIE_LOSS.md) for a confirmed attack. Chomper stays nonlethal. Persistent fish are protected. Only offer retry when no fish remain and a replacement is unaffordable.
- Check every habitat at phone scale before integration. Verify one tap per claw, partial coin rescue, switching during a countdown, and a missed block with motion reduced. No cross-tank attacks or background losses in this trial.


## Phone previews

| Emerald Forest | Forgotten Kingdom |
| --- | --- |
| ![Eelshade coils near Lumi](Screenshots/EelshadeStudy.png) | ![Reefcrab at the arch](Screenshots/ReefcrabStudy.png) |
| Amethyst Caverns | Midnight Abyss |
| ![Bubble Thief targets coins](Screenshots/BubbleThiefStudy.png) | ![Duskwing lines up a dive](Screenshots/DuskwingStudy.png) |
