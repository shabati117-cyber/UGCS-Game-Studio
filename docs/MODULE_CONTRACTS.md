# Module Contracts

## Runtime entry point
A bootstrap scene may contain one `UGCSRuntime`. Duplicate instances destroy themselves. Game scenes should not create additional persistent runtime objects.

## Driving input
Vehicle controllers consume `UGCSDriveInputFrame`; they do not read UI buttons directly. The mobile adapter exposes normalized steering (-1 to 1), throttle (0 to 1), brake (0 to 1), and handbrake state.

## Save data
Save models must use Unity `JsonUtility`-compatible serializable fields. Slot names are restricted to letters, digits, underscore and hyphen. Format version is checked on load. The helper retains a previous save as a backup before replacing it; recovery UI is a later feature.

## Vehicle catalogue
Vehicle definitions are ScriptableObject assets. The catalogue stores a stable ID and display name, plus capability flags for separate roof color and side stripe. It does not imply that a 3D model or vehicle physics is already included.
