# Art and Asset Pipeline — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/art-and-asset-pipeline.md`. Dimension/camera semantics: `references/dimension-and-camera-guide.md` (2.5D side-view: 2D gameplay plane with 3D-looking rendered assets and faux depth). Animation/audio IDs: `animation-audio.md`. Generation prompts for every asset: `asset-engine.md`. UI layout/tokens: `screens-and-ui.md`.

Dimension and representation (`ASM-016`): **2.5D / hybrid** — stylised 3D-looking characters and props authored/rendered to sprite sheets; layered 2D side-view stage planes with dynamic light, reflections, particles and glow. Runtime is 2D sprites on one fixed gameplay plane (no runtime 3D meshes). **3D asset fields** (mesh, rig, LOD, collision) are `N/A at runtime — sprites are pre-rendered; source 3D/DCC files are kept for re-render, but no mesh/rig/LOD/collision ships`.

## 1. Art direction

- **Visual pillars:** (1) *Ice as glass, snow as softness* — clear blue ice with inner caustics against soft matte powder snow. (2) *Warmth remembers* — amber hearth light is the emotional accent in a cool frozen world. (3) *Motion leaves light* — every movement (Nivo, echoes, avalanche) leaves a luminous trail so the world visibly "remembers".
- **Five reference adjectives (repeated in every prompt):** **frost-luminous, storybook-soft, hand-carved, wistful, tactile**.
- **Six reference images (mood board in words):**
  1. Side-view cutaway of a snowbound village at dusk: amber windows behind blue ice, smoke frozen mid-curl.
  2. A snow fox kit crouched on a glassy ice lane, blue scarf trailing, star reflections under its paws.
  3. A curling quarter-pipe of blue ice catching an aurora, snow-motes suspended in the curve.
  4. A glass forest of frozen pines with a snow bunting mid-hop inside a clear ice block.
  5. An ancient ice hall with carved spiral runes; a translucent ghost elk walks a glowing lattice bridge.
  6. The Heart: a radiant crystal heart above a warm ember-lit giant sleeping beneath clear ice, sparks drifting up like snow.
- **Mood board palette mood:** deep winter blues and teals (`#0B1B2E`, `#12304D`, `#0F3340`, `#1B2A4A`, `#1A1633`) with ice cyan `#8CE7FF`, aurora mint `#7FFFE0`, warm hearth amber `#FFC857`, boost violet `#B388FF`, echo lavender-cyan `#9FE8FF`/`#B388FF`, and ember `#FFB347`.
- **Shape language:** rounded toy-like forms; circles and arcs for snow and paws; frost-crystal diamonds for ice, shards and rewards; carved hexagonal/arch/spiral runes for ancient devices; Nivo = rounded teardrop with a big brush tail; Frost Elk = long, gentle, branching antlers; Cinderhart = massive rounded mountain-bear shape with a glowing ember spine.
- **Material language:** clear blue ice with inner caustics + white frost rims; matte powder snow; dark slate rock with snow caps; glowing warm amber glass for hearths and runes; sharp-faceted violet crystal; translucent ghost-frost with dashed rim for echoes; carved blue-grey stone with thin gold seams for Rimewright ruins.
- **Lighting:** fixed top-left 45° key light for all 2.5D art (§3); warm amber in-world lights (hearths, lanterns) contrast with cool moonlight on ice; reward hits add saturated cyan → gold → aurora bursts (`reward-map.md` §1); no harsh glare or full-screen white flashes.
- **Scale and silhouette:** 96 px cells at 1080p; Nivo ≈ 1.7 cells tall (sheet frame 256×256 at 2× = 512×512 cells); every gameplay object reads as a silhouette at 96 px and is distinguishable by shape alone (grip = striped slab, slow = powder mound, boost = chevron crystal, curve = rounded ice quarter, rune = hexagon, plate = square-in-square, slab = spiral, fountain = arch with antlers/snowball/wing, bridge = lattice, door = arch with two pips, exit = eight-point crystal, shard = four-point star).
- **Camera relationship:** orthographic side view of a 24×11-cell stage (letterboxed 16:9–21:9); background layers painted from the same side eye-line with atmospheric perspective; foreground layer darker, low-contrast, ≤ 35 % opacity over the gameplay band.
- **How each chapter looks new (world progression):**

| Chapter | Region | Palette | Motifs | Present-state look |
|---|---|---|---|---|
| CH-01 The Silent Village | Hearthmere | dusk indigo `#12233F` + amber `#FFC857` + ice `#8CE7FF` | lantern-posts, frozen cottages, icicle eaves, gate arch, frozen smoke | Warm windows behind blue ice; snow-laden roofs |
| CH-02 The Slippery Forest | Slippery Forest | deep teal `#0F3340` + mint aurora `#7FFFE0` + snow `#EAF6FF` | glass pines, frozen brook/waterfall, round creatures in ice, bunting nests | Glassy pine trunks, frozen motion |
| CH-03 The Forgotten Motion | Rimewright Halls | slate blue `#1B2A4A` + gold seams `#FFD166` + frost violet `#B388FF` | spiral runes, carved arches, echo fountains, ghost elk, mural walls | Ancient halls humming with faint echo light |
| CH-04 The Last Slide | Heart of the Frost | midnight plum `#1A1633` + aurora `#8CEBFF`/`#FF9BD2` + ember `#FFB347` | crystal heart, star ceiling, sleeping Cinderhart embers, ice pillars | Fading seal light, embers under glass |

