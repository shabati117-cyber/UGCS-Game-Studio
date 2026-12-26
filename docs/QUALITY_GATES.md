# Quality Gates

A phase is not complete merely because code was written.

## Source
- Files are in the agreed folders.
- Namespaces and assembly boundaries are consistent.
- No secrets or unlicensed assets are committed.
- Documentation matches implementation.

## Unity
- Exact editor version is recorded.
- Packages resolve.
- No compiler errors or missing references.
- Scenes open and required references are assigned.

## Android
- Android platform switches successfully.
- App identifier and version are valid.
- Touch input works across target aspect ratios.
- Device install and launch succeed.
- Pause/resume and save/load are tested.

## Release
- Build is reproducible.
- Signing credentials remain outside Git.
- Asset-license register is complete.
- User explicitly approves release or publication.
