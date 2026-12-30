# Financial Tracker 1.0
## Agent Assignment 003: Minimal Custom MVVM Infrastructure

**Assignment ID:** AGENT-003  
**Status:** Ready for execution  
**Prerequisites:** AGENT-001 and AGENT-002 accepted  
**Suggested branch:** `feature/agent-003-mvvm-foundation`  
**Scope:** Reusable presentation infrastructure and corresponding MSTest coverage only

## 1. Objective

Implement a small, internally maintained MVVM foundation for the WPF presentation layer without third-party MVVM packages. Deliver `ViewModelBase`, `RelayCommand`, and `AsyncRelayCommand`, with clear behavior, focused documentation, and comprehensive tests. Do not implement financial features or navigation.

## 2. Authoritative Standards

Read `AGENTS.md`, `docs/CODING_STANDARDS.md`, the available FRD/HLD, and the existing WPF startup implementation before changing code. SES-001 and approved HLD decisions govern all work. Preserve the four-layer project reference boundaries, one type per file, XML documentation, constructor injection, and the approved two-parameter limit (use a cohesive parameter object only when justified).

Do not reinterpret requirements or change approved documentation. Report any actual conflict.

## 3. Authorized Components

Place production types under an appropriate `FinancialTracker.Wpf` namespace/folder, such as `Presentation/Mvvm`, because these types depend on WPF presentation contracts. Place their tests in `FinancialTracker.Wpf.Tests`. Avoid adding another production project.

### 3.1 ViewModelBase

- Implement `INotifyPropertyChanged`.
- Provide a protected, focused property setter that compares values using `EqualityComparer<T>.Default`, changes the backing field only when necessary, and raises `PropertyChanged` only for actual changes.
- Use `CallerMemberName` to avoid repeated property-name literals.
- Expose an appropriate protected notification method for dependent/computed properties.
- Raise notifications synchronously on the calling thread; document that ViewModels updating WPF-bound properties must marshal to the UI thread as appropriate. Do not silently create a dispatcher or capture a synchronization context.
- Do not add validation, navigation, persistence, logging, or disposal infrastructure without demonstrated need.

### 3.2 RelayCommand

- Implement `ICommand` for parameterless synchronous actions.
- Accept a required `Action` and an optional `Func<bool>` predicate, consistent with the parameter limit.
- Implement `CanExecute`, `Execute`, and `CanExecuteChanged`.
- Provide a documented way to notify WPF that `CanExecute` should be reevaluated.
- Do not silently swallow execution exceptions.
- Define and test behavior when `Execute(object?)` is invoked while `CanExecute` is false. Prefer guarding against execution rather than bypassing the predicate.
- Avoid generic command variants and WPF `CommandManager` coupling unless required by an approved use case.

### 3.3 AsyncRelayCommand

- Implement `ICommand` for parameterless asynchronous actions with `CancellationToken` support.
- Accept a required `Func<CancellationToken, Task>` and optional `Func<bool>` predicate.
- Prevent unintended concurrent execution of the **same command instance**.
- Expose read-only execution state and a cancellation operation; make `CanExecuteChanged` reflect running/completed state.
- Provide a `Task`-returning execution path usable by tests and application code; keep the `ICommand.Execute` adapter safe from unobserved exceptions. Do not use `async void` except where the `ICommand` event-style contract makes it unavoidable, and ensure faults are observed and handled through a clearly documented policy.
- Treat cancellation distinctly from failure. Ensure state resets and notifications occur on success, cancellation, and fault.
- Document UI-thread expectations for command execution and event notification. Do not introduce background threads automatically for asynchronous work.
- Avoid a global exception handler, third-party library, or speculative framework abstraction.

**Error-policy design constraint:** If a safe, minimal exception-reporting policy cannot be implemented without adding a new application-wide mechanism, report the tradeoff and choose a narrow, testable approach that does not swallow or leave task failures unobserved. Do not invent an application logging architecture.

## 4. Dependency Injection and Startup

