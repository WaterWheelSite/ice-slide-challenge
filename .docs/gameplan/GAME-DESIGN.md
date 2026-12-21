# GAME-DESIGN — Ice Slide Challenge — The Frozen Echo

## 0. Document control

| Item | Value |
|---|---|
| Game title | **Ice Slide Challenge — The Frozen Echo** |
| Slug | `ice-slide-challenge` |
| Repository | `https://github.com/WaterWheelSite/ice-slide-challenge` (public, branch `main`) |
| Output root | `C:\Work\ice-slide-challenge\.docs\gameplan\` |
| Preset | **Standard** (ASM-001; confirmed by user 2026-12-21 — DEC-020) |
| Package version | 1.0.3 (design baseline signed off 2026-12-21 — DEC-020; M0 build gate started same day: domain harness PASS, see `.docs/build/BUILD-LOG.md`) |
| Date | 2026-12-21 |
| Mode | Checkpointed — Checkpoints 1–2 passed (user "Continue", 2026-12-21); Checkpoint 3 final handoff delivered 2026-12-21 |
| Source material | User brief "Ice Slide Challenge — The Frozen Echo" (FACT-USER) |
| Evidence labels | `FACT-USER`, `FACT-PROJECT`, `MEASURED`, `ASM`, `PROPOSAL`, `DEC`, `OQ`, `RSK` (+ psychology strength Research / Limited / Heuristic) |
| Owning files | Each section file owns its rules; this file is the complete master snapshot rebuilt after every gate/batch. |
| Status line | **Design baseline signed off 2026-12-21 — user confirmed all assumed defaults (DEC-020). Design package complete; final handoff delivered (Checkpoints 1–3). Gate 4: `HOLD — awaiting prototype test results` (`OQ-014`). Gate 6: `HOLD — verification pending`.** |

**Build state:** Gate 1 (Understand), Gate 2 (Reuse audit, 20 rows), Gate 3 (Design, Batches A–D across all 18 active modules), Gate 5 (traceability, 183 rows), `asset-engine.md` (280 generated outputs + 108 procedural rows; coverage PASS) and Checkpoint 3 (Gate 4/6 assessment + final handoff) are complete; the user confirmed all assumed defaults on 2026-12-21 (DEC-020 — design baseline signed off). No prototype build, test run, playtest, profiling, age-rating outcome, legal sign-off or store submission exists yet; Gate 4 is `HOLD — awaiting prototype test results` and Gate 6 is `HOLD — verification pending`. No release readiness is claimed.

---

## 1. Executive summary

**Ice Slide Challenge — The Frozen Echo** is a story-driven **2.5D side-scrolling momentum-puzzle adventure** (puzzle primary + adventure/narrative/arcade-skill). In the forgotten Arctic kingdom of **Hearthmere**, a frozen wave turns the world to magical ice: anything touching the frozen ground cannot stop on its own. **Nivo**, a young snow fox, discovers he can slide at incredible speed and redirect his momentum with curved walls, slopes and friction surfaces — but he cannot brake on open ice and must use the environment to control his momentum. The frozen world **remembers movement**: Memory Slabs record Nivo's own slides and replay them as ghostly echoes, ancient Echo Fountains replay a Frost Elk, an avalanche and a Rimewright Courier; echoes hold pressure plates, trigger runes, form Echo Bridges and open two-echo doors together. Across **4 chapters × 6 stages = 24 stages** — The Silent Village, The Slippery Forest, The Forgotten Motion, The Last Slide — Nivo rescues his village, uncovers the Rimewrights' mechanism, learns that the eternal ice seals the gentle **Cinderhart** beneath the mountains, and makes the Keeper's Choice: **Keep the Seal** or **Break the Seal** (two hopeful epilogues).

- **Core identity:** "In a world where nothing can stop moving, every slide takes you closer to a forgotten truth."
- **One thing that must be fun:** the "aha" of momentum as a language — planning where a slide will end, then using the ice's echo to do the other half of the job (`RSK-001`).
- **Largest design risk:** momentum physics feels imprecise/unreadable, or the echo becomes a gimmick instead of the tool that solves puzzles (`RSK-001..003`).
- **Largest technical risk:** deterministic fixed-point sliding simulation agreeing with the headless solver, plus synchronised echo record/replay and co-existence with real Nivo under mobile GPU budgets (`RSK-005..007`).
- **Smallest prototype:** Unity 2.5D greybox, 2 stages (~6–8 min): P1 "First Slide" (launch, slope, curve/grip, rune, exit) and P2 "The Ice Remembers" (self-echo holds a plate while real Nivo takes the other route) → 5-player pass test (`test-notes.md` §5; Gate 4 `HOLD`).
- **Business model (ASM):** premium one-off; no ads, no IAP, no live ops, no daily loop. **Platforms (ASM):** Android/iOS landscape touch-first + Windows/macOS desktop direct download.

---

## 2. Game Profile (owner: `profile.md`)

### 2.1 Needs and promise

| Field | Value |
|---|---|
| Player fantasy | You are Nivo, a young snow fox who can ride magical ice at incredible speed — the one creature who can turn unstoppable momentum into a language and wake a frozen world's memories to rescue your village. |
| Player promise | *"In a world where nothing can stop moving, every slide takes you closer to a forgotten truth — plan where you'll end up, and let the ice remember the rest."* |
| Core action | Read the stage; set devices and arm echoes; aim and launch Nivo; redirect momentum through curves, slopes and friction surfaces; chain switches, barriers, pickups and a precision landing. |
| Core rule | On frozen ground Nivo cannot stop or brake directly — launch direction/power, slope gravity, surface friction/boost, elastic redirects and active echo replays fully determine his path and resting point (deterministic fixed-point model, ASM-008). Echo slabs replay recorded motion as ghostly echoes that hold switches/plates and trigger memory devices while real Nivo takes another route (ASM-011). |
| Core loop | Read → Plan (devices, echoes) → Aim & launch → Slide (slopes, curves, friction, echoes) → Consequence (switches, barriers, bridges, shards, landing) → Feedback (chain escalation, echo shimmer, landing rings) → Next decision (arm an echo, re-aim, undo, or next stage). |
| Win | Stage: required exit seals active and Nivo overlaps the Exit Crystal. Chapter: all stages + closing beat. Game: Chapter 4 final decision + epilogue. |
| Fail | None by design (ASM-007): untimed, no-fail; hazards return Nivo to the last grip surface in 0.5 s with a snow-puff reform; UNDO/RESTART always free. |
| Session | 10–20 min = 2–4 stages + one story beat (ASM-006). |
| Natural stopping point | End of every solved stage (`SCR-PLAY-04` + memory beat `SCR-PLAY-03`) and chapter/epilogue cards (`SCR-PLAY-07`). |
| Needs (top 3) | Curiosity (mystery of the frozen wave, mechanism, Cinderhart), Competence (fair momentum "aha"s), Relatedness/awe (saving the village; speaking to a world that remembers). Not targeted: competition, urgency/FOMO, gambling-style rewards, spending status. |
| Thank You Test | *"The player will be glad tomorrow that they played because each stage gave them a fair 'aha' about momentum and memory, the echoes felt earned like a conversation with the world, and they could stop at a clean point any time with no pressure to spend or hurry."* |

### 2.2 Classification (axes separate)

| Axis | Value |
|---|---|
| Genre (primary / secondary) | puzzle / adventure, narrative, arcade-skill |
| Session model | level session grouped into chapter sittings |
| Content structure | 4 chapters × 6 handcrafted stages (24) (ASM-005) |
| Dimension | **2.5D** (hybrid: 3D-rendered stylised characters/props as pre-rendered sprites on layered 2D side-view stage planes; no runtime 3D meshes; ASM-016) |
| Camera | side-scrolling side view, perspective/parallax staging, cinematic transitions |
| Art style | stylised, crystalline, storybook-soft; reflective ice, snow, glowing crystals, aurora; 2.5D soft-3D look |
| Interaction | aim-launch (direction + power), tap/select devices and echo slabs; no direct braking on open ice (ASM-009) |
| Narrative model | character-led linear cinematic with echo-memory/environmental storytelling; one final binary choice (ASM-012) |
| Complexity | layered (launch → slopes/curves → friction/transformation → moving/collapsing devices → self-echo → ancient echoes → two-echo locks → multi-chain finale) |
| Platform / input | Android/iOS landscape touch-first + Windows/macOS desktop mouse+keyboard (ASM-002; OQ-001) |
| Business model | premium one-off; no ads/IAP/live ops (ASM-003; OQ-002) |
| Production scale / preset | small team, small scale; **Standard** preset (ASM-001, ASM-015; OQ-003, OQ-006) |
| Audience | 13+ teen/adult puzzle-adventure players; family-safe; reading age 11+ (ASM-004; OQ-008) |

### 2.3 Experience Hypothesis (falsifiable)

> "For curious puzzle-adventure players aged 13+ who enjoy atmospheric worlds and satisfying insight, Ice Slide Challenge — The Frozen Echo delivers the feeling of a snow fox who turns unstoppable momentum into a language with a frozen world that remembers, through aiming and launching deterministic slides, redirecting momentum with curves, slopes and friction surfaces, and replaying movement echoes to solve chained puzzles, and succeeds if, in a prototype playtest with 5 target players, at least 4 of 5 understand the goal of each of the first two stages unaided, at least 4 of 5 can explain without prompting that the echo replay is what solved the second stage, at least 4 of 5 want to play the next stage, median enjoyment is at least 4/5 and median perceived fairness is at least 4/5, with zero crashes or P0 blockers."

### 2.4 Audience and constraints

- **Audience:** 13+; family-safe; reading age 11+ (ASM-004; OQ-008). **Safety:** atmospheric frozen-world tension, avalanche/collapse hazards and a buried creature presented gently; no gore/violence; no chat/UGC; photosensitivity P0 (`REQ-018`); no purchases.
- **Accessibility needs:** never colour-only; flash limits; reduced motion; sound-off play; captions default on; text 100/150 %; touch targets ≥ 48 dp; keyboard + numeric-aim path; screen-reader labels (`accessibility-localization.md`).
- **Team / time:** small team (1 designer, 1 Unity programmer, 1–2 artists, contract audio, shared QA/producer, external legal); 14–18 weeks to content-complete (ASM-015; OQ-006).
- **Technical constraints:** Unity 6000.3 LTS + URP 2D; deterministic Q16.16 fixed-point sliding simulation on a fixed 2D plane; echo timeline record/playback; headless solver; mobile budgets; data-driven `stage-schema/1` stages (ASM-008; `technical-plan.md`).
- **Reuse opportunities:** 74-repo WaterWheel org inspected at Gate 2: `game-dev-unity-skills` (reference docs), `unity-publishing-pipeline` (build tooling, CONFIGURE later), sibling game repos are design-docs only; no runtime code/art/audio reusable.

### 2.5 Risks and unknowns

- **The one thing that must be fun:** momentum as a language — planning where a slide ends and using an echo (your own recorded slide or an ancient echo) to do the other half.
- **Largest design risk:** imprecise/unreadable momentum physics or echo gimmick (`RSK-001..003`).
- **Largest technical risk:** deterministic simulation + solver parity + synchronised echo playback under mobile GPU budgets (`RSK-005..007`).
- **Baseline assumptions:** ASM-001 Standard · ASM-002 mobile+desktop · ASM-003 premium one-off · ASM-004 13+ · ASM-005 24 stages · ASM-006 10–20 min session · ASM-007 no-fail safe-return · ASM-008 deterministic fixed-point sliding · ASM-009 aim-and-launch + device taps · ASM-010 four surface classes + echo state, never colour-only · ASM-011 self + ancient echoes, two-echo locks · ASM-012 binary hopeful final choice · ASM-013 no VO · ASM-014 English-only · ASM-015 small team 14–18 weeks · ASM-016 hybrid 3D-on-2D art · ASM-017 3 optional Echo Shards per stage. All 17 are **Confirmed** by the user on 2026-12-21 (DEC-020); `OQ-001..OQ-013` are resolved, `OQ-014` (prototype results) remains open.

### 2.6 Smallest prototype

Unity 2.5D greybox of **2 stages (~6–8 min)**: P1 "First Slide" = LVL-01-01 layout (launch → slope → rune → grip pad → exit); P2 "The Ice Remembers" = LVL-02-01 layout (Memory Slab records a slide ending on a pressure plate; arm the slab; ghost holds the plate while real Nivo launches from the pad to the exit ledge). Full minimal flow: load → card → plan/aim/launch → run playback → echo record/arm/replay → undo/restart → pause → Stage Complete → memory beat `STB-010`. **Pass thresholds (ASM):** ≥ 4/5 understand P1 goal unaided; ≥ 4/5 explain unprompted that the echo solved P2 (added twist criterion); ≥ 4/5 want to play more; median enjoyment ≥ 4/5; median fairness ≥ 4/5; zero crashes/P0; input-to-feedback ≤ 100 ms on the minimum device. **Current outcome: `HOLD — awaiting prototype test results`** (`OQ-014`).

---

## 3. Module Activation Report (owner: `module-activation.md`)

Preset Standard · **ACTIVE 18 · NOT APPLICABLE 5 · BLOCKED 0**

| Module | Status | Reason (short) |
|---|---|---|
| Game understanding and profile | ACTIVE | Core Gate 1 profile, hypothesis, classification |
| Mechanics and interaction | ACTIVE | `mechanics.md`: sliding model, 12 controls, 30 objects, echo rules, 19 mechanics, tutorial, hints |
| UI and screens | ACTIVE | `screens-and-ui.md`: 19 screens, tokens, components, 40 UI assets, Unity UI plan |
| Player experience | ACTIVE | Always loaded; needs and Psych Rationale per mechanic |
| Prototype and validation | ACTIVE | Always loaded; Gate 4 protocol (`test-notes.md` §5) |
| Reuse audit | ACTIVE | Gate 2 done: `reuse-register.csv` (20 rows) |
| Technical architecture | ACTIVE | `technical-plan.md`: Unity baseline, 17 systems, save, determinism, budgets |
| Art and asset pipeline | ACTIVE | `art-assets.md`: 2.5D direction, look system, 150 AST IDs, budgets |
| QA and playtesting | ACTIVE | `test-notes.md`: 115 test cases, playtest protocol, prototype plan |
| Accessibility and localization | ACTIVE | `accessibility-localization.md`: measurable rules; English launch |
| Ethics | ACTIVE | `ethics-audit.md`: full `EQ-01..EQ-21`, 34 rows PASS (design) |
| Game feel and reward | ACTIVE | `reward-map.md`: colour combo steps 1–6, 26 DM rows |
| Level and content design | ACTIVE | `levels.md`: 24 stages, 10 full samples, `stage-schema/1`, 11 echo timelines |
| Narrative and world | ACTIVE | `narrative.md`: Hearthmere, 5 cast, 35 beats, mystery boxes, final choice |
| Progression and economy | NOT APPLICABLE | No currency/upgrades/shops/resources; linear unlock in `levels.md`; Echo Shards are collectibles, not an economy |
| Simulation and systems | NOT APPLICABLE | Sliding physics is deterministic rules in `mechanics.md`; devices are scripted puzzle elements, not an autonomous simulation |
| AI and procedural systems | NOT APPLICABLE | All 24 stages handcrafted; no procedural generation or adaptive opponent |
| Animation and audio | ACTIVE | `animation-audio.md`: 131 ANM, 59 SFX base/95 files, 14 MUS, 7 HAP |
| Monetization and live ops | NOT APPLICABLE | Premium one-off (ASM-003): no ads, IAP, events, live ops |
| Retention | NOT APPLICABLE | Story-driven premium adventure; no daily loop/streaks/notifications |
| Analytics and privacy | ACTIVE | `analytics-privacy.md`: 25 consent-gated events `ANL-001..025` |
| Release and legal | ACTIVE | `release-legal.md`: policy, store, legal, production plan, licences |
| Asset prompts | ACTIVE | `asset-engine.md`: 280 generated outputs + 108 procedural rows; coverage PASS, zero missing |

Multiplayer/network/social: not requested; no module exists; not designed. Every N/A reason is copied into `deliverable-manifest.md`.

---

## 4. Reuse audit summary (owner: `reuse-register.csv`, 20 rows; Gate 2)

| Candidate | Decision | Rationale |
|---|---|---|
| `ORG-PIPE-01` `unity-publishing-pipeline` | CONFIGURE | Build/publish tooling; Python orchestrator + Unity pipeline packages; web/portal-oriented profiles today — adopt at build start and verify/add mobile/desktop profiles |
| `ORG-SKILLS-01` `game-dev-unity-skills` | REUSE (reference only) | Handbook/standards docs; no runtime code |
| `ORG-DESIGN-01` sibling game repos (7) | REUSE (reference only) | Design docs only; 0 runtime/asset files |
| `ORG-GLOWCATCH-01` `glowcatch` | NEW | Single-file catching microgame; 0 reusable systems |
| `FONT-SRC-01` Fredoka + Nunito Sans | REUSE (source, OFL) | Licence-permitting fonts; verification pending at download |
| `GAME-CORE-01`, `GAME-INPUT-01`, `GAME-STAGE-01`, `GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-SOLVER-01`, `GAME-SAVE-01`, `GAME-UI-01`, `GAME-AUDIO-01`, `GAME-VFX-01`, `GAME-CAM-01`, `GAME-TUT-01`, `GAME-HINT-01`, `GAME-ANALYTICS-01`, `GAME-CONSENT-01`, `GAME-FLAGS-01` | NEW | No existing implementation in project or org |
| `ASSETS-01` visual/audio assets | NEW | 0 art/audio assets exist in project or org |

Gate 2 outcome: all game systems and assets are new; no component is claimed without evidence (org trees inspected 2026-12-21).

---

## 5. Mechanics (owner: `mechanics.md`)

### 5.1 Core loop and play layers

Core loop: **Read** stage → **Plan** devices and echoes → **Aim & launch** → **Deterministic run** (Nivo + armed echoes) → **Consequence** (runes latch, plates hold, barriers break, bridges move/fall, doors open) → **Feedback** (chain pitch/colour, ghost shimmer, landing rings) → **Next decision** (arm an echo, re-aim, undo, next stage).

| Layer | Time scale | Goal | Core action | Feedback / reward | Needs served | Psych rationale |
|---|---|---|---|---|---|---|
| Micro | 0.1–3 s | Tactile clarity | Aim drag, toggle, arm echo, launch | Reticle/arc ≤ 100 ms, toggle snap, launch kick, pitch-step pops | Competence; calm focus | Direct manipulation + immediate feedback (Heuristic) |
| Stage / run | 10 s–6 min | Solve the stage | Read, plan, launch, watch, adjust | Chain pops `DM-005..015`, payoff `DM-016` | Competence; curiosity | Flow/sawtooth; insight "aha"; peak-end (Heuristic) |
| Session | 10–20 min | 2–4 stages + story beat, stop cleanly | Stage loop repeated | Stage Complete, Archive card, chapter milestone `DM-024` | Curiosity; relatedness | Closure + gentle teaser (Limited) |
| Daily | 1 day | `N/A — no daily loop` (Retention N/A) | — | — | — | No habit loop targeted |
| Long-term | ~2.5–4 h | Free Hearthmere, uncover mechanism, final choice | Master momentum + echo chains across 4 chapters | Chapter milestones, Archive growth, 2 epilogues | Relatedness; autonomy; completion | Narrative transportation; self-determination (Limited/Heuristic) |

### 5.2 Controls (`CTRL-01..12`)

| ID | Action | Input |
|---|---|---|
| `CTRL-01` | Aim & launch | Touch drag anywhere (direction = drag vector, power = length 350–1250 px/s), release; mouse drag; tap Nivo = default launch 700 px/s |
| `CTRL-02` | Toggle player device (rotator/mover) | Tap device in Plan Mode (debounce 150 ms) |
| `CTRL-03` | Arm/disarm echo (Memory Slab with recording / Echo Fountain) | Tap object in Plan Mode (debounce 150 ms) |
| `CTRL-04` | Undo | Undo button / Z / Ctrl+Z (max 30 snapshots; disabled in Run) |
| `CTRL-05` | Restart stage | Restart button / R (one tap, no confirm) |
| `CTRL-06` | Hint | Pip button / H (3 tiers, free) |
| `CTRL-07` | Pause/resume | Pause button / Esc / gamepad Start; Android back in stage |
| `CTRL-08` | Story advance/skip | Tap / Space / Enter (skip after 0.5 s) |
| `CTRL-09` | Menus/map/archive navigation | Tap/click; Tab+Enter; Esc back |
| `CTRL-10` | Settings | Sliders/toggles; arrows on focused slider |
| `CTRL-11` | Fast-forward run (Slipstream) | Hold/toggle button / F (playback ×2 only; results unchanged) |
| `CTRL-12` | Keyboard/gamepad/numeric aim alternative | ←/→ angle 5°, ↑/↓ power 5 %, Space launch; gamepad stick + A; numeric sliders in Settings → Controls |

### 5.3 Physics & surface rule table (all values ASM; owned by `mechanics.md` §3.2)

| Rule | Value |
|---|---|
| Stage grid | 24 × 11 cells × 96 px (2304×1056 px); Nivo circle r = 26 px |
| Tick | 60 Hz logic, 2 substeps of 1/120 s; Q16.16 fixed point; integer sqrt; no RNG; deterministic ordering → state hash |
| Gravity / speed cap | 1800 px/s²; `v_max` 1500 px/s |
| Launch | 350–1250 px/s; elevation 0°–180° above the supporting surface plane |
| Slick Ice | friction 0; no bounce on floors (project onto tangent); cannot stop naturally |
| Slow Snow | decel 1400 px/s²; rests below 30 px/s |
| Boost Crystal | accel 1600 px/s² along `boost_dir` to `v_max` |
| Grip Slab | stops at first tick centre enters tile span; becomes last-grip spot |
| Elastic ice (walls, blocks, curves, barriers < threshold) | restitution 1.0 (speed preserved); curves are quarter-disc r = 96 px at a tile corner |
| Ice Barrier | breaks on normal impact ≥ 450 px/s; speed × 0.85; persists until restart |
| Rock / chasm / out-of-bounds / sweep / collapse / timeout | CATCH → 30-tick snow-puff reform at last-grip spot; state kept; no fail screen |
| Collapsing Bridge | 48-tick countdown from first Nivo contact; ghosts don't trigger; fallen until restart |
| Rotator / Mover | switch-linked: 48 ticks per 90° / 384 px/s; player toggled: instant logic state + 800 ms visual; carried platforms move grounded Nivo |
| Run end | grip rest, exit with seals met, catch, or 1440-tick (24 s) timeout |

### 5.4 Objects (`OBJ-001..030`, summary)

`OBJ-001` Nivo · `002` Grip Slab/pad · `003` Slick Ice floor · `004` Slow Snow floor · `005` Boost Crystal floor · `006` Curved Ice Wall · `007` Ice Slope · `008` Ice Block/wall · `009` Rock/Snowbank · `010` Ice Barrier · `011` Rune Switch (latching) · `012` Pressure Plate (held) · `013` Memory Slab (self-echo) · `014` Echo Fountain Frost Elk · `015` Echo Fountain Avalanche · `016` Echo Fountain Courier · `017` Echo Bridge · `018` Echo Door · `019` Moving Ice Block · `020` Rotating Ice Platform · `021` Frozen Waterfall · `022` Collapsing Bridge · `023` Exit Crystal · `024` Echo Shard · `025` Avalanche Sweep Zone · `026` Chasm/out-of-bounds · `027` Last-Grip Marker · `028` Launch Reticle · `029` Ghost Echo · `030` Shelter Alcove. No power-ups, upgrades or consumables exist.

### 5.5 Echo system ("The Ice Remembers") — `DEC-008`

- **Capacity:** ≤ 2 echo sources per stage (Memory Slabs + Echo Fountains combined).
- **Self-echo:** a run crossing a Memory Slab stores its trajectory (launch tick 0 → run end); latest crossing run overwrites; cleared by RESTART; restored by UNDO. Armed echoes start at launch tick 0. A recording that ended `GRIPPED` keeps the ghost holding its final position; catch/timeout recordings vanish at their end tick.
- **Ancient echoes (`ECHO-01..11`):** authored timelines (Frost Elk, Avalanche, Courier) started at launch tick 0 or at a linked Rune Switch trigger; optional `hold_at_end`; avalanche fountains drive `OBJ-025` sweep zones.
- **Ghost interactions (exact):** activates Pressure Plates, Rune Switches, Echo Bridge sensors and Echo Door sockets; ignores terrain/devices/hazards; does not collect shards, break barriers or trigger collapsing bridges.
- **Two-echo locks:** an Echo Door opens while every linked socket is active; stages author two-socket doors that need two echoes.

### 5.6 State transitions (`SYS-001..012` + `SYS-006r`)

`SYS-001` Boot→Menu · `SYS-002` Menu↔Map/Archive/Settings · `SYS-003` Map→Stage Card · `SYS-004` Card→Plan (init) · `SYS-005` Plan→Run · `SYS-006` Run→Plan (run ended) · `SYS-006r` background/resume exact · `SYS-007` Plan→Plan (toggle/arm/undo) · `SYS-008` Pause↔previous · `SYS-009` Run→Stage Complete · `SYS-010` Complete→Story Beat→Map/next Card · `SYS-011` finale→Final Decision · `SYS-012` Final Decision→Epilogue→Credits→post-game Map.

### 5.7 Mechanic list (`MECH-001..019`)

| Mechanic | Introduced | Psych rationale | UX risk → mitigation |
|---|---|---|---|
| `MECH-001` Momentum sliding | LVL-01-01 | Competence; clear cause-effect (Heuristic) | Feels slippery → deterministic model, readable surfaces, aim indicator |
| `MECH-002` Aim-and-launch | LVL-01-01 | Autonomy; self-determination (Research) | Touch fiddly → large aim zone, 5° steps, keyboard/numeric path |
| `MECH-003` Slopes & ballistic landing | LVL-01-01 | Competence (Heuristic) | Overshoot → wide pads, Slow Snow buffers |
| `MECH-004` Curved ice redirect | LVL-01-03 | Insight "aha" (Limited) | Orientation unclear → 4 arc sprites + legend |
| `MECH-005` Slow Snow | LVL-01-02 | Competence (Heuristic) | Confused with ice → glyph ▲ + crunch + colour |
| `MECH-006` Boost Crystal | LVL-01-04 | Excitement, mastery (Heuristic) | Loss of control → speed cap + chevrons |
| `MECH-007` Grip landing & precision | LVL-01-01 | Competence; ownership (Limited) | Miss anxiety → no fail, safe-return |
| `MECH-008` Chain sliding | LVL-01-01 → 01-06 | Competence; reward prediction error (Research) | Overwhelm → spaced events, distinct pops |
| `MECH-009` Ice Barrier break | LVL-01-04 | Competence (Heuristic) | Threshold unclear → cracked pattern + hint text |
| `MECH-010` Rune Switch | LVL-01-01 | Agency (Research) | Missed trigger → 1-cell rect + sound/flash |
| `MECH-011` Pressure Plate | LVL-02-01 | Insight (Limited) | Edge flicker → expanded overlap rule, holder glyph |
| `MECH-012` Memory Slab self-echo | LVL-02-01 | Mastery; relatedness (Limited/Heuristic) | Overwrite surprise → recorded ribbon + overwrite ripple |
| `MECH-013` Ancient Echo Fountains | LVL-03-01 | Curiosity, awe (Limited) | Timelines unreadable → trails, timeline bar, hint text |
| `MECH-014` Echo Bridge | LVL-03-01 | Insight (Limited) | Mistimed crossing → wide bridge, lattice glow |
| `MECH-015` Echo Door | LVL-03-03 | Mastery (Limited) | Socket state unclear → door pips |
| `MECH-016` Moving block & rotating platform | LVL-02-04/05 | Spatial reasoning, agency (Heuristic) | Carry glitches → explicit carry rule + tests |
| `MECH-017` Frozen Waterfall | LVL-02-03 | Causality (Heuristic) | Which rune? → shared link glyph |
| `MECH-018` Collapsing Bridge | LVL-03-05 | Tension, mastery (Limited) | Unfair collapse → crack timeline + sound ticks |
| `MECH-019` Echo Shards & Echo Archive | LVL-01-04 / 01-01 | Curiosity, completion (Limited) | Completionism → optional only, no nagging |

---

## 6. Reward map (owner: `reward-map.md`)

Colour combo (calm base → hottest payoff; G major pentatonic pitch ladder G4→A4→B4→D5→G5→G6; quiet dips before peaks):

| Step | Trigger | Base hex | Glow | Pitch | Duration | Haptic | DM rows |
|---|---|---|---|---|---|---|---|
| 1 | First chain event in a run | `#7FDBFF` | `#B8F0FF` | G4 | 140 ms | `HAP-003` light | `DM-005/006/008` |
| 2 | Second chain event | `#4FD1FF` | `#9BE8FF` | A4 | 160 ms | `HAP-003` med | `DM-007/011` |
| 3 | Third/fourth event or echo link | `#5FE3FF` + `#FFD166` | `#C7F5FF` | B4 | 180 ms | `HAP-004` | `DM-010/012/015` |
| 4 | Perfect chain / precision landing + echo link | `#FFE29A` | `#FFF6DC` | D5 | 220 ms | `HAP-004` strong | `DM-014` |
| 5 | Stage solved payoff (slow-mo 0.35× 600 ms) | `#FFC857` + `#8CEBFF` | `#FFF6DC` | G5 chord | 1400 ms | `HAP-006` | `DM-016/017/026` |
| 6 | Chapter milestone / finale / epilogue | `#FFC857` + `#FF9BD2` | `#FFFFFF` | G5–G6 | 3200 ms | `HAP-007` | `DM-024/025` |

