# Android build checklist

The repository now contains an auto-generated demo scene workflow and an Editor build menu. The project still needs to be opened and compiled in the Unity Editor before an APK can exist.

## Open the project
1. Install Unity 6.0 LTS (the repository baseline is Unity 6000.0.30f1).
2. During installation, include **Android Build Support**, **Android SDK & NDK Tools**, and **OpenJDK**.
3. Clone this repository or download it as a ZIP and open its root folder in Unity Hub.
4. Wait for package import and script compilation. The Editor setup script creates `Assets/Scenes/EldoriaDemo.unity` and adds it to Build Settings.

## Test the demo
- Open `Assets/Scenes/EldoriaDemo.unity`.
- Press Play.
- Desktop test controls: A/D or arrow keys to move, Space to jump, Left Shift to dodge, left mouse button to attack.
- On a touchscreen, use the virtual joystick and ATTACK / JUMP / DODGE buttons.
- The SAVE button writes a local JSON save to Unity's persistent data folder.

## Build the APK
1. Select **Eldoria → Build Android APK** from the Unity menu.
2. If Unity asks to install Android modules, install them and retry.
3. The output path is `Builds/Android/SHADOWS_OF_ELDORIA.apk`.
4. For a public release, configure a secure keystore in Player Settings and test the APK on multiple Android devices.

## Current prototype scope
The runtime demo uses simple generated colored shapes so the gameplay code can be tested before final art is produced. It is not yet the full content described in the game design: finished pixel art, animations, complete menus, story missions, bosses, all regions, crafting, audio and balanced progression remain future milestones.

## Phone-only limitation
Unity Editor is a desktop application. A GitHub repository can hold the project source, but an Android phone alone cannot run the Unity Editor or produce a verified APK using this repository. A supported cloud build runner or a computer with Unity and Android modules is required.

## Optional GitHub Actions cloud build

A manual/automatic GitHub Actions workflow is included at `.github/workflows/build-android.yml`.

Before it can build:
For a **Unity Personal** license:
1. On a computer with Unity Hub, sign in to the Unity account and open **Unity Hub → Preferences → Licenses**.
2. Use **Add → Get a free Personal license** and complete activation. Make sure Unity creates the `.ulf` license file.
3. In GitHub, open this repository's **Settings → Secrets and variables → Actions**.
4. Add these repository secrets:
   - `UNITY_LICENSE` — the complete contents of the `.ulf` license file.
   - `UNITY_EMAIL` — the email address for the Unity account.
   - `UNITY_PASSWORD` — the Unity account password.
5. Open **Actions → Build Android APK → Run workflow**.
6. When the run succeeds, download the `SHADOWS-OF-ELDORIA-Android-APK` artifact from that run.

For a **Unity Pro/Plus** license, add `UNITY_EMAIL`, `UNITY_PASSWORD`, and `UNITY_SERIAL` (the serial key) instead. Do not share these values in chat or commit them to the repository.

The workflow cannot bypass Unity licensing. Without the appropriate private GitHub secrets, the cloud build will stop before compiling the game. GameCI's current instructions are at https://game.ci/docs/github/activation/. Do not publish the license file or put it in the repository.
