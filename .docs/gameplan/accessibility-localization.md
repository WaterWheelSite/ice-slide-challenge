# Accessibility and Localization — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/accessibility-and-localization.md`. This file owns the measurable accessibility and localization rules. UI layout (`screens-and-ui.md`), animation/audio (`animation-audio.md`) and reward map (`reward-map.md`) reference these rules. Target: WCAG 2.2 AA for UI plus mobile platform accessibility guidance. Ethics owner: `references/ethics.md` rule 13 (`EQ-19`).

## 1. Accessibility requirements

| Area | Requirement | Measurement / acceptance | Test IDs |
|---|---|---|---|
| Colour and contrast | Normal text ≥ **4.5:1**; large text (≥ 24 px or ≥ 19 px bold at 1080p) and essential UI ≥ **3:1**; colour is never the only signal | Contrast check on every token pair in `screens-and-ui.md` §5.1 and every art/caption pair; colour-blind simulation pass on all gameplay and UI colour pairs | `TC-A11Y-001`, `TC-A11Y-002` |
| Colour-blind modes | **High-distinction palette** variant (Settings → Accessibility → Colour-blind palette) plus shape glyph + pattern + label backup for every colour-coded gameplay element (surfaces, echo state, switches, plates, shards, doors, exit) | Protanopia, deuteranopia and tritanopia simulation of every surface/echo/device pair; every element in `art-assets.md` §4 carries a glyph and pattern; no puzzle solvable by colour alone | `TC-A11Y-002`, `TC-A11Y-003` |
| Sound-off play | Whole game completable with sound off (App/Settings mute); every critical audio cue has a visual, text or haptic substitute; dialogue always on-screen text | Complete tutorial + CH-01 and solve LVL-02-01/03-04 with audio muted; every `SFX`/`MUS` row lists a sound-off visual substitute (`animation-audio.md` §3.1) | `TC-A11Y-004`, `TC-AUD-006` |
| Reduced motion | Settings toggle removes screen shake, slow-motion, camera pan, parallax, ambient drift, flash pulses, bounce/overshoot; replaces with static colour, outline, label or sound | Compare every `ANM`/`DM` row with mode on; no disallowed motion; full reduced-motion playthrough; `reward-map.md` §2 reduced column implemented | `TC-A11Y-006`, `TC-ANI-006` |
| Flash / photosensitivity | **≤ 3 flashes per second**; no full-screen white flash; no strobing from ice glints, echo flashes, combo steps or slow-motion payoffs; respect WCAG 2.2.2 / platform guidance | Frame-by-frame flash analysis of every `ANM-VFX-*` / `ANM-OBJ-*` / `DM` peak (combo steps 1–6, exit flare, echo playback); instrumented test | `TC-A11Y-005`, `TC-ANI-005` |
| Text size | Settings option **100 % / 150 %** of body text without clipping, overlap or losing actions; all 6 type styles scale by 1.5× with reflow | Layout tests at 100 % and 150 % on the 7-case matrix (`screens-and-ui.md` §7); all screens and popups | `TC-A11Y-007`, `TC-UI-009` |
| Screen reader and semantics | Every interactive element has a label + role; state changes announced (Plan/Run, rune lit, echo armed, run ended, stage complete, consent); popups announce title | Screen-reader pass (TalkBack/VoiceOver/NVDA) on menu, map, archive, gameplay HUD, settings, consent | `TC-A11Y-013` |
| Keyboard and desktop navigation | Complete play and navigation with keyboard: Tab/Shift+Tab order, Enter/Space activate, Esc back, arrow keys aim/power, Space launch; visible focus ring `#9FE8FF` 3 px; no focus trap outside modals | Full menu, gameplay (solve LVL-01-01/02-01) and consent flows by keyboard only | `TC-A11Y-012`, `TC-UI-010` |
| Touch targets and one-hand play | Minimum **96×96 px at 1080p (≈ 48×48 dp)** targets with ≥ 8 px gaps; primary actions (Launch/aim zone, Undo, Restart, Hint, Pause, Fast-forward) in the lower third on phones | Measure every interactive bound in the layout report; one-hand reach check on 6" phone; aim gesture usable from either side | `TC-A11Y-008`, `TC-UI-008` |
| Haptics toggle | Independent on/off in Settings (default **off**); haptics never the only feedback | Toggle test; every `HAP` has visual + sound fallback (`animation-audio.md` §3.3) | `TC-A11Y-009` |
| High contrast | Optional high-contrast mode: 3 px `#FFFFFF` outer outline on gameplay objects, stronger panel borders, darker scrims | Visual check in low-light and bright-light scenarios on 3 devices | `TC-A11Y-010` |
| Captions and text alternatives | Captions default On for non-verbal character cues and story lines; no meaning carried by sound alone; all story beats on-screen text | Review every `SFX` row for substitute; captions set to On in fresh save; sound-off playthrough | `TC-A11Y-004`, `TC-AUD-006` |
| Accessible tutorial | Tutorial follows `mechanics.md` §5 and its accessibility variants: keyboard glyphs, captions, reduced-motion static outlines; skip/replay via Settings | Tutorial pass in standard, sound-off and reduced-motion modes; keyboard-only tutorial | `TC-TUT-001..004`, `TC-A11Y-015` |
| Pause and exit | Pause/leave safely without losing completed progress; Android back never exits mid-stage; background auto-pause | Navigate every screen with back/Home paths; kill app mid-stage and relaunch | `TC-UI-004`, `TC-UI-005` |

Accessibility is part of the Ethics Audit (`ETH-026..ETH-031`, `EQ-19`).

## 2. Settings surface (owned layout in `screens-and-ui.md` §2 `SCR-SYS-02`)

