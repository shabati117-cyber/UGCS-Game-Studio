# Importing the village terrain from an authored heightmap

The target remains the user's real Yemeni mountain village at الهجر بني الطربي. The importer intentionally does not invent a procedural mountain or substitute a generic desert landscape.

## Heightmap preparation

Prepare a square grayscale heightmap from suitable terrain/reference data. Use a resolution of 2^n + 1, such as 513 x 513 or 1025 x 1025. Black represents the lowest terrain and white the highest. The image must be oriented consistently with the village route and landmark coordinate frame.

For this village, the heightmap must visibly encode the deep southern valley and the gentler northern slope. Do not guess the height profile from the written description alone. Use measured/reference terrain data or a carefully authored map that has been checked against the user's actual location references.

## Unity import

1. Add the heightmap image under the Unity project's Assets folder.
2. Select it in the Project window.
3. In its texture import settings, enable **Read/Write**, then click **Apply**.
4. Select the texture and run **Assets > UGCS > Import Selected Texture As Village Heightmap**.
5. The tool creates a TerrainData asset in `Assets/Game/World/` and a Terrain GameObject in the open scene.

The initial terrain size is 1000 x 250 x 1000 Unity units. Adjust horizontal and vertical scale to match the source data and route coordinates. This is a starting scale, not a claim about surveyed dimensions.

## Alignment with the route

Keep the Terrain, road mesh builder, and village landmarks under one shared world origin. Route points are local coordinates relative to the route builder's transform; terrain placement and scale must be aligned deliberately before road generation. Check the road surface for terrain intersections and floating sections, then adjust terrain blending and road shoulders.

## Validation checklist

- Compare north/south orientation with the reference.
- Confirm the southern valley depth and gentler northern slope.
- Check terrain scale and height exaggeration.
- Verify road points and landmarks against the same coordinate frame.
- Inspect road collision and vehicle clearance in Play Mode.
- Profile on a representative Android device before increasing texture or terrain detail.

## Verification boundary

The importer is an Editor utility and has not been run in Unity here. It requires an authored, readable heightmap image. No terrain asset, village scene, surveyed elevation model, route alignment, or Android build is included or claimed by this code change.
