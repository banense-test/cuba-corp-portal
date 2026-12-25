## Document Control

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved

## Iteration Objectives
This is Inception iteration 1 — the project's first iteration and the only one Inception plans. It establishes the baseline the LCO milestone review inspects.

| Objective | Basis | Evidence that closes it |
|---|---|---|
| Establish the process that governs the work | Development Case tailors the IARI baseline: Business Modeling inactive, no OPTIONAL artifact fired, version policy recorded | Development Case, `docs/CONTRIBUTING.md` |
| Fix the scope in a model the rest of the project traces to | 11 declared FRs (FR-001 – FR-011) realised by 11 use cases; 16 constraints; 4 NFR thresholds; 3 business goals | Use-Case Model, Supplementary Specification, Vision |
| Put the project under active risk management | R001 – R007 scored on the IARI scale, each with a strategy, a mitigation and a contingency | Risk List |
| Fix a candidate architecture good enough to start Elaboration | The 3 architecturally significant UCs (UC-001, UC-003, UC-010) analysed against CON-002/CON-016, NFR-002 and NFR-004 | Software Architecture Document |
| Leave a working build environment behind | One repository, CI and a build the next iteration pushes code into | Implementation Model in the SCM |
| Declare how the portal reaches the estate Infrastructure operates | CON-005, CON-007 | `docs/DEPLOYMENT_STRATEGY.md` |
| Declare the branching and baseline scheme | Iteration-close PR, baseline tags | `docs/BRANCHING_STRATEGY.md` |

No use case is implemented in Inception: this iteration delivers the baseline the milestone is judged on, not a working slice of the portal.

## Plan and Milestones
### Coarse roadmap — milestone sequence and iteration boundaries

Six iterations across the four phases. The count comes from the 6 ± 3 rule applied to this project's risk profile: one Inception iteration, two Elaboration, two Construction, one Transition.

| Milestone | Phase | Iterations | What the milestone certifies |
|---|---|---|---|
| LCO | Inception | Inception 1 | Stakeholders agree the scope, the project is viable, initial risks are identified and classified. |
| LCA | Elaboration | Elaboration 1 – 2 | The architecture baseline holds; the significant risks are confronted; the executable architecture exists. |
| IOC | Construction | Construction 1 – 2 | The product is complete enough for internal release: all 11 use cases implemented and tested. |
| PR | Transition | Transition 1 | The release reaches the estate Infrastructure operates; the portal is in use. |

```plantuml
@startgantt
title Cuba Corp Portal - iteration sequence and human gates - UNANCHORED

-- Inception --
[Inception 1] lasts 1 day
[LCO milestone review] happens at [Inception 1]'s end
-- Elaboration --
[Elaboration 1] lasts 1 day
[Elaboration 2] lasts 1 day
[LCA milestone review] happens at [Elaboration 2]'s end
-- Construction --
[Construction 1] lasts 1 day
[Construction 2] lasts 1 day
[IOC milestone review] happens at [Construction 2]'s end
-- Transition --
[Transition 1] lasts 1 day
[PR milestone review] happens at [Transition 1]'s end

note bottom
UNANCHORED: no project start date, no calendar date projected.
Bar width is one PlantUML tick - an ordinal placeholder for the
iteration sequence. No duration in days, weeks or person-anything is
claimed: an iteration ends when its exit criteria pass.
A human gate is a risk, not an estimate - ceiling 14 days of queue time,
then the process suspends (R007). Human queue time is reported apart
from agent time and is never added to it.
end note
@endgantt
```

**Why the iteration count is distributed this way.** Elaboration carries two iterations because all five avoided risks (R003 idempotent retry, R004 export contract, R005 audit mechanism, R006 LDAP read against NFR-002, R001 attribute completeness) are retired there and nowhere else — the rubber profile's 20 % share is stretched against an architectural risk profile this project genuinely has. Construction takes two iterations and not three: the declared scope is 11 use cases on one .NET application with the visual layer already fixed by the mandatory design input, so its artifact surface is small and the cost of re-reading it each iteration stays bounded. Transition takes one iteration: an internal deployment to an estate Infrastructure already operates, no user training deliverable, no migration. Total 6 iterations sits inside the 6 ± 3 rule; fewer than three would leave the architectural risks unexposed, more than nine would be process overhead.

