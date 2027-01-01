# Financial Tracker 1.0
## Implementation Plan: IMP-001

| Document control | Value |
|---|---|
| Document ID | IMP-001 |
| Version | 0.1 |
| Status | Draft, awaiting approval |
| Architectural baseline | HLD-001 v2.0 |
| Governing standards | SES-001 |
| Functional baseline | ConceptualDesign.md (FRD) |

## 1. Implementation Strategy

Use an **incremental, dependency-driven approach**. Build shared infrastructure and domain foundations horizontally, then implement complete business features vertically. No coding agent receives an assignment until responsibilities, prerequisites, scope, acceptance criteria, and applicable design decisions are documented.

1. Every assignment has a unique identifier and references approved requirements.
2. Scope and prohibitions are explicit; agents may not make unapproved architectural decisions.
3. Appropriate automated tests accompany each increment.
4. Builds must have zero warnings and errors.
5. Changes are reviewed before merging; financial invariants receive regression tests.
6. Unrelated functionality is prohibited; this plan is updated as implementation progresses.

## 2. Current Implementation Baseline

| Assignment | Description | Status |
|---|---|---|
| AGENT-001 | Solution foundation | Complete |
| AGENT-002 | Dependency injection and startup | Complete |
| AGENT-003 | Custom MVVM infrastructure | Implemented and revised; final merge verification outstanding |

Preserve four production projects (`Domain`, `Application`, `Infrastructure`, `Wpf`) and their corresponding MSTest projects.

## 3. Phase 1: Detailed Design Completion

**Objective:** Resolve HLD 2.0 implementation details before financial domain code is authorized.

| Assignment | Subject | Deliverable |
|---|---|---|
| DESIGN-001 | FRD-to-HLD traceability | Requirements traceability matrix |
| DESIGN-002 | Domain contracts | Entity and value-object specifications |
| DESIGN-003 | Database schema | Tables, relationships, constraints, indexes |
| DESIGN-004 | Repository contracts | Persistence interfaces and transaction boundaries |
| DESIGN-005 | Financial-event validation | Cross-aggregate validation rules |
| DESIGN-006 | Reconciliation algorithms | Statement matching and downstream invalidation |
| DESIGN-007 | CSV Import Mapping, Interpretation, and Duplicate Detection | Versioned import profiles, batch provenance, interpretation, preview, duplicate review, and selective commit specifications (AMD-P1-BLOCKERS-001, IMP-001–008) |

These are **design assignments, not coding assignments**. They may produce specifications, interfaces for review, and SQL design, but shall not implement financial functionality.

**Gate 1: Detailed Design Approved.** Entity responsibilities, aggregate boundaries, invariants, persistence relationships, transaction boundaries, and FRD verification mappings are documented; no unresolved design issue blocks foundational implementation.

**Gate 1 status:** Open. AMD-P1-BLOCKERS-001 resolutions are approved and incorporated into DESIGN-002 through DESIGN-007 by revision; integrated DESIGN-003 DDL verification against SQLite and the remaining Phase 1 findings must be completed before Gate 1 closes. Approval of this amendment does not authorize financial-domain coding.

## 4. Phase 2: Presentation Foundation

**Objective:** Establish shared WPF presentation infrastructure independently of financial domain details.

| Assignment | Subject | Deliverable |
|---|---|---|
| AGENT-004 | Shared Resource Dictionaries | Centralized styles and design tokens |
| AGENT-005 | Theme infrastructure | Light, Dark, System themes |
| AGENT-006 | Application settings | Persistent theme and display preferences |
| AGENT-007 | MainWindow shell | Menu, content region, status bar |
| AGENT-008 | Navigation infrastructure | ViewModel-first navigation |
| AGENT-009 | List zoom and DPI | Shared zoom behavior and display scaling |

**Constraints:** MainWindow is a container; no feature-specific financial logic or duplicated UserControl styles. No third-party MVVM framework. Views and ViewModels are feature-colocated. Theme and zoom preferences persist; DPI and list zoom remain independent.

**Acceptance:** App launches, shows shell, navigates between placeholder features, switches and persists themes, supports Ctrl+wheel zoom and per-list preferences, renders correctly at 150% Windows scaling, and shuts down cleanly.

**Gate 2: Presentation Foundation Approved.**

## 5. Phase 3: Domain Foundations

**Objective:** Implement immutable financial value objects and foundational domain entities.

