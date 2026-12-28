Financial Tracker 1.0
Conceptual Design: Decision CD-001

Primary Purpose: Understanding our financial position.

CD-001: Application Mission

Financial Tracker 1.0 is a personal financial management application designed to provide a comprehensive, accurate, and understandable picture of an individual's financial position.

It accomplishes this by consolidating financial information, monitoring income and expenditures, evaluating budget performance, tracking assets and liabilities, and measuring changes in net worth over time.

Guiding Principle

Financial information is collected and maintained to support understanding, not simply for recordkeeping.

This distinction will influence virtually every aspect of our design.

For example:

We don't track transactions merely to maintain a transaction register. We track them to understand spending and cash flow.
We don't establish budgets simply to record spending limits. We establish them to evaluate financial performance.
We don't track investments merely to maintain an inventory. We track them to understand asset allocation and financial position.
We don't calculate net worth simply to produce a number. We calculate it to understand how our financial position changes over time.

Conceptual Design: Decision CD-002
Financial Ownership Model

Decision: Flexible Financial Ownership (Option C)

Financial Tracker will support multiple ownership arrangements while providing a consolidated view of the household's financial position.

Conceptual Requirements
Individual Ownership: Financial accounts and assets may belong to a specific individual.
Joint Ownership: Financial accounts and assets may be jointly owned.
Household Consolidation: All designated financial holdings can be combined to calculate household net worth.
Ownership-Based Reporting: Financial information can be examined by individual owner or for the entire household.
Ownership Independence: Ownership does not determine how transactions are categorized or how budgets operate.
An Important Distinction

We should separate three concepts:

Ownership: Who legally or financially owns an asset or liability?
Account Management: Who manages or uses the account?
Reporting: Whose financial information should be included in a particular report?

These are not necessarily the same.

For example, a jointly owned checking account might be managed primarily by one person but included in household reporting.

Design Principle: Ownership should be recorded once and used consistently throughout the application.

We should also ensure that jointly owned assets aren't counted twice when calculating household net worth.

Conceptual Design: Decision CD-003
Historical Financial Tracking

Decision: Option B, Historical Financial Tracking

Financial Tracker will maintain historical financial information sufficient to evaluate changes in income, expenditures, budgets, assets, liabilities, and net worth over time.

However, the application will not require complete historical records before an account or asset can be tracked.

Conceptual Requirements

1. Historical transactions

Preserve imported financial transactions.
Support comparisons across months and years.
Maintain historical spending by category.
Retain transactions even when an account becomes inactive.

2. Historical asset valuations

Track changes in investment values.
Record periodic property valuations.
Preserve historical asset values when available.
Support net worth comparisons over time.

3. Historical liabilities

Your mortgage is a perfect example.

The mortgage changed hands in 2024, presumably involving a change in loan servicer.

We should distinguish between:

The underlying mortgage obligation.
The financial institution servicing the mortgage.
The outstanding mortgage balance.

If the loan was simply transferred to another servicer, it remains the same financial obligation.

Financial Tracker should be able to preserve that continuity without treating the servicing change as a new debt.

We can establish the available mortgage balance at a particular starting date and track changes from that point forward.

4. Incomplete historical information

This is especially important.

Suppose we have:

Complete checking transactions beginning in 2023.
Mortgage balances beginning in 2024.
Brokerage information beginning in 2025.
Property valuations beginning in 2026.

We should not pretend that we have complete household net worth information for 2023.

Instead, the application should distinguish between:

Complete: All required information is available.
Partial: Some financial information is missing.
Estimated: Some values are based on estimates.

A historical net worth report should clearly identify periods where the information is incomplete.

Guiding Principle: Financial Tracker must never create an illusion of accuracy when the underlying information is incomplete.

Conceptual Design: Decision CD-004
Financial Data Acquisition and Integration

Decision: File-Based Imports with Manual Entry and Future Automation