**Agent role profile per phase** (the roles the IARI process runs in that phase, per the Development Case):

| Role | Inception | Elaboration | Construction | Transition |
|---|---|---|---|---|
| ProcessEngineer | at work | at work | at work | at work |
| SystemAnalyst | at work | at work | at work | at work |
| RequirementsSpecifier | — | at work | at work | — |
| UserInterfaceDesigner | — | at work | at work | — |
| SoftwareArchitect | at work | at work | at work | at work |
| Designer | — | at work | at work | at work |
| DatabaseDesigner | — | at work | at work | at work |
| CapsuleDesigner | takes no stage (real-time-system = false) | | | |
| Implementer | — | at work | at work | at work |
| CodeReviewer | — | at work | at work | at work |
| Integrator | at work | at work | at work | at work |
| ProjectManager | at work | at work | at work | at work |
| TestManager | at work | at work | at work | at work |
| TestDesigner | — | at work | at work | at work |
| Tester | — | at work | at work | at work |
| TestAnalyst | — | at work | at work | at work |
| TechnicalWriter | — | — | at work | at work |
| DeploymentManager | at work | at work | — | at work |
| ConfigurationManager | at work | at work | at work | at work |
| ChangeControlManager | at work (once a CR exists) | at work | at work | at work |
| BusinessProcessAnalyst | takes no stage (business-process-led = false) | | | |
| SoftwareArchaeologist | takes no stage (Discovery inactive) | | | |
| Reviewer, BusinessReviewer, ManagementReviewer, ReviewCoordinator | LCO review lenses | LCA review lenses | IOC review lenses | PR review lenses |

**Boundaries that constrain the sequence.** A subsystem cannot be planned before its architectural dependency is resolved: the LDAP read path (CON-002, R001, R006) and the audited-write mechanism (NFR-001, R005) are Elaboration decisions, so no Construction iteration implements UC-010, UC-004 or any audited write ahead of them. The offline retry semantics of UC-001 (R003) is likewise an Elaboration obligation. Implementation order in Construction therefore follows: clocking core (UC-001, UC-002) → news (UC-005 – UC-009) → directory and category (UC-010, UC-011) → HR correction and export (UC-003, UC-004).

**Spend and forecast.** No phase has closed, so there is no measured actual and no forecast is invented. No token budget is declared for this project — no box exists, so nothing is cut or deferred to fit one. Agent stretches are quoted in tokens consumed and elapsed agent time once a phase closes; human gates are quoted separately in days of queue time. The two are never summed.

### Current iteration plan — Inception 1

The critical chain: the sequential agent stretches from iteration start to the LCO gate.

```plantuml
@startuml
title Iteration Plan - Inception iteration 1 critical chain: sequential agent stretches to the LCO gate

start
partition "Stretch 1 - Environment (High)" {
  :Process Engineer
  Development Case, docs/CONTRIBUTING.md;
}
partition "Stretch 2 - Requirements (Critical)" {
  :System Analyst
  Vision, Use-Case Model, Supplementary Specification;
}
partition "Stretch 3 - Project Management (High)" {
  :Project Manager
  Iteration Plan, Risk List;
}
partition "Stretch 4 - Analysis & Design (Medium)" {
  :Software Architect
  Software Architecture Document - candidate architecture;
}
partition "Stretch 5 - Implementation (Medium)" {
  :Integrator
  Implementation Model in the SCM - build environment setup;
}
partition "Stretch 6 - Test (Low) / Deployment (Low)" {
  :Test Manager
  Test Evaluation Summary - only once there is something to record;
  :Deployment Manager
  docs/DEPLOYMENT_STRATEGY.md;
}
partition "Stretch 7 - Configuration & Change Management (Medium)" {
  :Configuration Manager
  docs/BRANCHING_STRATEGY.md;
  :Change Control Manager
  Change Request - only once a change request exists;
}
partition "Stretch 8 - Iteration close (Project Manager)" {
  :Integrator merges the iteration-close PR, tags the baseline;
  :Project Manager writes the Iteration Assessment;
  note right
    Written at the iteration's end and BEFORE the milestone
    review that reads it. It does not gate the phase.
  end note
}
partition "LCO milestone review - human gate" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
  :Management Reviewer asks the stakeholder once,
  whether the milestone is confirmed and the phase sanctioned;
  note right
    Human gate: queue time in days, never added to agent time.
    Ceiling 14 days, then the process suspends (R007).
  end note
}
stop

legend right
No stretch carries a spend figure: no phase has closed,
so no measured actual exists and no forecast is invented.
No token budget is declared for this project - no box, no cut,
no deferred scope.
Concurrency: Stretch 6 and Stretch 7 are the only pairs the
process leaves unordered; the rest run in the discipline order above.
endlegend
@enduml
```

