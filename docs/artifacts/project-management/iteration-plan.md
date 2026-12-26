## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Iteration Objectives
Elaboration iteration 2 is the second of the iterations the phase plans. Its first work is the work that R008's avoidance names — the solution sync made idempotent (Issue #2, Integrator) and the rework of PR #1 (Issue #6, Implementer) — because no mechanism measure has a subject until a request is served and an entry point exposed. The five architecture measures follow, in the confrontation order.

| Objective | Basis | Evidence that closes it |
|---|---|---|
| Remove the cause of R008 and make the six-project layout the architecture fixes build | R008 — the risk the Risk List puts first, whose avoidance names Issue #2 (Integrator) and Issue #6 (Implementer) | `.github/workflows/ci.yml` — the solution sync idempotent (Issue #2); Implementation Model in the SCM — PR #1 reworked (Issue #6); the Code Reviewer's review in the Review Record; the Architecture Baseline Gate verdict |
| Measure the five architecture risks against a running product | R003, R005, R004, R006, R001 — each cause is removed in the design the Design Model fixes, and none is measured | Test Case — one case per measure; Test Evaluation Summary — a recorded result per measure |
| Re-score the Risk List on the recorded measure and on nothing else | Development Case, Guidelines and Procedures — Measurement policy | Risk List — Risk score movement |
| Certify the architecture baseline and prove the architecture | The LCA exit criteria: the architecture is baselined, the highest technical risks are retired, Construction is viable | Software Architecture Document — the Architecture Baseline Gate verdict on the iteration-close PR; Test Evaluation Summary |
| Correct what the Elaboration 1 review recorded against the design, the architecture and the test artifacts | Review Record — Findings, LCA milestone of Elaboration 1 | The artifact each finding names; the lens that recorded the finding closes it |
| Keep this plan and the risk record current against what the iteration proves | Development Case, Guidelines and Procedures — Measurement policy | Risk List — Risk score movement; Iteration Plan — Evaluation Criteria |

No use case is delivered to an employee in this iteration: Elaboration produces the architecture baseline, the design and the proven architecture, not a released slice of the portal.

## Plan and Milestones

### Coarse roadmap — milestone sequence and iteration boundaries

Six iterations across the four phases. The count comes from the 6 ± 3 rule applied to this project's risk profile: one Inception iteration, two Elaboration, two Construction, one Transition. Inception is closed; this section now carries the Construction schedule as the baseline the Construction iterations build against.

| Milestone | Phase | Iterations | What the milestone certifies |
|---|---|---|---|
| LCO | Inception | Inception 1 | Stakeholders agree the scope, the project is viable, initial risks are identified and classified. |
| LCA | Elaboration | Elaboration 1 – 2 | The architecture baseline holds; the significant risks are confronted and measured; the executable architecture exists. |
| IOC | Construction | Construction 1 – 2 | The product is complete enough for internal release: all 11 use cases implemented and tested. |
| PR | Transition | Transition 1 | The release reaches the estate Infrastructure operates; the portal is in use. |

```plantuml
@startgantt
title Cuba Corp Portal - iteration sequence and human gates - UNANCHORED

-- Inception --
[Inception 1] happens at [Inception 1]'s start
[LCO milestone review] happens at [Inception 1]'s end
-- Elaboration --
[Elaboration 1] happens at [LCO milestone review]'s end
[Elaboration 2] happens at [Elaboration 1]'s end
[LCA milestone review] happens at [Elaboration 2]'s end
-- Construction --
[Construction 1] happens at [LCA milestone review]'s end
[Construction 2] happens at [Construction 1]'s end
[IOC milestone review] happens at [Construction 2]'s end
-- Transition --
[Transition 1] happens at [IOC milestone review]'s end
[PR milestone review] happens at [Transition 1]'s end

note bottom
UNANCHORED: no project start date, no calendar date projected.
Each marker is one ordinal tick of the iteration sequence - no
duration in days, weeks or person-anything is claimed, because an
iteration ends when its exit criteria pass.
Measured actual of the one closed phase - Inception: 1.1 h agent time,
10.0 h stakeholder queue time, 23546362 tokens, 18 agent runs,
10 artifacts. No per-iteration velocity is derived from it.
A human gate is a risk, not an estimate - ceiling 14 days of queue
time, then the process suspends (R007). Queue time is reported apart
from agent time and is never added to it.
end note
@endgantt
```

