# Technical Plan — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/unity-engineering.md`. General standards: `references/unity-production-standards.md`; determinism rules owned by `mechanics.md` §4; UI structure by `screens-and-ui.md` §10; tests by `test-notes.md`; policies by `registers/policy-register.md`.

## 1. Technical baseline

| Item | Decision | Exact version or rule | Reason | Owner |
|---|---|---|---|---|
| Unity version | LTS | **Unity 6000.3 LTS** (verify exact patch at project start; record in `ProjectSettings/ProjectVersion.txt`) | Stability, 2D/URP support | Programmer |
| Render pipeline | URP | URP 2D Renderer (2D lights, no runtime 3D meshes); Linear colour space | 2.5D-look sprites + 2D lights, mobile-friendly | Programmer |
| Scripting backend | IL2CPP | IL2CPP + ARM64 (Android), arm64 (iOS), x64 (desktop) | Performance and stripping | Programmer |
| Minimum OS | Per policy | Android 8.0 (API 26)+; iOS 15+; Windows 10 x64 / macOS 12+ (desktop direct download) — verify current store requirements (`POL-002`) | Compatibility | Programmer |
| Input | Input System package | Input System 1.14 (touch, mouse, keyboard, gamepad via `GAME-INPUT-01` intents) | Touch/mouse/keyboard parity | Programmer |
| UI text | TextMeshPro (UGUI) | TMP 3.2 via Unity UI 2.0; fonts `AST-FONT-001/002` | Crisp text, 150 % scaling | Programmer |
| 2D tools | Sprites + custom domain physics | No `Rigidbody2D`/`Physics2D` for gameplay; sprite renderers + sorting layers; `Game.Domain` fixed-point simulation | Determinism (`ASM-008`) | Programmer |
| Data format | ScriptableObjects + JSON | Design-time ScriptableObjects for catalogs; runtime stage data `stage-schema/1` JSON (importable to SO at build); save JSON | Designer workflow + validation | Programmer |
| Testing | Unity Test Framework | EditMode + PlayMode (NUnit 3); headless solver tests in EditMode | Automated regression | Programmer |
| Localization | Unity Localization 1.5 | Keyed string tables (`STR-*`), English launch | No baked text | Programmer |
| Addressables | Addressables 2.x | Groups `art_ui`, `art_env_c1..c4`, `art_char`, `art_obj`, `art_vfx`, `audio_sfx`, `audio_music`, `data_stages` | Memory control, unload rules | Programmer |
| Version control | Git + LFS | LFS for `.png`, `.psd`, `.wav`, `.ogg`, `.fbx` sources; `Library/` ignored | Team workflow | Producer |

Vendor naming: no ad SDK, ad network or mediation tool exists (`ASM-003`). Analytics, consent and crash/error handling sit behind interfaces (`IAnalytics`, `IConsentStore`); no vendor SDK is hard-wired into gameplay. Platform functions (store IAP) do not exist.

## 2. Architecture and key systems

