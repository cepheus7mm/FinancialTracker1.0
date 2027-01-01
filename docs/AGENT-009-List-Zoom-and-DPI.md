# AGENT-009 List Zoom and DPI

## Scope and dependencies

AGENT-009 provides reusable Ctrl+Mouse Wheel list zoom, Ctrl+0 reset, per-list persistence integration through AGENT-006, and verified Windows per-monitor DPI awareness. It does not create financial feature lists or change theme, navigation, or financial behavior.

## List zoom contract

- Supported values: 70%–200% in 10-percentage-point steps; default and reset: 100%.
- Ctrl+wheel adjusts only the focused list by one bounded step. Wheel without Ctrl retains ordinary scrolling.
- Zoom affects list typography, row/header dimensions, and related spacing without breaking selection, data, virtualization, hit testing, or scrolling. Do not scale the entire control with `RenderTransform`.
- Each production list uses a stable identifier and persists independently through AGENT-006's `IApplicationSettingsService`. Do not invent identifiers for future lists that do not yet exist; future feature work documents each ID when its list is added.
- List zoom and OS display scaling are independent. Do not manually apply DPI a second time or store/override Windows DPI preferences.

## Windows display scaling

The WPF project includes `app.manifest` through `ApplicationManifest` and declares both `true/pm` DPI awareness and `PerMonitorV2`. WPF device-independent layout remains authoritative; this behavior does not multiply dimensions by monitor DPI or persist DPI preferences.

## Implementation boundary

`ListZoomBehavior.Attach(Control, ListZoomBehaviorOptions)` attaches one behavior instance per control. Consumers provide a caller-supplied stable list identifier, `IApplicationSettingsService`, and optional `IListZoomFeedback`. The behavior loads once, detects a newer interaction to prevent late-load overwrite, coalesces repeated save requests, and detaches handlers and pending lifetime work on unload.

No production list exists in the merged AGENT-008 shell, so AGENT-009 defines no feature-specific list identifiers and does not add a demo list. Future approved list assignments shall supply their own stable identifiers and attach this behavior explicitly.

Zoom layout is applied to control typography and padding and to `DataGrid` row/header heights. The implementation does not use `RenderTransform`, replace virtualization, or change application-window scaling.

## Verification

- Automated: full solution build succeeded with zero warnings/errors.
- Automated: all 61 WPF tests and all other solution test projects pass.
- DPI: the project manifest declares PerMonitorV2 and `true/pm`; no runtime monitor hardware is available in the test environment, so 100%/125%/150%/200% and mixed-monitor smoke checks remain manual.
- Manual checklist: Ctrl+wheel in/out, Ctrl+0 reset, ordinary wheel scrolling, both themes, 150% scaling, and mixed-DPI monitor movement must be performed when suitable Windows hardware is available.

See the [AGENT-009 assignment](agent-assignments/AGENT-009%20List%20Zoom%20and%20DPI.md) for detailed scope, tests, acceptance criteria, and exclusions.
