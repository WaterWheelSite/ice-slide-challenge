# Animation, Audio and Haptics — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/animation-and-audio.md`. Feedback ladder, pitch escalation, quiet-dip rule and reward timings are owned by `references/game-feel-and-reward.md` / `reward-map.md`; measurable accessibility limits by `accessibility-localization.md`; sprite contract fields by `art-assets.md`; prompts by `asset-engine.md`.

Conventions: `ASM` on unvalidated numbers. **Frame-based** character animations (`ANM-CHAR-*`, 23 sheets) are generated sprite sheets with prompt rows in `asset-engine.md`; **procedural** animations (all other `ANM-*`, 108 IDs) are delivered by engine tween / shader / particle systems using `AST-*` sprites and have implementation rows in the procedural table of `asset-engine.md` (no generated file). Easing: `eo` ease-out, `eio` ease-in-out, `eoB` ease-out-back (overshoot), `ei` ease-in, `lin` linear. Priority: P0 critical, P1 high, P2 normal, P3 low.

## 1. Animation principles applied

- Feedback begins within 100 ms of input (`game-feel-and-reward.md` §1). Press-down starts on pointer-down.
- Animate what communicates state, character, input or payoff: buttons, devices, Nivo, ghosts, echoes, camera, ambient layers and colour-combo steps. Nothing decorative competes with gameplay-critical information.
- Every state-changing animation has an interrupt rule and deterministic end state (logical state is already final in `Game.Domain`; animation never drives state).
- Every visual reward hit maps to a colour-combo step in `reward-map.md` §1.
- Ambient loops are cheap (shader UV scroll / low-rate transform / pooled particles) and pause when a popup opens, the game is paused, the app is backgrounded, or the layer is off-screen. Reduced-motion mode stops all ambient drift, shake, slow-motion and parallax.

## 2. Animation table

`Layers`: UI / SPR (sprites) / FX (particles/glow) / CAM / BG. `Interrupt`: what happens when interrupted (all end in the deterministic logical state).

### 2.1 App, screen transitions and UI components (`ANM-UI-*`, 30)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-UI-001` | Splash logo | Boot | Fade + rise 16 px of logo lockup | 600 | eo | No | UI | plays to end | static logo | `MUS-001` | — | P1 |
| `ANM-UI-002` | Screen transition | Screen change | Cross-fade + 2 % scale | 300 | eio | No | UI+BG | snaps to end | instant cut | — | — | P1 |
| `ANM-UI-003` | Popup open | Popup shown | Scale 0.92→1 + fade, shadow grows | 220 | eoB | No | UI | plays to end | fade 100 ms only | `SFX-UI-005` | — | P1 |
| `ANM-UI-004` | Popup close | Popup closed | Scale 1→0.96 + fade | 160 | ei | No | UI | snaps closed | instant hide | `SFX-UI-006` | — | P1 |
| `ANM-UI-005` | Resume from background | App foregrounded | Fade from `#0B1B2E` | 200 | eo | No | Full screen | ends in current state | instant | — | — | P2 |
| `ANM-UI-006` | Toast slide | Toast shown/hidden | Slide from top 24 px + fade / reverse | 200 / 160 | eo / ei | No | UI | new toast replaces | static show 2.4 s | `SFX-UI-001` | — | P2 |
| `ANM-UI-007` | Tooltip fade | Hover/focus tooltip | Fade in | 120 | lin | No | UI | instant hide | static | — | — | P3 |
| `ANM-UI-008` | Focus / hover ring | Keyboard focus / hover | Ring fades in and pulses 0.9→1.05 | 1200 | eio | Yes | UI | ring follows focus | static ring | — | — | P1 |
| `ANM-UI-009` | Loading spinner | Loading | Rotating ice-crystal arc | 1000 | lin | Yes | UI | stops on load | static "Loading…" text | — | — | P3 |
| `ANM-UI-010` | Button idle loop | Idle interactive button | Breathing top highlight 0→12 % overlay | 2400 | eio | Yes | UI sprite | pauses when popup opens | none (static) | — | — | P3 |
| `ANM-UI-011` | Button press-down | Pointer down / Enter on button | Translate down by bevel height (primary 10 px, others 8 px), shadow shrinks, highlight dims | 60 | eo | No | UI | on release → `ANM-UI-012` | instant state swap | `SFX-UI-001` | `HAP-001` | P1 |
| `ANM-UI-012` | Button release spring-back | Pointer up / activation | Translate back with 6 % overshoot | 160 | eoB | No | UI | cancels press-down | instant | — | — | P1 |
| `ANM-UI-013` | Disabled settle | Button becomes disabled | Desaturate → `#3A4F66` | 120 | eo | No | UI | snaps | static | — | — | P3 |
| `ANM-UI-014` | Locked wiggle | Locked node / locked device tapped | Rotate ±2.5° twice | 240 | eio | No | UI | stops on repeat tap | no wiggle; lock icon | `SFX-UI-008` | — | P2 |
| `ANM-UI-015` | Success flash | Save ok / consent saved | Glow ring flash on element | 260 | eo | No | UI | — | static tick | `SFX-UI-012` | — | P3 |
| `ANM-UI-016` | Error soft shake | Error dialog opens | Translate ±4 px twice | 240 | eio | No | UI | — | none | `SFX-UI-009` | — | P3 |
| `ANM-UI-017` | Toggle flip | Toggle tapped | Knob slides, track tints | 140 on / 120 off | eoB | No | UI | reverses mid-way | instant | `SFX-UI-003` / `004` | `HAP-001` | P1 |
| `ANM-UI-018` | Slider knob drag | Knob dragged | Knob follows pointer, scale 1.08 | follow / 100 settle | lin / eo | No | UI | release settles | instant | `SFX-UI-001` | — | P1 |
| `ANM-UI-019` | Slider fill | Value change | Fill width slides to value | 120 | eo | No | UI | retargets | instant | — | — | P2 |
| `ANM-UI-020` | Progress bar fill | Progress changes | Fill to new ratio | 400 | eo | No | UI | retargets | instant | — | — | P2 |
| `ANM-UI-021` | Tab underline | Tab selected | Underline slides | 160 | eo | No | UI | retargets | instant | `SFX-UI-007` | — | P3 |
| `ANM-UI-022` | List item press | Row press / hover | Lift 2 px + highlight | 80 | eo | No | UI | — | static highlight | `SFX-UI-001` | — | P3 |
| `ANM-UI-023` | List scroll bounce | Overscroll | Bounce 8 px | 200 | eoB | No | UI | — | none | — | — | P3 |
| `ANM-UI-024` | Archive card stamp | New memory archived | Card drops 12 px + glow ring + stamp | 400 | eoB | No | UI | — | static reveal | `SFX-UI-010` | `HAP-005` | P2 |
| `ANM-UI-025` | Card reveal | Card appears (stage card, archive card) | Fade + scale 0.94→1 | 320 | eo | No | UI | snaps | instant | `SFX-UI-005` | — | P2 |
| `ANM-UI-026` | Seal checklist tick | Exit seal met | Chip scale 1→1.15→1, tick draws | 220 | eoB | No | UI | — | static tick | `SFX-OBJ-002` | `HAP-003` | P1 |
| `ANM-UI-027` | Text-size layout tween | Text size changed | Rows relayout to new metrics | 220 | eio | No | UI | snaps to final layout | instant | — | — | P2 |
| `ANM-UI-028` | Stage node select zoom | Map node selected | Node scale 1.08, label lifts | 240 | eoB | No | Map | — | instant | `SFX-UI-011` | — | P2 |
| `ANM-UI-029` | Shard count-up | Shard counter increases | Digits count up + chip pulse | 500 | eo | No | UI | jumps to final | instant final value | `SFX-OBJ-012` | — | P2 |
| `ANM-UI-030` | Mode chip switch | Plan ↔ Run | Chip flips PLAN (ice blue) ↔ RUN (amber), 6 % scale pulse | 220 | eoB | No | UI | snaps to final state | instant swap | `SFX-UI-007` | `HAP-001` | P2 |