**Work items, owners and exit criteria of this iteration.** No work item is sized: no measured actual exists for any phase, and no human-team unit is used in its place.

| # | Work item | Owner | Produces | Exit criterion |
|---|---|---|---|---|
| 1 | Development Case and contribution guide | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | The Development Case carries the project's tailoring: Business Modeling inactive, `real-time-system = false`, six OPTIONAL triggers recorded not fired, version policy recorded. |
| 2 | Vision, use-case model, supplementary specification | System Analyst | Vision, Use-Case Model, Supplementary Specification | 11 use cases trace 1:1 to FR-001 – FR-011; the 3 architecturally significant UCs are specified with their flows; the four NFR thresholds carry numbers. |
| 3 | Project initiation — iteration plan and risk list | Project Manager | Iteration Plan, Risk List | R001 – R007 scored on the IARI scale with magnitude = their exposure's band, a strategy each, mitigation and contingency each, and every edge registered. |
| 4 | Candidate architecture | Software Architect | Software Architecture Document | A candidate architecture that decides the LDAP read path (CON-002), the audited-write mechanism (NFR-001), the idempotent retry (UC-001 A1) and anchors `net10.0` with PostgreSQL 18 (NFR-004). |
| 5 | Build environment setup | Integrator | Implementation Model in the SCM | One repository with CI and a build the first Elaboration iteration pushes code into. |
| 6 | Test evaluation summary | Test Manager | Test Evaluation Summary — only once there is something to record | Nothing to record in Inception: no test has run. Not written this iteration, and no exit criterion names it. |
| 7 | Deployment strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | States how a build reaches the Windows Server estate Infrastructure operates (CON-005) and the corporate-network-only access (CON-007). |
| 8 | Branching strategy | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | Branch naming, integration line, baseline tag scheme. |
| 9 | Change request management | Change Control Manager | Change Request — only once a change request exists | Nothing to record: no change request has been raised. Not written this iteration. |
| 10 | Iteration assessment | Project Manager | Iteration Assessment | Written at the iteration's end, before the milestone review that reads it. |
| 11 | LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Inspection verdicts | Every lens inspects its artifacts; the Review Coordinator verifies; the Management Reviewer asks the stakeholder once. |

Not run this iteration, and named by no exit criterion above: any Business Modeling stage (business-process-led = false), any Capsule Designer stage (real-time-system = false), any Software Archaeologist stage (Discovery inactive), and any OPTIONAL artifact — none of the six triggers fired.

### Next iteration plan — Elaboration 1

Planned at the open of the next iteration, from the LCO review's findings. Nothing beyond the following boundary is planned there yet.

