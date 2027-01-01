# Financial Tracker 1.0
## Agent Assignment 001: Solution Foundation

**Assignment ID:** AGENT-001  
**Status:** Ready for execution  
**Priority:** High  
**Scope:** Solution and project structure only  
**Authorized implementation:** Phase 1 of the development plan

This assignment is intentionally narrow. Its purpose is to establish a clean, buildable solution that conforms to our approved architecture and coding standards.

The agent is **not authorized to implement application functionality**.

---

## 1. Instructions for the Coding Agent

You are working on Financial Tracker 1.0, a C#/.NET 10 WPF desktop application.

The previous application was Financial Tracker Revision 0. This is a new implementation, not a refactoring of the original.

### Authoritative Documents

Before making changes, read:

1. `Agents/AGENTS.md`
2. `docs/CODING_STANDARDS.md`
3. `docs/ConceptualDesign.md`, if present
4. `docs/HLD.md`, if present

The approved coding standards are mandatory.

If an instruction conflicts with an approved standard, report the conflict rather than silently choosing an alternative.

Do not modify these documents.

---

## 2. Required Solution Structure

Create the following solution and projects:

```text
FinancialTracker1.0/
|
+-- FinancialTracker.slnx
+-- AGENTS.md
+-- .editorconfig
+-- Directory.Build.props
|
+-- docs/
|   +-- CODING_STANDARDS.md
|
+-- src/
|   +-- FinancialTracker.Domain/
|   +-- FinancialTracker.Application/
|   +-- FinancialTracker.Infrastructure/
|   +-- FinancialTracker.Wpf/
|
+-- tests/
    +-- FinancialTracker.Domain.Tests/
    +-- FinancialTracker.Application.Tests/
    +-- FinancialTracker.Infrastructure.Tests/
    +-- FinancialTracker.Wpf.Tests/
```

Preserve existing repository files and directories. Do not recreate or overwrite existing documentation.

### Production Projects

| Project | Type | Framework |
|---|---|---|
| FinancialTracker.Domain | Class Library | net10.0 |
| FinancialTracker.Application | Class Library | net10.0 |
| FinancialTracker.Infrastructure | Class Library | net10.0 |
| FinancialTracker.Wpf | WPF Application | net10.0-windows |

### Test Projects

Each production project shall have its own MSTest project.

All test projects shall target .NET 10. The WPF test project shall target `net10.0-windows`.

---

## 3. Project Dependencies

Configure references as follows:

| Project | Permitted Production References |
|---|---|
| Domain | None |
| Application | Domain |
| Infrastructure | Application, Domain |
| Wpf | Application, Domain, Infrastructure |

Each test project shall reference its corresponding production project.

Additional production references in test projects require justification.

**Circular dependencies are prohibited.**

---

## 4. Compiler and Code Quality Configuration

Configure:

- Nullable reference types enabled.
- Implicit usings enabled.
- Compiler warnings treated as errors.
- .NET code analysis enabled.
- Consistent formatting through `.editorconfig`.
- XML documentation generation for production projects.
- Appropriate C# language version for .NET 10.

Do not suppress warnings merely to obtain a successful build.

Do not introduce unnecessary code-analysis packages.

---

## 5. Dependency Restrictions

Use only the dependencies necessary to establish the solution.

Authorized dependencies:

- .NET 10 SDK and framework references.
- MSTest and its required test infrastructure.

Do not install:

- Entity Framework Core.
- Dapper.
- CommunityToolkit.Mvvm.
- Prism.
- Autofac.
- Other third-party architectural frameworks.

Although Microsoft.Extensions.DependencyInjection and Microsoft.Data.Sqlite are approved technologies, **their implementation is outside this assignment**.

---

## 6. Initial Project Content

Create only the minimum code required for successful compilation.

The WPF project may contain:

- `App.xaml`
- `App.xaml.cs`
- `MainWindow.xaml`
- `MainWindow.xaml.cs`

The main window should display:

**Financial Tracker 1.0**

No navigation, financial controls, or business functionality shall be implemented.

Remove unnecessary template-generated classes.

Do not create placeholder domain entities or repositories.

---

## 7. Testing

Configure MSTest discovery and execution for all four test projects.

Each test project shall contain one minimal infrastructure verification test.

These tests should verify that the test infrastructure operates correctly without inventing financial behavior.

### Required Verification

The agent shall:

1. Restore dependencies.
2. Build the complete solution.
3. Execute all tests.
4. Verify project references.
5. Verify that no unauthorized dependencies were introduced.
6. Report warnings and errors.

WPF startup may be verified manually if the agent's execution environment supports Windows desktop applications.

A successful compilation must not be reported as proof that the WPF application launched successfully.

---

## 8. Prohibited Work

The agent shall not:

- Implement financial entities.
- Create database tables.
- Create repositories.
- Implement dependency injection.
- Implement MVVM infrastructure.
- Implement navigation.
- Implement transaction processing.
- Modify approved documentation.
- Refactor unrelated code.
- Introduce architectural patterns not explicitly authorized.

**Do not proceed to AGENT-002 without authorization.**

---

## 9. Acceptance Criteria

The assignment is complete only when:

- [ ] All eight projects exist.
- [ ] All projects target the approved frameworks.
- [ ] Project references comply with the HLD.
- [ ] Nullable reference types are enabled.
- [ ] Compiler warnings are treated as errors.
- [ ] `.editorconfig` is present.
- [ ] The solution builds successfully.
- [ ] All MSTest projects execute successfully.
- [ ] No unauthorized dependencies exist.
- [ ] No financial functionality has been implemented.
- [ ] Existing repository content is preserved.

---

## 10. Required Completion Report

The agent shall provide:

**A. Files Created or Modified**

List all changes.

**B. Build Results**

Report success or failure, including warnings.

**C. Test Results**

Report tests executed, passed, failed, and skipped.

**D. Dependency Verification**

Identify all NuGet packages introduced.

**E. Architectural Compliance**

Confirm project references and dependency direction.

**F. Deviations**

Identify any deviations from the approved standards.

**G. Outstanding Issues**

List anything requiring further design or authorization.

---

## 11. Final Agent Instruction

> Implement only the solution foundation described in AGENT-001.
>
> Follow the approved coding standards without exception unless an explicit conflict is identified.
>
> Do not expand the scope, introduce financial functionality, or make unapproved architectural decisions.
>
> Complete the build and test verification, provide the required report, and stop.

### Recommended Git Workflow

Work in a dedicated branch named `feature/agent-001-solution-foundation` so changes can be reviewed before merging.
