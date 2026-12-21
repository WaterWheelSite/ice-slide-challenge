# UI, Screens and Design System — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/ui-and-screens.md`. Visual depth rules: `art-assets.md` §3 and this file §4. Motion: `animation-audio.md`. Measurable accessibility: `accessibility-localization.md`. Reward colours: `reward-map.md` §1 (never redefined here).

## 1. Screen map and flow

Every screen, popup, overlay and state in the game (19 screens). Conditional screens that do not exist are listed as `N/A — reason`.

| Screen ID | Name | Type | Purpose |
|---|---|---|---|
| `SCR-BOOT-01` | Splash & Loading | Full screen | Brand splash, load save + assets |
| `SCR-MENU-01` | Main Menu | Full screen | Continue / Map / Archive / Settings / Credits |
| `SCR-MENU-02` | Chapter Map (Stage Select) | Full screen | 4 chapters × 6 stage nodes, shards, chapter cards |
| `SCR-MENU-03` | Echo Archive | Full screen | Replay discovered story beats, chapter cards, epilogues, shard counts |
| `SCR-SYS-01` | Pause | Popup | Resume, Restart, Settings, How to Play, Quit to Map |
| `SCR-SYS-02` | Settings | Full screen | Audio, Controls, Accessibility, Data |
| `SCR-SYS-03` | Privacy & Consent | Full screen | Analytics consent (off by default) |
| `SCR-SYS-04` | Credits & Licences | Full screen | Credits, font/audio/art licences, version |
| `SCR-SYS-05` | Confirm Dialog | Popup | Quit/leave/confirm-choice/restore-defaults confirmation; also toast host |
| `SCR-SYS-06` | How to Play | Full screen | Controls, surface legend, echo rules, safe-return, "Show tips again" |
| `SCR-SYS-07` | Save Recovery | Popup | Corrupt-save recovery (load backup / start fresh) |
| `SCR-PLAY-01` | Pre-Stage Card | Full screen | Stage title, goal seals, new-element note, Begin |
| `SCR-PLAY-02` | Gameplay Stage + HUD | Full screen | Plan Mode and Run playback with HUD |
| `SCR-PLAY-03` | Story Beat Overlay | Overlay | 1–2 line memory beat, skippable; replay from Archive |
| `SCR-PLAY-04` | Stage Complete | Overlay | Payoff, shard count, hints used, Next / Map |
| `SCR-PLAY-05` | Hint Panel | Popup | 3-tier hint from Pip — never purchasable |
| `SCR-PLAY-06` | Final Decision | Full screen | Chapter 4 binary choice (`Keep the Seal` / `Break the Seal`) |
| `SCR-PLAY-07` | Chapter / Epilogue Card | Full screen | Chapter opening/closing and epilogue card |
| `SCR-TUT-01` | Tutorial Coach Overlay | Overlay | Non-blocking coach prompt, highlight, Skip tips |

**N/A screens (not in this game):** Shop / Purchase / Restore — no IAP (`ASM-003`); Ad offer popups — no ads; Daily Reward / Daily Puzzle / Notification Settings / Rate prompt — no daily loop or notifications (Retention NOT APPLICABLE); Language screen — English-only launch (ASM-014; language selector lives in Settings → Data as a single-language list if added later); Parent Gate — no purchases, external links or data sharing, 13+ audience; Offline/Error popup — game is fully offline (no network), replaced by `SCR-SYS-07` Save Recovery; Consent Management — `SCR-SYS-03`; Credits — `SCR-SYS-04`; Tutorial overlays — `SCR-TUT-01`; Boss/Event — none.

### Flow diagram

```mermaid
flowchart TD
  BOOT[SCR-BOOT-01] --> MENU[SCR-MENU-01]
  MENU -->|Continue / Start Journey| CARD[SCR-PLAY-01 Pre-Stage Card]
  MENU -->|Chapter Map| MAP[SCR-MENU-02]
  MENU -->|Echo Archive| ARCH[SCR-MENU-03]
  MENU -->|Settings| SET[SCR-SYS-02]
  MENU -->|Credits| CRED[SCR-SYS-04]
  SET --> CONSENT[SCR-SYS-03]
  SET --> HOW[SCR-SYS-06]
  MAP -->|stage node unlocked| CARD
  MAP -->|Back| MENU
  CARD -->|Begin| PLAY[SCR-PLAY-02 Gameplay Stage + HUD]
  CARD -->|Back| MAP
  PLAY -->|Pause / Android back| PAUSE[SCR-SYS-01 Pause]
  PAUSE -->|Resume| PLAY
  PAUSE -->|Settings / How to Play| SET
  PAUSE -->|Quit to Map| MAP
  PLAY -->|Hint| HINT[SCR-PLAY-05 Hint Panel]
  PLAY -->|stage solved| COMPLETE[SCR-PLAY-04 Stage Complete]
  PLAY -.->|coach prompt| TUT[SCR-TUT-01]
  COMPLETE -->|Next stage| CARD
  COMPLETE -->|Back to Map| MAP
  COMPLETE --> BEAT[SCR-PLAY-03 Story Beat Overlay]
  BEAT -->|next| CARD
  BEAT -->|last stage of chapter| CHCARD[SCR-PLAY-07 Chapter Card]
  CHCARD -->|Continue| MAP
  BEAT -->|after LVL-04-06| FINAL[SCR-PLAY-06 Final Decision]
  FINAL -->|Confirm choice| EPI[SCR-PLAY-07 Epilogue Card]
  EPI -->|Continue| CRED
  CRED -->|Back| MENU
  ARCH -->|replay| BEAT
  ARCH -->|Back| MENU
  MENU -->|Exit / Android back| CONFIRM[SCR-SYS-05 Confirm Dialog]
  BOOT -.->|corrupt save| RECOVER[SCR-SYS-07 Save Recovery]
```

- **Android back:** Splash ignored → Main Menu exit confirm (`SCR-SYS-05`) → Map/Settings/Archive/Credits/How to Play/Consent → parent screen → Gameplay → Pause (never exits) → Pause → resume → Popups → close top popup first → Confirm dialogs → cancel → `SCR-PLAY-06` Final Decision → "Not yet" back to Map (choice stays pending).
- **Desktop/web tab focus loss (desktop build):** pause gameplay, duck/mute audio, save snapshot; resume cleanly on focus gain (`SYS-006r`). Window resize reflows via CanvasScaler + safe-area root.
- **Quit confirmation:** `SCR-SYS-05` "Leave stage? Unfinished attempts restart from the beginning." — Stay (default focus) / Leave. Completed stages are always saved.
- **Deep link from notification:** `N/A` — no notifications exist.
- **Purchase / consent / parent-gate paths:** no purchases; consent path Menu → Settings → Privacy & Consent (`SCR-SYS-03`); no parent gate needed (no purchases/external links/UGC).

## 2. Screen specifications

### `SCR-BOOT-01` — Splash & Loading

| Field | Content |
|---|---|
| Screen ID | `SCR-BOOT-01` |
| Purpose | Show brand splash while loading save, settings and the first scene |
| Requirement IDs | REQ-020, REQ-023 |
| Preconditions | App launch |
| Layout | Full-bleed `AST-BRAND-003` key art; centre `AST-BRAND-002` logo (max width 1200 px); bottom-centre progress bar `AST-UI-030` + loading spinner `AST-UI-031` (spinner frame) |
| Elements | Key art, logo, progress bar, spinner, version text (caption) |
| States | Loading (default); slow-load (> 3 s) shows "Warming up the ice…"; corrupt save → `SCR-SYS-07` |
| Actions | Tap/click after 0.5 s skips splash animation into Menu; automatic → `SCR-MENU-01` when load completes (min display 1.2 s) |
| Animations in / out | `ANM-UI-001` logo rise+fade 600 ms → `ANM-UI-002` cross-fade 300 ms |
| Sounds | `MUS-001` fade-in 600 ms; `SFX-UI-005` soft pop on transition |
| Back behaviour | Ignored (no exit during splash) |
| Edge cases | Load error → `SCR-SYS-07`; app resumed from background skips splash to last screen; no network required |
| Accessibility | Reduced motion: static logo + text "Loading…"; skip available by tap/Enter |
| Analytics | `ANL-001` app_open, `ANL-002` first_open |

### `SCR-MENU-01` — Main Menu

