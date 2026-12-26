## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: end of Elaboration — not yet achieved

## Design Overview
This design model refines the nine elements the Software Architecture Document baselined into 19 analysis classes and 39 design classes, states ten subsystem-boundary interface contracts with their preconditions and postconditions, and realizes all eleven declared use cases as object collaborations. Where this model and the Software Architecture Document disagree, the architecture holds and this model is defective.

The Design Model is co-authored: the Domain Model, the Use-Case Realizations, the Design Packages and Classes, the Interface Contracts and the Traceability table are the Designer's. The Boundary Classes and Navigation Map is the User Interface Designer's and is referenced here, not restated. The Persistent Data Classes section is the Database Designer's and the Capsules section the Capsule Designer's; neither is written here.

### The design decisions this model fixes

Each decision is one the architecture left to the design level — the class and interface that hold it, and the risk or constraint it confronts.

```plantuml
@startuml
title Design Overview - the decisions this Design Model fixes, the class and interface that hold each, and the risk it confronts

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Decisions the design fixes" {

  class "D1 - a clocking row is appended, never rewritten\nCON-010, CON-006" as D1 <<decision>> {
    held by = CLS-019 ClockingService, CLS-020 ClockingDay, CLS-021 ClockingRecord
    contract = INT-001 IClockDay
    no update, no delete operation exists on ClockingRecord
  }

  class "D2 - a replayed press records one row\nR003, UC-001 A1" as D2 <<decision>> {
    held by = CLS-022 PressKey, CLS-021 ClockingRecord
    contract = INT-001, INT-009 IPortalStore
    unique key (AdUserId, WorkDate, PressId); a repeat returns the stored row
    THE KEY IS MINTED BY CLS-001 IN THE BROWSER and posted with the form
  }

  class "D3 - the audited write and its audit row commit together\nNFR-001, R005" as D3 <<decision>> {
    held by = CLS-035 AuditedWriteService, CLS-034 AuditEntry
    contract = INT-007 IAuditedWrite
    the only way an audit row is written; runs in the caller's open transaction
  }

  class "D4 - the export assembles rows in the FR-005 order\nFR-005, R004, CON-004" as D4 <<decision>> {
    held by = CLS-023 MonthReportService, CLS-024 MonthReport, CLS-025 ReportRow
    contract = INT-002 IMonthReport
    empty not zero; the month boundary comes from INT-010 ICorporateClock
  }

  class "D5 - the directory is read live and never stored\nCON-002, R001, R006" as D5 <<decision>> {
    held by = CLS-026 DirectoryQueryService, CLS-031 LdapPersonDirectory, CLS-027 DirectoryEntry
    contract = INT-005 IPersonLookup
    one projected, paged query per search; no cache, no write path
  }

  class "D6 - the portal stores two columns about a person\nCON-016, CON-014, CON-001, CON-009" as D6 <<decision>> {
    held by = CLS-028 CategoryLinkStore, CLS-029 WorkerCategory
    contract = INT-006 ICategoryLink
    AD user id to category; absent is a valid state; decides no access
  }

  class "D7 - two authorization levels, resolved at sign-in\nCON-011, CON-003" as D7 <<decision>> {
    held by = CLS-030 SessionIdentityProvider, CLS-033 SessionIdentity
    contract = INT-008 ISessionIdentity
    isHr from AD group membership; never from a request parameter
  }

  class "D8 - the invariants live in the store, not in the caller\nCON-006, CON-013, R003" as D8 <<decision>> {
    held by = CLS-039 PortalDataStore
    contract = INT-009 IPortalStore
    unique keys and a partial unique index; a violation is a refused request
  }
}

D1 --> D2 : the append path makes a replay harmless
D2 --> D8 : the key is the store's
D3 --> D8 : one transaction
D4 --> D8 : one read of the month
D5 --> D6 : one subsystem owns the boundary around a person
D7 --> D1 : the actor of every audited write
D6 --> D3 : every write co-writes its audit row
D8 --> D3 : the transaction that holds both rows

note bottom of D2
  D2 holds only if the key reaches the server unchanged. CLS-001 mints
  pressId once per press and posts it as a field of the clocking form;
  CLS-012 passes it to IClockDay.press as it received it. A key minted
  server-side - per request, per retry - is a different key on every
  attempt, so the keyed insert would protect nothing (INT-001 precondition).
end note

note bottom of D5
  D5 and D6 are one subsystem (COMP-005) by decision of the architecture:
  splitting the live LDAP read from the link would put the two-column
  table on the far side of a boundary from the AD user id it keys on.
end note

note bottom of D8
  The application holds no lock, no singleton and no scheduled repair.
  A race produces a refused request, never a corrupted record.
end note
@enduml
```

### Patterns the design uses, and where each one stops

Each entry names the pattern and the class where its application stops, so the Implementer adds no second instance of it.

| Pattern | Applied to | Where it stops |
|---|---|---|
| Repository | `IClockingDayStore`, `INewsStore`, `IAuditStore`, `ICategoryLinkStore` behind `CLS-019`, `CLS-036`, `CLS-035`, `CLS-028` | One repository per stored record; no generic repository, no unit-of-work object beyond `IPortalStore`, no lazy loading |
| Adapter / port | `IPersonDirectory` with `CLS-031 LdapPersonDirectory` as the only adapter over LDAP | The port exposes reads only; no write operation exists on it (CON-002) |
| Gateway, not decorator | `CLS-035 AuditedWriteService` — the single append path for audit rows | No interceptor, no decorator, no trigger, no queue (R005) |
| Value object | `CLS-022 PressKey`, `CLS-025 ReportRow`, `CLS-027 DirectoryEntry`, `CLS-033 SessionIdentity`, `CLS-034 AuditEntry` | Identity by value; no setters; no behaviour beyond the row they describe |
| Enumeration type | `CLS-029 WorkerCategory`, `NewsCategory`, `DayState`, `ClockingSource`, `NewsState` | A closed type mirrored by a store constraint — not a lookup table, not configuration (CON-001) |
| Strategy — not used | The export row format, the day-state derivation | Each has exactly one implementation fixed by FR-005 and CON-006. A strategy interface with one subclass buys nothing; the class is the seam |
| Observer — not used | News publication, clocking, category change | No notification, no push, no event bus exists in scope. An event would add a failure mode NFR-003 does not ask for |
| State — not used | `CLS-020 ClockingDay`, `CLS-038 NewsItem` | The state is a derived property of the appended records and of the `State` field, not a polymorphic behaviour. A State pattern would duplicate what the store already holds |

### Non-functional requirements at the class level

Where each quantified requirement lands in this design, and the class that changes if a revised figure arrives.

| Requirement | The design holds it by | The class that changes if the figure moves |
|---|---|---|
| NFR-002 — clocking responds under 1 s | `INT-001` `status` and `press` are one read and one insert in one transaction (`CLS-019`, `CLS-039`); no LDAP hop on the press path — `sAMAccountName` is already on `CLS-033` (CON-008) | `CLS-019` transaction scope |
| NFR-002 — page load under 3 s | `INT-005` `search` is one projected, paged LDAP query; `INT-006` `forUserIds` is one store query for the whole result set; `CLS-031` holds no cache | `CLS-031` projection and paging; `CLS-026` join |
| NFR-002 — the export inside the budget | `INT-002` `exportCsv` resolves names in one `resolveNames` call and reads the month in one `IClockingDayStore.loadMonth` call — no per-row or per-day lookup | `CLS-023` query count |
| NFR-003 — Monday–Friday 07:00–19:00 | No class of this model owns a timer, a queue, a background worker or a lock; nothing the availability window would have to keep running | not a class — an absence |
| NFR-001 — audit trail | `INT-007` `append` runs inside the caller's open transaction; `CLS-035` is the only writer of `CLS-034`; no audit read class is designed, because no in-portal audit screen exists | `CLS-034` fields |
| NFR-004 — PostgreSQL 18 | Explicit parameterised SQL through `CLS-039` only; the invariants are indexes in the store, so no class checks before writing | `CLS-039` is the only reference to Npgsql |
| CON-011 — two authorization levels | `INT-008` `current()` returns `isHr` resolved once at sign-in; the controller checks it on every HR operation, the sidebar only hides the entry | `CLS-033`, the controller guard |
| CON-005 — `net10.0` on the Windows Server estate | Signatures use `net10.0` types (`DateOnly`, `YearMonth`, `DateTimeOffset`); the packages are the Software Architecture Document's version table and none is added here | the `net10.0` type choices in every signature |

### Testability entry points

Where a test reaches each class without going through a screen, and what state it can observe. The Implementer injects every dependency named here rather than constructing it.

| Class | Injected dependencies | Observable state a test asserts on |
|---|---|---|
| CLS-019 ClockingService | `IClockingDayStore`, `IAuditedWrite`, `ICorporateClock` | The `ClockingDayStatus` returned; the rows in `ClockingRecord` after a press and after a replay (R003) |
| CLS-023 MonthReportService | `IClockingDayStore`, `ICategoryLink`, `IPersonLookup`, `ICorporateClock` | The `MonthReport.Rows` and the exact `exportCsv` text — the eight columns, the empty cells, the `Corrected` column (R004) |
| CLS-026 DirectoryQueryService | `IPersonDirectory`, `ICategoryLink` | The `DirectoryEntry` list, including an attribute held empty by AD (R001) and the category filter |
| CLS-028 CategoryLinkStore | `ICategoryLinkStore`, `IAuditedWrite`, `ICorporateClock` | The link row (two columns) and the audit row written with it; a cleared link leaves no row |
| CLS-035 AuditedWriteService | `IAuditStore`, an open `IPortalStore` transaction | The `AuditEntry` row; and that a failure rolls the caller's write back (R005) |
| CLS-030 SessionIdentityProvider | the OIDC claim set | `SessionIdentity.AdUserId`, `sAMAccountName`, `IsHr` (CON-008, CON-011) |
| CLS-032 CorporateClock | the injected time source | `todayInMadrid()` and `monthBoundary()` at the Europe/Madrid boundary (CON-004) |
| CLS-037 NewsEditorialService | `INewsStore`, `IAuditedWrite`, `ICorporateClock` | The `NewsItem.State`, `IsFeatured` and the audit row per operation (CON-012, CON-013) |
| CLS-039 PortalDataStore | the connection | That a duplicate press key is refused, that a second featured row is refused, and that a failed audit row rolls a write back |

## Domain Model
### Analysis classes

One analysis class per responsibility the architecturally significant use cases force — UC-001, UC-003 and UC-010, the three the Use-Case Survey marks **Volatility: High** — plus the five shared classes (session, the external directory source, the corporate clock, the actor, the audit entry). `ACL-001`–`ACL-019`. The boundary and controller classes `CLS-001`–`CLS-018` are the User Interface Designer's and are referenced here, not restated; the design classes these analysis classes become continue at `CLS-019`.

Each class names where it lands among the nine elements the Software Architecture Document baselined, so no analysis class disappears between models and no responsibility lands outside a subsystem boundary.

```plantuml
@startuml
title Design Model - analysis classes for the three architecturally significant use cases

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "UC-001 Clock in / Clock out - Volatility High - COMP-002" {

  class "ACL-001\nClockingCardPage" as ACL001 <<boundary>> {
    responsibility = show today's status and the one clocking button
    responsibility = MINT the pressId once per press and post it with the press
    responsibility = hold a press the network could not carry, replay the SAME pressId for 5 minutes
    becomes = COMP-001 Portal Web Surface
  }

  class "ACL-002\nClockingCoordinator" as ACL002 <<control>> {
    responsibility = read today's day and turn one press into the new day state
    responsibility = accept the pressId it is handed - never mint one
    responsibility = refuse a press on a completed day
    responsibility = answer the employee's own month (UC-002)
    becomes = COMP-002 IClockDay
  }

  class "ACL-003\nClockingDay" as ACL003 <<entity>> {
    responsibility = the entries of one employee on one Europe/Madrid calendar date
    responsibility = derive the day state: none, open, complete
    responsibility = answer whether HR corrected the day
    becomes = COMP-002, IPortalStore
  }

  class "ACL-004\nClockingEntry" as ACL004 <<entity>> {
    responsibility = one appended record: clockInUtc, clockOutUtc?, source, recordedBy, recordedAtUtc
    responsibility = never overwritten in place, never deleted
    becomes = COMP-008 Portal Data Store
  }

  class "ACL-005\nClockingPress" as ACL005 <<entity>> {
    responsibility = one press: pressId, adUserId, workDate
    responsibility = the pressId is minted by ACL-001 in the browser, never by a server class
    responsibility = a replay carrying the same pressId resolves to the same entry, never a second
    becomes = COMP-002, IPortalStore unique key
  }
}

package "UC-003 Export monthly clocking report - Volatility High - COMP-003" {

  class "ACL-006\nClockingReportPage" as ACL006 <<boundary>> {
    responsibility = month selector, the month table and the export control
    responsibility = state that the export could not be produced
    responsibility = the SAME export is reached a second time from the\nclocking-history card header - HR AD group only (UC-003 A4)
    becomes = COMP-001 Portal Web Surface
  }

  class "ACL-007\nMonthlyReportCoordinator" as ACL007 <<control>> {
    responsibility = bound the month, group the clockings per employee per day
    responsibility = apply the eight-column contract and its order
    becomes = COMP-003 IMonthReport
  }

  class "ACL-008\nMonthlyReport" as ACL008 <<entity>> {
    responsibility = one calendar month in Europe/Madrid and its ordered rows
    becomes = COMP-003 IMonthReport
  }

  class "ACL-009\nReportRow" as ACL009 <<entity>> {
    responsibility = EmployeeId, FullName, WorkerCategory?, Date, ClockIn, ClockOut?, HoursWorked?, Corrected
    responsibility = empty where the value is unknown - never zero
    becomes = COMP-003 IMonthReport
  }
}

package "UC-010 Search employee directory - Volatility High - COMP-005" {

  class "ACL-010\nDirectorySearchPage" as ACL010 <<boundary>> {
    responsibility = search row and one card per matching person
    responsibility = state that the directory cannot be read now
    becomes = COMP-001 Portal Web Surface
  }

  class "ACL-011\nDirectorySearchCoordinator" as ACL011 <<control>> {
    responsibility = turn the criteria into one live read and the matching entries
    responsibility = join the category from the local link, filter on it
    becomes = COMP-005 IPersonLookup
  }

  class "ACL-012\nDirectoryEntry" as ACL012 <<entity>> {
    responsibility = one person as shown: six AD-sourced fields, read-only, plus a category
    responsibility = an attribute AD holds empty is shown empty
    becomes = COMP-005 IPersonLookup
  }

  class "ACL-013\nWorkerCategoryLink" as ACL013 <<entity>> {
    responsibility = AD user id to category, two columns and nothing else
    responsibility = the link may be absent - no default value
    becomes = COMP-005 ICategoryLink
  }

  class "ACL-014\nWorkerCategory" as ACL014 <<entity>> {
    responsibility = the closed four-value list: Full-time, Part-time, Contractor, Intern
    becomes = COMP-005 ICategoryLink
  }
}

package "Shared by the three - session, external sources, time, audit" {

  class "ACL-015\nSessionSignOn" as ACL015 <<boundary>> {
    responsibility = authenticate the corporate credentials through the existing Keycloak
    responsibility = yield the actor and HR-group membership
    becomes = COMP-007 ISessionIdentity
  }

  class "ACL-016\nCorporateDirectorySource" as ACL016 <<boundary>> {
    responsibility = read the six identity fields over LDAP - read-only, no cache
    responsibility = resolve the name of an AD user id
    becomes = COMP-005 IPersonLookup
  }

  class "ACL-017\nCorporateClock" as ACL017 <<boundary>> {
    responsibility = the UTC instant now
    responsibility = the Europe/Madrid month boundary
    becomes = COMP-009 ICorporateClock
  }

  class "ACL-018\nSessionActor" as ACL018 <<entity>> {
    responsibility = adUserId, sAMAccountName, isHr
    responsibility = never read from a request parameter
    becomes = COMP-007 ISessionIdentity
  }

  class "ACL-019\nAuditEntry" as ACL019 <<entity>> {
    responsibility = audited type, audited id, action, actor, occurredAtUtc
    responsibility = previous value and free-text reason, clocking correction only
    becomes = COMP-006 IAuditedWrite
  }
}

ACL001 --> ACL002 : delegates the press - with the pressId it minted
ACL002 --> ACL003 : reads and appends
ACL002 --> ACL005 : accepts one press keyed by
ACL003 "1" *-- "0..*" ACL004 : holds
ACL005 ..> ACL004 : keys the entry once recorded (R003)
ACL004 ..> ACL019 : an HR-appended entry is co-written with its audit row

ACL006 --> ACL007 : asks for the month and the CSV
ACL007 --> ACL008 : builds
ACL008 "1" *-- "1..*" ACL009 : holds
ACL007 ..> ACL013 : reads the category per employee
ACL007 ..> ACL016 : resolves FullName
ACL007 ..> ACL017 : bounds the month

ACL010 --> ACL011 : submits the criteria
ACL011 --> ACL012 : returns the entries
ACL012 ..> ACL013 : is enriched with
ACL012 --> ACL014 : carries zero or one
ACL011 ..> ACL016 : one live read per search
ACL011 ..> ACL013 : reads the categories in one query

ACL013 ..> ACL014 : holds zero or one
ACL013 ..> ACL019 : assign or clear appends one

ACL001 ..> ACL015 : session precondition
ACL006 ..> ACL015 : session precondition
ACL010 ..> ACL015 : session precondition
ACL015 --> ACL018 : yields
ACL018 ..> ACL017 : the actor's identity
ACL002 ..> ACL017 : today's calendar date
ACL003 ..> ACL017 : the day boundary

note right of ACL006
  UC-003 A4: the export has a second entry point - the HR-only
  [Export CSV (HR)] control of the clocking-history card header
  (UC-002 A4). It reaches this same coordinator and this same
  eight-column export; no second coordinator is introduced.
  The entry point is a boundary/controller concern of COMP-001.
end note

note right of ACL003
  CON-006 at most one pair per employee per date,
  never crossing midnight. CON-010 the original entry
  stands: an HR correction APPENDS a ClockingEntry.
end note

note right of ACL012
  CON-002 the six AD-sourced fields are read-only and
  have no local home. R001 an empty attribute is shown
  empty, never filled from a copy. CON-014 the category
  is shown and filtered on and decides no access.
end note

note bottom of ACL009
  The eight columns are FR-005, in this order and not
  re-orderable. A day with no clocking produces no row.
  A missing clock-out exports ClockOut and HoursWorked
  EMPTY - a zero would state a fact that is false.
end note

note bottom of ACL019
  NFR-001: written in the same database transaction as the
  write it audits, read directly from the database.
  No in-portal audit view screen exists.
end note

note right of ACL005
  R003 - THE PRESS KEY IS ON THE PRODUCT PATH.
  ACL-001 mints pressId once per press, in the browser, and posts it
  with the clocking form. The same value is carried UNCHANGED across
  every replay until the press is confirmed or 5 minutes elapse.
  ACL-002 accepts the pressId it is handed and never mints one: a
  server-minted key makes every replay a new press and defeats R003.
  The browser-held retry is DECLARED SCOPE - it is built, not deferred.
end note
@enduml
```

### Analysis classes and the design classes they become

An analysis class is a responsibility, not an artifact: each one is realized by a named design class in the subsystem the architecture fixed, or by a boundary/controller class the User Interface Designer already holds. No analysis class is left without a destination.

| Analysis class | Stereotype | Responsibility it carries | Design class it becomes | Subsystem | UC |
|---|---|---|---|---|---|
| ACL-001 ClockingCardPage | boundary | Today's status, the state-dependent button, the press key minted once per press, the browser-held replay of that same key | CLS-001 HomePage + CLS-012 ClockingController | COMP-001 | UC-001 |
| ACL-002 ClockingCoordinator | control | One press turns into the new day state; the pressId is accepted from the caller, never minted; a press on a completed day is refused | CLS-019 ClockingService (`IClockDay`) | COMP-002 | UC-001, UC-004 |
| ACL-003 ClockingDay | entity | The entries of one employee on one Madrid date; the derived day state; the HR-corrected flag | CLS-020 ClockingDay | COMP-002 | UC-001, UC-002, UC-004 |
| ACL-004 ClockingEntry | entity | One appended record; never rewritten, never deleted | CLS-021 ClockingRecord | COMP-008 | UC-001, UC-004 |
| ACL-005 ClockingPress | entity | The press key that makes a replay resolve to one entry — minted by ACL-001, carried unchanged across a retry | CLS-022 PressKey | COMP-002 | UC-001 |
| ACL-006 ClockingReportPage | boundary | Month selector, month table, export control, the refused export | CLS-006 ClockingReportPage + CLS-017 ClockingReportController; the second entry point of the export (UC-003 A4) is the `[Export CSV (HR)]` control of CLS-002 ClockingHistoryPage + CLS-013 ClockingHistoryController | COMP-001 | UC-003 |
| ACL-007 MonthlyReportCoordinator | control | Month bound, grouping per employee per day, the eight-column order | CLS-023 MonthReportService (`IMonthReport`) | COMP-003 | UC-003 |
| ACL-008 MonthlyReport | entity | One calendar month in Madrid and its ordered rows | CLS-024 MonthReport | COMP-003 | UC-003 |
| ACL-009 ReportRow | entity | The eight cells of FR-005; empty where the value is unknown | CLS-025 ReportRow | COMP-003 | UC-003 |
| ACL-010 DirectorySearchPage | boundary | The search row, the person cards, the unreadable directory | CLS-004 DirectoryPage + CLS-015 DirectoryController | COMP-001 | UC-010 |
| ACL-011 DirectorySearchCoordinator | control | Criteria to one live read; the category joined and filtered on | CLS-026 DirectoryQueryService (`IPersonLookup`) | COMP-005 | UC-010 |
| ACL-012 DirectoryEntry | entity | A person as shown: six AD-sourced fields, read-only, plus a category | CLS-027 DirectoryEntry | COMP-005 | UC-010 |
| ACL-013 WorkerCategoryLink | entity | AD user id to category, two columns, possibly absent | CLS-028 CategoryLinkStore (`ICategoryLink`) | COMP-005 | UC-011 |
| ACL-014 WorkerCategory | entity | The closed four-value enumeration | CLS-029 WorkerCategory | COMP-005 | UC-010, UC-011, UC-003 |
| ACL-015 SessionSignOn | boundary | OIDC sign-in yielding the actor and the HR level | CLS-018 SessionController + CLS-030 SessionIdentityProvider (`ISessionIdentity`) | COMP-007 | all |
| ACL-016 CorporateDirectorySource | boundary | The live read-only LDAP read and the name resolution | CLS-031 LdapPersonDirectory | COMP-005 | UC-003, UC-010 |
| ACL-017 CorporateClock | boundary | UTC now and the Madrid month boundary | CLS-032 CorporateClock (`ICorporateClock`) | COMP-009 | UC-001, UC-002, UC-003 |
| ACL-018 SessionActor | entity | adUserId, sAMAccountName, isHr | CLS-033 SessionIdentity | COMP-007 | all |
| ACL-019 AuditEntry | entity | The audit row, and the co-written append that writes it | CLS-034 AuditEntry + CLS-035 AuditedWriteService (`IAuditedWrite`) | COMP-006 | UC-004, UC-006 – UC-009, UC-011 |

