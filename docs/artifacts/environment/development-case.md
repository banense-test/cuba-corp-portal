## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved
## Tailoring Overview
This project runs the IARI DC baseline unchanged except for the deltas recorded in the sections below. The baseline's 26-role roster, 16 CORE artifacts, artifact ownership and intensity matrix are inherited as given; nothing in this document redefines them.

```plantuml
@startuml
title Process configuration architecture - RUP library, IARI baseline, project Development Case

package "RUP library" {
  component "RUP disciplines, roles and artifacts" as RUPLIB
}

package "IARI DC baseline" {
  component "26 roles / 16 CORE artifacts / 6 OPTIONAL artifacts\ncanonical intensity matrix" as BASE
}

package "Cuba Corp Portal Development Case - thin plug-in" {
  component "Disciplines\nBusiness Modeling INACTIVE" as DELTA1
  component "Roles\nBusinessProcessAnalyst, CapsuleDesigner take no stage" as DELTA2
  component "Optional artifacts\nnone of the six triggered" as DELTA3
  component "Measurement policy" as DELTA4
  component "Tool references, by path and owner" as DELTA5
  component "Entry and exit checkpoint per iteration" as DELTA6
}

package "References - owned by other roles" {
  component "docs/CONTRIBUTING.md\nProcess Engineer" as REF_CON
  component "docs/BRANCHING_STRATEGY.md\nConfiguration Manager" as REF_BR
  component "docs/DEPLOYMENT_STRATEGY.md\nDeployment Manager" as REF_DEP
  component ".github/workflows/\nIntegrator" as REF_CI
  component ".editorconfig\nIntegrator" as REF_LINT
  component "docs/inputs/employee-portal-design.html\nstakeholder design input, mandatory" as REF_DESIGN
  component "Software Architecture Document\nImplementation View, Design Mechanisms, Data View" as REF_SAD
  component "Design Model\nPersistent Data Classes, Boundary Classes, Interface Contracts" as REF_DM
}

RUPLIB --> BASE : inherited unchanged
BASE --> DELTA1
BASE --> DELTA2
BASE --> DELTA3
BASE --> DELTA4
BASE --> DELTA5
BASE --> DELTA6
DELTA5 ..> REF_CON : references
DELTA5 ..> REF_BR : references
DELTA5 ..> REF_DEP : references
DELTA5 ..> REF_CI : references
DELTA5 ..> REF_LINT : references
DELTA5 ..> REF_SAD : references
DELTA5 ..> REF_DM : references
DELTA5 ..> REF_DESIGN : references

note bottom of BASE
  No baseline element is redefined by the project Development Case:
  roster, artifact ownership, CORE catalog and intensity matrix stay as given.
end note
@enduml
```

The Development Case is a **thin plug-in**: it adds no role, no discipline and no artifact, and it removes none from the CORE set. Every departure below is a declaration about this project's facts, not a change to the baseline's shape.

```plantuml
@startuml
title Organization baseline - roles at work in Elaboration, disciplines active, tool references

skinparam classAttributeIconSize 0
hide empty members

package "Disciplines ACTIVE - 8" {
  class "Environment" as D_ENV <<discipline>>
  class "Requirements" as D_REQ <<discipline>>
  class "Project Management" as D_PM <<discipline>>
  class "Analysis & Design" as D_AD <<discipline>>
  class "Implementation" as D_IMP <<discipline>>
  class "Test" as D_TST <<discipline>>
  class "Deployment" as D_DEP <<discipline>>
  class "Configuration & Change Management" as D_CCM <<discipline>>
}

package "Disciplines INACTIVE on this project" {
  class "Business Modeling" as D_BM <<discipline>>
  class "Discovery" as D_DSC <<discipline>>
}

package "Roles at work in Elaboration" {
  class "ProcessEngineer" as R_PE <<role>>
  class "SystemAnalyst" as R_SAN <<role>>
  class "RequirementsSpecifier" as R_RS <<role>>
  class "UserInterfaceDesigner" as R_UID <<role>>
  class "SoftwareArchitect" as R_SWA <<role>>
  class "Designer" as R_DES <<role>>
  class "DatabaseDesigner" as R_DBD <<role>>
  class "Implementer" as R_IMP <<role>>
  class "CodeReviewer" as R_CRV <<role>>
  class "Integrator" as R_INT <<role>>
  class "TestManager" as R_TM <<role>>
  class "TestDesigner" as R_TD <<role>>
  class "Tester" as R_TSR <<role>>
  class "TestAnalyst" as R_TA <<role>>
  class "DeploymentManager" as R_DM <<role>>
  class "ConfigurationManager" as R_CFG <<role>>
  class "ChangeControlManager" as R_CCM <<role>>
  class "ProjectManager" as R_PM <<role>>
}

package "Milestone review lenses - LCA" {
  class "Reviewer" as R_REV <<lens>>
  class "BusinessReviewer" as R_BRV <<lens>>
  class "ManagementReviewer" as R_MRV <<lens>>
  class "ReviewCoordinator" as R_RC <<lens>>
}

package "Tool and document references - path, owner" {
  class ".github/workflows/" as T_CI <<tool configuration>>
  class ".editorconfig" as T_LINT <<tool configuration>>
  class "docs/CONTRIBUTING.md" as T_CON <<document>>
  class "docs/BRANCHING_STRATEGY.md" as T_BR <<document>>
  class "docs/DEPLOYMENT_STRATEGY.md" as T_DS <<document>>
}

R_PE --> D_ENV
R_SAN --> D_REQ
R_RS --> D_REQ
R_UID --> D_REQ
R_UID --> D_AD
R_SWA --> D_AD
R_DES --> D_AD
R_DBD --> D_AD
R_IMP --> D_IMP
R_CRV --> D_IMP
R_INT --> D_IMP
R_TM --> D_TST
R_TD --> D_TST
R_TSR --> D_TST
R_TA --> D_TST
R_DM --> D_DEP
R_CFG --> D_CCM
R_CCM --> D_CCM
R_PM --> D_PM

T_CI --> R_INT : owner
T_LINT --> R_INT : owner
T_CON --> R_PE : owner
T_BR --> R_CFG : owner
T_DS --> R_DM : owner

note bottom of D_BM
  business-process-led = false
  BusinessProcessAnalyst takes no stage
end note
note bottom of D_DSC
  inactive per the baseline; not built on an existing system
  SoftwareArchaeologist takes no stage - no override recorded
end note
note right of D_AD
  real-time-system = false
  Capsule Designer takes no stage
end note
@enduml
```