| Field | Content |
|---|---|
| Screen ID | `SCR-MENU-01` |
| Purpose | Primary entry: continue the journey or open map, archive, settings, credits |
| Requirement IDs | REQ-011, REQ-014, REQ-019, REQ-020 |
| Preconditions | Reached from Boot, Credits or back from Map |
| Layout | Background: `AST-ENV-013..016` (CH-04) dimmed 35 % + `AST-ENV-001..004` blend; top-centre logo `AST-BRAND-002`; centre-bottom vertical stack (max width 560 px) in lower half: Primary `Continue` / `Start Journey` (largest, 560×140 px), Secondary `Chapter Map`, Secondary `Echo Archive`, row of two icon+label buttons `Settings`, `Credits`; top-right shard chip `AST-UI-036` "12 / 72"; bottom-left version caption |
| Elements | `AST-UI-005`–`008` primary states; `AST-UI-009`–`012` secondary states; `AST-UI-036`; HUD icon atlas `AST-UI-031` |
| States | Fresh save: primary reads "Start Journey" → `SCR-PLAY-01` (LVL-01-01); with progress: "Continue" → next unsolved stage card; all 24 solved: "Continue" opens Map; shard chip updates |
| Actions | Continue → `SCR-PLAY-01` or `SCR-MENU-02`; Map → `SCR-MENU-02`; Archive → `SCR-MENU-03`; Settings → `SCR-SYS-02`; Credits → `SCR-SYS-04`; back/Exit → `SCR-SYS-05` |
| Animations in / out | In `ANM-UI-002`; buttons `ANM-UI-010` idle loop, `ANM-UI-011` focus ring, `ANM-UI-012` press, `ANM-UI-013` release |
| Sounds | `MUS-001`; `SFX-UI-001` v1–v3 tap; `SFX-UI-005` popup |
| Back behaviour | Android back / Esc → `SCR-SYS-05` Exit confirm ("Leave the ice?" Stay / Exit) |
| Edge cases | Rapid taps debounced 300 ms; no network calls; first launch shows no popups or consent walls (consent is opt-in in Settings) |
| Accessibility | Focus order: Continue → Map → Archive → Settings → Credits; 96×96 px min targets; reduced motion: no background drift (`ANM-AMB-013..016` paused) |
| Analytics | `ANL-003` session_start (first screen after boot); stage entry fires `ANL-007` stage_start on Begin |

### `SCR-MENU-02` — Chapter Map (Stage Select)

| Field | Content |
|---|---|
| Screen ID | `SCR-MENU-02` |
| Purpose | Navigate 4 chapters × 6 stage nodes; see progress, shards and chapter cards |
| Requirement IDs | REQ-011, REQ-024, REQ-025 |
| Preconditions | Reached from Menu or after Stage Complete / chapter card |
| Layout | Full-screen illustrated map (chapter region art derived from `AST-ENV-001..016`; the map shows 4 stacked regions CH-01→CH-04 with a winding path); 24 stage nodes `AST-UI-027..029` (192×192 px) on the path; Nivo avatar on the last completed/available node; 4 chapter crest nodes `AST-UI-024..026`; top bar: back button, title "Chapter Map", total progress bar `AST-UI-030`, shard chip `AST-UI-036`; stage tooltip card `AST-UI-003` shows title + 3 shard pips `AST-UI-039` |
| Elements | Nodes, crests, progress bar, shard chip, chapter card button, stage tooltip |
| States | Stage node: locked (grey + lock glyph), available (glow), completed (gold rim + tick + shard pips filled); chapter: locked / available / complete (region warms) |
| Actions | Tap available/completed node → tooltip card → `Begin` → `SCR-PLAY-01`; locked node → `ANM-UI-014` wiggle + `SFX-UI-008`; tap chapter crest → chapter overview popup (chapter card art + beat count); back → `SCR-MENU-01` |
| Animations in / out | `ANM-UI-002`; `ANM-MAP-001` node unlock, `ANM-MAP-002` path draw, `ANM-MAP-003` avatar move, `ANM-MAP-004` chapter reveal, `ANM-MAP-005` completion flourish, `ANM-MAP-006` ambient loop |
| Sounds | `MUS-002`; `SFX-UI-011` v1–v2 node select; `SFX-UI-008` locked; `SFX-UI-001` tap |
| Back behaviour | Back → `SCR-MENU-01`; popup open → close popup first |
| Edge cases | Rapid double tap on node opens one card; long chapter titles wrap to 2 lines; completed chapter replay allowed (no data loss) |
| Accessibility | Nodes ≥ 192×192 px; node state announced "Stage LVL-01-03, available, 1 of 3 shards"; colour never sole signal (lock glyph, tick, pip count); reduced motion: no path-draw/ambient drift, instant node changes |
| Analytics | none on map open (session context only) |

### `SCR-MENU-03` — Echo Archive

| Field | Content |
|---|---|
| Screen ID | `SCR-MENU-03` |
| Purpose | Revisit and replay discovered story memories, chapter cards and epilogues; view shards per stage |
| Requirement IDs | REQ-015, REQ-016, REQ-024, REQ-025 |
| Preconditions | Reached from Menu |
| Layout | Top bar: back button, title "Echo Archive", shard chip; tabs `Memories` / `Chapters` / `Epilogues` (`AST-UI-021/022`); scrollable list of cards `AST-UI-003` (2 columns landscape) each with a small thumbnail (`AST-STORY-005..008` or stage icon), title, chapter tag; locked entries as frosted silhouette with "Not yet remembered"; Epilogues tab shows two cards `AST-STORY-009/010`, the chosen one marked "Your ending" (after completion both visible) |
| Elements | Tabs, cards, thumbnails, list scroll view, empty-state text |
| States | Empty ("Your memories will gather here."); partially filled; complete; replay mode |
| Actions | Tap unlocked memory card → `SCR-PLAY-03` replay (no discovery analytics re-fired); locked card → soft locked cue; back → `SCR-MENU-01` |
| Animations in / out | `ANM-UI-002`; `ANM-UI-025` card stamp not used here; `ANM-UI-023` list press; `ANM-UI-024` scroll bounce |
| Sounds | `MUS-002`; `SFX-UI-007` v1–v2 tab; `SFX-UI-005` open replay; `SFX-UI-008` locked |
| Back behaviour | Back closes replay overlay first; otherwise `SCR-MENU-01` |
| Edge cases | 32 entries scroll smoothly; long titles wrap; no shaming copy for locked entries; skipped beats still unlock |
| Accessibility | Cards focusable in reading order; locked state has text + lock glyph; 150 % text reflows list to 1 column; reduced motion: instant tab change |
| Analytics | `ANL-024` archive_viewed (with tab param) |

### `SCR-SYS-01` — Pause

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-01` |
| Purpose | Freeze the stage and offer Resume, Restart, Settings, How to Play, Quit to Map |
| Requirement IDs | REQ-012, REQ-019, REQ-020 |
| Preconditions | In `SCR-PLAY-02` (Plan or Run), or Android back in gameplay |
| Layout | Dim scrim 60 % `#0B1B2E`; centred popup panel `AST-UI-002` (720×820 px): title "Paused" + stage title; stack: Primary `Resume`, Secondary `Restart Stage`, Secondary `Settings`, Secondary `How to Play`, Secondary `Quit to Map` |
| Elements | Panel, 5 buttons, stage title, hint text "Your progress in this stage attempt is saved while paused." |
| States | Default; Restart disabled if stage is untouched? No — always enabled (nothing lost) |
| Actions | Resume → previous state exactly; Restart Stage → `SYS-004` restart (and close pause); Settings → `SCR-SYS-02`; How to Play → `SCR-SYS-06`; Quit to Map → `SCR-SYS-05` confirm → `SCR-MENU-02`; back → Resume |
| Animations in / out | `ANM-UI-003` open 220 ms; `ANM-UI-004` close 160 ms |
| Sounds | `SFX-UI-005` v1–v2 open; `SFX-UI-006` close; music ducks 6 dB while paused |
| Back behaviour | Android back / Esc → Resume |
| Edge cases | Auto-pause on background/call; rapid tap Resume debounced 300 ms; simulation frozen exactly on pause tick |
| Accessibility | Focus trapped in popup, first focus on Resume; reduced motion: popup fades in 100 ms; screen reader announces "Paused" |
| Analytics | `ANL-009` stage_quit only when Quit to Map is confirmed; pause itself has no event |