The remaining eight use cases (UC-002, UC-004 – UC-009, UC-011) run on these same analysis classes and add none: each is a Low-volatility flow the architecture fixed by a declared constraint. Where one of them carries a responsibility that is its own it is named in the table above rather than given a new class — the HR correction appends through ACL-002 and ACL-004 and co-writes ACL-019; the news flows write through ACL-019 and read through ACL-017. The one control that serves both High-volatility clocking use cases is ACL-002 for the read and ACL-007 for the export: UC-002's own-month card reuses ACL-002's read and its header control enters ACL-007's export, so no second coordinator is introduced for UC-003's A4 entry point.

Three responsibilities are fixed at the class that holds them, because a design that gets them wrong is defeated without any error:

- **The press key is minted by ACL-001, in the browser.** `pressId` is a field of the clocking form, generated once when the employee presses the button and posted with the press. ACL-002 accepts the key it is handed through `IClockDay.press(adUserId, pressId)` (INT-001) and mints none: a key minted inside the server — per request, per retry, per anything — is a different key on every attempt, so a replayed press is a second press and R003's mechanism protects nothing. The browser-held retry has no other carrier than ACL-001.
- **No class reads the actor from the request.** ACL-018 is yielded by ACL-015 from the OIDC session and reached through INT-008; no controller binds an identifier from a parameter and uses it as the actor (CON-008, CON-011).
- **No class decides access by the worker category.** ACL-014 and ACL-013 are read to show and to filter a column, and for nothing else (CON-014).

### Non-functional constraints resolved at the class

The analysis classes above carry responsibility only; each design class additionally carries the constraint that shapes its structure — resolved per class, not per subsystem.

| Constraint | Class it lands on | What the design class must hold |
|---|---|---|
| NFR-002 — clocking responds under 1 s | ACL-002, ACL-003, ACL-004 | One status read and one insert in one transaction; no hop to Active Directory on the press path — `sAMAccountName` is already in ACL-018 (CON-008) |
| NFR-002 — page load under 3 s | ACL-011, ACL-016, ACL-013 | One LDAP query per search, filtered server-side, projected to the six attributes, paged; the categories for the matched ids in one store query; no per-entry lookup and no cache (CON-002 forbids the copy, not the speed) |
| NFR-002 — the export inside the page-load budget | ACL-007, ACL-016 | FullName resolved in one query per export, not one per row; the month read in one query, not one per day |
| NFR-003 — availability Monday–Friday 07:00–19:00 | ACL-002, ACL-007, ACL-011 | No background task, no timer, no queue in any class: nothing the availability window would have to keep running |
| NFR-001 — audit trail | ACL-019, ACL-004, ACL-013 | One append path, called inside the caller's open transaction; the audited write and its audit row commit or neither does; no audit read class is designed — no in-portal audit screen exists |
| NFR-004 — PostgreSQL 18 | ACL-004, ACL-013, ACL-019 | Explicit parameterised SQL; the invariants are keys in the store, so no class enforces them by checking first |
| CON-010 — immutable clocking | ACL-003, ACL-004 | No update and no delete operation exists on `ClockingRecord`; a correction appends an entry and the day reads which entry is effective |
| CON-006 — one pair per day, never crossing midnight | ACL-003, ACL-005 | Unique key on (adUserId, workDate) for the day and on (adUserId, workDate, pressId) for the press; the date comes from ACL-017, so the calendar date is Madrid's and not the server's locale |
| R003 — a replayed press records one entry | ACL-001, ACL-002, ACL-005 | The press key is generated by ACL-001 and carried unchanged through every replay; ACL-002 mints none. The clocking form posts the key as a field of itself, so the key is on the path every press takes — not on a route beside it |
| CON-011 — two authorization levels | ACL-015, ACL-018 | `isHr` resolved once at sign-in from AD group membership and carried on the session; no class reads a level from a request, and no class reads ACL-014 or ACL-013 to decide access (CON-014) |
| CON-002, CON-016 — AD read-only, no local copy | ACL-012, ACL-013, ACL-016 | `DirectoryEntry` is assembled per request and never stored; `WorkerCategoryLink` holds two columns and no employee attribute; ACL-016 exposes no write operation and ACL-013 writes nothing to AD |
| CON-004 — one corporate clock | ACL-017 | One class owns both UTC-now and the Madrid month boundary; no other class calls a date function or a timezone conversion directly |
| CON-001, CON-009 — closed category list, may be absent | ACL-014, ACL-013 | An enumeration of exactly four values in the type and in the store; absent is a valid link state and no class substitutes a default |
| CON-012, CON-015 — no delete of news; current Chrome and Edge | ACL-001, ACL-006, ACL-010 | Server-rendered markup, no SPA framework, no service worker; no delete operation exists on a news item anywhere; the only browser state is ACL-001's retry buffer, holding one press and its one `pressId` for up to 5 minutes |
| CON-013 — at most one featured news item | not an analysis class of the three High UCs | Held by a partial unique index in the store, not by a check in a class; the news classes are defined in Design Packages and Classes |

### Analysis mechanisms resolved to design mechanisms

Each capability an analysis class needs, carried through the three-level chain: the analysis mechanism, the design mechanism (pattern plus the properties it must hold), and the implementation mechanism only where the stakeholder or the project's version policy declared the technology. This refines the Software Architecture Document's Design Mechanisms table to the class level; the architecture's statement of each mechanism is referenced, not restated.

| Analysis class | Analysis mechanism | Design mechanism — pattern and properties | Implementation mechanism | Declared by |
|---|---|---|---|---|
| ACL-003, ACL-004, ACL-005 | Persistence of the clocking day | Repository over a transactional relational store; the uniqueness keys carry the invariants, so a duplicate is refused by the store and never checked for by the caller | PostgreSQL 18 through Npgsql 11.0.0, explicit parameterised SQL | NFR-004 |
| ACL-005 | Idempotency of a retried press | Keyed insert: the press key (adUserId, workDate, pressId) is the identity of the record and the key is generated CLIENT-side by ACL-001, held by it across the retry and posted with the form — the server accepts the key and generates none, because a server-generated key makes every replay a new press; a repeat of the insert returns the stored entry instead of creating a second, and the recorded time is server UTC at the first accepted request | the unique index on the press key in PostgreSQL 18; the key field of the clocking form | R003, UC-001 A1 |
| ACL-019 | Audited write | Single append path — a gateway, not a decorator; the audit row is inserted in the caller's open unit of work so a failure rolls both back; no interceptor, no asynchronous path | the PostgreSQL transaction of the audited write | NFR-001, CON-010 |
| ACL-015, ACL-018 | Identity and session | Claims-carrying session established by an OIDC authorization-code sign-in; the HR level is one claim resolved at sign-in; no identity accepted from a request parameter | Keycloak as the existing provider (CON-003); `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.16 | CON-003, CON-011 |
| ACL-016 | Live read of a read-only external directory | Port and adapter: the port projects exactly the attributes the screens show, filters server-side and pages; the adapter is stateless and offers no write; no cache sits in front of it | `System.DirectoryServices.Protocols` 11.0.1 over LDAPS against Active Directory | CON-002, CON-016, NFR-002 |
| ACL-013 | The one local link about a person | Two-column repository keyed by the AD user id; absent is a valid state; the write path co-writes its audit row through ACL-019 | one table in PostgreSQL 18 | CON-016, CON-009, CON-001 |
| ACL-014 | A closed value set | Enumeration type mirrored by a store-level constraint — not a lookup table, not configuration | the `net10.0` type and the store constraint | CON-001 |
| ACL-017 | Corporate time | Clock abstraction: one owner of UTC-now and of the Madrid month boundary, injected into every class that needs a date | `net10.0` time-zone data for Europe/Madrid; no library added | CON-004 |
| ACL-007 | The export contract | Assembler that builds each row from the recorded times and formats the eight columns; the formatting lives in the row type, so the contract changes in one class | `net10.0` culture-invariant formatting | FR-005, R004 |
| ACL-001 | Browser-held retry of one press | Client-side command buffer holding one identifier per press, generated at the press and replayed unchanged until delivered or the 5-minute window elapses; the buffer holds no other state and the identifier is the one the server receives | the page script of CLS-001; no service worker, no PWA | UC-001 A1, CON-015, R003 |

No implementation mechanism is named where the declared scope names none: a product for a mechanism the scope leaves open is not chosen here.

### Where the analysis classes respect the architecture

Every responsibility above lands inside one of the nine baselined elements. No analysis class crosses a subsystem boundary through a concrete class: ACL-007 reaches the category and the name through ACL-013 and ACL-016, ACL-002 reaches the audit row through ACL-019, and every date comes from ACL-017. No class of the web surface (ACL-001, ACL-006, ACL-010) holds a rule — each delegates to a coordinator, the class the architecture's subsystem owns.

Two boundaries are deliberately not crossed: ACL-012 has no operation that changes a person's AD-sourced field (CON-002), and ACL-013 has no operation that changes anything about a person other than the category (CON-016).

## Use-Case Realizations
### Use-case realization — UC-001 Clock in / Clock out (SEQ-001)

The design-class collaboration that realizes the High-volatility UC-001, including alternative flow A1 — the browser-held press. `CLS-019`, `CLS-020`, `CLS-021` and `CLS-032` are the design classes `ACL-002`, `ACL-003`, `ACL-004` and `ACL-017` become. The press key of R003 is minted by the boundary class `CLS-001`, posted as a field of the clocking form, and passed unchanged by `CLS-012` into `IClockDay.press` — no server class mints one.

```plantuml
@startuml
title SEQ-001 - UC-001 Clock in / Clock out: one press, one appended record, a replay records none (R003)

actor "Employee" as EMP
participant "CLS-001\nHomePage" as PAGE
participant "CLS-012\nClockingController" as CTRL
participant "CLS-019\nClockingService\nIClockDay" as SVC
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-020\nClockingDay" as DAY
participant "CLS-021\nClockingRecord" as REC
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB

EMP -> PAGE : opens Home
PAGE -> CTRL : status()
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor (adUserId, sAMAccountName, isHr)
note right of SES
  CON-003, CON-008, CON-011: identity comes from the
  authenticated session, never from a request parameter.
end note
CTRL -> SVC : status(actor.adUserId)
SVC -> CLK : todayInMadrid() : LocalDate
CLK --> SVC : workDate (Europe/Madrid, CON-004)
SVC -> DAY : load(adUserId, workDate)
DAY -> DB : select the day's records
DB --> DAY : none, or the appended records
DAY --> SVC : state = None | Open | Complete (CON-006)
SVC --> CTRL : ClockingDayStatus
CTRL --> PAGE : state + button label
PAGE --> EMP : [Clock In] or [Clock Out]; no button when Complete

== the press ==
EMP -> PAGE : presses the button
PAGE -> PAGE : pressId := newGuid() - one per press, minted HERE in the browser
PAGE -> CTRL : press(actor.adUserId, pressId) - pressId is a field of the form
note over PAGE, CTRL
  R003 - THE PRESS KEY TRAVELS WITH THE PRESS.
  CLS-001 mints pressId once, when the button is pressed, and posts it
  as a field of the clocking form. CLS-012 passes the value it received
  through to IClockDay.press unchanged. NO server class mints a pressId:
  a Guid.NewGuid() taken in the controller or the service is a different
  key on every request, so a replayed press reads as a new press and the
  keyed insert protects nothing.
end note

alt the request reaches the portal
  CTRL -> SVC : press(adUserId, pressId) - the value CLS-001 minted
  SVC -> CLK : utcNow() : Instant
  CLK --> SVC : instant - the server's time, never the browser's
  SVC -> DAY : appendEntry(adUserId, workDate, instant, pressId)
  DAY -> REC : create(clockInUtc = instant, source = Employee,\nrecordedBy = adUserId, recordedAtUtc = instant)
  DAY -> DB : insert keyed by (adUserId, workDate, pressId) - CON-006
  alt key not present
    DB --> DAY : inserted
    DAY --> SVC : ClockingDay state = Open
  else key already present - a replayed press (R003)
    DB --> DAY : the stored record, no second row
    DAY --> SVC : ClockingDay unchanged
  end
  SVC --> CTRL : ClockingDayStatus
  CTRL --> PAGE : confirmation + new state
  PAGE --> EMP : confirmation, the new status chip and button label (FR-007)
else the network is unreachable - UC-001 A1
  PAGE -> PAGE : hold the press in the retry buffer, one pressId
  PAGE --> EMP : the press is held, not yet recorded
  loop until delivered or 5 minutes elapsed
    PAGE -> CTRL : press(adUserId, same pressId)
  end
  alt delivered inside the window
    CTRL -> SVC : press(adUserId, same pressId)
    SVC -> DAY : appendEntry - key already present when the first request arrived
    DAY --> SVC : the stored record, no second row
    SVC --> CTRL : ClockingDayStatus
    CTRL --> PAGE : confirmation for the original press
  else past 5 minutes
    PAGE -> PAGE : discard the held press
    PAGE --> EMP : not recorded - HR corrects the day (UC-004)
  end
end

note over DB
  CON-010: no update and no delete path exists on a ClockingRecord.
  NFR-002: one status read and one insert, in one transaction - no hop
  to Active Directory on the press path.
end note
@enduml
```

### Use-case realization — UC-003 Export monthly clocking report (SEQ-002)

`CLS-023`, `CLS-024`, `CLS-025`, `CLS-026`, `CLS-028`, `CLS-031` and `CLS-032` are the design classes `ACL-007`, `ACL-008`, `ACL-009`, `ACL-011`, `ACL-013`, `ACL-016` and `ACL-017` become. The `ClockIn` and `ClockOut` cells are rendered by `toLocal` of INT-010 — the stored UTC instant turned into the Europe/Madrid wall-clock time the export states (CON-004). The export has two entry points (UC-003 A4): the primary screen SCR-06 (`CLS-006` → `CLS-017`) and the HR-only `[Export CSV (HR)]` control of the clocking-history card header on SCR-02 (`CLS-002` → `CLS-013`, which checks `actor.isHr` and delegates to `CLS-017`). Both entries reach the same `IMonthReport.exportCsv` over the same Europe/Madrid month boundary and produce the same eight columns — nothing in the export content changes with the entry point.

```plantuml
@startuml
title SEQ-002 - UC-003 Export monthly clocking report: the eight-column contract, the Madrid month boundary, empty-not-zero (R004)

actor "HR staff" as HR
participant "CLS-006\nClockingReportPage" as PAGE
participant "CLS-002\nClockingHistoryPage\n(A4 second entry)" as HIST
participant "CLS-013\nClockingHistoryController\n(A4 second entry)" as HCTRL
participant "CLS-017\nClockingReportController" as CTRL
participant "CLS-023\nMonthReportService\nIMonthReport" as SVC
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
participant "CLS-026\nDirectoryQueryService\nIPersonLookup" as DIR
participant "CLS-031\nLdapPersonDirectory" as LDAP
participant "CLS-028\nCategoryLinkStore\nICategoryLink" as CAT
participant "CLS-024\nMonthReport\n+ CLS-025 ReportRow" as RPT
database "IPortalStore\nPostgreSQL 18" as DB
participant "Active Directory\nLDAP, read-only" as AD

HR -> PAGE : opens the clocking report
PAGE -> CTRL : month(yearMonth)
CTRL -> SVC : month(yearMonth)
SVC -> CLK : monthBoundary(yearMonth) : [fromUtc, toUtc]
CLK --> SVC : 00:00 first day to 23:59:59 last day, Europe/Madrid (CON-004)
SVC -> DB : select clockings in [fromUtc, toUtc]
DB --> SVC : one line per employee per day that has at least one clocking
SVC -> CAT : forUserIds(employeeIds) : Map of adUserId to WorkerCategory
CAT -> DB : select the category links for that id set
DB --> CAT : id to category, or nothing
CAT --> SVC : category per id, null when absent (CON-009)
SVC --> CTRL : MonthReport
CTRL --> PAGE : the month table
PAGE --> HR : one line per employee per day with a clocking

== the export - two entry points, one export (UC-003 A4) ==
alt entry point A - the clocking report screen SCR-06, the primary screen
  HR -> PAGE : presses [Export CSV]
  PAGE -> CTRL : exportCsv(yearMonth)
else entry point B - the HR-only [Export CSV (HR)] control of the clocking-history card header, SCR-02 (UC-002 A4)
  HR -> HIST : presses [Export CSV (HR)] in the card header
  HIST -> HCTRL : exportCsv(currentMonth) - the month the card names
  HCTRL -> HCTRL : require(actor.isHr) - CON-011, checked here and not\nonly by hiding the control
  HCTRL -> CTRL : exportCsv(yearMonth)
  note right of HCTRL
    UC-003 A4: the same FR-005 export - the same eight columns,
    in the same order, over the same Europe/Madrid month boundary.
    The month exported is the month the clocking-history card names.
    SCR-06 remains the primary screen of the use case.
  end note
end
CTRL -> SVC : exportCsv(yearMonth)
SVC -> DIR : resolveNames(employeeIds) : Map of adUserId to FullName
DIR -> LDAP : resolveNames(ids)
LDAP -> AD : one LDAP query, projected to the name attribute (CON-002)

alt Active Directory does not answer - UC-003 A3
  LDAP --> DIR : DirectoryUnavailable
  DIR --> SVC : DirectoryUnavailable
  SVC --> CTRL : DirectoryUnavailable
  CTRL --> PAGE : "the export could not be produced"
  CTRL --> HIST : the same refusal when entry point B asked for it
  PAGE --> HR : refusal - no local copy exists to fall back on (CON-002)
else Active Directory answers
  AD --> LDAP : name per user id
  LDAP --> DIR : names
  DIR --> SVC : FullName per employee
  SVC -> DB : select the month's clockings with the Corrected flag per day
  DB --> SVC : rows
  loop one ReportRow per employee per day that has a clocking
    SVC -> CLK : toLocal(clockInUtc), toLocal(clockOutUtc)\n- the ClockIn and ClockOut cells (CON-004)
    CLK --> SVC : the recorded instants in Europe/Madrid wall-clock time
    alt the clock-out is recorded
      SVC -> RPT : Row(EmployeeId, FullName, WorkerCategory, Date, ClockIn,\nClockOut, HoursWorked, Corrected)
      RPT --> SVC : ClockOut HH:mm, HoursWorked decimal two places\nfrom the recorded times, not the minute-rounded display
    else the clock-out is missing - CON-006, UC-001 A3
      SVC -> RPT : Row with ClockOut and HoursWorked empty
      RPT --> SVC : the row is still produced - empty, never zero
    end
    SVC -> RPT : Corrected = Y where HR corrected or inserted a clocking of the day, else N
  end
  RPT --> SVC : the ordered rows
  SVC --> CTRL : the CSV text - the eight columns in the FR-005 order
  CTRL --> PAGE : the file
  PAGE --> HR : the CSV
end

note over DB
  Read only: the export changes no clocking and no
  employee data. A day with no clocking produces no row -
  the portal records clockings, not absences.
end note
note over LDAP
  Read-only, one query per export - not one per row.
  No local copy of the employee exists to fall back on.
end note
@enduml
```

### Use-case realization — UC-010 Search employee directory (SEQ-003)

The live read path, read-only against Active Directory. UC-010 A4 — an HR actor's entry additionally offers the category assign or clear action — is carried here as the branch that hands the entry's resolved `adUserId` to the `[Worker category]` action of UC-011 (SEQ-006); the action is rendered on the card for a member of the HR AD group only, and the controller checks `actor.isHr` again on the write.

```plantuml
@startuml
title SEQ-003 - UC-010 Search employee directory: one live LDAP read inside the page-load budget (R001, R006)

actor "Employee" as EMP
participant "CLS-004\nDirectoryPage" as PAGE
participant "CLS-015\nDirectoryController" as CTRL
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-026\nDirectoryQueryService\nIPersonLookup" as SVC
participant "CLS-031\nLdapPersonDirectory" as LDAP
participant "CLS-028\nCategoryLinkStore\nICategoryLink" as CAT
participant "CLS-027\nDirectoryEntry\n+ CLS-029 WorkerCategory" as ENT
database "IPortalStore\nPostgreSQL 18" as DB
participant "Active Directory\nLDAP, read-only" as AD

EMP -> PAGE : enters a term, department, office or category
EMP -> PAGE : presses [Search]
PAGE -> CTRL : search(criteria)
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor (adUserId, sAMAccountName, isHr)
CTRL -> SVC : search(term, department, office, category)
SVC -> LDAP : search(term, department, office)
LDAP -> AD : one LDAP query - server-side filter,\nprojected to the six attributes, paged (CON-002)

alt Active Directory does not answer - UC-010 A2
  LDAP --> SVC : DirectoryUnavailable
  SVC --> CTRL : DirectoryUnavailable
  CTRL --> PAGE : "the directory cannot be read now"
  PAGE --> EMP : refusal, no rows - no local copy exists (CON-002)
else Active Directory answers
  AD --> LDAP : matching entries (may hold empty attributes - R001)
  LDAP --> SVC : the six fields per matched user
  SVC -> CAT : forUserIds(matchedAdUserIds)
  CAT -> DB : select the category links for that id set
  DB --> CAT : id to category, or nothing
  CAT --> SVC : category per id, null when absent (CON-009)
  SVC -> ENT : DirectoryEntry(name, jobTitle, department, office,\nemail, extension, category?)
  ENT --> SVC : the entries - an empty attribute stays empty, never filled (CON-002)
  SVC -> SVC : apply the category filter on the joined value (CON-014)\n- it narrows the result, it decides no access
  alt no entry matches - UC-010 A1
    SVC --> CTRL : empty result
    CTRL --> PAGE : "no employee matches"
    PAGE --> EMP : the message, nothing written
  else entries match
    SVC --> CTRL : the list of DirectoryEntry
    CTRL --> PAGE : the cards
    alt the actor belongs to the HR AD group - UC-010 A4
      CTRL -> PAGE : render the [Worker category] action on each card,\ncarrying the entry's resolved adUserId (UC-011, FR-002)
      PAGE --> EMP : one card per person - six AD fields read-only,\ncategory, and the one HR-only category action
      note right of PAGE
        UC-010 A4: an HR actor's entry additionally offers the
        category assign or clear action. The action is rendered on
        the card and the controller checks actor.isHr again on the
        write - hiding the control is not the check (CON-011).
      end note
    else the actor is an employee
      CTRL -> PAGE : no category action on any card
      PAGE --> EMP : one card per person - six AD fields read-only + category
    end
  end
