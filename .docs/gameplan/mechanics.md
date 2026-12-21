# Mechanics and Interaction — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/mechanics-and-interaction.md`. Feedback timings and colour/pitch escalation are owned by `references/game-feel-and-reward.md`; measurable accessibility rules by `accessibility-localization.md`; per-stage content by `levels.md`; story beats by `narrative.md`.

Conventions: every number below is `ASM` unless it is a hard rule from an owning file. Evidence labels per the design workflow (FACT-USER, FACT-PROJECT, MEASURED, ASM, PROPOSAL, DEC, OQ, RSK).

## 1. Core loop and play layers

**Core loop statement:** *Intention* — "I want to reach that grip pad / hold that plate / break that barrier." → *Action* — read the stage, set devices and arm echoes in Plan Mode, then drag to aim and release to launch Nivo. → *System response* — the deterministic fixed-tick simulation carries Nivo (and any armed echoes) through slopes, curves, friction surfaces and switch-linked devices. → *Feedback* — launch kick, slide trail, chain pops, echo shimmer, landing ring, sealed/exit cues. → *Consequence* — switches latch, plates hold, barriers shatter, bridges fall, doors open, the last-grip spot moves; the run ends at a grip slab, the exit, a catch, or timeout. → *Next decision* — arm a recorded echo, toggle a device, re-aim, undo, or finish the stage.

```
Read stage -> Plan (devices, echoes) -> Aim & launch -> [Deterministic run: Nivo + echoes]
      ^                                                              |
      |                                                              v
   Next stage <- Exit Crystal <- Consequence chain <- Feedback (pops, rings, shimmer)
```

### Play layers

| Layer | Time scale | Goal | Core action | Feedback / reward | Needs served | Psych rationale and evidence strength |
|---|---|---|---|---|---|---|
| Micro | 0.1–3 s | Pleasant, readable manipulation | Drag aim, toggle a device, arm an echo, launch | Aim reticle/power arc within 100 ms, toggle snap, launch kick, pitch-step chain pops | Competence; calm focus | Direct manipulation + immediate feedback clarify cause and effect (`player-experience-principles.md` §4; Heuristic) |
| Stage / run | 10 s–6 min | Solve the stage | Read, plan, launch, watch the run, adjust, chain a solution | Rune/plate/barrier/shard pops, echo shimmer, landing ring, Stage Complete payoff (`DM-016`) | Competence; curiosity | Flow/sawtooth difficulty; insight ("aha") and peak-end closure (`game-feel-and-reward.md` §4; Heuristic) |
| Session | 10–20 min | 2–4 stages + one story beat, stop cleanly | Stage loop repeated, chapter beat at boundaries | Stage Complete summaries, Echo Archive card, chapter milestone (`DM-024`) | Curiosity; relatedness | Zeigarnik/closure: each stage closes; a gentle chapter tease opens the next (`player-experience-principles.md` §8; Limited) |
| Daily | 1 day | **N/A — no daily loop** (Retention module NOT APPLICABLE; premium story adventure) | — | — | — | No habit loop is targeted; missing days has no cost |
| Long-term | Weeks (full story ≈ 2.5–4 h) | Free Hearthmere, uncover the mechanism, make the final decision | Master layered momentum and echo chains across 4 chapters | Chapter milestones, Echo Archive growth, two epilogues (`DM-024`, `DM-025`) | Relatedness; autonomy; completion | Narrative transportation and self-determination: the ending reflects the player's own choice (Limited/Heuristic) |

### Second-by-second loop (first stage, 0–30 s)

| Time | Player | System |
|---|---|---|
| 0–2 s | Taps Continue → stage card | `SCR-PLAY-01`: title, one-line goal, "Begin" |
| 2–6 s | Reads the stage: Nivo on a grip pad, slope, rune, exit | Coach `TUT-001`: "Drag from Nivo to aim, release to slide." |
| 6–10 s | Drags to aim; the reticle and power arc follow | `ANM-OBJ-023`/`024` reticle + arc; `DM-002` aim tick |
| 10–11 s | Releases; Nivo launches down the slope | Launch kick ≤ 100 ms (`ANM-CHAR-002`, `SFX-CHAR-002`, `DM-001`) |
| 11–14 s | Watches Nivo accelerate, hit the rune, land on the grip pad | Rune on (`DM-005`, pitch step 1), grip landing (`DM-013`), run ends |
| 14–18 s | Exit crystal opens; taps Launch again or taps the pad | Exit flare (`DM-015`); second launch reaches the exit |
| 18–22 s | Stage Complete overlay | `DM-016` payoff, summary, memory beat `STB-002` archived |
| 22–30 s | Reads the beat, taps Next | Story overlay closes; next stage card loads (≤ 0.8 s target, ASM) |

### Minute-by-minute loop

Stage card (3 s) → read and plan (15–60 s) → toggle/arm (0–4 actions, 0–20 s) → aim/launch (2–4 s) → run playback (3–12 s) → evaluate, undo or restart (0–10 s) → solved run → Stage Complete payoff (2.2 s) → memory beat (≤ 8 s) → next stage. Average stage ≈ 3.5 min (`ASM-005`).

### Session loop

Session start → Chapter Map shows the next stage → 2–4 stages → chapter opening/closing beat when a chapter starts/completes → Stage Complete summary offers `Next stage` or `Back to map` (clean stopping point) → save on every stage completion, setting change and app pause.

**Natural stopping point:** the Stage Complete overlay (`SCR-PLAY-04`), the Story Beat overlay (`SCR-PLAY-03`) and the chapter/epilogue card (`SCR-PLAY-07`).

---

## 2. Controls

Input is mapped to intents (`GAME-INPUT-01`); touch is primary, mouse + keyboard are equivalent, and a keyboard-only / gamepad path exists for desktop. Focus navigation: `Tab`/`Shift+Tab` cycles interactive elements in reading order, `Enter`/`Space` activates, `Esc` backs out.

