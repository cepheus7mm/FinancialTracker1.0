# Financial Tracker 1.0
## AGENT-009: Shared List Zoom and Windows DPI Awareness

| Field | Value |
|---|---|
| Assignment | AGENT-009 |
| Phase | 2: Presentation Foundation |
| Status | Approved for implementation by the project owner on 2027-01-01 |
| Prerequisites | AGENT-006 and AGENT-008 accepted; inspect current WPF shell, navigation, settings persistence, shared styles, and application manifest/configuration |
| Governing documents | Conceptual Design FRD-UI-006–011 and Scenarios UI-03–07; HLD-001 v2.1 Sections 20.4–20.5 (HLD-UI-020–026, including approved HLD-UI-022 range correction); IMP-001 Section 4; SES-001; AGENTS.md; AGENT-006 settings note; AGENT-008 navigation note |
| Technology | C#/.NET 10, WPF/XAML, existing internal MVVM and DI infrastructure |
| Implementation authorized | Only after owner approval, and only for the bounded scope below |

### 1. Objective

Implement reusable per-list zoom behavior and verify/configure Windows display scaling support. Data-oriented lists shall zoom independently through Ctrl+Mouse Wheel, reset with Ctrl+0, and retain valid user-selected percentages across sessions using the existing AGENT-006 settings contract. The WPF application shall remain readable and usable at supported Windows scaling and when moved between monitors with different DPI, without applying DPI scaling twice or requiring restart.

This assignment supplies shared presentation infrastructure only. It does not create financial feature lists, feature workflows, or financial data.

### 2. Authoritative behavior

#### List zoom (FRD-UI-006–009; HLD-UI-020–022, 026)

- Supported zoom values are **70% through 200% in 10-percentage-point increments**, including 100%. The default for an unsaved list is 100%.
- Each Ctrl+Mouse Wheel Up notch increases the focused list's zoom by one step; each Down notch decreases it by one step, bounded to the supported minimum and maximum. Handle partial wheel deltas without losing accumulated input or generating multiple steps for a single notch.
- Mouse-wheel input without Ctrl retains normal list scrolling and is not consumed by zoom behavior.
- Ctrl+0 while the list has focus returns that list to 100% and persists the resulting preference.
- Zoom affects list content typography and dimensions, including row height, column headers, and relevant spacing. It does not scale unrelated controls or the application window.
- Lists have independent values. Changing one list must not affect another list's zoom, application theme, Windows display scaling, list data, current selection, virtualization, or normal scrolling.
- Persist selected zoom by stable list identifier through AGENT-006's `IApplicationSettingsService`. Apply a saved value when a list initializes; absent values use 100%.
- HLD Section 20.4 contains older prose saying 75% minimum; the approved FRD and HLD v2.1 HLD-UI-022 correction set 70%–200%. The corrected range governs.

#### Windows display scaling (FRD-UI-010–011; HLD-UI-023–025)

- Verify and configure the WPF process to be **per-monitor DPI-aware (PerMonitorV2 where supported by the target Windows version and WPF runtime)** using the supported application manifest/project configuration, if the current effective configuration does not already provide it.
- The application shall remain usable at 100%, 125%, 150%, and 200% Windows scaling, including 4K at 150%, and when moved between monitors with different scaling levels without restart.
- Use WPF device-independent layout and existing adaptive shell composition. Do not manually multiply dimensions by monitor DPI when WPF already scales them.
- List zoom and OS display scaling are independent: DPI changes do not modify or persist list zoom preferences, and list zoom must not compensate for DPI scaling.
- Do not add a user setting to override Windows DPI scaling.

### 3. Authorized scope

