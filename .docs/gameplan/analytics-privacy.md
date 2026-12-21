# Analytics and Privacy — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/analytics-and-privacy.md`. Legal disclosure and data inventory live in `release-legal.md` §5; consent ethics rules in `references/ethics.md` rule 14; platform rules in `registers/policy-register.md` (`POL-005`, `POL-006`).

## 1. Principles and privacy

- **Active but minimal, consent-gated telemetry** (Standard preset). Purpose: validate the difficulty curve, stage funnels, hint usage, echo comprehension and session pacing — nothing else.
- **Consent off by default.** No analytics event is sent before the player opts in on `SCR-SYS-03` (never shown as a first-launch wall). Decline is as easy as accept; declining leaves play identical; consent can be withdrawn at any time from Settings → Privacy & Consent, which deletes the queued events.
- **No personal data:** no name, email, account, precise location, contacts, advertising ID, device fingerprint, free text or photos. A random per-install ID (UUID generated on device, resettable) is the only identifier and is not linked to any person. Child-directed mode: `N/A — audience 13+` (`ASM-004`); if the age band changes, minimum-data child mode applies.
- **Offline queue:** events stored locally (max 500 events, JSON), with timestamps and monotonic sequence; retry on next launch; drop oldest at cap; dedupe key per event (`event_name + event_id`); queue flushed only when consent is granted.
- **Abstract wrapper:** `GAME-ANALYTICS-01` (`IAnalytics` interface, `analytics-privacy.md` §2); no vendor named; adapter selected at build time (`POL-005`, `POL-006` declarations). No network is required for play.
- **Logs:** sanitised; no tokens, personal data or full file paths; error events carry an error code only (`ERR-*`).
- **Warning-sign rule:** if funnels show friction or drop-off, **fix the design** (tutorial, hints, pacing) — never add pressure, ads, grind or notifications.

## 2. Event schema (`ANL-001`..`ANL-025`)

Event names are `snake_case`, versioned `v1`, stable. All events are consent category **Analytics** unless noted; `ANL-021` is category **Consent** and `ANL-022`/`ANL-023` are category **Technical**. Consent category `Ads`/`Purchases`/`Notifications`: none exist (`ASM-003`). All events are offline-allowed (`Yes`) and queued per §1.

