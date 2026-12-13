# Blender production pipeline (pending 2D/2.5D decision)

## MCP workflow
Check configured Blender and Unity tools first. Inspect versions, current scenes, project root and active objects. Work in a new scene or saved copy; don't overwrite user files. Use MCP to create/edit geometry, inspect screenshots, render, export, and validate in Unity only if the specific tools exist. Otherwise use reproducible bpy scripts with explicit paths and instructions. Avoid claiming local access from the original chat.

## Goldie test
Build a stylized rounded body, asymmetric expressive eyes, three-lobed tail, simple fins and cheek details. Use few large shapes, matte orange/cream, minimal markings. No metallic/plastic sheen. Side profile dominant, slight 3/4 if needed. Create one comparable sprite-based or rendered-sprite test and one orthographic realtime test if practical. Compare phone readability, animation quality, production effort and performance before selecting pipeline.

## Asset conventions (proposed)
- Source in `ArtSource/Blender/Goldie.blend`; exports in Unity project's `Assets/AquaHaven/Content/Art/Goldie/`. Keep source outside runtime assets. Names `CHR_Goldie`, `MAT_Goldie_Body`, `ARM_Goldie`, `ANIM_Goldie_Idle`, etc.
- Model facing +X in game view; camera and exporter orientation verified via Unity import (do not assume Blender axes directly map). Apply appropriate transforms, consistent scale, origin at body center, no unintended modifiers or unused objects. Keep fins separate or rig with weights.
- Proposed realtime budget 1–3k triangles for starter fish, 1–2 materials, 512–1024 texture if needed; adjust after profiling. Use flat/toon shading, soft painted accents, limited value bands. For realtime import use FBX with baked clips; Blender shader nodes do not automatically become URP shaders, recreate materials in Unity.
- Clips: idle/swim loop, eat, coin pop, alarm, turn, growth transition. Use smooth loops and expressive poses. Export explicit named clips and validate orientation, scale, rig and animation events.
- Sprite path: orthographic transparent PNG renders, consistent pixels per unit, pivot, framing, alpha and lighting. Preserve room for fins, pack frames using Unity sprite atlas; no baked background. Test 256–512 px per fish frame as starting point. Prefer modular sprites or rigs if frame count becomes expensive.

## Acceptance
Goldie recognizable at 64px, consistent color with palette, animation loops without pops, no obvious clipping, clear expression at gameplay scale, export reproducible and usable in Unity. Save source and export, screenshot actual gameplay result. Do not generate full cast until visual test approved.