Financial Tracker will initially acquire financial information through file imports and manual entry.

The conceptual design will accommodate future automated financial institution connections and electronic bill payment.

1. Initial Capabilities

File-Based Imports

Import financial transactions from CSV files.
Support different financial institution file formats.
Detect potential duplicate transactions.
Allow users to review imports before accepting them.
Support transaction categorization.
Preserve the original source of imported information.

Manual Entry

Enter transactions when electronic records are unavailable.
Record account balances.
Update property and commodity valuations.
Correct or supplement imported information.

Data Integrity

All financial information must be treated consistently regardless of its origin.

Importantly, duplicate detection must not automatically reject legitimate transactions simply because they share a date and amount.

We encountered precisely that problem with two legitimate checks in the previous application.

2. Future Capabilities

Automated Financial Connections

Retrieve account transactions.
Retrieve account balances.
Retrieve investment holdings and valuations.
Support periodic synchronization.

Electronic Bill Payment

Manage scheduled payments.
Initiate payments through supported financial institutions.
Track payment status.
Reconcile completed payments against account transactions.

These are future capabilities, not requirements for the initial release.

3. Fundamental Design Principle

The method by which financial information enters the application must not determine how that information is stored, interpreted, or reported.

This will be one of our most important architectural constraints when we eventually begin detailed design.

Conceptual Design: Decision CD-005
Annual Budgeting with Monthly Allocations

Decision: Annual budgets with optional monthly allocations.

Conceptual Requirements

Annual budgets are authoritative. Each expense category has an annual budget amount.

Default monthly allocations. Annual budgets are initially distributed evenly across twelve months.

Custom monthly allocations. Users can adjust individual months to accommodate seasonal or irregular expenses.

Annual consistency. The sum of the twelve monthly allocations must equal the annual budget.

Hierarchical categories. Parent category budgets are calculated from their child categories.

Actual spending. Budget actuals are calculated from categorized transactions, regardless of whether they were imported or manually entered.

Transfers and credit card payments. These do not create additional budget expenses.

Historical budgets. Previous years' budgets and actual spending remain available for comparison.

An Example

Suppose your annual property tax budget is $6,000.

Instead of allocating $500 every month, you could allocate:

Month	BudgetJanuary	$0
February	$0
March	$3,000
April–August	$0
September	$3,000
October–December	$0
Annual Total	$6,000

The application can evaluate both monthly performance and annual performance.

Important distinction: Exceeding a monthly allocation does not necessarily mean exceeding the annual budget.

Conceptual Design: Decision CD-006
Investment and Asset Tracking

Decision: Individual Holdings and Asset Allocation, with Future Comprehensive Investment Accounting

1. Conceptual Requirements

Financial Tracker will support:

Financial Accounts

Checking and savings accounts
Brokerage accounts
401(k) and retirement accounts
Other investment accounts

Investment Holdings

Individual stocks
Mutual funds
Exchange-traded funds (ETFs)
Bonds and Treasury securities
Cash and cash equivalents
Other investment instruments

Physical Assets

Real estate
Precious metals
Other valuable property
2. Investment Information

Each investment holding should support:

Investment identification
Associated financial account
Quantity owned
Current unit value
Total market value
Asset classification
Valuation date
Ownership information

This allows Financial Tracker to calculate asset allocation across multiple accounts.

For example, Treasury securities held in different brokerage accounts could be consolidated into a single fixed-income category for reporting.

3. Asset Valuation

We should distinguish between:

Market-Valued Assets

Assets whose values can change frequently, such as stocks and ETFs.

Periodically Valued Assets

Assets whose values are updated occasionally, such as real estate and physical precious metals.

Cash Assets

Assets whose values are represented directly by account balances.

The application should identify when valuations were last updated.

4. Net Worth Integrity

We establish the following rule:

An asset must contribute to net worth exactly once, regardless of how many accounts, holdings, or reports reference it.

