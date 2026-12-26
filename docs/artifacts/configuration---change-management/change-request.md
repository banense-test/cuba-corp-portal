## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Change Request Log
The change request register is the SCM issue tracker. One change request is one issue for its whole lifecycle: triage, impact analysis, CCB disposition, verification and closure are label transitions on that same issue, never a second issue. Labels carry the machine-filterable state; the issue body carries the record. This document is the ledger every role reads to find the change request that names it.

```plantuml
@startuml
hide empty description
title Change request state machine - refined against the architecture baseline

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

Every issue the tracker holds as a change request, with the labels it carries there. The State column is the `cr:*` label.

| Issue | Change request | Nature | Severity | Priority | Impact | State | Executor |
|---|---|---|---|---|---|---|---|
| `Issue #16` | CI regression on `iteration/E3` after the `PR #14` merge — the PostgreSQL 18 integration measures now execute and 12 fail; merge loop halted | defect | blocker | critical | local | `cr:approved` | `assigned:implementer` |
| `Issue #21` | The integration suite fails in its own harness — parallel test classes `TRUNCATE` the one PostgreSQL 18 test database | defect | major | critical | local | `cr:approved` | `assigned:implementer` |
| `Issue #6` | Architectural prototype serves no declared function — architecture test execution blocked | defect | blocker | critical | cross-cutting | `cr:approved` | `assigned:implementer` |
| `Issue #10` | Provision a PostgreSQL 18 service in the CI test job so the integration measures run instead of skipping | defect | minor | high | local | `cr:approved` | `assigned:integrator` |
| `Issue #18` | The component diagram in the `PR #17` body closes with a malformed delimiter (`@endenduml`) | defect | minor | high | local | `cr:approved` | `assigned:integrator` |
| `Issue #15` | Self-audit: Code Reviewer broke a process invariant in Elaboration iteration 3 — `PR #1` and `PR #9` carry no terminal review decision | defect | minor | high | local | `cr:approved` | `assigned:code-reviewer` |
| `Issue #12` | Record the inert stray path in `docs/BRANCHING_STRATEGY.md` §1 and §5 | defect | minor | low | local | `cr:approved` | `assigned:configuration-manager` |
| `Issue #4` | Stray path whose directory name begins with a space cannot be removed from `main` | defect | minor | low | local | `cr:approved` | `assigned:integrator` |
| `Issue #19` | The CI `test` job runs on `ubuntu-latest` to get the approved PostgreSQL 18 service | defect | minor | high | architectural | `cr:complete` | `architect:concurs` — the artifact correction is verified |
| `Issue #13` | `PR #1` targets the superseded workspace `iteration/E1`, so the rework would not reach the iteration-close pull request | defect | major | high | local | `cr:complete` | no executor — superseded by `PR #14` on `iteration/E3` |
| `Issue #20` | Record: stray paths and two checkout-broken CI runs on `iteration/E3` while the `Issue #10` change was written | defect | minor | low | local | `cr:complete` | no executor — a record, no remedy asked |
| `Issue #11` | Self-audit: a pull request was merged with review state NONE in Elaboration iteration 2 | defect | minor | high | local | `cr:complete` | no executor — honoured at the `PR #14` merge |
| `Issue #2` | Solution sync in `.github/workflows/ci.yml` cannot add the six-project `ProjectReference` layout | defect | major | high | local | `cr:complete` | `assigned:integrator` |
| `Issue #7` | Self-audit: no terminal review decision on `PR #3` in Elaboration iteration 1 | defect | minor | low | local | `cr:complete` | no executor — no work outstanding |

`Issue #5` carries the `iteration-close` label: it is the integration outcome record of an iteration, not a change request, and it stands outside this register. `PR #17` is the open iteration-close pull request of Elaboration iteration 3; `PR #9` is the iteration-close pull request of Elaboration iteration 2, still open.

Eight change requests are open, each with one executor. No change request is deferred, rejected or parked for the Software Architect.

### Register metrics

Computed from the issue tracker by label filter on 2026-12-26.

