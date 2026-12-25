## Document Control

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved

## Use-Case Diagram

```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle

title Cuba Corp Portal - Use-Case Diagram (Inception outline, actor goals)

actor "Employee" as EMP
actor "HR staff" as HR
actor "Active Directory" as AD <<external system>>
actor "Keycloak (OIDC)" as KC <<external system>>

rectangle "Cuba Corp Portal" {
  package "UC01 Clocking" {
    usecase "UC-001\nClock in / Clock out" as UC001
    usecase "UC-002\nView own clocking history\n(current month)" as UC002
    usecase "UC-003\nExport monthly clocking\nreport (CSV)" as UC003
    usecase "UC-004\nCorrect or insert\na clocking" as UC004
  }
  package "UC02 News" {
    usecase "UC-005\nRead and filter news" as UC005
    usecase "UC-006\nPublish news" as UC006
    usecase "UC-007\nEdit published news" as UC007
    usecase "UC-008\nUnpublish news" as UC008
    usecase "UC-009\nFeature or unfeature\nnews" as UC009
  }
  package "UC03 Directory" {
    usecase "UC-010\nSearch employee\ndirectory" as UC010
    usecase "UC-011\nAssign or clear\nworker category" as UC011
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

UC010 --> AD : LDAP read (CON-002)
UC011 --> AD : resolve AD user id (CON-016)
KC ..> UC001 : <<authenticates session>>\nCON-003, precedes every UC

note right of HR
  HR staff = member of the HR AD group.
  Two authorization levels only (CON-011):
  HR and everybody else. An HR member is
  also an employee and may run the
  employee UCs.
end note

note bottom of UC001
  Alternative flow: network unreachable on press -
  the clocking is held in the browser and retried
  up to 5 minutes. Not a separate use case.
end note

note bottom of UC010
  Every listed worker category is the local
  AD user id -> category link (CON-016); the
  six identity fields come from AD (CON-002).
end note
@enduml
```

The system boundary is the rectangle. Inside it: eleven use cases in the three declared areas — clocking (UC01), news (UC02), directory (UC03). Outside it: three actors on the boundary line. `Active Directory` is read over LDAP and never written. `Keycloak` authenticates every session; it is not a use case (a cross-cutting mechanism), and its constraint lives in the Supplementary Specification.

## Actors
| Actor | Type | Who / what | How it uses the portal | Declared in |
|---|---|---|---|---|
| Employee | Human, primary | Any of the 200 Cuba Corp employees in the three offices, authenticated with corporate credentials | Clocks in and out, views their own month's clockings, reads and filters news, searches the directory | STK-002, FR-007, FR-004, FR-008, FR-006 |
| HR staff | Human, primary | A member of the HR AD group (two authorization levels, CON-011) — the HR Director is one of them. Named `HR Administrator` in the mandatory design input; the same actor under two labels | Runs every employee use case, plus exports the monthly CSV, corrects or inserts clockings, publishes, edits, unpublishes and features news, assigns or clears worker categories | STK-003, CON-011, FR-009, FR-005, FR-011, FR-003, FR-001, FR-010, FR-002 |
| Active Directory | External system | LDAP directory operated by the Infrastructure team (STK-004) | Supply of the six identity fields of the directory; resolver of the AD user id behind a worker-category link. Read-only for the portal | CON-002, CON-016, STK-004 |
| Keycloak | External system | OIDC provider federating Active Directory, operated by STK-004, its client already registered | Authenticates every session before any use case runs. Not a use case; a cross-cutting constraint | CON-003, STK-004 |

Two actor types are deliberately absent because the declared scope excludes them: no time-based trigger exists (no scheduled report, no batch job — the monthly export is HR-initiated, FR-005), and no hardware device exists (no biometric clocking; AD username/password only). There is no administrative actor beyond HR: no permission administration screen and no role matrix exists (CON-011).

## Use-Case Survey
Priority is MoSCoW. Volatility is assessed on two axes: does this change for Cuba Corp over time, and does it differ across the three offices today.

