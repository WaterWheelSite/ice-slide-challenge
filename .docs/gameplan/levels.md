# Level and Content Design — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/level-content-design.md`. Mechanics rules are owned by `mechanics.md`; story beats (`STB`/`CHAR`) by `narrative.md`; asset IDs by `art-assets.md`; feedback by `reward-map.md`; echo timelines `ECHO-<NN>` are declared here and consumed by `mechanics.md` §3.5.

## 1. Structure

- **Chapters:** 4 — `CH-01 The Silent Village`, `CH-02 The Slippery Forest`, `CH-03 The Forgotten Motion`, `CH-04 The Last Slide`.
- **Content units per chapter:** 6 stages → **24 launch stages** (`ASM-005`). Stage IDs `LVL-<CC>-<NN>` where `CC` = chapter 01–04 and `NN` = 01–06.
- **Total launch content:** 24 stages + 4 chapter opening beats + 24 stage memory beats + 4 chapter closing beats + 1 final decision + 2 epilogue cards + credits coda (`STB-001..STB-035`). Estimated full play time ≈ 24 × 3.5 min + story ≈ **95–120 min** (`ASM`).
- **Echo sources per stage:** ≤ 2 (`echo_capacity = 2`; `ASM-011`).

### Content types (exact counts)

| Type | Definition | Count | Stages |
|---|---|---|---|
| `Tutorial` | Introduces one new core mechanic in a safe stage; coach prompts active | 3 | LVL-01-01, LVL-02-01, LVL-03-01 |
| `Standard` | Combines or practises known mechanics with one new element | 10 | LVL-01-02, LVL-01-03, LVL-01-04, LVL-02-02, LVL-02-04, LVL-03-02, LVL-03-05, LVL-04-01, LVL-04-03, LVL-04-05 |
| `Story` | Memory beat or reveal is the centrepiece of the stage | 3 | LVL-02-03, LVL-03-03, LVL-04-02 |
| `Finale` | Chapter-closing stage combining the chapter's mechanics; unlocks the chapter beat | 4 | LVL-01-06, LVL-02-06, LVL-03-06, LVL-04-06 |
| `Relief` | No new rule pressure, lower difficulty, calm story moment; no fail state anywhere in the game | 4 | LVL-01-05, LVL-02-05, LVL-03-04, LVL-04-04 |
| `Bonus/spectacle` | Not used in launch scope | 0 | — |
| `Daily puzzle` / `Endless` / `Sandbox` | `N/A — not part of this game` | 0 | — |

**Relief after ramps:** LVL-01-05 (after boost/barrier ramp), LVL-02-05 (after echo/rotator ramp), LVL-03-04 (after ancient-echo ramp, before Hard stages), LVL-04-04 (calm before the final gauntlet).

**New-element cadence (one new element per stage; DEC-011):**
- CH-01: launch + slick ice + grip pad (01-01) → Slow Snow (01-02) → Curved Ice Wall (01-03) → Boost Crystal + Ice Barrier + Echo Shards (01-04) → combined practice (01-05) → multi-rune chain + narrow landing (01-06)
- CH-02: Memory Slab + Pressure Plate + self-echo (02-01) → self-echo rune detour (02-02) → Frozen Waterfall (02-03) → Rotating Ice Platform toggle (02-04) → Moving Ice Block ride (02-05) → echo + rotator + waterfall finale (02-06)
- CH-03: Echo Fountain + Frost Elk + Echo Bridge (03-01) → Avalanche echo timing + shelter (03-02) → Courier echo + single-socket Echo Door (03-03) → two-echo lock (03-04) → Collapsing Bridge (03-05) → two-echo door + collapsing bridge finale (03-06)
- CH-04: rotator + mover + self-echo (04-01) → slab + barrier + two-socket door + swift courier (04-02) → avalanche + collapse + waterfalls (04-03) → calm echo-bridge story stage (04-04) → double door with self-echo + courier + collapse (04-05) → self-echo + avalanche + collapse + barrier finale (04-06)

## 2. Difficulty curve

Sawtooth: ramp over ~3 stages → relief → new idea → next ramp. Targets are `ASM` starting values; validate in playtest (first 9 stages average ≈ 85–90 % first-try success, mid-game 60–78 %, expert 45–55 %). There is no fail state, no timer and no star rating anywhere; "first-try success" means completing the stage without using Undo/Restart or a hint.

