# Game Design - Pixel Game (working title)

## Pitch

A 2D pixel-art action game. A hero walks the land with his wand, defeating monsters
and bosses. His wand can be upgraded seven times - on the 7th upgrade it evolves into
an **Electric**, **Ice**, or **Fire** wand. With an evolved wand, a special place near
the end of the game yields the materials to forge the ultimate **Dragon Wand**.

## Combat

Every wand shares the same three-move kit:

| Move | Role |
|---|---|
| **Basic attack** | Fast, always available, low damage |
| **Medium attack** | Stronger, short cooldown |
| **Special move** | Powerful, limited by cooldown or resource |

## Wand progression

1. **Basic Wand** - the starting wand (basic / medium / special).
2. **Upgrades 1-6** - six tiers of improving power.
3. **Upgrade 7: Evolution** - the player chooses one of:
   - **Electric Wand** - its own basic / medium / special
   - **Ice Wand** - its own basic / medium / special
   - **Fire Wand** - its own basic / medium / special
4. **Endgame: Dragon Wand** - with any evolved wand, the player can reach a special
   area near the end of the game, gather materials there, and forge the Dragon Wand
   (basic / medium / special - the strongest set).

## World

- Several areas to fight through, each ending in a **boss** that must be defeated.
- Areas gate progression; the special materials area opens only with an evolved wand.

## Tokens

The currency is called **Tokens**. Ways to earn them:

| Source | Reward | Status |
|---|---|---|
| Defeat a slime | 3 | in the game |
| Defeat a wolf | 5 | in the game |
| Defeat a bear | 10 | in the game |
| Bounty quests from the Guide ("cull 5 wolves") | varies | idea |
| Area bosses | big payout | idea |
| Selling pelts/materials dropped by animals | varies | idea |
| Hidden treasure stashes in each area | varies | idea |

Tokens are spent in the village wand store. While the game is in testing,
every wand is free; real prices arrive with the economy.

## Roadmap

- [x] **Phase 0 - Characters in Unity** *(done)*: all five characters exported as
      sprites, click-to-select, arrow-key movement.
- [x] **Phase 1 - Core action** *(done)*: village + wilderness world, camera
      follow, the full three-move wand kit (shot / spread / blast),
      slimes/wolves/bears with health, death and token rewards, auto-save.
- [x] **Phase 2 - Second area** *(started)*: Darkling Woods with boars,
      wasps, the Bramblefang boss fight (charge / roar-summons), travel
      gates, potions and heart containers in the shop.
      Still open: medium/special for the elemental wands, more boss variety.
- [ ] **Phase 2 - Full combat kit**: medium + special attacks, cooldowns, monster AI
      that chases and attacks.
- [ ] **Phase 3 - Progression**: upgrade tiers 1-6, the tier-7 evolution choice
      (Electric / Ice / Fire), data-driven wand definitions so each wand's three
      moves are easy to balance.
- [ ] **Phase 4 - World**: multiple areas, area bosses, progression gates.
- [ ] **Phase 5 - Endgame**: the special materials area and the Dragon Wand.
- [ ] **Phase 6 - Polish**: pixel-perfect camera, screen shake, sound, menus.

## Open questions

- Perspective: top-down or side-view? (Top-down fits wand combat best.)
- Does the wand evolution choice lock for the rest of the run, or can it be changed?
- Save system: between areas, or manual save points?