| UC | Name | Primary actor | Source | Priority | Volatility |
|---|---|---|---|---|---|
| UC-001 | Clock in / Clock out | Employee | Source: FR-007 | Must | Medium |
| UC-002 | View own clocking history (current month) | Employee | Source: FR-004 | Must | Low |
| UC-003 | Export monthly clocking report (CSV) | HR staff | Source: FR-005 | Must | Medium |
| UC-004 | Correct or insert a clocking | HR staff | Source: FR-009 | Must | Low |
| UC-005 | Read and filter news | Employee | Source: FR-008 | Must | Low |
| UC-006 | Publish news | HR staff | Source: FR-011 | Must | Low |
| UC-007 | Edit published news | HR staff | Source: FR-003 | Must | Low |
| UC-008 | Unpublish news | HR staff | Source: FR-001 | Must | Low |
| UC-009 | Feature or unfeature news | HR staff | Source: FR-010 | Must | Low |
| UC-010 | Search employee directory | Employee | Source: FR-006 | Must | Medium |
| UC-011 | Assign or clear worker category | HR staff | Source: FR-002 | Must | Low |

### Volatility notes

| UC | Why the volatility is what it is |
|---|---|
| UC-001 | The clocking definition is fixed today (CON-006: one pair per employee per calendar day, never crossing midnight) but the offline retry of up to five minutes is the one behaviour whose boundary — a browser-held buffer — is the most likely thing to be revisited. |
| UC-003 | The column contract is fixed verbatim in FR-005 and the timezone is fixed in CON-004, but the export's format is the artefact most exposed to HR's evolving reporting habit — the place where a change request would arrive first. |
| UC-010 | The six fields are fixed by CON-002, but which LDAP attributes are actually populated is exactly risk R001 and may differ per office — a volatility the data, not the requirement, carries. |
| All others | The declared constraint fixes them: the four categories (CON-001), the immutable clocking record (CON-010), the two-level authorization (CON-011), the no-delete news rule (CON-012), the single-featured invariant (CON-013), the descriptive-only category (CON-014). |

### Architecturally significant use cases — detailed in Inception

Inception details 10–20 % of the model. These three force architectural decisions:

| UC | What it forces |
|---|---|
| UC-001 | The offline retry, the status-dependent button and the under-1-second response (NFR-002) — plus the session/attribute contract with Keycloak and AD. |
| UC-003 | The exact CSV contract, the Europe/Madrid boundary and the empty-not-zero rule — a data-read contract whose wrong implementation silently corrupts HR's report. |
| UC-010 | A live, read-only LDAP read on every search over 3 offices, with the AD user id → category link (CON-016) joined in, and R001 hanging over attribute completeness. |

### Declared area tags

The declared scope groups its requirements into three areas it labels `UC01` (clocking), `UC02` (news) and `UC03` (directory). Those are grouping tags of the declared input, not use-case identifiers. The use cases of this model are numbered `UC-001`..`UC-011`; the declared area is carried in the Survey's group column and nowhere else. A reference of the form `UC01` is an area; `UC-001` is a use case.

## Use-Case Specifications

### UC-001 — Clock in / Clock out

**Primary actor:** Employee. **Source:** FR-007. **Priority:** Must. **Volatility:** Medium.

**Trigger:** the employee opens the main screen, or presses the clocking button.
**Precondition:** an authenticated session (CON-003); the employee has no open pair for today (CON-006).
**Postcondition:** a clocking record exists for the employee for today (opened or closed), never overwriting a previous one in place (CON-010); the status shown reflects the new state.

**Main flow**
1. The employee opens the main screen.
2. The system shows Clock In or Clock Out according to the employee's current status.
3. The employee presses the button.
4. The system records the exact time in UTC (CON-004) against the employee and today.
5. The system shows a confirmation.
6. The system updates the status and the button label for the next press.

**Alternative flow A1 — the network is unreachable when the button is pressed**
3a. The press cannot reach the portal. The browser holds the clocking and retries it.
3b. If the retry reaches the portal within 5 minutes, the clocking is recorded and the employee sees the confirmation.
3c. Past 5 minutes the clocking is no longer held — the only offline behaviour the portal has.