| Metric | Value | Filter |
|---|---|---|
| Change requests registered | 14 | `change-request` |
| Open | 8 | `change-request` + state open |
| Closed | 6 | `change-request` + state closed |
| By state, open | `cr:approved` 8 | `cr:approved` |
| By state, closed | `cr:complete` 6 | `cr:complete` |
| By executor, open | `assigned:implementer` 3, `assigned:integrator` 3, `assigned:configuration-manager` 1, `assigned:code-reviewer` 1 | `assigned:*` |
| By priority, open | critical 3, high 3, low 2 | `priority:*` |
| By severity, open | blocker 2, major 1, minor 5 | `severity:*` |
| By nature, open | defect 8 | `nature:*` |
| By impact, open | local 7, cross-cutting 1 | `impact:*` |
| Parked for the Architect | 0 | `needs-architect-review` |
| Deferred | 0 | `cr:deferred-next-iteration` |
| Rejected | 0 | `cr:rejected` |
| Approved without an executor | 0 | `cr:approved` where no `assigned:*` is present |

Two change requests, `Issue #6` and `Issue #4`, crossed the Elaboration 1 close and are carried into this iteration. No aging figure in days is recorded: the unit this project measures is tokens and elapsed time, and neither is attributable per change request before its implementing turn runs.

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
| `Issue #16` | UC-001, UC-004, UC-009 — the store measures | CON-006, CON-010, CON-013, NFR-001 | none — `impact:local`; the schema script and the store tests conform with the Design Model as it stands | not opened | `priority:critical` — work starts at the next implementing turn on a `feature/E3-*` branch cut from `iteration/E3` |
| `Issue #21` | UC-009, and the store measures of UC-001 and UC-004 | CON-013, CON-006, CON-010, NFR-001 | none — `impact:local`; the integration test harness only | not opened | `priority:critical` — lands before the residual failures of `Issue #16` can be read |
| `Issue #6` | UC-001 – UC-011 | FR-001 – FR-011; NFR-001, NFR-002, NFR-003, NFR-004 | COMP-001, COMP-007 — remedy restores conformance with the baseline, no architectural change | not opened | `priority:critical` — work starts at the next implementing turn |
| `Issue #10` | none directly — makes the R003, R005, R004 measures execute | none directly | none — `.github/workflows/ci.yml` `test` job only | not opened | `priority:high` — executed on `iteration/E3`; `CI run 52006121722` shows all 135 cases executing, 0 Skipped |
| `Issue #18` | none | none | none — the body of `PR #17` | not opened | `priority:high` — at the close resubmission once `Issue #16` clears `iteration/E3` |
| `Issue #15` | none | none | none — a terminal review decision on `PR #1` and `PR #9` | not opened | `priority:high` — both pull requests stand in the merge loop this iteration closes |
| `Issue #12` | none | none | none | not opened | `priority:low` — the recording is the condition `Issue #4` closes on |
| `Issue #4` | none | none | none | not opened | `priority:low` — repository maintenance; closed by the inert-path recording of `Issue #12` |
| `Issue #19` | none | none directly — it makes the R003, R005, R004 measures execute | **yes** — the CI `test` job's host, against the `Build host` row of the Software Architecture Document §Implementation View | **opened and cleared** — `needs-architect-review` → `architect:concurs`, alternative 1 accepted by the Software Architect; the SAD carries the decision in §Implementation View (`Test host` row) and §Deployment View | closed `cr:complete` — the artifact correction is verified |
| `Issue #13` | UC-001 and the entry points CLS-001 – CLS-018 the rework realises | FR-001 – FR-011, NFR-001 – NFR-004 | none — `impact:local`; the branching strategy already fixes the per-iteration workspace | not opened | closed `cr:complete` — superseded by `PR #14` on `iteration/E3` |
| `Issue #20` | none | none | none — `impact:local` | not opened | closed `cr:complete` — a record of what the repository carried transiently; no remedy asked of any role |
| `Issue #11` | none | none | none — the process invariant governing a merge | not opened | closed `cr:complete` — honoured at the `PR #14` merge (APPROVED, review 6516640719) |
| `Issue #2` | none directly — unblocks the six-project `ProjectReference` layout of the Implementation View | none directly | none — the Software Architecture Document §Implementation View already fixes the layout | not opened | closed `cr:complete` — solution sync idempotent on `main` |
| `Issue #7` | none | none | none | not opened | closed `cr:complete` — no work outstanding |