### Organization assessment findings

| Finding | Fact the tailoring rests on | Consequence |
|---|---|---|
| Process maturity | One closed Inception iteration measured: 1.1 h of agent time, 10.0 h of stakeholder queue time, 23,546,362 tokens, 18 agent runs, 10 artifacts. One repository; no other process document exists. | The process is configured from the baseline and re-confirmed each iteration against recorded evidence. There is no assessment backlog to replay and no inherited deviation to honour. |
| Active roles per iteration | Inception ran 9 working roles plus 4 review lenses; Elaboration puts 18 working roles at work plus the same 4 lenses. Each role takes its stage for the discipline the phase puts at work. | No coordination structure is added: the Change Control Manager alone decides on change requests, and no standing board is constituted. |
| Architectural complexity | One .NET application on the estate Infrastructure runs (CON-005), one PostgreSQL 18 instance on that same estate (NFR-004), one corporate network (CON-007), three offices that are network locations and not deployment nodes. Nine architectural elements, ten interface contracts, four stored records. | Analysis & Design at the canonical Critical intensity is sufficient. No deployment-topology artifact, no proof-of-concept — the topology is the SAD Deployment View and the persistence is the Design Model Persistent Data Classes section. |
| External dependencies | Keycloak and Active Directory are operated by Infrastructure (STK-004); the OIDC client is already registered and its credentials are with the development team (CON-003). | No human gate is opened by the process for authentication: login is testable from the first iteration, and no queue-time risk is registered for it. |
| Risk profile | The Risk List owns the scores; this row cites it and restates none of it. The Risk List orders its risks by exposure, highest first, and carries the strategy, mitigation and contingency of each. | No risk is retired by ceremony. Each risk is answered by the mechanism and the stage the Risk List names — R008 by the residual rework of PR #1 (Issue #6) and the CI PostgreSQL service (Issue #10), then the architecture measures at the Tester's stage; R009 by the Integrator's stage that provisions the service. The process adds no review gate for any risk. |
| Tooling | CI and code style are not authored by this document: `.github/workflows/` and `.editorconfig` are the Integrator's, and this document names the path and its owner only. | No project-specific lint, build or test tool is configured here. A tooling need is a change request to the role that owns the path. |
| Domain vocabulary | Fixed by the declared constraints — the four worker categories (CON-001), the clocking pair (CON-006), EmployeeId as sAMAccountName (CON-008). | No stakeholder-validated glossary: terms are defined where they are used, in the Supplementary Specification. |
| Design input | `docs/inputs/employee-portal-design.html` is a mandatory stakeholder input to the UI visual layer and to the target stack (.NET 10, Razor Pages, Chrome and Edge). | It is a stakeholder input, not a project artifact: it is never upserted and never replaced by an OPTIONAL artifact; Designer, User Interface Designer and Implementer work from it, and a change to it is a Change Request. |
| Co-authored artifacts | The Design Model is co-authored by section — Designer, Database Designer, User Interface Designer. | Each contributor writes only its own section through the section parameter; a whole-document replace would overwrite another role's work. |

## Disciplines and Intensity
Intensity per discipline and phase: **per canonical matrix**. No deviation is requested, none is granted.

| Discipline | Status | Reason |
|---|---|---|
| Business Modeling | INACTIVE | business-process-led = false (DC classification, recorded). The declared scope realises three discrete employee self-service areas — clocking, news, directory — and models no end-to-end business process that the portal automates or optimises. The Business Modeling discipline appears in no working workflow of any phase and the Business Process Analyst takes no stage. |
| Discovery | INACTIVE (baseline) | The project is not built on an existing system. Recorded for orientation; no override is made. |
| Requirements, Analysis & Design, Implementation, Test, Deployment, Configuration & Change Management, Project Management, Environment | ACTIVE | Always-active disciplines. |