- **Restoration visible:** completing a stage adds its light to the Chapter Map path; chapter completion warms that region (windows glow, pines shimmer awake, murals light, heart blooms); both epilogues change the map background (Keep the Seal = warm winter village under aurora; Break the Seal = first spring sunrise over green valley).
- **Content to avoid / age appropriateness (13+, family-safe):** no gore, weapons, frightening monsters, horror faces, erotic content, real-world religious symbols, existing IP characters or logos, gambling/slot imagery, photorealism, harsh strobing, text baked into art except the logo lockup. The Cinderhart is gentle and warm, never menacing.
- **Accessibility of art:** surface classes and echo states never rely on colour alone (glyph + pattern + sound, §4); high-contrast mode adds white outlines; echo/ghost visuals are translucent dashed forms distinct from solid Nivo in still frames; reduced-motion settings freeze ambient loops.

## 2. 2.5D production rules for in-world art (in addition to the UI 2.5D look in `screens-and-ui.md` §4)

- **Gameplay plane:** all gameplay objects, Nivo, ghosts, trails and VFX are sprites on sorting layers around order 0; background layers at −30/−20/−10; foreground at +20.
- **Depth ordering / occlusion:** far < mid < near < gameplay < ghosts/VFX < foreground < HUD. Foreground never covers the bottom HUD row or the central 70 % of the gameplay plane at > 35 % opacity.
- **Lighting consistency:** 3D pre-render key light matches the fixed top-left 45°; warm/aurora accents are painted and real-time glow overlays additively; echo ghosts use a shader/tint treatment (teal-violet `#9FE8FF`/`#B388FF` 60 % alpha, dashed rim) on top of the same animation sheets — never a different silhouette.
- **Shadows:** baked contact shadows 12–24 px soft ellipses (`#050E1A` 35 %) ground every object; dynamic blob shadow under Nivo (1 pooled sprite); no real-time shadow maps.
- **Silhouette readability:** 3–4 px `#0B1B2E` outline on gameplay sprites; value separation: gameplay sprites 15–20 % lighter than mid-layer backgrounds; backgrounds kept low-contrast (≤ 35 % saturation).
- **Rotation / viewpoints:** only the side view; curved ice walls ship in four orientations; rotator beams rotate in-engine; no other viewpoint is shown.
- **Mixed 2D/3D:** none at runtime — everything is a pre-rendered sprite; parallax factors far 0.15 / mid 0.4 / near 0.8 / foreground 1.2 (`ASM`).

## 3. 2.5D look system (applied to every visual asset)

The game uses **2D art with a soft 3D look**. The mandatory rules of `modules/art-and-asset-pipeline.md` §3 are specified as follows and repeated in every generation prompt (`asset-engine.md` §0):

| Rule | Value |
|---|---|
| Faux lighting | Fixed light from **top-left at 45°**; every object draws a lit top-left edge highlight (`#FFFFFF` 22 %) and a shaded bottom-right edge (`#06111F` 45 %) |
| Bevels / extrusion | Buttons 10 px (primary), 8 px (secondary, icon); panels 8 px (E1), 12 px (E2/E3); tiles 6 px frost rim; bottom lip colour: primary `#E8A93A`, secondary `#2A6E93`, panels `#0C2138` |
| Layered depth | 3–4 layers per sprite: back shadow, body, highlight/inner detail, optional rim light; backgrounds 4 layers (far, mid, near, foreground) |
| Soft drop shadows | Offset bottom-right, blur 12–32 px, opacity 35–50 %, colour `#050E1A`; elevation E1 0/6/12, E2 0/12/24, E3 0/16/32 px |
| Gradients and gloss | 2–3 stop vertical/diagonal gradients on panels, buttons, ice and crystals; soft specular highlight; inner glow on interactive elements; flat fills only for tiny particles |
| Ink and outline | 4 px `#0B1B2E` rounded joins for UI; 3–4 px for world sprites; inner contour 2 px `#06111F` 30 % |
| Perspective cues | Cards/popups lean 3° top-face with 2–4 % squash; buttons tilt 3–6° on press; stage nodes are extruded tokens |
| Texture and material | 3 % grain on large panels; frost speckle on ice; powder dimples on snow; carved grooves on stone; faceted highlights on boost crystal |
| Parallax and atmosphere | 3 depth layers (far, mid, near) + separate foreground per chapter; parallax 0.15 / 0.4 / 0.8 / 1.2; each layer has an ambient loop (`ANM-AMB-001..016`) |
| Pressed / raised feel | Buttons raised by bevel height, move down by that exact height on press (`ANM-UI-012` 60 ms), spring back on release (`ANM-UI-013` 160 ms) |
| UI depth stack | Elevation E0–E3 defined in `screens-and-ui.md` §5.2; popups above panels; toasts highest |
| Consistency guard | Every visual prompt repeats the adjectives, light direction, outline px, palette hexes, shadow spec and 2.5D look sentence (`asset-engine.md` §0) |
| Accessibility guard | Depth effects comply with contrast, non-colour-signal, photosensitivity and reduced-motion rules (`accessibility-localization.md`); flat fallback offered for tilt/shadow motion |

