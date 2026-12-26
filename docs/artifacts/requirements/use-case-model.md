## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: end of Elaboration — not yet achieved
## Use-Case Diagram
```plantuml
@startuml
left to right direction
skinparam packageStyle rectangle

title Cuba Corp Portal - Use-Case Diagram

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
UC011 --> AD : resolve the AD user id (CON-016)
UC003 --> AD : FullName per employee (CON-002)
KC ..> UC001 : <<authenticates session>>\nCON-003, precedes every UC

note right of HR
  HR staff = member of the HR AD group.
  Two authorization levels only (CON-011):
  HR and everybody else. An HR member is
  also an employee and may run the
  employee UCs.
end note

legend bottom right
  Volatility High - the areas of change the
  architecture is decomposed on:
  UC-001 -> COMP-002 Clocking Record
  UC-003 -> COMP-003 Clocking Report
  UC-010 -> COMP-005 Directory and Person Identity
  Every other use case: Volatility Low.
end legend
@enduml
```

The system boundary is the rectangle. Inside it: eleven use cases in the three declared areas — clocking (UC01), news (UC02), directory (UC03). Outside it: four actors on the boundary line. `Active Directory` is read over LDAP and never written. `Keycloak` authenticates every session; it is not a use case (a cross-cutting mechanism), and its constraint lives in the Supplementary Specification. Volatility is carried per use case in the Use-Case Survey — the three High use cases are the ones the candidate architecture is decomposed on.
## Actors
| Actor | Type | Who / what | How it uses the portal | Declared in |
|---|---|---|---|---|
| Employee | Human, primary | Any of the 200 Cuba Corp employees in the three offices, authenticated with corporate credentials | Clocks in and out, views their own month's clockings, reads and filters news, searches the directory | STK-002, FR-007, FR-004, FR-008, FR-006 |
| HR staff | Human, primary | A member of the HR AD group (two authorization levels, CON-011) — the HR Director is one of them. Named `HR Administrator` in the mandatory design input; the same actor under two labels | Runs every employee use case, plus exports the monthly CSV, corrects or inserts clockings, publishes, edits, unpublishes and features news, assigns or clears worker categories | STK-003, CON-011, FR-009, FR-005, FR-011, FR-003, FR-001, FR-010, FR-002 |
| Active Directory | External system | LDAP directory operated by the Infrastructure team (STK-004) | Supply of the six identity fields of the directory; resolver of the AD user id behind a worker-category link. Read-only for the portal | CON-002, CON-016, STK-004 |
| Keycloak | External system | OIDC provider federating Active Directory, operated by STK-004, its client already registered | Authenticates every session before any use case runs. Not a use case; a cross-cutting constraint | CON-003, STK-004 |

Two actor types are deliberately absent because the declared scope excludes them: no time-based trigger exists (no scheduled report, no batch job — the monthly export is HR-initiated, FR-005), and no hardware device exists (no biometric clocking; AD username/password only). There is no administrative actor beyond HR: no permission administration screen and no role matrix exists (CON-011).

## Use-Case Survey
Priority is MoSCoW. Volatility is assessed on two axes: does this change for Cuba Corp over time, and does it differ across the three offices today. `Area` is the declared grouping tag of the requirement (`UC01` clocking, `UC02` news, `UC03` directory) — a grouping of the declared input, not a use-case identifier.

| UC | Area | Name | Primary actor | Source | Priority | Volatility |
|---|---|---|---|---|---|---|
| UC-001 | UC01 | Clock in / Clock out | Employee | Source: FR-007 | Must | High |
| UC-002 | UC01 | View own clocking history (current month) | Employee | Source: FR-004 | Must | Low |
| UC-003 | UC01 | Export monthly clocking report (CSV) | HR staff | Source: FR-005 | Must | High |
| UC-004 | UC01 | Correct or insert a clocking | HR staff | Source: FR-009 | Must | Low |
| UC-005 | UC02 | Read and filter news | Employee | Source: FR-008 | Must | Low |
| UC-006 | UC02 | Publish news | HR staff | Source: FR-011 | Must | Low |
| UC-007 | UC02 | Edit published news | HR staff | Source: FR-003 | Must | Low |
| UC-008 | UC02 | Unpublish news | HR staff | Source: FR-001 | Must | Low |
| UC-009 | UC02 | Feature or unfeature news | HR staff | Source: FR-010 | Must | Low |
| UC-010 | UC03 | Search employee directory | Employee | Source: FR-006 | Must | High |
| UC-011 | UC03 | Assign or clear worker category | HR staff | Source: FR-002 | Must | Low |

### Volatility notes

The three High use cases are the areas of change the candidate architecture is decomposed on: UC-001 → COMP-002 Clocking Record, UC-003 → COMP-003 Clocking Report, UC-010 → COMP-005 Directory and Person Identity. Every other use case is Low, and each is fixed by a declared constraint.

| UC | Why the volatility is what it is |
|---|---|
| UC-001 | High. The shape of a clocking day is fixed (CON-006, CON-010), but the retry semantics of the press — a browser-held buffer of up to 5 minutes, and the idempotency of a replayed press — is the decision most likely to be revisited, and it is where R003 and R002 land. The Clocking Record subsystem exists to encapsulate exactly that decision. |
| UC-003 | High. The column contract is verbatim in FR-005 and the timezone in CON-004, but the export is the artefact most exposed to HR's evolving reporting habit and the first place a change request arrives. R004 carries it. The Clocking Report subsystem exists to encapsulate the contract. |
| UC-010 | High. The six fields are fixed (CON-002) and the read is live with no cache (R006), but which LDAP attributes are populated differs per office right now — R001 is a volatility the data carries, not the requirement. The Directory and Person Identity subsystem encapsulates the AD boundary and the one local link (CON-016). |
| All others | Low — the declared constraint fixes them: the four categories (CON-001), the immutable clocking record (CON-010), the two-level authorization (CON-011), the no-delete news rule (CON-012), the single-featured invariant (CON-013), the descriptive-only category (CON-014). |

### Declared area tags

The declared scope groups its requirements into three areas it labels `UC01` (clocking), `UC02` (news) and `UC03` (directory). Those are grouping tags of the declared input, not use-case identifiers. The use cases of this model are numbered `UC-001`..`UC-011`; the declared area is carried in the Survey's `Area` column and nowhere else. A reference of the form `UC01` is an area; `UC-001` is a use case.

### Architecturally significant use cases

These three are the use cases the architecture is decomposed on: each one encapsulates an area of change (Volatility: High) and carries a registered risk. The Elaboration use-case specifications detail all eleven; these three are the ones the Designer realizes first.

| UC | What it forces | Encapsulated by |
|---|---|---|
| UC-001 | The offline retry and the idempotency of a replayed press (R003, R002), the status-dependent button, the under-1-second response (NFR-002), and the session contract with Keycloak and AD (CON-003). | COMP-002 Clocking Record |
| UC-003 | The exact eight-column CSV contract, the Europe/Madrid month boundary, the empty-not-zero rule and the Corrected flag (R004) — a read contract whose wrong implementation silently corrupts HR's report. | COMP-003 Clocking Report |
| UC-010 | A live, read-only LDAP read on every search over 3 offices (R006) with the AD user id → category link joined in (CON-016), under the completeness risk R001. | COMP-005 Directory and Person Identity |

## Use-Case Specifications
All eleven use cases are specified at Elaboration depth. Each specification carries: trigger, precondition, postcondition, the numbered main flow (3–9 steps), a table of alternative paths (`A-n`) and exception paths (`EX-n`), the rules the flow carries, acceptance criteria in Given-When-Then, and the risk it carries. The activity diagram `FCU-NNN` is the flow of events and is the authoritative statement of the flow — the text around it carries only what a diagram cannot state.

**Conventions of this section**

- `A-n` — an alternative path: a legitimate outcome of the same goal (a different valid branch the actor can take).
- `EX-n` — an exception path: a refusal, a precondition breached, or a failure the flow must survive. Every audited write (NFR-001) carries `EX-` for the audit row failing to write: the transaction rolls back and the write does not land (R005).
- The activity diagram carries swimlanes for the primary actor and the portal; the flow in the diagram and the numbered main flow state the same scenario.
- Acceptance criteria are stated here, in the requirement, because none is declared as an `AC-NNN` in the work order — none is minted.
- The activity diagram is the formal input to Analysis & Design: every step of a flow maps to an interaction the Designer can refine into a sequence diagram.

### UC-001 — Clock in / Clock out

**Primary actor:** Employee. **Source:** FR-007. **Priority:** Must. **Volatility:** High.

**Trigger:** the employee opens the main screen.
**Precondition:** an authenticated OIDC session (CON-003); the corporate network is reachable (CON-007); no clocking pair is completed for today (CON-006).
**Postcondition:** today's clocking row exists in its new state — appended, never overwriting and never deleting an earlier row (CON-010); the status and the button label reflect the new state.

**Main flow**

1. The employee opens the main screen.
2. The system shows Clock In when no pair is open for today, Clock Out when one is.
3. The employee presses the button.
4. The system records the exact press time in UTC against the employee and today's calendar date (CON-004).
5. The system appends a new row; the day's earlier row is untouched (CON-010).
6. The system shows the confirmation and the new status and button label (FR-007).

**A1 — the network is unreachable when the button is pressed:** the browser holds the press and retries it for up to 5 minutes; delivered inside that window the clocking is recorded once and the confirmation shown; past it the press is no longer held. This is the only offline behaviour in scope — no PWA, no service worker, no installable app, no client cache.

**A2 — a pair is already completed for today:** the screen shows the recorded pair and offers no clocking button for today (CON-006). A wrong or missing clocking of that day is HR's to correct or insert (UC-004).

**A3 — a pair is still open at midnight:** the open clocking closes nothing — a pair never crosses midnight (CON-006), so the day is incomplete and follows the missing-clock-out rule: the row exports ClockOut and HoursWorked empty (UC-003).

**Carried into the design:** a retried press must not create a second record when the first request did arrive (idempotency of the press). **Risk:** R003 (concurrent presses on the same employee and date), R002 (employees keeping Excel out of habit).

```plantuml
@startuml
title FCU-001 - Clock in / Clock out (UC-001)

start
:Employee opens the main screen\nin an authenticated OIDC session (CON-003);
if (a clocking pair is already completed today?) then (yes)
  :show the day's recorded pair;\nno clocking button today (CON-006);
  stop
else (no)
endif
if (a pair is open for today?) then (no)
  :button shows "Clock In";
else (yes)
  :button shows "Clock Out";
  note right
    A pair open at midnight closes nothing (CON-006):
    the day is an incomplete day and follows the
    missing-clock-out rule - the row exports ClockOut
    and HoursWorked empty (UC-003).
  end note
endif
:Employee presses the button;
if (the request reaches the portal?) then (yes)
  :record the exact press time in UTC (CON-004)\nagainst the employee and today's calendar date;
  :write a new row - never overwriting\nand never deleting an earlier row (CON-010);
  :show the confirmation and update\nthe status and the button label (FR-007);
  stop
else (no)
  :the browser holds the press\nand retries it for up to 5 minutes;
  if (the retry reaches the portal within 5 minutes?) then (yes)
    :record the clocking once - a press whose first\nrequest did arrive is not recorded twice;
    :show the confirmation;
  else (no)
    :the press is no longer held; nothing is recorded.\nA wrong or missing clocking of the day is HR's\nto correct or insert (UC-004);
  endif
endif
stop
@enduml
```

### UC-003 — Export monthly clocking report (CSV)

**Primary actor:** HR staff. **Source:** FR-005. **Priority:** Must. **Volatility:** High.

**Trigger:** HR opens the clocking report (SCR-06) for a calendar month and requests the export; or HR presses the HR-only `[Export CSV (HR)]` control on the header of the SCR-02 clocking-history card, which exports the month that card names (A4).
**Precondition:** the actor is a member of the HR AD group (CON-011) — checked on the export request itself, not only by hiding the control, at both entry points.
**Postcondition:** a CSV covering one calendar month has been produced with the declared columns; no clocking and no employee data has been changed.