### 2.2 Chapter map (`ANM-MAP-*`, 6)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-MAP-001` | Stage node unlock | Stage completed | Node scales 1→1.15→1, gold rim draws, lock fades | 400 | eoB | No | UI/Map | plays to end | instant unlocked state | `SFX-UI-011` | `HAP-005` | P1 |
| `ANM-MAP-002` | Path draw | Chapter unlocks / map opens | Light thread travels along path to next node | 600 | eo | No | Map | snaps to drawn | static drawn path | `SFX-UI-012` | — | P2 |
| `ANM-MAP-003` | Nivo avatar move | Current node changes | Avatar hops 24 px along path | 400 | eoB | No | Map | snaps to node | instant move | `SFX-CHAR-001` | — | P2 |
| `ANM-MAP-004` | Chapter region reveal | Chapter unlocked | Region warms (gradient overlay + lantern glows) | 900 | eio | No | Map/BG | snaps to warm | static warm region | `SFX-UI-012` | `HAP-005` | P2 |
| `ANM-MAP-005` | Completion flourish | Chapter completed | Crest blooms, snow-motes burst | 700 | eoB | No | Map/FX | snaps | static crest | `SFX-UI-010` | `HAP-005` | P2 |
| `ANM-MAP-006` | Map ambient loop | Map idle | Aurora drift + slow snow + lantern flicker | 6000 | lin | Yes | Map/BG | pauses on popup | none (static map) | — | — | P3 |

### 2.3 Gameplay objects and devices (`ANM-OBJ-*`, 30)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-OBJ-001` | Rotator toggle | `CTRL-02` toggle or linked switch (visual only when plan-toggled) | Beam rotates between −0° and up-30° around pivot; frost dust | 800 (48 ticks when switch-linked) | eio | No | SPR | reverses mid-way | instant angle swap + icon | `SFX-OBJ-027` | `HAP-001` | P1 |
| `ANM-OBJ-002` | Mover block slide | Switch-linked or plan-toggled mover | Block translates between anchors along rail | 800 (distance/384 px/s when switch-linked) | lin | No | SPR | reverses mid-way | instant position swap | `SFX-OBJ-028` | `HAP-001` | P1 |
| `ANM-OBJ-003` | Rune Switch on | First overlap by Nivo/ghost | Hex ring flashes, glyph lights amber, latch click | 220 | eoB | No | SPR/FX | snaps on | static lit state | `SFX-OBJ-002` | `HAP-003` | P0 |
| `ANM-OBJ-004` | Pressure plate press | Nivo/ghost overlaps plate | Plate sinks 8 px, ring lights, holder glyph appears | 120 | eo | No | SPR | snaps | static pressed | `SFX-OBJ-003` | `HAP-003` | P0 |
| `ANM-OBJ-005` | Pressure plate release | Holder leaves plate | Plate rises 8 px, ring dims | 120 | eo | No | SPR | snaps | static raised | `SFX-OBJ-004` | — | P1 |
| `ANM-OBJ-006` | Ice barrier shatter | Impact ≥ 450 px/s | Cracks flash then burst into shards, floor debris fades | 300 | eo | No | SPR/FX | plays to end | instant broken sprite | `SFX-OBJ-005` | `HAP-004` | P0 |
| `ANM-OBJ-007` | Memory slab arm | `CTRL-03` arm | Spiral brightens amber, dashed ring expands | 300 | eoB | No | SPR/FX | toggles | static amber spiral | `SFX-OBJ-014` | `HAP-001` | P1 |
| `ANM-OBJ-008` | Memory slab capture ripple | Run crosses slab and ends (recording stored) | Concentric ripple from slab, mini path ribbon draws above it | 400 | eo | No | SPR/FX | restarts | static "Recorded" chip | `SFX-OBJ-013` | `HAP-002` | P1 |
| `ANM-OBJ-009` | Echo fountain arm | `CTRL-03` arm | Arch rune lights amber, three dots orbit once | 300 | eoB | No | SPR/FX | toggles | static amber arch | `SFX-OBJ-014` | `HAP-001` | P1 |
| `ANM-OBJ-010` | Echo fountain playback swirl | Echo starts | Arch pulses, swirl ring rises and fades | 600 | lin | Yes | SPR/FX | stops with playback | static active arch | `SFX-OBJ-015` | — | P2 |
| `ANM-OBJ-011` | Echo bridge solidify | Echo overlaps sensor | Lattice lines draw from centre outward, glow | 260 | eo | No | SPR/FX | snaps to solid | static solid bridge | `SFX-OBJ-016` | `HAP-004` | P0 |
| `ANM-OBJ-012` | Echo door open | All sockets active | Gate halves slide apart, pips fill amber | 250 | eo | No | SPR/FX | snaps | instant open sprite | `SFX-OBJ-017` | `HAP-005` | P0 |
| `ANM-OBJ-013` | Echo door close | Sockets released | Gate halves slide shut | 200 | ei | No | SPR | snaps | instant closed sprite | `SFX-OBJ-018` | — | P1 |
| `ANM-OBJ-014` | Frozen waterfall melt | Linked rune ON | Ice pillar softens into falling mist, rune link flash | 500 | eio | No | SPR/FX | snaps to mist | instant mist sprite | `SFX-OBJ-019` | — | P1 |
| `ANM-OBJ-015` | Frozen waterfall refreeze | Linked rune OFF / reset | Mist hardens back into ice pillar | 500 | eio | No | SPR/FX | snaps to ice | instant ice sprite | `SFX-OBJ-020` | — | P2 |
| `ANM-OBJ-016` | Collapsing bridge crack | First Nivo contact | Planks crack, small powder puffs, countdown rim shows | 300 (continues as 48-tick countdown) | eo | No | SPR/FX | snaps on collapse | static crack overlay + countdown bar | `SFX-OBJ-021` | `HAP-002` | P0 |
| `ANM-OBJ-017` | Collapsing bridge crumble | Countdown reaches 0 | Planks break and fall off-screen, dust | 500 | ei | No | SPR/FX | plays to end | instant fallen sprite | `SFX-OBJ-022` | `HAP-004` | P0 |
| `ANM-OBJ-018` | Exit crystal open | All exit seals active | Crystal flares amber, light pillar rises, seal pips fill | 400 | eoB | No | SPR/FX | plays to end | static open crystal | `SFX-OBJ-024` | `HAP-005` | P0 |
| `ANM-OBJ-019` | Exit crystal sealed nudge | Touch while sealed | Crystal dims, small shake ±2 px, seal pips flash missing ones | 240 | eio | No | SPR/UI | snaps | static missing-seal pip highlight | `SFX-OBJ-023` | `HAP-001` | P2 |
| `ANM-OBJ-020` | Echo shard idle loop | Shard present | Gentle bob ±4 px + sparkle pulse | 1800 | eio | Yes | SPR/FX | pauses off-screen | static shard | — | — | P3 |
| `ANM-OBJ-021` | Echo shard collect | Nivo overlaps shard | Shard spins, scales up 1.3×, bursts into `AST-VFX-010` | 220 | eoB | No | SPR/FX | plays to end | static collected tick | `SFX-OBJ-012` | `HAP-004` | P1 |
| `ANM-OBJ-022` | Last-grip marker set | Grip landing | Pin flag hops to the new last-grip tile, ring pulse | 300 | eoB | No | SPR | snaps | instant reparent | `SFX-OBJ-006` | — | P3 |
| `ANM-OBJ-023` | Launch reticle draw | Aim starts | Reticle ring draws around Nivo + arrow aligns | 160 | eo | No | UI/World | snaps to pointer | static reticle | `SFX-OBJ-009` | — | P1 |
| `ANM-OBJ-024` | Power arc fill | Aim power changes | Arc fills 0–100 % with 10 % tick marks | per step 40 | eo | No | UI/World | retargets | numeric % label | `SFX-OBJ-009` | — | P1 |
| `ANM-OBJ-025` | Ghost echo appear | Armed echo starts at tick 0 | Ghost fades in 0→60 % alpha, dashed rim draws, trail begins | 200 | eo | No | SPR/FX | follows playback | static ghost + label | `SFX-OBJ-015` | `HAP-004` | P0 |
| `ANM-OBJ-026` | Ghost echo dissolve | Playback ends / catch recording end | Ghost fades 60 %→0, dashed rim collapses | 200 | ei | No | SPR/FX | snaps hidden | instant hide | `SFX-OBJ-013` | — | P1 |
| `ANM-OBJ-027` | Avalanche roll loop | Avalanche echo playing | Boulder rotates along timeline path, snow plume behind | 600 | lin | Yes | SPR/FX | stops with playback | static boulder + zone hatch | `SFX-OBJ-025` | — | P1 |
| `ANM-OBJ-028` | Avalanche dust burst | Sweep zone becomes active | Dust curtain swells along zone edges | 300 | eo | No | FX | snaps | static hatch zone + label | `SFX-OBJ-025` | — | P1 |
| `ANM-OBJ-029` | Grip landing pulse | Nivo grips pad | Pad ring expands 0.8→1.2 scale, tread stripes flash | 160 | eo | No | SPR/FX | snaps | static ring | `SFX-OBJ-006` | — | P2 |
| `ANM-OBJ-030` | Echo socket pip light | Socket state changes | Door/exit pip fills or empties | 160 | eo | No | SPR/UI | snaps | static pip state | `SFX-OBJ-002` | — | P2 |

