# ID Registry

Every entity ID in the package resolves here. Status values: `Planned` / `Specified` / `Tested` / `Blocked`.
ID formats are owned by the module that defines the entity; no placeholder IDs are used. Build verification of every `Specified` item is `HOLD` until tests run on a build (`test-notes.md` §6); `Tested` is never claimed without evidence.

## 1. ID families (final, Gate 3/5 complete)

| Family | Format | Owning file | Status | Count |
|---|---|---|---|---|
| Requirements | `REQ-<NNN>` | `registers/requirements.md` | Confirmed (DEC-020) | 33 (`REQ-001`..`REQ-033`; 026 initial + 027–033 added in Gate 3) |
| Assumptions | `ASM-<NNN>` | `registers/assumptions.md` | Confirmed by user 2026-12-21 (DEC-020) | 17 (`ASM-001`..`ASM-017`) |
| Decisions | `DEC-<NNN>` | `registers/decision-log.md` | Specified | 25 (`DEC-001`..`DEC-025`; `DEC-025` records the design-and-build-plan-only delivery scope) |
| Open questions | `OQ-<NNN>` | `registers/open-questions.md` | 13 resolved (OQ-001..OQ-013, DEC-020); 1 open (OQ-014) | 14 (`OQ-001`..`OQ-014`) |
| Risks | `RSK-<NNN>` | `registers/risk-register.md` | 13 open with mitigations; 1 closed (RSK-012 by DEC-020) | 14 (`RSK-001`..`RSK-014`) |
| Policy rows | `POL-<NNN>` | `registers/policy-register.md` | Specified (reachability-checked 2026-12-21) | 10 (`POL-001`..`POL-010`) |
| Deliverables | `DEL-<NNN>` | `deliverable-manifest.md` | Specified | 27 (`DEL-001`..`DEL-027`) |
| Licences | `LIC-<NNN>` | `release-legal.md` §5.5 | Specified (verification dates pending where noted) | 14 (`LIC-001`..`LIC-014`) |
| Traceability rows | CSV rows | `registers/traceability.csv` | Specified | 183 rows |
| Controls | `CTRL-<NN>` | `mechanics.md` §2 | Specified | 12 (`CTRL-01`..`CTRL-12`) |
| Mechanics list | `MECH-<NNN>` | `mechanics.md` §8 | Specified | 19 (`MECH-001`..`MECH-019`) |
| Objects (gameplay) | `OBJ-<NNN>` | `mechanics.md` §3.4 | Specified | 30 (`OBJ-001`..`OBJ-030`) |
| State transitions | `SYS-<NNN>` (+ `SYS-006r`) | `mechanics.md` §3.7 | Specified | 12 (+1 resume alias) |
| Stages / levels | `LVL-<CC>-<NN>` | `levels.md` | Specified (10 full samples; machine validation `HOLD`) | 24 (`LVL-01-01`..`LVL-04-06`) |
| Chapters | `CH-0N` (chapter codes only) | `narrative.md` / `levels.md` | Specified | 4 (`CH-01`..`CH-04`) |
| Cast | `CHAR-<NN>` | `narrative.md` §2 | Specified | 5 (`CHAR-01`..`CHAR-05`) |
| Story beats | `STB-<NNN>` | `narrative.md` §4 | Specified | 35 (`STB-001`..`STB-035`) |
| Echo timelines | `ECHO-<NN>` | `levels.md` §3 / stage data | Specified (`HOLD` machine validation) | 11 (`ECHO-01`..`ECHO-11`) |
| Tutorial prompts | `TUT-<NNN>` | `mechanics.md` §5 | Specified | 16 (`TUT-001`..`TUT-016`) |
| Screens | `SCR-<AREA>-<NN>` | `screens-and-ui.md` §1–§2 | Specified | 19 (`SCR-BOOT-01`, `SCR-MENU-01..03`, `SCR-SYS-01..07`, `SCR-PLAY-01..07`, `SCR-TUT-01`) |
| Reward map rows | `DM-<NNN>` | `reward-map.md` §2 | Specified | 26 (`DM-001`..`DM-026`) |
| Ethics audit rows | `ETH-<NNN>` (+ `EQ-01`..`EQ-21`) | `ethics-audit.md` | Specified (design PASS; build verification `HOLD`) | 34 (`ETH-001`..`ETH-034`) |
| Visual asset IDs | `AST-<AREA>-<NNN>` | `art-assets.md` §6, `screens-and-ui.md` §9, prompts `asset-engine.md` | Specified | 150 IDs (148 generated outputs + 2 source-only fonts) |
| Animations | `ANM-<AREA>-<NNN>` | `animation-audio.md` §2, prompts/impl `asset-engine.md` | Specified | 131 (30 UI + 6 MAP + 30 OBJ + 23 CHAR + 12 VFX + 6 PLAY + 6 TUT + 16 AMB + 2 CAM) |
| SFX | `SFX-<AREA>-<NNN>` (+ `-vN`) | `animation-audio.md` §3.1, prompts `asset-engine.md` | Specified | 59 base IDs / 95 variant output files |
| Music | `MUS-<NNN>` | `animation-audio.md` §3.2 | Specified | 14 (`MUS-001`..`MUS-014`) |
| Haptics | `HAP-<NNN>` | `animation-audio.md` §3.3 | Specified | 7 (`HAP-001`..`HAP-007`) |
| Analytics events | `ANL-<NNN>` | `analytics-privacy.md` §2 | Specified | 25 (`ANL-001`..`ANL-025`) |
| Systems (technical) | `GAME-*` / `ORG-*` / `ASSETS-01` | `technical-plan.md` §2, `reuse-register.csv` | Specified | 20 (17 `GAME-*` + `ORG-PIPE-01`, `ORG-SKILLS-01`, `ASSETS-01`) |
| Error codes | `ERR-<AREA>-<NNN>` | `technical-plan.md` §2 | Specified | 8 (`ERR-STAGE-001..003`, `ERR-SAVE-001..002`, `ERR-AUDIO-001`, `ERR-UI-001`, `ERR-ANL-001`) |
| Test cases | `TC-<AREA>-<NNN>` | `test-notes.md` §1 | Specified (not executed) | 115 (`TC-UI-001..014`, `TC-INP-001..006`, `TC-GP-001..024`, `TC-DAT-001..003`, `TC-TUT-001..004`, `TC-SAV-001..006`, `TC-PRG-001..004`, `TC-PLT-001..004`, `TC-ERR-001..002`, `TC-ANI-001..008`, `TC-AUD-001..008`, `TC-A11Y-001..015`, `TC-ANL-001..006`, `TC-ETH-001..003`, `TC-PRF-001..006`, `TC-BLD-001..002`) |
| Placeholders (prototype only) | `TEMP-ASSET-<NNN>` | `test-notes.md` §5 | Planned (must be 0 in release) | 20 (`TEMP-ASSET-001`..`TEMP-ASSET-020`) |

