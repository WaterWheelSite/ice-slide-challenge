# Narrative and World — Ice Slide Challenge — The Frozen Echo

Owner module: `modules/narrative-and-world.md`. Story text uses localization keys (`STR-STB-NNN`, `STR-CH-NN`); all strings live in string tables, never baked into images (except the logo lockup). Mechanics terms are owned by `mechanics.md`; stage mapping by `levels.md`.

## 1. Premise, role and world rules

- **Premise:** In the forgotten Arctic kingdom of **Hearthmere**, a young snow fox named **Nivo** lives in a warm mountain village that glows with hearth-lights. One night a **frozen wave** sweeps down from the peaks: it freezes the village and traps everyone inside towering ice formations — but it leaves the old mountain routes intact, and it wakes a strange gift in Nivo: he cannot stop on the magical ice, and the ice remembers every movement that crosses it.
- **Player role:** Nivo — a young snow fox who becomes the first new **Keeper** in an age.
- **Tone:** warm, hopeful, wintry wonder with a quiet mystery under it; no villains who are cruel, no gore, no horror; the buried creature is a force of nature, not a monster.
- **Core world rules (fiction matches mechanics):**
  1. **The ice remembers.** Special ancient ice surfaces (Memory Slabs, Echo Fountains) replay past movement as ghostly echoes: Nivo's own recent slide, an ancient Frost Elk, a frozen avalanche, a Rimewright courier. Echoes can press plates and trigger runes, but they cannot touch or carry Nivo.
  2. **Nothing stops on its own.** On the eternal ice, movement continues until something in the world stops it (a grip slab, a snowbank, a fall). The Keeper's art is to speak to the world in momentum — *the ice listens to where you mean to go*.
  3. **The frozen world is a mechanism.** The Rimewrights, an ancient civilization of slide-builders, froze the kingdom to **seal the Cinderhart** — a colossal ember-hearted creature sleeping beneath the mountains whose waking would melt the eternal ice. The Keeper's routes keep the seal alive by replaying movement across it.
  4. **The seal is weakening.** The frozen wave that hit Hearthmere was the seal's last strong winter pulse, reaching out for a new Keeper. It sheltered the village in ice (they are sleeping, not dead — "frozen ones dream slow, warm dreams").
- **How the world visibly changes:** the Chapter Map warms chapter by chapter (Hearthmere's windows glow again after Chapter 1; the Slippery Forest's frozen creatures shimmer awake after Chapter 2; Rimewright murals light up after Chapter 3); each recovered memory restores colour to the map; both epilogues change the entire Chapter Map background.

## 2. Cast

| Character ID | Name | Role / function | Want / flaw / change | Personality | Visual description | Signature behaviour | Signature sound |
|---|---|---|---|---|---|---|---|
| `CHAR-01` | Nivo | Protagonist, young snow fox, new Keeper | Wants to free his village and wake his family; flaw: launches before he looks, trusting luck; change: learns to plan where he will land and to listen to the ice | Bright, curious, brave, a little impatient; playful yips | Small russet-and-cream snow fox, big fluffy tail with a white tip, bright amber eyes, sky-blue woven scarf with a snowflake clasp, tiny paws that glow when aiming | Leans forward before a launch; tail steadies him on a landing; looks up at echoes with wide eyes | `SFX-CHAR-001..011` (chirps, whoosh, yips; no words) |
| `CHAR-02` | Pip | Snow bunting companion, freed from the ice in Chapter 2 | Wants to see the sun again and keep Nivo company; flaw: nosy and easily distracted by shiny shards (explains the optional Echo Shards); change: from nervous chatterbox to brave scout who shows the way | Cheerful, chatty, a little cheeky; speaks in chirps and trills (non-verbal) | Round little white-and-grey snow bunting, orange beak and feet, tiny blue knit cap, scarf tail; small enough to perch on Nivo's head | Perches on Nivo's ear; puffs into a round ball when cold; points with a wing at hints | `SFX-CHAR-012..014` (chirps, trill, wing flutter) |
| `CHAR-03` | Ysol | Nivo's grandmother, Hearthmere's storyteller; frozen inside an ice formation in the village | Wants Nivo safe; flaw: hid the old Keeper stories to keep him from the mountain; change: trusts him with the truth and lets him choose | Warm, dry-humoured, steady | Old grey-muzzled snow fox with a berry-red knitted shawl, round spectacles, snowflakes caught in her braid; frozen mid-smile inside clear blue ice with hearth-light trapped around her | Frozen in a gentle wave-shaped ice formation; her voice comes as a warm hum through the ice | `SFX-CHAR-015` (warm non-verbal hum) |
| `CHAR-04` | Echo-Kael | Echo of Kael, the last Keeper of the Rimewrights; an authored ancient echo in the Rimewright halls and the Frozen Heart | Wants someone to finish the Keeper's promise; flaw: bound to the old rule "the ice must hold"; change: accepts that Nivo may choose differently | Solemn, kind, weary, a little poetic | Tall translucent polar-bear-like figure in carved ice-blue robes with a spiral Keeper's ring, snow-owl mask pushed back on the head, glowing pale-gold seams | Floats slightly above the floor; traces routes in the air that glow then fade; bows with a hand on the chest | `SFX-CHAR-016` (low harmonic echo tone) |
| `CHAR-05` | The Cinderhart | The buried creature: a colossal ember-backed beast sleeping beneath the Frozen Heart | Wants to wake and wander again; flaw: its waking is thaw itself — it cannot wake without melting the seal; change: not a villain — its nature is renewal as much as warmth | Gentle, ancient, unknowable; in sleep it hums like a warm hearth | Vast sloth-bear-like shape of warm grey stone with glowing amber seams across its back, fern and ember patterns like a living mountain; seen sleeping beneath a crystal floor in Chapter 4 | Slow breathing; embers drift upward from its seams; opens one amber eye | `SFX-CHAR-017` (deep warm rumble/breath) |

