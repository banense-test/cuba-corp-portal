## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: end of Elaboration — not yet achieved
## Functionality
Scope: the non-functional requirements and the cross-cutting constraints of the Cuba Corp Portal, at the level Elaboration fixes them. Declared figures are copied exactly from NFR-001..NFR-004 and CON-001..CON-016; where the declared scope states no figure, the entry says so and no threshold is invented. Each constraint is bound to the use cases of the Use-Case Model that depend on it.

### Cross-cutting constraints — never use cases

These are mechanisms, not actor goals. None of them is a use case; each is bound to the use cases that depend on it.

```plantuml
@startuml
skinparam packageStyle rectangle
hide empty members

title Cuba Corp Portal - cross-cutting constraints and the use cases they bind

package "Cross-cutting mechanisms - Supplementary Specification, never use cases" {
  class "OIDC session\nCON-003" as C1 <<constraint>>
  class "Two-level authorization\nCON-011" as C2 <<constraint>>
  class "Audit trail\nNFR-001" as C3 <<constraint>>
  class "Europe/Madrid\ntime handling\nCON-004" as C4 <<constraint>>
  class "Immutable clocking\nCON-010" as C5 <<constraint>>
  class "Clocking shape\nCON-006" as C15 <<constraint>>
  class "Single-featured invariant\nCON-013" as C6 <<constraint>>
  class "No delete of news\nCON-012" as C16 <<constraint>>
  class "Read-only AD / LDAP\nCON-002, CON-016" as C7 <<constraint>>
  class "Closed category list\nCON-001, CON-009, CON-014" as C17 <<constraint>>
}

package "Use cases, as specified in the Use-Case Model" {
  class "UC-001\nClock in / Clock out" as U1 <<use case>>
  class "UC-002\nView own clockings" as U2 <<use case>>
  class "UC-003\nExport monthly CSV" as U3 <<use case>>
  class "UC-004\nCorrect or insert a clocking" as U4 <<use case>>
  class "UC-005\nRead and filter news" as U5 <<use case>>
  class "UC-006\nPublish news" as U6 <<use case>>
  class "UC-007\nEdit published news" as U7 <<use case>>
  class "UC-008\nUnpublish news" as U8 <<use case>>
  class "UC-009\nFeature or unfeature news" as U9 <<use case>>
  class "UC-010\nSearch directory" as U10 <<use case>>
  class "UC-011\nAssign / clear category" as U11 <<use case>>
}

C1 --> U1 : <<include>>
C1 --> U2
C1 --> U3
C1 --> U4
C1 --> U5
C1 --> U6
C1 --> U7
C1 --> U8
C1 --> U9
C1 --> U10
C1 --> U11

C2 --> U3 : HR group only
C2 --> U4
C2 --> U6
C2 --> U7
C2 --> U8
C2 --> U9
C2 --> U11

C3 --> U4 : who, when, previous value, reason
C3 --> U6 : author + timestamp
C3 --> U7 : who + when
C3 --> U8 : author + timestamp
C3 --> U9 : who + when
C3 --> U11 : who + when

C4 --> U1 : stored UTC
C4 --> U2 : month boundary
C4 --> U3 : month boundary, HH:mm
C4 --> U4 : the day's date

C5 --> U1
C5 --> U4
C15 --> U1
C15 --> U4
C6 --> U5 : the banner
C6 --> U6
C6 --> U7
C6 --> U8
C6 --> U9
C16 --> U5
C16 --> U8
C7 --> U3 : FullName over LDAP
C7 --> U10 : six fields over LDAP
C7 --> U11 : AD user id -> category link
C17 --> U3 : WorkerCategory column
C17 --> U10 : filter and column
C17 --> U11 : the four values

note bottom of C3
  Written directly to the database and read ad hoc.
  No in-portal audit view screen - out of scope.
end note
@enduml
```