**Why the iteration count is distributed this way.** Elaboration carries two iterations because every risk the team can retire by a design decision is retired there and nowhere else: R003 (idempotent retry, the one High risk), R005 (audited-write mechanism), R004 (export contract) and R006 (LDAP read against NFR-002) are avoided by an Elaboration stage, and R001 (attribute completeness) is confronted by a measure there. Two Elaboration iterations are needed and not one because the Design Model that fixes those decisions and the measure that confirms them do not fall in one pass of the phase's discipline order. Construction takes two iterations and not three: the declared scope is 11 use cases on one .NET application with the visual layer already fixed by the mandatory design input, so its artifact surface stays bounded. Transition takes one iteration: an internal deployment to an estate Infrastructure already operates, no user training deliverable, no migration. Total 6 iterations sits inside the 6 ± 3 rule; fewer than three would leave the architectural risks unexposed, more than nine would be process overhead.

**Agent role profile per phase** — the roles the IARI process runs in each phase, per the Development Case's tailoring:

| Role | Inception | Elaboration | Construction | Transition |
|---|---|---|---|---|
| SystemAnalyst | at work | at work | at work | at work |
| RequirementsSpecifier | — | at work | at work | — |
| UserInterfaceDesigner | — | at work | at work | — |
| ProcessEngineer | at work | at work | at work | at work |
| SoftwareArchitect | at work | at work | at work | at work |
| Designer | — | at work | at work | at work |
| DatabaseDesigner | — | at work | at work | at work |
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
| CapsuleDesigner | takes no stage — real-time-system = false | | | |
| BusinessProcessAnalyst | takes no stage — business-process-led = false | | | |
| SoftwareArchaeologist | takes no stage — Discovery inactive | | | |
| Reviewer, BusinessReviewer, ManagementReviewer, ReviewCoordinator | LCO lenses | LCA lenses | IOC lenses | PR lenses |

Working roles per phase: Inception 9, Elaboration 18, Construction 17, Transition 16. The role count is a measure of coordination surface, not of speed — adding a role that the process does not run in a phase buys nothing and costs tokens.

**Boundaries that constrain the sequence.** A subsystem cannot be planned before its architectural dependency is resolved. The Design Model places each cause inside a named element and fixes the decision the architecture left to design level — the appended clocking record (CON-010), the press key that makes a replay record one row (R003), the single audited-write mechanism (NFR-001, R005), the eight-column export contract (FR-005, R004), the live read-only directory read (CON-002, R001, R006), the two-column link (CON-016), the two authorization levels (CON-011), and the invariants the store holds (CON-006, CON-013). No Construction iteration implements a clocking write, the directory read, the export or any audited write ahead of the measure that confirms its decision. Implementation order in Construction therefore follows: clocking core (UC-001, UC-002) → news (UC-005 – UC-009) → directory and category (UC-010, UC-011) → HR correction and export (UC-003, UC-004).

The mandatory design input `docs/inputs/employee-portal-design.html` is authoritative for the UI visual layer and the target stack: the storyboards and the boundary classes follow it, and a departure from it is a Change Request with `impact:architectural`.

**Spend and forecast.** Two currencies, reported side by side and never added: agent work in tokens and in the elapsed agent time the system measures; a human gate in days of queue time — waiting, never working.

| Measure | Inception — measured actual of a closed phase | Elaboration — forecast |
|---|---|---|
| Tokens | 23,546,362 | `[ASSUMPTION — requires validation]` — not below the Inception actual. Basis: Elaboration puts 18 working roles at work against Inception's 9 and re-reads an artifact surface that adds the Design Model, the Software Architecture Document and eleven detailed use-case specifications to the 10 artifacts Inception closed with. No Elaboration iteration has been measured, so no finer figure is invented. |
| Agent elapsed time | 1.1 h | `[ASSUMPTION — requires validation]` — same basis: not below the Inception actual of 1.1 h. A per-iteration velocity is not derived from a phase figure. |
| Agent runs | 18 | — |
| Artifacts | 10 | — |
| Human gate — LCA review | 10.0 h of stakeholder queue recorded for the closed Inception phase | Not forecast. Bounded in the Risk List as R007 at the 14-day ceiling; the queue time is measured when the gate is reached and reported apart from agent time. |
| Token budget | None declared | None declared — no box exists, so nothing is cut or deferred to fit one. |

