# Ice Slide Challenge — The Frozen Echo

Game design and build package for **Ice Slide Challenge — The Frozen Echo**, a 2.5D story-driven adventure puzzle about Nivo, a young snow fox who cannot stop on magical ice and learns to use momentum as a language with a frozen world that remembers.

- **Status:** Design baseline signed off 2026-12-21 — user confirmed all assumed defaults (DEC-020). Design package complete (Checkpoints 1–3). Gate 4 prototype result: `HOLD — awaiting prototype test results` (`OQ-014`). Gate 6 release readiness: `HOLD — verification pending`. No Unity build, device test, playtest, profiling, age rating or legal sign-off is claimed.
- **Build (M0 build gate, started 2026-12-21):** Unity 6000.3 LTS + URP 2D project scaffold in `unity/IceSlideChallenge/` (shared Domain/Application C# core, greybox IMGUI presentation, editor scene builder/validator, EditMode tests); headless domain harness in `tools/DomainHarness/` — **19/19 rule checks PASS, 10/10 Standard sample stages validate and solve** (LVL-01-01 tick 94, 01-04 tick 127, 02-01 tick 67, 02-04 tick 93, 03-01 tick 114, 03-02 tick 257, 03-04 tick 192, 03-05 tick 59, 04-02 tick 102, 04-06 tick 105). Unity editor compile/Play Mode and the Round 1 5-player playtest are still pending. Details: [`.docs/build/BUILD-LOG.md`](.docs/build/BUILD-LOG.md); how to open/run: [`unity/README.md`](unity/README.md).
- **Master document:** [`.docs/gameplan/GAME-DESIGN.md`](.docs/gameplan/GAME-DESIGN.md)
- **Progress, next actions and open items:** [`.docs/gameplan/PROGRESS.md`](.docs/gameplan/PROGRESS.md)
- **Package root:** `.docs/gameplan/`

The design package follows the WaterWheel gameplay design workflow: Profile → Reuse audit → Design → Prototype result → Release readiness. It contains the game profile, mechanics, reward map, ethics audit, 24-stage content plan, narrative, UI, art, animation/audio, analytics/privacy, Unity technical plan, accessibility/localization, 115 test cases, release/legal plan, traceability registers, and `asset-engine.md` (280 generated asset prompts + 108 procedural animation rows; coverage PASS — zero missing prompts).

## Run the headless checks (no Unity required)

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools\DomainHarness\run.ps1
```

## Next step

Open `unity/IceSlideChallenge` in Unity 6000.3 LTS, run **Ice Slide → Validate Stages + Solver Replay**, build the greybox scene (**Ice Slide → Build Greybox Scene**) and play P1/P2; then run the Round 1 5-player playtest (`.docs/gameplan/test-notes.md` §5) to convert Gate 4 from `HOLD`.
