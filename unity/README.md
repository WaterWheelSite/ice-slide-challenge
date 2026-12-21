# Ice Slide Challenge — Unity project (M0 build gate)

Unity **6000.3 LTS** + URP 2D project skeleton for the greybox prototype (Stages P1 = `LVL-01-01`, P2 = `LVL-02-01`).

## Layout

- `IceSlideChallenge/Assets/Scripts/Domain/` — pure C# deterministic core (`GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-SOLVER-01` helpers, `SelfTests`). No `UnityEngine` references (`IceSlide.Domain.asmdef` has `noEngineReferences: true`).
- `IceSlideChallenge/Assets/Scripts/Application/` — `StageJsonLoader` + `SimpleJson` (loads `stage-schema/1` JSON).
- `IceSlideChallenge/Assets/Scripts/Presentation/` — greybox MonoBehaviours: `GreyboxGameController`, `GreyboxRenderer` (IMGUI placeholder rendering), `GreyboxInput` (legacy Input Manager or Input System).
- `IceSlideChallenge/Assets/Editor/` — `StageImportMenu` (validate + solver replay), `GreyboxSceneBuilder` (builds `Assets/Scenes/Greybox.unity`).
- `IceSlideChallenge/Assets/Tests/EditMode/` — NUnit wrapper around `SelfTests` + prototype stage solver.
- `IceSlideChallenge/Assets/Data/Stages/` — runtime stage JSON for all 10 Standard sample stages (`LVL-01-01`, `01-04`, `02-01`, `02-04`, `03-01`, `03-02`, `03-04`, `03-05`, `04-02`, `04-06`); the greybox scene uses LVL-01-01 and LVL-02-01.
- `../tools/DomainHarness/` — headless harness that compiles the same Domain/Application sources with the in-box .NET Framework C# compiler and runs the checks (no Unity required).

## Headless checks (works on this machine)

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\DomainHarness\run.ps1
```

## In Unity (first open, on a machine with Unity 6000.3 LTS installed)

1. Open `unity/IceSlideChallenge` in Unity Hub with **6000.3 LTS** (verify/set the exact patch in `ProjectSettings/ProjectVersion.txt`; Unity will generate the remaining `ProjectSettings` and resolve `Packages/manifest.json` on first open).
2. Run **Ice Slide → Validate Stages + Solver Replay**.
3. Run **Ice Slide → Build Greybox Scene**, then open `Assets/Scenes/Greybox.unity` and press Play.
4. Run EditMode tests via Test Runner (`Window → General → Test Runner`) or `-runTests -testPlatform EditMode`.

Controls in the greybox: drag from Nivo to aim, release to launch; click `SLAB`/`ECHO` to arm; `Z` undo, `R` restart, `H` hint; buttons at the bottom switch between Stage P1 and Stage P2.

See `.docs/build/BUILD-LOG.md` for M0 status, measured results and what is still unverified.