end

note over AD
  Read-only. No write-back, no local copy, no cache of the
  result (CON-002). The projection asks for exactly the six
  fields the screen shows, which is what keeps the query
  inside the 3-second page load (NFR-002, R006).
end note

note over CAT
  Two columns and nothing else (CON-016). The category is
  shown and filtered on and decides no access (CON-014).
end note

note over ENT
  CON-002: the six AD-sourced fields have no local home and
  no operation of DirectoryEntry changes one of them.
  R001: an attribute AD holds empty is shown empty - the
  portal neither fills it nor hides the entry.
end note
@enduml
```

### Use-case realization — UC-004 Correct or insert a clocking (SEQ-004)

The one audited write that carries a previous value and a free-text reason. `CLS-035` is `ACL-019`'s append path and `CLS-034` the audit record it writes.

```plantuml
@startuml
title SEQ-004 - UC-004 Correct or insert a clocking: an appended record and its audit row in one transaction (R005)

actor "HR staff" as HR
participant "CLS-008\nDayCorrectionPanel" as PANEL
participant "CLS-017\nClockingReportController" as CTRL
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-019\nClockingService\nIClockDay" as SVC
participant "CLS-020\nClockingDay" as DAY
participant "CLS-021\nClockingRecord" as REC
participant "CLS-035\nAuditedWriteService\nIAuditedWrite" as AUD
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB

HR -> PANEL : opens a day of the month table
PANEL -> CTRL : dayView(adUserId, workDate)
CTRL -> SVC : status(adUserId, workDate)
SVC -> DAY : load(adUserId, workDate)
DAY -> DB : select the day's records
DB --> DAY : the pair as it stands, or none
DAY --> SVC : ClockingDay (recorded values)
SVC --> CTRL : ClockingDayStatus
CTRL --> PANEL : the recorded values
PANEL --> HR : the day as it stands, or empty when HR is about to insert

HR -> PANEL : enters the corrected times and a free-text reason
HR -> PANEL : presses [Save correction]
PANEL -> CTRL : correct(adUserId, workDate, times, reason)
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr) - CON-011, the check is here, not in the hidden sidebar entry

alt the reason is blank - UC-004 A1
  CTRL --> PANEL : ReasonRequired
  PANEL --> HR : refusal, field in place; nothing written
else the values break the shape of a day - UC-004 A2, CON-006
  CTRL --> PANEL : DayShapeInvalid
  PANEL --> HR : refusal, nothing written
else accepted
  CTRL -> SVC : correct(adUserId, workDate, times, reason, actor.adUserId)
  SVC -> CLK : utcNow() / toUtc(times, workDate)
  CLK --> SVC : the corrected instants in UTC (CON-004)
  SVC -> DB : begin transaction
  SVC -> DAY : appendCorrection(workDate, correctedTimes, reason)
  DAY -> REC : create(clockInUtc, clockOutUtc, source = HrCorrection,\nrecordedBy = actor.adUserId, recordedAtUtc = now, reason)
  DAY -> DB : insert the NEW record - the earlier record is untouched (CON-010)
  SVC -> AUD : append(auditedType = Clocking, auditedId, action = Correct,\nactorAdUserId = actor.adUserId, occurredAtUtc = now,\npreviousValue, reason)
  AUD -> DB : insert the audit row in the SAME open transaction (NFR-001)
  alt both rows written
    DB --> SVC : committed
    SVC --> CTRL : ClockingDay state = Complete, corrected = true
    CTRL --> PANEL : the corrected day
    PANEL --> HR : the row shows the corrected day with Corrected = Y
  else the audit row could not be written - UC-004 EX2
    DB --> AUD : failure
    AUD --> SVC : failure
    SVC -> DB : rollback
    SVC --> CTRL : AuditWriteFailed
    CTRL --> PANEL : refusal - nothing written
    PANEL --> HR : the day is unchanged (R005)
  end
end

note over DB
  CON-010: the original record stands. Two records exist for
  the day; the last appended one is the effective one, and
  the trail holds both with their reasons (UC-004 A4).
end note
@enduml
```

### State machine — CLS-020 ClockingDay

The lifecycle of a clocking day, the only design class of the three High use cases with more than two states. Every transition is one the realizations above perform. The state set is the `DayState` enumeration the class carries — **None, Open, Complete** — and nothing else: a correction by HR appends a record and sets the `IsCorrected` flag, which the `Corrected` column of the FR-005 export reads. `IsCorrected` is a flag on the day, not a fourth `DayState` value.

```plantuml
@startuml
title State machine - CLS-020 ClockingDay: three DayState values, a corrected day is a Complete or Open day carrying IsCorrected = true

hide empty description
skinparam state {
  BackgroundColor #FFFFFF
  BorderColor #1E7FB5
}

[*] --> None : no ClockingRecord exists for (adUserId, workDate)

state "None\nno clocking today" as None
state "Open\na clock-in recorded, no clock-out" as Open
state "Complete\na pair recorded" as Complete

None : button = [Clock In]
None : IsCorrected = false
None --> Open : press(adUserId, pressId)\n/ append a ClockingRecord, clockInUtc = server UTC\n[no record holds this press key]
None --> Open : correct(..., reason, actor) [a clock-in only]\n/ append source = HrCorrection, IsCorrected := true\n/ its AuditRecord appended in the same transaction
None --> Complete : correct(..., reason, actor) [both times]\n/ append source = HrCorrection, IsCorrected := true\n/ its AuditRecord appended in the same transaction

Open : button = [Clock Out]
Open : ClockOut and HoursWorked export EMPTY (FR-005)
Open --> Complete : press(adUserId, pressId)\n/ append the clock-out record\n[same calendar date - a pair never crosses midnight]
Open --> Complete : correct(..., reason, actor) [clock-out inserted]\n/ append source = HrCorrection, IsCorrected := true
Open --> Open : press(adUserId, replayed pressId)\n/ no second record - the stored one is returned (R003)
Open --> Open : correct(..., reason, actor) [clock-in corrected]\n/ append source = HrCorrection, IsCorrected := true

Complete : no clocking button (CON-006)
Complete --> Complete : press(adUserId, pressId)\n/ refused - at most one pair per employee per date
Complete --> Complete : correct(..., reason, actor)\n/ append source = HrCorrection, IsCorrected := true\n/ the earlier record is never overwritten (CON-010)

note right of Complete
  CORRECTION IS A FLAG, NOT A FOURTH STATE.
  DayState holds three values - None, Open, Complete.
  A day HR corrected or inserted a clocking on keeps
  its DayState and carries IsCorrected = true; that
  flag is what FR-005's Corrected = Y column reads.
end note

note right of Open
  OPEN AT MIDNIGHT: the pair never crosses the date
  boundary (CON-006). The day stays Open and follows
  the missing-clock-out rule on the next calendar date.
  No transition crosses midnight.
end note

note bottom of Complete
  There is no transition back from a corrected day: a
  correction appends, it never removes. No delete and no
  undo transition exists (CON-010).
end note
@enduml
```

### Use-case realization — UC-006 Publish, UC-007 Edit, UC-008 Unpublish, UC-009 Feature or unfeature news (SEQ-005)

The four HR editorial flows plus the employee read, all on `CLS-036`, `CLS-037`, `CLS-038`, `CLS-035` and `CLS-032` — the design classes `ACL-019`'s append path and the COMP-004 news classes. Each write co-writes its audit row in the caller's transaction (NFR-001), no operation deletes a news item (CON-012), and at most one row holds the featured flag at every instant (CON-013).

```plantuml
@startuml
title SEQ-005 - UC-006 publish, UC-007 edit, UC-008 unpublish, UC-009 feature: one transaction, one audit row, at most one featured item

actor "HR staff" as HR
participant "CLS-005\nPublishNewsPage" as PUB
participant "CLS-010\nEditNewsForm" as EDIT
participant "CLS-009\nUnpublishDialog" as UNPUB
participant "CLS-003\nNewsPage" as PAGE
participant "CLS-016\nPublishNewsController" as CTRL
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-037\nNewsEditorialService\nINewsEditorial" as SVC
participant "CLS-035\nAuditedWriteService\nIAuditedWrite" as AUD
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB

HR -> PUB : opens Publish news
HR -> PUB : enters Title, Body, Date, Category; ticks or leaves [Featured]
HR -> PUB : presses [Publish]
PUB -> CTRL : publish(draft, featured)
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr) - CON-011

alt a required field is empty - UC-006 A1
  CTRL --> PUB : ValidationFailed
  PUB --> HR : refusal in place, nothing written
else accepted
  CTRL -> SVC : publish(draft, featured, actor.adUserId)
  SVC -> DB : begin transaction
  SVC -> DB : clearFeatured() when featured = true - the previous item is unset (CON-013)
  SVC -> CLK : utcNow() : DateTimeOffset
  CLK --> SVC : publishedAtUtc
  SVC -> DB : insert NewsItem(State = Published, AuthorAdUserId = actor, PublishedAtUtc = now)
  SVC -> AUD : append(AuditedType = News, AuditedId = newsItemId,\nAction = Publish, ActorAdUserId = actor, OccurredAtUtc = now)
  AUD -> DB : insert the audit row in the SAME open transaction (NFR-001)
  alt both rows written
    DB --> SVC : committed
    SVC --> CTRL : NewsItem
    CTRL --> PAGE : the published item, newest first
    PAGE --> HR : the news list with the new item
  else the audit row could not be written - UC-006 EX1
    DB --> AUD : failure
    AUD --> SVC : failure
    SVC -> DB : rollback
    SVC --> CTRL : AuditWriteFailed
    CTRL --> PUB : refusal
    PUB --> HR : nothing is published (R005)
  end
end

== UC-007 edit - a typo must not force a republish (FR-003) ==
HR -> PAGE : [Edit] on a published item
PAGE -> CTRL : editForm(newsItemId)
CTRL --> EDIT : prefilled Title, Body, Date, Category, featured flag
HR -> EDIT : changes a field, presses [Save changes]
EDIT -> CTRL : edit(newsItemId, draft, featured)
CTRL -> SES : current()
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr)
CTRL -> SVC : edit(newsItemId, draft, featured, actor.adUserId)
SVC -> DB : begin transaction
SVC -> DB : clearFeatured() when another item holds the flag (CON-013)
SVC -> DB : update Title, Body, PublishedOn, Category, IsFeatured - State stays Published
SVC -> AUD : append(Action = Edit, ActorAdUserId = actor, OccurredAtUtc = now)
AUD -> DB : insert the audit row in the same transaction
SVC -> DB : commit
SVC --> CTRL : NewsItem
CTRL --> PAGE : the edited item
PAGE --> HR : the item as edited - the trail holds both versions (FR-003)

== UC-008 unpublish - hide, never delete (CON-012, FR-001) ==
HR -> PAGE : [Unpublish] on a published item
PAGE -> UNPUB : confirm
HR -> UNPUB : [Unpublish]
UNPUB -> CTRL : unpublish(newsItemId)
CTRL -> SES : current()
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr)
CTRL -> SVC : unpublish(newsItemId, actor.adUserId)
SVC -> DB : begin transaction
SVC -> DB : State = Unpublished; IsFeatured cleared when it was set (CON-013)
SVC -> AUD : append(Action = Unpublish, ActorAdUserId = actor, OccurredAtUtc = now)
AUD -> DB : insert the audit row in the same transaction
SVC -> DB : commit
SVC --> CTRL : NewsItem (Unpublished)
CTRL --> PAGE : the list no longer carries the item
PAGE --> HR : hidden; the record stays for the audit trail

== UC-009 feature or unfeature - the flag is HR's, never a rule (FR-010) ==
HR -> PAGE : ticks or unticks [Featured]
PAGE -> CTRL : setFeatured(newsItemId, true)
CTRL -> SES : current()
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr)
CTRL -> SVC : setFeatured(newsItemId, true, actor.adUserId)
SVC -> DB : begin transaction
SVC -> DB : clearFeatured() - the previously featured row is unset
SVC -> DB : set IsFeatured on this item - at most one row holds it (CON-013)
SVC -> AUD : append(Action = Feature, ActorAdUserId = actor, OccurredAtUtc = now)
AUD -> DB : insert the audit row in the same transaction
SVC -> DB : commit
SVC --> CTRL : NewsItem
CTRL --> PAGE : the banner renders this item, or no banner when none is featured
PAGE --> HR : one banner on Home and News

note over DB
  CON-012: no delete path exists in any operation above.
  CON-013: at most one row holds IsFeatured - the partial unique
  index refuses a second one whichever transaction sets it.
  NFR-001: every audited write and its audit row commit or neither does.
  No draft state exists (FR-003) and no automatic feature rule.
end note
@enduml
```

### Use-case realization — UC-005 Read and filter news (SEQ-007)

The one news read path. Every employee reaches it; it returns published items only and zero or one featured item, and it writes nothing. The date each entry renders comes from `toLocal` of INT-010: the item is stored with a UTC instant and the screen shows the Europe/Madrid date (CON-004).

```plantuml
@startuml
title SEQ-007 - UC-005 Read and filter news: published only, newest first, zero or one featured item

actor "Employee" as EMP
participant "CLS-003\nNewsPage" as PAGE
participant "CLS-014\nNewsController" as CTRL
participant "CLS-036\nNewsFeedService\nINewsFeed" as FEED
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB

EMP -> PAGE : opens News
PAGE -> CTRL : list(category = All)
CTRL -> FEED : featured() : NewsItem
FEED -> DB : select the row where IsFeatured is true
DB --> FEED : zero or one item (CON-013)
FEED --> CTRL : NewsItem or nothing
CTRL -> FEED : list(category = All) : NewsItem list
FEED -> DB : select where State = Published, newest PublishedOn first
DB --> FEED : the published items, or none
FEED -> CLK : toLocal(publishedAtUtc) for each item\n- the date the entry renders (CON-004)
CLK --> FEED : the published date in Europe/Madrid wall-clock time
FEED --> CTRL : the items with their display date
CTRL --> PAGE : the featured item (or none) + the list
PAGE --> EMP : banner at the top when one item is featured; the list below

alt no published news exists - UC-005 A2
  PAGE --> EMP : "no news matches the filter" - the banner area is not rendered
else published items exist
  PAGE --> EMP : one entry per item: category, date, author, title, body excerpt
end

== filter by category ==
EMP -> PAGE : presses a chip - General | HR | IT | Events
PAGE -> CTRL : list(category = HR)
CTRL -> FEED : list(category = HR)
FEED -> DB : select where State = Published and Category = HR, newest first
DB --> FEED : the matching items
FEED --> CTRL : NewsItem list
CTRL --> PAGE : the filtered list - the featured banner does not change
PAGE --> EMP : the list narrowed to the chosen category

== reading one item ==
EMP -> PAGE : opens an item
PAGE -> CTRL : read(newsItemId)
CTRL -> FEED : read(newsItemId)
FEED -> DB : select the item by id where State = Published
DB --> FEED : the item, or nothing
FEED --> CTRL : NewsItem
CTRL --> PAGE : the full body
PAGE --> EMP : the item, read-only - no comment, no reaction, no edit control

== the store cannot be read - UC-005 EX2 ==
EMP -> PAGE : opens News
PAGE -> CTRL : list(category = All)
CTRL -> FEED : list(category = All)
FEED -> DB : select where State = Published
DB --> FEED : StoreUnavailable
FEED --> CTRL : StoreUnavailable
CTRL --> PAGE : "the news cannot be read now"
PAGE --> EMP : the message and no rows - a partial list is never shown

note over DB
  CON-012: an Unpublished item is never returned by this read - the
  record stays in the store for the audit trail, and no delete path
  exists. Read only: this realization writes nothing.
end note

note over CTRL
  FR-008: read-only for the employee. The [Edit], [Unpublish] and
  featured controls on this screen render for a member of the HR AD
  group only, and the controller checks again (CON-011).
  FR-010: the flag is never set by a rule - no date, no read count.
end note
@enduml
```

### Use-case realization — UC-011 Assign or clear worker category (SEQ-006)

The only write the portal makes about a person, and the only audited write whose subject is not a clocking or a news item. `CLS-028` is `ICategoryLink`; `CLS-027` is the read-only entry the card renders.

```plantuml
@startuml
title SEQ-006 - UC-011 Assign or clear worker category: the one local write about a person, audited

actor "HR staff" as HR
participant "CLS-004\nDirectoryPage" as PAGE
participant "CLS-015\nDirectoryController" as CTRL
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-028\nCategoryLinkStore\nICategoryLink" as CAT
participant "CLS-026\nDirectoryQueryService\nIPersonLookup" as DIR
participant "CLS-031\nLdapPersonDirectory" as LDAP
participant "CLS-035\nAuditedWriteService\nIAuditedWrite" as AUD
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB
participant "Active Directory\nLDAP, read-only" as AD

HR -> PAGE : searches for the worker
PAGE -> CTRL : search(criteria)
CTRL -> DIR : search(term, department, office, category)
DIR -> LDAP : one LDAP query, projected to the six attributes (CON-002)
LDAP -> AD : read the matching entries
AD --> LDAP : entries, attributes possibly empty (R001)
LDAP --> DIR : the six fields per matched user
DIR -> CAT : forUserIds(matchedAdUserIds)
CAT -> DB : select the category links for that id set
DB --> CAT : id to category, or nothing
CAT --> DIR : category per id, blank when absent (CON-009)
DIR --> CTRL : DirectoryEntry list
CTRL --> PAGE : the person cards, with the [Worker category] control
PAGE --> HR : the card, category rendered blank when none is set

== assign or clear ==
HR -> PAGE : opens [Worker category] on a card and picks a value, or picks none
PAGE -> CTRL : assign(adUserId, category) / clear(adUserId)
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor
CTRL -> CTRL : require(actor.isHr) - CON-011

alt the actor is not in the HR AD group - UC-011 A3
  CTRL --> PAGE : Refused
  PAGE --> HR : refusal, nothing written
else the value is not one of the four - UC-011 A2, CON-001
  CTRL --> PAGE : CategoryNotInClosedList
  PAGE --> HR : refusal, nothing written
else accepted
  CTRL -> CAT : assign(adUserId, category, actor.adUserId)\nor clear(adUserId, actor.adUserId)
  CAT -> DB : begin transaction
  CAT -> CLK : utcNow() : DateTimeOffset
  CLK --> CAT : occurredAtUtc
  alt assign
    CAT -> DB : upsert (adUserId, category) - two columns and nothing else (CON-016)
  else clear
    CAT -> DB : delete the link row - absent is a valid state (CON-009)
  end
  CAT -> AUD : append(AuditedType = Category, AuditedId = adUserId,\nAction = CategorySet | CategoryCleared,\nActorAdUserId = actor, OccurredAtUtc = now)
  note right of AUD
    NFR-001: a worker-category change records who and when -
    no previous value and no reason. Only a clocking correction
    carries those two fields.
  end note
  AUD -> DB : insert the audit row in the SAME open transaction
  alt both rows written
    DB --> CAT : committed
    CAT --> CTRL : CategoryLinkChanged
    CTRL -> DIR : detail(adUserId)
    DIR -> LDAP : read the six AD fields for this one user
    LDAP --> DIR : the six fields
    DIR -> CAT : forUserIds([adUserId])
    CAT -> DB : select the link just written
    DB --> CAT : the category
    CAT --> DIR : the category
    DIR --> CTRL : DirectoryEntry
    CTRL --> PAGE : the card with the new category
    PAGE --> HR : the card shows the assigned category, or blank after a clear
  else the audit row could not be written - UC-011 EX2
    DB --> AUD : failure
    AUD --> CAT : failure
    CAT -> DB : rollback
    CAT --> CTRL : AuditWriteFailed
    CTRL --> PAGE : refusal
    PAGE --> HR : the category is unchanged (R005)
  end
end

note over AD
  CON-002: the portal never writes to Active Directory. The six
  identity fields are read here and nowhere edited; the only thing
  this use case writes is the two-column link.
end note

note over DB
  CON-014: the category is written for the directory column and the
  CSV column and nothing else - it decides no access.
  CON-009: clearing leaves no row; no default value is invented.
end note
@enduml
```

### Use-case realization — UC-002 View own clocking history (SEQ-008)

The employee's own month, read from the session identity only. `CLS-013` is the controller; the design class is `CLS-019` on `INT-001`'s `ownMonth`. Four declared paths of the Use-Case Model are carried here as branches: EX1 (the store cannot be read), EX3 (a day holding more than one pair is shown as recorded), A4 (an HR actor's card header additionally renders the `[Export CSV (HR)]` control — a second entry point into UC-003's export, realized at SEQ-002 entry point B), plus the display conversion `toLocal` of INT-010 that turns the stored UTC instant into the Europe/Madrid wall-clock time the row renders.

```plantuml
@startuml
title SEQ-008 - UC-002 View own clocking history: the employee's own month, read from the session identity only

actor "Employee" as EMP
participant "CLS-002\nClockingHistoryPage" as PAGE
participant "CLS-013\nClockingHistoryController" as CTRL
participant "CLS-030\nSessionIdentityProvider\nISessionIdentity" as SES
participant "CLS-019\nClockingService\nIClockDay" as SVC
participant "CLS-020\nClockingDay" as DAY
participant "CLS-032\nCorporateClock\nICorporateClock" as CLK
database "IPortalStore\nPostgreSQL 18" as DB

EMP -> PAGE : opens Clock In/Out history
PAGE -> CTRL : ownMonth()
CTRL -> SES : current() : SessionIdentity
SES --> CTRL : actor (adUserId, sAMAccountName, isHr)
note right of SES
  CON-008: the employee whose history is read comes from the
  authenticated session only. No screen and no controller accepts
  an employee identifier from a request parameter - an employee
  cannot read another employee's month through this path.
end note
CTRL -> SVC : ownMonth(actor.adUserId, currentMonth)
SVC -> CLK : todayInMadrid() : DateOnly
CLK --> SVC : today (Europe/Madrid, CON-004)
SVC -> CLK : monthBoundary(currentMonth) : DateRange
CLK --> SVC : 00:00 first day to 23:59:59 last day, converted to UTC
SVC -> DB : select the clocking records of this employee in [fromUtc, toUtc]

