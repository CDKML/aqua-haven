# Momo · #281

![Five poses, three habitats at 90 pixels and shop row at 60 pixels](Compare.png)

The three habitat rows show Goldie, Lumi, Momo in five states, Koro and Bloo. Use Momo.png for the shop. The shell on her side holds pellets.

## Claude handoff for #280

Use the five transparent 512 × 512 images with a common center pivot, identical scale and no trimming. Face right by default. Mirror the whole sprite for leftward travel.

- Alternate Momo and MomoSwim for the tail stroke. Keep the face steady.
- Use MomoCarry while delivering. The pellet is baked into the pose at roughly (408, 368) from the top left. Do not draw a second pellet in her paws.
- Switch to MomoDrop on a successful release. Start the real pellet between the paws near (0.80, 0.28) in bottom-left normalized sprite space, mirrored when facing left. Return to swimming after the reaction.
- MomoTuck curls the tail and shields her face during threats. Cancelled deliveries must not trigger the drop cue or create extra food. Keep feeding and cost in the simulation. Reduced motion can hold the first swim pose between state changes.

## Listening

[Five-second audition](Audition.wav) plays join once and four close-spaced drops at the exported gains. This file is for review only.

| Cue | Duration | Peak dBFS | RMS dBFS |
| --- | ---: | ---: | ---: |
| [Join](MomoJoin.wav) | 920 ms | −6.20 | −17.50 |
| [Drop](MomoDrop.wav) | 365 ms | −8.31 | −19.00 |

Use the SFX bus. Play Join once on acquisition, never on load, and Drop once on confirmed release. Avoid stacking the manual pellet sound. Check repeated feeding on phone over music and confirm hunger warnings stay distinct.

## Source and verification

Run Draw.ps1 in Windows PowerShell with WPF in STA mode and node sound.mjs for the original procedural audio. Original vector and synthesis work for AquaHaven. CDK Games may use, modify and distribute the assets and sources commercially with the project. No third-party samples or artwork. The comparison reuses project assets under existing terms.

Verified repeatable exports, transparent borders, sprite dimensions, 24 kHz mono PCM16 levels, silent endpoints and duration. Reviewed the phone and shop sheet. Unity integration and listening on a physical phone remain pending. No runtime or Play changes here.