### 2.4 Characters (`ANM-CHAR-*`, 23 frame-based sheets — generated outputs in `asset-engine.md` Batch 3B)

Sheet rules: cells are square or rectangular frames laid out left→right, top→bottom; transparent background; pivot bottom-centre for grounded characters (centre for ghosts/aura); 2× reference resolution (512 px cells at 2× for 96 px cells), so sheets are crisp at 21:9 tablets. Frame count and grid below must match `asset-engine.md` exactly. Every sheet has a **reduced-motion alternative**: show 1 static key frame (first frame) and cross-fade state changes in 160 ms.

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing / frame timing | Loop? | Sheet layout | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-CHAR-001` | Nivo grip idle | `GRIPPED` idle in Plan Mode | Breathing, tail sway, scarf ripple | 1200 | 8 frames × 150 ms; frame-by-frame | Yes | 8×1 of 512×512 (4096×512) | snaps to aim/slide | frame 1 static | `SFX-CHAR-001` occasionally (no auto-loop) | — | P1 |
| `ANM-CHAR-002` | Nivo aim wind-up | Aiming (`CTRL-01`/`12`) | Crouch, ears forward, tail steadies | 900 | 6 frames × 150 ms | Yes | 6×1 of 512×512 | snaps to slide | frame 1 static | `SFX-OBJ-009` | — | P1 |
| `ANM-CHAR-003` | Nivo slide | `RUNNING` on surface | Streamlined slide, scarf and tail trailing, lean into slope | 640 | 8 frames × 80 ms | Yes | 8×1 of 512×512 | snaps to airborne/grip/catch | frame 1 static + speed lines | `SFX-CHAR-003` | — | P0 |
| `ANM-CHAR-004` | Nivo airborne tuck | `RUNNING` airborne | Curled ball tuck, tail wrap, scarf swirl | 480 | 6 frames × 80 ms | Yes | 6×1 of 512×512 | snaps to land | frame 1 static | `SFX-CHAR-004` | — | P1 |
| `ANM-CHAR-005` | Nivo land & settle | Airborne → surface | Stretch-squash landing, tail counters, scarf settles | 400 | 8 frames × 50 ms | No | 8×1 of 512×512 | snaps to slide/idle | frames 1 and 8 only | `SFX-CHAR-005` | `HAP-005` | P1 |
| `ANM-CHAR-006` | Nivo celebrate | Stage Complete | Hop, tail wag, scarf twirl, happy eyes | 900 | 10 frames × 90 ms | No (holds last) | 5×2 of 512×512 | holds last frame | frame 10 static | `SFX-CHAR-006` | `HAP-006` | P1 |
| `ANM-CHAR-007` | Nivo soft-sad | Sealed-exit nudge or soft catch | Ears droop, tiny huff | 700 | 8 frames × 87 ms | No | 8×1 of 512×512 | snaps | frame 8 static | `SFX-CHAR-007` | — | P3 |
| `ANM-CHAR-008` | Nivo surprised | First echo sight / unexpected catch | Ears perk, eyes wide, tail poof | 500 | 6 frames × 83 ms | No | 6×1 of 512×512 | snaps | frame 6 static | `SFX-CHAR-008` | — | P3 |
| `ANM-CHAR-009` | Nivo hint look-up | Hint pressed | Tilts head up toward Pip, ears swivel | 600 | 6 frames × 100 ms | No | 6×1 of 512×512 | snaps | frame 6 static | `SFX-CHAR-009` | — | P2 |
| `ANM-CHAR-010` | Nivo safe-return reform | Catch → respawn at last grip | Curl into snow puff, reappear with a shake | 500 | 10 frames × 50 ms | No | 5×2 of 512×512 | snaps to idle | frames 1 and 10 only | `SFX-CHAR-010` | `HAP-002` | P1 |
| `ANM-CHAR-011` | Nivo exit touch | Exit overlaps with seals met | Leap into crystal light, scarf flourish | 800 | 8 frames × 100 ms | No (holds) | 8×1 of 512×512 | holds last frame | frame 8 static | `SFX-CHAR-011` | `HAP-005` | P1 |
| `ANM-CHAR-012` | Pip perch idle | Pip perched on Nivo/HUD | Round puff, head tilts, scarf tail sways | 1200 | 8 frames × 150 ms | Yes | 8×1 of 256×256 | snaps | frame 1 static | `SFX-CHAR-012` | — | P2 |
| `ANM-CHAR-013` | Pip fly | Pip flies to hint/echo | Wing flutter, short trail | 600 | 8 frames × 75 ms | Yes | 8×1 of 256×256 | snaps to perch | frame 1 static | `SFX-CHAR-014` | — | P2 |
| `ANM-CHAR-014` | Pip cheer | Shard collected / echo works | Loop-the-loop, trill pose | 700 | 8 frames × 87 ms | No | 8×1 of 256×256 | snaps | frame 8 static | `SFX-CHAR-013` | — | P3 |
| `ANM-CHAR-015` | Ysol frozen shimmer | Story beat with Ysol | Soft inner glow pulse inside ice, snowflakes drift | 2000 | 6 frames × 333 ms | Yes | 6×1 of 1024×1024 | snaps | frame 1 static | `SFX-CHAR-015` | — | P2 |
| `ANM-CHAR-016` | Echo-Kael idle float | Story beat with Kael | Hover, robes ripple, seams glow | 1600 | 8 frames × 200 ms | Yes | 8×1 of 512×512 | snaps | frame 1 static | `SFX-CHAR-016` | — | P2 |
| `ANM-CHAR-017` | Echo-Kael point gesture | Kael explains a route | Traces a glowing arc with one hand | 900 | 8 frames × 112 ms | No | 8×1 of 512×512 | snaps | frame 8 static | `SFX-CHAR-016` | — | P2 |
| `ANM-CHAR-018` | Cinderhart sleeping breath | Heart chamber idle | Slow breathing, ember seams brighten/dim | 2400 | 8 frames × 300 ms | Yes | 8×1 of 1024×512 | snaps | frame 1 static | `SFX-CHAR-017` | — | P2 |
| `ANM-CHAR-019` | Cinderhart waking eye | Final decision card | One amber eye opens a quarter, embers rise | 1200 | 10 frames × 120 ms | No (holds) | 5×2 of 1024×512 | holds last frame | frame 10 static | `SFX-CHAR-017` | `HAP-007` | P1 |
| `ANM-CHAR-020` | Frost Elk echo walk | ECHO-01/07/10 playing | Gentle translucent walk, antlers leave star-motes | 800 | 8 frames × 100 ms | Yes | 8×1 of 512×256 | snaps | frame 1 static | `SFX-CHAR-018` | — | P1 |
| `ANM-CHAR-021` | Courier echo glide | ECHO-03/04/06/08/11 playing | Swift low glide, lantern satchel trail | 600 | 8 frames × 75 ms | Yes | 8×1 of 256×256 | snaps | frame 1 static | `SFX-CHAR-019` | — | P1 |
| `ANM-CHAR-022` | Frozen villagers shimmer | CH-01 story/tableau | Inner glow pulse on frozen villagers, frost sparkle | 2000 | 6 frames × 333 ms | Yes | 6×1 of 512×512 | snaps | frame 1 static | `SFX-CHAR-015` low | — | P3 |
| `ANM-CHAR-023` | Frozen forest creatures shimmer | CH-02 tableau | Inner glow pulse on hare and lynx in ice | 2200 | 6 frames × 366 ms | Yes | 6×1 of 512×512 | snaps | frame 1 static | — | — | P3 |

Ghost echoes reuse the Nivo sheets (`ANM-CHAR-002/003/004/005`) with the echo shader (teal-violet tint, 60 % alpha, dashed rim) plus `AST-VFX-007` aura — no separate sheet.

### 2.5 Feedback juice, VFX and colour combo (`ANM-VFX-*`, 12)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-VFX-001` | Combo step 1 | First chain event | 6 snow-motes `#7FDBFF`, object scale 1.04 | 140 | eo | No | FX | restarts per event | static aqua outline 160 ms | `SFX-OBJ-002` pitch G4 | `HAP-003` light | P1 |
| `ANM-VFX-002` | Combo step 2 | Second chain event | 10 ice sparks + ring `#4FD1FF`, scale 1.07 | 160 | eoB | No | FX | restarts per event | static ring | pitch A4 | `HAP-003` med | P1 |
| `ANM-VFX-003` | Combo step 3 | Third/fourth event or echo link | 16 star-shards `#5FE3FF`/`#FFD166`, scale 1.10, 4 px shake | 180 | eoB | No | FX/CAM | restarts | static star badge, no shake | pitch B4 | `HAP-004` | P1 |
| `ANM-VFX-004` | Combo step 4 | Perfect chain / perfect landing + echo link | 24 crystal burst `#FFE29A`, scale 1.14, 6 px shake | 220 | eoB | No | FX/CAM | restarts | static gold outline, no shake | pitch D5 | `HAP-004` strong | P1 |
| `ANM-VFX-005` | Combo step 5 (stage payoff) | Stage solved | Confetti-snow `#FFC857`/`#8CEBFF`, light pillar, slow-motion 0.35× 600 ms | 1400 | eo | No | FX/CAM/UI | plays to end | static gold card, no slow-mo | Quiet dip 200 ms → `MUS-007` chord G5 | `HAP-006` | P0 |
| `ANM-VFX-006` | Combo step 6 (milestone) | Chapter complete / finale / epilogue | 60 aurora ribbons `#FFC857`/`#FF9BD2`, crystal bloom, 1.5 s pan | 3200 | eio | No | FX/CAM/UI | plays to end | static chapter crest | Quiet dip 300 ms → `MUS-008`/`MUS-009` | `HAP-007` | P1 |
| `ANM-VFX-007` | Launch puff | Launch release | Snow puff at pad, 4 snow-motes | 160 | eo | No | FX | restarts | hidden | `SFX-CHAR-002` | `HAP-002` | P2 |
| `ANM-VFX-008` | Speed trail loop | Nivo speed > 600 px/s | Streak trail behind Nivo, heat-shimmer-free | 300 | lin | Yes | FX | ends on stop | none | `SFX-CHAR-003` | — | P2 |
| `ANM-VFX-009` | Grip landing ring | Grip contact | Expanding ring `AST-VFX-003` from pad | 200 | eo | No | FX | restarts | static ring | `SFX-OBJ-006` | `HAP-005` | P2 |
| `ANM-VFX-010` | Safe-return snow puff | Catch → reform | Big snow puff `AST-VFX-011`, two-note soft fall | 500 | eo | No | FX/SPR | plays to end | static puff card | `SFX-OBJ-011` + `SFX-CHAR-010` | `HAP-002` | P1 |
| `ANM-VFX-011` | Echo capture ripple | Recording stored at run end | Ripple `AST-VFX-006` + mini path ribbon | 300 | eo | No | FX/UI | restarts | static "Recorded" chip | `SFX-OBJ-013` | `HAP-002` | P2 |
| `ANM-VFX-012` | Exit crystal flare | Exit opens / finale resonance | Flare `AST-VFX-018` + light pillar | 500 | eoB | No | FX | plays to end | static flare frame | `SFX-OBJ-024` | `HAP-005` | P1 |