### `SCR-SYS-02` — Settings

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-02` |
| Purpose | Adjust audio, controls, accessibility and data options; persisted |
| Requirement IDs | REQ-017, REQ-018, REQ-019, REQ-022 |
| Preconditions | From Menu or Pause |
| Layout | Panel `AST-UI-001` with top bar (back, "Settings", title); tabs `Audio` / `Controls` / `Accessibility` / `Data`; content list (max 8 rows per tab, scrollable): Audio — Music slider, SFX slider, UI slider, Mute all toggle; Controls — Aim mode (Drag / Numeric sliders), Fast-forward behaviour (Hold / Toggle), Show aim numbers toggle; Accessibility — Haptics toggle, Reduced motion toggle, High contrast toggle, Colour-blind palette (Default / High-distinction), Captions toggle (default On), Text size (100 % / 150 %); Data — Privacy & Consent →, How to Play →, Show tips again, Restore defaults (confirm), Credits & Licences → |
| Elements | Sliders `AST-UI-019/020`, toggles `AST-UI-017/018`, tabs, buttons |
| States | Defaults: Music 80 %, SFX 80 %, UI 80 %, Haptics off, Reduced motion off, High contrast off, Palette Default, Captions On, Text 100 % |
| Actions | Every change applies live and saves immediately (`ANL-020` setting_changed); Restore defaults → `SCR-SYS-05` confirm; links as listed |
| Animations in / out | `ANM-UI-002`; `ANM-UI-017` toggle, `ANM-UI-018` slider knob, `ANM-UI-019` slider fill, `ANM-UI-021` tab underline, `ANM-UI-027` text-size layout tween |
| Sounds | `SFX-UI-003`/`004` toggle on/off; `SFX-UI-007` tab; `SFX-UI-001` tap; live SFX preview on SFX slider release |
| Back behaviour | Back → parent screen (Menu or Pause); unsaved? none — all changes saved live |
| Edge cases | Slider drag outside bounds clamps 0–100 %; toggling text size mid-scroll keeps position; rapid taps debounced; settings persist across relaunch |
| Accessibility | All rows keyboard reachable; sliders adjustable with ←/→ 5 % steps; toggles announce on/off; 150 % text reflows; focus ring `ANM-UI-008` |
| Analytics | `ANL-020` setting_changed (name, value bucket); `ANL-019` consent_changed only on consent screen |

### `SCR-SYS-03` — Privacy & Consent

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-03` |
| Purpose | Explain and collect optional analytics consent; reject as easy as accept; withdraw any time |
| Requirement IDs | REQ-022 |
| Preconditions | From Settings → Data; first launch never blocks on this screen |
| Layout | Panel `AST-UI-001`; title "Privacy & Consent"; plain-language body (3 short paragraphs: what is collected, what is never collected, how to change); single consent row "Share anonymous play statistics" with toggle; two equal buttons `Share usage data` / `Don't share` (same component/size); link-style button "Read full privacy notice" opens in-app text panel (no external browser) |
| Elements | Toggle, two equal buttons, in-app notice panel, back button |
| States | Default off; granted; declined; withdrawn ("Withdrawn — no data is sent.") |
| Actions | Accept → save `consent.analytics = true`, `ANL-021`; Decline → `consent.analytics = false`, clear queue, `ANL-021`; withdrawing deletes queued events; back → Settings |
| Animations in / out | `ANM-UI-002`; `ANM-UI-016` success flash 260 ms |
| Sounds | `SFX-UI-012` consent saved; `SFX-UI-001` tap |
| Back behaviour | Back → Settings (choice unchanged unless a button was pressed) |
| Edge cases | Rejecting or never opening this screen changes nothing in play; offline-safe; no dark patterns, no pre-ticked toggle, no repeated prompting (never shown again after a choice unless reopened from Settings) |
| Accessibility | Buttons identical size and prominence; screen reader reads full body; no time limit |
| Analytics | `ANL-021` consent_changed (the only consent-category event; queued only after consent if granted) |

### `SCR-SYS-04` — Credits & Licences

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-04` |
| Purpose | Credits, licences (fonts, audio, tools), version |
| Requirement IDs | — (support/legal, `release-legal.md` §5.5) |
| Preconditions | From Menu, Settings → Data or after epilogue |
| Layout | Scrollable panel `AST-UI-001`: title "Credits & Licences"; sections: Game & Story, Art & Animation, Music & Sound, Fonts (Fredoka — SIL OFL 1.1; Nunito Sans — SIL OFL 1.1), Tools, Version/build, "Back" |
| Elements | Text blocks, back button, licence list |
| States | Default; post-game coda line appended after completion |
| Actions | Back → parent (Menu, Settings, or post-epilogue → Map) |
| Animations in / out | `ANM-UI-002`; list scroll bounce |
| Sounds | `MUS-010` (on credits from post-game) or `MUS-002`; `SFX-UI-002` back |
| Back behaviour | Back → previous screen |
| Edge cases | Long licence text scrolls; no external links |
| Accessibility | Text 150 % reflows; captions not applicable; screen reader reads headings first |
| Analytics | none |

### `SCR-SYS-05` — Confirm Dialog (and Toast host)

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-05` |
| Purpose | Confirm destructive-or-not choices (leave stage, exit app, restore defaults, confirm final choice) and host transient toasts |
| Requirement IDs | REQ-012, REQ-015, REQ-016 |
| Preconditions | Any screen requesting confirmation |
| Layout | Dim scrim 50 %; centred popup `AST-UI-002` (640×420 px): title, 1–2 line message, row of two buttons: Secondary `Stay` / `Cancel` (left, default focus) and Primary `Leave` / `Confirm` (right); toast host at top-centre `AST-UI-004` (max width 900 px, single line, auto-dismiss 2.4 s) |
| Elements | Panel, title, message, two buttons, toast host |
| States | Confirm state; toast (info/comfort/assist); disabled while open |
| Actions | Stay/Cancel closes (no change); Leave/Confirm performs named action; toasts never block input |
| Animations in / out | `ANM-UI-003`/`004`; `ANM-UI-006` toast slide; `ANM-UI-016`/`017` flash/shake |
| Sounds | `SFX-UI-005`/`006`; `SFX-UI-009` error soft when shown for an error |
| Back behaviour | Android back / Esc = Stay/Cancel |
| Edge cases | 300 ms debounce on both buttons; double-tap confirms once; only one dialog at a time; toast queues max 1 |
| Accessibility | Focus trapped; default focus on the safe option; toast announced politely; reduced motion: toast fades only |
| Analytics | none (actions fire their own events) |

### `SCR-SYS-06` — How to Play

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-06` |
| Purpose | Teach controls, surface legend, echo rules and recovery; allow replaying coach tips |
| Requirement IDs | REQ-013, REQ-018, REQ-019 |
| Preconditions | From Menu? (via Settings → Data) and Pause |
| Layout | Panel `AST-UI-001`; title "How to Play"; 5 pages with page dots: 1 Aim & Launch (drag diagram `ANM-TUT-002`), 2 Surfaces (`AST-UI-032` legend: Slick ●, Slow ▲, Grip ■, Boost ◆, Hazard ✕ + sound names), 3 Echoes (record → arm → ghost holds plate; echo bridge; two echoes), 4 Hazards & Safe Return, 5 Controls & Settings; bottom: `Show tips again` toggle + `Close` |
| Elements | Pages, legend icons, diagrams (ANM), toggle, close |
| States | Pages 1–5; tips-reset toggle off by default |
| Actions | Swipe/tap page dots/arrows; `Show tips again` resets coach flags only (`tutorial_complete = false`), progress/archive unchanged; Close → parent |
| Animations in / out | `ANM-UI-002`; `ANM-UI-021` tab underline; `ANM-TUT-001..006` loop demos pause when page not visible |
| Sounds | `SFX-UI-007` tab; `SFX-UI-002` back |
| Back behaviour | Back → previous page then parent |
| Edge cases | Keyboard ←/→ changes pages; reduced motion: demos become static 2-frame diagrams |
| Accessibility | Diagram text alternatives; legend uses glyph + name + colour; keyboard navigable |
| Analytics | `ANL-020` setting_changed (tips_reset) |

### `SCR-SYS-07` — Save Recovery

| Field | Content |
|---|---|
| Screen ID | `SCR-SYS-07` |
| Purpose | Recover gracefully from a corrupt or unreadable save |
| Requirement IDs | REQ-020 |
| Preconditions | Main save corrupt at load; backup valid or invalid |
| Layout | Popup `AST-UI-002` (680×460 px): title "We couldn't read your save"; plain message (no error codes); if backup valid: Primary `Load backup`, Secondary `Start fresh`; if no backup: Primary `Start fresh`, Secondary `Close app` |
| Elements | Title, message, buttons |
| States | Backup valid; backup invalid |
| Actions | Load backup → restore backup file, log `ERR-SAVE-002` sanitized; Start fresh → confirm → new save; Close app → quit |
| Animations in / out | `ANM-UI-003`; `ANM-UI-017` soft shake only on invalid backup |
| Sounds | `SFX-UI-009` error soft v1–v2 |
| Back behaviour | Back = no destructive action (keeps dialog) |
| Edge cases | Never deletes the corrupt file until the player chooses an action (renamed to `.corrupt` first); works offline; no PII in logs |
| Accessibility | Plain language; default focus on the non-destructive option; screen reader announces dialog |
| Analytics | `ANL-023` save_failed (technical, queued per consent rules) |

### `SCR-PLAY-01` — Pre-Stage Card

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-01` |
| Purpose | Preview stage title, goal seals and the one new element; begin stage |
| Requirement IDs | REQ-011, REQ-013, REQ-026 |
| Preconditions | Stage unlocked; from Menu Continue or Map |
| Layout | Background dimmed chapter ENV; centred card `AST-UI-003` (1100×760 px): chapter label, stage title (Display), goal line + seal icons (rune/plate/echo glyphs from `AST-UI-032`, `AST-UI-038`), "New: …" element note, 3 shard pips `AST-UI-039`, expected time caption (no countdown), Primary `Begin`, Secondary `Back to Map` |
| Elements | Card, title, seal icons, shard pips, Begin, Back |
| States | First visit; replay (shows "Completed" badge + best shard count) |
| Actions | Begin → `SCR-PLAY-02` (`SYS-004`); Back → `SCR-MENU-02` |
| Animations in / out | `ANM-UI-026` card reveal 320 ms; `ANM-UI-002` out |
| Sounds | `MUS-003..006` chapter ambient fade-in 400 ms; `SFX-UI-001` tap |
| Back behaviour | Back → Map |
| Edge cases | Chapter opening card (`SCR-PLAY-07`) plays once before this card on first entry to a chapter; stage loads ≤ 0.8 s target |
| Accessibility | Text 150 % reflows; focus on Begin; seal icons have text labels; reduced motion: no card scale |
| Analytics | `ANL-007` stage_start (fired on Begin) |