Role-level consequences of the two recorded classifications:

- `business-process-led = false` — the Business Process Analyst takes no stage in any phase. The Business Reviewer lens keeps its place in the milestone review sequence: it inspects what the milestone puts before it.
- `real-time-system = false` — the Capsule Designer takes no stage in any phase. There is no hard deadline and no concurrent event-driven behaviour: the under-one-second clocking response of NFR-002 is a performance target on a synchronous request, and the only deferred behaviour is the browser-held clocking retry of up to five minutes.

### Inception iteration as this project runs it

```plantuml
@startuml
title Inception iteration as this project runs it - stages run, stages skipped, milestone review

start
partition "Environment (High)" {
  :Process Engineer
  Development Case, docs/CONTRIBUTING.md;
}
partition "Requirements (Critical)" {
  :System Analyst
  Vision, Use-Case Model, Supplementary Specification;
}
partition "Project Management (High)" {
  :Project Manager
  Iteration Plan, Risk List;
}
partition "Analysis & Design (Medium)" {
  :Software Architect
  Software Architecture Document - candidate architecture;
}
partition "Implementation (Medium)" {
  :Integrator
  Implementation Model in the SCM - build environment setup;
}
partition "Test (Low)" {
  :Test Manager
  Test Evaluation Summary once there is something to record;
}
partition "Deployment (Low)" {
  :Deployment Manager
  docs/DEPLOYMENT_STRATEGY.md;
}
partition "Configuration & Change Management (Medium)" {
  :Configuration Manager
  docs/BRANCHING_STRATEGY.md;
  if (a change request exists?) then (yes)
    :Change Control Manager
    Change Request;
  else (no)
    :Change Request not written yet;
  endif
}
partition "Milestone review - LCO" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
  note right
    Stages not run in this iteration, as a consequence of the
    tailoring recorded here:
    - Business Modeling / Business Process Analyst - business-process-led = false
    - Capsule Designer - real-time-system = false
    - Software Archaeologist - Discovery inactive
    - any OPTIONAL artifact - none of the six is triggered
  end note
}
stop
@enduml
```

### Elaboration iteration as this project runs it

```plantuml
@startuml
title Elaboration iteration as this project runs it - the stages the phase puts at work, and the ones this project's tailoring removes

start
partition "Requirements (High)" {
  :System Analyst - Use-Case Specification;
  :Requirements Specifier - Use-Case Detail and NFR Thresholds;
  :User Interface Designer - Use-Case Storyboard;
  note right
    Glossary and User-Interface Prototype NOT TRIGGERED
  end note
}
partition "Environment (Medium)" {
  :Process Engineer - Development Case;
  note right
    the same stage brings docs/CONTRIBUTING.md up to the
    conventions the architecture fixes
  end note
}
partition "Analysis & Design (Critical)" {
  :Software Architect - Architecture Baseline;
  :Designer - Analysis Classes, Design Model;
  :Database Designer - Design Model, persistent data classes;
  :User Interface Designer - Boundary Classes and Navigation Map;
  note right
    Capsule Designer takes no stage - real-time-system = false
    Architectural Proof-of-Concept NOT TRIGGERED - no candidate
    Data Model NOT TRIGGERED - persistence is a Design Model section
    Deployment Model NOT TRIGGERED - deployment is a SAD section
  end note
}
partition "Implementation (Medium)" {
  :Implementer - Executable Architecture;
  :Code Reviewer - Code Review;
  :Software Architect - Architecture Baseline Gate;
  :Integrator - Architecture Build;
}
partition "Project Management (Medium)" {
  :Project Manager - Elaboration Planning - Iteration Plan, Risk List;
}
partition "Test (Medium)" {
  :Test Manager - Test Evaluation Summary;
  :Test Designer - Test Cases;
  :Tester - Architecture Test Execution;
  :Test Analyst - Test Ideas and Coverage Analysis;
  note right
    Test Plan NOT TRIGGERED - the Iteration Plan sets the
    per-iteration test scope
  end note
}
partition "Deployment (Low)" {
  :Deployment Manager - Deployment Topology;
  note right
    Deployment Model NOT TRIGGERED - the topology is the
    Deployment View of the Software Architecture Document
  end note
}
partition "Configuration & Change Management (Medium)" {
  :Configuration Manager - Baseline Identification Scheme;
  :Change Control Manager - Change Control;
  note right
    Change Request is written once a change request exists
  end note
}
partition "Milestone review - LCA" {
  :Reviewer;
  :Business Reviewer;
  :Management Reviewer;
  :Review Coordinator;
  note right
    Business Modeling INACTIVE - the Business Process Analyst takes
    no stage (business-process-led = false); the Business Reviewer
    lens keeps its place in this sequence
  end note
}
stop
@enduml
```

