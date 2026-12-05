// Central catalogue for every external 3D asset used by the browser prototype.
// Keep the license/source notes in README.md in sync with this file.
export const ASSETS = Object.freeze({
  environment: Object.freeze({
    hdri: 'https://dl.polyhaven.org/file/ph-assets/HDRIs/hdr/1k/studio_small_09_1k.hdr'
  }),
  vehicle: Object.freeze({
    model: 'https://raw.githubusercontent.com/JaronKBragg7337/spectral-gt-rs/main/spectral_gt_rs_game_ready.glb'
  }),
  scenery: Object.freeze({
    base: 'https://raw.githubusercontent.com/KenneyNL/Starter-Kit-Racing/main/models/',
    forest: 'decoration-forest.glb',
    tents: 'decoration-tents.glb'
  }),
  asphalt: Object.freeze({
    diffuse: 'https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Diffuse.png',
    normal: 'https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Normal.png',
    roughness: 'https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_Roughness.png',
    ambientOcclusion: 'https://raw.githubusercontent.com/pocketagent98-ai/realistic-racing-pack/main/assets/pbr_materials/asphalt_01/asphalt_01_AO.png'
  })
});
