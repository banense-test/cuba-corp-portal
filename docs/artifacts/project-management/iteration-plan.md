## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Iteration Objectives
Elaboration iteration 3 is the third and last of the iterations the phase plans, and the iteration R008's contingency holds. Its first work is the residual rework of PR #1 — the work R008's avoidance names — because no architecture measure has a subject until the product path carries the mechanism and the store tests execute in the pipeline. The five architecture measures follow, in the confrontation order. Declared scope is neither cut nor deferred.

| Objective | Basis | Evidence that closes it |
|---|---|---|
| Retire the residual rework of PR #1 and get it merged | R008, the highest exposure the Risk List carries — its avoidance names the work: Implementation Model#F8 and #F2 on Issue #6, the merge onto the integration line on Issue #13 | Implementation Model in the SCM — PR #1 reworked and merged with an APPROVED review state recorded (Issue #11); the Code Reviewer's review in the Review Record; the six-project layout restored (Implementation Model#F1, Issue #2) |
| Make the store measures execute in the pipeline | R009 — the CI test job provisions no PostgreSQL 18 service, so the seven integration cases report Skipped | `.github/workflows/ci.yml` — a PostgreSQL 18 service in the `test` job and `CUBA_PORTAL_TEST_POSTGRES` exported (Issue #10); one CI run in which the seven integration cases execute and none reports Skipped |
| Measure the five architecture risks against a running product | R003, R005, R004, R006, R001 — each cause is removed in the design the Design Model fixes, and none is measured | Test Case — one case per measure; Test Evaluation Summary — a recorded result per measure |
| Certify the architecture baseline and prove the architecture | The LCA exit criteria: the architecture is baselined, the highest technical risks are retired, Construction is viable | Software Architecture Document — the Architecture Baseline Gate verdict on the iteration-close PR; the baseline tagged; Test Evaluation Summary — the phase's evaluation |
| Re-score the Risk List on the recorded measure and on nothing else | Development Case, Guidelines and Procedures — Measurement policy | Risk List — Risk score movement |
| Correct what the Elaboration 2 review recorded against the artifacts this Project Manager owns | Review Record — Findings, LCA milestone of Elaboration 2: Iteration Plan#F6, #F7; Risk List#F2; Iteration Assessment#F2, #F3 | The artifact each finding names; the lens that recorded the finding closes it |
| Keep this plan and the risk record current against what the iteration proves | Development Case, Guidelines and Procedures — Measurement policy | Risk List — Risk score movement; Iteration Plan — Evaluation Criteria |

No use case is delivered to an employee in this iteration: Elaboration produces the architecture baseline, the design and the proven architecture, not a released slice of the portal.

## Plan and Milestones
### Coarse roadmap — milestone sequence and iteration boundaries

Seven iterations across the four phases. The count comes from the 6 ± 3 rule applied to this project's risk profile, stretched by one iteration at the Elaboration boundary: one Inception iteration, three Elaboration, two Construction, one Transition. Inception is closed; this section carries the Construction schedule as the baseline the Construction iterations build against.

Elaboration carries three iterations and not the two this roadmap baselined before: the phase's measures were not taken in Elaboration 1, so the rework that re-opens them consumes Elaboration 2 and the milestone slips to an iteration the roadmap did not plan. That slip is R008, and adding an iteration is its contingency — declared scope is neither cut nor deferred, and adding agent roles in parallel is not the remedy.

| Milestone | Phase | Iterations | What the milestone certifies |
|---|---|---|---|
| LCO | Inception | Inception 1 | Stakeholders agree the scope, the project is viable, initial risks are identified and classified. |
| LCA | Elaboration | Elaboration 1 – 3 | The architecture baseline holds; the significant risks are confronted and measured; the executable architecture exists. |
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
[Elaboration 3] happens at [Elaboration 2]'s end
[LCA milestone review] happens at [Elaboration 3]'s end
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
Seven iterations: Inception 1, Elaboration 1 - 3, Construction 1 - 2,
Transition 1. Elaboration 3 is the iteration R008 (P4 x I4 = 16, High)
adds to the phase.
Measured actual of the one closed phase - Inception: 1.1 h agent time,
10.0 h stakeholder queue time, 23546362 tokens, 18 agent runs,
10 artifacts. No per-iteration velocity is derived from it.
A human gate is a risk, not an estimate - ceiling 14 days of queue
time, then the process suspends (R007). Queue time is reported apart
from agent time and is never added to it.
end note
@endgantt
```

**Why the iteration count is distributed this way.** Elaboration carries three iterations because every risk the team can retire by a design decision is retired there and nowhere else, and because the measure that confirms each decision needs a running product to run against. R003 (idempotent retry, the one High risk of the mechanism series), R005 (audited-write mechanism), R004 (export contract) and R006 (LDAP read against NFR-002) are avoided at an Elaboration stage, and R001 (attribute completeness) is confronted by a measure there. Elaboration 1 fixed the decisions and measured nothing: no request is served and no entry point exposed, so the rework R008's avoidance names owns Elaboration 2's Implementation stretch and the five measures follow it in the same iteration; Elaboration 3 is the iteration the phase holds for the measure that does not land. Construction takes two iterations and not three: the declared scope is 11 use cases on one .NET application with the visual layer already fixed by the mandatory design input, so its artifact surface stays bounded. Transition takes one iteration: an internal deployment to an estate Infrastructure already operates, no user training deliverable, no migration. Total 7 iterations sits inside the 6 ± 3 rule; fewer than three would leave the architectural risks unexposed, more than nine would be process overhead.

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

**Boundaries that constrain the sequence.** A subsystem cannot be planned before its architectural dependency is resolved. The Design Model places each cause inside a named element and fixes the decision the architecture left to design level — the appended clocking record (CON-010), the press key that makes a replay record one row (R003), the single audited-write mechanism (NFR-001, R005), the eight-column export contract (FR-005, R004), the live read-only directory read (CON-002, R001, R006), the two-column link (CON-016), the two authorization levels (CON-011), and the invariants the store holds (CON-006, CON-013). Two boundaries hold before any measure: the solution the CI generates must accept the six-project layout the Software Architecture Document's Implementation View fixes (Issue #2), and the product must serve a request through the OIDC client CON-003 already provides (Issue #6). No Construction iteration implements a clocking write, the directory read, the export or any audited write ahead of the measure that confirms its decision. Implementation order in Construction therefore follows: clocking core (UC-001, UC-002) → news (UC-005 – UC-009) → directory and category (UC-010, UC-011) → HR correction and export (UC-003, UC-004).

The mandatory design input `docs/inputs/employee-portal-design.html` is authoritative for the UI visual layer and the target stack: the storyboards and the boundary classes follow it, and a departure from it is a Change Request with `impact:architectural`.

**Spend and forecast.** Two currencies, reported side by side and never added: agent work in tokens and in the elapsed agent time the system measures; a human gate in days of queue time — waiting, never working.

| Measure | Inception — measured actual of the one closed phase | Elaboration — forecast |
|---|---|---|
| Tokens | 23,546,362 | `[ASSUMPTION — requires validation]` — not below the Inception actual. Basis: Elaboration puts 18 working roles at work against Inception's 9 and re-reads an artifact surface that adds the Design Model, the Software Architecture Document and eleven detailed use-case specifications to the 10 artifacts Inception closed with. The phase has not closed, so no phase actual exists and no finer figure is invented. |
| Agent elapsed time | 1.1 h | `[ASSUMPTION — requires validation]` — same basis: not below the Inception actual of 1.1 h. A per-iteration velocity is not derived from a phase figure. |
| Agent runs | 18 | — |
| Artifacts | 10 | — |
| Human gate — LCA review | 10.0 h of stakeholder queue recorded for the closed Inception phase | Not forecast. Bounded in the Risk List as R007 at the 14-day ceiling; the queue time is measured when the gate is reached and reported apart from agent time. |
| Token budget | None declared | None declared — no box exists, so nothing is cut or deferred to fit one. |

**The Construction schedule this section baselines.** Construction 1 and Construction 2 each run the phase's discipline order as the Development Case tailors it, and carry all eleven use cases between them. Construction 1 implements the clocking core and the news flows behind the decisions Elaboration measured; Construction 2 implements the directory, the category link, the HR correction and the export, and closes the iteration at IOC. No Construction iteration is planned in finer detail here: beyond the next iteration boundary, that is speculation on a velocity this project does not quote.

### Current iteration plan

Elaboration 2. Its critical chain is the sequential agent stretches from the iteration start to the LCA gate, as the discipline order of the phase runs them. The Implementation stretch carries the work R008's avoidance names; the Test stretch carries the five measures.

```plantuml
@startuml
title Iteration Plan - Elaboration iteration 2 critical chain: R008 first, then the five measures, then the LCA gate

start
partition "Stretch 1 - Requirements (High)" {
  :System Analyst - Use-Case Specification
  Use-Case Model, Supplementary Specification, Vision;
  :Requirements Specifier - Use-Case Detail and NFR Thresholds
  Supplementary Specification, Use-Case Model;
  :User Interface Designer - Use-Case Storyboard
  Supplementary Specification, Use-Case Model;
  note right
    The SCR-02 row names UC-003 as the second use case rendering
    there. Glossary and User-Interface Prototype: trigger NOT FIRED.
    Business Process Analyst takes no stage
    (business-process-led = false).
  end note
}
partition "Stretch 2 - Environment (Medium)" {
  :Process Engineer - Development Case
  Development Case, docs/CONTRIBUTING.md;
  note right
    The six OPTIONAL triggers are re-evaluated at this iteration open
    and the Risk profile row cites the Risk List for its scores.
  end note
}
partition "Stretch 3 - Analysis & Design (Critical)" {
  :Software Architect - Architecture Baseline
  Software Architecture Document;
  :Designer - Design Model
  the Realizes edges of CLS-001 to CLS-017 registered;
  :Database Designer - Design Model, Persistent Data Classes;
  :User Interface Designer - Design Model, Boundary Classes and Navigation Map;
  note right
    Architectural Proof-of-Concept, Data Model and Deployment Model:
    trigger NOT FIRED. Capsule Designer takes no stage
    (real-time-system = false).
  end note
}
partition "Stretch 4 - Implementation (Medium): the work R008 avoidance names" {
  :Integrator - Issue #2, the solution sync made idempotent;
  :Implementer - Issue #6 rework
  the OIDC client CON-003 already provides, Implementer#F4
  the six-project layout, Implementer#F1
  the entry points the Design Model names, Implementer#F3
  the store and entry-point tests, Implementer#F2;
  :Code Reviewer - Code Review of the reworked architectural mechanism;
  :Software Architect - Architecture Baseline Gate;
  :Integrator - Architecture Build, the baseline tagged;
  note right
    R008 (P4 x I4 = 16, High) is avoided here. No mechanism measure
    has a subject until a request is served and an entry point exposed.
  end note
}
partition "Stretch 5 - Project Management (Medium)" {
  :Project Manager - Elaboration Planning
  Iteration Plan, Risk List;
}
partition "Stretch 6 - Test (Medium): the five architecture measures" {
  :Test Designer - Test Cases;
  :Tester - Architecture Test Execution, in the confrontation order
  R003 replayed press, R006 and R001 directory read,
  R004 export contract and month boundary, R005 audited write;
  :Test Analyst - Test Ideas and Coverage Analysis;
  :Test Manager - Test Evaluation Summary;
  note right
    A measure NOT taken is not a measure passed.
    Test Plan: trigger NOT FIRED.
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
  Change Request;
}
partition "Stretch 9 - Iteration close" {
  :Integrator merges the iteration-close PR and tags its baseline;
  :Project Manager writes the Iteration Assessment;
  note right
    Written at the end of the iteration and BEFORE the milestone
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
Forecast spend of Elaboration 2 - ASSUMPTION, requires validation.
No phase after Inception has closed, so the only closed-phase actual
is Inception: 23546362 tokens, 1.1 h agent time, 18 agent runs,
10 artifacts. The Iteration Assessment records 64100372 tokens and
3:22:40.6582481 of agent time for Elaboration 1 - what that iteration
cost, not a velocity, and no figure for Elaboration 2 is derived
from it. No token budget is declared for this project - no box,
no cut, no deferred scope.
endlegend
@enduml
```

**Work items, owners and exit criteria.** No work item is sized in hours, days, weeks or person-anything: this system measures tokens and elapsed time, and one phase actual exists. Each work item is a stage the IARI process runs in Elaboration, owned by the role that runs it.

| # | Work item | Owner | Produces | Exit criterion |
|---|---|---|---|---|
| 1 | Use-case specification | System Analyst | Use-Case Model, Supplementary Specification, Vision | Every screen-owning use case names the screens that render it; UC-003 is named on SCR-02 alongside UC-002 |
| 2 | Use-case detail and NFR thresholds | Requirements Specifier | Supplementary Specification, Use-Case Model | Every NFR threshold carries its unit of measure and the behaviour it rules out |
| 3 | Use-case storyboard | User Interface Designer | Supplementary Specification, Use-Case Model | The interaction flow of each architecturally significant use case is stated against the mandatory design input |
| 4 | Development Case re-confirmation | Process Engineer | Development Case; `docs/CONTRIBUTING.md` | The six OPTIONAL triggers are recorded against this iteration's facts; the Risk profile row cites the Risk List and restates none of its scores |
| 5 | Architecture baseline | Software Architect | Software Architecture Document | The views, the architecture decisions and the nine components hold, restated where an Elaboration 1 finding named them |
| 6 | Analysis classes and design model | Designer | Design Model | The declared `Realizes` rows of CLS-001 – CLS-017 are in the trace tree, and the state machine, the flow branches and the interface operations state one set |
| 7 | Persistent data classes | Database Designer | Design Model — Persistent Data Classes | Four stored records with their constraints and indexes, and no table for an employee (CON-002, CON-016) |
| 8 | Boundary classes and navigation map | User Interface Designer | Design Model — Boundary Classes and Navigation Map | The six screens, the navigation topology, the UI patterns, following `docs/inputs/employee-portal-design.html` |
| 9 | Solution sync made idempotent — Issue #2 | Integrator | `.github/workflows/ci.yml` | A project already in the solution is skipped; a refusal is tolerated only when the project is present afterwards; the job fails when it is still absent |
| 10 | Executable architecture rework — Issue #6 | Implementer | Implementation Model in the SCM | The six-project layout builds with `ProjectReference` between the projects; the OIDC client CON-003 provides is registered and a request is served; the entry points the Design Model names are exposed; the store and entry-point tests exist against PostgreSQL 18 |
| 11 | Code review of the architectural mechanism | Code Reviewer | Review Record | The reworked PR carries no mechanism the architecture forbids and no path the architecture does not name |
| 12 | Architecture baseline gate | Software Architect | a gate verdict on the iteration-close PR | The architecture baseline holds against the executable architecture |
| 13 | Architecture build | Integrator | Implementation Model in the SCM | The build is green on the integration line and the baseline is tagged |
| 14 | Elaboration planning | Project Manager | Iteration Plan, Risk List | Every risk scored with its magnitude, a strategy, a mitigation and a contingency; this iteration's plan and the next; the roadmap restated to the iteration count R008 adds |
| 15 | Test cases | Test Designer | Test Case | A test case per measure the five risks need, and the cases the reworked entry points make runnable |
| 16 | Architecture test execution | Tester | Test Case | Each of the five measures is executed against a product that serves its declared function and its result recorded |
| 17 | Test ideas and coverage analysis | Test Analyst | Test Case | The coverage of the declared requirements by the tests is stated, with the risk each test leaves unaddressed |
| 18 | Test evaluation summary | Test Manager | Test Evaluation Summary | The Evaluation Mission and a testability verdict per declared requirement, with the recorded result of each measure |
| 19 | Deployment topology | Deployment Manager | Software Architecture Document — Deployment View | The topology places the application and the database inside the corporate network (CON-005, CON-007, NFR-004) and deploys no Keycloak |
| 20 | Baseline identification scheme | Configuration Manager | `docs/BRANCHING_STRATEGY.md` | Branch naming, the integration line and the baseline tag scheme carry the iteration close, including the stray path of Issue #4 |
| 21 | Change control | Change Control Manager | Change Request, once a change request exists | Every change request raised in this iteration is classified, priority-assigned and decided; Issue #2, Issue #4 and Issue #6 carry an executor |
| 22 | Iteration close | Integrator; Project Manager | Iteration Assessment | The iteration-close PR is merged and its baseline tagged, then the Iteration Assessment is written before the milestone review reads it |
| 23 | LCA milestone review | Reviewer → Business Reviewer → Management Reviewer → Review Coordinator | inspection verdicts, Review Record | Every LCA lens inspects its artifacts against its checklist; the Review Coordinator verifies; the Management Reviewer asks the stakeholder once |

**Risk confrontation order and the rule it follows.** The order of the mechanism measures is the architectural stage sequence the Software Architecture Document's Use-Case View states — the risk carried by the use case the architecture realizes first is confronted first: **R003** (UC-001, COMP-002 Clocking Record) → **R006, R001** (UC-010, COMP-005 Directory and Person Identity) → **R004** (UC-003, COMP-003 Clocking Report) → **R005** (UC-004, COMP-006 Audit Trail). It is not exposure order: R005 is confronted after R004 and after the directory read path.

**R008 precedes that order and opens this iteration.** It is not a mechanism measure: it is the reason no mechanism measure could run in Elaboration 1. The work its avoidance names comes first — the Integrator's solution sync (Issue #2) and the Implementer's rework of PR #1 (Issue #6) — because until a request is served and an entry point exposed there is no running product for a measure to run against. R007 and R002 are measured where the Risk List says: R007 at the milestone review this iteration reaches, R002 after the first release.

**Not run in this iteration, and named by no exit criterion above:** any Business Modeling stage (business-process-led = false), any Capsule Designer stage (real-time-system = false), any Software Archaeologist stage (Discovery inactive), and any OPTIONAL artifact — none of the six triggers is recorded fired at this iteration's open.

### Next iteration plan

The next iteration is Elaboration 3 — the iteration R008's contingency holds for the phase. Its fine plan is built at its open, from what Elaboration 2's Iteration Assessment and the Review Record actually leave open. Nothing beyond the boundary below is planned.

| Entry | Boundary fixed now |
|---|---|
| When it runs | Elaboration 3 is the iteration the roadmap holds for the phase's contingency: it is planned at Elaboration 2's close against what Elaboration 2 recorded. Elaboration 2 recorded no measure: the rework did not land, PR #1 stands CHANGES_REQUESTED on `Implementation Model#F8` and `#F2`, and the PostgreSQL integration cases report Skipped in CI (`Issue #10`, `Implementation Model#F10`). Elaboration 3 is therefore the iteration that carries the residual rework and the five measures. Declared scope is neither cut nor deferred. |
| Risk confronted first | **R008** first, at the exposure the Risk List gives it — its trigger fired a second time at the Elaboration 2 close. Its avoidance names the work: the residual rework of PR #1 (`Issue #6`) — the client-held pressId (`Implementation Model#F8`) and the repository, Pages-layer and export tests (`Implementation Model#F2`) — then the re-review and the merge. **R009** follows in the same Implementation stretch: the PostgreSQL 18 service in the CI test job and `CUBA_PORTAL_TEST_POSTGRES` exported (`Issue #10`), because the three store measures cannot execute in CI without it. Then the mechanism measures in the confrontation order this plan sets: R003 → R006, R001 → R004 → R005. A risk whose measure passed is re-scored and not re-opened. |
| What it inherits | The proven-on-documents architecture baseline and the design decisions the Design Model fixes, the Test Cases bound to the measures, the Review Record's findings, and the Risk List's re-score on what Elaboration 2 recorded — R008 at P5 × I4 = 20, R009 raised at P3 × I3 = 9, and no risk retired. |
| What it must add | The residual rework of PR #1 that R008's avoidance names — the client-held pressId (`Implementation Model#F8`), the `NewsStore`, `CategoryLinkRepository` and Pages-layer tests and the FR-005 export contract asserted against PostgreSQL (`Implementation Model#F2`), the Code Reviewer's re-review and the Integrator's merge; the PostgreSQL 18 service and `CUBA_PORTAL_TEST_POSTGRES` in the CI test job (`Issue #10`, R009); the six-project layout `Issue #2` defers (`Implementation Model#F1`); then each of the five architecture measures Elaboration 2 did not take, with the result recorded against its Test Case; the Architecture Baseline Gate on its own iteration-close PR; the Test Evaluation Summary for the phase; the Iteration Assessment written before the LCA review reads it. |
| Process Engineer re-evaluates | The six OPTIONAL triggers at the open of the iteration, against the phase's facts as the iteration finds them. |
| Fine plan | Not written here: it is built at the open of Elaboration 3 from Elaboration 2's Iteration Assessment and the Review Record's findings. |

## Resources
The roles at work in Elaboration 2, per the Development Case's tailoring of the IARI process. All 26 roles are active in the project; the table records only what each does in this iteration.

| Role | Discipline | At work in Elaboration 2 | What it produces |
|---|---|---|---|
| System Analyst | Requirements (High) | yes | Use-Case Model, Supplementary Specification, Vision |
| Requirements Specifier | Requirements (High) | yes | Supplementary Specification, Use-Case Model |
| User Interface Designer | Requirements (High); Analysis & Design (Critical) | yes | Supplementary Specification, Use-Case Model; Design Model — Boundary Classes and Navigation Map |
| Process Engineer | Environment (Medium) | yes | Development Case; `docs/CONTRIBUTING.md` |
| Software Architect | Analysis & Design (Critical); Implementation (Medium) | yes | Software Architecture Document; the Architecture Baseline Gate verdict |
| Designer | Analysis & Design (Critical) | yes | Design Model — Domain Model, Use-Case Realizations, Design Packages and Classes, Interface Contracts, Traceability |
| Database Designer | Analysis & Design (Critical) | yes | Design Model — Persistent Data Classes |
| Implementer | Implementation (Medium) | yes | Implementation Model in the SCM — the rework of PR #1 under Issue #6: the OIDC client, the six-project layout, the entry points, the tests |
| Code Reviewer | Implementation (Medium) | yes | Review Record — the code review of the reworked architectural mechanism |
| Integrator | Implementation (Medium) | yes | `.github/workflows/ci.yml` — the solution sync made idempotent (Issue #2); Implementation Model in the SCM — the architecture build |
| Project Manager | Project Management (Medium) | yes | Iteration Plan, Risk List, Iteration Assessment |
| Test Manager | Test (Medium) | yes | Test Evaluation Summary — the Evaluation Mission, the recorded result per measure and the testability verdicts |
| Test Designer | Test (Medium) | yes | Test Case |
| Tester | Test (Medium) | yes | Test Case — the architecture test execution of the five measures |
| Test Analyst | Test (Medium) | yes | Test Case — test ideas and coverage analysis |
| Deployment Manager | Deployment (Low) | yes | Software Architecture Document — Deployment View |
| Configuration Manager | Configuration & Change Management (Medium) | yes | `docs/BRANCHING_STRATEGY.md` |
| Change Control Manager | Configuration & Change Management (Medium) | yes | Change Request — Issue #2, Issue #4 and Issue #6, each with its executor |
| Reviewer, Business Reviewer, Management Reviewer, Review Coordinator | LCA milestone review lenses | yes | inspection verdicts, the Review Record |
| Business Process Analyst | Business Modeling | no — business-process-led = false | — |
| Capsule Designer | Analysis & Design | no — real-time-system = false | — |
| Software Archaeologist | Discovery (inactive) | no | — |
| Technical Writer | Deployment | no — first stage is in Construction | — |

Concurrency is low by design: the discipline order in the critical chain is sequential. The only pairs the process leaves unordered are the Deployment stretch against the Configuration & Change Management stretch, and the Architecture Baseline gate against the Integrator's build. Adding agent roles in parallel would buy clock and cost tokens without changing the gate — and it is not the remedy for R008: the remedy is this iteration and, if a measure is still not taken, Elaboration 3.

Effort and spend are not quoted in any unit other than the two this project measures: tokens consumed and elapsed agent time, and days of human queue time at the gate — reported apart, never summed.

## Use Cases and Scenarios Addressed
Elaboration 2 carries the five architecture measures against the use cases that carry the risks. Volatility is the Use-Case Model's, carried unchanged.

| UC | Area | Name | Volatility | Risk carried | What Elaboration 2 does with it |
|---|---|---|---|---|---|
| UC-001 | UC01 | Clock in / Clock out | High | R003, R002 | The replayed press measured: a second press with the same pressId records one row, against a product path that serves the press (R003's measure); the offline retry of A1 exercised in the browser |
| UC-010 | UC03 | Search employee directory | High | R001, R006 | The live, projected, paged LDAP read exercised against the three offices, and the directory page load measured end to end against NFR-002's 3 s including the page script |
| UC-003 | UC01 | Export monthly clocking report (CSV) | High | R004 | The export contract measured: the eight FR-005 columns in order, the Europe/Madrid month boundary, the empty-not-zero rule for a missing clock-out, `Corrected = Y` where HR touched the day; reachable from SCR-06 and from the [Export CSV (HR)] control on SCR-02 |
| UC-004 | UC01 | Correct or insert a clocking | Low | R005 | The audited write measured: the correction and its audit row commit or neither does, and a failed audit row rolls the write back |
| UC-011 | UC03 | Assign or clear worker category | Low | R005 | The audited write measured: the category change yields its audit row, in two columns keyed by the AD user id (CON-016) |
| UC-006 | UC02 | Publish news | Low | R005 | The audited write measured: publish with its audit row in the same transaction (NFR-001) |
| UC-007 | UC02 | Edit published news | Low | R005 | The audited write measured; the built edit path enforces the published precondition `Implementation Model#F5` records as missing |
| UC-008 | UC02 | Unpublish news | Low | R005 | The audited write measured: the state change, the record staying, the featured flag cleared (CON-012, CON-013) |
| UC-009 | UC02 | Feature or unfeature news | Low | — | Reached through the published entry points; at most one featured row held by the store (CON-013) |
| UC-005 | UC02 | Read and filter news | Low | — | Reached through the published entry points; an unrecognised category refused as the directory filter refuses it (`Implementation Model#F6`) |
| UC-002 | UC01 | View own clocking history (current month) | Low | — | Reached through the published entry points; the employee's own month read from the session identity only (CON-008) |

Declared scope coverage: FR-001 – FR-011 all realized by a use case, 1:1, with no use case outside the declared scope and no cross-cutting mechanism (authentication, the offline retry, auditing) turned into a use case. No declared requirement is cut or deferred: the measures are taken against the declared behaviour as declared.

## Evaluation Criteria
### Declared acceptance criteria — the AC-NNN layer

No `AC-NNN` acceptance criterion is declared in this work order, so this layer is empty: no criterion is invented here.

### This iteration's exit criteria

Each criterion names where it is evidenced and the check that decides it. No column states the status of another role's artifact: that is the registry's to hold and the milestone review's to inspect. A criterion that rests on a measure closes on a recorded result and on nothing else — never on a design decision, a bound Test Case or a green build.

| # | Exit criterion | Where it is evidenced | How it is judged |
|---|---|---|---|
| E1 | The solution sync the CI generates accepts the six-project layout the Software Architecture Document's Implementation View fixes | `.github/workflows/ci.yml`; the architecture build; Change Request — Issue #2 | A project already in the solution is skipped, a refusal is tolerated only when the project is present afterwards, and the job fails when it is still absent |
| E2 | The executable architecture serves a declared function: a request is served through the OIDC client CON-003 provides, and an entry point reaches each mechanism a measure needs | Implementation Model in the SCM; the Code Reviewer's review; the Architecture Baseline Gate verdict | Every route the Design Model names reaches its controller; the HR level and the employee level are resolved from the session; no route throws for want of an authenticated session |
| E3 | The project layout under `src/` and `tests/` is the one the Software Architecture Document's Implementation View fixes, referenced by `ProjectReference` between the projects | Implementation Model in the SCM | Six projects under `src/`, one data-access client referenced by `CubaCorpPortal.Platform` alone, and no type compiled into two assemblies |
| E4 | The store, the entry points and the corporate clock carry tests of their own against PostgreSQL 18 | Implementation Model in the SCM; Test Case | A replayed press yields one row (R003), an audit row that cannot be written rolls the subject write back (R005), the HR guard and the unauthenticated refusal are exercised, and `CorporateClock.TodayInMadrid` is tested |
| E5 | Each of the five architecture measures is taken and its result recorded: the replayed press (R003), the audited write and its rollback (R005), the export contract and the month boundary (R004), the directory page load end to end against NFR-002's 3 s (R006), and the live LDAP read across the three offices (R001) | Test Case; Test Evaluation Summary | A recorded result per measure, against a product path that serves it. A measure not taken is not a measure passed |
| E6 | The Risk List is re-scored on the recorded measure and on nothing else, with R008 re-scored on what the iteration proved | Risk List — Risk score movement | A risk moves only where its measure is recorded; no risk is retired without the measure that retired it |
| E7 | The architecture baseline is certified: the Architecture Baseline Gate verdict on the iteration-close PR, and the baseline tagged | Software Architecture Document; the Architecture Baseline Gate; the iteration-close PR; `docs/BRANCHING_STRATEGY.md` | The gate verdict exists; the build is green on the integration line; the baseline tag is written per the scheme |
| E8 | The findings of the Elaboration 1 LCA review are corrected in the artifact each names, and closed by the lens that recorded it | Review Record — Findings, Resolutions and Actions | The Design Model's declared `Realizes` rows are in the trace tree; the High-risk count is cited from the Risk List and not restated; the Test Evaluation Summary lists Issue #6 and cites the current CI run; the Use-Case Model's SCR-02 row names UC-003; the Development Case's Risk profile row cites the Risk List |
| E9 | No optional artifact is produced whose trigger is recorded NOT FIRED, and the Development Case's exit checkpoint holds | Development Case — Optional Artifact Triggers, Guidelines and Procedures | `get_optional_artifact_triggers` reports all six not fired; each discipline of the phase ran its stages at the canonical intensity |
| E10 | The iteration closes with its own record, written before the milestone review reads it | Iteration Assessment | Written after the Integrator merges the iteration-close PR and tags its baseline |

### LCA readiness assessment — Project Manager

| Question the milestone asks | Answer | Basis |
|---|---|---|
| Is the architecture baselined? | Yes, on the documents | The Software Architecture Document carries nine components, the architecture decisions and the views; the Design Model carries nineteen analysis classes and thirty-nine design classes the nine become, ten interface contracts and four stored records. |
| Is the architecture proven? | No | No measure is recorded taken in the Test Evaluation Summary of Elaboration 1. The five architecture measures are this iteration's Test (Medium) stretch: a risk is retired by a recorded measure, not by a decision that names the mechanism. |
| Are the significant risks confronted and retired? | Confronted at design level; none retired | The Design Model fixes a decision and a store constraint against each cause. The Risk List carries every one of them still open with the stage that takes its measure, and R008, whose cause the rework named above removes. |
| Is Construction viable? | Not yet answerable | Construction is viable when the LCA certifies the architecture proven. The architecture baseline and the design are in place; the rework and the recorded measures decide the rest. |
| Is anything blocking? | Yes — Issue #6 (`severity:blocker`, `priority:critical`, no entry point of the running product serves a declared function: `Implementation Model#F3`, `#F4`), with `Issue #2` on the solution sync, which refuses the six-project layout. Neither is a stakeholder gate: CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only (CON-002), so the blocker is the team's own rework and its remedy is another iteration | The issue tracker; Test Case — the smoke gate records Fail with the 55 cases Blocked and names Issue #6; Test Evaluation Summary — the Evaluation Mission is not met |
| Is the milestone achieved? | Not yet | LCA is the milestone of the end of Elaboration. The milestone is not achieved and is not marked as such here; this iteration produces the evidence the review that decides it reads. |

