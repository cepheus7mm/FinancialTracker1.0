# AGENT-008 Navigation Infrastructure

## Scope and dependencies

AGENT-008 makes the destinations already displayed by AGENT-007 selectable and presents a neutral placeholder for the active destination. It follows HLD's minimal ViewModel-first pattern: one `MainWindow`, one active `ContentControl`, and WPF `DataTemplate` mappings. It adds no navigation framework, history stack, persistence, or feature behavior.

## Navigation contract

- Dashboard is the default active destination.
- Initial supported destinations are Dashboard, Accounts, Transactions, Budgets, Investments, Reconciliation, Reports, and Settings, matching the implemented AGENT-007 shell.
- Selecting an approved destination updates `SelectedDestination`, the selected-item state, and `ActiveContent`. Re-selecting the active destination is harmless. Null, blank, and unknown names are ignored without clearing content.
- `NavigationDestinations` supplies the radio controls in the shell. Each item owns an existing internal parameter relay command and exposes its accessible name and selected state.
- `MainWindow` binds one `ActiveContentControl` to `MainWindowViewModel.ActiveContent`. `App.xaml` maps `PlaceholderViewModel` to the shared `PlaceholderView` through a WPF `DataTemplate`; no ViewModel constructs WPF controls.
- Placeholder presentations are neutral and nonfinancial. They identify the selected destination and state that feature workflows are not implemented.
- No navigation history, route persistence, deep links, or workflow lifecycle services are introduced.

## Lifetime and disposal

`MainWindowViewModel` and `MainWindow` are transient registrations matching the existing window/shell ownership. The placeholder ViewModel is created in memory with the shell and is replaced only by a real destination transition. `MainWindow` receives `MainWindowViewModel` by constructor injection. Application-scoped theme and settings services retain provider ownership and disposal through `App`; destination selection does not affect that lifetime or reset the status bar.

## Destination-list discrepancy

ConceptualDesign CD-018 lists Assets & Liabilities but omits Reconciliation, while the current shell includes Reconciliation and omits Assets & Liabilities. HLD's illustrative feature tree includes Reconciliation. AGENT-008 keeps the current shell's eight destinations and does not resolve product scope or add/remove a destination without owner approval.

See the [AGENT-008 assignment](agent-assignments/AGENT-008%20Navigation%20Infrastructure.md) for boundaries, tests, acceptance criteria, and the discrepancy decision.