`DM-001` launch kickoff · `DM-002` aim charge tick · `DM-003` device toggle snap · `DM-004` echo arm shimmer · `DM-005` rune switch activation · `DM-006` pressure plate held · `DM-007` ice barrier shatter · `DM-008` echo shard collect · `DM-009` memory slab capture ripple · `DM-010` echo playback start · `DM-011` echo bridge solidifies · `DM-012` echo door opens · `DM-013` grip landing stop · `DM-014` perfect precision landing · `DM-015` exit crystal open/sealed nudge · `DM-016` stage complete payoff (L4) · `DM-017` memory beat archived (L4) · `DM-018` archive replay (L2) · `DM-019` undo tick (L1) · `DM-020` restart settle (L1) · `DM-021` safe-return comfort (L1–2) · `DM-022` hint tier advance (L2) · `DM-023` auto-assist pulse (L2) · `DM-024` chapter complete milestone (L5) · `DM-025` final decision confirmed / epilogue (L5) · `DM-026` finale resonance (L4). Every row has a reduced-motion alternative and a shape/label backup; no reward is tied to payment or chance.

---

## 7. Ethics audit (owner: `ethics-audit.md`)

- **34 rows `ETH-001..ETH-034`, all PASS at design stage; 0 open FIX**; build verification rows `HOLD` until tests run. Every question `EQ-01..EQ-21` is covered.
- **Hard rules summary:** no paid randomness (no purchases exist) · no gambling look-alikes · no fake urgency (no timers/offers) · no pay-to-win · free completion with free unlimited hints · warm non-shaming copy and safe-return comfort · no daily system · clean stopping points at Stage Complete and chapter cards · truthful near-miss only ("1 rune left") · no purchase prompts (no purchases) · no ads · tutorial ad-free · no lose screen · no rewarded continue · hints never purchasable · needs served (competence, autonomy, curiosity, relatedness) · no notifications · children protected (13+, no social/UGC/purchases/data sales) · consent real (off by default, reject = accept, withdrawal deletes queue) · accessibility complete by design (sound-off, reduced motion, colour-blind palette + glyphs, 150 % text, keyboard, flash ≤ 3/s) · no guaranteed claims.
- **Thank You Test:** design answer **yes** — a paid one-off game with 24 stages, a complete hopeful story, two endings, no ads/purchases/pressure, earned "aha"s, clean stopping points. Must be re-checked with real players in Gate 4 (`TC-ETH-003`, `OQ-014`).