For investment accounts, holdings and uninvested cash contribute to the account's total value.

The account's reported balance may be used for reconciliation but must not be added again.

5. Future Investment Accounting

Our conceptual model should allow future expansion into:

Purchase and sale histories
Cost basis
Tax lots
Realized and unrealized gains
Dividend and interest tracking
Investment performance calculations

These capabilities are explicitly deferred beyond the initial release.

Conceptual Design: Decision CD-007
Financial Dashboard and Historical Analysis

Decision: Financial Tracker will provide a consolidated financial dashboard supported by historical reporting and analysis.

1. Financial Dashboard

The dashboard will present a consolidated view of:

Net Worth: Total assets minus total liabilities.
Assets: Banking, investments, real estate, commodities, and other property.
Liabilities: Mortgage and outstanding credit card balances.
Cash Position: Available cash across financial accounts.
Asset Allocation: Distribution of assets across investment categories.
Budget Performance: Actual spending compared with annual budgets.
Income and Expenses: Financial activity for the selected reporting period.

The dashboard should emphasize clarity rather than overwhelm the user with information.

2. Historical Analysis

Financial Tracker will support:

Net worth trends over time.
Historical account balances.
Changes in asset allocation.
Monthly and annual income comparisons.
Spending trends by category.
Budget performance across multiple years.
Historical changes in liabilities.

Historical reports must distinguish between complete, partial, and estimated financial information, consistent with CD-003.

3. Drill-Down Reporting

Every financial summary should be traceable to its underlying information.

For example:

Net Worth → Assets → Investments → Brokerage Account → Individual Holdings

Similarly:

Annual Expenses → Housing → Property Taxes → Individual Transactions

This principle should apply throughout the application.

4. Future Capabilities

The conceptual design should accommodate future additions such as:

Financial forecasting
Retirement planning
Cash flow projections
Financial goal tracking
Scenario analysis

These are not initial implementation requirements.

Conceptual Design: Decision CD-008
Deployment and Application Architecture

Decision: Option A, Local Windows Application

Financial Tracker 1.0 will initially operate as a standalone Windows desktop application.

However, its architecture must maintain a strict separation between the user interface, business logic, and data persistence.

1. Deployment Requirements
Runs locally on Windows.
Does not require a web server.
Does not require cloud hosting.
Supports offline operation.
Stores financial information locally.
Provides backup and restore capabilities.
Supports exporting financial records.
Does not depend on internet connectivity for core functionality.
2. Architectural Principle

The user interface must never own financial business logic.

For example, consider calculating annual budget performance.

The UI should request the information needed to display budget performance.

It should not independently calculate:

Budget totals
Actual expenditures
Category rollups
Budget variances

Those responsibilities belong to the business layer.

The same principle applies to:

Net worth calculations
Asset valuations
Transaction categorization
Transfer handling
Duplicate detection
Account reconciliation
3. Future Web Migration

We will explicitly preserve the possibility of migrating Financial Tracker to a self-hosted web application.

That means:

Business logic must remain independent of Windows-specific technologies.
Data access must not depend on the user interface.
Financial calculations must be reusable.
UI-specific code must remain isolated.
Application services should expose well-defined operations.

We should assume that a future web migration may require replacing the user interface, but not rewriting the financial engine.

This is an architectural objective, not a guarantee that migration will require no changes.

Conceptual Design: Decision CD-009
Financial Account Organization

Decision: Option C, Flexible Account Organization

Financial Tracker will treat financial accounts as independent entities that can be associated with financial institutions, ownership arrangements, account types, and logical groupings.

1. Conceptual Requirements

Account Independence

Each financial account has its own identity.
Accounts exist independently of the financial institutions servicing them.
Changing financial institutions does not necessarily create a new financial account.
Historical account information must be preserved.

Financial Institution Relationships

Accounts may be associated with financial institutions.
An institution may manage multiple accounts.
Institutional relationships may change over time.
Historical institution associations should remain available.