| Entry | Boundary fixed now |
|---|---|
| Phase open | The Requirements stages of Elaboration 1: Use-Case Specification (System Analyst), Use-Case Detail & NFR Thresholds (Requirements Specifier), Use-Case Storyboard (User Interface Designer) — the remaining 8 use cases detailed against the mandatory design input `docs/inputs/employee-portal-design.html`. |
| Risk confronted first | R001 and R006: the live read-only LDAP read exercised against the three offices and measured end to end against NFR-002's 3 seconds; R003, R004 and R005 decided in the Design Model. |
| Process Engineer re-evaluates | The six OPTIONAL triggers at the open of the iteration — the Architectural Proof-of-Concept condition (`Elaboration phase + at least one technical risk requiring empirical validation`) is the one that can newly hold, with R001 as the candidate. |
| Fine plan | Not written here: it is built at the open of Elaboration 1 from the LCO review findings and the spend this closed iteration actually delivered. |

### Current iteration plan

The critical chain: the sequential agent stretches from iteration start to the LCO gate.

```plantuml
@startuml
title Iteration Plan - Inception iteration 1 critical chain: sequential agent stretches to the LCO gate

start
partition "Stretch 1 - Environment (High)" {
  :Process Engineer
  Development Case, docs/CONTRIBUTING.md;
}
partition "Stretch 2 - Requirements (Critical)" {
  :System Analyst
  Vision, Use-Case Model, Supplementary Specification;
}
partition "Stretch 3 - Project Management (High)" {
  :Project Manager
  Iteration Plan, Risk List;
}
partition "Stretch 4 - Analysis & Design (Medium)" {
  :Software Architect
  Software Architecture Document - candidate architecture;
}
partition "Stretch 5 - Implementation (Medium)" {
  :Integrator
  Implementation Model in the SCM - build environment setup;
}
partition "Stretch 6 - Test (Low) / Deployment (Low)" {
  :Test Manager
  Test Evaluation Summary - only once there is something to record;
  :Deployment Manager
  docs/DEPLOYMENT_STRATEGY.md;
}
partition "Stretch 7 - Configuration & Change Management (Medium)" {
  :Configuration Manager
  docs/BRANCHING_STRATEGY.md;
  :Change Control Manager
  Change Request - only once a change request exists;
}
partition "Stretch 8 - Iteration close (Project Manager)" {
  :Integrator merges the iteration-close PR, tags the baseline;
  :Project Manager writes the Iteration Assessment;
  note right
    Written at the iteration's end and BEFORE the milestone
    review that reads it. It does not gate the phase.
  end note
}
partition "LCO milestone review - human gate" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
  :Management Reviewer asks the stakeholder once,
  whether the milestone is confirmed and the phase sanctioned;
  note right
    Human gate: queue time in days, never added to agent time.
    Ceiling 14 days, then the process suspends (R007).
  end note
}
stop

legend right
No stretch carries a spend figure: no phase has closed,
so no measured actual exists and no forecast is invented.
No token budget is declared for this project - no box, no cut,
no deferred scope.
Concurrency: Stretch 6 and Stretch 7 are the only pairs the
process leaves unordered; the rest run in the discipline order above.
endlegend
@enduml
```

**Work items, owners and exit criteria.** No work item is sized: no measured actual exists for any phase, and no human-team unit is used in its place.

| # | Work item | Owner | Produces | Exit criterion |
|---|---|---|---|---|
| 1 | Development Case and contribution guide | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | The Development Case carries the project's tailoring: Business Modeling inactive, `real-time-system = false`, six OPTIONAL triggers recorded not fired, version policy recorded. |
| 2 | Vision, use-case model, supplementary specification | System Analyst | Vision, Use-Case Model, Supplementary Specification | 11 use cases trace 1:1 to FR-001 – FR-011; the 3 architecturally significant UCs are specified with their flows; the four NFR thresholds carry numbers. |
| 3 | Project initiation — iteration plan and risk list | Project Manager | Iteration Plan, Risk List | R001 – R007 scored on the IARI scale with magnitude = their exposure's band, a strategy each, mitigation and contingency each, and every edge registered. |
| 4 | Candidate architecture | Software Architect | Software Architecture Document | A candidate architecture that decides the LDAP read path (CON-002), the audited-write mechanism (NFR-001), the idempotent retry (UC-001 A1) and anchors `net10.0` with PostgreSQL 18 (NFR-004). |
| 5 | Build environment setup | Integrator | Implementation Model in the SCM | One repository with CI and a build the first Elaboration iteration pushes code into. |
| 6 | Test evaluation summary | Test Manager | Test Evaluation Summary — only once there is something to record | Nothing to record in Inception: no test has run. Not written this iteration, and no exit criterion names it. |
| 7 | Deployment strategy | Deployment Manager | `docs/DEPLOYMENT_STRATEGY.md` | States how a build reaches the Windows Server estate Infrastructure operates (CON-005) and the corporate-network-only access (CON-007). |
| 8 | Branching strategy | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | Branch naming, integration line, baseline tag scheme. |
| 9 | Change request management | Change Control Manager | Change Request — only once a change request exists | Nothing to record: no change request has been raised. Not written this iteration. |
| 10 | Iteration assessment | Project Manager | Iteration Assessment | Written at the iteration's end, before the milestone review that reads it. |
| 11 | LCO milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | Inspection verdicts | Every lens inspects its artifacts; the Review Coordinator verifies; the Management Reviewer asks the stakeholder once. |