1. Inspect the AGENT-006 settings model/service and confirm its zoom bounds/default and `UpdateListZoomAsync` behavior; inspect the AGENT-007/008 shell, shared resource dictionaries, target framework, app manifest/project configuration, and test patterns. Reuse existing contracts and avoid unrelated changes.
2. Implement one reusable WPF list-zoom behavior/component in a shared presentation location (for example `Presentation/Behaviors`). It shall support the approved data-list controls justified by the current and near-term WPF architecture; do not duplicate behavior in each feature view.
3. Keep zoom adjustments within the approved discrete values and preserve ordinary wheel scrolling, input focus, list selection, virtualization, and control lifetime. Do not scale the entire list with a `RenderTransform` or otherwise disrupt hit testing, virtualization, scrolling, or layout.
4. Provide a clear, testable boundary for each consuming list's stable identifier and selected zoom percentage. Keep list identity stable across application sessions and independent across different lists. Do not use display labels, window instances, or transient object identity as persisted keys.
5. Load the initial zoom and persist later changes through AGENT-006's settings contract. Use explicit dependency/binding/callback flow consistent with the existing MVVM and DI patterns. Do not introduce a static global settings provider, resolve `IServiceProvider` from controls/ViewModels, or serialize preferences directly in XAML/code-behind.
6. Make persistence asynchronous where required to avoid blocking UI input. Serialize or coalesce repeat updates safely without losing the latest user-selected value. Surface failures explicitly through the existing presentation error/feedback boundary when one exists; do not silently claim a preference persisted when the save failed. Do not invent a broad error-reporting subsystem for this assignment.
7. Define what happens when the user changes zoom before the persisted preference has finished loading; prevent a late load from unexpectedly overwriting an intentional interaction. Ensure event subscriptions, input handlers, and any pending async work are detached/cancelled or safely completed when the list is unloaded/disposed.
8. Verify effective process DPI-awareness configuration. Add/adjust only the manifest or project configuration needed to achieve the approved PerMonitorV2 behavior. Do not add manual DPI transforms, monitor-specific preference storage, or unrelated window-layout redesign.
9. Add focused automated tests for zoom boundaries/steps/default/reset, modifier and wheel handling, per-list independence, preservation of regular scrolling and list state, settings round trips/load/save failures, and attach/detach lifecycle. Add appropriate Windows-specific verification for DPI-awareness configuration; do not make portable unit tests depend on a particular monitor.
10. Document the behavior contract, settings-service integration, stable-identifier rule, DPI-awareness configuration/result, testable limits, and manual multi-monitor/150% verification.

### 4. List identity and current UI boundary

AGENT-006 persists zoom preferences by caller-supplied stable list identifier; AGENT-008 navigation currently presents placeholders and does not provide production financial data lists. Therefore:

- Define and test the behavior's stable identifier contract, and define identifiers only for production list controls actually integrated in this assignment.
- Do not invent or register feature-specific list IDs for future transaction, budget, holdings, or reconciliation screens that do not yet exist.
- A test-only control may use an isolated test identifier. Do not add a production demo feature screen solely to exercise zoom.
- Future feature assignments shall use the same shared behavior and their own documented, stable list identifiers.

### 5. Suggested structure (adapt to actual project conventions)

```text
src/FinancialTracker.Wpf/
  Presentation/
	Behaviors/
	  ListZoomBehavior.cs                 (shared Ctrl+wheel/Ctrl+0 behavior)
	  (small focused contracts only if required)
	Settings/                             (reuse AGENT-006; no duplicate settings store)
  (application manifest/project config only if required)

tests/FinancialTracker.Wpf.Tests/
  (STA-compatible behavior and lifecycle tests)

docs/
  AGENT-009-List-Zoom-and-DPI.md
```

This structure is illustrative. Inspect the existing project and use one primary type per source file. Do not add packages or duplicate the settings service.

### 6. Explicit exclusions

- No financial list implementation, feature view, sample financial data, financial behavior, transactions, budgets, holdings, reconciliation, or changes to Domain/Application/Infrastructure.
- No new navigation, shell redesign, settings UI, theme implementation, theme persistence changes, or changes to AGENT-008 navigation semantics.
- No alternate zoom ranges, continuous/non-step zoom, application/window-wide zoom, global font scaling, or custom DPI multiplication.
- No DPI preference override, monitor-specific settings, resolution detection UI, display calibration tool, or restart requirement.
- No `RenderTransform`-based whole-list scaling that breaks virtualization, hit testing, selection, layout, or ordinary scrolling.
- No third-party behavior/MVVM/DPI packages, global service locator, speculative behavior framework, duplicated per-feature zoom code, or unrelated refactoring.
- Do not change AGENT-006's versioned JSON storage contract or add a competing preferences file. Do not weaken existing DI ownership or validation.

### 7. Acceptance criteria

