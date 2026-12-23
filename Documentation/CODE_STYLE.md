# Code style and workflow

These rules apply to every change. They follow Unity's C# style guide and performance best practices and codify what the project already does. `AGENTS.md` takes precedence where the two differ.

## Repository workflow

- **Issues first.** Every task is a GitHub issue in `CDKML/aqua-haven`, tracked on the [Aqua Haven board](https://github.com/users/CDKML/projects/1) with Status, Priority (P0–P2) and Size (XS–XL). Its number goes in the branch name, and the pull request closes it (`Closes #12`). Move the card along: Backlog → Ready → In progress → In review → Done. The GitHub CLI handles both, for example `gh issue create --project "Aqua Haven"` and `gh project item-edit 1 --owner CDKML --url <issue> --field Status --value "In progress"`.
- **Branches.** `main` holds released states only. `develop` is the default branch and integrates finished work. Never commit straight to `main` or `develop`; merge through a pull request.

  | Kind | Name | From | Merges into |
  |---|---|---|---|
  | Feature or improvement | `feature/#<issue>-<short-name>` | `develop` | `develop` |
  | Bug | `bugfix/#<issue>-<short-name>` | `develop` | `develop` |
  | Urgent fix for a release | `hotfix/#<issue>-<short-name>` | `main` | `main`, then `develop` |

  Use lowercase kebab-case after the issue number, for example `bugfix/#2-hud-hint-overlap`. Quote the name in shells, because `#` starts a comment: `git checkout -b "feature/#3-tank-capacity" develop`.
- **Versioning.** The repository-root `VERSION` file (`MAJOR.MINOR.PATCH`) is the single source of truth. Every feature, bugfix and hotfix branch bumps **PATCH** once. Minor and major bumps happen at milestone releases. Each part has two digits at most, so the branch after PATCH 99 takes the next minor version with PATCH 0. In the same commit, set Player Settings **Version** (`bundleVersion`) and the **Android Bundle Version Code** to match. Then the merged branch shows its version in Unity, and `VersionTests` fails if the two drift apart. When a stacked branch takes in its base, keep the higher version.
- **Builds.** `AndroidBuild.Development` reads `VERSION`. It sets `PlayerSettings.bundleVersion` and the Android version code (`MAJOR*10000 + MINOR*100 + PATCH`) and writes the debug-signed `Builds/AquaHaven-v<version>.apk`. `AndroidBuild.Release` signs with the upload key named by the `AQUAHAVEN_KEYSTORE*` environment variables, and writes `AquaHaven-v<version>.aab` for Google Play and `AquaHaven-v<version>-release.apk` for direct sharing. It clears the keystore from Player Settings afterwards (see `RELEASING.md`). Never edit the version or signing by hand in Player Settings, and never commit a keystore or its password.
- **Commits.** Commits are small and imperative ("Add coin expiry pulse"). Commit only your own files. Never commit `Library/`, `Builds/`, `Local/`, generated IDE files, credentials or personal data. Commit every new asset or script together with its `.meta` file.
- **Done means tested and documented.** Run EditMode and PlayMode tests (`Tools/Validate.ps1`). Record decisions and results in `DECISIONS.md`, `PROGRESS.md`, `BACKLOG.md` and `TEST_RESULTS.md`. Label anything unapproved as a proposal.

## Layout and assemblies

| Folder | Contents | Assembly |
|---|---|---|
| `Runtime/Simulation` | Pure C# rules and state, no `MonoBehaviour` | `AquaHaven` |
| `Runtime/Core` | Composition root (`CoveGame`) and `ScriptableObject` config | `AquaHaven` |
| `Runtime/Presentation`, `UI`, `Input`, `Persistence` | Views, HUD, input adapters, save files | `AquaHaven` |
| `Editor` | Scene builders, menu items, build scripts | Editor only |
| `Tests/EditMode`, `Tests/PlayMode` | NUnit tests | Test assemblies |

- Runtime code never references `UnityEditor`. Guard the rare exception with `#if UNITY_EDITOR`.
- Namespaces are `AquaHaven`, `AquaHaven.Editor` and `AquaHaven.Tests`.
- One public type per file, named after the type. This is mandatory for `MonoBehaviour` and `ScriptableObject`. The one exception: small pure rule helpers and their enum may share a file, as in `Rules.cs`.

## Naming

- `PascalCase` for types, methods, properties, events, constants and enum members.
- `camelCase` for fields, parameters and locals. Do not use `m_`, `_` or Hungarian prefixes.
- Booleans read as a statement: `Paused`, `CanBuy`, `Hungry`.
- Events are verbs in the past tense: `Ate`, `Grew`, `Collected`. Handlers are `On<Event>`.
- Name things by role, not by type: `rules`, `pellets`, `coinPrefab`.

## Formatting

- Indent with four spaces. Use Allman braces and keep lines within about 120 columns.
- A single-statement `if`, `for` or `foreach` body may skip braces if it fits on the same line.
- Use expression-bodied members for one-liners. Use `var` only when the type is obvious from the right-hand side.
- Comments explain *why* or state a rule, never restate the code. Keep them short.

## Serialization and configuration

- Inspector fields are `[SerializeField]` **private**. Expose read-only properties when other code needs them. Never use public fields for the Inspector.
- Annotate tunables with `[Header]`, `[Tooltip]`, `[Range]` and `[Min]`.
- Give every new serialized field a sensible code default, because existing assets load without it. Rename serialized fields only with `[FormerlySerializedAs]`.
- Gameplay numbers live in the level's `ScriptableObject` (`CoveBalance`), not in `MonoBehaviour`s. Purely presentational constants may be named `const` or `static readonly` fields in the view.
- Save data is `[Serializable]` plain C#. Every new saved field is checked in `TankState.Valid()` and must tolerate older saves. Mark derived runtime-only fields `[NonSerialized]`.

## Architecture

- The simulation is deterministic: a fixed 60 Hz step, randomness from the saved seed only, and no `Time`, `Random` or Unity scene queries.
- Views read state and listen to events. They never change rewards, balances or rules.
- `CoveGame` wires dependencies explicitly through serialized references. Do not call `FindObjectOfType`, `GameObject.Find` or `Camera.main` at runtime, and do not add singletons or mutable statics. The exception is clearly marked test hooks such as `CoveGame.IsolateSaves`.
- Do not add a framework, ECS, multiplayer, backend or third-party package without a demonstrated need and approval.

## Performance (mobile)

- **No per-frame allocations** in `Update`, `Tick`, `Draw` or input paths:
  - no LINQ
  - no lambdas or closures created per call
  - no `string` concatenation or interpolation, `ToString` or `new` of reference types; update UI text only when the value changes
  - prefer `for` over arrays and `foreach` over `List<T>`; both allocate nothing
- Pool frequently spawned entities in fixed arrays and reuse their renderers. Do not call `Instantiate` or `Destroy` per event.
- Cache component references. Do not call `GetComponent`, `Find` or `SendMessage` in hot paths.
- Compare distances with `sqrMagnitude`, and set renderer colours and transforms through structs.
- **Unity null checks:** test `UnityEngine.Object` references with `if (obj)` or `== null`, never with `?.` or `??`. Those operators bypass Unity's destroyed-object check.
- Leave out empty Unity message methods (`Update`, `Start` and so on), because each one still costs a call.

## Tests

- Every new or changed rule gets an EditMode test that drives the simulation with ticks. Never wait in real time.
- Configure test balance through `ScriptableObject.CreateInstance` and `SerializedObject`, and destroy it in `TearDown`.
- PlayMode tests cover scene wiring, UI and input only. They must not touch real saves.
- Tests are deterministic, with no timing flakiness and no dependence on order.

## Assets

- Generated audio and art must be reproducible from scripts in `ArtSource/`. Third-party assets need a recorded licence, such as `Content/Audio/License.txt`.
- Keep the restrained painterly direction from `ART_DIRECTION.md`. Compare changes at gameplay scale.

## Scenes and prefabs

- **Scenes stay thin.** `SunlitCove.unity` holds one instance of `Content/Prefabs/Sunlit Cove.prefab`. That prefab nests `Aquarium camera`, `Tank` and `HUD`, and uses the `Goldie`, `Coin` and `Pellet` prefabs. Make changes in Prefab Mode, not as scene overrides, so the scene file rarely changes.
- **The builder never overwrites edits.** *AquaHaven → Build Cove Scene* (`CoveBuilder.Build`) only creates prefabs that are missing, then rebuilds the scene around the root prefab. *AquaHaven → Rebuild Cove Prefabs (discard edits)* (`CoveBuilder.RebuildAll`) regenerates all of them from code. *Rebuild Cove Layout* (`CoveBuilder.RebuildLayout`) regenerates only Sunlit Cove, camera, Tank and HUD, for code changes to the layout; commit whichever of the four actually changed. Use both only on purpose.
- When code adds a new serialized reference, wire it in the prefab (or extend the builder for new projects), then commit the prefab with the code.
