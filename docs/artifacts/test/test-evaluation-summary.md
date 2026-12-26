## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved
## Test Scope
The Development Case records the Test Plan trigger as not fired (no formal delivery, no regulatory audit, no contractual test reporting; NFR-001 states no external compliance regime applies). Per-iteration testing scope is therefore carried here, in the Evaluation Mission. The Iteration Plan sets the per-iteration test scope of Elaboration 1 and is the owner of the schedule; this section states the mission that scope serves and what would close it.

### Evaluation Mission — Inception iteration 1

| Element of the mission | Statement |
|---|---|
| Purpose | Establish whether every declared requirement of the Cuba Corp Portal can be tested, with what evidence, and on which declared constraint and element it turns — before any code exists, so the LCO milestone can judge the test effort's viability and Elaboration 1 opens with its risk-confronting tests already named. |
| Focus | The five registered risks a test can confront — R003, R005, R004, R001, R006; the four NFR thresholds of NFR-001 – NFR-004; and the test infrastructure the first test is pushed into. |
| Acceptable outcome | Every declared requirement (FR-001 – FR-011, NFR-001 – NFR-004) carries a testability verdict with the evidence that would close it and the architecture element it exercises; every risk a test can confront is bound to a named test and to the element under test; the infrastructure each test needs is named with the constraint it carries. No test executes in Inception, so no pass rate and no defect count is claimed. |
| Scope in | Testability assessment of the declared requirements; the risk-to-test binding; the test infrastructure and the resources it needs; the route from a failing test to a change request; mandatory regression per iteration. |
| Scope out | Any test execution; detailed acceptance thresholds (Elaboration); an in-portal audit view screen (excluded by NFR-001); the adoption measure of BG-001 and BG-003 (measured after first release, confronted by no test); the human gate queue time of R007 (measured in the Iteration Assessment). |
| Monitoring | The SCM issue tracker is the only source of defect data for this artifact; the CI pipeline is the quality signal; the mission is re-stated at the open of every iteration against the increment that iteration produces. |

```plantuml
@startuml
title Initial test workflow - the Evaluation Mission per phase, and what closes it

start
partition "Inception 1 - Evaluation Mission, no execution" {
  :define the Evaluation Mission: objectives, scope, resources, monitoring;
  :state, per declared requirement, whether it can be tested
  and the evidence that closes it;
  :confirm the test infrastructure the first test is pushed into
  - .github/workflows/ci.yml job Test, xunit.v3 MTP executables under tests/;
  if (every declared requirement carries a verdict?) then (yes)
    :mission met - the milestone review reads it;
  else (no)
    :the gap is recorded and the milestone review reads it;
  endif
}
partition "Elaboration 1 - architecture test execution, R003 first" {
  :R003 - a replayed press with the same pressId records one row (UC-001 A1);
  :R005 - each of the five audited writes carries its audit row;
  :R004 - FR-005 contract: column order, Europe/Madrid boundary, empty-not-zero, Corrected;
  :R001 - the live LDAP read against the three offices;
  :R006 - the directory page load measured end to end against 3 s;
}
partition "Elaboration - use-case test cases" {
  :test cases derived from the detailed use cases and the constraint each carries;
  :the regression set is every test the suite holds, re-run each iteration;
}
partition "Construction 1 - 2 - use-case driven coverage" {
  :every UC-001 - UC-011 has at least one test that passes;
  :regression re-run on every merge into the integration line;
  :NFR-002 measured end to end - page load under 3 s, clocking under 1 s;
}
partition "Transition 1 - release acceptance" {
  :NFR-003 availability window and NFR-001 audit trail verified on the estate Infrastructure operates;
  :no declared scope cut or deferred by a test result;
}
:exit criterion of every iteration: its Evaluation Mission is met
- not a 100 % pass rate and not zero defects;
:failing test or CI signal routes to the change-request issue lifecycle;
stop
@enduml
```

### Evaluation Mission — Elaboration iteration 1