Account Classification

Accounts may be classified by:

Account type (checking, savings, brokerage, retirement, credit card, mortgage).
Ownership (individual or joint).
Financial institution.
Financial purpose.
User-defined groupings.

Account Lifecycle

Accounts may be active, inactive, or closed.
Closing an account does not delete its historical information.
Closed accounts remain available for historical reporting.
Closed accounts should not ordinarily appear in current account summaries unless requested.
2. Important Business Rules

BR-009-01: Every account must have a unique identity within Financial Tracker.

BR-009-02: An account's identity must remain independent of its current financial institution.

BR-009-03: Account ownership must be consistent with the flexible ownership model established in CD-002.

BR-009-04: Account closure must not remove historical transactions or valuations.

BR-009-05: Financial accounts must not be double-counted when calculating net worth.

3. Example: Mortgage Servicer Change

Your mortgage changed hands in 2024.

Financial Tracker should be able to represent:

One continuing mortgage obligation, if the underlying loan remained unchanged.
The previous mortgage servicer.
The current mortgage servicer.
The effective dates of those relationships.
The available mortgage balance history.

This allows financial reporting to maintain continuity even when the institution servicing the mortgage changes.

4. Future Considerations

The account model should accommodate:

Multiple accounts at the same institution.
Accounts with multiple owners.
Transfers between accounts.
Accounts denominated in different currencies.
Future automated institution connections.

Multi-currency functionality and automated connections are not initial implementation requirements.

Status: Established

Conceptual Design: Decision CD-010
Transaction Management

Decision: Option B, Linked Transactions with Split Categorization

Financial Tracker will maintain financial transactions representing activity within individual accounts while supporting relationships between transactions associated with the same financial event.

The application will support split categorization without requiring comprehensive double-entry accounting.

1. Conceptual Requirements

Individual Transactions

Each transaction belongs to a financial account.
Transactions record financial activity affecting that account.
Transactions retain their original transaction dates and amounts.
Transactions may be imported or manually entered.
Transactions may be categorized for budgeting and reporting.

Linked Transactions

Related transactions may be associated with a single financial event.
Transfers between accounts are linked.
Credit card payments can link the withdrawal from checking with the corresponding credit card payment.
Linked transactions must not create duplicate income or expenses.

Split Transactions

A transaction may be divided among multiple categories.
The sum of the splits must equal the original transaction amount.
Each split contributes to the appropriate budget category.
Splitting a transaction must not change its effect on the account balance.
2. Transaction Classification

Financial Tracker should recognize the following conceptual transaction types:

Type	Description	Budget ImpactIncome	Money received from an external source	Income reporting
Expense	Money spent on goods or services	Expense reporting
Transfer	Money moved between owned accounts	None
Credit Card Payment	Payment toward an existing credit card liability	None
Investment Activity	Purchase or sale of investment holdings	Generally none
Adjustment	Correction to financial records	Depends on purpose

Investment activity may have associated fees or income that require separate categorization.

3. Business Rules

BR-010-01: Every transaction must be associated with a financial account.

BR-010-02: Transfers between owned accounts must not be classified as income or expenses.

BR-010-03: Credit card payments must not duplicate expenses already recognized when purchases occurred.

BR-010-04: Split transaction amounts must reconcile to the original transaction amount.

BR-010-05: Imported and manually entered transactions must follow identical financial rules.

BR-010-06: Related transactions may be linked without requiring a complete double-entry accounting system.

BR-010-07: Historical transactions must remain available for reporting even when their associated accounts are closed.

4. Project Boundary

Financial Tracker is not intended to replace commercial accounting software.

The initial application will not attempt to provide:

General ledger accounting
Full double-entry bookkeeping
Accounts receivable
Accounts payable
Payroll processing
Business invoicing
Business financial statements

This does not prevent us from eventually adding personal bill management and electronic bill payment, which are separate capabilities.