### `SCR-PLAY-02` — Gameplay Stage + HUD

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-02` |
| Purpose | Plan Mode + Run playback: aim-launch, device toggles, echo arming, watching deterministic runs, undo/restart/hint/pause |
| Requirement IDs | REQ-001..REQ-014, REQ-017..REQ-019, REQ-024 |
| Preconditions | Stage loaded (`SYS-004`) |
| Layout | World: stage 24×11 cells scaled to viewport (letterboxed 16:9–21:9), background layers `AST-ENV-*` (far/mid/near) + foreground; gameplay layer (terrain, objects, Nivo, ghosts, VFX); camera follows Nivo horizontally (≤ 384 px pan). HUD top bar (height 96 px, safe-area aware): Pause icon button (left), stage title (caption), centre seal checklist chips `AST-UI-038`, shard pips `AST-UI-039`, right mode chip `AST-UI-040` (PLAN / RUN). HUD bottom row (lower third, thumb reach): Undo, Restart, Hint (Pip), Slipstream (Run only), Legend toggle; Echo status bar `AST-UI-037` above bottom row when a slab/fountain exists. World overlays: launch reticle `AST-UI-033` + power arc `AST-UI-034` around Nivo when `GRIPPED` in Plan Mode; last-grip marker `AST-OBJ-037`; ghost trail `AST-VFX-002/007` |
| Elements | Terrain sprites, objects `AST-OBJ-*`, Nivo sheets `ANM-CHAR-001..011`, ghost visuals, HUD buttons, reticle/arc, legend overlay (`AST-UI-032`) |
| States | `PLAN` (idle; aiming; device/echo tapped; undo available/disabled); `RUN` (launching; sliding; airborne; echo active; safe-return; sealed exit nudge); `PAUSED`; tutorial coach active; reduced-motion/high-contrast variants; sound-off captions |
| Actions | `CTRL-01`/`CTRL-12` aim+launch; `CTRL-02` toggle device; `CTRL-03` arm echo; `CTRL-04` undo; `CTRL-05` restart; `CTRL-06` hint; `CTRL-07` pause; `CTRL-11` fast-forward; Legend toggle shows surface/echo legend overlay (non-blocking, closes on tap) |
| Animations in / out | In `ANM-UI-002` + `ANM-PLAY-001` stage intro 400 ms; mode chip `ANM-UI-030`; objects `ANM-OBJ-*`; characters `ANM-CHAR-*`; VFX `ANM-VFX-*`; camera `ANM-CAM-001`; out `ANM-PLAY-004` |
| Sounds | Chapter ambient + `MUS-014` during runs; `MUS-011` in hazard stages; SFX `SFX-CHAR-*`, `SFX-OBJ-*`, `SFX-UI-*`; ducking and quiet dip per `animation-audio.md` §4–§5 |
| Back behaviour | Android back / Esc → `SCR-SYS-01` Pause (never exits) |
| Edge cases | Launch with < 16 px drag ignored; launch aimed into surface clamps; tapping device/echo during Run is ignored (shows mode chip RUN pulse); rapid taps debounce 150–300 ms; background auto-pause + save; low-FPS simulation catch-up rule (`mechanics.md` §4); undo disabled during Run; hint panel pauses Plan input until closed |
| Accessibility | Primary actions in lower third; 96×96 px min targets with 8 px gaps; focus order Pause → Undo → Restart → Hint → Slipstream → world objects in uid order; screen reader announces state changes ("Rune A lit", "Echo armed", "Run ended on grip pad"); numeric aim sliders (CTRL-12); never colour-only; reduced motion: fixed whole-stage camera, no screen shake, no slow-motion, static combo outlines; flash limits |
| Analytics | `ANL-007` stage_start; `ANL-016` run_launch; `ANL-011` undo_used; `ANL-010` hint_used; `ANL-012` stage_restart; `ANL-013` echo_recorded; `ANL-014` echo_activated; `ANL-015` shard_collected; `ANL-008` stage_complete; `ANL-009` stage_quit |

### `SCR-PLAY-03` — Story Beat Overlay

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-03` |
| Purpose | Deliver a 1–2 line memory beat or chapter line; skippable; replayable from Archive |
| Requirement IDs | REQ-015, REQ-018 |
| Preconditions | After Stage Complete, chapter opening/closing, or Archive replay |
| Layout | Dim scrim 35 %; bottom ribbon `AST-UI-035` (max-width 1500 px, safe-area): speaker portrait/icon (Pip `AST-CHAR-002`, Ysol `AST-CHAR-003`, Kael `AST-CHAR-004`, Nivo `AST-CHAR-001`, Cinderhart `AST-CHAR-005`, or narrator glyph), speaker name caption, line text body (max 2 lines), Skip button + Next chevron at right |
| Elements | Ribbon, portrait, speaker name, line 1/line 2, Skip, Next, beat counter (1/2) |
| States | Line 1 → Line 2; replay mode (no archive analytics); skipped |
| Actions | Tap/click/Space/Enter advances line; Skip closes after 0.5 s minimum display; back = Skip |
| Animations in / out | In `ANM-UI-026` 320 ms; out `ANM-UI-004` 160 ms |
| Sounds | `SFX-UI-005`/`006`; character non-verbal cue (`SFX-CHAR-012/015/016/017`) once per beat |
| Back behaviour | Android back / Esc = Skip beat (stays replayable) |
| Edge cases | Beats never lock progress; skipping is always allowed after 0.5 s; text 150 % wraps to 3 visual lines without clipping the ribbon (ribbon grows) |
| Accessibility | Captions on by default; sound-off fully readable; reduced motion: fade only; screen reader reads speaker then line |
| Analytics | `ANL-025` story_skipped (beat_id) when skipped; no event for normal completion beyond stage_complete |

### `SCR-PLAY-04` — Stage Complete

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-04` |
| Purpose | Celebrate the solve, show truthful summary and offer Next / Map |
| Requirement IDs | REQ-008, REQ-024 |
| Preconditions | `SYS-009` Stage Complete |
| Layout | World dimmed 45 % + `AST-VFX-016` confetti-snow + light pillar; centred panel `AST-UI-002` (900×720 px): "Stage Complete", stage title, shard row `AST-UI-039` (x/3), hint count, chain-event count (e.g. "Chain: 5 events"), buttons: Primary `Next Stage`, Secondary `Back to Map`; if last stage of a chapter: Primary `Continue` → chapter card |
| Elements | Panel, title, stage title, shard pips, stats lines, buttons |
| States | Normal; all-shards-collected flourish (+1 sparkle on shard row); finale variant (Continue → Final Decision flow) |
| Actions | Next Stage → next `SCR-PLAY-01`; Back to Map → `SCR-MENU-02`; Continue → `SCR-PLAY-03`/`SCR-PLAY-07`; back = Back to Map |
| Animations in / out | `ANM-PLAY-004` 1800 ms timeline (`DM-016`); buttons appear at 1200 ms; out `ANM-UI-002` |
| Sounds | Quiet dip 200 ms → `MUS-007` + `SFX-UI-010`; `SFX-UI-001` tap |
| Back behaviour | Back = Back to Map (stage already saved as complete) |
| Edge cases | Summary is truthful; rapid double-tap Next loads one stage; no purchases or ads ever |
| Accessibility | Reduced motion: static gold card, no slow-motion, instant count-up; focus on Next; screen reader announces summary lines |
| Analytics | `ANL-008` stage_complete (stage_id, shards, chain_events, hints_used, runs) |

### `SCR-PLAY-05` — Hint Panel

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-05` |
| Purpose | Show progressive, solver-validated hints; free and unlimited |
| Requirement IDs | REQ-014 |
| Preconditions | Tap Hint (`CTRL-06`) in Plan Mode or Pause |
| Layout | Panel `AST-UI-002` (760×520 px) anchored centre-top-right on landscape phones (does not cover Nivo): header "Pip's Hint" + tier dots (1/2/3), hint text (body, up to 3 lines), buttons: Primary `Next hint` (advances tier), Secondary `Got it` |
| Elements | Panel, tier dots, hint text, Next hint, Got it, Pip icon `AST-CHAR-002` |
| States | Tier 1, 2, 3; tier 3 repeats on further presses (Next hint label becomes "Got it" at tier 3); auto-assist pulse variant |
| Actions | Next hint → tier + 1 (max 3); Got it/back → close and return to Plan Mode |
| Animations in / out | `ANM-UI-003`/`004`; `ANM-CHAR-009` Pip look 600 ms |
| Sounds | `SFX-CHAR-009` v1–v2; `SFX-UI-005`/`006` |
| Back behaviour | Back closes panel |
| Edge cases | Hints cost nothing; no purchase prompt; text matches stage data hints; hint panel pauses plan input while open (no timer exists) |
| Accessibility | Tier dots also numeric ("Hint 2 of 3"); text 150 %; screen reader reads hint; keyboard H/Enter/Tab |
| Analytics | `ANL-010` hint_used (stage_id, tier) |