| Element of the mission | Statement |
|---|---|
| Purpose | Measure the five risks the candidate architecture confronts by design — R003, R005, R004, R006, R001 — against the executable architecture, so that the LCA milestone can decide whether the architecture baseline is proven rather than merely stated. |
| Focus | The five mechanism measures of the architecture milestone: a replayed press records one row (R003), each audited write carries its audit row and an audit row that cannot be written rolls the write back (R005), the FR-005 export contract and the Europe/Madrid month boundary (R004), the directory page load measured end to end against NFR-002 (R006), and the live LDAP read across the three offices (R001). |
| Acceptable outcome | Each of the five measures is executed against the executable architecture and its observed result is recorded, or the measure is recorded as not taken with the element the product does not reach and the stage that takes it in Elaboration 2. A risk is retired only where its measure holds. No pass rate, no coverage percentage and no zero-defect criterion is part of the acceptable outcome: the declared scope gives none. |
| Scope in | Test execution against the mechanisms the Design Model fixes (D2, D3, D4, D5, D8); the acceptance threshold of each measure; the test resources each measure needs; the regression set; the route from a failed measure to a change request. |
| Scope out | Any measure of BG-001 and BG-003 (adoption, measured after first release and confronted by no test); the queue time of R007 (measured in the Iteration Assessment); an in-portal audit view screen (excluded by NFR-001); a test of any control the declared constraints forbid to exist. |
| Monitoring | The SCM issue tracker is the only source of defect data for this artifact; the CI build of this project is the quality signal; the mission is re-stated at the open of every iteration against the increment that iteration produces. |

### Test types and the acceptance threshold each measure must meet

Each threshold is copied from the declared requirement it tests; none is invented here. Where the declared scope states no figure, the entry says so.

| Measure | Test type | Acceptance threshold | Declared source |
|---|---|---|---|
| R003 — the replayed press | Integration against a real PostgreSQL 18, two requests carrying the same `pressId` | One `ClockingRecord` row exists for the (adUserId, workDate, pressId) key, not two; a press on a complete day is refused | FR-007, CON-006, CON-010, UC-001 A1 |
| R005 — the audited write | Integration against PostgreSQL 18, one case per audited operation of NFR-001, plus a case where the audit row cannot be written | Exactly one audit row exists per audited write; the clocking correction row carries who, when, the previous value and a free-text reason, and no other audit row carries a previous value; a failed audit row leaves the audited record unchanged | NFR-001, CON-010, FR-009 |
| R004 — the export contract | Contract test on the exact CSV text | The eight columns in the FR-005 order; the month bounded 00:00 first day to 23:59:59 last day, Europe/Madrid; ClockOut and HoursWorked empty — never zero — for a missing clock-out; HoursWorked from the recorded times, two decimals; Corrected Y where HR touched the day; no row for a day with no clocking; EmployeeId as sAMAccountName from the session | FR-005, CON-004, CON-008, CON-009 |
| R006 — the directory page load | End-to-end measurement in Chrome or Edge on the corporate network | The page displayed and usable under 3 seconds, from the browser's request, including the clocking page's script; a clock in/out answer under 1 second. Server response time is the engineering target, not the check | NFR-002, CON-015 |
| R001 — the live directory read | Live read-only LDAP read across the three offices | The attributes AD actually holds are recorded per office; an attribute AD holds empty is shown empty, never filled from a local copy and never hidden | FR-006, CON-002, CON-014 |

### Test configurations the mission requires

No separate test environment is declared. Each configuration below is the one the architecture places the element in (SAD Deployment View); none is invented.

| Configuration | What it is | Confines the measure to | Constraint |
|---|---|---|---|
| PostgreSQL 18, major pinned | A PostgreSQL 18 instance the tests can reach | The three invariants held by the store (CON-006, CON-010, CON-013) and the press key (R003) | NFR-004. No in-memory substitute holds a store-level invariant |
| Keycloak OIDC client, already registered | The registered client whose credentials the development team holds | The two authorization levels (CON-011) and the session identity (CON-008) | CON-003. Login is testable from day one; no request to Infrastructure |
| Read-only Active Directory path | LDAP read to the three offices | R001 and R006, which are confronted only against the real directory | CON-002. No write-back, no local copy |
| Corporate browser on the corporate network | Chrome or Edge on the estate the portal runs on | The NFR-002 end-to-end measurements | CON-015, CON-007, CON-005 |
| An injected time source | A clock the test controls | The Europe/Madrid month boundary (FR-005) and the midnight rule (CON-006) | CON-004, one timezone. Neither can be asserted with the wall clock |

### Regression scope

Regression is mandatory in every iteration and is not traded against new-feature effort. The set is every test the suite holds: the CI job Test runs every test project under `tests/` on every push and pull request on all five branch families, so a regression is visible on the branch that caused it. In Elaboration 1 the set is the tests the executable architecture carries; an iteration that omits the re-run accumulates defect debt that no later test recovers.

### Metrics the mission uses

The two currencies the project measures are tokens and elapsed time, reported apart and never added. No test-effort or coverage percentage is stated: the declared scope gives none, no phase-level test figure has been measured, and the only measured actual is the closed Inception phase (1 iteration, 1.1 h agent time, 10.0 h stakeholder queue, 23,546,362 tokens, 18 agent runs, 10 artifacts). Test effort is therefore not sized in this artifact until a test execution exists to size it from.