Slow-motion, screen shake (4–6 px), camera zoom and flash never exceed photosensitivity limits (`accessibility-localization.md` §1: ≤ 3 flashes/s, no full-screen white flash); reduced-motion removes slow-motion, shake, zoom and flash.

### 2.6 Win / play-flow sequences (`ANM-PLAY-*`, 6)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-PLAY-001` | Stage intro | `SYS-004` stage loaded | Iris-in from card into world; camera settles | 400 | eo | No | CAM/UI | snaps | instant cut | `MUS-003..006` fade-in | — | P2 |
| `ANM-PLAY-002` | Run start banner | Launch | Mode chip flips to RUN, thin "RUN" ribbon slides 12 px | 220 | eo | No | UI | snaps | static chip | `SFX-UI-007` | `HAP-002` | P2 |
| `ANM-PLAY-003` | Fast-forward overlay | `CTRL-11` | Subtle speed-line vignette + pitch-up tick; playback ×2 | 100 | eo | Yes (while held/toggled) | UI | ends on run end | none (text "×2") | `SFX-UI-011` v2 | — | P3 |
| `ANM-PLAY-004` | Stage complete timeline | `SYS-009` | 0–600 ms slow-mo combo 5; 300–1100 ms count-up summary; 1200 ms buttons in | 1800 | eo | No | FX/UI | snaps to summary | instant summary card | `MUS-007` | `HAP-006` | P0 |
| `ANM-PLAY-005` | Chapter milestone timeline | Chapter closing card | Aurora ribbons + crest + map warm transition | 3200 | eio | No | UI/BG/FX | snaps to card | static card | `MUS-008` | `HAP-007` | P1 |
| `ANM-PLAY-006` | Final decision card reveal | `SCR-PLAY-06` opens | Two option cards rise 24 px + fade, equal timing | 600 | eo | No | UI | snaps | instant cards | `MUS-009` | — | P1 |

