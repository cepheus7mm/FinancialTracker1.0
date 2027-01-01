# Financial Tracker 1.0
## AGENT-008: ViewModel-First Navigation Infrastructure

| Field | Value |
|---|---|
| Assignment | AGENT-008 |
| Phase | 2: Presentation Foundation |
| Status | Draft for review; implementation is not authorized by this document until approved |
| Prerequisites | AGENT-007 accepted; inspect current shell, DI, MVVM, theme, settings, and resource implementations |
| Governing documents | Conceptual Design CD-018 and FRD; HLD-001 v2.1 Section 20.1 and open item in Section 21; IMP-001 Section 4; SES-001; AGENTS.md; AGENT-007 shell note |
| Technology | C#/.NET 10, WPF/XAML, existing internal MVVM and DI infrastructure |
| Implementation authorized | Only after owner approval, and only for the bounded scope below |

### 1. Objective

Make AGENT-007's approved shell destinations functional using minimal ViewModel-first navigation. Selecting a destination shall update the shell's active presentation through a WPF `ContentControl` and `DataTemplate`, preserve the single `MainWindow`, and show a neutral placeholder presentation for each destination. This assignment establishes navigation mechanics only; it does not implement feature workflows or financial behavior.

### 2. Authoritative behavior

- Use one primary `MainWindow` and one active content region; do not create or replace windows to navigate.
- The default destination is Dashboard, per ConceptualDesign CD-018.
- The existing AGENT-007 shell destinations are the initial navigation set: Dashboard, Accounts, Transactions, Budgets, Investments, Reconciliation, Reports, and Settings. Selection changes only the active placeholder presentation.
- Navigation is ViewModel-first. Present the active ViewModel instance through a `ContentControl` with WPF `DataTemplate` mapping; the ViewModel shall not construct or manipulate WPF controls.
- Navigation is immediate and in-memory. No history stack, deep links, route framework, navigation persistence, or workflow lifecycle framework is required.
- The current `MainWindow` shell, window title, application startup and shutdown, persisted theme startup, live theme behavior, and status-bar region remain intact.

### 3. Authorized scope

1. Inspect the AGENT-007 implementation and current `MainWindowViewModel`, `MainWindow.xaml`, `App.xaml`, `WpfServiceCollectionExtensions`, `RelayCommand`, and WPF tests. Preserve the shell's existing region names, shared resources, presentation status behavior, DI ownership, and theme/settings lifetimes.
2. Define the smallest cohesive navigation state and command contract needed to select the currently supported destination and expose the active placeholder ViewModel. Reuse the repository's internal MVVM command and notification infrastructure; do not introduce a third-party navigation or MVVM framework.
3. Make the shell navigation items keyboard-operable controls with accurate selected/current state, accessible names, visible focus, and existing shared-control styling. Do not present nonfunctional or misleading actions.
4. Display a neutral, clearly identified placeholder for each selected destination. A shared placeholder presentation may be reused when appropriate; do not create full feature views or duplicate near-identical types solely to satisfy the routing mechanism. If per-feature placeholder views/ViewModels are necessary, follow HLD feature colocation and explain why in the completion report.
5. Bind the active content region to the current ViewModel and map ViewModel types to views using XAML `DataTemplate`s. Keep selection, active state, and transitions in presentation ViewModels; do not use code-behind event handlers for navigation or service location.
6. Use constructor injection and the existing composition root for any shell ViewModel/navigation dependency. Choose a lifetime consistent with the existing window/shell lifetime, validate registrations, and preserve provider ownership/disposal. Do not inject `IServiceProvider` into ViewModels.
7. Reject or safely ignore invalid/null navigation requests according to the existing command/API patterns, without clearing the current content or fabricating a successful destination. Unknown destinations must not break the shell.
8. Add focused tests for the default Dashboard selection, each supported destination transition, active content notifications/mapping, repeated selection, invalid destination handling, and shell/window/theme lifecycle continuity. WPF visual/template tests shall use the repository's STA-compatible test conventions.
9. Update the navigation documentation with the supported destination list, selection and default behavior, placeholder nature, DataTemplate mapping, lifetime/disposal ownership, and any unresolved destination-list discrepancy.

### 4. Destination-list decision requiring visibility

The current shell has the eight destinations listed above. ConceptualDesign CD-018 lists Assets & Liabilities among primary areas but does not list Reconciliation; the AGENT-007 shell list includes Reconciliation but not Assets & Liabilities. HLD's illustrative feature tree includes Reconciliation but not Assets & Liabilities. This assignment does not authorize redefining product feature scope:

- Use the existing AGENT-007 eight-item list for this bounded navigation increment.
- Do not silently add Assets & Liabilities, remove Reconciliation, or implement either feature.
- Record the discrepancy in the completion report and request document-owner resolution before expanding navigation beyond the existing shell list. If the owner resolves it before implementation, update this assignment's destination baseline before coding.

### 5. Suggested structure (adapt to actual project conventions)

