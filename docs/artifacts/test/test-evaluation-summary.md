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

No test has executed in Inception 1 — the Iteration Plan implements no use case in this iteration — so this section reports testability and the evidence that will close each requirement, not results.

### Testability per declared requirement

| Requirement | Testable | Evidence that closes it | Element under test |
|---|---|---|---|
| FR-001 Unpublish news | Yes | An unpublished item leaves the employee list and its record still exists in the store, with the audit row carrying author and timestamp (CON-012, NFR-001). | COMP-004, COMP-006 |
| FR-002 Assign or clear worker category | Yes | One of the four declared categories assigned or cleared from the directory screen; the change carries author and timestamp; the category link holds the AD user id and the category and nothing else (CON-001, CON-016). | COMP-005, COMP-006 |
| FR-003 Edit published news | Yes | An edit lands without republishing and its audit row carries author and timestamp, so the trail holds what the item said when it was read (NFR-001). | COMP-004, COMP-006 |
| FR-004 View current-month clocking history | Yes | An employee sees their own clockings for the current month and no other employee's. | COMP-002, COMP-001 |
| FR-005 Export monthly clocking report (CSV) | Yes — the contract is the test | One calendar month, Europe/Madrid boundary; the eight columns in the declared order; EmployeeId as sAMAccountName; one row per employee per day with at least one clocking and no row for a day without one; ClockOut and HoursWorked empty — not zero — for a missing clock-out; HoursWorked computed from recorded times, not the rounded display values; Corrected Y when HR touched the day (CON-004, CON-008). R004. | COMP-003, COMP-009 |
| FR-006 Search employee directory | Yes, conditional on R001 | Search by name, department or office returns the six AD fields plus worker category; the six fields are read-only and no local copy exists; an employee with no category is listed with that column blank (CON-002, CON-009, CON-014). Attribute completeness across the three offices is R001 — an empty attribute is an AD data question, never a test failure of the read. | COMP-005, COMP-001 |
| FR-007 Clock in and clock out | Yes | The button reflects the employee's status; a press records the exact time and confirms; a second press on a complete day is refused (CON-006); a press replayed with the same pressId records one row, not two (UC-001 A1, R003); the response is under 1 s (NFR-002). | COMP-002, COMP-008 |
| FR-008 Read and filter news | Yes | News newest first, filtered by the four categories, the featured item in a banner when one is featured, read-only for employees. | COMP-004 |
| FR-009 Correct or insert a clocking (HR) | Yes | Only an HR session can correct or insert; the original row is never updated and never deleted; the appended record carries who, when, the previous value and a free-text reason (CON-010, NFR-001). | COMP-002, COMP-006 |
| FR-010 Feature or unfeature news | Yes | At most one item featured at any moment wherever the change comes from; featuring one un-features the previous; un-featuring the current one leaves no banner; no rule features an item by itself (CON-013). | COMP-004, COMP-008 |
| FR-011 Publish news | Yes | HR publishes title, body, date and one of the four categories; the publication carries author and timestamp (NFR-001). | COMP-004, COMP-006 |
| NFR-001 Audit trail | Yes — read from the database | Each of the five audited writes leaves its audit row; a clocking correction keeps who, when, previous value and reason; the trail is read directly from the store because no in-portal screen exists (R005). | COMP-006, COMP-008 |
| NFR-002 Performance | Yes — end-to-end measure | Page load under 3 s and clocking response under 1 s, measured from the browser's request to the page displayed and usable, including the clocking page's script, on the corporate network; server response time is the engineering target, not the check (R006). | COMP-001, COMP-005 |
| NFR-003 Availability | Yes — inside the declared window | Portal available and usable Monday–Friday 07:00–19:00 with fault tolerance inside the corporate network; 24/7 is not a criterion and is not tested as one. | COMP-001, COMP-008 |
| NFR-004 PostgreSQL 18 | Yes — declared as deployed | The deployed data store reports major version 18, patch level floating; no other major is accepted. | COMP-008 |

### Testing risks — what a test can confront and what no test confronts