| Setting | Control | Default | Options | Applies to |
|---|---|---|---|---|
| Music volume | Slider | 80 % | 0–100 % | `MUS-*` |
| SFX volume | Slider | 80 % | 0–100 % | `SFX-*` world |
| UI volume | Slider | 80 % | 0–100 % | `SFX-UI-*` |
| Mute all | Toggle | Off | On/Off | All audio |
| Haptics | Toggle | **Off** | On/Off | `HAP-001..007` |
| Reduced motion | Toggle | Off | On/Off | All motion/flash/slow-mo/parallax |
| High contrast | Toggle | Off | On/Off | Gameplay outlines/UI borders |
| Colour-blind palette | Segmented | Default | Default / High-distinction | Surface/echo/device/UI colours |
| Captions | Toggle | **On** | On/Off | Non-verbal cues, story lines |
| Text size | Segmented | 100 % | 100 % / 150 % | All text styles |
| Aim mode | Segmented | Drag | Drag / Numeric sliders | `CTRL-01` / `CTRL-12` |
| Fast-forward behaviour | Segmented | Hold | Hold / Toggle | `CTRL-11` |
| Show aim numbers | Toggle | Off | On/Off | Reticle/power readout |
| Show tips again | Action | — | Resets coach flags | `GAME-TUT-01` |

All settings persist in `save-settings` (part of the single save file, `technical-plan.md` §3) and apply live.

## 3. Localization

- **Launch languages:** **English (en) only** (`ASM-014`; confirmed at Checkpoint 2 or changed if user answers OQ-009). Strings are externalised into Unity Localization string tables (keys `STR-*`) from day one so later languages need no code change.
- **String keys:** every player-facing string uses a unique key (`STR-<SCREEN/TUT/STB/LVL/ERR>-…`); no text baked into images (exception: the logo lockup `AST-BRAND-002`, which is brand art and also duplicated in the store metadata). Story beats use `STR-STB-NNN-A/B`; stage titles `STR-LVL-CC-NN`; tutorial `STR-TUT-NNN`; UI labels `STR-UI-*`; hints `STR-LVL-CC-NN-H1..H3`.
- **Fonts:** Fredoka (`AST-FONT-001`) and Nunito Sans (`AST-FONT-002`) cover Latin + Latin-ext; fallback chain Fredoka → `Arial Rounded MT Bold` → `Segoe UI` → sans-serif; Nunito Sans → `Segoe UI` → `Roboto` → sans-serif. Missing-glyph check at build (no tofu). Licences in `release-legal.md` §5.5 (`LIC-001`, `LIC-002`).
- **Text expansion:** layouts allow at least **35 %** expansion for body/button text; test with a long German-like pseudo-localization string set (`TC-A11Y-014`).
- **Right-to-left:** `N/A — English-only launch`; if Arabic/Hebrew are added later, mirror layouts, mirror icons (back arrows), use RTL font fallbacks and test.
- **Formatting:** numbers use invariant digits (no localised grouping needed for counts ≤ 72); dates only appear in `decided_at` (not shown); plural rules via Unity Localization smart strings for "shard/shards" and "hint/hints".
- **Workflow:** string key extraction → pseudo-localization test → translation (future) → in-context QA → store metadata localization. All keys must resolve; missing key → `ERR-UI-001` fallback to key text + dev log.
- **Content check:** age-appropriate (13+ family-safe) wording in every string; no guilt/shame/panic copy (`ethics-audit.md` `ETH-011`).
- **Store listings:** English metadata at launch; follow `release-legal.md` §3. Localized metadata only when new languages ship.

## 4. Accessibility × gameplay design notes

- **No timing pressure:** the game is untimed and has no fail state, so motor-impaired players can plan at their own pace; the only timing in the game is the deterministic simulation, which the player watches (not reacts to).
- **Numeric aim path:** `CTRL-12` exposes angle (5° steps) and power (5 % steps) sliders with numeric readouts; a player who cannot drag accurately can still solve every stage (solver-validated hints provide exact numbers at tier 3).
- **Fast-forward** (`CTRL-11`) compresses run playback ×2 without changing results; it also shortens motion exposure.
- **Readability of surfaces:** every surface class shows glyph + pattern + sound; the Legend toggle in the HUD shows the full legend at any time without leaving the stage.
- **Echo state:** ghosts are translucent dashed teal-violet forms plus text tag "Echo replaying" (captions On) so colour-blind and low-vision players distinguish them from real Nivo.
- **Photosensitivity:** the brightest reward steps are limited to 140–1400 ms bursts with no repeating strobe; step 5 slow-motion does not flash; step 6 aurora ribbons drift slowly; reduced-motion replaces all of them with static cards/labels (`reward-map.md` §1–§2).

## 5. Acceptance criteria

- [x] Every accessibility item has a measurable acceptance criterion and a test case (`TC-A11Y-*`, `TC-UI-*`, `TC-TUT-*`).
- [x] A sound-off playthrough and a reduced-motion playthrough are in the test plan (`TC-A11Y-004`, `TC-A11Y-006`).
- [x] Colourblind variants, high-contrast option and photosensitivity review are specified (§1; `art-assets.md` §4).
- [x] Keyboard-only flow and screen-reader labels are specified (§1).
- [x] Launch languages, fonts, RTL plan, expansion rule and string-key workflow are specified (§3).
- [x] No text is baked into images (except the brand logo lockup, stated).
- [x] Settings contain independent sound, music, UI, haptics and reduced-motion toggles (§2).
- [x] Touch targets and focus order are measured; one-hand play is validated by design and planned tests (§1).
- [ ] All measurable checks pass on a build — `HOLD` until tests run (`test-notes.md` §6).
