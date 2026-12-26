## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Iteration Objectives Reached
Elaboration iteration 1 is the first of the two iterations the phase plans. It confronts the architectural risks the Inception baseline named and produces the architecture baseline, the design and the executable architecture the Construction iterations build against. Two of the phase's four objectives are met and two are not.

```plantuml
@startuml
title Iteration objectives reached - Elaboration iteration 1: each objective and the evidence that closes it

hide empty members
skinparam classAttributeIconSize 0

package "Objectives the phase planned" {
  class "Establish Architecture Baseline\nnot met" as O1 <<objective>>
  class "Address High-Risk Elements\nnot met" as O2 <<objective>>
  class "Refine Requirements\nmet" as O3 <<objective>>
  class "Develop Detailed Plan\nmet" as O4 <<objective>>
}

package "Evidence delivered in the iteration" {
  class "Software Architecture Document\nnine elements, ten named interfaces, ADRs, views" as E_SAD <<artifact>>
  class "Design Model\nCLS, INT-001 - INT-010, TBL-001 - TBL-004" as E_DM <<artifact>>
  class "Use-Case Model\nUC-001 - UC-011 specified, one per declared FR" as E_UCM <<artifact>>
  class "Supplementary Specification\nNFR thresholds with their unit of measure" as E_SS <<artifact>>
  class "Test Case\none bound to each of the five measures" as E_TC <<artifact>>
  class "Implementation Model\nPR #1 - under change request, Issue #6" as E_IM <<artifact>>
  class "Test Evaluation Summary\nfive measures bound, none taken" as E_TES <<artifact>>
  class "Iteration Plan\nroadmap, fine plan, exit criteria E1 - E11" as E_IP <<artifact>>
  class "Risk List\nre-scored at this close, R008 raised" as E_RL <<artifact>>
  class "Review Record\nImplementation Model#F1 - #F7" as E_RR <<artifact>>
}

O1 --> E_SAD
O1 --> E_DM
O1 --> E_IM
O2 --> E_TC
O2 --> E_TES
O2 --> E_RL
O3 --> E_UCM
O3 --> E_SS
O4 --> E_IP
O4 --> E_RL
E_IM --> E_RR

note bottom of O1
  Baselined on the documents only. The executable architecture did
  not reach the integration line: PR #1 is under change request,
  the iteration-close PR iteration/E1 -> main was refused (Issue #5),
  and no baseline is tagged. Exit criteria E3 and E7 are not met.
end note

note bottom of O2
  Every one of the five architecture measures is recorded NOT TAKEN
  in the Test Evaluation Summary. A design mechanism named is not
  a risk retired: R003, R005, R004, R006 and R001 stay at the score
  they held, and R008 is raised at this close.
end note
@enduml
```

