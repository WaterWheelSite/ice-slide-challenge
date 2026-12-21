# Release, Legal and Production — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/release-and-legal.md`. Preset: **Standard** → checklist-level outputs. Policy register: `registers/policy-register.md` (`POL-001..010`); ethics: `ethics-audit.md`; risks: `registers/risk-register.md`; licence rows below use `LIC-<NNN>` and are listed in `registers/id-registry.md`.

## 1. Policy register summary

All platform rules live in `registers/policy-register.md`; sources were reachability-checked 2026-12-21 (HTTP 200). Every value is conservative and marked **verify current platform policy** at build and submission.

| POL ID | Platform | Rule | Conservative value used |
|---|---|---|---|
| `POL-001` | Google Play | Developer Program Policies | No ads, no IAP, no personal data; 13+; truthful listing |
| `POL-002` | Google Play | Target API level | Target API required at build time; minSdk 26 |
| `POL-003` | Apple App Store | App Review Guidelines | Complete age rating and privacy details; no tracking; no ads/IAP |
| `POL-004` | Google Play + App Store | IARC age rating | Truthful questionnaire; expect Teen/12+ equivalent; verify outcome |
| `POL-005` | Google Play | Data safety | Optional analytics only (app activity, not linked, not shared, encrypted, deletable); no data if declined |
| `POL-006` | Apple App Store | App privacy details | "Data Not Linked to You": Usage Data (product interaction) optional, no tracking, no ATT prompt |
| `POL-007` | Google Play | Store listing assets | 512×512 icon, 1024×500 feature graphic, ≥ 2 screenshots (plan 6), descriptions within current limits |
| `POL-008` | Apple App Store | Product page assets | Required device-size screenshots from release build, 1024×1024 icon, optional preview |
| `POL-009` | ESRB | Rating categories | IARC questionnaire; family-safe descriptors (no violence, gambling, ads, IAP) |
| `POL-010` | PEGI | Age rating categories | IARC PEGI questionnaire; expect PEGI 7/12 (ASM); verify outcome |

Desktop distribution at launch is direct download (no storefront fixed); if a desktop storefront is chosen later, add `POL` rows before submission (`POL-Registry` note).

## 2. Production plan and scope

### 2.1 MVP scope (what ships at launch)

- **Game:** 24 stages across 4 chapters (`CH-01..CH-04`), all mechanics `MECH-001..019`, 11 echo timelines `ECHO-01..11`, 35 story beats (`STB-001..035`), final decision with 2 epilogues, Echo Archive (memories, chapters, epilogues, shard counts).
- **Screens:** 19 screens (`SCR-*`), 3-tier free hints, tutorial coach `TUT-001..016`, undo/restart/pause/fast-forward, settings (audio, controls, accessibility, data), consent screen, save recovery, credits.
- **Systems:** `GAME-CORE-01`, `GAME-INPUT-01`, `GAME-STAGE-01`, `GAME-SLIDE-01`, `GAME-DEVICE-01`, `GAME-ECHO-01`, `GAME-SOLVER-01` (editor/CI), `GAME-SAVE-01`, `GAME-UI-01`, `GAME-AUDIO-01`, `GAME-VFX-01`, `GAME-CAM-01`, `GAME-TUT-01`, `GAME-HINT-01`, `GAME-ANALYTICS-01`, `GAME-CONSENT-01`, `GAME-FLAGS-01`.
- **Content assets:** 150 asset IDs (`AST-*`), 23 character sheets, 95 SFX files, 14 music tracks/layers, 7 haptics (`asset-engine.md`).
- **Platforms:** Android phone/tablet, iOS phone/iPad, Windows/macOS desktop direct download (`ASM-002`). English only, no VO (`ASM-013/014`). Premium one-off, no ads/IAP/live ops (`ASM-003`).

### 2.2 Cut list (out of MVP)