| Stage | Tier | Type | New element | Target first-try success | Avg. time | Exit seals | Notes |
|---|---|---|---|---|---|---|---|
| LVL-01-01 | Tutorial | Tutorial | Launch, slope, grip pad, Rune Switch, Exit Crystal | 95 % | 45 s | 1 rune | One straight descent, wide pads |
| LVL-01-02 | Easy | Standard | Slow Snow brake | 90 % | 60 s | 1 rune | Wide snow patch before the pad |
| LVL-01-03 | Easy | Standard | Curved Ice Wall redirect | 88 % | 75 s | 2 runes | Two generous quarter-pipes |
| LVL-01-04 | Medium | Standard | Boost Crystal, Ice Barrier, Echo Shards | 82 % | 100 s | 1 rune | First optional shards |
| LVL-01-05 | Relax | Relief | None — combines curve + slow + rune | 92 % | 80 s | 1 rune | No barrier, wide pads |
| LVL-01-06 | Hard | Finale | Multi-rune chain + narrow landing | 72 % | 180 s | 3 runes | Chapter 1 boss; 2–3 runs |
| LVL-02-01 | Tutorial | Tutorial | Memory Slab, self-echo, Pressure Plate | 92 % | 90 s | 1 plate | Record → arm → split routes |
| LVL-02-02 | Easy | Standard | Self-echo triggers a far Rune Switch | 82 % | 120 s | 2 runes | Ghost takes upper lane |
| LVL-02-03 | Medium | Story | Frozen Waterfall gate | 78 % | 130 s | 1 rune | Rune melts the waterfall |
| LVL-02-04 | Medium | Standard | Rotating Ice Platform toggle | 78 % | 120 s | 2 runes | Tap the platform to tilt it before launch |
| LVL-02-05 | Relax | Relief | Moving Ice Block ride | 90 % | 100 s | 1 rune | Calm floe crossing; 2 shards on the ride |
| LVL-02-06 | Hard | Finale | Self-echo + rotator + waterfall | 66 % | 210 s | 1 rune + 1 plate | Chapter 2 boss; the watcher revealed |
| LVL-03-01 | Tutorial | Tutorial | Echo Fountain (Frost Elk), Echo Bridge | 88 % | 100 s | 1 rune | Follow the elk's echo across |
| LVL-03-02 | Medium | Standard | Avalanche echo timing + shelter | 74 % | 150 s | 1 rune | Two runs: shelter, then cross after the sweep |
| LVL-03-03 | Medium | Story | Courier echo + Echo Door (1 socket) | 72 % | 160 s | 3 runes | Courier rings two runes, Nivo the third |
| LVL-03-04 | Relax | Relief | Two-echo lock (self-echo + courier) | 85 % | 140 s | door + 2 plates | Generous 2 s door window |
| LVL-03-05 | Hard | Standard | Collapsing Bridge | 62 % | 190 s | 1 rune + 1 plate | Boost across in < 0.8 s |
| LVL-03-06 | Expert | Finale | Two ancient echoes + collapsing bridge | 52 % | 260 s | 3 runes + 1 plate | Chapter 3 boss; Kael's echo |
| LVL-04-01 | Medium | Standard | Rotator + mover + self-echo | 68 % | 170 s | 1 rune + 1 plate | Three-mechanism combination |
| LVL-04-02 | Hard | Story | Slab + barrier + two-socket door + swift courier | 56 % | 220 s | 1 rune + 2 plates | Glass Cathedral |
| LVL-04-03 | Hard | Standard | Avalanche + collapsing bridge + waterfalls | 54 % | 230 s | 2 runes + 1 plate | The Frozen Wave |
| LVL-04-04 | Relax | Relief | None — calm echo-bridge story stage | 82 % | 140 s | 1 rune + 1 plate | The Long Night; no collapse |
| LVL-04-05 | Expert | Standard | Full combination pre-finale | 48 % | 260 s | 1 rune + 2 plates | Double door, collapse, barrier |
| LVL-04-06 | Expert | Finale | Self-echo + avalanche + collapse + barrier + door | 45 % | 300 s | 1 rune + 1 plate | The Last Slide; final decision follows |

## 3. Content unit specification and data format

Schema version: **`stage-schema/1`**. Each stage is one JSON file `data/stages/LVL-<CC>-<NN>.json` (also importable into a ScriptableObject with the same fields). Machine-readable examples: `data/stages/LVL-02-01.json` and `data/stages/LVL-03-04.json`.

