## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Change Request Log
The change request register is the SCM issue tracker. One change request is one issue for its whole lifecycle: triage, impact analysis, CCB disposition, verification and closure are label transitions on that same issue, never a second issue. Labels carry the machine-filterable state; the issue body carries the record. This document is the ledger every role reads to find the change request that names it.

```plantuml
@startuml
hide empty description
title Change request state machine - refined against the Elaboration 1 architecture baseline

[*] --> Logged : issue opened with change-request and cr:logged

state "cr:logged" as Logged
Logged : triage stamps the four axes - nature, severity, priority, impact
state "needs-architect-review" as Parked
Parked : impact:architectural, no architect decision yet
state "cr:approved" as Approved
Approved : assigned:role-kebab is mandatory
state "cr:deferred-next-iteration" as Deferred
state "cr:rejected" as Rejected
state "cr:complete" as Complete

Logged --> Parked : impact:architectural
Parked --> Logged : architect:concurs - gate cleared
Parked --> Rejected : architect:rejects
Logged --> Approved : CCB approves and names the executor in the same transition
Logged --> Deferred : priority medium or low, or no capacity
Logged --> Rejected : out of scope, duplicate or invalid
Deferred --> Logged : re-decided at the next iteration open
Approved --> Complete : verified - artifact corrected or every linked PR merged
Complete --> [*]
Rejected --> [*]

note right of Approved
  cr:approved without an assigned role is an ILLEGAL STATE: the
  executor filters by that label, so the CR is invisible to the
  only role that can implement it.
  priority:critical holds the release and is never deferred.
end note
note bottom of Deferred
  Deferred stays open and re-enters cr:logged at the open of the
  next iteration; it is re-decided there, never auto-approved.
end note
@enduml
```

### Label vocabulary

| Axis | Values | Assigned by |
|---|---|---|
| Registration | `change-request` | Change Control Manager at triage |
| State | `cr:logged`, `cr:approved`, `cr:deferred-next-iteration`, `cr:rejected`, `cr:complete` | Change Control Manager |
| Nature | `nature:defect`, `nature:enhancement`, `nature:new-feature`, `nature:refactoring` | Change Control Manager at triage |
| Severity — consequence | `severity:blocker`, `severity:major`, `severity:minor`, `severity:trivial` | Submitter declares; Change Control Manager confirms |
| Priority — urgency | `priority:critical`, `priority:high`, `priority:medium`, `priority:low` | Change Control Manager alone |
| Impact | `impact:architectural`, `impact:cross-cutting`, `impact:local` | Change Control Manager at triage |
| Executor | `assigned:<role-kebab>` | Change Control Manager, in the same transition as `cr:approved` |
| Architectural gate | `needs-architect-review`, `architect:concurs`, `architect:rejects` | Change Control Manager; decision by the Software Architect |

Severity and priority are two independent axes: severity is the consequence of the defect, priority is the urgency the CCB assigns to it. Priority is never derived from severity.

### Change request data model

```plantuml
@startuml
hide empty members
skinparam classAttributeIconSize 0
title Change request data model - mandatory attributes carried as Issue labels and Issue body

class "ChangeRequest" as CR <<issue>> {
  number : int  <<Issue #N>>
  state : open | closed
  body : submitted text, appended by CCM
  --
  labels = the machine-filterable state
}

class "Axes" as AX <<labels>> {
  nature : defect | enhancement | new-feature | refactoring
  severity : blocker | major | minor | trivial
  priority : critical | high | medium | low
  impact : architectural | local | cross-cutting
  state : cr:logged | cr:approved | cr:complete | cr:deferred-next-iteration | cr:rejected
  executor : assigned:role-kebab  (mandatory once cr:approved)
  gate : needs-architect-review | architect:concurs | architect:rejects
}

class "ImpactAnalysis" as IA <<section>> {
  affectedArtifacts : artifact section or source path
  affectedUseCases : UC-NNN
  affectedRequirements : FR-NNN, NFR-NNN, CON-NNN
  affectedRisks : RNNN
  costTokens : measured or ASSUMPTION with basis
  scheduleEffect : which iteration the change enters
  architecturalAssessment : required when impact:architectural
}

class "CcbDecision" as DEC <<appended body>> {
  decision : approved | deferred | rejected
  decidedBy : Change Control Manager
  decidedOn : the work order date
  ownerRole : named in the same transition as cr:approved
  rationale : the reason, or the Architect's reason on architect:rejects
}

class "Verification" as VER <<appended body>> {
  basis : artifact section read | linked pull requests merged
  verifiedOn : the work order date
}

class "Role" as ROLE <<Development Case>> {
  name : kebab form used in assigned:role-kebab
  readsLedger : every role reads the Change Request ledger
}

CR *-- AX
CR *-- IA
CR *-- DEC
CR *-- VER
DEC --> ROLE : names the executor from the Development Case
IA --> IA : architectural impact needs the Software Architect before approval
@enduml
```

