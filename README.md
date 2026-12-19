# pixel-game

A 2D pixel-art action game (working title): a wand-wielding hero battles monsters and
bosses, upgrading his wand through 7 tiers until it evolves into an Electric, Ice, or
Fire wand - and, late in the game, the legendary Dragon Wand.
See [GAME_DESIGN.md](GAME_DESIGN.md) for the full vision and roadmap.

## Repo layout

| Path | Purpose |
|---|---|
| `sprite-library.ps1` | **Single source of truth for the art**: palette + all character sprites as ASCII grids |
| `make-characters.ps1` | Renders the concept sheet `character-concepts.png` |
| `export-sprites.ps1` | Renders each character as a transparent PNG for Unity (`unity-assets/Assets/Resources/Sprites/`) |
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

- **Click** a character to select it (it tints gold; the hero starts selected)
- **Arrow keys / WASD** move the selected character (trees, houses and fences block the hero)
- **Space / J** quick wand shot - hero only
- **K** three-way spread shot  |  **L** big slow blast (both with cooldowns)
- **E** at the store door opens the Wand Shop; **E** at a wooden gate travels between areas
- **ESC** closes the shop, or deselects when clicked on empty space
- **F9** offers to delete the save and start a brand-new game

### The world so far

A new game asks for the hero's name, then saves automatically whenever the
hero returns to the village and whenever a boss falls (the save file lives in
`AppData\LocalLow\DefaultCompany\unity`). The village sits west of a fence
line; the wilderness east has slimes, wolves and bears (slime 3, wolf 5,
bear 10 tokens). Through the gate at the far east end lies **Darkling Woods**:
dusky forests with charging boars (8) and flying wasps (6), and the boss
**Bramblefang** - a giant bear who charges, swipes, and roars to summon
wolves (50 tokens). Defeating him unlocks the locked road further east and is
remembered forever. If the hearts run out, the hero respawns at the village
well and the save keeps everything. The shop sells Basic, Ember and Frost
wands (free while testing), Healing Potions (10 tokens), Heart Containers
(40 tokens), and previews the locked Dragon Wand.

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