```plantuml
@startuml
title Testing risks - what a test can confront, and what no test confronts

hide empty members

package "Confronted by a test - Elaboration 1, Architecture Test Execution" {
  class "R003 High P3 x I5 = 15\nretried press records a second row" as R003 <<risk>>
  class "R005 Significant P2 x I5 = 10\naudit row absent on an audited write" as R005 <<risk>>
  class "R004 Significant P3 x I3 = 9\nCSV export contract defect" as R004 <<risk>>
  class "R001 Significant P3 x I3 = 9\nAD attributes not filled consistently" as R001 <<risk>>
  class "R006 Significant P3 x I3 = 9\nlive LDAP read over the 3 s page load" as R006 <<risk>>
}

package "Confronted by no test" {
  class "R002 Moderate P3 x I2 = 6\nExcel habit survives the portal" as R002 <<risk>>
  class "R007 Moderate P2 x I4 = 8\nhuman gate queue time" as R007 <<risk>>
}

package "The test that confronts it" {
  class "a press replayed with the same pressId\nrecords one row (UC-001 A1)" as T003 <<test>>
  class "each of the five audited writes of\nNFR-001 carries its audit row" as T005 <<test>>
  class "FR-005 contract: eight columns in order,\nEurope/Madrid month boundary, empty-not-zero,\nCorrected Y or N" as T004 <<test>>
  class "live LDAP read exercised against the\nthree offices: what AD actually holds" as T001 <<test>>
  class "directory page load measured\nend to end against 3 s" as T006 <<test>>
}

package "Element under test - SAD Logical View" {
  class "COMP-002 Clocking Record\nCOMP-008 Portal Data Store" as C2 <<component>>
  class "COMP-006 Audit Trail" as C6 <<component>>
  class "COMP-003 Clocking Report\nCOMP-009 Corporate Clock" as C3 <<component>>
  class "COMP-005 Directory and Person Identity" as C5 <<component>>
  class "COMP-001 Portal Web Surface" as C1 <<component>>
}

R003 --> T003
T003 --> C2
R005 --> T005
T005 --> C6
R004 --> T004
T004 --> C3
R001 --> T001
T001 --> C5
R006 --> T006
T006 --> C1

note right of R002
  BG-001 and BG-003 are measured after the first
  release. No test confronts adoption.
end note
note right of R007
  Queue time at the milestone, measured in the
  Iteration Assessment. No test confronts it.
end note
@enduml
```

| Risk | The test that confronts it | First iteration it runs | What closes it |
|---|---|---|---|
| R003 | A press replayed with the same pressId records one row, including two requests in flight at once (UC-001 A1). | Elaboration 1, before any clocking code exists | The store-level key on (employee, work date, pressId) holds; a test shows one row. |
| R005 | Each of the five audited writes of NFR-001 leaves its audit row, and a failed audit insert rolls the write back. | Elaboration 1 | A test per audited write finds its audit row. |
| R004 | The FR-005 contract: column order, Europe/Madrid month boundary, empty-not-zero for a missing clock-out, Corrected Y or N. | Elaboration 1 | Boundary and empty-not-zero tests pass against the specified contract. |
| R001 | The live LDAP read exercised against the three offices. | Elaboration 1 | The attributes AD actually holds are recorded; a gap is an AD data question to STK-004, never a local copy. |
| R006 | The directory page load measured end to end against 3 s. | Elaboration 1 | The end-to-end measurement is reported in the Iteration Assessment. |

### Test infrastructure and resources

```plantuml
@startuml
skinparam componentStyle rectangle

title Test infrastructure at Inception - what exists, what the first test needs

package "Exists at Inception - observed in the repository" {
  component "docs/CONTRIBUTING.md\nlabel vocabulary, review checks,\ntest conventions by source" as CON
  component ".github/workflows/ci.yml\njob build, job Test\nruns-on windows-latest" as CI
  component "CI job Test\nfinds every tests/**/*.csproj and runs\ndotnet run --project <csproj>" as CITEST
  component "tests/\nxunit.v3 Microsoft.Testing.Platform executables\none project per subsystem" as TESTS
  component "CI run 51852932669\nbuild and test job, main" as RUN
}

package "Needed by the first test - Elaboration 1" {
  component "A test project under tests/\nper subsystem the test covers" as NEED1
  component "PostgreSQL 18 instance for the\nstore-invariant tests (NFR-004)" as NEED2
  component "Reachable Keycloak OIDC client\ncredentials with the dev team (CON-003)" as NEED3
  component "Reachable Active Directory\nread-only, three offices (CON-002)" as NEED4
  component "A browser on the corporate network\nfor the NFR-002 end-to-end measure (CON-015)" as NEED5
  component "A clock controlled by the test\nfor the Europe/Madrid boundary (CON-004)" as NEED6
}

CI --> CITEST : job Test, needs build
CITEST --> TESTS : discovers by name
RUN --> CI

NEED1 --> TESTS
NEED2 --> NEED1
NEED3 --> NEED1
NEED4 --> NEED1
NEED5 --> NEED1
NEED6 --> NEED1

note right of CI
  The solution is regenerated from the src/ and tests/
  tree on every run, so a new test project is picked up
  with no CI change. No CI change is requested by this
  artifact.
end note
note bottom of NEED2
  Integration tests against a real PostgreSQL 18, not an
  in-memory substitute: the invariants of CON-006, CON-010
  and CON-013 are held by the store (SAD Process View).
end note
@enduml
```