- Preserve the AGENT-002 composition root, provider ownership, disposal, and existing main-window behavior.
- Verify DI registration uses `ValidateScopes = true` and `ValidateOnBuild = true` as recommended in the AGENT-002 review; if absent, add this focused configuration change and test that registrations validate.
- Do not register unused MVVM base types or command classes in DI. Register concrete ViewModels only when actually required.
- Do not use ServiceLocator or resolve `IServiceProvider` in ViewModels.
- Do not add an artificial demonstration screen solely to exercise MVVM components.

## 5. Test Requirements

Add meaningful MSTest coverage for each component:

**ViewModelBase**
- Property notification on actual value change.
- No notification when the value is unchanged.
- Correct property name and computed-property notification.
- Equality behavior for reference and value types where relevant.

**RelayCommand**
- Required delegate validation.
- Execute invokes action exactly once when enabled.
- Disabled command does not execute.
- Predicate controls `CanExecute`.
- Notification event can be raised and observed.
- Action exceptions remain observable.

**AsyncRelayCommand**
- Async execution completes and can be awaited in tests.
- Running state and `CanExecute` transitions are correct.
- Concurrent invocation is blocked.
- Cancellation requests propagate to the token and restore state.
- Exceptions are observed and follow the documented policy.
- Completion, cancellation, and failure all reset execution state.
- `CanExecuteChanged` notifications are raised at appropriate transitions.

Avoid timing-sensitive sleeps; use `TaskCompletionSource` or equivalent deterministic coordination. Test without requiring a visible WPF window wherever possible.

## 6. Verification

1. Restore and build the full solution with zero warnings/errors.
2. Run `dotnet format --verify-no-changes`.
3. Execute all four MSTest projects and report passed/failed/skipped counts.
4. Verify DI registrations using build-time validation and targeted tests.
5. Inspect new dependencies and confirm no MVVM packages were introduced.
6. Verify the WPF application still launches, displays one main window titled **Financial Tracker 1.0**, and shuts down cleanly on a Windows desktop. If runtime verification is unavailable, state that explicitly.
7. Check that each new type has its own file, XML documentation is complete, and method parameter counts comply with SES-001.

## 7. Prohibited Work

Do not implement navigation, `ViewModelFactory`, financial domain objects, transactions, repositories, SQLite schema, CSV import, budgeting, reconciliation, financial calculations, new UI screens, or unrelated refactoring. Do not add CommunityToolkit.Mvvm, Prism, ReactiveUI, or other MVVM frameworks. Do not alter approved standards or HLD decisions.

## 8. Acceptance Criteria

- [ ] `ViewModelBase` implements reliable property notifications.
- [ ] `RelayCommand` implements documented synchronous command semantics.
- [ ] `AsyncRelayCommand` supports cancellation, prevents overlapping runs, and observes failures.
- [ ] All three types are small, focused, documented, and independently tested.
- [ ] DI validation is enabled and tested without introducing ServiceLocator.
- [ ] Existing WPF startup and shutdown remain intact.
- [ ] No unapproved production dependencies or financial functionality were added.
- [ ] Solution builds with zero warnings/errors; formatting verification passes.
- [ ] All MSTest projects pass.
- [ ] WPF launch/shutdown verified or honestly marked unverified.

## 9. Completion Report

**A. Files changed:** List each file and its purpose.  
**B. Design choices:** Describe command execution, cancellation, exception observation, and thread-affinity behavior.  
**C. Build/format results:** Include commands and warnings.  
**D. Tests:** Give per-project counts and key cases covered.  
**E. DI/lifecycle:** Confirm validation, ownership, and startup behavior.  
**F. Dependencies:** List newly introduced packages, if any.  
**G. Deviations/risks:** Identify unresolved design questions and limitations.  
**H. Runtime verification:** State what was actually launched and observed.

## 10. Stop Condition

Implement **AGENT-003 only**. Report results and stop. Do not proceed to AGENT-004 or begin financial business logic without explicit authorization.