| Cut item | Why cut | Re-entry condition |
|---|---|---|
| Bonus stages / post-game challenge stages | Scope protection (`RSK-004`) | Optional Update 1 if business decision supports (`OQ-002`) |
| Extra launch languages / voice-over | `ASM-013/014`, cost | Future update if `OQ-009` changes |
| Cloud save / achievements / leaderboards | No account system; not in brief | Separate feature decision |
| Daily puzzle / events / notifications | Premium offline game; Retention N/A | Not planned |
| Photo mode, art gallery, animated map parallax beyond spec | Polish; scope | Post-launch if feedback asks |
| Gamepad UI glyph set (basic gamepad play still works) | Optional desktop polish | Post-launch |
| Browser/WebGL build | Not a target (`ASM-002`) | Would need extra policy/budget work |

### 2.3 Post-launch backlog (updates 1–3 — optional, no live ops)

`N/A — no live-ops plan under ASM-003`; the following are non-committed ideas only and require a separate business decision (`OQ-002`): **Update 1 — "Echo Garden"**: 6 bonus stages (2 per mid-chapter) + 18 Echo Shards + 1 new ancient echo timeline; window ~month 2. **Update 2 — "Keeper's Trials"**: 6 expert remix variants of existing stages + new memory cards; window ~month 4. **Update 3 — "Art of the Frozen Echo"**: gallery of chapter art + commentary; window ~month 6. Each update would follow the same validation/solver gates and ship only if the base game meets satisfaction and quality bars.

### 2.4 Definition of done

- **Feature:** acceptance criteria in `registers/requirements.md` met; automated tests pass; PlayMode flow verified; no open P0/P1 defect; analytics event (if any) verified; accessibility checks passed; documented in the owning section.
- **Stage:** passes schema validator + solver replay; 3 shards reachable; hints match; visual/audio IDs resolve; human play check on 2 device classes; time within ±40 % of `expected_time_sec`.
- **Screen:** layout at 100 %/150 % text on the 7-case matrix; all states; back/focus rules; asset IDs resolve; analytics verified.
- **Asset:** contract fields complete; acceptance check passed; licence recorded; imported at target PPU/atlas; reviewed in target camera; `TEMP-ASSET` replaced.
- **Build:** CI pipeline green (compile, tests, solver, validation, size check, debug-strip lint); smoke list passed; version/build number set; signing verified.

### 2.5 Roles and responsibilities (RACI-style)

| Role | Responsibilities | Deliverables / approval authority | Assumed staffing (`ASM-015`) |
|---|---|---|---|
| Product owner / game designer | Vision, mechanics, levels, narrative, balance, ethics review | Sign-off on design baseline, stage content, final copy | 1 |
| Unity developer | Architecture, simulation, echo system, tools, solver, builds | Sign-off on technical plan, build readiness | 1 |
| Artist / UI designer | 2.5D art, UI, animations, store art | Sign-off on art/UI assets and store visuals | 1–2 |
| Audio designer (contract) | Music, SFX, mix, haptics map | Sign-off on audio assets and loudness | Contract |
| QA | Test execution, playtests, device matrix, defect tracking | Sign-off on QA exit criteria | Shared with designer/producer |
| Producer / business owner | Schedule, budget, store accounts, launch, marketing | Sign-off on scope changes, release go/no-go | Shared with product owner |
| Legal / privacy reviewer | Privacy notice, age rating, licences, trademark, terms | Sign-off on legal/privacy checklist | External/contract |

### 2.6 Milestones (all durations `ASM`)

| Milestone | When | Deliverable | Exit criteria | Dependencies |
|---|---|---|---|---|
| M0 — Build start gate | Day 0 | Unity project baseline, CI skeleton, stage schema importer | Design baseline signed off; P0/P1 design gaps closed; prototype criteria agreed; Unity LTS + pipeline profiles verified | Design package (this repo), `ORG-PIPE-01` check |
| M1 — Greybox prototype | Days 1–2 | Unity greybox P1 + P2 with domain simulation and placeholder UI | Gate 4 protocol ready; build runs on target devices | M0 |
| M2 — Prototype playtest | Week 1 | Round 1 (5 players) + Gate 4 result + design fixes | Gate 4 PASS or fixed/retested REVISE | M1 |
| M3 — Vertical slice | Weeks 2–5 | CH-01 complete (6 stages, 4 extra mechanics) + full UI shell + settings/consent/archive skeleton | Round 2 ready; solver validates 6 stages; budgets spot-checked | M2 |
| M4 — Content production | Weeks 6–13 | 24 stages, final art/audio, tutorial, hints, archive, final decision/epilogues | All stages solver-validated; asset set complete; `TEMP-ASSET` = 0 | M3 |
| M5 — Beta / Round 2 playtest | Weeks 14–15 | Feature-complete build; Round 2 (5–8 players); all 115 TCs executed | Gate 4/6 verification items closed or accepted; P0/P1 = 0 | M4 |
| M6 — Soft launch (Android pilot) | Weeks 16–17 | Store listing draft, privacy notice, rated build in pilot markets | Soft-launch gates met (or documented decision to launch directly) | M5 |
| M7 — Launch | Week 18 | Android/iOS/desktop release builds + store assets + privacy URL | Release checklist complete; legal sign-off | M6 |
| M8 — Post-launch 90 days | Weeks 19–30 | Monitoring, hotfixes, tuning from evidence, optional updates 1–3 if approved | Review cadence; rollback readiness | M7 |

