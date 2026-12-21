# Ethics Audit — Ice Slide Challenge — The Frozen Echo

Owner: `references/ethics.md`. Preset: **Standard** → full `EQ-01`..`EQ-21` audit. Date: 2026-12-21 (design stage). Status: **all rows PASS at design stage; build verification is `HOLD` until a build, tests and playtests exist** (`test-notes.md` §6–§7). No `FIX` rows are open.

Audit scope: every active mechanic (`MECH-001..019`), screen group (`SCR-*`), reward row (`DM-*`), analytics event family (`ANL-*`), tutorial prompt (`TUT-*`), decision (`DEC-*`) and copy family (`STB-*`). No ads, purchases, notifications, daily rewards, streaks or live-ops features exist under the assumed premium model (`ASM-003`); rows for those items record `PASS (N/A — feature absent)` with the evidence reference.

## 1. Audit table

| Audit ID | Feature (ID) | Question ID | Result (PASS / FIX) | Evidence | Fix owner and date | Re-audit result |
|---|---|---|---|---|---|---|
| `ETH-001` | Core sliding & launch (`MECH-001..003`, `CTRL-01`, `CTRL-12`) | `EQ-01` | PASS | Reward comes only from deterministic skill-based movement and planning; no currency, score, loot or chance (`mechanics.md` §3.2, §3.8; `DEC-010`) | — | — |
| `ETH-002` | Chain events & reward map (`DM-001..026`) | `EQ-01` | PASS | Every reward row triggers from skill/play/discovery; no payment or luck in any trigger (`reward-map.md` §2; `mechanics.md` §3.8) | — | — |
| `ETH-003` | Echo mechanics (`MECH-012..015`, `OBJ-013..018`) | `EQ-01` | PASS | Echo playback is a deterministic replay of the player's own recorded movement or authored timelines; no randomness, no purchase (`mechanics.md` §3.5) | — | — |
| `ETH-004` | All screens and reward visuals (`SCR-*`, `DM-*`, `AST-VFX-012..017`) | `EQ-02` | PASS | No slot, betting, jackpot, coin-burst or multiplier imagery; rewards are ice/crystal/aurora motifs (`screens-and-ui.md` §4–§5; `art-assets.md` §1) | — | — |
| `ETH-005` | Store copy and previews (`release-legal.md` §3) | `EQ-03` | PASS | No countdowns, limited offers or fake scarcity anywhere in copy; previews show real gameplay screenshots only (`release-legal.md` §3) | — | — |
| `ETH-006` | All UI screens and popups (`SCR-MENU-01..03`, `SCR-PLAY-01..07`, `SCR-SYS-01..07`) | `EQ-03` | PASS | No timers, "last chance", streak pressure or limited-time offers exist (`screens-and-ui.md` §1–§2) | — | — |
| `ETH-007` | Difficulty curve and hint policy (`levels.md` §2; `mechanics.md` §6) | `EQ-04` | PASS | Sawtooth curve with relief stages; every hint is free, unlimited and solver-validated; no difficulty spike built to sell help (`levels.md` §2; `mechanics.md` §6) | — | — |
| `ETH-008` | No purchases / no pay-to-win (`ASM-003`) | `EQ-04` | PASS | No IAP, no boosters, no sellable power exist in the design (`module-activation.md` — Monetization N/A; `REQ-021`) | — | — |
| `ETH-009` | Whole-game free completion | `EQ-05` | PASS | All 24 stages, hints, archive and both epilogues are free; no shop or purchase path exists (`DEC-010`; `REQ-021`) | — | — |
| `ETH-010` | No paywalled completion | `EQ-05` | PASS | No purchase, unlock or hint cost exists anywhere (`module-activation.md`; `REQ-014`) | — | — |
| `ETH-011` | Story copy (`STB-001..035`, `narrative.md` §4) | `EQ-06` | PASS | Warm, hopeful tone; no guilt, shame, scolding or over-promising; characters never beg (`narrative.md` §1, §4) | — | — |
| `ETH-012` | Safe-return and near-miss copy (`DM-021`, `DM-015`, `mechanics.md` §7) | `EQ-06` | PASS | Neutral helpful copy ("Back to the pad", "1 rune left" only when true); no blame (`mechanics.md` §7; `reward-map.md` `DM-015`, `DM-021`) | — | — |
| `ETH-013` | Daily/streak systems | `EQ-07` | PASS (N/A — feature absent) | Retention module NOT APPLICABLE; no daily loop, streak or notification exists (`module-activation.md`; `ASM-003`) | — | — |
| `ETH-014` | Stage/session stopping points (`SCR-PLAY-04`, `SCR-PLAY-03`, `SCR-PLAY-07`) | `EQ-08` | PASS | Every stage ends with Stage Complete + memory beat; chapter end card offers Map/Next; no trap ("Next stage" and "Back to map" both available) (`mechanics.md` §1; `screens-and-ui.md` §2) | — | — |
| `ETH-015` | Near-miss feedback (`mechanics.md` §7, `DM-015`) | `EQ-09` | PASS | Only truthful skill-based counts ("1 rune left") when exactly one exit seal is missing; never tied to chance or payment (`mechanics.md` §3.3, §7) | — | — |
| `ETH-016` | Gameplay, tutorial and failure screens (`SCR-PLAY-*`, `SCR-TUT-01`) | `EQ-10` | PASS | No purchase prompts exist; no shop; tutorial and gameplay contain no commercial UI (`screens-and-ui.md` §1; `REQ-021`) | — | — |
| `ETH-017` | Ads | `EQ-11` | PASS (N/A — feature absent) | No ads of any kind under `ASM-003`; Monetization module NOT APPLICABLE (`module-activation.md`) | — | — |
| `ETH-018` | Tutorial (`TUT-001..016`, `SCR-TUT-01`) | `EQ-12` | PASS | Tutorial is ad-free (no ads exist); skippable and replayable (`mechanics.md` §5) | — | — |
| `ETH-019` | Failure flow (`SYS-006`, `DM-021`) | `EQ-13` | PASS | No lose screen exists; safe-return returns to Plan Mode with Retry/Restart free; no interstitials (`mechanics.md` §3.3, §7) | — | — |
| `ETH-020` | Rewarded continue-after-fail | `EQ-14` | PASS (N/A — feature absent) | No ads or rewarded continues exist (`ASM-003`) | — | — |
| `ETH-021` | Hints (`CTRL-06`, `SCR-PLAY-05`) | `EQ-15` | PASS | Hints are free, unlimited, never purchasable and never prompted during failure (`mechanics.md` §6; `REQ-014`) | — | — |
| `ETH-022` | Core mechanics (`MECH-001..019`) | `EQ-16` | PASS | Serves competence, autonomy, curiosity and relatedness: planning, meaningful choice, discovery and "the ice remembers me" (`profile.md` Needs Profile; `mechanics.md` §8; Research/Limited/Heuristic labelled) | — | — |
| `ETH-023` | Notifications | `EQ-17` | PASS (N/A — feature absent) | No notifications or re-engagement messages exist (`ASM-003`; Retention N/A) | — | — |
| `ETH-024` | Audience, children, data and social (`ASM-004`, `ASM-003`) | `EQ-18` | PASS | 13+ audience; no social features, chat, UGC, external links, purchases or data selling; family-safe content (`profile.md` Audience; `release-legal.md` §5) | — | — |
| `ETH-025` | Consent flow (`SCR-SYS-03`, `analytics-privacy.md` §1, §4) | `EQ-20` | PASS | Analytics consent is off by default, reject is as easy as accept, rejecting leaves play identical, withdrawal deletes the queue (`analytics-privacy.md` §1; `REQ-022`) | — | — |
| `ETH-026` | Sound-off play (`mechanics.md`, `animation-audio.md` §5, `accessibility-localization.md` §1) | `EQ-19` | PASS | Whole game completable with sound off; every audio cue has a visual/text substitute; dialogue always on-screen text (`animation-audio.md` §5; `REQ-019`) | — | — |
| `ETH-027` | Reduced motion (`reward-map.md` §1–§2; `animation-audio.md` §2) | `EQ-19` | PASS | Every `DM` and `ANM` row has a reduced-motion alternative; Settings toggle removes shake, slow-motion, parallax, camera pan (`accessibility-localization.md` §1; `REQ-018`) | — | — |
| `ETH-028` | Colour-blind safety & non-colour codes (`mechanics.md` ASM-010; `art-assets.md` §4) | `EQ-19` | PASS | Four surface classes and echo states each carry colour + pattern + glyph + sound; colour-blind high-distinction palette (`art-assets.md` §4; `REQ-017`) | — | — |
| `ETH-029` | Photosensitivity (ice glints, echo flashes, payoff slow-motion) | `EQ-19` | PASS | ≤ 3 flashes/s, no full-screen white flash; flash analysis test `TC-A11Y-005`; reduced-motion alternatives (`accessibility-localization.md` §1; `REQ-018`) | — | — |
| `ETH-030` | Text size, contrast, touch targets (`screens-and-ui.md` §5–§7) | `EQ-19` | PASS | Body ≥ 4.5:1, large/UI ≥ 3:1, 150 % text option, targets ≥ 48×48 dp, keyboard path (`accessibility-localization.md` §1, §3; `REQ-017`) | — | — |
| `ETH-031` | Haptics (`HAP-001..007`) | `EQ-19` | PASS | Independent toggle in Settings; haptics never the only feedback; every haptic has a visual/sound equivalent (`animation-audio.md` §5; `accessibility-localization.md` §1) | — | — |
| `ETH-032` | Chapter 4 final decision (`SCR-PLAY-06`, `DEC-012`, `STB-032..034`) | `EQ-16`, `EQ-21` | PASS | Binary, untimed, equally weighted hopeful options, confirm step, "Not yet" defers with nothing lost, choice locked once confirmed, other ending never framed as lost content (`narrative.md` §4; `REQ-016`) | — | — |
| `ETH-033` | Whole game — Thank You Test (`narrative.md`, `reward-map.md`, `mechanics.md`) | `EQ-21` | PASS | Design answer: yes — fair "aha"s, earned echoes, clean stopping points, no pressure to spend or hurry (see §2) | — | — |
| `ETH-034` | Analytics & privacy (`ANL-001..025`, `analytics-privacy.md` §1, §4) | `EQ-20` | PASS | 25 PII-free events, consent-gated, sanitised logs, dedupe, offline cap, no personal data (`analytics-privacy.md` §2–§4; `REQ-022`) | — | — |

