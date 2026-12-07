# Initial Unity Scene Setup

These scripts are a code foundation, not a finished playable level. Create a Unity 2D project and follow these steps.

## 1. Player
1. Create a Player GameObject with a SpriteRenderer, Rigidbody2D and a Collider2D.
2. Set Rigidbody2D gravity scale around 3 and freeze rotation Z.
3. Add PlayerController2D, PlayerHealth and PlayerCombat.
4. Add child transforms named GroundCheck and AttackPoint; assign them in the Inspector.
5. Create a Ground layer and assign it to the controller's Ground Layer mask.

## 2. Ground
1. Create platforms with SpriteRenderer and BoxCollider2D or TilemapCollider2D.
2. Set the platforms to the Ground layer.

## 3. Enemy
1. Create an enemy with SpriteRenderer, Rigidbody2D and Collider2D.
2. Freeze Rigidbody2D rotation Z.
3. Add EnemyHealth and EnemyAI.
4. Add an Enemy layer and set that layer in PlayerCombat's Enemy Layers mask.

## 4. Touch controls
Create UI buttons in a Canvas. Configure Button OnClick events:
- Attack button -> PlayerCombat.Attack
- Jump button -> PlayerController2D.Jump
- Dodge button -> PlayerController2D.Dodge

For a movement joystick, call PlayerController2D.SetMoveInput with a value from -1 to 1 while dragging and reset it to 0 on release. The joystick visual/input component still needs to be added.

## 5. Scene and build
Add the scene to Build Settings. Test keyboard controls in the Editor first. For Android, switch Build Settings to Android, configure a landscape orientation and test on a real device.

## Current limitations
This milestone does not yet include art assets, animations, inventory, quests, dialogue, save/load, bosses, audio, procedural dungeons, or a complete mobile HUD. Those are planned follow-up systems.