Not run this iteration, and named by no exit criterion above: any Business Modeling stage (business-process-led = false), any Capsule Designer stage (real-time-system = false), any Software Archaeologist stage (Discovery inactive), and any OPTIONAL artifact — none of the six triggers fired.

### Next iteration plan

The next iteration is Elaboration 1. Its fine plan is built at its open, from the LCO review's findings and the spend this closed iteration actually delivered. Nothing beyond the boundary below is planned.

| Entry | Boundary fixed now |
|---|---|
| Phase open | The Requirements stages of Elaboration 1: Use-Case Specification (System Analyst), Use-Case Detail & NFR Thresholds (Requirements Specifier), Use-Case Storyboard (User Interface Designer) — the remaining 8 use cases detailed against the mandatory design input `docs/inputs/employee-portal-design.html`. |
| Risk confronted first | R001 and R006: the live read-only LDAP read exercised against the three offices and measured end to end against NFR-002's 3 seconds; R003, R004 and R005 decided in the Design Model. |
| Process Engineer re-evaluates | The six OPTIONAL triggers at the open of the iteration — the Architectural Proof-of-Concept condition (`Elaboration phase + at least one technical risk requiring empirical validation`) is the one that can newly hold, with R001 as the candidate. |
| Fine plan | Not written here: it is built at the open of Elaboration 1 from the LCO review findings and the spend this closed iteration actually delivered. |

## Resources

The roles at work in this iteration, per the Development Case's tailoring of the IARI process. All 26 roles are active in the project; the table records only what each does here.

| Role | Discipline | At work in Inception 1 | What it produces |
|---|---|---|---|
| Process Engineer | Environment (High) | yes | Development Case, `docs/CONTRIBUTING.md` |
| System Analyst | Requirements (Critical) | yes | Vision, Use-Case Model, Supplementary Specification |
| Project Manager | Project Management (High) | yes | Iteration Plan, Risk List, Iteration Assessment |
| Software Architect | Analysis & Design (Medium) | yes | Software Architecture Document — candidate architecture |
| Integrator | Implementation (Medium) | yes | Implementation Model in the SCM — build environment setup |
| Test Manager | Test (Low) | yes | Test Evaluation Summary — nothing to record yet, so not written |
| Deployment Manager | Deployment (Low) | yes | `docs/DEPLOYMENT_STRATEGY.md` |
| Configuration Manager | Configuration & Change Management (Medium) | yes | `docs/BRANCHING_STRATEGY.md` |
| Change Control Manager | Configuration & Change Management (Medium) | yes | Change Request — once a change request exists |
| Reviewer, Business Reviewer, Management Reviewer, Review Coordinator | LCO milestone review lenses | yes | inspection verdicts, the Review Record |
| Business Process Analyst | Business Modeling | no — business-process-led = false | — |
| Capsule Designer | Analysis & Design | no — real-time-system = false | — |
| Software Archaeologist | Discovery (inactive) | no | — |
| Requirements Specifier, User Interface Designer, Designer, Database Designer | Analysis & Design / Requirements | no — first stage is in Elaboration | — |
| Implementer, Code Reviewer | Implementation | no — first stage is in Elaboration | — |
| Test Designer, Tester, Test Analyst | Test | no — first stage is in Elaboration | — |
| Technical Writer | Deployment | no — first stage is in Construction | — |

