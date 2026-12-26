## Document Control

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved

## Problem Statement

Three company-wide processes at Cuba Corp — recording attendance, distributing internal news, and finding a colleague's contact details — are held outside any system today, and each one fails in its own way.

| Process today | Mechanism | Consequence | Stakeholder |
|---|---|---|---|
| Entry and exit times | Shared Excel sheets | HR spends its time consolidating sheets instead of on HR work (BG-002); nothing stops a clocking from being recorded by someone else; the record is not trustworthy for reporting (BG-003). | STK-003, STK-002 |
| Internal announcements | Mass emails | A message cannot be found again once read; HR cannot tell whether anyone saw it; a typo in a sent email cannot be corrected. | STK-002, STK-003 |
| Colleague contact data | An outdated PDF of phone numbers | The PDF is stale the moment somebody changes role or office; there is no way to search it by department or office. | STK-002 |

The two hard facts the problem statement rests on:

- **200 employees in 3 offices** must keep using shared Excel sheets for lack of an alternative (declared scope).
- **Employee data already has one home: Active Directory** (CON-002), operated by STK-004. The problem is not that the data is absent — it is that nothing reads it.

## Product Position Statement

| For | Cuba Corp employees (STK-002) and the HR Director (STK-003) |
|---|---|
| Who | Record attendance in shared Excel sheets, send announcements by mass email, and look up colleagues in an outdated PDF |
| The product | Cuba Corp Portal is an internal web application |
| That | Gives every employee one place to clock in and out, read HR news, and search the corporate directory over Active Directory |
| Unlike | A shared Excel sheet, a mass email, or a static PDF — none of which hold one authoritative record, and none of which can be corrected after the fact without losing the trail |
| Our product | Records every clocking with an auditable correction trail, publishes news that can be edited or hidden without being destroyed, and reads employee data from Active Directory rather than copying it |

## Stakeholder Summary

| Stakeholder | Role | What they need from the portal | Influence |
|---|---|---|---|
| STK-003 Laura Gómez | HR Director, project sponsor | Replace Excel, mass email and the PDF with one authoritative record; keep the audit trail compliance requires; cut the HR time spent on these processes by half (BG-002). | High |
| STK-002 Cuba Corp employees | End users, 200 people in 3 offices | Clock in and out in under a second, see their own month, read the news, find a colleague. | Medium |
| STK-004 Infrastructure team | Operates Active Directory, Keycloak and the Windows Server estate the portal runs on | Be asked to change nothing in Active Directory; operate one more .NET application on the estate they already run. | High |
| STK-001 Miguel Torres | Software Engineer — does not build the system, clarifies engineering doubts | A boundary the technical roles can design against without asking him the same question twice. | High |

## Product Overview

One internal web application, reachable only from the corporate network (CON-007), for 200 employees in three offices in a single timezone (CON-004). One .NET application on the Windows Server estate Infrastructure already runs (CON-005) with one PostgreSQL 18 instance beside it (NFR-004). Every session authenticates corporate credentials through the existing Keycloak OIDC provider federating Active Directory (CON-003). Authorization has exactly two levels, both derived from AD group membership: HR and everybody else (CON-011).

The system boundary and the actors on it:

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle

title Cuba Corp Portal - system boundary, actors and candidate use cases

actor "Employee\nSTK-002" as EMP
actor "HR staff\nmember of the HR AD group\nSTK-003" as HR
actor "Active Directory\nLDAP, operated by STK-004" as AD
actor "Keycloak\nOIDC provider, operated by STK-004" as KC

rectangle "Cuba Corp Portal" {
  package "Clocking - declared area UC01" {
    usecase "UC-001 Clock in / Clock out" as UC001
    usecase "UC-002 View own clocking history" as UC002
    usecase "UC-003 Export monthly clocking report (CSV)" as UC003
    usecase "UC-004 Correct or insert a clocking" as UC004
  }
  package "News - declared area UC02" {
    usecase "UC-005 Read and filter news" as UC005
    usecase "UC-006 Publish news" as UC006
    usecase "UC-007 Edit published news" as UC007
    usecase "UC-008 Unpublish news" as UC008
    usecase "UC-009 Feature or unfeature news" as UC009
  }
  package "Directory - declared area UC03" {
    usecase "UC-010 Search employee directory" as UC010
    usecase "UC-011 Assign or clear worker category" as UC011
  }
}

EMP --> UC001
EMP --> UC002
EMP --> UC005
EMP --> UC010

HR --> UC003
HR --> UC004
HR --> UC006
HR --> UC007
HR --> UC008
HR --> UC009
HR --> UC011

UC010 --> AD : reads the six fields, read-only (CON-002)
UC011 --> AD : resolves the AD user id (CON-016)
KC --> UC001 : authenticates every session

note bottom of KC
  Cross-cutting, not a use case: every UC runs inside an
  authenticated OIDC session (CON-003). Recorded as an
  included constraint in the Supplementary Specification.
end note

note bottom of AD
  Read-only for the portal. No write-back, no local copy
  of the employee (CON-002, CON-016).
