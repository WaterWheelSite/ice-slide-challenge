# QA, Test Cases and Playtesting — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/qa-and-playtesting.md`. Gate definitions, prototype pass thresholds, P0–P3 priority and release rules are owned by `references/quality-gates-and-validation.md`. Requirements: `registers/requirements.md`; traceability: `registers/traceability.csv`; preset rules: `references/classification-and-module-routing.md`.

Preset: **Standard**. Traceability level: core requirements (Gate 5). Simulators: **N/A — no economy and no ads exist (`ASM-003`)**.

Legend: Type `M` manual, `A` automated, `B` both. Platforms: `AND` Android, `iOS`, `DESK` Windows/macOS desktop. All test cases are **specified but not yet executed on a build** — Gate 4 and Gate 6 status are `HOLD` (§6–§7).

## 1. Test cases

### 1.1 UI, navigation and screens (`TC-UI-*`, 14)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-UI-001` | REQ-011, REQ-020 | SCR-BOOT-01, SCR-MENU-01..03, SCR-SYS-01..07, SCR-PLAY-01..07, SCR-TUT-01 | UI | Fresh install, staging build | Launch; visit every screen via its documented path (`screens-and-ui.md` §1); press Back from each | Every screen opens with specified layout/elements/states; Back closes top popup then parent; Android back in gameplay opens Pause; deep sequence Map→Card→Back→Archive→Back returns to correct parent | B | P0 | AND, iOS, DESK |
| `TC-UI-002` | REQ-011, REQ-020 | SCR-PLAY-02, SCR-SYS-01, SCR-MENU-02, SCR-MENU-01 | UI | In LVL-01-01 | Continue → Stage → Pause → Quit to Map; complete LVL-01-01; relaunch app | Completed stage stays solved; unfinished attempt restarts from the beginning on next Begin; Menu Continue opens next unsolved stage card | M | P0 | AND, iOS, DESK |
| `TC-UI-003` | REQ-012, REQ-014 | All navigation buttons | UI | Any menu/stage | Rapidly double-tap every navigation button (Next, Continue, Begin, Back, Pause, Quit, Confirm) 5× within 300 ms | Exactly one navigation per press burst; no duplicate scene loads or stacked overlays | M | P1 | AND, iOS, DESK |
| `TC-UI-004` | REQ-020 | SCR-PLAY-02, SCR-SYS-01 | UI | Active stage mid-plan and mid-run | Send app to background / Home / switch app; wait 30 s; return | Auto-pause (`SYS-006r`), exact tick/state restored, music ducks while away, input re-enabled after 150 ms | M | P0 | AND, iOS, DESK |
| `TC-UI-005` | REQ-012 | SCR-SYS-01, SCR-SYS-05, SCR-PLAY-06, SCR-MENU-01 | UI | On Menu, Stage, Pause, Final Decision | Press Android back / Esc on each; dismiss dialogs | Gameplay → Pause; Pause → Resume; Menu → Exit confirm (Stay keeps state); Final Decision Back = Not yet with choice undecided | M | P1 | AND, DESK |
| `TC-UI-006` | REQ-014, REQ-020 | SCR-SYS-05, SCR-PLAY-05, SCR-SYS-01 | UI | Stage with hint panel and pause | Open hint panel, pause, confirm dialog, toast; attempt to tap behind modals | Only topmost modal accepts input; focus trapped in modal and restored on close; toasts never block input; only one dialog at a time | M | P1 | AND, iOS, DESK |
| `TC-UI-007` | REQ-017, REQ-018, REQ-019 | SCR-SYS-02, SCR-SYS-03 | UI | Fresh profile | Change every setting; force-quit and relaunch; Restore defaults | Changes apply live and persist; Restore defaults restores documented defaults (Music/SFX/UI 80 %, Haptics off, Reduced motion off, High contrast off, Palette Default, Captions on, Text 100 %); consent persists | M | P1 | AND, iOS, DESK |
| `TC-UI-008` | REQ-017 | All screens | UI | Any build | Measure every interactive bound from layout report | Every interactive element ≥ 96×96 px at 1080p with ≥ 8 px gaps; primary actions in lower third on phone landscape | A | P1 | AND, iOS, DESK |
| `TC-UI-009` | REQ-017, REQ-018 | All 19 screens | UI | Build with layout capture | Capture every screen at 7 matrix cases × text 100 %/150 % | No overlap or clipping; all actions reachable; safe-area respected; letterbox outside 16:9–21:9 uses `--bg-deep`; 150 % readable without losing actions | B | P1 | AND, iOS, DESK |
| `TC-UI-010` | REQ-018, REQ-019 | SCR-MENU-01..03, SCR-SYS-01..06, SCR-PLAY-01..07 | UI | Desktop build, mouse unused | Complete navigation and solve LVL-01-01 and LVL-02-01 keyboard-only | Logical focus order; visible focus ring; no focus trap outside modals; every action reachable | M | P1 | DESK |
| `TC-UI-011` | REQ-022 | SCR-SYS-03, SCR-SYS-02 | UI | Fresh install | Open Settings → Privacy & Consent; compare button sizes; decline; relaunch; accept; withdraw | Buttons identical size/style; default off; decline/withdraw leave play identical and queue empty; choice persists | M | P0 | AND, iOS, DESK |
| `TC-UI-012` | REQ-025 | SCR-MENU-03, SCR-PLAY-03 | UI | Empty archive; then 3 discovered memories | Open Archive; select, replay, Back | Empty-state text shown; locked entries show frosted silhouette + "Not yet remembered" (no shaming); unlocked replay without re-firing discovery; Back returns correctly | M | P2 | AND, iOS, DESK |
| `TC-UI-013` | REQ-011, REQ-015, REQ-016 | SCR-PLAY-04, SCR-PLAY-07, SCR-PLAY-06, SCR-MENU-03 | UI | Chapters 01–04 progressed; final choice confirmed | Complete stages/chapters; confirm a final choice; revisit | Stage Complete truthful; chapter card appears at boundaries; epilogue matches choice; choice locked; Archive shows both epilogue cards with chosen marked "Your ending" | M | P1 | AND, iOS, DESK |
| `TC-UI-014` | REQ-013 | SCR-SYS-06, SCR-TUT-01 | UI | `tutorial_complete = true` | How to Play → Show tips again → enter LVL-01-01 | Coach tips reappear; progress, archive and solved stages unchanged; finish → prompts stop | M | P2 | AND, iOS, DESK |