| Control ID | Action | Touch input | Mouse / keyboard / controller equivalent | Tolerance (drag threshold, snap distance, hit-box px) | Feedback (animation, sound, haptic) | Edge case |
|---|---|---|---|---|---|---|
| `CTRL-01` | Aim and launch Nivo (from a grip surface) | Touch anywhere on the stage near Nivo and drag: direction = drag vector (pointer → current), power = drag length; release to launch. A tap on Nivo launches along the surface tangent at default power 700 px/s | Mouse drag + release; keyboard: ←/→ set elevation in 5° steps, ↑/↓ set power in 5 % steps, Space launches; gamepad left stick aims, A launches | Drag start threshold 16 px; aims clamp to elevation 0°–180° above the surface; power clamps 350–1250 px/s; aim ring hit area ≥ 96×96 px around Nivo | Reticle `ANM-OBJ-023`, power arc `ANM-OBJ-024`, `SFX-OBJ-009` tick, launch `ANM-CHAR-002`/`SFX-CHAR-002`/`HAP-002` | Release with < 16 px drag is ignored (shows cue); aims into the surface are clamped to the surface plane; input ignored while a popup or coach modal is open; launch is disabled while an echo toggle animation is settling? No — toggles apply instantly in logic (§3.6) |
| `CTRL-02` | Toggle a player-configurable device (rotating ice platform, rail mover) in Plan Mode | Tap the device | Click / Enter on focused device | Debounce 150 ms; tap slop 16 px; hit box ≥ 96×96 px (48 dp) | `ANM-OBJ-001`/`002` 800 ms visual, `SFX-OBJ-001` v1–v2, `HAP-001`, `DM-003` | Tapping a device that is not player-configurable shows the locked cue; rapid double tap toggles once per 150 ms; toggling is undone by UNDO |
| `CTRL-03` | Arm / disarm an echo (Memory Slab with a recording, or an Echo Fountain) in Plan Mode | Tap the echo object | Click / Enter on focused object | Debounce 150 ms; tap slop 16 px | Arm glow `ANM-OBJ-007`/`009`, `SFX-OBJ-014` v1–v2, `DM-004` | Tapping a Memory Slab with no recording shows "no memory yet" cue; arming a third echo when 2 are armed is blocked with a soft cue (stage data caps echo sources at 2) |
| `CTRL-04` | Undo last action | Tap Undo HUD button | Z or Ctrl+Z | Debounce 200 ms | `ANM-UI-012` press, `SFX-UI-001`, rewind tick `SFX-OBJ-011` v2, `DM-019` | Undo with empty history is disabled (not an error); Undo steps back one Plan action (toggle, arm, launch) and restores recordings, latches, shards and broken/collapsed devices |
| `CTRL-05` | Restart stage | Tap Restart HUD button (one tap, no confirm because nothing is lost) | R | Debounce 300 ms | Soft snow-wash `ANM-UI-002` 300 ms, `SFX-UI-006`, `DM-020` | Restart during Run or Plan returns to the initial stage state and Plan Mode; clears recordings, latches, shards, broken barriers and collapsed bridges |
| `CTRL-06` | Hint | Tap Hint HUD button (snow bunting "Pip" icon) | H | Debounce 300 ms; tier advances on each press | Pip hint-point `ANM-CHAR-009`, `SFX-CHAR-009`, hint panel `SCR-PLAY-05` | Pressing after tier 3 repeats tier 3 (never an error); hints are always free and unlimited |
| `CTRL-07` | Pause / resume | Tap Pause HUD button; Android back | Esc; gamepad Start | Debounce 300 ms | `SCR-SYS-01` popup in 220 ms, `SFX-UI-005` | Android back in a stage always opens Pause (never exits); back on Pause closes it and resumes; simulation freezes exactly |
| `CTRL-08` | Skip / advance a story beat | Tap Skip or the advance chevron | Space / Enter | Debounce 300 ms | Story overlay closes 160 ms, `SFX-UI-006` | Skipping is available after 0.5 s minimum display; skipped beats stay replayable in the Echo Archive |
| `CTRL-09` | Navigate menus, map and archive | Tap buttons / nodes | Click; Tab + Enter; Esc back | Debounce 300 ms on navigation | Button states `ANM-UI-010`–`017`, `SFX-UI-001` | Double-tap on Next/Continue carries only one navigation |
| `CTRL-10` | Adjust settings (toggles, sliders, text size) | Tap/drag | Drag slider with mouse; ←/→ on focused slider | Slider knob hit area 96×96 px; drag threshold 24 px | `ANM-UI-018` toggle, `ANM-UI-019/020` slider; live preview | Settings apply live and persist; text-size change triggers `ANM-UI-028` (220 ms) |
| `CTRL-11` | Fast-forward a run (Slipstream) — playback speed only | Tap and hold the Slipstream HUD button (or tap to toggle ×2) | Hold Space? No — F toggles ×2 | Hold ≥ 200 ms or tap toggle | Speed lines `ANM-PLAY-003`, pitch tick `SFX-UI-011` v2 | Never changes simulation results (ticks are fixed; render interpolation ×2); unavailable during reduced-motion? Available — it shortens motion time |
| `CTRL-12` | Keyboard / gamepad alternative for aim and launch | — | Arrow keys set elevation/power (shown in an accessible numeric panel), Space launches; gamepad left stick + A; focusable "Angle" and "Power" sliders in Settings → Controls | Step 5° / 5 %; sliders 96×96 px knob | Same as `CTRL-01` | Exists on every platform as the non-drag path; announced by screen reader |

Touch reachability: primary actions (Launch/drag zone, Undo, Restart, Hint, Pause, Slipstream) sit in the lower third on phones in landscape, reachable by thumbs; settings/map navigation sits in the centre/upper half where two-hand use is expected (`ASM`). The aim gesture can start anywhere on the right or left half of the stage so it is usable one-handed (`ASM`).

---

## 3. Rules

### 3.1 Stage model and coordinates

