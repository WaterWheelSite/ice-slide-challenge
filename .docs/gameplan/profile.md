# Game Profile

Schema: `schemas/game-profile.schema.json`
Profile version: 1.0 (Gate 1) · Date: 2026-12-21

## Identity
- Working title: **Ice Slide Challenge — The Frozen Echo**
- One-line concept: A story-driven 2.5D side-scrolling momentum-puzzle adventure in which Nivo, a young snow fox who cannot stop on magical ice, learns to turn unstoppable sliding into a language with a frozen world that remembers — redirecting momentum through curves, slopes and friction surfaces, and replaying movement echoes to rescue his frozen village and discover what the ancient ice keeps buried beneath the mountains.
- Source material / reference: User brief "Ice Slide Challenge — The Frozen Echo" (FACT-USER, 2026-12-21). No other source material supplied.
- Repository: `WaterWheelSite/ice-slide-challenge` (public, created 2026-12-21; DEC-002). No pre-existing repo for this game was found in the organization (73 org repos checked via GitHub API before creation, FACT-PROJECT; only `ice-cream-shop` and `snowball-rally` matched ice/snow/slide/echo names and neither is this game).
- Profile version: 1.0
- Status: design baseline signed off — Gates 1–3/5 and Checkpoint 3 handoff complete; user confirmed all assumed defaults 2026-12-21 (DEC-020). Gate 4 `HOLD — awaiting prototype test results`; Gate 6 `HOLD — verification pending`.

## Experience

### Player Needs Profile (owner: `references/player-experience-principles.md`)
- Primary player types: **explorer** (what is the frozen wave, who built the ancient mechanism, what does each echo remember, what lies beneath the eternal ice?) and **mastery seeker** (the "aha" of reading a momentum route, choosing angle and power, and chaining redirects and echoes to land precisely).
- Secondary player types: **relaxer** (calm, atmospheric, untimed focus on beautiful frozen environments) and **narrative-immersed player** (relatedness with Nivo, the village trapped in ice, and the creatures preserved in the frozen world).
- Top three needs served:
  1. **Curiosity** — the mystery of the frozen wave, the ancient civilization and the buried creature the ice was built to imprison (ASM; Heuristic).
  2. **Competence** — deterministic, fair momentum puzzles where insight and planning come from the player's own reading of the stage and produce a visible "aha" chain (Research: self-determination; Heuristic: flow/sawtooth difficulty).
  3. **Relatedness / awe** — rescuing Nivo's village and "speaking" to a world that remembers through momentum echoes; the emotional pull of saving a world that might need to remain frozen (Limited/Heuristic: narrative transportation).
- Needs intentionally not targeted: social comparison or leaderboards, competitive urgency, FOMO/streaks, gambling-style variable rewards, spending-driven status.
- Why this player chooses this game: the twist that **momentum is a language** — the ice records movement and replays it as echoes, so every slide is both a physical commitment and a message to the world. Plus a beautiful 2.5D frozen world and no fail pressure.
- Thank You Test sentence: *"The player will be glad tomorrow that they played because each stage gave them a fair 'aha' about momentum and memory, the echoes felt earned like a conversation with the world, and they could stop at a clean point any time with no pressure to spend or hurry."* (`ETH`, re-checked in `ethics-audit.md` at Gate 3)