| Field | Rule |
|---|---|
| `schema_version` | Must be `"stage-schema/1"` |
| `id` | `LVL-<CC>-<NN>`, unique, matches file name |
| `chapter` | `CH-01`..`CH-04` |
| `title` | Display name; localization key `STR-LVL-<CC>-<NN>` |
| `tier` | `Tutorial`, `Easy`, `Medium`, `Hard`, `Expert`, `Relax` |
| `type` | `Tutorial`, `Standard`, `Story`, `Finale`, `Relief` |
| `teaching_purpose` | One sentence naming the single new idea (or `"practice"` for relief) |
| `grid` | `cols` ≤ 24, `rows` ≤ 11, `tile` = 96; `cells`: exactly `rows` strings of exactly `cols` characters from the terrain alphabet: `.` air, `i` slick ice floor, `s` slow snow floor, `g` grip slab floor, `b` boost crystal floor (boost right), `B` boost crystal floor (boost left), `r` rock/snowbank, `#` rock/snowbank (alias of `r`, used for walls/fill), `/` 45° slope up-right, `\` 45° slope down-right, `1` curve solid NE corner, `2` curve solid NW corner, `3` curve solid SE corner, `4` curve solid SW corner |
| `objects[]` | Stable `uid` (unique in stage), `kind` from `OBJ-001..030`, `obj` = OBJ ID, `cell` `[x,y]` (anchor cell), plus kind-specific fields: `pad_cells` (exit), `cells` (bridge/waterfall/door spans), `sockets[]` (door), `linked_switch` (waterfall/rotator/mover), `state_a`/`state_b` (rotator angles, mover anchors), `player_toggle` (bool), `hold_ticks` (bridge, default 48), `frozen_default` (waterfall, default true), `zone_cells` + `active_ticks` (avalanche zone), `timeline_id` (`ECHO-<NN>`), `trigger` (`launch` or `switch:<uid>`), `hold_at_end` (bool), `expand_px` (default 26) |
| `goal` | `exit_uid` (must reference an exit object), `exit_seal_ids[]` (uids of rune switches / pressure plates; may be empty) |
| `echo_sources[]` | Uids of echo-capable objects (`memory_slab`, `fountain_elk`, `fountain_ava`, `fountain_courier`); **length ≤ 2** |
| `echo_capacity` | Must equal 2 |
| `echo_timelines[]` | For each fountain: `id` `ECHO-<NN>`, `path` (tick-indexed positions or linear segments at fixed px/tick), `hold_at_end`, optional `zones[]` with `zone_cells` and `active_ticks [from,to]`; length ≤ 1440 ticks |
| `hints[]` | Exactly 3 tiers `{tier:1..3, text}`; tier 3 may include `launch {from_cell, elevation_deg, power_pct}`; tier 1/2 text ≤ 90 characters; text must match the `solution` |
| `solution` | `steps[]` in order: `{run:int, action:"launch"|"toggle"|"arm", from_cell?, target_uid?, elevation_deg?, power_pct?, expected}`; must reproduce stage completion in the solver |
| `shards[]` | Uids of 3 Echo Shard objects (`OBJ-024`) |
| `story` | `beat_id` `STB-<NNN>` (stage memory beat) |
| `music[]` | `MUS-<NNN>` IDs for the stage (ambient + adaptive layers) |
| `accessibility` | `color_only_signals: false`, `timing_pressure: false`, `reduced_motion_tested: true` (fixed values for every stage) |
| `expected_time_sec` | `ASM` estimate; validated in playtest |
| `first_try_success_target` | `ASM` 0..1 target |

**Validation rules (`GAME-STAGE-01` + `GAME-SOLVER-01`; `REQ-026`):** unique ID and file name match; schema version present; allowed terrain characters only; every row exactly `cols` characters and exactly `rows` rows; objects in bounds and on allowed terrain (floor-mounted objects sit in the air cell directly above a floor tile; start pad on a `g` tile; exit above a `g` pad); no duplicate `uid`; `echo_sources` ≤ 2 and every source listed in `echo_sources`; `goal.exit_uid` and `exit_seal_ids` resolve; 3 shards; 3 hint tiers; solution steps replay deterministically and complete the stage with all exit seals active; every timeline ≤ 1440 ticks; no unsupported kind; no object overlaps an illegal cell.

```json
{
  "schema_version": "stage-schema/1",
  "id": "LVL-02-01",
  "chapter": "CH-02",
  "title": "The Ice Remembers",
  "tier": "Tutorial",
  "type": "Tutorial",
  "teaching_purpose": "Self-echo: record a slide on a Memory Slab, arm it, and let the ghost hold a Pressure Plate while the real Nivo takes another route.",
  "grid": { "cols": 24, "rows": 11, "tile": 96, "cells": ["...11 strings of 24 chars, see data/stages/LVL-02-01.json..."] },
  "objects": [
    { "uid": "start", "kind": "start_pad", "obj": "OBJ-002", "cell": [2, 8] },
    { "uid": "slab_a", "kind": "memory_slab", "obj": "OBJ-013", "cell": [3, 8] },
    { "uid": "plate_a", "kind": "pressure_plate", "obj": "OBJ-012", "cell": [5, 8] },
    { "uid": "exit", "kind": "exit_crystal", "obj": "OBJ-023", "cell": [13, 6], "pad_cells": [[13, 7], [14, 7], [15, 7]] }
  ],
  "goal": { "exit_uid": "exit", "exit_seal_ids": ["plate_a"] },
  "echo_sources": ["slab_a"],
  "echo_capacity": 2,
  "hints": [
    { "tier": 1, "text": "The exit stays sealed until the pressure plate is held." },
    { "tier": 2, "text": "Record a slide that ends on the plate, then tap the slab to arm your echo." },
    { "tier": 3, "text": "Run 1: slide along the floor at 60% power. Arm the slab. Run 2: launch from the pad at 60 degrees, 100% power." }
  ],
  "solution": { "steps": [
    { "run": 1, "action": "launch", "from_cell": [2, 9], "elevation_deg": 0, "power_pct": 60, "expected": "crosses slab_a and rests on grip pad (5,9) over plate_a; slab_a records" },
    { "run": 1, "action": "arm", "target_uid": "slab_a" },
    { "run": 2, "action": "launch", "from_cell": [5, 9], "elevation_deg": 60, "power_pct": 100, "expected": "lands on ledge row 7, slides to pad (13-15,7) and touches exit (13,6) while the ghost holds plate_a" }
  ] },
  "shards": ["shard_a", "shard_b", "shard_c"],
  "story": { "beat_id": "STB-010" },
  "music": ["MUS-004", "MUS-014"],
  "accessibility": { "color_only_signals": false, "timing_pressure": false, "reduced_motion_tested": true },
  "expected_time_sec": 90,
  "first_try_success_target": 0.92
}
```

(Excerpt for readability; the complete object list, grid cells, echo timelines and shards are in `data/stages/LVL-02-01.json`.)

### Echo timeline register (`ECHO-01`..`ECHO-11`)

All tick positions/values are `ASM` starting values; the solver validates them against the stage solution (`REQ-026`).

| Echo ID | Stage | Type | Timeline (ticks, 60 Hz) | Device interaction | `hold_at_end` |
|---|---|---|---|---|---|
| `ECHO-01` | LVL-03-01 | Frost Elk | Walks x 768 → 1296 px at bridge height, ticks 0–330; overlaps the Echo Bridge sensor x 864–1248 during ticks 60–300 (4 s window) | Echo Bridge solid ticks 60–300 | false |
| `ECHO-02` | LVL-03-02 | Avalanche | Boulder rolls x 1536 → 2112 px, ticks 0–180; sweeps cols 17–20 (x 1632–2016, rows 4–5) during ticks 40–140 | Avalanche Sweep Zone cols 17–20 active ticks 40–140 | false |
| `ECHO-03` | LVL-03-04 | Courier | Glides x 144 → 1968 px along y = 550, ticks 0–120 (passes through the closed Echo Door) | Holds plate_a (20,5) from tick 120; sockets on door_a [plate_a, plate_b] | true |
| `ECHO-04` | LVL-04-02 | Courier (swift) | Glides x 240 → 1680 px along y = 550, ticks 0–54 (passes through the closed Echo Door at col 16) | Holds plate_b (17,5) from tick 54 | true |
| `ECHO-05` | LVL-04-06 | Avalanche | Boulder rolls x 1344 → 2112 px, ticks 0–90; sweeps cols 16–19 (x 1536–1920, rows 4–5) during ticks 24–54 | Avalanche Sweep Zone cols 16–19 active ticks 24–54 | false |
| `ECHO-06` | LVL-03-03 | Courier | Glides x 192 → 1824 px along y = 550, ticks 0–150; passes rune_a (6,5) at tick 40 and rune_b (11,5) at tick 96 | Latches rune_a and rune_b | false |
| `ECHO-07` | LVL-03-06 | Frost Elk | Walks x 240 → 1200 px along y = 550, ticks 0–240 (passes through the closed Echo Door at col 13) | Holds plate_a (14,5) from tick 240; socket on door_a | true |
| `ECHO-08` | LVL-03-06 | Courier | Glides x 192 → 1728 px along y = 550, ticks 0–180; passes rune_a (5,5) at tick 48 and rune_b (10,5) at tick 120 | Latches rune_a and rune_b | false |
| `ECHO-09` | LVL-04-03 | Avalanche | Sweeps cols 15–19 during ticks 30–120; boulder rolls x 1344 → 2112 px, ticks 0–160 | Avalanche Sweep Zone cols 15–19 active ticks 30–120 | false |
| `ECHO-10` | LVL-04-04 | Frost Elk | Walks x 480 → 1344 px along y = 670 across two Echo Bridges, ticks 30–300 (night crossing; generous window) | Echo Bridges solid ticks 60–170 and ticks 170–280 | false |
| `ECHO-11` | LVL-04-05 | Courier | Glides x 240 → 1680 px along y = 550, ticks 0–120 (passes through the closed Echo Door at col 16) | Holds plate_b (17,5) from tick 120 | true |

## 4. Sample stages (10 full samples)

Legend: grid rows are top→bottom (rows 0–10), each 24 characters, 96 px per cell. Objects are listed by `uid` at anchor cell `[x,y]`. Launch parameters are `ASM` starting values; the solver tunes and validates them.

### 4.1 LVL-01-01 — "First Frost" (Tutorial · Tutorial)

- **Teaching purpose:** launch on slick ice, slide down a slope, hit a Rune Switch, land on a Grip pad and open the Exit Crystal.
- **Goal / exit seals:** reach the Exit Crystal at `(16,4)` with `rune_a` active. **Echo sources:** none.
- **Objects:** `start` `(2,3)`; `rune_a` (OBJ-011) `(10,3)`; `exit` (OBJ-023) `(16,4)` with pad tiles `(16,5),(17,5)`; `shard_a` `(8,3)`, `shard_b` `(14,4)`, `shard_c` `(18,4)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ##gggg\.................
y4  #######iiiiii\.......###
y5  ##############iiggii.###
y6  ########################
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:** Run 1 only — launch from `(2,3)` at 25° elevation, 60 % power. Nivo slides off the ledge onto the `\` slope at `(6,3)`, accelerates down, crosses the row-4 ice floor through `rune_a` at `(10,3)`, drops down the `\` slope at `(13,4)`, and grips on pad `(16,5)` overlapping `exit` (16,4) with `rune_a` already latched → stage complete.
- **Hints:** T1 "The exit stays sealed until the rune switch is lit." · T2 "Slide down both slopes and through the rune on the way." · T3 launch params above.
- **Story / music:** `STB-002`; `MUS-003` + `MUS-014`. **Shards:** 3 (one on the main line, two on the final ledge).
- **Expected time:** 45 s · **first-try target:** 95 %.
- **Psych rationale:** Competence — a single, unmistakable launch→slope→rune→grip chain teaches cause and effect before any planning depth (Heuristic).

### 4.2 LVL-01-04 — "Boost Crystal" (Medium · Standard)

- **Teaching purpose:** Boost Crystal accelerates Nivo enough to shatter an Ice Barrier; Echo Shards are optional collectibles.
- **Goal / exit seals:** reach `exit` `(21,3)` on pad `(21,4),(22,4)` with `rune_a` `(15,2)` active. **Echo sources:** none.
- **Objects:** `start` `(2,2)`; `barrier` (OBJ-010) `(13,2)`; `rune_a` `(15,2)`; `exit` `(21,3)` pad `(21,4),(22,4)`; shards `(8,2)`, `(14,2)`, `(16,2)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  #gggg\..................
y3  ######iiiibbiiiiiii\...#
y4  ###################iigg#
y5  ########################
y6  ########################
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:** Run 1 — launch from `(2,2)` at 15°, 55 % power. Nivo slides down the `\` slope at `(5,2)`, crosses the boost tiles at `(10,3),(11,3)` (speed rises above the 450 px/s barrier threshold), shatters `barrier` at `(13,2)` (speed × 0.85), passes `rune_a` at `(15,2)`, descends the `\` slope at `(19,3)`, and grips on pad `(21,4)` overlapping `exit` (21,3).
- **Hints:** T1 "The barrier needs speed — crystal ice gives it." · T2 "Go through the boost tiles before the barrier." · T3 launch params above.
- **Story / music:** `STB-005`; `MUS-003` + `MUS-014`. **Shards:** 3 (pre-boost, post-barrier, rune line).
- **Expected time:** 100 s · **first-try target:** 82 %.
- **Psych rationale:** Competence + excitement: a visible speed gain converts into an obstacle break (reward prediction error, Research).

### 4.3 LVL-02-01 — "The Ice Remembers" (Tutorial · Tutorial)

- **Teaching purpose:** record a slide on a Memory Slab, arm the slab, and let the ghost echo hold a Pressure Plate while the real Nivo takes the other route.
- **Goal / exit seals:** reach `exit` `(13,6)` on pad `(13,7),(14,7),(15,7)` with `plate_a` `(5,8)` held. **Echo sources:** `slab_a` `(3,8)`.
- **Objects:** `start` `(2,8)`; `slab_a` `(3,8)`; `plate_a` `(5,8)`; `exit` `(13,6)` pad `(13,7),(14,7),(15,7)`; shards `(4,8)`, `(11,6)`, `(16,6)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ........................
y5  ........................
y6  ........................
y7  ...........iigggii######
y8  ...........#############
y9  ##giigiiiiiii###########
y10 ########################
```

- **Intended solution:**
  1. Run 1 — launch from `(2,9)` at 0°, 60 % power: Nivo slides along the bottom floor, crosses `slab_a` at `(3,8)` (recording stored at run end), and stops on pad `(5,9)` overlapping `plate_a` at `(5,8)`.
  2. Plan — tap `slab_a` to arm the self-echo.
  3. Run 2 — launch from `(5,9)` at 60° elevation, 100 % power: Nivo arcs up-right, clears the ledge corner at col 11, lands on ledge row 7 around col 11–12, slides to the pad `(13–15,7)` and touches `exit` at `(13,6)` at ≈ 1.1 s; the ghost replays Run 1 from `(2,8)`, arrives on `plate_a` at ≈ 0.35 s and stays (recording ended `GRIPPED`) → exit seal met → stage complete.
- **Hints:** T1 "The exit stays sealed until the pressure plate is held." · T2 "Record a slide that ends on the plate, then tap the slab to arm your echo." · T3 both launch params above.
- **Story / music:** `STB-010`; `MUS-004` + `MUS-013` + `MUS-014`. **Shards:** 3 (`(4,8)` on the recorded line; `(11,6)` and `(16,6)` on the exit ledge).
- **Expected time:** 90 s · **first-try target:** 92 %.
- **Psych rationale:** Insight + mastery: the player's own movement becomes a helper, making "the ice remembers me" literal (Limited/Heuristic).

### 4.4 LVL-02-04 — "The Turning Pines" (Medium · Standard)

- **Teaching purpose:** tap a Rotating Ice Platform in Plan Mode to change its angle before launching; the wrong angle ends in a safe catch, not a failure.
- **Goal / exit seals:** reach `exit` `(17,2)` on pad `(17,3),(18,3)` with `rune_low` `(8,3)` and `rune_up` `(16,2)` active. **Echo sources:** none.
- **Objects:** `start` `(2,2)`; `rune_low` `(8,3)`; `rot_a` (OBJ-020, `player_toggle: true`, states A = level bridge, B = up-right 30° ramp, beam 224 px, pivot cell `(14,4)`) ; `rune_up` `(16,2)`; `exit` `(17,2)` pad `(17,3),(18,3)`; shards `(3,2)`, `(10,3)`, `(19,2)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ##gii\.........iiggi####
y4  ######iiiiiii..#########
y5  ########################
y6  ########################
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:** Plan — tap `rot_a` to set state B (up-right ramp). Run 1 — launch from `(2,2)` at 20°, 60 % power: Nivo descends the `\` slope at `(5,3)` onto the mid floor row 4, passes `rune_low` `(8,3)`, rides the tilted rotator ramp across the 2-cell gap `(13–14,4)` up to the exit ledge row 3, passes `rune_up` `(16,2)`, and grips on pad `(17,3)` overlapping `exit` (17,2). With state A (level) the beam leads to a catch at the right cliff; Undo/Restart returns to Plan Mode.
- **Hints:** T1 "The exit needs the upper rune as well as the lower one." · T2 "Tap the turning platform to tilt it up before you launch." · T3 tap + launch params above.
- **Story / music:** `STB-013`; `MUS-004` + `MUS-014`. **Shards:** 3.
- **Expected time:** 120 s · **first-try target:** 78 %.
- **Psych rationale:** Agency + spatial insight: one pre-launch configuration decision changes the reachable path (Research: self-determination).

### 4.5 LVL-03-01 — "The First Echo" (Tutorial · Tutorial)

- **Teaching purpose:** arm an Echo Fountain — the Frost Elk's echo walks across the hidden Echo Bridge, making it solid while the echo overlaps it; Nivo follows across.
- **Goal / exit seals:** reach `exit` `(19,4)` on pad `(19,5),(20,5)` with `rune_a` `(15,4)` active. **Echo sources:** `fountain_elk` `(5,4)` → `ECHO-01`.
- **Objects:** `start` `(2,4)`; `fountain_elk` (OBJ-014) `(5,4)`; `bridge_elk` (OBJ-017) cells `(9–12,5)`, sensor = bridge cells; `rune_a` `(15,4)`; `exit` `(19,4)` pad `(19,5),(20,5)`; shards `(6,4)`, `(11,3)`, `(21,4)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ........................
y5  #igiiiiii....iiiiiiggii#
y6  ########################
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:** Plan — tap `fountain_elk` to arm `ECHO-01`. Run 1 — launch from `(2,4)` at 15°, 55 % power: Nivo slides right along row 5, reaches the bridge edge at ≈ 0.9 s while the elk echo has been on the bridge since tick 60 (1.0 s) — generous window to tick 300 (5.0 s); crosses `bridge_elk` (x 864–1248), passes `rune_a` `(15,4)`, and grips on pad `(19,5)` overlapping `exit` (19,4). If launched too early or too late, the catch is a safe snow-puff return; tap the fountain again to re-arm.
- **Hints:** T1 "The hidden bridge is only solid while the elk's echo is on it." · T2 "Tap the echo fountain to arm it, then launch." · T3 launch params above.
- **Story / music:** `STB-018`; `MUS-005` + `MUS-013` + `MUS-014`. **Shards:** 3.
- **Expected time:** 100 s · **first-try target:** 88 %.
- **Psych rationale:** Awe + insight: an ancient creature's remembered motion literally builds the path (Limited).