Total to launch ≈ 18 weeks (`ASM-015` range 14–18 weeks to content-complete; launch 1 week later).

### 2.7 Budget / cost assumptions (all `ASM`, verify with vendors)

| Category | Assumption | Notes |
|---|---|---|
| People time | Designer 18 weeks FTE; programmer 16 weeks FTE; artist(s) 12–14 weeks; audio contract 3–4 weeks; QA 4 weeks; producer part-time | WaterWheel small-team pattern |
| Art | All assets generated/original per `asset-engine.md`; no licence fees; review time included | Reuse check done (no art in org) |
| Audio | Original generated/commissioned music & SFX (14 tracks + 95 variants) | No library licence fees assumed |
| Fonts / packages | Fredoka + Nunito Sans (SIL OFL, free); Unity LTS licence per tier (verify) | Unity Personal/Pro eligibility to verify |
| Tools / infra | Git LFS, CI runner, build machines, test devices (low/mid/high Android, iPhone, tablet, laptop) | One-time device purchase assumed |
| Store fees | Google Play one-time registration fee; Apple Developer Program annual fee; verify current amounts | Record in budget at submission |
| Soft-launch UA | Small pilot spend (or organic) — amount to be decided with business owner | Not required for premium launch |
| Legal | Privacy notice review, trademark search, age-rating questionnaires (IARC free) | External legal review optional depending on budget |

### 2.8 Build-start gate and change control

Build start requires: design baseline signed off (Checkpoint 2 "continue" + user confirmation of assumptions or "keep defaults"); P0/P1 design gaps closed; prototype pass criteria agreed (`test-notes.md` §5); Unity LTS version + pipeline plan confirmed. Any scope change after sign-off is recorded in the Decision Log (`DEC-<NNN>`) and re-runs affected requirement/test review.

### 2.9 Risk register summary

14 active risks `RSK-001..RSK-014` live in `registers/risk-register.md` (echo twist becomes gimmick; physics readability; touch aiming; scope; determinism edge cases; echo sync bugs; mobile GPU budget; photosensitivity; colour-blind surface confusion; art/VFX cost; story delivery without VO; wrong platform/business model; solvability regressions; licence/trademark). Review cadence: weekly during production, at each milestone, and before launch.

### 2.10 Open questions, decisions and sign-off

- Open questions `OQ-001..OQ-014` (`registers/open-questions.md`); decisions `DEC-001..` (`registers/decision-log.md`).
- **Sign-off table (pending):**

| Role | Name | Decision | Date | Exceptions with owner |
|---|---|---|---|---|
| Product owner / designer | — | Pending | — | — |
| Unity developer | — | Pending | — | — |
| Art / UI lead | — | Pending | — | — |
| Producer / business owner | — | Pending | — | — |
| Legal / privacy reviewer | Pending | Pending | — | — |

## 3. Store and launch assets

### 3.1 Platform checklist (verify current requirements; `POL-007`, `POL-008`)