**Question coverage check:** `EQ-01` (001–003) · `EQ-02` (004) · `EQ-03` (005–006) · `EQ-04` (007–008) · `EQ-05` (009–010) · `EQ-06` (011–012) · `EQ-07` (013) · `EQ-08` (014) · `EQ-09` (015) · `EQ-10` (016) · `EQ-11` (017) · `EQ-12` (018) · `EQ-13` (019) · `EQ-14` (020) · `EQ-15` (021) · `EQ-16` (022, 032) · `EQ-17` (023) · `EQ-18` (024) · `EQ-19` (026–031) · `EQ-20` (025, 034) · `EQ-21` (032–033). All 21 questions covered.

## 2. The Thank You Test

> **"Would the player be glad tomorrow that they played and that they spent what they spent?"**

**Design-stage answer: yes.** The player pays once (premium one-off, `ASM-003`), gets 24 handcrafted stages and a complete four-chapter story with two hopeful endings, no ads, no purchases, no pressure to hurry or return. Each stage ends at a clean stopping point; the "aha" of planning a momentum chain and letting an echo finish the job is earned by the player's own insight, not luck or payment. Echo Shards are optional and never nagged; hints are free and truthful; no copy shames the player for stopping or failing (there is no fail). This answer must be re-checked with real players in Gate 4 (`OQ-014`).