| Constraint | Requirement |
|---|---|
| OIDC session (CON-003) | Every session authenticates corporate credentials through the existing Keycloak OIDC provider federating Active Directory; the portal is an OIDC client only — no Keycloak deployment, no realm design, no provisioning script. The client is already registered and its credentials are with the development team. Included by every use case. |
| Two-level authorization (CON-011) | Exactly two levels from AD group membership: HR (publish, edit, unpublish news; manage worker categories) and everybody else (read the directory and the news, plus their own clockings). No role matrix, no permission screen, no per-category rule. An HR member is also an employee. |
| Immutability (CON-010) | A clocking record is never overwritten in place and never deleted. Only HR corrects or inserts. |
| Clocking shape (CON-006) | At most one clocking pair per employee per calendar day; a pair never crosses midnight; a clocking still open at midnight is an incomplete day under the missing-clock-out rule. |
| Single featured item (CON-013) | At most one news item is featured at any moment, wherever the change comes from — including where the flag is set while publishing or editing, and the unpublish of the featured item. Featuring one un-features the previous; unpublishing the featured item leaves no banner; no rule promotes an item by itself. |
| No delete of news (CON-012) | Unpublishing hides the item and keeps it for the audit trail. |
| Worker category (CON-001, CON-009, CON-014, CON-016) | A closed list of exactly four values — Full-time, Part-time, Contractor, Intern — not configurable. At most one per worker, and it may be empty; no default invented. Descriptive only: shown and filtered in the directory, a column of the export, nowhere else. Stored as a link — AD user id → category — and nothing else about a person. |
| Directory read-only (CON-002) | The six identity fields live solely in Active Directory, read over LDAP, read-only in the portal; no edit form, no local copy, no synchronization, no reconciliation, no write-back. |
| Time handling (CON-004) | Clockings are stored in UTC and displayed in Europe/Madrid; the month boundary of the export is Europe/Madrid. |

## Usability
| Aspect | Requirement |
|---|---|
| Target browsers | Current versions of Chrome and Edge (CON-015). Responsive web only; no native mobile app is in scope. |
| Visual layer | `docs/inputs/employee-portal-design.html` is the mandatory, authoritative stakeholder input for the UI visual layer — layout, components, states, palette, typography, the three views (Clocking, News, Directory) plus the HR actions. A departure from it is a Change Request with `impact:architectural`. |
| UI language | English — declared by the mandatory design input (`UI language: English`). No Spanish-language requirement is declared. |
| Clocking affordance | The main screen shows a Clock In or Clock Out button according to the employee's current status, and a confirmation after the press (FR-007). The design input fixes the two button states: Clock In in `--accent` green, Clock Out in `--danger` red. |
| Locale and time presentation | Europe/Madrid local time everywhere it is shown; the CSV uses ISO 8601 dates and 24-hour HH:mm without seconds (CON-004, FR-005). |
| Accessibility | As declared by the mandatory design input: AA contrast, visible focus, targets at least 40 px, keyboard-only usable. No other accessibility standard is stated. |
| Navigation | Home, Clocking, News, Directory for every employee; publishing news, clocking report and worker categories for the HR Administrator only — the design input's sidebar. No permission administration screen exists (CON-011). |

## Reliability
The only offline behaviour in scope is the browser-held clocking retry; its boundary is where the availability commitment ends and the retry begins:

```plantuml
@startuml
title Reliability - the browser-held clocking retry (the only offline behaviour in scope)

start
:Employee presses Clock In / Clock Out (UC-001);
if (Request reached the portal?) then (yes)
  :Portal appends the clocking row (CON-010);
  :Browser shows the confirmation;
else (no - network request failed)
  :Browser holds the press;
  :Browser retries for up to 5 minutes;
  if (Retry delivered within 5 minutes?) then (yes)
    :Portal records the clocking once - a press whose\nfirst request did arrive is not recorded twice;
    :Browser shows the confirmation;
  else (no)
    :The press is not recorded;
    note right
      No PWA, no service worker, no installable app,
      no client cache of the directory or the news.
      Nothing else is held offline.
    end note
  endif
endif
stop
@enduml
```

| Aspect | Requirement |
|---|---|
| Availability window (NFR-003) | Available during extended working hours Monday–Friday 07:00–19:00, with fault tolerance within the corporate network. 24/7 is not required. |
| Offline behaviour | The only offline behaviour in scope is the browser-held clocking retry of up to 5 minutes (UC-001, A1). No PWA, no service worker, no installable app, no client cache of the directory or the news. |
| Recoverability of a press | The retry must not produce a second record for a press whose first request did arrive — the idempotency of a retried press is a design obligation carried into the Design Model (UC-001, R003). A clocking still open at midnight is an incomplete day, never a pair spanning two dates (CON-006). |
| Active Directory unreachable | There is no local copy of the employee and no cache, so the portal has nothing to fall back on (CON-002). The directory search states that the directory cannot be read now (UC-010, A2); the monthly export is not produced at all (UC-003, A3), because FullName and WorkerCategory resolution depend on it. Neither degrades silently to a partial answer. |
| Network reachability (CON-007) | The portal is accessible only from the internal corporate network. Loss of the corporate network is outside the availability commitment. |
| Data integrity | A clocking record is immutable: the original is never overwritten in place and never deleted; only HR corrects or inserts, and each change is audited (CON-010). A news item is edited or unpublished, never deleted (CON-012). At most one news item is featured at any moment, wherever the change comes from (CON-013); at most one clocking pair exists per employee per calendar day (CON-006). |

