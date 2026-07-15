# Color-Coded Prompts

A lightweight prompt-visibility mod for **7 Days to Die V3**. It adds clear,
color-coded interaction states without changing loot, zombies, corpses, or gameplay.

- Green — untouched containers and unlocked interactions
- Orange — previously opened containers
- Gray — empty containers
- Red-orange — locked interactions
- Sky blue — the Use-key hint, such as `(E)`

The colors use the colorblind-safe Okabe–Ito palette. The Use-key color follows your
key binding and can be customized.

## Installation

1. Download `ColorCodedPrompts-v1.0.0.zip` from the latest GitHub Release.
2. Extract the `ColorCodedPrompts` folder into the game's `Mods` folder.
3. Turn Easy Anti-Cheat off; coloring the Use-key hint requires the included Harmony DLL.
4. For multiplayer, install the mod on the server and every connecting client.

Do not install this alongside UndeadLoot Revived or another mod that recolors prompt or
loot text. UndeadLoot Revived already includes the same feature, and the mods edit the
same localization keys.

## Customizing colors

Open `ColorCodedPrompts/Config/Localization.csv` in a text editor. Change
`activateKeyColor` to any six-digit RGB hex value, with or without `#`. The state colors
are the six-digit values inside square brackets on the other rows.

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