alt the store cannot be read - UC-002 EX1
  DB --> SVC : StoreUnavailable
  SVC --> CTRL : StoreUnavailable
  CTRL --> PAGE : "the history cannot be read now"
  PAGE --> EMP : the message and no lines - a partial month is never presented as the month
else the store answers
  DB --> SVC : the records, or none
  SVC -> DAY : group per workDate - the effective record per day
  DAY --> SVC : ClockingDay list - DayState None | Open | Complete,\neach carrying IsCorrected true or false
  SVC -> CLK : toLocal(clockInUtc), toLocal(clockOutUtc)\nfor each day that holds a clocking
  CLK --> SVC : the recorded instants in Europe/Madrid wall-clock time (CON-004)
  SVC --> CTRL : ClockingDay list with the display times
  CTRL --> PAGE : one line per calendar day of the month

  alt the month has no clocking - UC-002 A1
    PAGE --> EMP : "the month has no clockings" - no rows, no zero row invented
  else clockings exist
    PAGE --> EMP : Date, Clock In, Clock Out (a dash when missing), Hours, Status
    alt a calendar day holds more than one pair - UC-002 EX3
      SVC -> SVC : the day's records are all kept - the last appended is the effective one
      PAGE --> EMP : the day is shown as recorded, never silently dropped
      note right of PAGE
        UC-002 EX3: a day with more than one pair is a state CON-006
        forbids. Dropping it would hide a data defect from the employee
        it concerns, so the day renders as recorded and the flag shows.
      end note
    end
  end
end

== the export control on this card - UC-002 A4, HR AD group only ==
alt the actor belongs to the HR AD group - UC-002 A4
  CTRL -> PAGE : render the [Export CSV (HR)] control in the\nclocking-history card header (UC-003 A4, FR-005)
  PAGE --> EMP : the control sits in the card header, beside the month title
  note right of PAGE
    UC-002 A4: for a member of the HR AD group the card header also
    renders [Export CSV (HR)] - a second entry point into UC-003's
    FR-005 export over the month this card names. The card's own table
    is unchanged: own clockings, current month only. The press and the
    eight-column export it produces are SEQ-002, entry point B.
    Hiding the control is not the check - CLS-013 checks actor.isHr
    again on the press (CON-011).
  end note
else the actor is an employee
  CTRL -> PAGE : no export control renders
  PAGE --> EMP : the card header shows the month title only
end

note over PAGE
  FR-004: read only. No correction control renders here - the
  employee is told to ask HR (FR-009). No self-service correction
  route exists from this screen.
end note

note over DAY
  FR-005's empty-not-zero rule applies to the display: a missing
  clock-out renders as a dash, never 0 and never 00:00. A day the
  portal holds no clocking for produces no line - the portal
  records clockings, not absences.
  DayState is None | Open | Complete only: a corrected day keeps
  its DayState and carries IsCorrected = true.
end note

note over DB
  Read only: no write path exists in this use case. CON-006: at most
  one pair per employee per calendar date, so one line per date.
end note
@enduml
```

### Coverage of the declared use cases

Each of the eleven declared use cases has a sequence diagram. The four architecturally forcing ones carry the detailed collaborations (SEQ-001, SEQ-002, SEQ-003, SEQ-004); the seven remaining carry SEQ-005 to SEQ-008. UC-003 has two entry points in SEQ-002 (SCR-06 and the HR-only control of the SCR-02 card header, UC-003 A4); UC-002 carries the render of that control in SEQ-008 (UC-002 A4).

| Use case | Volatility | Realization | Participants |
|---|---|---|---|
| UC-001 Clock in / Clock out | High | SEQ-001 | CLS-001, CLS-012, CLS-019, CLS-020, CLS-021, CLS-030, CLS-032 |
| UC-002 View own clocking history | Low | SEQ-008 | CLS-002, CLS-013, CLS-019, CLS-020, CLS-030, CLS-032 |
| UC-003 Export monthly clocking report | High | SEQ-002 | CLS-002, CLS-013, CLS-006, CLS-017, CLS-023, CLS-024, CLS-025, CLS-026, CLS-028, CLS-031, CLS-032 |
| UC-004 Correct or insert a clocking | Low | SEQ-004 | CLS-008, CLS-017, CLS-019, CLS-020, CLS-021, CLS-030, CLS-032, CLS-035 |
| UC-005 Read and filter news | Low | SEQ-007 | CLS-003, CLS-014, CLS-036, CLS-038 |
| UC-006 Publish news | Low | SEQ-005 | CLS-005, CLS-016, CLS-037, CLS-035, CLS-032, CLS-030 |
| UC-007 Edit published news | Low | SEQ-005 | CLS-010, CLS-003, CLS-016, CLS-037, CLS-035, CLS-030 |
| UC-008 Unpublish news | Low | SEQ-005 | CLS-009, CLS-003, CLS-016, CLS-037, CLS-035, CLS-030 |
| UC-009 Feature or unfeature news | Low | SEQ-005 | CLS-003, CLS-016, CLS-036, CLS-037, CLS-035, CLS-030 |
| UC-010 Search employee directory | High | SEQ-003 | CLS-004, CLS-015, CLS-026, CLS-028, CLS-031, CLS-027, CLS-029 |
| UC-011 Assign or clear worker category | Low | SEQ-006 | CLS-004, CLS-015, CLS-028, CLS-026, CLS-031, CLS-035, CLS-030, CLS-032 |

## Design Packages and Classes
### Package COMP-002 Clocking Record and COMP-003 Clocking Report

```plantuml
@startuml
title Design classes - COMP-002 Clocking Record and COMP-003 Clocking Report: the two High-volatility packages

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "COMP-002 Clocking Record - offers IClockDay" {

  interface "IClockDay" as IClockDay {
    + status(adUserId : string) : ClockingDayStatus
    + press(adUserId : string, pressId : Guid) : ClockingDayStatus
    + correct(adUserId : string, workDate : DateOnly, times : CorrectedTimes, reason : string, actorAdUserId : string) : ClockingDayStatus
    + ownMonth(adUserId : string, month : YearMonth) : ClockingDay list
  }

  class "CLS-019 ClockingService" as C019 <<service>> {
    - store : IClockingDayStore
    - audit : IAuditedWrite
    - clock : ICorporateClock
    + status(adUserId : string) : ClockingDayStatus
    + press(adUserId : string, pressId : Guid) : ClockingDayStatus
    + correct(adUserId : string, workDate : DateOnly, times : CorrectedTimes, reason : string, actorAdUserId : string) : ClockingDayStatus
    + ownMonth(adUserId : string, month : YearMonth) : ClockingDay list
  }

  class "CLS-020 ClockingDay" as C020 <<entity>> {
    + AdUserId : string
    + WorkDate : DateOnly
    + Records : ClockingRecord list
    + State : DayState
    + IsComplete : bool
    + IsOpen : bool
    + IsCorrected : bool
    + Effective() : ClockingRecord
    + Append(record : ClockingRecord) : void
  }

  class "CLS-022 PressKey" as C022 <<value>> {
    + AdUserId : string
    + WorkDate : DateOnly
    + PressId : Guid
    + Equals(other : PressKey) : bool
    + GetHashCode() : int
  }
}

package "COMP-003 Clocking Report - offers IMonthReport" {

  interface "IMonthReport" as IMonthReport {
    + month(month : YearMonth) : MonthReport
    + exportCsv(month : YearMonth) : string
  }

  class "CLS-023 MonthReportService" as C023 <<service>> {
    - store : IClockingDayStore
    - categories : ICategoryLink
    - people : IPersonLookup
    - clock : ICorporateClock
    + month(month : YearMonth) : MonthReport
    + exportCsv(month : YearMonth) : string
    - BuildRows(month : YearMonth, names : NameMap, categories : CategoryMap) : ReportRow list
  }

  class "CLS-024 MonthReport" as C024 <<entity>> {
    + Month : YearMonth
    + FromUtc : DateTimeOffset
    + ToUtc : DateTimeOffset
    + Rows : ReportRow list
  }

  class "CLS-025 ReportRow" as C025 <<value>> {
    + EmployeeId : string
    + FullName : string
    + WorkerCategory : WorkerCategory
    + Date : DateOnly
    + ClockIn : string
    + ClockOut : string
    + HoursWorked : string
    + Corrected : string
    + ToCsvLine() : string
  }
}

interface "IClockingDayStore" as STORE <<repository>> {
  + loadDay(adUserId : string, workDate : DateOnly) : ClockingRecord list
  + append(record : ClockingRecord) : ClockingRecord
  + loadMonth(fromUtc : DateTimeOffset, toUtc : DateTimeOffset) : ClockingRecord list
}

package "COMP-008 Portal Data Store - the stored record" {

  class "CLS-021 ClockingRecord" as C021 <<data class>> {
    + ClockingId : Guid
    + AdUserId : string
    + WorkDate : DateOnly
    + PressId : Guid
    + ClockInUtc : DateTimeOffset
    + ClockOutUtc : DateTimeOffset
    + Source : ClockingSource
    + RecordedBy : string
    + RecordedAtUtc : DateTimeOffset
    + PreviousValue : string
    + Reason : string
  }
}

enum "CLS-029 WorkerCategory" as WC {
  FullTime
  PartTime
  Contractor
  Intern
}

enum "DayState" as DayState {
  None
  Open
  Complete
}

enum "ClockingSource" as Src {
  Employee
  HrCorrection
  HrInsertion
}

IClockDay <|.. C019
IMonthReport <|.. C023
C019 --> C020 : loads and appends through
C020 "1" *-- "0..*" C021 : holds
C019 ..> C022 : accepts one press keyed by
C019 ..> STORE : loads and appends through
C023 --> C024 : builds
C024 "1" *-- "1..*" C025 : holds
C023 ..> STORE : reads the month once, not per day
C021 ..> Src
C020 ..> DayState
C025 ..> WC

note right of C021
  CON-010: no update and no delete operation exists on this
  class. A correction appends a record; the day reads the last
  appended one as the effective record.
  CON-006: the unique key (AdUserId, WorkDate, PressId) is a
  store index - a repeat of the insert returns the stored row.
  ClockOutUtc and Reason are null where they do not apply.
end note

note right of C025
  FR-005, the eight cells in this order and not re-orderable.
  ClockOut and HoursWorked are empty strings when the clock-out
  is missing - never "0" and never "00:00".
  HoursWorked is computed from the recorded instants, not from
  the minute-rounded ClockIn/ClockOut strings.
end note

note bottom of WC
  CON-001: exactly four values, closed - not configurable, no
  screen creates or renames one, no fifth value without a CR.
  CON-014: descriptive only - shown and filtered in the directory
  and a column of the export; it drives no access decision.
end note

note bottom of C023
  NFR-002: the names are resolved in one query per export, the
  month is read in one query, and no per-row lookup exists.
end note
@enduml
```

### Package COMP-005 Directory and Person Identity, COMP-007 Access Guard, COMP-009 Corporate Clock

```plantuml
@startuml
title Design classes - COMP-005 Directory and Person Identity, COMP-007 Access Guard, COMP-009 Corporate Clock

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "COMP-005 Directory and Person Identity - offers IPersonLookup and ICategoryLink" {

  interface "IPersonLookup" as IPersonLookup {
    + search(term : string, department : string, office : string, category : WorkerCategory) : DirectoryEntry list
    + detail(adUserId : string) : DirectoryEntry
    + resolveNames(adUserIds : string list) : NameMap
  }

  interface "ICategoryLink" as ICategoryLink {
    + forUserIds(adUserIds : string list) : CategoryMap
    + assign(adUserId : string, category : WorkerCategory, actorAdUserId : string) : void
    + clear(adUserId : string, actorAdUserId : string) : void
  }

  class "CLS-026 DirectoryQueryService" as C026 <<service>> {
    - directory : IPersonDirectory
    - categories : ICategoryLink
    + search(term : string, department : string, office : string, category : WorkerCategory) : DirectoryEntry list
    + detail(adUserId : string) : DirectoryEntry
    + resolveNames(adUserIds : string list) : NameMap
  }

  class "CLS-031 LdapPersonDirectory" as C031 <<adapter>> {
    + search(term : string, department : string, office : string) : DirectoryEntry list
    + read(adUserId : string) : DirectoryEntry
    + resolveNames(adUserIds : string list) : NameMap
  }

  class "CLS-027 DirectoryEntry" as C027 <<value>> {
    + AdUserId : string
    + Name : string
    + JobTitle : string
    + Department : string
    + Office : string
    + Email : string
    + Extension : string
    + Category : WorkerCategory
  }

  class "CLS-028 CategoryLinkStore" as C028 <<service>> {
    - store : ICategoryLinkStore
    - audit : IAuditedWrite
    - clock : ICorporateClock
    + forUserIds(adUserIds : string list) : CategoryMap
    + assign(adUserId : string, category : WorkerCategory, actorAdUserId : string) : void
    + clear(adUserId : string, actorAdUserId : string) : void
  }
}

package "COMP-007 Access Guard - offers ISessionIdentity" {

  interface "ISessionIdentity" as ISessionIdentity {
    + current() : SessionIdentity
  }

  class "CLS-030 SessionIdentityProvider" as C030 <<service>> {
    + current() : SessionIdentity
  }

  class "CLS-033 SessionIdentity" as C033 <<value>> {
    + AdUserId : string
    + sAMAccountName : string
    + IsHr : bool
  }
}

package "COMP-009 Corporate Clock - offers ICorporateClock" {

  interface "ICorporateClock" as ICorporateClock {
    + utcNow() : DateTimeOffset
    + todayInMadrid() : DateOnly
    + monthBoundary(month : YearMonth) : DateRange
    + toUtc(local : DateTime, date : DateOnly) : DateTimeOffset
    + toLocal(instant : DateTimeOffset) : DateTime
  }

  class "CLS-032 CorporateClock" as C032 <<service>> {
    + utcNow() : DateTimeOffset
    + todayInMadrid() : DateOnly
    + monthBoundary(month : YearMonth) : DateRange
    + toUtc(local : DateTime, date : DateOnly) : DateTimeOffset
    + toLocal(instant : DateTimeOffset) : DateTime
  }
}

interface "IPersonDirectory" as PDIR <<adapter port>> {
  + search(term : string, department : string, office : string) : DirectoryEntry list
  + read(adUserId : string) : DirectoryEntry
  + resolveNames(adUserIds : string list) : NameMap
}

interface "ICategoryLinkStore" as CATSTORE <<repository>> {
  + selectFor(adUserIds : string list) : CategoryMap
  + upsert(adUserId : string, category : WorkerCategory) : void
  + delete(adUserId : string) : void
}

interface "IAuditedWrite" as IAUD <<gateway>> {
  + append(entry : AuditEntry) : AuditEntry
}

IPersonLookup <|.. C026
ICategoryLink <|.. C028
ISessionIdentity <|.. C030
ICorporateClock <|.. C032
C026 --> PDIR : one live read per search
C026 --> C028 : joins the category in one query
C026 --> C027 : returns
PDIR <|.. C031
C031 ..> C027 : projects exactly the six attributes
C028 ..> CATSTORE : two columns, keyed by the AD user id
C028 ..> IAUD : appends its audit row in the same transaction
C032 ..> C032 : owns UTC now and the Madrid month boundary

note right of C027
  CON-002: the six AD-sourced fields have no local home and no
  operation of this class changes one of them. R001: a field AD
  holds empty is held as an empty string - never filled from a copy.
end note

note right of C031
  Stateless: no cache, no local copy, no write operation (CON-002).
  One query per search, filtered server-side, projected to the six
  attributes and paged - the shape that keeps the page load inside
  3 seconds (NFR-002, R006).
end note

note right of C028
  CON-016: the store behind this class holds the AD user id and the
  category - two columns and nothing else. Absent is a valid state,
  no default value is substituted (CON-009). Every write appends its
  audit row through IAuditedWrite in the same transaction (NFR-001).
end note

note bottom of C033
  CON-003, CON-008, CON-011: resolved once at OIDC sign-in from the
  authenticated session and the AD group membership. No operation
  accepts an identity from a request parameter, and no operation reads
  the worker category to decide access (CON-014).
end note
@enduml
```

### Package COMP-004 News Publishing, COMP-006 Audit Trail, COMP-008 Portal Data Store

```plantuml
@startuml
title Design classes - COMP-004 News Publishing, COMP-006 Audit Trail, COMP-008 Portal Data Store

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "COMP-004 News Publishing - offers INewsFeed and INewsEditorial" {

  interface "INewsFeed" as INewsFeed {
    + list(category : NewsCategory) : NewsItem list
    + featured() : NewsItem
    + read(newsItemId : Guid) : NewsItem
  }

  interface "INewsEditorial" as INewsEditorial {
    + publish(item : NewsDraft, featured : bool, actorAdUserId : string) : NewsItem
    + edit(newsItemId : Guid, item : NewsDraft, featured : bool, actorAdUserId : string) : NewsItem
    + unpublish(newsItemId : Guid, actorAdUserId : string) : NewsItem
    + setFeatured(newsItemId : Guid, flag : bool, actorAdUserId : string) : NewsItem
  }

  class "CLS-036 NewsFeedService" as C036 <<service>> {
    - store : INewsStore
    - clock : ICorporateClock
    + list(category : NewsCategory) : NewsItem list
    + featured() : NewsItem
    + read(newsItemId : Guid) : NewsItem
  }

  class "CLS-037 NewsEditorialService" as C037 <<service>> {
    - store : INewsStore
    - audit : IAuditedWrite
    - clock : ICorporateClock
    + publish(item : NewsDraft, featured : bool, actorAdUserId : string) : NewsItem
    + edit(newsItemId : Guid, item : NewsDraft, featured : bool, actorAdUserId : string) : NewsItem
    + unpublish(newsItemId : Guid, actorAdUserId : string) : NewsItem
    + setFeatured(newsItemId : Guid, flag : bool, actorAdUserId : string) : NewsItem
  }

  class "CLS-038 NewsItem" as C038 <<entity>> {
    + NewsItemId : Guid
    + Title : string
    + Body : string
    + PublishedOn : DateOnly
    + Category : NewsCategory
    + State : NewsState
    + IsFeatured : bool
    + AuthorAdUserId : string
    + PublishedAtUtc : DateTimeOffset
  }
}

package "COMP-006 Audit Trail - offers IAuditedWrite" {

  interface "IAuditedWrite" as IAW {
    + append(entry : AuditEntry) : AuditEntry
  }

  class "CLS-035 AuditedWriteService" as C035 <<service>> {
    - store : IAuditStore
    + append(entry : AuditEntry) : AuditEntry
  }

  class "CLS-034 AuditEntry" as C034 <<value>> {
    + AuditId : Guid
    + AuditedType : AuditedType
    + AuditedId : Guid
    + Action : AuditAction
    + ActorAdUserId : string
    + OccurredAtUtc : DateTimeOffset
    + PreviousValue : string
    + Reason : string
  }
}

package "COMP-008 Portal Data Store - the transactional handle" {

  interface "IPortalStore" as IPORTAL {
    + inTransaction<TResult>(work : Func<IPortalSession, TResult>) : TResult
  }

  class "CLS-039 PortalDataStore" as C039 <<repository>> {
    + inTransaction<TResult>(work : Func<IPortalSession, TResult>) : TResult
  }
}

interface "INewsStore" as NEWSSTORE <<repository>> {
  + listPublished(category : NewsCategory) : NewsItem list
  + featured() : NewsItem
  + read(newsItemId : Guid) : NewsItem
  + insert(item : NewsItem) : NewsItem
  + update(item : NewsItem) : NewsItem
  + clearFeatured() : void
}

interface "IAuditStore" as AUDSTORE <<repository>> {
  + insert(entry : AuditEntry) : AuditEntry
}

enum "NewsCategory" as NC {
  General
  HR
  IT
  Events
}

enum "NewsState" as NS {
  Published
  Unpublished
}

INewsFeed <|.. C036
INewsEditorial <|.. C037
IAuditedWrite <|.. C035
C036 --> NEWSSTORE : reads published only, newest first
C037 --> NEWSSTORE : writes in one transaction
C037 ..> IAW : publishes, edits, unpublishes and features - each with its audit row
C037 ..> C038 : creates and updates
C035 ..> AUDSTORE : inserts the audit row
C035 ..> IPORTAL : runs inside the caller's open transaction
C037 ..> IPORTAL
C036 ..> C038
C038 ..> NC
C038 ..> NS

note right of C038
  CON-012: no delete operation exists. Unpublish sets State =
  Unpublished and keeps the record. CON-013: at most one row holds
  IsFeatured - enforced by a partial unique index in the store, not
  by a check in this class. FR-010: the flag is never set by a rule.
end note

note right of C035
  The only way an audit row is written (NFR-001). It runs inside the
  caller's open transaction, so the audited write and its audit row
  commit or neither does (R005). No interceptor, no queue, no trigger.
end note

note bottom of C034
  PreviousValue and Reason are populated for the clocking correction
  only - NFR-001 names five audited writes and only one carries them.
  No in-portal audit view screen exists and none is designed; the
  trail is read directly from the database.
end note

note bottom of C039
  Holds the invariants a race could break: the unique key on
  (AdUserId, WorkDate, PressId), the two partial unique indexes over
  source = employee for the day's pair (at most one open and one
  completed employee row per day, CON-006) - HR-appended rows are
  unbounded by design (CON-010) - and the partial unique index over
  IsFeatured. inTransaction opens, commits and rolls back the unit of
  work; no caller commits by hand (NFR-001, R005).
  NFR-004: PostgreSQL 18, explicit parameterised SQL.
end note
@enduml
```

### Package organization

```plantuml
@startuml
title Design Model organization - packages, layer boundaries and the direction every dependency runs

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

class "Boundary classes\nCLS-001..CLS-011" as WEB_B <<boundary>>
class "Controllers\nCLS-012..CLS-018" as WEB_C <<controller>>
class "COMP-002 Clocking Record\nCLS-019..CLS-022\nIClockDay" as P002 <<package>>
class "COMP-003 Clocking Report\nCLS-023..CLS-025\nIMonthReport" as P003 <<package>>
class "COMP-004 News Publishing\nCLS-036..CLS-038\nINewsFeed, INewsEditorial" as P004 <<package>>
class "COMP-005 Directory and Person Identity\nCLS-026..CLS-029, CLS-031\nIPersonLookup, ICategoryLink" as P005 <<package>>
class "COMP-006 Audit Trail\nCLS-034, CLS-035\nIAuditedWrite" as P006 <<package>>
class "COMP-007 Access Guard\nCLS-030, CLS-033\nISessionIdentity" as P007 <<package>>
class "COMP-008 Portal Data Store\nCLS-039\nIPortalStore" as P008 <<package>>
class "COMP-009 Corporate Clock\nCLS-032\nICorporateClock" as P009 <<package>>
class "Active Directory\nLDAP read-only, never written" as AD <<external>>
class "Keycloak\nOIDC provider" as KC <<external>>
class "PostgreSQL 18\nNFR-004" as PG <<external>>

