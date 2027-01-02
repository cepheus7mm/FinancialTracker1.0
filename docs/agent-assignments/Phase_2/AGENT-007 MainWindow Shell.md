# Financial Tracker 1.0
## AGENT-007: MainWindow Presentation Shell

| Field | Value |
|---|---|
| Assignment | AGENT-007 |
| Phase | 2: Presentation Foundation |
| Status | Approved for implementation by the project owner on 2027-01-01 |
| Prerequisites | AGENT-004, AGENT-005, and AGENT-006 accepted; inspect the current startup, theme, settings, and resource implementations |
| Governing documents | Conceptual Design; HLD-001 v2.1 Sections 20.1–20.3 and 20.6; IMP-001 Section 4; SES-001; AGENTS.md; AGENT-004 through AGENT-006 implementation notes |
| Technology | C#/.NET 10, WPF/XAML, existing internal MVVM and DI infrastructure |
| Implementation authorized | Only after owner approval, and only for the bounded scope below |

### 1. Objective

Replace the initial centered title screen with a responsive, accessible `MainWindow` shell that visibly provides the application's navigation/menu region, active-content region, and application status bar. Keep the window a presentation container: no feature workflows, financial behavior, persistence, or navigation framework are implemented in this assignment.

### 2. Authorized scope

1. Inspect the current `MainWindow.xaml` and code-behind, `App.xaml` resources, AGENT-004 shared styles/tokens, AGENT-005 runtime theme behavior, AGENT-006 settings startup integration, and existing WPF tests. Extend the existing shell/window rather than introducing a competing root window or duplicate resource dictionaries.
2. Compose a simple shell layout with distinct menu/navigation, active-content, and status-bar regions. Use adaptive WPF layout, shared semantic resources and shared control styles, and avoid fixed physical-pixel positioning.
3. Present the approved top-level feature destinations (Dashboard, Accounts, Transactions, Budgets, Investments, Reconciliation, Reports, and Settings) as shell navigation affordances only. They are not functional in this assignment: do not route, change content, or construct feature views. Clearly indicate that destinations are placeholders and avoid controls that misleadingly appear to navigate when they do not.
4. Provide a neutral initial active-content placeholder that demonstrates the content region without implementing a feature screen, financial data, or feature-specific ViewModel. Do not prescribe or simulate financial values.
5. Provide the application-level status-bar surface and a neutral initial status. Establish only the shell presentation needed to display status text and, where useful, reserve layout for future progress/cancellation feedback. Do not invent a status service, command workflow, progress protocol, cancellation ownership, or application-wide error mechanism; those contracts belong to later assignments when a real use case requires them.
6. Keep shell state and binding minimal. Use existing MVVM infrastructure where it provides a clear benefit; keep code-behind limited to genuine WPF window behavior. Do not add a ViewModel factory, navigation service, route table, or speculative abstractions.
7. Preserve existing startup/DI ownership, application-scoped theme and settings services, window title, and orderly shutdown behavior. Theme changes must continue to apply without replacing the shell or its active visual tree.
8. Add focused WPF tests for shell composition, visible regions, bound placeholder content/status, shared-resource usage, and preservation of existing window title/startup construction. Use STA-compatible tests only when WPF loading requires them.
9. Update the shell documentation with the implemented region responsibilities, placeholder limitations, shared-resource usage, and the explicit hand-off to AGENT-008 navigation and later status behavior.

### 3. Shell contract

- `MainWindow` is the single application presentation container. It shall not contain financial calculations, database or file persistence, repository calls, or feature workflow logic.
- The window continues to be created through the existing composition root and retain its title `Financial Tracker 1.0`.
- The shell presents three clear regions:
  - **Menu/navigation:** identifies the approved top-level feature destinations but does not navigate until AGENT-008.
  - **Active content:** holds a neutral shell placeholder; it does not contain feature-specific controls or business data.
  - **Status bar:** displays neutral idle/ready status only; it is not an operational progress/cancellation system in this assignment.
- All reusable control appearance, typography, spacing, and theme-dependent colors come from the shared dictionaries. Theme-dependent values use `DynamicResource`; do not hard-code theme colors or redefine standard shared control styles locally.
- The regions shall resize with the window and remain usable with keyboard navigation and visible focus. Use semantic labels and do not rely on color alone to convey placeholder or status meaning.
- Existing saved theme behavior, settings loading, application startup and shutdown, and runtime theme changes remain intact.

### 4. Suggested structure (adapt to actual project conventions)