---

## 8. Levels and content (owner: `levels.md`)

### 8.1 Structure

4 chapters (`CH-01 The Silent Village`, `CH-02 The Slippery Forest`, `CH-03 The Forgotten Motion`, `CH-04 The Last Slide`) × 6 stages = **24 stages** (`LVL-01-01..LVL-04-06`), 10 specified in full as samples, 14 specified compactly with intended-solution summaries; 11 echo timelines `ECHO-01..11`; `stage-schema/1` JSON with two machine-readable examples (`data/stages/LVL-02-01.json`, `data/stages/LVL-03-04.json`). Types: 3 Tutorial, 10 Standard, 3 Story, 4 Finale, 4 Relief; no Bonus/Daily/Endless. 3 optional Echo Shards per stage (72 total). Stage length 2–6 min (median 3.5, ASM-005).

### 8.2 Difficulty curve (tiers, targets ASM)

| Stage | Title | Tier / Type | New element | First-try target | Avg time |
|---|---|---|---|---|---|
| LVL-01-01 | First Frost ★ | Tutorial / Tutorial | Launch, slope, grip, rune, exit | 95 % | 45 s |
| LVL-01-02 | Powder Path | Easy / Standard | Slow Snow brake | 90 % | 60 s |
| LVL-01-03 | The Curve of the Lane | Easy / Standard | Curved Ice Wall | 88 % | 75 s |
| LVL-01-04 | Boost Crystal ★ | Medium / Standard | Boost, Barrier, Echo Shards | 82 % | 100 s |
| LVL-01-05 | Frozen Lane | Relax / Relief | practice (curve + slow + rune) | 92 % | 80 s |
| LVL-01-06 | The Village Gate | Hard / Finale | multi-rune chain + narrow landing | 72 % | 180 s |
| LVL-02-01 | The Ice Remembers ★ | Tutorial / Tutorial | Memory Slab, self-echo, pressure plate | 92 % | 90 s |
| LVL-02-02 | Two Trails | Easy / Standard | self-echo triggers far rune | 82 % | 120 s |
| LVL-02-03 | Frozen Brook | Medium / Story | Frozen Waterfall gate | 78 % | 130 s |
| LVL-02-04 | The Turning Pines ★ | Medium / Standard | Rotating Ice Platform toggle | 78 % | 120 s |
| LVL-02-05 | Drifting Floe | Relax / Relief | Moving Ice Block ride | 90 % | 100 s |
| LVL-02-06 | The Watcher in the Ice | Hard / Finale | self-echo + rotator + waterfall | 66 % | 210 s |
| LVL-03-01 | The First Echo ★ | Tutorial / Tutorial | Echo Fountain (Frost Elk), Echo Bridge | 88 % | 100 s |
| LVL-03-02 | The Avalanche Pass ★ | Medium / Standard | Avalanche echo timing + shelter | 74 % | 150 s |
| LVL-03-03 | The Couriers | Medium / Story | Courier echo + 1-socket Echo Door | 72 % | 160 s |
| LVL-03-04 | Two Voices ★ | Relax / Relief | Two-echo lock (self-echo + Courier) | 85 % | 140 s |
| LVL-03-05 | The Broken Span ★ | Hard / Standard | Collapsing Bridge + boost | 62 % | 190 s |
| LVL-03-06 | Hall of Motion | Expert / Finale | two ancient echoes + collapsing bridge | 52 % | 260 s |
| LVL-04-01 | The Heartroad | Medium / Standard | rotator + mover + self-echo | 68 % | 170 s |
| LVL-04-02 | The Glass Cathedral ★ | Hard / Story | slab + barrier + two-socket door + swift courier | 56 % | 220 s |
| LVL-04-03 | The Frozen Wave | Hard / Standard | avalanche + collapse + waterfalls | 54 % | 230 s |
| LVL-04-04 | The Long Night | Relax / Relief | calm echo-bridge story stage | 82 % | 140 s |
| LVL-04-05 | What Lies Beneath | Expert / Standard | full combination (double door, collapse, barrier) | 48 % | 260 s |
| LVL-04-06 | The Last Slide ★ | Expert / Finale | self-echo + avalanche + collapse + barrier + door | 45 % | 300 s |