### Core experience
- Player fantasy: You are Nivo, a young snow fox who can ride magical ice at incredible speed — the one creature who can turn unstoppable momentum into a language and wake a frozen world's memories to rescue your village.
- Player promise: *"In a world where nothing can stop moving, every slide takes you closer to a forgotten truth — plan where you'll end up, and let the ice remember the rest."* Deterministic momentum-sliding puzzles in which the recorded past — your own echoes and ancient echoes — is a real, usable part of the solution, wrapped in an emotional mystery across four chapters.
- Core action: In a side-view 2.5D stage, read the ice surfaces, slopes, curved walls, friction/transformation zones, devices and echo slabs; plan a route; aim and launch Nivo (direction + power); redirect his momentum through curved ice walls, slopes and special surfaces; activate echo slabs so recorded movements replay as ghostly echoes; chain switches, ice barriers, pickups and a precision landing.
- Core rule: On frozen ground Nivo cannot stop or brake directly — he slides until a surface or stopper cancels his momentum. Launch direction and power, slope gravity, surface friction/boost, collision redirects and active echo replays fully determine his path and resting point (deterministic fixed-tick model, ASM-008). Ancient echo slabs replay recorded motion as ghostly echoes that can hold switches and trigger echo-sensitive mechanisms while the real Nivo takes another route (ASM-011; full rule table owned by `mechanics.md`, Gate 3).
- Core loop: **Read** the stage (surfaces, slopes, curves, devices, echo slabs, exits) → **Plan** a slide route and device/echo states → **Launch** Nivo (direction + power) → **Slide**: momentum carries, slopes accelerate, curves redirect, friction/boost zones transform speed, echoes replay → **Consequence**: switches activate, ice barriers break, bridges/platforms move, hidden objects are collected, Nivo lands on a grip pad or reaches the exit → **Feedback**: chain escalation, echo shimmer, landing payoff → **Next decision**: record and replay an echo, re-aim and relaunch, or move to the next stage.
- Win condition: Stage — all required objectives (switches, pressure plates, echo locks) are satisfied and Nivo reaches the Exit Crystal / final landing pad. Chapter — all stages solved plus the chapter-closing story beat. Game — Chapter 4's final decision is made and the epilogue resolves.
- Fail condition: **None by design (ASM-007).** Stages are untimed; an unsolved route is not a failure. Hazards (chasm, snowdrift, collapse, avalanche) return Nivo to the last grip surface or stage start with a gentle snow-puff reform and no penalty. UNDO, RESET and STAGE RESTART are always free. (Confirm against OQ-011.)
- Session length (target): 10–20 minutes = 2–4 stages plus one story beat (ASM-006).
- Intended emotional / cognitive experience: calm focus → curiosity about the frozen world → the "aha" of reading a momentum route and seeing an echo do its half → release and pride as the chain lands → warmth/closure at stage and chapter ends; across chapters, rising mystery and awe toward Chapter 4's decision about whether the world should stay frozen.
- Natural stopping point: the end of every solved stage (exit landing, echo archived, next-stage preview) and the end of every chapter (story beat).

## Classification (keep axes separate)

| Axis | Value | Source |
|---|---|---|
| Experience / genre (primary) | puzzle | FACT-USER ("Adventure Puzzle"); momentum puzzles are the core |
| Secondary genre influences | adventure, narrative, arcade/action-skill | FACT-USER ("2.5D Story-Driven Adventure Puzzle"; "Precision Landing"; "Chain Sliding") |
| Session model | level session, grouped into chapter sittings | ASM-006 |
| Content structure | 4 chapters containing handcrafted stages (levels) | FACT-USER (4 chapters); ASM-005 |
| Dimension | 2.5D | FACT-USER ("2.5D side-scrolling gameplay") |
| Camera | side-scrolling side view; perspective/parallax staging with cinematic camera transitions between stages and story shots | FACT-USER (2.5D side-scrolling); ASM |
| Art style | stylised, atmospheric, crystalline; 3D-looking characters in layered 2.5D frozen environments with reflective ice, snow, glowing crystals | FACT-USER |
| Asset representation | hybrid: 3D-rendered stylised characters and props on layered 2D side-view stage planes with dynamic light, reflections and ice shaders | ASM-016 (OQ-007) |
| Interaction model | aim-launch (direction + power), tap/select devices and echo slabs; no direct braking on open ice | FACT-USER; ASM-009 (OQ-004) |
| Narrative model | character-led linear cinematic with echo-memory and environmental storytelling; one final binary choice | FACT-USER; ASM-012 (OQ-005) |
| Complexity | layered (aim-launch → slopes/curved redirects → friction/transformation surfaces → moving/collapsing devices → self-recorded echo → ancient echoes → two-echo locks → multi-chain finale) | FACT-USER; ASM-011 |
| Platform | mobile first (iOS + Android, landscape, touch); secondary desktop (Windows/macOS) mouse + keyboard | ASM-002 (OQ-001) |
| Input | touch drag-aim-launch + tap; mouse + keyboard; gamepad optional later | ASM-002, ASM-009 |
| Business model | premium one-off purchase; no ads, no IAP, no live ops | ASM-003 (OQ-002) |
| Production scale | small (small team, 24 stages) | ASM-005, ASM-015 |
| Preset (Prototype / Standard / Full) | **Standard** | ASM-001 (OQ-003); default selection rule |