| Assignment | Subject | Deliverable |
|---|---|---|
| AGENT-010 | Financial value objects | Money, AccountBalance, CurrencyCode |
| AGENT-011 | Investment value objects | SecurityQuantity, UnitPrice |
| AGENT-012 | Domain identifiers | Strongly typed identities |
| AGENT-013 | Account model | Account, AccountType, AccountBalanceType |
| AGENT-014 | Account balance calculation | AccountBalanceCalculator |
| AGENT-015 | Financial event model | FinancialEvent, kinds, lifecycle |
| AGENT-016 | Transaction model | AccountTransaction, FinancialComponent |
| AGENT-017 | Component validation | ComponentKind and direction rules |
| AGENT-018 | Financial-event validation | Cross-aggregate consistency |

**Order:** Value objects precede entities. Event identity and contracts precede linked workflows.

**Tests:** Precision, rounding, currency mismatch, overflow, signed balances, component sums, invalid kinds, membership, transfers, and credit-card behavior.

**Gate 3: Domain Foundation Approved.**

## 6. Phase 4: SQLite Infrastructure

**Objective:** Reliable persistence without premature financial workflows.

| Assignment | Subject | Deliverable |
|---|---|---|
| AGENT-019 | SQLite connection infrastructure | Connection factory and configuration |
| AGENT-020 | Schema migrations | Versioned migration mechanism |
| AGENT-021 | Initial schema | Approved SQL DDL |
| AGENT-022 | Unit of Work | Atomic transaction coordination |
| AGENT-023 | Account repositories | Account persistence |
| AGENT-024 | Transaction repositories | Transactions and components |
| AGENT-025 | Financial-event repositories | Event persistence |
| AGENT-026 | Audit persistence | Immutable revision storage |

**Constraints:** Direct ADO.NET and Microsoft.Data.Sqlite, parameterized SQL, no ORM or generic repository framework, exact storage, explicit ownership, and shared transaction boundaries.

**Integration tests:** Foreign keys, migrations, exact monetary storage, rollback, component persistence, optimistic concurrency, immutable audits, event integrity.

**Gate 4: Persistence Foundation Approved.**

## 7. Phase 5: Core Financial Workflows

**Objective:** First complete and useful financial features, developed as vertical slices.

| Assignment | Feature |
|---|---|
| AGENT-027 | Create and manage accounts |
| AGENT-028 | Create ordinary transactions |
| AGENT-029 | Transaction register |
| AGENT-030 | Transaction corrections and audit |
| AGENT-031 | Transaction voiding and restoration |
| AGENT-032 | Internal transfers |
| AGENT-033 | Credit card payments |
| AGENT-034 | Account balance reporting |

**Milestone:** Create accounts, record categorized income/expenses, view balances, correct and audit records, void/restore, transfer funds, and pay credit cards without double-counting expenses.

**Gate 5: Core Financial Workflows Approved.**

## 8. Phase 6: Categories, Budgets, and Imports

| Assignment | Feature |
|---|---|
| AGENT-035 | Category hierarchy |
| AGENT-036 | Budget definitions and allocations |
| AGENT-037 | Budget actual calculations |
| AGENT-038 | Hierarchical budget rollups |
| AGENT-039 | Budget presentation |
| AGENT-040 | CSV parsing infrastructure |
| AGENT-041 | Import analysis and duplicate detection |
| AGENT-042 | Import review workflow |
| AGENT-043 | Import commit workflow |

**Requirements:** Separate parsing/importing; valid and review-needed records coexist; bulk selection and category assignment; duplicate warnings and reference/check numbers; partial acceptance. Imported and manual transactions follow identical domain rules.

**Acceptance:** Parent totals equal child allocations; actuals derive from components; transfers/card payments don't duplicate expenses; refunds reverse spending; same-day/same-amount legitimate checks are distinguishable; reimports don't overwrite user corrections.

**Gate 6: Budget and Import Workflows Approved.**

## 9. Phase 7: Reconciliation

| Assignment | Feature |
|---|---|
| AGENT-044 | Reconciliation domain model |
| AGENT-045 | Reconciliation persistence |
| AGENT-046 | Statement matching |
| AGENT-047 | Reconciliation completion |
| AGENT-048 | Reopening and audit history |
| AGENT-049 | Reconciliation presentation |

**Tests:** Zero-difference completion, outstanding checks, one statement row to multiple gross movements, reconciled corrections, downstream invalidation, voids, concurrency, atomic completion.

**Gate 7: Reconciliation Approved.**

## 10. Phase 8: Investments and Physical Assets

| Assignment | Feature |
|---|---|
| AGENT-050 | Security definitions |
| AGENT-051 | Investment holdings |
| AGENT-052 | Investment activity |
| AGENT-053 | Purchases and sales |
| AGENT-054 | Dividends and reinvestment |
| AGENT-055 | Security transfers |
| AGENT-056 | Security valuations |
| AGENT-057 | Physical assets |
| AGENT-058 | Physical asset valuations |
| AGENT-059 | Investment bucket allocation |
| AGENT-060 | Net-worth calculations |