### Register

| Issue | Change request | Nature | Severity | Priority | Impact | State | Executor |
|---|---|---|---|---|---|---|---|
| `Issue #6` | Architectural prototype serves no declared function — architecture test execution blocked | defect | blocker | critical | cross-cutting | `cr:approved` | `assigned:implementer` |
| `Issue #10` | Provision a PostgreSQL 18 service in the CI test job so the integration measures run instead of skipping | defect | minor | high | local | `cr:approved` | `assigned:integrator` |
| `Issue #11` | Self-audit: a pull request was merged with review state NONE in Elaboration iteration 2 | defect | minor | high | local | `cr:approved` | `assigned:integrator` |
| `Issue #12` | Record the inert stray path in `docs/BRANCHING_STRATEGY.md` §1 and §5 | defect | minor | low | local | `cr:approved` | `assigned:configuration-manager` |
| `Issue #4` | Stray path whose directory name begins with a space cannot be removed from `main` | defect | minor | low | local | `cr:approved` | `assigned:integrator` |
| `Issue #2` | Solution sync in `.github/workflows/ci.yml` cannot add the six-project `ProjectReference` layout | defect | major | high | local | `cr:complete` | `assigned:integrator` |
| `Issue #7` | Self-audit: no terminal review decision on `PR #3` in Elaboration iteration 1 | defect | minor | low | local | `cr:complete` | no executor — no work outstanding |

`Issue #5` carries the `iteration-close` label: it is the integration outcome record of an iteration, not a change request, and it stands outside this register. `PR #9` is the open iteration-close pull request of Elaboration iteration 2.

`Issue #2` and `Issue #7` are closed: each carries a closure record in its own body naming the evidence it closed against. Five change requests are open, each with one executor.

### Register metrics

Computed from the issue tracker by label filter on 2026-12-26.

| Metric | Value | Filter |
|---|---|---|
| Change requests registered | 7 | `change-request` |
| Open | 5 | `change-request` + state open |
| Closed | 2 | `change-request` + state closed |
| By state, open | `cr:approved` 5 | `cr:approved` |
| By state, closed this iteration | `cr:complete` 2 | `cr:complete` |
| By executor, open | `assigned:integrator` 3, `assigned:implementer` 1, `assigned:configuration-manager` 1 | `assigned:*` |
| By priority, open | critical 1, high 2, low 2 | `priority:*` |
| By severity, open | blocker 1, minor 4 | `severity:*` |
| By nature, open | defect 5 | `nature:*` |
| By impact, open | cross-cutting 1, local 4 | `impact:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| Deferred | 0 | `cr:deferred-next-iteration` |
| Rejected | 0 | `cr:rejected` |
| Approved without an executor | 0 | `cr:approved` where no `assigned:*` is present |

Two change requests, `Issue #6` and `Issue #4`, crossed the Elaboration 1 close and are carried into this iteration; the other three were raised in this iteration. No aging figure in days is recorded: the unit this project measures is tokens and elapsed time, and neither is attributable per change request before its implementing turn runs.

## Impact Analysis
Every approved change request carries its impact analysis in its own issue body, appended by the CCB at the disposition. This section states the procedure and the axes the analysis covers.

```plantuml
@startuml
title CCB review workflow - Cuba Corp Portal Elaboration, single decision authority

start
:change request raised as a GitHub Issue;
:CCM triage - stamp nature, severity, priority, impact;
if (impact:architectural and no architect decision?) then (yes)
  :add needs-architect-review;
  :Software Architect decides - architect:concurs or architect:rejects;
  if (architect:rejects?) then (yes)
    :reject - the Architect's reason is the rationale;
    stop
  else (no)
    :gate cleared - the CR returns to the CCB;
  endif
else (no)
endif
:derive the executor role from the artifact the CR targets
(Development Case Roles and Ownership);
if (an executor is derivable?) then (yes)
  if (stakeholder rework order? or priority:critical?) then (yes)
    :approve - name the executor in the same transition
    cr:approved + assigned:role-kebab - cr:logged;
  elseif (capacity this iteration and priority high?) then (yes)
    :approve - or defer when the iteration has no capacity
    cr:deferred-next-iteration - cr:logged;
  else (medium or low)
    :defer - cr:deferred-next-iteration - cr:logged;
  endif
else (no)
  :defer with the reason - never approve without an executor;
endif
:executor reads the Change Request ledger and implements;
:CCM verifies - artifact section read, or every linked PR merged;
if (verified?) then (yes)
  :close - cr:complete, state closed, basis appended;
else (no)
  :leave open - re-checked next iteration;
endif
stop
@enduml
```

