# Vehicle catalogue and player settings

## Vehicle catalogue
1. In Unity, create a catalogue with **Assets > Create > UGCS > Vehicles Catalog**.
2. Create one **UGCS > Vehicle Definition** asset per vehicle.
3. Set each definition's stable, unique ID, display name, prefab and supported appearance options.
4. Add definitions to the catalogue in the order they should appear in the selection screen.
5. Add `UGCSVehiclesSelection` to a scene object and assign the catalogue and optional spawn point.
6. Call `TrySelect(vehicleId)` from the future selection UI. A valid prefab is required.

The selection service instantiates the new vehicle before replacing the previous one. The game must connect its mobile input and camera components to the spawned vehicle.

## Mobile settings
`UGCSSettingsService.Load()` returns safe defaults when no valid saved settings exist.
`UGCSSettingsService.Save(settings)` persists version 1 settings in PlayerPrefs.
Supported controls: steering wheel, buttons, or device tilt; sensitivity; inverted look; vibration; camera mode; audio levels; and a quality preset.

## Current limitations
This adds runtime data and selection logic, not finished UI screens or vehicle models. Tilt input requires a device-specific UI/input adapter. Camera mode switching must be wired to the camera rig. Unity compilation and Android device testing are still required.
