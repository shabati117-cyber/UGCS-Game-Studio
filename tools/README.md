# UGCS Command-Line Tools

The project tools use only the Python standard library.

## Validate
From the repository root:

```bash
python tools/ugcs.py validate
```

## Create a game workspace
This creates three starter documents under `Games/<id>/`. It refuses to overwrite an existing game folder.

```bash
python tools/ugcs.py create-game --id village-drive --title "Village Drive"
```

The generator creates planning files only. It does not generate Unity scenes, models, licensed assets or an APK.