Cost is recorded in the currency this project measures: `[ASSUMPTION — requires validation]` for every open change request, because no Elaboration iteration has closed and the spend of an implementing turn cannot be measured before it runs. The one closed phase measured is Inception, and no per-iteration velocity is derived from it.

One change request carried architectural impact: `Issue #19`. The Software Architect decided it in the issue itself — alternative 1 accepted, the `test` job on `ubuntu-latest` with the `postgres:18` service container, the `build` job on `windows-latest`, CON-005 untouched because a CI runner is build infrastructure and not a deployment node. The Software Architecture Document now states it in §Implementation View and §Deployment View, and the decision raised no further change request. Every other approved change request removes an obstacle to conforming with the baseline as it stands, records a repository fact, or restores a process invariant.

### Verification basis of the closed change requests

| Issue | Closed on | Evidence |
|---|---|---|
| `Issue #19` | 2026-12-26 | `Software Architecture Document` §Implementation View (`Build host` and `Test host` rows) and §Deployment View read; both carry the Architect's decision |
| `Issue #13` | 2026-12-26 | `PR #14` (`feature/E3-R003-clocking-press → iteration/E3`) merged, review state APPROVED, merge SHA `124be8759893dd3dad244a51281ad115356c9d62`; `PR #17` carries `iteration/E3` to `main` |
| `Issue #20` | 2026-12-26 | A process record: the paths it names are its own record of what was removed, and its suggestion concerns repository tooling no role of this project owns |
| `Issue #11` | 2026-12-26 | `PR #14` merged with review state APPROVED (review 6516640719) — the invariant is honoured at the one merge since the record |
| `Issue #2` | 2026-12-26 | `PR #8` (`chore/ci-solution-sync-idempotent → main`) closed and its change on `main` — the solution-sync step is idempotent |
| `Issue #7` | 2026-12-26 | A terminal review decision now exists for `PR #3`: APPROVED (review 6514958701), Review Record, Code Reviewer lens |

## Decisions and Status
Open change requests and the role that executes each. Every role reads this table to find the change request that names it.

```plantuml
@startuml
title Open change requests by executor role - what each role reads in the ledger

skinparam componentStyle rectangle

package "Implementer - three open" {
  component "Issue #16\nCI regression on iteration/E3: 12 PostgreSQL\nintegration cases fail - merge loop halted\nseverity:blocker priority:critical" as I16
  component "Issue #21\nintegration suite fails in its own harness:\nparallel classes TRUNCATE the shared database\nseverity:major priority:critical" as I21
  component "Issue #6\nwire the OIDC client CON-003 provides and\nexpose the entry points the Design Model names\nseverity:blocker priority:critical" as I6
}

package "Integrator - three open" {
  component "Issue #10\nPostgreSQL 18 service and CUBA_PORTAL_TEST_POSTGRES\nin the CI test job\nseverity:minor priority:high" as I10
  component "Issue #18\ncorrect the @endenduml delimiter of the first\ndiagram in the PR #17 body at the resubmission\nseverity:minor priority:high" as I18
  component "Issue #4\nstray path on main - the inert-path recording\nof Issue #12 is the condition it closes on\nseverity:minor priority:low" as I4
}

package "Configuration Manager - one open" {
  component "Issue #12\nrecord the inert path in docs/BRANCHING_STRATEGY.md\nsection 1 and section 5\nseverity:minor priority:low" as I12
}

package "Code Reviewer - one open" {
  component "Issue #15\nemit a terminal decision on PR #9 and PR #1\nseverity:minor priority:high" as I15
}

I21 --> I16 : the harness defect lands before\nthe residual failures are read
I12 --> I4 : the recording is the condition\nthat closes Issue #4
I18 --> I16 : the close resubmission waits\non Issue #16

note bottom
  Eight open change requests, one executor each.
  Issue #6 and Issue #4 crossed the Elaboration 1 close.
  No change request waits on the Software Architect:
  Issue #19 carried the one architectural impact and
  the Software Architect's decision is recorded in it.
end note
@enduml
```

