# 7D2DMods listing details

## Title

Color-Coded Prompts

## URL slug

`color-coded-prompts`

## Summary

Color-codes untouched, opened, empty, locked, and unlocked interaction prompts, with a customizable Use-key highlight. Clearer UI with no loot or gameplay changes.

## Suggested listing settings

- **Categories:** UI, Quality of Life, and/or Tools & Utilities (use the closest options available)
- **Game version:** V3
- **Server-side:** Server & Client Side
- **Dependencies:** None
- **Comments:** On
- **Adult content:** Off
- **Link:** https://github.com/iotshelnik/Color-Coded-Prompts

## Description

### See every interaction state at a glance

Color-Coded Prompts is a lightweight UI and accessibility mod for **7 Days to Die V3**. It gives common interaction prompts distinct, consistent colors, making it easier to recognize the state of a container or object before interacting with it.

### Color guide

- **Green** - untouched containers and unlocked interactions
- **Orange** - previously opened containers
- **Gray** - empty containers
- **Red-orange** - locked interactions
- **Sky blue** - the Use-key hint, such as `(E)`

The state colors are based on the colorblind-safe Okabe–Ito palette. The Use-key highlight follows your current key binding rather than assuming that you use the default key.

### Features

- Distinguishes untouched, opened, and empty containers at a glance.
- Makes locked and unlocked interactions easier to identify.
- Highlights the active Use-key hint across interaction prompts.
- Allows the Use-key color to be customized.
- Does not change loot tables, containers, zombies, corpses, progression, or gameplay balance.

### Installation

1. Download the latest `ColorCodedPrompts` release archive.
2. Extract the `ColorCodedPrompts` folder into your `7 Days To Die/Mods` folder.
3. Disable Easy Anti-Cheat. Coloring the Use-key hint requires the included Harmony DLL.
4. For multiplayer, install the mod on the server and every connecting client.

This is a **server-and-client-side** mod. It has no additional mod dependencies.

### Compatibility

- Designed for **7 Days to Die V3**.
- Requires Easy Anti-Cheat to be disabled.
- Do not install alongside **UndeadLoot Revived** or another mod that recolors the same prompt or loot-text localization entries. UndeadLoot Revived already includes this feature.

### Customizing the colors

1. Close the game.
2. Open `7 Days To Die/Mods/ColorCodedPrompts/Config/Localization.csv` in a plain-text editor.
3. Replace the desired six-digit RGB hex value:

- **Use-key hint:** `activateKeyColor` - default `56B4E9`
- **Untouched container:** `lootTooltipNew` and `lootEntity` - default `009E73`
- **Opened container:** `lootTooltipTouched` - default `E69F00`
- **Empty container:** `lootTooltipEmpty` - default `7F7F7F`
- **Locked interaction:** `tooltipLocked` - default `D55E00`
- **Unlocked interaction:** `tooltipUnlocked` - default `009E73`

For example, change `activateKeyColor,56B4E9` to `activateKeyColor,AA66FF` to make the Use-key hint purple.

For the other rows, replace only the six characters inside the color brackets, such as changing `[009E73]` to `[AA66FF]`. Do not remove `{0}`, `{1}`, `[-]`, or any other text from the row. Save the file and restart the game. In multiplayer, use the same edited file on the server and every client.

### Credits

Prompt coloring was originally developed as part of **UndeadLoot Revived**. Licensed under the MIT License.

## Changelog entry

### Version

1.0.0

### Entry

- Initial standalone release extracted from UndeadLoot Revived.
- Added color-coded untouched, opened, empty, locked, and unlocked prompt states.
- Added a configurable color for the Use-key hint across interaction prompts.
