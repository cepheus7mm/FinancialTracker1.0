# Financial Tracker 1.0: Agent Instructions

## Authority
- Read `docs/CODING_STANDARDS.md` completely before changing code. It is the faithful Markdown transcription of approved SES-001; its original title still says Financial Tracker 2.0. The **current application is Financial Tracker 1.0** and the previous application was revision 0.
- Follow the approved FRD and HLD where available. If either is missing or ambiguous, do not invent financial rules; report the gap.
- The project owner must approve architectural exceptions and significant new dependencies.

## Implementation boundaries
- C# / .NET 10; WPF/XAML; SQLite through ADO.NET (`Microsoft.Data.Sqlite`); MSTest.
- Four production projects: Domain, Application, Infrastructure, Wpf. Each has its own MSTest project.
- Domain has no references to WPF or Infrastructure. Application references Domain; Infrastructure references Application and Domain; Wpf composes the application.
- Use constructor injection via `Microsoft.Extensions.DependencyInjection`; no ServiceLocator in business code. The composition root may resolve startup services.
- Implement minimal MVVM infrastructure internally. Avoid third-party packages unless genuinely necessary and approved.
- All long-running operations must keep the UI responsive and provide visible progress feedback.

## Scope control
- Implement only the assigned increment. No unrelated refactoring, speculative classes, unapproved schema, or unapproved financial business logic.
- Before coding, identify the affected layer, responsibility, dependencies, and tests.
- Apply the complete SES-001 rules, including documentation headers, one primary type per file, cohesive parameter objects when more than two parameters are needed, and complexity review thresholds.
- Add or update MSTest tests and documentation in the same change. Never silently swallow errors.
- Verify build, tests, formatting, and static analysis. If verification cannot run, report that explicitly; never claim a pass.

## Required handoff
Report: (1) files changed, (2) design decisions and rationale, (3) dependencies added, (4) build/test results, (5) standards deviations, (6) unresolved questions. Stop at the authorized scope.

## First authorized assignment
Create only the solution skeleton and eight projects, references, nullable/analyzer/editorconfig settings, and MSTest setup. Do not implement financial functionality, schema, repositories, DI startup, or MVVM yet. Stop and report for review.
