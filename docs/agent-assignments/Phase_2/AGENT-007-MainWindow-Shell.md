# AGENT-007 MainWindow Shell

## Scope and dependencies

AGENT-007 replaces the initial centered title screen with the presentation shell regions: menu/navigation affordance, active content, and status bar. The shell remains a container and does not implement feature workflows or financial behavior. AGENT-008 owns functional navigation and placeholder feature transitions; AGENT-009 owns list zoom and DPI behavior.

## Implemented shell

- `ShellNavigationRegion` identifies the approved Dashboard, Accounts, Transactions, Budgets, Investments, Reconciliation, Reports, and Settings destinations as keyboard-operable radio controls. AGENT-008 supplies neutral placeholder transitions; feature workflows remain excluded.
- `ActiveContentRegion` provides a neutral title and message from `MainWindowViewModel`. It contains no feature controls, financial values, or feature-specific behavior.
- `StatusBarRegion` provides a neutral `Ready` status from `MainWindowViewModel`. It reserves no progress or cancellation workflow and introduces no status service.
- The responsive grid shares window space between navigation and active content. The status bar remains docked at the bottom.

## Shared resources and accessibility

Reusable typography, spacing, borders, corner radii, and theme-dependent brushes come from the existing shared dictionaries. Theme colors use `DynamicResource`; the shell does not recreate or replace `MainWindow` when the theme changes. Semantic names identify the regions and placeholder text. Destinations now use shared-styled radio controls for accurate selected state and keyboard operation rather than misleading noninteractive text.

## Lifecycle and hand-off

The existing composition root continues to register and construct `MainWindow` as transient, preserve the `Financial Tracker 1.0` title, apply persisted startup appearance before showing the window, and dispose application-scoped services on exit. AGENT-008 adds only shell destination state and placeholder presentation; it does not add status services, workflows, persistence, or feature views.

AGENT-008 owns navigation infrastructure and transitions to placeholder feature presentations. Later assignments own operational status behavior, progress/cancellation contracts, settings UI, and zoom/DPI behavior.

See the [AGENT-007 assignment](agent-assignments/AGENT-007%20MainWindow%20Shell.md) for bounded scope, exclusions, acceptance criteria, tests, and review requirements.
