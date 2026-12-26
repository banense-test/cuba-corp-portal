## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Iteration Objectives Reached
Elaboration iteration 3 is the third and last of the iterations the phase planned, and the iteration R008's contingency holds. It carried R008's avoidance — the residual rework of PR #1 — and the rework reached the integration line. It produced no recorded measure: the first CI run that executes the store fails twelve cases at their own fixture. Two of the phase's four objectives are met and two are not.

```plantuml
@startuml
title Iteration objectives reached - Elaboration iteration 3: each objective and the evidence that closes it

hide empty members
skinparam classAttributeIconSize 0

package "Objectives the phase planned" {
  class "Establish Architecture Baseline\nnot met" as O1 <<objective>>
  class "Address High-Risk Elements\nnot met" as O2 <<objective>>
  class "Refine Requirements\nmet" as O3 <<objective>>
  class "Develop Detailed Plan\nmet" as O4 <<objective>>
}

package "Evidence read at this close" {
  class "Implementation Model\nPR #14 merged into iteration/E3\nreview 6516640719 APPROVED\n9 of 9 SAD modules inspected" as E_IM <<artifact>>
  class "Test Evaluation Summary\nfive measures bound, none taken\nIssue #16, Issue #21" as E_TES <<artifact>>
  class "Change Request\nIssue #16, #21, #6, #10, #18,\n#4, #15, #12 open" as E_CR <<artifact>>
  class "Use-Case Model\nUC-001 - UC-011, one per FR" as E_UCM <<artifact>>
  class "Iteration Plan\nroadmap, Elaboration 3 fine plan,\nexit criteria E1 - E10" as E_IP <<artifact>>
  class "Risk List\nR009 retired on the removed cause\nR008 held at P5 x I4 = 20" as E_RL <<artifact>>
}

O1 --> E_IM
O1 --> E_CR
O2 --> E_TES
O2 --> E_RL
O3 --> E_UCM
O4 --> E_IP
O4 --> E_RL

note bottom of O1
  The mechanisms are on the integration line through PR #14.
  The baseline is not certified: the iteration-close PR #17
  (iteration/E3 -> main) is open and held on Issue #16, no
  Architecture Baseline Gate verdict is recorded and
  Implementation Model#F1 stands open.
end note

note bottom of O2
  None of the five architecture measures reached its assertion:
  CI run 52006393640 executes 135 cases with 0 Skipped and
  12 failed at the integration fixture. A mechanism integrated
  is not a risk retired.
end note
@enduml
```

| Objective | Verdict | Evidence |
|---|---|---|
| Establish Architecture Baseline | Not met | The Software Architecture Document holds nine components behind ten named interfaces, the architecture decisions and the views, and the Design Model the design classes, the interface contracts and the four stored records. The mechanisms reached the integration line: `PR #14` (`feature/E3-R003-clocking-press` → `iteration/E3`) merged with review 6516640719 APPROVED, 9 of 9 SAD modules inspected. The baseline is not certified: the iteration-close `PR #17` (`iteration/E3` → `main`) is open and held on `Issue #16`, no Architecture Baseline Gate verdict is recorded, no baseline is tagged, and the six-project layout stays deferred (`Implementation Model#F1`) |
| Address High-Risk Elements | Not met | Test Evaluation Summary — all five architecture measures are bound with their acceptance thresholds and none reached its assertion: CI run 52006393640 on `iteration/E3`, commit `b83e3182`, executes 135 cases with 0 Skipped and 12 failed at the integration fixture (`Issue #16`, `Issue #21`). The mechanisms are on the product path (`Implementation Model#F8` and `#F2` closed; the pressId generated once per press and posted unchanged, the store, Pages-layer and export tests against PostgreSQL 18). A mechanism integrated is not a risk retired: Risk List — R009 retired on the removed cause; R008 held at P5 × I4 = 20; R003, R005, R004, R006 and R001 hold the score they held |
| Refine Requirements | Met | Use-Case Model — the eleven use-case specifications, each sourced to its declared FR, and the screen inventory; the two `Realizes` links SEQ-002 → UC-003 and SEQ-008 → UC-002 read on the trace graph without the SUSPECT flag, and `Use-Case Model#F2` stands open in the ledger for the System Analyst's closure. Supplementary Specification — the NFR-002 thresholds end to end with their unit of measure, NFR-003 bounded to its declared hours, NFR-004 pinned to the major version with the patch floating |
| Develop Detailed Plan | Met | Iteration Plan — the coarse roadmap holding three Elaboration iterations, this iteration's critical chain, the confrontation order and the rule it follows, exit criteria E1 – E10, and the boundary fixed for the next iteration. Risk List — re-scored at this close on the record: R009 retired, R008 held, no other risk moved |

### The seven objectives the Iteration Plan stated

Four of the seven objectives are met (2, 5, 6, 7) and three are not met (1, 3, 4).

| # | Objective the plan stated | Verdict | Evidence |
|---|---|---|---|
| 1 | Retire the residual rework of PR #1 and get it merged | Not met | The rework landed and merged: `PR #14` cut from `iteration/E3` merged with review 6516640719 APPROVED, closing `Implementation Model#F8` (the clocking card generates the `pressId` once per press and posts it unchanged to `PressAsync`), `#F2` (`NewsStore`, `CategoryLinkRepository` and the Pages-layer tests, the FR-005 export contract asserted against PostgreSQL 18) and `#9`. Two clauses of the objective's own evidence do not close: `PR #1` was superseded rather than merged (`Issue #13` closed `cr:complete` on the supersession, `PR #1` stands open under `Issue #15`), and the six-project layout is still deferred (`Implementation Model#F1`, `Issue #2`) |
| 2 | Make the store measures execute in the pipeline | Met | CI run 52006393640 on `iteration/E3`, commit `b83e3182`, executes 135 cases with 0 Skipped: the CI `test` job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`). The cases execute; twelve fail at the integration fixture (`Issue #16`, `Issue #21`). Whether a measure was taken is objective 3 |
| 3 | Measure the five architecture risks against a running product | Not met | Test Evaluation Summary — all five measures bound, none taken. The store cases fail at the integration fixture before their assertion (`Issue #16`); the directory page load end to end against NFR-002 (R006) and the live LDAP read across the three offices (R001) have no recorded measurement |
| 4 | Certify the architecture baseline and prove the architecture | Not met | No Architecture Baseline Gate verdict on an iteration-close PR; `PR #17` is open and held on `Issue #16`; no baseline tag. The architecture stands baselined on the documents and not proven by a recorded measure |
| 5 | Re-score the Risk List on the recorded measure and on nothing else | Met | Risk List — Risk Classification and Risk Register: R009 retired on the record that removed its cause (CI run 52006393640 executes 135 cases with 0 Skipped); R008 held at P5 × I4 = 20, its trigger a third time; R003, R005, R004, R006 and R001 hold the score they held, because no measure was taken |
| 6 | Correct what the Elaboration 2 review recorded against the artifacts this Project Manager owns | Met | The corrections are in the artifacts: `Iteration Plan#F6` and `#F7` — the plan gives one exposure for R008 and cites the Risk List for the score; `Risk List#F2` — the grant paragraph restates the three Highest-exposure risks as R008 (20), R003 (15) and R005 (10), all avoided, and names R009 separately as Significant (P3 × I3 = 9), avoided by the Integrator's CI stage; `Iteration Assessment#F2` — E8 and V3 restated against what the artifacts hold; `Iteration Assessment#F3` — the Elaboration 2 record's row 6 restated to Met on the ledger. Closure is the lens's act: the findings stand open in the ledger at this assessment and are listed in Rework Required |
| 7 | Keep this plan and the risk record current against what the iteration proves | Met | Iteration Plan — Evaluation Criteria and the boundary for the next iteration restated on what this close leaves; Risk List — re-scored at this close on the recorded measure |

No use case is delivered to an employee in this iteration: Elaboration produces the architecture baseline, the design and the proven architecture, not a released slice of the portal.

### Inception iteration 1 — the closed record of the previous iteration

Inception iteration 1 is the project's first iteration and the only one Inception plans. The four objectives the phase planned and the evidence that closes each:

```plantuml
@startuml
title Iteration objectives reached - Inception iteration 1: each objective and the evidence that closes it

hide empty members
skinparam classAttributeIconSize 0

package "Objectives the phase planned" {
  class "Define Project Scope\nmet" as O1 <<objective>>
  class "Identify Critical Risks\nmet" as O2 <<objective>>
  class "Tailor Development Process\nmet" as O3 <<objective>>
  class "Establish Feasibility\nmet" as O4 <<objective>>
}

package "Evidence delivered in the iteration" {
  class "Use-Case Model\nUC-001 - UC-011, one per FR-001 - FR-011" as E_UCM <<artifact>>
  class "Vision\nscope and the declared exclusions" as E_VIS <<artifact>>
  class "Supplementary Specification\nCON-001 - CON-016, NFR-001 - NFR-004" as E_SS <<artifact>>
  class "Risk List\nR001 - R007, scored and treated" as E_RL <<artifact>>
  class "Development Case\ntailoring, triggers, measurement policy" as E_DC <<artifact>>
  class "Software Architecture Document\nnine components, six ADRs, the views" as E_SAD <<artifact>>
  class "Build pipeline\n.github/workflows/ci.yml, run 51853637796" as E_CI <<artifact>>
  class "Test Evaluation Summary\nEvaluation Mission, testability per requirement" as E_TES <<artifact>>
}

O1 --> E_UCM
O1 --> E_VIS
O1 --> E_SS
O2 --> E_RL
O3 --> E_DC
O4 --> E_SAD
O4 --> E_CI
O4 --> E_TES

note bottom of O4
  Feasibility is established on a candidate architecture, not on a
  working slice: no use case is implemented and no test has run.
  Elaboration 1 validates the six architectural decisions.
end note

note bottom of E_RL
  Re-scored at this close and the re-score recorded: no risk is
  retired, because no artifact removes a cause. Each cause now sits
  inside a named element and a named stage of Elaboration 1.
end note
@enduml
```

