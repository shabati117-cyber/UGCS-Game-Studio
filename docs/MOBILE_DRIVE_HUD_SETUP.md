# Mobile driving HUD button setup

This module connects Unity UI pointer events to the existing normalized vehicle input adapter.

## Scene wiring

1. Add `UGCSMobileDriveInput` to the active vehicle root (the same object as, or a child of, the Rigidbody vehicle controller).
2. Assign that input component to the `driveInput` field on each HUD button.
3. Add a Unity UI `Button` or `Image` object for each control and ensure the scene has an `EventSystem`.
4. Add `UGCSMobileDriveButton` to each control and choose its action:
   - `SteerLeft` and `SteerRight`
   - `Throttle`
   - `Brake`
   - `Handbrake`
5. Keep the HUD controls large enough for touch and place them inside the safe area on portrait/landscape layouts as appropriate.

The component uses pointer down to hold a control and pointer up/exit to release it. It does not require wiring Button OnClick events. The controller reads the input adapter each physics step.

## Important integration notes

- Assign the active vehicle's input adapter after a vehicle is spawned; do not keep a reference to a destroyed vehicle.
- Steering is digital left/right in this adapter. A steering wheel or joystick can instead call `SetSteering(-1..1)` continuously.
- This is an input bridge, not a finished visual HUD. It does not create buttons, speedometer graphics, camera icons, or a complete scene automatically.
- Unity import, C# compilation, touch-device testing, and APK build have not been performed in this repository environment.

## Speed display and camera toggle

- Add a Unity UI legacy `Text` label to the HUD and assign it to `UGCSVehicleSpeedometer.speedLabel` on the active vehicle root (which must have a Rigidbody).
- The speedometer displays Rigidbody speed in km/h. It is a live speed readout, not a gear/transmission simulation.
- Add `UGCSVehicleCameraRig` to the camera and assign the vehicle's authored `exteriorAnchor` and `interiorAnchor`. Connect a camera UI Button OnClick to `ToggleCameraMode`.
- Interior view only works when the selected vehicle prefab contains a correctly positioned interior camera anchor. The script cannot create a detailed cabin or camera anchor automatically.

## Automatic binding after vehicle selection

For scenes where vehicles are spawned/replaced at runtime, add `UGCSMobileDriveHudBinder` to the persistent HUD root.

Assign:
- The scene's `UGCSVehiclesSelection` component.
- All five `UGCSMobileDriveButton` components in the `driveButtons` array.
- The scene camera's `UGCSVehicleCameraRig`.
- The HUD speed `Text` label.

When the active vehicle changes, the binder finds its `UGCSMobileDriveInput` and Rigidbody, connects the touch buttons, updates the speed readout, and searches recursively for child anchors named exactly `Camera_Exterior` and `Camera_Interior`.

The actual vehicle prefab must contain those two authored anchor transforms in suitable positions. If they are absent, camera switching cannot provide the intended views. This binder does not generate vehicle models, cabin geometry, camera anchors, or the visual HUD itself.

## Generate the starter HUD from Unity Editor

After opening the project in Unity 6, use the top menu:

`UGCS > Scene > Create Mobile Driving HUD`

The editor tool creates a Screen Space Overlay Canvas, Canvas Scaler, Graphic Raycaster, EventSystem if missing, five touch controls (left/right steering, throttle, brake, handbrake), a speed label, a HUD binder, and a camera rig on the Main Camera.

Then:
1. Assign the scene's `UGCSVehiclesSelection` component to the binder's Vehicle Selection field if one was not found automatically.
2. Ensure every vehicle prefab contains `UGCSMobileDriveInput` and a Rigidbody.
3. Add correctly placed child transforms named exactly `Camera_Exterior` and `Camera_Interior` to each vehicle prefab.
4. Save the scene and test pointer controls in Play Mode before building for Android.

This tool creates UI controls only. It does not create a playable scene, vehicle models, road, terrain, village assets, or Android build.