**Main flow**

1. HR opens the clocking report for a calendar month and sees the month's clockings across all employees — one line per employee per day that has at least one clocking.
2. HR requests the export of that month.
3. The system bounds the month — 00:00 on the first day to 23:59:59 on the last day, Europe/Madrid (CON-004).
4. The system resolves each employee's FullName from Active Directory over LDAP (CON-002), reads the worker category from the AD user id → category link — blank where none is set (CON-016, CON-009) — and groups the clockings by employee and calendar date.
5. Per group it builds one row: ClockIn and ClockOut as 24-hour `HH:mm`; HoursWorked as decimal hours with two decimals computed from the recorded clocking times, not from the minute-rounded display values; Corrected = Y when HR corrected or inserted any clocking of that day, N otherwise.
6. A day whose clock-out is missing exports ClockOut and HoursWorked **empty** — a zero would state the employee worked no hours, which is false — and the row is still exported (CON-006).
7. The system writes the columns in this order: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected.
8. The system returns the CSV to HR.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | A day with no clocking | No row is produced — weekends, holidays, sick days and days before the employee joined produce nothing. The portal records clockings, not absences |
| A2 | The employee has no worker category | WorkerCategory is blank on every row of that employee; no default is invented (CON-009) |
| A3 | Active Directory cannot be read | The export is not produced. FullName is AD data and the portal holds no local copy to fall back on (CON-002). The same refusal reaches both entry points |
| A4 | The export is entered from SCR-02 Clocking history instead of SCR-06 | The HR-only `[Export CSV (HR)]` control in the clocking-history card header runs this same export over the month the card names. It is main flow steps 2 to 8 verbatim — the month bound, FullName and the worker category resolved, the eight columns in order, the Europe/Madrid month boundary, empty-never-zero. Step 1 is the one step not repeated: the cross-employee month table is SCR-06's, and the SCR-02 card keeps showing the employee's own clockings for the current month before and after the press. The HR AD group check is made on the press and not only by hiding the control (CON-011). SCR-06 remains the primary screen because it is the one showing the cross-employee month table the export comes from |
| EX1 | The actor is not a member of the HR AD group | The export is refused at either entry point (CON-011); nothing is produced |

