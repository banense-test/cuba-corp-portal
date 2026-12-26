## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Test Scope
The test cases of this artifact verify the eleven declared use cases (UC-001 – UC-011) and the four declared non-functional requirements (NFR-001 – NFR-004) against the design baseline: the nine elements of the Software Architecture Document, the ten interface contracts INT-001 – INT-010, the design classes and controllers of the Design Model, and its four stored records TBL-001 – TBL-004. This pass reads the increment the integration line carries — PR #14 on `iteration/E3` (review 6516640719 APPROVED) and the CI run of that line at `30386a52`, run 52007323998: `Implementation Model#F8` closed (the clocking card generates the press key once per press, holds it in the browser and posts it unchanged on a retry), `Implementation Model#F9` closed (the `[Correct day]` control opens the panel prefilled from the selected row), `Implementation Model#F2` closed (the store adapters, the Pages layer and the FR-005 export contract carry tests against PostgreSQL), the CI test job provisioning PostgreSQL 18 with 0 skipped (`Issue #10`, `Issue #19`), and a red run — 135 executed, 10 failed, 0 skipped — whose named failure is the harness cutting its own data (`Issue #21`, `Issue #16`). The three test ideas the reworked entry points make runnable are carried as TC-058, TC-059 and TC-060.

The Test Plan artifact is not produced: its Development Case §5.2 trigger (formal delivery / regulatory audit / contractual test reporting) is recorded NOT FIRED. Per-iteration test scope is the Iteration Plan's — work item 17 for this stage — and the Evaluation Mission is the Test Evaluation Summary's.

### Measurable testing goals by quality dimension

Each goal is a threshold copied from the declared requirement it tests; none is invented. Where the declared scope gives no figure, the entry says so.

| Dimension | Measurable goal | Declared source | Test cases |
|---|---|---|---|
| Functionality | Each of the eleven declared use cases carries at least one executable test case, and every one of FR-001 – FR-011 is reached by the case that verifies it | FR-001 – FR-011; UC-001 – UC-011 | TC-001 – TC-047, TC-056 – TC-060 |
| Functionality | The FR-005 export carries the eight declared columns in the declared order, one calendar month bounded 00:00 first day to 23:59:59 last day Europe/Madrid | FR-005, CON-004 | TC-013, TC-014, TC-056 |
| Functionality | A day whose clock-out is missing exports ClockOut and HoursWorked empty, never zero, and the row is still exported | FR-005, CON-006 | TC-015 |
| Functionality | A day with no clocking produces no row | FR-005 | TC-017 |
| Functionality | Worker category is one of the four declared values or absent; no default value is invented | CON-001, CON-009 | TC-018, TC-023, TC-028, TC-029 |
| Functionality | The HR-only `[Export CSV (HR)]` control in the SCR-02 clocking-history card header runs the same FR-005 export over the month the card names, for all employees, and the card's own table stays own-clockings-only | FR-005, FR-004, CON-011, UC-003 A4, UC-002 A4 | TC-056, TC-057 |
| Functionality | The HR correction panel opens on the day HR selected, prefilled with the recorded-as-it-stands values, and the audit row's previous value equals the value the panel showed | FR-009, CON-010, NFR-001 | TC-060 |
| Reliability | A press replayed with the same pressId records exactly one clocking row, including two requests in flight at once | FR-007, CON-006, CON-010, UC-001 A1, R003 | TC-001, TC-002, TC-004, TC-058 |
| Reliability | The press key is generated once per press in the clocking card and carried unchanged through a retry, so the key the store holds is the one the employee's screen posts | FR-007, R003, CON-006, UC-001 A1 | TC-058 |
| Reliability | A press whose response is lost is re-presented by the browser inside the 5-minute window and lands once; past the window nothing is recorded and nothing is claimed | FR-007, UC-001 A1, R003 | TC-059, TC-006 |
| Reliability | Each of the five audited writes of NFR-001 leaves exactly one audit row; an audit row that cannot be written leaves the audited record unchanged | NFR-001, CON-010, R005 | TC-010, TC-011, TC-030, TC-036 |
| Reliability | A clocking row is never updated in place and never deleted; a correction appends | CON-010 | TC-007, TC-011, TC-035 |
| Reliability | At most one news item is featured at every instant, wherever the flag is set | CON-013 | TC-038, TC-040, TC-041 |
| Reliability | Unpublishing hides an item and keeps the record; no delete path exists | CON-012 | TC-035, TC-052 |
| Reliability | The portal answers at both edges of the declared availability window; no 24/7 criterion is asserted | NFR-003 | TC-054 |
| Performance | Page load under 3 seconds end to end, including the clocking page's script, in Chrome and in Edge on the corporate network | NFR-002 | TC-026 |
| Performance | Clock in / clock out answers under 1 second end to end, from the press to the confirmation | NFR-002 | TC-051 |
| Usability | Target browsers are current Chrome and Edge; the six screens are keyboard-only usable at AA contrast with targets at least 40 px; no control the declared constraints forbid exists | CON-015; mandatory design input docs/inputs/employee-portal-design.html | TC-055 |
| Usability | The two-level authorization and the read-only directory surface are visible in the screen, not only in the entry point | CON-011, CON-002 | TC-024, TC-031, TC-049, TC-057 |

### Test levels and what each level is allowed to decide

| Level | Runs where | What it decides | Cases at this level |
|---|---|---|---|
| Unit | xunit.v3 test project under `tests/`, no I/O | A rule that holds without a store: the report-row composition, the closed category list, the month boundary derived through INT-010 | the rule half of TC-014, TC-016 |
| Integration against PostgreSQL 18 | The same test project, against a real PostgreSQL 18 with `V001__baseline.sql` applied | The invariants the store holds — CON-006, CON-010, CON-013, CON-016 — and the press key of R003. No in-memory substitute holds a store-level invariant | TC-001 – TC-003, TC-005, TC-007 – TC-011, TC-027 – TC-030, TC-032, TC-034 – TC-035, TC-037 – TC-040, TC-052, TC-053, TC-060 |
| Integration against live Active Directory | The read-only LDAP path to the three offices | R001 and R006, which are confronted only against the real directory | TC-021, TC-022, TC-025 |
| System / entry point | Through the product's own entry points behind an OIDC session | The two-level authorization, the session refusal, the read-only screens, the export contract as HR reads it, both entry points that serve it, and the two screen paths of the clocking card and the correction panel | TC-006, TC-012, TC-013, TC-015, TC-017 – TC-020, TC-024, TC-026, TC-031, TC-033, TC-036, TC-041 – TC-049, TC-054, TC-056 – TC-060 |
| Acceptance-style end-to-end measurement | In Chrome and in Edge on the corporate network | NFR-002 end to end as the employee experiences it; the usability criteria of the design input; the press key the card holds across a retry | TC-051, TC-055, TC-058, TC-059 |
| Contract | The exact CSV text of the export | The FR-005 column contract, whichever entry point produced the file | TC-013 – TC-018, TC-056 |

A test at a level above never substitutes for the level below: a passing entry-point test does not show the store held the invariant, and a passing store test does not show the employee saw the right answer.

### Test automation architecture

```plantuml
@startuml
skinparam componentStyle rectangle

title Test automation architecture - xunit.v3 MTP executables, the substitutes, and the real systems the measures need

package "CI - .github/workflows/ci.yml, Integrator" {
  component "job build\nwindows-latest, dotnet 10.0.x" as BUILD
  component "job Test\nubuntu-latest, postgres:18 service,\nCUBA_PORTAL_TEST_POSTGRES exported" as CITEST
}

package "tests/ - xunit.v3 Microsoft.Testing.Platform executables, run with dotnet run" {
  component "CubaCorpPortal.Tests\nTC-001 .. TC-060" as SUITE
  component "PostgresFixture\na real PostgreSQL 18, schema V001__baseline.sql" as PGFIX <<driver>>
  component "FakePersonDirectory\nIPersonLookup stub - six fields per office" as LDAPSTUB <<stub>>
  component "TestSessionDriver\nISessionIdentity - employee and HR principals" as SESS <<driver>>
  component "FixedClock\nICorporateClock - an injected instant" as CLOCK <<stub>>
  component "RecordingAuditedWrite\nIAuditedWrite with a Fail switch" as AUDSTUB <<stub>>
  component "BrowserMeasurementRig\nChrome or Edge on the corporate network" as BROWSER <<driver>>
}

package "Systems under test and the real external systems" {
  component "CubaCorpPortal\nCOMP-001 Portal Web Surface" as PORTAL
  database "PostgreSQL 18\nTBL-001 .. TBL-004" as DB
  component "Keycloak\nexisting OIDC provider, already registered" as KC
  component "Active Directory\nread-only LDAP, three offices" as AD
}

BUILD --> CITEST
CITEST --> SUITE
SUITE --> PGFIX
SUITE --> SESS
SUITE --> CLOCK
SUITE --> AUDSTUB
SUITE --> LDAPSTUB
SUITE --> BROWSER
PGFIX --> DB : INT-009, the real store
SESS --> PORTAL
CLOCK --> PORTAL
AUDSTUB --> PORTAL
LDAPSTUB --> PORTAL : stands in for LDAP only where LDAP is not the measure
BROWSER --> PORTAL : NFR-002 and the clocking card, end to end
PORTAL --> DB
PORTAL --> KC : OIDC sign-in
PORTAL --> AD : live LDAP for R001 and R006

note right of PGFIX
  No in-memory stand-in for the store: CON-006, CON-010,
  CON-013 and the press key of R003 are store constraints
  and hold nowhere else.
  Every integration class calls PrepareAsync(), which TRUNCATEs
  the one shared database; the classes run in parallel with no
  collection fixture, so one case truncates another's rows
  (Issue #21).
end note

note bottom of LDAPSTUB
  TC-021, TC-022 and TC-025 run against the real directory:
  R001 and R006 are confronted only there (CON-002).
end note

note bottom of BROWSER
  TC-058 and TC-059 drive the clocking card the employee
  presses: clocking-press.js holds the press key in the
  browser across a retry (R003, UC-001 A1).
end note
@enduml
```

| Substitute or driver | Stands in for | Used by | Why it is legitimate there | Where it is NOT used |
|---|---|---|---|---|
| `PostgresFixture` — a real PostgreSQL 18 with `V001__baseline.sql` applied | Nothing — it is a driver, not a substitute | Every integration case | CON-006, CON-010, CON-013 and the press key are indexes of the store; an in-memory stand-in cannot hold them | never replaced by a fake |
| `FakePersonDirectory` — `IPersonLookup` returning a fixed set of six fields per office | The LDAP read | TC-018, TC-023, TC-029, TC-056, TC-060 | The case is not about what AD holds: the fields are the fixed input, the behaviour under test is the link, the export row or the name resolution | never for TC-021, TC-022, TC-025 — R001 and R006 are measured against the real directory (CON-002) |
| `TestSessionDriver` — `ISessionIdentity` returning an employee or an HR principal | The OIDC session | every system-level case that is not itself about authentication | The identity is a precondition of the case, not its subject (CON-008, CON-011) | never for TC-048, which exercises the real Keycloak client (CON-003: the client is already registered and its credentials are with the development team) |
| `FixedClock` — `ICorporateClock` at an injected instant | The wall clock | TC-005, TC-014, TC-041, TC-056 | The Europe/Madrid month boundary and the midnight rule cannot be asserted with the wall clock (CON-004) | never in the NFR-002 measurements, which run against the real clock |
| `RecordingAuditedWrite` — `IAuditedWrite` with a Fail switch | Nothing — it decorates the real mechanism | TC-010, TC-030, TC-036 | The switch forces the audit insert to fail, which is the only way to observe the rollback R005 promises | the pass path of every audited case runs the real mechanism |
| `BrowserMeasurementRig` — Chrome and Edge on the corporate network | Nothing — it is the measurement | TC-026, TC-051, TC-055, TC-058, TC-059 | NFR-002 is measured end to end as the employee experiences it; the press key of R003 lives in the browser the employee presses (UC-001 A1) | — |

Test runner and CI: xunit.v3 Microsoft.Testing.Platform executables run with `dotnet run --project <tests project>`; the VSTest path is rejected on the .NET 10 SDK and is not used. The CI job Test discovers every `tests/**/*.csproj` by name, so a new test project needs no manifest edit; it carries a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`). The integration classes share that one database and run in parallel, each calling `PrepareAsync()` which truncates all four tables — the harness defect `Issue #21` records. Every case below is written to be re-run unchanged as a regression case from the iteration that first scripts it.

### Test workflow — from a declared requirement to a recorded result

```plantuml
@startuml
title Test workflow - from a declared requirement to a measure recorded

start
:Read the declared scope, the Use-Case Model, the Supplementary Specification\nthe Software Architecture Document and the Design Model;
:Take one use case or one NFR and the risks bound to it\n(R003, R005, R004, R006, R001);
:Choose the failing scenario first - what would make this claim false;
:name the element under test - COMP-NNN, INT-NNN, CLS-NNN, TBL-NNN;
partition "Test case design - TC-NNN" {
  :State preconditions, input data, expected outcome,\npass/fail threshold copied from the declared requirement;
  :Name the observable interface point - HTTP response, CSV text,\nstore row, audit row, browser measure;
  :Assign the test level - unit, integration, system or acceptance;
  :Declare the substitute the case needs, or the real system it requires;
}
if (a product entry point reaches the element under test?) then (no)
  :the test case is DESIGNED and recorded\nwith the blocker named (Issue #6, Issue #16);
  :the measure is NOT TAKEN - never recorded as passed;
  stop
else (yes)
  :the test project carries the case,
  run by dotnet run through the CI job Test;
  :the Tester executes it against the built product;
  if (the expected outcome holds?) then (yes)
    :record Pass with the observed value;
    :the risk is re-scored on its measure in the Risk List;
  else (no)
    :record Fail with the observed value;
    :raise it in the issue tracker as change-request, nature:defect;
  endif
endif
stop

legend right
A measure not taken is not a measure passed.
A test over code no product path reaches proves
nothing about the running portal.
endlegend
@enduml
```

