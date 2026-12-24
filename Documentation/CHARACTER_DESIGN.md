# Original cast

| Name | Role | Silhouette / palette | Personality | Signature action |
|---|---|---|---|---|
| Goldie | Producer | Round orange/cream body, distinctive three-lobed fan tail | Curious, cheerful, hungry | Cheek puff and tiny recoil, drops coin |
| Bloo | Defender | Blue/cream sphere, short triangular gold spikes | Anxious but brave | Inflates, repels nearby threat |
| Lumi | Support | Mint/cyan umbrella, four short tentacles | Sleepy, calm | Rhythmic contraction, subtle support pulse |
| Koro | Collector | Small coral crab, oversized spiral sand shell | Grumpy, hardworking | Scuttles to fallen coin, claw snap |
| Sera | Rare producer | Crescent, long ribbon fins, ivory/violet/gold | Elegant, proud | Graceful spin and pearl spawn |
| Momo | Food assistant | Short pink axolotl, branching external gills | Clumsy, enthusiastic | Gills wiggle, distributes pellets |

Goldie is the proposed mascot. Keep its three-lobed tail across juvenile/adult/evolved forms. Size targets 0.6x/1x/1.4x (relative to its adult scale); avoid simply scaling every creature without shape change. Use distinct face proportions and sparse markings. Four expression states: idle, happy, hungry, alarmed; extra role action expression if needed.

## Gameplay role boundaries (proposed)
Lumi boosts nearby production rate in M2; Momo buys and delivers pellets to the hungriest fish (#280). Bloo repels threats with a cooldown, Koro collects floor coins through the same atomic collection operation as player input, Sera later benefits from nearby species diversity and produces pearls. Goldie alone in M1; Lumi and Koro in M2; Bloo in M3. Names are provisional; reconsider Goldie because of possible competitor overlap (verify before renaming). See GAME_DESIGN.md for current mechanics.

## Animation deliverables
Idle/swim, turn, seek/anticipation, eat, happy, hungry, alarmed/flee, role action, evolution, exit/death if used. Aim for expressive easing, subtle squash/stretch, fin lag and facial changes. Avoid constant particle effects. Coins: recoil -> pop -> readable arc -> collect feedback. Define event markers for gameplay but keep game simulation authoritative (animation cannot grant duplicate rewards).

## Threats (concepts)
Chomper: dark coral angler with single luminous lure and asymmetrical jaws. Eelshade: long plum eel, sharp silhouette. Reefcrab: broad armored boss with contrasting joints. Only Chomper placeholder in M3. Threats should contrast with friendly characters without horror or gore.

See `References/OriginalCast.png` and `References/CharacterDesign.png`. Generated sheets are conceptual; redraw for consistency and verify palette against written values.

## Research creatures (#336)

[Moonfin growth and seahorse animation](ResearchArt/README.md) use a silver sail silhouette and an upright curled tail. Gameplay integration pending.