**The Construction schedule this section baselines.** Construction 1 and Construction 2 each run the phase's discipline order as the Development Case tailors it, and carry all eleven use cases between them. Construction 1 implements the clocking core and the news flows behind the decisions Elaboration measured; Construction 2 implements the directory, the category link, the HR correction and the export, and closes the iteration at IOC. No Construction iteration is planned in finer detail here: beyond the next iteration boundary, that is speculation on a velocity this project does not quote.

### Current iteration plan

The critical chain: the sequential agent stretches from the iteration start to the LCA gate, as the discipline order of the phase runs them.

```plantuml
@startuml
title Iteration Plan - Elaboration iteration 1 critical chain: the sequential agent stretches to the LCA gate

start
partition "Stretch 1 - Requirements (High)" {
  :System Analyst - Use-Case Specification
  Use-Case Model, Supplementary Specification, Vision;
  :Requirements Specifier - Use-Case Detail and NFR Thresholds
  Supplementary Specification, Use-Case Model;
  :User Interface Designer - Use-Case Storyboard
  Supplementary Specification, Use-Case Model;
  note right
    Glossary and User-Interface Prototype: trigger NOT FIRED.
    Business Process Analyst takes no stage
    (business-process-led = false).
  end note
}
partition "Stretch 2 - Environment (Medium)" {
  :Process Engineer - Development Case
  Development Case, docs/CONTRIBUTING.md;
}
partition "Stretch 3 - Analysis & Design (Critical)" {
  :Software Architect - Architecture Baseline
  Software Architecture Document;
  :Designer - Analysis Classes, Design Model;
  :Database Designer - Design Model, Persistent Data Classes;
  :User Interface Designer - Design Model, Boundary Classes and Navigation Map;
  note right
    Architectural Proof-of-Concept, Data Model and Deployment Model:
    trigger NOT FIRED. Capsule Designer takes no stage
    (real-time-system = false).
  end note
}
partition "Stretch 4 - Implementation (Medium)" {
  :Implementer - Executable Architecture
  Implementation Model in the SCM;
  :Code Reviewer - Code Review
  Review Record;
  :Software Architect - Architecture Baseline Gate;
  :Integrator - Architecture Build
  Implementation Model in the SCM;
}
partition "Stretch 5 - Project Management (Medium)" {
  :Project Manager - Elaboration Planning
  Iteration Plan, Risk List;
}
partition "Stretch 6 - Test (Medium)" {
  :Test Designer - Test Cases;
  :Tester - Architecture Test Execution;
  :Test Analyst - Test Ideas and Coverage Analysis;
  :Test Manager - Test Evaluation Summary
  the Evaluation Mission and the testability verdicts;
  note right
    Test Plan: trigger NOT FIRED - the Iteration Plan sets
    the per-iteration test scope.
  end note
}
partition "Stretch 7 - Deployment (Low)" {
  :Deployment Manager - Deployment Topology
  the Deployment View of the Software Architecture Document;
  note right
    Deployment Model: trigger NOT FIRED.
  end note
}
partition "Stretch 8 - Configuration & Change Management (Medium)" {
  :Configuration Manager - Baseline Identification Scheme
  docs/BRANCHING_STRATEGY.md;
  :Change Control Manager - Change Control
  Change Request, once a change request exists;
}
partition "Stretch 9 - Iteration close" {
  :Integrator merges the iteration-close PR and tags its baseline;
  :Project Manager writes the Iteration Assessment;
  note right
    Written at the iteration's end and BEFORE the milestone
    review that reads it. It does not gate the phase.
  end note
}
partition "LCA milestone review - human gate" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
  :Management Reviewer asks the stakeholder once - whether the
  milestone is confirmed and the phase sanctioned;
  note right
    Human gate: queue time in days, never added to agent time.
    Ceiling 14 days, then the process suspends (R007).
  end note
}
stop

legend right
Forecast spend of Elaboration 1 - ASSUMPTION, requires validation:
no Elaboration iteration has been measured. The basis is the one
closed phase, Inception - 23546362 tokens, 1.1 h agent time,
18 agent runs, 10 artifacts. Elaboration 1 puts 18 working roles at
work against Inception's 9 and re-reads a larger artifact surface,
so the forecast is not below that actual. No token budget is
declared for this project - no box, no cut, no deferred scope.
Per-stretch figures are not split: the one measured actual is a
phase figure and no per-iteration velocity is derived from it.
endlegend
@enduml
```

