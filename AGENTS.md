# AquaHaven — Codex project instructions

Read `README.md`, `Documentation/COMPETITIVE_ANALYSIS.md` and the documents under `Documentation/` before making architectural or art decisions. The working title is provisional. The project is an original mobile aquarium arcade-management game inspired by Insaniquarium, not a clone of its assets, characters, code or branding.

## Operating rules
- Follow [CODE_STYLE.md](Documentation/CODE_STYLE.md). Work on `feature/`, `bugfix/` or `hotfix/#<issue>-...` branches (or `codex/<issue>-...`) and bump PATCH in `VERSION` once per branch that changes the game.
- Inspect the existing repository, Unity version, packages and available MCP tools before modifying anything. Do not assume a Unity project or Blender scene already exists. If absent, report that and establish the project in an appropriate directory without overwriting existing files.
- Discover Blender and Unity MCP capabilities in the current Codex session; use them if connected. Never claim an operation succeeded without checking its result. If unavailable, generate reproducible Blender Python or Unity editor scripts and describe how to run them.
- Start with a playable vertical slice, not all features. Preserve unrelated changes; avoid destructive operations, package upgrades or paid dependencies without approval. Use version control and small reviewable changes. Do not commit credentials or personal data.
- Prefer Unity 6, C#, mobile landscape, URP. Validate 2D versus 2.5D before locking rendering architecture. Use existing conventions if a project already exists. Avoid premature abstraction, multiplayer and backend services.
- Keep runtime code separate from editor tools. Use serialized private fields, explicit dependencies, ScriptableObject configuration and deterministic testable game rules. Avoid per-frame allocations and repeated global object searches. Pool frequently spawned entities. Do not introduce ECS or third-party frameworks without a demonstrated need.
- Art references are targets, not production sprites or authoritative UI specs. Preserve the approved restrained painterly direction; avoid glossy AI-like rendering, excessive glow and background clutter. Compare actual gameplay-scale renders against references.
- At the end of each implementation step report files changed, tests run and results, unresolved blockers and next recommended step. Update design documents when decisions are approved; clearly label proposals.

## First task for Codex
Inspect project and MCP availability. Produce a concise implementation plan, then build milestone M0/M1 from `Documentation/DEVELOPMENT_ROADMAP.md` if feasible. Create one Goldie visual test using Blender MCP or a reproducible script if available, and one Unity test scene with a neutral aquarium, feeding, growth and coin collection. Use placeholders where necessary. Do not spend the first iteration generating all six production models. Run tests or document why they cannot be run. Record chosen rendering path and rationale as a provisional decision.

## v2 strategy update
GAME_DESIGN.md and DEVELOPMENT_ROADMAP.md define the revised gameplay scope. Preserve the existing visual direction. The unique mechanic to validate is ecosystem synergy, not a larger feature list. Inspect current milestone progress before acting: complete M0/M1 if unfinished, otherwise build M2 (Goldie + Lumi + Koro). Do not restart an existing working project. Record decisions and tests in Documentation/DECISIONS.md, PROGRESS.md, BACKLOG.md and TEST_RESULTS.md if present; create them only as needed. Competitor figures are historical reported claims, not verified internal analytics.

## Google Play compliance

Before changing player-facing features, SDKs, permissions, Android builds or store assets, review the [Google Play checklist](Documentation/GOOGLE_PLAY_DATA_SAFETY.md). Check the affected rows again before release.
- In the same PR, update affected recommendations, evidence and pending checks. Report which Play Console fields, policy translations or store assets need attention, or explain why no declaration changes are expected.
- Keep observed build behavior separate from confirmed Console submissions. Leave unknown decisions pending. Never record tester details, credentials or signing material.
- Flag required actions before rollout. Only submit Console changes or publish policy updates with explicit owner authorization.

## Agent coordination

Read [AGENT_COORDINATION.md](AGENT_COORDINATION.md) before starting work, integrating changes or handing off. Check the GitHub issue owner, latest comments, blockers and linked PRs. Work only on your assigned scope in a separate checkout. Record results and the next action on the issue. Do not modify the other agent's branch.
