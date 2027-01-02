# Financial Tracker 1.0
## AGENT-006: Application Settings Persistence

| Field | Value |
|---|---|
| Assignment | AGENT-006 |
| Phase | 2: Presentation Foundation |
| Status | Approved for implementation by the project owner on 2027-01-01 |
| Prerequisites | AGENT-005 accepted; inspect the merged theme service and WPF startup/DI lifecycle |
| Governing documents | Conceptual Design FRD-UI-002–009; HLD-001 v2.1 Sections 20.3–20.4; IMP-001 Section 4; SES-001; AGENTS.md; AGENT-005 Theme Infrastructure |
| Technology | C#/.NET 10, WPF, existing internal MVVM and DI infrastructure, framework-provided `System.Text.Json` |
| Implementation authorized | Only after owner approval, and only for the bounded scope below |

### 1. Objective

Persist user-selected presentation preferences independently of financial records. Restore the selected Light, Dark or System mode before the main window is displayed where practical, and provide durable storage for independently keyed list-zoom preferences for AGENT-009 to consume. This assignment covers settings persistence and startup integration only; it does not implement a settings screen or list-zoom interaction.

### 2. Authoritative behavior

- The selected appearance mode persists between sessions. A first run or absent theme preference selects `AppearanceMode.System`.
- The existing `IThemeService` remains authoritative for applying and reporting the selected mode and effective appearance. Apply a loaded mode using `IThemeService.ChangeMode(AppearanceMode mode)` before showing `MainWindow` where practical.
- List zoom preferences are separate by stable list identifier and persist between sessions. Use the approved FRD range of 70% through 200% in 10-percentage-point increments, including 100%. A list with no saved preference uses 100%.
- List zoom remains independent of Windows display scaling and theme. Do not query, override, or persist the operating system's DPI setting.
- Settings contain presentation preferences only. Do not store financial records, credentials, or other sensitive data.

### 3. Authorized scope

1. Inspect the actual AGENT-005 implementation, startup sequence, DI ownership, target frameworks, test conventions, and repository instructions before editing. The repository currently references `Agents/AGENTS.md`; if it is still absent, report the discrepancy and obtain the repository owner's direction before implementation.
2. Define a small, purpose-specific application-settings model with a versioned JSON representation. It shall represent the selected `AppearanceMode` and a collection of list zoom preferences keyed by stable identifiers. Use immutable or safely copied data at service boundaries; callers must not mutate persisted state through a retained collection reference.
3. Persist settings in an application-specific file under `%LOCALAPPDATA%\FinancialTracker1.0\settings.json`, separate from financial data. Create the parent directory when needed. Centralize the path and permit a test-specific path without changing production defaults.
4. Use only framework-provided JSON and file APIs; do not add packages, a database, registry-based settings, cloud sync, or a general-purpose configuration framework.
5. Provide an application-scoped settings service with asynchronous load/save operations suitable for UI startup and future presentation consumers. Define and document how concurrent updates are serialized or otherwise prevented from losing preference changes.
6. During application startup, load settings and apply the saved theme through the existing `IThemeService` before `MainWindow` is shown where practical. Preserve existing composition-root ownership and shutdown behavior. Do not move theme resolution or resource application into the settings serializer.
7. Define explicit behavior for first run, invalid values, unsupported settings-file versions, malformed JSON, and I/O/permission failures. A settings failure must not silently appear to be a successful load. Keep the application usable with documented defaults when safe, surface the failure through a focused result/diagnostic mechanism, and do not silently discard or overwrite an unreadable/corrupt file during startup.
8. Validate zoom identifiers and values at the settings boundary. Do not invent feature-specific identifiers; AGENT-009 defines stable identifiers for the lists it implements. Missing entries mean the 100% default.
9. Add focused tests for defaults, valid round trips, theme restoration/integration, independent list values, invalid settings, unsupported versions, I/O errors, and concurrent updates. Keep filesystem tests isolated in temporary locations and clean up only test-owned files. Use STA tests only where WPF resource or dispatcher behavior is actually exercised.
10. Document the settings file location, JSON versioning, default and validation rules, error behavior, startup integration, and the AGENT-009 consumption boundary.

### 4. Suggested structure (adapt to actual project conventions)

```text
src/FinancialTracker.Wpf/
  Presentation/
	Settings/
	  ApplicationSettings.cs
	  IApplicationSettingsService.cs
	  ApplicationSettingsService.cs
	  (focused settings serialization/model types as justified)
  App.xaml.cs                         (startup integration only if needed)
  WpfServiceCollectionExtensions.cs   (application-scoped registration)

tests/FinancialTracker.Wpf.Tests/
  (settings persistence and startup integration tests)

docs/
  AGENT-006-Application-Settings.md   (settings contract and integration notes)
```

This is illustrative, not permission to duplicate existing types or folders. Follow the actual merged code and the one-primary-type-per-file convention. Keep JSON serialization details out of ViewModels and the theme service.

### 5. Settings contract and failure handling