| Event ID | Event name | Version | When fired | Parameters (name: type, required/optional) | Consent category | Offline allowed? | Dedupe key | Purpose / decision |
|---|---|---|---|---|---|---|---|---|
| `ANL-001` | `app_open` | 1 | App process start after splash begins | `build: string (req)`, `platform: string (req)`, `session_index: int (req)` | Analytics | Yes | `app_open:<session_id>` | Session frequency, crash-free context |
| `ANL-002` | `first_open` | 1 | First app open on install | `build: string (req)`, `platform: string (req)` | Analytics | Yes | `first_open:<install_id>` | Onboarding funnel start |
| `ANL-003` | `session_start` | 1 | After boot reaches first interactive screen | `session_id: string (req)`, `chapter: string (opt)`, `stage_id: string (opt)` | Analytics | Yes | `session_start:<session_id>` | Session length and entry points |
| `ANL-004` | `session_end` | 1 | App background/quit or session > 30 min idle | `session_id: string (req)`, `duration_sec: int (req)`, `reason: enum[stage_complete, user_quit, app_backgrounded, error] (req)`, `stages_completed: int (req)` | Analytics | Yes | `session_end:<session_id>` | Session length distribution, quit reasons |
| `ANL-005` | `tutorial_step` | 1 | Coach prompt shown, completed, skipped or dismissed | `prompt_id: string (req)`, `stage_id: string (req)`, `outcome: enum[shown, completed, skipped, dismissed] (req)` | Analytics | Yes | `tutorial_step:<prompt_id>:<outcome>` | Tutorial drop-off and clarity |
| `ANL-006` | `tutorial_complete` | 1 | Last coach prompt of LVL-02-01 resolved | `time_in_tutorial_sec: int (req)`, `skipped_count: int (req)` | Analytics | Yes | `tutorial_complete:<install_id>` | Onboarding funnel endpoint |
| `ANL-007` | `stage_start` | 1 | Player taps Begin on `SCR-PLAY-01` | `stage_id: string (req)`, `chapter: string (req)`, `first_visit: bool (req)`, `attempt_index: int (req)` | Analytics | Yes | `stage_start:<stage_id>:<attempt_index>` | Stage funnel start, replay rate |
| `ANL-008` | `stage_complete` | 1 | Stage solved (`SYS-009`) and Stage Complete shown | `stage_id: string (req)`, `chapter: string (req)`, `runs: int (req)`, `chain_events: int (req)`, `shards: int (req)`, `hints_used: int (req)`, `undos: int (req)`, `restarts: int (req)`, `time_sec: int (req)`, `first_try: bool (req)` | Analytics | Yes | `stage_complete:<stage_id>:<attempt_index>` | Difficulty curve and fairness (first-try, runs, hints) |
| `ANL-009` | `stage_quit` | 1 | Player confirms Quit to Map from Pause | `stage_id: string (req)`, `stage_state: enum[plan, run] (req)`, `time_sec: int (req)` | Analytics | Yes | `stage_quit:<stage_id>:<attempt_index>` | Stage abandonment |
| `ANL-010` | `hint_used` | 1 | `SCR-PLAY-05` shows or advances a tier | `stage_id: string (req)`, `tier: int 1-3 (req)`, `auto_suggested: bool (req)` | Analytics | Yes | `hint_used:<stage_id>:<tier>:<attempt_index>` | Hint reliance, difficulty friction |
| `ANL-011` | `undo_used` | 1 | Undo restores a snapshot | `stage_id: string (req)`, `action_undone: enum[launch, toggle, arm] (req)` | Analytics | Yes | `undo_used:<stage_id>:<seq>` | Friction signal (how often plans fail) |
| `ANL-012` | `stage_restart` | 1 | Restart pressed | `stage_id: string (req)`, `from_state: enum[plan, run] (req)`, `restarts_in_attempt: int (req)` | Analytics | Yes | `stage_restart:<stage_id>:<seq>` | Frustration signal vs intended difficulty |
| `ANL-013` | `echo_recorded` | 1 | A Memory Slab stores a recording at run end | `stage_id: string (req)`, `slab_uid: string (req)`, `run_ticks: int (req)` | Analytics | Yes | `echo_recorded:<stage_id>:<slab_uid>:<seq>` | Echo mechanic comprehension |
| `ANL-014` | `echo_activated` | 1 | An armed echo starts at launch tick 0 | `stage_id: string (req)`, `source_uid: string (req)`, `kind: enum[memory_slab, fountain_elk, fountain_ava, fountain_courier] (req)` | Analytics | Yes | `echo_activated:<stage_id>:<source_uid>:<seq>` | Echo usage vs intended role |
| `ANL-015` | `shard_collected` | 1 | Echo Shard collected | `stage_id: string (req)`, `shard_uid: string (req)`, `shards_total_in_attempt: int (req)` | Analytics | Yes | `shard_collected:<stage_id>:<shard_uid>:<attempt_index>` | Optional collectible reachability |
| `ANL-016` | `run_launch` | 1 | Any launch (Run tick 0) | `stage_id: string (req)`, `run_index: int (req)`, `elevation_deg: int (req)`, `power_pct: int (req)`, `armed_echoes: int (req)` | Analytics | Yes | `run_launch:<stage_id>:<run_index>` | Run counts, echo arming rate, aim spread |
| `ANL-017` | `chapter_complete` | 1 | Chapter closing card Continue pressed | `chapter: string (req)`, `shards: int (req, 0-18)`, `time_sec: int (req)` | Analytics | Yes | `chapter_complete:<chapter>:<install_id>` | Chapter funnel, pacing |
| `ANL-018` | `final_choice_made` | 1 | Final choice confirmed on `SCR-PLAY-06` | `choice: enum[A_keep_seal, B_break_seal] (req)`, `decision_time_sec: int (req)` | Analytics | Yes | `final_choice_made:<install_id>` | Ending split; no persuasion, informational only |
| `ANL-019` | `epilogue_complete` | 1 | Epilogue card Continue pressed | `choice: enum[A, B] (req)` | Analytics | Yes | `epilogue_complete:<install_id>` | Completion funnel |
| `ANL-020` | `setting_changed` | 1 | Setting or tips-reset changed, or How-to-Play tips reset | `setting: string (req)`, `value_bucket: string (req)` | Analytics | Yes | `setting_changed:<setting>:<value_bucket>:<seq>` | Accessibility adoption (reduced motion, text size, palette, haptics) |
| `ANL-021` | `consent_changed` | 1 | Consent accepted, declined or withdrawn | `analytics_consent: enum[granted, declined, withdrawn] (req)` | Consent | Yes | `consent_changed:<analytics_consent>:<seq>` | Consent audit (stored locally; queued only after consent granted; withdrawal clears the queue and deletes pending events) |
| `ANL-022` | `error_logged` | 1 | Recoverable error handled (`ERR-*`) | `error_code: string (req)`, `area: string (req)` | Technical | Yes | `error_logged:<error_code>:<seq>` | Technical health; sanitised, no stack traces or paths |
| `ANL-023` | `save_failed` | 1 | Save write, load or migration failed | `error_code: string (req)`, `operation: enum[write, load, backup, migrate] (req)` | Technical | Yes | `save_failed:<error_code>:<operation>:<seq>` | Save reliability |
| `ANL-024` | `archive_viewed` | 1 | Echo Archive opened or replay started | `tab: enum[memories, chapters, epilogues] (req)`, `replay: bool (req)`, `seen_count: int (req)` | Analytics | Yes | `archive_viewed:<tab>:<seq>` | Story engagement |
| `ANL-025` | `story_skipped` | 1 | Story Beat Overlay skipped | `beat_id: string (req)`, `screen_context: enum[stage, chapter, replay] (req)` | Analytics | Yes | `story_skipped:<beat_id>:<screen_context>` | Story pacing (skips show beats that drag) |

