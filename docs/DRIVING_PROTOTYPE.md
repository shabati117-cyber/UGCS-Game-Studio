# UGCS Driving Prototype

The runtime currently includes three reusable starter components:

- `UGCSArcadeVehicleController`: applies basic Rigidbody acceleration, braking, steering and handbrake drag.
- `UGCSVehicleCameraFollow`: smooth third-person follow camera.
- `UGCSVehicleAppearance`: applies body, optional roof and optional stripe colors through MaterialPropertyBlock.

## Basic scene wiring
1. Create a vehicle root with a Rigidbody and a collider.
2. Add `UGCSMobileDriveInput` and `UGCSArcadeVehicleController` to the root.
3. Assign a camera and add `UGCSVehicleCameraFollow`; set its target to the vehicle root.
4. Add body/roof/stripe renderers to `UGCSVehicleAppearance`.
5. Connect on-screen UI pointer down/up events to the input press/release methods. Steering UI should call `SetSteering(-1..1)` and reset to zero on release.

## Prototype limits
This is a simple arcade Rigidbody prototype. It does not include WheelColliders, suspension, tire friction curves, gearbox, engine audio, damage, wheel animation, terrain-aware traction or a finished mobile HUD. Tune Rigidbody mass, drag, collider geometry and force values in a real Unity scene. It has not yet been compiled or play-tested in Unity.