### NFR-001 — audit trail: the five audited operations and their verification

```plantuml
@startuml
title NFR-001 - the five audited operations and the audit row each one must leave

hide empty members
skinparam classAttributeIconSize 0

package "Audited writes - NFR-001, exactly five" {
  class "UC-006 Publish news" as A1 <<audited write>> {
    row holds = author + timestamp
  }
  class "UC-007 Edit published news" as A2 <<audited write>> {
    row holds = who + when
  }
  class "UC-008 Unpublish news" as A3 <<audited write>> {
    row holds = author + timestamp
  }
  class "UC-011 Assign or clear\nworker category" as A4 <<audited write>> {
    row holds = who + when
  }
  class "UC-004 Correct or insert\na clocking" as A5 <<audited write>> {
    row holds = who + when + previous value
               + free-text reason
  }
}

class "Audit row written in the SAME\ndatabase transaction" as T <<rule>>
class "Read directly from the database" as R <<reading>>

A1 --> T
A2 --> T
A3 --> T
A4 --> T
A5 --> T
T --> R

note bottom of A5
  A clocking correction is the ONLY audited write that keeps
  a previous value and a free-text reason.
end note

note bottom of R
  No in-portal audit view screen exists and building one is
  out of scope. No retention period is mandated and no
  external compliance regime applies; HR or Infrastructure
  read the trail ad hoc.
end note

note bottom of T
  A write whose audit row fails does not land - the
  transaction rolls back (R005). Employee fields are
  read-only from AD, so there is nothing to audit there
  (CON-002).
end note
@enduml
```

| Criterion | How it is verified |
|---|---|
| Each of the five audited operations writes exactly one audit row | Perform each operation once, then read the database: exactly one audit row exists for it, in the same transaction as the write it audits. |
| A clocking correction is the only audited write carrying a previous value and a free-text reason | Read the audit rows of all five operations: only the UC-004 row carries the previous value and the reason (FR-009, NFR-001). |
| A write whose audit row fails does not land | Break the audit write for each of the five operations: the operation is refused and the audited entity is unchanged (UC-004 EX2, UC-006 EX2, UC-007 EX2, UC-008 EX3, UC-009 EX3, UC-011 EX3). |
| Nothing about an employee is audited | Read the audit table: no row covers an employee field. Those fields are read-only from Active Directory, so there is nothing to audit there (NFR-001, CON-002). |
| The trail is readable from the database with no portal screen | Read the audit table directly with a database client. No in-portal audit view screen exists — building one is out of scope. |

No retention period is mandated and no external compliance regime applies: both are declared absent, and neither figure is invented.

### NFR-003 — availability window and its verification boundary

```plantuml
@startuml
title NFR-003 - the declared availability window and its verification boundary

hide empty members

package "NFR-003 Availability - the declared window, and nothing beyond it" {
  class "Monday-Friday\n07:00-19:00 Europe/Madrid" as W <<window>> {
    verified = the portal serves its declared
               functions at 07:00 and up to 19:00
               on a working day, from the
               corporate network
    inside = fault tolerance within the
             corporate network
  }
  class "Outside the window" as O <<not committed>> {
    state = no availability commitment
    note = 24/7 is explicitly not required
  }
  class "Not declared" as N <<absent>> {
    absent = uptime percentage
    absent = recovery-time objective
    absent = recovery-point objective
    absent = maintenance window
  }
}

W --> O : ends at 19:00, resumes 07:00
W --> N : no figure inside the window
O --> N : no figure outside it

note bottom of W
  Loss of the corporate network is outside the commitment
  (CON-007): the portal is reachable only from the internal
  corporate network.
end note
@enduml
```