| Platform | App icon | Feature/cover image | Screenshots | Video | Short/long description | Keywords/category | Age rating | Submission notes |
|---|---|---|---|---|---|---|---|---|
| Google Play (Android) | 512×512 PNG (`AST-STORE-001`) | 1024×500 feature graphic (`AST-STORE-002`) | ≥ 2 phone screenshots (plan 6, `AST-STORE-005..010`), landscape 16:9/20:9 | Optional preview (plan `AST-STORE-011`, 20 s) | Short ≤ 80 chars, long within current limit (copy §3.2) | Puzzle; keywords §3.2 | IARC questionnaire (`POL-004`, `POL-009`, `POL-010`) | Data safety: optional analytics only; privacy URL; no ads/IAP declarations; target API per `POL-002` |
| Apple App Store (iOS) | 1024×1024 PNG (`AST-STORE-001` export) | — (product page uses screenshots + optional preview) | Required device sizes from release build (plan 6) | Optional app preview (20 s) | Subtitle (30 chars) + description + promotional text | Games > Puzzle; keywords §3.2 | IARC age rating + App privacy details (`POL-006`) | No tracking, no ATT prompt; no IAP; export compliance (no encryption) |
| Desktop (direct download) | App icon embedded (`AST-BRAND-001`) | Cover/hero (`AST-STORE-003`) | 6 screenshots on store page | Optional trailer | Long description + feature bullets | "Puzzle adventure", "2.5D", "story-rich" | Follow storefront if added; otherwise self-declared family-safe | Zip/dmg; no installer network calls; licence file bundled |

### 3.2 Copy and metadata (English launch; truthful — no guaranteed retention/revenue/addiction claims, `references/ethics.md` rule 15)

- **Title:** Ice Slide Challenge — The Frozen Echo (short title for stores where length-limited: "Ice Slide Challenge").
- **Short description (≤ 80 chars):** "Slide, redirect and echo your way through a frozen world that remembers."
- **Long description (~140 words):**
  > In a forgotten Arctic kingdom, a frozen wave has turned the world to magical ice — and nothing that touches it can stop. You are Nivo, a young snow fox who slides at incredible speed and cannot brake on his own; you must use slopes, curved walls, crystal boosts and other surfaces to control your momentum. Discover that the ice remembers every movement: record your own slides, arm ancient echo fountains, and let ghostly echoes hold switches and open ancient doors while you take another route. Guide Nivo across four chapters — The Silent Village, The Slippery Forest, The Forgotten Motion and The Last Slide — uncover an ancient mechanism built to keep something asleep beneath the mountains, and make the Keeper's Choice. 24 handcrafted stages, three optional Echo Shards per stage, a free hint system, no ads, no in-app purchases, no timers.
- **Feature bullets:** 24 handcrafted momentum-puzzle stages across 4 story chapters; “The Ice Remembers” — record your slides and team up with echoes of yourself and ancient creatures; 4 surface classes plus Echo Bridge, Echo Door, rotating platforms, moving ice blocks, frozen waterfalls and collapsing bridges; 72 optional Echo Shards and an Echo Archive of memories; free progressive hints and full undo/restart; accessible: reduced motion, colour-blind palette with shape codes, full sound-off play, 150 % text, keyboard play; premium one-off — no ads, no in-app purchases, no account.
- **Keywords:** ice slide, snow fox, momentum puzzle, echo, frozen world, 2.5D, adventure puzzle, story puzzle, physics puzzle, ice puzzle, no ads, premium puzzle.
- **Category:** Games > Puzzle (secondary: Adventure).
- **What's New template:** "First release: 24 stages, 4 chapters, full story with two endings, Echo Archive, accessibility settings." (Truthful; update entries list real fixes.)
- **Competitor differentiation:** momentum-as-language + the ice remembers (echo replay as puzzle tool) + a complete hopeful story with a real choice — not a hyper-casual score chaser and not a grimdark survival game.
- **Trademark/similarity summary:** "Ice Slide Challenge" is a descriptive/generic phrase; the subtitle "The Frozen Echo" is the distinctive mark. Web/store/trademark similarity search is **pending** (`RSK-014`, verification item); rename if a material conflict is found. No existing IP characters, names, music or art are copied.
- **Screenshot captions and order (6):** 1 "Slide where the ice takes you — and plan where you'll land." (LVL-02-01 echo split); 2 "The ice remembers your movement." (LVL-02-01 ghost holding plate); 3 "Break through with crystal speed." (LVL-01-04); 4 "Outrun the avalanche echo." (LVL-03-02); 5 "Two echoes, one ancient door." (LVL-03-04); 6 "What sleeps beneath the eternal ice?" (LVL-04-06). All real gameplay captures; no misleading composites.
- **Preview video storyboard (20 s, 1920×1080, 30 fps; `AST-STORE-011`):**

