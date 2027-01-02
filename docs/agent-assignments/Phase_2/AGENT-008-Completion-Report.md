# AGENT-008 Completion Report

## Implemented files

- `src/FinancialTracker.Wpf/Shell/MainWindowViewModel.cs`: owns Dashboard default selection, approved destination state, invalid-request handling, and active placeholder state.
- `src/FinancialTracker.Wpf/Shell/NavigationDestinationViewModel.cs`: exposes destination name, selected state, and selection command.
- `src/FinancialTracker.Wpf/Shell/PlaceholderViewModel.cs`: supplies neutral placeholder presentation state.
- `src/FinancialTracker.Wpf/Shell/PlaceholderView.xaml` and `.xaml.cs`: supply the shared placeholder presentation view.
- `src/FinancialTracker.Wpf/MainWindow.xaml`: binds keyboard-operable radio controls and the active `ContentControl`.
- `src/FinancialTracker.Wpf/MainWindow.xaml.cs`: preserves single-window presentation and constructor-injected shell state.
- `src/FinancialTracker.Wpf/App.xaml`: maps `PlaceholderViewModel` to `PlaceholderView` with a `DataTemplate`.
- `src/FinancialTracker.Wpf/Presentation/Mvvm/ParameterRelayCommand.cs`: provides parameter-aware commands for destination selection.
- `src/FinancialTracker.Wpf/Resources/Styles/ControlStyles.xaml`: defines shared navigation-control selected/focus styling.
- `src/FinancialTracker.Wpf/WpfServiceCollectionExtensions.cs`: registers the shell ViewModel and window lifetime dependencies.
- `tests/FinancialTracker.Wpf.Tests/NavigationTests.cs`: covers default, transitions, repeats, invalid requests, notifications, and the selection command.
- `tests/FinancialTracker.Wpf.Tests/MainWindowShellTests.cs` and `RelayCommandTests.cs`: updated shell and command verification.
- `docs/AGENT-008-Navigation-Infrastructure.md` and the AGENT-007 shell note: document navigation behavior and lifetime.

## Navigation contract and lifetime

Dashboard is selected initially. The shell exposes the eight approved destination names: Dashboard, Accounts, Transactions, Budgets, Investments, Reconciliation, Reports, and Settings. Invalid, blank, and null requests are ignored. Re-selection preserves active content. `MainWindowViewModel` and `MainWindow` remain transient with the existing composition root. Application-scoped theme and settings services retain their existing ownership and disposal behavior.

## Verification

- Full solution build: passed with 0 warnings and 0 errors.
- Full solution tests: passed. Domain, Application, and Infrastructure tests passed 1/1 each; WPF tests passed 53/53.
- Formatting: `dotnet format FinancialTracker.slnx --verify-no-changes` passed.
- Dependency changes: none.
- Desktop launch, visual keyboard focus, theme switching, and shutdown smoke testing was not completed in this CLI environment. The existing STA-compatible tests and lifecycle construction tests passed.

## Destination discrepancy and deviations

ConceptualDesign CD-018 lists Assets & Liabilities but not Reconciliation, while the current AGENT-007 shell and HLD include Reconciliation and omit Assets & Liabilities. This implementation keeps the approved eight-item AGENT-007 list and does not expand or redefine product scope. Document-owner resolution is still required before changing the destination list.

No feature workflows, financial behavior, persistence, history, route framework, or third-party dependency was added.
