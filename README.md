# LN3Couch — Local Couch Co-op for Little Nightmares III

[![Latest release](https://img.shields.io/github/v/release/EugeneErg/LittleNightmares3-LocalCoopMod?label=download)](https://github.com/EugeneErg/LittleNightmares3-LocalCoopMod/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/EugeneErg/LittleNightmares3-LocalCoopMod/total)](https://github.com/EugeneErg/LittleNightmares3-LocalCoopMod/releases)
[![Stars](https://img.shields.io/github/stars/EugeneErg/LittleNightmares3-LocalCoopMod?style=flat)](https://github.com/EugeneErg/LittleNightmares3-LocalCoopMod/stargazers)
[![UE4SS](https://img.shields.io/badge/built%20with-UE4SS-blue)](https://github.com/UE4SS-RE/RE-UE4SS)

**Play Little Nightmares III with two players on one PC — one screen, two gamepads, like *It Takes Two* or *Split Fiction*.**

Little Nightmares III only offers online co-op. LN3Couch lets a second person on the same PC take over Low or Alone with their own controller, with a dynamic split screen that appears only when you need it.

**One game, one Steam account.** No second copy of the game, no second account, no two game windows: the mod adds Player 2 inside a single running game.

[Русская версия](README_RU.md)
<img width="1280" height="718" src="https://github.com/user-attachments/assets/1af08fd1-1b58-4cb2-bbb2-ecde16355e61" />
<img width="1280" height="908" src="https://github.com/user-attachments/assets/69926909-89e2-4d54-bc4e-b998f7563524" />
<img width="1279" height="902" src="https://github.com/user-attachments/assets/86a859ca-f87c-4e8a-a579-5a223a7ed6e1" />
[![Watch the video](https://github.com/user-attachments/assets/c7888c83-6155-4cb0-be4f-7e82788c3e8e)](https://www.youtube.com/watch?v=JQVYvaia1AY)

**What the mod does and how to install it:**

[![Watch: what the mod does and how to install it](docs/media/video-guide-en.jpg)](https://github.com/user-attachments/assets/116d823d-0a6e-4b89-8b9e-24e902a0c7d1)

---

## Features

### Two real players
- **Player 2 plays the companion with their own gamepad**, using the game's standard controls. Walk, run, crouch, jump, grab, carry and throw items, push and pull boxes, use the wrench or the bow, climb — everything Player 1 can do.
- **Boosting each other.** At the places where the game has a boost, hold the grab button (RT on a gamepad; on the keyboard, the game's grab key for Player 1 — left mouse button by default — and Player 2's grab key). Whoever holds it first gives the boost, the other player jumps. Either player can give the boost, and it plays the game's own animations. Hold the trigger for a moment (about half a second); a quick tap does not start a boost. If the hero giving the boost holds something (Low's flashlight, Alone's wrench), it is put away first, as if the button were pressed; take it out again after the boost.
- **Vibration for Player 2.** Player 2's gamepad vibrates when their hero lands or takes, puts down or throws an item. If the only gamepad belongs to Player 2, the game's own vibration is muted during co-op and restored afterwards.
- **Enemies hunt both of you.** In the single-player game enemies only catch the player and leave the AI companion alone. With LN3Couch the second hero is a real player, so enemies catch either of you, in normal encounters and in chases.

### Camera and screen
- **Shared screen that frames both players.** When you are together, the game's own camera takes both heroes into account, not just Player 1.
- **Split screen when you need it.** When you are in different rooms, or Player 2 leaves Player 1's view, the screen splits. Walk back together and it merges again.
- **Smart split direction.** The split follows where the heroes are, like in *Split Fiction*: side by side splits left/right, one above the other splits top/bottom, and each player gets the half on their own side. Prefer a fixed layout? Choose horizontal (top/bottom) or vertical (left/right). Want your own view all the time? Choose always horizontal or always vertical: the screen stays split even when the heroes are together.
- **No black bars.** Each half of the split screen is filled edge to edge.
- **Room-aware camera for Player 2.** On the split screen, Player 2's camera follows the same per-room rules as the game's camera: set angles, room bounds, smooth transitions.
- **Look around** with the right stick, each player in their own view.
- **Two monitors (experimental).** `LN3TwoMonitors\Two monitors.cmd` shows each player's half on their own monitor.
- **Deaths look right.** When someone is caught, both views fade out together and come back at the checkpoint.

### Convenience
- **Set up before you play.** A **Co-op** page in the main menu and in the pause menu (**F9** opens it too). Turn Player 2 on or off at any time.
- **Just press Continue.** The mod remembers whether you play alone or together. Next time, load your save and Player 2 joins on their own.
- **Speaks your language.** The mod's menu follows the game's language: English, Russian, German, French, Spanish, Italian, Polish, Portuguese, Turkish or Ukrainian (machine translations, corrections welcome). Where the game has its own word for something (Back, Reset), the mod uses it.
- **Tutorial hints for both players.** The game's tutorial hints show both players' buttons at once, on a shared screen and on each half of a split screen.
- **PlayStation or Xbox buttons.** Choose which button names the hints use.
- **Automatic gamepad detection.** Press A on Player 2's controller and the mod finds it.
- **Keeps going through checkpoints, deaths and level changes.** Co-op pauses while loading and resumes on its own.

## Requirements

- Little Nightmares III for PC (Steam), Windows
- **Two gamepads**, one per player (Player 2 can also use the right side of the keyboard)
- Start a regular **single-player** game, not the online co-op mode. The mod hands the AI companion to Player 2.

## Installation

1. Download `LN3Couch_vX.Y.zip` from **[Releases](https://github.com/EugeneErg/LittleNightmares3-LocalCoopMod/releases/latest)**.
2. Open the game folder and go to `SMG031MP\Binaries\Win64` (the folder that contains `LittleNightmaresIII.exe`).
3. Copy the **contents** of the archive's `Win64` folder there: `dwmapi.dll` and the `ue4ss` folder. Replace files if asked.

```text
SMG031MP\Binaries\Win64\
├── LittleNightmaresIII.exe
├── dwmapi.dll        ← from the mod
└── ue4ss\            ← from the mod
```

4. Start the game. The main menu now has a **Co-op** item: the mod is working.

**To uninstall,** delete `dwmapi.dll` and the `ue4ss` folder.

## How to play

1. In the main menu, open **Co-op** and turn on Player 2. You can also do it later from the pause menu or with **F9**.
2. Start or load a single-player game. Player 2 joins as soon as both heroes are on screen.
3. The first time, run gamepad detection in the Co-op menu and press **A** on Player 2's controller.
4. Play. Player 2 uses the game's standard controller layout. Next time just load your save: the mod remembers that you play together.

## Settings

Everything is in the **Co-op** menu (main menu, pause menu or **F9**):

| Option | Values |
|---|---|
| Player 2 | on / off (remembered between sessions) |
| Player 2 controls | gamepad / right side of the keyboard |
| Gamepad #1 belongs to | Player 1 / Player 2 |
| Split | Auto (by where the heroes are) / Horizontal / Vertical / Always horizontal / Always vertical |
| Player 2 buttons | remap Player 2's controls |
| Hints | both players / as in the game |
| Gamepad buttons | PlayStation / Xbox |
| Language | as in the game / any of the mod's languages |

Settings are stored in `ue4ss\Mods\LN3Couch\settings.lua`. The mod creates it the first time you change a setting; defaults come from `Scripts\config.lua`. Updating the mod keeps your settings.

## How it works

LN3Couch is a Lua mod running on [UE4SS](https://github.com/UE4SS-RE/RE-UE4SS). It does not change any game files.

```text
Before:  Player 1 ─ PlayerController ─ hero 1
                    AI controller    ─ hero 2 (companion)

After:   Player 1 ─ PlayerController 1 ─ hero 1
         Player 2 ─ PlayerController 2 ─ hero 2   (AI controller suspended)
```

- A second local player is created inside the running game and takes over the companion hero. From then on the game's own input, abilities and interactions work for Player 2.
- Split screen uses the engine's native two-player viewports. To put each player on their own side, the mod orders the two local players so the engine draws them in the right halves. Gamepads stay with their players.
- In the level with two overlaid worlds, the game composites the second world inside the doll's light correctly only into the half drawn first (left/top). The holder of the doll goes first, and a small native helper (`ue4ss/Mods/LN3Couch/native/ln3couch_tw.dll`, source next to it) composites the second world only there and swaps where the finished halves are shown, so each player still sees their half on their side.
- On the shared screen, Player 2's hero is added to the game camera as a point of interest, so the camera's own logic frames both players.
- Player 2's split-screen camera reproduces the game's room cameras: the hero's position in the room maps to the camera's position, with the designer-set angles and limits.
- Level scripts are written for one player: "the player's hero stepped into a trigger, change the player's camera". The game decides who "the player" is by who is not AI-controlled, so in co-op such events also fire for Player 2's hero and change Player 1's camera. When a level event fired by Player 2's hero changes Player 1's camera, the mod puts Player 1's camera back; the event itself (doors, falling debris) still happens.
- For boosts the mod briefly hands the giving hero to the game's AI, which knows how to perform the boost, and gives it back as soon as the boost ends.
- In single-player, every enemy asks the game for "player 0" to check whether someone is in grab range, and that is always Player 1's hero. While an enemy chases Player 2, the mod answers that question with Player 2's hero, so the game itself grabs whoever is being chased.
- Bow targets count only if they are on screen, and for the game the screen is Player 1's camera. While Player 2 aims on a split screen, targets visible in Player 2's half skip that check, and the game picks the target as usual.

## Compatibility

Tested on the Steam version of Little Nightmares III, October 2026. A game update can change the internals the mod relies on. If the mod stops working after an update, please open an issue.

## Troubleshooting

- **The game starts, but the mod does not load** (no `ue4ss\UE4SS.log` after a launch). Check that `dwmapi.dll` and `ue4ss` are directly inside `Win64`, not in `Win64\Win64`.
- **The game does not start with the mod.** In older versions of the mod, open `ue4ss\UE4SS-settings.ini` and set `GuiConsoleEnabled = 0` and `GraphicsAPI = d3d11`: the UE4SS debug window used OpenGL, which can fail on some PCs.
- **Fatal Error, often when the screen splits.** Two views together with ray tracing or DLSS Frame Generation can crash the graphics driver. The mod turns both off while Player 2 is on and does not change your saved game settings. If it still crashes, also turn them off in the game's video settings. To keep them on in co-op, set `coop_ray_tracing = true` or `coop_frame_generation = true` in `settings.lua`.
- **No Co-op item in the menu.** It appears in the main menu and the pause menu a moment after they open. F9 also works.
- **The wrong gamepad controls Player 2.** In the Co-op menu, run gamepad detection and press A on Player 2's controller, or switch "Gamepad #1 belongs to".
- **Something broke.** Please attach `ue4ss\UE4SS.log`, `ue4ss\Mods\LN3Couch\trail.txt`, `trail_prev.txt` (the previous launch) and, after a crash, the newest folder from `%LOCALAPPDATA%\LittleNightmaresIII\Saved\Crashes`.

## Reporting bugs

[Open an issue](https://github.com/EugeneErg/LittleNightmares3-LocalCoopMod/issues/new/choose) and include what you did, what happened and the log files listed above. Videos help a lot.

## Links

- [LN3Couch on Nexus Mods](https://www.nexusmods.com/littlenightmares3/mods/24)

## Credits

- **LN3Couch** by [EugeneErg](https://github.com/EugeneErg)
- [paduvi](https://github.com/paduvi): fix for the booster freezing after a boost (#39)
- [sikkirZ](https://github.com/sikkirZ): tutorial hints for both players, vibration and DualSense support, F9 opening the Co-op page, notifications in the game's own font, the mod's translations, Player 2's camera fixes, the two-monitor helper and the video guide (#45)
- [UE4SS](https://github.com/UE4SS-RE/RE-UE4SS), MIT license (included in `ue4ss/LICENSE`)

## Disclaimer

Unofficial fan-made modification. Not affiliated with or endorsed by Bandai Namco Entertainment or Supermassive Games. Little Nightmares is a trademark of its respective owners. You need a legitimate copy of the game. Use at your own risk.

---

If LN3Couch let you play with someone you love, **⭐ star the repo**. It really helps other people find it.
