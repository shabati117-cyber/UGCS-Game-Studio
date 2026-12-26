# UGCS Command-Line Tools

The project tools use only the Python standard library.

## Validate
From the repository root:

```bash
python tools/ugcs.py validate
```

## Create a game workspace
This creates a game workspace under `Games/<id>/` with a README, design brief, asset register, and a `manifest.json` compatible with `schemas/project-manifest.schema.json`. It refuses to overwrite an existing game folder.

```bash
python tools/ugcs.py create-game --id village-drive --title "Village Drive"
```

The generator creates planning files only. It does not generate Unity scenes, models, licensed assets or an APK.
