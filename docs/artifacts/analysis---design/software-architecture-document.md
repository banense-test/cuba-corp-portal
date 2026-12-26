## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: Lifecycle Architecture (end of Elaboration) — not yet achieved

## Architectural Representation
This document is the 4+1 view model of the Cuba Corp Portal. Views are slices through the model; only elements with wide impact on structure, performance, robustness or evolvability are in them. The Designer refines the subsystems defined here into classes; the Implementer builds against the interfaces named here.

| View | Addresses | Where the baseline stands | Section |
|---|---|---|---|
| Logical | The nine elements, the interfaces between them, and the use case each subsystem rests on | Baselined — decomposition, interface contracts and volatility per subsystem | Logical View |
| Process | Concurrency, transaction boundaries, invariants under a race | Baselined — the four threads of control that matter | Process View |
| Deployment | Executables on nodes | Baselined — one application node, one database node, inside the corporate network | Deployment View |
| Implementation | Static organization of the source | Baselined — subsystem to project mapping, version stack | Implementation View |
| Use-Case | Validates the four above against the scenarios that force decisions | Baselined — the three High use cases realized; each view exercised by a scenario | Use-Case View |

A Data View is included because the declared constraints (CON-006, CON-010, CON-013, CON-016) are stated as invariants over stored data, and the interface boundaries above are only credible if the store can hold them.

The Design Mechanisms section (under Architectural Goals and Constraints) maps each analysis mechanism to the shape of the solution that provides it. Design Mechanisms is a subsection, not a sixth view: the 4+1 views stay as the model of record.

## Architectural Goals and Constraints
| Goal | Source | Architectural consequence |
|---|---|---|
| The page is usable and the clocking answers fast on the corporate network | NFR-002 (page load under 3 s, clocking under 1 s) | One LDAP query per directory search with a projected attribute set, no per-entry lookup; the clocking write is one insert and one read; nothing is cached locally (CON-002 forbids the cache, not the speed). |
| Employee data stays in Active Directory | CON-002, CON-016 | One subsystem owns the whole boundary around a person; the local store holds the AD user id and the category and nothing else. |
| Every audited write carries its audit row | NFR-001, CON-010 | One audited-write mechanism, co-written in the same transaction as the write it audits. |
| A clocking row is written once and never rewritten | CON-006, CON-010 | The at-most-one-pair-per-day rule and the idempotency of a retried press are enforced by a key in the store, not by a check in the caller. |
| One featured news item at any moment | CON-013 | A store-level uniqueness invariant, so no code path can break it. |
| The portal is one .NET application on the estate Infrastructure runs | CON-005, NFR-004 | One application node, one PostgreSQL 18 node, no distributed topology, no message broker, no background service. |
| Availability is the business window, not 24/7 | NFR-003 | No cluster, no replica, no failover role is designed; the window is Monday–Friday 07:00–19:00. |

| Constraint | Effect on the architecture |
|---|---|
| CON-001 | Worker category is a closed four-value enumeration at the store and at the type — not a lookup table, not a configuration. |
| CON-003 | Authentication is delegated entirely to the existing Keycloak OIDC provider; the portal holds a client credential and a session, and no Keycloak component appears in the deployment. |
| CON-004 | One corporate clock: UTC at the store, Europe/Madrid at display and at the export month boundary. |
| CON-007 | Every node in this architecture sits inside the corporate network; no external-facing surface exists. |
| CON-008 | EmployeeId in the export is the AD `sAMAccountName` taken from the session — no mapping table and no join is designed for it. |
| CON-011 | Two authorization levels only, read from AD group membership at sign-in. No permission store, no role model, no policy engine. |
| CON-012 | News has a state, not a delete: unpublishing is a state change, and no delete path exists in the API or in the store. |
| CON-014 | Worker category is a display and filter field; it takes no part in access decisions anywhere in the architecture. |
| CON-015 | Server-rendered pages for current Chrome and Edge; no SPA framework, no service worker. |

### ADR: one application process, decomposed by area of change and not by layer

**Context.** Three areas of change carry the declared scope: the clocking day, the news lifecycle, and the boundary around a person. The mandatory design input fixes .NET 10 and Razor Pages with no SPA.

**Decision.** One ASP.NET Core process, decomposed into nine elements: five domain subsystems — Clocking Record, Clocking Report, News Publishing, Directory and Person Identity, Audit Trail — each encapsulating a decision likely to change; Access Guard for identity and the two authorization levels; two platform mechanisms (Portal Data Store, Corporate Clock); and the Portal Web Surface as delivery surface. Every boundary between them is an interface. Layering (web surface → subsystems → store) is the *packaging*, not the decomposition.

**Alternatives.** (a) Decomposition by layer only — Presentation / Application / Domain / Infrastructure — rejected: any change to the clocking day, the export contract or the AD boundary then ripples across all four layers. (b) A SPA with a separate API — rejected: the mandatory design input names Razor Pages and no SPA; it also doubles the surface for no declared requirement. (c) Services per area — rejected: 200 employees, one application node, one database. No declared requirement justifies distribution, and it would add the failure modes NFR-002 and NFR-003 do not ask for.

**Consequences.** Subsystem boundaries are testable seams and can be extracted later if a requirement ever appears. The single process is a shared failure domain: one crash takes the whole portal down, which matches the declared availability window (NFR-003).

### ADR: the retried clocking press is idempotent by a press key held in the store

**Context.** R003 is the risk this press key removes the cause of; the Risk List owns its score and its strategy. UC-001 A1 lets the browser hold a press for up to 5 minutes and replay it. A replay whose first request did in fact arrive must not create a second row; a second row makes CON-006 and CON-010 impossible to meet as declared. The Risk List carries a second High risk, R008, whose score and strategy it owns — a schedule exposure, not a mechanism one: it is the reason no measure has been taken against this architecture, and its treatment is not this architecture's (the rework of PR #1, Issue #6, and the idempotent solution sync, Issue #2, then the measures).

**Decision.** Each press carries a client-generated press identifier. The clocking row is keyed uniquely on (adUserId, workDate, pressId). The insert is attempted; a duplicate key returns the stored row instead of a new one. The clocking time recorded is the server's UTC time at the first accepted request — never a time the browser supplies, and never the time of the replay.

**Alternatives.** (a) A server-side dedupe window over recent presses — rejected: a window is a heuristic, and the client's replay may arrive after it. (b) An in-process lock — rejected: it does not survive a restart and does not survive a second instance; the invariant would rest on a deployment fact. (c) "Check then insert" in application code — rejected: two requests in flight both pass the check.

**Consequences.** The invariant is enforced where a race cannot defeat it. The browser must generate and keep one identifier per press, which is the only client state the architecture asks for. A press replayed after 5 minutes is not sent at all.

### ADR: one audited-write mechanism, co-written in the transaction of the write it audits

**Context.** NFR-001 requires an audit record on every news publish, edit and unpublish, on every worker-category change and on every clocking correction or insertion. No in-portal screen reveals a missing row; the trail is read directly from the database. R005 is the risk that a path bypasses it.

**Decision.** A single Audit Trail subsystem exposes the only way an audited record is appended. The audit row is inserted in the same database transaction as the record it audits; if either insert fails the transaction rolls back and the write does not land. A clocking correction appends a new clocking row carrying who, when, the previous value and the free-text reason; the original row is never updated and never deleted.

**Alternatives.** (a) Audit by an interceptor or a decorator — rejected: an interceptor is opt-in per path, which is exactly the hole R005 names. (b) Audit through a database trigger — rejected: the reason and the previous value are application facts, and a trigger would put the audit contract inside the schema where the Designer cannot express it. (c) An asynchronous audit queue — rejected: a lost message loses the audit row silently, and there is no consumer to lose it to.

**Consequences.** An audited write costs two inserts in one transaction. A path that writes outside this mechanism is a design defect, and no such path is declared in this architecture.

### ADR: the boundary around a person is one subsystem, reading LDAP live and owning the single local link

