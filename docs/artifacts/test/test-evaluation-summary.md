## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved
## Test Scope
The Development Case records the Test Plan trigger as not fired (no formal delivery, no regulatory audit, no contractual test reporting; NFR-001 states no external compliance regime applies). Per-iteration testing scope is therefore carried here, in the Evaluation Mission. The Iteration Plan sets the per-iteration test scope and is the owner of the schedule; this section states the mission that scope serves and what would close it.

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

No separate test environment is declared. Each configuration below is the one the architecture places the element in (SAD Deployment View, Implementation View); none is invented.

| Configuration | What it is | Confines the measure to | Constraint |
|---|---|---|---|
| PostgreSQL 18, major pinned | A PostgreSQL 18 instance the tests can reach — in CI a `postgres:18` service container in the `test` job of `.github/workflows/ci.yml` (`Issue #10`, `Issue #19`) | The three invariants held by the store (CON-006, CON-010, CON-013) and the press key (R003) | NFR-004. No in-memory substitute holds a store-level invariant. The service is provisioned on `iteration/E3`, `CUBA_PORTAL_TEST_POSTGRES` is exported and the integration cases execute with 0 Skipped; they fail at the fixture path (`Issue #16`) |
| Keycloak OIDC client, already registered | The registered client whose credentials the development team holds | The two authorization levels (CON-011) and the session identity (CON-008) | CON-003. Login is testable from day one; no request to Infrastructure |
| Read-only Active Directory path | LDAP read to the three offices | R001 and R006, which are confronted only against the real directory | CON-002. No write-back, no local copy |
| Corporate browser on the corporate network | Chrome or Edge on the estate the portal runs on | The NFR-002 end-to-end measurements | CON-015, CON-007, CON-005 |
| An injected time source | A clock the test controls | The Europe/Madrid month boundary (FR-005) and the midnight rule (CON-006) | CON-004, one timezone. Neither can be asserted with the wall clock |

### Regression scope

Regression is mandatory in every iteration and is not traded against new-feature effort. The set is every test the suite holds: the CI job Test runs every test project under `tests/` on every push and pull request on all five branch families, so a regression is visible on the branch that caused it. On the integration line the suite is `CubaCorpPortal.Tests`: CI run 52006393640 on `iteration/E3` executes 135 cases with 12 failed and 0 skipped — the twelve are the PostgreSQL integration cases and are recorded as `Issue #16`. An iteration that omits the re-run accumulates defect debt that no later test recovers.

### Metrics the mission uses

The two currencies the project measures are tokens and elapsed time, reported apart and never added. No test-effort or coverage percentage is stated: the declared scope gives none, no test figure has been measured, and the only measured actual is the closed Inception phase (1 iteration, 1.1 h agent time, 10.0 h stakeholder queue, 23,546,362 tokens, 18 agent runs, 10 artifacts). Test effort is therefore not sized in this artifact until a test execution exists to size it from.

| Metric | What it reports | Evidence source |
|---|---|---|
| Measures taken against measures bound | How many of the five architecture measures have an observed result | Test Case; Test Summary below |
| Risk retired on its measure | The re-score of R003, R005, R004, R006, R001 | Risk List — Risk score movement |
| Defects raised | Counted by severity from the issue tracker only, never from anywhere else | SCM issue tracker |
| CI build of this project | The quality signal of the branch that carries the increment | `.github/workflows/ci.yml` build status |
| Regressions | Tests that passed in a prior run and fail now, on the branch that caused them | CI job Test |

### Evaluation Mission

| Element of the mission | Statement |
|---|---|
| Purpose | Measure the five risks the candidate architecture confronts by design — R003, R005, R004, R006, R001 — against the executable architecture, so that the LCA milestone can decide whether the architecture baseline is proven rather than merely stated. |
| Focus | The five mechanism measures of the architecture milestone: a replayed press records one row (R003), each audited write carries its audit row and an audit row that cannot be written rolls the write back (R005), the FR-005 export contract and the Europe/Madrid month boundary (R004), the directory page load measured end to end against NFR-002 (R006), and the live LDAP read across the three offices (R001). |
| Acceptable outcome | Each of the five measures is executed against the executable architecture and its observed result is recorded, or the measure is recorded as not taken with the element the product does not reach and the stage that takes it. A risk is retired only where its measure holds. No pass rate, no coverage percentage and no zero-defect criterion is part of the acceptable outcome: the declared scope gives none. |
| Scope in | Test execution against the mechanisms the Design Model fixes (D2, D3, D4, D5, D8); the acceptance threshold of each measure; the test configurations each measure needs; the regression set; the route from a failed measure to a change request. |
| Scope out | Any measure of BG-001 and BG-003 (adoption, measured after first release and confronted by no test); the queue time of R007 (measured in the Iteration Assessment); an in-portal audit view screen (excluded by NFR-001); a test of any control the declared constraints forbid to exist. |
| Monitoring | The SCM issue tracker is the only source of defect data for this artifact; the CI build of this project is the quality signal; the mission is re-stated at the open of every iteration against the increment that iteration produces. |