```text
src/FinancialTracker.Wpf/
  MainWindow.xaml                    (shell composition)
  MainWindow.xaml.cs                 (window behavior only)
  Shell/
	MainWindowViewModel.cs            (only if needed for shell presentation state)
	(focused shell views/types only if justified)

tests/FinancialTracker.Wpf.Tests/
  (focused shell composition and resource tests)

docs/
  AGENT-007-MainWindow-Shell.md
```

This structure is illustrative. Inspect the current project before creating files; avoid duplicate shell types and do not move existing types unless necessary and explicitly justified.

### 5. Explicit exclusions

- No navigation behavior, route registration, ViewModel-first navigation, content switching, navigation history, or placeholder feature views; AGENT-008 owns navigation infrastructure and placeholder feature transitions.
- No dashboard, account, transaction, budget, investment, reconciliation, report, or settings-page implementation; no financial data or financial behavior.
- No status/progress/cancellation service, dialogs/notifications architecture, error reporting, or asynchronous operation workflow. Establish at most the visual shell status surface and neutral initial state.
- No theme service changes, settings persistence changes, settings page, runtime theme selector UI, or edits to AGENT-006 storage behavior.
- No list zoom, Ctrl+wheel, Ctrl+0, DPI manifest, display-scaling or multi-monitor work; AGENT-009 owns those concerns.
- No duplicated standard control styles, hard-coded theme colors, third-party packages, MVVM frameworks, navigation frameworks, or unrelated refactoring.
- Do not change project-reference direction or add financial dependencies to the WPF shell.

### 6. Acceptance criteria

- [ ] The existing main window presents distinct menu/navigation, active-content, and status-bar regions.
- [ ] The approved destinations are identifiable but visibly nonfunctional placeholders until AGENT-008; no apparent navigation action is left misleadingly active.
- [ ] The content region contains only a neutral shell placeholder, with no feature UI or financial data.
- [ ] The status region displays neutral initial status and introduces no speculative operation/status service.
- [ ] Window title, DI construction, settings/theme startup integration, runtime theme switching, and orderly shutdown remain intact.
- [ ] Layout responds to resizing, uses shared styles and semantic `DynamicResource` theme values, and remains keyboard accessible with visible focus.
- [ ] No financial workflow, navigation infrastructure, settings implementation, zoom/DPI work, new package, or unrelated refactor is introduced.
- [ ] Focused WPF tests and existing relevant tests pass; the full solution builds with zero warnings and errors; configured formatting/static checks pass.
- [ ] Desktop launch, resize, keyboard focus, both theme appearances, and orderly shutdown are smoke-tested; report any environment limitation.
- [ ] Completion report lists changed files, shell decisions, test/build/format results, runtime checks, dependencies, and deviations.

### 7. Verification scenarios

**SHELL-01: Initial composition** — Start the application and verify the feature menu, neutral content placeholder, and status bar are visible in the existing titled MainWindow.

**SHELL-02: Nonfunctional destinations** — Verify the listed destinations are clearly placeholders and cannot accidentally trigger navigation or claim to display features.

**SHELL-03: Resize and accessibility** — Resize the window and use keyboard navigation; verify regions remain usable and focus remains visible without relying on color-only cues.

**SHELL-04: Theme continuity** — Start in Light and Dark appearance, switch theme through the existing theme service/test seam, and verify shell resources update without recreating MainWindow or losing shell state.

**SHELL-05: Lifecycle** — Verify composition-root window creation, application startup, and shutdown continue to work.

### 8. Agent workflow and stop condition

1. Obtain explicit owner approval of this assignment before making implementation changes.
2. Read `Agents/AGENTS.md`, SES-001, the approved HLD/FRD, IMP-001, AGENT-004 through AGENT-006, and inspect the actual merged code.
3. Implement only the shell composition and focused verification authorized here; update the companion shell note.
4. Build and test the full solution, run formatting/static checks, inspect dependency changes, and smoke-test launch/resize/theme/shutdown where possible.
5. Report evidence and unresolved issues for human review.
6. Stop after AGENT-007. Do not start AGENT-008 or AGENT-009 without separate authorization.

### 9. Phase boundary

AGENT-007 establishes presentation structure only. It does not provide navigable placeholder features; AGENT-008 owns ViewModel-first navigation and transitions among placeholder features. It does not implement zoom or DPI behavior; AGENT-009 owns those concerns. It does not authorize financial-domain or persistence work.