end note
@enduml
```

What the portal stores, in one statement, because it bounds every design decision: Active Directory user id → worker category, and nothing else about a person (CON-016). Everything else about an employee is read from Active Directory at the time it is shown.

### Not in scope

Each line below is a declared exclusion. It stays out unless a Change Request brings it in.

- No native mobile app (responsive web only).
- No push notifications.
- No integration with the payroll system.
- No vacation or sick-leave management (separate system).
- No biometric clocking (AD username/password only).
- No Keycloak work of any kind — already deployed, already federated to AD, maintained by someone else: no realm design, no client provisioning scripts, no Keycloak hosting, no Keycloak as something we install in the deployment diagram.
- No writing back to Active Directory and no editing of employee fields anywhere in the portal — a wrong job title is fixed in AD, not here.
- No local copy of the employee, no sync job, no reconciliation screen, no conflict resolution — the portal stores AD user id → worker category and nothing else about a person.
- No news archive screen — newest-first plus category filter is the whole navigation.
- No hard delete of a news item — unpublish hides it, the record stays for the audit trail.
- No offline mode beyond the clocking retry — no PWA, no service worker, no installable app, no client cache of the directory or the news.
- No permission model beyond the two AD-group levels — no role matrix, no permission administration screen, no rule that reads the worker category to decide what somebody may do.
- No rule that features a news item by itself — no most-recent, no most-read, no expiry date on the banner; HR flags it and HR unflags it.

## Features
Each feature is stated with the declared requirement it realizes and a measurable success criterion. Volatility is not restated here: the Use-Case Model owns that value, per use case, in its Use-Case Survey.

```plantuml
@startwbs
title Cuba Corp Portal - features by area, declared requirement and priority

