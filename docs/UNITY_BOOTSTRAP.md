# Unity project bootstrap

This repository now includes the minimum Unity project markers needed for Unity Hub to recognize the repository as a Unity project:

- `ProjectSettings/ProjectVersion.txt` pins the initial editor baseline to Unity 6.0.23f1.
- `Packages/manifest.json` declares the built-in physics, UI and JSON serialization modules.
- `Assets/UGCS/` contains the reusable runtime and editor assemblies.

## First import

1. Open Unity Hub on a supported desktop environment.
2. Add this repository folder as an existing project.
3. Install the exact editor version shown in ProjectVersion.txt if it is not already installed.
4. Allow Package Manager to resolve the manifest.
5. Open the Console and resolve any import or compilation errors before creating a build.

## Current boundary

This is a project scaffold, not a playable game scene. The repository does not yet contain a production vehicle prefab, authored village terrain, route data, finished UI, or a verified Android APK. Unity import and compilation must be completed in the Unity Editor; repository checks cannot substitute for that validation.