| Criterion | How it is verified |
|---|---|
| The portal serves its declared functions inside the window | At the start of the window (07:00 Europe/Madrid) and up to its end (19:00) on a working day, from the corporate network, clock in/out, the news view and the directory each answer. |
| The commitment is bounded, and not extended | No availability is claimed outside Monday–Friday 07:00–19:00; 24/7 is explicitly not required. The commitment carries no uptime percentage and no recovery-time objective — neither is declared and neither is invented. |
| Loss of the corporate network is outside the commitment | CON-007 makes the portal reachable only from the internal corporate network; a network loss is not an availability defect of the portal. |
| The availability is delivered on one application instance | No second node and no failover role is declared; fault tolerance within the corporate network (NFR-003) is the whole commitment and is not widened here. |

## Performance
The two thresholds of NFR-002 and the boundary at which each is measured:

```plantuml
@startuml
title NFR-002 - what is measured, end-to-end, and where the threshold applies

start
if (Which operation?) then (Page load)
  :Browser requests the page;
  :Portal serves it;
  :Browser renders the page and runs the clocking page's script;
  :Page displayed and usable;
  :Threshold - under 3 seconds;
else (Clock in / Clock out)
  :Employee presses the Clock In / Clock Out button;
  :Portal records the clocking;
  :Browser shows the confirmation;
  :Threshold - under 1 second;
endif

note right
  Both are measured on the corporate network,
  end-to-end as the employee experiences it.
  Server response time is the engineering target
  that makes this achievable - not a substitute
  for the check.
end note
stop
@enduml
```

| ID | Measure | Threshold | How it is measured |
|---|---|---|---|
| NFR-002 | Page load | Under 3 seconds | On the corporate network, end-to-end as the employee experiences it — from the browser's request to the page displayed and usable, including the clocking page's script. |
| NFR-002 | Clock in / out response | Under 1 second | The same end-to-end measure. Server response time is the engineering target that makes this achievable, not a substitute for the check. |

No throughput, concurrency or resource-usage figure is declared. The declared population is 200 employees in 3 offices; no scaling requirement beyond that is stated, and none is invented.

### Verification criteria per declared NFR

Each threshold below is copied from the declared scope and paired with the criterion that verifies it. No figure is added: where the scope gives no number, the entry states so.

```plantuml
@startuml
title Supplementary Specification - the four declared NFR thresholds, their unit, and the criterion that verifies each

hide empty members
skinparam classAttributeIconSize 0

package "Declared NFR - no threshold invented, no figure added" {

  class "NFR-001\nAudit trail" as N1 <<NFR>> {
    threshold = 100 % of the five audited operations
    unit = audited write, per operation
    content = author/who + timestamp;
              previous value + free-text reason
              for a clocking correction only
    verification = operation performed, DB read
                   confirms exactly one audit row
    figure absent = retention period; compliance regime
  }

  class "NFR-002\nPerformance" as N2 <<NFR>> {
    threshold = page load under 3 s;
                clock in/out under 1 s
    unit = second, end to end
    verification = browser request to page
                   displayed and usable, on the corporate
                   network, including the clocking script
    figure absent = concurrency; throughput; percentile
  }

  class "NFR-003\nAvailability" as N3 <<NFR>> {
    threshold = Monday-Friday 07:00-19:00
                Europe/Madrid
    unit = hours of the declared window
    verification = the portal serves its declared
                   functions at 07:00 and up to 19:00
                   on a working day
    figure absent = uptime %; recovery-time objective
  }

  class "NFR-004\nPostgreSQL 18" as N4 <<NFR>> {
    threshold = major version 18
    unit = major version, patch floats
    verification = the running server reports
                   major version 18
    figure absent = patch level
  }
}

class "Verification criterion" as V <<criterion>>
class "Declared figure copied, not created" as D <<rule>>

N1 --> V
N2 --> V
N3 --> V
N4 --> V
V --> D

note bottom of V
  Each criterion is stated so a Tester can run it and a
  Reviewer can read a pass or a fail from the result.
  Where the declared scope gives no figure, the entry says
  so and no threshold is invented - gold-plating is as much
  a defect as a missing threshold.
end note

note bottom of D
  Every number on this diagram is copied from the declared
  scope: FR-005, NFR-001 - NFR-004, CON-001 - CON-016.
  No percentile, no uptime percentage, no concurrency count
  and no retention period is declared, so none appears.
end note
@enduml
```

