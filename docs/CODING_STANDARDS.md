# Software Engineering & Coding Standards

# Document ID: SES-001   |   Version: 1.0 Draft   |   Date: December 29, 2026

Status: Proposed for approval. Applies to all new and modified application code, including AI-generated code.

## 1. Purpose and authority

This standard establishes enforceable rules for readable, maintainable, testable, and evolvable Financial Tracker software. It governs implementation of the Functional Requirements Document (FRD) and constrains the High-Level Design (HLD).

Normative language: SHALL is mandatory; SHOULD is preferred unless justified; MAY is optional. Exceptions require a documented rationale and explicit project-owner approval.

## 2. SOLID and design principles

- SES-001: Classes and methods SHALL have one cohesive responsibility and one primary reason to change.

- SES-002: Design SHALL respect Open/Closed, Liskov Substitution, Interface Segregation, and Dependency Inversion principles.

- SES-003: Interfaces SHALL represent meaningful contracts or boundaries, not be introduced automatically for every class.

- SES-004: Avoid speculative abstraction, excessive fragmentation, and duplicated business knowledge.

## 3. Source organization and complexity

- SES-005: Each source file SHALL define one primary class, interface, enum, record, or struct; language-required generated or partial constructs may be excepted with approval.

- SES-006: Methods SHALL normally accept no more than two explicit parameters. Three or more related values SHALL be grouped in a cohesive, named parameter object; unrelated values SHALL NOT be grouped merely to evade the rule.

- SES-007: Methods SHALL be small and focused. Review thresholds: 30 executable lines per method, 300 lines per class, nesting depth 3, cyclomatic complexity 10. Exceeding a threshold requires review and documented justification, not automatic rejection.

- SES-008: Avoid hidden side effects, long conditional chains, and mixed concerns; prefer clear control flow and meaningful decomposition.

## 4. Documentation and naming

- SES-009: Every declared type and method SHALL have a documentation header stating purpose; methods SHALL document each parameter, return value (including void/no result where applicable), exceptions/failures, and material side effects.

- SES-010: Type documentation SHALL state responsibility, significant dependencies, constraints, and applicable business rules. Documentation SHALL explain nonobvious reasoning, not merely restate syntax.

- SES-011: Names SHALL be descriptive, consistent with FRD terminology, and follow the chosen language’s established naming conventions. Avoid vague names such as Helper, Manager, ProcessData, and Utils without a precise responsibility.

- SES-012: Documentation SHALL be updated in the same change as affected code.

## 5. Architectural boundaries

- SES-013: Presentation SHALL handle interaction and formatting; Application SHALL orchestrate use cases; Domain SHALL own financial rules and invariants; Infrastructure SHALL implement persistence, file I/O, and integrations.

- SES-014: Domain code SHALL NOT depend on UI frameworks, databases, CSV libraries, or infrastructure implementations. Dependencies SHALL point inward toward domain contracts.

- SES-015: Cross-layer communication SHALL use explicit contracts and purpose-specific DTOs where appropriate. No circular project dependencies.

## 6. Correctness, errors, and data integrity

- SES-016: Financial values SHALL use exact decimal representations appropriate to their currency and documented rounding policies; binary floating-point SHALL NOT be used for monetary amounts.

- SES-017: Business validation errors SHALL be distinguishable from infrastructure failures. Exceptions SHALL NOT be silently swallowed.

- SES-018: Multi-record financial changes SHALL be atomic; failed operations SHALL preserve consistent state.

- SES-019: Stable record identities, explicit date/time semantics, authoritative sources of truth, and versioned schema migrations SHALL be defined.

- SES-020: Sensitive financial data SHALL NOT be included in diagnostic logs without an approved redaction policy.

## 7. Testing and quality gates

- SES-021: Every material financial rule and calculation SHALL have automated unit tests for normal, boundary, and invalid inputs.

- SES-022: Database, CSV import, transfer, reconciliation, and backup/restore workflows SHALL have integration tests appropriate to their risks.

- SES-023: Every defect fix SHALL include a regression test whenever technically feasible.

- SES-024: Financial invariant tests SHALL verify: transfers do not alter consolidated net worth; credit-card payments do not double-count expenses; parent budget totals equal the sum of child budgets; imported and manual transactions use the same rules; and split amounts reconcile to source totals.

- SES-025: Code SHALL compile cleanly, pass tests, formatting, and configured static analysis before acceptance. Any exceptions SHALL be recorded.

## 8. Dependencies, configuration, and security

- SES-026: Dependencies SHALL be explicit; constructor injection SHOULD be preferred. Hidden global state and service locators SHOULD be avoided.

- SES-027: Third-party dependencies SHALL be justified, reviewed for maintenance/security, and pinned or otherwise reproducibly resolved.

- SES-028: Configuration and business constants SHALL be named, centralized appropriately, and documented; unexplained magic values SHALL be prohibited.

- SES-029: External input SHALL be validated at trust boundaries. Secrets SHALL NOT be committed or logged.

- SES-030: Prefer immutable value objects and explicit optional/null handling. Long-running I/O SHALL not block responsive UI workflows.

## 9. Version control and change management

- SES-031: Changes SHALL be small, focused, reviewable, and accompanied by meaningful commit messages.

- SES-032: Refactoring SHALL preserve established behavior unless a requirement change is approved.

- SES-033: Architectural changes, migrations, and major dependencies SHALL be recorded as design decisions with rationale and consequences.

## 10. AI-assisted development controls

- AI-001: Architectural placement and responsibilities SHALL be defined before functionality is implemented.

- AI-002: AI SHALL NOT introduce unapproved frameworks, architectural patterns, or major dependencies.

- AI-003: Work SHALL be delivered in small, independently reviewable increments.

- AI-004: Tests and documentation SHALL accompany each increment.

- AI-005: AI SHALL NOT refactor unrelated code as part of a requested change.

- AI-006: Significant implementation choices SHALL include a concise rationale.

- AI-007: Existing behavior SHALL be preserved unless explicitly changed by approved requirements.

- AI-008: AI output SHALL meet the same review, testing, and quality gates as human-authored code.

## 11. Definition of done

A change is complete only when: (1) requirements are traceable; (2) responsibilities and dependencies comply with the HLD; (3) code follows this standard; (4) headers and relevant design documentation are current; (5) automated tests pass, including applicable invariants; (6) static analysis and formatting pass; (7) data/security implications have been reviewed; and (8) unrelated changes are absent.

## 12. Governance and adoption

The project owner approves this baseline and any exceptions. Exceptions SHALL identify the rule, affected scope, rationale, mitigation, reviewer, and review date.

Language-specific conventions, formatter/analyzer configurations, testing framework, and CI thresholds SHALL be documented in an implementation appendix once the technology stack is selected.

This document is a proposed baseline; numeric complexity limits are review triggers pending team calibration.

## Approval record

Owner: Project owner     Decision: Pending     Approved version/date: __________________