- First run: return the documented defaults (`System` appearance and no explicit list zoom entries); do not create or rewrite a settings file merely by loading defaults.
- Valid file: validate its version, enum values, list identifiers, and zoom values before applying any preference. Do not partially apply an invalid document.
- Invalid or unreadable file: preserve the original file during startup, return or report a clear failure through a documented, testable mechanism, and allow startup to continue with safe defaults only when the failure is explicitly observable. No broad catch-and-ignore behavior.
- Save: write a complete valid settings snapshot using a strategy that avoids leaving a partially written settings file on interruption. Report write failures; do not claim persistence succeeded if it did not.
- Versioning: include an explicit format version. Support only versions implemented by this assignment; reject unknown versions explicitly rather than guessing or silently resetting preferences. Do not add a migration framework.
- Updates: theme and each list's zoom preference must be independently updatable without accidentally discarding other current preferences. Serialize concurrent writes/updates or use an equivalent mechanism, and test that behavior.

### 6. Explicit exclusions

- No settings window, settings page, menu, shell, or feature UI; AGENT-007 and later assignments own presentation surfaces.
- No list-zoom behavior, input bindings, control scaling, list identifiers for future features, or DPI/multi-monitor work; AGENT-009 owns zoom behavior and its feature integration.
- No changes to AGENT-005 theme semantics, resource dictionaries, Windows theme detection, or theme-service ownership beyond the narrow startup integration necessary to apply a saved mode.
- No financial domain entities, financial persistence, SQLite, repositories, CSV/import, transactions, budgets, reconciliation, or changes to Domain/Application/Infrastructure financial behavior.
- No third-party packages, MVVM frameworks, registry persistence, encryption for non-sensitive preferences, backup system, or speculative settings framework.
- No unrelated refactoring, broad startup redesign, or changes to approved requirements.

### 7. Acceptance criteria

- [ ] A new install uses System mode and 100% for any list without a saved zoom preference.
- [ ] A selected Light, Dark, or System mode is restored before the main window is shown where practical, through the existing theme service.
- [ ] Appearance and independently keyed list zoom preferences survive application restarts.
- [ ] Only valid zoom percentages (70%–200% in 10-point increments) and nonempty stable identifiers are accepted; missing list entries remain 100% by default.
- [ ] Settings are stored as versioned JSON under `%LOCALAPPDATA%\FinancialTracker1.0\settings.json`, separately from financial data.
- [ ] First-run, malformed, unsupported-version, invalid-value, and I/O failure behavior is explicit, testable, and does not silently erase user settings.
- [ ] Concurrent updates cannot silently lose unrelated preference changes.
- [ ] No zoom interaction, feature UI, financial behavior, unauthorized package, or unrelated refactor is introduced.
- [ ] Applicable tests, formatting/static checks, and the solution build pass with zero warnings/errors.
- [ ] Desktop startup and shutdown are smoke-tested; report clearly if the environment prevents runtime verification.
- [ ] Completion report lists files, design choices, verification evidence, dependencies, limitations, and deviations.

### 8. Verification scenarios

**SETTINGS-01: First run** — With no settings file, startup selects System mode and does not create a file just by loading defaults.

**SETTINGS-02: Theme restore** — Save Dark, restart, and verify Dark is selected and applied before the main window is shown.

**SETTINGS-03: Theme modes** — Round-trip Light, Dark, and System; the effective appearance remains governed by AGENT-005 behavior.

**SETTINGS-04: Independent lists** — Save different valid zoom percentages for two identifiers, reload, and verify each is retained without affecting the other; an absent identifier defaults to 100%.

**SETTINGS-05: Validation** — Reject invalid enum values, empty identifiers, out-of-range or off-step zoom values, malformed JSON, and unsupported format versions without partially applying the document.

**SETTINGS-06: Storage failure** — Simulate read/write failures; verify errors are explicitly observable, startup remains usable where safe, and a failed startup read does not overwrite the original file.

**SETTINGS-07: Interrupted/concurrent writes** — Verify saves do not leave partial JSON and simultaneous preference changes retain all independent updates.

### 9. Agent workflow and stop condition

1. Obtain explicit owner approval of this assignment before making implementation changes.
2. Read `AGENTS.md`, the repository's required `Agents/AGENTS.md` guidance (resolve its absence with the owner before implementation), SES-001, the approved FRD/HLD, IMP-001, AGENT-005, and the current merged implementation.
3. Implement only settings persistence and the narrow startup integration authorized here; add focused tests and update the companion settings note.
4. Build and test the full solution, run applicable formatting/static checks, inspect dependency changes, and smoke-test launch/shutdown when possible.
5. Report results and unresolved issues for human review.
6. Stop after AGENT-006. Do not begin AGENT-007 or AGENT-009 without separate authorization.

### 10. Decision notes for review

- This assignment selects `%LOCALAPPDATA%\FinancialTracker1.0\settings.json` as the implementation path, consistent with HLD's proposed small JSON preferences file. Confirm or change that location before implementation if the product owner has a different application identity or data-directory policy.
- ConceptualDesign FRD-UI-006–009 specifies 70%–200% in 10-point increments, and HLD v2.1 records this as the approved correction under HLD-UI-022. Where the older Section 20.4 prose still says 75%–200%, use the approved v2.1 correction; no new range decision is delegated to AGENT-009.
- The settings service owns persisted preference state, not theme behavior or zoom interaction. AGENT-005 remains the theme authority; AGENT-009 consumes the independent per-list preference contract.