| Objective | Verdict | Evidence |
|---|---|---|
| Define Project Scope | Met | Use-Case Model — UC-001 – UC-011, one per declared FR, none outside the declared scope; Vision — the product position, the features, the declared exclusions; Supplementary Specification — CON-001 – CON-016 and NFR-001 – NFR-004 with their thresholds. |
| Identify Critical Risks | Met | Risk List — R001 – R007, each scored on the IARI scale with magnitude = its exposure's band, a strategy each, mitigation and contingency each; R003 (P3 × I5 = 15, High) identified as the one High risk and put first. |
| Tailor Development Process | Met | Development Case — Business Modeling inactive, six OPTIONAL triggers recorded not fired, version policy recorded, tool references named by path and owner with their owning role, measurement policy stated. |
| Establish Feasibility | Met | Software Architecture Document — nine components behind interfaces, six architecture decisions (ADRs), the 4+1 views plus a Data View, the store-level invariants of CON-006, CON-010, CON-013; build pipeline `.github/workflows/ci.yml` green (run 51853637796, `main`, success); Test Evaluation Summary — one testability verdict per declared requirement, all 15 testable. |

#### The seven objectives the Inception Iteration Plan stated

| # | Objective the plan stated | Verdict | Evidence |
|---|---|---|---|
| 1 | Establish the process that governs the work | Met | Development Case; `docs/CONTRIBUTING.md` named as the Process Engineer's document in the Development Case's tool reference table |
| 2 | Fix the scope in a model the rest of the project traces to | Met | Use-Case Model traceability (UC-001 → FR-007 … UC-011 → FR-002), Supplementary Specification, Vision |
| 3 | Put the project under active risk management | Met | Risk List — R001 – R007 scored and treated, the Re-score recorded at this close |
| 4 | Fix a candidate architecture good enough to start Elaboration | Met | SAD: ADR on the idempotent press, on the audited-write mechanism, on the person boundary, on store-held invariants, on `net10.0` + PostgreSQL 18 |
| 5 | Leave a working build environment behind | Met | `.github/workflows/ci.yml`, run 51853637796 on `main`, build status success |
| 6 | Declare how the portal reaches the estate Infrastructure operates | Met | The Deployment Manager's strategy document is registered in the Development Case's tool reference table (`docs/DEPLOYMENT_STRATEGY.md`, owner Deployment Manager) and the SAD's Deployment View fixes the topology |
| 7 | Declare the branching and baseline scheme | Met | The Configuration Manager's branching strategy document is registered in the same table (`docs/BRANCHING_STRATEGY.md`, owner Configuration Manager) |

### Elaboration iteration 2 — the closed record of the previous iteration

Four of the seven objectives are met (1, 3, 6, 7) and three are not met (2, 4, 5).

