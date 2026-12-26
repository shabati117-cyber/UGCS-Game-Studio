# UNIVERSAL GAME CREATOR STUDIO (UGCS)

A reusable, modular studio foundation for planning and building multiple games, starting with Android 3D driving games.

## Project status
- Repository initialized through the connected GitHub account.
- Foundation batch 1A: documentation and repository conventions.
- No Unity project, compiled game, or APK is included yet.
- Unity builds and device testing must be performed in a suitable Unity environment.

## Principles
1. Keep the studio reusable across separate game projects.
2. Prefer free tools and assets with clearly documented licenses.
3. Do not commit passwords, signing keys, API tokens, or private credentials.
4. Keep each game in its own folder under `games/`.
5. Validate every stage before moving to the next one.

## Planned structure
```
docs/             Architecture and workflow documentation
templates/        Reusable game design templates
schemas/          Data schemas (later batch)
tools/            Project validation and generation tools (later batch)
blender/          Optional Blender helpers (later batch)
packages/         Reusable Unity packages (later batch)
games/            Individual game projects
assets-source/    Asset attribution and source records
.github/workflows/Automation workflows (later batch)
```

## Roadmap
- 1A: Documentation and repository foundation.
- 1B: Python project-generation and validation tools.
- 1C: Unity Core and Build packages.
- 1D: Minimal Android build proof before adding game content.

## Approval rule
No publishing, paid services, external account changes, or irreversible actions without the project owner's explicit approval.