### 4.6 LVL-03-02 — "The Avalanche Pass" (Medium · Standard)

- **Teaching purpose:** read the avalanche echo timeline: wait out the sweep in a shelter grip pad, then cross the swept corridor after the sweep ends.
- **Goal / exit seals:** reach `exit` `(21,4)` on pad `(21,5),(22,5)` with `rune_a` `(18,4)` active. **Echo sources:** `fountain_ava` `(11,4)` → `ECHO-02`.
- **Objects:** `start` `(2,4)`; `fountain_ava` (OBJ-015) `(11,4)`; shelter overhang terrain `(4–7,3)`; `sweep_1` (OBJ-025) cells `(17–20,4–5)`, active ticks `[40,140]`; `rune_a` `(18,4)`; `exit` `(21,4)` pad `(21,5),(22,5)`; shards `(3,4)`, `(14,4)`, `(19,4)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ....####................
y4  ........................
y5  #iiiiggiiiiiiiiiiiiiigg#
y6  ########################
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:**
  1. Run 1 — arm `fountain_ava` (`ECHO-02`); launch from `(2,4)` at 0°, 45 % power: Nivo slides along the row-5 floor and stops on the shelter pad `(5,5),(6,5)` at ≈ 1.1 s, before the sweep zone (cols 17–20, active 0.67–2.33 s) — never enters the zone.
  2. Run 2 — arm `fountain_ava` again; launch from `(5,5)` at 0°, 0 % power (350 px/s): Nivo travels 1104 px to the zone edge, arriving at ≈ 3.15 s (sweep ended at tick 140 = 2.33 s), crosses the zone, hits `rune_a` `(18,4)`, and grips on pad `(21,5)` overlapping `exit` (21,4).
- **Hints:** T1 "The exit needs the far rune — the pass is swept for the first 2.3 seconds." · T2 "Slow down: stop in the shelter first, then take the minimum-power launch." · T3 both launch params above.
- **Story / music:** `STB-019`; `MUS-005` + `MUS-011` + `MUS-014`. **Shards:** 3 (one inside the zone after the sweep ends).
- **Expected time:** 150 s · **first-try target:** 74 %.
- **Psych rationale:** Tension + timing mastery: a visible, predictable hazard rewards reading the echo rather than reflex (Limited).

### 4.7 LVL-03-04 — "Two Voices" (Relax · Relief)

- **Teaching purpose:** two echoes on two sockets open an Echo Door — the self-echo holds the near plate, the Courier echo walks through the closed door and holds the far plate.
- **Goal / exit seals:** reach `exit` `(21,5)` on pad `(21,6),(22,6)` with `plate_a` `(20,5)` and `plate_b` `(9,5)` held; `door_a` `(19,4)–(19,5)` sockets `[plate_a, plate_b]`. **Echo sources:** `slab_a` `(4,5)`, `fountain_courier` `(12,5)` → `ECHO-03`.
- **Objects:** `start` `(2,5)`; `slab_a` `(4,5)`; `plate_b` `(9,5)`; `fountain_courier` (OBJ-016) `(12,5)`; `door_a` (OBJ-018) cells `(19,4),(19,5)`; `plate_a` `(20,5)`; `exit` `(21,5)` pad `(21,6),(22,6)`; shards `(3,5)`, `(14,5)`, `(22,5)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ........................
y5  ........................
y6  #igiiiiiigiiiiiiiiiiggg#
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:**
  1. Run 1 — launch from `(2,6)` at 0°, 45 % power: Nivo slides along row 6, crosses `slab_a` `(4,5)`, and stops on pad `(9,6)` overlapping `plate_b` `(9,5)`; `slab_a` records.
  2. Plan — arm `slab_a` and `fountain_courier`.
  3. Run 2 — launch from `(9,6)` at 0°, 0 % power (350 px/s): the ghost replays Run 1 and holds `plate_b` from ≈ 0.4 s; the Courier echo (`ECHO-03`) reaches `plate_a` `(20,5)` at tick 120 (2.0 s) and holds; `door_a` opens at tick 120; Nivo reaches the door at ≈ 2.6 s (tick 156), passes through, and grips on pad `(21,6)` overlapping `exit` (21,5) at ≈ 3.1 s while both plates remain held.
