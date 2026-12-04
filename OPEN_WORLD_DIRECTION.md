# MRK Racing — Open-World Direction

## Product direction
The intended experience is an open-world driving game inspired by the broad design goals of Forza Horizon: free roaming, scenic roads, varied regions, discoverable events and a polished driving experience. This is an inspiration reference, not a claim of equivalence in production quality or content.

## Important distinction
The current Three.js oval circuit is an early driving/handling prototype only. It is not the intended final world layout. Do not treat the oval circuit as the finished game design.

## Target experience
- Free-roam map with connected roads rather than a single closed circuit.
- Distinct regions: mountain passes, forest roads, coastal highway and a compact town.
- Scenic roadside details, terrain elevation, bridges, road signs, barriers and landmarks.
- Realistic vehicle presentation: detailed licensed 3D models, PBR materials, reflections, wheel rotation and vehicle audio.
- Third-person chase camera with mobile touch controls and camera orbit/zoom.
- Discoverable race events, time trials and speed challenges.
- Day/night and weather are later milestones, after the core map and driving are stable.

## Development order
1. Stabilize vehicle model loading, scale/orientation, wheels, steering, braking and camera.
2. Replace the temporary oval with a small connected free-roam road area.
3. Build the first scenic region with terrain, trees, rocks, guardrails and landmarks.
4. Add event start points, checkpoints and a simple race flow.
5. Optimize draw calls, shadows, texture sizes and frame rate for Android browsers.
6. Expand the map and add weather/time-of-day systems.

## Honest status
The browser prototype is not yet an open-world game, and it has not been verified on a physical Android device. Visual assets are loaded from external sources, so their availability and CORS behavior must be tested in the browser. The Unity project and Android APK remain separate work.
