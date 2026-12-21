# AquaHaven — Claude project instructions

## Google Play compliance

Before changing player-facing features, SDKs, permissions, Android builds or store assets, review the [Google Play checklist](Documentation/GOOGLE_PLAY_DATA_SAFETY.md). Check the affected rows again before release.
- In the same PR, update affected recommendations, evidence and pending checks. Report which Play Console fields, policy translations or store assets need attention, or explain why no declaration changes are expected.
- Keep observed build behavior separate from confirmed Console submissions. Leave unknown decisions pending. Never record tester details, credentials or signing material.
- Flag required actions before rollout. Only submit Console changes or publish policy updates with explicit owner authorization.

## Agent coordination

Read [AGENT_COORDINATION.md](AGENT_COORDINATION.md) before starting work, integrating changes or handing off. Check the GitHub issue owner, latest comments, blockers and linked PRs. Work only on your assigned scope in a separate checkout. Record results and the next action on the issue. Do not modify the other agent's branch.
