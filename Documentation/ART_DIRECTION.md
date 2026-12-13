# Art direction — handcrafted aquatic fantasy

Approved visual compromise: between minimal indie cartoons and rich storybook art. Matte, painterly 2D appearance; clean, slightly imperfect outlines; expressive creatures; moderate detail; two to three shading values; restrained light and texture. Avoid plastic gloss, neon everywhere, excessive sparkles, giant identical glossy eyes, noisy coral and ornamental clutter. Personality over fidelity.

## Canonical palette (sRGB hex)
| Group | Color | Hex |
|---|---|---|
| Water | Deep blue | #163A5F |
| Water | Ocean blue | #245C7A |
| Water | Mist teal | #5E9FA8 |
| Water | Shallow light | #B8E3E8 |
| Environment | Sand | #E8D8B0 |
| Environment | Coral stone | #B98D77 |
| Environment | Seaweed | #7FA66A |
| Environment | Moss | #567C5B |
| Character | Orange | #F2A24B |
| Character | Cream | #F9E3C2 |
| Character | Berry | #D95C59 |
| Character | Blue | #6FA8D6 |
| Character | Violet | #A38FD1 |
| Character | Mint | #7ED6C2 |
| Reward | Coin | #F5C84C |
| Reward | Gem | #67D7F0 |
| Reward | Shell | #F49AB5 |
| Danger | Coral | #E75C4B |
| Danger | Purple | #7C58B6 |
| UI/outline (proposed) | Ink | #18384A |

Aim for 70% calm environment / 20% character colors / 10% accent and reward colors. Treat this as visual guidance, not pixel quotas. Role colors: orange producers, blue defenders, teal support, warm ochre collectors, violet rare, pink assistant, plum/coral enemies. Always pair color with shape, motion and icon for accessibility. Coins must contrast against Goldie.

## Screen composition
Landscape; reference 1920x1080; test 16:9 through 22:9 with safe areas. Aim for 65–75% open swimming space. Background 3–4 layers, quiet distant silhouettes, matte rocks, sparse bubbles, slow seaweed. Fish and rewards dominate contrast. No decoration may obscure actionable objects. UI: cream matte buttons, dark teal HUD, clear icons, touch targets ~48 dp or larger. MVP HUD only coins, food/buy fish, goal and pause; defer multiple currencies and persistent menus. Later tabs Fish/Food/Upgrades/Decor/Collection. Reduce motion setting and no rapid flashing.

## Biomes (later progression)
- Sunlit Cove: warm sand, terracotta amphora, quiet stone arch, sparse vegetation; feeding and coin collection.
- Emerald Forest: tall kelp, green water; support/food systems.
- Forgotten Kingdom: submerged ruins; defense and enemies.
- Amethyst Caverns: muted violet minerals; rare species/mutations.
- Midnight Abyss: deep indigo; advanced threats and bosses.

Sunlit Cove starts sparse, becomes more lush over time without reducing playable space. First deliverable: a gameplay-scale screenshot with real UI, fish, food and coins. Use reference images in `References/` as art guidance, not exact layouts. Test silhouette recognition at ~64 px and at actual phone size.
