# Apostate Verity — iOS Port

A Unity port of the Windows demo **Apostate Verity 0.1.10** by KitDaGames, targeting iPhone and iPad with a complete touch-control layer while keeping the original keyboard, mouse, and gamepad bindings.

> **Status: work-in-progress checkpoint.**
> The Unity project, scenes, scripts, and assets are present, and the runtime touch HUD/input layer is implemented. The iOS Player build script and GitHub Actions IPA workflow are not finished yet, and the project has not been compiled in a Unity Editor on this machine. Do not treat this checkpoint as a finished, buildable release.

## Repository layout

```
UnityProject/                  Unity 2022.3.62f3 project
  Assets/                      Reconstructed game assets and scripts
  Packages/                    Built-in modules and embedded shader-only URP packages
  ProjectSettings/             Player/build settings
Reference/                     Local-only original Windows managed assemblies (git-ignored)
```

## Source

- Original build: `ApostateVerity_Demo_win_0.1.10`
- Unity version: `2022.3.62f3`
- Engine modules and managed plugins were reconstructed from the shipped Windows player; serialized script GUIDs are preserved.

## Mobile controls

On iOS the game creates a safe-area landscape HUD at runtime:

- Left thumb joystick — movement (push down to crouch)
- `ATK` — melee
- `JUMP` — jump
- `DODGE` — dodge
- `USE` — interact
- `DEF` — hold to defend
- `HEAL` — hold to heal
- `MENU` — pause/resume
- `NEXT` — advance dialogue / close item information

The HUD is hidden during pause, dialogue, item information, prayer, events, and loading screens so the original UGUI menus remain directly touchable. Desktop input paths are unchanged.

## Requirements

- Unity `2022.3.62f3` with iOS Build Support
- macOS with Xcode for the final IPA
- An activated Unity license for batch-mode builds

## Legal

Game assets, code, and trademarks remain the property of KitDaGames and their respective owners. This repository is a technical preservation/porting effort; do not redistribute the original game assets without permission.
