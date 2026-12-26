# Android Workflow and Setup

## Important limitation
The full Unity Editor is not supported as a normal native workflow on Android phones. A phone can manage GitHub files and review project changes, but Unity compilation generally requires a supported desktop or verified cloud build environment.

## Recommended workflow
1. Keep the source project in this GitHub repository.
2. Use a supported Unity 6 LTS editor environment for project import and Android builds.
3. Install the Android Build Support module, including Android SDK/NDK and OpenJDK versions supported by that Unity release.
4. Set the project build target to Android.
5. Produce a development APK first.
6. Install and test the APK on a physical Android device.
7. Record build logs and test results before proceeding.

## Free-first policy
Investigate current free-tier limits before selecting any cloud build service. Do not assume a service is free, available, or compatible until a test build succeeds.

## Device testing checklist
- App installs and launches.
- Orientation and aspect ratio are correct.
- Touch controls respond correctly.
- Performance and memory use are acceptable.
- Audio plays as intended.
- Save data persists after closing and reopening.
- No private signing credentials are stored in GitHub.

## Credentials
Never commit keystores, passwords, access tokens, or signing credentials. Store required secrets only in an approved secure secret store, and only after explicit owner approval.
