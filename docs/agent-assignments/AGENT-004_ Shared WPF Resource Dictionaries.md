# Financial Tracker 1.0
## AGENT-004: Shared WPF Resource Dictionaries

| Field | Value |
|---|---|
| Assignment | AGENT-004 |
| Phase | 2: Presentation Foundation |
| Status | Authorized scope for implementation; review required before merge |
| Objective | Establish centralized, reusable WPF styling and design tokens without implementing theme switching |
| Prerequisites | Existing AGENT-001/002 solution foundation; review AGENT-003 MVVM changes for integration conflicts |
| Authority | HLD-001 v2.1 Section 20, especially HLD-UI-005 and HLD-UI-011–012; IMP-001 Section 4; SES-001; AGENTS.md |

### 1. Objective

Create a small shared XAML styling foundation for standard WPF controls. Feature views must consume shared resources instead of defining inconsistent local styles. Keep the implementation minimal, reviewable, and compatible with future Light/Dark/System theme switching in AGENT-005.

### 2. Authorized scope

1. Inspect the existing `FinancialTracker.Wpf` project and current `App.xaml` resource setup; preserve established startup and DI behavior.
2. Add shared ResourceDictionary files under a focused `Resources/` structure, using folders such as `Styles/` and `Themes/` only as justified by actual contents.
3. Define semantic resource keys for core brushes and design tokens: surface/background, primary/secondary text, accent, borders, spacing and standard typography. Use `DynamicResource` for theme-dependent brushes.
4. Define centralized default or keyed reusable styles for common controls used by the shell: Button, TextBox, ComboBox, DataGrid/ListView, and basic labels/text. Only add templates when essential; avoid elaborate redesign.
5. Merge dictionaries in one clear application-level location, without duplicating control styles across views.
6. Provide a minimal demonstration or existing-view usage proving resources resolve at runtime. Avoid creating feature screens merely to demonstrate styling.
7. Add appropriate verification tests or lightweight WPF resource-load checks, following existing test conventions.
8. Document resource keys, dictionary merge order and extension conventions in a short focused Markdown note.

### 3. Explicit exclusions

- Do **not** implement Light/Dark/System selection, Windows theme detection, persistence or live switching; AGENT-005/006 own those.
- Do **not** implement MainWindow shell, menus, status bar, navigation or feature pages; AGENT-007/008 own those.
- Do **not** implement list zoom, Ctrl+wheel, Ctrl+0, DPI manifest changes or monitor handling; AGENT-009 owns those.
- Do **not** add financial-domain logic, SQLite, repositories, import logic or business ViewModels.
- Do **not** add third-party styling or MVVM frameworks, new NuGet packages, unrelated refactors or broad changes to existing startup/MVVM infrastructure.
- Do **not** hard-code theme colors inside feature UserControls or duplicate standard control styles.

### 4. Proposed file boundaries (adapt to actual repository)

- `src/FinancialTracker.Wpf/Resources/Styles/DesignTokens.xaml`
- `src/FinancialTracker.Wpf/Resources/Styles/ControlStyles.xaml`
- `src/FinancialTracker.Wpf/App.xaml` (dictionary merge only)
- `tests/FinancialTracker.Wpf.Tests/` (focused resource tests as feasible)
- `docs/agent-assignments/AGENT-004.md` or the repository's established assignment location

These are **suggested paths**, not permission to create duplicate folders or rename existing project structures. Inspect the repository first and report any deviation.

### 5. Acceptance criteria

- [ ] All shared dictionaries load without `XamlParseException` or missing-resource errors.
- [ ] Standard controls use centralized styles; no duplicated baseline control styles in feature views.
- [ ] Semantic brush keys are consistent and suitable for later dynamic theme replacement.
- [ ] Text, focus indicators and disabled states remain visible in the initial default appearance.
- [ ] Application startup, DI and existing MVVM behavior remain unchanged.
- [ ] Tests and build pass with zero warnings/errors; no unauthorized packages.
- [ ] No unrelated files or feature logic changed.
- [ ] Completion report lists files, verification commands/results, limitations and any proposed follow-up.

### 6. Verification guidance

- Build the entire solution and run applicable MSTest projects.
- Exercise WPF resource loading in an STA-compatible test or minimal application smoke test.
- Inspect Button, TextBox, ComboBox and a list control for missing brushes, clipping, focus visibility and obvious layout regressions.
- Verify semantic brushes are referenced via `DynamicResource` wherever later theme switching will replace them.
- Keep future DPI/zoom requirements in mind without implementing them now.

### 7. Agent workflow and stop condition

Create a dedicated branch; read `AGENTS.md`, SES-001, HLD and this assignment; make only scoped changes; run tests/build/static checks; produce a concise completion report and PR for human review. **Stop after AGENT-004. Do not begin AGENT-005 without separate authorization.**

### 8. Phase status

Phase 2 is authorized to begin independently of remaining financial-domain Gate 1 documentation. This assignment does not waive the approved financial invariants or authorize Phase 3/4 financial work.