- **Hints:** T1 "The door needs both plates held at once." · T2 "Record a slide that ends on the near plate; the Courier's echo reaches the far plate behind the door." · T3 launch params above.
- **Story / music:** `STB-021`; `MUS-005` + `MUS-013`. **Shards:** 3.
- **Expected time:** 140 s · **first-try target:** 85 %.
- **Psych rationale:** Mastery + delight: two different memories cooperate to open a door (Limited).

### 4.8 LVL-03-05 — "The Broken Span" (Hard · Standard)

- **Teaching purpose:** a Collapsing Bridge falls 0.8 s after first contact; boost across it in one run while a recorded echo holds a plate back at the start.
- **Goal / exit seals:** reach `exit` `(18,4)` on pad `(18,5),(19,5)` with `rune_a` `(16,4)` and `plate_a` `(8,4)` active. **Echo sources:** `slab_a` `(6,4)`.
- **Objects:** `start` `(2,3)`; `slab_a` `(6,4)`; `plate_a` `(8,4)`; `bridge_col` (OBJ-022) cells `(11–15,5)`, `hold_ticks: 48`; `rune_a` `(16,4)`; `exit` `(18,4)` pad `(18,5),(19,5)`; shards `(3,3)`, `(12,4)`, `(20,4)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ##gii\..................
y5  ######iigbb.....iiggi###
y6  ###########.....########
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:**
  1. Run 1 — launch from `(2,4)` at 20°, 35 % power: Nivo descends the `\` slope `(5,4)` onto the mid floor row 5, crosses `slab_a` `(6,4)`, and stops on pad `(8,5)` overlapping `plate_a` `(8,4)`; `slab_a` records.
  2. Plan — arm `slab_a`.
  3. Run 2 — launch from `(8,5)` at 0°, 35 % power: Nivo crosses the boost tiles `(9,5),(10,5)` (speed ≈ 1030 px/s), enters the collapsing bridge at ≈ 0.3 s and leaves it at ≈ 0.78 s (before the 0.8 s collapse), passes `rune_a` `(16,4)`, and grips on pad `(18,5)` overlapping `exit` (18,4) at ≈ 0.95 s; the ghost holds `plate_a` from ≈ 0.45 s → exit seals met (wait — `plate_a` must be held at the exit tick; the ghost remains on it → ✓).
- **Hints:** T1 "The exit needs the far rune and the near plate held at the same time." · T2 "Record a slide that ends on the plate, then use crystal ice to cross before the bridge falls." · T3 launch params above.
- **Story / music:** `STB-022`; `MUS-005` + `MUS-011` + `MUS-014`. **Shards:** 3 — `(3,3)`, `(12,4)`, `(20,4)`.
- **Expected time:** 190 s · **first-try target:** 62 %.
- **Psych rationale:** Tension + mastery: speed becomes a contract with the environment (Limited).

### 4.9 LVL-04-02 — "The Glass Cathedral" (Hard · Story)

- **Teaching purpose:** combine a recorded self-echo, a swift Courier echo through the closed Echo Door, an Ice Barrier break and a two-socket door open in one continuous run.
- **Goal / exit seals:** reach `exit` `(20,5)` on pad `(20,6),(21,6)` with `rune_a` `(18,5)`, `plate_a` `(8,5)` and `plate_b` `(17,5)` active; `door_a` cells `(16,4),(16,5)` sockets `[plate_a, plate_b]`. **Echo sources:** `slab_a` `(4,5)`, `fountain_courier` `(13,5)` → `ECHO-04`.
- **Objects:** `start` `(2,5)`; `slab_a` `(4,5)`; `plate_a` `(8,5)`; `barrier` `(11,5)`; `fountain_courier` `(13,5)`; `door_a` `(16,4),(16,5)`; `plate_b` `(17,5)`; `rune_a` `(18,5)`; `exit` `(20,5)` pad `(20,6),(21,6)`; shards `(6,5)`, `(12,5)`, `(19,5)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ........................
y5  ........................
y6  #igiiiiigbbiiiiiiiiiggi#
y7  ########################
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:**
  1. Run 1 — launch from `(2,6)` at 0°, 35 % power: Nivo slides along row 6, crosses `slab_a` `(4,5)`, and stops on pad `(8,6)` overlapping `plate_a` `(8,5)`; `slab_a` records.
  2. Plan — arm `slab_a` and `fountain_courier`.
  3. Run 2 — launch from `(8,6)` at 0°, 0 % power (350 px/s): over boost tiles `(9,6),(10,6)` Nivo reaches ≈ 858 px/s, shatters `barrier` `(11,5)` (speed × 0.85 ≈ 730 px/s), reaches `door_a` at ≈ tick 63; the ghost has held `plate_a` since ≈ tick 25 and `ECHO-04` holds `plate_b` since tick 54, so the door is open; Nivo passes, hits `rune_a` `(18,5)`, and grips on pad `(20,6)` overlapping `exit` (20,5).