| Time | Visual | On-screen text | Audio | Purpose |
|---|---|---|---|---|
| 0.0–3.0 s | Nivo launches down the village slope and lands on a grip pad in one fluid slide (LVL-01-01) | "Slide. You can't stop." | `SFX-CHAR-002` + `MUS-003` | Hook in first 3 s |
| 3.0–6.5 s | Boost crystal → barrier shatter → shard collect (LVL-01-04) | "Use the world to steer." | `SFX-OBJ-008/005/012` | Momentum + surfaces |
| 6.5–10.5 s | Memory slab records a slide; ghost replays and holds the plate while Nivo launches to the exit (LVL-02-01) | "The ice remembers." | `SFX-OBJ-013/015`, `MUS-013` | Core twist |
| 10.5–14.0 s | Frost Elk echo lights an Echo Bridge (LVL-03-01); avalanche pass crossing (LVL-03-02) | "Echoes of the old world." | `SFX-CHAR-018`, `MUS-011` | Variety + scale |
| 14.0–17.0 s | Two echoes open the Echo Door (LVL-03-04); crystal heart reveal (LVL-04-06) | "Two echoes, one door." / "Discover what sleeps beneath." | `MUS-005/006` | Climax |
| 17.0–20.0 s | Key art `AST-BRAND-003` + logo `AST-BRAND-002` | "Ice Slide Challenge — The Frozen Echo. No ads. No purchases." | `MUS-007` resolve | Title + honest promise |

### 3.3 Store asset list

| File name | Dimensions | Format | Size limit | Locale | Owner |
|---|---|---|---|---|---|
| `store_icon_512.png` (`AST-STORE-001`) | 512×512 | PNG opaque | ≤ 1 MB (verify) | en | Artist |
| `store_feature_1024x500.png` (`AST-STORE-002`) | 1024×500 | PNG | ≤ 1 MB (verify) | en | Artist |
| `store_hero_1920x1080.png` (`AST-STORE-003`) | 1920×1080 | PNG | ≤ 4 MB | en | Artist |
| `store_preview_thumb_1280x720.png` (`AST-STORE-004`) | 1280×720 | PNG | ≤ 2 MB | en | Artist |
| `store_screenshot_01..06.png` (`AST-STORE-005..010`) | device sizes from release build | PNG | verify store limits | en | Producer/QA |
| `store_preview_20s.mp4` (`AST-STORE-011`) | 1920×1080, 20 s | MP4 H.264 | verify store limits | en | Producer |
| `app_icon_1024.png` (`AST-BRAND-001`) | 1024×1024 | PNG opaque | verify | en | Artist |

## 4. Soft launch and launch/update checklist

### 4.1 Soft launch (Standard checklist; 2–4 weeks, `ASM`)

- **Markets:** Android pilot — Canada, Australia, New Zealand (`ASM`); premium paid or a small free/pilot track as business owner decides (`OQ-002`).
- **Duration / sample:** 2–4 weeks or ≥ 300 installs / ≥ 40 ratings, whichever is later (`ASM`).
- **Metrics / decision gates:** D1 return ≥ 25 %, D7 ≥ 10 % (informational for a premium story game); tutorial completion ≥ 75 %; CH-01 completion ≥ 60 %; median session 10–20 min; crash-free ≥ 99.5 %; store rating ≥ 4.0; review sentiment no dominant complaint about ads/price/bugs/unfairness; hint rate ≤ 45 %; echo activation ≥ 60 % on echo stages (`ASM`, from `analytics-privacy.md` §3).

| Gate decision | Criteria (`ASM`) | Action |
|---|---|---|
| Proceed | All metrics at/above targets and no P1 defect | Continue to launch |
| Tune | 1–2 funnel metrics below target, no crashes | Adjust tutorial/hints/pacing; re-check in 1 week |
| Fix | Crash-free < 99 % or rating < 3.5 with a fixable complaint | Hotfix; re-test; delay launch |
| Stop | Fundamental fun/fairness failure (enjoyment < 3.5 in Round 2, rating < 3.0) | Return to design; re-run prototype/vertical-slice playtest |