### 1.2 Input (`TC-INP-*`, 6)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-INP-001` | REQ-002 | CTRL-01, OBJ-028, ANM-OBJ-023/024 | Input | LVL-01-01, Nivo on grip pad | Drag 10 px (release); drag 100 px at 30° and release; drag past max power; check reticle/arc and launch velocity | < 16 px drag ignored with tick cue; ≥ 16 px aims; power maps 350–1250 px/s; launch velocity matches shown aim within tolerance; feedback ≤ 100 ms | M | P0 | AND, iOS, DESK |
| `TC-INP-002` | REQ-002, REQ-018 | CTRL-12 | Input | LVL-01-01 on desktop | Aim with ←/→ (5° steps), ↑/↓ (5 % steps), Space launch; gamepad left stick + A; numeric sliders visible in Settings → Controls | Elevation/power change in exact steps; launch matches readout; numeric sliders control the same values | M | P1 | DESK |
| `TC-INP-003` | REQ-007, REQ-008 | CTRL-02, OBJ-020 | Input | LVL-02-04 in Plan Mode | Tap rotator twice within 100 ms; tap again after 200 ms; tap non-player device | Toggle applies once per ≥ 150 ms; visual tween reverses correctly; locked cue for non-configurable device | M | P1 | AND, iOS, DESK |
| `TC-INP-004` | REQ-008, REQ-009 | CTRL-03, OBJ-013, OBJ-014 | Input | LVL-02-01 with recording; fresh slab | Tap slab with recording; tap slab without recording; arm a third echo on a stage with 2 sources | Recording slab arms; empty slab rejected with "no memory yet" cue; third source cannot be armed (soft cue); debounce 150 ms | M | P1 | AND, iOS, DESK |
| `TC-INP-005` | REQ-012, REQ-014 | CTRL-04..07, CTRL-11 | Input | Stage with ≥ 2 plan actions and one run | Undo (Z), Restart (R), Hint (H), Pause (Esc), Fast-forward (F) with keyboard; same with touch buttons; Undo during run | Each intent maps exactly; Undo disabled during run and with empty history; Restart instant (no confirm); debounce respected | M | P1 | AND, iOS, DESK |
| `TC-INP-006` | REQ-002 | CTRL-01, CTRL-02, CTRL-03 | Input | Plan Mode and Run Mode | Aim into the surface; tap stage device during Run; tap outside during aim; open pause then tap stage | Aim clamps to elevation 0–180° above surface; Run mode ignores stage taps (shows RUN pulse); modal blocks world input | M | P1 | AND, iOS, DESK |