Note on `CH-`: chapter codes are written `CH-01`..`CH-04` only inside chapter tables and stage IDs (`LVL-01-01` belongs to chapter 01); cast IDs use the `CHAR-` prefix (`CHAR-01..CHAR-05`) so the two families never collide.

Note on `GAME-*`: 17 systems — `GAME-CORE-01`, `GAME-INPUT-01`, `GAME-STAGE-01`, `GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-SOLVER-01`, `GAME-SAVE-01`, `GAME-UI-01`, `GAME-AUDIO-01`, `GAME-VFX-01`, `GAME-CAM-01`, `GAME-TUT-01`, `GAME-HINT-01`, `GAME-ANALYTICS-01`, `GAME-CONSENT-01`, `GAME-FLAGS-01`; plus `ORG-PIPE-01`, `ORG-SKILLS-01`, `ASSETS-01`.

## 2. Concrete ID allocations by family

### 2.1 Registers
- `REQ-001`..`REQ-033` — see `registers/requirements.md`.
- `ASM-001`..`ASM-017`, `DEC-001`..`DEC-025`, `OQ-001`..`OQ-014`, `RSK-001`..`RSK-014`, `POL-001`..`POL-010`, `LIC-001`..`LIC-014`, `DEL-001`..`DEL-027` — see owning files.

### 2.2 Controls (`CTRL-*`, 12)
`CTRL-01` aim & launch · `CTRL-02` toggle player device · `CTRL-03` arm/disarm echo · `CTRL-04` undo · `CTRL-05` restart stage · `CTRL-06` hint · `CTRL-07` pause/resume · `CTRL-08` skip/advance story beat · `CTRL-09` navigate menus/map/archive · `CTRL-10` adjust settings · `CTRL-11` fast-forward run (Slipstream) · `CTRL-12` keyboard/gamepad/numeric aim alternative.