| Issue | Artifact § section | Owner role | Change required |
|---|---|---|---|
| `Issue #16` | `src/CubaCorpPortal.Platform/Migrations/V001__baseline.sql` and the PostgreSQL integration cases of `tests/CubaCorpPortal.Tests/Integration/` | Implementer | Fix the schema script and the store test path so the 12 failing PostgreSQL 18 integration cases pass on a `feature/E3-*` branch cut from `iteration/E3`; the day-pair partial unique indexes, the press key, the featured index and the `TRUNCATE` of the four tables are the observed failure points |
| `Issue #21` | `tests/CubaCorpPortal.Tests/Integration/PostgresTestDatabase.cs`, the integration classes it serves and `tests/CubaCorpPortal.Tests/CubaCorpPortal.Tests.csproj` | Implementer | Serialize the integration classes against the one PostgreSQL 18 database — one xunit collection with `DisableParallelization = true`, or one collection fixture preparing the schema once and truncating between cases — so no case truncates another case's rows; re-run afterwards, and whatever still fails belongs to `Issue #16` |
| `Issue #6` | Implementation Model — the sources on `PR #1`; Software Architecture Document §Implementation View (OIDC client); Design Model §Boundary Classes and Navigation Map and §Interface Contracts (entry points) | Implementer | Wire the OIDC client CON-003 already provides, expose the entry points the Design Model names, have the clocking card generate and post the press key of R003, ship the tests `Implementation Model#F2` names — the rework that delivered this on `PR #14` is on `iteration/E3`; what remains is the measure it must serve |
| `Issue #10` | `.github/workflows/ci.yml` — the `test` job only | Integrator | Provision a PostgreSQL 18 service in the `test` job and export `CUBA_PORTAL_TEST_POSTGRES` so the integration cases execute instead of reporting Skipped — executed on `iteration/E3`, `CI run 52006121722`: 135 cases, 0 Skipped, 12 failed; the change closes when the red is cleared and the iteration-close pull request is merged |
| `Issue #18` | the body of `PR #17` — the closing delimiter of its first PlantUML block | Integrator | Correct `@endenduml` to `@enduml` at the close resubmission, once `Issue #16` clears `iteration/E3`; no other change to the body is asked for |
| `Issue #15` | `PR #9` and `PR #1` — the terminal review decision of each | Code Reviewer | Emit a terminal decision — APPROVED or CHANGES_REQUESTED — on `PR #9` and on `PR #1`, recorded against the review each stands on; where a pull request is superseded, say so in the decision |
| `Issue #12` | `docs/BRANCHING_STRATEGY.md` §1 (component diagram note plus one table row) and §5 | Configuration Manager | Record the path whose directory name begins with a space as an inert path, not a configuration item, and state that an inert path is a recorded fact of the repository, never a naming violation |
| `Issue #4` | `main` branch tree — the path whose directory name begins with a space | Integrator | Remove the stray path; where no removal path exists, the item closes on the inert-path recording `Issue #12` carries |

No change request is deferred or rejected. Nothing in this register is awaiting the Software Architect, and no approved change request is without an executor. Every open row above is the work of the role it names at the next implementing turn.

**The merge loop this ledger gates.** `PR #17` (`iteration/E3` → `main`) is the iteration-close pull request of Elaboration iteration 3 and it is held on `Issue #16`: no baseline is tagged while `iteration/E3` is red. `PR #14` merged into `iteration/E3` with review state APPROVED, so the productive code of this iteration is on the integration line. `PR #9` (`iteration/E2` → `main`) and `PR #1` (`feature/E1-R003-clocking-press` → `iteration/E1`) stand open carrying no terminal review decision — `Issue #15` names that for the Code Reviewer, and `Issue #13` closed `cr:complete` on the supersession that left them without the productive branch.

