# MRK Racing — Unity Android Racing Project

MRK Racing is an original mobile racing game project targeting Android landscape.

## Current development status
This repository currently contains the first Unity C# gameplay foundation:
- WheelCollider-based vehicle controller
- Hold-to-drive touch controls (left, right, throttle, brake)
- Third-person follow camera with touch orbit and pinch zoom
- Android landscape bootstrap and editor build helper

**This is not yet a finished playable game or an APK.** A Unity scene, licensed vehicle model, track/world assets, UI layout, audio, and device testing are still required.

## Recommended technology and visual direction
- Unity 6 with Universal Render Pipeline (URP), configured for Android
- PBR materials for car paint, glass, rubber, road and environment
- High-detail licensed 3D vehicle with separate wheel meshes
- Detailed track geometry, road markings, terrain and foliage
- Reflection probes, baked lighting where practical, controlled post-processing
- Mobile performance target: stable 30–60 FPS depending on device capability

## Asset and design sources
Only import assets whose license explicitly permits the intended use. Suitable sources:
- Unity Asset Store: https://assetstore.unity.com/
- Poly Haven (CC0 HDRIs, textures and models): https://polyhaven.com/
- Quaternius (free game assets; check each asset's license): https://quaternius.com/
- Sketchfab downloadable models: https://sketchfab.com/ (check each model's license individually)

Do not assume that a free download is automatically licensed for redistribution or commercial use. Record the asset name, creator, source URL and license in `ASSET_CREDITS.md`.

## Setup
1. Install Unity 6 LTS with Android Build Support, Android SDK & NDK Tools, and OpenJDK.
2. Create a new **3D URP** project in Unity Hub.
3. Copy this repository's `Assets` folder into the project.
4. Set Active Input Handling to **Both** if using keyboard fallback in the editor.
5. Use `MRK Racing → Configure Android Landscape` in the Unity menu.
6. Import a licensed drivable vehicle model with separate wheel meshes.
7. Add a Rigidbody, four WheelColliders, VehicleController and DriveInputAggregator to the car root; assign all wheel references.
8. Create four UI buttons and attach HoldDriveInput to each; set its action and input reference.
9. Add FollowCamera to Main Camera and assign the car root as target.
10. Build and test on the target Android phone; tune suspension, friction and quality settings.

## Planned milestones
1. Complete scene and drivable test track
2. Integrate licensed realistic car and PBR materials
3. Mobile HUD, menus, sound and camera polish
4. Performance tuning and Android device testing
5. Release candidate APK

No completion date can be guaranteed until the actual assets, target phone and testing feedback are known.


## Estimated schedule (planning estimate, not a guaranteed release date)
- **Current foundation:** completed in this pass — mobile hold controls fixed, Unity package/project metadata added, asset-credit notes and roadmap written.
- **Playable prototype:** estimate 1–2 weeks of focused development after a Unity editor setup, a suitable licensed car model and a basic track are available.
- **Polished mobile build:** estimate 4–8+ weeks, including art integration, handling tuning, menus/audio, optimization and repeated Android device testing.

These are development estimates, not a promise of an automatic background build. Work can only be considered finished after the Unity project is opened, imported assets are assigned, the scene is tested and an APK is built and tested on a device.