**Cast note:** Echo-Kael is an echo (a recorded movement/voice of a dead Keeper), not a ghost story — he is warm and helpful. The Cinderhart is never shown as hostile.

## 3. Story arc

| Story ID | Beat | Chapter / stage range | What changes in the game world | Emotional purpose |
|---|---|---|---|---|
| `STB-001` | Hook — the frozen wave | CH-01 opening | Hearthmere frozen mid-evening; paths glitter; Nivo wakes sliding | Wonder + urgency |
| `STB-002`..`STB-007` | Rising action — the Silent Village | LVL-01-01..01-06 | Hearthmere's gate opens; the route to the Slippery Forest glows | Competence, warmth |
| `STB-008` | Chapter 1 close — Ysol's hum | After LVL-01-06 | Ysol's frozen formation glows; the old route to the forest wakes | Mystery planted |
| `STB-009` | Chapter 2 opening — the Slippery Forest | CH-02 opening | Forest of glass-pines and frozen creatures in ice | Awe |
| `STB-010`..`STB-015` | Rising action — echoes and the watcher | LVL-02-01..02-06 | The ice begins to remember Nivo; Pip is freed; creatures shimmer | Discovery; relatedness |
| `STB-016` | Chapter 2 close — the watcher's trail | After LVL-02-06 | A trail of ancient footprints glows toward the Rimewright halls | Anticipation |
| `STB-017` | Chapter 3 opening — the Forgotten Motion | CH-03 opening | Ancient halls; murals of the Rimewrights and their slides | Awe; history |
| `STB-018`..`STB-023` | Rising action — ancient echoes and the seal | LVL-03-01..03-06 | Frost Elk, avalanche and courier echoes wake; two-echo doors open | Mastery, deepening mystery |
| `STB-024` | Midpoint/Chapter 3 close — Kael's echo | After LVL-03-06 | Kael's echo reveals the seal and the Cinderhart; the hall opens to the Heart | Reframe: "the ice is a promise, not a curse" |
| `STB-025` | Chapter 4 opening — the Last Slide | CH-04 opening | The Heart of the frozen kingdom; the seal's light is fading | Urgency, awe |
| `STB-026`..`STB-031` | Rising action — the Heart | LVL-04-01..04-06 | Kael teaches the final routes; the Cinderhart's breathing warms the floor | Tension, tenderness |
| `STB-032` | Climax — the Keeper's question | After LVL-04-06 (pre-decision) | The Frozen Heart opens; two routes glow: hold or thaw | Autonomy; weight of choice |
| `STB-033` | Epilogue — Keep the Seal | Final choice A | Hearthmere thaws in a sheltered pocket; the world stays winter; Nivo becomes Keeper | Peace, sacrifice, warmth |
| `STB-034` | Epilogue — Break the Seal | Final choice B | The eternal ice becomes the First Spring; the Cinderhart wakes gently beside Nivo | Hope, renewal, uncertainty |
| `STB-035` | Credits coda — the ice remembers | Credits / post-game | Free-roam map (post-game) shows all stages replayable and both epilogue cards in the Archive | Closure |