## Audience and constraints
- Intended audience / age band: 13+ teen and adult puzzle-adventure players; content family-safe, reading age 11+ (ASM-004; OQ-008). Not designed for young children in this package.
- Age / safety considerations: atmospheric frozen-world tension and a buried creature/avalanche threat, presented without gore or violence; no chat or user-generated content. Photosensitivity from ice glints, echo flashes and slow-motion payoffs is a P0 safety consideration (REQ-018). No purchases in-game under ASM-003; if monetization changes, child-protection and consent rules apply.
- Accessibility needs: never colour-only (surface classes, echo vs real, switches and exits carry shape/pattern/icon/name + sound back-up), photosensitivity-safe flash limits, reduced-motion mode for camera moves, parallax, snow particles, flash pulses and slow-motion, full sound-off play, subtitles and text-size 150%, large touch targets (≥ 48 dp), high contrast, screen-reader labels on menus. Exact measurable rules owned by `accessibility-localization.md` (Gate 3).
- Team / skills: small team — 1 game designer, 1 Unity programmer, 1–2 artists (2.5D/3D stylised), contract composer/SFX (ASM-015; OQ-006).
- Time / budget constraints: 14–18 weeks to content-complete for Standard scope (ASM-015; OQ-006).
- Technical constraints: Unity (URP 2D/2.5D lighting); deterministic fixed-tick kinematic sliding simulation on a fixed 2D gameplay plane (custom model, not engine physics); echo trajectory recording/playback timeline synchronised with devices; headless solver/simulator validates every stage; mobile memory and GPU budgets; save/resume; all content data-driven (ASM-008; full budgets owned by `technical-plan.md`, Gate 3).
- Reuse opportunities: FACT-PROJECT — the `WaterWheelSite` organization hosts 74 repos after this one was created, including `game-dev-unity-skills` ("Shared Unity game development skills, patterns and drag-and-drop framework for the WaterWheel games"), `unity-publishing-pipeline` ("Build-once, publish-everywhere pipeline for Unity casual games"), and sibling game repos such as `snowball-rally` and `spring-loaded`. None have been inspected in detail yet; all are Gate 2 reuse candidates. No local project assets exist beyond this package.

## Experience Hypothesis
"For curious puzzle-adventure players aged 13+ who enjoy atmospheric worlds and satisfying insight, Ice Slide Challenge — The Frozen Echo delivers the feeling of a snow fox who turns unstoppable momentum into a language with a frozen world that remembers, through aiming and launching deterministic slides, redirecting momentum with curves, slopes and friction surfaces, and replaying movement echoes to solve chained puzzles, and succeeds if, in a prototype playtest with 5 target players, at least 4 of 5 understand the goal of each of the first two stages unaided, at least 4 of 5 can explain without prompting that the echo replay is what solved the second stage, at least 4 of 5 want to play the next stage, median enjoyment is at least 4/5 and median perceived fairness is at least 4/5, with zero crashes or P0 blockers."