Assembly/folder layers (`references/unity-production-standards.md`): `Game.Domain` (pure C#, no UnityEngine: `GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-HINT-01` helpers, save model), `Game.Application` (orchestration: `GAME-CORE-01`, `GAME-STAGE-01`, `GAME-TUT-01`, `GAME-SOLVER-01` in editor/CI), `Game.Infrastructure` (`GAME-SAVE-01`, `GAME-ANALYTICS-01`, `GAME-CONSENT-01`, `GAME-FLAGS-01`, file IO), `Game.Presentation` (`GAME-INPUT-01`, `GAME-UI-01`, `GAME-AUDIO-01`, `GAME-VFX-01`, `GAME-CAM-01`), `Game.Content` (ScriptableObjects, string tables, catalogs), `Game.Tests` (EditMode/PlayMode). Scene strategy: `Boot` persistent; `Gameplay` and `Cinematic` load additively on demand (`screens-and-ui.md` §10).

| System | Responsibilities | Interface / events | Failure and offline behaviour | Test hooks |
|---|---|---|---|---|
| `GAME-CORE-01` | Bootstrap, state machine `SYS-001..012`, pause/resume, app lifecycle, save-on-pause | `IAppStateMachine`, events `StateChanged` | Offline always; on background auto-pause + atomic save; resume exact | EditMode transition tests; PlayMode flow tests |
| `GAME-INPUT-01` | Touch/mouse/keyboard/gamepad → intents (`CTRL-01..12`), debounce, aim gesture, numeric aim sliders | `LaunchIntent`, `ToggleIntent`, `ArmIntent`, `UiNavIntent` | Works without any optional service; ignores input during modals | PlayMode input tests; device checks |
| `GAME-STAGE-01` | Load `stage-schema/1` JSON, validate fields/bounds/objects/echo sources, seed initial snapshot | `IStageLoader`, `StageDef`, `StageValidationReport` | Invalid stage → build-time validation failure + safe fallback error toast; no crash | EditMode validation on all 24 stages |
| `GAME-SLIDE-01` | Fixed-point Q16.16 60 Hz simulation with 2 substeps: launch, gravity, slopes, curves, surfaces, catch/reform, timeout, state hash | `SlideSimulation.Step(state, tickInput)` pure function | No Unity physics, no RNG; deterministic everywhere | EditMode unit/property tests; 100-run repeatability on 2 devices |
| `GAME-DEVICE-01` | Objects `OBJ-001..030`: triggers, switches, plates, slabs, barriers, bridges, waterfalls, movers, rotators, doors, exit, shards, zones, chain counter | `DeviceSystem.Evaluate(state, tick)` | Deterministic tick evaluation order; no rendering dependency | EditMode rule-table tests |
| `GAME-ECHO-01` | Memory Slab recording, armed echo start at tick 0, ghost overlap interactions, ancient timelines `ECHO-01..11`, capacity 2 | `EchoSystem.StartPlayback`, `EchoSampleAt(tick)` | Recording capped at 1440 ticks; invalid/empty arm rejected with cue | EditMode timeline tests; PlayMode ghost tests |
| `GAME-SOLVER-01` | Headless replay of `solution.steps`, hint consistency check, echo timeline validation, shard reachability report (editor/CI only, stripped from release) | `StageSolver.Solve(stageJson)` | Fails the build on any unsolved stage | CI stage-validation test; EditMode solver tests |
| `GAME-SAVE-01` | Versioned JSON save, atomic write (temp + replace), backup copy, corruption recovery, migration chain | `ISaveService.Load/Save`, `SaveDataV1..` | Corrupt main → backup; both corrupt → `SCR-SYS-07`; never crashes; no cloud save | EditMode save/migration/corruption tests; device kill tests |
| `GAME-UI-01` | Screen stack, popups, back handling, focus/tab order, debounce, safe-area, text scaling | `IUINavigator`, `ShowScreen`, `ShowPopup` | No network dependencies; layout fallbacks for extreme aspect ratios | PlayMode navigation + layout tests |
| `GAME-AUDIO-01` | SFX pool (24 voices, priority steal), music layers, crossfades, ducking, quiet dip, focus handling, haptics gate | `IAudioService`, `PlaySfx(id, variant)`, `SetLayer` | Mute/sound-off fully functional; audio device missing → silent no-crash | PlayMode audio tests; sound-off playthrough |
| `GAME-VFX-01` | Pooled particles/trails/rings (≤ 120 sprites), combo step FX, reduced-motion static substitutes | `IVfxService.Play(id, pos)` | Off-screen/paused → paused; reduced motion → static sprites | Pooling and perf tests |
| `GAME-CAM-01` | Horizontal follow pan (≤ 384 px), 0.15 s smoothing, stage intro, chapter transition | `ICameraRig.Follow`, `SnapTo` | Reduced motion → fixed whole-stage view | PlayMode camera tests |
| `GAME-TUT-01` | Coach prompts `TUT-001..016`, highlight targets, skip, replay, flags | `ITutorialService.Evaluate(stageState)` | Never blocks input; flags saved | PlayMode tutorial tests |
| `GAME-HINT-01` | 3-tier hint content from stage data + validated solution; auto-assist threshold (3 failed runs) | `IHintService.GetHint(stageId, tier)` | Hints always available, free | EditMode hint consistency tests |
| `GAME-ANALYTICS-01` | 25-event schema, consent gate (off default), queue cap 500, dedupe, offline retry, sanitisation | `IAnalytics.Track(name, params)` | No events before consent; queue dropped at cap; refusal harmless | Event-recorder adapter tests |
| `GAME-CONSENT-01` | Analytics consent state, withdrawal, queue deletion, persistence | `IConsentStore.Get/Set` | Default off; withdrawal deletes queue | EditMode/PlayMode consent tests |
| `GAME-FLAGS-01` | Local flags: analytics adapter enabled, tips reset, stage-data version; kill-switch defaults | `IFlags.Get/Set` | Safe defaults if config missing/corrupt | EditMode config tests |
| `ORG-PIPE-01` | Build/publish tooling adopted later via `CONFIGURE` (`reuse-register.csv`) | CLI `pubpipe plan/audit/build` | Not a runtime dependency; verify mobile/desktop profiles at build start | Pipeline dry-run at milestone M0 |

Error codes (`ERR-*`): `ERR-STAGE-001` invalid stage JSON/schema, `ERR-STAGE-002` stage object/bounds violation, `ERR-STAGE-003` solution mismatch (build gate); `ERR-SAVE-001` write failure, `ERR-SAVE-002` corrupt save recovered from backup / both corrupt; `ERR-AUDIO-001` audio device unavailable (degrade silently); `ERR-UI-001` missing localization key (fallback to key text + log); `ERR-ANL-001` analytics queue full (drop oldest). All errors are sanitised (code + area only) for `ANL-022`/`ANL-023`.

## 3. Save system

- **Saved data (`save-schema/1`):** `schema_version: 1`; `progress` { `stages_completed: { LVL-01-01: {completed: bool, shards: [bool,bool,bool], best_runs: int} }`, `chapters_completed: []`, `unlocked_stage: string`, `final_choice: "pending"|"A"|"B"`, `epilogue_seen: "none"|"A"|"B"` }; `story` { `beats_seen: string[]`, `chapter_cards_seen: string[]` }; `settings` { `music: 0-100`, `sfx: 0-100`, `ui: 0-100`, `mute_all: bool`, `haptics: bool`, `reduced_motion: bool`, `high_contrast: bool`, `palette: "default"|"high_distinction"`, `captions: bool`, `text_size: 100|150`, `aim_mode: "drag"|"numbers"`, `fast_forward: "hold"|"toggle"` }; `tutorial` { `tutorial_complete: bool`, `seen_prompts: string[]` }; `consent` { `analytics: bool`, `decided_at: string|null` }; `assist` { `offered_in_stage: string|null`, `offered_count: int` }; `stats` { `hints_used_total: int`, `undos_total: int`, `restarts_total: int` }`.
- **When saved:** after every stage completion, setting change, consent change, tutorial flag change, story beat seen, and on app pause/background; debounced 250 ms for rapid settings changes.
- **Atomic write:** write `save.json.tmp` → flush → replace `save.json`; keep previous valid file as `save.json.bak`; max size 128 KB. **Corruption recovery:** load `save.json` → on parse/validation failure, rename to `save.json.corrupt` and load `save.json.bak` → if backup also fails show `SCR-SYS-07`.
- **Versioning and migration:** `schema_version` integer; `SaveMigrator.Migrate(json)` chain `v→v+1`. Example: a future `v1→v2` adding `achievements: []` produces defaults for old saves and validates the result; unknown future versions are rejected safely (load backup / fresh).
- **Device clock:** no timers, streaks, daily rewards or offline earnings exist; `decided_at` is informational only. Clock manipulation affects nothing.
- **Offline/no-cloud:** no account, no cloud save; reinstall does not restore progress. Stated in store listing/privacy notice.
- **Save tests:** kill mid-write, storage full, corrupted main, corrupted both, rapid saves, reinstall, future-version save, migration from v0 fixture (`TC-SAV-001..006`).

## 4. Determinism and repeatability

- **Approach:** deterministic custom simulation (`GAME-SLIDE-01` / `GAME-DEVICE-01` / `GAME-ECHO-01`) in `Game.Domain`, shared by runtime and `GAME-SOLVER-01`. Unity 2D/3D physics is **not used** for gameplay.
- **Numeric model:** Q16.16 fixed point, 60 Hz tick with 2 substeps, integer Newton `sqrt` (16 iterations), precomputed `SQRT1_2`, no RNG, deterministic ordering (row-major terrain, ascending `uid`/object index, echo source index).
- **Repeatability proof:** state hash (FNV-1a over fixed-point state) per tick; 10 documented stage/launch states replayed 100× on EditMode and on two device classes (low-end Android + desktop) — hashes identical (`TC-GP-001`, `TC-PRF-003`).
- **Solver parity:** `GAME-SOLVER-01` replays each stage's `solution.steps` through the same domain code and must reach `Stage Complete` with zero tick tolerance; CI gate fails the build otherwise (`REQ-026`).
- **Settled/stuck/out-of-bounds:** settled = `GRIPPED` or 30 consecutive ticks with `|v| < 30 px/s`; stuck = 1440-tick run timeout → safe-return; out-of-bounds = centre `y > 1152 px` or outside grid horizontally → catch.
- **Low FPS / resume:** tick accumulator, max 4 catch-up ticks per rendered frame; excess ticks simulated on following frames before rendering resumes (result unchanged); resume restores the exact fixed-point state + tick.
- **Max bodies:** 1 Nivo + 2 echoes + ≤ 30 objects + ≤ 120 pooled VFX sprites (`ASM`).

## 5. Performance budgets

All values `ASM` starting budgets; validate on real devices with the release build.

| Metric | Low-end Android (2 GB RAM) | Mid Android | High Android | Desktop (Win/macOS) | Notes |
|---|---|---|---|---|---|
| Target FPS | 60 target, never below 30 | 60 | 60 | 60 | 30-minute soak stable |
| Draw calls | ≤ 80 | ≤ 100 | ≤ 120 | ≤ 150 | SRP batcher, atlases |
| Working memory | ≤ 650 MB | ≤ 800 MB | ≤ 1.0 GB | ≤ 1.2 GB | Peak during LVL-04-06 |
| Texture memory | ≤ 96 MB | ≤ 128 MB | ≤ 160 MB | ≤ 192 MB | Per-chapter atlases loaded on demand |
| Audio memory | ≤ 24 MB | ≤ 32 MB | ≤ 32 MB | ≤ 48 MB | Compressed music streams |
| Build / download size | ≤ 180 MB Android AAB (base) | — | ≤ 220 MB iOS | ≤ 250 MB desktop | Verify store limits (`POL-007`, `POL-008`) |
| Cold start (launch → menu) | ≤ 4.0 s | ≤ 3.0 s | ≤ 2.5 s | ≤ 2.0 s | Splash min 1.2 s |
| Stage load (Begin → playable) | ≤ 1.2 s | ≤ 0.8 s | ≤ 0.6 s | ≤ 0.6 s | Target 0.8 s in `SCR-PLAY-01` edge rule |
| Restart stage | ≤ 0.6 s (target ≤ 1 s, `REQ-012`) | same | same | same | Re-simulates from snapshot |
| GC allocation per frame in gameplay | ≤ 0.5 KB (no per-frame allocs in hot path) | ≤ 0.5 KB | ≤ 0.5 KB | ≤ 0.5 KB | Pooled VFX/UI strings cached |
| Frame time (p95) | ≤ 22 ms | ≤ 17 ms | ≤ 17 ms | ≤ 16.7 ms | Profile LVL-04-06 + LVL-03-02 |
| 30-minute soak | No leaks, stable FPS, memory stable ±5 %, no thermal throttle crash | same | same | same | Required before release |
| Battery/heat check | Device warm ≤ 42 °C surface after 30 min on low-end (subjective/OS battery stats) | — | — | — | Measure at beta |

Memory-warning handling: unload non-current chapter art on `Application.lowMemory`; pause ambient particles. Stage data tiny (< 20 KB each).

## 6. Platform adaptation

| Platform | Build format and size rule | Session expectation | Features trimmed | Input | Save/lifecycle notes |
|---|---|---|---|---|---|
| Android (phone/tablet) | AAB (Play) via IL2CPP ARM64 (ARMv7 optional), minSdk 26, target API per `POL-002` | 10–20 min sessions (ASM-006); background pause | None (quality tier auto: particle budget low/mid/high) | Touch goal: drag aim + tap; numeric sliders in Settings | Atomic save on pause/background; kill-safe; low-memory callback; back button rules (`screens-and-ui.md` §1) |
| iOS (iPhone/iPad) | IPA via Xcode archive (arm64), iOS 15+; App Store Connect | same | None | Touch | Save in `Application.persistentDataPath`; audio respects silent switch; safe-area/notch; background pause |
| Windows / macOS desktop (direct download) | x64 build (zip/dmg), Windows 10 x64 / macOS 12+ | same | None | Mouse + keyboard (`CTRL-01`, `CTRL-12`), optional gamepad | Resizable window; focus loss pauses; save in `persistentDataPath`; no storefront fixed — add `POL` if one is chosen |

Policy notes: `POL-001`..`POL-010` in `registers/policy-register.md` (Google Play policies, Apple review, IARC, ESRB, PEGI, data safety, app privacy, store assets). "Verify current platform policy" at build/submission.

## 7. Build and release

- **Versioning:** semantic `MAJOR.MINOR.PATCH` + build number (`1.0.0+100`); artifact names `ice-slide-challenge-<platform>-<version>+<build>.<ext>`.
- **Build profiles:** `android-release` (AAB, IL2CPP ARM64, strip engine code, no debug), `ios-release` (IPA, arm64), `desktop-release` (x64). Keystore/signing keys kept in a secure vault outside the repo; never committed.
- **Reproducible build steps (CI):** (1) checkout with LFS; (2) restore Unity 6000.3 LTS cache; (3) compile + EditMode tests; (4) run `GAME-SOLVER-01` over all 24 stages (fail on any error); (5) validate stage schema/IDs/strings; (6) asset validation (dimensions/atlas rules); (7) PlayMode smoke on a headless runner; (8) build each profile; (9) size/lint check (fail on debug menu or analytics pre-consent strings); (10) upload artifact + test report. `ORG-PIPE-01` adopted later via `CONFIGURE` for packaging; mobile/desktop profiles verified at build start.
- **Release checklist:** all P0/P1 defects closed; smoke list (`test-notes.md` §7) passed on the release build; store assets/metadata ready; privacy/age rating complete; licence register verified; rollback plan = previous store build + local feature flags; crash-free ≥ 99.5 % gate post-launch.
- **Rollback / kill switches:** since the game is offline, rollback is a store re-release; local `GAME-FLAGS-01` can disable the analytics adapter (default off anyway) and reset tips; stage-data version gates content.
- **Debug/cheat menu (QA only):** F1 overlay in debug builds — unlock all stages, jump to stage/chapter, set final choice, grant shards, fast-forward run ×4, show state hash + tick, dump stage JSON, toggle reduced motion/colour-blind palettes quickly. **Release strip:** compiled out with `#if DEVELOPMENT_BUILD || UNITY_EDITOR`; CI string-check `TC-BLD-001` fails the release build if any cheat symbol or menu string is present.

## 8. Coding standards and hygiene

- Namespaces `IceSlide.Domain`, `IceSlide.Application`, `IceSlide.Infrastructure`, `IceSlide.Presentation`, `IceSlide.Content`, `IceSlide.Tests`; one type per file; no magic numbers (values from a `GameConstants`/stage data table); pure domain methods; no per-frame allocations in `Update`; pooled VFX; `IDisposable` for subscriptions; events unsubscribed on disable.
- Logging levels: `Log`, `Warning` (dev only); never log personal data, paths or tokens; error logs carry `ERR-*` codes only.
- Git: feature branches, PR review, commit messages describe intent; LFS for large binaries; Decision Log for architecture decisions; third-party package list with versions in the licence register (all Unity packages under the Unity Companion Licence — verify).
- No network code at launch; no analytics vendor named; adapter behind `IAnalytics`.

## 9. Technical acceptance criteria

- [x] Unity version, render pipeline, packages and reproducible build steps are recorded (§1, §7).
- [x] Every system has responsibility, interface, failure/offline behaviour and test hook (§2).
- [x] Optional services (analytics, consent, flags) sit behind interfaces that work offline; core gameplay never depends on them (§2; no ads/IAP/notifications exist).
- [x] Save is atomic with backup, version number and migration; clock manipulation handled (`N/A — no timed systems`) (§3).
- [x] Physics determinism approach is honest and testable (§4); repeatability tests planned (`TC-GP-001`, `TC-PRF-003`).
- [x] Performance budgets include 60 FPS target / 30 FPS floor, memory, load time, build size and a 30-minute soak (§5).
- [x] Platform adaptation table covers every target platform; policy entries exist (§6; `POL-001..010`).
- [x] Debug/cheat menu is listed and proved stripped from release (CI check, §7).
- [x] Multiplayer is `BLOCKED if requested` — not requested in the brief; no networking is designed (Gate 1 note).
- [ ] Budgets verified on devices — `HOLD` until a build and profiling exist (`test-notes.md` §6).