### 2.7 Tutorial (`ANM-TUT-*`, 6)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-TUT-001` | Hand tap | Coach prompt on tappable target | Hand icon taps target with 8 px dip | 600 | eio | Yes | UI | stops on action | static hand + label | — | — | P2 |
| `ANM-TUT-002` | Drag-aim path | `TUT-001`/`TUT-012` | Finger traces drag path from Nivo, reticle follows | 1000 | eio | Yes | UI | stops on aim | static arrow with "Drag" label | — | — | P2 |
| `ANM-TUT-003` | Highlight pulse | Any coach prompt | Target outline pulses 0.9→1.08 opacity | 900 | eio | Yes | UI/World | stops on completion | static outline | — | — | P2 |
| `ANM-TUT-004` | Wrong-input nudge | 8 s inactivity or 3 ignored inputs | Bubble nudges ±4 px, text reminder | 400 | eio | No | UI | stops | static bubble | `SFX-UI-011` soft | — | P3 |
| `ANM-TUT-005` | Skip button pulse | Coach prompt shown > 3 s | Skip tips label glows once | 1200 | eio | No | UI | — | static label | — | — | P3 |
| `ANM-TUT-006` | Arrow bounce | Directional hint | Arrow head bounces 10 px along direction | 700 | eio | Yes | UI | stops on completion | static arrow | — | — | P2 |

### 2.8 Ambient layer loops (`ANM-AMB-*`, 16 — one ambient ID per background/foreground layer)

All ambient loops are paused when a popup is open, the app is paused/backgrounded, or the layer is off-screen; reduced-motion stops them all (static layers). Speeds are `ASM`.

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-AMB-001` | CH-01 far (aurora drift) | Stage active | Aurora ribbon shift 0→3 % UV | 18000 | lin | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-002` | CH-01 mid (snow haze) | Stage active | Slow snow haze drift 12 px/s | 12000 | lin | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-003` | CH-01 near (lantern shimmer) | Stage active | Hearth window/lantern glow pulse | 3200 | eio | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-004` | CH-01 foreground (snowfall) | Stage active | Drifting snowflakes, 28 pooled sprites | 9000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |
| `ANM-AMB-005` | CH-02 far (aurora curtains) | Stage active | Mint aurora layers shift | 20000 | lin | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-006` | CH-02 mid (pine mist) | Stage active | Low mist drift | 14000 | lin | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-007` | CH-02 near (glass glints) | Stage active | Pine crystal glint sparkle | 2600 | eio | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-008` | CH-02 foreground (feather motes) | Stage active | Tiny bunting feathers drift, 16 sprites | 11000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |
| `ANM-AMB-009` | CH-03 far (rune lights) | Stage active | Rune lights slowly breathe | 4000 | eio | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-010` | CH-03 mid (mural shimmer) | Stage active | Gold seams shimmer | 3600 | eio | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-011` | CH-03 near (echo motes) | Stage active | Slow echo motes rise, 18 sprites | 10000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |
| `ANM-AMB-012` | CH-03 foreground (pillar dust) | Stage active | Fine dust motes drift | 13000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |
| `ANM-AMB-013` | CH-04 far (star ceiling) | Stage active | Star twinkle + aurora ribbons | 16000 | lin | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-014` | CH-04 mid (heart glow) | Stage active | Crystal heart glow pulse | 2800 | eio | Yes | BG | pauses | static | — | — | P3 |
| `ANM-AMB-015` | CH-04 near (ember vents) | Stage active | Embers rise slowly, 20 sprites | 9000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |
| `ANM-AMB-016` | CH-04 foreground (drifting embers) | Stage active | Sparse embers/snow drift | 12000 | lin | Yes | BG/FX | pauses | hidden | — | — | P3 |

### 2.9 Camera (`ANM-CAM-*`, 2)