**Tests:** Derived quantities; atomic cash/quantity changes; reinvestment without duplicate cash; sweep holding counted once; Treasury pricing; stale valuations; physical assets in net worth; excluded assets omitted from bucket percentages; unallocated holdings visible.

**Gate 8: Asset and Investment Management Approved.**

## 11. Phase 9: Reporting and Cross-Cutting Services

| Assignment | Feature |
|---|---|
| AGENT-061 | Dashboard |
| AGENT-062 | Historical net-worth reporting |
| AGENT-063 | Spending analysis |
| AGENT-064 | Investment allocation reporting |
| AGENT-065 | Diagnostic logging |
| AGENT-066 | Backup |
| AGENT-067 | Restore and recovery |
| AGENT-068 | Application error reporting |
| AGENT-069 | Configuration and maintenance |

Minimum necessary diagnostics and failure handling accompany earlier phases; this phase completes comprehensive operational capabilities.

**Gate 9: Reporting and Operational Services Approved.**

## 12. Phase 10: System Verification and Release

| Assignment | Subject |
|---|---|
| TEST-001 | Architectural compliance |
| TEST-002 | Financial invariant regression |
| TEST-003 | Database integrity |
| TEST-004 | Import and reconciliation regression |
| TEST-005 | WPF usability and DPI testing |
| TEST-006 | Backup and recovery |
| TEST-007 | Performance |
| TEST-008 | FRD acceptance verification |

**Release criteria:** All approved FRD requirements verified; automated tests pass; no unresolved critical defects; exact financial calculations; tested migrations, backup/restore, and architectural boundaries; no unauthorized packages; correct 150% scaling; persistent themes/preferences; current documentation.

**Gate 10: Financial Tracker 1.0 Release Candidate Approved.**

## 13. Agent Assignment Standards

Every coding assignment includes: ID, objective, prerequisites, authoritative FRD/HLD/SES references, authorized scope, prohibited work, expected files/projects, acceptance criteria, tests, and completion report.

**Workflow:** Dedicated feature branch; read authoritative documents; implement only scope; add tests; build and verify format/static analysis; report deviations; submit PR; stop until reviewed and authorized. No automatic continuation to the next assignment.

## 14. Implementation Dependencies

Assignment numbering is **provisional**, not a rigid execution order. Presentation foundation can progress while detailed financial contracts are finalized. Financial persistence cannot precede approved value objects, invariants, and schema.

| Foundation | Dependent Work |
|---|---|
| Financial value objects | Transactions, investments, persistence |
| Account model | Transactions, transfers, balances |
| Financial events | Transfers, investments, corrections |
| Financial components | Budgets, classifications |
| SQLite infrastructure | Persisted workflows |
| Categories | Budgets, transaction classification |
| Investment activity | Holdings and valuations |
| Reconciliation model | Reconciliation workflows |
| Shared WPF infrastructure | Feature presentation |

## 15. Implementation Risk Register

| Risk | Severity | Mitigation |
|---|---|---|
| AI expands assignment scope | High | Explicit prohibitions, PR review |
| Financial double-counting | High | Domain invariants, regression tests |
| Transaction/component inconsistency | High | Aggregate validation |
| Database corruption | High | Atomic writes, recovery tests |
| Incorrect monetary precision | High | Immutable value objects, exact storage |
| Import duplicate errors | High | User review, reference numbers |
| Reconciliation history corruption | High | Immutable snapshots |
| UI styling inconsistency | Medium | Shared Resource Dictionaries |
| Dependency proliferation | Medium | Explicit package approval |
| Excessive abstraction | Medium | Review interface and service responsibilities |

## 16. Definition of Done

An assignment is complete only when: approved scope implemented; SES-001 and architectural boundaries respected; documentation complete; appropriate tests pass; zero build warnings/errors; no unrelated changes; completion report reviewed; pull request accepted. **Passing tests alone is insufficient.**

## 17. Recommended First Assignment

**AGENT-004: Shared WPF Resource Dictionaries.** This low-risk assignment has limited dependency on unresolved financial details, enforces consistent styling before feature screens, and tests agent discipline. Scope is shared visual resources and verification only; theme switching follows in AGENT-005.

## 18. Plan Approval and Change Control

Approve the **ten-phase implementation strategy** as a whole, while keeping individual agent assignment boundaries provisional. Split or combine assignments after detailed design when justified. Do not authorize all numbered assignments at once. Begin with IMP-001 review, detailed-design prerequisites, and low-risk presentation work; proceed through formal review gates.

**Core principle:** Coding agents implement carefully bounded work within the approved architecture; they do not decide what Financial Tracker 1.0 should become.