## 3. Hard-rules check summary

| Rule (`references/ethics.md` §Hard rules) | Status at design | Evidence |
|---|---|---|
| 1. No paid randomness | PASS — no purchases or randomness exist | `ETH-001..003`, `module-activation.md` |
| 2. No gambling look-alikes | PASS | `ETH-004` |
| 3. No fake urgency or scarcity | PASS | `ETH-005`, `ETH-006` |
| 4. No pay-to-win | PASS | `ETH-007`, `ETH-008` |
| 5. No paywalled completion | PASS | `ETH-009`, `ETH-010` |
| 6. No guilt or shame | PASS | `ETH-011`, `ETH-012` |
| 7. No punishment for being away | PASS (N/A — no daily system) | `ETH-013` |
| 8. Clear stopping point | PASS | `ETH-014` |
| 9. Truthful near-miss feedback | PASS | `ETH-015` |
| 10. No purchase prompts during gameplay/tutorial/failure | PASS (no purchases exist) | `ETH-016` |
| 11. Ads optional / natural break | PASS (N/A — no ads) | `ETH-017` |
| 12. Children protected | PASS | `ETH-024` |
| 13. Accessibility part of ethics | PASS (design; build verification HOLD) | `ETH-026..031`, `accessibility-localization.md` |
| 14. Consent is real | PASS (design; build verification HOLD) | `ETH-025`, `ETH-034` |
| 15. No guaranteed claims | PASS | `release-legal.md` §3 copy rules; `ETH-005` |

## 4. Re-audit triggers

Re-run this audit whenever a feature, screen, copy, price, analytics event or economy change lands. Build verification rows: inspect the release build for absence of ads/IAP/purchase UI (`TC-ETH-001`, `TC-ETH-002`), run the flash analysis (`TC-A11Y-005`), run the sound-off and reduced-motion playthroughs (`TC-A11Y-004`, `TC-A11Y-006`), verify pre-consent event count = 0 (`TC-ANL-001`), and record the Gate 4 Thank You Test responses (`TC-PLT-001`).