| Metric | What it reports | Evidence source |
|---|---|---|
| Measures taken against measures bound | How many of the five architecture measures have an observed result | Test Case; Test Summary below |
| Risk retired on its measure | The re-score of R003, R005, R004, R006, R001 | Risk List — Risk score movement |
| Defects raised | Counted by severity from the issue tracker only, never from anywhere else | SCM issue tracker |
| CI build of this project | The quality signal of the branch that carries the increment | `.github/workflows/ci.yml` build status |
| Regressions | Tests that passed in a prior run and fail now, on the branch that caused them | CI job Test |

```plantuml
@startuml
title Elaboration test workflow - the Evaluation Mission of Elaboration iteration 1 and the gate it sets

start
partition "Elaboration 1 - Test stretch, after the Implementation stretch of the discipline order" {
  :Test Designer - one test case per measure of the architecture milestone:\nR003, R005, R004, R006, R001;
  :Tester - the architecture test execution against the built product;
  if (does a product path reach the mechanism under test?) then (no)
    :the measure is NOT TAKEN - recorded with the element\nthe product does not reach (Implementation Model#F3, #F4);
  else (yes)
    :run the measure against the store, the audit path,\nthe clock boundary, the live directory read\nand the corporate browser;
    :record pass or fail with the observed value;
  endif
  :Test Analyst - coverage of the declared requirements by the measures,\nand the risk each measure leaves unaddressed;
}
partition "The gate the mission sets" {
  if (does each of R003, R005, R004, R006, R001 carry a recorded result?) then (yes)
    :re-score the risk on its measure - retired where the measure holds;
  else (no)
    :the risk stays open in the Risk List with the stage that takes it;
    :no clocking write, no directory read, no export and no audited write\nis implemented ahead of the measure that confirms its decision;
  endif
}
partition "Elaboration 2 - the measures this iteration leaves open" {
  :the Test stretch runs the same sequence against the increment Elaboration 2 produces;
  :regression - every test the suite holds, re-run on every push and pull request;
}
stop

legend right
The Evaluation Mission of the iteration is met when every risk the architecture
confronts carries a recorded measure, or a named stage that takes it - not when a
pass rate is reached. No pass rate, no coverage percentage and no zero-defect
criterion is stated: the declared scope gives none.
endlegend
@enduml
```

```plantuml
@startuml
title Measure lifecycle - from a risk bound to a test to a risk re-scored on its recorded result

hide empty methods

[*] --> Bound : Evaluation Mission names the risk and the measure
state "Bound\nrisk has a named test and a named element under test" as Bound
Bound --> Blocked : the product path the mechanism needs is not integrated
state "Blocked\nno product entry point reaches the mechanism\nImplementation Model#F3, #F4" as Blocked
Blocked --> Bound : the path is integrated and handed off again
Bound --> Taken : the test executes against the built product
state "Taken\npass or fail recorded with the observed value" as Taken
Taken --> Retired : the measure holds - the risk is re-scored in the Risk List
state "Retired\nrisk re-scored on the evidence of the measure" as Retired
Taken --> Open : the measure fails
state "Open\nrisk stays in the Risk List with the stage that takes the measure" as Open
Open --> Bound : fix merged, measure re-run
Retired --> [*]
Open --> [*]

note right of Blocked
  A measure NOT taken is not a measure passed.
  No risk is retired by a design mechanism,
  by a green build, or by a test that exercises
  code the product cannot reach.
end note

note bottom of Open
  A failed measure is a Change Request routed through
  the issue tracker - the only source of defect data
  for this artifact.
end note
@enduml
```

## Test Summary
No architecture measure has been taken in Elaboration 1: no product path reaches the mechanisms the iteration's risks turn on. This section records, per measure, why it is not taken, the element the product does not reach, and the stage that takes it.

### Testability per declared requirement

Each requirement carries the element the architecture places it in and the state of its coverage by a measure in this iteration. Volatility is the Use-Case Model's, carried unchanged.

