# Realism asset acceptance standard

The supplied reference images define the presentation target: detailed 3D vehicles, a vehicle-selection screen, a readable mobile driving HUD, and a believable continuous environment. They are quality references only. The game world remains the user's Yemeni mountain village and its specified route; it must not be replaced with a generic desert or city.

## Vehicle asset acceptance

A vehicle is not production-ready merely because it can move.

- Use a complete authored 3D vehicle mesh with distinct body panels, glass, lights, mirrors, bumpers, grille, tires, rims, and underbody details appropriate to the selected model.
- The cabin must contain visible seats, dashboard, steering wheel, windshield framing, and driver-eye placement before the interior camera is enabled.
- Provide separate exterior and interior camera anchors named `Camera_Exterior` and `Camera_Interior`.
- Separate body and roof material slots for Land Cruiser 40 customization. Land Cruiser 60 must expose its side stripe as an independent material or toggleable mesh. Pickup 70 must expose its body color.
- Use physically based materials and texture maps where available. Avoid flat single-color placeholder materials.
- Include collision geometry suitable for driving. For simulation-grade handling, provide four wheel colliders and a wheel-physics controller; the current Rigidbody arcade controller is explicitly only a prototype.
- Supply mobile-friendly LODs, sensible texture sizes, and compressed textures. Preserve silhouette and key details at gameplay distance.
- Keep model scale, pivot, forward axis, wheel placement, and suspension clearance consistent across the vehicle catalog.

## Environment acceptance

The target environment is the Yemeni mountain village previously described by the user. Required recognizable elements include stone multi-storey houses with arched barred windows, newer flat-roof homes, terraced slopes, dirt roads following the user's marked route, large trees, utility poles, water pipe, the small mosque/minaret, the prominent rock behind the village, and the deep valley to the south.

- The route must be traced from the user's actual marked reference, not approximated from a handful of guessed points.
- Terrain must communicate the steep southern drop and gentler northern slope. A flat plane with scattered props does not pass.
- Houses must use authored architectural meshes/materials and varied but coherent layouts; primitive boxes are not accepted as final buildings.
- Lighting, sky, terrain materials, road surface, vegetation, and ambient detail must form one coherent scene.
- Use occlusion, LODs, baked lighting where appropriate, and mobile profiling to keep performance acceptable.

## UI and driving presentation

- Provide a garage/vehicle selection screen with a large rotatable 3D preview, vehicle name, customization controls, and a clear enter-drive action.
- The in-game HUD should support steering, throttle, brake, handbrake, camera toggle, pause, speed, gear, and fuel/condition indicators where implemented.
- Keep touch targets large enough for a phone and ensure the HUD does not obscure the road.
- Camera transitions must be smooth. An interior view must never be shown as complete when the vehicle cabin is missing.

## Automated structural check

In Unity, select the vehicle prefab root and run:

`GameObject > UGCS > Validate Selected Vehicle Prefab`

The editor quality gate checks required physics/controller components, camera anchors, mesh-renderer count, appearance support, and wheel-collider presence. It is a structural filter only; it cannot judge whether a model looks realistic. Every accepted asset still needs visual inspection and on-device testing.

## Verification boundary

GitHub CI validates repository-level Python tests only. The editor validator has not been run in Unity in this environment. No vehicle model, village scene, Unity compilation, rendered gameplay capture, or Android APK is claimed by this document.