### Test workflow and measure lifecycle

```plantuml
@startuml
title Elaboration test workflow - the Evaluation Mission and the gate it sets

start
partition "The Test stretch of the iteration" {
  :Test Designer - one test case per measure of the architecture milestone:\nR003, R005, R004, R006, R001;
  :Tester - the architecture test execution against the built product;
  if (does a product path reach the mechanism, and do its cases execute to a verdict?) then (yes)
    :run the measure against the store, the audit path,\nthe clock boundary, the live directory read\nand the corporate browser;
    :record pass or fail with the observed value;
  else (no)
    :the measure is NOT TAKEN - a failing harness is not a result;\nrecorded with the tracker record that blocks it\n(Issue #16, Issue #6) and the review finding that blocks it\n(Implementation Model#F11, #F13);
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
partition "The integration line of this iteration" {
  :PR #14 merged into iteration/E3, review 6516640719 APPROVED;
  :the CI test job provisions a PostgreSQL 18 service container\nand exports CUBA_PORTAL_TEST_POSTGRES (Issue #10, Issue #19);
  :CI run 52006393640 - 135 executed, 12 failed, 0 skipped:\nthe store cases execute and none reports Skipped (Issue #16);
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
Bound --> Blocked : no product path reaches the mechanism, or the integration fixture fails before the assertion
state "Blocked\nno measure result exists\nIssue #6 on main; Issue #16 on the integration line" as Blocked
Blocked --> Bound : the path is integrated and the fixture repaired
Bound --> Taken : the test executes against the built product and reaches its assertion
state "Taken\npass or fail recorded with the observed value" as Taken
Taken --> Retired : the measure holds - the risk is re-scored in the Risk List
state "Retired\nrisk re-scored on the evidence of the measure" as Retired
Taken --> Open : the measure fails
state "Open\nrisk stays in the Risk List with the stage that takes the measure" as Open
Open --> Bound : fix merged, measure re-run
Retired --> [*]
Open --> [*]

note right of Blocked
  A measure NOT taken is not a measure passed, and a case
  that fails in its own fixture is not a verdict on the
  invariant it carries. No risk is retired by a design
  mechanism, by a green build, or by a test run that
  never reached its assertion. A case that reports Skipped
  in CI is a measure not taken as well.
end note

note bottom of Open
  A failed measure is a Change Request routed through
  the issue tracker - the only source of defect data
  for this artifact.
end note
@enduml
```

## Test Summary
No architecture measure has a recorded result yet: the mechanisms reached the iteration's integration line with PR #14, and the first CI run that executes the store against PostgreSQL 18 fails twelve integration cases before their assertions (`Issue #16`). This section records, per measure, why it is not taken, the element the product does not reach, and the stage that takes it.

### Testability per declared requirement

Each requirement carries the element the architecture places it in and the state of its coverage by a measure. Volatility is the Use-Case Model's, carried unchanged.

