# MRK Racing — Browser Edition

A Unity-independent Three.js racing prototype in this folder.

## Run and test on a phone

Serve this folder with GitHub Pages or another static web server. A modern WebGL-capable browser and internet access are required for Three.js and the external 3D assets, HDRI and texture downloads.

For a quick phone test, open the deployed GitHub Pages site in Chrome, rotate the phone to landscape, wait for the scene to load, then hold GAZ to accelerate. Use the left/right arrows to steer, FREN to slow down, drag on the open scene to orbit the chase camera, and pinch to zoom. CAM resets the camera; pause opens resume/restart.

This is the browser prototype only. It is not the Unity project and does not produce an Android APK. Actual phone rendering, asset downloads, touch behavior and performance still need to be checked on-device.

## Controls

- Mobile: touch steering, gas and brake buttons; drag to orbit the chase camera; pinch to zoom.
- Desktop: WASD or arrow keys; drag to orbit; mouse wheel to zoom.
- CAM resets the camera. Pause menu includes resume and restart.

## Asset catalogue

External asset URLs are centralized in [assets.js](./assets.js). Update that file when changing an asset source; do not scatter new external asset URLs throughout game.js.

| Use | Asset | Source | Licence |
| --- | --- | --- | --- |
| Player car | Spectral GT RS game-ready GLB | [Source repository](https://github.com/JaronKBragg7337/spectral-gt-rs) | CC0 1.0, per source repository |
| Forest and tents | Kenney Starter Kit Racing GLBs | [Source repository](https://github.com/KenneyNL/Starter-Kit-Racing) | The repository states its included 3D models are CC0 1.0; repository code is MIT |
| Track surface | Asphalt 01 PBR diffuse, normal, roughness and AO textures | [Poly Haven asset](https://polyhaven.com/a/asphalt_01) | CC0 1.0 |
| Environment lighting | Studio Small 09 HDRI | [Poly Haven asset](https://polyhaven.com/a/studio_small_09) | CC0 1.0 |

The Realistic Racing Mega Pack repository is used as a public mirror for the asphalt texture files. Its repository-level MIT licence applies to its tooling and documentation, not automatically to every downloaded asset. The pack's asset credits identify the Asphalt 01 textures as Poly Haven CC0 assets. See its [asset credits](https://github.com/pocketagent98-ai/realistic-racing-pack/blob/main/assets/CREDITS.md) and [licence note](https://github.com/pocketagent98-ai/realistic-racing-pack/blob/main/LICENSE).

The current player model is Spectral GT RS. The earlier Car Concept attribution text has been removed because that is not the model currently loaded by the game. Keep the upstream licence and source details with any future asset replacement.

## Race flow

- A 3-2-1 countdown starts each race and resets the player car and lap timer.
- The three-lap prototype displays a finish screen with the completed race time and a one-tap restart.
- This is still an early prototype: the current oval lap detection is angle-based. The three AI opponents can choose among five lateral lanes, look for nearby traffic including the player, move toward an open lane, and slow down when no lane is clear. This is a lightweight avoidance and passing prototype, not full vehicle-to-vehicle collision physics or advanced racing strategy. Proper checkpoint validation and a fully modeled circuit remain planned.

## Current status

This is a separate browser prototype, not a Unity build or Android APK. GitHub Actions checks JavaScript syntax, required browser files and centralized asset references. Real rendering, controls, performance and model orientation still require testing in a browser on the target phone.