| Stage or artifact the diagram removes | Reason |
|---|---|
| Architectural Proof-of-Concept, Deployment Model, Data Model, Test Plan, Glossary, User-Interface Prototype | §5.2 trigger NOT FIRED — re-evaluated at every iteration open, see **Optional Artifact Triggers** |
| Capsule Designer — every stage | real-time-system = false |
| Business Process Analyst — every stage | business-process-led = false |
| A Data Model artifact | the four stored records are refined into persistent data classes in the Design Model by the Database Designer |
| A Deployment Model artifact | the topology is the Deployment View section of the Software Architecture Document |

## Artifacts and Templates

Deltas over the baseline's artifact set:

| Item | Tailoring |
|---|---|
| OPTIONAL artifacts | None of the six fires. Verdict and the project fact each is judged on: see **Optional Artifact Triggers**. |
| Artifact templates | The canonical section skeletons of the baseline are the templates. No project-specific template file is created. |
| Implementation Model | Written as source in the SCM, never upserted (baseline rule, confirmed for this project). |
| Repository documents named by the process | `docs/CONTRIBUTING.md` (Process Engineer), `docs/BRANCHING_STRATEGY.md` (Configuration Manager), `docs/DEPLOYMENT_STRATEGY.md` (Deployment Manager) are documents of the repository, read with `scm_get_file_content`. They are not project artifacts and are never upserted. |
| `docs/inputs/employee-portal-design.html` | A stakeholder design input, authoritative for the UI visual layer. Not an artifact of the CORE + OPTIONAL universe: referenced by the Designer, User Interface Designer and Implementer, never upserted, never superseded by an OPTIONAL artifact. |
| Version policy | Enterprise version policy recorded for this project, two framework pins: `.NET` pinned `net10.0` and governing the `nuget` registry (declared in the mandatory design input and constrained by CON-005); `PostgreSQL` pinned `18`, major pinned and patch floating (NFR-004), a platform pin governing no registry. The Software Architect anchors both in the SAD; the pins govern over the registry "latest". |

## Optional Artifact Triggers

Verdicts for the six OPTIONAL artifacts, DC §5.2, re-evaluated at the open of every iteration. **None fires** in any phase. The verdicts recorded here are the ones in force for this iteration: a trigger whose condition does not hold is not fired, and no optional artifact is produced and none is expected by a plan, an exit criterion or a finding.

```plantuml
@startuml
title Optional artifact triggers re-evaluated at every iteration open - verdict per artifact, DC 5.2

hide empty members

class "Glossary" as O1 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
}
class "Architectural Proof-of-Concept" as O2 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
  phase condition = Elaboration - MET
}
class "Data Model" as O3 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
}
class "Deployment Model" as O4 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
  phase condition = Elaboration - MET
}
class "User-Interface Prototype" as O5 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
}
class "Test Plan" as O6 <<OPTIONAL>> {
  verdict = NOT TRIGGERED
}

note right of O1
  No specialist, regulated or legal vocabulary needing
  stakeholder-validated definitions: the vocabulary is fixed by
  CON-001 (four worker categories), CON-006 (the clocking pair)
  and CON-008 (EmployeeId = sAMAccountName). Terms are defined
  where they are used, in the Supplementary Specification.
end note

note right of O2
  The phase condition holds in Elaboration. The second condition
  - at least one technical risk requiring empirical validation
  (Risk List) - does not. The Risk List owns the scores: each
  technical risk has its cause removed by a design decision the
  Design Model fixes, with a Test Case bound to the measure, and
  R008 and R009 are avoided by the team's own change requests -
  the residual rework of PR #1 (Issue #6), the CI PostgreSQL
  service (Issue #10) and then the measures. No risk is decided
  by a prototype.
end note

note right of O3
  Four stored records - clocking record, audit record, news item,
  worker-category link - far below ten entities; no migration in
  scope; the person contributes two columns and nothing else
  (CON-016). Persistence lives in the Design Model: the Database
  Designer's stage refines the Data View of the SAD into
  persistent data classes. No separate Data Model artifact.
end note

note right of O4
  The phase condition holds; no distributed or multi-node topology
  does. One application node and one PostgreSQL 18 node on the
  estate Infrastructure runs (CON-005, NFR-004), reachable only
  from the corporate network (CON-007); the three offices are
  network locations, one timezone (CON-004). Deployment is the
  Deployment View section of the SAD.
end note

note right of O5
  The visual layer is fixed by the mandatory stakeholder input
  docs/inputs/employee-portal-design.html - layout, components,
  states, palette, typography, the three views. Boundary classes
  and the navigation map in the Design Model follow it; no
  prototype is needed to obtain a validation the input gave.
end note

note right of O6
  No formal delivery, no regulatory audit, no contractual test
  reporting - NFR-001 states no external compliance regime applies
  and no retention period is mandated. Test scope per iteration is
  set by the Iteration Plan; the Test Evaluation Summary carries
  the Evaluation Mission and the testability verdicts.
end note
@enduml
```