### Procedure

1. **Registration.** An issue that is a change request carries `change-request` and a state label. An open issue that is a CR and carries no state label is registered into `cr:logged` before anything else.
2. **Triage.** The CCM stamps the four axes — nature, severity, priority, impact — and records the affected artifacts, use cases, requirements and risks from the item's own text and the architecture baseline. `impact:architectural` routes the CR to the Software Architect and parks it under `needs-architect-review` until the Architect's decision is recorded.
3. **Disposition.** The CCM approves, defers or rejects. Approval is two acts in this order: derive the executor from the artifact the CR targets (Development Case, Roles and Ownership), then transition labels and append the decision. No executor derivable means the CR is deferred, never approved. `priority:critical` is never deferred; a stakeholder rework order is approved regardless of priority or capacity.
4. **Verification and closure.** An approved CR targeting an artifact closes when the correction is verified by reading the artifact section it names. An approved CR targeting code or repository content closes when every linked pull request is closed and merged. No linked pull request, or any linked pull request still open, leaves the CR open.

### Impact recorded per approved change request

| Issue | Affected use cases | Affected requirements | Affected architecture | Architectural gate | Schedule |
|---|---|---|---|---|---|
| `Issue #6` | UC-001 – UC-011 | FR-001 – FR-011; NFR-001, NFR-002, NFR-003, NFR-004 | COMP-001, COMP-007 — remedy restores conformance with the baseline, no architectural change | not opened | `priority:critical` — work starts at the next implementing turn |
| `Issue #10` | none directly — makes the R003, R005, R004 measures execute | none directly | none — `.github/workflows/ci.yml` `test` job only | not opened | `priority:high` — next Elaboration iteration, Integrator's Architecture Build |
| `Issue #11` | none | none | none — the process invariant governing a merge | not opened | `priority:high` — binds the next merge the Integrator performs, including the iteration-close pull request |
| `Issue #12` | none | none | none | not opened | `priority:low` — approved now; the recording is the condition `Issue #4` closes on |
| `Issue #4` | none | none | none | not opened | `priority:low` — repository maintenance; closed by the inert-path recording of `Issue #12` |
| `Issue #2` | none directly — unblocks the six-project `ProjectReference` layout of the Implementation View | none directly | none — the Software Architecture Document §Implementation View already fixes the layout | not opened | closed `cr:complete` — solution sync idempotent on `main` |
| `Issue #7` | none | none | none | not opened | closed `cr:complete` — no work outstanding |

Cost is recorded in the currency this project measures: `[ASSUMPTION — requires validation]` for every open change request, because no Elaboration iteration has closed and the spend of an implementing turn cannot be measured before it runs. The one closed phase measured is Inception, and no per-iteration velocity is derived from it.

No approved CR changes the architecture baseline: `Issue #6`, `Issue #10` and `Issue #4` remove obstacles to conforming with the Software Architecture Document as it stands, `Issue #12` records a repository fact, and `Issue #11` restores a process invariant. `impact:architectural` is therefore stamped on none, and no CR waits on the Software Architect.

### Verification basis of the closed change requests

| Issue | Closed on | Evidence |
|---|---|---|
| `Issue #2` | 2026-12-26 | `PR #8` (`chore/ci-solution-sync-idempotent → main`) closed and its change on `main` — the approval's scope, the solution-sync step's idempotence, is met |
| `Issue #7` | 2026-12-26 | A terminal review decision now exists for `PR #3`: APPROVED (review 6514958701), Review Record, Code Reviewer lens |

## Decisions and Status

Open change requests and the role that executes each. Every role reads this table to find the change request that names it.

| Issue | Artifact § section | Owner role | Change required |
|---|---|---|---|
| `Issue #6` | `Implementation Model` — the sources on `PR #1`; Software Architecture Document §Implementation View (OIDC client), Design Model §Boundary Classes and Navigation Map and §Interface Contracts (entry points) | Implementer | Wire the OIDC client CON-003 already provides and expose the entry points the Design Model names, so the five architecture measures can run against a product that serves its declared function |
| `Issue #2` | `.github/workflows/ci.yml` — the solution-sync step only; Software Architecture Document §Implementation View recorded against it | Integrator | Make the solution sync idempotent: skip a project already in the solution, tolerate a refusal only when the project is present afterwards, fail the job when it is still absent |
| `Issue #4` | `main` branch tree — the path whose directory name begins with a space; `docs/BRANCHING_STRATEGY.md` if the path cannot be removed | Integrator | Remove the stray path, or record it as inert in `docs/BRANCHING_STRATEGY.md` under a change request the Configuration Manager raises at its Baseline Identification Scheme stage |

No change request is deferred, rejected or complete. Nothing in this register is awaiting the Software Architect, and no approved change request is without an executor.
