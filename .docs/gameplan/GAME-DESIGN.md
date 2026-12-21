# GAME-DESIGN — Ice Slide Challenge — The Frozen Echo

## 0. Document control

| Item | Value |
|---|---|
| Game title | **Ice Slide Challenge — The Frozen Echo** |
| Slug | `ice-slide-challenge` |
| Repository | `https://github.com/WaterWheelSite/ice-slide-challenge` (public, branch `main`) |
| Output root | `C:\Work\ice-slide-challenge\.docs\gameplan\` |
| Preset | **Standard** (ASM-001 — unconfirmed; OQ-003) |
| Package version | 0.1 (Gate 1 complete — Checkpoint 1 awaiting user review) |
| Date | 2026-12-21 |
| Mode | Checkpointed (not one-go mode) |
| Source material | User brief "Ice Slide Challenge — The Frozen Echo" (FACT-USER) |
| Evidence labels | `FACT-USER`, `FACT-PROJECT`, `MEASURED`, `ASM`, `PROPOSAL`, `DEC`, `OQ`, `RSK` (+ psychology strength Research / Limited / Heuristic) |
| Owning files | Each section file owns its rules; this file is the complete master snapshot rebuilt after every gate/batch. |
| Status line | **Gate 1 (Understand) complete — Checkpoint 1 awaiting user review. Gate 2–6 not started.** |

**Build state:** Gate 1 (Understand) is complete: `profile.md`, `module-activation.md`, registers, `deliverable-manifest.md` and this master snapshot exist. No reuse audit, design package, prototype, build, test run, playtest or legal sign-off exists yet, and none is claimed.

---

## 1. Executive summary

**Ice Slide Challenge — The Frozen Echo** is a story-driven **2.5D side-scrolling momentum-puzzle adventure** (puzzle primary + adventure/narrative/arcade-skill). In a forgotten Arctic kingdom, a mysterious frozen wave has turned the world into a sheet of magical ice: anything that touches the frozen ground loses its ability to stop moving. **Nivo**, a young snow fox from an isolated mountain village, discovers he can slide at incredible speed and redirect his momentum using special ice formations — but he cannot stop whenever he wants and must use the environment itself to control his momentum. The frozen world **records the movement of everything that has ever crossed it**: ancient ice surfaces replay previous movements as ghostly **echoes** (a previous version of Nivo, an ancient creature, a frozen avalanche), and two echoes can work together to unlock ancient doors. Across **4 chapters** — The Silent Village, The Slippery Forest, The Forgotten Motion, The Last Slide — Nivo rescues his village, uncovers the ancient civilization that controlled the frozen world, and learns that the frozen world is an ancient mechanism built to keep something buried beneath the mountains. In Chapter 4 he faces the dilemma that melting the ice could release the very creature it was created to imprison: *saving a world that might need to remain frozen*.

- **Core identity:** "In a world where nothing can stop moving, every slide takes you closer to a forgotten truth."
- **One thing that must be fun:** the "aha" of momentum as a language — planning where a slide will end, then using the ice's echo to do the other half of the job.
- **Largest design risk:** momentum physics feels imprecise/unreadable, or the echo becomes a gimmick instead of the tool that solves puzzles (RSK-001/002/003).
- **Largest technical risk:** deterministic sliding simulation (curves, slopes, friction, devices) agreeing with a headless solver, plus synchronised echo record/replay on mobile budgets with reflective ice and particles (RSK-005/006/007).
- **Smallest prototype:** Unity 2.5D greybox, 2 stages (~6–8 min): P1 "First Slide" (momentum + curve redirect + grip landing), P2 "The Ice Remembers" (self-recorded echo holds a plate while the real Nivo takes another route) → 5-player pass test (`test-notes.md`, Gate 3).
- **Business model (ASM):** premium one-off; no ads, no IAP, no live ops, no daily loop. **Platforms (ASM):** mobile landscape touch-first (Android/iOS) + desktop secondary.

---

## 2. Game Profile (owner: `profile.md`)

### 2.1 Needs and promise

| Field | Value |
|---|---|
| Player fantasy | You are Nivo, a young snow fox who can ride magical ice at incredible speed — the one creature who can turn unstoppable momentum into a language and wake a frozen world's memories to rescue your village. |
| Player promise | *"In a world where nothing can stop moving, every slide takes you closer to a forgotten truth — plan where you'll end up, and let the ice remember the rest."* |
| Core action | Read the stage; set devices and echo slabs; aim and launch Nivo (direction + power); redirect momentum through curved ice walls, slopes and friction surfaces; activate echoes; chain switches, barriers, pickups and a precision landing. |
| Core rule | On frozen ground Nivo cannot stop or brake directly — launch direction and power, slope gravity, surface friction/boost, collision redirects and active echo replays fully determine his path and resting point (deterministic fixed-tick model, ASM-008). Echo slabs replay recorded motion as ghostly echoes that can hold switches and trigger echo-sensitive mechanisms while the real Nivo takes another route (ASM-011). |
| Core loop | Read → Plan → Launch (direction + power) → Slide (slopes, curves, friction, echoes) → Consequence (switches, barriers, bridges, pickups, landing) → Feedback (chain escalation, echo shimmer, landing payoff) → Next decision (record/replay an echo, re-aim, or next stage). |
| Win | Stage: required objectives met and Nivo reaches the Exit Crystal / final landing pad. Chapter: all stages + closing beat. Game: Chapter 4 final decision + epilogue. |
| Fail | None by design (ASM-007): untimed, no-fail; hazards return Nivo to the last grip surface or stage start with a gentle snow-puff reform and no penalty; UNDO/RESET/RESTART always free. |
| Session | 10–20 min = 2–4 stages + one story beat (ASM-006). |
| Natural stopping point | End of every solved stage (exit landing, echo archived, next-stage preview) and end of every chapter (story beat). |
| Needs (top 3) | Curiosity (mystery of the frozen wave, ancient mechanism and buried creature), Competence (fair momentum "aha"s), Relatedness/awe (saving the village; speaking to a world that remembers). Not targeted: competition, urgency/FOMO, gambling-style rewards, spending status. |
| Thank You Test | *"The player will be glad tomorrow that they played because each stage gave them a fair 'aha' about momentum and memory, the echoes felt earned like a conversation with the world, and they could stop at a clean point any time with no pressure to spend or hurry."* |

### 2.2 Classification (axes separate)

| Axis | Value |
|---|---|
| Genre (primary / secondary) | puzzle / adventure, narrative, arcade-skill |
| Session model | level session grouped into chapter sittings |
| Content structure | 4 chapters of 6 handcrafted stages each (24) (ASM-005) |
| Dimension | **2.5D** (hybrid: 3D-rendered stylised characters/props as sprites on layered 2D side-view stage planes; no runtime 3D gameplay meshes; ASM-016) |
| Camera | side-scrolling side view, perspective/parallax staging, cinematic transitions |
| Art style | stylised, atmospheric, crystalline; reflective ice, snow particles, glowing crystals; 2.5D soft-3D look |
| Interaction | aim-launch (direction + power), tap/select devices and echo slabs; no direct braking on open ice (ASM-009) |
| Narrative model | character-led linear cinematic with echo-memory and environmental storytelling; one final binary choice (ASM-012) |
| Complexity | layered (launch → slopes/curves → friction/transformation → moving/collapsing devices → self-echo → ancient echoes → two-echo locks → multi-chain finale) |
| Platform / input | mobile landscape touch-first (Android/iOS) + desktop Windows/macOS mouse/keyboard (ASM-002; OQ-001) |
| Business model | premium one-off; no ads/IAP/live ops (ASM-003; OQ-002) |
| Production scale / preset | small team, small scale; **Standard** preset (ASM-001, ASM-015; OQ-003, OQ-006) |
| Audience | 13+ teen/adult puzzle-adventure players; family-safe; reading age 11+ (ASM-004; OQ-008) |

### 2.3 Experience Hypothesis (falsifiable)

> "For curious puzzle-adventure players aged 13+ who enjoy atmospheric worlds and satisfying insight, Ice Slide Challenge — The Frozen Echo delivers the feeling of a snow fox who turns unstoppable momentum into a language with a frozen world that remembers, through aiming and launching deterministic slides, redirecting momentum with curves, slopes and friction surfaces, and replaying movement echoes to solve chained puzzles, and succeeds if, in a prototype playtest with 5 target players, at least 4 of 5 understand the goal of each of the first two stages unaided, at least 4 of 5 can explain without prompting that the echo replay is what solved the second stage, at least 4 of 5 want to play the next stage, median enjoyment is at least 4/5 and median perceived fairness is at least 4/5, with zero crashes or P0 blockers."

### 2.4 Audience and constraints

- **Audience:** 13+ teen and adult puzzle-adventure players; family-safe, reading age 11+ (ASM-004; OQ-008).
- **Safety:** atmospheric frozen-world tension and a buried creature/avalanche threat without gore or violence; no chat or user-generated content; photosensitivity from ice glints, echo flashes and slow-motion is a P0 safety concern (REQ-018); no purchases in-game under ASM-003.
- **Accessibility needs:** never colour-only; photosensitivity-safe flash limits; reduced-motion mode; full sound-off play; subtitles and 150% text; touch targets ≥ 48 dp; high contrast; screen-reader labels on menus (exact rules owned by `accessibility-localization.md`, Gate 3).
- **Team / time:** small team (1 designer, 1 Unity programmer, 1–2 artists, contract composer/SFX); 14–18 weeks to content-complete at Standard scope (ASM-015; OQ-006).
- **Technical constraints:** Unity (URP 2D/2.5D); deterministic fixed-tick kinematic sliding simulation on a fixed 2D gameplay plane; echo trajectory recording/playback timeline; headless solver validates every stage; mobile memory/GPU budgets; save/resume; data-driven stages (ASM-008; full budgets owned by `technical-plan.md`, Gate 3).
- **Reuse opportunities:** FACT-PROJECT — `WaterWheelSite` hosts 74 repos after this one was created, including `game-dev-unity-skills`, `unity-publishing-pipeline`, and sibling game repos such as `snowball-rally` and `spring-loaded`. None inspected yet; all are Gate 2 reuse candidates. No local project assets exist beyond this package.

### 2.5 Risks and unknowns

- **The one thing that must be fun:** the "aha" of momentum as a language — planning where a slide will end through slopes, curves and friction, and using the ice's echo (your own recorded slide or an ancient echo) to do the other half of the job.
- **Largest design risk:** momentum physics feels imprecise or unreadable, or the echo mechanic becomes a gimmick rather than the tool that solves puzzles (RSK-001, RSK-002, RSK-003).
- **Largest technical risk:** deterministic sliding simulation with curves, slopes, friction zones and devices that agrees with the headless solver, plus synchronised echo recording/playback and co-existence with the real Nivo on mobile budgets with reflective ice and particles (RSK-005, RSK-006, RSK-007).

Key assumptions summary: ASM-001 Preset Standard · ASM-002 mobile landscape + desktop · ASM-003 premium one-off · ASM-004 audience 13+ · ASM-005 4 chapters × 6 stages = 24 stages · ASM-006 session 10–20 min · ASM-007 no-fail untimed stages with safe return · ASM-008 deterministic fixed-tick kinematic sliding model · ASM-009 aim-and-launch control + device manipulation · ASM-010 four surface classes + echo state, never colour-only · ASM-011 self-recorded + authored echoes, two-echo locks · ASM-012 binary final choice with two hopeful epilogues · ASM-013 no voice-over, subtitle-first · ASM-014 English-only launch, strings externalized · ASM-015 small team, 14–18 weeks · ASM-016 3D-rendered characters/props on layered 2.5D stage · ASM-017 optional Echo Shards (3 per stage, 72 total).

### 2.6 Smallest prototype

- **Scope:** Unity 2.5D greybox vertical slice of **2 stages (~6–8 minutes)** with placeholder art (`TEMP-ASSET`) and one representative moment of the twist:
  - **Stage P1 "First Slide"** (teach momentum, redirect and grip landing): Nivo launches from a grip ledge down an icy slope; a curved ice wall redirects him through a switch onto a grip pad that stops him; the switch opens the exit gate.
  - **Stage P2 "The Ice Remembers"** (teach the self-recording echo — tests the fun and the design risk): a pressure plate holds the exit gate open only while pressed, and the plate lies on a branch Nivo cannot both press and leave in one slide. An Echo Slab on the main run records Nivo's slide to a grip pad; activating the slab replays the recorded ghost Nivo, which holds the plate while the real Nivo launches on the alternate route to the exit.
  - Full minimal flow: stage load, aim/launch preview, deterministic slide, echo record + replay, win feedback, UNDO/RESET/RESTART, pause, stage-complete moment with one echo-memory story beat, quit/return.
- **Success criteria** (Gate 4; all thresholds `ASM`): ≥ 4 of 5 understand the goal of P1 unaided; ≥ 4 of 5 explain unprompted that the echo replay solved P2 (added twist-comprehension criterion); ≥ 4 of 5 want the next stage; median enjoyment ≥ 4/5; median perceived fairness ≥ 4/5; zero crashes/P0 blockers; input-to-feedback ≤ 100 ms on the minimum target device.
- **Test method:** moderated think-aloud playtest with 5 target players (13+), observation notes + 5-point enjoyment/fairness scale + free-recall questions about the twist; participant consent, guardian consent for minors, no personal data stored (`test-notes.md`, Gate 3).

---

## 3. Module Activation Report (owner: `module-activation.md`)

Preset Standard · **ACTIVE 18 · NOT APPLICABLE 5 · BLOCKED 0**

| Module | Status | Reason (short) |
|---|---|---|
| Game understanding and profile | ACTIVE | Core Gate 1 profile, hypothesis, classification |
| Mechanics and interaction | ACTIVE | Core momentum sliding, aim-launch, surfaces, devices, echoes, controls, tutorial, hints, undo |
| UI and screens | ACTIVE | Screens, tokens, design system, Unity UI plan |
| Player experience | ACTIVE | Always loaded; needs and rationale |
| Prototype and validation | ACTIVE | Always loaded; Gate 4 test protocol |
| Reuse audit | ACTIVE | Always loaded; Gate 2 pending |
| Technical architecture | ACTIVE | Unity plan, deterministic sliding simulation, echo timeline, solver, save, budgets |
| Art and asset pipeline | ACTIVE | 2.5D frozen direction, asset contract, register |
| QA and playtesting | ACTIVE | Test cases, playtest protocol |
| Accessibility and localization | ACTIVE | Measurable a11y rules; launch languages |
| Ethics | ACTIVE | Full audit `EQ-01`..`EQ-21` |
| Game feel and reward | ACTIVE | Colour combo, reward map `DM` |
| Level and content design | ACTIVE | 24 stages, Standard sample stages, data schema |
| Narrative and world | ACTIVE | Premise, cast, `STB`, Chapter 4 final decision |
| Progression and economy | NOT APPLICABLE | No currency/upgrades/shops/resources; linear unlock in `levels.md`; Echo Shards are narrative collectibles |
| Simulation and systems | NOT APPLICABLE | Sliding physics is deterministic rules in `mechanics.md`; devices are scripted puzzle elements |
| AI and procedural systems | NOT APPLICABLE | All stages handcrafted; no procedural generation or adaptive opponent |
| Animation and audio | ACTIVE | Nivo + creatures, slide/echo VFX, SFX, music, haptics |
| Monetization and live ops | NOT APPLICABLE | Premium one-off (ASM-003/OQ-002): no ads, IAP, events, live ops |
| Retention | NOT APPLICABLE | Story-driven premium adventure; no daily loop/streaks/notifications |
| Analytics and privacy | ACTIVE | Minimal consent-gated funnel analytics |
| Release and legal | ACTIVE | Standard checklist: policy, store, legal, production |
| Asset prompts | ACTIVE | Mandatory `asset-engine.md` — zero missing prompts at coverage audit |

Multiplayer/network/social: not requested; no module exists; not designed.

---

## 4. Registers snapshot (Gate 1)

### 4.1 Assumptions (`ASM-001`..`ASM-017`, all Open)

| ASM ID | Assumption / value | Validation plan | Status |
|---|---|---|---|
| ASM-001 | Preset = **Standard** (5–10 sample stages, full active-module package, full ethics audit, core-requirement traceability). | Confirm with user (OQ-003) at Checkpoint 1. | Open |
| ASM-002 | Platforms = mobile first (iOS 15+, Android 8+, landscape, touch) + secondary desktop (Windows/macOS, mouse + keyboard); min device class = 2 GB RAM Android phone. | Confirm with user (OQ-001) before Checkpoint 2. | Open |
| ASM-003 | Business model = premium one-off purchase; no ads, no IAP, no live ops. | Confirm with user (OQ-002) before Checkpoint 2; re-run routing if changed. | Open |
| ASM-004 | Audience = 13+ teen/adult puzzle-adventure players; content family-safe; reading age 11+. | Confirm with user (OQ-008). | Open |
| ASM-005 | Content scope = 4 chapters × 6 stages = **24 stages**; stage play length 2–6 min (median 3.5 min). | Review in `levels.md`; confirm with user (OQ-006) at Checkpoint 2. | Open |
| ASM-006 | Session length target = 10–20 min (2–4 stages + one story beat). | Playtest timing in Gate 4; confirm at Checkpoint 2. | Open |
| ASM-007 | Stages are untimed and no-fail; hazards return Nivo to the last grip surface or stage start with no penalty; UNDO, RESET and STAGE RESTART always free and unlimited. | Confirm with user (OQ-011); playtest fairness score. | Open |
| ASM-008 | Sliding model = deterministic fixed-tick (60 Hz) kinematic 2D simulation owned by the game (not engine physics): launch direction + power, gravity along slope tangent, per-surface friction/boost multipliers, elastic redirects on curved ice walls, speed cap `v_max`; identical state + input → identical trajectory; headless solver validates every stage. | Validate with prototype + solver tests; record as DEC at Gate 3. | Open |
| ASM-009 | Control model = aim-and-launch from grip surfaces (direction + power chosen before launch; no direct braking or steering on open ice) + direct manipulation of environment devices and echo slabs (tap/select). | Confirm with user (OQ-004); greybox usability test in prototype. | Open |
| ASM-010 | Surface and state language = four surface classes (Slick Ice, Slow Snow, Grip/Stop Slab, Boost Crystal) + Echo state, each with unique colour + pattern + icon/name + sound; never colour alone. | Colour-blind simulation + playtest; finalise in `mechanics.md`. | Open |
| ASM-011 | Echo model = both echo sources: self-echo (Echo Slab records Nivo's most recent slide and replays it as a non-colliding ghost that can hold switches/plates and trigger echo-sensitive mechanisms) and ancient echo (authored fixed recordings: creature, avalanche, ancient courier); two echoes active simultaneously can unlock Echo Doors; max 2 active echoes per stage. | Confirm with user (OQ-010); prototype Stage P2 tests self-echo; reliability tests in Gate 3. | Open |
| ASM-012 | Chapter 4 final decision = one meaningful binary choice leading to two hopeful epilogue outcomes; neither is a "game over" or lost content. | Confirm with user (OQ-005); narrative review. | Open |
| ASM-013 | No voice-over at launch: dialogue is on-screen text + non-verbal character/echo voices; all spoken-style content is subtitled. | Confirm with user (OQ-009); audio plan. | Open |
| ASM-014 | Launch localization = English only; all player-facing strings live in externalised string tables ready for translation. | Confirm with user (OQ-009). | Open |
| ASM-015 | Team = small (1 designer, 1 Unity programmer, 1–2 artists, contract composer/SFX); 14–18 weeks to content-complete at Standard scope. | Confirm with user (OQ-006); production plan in `release-legal.md`. | Open |
| ASM-016 | Art approach = 3D-rendered stylised characters/props staged on layered 2.5D side-view planes (hybrid 3D-on-2D) with dynamic lighting, reflective ice shader, glow crystals and particle snow; echo and frozen variants via authored effect + shader/palette treatment. | Confirm with user (OQ-007); technical spike in prototype. | Open |
| ASM-017 | Optional collectibles = hidden Echo Shards (3 per stage, 72 total) collected during chain slides and recorded in the Echo Archive; optional, never required to finish the story or unlock the next stage. | Confirm with user (OQ-013); review in `levels.md`. | Open |

Full text and rationale: `registers/assumptions.md`.

### 4.2 Open questions (`OQ-001`..`OQ-014`, all Open)

| OQ ID | Question (short) | Needed by | Status |
|---|---|---|---|
| OQ-001 | Platform targets, orientation and minimum device class (mobile landscape + desktop assumed). | Checkpoint 1 | Open |
| OQ-002 | Business model (premium one-off assumed). | Checkpoint 1 | Open |
| OQ-003 | Confirm the output preset (Standard assumed). | Checkpoint 1 | Open |
| OQ-004 | Control model (aim-and-launch + device manipulation assumed). | Gate 3 Batch A | Open |
| OQ-005 | Chapter 4 final decision structure (binary, two hopeful epilogues assumed). | Gate 3 Batch A | Open |
| OQ-006 | Content size and production constraints (24 stages + 72 shards, small team 14–18 weeks assumed). | Checkpoint 2 | Open |
| OQ-007 | Art production approach (hybrid 3D-rendered on 2D stage assumed). | Gate 3 Batch B | Open |
| OQ-008 | Target age band (13+ assumed). | Gate 3 Batch D | Open |
| OQ-009 | Launch localization and voice-over (English text-only, no VO assumed). | Gate 3 Batch B/D | Open |
| OQ-010 | Echo sources (both self-recorded and authored assumed). | Gate 3 Batch A | Open |
| OQ-011 | Hazards and fail states (untimed no-fail safe return assumed). | Gate 3 Batch A | Open |
| OQ-012 | Existing canon for village, ancient civilization and buried creature, or create fresh supporting cast/beats from the brief. | Gate 3 Batch A | Open |
| OQ-013 | Optional hidden collectibles (3 Echo Shards per stage, optional only, assumed). | Gate 3 Batch A | Open |
| OQ-014 | Gate 4 prototype test results (`HOLD — awaiting prototype test results` until tested). | Gate 4 (Checkpoint 3 follow-up) | Open |

Full options and owners: `registers/open-questions.md`.

### 4.3 Decision log (`DEC-001`..`DEC-005`)

| DEC ID | Date | Decision | Conflict resolved |
|---|---|---|---|
| DEC-001 | 2026-12-21 | Use the **Standard** preset (default rule; unconfirmed). | None — default applied (OQ-003) |
| DEC-002 | 2026-12-21 | No existing Ice Slide repo (73 org repos checked) and original cwd `.docs/gameplan/` held the Laser Escape package → asked; user chose **new public repo** `WaterWheelSite/ice-slide-challenge`, cloned to `C:\Work\ice-slide-challenge`; output root `C:\Work\ice-slide-challenge\.docs\gameplan\`. Laser Escape untouched. | Conflicting package in original cwd → resolved by user choice |
| DEC-003 | 2026-12-21 | Working title **Ice Slide Challenge — The Frozen Echo**; slug **`ice-slide-challenge`**. | None |
| DEC-004 | 2026-12-21 | Classification recorded as separate axes (puzzle primary + adventure/narrative/arcade-skill; 2.5D; side-scrolling perspective staging; stylised hybrid 3D-on-2D; character-led linear cinematic; layered complexity). | None |
| DEC-005 | 2026-12-21 | Gate 1 baseline assumptions ASM-001..ASM-017 recorded as `ASM` pending user confirmation (OQ-001..OQ-013). | None |

Full alternatives/evidence/owners: `registers/decision-log.md`.

### 4.4 Risk register (`RSK-001`..`RSK-014`, all Open)

| RSK ID | Risk (short) | Likelihood | Impact |
|---|---|---|---|
| RSK-001 | Echo twist becomes a cutscene/gimmick instead of the tool that solves puzzles — key differentiator fails. | Medium | High |
| RSK-002 | Momentum physics feels imprecise or unreadable → trial-and-error. | Medium | High |
| RSK-003 | Aiming angle/power with touch controls is fiddly on mobile. | Medium | High |
| RSK-004 | 24 stages with tuning, echoes, variants and shards exceed small-team capacity. | High | Medium |
| RSK-005 | Deterministic sliding simulation edge cases cause non-determinism or solver/runtime mismatch. | Medium | High |
| RSK-006 | Echo recording/playback sync and co-existence with real Nivo produce edge-case bugs. | Medium | High |
| RSK-007 | Reflective ice shaders, snow particles and glow VFX blow mobile GPU/memory budgets. | Medium | Medium |
| RSK-008 | Photosensitivity or motion discomfort from glints, echo flashes, slow-motion, camera scroll and parallax. | Medium | High |
| RSK-009 | Colour-blind players cannot distinguish surface classes or ghost echoes from real Nivo. | High | High |
| RSK-010 | Reflective 2.5D ice, expressive fox animation and echo/frozen variants exceed art budget. | Medium | High |
| RSK-011 | Story and mystery fail to land without voice-over; pacing breaks immersion. | Medium | Medium |
| RSK-012 | Assumed platform/business model (ASM-002/003) is wrong → rework. | Low | Medium |
| RSK-013 | Stage solvability regressions when physics/surface/echo rules are tuned. | Medium | Medium |
| RSK-014 | Third-party asset/font/music/AI-asset licence/IP problems; generic title collides with existing titles. | Low | High |

Full early-warning, mitigation and owners: `registers/risk-register.md`.

### 4.5 Policy register (`POL-001`..`POL-010`)

10 platform-policy rows checked 2026-12-21 (HTTP 200): Google Play Developer Program Policies (`POL-001`), Google Play target API level (`POL-002`), Apple App Review Guidelines (`POL-003`), IARC age rating (`POL-004`), Google Play Data safety (`POL-005`), Apple App privacy details (`POL-006`), Google Play store listing assets (`POL-007`), Apple product page assets (`POL-008`), ESRB (`POL-009`), PEGI (`POL-010`). Conservative values assume no ads, no IAP, no personal data, 13+ audience, optional analytics; verify current platform policy. Full rows: `registers/policy-register.md`.

### 4.6 Requirements skeleton (`REQ-001`..`REQ-026`, all Draft)

| REQ ID | Statement (short) | Area | Priority |
|---|---|---|---|
| REQ-001 | Nivo auto-slides and cannot brake/stop on open ice; slopes accelerate; slides end only at momentum-cancelling surfaces/stoppers, catch walls or exits. | Mechanics | P0 |
| REQ-002 | Player sets launch direction and power from grip surfaces; visible aim indicator; launch feedback ≤ 100 ms. | Mechanics / Input | P0 |
| REQ-003 | Curved ice walls, slopes and redirect surfaces deterministically redirect momentum. | Mechanics | P0 |
| REQ-004 | Precision landing on grip pads/small platforms; missing into a safe zone returns Nivo without fail. | Mechanics | P0 |
| REQ-005 | Slow, Boost and Stop friction/transformation surfaces change speed; each class visually/audibly distinct. | Mechanics | P0 |
| REQ-006 | One continuous slide can chain ≥ 2 switches, ≥ 1 ice barrier and ≥ 1 hidden object. | Mechanics | P0 |
| REQ-007 | Moving ice blocks, rotating platforms, frozen waterfalls and collapsing bridges behave deterministically per rule table. | Mechanics | P0 |
| REQ-008 | Self-recorded echo: Echo Slab records Nivo's slide and replays a non-colliding ghost that holds plates/switches; solved P2. | Mechanics / Narrative | P0 |
| REQ-009 | Ancient echoes replay fixed timelines; reveal hidden paths, time crossings; two echoes active unlock Echo Doors. | Mechanics / Narrative | P0 |
| REQ-010 | Sliding simulation is deterministic across devices and matches the headless solver. | Mechanics / Technical | P0 |
| REQ-011 | 4 chapters in order: The Silent Village → The Slippery Forest → The Forgotten Motion → The Last Slide; sequential unlock. | Content | P0 |
| REQ-012 | Stages untimed and no-fail; hazards safe-return; UNDO/RESET/RESTART free. | Mechanics / UX | P0 |
| REQ-013 | Each new mechanic taught in a safe stage before mastery/combination. | Content / UX | P0 |
| REQ-014 | Free in-game progressive, truthful, unlimited hint system. | UX | P1 |
| REQ-015 | Story delivered through chapter beats and echo-memory vignettes across all 4 chapters; Chapter 4 melting dilemma. | Narrative | P0 |
| REQ-016 | Chapter 4 final decision: binary, no timer, equally presented hopeful options, locked once confirmed. | Narrative / Ethics | P0 |
| REQ-017 | Colour never the only carrier of meaning; non-colour codes for surfaces, echoes, switches, exits. | Accessibility | P0 |
| REQ-018 | Flash limits (≤ 3/s) and reduced-motion alternatives for flashes, slow-motion, camera, parallax, shake. | Accessibility | P0 |
| REQ-019 | Fully playable with sound off; dialogue on-screen text; every audio cue has a visual equivalent. | Accessibility | P0 |
| REQ-020 | Progress, settings, echoes and shards persist; atomic save + backup; corrupt save fallback. | Technical | P0 |
| REQ-021 | Premium build: no ads/IAP/live ops/purchase prompts; no paid randomness or gambling-like mechanics. | Ethics | P0 |
| REQ-022 | Analytics consent-gated, PII-free; rejecting consent has no gameplay effect. | Privacy | P0 |
| REQ-023 | Frame-rate, memory, load, build-size and soak budgets met on minimum target device. | Technical | P0 |
| REQ-024 | Optional Echo Shards collected during slides, stored in Echo Archive, never required for story completion. | Content | P1 |
| REQ-025 | Echo Archive lets the player revisit and replay discovered echoes and story memories. | Narrative / UX | P1 |
| REQ-026 | Every stage passes automated solver validation and deterministic replay before release. | Content / QA | P0 |

Full statements, sources, acceptance criteria and verification methods: `registers/requirements.md`.

---

## 5. Deliverables and next steps (owner: `deliverable-manifest.md`)

- **Written (Gate 1):** `GAME-DESIGN.md`, `PROGRESS.md`, `profile.md`, `module-activation.md`, `deliverable-manifest.md`, `README.md`, `registers/requirements.md`, `registers/id-registry.md`, `registers/assumptions.md`, `registers/decision-log.md`, `registers/open-questions.md`, `registers/risk-register.md`, `registers/policy-register.md`.
- **Planned:** `reuse-register.csv` (Gate 2); `mechanics.md`, `reward-map.md`, `ethics-audit.md`, `levels.md`, `narrative.md` (Batch A); `screens-and-ui.md`, `art-assets.md`, `animation-audio.md` (Batch B); `analytics-privacy.md` (Batch C); `technical-plan.md`, `accessibility-localization.md`, `test-notes.md`, `release-legal.md` (Batch D); `asset-engine.md` (final); `registers/traceability.csv` (Gate 5).
- **N/A — reasons:** `economy.md`, `simulation.md`, `ai-procedural.md`, `monetization.md`, `retention.md` (see §3 and manifest).

**Next steps after user replies "continue":**
1. Gate 2 — inspect `WaterWheelSite/game-dev-unity-skills`, `unity-publishing-pipeline` and sibling game repos (`snowball-rally`, `spring-loaded` and other momentum/physics titles); write `reuse-register.csv`.
2. Gate 3 Batch A — `mechanics.md` (deterministic sliding rule table, echo system, devices, controls, tutorial, hints), `reward-map.md`, `ethics-audit.md`, `levels.md` (24 stages, 5–10 full samples), `narrative.md` (four chapters, cast, beats, final decision).
3. Gate 3 Batches B–D — presentation, analytics/privacy, technical plan, accessibility/localization, test notes (114-style `TC` coverage, prototype protocol, Gate 4 `HOLD`), release/legal.
4. Gate 5 — traceability `registers/traceability.csv` (Standard depth: core requirements).
5. Mandatory `asset-engine.md` with zero missing prompts; rebuild `GAME-DESIGN.md`; Checkpoint 2.
6. Checkpoint 3 — honest Gate 4 (`HOLD — awaiting prototype test results`) and Gate 6 (`HOLD — verification pending`) assessment, final handoff.

---

## 6. Self-check (Gate 1)

- [x] Output root resolved to `C:\Work\ice-slide-challenge\.docs\gameplan\` and recorded in `PROGRESS.md`; conflicting-package question asked because the original cwd held another game's package; user chose a new public repo (DEC-002).
- [x] Repository `WaterWheelSite/ice-slide-challenge` created public with default branch `main`; no pre-existing repo for this game was found (73 org repos listed before creation).
- [x] Game Profile complete enough to make decisions; all classification axes recorded separately (FACT-USER where stated, ASM where assumed).
- [x] Experience Hypothesis is falsifiable and names player, promise, mechanic and observable outcomes.
- [x] One thing that must be fun, largest design risk, largest technical risk and smallest prototype are stated.
- [x] Primary player action, core rule, core loop, win/fail and stopping structure are known.
- [x] Preset chosen by default rule (Standard, ASM-001) and recorded as an assumption with OQ-003.
- [x] Module routing has status + reason for every module (18 ACTIVE / 5 N/A / 0 BLOCKED); no module silently omitted.
- [x] Unknowns and assumptions visible: 17 ASM, 14 OQ, 5 DEC, 14 RSK, 10 POL, 26 REQ (Draft).
- [x] No rule or number duplicated across owning files beyond the master snapshot; owning files referenced.
- [x] No fabrication: no build, test, playtest or platform-rule outcome claimed; policy URLs reachability-checked 2026-12-21.
- [x] Checkpoint 1 reached; awaiting user `"continue"` (or answers to OQ-001..OQ-013).