★ = full sample specified in `levels.md` §4 (10 samples: 01-01, 01-04, 02-01, 02-04, 03-01, 03-02, 03-04, 03-05, 04-02, 04-06).

### 8.3 Data format (`stage-schema/1`)

Fields: `schema_version`, `id`, `chapter`, `title`, `tier`, `type`, `teaching_purpose`, `grid` (≤ 24×11, 96 px, terrain alphabet `. i s g b B r # / \ 1 2 3 4`), `objects[]` (stable `uid`, `kind`/`obj` from `OBJ-001..030`, `cell`, kind-specific params), `goal` (`exit_uid`, `exit_seal_ids[]`), `echo_sources[]` (≤ 2), `echo_capacity: 2`, `echo_timelines[]` (≤ 1440 ticks, `hold_at_end`, zones), `hints[]` (3 tiers), `solution.steps[]`, `shards[]` (3), `story.beat_id`, `music[]`, `accessibility`, `expected_time_sec`, `first_try_success_target`. Validation rules in `levels.md` §3; solver validation `HOLD` (`REQ-026`).

### 8.4 Echo timeline register (`ECHO-01..11`; ASM values, solver-validated at build)

| Echo | Stage | Type | Key timing | Interaction |
|---|---|---|---|---|
| `ECHO-01` | LVL-03-01 | Frost Elk | walk ticks 0–330; bridge overlap ticks 60–300 | Echo Bridge solid 4 s window; `hold_at_end` false |
| `ECHO-02` | LVL-03-02 | Avalanche | zone cols 17–20 active ticks 40–140 | sweep zone catch; false |
| `ECHO-03` | LVL-03-04 | Courier | glide ticks 0–120 | holds `plate_a` (20,5) from tick 120; true |
| `ECHO-04` | LVL-04-02 | Courier (swift) | glide ticks 0–54 | holds `plate_b` (17,5) from tick 54; true |
| `ECHO-05` | LVL-04-06 | Avalanche | zone cols 16–19 active ticks 24–54 | sweep zone catch; false |
| `ECHO-06` | LVL-03-03 | Courier | glide ticks 0–150 | latches rune_a (tick 40) and rune_b (tick 96); false |
| `ECHO-07` | LVL-03-06 | Frost Elk | walk ticks 0–240 | holds `plate_a` (14,5) from tick 240; true |
| `ECHO-08` | LVL-03-06 | Courier | glide ticks 0–180 | latches rune_a (tick 48), rune_b (tick 120); false |
| `ECHO-09` | LVL-04-03 | Avalanche | zone cols 15–19 active ticks 30–120 | sweep zone catch; false |
| `ECHO-10` | LVL-04-04 | Frost Elk | walk ticks 30–300 | two Echo Bridges solid ticks 60–170, 170–280; false |
| `ECHO-11` | LVL-04-05 | Courier | glide ticks 0–120 | holds `plate_b` (17,5) from tick 120; true |

### 8.5 Content pipeline

Authoring tool (`StageAuthoringTool`, `GAME-STAGE-01`) → schema/solver/hint/shard validation (`GAME-SOLVER-01`) → human play check on 2 device classes. Rejection criteria: unsolvable; single-tick windows (< 6 ticks); ambiguous read; > 1440 ticks; hint mismatch; duplicated idea; unreachable shard; > 40 % over expected time. Rate ≈ 2 stages/week/designer once tooled (ASM). Offline premium → bad stage rolled back by app update with full solver re-run. Post-launch content `N/A` (no live ops; optional backlog in `release-legal.md` §2.3).

---

## 9. Narrative and world (owner: `narrative.md`)

