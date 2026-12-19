# Project Requirements - Pixel Game

This document collects every decision needed to build the game. Questions are
numbered; each has options and a **default** that will be used if the owner
doesn't answer it. Once answered, answers move up into "Settled decisions"
and become build orders.

Status: owner answered Q0 on 2026-12-19. Everything else is running on its
listed default until the owner answers; answers can override any of it later.

Built from defaults on 2026-12-19 (afternoon session): auto-save + hero
naming (Q6-Q9), Darkling Woods with boars, wasps and the Bramblefang boss
(Q16, Q17), the three-move wand kit (Q14), potions + heart containers in
the shop (Q10), and the delete-save panel (F9). Villager quest roles (Q19),
elemental wand effects (Q15), and area 3 remain open.

## Settled decisions (do not re-ask)

- **Q0 answered YES: work is committed and pushed to GitHub regularly.**
- Engine: Unity 6 (C#). WebGL export is the path to a browser build.
- Look: pixel art from ASCII sprite grids, point filtering, whole-number
  scale factors only. Single source of truth: `sprite-library.ps1`.
- Currency is called **Tokens**.
- Control: click-to-select characters, arrows/WASD to move, hero fights.
- Current world: one map - village west, wilderness east (slimes, wolves,
  bears), wand shop in the village. All wands free while testing.
- Source control: GitHub `jaxon15white/pixel-game`, branch
  `cursor/pixel-hero-concept`. Hosting target: Cloudflare Pages.

## Open questions

### A. World and levels

- **Q1. How many areas should the full game have?**
  Options: 3 (small) / **4 + final area (default)** / 6+ (epic).
- **Q2. Is the village a home base you walk back to, or does the game move
  forward only?** Options: **village hub (default)** / one-way journey.
- **Q3. How does the next area unlock?**
  Options: **defeat the area boss, its gate opens (default)** / pay tokens
  at a gate / find a key item.
- **Q4. One connected map you walk across (Zelda style), or separate area
  screens chosen from a menu?** Options: **connected walking (default)** /
  menu-selected screens.
- **Q5. How big should each new area be compared to today's meadow?**
  Options: **about 2x (default)** / much larger, with secrets.

### B. Saving and progress

- **Q6. When should the game save?**
  Options: **automatically at safe moments, e.g. returning to the village
  and defeating a boss (default)** / manual save points (a save stone) /
  both.
- **Q7. What counts as progress to save?**
  **Default: tokens, owned wands, equipped wand, areas unlocked, max hearts.**
- **Q8. Should the hero get a name you choose at the start of a new game?**
  Options: **yes - asked once on a small screen (default)** / fixed name /
  no name.
- **Q9. How many save slots?** Options: **1 for now (default)** / 3.

### C. Economy and the shop

- **Q10. What else should the store sell besides wands?** (choose any)
  Options: health potions / **heart-container upgrades (more max hearts -
  default)** / armor that reduces bite damage / cosmetics (hat colors) /
  toys for the fox.
- **Q11. Should wands stop being free and cost real Tokens?** If yes, what
  prices? **Default: after testing, Ember 30, Frost 60; Basic stays free.**
- **Q12. Do the wand upgrade tiers 1-6 (design doc) change only numbers, or
  also the look of the wand?**
  Options: **numbers + small gem color change (default)** / numbers only /
  new sprite art per tier.
- **Q13. Should defeated animals sometimes drop a pickup - a heart to heal
  or a bonus token bag?** Options: **hearts sometimes, token bags rarely
  (default)** / nothing / always tokens.

### D. Combat

- **Q14. The design doc gives every wand a basic, medium, and special move.
  What should medium and special look like for the starter wand?**
  **Default: medium = three-shot spread (key K), special = big slow blast
  (key L) with a long cooldown.**
- **Q15. Should the evolved wands (Electric / Ice / Fire) add status
  effects - shock chains, freezing slow, burn over time?**
  Options: **yes, one effect each (default)** / keep it to pure damage.
- **Q16. Beyond slimes, wolves, bears - what new enemies next?**
  **Default: boar (charges in a straight line) and wasp (flies in arcs,
  hard to hit) for area 2.**
- **Q17. Do areas end in a boss fight? What should the first boss be?**
  **Default: yes - a giant bear, "Bramblefang", with 3 attacks: charge,
  swipe, roar that summons wolves.**

### E. Characters and story

- **Q18. Who is the hero?** Options: **a name the player picks (see Q8),
  silent protagonist (default)** / a named character with dialogue.
- **Q19. What do the villagers do?**
  **Default: Guide gives bounty quests and heals you; Rival challenges you
  at each area gate to a "beat more monsters than me" contest; fox digs up
  occasional token bags near treasure spots.**
- **Q20. Should a short intro play on a new game (why the monsters came)?**
  Options: **3 text lines over a dark screen (default)** / skip story
  entirely.

### F. Difficulty and death

- **Q21. When the hero dies, what happens besides respawning at the well?**
  Options: **keep everything, nothing lost (default, current)** / lose 10%
  of tokens / return to last save.
- **Q22. One difficulty or settings?** Options: **one mode, tuned fun-first
  (default)** / easy + normal.

### G. Afternoon priorities (rank what matters most)

- **Q23. What should the afternoon session build first?** Candidates:
  saving (Q6-Q9), the second area + boss (Q17), walk animations and sound,
  potions/heart upgrades in the shop, the medium/special attacks (Q14).
  **Default order: saving -> second area + Bramblefang -> medium/special
  attacks -> shop additions -> animations/sound if time remains.**

### H. Name and release

- **Q24. What is the game called?** Working title "Pixel Game".
  **Default: keep working title until the owner picks one.**
- **Q25. Install the Unity WebGL build support and try a browser build this
  afternoon?** Needed for Cloudflare Pages. **Default: yes.**

## If the owner answers nothing

The session will: commit and push current work; build auto-save at village
entry + boss defeats (Q6/Q7 defaults); add the second area with Bramblefang
(Q17 default); add medium/special attacks (Q14 defaults); add heart upgrades
and potions to the shop (Q10 defaults).