WEB_B --> WEB_C : delegates every rule
WEB_C ..> P002 : IClockDay
WEB_C ..> P003 : IMonthReport
WEB_C ..> P004 : INewsFeed, INewsEditorial
WEB_C ..> P005 : IPersonLookup, ICategoryLink
WEB_C ..> P007 : ISessionIdentity

P002 ..> P005 : IPersonLookup - the name of an employee
P002 ..> P006 : IAuditedWrite - the correction
P002 ..> P008 : IPortalStore
P002 ..> P009 : ICorporateClock
P003 ..> P005 : IPersonLookup, ICategoryLink
P003 ..> P008 : IPortalStore
P003 ..> P009 : ICorporateClock
P004 ..> P006 : IAuditedWrite
P004 ..> P008 : IPortalStore
P004 ..> P009 : ICorporateClock
P005 ..> P006 : IAuditedWrite
P005 ..> P008 : IPortalStore
P005 ..> AD : LDAP read-only, no write
P006 ..> P008 : IPortalStore
P007 ..> P005 : IPersonLookup
P007 ..> KC : OIDC sign-in
P008 ..> PG : Npgsql 11.0.0, explicit SQL

note bottom of WEB_C
  No controller holds a rule of its own: it resolves the actor
  and delegates to the subsystem interface named in the SAD.
  Identity is never taken from a request parameter (CON-003, CON-008).
end note

note bottom of P005
  The boundary around a person is one package: the live LDAP read
  and the one local link (CON-016). Splitting them would put the
  link on the far side of a boundary from the AD user id it keys on.
end note

note bottom of P008
  The only package that references Npgsql, so no subsystem opens
  its own connection. The invariants are indexes here, not checks
  in the classes above (CON-006, CON-010, CON-013).
end note
@enduml
```

### Design classes and where they live

| Design class | Package | Implements / offers | Realizes |
|---|---|---|---|
| CLS-019 ClockingService | COMP-002 | `IClockDay` | UC-001, UC-004 |
| CLS-020 ClockingDay | COMP-002 | entity | UC-001, UC-002, UC-004 |
| CLS-021 ClockingRecord | COMP-008 | data class, appended only | UC-001, UC-004 |
| CLS-022 PressKey | COMP-002 | value, the store's unique key | UC-001 |
| CLS-023 MonthReportService | COMP-003 | `IMonthReport` | UC-003 |
| CLS-024 MonthReport | COMP-003 | entity | UC-003 |
| CLS-025 ReportRow | COMP-003 | value, the eight FR-005 cells | UC-003 |
| CLS-026 DirectoryQueryService | COMP-005 | `IPersonLookup` | UC-010, UC-003 |
| CLS-027 DirectoryEntry | COMP-005 | value, six AD fields + category | UC-010 |
| CLS-028 CategoryLinkStore | COMP-005 | `ICategoryLink` | UC-011, UC-010, UC-003 |
| CLS-029 WorkerCategory | COMP-005 | enumeration, four values | UC-010, UC-011, UC-003 |
| CLS-030 SessionIdentityProvider | COMP-007 | `ISessionIdentity` | the session precondition of every UC |
| CLS-031 LdapPersonDirectory | COMP-005 | `IPersonDirectory` adapter | UC-010, UC-003 |
| CLS-032 CorporateClock | COMP-009 | `ICorporateClock` | UC-001, UC-002, UC-003, UC-004 |
| CLS-033 SessionIdentity | COMP-007 | value, identity + HR level | the session precondition of every UC |
| CLS-034 AuditEntry | COMP-006 | value, the audit row | UC-004, UC-006 – UC-009, UC-011 |
| CLS-035 AuditedWriteService | COMP-006 | `IAuditedWrite` | UC-004, UC-006 – UC-009, UC-011 |
| CLS-036 NewsFeedService | COMP-004 | `INewsFeed` | UC-005, UC-009 |
| CLS-037 NewsEditorialService | COMP-004 | `INewsEditorial` | UC-006, UC-007, UC-008, UC-009 |
| CLS-038 NewsItem | COMP-004 | entity | UC-005 – UC-009 |
| CLS-039 PortalDataStore | COMP-008 | `IPortalStore` | every UC that touches the store |

No design class exists that is not reachable from an analysis class above, and every analysis class above has at least one design class. Package dependencies run from the web surface inward and never the reverse; every one crosses an interface.

## Interface Contracts
The ten subsystem-boundary interfaces the architecture baselined, restated at the design level: each operation's signature, its precondition and what it guarantees afterwards. An interface here is a compile-time contract — a caller outside the offering subsystem may reach it and no other member of that subsystem.

`INT-001` – `INT-010` number the ten contracts; they are the interfaces the Software Architecture Document named as `IClockDay`, `IMonthReport`, `INewsFeed`, `INewsEditorial`, `IPersonLookup`, `ICategoryLink`, `IAuditedWrite`, `ISessionIdentity`, `IPortalStore` and `ICorporateClock`.

```plantuml
@startuml
title Interface contracts - the ten subsystem boundary interfaces and the class of each subsystem that implements one

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

interface "INT-001 IClockDay\nCOMP-002" as I1
interface "INT-002 IMonthReport\nCOMP-003" as I2
interface "INT-003 INewsFeed\nCOMP-004" as I3
interface "INT-004 INewsEditorial\nCOMP-004" as I4
interface "INT-005 IPersonLookup\nCOMP-005" as I5
interface "INT-006 ICategoryLink\nCOMP-005" as I6
interface "INT-007 IAuditedWrite\nCOMP-006" as I7
interface "INT-008 ISessionIdentity\nCOMP-007" as I8
interface "INT-009 IPortalStore\nCOMP-008" as I9
interface "INT-010 ICorporateClock\nCOMP-009" as I10

class "CLS-012..CLS-017\ncontrollers\nCOMP-001" as WEB <<consumer>>
class "CLS-019 ClockingService" as S19
class "CLS-023 MonthReportService" as S23
class "CLS-036 NewsFeedService" as S36
class "CLS-037 NewsEditorialService" as S37
class "CLS-026 DirectoryQueryService" as S26
class "CLS-028 CategoryLinkStore" as S28
class "CLS-035 AuditedWriteService" as S35
class "CLS-030 SessionIdentityProvider" as S30
class "CLS-039 PortalDataStore" as S39
class "CLS-032 CorporateClock" as S32

WEB ..> I1
WEB ..> I2
WEB ..> I3
WEB ..> I4
WEB ..> I5
WEB ..> I6
WEB ..> I8
I1 <|.. S19
I2 <|.. S23
I3 <|.. S36
I4 <|.. S37
I5 <|.. S26
I6 <|.. S28
I7 <|.. S35
I8 <|.. S30
I9 <|.. S39
I10 <|.. S32

S19 ..> I5
S19 ..> I7
S19 ..> I9
S19 ..> I10
S23 ..> I5
S23 ..> I6
S23 ..> I9
S23 ..> I10
S36 ..> I9
S36 ..> I10
S26 ..> I6
S28 ..> I7
S28 ..> I9
S37 ..> I7
S37 ..> I9

note bottom of I7
  INT-007 is implemented by CLS-035 and called only inside a
  transaction the caller opened on I9 (NFR-001, R005).
end note

note bottom of I9
  One unit of work per audited write: inTransaction(work) opens
  the transaction, commits when the work returns and rolls back
  when it throws. The begin, commit and rollback steps a
  realization draws are the boundaries of this one call.
end note

note bottom of I10
  toLocal is the display conversion every rendering path reaches:
  CLS-023 in SEQ-002 (the ClockIn and ClockOut export cells),
  CLS-036 in SEQ-007 (the news date each entry renders) and
  CLS-019 in SEQ-008 (the employee's own month).
end note
@enduml
```

### Interface contracts — operations, preconditions, postconditions

| Interface | Operation | Precondition | Postcondition |
|---|---|---|---|
| INT-001 `IClockDay` | `status(adUserId) : ClockingDayStatus` | `adUserId` is the session actor's (INT-008); the caller is authenticated | Returns the day state for the actor's Europe/Madrid calendar date: `None`, `Open` or `Complete`; read only |
| INT-001 `IClockDay` | `press(adUserId, pressId : Guid) : ClockingDayStatus` | `pressId` was generated by the caller — the clocking card, once per press — and posted with the press; the server mints none and the caller carries the same value unchanged across every retry (R003); `adUserId` is the session actor's | Exactly one `ClockingRecord` exists for (adUserId, workDate, pressId). A repeat returns the stored row and creates none. The recorded time is server UTC at the first accepted request. A press on a complete day is refused — CON-006 |
| INT-001 `IClockDay` | `correct(adUserId, workDate, times, reason, actorAdUserId) : ClockingDayStatus` | `actorAdUserId` is a member of the HR AD group (CON-011); `reason` is non-blank; `times` are in Europe/Madrid and break no day shape (CON-006) | One `ClockingRecord` with `Source = HrCorrection` is appended and one `AuditEntry` written in the same transaction, or neither. The earlier record is untouched — CON-010 |
| INT-001 `IClockDay` | `ownMonth(adUserId, month) : ClockingDay list` | `adUserId` is the session actor's | One `ClockingDay` per calendar date of the month that holds at least one clocking; no row for a day with none. Each day carries its `DayState` (`None` / `Open` / `Complete`) and `IsCorrected` |
| INT-002 `IMonthReport` | `month(month : YearMonth) : MonthReport` | caller is in the HR AD group (CON-011) | One row per employee per day that holds at least one clocking within the Europe/Madrid month bound from INT-010; read only |
| INT-002 `IMonthReport` | `exportCsv(month) : string` | as above; Active Directory is reachable for the `FullName` resolution | Exactly eight columns in the FR-005 order; `ClockOut` and `HoursWorked` empty — never zero — when the clock-out is missing; `Corrected = Y` where HR touched the day, `N` otherwise; the month boundary is Europe/Madrid (CON-004) and the `ClockIn` and `ClockOut` cells come from INT-010 `toLocal` |
| INT-003 `INewsFeed` | `list(category) : NewsItem list` | caller is authenticated | Published items only, newest-first by `PublishedOn`, optionally narrowed to one category; an unpublished item is never returned (CON-012) |
| INT-003 `INewsFeed` | `featured() : NewsItem` | caller is authenticated | Zero or one item — never two (CON-013) |
| INT-003 `INewsFeed` | `read(newsItemId) : NewsItem` | caller is authenticated | The published item, or nothing when it is unpublished or unknown |
| INT-004 `INewsEditorial` | `publish(item, featured, actorAdUserId) : NewsItem` | `actorAdUserId` in the HR AD group; title, body, date and category present | The item is stored `Published` with author and timestamp, and its audit row is written in the same transaction; `featured = true` unsets any previous featured item in the same transaction (CON-013) |
| INT-004 `INewsEditorial` | `edit(newsItemId, item, featured, actorAdUserId) : NewsItem` | as above; the item is published | The item is updated in place with its state still `Published`; one audit row is written; the earlier values survive in the audit trail (FR-003) |
| INT-004 `INewsEditorial` | `unpublish(newsItemId, actorAdUserId) : NewsItem` | `actorAdUserId` in the HR AD group | `State = Unpublished`; the record stays; if it was featured the flag is cleared and no other item is promoted (CON-012, CON-013) |
| INT-004 `INewsEditorial` | `setFeatured(newsItemId, flag, actorAdUserId) : NewsItem` | `actorAdUserId` in the HR AD group | At most one row holds `IsFeatured` after the call, whichever item carried it before; one audit row is written (CON-013) |
| INT-005 `IPersonLookup` | `search(term, department, office, category) : DirectoryEntry list` | caller is authenticated | One live LDAP read per call, filtered server-side, projected to the six AD attributes, paged; no local copy and no cache is written; an attribute AD holds empty is returned empty (CON-002, R001); the category filter narrows the result and decides no access (CON-014) |
| INT-005 `IPersonLookup` | `detail(adUserId) : DirectoryEntry` | caller is authenticated | The six AD fields plus the joined category for one user id; no write path exists |
| INT-005 `IPersonLookup` | `resolveNames(adUserIds) : NameMap` | caller is authenticated | The name of each id in one LDAP query, for the export; a missing id is absent from the map, never invented |
| INT-006 `ICategoryLink` | `forUserIds(adUserIds) : CategoryMap` | caller is authenticated | The category per id in one store query; an id with no link is absent from the map — absent is a valid state (CON-009) |
| INT-006 `ICategoryLink` | `assign(adUserId, category, actorAdUserId) : void` | `actorAdUserId` in the HR AD group; `category` is one of the four values (CON-001) | The two-column link is upserted and one audit row (who, when) is written in the same transaction; nothing is written to Active Directory (CON-002, CON-016) |
| INT-006 `ICategoryLink` | `clear(adUserId, actorAdUserId) : void` | `actorAdUserId` in the HR AD group | The link row is removed and one audit row is written in the same transaction; no default value is substituted (CON-009) |
| INT-007 `IAuditedWrite` | `append(entry : AuditEntry) : AuditEntry` | the caller holds an open `IPortalStore` transaction | Exactly one audit row is inserted in that transaction; on failure the caller's transaction rolls back — the audited write does not land. The only way an audit row is written (NFR-001, R005) |
| INT-008 `ISessionIdentity` | `current() : SessionIdentity` | an authenticated OIDC session exists (CON-003) | Returns `AdUserId`, `sAMAccountName` and `IsHr` as resolved at sign-in from AD group membership; the identity is never read from a request parameter (CON-008, CON-011) |
| INT-009 `IPortalStore` | `inTransaction(work) : TResult` — the work is handed the open `IPortalSession` | — | One unit of work over the four stored records: the transaction opens when `inTransaction` is entered, commits when the work returns and rolls back when it throws — the `begin transaction`, `commit` and `rollback` steps a realization draws are the three boundaries of this one call, and the caller supplies only the work. Inside the unit of work the store is reached through the `IPortalSession` it is handed; no caller holds a connection, a commit or a rollback of its own (NFR-001, R005). The invariants are indexes in the store: the unique key on (AdUserId, WorkDate, PressId), the day-pair key, and the partial unique index over `IsFeatured`. A violation is refused, not repaired (CON-006, CON-013, R003) |
| INT-010 `ICorporateClock` | `utcNow() : DateTimeOffset`, `todayInMadrid() : DateOnly`, `monthBoundary(month) : DateRange`, `toUtc(local, date) : DateTimeOffset`, `toLocal(instant) : DateTime` | — | Every date and instant the portal stores or displays comes through this contract: UTC at the store, the Europe/Madrid calendar date and month boundary at the edges (CON-004). `toLocal` is the display conversion — the UTC instant turned into the Europe/Madrid wall-clock time a screen or an export cell renders, reached by SEQ-002, SEQ-007 and SEQ-008. No class calls a date function or a timezone conversion directly |

### Where each interface is called from

| Interface | Called by | Never called by |
|---|---|---|
| INT-001 `IClockDay` | CLS-012 ClockingController, CLS-013 ClockingHistoryController, CLS-017 ClockingReportController | CLS-001, CLS-006 itself — the boundary class holds no rule |
| INT-002 `IMonthReport` | CLS-017 ClockingReportController | a class outside COMP-001 |
| INT-003 `INewsFeed`, INT-004 `INewsEditorial` | CLS-014 NewsController, CLS-016 PublishNewsController | CLS-003, CLS-005, CLS-010 directly |
| INT-005 `IPersonLookup`, INT-006 `ICategoryLink` | CLS-015 DirectoryController; INT-005 also from CLS-019, CLS-023 and CLS-026, INT-006 from CLS-023 and CLS-026 | CLS-031 directly — the adapter is reached through its port only |
| INT-007 `IAuditedWrite` | CLS-019, CLS-028, CLS-037 | the web surface — no controller writes an audit row itself |
| INT-008 `ISessionIdentity` | every controller | no class reads an identity from a request parameter |
| INT-009 `IPortalStore` | CLS-019, CLS-023, CLS-028, CLS-035, CLS-036, CLS-037, and the store adapters CLS-039 owns (`IClockingDayStore`, `INewsStore`, `IAuditStore`, `ICategoryLinkStore`) | the web surface — no controller opens a transaction |
| INT-010 `ICorporateClock` | CLS-019, CLS-023, CLS-028, CLS-036, CLS-037 — `toLocal` from CLS-023 (SEQ-002, the `ClockIn` and `ClockOut` export cells), CLS-036 (SEQ-007, the news date an entry renders) and CLS-019 (SEQ-008, the employee's own month) | any class that calls `DateTime.Now` or a timezone conversion directly |

## Persistent Data Classes
The persistence of the Cuba Corp Portal: four stored records in PostgreSQL 18 (NFR-004), reached through `IPortalStore` with explicit parameterised SQL — no object-relational mapper sits over them (ADR: persistence is PostgreSQL 18 read through Npgsql with explicit SQL). The Data Model artifact is not produced: the Development Case §5.2 trigger (data-centric system OR >10 entities OR data-migration in scope) is recorded NOT FIRED, and this section carries the whole persistence design.

Four tables, `TBL-001`–`TBL-004`. No table exists for an employee: the six directory fields have no local home (CON-002) and the portal stores AD user id → worker category and nothing else about a person (CON-016). No migration from a prior schema exists — this is the first schema the portal has.

### Persistent data classes and the mechanism chain

| Analysis mechanism | Design mechanism — pattern and the properties the store must hold | Implementation mechanism |
|---|---|---|
| Objects must survive between sessions | Repository per stored record behind `IPortalStore` (`INT-009`); a normalised relational schema at 3NF; every declared invariant expressed as an index or a constraint of the store, not as a check in the caller; one transaction per audited write | PostgreSQL 18 (NFR-004), Npgsql 11.0.0, explicit parameterised SQL |
| A person's identity lives outside the portal | No table maps an employee. `TBL-004` holds two columns keyed by the AD user id; the other six fields are read live over LDAP per request and never written to the store | Active Directory over LDAPS, read-only (CON-002) |
| The audit trail must exist for compliance | Append-only `TBL-002`, written only through `IAuditedWrite` inside the caller's open transaction; no update and no delete path exists on it, and no in-portal read of it is designed | the PostgreSQL transaction of the audited write |

Normalisation. The schema is at 3NF with one documented exception: `TBL-001` keeps a store-only `append_seq` identity column that is not a domain attribute. It exists to make "the effective record of a day is the last appended one" (CON-010) deterministic — without it two appended rows recorded in the same instant have no defined order. It is never exposed on `CLS-021 ClockingRecord`. No other denormalisation is made: nothing is pre-computed for the export, because the FR-005 `HoursWorked` value is computed from the recorded instants at read time and never stored (FR-005 requires it from the recorded times, not from the minute-rounded display values).

### Physical schema — the four tables

```plantuml
@startuml
title Physical schema - the four stored records of the Cuba Corp Portal (PostgreSQL 18, NFR-004)

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "COMP-008 Portal Data Store - TBL-001 to TBL-004" {

  class "TBL-001 clocking_record" as T1 <<table>> {
    + clocking_id : uuid <<PK>>
    + append_seq : bigint <<identity, the append order of the store>>
    + ad_user_id : text <<NN, sAMAccountName, CON-008>>
    + work_date : date <<NN, Europe/Madrid calendar date, CON-006>>
    + press_id : uuid <<null on an HR row, the press key, R003>>
    + clock_in_utc : timestamptz <<NN, UTC, CON-004>>
    + clock_out_utc : timestamptz <<null means the clock-out is missing>>
    + source : text <<NN, Employee, HrCorrection, HrInsertion>>
    + recorded_by : text <<NN, the ad_user_id of the actor>>
    + recorded_at_utc : timestamptz <<NN>>
    + previous_value : text <<null, a correction only, NFR-001>>
    + reason : text <<null, an HR row only, free text>>
  }

  class "TBL-002 audit_record" as T2 <<table>> {
    + audit_id : uuid <<PK>>
    + audited_type : text <<NN, News, Clocking, Category>>
    + audited_id : text <<NN, a clocking id, a news id, or an AD user id>>
    + action : text <<NN, one of eight, matched to the type>>
    + actor_ad_user_id : text <<NN, who, NFR-001>>
    + occurred_at_utc : timestamptz <<NN, when, NFR-001>>
    + previous_value : text <<null, a clocking correction only>>
    + reason : text <<null, a clocking row only, free text>>
  }

  class "TBL-003 news_item" as T3 <<table>> {
    + news_item_id : uuid <<PK>>
    + title : text <<NN, non-blank>>
    + body : text <<NN, non-blank>>
    + published_on : date <<NN, the news date, FR-011>>
    + category : text <<NN, General, HR, IT, Events>>
    + state : text <<NN, Published, Unpublished, CON-012>>
    + is_featured : boolean <<NN, default false, CON-013>>
    + author_ad_user_id : text <<NN>>
    + published_at_utc : timestamptz <<NN, written once at publish>>
  }

  class "TBL-004 worker_category_link" as T4 <<table>> {
    + ad_user_id : text <<PK, the AD user id>>
    + category : text <<NN, Full-time, Part-time, Contractor, Intern>>
  }
}

T1 ..> T2 : an appended HR row is co-written with its audit row
T3 ..> T2 : publish, edit, unpublish, feature - no FK
T4 ..> T2 : assign or clear - no FK

note right of T1
  APPEND ONLY (CON-010): no UPDATE and no DELETE exists.
  The effective row of a day is the greatest append_seq for
  (ad_user_id, work_date); every earlier row stands.
  CON-006 is held by two partial unique indexes - at most
  one open and one completed employee row per day.
  R003 is held by ux_clocking_press.
  No FK joins these four tables.
end note

note right of T4
  Two columns and nothing else (CON-016). No name, no email,
  no department: the portal resolves those from Active
  Directory at the moment it shows them (CON-002).
  A worker with no row has no category - no default (CON-009).
end note

note bottom of T2
  Exactly five audited writes exist; only a clocking correction
  carries previous_value and reason (NFR-001). The row is written
  in the same transaction as its subject, so referential integrity
  here is transactional, not declarative - the subject is
  polymorphic and a category link is deleted on clear (CON-009).
  Read ad hoc from the database - no in-portal audit screen exists.
end note

note bottom of T3
  CON-012: no DELETE exists - unpublish sets state.
  CON-013: ux_news_featured is a partial unique index over
  is_featured, so at most one row can hold it at any instant.
end note
@enduml
```

**TBL-001 clocking_record** — one appended clocking record. `CLS-021`. Never updated in place, never deleted (CON-010): an HR correction or insertion appends a row and the earlier rows stand. `work_date` is the Europe/Madrid calendar date the pair belongs to, written once at insert (CON-006, CON-004); the instants are UTC. `clock_out_utc` NULL is the missing clock-out — not a zero, which is why FR-005 exports `ClockOut` and `HoursWorked` empty.

| Constraint | Rule | Source |
|---|---|---|
| `pk_clocking_record` | `clocking_id` primary key | — |
| `ck_clocking_source` | `source` IN `Employee`, `HrCorrection`, `HrInsertion` | `ClockingSource` |
| `ck_clocking_press_key` | `source = 'Employee'` ⇒ `press_id IS NOT NULL` | R003 |
| `ck_clocking_hr_reason` | `source <> 'Employee'` ⇒ `reason` present and not blank | UC-004 A1, FR-009 |
| `ck_clocking_reason_not_blank` | `reason` IS NULL OR `btrim(reason) <> ''` | UC-004 A1 |
| `ck_clocking_pair_order` | `clock_out_utc` IS NULL OR `clock_out_utc > clock_in_utc` | CON-006 |
| `ck_clocking_previous_value` | `previous_value` IS NULL OR `source <> 'Employee'` | NFR-001 |

The midnight rule of CON-006 is not a CHECK: PostgreSQL requires an immutable expression there and the Europe/Madrid conversion is not immutable. A pair that would cross the date boundary is refused at the write, where `ICorporateClock.toUtc(local, date)` computes both instants against the same `work_date`; the store holds the ordering half (`clock_out_utc > clock_in_utc`).

**TBL-002 audit_record** — the append-only audit row of NFR-001. `CLS-034`. `audited_id` is `text` because the subject is polymorphic: a news item id, a clocking id, or — for a category change — the AD user id itself, which is not a uuid. No foreign key is declared for that reason, and because a cleared category link leaves no row to point at (CON-009); the reference is held by the shared transaction instead.

| Constraint | Rule | Source |
|---|---|---|
| `ck_audit_type` | `audited_type` IN `News`, `Clocking`, `Category` | NFR-001 |
| `ck_audit_action` | the action must belong to the type: News → Publish, Edit, Unpublish, Feature; Clocking → Correct, Insert; Category → CategorySet, CategoryCleared | NFR-001, FR-001, FR-003, FR-010, FR-011 |
| `ck_audit_previous_value` | `previous_value` IS NULL unless `audited_type = 'Clocking'` | NFR-001 — only a clocking correction keeps a previous value |
| `ck_audit_reason` | `reason` IS NULL unless `audited_type = 'Clocking'` | NFR-001 |
| `ck_audit_clocking_reason` | `audited_type = 'Clocking'` ⇒ `reason` present and not blank | NFR-001, FR-009 |

`previous_value` is NULL on an `Insert` action: an inserted clocking replaced no earlier value on that day. It is populated on `Correct`.

**TBL-003 news_item** — the news record. `CLS-038`. Edited in place by FR-003 and unpublished by state change; no delete path exists (CON-012).

| Constraint | Rule | Source |
|---|---|---|
| `ck_news_category` | `category` IN `General`, `HR`, `IT`, `Events` | FR-011, FR-008 |
| `ck_news_state` | `state` IN `Published`, `Unpublished`; default `Published` | CON-012 |
| `ck_news_title`, `ck_news_body` | not blank | UC-006 A1, UC-007 A1 |
| `ck_news_featured_published` | `is_featured = true` ⇒ `state = 'Published'` | CON-013 — unpublishing the featured item un-features it |

**TBL-004 worker_category_link** — two columns and nothing else (CON-016).

| Constraint | Rule | Source |
|---|---|---|
| `pk_worker_category_link` | `ad_user_id` primary key — at most one category per worker | CON-009 |
| `ck_worker_category` | `category` IN `Full-time`, `Part-time`, `Contractor`, `Intern` | CON-001 |

The four values live in the `net10.0` enumeration `CLS-029 WorkerCategory` and in this CHECK constraint — not in a lookup table and not in configuration (CON-001). Absent is a valid state: there is no default row and clearing deletes the row (CON-009). The column decides no access (CON-014) — no constraint and no index of the schema is read on an authorization path.

### Index and constraint strategy

```plantuml
@startuml
title Index and constraint strategy - every index named, and the query or invariant it serves

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "TBL-001 clocking_record" {
  class "clocking_record" as T1 <<table>>
  class "ux_clocking_press\n(ad_user_id, work_date, press_id)\nWHERE press_id IS NOT NULL" as X1 <<unique index>> {
    serves = R003, UC-001 A1
    behaviour = the store refuses a duplicate press key;\n                the caller reads the stored row back
  }
  class "ux_clocking_day_open\n(ad_user_id, work_date)\nWHERE source = Employee\nAND clock_out_utc IS NULL" as X2 <<partial unique index>> {
    serves = CON-006
    behaviour = at most one open employee row per day
  }
  class "ux_clocking_day_complete\n(ad_user_id, work_date)\nWHERE source = Employee\nAND clock_out_utc IS NOT NULL" as X3 <<partial unique index>> {
    serves = CON-006, R003
    behaviour = at most one completed employee pair per day;\n                a press on a complete day is refused by the store
  }
  class "ix_clocking_day\n(ad_user_id, work_date,\nappend_seq DESC)" as X5 <<index>> {
    serves = UC-001, UC-002, UC-004
    query = the day of one employee, effective row first;\n            the employee own month of UC-002
  }
  class "ix_clocking_month\n(work_date, ad_user_id,\nappend_seq DESC)\nINCLUDE (clock_in_utc,\nclock_out_utc, source)" as X4 <<covering index>> {
    serves = UC-003, NFR-002, CON-006
    query = one range scan over work_date returns every row of\n            the month; the reader folds per (ad_user_id, work_date)\n            keeping the greatest append_seq - one query, no per-day\n            lookup and no heap fetch
  }
}

package "TBL-002 audit_record" {
  class "audit_record" as T2 <<table>>
  class "ix_audit_subject\n(audited_type, audited_id,\noccurred_at_utc)" as X6 <<index>> {
    serves = NFR-001, read ad hoc
    query = the trail of one news item, one clocking day,\n            or one worker
  }
  class "ix_audit_occurred\n(occurred_at_utc)" as X7 <<index>> {
    serves = NFR-001, read ad hoc
    query = the trail of a period
  }
}

package "TBL-003 news_item" {
  class "news_item" as T3 <<table>>
  class "ux_news_featured\n(is_featured)\nWHERE is_featured = true" as X8 <<partial unique index>> {
    serves = CON-013
    behaviour = at most one featured row at any instant,\n                whichever transaction sets the flag
  }
  class "ix_news_feed\n(published_on DESC,\npublished_at_utc DESC)\nWHERE state = Published" as X9 <<partial index>> {
    serves = UC-005, FR-008, NFR-002
    query = published only, newest first - the news page
  }
  class "ix_news_category_feed\n(category, published_on DESC)\nWHERE state = Published" as X10 <<partial index>> {
    serves = UC-005 filter chips, FR-008
    query = the category filter over published items only
  }
}

package "TBL-004 worker_category_link" {
  class "worker_category_link" as T4 <<table>>
  class "pk_worker_category_link\n(ad_user_id)" as X11 <<primary key>> {
    serves = UC-010, UC-011, UC-003, CON-009
    query = the category of an id set in one read;\n            at most one category per worker
  }
}

package "Not created, and why" {
  class "a foreign key\nbetween the four tables" as N1 <<absent>>
  class "an index on\nad_user_id alone" as N2 <<absent>>
  class "a partition, a replica,\na second node" as N3 <<absent>>
  class "a cache in front\nof any read" as N4 <<absent>>
}

X1 ..> T1
X2 ..> T1
X3 ..> T1
X4 ..> T1
X5 ..> T1
X6 ..> T2
X7 ..> T2
X8 ..> T3
X9 ..> T3
X10 ..> T3
X11 ..> T4

note bottom of N1
  No FK: audited_id is polymorphic (a news id, a clocking id,
  an AD user id) and a cleared category link leaves no row
  (CON-009). Integrity is the shared transaction (NFR-001),
  not a declarative reference. No join over these tables exists
  - the employee fields have no table (CON-002).
end note

note bottom of N2
  ad_user_id is the leading column of a composite index above,
  so a single-column index would duplicate it.
end note

note bottom of N3
  No partitioning and no replica: the declared population is
  200 employees in 3 offices, no volume, throughput or
  retention figure is declared, and NFR-003 puts no 24/7
  requirement. One database node on the estate Infrastructure
  runs (NFR-004).
end note

note bottom of N4
  No cache of anything: CON-002 forbids a copy of the directory,
  and no other read has a stated latency that would justify one.
end note
@enduml
```

| Index | Table | Serves | Type |
|---|---|---|---|
| `ux_clocking_press` | `TBL-001` | R003 — a replayed press records one row (UC-001 A1) | unique, partial |
| `ux_clocking_day_open` | `TBL-001` | CON-006 — at most one open employee row per day | unique, partial |
| `ux_clocking_day_complete` | `TBL-001` | CON-006 — at most one completed employee pair per day | unique, partial |
| `ix_clocking_day` | `TBL-001` | UC-001 status, UC-002 own month, UC-004 day view | B-tree |
| `ix_clocking_month` | `TBL-001` | UC-003 the month in one read; NFR-002 | covering, B-tree |
| `ix_audit_subject` | `TBL-002` | NFR-001 ad-hoc read of one subject's trail | B-tree |
| `ix_audit_occurred` | `TBL-002` | NFR-001 ad-hoc read of a period | B-tree |
| `ux_news_featured` | `TBL-003` | CON-013 — at most one featured row at every instant | unique, partial |
| `ix_news_feed` | `TBL-003` | UC-005 newest-first published list; NFR-002 | partial, B-tree |
| `ix_news_category_feed` | `TBL-003` | UC-005 category filter; FR-008 | partial, B-tree |
| `pk_worker_category_link` | `TBL-004` | UC-010, UC-011, UC-003 category lookup; CON-009 | primary key |

**The day-pair key is scoped to `source = 'Employee'`.** CON-006 is held by two partial unique indexes over the employee-recorded rows only: at most one open and at most one completed employee row per employee per calendar date. A plain unique key on `(adUserId, workDate)` would make an HR correction impossible, because CON-010 requires a correction to append a second row for the same day; HR-appended rows are therefore unbounded by design, and the effective row of a day stays the greatest `append_seq`. A press on a day whose effective row is already complete is refused by `CLS-019` reading the day state, not by the store; the store refuses a second open and a second completed employee row. The Software Architecture Document's Data View holds the same two partial unique indexes.

### Persistence mapping — design class to table

No object-relational mapper sits in this path (the architecture's ADR): the mapping below is what the explicit SQL of `CLS-039 PortalDataStore` and its repositories implements.

```plantuml
@startuml
title Persistence mapping - which design class persists where, its identity, and its loading policy

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Design classes - COMP-002, COMP-003, COMP-004, COMP-005, COMP-006" {
  class "CLS-021 ClockingRecord\n<<data class>>" as C21
  class "CLS-020 ClockingDay\n<<entity>>" as C20
  class "CLS-022 PressKey\n<<value>>" as C22
  class "CLS-024 MonthReport, CLS-025 ReportRow\n<<transient>>" as C24
  class "CLS-038 NewsItem\n<<entity>>" as C38
  class "CLS-034 AuditEntry\n<<value>>" as C34
  class "CLS-028 CategoryLinkStore\n<<service>>" as C28
  class "CLS-027 DirectoryEntry\n<<value>>" as C27
}

