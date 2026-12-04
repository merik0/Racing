# MRK Racing — Browser Edition

This is a Unity-independent browser prototype in `web/`. It uses Three.js and a CC0 Khronos Car Concept GLB model and Poly Haven PBR asphalt textures loaded from the original public repository.

## Run
Open `web/index.html` through a static web server (GitHub Pages works once Pages is enabled). The browser needs internet access for the Three.js modules and the GLB model.

## Controls
- Mobile: on-screen steering, gas and brake; drag the scene to orbit the chase camera.
- Desktop: WASD or arrow keys; drag to orbit; mouse wheel to zoom.
- CAM resets the camera. Pause menu includes resume and restart.

## 3D car asset and license
The browser prototype loads `race.glb` from the Kenney Car Kit repository:
https://github.com/Arslan12216775/kenney_car-kit

The repository's `License.txt` identifies the Car Kit as **CC0 1.0**. Kenney states the assets may be used for personal, educational and commercial purposes. Attribution is not required; this project credits Kenney as a courtesy.
- Model: `Models/GLB format/race.glb`
- Creator: Kenney — https://www.kenney.nl
- License: CC0 1.0 — https://creativecommons.org/publicdomain/zero/1.0/

If the remote model cannot load, the demo uses a procedural placeholder car.

## Notes
This is a separate browser prototype, not an APK and not a Unity build. The driving and lap logic are early prototype mechanics and still need browser/device testing.
