# AGENT-010: Financial Value Objects

**Project:** Financial Tracker 1.0  
**Phase:** 3, Domain Foundations  
**Assignment ID:** AGENT-010  
**Status:** Approved; authorized for implementation  
**Gate prerequisites:** Gate 1 and Gate 2 approved by project owner

## 1. Objective

Implement the foundational financial value objects `Money`, `AccountBalance`, and `CurrencyCode` in the Domain project, with focused automated tests. These types must conform to the approved domain contracts and must not introduce unapproved financial semantics.

## 2. Authoritative References

Read the repository's current approved versions before changing code:

1. `SES-001`: Software engineering standards.
2. `HLD-001` v2.1: Approved architecture and domain decisions.
3. `DESIGN-002`: Domain contracts, especially monetary and balance value-object definitions.
4. `IMP-001`: Implementation plan, Phase 3, AGENT-010 and Gate 3 criteria.
5. Applicable FRD requirements and traceability references identified by DESIGN-001.

**Conflict rule:** If documents disagree, or a required contract is absent or ambiguous, stop that portion of implementation and report the exact conflict. Do not resolve financial policy by assumption. The repository has been updated to HLD-001 v2.1, which is the approved architectural baseline; use it rather than the older v2.0 reference in the supplied implementation-plan snapshot.

## 3. Prerequisites

- Gate 1 and Gate 2 are approved (confirmed by project owner).
- Use the approved DESIGN-002 contracts for these value objects.
- Existing Domain and Domain.Tests projects build successfully.
- Review current naming, namespaces, coding standards, and test conventions.
- Confirm no equivalent types already exist; avoid duplicate implementations.

## 4. Authorized Scope

### 4.1 CurrencyCode

Implement the approved representation of a currency code, including construction, validation, equality, and immutable behavior as specified by DESIGN-002.

### 4.2 Money

Implement the approved immutable monetary value object. Include only the constructors/factories, comparisons, arithmetic, currency checks, and formatting or rounding operations explicitly defined in DESIGN-002. Preserve exact decimal semantics required by the design.

### 4.3 AccountBalance

Implement the approved immutable account-balance value object. Respect the contract's distinction, if any, between a monetary amount and the meaning of a balance; do not infer account-specific debit/credit behavior.

### 4.4 Tests

Add focused MSTest tests for each type and approved operation, including valid construction, invalid input, equality, immutability, and financial invariants.

## 5. Prohibited Work

- Do not implement `SecurityQuantity`, `UnitPrice`, domain identifiers, accounts, transactions, financial events, components, or balance calculators (AGENT-011 through AGENT-018).
- Do not add persistence, SQLite mappings, repositories, migrations, services, UI, or dependency injection registrations.
- Do not add external packages or a third-party money library without approval.
- Do not invent currency conversion, exchange rates, default currencies, currency-code lists, rounding modes, scale limits, or balance sign conventions.
- Do not silently round or truncate values unless explicitly required by the approved contract.
- Do not refactor unrelated code or alter architectural boundaries.

## 6. Implementation Guidance

1. Inspect the approved specifications and existing Domain project.
2. Record a short contract checklist mapping each required behavior to its DESIGN-002 section.
3. Implement the smallest API satisfying those contracts.
4. Keep state immutable and prevent invalid instances by the mechanisms specified in the design.
5. Use explicit, predictable failure behavior for invalid operations, as defined by the contracts.
6. Write tests covering both successful and rejected operations.
7. Build and run the relevant tests; inspect the final diff for scope compliance.

**Important:** Decimal representation alone does not define monetary rounding policy. Likewise, a signed amount alone does not define the accounting meaning of an account balance. Both must come from the approved design.

## 7. Required Verification Matrix

| Area | Required verification |
|---|---|
| `CurrencyCode` | Accepted/rejected values, normalization if specified, value equality, immutability |
| `Money` | Exact value preservation, equality, permitted arithmetic, currency mismatch behavior |
| Precision | Approved decimal precision and scale boundaries; no unintended rounding |
| Rounding | Only the approved operation and mode, if defined; boundary cases |
| Overflow | Defined failure behavior at numeric boundaries |
| `AccountBalance` | Signed values, zero, equality, construction rules, permitted operations |
| Invalid states | Invalid inputs rejected according to approved contracts |
| Architecture | No forbidden project references or out-of-scope dependencies |

Do not manufacture test expectations for unspecified financial rules. Report those gaps instead.

## 8. Expected Files and Projects

**Primary production project:** Domain  
**Primary test project:** Domain.Tests (the existing corresponding MSTest project)

Expected new or modified files should be limited to the three value-object implementations and their focused tests, using repository-approved paths and naming. A small supporting file is permitted only if directly required by the approved contracts and documented in the completion report.

## 9. Acceptance Criteria

- [ ] All three value objects satisfy their approved DESIGN-002 contracts.
- [ ] Public APIs are minimal and intentional; no unapproved financial semantics.
- [ ] Objects are immutable and enforce their specified invariants.
- [ ] Tests cover precision, rounding where applicable, currency mismatch, overflow, signed balances, and invalid inputs.
- [ ] Existing and new tests pass.
- [ ] Full solution builds with zero errors and zero warnings.
- [ ] SES-001 and project dependency boundaries are respected.
- [ ] No unauthorized packages, unrelated changes, or persistence/UI code.
- [ ] Final diff reviewed and completion report supplied.

## 10. Completion Report Required From Coding Agent

Report:

1. **Contract mapping:** DESIGN-002 sections implemented and any ambiguities.
2. **Files changed:** One-line purpose for each file.
3. **Public API summary:** Types and operations introduced.
4. **Verification:** Exact build/test commands and pass/fail results, including warning count.
5. **Financial edge cases:** Precision, rounding, mismatch, overflow, and signed-balance outcomes.
6. **Deviations:** Any contract discrepancy, unresolved question, or work intentionally deferred.
7. **Scope check:** Confirmation that AGENT-011 onward and persistence/UI were not implemented.

## 11. Stop Condition and Handoff

Stop after AGENT-010 implementation, tests, and completion report. Do not begin AGENT-011 without separate review and authorization. AGENT-010 completion does **not** close Gate 3; Gate 3 requires review of the full Phase 3 foundation.

---

**Approval note:** The project owner approved AGENT-010 with Gate 1 confirmed approved and the repository updated to HLD-001 v2.1. Implementation is authorized within the stated scope. This assignment intentionally does not prescribe monetary precision, rounding modes, currency validation syntax, or balance-sign conventions: follow the approved DESIGN-002 contracts in the repository and escalate any gaps.