- **Support readiness:** store review responses ready; FAQ (`How to Play` in-app); privacy notice URL live; incident contact.

### 4.2 Launch / update checklist

- [ ] All store assets in every platform's required formats and sizes (`POL-007`, `POL-008`).
- [ ] Privacy policy URL live; consent flow verified; data safety / app privacy forms completed truthfully (`POL-005`, `POL-006`).
- [ ] Age rating questionnaires submitted (IARC; `POL-004`, `POL-009`, `POL-010`).
- [ ] Store copy accurate, no guaranteed claims, screenshots are real gameplay.
- [ ] Release build passes smoke list and `TC-BLD-001` (no debug symbols), `TC-ETH-001` (no ad/IAP code).
- [ ] `TEMP-ASSET` = 0; licence register verified; font licences attached.
- [ ] Version/build numbers set; signing keys secured outside repo; artifacts archived.
- [ ] Soft-launch metrics/gates reviewed and recorded in the Decision Log.
- [ ] Update process, review-response plan and rollback/kill-switch readiness documented.

### 4.3 90-day post-launch plan (rollback / kill switches)

| Window | Focus | Actions | Rollback / kill switch | Review cadence |
|---|---|---|---|---|
| Weeks 1–2 | Monitor & hotfix | Watch crash-free, reviews, save failures, store ratings; fix P0/P1 only | Feature flags (`GAME-FLAGS-01`), previous store build | Daily |
| Weeks 3–4 | Tune from evidence | Adjust tutorial/hint copy, stage tuning if analytics shows friction (analytics only if consented) | Revert content pack / previous build | Weekly |
| Weeks 5–8 | Update 1 (only if approved, `OQ-002`) | Bonus stages / shards; full validation + playtest | Store staged rollout halt; revert to prior version | Bi-weekly |
| Weeks 9–12 | Update 2 (only if approved) + satisfaction review | Expert remixes; Thank You Test review; review sentiment; plan next | Same; kill switch disables new content flag | Monthly |

Review responses within 3 business days (`ASM`); no fake urgency/guilt/paid-only progress in any update. Since the game is offline, "rollback" means halting store rollout and re-releasing a fixed build; local flags can disable the analytics adapter and reset tips.

## 5. Legal, privacy and compliance

### 5.1 Ethics and policy summary

- Ethics audit (`ethics-audit.md`): all 34 rows PASS at design stage; 0 open FIX. Build verification rows (`ETH-025`, `ETH-026..031`, `ETH-033`) are `HOLD` until tests run. Compliance sign-off owner: producer / legal reviewer (pending, §2.10).
- No purchases, ads, loot boxes, random rewards, social features, UGC, chat or external links exist.

### 5.2 Age rating and content descriptors

- **Target audience:** 13+ teen/adult puzzle-adventure players; content family-safe; reading age 11+ (`ASM-004`).
- **Child-directed status:** not child-directed; no behavioural advertising; minimum analytics (consent-gated, off by default); no account/chat/UGC. If the age band changes to under 13 (`OQ-008`), apply COPPA/GDPR-K and family-policy rules: parent gate for any external link, no analytics without verifiable parental consent (`POL-004`).
- **Expected descriptors:** no violence, no blood, no scary imagery, no language, no gambling, no ads, no IAP, no UGC, no data sharing. Expected IARC outcome: ESRB Everyone / Everyone 10+ and PEGI 7 (verify questionnaire outcome; `POL-009`, `POL-010`).
- **Parent/age gate:** `N/A — no purchases, external links, data sharing or social features.`

### 5.3 Privacy policy outline and data inventory

