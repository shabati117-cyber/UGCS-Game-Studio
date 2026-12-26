# Authored village landmark assets

The village scene must be assembled from real authored 3D assets, not generated primitive stand-ins. This catalog/placer workflow keeps missing assets visible as missing rather than silently substituting cubes or capsules.

## Create the catalog

In Unity, choose **Assets > Create > UGCS > Village Landmark Catalog**. Add one entry for each available authored prefab and select its landmark kind:

- Mosque / small minaret
- Stone multi-storey house
- Modern flat-roof house
- Terraced retaining structure
- Large tree
- Utility pole
- Water pipe
- Rock formation
- Valley edge marker (only if a suitable authored visual asset is needed)

Assign the prefab, display name, orientation correction, and scale correction. Prefabs must contain visible mesh renderers and use suitable materials. Houses should include the characteristic stone construction and arched barred windows where applicable.

## Place landmarks

Add `UGCSVillageLandmarkPlacer` to the village world root. Assign the route definition and landmark catalog. Set the placement root to the shared village coordinate frame. If terrain alignment is enabled, ensure the terrain collider is included in the terrain mask and that the raycast starts above the highest terrain point.

Use **Place Authored Village Landmarks** from the component context menu. The route must pass its provenance validation first. Any landmark without a matching prefab is logged and skipped. The tool never creates primitive substitutes.

## Quality and performance

Review each placement in Scene and Game views. Check scale against doors, roads, and vehicles; inspect collisions; add LODs to complex assets; use mobile-appropriate texture sizes and material counts; and test frame time on Android. Do not mark the village as visually complete until the mosque, representative stone houses, road edges, terraces, and major natural landmarks are recognizable in a gameplay capture.

## Verification boundary

These files add a prefab catalog, structural validation, and placement utility. They do not include the actual mosque, houses, trees, poles, pipes, rocks, terrain, or route reference image. Unity execution and Android profiling remain required.