package "Tables - COMP-008 Portal Data Store, PostgreSQL 18" {
  class "TBL-001 clocking_record" as T1 <<table>>
  class "TBL-002 audit_record" as T2 <<table>>
  class "TBL-003 news_item" as T3 <<table>>
  class "TBL-004 worker_category_link" as T4 <<table>>
}

C21 --> T1 : row for row, append only\nidentity = clocking_id (uuid)\nloaded per day by (ad_user_id, work_date)
C20 ..> T1 : no table of its own, derived\nfrom the rows of one day
C22 ..> T1 : no table, the unique index\nis the value
C24 ..> T1 : no table, assembled\nper request
C38 --> T3 : row for row\nidentity = news_item_id (uuid)\nloaded Published only, newest first
C34 --> T2 : row for row, identity = audit_id\ninsert only, never read by the portal
C28 --> T4 : one row per worker, two columns\nidentity = ad_user_id (the AD user id)\nabsent row = no category (CON-009)
C27 ..> T4 : six fields from LDAP, one category\njoined from the link - nothing else\nis stored (CON-002)

note bottom of C24
  Not persistent: MonthReport and ReportRow exist only for the
  length of one request, assembled from TBL-001 with the names
  read live over LDAP (CON-002).
end note

note bottom of C22
  PressKey is the store unique key expressed as a value
  object - it adds no column and no table.
end note

note bottom of C28
  CON-016: the link is the ONLY thing the portal stores about
  a person. Clearing the category DELETES the row; no soft
  delete, no default value (CON-009).
end note
@enduml
```

| Design class | Table | Identity | Loading policy |
|---|---|---|---|
| `CLS-021 ClockingRecord` | `TBL-001` | `clocking_id` (uuid, assigned by the caller; `append_seq` is store-generated and not exposed) | Loaded per `(ad_user_id, work_date)`; a month loaded in one range read. Insert only — no update statement and no delete statement exists in the store |
| `CLS-020 ClockingDay` | derived from `TBL-001` | `(ad_user_id, work_date)` | Composed per request from the rows of one date; the effective row is the greatest `append_seq`. Not materialised |
| `CLS-022 PressKey` | `ux_clocking_press` | `(ad_user_id, work_date, press_id)` | Not stored as a value — it is the store key. A duplicate insert returns the stored row |
| `CLS-024 MonthReport`, `CLS-025 ReportRow` | derived from `TBL-001` + `TBL-004` + LDAP | — | Assembled per request; nothing is persisted |
| `CLS-038 NewsItem` | `TBL-003` | `news_item_id` (uuid) | Loaded Published only, newest first, or by id. Update in place; no delete statement exists |
| `CLS-034 AuditEntry` | `TBL-002` | `audit_id` (uuid) | Insert only. The portal holds no read class and no screen for it (NFR-001) |
| `CLS-028 CategoryLinkStore` | `TBL-004` | `ad_user_id` (the AD user id, not a surrogate) | Read by id set in one query; upsert on assign, delete on clear (CON-009) |
| `CLS-027 DirectoryEntry` | derived — no table | `ad_user_id` | Six fields from LDAP per request; the category joined from `TBL-004`. Never stored (CON-002) |

Column-to-attribute mapping, for the tables whose class carries real columns:

| `CLS-021` attribute | `TBL-001` column | Type | Null | Notes |
|---|---|---|---|---|
| ClockingId | `clocking_id` | uuid | no | assigned by the caller |
| — | `append_seq` | bigint identity | no | store-only, the append order |
| AdUserId | `ad_user_id` | text | no | `sAMAccountName` (CON-008) |
| WorkDate | `work_date` | date | no | Europe/Madrid calendar date (CON-006) |
| PressId | `press_id` | uuid | yes | null on an HR-appended row |
| ClockInUtc | `clock_in_utc` | timestamptz | no | UTC (CON-004) |
| ClockOutUtc | `clock_out_utc` | timestamptz | yes | null = the clock-out is missing |
| Source | `source` | text | no | `Employee`, `HrCorrection`, `HrInsertion` |
| RecordedBy | `recorded_by` | text | no | the actor's `ad_user_id` |
| RecordedAtUtc | `recorded_at_utc` | timestamptz | no | UTC |
| PreviousValue | `previous_value` | text | yes | correction only (NFR-001) |
| Reason | `reason` | text | yes | HR-appended row only, free text |

| `CLS-034` attribute | `TBL-002` column | Type | Null | Notes |
|---|---|---|---|---|
| AuditId | `audit_id` | uuid | no | |
| AuditedType | `audited_type` | text | no | `News`, `Clocking`, `Category` |
| AuditedId | `audited_id` | text | no | a uuid rendered as text, or an AD user id |
| Action | `action` | text | no | constrained per type |
| ActorAdUserId | `actor_ad_user_id` | text | no | who (NFR-001) |
| OccurredAtUtc | `occurred_at_utc` | timestamptz | no | when (NFR-001) |
| PreviousValue | `previous_value` | text | yes | clocking correction only |
| Reason | `reason` | text | yes | clocking row only |

`CLS-038 NewsItem` maps one-to-one on its nine attributes: `news_item_id`, `title`, `body`, `published_on`, `category`, `state`, `is_featured`, `author_ad_user_id`, `published_at_utc`. `CLS-028`'s link maps to the two columns of `TBL-004` — `ad_user_id`, `category` — and to nothing else (CON-016).

### Baseline migration

The schema is created once; no prior version exists to migrate from. One forward script and one rollback script, applied by Infrastructure (STK-004) on the PostgreSQL 18 estate (NFR-004, CON-005).

| Item | Value |
|---|---|
| Version sequence | `V001__baseline.sql` — the whole schema. A later change is `V002__<slug>.sql`, forward only, applied in filename order, each with its paired `V002__<slug>.rollback.sql` |
| Applied state | Recorded in the deployment runbook, not in a ledger table: the estate carries one database, one operator and one application, and a fifth table would sit outside the declared four stored records. If Construction needs a ledger it is a Change Request |
| Idempotency | Every statement is guarded (`CREATE TABLE IF NOT EXISTS`, `CREATE … IF NOT EXISTS`), so a re-run of `V001` leaves the schema unchanged and raises nothing |
| Transaction | The whole of `V001` runs in one transaction — all four tables or none. PostgreSQL DDL is transactional, so a failure leaves no half-built schema |
| Rollback | `V001__baseline.rollback.sql` drops the four tables. Destructive and for a development or pre-production database only: it deletes clockings and the audit trail NFR-001 requires be kept |
| Forward-only after production | No rollback drops a table that holds a clocking or an audit row. A later change is additive: a new table, a nullable column, a new index |

```sql
-- V001__baseline.sql — PostgreSQL 18 (NFR-004). One transaction. Re-runnable.
BEGIN;

CREATE TABLE IF NOT EXISTS clocking_record (
  clocking_id      uuid        NOT NULL,
  append_seq       bigint      GENERATED ALWAYS AS IDENTITY,
  ad_user_id       text        NOT NULL,
  work_date        date        NOT NULL,
  press_id         uuid        NULL,
  clock_in_utc     timestamptz NOT NULL,
  clock_out_utc    timestamptz NULL,
  source           text        NOT NULL,
  recorded_by      text        NOT NULL,
  recorded_at_utc  timestamptz NOT NULL,
  previous_value   text        NULL,
  reason           text        NULL,
  CONSTRAINT pk_clocking_record PRIMARY KEY (clocking_id),
  CONSTRAINT ck_clocking_source CHECK (source IN ('Employee','HrCorrection','HrInsertion')),
  CONSTRAINT ck_clocking_press_key CHECK (source <> 'Employee' OR press_id IS NOT NULL),
  CONSTRAINT ck_clocking_hr_reason CHECK (source = 'Employee' OR (reason IS NOT NULL AND btrim(reason) <> '')),
  CONSTRAINT ck_clocking_reason_not_blank CHECK (reason IS NULL OR btrim(reason) <> ''),
  CONSTRAINT ck_clocking_pair_order CHECK (clock_out_utc IS NULL OR clock_out_utc > clock_in_utc),
  CONSTRAINT ck_clocking_previous_value CHECK (previous_value IS NULL OR source <> 'Employee')
) WITH (fillfactor = 100);

CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_press
  ON clocking_record (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL;
CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_day_open
  ON clocking_record (ad_user_id, work_date)
  WHERE source = 'Employee' AND clock_out_utc IS NULL;
CREATE UNIQUE INDEX IF NOT EXISTS ux_clocking_day_complete
  ON clocking_record (ad_user_id, work_date)
  WHERE source = 'Employee' AND clock_out_utc IS NOT NULL;
CREATE INDEX IF NOT EXISTS ix_clocking_day
  ON clocking_record (ad_user_id, work_date, append_seq DESC);
CREATE INDEX IF NOT EXISTS ix_clocking_month
  ON clocking_record (work_date, ad_user_id, append_seq DESC)
  INCLUDE (clock_in_utc, clock_out_utc, source);

CREATE TABLE IF NOT EXISTS audit_record (
  audit_id          uuid        NOT NULL,
  audited_type      text        NOT NULL,
  audited_id        text        NOT NULL,
  action            text        NOT NULL,
  actor_ad_user_id  text        NOT NULL,
  occurred_at_utc   timestamptz NOT NULL,
  previous_value    text        NULL,
  reason            text        NULL,
  CONSTRAINT pk_audit_record PRIMARY KEY (audit_id),
  CONSTRAINT ck_audit_type CHECK (audited_type IN ('News','Clocking','Category')),
  CONSTRAINT ck_audit_action CHECK (
    (audited_type = 'News'     AND action IN ('Publish','Edit','Unpublish','Feature')) OR
    (audited_type = 'Clocking' AND action IN ('Correct','Insert')) OR
    (audited_type = 'Category' AND action IN ('CategorySet','CategoryCleared'))),
  CONSTRAINT ck_audit_previous_value CHECK (previous_value IS NULL OR audited_type = 'Clocking'),
  CONSTRAINT ck_audit_reason CHECK (reason IS NULL OR audited_type = 'Clocking'),
  CONSTRAINT ck_audit_reason_not_blank CHECK (reason IS NULL OR btrim(reason) <> ''),
  CONSTRAINT ck_audit_clocking_reason CHECK (audited_type <> 'Clocking' OR (reason IS NOT NULL AND btrim(reason) <> ''))
) WITH (fillfactor = 100);

CREATE INDEX IF NOT EXISTS ix_audit_subject
  ON audit_record (audited_type, audited_id, occurred_at_utc);
CREATE INDEX IF NOT EXISTS ix_audit_occurred
  ON audit_record (occurred_at_utc);

CREATE TABLE IF NOT EXISTS news_item (
  news_item_id      uuid        NOT NULL,
  title             text        NOT NULL,
  body              text        NOT NULL,
  published_on      date        NOT NULL,
  category          text        NOT NULL,
  state             text        NOT NULL DEFAULT 'Published',
  is_featured       boolean     NOT NULL DEFAULT false,
  author_ad_user_id text        NOT NULL,
  published_at_utc  timestamptz NOT NULL,
  CONSTRAINT pk_news_item PRIMARY KEY (news_item_id),
  CONSTRAINT ck_news_category CHECK (category IN ('General','HR','IT','Events')),
  CONSTRAINT ck_news_state CHECK (state IN ('Published','Unpublished')),
  CONSTRAINT ck_news_title CHECK (btrim(title) <> ''),
  CONSTRAINT ck_news_body CHECK (btrim(body) <> ''),
  CONSTRAINT ck_news_featured_published CHECK (is_featured = false OR state = 'Published')
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_news_featured
  ON news_item (is_featured) WHERE is_featured = true;
CREATE INDEX IF NOT EXISTS ix_news_feed
  ON news_item (published_on DESC, published_at_utc DESC) WHERE state = 'Published';
CREATE INDEX IF NOT EXISTS ix_news_category_feed
  ON news_item (category, published_on DESC) WHERE state = 'Published';

CREATE TABLE IF NOT EXISTS worker_category_link (
  ad_user_id text NOT NULL,
  category   text NOT NULL,
  CONSTRAINT pk_worker_category_link PRIMARY KEY (ad_user_id),
  CONSTRAINT ck_worker_category CHECK (category IN ('Full-time','Part-time','Contractor','Intern'))
);

COMMIT;

-- V001__baseline.rollback.sql — development and pre-production only.
BEGIN;
DROP TABLE IF EXISTS audit_record;
DROP TABLE IF EXISTS clocking_record;
DROP TABLE IF EXISTS news_item;
DROP TABLE IF EXISTS worker_category_link;
COMMIT;
```

### Performance baseline

Each access path the schema serves, what the planner uses, and the declared threshold it answers. Figures are derived from declared facts only: the population is 200 employees (STK-002) and at most one clocking pair per employee per calendar date (CON-006), so `TBL-001` holds at most 200 rows per calendar date that has a clocking — at most 200 × 31 = 6,200 rows in one month. `TBL-004` holds at most one row per employee. No volume, throughput or concurrency figure is declared and none is stated.

| Access path | Query shape | Plan | Threshold |
|---|---|---|---|
| UC-001 clocking status | `WHERE ad_user_id = $1 AND work_date = $2 ORDER BY append_seq DESC LIMIT 1` | Index Scan on `ix_clocking_day`, a handful of rows for the day | the first half of the under-1 s press (NFR-002) |
| UC-001 press | one `INSERT` into `TBL-001`, validated against `ux_clocking_press` and the day-pair partial indexes | Index insertion, one row | the second half of the under-1 s press (NFR-002) |
| UC-003 month read | `WHERE work_date >= $1 AND work_date <= $2`, folded per `(ad_user_id, work_date)` keeping the greatest `append_seq` | Index Only Scan on `ix_clocking_month` — one range scan, no per-day lookup and no heap fetch | UC-003 must not add a round trip per row: one query for the month, one for the categories |
| UC-003 categories | `SELECT ad_user_id, category FROM worker_category_link WHERE ad_user_id = ANY($1)` | Index Scan on `pk_worker_category_link`, at most 200 rows | as above |
| UC-002 own month | `WHERE ad_user_id = $1 AND work_date >= $2 AND work_date <= $3` | Index Scan on `ix_clocking_day` | page load under 3 s (NFR-002) |
| UC-005 news feed | `WHERE state = 'Published' ORDER BY published_on DESC, published_at_utc DESC` | Index Scan on `ix_news_feed`; the category filter takes `ix_news_category_feed` | page load under 3 s (NFR-002) |
| UC-005 featured banner | `WHERE is_featured` — the partial index holds at most one entry | Index Scan on `ux_news_featured`, 0 or 1 row | page load under 3 s (NFR-002) |
| UC-010 category join | as the UC-003 category read, for the matched id set | Index Scan on `pk_worker_category_link` | page load under 3 s (NFR-002); the LDAP query is the dominant cost, not this read |
| NFR-001 ad-hoc audit read | by subject, or by period | `ix_audit_subject` / `ix_audit_occurred` | no threshold declared — read directly from the database by HR or Infrastructure, with no portal screen (NFR-001) |

No statement timeout, no connection-pool size and no per-role resource limit is set: no such figure is declared. `fillfactor = 100` is set on `TBL-001` and `TBL-002` and nowhere else, because those two are append-only — no update ever revisits a page — while `TBL-003` is updated in place by FR-003 and keeps the default.

### Storage, connection and concurrency policy

- **One database, one node.** PostgreSQL 18 on the estate Infrastructure runs (NFR-004, CON-005). No replica, no cluster, no failover role, no partitioning — none is declared and NFR-003 asks for Monday–Friday 07:00–19:00, not 24/7.
- **One writer path.** Every statement is issued through `CLS-039 PortalDataStore`; no subsystem opens its own connection, and no cache of any table sits in front of it (CON-002 forbids a copy of the directory; no other read has a stated latency that would justify one).
- **Isolation.** Read Committed, the PostgreSQL default. The declared invariants are enforced by unique indexes, so a race produces a refused request rather than a corrupted record; no application lock and no singleton is used (the architecture's ADR on invariants in the store).
- **Transactions.** One transaction per audited write, holding the subject row and its `TBL-002` row — both commit or neither does (NFR-001, R005). The clocking press is one read and one insert in one transaction.
- **Growth.** `TBL-001` and `TBL-002` grow without bound by design: a clocking row is never deleted (CON-010) and no audit retention period is declared (NFR-001). No purge, archive or partition job is designed — none is declared in scope.

### Stored records — traceability

The edges below are registered in the trace graph; the tables are declared in this section of the Design Model because the Data Model artifact is not produced.

| Table | Traces From | Link Type | Traces To |
|---|---|---|---|
| TBL-001 | CLS-021, CLS-020, CLS-022, CLS-024 | Specifies | — |
| TBL-002 | CLS-034 | Specifies | — |
| TBL-003 | CLS-038 | Specifies | — |
| TBL-004 | CLS-028, CLS-027 | Specifies | — |

## Boundary Classes and Navigation Map
The user-interface realization of the Use-Case Model: the screens of the portal, the boundary and controller classes that own them, the navigation topology that connects them, the wireframes the Implementer builds from, and the UI patterns every screen follows. The visual layer is governed by the mandatory design input `docs/inputs/employee-portal-design.html` — layout, components, states, palette, typography, the three views and the HR Administrator actions. A departure from it is a Change Request with `impact:architectural`.

Everything in this section is derived from the Use-Case Model's **UI interaction flows** subsection and from CON-011 (two authorization levels), CON-013 (one featured item), CON-015 (current Chrome and Edge) and NFR-002 (3 s page load, 1 s clocking press). Where the design input fixes how a control looks and is silent on what it carries, the behaviour is fixed here — the clocking card's press key and its five-minute retry are the one state the browser holds.

Controller and boundary classes declared here carry `CLS-NNN` identifiers from the same series the Designer uses; the Designer continues the sequence from the next free number.

### Navigation Topology

A state machine over the six screens and the three dialogs. Every transition carries the user action that fires it and, where a condition decides it, the guard in brackets. No screen exists for permissions, for audit or for a news archive — none is in scope (CON-011, NFR-001, CON-012).

The shell carries the sidebar on all six screens, so every screen has the same four employee entries and — for a member of the HR AD group — the same three HR entries. The topology therefore has no dead end and no screen reachable by one route only.

```plantuml
@startuml
title Navigation Topology - Cuba Corp Portal: every screen, every transition and its guard
hide empty description
skinparam state {
  BackgroundColor #FFFFFF
  BorderColor #1E7FB5
}

[*] --> SIGNIN
state "SCR-SIGNIN\nKeycloak OIDC sign-in (CON-003)" as SIGNIN
state "SCR-01 Home" as S1
state "SCR-02 Clocking history" as S2
state "SCR-03 News" as S3
state "SCR-04 Directory\n[state: category management -\nHR AD group only]" as S4
state "SCR-05 Publish news" as S5
state "SCR-06 Clocking report" as S6
state "D-EDIT Edit news form" as DEDIT
state "D-UNPUB Unpublish confirmation" as DUNPUB
state "D-DAY Day correction panel" as DDAY
state "END Session ended" as END

SIGNIN --> S1 : [session established]
SIGNIN --> END : [authentication refused]

' The shell carries the sidebar on all six screens: four employee
' entries to everyone, three HR entries to the HR AD group (CON-011).
S1 --> S2 : sidebar [Clock In/Out]
S1 --> S3 : sidebar [News] / [View all news]
S1 --> S4 : sidebar [Directory] / [Worker categories][HR]
S2 --> S3 : sidebar [News]
S2 --> S4 : sidebar [Directory] / [Worker categories][HR]
S3 --> S2 : sidebar [Clock In/Out]
S3 --> S4 : sidebar [Directory] / [Worker categories][HR]
S4 --> S2 : sidebar [Clock In/Out]
S4 --> S3 : sidebar [News]
S2 --> S1 : sidebar [Home]
S3 --> S1 : sidebar [Home]
S4 --> S1 : sidebar [Home]
S5 --> S1 : sidebar [Home]
S5 --> S2 : sidebar [Clock In/Out]
S5 --> S3 : sidebar [News]
S5 --> S4 : sidebar [Directory] / [Worker categories][HR]
S6 --> S1 : sidebar [Home]
S6 --> S2 : sidebar [Clock In/Out]
S6 --> S3 : sidebar [News]
S6 --> S4 : sidebar [Directory] / [Worker categories][HR]

S1 --> S5 : sidebar [Publish news]\n[actor in HR AD group]
S1 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]
S2 --> S5 : sidebar [Publish news]\n[actor in HR AD group]
S2 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]
S3 --> S5 : sidebar [Publish news]\n[actor in HR AD group]
S3 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]
S4 --> S5 : sidebar [Publish news]\n[actor in HR AD group]
S4 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]
S5 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]
S6 --> S5 : sidebar [Publish news]\n[actor in HR AD group]

S3 --> DEDIT : [HR AD group] [Edit] on a published item
DEDIT --> S3 : [Save changes: required fields present]\n/ [Cancel]
DEDIT --> DEDIT : [Save: a required field is empty]\nrefusal shown, nothing written

S3 --> DUNPUB : [HR AD group] [Unpublish] on a published item
DUNPUB --> S3 : [Unpublish confirmed] / [Cancel]

S6 --> DDAY : [HR AD group] [Correct day]
DDAY --> S6 : [Save correction: reason given and\nday shape valid] / [Cancel]
DDAY --> DDAY : [Save: reason blank or day shape broken]\nrefusal shown, nothing written

S5 --> S3 : [Publish: required fields present]\n/ [Cancel]
S5 --> S5 : [Publish: title, body, date or\ncategory missing] refusal shown

S1 --> SIGNIN : [session expired]
S2 --> SIGNIN : [session expired]
S3 --> SIGNIN : [session expired]
S4 --> SIGNIN : [session expired]
S5 --> SIGNIN : [session expired]
S6 --> SIGNIN : [session expired]

S1 --> END : [Sign out]
S2 --> END : [Sign out]
S3 --> END : [Sign out]
S4 --> END : [Sign out]
S5 --> END : [Sign out]
S6 --> END : [Sign out]

note right of S1
  In-screen state, no transition of its own:
  the clocking card renders [Clock In] (accent)
  when no pair is open today, [Clock Out] (danger)
  when one is, and no button at all when a pair
  is completed (CON-006). While a press is
  unconfirmed the card states the press is not
  recorded yet and how long remains (UC-001 A1).
end note

note right of S2
  In-screen states: "the month has no clockings"
  (UC-002 A1); "the history cannot be read now"
  (UC-002 EX1). No correction control exists on any
  row (FR-009) and no month other than the current
  one is offered.
end note

note bottom of S3
  In-screen states: featured banner rendered / not
  rendered (CON-013); category chip All, General,
  HR, IT, Events; "no news matches the filter"
  (UC-005 A2); "the news cannot be read now"
  (UC-005 EX2). No archive screen exists.
end note

note bottom of S4
  In-screen states: person cards for the matches;
  "no employee matches" (UC-010 A1);
  "the directory cannot be read now" (UC-010 A2);
  the [Worker category] control on a card renders for
  a member of the HR AD group only (UC-011).
  The two sidebar entries [Directory] and [Worker
  categories] open the same screen; the second opens
  it in the category-management state, because FR-002
  puts the assignment on the directory screen itself
  and no separate category screen exists.
end note

note bottom of S6
  In-screen states: the month table with one line per
  employee per day holding a clocking; "the export
  could not be produced" (UC-003 A3).
end note

note bottom of END
  Two ways to leave, from every screen: [Sign out] on
  the topbar reaches END; a session that expires returns
  every screen to SCR-SIGNIN, not here.
  No screen exists for permissions, for audit or for a
  news archive; none is in scope (CON-011, NFR-001,
  CON-012).
end note
@enduml
```

**Reachability check.** Every screen is reachable from SCR-01 Home in one sidebar transition; SCR-05 and SCR-06 are reached only under the HR AD group guard (CON-011). No screen is a dead end: every screen carries the shell, and the shell carries the sidebar. Every screen has a `[Sign out]` edge to END and a `[session expired]` edge to SCR-SIGNIN. The three dialogs are reachable only from the screen that owns them and return to it on both the confirm and the cancel path — no dialog is reachable from navigation, and none is left without an exit. The clocking card's press lifecycle adds no screen and no transition: it is in-screen state on SCR-01, modelled under **The clocking press — the one state the browser holds**.

**Sidebar entries are not screens.** The design input's sidebar carries seven entries, four of them employee-level and three HR-level. They map onto six screens: `Home` → SCR-01, `Clock In/Out` → SCR-02, `News` → SCR-03, `Directory` → SCR-04, `Publish news` → SCR-05, `Clocking report` → SCR-06, and `Worker categories` → SCR-04 in its category-management state, because FR-002 puts the assignment on the directory screen itself. No separate category screen exists.

**Screens and the use cases that render on them**

| Screen | Use cases | Boundary class | Controller |
|---|---|---|---|
| SCR-SIGNIN | every use case, as a precondition (CON-003) | Keycloak-hosted, not a portal screen | CLS-018 SessionController |
| SCR-01 Home | UC-001, the featured banner of UC-005 | CLS-001 HomePage | CLS-012 ClockingController |
| SCR-02 Clocking history | UC-002; the HR-only `[Export CSV (HR)]` control re-enters UC-003's export | CLS-002 ClockingHistoryPage | CLS-013 ClockingHistoryController, CLS-017 ClockingReportController |
| SCR-03 News | UC-005; HR actions of UC-007, UC-008, UC-009 | CLS-003 NewsPage, CLS-010, CLS-009 | CLS-014 NewsController, CLS-016 PublishNewsController |
| SCR-04 Directory | UC-010; HR action of UC-011 | CLS-004 DirectoryPage | CLS-015 DirectoryController |
| SCR-05 Publish news | UC-006 | CLS-005 PublishNewsPage | CLS-016 PublishNewsController |
| SCR-06 Clocking report | UC-003; HR action of UC-004 | CLS-006 ClockingReportPage, CLS-008 | CLS-017 ClockingReportController |

**Two entry points to the UC-003 export.** The mandatory design input renders a `[Export CSV (HR)]` ghost button in the header of the clocking-history card, visible to the HR Administrator only, alongside the `[Export CSV]` control of the clocking report. Both trigger the same FR-005 export — one calendar month, all employees, the eight columns — and neither changes what the export contains. The month exported from SCR-02 is the month the card names. SCR-06 remains the primary screen of UC-003 because it is the one that shows the cross-employee month table the export comes from. The Use-Case Model's screen inventory and this section state one screen inventory: SCR-02 is rendered by UC-002 and carries the HR-only control that re-enters UC-003's export.

### Boundary classes and their controllers

One boundary class per screen of the design input, plus the shared shell, the three dialogs and the one refusal message every screen reuses. One controller per screen group; a controller resolves state and delegates every rule to the subsystem the Software Architecture Document assigns it — no rule is re-implemented in the user-interface layer.

```plantuml
@startuml
title Boundary and controller classes - the portal's screens and the controls each one exposes

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Boundary classes - one per screen of the design input (CON-015: current Chrome and Edge)" {

  class "CLS-001 HomePage" as B1 <<boundary>> {
    renders = greeting, date, clocking card,
               featured banner, "View all news"
    controls = [Clock In] / [Clock Out]
               (state-dependent, FR-007)
    holds = pressId, generated once in the browser
            per press, posted with the form and
            carried across every retry for up to
            5 minutes (UC-001 A1, R003)
    realizes = UC-001
  }

  class "CLS-002 ClockingHistoryPage" as B2 <<boundary>> {
    renders = current month table
    controls = [Export CSV (HR)] in the card header
               (HR AD group only, ghost button) -
               the FR-005 export of the month the card
               names; no correction control on any row
    realizes = UC-002, UC-003 (the HR-only export
               entry point, for the month the card names)
  }

  class "CLS-003 NewsPage" as B3 <<boundary>> {
    renders = featured banner, newest-first list
    controls = category chips
               [Edit] / [Unpublish] / featured flag
               (HR AD group only)
    realizes = UC-005, UC-009
  }

  class "CLS-004 DirectoryPage" as B4 <<boundary>> {
    renders = search row, person cards
    controls = [Search]
               [Worker category] (HR AD group only)
    realizes = UC-010, UC-011
  }

  class "CLS-005 PublishNewsPage" as B5 <<boundary>> {
    renders = Title, Body, Date, Category select,
              featured checkbox
    controls = [Publish] / [Cancel]
    realizes = UC-006
  }

  class "CLS-006 ClockingReportPage" as B6 <<boundary>> {
    renders = month selector, month table
    controls = [Export CSV]
               [Correct day] (HR AD group only)
    realizes = UC-003, UC-004
  }
}

package "Shared boundary parts and dialogs" {
  class "CLS-007 PortalShell" as B7 <<boundary>> {
    renders = topbar (identity chip, [Sign out]),
              sidebar, content area
    controls = four employee nav entries always;
               three HR nav entries for the
               HR AD group only
    realizes = UC-001 (the shell every screen is
               rendered inside); the two-level
               visibility of CON-011
  }
  class "CLS-008 DayCorrectionPanel" as B8 <<boundary>> {
    controls = Clock In, Clock Out, reason,
               [Save correction] / [Cancel]
    realizes = UC-004
  }
  class "CLS-009 UnpublishDialog" as B9 <<boundary>> {
    controls = [Unpublish] / [Cancel]
    realizes = UC-008
  }
  class "CLS-010 EditNewsForm" as B10 <<boundary>> {
    controls = prefilled Title, Body, Date,
               Category, featured flag,
               [Save changes] / [Cancel]
    realizes = UC-007
  }
  class "CLS-011 RefusalMessage" as B11 <<boundary>> {
    renders = what is missing or refused,
              and why - never a silent failure
    realizes = the refusal and degraded state of
               UC-004, UC-005, UC-006, UC-007, UC-010
  }
}

package "Controllers - one per screen group, holding no rule of its own" {
  class "CLS-012 ClockingController" as C1 <<controller>> {
    realizes = UC-001
  }
  class "CLS-013 ClockingHistoryController" as C2 <<controller>> {
    realizes = UC-002, UC-003
  }
  class "CLS-014 NewsController" as C3 <<controller>> {
    realizes = UC-005, UC-009
  }
  class "CLS-015 DirectoryController" as C4 <<controller>> {
    realizes = UC-010, UC-011
  }
  class "CLS-016 PublishNewsController" as C5 <<controller>> {
    realizes = UC-006, UC-007, UC-008, UC-009
  }
  class "CLS-017 ClockingReportController" as C6 <<controller>> {
    realizes = UC-003, UC-004
  }
  class "CLS-018 SessionController" as C7 <<controller>> {
    realizes = the session precondition
               of every use case (CON-003)
  }
}

B7 --> B1
B7 --> B2
B7 --> B3
B7 --> B4
B7 --> B5
B7 --> B6

B3 --> B10
B3 --> B9
B6 --> B8
B11 ..> B1
B11 ..> B5
B11 ..> B8
B11 ..> B10

B1 --> C1
B2 --> C2
B2 --> C6
B3 --> C3
B3 --> C5
B4 --> C4
B5 --> C5
B6 --> C6
B7 --> C7

note bottom of B7
  The shell is the only place the two authorization levels (CON-011)
  are visible: an HR entry is rendered only for a member of the HR
  AD group. Hiding an entry is not the check - the controller checks
  again, because a hidden entry is not a control.
end note

note bottom of B2
  The design input renders [Export CSV (HR)] as a ghost button in the
  header of the clocking-table card, visible to the HR Administrator
  only. It triggers the same FR-005 export as CLS-006 - one calendar
  month, all employees - for the month the card names. That is the only
  HR control on this screen: no correction action renders on any row
  (FR-009), and the employee's own history is the whole table.
end note

note bottom of B1
  CLS-001 is the one boundary class that holds state in the browser:
  the pressId of an unconfirmed press, kept for at most five minutes and
  posted unchanged with every retry. The button state is re-read from the
  recorded day after a confirmation, after a retry that succeeds, and
  after the window expires - the browser never decides that the employee
  is clocked in (CON-006). CLS-012 passes the client's pressId to the
  clocking record; it mints no identifier of its own.
end note

note bottom of B11
  Every refusal and every degraded state the use cases declare has a
  rendered message: the required field (UC-006 A1, UC-007 A1), the
  reason required (UC-004 A1), the day shape (UC-004 A2), "no employee
  matches" (UC-010 A1), "the directory cannot be read now" (UC-010
  A2), "the news cannot be read now" (UC-005 EX2), "the export could
  not be produced" (UC-003 A3), "the month has no clockings"
  (UC-002 A1), "no news matches the filter" (UC-005 A2).
end note

note bottom of C7
  The session controller resolves the actor's identity and their HR
  group membership from the authenticated session (CON-003, CON-008).
  No screen and no controller accepts an employee identifier from a
  request parameter.
end note
@enduml
```

**Realizes edges of this layer.** Each class above carries a row in `## Traceability`: CLS-001 – CLS-017 carry a `Realizes` row naming the use cases its `realizes` note names, and CLS-018 carries a `Derives` row from CON-003 and CON-011. The note on the class and the row in the table name one set — the same use cases, and a declared requirement alongside them only where the use case refines that requirement (FR-004, FR-005, FR-006, FR-007, FR-008, FR-011). The Traceability table owns the declared edge; an edge named in the table and absent from the graph is a gap in the chain, not a different declaration.