## 4. Surface, echo and state identity kit (repeated in every gameplay-object prompt)

| Class / state | Default hex | Colour-blind-safe hex | Glyph | Pattern | Glow / rim |
|---|---|---|---|---|---|
| Slick Ice | `#BFE9FF` | `#D6EEFF` | ● circle | smooth gloss + thin white edge line | `#FFFFFF` 30 % rim |
| Slow Snow | `#E8EEF2` / shadow `#9AA7B5` | `#F0F0F0` | ▲ triangle | dotted powder grain | soft `#FFFFFF` 10 % |
| Grip / Stop Slab | `#2E7C99` | `#0072B2` | ■ square | diagonal tread stripes (snow-brick) | `#8CE7FF` rim |
| Boost Crystal | `#B388FF` | `#CC79A7` | ◆ diamond | chevron arrows `>>>` | `#E3D4FF` facets |
| Echo state | `#9FE8FF` + `#B388FF` 60 % alpha | `#CC79A7` dashed | ◈ nested diamond | dashed outline + scan rings | violet-cyan shimmer |
| Hazard (rock/snowbank) | `#6B7A8C` + snow cap `#F7FBFF` | `#4D4D4D` | ✕ cross | diagonal hatch band | none |
| Rune Switch | off `#7FA8C4` / on `#FFD166` | off `#B8C7D6` / on `#E69F00` | ⬢ hexagon | hex ring | amber glow when on |
| Pressure Plate | up `#7FA8C4` / pressed `#FFD166` | `#B8C7D6` / `#E69F00` | ▣ square-in-square | inner ring | holder glyph overlay |
| Memory Slab | idle `#6FA8DC` / recorded `#9FE8FF` / armed `#FFD166` | `#56B4E9` / `#9FE8FF` / `#E69F00` | ✺ spiral | concentric spiral | path ribbon when recorded |
| Echo Fountain | idle `#6FA8DC` / armed `#FFD166` | `#56B4E9` / `#E69F00` | arch + antlers / snowball / wing | arch with three dots | swirl when playing |
| Echo Bridge | solid `#9FE8FF` / inert `#3A5A78` dashed | `#56B4E9` / dashed | ◈ lattice | lattice weave | lattice glows while solid |
| Echo Door | closed `#4B7FA6` / open `#FFD166` | `#0072B2` / `#E69F00` | ◈ in arch | two socket pips | pips fill as held |
| Echo Shard | `#FFE29A` | `#F0E442` | ✦ four-point star | sparkle ring | warm gold bob |
| Exit Crystal | sealed `#7FA8C4` / open `#FFD166` | `#B8C7D6` / `#E69F00` | ✧ eight-point crystal | star flare | light pillar when open |
| Memory Slab / Rune / Door link | same glyph on linked rune and waterfall/rotator/door | — | link glyph | matching rim colour | thin linking shimmer |

Reward-hit colours are owned by `reward-map.md` §1 (not redefined here).

## 5. Asset contract and global import standards

Every production asset records: **Asset ID** (`AST-<AREA>-<NNN>`), **Name**, **Purpose** (screen/stage/mechanic), **Dimension** (2.5D for visual; N/A for fonts), **Representation / format** (rendered sprite / UI / VFX / background / illustration / store), **Size/resolution**, **Pivot/origin**, **Import settings** (PPU, filter, compression, atlas, mip maps, 9-slice), **Variants/states**, **Licence/source**, **Acceptance check**, **Generation prompt** (`asset-engine.md`). 2D fields: transparency, slicing/atlas, 9-slice border, sorting/depth, sheet layout. 3D runtime fields: `N/A — pre-rendered sprites; no runtime mesh/rig/LOD/collision`.

**Global import defaults (`ASM`):** sRGB; PPU 100 (1 cell = 96 px); filter Bilinear; mobile ASTC 6×6, desktop BC7; UI sprites no mipmaps; backgrounds mipmaps on; atlases: `UI` ≤ 2048² pad 4 px, `Icons` 1024², per-chapter `ENV` terrain atlas 1024², deco atlas 1024², `OBJ` 2048² per chapter, `CHAR` sheets at authored sizes, `VFX` 1024²; sprite meshes tight; pivots: world sprites bottom-centre unless noted (projectiles/ghosts centre), UI centre, 9-slice as listed.

**Naming convention:** `ui_<group>_<name>_<state>.png`, `env_c<C>_<layer>.png`, `env_c<C>_terrain.png`, `env_c<C>_deco.png`, `obj_<name>_<state>.png`, `vfx_<name>.png`, `char_<name>_<anim>.png` (sheets `ANM-CHAR-*`), `story_<name>.png`, `brand_<name>.png`, `store_<name>.png`.

