# terraria-olympia

Ancient Greece for **Terraria** (tModLoader 1.4.4): the **Temple of Olympus** on the surface, the **Labyrinth of the Minotaur** underground, five bosses (the Minotaur, Medusa, Zeus, Cerberus, the Hydra),
a Greek bestiary, relics, potions, marble and the **Hoplite armour set**. The Terraria sibling of [minecraft-olympia](https://github.com/SolutionsAsService/minecraft-olympia) and of
[terraria-khemet](https://github.com/SolutionsAsService/terraria-khemet), built on the SHADW stack's `terraria-tmodloader` adapter ([shadw-modding](https://github.com/SolutionsAsService/shadw-modding)).

| The Temple of Olympus | The Labyrinth of the Minotaur |
|---|---|
| ![temple](preview/temple-of-olympus.png) | ![labyrinth](preview/labyrinth-of-the-minotaur.png) |

These are the blueprints the world generator places, drawn by the same code (not screenshots of the game).

## What is in it (v0.2.0)

| | |
|---|---|
| **Temple of Olympus** (surface) | A 65-wide marble temple on three steps: a colonnade (the columns are background walls, so you walk through), a meander frieze, a pediment, a walled cella with an altar, braziers and two chests, and a hatch down to a crypt with three more. Placed after the vanilla Pyramids pass on the flattest, greenest ground it can find. |
| **Labyrinth of the Minotaur** (underground) | A 15 by 7 cell maze of black marble (a perfect maze, so every cell is reachable) with platforms in the floor holes so it can be climbed, torches, spike pits, eight chests in dead ends, the Minotaur's lair (3 by 3 cells) at the centre, and a roped shaft from the surface. |
| **Bosses** | **The Minotaur** (pre-Hardmode, ground boss: walks and jumps after you, charges, leaps and slams out debris, calls snakes), **Medusa** (Hardmode, hovers: dashes, spits venom volleys, calls snakes), **Zeus** (post-Plantera, hovers: dashes, fans of lightning, rains lightning in waves, calls birds), **Cerberus** (pre-Hardmode, ground boss: a three-headed hound that charges four times, slams out debris and calls hoplites) and **the Hydra** (Hardmode, hovers: three separate shootable heads on stretched necks that each spit venom and are wounded off the boss when killed, regrowing every 15 seconds, plus venom volleys and rain, calls snakes). Medusa also carries two shootable Gorgon Vipers on her shoulders (multi-part bosses: see shadw-modding `docs/TERRARIA.md`; built and loaded in a server, never played). Each enrages below half life; each has a summon item, treasure bag, drops, a boss-bar icon and a "downed" flag. |
| **Enemies** | Hoplite, Satyr, Cyclops, Stymphalian Bird, Gorgon Snake, spawning on the surface, in forests, underground and (most thickly) inside the two structures. |
| **Items** | Bronze Xiphos, Labrys, Bow of Artemis, Trident of Poseidon, Thunderbolt of Zeus; Aegis, Winged Sandals, Laurel Wreath, Gorgon's Eye, Cloak of Olympus; Ambrosia, Nectar of the Gods, Wine of Dionysus (each gives a buff); the five summons (Horn of the Labyrinth, Mirror of Perseus, Offering to Zeus, Honey Cake of Cerberus, Lernaean Lure); Hellfang Blade, Chains of Hades, Lernaean Bow, Hydra Heart, Cerberus Fang, Hydra Scale; Bronze Bar, Gorgon Scale, Lightning Fragment, Ambrosia Flower. |
| **Armour** | The **Hoplite set**: Corinthian helm, muscle cuirass and greaves (4, 5 and 4 defense), crafted from Bronze Bars; set bonus +4 defense and +8% damage. Equip sheets follow Terraria's own layout, measured from the installed game; not yet seen on a player in the game client. |
| **Blocks** | Olympian Marble, Black Marble, Meander Brick, Bronze Plate, all craftable. |

Previews: [grade sheet](preview/grade-sheet.png), [silhouettes](preview/silhouettes.png), [actual size](preview/actual-size.png), [items](preview/items.png), [tiles and projectiles](preview/tiles-and-projectiles.png), [enemies](preview/enemies.png), [bosses](preview/bosses.png), [buffs](preview/buffs.png).

## The site

`site/` is a small static site (home, bosses, world, gear, play) built from this repo's own data by `python3 tools/build_site.py`; `python3 tools/check_site.py` checks links, deploy config and every printed figure against the content. It deploys as plain static files on Shadw (`https://terraria-olympia.shadw.app/`) or Vercel: root `vercel.json` (`outputDirectory: site`), a second `site/vercel.json`, and a root `index.html` redirect. Design record: `DESIGN-LOG.md`.

## Testing against the real game

`python3 tools/boot-test.sh` style checks are generalised in the gdada repo's `tools/tmod-test/tmod_test.py` (packages with the installed tModLoader, boots a dedicated server on a new world, requires the `PLACED` log lines). `tools/boot-test.sh` is the shell version kept here for CI.

## How it is made

Content is data (`content/*.json`); the vendored SHADW generator (`tools/shadwtmod/`) writes the whole tModLoader mod folder `Olympia/` (C#, sprites, language file, structure blueprints, build files).

```sh
python3 tools/shadwtmod/tmod.py . gen | lint | check | preview
```

## Install

1. Install tModLoader (1.4.4) from Steam.
2. Copy `Olympia/` into `Documents/My Games/Terraria/tModLoader/ModSources/`, then Workshop > Develop Mods > Build + Reload.
3. Make a **new world** (the temple and labyrinth come from world generation).

## Status, stated plainly

* **Built and booted on a real tModLoader (2026-12-03).** `tools/boot-test.sh` packages the mod with tModLoader 2026.10.3.1, starts a dedicated server on a new small world and fails unless the mod loads, the server reaches Listening and both structures log a `PLACED` line with chests placed.
  Two bugs only the real tModLoader could show were found and fixed that way: empty tooltips written as `` made the localization file unparseable (the mod was disabled on load), and every structure chest was rejected because `PlaceChest` wants the bottom-left tile.
  CI runs the boot test in the `real-build` job.
* **Not yet played.** Boss balance, attack patterns, spawn rates and how the structures feel are untested; no one has fought a boss here. The maze is a perfect maze and the temple is flood-filled from its entrance in `lint`, so every room is reachable on paper.
* **Sprites** are generated pixel art. The 2026-11-24 redraw was graded C+ by the owner; a gdada Polish pass on 2026-12-03 rebuilt the five bosses (shaped torsos, jointed arms ending in hands, faces, props, back-light) and back-lit the five enemies. Items, tiles, projectiles and buffs are still the earlier pass, and the owner has not graded the new bosses: see `GDADA-LOG.md`, `preview/bosses.png`, `preview/grade-sheet.png`.
* **Armour** (`content/armor.json`, drawn by the shared armour tool: Corinthian helm, muscle cuirass, kilt and greaves, in vanilla's hard-outline, three-band style) is built, packaged and loads on a server, and every equip sheet stays inside the measured vanilla envelope. How it looks on a player in the game client is **not yet checked**.
* **Sounds** (`content/sounds.json`, 44 recipes rendered to `Olympia/Sounds/*.wav` by gdada's gdsfx; each creature, weapon and potion has its own instead of a vanilla reuse) pass machine checks (length, peak, loudness, no clipping, clean edges) and the mod packages with them. **Nobody has listened to them in the game yet**; a server plays no sound.
* **Sprite stage:** `python3 tools/shadwtmod/tmod.py . preview` also writes `preview/stage.html`, a page that shows every sprite in context (mannequin in the armour, animated enemies, items on the ground) on several backdrops. Items that read as the wrong object (treasure bags, the chains, the Hydra heart, the fang, the ingot, the wreath, the cloak) were redrawn.
* **Not built yet:** custom walls (the wall sheet layout cannot be measured from this install), boss trophies, biome music, worm bosses. Wall names for the structures (`GrayBrick`, `SandstoneBrick`) are safe vanilla choices, not marble walls.

See [DESIGN.md](DESIGN.md).

## Music
Five boss themes (`content/music/olympia_*.json`, gdada `gdmusic` scores in Greek modes) are rendered to `Olympia/Music/*.wav` and set on the five bosses with `music_track`. The package builds and the server loads with them; nobody has listened to them in the game.

## Sound variants
Repeated sounds (swings, bow shots, hits, casts) have 2 to 3 numbered variants each (`swing_bronze1..3`, loaded as one `SoundStyle(path, 3)`) with a `MaxInstances` cap; 86 wav files in all. The real tModLoader build and server load accept them. They have not been listened to in the game.
