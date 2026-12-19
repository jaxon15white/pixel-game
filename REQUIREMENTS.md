# Project Requirements - Pixel Game

All design questions were answered by the owner on 2026-12-19. They are now
settled decisions and build orders. Remaining unknowns live at the bottom
under "Still open".

## Settled decisions

### World and structure
- **Q1:** about **7 areas** in the full game.
- **Q2:** the village is the **home base** you return to a lot, from the start.
- **Q3:** progression gates mix: defeating a boss can yield a **key**, or an
  **ability** that is required to reach the next area; keys can also be
  **bought**.
- **Q4:** areas are **separate screens**. Sometimes the camera follows you
  inside a screen; sometimes you walk through a door into a new screen.
- **Q5:** area sizes like **Hollow Knight**: long, some bigger, some shorter,
  never too short.
- **Q17:** **most** areas end in a boss; one or two do not.
- **Q20:** the game opens with a short intro explaining what happened, then a
  **trial ground**: the hero fights two basic animals (a bear and a wolf),
  and when they fall a huge gate opens to the village home base.

### Saving and slots
- **Q6:** save points are **benches** around the map - sit to save. Also
  auto-save on shop purchases, boss defeats, and new abilities.
- **Q7:** saved data: tokens, wands, unlocked areas, max hearts, abilities,
  shop purchases, boss defeats.
- **Q8:** new saves name the hero; **if the name is left blank he is Teddy**.
- **Q9:** **four save slots**.
- **Q22:** three difficulties: **Easy, Medium, Hard**.

### Economy and the shop
- **Q10:** the shop sells: **heart fragments** (4 fragments = +1 max heart),
  **energy** upgrades (more spells), **relics** that upgrade wands, and
  **keys**.
- **Q11:** wands will cost tokens **after testing**; prices decided later.
- **Q12:** wand upgrade tiers change the **look**, not just numbers.
- **Q13:** defeated animals **drop pickups**: hearts to heal, token bags.

### Combat
- **Q14:** starter wand kit: basic = **wind shot**; medium = **three wind
  bullets**; special = **wand ground slam sending shockwaves**.
- **Q15:** evolved wands apply **status effects** (freeze/slow, burn, shock).
- **Q16:** area 2 enemies are **goblins**: bow archers, mace goblins, and
  headbutt goblins.
- **Q21:** dying makes the wand lose about **a third of its damage** until
  you return to where you died and kill the **wand goblin** hiding there.

### Characters and story
- **Q18:** the hero **barely talks**; his name comes from Q8 (Teddy default).
- **Q19:** **no rival, no fox**. A **guide** gives quests.
- **Intro:** a few lines explain how the world went wild, then the trial.

### Meta
- **Q23:** build order: saving -> second area + boss -> attacks -> shop ->
  polish. (First slices shipped; the systems deepen as areas are added.)
- **Q24:** working title stays **Pixel Game** until the owner picks a name.
- **Q25:** a **WebGL browser build** is the goal so friends can play via
  Cloudflare Pages. WebGL module install + Cloudflare connection are
  **deferred blockers** (see below).
- Working agreements: periodic audits during development, a **full code
  audit** at the end of the project, and blockers parked for the end.

## Still open
- Wand prices for the post-testing economy (Q11).
- More relics and per-tier wand art (Q12) - the Ember Relic (3 tiers, +1
  damage each, gem on the wand) is the first slice.
- The full 7-area list, names, themes, bosses, and which area has no boss.
- Ability list (dash? wall-jump?) and which gates need which ability.
- More bounty variety for the Guide (the first cycle: goblins, wolves,
  bears, slimes).
- **Blockers for the end:** install the Unity WebGL module (one click in
  Unity Hub > Installs > Add modules, or install the standalone `unity`
  CLI), move a domain to Jaxon's Cloudflare account, and create a Cloudflare
  API token so builds can be connected to Pages.

## Delivered slices (newest last)
- 2026-12-19 (b): four slots, difficulties, intro + trial, goblin warband,
  wand-thief death penalty, benches, drops, energy, fragments, shockwave.
- 2026-12-19 (c): Guide bounty quests (accept -> hunt -> claim, saved),
  the Darkling Key dropping from Bramblefang and gating the east road,
  and the Ember Relic (+1 damage per tier, colour-shifting gem on the wand).