Conceptual Design: Decision CD-011
Transaction Categorization

Decision: Option C, Default Categories with Full Customization

Financial Tracker will provide a predefined hierarchy of income and expense categories that users can customize to reflect their financial circumstances.

1. Conceptual Requirements

Default Categories

Provide an initial collection of income and expense categories.
Organize categories hierarchically.
Allow users to begin categorizing transactions without creating their entire category structure.
Allow modification of the default structure.

Category Customization

Users may:

Create categories and subcategories.
Rename existing categories.
Move categories within the hierarchy.
Deactivate categories no longer needed.
Reactivate previously deactivated categories.
Organize categories according to personal preferences.

Category Identity

Every category maintains a stable identity.
Renaming a category does not change its identity.
Historical transactions retain their category associations.
Deactivating a category does not remove historical information.
2. Budget Integration

Categories will provide the organizational foundation for budgeting.

Consistent with CD-005:

Annual budgets are established at the appropriate category level.
Parent category budgets are calculated from their children.
Monthly allocations support irregular spending.
Actual spending is calculated from categorized transactions.
Budget reports support category-level drill-down.

Important: Not every category necessarily requires a budget.

For example, investment transfers may need classification for reporting without representing budgeted expenses.

3. Income and Expense Separation

Income and expense categories should be distinguishable.

Examples:

Income

Employment
Social Security
Pension
Interest
Dividends

Expenses

Housing
Utilities
Groceries
Transportation
Healthcare
Entertainment

Transfers and investment purchases should not be treated as ordinary income or expense categories merely because money enters or leaves an account.

4. Historical Consistency

We should establish an important principle:

Changes to category organization must not silently alter historical financial information.

For example, if you move "Home Insurance" from "Housing" to "Insurance," the underlying transactions should retain their category identities.

However, we still need to decide whether historical reports should reflect the original category hierarchy or the current hierarchy.

That question can be resolved during detailed business-rule development.

5. Business Rules

BR-011-01: Categories must have unique, persistent identities.

BR-011-02: Category names and hierarchical relationships may be modified.

BR-011-03: Category deactivation must preserve historical transaction associations.

BR-011-04: Transaction categorization must be independent of transaction entry method.

BR-011-05: Category hierarchy must support budget aggregation.

BR-011-06: Categories must distinguish income, expenses, and non-budget financial activity.

Status: Established

Conceptual Design: Decision CD-012
Account Reconciliation

Decision: Option B, Transaction Reconciliation

Financial Tracker will support reconciling recorded financial transactions against statements provided by financial institutions.

The application will maintain reconciliation history and support future automated reconciliation capabilities.

1. Conceptual Requirements

Statement Reconciliation

Select a financial account for reconciliation.
Record the statement beginning and ending dates.
Record the statement ending balance.
Identify transactions that have cleared the financial institution.
Compare cleared transactions against the statement balance.
Identify discrepancies.
Complete reconciliation when the balances agree.

Transaction Status

Transactions should support distinct reconciliation states:

Status	DescriptionUncleared	Recorded but not confirmed by the institution
Cleared	Confirmed by the financial institution
Reconciled	Included in a completed reconciliation

Reconciliation History

Preserve completed reconciliations.
Record statement dates and balances.
Maintain the transactions associated with each reconciliation.
Allow historical reconciliation results to be reviewed.
2. Reconciliation Integrity

We should establish several important business rules.

BR-012-01: A reconciliation must be associated with a specific financial account.

BR-012-02: Completed reconciliations must preserve their statement information and associated transactions.

BR-012-03: Transactions included in completed reconciliations must not be silently modified or deleted.

BR-012-04: Corrections affecting reconciled transactions must be explicitly identified and recorded.

BR-012-05: Reconciliation discrepancies must be visible to the user.

BR-012-06: Reconciliation status must not determine whether a transaction contributes to budget reporting.

