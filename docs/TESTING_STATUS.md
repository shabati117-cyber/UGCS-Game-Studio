# UGCS Testing Status

## Automated checks
- Python repository validator and scaffold tests run in GitHub Actions.
- JSON schema files are checked for valid JSON by the Python test suite.

## Unity checks still required
- Open with the chosen Unity 6 editor patch.
- Confirm both runtime and editor assemblies compile without errors.
- Create a test scene and wire a Rigidbody vehicle, input component and camera.
- Test touch input, braking, reverse, slopes, collisions and low-end Android performance.
- Build and install a development APK before any release build.

Passing Python checks does not imply Unity compilation, visual correctness, gameplay quality or Android device compatibility.
