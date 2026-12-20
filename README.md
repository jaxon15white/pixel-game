# pixel-game

A 2D side-view action game (working title) with a smooth, hand-drawn-inspired
look: a wand-wielding hero battles monsters and bosses, upgrading his wand
through 7 tiers until it evolves into an Electric, Ice, or Fire wand - and,
late in the game, the legendary Dragon Wand.
See [GAME_DESIGN.md](GAME_DESIGN.md) for the full vision and roadmap.

## Repo layout

| Path | Purpose |
|---|---|
| `draw-sprites.ps1` | **The art**: generates every sprite as smooth, anti-aliased, Hollow-Knight-inspired art (dark silhouettes, pale masks) at 8x resolution |
| `sprite-library.ps1` | The old ASCII pixel-art grid library (kept as reference; `export-sprites.ps1` still works if the pixel look is ever wanted back) |
| `make-characters.ps1` | Renders the pixel-era concept sheet `character-concepts.png` |
| `export-sprites.ps1` | The pixel-art exporter (superseded by `draw-sprites.ps1`) |
| `unity-assets/` | Staged Unity game code + sprites, merged into the Unity project by the setup script |
| `unity/` | The Unity project itself (created via Unity Hub - see below) |

## Playable in Unity (first time only)

1. Install **Unity Hub** (`winget install Unity.UnityHub` or <https://unity.com/download>),
   sign in with a free Unity account.
2. Hub > **Installs > Install Editor** > latest **LTS** (Unity 6 recommended).
3. Hub > **Projects > New project** > template **Universal 2D** > name: `unity`,
   parent folder: this repo. (The folder must be new/empty.)
4. Let the editor open once, then close it.
5. In this repo folder run:
   ```powershell
   powershell -ExecutionPolicy Bypass -File .\setup-unity-project.ps1
   ```
6. Open the project in Unity Hub and **press Play**. The scene builds itself - nothing
   to configure in the editor.

### Controls

- The **hero is always the one you control** (he starts selected)
- **Arrow keys / A-D** walk; **Space** jump (W / Up also jump) - **hold to jump higher, release early for a precise short hop**
- **Left click** fire the wind shot **toward the cursor** (turns the hero to aim); **J** shoots straight ahead
- **K** wind burst (3 bullets, 1 energy)  |  **L** ground slam shockwave (2 energy)
- **Shift / C** Dash - burst forward, briefly untouchable (learn from the Ability Orb Bramblefang drops)
- **E** at benches rests (full hearts, energy, save); at the store door opens the Wand Shop; at gates travels; by the Guide opens bounties
- **ESC** closes menus  |  **F9** offers to delete the save slot

### The game so far

Four save slots (Q9), each with a hero name (blank = **Teddy**, Q8) and a
difficulty - Easy, Medium, Hard (Q22). A new game plays a short intro, then
the **trial grounds**: defeat a wolf and a bear and the great gate opens to
the village home base (Q20). The game saves at **benches**, shop purchases,
and boss defeats; the save files live in `AppData\LocalLow\DefaultCompany\unity`.

The village meadows sit west of a fence line with slimes, wolves and bears;
through the east gate lies **Darkling Woods** and its goblin warband (Q16):
headbutters, mace goblins, and archers that shoot arrows - plus the boss
**Bramblefang**, a giant bear who charges, roars for wolves, and stays
defeated forever. Dying cracks the wand (a third of its damage gone, Q21)
until you find and defeat the **wand goblin** at the spot where you fell.
Animals sometimes drop hearts or token bags (Q13). The shop sells wands
(free while testing), Healing Potions, **Heart Fragments** (4 = +1 heart),
and **Energy Charms** (more spell energy, Q10).

## Editing the characters

Edit the ASCII grids in `sprite-library.ps1`, then regenerate both outputs:

```powershell
powershell -ExecutionPolicy Bypass -File .\make-characters.ps1   # concept sheet
powershell -ExecutionPolicy Bypass -File .\export-sprites.ps1    # Unity PNGs
```

Unity reimports the PNGs automatically when it regains focus.

## Optional: VS Code as the script editor

Unity compiles and runs everything itself; this is editing/IntelliSense convenience only.

1. Install the **C#** and **Visual Studio Tools for Unity** extensions in VS Code
   (plus the .NET SDK: `winget install Microsoft.DotNet.SDK.8`).
2. Unity > **Edit > Preferences > External Tools > External Script Editor** >
   point it at `%LOCALAPPDATA%\Programs\Microsoft VS Code\Code.exe`.

## Troubleshooting

- **Sprites look blurry** > in Unity, right-click `Assets/Resources` > **Reimport**
  (the import postprocessor applies point filtering).
- **Nothing responds to input** > **Edit > Project Settings > Player > Active Input
  Handling** > set to **Both**.
- **"Missing sprite" warnings in the Console** > run `export-sprites.ps1`.
