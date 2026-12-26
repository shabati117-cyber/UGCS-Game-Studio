#!/usr/bin/env python3
"""UGCS command-line project scaffold and repository validator.

Uses only the Python standard library. It does not download assets or overwrite files.
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from datetime import datetime, timezone
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
GAME_ID = re.compile(r"^[a-z][a-z0-9_-]{1,31}$")


def validate(root: Path) -> list[str]:
    errors: list[str] = []
    required = [
        "README.md",
        "docs/ARCHITECTURE.md",
        "docs/ANDROID_SETUP.md",
        "docs/ASSET_LICENSES.md",
        "Assets/UGCS/Scripts/Runtime/UGCS.Runtime.asmdef",
    ]
    for item in required:
        if not (root / item).is_file():
            errors.append(f"Missing required file: {item}")

    asmdef = root / "Assets/UGCS/Scripts/Runtime/UGCS.Runtime.asmdef"
    if asmdef.is_file():
        try:
            data = json.loads(asmdef.read_text(encoding="utf-8"))
            if data.get("name") != "UGCS.Runtime":
                errors.append("Runtime assembly definition has an unexpected name.")
        except (OSError, json.JSONDecodeError) as exc:
            errors.append(f"Invalid runtime assembly definition: {exc}")

    for folder in ("Assets/UGCS", "Assets/Game", "docs", "templates"):
        if not (root / folder).is_dir():
            errors.append(f"Missing project folder: {folder}")

    return errors


def create_game(root: Path, game_id: str, title: str) -> list[Path]:
    if not GAME_ID.fullmatch(game_id):
        raise ValueError("Game ID must be 2-32 chars: lowercase letters, digits, _ or -; start with a letter.")

    target = root / "Games" / game_id
    manifest = {
        "schemaVersion": 1,
        "projectId": game_id,
        "displayName": title,
        "genre": "driving",
        "targetPlatforms": ["android"],
        "createdUtc": datetime.now(timezone.utc).isoformat().replace("+00:00", "Z"),
    }
    files = {
        "README.md": (
            f"# {title}\n\n"
            f"Game ID: `{game_id}`\n\n"
            "This folder contains game-specific design and production notes. "
            "Reusable UGCS systems belong in the shared framework, not here.\n"
        ),
        "GAME_DESIGN.md": (
            f"# {title} — Game Design\n\n"
            "- Genre:\n- Target platform: Android\n- Core gameplay loop:\n"
            "- Controls:\n- Visual direction:\n- Audio direction:\n"
            "- Required assets and verified licenses:\n"
            "- First playable acceptance criteria:\n"
        ),
        "ASSET_REGISTER.md": (
            f"# {title} — Asset Register\n\n"
            "| Asset | Creator | Source URL | License | Commercial use | Attribution |\n"
            "|---|---|---|---|---|---|\n"
        ),
        "manifest.json": json.dumps(manifest, ensure_ascii=False, indent=2) + "\n",
    }

    if target.exists():
        raise FileExistsError(f"Target already exists; nothing was changed: {target}")

    target.mkdir(parents=True)
    created: list[Path] = []
    try:
        for relative, content in files.items():
            path = target / relative
            path.write_text(content, encoding="utf-8")
            created.append(path)
    except Exception:
        for path in created:
            path.unlink(missing_ok=True)
        target.rmdir()
        raise
    return created
def main() -> int:
    parser = argparse.ArgumentParser(prog="ugcs", description="UGCS project tools")
    sub = parser.add_subparsers(dest="command", required=True)

    check = sub.add_parser("validate", help="Validate the repository foundation")
    check.add_argument("--root", type=Path, default=ROOT)

    create = sub.add_parser("create-game", help="Create a clean game workspace")
    create.add_argument("--root", type=Path, default=ROOT)
    create.add_argument("--id", required=True, dest="game_id")
    create.add_argument("--title", required=True)

    args = parser.parse_args()
    try:
        if args.command == "validate":
            errors = validate(args.root.resolve())
            if errors:
                print("\n".join(f"ERROR: {item}" for item in errors))
                return 1
            print("UGCS repository validation passed.")
            return 0

        created = create_game(args.root.resolve(), args.game_id, args.title)
        print("Created:")
        for path in created:
            print(path)
        return 0
    except (OSError, ValueError) as exc:
        print(f"ERROR: {exc}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
