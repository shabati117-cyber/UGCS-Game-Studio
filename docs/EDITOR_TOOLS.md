# UGCS Unity Editor Tools

The editor assembly is isolated under `Assets/UGCS/Scripts/Editor/` and marked Editor-only.

## Menu commands
- `UGCS > Validation > Validate Project`: checks a few basic project settings (product name, build scenes and active Android target).
- `UGCS > Project > Create Project Info Asset`: creates or selects the shared project identity asset under `Assets/Game/Settings/`.

These are starter utilities, not a complete build validator. They do not compile scripts, inspect every asset dependency, build an APK or test a device. Run them inside the exact Unity editor version selected for the project.