### 1.3 Gameplay, physics, echo rules, stages and tutorial (`TC-GP-*`, `TC-DAT-*`, `TC-TUT-*`, 31)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-GP-001` | REQ-010 | GAME-SLIDE-01, GAME-DEVICE-01, GAME-ECHO-01 | Gameplay | 10 documented stage/launch states (LVL-01-01, 01-04, 02-01, 02-04, 03-01, 03-02, 03-04, 03-05, 04-02, 04-06) | Replay each launch 100× in EditMode; serialize per-tick state hashes; repeat on low-end Android and desktop | 100 hashes per state byte-identical on each device; identical across the two device classes | A | P0 | AND, DESK |
| `TC-GP-002` | REQ-001, REQ-003 | OBJ-007, GAME-SLIDE-01 | Gameplay | Physics fixture | Slide Nivo down `/` and `\` slopes, up a slope, and launch off a ramp | Downhill acceleration matches `g·sin45°`; uphill decelerates; airborne path is parabolic; landing projects velocity onto tangent | A | P0 | Editor + AND, DESK |
| `TC-GP-003` | REQ-001 | GAME-SLIDE-01 | Gameplay | Fixture | Apply boost/slope to exceed `v_max` | Speed clamps to 1500 px/s after every substep; never exceeds | A | P0 | Editor |
| `TC-GP-004` | REQ-001, REQ-005 | OBJ-002..005, OBJ-007 | Gameplay | Fixture with each surface | Slide across slow snow, grip slab, boost crystal (both `boost_dir`), slick ice; sample material boundaries | Slow decel 1400 px/s² and rest < 30 px/s; grip stops at first tick centre enters grip tile; boost 1600 px/s² along `boost_dir`; ice friction 0 | A | P0 | Editor |
| `TC-GP-005` | REQ-003 | OBJ-006, OBJ-008 | Gameplay | Curve fixture (4 orientations) and ice wall fixture | Strike each curve orientation and ice wall at speeds 300–1500 px/s | Elastic reflection `e=1.0`; speed preserved; expected exit direction per geometry; no tunnelling at 1500 px/s (2 substeps) | A | P0 | Editor + AND |
| `TC-GP-006` | REQ-006 | OBJ-010 | Gameplay | Barrier fixture | Hit barrier at 400, 450 and 500 px/s normal speed; hit again after shatter | 400 reflects elastically and stays; 450 and 500 shatter, Nivo speed ×0.85, barrier persists broken until restart; Undo restores | A | P0 | Editor |
| `TC-GP-007` | REQ-012 | OBJ-009, OBJ-026, GAME-SLIDE-01 | Gameplay | Fixture with rock wall, chasm, out-of-bounds | Drive Nivo into each hazard; observe return | Catch triggers; 30-tick reform at last-grip spot; state `GRIPPED`; persistent state kept; no fail screen | A | P0 | Editor + AND |
| `TC-GP-008` | REQ-001, REQ-012 | GAME-SLIDE-01 | Gameplay | Fixture | Slide on flat ice forever; rest on slow snow below threshold; grip on pad | Flat ice never rests → 1440-tick timeout → safe-return; slow-snow rest → safe-return (not a grip spot); grip rest ends run normally | A | P0 | Editor |
| `TC-GP-009` | REQ-006 | OBJ-011 | Gameplay | Fixture with rune and echo source | Overlap rune with Nivo; reset; overlap with ghost; reset; Undo after latch | Latches ON on first overlap by either; persists across runs; ghost triggers too; cleared by restart; Undo restores pre-latch state | A | P0 | Editor |
| `TC-GP-010` | REQ-006, REQ-008 | OBJ-012 | Gameplay | Fixture with plate | Hold with Nivo; leave; hold with ghost; leave | Active only while centre inside rect expanded by 26 px; releases on leave; holder glyph correct | A | P0 | Editor |
| `TC-GP-011` | REQ-008 | OBJ-013, GAME-ECHO-01 | Gameplay | LVL-02-01 fixture | Run across slab to rest; arm and launch; run across slab again; restart | First crossing run stored (launch position tick 0 to end); latest overwrites; rest recording holds final position; catch recording ghost vanishes at catch tick; restart clears; Undo restores | A | P0 | Editor + AND |
| `TC-GP-012` | REQ-008, REQ-010 | OBJ-029, GAME-ECHO-01 | Gameplay | Ghost fixture | Replay a ghost whose path passes through closed door, rock, hazard zone, shard, barrier, collapsing bridge | Ghost ignores all physical solids/hazards/triggers except plates, runes, echo-bridge sensors, door sockets; does not collect shards or trigger bridges/barriers | A | P0 | Editor |
| `TC-GP-013` | REQ-008, REQ-009 | OBJ-013..016, GAME-ECHO-01 | Gameplay | Stage with 2 armed echoes; stage with switch-triggered fountain | Launch with armed echoes; observe tick-by-tick playback; check timeline > 1440 rejection | Playback positions match recording/timeline per tick; armed echoes start at tick 0; switch-triggered fountain starts at trigger tick; timeline > 1440 rejected by validator | A | P0 | Editor |
| `TC-GP-014` | REQ-009 | OBJ-017, OBJ-018 | Gameplay | LVL-03-01, LVL-03-04 fixtures | Check echo bridge solidity while echo overlaps sensor; door state per socket combination | Bridge solid only during echo overlap; door solid unless all sockets active; opens/closes at exact ticks; two-echo lock opens only with both held | A | P0 | Editor |
| `TC-GP-015` | REQ-007 | OBJ-019, OBJ-020 | Gameplay | Rotator/mover fixture | Player-toggle rotator; switch-linked rotator and mover; stand Nivo on moving/rotating platform | Player toggle instant in logic; switch-linked motion 48 ticks (rotator) / 384 px/s (mover); carried position/velocity matches rule table | A | P0 | Editor |
| `TC-GP-016` | REQ-007 | OBJ-021 | Gameplay | Waterfall fixture with linked rune (normal and `invert`) | Hit rune; reset; rune OFF initially | Frozen solid (elastic) while linked rune OFF; non-solid while ON; invert flag reverses | A | P1 | Editor |
| `TC-GP-017` | REQ-007 | OBJ-022 | Gameplay | LVL-03-05 fixture | Touch collapsing bridge with Nivo at tick T; stay on it; ghost crosses it | Countdown 48 ticks from first Nivo contact; ghost does not trigger; falls at T+48; Nivo still on it → catch; stays fallen until restart | A | P0 | Editor |
| `TC-GP-018` | REQ-011 | OBJ-023, GAME-DEVICE-01 | Gameplay | Exit fixture | Touch exit with all seals active; with one seal missing; simultaneous catch and exit | Win when all `exit_seals` active at exit tick; sealed nudge and rest on pad otherwise; win resolves before catch on same tick | A | P0 | Editor |
| `TC-GP-019` | REQ-006 | GAME-DEVICE-01, reward-map | Gameplay | Multi-event chain fixture | Trigger 2, 3, 5 distinct chain events in one run; repeat same event; end run and relaunch | Each distinct event counts once per run; step mapping 1–4 by count; counter resets at launch; no score/currency produced | A | P1 | Editor |
| `TC-GP-020` | REQ-006, REQ-024 | OBJ-024 | Gameplay | Stage with 3 shards | Collect shards with Nivo; try with ghost; restart; Undo | Nivo collects on overlap (radius 40 px), persists, ghost cannot collect; reset/Undo rules hold; archive count updates after completion | A | P1 | Editor + AND |
| `TC-GP-021` | REQ-012 | CTRL-04, CTRL-05, GAME-CORE-01 | Gameplay | Stage with ≥ 5 actions and persistent progress | Perform actions; Undo repeatedly; restart; check max 30 snapshots | Undo restores full snapshot (latches, shards, broken barriers, collapsed bridges, recordings, Nivo pos) and returns to Plan; oldest dropped at 30; restart resets everything ≤ 0.6 s | A | P0 | Editor + AND |
| `TC-GP-022` | REQ-026 | GAME-SOLVER-01, 10 sample stages, 14 other stages | Gameplay | Stage JSON files, build present | Run solver over `solution.steps` for all 24 stages; compare hints; check shards | Every stage completes within 1440 ticks with exit seals met; hint tiers match solution; shards reachable or explicitly optional-reachable; **execution `HOLD` until build** | A | P0 | Editor/CI |
| `TC-GP-023` | REQ-009 | OBJ-015, OBJ-025, ECHO-02/05/09 | Gameplay | Avalanche stage fixture | Overlap sweep zone inside vs outside active ticks; use shelter gap | Catch only while active interval holds; safe before/after and in shelter | A | P0 | Editor |
| `TC-GP-024` | REQ-001, REQ-003 | GAME-SLIDE-01 | Gameplay | Push/mover timing fixture | Ride a switch-linked mover, jump from a rotator, land on a small pad | Carry rule adds platform displacement before collision; landing tolerance matches rule table; no jitter/tunnelling | A | P1 | Editor |
| `TC-DAT-001` | REQ-026 | GAME-STAGE-01 | Data | All 24 stage JSON | Run schema validator | All pass: `stage-schema/1`, 24×11 grid, allowed chars, in-bounds objects, uids unique, 3 shards, 3 hints, exit and seals resolve, echo sources ≤ 2 | A | P0 | Editor/CI |
| `TC-DAT-002` | REQ-011, REQ-015 | id-registry, narrative, levels | Data | Package files | Cross-check IDs: LVL, STB, ECHO, CHAR, MUS, SCR | Every referenced ID resolves in `registers/id-registry.md`; no duplicates or orphans | A | P1 | CI |
| `TC-DAT-003` | REQ-026 | GAME-SOLVER-01 | Data | Build present | Run content pipeline validation (solver + hints + shards) in CI | CI fails on any unsolved stage/data error; **execution `HOLD` until build** | A | P0 | CI |
| `TC-TUT-001` | REQ-013 | TUT-001..016, SCR-TUT-01 | Tutorial | Fresh save | Play LVL-01-01..LVL-02-04 with coach on | Prompts appear in documented order at relevant moments; auto-advance on taught action; never blocks input | M | P1 | AND, iOS, DESK |
| `TC-TUT-002` | REQ-013 | TUT-*, GAME-TUT-01 | Tutorial | Fresh save | Tap Skip tips during LVL-01-01; relaunch; Settings → Show tips again | Prompts stop and flag saves; tips reappear on next stage after reset; progress/archive unchanged | M | P1 | AND, iOS, DESK |
| `TC-TUT-003` | REQ-013 | ANM-TUT-004 | Tutorial | LVL-01-01 | Stay idle 8 s / make 3 ignored inputs; wait for nudge | Gentle nudge appears once per condition; no penalty, no timer | M | P2 | AND, iOS, DESK |
| `TC-TUT-004` | REQ-013, REQ-018, REQ-019 | SCR-TUT-01 | Tutorial | Fresh save with sound off + reduced motion + text 150 % | Play LVL-01-01 and LVL-02-01 | Coach readable, static outlines, keyboard glyphs, no blocked input | B | P1 | AND, DESK |

### 1.4 Save, progression, platform and errors (`TC-SAV-*`, `TC-PRG-*`, `TC-PLT-*`, `TC-ERR-*`, 16)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-SAV-001` | REQ-020 | GAME-SAVE-01 | Save | Fresh save | Complete a stage, collect shards, change settings, trigger story beats, pause; force-quit and relaunch | All saved fields restore exactly; `schema_version` 1 valid | A | P0 | AND, iOS, DESK |
| `TC-SAV-002` | REQ-020 | GAME-SAVE-01 | Save | Fixture | Kill app during save write (injected delay); relaunch | Main or backup loads; no corruption; progress from last completed save intact | A | P0 | AND, DESK |
| `TC-SAV-003` | REQ-020 | GAME-SAVE-01, SCR-SYS-07 | Save | Corrupt main save; corrupt main + backup | Launch with corrupt main; launch with both corrupt | Backup loads and `.corrupt` kept; both corrupt → `SCR-SYS-07` with plain language, no crash, file not deleted before choice | B | P0 | AND, iOS, DESK |
| `TC-SAV-004` | REQ-020 | GAME-SAVE-01 | Save | Storage nearly full | Toggle settings rapidly 20×; simulate write failure | Debounced writes; failure handled gracefully, previous save intact, `ANL-023` logged sanitised | A | P1 | AND, DESK |
| `TC-SAV-005` | REQ-020 | GAME-SAVE-01 | Save | v0 fixture save; future-version save | Load v0 and migrate; load version 99 | v0 migrates to v1 with defaults; future version rejected safely to backup/fresh | A | P1 | Editor |
| `TC-SAV-006` | REQ-020 | GAME-SAVE-01 | Save | Fresh install | Reinstall app; change device clock ±30 days | Fresh save after reinstall (stated); clock changes affect nothing (no timed systems) | M | P2 | AND, iOS, DESK |
| `TC-PRG-001` | REQ-011 | GAME-SAVE-01, SCR-MENU-02 | Progression | Fresh save | Try locked LVL-01-02; complete LVL-01-01; retry | Locked node shows locked cue; next stage unlocks after completion; saved | M | P0 | AND, iOS, DESK |
| `TC-PRG-002` | REQ-011, REQ-015 | SCR-PLAY-07, SCR-PLAY-06 | Progression | Complete chapters 01–03 | Finish each chapter's last stage; advance cards | Chapter card shows; next chapter unlocks only after closing card Continue | M | P1 | AND, iOS, DESK |
| `TC-PRG-003` | REQ-024 | OBJ-024, SCR-MENU-03 | Progression | Save with zero shards | Complete all 24 stages without collecting shards; open Archive | Story completes with 0 shards; Archive shows 0/72 and per-stage counts; no nagging | B | P1 | AND, iOS, DESK |
| `TC-PRG-004` | REQ-015, REQ-016 | SCR-PLAY-06, SCR-PLAY-07, SCR-MENU-03 | Progression | LVL-04-06 solved | Choose A or B; confirm; finish; revisit Archive | Choice locked in save; epilogue matches; both epilogue cards visible after completion with chosen marked | M | P1 | AND, iOS, DESK |
| `TC-PLT-001` | REQ-020 | GAME-CORE-01 | Platform | Android device | Home, back, lock screen, rotation lock, low-memory kill, notification interruption | Auto-pause + save; resume exact; back rules; no crash | M | P0 | AND |
| `TC-PLT-002` | REQ-020 | GAME-CORE-01 | Platform | iOS device | Silent switch, background, memory warning, call interruption | Audio respects silent switch; pause/save/resume exact; no crash | M | P1 | iOS |
| `TC-PLT-003` | REQ-023 | GAME-UI-01, GAME-CORE-01 | Platform | Desktop build | Resize 1280×720 → 2560×1440, focus loss/regain, keyboard-only pause/resume | Layout reflows without overlap; focus loss pauses and ducks audio; resume clean | M | P1 | DESK |
| `TC-PLT-004` | REQ-017, REQ-023 | SafeAreaRoot | Platform | Notched/punch-hole phone + tablet | Run all screens; inspect safe-area insets | HUD/panels never under notch/system bars; gameplay letterboxes cleanly | M | P1 | AND, iOS |
| `TC-ERR-001` | REQ-018, REQ-020 | GAME-UI-01, ERR-UI-001 | Error | Build with a missing string key fixture | Open the affected screen | Fallback to key text; no crash; sanitised error logged | A | P2 | Editor |
| `TC-ERR-002` | REQ-020 | GAME-AUDIO-01, ERR-AUDIO-001, GAME-ANALYTICS-01 | Error | Simulate unavailable audio device / analytics queue overflow | Boot and play; inspect logs/queue | Silent audio no-crash; queue drops oldest at 500; logs contain only `ERR-*` codes, no PII/paths | A | P2 | Editor |