**Source/licence:** every visual/audio asset is a generated original owned by the project unless stated; fonts are SIL OFL 1.1 (`AST-FONT-001/002`); licences recorded in `release-legal.md` §5.5. **Placeholder policy:** prototype grey-box sprites use `TEMP-ASSET-*` IDs (`test-notes.md` §5) and never ship; every `TEMP-ASSET` maps to a final `AST-*` ID.

## 6. Asset register

Legend: Rep — `UI` (interface sprite), `SPR` (rendered game sprite), `BG` (background layer illustration), `VFX` (effect sprite/sheet), `CHAR` (character sheet/illustration), `IL` (story illustration), `STORE`, `FONT`. All visual assets are **2.5D**; source = generated original (prompt in `asset-engine.md`) unless noted.

### 6.1 Branding and store (`AST-BRAND-*`, `AST-STORE-*`)

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Pivot / notes |
|---|---|---|---|---|---|---|
| `AST-BRAND-001` | App icon | UI | 1024×1024 | default | PNG opaque | Nivo sliding on a blue ice curve, amber scarf trail forming an echo ring; reads at 48 px |
| `AST-BRAND-002` | Logo lockup | UI | 1920×1080 canvas, art 1400×420 | default | PNG alpha | "ICE SLIDE CHALLENGE" + subtitle "THE FROZEN ECHO"; Fredoka-style lettering, ice-blue fill, amber underline; no other text in art |
| `AST-BRAND-003` | Splash / key art | IL | 1920×1080 | default | PNG | Nivo on the village gate ice curve facing the frozen valley and distant glowing Heart; aurora |
| `AST-BRAND-004` | Frozen Echo crest | UI | 512×512 | default | PNG alpha | Spiral rune ring with a leaping fox and three echo arcs; used in archive, epilogues, map crests |
| `AST-STORE-001` | Store icon | STORE | 512×512 | export of `AST-BRAND-001` | PNG opaque | Store listing icon |
| `AST-STORE-002` | Feature graphic | STORE | 1024×500 | default | PNG | Key art crop with logo |
| `AST-STORE-003` | Hero / cover art | STORE | 1920×1080 | default | PNG | Key art variant with title safe area |
| `AST-STORE-004` | Preview thumbnail | STORE | 1280×720 | default | PNG | Nivo + echo ghost + crystal heart composition |
| `AST-STORE-005`..`010` | Store screenshots (6) | STORE | device sizes | source-only | captured from release build | Real gameplay captures: 1 echo split (LVL-02-01), 2 boost/barrier (LVL-01-04), 3 avalanche timing (LVL-03-02), 4 echo bridge/elk (LVL-03-01), 5 two-echo door (LVL-03-04), 6 finale heart (LVL-04-06); no text baked in, captions in store listing |
| `AST-STORE-011` | Preview video | STORE | 1920×1080, 20 s | source-only | MP4 captured/edited | 15–30 s gameplay capture per storyboard in `release-legal.md` §3 |