## 4. Story delivery table

All beats are skippable (`Yes`), ≤ 2 short lines, and displayed on `SCR-PLAY-03` (Story Beat Overlay) or `SCR-PLAY-07` (chapter/epilogue card) or `SCR-PLAY-06` (final decision). Strings are keys `STR-<id>`. Story beats are placed after the stage they close, paired with the difficulty of that stage (light beats after relief stages, triumphant beats after chapter finales).

| Story beat ID | Screen / stage | Character / line (exact text; two short lines max) | Skippable? | Emotional purpose | Difficulty pairing |
|---|---|---|---|---|---|
| `STB-001` | CH-01 opening (`SCR-PLAY-01` / `SCR-PLAY-07`) | Narrator: "That night the mountains exhaled a wave of glass." / Nivo: "Hearthmere… everyone's asleep inside the ice!" | Yes | Hook, urgency | Pre-stage 01-01 |
| `STB-002` | LVL-01-01 complete | Pip: "You slid! On purpose? Mostly?" / Nivo: "Mostly. The ice remembered my feet." | Yes | Humour, confidence | Tutorial |
| `STB-003` | LVL-01-02 complete | Nivo: "Snow's like a soft blanket — it slowed me right down." / Ysol (hum): "Oh, little spark. You always did land late." | Yes | Warmth | Easy |
| `STB-004` | LVL-01-03 complete | Nivo: "Curved walls turn me without costing speed." / Pip: "So the lanes were *built* for sliding!" | Yes | Curiosity | Easy |
| `STB-005` | LVL-01-04 complete | Nivo: "Crystal ice makes me fast enough to crack the thin walls." / Pip: "Ooh, shiny shards! Can we keep them?" | Yes | Playfulness | Medium |
| `STB-006` | LVL-01-05 complete | Ysol (hum): "Follow the lantern-posts, Nivo. The village gate remembers the old road." | Yes | Calm, direction | Relief |
| `STB-007` | LVL-01-06 complete | Nivo: "The gate's open — but why did the wave leave the road for me?" | Yes | Mystery | Hard finale |
| `STB-008` | CH-01 closing (`SCR-PLAY-07`) | Ysol (hum): "You are not the first to slide these paths, little spark." / Narrator: "Beyond the gate, the lantern-posts lit the way into the Slippery Forest." | Yes | Mystery planted; chapter closure | After 01-06 |
| `STB-009` | CH-02 opening | Narrator: "The Slippery Forest hung in glass, every creature frozen mid-hop." / Nivo: "Hold on. I hear something under the ice." | Yes | Awe | Pre-stage 02-01 |
| `STB-010` | LVL-02-01 complete | Nivo: "The slab replayed my slide — like a ghost of me!" / Pip: "A helpful ghost! It held the plate for you." | Yes | Twist comprehension | Tutorial echo |
| `STB-011` | LVL-02-02 complete | Nivo: "My echo hit the far rune while I took the low road." / Pip: "Two of you is better than one of you!" | Yes | Mastery | Easy |
| `STB-012` | LVL-02-03 complete | Nivo: "One rune melts the frozen brook. The forest is waking up." / Narrator: "A small snow bunting shook the frost from her wings." | Yes | Causality, relatedness | Medium |
| `STB-013` | LVL-02-04 complete | Pip: "The turning pines changed the ramp angle for you!" / Nivo: "Everything here is a slide waiting to happen." | Yes | Wonder | Medium |
| `STB-014` | LVL-02-05 complete | Nivo: "The drifting ice carried me without a single push." / Pip: "Race you to the next ridge — oh, wait, you can't stop. Right." | Yes | Humour, relief | Relief |
| `STB-015` | LVL-02-06 complete | Nivo: "Someone huge was frozen here… a watcher made of glass and snow." / Pip: "Look! Footprints older than the trees." | Yes | Mystery | Hard finale |
| `STB-016` | CH-02 closing | Pip: "Those prints are heading to the old halls under the mountain." / Nivo: "Then that's where the answer is." | Yes | Anticipation; chapter closure | After 02-06 |
| `STB-017` | CH-03 opening | Narrator: "The Halls of the Rimewrights hummed with frozen movement." / Nivo: "People lived here. They built all of this to slide." | Yes | Awe, history | Pre-stage 03-01 |
| `STB-018` | LVL-03-01 complete | Nivo: "The elk's echo made a bridge out of light!" / Pip: "A hidden pathway — it was only waiting for someone to walk it." | Yes | Discovery | Tutorial ancient echo |
| `STB-019` | LVL-03-02 complete | Nivo: "The avalanche echo was a warning — it shows when the pass is safe." / Pip: "Timing is a kind of sliding too." | Yes | Tension relief | Medium |
| `STB-020` | LVL-03-03 complete | Nivo: "The courier's echo rang the runes like a bell." / Pip: "And the door sang open!" | Yes | Delight | Medium |
| `STB-021` | LVL-03-04 complete | Nivo: "Two echoes, two sockets — the door needed both of them." / Pip: "Teamwork! Even if one of them is you." | Yes | Mastery | Relax |
| `STB-022` | LVL-03-05 complete | Nivo: "The bridge fell behind me, just like it was made to." / Narrator: "The old halls warmed with the memory of footsteps." | Yes | Tension, awe | Hard |
| `STB-023` | LVL-03-06 complete | Echo-Kael: "You slide the old routes well, little Keeper." / Nivo: "You're… an echo? Who are you?" | Yes | Mystery peak | Hard finale |
| `STB-024` | CH-03 closing | Echo-Kael: "We froze the world to keep the Cinderhart asleep." / Echo-Kael: "But the seal is fading. Come to the Heart, and see." | Yes | Midpoint reveal; chapter closure | After 03-06 |
| `STB-025` | CH-04 opening | Narrator: "The Frozen Heart glowed beneath a ceiling of stars." / Nivo: "The seal was never a prison for people. It was a promise." | Yes | Awe, empathy | Pre-stage 04-01 |
| `STB-026` | LVL-04-01 complete | Echo-Kael: "Every Keeper adds a route to the Heartroad." / Nivo: "Then I'll add mine." | Yes | Purpose | Medium |
| `STB-027` | LVL-04-02 complete | Echo-Kael: "The ice remembers every slide you've made." / Nivo: "Even the ones I got wrong?" / Echo-Kael: "Especially those." | Yes | Warmth, growth | Hard |
| `STB-028` | LVL-04-03 complete | Nivo: "The snow wave's echo is the seal's own breath." / Pip: "It's not chasing us. It's holding the mountain together!" | Yes | Reframe | Hard |
| `STB-029` | LVL-04-04 complete | Ysol (hum): "Whatever you choose, little spark, choose it with your eyes open." | Yes | Calm, love | Relax |
| `STB-030` | LVL-04-05 complete | Nivo: "Beneath the ice… it's breathing. It looks so tired." / Echo-Kael: "It has been dreaming for a hundred ages." | Yes | Tenderness, awe | Expert |
| `STB-031` | LVL-04-06 complete | The Cinderhart: (a warm rumble) / Nivo: "I can hear it. I know what it wants." | Yes | Climax | Expert finale |
| `STB-032` | Pre-decision (`SCR-PLAY-06`, via `SCR-PLAY-07`) | Echo-Kael: "Hold the seal, and the world stays as it is. Break it, and the spring returns — with him awake." / Nivo: "Which world do I leave behind?" | Yes (choosing is not skippable; the question stays) | Autonomy, weight | After 04-06 |
| `STB-033` | Epilogue A (Keep the Seal) | Narrator: "Nivo added his echo to the Heart. Hearthmere thawed in a sheltered fold of the mountain, and the village woke to warm windows." / Narrator: "The world stayed winter-still — and safe. Every season after, a small fox slid the old routes, remembered by the ice." | Yes | Peace, sacrifice, warmth | Finale |
| `STB-034` | Epilogue B (Break the Seal) | Narrator: "Nivo's echo rang through the Heart until the seal sang open. The eternal ice became the First Spring." / Narrator: "The Cinderhart woke beside him, warm as a hearth — and the world began again." | Yes | Hope, renewal | Finale |
| `STB-035` | Credits / post-game card | Narrator: "In a world where nothing stops moving, every slide leaves a memory." / Narrator: "The ice remembers." | Yes | Closure | Post-game |