**Policy outline:** (1) What we collect — optional anonymous play statistics only if you opt in; local save data stays on your device. (2) What we never collect — name, email, account, location, contacts, advertising ID, precise device fingerprint, photos, free text. (3) Why — to understand which stages are confusing and fix them. (4) How long — event queue kept ≤ 90 days or until sent; deleted on withdrawal. (5) Your rights — accept, decline, withdraw in Settings → Privacy & Consent; data deletion; contact. (6) Children — not directed to children under 13; no behavioural advertising. (7) Third parties — the chosen analytics adapter only, disclosed at build; no data sale. (8) Changes — updated notice in app with version date. (9) Contact — support contact published on the store listing. **Legal review required before launch for GDPR/UK GDPR, CCPA/CPRA, COPPA, platform data safety/App privacy (`POL-005`, `POL-006`).**

| Data item | Purpose | Required? | Legal basis | Collected from | Shared with | Retention | Deletion method | Consent category | Child rule |
|---|---|---|---|---|---|---|---|---|---|
| Local save (`save.json`): progress, settings, consent, story/archive flags | Resume play, remember settings | Yes (local only) | Contract/legitimate use (local file) | Device only | No one | Until uninstall | Uninstall / in-app reset defaults | None (local) | No personal data |
| Random install ID (UUID) | Deduplicate events | No (only with analytics consent) | Consent | Device | Analytics adapter only | Reset on reinstall; not linked to person | Withdraw consent deletes queue; reset on reinstall | Analytics | N/A (13+) |
| Play events (`ANL-001..025`) | Difficulty/funnel tuning | No | Consent | Device | Analytics adapter only (no sale) | ≤ 90 days or until sent | Withdraw consent deletes queue; adapter retention ≤ 90 days | Analytics | N/A |
| Sanitised error codes (`ERR-*`) | Stability | No | Consent | Device | Analytics adapter only | ≤ 90 days | Withdraw deletes queue | Technical | N/A |
| Consent choice + timestamp | Honour the choice | Yes (local) | Legal obligation | Device | No one | Until changed | Change in Settings | Consent (local record) | N/A |

### 5.4 Ads and IAP disclosures

- **Ads:** none. **In-app purchases:** none. **Data sale:** none. Store listings state plainly: "No ads. No in-app purchases."
- **Prices:** controlled by the store (one-off purchase price set by business owner).
- **Refunds/support:** handled through the platform store refund process; support contact on the store listing.

### 5.5 Licence register

| Asset / Package ID | Name | Author / source | Type | Licence | Commercial use? | Attribution? | Modification? | Proof / link | Verification date |
|---|---|---|---|---|---|---|---|---|---|
| `LIC-001` | Fredoka | Google Fonts / Hafontia | Font | SIL OFL 1.1 | Yes | OFL attribution | Yes (reserved name rules apply) | fonts.google.com/specimen/Fredoka (licence file verify at download) | Pending download |
| `LIC-002` | Nunito Sans | Google Fonts / Vernon Adams et al. | Font | SIL OFL 1.1 | Yes | OFL attribution | Yes (reserved name rules apply) | fonts.google.com/specimen/Nunito+Sans (licence file verify at download) | Pending download |
| `LIC-003` | Music & SFX (`MUS-001..014`, `SFX-*`) | Project / commissioned audio (generated per `asset-engine.md`) | Audio | Project-owned original work | Yes | No | Yes | Assignment/commission terms to file | Pending production |
| `LIC-004` | Visual art, animation, UI, store art (`AST-*`, `ANM-CHAR-*`) | Project / generated originals per `asset-engine.md` | Art | Project-owned original work | Yes | No | Yes | Tool terms + generation log to file | Pending production |
| `LIC-005` | Unity 6000.3 LTS Editor | Unity Technologies | Tool | Unity licence tier (verify Personal/Pro eligibility) | Yes | Per Unity terms | N/A | Unity licence agreement | Pending verification |
| `LIC-006` | Universal Render Pipeline (2D) | Unity Technologies | Code | Unity Companion Licence | Yes | Per Unity terms | Per terms | Package manifest + Unity terms | Pending verification |
| `LIC-007` | Input System 1.14 | Unity Technologies | Code | Unity Companion Licence | Yes | Per Unity terms | Per terms | Package manifest | Pending verification |
| `LIC-008` | TextMeshPro / Unity UI 2.0 | Unity Technologies | Code | Unity Companion Licence | Yes | Per Unity terms | Per terms | Package manifest | Pending verification |
| `LIC-009` | Unity Localization 1.5 | Unity Technologies | Code | Unity Companion Licence | Yes | Per Unity terms | Per terms | Package manifest | Pending verification |
| `LIC-010` | Addressables 2.x | Unity Technologies | Code | Unity Companion Licence | Yes | Per Unity terms | Per terms | Package manifest | Pending verification |
| `LIC-011` | Unity Test Framework (NUnit 3) | Unity Technologies / NUnit | Code (test only) | Unity Companion Licence + NUnit MIT | Yes | NUnit MIT notice | Per terms | Package manifest | Pending verification |
| `LIC-012` | `WaterWheelSite/unity-publishing-pipeline` (`ORG-PIPE-01`) | WaterWheel organization | Tooling | Org-owned | Yes (org use) | No | Yes | `reuse-register.csv` | 2026-12-21 (tree inspected) |
| `LIC-013` | `WaterWheelSite/game-dev-unity-skills` (`ORG-SKILLS-01`) | WaterWheel organization | Reference docs | Org-owned | Yes (org use) | No | Yes | `reuse-register.csv` | 2026-12-21 (tree inspected) |
| `LIC-014` | Python 3.11+ stdlib (pipeline orchestrator runtime) | Python Software Foundation | Tool | PSF Licence 2.0 | Yes | PSF notice | Yes | python.org licence | Pending verification |