Notes: `ANL-016` carries no personal data; `elevation_deg` is bucketed to 5° steps, `power_pct` to 5 % steps to avoid a precise input fingerprint. `ANL-018` records choice counts only — it is never used to push or re-balance endings. No ad, purchase, notification or daily-reward events exist (`N/A — features absent`).

## 3. Funnels, healthy-engagement KPIs and decision rules

All targets are `ASM` starting values; validate against real data in soft-launch-style review (standard preset has no simulator for analytics; formulas only).

| KPI | Formula | Segment | Window | Target range (`ASM`) |
|---|---|---|---|---|
| Onboarding completion | `tutorial_complete` / `first_open` | New installs | 7 days | ≥ 80 % |
| First stage completion | `stage_complete(LVL-01-01)` / `stage_start(LVL-01-01)` | New installs | 7 days | ≥ 85 % |
| Stage first-try rate | `stage_complete(first_try=true)` / `stage_start` | Per stage | 30 days | 85–95 % Ch1; 60–78 % mid; 45–55 % expert |
| Stage completion rate | `stage_complete` / `stage_start` | Per stage | 30 days | ≥ 70 % all stages; ≥ 50 % LVL-04-05/06 |
| Hint rate | `hint_used(tier≥1)` / `stage_start` | Per stage | 30 days | ≤ 35 % of stage attempts |
| Echo comprehension proxy | `echo_activated` / `stage_start` in echo stages | LVL-02-01, 03-01, 03-04, 04-02, 04-06 | 30 days | ≥ 80 % of attempts use the intended echo |
| Session length | median of `session_end.duration_sec` | All sessions | 30 days | 10–20 min (ASM-006) |
| Stages per session | median `session_end.stages_completed` | All sessions | 30 days | 2–4 |
| Restart/abandon rate | `stage_quit` / `stage_start`; `stage_restart` per attempt | Per stage | 30 days | quit ≤ 15 %; restarts per attempt ≤ 1.5 median |
| Story skip rate | `story_skipped` / beats shown | Per beat | 30 days | ≤ 25 % |
| Crash-free sessions | sessions without `error_logged(P0)` / all sessions | All | 30 days | ≥ 99.5 % |
| Save failure rate | `save_failed` / `session_start` | All | 30 days | ≤ 0.1 % |
| Accessibility adoption | share with reduced motion / text 150 % / palette on | Sessions | 30 days | informational (no target; used to test those modes more) |
| Final choice split | `final_choice_made` by A/B | Completers | 30 days | informational (no target; not optimised) |