- **Hints:** T1 "The door needs both plates — one from your echo, one from the swift Courier." · T2 "Record a short slide to the near plate first; then use the crystal ice to break through to the door." · T3 launch params above.
- **Story / music:** `STB-027`; `MUS-006` + `MUS-013` + `MUS-014`. **Shards:** 3.
- **Expected time:** 220 s · **first-try target:** 56 %.
- **Psych rationale:** Synthesis and mastery: the player reads timing for two helpers and their own speed in one plan (Limited).

### 4.10 LVL-04-06 — "The Last Slide" (Expert · Finale)

- **Teaching purpose:** the full synthesis — self-echo holds the door socket, the avalanche echo's sweep must be beaten by timing, the barrier needs boost speed, and the collapsing bridge must be crossed in the same continuous run.
- **Goal / exit seals:** reach `exit` `(21,5)` on pad `(21,6),(22,6)` with `rune_a` `(19,5)` and `plate_a` `(6,5)` active; `door_a` cells `(20,4),(20,5)` socket `[plate_a]`. **Echo sources:** `slab_a` `(4,5)`, `fountain_ava` `(13,5)` → `ECHO-05`.
- **Objects:** `start` `(2,5)`; `slab_a` `(4,5)`; `plate_a` `(6,5)`; `bridge_col` (OBJ-022) cells `(9–11,6)`, `hold_ticks: 48`; `fountain_ava` `(13,5)`; `sweep_1` (OBJ-025) cells `(16–19,4–5)`, active ticks `[24,54]`; `barrier` `(18,5)`; `rune_a` `(19,5)`; `door_a` `(20,4),(20,5)` socket `[plate_a]`; `exit` `(21,5)` pad `(21,6),(22,6)`; shards `(3,5)`, `(12,5)`, `(22,5)`.
- **Grid:**