**Work items, owners and exit criteria.** No work item is sized in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and one phase actual exists. Each work item is a stage the IARI process runs in Elaboration, owned by the role that runs it.

| # | Work item | Owner | Produces | Exit criterion |
|---|---|---|---|---|
| 1 | Use-case specification | System Analyst | Use-Case Model, Supplementary Specification, Vision | All eleven declared use cases carry trigger, preconditions, main flow, alternative flows and postconditions, each tracing to its FR |
| 2 | Use-case detail and NFR thresholds | Requirements Specifier | Supplementary Specification, Use-Case Model | Every NFR threshold carries its unit of measure and the behaviour it rules out |
| 3 | Use-case storyboard | User Interface Designer | Supplementary Specification, Use-Case Model | The interaction flow of each architecturally significant use case is stated against the mandatory design input |
| 4 | Development Case re-confirmation | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | The six OPTIONAL triggers are recorded against this phase's facts; the measurement policy holds a closed-phase actual to forecast from; the version policy anchors `net10.0` and PostgreSQL 18 |
| 5 | Architecture baseline | Software Architect | Software Architecture Document | Nine components behind ten named interfaces, the architecture decisions, the views, and the invariants the store holds |
| 6 | Analysis classes and design model | Designer | Design Model | The decisions the architecture left to design level are fixed in a class and an interface contract, with a use-case realization per declared use case |
| 7 | Persistent data classes | Database Designer | Design Model — Persistent Data Classes | Four stored records with their constraints and indexes, and no table for an employee (CON-002, CON-016) |
| 8 | Boundary classes and navigation map | User Interface Designer | Design Model — Boundary Classes and Navigation Map | The six screens, the navigation topology, the UI patterns and the usability criteria, following `docs/inputs/employee-portal-design.html` |
| 9 | Executable architecture | Implementer | Implementation Model in the SCM | The structure the Design Model fixes is in the SCM and builds through the declared pipeline |
| 10 | Code review of the architectural mechanism | Code Reviewer | Review Record | The executable architecture carries no mechanism the architecture forbids and no path the architecture does not name |
| 11 | Architecture baseline gate | Software Architect | a gate verdict on the iteration-close PR | The architecture baseline holds against the executable architecture |
| 12 | Architecture build | Integrator | Implementation Model in the SCM | The build is green on the integration line and the baseline is tagged |
| 13 | Elaboration planning | Project Manager | Iteration Plan, Risk List | Every risk scored with its magnitude, a strategy, a mitigation and a contingency; this iteration's plan and the next; the Construction schedule baselined |
| 14 | Test cases | Test Designer | Test Case | A test case per measure the phase's risks need: the replayed press (R003), the audited write (R005), the export contract and the month boundary (R004), the directory page load (R006) and the live LDAP read (R001) |
| 15 | Architecture test execution | Tester | Test Case | Each of those measures is executed against the executable architecture and its result recorded |
| 16 | Test ideas and coverage analysis | Test Analyst | Test Case | The coverage of the declared requirements by the tests is stated, with the risk each test leaves unaddressed |
| 17 | Test evaluation summary | Test Manager | Test Evaluation Summary | The Evaluation Mission and a testability verdict per declared requirement, with the result of the architecture test execution recorded |
| 18 | Deployment topology | Deployment Manager | Software Architecture Document — Deployment View | The topology places the application and the database inside the corporate network (CON-005, CON-007, NFR-004) and deploys no Keycloak |
| 19 | Baseline identification scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | Branch naming, the integration line and the baseline tag scheme carry the iteration close |
| 20 | Change control | Change Control Manager | Change Request, once a change request exists | A change request raised in this iteration is classified, priority-assigned and decided; none raised is no entry, not a missing artifact |
| 21 | Iteration close | Integrator; Project Manager | Iteration Assessment | The iteration-close PR is merged and its baseline tagged, then the Iteration Assessment is written before the milestone review reads it |
| 22 | LCA milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | inspection verdicts, Review Record | Every LCA lens inspects its artifacts against its checklist; the Review Coordinator verifies; the Management Reviewer asks the stakeholder once |