### 2.3 Mechanics (`MECH-*`, 19)
`MECH-001` momentum sliding · `MECH-002` aim-and-launch · `MECH-003` slopes & ballistic landing · `MECH-004` curved ice redirect · `MECH-005` slow snow · `MECH-006` boost crystal · `MECH-007` grip landing & precision · `MECH-008` chain sliding · `MECH-009` ice barrier break · `MECH-010` rune switch · `MECH-011` pressure plate · `MECH-012` memory slab self-echo · `MECH-013` ancient echo fountains · `MECH-014` echo bridge · `MECH-015` echo door · `MECH-016` moving block & rotating platform · `MECH-017` frozen waterfall · `MECH-018` collapsing bridge · `MECH-019` echo shards & echo archive.

### 2.4 Objects (`OBJ-*`, 30)
`OBJ-001` Nivo · `OBJ-002` Grip Slab/pad · `OBJ-003` Slick Ice floor · `OBJ-004` Slow Snow floor · `OBJ-005` Boost Crystal floor · `OBJ-006` Curved Ice Wall · `OBJ-007` Ice Slope · `OBJ-008` Ice Block/wall · `OBJ-009` Rock/Snowbank · `OBJ-010` Ice Barrier · `OBJ-011` Rune Switch · `OBJ-012` Pressure Plate · `OBJ-013` Memory Slab · `OBJ-014` Echo Fountain — Frost Elk · `OBJ-015` Echo Fountain — Avalanche · `OBJ-016` Echo Fountain — Courier · `OBJ-017` Echo Bridge · `OBJ-018` Echo Door · `OBJ-019` Moving Ice Block · `OBJ-020` Rotating Ice Platform · `OBJ-021` Frozen Waterfall · `OBJ-022` Collapsing Bridge · `OBJ-023` Exit Crystal · `OBJ-024` Echo Shard · `OBJ-025` Avalanche Sweep Zone · `OBJ-026` Chasm/out-of-bounds · `OBJ-027` Last-Grip Marker · `OBJ-028` Launch Reticle · `OBJ-029` Ghost Echo · `OBJ-030` Shelter Alcove.

### 2.5 State transitions (`SYS-*`, 12 + alias)
`SYS-001` Boot→Menu · `SYS-002` Menu↔Map/Archive/Settings · `SYS-003` Map→Pre-Stage Card · `SYS-004` Card→Plan (stage init) · `SYS-005` Plan→Run (launch) · `SYS-006` Run→Plan (run ended) · `SYS-006r` resume exact state · `SYS-007` Plan→Plan (toggle/arm/undo) · `SYS-008` Pause↔previous · `SYS-009` Run→Stage Complete · `SYS-010` Complete→Story Beat→Map/next Card · `SYS-011` finale→Final Decision · `SYS-012` Final Decision→Epilogue→Credits→post-game Map.

### 2.6 Chapters, cast, stages and echoes
Chapters: `CH-01` The Silent Village · `CH-02` The Slippery Forest · `CH-03` The Forgotten Motion · `CH-04` The Last Slide.
Cast: `CHAR-01` Nivo · `CHAR-02` Pip · `CHAR-03` Ysol · `CHAR-04` Echo-Kael · `CHAR-05` The Cinderhart.
Stages (`LVL-*`, 24): `LVL-01-01` First Frost · `LVL-01-02` Powder Path · `LVL-01-03` The Curve of the Lane · `LVL-01-04` Boost Crystal · `LVL-01-05` Frozen Lane · `LVL-01-06` The Village Gate · `LVL-02-01` The Ice Remembers · `LVL-02-02` Two Trails · `LVL-02-03` Frozen Brook · `LVL-02-04` The Turning Pines · `LVL-02-05` Drifting Floe · `LVL-02-06` The Watcher in the Ice · `LVL-03-01` The First Echo · `LVL-03-02` The Avalanche Pass · `LVL-03-03` The Couriers · `LVL-03-04` Two Voices · `LVL-03-05` The Broken Span · `LVL-03-06` Hall of Motion · `LVL-04-01` The Heartroad · `LVL-04-02` The Glass Cathedral · `LVL-04-03` The Frozen Wave · `LVL-04-04` The Long Night · `LVL-04-05` What Lies Beneath · `LVL-04-06` The Last Slide.
Echo timelines (`ECHO-*`, 11): `ECHO-01` LVL-03-01 Frost Elk crossing · `ECHO-02` LVL-03-02 Avalanche pass sweep · `ECHO-03` LVL-03-04 Courier to far plate · `ECHO-04` LVL-04-02 Swift courier through door · `ECHO-05` LVL-04-06 Final avalanche sweep · `ECHO-06` LVL-03-03 Courier rune chain · `ECHO-07` LVL-03-06 Frost Elk at door · `ECHO-08` LVL-03-06 Courier rune chain · `ECHO-09` LVL-04-03 Avalanche corridor · `ECHO-10` LVL-04-04 Night elk across bridges · `ECHO-11` LVL-04-05 Courier through door.

