# First Sunlit Cove restoration

These are proposed **848 × 477** gameplay-scale Unity renders for [M4 habitat restoration](https://github.com/CDKML/aqua-haven/issues/13). Compare the same camera, HUD and tank state in both views.

| Before | After |
|---|---|
| ![Sunlit Cove before restoration](Screenshots/SunlitCoveRestorationBeforePhone.png) | ![Sunlit Cove with restored kelp and ruins along the lower edges](Screenshots/SunlitCoveRestorationAfterPhone.png) |
| Existing sand, arch and sparse plants. | A shell-carved ruin and new kelp at the foot of the left arch. A lower stone shelf, coral and seagrass on the right. |

Use the [transparent scenery sheet](References/SunlitCoveRestorationScenery.png) as a redraw or placement reference. Keep both clusters behind the fish and pickups, with the central swim lane open. Keep the two edge additions together as the first scenery stage so the habitat change reads at phone size and can be restored on load. The [roadmap](DEVELOPMENT_ROADMAP.md#m4m5--give-the-first-adventure-a-payoff) tracks the restoration trigger separately.

<details>
<summary>Image generation prompt</summary>

Paint two separate small scenery clusters for the FIRST habitat restoration in AquaHaven's Sunlit Cove. The supplied background and gameplay capture are style references only. The output is a two-column sprite concept sheet on a genuinely transparent background: two separate clusters, each entirely within its own half, fully visible, generous blank gap and margins, matching camera view and baseline. LEFT cluster: a low weathered blue-gray broken stone plinth with a shallow carved shell emblem, small moss patches, muted sage seagrass and two broad new kelp fronds growing above it. RIGHT cluster: a low weathered blue-gray ruin footing, a small branch of dusty terracotta coral and a few soft olive and sage seagrass blades, with a warmer sand tone at the foot. Each cluster should have a distinct recognizable silhouette at 100–150 screen pixels. Match the reference scene's restrained matte painterly style, dusty palette, quiet hand-brushed stone, warm light from top right and muted shaded edges. Slightly livelier than the existing sparse Cove. Keep both clusters low, wide and tucked at the tank edges when installed. No water, horizon, surrounding environment, seabed background, frame, text, glow, fish, coins, particle effects, or prominent bubbles. Transparent space above, around and between the clusters.

</details>