**Risk confrontation order and the rule it follows.** The order is the architectural stage sequence the Software Architecture Document's Use-Case View states — the risk carried by the use case the architecture realizes first is confronted first: **R003** (UC-001, COMP-002 Clocking Record) → **R006, R001** (UC-010, COMP-005 Directory and Person Identity) → **R004** (UC-003, COMP-003 Clocking Report) → **R005** (UC-004, COMP-006 Audit Trail). It is not exposure order: R005 (exposure 10) is confronted in the Designer's audited-write stage, after R004 and after the directory read path. The Risk List's Scoring record is ordered by exposure and is the scoring list; its Risk Mitigation and Contingency gives the same confrontation order as this plan.

**Not run in this iteration, and named by no exit criterion above:** any Business Modeling stage (business-process-led = false), any Capsule Designer stage (real-time-system = false), any Software Archaeologist stage (Discovery inactive), and any OPTIONAL artifact — none of the six triggers fired at this iteration's open.

### Next iteration plan

The next iteration is Elaboration 2, the iteration that reaches the LCA. Its fine plan is built at its open, from what Elaboration 1's Iteration Assessment and the Review Record actually leave open. Nothing beyond the boundary below is planned.

| Entry | Boundary fixed now |
|---|---|
| Phase open | The same discipline order the phase runs, at the same intensities: Requirements (High), Environment (Medium), Analysis & Design (Critical), Implementation (Medium), Project Management (Medium), Test (Medium), Deployment (Low), Configuration & Change Management (Medium), then the LCA milestone review. |
| Risk confronted first | The risks whose measure Elaboration 1 leaves open, in the confrontation order this plan sets: R003 → R006, R001 → R004 → R005, then R007 and R002. A risk whose measure passed is re-scored and not re-opened. |
| What it inherits | The architecture baseline and the design decisions the Design Model fixes, the executable architecture in the SCM, the Test Cases the Test Designer's stage writes, and the Review Record's findings. |
| What it must add | The measures Elaboration 1 did not take; the Architecture Baseline Gate on its own iteration-close PR; the Test Evaluation Summary for the phase; the Iteration Assessment written before the LCA review reads it. |
| Process Engineer re-evaluates | The six OPTIONAL triggers at the open of the iteration, against the phase's facts as the iteration finds them. |
| Fine plan | Not written here: it is built at the open of Elaboration 2 from Elaboration 1's Iteration Assessment and the Review Record's findings. |

## Resources

The roles at work in Elaboration 1, per the Development Case's tailoring of the IARI process. All 26 roles are active in the project; the table records only what each does in this iteration.

| Role | Discipline | At work in Elaboration 1 | What it produces |
|---|---|---|---|
| System Analyst | Requirements (High) | yes | Use-Case Model, Supplementary Specification, Vision |
| Requirements Specifier | Requirements (High) | yes | Supplementary Specification, Use-Case Model |
| User Interface Designer | Requirements (High); Analysis & Design (Critical) | yes | Supplementary Specification, Use-Case Model; Design Model — Boundary Classes and Navigation Map |
| Process Engineer | Environment (Medium) | yes | Development Case; `docs/CONTRIBUTING.md` |
| Software Architect | Analysis & Design (Critical); Implementation (Medium) | yes | Software Architecture Document — architecture baseline; the Architecture Baseline Gate verdict |
| Designer | Analysis & Design (Critical) | yes | Design Model — Domain Model, Use-Case Realizations, Design Packages and Classes, Interface Contracts, Traceability |
| Database Designer | Analysis & Design (Critical) | yes | Design Model — Persistent Data Classes |
| Implementer | Implementation (Medium) | yes | Implementation Model in the SCM — the executable architecture |
| Code Reviewer | Implementation (Medium) | yes | Review Record — the code review of the architectural mechanism |
| Integrator | Implementation (Medium) | yes | Implementation Model in the SCM — the architecture build |
| Project Manager | Project Management (Medium) | yes | Iteration Plan, Risk List, Iteration Assessment |
| Test Manager | Test (Medium) | yes | Test Evaluation Summary — the Evaluation Mission and the testability verdicts |
| Test Designer | Test (Medium) | yes | Test Case |
| Tester | Test (Medium) | yes | Test Case — the architecture test execution |
| Test Analyst | Test (Medium) | yes | Test Case — test ideas and coverage analysis |
| Deployment Manager | Deployment (Low) | yes | Software Architecture Document — Deployment View |
| Configuration Manager | Configuration & Change Management (Medium) | yes | `docs/BRANCHING_STRATEGY.md` |
| Change Control Manager | Configuration & Change Management (Medium) | yes | Change Request — once a change request exists |
| Reviewer, Business Reviewer, Management Reviewer, Review Coordinator | LCA milestone review lenses | yes | inspection verdicts, the Review Record |
| Business Process Analyst | Business Modeling | no — business-process-led = false | — |
| Capsule Designer | Analysis & Design | no — real-time-system = false | — |
| Software Archaeologist | Discovery (inactive) | no | — |
| Technical Writer | Deployment | no — first stage is in Construction | — |