That last rule is particularly important.

For example, a grocery purchase should contribute to budget actuals even if it has not yet cleared the credit card account.

3. Reconciliation Scope

For the initial release, reconciliation will primarily apply to:

Checking accounts
Savings accounts
Credit card accounts

Other accounts, including brokerage and mortgage accounts, may require different reconciliation methods.

We should accommodate those differences without unnecessarily complicating the initial implementation.

4. Future Automation

The conceptual design should support future capabilities such as:

Automatically matching imported transactions.
Identifying missing transactions.
Suggesting potential corrections.
Reconciling imported statement balances.
Highlighting unusual discrepancies.

These capabilities are deferred beyond the initial release.

Status: Established

Revised Decision CD-013
Asset Valuation Management

Decision: Option A, Manual Asset Valuations with Future Automation

Status: Established (Revised)

1. Initial Capabilities

Financial Tracker will support:

Manual entry of asset valuations.
Manual updates to investment prices.
Recording valuation dates.
Identifying valuation sources.
Preserving historical valuations.
Identifying outdated valuations.
Using recorded valuations in net worth calculations.

2. Valuation Methods
Asset Type	Initial MethodChecking and savings	Recorded account balances
Stocks and ETFs	Manually entered prices
Mutual funds	Manually entered values
Bonds and Treasury securities	Manually entered values
Precious metals	Quantity × manually entered unit price
Real estate	Manually entered estimated market value
Other property	Manually entered estimated value

3. Future Capabilities

The application should eventually accommodate:

Imported investment valuations.
Automated market prices.
Automated brokerage valuations.
Scheduled valuation updates.
External market data services.

These capabilities are deferred beyond the initial release.

4. Business Rules

BR-013-01: Every valuation must be associated with an identifiable asset or holding.

BR-013-02: Every valuation must include an effective date.

BR-013-03: Every valuation must identify its source.

BR-013-04: Historical valuations must be preserved.

BR-013-05: Missing or outdated valuations must be identifiable.

BR-013-06: Asset valuations must not cause double-counting in net worth calculations.

BR-013-07: Future automated valuations must follow the same financial calculation rules as manual valuations.


Status: Established

Conceptual Design: Decision CD-014
Budget Revisions and Version Control

Decision: Option C, Versioned Annual Budgets

Status: Established

1. Conceptual Requirements

Original Annual Budget

Each budget year begins with an established annual budget.
The original budget is preserved.
Annual amounts are allocated across twelve months, consistent with CD-005.
Parent category budgets are calculated from their children.

Budget Revisions

Users may revise budgets during the year.
Each revision creates a new budget version.
Previous versions remain available.
Revisions may affect annual amounts, monthly allocations, or both.
Each revision records its effective date.

Budget Comparisons

Financial Tracker will support comparisons between:

Actual spending and original budget.
Actual spending and current revised budget.
Original budget and revised budget.
Budget performance across multiple years.
2. Example

Suppose the annual home maintenance budget changes during the year.

Budget Version	Annual AmountOriginal	$6,000
March Revision	$8,000
September Revision	$8,500

At year-end, actual spending is $8,200.

Financial Tracker would report:

Comparison	VarianceOriginal Budget	$2,200 over
Current Budget	$300 under

Both comparisons are useful.

The original budget tells us how actual spending compared with the initial plan.

The revised budget tells us how spending compared with the latest expectations.

3. Business Rules

BR-014-01: Original annual budgets must be preserved.

BR-014-02: Budget revisions must create identifiable versions.

BR-014-03: Previous budget versions must remain available for historical reporting.

BR-014-04: Monthly allocations must total the annual budget for each version.

BR-014-05: Parent category budgets must be calculated from child category budgets.

BR-014-06: Budget actuals must remain independent of budget versions.

BR-014-07: Reports must identify which budget version is being used.

BR-014-08: Historical budget comparisons must not silently substitute revised budgets for original budgets.