### 1.5 Animation, audio and haptics (`TC-ANI-*`, `TC-AUD-*`, 16)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-ANI-001` | REQ-018, REQ-019 | ANM-UI-001..030, all widgets | Animation | Every screen | Exercise each component state; capture clips/frames | Idle, press-down (≤ 60 ms, moves by bevel), release spring, disabled, focus ring, locked wiggle, success flash, error shake play with specified durations | B | P1 | AND, iOS, DESK |
| `TC-ANI-002` | REQ-011 | ANM-MAP-001..006 | Animation | Map states | Unlock/complete nodes, unlock chapters, open map, open popup | Map animations play per table; ambient loop pauses on popup/pause/background | M | P2 | AND, iOS, DESK |
| `TC-ANI-003` | REQ-006, REQ-007, REQ-008 | ANM-OBJ-001..030 | Animation | Stages covering every object | Trigger each object state change | Each object's idle/action/remove animation plays; interrupt ends in deterministic state | B | P1 | AND, iOS, DESK |
| `TC-ANI-004` | REQ-019 | ANM-CHAR-001..023 | Animation | Character sheets imported | Inspect frame counts, grid, pivot, loop flags; play each in game | Sheet layout matches `animation-audio.md` §2.4 exactly; loops seamless; no missing frames | A | P1 | Editor + AND |
| `TC-ANI-005` | REQ-018 | ANM-VFX-001..012, DM-005..026 | Animation | Reward fixtures | Trigger chain steps 1–6, stage complete, milestones; measure timings/hex/flash | Colours, hex values, durations and pitch steps match `reward-map.md` §1; ≤ 3 flashes/s; no back-to-back 4–6 without quiet dip | B | P0 | Editor + devices |
| `TC-ANI-006` | REQ-018 | All ANM/DM rows | Animation | Reduced motion ON | Run reduced-motion playthrough; compare each row | All shake/slow-mo/parallax/zoom/flash/bounce removed; static substitutes shown; mechanics unchanged | B | P0 | AND, iOS, DESK |
| `TC-ANI-007` | REQ-018 | ANM-AMB-001..016, ANM-CAM-001 | Animation | Stage with ambient layers | Open popup, pause, background, move layer off-screen | Ambient loops and camera pan pause/resume per spec; reduced motion shows fixed whole-stage camera | M | P2 | AND, DESK |
| `TC-ANI-008` | REQ-018 | ANM-VFX-001..006 | Animation | Stage fixture | Trigger hits rapidly; measure screen shake/zoom/slow-mo | Shake 4–6 px, slow-mo 0.35× 600 ms capped; disabled under reduced motion; no stacking beyond spec | B | P1 | Editor + AND |
| `TC-AUD-001` | REQ-019 | Mixer groups, SFX-UI/MUS | Audio | Build with audio | Change sliders to 0/50/100; inspect mixer | Groups follow Music/SFX/UI sliders; Mute all silences; values persist | M | P1 | AND, iOS, DESK |
| `TC-AUD-002` | REQ-019 | SFX-UI-001, SFX-CHAR-001..019, SFX-OBJ-001..028 | Audio | Stage fixture | Repeat taps/launches/landings 20×; inspect variants/pitch | Variants rotate without immediate repeat; pitch variation within ±2–4 %; no clipping | A | P2 | Editor |
| `TC-AUD-003` | REQ-006 | SFX-OBJ-002, SFX-OBJ-012 | Audio | LVL-01-06 chain fixture | Trigger chain steps 1–4 and run end/relaunch | Pitch climbs G4→A4→B4→D5; resets on chain end | A | P2 | Editor |
| `TC-AUD-004` | REQ-019 | MUS-001..014 | Audio | Each screen/stage | Enter/exit chapters, arm echoes, start runs, complete stages | Adaptive layers enter/exit per `animation-audio.md` §3.2 with crossfades; no wrong-chapter ambient | M | P1 | AND, iOS, DESK |
| `TC-AUD-005` | REQ-019 | MUS-007..009 | Audio | Stage solve/milestone | Solve stage; complete chapter | Quiet dip 200/300 ms before stinger; music ducks −8 dB; resumes after | A | P2 | Editor |
| `TC-AUD-006` | REQ-019 | All SFX/MUS, SCR-SYS-02 | Audio | Fresh save, mute all ON | Play tutorial + CH-01; solve LVL-02-01 and LVL-03-04 with sound off | Whole flow completable; each cue has its visual/text substitute; captions on | M | P0 | AND, iOS, DESK |
| `TC-AUD-007` | REQ-019 | GAME-AUDIO-01 | Audio | Dense stage + rapid events | Trigger > 24 concurrent sounds; check priorities/steal | Voice limit 24 enforced by priority; no clipping/overload | A | P2 | Editor + AND |
| `TC-AUD-008` | REQ-019 | GAME-AUDIO-01 | Audio | Device | Call/notification/background/silent switch; loop points | Audio pauses/ducks and restores; loops seam-free | M | P1 | AND, iOS, DESK |

