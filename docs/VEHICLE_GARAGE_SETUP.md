# Vehicle garage and customization setup

The garage controller presents a rotatable 3D preview and hands the selected vehicle to the existing runtime vehicle selector. It does not create vehicle models: the catalog must contain authored vehicle prefabs.

## Scene setup

1. Create a Garage UI scene or panel and add `UGCSVehicleGarage` to a manager GameObject.
2. Assign the `UGCSVehiclesCatalog` asset.
3. Assign the existing `UGCSVehiclesSelection` service.
4. Create a preview display root and a child transform for the preview spawn. Assign both.
5. Assign the actual vehicle drive spawn transform to `Drive Spawn Point`.
6. Add UI buttons for each catalog ID and connect them to `PreviewVehicle(string)`.
7. Connect a drag handler to `RotatePreview(float)`, passing horizontal pointer delta.
8. Connect color controls to `SetBodyColor(Color)`, `SetRoofColor(Color)`, `UseBodyColorForRoof()`, and `SetSideStripe(Color, bool)`.
9. Connect the "Enter Drive" button to `EnterDrive()`.

The preview controller disables the arcade driving controller, makes rigidbodies kinematic, and disables colliders so the displayed vehicle does not fall or interfere with the scene. The driving selection service instantiates a fresh prefab for gameplay.

## Vehicle-specific catalog setup

- Land Cruiser 40: enable separate roof color in its definition and assign body and roof renderers on `UGCSVehicleAppearance`.
- Land Cruiser 60: enable side stripe support and assign the stripe renderer(s). Use the stripe toggle to show or hide it.
- Pickup 70: assign body renderers and leave roof/stripe options disabled unless the actual model supports them.

Use distinct, correctly authored prefabs. A vehicle entry without a prefab is not selectable. A model must be visually inspected before it is considered production quality.

## Current UI integration boundary

The garage exposes public methods intended for Unity UI Button/Slider and a drag event bridge. A project-specific visual layout, color-picker widgets, vehicle thumbnails, and pointer-drag adapter still need to be assembled in the Unity scene. No Unity scene or prefab is included by this code change.

## Verification boundary

Repository CI does not compile Unity C# assemblies. The garage controller has not yet been imported or run in Unity. Test preview rotation, material property blocks, spawn handoff, and Android touch behavior in the Unity Editor and on device.
