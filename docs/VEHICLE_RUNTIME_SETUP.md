# Vehicle runtime setup

This guide wires the current reusable vehicle scripts into a Unity test scene. It does not provide a finished vehicle model or a production driving game.

## Required components

Create a vehicle root GameObject and add:

- A Rigidbody.
- A Collider sized to the vehicle's physical body.
- `UGCSMobileDriveInput`.
- `UGCSArcadeVehicleController`.

Assign the input component to the controller's Input field if it is not found automatically. Set the Rigidbody mass and drag for the chosen test vehicle. Keep the center of mass low only after checking that the model's pivot and collider are correctly placed.

## Camera

Add `UGCSVehicleCameraFollow` to the scene camera and assign the vehicle root as its target. The current component is a third-person follow camera only. A separate interior camera mode and camera switching UI are not implemented yet.

## Mobile UI wiring

Connect UI pointer-down and pointer-up events to:

- Throttle: `PressThrottle` / `ReleaseThrottle`
- Brake: `PressBrake` / `ReleaseBrake`
- Handbrake: `PressHandbrake` / `ReleaseHandbrake`

A steering wheel or slider can call `SetSteering(float)` continuously. Call `SetSteering(0)` when the control is released. Reset all input when the vehicle is exited or the driving UI is hidden.

## Current controller boundary

`UGCSArcadeVehicleController` is a basic Rigidbody arcade prototype. It does not yet implement wheel suspension, tire friction curves, differential behavior, realistic gear shifting, or terrain-aware wheel contact. Test braking, reverse, slopes, collision stability and mobile frame rate in Unity before using it as a game vehicle.

## Vehicle appearance and catalogue

Use `UGCSVehiclesDefinition` assets for the catalogue entries and `UGCSVehicleAppearance` for material color assignment. The Land Cruiser body geometry and trim must come from a properly licensed, authored 3D model; these scripts only configure appearance and selection and do not create vehicle meshes.