### 1.6 Accessibility (`TC-A11Y-*`, 15)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-A11Y-001` | REQ-017 | `screens-and-ui.md` §5.1 tokens | A11y | Any build | Run contrast checker on all text/background and essential UI pairs | Normal text ≥ 4.5:1; large text and essential UI ≥ 3:1 | A | P0 | Editor |
| `TC-A11Y-002` | REQ-017 | `art-assets.md` §4 kit | A11y | Visual capture of all surfaces/echo/device states | Apply protanopia, deuteranopia, tritanopia simulation | Every pair distinguishable by more than colour (glyph/pattern visible) | B | P0 | Editor |
| `TC-A11Y-003` | REQ-017 | OBJ-002..024, legend | A11y | Stage fixtures | Inspect every colour-coded element and the legend overlay | Each has glyph + pattern + label; high-distinction palette swaps colours without losing codes | M | P0 | AND, iOS, DESK |
| `TC-A11Y-004` | REQ-019 | See `TC-AUD-006` | A11y | Mute all | Complete tutorial + CH-01 + LVL-02-01 | Completable with sound off; all cues visual/text | M | P0 | AND, iOS, DESK |
| `TC-A11Y-005` | REQ-018 | ANM-VFX-001..012, ANM-OBJ-018/019, ANM-OBJ-021 | A11y | Flash fixtures | Frame-by-frame flash analysis of every peak effect | ≤ 3 flashes/s; no full-screen white flash | A | P0 | Editor |
| `TC-A11Y-006` | REQ-018 | All ANM/DM rows | A11y | Reduced motion ON | Full reduced-motion playthrough | No shake/slow-mo/parallax/zoom/flash/bounce; static alternatives; game completable | M | P0 | AND, iOS, DESK |
| `TC-A11Y-007` | REQ-017 | All 19 screens | A11y | Text 100 % and 150 % | Capture every screen/modal at both sizes across matrix | No clipping/overlap; actions remain reachable | B | P1 | AND, iOS, DESK |
| `TC-A11Y-008` | REQ-017 | All interactive elements | A11y | Layout report | Measure bounds and gaps; one-hand reach check on 6" phone | ≥ 96×96 px targets; ≥ 8 px gaps; primary actions in lower third | A | P1 | AND, iOS |
| `TC-A11Y-009` | REQ-017 | HAP-001..007, SCR-SYS-02 | A11y | Device with haptics | Check default off; toggle on; trigger haptics | Default off; independent toggle; every haptic has visual + sound fallback | M | P2 | AND, iOS |
| `TC-A11Y-010` | REQ-017 | High-contrast mode | A11y | In stage | Toggle high contrast; view in dim and bright light | 3 px white outlines on gameplay objects, stronger borders; readable | M | P2 | AND, iOS, DESK |
| `TC-A11Y-011` | REQ-019 | Captions toggle, SCR-PLAY-03 | A11y | Fresh save | Verify captions default On; play beats and cues with captions off/on | Default On; beats always text; non-verbal cues tagged when on | M | P1 | AND, iOS, DESK |
| `TC-A11Y-012` | REQ-018 | Keyboard path | A11y | Desktop build | Complete menu, solve LVL-01-01/02-01, consent via keyboard | Full keyboard-only flow with visible focus | M | P1 | DESK |
| `TC-A11Y-013` | REQ-017, REQ-018 | Screen-reader labels | A11y | TalkBack/VoiceOver/NVDA | Walk menu, map, archive, HUD, settings, consent, popups | Every control has label + role; state changes and popup titles announced | M | P1 | AND, iOS, DESK |
| `TC-A11Y-014` | REQ-017 | Pseudo-localization | A11y | Pseudo-locale enabled (35 % expansion) | Walk all screens | No clipping/overflow; actions reachable | B | P2 | AND, iOS, DESK |
| `TC-A11Y-015` | REQ-013, REQ-018 | SCR-TUT-01, SCR-SYS-06 | A11y | Fresh save | Run tutorial standard / sound-off / reduced-motion / keyboard | All modes complete tutorial with accessible prompts | M | P1 | AND, iOS, DESK |

### 1.7 Analytics, ethics, performance and build (`TC-ANL-*`, `TC-ETH-*`, `TC-PRF-*`, `TC-BLD-*`, 17)

| TC ID | REQ ID(s) | Entity IDs | Area | Preconditions | Steps | Expected result | Type | Priority | Platform(s) |
|---|---|---|---|---|---|---|---|---|---|
| `TC-ANL-001` | REQ-022 | GAME-ANALYTICS-01, ANL-001..025 | Analytics | Fresh install (consent off) | Play 10 minutes across menu/stage/settings; inspect queue/adapter | Zero events queued or sent before consent | A | P0 | Editor + AND |
| `TC-ANL-002` | REQ-022 | SCR-SYS-03, ANL-021 | Analytics | Fresh install | Decline consent; play; accept; play; withdraw; inspect queue | Decline = no events; accept = events queued; withdraw deletes queue and stops sending | B | P0 | AND, iOS, DESK |
| `TC-ANL-003` | REQ-022 | ANL-001..025 | Analytics | Consent granted; event-recorder adapter | Trigger all 25 event scenarios; validate payloads | Each fires once with correct parameters, snake_case name, version 1, dedupe key; `session_end` has valid reason | A | P1 | Editor |
| `TC-ANL-004` | REQ-022 | Queue | Analytics | Consent granted; offline | Generate 600 events; reconnect/next launch | Queue caps at 500, drops oldest, retries, no PII in payloads | A | P1 | Editor |
| `TC-ANL-005` | REQ-022 | GAME-ANALYTICS-01 | Analytics | Consent granted | Inspect event catalog | No ad/purchase/notification events exist; no vendor SDK hard-wired; adapter interface only | A | P1 | Editor |
| `TC-ANL-006` | REQ-022 | KPI formulas | Analytics | Fixture event log | Compute each KPI formula from fixture | Results match `analytics-privacy.md` §3 definitions | A | P2 | Editor |
| `TC-ETH-001` | REQ-021 | Build | Ethics | Release build | Inspect manifest/assemblies/UI strings for ad/IAP/purchase/random-reward code | None present; ethics rows EQ-01/02/10 PASS on build | A | P0 | AND, iOS, DESK |
| `TC-ETH-002` | REQ-016, REQ-021 | All screens | Ethics | Release build | Review every screen and copy for purchase prompts, lose screen, guilt/shame, timers, fake scarcity | None found; no lose screen; no countdowns; final decision untimed and equally weighted | M | P0 | AND, iOS, DESK |
| `TC-ETH-003` | REQ-016 | Playtest Round 1/2 | Ethics | 5 target players | Ask Thank You Test ("glad tomorrow?") after prototype and vertical slice | Recorded yes/no ratio; any "no" reasons go to Decision Log | M | P1 | AND, iOS, DESK |
| `TC-PRF-001` | REQ-023 | Worst-case stages LVL-04-06, LVL-03-02 | Perf | Low-end Android release build | Profile 5 min each | ≥ 60 FPS target, p95 frame ≤ 22 ms, never < 30 FPS; draw calls ≤ 80; memory ≤ 650 MB; texture ≤ 96 MB | A | P0 | AND |
| `TC-PRF-002` | REQ-023 | GAME-STAGE-01, GAME-CORE-01 | Perf | Low-end device & mid device | Measure cold start, stage load, restart | ≤ 4.0 s cold start (low-end), stage load ≤ 1.2 s (target 0.8), restart ≤ 0.6 s | A | P1 | AND, iOS, DESK |
| `TC-PRF-003` | REQ-010, REQ-023 | GAME-SLIDE-01 | Perf | Low-end Android + desktop | Replay 10 states 100× on both devices; compare hashes | Identical hashes within and across device classes | A | P0 | AND, DESK |
| `TC-PRF-004` | REQ-023 | Builds | Perf | Release builds | Measure install/build size per platform | Android AAB ≤ 180 MB; iOS ≤ 220 MB; desktop ≤ 250 MB | A | P1 | AND, iOS, DESK |
| `TC-PRF-005` | REQ-023 | Soak | Perf | Low-end Android | 30-minute soak across stages/menus; monitor memory/FPS/temperature | No leaks; FPS stable; memory ±5 %; no thermal crash | A | P1 | AND |
| `TC-PRF-006` | REQ-023 | Gameplay hot path | Perf | Profiler | Measure GC allocations per frame during Run | ≤ 0.5 KB/frame; no per-frame managed allocations in hot path | A | P2 | AND, DESK |
| `TC-BLD-001` | REQ-023 | Debug menu, CI lint | Build | Release build pipeline | Run debug-symbol/string lint; search cheat symbols and debug menu strings | Zero debug/cheat code or strings in release artifacts; CI gate fails otherwise | A | P0 | CI |
| `TC-BLD-002` | REQ-026 | CI pipeline | Build | Source repo | Run full pipeline: compile, EditMode, solver over 24 stages, validation, PlayMode smoke, build, size check | All gates pass; artifacts produced; signing keys absent from repo | A | P0 | CI |