| Optional artifact | Verdict | The fact it is judged on | Where it lives instead |
|---|---|---|---|
| Glossary | NOT TRIGGERED | No specialist, regulated or legal vocabulary; terms are fixed by CON-001, CON-006, CON-008 | Supplementary Specification, where each term is defined |
| Architectural Proof-of-Concept | NOT TRIGGERED | Elaboration phase condition MET; no technical risk requires empirical validation — every cause has a design decision and a Test Case bound to its measure, and R008 and R009 are avoided by the team's own change requests, not by a prototype | Software Architecture Document §Design Mechanisms and §Quality; Test Case for the bound measure |
| Data Model | NOT TRIGGERED | Four stored records, no migration in scope; a person contributes two columns (CON-016) | Design Model — persistent data classes, the Database Designer's stage |
| Deployment Model | NOT TRIGGERED | Elaboration phase condition MET; one application node and one PostgreSQL 18 node inside the corporate network (CON-005, NFR-004, CON-007) | Software Architecture Document §Deployment View |
| User-Interface Prototype | NOT TRIGGERED | The visual layer is fixed by the mandatory stakeholder input `docs/inputs/employee-portal-design.html` | Design Model §Boundary Classes and Navigation Map, following that input |
| Test Plan | NOT TRIGGERED | No formal delivery, no regulatory audit, no contractual test reporting (NFR-001) | Iteration Plan — per-iteration test scope; Test Evaluation Summary — Evaluation Mission |

## Roles and Ownership
No artifact primary ownership is reassigned, no role is merged, and no role is added.

| Role | Tailoring | Reason |
|---|---|---|
| Business Process Analyst | Takes no stage | business-process-led = false. Its business-modeling stages are not run; no Business Modeling artifact is produced. |
| Capsule Designer | Takes no stage | real-time-system = false. No capsule, protocol or signal work exists in a synchronous request/response portal. |
| Software Archaeologist | Takes no stage | Discovery is inactive — the project is not built on an existing system. |
| Change Control Manager | Sole decision authority on change requests | Single-cycle project with one team; no Change Control Board or architecture board is constituted. `impact:architectural` still reaches the Software Architect before approval, per the label table. |
| All other roles | At baseline | Roster and per-artifact ownership as given by the baseline. |

Contributors per project artifact: as the baseline's ownership rule assigns. The one project-specific contributor statement: the Development Case is authored by the Process Engineer, and the guideline content it points at is authored by the role that owns each referenced file — `docs/CONTRIBUTING.md` by the Process Engineer, `docs/BRANCHING_STRATEGY.md` by the Configuration Manager, `docs/DEPLOYMENT_STRATEGY.md` by the Deployment Manager, `.github/workflows/` and `.editorconfig` by the Integrator.

### Co-authored artifacts in Elaboration — written by section, never by whole replace

Primary ownership stays as the baseline assigns it. Where an artifact is co-authored, each contributor writes only its own section through the section parameter, so no collaborator's section is replaced.

| Artifact | Section | Contributing role |
|---|---|---|
| Design Model | Domain Model, Use-Case Realizations, Design Packages and Classes, Interface Contracts | Designer |
| Design Model | Persistent Data Classes | Database Designer |
| Design Model | Boundary Classes and Navigation Map | User Interface Designer |
| Design Model | Traceability table | Designer |
| Design Model | no section — real-time-system = false | Capsule Designer takes no stage |

The Design Model carries no Capsule section on this project: real-time-system = false, so the Capsule Designer owns no section and takes no stage. A contributor that replaces the whole document rather than its own section overwrites another role's work — the section parameter is the rule, not a convenience.

## Guidelines and Procedures
### Measurement policy

The process measures two quantities and no others: tokens consumed, and elapsed time split into agent time and human queue time. What this project does with each:

```plantuml
@startuml
title Measurement policy - the two measures, and what this project does with them

hide empty members

class "Tokens consumed" as M1 <<measure>>
class "Elapsed time - agent time" as M2 <<measure>>
class "Elapsed time - human queue time" as M3 <<measure>>

class "Iteration Assessment" as D1 <<artifact>>
class "Iteration Plan" as D2 <<artifact>>
class "Tailoring review" as D3 <<decision>>
class "Human-gate risk" as D4 <<decision>>

class "Project Manager" as R1 <<role>>
class "Process Engineer" as R2 <<role>>
class "Stakeholder" as S1 <<stakeholder>>

M1 --> D1
M1 --> D2
M1 --> D3
M2 --> D1
M2 --> D2
M3 --> D4

D1 --> R1 : is read by
D1 --> S1 : is read by
D2 --> R1 : is read by
D3 --> R2 : is read and tailored by
D4 --> R1 : is read and escalated by

note bottom of M1
  No token budget is declared for this project.
  No box, no cut, no deferred scope: the measured
  spend is recorded and the next iteration is
  forecast from it.
end note

note bottom of M2
  Measured actuals of closed phases arrive from the
  work order. A per-iteration velocity is never quoted
  and the two clocks are never added.
end note

note bottom of M3
  A human gate is a risk, not an estimate: bounded in the
  Risk List, ceiling 14 days, after which the process
  suspends and the Project Manager escalates. No estimate
  is ever invented for it.
end note
@enduml
```