### 6.2 Environment (`AST-ENV-*`, 24 assets)

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Notes |
|---|---|---|---|---|---|---|
| `AST-ENV-001` | CH-01 far layer | BG | 2304×1080 | default | PNG | Dusk sky, distant peaks, frozen river, aurora hint; parallax 0.15 |
| `AST-ENV-002` | CH-01 mid layer | BG | 2304×1080 | default | PNG | Hearthmere rooftops, chimneys with frozen smoke, lantern-posts; parallax 0.4 |
| `AST-ENV-003` | CH-01 near layer | BG | 2304×1080 | default | PNG | Frozen cottages, icicles, gate arch silhouette; parallax 0.8 |
| `AST-ENV-004` | CH-01 foreground | BG | 2304×1080 | default | PNG alpha | Snow-laden branch and drifting snowflakes corner frame; op ≤ 35 %; parallax 1.2 |
| `AST-ENV-005` | CH-02 far layer | BG | 2304×1080 | default | PNG | Teal night sky, mint aurora curtains, far glass pines |
| `AST-ENV-006` | CH-02 mid layer | BG | 2304×1080 | default | PNG | Glass pine forest, frozen brook ribbon |
| `AST-ENV-007` | CH-02 near layer | BG | 2304×1080 | default | PNG | Foreground-scale glass trunks, frozen creatures inside clear ice blocks |
| `AST-ENV-008` | CH-02 foreground | BG | 2304×1080 | default | PNG alpha | Pine branch, drifting motes, tiny bunting feathers |
| `AST-ENV-009` | CH-03 far layer | BG | 2304×1080 | default | PNG | Slate hall vaults, star-like rune lights |
| `AST-ENV-010` | CH-03 mid layer | BG | 2304×1080 | default | PNG | Carved arches, mural walls with Rimewright slides |
| `AST-ENV-011` | CH-03 near layer | BG | 2304×1080 | default | PNG | Echo fountains, stone pillars with gold seams |
| `AST-ENV-012` | CH-03 foreground | BG | 2304×1080 | default | PNG alpha | Carved pillar edge, drifting echo motes |
| `AST-ENV-013` | CH-04 far layer | BG | 2304×1080 | default | PNG | Midnight plum star ceiling, aurora ribbons |
| `AST-ENV-014` | CH-04 mid layer | BG | 2304×1080 | default | PNG | Ice pillars, crystal heart silhouette glow |
| `AST-ENV-015` | CH-04 near layer | BG | 2304×1080 | default | PNG | Sleeper's ember-lit glass floor hints, ancient rails |
| `AST-ENV-016` | CH-04 foreground | BG | 2304×1080 | default | PNG alpha | Floating crystal shard, drifting embers |
| `AST-ENV-017` | CH-01 terrain atlas | SPR | 1024×1024 | 96 px tiles: slick ice `i`, slow snow `s`, grip `g`, boost `b`/`B`, rock `#`/`r`, slopes `/` `\`, curve quarters `1`–`4`, edges | PNG alpha | Chapter-themed village ice; every surface carries §4 glyph + pattern |
| `AST-ENV-018` | CH-02 terrain atlas | SPR | 1024×1024 | same tile set | PNG alpha | Forest glass-pine ice theme |
| `AST-ENV-019` | CH-03 terrain atlas | SPR | 1024×1024 | same tile set | PNG alpha | Rimewright carved stone + rune-edge ice theme |
| `AST-ENV-020` | CH-04 terrain atlas | SPR | 1024×1024 | same tile set | PNG alpha | Heart crystal + ember-vein ice theme |
| `AST-ENV-021` | CH-01 deco atlas | SPR | 1024×1024 | lantern-post, frozen barrel, snow-cottage prop, icicle cluster, sleigh, frozen smoke curl, signpost, bunting | PNG alpha | Stage decor props |
| `AST-ENV-022` | CH-02 deco atlas | SPR | 1024×1024 | glass pine, frozen brook stone, ice-block creature A/B, bunting nest, fern, mushroom, log, snowball | PNG alpha | Stage decor props |
| `AST-ENV-023` | CH-03 deco atlas | SPR | 1024×1024 | rune pillar, mural slab, echo basin, ancient rail, gold-seam block, lamp, banner, carved owl mask | PNG alpha | Stage decor props |
| `AST-ENV-024` | CH-04 deco atlas | SPR | 1024×1024 | heart crystal shard, star lamp, ember vent, ice pillar, rune ring, rail block, crystal cluster, banner | PNG alpha | Stage decor props |

### 6.3 Characters (`AST-CHAR-*`, 10 assets) and character animation sheets (`ANM-CHAR-*`, 23 sheets — see `animation-audio.md` §2.4)

Character identity tokens (repeated in every character prompt): **Nivo** — small russet-and-cream snow fox, big fluffy tail with white tip, bright amber eyes, sky-blue knitted scarf `#5CC8FF` with a snowflake clasp, rounded teardrop silhouette. **Pip** — round white-and-grey snow bunting, orange beak and feet, tiny blue knit cap, scarf tail, speckled chest. **Ysol** — old grey-muzzled snow fox, berry-red shawl `#C2455A`, round brass spectacles, snowflakes in a braid, frozen mid-smile in clear blue ice. **Echo-Kael** — tall translucent polar-bear figure in carved ice-blue robes `#9FD8F5`, snow-owl mask pushed back, spiral Keeper ring, pale-gold seams `#FFD166`. **Cinderhart** — colossal rounded mountain-bear of warm grey stone `#7B7F8A` with glowing amber seams `#FFB347`, fern and ember patterns, gentle sleeping face. **Frost Elk** — long translucent antlered elk, ice-blue `#9FE8FF` with lavender rim, star-motes in antlers. **Ancient Courier** — small swift translucent arctic hare/owl hybrid with a lantern satchel, cyan-gold trail.

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Pivot / notes |
|---|---|---|---|---|---|---|
| `AST-CHAR-001` | Nivo pose sheet | CHAR | 2048×1024 | grip idle, aim, slide, airborne, land, celebrate, soft-sad, surprised, hint look | PNG alpha | Character reference + static pose source; sheets in `ANM-CHAR-001..011` |
| `AST-CHAR-002` | Pip pose sheet | CHAR | 1024×512 | perch, fly, cheer, worried | PNG alpha | Sheets `ANM-CHAR-012..014` |
| `AST-CHAR-003` | Ysol frozen portrait | CHAR | 1024×1024 | frozen shimmer | PNG alpha | Story beats; sheet `ANM-CHAR-015` |
| `AST-CHAR-004` | Echo-Kael pose sheet | CHAR | 1024×1024 | float, point, bow | PNG alpha | Sheets `ANM-CHAR-016/017` |
| `AST-CHAR-005` | Cinderhart sheet | CHAR | 2048×1024 | sleeping, waking eye | PNG alpha | Sheets `ANM-CHAR-018/019` |
| `AST-CHAR-006` | Frost Elk echo sheet | CHAR | 2048×512 | walk | PNG alpha | Sheet `ANM-CHAR-020` |
| `AST-CHAR-007` | Frozen villagers tableau A | CHAR | 1024×1024 | frozen shimmer | PNG alpha | Hearthmere tableau (adult fox + kit in ice) |
| `AST-CHAR-008` | Frozen villagers tableau B | CHAR | 1024×1024 | frozen shimmer | PNG alpha | Hearthmere tableau (elder + lantern in ice) |
| `AST-CHAR-009` | Frozen forest creatures tableau | CHAR | 1024×1024 | frozen shimmer | PNG alpha | Snow hare + lynx mid-hop inside glass ice |
| `AST-CHAR-010` | Ancient Courier echo sheet | CHAR | 1024×512 | glide | PNG alpha | Sheet `ANM-CHAR-021` |