| Resource | Why the mission needs it | Constraint it carries | Owner |
|---|---|---|---|
| CI pipeline `.github/workflows/ci.yml`, job Test | The only place a test result becomes a quality signal; publishes and pull requests on main, iteration/**, chore/**, feature/**, hotfix/** | xunit.v3 Microsoft.Testing.Platform executables run directly with `dotnet run`; a new project under tests/ is picked up with no CI change | Integrator |
| One test project per subsystem under tests/ | The suite is organized by the elements the tests exercise; the SAD Implementation View already names `tests/` | A test project per subsystem is the seam the architecture defines | Implementer, Integrator |
| A PostgreSQL 18 instance the tests can reach | Three declared invariants (CON-006, CON-010, CON-013) are held by the store, so they are tested against a real store | NFR-004 major 18, patch floats; no in-memory substitute holds a store-level invariant | Integrator, on the estate STK-004 operates |
| The registered Keycloak OIDC client | Every use case runs inside an authenticated session; the authorization tests need both levels (CON-011) | Client already registered, credentials with the development team (CON-003) — login is testable from day one | Development team |
| A read-only Active Directory path from the test | R001 and R006 are confronted only against the real directory | Read-only; no write-back, no local copy (CON-002) | Infrastructure (STK-004) |
| A Chrome or Edge browser on the corporate network | NFR-002 is measured end to end as the employee experiences it, including the clocking page's script | CON-015, CON-007; no separate test environment is declared — the measurement is taken on the estate the portal runs on (CON-005) in Transition | Deployment Manager, Test Analyst |
| A controllable clock in the test | The Europe/Madrid month boundary of FR-005 and the midnight rule of CON-006 cannot be asserted with the wall clock | CON-004, one timezone | Designer (COMP-009 Corporate Clock) |

Test effort is planned at the upper band of the 30 – 50 % share of project effort the RUP guideline gives, because every risk of the project a test can confront (R001, R003, R004, R005, R006) is closed by a named test and the regression set re-runs each iteration. The band is a planning constraint, not a measurement: this project measures tokens consumed and elapsed agent time, and no phase has closed.

## Defects and Incidents

No defect has been raised: no test has executed, and the SCM issue tracker holds no issue. The defect data of this section is the tracker itself and the CI signal, read this iteration.

| Source of defect data | Observed | Consequence for the mission |
|---|---|---|
| SCM issue tracker, all states | No issue recorded. | No defect, no change request and no incident is carried into the LCO milestone. |
| CI pipeline `.github/workflows/ci.yml` | Run 51852932669 on `main` reports success. The pipeline's job Test exits non-zero when `tests/` holds no project file, so the job ran against at least one test project. | The build-and-test route is live before the first use-case test exists; no CI change is requested to run one. |
| Test execution results | None: no test of the portal's requirements has run. | No pass rate, no defect density and no coverage figure is claimed for this iteration. |

```plantuml
@startuml
title Defect lifecycle - from a failing test to a closed change request, labels of docs/CONTRIBUTING.md

hide empty methods

[*] --> Signal : a test fails or CI is red
state "Observed signal\na failing test, a red CI run" as Signal
Signal --> New : Tester raises the issue with\nchange-request, nature:defect, severity:blocker|major|minor|trivial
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

Regression is mandatory in every iteration: the set is every test the suite holds, and the CI job Test runs every test project on every push and pull request on all five branch families, so a regression is visible on the branch that caused it. An iteration that omits it accumulates defect debt no later test recovers.

## Conclusions

| Question the milestone asks | Answer | Basis |
|---|---|---|
| Is the Evaluation Mission for this iteration met? | Yes, on the model: every declared requirement carries a testability verdict and the evidence that closes it; every risk a test can confront is bound to a named test and an element under test; the infrastructure each test needs is named. | Test Scope and Test Summary above. |
| Is the system ready to deploy? | Not asked of this iteration: no use case is implemented in Inception and no test has executed. No quality claim is made about the product. | Iteration Plan; no test execution result exists. |
| Is anything blocking the start of Elaboration 1? | No. The five risk-confronting tests open Elaboration 1, R003 first; the store, the OIDC client and the AD read path are all reachable without a request to Infrastructure. | Test Summary; CON-003, CON-005, NFR-004. |
| What does the LCO milestone review act on? | The Evaluation Mission as stated, the risk-to-test binding, and the resources named for Elaboration 1. | Test Scope, Test Summary. |

Order the tests enter Elaboration 1 for: R003 first (the one High risk, before any clocking code exists), then R004 and R005 on the export and audited-write contracts, then R001 and R006 against the live directory read. No test of a clocking write, of UC-010 or of any audited write is acceptable in Construction while its Elaboration decision is open.

Recommendation to the LCO milestone review: accept the Evaluation Mission as the test scope of this iteration, and carry the five risk-confronting tests into the open of Elaboration 1 as stated; re-state the mission there against the increment that iteration produces.