| Requirement | Testable | Element under test | What closes it | Coverage in Elaboration 1 |
|---|---|---|---|---|
| FR-001 Unpublish news | Yes | COMP-004, COMP-006 — `INT-004 unpublish` | An unpublished item leaves the employee list and its record still exists, with the audit row carrying author and timestamp (CON-012, NFR-001) | No measure taken — no route reaches `INewsEditorial` (`Implementation Model#F3`) |
| FR-002 Assign or clear worker category | Yes | COMP-005, COMP-006 — `INT-006 assign`, `clear` | One of the four declared categories assigned or cleared; the audit row carries who and when; the link holds the AD user id and the category and nothing else (CON-001, CON-016) | No measure taken — no route reaches the category action |
| FR-003 Edit published news | Yes | COMP-004, COMP-006 — `INT-004 edit` | An edit lands without republishing, its audit row carries who and when, and an unpublished item cannot be edited (`Implementation Model#F5`) | No measure taken |
| FR-004 View current-month clocking history | Yes | COMP-002, COMP-001 — `INT-001 ownMonth` | An employee sees their own clockings for the current month and no other employee's; a missing clock-out shows empty, not zero | No measure taken — no route reaches `ownMonth` |
| FR-005 Export monthly clocking report (CSV) | Yes — the contract is the test | COMP-003, COMP-009 — `INT-002 exportCsv`, `INT-010 monthBoundary` | The eight columns in the declared order; the Europe/Madrid month boundary; no row for a day with no clocking; ClockOut and HoursWorked empty, never zero; Corrected Y or N (CON-004, CON-008). R004 | Measure bound, not taken |
| FR-006 Search employee directory | Yes, conditional on R001 | COMP-005, COMP-001 — `INT-005 search`, `INT-006 forUserIds` | Search by name, department or office returns the six AD fields plus the category; the six fields are read-only and no local copy exists; an employee with no category is listed with the column blank (CON-002, CON-009, CON-014) | Measure bound, not taken. An empty attribute is an AD data question, never a test failure of the read |
| FR-007 Clock in and clock out | Yes | COMP-002, COMP-008, COMP-009 — `INT-001 press`, `INT-009` | The button reflects the status; a press records the exact time and confirms; a press on a complete day is refused (CON-006); a press replayed with the same pressId records one row (R003); the response is under 1 s (NFR-002) | Measure bound, not taken |
| FR-008 Read and filter news | Yes | COMP-004 — `INT-003 list`, `featured` | News newest first, filtered by the four categories, the featured item in a banner when one is featured, read-only for employees | No measure taken. `Implementation Model#F6` records that the two category filters answer an unparseable value differently |
| FR-009 Correct or insert a clocking (HR) | Yes | COMP-002, COMP-006 — `INT-001 correct`, `INT-007 append` | Only an HR session can correct or insert; the original row is never updated and never deleted; the appended record carries who, when, the previous value and a free-text reason (CON-010, NFR-001) | Measure bound, not taken |
| FR-010 Feature or unfeature news | Yes | COMP-004, COMP-008 — `INT-004 setFeatured`, `INT-009` | At most one item featured wherever the change comes from; featuring one un-features the previous; un-featuring leaves no banner; no rule features an item by itself (CON-013) | No measure taken |
| FR-011 Publish news | Yes | COMP-004, COMP-006 — `INT-004 publish` | HR publishes title, body, date and one of the four categories; the publication carries author and timestamp (NFR-001) | No measure taken |
| NFR-001 Audit trail | Yes — read from the database | COMP-006, COMP-008 — `INT-007 append` | Each of the five audited writes leaves its audit row; a clocking correction keeps who, when, previous value and reason; the trail is read directly from the store because no in-portal screen exists | Measure bound, not taken (R005) |
| NFR-002 Performance | Yes — end-to-end measure | COMP-001, COMP-005, COMP-003 — `INT-005`, `INT-002` | Page load under 3 s and clocking response under 1 s, measured from the browser's request to the page displayed and usable, including the clocking page's script, on the corporate network | Measure bound, not taken (R006) |
| NFR-003 Availability | Yes — inside the declared window | COMP-001, COMP-008 | Portal available Monday–Friday 07:00–19:00 with fault tolerance inside the corporate network; 24/7 is not a criterion and is not tested as one | Not measured this iteration; taken in Transition on the estate Infrastructure operates |
| NFR-004 PostgreSQL 18 | Yes — declared as deployed | COMP-008 — `INT-009` | The deployed data store reports major version 18, patch level floating; no other major is accepted | Not measured this iteration: the integration measures of R003 and R005 need it and neither has run |

### Testing risks — what a test can confront and what no test confronts