### `SCR-PLAY-06` — Final Decision

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-06` |
| Purpose | Present the Keeper's Choice after LVL-04-06: hold the seal or break it |
| Requirement IDs | REQ-015, REQ-016 |
| Preconditions | After LVL-04-06 Stage Complete and beat `STB-032`; `save.final_choice = pending` |
| Layout | Full-bleed Heart art (`AST-STORY-004`) dimmed 30 %; title "The Keeper's Choice"; two equal option cards (`AST-UI-003`, 640×560 px side by side, identical size/styling): A "Keep the Seal" (icon `AST-BRAND-004` + snowflake) with one line "Renew the winter; the world stays safe and still."; B "Break the Seal" (icon crest + ember) with one line "Let the spring return; the Cinderhart wakes beside you."; bottom: Secondary `Not yet` and Primary `Confirm choice` (enabled when an option is selected) |
| Elements | Two option cards, selection ring `AST-UI-023`, Not yet, Confirm choice, confirm dialog `SCR-SYS-05` |
| States | None selected; A selected; B selected; confirm dialog; locked after confirm (screen no longer reachable for a change in this save) |
| Actions | Tap card selects (ring + `SFX-UI-001`); Confirm → `SCR-SYS-05` "Are you sure? This ending will be remembered." (Stay / Confirm) → confirm → save `final_choice`, `ANL-018` final_choice_made → `SCR-PLAY-07` epilogue; Not yet → `SCR-MENU-02` (choice stays pending, `STB-032` replays on return) |
| Animations in / out | `ANM-PLAY-006` card reveal 600 ms; `ANM-UI-011` focus; `ANM-UI-003` confirm |
| Sounds | `MUS-009`; `SFX-UI-005`/`006`; quiet dip before epilogue |
| Back behaviour | Back = Not yet (no choice saved) |
| Edge cases | No timer, no default-selected option, no pressure copy; both options styled identically; after confirmation the other epilogue is shown in the Archive as an available card, not "lost" |
| Accessibility | Cards are toggle buttons with radio semantics; screen reader reads full option text + consequence line; reduced motion: static cards, no bloom |
| Analytics | `ANL-018` final_choice_made (choice A/B) |

### `SCR-PLAY-07` — Chapter / Epilogue Card

| Field | Content |
|---|---|
| Screen ID | `SCR-PLAY-07` |
| Purpose | Chapter opening/closing card or epilogue card with illustration and 2 lines |
| Requirement IDs | REQ-015, REQ-016 |
| Preconditions | Chapter start (`STB-001/009/017/025`), chapter closing (`STB-008/016/024`), epilogue (`STB-033/034`), credits coda (`STB-035`) |
| Layout | Full screen: illustration (`AST-STORY-001..004` chapter cards, `AST-STORY-005..008` archive cards, `AST-STORY-009/010` epilogues) 16:9 safe area; bottom ribbon `AST-UI-035` with 2 lines; buttons: Primary `Continue` (context: Begin Chapter / Back to Map / Continue to Credits); Secondary `Skip` (hidden only on the epilogue card's final line? Keep Skip always, but Continue is the only way forward) |
| Elements | Illustration, chapter title, two lines, Continue, Skip |
| States | Opening; closing; epilogue A; epilogue B; credits coda |
| Actions | Continue → next screen per flow (chapter opening → `SCR-PLAY-01`; closing → `SCR-MENU-02`; epilogue → `SCR-SYS-04` credits → `SCR-MENU-02` post-game; LVL-04-06 stage complete → `SCR-PLAY-06`); Skip → same destination |
| Animations in / out | `ANM-PLAY-005` 3200 ms on first display, `ANM-UI-002` |
| Sounds | `MUS-008` chapter milestone, `MUS-009` epilogue, `MUS-010` credits coda; quiet dip 300 ms before music |
| Back behaviour | Back = Skip (advances per flow) except on epilogue final card → back = Continue |
| Edge cases | All beats replayable from Archive; chapter cards count toward story completion; epilogue card saved to Archive once seen |
| Accessibility | Lines are text keys (not baked into illustration); reduced motion: static card, no aurora ribbons; screen reader reads title + lines |
| Analytics | `ANL-017` chapter_complete (chapter, shards); `ANL-019` epilogue_complete (choice A/B) on epilogue card Continue |

### `SCR-TUT-01` — Tutorial Coach Overlay

| Field | Content |
|---|---|
| Screen ID | `SCR-TUT-01` |
| Purpose | Non-blocking coach prompts on teaching stages (`TUT-001..016`) |
| Requirement IDs | REQ-013, REQ-018, REQ-019 |
| Preconditions | Coach flag not yet seen and `tutorial_complete = false` or tips re-enabled; stage in `SCR-PLAY-02` |
| Layout | Speech bubble (card `AST-UI-003`, 520×140 px) anchored below the top HUD, pointing toward the target; target highlight `ANM-TUT-003`; hand/arrow `ANM-TUT-001/002` or key glyphs; `Skip tips` small text button; no scrim, never blocks world input |
| Elements | Bubble, prompt text (≤ 14 words), highlight, pointer, Skip tips |
| States | Prompt shown; highlighted; complete; replayed from How to Play |
| Actions | Auto-advances when the taught action completes; Skip tips → sets `tutorial_complete = true` (coach prompts stop; replay via Settings → Show tips again); tap bubble dismisses current prompt |
| Animations in / out | `ANM-TUT-001..006`; `ANM-UI-026` reveal; reduced motion: static outline + arrow label |
| Sounds | `SFX-CHAR-009` hint look (soft) on show; no voice |
| Back behaviour | Back opens Pause (`CTRL-07`); prompts stay paused |
| Edge cases | Wrong input → gentle nudge `ANM-TUT-004` after 8 s inactivity or 3 ignored inputs; no timer pressure; prompt text respects 150 % size |
| Accessibility | Keyboard glyphs shown when keyboard active; sound-off text tag; screen reader announces prompt via polite live region |
| Analytics | `ANL-005` tutorial_step (prompt_id, outcome); `ANL-006` tutorial_complete when the last coach prompt resolves |

## 3. System UI rules

- **Main Menu:** 4 primary actions + Credits; Continue/Start Journey is the largest button; buttons in the lower half for one-hand reach; no first-launch walls (no ads, no purchase prompts, no consent wall — consent lives in Settings).
- **Back / navigation:** Back closes the top popup first, then returns to the parent screen. In gameplay, Back opens Pause and never exits. `SCR-PLAY-06` Back = "Not yet".
- **Rapid taps:** navigation, confirm and tab buttons debounce ≥ 300 ms; gameplay toggles debounce 150 ms; confirm buttons 300 ms; all claims idempotent.
- **Lifecycle:** pause on focus loss, calls and backgrounding; duck/mute audio; save snapshot atomically; resume to exact state (`SYS-006r`).
- **Popup/system rules table:**

| Popup / system | Rule |
|---|---|
| Rate prompt | `N/A — not included in this premium title (no store prompt). If added later: only after a positive moment, max once per 90 days, never after fail, dismissible equally.` |
| Consent / privacy | `SCR-SYS-03`: granular analytics-only choice, default off, reject as easy as accept, reopen from Settings; never shown on first launch. |
| Parent gate | `N/A — no purchases, external links, data sharing or social features; audience 13+.` |
| Ad offers | `N/A — no ads (ASM-003).` |
| Offline / error | Game is offline; local errors use plain-language toasts/dialogs; `SCR-SYS-07` for save recovery; never raw error codes. |
| Rapid taps / double click | Debounce rules above; toggles apply once per debounce window. |
| Toast / tooltip | Never blocks input; announced politely; auto-dismiss 2.4 s; reduced motion: fade only. |

## 4. Visual identity and 2.5D look

- **Five reference adjectives (repeated in every prompt):** **frost-luminous, storybook-soft, hand-carved, wistful, tactile**.
- **Six reference images (mood board in words):**
  1. A side-view cutaway of a snowbound village at dusk, warm amber windows glowing behind blue ice, chimney smoke frozen mid-curl.
  2. A snow fox kit crouched on a glassy ice lane, scarf trailing, reflected stars under its paws.
  3. A curling quarter-pipe of blue ice catching the aurora, tiny snow-motes suspended in the curve.
  4. A glass forest of frozen pines with a snow bunting mid-hop inside a clear ice block.
  5. An ancient ice hall with carved spiral runes, a translucent ghost elk walking a glowing lattice bridge.
  6. The Heart of the ice: a radiant crystal heart above a warm ember-lit giant sleeping beneath clear ice, snow falling upward as sparks.
- **Shape language:** rounded, toy-like forms; soft circles for snow and paws; frost-crystal diamonds for ice, shards and rewards; carved angular runes (hexagons, arches, spirals) for ancient devices; the fox is a rounded teardrop with a big brush tail; the elk is long and gentle; the Cinderhart is a massive rounded mountain-bear shape.
- **Material language:** clear blue ice with inner caustics and white frost rims; powder snow matte and soft; dark slate rock with snow caps; glowing warm amber hearth light; violet boost crystal with sharp facets; translucent ghost-frost (echo) with dashed rim; carved blue-grey ancient stone with gold seams.
- **Lighting:** fixed top-left 45° key light for all 2.5D art (below); in-world warm hearth glows (amber) contrast with cool moonlit ice (cyan/blue); reward hits add saturated cyan→gold→aurora bursts (reward-map §1); no harsh glare, no full-screen white flashes.
- **Silhouette and readability:** gameplay objects read at 96 px; Nivo is the brightest, highest-contrast actor (cream/rust fur vs blue ice); ghosts are semi-transparent teal-violet with dashed outlines and never read as solid; surfaces carry unique pattern + glyph (§5.3); foreground layers stay ≤ 35 % opacity over the gameplay band and never cover the bottom HUD row.
- **Camera relationship:** orthographic side view of a 24×11-cell stage (letterboxed within 16:9–21:9); background layers painted from the same side eye-line; parallax factors far 0.15 / mid 0.4 / near 0.8 / foreground 1.2 (`ASM`).
- **World progression (how each chapter looks new):**

| Chapter | Region | Palette | Motifs | Progress visible |
|---|---|---|---|---|
| CH-01 The Silent Village | Hearthmere | dusk indigo `#12233F` + warm amber `#FFC857` + ice `#8CE7FF` | lantern-posts, frozen cottages, icicle eaves, gate arch | windows glow after 01-06; gate opens |
| CH-02 The Slippery Forest | Slippery Forest | deep teal `#0F3340` + mint aurora `#7FFFE0` + snow `#EAF6FF` | glass pines, frozen brook, round creatures in ice, bunting | Pip freed; creatures shimmer awake after 02-06 |
| CH-03 The Forgotten Motion | Rimewright Halls | slate blue `#1B2A4A` + gold seams `#FFD166` + frost violet `#B388FF` | spiral runes, carved arches, echo fountains, ghost elk | murals light up after 03-06 |
| CH-04 The Last Slide | Heart of the Frost | midnight plum `#1A1633` + aurora `#8CEBFF`/`#FF9BD2` + ember `#FFB347` | crystal heart, star ceiling, sleeping Cinderhart embers | heart blooms; epilogues change the map |

