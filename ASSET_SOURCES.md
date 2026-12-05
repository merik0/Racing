# MRK Racing – Asset Sources

This project is being developed around its existing Unity scenes, scripts, controls, and race flow. External assets are added only after checking the license of the exact pack.

## Approved candidates

- **Kenney Racing Kit** – modular track pieces, barriers, flags, pit-stop and track props. License shown on the publisher's page: Creative Commons CC0. Attribution is not required.
  - Source: https://kenney.nl/assets/racing-kit
  - License/support: https://kenney.nl/support

- **Poly Haven** – PBR surface textures, HDRI skies, and 3D environment assets. The publisher states that its assets are CC0, including commercial use, with no attribution requirement.
  - Source: https://polyhaven.com/
  - License: https://polyhaven.com/license

## Integration rules

1. Keep the current MRK Racing project and its existing scenes and systems.
2. Do not replace the player's current car or race flow without checking compatibility.
3. Prefer mobile-friendly texture sizes, mesh complexity, and material counts.
4. Keep each downloaded pack's original license file alongside the imported assets where practical.
5. Re-check the exact asset page and license before shipping; a website's general license does not automatically cover third-party uploads.

## Current status

The procedural track already creates its road, barriers, edge lines, checkpoint gates, trees, and lamps. This branch adds lightweight red/white kerb meshes to the existing track generator. External packs are documented as candidates; they have not yet been imported into the Unity project.