- A stage is a grid of at most **24 columns × 11 rows** cells (96 × 96 px per cell at 1920 × 1080 reference; `ASM`). Column `x` runs left→right 0..23; row `y` runs top→bottom 0..10. World origin is the top-left corner of cell (0,0); +x is right, +y is down. Stage world = 2304 × 1056 px.
- Every cell has a terrain type from the terrain table (`mechanics` §3.2) and may carry at most one gameplay object from `OBJ-001..030`. Objects with footprint > 1 cell record an anchor cell; stage data (`stage-schema/1`, `levels.md` §3) declares them with stable IDs (`obj_id`).
- **Nivo** (`OBJ-001`) is a circle of radius **r = 26 px**, mass irrelevant (kinematic), centre position `p`. His state is `GRIPPED` (resting on a grip surface, can launch), `RUNNING` (on a surface or airborne during a run), or `REFORMING` (safe-return animation, 30 ticks, input locked).
- **Static terrain cells:** `air`, `ice_floor` (Slick Ice), `slow_floor` (Slow Snow), `grip_floor` (Grip Slab), `boost_floor` (Boost Crystal, with `boost_dir` left/right, default right), `ice_block` (solid ice, walkable top, elastic sides), `rock` (snowbank/rock: any contact = catch), `slope_up` (`/`, 45° rising right; elastic slick-ice surface), `slope_down` (`\`, 45° falling right; elastic slick-ice surface), `curve` (quarter-disc solid at one corner: `NE`, `NW`, `SE`, `SW`; radius 96 px; elastic ice surface). Stage borders outside the grid are `rock` (catch) except the open bottom, which is out-of-bounds catch.
- **Launch:** from `GRIPPED`, the player sets a launch velocity `v0` with speed `350..1250 px/s` and direction satisfying `v0 · n ≥ 0` where `n` is the surface normal at the launch point (elevation 0°–180° above the tangent plane). Default one-tap launch: along the tangent in the direction of the last aim / toward the stage centre, speed 700 px/s (`ASM`).
- **Flush floor sampling and overlap tests:** floor tiles at the same height share one continuous surface. The surface material is sampled at the actor's centre x; a grip tile stops the actor at the first tick where his centre enters that tile's horizontal span. An overlap test between an actor (Nivo or a ghost) and any object trigger rect uses the actor's centre inside the rect **expanded by r = 26 px** (inclusive bounds); floor-mounted objects occupy the air cell directly above their floor tile.
- **Run clock:** a run starts at launch tick 0 (60 Hz). All echoes start at tick 0 (armed) or at their trigger tick (switch-linked, §3.5). Maximum run duration **24 s = 1440 ticks** (`ASM`); on timeout the run ends with safe-return.

### 3.2 Physics and surface rule table

All values `ASM` starting points owned by this table.

| Rule | Value / behaviour |
|---|---|
| Simulation tick | 60 Hz logic tick (`dt = 1/60 s`); 2 physics substeps per tick (`dt_sub = 1/120 s`); fixed-point Q16.16 (1 unit = 1 px); no runtime trig (precomputed `SQRT1_2 = 46341/65536`) |
| Gravity | 1800 px/s², vector `(0, +1800)`; applied every substep in air and on surfaces (normal part removed by contact) |
| Speed cap | `v_max = 1500 px/s`; clamp velocity magnitude after each substep |
| Slick Ice (`ice_floor`, `slope_up`, `slope_down`, curve arcs, ice blocks, ice bridges, rotator beams, waterfalls) | Tangential friction **0**; contact restitution normal = 0 on floor/slope surfaces (velocity projected onto tangent, no bounce); airborne landing projects velocity onto tangent |
| Slow Snow (`slow_floor`) | Tangential deceleration **1400 px/s²** opposing tangential velocity; if `|v_t| < 30 px/s` after decel, tangential velocity = 0 and the actor rests on the tile |
| Boost Crystal (`boost_floor`) | Tangential acceleration **1600 px/s²** along current tangential velocity direction (if `|v_t| < 60 px/s`, along `boost_dir`), clamped to `v_max` |
| Grip Slab (`grip_floor`, exit pad) | On contact with normal·up ≥ 0.707: velocity = 0, state = `GRIPPED`, tile becomes the last-grip spot |
| Elastic ice walls (ice_block sides, curve arcs, barrier below threshold | Restitution `e = 1.0`: `v' = v − 2(v·n)n`; speed preserved |
| Ice Barrier (`OBJ-010`) | Solid 1 cell. If impact normal speed ≥ **450 px/s** → shatters (removed for the attempt), Nivo keeps direction with speed × **0.85**; if < 450 px/s → elastic reflection (`e = 1.0`), barrier stays |
| Rock / Snowbank (`rock`) | Any contact with Nivo → CATCH (safe-return, §3.7) |
| Chasm / out-of-bounds | Centre below `y = 1152 px` or outside the grid horizontally → CATCH |
| Curved Ice Wall | Circular arc of radius 96 px around the declared tile corner; convex collision; elastic `e = 1.0` |
| Slope | 45° right triangles over one cell; surface normal `(−√2/2, −√2/2)` for `/` (solid lower-right) and `(+√2/2, −√2/2)` for `\` (solid lower-left) |
| Airborne flight | Gravity only (no air drag); parabolic flight; landing on a surface projects velocity onto the tangent; landing on Grip Slab stops |
| Carried platforms | If Nivo was grounded on a device in the previous substep, add the device's displacement this substep to Nivo's position before collision resolution |
| Contact resolution | Per substep: (1) integrate velocity, (2) integrate position, (3) resolve overlaps: static terrain in row-major order, then devices by object index, then stage bounds; max 4 iterations; contact normal = unit vector from closest shape point to Nivo centre |
| Rest / settled detection | `GRIPPED` on grip contact; a Slow Snow tile rests Nivo when `|v_t| < 30 px/s`; after 30 consecutive ticks at `|v| < 30 px/s` on any surface, Nivo rests (run ends, Plan Mode) |
| Run end conditions | Grip contact (rest), exit with seals met (win), catch (safe-return), or 1440-tick timeout (safe-return) |
| Safe-return | 30 ticks (0.5 s): snow-puff reform at the last-grip spot; state `GRIPPED`; run ends; persistent state (§3.6) kept |
| Determinism | Fixed-point integer math, no RNG in the simulation, deterministic iteration order, state hash per tick; identical state + input → identical trajectory on every device (`REQ-010`) |

### 3.3 Win, fail and stopping rules

- **Objective of a stage:** reach the Exit Crystal (`OBJ-023`) while every declared **Exit Seal** (Rune Switch or Pressure Plate listed in the stage's `exit_seals`) is active at the tick Nivo overlaps the crystal.
- **Win condition (exact):** `exists tick t in run: overlap(Nivo(t), ExitCrystal) AND all(seal.active(t) for seal in exit_seals)` → `SYS-009` Stage Complete. Completion is binary.
- **Lose condition:** **none by design** (`ASM-007`). Hazards (rock/snowbank contact, chasm, avalanche sweep, bridge collapse under Nivo, timeout) trigger safe-return (`SYS-006` → Plan Mode). No fail screen, no life counter, no timer.
- **Partial success:** not used — a run either solves the stage or returns to Plan Mode with persistent progress kept.
- **Scoring / stars:** **N/A — no score, stars, currency or time rank** (DEC-010). Stage completion is binary; optional Echo Shards are collectibles recorded in the Echo Archive (`REQ-024`).
- **Simultaneous win/catch order:** a tick is evaluated in this order: devices update → triggers (plates, runes, shards, bridge contact) → exit check → catch check → timeout check. If the exit check passes on the same tick as a catch, the win resolves first.
- **Sealed exit:** touching the Exit Crystal while a seal is inactive does not complete the stage: the crystal shows the sealed nudge (`DM-015` sealed variant, `SFX-OBJ-023`) and Nivo rests on the exit pad (a Grip Slab) as normal.
- **Run end while airborne over a chasm:** catch resolves when the centre crosses `y = 1152 px`; no soft-lock.

### 3.4 Objects, devices and collectibles (`OBJ-001..OBJ-030`)

| Object ID | Name | Category | First stage | Behaviour and states | Physics values / rule | Counter-play | Earning / use / limit | Psych rationale | Animation / sound IDs |
|---|---|---|---|---|---|---|---|---|---|
| `OBJ-001` | Nivo (snow fox avatar) | Avatar | LVL-01-01 | `GRIPPED` / `RUNNING` / `REFORMING`; circle radius 26 px | §3.2 | Aim, plan, echo timing | Always present; 1 per stage | Competence, relatedness | `ANM-CHAR-001..011`, `SFX-CHAR-001..011` |
| `OBJ-002` | Grip Slab / pad | Surface tile | LVL-01-01 | Stops Nivo, becomes last-grip spot; exit pad is a grip tile | Grip rule §3.2 | Launch point, landing target | Tile | Calm, autonomy | `ANM-OBJ-029`, `SFX-OBJ-006` |
| `OBJ-003` | Slick Ice floor | Surface tile | LVL-01-01 | Frictionless; cannot stop naturally | §3.2 | Slopes, curves, brakes via grip/slow | Tile | Clarity | `ANM-OBJ-029`, `SFX-CHAR-003` |
| `OBJ-004` | Slow Snow floor | Surface tile | LVL-01-02 | Decelerates 1400 px/s²; rests below 30 px/s | §3.2 | Brake zone; choose entry speed | Tile | Competence | `SFX-OBJ-007` |
| `OBJ-005` | Boost Crystal floor | Surface tile | LVL-01-04 | Accelerates 1600 px/s² to `v_max` along `boost_dir` | §3.2 | Speed for jumps/barriers/chains | Tile | Excitement, mastery | `SFX-OBJ-008` |
| `OBJ-006` | Curved Ice Wall | Deflector | LVL-01-03 | Quarter-disc solid at a cell corner (`NE/NW/SE/SW`); elastic redirect | Arc radius 96 px, `e = 1.0` | Change direction without losing speed | Tile | Insight ("aha") | `SFX-OBJ-009` |
| `OBJ-007` | Ice Slope | Surface tile | LVL-01-01 | `/` or `\` 45° ramp; accelerates downhill, decelerates uphill | §3.2 | Gain height/speed; launch ramps | Tile | Mastery | `SFX-CHAR-003` |
| `OBJ-008` | Ice Block / wall | Solid tile | LVL-01-01 | Solid elastic ice on all sides; top is slick surface | `e = 1.0` sides; floor top | Bounce walls, platforms | Tile | Planning | `SFX-OBJ-010` |
| `OBJ-009` | Rock / Snowbank | Solid tile | LVL-01-01 | Catch on any contact | Catch rule §3.2 | Boundary, obstacle | Tile | Safety (no fail) | `SFX-OBJ-011`/`026` |
| `OBJ-010` | Ice Barrier | Breakable | LVL-01-04 | Intact → shatters at normal impact ≥ 450 px/s (speed × 0.85); persists until RESTART | §3.2 | Speed threshold; boost first | 1 per object; `ANM-OBJ-006`, `SFX-OBJ-005` | Competence | `ANM-OBJ-006`, `SFX-OBJ-005` |
| `OBJ-011` | Rune Switch | Latching trigger | LVL-01-01 | OFF → ON on first overlap by Nivo or a ghost; stays ON until RESTART/UNDO | Trigger rect 1 cell | Hit in a chain; ghost can trigger | Permanent in attempt | Agency | `ANM-OBJ-003`, `SFX-OBJ-002` |
| `OBJ-012` | Pressure Plate | Held trigger | LVL-02-01 | Active while Nivo or a ghost overlaps; releases when they leave | Trigger rect 96×32 px | Hold with a ghost while Nivo leaves | Momentary | Insight | `ANM-OBJ-004/005`, `SFX-OBJ-003/004` |
| `OBJ-013` | Memory Slab | Self-echo recorder/player | LVL-02-01 | Stores last run that crossed it; armed = replays ghost at launch; states idle/recorded/armed/playing | Recording = launch position per tick to run end; 1 recording slot | Record a route, then arm it | ≤ 2 echo sources per stage | Mastery; relatedness | `ANM-OBJ-007/008`, `SFX-OBJ-012/013/015` |
| `OBJ-014` | Echo Fountain — Frost Elk | Ancient echo source | LVL-03-01 | Replays authored Frost Elk timeline; can hold plates/runes/sensors; stays at final position if `hold_at_end` | Authored timeline ticks; ghost interaction set §3.5 | Ancient creature reveals a path | ≤ 2 echo sources per stage | Awe, curiosity | `ANM-CHAR-020`, `ANM-OBJ-009/010`, `SFX-OBJ-014/015`, `SFX-CHAR-018` |
| `OBJ-015` | Echo Fountain — Avalanche | Ancient echo + hazard | LVL-03-02 | Authored avalanche timeline; sweeps `avalanche_zone` rects during listed tick intervals | Active ticks declared per zone | Use shelter; time the crossing | ≤ 2 echo sources per stage | Tension | `ANM-OBJ-027/028`, `SFX-OBJ-025` |
| `OBJ-016` | Echo Fountain — Courier | Ancient echo source | LVL-03-03 | Authored courier timeline; holds plates/runes/sensors along its route | As OBJ-014 | Chain runes with an ancient echo | ≤ 2 echo sources per stage | Curiosity | `ANM-CHAR-021`, `SFX-OBJ-015` |
| `OBJ-017` | Echo Bridge | Memory platform | LVL-03-01 | Solid slick floor while any active echo overlaps its sensor rect; otherwise non-solid | Footprint 1–3 cells × 16 px thick | Guide an echo along the sensor | Per object | Awe | `ANM-OBJ-011`, `SFX-OBJ-016` |
| `OBJ-018` | Echo Door | Memory gate | LVL-03-03 | Solid 1×2-cell gate unless all linked sockets (plates/runes) are active | Logic state per tick | Two echoes hold two sockets | Per object | Mastery | `ANM-OBJ-012/013`, `SFX-OBJ-017/018` |
| `OBJ-019` | Moving Ice Block | Device | LVL-02-05 | Solid 1-cell block moving linearly between anchors A/B at 384 px/s while linked switch ON (or player-toggled in Plan Mode); top is slick surface; carries Nivo | Travel ticks = ceil(distance/384×60) | Ride, block or open a lane | Per object; state persists | Planning | `ANM-OBJ-002`, `SFX-OBJ-028`, `SFX-OBJ-001` |
| `OBJ-020` | Rotating Ice Platform | Device | LVL-02-04 | 2-cell beam (192×20 px) pivoting at its cell centre between −45° and +45°; 48-tick rotation when switch-linked; player-tappable in Plan Mode (instant logic state) | Carries grounded Nivo by rotation; top slick surface | Change ramp angle | Per object | Insight | `ANM-OBJ-001`, `SFX-OBJ-027` |
| `OBJ-021` | Frozen Waterfall | Gate device | LVL-02-03 | Solid 1×2-cell ice wall while linked Rune Switch OFF; melts (non-solid) while ON; `invert` flag supported | Elastic while frozen | Hit a distant rune to open | Per object | Causality | `ANM-OBJ-014/015`, `SFX-OBJ-019/020` |
| `OBJ-022` | Collapsing Bridge | Timed platform | LVL-03-05 | Slick 1–4-cell platform; starts 48-tick countdown on first Nivo contact; crumbles (non-solid) until RESTART | Ghosts do not trigger | Cross in one run / use echo timing | Per object | Tension, mastery | `ANM-OBJ-016/017`, `SFX-OBJ-021/022` |
| `OBJ-023` | Exit Crystal | Goal | LVL-01-01 | Sealed until all `exit_seals` active; touching while open completes; sits above a grip pad | 1-cell trigger | Finish | 1 per stage | Closure | `ANM-OBJ-018/019`, `SFX-OBJ-024/023` |
| `OBJ-024` | Echo Shard | Collectible | LVL-01-04 | Collected on Nivo overlap (radius 40 px); persists until RESTART/UNDO; ghosts do not collect | 3 per stage (ASM-017) | Optional chain reward | Optional only | Curiosity, completion | `ANM-OBJ-020/021`, `SFX-OBJ-012` |
| `OBJ-025` | Avalanche Sweep Zone | Hazard volume | LVL-03-02 | Catch if Nivo overlaps while the linked avalanche echo interval is active | Rect + tick intervals | Hide in shelter, cross between sweeps | Per stage | Tension | `ANM-OBJ-027/028`, `SFX-OBJ-025` |
| `OBJ-026` | Chasm / out-of-bounds | Hazard | LVL-01-01 | Catch when Nivo crosses the lower bound or leaves the grid | §3.2 | Accurate landing | — | Safety | `SFX-OBJ-011` |
| `OBJ-027` | Last-Grip Marker | Checkpoint marker | LVL-01-01 | Visual marker on the last grip tile touched | — | Know where you respawn | 1 active | Clarity, safety | `ANM-OBJ-022`, `SFX-OBJ-006` |
| `OBJ-028` | Launch Reticle | UI/world indicator | LVL-01-01 | Shows aim direction arrow + power arc in Plan Mode; follows `CTRL-01`/`CTRL-12` | — | Plan the launch | — | Agency, clarity | `ANM-OBJ-023/024`, `SFX-OBJ-009` |
| `OBJ-029` | Ghost Echo | Replayed movement | LVL-02-01 | Replays recorded/authored positions (Nivo with echo shader, Frost Elk, Courier, Avalanche); non-colliding | Echo interaction set §3.5 | Solve what one Nivo cannot | ≤ 2 sources | Awe, mastery | `ANM-OBJ-025/026`, `SFX-OBJ-015` |
| `OBJ-030` | Shelter Alcove | Terrain attribute | LVL-03-02 | Rock overhang not covered by any sweep zone; safe while an avalanche passes | Terrain `rock` cells above | Wait out the sweep | — | Safety, tension | `SFX-OBJ-026` |

Power-ups: **N/A — no power-ups, upgrades or consumables.** Echoes are the only "extra actor" and are stage devices (`OBJ-013..018`), never inventory items.

### 3.5 Echo system rules ("The Ice Remembers")

- **Echo sources (max 2 per stage, `ASM-011`):** each stage declares at most 2 echo-capable objects in total — Memory Slabs (`OBJ-013`) and Echo Fountains (`OBJ-014/015/016`). `echo_capacity = 2`.
- **Self-echo recording (`OBJ-013`):**
  - A run that overlaps a Memory Slab's trigger rect at any tick stores that run's trajectory on the slab at run end: position every tick from launch tick 0 to the run's final tick (including the launch position). Latest crossing run overwrites the slab's single recording.
  - A recording of a run that ended in CATCH or timeout ends at that tick; a ghost replaying it vanishes at that tick. A recording that ended `GRIPPED` leaves the ghost holding its final position until the run ends.
  - Recordings are per-stage-attempt state: cleared by RESTART; restored by UNDO.
- **Arming and playback:** in Plan Mode the player taps a slab (needs a recording) or fountain to toggle `armed` (`CTRL-03`). At launch (tick 0), all armed echoes start and replay their stored timeline tick-for-tick (60 Hz positions, interpolated for rendering). Armed echoes are disarmed at the start of the next Plan Mode.
- **Authored ancient echoes** (`OBJ-014/015/016`) replay fixed timelines declared in stage data as `ECHO-<NN>` records (`levels.md` §3): position + state per tick, optional `hold_at_end` (stays at final position) and optional `avalanche_zones` (active tick intervals for `OBJ-025`). A fountain may alternatively declare `trigger = switch:<id>`: it then starts at the tick that Rune Switch first turns ON (not at launch) and keeps the same timeline semantics.
- **Ghost interaction set (exact):** ghosts (self, Frost Elk, Courier) overlap and activate **Pressure Plates (`OBJ-012`), Rune Switches (`OBJ-011`), Echo Bridge sensors (`OBJ-017`) and Echo Door sockets linked to those plates/runes (`OBJ-018`)**. Ghosts do **not** collide with terrain or devices, do **not** collect Echo Shards, do **not** break Ice Barriers, do **not** trigger Collapsing Bridges, and are **not** affected by hazards or Avalanche Sweep Zones.
- **Ghost overlap rule:** a ghost overlaps a rect if its centre is inside the rect expanded by r = 26 px (same radius as Nivo) at that tick.
- **Two-echo locks:** an Echo Door (`OBJ-018`) opens while every socket in its `sockets` list is active at the tick. Stages author two-echo locks with two sockets that Nivo cannot hold simultaneously (e.g., one socket is behind the door or reachable only by a recorded route).
- **Avalanche echo (`OBJ-015`):** the ghost avalanche is rendered along its timeline; each `OBJ-025` zone lists active tick intervals; if Nivo's circle overlaps an active zone at any tick → CATCH. The avalanche echo itself never collides.
- **Echo capacity edge cases:** arming a third object is impossible by stage data; if an armed echo's recording is invalid/empty the arm tap is rejected with the "no memory yet" cue; ghost clips beyond 1440 ticks are rejected at stage validation (max timeline length 1440 ticks).
- **Determinism:** echo timelines are data; playback is a pure function of tick; no echo state depends on rendering or frame rate.

### 3.6 Device timing and state model

- **Persistent state within a stage attempt** (survives across runs; cleared by RESTART; restored by UNDO snapshots): Rune Switch latches, collected Echo Shards, broken Ice Barriers, collapsed Collapsing Bridges, Memory Slab recordings, player-configured device states (rotators/movers toggled in Plan Mode).
- **Per-run state** (initialised at launch, ends at run end): Nivo position/velocity/state, active echo playbacks and their armed flags, Pressure Plate states, Echo Bridge states, Echo Door states, Collapsing Bridge countdowns (the collapse itself persists), switch-linked device positions/angles, Avalanche Sweep activity, chain counter.
- **Switch-linked devices:** evaluate every tick in this order: (1) triggers update (plates from Nivo + ghost overlaps; runes latch; shards; bridge contact starts countdown); (2) linked devices update to the new trigger state: rotator angle and mover position interpolate from the trigger-change tick at constant speed (rotator 48 ticks for 90°; mover 384 px/s); waterfall solidity and echo-door solidity switch instantly in logic with 250 ms visual animation; (3) avalanche zones from the active avalanche echo tick; (4) exit check; (5) catch check; (6) trigger-turn-ON fountains start their timelines at this tick.
- **Player-configurable devices:** rotators and movers flagged `player_toggle = true` are toggled with `CTRL-02` in Plan Mode; the logical state changes instantly (collision uses the target state from the next tick); the 800 ms visual tween is presentation only.
- **Collapsing Bridge countdown:** 48 ticks (0.8 s) from the first tick Nivo is in contact with it; at countdown 0 the bridge becomes non-solid and stays fallen until RESTART. If Nivo is still on it, the next tick produces a catch.
- **Undo snapshots:** taken before every Plan Mode action (device toggle, echo arm, launch). Max 30 snapshots; oldest dropped. UNDO (also during a run? No — Undo is disabled during a run; UI shows disabled) restores the full snapshot including persistent and per-run state at that point and returns to Plan Mode.
- **Restart:** restores the stage's initial snapshot (`SYS-004` state) and Plan Mode; target ≤ 1 s.

### 3.7 State transitions

| State ID | From → To | Trigger | Notes |
|---|---|---|---|
| `SYS-001` | Boot → Main Menu | Boot sequence complete | `SCR-BOOT-01` → `SCR-MENU-01` |
| `SYS-002` | Main Menu ↔ Chapter Map / Echo Archive / Settings | Menu actions | Back returns to Main Menu |
| `SYS-003` | Chapter Map → Pre-Stage Card | Tap unlocked stage node | Locked nodes show locked cue only |
| `SYS-004` | Pre-Stage Card → Plan Mode (stage attempt initialised) | Tap Begin | Loads stage data, sets initial snapshot |
| `SYS-005` | Plan Mode → Run | Launch (`CTRL-01`/`CTRL-12`) | Tick 0; armed echoes start; snapshot pushed for Undo |
| `SYS-006` | Run → Plan Mode (run ended, stage not solved) | Grip rest, Slow-Snow rest, catch safe-return, or 1440-tick timeout | Persistent state kept; armed echoes disarmed |
| `SYS-006r` | Any active state → same state | App backgrounded / resumed | Auto-pause; exact state restored |
| `SYS-007` | Plan Mode → Plan Mode | Device toggle, echo arm, Undo | Snapshot rules §3.6 |
| `SYS-008` | Plan Mode / Run → Pause → previous state | Pause (`CTRL-07`) | Simulation frozen; resume exact |
| `SYS-009` | Run → Stage Complete | Exit overlap with all exit seals active | Win resolves before catch on same tick |
| `SYS-010` | Stage Complete → Story Beat → Chapter Map / next Pre-Stage Card | Advance / Next / Back to map | Memory beat archived (`STB`) |
| `SYS-011` | Stage Complete (LVL-04-06) → Chapter 4 card → Final Decision (`SCR-PLAY-06`) | Advance | Decision only after the finale |
| `SYS-012` | Final Decision → Epilogue Card → Credits → Chapter Map (post-game) | Confirm choice | Choice locked; other epilogue not framed as lost content |

### 3.8 Chain, combo and feedback rules

- One run counts **chain events**: Rune Switch turns ON, Pressure Plate first held, Ice Barrier shatters, Echo Shard collected, Echo Bridge first solidifies, Echo Door first opens, Exit Crystal first opens. Each distinct event counts once per run; the chain counter resets at launch.
- Chain escalation art, colour, pitch and haptics are owned by `reward-map.md` (colour combo steps 1–6 and `DM` rows). Cap at step 4 during a run; step 5–6 belong to stage payoff and milestones.
- Chain events are informational only — no score, multiplier or currency (`DEC-010`).

### 3.9 Edge cases

| Edge case | Rule |
|---|---|
| Zero actions / fresh stage | Plan Mode with full Undo history empty; Undo disabled; Restart enabled |
| Rapid taps | Navigation and toggles debounce 150–300 ms (per control table); toggles apply once per debounce |
| Launch input < 16 px drag | Ignored, aim tick cue (`SFX-OBJ-009`); no launch |
| Launch aimed into the surface | Clamped to elevation 0°–180° above the surface plane |
| Pause during Run | Simulation freezes exactly; resume continues on the same tick |
| App backgrounded during Run | Auto-pause + atomic save of stage-attempt snapshot; resume restores exact tick and Plan Mode if mid-plan |
| Echo recording running when RESTART | Recording cleared |
| Both echoes armed, one has no recording | Arming rejected for that object; the other stays armed |
| Ghost holds plate while Nivo undoes to before arming | Undo restores the snapshot: plate released, echo disarmed |
| Exit touched while sealed | Sealed nudge; Nivo rests on exit pad (grip) |
| Nivo rests on Slow Snow by speed threshold | Run ends as rest on the Slow Snow tile; the tile is **not** a grip spot; Nivo cannot launch from it (must Restart? No — resting on Slow Snow is a dead-end stop) |
| Dead-end rest on Slow Snow / resting tile that is not Grip | If Nivo's final rest position is not a Grip tile, the run ends and Nivo is returned to the last-grip spot by the 0.5 s snow-puff reform (`SYS-006`), so the player is never stuck |
| Simultaneous exit and catch | Exit check resolves first (win) |
| Bridge collapses while Nivo stands on it | Next tick catch → safe-return; bridge remains collapsed for the attempt |
| Lingering motion on ice forever | 1440-tick timeout → safe-return |
| Stage data echo timeline > 1440 ticks | Rejected by validator (`REQ-026`) |
| Low FPS / frame drops | Simulation advances fixed 60 Hz ticks per elapsed time (max 4 catch-up ticks per frame; beyond that, render interpolation pauses until caught up — simulation result unchanged) |
| Android back | Stage → Pause; Pause → resume; Map → Main Menu; Main Menu → Exit confirm |
| Quit mid-stage | Confirm dialog only if the current attempt has undone persistent progress? No — progress is saved per stage completion; leaving a stage keeps completed stages; unfinished attempt is discarded. Confirm dialog (`SCR-SYS-05`) asks "Leave stage? Unfinished attempts restart from the beginning." |

---

## 4. Physics and determinism plan

- **Fixed timestep:** logic tick 60 Hz (`dt = 1/60 s`), 2 collision substeps (`dt_sub = 1/120 s`). No Unity `Rigidbody2D` / `Physics2D` is used for gameplay; collisions are a custom circle-vs-terrain solver in `Game.Domain` (`GAME-SLIDE-01`).
- **Numeric model:** signed 32-bit fixed point Q16.16 (1 unit = 1 px; range ±32768 px; velocity in px/s with Q16.16 precision 1/65536 px/s). Gravity 1800, `v_max` 1500, `SQRT1_2 = 46341/65536`. All operations are integer add/shift/multiply-high; `sqrt` uses an integer Newton method with fixed iteration count (16) so results are identical on every CPU. No trigonometry at runtime.
- **Deterministic order:** terrain cells row-major (`y` then `x`); objects by ascending numeric `obj_id`; echo playbacks by source index; no hash-set iteration in the simulation. No RNG.
- **Repeatability proof plan:** state hash (FNV-1a over fixed-point state) logged per tick in debug builds; automated test replays 10 documented stage/launch states 100× on EditMode and on two device classes (low-end Android + desktop) and compares hashes (`TC-GP-001`, `TC-PRF-003`).
- **Solver parity:** the headless solver (`GAME-SOLVER-01`) calls the same `Game.Domain` step functions; every stage's intended solution (authored launch parameters) is replayed and must complete the stage within tolerance 0 ticks.
- **Settled / stuck / out-of-bounds detection:** settled = `GRIPPED`, or 30 consecutive ticks with `|v| < 30 px/s` on a surface; stuck = 1440-tick run timeout → safe-return; out-of-bounds = centre `y > 1152 px` or outside grid horizontally → catch.
- **Low FPS / resume:** tick accumulator; max 4 catch-up ticks per rendered frame; if a frame hitch exceeds 4 ticks, remaining ticks are simulated on following frames before rendering resumes (result unchanged). On resume from background the saved exact state (fixed-point snapshot + tick counter) continues.
- **Bodies and pooling:** one dynamic actor (Nivo) + up to 2 echoes + up to 30 objects per stage; no rigidbody pool needed; VFX/particles pooled (max 120 active sprites, `ASM`).

---

## 5. Tutorial and onboarding plan

- **Coach overlay (`SCR-TUT-01`, `GAME-TUT-01`):** short prompts appear on the first stage that teaches a rule, with a highlight/pulse on the relevant object and a hand/arrow icon. Each prompt is ≤ 14 words, skippable at any time via the coach Skip button; one global flag `tutorial_complete` is set after the last coach prompt of `LVL-02-01`; coach tips remain skippable individually. Replay: Settings → How to Play → "Show tips again" resets coach flags only.
- **Learn by doing:** each prompt fires at the moment the idea is relevant; no modal blocking, no timer, no fail pressure.
- **Accessibility variants:** coach text respects 150% text size and captions; reduced-motion replaces the pointing bounce with a static outline and arrow label; sound-off shows a text tag and the visual highlight; keyboard path shows key glyphs (←/→/↑/↓/Space) instead of drag hand.
- **Wrong input:** a gentle nudge (coach bubble "Drag from Nivo — then let go to slide") appears after 8 s of inactivity or 3 ignored inputs; never punishing.

| Prompt ID | Stage | Exact text (≤ 14 words) | One idea taught | Safe practice moment | Exit condition |
|---|---|---|---|---|---|
| `TUT-001` | LVL-01-01 | "Drag from Nivo to aim. Release to slide." | Aim & launch | Open launch from the start pad | First launch |
| `TUT-002` | LVL-01-01 | "Ice never stops you. Land on the grip pad." | Slick ice vs grip | Land on the first grip pad | First grip landing |
| `TUT-003` | LVL-01-01 | "Switches light the exit crystal. Slide through them." | Rune Switch and exit seal | Rune on a straight line to the pad | Exit opens |
| `TUT-004` | LVL-01-02 | "Snow slows you. Use it to land softly." | Slow Snow braking | Wide snow patch before a pad | First slow-landing |
| `TUT-005` | LVL-01-03 | "Curved ice turns you without slowing you." | Curve redirect | One generous quarter-pipe | Rune hit after curve |
| `TUT-006` | LVL-01-04 | "Break thin barriers fast — crystal ice speeds you up." | Boost + Ice Barrier threshold | Boost lane into one barrier | Barrier shatters |
| `TUT-007` | LVL-01-04 | "Collect Echo Shards on the way. They are optional." | Optional collectibles | Shard beside the main line | Shard collected |
| `TUT-008` | LVL-02-01 | "Cross the Memory Slab to record your slide." | Self-echo recording | Straight run over the slab to a pad | Slab shows "recorded" |
| `TUT-009` | LVL-02-01 | "Tap the slab to arm it. Your echo replays your slide." | Arms echo at launch | Recorded slide reaches a plate | Echo armed |
| `TUT-010` | LVL-02-01 | "Echoes hold plates. You take the other path." | Ghost holds Pressure Plate | Plate held while Nivo reaches exit | Stage complete |
| `TUT-011` | LVL-02-03 | "Hit the rune to melt the frozen waterfall." | Frozen Waterfall gate | Rune beside a waterfall | Waterfall melts |
| `TUT-012` | LVL-02-04 | "Tap the turning pine to change the ramp angle." | Rotating platform | Toggle before first launch | First successful launch off rotator |
| `TUT-013` | LVL-03-01 | "Tap the echo fountain to wake the old memory." | Ancient echo arming | Elk walks over the echo bridge | Echo bridge solid under echo |
| `TUT-014` | LVL-03-01 | "The echo makes the hidden bridge solid. Follow it." | Echo Bridge | Nivo crosses while the elk echo walks | Cross the bridge |
| `TUT-015` | LVL-03-02 | "Watch the avalanche echo. Cross between its sweeps." | Avalanche timing | Safe shelter ledge | Cross the first sweep corridor |
| `TUT-016` | LVL-03-04 | "Two echoes on two sockets open an Echo Door." | Two-echo lock | Arm both echoes before launch | Echo Door opens |

**First 10 stages onboarding plan:**

| Stage | Coach prompts | New idea | Safe practice | Exit condition |
|---|---|---|---|---|
| LVL-01-01 | TUT-001, TUT-002, TUT-003 | Launch, slick ice, grip pad, rune, exit | Straight slope with wide pads | Stage complete |
| LVL-01-02 | TUT-004 | Slow Snow as brake | One wide snow patch | Stage complete |
| LVL-01-03 | TUT-005 | Curved Ice Wall redirect | Generous curve and wide pad | Stage complete |
| LVL-01-04 | TUT-006, TUT-007 | Boost Crystal + Ice Barrier + Echo Shard | Straight boost lane | Stage complete |
| LVL-01-05 | — (relief; HUD tips only) | Combining curve + slow + rune | Open layout, no barrier | Stage complete |
| LVL-01-06 | — (HUD tips only) | Multi-rune chain + precision landing | Three wide grip pads | Stage complete |
| LVL-02-01 | TUT-008, TUT-009, TUT-010 | Self-echo record, arm, hold plate | Recorded run is a straight line | Stage complete |
| LVL-02-02 | — (HUD tips only) | Self-echo triggers a Rune Switch on another route | Wide timing windows | Stage complete |
| LVL-02-03 | TUT-011 | Frozen Waterfall gate | Rune reachable straight away | Stage complete |
| LVL-02-04 | TUT-012 | Rotating Ice Platform toggle | Both angles have wide landings | Stage complete |

---

## 6. Hints, undo and assist

- **Hint button:** Pip icon (`HUD`, lower third on phones; `CTRL-06` / H key). Opens `SCR-PLAY-05` with a **3-tier hint** generated from the stage's validated solution (`GAME-HINT-01`, `GAME-SOLVER-01`):
  - Tier 1 — goal reminder: names the missing exit seal(s) or the key object (e.g., "The exit needs one more rune — the upper one.").
  - Tier 2 — plan nudge: points to the object or echo to use next (e.g., "Record a slide that ends on the pressure plate.").
  - Tier 3 — solution step: exact next action (e.g., "Tap the slab to arm; launch from the start pad at 62% power, 40° up.").
- **Free and unlimited:** every hint costs nothing; there is no shop, ad or currency (`ASM-003`); pressing after tier 3 repeats tier 3. Hints never change score (there is none).
- **Truthfulness:** hint text is authored in stage data and validated by the solver replay (`REQ-014`, `REQ-026`), so hints cannot contradict the solution.
- **Undo:** steps back one Plan Mode action (`CTRL-04`), max 30 snapshots, unlimited use, no cost; disabled during a run (input shows disabled state).
- **Auto-assist:** after **3 failed runs** on the same stage (a failed run = a run that ends without completing the stage), the Pip hint button pulses once gently (`DM-023`) and a toast says "Stuck? Pip can give a hint." — never a purchase prompt, never repeated more than once per 3 further failed runs. Recorded in save (`assist_offered`).

---

## 7. Failure and recovery

- **No lose screen exists** (`ASM-007`). The closest event is **safe-return** (`OBJ-026`/hazard/catch): Nivo reforms in a snow puff at the last-grip spot in 0.5 s (`DM-021` comfort feedback) and the stage returns to Plan Mode.
- **Restart target:** stage Restart returns to Plan Mode in ≤ 1 s from tap (budget 0.5 s; `REQ-012`).
- **Near-miss feedback:** truthful only — e.g., "1 rune left" shown when exactly one exit seal is missing and the exit was touched; never chance-based.
- **Honest recovery:** persistent progress made earlier in the stage attempt (latched runes, collected shards, broken barriers, good recordings) is kept after a failed run; Restart clears it if the player wants a clean slate.
- **Gentle failure cues:** soft snow puff and descending two-note cue (`SFX-OBJ-011`), never harsh; no sad character begging.

---

## 8. Mechanic list and rationale

| Mechanic ID | Name | Description and rules | Introduced stage | Mastery arc (first learn → practice → expert) | Psych rationale (need, principle, evidence strength) | UX risk and mitigation |
|---|---|---|---|---|---|---|
| `MECH-001` | Momentum sliding | No friction on ice; cannot brake or stop directly; slides end at grip, catch or timeout | LVL-01-01 | Learn: one slope → Practice: braking with snow/grip → Expert: multi-slope speed control | Competence; clear cause-and-effect (Heuristic) | Physics feels slippery → deterministic model, readable surfaces, aim indicator |
| `MECH-002` | Aim-and-launch | Drag to set direction + power; release launches; no mid-run input | LVL-01-01 | Learn: single drag → Practice: precise angle/power → Expert: bank shots with curves | Autonomy; self-determination (Research) | Touch aiming fiddly → large aim zone, 5° steps, keyboard slider path (`CTRL-12`) |
| `MECH-003` | Slopes and ballistic landing | 45° slopes accelerate/decelerate; leaving a ramp flies a parabola | LVL-01-01 | Learn: slope slide → Practice: gap jump → Expert: small-platform landings | Competence (Heuristic) | Overshoot frustration → wide first pads, Slow Snow buffers |
| `MECH-004` | Curved ice redirect | Quarter-disc elastic deflectors turn motion without speed loss | LVL-01-03 | Learn: 90° turn → Practice: chained curves → Expert: curve + boost combos | Insight/"aha" (Limited) | Curve orientation misread → 4 clear arc sprites + legend |
| `MECH-005` | Slow Snow | 1400 px/s² tangential brake; rests below 30 px/s | LVL-01-02 | Learn: wide snow → Practice: speed budgeting → Expert: snow stop before a hazard | Competence (Heuristic) | Confused with ice → unique colour + ▲ glyph + crunch sound |
| `MECH-006` | Boost Crystal | 1600 px/s² acceleration along `boost_dir` to `v_max` | LVL-01-04 | Learn: straight lane → Practice: boost into barrier/jump → Expert: boost + curve chains | Excitement, mastery (Heuristic) | Loss of control feel → speed caps + readable direction chevrons |
| `MECH-007` | Grip landing & precision | Grip pad cancels momentum; becomes checkpoint; small pads reward accuracy | LVL-01-01 | Learn: wide pad → Practice: narrow pads → Expert: precision landings with a shard beside | Competence; ownership of progress (Limited) | Miss anxiety → no fail, safe-return, free retry |
| `MECH-008` | Chain sliding | One run triggers many events; chain counter drives reward steps | LVL-01-01 (first rune) → LVL-01-06 (multi-rune) | Learn: 2 events → Practice: 4 events → Expert: 6+ event gold chains | Competence; reward prediction error (Research) | Overwhelm → events spaced, each pops distinctly |
| `MECH-009` | Ice Barrier break | Shatters at normal impact ≥ 450 px/s; slower hits bounce; speed × 0.85 after break | LVL-01-04 | Learn: boosted break → Practice: threshold reading → Expert: break two in one chain | Competence (Heuristic) | Unclear threshold → cracked pattern + hint tier text |
| `MECH-010` | Rune Switch | Latches ON on Nivo/ghost overlap; exit seal when listed | LVL-01-01 | Learn: hit one → Practice: hit in order → Expert: ghost and Nivo split runes | Agency (Research) | Missed trigger → large 1-cell trigger + sound/flash |
| `MECH-011` | Pressure Plate | Held while overlapped by Nivo or ghost | LVL-02-01 | Learn: Nivo holds → Practice: ghost holds → Expert: timed hand-off with two plates | Insight (Limited) | Plate flicker at edges → expanded overlap rule, 4-tick release grace? No — exact tick rule; visual ring shows held |
| `MECH-012` | Memory Slab self-echo | Records last crossing run; armed replay holds plates/runes | LVL-02-01 | Learn: record straight run → Practice: record a route to a plate → Expert: record a route that solves half of a two-lock | Mastery; relatedness ("the ice remembers me") (Limited/Heuristic) | Recording overwritten accidentally → slab shows a clear "recorded" preview and overwrite ripple |
| `MECH-013` | Ancient Echo Fountains | Authored Frost Elk / Avalanche / Courier timelines; optional switch-triggered start | LVL-03-01 | Learn: elk crossing → Practice: courier switching runes → Expert: combine with avalanche timing | Curiosity, awe (Limited) | Timeline unreadable → ghost trails + timeline bar + pause to inspect (hint tier 2 explains) |
| `MECH-014` | Echo Bridge | Solid while an echo overlaps its sensor | LVL-03-01 | Learn: follow the elk → Practice: cross while a ghost holds the sensor → Expert: bridge appears mid-chain | Insight (Limited) | Mistimed crossing → wide bridge, clear lattice glow |
| `MECH-015` | Echo Door | Solid gate opens while all sockets are active | LVL-03-03 | Learn: one socket → Practice: two sockets with one echo + rune → Expert: two-echo lock | Mastery (Limited) | Socket state unclear → socket icons on the door show held/released |
| `MECH-016` | Moving block & rotating platform | Switch-linked or player-toggled devices that move/carry Nivo | LVL-02-04 (rotator), LVL-02-05 (mover) | Learn: toggle one rotator → Practice: ride a mover → Expert: switch-triggered mover mid-chain | Spatial reasoning, agency (Heuristic) | Carry glitches → explicit carry rule + deterministic tests |
| `MECH-017` | Frozen Waterfall | Solid wall while linked rune OFF; melts while ON | LVL-02-03 | Learn: open one gate → Practice: gate as timing puzzle → Expert: gate + echo rune | Causality (Heuristic) | Which rune? → linked rune and waterfall share a symbol colour+glyph |
| `MECH-018` | Collapsing Bridge | 48-tick countdown from first Nivo contact; falls until RESTART | LVL-03-05 | Learn: single fast crossing → Practice: use slow/boost to make it → Expert: cross while an echo holds a plate behind | Tension, mastery (Limited) | Unfair collapse → visible crack timeline + sound ticks |
| `MECH-019` | Echo Shards & Echo Archive | 3 optional shards per stage; collected in runs; Archive stores memories and shards | LVL-01-04 (shards), LVL-01-01 (archive) | Learn: collect one → Practice: chain two → Expert: all 72 across the game | Curiosity, completion (Limited) | Completionism pressure → optional, never gating, no "missing shard" nagging |

---

## 9. Prototype acceptance criteria

- [x] Core mechanic can be explained simply and played in the prototype: launch → slide → redirect/stop → record → echo replays and holds a plate (Stages P1 and P2, `profile.md` §Smallest prototype).
- [x] Player goal, rules, feedback and consequence are clear for P1 and P2 (`TUT-001..010` draft; Stage P2 uses the self-echo only).
- [x] Win/fail/retry/pause/exit paths work where applicable: grip landing win, sealed exit, safe-return, UNDO, RESTART, PAUSE, quit-to-map.
- [x] The one thing that must be fun is the thing tested first: Stage P2 cannot be solved without the echo holding the plate while the real Nivo takes the other route.
- [x] Every mechanic has a Psych Rationale and edge cases recorded (§3.9, §8).
- [x] No unsupported feature is included only because it is common in the genre: no score, no stars, no lives, no timers, no boosters, no shop.
- [ ] Prototype gate passes per `references/quality-gates-and-validation.md` — **HOLD — awaiting prototype test results** (`OQ-014`; protocol in `test-notes.md` §5).
