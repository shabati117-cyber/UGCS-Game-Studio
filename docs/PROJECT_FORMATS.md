# UGCS Data Formats

UGCS uses versioned JSON documents for portable project configuration. The initial schemas are in `schemas/` and use JSON Schema Draft 2020-12.

## Files
- `project-manifest.schema.json`: project identity, genre, target platforms and declared capabilities.
- `vehicle-definition.schema.json`: vehicle identity and supported appearance customization.
- `game-settings.schema.json`: quality, audio and mobile control preferences.

## Compatibility rules
1. Every document must include `schemaVersion`.
2. A reader must reject an unknown major schema version rather than silently guessing.
3. Optional fields may be added compatibly; changing meaning or required fields needs a new schema version.
4. Never put passwords, API keys, signing credentials or private tokens in project JSON.
5. A schema-valid file is not proof that the matching Unity asset or game behavior works.

## Current limitation
The schemas define data contracts only. Unity importers, migration utilities and runtime serializers must be implemented and tested in a Unity 6 editor before these formats are considered production-ready.
