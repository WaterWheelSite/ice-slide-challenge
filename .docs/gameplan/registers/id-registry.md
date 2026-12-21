# ID Registry

Every entity ID in the package resolves here. Status values: `Planned` / `Specified` / `Tested` / `Blocked`.
ID formats are owned by the module that defines the entity; no placeholder IDs are used.

## 1. Allocated ID families (Gate 1)

| Family | Format | Owning file | Status | Count |
|---|---|---|---|---|
| Requirements | `REQ-<NNN>` | `registers/requirements.md` | Planned (Gate 1 skeleton; Confirmed at Gate 3) | 26 (`REQ-001`..`REQ-026`) |
| Assumptions | `ASM-<NNN>` | `registers/assumptions.md` | Planned (all Open) | 17 (`ASM-001`..`ASM-017`) |
| Decisions | `DEC-<NNN>` | `registers/decision-log.md` | Planned | 5 (`DEC-001`..`DEC-005`) |
| Open questions | `OQ-<NNN>` | `registers/open-questions.md` | Planned | 14 (`OQ-001`..`OQ-014`, all Open) |
| Risks | `RSK-<NNN>` | `registers/risk-register.md` | Planned | 14 (`RSK-001`..`RSK-014`) |
| Policy rows | `POL-<NNN>` | `registers/policy-register.md` | Planned | 10 (`POL-001`..`POL-010`) |
| Deliverables | `DEL-<NNN>` | `deliverable-manifest.md` | Planned | 26 (`DEL-001`..`DEL-026`) |

## 2. Entity families planned for allocation (Gate 2–5; none allocated yet)

| Family | Format | Owning module / planned file | Gate |
|---|---|---|---|
| Controls | `CTRL-<NN>` | `mechanics.md` | Gate 3 |
| Mechanics list | `MECH-<NNN>` | `mechanics.md` | Gate 3 |
| Gameplay objects | `OBJ-<NNN>` | `mechanics.md` | Gate 3 |
| State transitions | `SYS-<NNN>` | `mechanics.md` | Gate 3 |
| Stages | `LVL-<CC>-<NN>` | `levels.md` | Gate 3 |
| Chapters | Chapter codes `01`..`04` inside stage IDs | `narrative.md` / `levels.md` | Gate 3 |
| Cast | `CHAR-<NN>` (prefix owned by `narrative.md`) | `narrative.md` | Gate 3 |
| Story beats | `STB-<NNN>` | `narrative.md` | Gate 3 |
| Echo timelines | `ECHO-<NN>` | `levels.md` / stage data | Gate 3 |
| Tutorial prompts | `TUT-<NNN>` | `mechanics.md` | Gate 3 |
| Screens | `SCR-<AREA>-<NN>` | `screens-and-ui.md` | Gate 3 |
| Reward map rows | `DM-<NNN>` | `reward-map.md` | Gate 3 |
| Ethics audit rows | `ETH-<NNN>` + `EQ-01`..`EQ-21` | `ethics-audit.md` | Gate 3 |
| Visual asset IDs | `AST-<AREA>-<NNN>` | `art-assets.md` / `asset-engine.md` | Gate 3 |
| Animations | `ANM-<AREA>-<NNN>` | `animation-audio.md` | Gate 3 |
| SFX | `SFX-<AREA>-<NNN>` | `animation-audio.md` | Gate 3 |
| Music | `MUS-<NNN>` | `animation-audio.md` | Gate 3 |
| Haptics | `HAP-<NNN>` | `animation-audio.md` | Gate 3 |
| Analytics events | `ANL-<NNN>` | `analytics-privacy.md` | Gate 3 |
| Systems (technical) | `GAME-*` / `ORG-*` | `technical-plan.md` / `reuse-register.csv` | Gate 2–3 |
| Error codes | `ERR-<AREA>-<NNN>` | `technical-plan.md` | Gate 3 |
| Licences | `LIC-<NNN>` | `release-legal.md` | Gate 3 |
| Test cases | `TC-<AREA>-<NNN>` | `test-notes.md` | Gate 3 |
| Placeholders (prototype only) | `TEMP-ASSET-<NNN>` | `test-notes.md` | Gate 3 |
| Traceability rows | CSV rows | `registers/traceability.csv` | Gate 5 |

Note: `CHAR-<NN>` is a proposed prefix for the cast to avoid an overlap between chapter codes and character IDs; the final format is owned by `narrative.md` (Gate 3).

## 3. Concrete ID allocations by family (Gate 1)

- `REQ-001`..`REQ-026` — see `registers/requirements.md` (Draft, Gate 1 skeleton).
- `ASM-001`..`ASM-017` — see `registers/assumptions.md`.
- `DEC-001`..`DEC-005` — see `registers/decision-log.md`.
- `OQ-001`..`OQ-014` — see `registers/open-questions.md`.
- `RSK-001`..`RSK-014` — see `registers/risk-register.md`.
- `POL-001`..`POL-010` — see `registers/policy-register.md`.
- `DEL-001`..`DEL-026` — see `deliverable-manifest.md`.