- **Content to avoid / age appropriateness (13+, family-safe):** no gore, weapons, frightening monsters, horror faces, erotic content, real-world religious symbols, existing IP characters/logos, gambling/slot imagery, photorealism, harsh strobing, or text baked into art except the logo lockup.
- **Accessibility of art:** surface classes and echo states never rely on colour alone (glyph + pattern + sound); colour-blind high-distinction palette in §5.3; high-contrast mode adds 3 px outlines to gameplay objects; reduced-motion removes ambient drift/flashes.

## 5. Colour tokens

### 5.1 UI tokens

All contrast ratios are targets to verify with a contrast checker (`TC-A11Y-001`); values below are `ASM` design tokens.

| Token | Hex | Used for | Contrast target (vs background) |
|---|---|---|---|
| `--bg-deep` | `#0B1B2E` | deepest backdrop, scrims | — |
| `--bg-panel` | `#12304D` | panel base | — |
| `--surface` | `#1A4266` | cards, rows, panels | — |
| `--surface-raised` | `#23557F` | raised controls | — |
| `--border` | `#3E7BA6` | panel borders, 9-slice rims | ≥ 3:1 vs `--surface` |
| `--text-primary` | `#F2FAFF` | headings, body on panels | ≥ 10:1 vs `--surface` |
| `--text-secondary` | `#B8D4E8` | captions, labels | ≥ 6:1 vs `--surface` |
| `--accent-ice` | `#8CE7FF` | secondary highlight, links, focus accents | ≥ 4.5:1 vs `--bg-deep` |
| `--accent-warm` | `#FFC857` | primary CTA, reward warmth | ≥ 7:1 vs `--bg-panel` (with dark text `#1A2333`) |
| `--accent-warm-deep` | `#E8A93A` | primary CTA pressed/lip | — |
| `--success` | `#7BE3A8` | saved, consent saved | ≥ 4.5:1 vs `--bg-panel` |
| `--warning` | `#FFD166` | caution notes | ≥ 4.5:1 vs `--bg-panel` |
| `--error` | `#FF8A8A` | soft errors, validation | ≥ 4.5:1 vs `--bg-panel` |
| `--disabled` | `#5E7891` | disabled fills/text? | text uses `--text-secondary` at 60 % on `--disabled` fill (`#33485E`) for ≥ 3:1? No — disabled controls are exempt from contrast but keep ≥ 3:1 labels: use `#C9D8E6` on `#3A4F66` (≥ 4.5:1) |
| `--focus` | `#9FE8FF` | focus ring 3 px + 1 px `#0B1B2E` outer contour | ≥ 3:1 vs adjacent |
| `--selected` | `#BFEFFF` | selection ring / radio fill | ≥ 3:1 |
| `--pressed-tint` | `#D9A53B` | pressed primary fill | — |

Text on primary CTA uses `#1A2333` (dark ink) on `#FFC857` (≥ 9:1). Normal text ≥ 4.5:1; large text and essential UI ≥ 3:1 (rules owned by `accessibility-localization.md`).

### 5.2 UI depth tokens (2.5D look — shared with `art-assets.md` §3)

- **Light direction:** top-left 45° on every element; lit top-left edge highlight `#FFFFFF` 22 % overlay, shaded bottom-right edge `#06111F` 45 %.
- **Outlines:** 4 px `#0B1B2E` rounded joins at 1080p reference; inner contour 2 px `#06111F` 30 %.
- **Elevation stack (E0–E3):**

| Level | Use | Bevel/extrusion | Drop shadow (offset/blur/opacity/colour) | Border |
|---|---|---|---|---|
| E0 | world sprites, tiles, HUD icons | 0 px (sprites carry painted volume) | baked contact shadow in sprite | 3–4 px ink outline |
| E1 | panels, cards, tabs | 8 px | 0 / 6 / 12 px · 35 % · `#050E1A` | 3 px `--border` |
| E2 | popups, hint panel, pause | 12 px | 0 / 12 / 24 px · 45 % · `#050E1A` | 4 px `--border` |
| E3 | toasts, coach bubble (highest) | 12 px | 0 / 16 / 32 px · 50 % · `#050E1A` | 4 px `#8CE7FF` 60 % |

- **Buttons:** raised by their bevel height (primary 10 px, secondary 8 px, icon 8 px); on press move down by the bevel height, shadow shrinks, highlight dims (`ANM-UI-012`), release springs back (`ANM-UI-013`). Flat unshaded final rectangles are not allowed.
- **Gradients/gloss:** 2–3 stop vertical gradients on panels/buttons (e.g., `#23557F` → `#163A5C`); soft specular sweep on primary CTA; subtle 3 % grain on large panels.
- **Perspective cues:** popups/cards have a 3° top-face lean and 2–4 % squash perspective; stage nodes are soft extruded tokens.

### 5.3 Gameplay surface & echo kit (colour + pattern + glyph + sound; never colour alone)

| Class / state | Default hex | Colour-blind-safe hex | Glyph | Pattern | Sound | Motion/state cue |
|---|---|---|---|---|---|---|
| Slick Ice | `#BFE9FF` | `#D6EEFF` | ● circle | smooth gloss, thin white edge line, tiny star glints | `SFX-CHAR-003` slide | Nivo glides with speed trail |
| Slow Snow | `#E8EEF2` (shadow `#9AA7B5`) | `#F0F0F0` | ▲ triangle | dotted grain / powder dimples | `SFX-OBJ-007` crunch | Nivo slows; snow dust |
| Grip / Stop Slab | `#2E7C99` | `#0072B2` | ■ square | diagonal tread stripes (snow-brick) | `SFX-OBJ-006` thump | Nivo stops; ring `ANM-OBJ-029` |
| Boost Crystal | `#B388FF` | `#CC79A7` | ◆ diamond | chevron arrows `>>>` | `SFX-OBJ-008` whoosh | sparkle trail + speed lines |
| Echo state (ghost / echo device) | `#9FE8FF` + `#B388FF` | `#CC79A7` dashed | ◈ nested diamond | dashed outline + scan rings | `SFX-OBJ-015` bell | translucent, never solid-looking |
| Hazard (rock / snowbank) | `#6B7A8C` (snow cap `#F7FBFF`) | `#4D4D4D` | ✕ cross | diagonal hatch band on ledge edge | `SFX-OBJ-011` poof | snow puff on catch |
| Rune Switch | off `#7FA8C4` / on `#FFD166` | off `#B8C7D6` / on `#E69F00` | ⬢ hexagon | hex ring | `SFX-OBJ-002` | ring flash on activate |
| Pressure Plate | up `#7FA8C4` / pressed `#FFD166` | up `#B8C7D6` / pressed `#E69F00` | ▣ square-in-square | inner ring + holder glyph (Nivo/echo) | `SFX-OBJ-003`/`004` | plate sinks and stays |
| Memory Slab | idle `#6FA8DC` / recorded `#9FE8FF` / armed `#FFD166` | `#56B4E9` / `#9FE8FF` / `#E69F00` | ✺ spiral | concentric spiral + small path ribbon | `SFX-OBJ-012..014` | ribbon preview when recorded |
| Echo Fountain | idle `#6FA8DC` / armed `#FFD166` | `#56B4E9` / `#E69F00` | arch rune (3 variants: antlers / snowball / wing) | arch with three dots | `SFX-OBJ-014`/`015` | swirl during playback |
| Echo Bridge | solid `#9FE8FF` / inert `#3A5A78` dashed | `#56B4E9` / dashed | ◈ lattice | lattice weave | `SFX-OBJ-016` | solidifies while echo overlaps |
| Echo Door | closed `#4B7FA6` / open `#FFD166` | `#0072B2` / `#E69F00` | ◈ in arch | two socket pips (held = filled) | `SFX-OBJ-017`/`018` | pips light one by one |
| Echo Shard | `#FFE29A` | `#F0E442` | ✦ four-point star | sparkle ring | `SFX-OBJ-012` | gentle bob idle |
| Exit Crystal | sealed `#7FA8C4` / open `#FFD166` | `#B8C7D6` / `#E69F00` | ✧ eight-point crystal | star flare | `SFX-OBJ-024`/`023` | opens with light pillar |
| Avalanche sweep zone | `#DDE9F5` 40 % + hatch | hatch | ✕ repeated | diagonal hazard hatch | `SFX-OBJ-025` rumble | snow curtain while active |

