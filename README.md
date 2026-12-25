# LAST-SURVIVAL — Beta 0.1

Original Android survival-game project. Stage 1 is the landscape main-menu prototype.

## Stage 1 menu
- Landscape orientation, 1920x1080 reference canvas.
- Original military-survival art direction: armored survivor foreground and industrial battle atmosphere.
- Main actions: Play, Character, Inventory, Shop, Settings.
- Daily reward panel with a local 7-day login streak.
- No exit button, social links, flame/points counter, or pay-to-win purchase actions.
- Shop is cosmetic-only placeholder; no real-money checkout is implemented.

## Open in Unity
Use Unity 2022.3 LTS with Android Build Support and UGUI.
1. Open this repository as a Unity project.
2. Wait for package import.
3. Choose `LAST-SURVIVAL > Build Main Menu Scene`.
4. Open `Assets/Scenes/MainMenu.unity` and press Play.

## Android build
GitHub Actions workflow: Actions → Android Beta APK.
Configure a valid Unity license secret named `UNITY_LICENSE` (and any credentials required by your Unity license type). The workflow must complete successfully before an APK is available as an artifact.

## Scope
Single-player beta first. Gameplay systems, crafting, building, combat, world map, online servers, and full graphics settings are later milestones. This repository does not contain extracted proprietary Oxide assets; Oxide is a reference for broad layout and feel only.