* Cuba Corp Portal
** Clocking (UC01)
*** Clock in / clock out [FR-007, Must]
*** View own current-month clockings [FR-004, Must]
*** Correct or insert a clocking (HR) [FR-009, Must]
*** Export monthly clocking report CSV [FR-005, Must]
*** Offline clocking retry, browser-held 5 min [scope statement, Must]
** News (UC02)
*** Read and filter news [FR-008, Must]
*** Publish news [FR-011, Must]
*** Edit published news [FR-003, Must]
*** Unpublish news [FR-001, Must]
*** Feature / unfeature news [FR-010, Must]
** Directory (UC03)
*** Search employee directory over AD [FR-006, Must]
*** Assign or clear worker category [FR-002, Must]
@endwbs
```

| Feature | Declared requirement | Realized by | Priority | Measurable success criterion |
|---|---|---|---|---|
| Clock in / clock out | FR-007 | UC-001 | Must | The button reflects the employee's current status; a press records the exact time and confirms; the operation responds in under 1 s (NFR-002). |
| Offline clocking retry | Scope statement (offline clocking retry, browser-held, up to 5 minutes — the only offline behaviour) | UC-001 | Must | A clocking attempted while the network is unreachable is held in the browser and sent on retry within 5 minutes; beyond that it is not held. |
| View own current-month clocking history | FR-004 | UC-002 | Must | An employee sees their own clockings for the current month and no other employee's. |
| Correct or insert a clocking (HR) | FR-009 | UC-004 | Must | Only HR can correct or insert; the original record is never overwritten in place and never deleted (CON-010); the change carries who, when, previous value and a free-text reason (NFR-001). |
| Export monthly clocking report (CSV) | FR-005 | UC-003 | Must | One calendar month, Europe/Madrid; the eight columns in the declared order; one row per employee per day with at least one clocking; a missing clock-out exports ClockOut and HoursWorked empty; Corrected = Y when HR touched that day. |
| Read and filter news | FR-008 | UC-005 | Must | News sorted newest first; filter by the four categories; the featured item shows as a banner when one is featured; no comments, no reactions. |
| Publish news | FR-011 | UC-006 | Must | HR publishes title, body, date and one of the four categories; author and timestamp are recorded (NFR-001). |
| Edit published news | FR-003 | UC-007 | Must | HR edits without republishing; the edit is audited (who, when) exactly as the publication is. |
| Unpublish news | FR-001 | UC-008 | Must | Unpublish hides the item and keeps the record (CON-012); the audit trail survives. |
| Feature or unfeature news | FR-010 | UC-009 | Must | At most one item is featured at any moment wherever the change comes from (CON-013); featuring one un-features the previous; with none featured the banner does not render. |
| Search employee directory | FR-006 | UC-010 | Must | Search by name, department or office; each entry shows name, job title, department, office, email, extension and worker category; the six AD fields are read-only over LDAP; corporate data only. |
| Assign or clear worker category | FR-002 | UC-011 | Must | HR assigns one of the four declared categories or clears it from the directory screen; the change is audited; category never drives access control (CON-014). |

### Architecture-significant features

These force architectural decisions; the Use-Case Model carries their volatility rating and the use cases that encapsulate them.

| Feature | Why it forces an architectural decision |
|---|---|
| Clock in / clock out with offline retry (FR-007) | A browser-held retry of up to five minutes means a clocking may be flushed after a reload; the retry semantics and the idempotency of the press must be decided, not conventional. |
| Export monthly clocking report (FR-005) | The exact column contract, the Europe/Madrid boundary, the empty-not-zero rule for a missing clock-out and the Corrected flag are a format the DB read must satisfy — this is where an implementation decision would silently corrupt HR's report. |
| Search employee directory over LDAP (FR-006) | Every search reads Active Directory live, read-only, with no local copy (CON-002, CON-016); LDAP attribute availability across the three offices is the project's significant risk (R001). |
| Auditing on every write (NFR-001) | Four different records — news publish, edit, unpublish, category change, clocking correction — carry an audit trail read directly from the database, with no in-portal view screen. |

## Assumptions and Dependencies

| Item | Type | Statement | If it fails |
|---|---|---|---|
| Keycloak OIDC client | Dependency | Already registered and its credentials are with the development team (CON-003); login is testable from day one — no request to raise, no queue, no gate. | Nothing in this project's plan waits on it; a delay is not a risk of this project and is not registered. |
| Active Directory attributes | Assumption | The six directory attributes are filled consistently across the three offices. | This is risk R001, not an assumption the plan rests quietly on: if not tested early, the directory shows gaps. |
| Timezone | Assumption | All three offices are Europe/Madrid; no multi-timezone case (CON-004). | Nothing to normalize; would become a Change Request. |
| EmployeeId | Assumption | `sAMAccountName` is populated and unique in all three offices, unlike employeeID and employeeNumber (CON-008). | The export key would have no substitute. |
| Single application instance | Assumption | One .NET application on the existing Windows Server estate (CON-005) is enough for 200 employees. | Not elaborated; no horizontal-scaling requirement is declared. |
| Network | Dependency | The portal is reachable only from the corporate network (CON-007). | Off-network use is out of scope by declaration. |

## Constraints

| Constraint | Effect on the product |
|---|---|
| CON-001 | Worker categories are a closed list of exactly four: Full-time, Part-time, Contractor, Intern. Not configurable; no fifth value without a Change Request. |
| CON-002 | Directory data lives solely in Active Directory, read over LDAP, read-only in the portal; no local copy, no write-back. |
| CON-003 | Authentication is corporate credentials via the existing Keycloak OIDC provider federating AD; the portal is an OIDC client only. |
| CON-004 | One timezone, Europe/Madrid; stored UTC, displayed local. |
| CON-005 | A .NET application on the internal Windows Server estate, operated by Infrastructure. |
| CON-006 | At most one clocking pair per employee per calendar day; a pair never crosses midnight; an open clocking at midnight is an incomplete day under the missing-clock-out rule. |
| CON-007 | Accessible only from the internal corporate network. |
| CON-008 | EmployeeId in the export is the AD `sAMAccountName`, read from the session and written as-is; no mapping table. |
| CON-009 | A worker has at most one category and it may be empty — no default invented; an employee with no category still appears in the directory and in the export, field blank. |
| CON-010 | Clocking records are immutable: never overwritten in place, never deleted; only HR corrects or inserts, each audited. |
| CON-011 | Authorization has exactly two levels from AD group membership: HR and everybody else. No role matrix, no permission screen, no per-category rule. |
| CON-012 | News items are never deleted; unpublishing hides and keeps the item. |
| CON-013 | At most one news item featured at any moment; featuring is a manual HR flag, never automatic; featuring one un-features the previous; unpublishing the featured item leaves no banner. |
| CON-014 | Worker category is descriptive only — shown and filtered in the directory, and a column of the export; nowhere else. |
| CON-015 | Target browsers: current Chrome and Edge. |
| CON-016 | Worker category is stored as a link, AD user id → category; the local table holds two columns and nothing else. |

## Other Product Requirements

Non-functional requirements are stated in full, with thresholds, in the Supplementary Specification. Their outline:

| ID | Category | Statement |
|---|---|---|
| NFR-001 | Functionality — audit trail | Author and timestamp on every news publication, edit and unpublish, and on every worker-category change; for each HR clocking correction, who, when, the previous value and a free-text reason. Written directly to the database, read ad hoc; no in-portal audit view screen. No external compliance regime, no mandated retention period. |
| NFR-002 | Performance | Page load under 3 s on the corporate network; clock in/out under 1 s; measured end-to-end as the employee experiences it, including the clocking page's script. |
| NFR-003 | Reliability — availability | Available during extended working hours Monday–Friday 07:00–19:00, with fault tolerance within the corporate network. 24/7 not required. |
| NFR-004 | Design constraint | PostgreSQL 18 — major version pinned, patch level floats; installed by Infrastructure on the same Windows Server estate. |

### Business goals the product is measured against

| Goal | Measure |
|---|---|
| BG-001 | 80 % of the 200 employees using the portal within 3 months. |
| BG-002 | HR management time spent on these processes cut in half. |
| BG-003 | Excel no longer used to record new clockings. |

BG-003 is the goal the clocking feature exists to meet; R002 (employees keeping Excel out of habit) is the risk that stands between the feature and the goal.
