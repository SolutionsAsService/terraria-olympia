# DESIGN-LOG: the Olympia site

Brief (one sentence): a nice front end for the Olympia Terraria mod, multi-page, static, deploy-ready for Shadw and Vercel.
Mode: **Adaptive** (it serves players and visitors: the advanced pole is a vase-frieze landing that summarises the whole site, the acceptable pole is plain pages a Terraria player can read in five seconds).
Run type: **Landing plus Extend** (new site; the landing is the signature move, four inner pages are built from the same components).
Bound: the owner asked for a capped run; the cap used is 2 critic rounds, stop when critics repeat.
Tooling: shell, a headless-free local server, the built-in browser (rendered measurement at 1280 x 800 and 375 x 812), `tools/check_site.py`. No graph, workflow or sub-agent tool was used: **the panel below is single-voice** (one author writing the seats in turn). It is not an independent panel and says so.

## 1. Traversal Plan
Seed (labels as in the anchor graph; recorded from the skill, not re-grepped): Stance and Rules chosen from MAYA (Most Advanced Yet Acceptable), a system-of-parts grid for the frieze, and a Breaker of a single composed figure for the landing; counterpoint: plain pages for the inner content.
Concept: **a black-figure vase.** Near-black ground, terracotta and gold, a Greek-key band, pixel sprites shown crisp like figures on a frieze.
Pages (inventory): Home, Bosses (5 with stats), World (2 structures, 4 blocks), Gear (36 items, one armour set), Play (install plus what is verified). Multi-page because each topic has its own content.
Hero: one composed figure, four tiles on one grid: I The Bosses (all five sprites), II The World (both blueprints), III The Gear (armour plus weapons), IV Play (a strip). Every number is computed at build time from `content/*.json` (`site/figures.json`).

### Frontier
| Candidate | Reached via | Status |
|---|---|---|
| Landing frieze summarising all four topics | Breaker | TAKEN (M1) |
| Inner pages from shared components | Rules | TAKEN (M2) |
| Hero too small on desktop (200 px of fold unused) | R1 measurement | TAKEN (M3) |
| Honest status box instead of a trophy page | Counterpoint | TAKEN (M2) |
| In-game screenshots on the site | Evidence | DEFERRED: no client screenshots exist yet |
| A dark/light toggle | Inclusion | DEFERRED: site is one dark theme; contrast passes |

## 2. Decision Records
- **M1 Landing frieze (BREAK).** Intent: the first screen says what the whole site holds. Options: (a) one boss chart/art alone, (b) six cards in a row, (c) one composed frieze with a figure and a link per topic. Chose (c): (a) summarises one topic, (b) is a list not a figure. Advanced pole: a vase-frieze composition built from the mod's own sprites and blueprints. Acceptable pole: each tile is a plain labelled link with a number and a verb. Measurement: see section 3.
- **M2 Inner pages and honest status.** Components reused: card, stat list, grid, table. The Play page carries a verified/not-verified table instead of claims. Depends on M1 (tokens).
- **M3 Hero push (S4).** R1 measured frieze bottom at 595 px of 800 on desktop: unused fold. Scaled sprites (boss row 150 to 232 px, plan and gear rows likewise). Result: frieze bottom 683 px, no clipping, no sideways scroll.

## 3. Panel Reports (single-voice, R1 and R2)
Evidence: rendered pages in the built-in browser, `tools/check_site.py`.
| Critic | Observed | Verdict | Change |
|---|---|---|---|
| Evidence (Cairo) | 1280 x 800: frieze 240 to 595 px, document width 1265 (no sideways scroll), 0 px tile overflow. 375 x 812: frieze bottom 719 px, document width 375, tiles not clipped | PASS | none |
| Usability (Krug) | five-second test from the first screen: site is Olympia; topics are bosses, world, gear, play; traced "Minotaur" to the Bosses page | PASS | none |
| Formalist (Arnheim) | hero occupied 44 percent of the viewport; sprites small | OBJECT | M3 |
| Provocateur (Debord) | "boss" counts and "36 items" must match the data; status wording must not promise play-tested content | PASS after check | figures verified by `check_site.py`; Play page states what is not checked |
| Inclusion (Holmes, Mace) | focus ring present, targets at least 44 px, skip link, alt text on every image, reduced-motion respected | PASS | none |
R2 after M3: Formalist PASS (frieze 683 px, sprites larger). Findings began repeating; stopped.

## 4. Anchor Ledger
MAYA: KEEP (survived Debord's "is it a brochure": the tiles carry computed figures). System of parts grid: KEEP. Single composed figure: KEEP. Plain-pages counterpoint: KEEP.

## 5. Compliance Check
- [x] Mode, run type and bound stated
- [ ] Panel from `pick_panel.py`, one agent per reference: NOT done (no sub-agents used; single-voice)
- [x] Landing leads with one figure summarising every topic, measured complete at 1280 x 800 (bottom 683) and 375 x 812 (bottom 719)
- [x] A Decision Record before each move; a BREAK taken (M1)
- [x] Figures re-measured at the final state: `python3 tools/check_site.py` (bosses 5, enemies 5, structures 2, chests 13, items 36 all match the data)
- [ ] Run not imported into the dada ledger (repository not at hand)
- Not done and logged: in-game screenshots; the site has not been deployed (the owner ships).

Open items: replace blueprint images with in-game screenshots once a real client run exists; grade from the owner.

## Update 2026-12-03
Gear page now reads the armour set from `content/armor.json` (icons drawn by the shared armour tool); the items figure counts those pieces too (`tools/check_site.py` checks it). Re-measured: `python3 tools/check_site.py` passes.
