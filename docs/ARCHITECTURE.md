# UGCS Architecture

## Purpose
UGCS is a reusable production framework, not a single game. Shared systems belong in reusable packages; game-specific content and rules belong inside each game folder.

## Layers
1. **Core** — configuration, logging, service lifecycle, shared interfaces.
2. **Input** — touch, keyboard, controller abstraction.
3. **UI** — menus, settings, reusable HUD components.
4. **Audio** — music, sound effects, mixer conventions.
5. **Save** — versioned local save data.
6. **Vehicle** — vehicle configuration, handling interfaces, camera modes.
7. **World** — scene loading, environment and world utilities.
8. **Build** — build profiles and validation helpers.

## Planned Unity package identifiers
- `com.ugcs.core`
- `com.ugcs.input`
- `com.ugcs.ui`
- `com.ugcs.audio`
- `com.ugcs.save`
- `com.ugcs.vehicle`
- `com.ugcs.world`
- `com.ugcs.build`

## Dependency rules
- Core must not depend on game-specific code.
- Input, UI, Audio, Save, Vehicle, and World may depend on Core.
- Build may inspect project configuration but must not contain game logic.
- Individual games may depend on shared packages; shared packages must never depend on an individual game.
- Avoid circular dependencies.

## Delivery sequence
1. Establish repository conventions and documentation.
2. Add project manifest/schema and validation tools.
3. Add Core and Build packages.
4. Prove a minimal Unity project can build for Android.
5. Add input and vehicle systems.
6. Add world, UI, audio, and save systems.
7. Build and test each game independently.

## Quality gates
- No secrets in source control.
- All third-party assets have recorded source and license.
- Validate configuration before generation.
- Test in the target Unity version.
- Test APK on a real Android device before release.