Concurrency is low by design: the discipline order in the critical chain is sequential, and the only pair the process leaves unordered is the Test Manager / Deployment Manager stretch against the Configuration & Change Management stretch. Adding parallelism here would buy clock and cost tokens without changing the gate.

Effort and spend are not quoted in any unit other than the two this project measures: tokens consumed and elapsed agent time once a phase closes, and days of human queue time at the gate — reported apart, never summed.

## Use Cases and Scenarios Addressed

No use case is implemented in Inception. This iteration addresses the model and the architectural exposure of all 11.

| UC | Name | Area | How Inception 1 addresses it | Detailed in Inception |
|---|---|---|---|---|
| UC-001 | Clock in / Clock out | UC01 | Surveyed; specified with its alternative flows A1 (offline retry), A2 (pair complete), A3 (open at midnight); architectural exposure — R003 | yes |
| UC-002 | View own clocking history (current month) | UC01 | Surveyed; specified | — |
| UC-003 | Export monthly clocking report (CSV) | UC01 | Surveyed; specified with the eight-column contract; architectural exposure — R004 | yes |
| UC-004 | Correct or insert a clocking | UC01 | Surveyed; specified; architectural exposure — the audited write of NFR-001, R005 | — |
| UC-005 | Read and filter news | UC02 | Surveyed; specified | — |
| UC-006 | Publish news | UC02 | Surveyed; specified | — |
| UC-007 | Edit published news | UC02 | Surveyed; specified | — |
| UC-008 | Unpublish news | UC02 | Surveyed; specified | — |
| UC-009 | Feature or unfeature news | UC02 | Surveyed; specified | — |
| UC-010 | Search employee directory | UC03 | Surveyed; specified; architectural exposure — CON-002/CON-016 read path, R001, R006 | yes |
| UC-011 | Assign or clear worker category | UC03 | Surveyed; specified; architectural exposure — the only write about a person, NFR-001 | — |

Declared scope coverage: FR-001 – FR-011 all realised by a use case, 1:1, with no use case outside the declared scope and no cross-cutting mechanism (authentication, the offline retry, auditing) turned into a use case.

## Evaluation Criteria

No `AC-NNN` acceptance criterion is declared in this work order, so the declared-criterion layer of this section is empty: no criterion is invented here.

### This iteration's exit criteria — LCO

| # | Exit criterion | Where it is evidenced |
|---|---|---|
| E1 | Stakeholders agree the scope: every declared FR realised by a use case, nothing in the model outside the declared scope | Use-Case Model survey and traceability — UC-001 – UC-011; Vision scope and exclusions |
| E2 | The project is viable: a candidate architecture exists that satisfies CON-002, CON-003, CON-005, CON-016, NFR-002 and NFR-004 | Software Architecture Document |
| E3 | Initial risks are identified and classified: every registered risk scored on the IARI scale, its magnitude is its exposure's band, and its strategy, mitigation and contingency are recorded | Risk List — R001 – R007 |
| E4 | Every accepted Significant risk carries the stakeholder's grant | Risk List — R001 accepted under the Riskpolicy grant recorded for STK-003 |
| E5 | Every declared constraint and NFR threshold is captured with its identifier | Supplementary Specification; Vision constraints table — CON-001 – CON-016, NFR-001 – NFR-004 |
| E6 | The process that governs the work is recorded and the tool references are named with their owners | Development Case; `docs/CONTRIBUTING.md`, `docs/BRANCHING_STRATEGY.md`, `docs/DEPLOYMENT_STRATEGY.md` |
| E7 | The iteration closed with its own record, written before the milestone review reads it | Iteration Assessment |
| E8 | Every plan item with no work to record (Test Evaluation Summary, Change Request) is absent because its condition is unmet, not missing | This plan, work items 6 and 9 |