Concurrency is low by design: the discipline order in the critical chain is sequential. The only pairs the process leaves unordered are the Deployment stretch against the Configuration & Change Management stretch, and the Architecture Baseline gate against the Integrator's build. Adding agent roles in parallel would buy clock and cost tokens without changing the gate.

Effort and spend are not quoted in any unit other than the two this project measures: tokens consumed and elapsed agent time, and days of human queue time at the gate — reported apart, never summed.

## Use Cases and Scenarios Addressed

Elaboration 1 specifies all eleven declared use cases and realizes the three the architecture is decomposed on. Volatility is the Use-Case Model's, carried unchanged.

| UC | Area | Name | Volatility | Risk carried | What Elaboration 1 does with it |
|---|---|---|---|---|---|
| UC-001 | UC01 | Clock in / Clock out | High | R003, R002 | Specified with A1 (offline retry), A2 (pair complete), A3 (open at midnight); realized as SEQ-001 on COMP-002; the press key and the store unique index fix the replay |
| UC-003 | UC01 | Export monthly clocking report (CSV) | High | R004 | Specified with the eight-column contract, the Europe/Madrid month boundary and the empty-not-zero rule; realized as SEQ-002 on COMP-003 |
| UC-010 | UC03 | Search employee directory | High | R001, R006 | Specified with the category filter of CON-014; realized as SEQ-003 on COMP-005 — one live, projected, paged LDAP query per search |
| UC-004 | UC01 | Correct or insert a clocking | Low | R005 | Realized as SEQ-004: an appended record and its audit row in one transaction (CON-010, NFR-001) |
| UC-011 | UC03 | Assign or clear worker category | Low | — | Realized as SEQ-006: the one write the portal makes about a person, audited, two columns (CON-016) |
| UC-005 | UC02 | Read and filter news | Low | — | Realized as SEQ-007: published only, newest first, zero or one featured item |
| UC-006 | UC02 | Publish news | Low | — | Realized as SEQ-005: publish, with its audit row in the same transaction |
| UC-007 | UC02 | Edit published news | Low | — | Realized as SEQ-005: in-place edit, state stays Published, one audit row per edit (FR-003) |
| UC-008 | UC02 | Unpublish news | Low | — | Realized as SEQ-005: state change, the record stays, the featured flag cleared (CON-012, CON-013) |
| UC-009 | UC02 | Feature or unfeature news | Low | — | Realized as SEQ-005: the manual flag, at most one featured row held by the store (CON-013) |
| UC-002 | UC01 | View own clocking history (current month) | Low | — | Realized as SEQ-008: the employee's own month, read from the session identity only |

Declared scope coverage: FR-001 – FR-011 all realized by a use case, 1:1, with no use case outside the declared scope and no cross-cutting mechanism (authentication, the offline retry, auditing) turned into a use case.

## Evaluation Criteria

### Declared acceptance criteria — the AC-NNN layer

No `AC-NNN` acceptance criterion is declared in this work order, so this layer is empty: no criterion is invented here.

### This iteration's exit criteria — Elaboration 1

Each criterion names where it is evidenced and the check that decides it. No column states the status of another role's artifact: that is the registry's to hold and the milestone review's to inspect.