| Risk | The measure that confronts it | Element under test | What closes it |
|---|---|---|---|
| R003 (High, P3 × I5 = 15) | A press replayed with the same pressId inside the 5-minute window records one row, including two requests in flight at once (UC-001 A1) | COMP-002, COMP-008 — `CLS-022 PressKey`, `CLS-039 PortalDataStore` | The unique key on (adUserId, workDate, pressId) holds; a test shows one row |
| R005 (Significant, P2 × I5 = 10) | Each of the five audited writes leaves its audit row, and an audit row that cannot be written rolls the write back | COMP-006 — `CLS-035 AuditedWriteService`, `INT-007` | A test per audited write finds its audit row; the rollback case leaves the audited record unchanged |
| R004 (Significant, P3 × I3 = 9) | The FR-005 contract: column order, Europe/Madrid month boundary, empty-not-zero, Corrected Y or N | COMP-003, COMP-009 — `CLS-023 MonthReportService`, `CLS-025 ReportRow`, `CLS-032 CorporateClock` | The boundary and empty-not-zero tests pass against the specified contract |
| R006 (Significant, P3 × I3 = 9) | The directory page load measured end to end against 3 s | COMP-001, COMP-005 — `INT-005`, `CLS-031` | The end-to-end measurement is reported in the Iteration Assessment |
| R001 (Significant, P3 × I3 = 9, accepted under the Riskpolicy grant) | The live LDAP read exercised against the three offices | COMP-005 — `CLS-031 LdapPersonDirectory` | The attributes AD actually holds are recorded; a gap is an AD data question to STK-004, never a local copy |
| R002 (Moderate, P3 × I2 = 6) | Confronted by no test | — | Adoption is measured after first release against BG-001 |
| R007 (Moderate, P2 × I4 = 8) | Confronted by no test | — | Queue time at the milestone, measured in the Iteration Assessment |

### Test infrastructure and resources

```plantuml
@startuml
skinparam componentStyle rectangle

title Test infrastructure for the architecture measures - what the repository holds, what each measure needs

package "Exists in the repository" {
  component ".github/workflows/ci.yml\njob build, job Test\nwindows-latest, dotnet 10.0.x" as CI
  component "CI job Test\ndiscovers every tests/**/*.csproj by name\nand runs dotnet run --project" as CITEST
  component "tests/ xunit.v3 MTP executables\nrun via dotnet run; VSTest path rejected\non .NET 10 SDK" as TESTS
  component "Run 51934064508 on main\nbuild and test job" as RUN
}

package "Needed by the architecture measures" {
  component "A product entry point that reaches\nthe mechanism under test\nImplementation Model#F3, #F4" as NEED0
  component "PostgreSQL 18 instance the tests reach\nNFR-004, major pinned, patch floats" as NEED1
  component "OIDC session against the registered\nKeycloak client, credentials held (CON-003)" as NEED2
  component "Read-only Active Directory path\nto the three offices (CON-002, R001)" as NEED3
  component "Chrome or Edge on the corporate network\nfor the NFR-002 end-to-end measure (CON-015)" as NEED4
  component "An injected time source at the\nEurope/Madrid boundary (CON-004)" as NEED5
}

CI --> CITEST : job Test, needs build
CITEST --> TESTS : discovers by name
RUN --> CI

NEED1 --> NEED0
NEED2 --> NEED0
NEED3 --> NEED0
NEED4 --> NEED0
NEED5 --> NEED0
NEED0 --> TESTS

note right of NEED0
  Until a product path reaches the mechanism, the measure
  cannot be taken: a test over code no product path calls
  proves nothing about the running portal.
end note
note bottom of NEED1
  Integration against a real PostgreSQL 18, not an in-memory
  substitute: CON-006, CON-010 and CON-013 are held by the
  store (SAD Process View, Design Model).
end note
@enduml
```

| Resource | Why the mission needs it | Constraint it carries | Owner |
|---|---|---|---|
| CI pipeline `.github/workflows/ci.yml`, job Test | The only place a test result becomes a quality signal; runs on push and pull request across all branch families | xunit.v3 Microsoft.Testing.Platform executables run with `dotnet run`; a new project under `tests/` is picked up by the name discovery, with no manifest edit | Integrator |
| A product entry point reaching the mechanism under test | Every architecture measure is taken against the running product, not against a class no call path reaches | `Implementation Model#F3`, `Implementation Model#F4` record the gap; it is the Implementer's rework on PR #1 | Implementer |
| A PostgreSQL 18 instance the tests can reach | Three declared invariants are held by the store, so they are tested against a real store | NFR-004 major 18, patch floats; no in-memory substitute holds a store-level invariant | Integrator, on the estate STK-004 operates |
| The registered Keycloak OIDC client | Every use case runs inside an authenticated session; the authorization cases need both levels (CON-011) | Client already registered, credentials with the development team (CON-003) — login testable from day one, no gate | Development team |
| A read-only Active Directory path from the test | R001 and R006 are confronted only against the real directory | Read-only; no write-back, no local copy (CON-002) | Infrastructure (STK-004) |
| A Chrome or Edge browser on the corporate network | NFR-002 is measured end to end as the employee experiences it, including the clocking page's script | CON-015, CON-007; no separate test environment is declared — the measurement is taken on the estate the portal runs on (CON-005) | Deployment Manager, Test Analyst |
| An injected time source | The Europe/Madrid month boundary of FR-005 and the midnight rule of CON-006 cannot be asserted with the wall clock | CON-004, one timezone | Designer (`CLS-032 CorporateClock`, `INT-010`) |

