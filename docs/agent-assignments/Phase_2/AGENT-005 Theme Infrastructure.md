# Financial Tracker 1.0
## AGENT-005: WPF Theme Infrastructure

| Field | Value |
|---|---|
| Assignment | AGENT-005 |
| Phase | 2: Presentation Foundation |
| Status | Authorized implementation assignment; human review required before merge |
| Prerequisite | AGENT-004 merged into main; inspect actual merged ResourceDictionary names/keys |
| Governing documents | Conceptual Design FRD-UI-002–005; HLD-001 v2.1 Section 20.2–20.3 (HLD-UI-005–012); IMP-001 Section 4; SES-001; AGENTS.md |
| Technology | C#/.NET 10, WPF/XAML, existing internal MVVM and DI infrastructure |
| Implementation authorized | **Only the bounded scope below** |

### 1. Objective

Implement reusable Light, Dark and System theme **runtime behavior** using the shared styling resources delivered by AGENT-004. Users must be able to change the selected appearance mode while the app runs. In System mode, the effective appearance follows the Windows **application** light/dark preference and updates when that preference changes. Theme changes must not recreate the MainWindow, interrupt navigation or lose active presentation state.

The **selected mode** (`Light`, `Dark`, `System`) is distinct from the **effective appearance** (`Light`, `Dark`). On a new session with no persisted preference, the selected mode defaults to `System`. AGENT-006 will later persist and restore the selected mode; AGENT-005 must expose a clean integration point without implementing storage.

### 2. Authorized implementation

1. Inspect merged AGENT-004 dictionaries, semantic brush keys, merge order, existing App.xaml and startup/DI ownership. **Reuse and extend** rather than replace them.
2. Add paired Light and Dark theme dictionaries containing the **same semantic keys** for theme-dependent brushes and other necessary tokens. Keep shared control styles and layout tokens centralized, not duplicated between theme dictionaries.
3. Add a focused theme-mode model (Light/Dark/System) and a theme service exposing selected mode, effective appearance and an operation to change mode. Prefer an interface only where needed for DI, tests or presentation consumers.
4. At startup, initialize the theme to System **before the main window becomes visible where practical**. Resolve the effective theme from the Windows application-theme preference, not from a generic high-contrast or desktop-background guess.
5. When Light or Dark is explicitly selected, apply it regardless of later Windows theme changes. When System is selected, follow the Windows application preference, including changes while running.
6. Apply a theme by replacing/updating the dedicated theme ResourceDictionary within the application resources; avoid rebuilding windows, ViewModels or control trees. Preserve resource dictionary merge order and semantic `DynamicResource` bindings.
7. Subscribe to the relevant Windows theme-change notification through a small, clearly owned WPF/Windows adapter. Unsubscribe/dispose at shutdown; marshal theme changes to the WPF UI dispatcher as required.
8. Expose a minimal, testable mechanism for changing selected mode without adding the AGENT-007 shell or a full settings screen. A small temporary test/demo entry point may be used if necessary, but do not create unrelated feature UI.
9. Add focused tests for mode selection, effective theme resolution, resource key parity, runtime switching, system-change response, lifecycle and error handling. Use STA-compatible tests for WPF resource loading.
10. Document resource responsibilities, mode behavior, DI lifetime and the AGENT-006 settings integration point.

### 3. Explicit exclusions

- **No persistence** of theme choice, settings file, JSON serialization, profile loading or preference migration. AGENT-006 owns those.
- No MainWindow shell redesign, navigation menu, status bar, dashboard, settings page or feature-specific ViewModels. AGENT-007/008 own those.
- No list zoom, DPI manifest work or multi-monitor scaling behavior. AGENT-009 owns those.
- No changes to Domain, Application financial workflows, Infrastructure SQLite, CSV import, investments or reconciliation.
- No third-party theme frameworks, MVVM toolkit or new packages without explicit authorization.
- No duplicated standard control styles, hard-coded theme colors in feature views or broad AGENT-004 refactors.
- Do not assume AGENT-003's final state without inspecting main. Preserve existing startup, DI and shutdown behavior.

### 4. Suggested structure (adapt to actual merged project)

```text
src/FinancialTracker.Wpf/
  Resources/
    Themes/
      Light.xaml
      Dark.xaml
    Styles/
      (existing AGENT-004 dictionaries, reused)
  Presentation/
    Theming/
      AppearanceMode.cs
      EffectiveAppearance.cs
      IThemeService.cs           (only if useful)
      ThemeService.cs
      WindowsThemePreference.cs  (focused Windows adapter)
  App.xaml                       (minimal dictionary merge)
  App.xaml.cs                    (startup/shutdown integration only if necessary)

tests/FinancialTracker.Wpf.Tests/
  (focused theme behavior and STA resource tests)
```

