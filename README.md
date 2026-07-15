# Color-Coded Prompts

![Color-Coded Prompts featured artwork](media/color-coded-prompts-featured-1280x720.png)

**Know what you are looking at before you press the key.** Color-Coded Prompts is a
lightweight UI and accessibility mod for **7 Days to Die V3**. It gives interaction
prompts clear, consistent colors so untouched, opened, empty, locked, and unlocked
objects can be recognized at a glance.

The mod only changes prompt presentation. It does not alter loot tables, containers,
zombies, corpses, progression, or gameplay balance.

## Prompt colors

- Green - untouched containers and unlocked interactions
- Orange - previously opened containers
- Gray - empty containers
- Red-orange - locked interactions
- Sky blue - the Use-key hint, such as `(E)`

The state colors are based on the colorblind-safe Okabe–Ito palette. The sky-blue
Use-key highlight follows the player's current key binding and can be customized.

## In-game examples

| Untouched | Opened | Empty |
| --- | --- | --- |
| ![An untouched reinforced chest with a green prompt](media/prompt-untouched-container.png) | ![An opened reinforced chest with an orange prompt](media/prompt-opened-container.png) | ![An empty reinforced chest with a gray prompt](media/prompt-empty-container.png) |

| Unlocked | Locked |
| --- | --- |
| ![An unlocked door with a green prompt and blue Use-key hint](media/prompt-unlocked-door.png) | ![A locked door with a red-orange prompt and blue Use-key hint](media/prompt-locked-door.png) |

The Use-key hint is also highlighted in container and switch prompts:

| Container prompt | Switch prompt |
| --- | --- |
| ![A locked reinforced chest with a blue Use-key hint](media/prompt-locked-container.png) | ![A switch prompt with a blue Use-key hint](media/prompt-use-key-switch.png) |

## Features

- Quickly distinguish untouched, opened, and empty containers.
- See locked and unlocked interactions more clearly.
- Highlight the active Use-key hint without hard-coding a specific key.
- Customize the Use-key color through the included localization file.
- Keep the original loot and gameplay behavior unchanged.

## Installation

1. Download `ColorCodedPrompts-v1.0.0.zip` from the latest GitHub Release.
2. Extract the `ColorCodedPrompts` folder into the game's `Mods` folder.
3. Turn Easy Anti-Cheat off; coloring the Use-key hint requires the included Harmony DLL.
4. For multiplayer, install the mod on the server and every connecting client.

This is a **server-and-client-side** mod with no additional mod dependencies.

Do not install this alongside UndeadLoot Revived or another mod that recolors prompt or
loot text. UndeadLoot Revived already includes the same feature, and the mods edit the
same localization keys.

## Compatibility

- Designed for **7 Days to Die V3**.
- Requires Easy Anti-Cheat to be disabled.
- Install on the server and all clients for multiplayer.
- Do not combine it with mods that replace the same prompt/localization entries.

## Customizing colors

1. Close the game.
2. Open `7 Days To Die/Mods/ColorCodedPrompts/Config/Localization.csv` in a plain-text
   editor.
3. Replace the desired six-digit RGB hex value:

| Prompt element | Localization row | Default hex |
| --- | --- | --- |
| Use-key hint | `activateKeyColor` | `56B4E9` |
| Untouched container | `lootTooltipNew` and `lootEntity` | `009E73` |
| Opened container | `lootTooltipTouched` | `E69F00` |
| Empty container | `lootTooltipEmpty` | `7F7F7F` |
| Locked interaction | `tooltipLocked` | `D55E00` |
| Unlocked interaction | `tooltipUnlocked` | `009E73` |

For example, to make the Use-key hint purple, change:

```csv
activateKeyColor,56B4E9
```

to:

```csv
activateKeyColor,AA66FF
```

For the other rows, replace only the six characters inside the color brackets, such as
changing `[009E73]` to `[AA66FF]`. Do not remove `{0}`, `{1}`, `[-]`, or any other text
from the row. Save the file and restart the game. In multiplayer, use the same edited
file on the server and every client.

## Building from source

The project targets the Mono/.NET Framework assemblies shipped with 7 Days to Die.

```bash
dotnet build src/ColorCodedPrompts.csproj -c Release \
  -p:GameManaged="/path/to/7DaysToDie_Data/Managed"
```

The build copies `ColorCodedPrompts.dll` into the packaged mod directory.

## Credits

Prompt coloring was originally developed as part of
[UndeadLoot Revived](https://github.com/iotshelnik/UndeadLoot-Revived).
The bundled Harmony library is by Andreas Pardeike and is licensed under the MIT License.