## 2. Coverage map

**Requirement → test IDs:**

| REQ | Tests | REQ | Tests |
|---|---|---|---|
| REQ-001 | TC-GP-002..004, TC-GP-008, TC-GP-024 | REQ-014 | TC-UI-006, TC-INP-005, TC-A11Y-003 |
| REQ-002 | TC-INP-001, TC-INP-002, TC-INP-006 | REQ-015 | TC-UI-013, TC-PRG-002, TC-PRG-004, TC-DAT-002 |
| REQ-003 | TC-GP-002, TC-GP-005, TC-GP-024 | REQ-016 | TC-UI-013, TC-PRG-004, TC-ETH-002, TC-ETH-003 |
| REQ-004 | TC-GP-007, TC-GP-008, TC-GP-024 | REQ-017 | TC-UI-007..009, TC-A11Y-001..003, TC-A11Y-007..010, TC-A11Y-013, TC-A11Y-014 |
| REQ-005 | TC-GP-004 | REQ-018 | TC-UI-007, TC-UI-009, TC-ANI-001, TC-ANI-005..008, TC-A11Y-005, TC-A11Y-006, TC-A11Y-012, TC-A11Y-015, TC-ERR-001 |
| REQ-006 | TC-GP-006, TC-GP-009, TC-GP-010, TC-GP-019, TC-GP-020, TC-ANI-003, TC-AUD-003 | REQ-019 | TC-ANI-001, TC-ANI-004, TC-AUD-001, TC-AUD-004..008, TC-A11Y-004, TC-A11Y-011 |
| REQ-007 | TC-INP-003, TC-GP-015..017, TC-ANI-003 | REQ-020 | TC-UI-001, TC-UI-002, TC-UI-004, TC-UI-006, TC-SAV-001..006, TC-PLT-001..003, TC-ERR-001, TC-ERR-002 |
| REQ-008 | TC-INP-004, TC-GP-010..013, TC-ANI-003 | REQ-021 | TC-ETH-001, TC-ETH-002 |
| REQ-009 | TC-INP-004, TC-GP-013, TC-GP-014, TC-GP-023 | REQ-022 | TC-UI-011, TC-ANL-001..006 |
| REQ-010 | TC-GP-001, TC-GP-012, TC-PRF-003 | REQ-023 | TC-PLT-003, TC-PLT-004, TC-PRF-001..006, TC-BLD-001 |
| REQ-011 | TC-UI-001, TC-PRG-001, TC-PRG-002, TC-DAT-002, TC-ANI-002 | REQ-024 | TC-GP-020, TC-PRG-003 |
| REQ-012 | TC-UI-003, TC-UI-005, TC-INP-005, TC-GP-007, TC-GP-008, TC-GP-021 | REQ-025 | TC-UI-012, TC-UI-013 |
| REQ-013 | TC-UI-014, TC-TUT-001..004, TC-A11Y-015 | REQ-026 | TC-GP-022, TC-DAT-001, TC-DAT-003, TC-BLD-002 |

**Entity families → tests:** screens (all `SCR-*`, `TC-UI-001`); controls `CTRL-01..12` (`TC-INP-001..006`); mechanics `MECH-001..019` and objects `OBJ-001..030` (`TC-GP-002..024`); echo timelines `ECHO-01..11` (`TC-GP-012..014`, `TC-GP-023`, `TC-GP-022`); stages `LVL-*` (`TC-DAT-001..003`, `TC-GP-022`); story beats `STB-*` (`TC-UI-013`, `TC-PRG-002`, `TC-PRG-004`, `TC-DAT-002`); tutorial `TUT-001..016` (`TC-TUT-001..004`); reward `DM-001..026` (`TC-ANI-005`, `TC-ANI-006`, `TC-ANI-008`); screens `SCR-*` layout (`TC-UI-008..010`); animations `ANM-*` (`TC-ANI-001..008`); sounds `SFX-*`/`MUS-*`/`HAP-*` (`TC-AUD-001..008`, `TC-A11Y-009`); analytics `ANL-001..025` (`TC-ANL-001..006`); policy `POL-001..010` (release checklist §6); assets `AST-*` (asset validation in `TC-BLD-002` + `TC-ANI-004`); systems `GAME-*` (`TC-GP-001`, `TC-SAV-*`, `TC-PRF-*`).

## 3. Test techniques, automation and device matrix

- **Techniques:** requirement-based testing, boundary-value analysis (launch speed 350/1250, barrier 449/450/451 px/s, slow rest 29/30/31 px/s, bridge 47/48/49 ticks, echo overlap edge 25/26/27 px, timeout 1439/1440/1441 ticks), equivalence partitioning (surface classes, echo kinds), state-transition testing (`SYS-001..012`), decision tables for consent/analytics rules, negative/error paths, 4 exploratory charters (echo timing clarity, aim feel, hint usefulness, accessibility modes), compatibility matrix, 30-minute soak.
- **Automated:** EditMode tests for `Game.Domain` and save/migration; PlayMode smoke for flows; `GAME-SOLVER-01` stage validation; physics repeatability hash test; analytics recorder adapter; layout/focus checks; performance benchmarks on a profiling build; CI lint for debug symbols.
- **Manual:** feel, aim ergonomics, audio balance, animation polish, tutorial clarity, visual accessibility, store assets, device compatibility, playtest sessions.
- **Device matrix (`ASM`):** low-end Android (2 GB RAM, 720p, Android 9–10), mid Android (4 GB, 1080p, Android 12+), high Android (8 GB, 120 Hz), notched/punch-hole Android, iPhone SE-class (iOS 15+), modern iPhone (notch/Dynamic Island), iPad tablet (4:3), Windows 10 x64 laptop (1280×720 min), macOS 12+ (Apple silicon/Intel). Desktop has no browser build (direct download).
- **Evidence:** each run records build version, device, date, tester, result and screenshots/logs; stored in the team test tracker (not in this repo). Playtest notes contain no personal data.

## 4. Playtest protocol