### Measures taken in Elaboration 1 — the state of each

| Measure | Risk | State | What blocks it | Stage that takes it |
|---|---|---|---|---|
| Replayed press records one row (UC-001 A1) | R003 | Not taken | No route of the running product reaches the clocking press: `Implementation Model#F3` records that the entry points the Design Model names are not exposed, and `Implementation Model#F4` records that no OIDC handler is registered, so no request is served at all. `Implementation Model#F2` records that the store `ClockingDayStore` is reached by no test and that the replay path is asserted only against schema text | Elaboration 2, Tester — Architecture Test Execution, once PR #1 is reworked and the path integrated |
| Five audited writes, five audit rows; a failed audit row rolls the write back | R005 | Not taken | `Implementation Model#F2` records that `RecordingAuditedWrite.Fail` is declared and never asserted, so the rollback the audit mechanism promises has no test behind it; `Implementation Model#F3` records that no route reaches the news editorial or the clocking-correction operations, so three of the five audited writes cannot be produced by the running product | Elaboration 2, Tester |
| FR-005 export contract, month boundary, empty not zero | R004 | Not taken | No route reaches the export: `Implementation Model#F3` records that no entry point reaches `IMonthReport` | Elaboration 2, Tester |
| Directory page load end to end against NFR-002 | R006 | Not taken | The page has no entry point (`Implementation Model#F3`) and the measurement needs a corporate browser on the estate Infrastructure operates (CON-005, CON-015) | Elaboration 2, Tester |
| Live LDAP read across the three offices | R001 | Not taken | The directory read has no entry point (`Implementation Model#F3`); the read is read-only and reachable (CON-002, CON-003) | Elaboration 2, Tester |

No measure is recorded as passed and none as failed. The executable architecture did not reach the integration line this iteration: the mechanism PR #1 is under change request, `iteration/E1` carries no commit ahead of `main`, and the CI build of this project is green on `main` (run 51934064508) against a host that serves no use case. A green build on a host that serves no declared function is not a quality signal for the mission.

```plantuml
@startuml
title Architecture measures - the risk, the test that measures it, the element under test, and the state of the measure

hide empty members
skinparam packageStyle rectangle

package "Risk confronted by a measure" {
  class "R003 High P3 x I5 = 15\nretried press records a second row" as R003 <<risk>>
  class "R005 Significant P2 x I5 = 10\naudit row absent on an audited write" as R005 <<risk>>
  class "R004 Significant P3 x I3 = 9\nCSV export contract defect" as R004 <<risk>>
  class "R006 Significant P3 x I3 = 9\nlive LDAP read over the 3 s page load" as R006 <<risk>>
  class "R001 Significant P3 x I3 = 9\nAD attributes not filled consistently" as R001 <<risk>>
}

package "The measure - test type and acceptance threshold" {
  class "replayed press\nintegration against PostgreSQL 18\none row, not two (UC-001 A1)" as T003 <<measure>>
  class "audited write and its rollback\nintegration against PostgreSQL 18\nfive writes, five audit rows" as T005 <<measure>>
  class "export contract\ncontract test on the CSV text\neight columns, Madrid boundary, empty not zero" as T004 <<measure>>
  class "directory page load\nend-to-end measurement in Chrome or Edge\nunder 3 s including the clocking page script" as T006 <<measure>>
  class "live directory read\nlive LDAP read across the three offices\nattributes AD actually holds" as T001 <<measure>>
}

package "Element under test - SAD Logical View, Design Model" {
  class "COMP-002 Clocking Record\nCOMP-008 Portal Data Store\nCLS-019, CLS-022, CLS-039" as C2 <<component>>
  class "COMP-006 Audit Trail\nCLS-035 AuditedWriteService\nCLS-034 AuditEntry" as C6 <<component>>
  class "COMP-003 Clocking Report\nCOMP-009 Corporate Clock\nCLS-023, CLS-025, CLS-032" as C3 <<component>>
  class "COMP-001 Portal Web Surface\nCOMP-005 Directory and Person Identity\nCLS-026, CLS-031, CLS-015" as C1 <<component>>
  class "COMP-005 Directory and Person Identity\nCLS-031 LdapPersonDirectory" as C5 <<component>>
}

package "State of the measure in Elaboration 1" {
  class "NOT TAKEN\nno product entry point reaches the mechanism\nImplementation Model#F3, #F4" as NT <<state>>
}

R003 --> T003
R005 --> T005
R004 --> T004
R006 --> T006
R001 --> T001
T003 --> C2
T005 --> C6
T004 --> C3
T006 --> C1
T001 --> C5

T003 ..> NT
T005 ..> NT
T004 ..> NT
T006 ..> NT
T001 ..> NT

note right of NT
  A measure not taken is not a measure passed.
  Implementation Model#F2 records that the store is not
  reached by any test and that the endpoints are unexercised;
  Implementation Model#F3 records that no route reaches the
  correction, own-month or editorial operations; Implementation
  Model#F4 records that no OIDC handler is registered.
  No risk of this set is retired in Elaboration 1.
end note

note bottom of T006
  This measurement needs a corporate browser and the estate
  Infrastructure operates (CON-005, CON-015). It is taken end
  to end, as the employee experiences it - server response time
  is the engineering target, not the check.
end note
@enduml
```