### 6.4 Gameplay objects (`AST-OBJ-*`, 38 asset IDs; states ship as separate files where noted)

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Notes |
|---|---|---|---|---|---|---|
| `AST-OBJ-001` | Grip Slab tile | SPR | 96×96 (2× 192) | default | PNG alpha | ■ glyph, striped tread, teal `#2E7C99` |
| `AST-OBJ-002` | Slow Snow tile | SPR | 96×96 | default + overlay | PNG alpha | ▲ glyph, powder mound `#E8EEF2` |
| `AST-OBJ-003` | Boost Crystal tile | SPR | 96×96 | right (`b`), left (`B`) | PNG alpha | ◆ glyph, chevrons `#B388FF` |
| `AST-OBJ-004` | Ice Barrier intact | SPR | 96×96 | intact | PNG alpha | cracked-diamond pattern, blue ice |
| `AST-OBJ-005` | Ice Barrier broken | SPR | 96×96 | broken shards | PNG alpha | shard pile on floor |
| `AST-OBJ-006` | Curved Ice Wall atlas | SPR | 384×384 (4× 96 px cells) | `NE`, `NW`, `SE`, `SW` | PNG alpha | quarter-disc of blue ice with frost rim |
| `AST-OBJ-007` | Ice Block tile | SPR | 96×96 | default | PNG alpha | solid ice block, slick top |
| `AST-OBJ-008` | Rock / Snowbank tile | SPR | 96×96 | default + snow cap | PNG alpha | ✕ hatch band, slate rock `#6B7A8C` |
| `AST-OBJ-009` | Rune Switch off | SPR | 96×96 | off | PNG alpha | ⬢ hexagon `#7FA8C4` |
| `AST-OBJ-010` | Rune Switch on | SPR | 96×96 | on | PNG alpha | ⬢ amber glow `#FFD166` |
| `AST-OBJ-011` | Pressure Plate up | SPR | 96×48 | up | PNG alpha | ▣ `#7FA8C4` |
| `AST-OBJ-012` | Pressure Plate pressed | SPR | 96×48 | pressed | PNG alpha | ▣ sunk, amber `#FFD166`, holder glyph slot |
| `AST-OBJ-013` | Memory Slab idle | SPR | 96×32 | idle | PNG alpha | ✺ spiral `#6FA8DC` |
| `AST-OBJ-014` | Memory Slab armed | SPR | 96×32 | recorded glow, armed glow (2 overlays) | PNG alpha | ✺ `#9FE8FF` / `#FFD166` |
| `AST-OBJ-015` | Echo Fountain — Frost Elk idle | SPR | 96×96 | idle | PNG alpha | arch + antlers `#6FA8DC` |
| `AST-OBJ-016` | Echo Fountain — Frost Elk active | SPR | 96×96 | active | PNG alpha | arch + antlers glowing `#FFD166` |
| `AST-OBJ-017` | Echo Fountain — Avalanche idle | SPR | 96×96 | idle | PNG alpha | arch + snowball `#6FA8DC` |
| `AST-OBJ-018` | Echo Fountain — Avalanche active | SPR | 96×96 | active | PNG alpha | arch + snowball glowing `#FFD166` |
| `AST-OBJ-019` | Echo Fountain — Courier idle | SPR | 96×96 | idle | PNG alpha | arch + wing `#6FA8DC` |
| `AST-OBJ-020` | Echo Fountain — Courier active | SPR | 96×96 | active | PNG alpha | arch + wing glowing `#FFD166` |
| `AST-OBJ-021` | Echo Bridge solid | SPR | 288×32 (3-tile, 9-slice 32 px ends) | solid | PNG alpha | ◈ lattice glowing `#9FE8FF` |
| `AST-OBJ-022` | Echo Bridge inert | SPR | 288×32 | dashed ghost lattice | PNG alpha 40 % | inactive outline `#3A5A78` |
| `AST-OBJ-023` | Echo Door closed | SPR | 96×192 | closed | PNG alpha | arch gate `#4B7FA6`, 2 socket pips |
| `AST-OBJ-024` | Echo Door open | SPR | 96×192 | open | PNG alpha | gate opened, amber glow `#FFD166` |
| `AST-OBJ-025` | Moving Ice Block | SPR | 96×96 | default + rail overlay | PNG alpha | ice block on carved rail |
| `AST-OBJ-026` | Rotating Ice Platform | SPR | 288×96 | beam 224×20 + pivot 48×48 | PNG alpha | carved ice beam with pivot rune |
| `AST-OBJ-027` | Frozen Waterfall frozen | SPR | 96×192 | frozen | PNG alpha | vertical ice pillar with falling-water texture frozen still |
| `AST-OBJ-028` | Frozen Waterfall melted | SPR | 96×192 | melted mist | PNG alpha 50 % | soft mist column |
| `AST-OBJ-029` | Collapsing Bridge intact | SPR | 96×32 (9-slice horizontal) | intact | PNG alpha | rope-ice bridge planks, crackable look |
| `AST-OBJ-030` | Collapsing Bridge cracking | SPR | 96×32 | cracking | PNG alpha + cracks overlay | cracks + falling powder |
| `AST-OBJ-031` | Collapsing Bridge fallen | SPR | 96×32 | fallen remnants | PNG alpha 60 % | broken ends hanging |
| `AST-OBJ-032` | Exit Crystal sealed | SPR | 96×96 | sealed | PNG alpha | ✧ `#7FA8C4` on pedestal |
| `AST-OBJ-033` | Exit Crystal open | SPR | 96×96 | open | PNG alpha | ✧ `#FFD166` radiant |
| `AST-OBJ-034` | Echo Shard idle | SPR | 64×64 | idle | PNG alpha | ✦ `#FFE29A` |
| `AST-OBJ-035` | Echo Shard collected | SPR | 64×64 | collected sparkle ring | PNG alpha | used by `ANM-OBJ-021` |
| `AST-OBJ-036` | Avalanche echo boulder | SPR | 256×256 | default (single sprite; rotation animated in engine) | PNG alpha | snow boulder with echo rim `#9FE8FF` |
| `AST-OBJ-037` | Last-Grip Marker | SPR | 64×96 | default | PNG alpha | small ice pin flag with ■ glyph |
| `AST-OBJ-038` | Aim arrow (world-space) | SPR | 128×64 | default | PNG alpha | arrow head used with `AST-UI-033` reticle |