AI-generated content note: visual/audio/text assets generated with AI tools must be disclosed where store/platform policy requires it; keep generation logs and prompts (`asset-engine.md`) with the project; no third-party IP characters, trademarks, lyrics or copyrighted melodies in prompts.

### 5.6 IP clearance

- **Trademark / name search:** "Ice Slide Challenge" is descriptive; "The Frozen Echo" is the distinctive subtitle. Search in target markets' trademark databases and app stores is **pending** (verification item). If a material conflict is found, rename the title/slug before store submission (`DEC` entry required; `RSK-014`).
- **Similarity check:** mechanics (momentum sliding + echo replay), art, characters (Nivo, Pip, Ysol, Echo-Kael, the Cinderhart), names, UI and audio are original to this project; no copied assets, music or characters; related WaterWheel design packages were consulted for document conventions only (`reuse-register.csv`).
- **Ownership:** employment/commission agreements must assign all work (art, audio, code, contract) to the project owner; fonts remain under OFL; Unity packages under Unity terms.

### 5.7 Terms, support and incident handling

- **Terms/EULA:** short in-app Terms outline (licence to play, no warranty, privacy link, age 13+) if the store requires it; otherwise store standard EULA.
- **Support:** support contact in store listing and Credits; FAQ in How to Play; review response within 3 business days (`ASM`).
- **Security:** no secrets in client; no PII in logs; no unnecessary permissions (no internet permission needed if analytics adapter is local/disabled until consent; Android network permission only if the chosen adapter requires it — record reason); no account system.
- **Incident process:** detect (review/crash/analytics signal) → disable via kill switch/flag or store rollout halt → notify owner → fix + test → document in Decision Log and update store/privacy notice if data-related.

## 6. Acceptance criteria

- [x] Every platform policy item has a `POL` entry with source, date, owner and next review (`registers/policy-register.md`).
- [x] Store assets, copy, preview video and screenshot plan are specified per platform (§3).
- [x] Soft-launch plan has a 2–4 week window, metrics and go/no-go decision gates (`ASM`) (§4.1).
- [x] MVP scope, cut list, roles, milestones, budget assumptions and ≥ 10-row risk register exist (§2; 14 risks in `registers/risk-register.md`).
- [x] Age rating, privacy policy, data inventory, consent, children's rules and disclosures specified (§5).
- [x] Every third-party asset/package is in the licence register (§5.5, `LIC-001..014`; verification pending where noted).
- [ ] Trademark and similarity check is complete — **pending** (verification item; `RSK-014`).
- [x] 90-day post-launch plan has rollback/kill switches and review cadence (§4.3).
- [ ] Legal/privacy sign-off owner and date recorded — **pending** (§2.10 sign-off table).
- [x] No store copy violates ethics rule 15 (no guaranteed retention, revenue or addiction claims) (§3.2).
