# MRK Racing — Browser Edition

A Unity-independent Three.js racing prototype in this folder.

## Run and test on a phone
Serve this folder with GitHub Pages or another static web server. A modern WebGL-capable browser and internet access are required for Three.js, the car model, HDRI and texture downloads.

For a quick phone test, open the deployed GitHub Pages site in Chrome, rotate the phone to landscape, wait for the scene to load, then hold GAZ to accelerate. Use the left/right arrows to steer, FREN to slow down, drag on the open scene to orbit the chase camera, and pinch to zoom. CAM resets the camera; pause opens resume/restart.

This is the browser prototype only. It is not the Unity project and does not produce an Android APK. Actual phone rendering, asset downloads, touch behavior and performance still need to be checked on-device.

## Controls
- Mobile: touch steering, gas and brake buttons; drag to orbit the chase camera; pinch to zoom.
- Desktop: WASD or arrow keys; drag to orbit; mouse wheel to zoom.
- CAM resets the camera. Pause menu includes resume and restart.

## Visual assets and licenses

### Vehicle
- Asset: Car Concept GLB
- Creator: Eric Chadwick; owner: Darmstadt Graphics Group GmbH
- Official source: https://github.com/KhronosGroup/glTF-Sample-Assets/tree/main/Models/CarConcept
- Direct GLB: https://raw.githubusercontent.com/KhronosGroup/glTF-Sample-Assets/main/Models/CarConcept/glTF-Binary/CarConcept.glb
- License: CC BY 4.0. Attribution is required: https://creativecommons.org/licenses/by/4.0/
- The source model began as a public-domain concept-car model by Unity Fan and was optimized and converted by the Khronos sample-assets contributors.

### Track surface
- Asset: Asphalt 01 PBR texture set (diffuse, normal, roughness and ambient occlusion)
- Publisher: Poly Haven — https://polyhaven.com/a/asphalt_01
- License: CC0 1.0 — https://polyhaven.com/license
- Public mirror: https://github.com/pocketagent98-ai/realistic-racing-pack/tree/main/assets/pbr_materials/asphalt_01

### Environment lighting
- Asset: Studio Small 09 HDRI
- Publisher: Poly Haven
- License: CC0 1.0 — https://polyhaven.com/license
- Source: https://polyhaven.com/a/studio_small_09

## Race flow

- A 3-2-1 countdown starts each race and resets the player car and lap timer.
- The three-lap prototype displays a finish screen with the completed race time and a one-tap restart.
- This is still an early prototype: the current oval lap detection is angle-based, and AI opponents, proper checkpoint validation, and a fully modeled circuit remain planned.

## Current status
This is a separate browser prototype, not a Unity build or Android APK. GitHub Actions checks JavaScript syntax and required asset references. Real rendering, controls, performance and model orientation still require testing in a browser on the target phone.


## 3D asset credits

- Environment models (`decoration-forest.glb`, `decoration-tents.glb`): [Kenney Starter Kit Racing](https://github.com/KenneyNL/Starter-Kit-Racing), CC0 1.0.
- Player car: [Spectral GT RS](https://github.com/JaronKBragg7337/spectral-gt-rs), CC0 1.0.
- Track surface PBR textures: [Realistic Racing Mega Pack](https://github.com/pocketagent98-ai/realistic-racing-pack), Poly Haven source assets, CC0 1.0.
- Lighting HDRI: Poly Haven, CC0.