### 6.5 VFX (`AST-VFX-*`, 18 assets)

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Notes |
|---|---|---|---|---|---|---|
| `AST-VFX-001` | Launch snow puff | VFX | 256×256 | 6-frame sheet 1×6 | PNG alpha | soft powder puff |
| `AST-VFX-002` | Speed trail | VFX | 512×128 | streak | PNG alpha | gradient streak, tinted by speed |
| `AST-VFX-003` | Grip landing ring | VFX | 256×256 | ring | PNG alpha | aqua ring with ■ ticks |
| `AST-VFX-004` | Ice shatter burst | VFX | 512×512 | 6-frame sheet | PNG alpha | crystal shards |
| `AST-VFX-005` | Rune activation flash | VFX | 256×256 | hex ring | PNG alpha | ⬢ ring flash |
| `AST-VFX-006` | Echo capture ripple | VFX | 512×256 | ripple | PNG alpha | teal-violet concentric waves |
| `AST-VFX-007` | Echo ghost aura | VFX | 256×256 | 6-frame flipbook 1×6 | PNG alpha | dashed aura + scan rings |
| `AST-VFX-008` | Echo bridge solidify | VFX | 288×64 | lattice flash | PNG alpha | glowing ◈ lattice sweep |
| `AST-VFX-009` | Echo door beam | VFX | 128×256 | beam | PNG alpha | amber-cyan light seam |
| `AST-VFX-010` | Shard collect sparkle | VFX | 128×128 | 4-frame sheet | PNG alpha | ✦ star burst |
| `AST-VFX-011` | Safe-return snow puff | VFX | 256×256 | 6-frame sheet | PNG alpha | larger soft puff with fox-ear swirl |
| `AST-VFX-012` | Combo 1 snow-motes | VFX | 128×128 | 4-frame sheet | PNG alpha | 6 aqua motes `#7FDBFF` |
| `AST-VFX-013` | Combo 2 ice sparks | VFX | 128×128 | 4-frame sheet | PNG alpha | 10 sparks + ring `#4FD1FF` |
| `AST-VFX-014` | Combo 3 star-shards | VFX | 192×192 | 6-frame sheet | PNG alpha | 16 star-shards `#5FE3FF`/`#FFD166` |
| `AST-VFX-015` | Combo 4 crystal burst | VFX | 256×256 | 6-frame sheet | PNG alpha | 24 crystal shards `#FFE29A` |
| `AST-VFX-016` | Combo 5 confetti snow | VFX | 512×512 | 8-frame sheet | PNG alpha | 40 confetti-snowflakes `#FFC857`/`#8CEBFF` |
| `AST-VFX-017` | Combo 6 aurora ribbons | VFX | 1024×512 | 8-frame sheet | PNG alpha | 60 ribbon arcs `#FFC857`/`#FF9BD2` |
| `AST-VFX-018` | Exit crystal flare | VFX | 512×512 | 6-frame sheet | PNG alpha | ✧ light pillar + ring |

### 6.6 Story illustrations (`AST-STORY-*`, 10 assets)

