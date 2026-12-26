# Vehicle camera rig: interior and exterior

`UGCSVehicleCameraRig` switches one Unity Camera between two authored transforms on a real vehicle prefab. It does not create a cabin, dashboard, mirrors, or vehicle model.

## Prefab setup

1. On the vehicle prefab, create an empty child named `Camera_Exterior` and position it behind and above the vehicle. Rotate it toward the vehicle's forward direction / desired chase view.
2. Create another empty child named `Camera_Interior` at the driver's eye position, facing through the windshield.
3. Add `UGCSVehicleCameraRig` to the active Camera object.
4. Drag the two child transforms into `Exterior Anchor` and `Interior Anchor`.
5. Keep the Camera object active. The rig moves and rotates it smoothly to the selected anchor.
6. Connect a mobile UI Button's `OnClick` event to `UGCSVehicleCameraRig.ToggleCameraMode()`.

## Saved preference

The rig reads `cameraMode` from `UGCSSettingsService` on startup and writes either `first_person` or `third_person` when the user switches. If the saved mode's anchor is not assigned, the rig safely uses its configured default mode / available anchor instead of fabricating a view.

## Required quality gate

The interior view is only credible when the vehicle prefab contains a finished cabin with steering wheel, dashboard, seats, windshield framing, and appropriate visibility. The exterior view requires a complete vehicle mesh and authored camera anchor. This script is camera plumbing, not a substitute for those 3D assets.

## Current verification boundary

The repository's Python CI can validate repository-level tests and source conventions. It does not import Unity, compile C# assemblies, render the camera transition, or produce an Android APK. Those checks still require opening the project in the matching Unity editor and testing on a device.