### Wireframes — the primary screens

Salt wireframes for the six screens and the day correction panel, matching the design input's layout. The Implementer builds from these; the palette, typography and spacing tokens are the design input's and are not repeated here.

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [**Home**]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [Clocking report]
      [Worker categories]
    } |
    {
      "Good morning, Miguel"
      "Monday, June 22 - 08:14 - Corporate network"
      .
      { "Today's clocking" | "(*) Present since 08:02" }
      {
         "08:14" | [Clock Out]
      }
      "Clock-in recorded today at 08:02. Press Clock Out when your shift ends."
      "The record is immediate (< 1 s) and is audited with your username and the exact time."
      .
      { "Featured" | "" }
      {
        { "HR" | "**New summer schedule starting July 1**" | "Compressed hours 7:00-15:00 Monday to Friday." }
      }
      [View all news ->]
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [**Clock In/Out**]
      [News]
      [Directory]
    } |
    {
      { "My clocking history - June 2026" | [Export CSV (HR)] }
      .
      {
        # | Date | Clock In | Clock Out | Hours | Status
        | Mon Jun 22 | 08:02 | -- | -- | In progress
        | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | Complete
        | Thu Jun 18 | 08:10 | 17:00 | 8h 50m | Complete
        | Wed Jun 17 | 08:05 | 16:58 | 8h 53m | Complete
      }
      .
      "No correction action exists here. To fix a day, ask HR."
      "The current month only. No other employee appears in this table."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [**News**]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [Clocking report]
    } |
    {
      { HR | **New summer schedule starting July 1** | "Compressed hours 7:00-15:00 Monday to Friday." }
      .
      "News and announcements"
      { [**All**] | [General] | [HR] | [IT] | [Events] }
      .
      { HR - Jun 20, 2026 - by Laura Gomez | **New summer schedule starting July 1**
        Compressed hours 7:00-15:00 Monday to Friday during July and August. }
      .
      { IT - Jun 18, 2026 - by IT Support | **Corporate email migration on Saturday**
        Email service will be unavailable on Saturday from 8:00 to 12:00. }
      .
      { Events - Jun 15, 2026 - by Laura Gomez | **Open house - Havana office**
        We hold our annual open house on Friday the 27th. }
      .
      "Read-only for employees - no comments or reactions."
      "HR only:  [Edit]  [Unpublish]  [ ] Featured on the home banner"
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [**Directory**]
    } |
    {
      "Employee directory"
      { "Search by name..." | [^All departments^] | [^All offices^] | [^All categories^] | [Search] }
      .
      {
        { **Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time
        } | {
          **Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : --
        } | {
          **Ana Ramirez** - IT Analyst
          Department : IT
          Office     : Santiago
          Email      : a.ramirez@cubacorp.cu
          Extension  : 2310
          Category   : Contractor
        }
      }
      .
      "HR only - one extra action on each card:  [Worker category]"
      "Corporate data only. Name, job title, department, office, email and extension are read from Active Directory - read only, never edited here. Worker category is the one field the portal owns; HR assigns or clears it from this screen."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [**Publish news**]
      [Clocking report]
      [Worker categories]
    } |
    {
      "Publish news"
      .
      { Title    | "New summer schedule starting July 1                " }
      { Date     | "2026-06-20                                       " }
      { Category | [^HR                ^] }
      { Body     |
        "Compressed hours 7:00-15:00 Monday to Friday during
        July and August. Each office will announce its own
        exceptions.                                          "
      }
      { | [X] Featured on the home banner }
      .
      { "Ticking this clears the featured flag on the item
        currently on the home banner." | [Cancel] | [Publish] }
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [**Clocking report**]
      [Worker categories]
    } |
    {
      "Clocking report"  { [^June 2026^] | [Export CSV] }
      .
      {
        # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | -- | -- | N | [Correct day]
        | m.torres | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | N |
        | a.ramirez | Fri Jun 19 | 09:00 | 17:30 | 8h 30m | Y |
        | l.gomez | Thu Jun 18 | 08:10 | 17:00 | 8h 50m | N |
      }
      .
      "One line per employee per day that has at least one clocking. Days with no clockings produce no line."
      "Export covers the calendar month, Europe/Madrid: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected."
      "The table shows Hours as h m; the CSV carries decimal hours with two decimals, computed from the recorded times."
      "A missing clock-out exports ClockOut and HoursWorked EMPTY - never a zero."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    "Correct or insert a clocking - Miguel Torres - Mon Jun 22"
    .
    {
      "Recorded as it stands"
      { Date | Mon Jun 22 }
      { Clock In | 08:02 }
      { Clock Out | -- }
      .
      "Corrected or inserted values"
      { Clock In  | "08:02      " }
      { Clock Out | "17:00      " }
      { Reason    | "                                        " }
      { | "Required. Free text." }
      .
      { [Cancel] | [Save correction] }
      .
      "The original record is never overwritten and never deleted - the correction appends."
    }
  }
}
@endsalt
```

### UI Patterns — the conventions every screen follows

Published once, for the Designer detailing the view classes, the Implementer building the screens and the Technical Writer documenting them. A new screen or control that departs from a pattern here is a Change Request to the mandatory design input.

| Pattern | Rule | Source |
|---|---|---|
| One shell, one navigation | Topbar (product name, identity chip, `Sign out`) + sidebar + content area on every screen. The sidebar is the only navigation; there is no breadcrumb and no back button in the content area. | design input |
| Two-level visibility | The sidebar exposes the four employee entries to everyone; the three HR entries render only for a member of the HR AD group. Hiding an entry is not the check — the controller checks again. | CON-011 |
| One primary action per screen | Each screen carries at most one primary button. Home's primary is the clocking button; the publish form's is `Publish`; the day panel's is `Save correction`. | design input, FR-007 |
| State-dependent primary control | The clocking button renders `Clock In` (accent green) when no pair is open today, `Clock Out` (danger red) when one is, and no button at all when a pair is completed. Its state is read from the recorded day, never from the browser's clock. | FR-007, CON-006 |
| One press, one key | The clocking button generates the `pressId` once per press in the browser and posts it with the form; every retry carries the same value, the controller mints none. A replayed press therefore records one row, never two. | R003, UC-001 A1, INT-001 |
| The browser holds the press, not the answers | While a press is unconfirmed the card states it is not recorded yet and the time left in the five-minute window. No optimistic confirmation, no "present since" badge before the server has recorded, and no cached directory, news or clocking history anywhere. | Scope Statement, NFR-002, UC-001 A1 |
| Confirmation over confirmation page | A successful write closes the form or panel and shows the result in place — no separate success page, no modal success box. Only a destructive-looking act (unpublish) asks first. | design input, UC-001, UC-008 |
| Refusal in place | A refused write leaves the form open and states, next to the field or above the actions, what is missing or refused and why. Nothing is written and nothing silently fails. | UC-004 A1, UC-004 A2, UC-006 A1, UC-007 A1 |
| Empty means unknown, not zero | A missing clock-out renders as a dash on screen and as an empty field in the export — never `0` and never `00:00`. A worker with no category renders as a dash. | FR-005, CON-009 |
| Read-only fields look read-only | The six AD-sourced fields render as text, not as disabled inputs: no field chrome, no edit form, no save action on the card. A disabled input invites the user to look for the way to enable it. | CON-002 |
| One banner, one featured item | The featured banner renders at the top of the news view and on Home only when exactly one item is featured; with none featured the space is not rendered at all — no empty placeholder. | CON-013 |
| Filter chips, not a query builder | News filtering is a row of chips — `All`, `General`, `HR`, `IT`, `Events` — with the active one highlighted. No drop-down, no date range, no sort control. | design input, FR-008 |
| Tables read as lists, not grids | One row per calendar day (clocking history) or per employee per day (clocking report). No inline editing; the correction action opens the day panel. | design input, FR-005 |
| Time presentation | `HH:mm` 24-hour, Europe/Madrid, no seconds. The running clock on Home is Europe/Madrid. The export keeps the same formats. | CON-004, FR-005 |
| Hours presentation on screen | Hours render in hours and minutes — `9h 05m`, as the design input shows — on SCR-02 and SCR-06. The decimal-hours form applies to the `HoursWorked` column of the CSV only, which the screen does not mirror for this one column. | design input, FR-005 |
| Dates in the interface | Human-readable (`Mon Jun 22`) on screen; ISO 8601 (`2026-06-22`) in the export and in the news date field. | design input, FR-005 |
| Identity is never an input | The actor's identity and HR group membership come from the authenticated session. No screen or controller takes an employee identifier from a query parameter or a form field. | CON-003, CON-008, CON-011 |
| No silent partial answer | Where a source cannot be read (AD, the store), the screen states it and shows no rows — a partial list is never presented as the answer. | UC-010 A2, UC-005 EX2, UC-002 EX1 |
| Accessibility | AA contrast, visible focus, targets at least 40 px, keyboard-only usable — as the design input declares. The clocking button is a single large target; every chip, card action and dialog button is keyboard reachable; focus is never trapped outside a dialog. | design input, CON-015 |
| Target browsers | Current Chrome and Edge on the corporate network; responsive web only, no native app. | CON-015 |
| UI language | English, as the design input declares. | design input |

**Controls the interface does not have.** Each absence is a declared constraint — an implementer who adds one breaches the requirement: no edit form or save action on the directory fields (CON-002); no self-service correction action for the employee (FR-009); no delete, archive or restore on a news item (CON-012); no second featured item and no automatic feature rule (CON-013, FR-010); no draft or save-draft state on a news item (FR-003); no audit view screen (NFR-001); no permission or role administration screen (CON-011); no day with no clocking shown as an absence or a zero (FR-005); no news archive screen and no paging of one (FR-008); no month selector on SCR-02 (FR-004 bounds it to the current month); no service worker, no installable app and no cached read of the directory or the news (Scope Statement — the clocking press is the only client-held state); no server-minted press identifier and no press key minted for anything but the button (R003).

### Usability criteria these screens are built against

Each criterion is measurable and is checked against the screen named. Where the declared scope states no threshold, the criterion says so and no figure is invented.

| Criterion | Target | Where it is checked | Source |
|---|---|---|---|
| Clocking press completes | Under 1 second, press to confirmation shown | SCR-01, the clocking card | NFR-002 |
| Page load, every screen | Under 3 seconds, browser request to displayed and usable | each of the six screens | NFR-002 |
| A clocking is reachable without hunting | One press from the first screen after sign-in — the clocking card is on Home, the landing screen | SCR-01 | FR-007, design input |
| A replayed press records one row | A second submission of the same press — double click, resubmission after a lost response, a retry inside the five-minute window — creates no second record and no second clock-out | SCR-01, the clocking card | R003, CON-006, UC-001 A1 |
| The retry window is visible and bounded | While a press is unconfirmed the card states the press is not recorded yet and the time left; at five minutes the press is abandoned and the button returns | SCR-01, the clocking card | Scope Statement, UC-001 A1 |
| A mistake in a day has a visible route | No correction control exists on SCR-02; the employee is told to ask HR | SCR-02 | FR-009 |
| The featured banner is unambiguous | At most one banner rendered; none rendered when no item is featured | SCR-01, SCR-03 | CON-013 |
| Every refusal is explained | A refused write states what is missing and writes nothing | SCR-05, SCR-06, D-DAY, D-EDIT | UC-004 A1, UC-006 A1, UC-007 A1 |
| Empty is distinguishable from zero | A missing clock-out renders as a dash and exports empty | SCR-02, SCR-06, the CSV | FR-005 |
| Directory data is visibly read-only | No input element on any AD-sourced field; no save action on a card for them | SCR-04 | CON-002 |
| Keyboard-only operation | Every control reachable and operable from the keyboard, focus visible throughout | all six screens | design input, CON-015 |
| Contrast | AA contrast on text, chips, status tags and the two clocking button states | all six screens | design input |
| Target size | Interactive targets at least 40 px | all six screens | design input |

No task-completion time, error-rate ceiling, learning-curve maximum or usability-test population is declared in the declared scope, and none is invented here. No accessibility standard beyond the design input's own AA / visible-focus / 40 px / keyboard-only statement is declared.

### The clocking press — the one state the browser holds

The declared Scope Statement includes an offline clocking retry, browser-held, of up to five minutes, and excludes every other offline behaviour — no PWA, no service worker, no installable app, no client cache of the directory or the news. This subsection is that behaviour at the interface layer: what the clocking card holds, for how long, and what it must never claim. It is the caller of `INT-001 press(adUserId, pressId)`, whose contract requires the key to be generated by the card once per press and carried unchanged across every retry.

```plantuml
@startuml
title Clocking press lifecycle - the state of one press on the SCR-01 clocking card (UC-001 A1, R003)

hide empty description

[*] --> IDLE : card rendered, day state read from the recorded day
state "IDLE\n[Clock In] or [Clock Out] shown" as IDLE
state "PRESS_KEY_MINTED\npressId generated once in the browser" as GEN
state "SENDING\nform posted carrying the pressId" as SEND
state "CONFIRMED\nconfirmation shown, day re-read" as CONF
state "RETRYING\npress held in the browser, same pressId" as RETRY
state "EXPIRED\n5 minutes elapsed, press not recorded" as EXP

IDLE --> GEN : [Clock In] or [Clock Out] pressed
GEN --> SEND : form posted with the pressId
SEND --> CONF : [recorded, confirmation shown] (NFR-002)
SEND --> RETRY : [request failed, no response received]
RETRY --> CONF : [retry with the same pressId recorded]
RETRY --> RETRY : [attempt failed] next attempt, same pressId
RETRY --> EXP : [5 minutes elapsed since the press]
EXP --> GEN : [the employee presses again] a new pressId
CONF --> [*] : confirmation read

note right of GEN
  One press, one key. The pressId is generated in the
  browser per press and posted with the form; every retry
  of that press carries it unchanged until the press is
  confirmed or five minutes elapse. A replay with the same
  pressId records one row. No identifier is minted for a
  second press after EXPIRY - that is a new press.
end note

note right of RETRY
  The only offline behaviour in scope: the browser holds
  the press, not the answers. The card stays on SCR-01 and
  states the press is not recorded yet and how long
  remains. No other screen caches anything.
end note

note bottom of EXP
  The press is not accepted. The card states it and offers
  the button again, with the day state read from the
  recorded day - never from the browser's assumption.
end note
@enduml
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [**Home**]
      [Clock In/Out]
      [News]
      [Directory]
    } |
    {
      "Good morning, Miguel"
      "Monday, June 22 - 08:15 - Corporate network"
      .
      { "Today's clocking" | "! Not recorded yet - retrying" }
      {
         "08:15" | [Clock Out]
      }
      "Your Clock Out press has not been recorded yet. Retrying - 4 min 12 s left."
      "Keep this page open. The press is held in this browser with the same press key on every attempt, so it is recorded once, never twice."
      .
      { "The portal's only offline behaviour: the browser holds this press for up to five minutes. No other screen caches anything." }
    }
  }
}
@endsalt
```

| Rule | What the interface must do | Source |
|---|---|---|
| One press, one key | `[Clock In]` / `[Clock Out]` generates the `pressId` once per press in the browser and posts it with the form. Every retry of that press carries the same value. CLS-012 passes it to `INT-001 press(adUserId, pressId)` and mints no identifier of its own — a server-minted key makes a replayed press a second row. | UC-001 A1, R003, INT-001 |
| Retry window | Five minutes from the press. While the window runs the card stays on SCR-01 and states the press is not recorded yet and the time left. At expiry the press is abandoned, the card says so, and the button returns; a new press mints a new key. | Scope Statement, UC-001 A1 |
| Recorded, never claimed | The card shows a confirmation only after the server has recorded the press. Until then it says the press is not recorded yet — no optimistic "present since" badge, no disabled button standing in for a record. | NFR-002, UC-001 |
| Day state is the server's | The button's state (`[Clock In]`, `[Clock Out]`, none) is read from `INT-001 status` after a confirmation, after a retry that succeeds and after the window expires. The browser never decides that the employee is clocked in. | CON-006, FR-007 |
| Nothing else is held | The press key is the only client-held state. No directory result, no news list and no clocking history is cached in the browser; a failed read shows the degraded message and no rows. | Scope Statement, UC-002 EX1, UC-005 EX2, UC-010 A2 |
| A press is not a page view | Leaving SCR-01 and returning does not create a press and does not mint a key. Only the button press does. | UC-001, R003 |
| Reachable without hunting, still | The clocking card remains on the landing screen after sign-in: a press is one click from the first screen, and the retry state adds no navigation step. | FR-007, NFR-002 |

## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| CLS-001 | UC-001, FR-007 | Realizes | — |
| CLS-002 | UC-002, UC-003, FR-004 | Realizes | — |
| CLS-003 | UC-005, UC-009, FR-008 | Realizes | — |
| CLS-004 | UC-010, UC-011, FR-006 | Realizes | — |
| CLS-005 | UC-006, FR-011 | Realizes | — |
| CLS-006 | UC-003, UC-004, FR-005 | Realizes | — |
| CLS-007 | UC-001, CON-011 | Realizes | — |
| CLS-008 | UC-004, FR-009 | Realizes | — |
| CLS-009 | UC-008, FR-001 | Realizes | — |
| CLS-010 | UC-007, FR-003 | Realizes | — |
| CLS-011 | UC-004, UC-005, UC-006, UC-007, UC-010 | Realizes | — |
| CLS-012 | UC-001 | Realizes | — |
| CLS-013 | UC-002, UC-003 | Realizes | — |
| CLS-014 | UC-005, UC-009 | Realizes | — |
| CLS-015 | UC-010, UC-011 | Realizes | — |
| CLS-016 | UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| CLS-017 | UC-003, UC-004 | Realizes | — |
| CLS-018 | CON-003, CON-011 | Derives | — |
| ACL-001 | UC-001 | Realizes | — |
| ACL-002 | UC-001, UC-004 | Realizes | — |
| ACL-003 | UC-001, UC-002, UC-004 | Realizes | — |
| ACL-004 | UC-001, UC-004 | Realizes | — |
| ACL-005 | UC-001 | Realizes | — |
| ACL-006 | UC-003 | Realizes | — |
| ACL-007 | UC-003 | Realizes | — |
| ACL-008 | UC-003 | Realizes | — |
| ACL-009 | UC-003 | Realizes | — |
| ACL-010 | UC-010 | Realizes | — |
| ACL-011 | UC-010 | Realizes | — |
| ACL-012 | UC-010 | Realizes | — |
| ACL-013 | UC-011 | Realizes | — |
| ACL-014 | UC-010, UC-011, UC-003 | Realizes | — |
| ACL-015 | CON-003, CON-011 | Derives | — |
| ACL-016 | UC-010, UC-003 | Realizes | — |
| ACL-017 | CON-004 | Derives | — |
| ACL-018 | CON-003, CON-008, CON-011 | Derives | — |
| ACL-019 | NFR-001, CON-010 | Derives | — |
| SEQ-001 | UC-001 | Realizes | — |
| SEQ-002 | UC-003 | Realizes | — |
| SEQ-003 | UC-010 | Realizes | — |
| SEQ-004 | UC-004 | Realizes | — |
| SEQ-005 | UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| SEQ-006 | UC-011 | Realizes | — |
| SEQ-007 | UC-005 | Realizes | — |
| SEQ-008 | UC-002 | Realizes | — |
| CLS-019 | UC-001, UC-004 | Realizes | — |
| CLS-019 | — | DependsOn | INT-005 |
| CLS-019 | — | DependsOn | INT-007 |
| CLS-019 | — | DependsOn | INT-009 |
| CLS-019 | — | DependsOn | INT-010 |
| CLS-020 | UC-001, UC-002, UC-004 | Realizes | — |
| CLS-021 | UC-001, UC-004 | Realizes | — |
| CLS-022 | UC-001 | Realizes | — |
| CLS-023 | UC-003 | Realizes | — |
| CLS-023 | — | DependsOn | INT-005 |
| CLS-023 | — | DependsOn | INT-006 |
| CLS-023 | — | DependsOn | INT-009 |
| CLS-023 | — | DependsOn | INT-010 |
| CLS-024 | UC-003 | Realizes | — |
| CLS-025 | UC-003 | Realizes | — |
| CLS-026 | UC-010, UC-003 | Realizes | — |
| CLS-026 | — | DependsOn | INT-006 |
| CLS-027 | UC-010 | Realizes | — |
| CLS-028 | UC-011, UC-010, UC-003 | Realizes | — |
| CLS-028 | — | DependsOn | INT-007 |
| CLS-028 | — | DependsOn | INT-009 |
| CLS-028 | — | DependsOn | INT-010 |
| CLS-029 | UC-010, UC-011, UC-003 | Realizes | — |
| CLS-030 | CON-003, CON-011 | Derives | — |
| CLS-031 | UC-010, UC-003 | Realizes | — |
| CLS-032 | CON-004 | Derives | — |
| CLS-033 | CON-003, CON-008, CON-011 | Derives | — |
| CLS-034 | NFR-001, CON-010 | Derives | — |
| CLS-035 | UC-004, UC-006, UC-007, UC-008, UC-009, UC-011 | Realizes | — |
| CLS-035 | — | DependsOn | INT-009 |
| CLS-036 | UC-005, UC-009 | Realizes | — |
| CLS-036 | — | DependsOn | INT-009 |
| CLS-036 | — | DependsOn | INT-010 |
| CLS-037 | UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| CLS-037 | — | DependsOn | INT-007 |
| CLS-037 | — | DependsOn | INT-009 |
| CLS-037 | — | DependsOn | INT-010 |
| CLS-038 | UC-005, UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| CLS-039 | NFR-004 | Derives | — |
| INT-001 | UC-001, UC-002, UC-004 | Realizes | — |
| INT-002 | UC-003 | Realizes | — |
| INT-003 | UC-005 | Realizes | — |
| INT-004 | UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| INT-005 | UC-010, UC-003 | Realizes | — |
| INT-006 | UC-011, UC-010 | Realizes | — |
| INT-007 | NFR-001, CON-010 | Derives | — |
| INT-008 | CON-003, CON-011 | Derives | — |
| INT-009 | NFR-004, CON-006, CON-013 | Derives | — |
| INT-010 | CON-004 | Derives | — |
| TBL-001 | CLS-021, CLS-020, CLS-022, CLS-024 | Specifies | — |
| TBL-002 | CLS-034 | Specifies | — |
| TBL-003 | CLS-038 | Specifies | — |
| TBL-004 | CLS-028, CLS-027 | Specifies | — |
