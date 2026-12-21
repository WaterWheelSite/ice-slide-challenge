# Deliverable Manifest

Preset: **Standard** (ASM-001) · Date: 2026-12-21 · Output root: `C:\Work\ice-slide-challenge\.docs\gameplan\`
Status: Gate 1 (Checkpoint 1 — Profile). Gate 2–6 items are `Planned`; items for inactive modules are `N/A — reason`.

Status values: `Planned` / `Written` / `N/A` / `Blocked`.

For each artifact: ID, file, purpose, module, status, preset required?, owner, dependencies, acceptance criteria.

| ID | File | Purpose | Module | Status | Preset required | Owner | Dependencies | Acceptance criteria |
|---|---|---|---|---|---|---|---|---|
| DEL-001 | `GAME-DESIGN.md` | Master document rebuilt after each gate/batch | SKILL | Written (Gate 1 master snapshot; rebuilt after every step) | All | Claude | All written sections | Complete at each step |
| DEL-002 | `PROGRESS.md` | Gate/batch checklist, next action, open counts | SKILL | Written | All | Claude | Registers | Current after every step |
| DEL-003 | `profile.md` | Game Profile, classification axes, Experience Hypothesis, risks, smallest prototype | SKILL | Written | All | Claude | User brief, repo check | Gate 1 passes |
| DEL-004 | `module-activation.md` | Module Activation Report | SKILL | Written | All | Claude | `profile.md`, classification-and-module-routing | Every module has status + reason |
| DEL-005 | `reuse-register.csv` | Reuse audit | Reuse reference | Planned (Gate 2) | All | Claude | Repo inspection (org repos + local project) | Gate 2 passes; no component claimed without evidence |
| DEL-006 | `mechanics.md` | Core loop, sliding model, controls, rule table, objects, echo system, devices, tutorial, hints, undo, mechanics `MECH` | Mechanics | Planned (Gate 3 Batch A) | All | Claude | `profile.md`, dimension-and-camera-guide | Mechanics criteria pass (design); prototype criteria checked |
| DEL-007 | `reward-map.md` | Colour-combo ladder + reward rows `DM` | Game feel and reward | Planned (Batch A) | All | Claude | `mechanics.md`, reward-map template/schema | Every row complete with timing, level, reduced-motion version |
| DEL-008 | `ethics-audit.md` | Full `EQ-01`..`EQ-21` audit + Thank You Test + `ETH` rows | Ethics | Planned (Batch A; re-audit on build) | All | Claude | All design sections | Standard: full audit; all rows PASS (design) or FIX with owner/date/re-audit |
| DEL-009 | `test-notes.md` | Test cases `TC`, coverage map, playtest protocol, prototype scope/placeholders, Gate 4 `HOLD`, Gate 6 `HOLD` | QA | Planned (Batch D) | All | Claude | `registers/requirements.md`, quality-gates reference | Coverage per Standard preset; Gate 4 outcome honest (`HOLD` without test evidence) |
| DEL-010 | `screens-and-ui.md` | Screens `SCR`, flow, design tokens, typography, layout matrix, 2.5D look values, components, UI asset inventory, Unity UI plan | UI | Planned (Batch B) | Standard/Full | Claude | `mechanics.md` | UI criteria pass (design) |
| DEL-011 | `levels.md` | 4 chapters, 24 stages `LVL-*`, difficulty curve, stage data schema, Standard sample stages (5–10), content pipeline | Level design | Planned (Batch A) | If level content active (ACTIVE) | Claude | `mechanics.md`, ASM-005 | Standard sample count 5–10; machine validation `HOLD` until build |
| DEL-012 | `narrative.md` | Premise, world rules, cast, arc `STB`, mystery boxes, delivery table, state vars | Narrative | Planned (Batch A) | If active (ACTIVE) | Claude | User brief, ASM-012/013 | Narrative criteria pass |
| DEL-013 | `economy.md` | Currencies, balance, unlocks | Progression/economy | N/A — no currency, upgrades, shops or resource decisions in brief; linear chapter/stage unlock owned by `levels.md`; Echo Shards are optional narrative collectibles, not an economy | If active (NOT APPLICABLE) | — | — | — |
| DEL-014 | `simulation.md` | System model | Simulation | N/A — sliding physics is deterministic puzzle rules owned by `mechanics.md`; moving blocks/platforms are scripted puzzle devices, not an autonomous simulation model | If active (NOT APPLICABLE) | — | — | — |
| DEL-015 | `ai-procedural.md` | AI/generation spec | AI/procedural | N/A — all 24 stages handcrafted; no procedural generation or adaptive opponent | If active (NOT APPLICABLE) | — | — | — |
| DEL-016 | `art-assets.md` | Art direction, 2.5D look application, surface/echo kit, asset contract, full register `AST-*`, budgets, placeholder policy | Art and asset pipeline | Planned (Batch B) | Standard/Full | Claude | `profile.md`, ASM-016 | Art criteria pass (design) |
| DEL-017 | `animation-audio.md` | `ANM-*`, SFX, `MUS-*`, `HAP-*`, mixer/loudness/sound-off, reduced-motion list | Animation/Audio | Planned (Batch B) | If active (ACTIVE) | Claude | `mechanics.md`, `art-assets.md` | Animation/audio criteria pass (design) |
| DEL-018 | `monetization.md` | Ads, IAP, live ops | Monetization | N/A — assumed premium one-off (ASM-003, OQ-002); no ads, IAP, events or live ops | If active (NOT APPLICABLE) | — | — | — |
| DEL-019 | `retention.md` | Retention layers and guardrails | Retention | N/A — story-driven premium adventure; no daily loop, streaks or notifications requested | If active (NOT APPLICABLE) | — | — | — |
| DEL-020 | `technical-plan.md` | Unity baseline, deterministic sliding simulation, echo timeline, data-driven stages, headless solver, save v1 + migration, budgets, platforms, build/CI, cheats | Unity engineering | Planned (Batch D) | Standard/Full | Claude | `mechanics.md`, unity-production-standards | Technical criteria pass (design); budgets `HOLD` on devices |
| DEL-021 | `accessibility-localization.md` | Measurable a11y rules (contrast, colour-blind, sound-off, reduced motion, text scaling, flash limits, touch 48 dp, keyboard, screen reader), launch languages, string workflow | Accessibility | Planned (Batch D) | Standard/Full | Claude | `references/ethics.md` rule 13 | A11y criteria pass (design); tests `HOLD` |
| DEL-022 | `analytics-privacy.md` | Consent-gated events `ANL-*`, funnels/KPIs, decision rules, technical health | Analytics | Planned (Batch C) | Standard/Full if active (ACTIVE) | Claude | REQ-022, ethics rule 14 | Analytics criteria pass (design) |
| DEL-023 | `release-legal.md` | Policy summary, MVP scope/cut list/backlog, roles, milestones, budget assumptions, store assets/copy/video/screenshots, soft launch, 90-day plan, privacy/data inventory, licence register `LIC-*`, IP clearance, incidents | Release/Legal | Planned (Batch D) | Standard/Full | Claude | ASM-002/004/015, all modules | Release criteria pass (design); trademark check & legal sign-off pending |
| DEL-024 | `asset-engine.md` | Asset generation prompts for every asset, in batches + source-only tables; coverage audit | Asset prompts | Planned (final deliverable after all IDs stable) | All (mandatory) | Claude | All asset IDs | Coverage audit PASS; zero missing prompts |
| DEL-025 | `registers/*` — `requirements.md` (26, Draft), `id-registry.md`, `assumptions.md` (17), `decision-log.md` (5), `open-questions.md` (14), `risk-register.md` (14), `policy-register.md` (10), `traceability.csv` (planned, Gate 5) | Requirements, IDs, assumptions, decisions, OQs, risks, policy, traceability | SKILL | Written (Gate 1 registers; `traceability.csv` Planned for Gate 5) | Per preset (Standard: core requirements) | Claude | All sections | Current after every step; IDs resolve everywhere |
| DEL-026 | `README.md` | Public repo front page (status, links to master document and progress) | SKILL (repo hygiene) | Written | Not a package file (repo hygiene) | Claude | `GAME-DESIGN.md`, `PROGRESS.md` | Accurate, links resolve |

Rules:
- Omitted deliverables are marked `N/A — reason`, never blank.
- No empty placeholder files were created for future steps; planned items are listed here and in `PROGRESS.md` until delivered.
- `.gitignore` at the repo root is repository hygiene (Unity/build/OS ignores for the future Unity project), not a package deliverable.