| Objective | Verdict | Evidence |
|---|---|---|
| Establish Architecture Baseline | Not met | The Software Architecture Document carries nine elements behind ten named interfaces, the architecture decisions and the five views, and the Design Model carries the design classes, the interface contracts and the four stored records. The criterion the plan set closes this objective on the Architecture Baseline Gate verdict on the iteration-close PR; that PR was refused, `iteration/E1` carries no commit ahead of `main` (Issue #5), and no verdict exists. The build of this project is green on `main` (run 51941776330, commit `db667416066f23d71161a748e0a7b2cebdc4865b`) against a host that serves no declared function. |
| Address High-Risk Elements | Not met | Every one of the five architecture measures is recorded not taken in the Test Evaluation Summary: no product path reaches the mechanism under test (`Implementation Model#F3`, `#F4`), and the store and the entry points carry no test of their own (`Implementation Model#F2`). R003, R005, R004, R006 and R001 stay at the score they held; the iteration retired no risk, and R008 is raised at this close. |
| Refine Requirements | Met | Use-Case Model — all eleven use cases specified: trigger, precondition, postcondition, numbered main flow, the alternative and exception path tables, the rules the flow carries and the acceptance criteria, each tracing to its declared FR; the screen inventory and the eleven UI interaction flows. Supplementary Specification — the NFR-002 thresholds stated end to end with their unit of measure, the availability window of NFR-003 bounded to its declared hours, the NFR-004 pin bounded to the major version. |
| Develop Detailed Plan | Met | Iteration Plan — the coarse roadmap with the milestone sequence, the agent role profile and the Construction schedule baselined; this iteration's fine plan with the critical chain, twenty-two work items with owners and exit criteria, the confrontation order and the rule it follows; the next iteration's entry boundary. Risk List — re-scored at this close, with R008 raised and its mitigation, contingency and trigger. |

### The seven objectives the Iteration Plan stated

| # | Objective the plan stated | Verdict | Evidence |
|---|---|---|---|
| 1 | Confront the one High risk at design level (R003) | Met | Design Model — the press key `CLS-022`, the store unique index `ux_clocking_press`, `INT-001 press` returning the stored row; a Test Case bound to UC-001 A1. The measure itself is not taken (see objective 2). |
| 2 | Confront the four Significant technical risks by a design decision and a measure | Not met | The decision per risk is in the Design Model (D3, D4, D5) and a Test Case is bound to each; the measure is not taken for any of the four. |
| 3 | Detail all eleven declared use cases to the depth a Construction team builds from | Met | Use-Case Model — the eleven use-case specifications; Supplementary Specification — the NFR thresholds |
| 4 | Baseline the architecture | Not met | The Architecture Baseline Gate on the iteration-close PR did not run; the iteration-close PR was refused (Issue #5) |
| 5 | Put the executable architecture in the SCM | Not met | PR #1 is under change request (Issue #6) with four Major findings of the Code Reviewer lens open against it (`Implementation Model#F1` – `#F4`); `iteration/E1` is identical to `main` |
| 6 | Close what the LCO milestone left | Not met | `Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded |
| 7 | Keep this plan and the risk record current against what the iteration proves | Met | Risk List — Risk score movement and the R008 entry; Iteration Plan — Evaluation Criteria and the confrontation order restated by the rule it follows |

No use case is delivered to an employee in this iteration: Elaboration produces the architecture baseline, the design and the executable architecture, not a released slice of the portal.

## Adherence to Plan

Variance is what the plan committed against what the iteration delivered. Two variances are recorded, each with its root cause and the adjustment it forces in Elaboration 1.

| # | What the plan committed | What the iteration delivered | Root cause | Status |
|---|---|---|---|---|
| V1 | Work item 6: "Test Evaluation Summary — only once there is something to record … Nothing to record in Inception: no test has run. Not written this iteration, and no exit criterion names it." Exit criterion E8 asserted the artifact would be absent. | The Test Evaluation Summary exists (20797 characters): the Evaluation Mission for Inception 1, a testability verdict per declared requirement, the risk-to-test binding for R001, R003, R004, R005, R006, the test infrastructure and the defect route. No test executed, and the artifact says so. | The stage reads "Test Evaluation Summary (only once there is something to record)". The Test Manager judged the Evaluation Mission — testability, the risk-to-test binding, the infrastructure — to be something to record in an iteration that runs no test. | Recorded; E8 not met as written (see Results Relative to Evaluation Criteria) |
| V2 | Exit criteria E2, E6, E7 carried a status column fixed at the moment the plan was written (E2 "Pending — the Software Architect's stage is still to run"; E6 "Partly evidenced"; E7 "Pending"). | All three are evidenced at the close: the SAD exists, the Development Case registers every tool reference with its owner, and this assessment is written. | The plan's status column is a plan-time snapshot by construction; the record of outcome is this assessment. | Resolved by this record; no plan change required |

No variance in scope: 11 declared FRs, 16 constraints, 4 NFR thresholds and 3 business goals are all carried, and no element outside the declared scope appears in any artifact. No declared scope was cut or deferred. No change request exists in the ledger, so no scope question was decided by change this iteration.

### Measurement taken this iteration

Both currencies are reported apart and never summed: agent work in tokens and elapsed agent time, the human gate in days of queue time. Each figure states the goal it answers and the decision it enables.

```plantuml
@startuml
title Measurement with purpose - Inception iteration 1: each figure, the goal it answers, the decision it enables

hide empty members
skinparam classAttributeIconSize 0

package "Measurements taken this iteration" {
  class "Token spend\n14656935 tokens" as M_SPEND <<measure>>
  class "Agent elapsed time\n0:36:46.6272655" as M_AGENT <<measure>>
  class "Human queue time\n0:00:00 - approval gate not yet reached" as M_QUEUE <<measure>>
  class "Agent invocations 13\nuser interactions 13" as M_INV <<measure>>
  class "Artifacts delivered 8\n180018 characters, measured sizes" as M_ART <<measure>>
}

package "The goal each figure answers" {
  class "Forecast Elaboration 1 spend\nfrom the first measured actual" as G1 <<goal>>
  class "Bound the human gate\nas R007, never estimate it" as G2 <<goal>>
  class "Judge whether the run stayed inside\nthe process the Development Case tailors" as G3 <<goal>>
  class "Judge whether the live artifact surface\nstays worth the cost of being re-read" as G4 <<goal>>
}

package "The decision it enables" {
  class "No forecast was written before\nthis phase closed. From here the\nmeasured actual replaces any\nassumed share" as D1 <<decision>>
  class "R007 stays Moderate at the\n14-day ceiling; gate queue time\nis measured when reached" as D2 <<decision>>
  class "Elaboration 1 opens in the\ndiscipline order the process\nruns, roles as the Development\nCase tailors them" as D3 <<decision>>
  class "Eight artifacts is the surface\nElaboration re-reads each iteration\n- noted, no threshold from one iteration" as D4 <<decision>>
}

M_SPEND --> G1
M_AGENT --> G1
G1 --> D1
M_QUEUE --> G2
G2 --> D2
M_INV --> G3
M_ART --> G3
G3 --> D3
M_ART --> G4
G4 --> D4

note bottom of M_QUEUE
  Waiting is not working. Human queue time is reported apart from
  agent time and never added to it. It excludes the end-of-iteration
  approval gate, which this iteration has not reached.
end note

note bottom of M_SPEND
  No token budget is declared for this project: this is a measured
  actual of a phase, not a ceiling. Nothing is cut or deferred to fit it.
  No velocity figure is derived from it.
end note
@enduml
```

| Metric | Primitive measure | Goal — the decision it enables |
|---|---|---|
| Spend of the phase | 14656935 tokens | Forecast Elaboration 1 from the first measured actual of a closed phase. No forecast existed before this phase closed, and none is invented. |
| Agent elapsed time | 0:36:46.6272655 | Compare the clock the sequential discipline order costs against the tokens it spends when placing work in parallel later. |
| Human queue time at the gate | 0:00:00; the end-of-iteration approval gate is excluded and not measured | Bound the human gate as R007 at the 14-day ceiling. This is queue time, not work; it is never added to agent time. |
| Agent invocations, user interactions | 13 and 13 | Judge whether the iteration ran on the process the Development Case tailors — one turn per role stage, no stage reworked. |
| Artifacts and their surface | 8 artifacts, 180018 characters; the SAD alone 45019, the Development Case 24061, the Iteration Plan 21790 | Judge whether the live artifact surface stays worth the cost of being re-read every phase (DC §8.1). Eight artifacts is the surface Elaboration re-reads; one iteration sets no threshold. |

No token budget is declared for this project. No figure above is a ceiling, and no declared scope was cut or deferred against one.

### Adjustments for Elaboration 1

| # | Adjustment | Owner |
|---|---|---|
| A1 | The Iteration Plan's work-item list names the Test Evaluation Summary — the Evaluation Mission — as an expected deliverable of the Test Manager's stage at every iteration close; exit criterion E8 is rewritten to say that an artifact whose condition is unmet is absent, and the summary is no longer named as unwritten. | Project Manager |
| A2 | Elaboration 1 opens with the idempotency decision of R003 in the Design Model, on the SAD's ADR as input and not as answer: the key is fixed in the design and a test shows one row for a replayed press, before any clocking code exists. | Designer, then Tester |
| A3 | Elaboration 1's fine plan carries the confrontation order the SAD's Use-Case View states — R003 (UC-001), the directory read path (UC-010, R001 and R006), the export contract (UC-003, R004), the audited write (UC-004, R005). | Software Architect, Project Manager |
| A4 | The Process Engineer re-evaluates the six OPTIONAL triggers at the open of Elaboration 1; the Architectural Proof-of-Concept condition is the one that can newly hold, with R001 as its candidate. | Process Engineer |
| A5 | The artifact surface is reported at every iteration close: eight artifacts and 180018 characters at this one, with the SAD the largest. Elaboration adds the Design Model, the detailed use cases and the test cases to that surface. No threshold is set from one iteration; the Process Engineer reviews the tailoring against the trend. | Project Manager, Process Engineer |
| A6 | The measurement of R007 starts at the LCO milestone review that follows: the queue time of the stakeholder's single confirmation is reported in the Elaboration 1 assessment, apart from agent time. | Project Manager |

## Use Cases and Scenarios Implemented

No use case is implemented in Inception, as the Iteration Plan states: this iteration delivers the baseline the milestone is judged on, not a working slice of the portal. No use case has executable code or a passing test.

| UC | Name | State at this close |
|---|---|---|
| UC-001 | Clock in / Clock out | Detailed in the Use-Case Model with flows A1 (offline retry), A2 (pair complete), A3 (open at midnight); realized on the candidate architecture in the SAD's Use-Case View — the retried press records one row |
| UC-003 | Export monthly clocking report (CSV) | Detailed; the eight-column contract, the Europe/Madrid boundary and the empty-not-zero rule carried in the specification |
| UC-010 | Search employee directory | Detailed; realized on the candidate architecture in the SAD's Use-Case View — the live LDAP read inside the page-load budget |
| UC-002, UC-004 – UC-009, UC-011 | remaining eight | Surveyed in the Use-Case Model (actor, priority, volatility, source FR); detailed in Elaboration |

Eleven declared requirements, eleven use cases, none implemented, none dropped.

## Results Relative to Evaluation Criteria

One line per exit criterion the Iteration Plan carried.

| Criterion | Result | Evidence |
|---|---|---|
| E1 — Stakeholders agree the scope: every declared FR realised by a use case, nothing in the model outside the declared scope | Met | Use-Case Model survey (UC-001 – UC-011, each sourced to FR-001 – FR-011) and its traceability table; Vision "Not in scope" carrying the declared exclusions |
| E2 — The project is viable: a candidate architecture exists that satisfies CON-002, CON-003, CON-005, CON-016, NFR-002 and NFR-004 | Met | SAD — the ADR on the person boundary (CON-002, CON-016), on OIDC delegation to the existing Keycloak (CON-003), on one .NET application on the estate (CON-005), on PostgreSQL 18 read through Npgsql (NFR-004), and the Size and Performance section on NFR-002; the Logical View's nine components |
| E3 — Initial risks are identified and classified: every registered risk scored on the IARI scale, its magnitude its exposure's band, strategy, mitigation and contingency recorded | Met | Risk List — Scoring record (R001 – R007), Risk Mitigation and Contingency |
| E4 — Every accepted Significant risk carries the stakeholder's grant | Met | Risk List — R001, accepted under the Riskpolicy grant recorded for STK-003; R003 – R006 are avoided and need no grant |
| E5 — Every declared constraint and NFR threshold is captured with its identifier | Met | Supplementary Specification — Functionality and Design Constraints; Vision constraints table (CON-001 – CON-016, NFR-001 – NFR-004) |
| E6 — The process that governs the work is recorded, and the tool references are named with their owners | Met | Development Case — Tailoring Overview, Disciplines and Intensity, Optional Artifact Triggers, Guidelines and Procedures; the tool reference table names each path with its owner. The three repository documents named there are the repository's and are not read by this role: this row attests the Development Case's register of them, and the Reviewer lens reads their content |
| E7 — The iteration closed with its own record, written before the milestone review reads it | Met | This Iteration Assessment, written after the Integrator's build and before the milestone review that reads it |
| E8 — Every plan item with no work to record (Test Evaluation Summary, Change Request) is absent because its condition is unmet, not missing | Not met | The Change Request item holds — no change request exists. The Test Evaluation Summary was delivered (variance V1): the plan's statement that it would not be written is overturned by the delivery. Root cause and the correction in Elaboration 1 recorded in Adherence to Plan, V1 and A1 |

```plantuml
@startuml
title Iteration Assessment - Inception iteration 1: the stretches as they ran, and the evidence each left

start
partition "Stretch 1 - Environment (High)" {
  :Process Engineer;
  :Development Case delivered - the project's tailoring recorded;
}
partition "Stretch 2 - Requirements (Critical)" {
  :System Analyst;
  :Vision, Use-Case Model, Supplementary Specification delivered;
}
partition "Stretch 3 - Project Management (High)" {
  :Project Manager;
  :Iteration Plan, Risk List delivered;
}
partition "Stretch 4 - Analysis & Design (Medium)" {
  :Software Architect;
  :Software Architecture Document delivered - candidate architecture;
}
partition "Stretch 5 - Implementation (Medium)" {
  :Integrator;
  :build environment in the SCM - pipeline .github/workflows/ci.yml,
  run 51853637796 success on main;
}
partition "Stretch 6 - Test (Low)" {
  :Test Manager;
  :Test Evaluation Summary delivered - the Evaluation Mission and
  one testability verdict per declared requirement, no test executed;
  note right
    Committed as "only once there is something to record".
    What the stage recorded is the Evaluation Mission.
    Recorded as variance V1 in Adherence to Plan.
  end note
}
partition "Stretch 7 - Deployment; Configuration & Change Management" {
  :Deployment Manager - the deployment strategy document;
  :Configuration Manager - the branching strategy document;
  :Change Control Manager - no change request exists, no entry;
}
partition "Iteration close - Project Manager" {
  :judge each exit criterion of the Iteration Plan against the evidence;
  :re-score R001 - R007 against what the iteration proved;
  :write this Iteration Assessment;
  note right
    The milestone is not declared here. This record does not
    gate the phase: the milestone review that follows reads it.
  end note
}
partition "LCO milestone review - not yet run" {
  :Reviewer, Business Reviewer, Management Reviewer, Review Coordinator;
  :Management Reviewer asks STK-003 once;
  note right
    Human gate: queue time in days, measured apart from agent
    time, ceiling 14 days, then the process suspends (R007).
  end note
}
stop
@enduml
```

## Test Results

No test of the portal's requirements has executed in this iteration and no defect has been raised. The route a test enters exists and is green.

| Item | Observation | Consequence |
|---|---|---|
| Test execution | None. The Test Evaluation Summary states that no test executed and claims no pass rate, no defect count and no coverage figure. | No quality claim is made about the product; the LCO milestone judges the test effort's viability, not a delivered increment. |
| Testability | 15 declared requirements (FR-001 – FR-011, NFR-001 – NFR-004) carry a testability verdict in the Test Evaluation Summary; all 15 are testable, FR-006 conditionally on R001. | Every declared requirement has the evidence named that would close it and the component it exercises. |
| Risk-to-test binding | R003, R004, R005, R006 and R001 are each bound to a named test and to the component under test; R002 and R007 are bound to no test. | Elaboration 1 opens with the five risk-confronting tests named, R003 first. |
| Build and CI | `.github/workflows/ci.yml`, run 51853637796 on `main` at commit `887ec5ac88822f5bf0d02f8e3131fe39ae803696` — success; and the pipeline declared by the Integrator from run 51852932669, success at `642458897323a1d3d8c084c1d13e5a89abe50474` on `main`. | The build-and-test route works before the first use-case test exists; no CI change is requested to run one. |
| Regression set | No test exists yet, so no regression set is claimed. | The Regression obligation is stated in the Test Evaluation Summary: every test the suite holds, re-run each iteration. |
| Findings open at this assessment | None. `read_artifact_findings` returned no finding on any artifact. | Nothing open to rework here; the milestone review re-inspects every artifact and records its own. |

## External Changes

| Item | Change this iteration | Effect on the plan |
|---|---|---|
| Change Request ledger | No change request exists — the Change Control Manager wrote no entry, and the ledger artifact is not created until a change request exists. | None; no declared scope was changed, cut or deferred. |
| Stakeholder decisions | No question was put to the stakeholder this iteration beyond the declared scope: no `[SCOPE_QUESTION]` and no consequential `[ASSUMPTION]` was raised by any role. | The stakeholder's single confirmation of the LCO milestone has not yet been asked. The Management Reviewer asks it at the milestone review that follows. |
| Active Directory and Keycloak | No change. Both remain operated by Infrastructure (STK-004); no request was raised to them and none is queued. | The OIDC client's credentials are with the development team and the AD read path is read-only; Elaboration 1 needs neither a gate nor a queue (CON-003, CON-002). |
| Mandatory design input | No change: `docs/inputs/employee-portal-design.html` stands as the authoritative input for the UI visual layer. | No departure from it is claimed by any artifact. |
| Environment | The build pipeline is live on `main` and green (run 51853637796). | Elaboration 1 pushes its first test into a route that already runs. |

## Rework Required

Findings open against the artifacts of this iteration at this assessment: **none**. The milestone review that follows re-inspects every artifact; a finding it records belongs to that lens and its closure to the same lens.

| Finding | Artifact | Owner | Level |
|---|---|---|---|
| — | — | — | No finding is open at this assessment |

Not a finding, carried into Elaboration 1 as the adjustments above: V1 and E8 — the Test Evaluation Summary was delivered where the plan said it would be absent (correction A1, owner Project Manager); and R003, the one High risk, stays open and is the first thing Elaboration 1 confronts (A2, owner Designer).
