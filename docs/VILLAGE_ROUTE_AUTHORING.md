# Village route authoring pipeline

This pipeline protects the game's geography from invented shortcuts. The target remains the user's Yemeni mountain village at الهجر بني الطربي, including the previously described mosque, stone houses, terraces, trees, utility poles, water pipe, rock formation, and south valley.

## Create the route data asset

In Unity, use **Assets > Create > UGCS > Village Route Definition**. The asset is created under `Assets/Game/World/`.

Enter route points in order, using local positions relative to the eventual village-world root. Set each point's road width and mark stops. Add named landmarks and concise visual notes. Keep the route's coordinate frame consistent with the terrain and village root.

## Reference-tracing rule

Do not enable `Traced From User Reference` until the actual user-marked route image is available and its path has been traced. The previous verbal description and approximate sample points are not sufficient to claim an exact trace. Until then, the route asset is a data container only and must not be used to present a finished road.

The editor command **Tools > UGCS > Validate Selected Village Route** checks point count, duplicate points, road widths, provenance flag, and landmark presence. Passing this check validates data structure only, not geographic accuracy.

## Road and terrain implementation contract

A later scene builder should consume this route asset to generate a smooth road mesh with a controllable width, shoulders, terrain blending, and collision mesh. It must preserve point order and stop locations. The southern valley edge and northern gentler slope should be authored from terrain references, not guessed from a flat plane.

Landmark entries are placement metadata. They do not create final architectural or natural 3D assets. Each house, mosque, tree, pole, pipe, and rock still requires a suitable authored model/material and visual review.

## Current verification boundary

This commit adds route data and Unity editor authoring/validation tools only. No Unity Editor execution, terrain generation, exact route trace, village scene, 3D asset creation, or Android build has been performed here.