| Requirement | Testable | Element under test | What closes it | Coverage |
|---|---|---|---|---|
| FR-001 Unpublish news | Yes | COMP-004, COMP-006 — `INT-004 unpublish` | An unpublished item leaves the employee list and its record still exists, with the audit row carrying author and timestamp (CON-012, NFR-001) | Not measured — the entry point is on `iteration/E3` (PR #14); the store cases fail before their assertion (`Issue #16`) |
| FR-002 Assign or clear worker category | Yes | COMP-005, COMP-006 — `INT-006 assign`, `clear` | One of the four declared categories assigned or cleared; the audit row carries who and when; the link holds the AD user id and the category and nothing else (CON-001, CON-016) | Not measured — the store cases fail before their assertion (`Issue #16`); `Implementation Model#F11` records that the `[Worker categories]` entry opens no distinct state |
| FR-003 Edit published news | Yes | COMP-004, COMP-006 — `INT-004 edit` | An edit lands without republishing, its audit row carries who and when, and an unpublished item cannot be edited (`Implementation Model#F5`, closed) | Not measured — `Issue #16` |
| FR-004 View current-month clocking history | Yes | COMP-002, COMP-001 — `INT-001 ownMonth` | An employee sees their own clockings for the current month and no other employee's; a missing clock-out shows empty, not zero | Not measured — the page exists on `iteration/E3`; no measure has executed it |
| FR-005 Export monthly clocking report (CSV) | Yes — the contract is the test | COMP-003, COMP-009 — `INT-002 exportCsv`, `INT-010 monthBoundary` | The eight columns in the declared order; the Europe/Madrid month boundary; no row for a day with no clocking; ClockOut and HoursWorked empty, never zero; Corrected Y or N (CON-004, CON-008). R004 | Measure bound, not taken. The export contract is now asserted against PostgreSQL (`Implementation Model#F2` closed); those cases fail at the fixture before their assertion (`Issue #16`) |
| FR-006 Search employee directory | Yes, conditional on R001 | COMP-005, COMP-001 — `INT-005 search`, `INT-006 forUserIds` | Search by name, department or office returns the six AD fields plus the category; the six fields are read-only and no local copy exists; an employee with no category is listed with the column blank (CON-002, CON-009, CON-014) | Measure bound, not taken. An empty attribute is an AD data question, never a test failure of the read |
| FR-007 Clock in and clock out | Yes | COMP-002, COMP-008, COMP-009 — `INT-001 press`, `INT-009` | The button reflects the status; a press records the exact time and confirms; a press on a complete day is refused (CON-006); a press replayed with the same pressId records one row (R003); the response is under 1 s (NFR-002) | Measure bound, not taken. `Implementation Model#F8` is closed — the clocking card now generates the `pressId` once per press and posts it unchanged on a retry; the store cases fail before their assertion (`Issue #16`) |
| FR-008 Read and filter news | Yes | COMP-004 — `INT-003 list`, `featured` | News newest first, filtered by the four categories, the featured item in a banner when one is featured, read-only for employees | Not measured — `Issue #16`. Both category filters refuse an unparseable value with 400 (`Implementation Model#F6`, closed) |
| FR-009 Correct or insert a clocking (HR) | Yes | COMP-002, COMP-006 — `INT-001 correct`, `INT-007 append` | Only an HR session can correct or insert; the original row is never updated and never deleted; the appended record carries who, when, the previous value and a free-text reason (CON-010, NFR-001) | Measure bound, not taken — the entry point is on `iteration/E3`; the store cases fail before their assertion (`Issue #16`) |
| FR-010 Feature or unfeature news | Yes | COMP-004, COMP-008 — `INT-004 setFeatured`, `INT-009` | At most one item featured wherever the change comes from; featuring one un-features the previous; un-featuring leaves no banner; no rule features an item by itself (CON-013) | Not measured — `Issue #16` |
| FR-011 Publish news | Yes | COMP-004, COMP-006 — `INT-004 publish` | HR publishes title, body, date and one of the four categories; the publication carries author and timestamp (NFR-001) | Not measured — `Issue #16` |
| NFR-001 Audit trail | Yes — read from the database | COMP-006, COMP-008 — `INT-007 append` | Each of the five audited writes leaves its audit row; a clocking correction keeps who, when, previous value and reason; the trail is read directly from the store because no in-portal screen exists | Measure bound, not taken (R005) — the PostgreSQL service is provisioned and the cases execute with 0 Skipped; they fail at the fixture (`Issue #16`) |
| NFR-002 Performance | Yes — end-to-end measure | COMP-001, COMP-005, COMP-003 — `INT-005`, `INT-002` | Page load under 3 s and clocking response under 1 s, measured from the browser's request to the page displayed and usable, including the clocking page's script, on the corporate network | Measure bound, not taken (R006) |
| NFR-003 Availability | Yes — inside the declared window | COMP-001, COMP-008 | Portal available Monday–Friday 07:00–19:00 with fault tolerance inside the corporate network; 24/7 is not a criterion and is not tested as one | Not measured — taken in Transition on the estate Infrastructure operates |
| NFR-004 PostgreSQL 18 | Yes — declared as deployed | COMP-008 — `INT-009` | The deployed data store reports major version 18, patch level floating; no other major is accepted | Not measured: the pipeline now provisions the PostgreSQL 18 service container; the cases that would assert it fail at the fixture (`Issue #16`) |

### Testing risks — what a test can confront and what no test confronts

Rows are in the Risk List's Scoring order — the three Highest-exposure risks first: R008, R003, R005. The scores are cited from the Risk List, which owns them; no count of High risks is restated here.

| Risk | The measure that confronts it | Element under test | What closes it |
|---|---|---|---|
| R008 (P5 × I4 = 20, High) | Confronted by no test | — | The rework that landed with PR #14 and the iteration-close merge, then the five architecture measures below. A test retires it only by unblocking the measures, never by itself |
| R003 (P3 × I5 = 15, High) | A press replayed with the same pressId inside the 5-minute window records one row, including two requests in flight at once (UC-001 A1) | COMP-002, COMP-008 — `CLS-022 PressKey`, `CLS-039 PortalDataStore` | The unique key on (adUserId, workDate, pressId) holds; a test shows one row. `Implementation Model#F8` is closed — the press key now reaches the server from the clocking card; the store cases fail before their assertion (`Issue #16`) |
| R005 (P2 × I5 = 10, Significant) | Each of the five audited writes leaves its audit row, and an audit row that cannot be written rolls the write back | COMP-006 — `CLS-035 AuditedWriteService`, `INT-007` | A test per audited write finds its audit row; the rollback case leaves the audited record unchanged. `Implementation Model#F2` is closed — `NewsStore`, `CategoryLinkRepository` and the Pages layer now carry tests; those cases fail at the fixture (`Issue #16`) |
| R009 (P3 × I3 = 9, Significant) | The store cases execute in CI instead of reporting Skipped | `.github/workflows/ci.yml` — the `test` job, `postgres:18` service container, `CUBA_PORTAL_TEST_POSTGRES` | The CI `test` job provisions the service and exports the variable (`Issue #10`, `Issue #19`): CI run 52006393640 executes 135 cases with 0 Skipped. The cause is removed; what remains is `Issue #16` |
| R001 (P3 × I3 = 9, Significant, accepted under the Riskpolicy grant) | The live LDAP read exercised against the three offices | COMP-005 — `CLS-031 LdapPersonDirectory` | The attributes AD actually holds are recorded; a gap is an AD data question to STK-004, never a local copy |
| R004 (P3 × I3 = 9, Significant) | The FR-005 contract: column order, Europe/Madrid month boundary, empty-not-zero, Corrected Y or N | COMP-003, COMP-009 — `CLS-023 MonthReportService`, `CLS-025 ReportRow`, `CLS-032 CorporateClock` | The boundary and empty-not-zero tests pass against the specified contract. `Implementation Model#F2` is closed — the contract is asserted against PostgreSQL; those cases fail at the fixture (`Issue #16`) |
| R006 (P3 × I3 = 9, Significant) | The directory page load measured end to end against 3 s | COMP-001, COMP-005 — `INT-005`, `CLS-031` | The end-to-end measurement is reported in the Iteration Assessment, in Chrome or Edge on the corporate estate (CON-015) |
| R007 (P2 × I4 = 8, Moderate) | Confronted by no test | — | Queue time at the milestone, measured in the Iteration Assessment |
| R002 (P3 × I2 = 6, Moderate) | Confronted by no test | — | Adoption is measured after first release against BG-001 |

### Test infrastructure and resources

```plantuml
@startuml
skinparam componentStyle rectangle

title Test infrastructure for the architecture measures - what the repository holds, what each measure needs

package "Exists in the repository" {
  component ".github/workflows/ci.yml\njob build: windows-latest, dotnet 10.0.x\njob Test: ubuntu-latest, postgres:18 service container,\nCUBA_PORTAL_TEST_POSTGRES exported (Issue #19, Issue #10)" as CI
  component "CI job Test\ndiscovers every tests/**/*.csproj by name\nand runs dotnet run --project" as CITEST
  component "tests/ xunit.v3 MTP executables\nrun via dotnet run; VSTest path rejected\non .NET 10 SDK" as TESTS
  component "main at run 51961594495\ncommit b36ad169 - success\nthe head of main the repository reports" as RUN
  component "iteration/E3 at run 52006393640\ncommit b83e3182 - failure\n135 executed, 12 failed, 0 skipped (Issue #16)" as RUN3
  component "iteration/E3 carries PR #14\nreview 6516640719 APPROVED\nthe mechanisms reached the integration line" as PR14
}

package "Needed before a measure can be taken" {
  component "the integration fixture repaired\nPostgresTestDatabase.PrepareAsync -\nschema apply and TRUNCATE (Issue #16)" as NEED0
  component "the iteration-close PR merged and the\nbaseline tagged - PR #17, open (Issue #16)" as NEED1
  component "PostgreSQL 18 instance the tests reach\nNFR-004, major pinned, patch floats" as NEED2
  component "OIDC session against the registered\nKeycloak client, credentials held (CON-003)" as NEED3
  component "Read-only Active Directory path\nto the three offices (CON-002, R001)" as NEED4
  component "Chrome or Edge on the corporate network\nfor the NFR-002 end-to-end measure (CON-015)" as NEED5
  component "An injected time source at the\nEurope/Madrid boundary (CON-004)" as NEED6
}

CI --> CITEST : job Test, needs build
CITEST --> TESTS : discovers by name
RUN --> CI
RUN3 --> CI
PR14 --> RUN3

NEED2 --> NEED0
NEED0 --> NEED1
NEED3 --> NEED1
NEED4 --> NEED1
NEED5 --> NEED1
NEED6 --> NEED1
NEED1 --> TESTS

note right of RUN3
  The first CI run that has executed a store against
  PostgreSQL 18: the service starts, the variable is
  exported and every case runs instead of reporting
  Skipped. Twelve fail at the fixture (Issue #16).
end note
note bottom of RUN
  On main the product still serves no declared function
  (Issue #6): Program.cs blob 67c73e11 maps /healthz only
  and registers no authentication. A green build of a host
  that serves no declared function is not a quality signal
  for the mission.
end note
@enduml
```

| Resource | Why the mission needs it | Constraint it carries | Owner |
|---|---|---|---|
| CI pipeline `.github/workflows/ci.yml`, job Test | The only place a test result becomes a quality signal; runs on push and pull request across all branch families | xunit.v3 Microsoft.Testing.Platform executables run with `dotnet run`; a new project under `tests/` is picked up by the name discovery, with no manifest edit. The `build` job runs on `windows-latest`, the `test` job on `ubuntu-latest` with a `postgres:18` service container (`Issue #19`) | Integrator |
| A product entry point reaching the mechanism under test | Every architecture measure is taken against the running product, not against a class no call path reaches | The mechanisms are on `iteration/E3` through PR #14 (review 6516640719 APPROVED). `Issue #6` remains open: `main` still serves no declared function (`Program.cs` blob 67c73e11) | Implementer, Integrator |
| A working integration fixture | The store cases must reach their assertion before they can be a measure | `Issue #16` (`severity:blocker`, `integration-regression`): the schema apply and `TRUNCATE` in `PostgresTestDatabase.PrepareAsync` fail, and `PostgresClockingStoreTests` fails with them — 12 of 135 cases on CI run 52006393640 | Implementer |
| A PostgreSQL 18 service provisioned in the CI test job | The three store-held invariants and the export contract are measured against a real store inside CI, not only locally | Provisioned (`Issue #10`, `Issue #19`): `CUBA_PORTAL_TEST_POSTGRES` is exported and the integration cases execute with 0 Skipped. NFR-004 major 18, patch floats | Integrator |
| The registered Keycloak OIDC client | Every use case runs inside an authenticated session; the authorization cases need both levels (CON-011) | Client already registered, credentials with the development team (CON-003) — login testable from day one, no gate | Development team |
| A read-only Active Directory path from the test | R001 and R006 are confronted only against the real directory | Read-only; no write-back, no local copy (CON-002) | Infrastructure (STK-004) |
| A Chrome or Edge browser on the corporate network | NFR-002 is measured end to end as the employee experiences it, including the clocking page's script | CON-015, CON-007; no separate test environment is declared — the measurement is taken on the estate the portal runs on (CON-005) | Deployment Manager, Test Analyst |
| An injected time source | The Europe/Madrid month boundary of FR-005 and the midnight rule of CON-006 cannot be asserted with the wall clock | CON-004, one timezone | Designer (`CLS-032 CorporateClock`, `INT-010`) |

### Measures taken against the mission

| Measure | Risk | State | What blocks it | Stage that takes it |
|---|---|---|---|---|
| Replayed press records one row (UC-001 A1) | R003 | Not taken | `Issue #16` (`severity:blocker`, `integration-regression`): the CI run on `iteration/E3` (52006393640, `b83e3182`) executes 135 cases with 0 Skipped and fails 12 at the integration fixture — `PostgresTestDatabase.PrepareAsync` schema apply and `TRUNCATE`, and `PostgresClockingStoreTests`. The assertion the measure needs is never reached. `Implementation Model#F8` is closed: the clocking card now generates the `pressId` once per press and posts it unchanged on a retry | Tester — Architecture Test Execution, once the fixture is repaired (`Issue #16`) |
| Five audited writes, five audit rows; a failed audit row rolls the write back | R005 | Not taken | `Issue #16` — the store cases fail at the fixture before their assertion; `Implementation Model#F2` is closed (`NewsStore`, `CategoryLinkRepository` and the Pages layer now carry tests) | Tester — Architecture Test Execution |
| FR-005 export contract, month boundary, empty not zero | R004 | Not taken | `Issue #16` — the export contract is now asserted against PostgreSQL (`Implementation Model#F2` closed) and fails at the fixture | Tester — Architecture Test Execution |
| Directory page load end to end against NFR-002 | R006 | Not taken | No measurement has run: the directory entry point is on `iteration/E3` (PR #14) and the end-to-end measurement needs a corporate browser on the estate Infrastructure operates (CON-005, CON-015) | Tester — Architecture Test Execution |
| Live LDAP read across the three offices | R001 | Not taken | No live read has been exercised: the directory read is on `iteration/E3` and the read is read-only and reachable (CON-002, CON-003) | Tester — Architecture Test Execution |

No measure is recorded as passed and none as failed. A measure not taken is not a measure passed, and a case that fails in its own fixture is not a verdict on the invariant it carries. `R008` (P5 × I4 = 20, High) is the risk this outcome carries, and it is confronted by no test: it closes on the iteration-close merge and on the five measures above. The CI build on `main` is green at run 51961594495 (`b36ad169`) over a host that serves no declared function; the CI build on `iteration/E3` is red at run 52006393640 (`b83e3182`) over the mechanisms now integrated there. Neither green nor red is a measure.

## Defects and Incidents
The defect data of this section is the issue tracker, the code review and the CI signal, read this iteration. No measure has reached its assertion, so no defect has been raised by a failing measure; the records below are what the tracker and the review hold. The tracker is the authority for the state of each issue, and it is read here, never summarised. Every open issue carrying `nature:defect` is listed with its severity, its priority and its consequence for the mission.

| Source of defect data | Observed | Consequence for the mission |
|---|---|---|
| SCM issue tracker — `Issue #16`, labels `nature:defect, severity:blocker, integration-regression` | CI regression on `iteration/E3` after the PR #14 merge: the PostgreSQL 18 integration measures now execute and 12 fail — merge loop halted. CI run 52006121722 and run 52006393640, commit `b83e3182`; `CubaCorpPortal.Tests Total: 135, Errors: 0, Failed: 12, Skipped: 0`. Failure points: `PostgresTestDatabase.cs` lines 31–36 (schema apply and `TRUNCATE`), `PostgresClockingStoreTests.cs` line 94. Raised by the Integrator, Elaboration iteration 3 | **The blocker of every measure of this iteration.** It holds the five architecture measures — none can reach its assertion — and the iteration-close PR #17 with the baseline tag |
| SCM issue tracker — `Issue #6`, labels `change-request, nature:defect, severity:blocker, priority:critical, impact:cross-cutting, cr:approved, assigned:implementer` | The architectural prototype on `main` serves no declared function: `Program.cs` (blob 67c73e11) maps `/healthz` only and registers no authentication; `Pages/Index.cshtml.cs` (blob 472cd8fd) has an empty `OnGet()`. Raised by the Tester, Elaboration iteration 1 | The mechanisms are now on `iteration/E3` through PR #14 (review 6516640719 APPROVED), so the measures have a subject there; `main` still serves no declared function and `Issue #6` closes when the iteration-close PR is merged |
| SCM issue tracker — `Issue #13`, labels `change-request, severity:major, nature:defect, impact:local, cr:logged, priority:high` | PR #1 targets the superseded workspace `iteration/E1`, so an approved rework would not reach the iteration-close PR. Raised by the Integrator, Elaboration iteration 2 | Superseded in practice: PR #14 was cut from `iteration/E3` and merged there, with a supersession comment on PR #1. No measure turns on it; it stays open in the tracker |
| SCM issue tracker — `Issue #19`, labels `change-request, nature:defect, severity:minor, impact:architectural, needs-architect-review` | The CI `test` job moved from `windows-latest` to `ubuntu-latest` to get the approved `postgres:18` service container — GitHub Actions service containers run on Linux runners only. Raised by the Integrator, Elaboration iteration 3; architect decision appended: alternative 1 accepted, `build` job stays on `windows-latest` | No measure at risk: the decision is recorded in SAD §Implementation View (test host row) and §Deployment View; CON-005 is untouched (a CI runner is not a deployment node) |
| SCM issue tracker — `Issue #10`, labels `change-request, nature:defect, impact:local, severity:minor, priority:high, cr:approved, assigned:integrator` | A PostgreSQL 18 service is provisioned in the CI `test` job and `CUBA_PORTAL_TEST_POSTGRES` is exported. Raised by the Integrator, Elaboration iteration 2; executed on `iteration/E3` | The cause of R009 is removed: CI run 52006393640 executes 135 cases with 0 Skipped. What remains is `Issue #16`, which this change exposed |
| SCM issue tracker — `Issue #12`, labels `change-request, nature:defect, impact:local, severity:minor, priority:low, cr:approved, assigned:configuration-manager` | Record the inert stray path whose directory name begins with a space in `docs/BRANCHING_STRATEGY.md` §1 and §5; CCB decision: approved | No measure at risk. A repository record only |
| SCM issue tracker — `Issue #4`, labels `change-request, nature:defect, impact:local, severity:minor, priority:low, cr:approved, assigned:integrator` | A malformed commit wrote three stray paths to `main`; two are removed, the third is inert and cannot be removed by `scm_delete_files`. CCB decision: approved | No consequence for a measure: no workflow reads the stray paths and no test depends on them |
| SCM issue tracker — `Issue #18`, labels `change-request, nature:defect, impact:local, severity:minor` | The component diagram in PR #17's body closes with the malformed delimiter `@endenduml`. Raised by the Integrator, Elaboration iteration 3, iteration close | No measure at risk. It concerns the diagram-led body the Architecture Baseline Gate reads on the iteration-close PR — corrected at the next close resubmission |
| SCM issue tracker — `Issue #20`, labels `change-request, nature:defect, impact:local, severity:minor` | Record of stray paths and two checkout-broken CI runs on `iteration/E3` while the `Issue #10` change was written — all removed, branch tree clean. Raised by the Integrator, Elaboration iteration 3 | No measure at risk. The two red runs are not a defect of the product or of the CI configuration; the tree is clean |
| SCM issue tracker — `Issue #11`, labels `change-request, nature:defect, impact:local, severity:minor, priority:high, cr:approved, assigned:integrator, self-audit, process-defect` | Self-audit: the Integrator merged PR #8 with review state NONE. CCB decision: approved, `assigned:integrator` | Process defect; no measure turns on it. It binds the next merge — the iteration-close PR must carry an APPROVED review state recorded |
| SCM issue tracker — `Issue #15`, labels `self-audit, process-defect, nature:defect` | Self-audit: the Code Reviewer listed three pull requests in scope and left PR #1 and PR #9 without a terminal decision. Elaboration iteration 3 | Process record, a product defect of no kind; no measure turns on it. The Change Control Manager triages |
| SCM issue tracker — `Issue #5`, labels `iteration-close` | The Elaboration 1 iteration close: the close PR was refused because no commit reached `iteration/E1`. Carries no `nature:defect` label | No executable architecture reached the integration line in Elaboration 1. Listed because it is the open iteration-close record; it is not a `nature:defect` issue |
| CI build of this project — `.github/workflows/ci.yml` | `main` at run 51961594495, commit `b36ad169`, success — the head of `main` the repository reports. `iteration/E3` at run 52006393640, commit `b83e3182`, failure: 135 executed, 12 failed, 0 skipped (`Issue #16`). The build under test of `Issue #6` is `main` at run 51941776330, commit `db667416`, success | The build-and-test route is live and the store cases now execute in CI with none Skipped. A green build of `main` over a host that serves no declared function is not a quality signal for the mission; the red of `iteration/E3` is the fixture path, not a failed measure |
| Code review — `Implementation Model#F11`, `#F13`, `#F10`, `#F12` | `#11` (Minor, `contained-defect`): the `[Worker categories]` sidebar entry passes `manage=true`, which `DirectoryModel` binds and never reads. `#13` (Minor, `contained-defect`): the error middleware answers 400 for every `InvalidOperationException`, including platform faults. `#10` (Info, re-recorded): the PostgreSQL integration cases skip in CI until a service is provisioned — now provisioned (`Issue #10`, `Issue #19`). `#12` (Info): the composition root is never built by a test. `Implementation Model#F2`, `#F8` and `#9` are closed as Resolved (PR #14, review 6516640719 APPROVED) | `#11` and `#13` bear on FR-002's screen state and on error mapping, neither on a measure; `#12` and `#10` are observations carried to the Implementer, the Integrator and the Deployment Manager |
| Test execution results | None reached its assertion: no measure of the architecture milestone has executed | No pass rate, no defect density and no coverage figure is claimed for this iteration |

### What the review findings mean for the measures

The measures below are the ones the mission binds; the finding and the tracker record that block each are the evidence the mission rests on.

| Measure | What blocks it | What re-opens it |
|---|---|---|
| Replayed press records one row (R003) | `Issue #16` — 12 of 135 cases fail at the integration fixture before their assertion; the press key is no longer a blocker (`Implementation Model#F8` closed: the clocking card generates the `pressId` per press and posts it unchanged on a retry) | The fixture repaired (`Issue #16`), then a test asserting one row for a replayed pressId against PostgreSQL 18 in CI |
| Audited write rollback (R005) | `Issue #16` — the store cases fail at the fixture before their assertion; `Implementation Model#F2` is closed (`NewsStore`, `CategoryLinkRepository` and the Pages layer now carry tests) | The fixture repaired, then a test that an audit row failing to write leaves the audited record unchanged, over a path the product takes |
| Export contract (R004) | `Issue #16` — the export contract is asserted against PostgreSQL (`Implementation Model#F2` closed) and fails at the fixture | The fixture repaired, then a contract test on the CSV text against PostgreSQL 18 |
| Directory page load (R006) | No measurement has run: the directory entry point is on `iteration/E3` (PR #14); the measurement needs a corporate browser on the estate Infrastructure operates (CON-005, CON-015) | An end-to-end measurement in Chrome or Edge against the running portal |
| Live LDAP read (R001) | No live read has been exercised: the directory read is on `iteration/E3`; the read is read-only and reachable (CON-002, CON-003) | The live read exercised across the three offices |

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

Regression is mandatory in every iteration: the set is every test the suite holds, and the CI job Test runs every test project on every push and pull request on all five branch families, so a regression is visible on the branch that caused it. One regression is observed this iteration: the twelve PostgreSQL integration cases that reported Skipped now execute and fail at the integration fixture (`Issue #16`, CI run 52006393640 on `iteration/E3`). No measure of the architecture milestone is among them — the failing cases are the fixtures the measures depend on.

## Conclusions
| Question the milestone asks | Answer | Basis |
|---|---|---|
| Is the Evaluation Mission for this iteration met? | No — not met. Every one of the five architecture measures is bound, with its threshold and its element, and none has reached its assertion: the mechanisms are on `iteration/E3` through PR #14, and the PostgreSQL integration cases fail at the fixture (`Issue #16`). | Test Scope — Evaluation Mission; Test Summary — Measures taken against the mission |
| Is the architecture proven? | No. The baseline names a mechanism per risk and the design fixes the class and the interface contract, but a mechanism named is not a risk retired and neither is a mechanism integrated. R003, R005, R004, R006 and R001 stay open in the Risk List with the stage that takes each measure, and R008 (P5 × I4 = 20, High) is the risk this outcome carries. | Test Summary — Testing risks; Risk List — Risk score movement |
| Is the system ready to deploy? | Not asked of this iteration: no use case is delivered in Elaboration and no measure has executed. No quality claim is made about the product. | Iteration Plan — Iteration Objectives |
| Is anything blocking the measures? | Yes, and it is named: `Issue #16` (`severity:blocker`, `integration-regression`) — on `iteration/E3` the PostgreSQL integration cases execute and 12 of 135 fail at the integration fixture (`PostgresTestDatabase.PrepareAsync` schema apply and `TRUNCATE`), so no store measure reaches its assertion. `Issue #6` (`severity:blocker`, `priority:critical`, `assigned:implementer`) remains open for `main`, which still serves no declared function; the iteration-close PR #17 waits on `Issue #16`. On the code, `Implementation Model#F11` and `#F13` stand as Minor; `Implementation Model#F2`, `#F8` and `#9` are closed (PR #14, review 6516640719 APPROVED). None is a stakeholder gate: CON-003 keeps the OIDC credentials with the development team and the AD read is read-only (CON-002) | Defects and Incidents; Test Summary — Measures taken against the mission |
| What does the LCA milestone act on? | The mission as stated, the five acceptance thresholds, the test configurations and resources the measures need, and the recorded verdict that no measure is taken — with `Issue #16`, `Issue #6`, `Issue #10`, `Issue #19`, `Implementation Model#F11` and `#F13` as the evidence for why | Test Scope; Test Summary; Defects and Incidents |

The order the measures enter is the confrontation order the Iteration Plan and the Software Architecture Document's Use-Case View fix: **R003** (P3 × I5 = 15, High; UC-001, COMP-002) → **R006, R001** (UC-010, COMP-005) → **R004** (UC-003, COMP-003) → **R005** (UC-004, COMP-006). It is the architectural stage sequence and not exposure order; the Risk List owns the scores and carries three Highest-exposure risks at this milestone — R008 (P5 × I4 = 20, High), R003 (P3 × I5 = 15, High) and R005 (P2 × I5 = 10, Significant) — with R009 (P3 × I3 = 9, Significant) raised at the Elaboration 2 close. R008 is confronted by no test: it closes on the iteration-close merge and on the five measures above. No clocking write, no directory read, no export and no audited write is implemented ahead of the measure that confirms its decision.

Recommendation to the LCA milestone review: hold the mission as the test scope of the phase, record the architecture as baselined but not proven, and carry the five measures into the next Test stage with the repair of the integration fixture (`Issue #16`) as their precondition. A risk is re-scored on its measure and on nothing else.