## Risks and unknowns
- The one thing that must be fun: the **"aha" of momentum as a language** — reading a stage, planning where a slide will end through slopes, curves and friction, and then using the ice's echo (your own recorded slide or an ancient echo) to do the other half of the job. If echoes are only cutscenes or slides feel like random bounces, the core differentiation fails.
- Largest design risk: momentum physics feels imprecise or unreadable (players cannot predict where they will end up), or the echo mechanic becomes a gimmick rather than the tool that solves puzzles. (RSK-001, RSK-002, RSK-003)
- Largest technical risk: a deterministic sliding simulation with curves, slopes, friction zones and devices whose behaviour matches the headless solver, plus synchronised echo recording/playback and co-existence with the real Nivo on mobile budgets with reflective ice and particles. (RSK-005, RSK-006, RSK-007)
- Assumptions (`ASM`): ASM-001..ASM-017 (see `registers/assumptions.md`).
- Open questions (`OQ`): OQ-001..OQ-014 (see `registers/open-questions.md`).

Key assumptions summary:
- ASM-001 Preset Standard (default rule) · ASM-002 mobile landscape + desktop · ASM-003 premium one-off · ASM-004 audience 13+ · ASM-005 4 chapters × 6 stages = 24 stages · ASM-006 session 10–20 min · ASM-007 no-fail untimed stages with safe return · ASM-008 deterministic fixed-tick kinematic sliding model · ASM-009 aim-and-launch control + device manipulation · ASM-010 four surface classes + echo state, never colour-only · ASM-011 both self-recorded and authored echoes, two-echo locks · ASM-012 binary final choice with two hopeful epilogues · ASM-013 no voice-over, subtitle-first · ASM-014 English-only launch, strings externalized · ASM-015 small team, 14–18 weeks · ASM-016 3D-rendered characters/props on layered 2.5D stage · ASM-017 optional Echo Shards (3 per stage, 72 total).

## Smallest prototype
- Smallest prototype that tests the fun and the two risks: a Unity 2.5D greybox vertical slice of **2 stages (~6–8 minutes)** with placeholder art (`TEMP-ASSET`) and one representative moment of the twist:
  - **Stage P1 "First Slide" (teach momentum, redirect and grip landing):** Nivo starts on a grip ledge above an icy slope; the player aims and launches him down the slope; a curved ice wall redirects him through a switch and onto a grip pad that stops him; the switch opens the exit gate. Teaches launch aiming, slope acceleration, curve redirect, grip landing, and the "cannot stop on ice" rule.
  - **Stage P2 "The Ice Remembers" (teach the self-recording echo — tests the fun and the design risk):** a pressure plate holds the exit gate open only while pressed, and the plate lies on a branch Nivo cannot both press and leave in one slide. An Echo Slab on the main run records Nivo's slide to a grip pad; the player then activates the slab so the recorded ghost Nivo replays the slide and holds the plate, while the real Nivo launches on the alternate route to reach the exit. The echo is the solution, not a cutscene.
  - Includes the full minimal flow: stage load, aim/launch preview, deterministic slide, echo record + replay, win feedback, UNDO/RESET/RESTART, pause, stage-complete moment with one echo-memory story beat, and quit/return.
- Success criteria (see `references/quality-gates-and-validation.md` Gate 4; all thresholds `ASM`):
  - ≥ 4 of 5 target players understand the goal of P1 unaided (observation, not prompting).
  - ≥ 4 of 5 can explain, unprompted, that the echo replay is what let them solve P2 (twist comprehension — added criterion for this game).
  - ≥ 4 of 5 want to play the next stage.
  - Median enjoyment ≥ 4/5; median perceived fairness ≥ 4/5.
  - Zero crashes, zero P0 blockers; input-to-feedback ≤ 100 ms observed/measured on the minimum target device class.
- Test method: moderated think-aloud playtest with 5 target players (13+, puzzle/adventure players), observation notes + 5-point enjoyment/fairness scale + short free-recall questions about the twist; participant consent, guardian consent for minors, no personal data stored (`test-notes.md`, Gate 3).