```text
y0  ........................
y1  ........................
y2  ........................
y3  ........................
y4  ........................
y5  ........................
y6  #igiiigbb...iibbiiiiigg#
y7  ###########...##########
y8  ########################
y9  ########################
y10 ########################
```

- **Intended solution:**
  1. Run 1 — launch from `(2,6)` at 0°, 25 % power: Nivo slides to pad `(6,6)`, crossing `slab_a` `(4,5)` and stopping over `plate_a` `(6,5)`; `slab_a` records.
  2. Plan — arm `slab_a` and `fountain_ava`.
  3. Run 2 — launch from `(6,6)` at 0°, 0 % power (350 px/s): over boost tiles `(7,6),(8,6)` Nivo reaches ≈ 858 px/s, enters the collapsing bridge `(9–11,6)` at ≈ 0.28 s and leaves at ≈ 0.55 s (collapse at ≈ 1.08 s), crosses boost tiles `(14,6),(15,6)` to ≈ 1160 px/s, enters the avalanche sweep zone at ≈ tick 62 (after the sweep's last active tick 54), shatters `barrier` `(18,5)`, hits `rune_a` `(19,5)`, passes `door_a` (open since the ghost reached `plate_a` at ≈ tick 36), and grips on pad `(21,6)` overlapping `exit` (21,5) at ≈ tick 78 → stage complete → `STB-031`, `STB-032`, final decision (`SCR-PLAY-06`).
- **Hints:** T1 "The door needs the plate; the pass is swept for its first 0.9 s; the bridge falls 0.8 s after you touch it." · T2 "Record a short slide to the near plate, then take the minimum-power launch with both echoes armed." · T3 launch params above.
- **Story / music:** `STB-031` then `STB-032`; `MUS-006` + `MUS-011` + `MUS-013` + `MUS-014`. **Shards:** 3.
- **Expected time:** 300 s · **first-try target:** 45 %.
- **Psych rationale:** Climax: every mastered mechanic and both echo voices work in one continuous slide; the final choice follows immediately (peak-end, Heuristic).

## 5. Remaining 14 stages (compact specification)

| Stage | Title | Tier / Type | New element | Goal / exit seals | Intended solution summary (solver-tuned, ASM) | Echo sources | Story / music |
|---|---|---|---|---|---|---|---|
| LVL-01-02 | Powder Path | Easy / Standard | Slow Snow brake | 1 rune; exit pad after snow zone | Launch → down slope → cross slow snow (brakes to rest on pad) → second launch from pad through rune → exit pad | none | STB-003 · MUS-003 |
| LVL-01-03 | The Curve of the Lane | Easy / Standard | Curved Ice Wall | 2 runes; exit pad | Launch → slope → curve deflects slide into the lower lane → rune_a → rune_b → grip pad at exit | none | STB-004 · MUS-003 |
| LVL-01-05 | Frozen Lane | Relax / Relief | practice | 1 rune; exit pad | Two gentle launches combining one curve and one slow patch; wide pads, no barrier | none | STB-006 · MUS-003 |
| LVL-01-06 | The Village Gate | Hard / Finale | multi-rune chain + narrow landing | 3 runes; 1-cell exit pad | Run 1: slope → curve → rune_a → rune_b → pad; Run 2: from mid pad → boost → curve → rune_c → narrow exit pad | none | STB-007, STB-008 · MUS-003 + MUS-014 |
| LVL-02-02 | Two Trails | Easy / Standard | self-echo far rune | 2 runes; exit pad | Run 1 records a slide over a slab that ends on pad A after hitting rune_a (upper lane); Run 2 arms echo and takes lower lane: ghost hits rune_a, Nivo hits rune_b and reaches exit | slab | STB-011 · MUS-004 |
| LVL-02-03 | Frozen Brook | Medium / Story | Frozen Waterfall | 1 rune; exit pad | Run 1: hit rune_a (melts waterfall_a blocking the exit lane) and stop on pad; Run 2: launch through the melted lane to exit | none | STB-012 · MUS-004 |
| LVL-02-05 | Drifting Floe | Relax / Relief | Moving Ice Block | 1 rune; exit pad | Tap mover to position B; ride the moving block across the gap; collect two shards on the ride; launch to exit pad | none | STB-014 · MUS-004 |
| LVL-02-06 | The Watcher in the Ice | Hard / Finale | self-echo + rotator + waterfall | 1 rune + 1 plate | Run 1: hit rune_a (melts waterfall_a) and stop on plate_a pad with slab recorded; toggle rotator; Run 2: arm slab, cross rotator ramp through the melted waterfall to exit while ghost holds plate_a | slab | STB-015, STB-016 · MUS-004 + MUS-014 |
| LVL-03-03 | The Couriers | Medium / Story | Courier echo + 1-socket Echo Door | 3 runes; exit door socket rune_a | Single run: arm Courier (ECHO-06 rings rune_a and rune_b), Nivo slides through rune_c and the opened Echo Door to exit | courier | STB-020 · MUS-005 + MUS-013 |
| LVL-03-06 | Hall of Motion | Expert / Finale | two ancient echoes + collapsing bridge | 3 runes + 1 plate | Run 1: boost across collapsing bridge, hit rune_c, stop on pad A; Run 2: arm elk (ECHO-07 holds far plate through the closed door) and courier (ECHO-08 rings rune_a, rune_b); Nivo takes the reopened route through the door (plate_a held by elk) to exit | elk + courier | STB-023, STB-024 · MUS-005 + MUS-011 + MUS-014 |
| LVL-04-01 | The Heartroad | Medium / Standard | rotator + mover + self-echo | 1 rune + 1 plate | Run 1 records a slide to plate_a pad; tap rotator and mover to their open states; arm echo; Run 2 rides the mover across the gap, hits rune_a, reaches exit while ghost holds plate_a | slab | STB-026 · MUS-006 + MUS-014 |
| LVL-04-03 | The Frozen Wave | Hard / Standard | avalanche + collapse + waterfalls | 2 runes + 1 plate | Run 1: hit rune_a (melts waterfall_a) and stop on plate_a pad, slab recorded; Run 2: arm slab + avalanche (ECHO-09); boost across collapsing bridge after the sweep, through the melted waterfall, hit rune_b, exit | slab + avalanche | STB-028 · MUS-006 + MUS-011 + MUS-014 |
| LVL-04-04 | The Long Night | Relax / Relief | calm echo-bridge stage | 1 rune + 1 plate | No collapse or hazards beyond snowbanks; record echo to plate_a pad, arm slab + elk (ECHO-10 walks two Echo Bridges), follow the lit bridges to rune_a and exit while ghost holds plate_a | slab + elk | STB-029 · MUS-006 + MUS-013 |
| LVL-04-05 | What Lies Beneath | Expert / Standard | full combination | 1 rune + 2 plates (double door) | Run 1: record a slide to the near plate_a pad; arm slab + courier (ECHO-11 holds far plate_b through the closed door); Run 2: boost → barrier → collapsing bridge → door opened by both plates → rune_a → exit | slab + courier | STB-030 · MUS-006 + MUS-011 + MUS-013 + MUS-014 |

## 6. Content pipeline

- **Authoring:** stages are authored as `stage-schema/1` JSON with a Unity editor inspector (`StageAuthoringTool`, `GAME-STAGE-01`) that draws the grid, places objects with drop-downs, shows an Echo timeline editor, and runs "Validate + Simulate" before saving. Templates: `Tutorial` (wide pads, one element), `Two-run echo` (slab/plate/pad layout from LVL-02-01), `Timeline` (fountain + zone from LVL-03-02).
- **Validation per stage:** (1) schema/field validation, (2) deterministic solver replay of `solution.steps`, (3) exit seals met at exit tick, (4) 3 shards reachable or explicitly optional-reachable, (5) hints match the solution, (6) human play check on two device classes.
- **Rejection criteria:** unsolvable; solution depends on a single tick (window < 6 ticks at the critical moment); ambiguous visual read; requires > 1440 ticks; hint mismatch; duplicate idea with an earlier stage; shard unreachable; exceeds expected time by > 40 % in two consecutive playtests.
- **Production rate estimate:** 2 stages per week per designer once the tool exists (`ASM`); 24 stages ≈ 12 weeks of content production inside the 14–18 week schedule (`ASM-015`).
- **Versioning and rollback:** stage data carries `schema_version`; a bad stage can be rolled back by reverting its JSON file (no server delivery — premium offline game, `ASM-003`). App updates include a migration note and a full solver re-run.
- **Quality bar for release:** all 24 stages pass the automated solver and the content checklist; 10 samples match this document; no open P1 content defect.

## 7. Post-launch content

`N/A — premium one-off release (ASM-003); no live-ops or content-update plan is active.` Optional update backlog (updates 1–3) is listed in `release-legal.md` §2 as non-committed ideas only (e.g., 6 bonus stages, Echo Shard challenges, art gallery) and requires a separate business decision (`OQ-002`).

## 8. Acceptance criteria

- [x] Every stage has an ID, tier, type, intended solution and (where applicable) N/A star thresholds recorded (`DEC-010` — no stars).
- [x] Every launch stage passes the automated solver/replay **or** its validation status is honestly recorded: all 24 stages are specified; machine validation is `HOLD` until the Unity build and solver exist (`REQ-026`; `test-notes.md` §6).
- [x] The Standard sample count (5–10) is met: 10 stages specified in full (§4).
- [x] Every hint solution matches the stage data (§4–§5; solver check `HOLD`).
- [x] Difficulty curve shows sawtooth ramps and relief stages (§1–§2).
- [x] No stage requires a paid hint or purchase (no purchases exist).
- [x] Relief stages have no fail state (no stage has one).
- [ ] Every stage's target duration is validated in playtest within tolerance — `HOLD` (no playtest yet; Gate 4).
- [x] All content units are checked for solvability, soft locks and broken data — design-level check complete; machine check `HOLD` (`REQ-026`).