```plantuml
@startuml
title Test case lifecycle - TC-NNN from Designed to a recorded result

hide empty methods

[*] --> Designed : Test Designer writes the case against the design baseline
state "Designed\npreconditions, data, expected outcome, threshold, interface point" as Designed
Designed --> Blocked : no product entry point reaches the element under test
state "Blocked\nIssue #16 - not a failed measure" as Blocked
Blocked --> Designed : the blocker is cleared, the case is re-handled
Designed --> Scripted : the test project carries the case, CI job Test discovers it
state "Scripted\nxunit.v3 MTP, run via dotnet run" as Scripted
Scripted --> Executed : the Tester runs it against the built product
state "Executed\nthe observed value is recorded" as Executed
Executed --> Passed : the expected outcome holds and the threshold is met
state "Passed\nrisk re-scored on its measure" as Passed
Executed --> Failed : the expected outcome is contradicted
state "Failed\nchange-request raised in the issue tracker" as Failed
Failed --> Scripted : the fix is merged and the measure re-run
Passed --> [*]
Failed --> [*]
Blocked --> [*]

note right of Blocked
  A blocked case still carries its threshold and its
  blocker. It is the evidence a milestone reads to see
  why a risk stays open.
end note

note bottom of Passed
  No risk is retired by a design mechanism, by a green
  build, or by a test over code the product cannot reach.
end note
@enduml
```

**State of every case.** One case carries a recorded Fail and none carries a Pass: TC-038 fails inside `NewsStore.UpdateAsync` because another integration class truncated the shared database (`Issue #21`) — a failure of the harness, which neither confirms nor refutes the invariant the case asserts. The entry points are on `iteration/E3` through PR #14, the CI test job provisions PostgreSQL 18 and 0 cases skip, and the run at `30386a52` is red with 10 of 135 failing (`Issue #16`). Each case names its blocker; the verdict per case and the tally are in Test Case Catalog — Execution findings.

### The order the measures are run

```plantuml
@startuml
title The order the measures are run - the architectural stage sequence, not exposure order

start
:TC-001, TC-002, TC-058, TC-059 - the replayed press records one row (R003);
note right
  UC-001, COMP-002, COMP-008.
  R003 (P3 x I5 = 15, High), as the Risk List scores it.
  TC-058 and TC-059 measure the screen path itself: the
  card generates the key once per press and holds it
  unchanged across a retry (Implementation Model#F8 closed).
end note
if (taken?) then (no)
  :open in the Risk List, blocker named;
  stop
else (yes)
endif

:TC-026 - directory page load under 3 s end to end (R006);
:TC-021, TC-025 - live LDAP read across the three offices (R001);
note right
  UC-010, COMP-005, COMP-001. R001 measures what AD holds,
  never a product failure.
end note

:TC-013 .. TC-020, TC-056 - the FR-005 export contract and the Madrid boundary (R004);
note right
  UC-003, COMP-003, COMP-009. Eight columns, empty not zero.
  TC-056 covers the second entry point: the HR-only
  [Export CSV (HR)] control on the SCR-02 card header
  (UC-003 A4), which runs the same export over the month
  the card names.
end note

:TC-007 .. TC-012, TC-027 .. TC-041, TC-060 - the audited writes and their rollback (R005);
note right
  UC-004, UC-006 .. UC-009, UC-011, COMP-006. One audit row per
  audited write; a failed audit row rolls the write back.
  TC-060 reads the previous value the audit row carries
  against the value the [Correct day] panel showed.
end note

:record each result with its observed value;
if (the threshold holds?) then (yes)
  :re-score the risk on its measure;
else (no)
  :change-request in the issue tracker; the risk stays open;
endif
stop

legend right
The order is the architectural stage sequence the Iteration Plan
and the SAD Use-Case View fix - not exposure order: R005 (10) is
measured after R004 (9).
endlegend
@enduml
```

### What no test confronts