- **Premise:** The frozen wave freezes Hearthmere village and traps its inhabitants inside ice formations; Nivo wakes with the Keeper's gift. Ancient Rimewright ruins show the frozen world is a seal over the gentle **Cinderhart**, whose waking would melt the eternal ice; the frozen wave was the seal's last pulse calling a new Keeper. Chapter 4 reveals the truth at the Frozen Heart; Nivo makes the **Keeper's Choice** — **Keep the Seal** or **Break the Seal** — two hopeful epilogues.
- **Cast (`CHAR-01..05`):** `CHAR-01` **Nivo** (young snow fox; wants to free his village; flaw: launches before looking; change: plans his momentum and listens to the ice) · `CHAR-02` **Pip** (snow bunting companion freed in CH-02; wants to see the sun; flaw: nosy about shiny shards; change: brave scout) · `CHAR-03` **Ysol** (grandmother frozen in ice at Hearthmere; wants Nivo safe; flaw: hid the Keeper stories; change: trusts him with the truth) · `CHAR-04` **Echo-Kael** (last Rimewright Keeper's echo; wants the promise finished; flaw: bound to "the ice must hold"; change: accepts Nivo's choice) · `CHAR-05` **The Cinderhart** (colossal gentle ember-backed giant beneath the Heart; wants to wake; flaw: its waking is thaw; change: renewal, not villainy).
- **Story arc:** 35 beats `STB-001..STB-035` — 4 chapter openings, 24 stage memory beats, 4 chapter closings, Keeper's question `STB-032`, epilogues `STB-033/034`, credits coda `STB-035`. Each beat ≤ 2 short lines, skippable, keyed (`STR-STB-*`), replayable in the Echo Archive; full text in `narrative.md` §4.
- **Mystery boxes:** CH-01 why the wave spared the road (answered `STB-024`); CH-02 who walked the forest routes (answered `STB-018/024`); CH-03 what the ice keeps and why the seal fades (answered `STB-025/030/031`); CH-04 should the world stay frozen (answered by the player's choice `STB-033/034`).
- **Final decision (`SCR-PLAY-06`, `DEC-012`):** A **Keep the Seal** — renew the winter; Hearthmere thaws in a sheltered pocket; Nivo becomes Keeper; world stays safe and still. B **Break the Seal** — the eternal ice becomes the First Spring; the Cinderhart wakes gently beside Nivo. Both equally sized, no timer, no default selection, confirm dialog, "Not yet" defers with nothing lost, choice locked once confirmed; the other epilogue stays available in the Archive after completion.
- **World change visible:** Chapter Map warms per chapter (windows glow, creatures shimmer awake, murals light, heart blooms); epilogues change the map background.

---

## 10. UI and design system (owner: `screens-and-ui.md`)

### 10.1 Screens (`SCR-*`, 19)

`SCR-BOOT-01` Splash & Loading · `SCR-MENU-01` Main Menu · `SCR-MENU-02` Chapter Map (Stage Select) · `SCR-MENU-03` Echo Archive · `SCR-SYS-01` Pause · `SCR-SYS-02` Settings · `SCR-SYS-03` Privacy & Consent · `SCR-SYS-04` Credits & Licences · `SCR-SYS-05` Confirm Dialog & Toast host · `SCR-SYS-06` How to Play · `SCR-SYS-07` Save Recovery · `SCR-PLAY-01` Pre-Stage Card · `SCR-PLAY-02` Gameplay Stage + HUD · `SCR-PLAY-03` Story Beat Overlay · `SCR-PLAY-04` Stage Complete · `SCR-PLAY-05` Hint Panel · `SCR-PLAY-06` Final Decision · `SCR-PLAY-07` Chapter / Epilogue Card · `SCR-TUT-01` Tutorial Coach Overlay. N/A screens: Shop/Purchase/Restore, Ad offers, Daily Reward/Puzzle, Notification Settings, Rate prompt, Language screen, Parent Gate, Offline/Error popup (offline game), purchase/notification paths.

### 10.2 Design tokens and layout

- **UI tokens:** `--bg-deep #0B1B2E`, `--bg-panel #12304D`, `--surface #1A4266`, `--surface-raised #23557F`, `--border #3E7BA6`, `--text-primary #F2FAFF`, `--text-secondary #B8D4E8`, `--accent-ice #8CE7FF`, `--accent-warm #FFC857`, `--accent-warm-deep #E8A93A`, `--success #7BE3A8`, `--warning #FFD166`, `--error #FF8A8A`, `--disabled #3A4F66`, `--focus #9FE8FF`, `--selected #BFEFFF`, `--pressed-tint #D9A53B`. Contrast targets: normal text ≥ 4.5:1, large/essential UI ≥ 3:1.
- **2.5D look:** top-left 45° light, bevels 10/8 px buttons + 8/12 px panels, 3–4 layers, soft shadows E1 0/6/12 35 %, E2 0/12/24 45 %, E3 0/16/32 50 % `#050E1A`, 4 px `#0B1B2E` outline, 2–3 stop gradients, 3 % grain, elevation stack E0–E3; pressed buttons travel down by their bevel and spring back.
- **Typography:** `AST-FONT-001` **Fredoka** (display, SIL OFL 1.1) + `AST-FONT-002` **Nunito Sans** (body, OFL 1.1). Scale at 1920×1080: Title 72/82, Heading 44/54, Body 28/40, Button 30/38, Caption 22/30, Number 34/40. Text 100 %/150 % setting; expansion 35 %; no text baked into images except logo.
- **Layout:** reference 1920×1080 landscape; 16:9–21:9 mobile, 4:3/16:10 tablets letterboxed, desktop 1280×720–2560×1440 resizable; 8 px spacing scale; touch targets ≥ 96 px (≈48 dp); primary actions in lower third; 7-case layout test matrix at 100/150 % text.
- **Components (20):** PrimaryButton, SecondaryButton, IconButton, Toggle, Slider, Tab, Card, Popup, Toast, ProgressBar, ShardChip, StageNode, ChapterNode, SealChip, EchoStatusBar, LaunchReticle+PowerArc, FocusRing, DialogueRibbon, Tooltip, ConfirmDialog — every state has `ANM`/`SFX` IDs.
- **UI asset inventory:** 40 UI IDs `AST-UI-001..040` (frames, buttons with 4 states each, toggle/slider/tabs, focus ring, map nodes, progress, HUD icon atlas 16 icons, surface legend atlas 12 icons, reticle, power arc, dialogue ribbon, chips, pips, mode chip) — full table in `screens-and-ui.md` §9.
- **Unity UI plan:** scenes Boot/Gameplay/Cinematic; 4 canvases (Boot 0, WorldHud 10, Popup 20, Toast 30), CanvasScaler 1920×1080 match 0.5, SafeAreaRoot, popup stack max 2, sorting layers −30/−20/−10/0/+20, Addressables groups, folder structure.

---

## 11. Art and asset pipeline (owner: `art-assets.md`)

- **Direction:** frost-luminous, storybook-soft, hand-carved, wistful, tactile; 2.5D hybrid — 3D-rendered stylised characters/props as sprites on layered 2D stage planes, no runtime 3D meshes (`ASM-016`). Materials: clear blue ice with caustics, matte powder snow, slate rock with snow caps, amber hearth glass, violet boost crystal, translucent ghost-frost, carved stone with gold seams.
- **Chapter palettes/motifs:** CH-01 Hearthmere (dusk indigo `#12233F` + amber `#FFC857` + ice `#8CE7FF`; lantern-posts, cottages) · CH-02 Slippery Forest (teal `#0F3340` + mint aurora `#7FFFE0`; glass pines, frozen brook, creatures in ice) · CH-03 Rimewright Halls (slate blue `#1B2A4A` + gold seams `#FFD166` + violet `#B388FF`; spiral runes, arches, echo fountains) · CH-04 Heart of the Frost (plum `#1A1633` + aurora `#8CEBFF`/`#FF9BD2` + ember `#FFB347`; crystal heart, sleeping Cinderhart).
- **Surface & echo identity kit (never colour-only):** Slick Ice `#BFE9FF` ● · Slow Snow `#E8EEF2` ▲ · Grip `#2E7C99` ■ · Boost `#B388FF` ◆ · Echo `#9FE8FF`/`#B388FF` ◈ · Hazard `#6B7A8C` ✕ · Rune ⬢ · Plate ▣ · Memory Slab ✺ · Echo Fountain arch+antlers/snowball/wing · Echo Bridge ◈ lattice · Echo Door ◈ + two pips · Echo Shard `#FFE29A` ✦ · Exit Crystal ✧; colour-blind-safe alternate hexes listed in `art-assets.md` §4; high-contrast mode adds 3 px white outlines.
- **Asset register totals (150 IDs):** BRAND 4 · STORE 4 generated (+6 screenshots +1 preview video source-only) · ENV 24 (4 layers × 4 chapters + 4 terrain atlases + 4 deco atlases) · CHAR 10 static sheets/tableaus (+23 generated `ANM-CHAR` sheets) · OBJ 38 · VFX 18 · UI 40 · STORY 10 · FONT 2 (source-only). Global import: sRGB, PPU 100, ASTC 6×6 mobile / BC7 desktop, atlases UI 2048² / Icons 1024² / ENV 1024², naming conventions, placeholder policy `TEMP-ASSET-001..020` (never ship).
- **Budgets (ASM):** texture memory ≤ 96 MB low-end; total ≤ 148 generated visual files + 23 sheets + 95 SFX + 14 music (see `asset-engine.md`).

---

## 12. Animation, audio and haptics (owner: `animation-audio.md`)

- **Animations `ANM-*` (131):** UI 30 · MAP 6 · OBJ 30 · CHAR 23 (frame-based generated sheets, 512/256/1024 px cells) · VFX 12 (combo steps 1–6) · PLAY 6 · TUT 6 · AMB 16 (4 layers × 4 chapters) · CAM 2. 23 character sheets are generated; 108 animations are procedural engine tween/shader/particle rows in `asset-engine.md` §12. Buttons have idle/focus/press (60 ms, moves by bevel)/release spring (160 ms)/disabled/locked/success/error. Every row has a reduced-motion alternative; ambient loops pause on popup/pause/background/off-screen.
- **SFX (`SFX-*`, 59 base IDs → 95 variant files):** UI 12 (21 files) · CHAR 19 (30 files: Nivo 11, Pip 3, Ysol, Echo-Kael, Cinderhart 2, Frost Elk, Courier) · OBJ 28 (44 files). Chain pitch ladder G4 392 / A4 440 / B4 494 / D5 587 / E5 659 / G5 784 Hz, resets at run end; 2–4 % pitch variation; quiet dips 150–300 ms before payoffs.
- **Music (`MUS-001..014`):** `MUS-001` main theme · `002` map theme · `003` CH-01 ambient · `004` CH-02 ambient · `005` CH-03 ambient · `006` CH-04 ambient · `007` stage solve stinger · `008` chapter milestone stinger · `009` final decision/epilogue theme · `010` credits theme · `011` tension layer · `012` reward layer · `013` mystery echo layer · `014` run pulse. Adaptive: base ambient + run pulse (RUN) + mystery layer (echo armed/playing) + tension layer (hazard stages) + reward layer (chain ≥ 2); crossfades per track; quiet dips; pause low-pass −6 dB.
- **Haptics `HAP-001..007`:** light tap, launch kick, chain light, chain strong, landing/door, stage complete, milestone/epilogue — optional toggle default **off**, never the only feedback.
- **Mix:** Master 0 dB, Music −6 dB, SFX −3 dB, Character −4 dB, UI −4 dB; −16 LUFS integrated; peaks < −1 dBTP; SFX ≤ −3 dBFS peak; 24-voice limit with priority steal; sound-off substitutes for every cue; captions default On.

---

## 13. Analytics and privacy (owner: `analytics-privacy.md`)

- **25 events `ANL-001..025`, consent-gated (off by default), PII-free, abstract wrapper, queue cap 500, dedupe keys, offline retry:** `ANL-001` app_open · `002` first_open · `003` session_start · `004` session_end · `005` tutorial_step · `006` tutorial_complete · `007` stage_start · `008` stage_complete · `009` stage_quit · `010` hint_used · `011` undo_used · `012` stage_restart · `013` echo_recorded · `014` echo_activated · `015` shard_collected · `016` run_launch · `017` chapter_complete · `018` final_choice_made · `019` epilogue_complete · `020` setting_changed · `021` consent_changed · `022` error_logged · `023` save_failed · `024` archive_viewed · `025` story_skipped. No ad, purchase or notification events exist.
- **Consent:** `SCR-SYS-03`, never a first-launch wall; decline as easy as accept; rejecting leaves play identical; withdrawal deletes the queue (`ANL-021` only consent event).
- **KPIs / decision rules (`ASM`):** tutorial completion ≥ 80 %; first stage completion ≥ 85 %; first-try 85–95 % Ch1, 60–78 % mid, 45–55 % expert; stage completion ≥ 70 %; hint rate ≤ 35 %; echo activation ≥ 80 % on echo stages; session 10–20 min; stages/session 2–4; quit ≤ 15 %; story skip ≤ 25 %; crash-free ≥ 99.5 %; save failures ≤ 0.1 %. Warning signs → fix the design, never add pressure/ads.
- **Technical health:** sanitised `ERR-*` codes only; no stack traces/paths/PII; retention ≤ 90 days or until sent; no experiments at launch; feature flags `GAME-FLAGS-01`.

---

## 14. Technical plan (owner: `technical-plan.md`)

- **Baseline:** Unity **6000.3 LTS** (verify patch), URP 2D Renderer, Linear, IL2CPP (ARM64/x64), Input System 1.14, TextMeshPro, Unity Localization 1.5, Addressables 2.x, Unity Test Framework, Git + LFS. Min OS: Android 8.0 (API 26)+, iOS 15+, Windows 10 x64 / macOS 12+.
- **Architecture:** `Game.Domain` (pure C#: slide, device, echo, solver) ← `Game.Application` ← `Game.Infrastructure` / `Game.Presentation`; 17 `GAME-*` systems + `ORG-PIPE-01` / `ORG-SKILLS-01`: `GAME-CORE-01` state machine, `GAME-INPUT-01` intents, `GAME-STAGE-01` loader/validator, `GAME-SLIDE-01` fixed-point simulation, `GAME-DEVICE-01` devices, `GAME-ECHO-01` record/replay, `GAME-SOLVER-01` headless solver (editor/CI only), `GAME-SAVE-01`, `GAME-UI-01`, `GAME-AUDIO-01`, `GAME-VFX-01`, `GAME-CAM-01`, `GAME-TUT-01`, `GAME-HINT-01`, `GAME-ANALYTICS-01`, `GAME-CONSENT-01`, `GAME-FLAGS-01`. Error codes `ERR-STAGE-001..003`, `ERR-SAVE-001..002`, `ERR-AUDIO-001`, `ERR-UI-001`, `ERR-ANL-001`.
- **Save (`save-schema/1`):** progress (stages completed, shard flags, unlocked stage, final choice, epilogue seen), story (beats/cards seen), settings, tutorial flags, consent, assist counters, stats; atomic write (tmp → replace) + backup `.bak`; corrupt main → backup → `SCR-SYS-07`; migration chain; no timed systems (clock manipulation irrelevant); no cloud save; max 128 KB.
- **Determinism:** Q16.16 fixed point, 60 Hz/2 substeps, integer Newton sqrt, no RNG, deterministic order, per-tick state hash; 10 states × 100 runs on 2 device classes; solver replays every stage's solution with zero-tick tolerance; run timeout 1440 ticks; settled = GRIPPED or 30 ticks `|v| < 30 px/s`.
- **Budgets (`ASM`):** 60 FPS target / 30 FPS floor; low-end Android draw calls ≤ 80, working memory ≤ 650 MB, textures ≤ 96 MB, audio ≤ 24 MB, Android AAB ≤ 180 MB, iOS ≤ 220 MB, desktop ≤ 250 MB; cold start ≤ 4.0 s low-end; stage load ≤ 1.2 s low-end (target 0.8 s); restart ≤ 0.6 s; GC ≤ 0.5 KB/frame hot path; 30-min soak (no leaks, stable FPS/memory ±5 %, no thermal crash).
- **Platforms:** Android AAB (minSdk 26), iOS IPA (arm64), desktop x64 (zip/dmg, direct download). **Build/CI:** semantic version + build number; CI runs compile, EditMode, solver over 24 stages, stage/asset validation, PlayMode smoke, build, size/lint (debug strip), artifact upload; `ORG-PIPE-01` adopted later via CONFIGURE. **Debug/cheat menu** (unlock stages, jump, set choice, shards, ×4 run, state hash, dumps) compiled out of release and checked by `TC-BLD-001`.
- **Multiplayer/network:** `BLOCKED if requested` — not requested; none designed.

---

## 15. Accessibility and localization (owner: `accessibility-localization.md`)

- **Measurable rules:** contrast 4.5:1 / 3:1; colour-blind high-distinction palette + glyph/pattern/label backups for every coded element; sound-off whole game + visual substitutes; reduced motion removes shake/slow-mo/zoom/parallax/ambient/flash/bounce; flash ≤ 3/s, no full-screen white flash; text 100/150 %; screen-reader labels/announcements; full keyboard path incl. numeric aim; touch targets ≥ 96 px (≈48 dp) with 8 px gaps, lower-third primary actions; haptics toggle default off; high-contrast outlines; captions default on; accessible tutorial modes; safe pause/exit.
- **Settings (`SCR-SYS-02`):** Music/SFX/UI volume, Mute all, Haptics, Reduced motion, High contrast, Colour-blind palette, Captions, Text size, Aim mode (Drag/Numeric), Fast-forward (Hold/Toggle), Show aim numbers, Show tips again, Privacy & Consent, How to Play, Restore defaults, Credits.
- **Localization:** English only (`en`, ASM-014), all strings keyed (`STR-*`), fonts Latin-ext, expansion 35 %, RTL `N/A — English-only launch`; workflow key extraction → pseudo-localization → translation (future) → in-context QA; missing key → `ERR-UI-001` fallback.
- **Launch playthrough tests:** sound-off, reduced-motion, keyboard-only, 150 % text, colour-blind simulation, flash analysis (`TC-A11Y-001..015`) — `HOLD` until build.

---

## 16. QA and playtesting (owner: `test-notes.md`)

- **115 test cases (specified, not executed):** UI 14 · INP 6 · GP 24 · DAT 3 · TUT 4 · SAV 6 · PRG 4 · PLT 4 · ERR 2 · ANI 8 · AUD 8 · A11Y 15 · ANL 6 · ETH 3 · PRF 6 · BLD 2. Coverage: every REQ (33) and every entity family mapped (§2 of `test-notes.md`). Simulators `N/A — no economy/ads`.
- **Device matrix:** low/mid/high/notched Android, iPhone SE-class, modern iPhone, iPad, Windows 10 laptop, macOS 12+; evidence stored in team tracker with build/device/date.
- **Playtest protocol:** Round 1 prototype (5 players, Gate 4 thresholds incl. twist-comprehension ≥ 4/5) and Round 2 vertical slice (5–8 players); consent, guardian consent for minors, no personal data.
- **Prototype (Gate 4) scope:** Stages P1 = LVL-01-01 layout, P2 = LVL-02-01 layout; `TEMP-ASSET-001..020` placeholders mapped to final assets; **outcome: `HOLD — awaiting prototype test results`** (`OQ-014`).
- **Gate 6:** **`HOLD — verification pending`** (assessed at Checkpoint 3, 2026-12-21): 9 verification items listed in `test-notes.md` §6 (prototype round, 115 TCs, solver over 24 stages, accessibility playthroughs, flash/repeatability/soak/profiling, consent/analytics & build lint, Round 2 playtest, licence/trademark/legal sign-off, store assets/metadata). **Regression smoke list:** 15 checks (`test-notes.md` §7).

---

## 17. Release, legal and production (owner: `release-legal.md`)

- **Policy:** `POL-001..010` (Google Play policies, target API, Apple review, IARC age rating, data safety, app privacy, store assets for Play/App Store, ESRB, PEGI) — all URLs reachability-checked 2026-12-21; conservative values; "verify current platform policy".
- **MVP scope:** 24 stages, 4 chapters, 19 screens, all mechanics/echo timelines/story, 150 AST assets, 23 sheets, 95 SFX, 14 music, 7 haptics; Android/iOS/desktop; English only; premium one-off. **Cut list:** bonus stages, extra languages/VO, cloud save/achievements/leaderboards, daily/events/notifications, photo mode, gamepad glyph set, browser build. **Post-launch backlog:** optional Updates 1–3 ideas only (no live ops).
- **Milestones (`ASM`):** M0 build-start gate → M1 2-day greybox prototype → M2 prototype playtest (week 1) → M3 vertical slice (weeks 2–5) → M4 content production (weeks 6–13) → M5 beta/Round 2 (weeks 14–15) → M6 soft launch Android pilot (weeks 16–17, CA/AU/NZ) → M7 launch (week 18) → M8 90-day post-launch. Roles: product owner/designer, Unity developer, artist/UI, contract audio, shared QA, producer/business owner, legal/privacy reviewer; budget assumptions labelled `ASM`; sign-off table pending (no sign-offs claimed).
- **Store:** platform checklists; copy (short ≤ 80 chars, ~140-word long description, feature bullets, keywords, category Puzzle); 6-screenshot plan with truthful captions; 20 s preview storyboard (hook in first 3 s: "Slide. You can't stop."); asset list; no guaranteed retention/revenue/addiction claims.
- **Soft launch:** 2–4 weeks Android pilot, ≥ 300 installs / ≥ 40 ratings; metrics/gates Proceed/Tune/Fix/Stop (`ASM`); 90-day post-launch plan weeks 1–2 monitor/hotfix, 3–4 tune, 5–8 Update 1 (if approved), 9–12 Update 2 + satisfaction review; offline rollback = store re-release + local flags.
- **Legal/privacy:** ethics summary (34 rows PASS design; 0 open FIX); age rating 13+, IARC expected ESRB E/E10+, PEGI 7–12 (verify); privacy policy outline; data inventory (local save, random install ID, 25 events, sanitised error codes, consent choice — no personal data, no sale); children's rules (13+, not child-directed; no ads/ATT/UGC); disclosures "No ads. No in-app purchases."; regional laws flagged for legal review (GDPR/UK GDPR, CCPA/CPRA, COPPA, platform data safety); **licence register `LIC-001..014`** (Fredoka OFL, Nunito Sans OFL, original audio, original art, Unity packages, org pipeline/skills, Python PSF); IP clearance: original mechanics/art/names, trademark search pending (`RSK-014`); terms/support/incident process.

---

## 18. Asset engine summary (owner: `asset-engine.md`)

| Metric | Count |
|---|---|
| Total generated outputs | **280** |
| Visual assets `AST-*` generated (BRAND 4, STORE 4, ENV 24, CHAR static 10, OBJ 38, VFX 18, UI 40, STORY 10) | 148 |
| Frame-based character animation sheets `ANM-CHAR-001..023` | 23 |
| SFX variant files (`SFX-UI` 21, `SFX-CHAR` 30, `SFX-OBJ` 44) | 95 |
| Music tracks/layers `MUS-001..014` | 14 |
| Procedural animation implementation rows (`ANM-*` non-character) | 108 |
| Source-only (fonts 2, screenshots 6, preview video 1) | 9 |
| Missing assets / prompt check failures | **0 / 0** |

**Coverage audit: PASS — zero missing prompts** (every required ID appears in exactly one prompt row per output; no grouped rows; no `TEMP-ASSET` remains in the pack). Final audit re-run at Checkpoint 3 (2026-12-21): 280/280 generated rows present, 108 procedural rows present, 9 source-only rows listed, Missing = 0, Prompt check failures = 0.

---

## 19. Registers snapshot

### 19.1 Assumptions (`ASM-001..017`, all Confirmed by user 2026-12-21 — DEC-020; owner `registers/assumptions.md`)

| ID | Assumption | Validation plan |
|---|---|---|
| ASM-001 | Preset Standard | Confirm OQ-003 |
| ASM-002 | Mobile landscape (iOS 15+/Android 8+) + desktop secondary; min 2 GB Android | Confirm OQ-001 |
| ASM-003 | Premium one-off; no ads/IAP/live ops | Confirm OQ-002 |
| ASM-004 | Audience 13+, family-safe, reading age 11+ | Confirm OQ-008 |
| ASM-005 | 4 chapters × 6 stages = 24; 2–6 min each | `levels.md`; confirm OQ-006 |
| ASM-006 | Session 10–20 min | Gate 4/5 timing; confirm at Checkpoint 2 |
| ASM-007 | Untimed, no-fail, safe-return, free undo/restart | Confirm OQ-011; fairness playtest |
| ASM-008 | Deterministic Q16.16 fixed-point sliding model | Prototype + solver tests; DEC-006 |
| ASM-009 | Aim-and-launch + device/echo taps; no direct braking | Confirm OQ-004; greybox usability |
| ASM-010 | Four surface classes + echo state, colour + pattern + glyph + sound | Colour-blind simulation + playtest |
| ASM-011 | Both self-echo and ancient echoes; two-echo locks; max 2 sources | Confirm OQ-010; prototype P2; tests |
| ASM-012 | Binary hopeful final decision | Confirm OQ-005; narrative review |
| ASM-013 | No voice-over; non-verbal + on-screen text | Confirm OQ-009 |
| ASM-014 | English-only launch; strings externalised | Confirm OQ-009 |
| ASM-015 | Small team; 14–18 weeks | Confirm OQ-006 |
| ASM-016 | Hybrid 3D-rendered sprites on layered 2.5D planes | Confirm OQ-007; prototype spike |
| ASM-017 | Optional 3 Echo Shards/stage (72 total) | Confirm OQ-013; `levels.md` |

### 19.2 Open questions (`OQ-001..014`: `OQ-001..013` resolved by DEC-020; `OQ-014` open; owner `registers/open-questions.md`)

`OQ-001` platform/orientation/min device · `OQ-002` business model · `OQ-003` preset · `OQ-004` control model · `OQ-005` final decision structure · `OQ-006` content size/team/timeline · `OQ-007` art approach · `OQ-008` age band · `OQ-009` localization/VO · `OQ-010` echo sources · `OQ-011` hazards/fail states · `OQ-012` canon (village/ancients/creature) · `OQ-013` optional collectibles (all resolved — user kept defaults, DEC-020) · `OQ-014` Gate 4 prototype results (open).

### 19.3 Decision log (`DEC-001..020`; owner `registers/decision-log.md`)

`DEC-001` Standard preset default · `DEC-002` new public repo (`WaterWheelSite/ice-slide-challenge`), user choice · `DEC-003` title/slug · `DEC-004` classification axes · `DEC-005` Gate 1 baseline assumptions · `DEC-006` deterministic sliding model numbers · `DEC-007` plan-then-watch runs; echoes start at launch/trigger tick · `DEC-008` echo system rules (capacity 2, recording, ghost interaction set) · `DEC-009` no-fail safe-return, persistence, undo/restart, exact resume · `DEC-010` no score/stars/currency; optional 72 shards; free 3-tier hints; auto-assist · `DEC-011` 24 stages, one new element per stage, 10 full samples, 2 JSON examples · `DEC-012` narrative canon (Hearthmere, Rimewrights, Echo-Kael, Cinderhart, Pip, Ysol, Frost Elk; Keep/Break the Seal) · `DEC-013` 25 consent-gated analytics events · `DEC-014` art direction & budgets (150 AST, 23 sheets, 131 ANM, 59/95 SFX, 14 MUS, 7 HAP) · `DEC-015` fonts Fredoka + Nunito Sans (OFL) · `DEC-016` English-only, no VO · `DEC-017` Gate 2 reuse outcome (all NEW; pipeline CONFIGURE; skills REUSE) · `DEC-018` Gate 4/6 `HOLD` honesty · `DEC-019` Checkpoint 3 final handoff · `DEC-020` user ratified all assumed defaults ("Keep defaults"; resolves OQ-001..OQ-013; closes RSK-012).

### 19.4 Risk register (`RSK-001..014`: 13 open with mitigations, 1 closed (`RSK-012` by DEC-020); owner `registers/risk-register.md`)

`RSK-001` echo becomes gimmick (Med/High) · `RSK-002` physics imprecise/unreadable (Med/High) · `RSK-003` touch aiming fiddly (Med/High) · `RSK-004` 24-stage scope (High/Med) · `RSK-005` determinism/solver edge cases (Med/High) · `RSK-006` echo sync bugs (Med/High) · `RSK-007` mobile GPU/particles budget (Med/Med) · `RSK-008` photosensitivity/motion (Med/High) · `RSK-009` colour-blind surface confusion (High/High) · `RSK-010` art/VFX cost (Med/High) · `RSK-011` story without VO (Med/Med) · `RSK-012` wrong platform/business model (Low/Med) — **Closed** (DEC-020) · `RSK-013` solvability regressions (Med/Med) · `RSK-014` licence/IP/title collision (Low/High).

### 19.5 Policy register (`POL-001..010`; owner `registers/policy-register.md`)

`POL-001` Google Play Developer Policies · `POL-002` Google Play target API · `POL-003` Apple App Review Guidelines · `POL-004` IARC age rating · `POL-005` Google Play Data safety · `POL-006` Apple App privacy details · `POL-007` Google Play store listing assets · `POL-008` Apple product page assets · `POL-009` ESRB ratings guide · `POL-010` PEGI age ratings — all checked 2026-12-21 (HTTP 200), next review 2027-03-21 / submission day; verify current platform policy.

### 19.6 Licences (`LIC-001..014`; owner `release-legal.md` §5.5)

`LIC-001` Fredoka (SIL OFL 1.1) · `LIC-002` Nunito Sans (SIL OFL 1.1) · `LIC-003` original music/SFX · `LIC-004` original visual art/animation · `LIC-005` Unity 6000.3 LTS · `LIC-006` URP 2D · `LIC-007` Input System · `LIC-008` TextMeshPro/UGUI · `LIC-009` Unity Localization · `LIC-010` Addressables · `LIC-011` Unity Test Framework/NUnit · `LIC-012` unity-publishing-pipeline (org) · `LIC-013` game-dev-unity-skills (org docs) · `LIC-014` Python 3.11+ stdlib (PSF). Verification dates pending where noted.

### 19.7 Requirements (`REQ-001..033`, all Specified; owner `registers/requirements.md`)

| REQ | Statement (short) | Pri | Tests (first) |
|---|---|---|---|
| REQ-001 | Momentum sliding; no direct stop; slopes; `v_max` clamp | P0 | `TC-GP-002` |
| REQ-002 | Aim-launch direction/power with indicator; feedback ≤ 100 ms | P0 | `TC-INP-001` |
| REQ-003 | Curved walls/slopes deterministic elastic redirects | P0 | `TC-GP-005` |
| REQ-004 | Precision grip landing; misses safe-return | P0 | `TC-GP-024` |
| REQ-005 | Slow/Boost/Stop surfaces with distinct coding | P0 | `TC-GP-004` |
| REQ-006 | Chain sliding: switches, barrier, shards in one run | P0 | `TC-GP-019` |
| REQ-007 | Devices deterministic (movers, rotators, waterfalls, bridges, echo devices) | P0 | `TC-GP-015` |
| REQ-008 | Self-recorded echo record/replay/hold; non-colliding | P0 | `TC-GP-011` |
| REQ-009 | Ancient echoes, hidden paths, timing, two-echo doors | P0 | `TC-GP-013` |
| REQ-010 | Determinism across 2 device classes; solver parity | P0 | `TC-GP-001` |
| REQ-011 | 4 chapters in order; sequential unlock | P0 | `TC-PRG-001` |
| REQ-012 | Untimed, no-fail, safe-return, free undo/restart | P0 | `TC-GP-021` |
| REQ-013 | Teaching stage per mechanic; skippable/replayable coach | P0 | `TC-TUT-001` |
| REQ-014 | Free 3-tier solver-validated hints | P1 | `TC-UI-006` |
| REQ-015 | 4-chapter story via beats/echoes; mechanism + Cinderhart reveal | P0 | `TC-UI-013` |
| REQ-016 | Binary untimed helpful final choice, locked, fair | P0 | `TC-PRG-004` |
| REQ-017 | Never colour-only; contrast; colour-blind palette | P0 | `TC-A11Y-001` |
| REQ-018 | Flash ≤ 3/s; reduced-motion alternatives | P0 | `TC-A11Y-005` |
| REQ-019 | Sound-off playable; captions on; visual substitutes | P0 | `TC-A11Y-004` |
| REQ-020 | Atomic save + backup; corruption recovery; persistence | P0 | `TC-SAV-001` |
| REQ-021 | Premium build: no ads/IAP/purchase prompts/paid randomness | P0 | `TC-ETH-001` |
| REQ-022 | Consent-gated PII-free analytics; reject harmless; withdrawal | P0 | `TC-ANL-001` |
| REQ-023 | Performance budgets on minimum device + 30-min soak | P0 | `TC-PRF-001` |
| REQ-024 | Optional 3 shards/stage; never gating | P1 | `TC-GP-020` |
| REQ-025 | Echo Archive revisit/replay | P1 | `TC-UI-012` |
| REQ-026 | Automated stage/solver/hint validation before release | P0 | `TC-GP-022` |
| REQ-027 | Echo capacity ≤ 2; ghost interaction set bounded | P0 | `TC-GP-012` |
| REQ-028 | Device timing/carry rules; player toggles instant | P0 | `TC-GP-015` |
| REQ-029 | 1440-tick timeout; settled/stuck safe-return | P0 | `TC-GP-008` |
| REQ-030 | Collapsing bridge 48-tick countdown; ghosts don't trigger | P0 | `TC-GP-017` |
| REQ-031 | Persistent attempt state; UNDO snapshots ≤ 30; RESTART resets | P0 | `TC-GP-021` |
| REQ-032 | Coach prompts ≤ 14 words, non-blocking, skip/replay | P1 | `TC-TUT-002` |
| REQ-033 | Background auto-pause + exact resume (`SYS-006r`) | P0 | `TC-UI-004` |

---

## 20. Traceability summary (owner: `registers/traceability.csv`, 183 rows)

Rows link requirement → design section → system → component → asset/data → test → evidence: 33 requirement rows + 24 stage rows + 19 screen rows + 19 mechanic rows + 11 echo timeline rows + 4 chapter rows + 10 story-beat rows + 12 control rows + 9 animation-family rows + 3 SFX-family rows + 14 music rows + 7 haptic rows + 5 analytics-group rows + 9 asset-family rows + 4 reward-family rows = **183 rows**; status `Specified` (build verification `HOLD`). Sample: `requirement,REQ-010,REQ-010,mechanics.md §4,GAME-SLIDE-01,FixedPointStep,stage-schema/1,TC-GP-001,Specified,mechanics.md §4`. Every story, content, UI, audio, animation, analytics and accessibility ID family resolves (checked by script against `registers/id-registry.md`; 0 unresolved).

---

## 21. Deliverable manifest summary (owner: `deliverable-manifest.md`)

`DEL-001` GAME-DESIGN.md Written · `DEL-002` PROGRESS.md Written · `DEL-003` profile.md Written · `DEL-004` module-activation.md Written · `DEL-005` reuse-register.csv Written (Gate 2, 20 rows) · `DEL-006` mechanics.md Written · `DEL-007` reward-map.md Written · `DEL-008` ethics-audit.md Written · `DEL-009` test-notes.md Written · `DEL-010` screens-and-ui.md Written · `DEL-011` levels.md Written (+ `DEL-027` `data/stages/LVL-02-01.json`, `LVL-03-04.json`) · `DEL-012` narrative.md Written · `DEL-013` economy.md `N/A — no currency/upgrades/shops/resources; linear unlock in levels.md; shards are collectibles` · `DEL-014` simulation.md `N/A — sliding physics is deterministic rules in mechanics.md; devices are scripted` · `DEL-015` ai-procedural.md `N/A — all 24 stages handcrafted` · `DEL-016` art-assets.md Written · `DEL-017` animation-audio.md Written · `DEL-018` monetization.md `N/A — premium one-off (ASM-003)` · `DEL-019` retention.md `N/A — no daily loop/streaks/notifications` · `DEL-020` technical-plan.md Written · `DEL-021` accessibility-localization.md Written · `DEL-022` analytics-privacy.md Written · `DEL-023` release-legal.md Written · `DEL-024` asset-engine.md Written (final deliverable; coverage PASS) · `DEL-025` registers/* Written (requirements 33, id-registry, assumptions 17, decision-log 18, open-questions 14, risk-register 14, policy-register 10, traceability 183) · `DEL-026` README.md Written · `DEL-027` data/stages/*.json Written.

No deliverable is Planned or Blank any more; Gate 4/6 verification items remain `HOLD` (evidence does not exist yet).

---

## 22. Final handoff — Checkpoint 3 (Gate 4 result and Gate 6 release-readiness assessment)

Assessed 2026-12-21. Owning detail: `test-notes.md` §6; `PROGRESS.md`; `registers/open-questions.md` (`OQ-014`); `registers/decision-log.md` (`DEC-018`, `DEC-019`).

### 22.1 Prototype summary and pass-test status

| Item | Status |
|---|---|
| Smallest prototype | Unity 2.5D greybox of Stages P1 ("First Slide" = LVL-01-01 layout) and P2 ("The Ice Remembers" = LVL-02-01 layout), ~6–8 min, `TEMP-ASSET-001..020`, full minimal flow (load → card → aim/launch → run → echo record/arm/replay → undo/restart → pause → Stage Complete → memory beat) |
| Protocol and thresholds | Round 1 with 5 target players (13+ puzzle/adventure): ≥ 4/5 understand P1 goal unaided; ≥ 4/5 explain unprompted that the echo solved P2; ≥ 4/5 want to play more; median enjoyment ≥ 4/5; median fairness ≥ 4/5; zero crashes/P0; input-to-feedback ≤ 100 ms on the minimum device (`test-notes.md` §4–§5) |
| Build / test run | Not built; 0 participants; no measurements exist |
| **Gate 4 outcome** | **`HOLD — awaiting prototype test results`** (`OQ-014`) — no PASS is claimed |
| To convert | Build P1/P2 on `GAME-SLIDE-01`/`GAME-DEVICE-01`/`GAME-ECHO-01`, run Round 1, record evidence, then set PASS / REVISE / CANCEL |

### 22.2 Release-readiness status

**Gate 6 outcome: `HOLD — verification pending`.** Release readiness is not claimed: no build, test execution, profiling, playtest, age-rating outcome, legal sign-off or store submission exists. The full Gate 6 criteria table is in `test-notes.md` §6.2. Summary: design-stage checks PASS (Ethics Audit 34/34 PASS with 0 open FIX; traceability 183 rows; all deliverables Written or N/A; `asset-engine.md` coverage PASS); build-dependent checks `HOLD` (P0/P1 defect status, save/load, device/aspect matrix, accessibility execution, privacy/age-rating/legal sign-off, analytics execution, performance budgets, store assets); monetization checks `N/A — not included (ASM-003)`.

### 22.3 Open items at handoff

| Register / family | Count | State |
|---|---|---|
| ASM | 17 (`ASM-001`..`ASM-017`) | All **Confirmed** by user 2026-12-21 (DEC-020); validate numbers in prototype/playtest |
| POL | 10 (`POL-001`..`POL-010`) | Checked 2026-12-21 (HTTP 200); verify current platform policy at build/submission; next review 2027-03-21 |
| OQ | 14 (`OQ-001`..`OQ-013` default decisions; `OQ-014` prototype result) | `OQ-001..013` **Resolved** (DEC-020); `OQ-014` **Open** |
| DEC | 20 (`DEC-001`..`DEC-020`) | Recorded |
| RSK | 14 (`RSK-001`..`RSK-014`) | 13 **Open** with mitigations; `RSK-012` **Closed** (DEC-020) |
| LIC | 14 (`LIC-001`..`LIC-014`) | Verification pending where noted |
| REQ | 33 (`REQ-001`..`REQ-033`) | Specified; build verification `HOLD` |
| TC | 115 | Specified; 0 executed |
| ETH | 34 rows | All PASS at design; build verification `HOLD` |
| TEMP-ASSET | 20 (`TEMP-ASSET-001`..`020`) | Prototype placeholders only; must be 0 in release |

### 22.4 Exact next actions with owners

| # | Action | Owner | Done when |
|---|---|---|---|
| 1 | Confirm or change the assumed defaults (`OQ-001`..`OQ-013`) — **Done 2026-12-21: user kept defaults (DEC-020)** | User | Recorded in Decision Log |
| 2 | M0 build-start gate: create Unity 6000.3 LTS + URP 2D project, CI skeleton, stage importer; verify `ORG-PIPE-01` profiles for Android/iOS/desktop | Unity developer + producer | M0 exit criteria met (`release-legal.md` §2.6) |
| 3 | Build the 2-day greybox prototype P1/P2 (`TEMP-ASSET-001..020`) with minimal `GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-INPUT-01`, `GAME-UI-01` | Unity developer + designer | Build runs on low-end Android + desktop; input-to-feedback ≤ 100 ms measured |
| 4 | Run Round 1 playtest (5 players) and record results; set `OQ-014` and Gate 4 outcome (PASS / REVISE / CANCEL) | Designer / QA | `test-notes.md` §5 and `OQ-014` updated with evidence; failed thresholds get a fix + re-test |
| 5 | Verify font licences, run trademark/similarity search, draft privacy notice, prepare IARC age-rating answers, verify Unity licence tier | Producer / legal reviewer | `LIC-001/002` verified; `RSK-014` closed or rename decided; privacy URL and rating ready |
| 6 | Proceed to vertical slice (M3), content production (M4), beta/Round 2 (M5), soft launch (M6), launch (M7) per `release-legal.md` §2.6 | Team per RACI | Milestone exit criteria met in order |

### 22.5 Build status — M0 build gate (started 2026-12-21)

Owner log: `.docs/build/BUILD-LOG.md`; decisions `DEC-021` (launch grace, object-cell convention, exit overlap, `I` ice-block char) and `DEC-022` (toolchain). Build artifacts: `unity/IceSlideChallenge/` (Unity 6000.3 LTS + URP 2D scaffold, shared Domain/Application C# core, greybox IMGUI presentation, editor scene builder/validator, EditMode tests, asmdefs), `tools/DomainHarness/` (headless runner), `.github/workflows/unity-ci.yml` (active `domain-harness` job; gated Unity job).

| Item | Measured result (2026-12-21, headless harness via in-box .NET Framework C# compiler) |
|---|---|
| Rule checks (`SelfTests`, 19) | **19/19 PASS** — fixed-point math, direction table, deterministic 60-tick flat-ice repeat, grip stop + sealed exit, Slow Snow rest + safe-return, elastic wall reflection, rune latch + exit win gating, Ice Barrier 620 vs 350 px/s, echo record → arm → ghost holds plate → win, rock catch + safe-return, 1440-tick timeout, undo/restart, avalanche zone timing, frozen waterfall gate, echo bridge solid while echo overlaps, echo door sockets, collapsing bridge countdown, moving block clears lane, boost accel + speed cap (M0 v2) |
| Stage validation + solver replay | **10/10 PASS — all Standard sample stages** (M0 v3, DEC-023/024): `LVL-01-01` 25°/60 % → Win tick 94; `LVL-01-04` 25°/50 % → Win tick 127 (chain 5, 3 shards); `LVL-02-01` record tick 18 → arm → 60°/100 % → Win tick 67; `LVL-02-04` toggle rotator → 0°/100 % → Win tick 93 (2 runes, 3 shards, chain 5); `LVL-03-01` arm elk → 15°/55 % → Win tick 114; `LVL-03-02` 0°/45 % shelter tick 19 → arm → 0°/0 % → Win tick 257; `LVL-03-04` record tick 49 → arm slab + courier → 0°/0 % → Win tick 192; `LVL-03-05` 20°/35 % record tick 50 → arm → 0°/35 % → Win tick 59; `LVL-04-02` record tick 47 → arm slab + courier → 0°/0 % → Win tick 102 (chain 8); `LVL-04-06` record tick 35 → arm slab + avalanche → 0°/0 % → Win tick 105 (chain 8) |
| Unity editor layer | **Not verified** — no Unity editor/.NET SDK installed on this machine; Presentation/Editor/Tests scripts, scene builder, packages and project settings are authored for Unity 6000.3 LTS and must be opened/compiled/run there |
| Gate 4 / Gate 6 | Unchanged: Gate 4 `HOLD — awaiting prototype test results` (`OQ-014`; Round 1 5-player playtest not run); Gate 6 `HOLD — verification pending` |

Next: open the Unity project on a machine with Unity 6000.3 LTS, build the greybox scene, play P1/P2, run EditMode tests, then run the Round 1 playtest (`test-notes.md` §5–§6.1).

## 23. Self-check (final, Gates 1–6)

- [x] **Gate 1 — Understand:** complete (profile, hypothesis, classification axes, risks, smallest prototype; conflicting-package question asked; public repo created; 18 ACTIVE / 5 N/A / 0 BLOCKED).
- [x] **Gate 2 — Reuse audit:** complete — org repos inspected 2026-12-21; 20 register rows; every `NEW` has a reuse-failure reason.
- [x] **Gate 3 — Design:** complete — all 18 active modules delivered; 24 stages (10 full samples), 19 screens, 150 assets (`AST`), 131 animations, 95 SFX files, 14 music, 7 haptics, 26 reward rows, 34 ethics rows PASS, 25 analytics events, 115 test cases, 33 requirements.
- [x] **Gate 4 — Prototype result:** **`HOLD — awaiting prototype test results`** (`OQ-014`); protocol and pass thresholds defined; no result fabricated.
- [x] **Gate 5 — Production plan & traceability:** complete — milestones, roles, budget, store plan, soft launch, 90-day plan; `registers/traceability.csv` 183 rows; all ID families resolve.
- [x] **Gate 6 — Release readiness:** **`HOLD — verification pending`** — 9 verification items listed (`test-notes.md` §6); design-stage ethics PASS, traceability PASS, asset-engine PASS; no release readiness claimed.
- [x] **Deliverables:** every Deliverable Manifest item is `Written` or `N/A — reason`; no empty placeholders; `asset-engine.md` exists with coverage audit **PASS — zero missing prompts** (280 generated rows + 108 procedural rows + 9 source-only; missing 0; prompt check failures 0).
- [x] **Registers current:** REQ 33 (Confirmed), ASM 17 confirmed (DEC-020), OQ 14 (13 resolved, OQ-014 open), DEC 20, RSK 14 (13 open, RSK-012 closed), POL 10, LIC 14, ETH 34, TC 115, traceability 183.
- [x] **No duplication across owning files** (master snapshot references owners); conflicts recorded in Decision Log.
- [x] **No fabrication:** no build, test run, playtest, profiling, rating or legal sign-off is claimed; Gate 4/6 outcomes are `HOLD`.
- [x] **Checkpoint 3 / final handoff delivered 2026-12-21** — no further `"continue"` required unless the user requests changes or answers OQs.
- [x] **M0 build gate started 2026-12-21 (DEC-021, DEC-022):** Unity 6000.3 LTS project scaffold, shared Domain/Application core, greybox presentation/editor scripts, EditMode tests and CI skeleton authored; headless harness measured **19/19 rule checks PASS** and **10/10 Standard sample stages solved** (LVL-01-01, 01-04, 02-01, 02-04, 03-01, 03-02, 03-04, 03-05, 04-02, 04-06) after M0 v2/v3 added movers/rotators/waterfalls/echo devices and all ten sample stages (DEC-023, DEC-024). Unity editor compile/play-mode verification is pending (no Unity on this machine); Gate 4 and Gate 6 remain `HOLD`. See `.docs/build/BUILD-LOG.md`.