4. Budget Carryforward

Not yet decided.

Whether unused budget amounts should carry forward into subsequent years will be addressed separately.

Conceptual Design: Decision CD-015
Annual Budget Carryforward

Decision: Option A, No Automatic Carryforward

Status: Established

1. Conceptual Requirements
Each annual budget operates independently.
Unused budget amounts expire at the end of the budget year.
Unspent amounts do not automatically increase the following year's budget.
Budget overruns do not automatically reduce the following year's budget.
Users may manually consider prior-year results when establishing new budgets.
Historical budget performance remains available for comparison.
2. Business Rules

BR-015-01: Budget allocations apply only to their designated budget year.

BR-015-02: Unused budget allocations do not carry forward.

BR-015-03: Budget deficits do not carry forward.

BR-015-04: Each year's budget is established independently.

BR-015-05: Historical budget results remain available regardless of the current budget year.

3. Important Distinction

Budget balances are not cash balances.

For example, if you budget $5,000 for home maintenance and spend $3,000, the remaining $2,000 represents unused spending authorization.

It does not necessarily represent $2,000 sitting in a bank account.

This distinction is particularly important when calculating net worth.

Conceptual Design: Decision CD-015
Annual Budget Carryforward

Decision: Option A, No Automatic Carryforward

Status: Established

1. Conceptual Requirements
Each annual budget operates independently.
Unused budget amounts expire at the end of the budget year.
Unspent amounts do not automatically increase the following year's budget.
Budget overruns do not automatically reduce the following year's budget.
Users may manually consider prior-year results when establishing new budgets.
Historical budget performance remains available for comparison.
2. Business Rules

BR-015-01: Budget allocations apply only to their designated budget year.

BR-015-02: Unused budget allocations do not carry forward.

BR-015-03: Budget deficits do not carry forward.

BR-015-04: Each year's budget is established independently.

BR-015-05: Historical budget results remain available regardless of the current budget year.

3. Important Distinction

Budget balances are not cash balances.

For example, if you budget $5,000 for home maintenance and spend $3,000, the remaining $2,000 represents unused spending authorization.

It does not necessarily represent $2,000 sitting in a bank account.

This distinction is particularly important when calculating net worth.

Conceptual Design: Decision CD-017
Backup and Recovery

Decision: Option A, Manual Backup and Restore

Status: Established

1. Conceptual Requirements

Financial Tracker will provide:

Manual Backup

Users can initiate a backup at any time.
Users can select the backup destination.
Backups include all information necessary to restore the application.
The application confirms whether the backup succeeded or failed.

Manual Restore

Users can restore financial information from a previously created backup.
The application validates the backup before restoring.
Users receive a warning before existing information is replaced.
Failed restores must not leave the application in a partially restored state.

Data Export

Users can export financial records independently of the backup process.
Exported information should use documented, accessible formats.
Export functionality must not require a proprietary service.

2. Business Rules

BR-017-01: Backups must contain all information required to reconstruct the application's financial records.

BR-017-02: Backup operations must preserve data consistency.

BR-017-03: Restore operations must validate backup integrity before modifying existing information.

BR-017-04: Restore failures must not corrupt existing financial records.

BR-017-05: Users must explicitly authorize restoration when existing data will be replaced.

BR-017-06: Data export must remain independent of application-specific backup formats.

3. Future Enhancements

The conceptual design will accommodate:

Scheduled automatic backups.
Backup retention policies.
External storage destinations.
Cloud backup integration.
Automated backup verification.

These capabilities are deferred beyond the initial release.

4. Important Distinction

Backup and export serve different purposes.

A backup preserves everything necessary to restore Financial Tracker.

An export makes financial information available for use outside Financial Tracker.

Both are valuable, but they should not be treated as interchangeable.

Conceptual Design: Decision CD-018
Dashboard-Centered User Experience

Decision: Option B, Dashboard-Centered Navigation