Gate pass thresholds are owned by `references/quality-gates-and-validation.md`. Standard preset: 2 rounds.

| Element | Round 1 — Prototype (Gate 4) | Round 2 — Vertical slice / content (beta) |
|---|---|---|
| Participants | 5 target players matching the Player Needs Profile (13+, puzzle/adventure players); at least 1 low-skill or accessibility tester | 5–8 target players (include ≥ 2 accessibility or low-skill testers) |
| Materials | Greybox Stages P1 and P2 (§5), placeholder UI `TEMP-ASSET-*` | Vertical slice: CH-01 complete + LVL-02-01/02-04 + settings/consent/archive |
| Consent | Written participant consent; guardian consent + assent for minors; notes without personal data | same |
| Tasks | First 30 seconds; launch & land P1; record/arm echo and solve P2; try undo/restart/hint/pause; end session at Stage Complete | First 30 seconds; play 3 stages; use a hint; change text size/reduced motion; sound-off check; find archive replay; stop at chapter card |
| Observe | Task success, time to first action, hints used, failed runs before win, confusion points, whether they can explain the goal and the echo's role, stopping behaviour | Same + settings discovery, archive use, session length, satisfaction |
| Measures | First-try success; P1/P2 comprehension (yes/no); want-to-play-again (yes/no); enjoyment 1–5; fairness 1–5; Thank You Test (yes/no); echo-comprehension (unprompted yes/no) | Same, plus SUS-style usability 1–5, session time vs ASM-006 |
| Pass criteria | §5 thresholds | Round 2 targets: ≥ 4/5 understand each stage goal unaided; median enjoyment ≥ 4; median fairness ≥ 4; ≥ 4/5 want to play more; session 10–20 min median; no P0/P1 usability blockers |
| Iteration rule | Any failed threshold → design fix + re-test with ≥ 3 new or returning testers before scaling content | Any failed threshold → fix + re-test before launch |

## 5. Prototype scope, protocol and placeholder list (Gate 4)

- **Smallest useful prototype:** Unity 2.5D greybox vertical slice, **Stages P1 and P2 (~6–8 minutes)**, placeholder art (`TEMP-ASSET-*`), built on the full domain simulation (`GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`) so timing and determinism are real.
  - **Stage P1 "First Slide"** = LVL-01-01 layout: start pad → slope → rune → grip pad → exit. Teaches aim-launch, slick ice, slope, grip landing, rune/exit seals.
  - **Stage P2 "The Ice Remembers"** = LVL-02-01 layout: Memory Slab records a slide that ends on a pressure plate; the player arms the slab; the ghost holds the plate while the real Nivo launches from the pad to the exit ledge. Tests the fun and the design risk: the echo is the solution, not a cutscene.
  - Full minimal flow: stage load → pre-stage card → plan/aim/launch → run playback → echo record/arm/replay → undo/restart → pause → stage complete summary → one memory beat (`STB-010`) → next/back.
  - Explicitly **out** of the prototype: other chapters, ancient echoes, rotator/mover/waterfall/collapse, archive, analytics, consent, final decision.
- **Test protocol (Round 1, 5 players, ~40 minutes each):**
  1. Briefing (3 min): "This is an early greybox prototype. You cannot fail; think aloud." Consent form signed; screen recording optional with consent.
  2. Task 1 (P1): "Play this stage and reach the glowing exit crystal. Tell me what you think the ice does." Observe first action, runs, hints, time; no prompting for 90 s, then neutral help if stuck.
  3. Comprehension Q1: "What did you have to do to stop Nivo?" (slick ice/grip pad).
  4. Task 2 (P2): "Solve this stage. You may need the slab. Tell me what you think it does." Observe runs, whether they discover record → arm → split routes.
  5. Comprehension Q2 (twist): "What solved this stage in the end?" (score yes only if they say the echo/ghost held the plate while they took the other route).
  6. Scales: enjoyment 1–5, fairness 1–5, want to play the next stage yes/no, Thank You Test yes/no; short interview on confusion points.
- **Measures and Gate 4 pass thresholds (all `ASM` per `quality-gates-and-validation.md`):** ≥ 4 of 5 understand P1 goal unaided; ≥ 4 of 5 want to play more; median enjoyment ≥ 4/5; median fairness ≥ 4/5; ≥ 4 of 5 explain unprompted that the echo solved P2 (game-specific twist criterion); zero crashes/P0 blockers; input-to-feedback ≤ 100 ms observed/measured on the minimum device class.
- **Placeholder list (`TEMP-ASSET-001..020`) — none may ship in release; mapping to final assets:**

| TEMP-ASSET ID | Prototype placeholder | Replaced by | Notes |
|---|---|---|---|
| `TEMP-ASSET-001` | Slick ice tile (flat light-blue rectangle) | `AST-ENV-017` (CH-01 terrain atlas) | Glyph + pattern required in final |
| `TEMP-ASSET-002` | Slow snow tile (grey rectangle) | `AST-ENV-017` + `AST-OBJ-002` | Only needed if P2 uses it — P1/P2 do not; kept for the vertical slice |
| `TEMP-ASSET-003` | Grip slab tile (teal rectangle) | `AST-ENV-017` + `AST-OBJ-001` | Striped tread + ■ glyph |
| `TEMP-ASSET-004` | Boost tile (violet rectangle) | `AST-ENV-017` + `AST-OBJ-003` | Not needed in P1/P2; slice only |
| `TEMP-ASSET-005` | Slope / curve block (grey polygons) | `AST-ENV-017` + `AST-OBJ-006` | — |
| `TEMP-ASSET-006` | Rock / snowbank block (dark grey) | `AST-ENV-017` + `AST-OBJ-008` | ✕ hatch required in final |
| `TEMP-ASSET-007` | Rune switch (yellow square on/off) | `AST-OBJ-009` / `AST-OBJ-010` | ⬢ glyph |
| `TEMP-ASSET-008` | Memory slab + pressure plate (blue/amber boxes) | `AST-OBJ-013/014`, `AST-OBJ-011/012` | ✺ / ▣ glyphs |
| `TEMP-ASSET-009` | Nivo (orange square with ears + dot eye) | `ANM-CHAR-001..011` sheets | Slide/idle/air/land states needed for feel |
| `TEMP-ASSET-010` | Ghost echo (orange square 60 % alpha) | Nivo sheets + echo shader + `AST-VFX-007` | Must read as translucent |
| `TEMP-ASSET-011` | Exit crystal (cyan diamond) | `AST-OBJ-032` / `AST-OBJ-033` | ✧ glyph |
| `TEMP-ASSET-012` | Echo shard (yellow star) | `AST-OBJ-034` | ✦ glyph |
| `TEMP-ASSET-013` | Aim reticle + power arc (white line/arc) | `AST-UI-033` / `AST-UI-034` / `AST-OBJ-038` | — |
| `TEMP-ASSET-014` | Primary button (grey rounded rect + text) | `AST-UI-005..008` | 9-slice + 2.5D look in final |
| `TEMP-ASSET-015` | Secondary button (outline rect + text) | `AST-UI-009..012` | — |
| `TEMP-ASSET-016` | Panel/popup (dark grey rect) | `AST-UI-001` / `AST-UI-002` | — |
| `TEMP-ASSET-017` | HUD icons (text labels "Undo", "Restart", "Hint", "Pause") | `AST-UI-031` atlas | — |
| `TEMP-ASSET-018` | Background (gradient + few white dots) | `AST-ENV-001..004` | — |
| `TEMP-ASSET-019` | Memory beat card (plain text panel) | `AST-UI-035` + `AST-CHAR-001/002` portraits | — |
| `TEMP-ASSET-020` | Placeholder SFX (single soft beep) | `SFX-CHAR-002/003/005/006`, `SFX-OBJ-002/003/006/012/015`, `SFX-UI-001` | Temporary single tone per event |