## Defects and Incidents
The defect data of this section is the issue tracker and the CI signal, read this iteration. No test has executed, so no defect has been raised by a failing measure; the records below are what the tracker and the code review hold. The tracker is the authority for the state of each issue.

| Source of defect data | Observed | Consequence for the mission |
|---|---|---|
| SCM issue tracker — `Issue #4`, labels `nature:defect, severity:minor` | A malformed commit wrote three stray paths to `main`: `" .github/workflows/ci.yml"`, `"github/workflows/ci.yml"`, `"files"`. None is a path GitHub reads as a workflow; `.github/workflows/ci.yml` is unchanged | No consequence for a measure: no workflow reads the stray paths and no test depends on them. A defect of the repository, not of the product |
| SCM issue tracker — `Issue #2`, labels `change-request, severity:major, nature:defect, impact:local` | The solution-sync step in `.github/workflows/ci.yml` cannot add the six-project `ProjectReference` layout the SAD Implementation View names: `dotnet sln add` pulls a referenced project in transitively and then refuses it under `set -euo pipefail` | Bears directly on the mission: it is the path the Implementer named as the remedy for `Implementation Model#F1`, which is what blocks the six-project layout the architecture measures are organized by. The change request is on the Integrator's path, not on a test |
| SCM issue tracker — `Issue #5`, labels `iteration-close` | The iteration-close PR `iteration/E1 → main` was refused: no commit reached `iteration/E1`. The one mechanism PR #1 is under change request; `iteration/E1` is identical to `main` and has no CI run of its own | No executable architecture reached the integration line. Every architecture measure is not taken and no baseline is tagged at this close |
| CI build of this project — `.github/workflows/ci.yml` | Run 51934064508 on `main` at `77c3f76fc5c6f92dcb555cee2b23120972e7c8d1`: success | The build-and-test route is live: the job Test discovers and runs the test projects it finds. A green build of a host that serves no declared function is not a quality signal for the mission |
| Code review — `Implementation Model#F1` to `#F7` | Seven findings recorded against PR #1 by the Code Reviewer lens: four Major (`#F1` layout, `#F2` untested store and entry points, `#F3` no entry point reaching the correction, own-month or editorial operations, `#F4` no OIDC handler) and three Minor (`#F5`, `#F6`, `#F7`) | The four Major findings ARE the reason the measures are not taken. `Implementation Model#F2` names the store and entry-point tests the mission requires; `#F3` and `#F4` name the missing product paths. The Code Reviewer states these are the Implementer's rework on PR #1 |
| Test execution results | None: no measure of the architecture milestone has executed | No pass rate, no defect density and no coverage figure is claimed for this iteration |

### What the review findings mean for the measures

The measures below are the ones the mission binds; the finding that blocks each is the evidence the mission rests on.