| ID | Threshold (copied from the declared scope) | Unit | Verification criterion | Figure the scope does not give |
|---|---|---|---|---|
| NFR-002 | Page loads in under 3 seconds | second, end to end | Measured on the corporate network from the browser's request to the page displayed and usable, including the clocking page's script. One measurement per page the portal serves — the main screen, the clocking view, the news view and the directory. | No concurrency, no throughput and no percentile is declared. The population is 200 employees in 3 offices (STK-002); no scaling figure beyond that is stated and none is invented. |
| NFR-002 | Clock in / out responds in under 1 second | second, end to end | Measured from the press of the Clock In / Clock Out button to the confirmation shown. Server response time is the engineering target that makes this achievable, not a substitute for the check. | As above. A retried press (UC-001 A1) is not measured against the 1 second: the retry is the offline behaviour, not the normal path. |
| NFR-001 | Every one of the five audited operations writes its audit row | audited write, per operation | The five operations are: news publication (UC-006, author + timestamp), news edit (UC-007, who + when), news unpublish (UC-008, author + timestamp), worker-category change (UC-011, who + when), clocking correction or insertion (UC-004, who + when + the previous value + a free-text reason). Read the database after each operation: exactly one audit row exists, and the clocking correction is the only one carrying a previous value and a reason. | No retention period and no external compliance regime is mandated. The trail is read ad hoc from the database; no in-portal audit view screen exists and none is built. |
| NFR-001 | A write that fails to audit does not land | boolean, per operation | Break the audit write for each of the five operations: the operation is refused and the audited entity is unchanged (UC-004 EX2, UC-006 EX2, UC-007 EX2, UC-008 EX3, UC-009 EX3, UC-011 EX3). | — |
| NFR-003 | Available Monday–Friday 07:00–19:00, with fault tolerance within the corporate network | hours of the declared window | The portal serves its declared functions at the start of the window (07:00) and up to its end (19:00) on a working day, from the corporate network. | No uptime percentage and no recovery-time objective is declared; 24/7 is explicitly not required. No figure is invented for the time inside the window. |
| NFR-004 | PostgreSQL 18, major version pinned, patch level floats | major version | The running server reports major version 18. A patch-level upgrade is not a deviation. | The patch level. |

### Figures the declared scope does not give

Stated so that no later role reads an absence as an oversight and invents a number to fill it.

| Quantity | Not declared | What the scope says instead |
|---|---|---|
| Response percentile (p95, p99) | — | Two thresholds, end to end, as the employee experiences them (NFR-002). No distribution is stated and none is invented |
| Concurrent-user count, throughput, resource usage | — | The declared population is 200 employees in 3 offices (STK-002). No concurrency, throughput or resource figure is stated |
| Uptime percentage | — | Available during extended working hours Monday–Friday 07:00–19:00 with fault tolerance within the corporate network; 24/7 is not required (NFR-003) |
| Recovery-time or recovery-point objective | — | "Fault tolerance within the corporate network" (NFR-003) is the whole commitment; no RTO or RPO is stated |
| Audit retention period | — | No retention period is mandated; no external compliance regime applies; HR or Infrastructure read the trail ad hoc (NFR-001) |
| Accessibility standard beyond the design input | — | AA contrast, visible focus, targets at least 40 px, keyboard-only usable — as declared by the mandatory design input |
| Test-effort or coverage percentage | — | None. No figure exists in the declared scope and none is derived here |
| Service-level agreement, penalty or escalation | — | None declared |

### NFR-002 — verification criterion

```plantuml
@startuml
title NFR-002 - the two declared thresholds, their unit, and the criterion that verifies each

hide empty members
skinparam classAttributeIconSize 0

package "NFR-002 Performance - figures copied, none created" {
  class "Page load" as P1 <<threshold>> {
    threshold = under 3 seconds
    unit = second, end to end
    measured = browser request -> page displayed
               and usable, corporate network,
               including the clocking page's script
    applies to = every page the portal serves
  }
  class "Clocking press" as P2 <<threshold>> {
    threshold = under 1 second
    unit = second, end to end
    measured = press of Clock In / Clock Out
               -> confirmation shown
    applies to = UC-001 main flow only
    excluded = a retried press (UC-001 A1)
  }
  class "Server response time" as S <<engineering target>> {
    role = the target that makes the two
           thresholds achievable
    rule = never a substitute for the check
  }
}

P1 --> S : engineering target inside it
P2 --> S : engineering target inside it

note bottom of P1
  No percentile, no concurrency and no throughput figure is
  declared. The declared population is 200 employees in
  3 offices (STK-002); no scaling figure beyond it is stated
  and none is invented here.
end note

note bottom of P2
  A press held and retried by the browser (UC-001 A1) is the
  offline behaviour, not the normal path, and is not measured
  against the 1 second.
end note
@enduml
```