**Final decision (`SCR-PLAY-06`) — DEC-012:** two equally weighted choices, no timer, confirm step, both hopeful:
- **A — Keep the Seal ("Hold the Winter"):** renew the seal; Hearthmere is gently thawed in a sheltered pocket while the eternal ice stays; Nivo becomes the new Keeper; world stays winter; the frozen creatures stay dreaming.
- **B — Break the Seal ("Let the Spring Return"):** melt the eternal ice; the Cinderhart wakes gently; the world becomes the First Spring; the old frozen world ends and the new one begins.
- Text: title "The Keeper's Choice"; option A label "Keep the Seal"; option B label "Break the Seal"; buttons "Not yet" (defer, nothing lost) and "Confirm choice" with a confirm dialog `SCR-SYS-05`. The choice is locked in save `save.final_choice` (`A`/`B`); the other epilogue is never framed as lost content; the Archive shows both cards once the game is finished, with the chosen one marked "Your ending".

## 5. Mystery boxes

| Chapter | Mystery question | Planted at | Recalled at | Answered at |
|---|---|---|---|---|
| CH-01 The Silent Village | Why did the frozen wave leave the mountain road intact and freeze only the village? | STB-001, STB-005, STB-007 | STB-008 | STB-024 (the wave was the seal's last pulse, calling a new Keeper) |
| CH-02 The Slippery Forest | Who slid these forest routes before Nivo, and who is the glass watcher? | STB-010, STB-013, STB-015 | STB-016 | STB-018/STB-024 (the Rimewrights and their Frost Elk) |
| CH-03 The Forgotten Motion | What is the frozen world keeping, and why is the seal fading? | STB-017, STB-019, STB-022, STB-023 | STB-024 | STB-025, STB-030, STB-031 (the Cinderhart sleeps beneath; the seal is a promise running out of Keepers) |
| CH-04 The Last Slide | Should the world stay frozen? | STB-025, STB-028, STB-030 | STB-032 | STB-033 / STB-034 (the player's own choice) |

## 6. Narrative state variables and continuity

- `save.story.beats_seen[]` — `STB` IDs seen (for Archive and "skipped" tracking); `save.story.chapter_opened[]` — chapter openings seen; `save.story.epilogue` — `A` | `B` | `none`.
- `save.final_choice` — `A` | `B` | `pending`; once confirmed, `SCR-PLAY-06` cannot be re-entered for a different choice in the same save (replay accesses both epilogue cards from the Archive after completion, with the chosen one marked).
- Continuity: Echo-Kael's knowledge is limited to what the Rimewrights sealed (the seal, the Heart, the old routes); he cannot know Nivo's village or the modern world. Pip is never present before `STB-012`; Ysol's hum appears only through ice in Chapters 1–2 and as a remembered line in `STB-029`.
- Dialogue/localization: every line is a string key `STR-STB-NNN-A` / `-B`; no text baked into images; max two short lines per beat (≤ 90 characters per line at 100% text, verified at 150% via layout tests).
- Content validation: automated check that every `STB` ID has a string key for each line and a screen location; no guilt, shame, panic or content beyond the 13+ family-safe band.

## 7. Acceptance criteria

- [x] Every character has a want, flaw and change (`CHAR-01..CHAR-05`, §2).
- [x] Every beat maps to a stage/screen, is skippable and is max two short lines (`STB-001..STB-035`, §4).
- [x] Each chapter's mystery box is planted, recalled and answered (§5).
- [x] Story text is in localization keys, not baked into art (§6).
- [x] Characters appear in animation and sound tables where used (`ANM-CHAR-001..023`, `SFX-CHAR-001..019`).
- [x] No guilt, shame, panic or scary content beyond the intended audience rating (13+, family-safe; the Cinderhart is gentle, the endings hopeful).
- [x] The Chapter 4 final decision is binary, untimed, equally presented, hopeful, locked once confirmed, and never frames the other ending as lost content (`REQ-016`, `SCR-PLAY-06`).