| Measure | Decision it enables | Who reads it |
|---|---|---|
| Tokens consumed | Forecast the next iteration's spend from the measured actuals of closed phases; and decide whether the live artifact surface is still worth its cost of being re-read every phase (DC §8.1) — a phase whose spend keeps rising without passing its milestone is the schedule slip. | Project Manager; Process Engineer for the tailoring review; the stakeholder in the Iteration Assessment. |
| Elapsed time — agent time | Place parallel work where parallelism buys clock and costs tokens; compare with the tokens it costs. | Project Manager. |
| Elapsed time — human queue time | Bound a human gate as a risk in the Risk List (ceiling 14 days, then the process suspends and the Project Manager escalates). Never added to agent time; never estimated. | Project Manager; escalated to the stakeholder. |

Nothing else is measured: no velocity, no person-days, no story points. No quantitative claim is made without a source; an unsourced figure carries `[ASSUMPTION — requires validation]`.

### Guideline and tool references

Guideline content is not duplicated here. Each source is referenced by path or by the section that holds it, and its owning role is named.

| Source | Owner | What the team reads there |
|---|---|---|
| `docs/CONTRIBUTING.md` | Process Engineer | How a change is requested, labelled and reviewed; the label vocabulary; pointers to the branching and deployment documents; the code and test conventions, each naming the Software Architecture Document section it comes from; what a review checks. This file holds over any other guide in the repository. |
| `.github/workflows/` | Integrator | The CI configuration; its content is the Integrator's. |
| `.editorconfig` | Integrator | The repository's code-style configuration; its content is the Integrator's. |
| `docs/BRANCHING_STRATEGY.md` | Configuration Manager | Branch naming, the integration line, baselines and tags; its content is the Configuration Manager's. |
| `docs/DEPLOYMENT_STRATEGY.md` | Deployment Manager | How a build reaches the estate Infrastructure operates; its content is the Deployment Manager's. |
| `docs/inputs/employee-portal-design.html` | Stakeholder — mandatory design input | The UI visual layer — layout, components, states, palette, typography, the three views — and the target stack (.NET 10, Razor Pages, Chrome and Edge). |
| Software Architecture Document §Use-Case View | Software Architect | The architectural scenario per use case and the risk each confronts. |
| Software Architecture Document §Logical View | Software Architect | The nine elements behind their interfaces, and the rule that a caller reaches an element through the interface it offers. |
| Software Architecture Document §Implementation View | Software Architect | The subsystem-to-project layout under `src/` and `tests/` and the version stack the project builds against. |
| Software Architecture Document §Design Mechanisms | Software Architect | The mechanism each subsystem must use: the audited write, the store-enforced invariants, the idempotent press key, the live LDAP read, the session contract, the corporate clock. |
| Software Architecture Document §Data View | Software Architect | The four stored records and the invariants each must hold. |
| Software Architecture Document §Quality | Software Architect | The risk-to-measure binding and the quality requirements each measure answers. |
| Design Model §Design Overview | Designer | The dependency rule: what the Design Model names is injected, never constructed. |
| Design Model §Persistent Data Classes | Database Designer | The four tables, their constraints and indexes — the schema the persistence code implements. |
| Design Model §Design Packages and Classes | Designer | The design classes and the interfaces they offer. |
| Design Model §Interface Contracts | Designer | The ten boundary interfaces, their operations, preconditions and postconditions. |
| Design Model §Boundary Classes and Navigation Map | User Interface Designer | The six screens, the navigation topology and the UI patterns every screen follows. |

A convention is stated by its source and not by this document: a tool configuration is referenced by path and owning role only, never by whether it exists or how it runs. Where the architecture fixes a convention, `docs/CONTRIBUTING.md` §4 carries it and names the Software Architecture Document section it comes from. A convention no source establishes is not written here.

### Procedure: prepare the environment for an iteration

The checkpoint recurs at the open of every iteration, not once at Inception: it fixes the entry condition the process is ready under and the exit condition the phase hands the milestone review.

```plantuml
@startuml
title Entry and exit checkpoint of an Elaboration iteration - what the Process Engineer confirms before work starts and before the milestone review

start
partition "Entry - Prepare Environment for an Iteration" {
  :read the Development Case against the phase opening;
  :re-evaluate the six DC 5.2 optional triggers;
  :re-confirm the version policy against the declared Constraints;
  if (a trigger, a discipline, a risk or a tool reference changed?) then (yes)
    :record_optional_artifact_triggers - the full list of fired optionals;
    :upsert_artifact Development Case;
  else (no)
    :leave the Development Case as written;
  endif
  :the process is ready for the discipline order of the phase;
}
partition "During - Support Environment During an Iteration" {
  :a process question is answered in the same iteration cycle;
  :a blocking process question is put to the stakeholder once, the same round;
  :a tailoring change enters only by an approved change request
  assigned to the Process Engineer;
}
partition "Exit - what the phase hands the milestone review" {
  :each active discipline of Elaboration ran its stages at the canonical
  intensity - Requirements High, Analysis & Design Critical,
  Implementation Medium, Test Medium, Deployment Low,
  Configuration & Change Management Medium, Project Management Medium,
  Environment Medium;
  :every departure from the baseline the phase needed is in this
  Development Case, with its reason;
  :no optional artifact is produced whose trigger is recorded NOT FIRED;
  :the milestone review runs Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator - in that order;
}
stop
@enduml
```

