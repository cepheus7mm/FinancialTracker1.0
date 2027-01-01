# AGENT-006 Application Settings

## Scope and dependencies

AGENT-006 defines presentation-preference persistence only. It follows AGENT-005's theme infrastructure and supplies the settings boundary that AGENT-009 can use for independent per-list zoom preferences. It does not implement a settings screen, zoom interaction, or financial-data persistence.

## Stored preferences

- Selected appearance mode: `Light`, `Dark`, or `System`; the default for a first run is `System`.
- Per-list zoom values keyed by stable list identifiers. Missing values default to 100%. The approved FRD range is 70%–200% in 10-percentage-point increments.
- Windows DPI scaling remains OS-managed and is not stored or altered by application settings.

## Storage and startup

Versioned JSON is stored at `%LOCALAPPDATA%\FinancialTracker1.0\settings.json`, separately from financial records. The version-1 document contains `formatVersion`, string-valued `appearanceMode`, and `listZoomPercentages` keyed by stable list identifiers. Missing files produce defaults (`System`, with absent list values interpreted as 100%) and are not created until a preference is explicitly updated. Startup loads preferences and applies the saved appearance through `IThemeService.ChangeMode(AppearanceMode mode)` before showing `MainWindow`.

Load failures are returned explicitly with safe defaults and displayed as a startup warning; malformed, unsupported, or unreadable files are not changed during startup. Saves serialize the complete snapshot to a temporary sibling file and replace the settings file only after the write completes. Preference updates are serialized, and failed saves do not publish the unpersisted snapshot in memory.

The settings service owns JSON persistence and preference validation; AGENT-005 remains responsible for effective theme resolution and applying theme resources. Any future theme-changing presentation consumer must persist the selected mode through `UpdateAppearanceModeAsync` as well as apply it through `IThemeService`; AGENT-009 supplies stable identifiers for lists and consumes independently persisted values through `UpdateListZoomAsync`. HLD v2.1's approved HLD-UI-022 correction and FRD-UI-006–009 set the zoom range at 70%–200% in 10-point increments, superseding older Section 20.4 prose that says 75%–200%.

See the [AGENT-006 assignment](agent-assignments/AGENT-006%20Application%20Settings.md) for scope, acceptance criteria, tests, and verification scenarios.