Do not create a duplicate resource tree if AGENT-004 uses different approved paths. Follow the repository's one-type-per-file, XML documentation, cohesive parameter objects and other SES-001 rules.

### 5. Behavioral contract

| Selected mode | Windows application preference | Effective appearance |
|---|---|---|
| Light | Light or Dark | Light |
| Dark | Light or Dark | Dark |
| System | Light | Light |
| System | Dark | Dark |

- Switching Light → Dark → Light updates theme resources immediately, without restarting.
- Switching Light/Dark → System resolves the current Windows application preference immediately.
- A Windows preference change updates the app **only when System is selected**.
- An explicit Light/Dark selection must not be overwritten by Windows preference notifications.
- Repeated selection of the current mode should be harmless and should not accumulate dictionaries, handlers or resource leaks.
- If Windows preference cannot be read, use a documented deterministic fallback (recommended: Light), report a diagnostic safely and keep the app usable. The fallback is not a new selected mode.
- On shutdown, release event subscriptions and any owned resources. Theme notifications arriving during shutdown must not throw or access disposed UI.

### 6. DI and settings integration boundary

The WPF composition root owns theme-service registration and disposal. Choose a lifetime consistent with application-wide appearance and event subscriptions (typically application-scoped singleton). The theme service may depend on a small Windows preference adapter and WPF resource application adapter, not on financial Application services.

Expose a method for AGENT-006 to apply a loaded `AppearanceMode` during startup, **before window display**. AGENT-005 must not read/write a settings file or invent a settings storage contract. Selected mode and effective appearance should be separately observable for future settings UI and tests.

### 7. Acceptance criteria

- [ ] Light and Dark dictionaries have identical required semantic theme keys and load successfully.
- [ ] Shared AGENT-004 control styles continue to resolve resources under both themes.
- [ ] Light, Dark and System selections produce the expected effective appearance.
- [ ] Switching themes while running updates visible controls without window recreation or loss of state.
- [ ] System mode follows Windows **application** theme changes during the session.
- [ ] Explicit Light/Dark modes remain unchanged when Windows preference changes.
- [ ] Default selected mode is System in the absence of loaded settings.
- [ ] Service initialization and disposal are safe; subscriptions are not leaked or duplicated.
- [ ] No settings persistence, new feature UI, unrelated code or unauthorized package changes.
- [ ] Solution build, formatting/static checks and applicable MSTest suites pass with zero warnings/errors.
- [ ] Desktop launch, theme switching and shutdown are smoke-tested.
- [ ] Completion report identifies files, tests, commands/results, limitations and any deviation.

### 8. Verification scenarios

**THEME-01:** Startup with no settings: selected System, effective appearance matches Windows application preference (or documented fallback).

**THEME-02:** Select Dark from Light: existing window updates; semantic resources and controls remain usable.

**THEME-03:** Select Light while Windows prefers Dark: effective Light remains after Windows theme-change notification.

**THEME-04:** Select System while Windows prefers Dark: effective Dark applies immediately; subsequent Windows preference change to Light updates the app.

**THEME-05:** Repeated theme changes: no duplicate theme dictionaries or leaked event handlers.

**THEME-06:** Both dictionaries contain matching semantic keys and no missing-resource errors under STA resource-load tests.

**THEME-07:** Shutdown after subscribing to Windows notifications: no callbacks access disposed resources.

**THEME-08:** A simulated Windows-preference read failure uses deterministic fallback without crashing startup.

### 9. Agent workflow and stop condition

1. Create a dedicated branch from current main.
2. Read `AGENTS.md`, SES-001, HLD, IMP-001 and this assignment; inspect AGENT-004 implementation.
3. Implement only the authorized theme infrastructure and focused tests.
4. Build and test the full solution; run applicable formatting/static checks and a desktop smoke test.
5. Report exact changes, verification evidence and any unresolved behavior; submit PR for human review.
6. **Stop. Do not start AGENT-006 or merge without review/authorization.**

### 10. Phase boundary

Phase 2 presentation work is authorized independently of unresolved financial-domain Gate 1 documentation. This assignment does not authorize Phase 3/4 financial-domain or persistence implementation.