| Checkpoint | What makes it pass |
|---|---|
| Entry — process ready | A Development Case exists and carries this iteration's tailoring; the six §5.2 triggers are recorded for this iteration; the version policy is re-confirmed against the declared Constraints |
| Entry — plan consistent | The Iteration Plan names only stages the IARI process runs in this phase, each with its owning role, and no artifact a phase does not produce |
| During | Process questions answered within the same iteration cycle; a blocking one escalated to the stakeholder in the round it arises |
| Exit | Each active discipline ran its stages at the canonical intensity; every departure the phase needed is recorded with its reason; no NOT FIRED optional was produced |

### Procedure: process support during the iteration

| Situation | Route | Who answers |
|---|---|---|
| A process question — how a guideline applies, which artifact a stage writes, what a stage may leave unwritten | Direct to the Process Engineer | Process Engineer, within the same iteration cycle. |
| A blocking process question — the team cannot proceed on a stated rule | Escalated the same round with `ask_stakeholder` when only the stakeholder can decide | Stakeholder; the Process Engineer records the answer in this Development Case. |
| An ambiguous template or a step that does not fit the work | Change Request against the process, `assigned:process-engineer` once approved | Change Control Manager approves; the Process Engineer revises this Development Case at its next stage. |
| A tool configuration that does not do what the team needs | Change Request to the role that owns the path | The owning role — Integrator for `.github/workflows/` and `.editorconfig`, Configuration Manager for `docs/BRANCHING_STRATEGY.md`, Deployment Manager for `docs/DEPLOYMENT_STRATEGY.md`. |
| A finding recorded on an artifact | Rework by the artifact's owner, in its next turn, Critical and Major first | Owner; the lens that raised the finding closes it. |
| Any change to a tailoring decision in this Development Case | Change Request approved by the Change Control Manager | Process Engineer executes it. |

### Procedure: revision of this Development Case

The Development Case is revised only against observed data — a finding in the Review Record, a Change Request, an Iteration Assessment, or an observation recorded through the SCM tools. A revision names the observation it answers. The tailoring decisions above are re-confirmed at the open of every iteration by the procedure above; a decision that no longer matches the project's facts is changed by Change Request, never silently.

### Procedure: UI work against the mandatory design input

Designer, User Interface Designer and Implementer work from `docs/inputs/employee-portal-design.html` for the visual layer and the target stack. A departure from it — a layout, a component, a state, a palette token or a stack choice — is a Change Request with `impact:architectural`, decided by the Software Architect before approval. No User-Interface Prototype is produced to renegotiate a visual layer the stakeholder already fixed.

### Discipline-expert tailoring integrated for Elaboration

Each row is a departure the discipline that owns the work put to this Development Case, and the section it lands in. A discipline the project runs as the baseline has no row — its guideline content is in the sources above.

| Expert | What it put | Departure it produces | Section it lands in |
|---|---|---|---|
| Software Architect | persistence is designed in the Design Model; the topology is the SAD Deployment View; every technical risk carries a mechanism in the SAD and a measure at the Tester's stage | Data Model, Deployment Model and Architectural Proof-of-Concept NOT TRIGGERED — no separate artifact for what the SAD and the Design Model already carry | Optional Artifact Triggers |
| Database Designer | the persistence design is the `Persistent Data Classes` section of the Design Model — four tables, their constraints and indexes | that section is the Database Designer's; no Data Model artifact is produced | Roles and Ownership, Artifacts and Templates |
| User Interface Designer | the screens, the navigation topology and the UI patterns are the `Boundary Classes and Navigation Map` section of the Design Model | that section is the User Interface Designer's; no User-Interface Prototype is produced — the design input is authoritative | Roles and Ownership |
| Designer | the Domain Model, Use-Case Realizations, Design Packages and Classes, Interface Contracts and Traceability table are the Designer's | the Design Model is written by section, never by a whole-document replace | Roles and Ownership |
| Test Manager | test scope per iteration is set by the Iteration Plan; the Test Evaluation Summary carries the Evaluation Mission and the testability verdicts | Test Plan NOT TRIGGERED | Optional Artifact Triggers |
| System Analyst | eleven use-case specifications; the four NFRs and the sixteen declared constraints in the Supplementary Specification; no separate glossary | Glossary NOT TRIGGERED | Optional Artifact Triggers |

**Contributors on the co-authored Design Model.** Primary ownership of the artifact stays as the baseline assigns it. Within it, the Designer owns Domain Model, Use-Case Realizations, Design Packages and Classes, Interface Contracts and the Traceability table; the Database Designer owns Persistent Data Classes; the User Interface Designer owns Boundary Classes and Navigation Map. The Capsule Designer owns no section — real-time-system = false. Each of those three writes its own section through the section parameter, so no collaborator's section is replaced.