```text
src/FinancialTracker.Wpf/
  MainWindow.xaml                         (bind shell navigation and active content)
  MainWindow.xaml.cs                      (no navigation event handlers)
  Shell/
	MainWindowViewModel.cs                 (shell selection and active presentation)
	(focused navigation contracts/types only if necessary)
  Features/
	(placeholder presentation types only when justified; feature-colocated if created)
  Resources/Templates/
	(DataTemplates, only if not appropriately colocated in existing resource dictionaries)

tests/FinancialTracker.Wpf.Tests/
  (navigation state, command, template, and shell continuity tests)

docs/
  AGENT-008-Navigation-Infrastructure.md
```

This layout is illustrative. Inspect the actual implementation before creating or moving files. Avoid duplicate shell state, speculative factories, and premature route abstractions.

### 6. Explicit exclusions

- No financial features, data, workflows, calculations, use cases, persistence, repositories, SQLite, or changes to Domain/Application/Infrastructure.
- No real dashboard, account, transaction, budget, investment, reconciliation, report, or settings screens. Placeholder presentations only.
- No navigation history, back/forward stack, routing framework, URI/deep-link support, plugin/module navigation, or saved last-page preference.
- No status/progress/cancellation service, dialogs/notifications architecture, error reporting, or asynchronous navigation workflow. Preserve AGENT-007's neutral status presentation.
- No changes to AGENT-005 theme behavior or AGENT-006 settings format/service. Do not persist the current destination unless separately approved.
- No list zoom, Ctrl+wheel, Ctrl+0, DPI or multi-monitor implementation; AGENT-009 owns those concerns.
- No third-party packages, MVVM frameworks, navigation frameworks, ServiceLocator, duplicated control styles, hard-coded theme colors, or unrelated refactoring.
- Do not change project-reference direction or weaken DI build/scope validation.

### 7. Acceptance criteria

- [ ] Dashboard is the default active destination when the application starts.
- [ ] Each of the eight existing shell destinations is keyboard-operable and selects its corresponding neutral placeholder presentation.
- [ ] The current destination is exposed accessibly and the active ViewModel is displayed through a `ContentControl`/`DataTemplate`; ViewModels do not manipulate WPF controls.
- [ ] Switching destinations updates only active content; it does not recreate `MainWindow`, reset the theme, alter settings, or damage shell status state.
- [ ] Re-selecting the active destination is harmless; invalid/null requests do not clear content or crash the shell.
- [ ] Existing resource dictionaries, semantic dynamic theme resources, responsive layout, window title, startup/shutdown, DI ownership, and theme/settings behavior remain intact.
- [ ] Navigation uses only existing internal MVVM infrastructure; no framework, financial behavior, feature screen, history stack, or persistence is added.
- [ ] Destination-list discrepancy is documented and not silently broadened.
- [ ] Focused WPF tests, all existing tests, full solution build, and configured formatting/static checks pass with zero warnings/errors.
- [ ] Desktop navigation, keyboard accessibility, theme switching, and orderly shutdown are smoke-tested; report any environment limitation.
- [ ] Completion report lists files, navigation contract/lifetimes, tests/build/format results, runtime evidence, dependency changes, discrepancy handling, and deviations.

### 8. Verification scenarios

**NAV-01: Initial route** — Start the application and verify Dashboard is selected and its neutral placeholder appears in the existing MainWindow.

**NAV-02: Destination selection** — Select each supported destination and verify its corresponding placeholder and accessible current-selection state appear in the active content region.

**NAV-03: No window recreation** — Navigate repeatedly and verify the same MainWindow instance remains visible, with theme and shell status state intact.

**NAV-04: Repeat and invalid requests** — Reselect the current destination and send an invalid/null request through the navigation API/command; verify there is no duplicate state, crash, or loss of the current content.

**NAV-05: Keyboard/accessibility** — Operate the navigation using keyboard focus and selection; verify visible focus and semantics without color-only state cues.

**NAV-06: Theme and lifecycle** — Navigate in Light and Dark modes and verify theme resources update without losing the selected destination; close the application and verify orderly shutdown.

### 9. Agent workflow and stop condition

1. Obtain explicit owner approval of this assignment before making implementation changes.
2. Read `Agents/AGENTS.md`, SES-001, the approved HLD/FRD, IMP-001, AGENT-004 through AGENT-007, and inspect the actual merged code.
3. Resolve or record the destination-list discrepancy before implementing any change to the shell's current set.
4. Implement only minimal ViewModel-first navigation and focused tests/documentation authorized here.
5. Build and test the full solution, run formatting/static checks, inspect dependency changes, and smoke-test navigation/theme/keyboard/shutdown where possible.
6. Report evidence and unresolved issues for human review.
7. Stop after AGENT-008. Do not begin AGENT-009 or any feature workflow without separate authorization.

### 10. Phase boundary

AGENT-008 makes existing shell destinations selectable and renders placeholders. It does not implement the feature views or financial workflows those destinations will eventually host. List zoom/DPI remains AGENT-009; feature behavior remains subject to separate approved assignments and requirements.
