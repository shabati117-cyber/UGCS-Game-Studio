# UNIVERSAL GAME CREATOR STUDIO (UGCS)

A reusable, modular studio foundation for planning and building multiple games, starting with Android 3D driving games.

## Project status
- Repository foundation and runtime starter modules are committed.
- Core identity, mobile driving input, save helper and vehicle catalogue contracts are present.
- Unity import, compilation, device testing and APK creation have **not** yet been run.
- A real Unity 6 editor environment is required for those checks.

## Browser workspace
- `studio/index.html` — Arabic right-to-left project workspace for creating local project records, configuring vehicle data and mobile controls, and exporting JSON manifests.
- Open `studio/index.html` in a modern browser. Its saved project list stays in that browser's local storage; it does not publish projects or build games.
- Automated markup and interface-contract checks run with the Python test suite.

## Principles
1. Keep the studio reusable across separate game projects.
2. Prefer free tools and assets with clearly documented licenses.
3. Never commit passwords, signing keys, API tokens or private credentials.
4. Keep reusable framework code in `Assets/UGCS/` and game-specific content in `Assets/Game/`.
5. Validate every stage before moving to the next one.
6. Do not publish or use paid services without the project owner's explicit approval.

## Repository structure
- `Assets/UGCS/` — reusable Unity runtime modules.
- `Assets/Game/` — individual game content.
- `docs/` — architecture, setup, roadmap, quality and module contracts.
- `templates/` — reusable game design templates.
- `tools/` — project generation and validation tools (planned).
- `.github/workflows/` — automated repository checks.

## Development order
1. Repository and runtime foundation.
2. Project generator and static validation tools.
3. Unity editor tooling and reusable runtime packages.
4. Minimal Android build proof in a real Unity environment.
5. First playable driving-game vertical slice.

## Important limitation
Source files in GitHub are not a compiled game. No APK will be claimed until Unity has imported, compiled, built and device-tested the project.

## Browser driving preview

A separate interactive 3D browser preview is available in `web-game/index.html`. It includes touch/keyboard driving, steering, braking, a speed readout, and a camera toggle. It loads Three.js from jsDelivr, so the first launch requires an internet connection.

The preview is an early gameplay/controls prototype, not the final village recreation or a substitute for the Unity Android project. Its terrain, buildings, and vehicle are temporary procedural preview geometry; the real village route, authored vehicle models, and final art assets still need to be integrated.

GitHub Pages deployment is defined in `.github/workflows/deploy-browser-preview.yml`. The browser URL becomes available only after Pages is enabled for this repository and the deployment workflow completes successfully.