| Anim ID | Target | Trigger | Description | Duration (ms) | Easing | Loop? | Layers | Interrupt behaviour | Reduced-motion alternative | Sound ID | Haptic | Priority |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| `ANM-CAM-001` | Horizontal follow pan | Nivo moves across stage | Camera pans horizontally within 0–384 px, 0.15 s smoothing | continuous | eio | No | CAM | retargets | fixed whole-stage view (no pan) | — | — | P1 |
| `ANM-CAM-002` | Chapter transition pan | Chapter card → map | Slow 1.2 s pan/zoom reveal of warmed region | 1200 | eio | No | CAM | snaps | instant cut | — | — | P3 |

## 3. Audio direction and sound specification

- **Mood:** wintry, warm, light-footed, spacious. Instruments: celesta, felt piano, glass harmonica/pad, soft strings, wooden flute, hand percussion (sleigh bells very sparingly), snow "puff" foley, ice "tink" foley. No harsh synths, no alarm buzzers, no electric guitars.
- **Character sound personality:** Nivo — soft fox chirps, playful yips, airy whoosh; Pip — bright snow-bunting chirps/trills; Ysol — warm non-verbal hum; Echo-Kael — low harmonic echo tone (like a bowed glass); Cinderhart — deep warm rumble/breath (never a roar). All non-verbal; no dialogue VO (`ASM-013`).
- **Pitch escalation:** chain feedback climbs the G major pentatonic (G4 392, A4 440, B4 494, D5 587, E5 659, G5 784 Hz), up to two octaves, resetting when the run ends (`game-feel-and-reward.md` §3). Repeated actions use 3–5 variants or 2–3 variants with ±2–4 % pitch variation. Quiet dip: 150–300 ms duck/silence immediately before each payoff (`DM-016`, `DM-017`, `DM-024`, `DM-025`, `DM-026`).

### 3.1 Sound effects (`SFX-*`, 59 base IDs / 95 variant files — each variant has its own prompt row in `asset-engine.md` Batch 8A)

`Variants` = number of files (v1..vN) in `asset-engine.md`. All SFX mastered ≤ −3 dBFS peak; loudness target −16 LUFS integrated for music, SFX balanced in mix groups (§5).

