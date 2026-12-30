# Financial Tracker 1.0
## Agent Assignment 002: Dependency Injection and WPF Application Startup

**Assignment ID:** AGENT-002  
**Status:** Ready for execution  
**Prerequisite:** AGENT-001 completed and merged into `main`  
**Scope:** Composition root, constructor injection, WPF lifecycle, verification, and administrative standards correction  
**Suggested branch:** `feature/agent-002-di-startup`

## 1. Objective

Establish a minimal, reliable WPF application startup and shutdown path using `Microsoft.Extensions.DependencyInjection`. Preserve the approved four-layer architecture and avoid introducing financial functionality, persistence, navigation, or a general-purpose MVVM framework.

## 2. Authoritative Instructions

Before editing, read `AGENTS.md`, `docs/CODING_STANDARDS.md`, the available FRD and HLD, and AGENT-001's implementation. Respect approved SES-001 and architectural decisions. Do not reinterpret conflicting requirements silently. Report any conflict and use the least intrusive compliant approach.

The application is **Financial Tracker 1.0**; the earlier application was Revision 0.

## 3. Authorized Implementation

### 3.1 Composition Root

- Configure `Microsoft.Extensions.DependencyInjection` in the WPF startup boundary (`FinancialTracker.Wpf`).
- Register only services actually needed for this assignment.
- Construct the initial window through the composition root, with explicit constructor dependencies where needed.
- Do not access `IServiceProvider` from views, ViewModels, domain objects, or application services.
- Do not implement a global static container, ServiceLocator, or ambient service resolution.
- Avoid interfaces or factories created solely to satisfy DI conventions.
- Keep service registrations in one discoverable location and document their lifetimes.

### 3.2 Startup and Shutdown

- Initialize the service provider during WPF startup, with a single clear owner.
- Show the existing minimal `MainWindow`, retaining the visible title **Financial Tracker 1.0**.
- Dispose the provider and owned services during orderly application shutdown.
- Handle startup failures without silently swallowing exceptions or leaving partially initialized resources undisposed.
- Avoid duplicate creation of the main window through both `StartupUri` and explicit DI construction.
- Do not create artificial asynchronous work or blocking startup operations.

### 3.3 Service Lifetimes and Ownership

- Prefer transient registration for the window and any minimal startup-only presentation object.
- Register singletons only when a genuine application-wide responsibility requires them.
- Do not introduce scoped services or an operation-scope abstraction until a real workflow requires them.
- Document which component owns the provider and who disposes it.
- Prevent singleton capture of shorter-lived services.
- If an owned disposable service is introduced, ensure its lifecycle is covered by a test.

### 3.4 Minimal Presentation Wiring

- Preserve existing XAML and window behavior as far as practical.
- If a minimal ViewModel is needed to demonstrate constructor injection, give it one focused responsibility and test its construction. Otherwise, demonstrate DI through window construction without inventing an unnecessary ViewModel.
- Do **not** implement `ViewModelBase`, `RelayCommand`, `AsyncRelayCommand`, navigation, or other MVVM infrastructure. These belong to a later assignment.

### 3.5 Documentation Status Correction

The user approved SES-001 on **December 29, 2026**. Existing documentation may still say "Proposed for approval" or "Pending" and may use the superseded application name "Financial Tracker 2.0".

- Correct the **administrative metadata only** in the approved Word and Markdown coding-standards versions **if both are available in the repository**: application name **Financial Tracker 1.0**, SES-001 version **1.0**, status **Approved**, approval date **December 29, 2026**.
- Preserve all normative technical requirements verbatim; do not silently rewrite or renumber them.
- Ensure `AGENTS.md` and HLD references are consistent, without modifying substantive design content.
- If the Word document cannot be edited faithfully or one version is missing, report the limitation and leave that file unchanged rather than generating an approximate replacement.
- Report all documentation edits separately from code changes.

## 4. Dependency Policy

Authorized new production package: `Microsoft.Extensions.DependencyInjection` and its required dependencies only. Use versions compatible with .NET 10. Do not add an alternative DI container, MVVM toolkit, ORM, SQLite provider, logging framework, or other package. Existing MSTest dependencies remain authorized.

## 5. Architectural Boundaries

| Project | Permitted production references |
|---|---|
| `FinancialTracker.Domain` | None |
| `FinancialTracker.Application` | Domain |
| `FinancialTracker.Infrastructure` | Application, Domain |
| `FinancialTracker.Wpf` | Application, Domain, Infrastructure |

- The WPF project owns the composition root.
- Domain and Application must remain independent of WPF, DI container types, and Infrastructure implementations.
- Preserve one type per file, complete documentation headers, focused methods, and the approved parameter-count policy.
- Do not introduce circular references or unrelated refactoring.

## 6. Verification and Tests

1. Restore and build the full solution with **zero warnings and zero errors**.
2. Run `dotnet format --verify-no-changes` and report its result.
3. Run all four MSTest projects and report passed, failed, and skipped counts.
4. Add focused tests for service registration and resolution, constructor dependencies, and provider disposal where practical. Keep WPF-specific runtime behavior out of tests that can run without a UI thread.
5. Verify the service provider is not resolved from business logic or ViewModels.
6. Check that `StartupUri` does not create a duplicate window.
7. On a Windows desktop environment, **launch the WPF application**, confirm exactly one main window appears with the correct title, then close it and verify clean shutdown. If UI launch cannot be tested, explicitly mark it **not verified**; compilation is not a substitute.
8. Inspect introduced NuGet packages and project references for unauthorized changes.

## 7. Prohibited Work

Do not implement financial entities, transactions, components, calculations, budgets, imports, repositories, SQLite schema, persistence, navigation, full MVVM infrastructure, background jobs, or new application features. Do not modify unrelated files. Do not proceed to AGENT-003 without explicit authorization.

## 8. Acceptance Criteria

- [ ] DI is configured solely at the WPF composition root.
- [ ] Initial window is constructed and displayed without ServiceLocator usage.
- [ ] Provider ownership and shutdown disposal are explicit.
- [ ] No duplicate main window is created.
- [ ] Registrations have justified lifetimes.
- [ ] Project boundaries remain intact.
- [ ] No unauthorized production dependencies or financial functionality were introduced.
- [ ] Solution restores and builds without warnings/errors.
- [ ] All tests pass; new DI tests verify meaningful behavior.
- [ ] Formatting verification passes.
- [ ] WPF launch and shutdown are verified on Windows, or clearly reported as unverified.
- [ ] SES-001 administrative status correction is completed where safely possible, or limitations are documented.

## 9. Required Completion Report

**A. Files created or modified:** Enumerate code and documentation changes separately.  
**B. Build and formatting:** Commands, results, warnings/errors.  
**C. Tests:** Per-project and total passed/failed/skipped.  
**D. Dependencies:** Direct and relevant transitive packages introduced.  
**E. Architecture:** Composition-root location, registrations, lifetimes, disposal owner, and dependency-boundary check.  
**F. Runtime verification:** Exactly what was launched and observed; distinguish unverified behavior.  
**G. Documentation:** SES-001 metadata updates or limitations.  
**H. Deviations and outstanding issues:** Explain each and request approval for any unresolved design decision.

## 10. Stop Condition

Implement **only AGENT-002**, verify and report results, then **stop**. Do not start the next assignment or expand scope without authorization.