### 2.7 Story beats (`STB-*`, 35)
`STB-001` CH-01 opening · `STB-002..007` stage beats LVL-01-01..01-06 · `STB-008` CH-01 closing · `STB-009` CH-02 opening · `STB-010..015` stage beats LVL-02-01..02-06 · `STB-016` CH-02 closing · `STB-017` CH-03 opening · `STB-018..023` stage beats LVL-03-01..03-06 · `STB-024` CH-03 closing · `STB-025` CH-04 opening · `STB-026..031` stage beats LVL-04-01..04-06 · `STB-032` Keeper's question pre-decision · `STB-033` Epilogue Keep the Seal · `STB-034` Epilogue Break the Seal · `STB-035` Credits coda. Full lines in `narrative.md` §4.

### 2.8 Tutorial prompts (`TUT-*`, 16)
`TUT-001` aim & launch · `TUT-002` slick ice vs grip · `TUT-003` switches & exit · `TUT-004` slow snow · `TUT-005` curve redirect · `TUT-006` boost + barrier · `TUT-007` Echo Shards · `TUT-008` record on Memory Slab · `TUT-009` arm echo · `TUT-010` echo holds plate · `TUT-011` frozen waterfall · `TUT-012` rotating platform · `TUT-013` arm echo fountain · `TUT-014` echo bridge · `TUT-015` avalanche timing · `TUT-016` two-echo door.

### 2.9 Screens (`SCR-*`, 19)
`SCR-BOOT-01` Splash & Loading · `SCR-MENU-01` Main Menu · `SCR-MENU-02` Chapter Map · `SCR-MENU-03` Echo Archive · `SCR-SYS-01` Pause · `SCR-SYS-02` Settings · `SCR-SYS-03` Privacy & Consent · `SCR-SYS-04` Credits & Licences · `SCR-SYS-05` Confirm Dialog & Toast host · `SCR-SYS-06` How to Play · `SCR-SYS-07` Save Recovery · `SCR-PLAY-01` Pre-Stage Card · `SCR-PLAY-02` Gameplay Stage + HUD · `SCR-PLAY-03` Story Beat Overlay · `SCR-PLAY-04` Stage Complete · `SCR-PLAY-05` Hint Panel · `SCR-PLAY-06` Final Decision · `SCR-PLAY-07` Chapter / Epilogue Card · `SCR-TUT-01` Tutorial Coach Overlay.

### 2.10 Reward map (`DM-*`, 26)
`DM-001` launch kickoff · `DM-002` aim charge tick · `DM-003` device toggle snap · `DM-004` echo arm shimmer · `DM-005` rune switch activation · `DM-006` pressure plate held · `DM-007` ice barrier shatter · `DM-008` echo shard collect · `DM-009` memory slab capture ripple · `DM-010` echo playback start · `DM-011` echo bridge solidifies · `DM-012` echo door opens · `DM-013` grip landing stop · `DM-014` perfect precision landing · `DM-015` exit crystal open/sealed nudge · `DM-016` stage complete payoff · `DM-017` memory beat archived · `DM-018` archive replay · `DM-019` undo tick · `DM-020` restart settle · `DM-021` safe-return comfort · `DM-022` hint tier advance · `DM-023` auto-assist pulse · `DM-024` chapter complete milestone · `DM-025` final decision confirmed / epilogue · `DM-026` finale resonance.

### 2.11 Ethics audit (`ETH-*`, 34)
`ETH-001`..`ETH-034` listed in `ethics-audit.md` §1; every `EQ-01`..`EQ-21` covered; all PASS at design stage; build verification `HOLD`.