**Open constraint for the Specification:** the retry must not create a second record if the first request did in fact arrive; the idempotency of a retried press is a design decision recorded in the Supplementary Specification.

### UC-003 — Export monthly clocking report (CSV)

**Primary actor:** HR staff. **Source:** FR-005. **Priority:** Must. **Volatility:** Medium.

**Trigger:** HR asks for the export of a calendar month.
**Precondition:** the actor is a member of the HR AD group (CON-011).
**Postcondition:** a CSV covering one calendar month is produced with the declared columns; no employee data is changed.

**Main flow**
1. HR selects the calendar month.
2. The system collects every clocking of that month, bounded 00:00 on the first day to 23:59:59 on the last, Europe/Madrid (CON-004).
3. The system builds one row per employee per day that has at least one clocking; days with no clockings produce no row.
4. The system writes the columns in this order: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected.
5. A day whose clock-out is missing exports with ClockOut and HoursWorked empty and the row is still exported.
6. Corrected is Y if HR corrected or inserted any clocking of that day, N otherwise.
7. The system returns the CSV.

**Rules the flow carries:** EmployeeId is the AD sAMAccountName from the session (CON-008); HoursWorked is decimal hours with two decimals computed from the recorded clocking times, not from the minute-rounded display values; a worker with no category exports that field blank (CON-009); Date is ISO 8601, ClockIn/ClockOut are 24-hour HH:mm without seconds.

```plantuml
@startuml
title FCU-003 - Export monthly clocking report (UC-003)

start
:HR selects a calendar month;
if (actor in HR AD group?) then (no)
  :offer only the employee UCs (CON-011);
  stop
else (yes)
endif
:read every clocking of the month\n00:00 first day .. 23:59:59 last day,\nEurope/Madrid (CON-004);
partition "one row per employee per day with at least one clocking" {
  :group clockings by employee and calendar date;
  if (day has any clocking?) then (no)
    :no row is produced\n(portal records clockings, not absences);
  else (yes)
    if (clock-out present?) then (yes)
      :ClockOut = HH:mm, HoursWorked = decimal 2 places\nfrom recorded times, not rounded display values;
    else (no)
      :ClockOut and HoursWorked EMPTY,\nrow still exported;
    endif
    :Corrected = Y if HR touched any clocking of the day, else N;
  endif
}
:write EmployeeId (sAMAccountName), FullName,\nWorkerCategory (blank if none), Date, ClockIn,\nClockOut, HoursWorked, Corrected;
:return the CSV to HR;
stop
@enduml
```

### UC-010 — Search employee directory

**Primary actor:** Employee. **Source:** FR-006. **Priority:** Must. **Volatility:** Medium.

**Trigger:** the employee enters a name, department or office in the directory search.
**Precondition:** an authenticated session (CON-003); the corporate network (CON-007).
**Postcondition:** matching entries are shown with their fields; nothing in AD or locally is changed.

**Main flow**
1. The employee enters a search term — a name, a department or an office.
2. The system reads Active Directory over LDAP for the matching users.
3. The system resolves each worker's category from the local AD user id → category link (CON-016).
4. The system shows, per entry: name, job title, department, office, email, extension phone number and worker category.
5. The employee opens an entry's detail.

**Rules the flow carries:** the six AD-sourced fields are read-only in the portal — no edit form, no local copy (CON-002); corporate data only, no private personal information; an employee with no category still appears, that column blank (CON-009); the category is descriptive and never drives access control (CON-014).

**Risk this UC carries:** R001 — if the LDAP attributes are not consistently filled across the three offices, the directory shows gaps.

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| UC-001 | FR-007 | Refines | — |
| UC-002 | FR-004 | Refines | — |
| UC-003 | FR-005 | Refines | — |
| UC-004 | FR-009 | Refines | — |
| UC-005 | FR-008 | Refines | — |
| UC-006 | FR-011 | Refines | — |
| UC-007 | FR-003 | Refines | — |
| UC-008 | FR-001 | Refines | — |
| UC-009 | FR-010 | Refines | — |
| UC-010 | FR-006 | Refines | — |
| UC-011 | FR-002 | Refines | — |