| Asset ID | Name | Rep | Size (px) | States / variants | Format | Notes |
|---|---|---|---|---|---|---|
| `AST-STORY-001` | Chapter card — The Silent Village | IL | 1280×720 | default | PNG | Hearthmere frozen at dusk; warm windows under ice |
| `AST-STORY-002` | Chapter card — The Slippery Forest | IL | 1280×720 | default | PNG | Glass pines, bunting mid-hop in ice, aurora |
| `AST-STORY-003` | Chapter card — The Forgotten Motion | IL | 1280×720 | default | PNG | Rimewright hall, murals of sliding figures, echo elk |
| `AST-STORY-004` | Chapter card — The Last Slide | IL | 1280×720 | default | PNG | Crystal Heart above the sleeping Cinderhart |
| `AST-STORY-005` | Archive card — Hearthmere asleep | IL | 1280×720 | default | PNG | Close view of Ysol and villagers frozen mid-smile |
| `AST-STORY-006` | Archive card — Pip and the glass watcher | IL | 1280×720 | default | PNG | Pip flying beside the giant frozen glass creature |
| `AST-STORY-007` | Archive card — The Rimewrights' song | IL | 1280×720 | default | PNG | Rimewrights sliding routes that glow in a great spiral |
| `AST-STORY-008` | Archive card — The Cinderhart beneath | IL | 1280×720 | default | PNG | Nivo looking down through crystal floor at the sleeping giant |
| `AST-STORY-009` | Epilogue card — Keep the Seal | IL | 1280×720 | default | PNG | Hearthmere windows glowing in a sheltered fold; Nivo running the glowing routes under aurora |
| `AST-STORY-010` | Epilogue card — Break the Seal | IL | 1280×720 | default | PNG | First spring sunrise; Nivo on the Cinderhart's warm shoulder; green valley below |

### 6.7 Fonts (source-only)

| Asset ID | Name | Type | Source / licence | Target spec | Where used |
|---|---|---|---|---|---|
| `AST-FONT-001` | Fredoka | Font (Display) | SIL OFL 1.1 (`LIC-001`); verify licence file at download | SemiBold 600 / Medium 500, Latin-ext glyphs | Titles, buttons, numbers, chapter cards |
| `AST-FONT-002` | Nunito Sans | Font (Body) | SIL OFL 1.1 (`LIC-002`); verify licence file at download | Regular 400 / SemiBold 600, Latin-ext glyphs | Body, captions, hints, dialogue |

UI assets `AST-UI-001..040` are inventoried in `screens-and-ui.md` §9 (40 assets). Animation sheets/IDs (`ANM-*`) and audio (`SFX-*`, `MUS-*`, `HAP-*`) are owned by `animation-audio.md`.

**Asset totals (this register):** BRAND 4 + STORE 4 (+6 screenshots +1 video source-only) + ENV 24 + CHAR 10 + OBJ 38 + VFX 18 + STORY 10 + UI 40 + FONT 2 = **150 asset IDs** (148 generated outputs + 2 source-only fonts) plus 23 generated character animation sheets (`ANM-CHAR-001..023`), 95 SFX variant files, 14 music tracks/layers → **280 generated outputs** (see `asset-engine.md` coverage audit).

## 7. Budgets and production workflow

- **Asset budget summary (ASM):** 148 generated visual files + 23 character sheets + 95 SFX files + 14 music files; source-only: 2 fonts, 6 screenshots, 1 preview video, 108 procedural animations.
- **Production workflow:** search/reuse first (Gate 2 found no reusable art → all NEW, `ASSETS-01`); generate in batches (`asset-engine.md`); check licence/source; validate silhouette, palette, lighting and naming against §3–§4; import and inspect in the target camera at 96 px cell size; review against acceptance checks; reject/fix log in the asset tracker; replace every `TEMP-ASSET` before release.
- **Compression / memory targets (ASM):** UI + icons ≤ 12 MB compressed texture memory; per-chapter ENV atlases ≤ 16 MB; character sheets ≤ 24 MB; VFX ≤ 6 MB; total texture memory ≤ 96 MB on the low-end device (`technical-plan.md` §5).
- **Placeholder mapping (`TEMP-ASSET`):** see `test-notes.md` §5 (grey box tiles `TEMP-ASSET-001..008`, placeholder Nivo square `TEMP-ASSET-009`, placeholder UI text buttons `TEMP-ASSET-010..020`).

## 8. Acceptance criteria

- [x] Art direction (pillars, references, shape/lighting rules) is defined (§1).
- [x] Every asset has the full contract fields and an acceptance check (§5–§6; prompts in `asset-engine.md`).
- [x] 3D assets include mesh/rig/LOD/collision fields — `N/A at runtime` (pre-rendered sprites, stated in header); 2D assets include pivots, slicing/atlas and import settings (§5–§6).
- [x] 2.5D look rules are fully specified (§3) and applied to all visual assets; every chapter has far/mid/near + foreground layers (§6.2).
- [x] Naming, atlas, compression and import standards are specified (§5).
- [x] Every asset was checked for reuse before generation (Gate 2 `reuse-register.csv`: `ASSETS-01` NEW — no art/audio assets exist in project or org).
- [x] Every `TEMP-ASSET` has a replacement plan (`test-notes.md` §5) and none ship in release.
- [x] Visual reward colours reference `reward-map.md` §1 (not redefined).