- [ ] Supported zoom levels are exactly 70%–200% in 10-point steps, with 100% default and Ctrl+0 reset.
- [ ] Ctrl+wheel changes only the focused list one step per wheel notch, with partial deltas handled consistently and bounds enforced; wheel without Ctrl scrolls normally.
- [ ] Zoom updates list typography, row/column-header dimensions, and relevant spacing while preserving data, selection, virtualization, hit testing, and scrolling.
- [ ] Each integrated list has a stable, documented identifier and independently restores/persists its percentage through AGENT-006; changing one does not overwrite unrelated settings.
- [ ] A late settings load cannot overwrite a newer user choice; async persistence failures and invalid settings are explicitly handled, not silently reported as success.
- [ ] Behavior handlers and async operations do not accumulate or act on unloaded/disposed controls.
- [ ] Effective WPF process DPI awareness is verified and PerMonitorV2 is configured where supported if necessary.
- [ ] WPF relies on device-independent sizing; no double DPI scaling or coupling between DPI and list zoom is introduced.
- [ ] The application remains usable at 100%, 125%, 150%, and 200% scaling; mixed-monitor moves do not require restart, subject to recorded manual verification availability.
- [ ] No feature lists, financial workflows, theme/navigation changes, unauthorized packages, or unrelated refactors are added.
- [ ] Focused WPF tests, all existing tests, full solution build, and configured formatting/static checks pass with zero warnings/errors.
- [ ] Manual checks cover Ctrl+wheel, Ctrl+0, ordinary scrolling, both themes, 150% scaling, and moving between differently scaled monitors where hardware/runtime is available; limitations are reported honestly.
- [ ] Completion report lists changed files, behavior and identifier contracts, DPI configuration/evidence, tests/build/format results, manual checks, dependencies, and deviations.

### 8. Verification scenarios

**ZOOM-01: Initial/default** — With no saved value for a list identifier, attach the behavior and verify 100% is applied.

**ZOOM-02: Step and bounds** — Verify Ctrl+wheel changes one 10-point step, never exceeds 70%–200%, and can reach every supported value including 100%.

**ZOOM-03: Reset and ordinary scroll** — At a nondefault level, Ctrl+0 returns to 100%; wheel without Ctrl continues normal scrolling without changing zoom.

**ZOOM-04: Independent persistence** — Change two list identifiers to different valid values, restart/reload through AGENT-006, and verify both values persist independently; an unset ID remains 100%.

**ZOOM-05: Interaction preservation** — Verify row/header/content sizing changes without losing selection/data or breaking virtualization, hit testing, and scroll behavior.

**ZOOM-06: Load/input race and lifecycle** — Delay settings load, change the zoom before load completes, and verify the user's newer choice wins; unload/reload controls and verify no duplicate handlers or stale updates.

**ZOOM-07: Persistence failure** — Simulate settings save failure and verify the failure is observable and not represented as a successful durable save.

**DPI-01: Awareness configuration** — Inspect the built application manifest/effective process awareness and verify PerMonitorV2 where supported.

**DPI-02: Scale matrix** — Verify readable, unclipped shell/list content at 100%, 125%, 150%, and 200%; test 4K at 150% where available.

**DPI-03: Mixed-DPI transition** — Move the running window from a 150% monitor to a 100% monitor (and back where possible); verify layout adapts without restart or double scaling, and saved list zoom does not change.

### 9. Agent workflow and stop condition

1. Obtain explicit owner approval of this assignment before making implementation changes.
2. Read `Agents/AGENTS.md`, SES-001, the approved FRD/HLD, IMP-001, AGENT-004 through AGENT-008, and inspect the actual merged code/configuration.
3. Confirm the AGENT-006 persistence API, the corrected zoom range, current stable list identifiers, and actual DPI-awareness baseline before implementation.
4. Implement only shared list zoom, required settings integration, and DPI-awareness/configuration work within this assignment; add focused tests and update the companion note.
5. Build and test the full solution, run formatting/static checks, inspect dependency changes, verify the built DPI configuration, and perform manual mixed-DPI smoke checks where possible.
6. Report test and runtime evidence, any environment limitations, and unresolved issues for human review.
7. Stop after AGENT-009. Do not begin feature presentation or financial behavior assignments without separate authorization.

### 10. Phase boundary

AGENT-009 completes shared list zoom and Windows DPI/display-scaling infrastructure only. Feature lists consume it in their respective approved feature assignments. This work does not close Gate 2 by itself; the implementation plan's other presentation acceptance criteria and review gate remain in force.