### 2.12 Analytics (`ANL-*`, 25)
`ANL-001` app_open · `ANL-002` first_open · `ANL-003` session_start · `ANL-004` session_end · `ANL-005` tutorial_step · `ANL-006` tutorial_complete · `ANL-007` stage_start · `ANL-008` stage_complete · `ANL-009` stage_quit · `ANL-010` hint_used · `ANL-011` undo_used · `ANL-012` stage_restart · `ANL-013` echo_recorded · `ANL-014` echo_activated · `ANL-015` shard_collected · `ANL-016` run_launch · `ANL-017` chapter_complete · `ANL-018` final_choice_made · `ANL-019` epilogue_complete · `ANL-020` setting_changed · `ANL-021` consent_changed · `ANL-022` error_logged · `ANL-023` save_failed · `ANL-024` archive_viewed · `ANL-025` story_skipped.

### 2.13 Visual assets (`AST-*`, 150)
- Branding: `AST-BRAND-001` app icon · `002` logo lockup · `003` splash/key art · `004` Frozen Echo crest.
- Store: `AST-STORE-001` store icon · `002` feature graphic · `003` hero/cover · `004` preview thumbnail · `005..010` screenshots (source-only) · `011` preview video (source-only).
- Environment (`AST-ENV-001..024`): layers CH-01 `001..004`, CH-02 `005..008`, CH-03 `009..012`, CH-04 `013..016` (far, mid, near, foreground); terrain atlases `017..020`; deco atlases `021..024`.
- Characters (`AST-CHAR-001..010`): Nivo, Pip, Ysol, Echo-Kael, Cinderhart, Frost Elk, Frozen villagers A/B, Frozen forest creatures, Ancient Courier.
- Objects (`AST-OBJ-001..038`): Grip Slab, Slow Snow, Boost Crystal, Barrier intact/broken, Curved Ice Wall atlas, Ice Block, Rock/Snowbank, Rune Switch off/on, Pressure Plate up/pressed, Memory Slab idle/armed, Echo Fountain ×3 idle/active, Echo Bridge solid/inert, Echo Door closed/open, Moving Ice Block, Rotating Ice Platform, Frozen Waterfall frozen/melted, Collapsing Bridge intact/cracking/fallen, Exit Crystal sealed/open, Echo Shard idle/collected, Avalanche boulder, Last-Grip Marker, Aim arrow.
- VFX (`AST-VFX-001..018`): launch puff, speed trail, grip ring, shatter burst, rune flash, capture ripple, ghost aura, bridge solidify, door beam, shard sparkle, safe-return puff, combo 1–6 sheets (`012..017`), exit flare.
- UI (`AST-UI-001..040`): panels/popups/cards/toast (`001..004`), primary button (`005..008`), secondary (`009..012`), icon (`013..016`), toggle (`017..018`), slider (`019..020`), tabs (`021..022`), focus ring (`023`), chapter nodes (`024..026`), stage nodes (`027..029`), progress (`030`), HUD icon atlas (`031`), surface legend atlas (`032`), reticle (`033`), power arc (`034`), dialogue ribbon (`035`), shard chip (`036`), echo status bar (`037`), seal chip (`038`), shard pips (`039`), mode chip (`040`).
- Story (`AST-STORY-001..010`): chapter cards `001..004`, archive cards `005..008`, epilogue cards `009..010`.
- Fonts: `AST-FONT-001` Fredoka, `AST-FONT-002` Nunito Sans (source-only).

### 2.14 Animations (`ANM-*`, 131)
`ANM-UI-001..030` (30) · `ANM-MAP-001..006` (6) · `ANM-OBJ-001..030` (30) · `ANM-CHAR-001..023` (23, frame-based sheets) · `ANM-VFX-001..012` (12) · `ANM-PLAY-001..006` (6) · `ANM-TUT-001..006` (6) · `ANM-AMB-001..016` (16) · `ANM-CAM-001..002` (2). Full table in `animation-audio.md` §2.

### 2.15 Audio and haptics
SFX base IDs (59): `SFX-UI-001..012`, `SFX-CHAR-001..019`, `SFX-OBJ-001..028` with variants listed in `animation-audio.md` §3.1 and enumerated in `asset-engine.md` Batch 7 (95 files). Music: `MUS-001` main theme · `MUS-002` map theme · `MUS-003` CH-01 ambient · `MUS-004` CH-02 ambient · `MUS-005` CH-03 ambient · `MUS-006` CH-04 ambient · `MUS-007` stage solve stinger · `MUS-008` chapter milestone stinger · `MUS-009` final decision/epilogue theme · `MUS-010` credits theme · `MUS-011` tension layer · `MUS-012` reward layer · `MUS-013` mystery echo layer · `MUS-014` run pulse. Haptics: `HAP-001..007` (light tap, launch kick, chain light, chain strong, landing/door, stage complete, milestone/epilogue).