**Column contract:** EmployeeId is the AD `sAMAccountName` read from the authenticated session and written as-is — no mapping table (CON-008). Date is ISO 8601 (`2026-06-22`). The eight columns and their order are verbatim FR-005 and are not re-orderable by the implementation. **Risk:** R004 (the export contract is the artefact HR's habit will want changed first).

```plantuml
@startuml
title FCU-003 - Export monthly clocking report (UC-003)

start
:HR opens the clocking report for a calendar month\n(or presses [Export CSV (HR)] on the SCR-02 card,\nexporting the month that card names - A4);
if (the actor is in the HR AD group?) then (no)
  :the report is not offered (CON-011);
  stop
else (yes)
endif
:show the month's clockings across all employees -\none line per employee per day that has a clocking (FR-005);
:HR requests the export of that month;
:bound the month - 00:00 on the first day to\n23:59:59 on the last day, Europe/Madrid (CON-004);
if (Active Directory answers the name lookup?) then (no)
  :the export is not produced - FullName is AD data and\nthe portal holds no local copy to fall back on (CON-002);
  stop
else (yes)
endif
:resolve FullName per employee from AD over LDAP;\nread the category link AD user id to category,\nblank where none is set (CON-016, CON-009);\ngroup the clockings by employee and calendar date;
partition "one row per employee per day that has at least one clocking" {
  if (the day has at least one clocking?) then (no)
    :no row - weekends, holidays, sick days and days\nbefore joining produce nothing\n(the portal records clockings, not absences);
  else (yes)
    if (the clock-out is present?) then (yes)
      :ClockOut = HH:mm (24h, no seconds);\nHoursWorked = decimal hours, two decimals,\nfrom the recorded times and not from the\nminute-rounded display values;
    else (no)
      :ClockOut and HoursWorked EMPTY;\nthe row is still exported;
      note right
        Empty states the value is unknown.
        A zero would state the employee
        worked no hours, which is false.
      end note
    endif
    :Corrected = Y if HR corrected or inserted\nany clocking of that day, else N;
  endif
}
:write one line per row with the columns in this order:\nEmployeeId (sAMAccountName from the session, CON-008),\nFullName, WorkerCategory (blank when none, CON-009),\nDate (ISO 8601), ClockIn, ClockOut, HoursWorked, Corrected;
:return the CSV to HR;
stop
@enduml
```

```plantuml
@startuml
title FCU-003-A4 - the second entry point: the SCR-02 card header control runs the same export (UC-003 A4, UC-002 A4)

|HR staff|
start
:press [Export CSV (HR)] on the header of the\nSCR-02 clocking-history card (UC-002 A4);

|Portal|
if (the actor is in the HR AD group? CON-011) then (no)
  :EX1 - refuse. Hiding the control is not the check;\nthe check is made again here. Nothing is produced;
  stop
else (yes)
endif
:the month exported is the month the card names -\nbound 00:00 first day to 23:59:59 last day, Europe/Madrid;
:continue at main flow step 3 -\nFullName from AD, the category link, one row per\nemployee per day, the eight columns in order,\nempty-never-zero, Corrected = Y where HR touched the day;
note right
  Steps 1 and 2 are not repeated: the cross-employee month
  table is SCR-06's, and the card keeps showing the
  employee's own clockings for the current month.
  One export, two entry points - the content does not vary
  with the entry point. SCR-06 remains the primary screen.
end note
:return the same CSV to HR;
stop
@enduml
```

### UC-010 — Search employee directory

**Primary actor:** Employee. **Source:** FR-006. **Priority:** Must. **Volatility:** High.

**Trigger:** the employee enters a name, a department or an office in the directory search.
**Precondition:** an authenticated OIDC session (CON-003); the corporate network (CON-007).
**Postcondition:** the matching entries are shown with their fields; nothing in Active Directory and nothing locally has been changed.

**Main flow**

1. The employee enters a search term — a name, a department or an office.
2. The employee may narrow the result by worker category (CON-014).
3. The system reads Active Directory over LDAP for the matching users (CON-002).
4. The system resolves each worker's category from the local AD user id → category link (CON-016).
5. The system shows, per entry: name, job title, department, office, email, extension phone number and worker category.
6. The employee opens an entry's detail — the same fields, read live from AD.

**A1 — no user matches:** the system states that no employee matches; nothing is written.

**A2 — Active Directory cannot be read:** the system tells the employee the directory cannot be read now. There is no local copy to fall back on (CON-002) — no cache, no snapshot.

**A3 — an employee has no category:** the employee is still listed, with that column blank (CON-009). No default is invented.

**A4 — the actor is HR:** the entry additionally offers the category assign or clear action (UC-011, FR-002).

**Rules the flow carries:** the six AD-sourced fields are read-only in the portal — no edit form, no local copy, no write-back (CON-002); corporate data only, no private personal information; the category is descriptive and never drives access control (CON-014). **Risk:** R001 — the LDAP attributes may not be filled consistently across the three offices, in which case the directory shows the field empty; the portal neither fills it nor hides the entry. **Risk:** R006 — the live LDAP read on every search, with no cache, against NFR-002's 3-second page load.

```plantuml
@startuml
title FCU-010 - Search employee directory (UC-010)

start
:Employee enters a search term - a name,\na department or an office (FR-006);
:optionally narrows the result by worker category (CON-014);
:query Active Directory over LDAP, read-only (CON-002);
if (Active Directory answers?) then (no)
  :tell the employee the directory cannot be read now;\nno local copy exists to fall back on (CON-002);
  stop
else (yes)
endif
if (any user matches?) then (no)
  :show that no employee matches;\nnothing is written anywhere;
  stop
else (yes)
endif
:for each matching user, resolve the worker category\nfrom the local link AD user id to category (CON-016);
:show per entry: name, job title, department, office,\nemail, extension phone, worker category;
note right
  The six AD-sourced fields are read-only:
  no edit form, no local copy (CON-002, CON-016).
  An employee with no category is listed with
  that column blank (CON-009).
  A field AD holds empty is shown empty: the portal
  neither fills it nor hides the entry (R001).
  Corporate data only - no private personal information.
end note
if (the actor belongs to the HR AD group?) then (yes)
  :the entry additionally offers the category\nassign or clear action (UC-011, FR-002);
else (no)
endif
if (the employee opens an entry?) then (yes)
  :show the entry detail - the same fields,\nread live from AD;
else (no)
endif
stop
@enduml
```

### UC-002 — View own clocking history (current month)

**Primary actor:** Employee. **Source:** FR-004. **Priority:** Must. **Volatility:** Low.

**Trigger:** the employee opens their own clocking view.
**Precondition:** an authenticated OIDC session (CON-003); the employee's `sAMAccountName` is taken from the session and never from a request parameter (CON-008); the corporate network is reachable (CON-007).
**Postcondition:** the employee has seen every day of the current month that carries a clocking, or has been told the month holds none or that the history cannot be read now. Nothing is written.

**Main flow**

1. The employee opens their own clocking view.
2. The system bounds the month — 00:00 on the first day to 23:59:59 on the last day, Europe/Madrid (CON-004).
3. The system reads the clockings of the session employee for that month only, keyed by the session identity (CON-008).
4. Per calendar day holding at least one clocking the system shows Date, ClockIn, ClockOut, HoursWorked and whether HR corrected the day.
5. A day whose clock-out is missing shows ClockOut and HoursWorked empty — empty states the value is unknown, not zero.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | The month holds no clocking for this employee | The system states that the month has no clockings. No line is invented — the portal records clockings, not absences |
| A2 | The employee wants a day corrected | No self-service correction screen exists (FR-009). The employee asks HR outside the portal; HR runs UC-004 |
| A3 | HR reads their own clocking | The same view, own clockings only. The cross-employee read is the monthly export (UC-003) |
| A4 | The actor is HR and presses the `[Export CSV (HR)]` control in the header of this screen's card | The FR-005 export runs over the month this card names — one calendar month, all employees, the same eight columns (UC-003 A4). It is UC-003 main flow steps 2 to 8 verbatim — month bound, FullName resolved from Active Directory, the worker category, the eight columns in order, the Europe/Madrid month boundary. Step 1 is the one step not repeated: the cross-employee month table is SCR-06's, and this card stays the employee's own clockings for the current month before and after the press. The control renders for a member of the HR AD group only (CON-011), and the HR AD group check is made again on the press — hiding the control is not the check |
| EX1 | The store cannot be read | The system states that the history cannot be read now and shows no lines. A partial month is never presented as the month |
| EX2 | The session is absent or expired | The system rejects the request and returns to the Keycloak sign-in (CON-003). Nothing is read |
| EX3 | A calendar day holds more than one pair | A state CON-006 forbids. The day is shown as recorded, never silently dropped — dropping it would hide a data defect from the employee it concerns |

**Rules the flow carries**

- The current month is the whole scope (FR-004): no previous month is offered.
- Only the authenticated employee's own clockings appear; the read is keyed by the session identity (CON-008). The cross-employee read is UC-003.
- A missing clock-out shows empty, never zero.
- The A4 control is a second entry point into UC-003's export and changes nothing about this view: what the card renders below the header is the own month, for an HR member as for anybody else.

**Acceptance criteria**

- Given an employee whose current month holds clockings, when they open their clocking view, then every calendar day of that month holding at least one clocking is shown once, with its ClockIn and its Corrected flag.
- Given a day recorded with a clock-in and no clock-out, when the employee opens the month, then that day is shown with ClockOut and HoursWorked empty, not zero.
- Given clockings recorded in the previous month, when the employee opens their view, then no line of the previous month is shown.
- Given another employee's clockings in the store, when the employee opens their view, then none of them is shown.
- Given an employee who is not in the HR AD group, when they open the view, then the `[Export CSV (HR)]` control is not rendered. Given an HR member, when they press it, then the CSV covers the month the card names for all employees (UC-003 A4), and a press from an actor outside the HR AD group is refused even if the control were reached (CON-011).
- Given an HR member presses the control, when the export is produced, then the card's own table is unchanged — the employee's own clockings, current month only.

```plantuml
@startuml
title FCU-002 - View own clocking history (current month) (UC-002)

|Employee|
start
:Open own clocking view;

|Portal|
if (session valid? CON-003) then (no)
  :EX2 - reject the request and return to the\nKeycloak sign-in. Nothing is read;
  stop
else (yes)
endif
:bound the month - 00:00 on the first day to\n23:59:59 on the last day, Europe/Madrid (CON-004);
if (store readable?) then (no)
  :EX1 - state that the history cannot be read now\nand show no lines. A partial month is never\npresented as the month;
  stop
else (yes)
endif
:read the clockings keyed by the session employee\nonly, never by a request parameter (CON-008);
if (the month holds any clocking?) then (no)
  :A1 - state that the month has no clockings.\nNo line invented - the portal records\nclockings, not absences;
  stop
else (yes)
endif
partition "per calendar day with at least one clocking" {
  if (a clock-out is recorded?) then (yes)
    :show Date, ClockIn, ClockOut, HoursWorked\nand whether HR corrected the day;
  else (no)
    :show the day with ClockOut and HoursWorked EMPTY -\nthe clock-out is unknown, not zero;
  endif
}
note right
  A2 - there is no self-service correction screen (FR-009).
  The employee asks HR outside the portal, HR runs UC-004.
  A3 - HR sees their own clockings here too. The
  cross-employee read is the monthly export (UC-003).
  A4 - for a member of the HR AD group the card header
  also carries the [Export CSV (HR)] control: a second
  entry point into UC-003's export, over the month this
  card names, with actor.isHr checked again on the press.
  The table below it stays own-clockings-only.
  EX3 - a day holding more than one pair (a state CON-006
  forbids) is shown as recorded, not silently dropped.
end note

|Employee|
:read the month;
stop
@enduml
```

```plantuml
@startuml
title FCU-002-A4 - the second export entry point the clocking-history card header carries (UC-002 A4, UC-003 A4)

|Employee|
start
:open SCR-02 Clocking history (UC-002);

|Portal|
:render the current month's own clockings -\nDate, Clock In, Clock Out, Hours, Status (FR-004);
if (the actor belongs to the HR AD group? CON-011) then (yes)
  :render the [Export CSV (HR)] control\nin the clocking-history card header;
  |HR staff|
  :press [Export CSV (HR)] -\nthe month the card names is exported;
  |Portal|
  :the HR AD group is checked again on the press -\nhiding the control is not the check (CON-011);
  if (the actor is in the HR AD group?) then (no)
    :EX1 - the export is refused; nothing is produced;
    stop
  else (yes)
    :run the FR-005 export (UC-003 A4, main flow\nsteps 2 to 8) - one calendar month, all employees,\nthe eight columns, Europe/Madrid;
    :the card's own table is unchanged -\nown clockings, current month only;
  endif
else (no)
  :no export control renders;
endif
stop
@enduml
```

### UC-004 — Correct or insert a clocking

**Primary actor:** HR staff. **Source:** FR-009. **Priority:** Must. **Volatility:** Low.

**Trigger:** an employee asks HR (outside the portal) to fix a day, or HR finds a day to correct while reviewing the month.
**Precondition:** the actor is a member of the HR AD group (CON-011); the corporate network is reachable (CON-007).
**Postcondition:** the day carries the corrected or inserted clocking as a newly appended record; every earlier record of that day is still present and unaltered (CON-010); an audit entry names who, when, the previous value and the free-text reason (NFR-001); Corrected becomes `Y` for that day in the monthly export (FR-005).

**Main flow**

1. HR opens one employee's clocking for one calendar day.
2. The system shows the recorded pair as it stands, or shows the day with no clocking when HR is about to insert.
3. HR enters the corrected or inserted times for that day and a free-text reason.
4. The system appends a new clocking record for the day — the original is never overwritten in place and never deleted (CON-010).
5. The system writes the audit entry in the same database transaction as the clocking row: who, when, the previous value and the free-text reason (NFR-001).
6. The system confirms the change and the day carries Corrected = `Y`.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | The free-text reason is missing or blank | The change is refused. A reason is part of every correction and every insertion (FR-009) |
| A2 | The values break the shape of a day — a second pair, a pair crossing midnight, or a time outside the day | Refused; nothing is written (CON-006) |
| A3 | A clock-out is missing and HR inserts one | The appended record closes the pair; the day then exports its ClockOut and HoursWorked (FR-005) |
| A4 | Two HR members correct the same day | Both records append; none is lost. The last appended record is the effective one and the audit trail holds both with their reasons |
| EX1 | The actor is not a member of the HR AD group | The correction screen is not offered — there is no self-service correction screen (FR-009, CON-011) |
| EX2 | The audit row cannot be written | The transaction rolls back: the clocking row does not land without its audit row (R005) |
| EX3 | The store is unavailable | Nothing is written; the attempt is reported; the day is unchanged |

**Rules the flow carries**

- Immutability: the original record is never overwritten in place and never deleted — a correction appends (CON-010).
- Shape of a day: at most one clocking pair per employee per calendar day; a pair never crosses midnight (CON-006).
- Audit: this is the only audited write that keeps a previous value and a free-text reason (NFR-001). No in-portal audit view screen exists — the trail is read directly from the database.
- Time: entered and displayed in Europe/Madrid, stored in UTC (CON-004).

**Acceptance criteria**

- Given a day recorded with a clock-in and no clock-out, when HR enters the clock-out with a reason, then a new record is appended, the earlier record is still present unaltered, and the day exports its ClockOut and HoursWorked with Corrected = `Y`.
- Given HR enters corrected times with no reason, when the change is submitted, then it is refused and nothing is written.
- Given HR enters a clock-out that falls on the following calendar date, when the change is submitted, then it is refused (CON-006).
- Given HR corrects a day, when the audit is read from the database, then the entry carries who, when, the previous value and the free-text reason.
- Given an employee (not in the HR AD group) opens their own clocking view, when they look for a correction action, then none exists (FR-009).

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single audited-write transaction of step 5.

```plantuml
@startuml
title FCU-004 - Correct or insert a clocking (UC-004)

|HR staff|
start
:Open one employee's clocking for one calendar day;

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - not offered. No self-service correction\nscreen exists for the employee (FR-009);
  stop
else (yes)
endif
if (the day already holds a clocking?) then (yes)
  :show the recorded pair as it stands;
else (no)
  :show the day with no clocking - HR will insert;
endif

|HR staff|
:enter the corrected or inserted times\nand a free-text reason;

|Portal|
if (a free-text reason is given?) then (no)
  :A1 - refuse the change (FR-009):\na reason is part of every correction\nand every insertion;
  stop
else (yes)
endif
if (the values respect CON-006 - at most one pair,\nnever crossing midnight, both inside the date?) then (no)
  :A2 - refuse the change; nothing is written (CON-006);
  stop
else (yes)
endif

|Portal|
:open one database transaction;
:append a NEW clocking row for the day - the original\nis never overwritten in place and never deleted (CON-010);
:append the audit row in the SAME transaction -\nwho, when, the previous value, the free-text reason (NFR-001);
if (both rows written?) then (no)
  :EX2 - roll back. An audited write never lands\nwithout its audit row (R005);
  stop
else (yes)
endif
:commit;

|Portal|
:confirm the change; the day carries Corrected = Y\nin the monthly export (FR-005);
note right
  A3 - a missing clock-out is closed by the appended row:
  the day then exports its ClockOut and HoursWorked.
  A4 - two HR members correcting the same day: both rows
  append, none is lost, and the last appended row is the
  effective one; the audit trail holds both with their reasons.
  EX3 - the store is unavailable: nothing is written and the
  attempt is reported; the day is unchanged.
  No in-portal audit view screen exists - the trail is read
  directly from the database (NFR-001).
end note

|HR staff|
:see the change confirmed;
stop
@enduml
```

### UC-005 — Read and filter news

**Primary actor:** Employee. **Source:** FR-008. **Priority:** Must. **Volatility:** Low.

**Trigger:** the employee opens the news view or picks a category.
**Precondition:** an authenticated OIDC session (CON-003); the corporate network is reachable (CON-007).
**Postcondition:** the employee has read the published news; nothing is written.

**Main flow**

1. The employee opens the news view.
2. The system shows the featured item in a banner at the top when one item is featured; when none is featured, no banner is shown (CON-013).
3. The system lists the published items sorted by date, newest first.
4. The employee filters by category — General, HR, IT, Events — and the list narrows to that category, still newest first.
5. The employee opens an item and reads its body.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | No item is featured | No banner is rendered. The list is unaffected (CON-013) |
| A2 | No item matches the applied category filter | The system states that no news matches the filter. No other list and no archive screen is offered |
| A3 | An item is unpublished | It never appears in the list. Unpublishing hides it and keeps the record (CON-012, UC-008). There is no archive screen, so newest-first plus the category filter is the whole navigation |
| EX1 | The session is absent or expired | The system rejects the request and returns to the Keycloak sign-in (CON-003) |
| EX2 | The news cannot be read | The system states that the news cannot be read now and shows no list. Nothing is served from a client cache — no client cache exists |
| EX3 | The featured item is unpublished between the list and the banner | The banner is not rendered for it; no other item is promoted in its place (CON-013) |

**Rules the flow carries**

- Read-only for employees: no comments, no reactions (FR-008).
- The featured banner is set by HR alone and never by a rule — no most-recent, no most-read, no expiry date (CON-013, FR-010).
- The list is sorted by date, newest first. No other sort order, no archive screen, no paging of an archive is in scope.

**Acceptance criteria**

- Given published items in several categories, when the employee opens the news view, then the items appear newest first and the featured item appears in a banner at the top.
- Given no featured item, when the employee opens the news view, then no banner is rendered.
- Given the employee filters by HR, when the filter is applied, then only published HR items appear, still newest first.
- Given an unpublished item, when the list is rendered, then that item does not appear.
- Given the employee opens an item, when it is rendered, then there is no comment box and no reaction control.

```plantuml
@startuml
title FCU-005 - Read and filter news (UC-005)

|Employee|
start
:Open the news view;

|Portal|
if (session valid? CON-003) then (no)
  :EX1 - reject the request and return to the\nKeycloak sign-in. Nothing is read;
  stop
else (yes)
endif
if (the news can be read?) then (no)
  :EX2 - state that the news cannot be read now;\nshow no list. Nothing is cached client-side;
  stop
else (yes)
endif
if (a news item is featured?) then (yes)
  :show the featured item in a banner at the top\nof the page (CON-013);
else (no)
  :A1 - no banner is shown;
endif
:list the published items newest first -\ntitle, date, category, body;
if (the employee picks a category?) then (yes)
  :narrow the list to General, HR, IT or Events -\nstill newest first;
  if (any item matches?) then (no)
    :A2 - state that no news matches the filter.
    No other list and no archive is offered;
    stop
  else (yes)
  endif
else (no - no filter)
endif

|Employee|
:optionally open an item;

|Portal|
:show the item body;
note right
  A3 - an unpublished item never appears: unpublishing
  hides it and keeps the record (CON-012, UC-008). There is
  no archive screen, so newest-first plus the category filter
  is the whole navigation.
  EX3 - the featured item is unpublished between the list and
  the banner: the banner is not rendered for it.
  Read-only for employees: no comments, no reactions (FR-008).
  The banner is set by HR alone - no most-recent, no most-read,
  no expiry date (CON-013).
end note
stop
@enduml
```

### UC-006 — Publish news

**Primary actor:** HR staff. **Source:** FR-011. **Priority:** Must. **Volatility:** Low.

**Trigger:** HR opens the publishing form.
**Precondition:** the actor is a member of the HR AD group (CON-011); the corporate network is reachable (CON-007).
**Postcondition:** a published news item exists with title, body, date, one of the four categories in use, and its author and timestamp recorded (NFR-001); if the featured flag was set, no other item is featured (CON-013).

**Main flow**

1. HR opens the publishing form and enters title, body, date and one category from the four in use — General, HR, IT, Events.
2. HR may set the featured flag here or leave it unset (FR-010).
3. When the flag is set, the system clears the featured flag on the previously featured item — at most one item is featured at any moment (CON-013).
4. The system stores the item as published.
5. The system writes the audit entry in the same database transaction: author and timestamp (NFR-001).
6. The system shows the published item to HR.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | Title, body, date or a category is missing | The item is not published; the form states what is missing. No draft state exists |
| A2 | HR sets no featured flag | Nothing changes about the banner; a previously featured item stays featured. With none featured, no banner renders |
| A3 | HR wants a change after publishing | The item is edited, not republished (UC-007, FR-003) |
| EX1 | The actor is not a member of the HR AD group | The publishing form is not offered (CON-011) |
| EX2 | The audit row cannot be written | The transaction rolls back: nothing is published without its audit row (R005) |
| EX3 | A category outside the four in use is submitted | Refused. The news category list is the four in use (FR-011) |
| EX4 | Two HR members publish with the featured flag at the same moment | Both items are published; at most one stays featured — the store holds the invariant (CON-013) |

**Rules the flow carries**

- The four categories in use are General, HR, IT, Events (FR-011, FR-008) — a closed list for the news, distinct from the worker-category list of CON-001.
- Featuring is a manual flag HR sets: never automatic, no criteria, no dates, no promotion rule (FR-010, CON-013).
- A news item is never deleted; unpublishing hides it and keeps the record (CON-012).
- Publication is audited with author and timestamp (NFR-001). No in-portal audit view screen exists.

**Acceptance criteria**

- Given HR is a member of the HR AD group, when they submit a complete item, then the item is published, appears in the news list newest first, and an audit row carries the author and the timestamp.
- Given HR submits an item with no category, when the form is submitted, then the item is not published and the form states what is missing.
- Given an item is currently featured and HR publishes a new item with the featured flag set, when the item is published, then the earlier item is no longer featured and exactly one item is featured.
- Given HR publishes an item without the featured flag, when the item is published, then the previously featured item stays featured.
- Given an employee (not in the HR AD group) attempts to reach the publishing form, then the form is not offered.

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single transaction of step 5.

```plantuml
@startuml
title FCU-006 - Publish news (UC-006)

|HR staff|
start
:Open the publishing form;

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - the form is not offered;
  stop
else (yes)
endif

|HR staff|
:enter title, body, date and one category\nfrom the four in use - General, HR, IT, Events;
:optionally set the featured flag (FR-010);

|Portal|
if (title, body, date and one category all given?) then (no)
  :A1 - the item is not published;\nthe form states what is missing.\nNo draft state exists;
  stop
else (yes)
endif
if (the category is one of the four in use?) then (no)
  :EX3 - refuse. The news category list is the\nfour in use and is not extended by the portal (FR-011);
  stop
else (yes)
endif
:open one database transaction;
if (the featured flag is set?) then (yes)
  :clear the featured flag on the previously\nfeatured item, if there is one (CON-013);
else (no)
  :A2 - nothing changes about the banner;\na previous featured item stays featured;
endif
:insert the item as published;
:insert the audit row in the SAME transaction -\nauthor and timestamp (NFR-001);
if (both rows written?) then (no)
  :EX2 - roll back. Nothing is published\nwithout its audit row (R005);
  stop
else (yes)
endif
:commit;

|Portal|
:show the published item;
note right
  A3 - HR wants a change after publishing: the item is
  edited, not republished (UC-007, FR-003).
  EX4 - two HR members feature different items at once:
  the store holds at most one featured item; the second
  transaction un-features the first (CON-013).
  The item is never deleted - unpublish hides it (CON-012).
end note
stop
@enduml
```

### UC-007 — Edit published news

**Primary actor:** HR staff. **Source:** FR-003. **Priority:** Must. **Volatility:** Low.

**Trigger:** HR opens a published item for editing.
**Precondition:** the actor is a member of the HR AD group (CON-011); the item is published; the corporate network is reachable (CON-007).
**Postcondition:** the item carries the edited title, body, date or category and stays published; the audit trail holds the edit exactly as it holds the publication — who and when (NFR-001, FR-003).

**Main flow**

1. HR opens a published item for editing.
2. The system shows the item as it stands — title, body, date, category and featured flag.
3. HR changes what needs correcting. HR may change the featured flag here too (FR-010).
4. The system saves the change; the item stays published — a typo does not force a republish (FR-003).
5. The system writes the audit entry in the same database transaction — who and when, exactly as the publication is audited (NFR-001).
6. The system shows the edited item.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | A required field is emptied — title, body, date or category | The change is refused and nothing is written |
| A2 | The featured flag is set on this item | The previously featured item is un-featured in the same change — at most one item featured at any moment, wherever the change comes from (CON-013) |
| A3 | The item is unpublished | It is not reachable — there is no archive screen. HR does not edit it; it stays hidden and kept for the audit trail (CON-012) |
| EX1 | The actor is not a member of the HR AD group | Editing is not offered (CON-011) |
| EX2 | The audit row cannot be written | The transaction rolls back; the item keeps its earlier text — a change never lands without its audit row (R005) |
| EX3 | The item is unpublished between the open and the save | The save is refused; the item stays unpublished (CON-012) |
| EX4 | The featured flag is cleared on this item | No item is featured; the banner does not render until HR flags one (CON-013) |

**Rules the flow carries**

- The edit records who and when, so the trail shows what the item said when people read it (FR-003, NFR-001).
- The item is never deleted — editing changes it in place; unpublishing is a state (CON-012).
- The four categories in use are General, HR, IT, Events.

**Acceptance criteria**

- Given a published item, when HR corrects its title, then the item shows the corrected title, remains published, and an audit row records who edited and when.
- Given a published item with a body field, when HR empties the body and saves, then the change is refused and the item keeps its earlier body.
- Given another item is featured, when HR sets the featured flag on this item while editing, then exactly one item is featured and the earlier one no longer is.
- Given an unpublished item, when HR attempts to open it for editing, then it is not reachable.

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single transaction of step 5.

```plantuml
@startuml
title FCU-007 - Edit published news (UC-007)

|HR staff|
start
:Open a published item for editing;

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - editing is not offered;
  stop
else (yes)
endif
if (the item is published?) then (no)
  :A3 - an unpublished item is not reachable -\nthere is no archive screen to reach it.\nIt stays hidden and kept (CON-012);
  stop
else (yes)
endif
:show the item as it stands - title, body, date,\ncategory and featured flag;

|HR staff|
:change what needs correcting;\noptionally change the featured flag (FR-010);

|Portal|
if (title, body, date and one category all present?) then (no)
  :A1 - the change is refused and nothing is written;
  stop
else (yes)
endif
:open one database transaction;
:update the item - it stays published;\na typo does not force a republish (FR-003);
if (the featured flag is set on this item now?) then (yes)
  :A2 - clear the flag on the previously\nfeatured item in the same transaction (CON-013);
else (no)
  :EX4 - no item is featured after this change;\nno banner renders until HR flags one (CON-013);
endif
:insert the audit row in the SAME transaction -\nwho and when, exactly as the publication is (NFR-001);
if (both rows written?) then (no)
  :EX2 - roll back. The item keeps its earlier text;\na change never lands without its audit row (R005);
  stop
else (yes)
endif
:commit;

|Portal|
:show the edited item;
note right
  The audit record shows who edited and when, so the trail
  shows what the item said when people read it (FR-003, NFR-001).
  EX3 - the item is unpublished between the open and the save:
  the save is refused, the item stays unpublished.
  The item is never deleted (CON-012).
end note
stop
@enduml
```

### UC-008 — Unpublish news

**Primary actor:** HR staff. **Source:** FR-001. **Priority:** Must. **Volatility:** Low.

**Trigger:** HR asks to unpublish a published item.
**Precondition:** the actor is a member of the HR AD group (CON-011); the item is published.
**Postcondition:** the item is unpublished and hidden from every employee, the record is kept, and an audit entry holds the author and timestamp (CON-012, NFR-001); if the item was featured, no item is featured (CON-013).

**Main flow**

1. HR opens a published item.
2. HR requests that the item be unpublished.
3. When the item is featured, the system clears the featured flag — the banner disappears and no other item is promoted in its place (CON-013).
4. The system sets the item to unpublished and **keeps the record** — a news item is never deleted (CON-012).
5. The system writes the audit entry in the same database transaction: author and timestamp (NFR-001).
6. The system shows the item as no longer published.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | The item was the featured one | The banner disappears and no other item takes its place; if HR wants a banner again, HR flags one (CON-013) |
| A2 | HR wants the item back | It cannot be un-deleted, because it was never deleted. There is no archive screen and no undelete action in scope |
| EX1 | The actor is not a member of the HR AD group | Unpublishing is not offered (CON-011) |
| EX2 | The item is already unpublished | Refused: the record keeps its state. No archive screen and no undelete action exists |
| EX3 | The audit row cannot be written | The transaction rolls back; the item stays published — the unpublish never lands without its audit row (R005) |
| EX4 | Another HR member features the item at the same moment | The store serialises the two changes: an item that ends unpublished is never featured, and at most one item is featured (CON-013) |

**Rules the flow carries**

- Deletion is excluded: unpublishing hides the item and keeps it, because deleting would destroy the audit trail (FR-001, CON-012).
- A consequence for employees: the item no longer appears in the newest-first list (UC-005).
- Unpublishing the featured item un-features it; no other item is promoted to take its place (CON-013).

**Acceptance criteria**

- Given a published item, when HR unpublishes it, then the item no longer appears in the news list for an employee, the record still exists in the store, and an audit row carries the author and the timestamp.
- Given the featured item, when HR unpublishes it, then the banner disappears and no other item is featured.
- Given an unpublished item, when HR attempts to unpublish it again, then the request is refused.
- Given any unpublish, when the store is inspected, then no row of the news table has been deleted.

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single transaction of step 5.

```plantuml
@startuml
title FCU-008 - Unpublish news (UC-008)

|HR staff|
start
:Open a published item;
:request that the item be unpublished;

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - unpublishing is not offered;
  stop
else (yes)
endif
if (the item is published?) then (no)
  :EX2 - refuse. An unpublished item keeps its state;\nthere is no archive screen and no undelete action;
  stop
else (yes)
endif
:open one database transaction;
if (the item is currently featured?) then (yes)
  :A1 - clear the featured flag: the banner disappears\nand no other item is promoted in its place (CON-013);
else (no)
endif
:set the item to unpublished;\nthe record is KEPT - a news item is never deleted (CON-012);
:insert the audit row in the SAME transaction -\nauthor and timestamp (NFR-001);
if (both rows written?) then (no)
  :EX3 - roll back. The item stays published;\nthe unpublish never lands without its audit row (R005);
  stop
else (yes)
endif
:commit;

|Portal|
:show the item as no longer published;
note right
  A2 - employees no longer see the item (UC-005).
  There is no archive screen and no undelete action in scope.
  EX4 - HR unpublishes an item while another HR member
  features it: both transactions are serialised by the store;
  an item that ends unpublished is never featured (CON-013).
  The record stays for the audit trail - that is why
  deletion is excluded (FR-001, CON-012).
end note
stop
@enduml
```

### UC-009 — Feature or unfeature news

**Primary actor:** HR staff. **Source:** FR-010. **Priority:** Must. **Volatility:** Low.

**Trigger:** HR sets or clears the featured flag on a published item.
**Precondition:** the actor is a member of the HR AD group (CON-011); the item is published.
**Postcondition:** at most one item is featured (CON-013); the flag holds exactly what HR set and nothing else; an audit entry records who and when (NFR-001).

**Main flow**

1. HR opens a published item and sets or clears the featured flag.
2. When setting the flag, the system clears it on the previously featured item, if there is one (CON-013).
3. The system sets the flag on this item; the item shows in the banner at the top of the news view (UC-005).
4. The system writes the audit entry in the same database transaction — who and when (NFR-001).

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | HR clears the flag and no other item is featured | No banner appears until HR flags an item (CON-013) |
| A2 | HR unpublishes the featured item | The flag is cleared with the unpublish and no item is promoted in its place (UC-008, CON-013) |
| A3 | The same flag is set while publishing or while editing | UC-006 and UC-007 carry it; the invariant is the same wherever the change comes from (CON-013) |
| EX1 | The actor is not a member of the HR AD group | The flag is not offered (CON-011) |
| EX2 | The item is unpublished | Refused — an unpublished item cannot be featured, because the banner would show a hidden item (CON-012) |
| EX3 | The audit row cannot be written | The transaction rolls back; the flags stay as they were (R005) |
| EX4 | Two HR members feature different items at the same moment | The store holds the invariant: exactly one item is featured at every instant, whichever transaction wins (CON-013) |

**Rules the flow carries**

- Never automatic: no criteria, no dates, no expiry on the banner, no most-recent and no most-read promotion — HR flags an item and HR unflags it (FR-010, CON-013).
- The "at most one featured" rule is an invariant of the system, not a convention of the publishing form (CON-013).

**Acceptance criteria**

- Given no item is featured, when HR sets the flag on a published item, then that item appears in the banner at the top of the news view and an audit row carries who and when.
- Given item A is featured, when HR sets the flag on item B, then B is featured and A is not — exactly one featured item exists.
- Given the featured item, when HR clears its flag, then no item is featured and no banner renders.
- Given no HR action, when the banner is observed over time, then no item becomes featured by itself — no rule promotes an item.
- Given an unpublished item, when HR attempts to set the featured flag on it, then the request is refused.

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single transaction of step 4.

```plantuml
@startuml
title FCU-009 - Feature or unfeature news (UC-009)

|HR staff|
start
:Open a published item;
:set or clear the featured flag;

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - the flag is not offered;
  stop
else (yes)
endif
if (the item is published?) then (no)
  :EX2 - refuse. An unpublished item cannot be featured -\nthe banner would show a hidden item;
  stop
else (yes)
endif
:open one database transaction;
if (the flag is being set?) then (yes)
  :clear the featured flag on the previously\nfeatured item, if there is one (CON-013);
  :set the featured flag on this item;
  :the item shows in the banner at the top of the news view (UC-005);
else (no - clearing the flag)
  :A1 - clear the flag on this item;\nno banner appears until HR flags an item (CON-013);
endif
:insert the audit row in the SAME transaction -\nwho and when (NFR-001);
if (both rows written?) then (no)
  :EX3 - roll back. The flags stay as they were;\nthe change never lands without its audit row (R005);
  stop
else (yes)
endif
:commit;
note right
  A2 - HR unpublishes the featured item: the flag is cleared
  with the unpublish and no item is promoted in its place
  (UC-008, CON-013).
  A3 - the same flag is set while publishing (UC-006) or while
  editing (UC-007); the invariant is the same wherever the
  change comes from.
  EX4 - two HR members feature different items at once: the
  store holds exactly one featured item, whichever wins.
  Never automatic: no criteria, no dates, no expiry on the
  banner, no most-recent, no most-read promotion (FR-010, CON-013).
end note
stop
@enduml
```

### UC-011 — Assign or clear worker category

**Primary actor:** HR staff. **Source:** FR-002. **Priority:** Must. **Volatility:** Low.

**Trigger:** HR opens an employee entry in the directory and assigns or clears the category.
**Precondition:** the actor is a member of the HR AD group (CON-011); the employee's AD user id has been resolved from the directory entry (CON-016).
**Postcondition:** the link AD user id → category holds the chosen category or holds none; an audit entry records who and when (NFR-001); nothing in Active Directory has changed (CON-002).

**Main flow**

1. HR opens an employee entry in the directory screen (UC-010).
2. The system shows the employee's current category, or nothing where none is assigned (CON-009).
3. HR picks one of the four categories — Full-time, Part-time, Contractor, Intern — or clears it (CON-001).
4. The system writes the link AD user id → category, and nothing else about the person — two columns, no duplicate of the employee (CON-016).
5. The system writes the audit entry in the same database transaction — who and when (NFR-001).
6. The system shows the directory entry with the new category.

**Alternatives and exception paths**

| Path | Condition | Outcome |
|---|---|---|
| A1 | HR clears the category | The link is cleared; the employee remains listed with the column blank in the directory and in the CSV export, and no default is invented (CON-009) |
| A2 | A category outside the four is submitted | Refused. The list is closed and not configurable — no screen creates or renames a category; a fifth value needs a Change Request (CON-001) |
| EX1 | The actor is not a member of the HR AD group | The category action is not offered (CON-011) |
| EX2 | The AD user id could not be resolved for the entry | Refused: the link is keyed by the AD user id (CON-016) |
| EX3 | The audit row cannot be written | The transaction rolls back; the category is unchanged (R005) |
| EX4 | Two HR members set a category for the same worker at the same moment | The last write wins; the trail holds both changes with who and when (CON-009) |

**Rules the flow carries**

- The only write the portal makes about a person: the table holds the AD user id and the category, two columns and nothing else (CON-016). A wrong job title is fixed in Active Directory, not here (CON-002).
- The category is descriptive only — shown and filtered in the directory and a column of the CSV export, nowhere else; it never drives access control (CON-014).
- At most one category per worker, and it may be empty; no default value is invented (CON-009).
- The four values are fixed: Full-time, Part-time, Contractor, Intern (CON-001).

**Acceptance criteria**

- Given an employee with no category, when HR assigns Contractor, then the directory entry shows Contractor, the CSV export carries Contractor in the WorkerCategory column, and an audit row carries who and when.
- Given an employee with a category, when HR clears it, then the entry remains listed with the column blank and the CSV export carries the field blank — no default value appears.
- Given HR submits a value outside the four categories, then the request is refused and the link is unchanged.
- Given HR assigns a category, when Active Directory is inspected, then nothing in Active Directory has changed.
- Given an employee (not in the HR AD group) opens a directory entry, then no category action is offered.

**Risk carried:** R005 — an audited write path that bypasses the audit row; the mitigation is the single transaction of step 5.

```plantuml
@startuml
title FCU-011 - Assign or clear worker category (UC-011)

|HR staff|
start
:Open an employee entry in the directory (UC-010);

|Portal|
if (actor in the HR AD group? CON-011) then (no)
  :EX1 - the category action is not offered;
  stop
else (yes)
endif
if (the directory entry was resolved from AD?) then (no)
  :EX2 - refuse. The link is keyed by the AD user id,\nwhich could not be resolved (CON-016);
  stop
else (yes)
endif
:show the employee's current category, or nothing\nwhen none is assigned (CON-009);

|HR staff|
:pick one of the four categories - Full-time,\nPart-time, Contractor, Intern - or clear it;

|Portal|
if (the choice is one of the four, or clear?) then (no)
  :A2 - refuse. The list is closed and not configurable;\na fifth value needs a Change Request (CON-001);
  stop
else (yes)
endif
:open one database transaction;
:write the link AD user id to category, and nothing\nelse about the person - two columns, no duplicate\nof the employee (CON-016);
:insert the audit row in the SAME transaction -\nwho and when (NFR-001);
if (both rows written?) then (no)
  :EX3 - roll back. The category is unchanged;\nthe write never lands without its audit row (R005);
  stop
else (yes)
endif
:commit;

|Portal|
:show the directory entry with the new category;
note right
  A1 - HR clears the category: the link is cleared; the employee
  stays listed with the column blank in the directory and in the
  CSV export; no default is invented (CON-009).
  EX4 - two HR members set a category for the same worker at once:
  the last write wins and the trail holds both (CON-009).
  The category is descriptive only - shown and filtered in the
  directory, a column of the CSV export, nowhere else; it never
  drives access control (CON-014).
  Active Directory is not modified (CON-002).
end note
stop
@enduml
```

### UI interaction flows — the screen-level realization of the use cases

The user-interface realization of every use case of UI significance: the screen the flow happens on, the controls the actor operates, and the states the portal renders. The visual layer — layout, components, palette, typography, the three views and the HR actions — is governed by the mandatory design input `docs/inputs/employee-portal-design.html`; a departure from it is a Change Request with `impact:architectural`. The navigation model these flows compose into is the state machine in the Design Model's **Boundary Classes and Navigation Map** section.

The flow diagram of each use case (FCU-NNN) states the behaviour and its rules; the diagram below states what the actor sees and operates while that behaviour runs. Both describe the same scenario.

**Screen inventory** — the six screens of the portal, all inside the one shell (topbar + sidebar + content) of the design input:

| Screen | Reached from | Use cases that render on it |
|---|---|---|
| SCR-01 Home | sidebar `Home` | UC-001 (clocking card), UC-005 (featured banner + link) |
| SCR-02 Clocking history | sidebar `Clock In/Out` | UC-002; and the export of UC-003, through the HR-only `[Export CSV (HR)]` control in the card header, for the month the card names |
| SCR-03 News | sidebar `News`, or `View all news` on SCR-01 | UC-005, and the HR-only actions of UC-007, UC-008, UC-009 |
| SCR-04 Directory | sidebar `Directory` | UC-010, and the HR-only action of UC-011 |
| SCR-05 Publish news | sidebar HR block `Publish news` | UC-006 |
| SCR-06 Clocking report | sidebar HR block `Clocking report` | UC-003, and the HR-only action of UC-004 |

The sidebar exposes the four employee entries to everyone and the three HR entries only to a member of the HR AD group (CON-011). No screen exists for permissions, for audit, or for a news archive — none is in scope.

SCR-06 Clocking report is the primary screen of UC-003, because it is the one showing the cross-employee month table the export comes from. SCR-02 carries a second entry point into that same export: the mandatory design input renders `[Export CSV (HR)]` in the header of the clocking-history card, visible to a member of the HR AD group only. It exports the month the card names — one calendar month, all employees, the eight columns of FR-005 — and it changes nothing about what the card's own table shows, which stays the employee's own clockings for the current month (UC-002).

```plantuml
@startuml
title UI interaction flow - UC-001 Clock in / Clock out - SCR-01 Home, "Today's clocking" card

|Portal|
:Home screen renders the "Today's clocking" card -\nreading clock, status chip, one primary button;
if (a pair is already completed today?) then (yes)
  :card shows the recorded pair and\nno clocking button (CON-006);
  stop
else (no)
endif
if (a pair is open for today?) then (yes)
  :card shows [Clock Out] in danger red (FR-007);
else (no)
  :card shows [Clock In] in accent green (FR-007);
endif

|Employee|
:press the button - one primary target,\nreachable from the keyboard;

|Portal|
:record the exact press time in UTC (CON-004);\nappend one row, nothing overwritten (CON-010);
:card shows the confirmation, the new status chip\nand the flipped button label - under 1 s (NFR-002);
note right
  A press that does not reach the portal is held by the
  browser and retried for up to 5 minutes (UC-001 A1).
  The card never claims a clocking that did not land.
end note
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-002 View own clocking history - SCR-02 Clocking history

|Employee|
start
:sidebar - [Clock In/Out], then the\n"My clocking history" card;

|Portal|
:the card names the current month in its header;
if (the month holds any clocking?) then (no)
  :the card states that the month has no clockings -\nno row is invented (UC-002 A1);
  stop
else (yes)
endif
:one row per calendar day of the current month\nthat holds at least one clocking (FR-004);
:columns Date, Clock In, Clock Out, Hours, Status;
:either a complete day, or a day whose clock-out\nis missing shown with a dash, never a zero;
note right
  No [Correct] link exists on any row (FR-009) - the
  employee asks HR outside the portal. No month other
  than the current one is offered, and no other
  employee appears in this table.
  HR only - the card header carries the
  [Export CSV (HR)] control, a second entry point
  into UC-003's export of the month this card
  names (UC-003 A4). No HR control renders for
  anybody else (CON-011).
end note

|Employee|
:read the month;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-003 Export monthly clocking report - SCR-06 Clocking report

|HR staff|
start
:sidebar, HR Administrator block -\n[Clocking report];

|Portal|
:month selector and one line per employee per day\nthat has at least one clocking (FR-005);
:table columns Employee, Date, Clock In, Clock Out,\nHours, Corrected;

|HR staff|
:pick the calendar month;
:press [Export CSV];

|Portal|
if (the month is bounded and Active Directory\nanswers the name lookup?) then (yes)
  :build the eight columns in the declared order -\nEmployeeId, FullName, WorkerCategory, Date,\nClockIn, ClockOut, HoursWorked, Corrected;
  :return the CSV file to the browser;
else (no)
  :the view states the export could not be produced -\nFullName is AD data and no local copy exists (UC-003 A3);
  stop
endif
note right
  A day with a missing clock-out shows a dash in the
  table and exports ClockOut and HoursWorked EMPTY,
  never a zero. A day with no clocking produces no row
  at all. Corrected = Y on a day HR corrected or
  inserted a clocking (FR-005).
  A4 - the same export is reachable from the header of
  SCR-02 Clocking history through the HR-only
  [Export CSV (HR)] control: one calendar month, all
  employees, the same eight columns, for the month
  the card names. SCR-06 remains the primary screen.
end note

|HR staff|
:open the CSV;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-004 Correct or insert a clocking - SCR-06, the day panel

|HR staff|
start
:Clocking report - pick one employee in one day\nof the month table, then [Correct day];

|Portal|
:the day panel opens showing the recorded pair\nas it stands, or the day empty when HR inserts;
:form - Clock In, Clock Out, reason (free text),\n[Save correction] and [Cancel];

|HR staff|
:enter the times and the reason;
:press [Save correction];

|Portal|
if (the reason is given?) then (no)
  :the form states the reason is required and\nrefuses the save - nothing is written (UC-004 A1);
  stop
else (yes)
endif
if (the times respect the shape of a day?) then (no)
  :the form refuses the save - at most one pair,\nnever crossing midnight (UC-004 A2, CON-006);
  stop
else (yes)
endif
:the panel closes and the row shows the corrected\nday with Corrected = Y;
note right
  The original record is never overwritten and never
  deleted (CON-010) - the correction appends.
  [Cancel] leaves the day unchanged.
  The audit trail has no screen: it is read from the
  database (NFR-001).
end note

|HR staff|
:read the corrected row;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-005 Read and filter news - SCR-03 News

|Employee|
start
:sidebar - [News], or the [View all news] link\non the home screen;

|Portal|
:if a news item is featured, the banner renders at\nthe top - category, title, excerpt (FR-008);
:if none is featured, no banner is rendered (CON-013);
:category chips - All, General, HR, IT, Events;
:the list renders newest first - category, date,\nauthor, title, body;
note right
  Read-only: no comment box, no reaction control
  (FR-008). No [Archive] and no [Load more] - newest
  first plus the category filter is the whole
  navigation. An unpublished item never appears.
end note

|Employee|
:pick a category chip;

|Portal|
if (any item matches the filter?) then (no)
  :the list states that no news matches the filter\n(UC-005 A2);
  stop
else (yes)
endif
:the list narrows to that category, still newest first;

|Employee|
:open an item;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-006 Publish news - SCR-05 Publish news

|HR staff|
start
:sidebar, HR Administrator block - [Publish news];

|Portal|
:the publishing form renders - Title, Body, Date,\nCategory select (General, HR, IT, Events),\n[Featured on the home banner] checkbox;

|HR staff|
:fill the form;
:optionally tick [Featured on the home banner];
:press [Publish];

|Portal|
if (title, body, date and one category all given?) then (no)
  :the form states what is missing and\nrefuses the publish (UC-006 A1);
  stop
else (yes)
endif
:the form closes and the published item is shown;\nit appears newest first in the news list;
note right
  Ticking [Featured on the home banner] clears the flag
  on the previously featured item - at most one banner
  exists (CON-013), and the form says so before the
  press. The date field is the news date, not an
  expiry. No draft state and no [Save draft] exist.
  [Cancel] publishes nothing.
end note

|HR staff|
:read the published item;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-007 Edit published news - SCR-03, the [Edit] action

|HR staff|
start
:News view - [Edit] on a published item\n(HR only);

|Portal|
:the edit form opens prefilled - Title, Body, Date,\nCategory select, [Featured on the home banner] checkbox;

|HR staff|
:correct what needs correcting;
:press [Save changes];

|Portal|
if (title, body, date and one category all still present?) then (no)
  :the form states which field is empty and\nrefuses the save - nothing is written (UC-007 A1);
  stop
else (yes)
endif
:the form closes; the item shows the corrected text\nand STAYS PUBLISHED - no republish (FR-003);
note right
  Ticking [Featured on the home banner] here un-features
  the previously featured item in the same change
  (CON-013). Clearing it leaves no banner until HR
  flags an item.
  An unpublished item is not reachable from any screen -
  there is no archive (CON-012).
  [Cancel] leaves the item as it was.
end note

|HR staff|
:read the edited item;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-008 Unpublish news - SCR-03, the [Unpublish] action

|HR staff|
start
:News view - [Unpublish] on a published item\n(HR only);

|Portal|
:confirmation dialog - "Unpublish this item?\nIt stops appearing for everyone and is kept."\nwith [Unpublish] and [Cancel];

|HR staff|
:press [Unpublish] in the dialog;

|Portal|
if (the item is currently featured?) then (yes)
  :the featured flag is cleared with it - the banner\ndisappears and no other item takes its place (CON-013);
else (no)
endif
:the item leaves the news list for every employee;\nthe record is kept - nothing is deleted (CON-012);
:the dialog closes and the item is shown as no longer\npublished, with no [Unpublish] and no [Edit] action;
note right
  There is no [Delete] anywhere in the interface and no
  [Restore] - deletion is excluded (CON-012) and there is
  no archive screen. [Cancel] leaves the item published.
end note

|HR staff|
:see the item as no longer published;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-009 Feature or unfeature news - SCR-03, the featured control

|HR staff|
start
:News view - the [Featured on the home banner] control\non a published item (HR only);

|Portal|
:the control shows the item's current flag state;

|HR staff|
:set or clear the flag;

|Portal|
if (the flag is being set?) then (yes)
  :the previously featured item loses its flag and\nthis one gains it - one banner only (CON-013);
else (no - clearing)
  :the flag is cleared; no banner renders until\nHR flags an item (CON-013);
endif
:the news view reflects the change - the banner at\nthe top shows this item, or shows nothing;
note right
  The flag is never set by a rule: no [Feature most
  recent], no [Auto-feature], no expiry date on the
  banner (FR-010). The same checkbox exists on the
  publish form (UC-006) and the edit form (UC-007).
  An unpublished item has no such control.
end note

|HR staff|
:see the banner changed;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-010 Search employee directory - SCR-04 Directory

|Employee|
start
:sidebar - [Directory];

|Portal|
:search row - name input, Department select,\nOffice select, Worker category select, [Search];

|Employee|
:type a name, or pick a department, an office\nor a worker category;
:press [Search];

|Portal|
if (Active Directory answers?) then (yes)
  :person cards, one per matching user -\nname, job title, department, office, email,\nextension, worker category (FR-006);
else (no)
  :the view states the directory cannot be read now -\nno local copy to fall back on (UC-010 A2, CON-002);
  stop
endif
if (any user matches?) then (no)
  :the view states that no employee matches (UC-010 A1);
  stop
else (yes)
endif
note right
  The six AD-sourced fields render read-only - no input,
  no edit form, no [Save] (CON-002). A field AD holds
  empty renders empty (R001). A worker with no category
  shows a dash (CON-009).
  An HR member sees one extra action per card -
  [Worker category] (UC-011).
end note

|Employee|
:read a card;
stop
@enduml
```

```plantuml
@startuml
title UI interaction flow - UC-011 Assign or clear worker category - SCR-04, the [Worker category] action

|HR staff|
start
:Directory view - a person card, then the\n[Worker category] action on that card (FR-002);

|Portal|
:the category control opens on the card showing the\ncurrent value, or nothing where none is assigned;
:choices - Full-time, Part-time, Contractor, Intern,\nand [Clear category]; [Save] and [Cancel];

|HR staff|
:pick one of the four, or clear the category;
:press [Save];

|Portal|
:the card shows the new category, or a dash where\ncleared - no default value appears (CON-009);
note right
  The list is closed: exactly four values, no [Add
  category] and no [Rename] (CON-001).
  The six AD-sourced fields on the same card stay
  read-only - no edit form for them (CON-002).
  [Cancel] leaves the link unchanged.
  The audit trail has no screen (NFR-001).
end note

|HR staff|
:read the updated card;
stop
@enduml
```

**Controls the interface does not have.** Each absence is a declared constraint, not an omission — an implementer who adds one breaches the requirement:

| Absent control | Why |
|---|---|
| Any edit form or save action on the six directory fields | The fields are read over LDAP and read-only; a change is made in Active Directory (CON-002) |
| A self-service correction action on the employee's own clockings | Only HR corrects or inserts; the employee asks HR outside the portal (FR-009) |
| Delete, archive or restore on a news item | Unpublishing hides it and the record is kept (CON-012); there is no archive screen |
| A second featured item, or an automatic feature rule | At most one banner, set by HR alone — no most-recent, no most-read, no expiry (CON-013, FR-010) |
| A draft or save-draft state on a news item | A news item is published or unpublished; editing keeps it published (FR-003) |
| An audit view screen | The trail is read directly from the database (NFR-001) |
| A permission or role administration screen | Two authorization levels derived from AD group membership, and nothing else (CON-011) |
| A day with no clocking shown as an absence or a zero | The portal records clockings, not absences; a missing clock-out is empty, never zero (FR-005) |

### Use-Case Storyboards — the three High-volatility flows at screen level

The storyboards for the three use cases the Use-Case Survey marks «Volatility: High» — UC-001, UC-003 and UC-010 — translated from the declared flows of events into observable screen states, so the stakeholder can validate the interaction before implementation starts. Each storyboard is a Salt sequence of screen states: what the actor sees, what they operate, and what the portal renders back. The navigation that connects these states is the state machine in the Design Model's **Boundary Classes and Navigation Map** section.

The visual layer is the mandatory design input `docs/inputs/employee-portal-design.html`; a departure from it is a Change Request with `impact:architectural`. Every storyboard step names the flow step or the constraint it realizes.

```plantuml
@startsalt
{
  { "SB-001 - UC-001 Clock in / Clock out - Employee, SCR-01 Home" }
  {
    {
      "STEP 1 - Home, no pair open for today"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Not clocked in yet" }
      { "08:14" | [Clock In] }
      "One large primary target, reachable from the keyboard."
      "State read from the recorded day, never from the browser clock."
    } | {
      "STEP 2 - Clock In pressed and recorded"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Present since 08:14" }
      { "08:14" | [Clock Out] }
      "Confirmation in place, no success page. Button flips to Clock Out."
      "Under 1 s from press to confirmation (NFR-002)."
    } | {
      "STEP 3 - pair completed today"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Day complete" }
      { "08:14" | "17:03" }
      "No clocking button at all (CON-006)."
      "No correction control - the employee asks HR (FR-009)."
    }
  }
  {
    "What the stakeholder validates: one press from the landing screen; the button label and colour state the "
    "current status without reading the record; a completed day offers no second press; a press lost on the "
    "network is held and retried for up to 5 minutes and never claimed as recorded (UC-001 A1)."
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { "SB-002 - UC-003 Export monthly clocking report - HR staff, SCR-06 Clocking report" }
  {
    {
      "STEP 1 - the month table, HR only"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | -- | -- | N | [Correct day]
        | m.torres | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | N |
        | a.ramirez | Fri Jun 19 | 09:00 | 17:30 | 8h 30m | Y | }
      "One line per employee per day with at least one clocking."
      "A missing clock-out shows a dash, never a zero."
    } | {
      "STEP 2 - [Export CSV] pressed"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      "The browser receives the file - no success page, no modal."
      "The month exported is the month the table names."
      {
        "EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected"
        "m.torres,Miguel Torres,Full-time,2026-06-19,07:58,17:03,9.08,N"
        "m.torres,Miguel Torres,Full-time,2026-06-22,08:02,,,N"
        "a.ramirez,Ana Ramirez,,2026-06-19,09:00,17:30,8.50,Y"
      }
      "The eight columns and their order are FR-005 verbatim - not re-orderable."
    } | {
      "STEP 3 - Active Directory cannot be read"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { "!" | "The export could not be produced. The employee names "
              "come from Active Directory and no local copy exists. "
              "Try again when the directory answers." }
      "No partial file is produced (UC-003 A3)."
      "No local snapshot is offered (CON-002)."
    }
  }
  {
    "What the stakeholder validates: the eight columns in order; a missing clock-out exports EMPTY and never a "
    "zero; a day with no clocking produces no row; Corrected = Y only where HR touched the day; a worker with no "
    "category exports a blank field; the same export is reachable from SCR-02 through [Export CSV (HR)] for the "
    "month that card names (UC-003 A4)."
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { "SB-003 - UC-010 Search employee directory - Employee and HR, SCR-04 Directory" }
  {
    {
      "STEP 1 - the search row"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Directory**] | "Employee directory" }
      { "Search by name..." | [^All departments^] | [^All offices^] | [^All categories^] | [Search] }
      "No sort control, no advanced query builder, no saved searches."
    } | {
      "STEP 2 - matches, employee view"
      .
      { { **Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time } | {
          **Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : -- } }
      "The six AD fields render as text - not as disabled inputs (CON-002)."
      "No [Edit] and no [Save] on any card for an employee."
    } | {
      "STEP 3 - the same card, HR view"
      .
      { { **Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time
          [Worker category] } | {
          **Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : --
          [Worker category] } }
      "One extra action per card, for a member of the HR AD group only (UC-010 A4)."
      "The six AD fields stay read-only for HR too."
    }
  }
  {
    "STEP 4 - no match / directory unavailable"
    .
    { { "!" | "No employee matches." }
      { "!" | "The directory cannot be read now. There is no local copy to fall back on." } }
    "A field Active Directory holds empty renders empty - the entry is neither hidden nor filled (R001)."
  }
  {
    "What the stakeholder validates: search by name, department, office and worker category in one row; every "
    "entry shows the seven fields of FR-006; the six AD-sourced fields are visibly read-only; the category action "
    "appears for HR only; a failed AD read shows no rows rather than a partial list."
  }
}
@endsalt
```

**What each storyboard step realizes.**

| Storyboard | Step | Use-case flow step or path | Constraint it carries |
|---|---|---|---|
| SB-001 | 1 — Home, no pair open | UC-001 main flow steps 1–3 (`[Clock In]`) | FR-007, CON-006 |
| SB-001 | 2 — Clock In pressed | UC-001 main flow steps 4–6, confirmation in place | NFR-002 (under 1 s), CON-010, CON-004 |
| SB-001 | 3 — pair completed | UC-001 A2 | CON-006, FR-009 (no self-service correction) |
| SB-002 | 1 — the month table | UC-003 main flow step 1 | FR-005, CON-006 |
| SB-002 | 2 — `[Export CSV]` pressed | UC-003 main flow steps 2–8 | FR-005 column order, CON-008 EmployeeId, CON-009 blank category, CON-004 Europe/Madrid |
| SB-002 | 3 — AD cannot be read | UC-003 A3 | CON-002 (no local copy to fall back on) |
| SB-003 | 1 — the search row | UC-010 main flow steps 1–2 | FR-006, CON-014 (category filter narrows, decides no access) |
| SB-003 | 2 — matches, employee view | UC-010 main flow steps 3–5 | CON-002 (read-only), R001 (an empty attribute stays empty) |
| SB-003 | 3 — HR view | UC-010 A4 | CON-011 (two authorization levels), FR-002 |
| SB-003 | 4 — no match / unavailable | UC-010 A1, A2 | CON-002, CON-009 |

**Storyboard feedback to collect from the stakeholder.** These are the points the stakeholder is asked to confirm or reject; each one, if rejected, is a Change Request against the mandatory design input rather than a design decision taken here.

| # | Proposition to validate | What a rejection changes |
|---|---|---|
| S1 | One press from the landing screen is the whole clocking interaction — no confirmation step before the record is written | The flow of UC-001 main flow steps 3–6, and NFR-002's 1 s budget |
| S2 | A completed day offers no clocking button at all, rather than a disabled one | The in-screen state of SCR-01 recorded in the navigation topology |
| S3 | The clocking card states the status in words (`Not clocked in yet`, `Present since 08:14`, `Day complete`) as well as by button label | The Home wireframe and the design input's clocking card |
| S4 | The clocking report shows Hours as `9h 05m` while the CSV carries decimal hours (`9.08`) | FR-005's HoursWorked definition and the UI pattern "Hours presentation on screen" |
| S5 | A missing clock-out shows a dash on screen and exports EMPTY — never `0`, never `00:00` | FR-005 and the UI pattern "Empty means unknown, not zero" |
| S6 | The directory's six AD-sourced fields render as plain text, not as disabled inputs | CON-002 and the UI pattern "Read-only fields look read-only" |
| S7 | An HR member sees one extra action per directory card (`[Worker category]`) with no separate screen | FR-002 and the SCR-04 state in the navigation topology |

### Realization of the second export entry point — step correspondence

The two realizations that reach this artifact read against the flows it declares, step by step.

| Realization | Use case | Steps it carries | A step the flow does not hold |
|---|---|---|---|
| SEQ-002, entry point A — `CLS-006` → `CLS-017` → `CLS-023`, the SCR-06 clocking report | UC-003 | Main flow 1–8; A1, A2, A3, EX1 | none |
| SEQ-002, entry point B — `CLS-002` → `CLS-013` (`require(actor.isHr)`) → `CLS-017` → `CLS-023`, the `[Export CSV (HR)]` control of the SCR-02 card header | UC-003 A4 | Main flow 2–8 — the month the card names bounded, FullName and the worker category resolved, the eight columns in order, empty-never-zero, `Corrected = Y` where HR touched the day; EX1 on the press | none. Step 1 is not carried, because the cross-employee month table is SCR-06's — A4 says so |
| SEQ-008 — `CLS-002` → `CLS-013` → `CLS-019`, the employee's own month, with the branch that renders the `[Export CSV (HR)]` control | UC-002 | Main flow 1–5; A1, A3, A4, EX1, EX3 | none |

**What the flows hold.** Both entry points reach one `IMonthReport.exportCsv` over one Europe/Madrid month boundary and produce one eight-column contract — the content of the export does not vary with the entry point, and no second coordinator is introduced for A4. The HR AD group check is made on the press at both entry points, so a hidden control is never the check (CON-011). The SCR-02 card's own table stays the employee's own clockings for the current month before and after the press, for an HR member as for anybody else (CON-008).

This table is the flows' statement of the correspondence. The `Realizes` links SEQ-002 → UC-003 and SEQ-008 → UC-002 are the System Analyst's to read and clear against it.

### Use-Case Storyboards — the flows at screen level

Storyboards translate the declared flows of events into observable screen states, so the stakeholder can validate the interaction before implementation starts. Each storyboard is a Salt sequence of screen states: what the actor sees, what they operate, and what the portal renders back. SB-001, SB-002 and SB-003 cover the three use cases the Use-Case Survey marks «Volatility: High» — UC-001, UC-003 and UC-010. SB-004 covers UC-004, the day correction the clocking and the export both depend on, and SB-002 carries the second entry point into the UC-003 export that UC-002 A4 declares. The navigation that connects these states is the state machine in the Design Model's **Boundary Classes and Navigation Map** section.

The visual layer is the mandatory design input `docs/inputs/employee-portal-design.html`; a departure from it is a Change Request with `impact:architectural`. Every storyboard step names the flow step or the constraint it realizes.

```plantuml
@startsalt
{
  { "SB-001 - UC-001 Clock in / Clock out - Employee, SCR-01 Home" }
  {
    {
      "STEP 1 - Home, no pair open for today"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Not clocked in yet" }
      { "08:14" | [Clock In] }
      "One large primary target, reachable from the keyboard."
      "State read from the recorded day, never from the browser clock."
    } | {
      "STEP 2 - Clock In pressed and recorded"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Present since 08:14" }
      { "08:14" | [Clock Out] }
      "Confirmation in place, no success page. Button flips to Clock Out."
      "Under 1 s from press to confirmation (NFR-002)."
    } | {
      "STEP 3 - pair completed today"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Day complete" }
      { "08:14" | "17:03" }
      "No clocking button at all (CON-006)."
      "No correction control - the employee asks HR (FR-009)."
    }
  }
  {
    {
      "STEP 4 - the press is held and being retried"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Sending your clocking..." }
      { "08:14" | "Retrying - the network is unreachable" }
      "The browser holds one press and retries it for up to 5 minutes (UC-001 A1)."
      "The card never claims a clocking that did not land."
    } | {
      "STEP 5 - the 5 minutes elapsed, nothing recorded"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Not clocked in today" }
      { "!" | "Your clocking was not recorded. Press again when the network is back, or ask HR to fix the day." }
      "Past the window the press is no longer held (UC-001 A1)."
      "No clocking row exists; HR's correction is UC-004 (FR-009)."
    } | {
      "STEP 6 - the retry is delivered inside the window"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Home**] | "Good morning, Miguel" }
      { "Today's clocking" | "Present since 08:14" }
      { "08:14" | [Clock Out] }
      "Recorded once - a press whose first request did arrive is not recorded twice (R003)."
      "One row in the store for the press, however many requests reached the portal."
    }
  }
  {
    "What the stakeholder validates: one press from the landing screen; the button label and colour state the "
    "current status without reading the record; a completed day offers no second press; a press lost on the "
    "network is held and retried for up to 5 minutes and never claimed as recorded; a retried press that lands "
    "after its first request already arrived writes one record and not two (UC-001 A1, R003)."
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { "SB-002 - UC-003 Export monthly clocking report - HR staff, SCR-06 Clocking report" }
  {
    {
      "STEP 1 - the month table, HR only"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | -- | -- | N | [Correct day]
        | m.torres | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | N |
        | a.ramirez | Fri Jun 19 | 09:00 | 17:30 | 8h 30m | Y | }
      "One line per employee per day with at least one clocking."
      "A missing clock-out shows a dash, never a zero."
    } | {
      "STEP 2 - [Export CSV] pressed"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      "The browser receives the file - no success page, no modal."
      "The month exported is the month the table names."
      {
        "EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected"
        "m.torres,Miguel Torres,Full-time,2026-06-19,07:58,17:03,9.08,N"
        "m.torres,Miguel Torres,Full-time,2026-06-22,08:02,,,N"
        "a.ramirez,Ana Ramirez,,2026-06-19,09:00,17:30,8.50,Y"
      }
      "The eight columns and their order are FR-005 verbatim - not re-orderable."
    } | {
      "STEP 3 - Active Directory cannot be read"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { "!" | "The export could not be produced. The employee names "
              "come from Active Directory and no local copy exists. "
              "Try again when the directory answers." }
      "No partial file is produced (UC-003 A3)."
      "No local snapshot is offered (CON-002)."
    }
  }
  {
    {
      "STEP 4 - second entry point, SCR-02 card header, HR view"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clock In/Out**] | "My clocking history - June 2026" | [Export CSV (HR)] }
      { # | Date | Clock In | Clock Out | Hours | Status
        | Mon Jun 22 | 08:02 | -- | -- | In progress
        | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | Complete }
      "The control renders for a member of the HR AD group only (CON-011)."
      "It exports the month this card names - all employees, same eight columns."
    } | {
      "STEP 5 - the same card, employee view"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Clock In/Out**] | "My clocking history - June 2026" }
      { # | Date | Clock In | Clock Out | Hours | Status
        | Mon Jun 22 | 08:02 | -- | -- | In progress
        | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | Complete }
      "No export control renders for anybody outside the HR AD group."
      "Hiding the control is not the check - the handler checks again (CON-011)."
    }
  }
  {
    "What the stakeholder validates: the eight columns in order; a missing clock-out exports EMPTY and never a "
    "zero; a day with no clocking produces no row; Corrected = Y only where HR touched the day; a worker with no "
    "category exports a blank field; the same export is reachable from SCR-02 through [Export CSV (HR)] for the "
    "month that card names, and that card's own table stays the employee's own clockings before and after the "
    "press (UC-003 A4)."
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { "SB-003 - UC-010 Search employee directory - Employee and HR, SCR-04 Directory" }
  {
    {
      "STEP 1 - the search row"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Directory**] | "Employee directory" }
      { "Search by name..." | [^All departments^] | [^All offices^] | [^All categories^] | [Search] }
      "No sort control, no advanced query builder, no saved searches."
    } | {
      "STEP 2 - matches, employee view"
      .
      { { **Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time } | {
          **Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : -- } }
      "The six AD fields render as text - not as disabled inputs (CON-002)."
      "No [Edit] and no [Save] on any card for an employee."
    } | {
      "STEP 3 - the same card, HR view"
      .
      { { **Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time
          [Worker category] } | {
          **Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : --
          [Worker category] } }
      "One extra action per card, for a member of the HR AD group only (UC-010 A4)."
      "The six AD fields stay read-only for HR too."
    }
  }
  {
    "STEP 4 - no match / directory unavailable"
    .
    { { "!" | "No employee matches." }
      { "!" | "The directory cannot be read now. There is no local copy to fall back on." } }
    "A field Active Directory holds empty renders empty - the entry is neither hidden nor filled (R001)."
  }
  {
    "What the stakeholder validates: search by name, department, office and worker category in one row; every "
    "entry shows the seven fields of FR-006; the six AD-sourced fields are visibly read-only; the category action "
    "appears for HR only; a failed AD read shows no rows rather than a partial list."
  }
}
@endsalt
```

```plantuml
@startsalt
{
  { "SB-004 - UC-004 Correct or insert a clocking - HR staff, SCR-06 row to the day panel" }
  {
    {
      "STEP 1 - the row that carries the missing clock-out"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | -- | -- | N | [Correct day]
        | m.torres | Fri Jun 19 | 07:58 | 17:03 | 9h 05m | N | }
      "Every row carries its own [Correct day] control (design input)."
      "HR only - no such control renders for an employee (FR-009)."
    } | {
      "STEP 2 - the day panel opens on that row"
      .
      { "Correct or insert a clocking - Miguel Torres - Mon Jun 22" }
      { "Recorded as it stands" }
      { Date | Mon Jun 22 }
      { Clock In | 08:02 }
      { Clock Out | -- }
      { "Corrected or inserted values" }
      { Clock In  | "08:02      " }
      { Clock Out | "17:00      " }
      { Reason    | "                                        " }
      "Prefilled from the row - no free-text employee id, no date picker."
      "The panel never asks HR to retype who or which day."
    } | {
      "STEP 3 - refused: the reason is blank"
      .
      { "Correct or insert a clocking - Miguel Torres - Mon Jun 22" }
      { Clock Out | "17:00      " }
      { Reason    | "    (blank)                             " }
      { "!" | "A reason is required. Nothing has been saved." }
      { [Cancel] | [Save correction] }
      "Refusal in place - the panel stays open (UC-004 A1)."
      "Nothing is written; the day is unchanged."
    }
  }
  {
    {
      "STEP 4 - saved: the day now carries the correction"
      .
      {* Employee Portal | "LG  Laura Gomez - HR" | [Sign out] }
      { [**Clocking report**] | [^June 2026^] | [Export CSV] }
      { # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | 17:00 | 8h 58m | Y | [Correct day] }
      "The panel closes; the row shows the corrected day, Corrected = Y."
      "The original record is never overwritten and never deleted (CON-010)."
    } | {
      "STEP 5 - a pair may not cross midnight"
      .
      { "Correct or insert a clocking - Miguel Torres - Mon Jun 22" }
      { Clock In  | "08:02      " }
      { Clock Out | "00:30      " }
      { Reason    | "forgot to clock out                         " }
      { "!" | "A clocking pair cannot cross midnight (CON-006). Nothing has been saved." }
      "Refused with its reason stated, not silently corrected (UC-004 A2)."
    } | {
      "STEP 6 - what the employee then sees on SCR-02"
      .
      {* Employee Portal | "MT  Miguel Torres" | [Sign out] }
      { [**Clock In/Out**] | "My clocking history - June 2026" }
      { # | Date | Clock In | Clock Out | Hours | Status
        | Mon Jun 22 | 08:02 | 17:00 | 8h 58m | Complete }
      "No correction action exists on the employee's own view (FR-009)."
      "The employee sees the day HR fixed - read-only."
    }
  }
  {
    "What the stakeholder validates: the correction starts from the row that needs it, with the recorded pair shown "
    "beside the values being entered; a blank reason and a midnight-crossing pair are refused in place and write "
    "nothing; the day then reads Corrected = Y in the month table and in the CSV; the employee sees the corrected "
    "day read-only, with no correction action of their own (UC-004, FR-009, CON-006, CON-010)."
  }
}
@endsalt
```

**What each storyboard step realizes.**

| Storyboard | Step | Use-case flow step or path | Constraint it carries |
|---|---|---|---|
| SB-001 | 1 — Home, no pair open | UC-001 main flow steps 1–3 (`[Clock In]`) | FR-007, CON-006 |
| SB-001 | 2 — Clock In pressed | UC-001 main flow steps 4–6, confirmation in place | NFR-002 (under 1 s), CON-010, CON-004 |
| SB-001 | 3 — pair completed | UC-001 A2 | CON-006, FR-009 (no self-service correction) |
| SB-001 | 4 — the press held and retrying | UC-001 A1 — the browser holds one press and retries for up to 5 minutes | Scope Statement (offline clocking retry), R002 |
| SB-001 | 5 — the window elapsed | UC-001 A1 — past 5 minutes the press is no longer held, nothing is recorded | FR-009 (the day is HR's to fix), UC-004 |
| SB-001 | 6 — the retry delivered inside the window | UC-001 A1 — recorded once, a press whose first request arrived is not recorded twice | R003 (idempotency of the press) |
| SB-002 | 1 — the month table | UC-003 main flow step 1 | FR-005, CON-006 |
| SB-002 | 2 — `[Export CSV]` pressed | UC-003 main flow steps 2–8 | FR-005 column order, CON-008 EmployeeId, CON-009 blank category, CON-004 Europe/Madrid |
| SB-002 | 3 — AD cannot be read | UC-003 A3 | CON-002 (no local copy to fall back on) |
| SB-002 | 4 — second entry point, HR view | UC-003 A4 / UC-002 A4 — the `[Export CSV (HR)]` control of the SCR-02 card header | CON-011 (HR AD group only), FR-005 (same eight columns, the month the card names) |
| SB-002 | 5 — the same card, employee view | UC-002 main flow steps 1–5 — the table the employee reads | CON-011, CON-008 (own clockings only) |
| SB-003 | 1 — the search row | UC-010 main flow steps 1–2 | FR-006, CON-014 (the category filter narrows, decides no access) |
| SB-003 | 2 — matches, employee view | UC-010 main flow steps 3–5 | CON-002 (read-only), R001 (an empty attribute stays empty) |
| SB-003 | 3 — HR view | UC-010 A4 | CON-011 (two authorization levels), FR-002 |
| SB-003 | 4 — no match / unavailable | UC-010 A1, A2 | CON-002, CON-009 |
| SB-004 | 1 — the row with the missing clock-out | UC-004 main flow step 1 — reached from the SCR-06 month row | FR-009, CON-011 |
| SB-004 | 2 — the day panel opens on that row | UC-004 main flow steps 2–3 | FR-009, CON-010 (the recorded pair shown as it stands) |
| SB-004 | 3 — blank reason refused | UC-004 A1 | FR-009 |
| SB-004 | 4 — saved | UC-004 main flow steps 4–6 | CON-010, NFR-001, FR-005 (Corrected = `Y`) |
| SB-004 | 5 — pair crossing midnight refused | UC-004 A2 | CON-006 |
| SB-004 | 6 — what the employee then sees | UC-002 main flow steps 4–5 | FR-009 (no self-service correction) |

**Storyboard feedback to collect from the stakeholder.** These are the points the stakeholder is asked to confirm or reject; each one, if rejected, is a Change Request against the mandatory design input rather than a design decision taken here.

| # | Proposition to validate | What a rejection changes |
|---|---|---|
| S1 | One press from the landing screen is the whole clocking interaction — no confirmation step before the record is written | The flow of UC-001 main flow steps 3–6, and NFR-002's 1 s budget |
| S2 | A completed day offers no clocking button at all, rather than a disabled one | The in-screen state of SCR-01 recorded in the navigation topology |
| S3 | The clocking card states the status in words (`Not clocked in yet`, `Present since 08:14`, `Day complete`) as well as by button label | The Home wireframe and the design input's clocking card |
| S4 | The clocking report shows Hours as `9h 05m` while the CSV carries decimal hours (`9.08`) | FR-005's HoursWorked definition and the UI pattern "Hours presentation on screen" |
| S5 | A missing clock-out shows a dash on screen and exports EMPTY — never `0`, never `00:00` | FR-005 and the UI pattern "Empty means unknown, not zero" |
| S6 | The directory's six AD-sourced fields render as plain text, not as disabled inputs | CON-002 and the UI pattern "Read-only fields look read-only" |
| S7 | An HR member sees one extra action per directory card (`[Worker category]`) with no separate screen | FR-002 and the SCR-04 state in the navigation topology |
| S8 | A press lost on the network is held and retried in the browser for up to 5 minutes; the card states it is retrying and never claims a clocking that did not land, and past the window it says so and points to HR | UC-001 A1 and the browser-held retry the Scope Statement declares; the clocking card's client state |
| S9 | The SCR-02 clocking-history card carries an HR-only `[Export CSV (HR)]` control in its header — a second entry point into the same export, over the month the card names — and the card's own table stays the employee's own clockings before and after the press | The SCR-02 header, the UC-003 A4 entry point and the sidebar-only navigation of the mandatory design input |
| S10 | A correction starts from the `[Correct day]` control on the row of the month table, with the day panel prefilled from that row — employee, date and the recorded pair — and never from a free-text employee id or a date picker | The SCR-06 month table row and the day panel the Design Model's navigation topology reaches as `S6 --> DDAY` |
| S11 | A clocking pair submitted across midnight is refused in place with its reason stated, rather than silently split into two days | CON-006 and the day panel's refusal state (UC-004 A2) |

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
