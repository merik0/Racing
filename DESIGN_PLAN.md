# MRK Racing — Visual Direction & Production Plan

## Art direction
Original realistic mobile racing game. Premium street-racing presentation, not a copy of another game's protected assets.

- Camera: third-person chase camera, touch orbit, pinch zoom, subtle speed response.
- Car: detailed sports coupe/supercar model, separate wheel meshes, PBR paint, glass, rubber and metal.
- Road: asphalt material with roughness variation, lane markings, barriers, curbs and roadside detail.
- Environment: coastal/mountain route with terrain, rock formations, trees and distant atmospheric scenery.
- Lighting: URP physically based materials, reflection probes, baked lighting where practical, restrained bloom and color grading.
- Interface: landscape HUD, large speed readout, compact gear/status area, touch steering and throttle/brake controls.

## Performance target
Aim for stable 30 FPS first, then test a 60 FPS profile on capable devices. Resolution scale, shadows, anti-aliasing, reflection quality and foliage density must be profiled on the actual phone. Visual quality must not be promised before device testing.

## Milestones and estimates
Planning estimates for one developer with suitable assets; not guaranteed delivery dates.

1. Project foundation and input/camera scripts — 1–2 days.
2. First drivable scene and graybox test route — 2–4 days.
3. Vehicle model, materials and realistic environment integration — 4–10 days, depending on asset availability and licensing.
4. HUD, menus, audio and race flow — 3–6 days.
5. Android optimization, device testing and fixes — 3–7 days.

Estimated first playable prototype: about 1–2 weeks after the Unity project, compatible assets and target-device testing are available.
Estimated polished first release candidate: about 3–5 weeks. This can take longer if custom 3D modeling, animation or performance fixes are needed.

## Asset and license policy
Use original or properly licensed assets only. Record every imported asset's title, creator, source and license in ASSET_CREDITS.md. Do not redistribute assets unless their license permits it.