# MRK Racing — Asset Sources & Licenses

This file records candidate visual assets researched for the project. A source listed here is **not yet imported into the repository** unless the status explicitly says imported.

## Vehicle candidate
- Asset: Sport Car Free
- Publisher: A ALIyerEdon
- Source: https://assetstore.unity.com/packages/3d/vehicles/sport-car-free-304754
- Store listing: free; 24,000-triangle normal model, 3 LOD levels, 2048 texture, 8 materials; lists Unity 6.0.68f1 and URP compatibility.
- License: Standard Unity Asset Store EULA (check the current terms in the Asset Store account before use).
- Intended use: main player vehicle after import, material conversion and WheelCollider setup.
- Status: candidate selected; not downloaded/imported by this repository automation.

## Environment materials and lighting
- Source: https://polyhaven.com/
- License: CC0 according to the publisher's license page: https://polyhaven.com/license
- Intended use: PBR asphalt/rock/ground textures and HDRI lighting.
- Status: source selected; individual assets still need to be selected, downloaded and imported.

## Visual pipeline
- Unity 6 + URP; PBR materials; baked lighting where suitable; reflection probes; LODs; mobile-specific shadow and reflection settings.
- Mobile optimization reference: https://docs.unity.cn/6000.2/Documentation/Manual/urp/configure-for-better-performance.html

## Rule
Do not add assets with unclear redistribution rights. Keep original creator, source URL and license details for every imported asset. Free-to-download does not automatically mean public-domain or redistributable.


## Browser prototype vehicle model
- Asset: Car Kit 3.1 — `race.glb`
- Creator: Kenney — https://www.kenney.nl
- Source repository: https://github.com/Arslan12216775/kenney_car-kit
- Source file: https://github.com/Arslan12216775/kenney_car-kit/blob/master/Models/GLB%20format/race.glb
- License: CC0 1.0, as stated in the source repository's `License.txt`: https://github.com/Arslan12216775/kenney_car-kit/blob/master/License.txt
- Status: loaded remotely by `web/game.js`; not copied into the Unity Assets folder. A procedural placeholder is used if the remote model fails to load.
- Credit: Kenney (courtesy attribution; CC0 does not require it).