**Context.** CON-002 keeps the six identity fields solely in Active Directory with no local copy, no sync and no reconciliation. CON-016 reduces what the portal stores about a person to one link: AD user id → category, two columns. R001 (attribute completeness across three offices) and R006 (the live read against NFR-002's 3 seconds) both bear on this boundary and nowhere else.

**Decision.** One subsystem owns everything the portal does with a person: the live read-only LDAP query and the category link. The query projects exactly the six attributes the screen shows, is filtered server-side by the search term, department and office, and is paged. Categories for the matched user ids are read from the local link in one query and joined to the result in memory; the category filter narrows the result and never decides access (CON-014). No cache of the directory result is held, in the browser or on the server.

**Alternatives.** (a) A local copy refreshed by a sync job — rejected as declared out of scope (CON-002: one home, no sync, no conflict to resolve), and it would not answer R001 — a copy of an empty attribute is empty. (b) Per-entry LDAP lookups as the result renders — rejected: it multiplies the latency that R006 measures. (c) A cache with a short TTL — rejected: it is a local copy under another name, and the constraint forbids it.

**Consequences.** R001 is an AD data question put to Infrastructure, never a reason to keep a copy. The 3-second budget is spent in one query, which is what makes its shape the architecture's business.

### ADR: invariants that survive a race live in the store, not in the caller

**Context.** Three declared invariants are stated as absolutes: at most one clocking pair per employee per calendar day (CON-006), a clocking row never rewritten or deleted (CON-010), at most one featured news item wherever the change comes from (CON-013). The first two pull against each other if stated naively: CON-010 requires an HR correction to append a second row for a day that already holds the employee's row, so a plain unique key on (adUserId, workDate) would make the correction impossible.

**Decision.** Each is a constraint of the store: a uniqueness key for the press on (adUserId, workDate, pressId); for the day's pair, two partial unique indexes scoped to the employee-recorded rows only (`source = 'Employee'`) — at most one open and at most one completed employee row per employee per calendar date, HR-appended rows being unbounded by design and the effective row of a day being the greatest append order; and a partial unique index permitting at most one featured news row. Featuring a new item unsets the previous one and sets the new one in the same transaction. No application-level lock, no singleton, no scheduled reconciliation.

**Alternatives.** (a) Application checks before write — rejected: two concurrent requests both pass. (b) A background job that repairs the state — rejected: no background task exists in this architecture and a repaired violation is a violation that happened. (c) A plain unique key on (adUserId, workDate) — rejected: it forbids the HR-appended correction row CON-010 requires, and would force a correction to overwrite the original, which CON-010 forbids.

**Consequences.** Violations are impossible rather than unlikely, and the failure a race produces is a refused request, not a corrupted record. The day-pair key is a key over the employee-recorded rows only; a day may hold any number of HR-appended rows and the reader folds them by append order to the effective one.

### ADR: persistence is PostgreSQL 18 read through Npgsql with explicit SQL

**Context.** NFR-004 pins PostgreSQL 18 (major pinned, patch floats) on the estate Infrastructure runs. The project's version policy pins the framework at `net10.0`, governing the nuget registry.

**Decision.** The four stored records of the Data View — the clocking record, the audit record, the news item and the worker-category link — are accessed with explicit parameterised SQL through Npgsql 11.0.0 (resolved for `net10.0` by the version policy: the newest stable that supports the declared framework). The directory has nothing to map, so no object-relational mapping sits over it. Schema shape and column types are the Designer's and the Database Designer's in Elaboration.

**Alternatives.** (a) An object-relational mapper — rejected: the whole model is four records, one of which is two columns, and the invariants above are indexes that a mapper's model would obscure. (b) A document store for the news body — rejected: one database on one estate is what was declared (NFR-004).

**Consequences.** The store's constraints are visible in the schema and reviewable, which is what makes the ADR above enforceable. `Microsoft.Extensions.*` abstractions arrive with Npgsql and are not added separately.

### Design Mechanisms

Each analysis mechanism becomes a design mechanism: the capability it provides, the properties it must hold, and the shape of the solution that provides them. A product is named only where the stakeholder declared one (PostgreSQL 18 · NFR-004, Keycloak · CON-003, Active Directory · CON-002, `.NET 10` and Razor Pages · the mandatory design input).

| Analysis mechanism | Capability it provides | Properties it must hold | Design mechanism — the shape of the solution |
|---|---|---|---|
| Persistence (CON-005, NFR-004) | Store the four records the Data View declares and enforce the invariants a race could break | Transactional; constraint-enforcing; one store; no ORM in the path of an invariant | `IPortalStore` (COMP-008) over PostgreSQL 18 with explicit parameterised SQL through Npgsql 11.0.0. Uniqueness keys and a partial unique index carry the invariants; the store refuses a duplicate rather than the caller checking first |
| Audited write (NFR-001, CON-010) | Append an audit row for each of the five audited writes, together with the write it audits | Atomic with the write; the only way in; a correction records a previous value and a reason | `IAuditedWrite` (COMP-006): `append(entry)` runs inside the caller's open transaction, so both rows commit or neither does. No interceptor, no trigger, no queue |
| Idempotent clocking press (FR-007, UC-001 A1, R003) | A replayed press records one row and never two | Server time recorded, never browser time; the outcome independent of which request arrives first | `IClockDay.press(employee, pressId)` (COMP-002) with a unique key on (adUserId, workDate, pressId) in the store; a repeat returns the stored row |
| Clocking day shape (CON-006, CON-010) | At most one employee-recorded open row and one employee-recorded completed row per employee per calendar date; a pair never crosses midnight | Enforced for any caller, including HR correction; an HR correction appends a row for the same day and must remain possible | Two partial unique indexes over the employee-recorded rows only (`source = 'Employee'`) — `ux_clocking_day_open` and `ux_clocking_day_complete` on (adUserId, workDate). HR-appended rows are unbounded by design (CON-010): the effective row of a day is the greatest append order. A date-boundary check at the write; an open-at-midnight day follows the missing-clock-out rule |
| Single featured item (CON-013) | At most one featured news item at every instant | Holds wherever the flag is set — publish, edit, the dedicated control | Partial unique index over `isFeatured`; the set of a new featured item unsets the previous one in the same transaction |
| News lifecycle without delete (CON-012) | Hide a news item and keep the record | No delete path exists in the API or the store | `state` is the lifecycle field; unpublish is a state change |
| Identity (CON-003) | Establish who the caller is, once per session | Delegated; the portal holds no password | `ISessionIdentity` (COMP-007) resolved at OIDC sign-in against the existing Keycloak; the portal holds a client credential and a session |
| Authorization (CON-011) | Two levels, derived from AD group membership | No permission store, no role model, no per-category rule | `SessionIdentity.isHr` read from AD group membership at sign-in; the sidebar hides HR entries and the controller checks again |
| Live directory read (CON-002, CON-016, R001, R006) | The six identity fields on every search, inside the 3-second page load | No local copy, no cache, no write-back; the category joined from the one local link | `IPersonLookup` (COMP-005): one LDAP query per search, server-side filter, projected, paged; `ICategoryLink.forUserIds` reads the two-column link in one store query |
| Worker category link (CON-001, CON-009, CON-016) | Store AD user id → category and nothing else about a person | Closed four-value list; may be absent; descriptive only | `ICategoryLink` over a two-column table; the enumeration at the type and the store; no default value invented |
| Corporate time (CON-004) | UTC at the store, Europe/Madrid at display and at the month boundary | One timezone; the export month boundary is Madrid | `ICorporateClock` (COMP-009): `utcNow()` and `monthBoundary(month)` |
| Browser-held press retry (UC-001 A1) | Hold a press the network could not carry, for up to 5 minutes | No PWA, no service worker, no cache of directory or news; the only client state | The retry buffer of COMP-001: one pressId generated per press, replayed unchanged until delivered or 5 minutes elapse |

```plantuml
@startuml
title Design mechanisms - the store-enforced invariants, the one audited-write path, the session contract
hide empty members
skinparam classAttributeIconSize 0

package "Audited-write mechanism - NFR-001, R005" {
  interface "IAuditedWrite" as IAW {
    + append(entry) : AuditEntry
  }
  class "AuditedWrite" as AW <<mechanism>> {
    + append(entry) : AuditEntry
    + the audit row is inserted in the caller's open transaction
    + both rows commit or neither does
  }
  class "AuditEntry" as AE <<value>> {
    + auditedType : News | Clocking | Category
    + auditedId : uuid
    + action : enum
    + actorAdUserId : string
    + occurredAtUtc : timestamptz
    + previousValue : text <<clocking correction only>>
    + reason : text <<clocking correction only>>
  }
}

package "Idempotent press mechanism - UC-001 A1, R003" {
  class "ClockingPress" as CP <<mechanism>> {
    + status(employee, date) : ClockingDay
    + press(employee, pressId) : ClockingDay
    + correct(day, times, reason) : ClockingDay
    + the recorded time is the server UTC at the first accepted request
  }
  class "PressKey" as PK <<store constraint>> {
    + adUserId : string
    + workDate : date <<Europe/Madrid calendar date, CON-006>>
    + pressId : uuid
    <<unique index>>
  }
  class "ClockingDayKey" as DK <<store constraint>> {
    + adUserId : string
    + workDate : date <<Europe/Madrid calendar date, CON-006>>
    + ux_clocking_day_open : at most one open employee row per day
    + ux_clocking_day_complete : at most one completed employee row per day
    + both scoped to source = Employee; HR-appended rows unbounded (CON-010)
  }
}

package "Featured-invariant mechanism - CON-013" {
  class "FeaturedFlag" as FF <<store constraint>> {
    + partial unique index over isFeatured = true
    + at most one row holds it, whichever transaction sets it
  }
}

package "Session mechanism - CON-003, CON-011" {
  interface "ISessionIdentity" as ISI {
    + current() : SessionIdentity
  }
  class "SessionIdentity" as SI <<mechanism>> {
    + adUserId : string
    + sAMAccountName : string <<CON-008>>
    + isHr : boolean <<CON-011>>
    + resolved at OIDC sign-in; never read from a request parameter
  }
}

IAW <|.. AW
AW --> AE : appends one
CP --> PK : insert keyed by
CP --> DK : day shaped by
FF ..> CP : the featured flag is set through the same store transaction
ISI <|.. SI
SI ..> AE : actorAdUserId
SI ..> CP : employee identity

note bottom of AE
  Exactly five audited writes exist: publish, edit, unpublish
  (author + timestamp), worker-category change (who + when),
  clocking correction or insertion (who, when, previous value,
  free-text reason). No other write carries a previous value.
end note

note bottom of PK
  A replay of the same pressId returns the stored row: the
  insert attempt fails on the key and no second row is made.
  The key is in the store, so two requests in flight at once
  are serialised by it and no caller-side check is trusted.
end note

note bottom of DK
  The day-pair key of CON-006 is not a plain unique key on
  (adUserId, workDate): that would make an HR correction
  impossible, since CON-010 requires a correction to APPEND a
  second row for the same day. Two partial unique indexes over
  source = Employee hold at most one open and at most one
  completed employee row per day; HR-appended rows are
  unbounded, and the effective row of a day is the greatest
  append_seq.
end note
@enduml
```

**Where the mechanism boundary sits.** Every audited write reaches the store through `IAuditedWrite`; every clocking write through `IClockDay`; every store access through `IPortalStore`. A path that opens a connection and writes directly bypasses the mechanism and is a design defect — no such path is declared in this architecture. The Designer refines these contracts into design classes in the Design Model; the invariants above are the store's, not the caller's, and stay so through that refinement.

## Use-Case View
The use cases that force an architectural decision, and the decision each forces. This is the prioritization the Project Manager plans the iteration from. Volatility is the Use-Case Model's assessment, carried unchanged: the three **High** use cases are the ones the decomposition rests on and the ones realized below.

| UC | Volatility | Forced decision | Architecture element it validates | Risk carried |
|---|---|---|---|---|
| UC-001 Clock in / Clock out | **High** | The idempotency of a retried press, the status-dependent button, and the under-1-second response | COMP-002 Clocking Record, COMP-006 Audit Trail, COMP-008 Portal Data Store, COMP-001 Retry Buffer | R003 (High), R002 |
| UC-010 Search employee directory | **High** | A live read-only LDAP query per search, with the AD user id → category link joined and the category filter applied, inside the 3-second page load | COMP-005 Directory and Person Identity, COMP-007 Access Guard, COMP-008 Portal Data Store, COMP-001 Portal Web Surface | R001, R006 |
| UC-003 Export monthly clocking report | **High** | The eight-column contract, the Europe/Madrid month boundary, empty-not-zero for a missing clock-out | COMP-003 Clocking Report, COMP-009 Corporate Clock, COMP-008 Portal Data Store, COMP-005 | R004 |
| UC-004 Correct or insert a clocking | Low | An audited write that appends rather than overwrites | COMP-006 Audit Trail, COMP-002 Clocking Record | R005 |
| UC-009 Feature or unfeature news | Low | At most one featured item as a store invariant | COMP-004 News Publishing | — |

UC-002, UC-005 – UC-008 and UC-011 are Volatility Low and force no architectural decision: they run on the subsystems the five above fix, and they are detailed without touching the structure defined here.

**Confrontation order for the measures, as the Risk List states it:** R003 first (UC-001), then R006 and R001 on the directory read path (UC-010), then R004 (UC-003) and R005 (UC-004). The Risk List owns that order and the score and strategy of every risk. R008 is a schedule exposure no use case carries and no element of this document answers: it precedes this order, with the rework of PR #1 (Issue #6) and the idempotent solution sync (Issue #2) as its avoidance. R009 precedes it on the same ground and for a different cause: the CI test job provisions no PostgreSQL 18 service (Issue #10), so the integration cases that measure R003, R005 and R004 report Skipped — it gates the three store-held measures and is removed at the Integrator's stage, with no interface of this document changing for it. The measures below run once the rework is merged and the store cases execute in CI.

**Two entry points into one export.** UC-003 is entered from the clocking report screen and — for a member of the HR AD group — from the `[Export CSV (HR)]` control in the header of the clocking-history card of the main clocking screen (UC-003 A4; UC-002 A4, mandated by `docs/inputs/employee-portal-design.html`). Both call `IMonthReport.exportCsv(month)` on COMP-003 for the month the control names — one implementation, one contract, no boundary change. The card's own table stays the employee's own current month through `IClockDay.ownMonth` on COMP-002 and is untouched by the control.

### UC-003 realization — the export contract and the month boundary

```plantuml
@startuml
title UC-003 - Export the monthly clocking report: the eight-column contract, the Europe/Madrid boundary, empty-not-zero (R004)

actor "HR staff" as HR
participant "Portal Web Surface\nCOMP-001\nCLS-006 ClockingReportPage" as UI
participant "Clocking Report\nCOMP-003\nIMonthReport" as REP
participant "Directory and Person Identity\nCOMP-005\nIPersonLookup + ICategoryLink" as DIR
participant "Corporate Clock\nCOMP-009\nICorporateClock" as CLK
database "Portal Data Store\nCOMP-008\nIPortalStore" as DB
participant "Active Directory\nLDAP, read-only" as AD

HR -> UI : opens the clocking report for a month
UI -> REP : IMonthReport.month(month)
REP -> CLK : monthBoundary(month)\n00:00 first day to 23:59:59 last day, Europe/Madrid
CLK --> REP : [from, to] in UTC
REP -> DB : select the clockings of that month\none line per employee per day that has at least one
DB --> REP : rows, or none
REP -> DIR : ICategoryLink.forUserIds(employee ids)
DIR -> DB : select the category links for that id set
DB --> DIR : id -> category, or nothing (CON-009)
DIR --> REP : category per id, blank when absent
REP --> UI : the month table
UI --> HR : one line per employee per day with a clocking

HR -> UI : presses [Export CSV]
UI -> REP : IMonthReport.exportCsv(month)
REP -> DIR : IPersonLookup.resolveNames(employee ids)
DIR -> AD : one LDAP query, projected to the name attribute

alt Active Directory does not answer
  DIR --> REP : directory unavailable
  REP --> UI : the export is not produced
  UI --> HR : "the export could not be produced"\nno local copy exists to fall back on (CON-002)
else Active Directory answers
  AD --> DIR : name per user id
  DIR --> REP : FullName per employee
  REP -> DB : select the clockings of the month again\nwith the Corrected flag per day
  DB --> REP : rows
  loop one row per employee per day that has a clocking
    alt the clock-out is recorded
      REP -> REP : ClockOut = HH:mm (24h, no seconds, Europe/Madrid)\nHoursWorked = decimal hours, two decimals,\nfrom the recorded times - not the minute-rounded display values
    else the clock-out is missing (CON-006, UC-001 A3)
      REP -> REP : ClockOut and HoursWorked EMPTY - never a zero
    end
    REP -> REP : Corrected = Y when HR corrected or inserted\na clocking of that day, N otherwise
  end
  REP --> UI : the CSV with the columns in the FR-005 order
  UI --> HR : the CSV file
end

note right of REP
  The eight columns, in this order and not re-orderable:
  EmployeeId, FullName, WorkerCategory, Date,
  ClockIn, ClockOut, HoursWorked, Corrected.
  EmployeeId = sAMAccountName from the session, as-is (CON-008).
  Date ISO 8601; ClockIn/ClockOut 24-hour HH:mm; HoursWorked two decimals.
  A day with no clocking produces NO row - the portal records
  clockings, not absences.
end note

note right of DB
  Read only: no clocking and no employee data is changed by
  the export (UC-003 postcondition). The employee's category is
  descriptive here - it never decides what may be exported (CON-014).
end note

note over UI
  Two entry points into the same export: this screen, and - for a
  member of the HR AD group - the [Export CSV (HR)] control in the
  header of the SCR-02 clocking-history card (UC-003 A4, UC-002 A4).
  Both call IMonthReport.exportCsv(month) on COMP-003 for the month
  the control names: one implementation, one contract, no boundary
  change. The card's own table stays the employee's own current
  month through IClockDay.ownMonth and is not part of this export.
end note
@enduml
```

### Which view each scenario validates

No view exists here without a scenario exercising it.

| Scenario realized below | Logical | Process | Deployment | Implementation |
|---|---|---|---|---|
| UC-001 — the retried press records one row | COMP-001, COMP-002, COMP-006, COMP-007, COMP-008 | Two presses in flight serialised by the store key | Portal → application host → database node | `CubaCorpPortal.Clocking` → `CubaCorpPortal.Platform` |
| UC-010 — the live LDAP read inside the page-load budget | COMP-001, COMP-005, COMP-007, COMP-008 | One read path, no deferred work | Application host → Active Directory over LDAPS | `CubaCorpPortal.Directory` → `CubaCorpPortal.Platform` |
| UC-003 — the export contract and the month boundary | COMP-003, COMP-005, COMP-009, COMP-008 | One read, one AD query, no transaction | Application host → Active Directory → the CSV to the browser | `CubaCorpPortal.Clocking` → `CubaCorpPortal.Directory` |

The UC-003 realization covers both entry points of the export — the clocking report screen and the `[Export CSV (HR)]` control in the SCR-02 clocking-history card header (UC-003 A4, UC-002 A4) — and the second does not change the view: the same `IMonthReport.exportCsv(month)` on COMP-003 serves both, and the implementation mapping is unchanged.

### UC-001 realization — the retried press records one row

```plantuml
@startuml
title UC-001 - Clock in / out on the candidate architecture: the retried press records one row (R003)

actor "Employee" as EMP
participant "Portal Web Surface\nCOMP-001" as UI
participant "Retry Buffer\nCOMP-001" as BUF
participant "Clocking Record\nCOMP-002" as DAY
participant "Audit Trail\nCOMP-006" as AUD
database "Portal Data Store\nCOMP-008" as DB
participant "Access Guard\nCOMP-007" as GUARD

EMP -> UI : opens the main screen
UI -> GUARD : ISessionIdentity
GUARD --> UI : sAMAccountName + HR-group membership (CON-008, CON-011)
UI -> DAY : IClockDay - today's status for this employee
DAY -> DB : read the day's clocking row
DB --> DAY : none, or the open clock-in
DAY --> UI : no clocking / open pair / pair complete (CON-006)
UI --> EMP : button Clock In, Clock Out, or the recorded pair

== the press, and the network that is not there ==
EMP -> UI : presses the button
UI -> UI : generate one pressId for this press
UI -> DAY : IClockDay - submit the press with pressId

alt the request reaches the portal
  DAY -> DB : insert keyed by (employee, workDate, pressId)
  DB --> DAY : inserted, first time seen
  DAY --> UI : confirmation + new state
  UI --> EMP : confirmation
else the request cannot reach the portal - offline retry, up to 5 minutes
  UI -> BUF : hold the press (pressId, no server timestamp)
  UI --> EMP : the press is held, not yet recorded
  loop until delivered or 5 minutes elapsed
    BUF -> DAY : IClockDay - replay the same pressId
  end
  alt replayed within 5 minutes
    DAY -> DB : insert keyed by the same pressId
    DB --> DAY : key already present - no second row (R003 avoided)
    DAY --> UI : confirmation for the original press
    UI --> EMP : confirmation
  else past 5 minutes
    BUF -> BUF : discard the held press
    UI --> EMP : the press is not recorded; HR resolves it (UC-004)
  end
end

note right of DB
  The uniqueness of (adUserId, workDate, pressId) is an index
  in the store, not a check in the caller: a second request
  for the same press is rejected by the store even when two
  requests are in flight at once.
  The time recorded is the server's UTC time at the first
  accepted request - never a time the browser supplies.
  CON-010: a row is never updated in place, never deleted.
end note

note right of AUD
  An HR correction (UC-004) appends a new clocking row and its
  audit row in the same transaction through IAuditedWrite;
  the original row stands.
end note
@enduml
```

### UC-010 realization — the live LDAP read inside the page-load budget

```plantuml
@startuml
title UC-010 - Search the employee directory: the live LDAP read path fixed against NFR-002 (R001, R006)

actor "Employee" as EMP
participant "Portal Web Surface\nCOMP-001" as UI
participant "Directory and Person Identity\nCOMP-005\nIPersonLookup" as DIR
participant "Directory and Person Identity\nCOMP-005\nICategoryLink" as CAT
database "Portal Data Store\nCOMP-008" as DB
participant "Active Directory\nLDAP, read-only" as AD

EMP -> UI : search by name, department or office
UI -> DIR : IPersonLookup.search(term, department, office, category)
DIR -> AD : one LDAP query, server-side filter, paged\nprojected to the six identity attributes only
AD --> DIR : matching entries (may be partial: R001)

alt Active Directory does not answer
  DIR --> UI : directory unavailable
  UI --> EMP : cannot read the directory now\nno local copy exists to fall back on (CON-002)
else Active Directory answers
  DIR -> CAT : ICategoryLink.forUserIds(matched ids)
  CAT -> DB : select the category links for that id set
  DB --> CAT : id -> category, or nothing
  CAT --> DIR : category per user id, blank when absent (CON-009)
  DIR --> UI : entry per person: six AD fields + category
  UI --> EMP : the entries
end

note right of AD
  Read-only. No write-back, no local copy, no cache of the
  result (CON-002). The projection asks for exactly the six
  fields the screen shows - name, job title, department,
  office, email, extension - so the query stays inside the
  page-load budget of NFR-002.
end note

note right of DIR
  R006: the budget is the page load end to end, under 3 s,
  including the clocking page script. The read path has one
  hop to AD, one query per search, a paged result and no
  per-entry lookup. Attribute completeness is R001 - an
  empty attribute is an AD data question, never a reason to
  keep a copy (CON-002).
end note

note right of DB
  The local table holds the AD user id and the category,
  two columns and nothing else (CON-016). The category
  narrows the result set; it never decides access (CON-014).
end note
@enduml
```

## Logical View
Nine elements — five domain subsystems, two platform mechanisms, one delivery surface (with the browser-held retry buffer) — plus the two external systems the portal reads and never deploys. Each subsystem encapsulates one decision likely to change and every boundary between them is an interface: a caller depends on the interface and never on the implementation.

### The decomposition and the use case each subsystem rests on

The Use-Case Model assesses volatility per use case; three carry **Volatility: High** — UC-001, UC-003 and UC-010 — and the architecture is decomposed on exactly those three. Each subsystem below names the use case it rests on and that use case's volatility as the Use-Case Model records it. The subsystems that rest on no High use case rest instead on a declared constraint that fixes them, and the name of that constraint is given.

| Subsystem | Use case it rests on | Volatility of that UC | The decision it encapsulates | Interface it offers |
|---|---|---|---|---|
| COMP-002 Clocking Record | UC-001 | **High** | The shape of a clocking day and the semantics of a retried press (R003, R002) | `IClockDay` — status, press, correction, own month |
| COMP-003 Clocking Report | UC-003 | **High** | The eight-column export contract, the Europe/Madrid month boundary, empty-not-zero (R004) | `IMonthReport` — month view, CSV export |
| COMP-005 Directory and Person Identity | UC-010 | **High** | The live read-only LDAP boundary and the AD user id → category link (R001, R006, CON-002, CON-016) | `IPersonLookup` (search, detail, resolve names), `ICategoryLink` (assign, clear, resolve) |
| COMP-004 News Publishing | UC-005 – UC-009 | Low | The news lifecycle and the featured flag — fixed by CON-012 (no delete) and CON-013 (at most one featured) | `INewsFeed` (read), `INewsEditorial` (publish, edit, unpublish, feature) |
| COMP-006 Audit Trail | — (NFR-001, CON-010) | — | How an audited write is made: one way in, co-written in the caller's transaction (R005) | `IAuditedWrite` |
| COMP-007 Access Guard | — (CON-003, CON-011) | — | Who the caller is and which of the two authorization levels they hold | `ISessionIdentity` |
| COMP-008 Portal Data Store | — (NFR-004) | — | The persistence mechanism and the invariants it holds | `IPortalStore` |
| COMP-009 Corporate Clock | — (CON-004) | — | The timezone boundary between storage and display | `ICorporateClock` |
| COMP-001 Portal Web Surface | — (NFR-002, NFR-003) | — | The rendering of the six screens and the HR actions — fixed by the mandatory design input, so a departure is a Change Request | consumer of the interfaces above |

Three subsystems rest on a **Volatility: High** use case and carry the technical risks: COMP-002 on UC-001 (R003, R002), COMP-003 on UC-003 (R004), COMP-005 on UC-010 (R001, R006). The remaining elements rest on a declared constraint rather than on a volatile use case; each names it in the table and in the diagram note.

```plantuml
@startuml
skinparam componentStyle rectangle
hide empty members

title Cuba Corp Portal - Logical view, Elaboration baseline: nine elements, every boundary an interface, each subsystem named on the use case it rests on

package "Web surface - the visual layer fixed by docs/inputs/employee-portal-design.html" {
  component "Portal Web Surface\nRazor Pages, no SPA\nholds CLS-001 .. CLS-011" as COMP001 <<COMP-001>>
  component "Retry Buffer\nbrowser-held, 5-minute window" as RETRY <<COMP-001>>
}

package "Subsystems - one per area of change" {
  component "Clocking Record\nrests on UC-001 - Volatility High" as COMP002 <<COMP-002>>
  component "Clocking Report\nrests on UC-003 - Volatility High" as COMP003 <<COMP-003>>
  component "News Publishing\nrests on UC-005..UC-009 - Volatility Low" as COMP004 <<COMP-004>>
  component "Directory and Person Identity\nrests on UC-010 - Volatility High" as COMP005 <<COMP-005>>
  component "Audit Trail\nrests on NFR-001, CON-010" as COMP006 <<COMP-006>>
  component "Access Guard\nrests on CON-003, CON-011" as COMP007 <<COMP-007>>
}

package "Platform mechanisms" {
  component "Portal Data Store\nPostgreSQL 18, NFR-004" as COMP008 <<COMP-008>>
  component "Corporate Clock\nUTC stored, Europe/Madrid shown, CON-004" as COMP009 <<COMP-009>>
}

package "External - operated by Infrastructure, never deployed by this project" {
  component "Active Directory\nLDAP, read-only" as AD <<external>>
  component "Keycloak\nOIDC provider" as KC <<external>>
}

() "IClockDay\nstatus, press, correction, own month" as I1
() "IMonthReport\nmonth view, CSV export" as I2
() "INewsFeed\nread, filter, featured" as I3
() "INewsEditorial\npublish, edit, unpublish, feature" as I4
() "IPersonLookup\nsearch, detail, resolve names" as I5
() "ICategoryLink\nassign, clear, resolve" as I6
() "IAuditedWrite\nappend in the caller's transaction" as I7
() "ISessionIdentity\nuser, sAMAccountName, HR level" as I8
() "IPortalStore\ntransactional persistence" as I9
() "ICorporateClock\nUTC now, month boundary" as I10

COMP001 ..> I1
COMP001 ..> I2
COMP001 ..> I3
COMP001 ..> I4
COMP001 ..> I5
COMP001 ..> I6
COMP001 ..> I8
RETRY ..> I1 : replays the same pressId

COMP002 -up- I1
COMP003 -up- I2
COMP004 -up- I3
COMP004 -up- I4
COMP005 -up- I5
COMP005 -up- I6
COMP006 -up- I7
COMP007 -up- I8
COMP008 -up- I9
COMP009 -up- I10

COMP002 ..> I9
COMP002 ..> I10
COMP002 ..> I5
COMP002 ..> I7 : the correction appends its audit row in the same transaction
COMP003 ..> I9
COMP003 ..> I10
COMP003 ..> I5
COMP004 ..> I9
COMP004 ..> I7
COMP004 ..> I10
COMP005 ..> I9
COMP005 ..> I7
COMP006 ..> I9
COMP007 ..> I5
COMP007 ..> KC : OIDC sign-in
COMP005 ..> AD : LDAP read-only

note right of COMP002
  VOLATILITY HIGH - UC-001.
  The retry semantics of the press and the shape of a
  clocking day are the decision this subsystem encapsulates
  (R003, R002). CON-006 one pair per calendar date;
  CON-010 the row is never rewritten, never deleted.
end note

note right of COMP003
  VOLATILITY HIGH - UC-003.
  The eight-column FR-005 contract, the Europe/Madrid month
  boundary and empty-not-zero are the decision this subsystem
  encapsulates (R004). It serves the HR month view and the
  CSV export from the same read, whichever control on the
  web surface invokes it.
end note

note right of COMP005
  VOLATILITY HIGH - UC-010.
  The live read-only LDAP boundary and the AD user id to
  category link are the decision this subsystem encapsulates
  (R001, R006). CON-002 no local copy, no cache.
  CON-016 two columns and nothing else.
end note

note right of COMP004
  VOLATILITY LOW - UC-005..UC-009.
  The boundary rests on two declared constraints, not on a
  volatile use case: CON-012 no delete, CON-013 at most one
  featured item. One owner for the news lifecycle, so no
  clocking or directory change can reach it.
end note

note right of COMP006
  VOLATILITY - none. Encapsulates the one way an audited write
  can happen, so no path of NFR-001 bypasses the audit row (R005).
end note

note bottom of COMP008
  Holds the invariants that survive a race: the unique key on
  (adUserId, workDate, pressId) for a replayed press; two partial
  unique indexes over the employee-recorded rows (source = Employee)
  - at most one open row and at most one completed row per employee
  per calendar date (CON-006); and the partial unique index allowing
  at most one featured news row (CON-013).
  HR-appended rows are unbounded by design (CON-010): a correction
  APPENDS a row for the same day, so the day-pair key is scoped to
  the employee-recorded rows and never to the HR-appended ones.
end note
@enduml
```

### Subsystem contracts

The interfaces are the compile-time seams the projects of the Implementation View are built on.

| Interface | Offered by | Operations the architecture fixes | Depends on |
|---|---|---|---|
| `IClockDay` | COMP-002 | `status(employee, date)`; `press(employee, pressId)` — idempotent by pressId; `correct(day, times, reason)` — appends, never updates, and appends its audit row in the same transaction; `ownMonth(employee, month)` — the employee's own month, keyed by the session identity | `IPersonLookup` (names), `IAuditedWrite` (the correction), `IPortalStore`, `ICorporateClock` |
| `IMonthReport` | COMP-003 | `month(month)` — one line per employee per day that has a clocking; `exportCsv(month)` — the eight columns in the FR-005 order | `IPersonLookup` (FullName), `ICategoryLink` (the category column), `IPortalStore`, `ICorporateClock` |
| `INewsFeed` | COMP-004 | `list(category)` — published only, newest first; `featured()` — zero or one item; `read(id)` | `IPortalStore`, `ICorporateClock` |
| `INewsEditorial` | COMP-004 | `publish(item, featured)`; `edit(id, item, featured)`; `unpublish(id)`; `setFeatured(id, flag)` — each in one transaction with its audit row | `IAuditedWrite`, `IPortalStore`, `ICorporateClock` |
| `IPersonLookup` | COMP-005 | `search(term, department, office, category)` — one live LDAP query, projected, paged; `detail(adUserId)`; `resolveNames(adUserIds)` — for the export, one query | Active Directory over LDAP |
| `ICategoryLink` | COMP-005 | `forUserIds(adUserIds)` — the category per id, blank when absent; `assign(adUserId, category)`; `clear(adUserId)` — each in one transaction with its audit row | `IPortalStore`, `IAuditedWrite` |
| `IAuditedWrite` | COMP-006 | `append(entry)` — the only way an audit row is written; it runs in the caller's open transaction so both rows commit or neither does | `IPortalStore` |
| `ISessionIdentity` | COMP-007 | `current()` — the authenticated user, the `sAMAccountName` and the HR-group membership; never read from a request parameter | `IPersonLookup`, Keycloak OIDC |
| `IPortalStore` | COMP-008 | one transactional handle over the four stored records; holds the unique keys and the partial unique index | — (Npgsql, PostgreSQL 18) |
| `ICorporateClock` | COMP-009 | `utcNow()`; `monthBoundary(month)` — 00:00 first day to 23:59:59 last day, Europe/Madrid | — |

Two interfaces belong to one subsystem rather than straddling a boundary — `IPersonLookup` and `ICategoryLink` are both offered by COMP-005 — because both answer one question: what the portal knows about a person. Splitting the live LDAP read from the category link would put the CON-016 link on the other side of a boundary from the AD user id it is keyed on.

Clocking Record and Clocking Report are kept apart even though both read the clocking table, because they encapsulate different decisions: one writes the day under the immutability rule of CON-010, the other reads a month under the column contract HR owns (FR-005). No subsystem holds a reference to another's implementation: every dependency in the diagram runs to an interface.

**Two entry points into the FR-005 export, one export.** UC-003 is entered from the clocking report screen and — for a member of the HR AD group — from the `[Export CSV (HR)]` control in the header of the clocking-history card on the main clocking screen (UC-002 alternative path A4; the control is mandated by `docs/inputs/employee-portal-design.html`). Both call `IMonthReport.exportCsv(month)` on COMP-003 for the month the control names: one implementation, one contract, no boundary change. COMP-002's `ownMonth` read is untouched — the card's own table stays the employee's current month only, and the export control is not served by COMP-002.

The boundary classes `CLS-001`–`CLS-011` and the controllers `CLS-012`–`CLS-018` that the Design Model declares live in COMP-001; each controller resolves state and delegates every rule to the subsystem named above. No rule is re-implemented in the web surface.

## Process View

No background task, no timer, no queue, no message broker exists in this architecture. The only deferred behaviour is the browser-held clocking retry of up to 5 minutes (UC-001 A1); nothing runs after a response. What the Process view therefore fixes is the transaction boundaries under concurrency.

```plantuml
@startuml
title Process view - concurrent presses, one audited-write transaction, store-level invariants

start
partition "Thread of control 1 - a clocking press accepted" {
  :request arrives with (employee, pressId);
  :open one database transaction;
  :unique index on (employee, calendar date, pressId);
  if (a row already holds that key?) then (yes)
    :no insert; return the stored row - idempotent replay (R003);
    :commit nothing;
  else (no)
    if (an employee-recorded pair for that date is already complete?) then (yes)
      :refuse the press - CON-006;
    else (no)
      :insert the clocking row with the server UTC time;
      :commit;
    endif
  endif
  note right
    The day-shape check of CON-006 reads the employee-recorded
    rows only (source = Employee). An HR-appended row of thread 2
    is unbounded by design and never makes a day look complete to
    this check: two partial unique indexes - one open, one
    completed - hold the employee rows, and the effective row of
    a day is the greatest append order (CON-010).
  end note
}

partition "Thread of control 2 - an HR correction or insertion (UC-004)" {
  :request arrives for an existing day;
  :open one database transaction;
  :insert a NEW clocking row carrying the reason and who\nnever an update of the original (CON-010);
  :insert the audit row in the SAME transaction\nwho, when, previous value, reason (NFR-001, R005);
  if (both rows written?) then (yes)
    :commit;
  else (no)
    :rollback - no audited write can land without its audit row;
  endif
}

partition "Thread of control 3 - two requests in flight at once" {
  :both open a transaction;
  :both attempt the insert;
  :the unique index serialises them;
  :one commits, the other takes the already-present branch;
  note right
    The invariant is held by the store, so the outcome
    does not depend on which thread wins the race.
    No in-process lock, no singleton, no scheduled job.
  end note
}

partition "Thread of control 4 - featuring a news item (CON-013)" {
  :request sets the featured flag on item X;
  :open one database transaction;
  :partial unique index allowing at most one featured row;
  :unset the featured flag of the previously featured item;
  :set it on X;
  :insert the audit row;
  :commit;
  note right
    No background task, no timer, no queue exists anywhere in
    the architecture. The only deferred behaviour is the browser-held
    clocking retry of up to 5 minutes (UC-001 A1); nothing else runs
    after a response. Availability is Monday-Friday 07:00-19:00
    (NFR-003) on one application instance on the estate - no second
    node and no failover role is declared.
  end note
}

stop
@enduml
```

| Thread of control | Trigger | Transaction | Concurrency outcome |
|---|---|---|---|
| Clocking press | UC-001, a button press | One insert keyed by (employee, date, pressId) | A replay returns the stored row; a second press on a day whose employee-recorded pair is complete is refused |
| HR correction or insertion | UC-004 | One transaction writing the new clocking row and its audit row | Neither lands without the other; the row appends and never updates the original (CON-010) |
| Two presses in flight | A retried press overlapping its original | The store serialises them on the key | One row, whichever thread wins |
| Feature a news item | UC-009 | One transaction unsetting the previous flag, setting the new one and writing the audit row | At most one featured row, at every instant |

**The day-pair key is scoped to the employee-recorded rows.** The CON-006 shape of a day is held by two partial unique indexes over `source = 'Employee'` — at most one open and at most one completed employee row per (adUserId, workDate). HR-appended rows are unbounded by design, because CON-010 requires a correction to append a second row for a day that already holds one; the effective row of a day is the greatest append order. A plain unique key on (adUserId, workDate) would make the correction impossible and is not what this architecture holds.


## Deployment View
```plantuml
@startuml
skinparam componentStyle rectangle

title Cuba Corp Portal - Deployment view: one application node, one database node, all inside the corporate network

node "Corporate network (CON-007) - the portal is reachable only from here" {
  node "Employee workstation\nChrome / Edge (CON-015)" as WS {
    artifact "Portal pages\nRazor Pages, no SPA" as PAGE
  }

  node "Internal Windows Server estate - operated by Infrastructure (STK-004)" as ESTATE {
    node "Windows Server\napplication host (CON-005)" as APPSRV {
      component "Cuba Corp Portal\nnet10.0 (CON-005)" as APP
    }
    node "Windows Server\nsame estate (NFR-004)" as DBSRV {
      database "PostgreSQL 18\nmajor pinned, patch floats" as DB
    }
  }
}

node "External systems - outside this project's deployment (CON-003, CON-002)" as EXT {
  node "Keycloak\nOIDC provider, operated by Infrastructure" as KC
  node "Active Directory\nLDAP, operated by Infrastructure" as AD
}

WS --> APPSRV : HTTPS over the corporate network
APP --> DB : Npgsql 11.0.0, loopback inside the estate
APP --> KC : OIDC sign-in (authorization code)
APP --> AD : LDAPS read-only, no write-back

note bottom of KC
  Not deployed, not configured, not hosted by this project:
  the OIDC client is already registered and its credentials
  are with the development team (CON-003).
end note

note bottom of DB
  Installed by Infrastructure on the estate they already run.
  No separate database host, no cluster, no replica is declared.
end note

note bottom of WS
  No service worker, no PWA, no installable app, no client
  cache of the directory or the news. The only thing the
  browser holds is a failed clocking press, for 5 minutes.
end note
@enduml
```

| Node | What runs on it | Operated by | Constraint |
|---|---|---|---|
| Employee workstation | Chrome or Edge; the portal pages plus the retry buffer | The employee | CON-015; the browser holds nothing but a failed clocking press |
| Application host | The single .NET application | Infrastructure (STK-004) | CON-005; the estate they already run |
| Database node | PostgreSQL 18, installed by Infrastructure on the same estate | Infrastructure (STK-004) | NFR-004; major pinned, patch floats |
| Keycloak | The existing OIDC provider, federated to AD | Infrastructure — not this project | CON-003; no Keycloak component is deployed or configured here |
| Active Directory | LDAP, read-only for the portal | Infrastructure — not this project | CON-002; the portal never writes to it |

**The CI runner is not one of these nodes.** The `build` job runs on `windows-latest` (the build host of §Implementation View, CON-005: the portal runs on the Windows Server estate); the `test` job runs on `ubuntu-latest` with a `postgres:18` service container so the integration measures execute against a real PostgreSQL 18 (Issue #19, Issue #10). A GitHub Actions service container runs on a Linux runner only; the runner is build infrastructure, not a deployment node, and neither node above changes for it. CON-005 fixes where the portal runs; it does not fix the CI runner's operating system.

The three offices are network locations on the corporate network, not deployment nodes: no per-office instance, no replication between offices (CON-004 — one timezone, no normalization to design). No Deployment Model artifact is produced: the Development Case §5.2 trigger (`Elaboration phase + distributed / multi-node topology, or non-trivial multi-environment`) is recorded as not fired, and this section is the whole deployment view.

## Implementation View
One source area per subsystem, each holding its own namespace and the interface it offers, so every dependency between subsystems — and every dependency of the web surface — crosses a named interface (`INT-001` – `INT-010`) and never a concrete class. The product is two projects: `src/CubaCorpPortal/` (COMP-001 Portal Web Surface) and `src/CubaCorpPortal.Platform/` (COMP-002 – COMP-009, one namespace each). The six-project `ProjectReference` split — `CubaCorpPortal`, `CubaCorpPortal.Clocking`, `CubaCorpPortal.News`, `CubaCorpPortal.Directory`, `CubaCorpPortal.Audit`, `CubaCorpPortal.Platform` — is the target layout, pending a change request on the CI solution-sync step (the Integrator's `.github/workflows/ci.yml`): `dotnet sln add` on the regenerated solution refuses a project whose `ProjectReference` chain names a project the solution already holds (CI run 51996279817). When it lands no interface and no call site changes. The solution file is not a committed manifest: `.github/workflows/ci.yml` regenerates `CubaCorpPortal.sln` at every run from every `*.csproj` under `src/` and `tests/`. The solution name, the CI and the branch conventions belong to the Integrator and the Configuration Manager (`docs/CONTRIBUTING.md`, `docs/BRANCHING_STRATEGY.md`); this view names the layout only.

```plantuml
@startuml
skinparam componentStyle rectangle

title Implementation view - subsystem to source-area mapping: the boundary held by a namespace and an interface in each source area

package "src/CubaCorpPortal/ - COMP-001 Portal Web Surface" {
  component "CubaCorpPortal/\nPages CLS-001..011, Controllers CLS-012..018,\nAuthentication, Program.cs, wwwroot" as WEB
}

package "src/CubaCorpPortal.Platform/ - COMP-002 .. COMP-009\none namespace and one interface each, compiled into the host" {
  component "Clocking/\nCOMP-002 IClockDay, COMP-003 IMonthReport" as CLK
  component "News/\nCOMP-004 INewsFeed, INewsEditorial" as NEWS
  component "Directory/\nCOMP-005 IPersonLookup, ICategoryLink" as DIR
  component "Audit/\nCOMP-006 IAuditedWrite" as AUD
  component "Store/, Time/, Identity/, Domain/\nCOMP-008 IPortalStore, COMP-009 ICorporateClock,\nCOMP-007 ISessionIdentity" as PLAT
  component "Migrations/V001__baseline.sql\nTBL-001 .. TBL-004, embedded resource" as MIG
}

package "tests/CubaCorpPortal.Tests/" {
  component "one test class per source area\nplus the PostgreSQL 18 integration cases" as TEST
}

WEB --> CLK
WEB --> NEWS
WEB --> DIR
WEB --> PLAT
CLK --> AUD
CLK --> PLAT
NEWS --> AUD
NEWS --> PLAT
DIR --> AUD
DIR --> PLAT
AUD --> PLAT
PLAT --> MIG : schema applied once by Infrastructure

TEST ..> CLK : compiles the same sources
TEST ..> WEB : compiles the same sources

note bottom of PLAT
  The compile-time seam is not enforced today: CubaCorpPortal and
  CubaCorpPortal.Tests both reference Npgsql, System.DirectoryServices.Protocols
  and Microsoft.AspNetCore.Authentication.OpenIdConnect, and the test assembly
  compiles the same sources. The target six-project ProjectReference split
  changes no interface and no call site when the CI solution sync admits it.
end note

note bottom of WEB
  Every dependency of the web surface is resolved by DI against the
  interface a source area offers (INT-001 .. INT-010). No page and no
  controller holds a rule of its own or opens a connection.
end note
@enduml
```

| Subsystem | Source area | Interface it offers |
|---|---|---|
| COMP-001 Portal Web Surface | `src/CubaCorpPortal/` — `Pages/`, `Controllers/`, `Authentication/`, `Program.cs`, `wwwroot/` | consumer of `INT-001` – `INT-010` |
| COMP-002 Clocking Record | `src/CubaCorpPortal.Platform/Clocking/` | `IClockDay` |
| COMP-003 Clocking Report | `src/CubaCorpPortal.Platform/Clocking/` | `IMonthReport` |
| COMP-004 News Publishing | `src/CubaCorpPortal.Platform/News/` | `INewsFeed`, `INewsEditorial` |
| COMP-005 Directory and Person Identity | `src/CubaCorpPortal.Platform/Directory/` | `IPersonLookup`, `ICategoryLink` |
| COMP-006 Audit Trail | `src/CubaCorpPortal.Platform/Audit/` | `IAuditedWrite` |
| COMP-007 Access Guard | `src/CubaCorpPortal.Platform/Identity/` | `ISessionIdentity` |
| COMP-008 Portal Data Store | `src/CubaCorpPortal.Platform/Store/` | `IPortalStore` |
| COMP-009 Corporate Clock | `src/CubaCorpPortal.Platform/Time/` | `ICorporateClock` |
| TBL-001 – TBL-004 | `src/CubaCorpPortal.Platform/Migrations/V001__baseline.sql` | embedded resource, applied once by Infrastructure |

| Item | Value | Source |
|---|---|---|
| Framework | `net10.0` | Enterprise version policy pin, governing the `nuget` registry — anchored here, and reproduced in the Supplementary Specification's Design Constraints |
| Database | PostgreSQL 18 — major pinned, patch floats | NFR-004; version policy pin |
| Data access | `Npgsql` 11.0.0 | Resolved against the `net10.0` platform under the version policy; brings the `Microsoft.Extensions.*` abstractions, which are not added separately |
| LDAP client | `System.DirectoryServices.Protocols` 11.0.1 | Resolved for `net10.0` |
| OIDC client | `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.16 | Resolved for `net10.0` — the newest stable that supports the declared framework; 11.0.1 does not |
| Web stack | Razor Pages, no SPA | Mandatory design input `docs/inputs/employee-portal-design.html` |
| Solution manifest | `CubaCorpPortal.sln`, generated by `.github/workflows/ci.yml` at every run | Integrator owns the CI path; the name is not restated as a fixed manifest |
| Build host | `windows-latest`, `dotnet-version: 10.0.x` — the `build` job | `.github/workflows/ci.yml` (CON-005: the portal runs on the Windows Server estate) |
| Test host | `ubuntu-latest` with a `postgres:18` service container and `CUBA_PORTAL_TEST_POSTGRES` exported — the `test` job | `.github/workflows/ci.yml` (Issue #19, Issue #10). A GitHub Actions service container runs on a Linux runner only; the two deployed nodes of the Deployment View are unchanged — a CI runner is not a deployment node and CON-005 concerns where the portal runs |

**The interface boundary is what the gate verifies, and it holds.** Every dependency the merged code creates between subsystems runs to an interface: the page models and controllers resolve `IClockDay`, `IMonthReport`, `INewsFeed`, `INewsEditorial`, `IPersonLookup`, `ICategoryLink` and `ISessionIdentity` by DI; `ClockingService` reaches `IClockingDayStore`, `IAuditedWrite`, `IPortalStore` and `ICorporateClock`; `MonthReportService` reaches `IClockingDayStore`, `ICategoryLink`, `IPersonLookup` and `ICorporateClock`; `NewsEditorialService` and `CategoryLinkStore` reach their store through `IAuditedWrite` and `IPortalStore`; the repositories touch SQL only through `IPortalSession`. No page and no controller opens a connection, reaches Active Directory or writes an audit row by another path. What the single-project packaging does not give is a compile-time seam: `Npgsql` and the LDAP client are referenced by more than one assembly — the rule of `docs/CONTRIBUTING.md` §4 that `Npgsql` is referenced only by `CubaCorpPortal.Platform` is not enforced until the six projects exist.

No coding convention is invented in this document: the conventions that the architecture fixes are the ones `docs/CONTRIBUTING.md` §4 already carries (UTC storage with Europe/Madrid display, the closed worker-category list, the read-only AD fields, `sAMAccountName` as EmployeeId); the rest comes from `.editorconfig`, owned by the Integrator.

### The committed solution file

The repository carries a `CubaCorpPortal.sln` file listing the two projects that exist today. It is inert: the CI deletes and regenerates it from every `*.csproj` under `src/` and `tests/` at every run (`rm -f CubaCorpPortal.sln CubaCorpPortal.slnx`, then `dotnet new sln -n CubaCorpPortal`). No project has to be registered in the committed file, and a stale copy cannot fail the build — the solution `dotnet restore` and `dotnet build` run against is the one regenerated in the same run.

## Data View
Everything the portal stores. A person contributes two columns and nothing else (CON-016); the directory fields have no table because they have no local home (CON-002).

```plantuml
@startuml
title Data view - everything the portal stores, and nothing else about a person

hide empty members
skinparam classAttributeIconSize 0

package "Clocking" {
  class "ClockingRecord" as CLK <<table>> {
    + clockingId : uuid
    + adUserId : string <<sAMAccountName, CON-008>>
    + workDate : date <<Europe/Madrid calendar date, CON-006>>
    + pressId : uuid <<idempotency key, unique with adUserId+workDate>>
    + clockInUtc : timestamptz
    + clockOutUtc : timestamptz <<null while the pair is open>>
    + source : enum <<Employee | HrCorrection | HrInsertion>>
    + recordedBy : string
    + recordedAtUtc : timestamptz
  }
}

package "Audit - NFR-001, read directly from the database, no screen" {
  class "AuditRecord" as AUD <<table>> {
    + auditId : uuid
    + auditedType : enum <<News | Clocking | Category>>
    + auditedId : uuid
    + action : enum <<Publish | Edit | Unpublish | Feature | Correct | Insert | CategorySet | CategoryCleared>>
    + actorAdUserId : string
    + occurredAtUtc : timestamptz
    + previousValue : text <<clocking correction only>>
    + reason : text <<clocking correction only, free text>>
  }
}

package "News" {
  class "NewsItem" as NEWS <<table>> {
    + newsItemId : uuid
    + title : text
    + body : text
    + publishedOn : date
    + category : enum <<General | HR | IT | Events, FR-011>>
    + state : enum <<Published | Unpublished, CON-012 no delete>>
    + isFeatured : boolean <<at most one row true, CON-013>>
    + authorAdUserId : string
    + publishedAtUtc : timestamptz
  }
}

package "Person identity - CON-016: two columns and nothing else" {
  class "WorkerCategoryLink" as CAT <<table>> {
    + adUserId : string <<key>>
    + category : enum <<Full-time | Part-time | Contractor | Intern, CON-001>>
  }
}

CLK --> AUD : every HR correction appends one
NEWS --> AUD : publish, edit, unpublish, feature
CAT --> AUD : assign or clear appends one
CAT ..> CLK : no relation - category never decides access (CON-014)

note right of CAT
  Two columns, nothing else (CON-016).
  No name, no email, no department is stored:
  the portal resolves those from Active Directory
  at the moment it shows them (CON-002).
  At most one row per adUserId, and it may be absent -
  no default value is invented (CON-009).
end note

note bottom of CLK
  CON-010: never updated in place, never deleted. An HR
  correction or insertion APPENDS a record; the original
  row stands. The pair belongs to one calendar date and
  never crosses midnight (CON-006).
  The missing clock-out is the absence of clockOutUtc -
  not a zero, which is why FR-005 exports it empty.
  CON-006 is held by two partial unique indexes over the
  employee-recorded rows only (source = Employee): at most
  one open and one completed employee row per (adUserId,
  workDate). A plain key on those two columns would forbid
  the HR-appended row CON-010 requires, so HR-appended rows
  are unbounded by design.
end note

note bottom of AUD
  No in-portal audit view screen exists and none is built
  (NFR-001). No retention period is mandated, so no purge
  job is designed.
end note
@enduml
```

| Invariant | Where it is held | Declared by |
|---|---|---|
| At most one employee-recorded open clocking row and one employee-recorded completed row per employee per calendar date | Two partial unique indexes over the employee-recorded rows only (`source = 'Employee'`): `ux_clocking_day_open` and `ux_clocking_day_complete` on (adUserId, workDate). HR-appended rows are unbounded by design — CON-010 requires a correction to append a second row for the same day; the effective row of a day is the greatest append order | CON-006, CON-010 |
| A replayed press records no second row | Unique key on (adUserId, workDate, pressId) | FR-007, UC-001 A1, R003 |
| A clocking row is never updated in place, never deleted | No update and no delete path exists; corrections append (`source`) | CON-010 |
| At most one news item is featured | Partial unique index over `isFeatured` | CON-013 |
| A news item is never deleted | `state` is the only lifecycle field; no delete path exists | CON-012 |
| A worker has at most one category, possibly none | `adUserId` is the key; no row is a valid state | CON-009 |
| The portal stores nothing else about a person | `WorkerCategoryLink` has exactly two columns | CON-016 |

The attribute names above are provisional, chosen to make the constraints readable; the final names, column types and the pair-versus-rows representation of a clocking day are the Design Model's and the Data Model's. What is architectural here is the set of invariants and the fact that each is held by the store — the mechanism for each is in §Design Mechanisms.
## Size and Performance
NFR-002 sets two thresholds, measured end-to-end as the employee experiences them on the corporate network, including the clocking page's script. The architecture answers each with a specific path.

| Threshold | The path that meets it | What the architecture forbids |
|---|---|---|
| Page load under 3 s | One LDAP query per directory search, server-side filter, projected to the six attributes the screen shows, paged result; categories for the matched ids fetched in one store query; no per-entry lookup | A local copy or a TTL cache of the directory (CON-002 forbids it and it would not answer R001) |
| Clock in / out under 1 s | One status read and one insert within one transaction; no second hop to Active Directory on the press path | A lookup of the employee's AD attributes to record a clocking — the session already carries the `sAMAccountName` (CON-008) |

No throughput, concurrency or resource-usage figure is declared and none is invented here: the declared population is 200 employees in 3 offices, and no scaling requirement beyond that is stated. The read path above is what R006 is measured against; the measurement is the Tester's, per the Risk List.

## Quality
| Quality attribute | Tactic in this architecture | Declared source |
|---|---|---|
| Performance | One query per directory search, projected and paged; the clocking pair read and written in one transaction with no AD hop on the press path | NFR-002, R006 |
| Reliability — integrity | Every invariant that a race could break is a store constraint, not a caller check | CON-006, CON-010, CON-013, R003 |
| Reliability — availability | One application node and one database node on the estate Infrastructure already runs; the commitment is Monday–Friday 07:00–19:00, and no failover role is declared because 24/7 is not required | NFR-003, CON-005 |
| Auditability | One audited-write mechanism, co-written in the transaction of the write it audits; no code path to the store bypasses it | NFR-001, R005 |
| Security — identity | OIDC delegated to the existing Keycloak; the portal holds a session and a client credential, never a password | CON-003 |
| Security — authorization | Two levels read from AD group membership at sign-in; no permission store, no role model | CON-011 |
| Maintainability — evolvability | One subsystem per area of change, each behind an interface; the export contract, the retry semantics and the AD boundary each change in one place | CON-002, CON-016, FR-005 |
| Operability | One application, one database, no broker, no scheduler, no distributed topology to operate | CON-005, NFR-004 |

### Risk-driven validation plan

No Architectural Proof-of-Concept artifact is produced: the Development Case §5.2 optional trigger (`Elaboration phase + at least one technical risk requiring empirical validation`) does not fire — the oracle reports no optional artifact triggered for this iteration — so no prototype branch and no candidate branch is opened and no prototype code is written. Each technical risk nevertheless carries a recorded retirement disposition (`record_poc_decision`), so the Implementer reads a decision rather than silence: for the five mechanism risks the cause sits in one named element and the baseline fixes the mechanism that removes it, and for R008 no element of this document removes its cause. The measure that confirms a disposition is the Tester's. No risk is retired by this document.

The Risk List owns the score and the strategy of every risk. Of the risks it scores, six are technical — R003, R005, R006, R004, R001 and R009 — and one, R008, is a schedule exposure: the five architecture measures have not been taken because the running product serves no declared function (`Implementation Model#F3`, `#F4`) and the store and entry points carry no test (`Implementation Model#F2`). R008's avoidance is not this architecture's — it is the rework of PR #1 (Issue #6), the idempotent solution sync (Issue #2) and the PostgreSQL 18 service in the CI test job (Issue #10), then the measures below. R009 is the CI-side half of that gate: no interface of this document changes for it, and it precedes the confrontation order because R003, R005 and R004 are measured by the integration cases that cannot execute until the service exists.

```plantuml
@startuml
title Architectural risk retirement disposition - DC 5.2 Architectural Proof-of-Concept trigger NOT FIRED

hide empty members
skinparam classAttributeIconSize 0

package "Disposition recorded per technical risk - mode analysis-only, no prototype branch" {
  class "R003 - exposure 15, High\nretirement mode: analysis-only" as R003 <<risk>> {
    element = COMP-002, COMP-008
    mechanism = IClockDay.press keyed on (adUserId, workDate, pressId)
    measure = Tester - a replayed press records one row (UC-001 A1)
  }
  class "R009 - exposure 9, Significant\nretirement mode: analysis-only" as R009 <<risk>> {
    element = COMP-008 - no interface of this document changes for it
    mechanism = the Integrator CI test job provisions the
                PostgreSQL 18 service and exports the test
                database variable (Issue #10)
    measure = Tester - the integration cases run instead of
              reporting Skipped
  }
  class "R006 - exposure 9, Significant\nretirement mode: analysis-only" as R006 <<risk>> {
    element = COMP-005, COMP-001
    mechanism = one projected, paged LDAP query per search; no local copy, no cache
    measure = Tester - directory page load measured end to end against NFR-002
  }
  class "R001 - exposure 9, Significant\nretirement mode: analysis-only" as R001 <<risk>> {
    element = COMP-005
    mechanism = one live LDAP read; an attribute AD holds empty is shown empty
    measure = Tester - the live read exercised across the three offices
  }
  class "R004 - exposure 9, Significant\nretirement mode: analysis-only" as R004 <<risk>> {
    element = COMP-003, COMP-009
    mechanism = IMonthReport - the eight-column contract, monthBoundary, empty-not-zero
    measure = Tester - the month-boundary and empty-not-zero tests
  }
  class "R005 - exposure 10, Significant\nretirement mode: analysis-only" as R005 <<risk>> {
    element = COMP-006, COMP-008
    mechanism = IAuditedWrite.append co-written in the caller's transaction
    measure = Tester - each of the five audited writes yields its audit row
  }
}

package "Not a mechanism disposition - the Risk List holds its score and strategy" {
  class "R008 - score held by the Risk List\ntreatment is not the architecture's" as R008 <<risk>> {
    element = none - a schedule exposure, no store constraint answers it
    mechanism = none - the architecture fixes no mechanism for it
    treatment = rework of PR #1 (Issue #6) and the idempotent
                solution sync (Issue #2), then the five measures
  }
}

R008 --> R009 : the CI service the rework needs
R009 --> R003 : gates the three store-held measures
R003 --> R006 : measured second - the directory read path
R006 --> R001 : same live LDAP read path (COMP-005)
R001 --> R004 : measured next - the export contract
R004 --> R005 : measured last - the audited-write path

note bottom
  No Architectural Proof-of-Concept artifact, no prototype branch and no
  candidate branch: the Development Case 5.2 trigger is recorded NOT FIRED.
  Each of the six technical risks carries a recorded retirement
  disposition (mode analysis-only): its cause sits in one named element or
  in one named stage, and the measure that closes it belongs to a named
  role and stage. The confrontation order in which the measures run is the
  Risk List's and is stated in the Use-Case View: R003, then R006 and R001,
  then R004, then R005.
  The Risk List owns the score and the strategy of every risk; none is
  retired here.
end note
@enduml
```

| Risk | Element it bears on | Retirement mode | Mechanism the baseline fixes | Acceptance criterion — the stage that closes it |
|---|---|---|---|---|
| R003 (High, P3 × I5 = 15) | COMP-002, COMP-008 | analysis-only | `IClockDay.press(employee, pressId)` against a unique key on (adUserId, workDate, pressId) in the store; the recorded time is the server's UTC at the first accepted request | A press replayed inside the 5-minute window records exactly one row; a press on a complete day is refused — Tester, UC-001 A1 |
| R009 (Significant, P3 × I3 = 9) | COMP-008 — no interface of this document changes for it | analysis-only | None in this document: the cause is the pipeline, removed at the Integrator's stage — a PostgreSQL 18 service in the CI test job and `CUBA_PORTAL_TEST_POSTGRES` exported (Issue #10) | The integration cases that measure R003, R005 and R004 execute in CI and report a result instead of Skipped — Integrator, then Tester |
| R006 (Significant, P3 × I3 = 9) | COMP-005, COMP-001 | analysis-only | One LDAP query per search, server-side filter, projected to the six attributes, paged; categories joined in one store query; no per-entry lookup, no cache | The directory page load, measured end to end including the clocking page script, stays under 3 s on the corporate network — Tester (NFR-002) |
| R001 (Significant, P3 × I3 = 9) | COMP-005 | analysis-only | One live LDAP read with an explicit projection of the six fields; an empty attribute is shown empty and never filled from a local copy (CON-002). Accepted under the Riskpolicy grant recorded for STK-003 | The live LDAP read exercised against the three offices returns the attributes AD actually holds — Tester, Architecture Test Execution |
| R004 (Significant, P3 × I3 = 9) | COMP-003, COMP-009 | analysis-only | `IMonthReport` carries the eight-column FR-005 contract, the Europe/Madrid `monthBoundary(month)` and the empty-not-zero rule | The export carries the eight columns in order, the Madrid boundary, empty (never zero) for a missing clock-out, Corrected = Y where HR touched the day — Tester |
| R005 (Significant, P2 × I5 = 10) | COMP-006, COMP-008 | analysis-only | `IAuditedWrite.append(entry)` the only way in, running in the caller's open transaction; a correction appends a row carrying the previous value and the reason, the original stands (CON-010) | Each of the five audited writes yields its audit row; an audit row that cannot be written rolls the write back — Tester |
| R008 (score and strategy held by the Risk List) | none — no element of this document | analysis-only; no mechanism of the architecture removes its cause | No mechanism in this document touches it. The Risk List owns its score, its strategy and the treatment it names — the rework of PR #1 (Issue #6), the idempotent solution sync (Issue #2) and the CI PostgreSQL 18 service (Issue #10), then the five measures above in the confrontation order, R003 first | Every one of the five measures above taken against a running product that serves its declared function — Tester, after the rework |

### Lifecycle Architecture Milestone readiness — architecture verdict per criterion

The six LAM criteria from the architectural side. The milestone is not achieved in this iteration and this document marks it so; the Architecture Baseline is what this iteration contributes to it.

| # | LAM criterion | Architectural verdict | Evidence |
|---|---|---|---|
| 1 | Is the vision of the product stable? | Yes, on the model | 11 declared FRs realized 1:1 by UC-001 – UC-011 (Use-Case Model); the declared exclusions carried in the Vision; no use case outside declared scope |
| 2 | Is the architecture stable? | Yes — all 4+1 views baselined | Logical View (nine elements, ten interfaces, volatility per subsystem), Process View (four threads of control), Deployment View, Implementation View, Use-Case View (three High use cases realized); six ADRs with context, alternatives and consequences; Design Mechanisms mapped |
| 3 | Does the executable prototype show the major risks are addressed? | Open — no risk is retired | No Architectural Proof-of-Concept artifact: the DC §5.2 trigger does not fire. All six technical risks the Risk List holds — R003, R005, R006, R004, R001 and R009 — and the schedule risk R008 carry a recorded retirement disposition (`record_poc_decision`, mode `analysis-only`); for the five mechanism risks the cause sits in one named element and the measure is assigned, R009's cause sits in the CI test job (Issue #10), and none of the five architecture measures has been taken. R008 is the reason: the rework of PR #1 (Issue #6) and the solution sync (Issue #2) precede the measures, and R009 gates the three store-held ones |
| 4 | Is the construction plan sufficiently detailed and backed? | Outside this document | Owned by the Iteration Plan (Project Manager); this baseline fixes the implementation order — clocking core → news → directory and category → HR correction and export |
| 5 | Do all stakeholders agree the vision is achievable? | Not assessed here | The milestone review's question; no `[SCOPE_QUESTION]` and no consequential assumption is open against the architecture |
| 6 | Is actual resource expenditure against plan acceptable? | Outside this document | Measured actuals belong to the Iteration Assessment (Project Manager) |

**Risk resolution status.** Nothing is retired by this document. The Risk List owns the score and the strategy of every risk. R003 and the four Significant mechanism risks — R005, R001, R006 and R004 — each carry a named mechanism in §Design Mechanisms and §Quality, a recorded retirement disposition (mode `analysis-only`), and a stage that closes them. R009 carries a disposition too and no mechanism of this document: its cause is the CI test job that provisions no PostgreSQL 18 service (Issue #10), and it gates the three store-held measures. R008 is named here for what it is: a schedule exposure the architecture has no element to touch — its avoidance is the rework of PR #1 (Issue #6) and the idempotent solution sync (Issue #2) — and it is the reason none of the five measures has been taken. A risk is retired when its measure is taken, and no measure has been taken in this iteration.

**What the next iteration inherits.** Two High risks are open and they are not the same work. R008 opens the iteration and is not the architecture's to treat: the OIDC client wired and the entry points the Design Model names exposed (Issue #6), and the solution sync made idempotent so the six-project layout of §Implementation View builds (Issue #2). R009 follows it in the same iteration — the PostgreSQL 18 service in the CI test job (Issue #10) — because without it the three store-held measures cannot execute. Then the baseline this document hands over, measured in the confrontation order the Risk List states and §Use-Case View carries — R003, then R006 and R001, then R004, then R005: the three High use cases realized in §Use-Case View, the ten interface contracts, the store-enforced invariants and the design mechanisms are what the Designer refines into design classes. The Designer's Design Model must fix the press key (R003), the audited-write mechanism (R005) and the export contract (R004) before any code exists; the Tester then measures R006 and exercises R001 against the three offices, R003 first.

## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| COMP-001 | NFR-002 | Derives | — |
| COMP-001 | NFR-003 | Derives | — |
| COMP-001 | — | DependsOn | COMP-002 |
| COMP-001 | — | DependsOn | COMP-003 |
| COMP-001 | — | DependsOn | COMP-004 |
| COMP-001 | — | DependsOn | COMP-005 |
| COMP-001 | — | DependsOn | COMP-006 |
| COMP-001 | — | DependsOn | COMP-007 |
| COMP-002 | UC-001 | Realizes | — |
| COMP-002 | UC-002 | Realizes | — |
| COMP-002 | UC-004 | Realizes | — |
| COMP-002 | CON-006 | Derives | — |
| COMP-002 | CON-010 | Derives | — |
| COMP-002 | — | DependsOn | COMP-005 |
| COMP-002 | — | DependsOn | COMP-006 |
| COMP-002 | — | DependsOn | COMP-008 |
| COMP-002 | — | DependsOn | COMP-009 |
| COMP-003 | UC-003 | Realizes | — |
| COMP-003 | NFR-002 | Derives | — |
| COMP-003 | CON-004 | Derives | — |
| COMP-003 | CON-008 | Derives | — |
| COMP-003 | — | DependsOn | COMP-005 |
| COMP-003 | — | DependsOn | COMP-008 |
| COMP-003 | — | DependsOn | COMP-009 |
| COMP-004 | UC-005 | Realizes | — |
| COMP-004 | UC-006 | Realizes | — |
| COMP-004 | UC-007 | Realizes | — |
| COMP-004 | UC-008 | Realizes | — |
| COMP-004 | UC-009 | Realizes | — |
| COMP-004 | CON-012 | Derives | — |
| COMP-004 | CON-013 | Derives | — |
| COMP-004 | — | DependsOn | COMP-006 |
| COMP-004 | — | DependsOn | COMP-008 |
| COMP-004 | — | DependsOn | COMP-009 |
| COMP-005 | UC-010 | Realizes | — |
| COMP-005 | UC-011 | Realizes | — |
| COMP-005 | NFR-002 | Derives | — |
| COMP-005 | CON-001 | Derives | — |
| COMP-005 | CON-002 | Derives | — |
| COMP-005 | CON-009 | Derives | — |
| COMP-005 | CON-014 | Derives | — |
| COMP-005 | CON-016 | Derives | — |
| COMP-005 | — | DependsOn | COMP-006 |
| COMP-005 | — | DependsOn | COMP-008 |
| COMP-006 | NFR-001 | Derives | — |
| COMP-006 | CON-010 | Derives | — |
| COMP-006 | — | DependsOn | COMP-008 |
| COMP-007 | CON-003 | Derives | — |
| COMP-007 | CON-011 | Derives | — |
| COMP-007 | — | DependsOn | COMP-005 |
| COMP-008 | NFR-004 | Derives | — |
| COMP-009 | CON-004 | Derives | — |