Decision rules:

| KPI signal (warning threshold, `ASM`) | Likely cause | Design action | Owner | Review cadence |
|---|---|---|---|---|
| Stage completion < 70 % or restarts/attempt > 2.5 | Unclear rule, unreadable surface/curve, unfair timing | Add/rewrite hint tiers, widen landing pads or echo windows, review tutorial prompt; re-validate with solver | Designer | Weekly during tuning |
| First-try rate far above target early or below 35 % expert | Curve too flat / too steep | Adjust level layout or move a relief stage; never add hints-for-purchase (none exist) | Designer | Weekly |
| Tutorial completion < 75 % or `tutorial_step` drop at one prompt | Prompt unclear or poorly timed | Rewrite prompt (≤ 14 words), improve highlight, retest | Designer | Weekly |
| Hint rate > 45 % on a stage | Difficulty spike | Inspect `hint_used` tiers; clarify stage or add teaching moment | Designer | Weekly |
| Echo activation < 60 % on an echo stage | Echo not understood as a tool | Strengthen coach prompt, slab preview, timeline bar; prototype retest | Designer | Weekly |
| Story skip > 40 % on a beat | Beat too long or mistimed | Shorten line or move beat after a relief stage | Narrative designer | Per content review |
| `stage_quit` > 25 % on a stage | Frustration or boredom | Review run count, time; simplify or add relief | Designer | Weekly |
| Save failure > 0.5 % or crash-free < 99 % | Technical defect | Fix as P0/P1; add test; hotfix | Programmer | Immediate |
| Reduced-motion or sound-off adoption high | Accessibility dependence | Re-audit those paths and expand testing | Designer / QA | Monthly |

**Warning-sign rule:** every warning above is answered with a design or engineering fix — never with pressure, ads, grind or notifications (none exist).

## 4. Technical health and experimentation

- **Technical health tracked:** crash-free sessions, startup time (splash → menu), stage load time, save failures (`ANL-023`), recoverable errors (`ANL-022`), offline queue drops (local counter, not an event), frame-time buckets (local profiling builds only, not sent as events to respect the minimal schema).
- **Log sanitisation:** error codes only (`ERR-*`); no stack traces, file paths, device IDs or personal data; logs capped at 200 entries locally.
- **Experiments and safeguards:** no A/B tests at launch. Feature flags/kill switches (`GAME-ANALYTICS-01` config, `technical-plan.md` §2): analytics adapter on/off, consent default (must stay off), stage-data version, tips-reset. Any future experiment is limited to presentation, tutorial wording and hint copy within ethical guards (never manipulative pressure, pay-to-win or hidden costs); must state sample size, primary metric, guardrails and rollback rule before running; results go in the Decision Log.
- **Data retention:** queued events kept max 90 days or until sent; withdrawal deletes the queue immediately. No server-side retention is defined here; the adapter set at build time must not retain raw events longer than 90 days (`POL-005`, `POL-006`; verify current platform policy).

## 5. Acceptance criteria

- [x] Event schema covers required tracking with version, parameters, consent category, offline rule, dedupe key and purpose (`ANL-001..025`, §2): sessions, tutorial, stage start/complete/quit, hints, undo, echo, shard, settings, consent, errors, archive, story skip; ads/purchases/notifications `N/A — absent`.
- [x] No event fires before required consent; reject equals accept; withdrawal works (§1, `ANL-021`, `SCR-SYS-03`).
- [x] Events are `snake_case`, versioned and routed through an abstract wrapper (§1–§2).
- [x] Funnels and KPIs have formulas, targets marked `ASM` and decision rules (§3).
- [x] Technical health events and log sanitisation are specified (§4).
- [x] Experiments have guardrails and rollback; no manipulative tests (§4).
- [x] Warning-sign rule is explicit: fix the design, not pressure/ads (§1, §3).
