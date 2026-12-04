# GDADA-LOG

Mode: Authored (a mythic mood piece; art judged as expression). Run type: Polish, art direction only. Single-voice panel (no subagents): this is not an independent panel.
Round cap: 3 WHOLE rounds.

## 1. Traversal Plan
Player: someone who sees these sprites at actual size in Terraria (bosses 90 to 130 px) and zoomed in a preview. Criterion (Authored): the figure says who it is by silhouette and props alone.
Seed anchors: Silhouette (read at 25% size); Lit form (one light, a cool back-light); Anatomy (limbs end in hands, torsos have waists and shoulders); Props that name the figure (nose ring, fillet, collar); dotted counterpoint: Restraint (a tight palette).
Hard limits: stay code-generated; no change to hitboxes or frame counts.

### Frontier
| Candidate | Reached via | Status |
|---|---|---|
| Boss torsos and limbs (Minotaur, Medusa, Zeus) | Anatomy | TAKEN (M1) |
| Cerberus and Hydra detail | Props | TAKEN (M2) |
| Back-light on bosses and enemies | Lit form | TAKEN (M1, M2, M3) |
| Enemy skin colours all read orange-brown | Silhouette | OPEN (deferred, see open items) |
| Item sprites at C+ | Restraint | OPEN (deferred) |
| Palette growth from the back-light (about 32 to 39-50 colours) | Restraint (dotted) | OPEN, logged |

## 2. Decision Records
- **M1 Boss anatomy (Minotaur, Medusa, Zeus).** Hypothesis: sausage arms and rectangle torsos are what read as C+. Options: (a) keep primitives, add shading; (b) rebuild torsos as shaped polygons with jointed arms ending in hands. Chose (b). Measured: old versus new sprites rendered side by side (preview/bosses.png); opaque pixel counts 6575 to 6116, 4486 to 4566, 10520 to 9467 (same footprint); 0 semi-transparent pixels. Result: KEEP, with an ADAPT for a clipped axe and horns (fixed).
- **M2 Cerberus and Hydra.** Hypothesis: the heads and necks were the right idea but read as flat. Chose: scaled necks with belly scutes, horned slit-eyed heads, forked tongues, a burning stump on the Hydra; ribs, paws with claws, curling flame mane, collar and chain on Cerberus. Result: KEEP, with an ADAPT (collar blobs replaced by a band; heads lightened).
- **M3 Enemy back-light.** Cheap lift for Hoplite, Satyr, Cyclops, Bird, Snake: a cool rim on the lower right edge. Result: KEEP, effect is modest.

## 3. Panel Reports
Single-voice: not an independent panel. Round 1, WHOLE, on preview/bosses.png and preview/enemies.png.
| Critic (work) | Observed | Verdict | Requested change |
|---|---|---|---|
| Silhouette (Sculptor) | Minotaur axe and horns clipped at the canvas top | OBJECT | resolved: ADAPT, horns and axe lowered |
| Anatomy | Zeus and Medusa limbs now end in hands; Minotaur clenched fist reads | PASS | none |
| Lit form | Back-light separates all five bosses from the dark | PASS | none |
| Restraint | Colour counts rose to 39-50 per boss | OBJECT | OVERRULE: the cost is a few extra tint colours; the gain is separation from dark backgrounds. Not re-quantised. |
| Variety | Hoplite, Satyr and Cyclops share one skin ramp | OBJECT | DEFERRED, open item |
Round 2 after the fixes: Silhouette PASS, Lit form PASS. Stopped there: findings began to repeat.

## 4. Anchor Ledger
Used: Silhouette, Lit form, Anatomy, Props that name the figure, Restraint (dotted, partly declined). Not used: Animation timing (frame counts frozen), Sound.

## 5. Compliance Check
- [x] VISION.md read first, Must-haves traced (1 partial, 2 met, 3 met)
- [x] Game rendered before judged (grade sheet read)
- [x] Mode, run type, player, criterion stated
- [x] Decision Record per move, with measurements
- [ ] Panel: single-voice, not a real panel (marked)
- [ ] S7: Must-have 1 (every sprite) is NOT met: items, tiles, projectiles and buffs were not redrawn this run.
- Claim audit: measured 6 (pixel counts, colour counts, semi-transparent count), assumption 2 ("clearly higher than C+" is my reading, the owner grades), unmeasured 1 (actual-size readability in game).

Run status: INCOMPLETE against Must-have 1. Open items: enemy skin variety; item, tile, projectile and buff sprites; owner grade of this pass.

## Update 2026-12-03 (owner: "sprites still need work", armour next)
- **M4 Enemy variety.** Hoplite, Satyr and Cyclops got their own skin ramps (warm tan, ruddy brown, slate grey) so the three no longer read as one orange-brown figure. Measured by eye on preview/enemies.png; the open item from round 1 is closed.
- **M5 Armour set (new content).** Three icons and three equip sheets drawn in the same lit style; positions come from numbers measured off the installed game (head bob of 2 px on frames 7-9 and 14-16, leg boxes per frame, body cells), art is ours. Loads on a real tModLoader server. **Not checked in the game client**: screen control could not attach to the game window, so how the pieces look on a player is unverified.
- Still open: item, tile, projectile and buff sprites (unchanged, C+ level by the owner's grade); the owner has not graded the boss redraw.

## Update 2026-12-03 (second pass: "make the armour way better, in line with normal Terraria sets; sounds way better")
- **M6 Armour redone with the shared tool.** The first set (a blended, rim-lit style, and a 360x224 file written as `_Body`) was replaced by the `armor` tool in shadw-modding: a new `corinthian` head and `muscle` body style drawn in vanilla's own look (one hard dark outline, three flat bands, one accent, small silhouette), the existing `kilt` legs, and the proper `_Head`/`_Body` (40x1120) and `_Arms` (360x224) sheets. Vanilla references were measured/viewed from the install (it ships only `Armor_Head_109`, `Armor_Legs_60/83/117/128/214-216`, `Armor_71/99/237`): hard outline, flat bands, tiny heads, thin arms. `armor check` passes. Not seen on a player in the client.
- **M7 Sounds.** 44 synthesised recipes (gdada `tools/sfx`) replace vanilla `SoundID` reuse: three sword swings, two bows, thunder, water, potions, per-boss hit/death/roar, per-enemy hit/death, summon cues, stone chisel. Machine-checked, **not listened to**.
- Open: client check of armour and sounds; item/tile/projectile/buff sprites still C+; owner grade of the new armour and sounds.