Reward-hit colours below are owned by `reward-map.md` §1 (not repeated here). High-contrast mode adds a 3 px `#FFFFFF` outer contour to all gameplay objects and switches to the colour-blind-safe column.

## 6. Typography

- **Display font:** `AST-FONT-001` **Fredoka** (SIL OFL 1.1; fallback `Arial Rounded MT Bold`, `Segoe UI`, sans-serif) — titles, stage names, buttons, chapter cards. Soft rounded geometry matches the shape language.
- **Body font:** `AST-FONT-002` **Nunito Sans** (SIL OFL 1.1; fallback `Segoe UI`, `Roboto`, sans-serif) — body, captions, hints, dialogue.
- Licences recorded in `release-legal.md` §5.5 (`LIC-001`, `LIC-002`); verification of licence files pending at download.

| Style | Font | Size / line height at 1920×1080 (px) | Weight | Use |
|---|---|---|---|---|
| Title | Fredoka | 72 / 82 | SemiBold 600 | Screen titles, chapter titles |
| Heading | Fredoka | 44 / 54 | Medium 500 | Stage titles, section headings |
| Body | Nunito Sans | 28 / 40 | Regular 400 | Dialogue, hints, descriptions |
| Button | Fredoka | 30 / 38 | Medium 500 | Button labels |
| Caption | Nunito Sans | 22 / 30 | SemiBold 600 | Labels, captions, metadata |
| Number | Fredoka | 34 / 40 | Medium 500 | Counters (shards, chain count) |