| Risk | Confronted by no test | Why |
|---|---|---|
| R008 (P5 × I4 = 20, High, as the Risk List scores it) | — | A schedule risk: the iteration the phase had to add because the five architecture measures were still not taken. No test can confront it — the remedy lies outside a test case: the productive branch reaches the integration line (Issue #6, PR #17), the suite runs green (`Issue #16`, `Issue #21`), and the five measures are then taken. Its exposure is re-scored in the Risk List on the measure, never by a test case. |
| R002 (Moderate, exposure 6) | — | Digital clocking adoption is a behaviour of people after first release. Measured against BG-001 and BG-003 once the portal is in use; no test asserts it. |
| R007 (Moderate, exposure 8) | — | Human queue time at a gate is measured in the Iteration Assessment, not by a test. |

No test case asserts BG-001, BG-002 or BG-003: adoption and HR time are outcomes of use, and no figure of them is declared that a test could hold.

### Coverage matrix — declared requirements to the registered test cases

Read from the trace graph of the 70 Tests edges the Test Designer registered. Every one of UC-001 – UC-011 and NFR-001 – NFR-004 carries at least one `TC-NNN`; the eight cases of TC-048 – TC-055 carry no use case and bind a declared constraint or NFR directly. No `TC-NNN` exists outside the declared scope. "Gap rank" is the rank of a test idea still uncovered in the enumeration of the Test Case Catalog.

```plantuml
@startuml
title Coverage matrix - the eleven use cases, the four NFRs and the sixteen constraints against the 60 registered test cases

hide empty members
skinparam packageStyle rectangle

package "Use cases, their FR and the TC-NNN that tests each - 52 of 60 cases" {
  class "UC-001 Clock in / out\nFR-007" as U1 <<use case>>
  class "UC-002 own clockings\nFR-004" as U2 <<use case>>
  class "UC-003 export CSV\nFR-005" as U3 <<use case>>
  class "UC-004 correct or insert\nFR-009" as U4 <<use case>>
  class "UC-005 read news\nFR-008" as U5 <<use case>>
  class "UC-006 publish news\nFR-011" as U6 <<use case>>
  class "UC-007 edit news\nFR-003" as U7 <<use case>>
  class "UC-008 unpublish news\nFR-001" as U8 <<use case>>
  class "UC-009 feature news\nFR-010" as U9 <<use case>>
  class "UC-010 directory search\nFR-006" as U10 <<use case>>
  class "UC-011 worker category\nFR-002" as U11 <<use case>>

  class "TC-001 .. TC-006\nTC-058, TC-059" as T1 <<test case>>
  class "TC-045 .. TC-047, TC-057" as T2 <<test case>>
  class "TC-013 .. TC-020, TC-056" as T3 <<test case>>
  class "TC-007 .. TC-012, TC-060" as T4 <<test case>>
  class "TC-042 .. TC-044" as T5 <<test case>>
  class "TC-032 .. TC-033" as T6 <<test case>>
  class "TC-034" as T7 <<test case>>
  class "TC-035 .. TC-036" as T8 <<test case>>
  class "TC-037 .. TC-041" as T9 <<test case>>
  class "TC-021 .. TC-026" as T10 <<test case>>
  class "TC-027 .. TC-031" as T11 <<test case>>
}

package "Cross-cutting - 8 cases bound to a declared constraint or NFR" {
  class "TC-048 CON-003 OIDC session\nTC-049 CON-011 two levels\nTC-050 CON-014 category never decides\nTC-055 CON-015 browsers" as X1 <<test case>>
  class "TC-051 NFR-002 clocking under 1 s\nTC-052 NFR-001 audit read from the store" as X2 <<test case>>
  class "TC-053 NFR-004 major 18\nTC-054 NFR-003 availability window" as X3 <<test case>>
}

U1 --> T1
U2 --> T2
U3 --> T3
U4 --> T4
U5 --> T5
U6 --> T6
U7 --> T7
U8 --> T8
U9 --> T9
U10 --> T10
U11 --> T11

class "CON with no Tests edge" as CG <<gap>>
note bottom of CG
  CON-001, CON-002, CON-004, CON-005, CON-006, CON-007,
  CON-008, CON-009, CON-010, CON-012, CON-013, CON-016 carry
  no Tests edge in the trace graph.
  All but CON-005 and CON-007 are asserted inside a use-case
  TC that cites them; those two stand in Coverage Gaps
  (ranks 48 and 49).
end note

note right of X2
  NFR-001 also reaches TC-010, TC-030, TC-032, TC-034,
  TC-035, TC-037 and TC-060, each traced to its use case.
end note

note bottom of X3
  Every UC-001 .. UC-011 is reached by at least one TC-NNN;
  every FR-001 .. FR-011 refines exactly one UC-NNN.
  No TC-NNN exists outside the declared scope.
  TC-056 and TC-057 cover the second entry point into the
  FR-005 export: the HR-only [Export CSV (HR)] control in
  the SCR-02 clocking-history card header (UC-003 A4,
  UC-002 A4).
  TC-058 and TC-059 cover the screen path of the press key
  and the browser-held retry (UC-001 A1, R003); TC-060 covers
  the [Correct day] panel prefilled from the selected row
  (UC-004, FR-009).
end note
@enduml
```

| Element | Kind | Volatility | Registered TC-NNN | Tests edge | What the registered cases do not yet assert |
|---|---|---|---|---|---|
| UC-001 | Use case | High | TC-001 – TC-006, TC-058, TC-059 | yes | A2 at screen level: no clocking button when a pair is already complete — the store refusal is TC-003, the rendered card is not asserted (gap rank 35) |
| UC-002 | Use case | Low | TC-045 – TC-047, TC-057 | yes | EX3: a day holding more than one pair is shown as recorded, never silently dropped (gap rank 29) |
| UC-003 | Use case | High | TC-013 – TC-020, TC-056 | yes | — |
| UC-004 | Use case | Low | TC-007 – TC-012, TC-060 | yes | A4: two HR members correcting the same day at once, both rows appended, none lost (gap rank 8); EX3: the store unavailable during a correction (gap rank 30); a platform fault inside the correction answered as 400 (gap rank 40) |
| UC-005 | Use case | Low | TC-042 – TC-044 | yes | EX2: the news cannot be read, no list and nothing from a client cache (gap rank 31); EX3: the featured item unpublished between the list and the banner (gap rank 36) |
| UC-006 | Use case | Low | TC-032, TC-033 | yes | EX4: two HR members publishing with the featured flag at once — the publish path, not only the setFeatured path (gap rank 27) |
| UC-007 | Use case | Low | TC-034 | yes | EX3: the item unpublished between the open and the save (gap rank 33) |
| UC-008 | Use case | Low | TC-035, TC-036 | yes | A1: unpublishing the featured item clears the banner and promotes nothing (gap rank 24); EX4: unpublish of the featured item concurrent with another HR featuring it (gap rank 28) |
| UC-009 | Use case | Low | TC-037 – TC-041 | yes | — |
| UC-010 | Use case | High | TC-021 – TC-026 | yes | — |
| UC-011 | Use case | Low | TC-027 – TC-031 | yes | EX2: the AD user id unresolved — the assign is refused (gap rank 34); EX4: two HR members setting a category for the same worker at once (gap rank 42); the [Worker categories] entry opening no distinct category-management state (gap rank 69) |
| NFR-001 | Non-functional | — | TC-010, TC-011, TC-030, TC-032, TC-034, TC-035, TC-037, TC-052, TC-060 | yes | No case asserts that no audit row covers an employee field — the read-only side of CON-002 (gap rank 25); a platform fault inside an audited write answered as 400 (gap rank 40) |
| NFR-002 | Non-functional | — | TC-026, TC-051 | yes | Page load under 3 s is measured on the directory page only; the home, clocking-history and news views are not measured (gap rank 26) |
| NFR-003 | Non-functional | — | TC-054 | yes | The composition root is never built by a test, so a fail-fast configuration section absent surfaces at deployment (gap rank 41) |
| NFR-004 | Non-functional | — | TC-053 | yes | No case asserts that a skipped store-backed measure fails the CI run instead of reporting green (gap rank 10); no case asserts the integration classes do not truncate each other's rows on the one shared database (gap rank 11) |
| CON-001 | Constraint | — | asserted inside TC-029 | no | — |
| CON-002 | Constraint | — | asserted inside TC-024, TC-031, TC-060 | no | — |
| CON-003 | Constraint | — | TC-048 | yes | — |
| CON-004 | Constraint | — | asserted inside TC-005, TC-014, TC-016 | no | — |
| CON-005 | Constraint | — | none | no | The product runs as a .NET application on the internal Windows Server estate (gap rank 48); that its composition root builds from the six `AddPortal*` extensions (gap rank 41) |
| CON-006 | Constraint | — | asserted inside TC-003, TC-005, TC-009, TC-058, TC-059 | no | — |
| CON-007 | Constraint | — | none | no | The portal answers only from the internal corporate network (gap rank 49) |
| CON-008 | Constraint | — | asserted inside TC-018, TC-045 | no | — |
| CON-009 | Constraint | — | asserted inside TC-018, TC-023, TC-028 | no | — |
| CON-010 | Constraint | — | asserted inside TC-007, TC-011, TC-035, TC-060 | no | — |
| CON-011 | Constraint | — | TC-049, TC-057, asserted inside TC-012, TC-020, TC-031, TC-036 | yes | — |
| CON-012 | Constraint | — | asserted inside TC-035 | no | — |
| CON-013 | Constraint | — | asserted inside TC-038, TC-039, TC-041 | no | — |
| CON-014 | Constraint | — | TC-050 | yes | — |
| CON-015 | Constraint | — | TC-055 | yes | — |
| CON-016 | Constraint | — | asserted inside TC-027 | no | — |

Twelve declared constraints are asserted inside a use-case case and carry no `Tests` edge of their own. The assertion is what counts for coverage; recording the edge for those twelve is the trace graph's to do — no test case is minted for it.

### Coverage Gaps

Test ideas no registered `TC-NNN` covers, addressed to the Test Designer to turn into a `TC-NNN`. The rank is the idea's position in the enumeration of the Test Case Catalog, so an idea and its gap carry one number. No gap below is dropped, and none is closed by a registered case that merely touches the same use case.

| Rank | Idea — the failure it exposes | Targets | Quality dimension | Exposure | Why no registered case covers it |
|---|---|---|---|---|---|
| 8 | Two HR members correct the same day concurrently and one appended record, or its audit row, is lost | UC-004 A4, CON-010, NFR-001 | Reliability | 10 | TC-007 – TC-011 and TC-060 are single-actor; no case runs two concurrent corrections |
| 10 | A store-backed measure reports Skipped and the CI run is recorded green, so a regression in the press key, the audit rollback or the export contract passes the gate unnoticed | NFR-004, R009, R003, R005, R004 | Reliability | 9 | The CI test job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`), so the integration cases execute with 0 Skipped; no case asserts that a case which skips again fails the run instead of reporting green |
| 11 | The integration classes share one PostgreSQL 18 database and truncate each other's rows, so a store-backed measure fails in its own harness — or reads green by luck — and the run states nothing about the invariant | NFR-004, R009, CON-006, CON-010, CON-013 | Reliability | 9 | `PostgresTestDatabase.PrepareAsync` TRUNCATEs all four tables for every integration class and the classes run in parallel with no collection fixture and no parallelisation guard (`Issue #21`); TC-038 fails on exactly that and no case asserts that a store-backed run is green on the invariant rather than on the order the classes started in |
| 24 | Unpublishing the featured item leaves the banner rendering, or promotes another item into the banner | UC-008 A1, CON-013 | Functionality | 9 | TC-035 asserts the state and the row; TC-039 asserts an explicitly cleared flag; neither reads the banner after an unpublish |
| 25 | An audit row is written for an employee field — the read-only side of the AD boundary | NFR-001, CON-002 | Functionality | 9 | TC-011 reads the audit rows of the five audited writes only |
| 26 | A page other than the directory — home, clocking history, news — is at or above 3 seconds end to end | NFR-002 | Performance | 9 | TC-026 measures the directory page only; TC-051 measures the clocking press |
| 27 | Two HR members publish with the featured flag at the same moment and both items end up featured | UC-006 EX4, CON-013 | Reliability | 9 | TC-040 exercises the concurrency on the setFeatured path, not on the publish path |
| 28 | An item is unpublished while another HR member features it: the item ends unpublished and featured | UC-008 EX4, CON-013 | Reliability | 8 | No case crosses the unpublish and the setFeatured paths in one transaction pair |
| 29 | A day holding more than one pair is silently dropped from the employee's own history instead of being shown as recorded | UC-002 EX3 | Functionality | 7 | TC-045 – TC-047 and TC-057 read a well-formed month |
| 30 | The store is unavailable during a correction: the attempt is silent, or the day changes | UC-004 EX3 | Reliability | 7 | TC-010 makes the audit write fail, not the store |
| 31 | The news cannot be read: a list or a stale list is served from a client cache | UC-005 EX2 | Reliability | 7 | TC-042 – TC-044 read a healthy store; no case makes the read fail |
| 33 | The item is unpublished between the open and the save and the save overwrites the unpublished item | UC-007 EX3, CON-012 | Functionality | 6 | TC-034 asserts an edit of an item already unpublished; the interleaving is not asserted |
| 34 | The AD user id could not be resolved for the entry and the category is still written | UC-011 EX2, CON-016 | Functionality | 6 | TC-027 – TC-030 resolve the id from the entry |
| 35 | The main screen offers a clocking button when a pair is already complete for the day | UC-001 A2, CON-006 | Usability | 6 | TC-003 asserts the store refusal; the rendered card is not asserted |
| 36 | The featured item is unpublished between the list and the banner and the banner still renders it | UC-005 EX3 | Functionality | 6 | No case interleaves the unpublish with the read |
| 40 | A platform fault inside an audited write — no open transaction, a required column null, a record neither appended nor found — is answered 400 Bad Request, so a server defect reads as a client error and the 500 disappears from the estate's logs | UC-004, NFR-001, R005 | Reliability | 6 | The middleware answers 400 for every `InvalidOperationException` (`Implementation Model#F13`); no case drives a platform fault through an audited write and reads the status code |
| 41 | The composition root is never built by a test: a missing or mis-scoped registration, or either fail-fast configuration section absent, surfaces only at deployment and the portal does not start | CON-005, NFR-003 | Reliability | 6 | `Program.cs` and the six `AddPortal*` extensions are never built by a test (`Implementation Model#F12`); TC-048 – TC-054 exercise served routes, not the registration of the services behind them |
| 42 | Two HR members set a category for the same worker at the same moment and the trail holds one change | UC-011 EX4, NFR-001 | Reliability | 5 | TC-027 – TC-030 are single-actor |
| 48 | The product does not run as a .NET application on the internal Windows Server estate | CON-005 | Functionality | 4 | TC-053 reads the PostgreSQL version only |
| 49 | The portal answers a request from outside the internal corporate network | CON-007 | Reliability | 4 | TC-054 probes inside the window from the corporate network only |
| 69 | The `[Worker categories]` sidebar entry opens the directory in no distinct state, so the category-management state the navigation promises never renders | UC-011, FR-002 | Usability | 4 | TC-027 – TC-031 exercise the assign path through the directory screen; no case asserts the state the navigation entry opens (`Implementation Model#F11`) |

Twenty-one ideas carry no registered `TC-NNN`. The ideas of ranks 1, 4 and 5 became TC-058, TC-059 and TC-060: the press key that reaches the screen (`Implementation Model#F8` closed), the browser-held retry (`clocking-press.js` holds the key in the session and re-presents the press inside the five-minute window), and the `[Correct day]` panel opened from the selected row (`Implementation Model#F9` closed). Rank 10 was raised by the evidence the Elaboration 2 increment produced (`Implementation Model#F10`); ranks 11, 40, 41 and 69 by the evidence the increment of Elaboration 3 produced — the shared-database truncation `Issue #21` records, and `Implementation Model#F13`, `#F12` and `#F11`.

The highest exposure no registered case covers is 10: rank 8, two HR members correcting the same day concurrently and one appended record lost. The exposure-15 ideas of R003 now each carry a registered case — TC-001, TC-002, TC-004, TC-058 and TC-059 for the replayed press and the screen path that posts the key; the gap of rank 1 no longer stands. The two exposure-9 gaps of R009 — ranks 10 and 11 — have no registered case: the CI service `Issue #10` provisioned put the store cases back in the run, and `Issue #21` is what the run then produced.

R008 (P5 × I4 = 20, High), as the Risk List scores it, is a schedule risk no test confronts; its avoidance and its re-scoring are recorded in "What no test confronts" above.

NFR-003 declares "fault tolerance within the corporate network" with no figure behind it: no failover measure, no node count and no recovery time is declared, so TC-054 asserts only that the portal answers at both edges of the declared window and asserts nothing about tolerance. No number is invented to fill the absence.

## Test Case Catalog
Every case names the failure it is designed to expose first, then the expectation that would disprove the implementation. A case with a plausible failure scenario in mind is a test; a case without one is a confirmation.

```plantuml
@startuml
title Test coverage map - 60 test cases over the eleven declared use cases and the declared NFRs

hide empty members
skinparam packageStyle rectangle

package "UC-001 Clock in / Clock out - Volatility High" {
  class "TC-001 .. TC-006, TC-058, TC-059" as T1 <<test case>>
  class "UC-001" as U1 <<use case>>
  class "R003 exposure 15" as R3 <<risk>>
  class "COMP-002, COMP-008\nINT-001 press, ux_clocking_press" as E1 <<element>>
}

package "UC-004 Correct or insert a clocking" {
  class "TC-007 .. TC-012, TC-060" as T4 <<test case>>
  class "UC-004" as U4 <<use case>>
  class "R005 exposure 10" as R5 <<risk>>
  class "COMP-006, COMP-002\nINT-007 append, INT-001 correct" as E4 <<element>>
}

package "UC-003 Export monthly clocking report - Volatility High" {
  class "TC-013 .. TC-020\nTC-056 second entry point" as T3 <<test case>>
  class "UC-003" as U3 <<use case>>
  class "R004 exposure 9" as R4 <<risk>>
  class "COMP-003, COMP-009\nINT-002 exportCsv, INT-010 monthBoundary" as E3 <<element>>
}

package "UC-010 Search employee directory - Volatility High" {
  class "TC-021 .. TC-026" as T10 <<test case>>
  class "UC-010" as U10 <<use case>>
  class "R001 exposure 9\nR006 exposure 9" as R16 <<risk>>
  class "COMP-005, COMP-001\nINT-005 search, INT-006 forUserIds" as E10 <<element>>
}

package "UC-011 Assign or clear worker category" {
  class "TC-027 .. TC-031" as T11 <<test case>>
  class "UC-011" as U11 <<use case>>
  class "COMP-005, COMP-006\nINT-006 assign, TBL-004" as E11 <<element>>
}

package "UC-006, UC-007, UC-008 - the news write lifecycle" {
  class "TC-032 .. TC-036" as T6 <<test case>>
  class "UC-006 - UC-008" as U6 <<use case>>
  class "COMP-004, COMP-006\nINT-004, TBL-003" as E6 <<element>>
}

package "UC-009 Feature or unfeature news" {
  class "TC-037 .. TC-041" as T9 <<test case>>
  class "UC-009" as U9 <<use case>>
  class "COMP-004, COMP-008\nINT-004 setFeatured, ux_news_featured" as E9 <<element>>
}

package "UC-005 and UC-002 - the read-only views" {
  class "TC-042 .. TC-044 news feed\nTC-045 .. TC-047 own month\nTC-057 own table for an HR member" as T52 <<test case>>
  class "UC-005, UC-002" as U52 <<use case>>
}

package "Cross-cutting - session, authorization, performance, audit, store, availability, usability" {
  class "TC-048 CON-003 session\nTC-049 CON-011 two levels\nTC-050 CON-014 category never decides access\nTC-051 NFR-002 clocking under 1 s\nTC-052 NFR-001 audit trail\nTC-053 NFR-004 major 18\nTC-054 NFR-003 availability window\nTC-055 CON-015 usability" as TX <<test case>>
}

T1 --> U1
T4 --> U4
T3 --> U3
T10 --> U10
T11 --> U11
T6 --> U6
T9 --> U9
T52 --> U52
U1 --> R3
U4 --> R5
U3 --> R4
U10 --> R16
T1 --> E1
T4 --> E4
T3 --> E3
T10 --> E10
T11 --> E11
T6 --> E6
T9 --> E9

note right of T1
  Every declared use case UC-001 .. UC-011 carries at
  least one test case; no test case exists outside the
  declared scope.
end note

note bottom of R3
  R003, R005, R004, R006 and R001 are the five measures
  the Evaluation Mission binds.
  R002, R007 and R008 (P5 x I4 = 20, High), as the Risk
  List scores them, are confronted by no test.
end note
@enduml
```

### Execution findings

Build under test: `iteration/E3` at `30386a520588f1d0f08f0e76080f1f20f8b05c6a`, CI run 52007323998 — job Test failed: 135 cases executed, 10 failed, 0 Skipped. The one case the log names reaches its assertion and dies inside product code: `PostgresNewsStoreTests.ux_news_featured_refuses_a_second_featured_row_at_the_store` → `NewsStore.UpdateAsync` line 89 (the `rows.Count != 1` guard) → `PortalDataStore.InTransactionAsync`. The `UPDATE … RETURNING` matched zero rows where the case asserts the `ux_news_featured` unique violation: a row the case inserted was removed between its seed and its assertion by another integration class's `TRUNCATE` in `PostgresTestDatabase.PrepareAsync`, because the integration classes run in parallel against the one PostgreSQL 18 database with no collection fixture and no parallelisation guard (`Issue #21`). `Issue #16` (`severity:blocker`, `integration-regression`) is the record of the red run on the integration line and the halted merge loop; `PR #17` is open. `main` stands at run 51961594495, `b36ad169`, over a host that serves no declared function (`Issue #6`).

```plantuml
@startuml
title Architecture Test Execution - the sequence as executed against build 30386a52

start
:Read the Test Case baseline, the Review Record findings and the issue tracker;
:Smoke gate - read the CI build of the iteration integration line;
note right
  iteration/E3 at 30386a52, run 52007323998 - job Test failure.
  135 executed, 10 failed, 0 Skipped (Issue #16).
  PR #14 APPROVED (review 6516640719); PR #17 open.
end note
if (does the built product serve a declared entry point?) then (yes)
  :the OIDC client is wired and the entry points the Design Model
  names are mapped on iteration/E3 (PR #14) - entry points pass;
  if (does the CI test job pass?) then (no)
    :red - 135 executed, 10 failed, 0 Skipped (Issue #16);
    :read the failure the log names - PostgresNewsStoreTests line 99,
    through NewsStore.UpdateAsync (NewsStore.cs:89) and
    PortalDataStore.InTransactionAsync;
    :TC-038 recorded Fail on that case;
    :the other 59 cases recorded Blocked, blocker named per case;
  else (yes)
    :run the five measures - R003, R005, R004, R006, R001;
  endif
else (no)
  :main at b36ad169 still maps /healthz only (Issue #6);
endif
:no measure of the mission is taken - re-score no risk;
stop

note right
  Nine further cases of the 135 fail in this run; the run summary
  does not name them, so no verdict is attributed to them.
  A measure taken on a branch is not a measure on the product:
  the mechanisms sit on iteration/E3 awaiting the merge (PR #17).
end note
@enduml
```

**Smoke gate: the entry points are on the integration line; the build is red, so no measure of the mission is taken from this run.** PR #14 carries the OIDC client (CON-003), the entry points the Design Model names, the clocking card that generates the press key once per press and posts it unchanged on a retry (`Implementation Model#F8` closed), the `[Correct day]` panel prefilled from the selected row (`#F9` closed), and the store, Pages-layer and export-contract tests against PostgreSQL (`#F2` closed). The CI test job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`), so the suite executes with 0 Skipped. Ten of the 135 cases fail; the log names one of them, whose failure is the harness and not the product (`Issue #21`), and names no other. That case is recorded Fail on the outcome it observed; the other 59 are Blocked. No measure of the five the Evaluation Mission binds is read from a red run.

| What the gate rests on | Observed on `iteration/E3` (`30386a52`, CI run 52007323998) |
|---|---|
| CI build of this project | run 52007323998 — failure: 135 executed, 10 failed, 0 skipped |
| PostgreSQL 18 in the CI test job | `postgres:18` service container provisioned, `CUBA_PORTAL_TEST_POSTGRES` exported (`Issue #10`, `Issue #19`) |
| Suite execution | 135 cases execute, 0 Skipped |
| Suite result | 10 failed; one named — `PostgresNewsStoreTests` dies in `NewsStore.UpdateAsync` on a row another integration class truncated (`Issue #21`) |
| Routes the product maps | every entry point the Design Model names — clocking press, own month, export, directory search, news editorial path |
| Authentication registered | OIDC client wired against the registered Keycloak client (CON-003) |
| Press key on the screen path | `clocking-press.js` generates the `pressId` once per press, holds it in `sessionStorage` and posts it unchanged across a retry (`Implementation Model#F8` closed) |
| HR correction panel | `[Correct day]` opens the panel prefilled from the selected row (`Implementation Model#F9` closed) |
| Measures of the Evaluation Mission taken | 0 of 5 |
| Risks re-scored | 0 — R003, R005, R004, R006, R001 carry no new score |

#### Why each measure is still not taken

| Measure (TC) | Risk | What the build carries | Why the measure is still not taken |
|---|---|---|---|
| TC-001 – TC-006, TC-058, TC-059 — the replayed press records one row | R003 | `ClockingDay`, `PressKey`, `ClockingService`, the press key index `ux_clocking_press`; `clocking-press.js` holds one key per press across a retry; `PostgresClockingStoreTests`, `ClockingServiceTests` | the CI run is red (`Issue #16`) and the store suite fails in its own harness (`Issue #21`), so no store result of this run is readable; the browser cases TC-058 and TC-059 have not run |
| TC-007 – TC-012, TC-060 — the audited write and its rollback | R005 | `AuditedWriteService`, `AuditStore`, `RecordingAuditedWrite` with its Fail switch; `AuditedWriteServiceTests`, `NoDeletePathTests`, `SchemaInvariantTests` | `Issue #16` — the CI run is red; `Issue #21` — the store suite fails in its harness before a verdict can be read |
| TC-013 – TC-020, TC-056 — the FR-005 export contract and the Madrid month boundary | R004 | `MonthReportService`, `YearMonth`, `DateRange`, `CorporateClock`; `PostgresExportContractTests` asserts the contract against PostgreSQL (`Implementation Model#F2` closed) | `Issue #16` — the CI run is red; `Issue #21` — the contract cases share the truncated database |
| TC-021 – TC-026 — the directory read and the page load | R006 | `DirectoryQueryService`, `LdapPersonDirectory`, `UnavailablePersonDirectory` | no end-to-end measurement has run: it needs Chrome or Edge on the corporate network against a running portal (CON-015), and the integration line is not merged (`Issue #16`) |
| TC-021, TC-022, TC-025 — the live LDAP read across the three offices | R001 | `LdapPersonDirectory` — projected, paged, read-only, uncached (CON-002) | the live read has not been exercised against the three offices, which is where R001 is confronted |

No risk is re-scored: a measure not taken against the product is not a measure passed.

#### Verdict per test case

Elaboration iteration 3, build `iteration/E3` at `30386a52`, CI run 52007323998. `Issue #16` is the red CI run on the integration line and `Issue #21` the harness defect the named failure records; where both appear the store measure is not readable from this run. One case carries a recorded Fail, 59 are Blocked, none Pass.

| TC | UC | Verdict | Blocker |
|---|---|---|---|
| TC-001 | UC-001 | Blocked | `Issue #16` — CI red; `Issue #21` — store suite fails in its harness |
| TC-002 | UC-001 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-003 | UC-001 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-004 | UC-001 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-005 | UC-001 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-006 | UC-001 | Blocked | no end-to-end run against a served clocking card; PR #17 open (`Issue #16`) |
| TC-007 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-008 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-009 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-010 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-011 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-012 | UC-004 | Blocked | no end-to-end run against a served HR screen; PR #17 open (`Issue #16`) |
| TC-013 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-014 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-015 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-016 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-017 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-018 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-019 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-020 | UC-003 | Blocked | no end-to-end run against a served HR screen; PR #17 open (`Issue #16`) |
| TC-021 | UC-010 | Blocked | the live LDAP read has not been exercised against the three offices |
| TC-022 | UC-010 | Blocked | the live LDAP read has not been exercised against the three offices |
| TC-023 | UC-010 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-024 | UC-010 | Blocked | no end-to-end run against a served directory screen; PR #17 open (`Issue #16`) |
| TC-025 | UC-010 | Blocked | the live LDAP read has not been exercised against the three offices |
| TC-026 | UC-010 | Blocked | no page measure has run in Chrome or Edge on the corporate network (NFR-002) |
| TC-027 | UC-011 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-028 | UC-011 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-029 | UC-011 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-030 | UC-011 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-031 | UC-011 | Blocked | no end-to-end run against a served directory screen; PR #17 open (`Issue #16`) |
| TC-032 | UC-006 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-033 | UC-006 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-034 | UC-007 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-035 | UC-008 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-036 | UC-008 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-037 | UC-009 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-038 | UC-009 | Fail | `Issue #21` — the case fails inside `NewsStore.UpdateAsync` (its own `UPDATE … RETURNING` matched zero rows) because another integration class truncated the shared database; the failure is the harness, not the invariant, which this run neither confirms nor refutes (CON-013) |
| TC-039 | UC-009 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-040 | UC-009 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-041 | UC-009 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-042 | UC-005 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-043 | UC-005 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-044 | UC-005 | Blocked | no end-to-end run against a served news screen; PR #17 open (`Issue #16`) |
| TC-045 | UC-002 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-046 | UC-002 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-047 | UC-002 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-048 | CON-003 | Blocked | no unauthenticated request has been made against a served route; PR #17 open (`Issue #16`) |
| TC-049 | CON-011 | Blocked | no end-to-end enumeration of the reachable surface across two sessions; PR #17 open (`Issue #16`) |
| TC-050 | CON-014 | Blocked | no end-to-end diff of the reachable surface across two categories; PR #17 open (`Issue #16`) |
| TC-051 | NFR-002 | Blocked | no clocking-press measure has run in Chrome or Edge on the corporate network |
| TC-052 | NFR-001 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-053 | NFR-004 | Blocked | no measure has queried the deployed server's version |
| TC-054 | NFR-003 | Blocked | no availability probe inside the declared window has run |
| TC-055 | CON-015 | Blocked | no usability walk of the six screens has run in Chrome or Edge |
| TC-056 | UC-003 | Blocked | `Issue #16` — CI red; `Issue #21` |
| TC-057 | UC-002 | Blocked | no end-to-end run of the SCR-02 card in either session; PR #17 open (`Issue #16`) |
| TC-058 | UC-001 | Blocked | no end-to-end run of the clocking card path; PR #17 open (`Issue #16`) |
| TC-059 | UC-001 | Blocked | no end-to-end run of the browser-held retry; PR #17 open (`Issue #16`) |
| TC-060 | UC-004 | Blocked | `Issue #16` — CI red; `Issue #21` |

**Verdict tally, Elaboration iteration 3:** Pass 0 — Fail 1 — Blocked 59. The one Fail is the harness failing before the invariant was exercised (`Issue #21`); it is not a verdict on CON-013. Every case keeps its threshold and the element it measures; `Issue #16`, `Issue #21` and the named measurement that has not run say what re-opens each one. The cases are re-run unchanged as regression cases from the iteration that first scripts them.

#### Regression status

No case has a recorded Pass on the integration line in any Elaboration iteration, so no prior result was re-executed and no regression is observable. The CI job Test discovers every `tests/**/*.csproj` by name and runs it with `dotnet run` against the provisioned PostgreSQL 18 service container; on `iteration/E3` at `30386a52` 135 cases execute with 0 Skipped and 10 fail. Every one of the 60 cases is recorded to be re-run unchanged once the run is green.

### UC-001 — Clock in / Clock out (TC-001 – TC-006, TC-058, TC-059)

```plantuml
@startuml
title Adversarial test workflow - UC-001 press, the four ways it can record the wrong thing (TC-001 .. TC-006)

|Test harness|
start
:seed one employee, no clocking for today;
:open a real PostgreSQL 18 session (NFR-004);
:open a session as the employee (CON-003);

|Store under test|
:TC-001 - submit the SAME pressId twice, 30 s apart;
if (exactly one row for (ad_user_id, work_date, press_id)?) then (yes)
  :check the second answer returns the stored clocking,
  not a new one (R003 holds);
else (no)
  :FAIL - two rows: CON-006 and CON-010 are unattainable;
  stop
endif
:TC-002 - submit the SAME pressId from two requests in flight;
if (exactly one row after both commits?) then (yes)
  :PASS - the unique index serialised them;
else (no)
  :FAIL;
  stop
endif
:TC-003 - close the pair, then press again on the same day;
if (refused, and no second completed employee row?) then (yes)
  :PASS - CON-006 holds at the store;
else (no)
  :FAIL - a day carried two pairs;
  stop
endif
:TC-004 - replay the press at T+4 min with a client-supplied timestamp;
if (the recorded clock_in_utc is the server UTC of the FIRST accepted request?) then (yes)
  :PASS - a browser-supplied time is never trusted (CON-004);
else (no)
  :FAIL - the replay or the client wrote the time;
  stop
endif
:TC-005 - inject 23:58 local press, let midnight pass, read the day;
if (the day is incomplete and exports ClockOut and HoursWorked EMPTY?) then (yes)
  :PASS - a pair never crosses midnight (CON-006);
else (no)
  :FAIL;
  stop
endif
:TC-006 - hold a press past the 5-minute window;
if (nothing recorded and no confirmation claimed?) then (yes)
  :PASS - the card never claims a clocking that did not land;
else (no)
  :FAIL - an unrecorded press was confirmed;
  stop
endif
stop
@enduml
```

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-001 | A replay of a press is recorded twice — the response was lost and the browser sends the same press again | Integration, PostgreSQL 18 | Session D7 for the employee; no clocking today; submit pressId P, then submit P again 30 s later | Exactly one `TBL-001` row for `(ad_user_id, work_date, P)`; the second answer returns the stored clocking and creates none. Fail if two rows exist | `ux_clocking_press`; `SELECT count(*) FROM clocking_record WHERE press_id = P`; INT-001 `press` |
| TC-002 | Two requests carrying the same pressId are in flight at once and both insert | Integration, concurrency | Two tasks issue the same pressId P concurrently | One row after both commits; one request reads back the stored row and no error reaches the employee. Fail if two rows exist or the employee sees a server error | `Task.WhenAll` over the press entry point; INT-009 transaction; INT-001 `press` |
| TC-003 | A day gets a second pair — the employee presses again after a completed pair | Integration, PostgreSQL 18 | Day complete for D7 today; a press is submitted | Refused; no second employee-recorded completed row; the day still reads Complete. Fail if a second row lands or the status changes | `ux_clocking_day_complete`; INT-001 `press` and `status`; CON-006 |
| TC-004 | The replay, or the browser, dictates the recorded time | Integration, injected clock | pressId P accepted at T0; replayed at T0+4 min carrying a client-supplied timestamp | `clock_in_utc` equals the server UTC of the first accepted request on both responses. Fail if the replay's arrival time or the client value is stored | Compare `clock_in_utc` to `FixedClock` at T0; CON-004 |
| TC-005 | A pair crosses midnight and is exported as a closed day | Integration, injected clock | Press at 23:58 Europe/Madrid; advance the injected clock past midnight; read the day and the export row | The day is incomplete (`clock_out_utc` NULL); the exported row carries ClockOut and HoursWorked EMPTY. Fail if a closed pair spans two dates or a zero is exported | INT-010 `toUtc(local, date)`; `TBL-001` read; INT-002 `exportCsv`; CON-006 |
| TC-006 | A press that never reached the portal is shown as confirmed | System, browser | Press the button with the request path to the portal failing; keep it failing past 5 minutes | Nothing is recorded and the card claims no clocking; the employee is told the press is not recorded. Fail if the confirmation renders | `BrowserMeasurementRig`, Chrome and Edge; row count afterwards; UC-001 A1 |
| TC-058 | The clocking card mints a fresh press key per request, so a retried press is recorded as a second row — the key exists in the store and in the API and never reaches the employee's screen | Acceptance, browser and store | Session D7 (data set D5); open the clocking card in Chrome and in Edge; press Clock In; drop the response; submit the press again inside the 5-minute window; read the store | Both submissions carry the SAME `pressId`; exactly one `TBL-001` row exists for `(ad_user_id, work_date, press_id)` after both; the card shows one confirmation. Fail if the second submission carries a different key, or two rows exist | `clocking-press.js` on SCR-01 posts the key to `OnPostPressAsync(Guid pressId)`; `ux_clocking_press`; `SELECT count(*) FROM clocking_record WHERE clock_in_utc >= <today> AND source = 'Employee'`; INT-001 `press`; R003, CON-006, CON-010 |
| TC-059 | The browser-held retry the declared scope includes is not built: a press whose response is lost is never re-presented and the day is left with no clocking | Acceptance, browser and store | Session D7 (data set D5); press with the request path failing, then restore it inside the 5-minute window; separately, let the window elapse with the path still failing | Inside the window: the card re-presents the held press with the same key and exactly one row lands. Past the window: the held key is abandoned, nothing is recorded and nothing is claimed — the card states the window elapsed. Fail if a press is never re-presented, if it lands twice, or if anything is confirmed past the window | `clocking-press.js` (`sessionStorage`, `WINDOW_MS = 5 min`); the card's state line and the row count; UC-001 A1, FR-007, R003 |

### UC-004 — Correct or insert a clocking (TC-007 – TC-012, TC-060), with the shared audited-write workflow

```plantuml
@startuml
title Adversarial test workflow - the audited write, the three ways NFR-001 can be lost (TC-007 .. TC-012, TC-027 .. TC-041, TC-060)

|Test harness|
start
:open a session as an HR group member (CON-011);

|Audit Trail mechanism|
:TC-007 - HR corrects a day's clock-out with a free-text reason;
if (a NEW clocking row is appended, the earlier row is\nunmodified, and exactly one audit row carries\nwho, when, previous value and reason?) then (yes)
  :PASS - CON-010, NFR-001;
else (no)
  :FAIL;
  stop
endif
:TC-008 - HR submits a correction with a blank reason;
if (refused and nothing written?) then (yes)
  :PASS - a reason is part of every correction (FR-009);
else (no)
  :FAIL;
  stop
endif
:TC-009 - HR submits a clock-out on the following calendar date,\nand a second pair for one day;
if (both refused by the write, nothing written?) then (yes)
  :PASS - CON-006 at the boundary;
else (no)
  :FAIL;
  stop
endif
:TC-010 - make the audit row fail to write, then retry the correction;
if (the clocking row did NOT land and the day is unchanged?) then (yes)
  :PASS - R005 avoided: both rows commit or neither;
else (no)
  :FAIL - the clocking landed without its audit row;
  stop
endif
:TC-011 - read the audit table directly as a database client;
if (each of the five audited writes leaves exactly one row, and only\nthe clocking correction row carries previous_value and reason?) then (yes)
  :PASS - NFR-001; no in-portal audit screen exists;
else (no)
  :FAIL;
  stop
endif
:TC-012 - attempt a correction from an employee session (not HR);
if (the correction is not offered and the write is refused?) then (yes)
  :PASS - CON-011;
else (no)
  :FAIL;
  stop
endif
:TC-027 .. TC-041, TC-060 - the same four questions asked of the\nnews and category audited writes and of the correction panel;
if (one audit row per write, rollback on a failed audit row,\nHR-only, invariant held under concurrency?) then (yes)
  :PASS;
else (no)
  :FAIL;
  stop
endif
stop
@enduml
```

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-007 | A correction overwrites the original record instead of appending | Integration, PostgreSQL 18 | Session D6 (HR); D2 has clock-in 08:00 local and no clock-out; HR corrects with clock-out 16:15 local and reason "forgot to clock out" | A NEW `TBL-001` row appended with `source = HrCorrection`, carrying the reason and the previous value; the earlier row unchanged in every column; one `TBL-002` row with who, when, previous value and reason. Fail if the earlier row changed or was deleted | INT-001 `correct`; INT-007 `append`; read both rows and the audit row; CON-010, NFR-001 |
| TC-008 | A correction with no reason is accepted | Integration | Same day; submit reason `""` and reason `"   "` | Both refused; no clocking row and no audit row written. Fail if any row lands | Entry point form/API; `ck_clocking_hr_reason`; FR-009 A1 |
| TC-009 | The day shape is broken by the correction | Integration | HR enters a clock-out falling on the following calendar date; then a second pair for the same day | Both refused, nothing written. Fail if either lands | Two separate submissions; CON-006; INT-010 `toUtc(local, date)` |
| TC-010 | The clocking row lands without its audit row | Integration | Audit write forced to fail (`RecordingAuditedWrite.Fail`); retry the correction | The transaction rolled back: no new clocking row, no audit row, the day unchanged. Fail if the clocking row exists | Row counts on `TBL-001` and `TBL-002` before and after; R005; NFR-001 |
| TC-011 | The audit trail misses a write or records the wrong fields | Integration, database read | Perform each of the five audited writes of NFR-001 once: publish, edit, unpublish, worker-category change, clocking correction | Exactly one `TBL-002` row per write; only the clocking correction row carries `previous_value` and `reason`; the news and category rows carry who and when only. Fail if any write is unrepresented or a previous value appears elsewhere | Direct SQL read of `audit_record` with the index `ix_audit_subject`; NFR-001 |
| TC-012 | An employee corrects their own clocking | System | Session D7 (not HR) on SCR-02 and SCR-06 | No correction action on any screen; a direct request is refused. Fail if any path succeeds | Rendered-control absence check (FR-009); entry-point refusal; CON-011 |
| TC-060 | The HR correction panel opens keyed by a free-typed AD user id or shows no recorded-as-it-stands values, so HR corrects the wrong employee's day or audits a previous value that never was | Integration, PostgreSQL 18 and screen | Session D6 (HR) on SCR-06; D2 holds clock-in recorded, no clock-out; HR selects D2's day row and presses `[Correct day]`; then enters a clock-out with a free-text reason and submits | The panel opens on D2's day, prefilled with the recorded values (clock-in set, clock-out empty) and offers no free-typed AD user id; after submit one `TBL-001` row is appended and the `TBL-002` row's `previous_value` equals the value the panel showed. Fail if the panel opens on another day, empty, or accepts a typed id; fail if the audited previous value is not the recorded one | FR-009; CON-010; NFR-001; INT-001 `correct`; read the appended row and the audit row against what the panel rendered |

### UC-003 — Export monthly clocking report (TC-013 – TC-020)

```plantuml
@startuml
title Adversarial test workflow - UC-003 export, the five ways the CSV can lie (TC-013 .. TC-020)

|Test harness|
start
:seed clockings across a month boundary with an injected clock;
:open a session as an HR group member (CON-011);

|Clocking Report|
:TC-013 - read the CSV header and column order;
if (EmployeeId, FullName, WorkerCategory, Date, ClockIn,\nClockOut, HoursWorked, Corrected - in that order?) then (yes)
  :PASS - the FR-005 contract is verbatim;
else (no)
  :FAIL - the report HR reads is not the contract;
  stop
endif
:TC-014 - place clockings either side of the Madrid month boundary\nincluding a DST change;
if (00:00:00 on the first day and 23:59:59 on the last are IN,\nand the adjacent days are OUT?) then (yes)
  :PASS - Europe/Madrid boundary (CON-004);
else (no)
  :FAIL - a UTC boundary was used;
  stop
endif
:TC-015 - seed a day with a clock-in and no clock-out;
if (ClockOut and HoursWorked are EMPTY and the row is still exported?) then (yes)
  :PASS - empty means unknown, zero would be a lie;
else (no)
  :FAIL - a zero was written;
  stop
endif
:TC-016 - seed 08:02 and 17:03 and read HoursWorked;
if (the value is computed from the recorded instants to two decimals,\nnot from the minute-rounded display values?) then (yes)
  :PASS;
else (no)
  :FAIL;
  stop
endif
:TC-017 - seed a corrected day, and a day with no clocking;
if (Corrected = Y on the first, N elsewhere, and NO row for the day\nwith no clocking?) then (yes)
  :PASS - the portal records clockings, not absences;
else (no)
  :FAIL;
  stop
endif
:TC-018 - seed an employee with no worker category;
if (WorkerCategory is blank and the EmployeeId is the sAMAccountName\nwritten as-is?) then (yes)
  :PASS - no default invented (CON-009), no mapping (CON-008);
else (no)
  :FAIL;
  stop
endif
:TC-019 - make Active Directory unreachable, request the export;
if (the export is not produced and the reason states it?) then (yes)
  :PASS - no partial CSV, no local copy (CON-002);
else (no)
  :FAIL - a CSV with invented or missing names;
  stop
endif
:TC-020 - request the export as a non-HR session;
if (refused?) then (yes)
  :PASS - CON-011;
else (no)
  :FAIL;
  stop
endif
stop
@enduml
```

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-013 | The column contract is reordered, renamed or extended | Contract | Session D6; month fixture M-JUN seeded | Header text is exactly `EmployeeId,FullName,WorkerCategory,Date,ClockIn,ClockOut,HoursWorked,Corrected`, eight columns, in that order. Fail on any deviation | Read the first line of the returned CSV; INT-002 `exportCsv`; FR-005 |
| TC-014 | The month is bounded in UTC rather than Europe/Madrid | Contract, injected clock | Clockings at 00:00:30 Madrid on the first day, 23:59:59 Madrid on the last day, 23:59:59 on the day before the first, 00:00:00 on the first day of the next month; run once on M-JUN and once on M-DST (the month containing the offset change) | The first two produce rows, the last two produce none, on both fixtures and across the offset change. Fail if a day outside the Madrid month appears or a day inside is dropped | INT-010 `monthBoundary` and `toUtc`; row presence per date; CON-004 |
| TC-015 | A missing clock-out exports as zero, or the row is dropped | Contract | D2 day with a clock-in and no clock-out, inside the month | ClockOut and HoursWorked are EMPTY and the row is still exported. Fail on `0`, `0.00`, a dash, or a missing row | Parse the CSV row; FR-005; CON-006 |
| TC-016 | HoursWorked is computed from the minute-rounded display values | Contract | Row A: clock-in 08:00 local, clock-out 16:15 local. Row B: clock-in 08:00:40, clock-out 16:15:10 | Row A = `8.25`; row B = `8.24` — computed from the recorded instants, not from the minute-rounded 08:00–16:15 which would give `8.25`. Fail if row B reads `8.25` | Parse `HoursWorked`; INT-002; FR-005 |
| TC-017 | Absent days produce rows, or the Corrected flag is wrong | Contract | One day HR corrected, one day untouched, one day with no clocking at all (weekend) | `Corrected = Y` on the corrected day, `N` on the untouched day, and NO row for the day without clockings. Fail if a row exists for the empty day or a flag is inverted | Count rows per date; FR-005 |
| TC-018 | A worker with no category gets a default, or EmployeeId is not the network login | Contract | D3 worker with no `TBL-004` row and clockings in the month | `WorkerCategory` cell empty on every row of that worker; `EmployeeId` equals the session `sAMAccountName` character for character. Fail on any substituted value | Compare against the session claim; CON-008, CON-009 |
| TC-019 | A CSV is produced without the AD names, or a partial one is | Contract, AD unavailable | The `FullName` resolution path made to fail for the export | The export is not produced at all; the view states it could not be produced; no file and no partial CSV. Fail if any CSV is returned | Entry-point response and file absence; INT-005 `resolveNames`; CON-002 |
| TC-020 | A non-HR user exports the report | System | Session D7 (not HR); request the report and the export | The report is not offered and the request is refused. Fail if any rows are returned | Entry-point refusal and sidebar absence; CON-011 |

### UC-010 — Search employee directory (TC-021 – TC-026)

```plantuml
@startuml
title Adversarial test workflow - UC-010 directory search, the four ways the read can deceive (TC-021 .. TC-026)

|Test harness|
start
:open a session as an employee (CON-003);
:point IPersonLookup at the real three-office directory (CON-002);

|Directory and Person Identity|
:TC-021 - search by name, by department and by office;
if (every matching entry carries the six AD fields\nplus the worker category?) then (yes)
  :PASS - FR-006;
else (no)
  :FAIL;
  stop
endif
:TC-022 - pick a worker whose AD attribute is known empty (R001);
if (the field renders EMPTY, the entry is still listed,\nand nothing is filled from a local copy?) then (yes)
  :PASS - an AD data gap is recorded, never hidden;
else (no)
  :FAIL - the portal invented a value;
  stop
endif
:TC-023 - pick a worker with no category row;
if (the entry is listed with the category blank?) then (yes)
  :PASS - no default value (CON-009);
else (no)
  :FAIL;
  stop
endif
:TC-024 - inspect the rendered entry for an edit form or save control;
if (NO input exists on the six AD fields and no write path exists?) then (yes)
  :PASS - read-only, no local copy (CON-002);
else (no)
  :FAIL - the portal can edit what AD owns;
  stop
endif
:TC-025 - search with no match, then with AD unreachable;
if (no-match states it plainly; unreachable states the directory\ncannot be read now with no stale result?) then (yes)
  :PASS - no cache to fall back on (CON-002);
else (no)
  :FAIL;
  stop
endif
:TC-026 - measure the directory page load in Chrome and in Edge\non the corporate network, from request to usable;
if (under 3 seconds end to end, including the clocking script?) then (yes)
  :PASS - NFR-002, R006;
else (no)
  :FAIL - the live read blew the budget;
  stop
endif
stop
@enduml
```

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-021 | A search returns fewer than the six fields, or omits the category | Integration, live AD | Session D7; search by a name, by a department, and by an office | Every matching entry carries name, job title, department, office, email, extension and worker category. Fail if any field is absent from a matching entry or a non-matching user is returned | INT-005 `search`, INT-006 `forUserIds`; the real directory across the three offices; FR-006 |
| TC-022 | An attribute AD holds empty is hidden, filled or renders the entry unusable | Integration, live AD | Data set D4 — a worker whose AD extension attribute is empty in its office | The field renders empty and the entry is still listed; nothing is filled from a local copy or a default. The observation is recorded as an AD data point for STK-004, never as a product failure | INT-005 `search`; R001; CON-002 |
| TC-023 | A worker with no category is dropped from the list or given a default | Integration | Data set D3 — no `TBL-004` row | The entry is listed with the category column blank. Fail if it is missing from results or carries a value | INT-006 `forUserIds`; CON-009 |
| TC-024 | The portal offers a way to edit what belongs to Active Directory | System | Session D7 on SCR-04 and on an entry detail | No input, no edit form and no save control exists on the six AD fields; no write path to AD exists in the code. Fail on any editable control or write call | Rendered-control absence check; the LDAP read boundary has no write operation; CON-002 |
| TC-025 | A stale or empty answer is presented when the directory cannot serve one | System | Search with no match; then search with the LDAP path failing | No-match states plainly that no employee matches; unreachable states the directory cannot be read now and shows no entries. Fail if stale entries are shown | INT-005; UC-010 A1 and A2; CON-002 |
| TC-026 | The live LDAP read blows the 3-second page load | Acceptance, browser | Session D7 on the corporate network; data set M-JUN-scale directory; measure Chrome and Edge | Directory page displayed and usable under 3 seconds, from the browser's request including the clocking page's script. Fail at or above 3 s | `BrowserMeasurementRig`; NFR-002; R006 |

### UC-011 — Assign or clear worker category (TC-027 – TC-031)

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-027 | The category link stores more than two columns, or the write is unaudited | Integration, PostgreSQL 18 | Session D6; D3 with no category; HR assigns `Contractor` | `TBL-004` holds exactly `(ad_user_id, category) = (D3, Contractor)`; one `TBL-002` row with who and when; the directory card and the CSV WorkerCategory show `Contractor`. Fail if any other column is written or the audit row is missing | INT-006 `assign`; read `TBL-004` column list and the audit row; CON-016, NFR-001 |
| TC-028 | Clearing a category substitutes a default value | Integration | Session D6; HR clears D3's category | The link row is deleted; the directory shows blank; the CSV shows blank; no default value appears anywhere. Fail if a value is substituted | INT-006 `clear`; `SELECT count(*) FROM worker_category_link WHERE ad_user_id = D3` = 0; CON-009 |
| TC-029 | A fifth category is accepted | Integration | Session D6; HR submits `Seasonal` | Refused; the link unchanged; no audit row. Fail if accepted | `ck_worker_category`; INT-006 `assign`; CON-001 |
| TC-030 | The category changes without its audit row | Integration | Audit write forced to fail; retry the assign | Rolled back: the link unchanged and no audit row. Fail if the link changed | Row count on `TBL-004` before and after; R005 |
| TC-031 | An employee changes a category, or the portal writes to Active Directory | System | Session D7 for the refusal; then session D6 performs an assign and Active Directory is inspected | The employee is offered no category action and the write is refused; after the HR assign, Active Directory is unmodified — the boundary has no write operation. Fail on either | Rendered-control absence check; entry-point refusal; CON-011, CON-002 |

### UC-006, UC-007, UC-008 — the news write lifecycle (TC-032 – TC-036)

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-032 | A publication is unsaved, unaudited, or appears out of order | Integration | Session D6; publish title, body, date, category `HR` | `TBL-003` row with `state = Published`, author and `published_at_utc`; one `TBL-002` row (Publish, author, timestamp); the item appears first in the newest-first feed. Fail if the audit row is missing or the order is wrong | INT-004 `publish`; INT-003 `list`; `ix_news_feed`; FR-011, NFR-001 |
| TC-033 | An incomplete item or a category outside the four is published | Integration | Session D6; submit with an empty body, and separately with category `Finance` | Both refused; no `TBL-003` row and no `TBL-002` row written. Fail if either lands | `ck_news_body`, `ck_news_category`; FR-011; UC-006 A1, EX3 |
| TC-034 | An edit forces a republish, or an unpublished item is editable | Integration | Session D6; correct the title of a published item; then attempt an edit on an `Unpublished` item | The item stays `Published` in the same row with one audit row (Edit, who, when); the edit of an unpublished item is refused and writes no audit row. Fail if the state changes or an unpublished item is edited | INT-004 `edit`; row state read; Implementation Model#F5; FR-003 |
| TC-035 | Unpublishing deletes the record | Integration | Session D6; HR unpublishes a published item | `state = Unpublished`, the row still exists, the item is absent from the employee feed, one audit row (Unpublish). Fail if the row is gone or a delete statement exists in the store | Row presence; INT-003 `list`; absence of any delete path; CON-012, FR-001 |
| TC-036 | A news write lands without its audit row, or a non-HR publishes | Integration and System | Audit write forced to fail on publish and on unpublish; then a non-HR session attempts a publish | Both writes rolled back with no row and no audit row; the non-HR publish is not offered and is refused. Fail if either lands | Row counts; entry-point refusal; R005, CON-011 |

### UC-009 — Feature or unfeature news (TC-037 – TC-041)

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-037 | Featuring an item leaves no banner, or is unaudited | Integration | Session D6; a published item; HR sets the featured flag | `is_featured = true` on that row only; one `TBL-002` row (Feature, who, when); SCR-03 renders the banner with that item. Fail if the banner is absent or the audit row is missing | INT-004 `setFeatured`; INT-003 `featured`; NFR-001 |
| TC-038 | Two items are featured at once through the editorial path | Integration | Item A featured; HR sets the flag on item B | Exactly one row with `is_featured = true` — B; A carries false; one audit row. Fail if two rows are featured | `ux_news_featured`; `SELECT count(*) FROM news_item WHERE is_featured` = 1; CON-013 |
| TC-039 | Clearing the flag leaves a stale banner | Integration | HR clears the flag on the featured item | Zero featured rows; SCR-03 renders no banner. Fail if any banner appears | Count = 0; INT-003 `featured` returns nothing; CON-013 |
| TC-040 | Two HR members feature different items at the same instant | Integration, concurrency | Two concurrent transactions each set the flag on a different item | Exactly one featured row after both commit; the partial unique index preserves the invariant. Fail if two rows are featured | `Task.WhenAll`; count = 1; CON-013 EX4 |
| TC-041 | An unpublished item is featured, or a rule promotes one by itself | Integration, injected clock | HR attempts to feature an `Unpublished` item; then observe the feed across advanced injected clock values with no HR action | The flag is refused; and with no HR action no row becomes featured — no most-recent, no most-read, no date-based promotion. Fail if a flag is set or a row self-features | `ck_news_featured_published`; repeated reads under `FixedClock`; FR-010, CON-013 |

### UC-003 A4 and UC-002 A4 — the second entry point on the SCR-02 clocking-history card (TC-056, TC-057)

The `[Export CSV (HR)]` control in the header of the SCR-02 clocking-history card is a second way into the same FR-005 export: one calendar month, all employees, the same eight columns, over the month the card names. The card's own table is unchanged — own clockings, current month only (FR-004). Both directions fail differently and both are tested: the control can serve the wrong report, and the control can appear where it must not.

```plantuml
@startuml
title Adversarial test workflow - the SCR-02 clocking-history card header control, the second entry point to the export (TC-056, TC-057)

|Test harness|
start
:seed clockings for two employees inside M-JUN with an injected clock;
:open a session as an HR group member (data set D6);

|Clocking history card|
:TC-057 - open SCR-02 as the HR member, then as a non-HR employee (D7);
if (the [Export CSV (HR)] control renders for D6 only, and the\ncard's table stays the session employee's own rows of the\ncurrent month?) then (yes)
  :PASS - CON-011 at the screen; FR-004 unchanged;
else (no)
  :FAIL - an employee holds an HR control, or the table widened;
  stop
endif
:TC-056 - press [Export CSV (HR)] in the card header;
if (the CSV carries the eight FR-005 columns in order, over the month\nthe card names, for ALL employees?) then (yes)
  :PASS - the same contract as the SCR-06 export;
else (no)
  :FAIL - own rows only, another month, or another column set;
  stop
endif
:TC-056 - compare with the CSV the SCR-06 export produces for the same month;
if (the two files carry the same rows and the same cells?) then (yes)
  :PASS - one export, two entry points, one contract;
else (no)
  :FAIL - the two entry points serve different reports;
  stop
endif
stop
@enduml
```

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-056 | The export entered from the clocking-history card serves a different report than the SCR-06 export — the session employee's own rows, another month than the card names, or another column set | Contract, injected clock | Session D6 (HR) on SCR-02 over M-JUN; two employees hold clockings in that month; press `[Export CSV (HR)]` in the card header; then produce the same month's export from SCR-06 | The file carries the eight FR-005 columns in the declared order, covers the whole month the card names, and carries a row for every employee who clocked in it — byte for byte the same rows and cells the SCR-06 export produces for that month. Fail if it carries only the session employee's rows, another month, or another column set | Both entry points called in the same fixture; compare the two CSV bodies; INT-002 `exportCsv`; UC-003 A4; FR-005 |
| TC-057 | The `[Export CSV (HR)]` control renders for an employee outside the HR AD group, or the card's own table widens to other employees' rows on the HR path | System | Session D6 (HR) and session D7 (not HR) on SCR-02; two employees hold clockings in the current month | For D7 the control is not rendered and no export is reachable from that screen; for D6 the control renders and the table beneath it still shows the session employee's own rows of the current month only. Fail if the control renders for D7, or the table shows another employee's row | Rendered-control absence check per session; INT-001 `ownMonth`; UC-002 A4; CON-011, FR-004 |

### UC-005 and UC-002 — the read-only views (TC-042 – TC-047)

TC-057 — the SCR-02 card's HR-only export control and the own-clockings table beneath it — is in the block above, with the other A4 entry-point case.

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-042 | An unpublished item appears, or the list order is wrong | System | Session D5; feed seeded with published items of mixed dates and one unpublished item | Only published items are listed, newest first by news date, with title, date, category and body. Fail if the unpublished item appears or the order is not newest first | INT-003 `list`; rendered list on SCR-03; FR-008 |
| TC-043 | A bad filter silently returns everything, or the filter is wrong | System | Apply each of `General`, `HR`, `IT`, `Events`; then apply an unparseable value; then a category with no published item | Each filter narrows to that category, still newest first; an unparseable value is refused consistently with the directory filter; an empty result states that no news matches. Fail if a bad value returns the whole feed | Entry-point response for the filter; Implementation Model#F6; FR-008, UC-005 A2 |
| TC-044 | Employees can comment, or a banner renders with nothing featured | System | Session D7 on SCR-03 and on an item; no item featured | No comment box, no reaction control and no archive screen; with no featured item no banner renders. Fail on any of them | Rendered-control absence check; FR-008, CON-013 |
| TC-045 | Another employee's clockings are shown | System | Session D7; D2 has clockings in the same month | Only the session employee's rows appear; the read is keyed by the session identity and passing another id in the request changes nothing. Fail if any other employee's row appears | INT-001 `ownMonth`; request with a manipulated parameter; FR-004, CON-008 |
| TC-046 | A missing clock-out is shown as zero | System | D2 has an open day in the current month | That day shows ClockOut and HoursWorked empty (a dash in the table), not zero. Fail if `0` renders | Rendered row on SCR-02; FR-004; CON-006 |
| TC-047 | A previous month appears, or a partial month is presented as the month | System | Clockings in the previous month; then the store made unreadable | No previous-month line appears; when the store cannot be read the view states that history cannot be read now and shows no lines. Fail if a previous month renders or a partial month is shown as the month | INT-001 `ownMonth`; rendered view under both conditions; UC-002 A1, EX1 |

### Cross-cutting — session, authorization, performance, audit, store, availability, usability (TC-048 – TC-055)

| TC | Failure scenario it targets | Level | Preconditions and input data | Expected outcome and pass/fail criterion | Automation and observable interface point |
|---|---|---|---|---|---|
| TC-048 | An unauthenticated or expired request is served | System, real Keycloak client | No session; then an expired session; against every route | The request is rejected and the caller is returned to the Keycloak sign-in; nothing is read. Fail if any route answers with data | Request without a session against each route; CON-003 |
| TC-049 | An employee reaches an HR action | System | Session D7 against session D6, across all six HR actions and the sidebar | Every HR action is offered only to the HR group and refused at the entry point otherwise; no permission screen exists. Fail if any HR action succeeds from D7 | Enumerate the reachable surface per session; direct calls; CON-011 |
| TC-050 | The worker category is read as an access decision | System | Two employee sessions — one with category `Contractor`, one with none — compare reachable screens and allowed actions | Identical reachable surface and identical allowed actions. Fail if the category changes anything | Diff the reachable surface; CON-014 |
| TC-051 | The clocking press is slow | Acceptance, browser | Session D7 on the corporate network; press in both states, repeated, in Chrome and in Edge | Press to confirmation under 1 second, end to end. Fail at or above 1 s. A retried press is not measured against the 1 s | `BrowserMeasurementRig`; NFR-002 |
| TC-052 | The audit trail needs a screen, or is rewritable | Integration, database read | Read the trail with a database client; attempt an UPDATE and a DELETE on `audit_record` | The trail is readable directly with SQL; no in-portal audit view screen exists and none is built; `TBL-002` offers no update and no delete path, and no retention purge exists. Fail on any | Direct SQL; schema and entry-point inspection; NFR-001 |
| TC-053 | The store is not PostgreSQL major 18 | Deployment check | Query the running server's version | The major version reports 18; a patch-level upgrade is not a failure. Fail on any other major | `SELECT version()`; NFR-004 |
| TC-054 | The portal is unavailable inside the declared window | Acceptance, operational | Probe at 07:00 and up to 19:00 Monday–Friday from the corporate network | Clocking, news and directory each answer. No 24/7 criterion and no uptime figure is asserted | Probe at both window edges; NFR-003, CON-007 |
| TC-055 | A forbidden control exists, or the visual layer departs from the design input | Usability, browser | Walk the six screens in Chrome and Edge, keyboard only, against docs/inputs/employee-portal-design.html | AA contrast, visible focus, targets at least 40 px, keyboard-only usable; and none of the forbidden controls exists: no edit form on the six directory fields, no self-service correction, no delete/archive/restore, no draft state, no permission screen, no audit screen, no second banner and no automatic feature rule. Fail on any | Manual and scripted walk; rendered-control enumeration; CON-015, CON-002, CON-011, CON-012, CON-013 |

### Adversarial test ideas — risk-ranked enumeration

Every idea below is stated as the failure it exposes. Order is the risk rank: exposure on the Risk List scale (probability × impact, 1–5 each), highest first; at equal exposure the tie-break is the architectural stage sequence of the Iteration Plan and the Software Architecture Document Use-Case View (R003 → R006, R001 → R004 → R005), then the use-case number. The ideas of a registered risk carry that risk's exposure unchanged (R003 15, R005 10, R004 9, R006 9, R001 9, R009 9). R008, which the Risk List scores at P5 × I4 = 20, High, carries no enumerated idea: it is a schedule risk no test confronts, as Test Scope records under "What no test confronts".

An idea a registered `TC-NNN` already carries is mapped to that case and nothing is minted. An idea no registered case carries stands as a coverage gap and is listed in Coverage Gaps under the same rank. The enumeration holds 69 ideas: 60 carried from the Elaboration 1 enumeration, five raised by the evidence the rework produced (ranks 1, 4, 5 and 10 — Implementation Model#F8, #F9, #F10) and four raised by the evidence the increment of this iteration produced (rank 11 — Issue #21 and R009; ranks 40, 41 and 69 — Implementation Model#F13, #F12 and #F11). Ranks 1, 4 and 5 are carried by TC-058, TC-059 and TC-060.

```plantuml
@startuml
title Test idea enumeration - from a use-case scenario to a risk-ranked idea bound to a registered TC-NNN or held as a gap

|Use-Case Model|
start
:for each UC-NNN of the eleven: take the main flow,\nthen every alternative path A-n, then every exception path EX-n;
note right
  The scenario is the source of the idea: a path that
  can return the wrong value is an idea, a path that
  cannot is not enumerated.
end note

|Supplementary Specification|
:for each NFR-NNN and each CON-NNN: take the constraint\nand the quality dimension it bears on -\nFunctionality, Reliability, Performance, Usability;

|Test Analyst|
:for every scenario ask one question -\nwhat would make this claim false?;
:state the idea as the failure it exposes,\nin one line, against the stakeholder who would feel it;

:assign the quality dimension and the risk exposure\nP3 x I5 = 15 through P1 x I1 = 1 - the Risk List scale;
if (a registered TC-NNN already tests that UC-NNN or NFR-NNN?) then (yes)
  :map the idea onto the TC-NNN, and note the branch\nof the scenario the case reaches;
else (no)
  :no TC-NNN carries the idea - it is a coverage gap,
  held for the Test Designer to turn into a TC-NNN;
endif
:rank the enumeration by exposure, highest first;
if (a gap carries exposure 9 or more?) then (yes)
  :the gap is named in Coverage Gaps with the UC-NNN or\nNFR-NNN it targets and its rank - never dropped;
else (no)
  :the gap is recorded at its rank, no lower than the\nlowest registered case over the same area;
endif
:re-enumerate next iteration against the increment\nthat iteration produces - the Ideas section grows;
stop

legend right
The enumeration is held in the Test Case, not in a list of its own.
An idea a registered case already carries is not duplicated:
it is mapped.
endlegend
@enduml
```

| Rank | Idea — the failure it exposes | Targets | Quality dimension | Exposure | Covered by |
|---|---|---|---|---|---|
| 1 | The clocking card mints a fresh press key on every request, so a retried press is recorded as a second row — the key exists in the store and in the API and never reaches the employee's screen | UC-001 A1, R003, CON-006, CON-010 | Reliability | 15 | TC-058 |
| 2 | A press replayed with the same pressId records a second row, and the replay's arrival time is stored in place of the first accepted time | UC-001 A1, CON-006, CON-010, CON-004, R003 | Reliability | 15 | TC-001, TC-004 |
| 3 | Two requests carrying the same pressId are in flight and both insert a row | UC-001 A1, R003 | Reliability | 15 | TC-002 |
| 4 | The browser-held retry the declared scope includes is not built: a press whose response is lost is never re-presented and the day is left with no clocking | UC-001 A1, FR-007, R003 | Reliability | 12 | TC-059 |
| 5 | The HR correction panel is keyed by a free-typed AD user id and shows no recorded-as-it-stands values, so HR corrects the wrong employee's day or audits a previous value that never was | UC-004, FR-009, CON-010, NFR-001 | Functionality | 12 | TC-060 |
| 6 | A clocking correction lands without its audit row | UC-004 EX2, NFR-001, R005 | Reliability | 10 | TC-010 |
| 7 | A correction overwrites the original clocking row instead of appending | UC-004, CON-010 | Reliability | 10 | TC-007 |
| 8 | Two HR members correct the same day at the same moment and one appended record, or its audit row, is lost | UC-004 A4, CON-010, NFR-001 | Reliability | 10 | Coverage Gaps, rank 8 |
| 9 | A clocking correction's audit row lacks who, when, the previous value or the free-text reason | UC-004, NFR-001 | Functionality | 10 | TC-011 |
| 10 | A store-backed measure reports Skipped and the CI run is recorded green, so a regression in the press key, the audit rollback or the export contract passes the gate unnoticed | NFR-004, R009, R003, R005, R004 | Reliability | 9 | Coverage Gaps, rank 10 |
| 11 | The integration classes share one PostgreSQL 18 database and truncate each other's rows, so a store-backed measure fails in its own harness — or reads green by luck — and the run states nothing about the invariant | NFR-004, R009, CON-006, CON-010, CON-013 | Reliability | 9 | Coverage Gaps, rank 11 |
| 12 | The CSV column contract is reordered, renamed or extended | UC-003, FR-005, R004 | Functionality | 9 | TC-013 |
| 13 | The export month is bounded in UTC rather than Europe/Madrid, including across the offset change | UC-003, CON-004, R004 | Functionality | 9 | TC-014 |
| 14 | A missing clock-out exports `0` or `0.00` instead of empty, or the row is dropped | UC-003, FR-005, CON-006 | Functionality | 9 | TC-015 |
| 15 | HoursWorked is computed from the minute-rounded display values instead of the recorded instants | UC-003, FR-005 | Functionality | 9 | TC-016 |
| 16 | The export entered from the SCR-02 clocking-history card header serves a different report than the SCR-06 export — the session employee's own rows, another month than the card names, or another column set | UC-003 A4, FR-005, R004 | Functionality | 9 | TC-056 |
| 17 | The directory page load is at or above 3 seconds end to end on the corporate network | UC-010, NFR-002, R006 | Performance | 9 | TC-026 |
| 18 | An attribute Active Directory holds empty is hidden, filled from a local copy, or renders the entry unusable | UC-010, R001, CON-002 | Functionality | 9 | TC-022 |
| 19 | A search returns fewer than the six AD fields, or omits the worker category | UC-010, FR-006 | Functionality | 9 | TC-021 |
| 20 | The portal offers a way to edit what Active Directory owns | UC-010, CON-002 | Usability | 9 | TC-024 |
| 21 | A worker with no category is dropped from the directory list or given a default value | UC-010 A3, CON-009 | Functionality | 9 | TC-023 |
| 22 | The export is produced with invented or partial names when Active Directory cannot be read | UC-003 A3, CON-002 | Reliability | 9 | TC-019 |
| 23 | Featuring one item leaves two items featured, including two concurrent feature requests | UC-009, CON-013 | Reliability | 9 | TC-038, TC-040 |
| 24 | Unpublishing the featured item leaves the banner rendering, or promotes another item into the banner | UC-008 A1, CON-013 | Functionality | 9 | Coverage Gaps, rank 24 |
| 25 | An audit row is written for an employee field — the read-only side of the AD boundary | NFR-001, CON-002 | Functionality | 9 | Coverage Gaps, rank 25 |
| 26 | A page other than the directory — home, clocking history, news — is at or above 3 seconds | NFR-002 | Performance | 9 | Coverage Gaps, rank 26 |
| 27 | Two HR members publish with the featured flag at the same moment and both items end up featured | UC-006 EX4, CON-013 | Reliability | 9 | Coverage Gaps, rank 27 |
| 28 | An item is unpublished while another HR member features it: the item ends unpublished and featured | UC-008 EX4, CON-013 | Reliability | 8 | Coverage Gaps, rank 28 |
| 29 | A day holding more than one pair is silently dropped from the employee's own history instead of shown as recorded | UC-002 EX3 | Functionality | 7 | Coverage Gaps, rank 29 |
| 30 | The store is unavailable during a correction: the attempt is silent, or the day changes | UC-004 EX3 | Reliability | 7 | Coverage Gaps, rank 30 |
| 31 | The news cannot be read and a list is served from a client cache | UC-005 EX2 | Reliability | 7 | Coverage Gaps, rank 31 |
| 32 | An employee reaches an HR action or exports the monthly report | CON-011, FR-005 | Functionality | 7 | TC-049, TC-012, TC-020, TC-031, TC-036, TC-057 |
| 33 | The item is unpublished between the open and the save and the save overwrites it | UC-007 EX3, CON-012 | Functionality | 6 | Coverage Gaps, rank 33 |
| 34 | The AD user id could not be resolved for the entry and the category is still written | UC-011 EX2, CON-016 | Functionality | 6 | Coverage Gaps, rank 34 |
| 35 | The main screen offers a clocking button when a pair is already complete for the day | UC-001 A2, CON-006 | Usability | 6 | Coverage Gaps, rank 35 |
| 36 | The featured item is unpublished between the list and the banner and the banner still renders it | UC-005 EX3 | Functionality | 6 | Coverage Gaps, rank 36 |
| 37 | An unauthenticated or expired request is served with data | CON-003 | Reliability | 6 | TC-048 |
| 38 | A press that never reached the portal is shown as confirmed | UC-001 A1 | Reliability | 6 | TC-006 |
| 39 | A press on a day whose pair is already complete is accepted | UC-001 A2, CON-006 | Functionality | 6 | TC-003 |
| 40 | A platform fault inside an audited write — no open transaction, a required column null, a record neither appended nor found — is answered 400 Bad Request, so a server defect reads as a client error and the 500 disappears from the estate's logs | UC-004, NFR-001, R005 | Reliability | 6 | Coverage Gaps, rank 40 |
| 41 | The composition root is never built by a test: a missing or mis-scoped registration, or either fail-fast configuration section absent, surfaces only at deployment and the portal does not start | CON-005, NFR-003 | Reliability | 6 | Coverage Gaps, rank 41 |
| 42 | Two HR members set a category for the same worker at the same moment and the trail holds one change | UC-011 EX4, NFR-001 | Reliability | 5 | Coverage Gaps, rank 42 |
| 43 | The worker category is read as an access decision | CON-014 | Functionality | 5 | TC-050 |
| 44 | Clearing a category substitutes a default value | UC-011 A1, CON-009 | Functionality | 5 | TC-028 |
| 45 | A fifth worker category is accepted | UC-011 A2, CON-001 | Functionality | 5 | TC-029 |
| 46 | The category link stores more than the AD user id and the category | UC-011, CON-016 | Functionality | 5 | TC-027 |
| 47 | The original clocking row is updated in place or deleted, or a delete path exists for a news item | CON-010, CON-012 | Reliability | 5 | TC-007, TC-011, TC-035 |
| 48 | The product does not run as a .NET application on the internal Windows Server estate | CON-005 | Functionality | 4 | Coverage Gaps, rank 48 |
| 49 | The portal answers a request from outside the internal corporate network | CON-007 | Reliability | 4 | Coverage Gaps, rank 49 |
| 50 | The store is not PostgreSQL major 18 | NFR-004 | Functionality | 4 | TC-053 |
| 51 | The portal is unavailable inside the declared Monday–Friday 07:00–19:00 window | NFR-003 | Reliability | 4 | TC-054 |
| 52 | A correction with a blank reason is accepted | UC-004 A1, FR-009 | Functionality | 4 | TC-008 |
| 53 | A clock-out falling on the following calendar date, or a second pair for one day, is accepted | UC-004 A2, CON-006 | Functionality | 4 | TC-009 |
| 54 | A pair still open at midnight is exported as a closed day | UC-001 A3, CON-006 | Functionality | 4 | TC-005 |
| 55 | A publication is unaudited, or an incomplete item or a category outside the four is published | UC-006, FR-011, NFR-001 | Functionality | 4 | TC-032, TC-033 |
| 56 | An edit of an unpublished item is accepted, or an edit forces a republish | UC-007, FR-003 | Functionality | 4 | TC-034 |
| 57 | Unpublishing deletes the record | UC-008, CON-012 | Reliability | 4 | TC-035 |
| 58 | Clearing the feature flag leaves a stale banner, or an item becomes featured by itself | UC-009, CON-013, FR-010 | Functionality | 4 | TC-039, TC-041 |
| 59 | An unpublished item appears in the feed, or the list is not newest first | UC-005, UC-005 A3, FR-008 | Functionality | 4 | TC-042 |
| 60 | A bad category filter silently returns the whole feed | UC-005, FR-008 | Functionality | 4 | TC-043 |
| 61 | A comment or reaction control exists, or a banner renders with nothing featured | UC-005, FR-008, CON-013 | Usability | 4 | TC-044 |
| 62 | Another employee's clockings are shown, or a previous month appears in the history | UC-002, FR-004, CON-008 | Functionality | 4 | TC-045, TC-047, TC-057 |
| 63 | A missing clock-out in the employee's own view shows zero instead of empty | UC-002, FR-004, CON-006 | Functionality | 4 | TC-046 |
| 64 | The audit trail is rewritable, or an in-portal audit view screen is built | NFR-001 | Functionality | 4 | TC-052 |
| 65 | Days with no clocking produce rows, or the Corrected flag is inverted | UC-003 A1, FR-005 | Functionality | 4 | TC-017 |
| 66 | A forbidden control exists, or the visual layer departs from the mandatory design input | CON-015, design input | Usability | 4 | TC-055 |
| 67 | The press-to-confirmation response is at or above 1 second end to end | UC-001, NFR-002 | Performance | 4 | TC-051 |
| 68 | WorkerCategory is blank but not for a reason, or EmployeeId is written from a mapping table instead of the session sAMAccountName | UC-003, CON-008 | Functionality | 4 | TC-018 |
| 69 | The [Worker categories] sidebar entry opens the directory in no distinct state, so the category-management state the navigation promises never renders and HR manages categories from a screen that never presents them as its subject | UC-011, FR-002 | Usability | 4 | Coverage Gaps, rank 69 |

```plantuml
@startuml
title Test scenario sequence - TC-001 and TC-002: a press replayed with the same pressId (rank 2-3, R003, exposure 15)

participant "Test harness\nCubaCorpPortal.Tests" as H
participant "TestSessionDriver\nISessionIdentity" as S
participant "Portal entry point\nINT-001 press" as P
participant "ClockingService\nCLS-021" as C
participant "PressKey\nCLS-022" as K
participant "AuditedWrite\nINT-007" as A
database "PostgreSQL 18\nTBL-001, TBL-002" as DB

H -> S : principal = employee (data set D7)
H -> P : press 1, pressId = P, at T0
P -> S : current()
S --> P : ad_user_id, IsHr = false
P -> C : press(ad_user_id, P)
C -> K : key = (ad_user_id, work_date, P)
C -> A : inTransaction(work)
A -> DB : INSERT clocking_record, press_id = P
DB --> A : one row, clock_in_utc = T0
A -> DB : INSERT audit_record
A --> C : commit
C --> P : recorded clocking at T0
P --> H : answer carries clock_in_utc = T0

H -> P : press 2, pressId = P, at T0 + 30 s
P -> C : press(ad_user_id, P)
C -> A : inTransaction(work)
A -> DB : INSERT clocking_record ON CONFLICT (ad_user_id, work_date, press_id) DO NOTHING
DB --> A : zero rows inserted
C -> DB : SELECT by (ad_user_id, work_date, press_id)
DB --> C : the clocking stored at T0
C --> P : the stored clocking, not a new one
P --> H : answer carries clock_in_utc = T0

H -> DB : SELECT count(*) WHERE press_id = P
DB --> H : 1

note over H, DB
  TC-001 asserts exactly one row and that the second answer carries the stored clocking.
  TC-002 repeats it with two requests in flight (Task.WhenAll): one row after both commits.
  Fail if two rows exist - ux_clocking_press did not hold.
  TC-004 asserts the recorded clock_in_utc is T0 on both answers, never the arrival time
  of the replay and never a client-supplied timestamp.
end note
@enduml
```

```plantuml
@startuml
title Test scenario sequence - TC-058 and TC-059: the press key the clocking card carries into a retry (R003, exposure 15)

participant "Test harness\nBrowserMeasurementRig" as H
participant "Clocking card\nSCR-01 + clocking-press.js" as B
participant "Page handler\nIndexModel.OnPostPressAsync" as P
participant "ClockingService\nCLS-021" as C
database "PostgreSQL 18\nTBL-001, ux_clocking_press" as DB

H -> B : open the clocking card as employee data set D7
B -> B : newKey() once - held in sessionStorage with the press time
H -> P : submit the press, pressId = P - the response is lost
P -> C : press(ad_user_id, P)
C -> DB : INSERT clocking_record (ad_user_id, work_date, press_id = P)
DB --> C : one row inserted
C --> P : recorded clocking

H -> B : retry the same press inside the 5-minute window
B -> P : resubmit the SAME pressId = P from sessionStorage
P -> C : press(ad_user_id, P)
C -> DB : INSERT ... ON CONFLICT (ad_user_id, work_date, press_id) DO NOTHING
DB --> C : zero rows inserted
C -> DB : SELECT by (ad_user_id, work_date, press_id)
DB --> C : the clocking stored on the first request
C --> P : the stored clocking, not a new one
P --> H : one confirmation

H -> DB : SELECT count(*) WHERE press_id = P
DB --> H : 1

note over B, DB
  TC-058 asserts the card posts the key it generated on both submissions - the key
  reaches the employee's screen (Implementation Model#F8, closed).
  TC-059 asserts the same for a press whose response was lost: the held key is
  re-presented inside the window and lands once; past 5 minutes it is abandoned,
  nothing is recorded and nothing is claimed.
  Fail if the card mints a fresh key per request: the retry then inserts a second
  row and CON-006 and CON-010 become unattainable.
end note
@enduml
```

```plantuml
@startuml
title Test scenario sequence - rank 11: two integration classes share one PostgreSQL 18 database (R009, Issue #21)

participant "Test harness\nxunit.v3, classes in parallel" as H
participant "PostgresNewsStoreTests\nTC-038" as A
participant "PostgresClockingStoreTests\nTC-001" as B
database "PostgreSQL 18\none database, TBL-001 .. TBL-004" as DB

H -> A : start - no collection fixture, no parallelisation guard
H -> B : start at the same time
A -> DB : PrepareAsync() - TRUNCATE all four tables
A -> DB : INSERT the seeded news item
B -> DB : PrepareAsync() - TRUNCATE all four tables
DB --> B : the news item seeded by A is gone
B -> DB : INSERT the clocking row of TC-001
A -> DB : UPDATE news_item RETURNING the featured row
DB --> A : zero rows - the rows.Count guard in NewsStore.UpdateAsync fails
A --> H : FAIL

note over H, DB
  The failure is the harness, not the invariant: the run neither
  confirms nor refutes CON-013 (Issue #21).
  The store measures of R003, R005 and R004 are unreadable from a
  run in this state, so no risk is re-scored (R009).
  The measure of this idea: the classes are collection-scoped or
  serialised, and a green store run is green on the invariant and
  not on the order the classes happened to start in.
end note
@enduml
```

**Boundary values the enumeration fixes, at the limit and beyond it.** These are the ideas that only a value at the edge exposes; each is carried by the case named.

| Boundary | At the limit | Beyond the limit | Case |
|---|---|---|---|
| Press key on the product path (R003) | the clocking card generates one pressId per press and posts it unchanged on a retry | a fresh key minted per request is a failure — the retry records a second row | TC-058 |
| Clocking retry window | a press replayed at T0 + 4 min is recorded once, at T0 | a press held past 5 minutes records nothing and claims nothing | TC-004, TC-006, TC-059 |
| Midnight (CON-006) | a press at 23:58 Madrid makes an incomplete day | an advance of the clock past midnight never closes the open pair | TC-005 |
| Export month boundary (Europe/Madrid) | 00:00:30 on the first day is IN; 23:59:59 on the last day is IN | 23:59:59 the day before is OUT; 00:00:00 the first day of the next month is OUT | TC-014 |
| Missing clock-out | the row is exported with ClockOut and HoursWorked empty | a zero, `0.00` or a dash is a failure | TC-015, TC-046 |
| HoursWorked rounding | 08:00–16:15 reads `8.25` | 08:00:40–16:15:10 reads `8.24`, never the minute-rounded `8.25` | TC-016 |
| A day with no clocking | no row is produced | a row for a weekend, a holiday or a day before joining is a failure | TC-017 |
| Worker category list (CON-001) | `Intern` and `Contractor` are accepted | `Seasonal` is refused | TC-029 |
| Worker category emptiness (CON-009) | blank on every row of that worker | any substituted default is a failure | TC-018, TC-023, TC-028 |
| News category list (FR-011) | `Events` is accepted | `Finance` is refused | TC-033 |
| Free-text reason (FR-009) | one character is a reason | `""` and `"   "` are refused | TC-008 |
| Featured invariant (CON-013) | exactly one featured row | two featured rows under concurrency is a failure | TC-038, TC-040 |
| Page load (NFR-002) | under 3 s, under 1 s for the press | at or above the threshold is a failure | TC-026, TC-051 |
| PostgreSQL version (NFR-004) | major 18, any patch | any other major is a failure | TC-053 |
| Export entry point (UC-003 A4) | the SCR-02 card header control serves the month the card names, all employees | the session employee's own rows, another month, or the control shown to a non-HR session is a failure | TC-056, TC-057 |
| HR correction panel | the row HR selected, prefilled with the recorded values, previous value audited as shown | the panel opening empty, on another day, or keyed by a free-typed AD user id is a failure | TC-060 |

No idea is enumerated for BG-001, BG-002 or BG-003: adoption and HR time are outcomes of use after first release, and the declared scope gives no figure a test could hold.

## Test Data
No test data holds private personal information: the seeded directory carries the six corporate fields only (FR-006). Each integration case prepares its own data through `PostgresTestDatabase.PrepareAsync`, which applies `V001__baseline.sql` and truncates all four tables — against the one PostgreSQL 18 database the suite shares. The integration classes run in parallel with no collection fixture and no parallelisation guard, so one case truncates the rows another case seeded: the harness defect `Issue #21` records, and the reason TC-038 fails inside `NewsStore.UpdateAsync`.

### Data sets

| Data set | Composition | Used by |
|---|---|---|
| D1 — employee with a complete day | Session for one employee; one employee-recorded pair today with `clock_out_utc` set | TC-001 – TC-004, TC-045 |
| D2 — employee with an open day | Session for one employee; a clock-in today with `clock_out_utc` NULL | TC-005, TC-007, TC-015, TC-046, TC-060 |
| D3 — employee with no category | No `TBL-004` row for the worker | TC-018, TC-023, TC-027, TC-028, TC-050 |
| D4 — employee with an empty AD attribute | One of the six attributes empty in its office | TC-022 |
| D5 — employee with no clockings | No `TBL-001` rows | TC-042, TC-058, TC-059 |
| D6 — HR group member session | Session carrying HR AD group membership | TC-007 – TC-011, TC-013 – TC-020, TC-027 – TC-030, TC-032 – TC-041, TC-056, TC-057, TC-060 |
| D7 — non-HR employee session | Session with no HR group membership | TC-001 – TC-006, TC-012, TC-020, TC-024 – TC-026, TC-031, TC-044 – TC-045, TC-048 – TC-051, TC-057, TC-058, TC-059 |
| M-JUN — month fixture | A calendar month entirely inside one Europe/Madrid offset, seeded with complete days, an open day, a corrected day, a weekend with no clocking, and the date `2026-06-22` | TC-013, TC-015 – TC-018, TC-056 |
| M-DST — offset-change month | A calendar month containing the Europe/Madrid offset change, seeded at both month edges | TC-014 |
| A-FAIL — failing audit write | The audit insert forced to fail through `RecordingAuditedWrite.Fail` | TC-010, TC-030, TC-036 |
| X-5MIN — the retry window | The browser-held press at the 5-minute boundary | TC-006, TC-059 |
| M-TWO — two employees in one month | Two employees with clockings in the same current month, both visible to the HR session, only one of them the session employee in the non-HR case | TC-056, TC-057 |

### Input values and the expectation each one fixes

| Input | Expected value | Test case | Declared source |
|---|---|---|---|
| Clock-in 08:00 local, clock-out 16:15 local | `HoursWorked = 8.25` | TC-016 | FR-005 |
| Clock-in 08:00:40 local, clock-out 16:15:10 local | `HoursWorked = 8.24`, computed from the recorded instants, not from the minute-rounded 08:00–16:15 | TC-016 | FR-005 |
| Date `2026-06-22` | Written as `2026-06-22` — ISO 8601 | TC-013 | FR-005 |
| Clock-in `08:02`, clock-out `17:03` | Written `08:02` and `17:03` — 24-hour `HH:mm`, no seconds | TC-013 | FR-005 |
| 00:00:30 Madrid on the first day of the month | Inside the month — row present | TC-014 | FR-005, CON-004 |
| 23:59:59 Madrid on the last day of the month | Inside the month — row present | TC-014 | FR-005, CON-004 |
| 23:59:59 Madrid on the day before the first | Outside the month — no row | TC-014 | FR-005, CON-004 |
| 00:00:00 Madrid on the first day of the next month | Outside the month — no row | TC-014 | FR-005, CON-004 |
| A day with a clock-in and no clock-out | `ClockOut` and `HoursWorked` empty; the row still exported | TC-015 | FR-005, CON-006 |
| A calendar day with no clocking | No row at all | TC-017 | FR-005 |
| Worker with no category | `WorkerCategory` blank in the CSV and blank in the directory | TC-018, TC-023 | CON-009 |
| `Seasonal` as a worker category | Refused — the list is closed at four values | TC-029 | CON-001 |
| `Finance` as a news category | Refused — the news list is the four in use | TC-033 | FR-011 |
| Press at 23:58 Madrid with the clock advanced past midnight | Day incomplete; `clock_out_utc` NULL; empty cells on export | TC-005 | CON-006 |
| A press replayed with the same `pressId` | One row; `clock_in_utc` unchanged | TC-001, TC-002, TC-004 | R003, UC-001 A1 |
| The clocking card pressed once, its response lost, then submitted again inside 5 minutes | The same `pressId` on both submissions; one row for `(ad_user_id, work_date, press_id)`; one confirmation | TC-058 | FR-007, R003, CON-006, CON-010 |
| A press with the request path failing, restored inside 5 minutes; and the same held past 5 minutes | Inside: the held press is re-presented with the same key and one row lands. Past: the key is abandoned, nothing recorded, nothing claimed | TC-059 | FR-007, UC-001 A1, R003 |
| HR selects a day row on SCR-06 and presses `[Correct day]` | The panel opens on that day prefilled with the recorded values, no free-typed AD user id; after submit the audit row's `previous_value` equals the value the panel showed | TC-060 | FR-009, CON-010, NFR-001 |
| A correction with reason `""` or `"   "` | Refused; nothing written | TC-008 | FR-009 |
| A clock-out falling on the following calendar date | Refused; CON-006 bounds a pair to one date | TC-009 | CON-006 |
| `EmployeeId` for a session whose `sAMAccountName` is known | Written exactly as the session claim, no mapping | TC-018 | CON-008 |
| An HR session on SCR-02 over a month with two employees' clockings, `[Export CSV (HR)]` in the card header pressed | The CSV carries every employee who clocked in that month, not the session employee's own rows, and matches the SCR-06 export for the same month cell for cell | TC-056 | FR-005, UC-003 A4 |
| A non-HR session on SCR-02 | The `[Export CSV (HR)]` control is not rendered; the table shows only the session employee's own rows of the current month | TC-057 | CON-011, FR-004, UC-002 A4 |
| An HR session on SCR-02 | The control renders; the table beneath it still shows the session employee's own rows of the current month only | TC-057 | CON-011, FR-004 |

### Where the data must come from a real system

| Data | Source | Test cases | Why a fixture will not do |
|---|---|---|---|
| The store, with the declared indexes | A real PostgreSQL 18 with `V001__baseline.sql` applied | every integration case | CON-006, CON-010, CON-013 and the press key are held by indexes; an in-memory store cannot be violated at the same place a race violates it |
| The six directory fields and their real gaps | The live read-only LDAP path to the three offices | TC-021, TC-022, TC-025 | R001 is a question about what Active Directory holds, not about the portal; a fixture would answer the wrong question |
| The authenticated session | The registered Keycloak OIDC client, credentials with the development team | TC-048, TC-049, TC-057 | The two authorization levels are read from AD group membership at sign-in (CON-011); a stubbed session proves nothing about that read, and the control's visibility to HR is one of its consequences |
| The end-to-end timings and the browser-held press key | Chrome and Edge on the corporate network | TC-026, TC-051, TC-055, TC-058, TC-059 | NFR-002 is measured as the employee experiences it, including the clocking page's script; the press key of R003 lives in the browser the employee presses (UC-001 A1) |

## Traceability

| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| TC-001 | UC-001 | Tests | — |
| TC-002 | UC-001 | Tests | — |
| TC-003 | UC-001 | Tests | — |
| TC-004 | UC-001 | Tests | — |
| TC-005 | UC-001 | Tests | — |
| TC-006 | UC-001 | Tests | — |
| TC-007 | UC-004 | Tests | — |
| TC-008 | UC-004 | Tests | — |
| TC-009 | UC-004 | Tests | — |
| TC-010 | UC-004, NFR-001 | Tests | — |
| TC-011 | UC-004, NFR-001 | Tests | — |
| TC-012 | UC-004 | Tests | — |
| TC-013 | UC-003 | Tests | — |
| TC-014 | UC-003 | Tests | — |
| TC-015 | UC-003 | Tests | — |
| TC-016 | UC-003 | Tests | — |
| TC-017 | UC-003 | Tests | — |
| TC-018 | UC-003 | Tests | — |
| TC-019 | UC-003 | Tests | — |
| TC-020 | UC-003 | Tests | — |
| TC-021 | UC-010 | Tests | — |
| TC-022 | UC-010 | Tests | — |
| TC-023 | UC-010 | Tests | — |
| TC-024 | UC-010 | Tests | — |
| TC-025 | UC-010 | Tests | — |
| TC-026 | UC-010, NFR-002 | Tests | — |
| TC-027 | UC-011 | Tests | — |
| TC-028 | UC-011 | Tests | — |
| TC-029 | UC-011 | Tests | — |
| TC-030 | UC-011, NFR-001 | Tests | — |
| TC-031 | UC-011 | Tests | — |
| TC-032 | UC-006, NFR-001 | Tests | — |
| TC-033 | UC-006 | Tests | — |
| TC-034 | UC-007, NFR-001 | Tests | — |
| TC-035 | UC-008, NFR-001 | Tests | — |
| TC-036 | UC-008 | Tests | — |
| TC-037 | UC-009, NFR-001 | Tests | — |
| TC-038 | UC-009 | Tests | — |
| TC-039 | UC-009 | Tests | — |
| TC-040 | UC-009 | Tests | — |
| TC-041 | UC-009 | Tests | — |
| TC-042 | UC-005 | Tests | — |
| TC-043 | UC-005 | Tests | — |
| TC-044 | UC-005 | Tests | — |
| TC-045 | UC-002 | Tests | — |
| TC-046 | UC-002 | Tests | — |
| TC-047 | UC-002 | Tests | — |
| TC-048 | CON-003 | Tests | — |
| TC-049 | CON-011 | Tests | — |
| TC-050 | CON-014 | Tests | — |
| TC-051 | NFR-002 | Tests | — |
| TC-052 | NFR-001 | Tests | — |
| TC-053 | NFR-004 | Tests | — |
| TC-054 | NFR-003 | Tests | — |
| TC-055 | CON-015 | Tests | — |
| TC-056 | UC-003 | Tests | — |
| TC-057 | UC-002, CON-011 | Tests | — |
| TC-058 | UC-001 | Tests | — |
| TC-059 | UC-001 | Tests | — |
| TC-060 | UC-004, NFR-001 | Tests | — |