| # | Objective the plan stated | Verdict | Evidence |
|---|---|---|---|
| 1 | Confront the one High risk at design level (R003) | Met | Design Model — the press key `CLS-022`, the store unique index `ux_clocking_press`, `INT-001 press` returning the stored row; a Test Case bound to UC-001 A1. The measure itself is not taken (see objective 2). |
| 2 | Confront the four Significant technical risks by a design decision and a measure | Not met | The decision per risk is in the Design Model (D3, D4, D5) and a Test Case is bound to each; the measure is not taken for any of the four. |
| 3 | Detail all eleven declared use cases to the depth a Construction team builds from | Met | Use-Case Model — the eleven use-case specifications; Supplementary Specification — the NFR thresholds |
| 4 | Baseline the architecture | Not met | The Architecture Baseline Gate on the iteration-close PR did not run; the iteration-close PR was refused (Issue #5) |
| 5 | Put the executable architecture in the SCM | Not met | PR #1 is under change request (Issue #6) with four Major findings of the Code Reviewer lens open against it (`Implementation Model#F1` – `#F4`); `iteration/E1` is identical to `main` |
| 6 | Close what the LCO milestone left | Met | The ledger holds both findings the LCO milestone left as Resolved, each closed by the Reviewer lens in Elaboration iteration 1 — `Software Architecture Document#F1` (2026-12-26T12:03:20Z) and `Test Evaluation Summary#F1` (2026-12-26T12:03:21Z). The Minor findings the LCO milestone left are closed, and no finding the LCO milestone left stands open |
| 7 | Keep this plan and the risk record current against what the iteration proves | Met | Risk List — Risk score movement and the R008 entry; Iteration Plan — Evaluation Criteria and the confrontation order restated by the rule it follows |

No use case is delivered to an employee in this iteration: Elaboration produces the architecture baseline, the design and the executable architecture, not a released slice of the portal.

## Adherence to Plan
Variance is what the plan committed against what the iteration delivered. Four variances are recorded, each with its root cause and the adjustment it forces in the next iteration.

| # | What the plan committed | What the iteration delivered | Root cause | Adjustment for the next iteration |
|---|---|---|---|---|
| V1 | Work items 9 – 16: the residual rework of PR #1, the CI PostgreSQL service, the Code Reviewer's re-review, the merge with an APPROVED review state (Issue #11), the Architecture Baseline Gate and the baseline tag | `PR #14` (`feature/E3-R003-clocking-press` → `iteration/E3`) merged with review 6516640719 APPROVED, closing `Implementation Model#F8`, `#F2` and `#9`; the CI `test` job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`); CI run 52006393640 on `iteration/E3` executes 135 cases with 0 Skipped. Not delivered: the six-project layout stays deferred (`Implementation Model#F1`, `Issue #2`), and the iteration-close `PR #17` (`iteration/E3` → `main`) is open and held on `Issue #16`, so no baseline is tagged and no Architecture Baseline Gate verdict exists | The first CI run that executed the store against PostgreSQL 18 exposed a defect in the integration fixture itself: the integration classes run in parallel and `TRUNCATE` the one shared database (`Issue #21`), and the schema apply and `TRUNCATE` path of `PostgresTestDatabase.PrepareAsync` fails (`Issue #16`) — 12 of 135 cases fail before their assertion. The rework itself was correct and is on the integration line | The next iteration opens with the fixture repair — `Issue #21`, then `Issue #16` — then the `PR #17` resubmission and the baseline tag. No other work precedes it |
| V2 | Exit criterion E5: each of the five architecture measures taken and its result recorded | Zero of five. The Test Evaluation Summary records all five not taken: the store measures (R003, R005, R004) fail at the integration fixture before their assertion; the directory page load end to end against NFR-002 (R006) and the live LDAP read across the three offices (R001) have no recorded measurement | A measure needs a case that reaches its assertion. The fixture defect (V1) blocks the three store measures; R006 and R001 are blocked by nothing but the absence of the measurement itself — the directory read is on `iteration/E3` and the read is read-only and reachable (CON-002, CON-003) | The next iteration repairs the fixture (`Issue #21`, `Issue #16`) and then takes the five measures in the confrontation order — R003 → R006, R001 → R004 → R005. R006 and R001 are taken against the running portal and are not blocked by the fixture |
| V3 | Exit criterion E8: the findings of the Elaboration 2 LCA review corrected in the artifact each names, and closed by the lens that recorded it | The corrections that landed and were closed: `Design Model#F1` – `#F4`, `Software Architecture Document#F3`, `#F4`, `Test Evaluation Summary#F2`, `#F4`, `Test Case#F1`, `Development Case#F1`, `Iteration Plan#F4`, `#F5`, `Iteration Assessment#F1`, `Implementation Model#F2`, `#F8`, `#F9`. Still standing at this assessment: 21 records — 4 Major (`Change Request#F1`, `Implementation Model#F1`, `Iteration Assessment#F3`, `Use-Case Model#F2`), 15 Minor, 2 Info — among them `Software Architecture Document#F5`, `#F6`, `Test Evaluation Summary#F3`, `#F5`, `#F6`, `#F7`, `Test Case#F2`, `Iteration Plan#F6`, `#F7`, `Risk List#F2`, `Use-Case Model#F3`, `Development Case#F2` | Correction is the owner's act and closure is the lens's; the R008 exposure was restated in five artifacts and was corrected unevenly, and the iteration's own turns went to the rework and the CI service | The milestone review that follows re-inspects all 21: each is closed by the lens that recorded it where the artifact is corrected, and re-recorded where it still stands. The Project Manager's own are corrected in the artifacts this turn — `Risk List#F2`, `Iteration Plan#F6`, `#F7`, `Iteration Assessment#F2`, `#F3` |
| V4 | The LCA readiness assessment of the Iteration Plan: the phase closes at Elaboration 3 with the five measures taken, and the Construction schedule the roadmap baselines stands | The LCA is not reached: no measure was taken, `PR #17` is open and no baseline is tagged. The three Elaboration iterations the roadmap holds are spent and the phase still needs one: the contingency R008 registered — an Elaboration iteration the roadmap did not plan | V1 and V2: one defect in the CI integration fixture, found by the first run that executed the store | The phase takes a fourth Elaboration iteration and the Construction schedule the roadmap baselines moves by one. Declared scope is neither cut nor deferred; adding agent roles in parallel is not the remedy |

No variance in scope: eleven declared FRs, sixteen constraints, four NFR thresholds and three business goals are carried, and no element outside the declared scope appears in any artifact. No declared scope was cut or deferred. No change request is deferred or rejected: eight are open, each with an owner role.

### Measurement taken this iteration

Both currencies are reported apart and never summed: agent work in tokens and elapsed agent time, the human gate in days of queue time. Each figure states the goal it answers and the decision it enables.

```plantuml
@startuml
title Measurement with purpose - Elaboration iteration 3: each figure, the goal it answers, the decision it enables

hide empty members
skinparam classAttributeIconSize 0

package "Measurements taken this iteration" {
  class "Token spend\n53209309 tokens" as M_SPEND <<measure>>
  class "Agent elapsed time\n3:02:25.6012556" as M_AGENT <<measure>>
  class "Human queue time\n0:00:00" as M_QUEUE <<measure>>
  class "Agent invocations 26\nuser interactions 24" as M_INV <<measure>>
  class "Artifacts 13\n922509 characters" as M_ART <<measure>>
  class "Measures taken against\nmeasures bound: 0 of 5" as M_MEAS <<measure>>
}

package "The goal each figure answers" {
  class "Judge whether the Elaboration spend\nshape supports the forecast built on it" as G1 <<goal>>
  class "Decide whether the remedy for a\nmilestone that slipped a third time\nis clock bought with parallelism" as G2 <<goal>>
  class "Bound the human gate as R007,\nnever estimate it" as G3 <<goal>>
  class "Judge whether the iteration ran on\nthe process the Development Case\ntailors" as G4 <<goal>>
  class "Judge whether the live artifact\nsurface stays worth being re-read\nevery iteration" as G5 <<goal>>
  class "Decide what each risk is re-scored\nto at this close" as G6 <<goal>>
}

package "The decision it enables" {
  class "Elaboration has not closed: no\nphase actual is quoted as a forecast\nand no per-iteration velocity is\nderived. No token budget declared,\nno box, no cut" as D1 <<decision>>
  class "Another iteration, never more\nagents in parallel and never a cut\nof declared scope" as D2 <<decision>>
  class "R007 stays Moderate at the\n14-day ceiling" as D3 <<decision>>
  class "All 18 working roles took their\nstage; the iteration failed on one\ndefect in the CI fixture, not on\nprocess deviation" as D4 <<decision>>
  class "The surface grew from 874680 to\n922509 characters, the Design Model\nthe largest at 183103. Reported at\nevery close" as D5 <<decision>>
  class "R009 is retired on the removed\ncause; R008 holds at P5 x I4 = 20;\nthe other five hold their score -\nno measure was taken" as D6 <<decision>>
}

M_SPEND --> G1
M_AGENT --> G1
G1 --> D1
M_AGENT --> G2
G2 --> D2
M_QUEUE --> G3
G3 --> D3
M_INV --> G4
G4 --> D4
M_ART --> G5
G5 --> D5
M_MEAS --> G6
G6 --> D6

note bottom of M_QUEUE
  Waiting is not working. Human queue time is reported apart from
  agent time and never added to it. It excludes the end-of-iteration
  approval gate, which this iteration has not reached.
end note

note bottom of M_SPEND
  No token budget is declared for this project: this is a measured
  figure of one iteration, not a ceiling and not a velocity.
end note
@enduml
```

| Metric | Primitive measure | Goal — the decision it enables |
|---|---|---|
| Spend of the iteration | 53,209,309 tokens | Judge whether the Elaboration spend shape still supports the forecast the phase carries (Elaboration 2: 52,106,813; Elaboration 1: 64,100,372; Inception: 23,546,362). Elaboration has not closed, so no phase actual is quoted as a forecast and no per-iteration velocity is derived from this figure. No token budget is declared, so it is a measurement and not a ceiling |
| Agent elapsed time | 3:02:25.6012556 (Elaboration 2: 1:50:08.198564; Elaboration 1: 3:22:40; Inception: 1.1 h) | Decide whether the remedy for a milestone that has slipped three times is clock bought with agent parallelism. It is not: the remedy is another iteration. The clock is the sequential discipline order, and the shortfall was one defect in the CI integration fixture |
| Human queue time at the gate | 0:00:00; the end-of-iteration approval gate is excluded and not measured | Bound the human gate as R007 at the 14-day ceiling. Queue time is waiting, not work, and is never added to agent time |
| Agent invocations, user interactions | 26 and 24 | Judge whether the iteration ran on the process the Development Case tailors — one turn per role stage, no stage re-worked. It did: all 18 working roles took their stage |
| Artifacts and their surface | 13 artifacts, 922,509 characters; Design Model 183,103, Review Record 129,696, Test Case 120,964, Use-Case Model 102,861, Software Architecture Document 85,697 | Judge whether the live artifact surface stays worth the cost of being re-read every iteration (DC §8.1). Reported at every close; the Process Engineer reviews the tailoring against the trend |
| Measures taken against measures bound | 0 of 5 | Decide what each risk is re-scored to at this close: R009 retired on the removed cause, R008 held at P5 × I4 = 20, the other five at the score they held. A measure not taken is not a measure passed |

No token budget is declared for this project. No figure above is a ceiling, and no declared scope was cut or deferred against one.

### Adjustments for Elaboration 1

| # | Adjustment | Owner |
|---|---|---|
| A1 | The Iteration Plan's work-item list names the Test Evaluation Summary — the Evaluation Mission — as an expected deliverable of the Test Manager's stage at every iteration close; exit criterion E8 is rewritten to say that an artifact whose condition is unmet is absent, and the summary is no longer named as unwritten. | Project Manager |
| A2 | Elaboration 1 opens with the idempotency decision of R003 in the Design Model, on the SAD's ADR as input and not as answer: the key is fixed in the design and a test shows one row for a replayed press, before any clocking code exists. | Designer, then Tester |
| A3 | Elaboration 1's fine plan carries the confrontation order the SAD's Use-Case View states — R003 (UC-001), the directory read path (UC-010, R001 and R006), the export contract (UC-003, R004), the audited write (UC-004, R005). | Software Architect, Project Manager |
| A4 | The Process Engineer re-evaluates the six OPTIONAL triggers at the open of Elaboration 1; the Architectural Proof-of-Concept condition is the one that can newly hold, with R001 as its candidate. | Process Engineer |
| A5 | The artifact surface is reported at every iteration close: ten artifacts and 180018 characters at the Inception close, with the SAD the largest. Elaboration adds the Design Model, the detailed use cases and the test cases to that surface. No threshold is set from one iteration; the Process Engineer reviews the tailoring against the trend. | Project Manager, Process Engineer |
| A6 | The measurement of R007 starts at the LCO milestone review that follows: the queue time of the stakeholder's single confirmation is reported in the Elaboration 1 assessment, apart from agent time. | Project Manager |

### Inception iteration 1 — the closed record of the previous iteration

Variance is what the plan committed against what the iteration delivered. Two variances are recorded, each with its root cause and the adjustment it forces in Elaboration 1.

| # | What the plan committed | What the iteration delivered | Root cause | Adjustment |
|---|---|---|---|---|
| V1 | Work item 6: the Test Evaluation Summary was named as not written this iteration, and exit criterion E8 asserted the artifact would be absent | The Test Evaluation Summary exists: the Evaluation Mission for Inception 1, a testability verdict per declared requirement, the risk-to-test binding for R001, R003, R004, R005, R006, the test infrastructure and the defect route. No test executed, and the artifact says so | The stage reads "Test Evaluation Summary (only once there is something to record)"; the Test Manager judged the Evaluation Mission to be something to record in an iteration that runs no test | Recorded; E8 not met as written; correction A1 |
| V2 | Exit criteria E2, E6 and E7 carried a status column fixed at the moment the plan was written | All three are evidenced at the close: the SAD exists, the Development Case registers every tool reference with its owner, and the assessment is written | The plan's status column is a plan-time snapshot by construction; the record of outcome is the assessment | Resolved by the record; no plan change required |

No variance in scope at Inception: 11 declared FRs, 16 constraints, 4 NFR thresholds and 3 business goals were carried, and no element outside the declared scope appeared in any artifact. No declared scope was cut or deferred. No change request existed in the ledger at that close.

#### Inception measurement

Both currencies are reported apart and never summed: agent work in tokens and elapsed agent time, the human gate in days of queue time. The figures are the recorded actual of the closed Inception phase.

| Metric | Primitive measure | Goal — the decision it enables |
|---|---|---|
| Spend of the phase | 23,546,362 tokens | Forecast Elaboration 1 from the first measured actual of a closed phase. No forecast existed before this phase closed, and none is invented |
| Agent elapsed time | 1.1 h | Compare the clock the sequential discipline order costs against the tokens it spends when placing work in parallel later |
| Human queue time at the gate | 10.0 h of stakeholder queue time for the closed Inception phase; the end-of-iteration approval gate is excluded and not measured | Bound the human gate as R007 at the 14-day ceiling. Queue time is not work and is never added to agent time |
| Agent runs | 18 | Judge whether the iteration ran on the process the Development Case tailors — one turn per role stage, no stage reworked |
| Artifacts and their surface | 10 artifacts; the surface measured at that close was 180,018 characters, the SAD alone 45,019, the Development Case 24,061, the Iteration Plan 21,790 | Judge whether the live artifact surface stays worth the cost of being re-read every phase (DC §8.1). Ten artifacts is the surface Elaboration re-reads; one iteration sets no threshold |

### Adjustments for Elaboration 3

| # | Adjustment | Owner |
|---|---|---|
| A1 | Elaboration 3 opens with the residual rework of PR #1 and nothing else: the client-held `pressId` carried from the clocking card to the server (`Implementation Model#F8`) and the `NewsStore`, `CategoryLinkRepository`, Pages-layer and PostgreSQL export-contract tests (`Implementation Model#F2`), then the Code Reviewer's re-review and the Integrator's merge. `Issue #6` stays open until the merge | Implementer, then Code Reviewer, then Integrator |
| A2 | The PostgreSQL 18 service and `CUBA_PORTAL_TEST_POSTGRES` are provisioned in the CI test job before the measures run (`Issue #10`, R009). Until they are, the three store measures — R003, R005, R004 — cannot execute in the pipeline and are recorded as not taken. A Skipped case is never read as a pass | Integrator |
| A3 | The six-project layout the architecture's measures are organised by is restored once `Issue #2`'s idempotent sync admits it (`Implementation Model#F1`), and the deferral marker is lifted with it | Implementer |
| A4 | The five measures then run in the confrontation order this plan sets — R003 → R006, R001 → R004 → R005 — against the Test Cases already bound to them. No clocking write, directory read, export or audited write is implemented ahead of the measure that confirms its decision | Tester |
| A5 | R008 is re-scored to P5 × I4 = 20, High, its trigger having fired a second time, and R009 is carried at P3 × I3 = 9, Significant. R008's contingency is an Elaboration iteration the roadmap did not plan; the Construction schedule moves by one. Adding agent roles in parallel is not the remedy and declared scope is neither cut nor deferred | Project Manager |
| A6 | The findings open at this assessment go to the review that follows: each is closed by the lens that recorded it once the artifact is corrected, and re-recorded where it still stands. `Implementation Model#F2` and `#F8` are rework and not closure | Reviewers, then the owning roles |

### Adjustments for the next iteration

| # | Adjustment | Owner |
|---|---|---|
| A1 | The next iteration opens with the integration fixture repair and nothing else: the integration classes serialized against the one PostgreSQL 18 database (`Issue #21`) and the schema apply and `TRUNCATE` path corrected (`Issue #16`), so the twelve failing cases reach their assertion. The iteration-close `PR #17` is then resubmitted and the baseline tagged | Implementer, then Integrator |
| A2 | The five measures follow in the confrontation order — R003 → R006, R001 → R004 → R005 — against the Test Cases already bound to them. R006 and R001 are not blocked by the fixture and are taken against the running portal. No clocking write, directory read, export or audited write is implemented ahead of the measure that confirms its decision | Tester |
| A3 | R008 is held at P5 × I4 = 20, High: the phase now needs a fourth Elaboration iteration its roadmap did not plan, and the Construction schedule moves by one. Adding agent roles in parallel is not the remedy and declared scope is neither cut nor deferred | Project Manager |
| A4 | R009 is retired on the recorded CI result — CI run 52006393640 executes 135 cases with 0 Skipped (`Issue #10`, `Issue #19`). No other risk is retired and no other score moves: no measure was taken | Project Manager |
| A5 | The six-project layout the architecture's measures are organised by is restored once the measures admit it (`Implementation Model#F1`) | Implementer |
| A6 | The 21 findings open at this assessment go to the review that follows: each is closed by the lens that recorded it where the artifact is corrected, and re-recorded where it still stands. The Project Manager's own are corrected in the artifacts this turn | Reviewers, then the owning roles |

### Elaboration iteration 2 — the closed record of the previous iteration

Variance is what the plan committed against what the iteration delivered. Four variances were recorded, each with its root cause and the adjustment it forced in Elaboration 3.

| # | What the plan committed | What the iteration delivered | Root cause | Adjustment for Elaboration 3 |
|---|---|---|---|---|
| V1 | Work items 9 and 10: the solution sync made idempotent (Issue #2, Integrator) and the executable architecture rework (Issue #6, Implementer) | The Integrator's stage landed: the solution sync is idempotent on `main` at `744b1e1` and `Issue #2` is closed in the ledger. The Implementer's did not reach a mergeable state: `PR #1` stands CHANGES_REQUESTED (review 6514958609) with `Implementation Model#F8` and `#F2` open against it; the six-project layout is deferred under `Issue #2` (`Implementation Model#F1`) | The rework was scoped by the Code Reviewer's four findings of Elaboration 1 and did not cover two mechanisms the design requires: the client-held `pressId` of R003 and the tests of the repositories the Pages layer calls | Elaboration 3 opens with the residual rework — `Implementation Model#F8`, `#F2`, the Code Reviewer's re-review and the Integrator's merge |
| V2 | Exit criterion E5: each of the five architecture measures taken with its result recorded | Zero of five; the Test Evaluation Summary records all five not taken | A measure needs a running product path to run against, and the rework that was to create it did not merge (V1); the PostgreSQL integration cases additionally report Skipped in CI because no service is provisioned (`Issue #10`) | Elaboration 3 takes the five measures in the confrontation order, with the CI PostgreSQL service provisioned first |
| V3 | Exit criterion E8: the findings of the Elaboration 1 LCA review corrected in the artifact each names and closed by the lens that recorded it | The corrections that landed: the declared `Realizes` edges of `CLS-001` – `CLS-017` are in the trace tree, the Iteration Plan's next-iteration boundary opens on R008 and its blocking row names `Issue #6`, the SCR-02 row names UC-003, `Issue #6` is the first row of the Test Evaluation Summary's "Defects and Incidents" and the High-risk count is gone from it. The corrections that did not land at that milestone: the superseded R008 exposure restated as 16 in `Software Architecture Document#F5`, `Test Evaluation Summary#F5` and `Test Case#F2`, and in the plan's own `Iteration Plan#F7` — corrected in the restatement the plan carries now; the confrontation order restated in the Software Architecture Document's "What the next iteration inherits" (`Software Architecture Document#F6`); and the Test Evaluation Summary still cites run 51960603471 at `3bf724b8` while `main` stands at run 51961594495, commit `b36ad169` (`Test Evaluation Summary#F3`) | Correction is the owner's act and closure is the lens's; corrections asserted at that assessment had not landed in the artifacts they name | Elaboration 3's review closes the findings the lens that recorded each considers corrected, and re-records the ones that still stand |
| V4 | The LCA readiness assessment of the Iteration Plan: the phase closes at Elaboration 2 with the five measures taken | The LCA was not reached: the measures were not taken, the iteration-close PR had nothing to sit on and no baseline was tagged | V1 and V2: one work item's output did not reach the integration line | The roadmap holds three Elaboration iterations and the Construction schedule moves by one; declared scope is neither cut nor deferred |

#### Measurement taken in Elaboration iteration 2

| Metric | Primitive measure | Goal — the decision it enabled |
|---|---|---|
| Spend of the iteration | 52,106,813 tokens | Judge whether the Elaboration spend shape still supported the forecast the phase carried (Elaboration 1: 64,100,372; Inception: 23,546,362). No token budget declared, so a measurement and not a ceiling |
| Agent elapsed time | 1:50:08.198564 (Elaboration 1: 3:22:40; Inception: 1.1 h) | Decide whether the remedy for a milestone that slipped twice is clock bought with agent parallelism — it is not: the remedy is another iteration |
| Human queue time at the gate | 0:00:00; the end-of-iteration approval gate excluded and not measured | Bound the human gate as R007 at the 14-day ceiling |
| Agent invocations, user interactions | 26 and 23 | Judge whether the iteration ran on the process the Development Case tailors — all 18 working roles took their stage |
| Artifacts and their surface | 13 artifacts, 874,680 characters; Design Model 171,392, Review Record 153,457 | Judge whether the live artifact surface stays worth the cost of being re-read every iteration |
| Measures taken against measures bound | 0 of 5 | Decide that the five risks stay open at the score they held, that R008 is re-scored upward and that R009 is raised |

## Use Cases and Scenarios Implemented
No use case is delivered to an employee in Elaboration 3, as the Iteration Plan states. All eleven are specified and all eleven are realized in the design, and the mechanisms reached the iteration's integration line through `PR #14` (review 6516640719 APPROVED) — `iteration/E3`. None is reachable from a released product: the iteration-close `PR #17` is open and held on `Issue #16`, and `Issue #6` stands open on `main`, which still serves no declared function. No measure is taken for any use case.

| UC | Name | State at this close |
|---|---|---|
| UC-001 | Clock in / Clock out | Specified with A1 (offline retry), A2 (pair complete), A3 (open at midnight); realized as SEQ-001 on COMP-002 with the press key `CLS-022` and `ux_clocking_press`. `Implementation Model#F8` closed: the clocking card generates the `pressId` once per press and posts it unchanged to `PressAsync`, so the retry mechanism is on the product path. The measure is not taken — the store cases fail at the integration fixture (`Issue #16`) |
| UC-003 | Export monthly clocking report (CSV) | Specified with the eight-column contract, the Europe/Madrid month boundary and the empty-not-zero rule; realized as SEQ-002 with `CLS-025 ReportRow` and `INT-010`. `Implementation Model#F2` closed: the contract is asserted against PostgreSQL 18 (`PostgresExportContractTests`); those cases fail at the fixture (`Issue #16`). No measure taken |
| UC-010 | Search employee directory | Specified with the category filter of CON-014; realized as SEQ-003 on COMP-005 with one live, projected, paged LDAP query per search and no cache (CON-002). No measure taken; the end-to-end page load (R006) and the live read across the three offices (R001) have no recorded measurement |
| UC-004 | Correct or insert a clocking | Specified with the reason-required and day-shape refusals and the rollback path (EX2); realized as SEQ-004 — an appended record and its audit row in one transaction (CON-010, NFR-001). `Implementation Model#F9` closed: `[Correct day]` per row opens the day panel prefilled from that row. No measure taken |
| UC-011 | Assign or clear worker category | Specified; realized as SEQ-006 — the one write the portal makes about a person, audited, two columns (CON-016). `Implementation Model#F11` records that the `[Worker categories]` sidebar entry opens SCR-04 in no distinct state. No measure taken |
| UC-005 | Read and filter news | Specified; realized as SEQ-007 — published only, newest first, zero or one featured item (CON-013). No measure taken |
| UC-006 | Publish news | Specified; realized as SEQ-005 — publish with its audit row in the same transaction. No measure taken |
| UC-007 | Edit published news | Specified with the unpublished-item path (A3); realized as SEQ-005 — the edit reads with `ReadPublishedAsync` and refuses an unpublished item (`Implementation Model#F5`, closed). No measure taken |
| UC-008 | Unpublish news | Specified; realized as SEQ-005 — state change, the record stays, the featured flag cleared (CON-012, CON-013). No measure taken |
| UC-009 | Feature or unfeature news | Specified; realized as SEQ-005 — the manual flag, at most one featured row held by the store (`ux_news_featured`, CON-013). No measure taken |
| UC-002 | View own clocking history (current month) | Specified with EX3 (a day holding more than one pair shown as recorded); realized as SEQ-008 — the employee's own month, read from the session identity only (CON-008). No measure taken |

Eleven declared requirements, eleven use cases, eleven detailed specifications and eleven realizations. None implemented to a released state, none dropped. The UI layer is complete in design: six screens, three dialogs, eighteen boundary and controller classes, the navigation topology, six wireframes and twenty UI patterns.

### Elaboration iteration 1 — the closed record of the previous iteration

No use case is delivered to an employee in Elaboration 1, as the Iteration Plan states. All eleven are specified and all eleven are realized in the design; none is reachable in a running product: no OIDC handler is registered (`Implementation Model#F4`) and no route reaches the correction, own-month, export or editorial operations (`Implementation Model#F3`).

| UC | Name | State at this close |
|---|---|---|
| UC-001 | Clock in / Clock out | Specified with A1 (offline retry), A2 (pair complete), A3 (open at midnight); realized as SEQ-001 on COMP-002 with the press key `CLS-022` and `ux_clocking_press` fixing the replay (R003); a boundary class and a controller declared (CLS-001, CLS-012); a Test Case bound to the replayed press. No measure taken; no entry point serves the press in the running product |
| UC-003 | Export monthly clocking report (CSV) | Specified with the eight-column contract, the Europe/Madrid month boundary and the empty-not-zero rule; realized as SEQ-002 on COMP-003 with `CLS-025 ReportRow` and `INT-010`; CLS-006/CLS-017 declared; a Test Case bound. No measure taken; no entry point serves the export |
| UC-010 | Search employee directory | Specified with the category filter of CON-014; realized as SEQ-003 on COMP-005 with one live, projected, paged LDAP query per search and no cache (CON-002); CLS-004/CLS-015 declared; a Test Case bound. No measure taken; no entry point serves the directory |
| UC-004 | Correct or insert a clocking | Specified with the reason-required and day-shape refusals and the rollback path (EX2); realized as SEQ-004 — an appended record and its audit row in one transaction (CON-010, NFR-001); CLS-008/CLS-017 declared; a Test Case bound to the audited write and its rollback. No measure taken |
| UC-011 | Assign or clear worker category | Specified; realized as SEQ-006 — the one write the portal makes about a person, audited, two columns (CON-016); CLS-004/CLS-015 declared. No measure taken |
| UC-005 | Read and filter news | Specified; realized as SEQ-007 — published only, newest first, zero or one featured item (CON-013); CLS-003/CLS-014 declared. No measure taken |
| UC-006 | Publish news | Specified; realized as SEQ-005 — publish with its audit row in the same transaction. No measure taken |
| UC-007 | Edit published news | Specified with the unpublished-item path (A3); realized as SEQ-005 — in-place edit, state stays Published, one audit row per edit (FR-003). `Implementation Model#F5` records that the built edit path does not enforce the published precondition. No measure taken |
| UC-008 | Unpublish news | Specified; realized as SEQ-005 — state change, the record stays, the featured flag cleared (CON-012, CON-013); CLS-009 declared. No measure taken |
| UC-009 | Feature or unfeature news | Specified; realized as SEQ-005 — the manual flag, at most one featured row held by the store (`ux_news_featured`, CON-013). No measure taken |
| UC-002 | View own clocking history (current month) | Specified with EX3 (a day holding more than one pair shown as recorded); realized as SEQ-008 — the employee's own month, read from the session identity only (CON-008); CLS-002/CLS-013 declared. No measure taken |

Eleven declared requirements, eleven use cases, eleven detailed specifications and eleven realizations. None implemented to a reachable state, none dropped. The UI layer is complete in design: six screens, three dialogs, eighteen boundary and controller classes, the navigation topology with every screen reachable from Home, six wireframes, and twenty UI patterns.

### Inception iteration 1 — the closed record of the previous iteration

No use case was implemented in Inception, as the Iteration Plan stated: that iteration delivered the baseline the milestone is judged on, not a working slice of the portal. No use case had executable code or a passing test.

| UC | Name | State at the Inception close |
|---|---|---|
| UC-001 | Clock in / Clock out | Detailed with flows A1 (offline retry), A2 (pair complete), A3 (open at midnight); realized on the candidate architecture in the SAD's Use-Case View — the retried press records one row |
| UC-003 | Export monthly clocking report (CSV) | Detailed; the eight-column contract, the Europe/Madrid boundary and the empty-not-zero rule carried in the specification |
| UC-010 | Search employee directory | Detailed; realized on the candidate architecture — the live LDAP read inside the page-load budget |
| UC-002, UC-004 – UC-009, UC-011 | remaining eight | Surveyed in the Use-Case Model (actor, priority, volatility, source FR); detailed in Elaboration |

Eleven declared requirements, eleven use cases, none implemented, none dropped.

### Elaboration iteration 2 — the closed record of the previous iteration

No use case was delivered to an employee in Elaboration 2, as the Iteration Plan stated. All eleven were specified and all eleven realized in the design; none was reachable in a running product: `Issue #6` (`severity:blocker`) was open, `PR #1` stood CHANGES_REQUESTED (review 6514958609), and the integration line carried no entry point that reached a declared function. No measure was taken for any use case.

## Results Relative to Evaluation Criteria
One line per exit criterion the Iteration Plan carried. Four are met and six are not.

```plantuml
@startuml
title Results relative to the evaluation criteria - Elaboration iteration 3, exit criteria E1 to E10

hide empty members
skinparam classAttributeIconSize 0

package "Met - 4" {
  class "E1\nthe rework is on iteration/E3" as E1 <<met>>
  class "E4\ntests exist and execute in CI" as E4 <<met>>
  class "E6\nRisk List re-scored on the record" as E6 <<met>>
  class "E9\nno unfired optional made" as E9 <<met>>
}

package "Not met - 6" {
  class "E2\nserves a declared function" as E2 <<not met>>
  class "E3\nsix-project layout" as E3 <<not met>>
  class "E5\nfive measures taken" as E5 <<not met>>
  class "E7\nbaseline certified and tagged" as E7 <<not met>>
  class "E8\nprior findings closed" as E8 <<not met>>
  class "E10\nclose recorded after the merge" as E10 <<not met>>
}

package "What blocks each" {
  class "the replayed press has no recorded\nresult - the store cases fail at the\nintegration fixture (Issue #16)" as B2 <<cause>>
  class "the six-project layout deferred\n(Implementation Model#F1)" as B3 <<cause>>
  class "0 of 5 measures taken\n(Test Evaluation Summary)" as B5 <<cause>>
  class "PR #17 open, held on Issue #16;\nno gate verdict; no baseline tag" as B7 <<cause>>
  class "21 findings stand open in the\nledger - closure is the lens's act" as B8 <<cause>>
  class "PR #17 (iteration/E3 -> main) is\nnot merged and no baseline is tagged" as B10 <<cause>>
}

E2 --> B2
E3 --> B3
E5 --> B5
E7 --> B7
E8 --> B8
E10 --> B10

note bottom of E1
  PR #14 (feature/E3-R003-clocking-press -> iteration/E3) merged with
  review 6516640719 APPROVED; Issue #13 closed on the supersession of
  PR #1, so no merge targets the superseded workspace iteration/E1.
end note

note bottom of E4
  PostgresNewsStoreTests, PostgresCategoryLinkTests and
  PostgresExportContractTests assert against PostgreSQL 18
  (Implementation Model#F2 closed); CI run 52006393640 executes 135
  cases with 0 Skipped and 12 failed at the integration fixture.
end note

note bottom of E2
  Three of the four judging clauses hold on PR #14 and its APPROVED
  review: the clocking card carries the pressId (Implementation
  Model#F8 closed), every route reaches its controller, the HR and
  employee levels are resolved from the session and the fallback
  policy demands an authenticated user. The first clause - a replayed
  submission with the same pressId writes one row - has no recorded
  result, and Issue #6 stands open on main.
end note
@enduml
```

| Criterion | Result | Evidence |
|---|---|---|
| E1 — The productive branch is on the iteration's integration line, and the iteration-close PR carries the rework | Met | `PR #14` (`feature/E3-R003-clocking-press` → `iteration/E3`) merged with review 6516640719 APPROVED; `Issue #13` closed `cr:complete` on the supersession of `PR #1`, so no merge targets the superseded workspace `iteration/E1`. `PR #17` (`iteration/E3` → `main`) is the iteration-close PR and carries the rework |
| E2 — The executable architecture serves a declared function: a request is served through the OIDC client CON-003 provides, and the clocking card carries the press key of R003 to the server | Not met | Three of the four clauses the criterion is judged by hold on `PR #14`: the clocking card generates and posts the `pressId` (`Implementation Model#F8` closed), every route the Design Model names reaches its controller, and the HR and employee levels are resolved from the session with an authenticated fallback on every route but `/healthz`. The first clause — a replayed submission with the same `pressId` writes one row — has no recorded result: the store cases fail at the integration fixture (`Issue #16`). `Issue #6` stands open on `main`, which still serves no declared function |
| E3 — The six-project layout the Software Architecture Document's Implementation View fixes builds, referenced by `ProjectReference` between the projects | Not met | The six-project layout is still deferred: `Implementation Model#F1` records the deferral in both `csproj` files. No `ProjectReference` chain between six projects exists on the integration line |
| E4 — The store, the entry points and the corporate clock carry tests of their own against PostgreSQL 18, and those tests execute in the pipeline | Met | `Implementation Model#F2` is closed: `PostgresNewsStoreTests`, `PostgresCategoryLinkTests` and `PostgresExportContractTests` assert against PostgreSQL 18, and the Pages layer is compiled into the test project (`PageHandlerTests`). The CI `test` job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`); CI run 52006393640 executes 135 cases with 0 Skipped. The criterion judges that the tests exist and execute; twelve fail at the integration fixture, which is what E5 records |
| E5 — Each of the five architecture measures is taken and its result recorded | Not met | Test Evaluation Summary — all five measures bound and none **taken**: the three store measures (R003, R005, R004) fail at the integration fixture before their assertion (`Issue #16`, `Issue #21`); the directory page load end to end against NFR-002 (R006) and the live LDAP read across the three offices (R001) have no recorded measurement. No measure is recorded as passed or as failed |
| E6 — The Risk List is re-scored on the recorded measure and on nothing else, with every risk moved only where its measure is recorded | Met | Risk List — R009 retired on the record that removed its cause (CI run 52006393640 executes 135 cases with 0 Skipped); R008 held at P5 × I4 = 20, its trigger a third time; R003, R005, R004, R006 and R001 hold the score they held, because no measure was taken |
| E7 — The architecture baseline is certified: the Architecture Baseline Gate verdict on the iteration-close PR, and the baseline tagged | Not met | No Architecture Baseline Gate verdict exists; `PR #17` is open and held on `Issue #16`; no baseline tag is written |
| E8 — The findings of the Elaboration 2 LCA review are corrected in the artifact each names, and closed by the lens that recorded it | Not met | 21 finding records stand open at this assessment — 4 Major (`Change Request#F1`, `Implementation Model#F1`, `Iteration Assessment#F3`, `Use-Case Model#F2`), 15 Minor, 2 Info. The corrections that landed and were closed: `Design Model#F1` – `#F4`, `Software Architecture Document#F3`, `#F4`, `Test Evaluation Summary#F2`, `#F4`, `Test Case#F1`, `Development Case#F1`, `Iteration Plan#F4`, `#F5`, `Iteration Assessment#F1`, `Implementation Model#F2`, `#F8`, `#F9`. The corrections the Project Manager owes are in the artifacts at this assessment — `Risk List#F2`, `Iteration Plan#F6`, `#F7`, `Iteration Assessment#F2`, `#F3` — and the closure is the lens's act. Each finding that stands is listed in Rework Required |
| E9 — No optional artifact is produced whose trigger is recorded NOT FIRED, and the Development Case's exit checkpoint holds | Met | `get_optional_artifact_triggers` returns `fired: false` for all six — Glossary, Architectural Proof-of-Concept, Data Model, Deployment Model, User-Interface Prototype, Test Plan — and none is registered among the thirteen artifacts; each discipline ran its stages at the canonical intensity |
| E10 — The iteration closes with its own record, written before the milestone review reads it | Not met | The criterion is judged by the close it is written after: `PR #17` (`iteration/E3` → `main`) is open and held on `Issue #16`, and no baseline is tagged. This Iteration Assessment is written before the milestone review that reads it; the merge it is conditioned on has not happened |

### Inception iteration 1 — the closed record of the previous iteration

One line per exit criterion the Inception Iteration Plan carried.

| Criterion | Result | Evidence |
|---|---|---|
| E1 — Stakeholders agree the scope: every declared FR realised by a use case, nothing in the model outside the declared scope | Met | Use-Case Model survey (UC-001 – UC-011, each sourced to FR-001 – FR-011) and its traceability table; Vision "Not in scope" carrying the declared exclusions |
| E2 — The project is viable: a candidate architecture exists that satisfies CON-002, CON-003, CON-005, CON-016, NFR-002 and NFR-004 | Met | SAD — the ADR on the person boundary (CON-002, CON-016), on OIDC delegation to the existing Keycloak (CON-003), on one .NET application on the estate (CON-005), on PostgreSQL 18 read through Npgsql (NFR-004), and the Size and Performance section on NFR-002; the Logical View's nine components |
| E3 — Initial risks are identified and classified: every registered risk scored on the IARI scale, its magnitude its exposure's band, strategy, mitigation and contingency recorded | Met | Risk List — Scoring record (R001 – R007), Risk Mitigation and Contingency |
| E4 — Every accepted Significant risk carries the stakeholder's grant | Met | Risk List — R001, accepted under the Riskpolicy grant recorded for STK-003; R003 – R006 are avoided and need no grant |
| E5 — Every declared constraint and NFR threshold is captured with its identifier | Met | Supplementary Specification — Functionality and Design Constraints; Vision constraints table (CON-001 – CON-016, NFR-001 – NFR-004) |
| E6 — The process that governs the work is recorded, and the tool references are named with their owners | Met | Development Case — Tailoring Overview, Disciplines and Intensity, Optional Artifact Triggers, Guidelines and Procedures; the tool reference table names each path with its owner |
| E7 — The iteration closed with its own record, written before the milestone review reads it | Met | The Inception Iteration Assessment, written after the Integrator's build and before the LCO milestone review |
| E8 — Every plan item with no work to record is absent because its condition is unmet, not missing | Not met | The Change Request item held — no change request existed at that close. The Test Evaluation Summary was delivered (variance V1): the plan's statement that it would not be written was overturned by the delivery; correction recorded as A1 |

### Elaboration iteration 2 — the closed record of the previous iteration

| Criterion | Result | Evidence |
|---|---|---|
| E1 — The solution sync the CI generates accepts the six-project layout the Software Architecture Document's Implementation View fixes | Met | The solution sync is idempotent on `main` at `744b1e1`; `Issue #2` is closed in the ledger. The criterion judged the sync, not the layout |
| E2 — The executable architecture serves a declared function | Not met | `Issue #6` (`severity:blocker`) open; `PR #1` CHANGES_REQUESTED (review 6514958609) with `Implementation Model#F8` and `#F2` against it |
| E3 — The project layout under `src/` and `tests/` is the one the Implementation View fixes | Not met | The six-project layout deferred (`Implementation Model#F1`, `Issue #2`) |
| E4 — The store, the entry points and the corporate clock carry tests against PostgreSQL 18 | Not met | `Implementation Model#F2`; the PostgreSQL integration suite reported Skipped (`Issue #10`, `Implementation Model#F10`) |
| E5 — Each of the five architecture measures is taken and its result recorded | Not met | Test Evaluation Summary — all five recorded not taken |
| E6 — The Risk List is re-scored on the recorded measure and on nothing else | Met | R008 re-scored from P4 × I4 = 16 to P5 × I4 = 20; R009 raised at P3 × I3 = 9; no risk retired |
| E7 — The architecture baseline is certified and tagged | Not met | No Architecture Baseline Gate verdict; `iteration/E1` carried no CI run; no baseline tag |
| E8 — The findings of the Elaboration 1 LCA review corrected and closed | Not met | Corrections landed in part; findings stood open at that assessment |
| E9 — No optional artifact is produced whose trigger is recorded NOT FIRED | Met | `get_optional_artifact_triggers` returned `fired: false` for all six |
| E10 — The iteration closes with its own record, written before the milestone review reads it | Met | The Elaboration 2 Iteration Assessment, written before the LCA milestone review that read it |

## Test Results
No architecture measure has been taken in this iteration and no defect has been raised by a failing measure. The Test Evaluation Summary records why, per measure, and what blocks each.

| Item | Observation | Consequence |
|---|---|---|
| Test execution | None reaching an assertion. CI run 52006393640 on `iteration/E3`, commit `b83e3182`, executes 135 cases with 0 Skipped and 12 failed at the integration fixture (`Issue #16`, `Issue #21`). Every one of the five architecture measures is recorded **not taken**. No pass rate, no defect density and no coverage figure is claimed | The LCA milestone judges the architecture on its documents, on the recorded reason no measure reached its assertion, and on the fact that the store cases now execute |
| Measures taken against measures bound | 0 of 5 — the replayed press (R003), the audited write and its rollback (R005), the export contract and month boundary (R004), the directory page load (R006), the live LDAP read (R001) | No architecture risk is retired on a measure: R003, R005, R004, R006 and R001 hold the score they held. A measure not taken is not a measure passed, and a case that fails in its own fixture is not a verdict on the invariant it carries |
| What blocks the measures | `Issue #16` (`severity:blocker`, `integration-regression`) — the schema apply and `TRUNCATE` path of `PostgresTestDatabase.PrepareAsync` fails; `Issue #21` (`severity:major`) — the integration classes run in parallel and `TRUNCATE` the one shared database. R006 and R001 are blocked by nothing but the absence of the measurement: the directory read is on `iteration/E3` and the read is read-only and reachable (CON-002, CON-003) | The fixture repair is the first work of the next iteration. None is a stakeholder gate: CON-003 keeps the OIDC credentials with the development team and the AD read is read-only (CON-002) |
| Testability of the declared requirements | All fifteen declared requirements carry a testability verdict in the Test Evaluation Summary; FR-006 conditional on R001 | Every declared requirement has the element under test and the evidence that would close it recorded |
| Test Cases | A Test Case is bound to each of the five measures, with its acceptance threshold copied from the declared requirement | The measures are executable the moment the cases reach their assertion |
| Build and CI | Build of this project: `.github/workflows/ci.yml`. `main` at run 51961594495, commit `b36ad169`, success — over a host that serves no declared function. `iteration/E3` at run 52006393640, commit `b83e3182`, failure: 135 executed, 12 failed, 0 skipped. The CI `test` job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`) | The build-and-test route is live and the store cases execute in CI with none Skipped. Neither the green of `main` nor the red of `iteration/E3` is a measure |
| Iteration close | `PR #17` (`iteration/E3` → `main`) is open and held on `Issue #16`; no Architecture Baseline Gate verdict exists and no baseline is tagged | The Architecture Baseline Gate has no green integration line to certify |
| Issue tracker | Eight open: `Issue #16`, `Issue #21`, `Issue #6`, `Issue #10`, `Issue #18`, `Issue #4`, `Issue #15`, `Issue #12` — each with an owner role. `Issue #13` closed `cr:complete` on the supersession of `PR #1`; `Issue #2`, `Issue #19` and `Issue #20` are recorded in the ledger | No issue is deferred or rejected. Every open row is the work of the role it names |
| Regression set | One regression observed: the twelve PostgreSQL integration cases that reported Skipped now execute and fail at the integration fixture (`Issue #16`, CI run 52006393640). No measure is among them — the failing cases are the fixtures the measures depend on | The obligation stands — the CI job Test runs every test project on every push and pull request |
| Code review | `PR #14` APPROVED (review 6516640719), 9 of 9 SAD modules inspected: `Implementation Model#F8`, `#F2` and `#9` closed; `#F11` and `#13` (Minor) and `#10` and `#12` (Info) recorded. `PR #1` and `PR #9` carry no terminal review decision (`Issue #15`, Code Reviewer) | No Major finding of the lens stands open against the reworked PR |

No pass rate, no defect count and no coverage percentage is stated for this iteration: the declared scope gives none and none was measured.

### Inception iteration 1 — the closed record of the previous iteration

No test of the portal's requirements executed in Inception and no defect was raised. The route a test enters existed and was green.

| Item | Observation | Consequence |
|---|---|---|
| Test execution | None. The Test Evaluation Summary stated that no test executed and claimed no pass rate, no defect count and no coverage figure | No quality claim was made about the product; the LCO milestone judged the test effort's viability, not a delivered increment |
| Testability | 15 declared requirements (FR-001 – FR-011, NFR-001 – NFR-004) carried a testability verdict; all 15 testable, FR-006 conditionally on R001 | Every declared requirement had the evidence named that would close it and the component it exercises |
| Risk-to-test binding | R003, R004, R005, R006 and R001 each bound to a named test and to the component under test; R002 and R007 bound to no test | Elaboration 1 opened with the five risk-confronting tests named, R003 first |
| Build and CI | `.github/workflows/ci.yml`, run 51853637796 on `main` at `887ec5ac88822f5bf0d02f8e3131fe39ae803696` — success; and the pipeline declared by the Integrator from run 51852932669, success at `642458897323a1d3d8c084c1d13e5a89abe50474` on `main` | The build-and-test route worked before the first use-case test existed; no CI change was requested to run one |
| Regression set | No test existed yet, so no regression set was claimed | The regression obligation was stated in the Test Evaluation Summary: every test the suite holds, re-run each iteration |
| Findings open at that assessment | None. `read_artifact_findings` returned no finding on any artifact at the Inception close | Nothing open to rework at that close; the milestone review that followed recorded its own findings |

### Elaboration iteration 2 — the closed record of the previous iteration

No architecture measure was taken in Elaboration 2 and no defect was raised by a failing test. Every one of the five measures was recorded not taken: `Issue #6` was open, `PR #1` stood CHANGES_REQUESTED (review 6514958609), and the PostgreSQL integration cases reported Skipped (`Issue #10`, `Implementation Model#F10`). The build of this project was green on `main` at run 51961594495, commit `b36ad169`. No pass rate, no defect count and no coverage percentage was stated.

## External Changes
| Item | Change this iteration | Effect on the plan |
|---|---|---|
| Change Request ledger | Eight issues open, each with an owner role: `Issue #16` and `Issue #21` (Implementer — the integration fixture defect), `Issue #6` (Implementer — `main` still serves no declared function), `Issue #10` (Integrator — the CI PostgreSQL service, executed), `Issue #18` (Integrator — the malformed diagram delimiter in the PR #17 body), `Issue #4` (Integrator — the stray path on `main`), `Issue #15` (Code Reviewer — a terminal decision on PR #9 and PR #1), `Issue #12` (Configuration Manager — record the inert path). `Issue #13` closed `cr:complete` on the supersession of `PR #1`; `Issue #2`, `Issue #19` and `Issue #20` are recorded in the ledger | The fixture repair is the first work of the next iteration. No declared scope was changed, cut or deferred; no change request was deferred or rejected |
| Stakeholder decisions | No question was put to the stakeholder this iteration: no `[SCOPE_QUESTION]` and no consequential `[ASSUMPTION]` raised by any role | The stakeholder's single confirmation of the LCA milestone is not asked here; the Management Reviewer asks it at the milestone review that follows |
| Risk record | R009 retired on the recorded CI result — CI run 52006393640 executes 135 cases with 0 Skipped. R008 held at P5 × I4 = 20, its trigger a third time. R003, R005, R004, R006, R001, R007 and R002 hold the score they held | The next iteration opens with the fixture repair and the `PR #17` resubmission, then the five measures in the confrontation order, R003 first |
| Mandatory design input | No change: `docs/inputs/employee-portal-design.html` stands as the authoritative input for the UI visual layer. `Implementation Model#F11` records one departure in the built code — the `[Worker categories]` sidebar entry opens SCR-04 in no distinct state | The Implementer's rework, or a Change Request carrying `impact:architectural` if the departure is intended. The visual layer is designed against the input |
| Active Directory and Keycloak | No change. Both remain operated by Infrastructure (STK-004); no request was raised to them and none is queued | The OIDC credentials are with the development team and the AD read is read-only (CON-003, CON-002); neither is a gate |
| Environment | CI `test` job moved to `ubuntu-latest` for the approved `postgres:18` service container (`Issue #19`, architect decision recorded); CI run 52006393640 on `iteration/E3` executes 135 cases with 0 Skipped and 12 failed at the fixture; `main` at run 51961594495, commit `b36ad169`, success | The CI gap R009 registered is closed. The remaining blocker is the integration fixture (`Issue #16`, `Issue #21`), raised as R008 |

### Inception iteration 1 — the closed record of the previous iteration

| Item | Change at that iteration | Effect on the plan |
|---|---|---|
| Change Request ledger | No change request existed — the Change Control Manager wrote no entry, and the ledger artifact is not created until a change request exists | None; no declared scope was changed, cut or deferred |
| Stakeholder decisions | No question was put to the stakeholder beyond the declared scope: no `[SCOPE_QUESTION]` and no consequential `[ASSUMPTION]` raised by any role | The stakeholder's single confirmation of the LCO milestone had not yet been asked; the Management Reviewer asked it at that milestone review |
| Active Directory and Keycloak | No change. Both remain operated by Infrastructure (STK-004); no request was raised to them and none was queued | The OIDC client's credentials are with the development team and the AD read path is read-only; Elaboration 1 needed neither a gate nor a queue (CON-003, CON-002) |
| Mandatory design input | No change: `docs/inputs/employee-portal-design.html` stands as the authoritative input for the UI visual layer | No departure from it claimed by any artifact |
| Environment | The build pipeline went live on `main` and green (run 51853637796) | Elaboration 1 pushed its first test into a route that already ran |

### Elaboration iteration 2 — the closed record of the previous iteration

| Item | Change at that iteration | Effect on the plan |
|---|---|---|
| Change Request ledger | Five issues open, each with an owner role: `Issue #6`, `Issue #10`, `Issue #11`, `Issue #4`, `Issue #12`. `Issue #2` closed — the solution sync is idempotent on `main` at `744b1e1` | All five were Elaboration 3's work. No declared scope was changed, cut or deferred |
| Stakeholder decisions | No question was put to the stakeholder: no `[SCOPE_QUESTION]` and no consequential `[ASSUMPTION]` raised by any role | The stakeholder's single confirmation of the LCA milestone was not asked there and was not asked by this Project Manager |
| Risk record | R009 raised at P3 × I3 = 9, Significant; R008 re-scored upward from P4 × I4 = 16 to P5 × I4 = 20, High; no risk retired | Elaboration 3 opened with the residual rework and the CI PostgreSQL service, then the five measures |
| Mandatory design input | No change: `docs/inputs/employee-portal-design.html` stood as the authoritative input. `Implementation Model#F9` recorded a departure in the built code, since closed by `PR #14` | Corrected in the rework |
| Active Directory and Keycloak | No change; no request raised to Infrastructure (STK-004) | Neither was a gate |
| Environment | The build of this project was green on `main` at run 51961594495, commit `b36ad169`; the PostgreSQL integration cases reported Skipped (`Issue #10`) | `Issue #10` was a precondition of the three store measures executing in the pipeline |

## Rework Required
Findings open at this assessment: **21 records on 10 artifacts — 0 Critical, 4 Major, 15 Minor, 2 Info**. The milestone review that follows re-inspects every one. Each line names the owner role; closure belongs to the lens that recorded the finding.

| Finding | Artifact | Lens | Owner | Level |
|---|---|---|---|---|
| Implementation Model#F1 | Implementation Model | Reviewer | Implementer, with the Integrator | Major |
| Use-Case Model#F2 | Use-Case Model | Reviewer | System Analyst | Major |
| Change Request#F1 | Change Request | Reviewer | Change Control Manager | Major |
| Iteration Assessment#F3 | Iteration Assessment | Management Reviewer | Project Manager | Major |
| Software Architecture Document#F5 | Software Architecture Document | Reviewer | Software Architect | Minor |
| Software Architecture Document#F6 | Software Architecture Document | Reviewer | Software Architect | Minor |
| Risk List#F2 | Risk List | Management Reviewer | Project Manager | Minor |
| Iteration Plan#F7 | Iteration Plan | Reviewer | Project Manager | Minor |
| Iteration Plan#F6 | Iteration Plan | Management Reviewer | Project Manager | Minor |
| Test Evaluation Summary#F3 | Test Evaluation Summary | Reviewer | Test Manager | Minor |
| Test Evaluation Summary#F5 | Test Evaluation Summary | Reviewer | Test Manager | Minor |
| Test Evaluation Summary#F6 | Test Evaluation Summary | Reviewer | Test Manager | Minor |
| Test Evaluation Summary#F7 | Test Evaluation Summary | Reviewer | Test Manager | Minor |
| Iteration Assessment#F2 | Iteration Assessment | Management Reviewer | Project Manager | Minor |
| Test Case#F2 | Test Case | Reviewer | Test Designer | Minor |
| Development Case#F2 | Development Case | Reviewer | Process Engineer | Minor |
| Use-Case Model#F3 | Use-Case Model | Reviewer | System Analyst | Minor |
| Implementation Model#F11 | Implementation Model | Code Reviewer | Implementer | Minor |
| Implementation Model#F13 | Implementation Model | Code Reviewer | Implementer | Minor |
| Implementation Model#F10 | Implementation Model | Code Reviewer | Integrator, Tester | Info |
| Implementation Model#F12 | Implementation Model | Code Reviewer | Implementer, Deployment Manager | Info |

No Critical finding is open: nothing this iteration leaves requires the stakeholder to unblock it.

**`Implementation Model#F1` is the finding that decides the milestone.** The mechanisms are on the integration line through `PR #14`, and the iteration-close `PR #17` is open and held on the fixture defect (`Issue #16`, `Issue #21`). No baseline is tagged and no Architecture Baseline Gate verdict exists.

**The Project Manager's own are corrected in the artifacts at this assessment.** `Risk List#F2` — the grant paragraph restates the three Highest-exposure risks as R008 (20), R003 (15) and R005 (10), all avoided, and names R009 separately as Significant (P3 × I3 = 9), retired. `Iteration Plan#F6` and `#F7` — the plan gives one exposure for R008 and cites the Risk List for the score. `Iteration Assessment#F2` and `#F3` — the Elaboration 2 record restated against what the artifacts hold and against the finding ledger. Closure is the lens's act.

**The findings against the other artifacts rest with their owners:** the Software Architecture Document's R008 exposure and confrontation order; the Test Evaluation Summary's CI run, its High-risk count, its omitted `nature:defect` issues and its iteration-dating lines; the Test Case's R008 exposure; the Development Case's and Use-Case Model's diagram captions; the Change Request ledger's missing `Issue #13` row; `Use-Case Model#F2` and the two trace links it names; `Implementation Model#F11`, `#F13`, `#F10` and `#F12` on the `[Worker categories]` state, the error middleware, the PostgreSQL cases in CI and the composition root.

```plantuml
@startuml
title Iteration Assessment - Elaboration iteration 3: the chain as it ran, and where it broke

start
partition "Stretches 1 - 3: Requirements, Environment, Analysis & Design" {
  :Use-Case Model, Supplementary Specification, Vision;
  :the two SUSPECT links SEQ-002 to UC-003 and SEQ-008 to UC-002 cleared;
  :Development Case, docs/CONTRIBUTING.md;
  :Software Architecture Document, Design Model, Persistent Data Classes;
  note right
    The eleven use-case specifications and the design hold.
  end note
}
partition "Stretch 4: Implementation (Medium) - the rework landed on the integration line" {
  :Implementer - PR #14 (feature/E3-R003-clocking-press to iteration/E3):
  the OIDC client wired, the entry points exposed, the clocking card
  generates and posts the pressId, NewsStore, CategoryLinkRepository,
  the Pages-layer tests and the FR-005 export contract against PostgreSQL;
  :Integrator - Issue #10 and Issue #19: a postgres:18 service container
  in the CI test job and CUBA_PORTAL_TEST_POSTGRES exported;
  :Code Reviewer - PR #14 APPROVED (review 6516640719), 9 of 9 SAD modules.
  Implementation Model#F8, Implementation Model#F2 and
  Implementation Model#F9 closed. Implementation Model#F11 and
  Implementation Model#F13 Minor, Implementation Model#F10 and
  Implementation Model#F12 Info;
  note right
    The six-project layout stays deferred: Implementation Model#F1.
  end note
}
partition "The break: the first CI run that executes the store" {
  :CI run 52006393640 on iteration/E3 (commit b83e3182):
  135 cases executed, 0 Skipped, 12 FAILED at the integration fixture;
  :Issue #16 severity:blocker - schema apply and TRUNCATE in
  PostgresTestDatabase.PrepareAsync;
  :Issue #21 severity:major - parallel integration classes TRUNCATE
  the shared database;
  :the iteration-close PR #17 (iteration/E3 to main) is held;
  note right
    The first execution of the store cases. A fixture failure is not a
    verdict on the invariant it carries.
  end note
}
partition "Stretch 6: Test (Medium) - the consequence" {
  :Test Designer - a Test Case bound to each of the five measures;
  :Tester - NO measure reached its assertion: 0 of 5 taken;
  :Test Analyst - coverage stated with the gap named;
  :Test Manager - Test Evaluation Summary: five bound, none taken,
  the record that blocks each named;
  note right
    A measure not taken is not a measure passed.
  end note
}
partition "Stretches 5, 7, 8: Project Management, Deployment, Configuration & Change Management" {
  :Iteration Plan and Risk List delivered;
  :Deployment View of the Software Architecture Document;
  :docs/BRANCHING_STRATEGY.md, Change Request ledger - 8 open, one executor each;
}
partition "Iteration close - Project Manager" {
  :judge each exit criterion E1 - E10: four met, six not met;
  :re-score on the record: R009 retired on the removed cause,
  R008 held at P5 x I4 = 20, the other five hold their score;
  :write this Iteration Assessment;
  note right
    The milestone is not declared here. This record does not gate the
    phase: the LCA milestone review that follows reads it.
  end note
}
partition "LCA milestone review - not yet run" {
  :Reviewer, Business Reviewer, Management Reviewer, Review Coordinator;
  :Management Reviewer asks the stakeholder once;
  note right
    Human gate: queue time in days, apart from agent time,
    ceiling 14 days, then the process suspends (R007).
  end note
}
stop
@enduml
```

### Adjustments for Elaboration 2

| # | Adjustment | Owner |
|---|---|---|
| A1 | Elaboration 2 opens with the rework, not with the measures: the Implementer wires the OIDC client CON-003 already provides and exposes the entry points the Design Model names (Issue #6), and the Integrator makes the solution sync idempotent (Issue #2). The Architecture Baseline Gate runs on Elaboration 2's iteration-close PR | Implementer, Integrator, then Software Architect |
| A2 | The five measures then run in the confrontation order this plan sets — R003 → R006, R001 → R004 → R005 — against the Test Cases already bound to them. No clocking write, directory read, export or audited write is implemented ahead of the measure that confirms its decision | Tester |
| A3 | R008 is carried into Elaboration 2 at P4 × I4 = 16, High, avoided by the rework. Its contingency is a further Elaboration iteration if Elaboration 2 closes with the measures still not taken. Adding agent roles in parallel is not the remedy: the discipline order is sequential and an iteration ends when its exit criteria pass | Project Manager |
| A4 | The LCA milestone slips: the phase now needs an iteration its roadmap did not plan. Elaboration 2's plan restates the coarse roadmap to three Elaboration iterations and moves the Construction schedule it baselines by one — the roadmap is restated at that stage, not here. Declared scope is neither cut nor deferred | Project Manager |
| A5 | The Iteration Plan's Elaboration forecast is replaced by the measured actual — 64,100,372 tokens, 3:22:40.6582481 of agent time, 13 artifacts and 707,677 characters. The Construction forecast is built on it; no per-iteration velocity is derived from a phase figure; no token budget is declared | Project Manager |
| A6 | Both Major findings the LCO milestone left — `Software Architecture Document#F1` and `Test Evaluation Summary#F1` — go to the Reviewer lens for closure in Elaboration 2's review round; a Major finding holds the milestone while it stands | Reviewer, then the owning roles |
| A7 | The artifact surface is reported at every iteration close: 707,677 characters across 13 artifacts, the Design Model the largest at 160,809. No threshold is set from one iteration; the Process Engineer reviews the tailoring against the trend | Project Manager, Process Engineer |

### Inception iteration 1 — the closed record of the previous iteration

Findings open against the artifacts of that iteration at the Inception assessment: **none**. The LCO milestone review that followed re-inspected every artifact and recorded its own findings; the two Major findings it left — `Software Architecture Document#F1` and `Test Evaluation Summary#F1` — and the Minor findings on the Iteration Plan, the Risk List and the Vision were carried into Elaboration under the stakeholder's direction that they be fixed and closed there.

#### Adjustments Inception set for Elaboration 1

| # | Adjustment | Owner |
|---|---|---|
| A1 | The Iteration Plan's work-item list names the Test Evaluation Summary — the Evaluation Mission — as an expected deliverable of the Test Manager's stage at every iteration close; exit criterion E8 is rewritten to say that an artifact whose condition is unmet is absent, and the summary is no longer named as unwritten | Project Manager |
| A2 | Elaboration 1 opens with the idempotency decision of R003 in the Design Model, on the SAD's ADR as input and not as answer: the key is fixed in the design and a test shows one row for a replayed press, before any clocking code exists | Designer, then Tester |
| A3 | Elaboration 1's fine plan carries the confrontation order the SAD's Use-Case View states — R003 (UC-001), the directory read path (UC-010, R001 and R006), the export contract (UC-003, R004), the audited write (UC-004, R005) | Software Architect, Project Manager |
| A4 | The Process Engineer re-evaluates the six OPTIONAL triggers at the open of Elaboration 1; the Architectural Proof-of-Concept condition is the one that can newly hold, with R001 as its candidate | Process Engineer |
| A5 | The artifact surface is reported at every iteration close: ten artifacts and 180,018 characters at the Inception close, with the SAD the largest. Elaboration adds the Design Model, the detailed use cases and the test cases to that surface. No threshold is set from one iteration | Project Manager, Process Engineer |
| A6 | The measurement of R007 starts at the LCO milestone review that followed: the queue time of the stakeholder's single confirmation is reported in the Elaboration 1 assessment, apart from agent time | Project Manager |

### Elaboration iteration 2 — the closed record of the previous iteration

Findings open at that assessment: **21 records on 8 artifacts — 0 Critical, 6 Major, 14 Minor, 1 Info**. The milestone review that followed re-inspected every one: 4 Major (`Change Request#F1`, `Implementation Model#F1`, `Iteration Assessment#F3`, `Use-Case Model#F2`) and 13 Minor remained, while `Design Model#F1` – `#F4`, `Software Architecture Document#F3`, `#F4`, `Test Evaluation Summary#F2`, `#F4`, `Test Case#F1`, `Development Case#F1`, `Iteration Plan#F4`, `#F5`, `Iteration Assessment#F1`, `Implementation Model#F2`, `#F8` and `#F9` were closed as Resolved.