- Minimum body size 22 px at 1080p (≈ 11 sp on a 6" phone); **Text size setting 100 % / 150 %** scales body/button/caption/heading by 1.5× with reflow; layouts tested at both (`TC-UI-009`). Text expansion allowance 35 % for future languages. No text is baked into images; every string is a localization key. English glyph coverage for Fredoka/Nunito Sans (Latin-ext) to verify at font download; RTL `N/A — English launch only`.

## 7. Layout and resolution

- **Reference resolution:** 1920×1080 landscape; CanvasScaler "Scale With Screen Size", match 0.5, reference 1920×1080; safe-area root applies `Screen.safeArea` insets to all HUD and panels.
- **Supported aspect ratios:** 16:9 to 21:9 on mobile landscape (1920×1080 → 2520×1080); tablets 4:3/16:10 letterboxed with side vignette; desktop windows 1280×720 → 2560×1440 resizable; gameplay world letterboxes/pillarboxes inside the safe area with `--bg-deep` bars; HUD anchors to the safe area, not the bars.
- **Spacing scale (8 px base):** 4, 8, 12, 16, 24, 32, 48, 64 px; component paddings: panel 32 px, card 24 px, button horizontal 40 px, gap between adjacent touch targets ≥ 8 px.
- **Touch targets:** every interactive element ≥ 96×96 px at 1080p (≈ 48×48 dp), primary actions in the lower third on phones.
- **Stage world:** 24×11 cells × 96 px = 2304×1056 px; camera viewport 1920×1080 with horizontal pan ≤ 384 px; at 21:9 the full width is visible without pan (nice-to-have, verified in layout tests).
- **Layout test matrix:** (1) 1920×1080 16:9 baseline; (2) 2340×1080 19.5:9 notch; (3) 2400×1080 20:9 punch-hole; (4) 2520×1080 21:9; (5) 2560×1600 16:10 tablet; (6) 2048×1536 4:3 tablet; (7) 1280×720 desktop minimum — each at text 100 % and 150 % (`TC-UI-009`).

## 8. Components

Every component uses the depth tokens in §5.2 and the state animations in `animation-audio.md` §2.1.

| Component | States | Size (px at 1080p) | Depth | Animations (`ANM`) | Sounds (`SFX`) |
|---|---|---|---|---|---|
| PrimaryButton | default, pressed, disabled, focused | 560×140 (9-slice border 48) | E1, bevel 10 px | UI-010, 011, 012, 013, 014 | UI-001 v1–v3 |
| SecondaryButton | default, pressed, disabled, focused | 560×120 (border 40) | E1, bevel 8 px | UI-010..014 | UI-001 |
| IconButton | default, pressed, disabled, focused | 96×96 (border 24) | E1, bevel 8 px | UI-010..014 | UI-001 |
| Toggle | on, off, focused, disabled | 112×60 (asset 256×128) | E1 | UI-017 | UI-003 / 004 |
| Slider | default, dragging, focused, disabled | track 420×24, knob 64×64 (hit 96×96) | E1 | UI-018, 019 | UI-001 on release |
| Tab | default, selected, focused | 280×88 | E1 | UI-021, 011 | UI-007 v1–v2 |
| Card | default, locked, completed, selected | 9-slice border 48; 640×560 / 720×420 / 520×140 | E1 | UI-025, 026 | UI-005 |
| Popup | open, closed | 9-slice border 56; 640–900 wide | E2 | UI-003, 004 | UI-005 / 006 |
| Toast | info, comfort, assist | 9-slice border 40; max width 900×88 | E3 | UI-006 | UI-011 soft |
| ProgressBar | empty → full | 512×32 (asset 512×64) | E1 | UI-020 | — |
| ShardChip | default, count-up | 320×88 | E1 | UI-029 | OBJ-012 |
| StageNode | locked, available, available+selected, completed, completed+selected | 192×192 | E2 | MAP-001, UI-028, UI-014 | UI-011 / 008 |
| ChapterNode | locked, available, complete | 256×256 | E2 | MAP-001, MAP-004, MAP-005 | UI-011 |
| SealChip | unmet, met | 256×88 | E1 | UI-026 | OBJ-002 / 003 |
| EchoStatusBar | none, recording, recorded, armed, playing | 512×72 | E1 | OBJ-007, 008, 009, 010 | OBJ-013..015 |
| LaunchReticle + PowerArc | hidden, aiming, locked | 256×256 / 512×512 | world (E0) | OBJ-023, 024 | OBJ-009 |
| FocusRing | hidden, focus, focus+pulse | 9-slice border 32 | E2 | UI-008 | — |
| DialogueRibbon | line 1, line 2, replay | 9-slice border 40; 1500×220 | E2 | UI-026, 004 | UI-005 / 006 |
| Tooltip | hidden, shown | max 520×180 | E3 | UI-007 | — |
| ConfirmDialog | confirm, cancel | 640×420 | E2 | UI-003, 004, 016, 017 | UI-005 / 006 / 009 |

## 9. Icon and asset inventory (UI)

All UI assets are 2.5D look (see `art-assets.md` §3), generated originals, prompt rows in `asset-engine.md`. Format PNG with alpha, sRGB; atlas `UI` ≤ 2048² pad 4 px (no mipmaps for UI), `Icons` 1024²; compression ASTC 6×6 mobile / BC7 desktop. Source/licence: project-owned generated. Naming: `ui_<group>_<name>_<state>.png`.

| Asset ID | Name | Type | Size (px) | States / variants | Format | Atlas | Notes |
|---|---|---|---|---|---|---|---|
| `AST-UI-001` | Panel 9-slice | UI frame | 512×512 | default | PNG alpha | UI | border 48; E1; inner fill `--surface` |
| `AST-UI-002` | Popup 9-slice | UI frame | 512×512 | default | PNG alpha | UI | border 56; E2 |
| `AST-UI-003` | Card 9-slice | UI frame | 512×512 | default | PNG alpha | UI | border 48; E1; lighter rim |
| `AST-UI-004` | Toast 9-slice | UI frame | 512×256 | default | PNG alpha | UI | border 40; E3 |
| `AST-UI-005` | Primary button default | UI button | 512×256 | default | PNG alpha | UI | 9-slice border 48; amber gradient |
| `AST-UI-006` | Primary button pressed | UI button | 512×256 | pressed | PNG alpha | UI | reduced lip, darker amber |
| `AST-UI-007` | Primary button disabled | UI button | 512×256 | disabled | PNG alpha | UI | slate gradient, no glow |
| `AST-UI-008` | Primary button focused | UI button | 512×256 | focused | PNG alpha | UI | focus ring `#9FE8FF` |
| `AST-UI-009` | Secondary button default | UI button | 512×256 | default | PNG alpha | UI | 9-slice border 40; ice-blue gradient |
| `AST-UI-010` | Secondary button pressed | UI button | 512×256 | pressed | PNG alpha | UI | — |
| `AST-UI-011` | Secondary button disabled | UI button | 512×256 | disabled | PNG alpha | UI | — |
| `AST-UI-012` | Secondary button focused | UI button | 512×256 | focused | PNG alpha | UI | — |
| `AST-UI-013` | Icon button default | UI button | 256×256 | default | PNG alpha | UI | 9-slice border 24 |
| `AST-UI-014` | Icon button pressed | UI button | 256×256 | pressed | PNG alpha | UI | — |
| `AST-UI-015` | Icon button disabled | UI button | 256×256 | disabled | PNG alpha | UI | — |
| `AST-UI-016` | Icon button focused | UI button | 256×256 | focused | PNG alpha | UI | — |
| `AST-UI-017` | Toggle on | UI control | 256×128 | on | PNG alpha | UI | knob right, amber track |
| `AST-UI-018` | Toggle off | UI control | 256×128 | off | PNG alpha | UI | knob left, slate track |
| `AST-UI-019` | Slider track | UI control | 512×64 | default | PNG alpha | UI | 9-slice border 24 |
| `AST-UI-020` | Slider knob | UI control | 128×128 | default | PNG alpha | UI | ice crystal knob |
| `AST-UI-021` | Tab selected | UI control | 512×128 | selected | PNG alpha | UI | underline glow |
| `AST-UI-022` | Tab default | UI control | 512×128 | default | PNG alpha | UI | — |
| `AST-UI-023` | Focus ring 9-slice | UI frame | 256×256 | default | PNG alpha | UI | border 32; `#9FE8FF` 3 px |
| `AST-UI-024` | Chapter node available | UI node | 256×256 | available | PNG alpha | UI | crest token |
| `AST-UI-025` | Chapter node complete | UI node | 256×256 | complete | PNG alpha | UI | gold rim + tick |
| `AST-UI-026` | Chapter node locked | UI node | 256×256 | locked | PNG alpha | UI | frosted + lock |
| `AST-UI-027` | Stage node available | UI node | 192×192 | available | PNG alpha | UI | snow-medallion |
| `AST-UI-028` | Stage node completed | UI node | 192×192 | completed | PNG alpha | UI | gold rim + tick |
| `AST-UI-029` | Stage node locked | UI node | 192×192 | locked | PNG alpha | UI | frosted + lock |
| `AST-UI-030` | Progress bar fill | UI control | 512×64 | default | PNG alpha | UI | 9-slice border 24 |
| `AST-UI-031` | HUD icon atlas | UI icon atlas | 1024×1024 | 16 icons × 128 px | PNG alpha | Icons | pause, undo, restart, hint-Pip, sound on, sound off, music, settings, back, archive, shard, fast-forward, legend, close, check, lock |
| `AST-UI-032` | Surface legend icons atlas | UI icon atlas | 1024×1024 | 12 icons × 256 px | PNG alpha | Icons | slick ●, slow ▲, grip ■, boost ◆, echo ◈, hazard ✕, rune ⬢, plate ▣, slab ✺, shard ✦, door ◈, exit ✧ |
| `AST-UI-033` | Launch reticle | UI/world indicator | 256×256 | default | PNG alpha | UI | ring + arrow |
| `AST-UI-034` | Power meter arc | UI/world indicator | 512×512 | default | PNG alpha | UI | 180° arc, tick marks every 10 % |
| `AST-UI-035` | Dialogue ribbon 9-slice | UI frame | 512×256 | default | PNG alpha | UI | border 40; E2 |
| `AST-UI-036` | Shard counter chip | UI chip | 384×128 | default | PNG alpha | UI | 9-slice border 32 |
| `AST-UI-037` | Echo status bar | UI chip | 512×96 | default | PNG alpha | UI | 9-slice border 24; states via tint/icon |
| `AST-UI-038` | Seal checklist chip | UI chip | 256×96 | unmet, met | PNG alpha | UI | 2 state variants (generated as one asset, tinted) |
| `AST-UI-039` | Shard pips row | UI chip | 384×96 | 0/3..3/3 via overlay | PNG alpha | UI | 3 pip slots |
| `AST-UI-040` | Mode chip (PLAN/RUN) | UI chip | 384×128 | plan, run | PNG alpha | UI | label applied by text component |

Fonts (source-only): `AST-FONT-001` Fredoka (Display, SIL OFL 1.1), `AST-FONT-002` Nunito Sans (Body, SIL OFL 1.1) — see §6 and `release-legal.md` §5.5.

Audio is cross-referenced in `animation-audio.md` (`SFX-*`, `MUS-*`, `HAP-*`). **Placeholder policy:** prototype grey-box UI uses `TEMP-ASSET-*` placeholders mapped in `test-notes.md` §5; none may ship in release.

## 10. Unity scene and prefab plan

- **Scenes:** `Boot` (Boot + Menu + Map + Archive + Settings as additive UI scenes: `UI_Menu`, `UI_Map`, `UI_Archive`, `UI_System`), `Gameplay` (`Stage_World` + `UI_Play` + `UI_Overlays`), `Cinematic` (Story Beat and Chapter/Epilogue cards). Load strategy: `Boot` stays loaded; `Gameplay` loads additively on Begin and unloads on Quit to Map; `Cinematic` loads on demand.
- **Prefabs:** `P_PrimaryButton`, `P_SecondaryButton`, `P_IconButton`, `P_Toggle`, `P_Slider`, `P_Tab`, `P_Card`, `P_Popup`, `P_Toast`, `P_ConfirmDialog`, `P_HintPanel`, `P_PausePopup`, `P_StageNode`, `P_ChapterNode`, `P_SealChip`, `P_ShardPips`, `P_ModeChip`, `P_EchoStatusBar`, `P_DialogueRibbon`, `P_CoachBubble`, `P_LaunchReticle`, `P_PowerArc`, `P_StageTile (per terrain)`, `P_Object_<kind>` (`OBJ-001..030`), `P_GhostEcho`, `P_Vfx_<name>`.
- **Canvas structure:** `Canvas_Boot` (Screen Space Overlay, sorting order 0), `Canvas_WorldHud` (Screen Space Camera, order 10, safe-area root), `Canvas_Popup` (Screen Space Overlay, order 20), `Canvas_Toast` (order 30). CanvasScaler: Scale With Screen Size 1920×1080, match 0.5. All UI under one `SafeAreaRoot` component.
- **UI navigation stack:** `UIManager` (`GAME-UI-01`) keeps a stack of screens/popups; only the topmost modal accepts input; popup stacking max 2 (dialog over popup); `Esc`/Android back pops.
- **World layer and animation hierarchy (sorting order):** background far `-30`, mid `-20`, near `-10`, stage terrain/objects `0`, Nivo/ghosts `5`, world VFX `8`, camera pan `ANM-CAM-001`, foreground `20` (opacity ≤ 35 %), HUD canvas `10`, popup `20`, toast `30`. Parallax factors far 0.15, mid 0.4, near 0.8, foreground 1.2.
- **Folder structure (Unity project, build start):** `Assets/Scripts/{Domain,Application,Infrastructure,Presentation,Content}`, `Assets/Prefabs/{UI,World,Objects,VFX}`, `Assets/Scenes/`, `Assets/Art/{UI,Env,Char,Obj,Vfx,Story,Brand}`, `Assets/Audio/{Music,SFX,UI}`, `Assets/Data/{Stages,Strings,AudioMap}`, `Assets/Resources/` (bootstrap only), `Assets/Addressables/` (art/audio groups), `Assets/Tests/{EditMode,PlayMode}`, `Assets/ThirdParty/`. Addressables groups: `art_ui`, `art_env_c1..c4`, `art_char`, `art_obj`, `art_vfx`, `audio_sfx`, `audio_music`, `data_stages`; unload gameplay groups on Quit to Map.

## 11. UI acceptance criteria

- [x] Every screen and popup has an ID, layout, elements, states and edge cases (§1–§2, 19 screens; N/A screens listed with reasons).
- [x] Every interactive element has an asset ID or a defined typography token (§8–§9).
- [x] Every component has every required state and a focus state where keyboard is used (§8).
- [x] 2.5D look is applied consistently with no flat unshaded final rectangles (§4, §5.2; `art-assets.md` §3).
- [x] Every background/foreground/character/button state has real `ANM` IDs per animation module (§2, §8; `animation-audio.md`).
- [x] Dopamine colour combo from `reward-map.md` §1 is wired to combo/reward UI elements (§5.3 cross-reference; `SCR-PLAY-02`, `SCR-PLAY-04`).
- [ ] All layouts pass the resolution test matrix without overlap or clipping — `HOLD` until layout tests run on a build (`TC-UI-009`).
- [x] Text remains readable at 150 % without losing actions (§6–§7; test `TC-UI-009`).
- [x] No colour-only information and no unsafe flashing (§5.3; flash limits in `accessibility-localization.md`).
- [x] All sounds, animations and analytics events use real IDs (§2; IDs defined in owning files).
- [x] First-launch overlays comply with ethics rules: none exist (no ads/purchases/consent wall).
- [ ] Back, debounce, focus loss and pause rules are verified on a build — `HOLD` (`TC-UI-001..007`).