### Reference to this document

This Development Case is cited by section name (for example `Development Case, Optional Artifact Triggers`). It carries no numbered paragraphs, and it restates none of the baseline it inherits: the intensity matrix, the optional-trigger conditions and the risk scale are the IARI baseline's, cited where the process uses them.

### Process observations carried into the next iteration

Each observation is a defect the milestone review exposed in what this process instructs, and the tailoring consequence taken here.

| Observation | Evidence | The change to this Development Case |
|---|---|---|
| A rule cited an anchor of this Development Case that does not exist. | `Risk List#F1`, both lenses — the Risk List cited a numbered section this document never had. | This document is cited by section name and carries no numbered paragraphs. A rule cites the IARI baseline directly where the baseline is what holds it. |
| A gate document stated the state of another role's artifact, and the state went stale before the milestone read it. | `Iteration Plan#F1` and `Iteration Plan#F4`, both lenses; the stale wording produced a "Not met" verdict in the Iteration Assessment although nothing was missing. | A plan, an assessment or this document names a role, a stage and an artifact — never whether that artifact is written, drafted or approved. The artifact's own status is the registry's. |
| An ordering was given with no rule declared, and two records gave two orders. | `Iteration Plan#F2` and `Iteration Plan#F3`, both lenses. | Where the process puts risks in an order it names the rule that orders them, and the rule is the same one in the Iteration Plan, the Risk List and the Software Architecture Document. |
| An artifact copied the Risk List's scores, and the copy stopped matching the record the Risk List holds. | `Development Case#F1`, `Software Architecture Document#F4`, `Test Case#F1`, `Test Evaluation Summary#F4` — one lens finding each. | The Risk List owns the scores. This document cites a risk by its identifier and never restates its exposure, its magnitude, or how many risks of a band the List carries; where an ordering is needed the Risk List's own order is cited. |
| An exit criterion that rested on a measure was answered on the design decision instead of on a measured result. | Iteration Assessment — exit criterion E8; `Implementation Model#F2`, `#F3`, `#F4`; R008. | An exit criterion that rests on a measure closes on a recorded result and on nothing else — never on a design decision, a bound Test Case, or a green build. The rework that makes a measure runnable precedes the measure, and no clocking write, directory read, export or audited write is implemented ahead of the measure that confirms its decision. |
| The live artifact surface grew from 180,018 to 707,677 characters in one phase. | Iteration Assessment adjustment A7 — Design Model 160,809, Test Case 92,504, Review Record 97,423, Software Architecture Document 69,959, Use-Case Model 75,547. | The tailoring adds nothing to the surface: no optional artifact, no template, no new document. The surface is reported at each iteration close and reviewed here against the trend; one iteration sets no threshold, and no artifact is cut or deferred to shrink it. |
| Three artifacts dated their own captions to another iteration: a diagram title, a table header and body prose named the iteration rather than the phase or the subject. | `Use-Case Model#F3`, `Test Evaluation Summary#F7`, `Development Case#F2` — one lens, one defect each; a caption is not Document Control. | Document Control alone carries phase, status and the iteration under review. A diagram title, a table header, a block title and body prose name the phase or the subject and carry no iteration number; a caption that dates an artifact is a defect. This document's own titles are corrected accordingly. |

### The exit checkpoint where a measure is the deciding evidence

```plantuml
@startuml
title Exit checkpoint where a measure is the deciding evidence

start
partition "Rework that re-opens the measures - Implementation (Medium)" {
  :Integrator - the CI test job serves the store measures
  (Issue #10): a Skipped case is a measure not taken;
  :Implementer - the residual rework the Code Reviewer holds
  (Issue #6): the client-held press key on the clocking card,
  the repository, Pages-layer and export tests;
  :Code Reviewer - review of the rework branch;
  :Integrator - merge and iteration-close PR, CI green, baseline tagged;
  :Software Architect - Architecture Baseline Gate on the
  iteration-close PR;
}
partition "The measures - Test (Medium)" {
  :Tester - the five architecture measures run in the
  confrontation order the Risk List states, R003 first,
  each result recorded against its Test Case;
  if (a measure taken?) then (yes)
    :the risk is re-scored on its measure - the Risk List owns the score;
  else (no)
    :the risk stays at the score the Risk List gives it;
    :the exit criterion is not met and the iteration has not closed;
  endif
}
partition "Iteration close" {
  :Project Manager - Iteration Assessment: every exit criterion judged
  on the evidence it names, never on another artifact's own status;
  :LCA milestone review - Reviewer, Business Reviewer,
  Management Reviewer, Review Coordinator, in that order;
}
stop
@enduml
```

An exit criterion that rests on a measure closes on a recorded result and on nothing else — not a design decision, not a bound Test Case, not a green build. A measure with no running product to run against is a measure not taken, and the iteration has not closed. A test case that reports Skipped is a measure not taken.