| Threshold | Unit | Verification criterion | What is excluded from the measurement |
|---|---|---|---|
| Page load under 3 seconds | second, end to end | One measurement per page the portal serves — the main screen, the clocking view, the news view, the directory — taken on the corporate network from the browser's request to the page displayed and usable, including the clocking page's script. | Nothing is excluded; the directory page is included, which is where R006 bears (a live LDAP read per search, no cache, CON-002). |
| Clock in / out under 1 second | second, end to end | Measured from the press of the Clock In / Clock Out button to the confirmation shown. | A press held and retried by the browser (UC-001 A1, up to 5 minutes) is the offline behaviour, not the normal path, and is not measured against the 1 second. |

No percentile, no concurrency and no throughput figure is declared, so none is stated.

### Figures the declared scope does not give — performance

| Quantity | Not declared | What the scope says instead |
|---|---|---|
| Response percentile (p95, p99) | — | Two thresholds, end to end, as the employee experiences them (NFR-002). A percentile distribution is not stated and none is invented |
| Concurrent-user count | — | The declared population is 200 employees in 3 offices (STK-002). No concurrency figure is stated |
| Throughput (requests per second) | — | None stated |
| Resource usage (CPU, memory) | — | None stated |

## Supportability

| Aspect | Requirement |
|---|---|
| Operating model | One .NET application on the internal Windows Server estate that Infrastructure (STK-004) already runs and has accepted operating (CON-005). Infrastructure's stated concern is not being asked to modify AD. |
| Configuration | No configuration screen exists for worker categories (CON-001), for permissions (CON-011) or for the featured item (CON-013). No feature-flag or admin-configuration requirement is declared. |
| Observability | No monitoring, logging or alerting requirement is declared apart from the audit trail of NFR-001, which is read directly from the database. |
| Data location | The portal holds Active Directory user id → worker category and nothing else about a person (CON-016); the directory data has one home, AD (CON-002). |

## Design Constraints
| ID | Constraint |
|---|---|
| NFR-004 | PostgreSQL 18 — major version pinned, patch level floats; installed by Infrastructure on the same Windows Server estate. |
| CON-005 | A .NET application deployed on and operated from the internal Windows Server estate Infrastructure already runs. Version policy recorded for this project: `net10.0` framework pin, governing the `nuget` registry; PostgreSQL pin `18`. The Software Architect anchors both in the SAD; the pins govern over the registry "latest". |
| CON-003 | Keycloak is the existing OIDC provider federating AD, operated by Infrastructure; the portal is a client. No Keycloak hosting or configuration work of any kind. |
| CON-015 | Target browsers: current Chrome and Edge. |
| CON-016 | Worker category is stored as an AD user id → category link; the local table holds two columns and nothing else. |
| CON-007 | Internal corporate network access only. |
| — | No service worker, no PWA, no client cache of directory or news is permitted (declared exclusions). |

### NFR-004 — PostgreSQL 18: the pinned major version and the boundary of the pin

```plantuml
@startuml
title NFR-004 - the pinned major version and the boundary of the pin

hide empty members

package "NFR-004 - PostgreSQL 18" {
  class "Major version 18" as M <<pinned>> {
    verified = the running server reports
               major version 18
    change = a new major is a Change Request
  }
  class "Patch level" as P <<floats>> {
    verified = not checked against the pin
    change = a patch upgrade is not a deviation
  }
  class "Installation" as I <<owner>> {
    who = Infrastructure, STK-004
    where = the same Windows Server estate
            they already operate
  }
}

M --> P : pins the major, not the patch
M --> I : installed and operated by Infrastructure

note bottom of M
  No figure beyond the major version is declared:
  no configuration parameter, no storage size,
  no backup interval and no replication topology.
  None is invented.
end note
@enduml
```