| # | Exit criterion | Where it is evidenced | How it is judged |
|---|---|---|---|
| E1 | All eleven declared use cases are specified to the depth a Construction team builds from: trigger, preconditions, main flow, alternative flows and postconditions, each tracing to its FR | Use-Case Model — the use-case specifications; Supplementary Specification | Every UC-001 – UC-011 carries its flows; no use case and no requirement sits outside the declared scope |
| E2 | Every NFR threshold is stated with its unit of measure and the behaviour it rules out | Supplementary Specification — the NFR thresholds of NFR-001 – NFR-004 | The two NFR-002 thresholds are stated end to end as the employee experiences them, not as a server figure |
| E3 | The architecture baseline holds: nine components behind ten named interfaces, the architecture decisions, the views, and the invariants the store holds | Software Architecture Document — Logical, Process, Deployment, Implementation and Data Views; Design Mechanisms | The Architecture Baseline Gate verdict on the iteration-close PR; every element derives from a declared requirement or constraint |
| E4 | The design fixes the decisions the architecture left to design level: the appended clocking record (CON-010), the replayed press recording one row (R003), the single audited-write mechanism (NFR-001, R005), the export contract (FR-005, R004), the live read-only directory read (CON-002, R006), the two-column link (CON-016), the two authorization levels (CON-011) and the store-held invariants (CON-006, CON-013) | Design Model — Design Overview, Interface Contracts, Design Packages and Classes | Each decision names the class, the interface contract and the risk or constraint it answers; no class crosses a subsystem boundary except through an interface |
| E5 | The persistence design carries the four stored records, their constraints and indexes, and no table for an employee | Design Model — Persistent Data Classes | CON-006, CON-010, CON-013 and R003 are held by an index or a constraint of the store, not by a check in a caller |
| E6 | The user interface is realized against the mandatory design input: six screens, the navigation topology, the boundary classes, the UI patterns and the usability criteria | Design Model — Boundary Classes and Navigation Map | Every screen is reachable from Home; no control the declared constraints forbid appears; the visual layer follows `docs/inputs/employee-portal-design.html` |
| E7 | The executable architecture is in the SCM and builds through the declared pipeline | Implementation Model in the SCM; the architecture build; the code review of the architectural mechanism | The build is green on the integration line and no mechanism the architecture forbids is used |
| E8 | Each risk this iteration confronts is measured, or its measure is named and the risk stays open in the Risk List with the stage that takes it; no risk is retired without the measure that retired it | Risk List — Risk score movement; Test Case; Test Evaluation Summary | R003, R005, R004, R006 and R001 each carry a test case that measures it and a recorded result |
| E9 | Every finding recorded at the LCO milestone is closed by the lens that raised it, or re-recorded under its finding key with the defect that still stands | Review Record — Findings, Resolutions and Actions | `Software Architecture Document#F1` and `Test Evaluation Summary#F1` are closed by the Reviewer lens; a Minor finding stays with its owner |
| E10 | No optional artifact is produced whose trigger is recorded NOT FIRED, and the Development Case's exit checkpoint holds | Development Case — Optional Artifact Triggers, Guidelines and Procedures | None of the six OPTIONAL artifacts was produced; each discipline of the phase ran its stages at the canonical intensity |
| E11 | The iteration closes with its own record, written before the milestone review reads it | Iteration Assessment | Written after the Integrator merges the iteration-close PR and tags its baseline |

### LCA readiness assessment — Project Manager

| Question the milestone asks | Answer | Basis |
|---|---|---|
| Is the architecture baselined? | Yes, on the documents | The Software Architecture Document carries nine components, the architecture decisions and the views; the Design Model carries nineteen analysis classes and thirty-nine design classes the nine become, ten interface contracts and four stored records. |
| Is the architecture proven? | No | No measure has been taken. The risks this phase avoids are retired by a measure, not by a decision that names the mechanism: the press replayed with the same pressId recording one row (UC-001 A1), each of the five audited writes of NFR-001 yielding its audit row, the Europe/Madrid month boundary and the empty-not-zero rule, the directory page load measured end to end against NFR-002's 3 s, and the live LDAP read across the three offices. The stage that takes them is the Tester's Architecture Test Execution, at Test (Medium) in this iteration's order. |
| Are the significant risks confronted and retired? | Confronted at design level; none retired | The Design Model fixes a decision and a store constraint against each cause. A mechanism named is not a risk retired: the Risk List records every risk still open with the stage that takes its measure. |
| Is Construction viable? | Not yet answerable | Construction is viable when the LCA certifies the architecture proven. The architecture baseline and the design are in place; the executable architecture and its measures decide the rest. |
| Is anything blocking? | No known blocker | No Critical finding is open; no `[SCOPE_QUESTION]` is outstanding; the OIDC client credentials are with the development team and the AD read is read-only, so neither dependency opens a gate (CON-003, CON-002). |
| Is the milestone achieved? | Not yet | LCA is the milestone of Elaboration 2, the second iteration the phase plans. This iteration is the first of the two; the milestone is not achieved and is not marked as such here. |