| Sound ID | Target / character | Action or state | Description | Variants | Length (ms) | Pitch range / variation | Priority | Mix group | Sound-off visual substitute |
|---|---|---|---|---|---|---|---|---|---|
| `SFX-UI-001` | UI button | Tap / click | Soft wooden-ice "tok" | 3 | 80–110 | G4–B4 ±3 % | P2 | UI | Button press animation `ANM-UI-011` |
| `SFX-UI-002` | UI back | Back / close | Soft descending "tu" | 2 | 100–130 | E4–D4 ±3 % | P2 | UI | Screen transition |
| `SFX-UI-003` | Toggle | On | Bright click up | 1 | 90 | B4 | P2 | UI | Toggle knob right + tint |
| `SFX-UI-004` | Toggle | Off | Soft click down | 1 | 90 | A4 | P2 | UI | Toggle knob left |
| `SFX-UI-005` | Popup | Open | Papery snow "fwoom" | 2 | 180–220 | — | P2 | UI | Popup scale-in `ANM-UI-003` |
| `SFX-UI-006` | Popup | Close | Short soft "fwip" | 2 | 140–170 | — | P2 | UI | Popup scale-out |
| `SFX-UI-007` | Tab | Switch | Tiny tick-tock | 2 | 70–90 | D5–E5 ±2 % | P3 | UI | Underline slides `ANM-UI-021` |
| `SFX-UI-008` | Locked control | Locked tap | Muted thunk | 2 | 120–150 | — | P2 | UI | `ANM-UI-014` wiggle + lock icon |
| `SFX-UI-009` | Error | Soft error / invalid | Gentle two-note down (never harsh) | 2 | 220–260 | E4→C4 | P2 | UI | `ANM-UI-016` soft shake + message |
| `SFX-UI-010` | Archive stamp | Memory archived | Wax-stamp "thup" + shimmer | 1 | 320 | — | P2 | UI | `ANM-UI-024` stamp + card |
| `SFX-UI-011` | Node / toast | Select / assist pulse | Glass "tink" | 2 | 90–140 | G5 ±3 % | P3 | UI | Node zoom / toast text |
| `SFX-UI-012` | Consent / path | Saved / light-thread | Soft rising chime | 1 | 300 | D5→A5 | P2 | UI | Success flash + tick |
| `SFX-CHAR-001` | Nivo | Idle chirp | Tiny fox chirp | 2 | 120–160 | ±4 % | P3 | Character | Idle animation |
| `SFX-CHAR-002` | Nivo | Launch whoosh | Airy "fwip" with scarf flutter | 3 | 220–300 | ±3 % | P1 | Character | Launch puff + reticle collapse |
| `SFX-CHAR-003` | Nivo | Slide loop | Soft ice hiss, loopable | 2 | 600 (loop) | ±2 % | P1 | Character | Speed trail + slide sheet |
| `SFX-CHAR-004` | Nivo | Airborne whoosh | Short breathy whoosh | 1 | 200 | — | P2 | Character | Airborne tuck sheet |
| `SFX-CHAR-005` | Nivo | Landing thump | Soft thump + snow puff | 2 | 160–200 | ±3 % | P1 | Character | Landing squash + ring |
| `SFX-CHAR-006` | Nivo | Celebrate yip | Two cheerful yips | 2 | 420–520 | ±3 % | P2 | Character | Celebrate sheet |
| `SFX-CHAR-007` | Nivo | Soft-sad | Tiny descending whimper (gentle) | 1 | 380 | — | P3 | Character | Soft-sad sheet + toast |
| `SFX-CHAR-008` | Nivo | Surprised | Quick squeak | 1 | 180 | — | P3 | Character | Surprised sheet |
| `SFX-CHAR-009` | Nivo / Pip | Hint look / hint | Soft "mrrp" | 2 | 200–260 | ±3 % | P2 | Character | Hint panel opens |
| `SFX-CHAR-010` | Nivo | Safe-return poof-voice | Soft "pomf" + sigh | 1 | 300 | — | P1 | Character | Reform sheet + puff |
| `SFX-CHAR-011` | Nivo | Exit touch | Gasp-chime | 1 | 380 | — | P2 | Character | Exit flare + celebrate |
| `SFX-CHAR-012` | Pip | Idle chirp | Bright two-note chirp | 2 | 140–180 | ±4 % | P3 | Character | Perch animation |
| `SFX-CHAR-013` | Pip | Cheer trill | Rising trill | 2 | 300–360 | ±3 % | P3 | Character | Pip cheer sheet |
| `SFX-CHAR-014` | Pip | Wing flutter | Soft flutter loop | 1 | 260 | — | P3 | Character | Fly sheet |
| `SFX-CHAR-015` | Ysol | Warm hum | Non-verbal warm hum (2 notes) | 1 | 900 | — | P2 | Character | On-screen line + portrait |
| `SFX-CHAR-016` | Echo-Kael | Echo tone | Low glass-harmonica phrase | 2 | 700–900 | — | P2 | Character | On-screen line + portrait |
| `SFX-CHAR-017` | Cinderhart | Breath rumble | Deep warm breathing rumble | 2 | 1800–2200 | — | P2 | Character | Visual breath/subtitle "…" |
| `SFX-CHAR-018` | Frost Elk echo | Echo call | Gentle antler-chime call | 1 | 600 | — | P2 | Character | Elk sheet + trail |
| `SFX-CHAR-019` | Courier echo | Chime-whoosh | Quick bright whoosh + bell | 1 | 320 | — | P2 | Character | Courier sheet + trail |
| `SFX-OBJ-001` | Device toggle | Rotator/mover toggle | Wooden-ice snap | 2 | 140–180 | ±3 % | P2 | SFX | `ANM-OBJ-001/002` |
| `SFX-OBJ-002` | Rune Switch | On (pitch ladder step n) | Crystal hex chime, pitched G4/A4/B4/D5 by chain step | 3 | 180–240 | G4–D5 | P1 | SFX | Rune glow + checklist tick |
| `SFX-OBJ-003` | Pressure plate | Down | Soft click-clunk | 1 | 120 | — | P1 | SFX | Plate sinks + holder glyph |
| `SFX-OBJ-004` | Pressure plate | Up | Soft release | 1 | 110 | — | P2 | SFX | Plate rises |
| `SFX-OBJ-005` | Ice barrier | Shatter | Glassy shatter + tinkle | 2 | 320–380 | ±3 % | P1 | SFX | Shatter VFX + broken sprite |
| `SFX-OBJ-006` | Grip landing | Stop | Firm snow thump + tiny sparkle | 2 | 160–220 | ±3 % | P1 | SFX | Landing ring + pad pulse |
| `SFX-OBJ-007` | Slow snow | Slide through snow | Soft crunch loop | 2 | 400 (loop) | ±3 % | P2 | SFX | Snow dust + slow sheet |
| `SFX-OBJ-008` | Boost crystal | Boost | Rising crystal shimmer whoosh | 2 | 280–340 | ±3 % | P1 | SFX | Speed lines + sparkle |
| `SFX-OBJ-009` | Curve / aim tick | Deflect / aim tick | Light glass "tink" | 2 | 90–160 | D5–G5 | P1 | SFX | Reticle/arc update |
| `SFX-OBJ-010` | Ice wall bounce | Elastic bounce | Hollow ice "tock" | 1 | 140 | — | P2 | SFX | Bounce squash |
| `SFX-OBJ-011` | Snowbank catch | Catch | Soft snow "poof" | 2 | 220–260 | ±3 % | P1 | SFX | Snow puff VFX |
| `SFX-OBJ-012` | Echo Shard | Collect (pitch step) | Bright crystal ting, pitched by step | 3 | 160–220 | G4–D5 | P1 | SFX | Shard burst + counter |
| `SFX-OBJ-013` | Memory slab | Capture ripple | Water-glass ripple | 1 | 340 | — | P2 | SFX | Ripple VFX + "Recorded" chip |
| `SFX-OBJ-014` | Echo arm | Arm shimmer | Rising two-note shimmer | 2 | 240–300 | ±3 % | P2 | SFX | Arm glow + "ARMED" tag |
| `SFX-OBJ-015` | Echo playback | Playback start | Warm bell-like harmonic | 1 | 380 | — | P1 | SFX | Ghost appear + label |
| `SFX-OBJ-016` | Echo bridge | Solidify | Lattice chime shimmer | 1 | 320 | — | P1 | SFX | Lattice glow |
| `SFX-OBJ-017` | Echo door | Open | Stone-and-chime slide | 1 | 380 | — | P1 | SFX | Door open + pips |
| `SFX-OBJ-018` | Echo door | Close | Soft reverse slide | 1 | 260 | — | P2 | SFX | Door close |
| `SFX-OBJ-019` | Frozen waterfall | Melt | Airy hiss + trickle | 1 | 520 | — | P2 | SFX | Mist VFX |
| `SFX-OBJ-020` | Frozen waterfall | Refreeze | Soft crackle | 1 | 480 | — | P3 | SFX | Ice sprite returns |
| `SFX-OBJ-021` | Collapsing bridge | Crack | Sharp ice crack + creak | 2 | 260–320 | ±3 % | P1 | SFX | Crack overlay + countdown bar |
| `SFX-OBJ-022` | Collapsing bridge | Crumble | Planks/ice crumble | 2 | 480–560 | ±3 % | P1 | SFX | Fallen sprite + dust |
| `SFX-OBJ-023` | Exit crystal | Sealed nudge | Muted sealed chime | 1 | 240 | — | P2 | SFX | Sealed pips + nudge |
| `SFX-OBJ-024` | Exit crystal | Open | Bright rising chord | 1 | 520 | D5→A5 | P1 | SFX | Flare + light pillar |
| `SFX-OBJ-025` | Avalanche | Roll loop | Deep snowy rumble loop | 2 | 1200 (loop) | ±2 % | P1 | SFX | Boulder + hatch zone |
| `SFX-OBJ-026` | Rock catch | Thud | Muffled snow-covered thud | 2 | 220–260 | ±3 % | P2 | SFX | Snow puff |
| `SFX-OBJ-027` | Rotator | Rotate creak | Soft ice-groan rotate | 1 | 600 | — | P2 | SFX | Rotator tween |
| `SFX-OBJ-028` | Mover block | Slide loop | Low ice-on-rail slide | 1 | 500 (loop) | — | P2 | SFX | Block tween |

### 3.2 Music (`MUS-*`, 14 tracks/layers)

