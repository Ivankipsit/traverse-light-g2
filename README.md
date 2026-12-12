# Traverse Light (v0)

Small Unity game: aim a light at enemies walking a path. Destroy the wave before any reach the end.

**Controls:** hold mouse/finger to turn the light on, drag to aim. Lit enemies turn yellow and take damage.

## What you need

1. [Unity Hub](https://unity.com/download) (free)
2. A **Unity 6 LTS** editor (Hub → Install Editor → LTS).  
   This project asks for **6000.0.58f2**; if Hub offers a nearby 6000.0 LTS, that is fine.
3. When installing the editor, enable **Android Build Support** (and the SDK/NDK/OpenJDK checkboxes Hub shows) if you want to export a phone build later.

## Open and play (Editor)

1. Open **Unity Hub** → **Projects** → **Open** → choose this folder (`traverse-light-g2`).
2. Wait for Unity to import (first open can take a few minutes).
3. Open scene `Assets/Scenes/Main.unity` if it is not already open.
4. Press the **Play** button at the top of the Editor.
5. Hold-click and drag to aim the light. Clear all enemies to win; if one reaches the green goal, you lose — press **Restart**.

## Export Android (APK or AAB)

Do this on your machine after Android Build Support is installed:

1. In Unity: **File → Build Settings**.
2. Select **Android** → **Switch Platform** (wait for it to finish).
3. **Player Settings** (button in Build Settings):
   - **Company Name** / **Product Name** as you like
   - **Package Name** is already `com.traverse.lightg2`
   - **Minimum API Level** 24+
4. For a quick test build: leave **Build App Bundle (Google Play)** unchecked → **Build**, pick a folder, save an `.apk`.
5. For Play Store upload: check **Build App Bundle** → **Build** to make an `.aab`.
6. Install the APK on a device (USB debugging) or emulator to try it.

Signing: debug builds work for your own testing. Store release needs a keystore (Unity can create one under Player Settings → Publishing).

## Project notes

- Placeholder colored shapes only (no final art).
- One level / one enemy wave.
- Package id: `com.traverse.lightg2`

### Later (not in v0)

More levels, enemy types, light upgrades, juice/audio, store listing polish.
