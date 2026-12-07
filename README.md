# SHADOWS OF ELDORIA

A 2D fantasy action RPG foundation targeting Android first, with PC support planned.

## Current status

This repository is the starting point for the Unity 2D project. It is **not yet a complete game or installable APK**. The first milestone is a playable vertical slice: one hero, one small region, basic combat, enemies, pickups, and mobile controls.

## Target design

- Side-scrolling 2D action RPG with exploration and roguelite dungeons.
- Handcrafted pixel-art fantasy atmosphere.
- Hero: Kael, a young warrior marked by ancient magic.
- Regions planned: Eldoria Kingdom, Whispering Forest, Frozen Mountains, Ashen Desert, Cursed Swamp, and Darklands.
- Five ancient crystals and a story centered on the return of the Shadow Emperor.
- Progression through equipment, skills, quests, crafting, NPCs, bosses, and exploration.

## Planned milestones

1. **Playable core:** movement, jump, dodge, health, melee combat, one enemy.
2. **First region:** tilemap, platforms, checkpoints, collectibles, basic NPC interaction.
3. **RPG systems:** inventory, equipment, XP, quests, dialogue, save/load.
4. **Content:** more enemies, bosses, regions, dungeons, crafting and survival.
5. **Mobile polish:** touch controls, UI scaling, performance and Android build pipeline.

## Unity setup

Create a Unity 2D project (preferably with the Universal Render Pipeline), then copy the contents of `Assets/` into the project's `Assets/` folder. Add the scripts to GameObjects as described in `Documentation/SCENE_SETUP.md`.

Recommended baseline: a current Unity LTS release with the 2D packages installed.

## Controls (initial prototype)

- Move: A/D or left/right arrow keys.
- Jump: Space.
- Dodge: Left Shift.
- Attack: left mouse button.

Mobile touch buttons will call the public input methods in the player scripts.

## Build note

An Android APK must be built by Unity on a supported build machine or cloud build runner with the Android Build Support modules and a valid signing setup. Source files in this repository alone are not an APK.
