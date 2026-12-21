# Ice Slide Challenge — The Frozen Echo

Complete game design and build plan for **Ice Slide Challenge — The Frozen Echo**, a 2.5D story-driven adventure puzzle about Nivo, a young snow fox who cannot stop on magical ice and learns to use momentum as a language with a frozen world that remembers.

This repository contains the design and production plan produced with the WaterWheel gameplay design workflow (`/gameplay`, Standard preset) — **design and build plan documents only; no game code or build artifacts**.

- **Status:** Design baseline signed off 2026-12-21 — user confirmed all assumed defaults (DEC-020). Design package complete (Checkpoints 1–3). Gate 4 prototype result: `HOLD — awaiting prototype test results` (`OQ-014`). Gate 6 release readiness: `HOLD — verification pending`. No build, device test, playtest, profiling, age rating or legal sign-off is claimed.
- **Scope (DEC-025):** The user requested only the complete design and build plan, not code; earlier prototype code artifacts were removed from `main`. The build plan itself lives in `technical-plan.md`, `release-legal.md` (milestones, roles, budget, store, soft launch, 90-day plan) and `test-notes.md` (prototype scope and playtest protocol).
- **Master document:** [`.docs/gameplan/GAME-DESIGN.md`](.docs/gameplan/GAME-DESIGN.md)
- **Progress, next actions and open items:** [`.docs/gameplan/PROGRESS.md`](.docs/gameplan/PROGRESS.md)
- **Package root:** `.docs/gameplan/`

## What the package contains

The workflow runs Profile → Reuse audit → Design → Prototype result → Release readiness. The package includes:

- **Profile and routing:** `profile.md`, `module-activation.md` (18 ACTIVE / 5 N/A / 0 BLOCKED), `reuse-register.csv`.
- **Core play and content:** `mechanics.md` (deterministic fixed-point sliding model, 9 surfaces, 30 object IDs, echo rules), `levels.md` (24 stages across 4 chapters — 10 full samples, 14 compact specs — 11 echo timelines `ECHO-01..011`, `stage-schema/1`, machine-readable examples in `data/stages/`), `narrative.md` (5 characters, 35 story beats, final dilemma and two epilogues), `reward-map.md` (26 reward rows), `ethics-audit.md` (34 rows, all PASS at design).
- **Presentation:** `screens-and-ui.md` (19 screens, 40 UI assets), `art-assets.md` (150 art IDs), `animation-audio.md` (131 animations, 59 SFX base IDs / 95 files, 14 music, 7 haptics), `asset-engine.md` (280 generated asset prompts + 108 procedural rows; coverage PASS — zero missing prompts).
- **Technical and build plan:** `technical-plan.md` (Unity 6000.3 LTS + URP 2D architecture, systems `GAME-*`, save, budgets, build pipeline), `accessibility-localization.md`, `test-notes.md` (115 test cases, prototype P1/P2 definition, Round 1 playtest protocol, Gate 4/6 checklists), `release-legal.md` (MVP scope, RACI, milestones M0–M7, budget assumptions, store copy, soft launch, 90-day plan, privacy/data inventory, licence register `LIC-001..014`), `analytics-privacy.md` (25 consent-gated events).
- **Registers:** `registers/requirements.md` (33), `id-registry.md`, `assumptions.md` (17 confirmed), `decision-log.md` (25), `open-questions.md` (13 resolved, `OQ-014` open), `risk-register.md` (14), `policy-register.md` (10), `traceability.csv` (183 rows).

## Next step

Hand the build plan to the team: start milestone M0 (create the Unity 6000.3 LTS + URP 2D project, CI skeleton, stage importer), build the 2-day greybox prototype P1/P2, then run the Round 1 5-player playtest (`.docs/gameplan/test-notes.md` §5) to convert Gate 4 from `HOLD`.
