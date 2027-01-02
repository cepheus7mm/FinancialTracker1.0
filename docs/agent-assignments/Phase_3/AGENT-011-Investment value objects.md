# AGENT-011: Investment Value Objects

**Project:** Financial Tracker 1.0  
**Phase:** 3, Domain Foundations  
**Assignment ID:** AGENT-011  
**Status:** Approved for implementation  
**Architectural baseline:** HLD-001 v2.1  
**Gate status:** Gates 1 and 2 approved; Gate 3 open

## 1. Objective

Implement the foundational immutable investment value objects `SecurityQuantity` and `UnitPrice`, with focused MSTest coverage. These types will support later investment activities, holdings, and valuations without implementing those workflows now.

## 2. Authoritative References

Before coding, read the approved repository versions of:

1. `SES-001`: Engineering and testing standards.
2. `HLD-001` v2.1: Architectural and investment-domain decisions.
3. `DESIGN-002`: Domain contracts for `SecurityQuantity` and `UnitPrice`.
4. `IMP-001`: Phase 3, AGENT-011, dependencies, and Gate 3.
5. `DESIGN-001` and relevant FRD requirements for investment precision and valuation semantics.
6. Approved AGENT-010 implementation and tests, where `Money` or `CurrencyCode` is relevant.

**Source-of-truth rule:** Follow explicit approved contracts. If the specifications are silent or conflict, report the exact gap and stop the affected work. Do not invent precision, rounding, currency, or financial policy.

## 3. Prerequisites

- Gates 1 and 2 are approved.
- AGENT-010 must be completed and reviewed before relying on its types or contracts. Approval of AGENT-010 alone does not establish implementation completion.
- The approved DESIGN-002 contracts for both investment value objects are available.
- Domain and its corresponding MSTest project build successfully.
- Review existing namespaces, file conventions, and tests; do not duplicate existing types.

## 4. Authorized Scope

### 4.1 SecurityQuantity

Implement the immutable representation of a security quantity according to DESIGN-002, including:

- Approved construction and validation.
- Value equality and comparison, if specified.
- Approved arithmetic, if specified.
- Exact precision/scale handling and explicit failure behavior.
- Correct treatment of zero and negative quantities according to the contract, without assuming that a negative quantity is always forbidden or always permitted.

### 4.2 UnitPrice

Implement the immutable representation of a per-unit security price according to DESIGN-002, including:

- Approved construction and validation.
- Value equality and comparison, if specified.
- Currency association, if required by the contract.
- Approved arithmetic or price-times-quantity operation, **only if explicitly specified**.
- Exact precision/scale, rounding, and overflow behavior as documented.

### 4.3 Focused tests

Write MSTest coverage for the approved public contracts and rejected operations. Prefer boundary and invariant tests over testing implementation details.

## 5. Decisions That Must Come From DESIGN-002

Do not silently choose answers to these questions:

1. Are fractional security quantities allowed, and with what scale/precision?
2. Are negative or zero quantities valid as value objects, or restricted only in particular transactions?
3. Is `UnitPrice` always nonnegative, and how is zero handled?
4. Does `UnitPrice` contain a `CurrencyCode`, or is currency supplied by another object?
5. Which arithmetic operations exist, and which produce `Money`?
6. When and how is a calculated market value rounded, if such an operation belongs here at all?
7. How do equality, decimal normalization, and overflow behave?

If any answer is absent, raise a design issue rather than creating an implicit contract in code.

## 6. Prohibited Work

- No security definitions, holdings, investment activities, purchases/sales, dividends, transfers, valuations, or bucket allocations.
- No domain identifiers, accounts, transactions, financial events, components, or balance calculators (AGENT-012 onward).
- No database schema, repositories, migrations, ADO.NET, application services, WPF, or dependency injection changes.
- No exchange-rate service, market-data provider, price fetching, financial calculations beyond the approved value-object operations, or new third-party packages.
- No unapproved changes to AGENT-010's `Money`, `AccountBalance`, or `CurrencyCode` APIs. Report integration gaps for owner review.
- No unrelated refactoring or architectural decisions.

## 7. Implementation Procedure

1. Read the authoritative contracts and existing Domain code.
2. Produce a concise contract-to-test checklist referencing DESIGN-002 sections.
3. Implement `SecurityQuantity` and `UnitPrice` with the smallest approved public APIs.
4. Keep value objects immutable and prevent invalid states per contract.
5. Add focused MSTest tests for normal, invalid, and boundary cases.
6. Run relevant tests and a full solution build; inspect warnings and the final diff.
7. Submit a completion report and stop. Do not begin AGENT-012.

## 8. Verification Matrix

| Area | Verification |
|---|---|
| `SecurityQuantity` | Valid/invalid construction, fractional values, zero and negative rules per contract |
| `UnitPrice` | Valid/invalid construction, zero and negative rules per contract |
| Precision | Approved scale and boundary values preserved without unintended truncation |
| Arithmetic | Only approved operations; exact results and defined failure cases |
| Rounding | Explicit approved policy, if any; boundary cases |
| Currency | Correct association and mismatch behavior, if applicable |
| Overflow | Defined numeric boundary behavior |
| Value semantics | Equality, immutability, comparisons if specified |
| Integration | Approved AGENT-010 types used without unauthorized changes |
| Architecture | No forbidden dependencies or out-of-scope features |

Tests must not encode invented financial rules.

## 9. Expected Files and Projects

**Production:** Existing Domain project.  
**Tests:** Existing corresponding Domain MSTest project.

Expected changes are limited to the two value-object implementations and their focused tests, using repository naming and folder conventions. Document any essential supporting file.

## 10. Acceptance Criteria

- [ ] Both types conform to approved DESIGN-002 contracts.
- [ ] Immutable values; invalid states rejected as specified.
- [ ] Precision, scale, sign, rounding, currency, and overflow behavior match approved rules.
- [ ] No premature valuation, portfolio, transaction, or persistence behavior.
- [ ] Appropriate new MSTest cases and existing tests pass.
- [ ] Full solution builds with zero warnings and zero errors.
- [ ] SES-001 and project dependency boundaries respected.
- [ ] No unauthorized packages or unrelated changes.
- [ ] Completion report and diff submitted for review.

## 11. Required Completion Report

1. **Contract mapping:** DESIGN-002 references for every public operation and invariant.
2. **Files changed:** File list and purpose.
3. **API summary:** Types, construction paths, operations, and exceptions/results.
4. **Verification:** Exact commands and results, test counts, warnings/errors.
5. **Boundary behavior:** Fractional quantities, signs, precision, rounding, currency, overflow.
6. **Deviations or blockers:** Unresolved specifications or AGENT-010 integration issues.
7. **Scope confirmation:** No AGENT-012 onward or infrastructure/workflow work.

## 12. Stop Condition and Review Gate

Stop after implementation, tests, and completion report. Owner review is required before marking AGENT-011 complete or authorizing AGENT-012. Gate 3 remains open until the full Phase 3 foundation is reviewed and approved.

---

**Owner review note:** This draft deliberately defers exact numeric scales, allowed signs, and price-to-value calculations to the approved DESIGN-002 contracts, which were not included with the supplied implementation plan. Confirm those contracts before authorizing implementation.
