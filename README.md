# SHADOWS OF ELDORIA

A Unity 2D fantasy action RPG project targeting Android first, with PC support planned.

## Current status

This repository now contains a Unity project skeleton, gameplay scripts, RPG-system scaffolding, a runtime-generated demo arena, mobile touch controls, a local save system, and a GitHub Actions Android build workflow.

**This is an early playable-prototype foundation, not a finished commercial RPG.** It has not yet been compiled or verified in the Unity Editor, and no APK has been produced. The demo currently uses simple colored placeholder shapes rather than final pixel art.

## Open the project

Open the repository root directly in Unity Hub. The baseline Editor version is Unity 6000.0.30f1. Allow Unity to resolve packages and compile scripts. The Editor setup utility creates `Assets/Scenes/EldoriaDemo.unity` and adds it to Build Settings.

## Prototype controls

- Move: A/D or left/right arrow keys.
- Jump: Space or on-screen JUMP.
- Dodge: Left Shift or on-screen DODGE.
- Attack: left mouse button or on-screen ATTACK.
- Mobile: virtual joystick and touch buttons.
- SAVE / LOAD: on-screen local save controls.

## Included systems

- Player movement, jumping, dodge, health and melee attack.
- Basic pursuing enemy with contact damage, XP, item and quest rewards.
- Runtime-generated test arena and smooth camera follow.
- Mobile virtual joystick and action buttons.
- Experience and level progression.
- Stack-based inventory, item definitions and crafting recipe framework.
- Quest tracking and quest giver scaffolding.
- Dialogue sequence framework and boss health phases.
- JSON save/load foundation.
- Unity Editor menu for demo setup and Android APK build.
- GitHub Actions workflow for cloud Android builds.

## Build

### Unity Editor
Install Unity 6.0.30f1 with Android Build Support, Android SDK & NDK Tools, and OpenJDK. In Unity, use **Eldoria → Build Android APK**. The output is `Builds/Android/SHADOWS_OF_ELDORIA.apk`.

### GitHub Actions
See [Documentation/ANDROID_BUILD.md](Documentation/ANDROID_BUILD.md). The cloud workflow requires a valid `UNITY_LICENSE` repository secret. The workflow cannot build without a valid Unity license.

## Documentation

- [Project status](Documentation/PROJECT_STATUS.md)
- [Development roadmap](Documentation/ROADMAP.md)
- [Unity scene setup](Documentation/SCENE_SETUP.md)
- [Android build instructions](Documentation/ANDROID_BUILD.md)

## Story direction

Eldoria was protected by five ancient crystals. When the Shadow Emperor shattered the seal, darkness spread across the kingdoms. Kael, a young warrior marked by ancient magic, must uncover the truth and restore the crystals.

Planned regions include Eldoria Kingdom, Whispering Forest, Frozen Mountains, Ashen Desert, Cursed Swamp and the Darklands.