| Criterion | How it is verified |
|---|---|
| The running server is PostgreSQL major version 18 | Query the server's version and read the major number: 18. |
| The patch level is not held to the pin | A patch-level upgrade is not a deviation; the check reads the major number only. |
| A new major version is a Change Request | Any move off major 18 is a change to this constraint, not a routine upgrade. |
| Installation is Infrastructure's | PostgreSQL runs on the Windows Server estate STK-004 already operates (CON-005, STK-004). |

## Interfaces
```plantuml
@startuml
title Interfaces - what the portal talks to, the direction, and the constraint on each

hide empty members
skinparam componentStyle rectangle

actor "Employee / HR\ncorporate browser - Chrome, Edge (CON-015)" as BRW
component "Cuba Corp Portal\n.NET on the Windows Server estate (CON-005)\nPostgreSQL 18 (NFR-004)" as PORTAL
component "Active Directory\noperated by STK-004" as AD
component "Keycloak\nOIDC provider, operated by STK-004" as KC
artifact "Monthly clocking CSV\nFR-005 column contract" as CSV

BRW --> PORTAL : corporate network only (CON-007)
PORTAL --> KC : OIDC login - portal is the client (CON-003)
PORTAL --> AD : LDAP read, six fields, never a write (CON-002, CON-016)
PORTAL --> CSV : one calendar month, Europe/Madrid

note bottom of AD
  No write-back. No local copy of the employee.
  No sync job, no reconciliation, no conflict resolution.
end note
note bottom of KC
  Already registered; credentials with the development team.
  No Keycloak hosting or configuration work of any kind (CON-003).
end note
note bottom of CSV
  EmployeeId, FullName, WorkerCategory, Date,
  ClockIn, ClockOut, HoursWorked, Corrected
  EmployeeId = sAMAccountName from the session (CON-008)
end note
@enduml
```

| Interface | Counterparty | Direction | Constraint |
|---|---|---|---|
| LDAP read to Active Directory | Active Directory, operated by STK-004 | Portal reads, never writes | The six directory fields: name, job title, department, office, email, extension phone — plus the AD user id behind the category link. Read-only in the portal; no local copy; no write-back (CON-002, CON-016). |
| OIDC login | Keycloak, operated by STK-004 | Portal is the client | Corporate credentials, AD-federated. Client already registered, credentials with the development team; login testable from day one (CON-003). |
| CSV export file | HR's own tooling | Portal writes a file | FR-005 column contract, verbatim: `EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected`. One calendar month, 00:00 first day to 23:59:59 last day, Europe/Madrid. Date ISO 8601 (`2026-06-22`); ClockIn/ClockOut 24-hour `HH:mm` without seconds; HoursWorked decimal hours with two decimals (`8.25`) from the recorded clocking times, not the minute-rounded display values, empty when the clock-out is missing; Corrected `Y`/`N`; EmployeeId is the AD `sAMAccountName` from the session, written as-is, no mapping table (CON-008). |
| Corporate browser | Employee's browser on the corporate network | Portal serves pages | Current Chrome and Edge (CON-015). |
| Payroll, HR leave system, native mobile, push | — | No interface | Declared out of scope: no payroll integration, no vacation or sick-leave integration, no mobile app, no push notifications. |

### Declared exclusions that constrain an interface

No writing back to Active Directory and no editing of employee fields anywhere in the portal. No local copy of the employee, no sync job, no reconciliation screen, no conflict resolution. No audit view screen. No news archive screen. No permission administration screen.

## Applicable Standards
| Area | Standard |
|---|---|
| Date and time formats in the export | ISO 8601 date (`2026-06-22`); 24-hour time `HH:mm` without seconds; decimal hours with two decimals (FR-005). |
| Timezone | Europe/Madrid for display and export boundaries; clockings stored in UTC (CON-004). |
| Authentication | OpenID Connect through the existing Keycloak provider, federating Active Directory (CON-003). |
| Directory access | LDAP, read-only (CON-002). |
| Platform version policy | `.NET` framework pin `net10.0`; PostgreSQL pin `18` (NFR-004, CON-005). |
| Accessibility | AA contrast, visible focus, targets at least 40 px, keyboard-only usable — as declared by the mandatory design input `docs/inputs/employee-portal-design.html`. |
| UI language | English, declared by the same design input. |
| Compliance regime | None applies: no external compliance regime and no mandated retention period (NFR-001). |
| Coding and review standards | Not declared in the declared scope; the project's conventions come with the architecture in Elaboration and from `docs/CONTRIBUTING.md`. None is invented here. |