| Music ID | Track / layer | When it plays | Mood | Tempo (BPM) | Key | Length | Loop points | Fade in / out (ms) |
|---|---|---|---|---|---|---|---|---|
| `MUS-001` | Main theme — "The Ice Remembers" | Menu, splash | Wistful, warm, opening | 72 | D major | 2:00 | 0:00 / 1:58 | 600 / 600 |
| `MUS-002` | Chapter Map — "Routes of Light" | Map, Archive | Light, hopeful, walking | 80 | G major | 1:48 | 0:00 / 1:46 | 500 / 500 |
| `MUS-003` | CH-01 ambient — "Hearthmere Asleep" | CH-01 stages | Hushed wonder, warm windows | 64 | D major | 2:20 | 0:00 / 2:18 | 400 / 400 |
| `MUS-004` | CH-02 ambient — "Glass Pines" | CH-02 stages | Curious, shimmering, gentle | 72 | B minor | 2:16 | 0:00 / 2:14 | 400 / 400 |
| `MUS-005` | CH-03 ambient — "Rimewright Echoes" | CH-03 stages | Ancient, spacious, mysterious | 60 | E dorian | 2:32 | 0:00 / 2:30 | 500 / 500 |
| `MUS-006` | CH-04 ambient — "Heart of the Frost" | CH-04 stages | Awe, tender tension, glowing | 58 | D minor | 2:40 | 0:00 / 2:38 | 500 / 500 |
| `MUS-007` | Stage solve stinger | Stage Complete (`DM-016`) | Triumphant, brief warmth | 96 | D major | 4.5 s | one-shot | 0 / 900 |
| `MUS-008` | Chapter milestone stinger | Chapter closing (`DM-024`) | Emotional lift, choir pad | 72 | G major | 6.0 s | one-shot | 100 / 1200 |
| `MUS-009` | Final decision / Epilogue theme — "The Keeper's Choice" | `SCR-PLAY-06`, epilogue cards | Weighty, tender, hopeful | 66 | D major | 2:10 | 0:00 / 2:08 | 300 / 800 |
| `MUS-010` | Credits theme — "The Ice Remembers (Reprise)" | Credits | Warm closure | 72 | D major | 1:40 | 0:00 / 1:38 | 600 / 800 |
| `MUS-011` | Tension layer — "Avalanche Breath" | Adaptive: enters in stages with avalanche/collapse while a Run is active | Rising pulse, held breath | 58 | D minor | 0:48 | 0:00 / 0:46 | 300 / 300 |
| `MUS-012` | Reward layer — "Chain of Light" | Adaptive: enters at chain step ≥ 2, rises with steps | Sparkling pentatonic motif | 90 | G major | 0:32 | 0:00 / 0:30 | 120 / 200 |
| `MUS-013` | Mystery echo layer — "Old Voices" | Adaptive: plays while any echo is armed or playing | Choir pad + celesta | 60 | E minor | 0:40 | 0:00 / 0:38 | 300 / 400 |
| `MUS-014` | Run pulse — "Slipstream" | Adaptive: low-key rhythm layer during Runs | Soft percussive ticks, motion | 84 | D major | 0:32 | 0:00 / 0:30 | 150 / 200 |

**Adaptive rules:** base chapter ambient + (run pulse when `RUN`) + (mystery layer when any echo armed/playing) + (tension layer when the stage declares `hazard_layer = true` and state is `RUN`) + (reward layer at chain ≥ 2, volume scales +1.5 dB per chain step to a +6 dB cap). Transitions crossfade per the fade columns; chain layer ducks out 200 ms on run end. **Silence rules:** quiet dip 200 ms (duck music −8 dB) before `MUS-007`, `MUS-008`, `MUS-009`; 300 ms before `MUS-008`/`MUS-009` on `SCR-PLAY-07`. **Pause behaviour:** music low-pass + −6 dB on Pause; muted on app background/focus loss; resume restores.

### 3.3 Haptics (`HAP-*`, 7)

| Haptic ID | Event | Pattern | Strength | Platform support | Off switch |
|---|---|---|---|---|---|
| `HAP-001` | Button / device toggle / aim tick | Single light tap 10 ms | Light | iOS Taptic, Android Vibrator (if present) | Settings → Accessibility → Haptics (default off) |
| `HAP-002` | Launch kick / reform / bridge crack | Double tap 12–18 ms | Medium | same | same |
| `HAP-003` | Chain event light (steps 1–2) | Single crisp tap 15 ms | Light–medium | same | same |
| `HAP-004` | Chain strong (steps 3–4), shard, echo, barrier | Short pulse 25 ms | Medium | same | same |
| `HAP-005` | Grip landing, echo door, exit open, archive stamp | Firm pulse 30 ms | Medium–strong | same | same |
| `HAP-006` | Stage complete | Pattern 40 ms – 60 ms gap – 40 ms | Strong | same | same |
| `HAP-007` | Chapter milestone / epilogue | Soft swell 80 ms | Medium | same | same |

Haptics are never the only feedback (every event has visual + sound) and default off (`accessibility-localization.md` §1).

## 4. Mixing, technical and sound-off

- **Mixer groups and defaults (`ASM`):** Master 0 dB, Music −6 dB, SFX −3 dB, Character −4 dB, UI −4 dB. Player sliders expose Music, SFX (covers SFX + Character) and UI volume 0–100 % (default 80 %) with a Mute-all toggle.
- **Loudness:** −16 LUFS integrated for music, true peak < −1 dBTP; SFX mastered ≤ −3 dBFS peak; verify per platform (`ASM`).
- **Ducking:** music −8 dB under `MUS-007/008/009` (attack 120 ms, release 400 ms); music −6 dB on Pause; echo layer ducks −3 dB when UI SFX plays.
- **Voice limit and priority:** max 24 concurrent SFX (P0 8, P1 8, P2/P3 8); steal lowest priority then oldest; loop sounds count 1 each; no clipping.
- **Pitch variation / anti-repetition:** per `references/game-feel-and-reward.md` §3 (3–5 variants for repeated actions or 2–3 variants with ±2–4 % pitch variation); chain pitch ladder G4→G5 and up.
- **Formats / import:** SFX OGG Vorbis q5 (mobile) / 48 kHz stereo for long, 44.1 kHz mono for short SFX; music OGG q6 stereo 44.1 kHz; loop metadata on loop tracks; load music via Addressables `audio_music`, SFX atlas clip table; memory budget ≤ 24 MB compressed audio.
- **Audio focus handling:** on calls/notifications/app switch, duck to 0 and pause music; restore on resume after 150 ms; unlock audio on first user gesture (desktop/browser builds if any); no audio when device muted (respect silent switch on iOS).
- **Sound-off mode:** the whole game is completable with sound off — every critical cue has a visual/text substitute (column in §3.1); captions default On; the dialogue is on-screen text; ambient/sound layers are optional; settings include a single Mute-all toggle.
- **Accessibility settings:** independent Music, SFX/UI sliders; Haptics toggle (default off); Captions toggle (default on); reduced-motion (affects animation, not audio); no audio-only information anywhere.

## 5. Acceptance criteria

- [x] Every animation and sound ID has a trigger, duration/timing, priority and sound-off or reduced-motion substitute where relevant (§2–§3).
- [x] Every category that exists has real `ANM` IDs: screens/UI (30), map (6), objects (30), characters (23), VFX/feedback (12), win/play flow (6), tutorial (6), ambient layers (16), camera (2) — total 131.
- [x] Buttons have the full state animation set with exact ms timings and depth travel (§2.1).
- [x] Every background/foreground layer has an ambient loop ID (§2.8: 4 per chapter × 4 chapters).
- [x] Every colour-combo step has its animation and pitch pairing (`ANM-VFX-001..006`; `reward-map.md` §1).
- [x] Music layers, triggers, transitions, mixer groups, ducking, voice limit and mute are set (§3.2, §4).
- [x] Loudness target and per-platform verification are stated (§4; `ASM`).
- [x] Reduced-motion alternatives, photosensitivity limits and sound-off path are complete (§2, §4; `accessibility-localization.md`).
- [x] Haptics have a map, toggle and non-haptic fallback (§3.3).
- [ ] Licences recorded for every sound, track and font — fonts recorded (`LIC-001/002`); audio is original generated work owned by the project (licence register `release-legal.md` §5.5, rows `LIC-003..`), verification pending.