- **Gate 4 outcome: `HOLD — awaiting prototype test results`** (`OQ-014`). No prototype build or playtest was produced in this session; no PASS is claimed. The protocol above is ready to run as soon as the build exists.

## 6. Gate 4 / Gate 6 status and release verification (assessed at Checkpoint 3, 2026-12-21)

### 6.1 Gate 4 — Prototype result

| Item | Status |
|---|---|
| Prototype defined | **Yes** — greybox Stages P1 ("First Slide" = LVL-01-01 layout) and P2 ("The Ice Remembers" = LVL-02-01 layout), `TEMP-ASSET-001..020`, full minimal flow (§5) |
| Test protocol ready | **Yes** — Round 1: 5 target players, tasks, measures, thresholds (§4–§5) |
| Prototype build | **Not built** (no Unity project exists yet) |
| Prototype test run | **Not executed** (0 participants) |
| Pass-test result | **HOLD — awaiting prototype test results** (`OQ-014`) |

**Gate 4 outcome: `HOLD — awaiting prototype test results`.** No PASS, REVISE or CANCEL is claimed. To convert: build the greybox prototype on `GAME-SLIDE-01` / `GAME-DEVICE-01` / `GAME-ECHO-01`, run Round 1 with 5 target players per the §5 protocol, record build/device/date/results in the test run log, then set `OQ-014` and this table to PASS (all thresholds met), REVISE (design fix + re-test with ≥ 3 new or returning testers) or CANCEL.

### 6.2 Gate 6 — Release-readiness assessment

**Gate 6 outcome: `HOLD — verification pending`.** Design-stage evidence is complete and consistent; no build, test execution, profiling, playtest, age-rating outcome, legal sign-off or store submission exists. Release readiness is **not** claimed.

| Gate 6 criterion (`references/quality-gates-and-validation.md`) | Status | Evidence / what is needed |
|---|---|---|
| No open P0/P1 defects | `HOLD` | No build exists; 0 defects recorded at design; verify on build (smoke list §7) |
| Build, save/load and upgrade paths validated | `HOLD` | `TC-SAV-001..006`, `TC-PLT-001..003` unexecuted |
| Target aspect ratios, input modes and device classes tested | `HOLD` | `TC-UI-009`, `TC-UI-010`, `TC-PLT-001..004` unexecuted |
| Accessibility and localization requirements met | `HOLD` (design PASS) | `accessibility-localization.md` complete; `TC-A11Y-001..015`, `TC-UI-007..009` unexecuted |
| Privacy, consent, age rating and platform policies reviewed | `HOLD` (policy rows checked) | `POL-001..010` reachability-checked 2026-12-21; privacy notice, IARC rating and legal sign-off pending (`release-legal.md` §5–§6) |
| Analytics and monetization tested if included | Analytics `HOLD`; Monetization `N/A — not included (ASM-003)` | `TC-ANL-001..006` unexecuted |
| Crash, performance and memory budgets met | `HOLD` | `TC-PRF-001..006` unexecuted; budgets in `technical-plan.md` §5 (`ASM`) |
| Store or portal assets and metadata ready if in scope | `HOLD` | Store plan/copy/asset list in `release-legal.md` §3; screenshots/video captured from the release build (`AST-STORE-005..011`); trademark search pending (`RSK-014`) |
| Ethics Audit all PASS (or FIX with owner, date, re-audit) | Design **PASS** (34/34 rows, 0 open FIX); build verification `HOLD` | `ethics-audit.md` §1; build rows `ETH-025`, `ETH-026..031`, `ETH-033` need `TC-ETH-001..003`, `TC-A11Y-*`, `TC-ANL-*` |
| Traceability meets the preset level (Standard: core requirements) | **PASS** | `registers/traceability.csv` 183 rows; all 33 REQ and every ID family resolve |

**Required verification items before release (all currently `HOLD`):**
1. Build the greybox prototype (P1/P2) and run Round 1 (5 players) — Gate 4 outcome (`OQ-014`).
2. Implement the full game; run all 115 test cases (automated + manual) on the device matrix; keep evidence.
3. Run `GAME-SOLVER-01` over all 24 stages; record results (`REQ-026`, `TC-GP-022`, `TC-DAT-003`).
4. Run sound-off, reduced-motion, 150 % text, colour-blind and keyboard-only playthroughs (`TC-A11Y-*`).
5. Flash analysis (`TC-A11Y-005`), repeatability on 2 devices (`TC-PRF-003`), 30-minute soak (`TC-PRF-005`), profiling vs budgets (`TC-PRF-001..004`).
6. Consent/analytics verification (`TC-ANL-001..004`), release build lint (`TC-ETH-001`, `TC-BLD-001`).
7. Round 2 playtest (5–8 players) with Thank You Test responses (`TC-ETH-003`).
8. Licence verification for fonts and Unity packages; trademark/similarity search; legal/privacy sign-off (`release-legal.md` §5–§6).
9. Store assets, metadata, privacy policy URL, age rating submitted.

## 7. Regression smoke list (run on every build)

| # | TC | Check |
|---|---|---|
| 1 | `TC-UI-001` | Every screen opens; back paths work |
| 2 | `TC-UI-004` | Background during stage auto-pauses and resumes exact |
| 3 | `TC-INP-001` | Aim + launch works on touch and mouse |
| 4 | `TC-GP-001` | Determinism hash check (10 states × 20 runs quick mode) |
| 5 | `TC-GP-005` | Curve/wall elastic redirect |
| 6 | `TC-GP-006` | Barrier break threshold |
| 7 | `TC-GP-009` / `TC-GP-010` | Rune latches; plate holds/releases |
| 8 | `TC-GP-011` / `TC-GP-012` | Echo record/arm/replay; ghost interactions |
| 9 | `TC-GP-018` | Exit seals win; sealed nudge |
| 10 | `TC-GP-022` | Solver over sample stages (LVL-01-01, 02-01, 03-04, 04-06) |
| 11 | `TC-SAV-001` / `TC-SAV-003` | Save roundtrip; corrupt main loads backup |
| 12 | `TC-A11Y-006` | Reduced-motion spot check |
| 13 | `TC-AUD-006` | Sound-off spot check (LVL-01-01, 02-01) |
| 14 | `TC-ANL-001` | Zero events pre-consent |
| 15 | `TC-BLD-001` | Debug/cheat symbols absent from release build |

## 8. Acceptance criteria

- [x] Every requirement has priority, acceptance criterion and verification method (`registers/requirements.md`; §2).
- [x] Coverage meets the Standard preset traceability level (core requirements; `registers/traceability.csv`).
- [x] Every test area that applies has actual test cases (§1; 115 TCs).
- [x] Simulators: `N/A — no economy and no ads exist`; no simulator required at Standard preset.
- [x] Playtest rounds, participants, tasks, measures, privacy and iteration rules are set (§4).
- [x] Device matrix and evidence storage are defined (§3).
- [x] Regression smoke list exists (§7); release gate criteria pending execution (§6).
- [x] Gate outcomes recorded honestly: Gate 4 `HOLD — awaiting prototype test results`; Gate 6 `HOLD — verification pending`.
