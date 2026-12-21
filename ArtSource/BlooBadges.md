# Bloo upgrade badges · #167

![Range, recharge and power at 58 pixels](BlooBadges.png)

Left to right, the wide mint ring shows guard range, the gold arrow shows faster recharge and the double water crescent shows shove power. Use BlooRange, BlooRecharge and BlooPower in the corresponding upgrade rows. Each transparent 256 × 256 PNG inherits Reef’s importer settings with its own identifiers.

Codex combined the project’s original Bloo vector poses from #49 with new vector marks. No external assets. From the repository root on Windows run:

```powershell
pwsh -Sta -File ArtSource/Draw.ps1 -HelpersOnly
pwsh -Sta -File ArtSource/PreviewBloo.ps1
```

The first command also regenerates existing helper sprites. The second renders the dark badge study at 58 px per icon. Check the Unity shop after wiring the HUD.