| Measure | The finding that blocks it | What re-opens it |
|---|---|---|
| Replayed press records one row (R003) | `Implementation Model#F2` — `ClockingDayStore.AppendAsync`'s `ON CONFLICT` path is untested and `PassThroughPortalStore.Session` throws rather than reaching SQL; `Implementation Model#F3` — no route reaches the clocking operation | A test against PostgreSQL 18 asserting one row for a replayed pressId; the entry point the Design Model names |
| Audited write rollback (R005) | `Implementation Model#F2` — `RecordingAuditedWrite.Fail` is declared and never asserted, so the rollback has no test; `Implementation Model#F3` — no route reaches the editorial or correction operations | A test that an audit row failing to write leaves the audited record unchanged, over a path the product takes |
| Export contract (R004) | `Implementation Model#F3` — no route reaches `IMonthReport` | The export entry point, then a contract test on the CSV text |
| Directory page load (R006) | `Implementation Model#F3` — no route reaches `IPersonLookup`; `Implementation Model#F4` — no OIDC handler, so no request is served | The directory entry point, then an end-to-end measurement in Chrome or Edge |
| Live LDAP read (R001) | `Implementation Model#F3`, `#F4` — the directory read has no entry point and no session | The live read exercised across the three offices once the path is integrated |

```plantuml
@startuml
title Defect lifecycle - from a failing measure to a closed change request, labels of docs/CONTRIBUTING.md

hide empty methods

[*] --> Signal : a measure fails or CI is red
state "Observed signal\na failing measure, a red CI run" as Signal
Signal --> New : raised in the issue tracker with\nchange-request, nature:defect, severity:blocker|major|minor|trivial
state "cr:new" as New
New --> Logged : Change Control Manager triages
state "cr:logged\npriority set by urgency, never derived from severity" as Logged
Logged --> Approved : cr:approved + assigned:<role-kebab>
state "cr:approved\nthe assigned label names the executor" as Approved
Logged --> Rejected : cr:rejected
Logged --> Held : cr:hold
Logged --> Deferred : cr:deferred-next-iteration
Approved --> Complete : fix merged, correction verified by the Tester
state "cr:complete" as Complete
Held --> Logged : resumed
Rejected --> [*]
Deferred --> [*]
Complete --> [*]

note right of Approved
  A change carrying impact:architectural is parked under
  needs-architect-review until the Software Architect answers
  architect:concurs or architect:rejects.
end note
note bottom
  integration-regression is raised by the Integrator when a merge
  leaves the integration line or the default branch red.
  A severity:blocker defect blocks the build or the integration.
  The issue tracker is the only source of defect data for this
  artifact: no defect is counted from anywhere else.
end note
@enduml
```

Regression is mandatory in every iteration: the set is every test the suite holds, and the CI job Test runs every test project on every push and pull request on all five branch families, so a regression is visible on the branch that caused it. No regression was observed in this iteration: no run executed a measure the suite holds.

## Conclusions
| Question the milestone asks | Answer | Basis |
|---|---|---|
| Is the Evaluation Mission for this iteration met? | No — not met. Every one of the five architecture measures is bound, with its threshold and its element, and none has been executed: no product path reaches the mechanism of any of them. | Test Scope — Evaluation Mission; Test Summary — Measures taken in Elaboration 1 |
| Is the architecture proven? | No. The baseline names a mechanism per risk and the design fixes the class and the interface contract, but a mechanism named is not a risk retired. R003, R005, R004, R006 and R001 stay open in the Risk List with the stage that takes each measure. | Test Summary; Risk List — Risk score movement |
| Is the system ready to deploy? | Not asked of this iteration: no use case is delivered in Elaboration and no measure has executed. No quality claim is made about the product. | Iteration Plan — Iteration Objectives |
| Is anything blocking the measures? | Yes, and it is named: `Implementation Model#F3` (no entry point reaches the correction, own-month, export or editorial operations) and `Implementation Model#F4` (no OIDC handler is registered, so no request is served). Both are the Implementer's rework on PR #1; neither is a stakeholder gate, and CON-003 keeps the OIDC credentials with the development team | Defects and Incidents — What the review findings mean for the measures |
| What does the LCA milestone act on? | The mission as stated, the five acceptance thresholds, the five resources the measures need, and the recorded verdict that no measure is taken — with `Implementation Model#F2`, `#F3` and `#F4` as the evidence for why | Test Scope, Test Summary, Defects and Incidents |

The order the measures enter Elaboration 2 is the confrontation order the Iteration Plan and the Software Architecture Document's Use-Case View fix: **R003** (UC-001, COMP-002, the one High risk) → **R006, R001** (UC-010, COMP-005) → **R004** (UC-003, COMP-003) → **R005** (UC-004, COMP-006). It is the architectural stage sequence and not exposure order. No clocking write, no directory read, no export and no audited write is implemented ahead of the measure that confirms its decision.

Recommendation to the LCA milestone review: hold the mission as the test scope of the phase, record the architecture as baselined but not proven, and carry the five measures into Elaboration 2 with the rework of PR #1 as their precondition. A risk is re-scored on its measure and on nothing else.