Status: Established

1. Conceptual Requirements

Main Application Window

A single primary application window.
A persistent navigation sidebar.
A financial dashboard as the default landing page.
Dedicated functional areas accessible through navigation.
Consistent navigation and interaction patterns.

Primary Navigation

The application will provide access to:

Dashboard
Transactions
Budgets
Accounts
Investments
Assets & Liabilities
Reports
Settings

These represent conceptual functional areas, not final screen designs.

2. Dashboard

Consistent with CD-007, the dashboard will present:

Current net worth.
Total assets and liabilities.
Cash position.
Investment allocation.
Annual budget performance.
Income and expense summaries.
Historical financial trends.

Dashboard information should support navigation to underlying details.

3. Drill-Down Navigation

Users should be able to move naturally from summaries to details.

Example: Budget Navigation

Annual Budget → Housing → Home Maintenance → Individual Transactions

Example: Investment Navigation

Investments → Brokerage Account → Individual Holdings → Valuation History

Example: Net Worth Navigation

Net Worth → Assets → Real Estate → Property Valuation History

4. User Experience Principles

UX-018-01: Financial understanding takes priority over data entry.

UX-018-02: Navigation must remain consistent across functional areas.

UX-018-03: Summary information should support drill-down wherever practical.

UX-018-04: Users should not need to understand the application's internal architecture.

UX-018-05: Financial calculations must remain outside the user interface, consistent with CD-008.

UX-018-06: The interface should clearly distinguish editable information from calculated values.

UX-018-07: Historical and current financial information must be clearly identified.

5. Future Considerations

The design should accommodate:

Customizable dashboard layouts.
User-selected dashboard metrics.
Saved reporting views.
Alternative navigation layouts.
Future web-based presentation.

These are not required for the initial release.

Conceptual Design: Decision CD-019
Application Security and Access Control

Decision: Option A, Windows Account Security

Status: Established

1. Security Philosophy

Financial Tracker 1.0 will rely primarily on Windows operating system security to control access to the application and its financial information.

The initial release will not implement a separate application authentication system.

Guiding Principle: Security measures should provide meaningful protection rather than merely create the appearance of security.

2. Conceptual Requirements

Application Access

Financial Tracker operates within the authenticated Windows user session.
No separate application username or password is required.
Access to application data relies on Windows file permissions.
Financial records are stored in a location appropriate for user-specific application data.

Financial Data Protection

Financial information must not be stored in publicly accessible locations.
Application data should be protected by operating system permissions.
Financial records must not be transmitted to external services without an explicitly authorized feature requiring it.
Sensitive financial information should not appear unnecessarily in diagnostic logs.

Backup Security

Users control where backup files are stored.
Backups must be treated as sensitive financial information.
Exported financial records require the same consideration.
3. Explicit Limitations

We should document what this decision does not provide.

No application-specific authentication.
No application-managed database encryption.
No separate user roles or permissions.
No protection against someone already operating within an authorized, unlocked Windows session.
No guarantee that copied database files cannot be read elsewhere.

Windows full-disk encryption, if enabled, may provide additional protection for data at rest, but it is outside Financial Tracker's application-level security.

4. Future Security Enhancements

The conceptual design should accommodate:

Database encryption.
Application authentication.
Automatic application locking.
Encrypted backups.
More granular access permissions.
Security requirements associated with future network access.

These capabilities are deferred.

Important: If we eventually move Financial Tracker to a network-accessible or web-hosted application, we must revisit this decision before deployment.

5. Business Rules

BR-019-01: Financial Tracker will not require application-specific authentication in its initial release.

BR-019-02: Application data must be stored in a user-protected location.

BR-019-03: Financial information must not be transmitted externally without an authorized purpose.

BR-019-04: Sensitive financial information must not be unnecessarily exposed through application logging.

BR-019-05: Security requirements must be reassessed before enabling network access or automated financial connections.

