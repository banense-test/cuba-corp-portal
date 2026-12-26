## Document Control
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Reviewer — technical lens, LCA milestone review, Elaboration iteration 1
- Artifacts inspected at this milestone: Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request (11 of 11)
- Findings recorded by this lens at this milestone: 12 — 0 Critical, 3 Major, 9 Minor
- Prior findings of this lens reconciled at this milestone: 9 — closed as Resolved 9, Deferred 0, Rejected 0, re-recorded 0

### Business Reviewer lens
<!-- review: Inception I1 -->

- Lens: Business Reviewer — business modeling lens, LCO milestone review
- Artifacts inspected at this milestone: none (the Work Order assigns this lens no inspection — Business Modeling INACTIVE)
- Business modeling sections reviewed: 0

### Management Reviewer lens
<!-- review: Inception I1 -->

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception)

- Lens: Management Reviewer — project management lens, LCO milestone review
- Artifacts inspected at this milestone: Vision, Risk List, Iteration Plan (3 of 3)
- Findings recorded by this lens at this milestone: 5 — 0 Critical, 0 Major, 5 Minor
- Prior findings of this lens reconciled at this milestone: none; no finding of this lens predates this review
- Stakeholder confirmation: CONFIRMED
- Stakeholder sanction: GRANTED
- Stakeholder acceptance: "Yes" — scope and objectives accepted. "Yes" — sanction to advance past the Lifecycle Objectives milestone granted, put with the verdict Conditional Go and the 0 Critical / 2 Major findings open at this milestone. "We can fix and close currently findings in elaboration."

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved

- Moderation round: 1 of at most 3
- Lens participation in this review: Reviewer EXECUTED; Business Reviewer EXECUTED — nothing to inspect; Management Reviewer EXECUTED
- Inspection coverage in this review: Reviewer 8 of 8 assigned artifacts; Management Reviewer 3 of 3 assigned artifacts; Business Reviewer 0 of 0 assigned artifacts
- Concerns raised in this round: 0
- Open findings at this milestone: 14 — 0 Critical, 2 Major, 12 Minor
- Milestone verdict: not achieved — two open Major findings hold the sanction

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Code Reviewer — implementation discipline lens, code review of the evolutionary architectural prototype
- PR queue this turn: branch `feature/E1-R003-clocking-press` carried `ready-for-review` and no pull request existed; the Code Reviewer opened PR #1 against `iteration/E1`
- PR disposed: 1 of 1 — PR #1, CHANGES REQUESTED (review 6513805625)
- Findings recorded by this lens on `Implementation Model`: 7 — 0 Critical, 4 Major, 3 Minor
- Prior findings of this lens reconciled: none — no prior finding carries `reviewerRole == CodeReviewer`
- Artifacts written by this lens: Review Record

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Review point: Lifecycle Milestone (LCA) — exit criteria. Whether the artifacts of Elaboration collectively satisfy the conditions for phase transition. Elaboration depth applies: both the Architecture Review and the Design Review are active, and the LCA review is the project's highest-stakes gate.

Each of the eleven artifacts was inspected against the list `get_inspection_checklist` returns for it, every point answered from the artifact, from the artifacts that declare the elements it cites, and from the SCM tools. No point of a list is left without a verdict.

| Input consulted | What it settled |
|---|---|
| Eleven artifacts registered for Elaboration (`list_artifacts`) | The universe of this review |
| `get_trace_chain(rootLevel=Business)` — 44 roots, 500 nodes, TRUNCATED | Traceability of every element declared by the Use-Case Model, the Software Architecture Document, the Design Model, the Risk List and the Test Case; no «NO TRACE», no «SUSPECT», no «UNKNOWN LABEL» |
| `read_artifact_findings(projectId)` and per artifact | The ledger: 9 prior findings of this lens, all open before this milestone; all 9 closed as Resolved |
| `model_get_upstream` CLS-001, CLS-006, CLS-012, CLS-018, CLS-035; `model_query_traces` CLS-006 | The one trace gap — a declared Realizes row with no edge: the boundary/controller layer of the Design Model |
| `scm_list_pull_requests(state=all)` | PR #1 (`feature/E1-R003-clocking-press` → `iteration/E1`), open; PR #3 (`chore/remove-stray-paths` → `main`), open |
| `scm_get_pull_request_review_state` PR #1, PR #3 | PR #1 CHANGES_REQUESTED (Code Reviewer lens, 4 Major, 3 Minor); PR #3 NONE |
| `scm_get_pull_request_diff` PR #3 | Two stray paths on `main`, no product code — repository maintenance under Issue #4 |
| `scm_get_build_status` on `main` and on `iteration/E1` | `main` green — run 51941776330, commit db667416066f23d71161a748e0a7b2cebdc4865b; `iteration/E1` has no CI run of its own |
| `scm_list_issues(state=all)` | Issues #6 (severity:blocker, priority:critical, cr:approved, assigned:implementer), #2 (severity:major, priority:high), #4 (severity:minor, priority:low), #5 (iteration-close) |
| `read_artifact` on all eleven artifacts and on the Review Record | The text every verdict rests on |
| Milestone Facts (Work Order) | Declared requirements nothing traces to: none. Trace links awaiting review: none. |

```plantuml
@startuml
title Compliance matrix - inspection list points by verdict, LCA technical lens, Elaboration iteration 1

hide empty members

object "Software Architecture Document" as SAD
object "Design Model" as DM
object "Use-Case Model" as UCM
object "Development Case" as DC
object "Supplementary Specification" as SSP
object "Vision" as VIS
object "Risk List" as RSK
object "Iteration Plan" as ITP
object "Test Evaluation Summary" as TES
object "Test Case" as TC
object "Change Request" as CRQ

SAD : points = 16
SAD : Pass = 15
SAD : Fail = 1  SAD-MECHANISMS -> F3
SAD : NotApplicable = 0

DM : points = 21
DM : Pass = 15
DM : Fail = 4
DM :   IARI-TRACE -> F1 (Major)
DM :   DSM-STATES -> F2
DM :   DSM-REALIZED -> F3
DM :   DSM-USED -> F4
DM : NotApplicable = 2  DSM-CAPSULES, DSM-CAPSULE-BEHAVIOUR

UCM : points = 29
UCM : Pass = 19
UCM : Fail = 1  IARI-COPY -> F1
UCM : NotApplicable = 9  the BIZ- points

DC : points = 13
DC : Pass = 12
DC : Fail = 1  IARI-COPY -> F1
DC : NotApplicable = 0

SSP : points = 10
SSP : Pass = 10
SSP : Fail = 0
SSP : NotApplicable = 0

VIS : points = 12
VIS : Pass = 12
VIS : Fail = 0
VIS : NotApplicable = 0

RSK : points = 11
RSK : Pass = 10
RSK : Fail = 0
RSK : NotApplicable = 1  RSK-RETIRED

ITP : points = 13
ITP : Pass = 10
ITP : Fail = 2
ITP :   IARI-COPY -> F5 (Major)
ITP :   ITP-RISKS -> F5
ITP : NotApplicable = 1  ITP-ACCEPTANCE

TES : points = 9
TES : Pass = 7
TES : Fail = 2
TES :   TES-DEFECTS -> F2
TES :   IARI-SCM -> F3
TES : NotApplicable = 0

TC : points = 14
TC : Pass = 14
TC : Fail = 0
TC : NotApplicable = 0

CRQ : points = 12
CRQ : Pass = 9
CRQ : Fail = 0
CRQ : NotApplicable = 3  CRQ-STAKEHOLDER, CRQ-VERIFIED, CRQ-RELEASE

note bottom
  TOTAL 160 points inspected across 11 artifacts
  Pass 133 - Fail 11 - NotApplicable 16
  Failing points: SAD SAD-MECHANISMS; Design Model IARI-TRACE, DSM-STATES,
  DSM-REALIZED, DSM-USED; Use-Case Model IARI-COPY; Development Case
  IARI-COPY; Iteration Plan IARI-COPY and ITP-RISKS;
  Test Evaluation Summary TES-DEFECTS and IARI-SCM.
  NotApplicable: 9 BIZ- points of the Use-Case Model (Business Modeling
  INACTIVE), 2 capsule points (real-time-system = false),
  RSK-RETIRED (no risk retired), ITP-ACCEPTANCE (no AC-NNN declared),
  CRQ-STAKEHOLDER / CRQ-VERIFIED / CRQ-RELEASE (none applies yet).
end note
@enduml
```

#### SCM state disposed at this milestone

```plantuml
@startuml
title SCM state and its disposition - LCA technical lens, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

object "PR #1\nfeature/E1-R003-clocking-press -> iteration/E1" as P1
object "PR #3\nchore/remove-stray-paths -> main" as P3
object "iteration-close PR\niteration/E1 -> main" as CLOSE
object "Issue #6\nseverity:blocker, priority:critical" as I6

P1 : state = OPEN, CHANGES_REQUESTED
P1 : owner = Code Reviewer lens (4 Major, 3 Minor)
P1 : DISPOSITION = in-flight, in scope, NOT flagged
P1 : base is iteration/E1 - the evolutionary mechanism

P3 : state = OPEN, review state NONE
P3 : two stray paths on main, no product code
P3 : DISPOSITION = left open; repository maintenance
P3 : scheduled to Elaboration 2 by Issue #4 CCB decision

CLOSE : state = DOES NOT EXIST (Issue #5)
CLOSE : repository refused: no commits between main and iteration/E1
CLOSE : DISPOSITION = Major finding Implementation Model#F1
CLOSE : criterion exit-criterion-unmet

I6 : raised by the Tester's Architecture Test Execution
I6 : the product serves no declared function
I6 : 0 of 5 architecture measures taken; 55 of 55 TC Blocked

P1 --> CLOSE : never merged, so iteration/E1 carries no commit
P3 --> I6 : unrelated
I6 --> CLOSE : blocks the architecture measures the phase binds

note bottom of P1
  scm_get_pull_request_review_state(1) = CHANGES_REQUESTED.
  The evolutionary architectural mechanism is legitimate Elaboration work:
  a PR based on iteration/E1 is IN-SCOPE and the CodeReviewer lens
  already holds it. Not flagged by this lens, and not merged.
end note

note bottom of CLOSE
  No iteration-close PR was opened for iteration/E1: iteration/E1 is
  identical to main, has no CI run of its own, no baseline is tagged.
  Recorded as a Major finding against the Implementation Model,
  criterion exit-criterion-unmet.
end note

note bottom of P3
  No scm-phase-discipline issue: no product code, no Construction-scope
  work, no bypass of the integration line. Left open to its scheduled
  stage; a comment recording the inspection is posted on the PR.
end note
@enduml
```

### Management Reviewer lens
<!-- review: Inception I1 -->

Review point: Lifecycle Milestone (LCO, end of Inception) — the question is exit criteria, not Elaboration completeness. The Project Approval Review and the Project Planning Review are held inside this LCO review: the sanction question put to the stakeholder once the review is satisfactory IS the project's approval, so neither is verified as a prior record and neither is a finding.

Three artifacts are inspected against the list `get_inspection_checklist` returns for each — Vision (12 points), Risk List (11), Iteration Plan (13): 36 points, each answered from the artifact, from the artifacts that declare the elements it cites, and from the registered trace graph.

| Input consulted | What it settled |
|---|---|
| Vision, Risk List, Iteration Plan (read in full) | The three artifacts of this lens at this milestone |
| Use-Case Model, Development Case (read in full) | The artifacts these three cite: UC-001 – UC-011, the volatility each owns, the tailoring and the six OPTIONAL trigger verdicts |
| Iteration Assessment | The Project Manager's record of the iteration, its variances and its adjustments |
| Software Architecture Document, Test Evaluation Summary (through the Reviewer lens findings) | The two Major findings recorded at this milestone that hold the sanction |
| `model_query_traces` R001 – R007 | The 23 trace edges the Risk List declares — every one registered, none NO TRACE, none SUSPECT |
| `read_artifact_findings(projectId)` | Prior findings of all lenses: none carries `reviewerRole == ManagementReviewer` — nothing of this lens to reconcile at this milestone |
| Development Case, "Disciplines and Intensity" and "Optional Artifact Triggers" | Project Management intensity per canonical matrix; no OPTIONAL trigger fired |
| Milestone Facts (Work Order) | Declared requirements nothing traces to: none. Trace links awaiting review: none. |

```plantuml
@startuml
title Management Reviewer lens - artifacts inspected at LCO, points by verdict

object "Vision" as VIS
object "Risk List" as RSK
object "Iteration Plan" as ITP

VIS : points = 12
VIS : Pass = 11
VIS : Fail = 1  IARI-COPY  -> Vision#F1
VIS : NotApplicable = 0

RSK : points = 11
RSK : Pass = 10
RSK : Fail = 1  RSK-SCALE  -> Risk List#F1
RSK : NotApplicable = 0

ITP : points = 13
ITP : Pass = 10
ITP : Fail = 3
ITP :   IARI-COPY -> Iteration Plan#F1
ITP :   ITP-RISKS -> Iteration Plan#F2
ITP :   ITP-UNITS -> Iteration Plan#F3
ITP : NotApplicable = 1  ITP-ACCEPTANCE (no AC-NNN declared)

note bottom
  TOTAL 36 points - Pass 31 - Fail 5 - NotApplicable 1
  Five failing points carry five findings, all of severity Minor.
  No point of any of the three lists is left without a verdict.
end note
@enduml
```

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

This block is the Review Coordinator's moderation of the LCO review event — not an inspection. The lenses inspected; the verdicts below are theirs. What this block records is whether each inspection holds.

```plantuml
@startuml
title LCO milestone review - Review Coordinator moderation, round 1 of at most 3

start
:lenses that executed this review
Reviewer - 8 of 8 artifacts inspected, 113 verdicts
Business Reviewer - nothing to inspect, Business Modeling INACTIVE
Management Reviewer - 3 of 3 artifacts inspected, 36 verdicts;

partition "Verification of the recorded inspections" {
  :read_artifact_inspections - every verdict on every point;
  :read_artifact_findings - the ledger of every registered artifact
and of the Implementation Model;
  :get_trace_chain rootLevel=Business - 48 roots, 143 nodes,
FR-001 .. FR-011 each refined by one UC, every UC realized,
R001 .. R007 registered, no NO TRACE, no SUSPECT, no UNKNOWN LABEL;
  :read every artifact against the verdicts recorded on it,
and against the artifacts that declare the elements it cites;
  :four questions asked of each verdict and each finding
VerdictsHold - the text defeats a Pass or NotApplicable
AgreesWithItsSources - contradicts a source it cites
CopiesMatchTheirOwner - a repeated value differs from its owner
FindingHolds - an open finding the artifact shows does not hold;
  if (any of the four holds?) then (yes)
    :raise_inspection_concern, with the quote and its place;
    :the lens answers - upheld with its finding, or dismissed;
  else (no)
    :the inspection holds - no concern;
  endif
}

partition "Round 1 outcome" {
  :concerns raised = 0 - every recorded inspection holds;
  :open Critical = 0 - no question escalates to the stakeholder;
  :open Major = 2 - the sanction stays withheld,
the Management Reviewer asks nothing while a Major finding stands;
}
stop
@enduml
```

```plantuml
@startuml
title LCO review - state of the moderation round and the gate it leaves

[*] --> InspectionsRecorded : Reviewer 8 of 8, Management Reviewer 3 of 3,\nBusiness Reviewer nothing to inspect (Business Modeling INACTIVE)

state "InspectionsRecorded" as IR
state "ModerationRound1" as MR1
state "ConcernRaised" as CR
state "LensAnswers" as LA
state "ReviewSatisfactory" as RS
state "ReviewUnsatisfactory - phase iterates" as RU
state "SanctionQuestion - Management Reviewer" as SQ
state "MilestoneSanctioned" as MS

IR --> MR1 : Review Coordinator reads every verdict\nagainst the artifact it was recorded on
MR1 --> CR : a verdict or an open finding\ndoes not hold
CR --> LA : the lens answers\nupheld with its finding - or dismissed
LA --> MR1 : answered concern re-read
MR1 --> RS : round 1 closes with 0 concerns raised;\n0 open Critical findings
MR1 --> RU : a concern still unanswered\nafter the second call
RS --> SQ : only when no Major finding is open
SQ --> MS : stakeholder confirms and sanctions\n(asked once, by the Management Reviewer)

note right of RS
  Round 1 of the moderation is SATISFACTORY:
  every recorded verdict holds against the artifact,
  and every one of the 14 findings holds against it.
  No concern was raised and none was answered.
end note

note bottom of SQ
  Two Major findings stand open at this milestone -
  Software Architecture Document#F1 and
  Test Evaluation Summary#F1 - so the sanction question
  is NOT put to the stakeholder in this round.
  The milestone is not achieved.
end note
@enduml
```

| Input consulted | What it settled |
|---|---|
| `read_artifact_inspections(projectId)` | Every verdict the Reviewer and the Management Reviewer recorded, point by point, with its evidence or its finding key — 149 verdicts across 11 artifact-lens pairs |
| `read_artifact_findings(projectId)` and per artifact | 14 findings, all with no resolution object: 0 Critical, 2 Major, 12 Minor |
| `list_artifacts` | 10 registered artifacts — the eight inspected, plus the Iteration Assessment and the Review Record itself |
| `get_inspection_checklist` for the four lists I read against (Software Architecture Document, Use-Case Model, Test Evaluation Summary, Iteration Plan) and for the Vision | The question each verdict answers — a Pass can only be checked against the question it answers |
| `read_artifact` on all eight inspected artifacts, the Iteration Assessment, and the Implementation Model's absence from the registry | The text every verdict rests on |
| `get_trace_chain(rootLevel=Business)` — 48 roots, 143 nodes | Confirmed the trace claim both lenses recorded: FR-001 – FR-011 each refined by one UC, every UC realized by a component, R001 – R007 registered, no NO TRACE, no SUSPECT edge, no UNKNOWN LABEL |
| The Work Order's lens participation and inspection coverage | Reviewer EXECUTED 8 of 8; Business Reviewer EXECUTED with nothing to inspect; Management Reviewer EXECUTED 3 of 3 |

**The round's finding.** Every verdict on every point was read against the artifact it was recorded on, and every finding was read against the artifact's own text. No verdict is defeated by the text it was recorded on, no finding is shown false by the artifact or by the trace graph, and no artifact contradicts a source it cites. Round 1 therefore raises **no concern** — the review is moderated **satisfactory**. It is not, however, sanctionable: the two Major findings the Reviewer lens recorded are open, and a milestone is not sanctioned while a Major finding stands.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Review point: the Elaboration architectural prototype is evolutionary production code, reviewed as a feature PR. The question is whether the mechanism this PR builds is the mechanism the Software Architecture Document and the Design Model name, whether the programming guidelines of `docs/CONTRIBUTING.md` hold, whether the delivery carries dual coverage, and whether the change traces to a declared use case.

| Input consulted | What it settled |
|---|---|
| `scm_list_branches_with_label(ready-for-review)` | One branch handed off: `feature/E1-R003-clocking-press` |
| `scm_list_pull_requests(state=all)` | No pull request existed — per RUP Ch.11 the Code Reviewer opens the PR against `iteration/E1` |
| `scm_create_pull_request` | PR #1 opened, base `iteration/E1`, head `feature/E1-R003-clocking-press`, body carries `Implements: UC-001` |
| `scm_get_pull_request_diff(1)` | 71 files, +4264 / −0 — the whole review subject |
| `scm_get_build_status(feature/E1-R003-clocking-press)` | CI green — run 51932306918, commit `bed695cc7f76c34df8d816396883e11e322b97ad` |
| `scm_get_repo_tree` on `main` and on the PR head | The build tree loaded once; the six-project folder layout the SAD fixes vs the two projects the branch carries |
| `docs/CONTRIBUTING.md` §4 and §5 | The rule every style and mechanism finding cites |
| `scm_get_file_content .github/workflows/ci.yml` | The Integrator's solution sync: `dotnet new sln -n CubaCorpPortal`, `dotnet sln add` per `*.csproj` — the fact the csproj comment cites as its reason |
| Software Architecture Document §Logical View, §Implementation View | The nine components, the ten interfaces, the nine-edge dependency graph, the project layout |
| Design Model §Interface Contracts, §Persistent Data Classes | INT-001 – INT-010 operations, preconditions and postconditions; TBL-001 – TBL-004, their constraints and indexes |
| Iteration Plan | Work item 10 — code review of the architectural mechanism; exit criterion E7 |
| `read_artifact_findings(projectId)` | No finding carries `reviewerRole == CodeReviewer` — nothing of this lens to reconcile |
| `read_artifact(Review Record)` | The lens-block layout this block follows |
| `scm_get_pull_request_review_state(1)` | NONE before the verdict — no other reviewer's blocker to restate |

[PLAN] PR #1 — modules of the SAD's Implementation View it touches: COMP-001 Portal Web Surface, COMP-002 Clocking Record, COMP-003 Clocking Report, COMP-004 News Publishing, COMP-005 Directory and Person Identity, COMP-006 Audit Trail, COMP-007 Access Guard, COMP-008 Portal Data Store, COMP-009 Corporate Clock. TOTAL: 9.
[EXIT] PR #1 inspected = 9 of 9.

```plantuml
@startuml
title Compliance matrix - code review checklist by criterion, PR #1, Code Reviewer lens

hide empty members
skinparam classAttributeIconSize 0

package "Checklist item - result" {

  class "Programming guidelines\nCONTRIBUTING 4" as K1 <<checklist>> {
    result = FAIL - Major (F1)
    evidence = project layout: 6 projects fixed, 2 built
    evidence = Npgsql referenced by two assemblies
    pass = net10.0 pin, Npgsql 11.0.0, LDAP 11.0.1, no ORM,
           explicit parameterised SQL, closed category list,
           UTC store / Madrid display, read-only AD fields
  }

  class "Dual coverage - black-box\nand white-box tests" as K2 <<checklist>> {
    result = FAIL - Major (F2)
    evidence = service layer: black-box + branch paths present
    evidence = store layer, entry points, CorporateClock.TodayInMadrid:
               no test; Session throws NotSupportedException
    evidence = R003 measured by Assert.Contains on SQL text only
  }

  class "SAD conformance\nLogical View + Implementation View" as K3 <<checklist>> {
    result = FAIL - Major (F1, F3, F4)
    evidence = mechanisms wired through the named interfaces - pass
    evidence = compile-time boundary lost; web surface and OIDC
               handler not the ones the model names
  }

  class "Design Model conformance\ninterface contracts + persistent classes" as K4 <<checklist>> {
    result = FAIL - Major (F3); Minor (F5, F7)
    evidence = schema matches TBL-001..TBL-004 and every index - pass
    evidence = INT-004 edit precondition not enforced
    evidence = INT-009 operation set differs
  }

  class "Traceability trailer\nUC-NNN in PR body or commits" as K5 <<checklist>> {
    result = PASS
    evidence = PR #1 body carries "Implements: UC-001"
    evidence = branch named per BRANCHING_STRATEGY
  }

  class "Build-tree coverage\nchanged files under the tree CI builds" as K6 <<checklist>> {
    result = PASS
    evidence = 71 changed files, all under src/ and tests/
    evidence = CI run 51932306918 green on bed695cc
  }

  class "Mechanism discipline\nCONTRIBUTING 4 mechanism entry points" as K7 <<checklist>> {
    result = PASS
    evidence = every store access through IPortalStore
    evidence = every clocking write through IClockDay
    evidence = every audited write through IAuditedWrite.append
               inside the caller's transaction
    evidence = no controller holds a rule of its own
  }

  class "Declared invariants\nCON-001, 006, 010, 012, 013, 016, R003" as K8 <<checklist>> {
    result = PASS
    evidence = ux_clocking_press, two day-pair partial indexes,
               ux_news_featured, ck_worker_category in V001
    evidence = no delete path on news, no update/delete on a
               clocking row
  }

  class "Identity and authorization\nCON-008, CON-011, CON-014" as K9 <<checklist>> {
    result = PASS on the code, Major (F4) on the missing handler
    evidence = identity from the session, never a request parameter
    evidence = no access decision reads the worker category
  }

  class "FR-005 export contract" as K10 <<checklist>> {
    result = PASS
    evidence = eight columns in order, Madrid month boundary,
               empty-not-zero, HoursWorked from recorded instants
  }

  class "LDAP boundary\nCON-002, R001, R006" as K11 <<checklist>> {
    result = PASS
    evidence = one projected, paged, server-side-filtered query,
               no cache, no write operation on the port
  }
}

note bottom
  11 checklist items: Pass 7, Fail 4 (F1, F2, F3, F4)
  Major findings 4 - Minor findings 3 - Critical 0
  Every failing item names the finding key that carries it.
end note
@enduml
```

**Entry criteria.** CI green and the tree loaded; the PR has a traceability trailer; the diff was read module by module against the SAD and the Design Model. No `[SCOPE_QUESTION]` arises: every element the diff adds traces to a declared requirement through UC-001, UC-003, UC-004, UC-010 or UC-011, and nothing in it addresses an undeclared functional area.

## Findings
### Reviewer lens
<!-- review: Inception I1 -->

Nine findings at this milestone: 0 Critical, 2 Major, 7 Minor, 0 Info. Each is recorded through `record_artifact_finding` under the key cited here; the remediation follows the recording, `record_artifact_inspection` carries the verdict per point.

```plantuml
@startuml
title Defect distribution - findings by severity x artifact, LCO technical lens

object "Software Architecture Document#F1" as M1
object "Test Evaluation Summary#F1" as M2
object "Vision#F1" as m1
object "Risk List#F1" as m2
object "Iteration Plan#F1" as m3
object "Iteration Plan#F2" as m4
object "Iteration Plan#F3" as m5
object "Iteration Plan#F4" as m6
object "Software Architecture Document#F2" as m7

package "Major - holds the LCO" {
  object "major" as MAJ
}

M1 : criterion = subsystem-partition
M1 : 4 domain subsystems rest on UCs
M1 : no use case marked Volatility High

M2 : criterion = unsourced-figure
M2 : 30-50 % test-effort share
M2 : no source, no ASSUMPTION marker

m1 : Vision - contained-defect
m1 : feature volatility Low vs UC-001 Medium

m2 : Risk List - contained-defect
m2 : cites DC 9.10, which does not exist

m3 : Iteration Plan - contained-defect
m3 : Test Evaluation Summary called unwritten

m4 : Iteration Plan - contained-defect
m4 : gantt says lasts 1 day, note says no duration

m5 : Iteration Plan - contained-defect
m5 : confrontation order not magnitude order

m6 : Iteration Plan - contained-defect
m6 : SAD called still to run, E2 withheld on it

m7 : SAD - contained-defect
m7 : solution name vs CI CubaCorpPortal.sln

MAJ --> M1
MAJ --> M2

note bottom
  Critical = 0 - Major = 2 - Minor = 7 - Info = 0
  Artifacts carrying a finding: Software Architecture Document 2,
  Iteration Plan 4, Vision 1, Risk List 1, Test Evaluation Summary 1
  Artifacts clean: Development Case, Use-Case Model,
  Supplementary Specification
  SCM: no open pull request, no branch under ready-for-review,
  no issue in the tracker, build on main green (run 51853637796)
end note
@enduml
```

```plantuml
@startuml
title Annotated findings - where in the model the two Major defects sit

skinparam componentStyle rectangle

package "Software Architecture Document - Logical View" {
  component "COMP-001 Portal Web Surface" as C1
  component "COMP-002 Clocking Record\nIClockDay" as C2
  component "COMP-003 Clocking Report\nIMonthReport" as C3
  component "COMP-004 News Publishing\nINewsFeed / INewsEditorial" as C4
  component "COMP-005 Directory and Person Identity\nIPersonLookup / ICategoryLink" as C5
  component "COMP-006 Audit Trail\nIAuditedWrite" as C6
  component "COMP-007 Access Guard\nISessionIdentity" as C7
  component "COMP-008 Portal Data Store\nIPortalStore" as C8
  component "COMP-009 Corporate Clock\nICorporateClock" as C9
}

package "Use-Case Model - Use-Case Survey, Volatility column" {
  usecase "UC-001 Medium" as U1
  usecase "UC-003 Medium" as U3
  usecase "UC-010 Medium" as U10
  usecase "UC-002, UC-004 - UC-009, UC-011 Low" as ULOW
}

C1 --> C2
C1 --> C3
C1 --> C4
C1 --> C5
C2 --> C8
C3 --> C8
C4 --> C6
C5 --> C6
C6 --> C8
C2 --> C9

note top of C2
  SAD#F1 - SAD-PARTITION, Major.
  COMP-002, COMP-003, COMP-004, COMP-005 are drawn
  on 'areas of change', but no use case they must map
  to is marked Volatility High (right).
  Remediation: the System Analyst re-assesses UC-001,
  UC-003, UC-010 to High and the architect states the
  UC-NNN per subsystem, or the architect records the
  volatile decision each subsystem encapsulates.
end note

note bottom of U1
  The three UCs that carry R003 (UC-001), R004 (UC-003)
  and R001 + R006 (UC-010) are exactly the three the
  architecture partitions on - and the three marked Medium.
  UC-001, UC-003, UC-010 are also the three the Use-Case
  Model names architecturally significant.
end note

note right of C9
  SAD#F2 - contained-defect, Minor.
  Implementation View names CubaCorp.Portal.sln;
  .github/workflows/ci.yml regenerates it as
  CubaCorpPortal.sln on every run.
end note

note bottom of C8
  Test Evaluation Summary#F1 - unsourced-figure, Major.
  Test effort planned at the upper band of a 30-50 %
  share of project effort, attributed to 'the RUP
  guideline' with no citation and no ASSUMPTION marker.
  No phase has closed, so no measured actual exists.
end note
@enduml
```

#### Development Case

No finding. 13 of 13 points Pass. The artifact is a delta document: the 26-role roster, the 16 CORE artifacts, artifact ownership and the intensity matrix are inherited, not restated; Business Modeling is INACTIVE with `business-process-led = false` and its reason, Discovery recorded baseline-inactive; each of the six OPTIONAL artifacts carries NOT TRIGGERED against a project fact — the Architectural Proof-of-Concept is re-evaluated at the Elaboration open, where R001 is the candidate. No FIRED claim exists to audit. Tool references are given by path and owning role with no existence or state asserted.

#### Vision

**Vision#F1** — `contained-defect`, Minor. The feature "Clock in / clock out", realized by UC-001, is marked Volatility Low while the Use-Case Model carries UC-001 as Medium. Remediation: carry UC-001's volatility unchanged, or drop the Volatility column and cite UC-001 — the Use-Case Model owns the value.

All other 11 points Pass: every declared exclusion is under «Not in scope», all four STK-NNN and all sixteen CON-NNN are carried, FR-001 – FR-011 are each answered by a feature, and the actors match the Use-Case Model's "Actors" under the same four names.

#### Use-Case Model

No finding. 20 points Pass, 9 NotApplicable (the BIZ- family — Business Modeling INACTIVE). Eleven use cases trace 1:1 to FR-001 – FR-011; no cross-cutting mechanism is a use case (Keycloak, the audit trail and the offline retry are carried as constraints and as UC-001's alternative flow A1); the three architecturally significant use cases carry trigger, precondition, postcondition, alternatives and a diagram that agrees with their text.

#### Supplementary Specification

No finding. 10 points, 9 Pass, 1 NotApplicable (SSP-VERIFIABLE, an Elaboration-on point — the two NFR-002 thresholds are nonetheless stated with their unit of measure). All four NFR-NNN and all sixteen CON-NNN are carried; the FR-005 column contract is quoted verbatim; no threshold is invented and the two quantities with no declared figure say so.

#### Risk List

**Risk List#F1** — `contained-defect`, Minor. Risk Classification cites the risk scale to "the Development Case ... (DC §9.10)". The Development Case has no §9.10 and cites no risk scale. Remediation: cite the IARI risk scale directly (the baseline the Development Case inherits unchanged) and drop the anchor.

All other 10 points Pass: R001 – R007 are scored on the IARI scale with a magnitude that is the band of the exposure (R003 15 High, R005 10 and R001, R004, R006 at 9 Significant, R007 8 and R002 6 Moderate); every accepted Significant risk cites the Riskpolicy grant recorded for STK-003; no risk is claimed retired; every risk is bound to the architecture element that carries its cause and to the stage of Elaboration 1 that confronts it.

#### Iteration Plan

**Iteration Plan#F1** — `contained-defect`, Minor. Work item 6, the Test Manager's Resources row and exit criterion E8 state the Test Evaluation Summary is not written this iteration; the artifact is registered and carries the Evaluation Mission. Remediation: state it as produced by the Test Manager's Test Plan stage and reword E8 against the item that genuinely has nothing to record (Change Request — no issue in the tracker).

**Iteration Plan#F2** — `contained-defect`, Minor. The iteration-sequence gantt labels every bar "lasts 1 day" for all six iterations while its own note says no duration in days is claimed and the plan states an iteration ends when its exit criteria pass. No measured elapsed actual exists. Remediation: one ordinal tick per iteration, no day count in the bar label.

**Iteration Plan#F3** — `contained-defect`, Minor. The confrontation order for Elaboration 1 places R006 (9) and R004 (9) ahead of R005 (10) without stating the order follows the architectural stage rather than magnitude. Remediation: order by magnitude, or name the stage ordering in the plan and give one order across plan, Risk List and SAD.

**Iteration Plan#F4** — `contained-defect`, Minor. E2, E6 and the readiness row state the Software Architect's stage is still to run and withhold the viability assessment on that ground, while the Software Architecture Document is registered. Remediation: restate E2, E6 and the readiness row against what the artifacts now show.

The remaining 9 points Pass: the objectives are stated with the evidence that closes each, the milestone sequence and the eleven work items carry their owning roles, every work item is a stage the IARI process runs in Inception, no exit criterion names later-phase work, no figure of spend is quoted, no AC-NNN is invented (none is declared), the declared-criterion layer is kept apart from the exit criteria, and both required diagrams are present.

#### Software Architecture Document

**Software Architecture Document#F1** — `subsystem-partition`, **Major**. The Logical View decomposes into COMP-002, COMP-003, COMP-004 and COMP-005 on "areas of change", but no use case of the Use-Case Model carries «Volatility: High»: UC-001, UC-003 and UC-010 are Medium and the remaining eight Low. As recorded, the partition maps to no «Volatility: High» use case and states no UC-NNN per subsystem. Remediation: close it on one side and record it in both — the System Analyst re-assesses UC-001, UC-003 and UC-010 to Volatility High (the three areas the architecture is decomposed on, and the carriers of R003, R004, R001 and R006) and the Software Architect states the UC-NNN per subsystem; or the Architect states the volatile decision each subsystem encapsulates with the volatility of the use case it rests on. The Software Architecture Document and the Use-Case Model must name the same set.

**Software Architecture Document#F2** — `contained-defect`, Minor. Implementation View names the solution `CubaCorp.Portal.sln`; `.github/workflows/ci.yml` regenerates it as `CubaCorpPortal.sln`. Remediation: align the name with the manifest the CI produces, or cite the Integrator's path instead of repeating the name.

The other 13 points Pass, and the architecture's substance stands: every boundary the project designs is an interface with a named contract; the six ADRs each state context, alternatives and consequences; every invariant a race could break is a store constraint; the Risk-driven validation plan binds R003, R005, R001, R006 and R004 to an element, a mechanism and a closing stage; every element derives from a declared requirement or constraint; the Deployment View places all nine elements inside the corporate network with Keycloak and AD left undeployed and unconfigured.

#### Test Evaluation Summary

**Test Evaluation Summary#F1** — `unsourced-figure`, **Major**. "Test effort is planned at the upper band of the 30 – 50 % share of project effort the RUP guideline gives" carries no stakeholder source and no `[ASSUMPTION — requires validation]` marker, and attributes the figure to a guideline with no citation. No phase has closed, so no measured actual exists, and the project measures only tokens and elapsed time. Remediation: drop the percentage and state that test effort is not sized until a phase closes; or keep the figure with the marker and name the reference it comes from.

The other 8 points Pass: the Evaluation Mission is stated and judged criterion by criterion, every one of FR-001 – FR-011 and NFR-001 – NFR-004 carries a testability verdict with the evidence that closes it, the five confrontable risks are bound to a named test and to the element under test, what no test confronts is stated with the risk it leaves, and the repository facts it reports match the tools (no issue, CI green on `main`).

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

#### LCO exit criteria

```plantuml
@startuml
title LCO exit-criteria compliance table - Management Reviewer lens, Inception iteration 1

hide empty members
skinparam classAttributeIconSize 0

package "LCO exit criteria - the question the milestone asks" {

  class "LCO-1\nScope agreed and bounded" as L1 <<criterion>> {
    verdict = MET
    evidence = Use-Case Model UC-001..UC-011, 1:1 to FR-001..FR-011
    evidence = Vision «Not in scope» carries every declared exclusion
  }

  class "LCO-2\nRisks identified and classified" as L2 <<criterion>> {
    verdict = MET
    evidence = Risk List R001..R007 scored, magnitude = band of exposure
    evidence = strategy, mitigation, contingency per risk
    evidence = R001 accepted under the Riskpolicy grant of STK-003
  }

  class "LCO-3\nFeasibility - candidate architecture" as L3 <<criterion>> {
    verdict = MET on the documents
    evidence = SAD, nine COMP, six ADRs
    evidence = answers CON-002, CON-003, CON-005, CON-016, NFR-002, NFR-004
  }

  class "LCO-4\nProcess recorded" as L4 <<criterion>> {
    verdict = MET
    evidence = Development Case - tailoring, six triggers not fired, version policy
  }

  class "LCO-5\nIteration closed with its own record" as L5 <<criterion>> {
    verdict = MET
    evidence = Iteration Assessment written before this review reads it
  }

  class "LCO-6\nHealth on four axes" as L6 <<criterion>> {
    verdict = MET - three green, one amber
    evidence = scope green, schedule green, cost green on the one legal currency
    evidence = quality amber: two Major findings of the Reviewer lens open
  }

  class "Sanction gate" as GATE <<gate>> {
    verdict = HELD
    holds = Software Architecture Document#F1 Major
    holds = Test Evaluation Summary#F1 Major
    critical = none recorded in this phase
    minor = five recorded by this lens, holding no milestone
  }
}

L1 --> GATE
L2 --> GATE
L3 --> GATE
L4 --> GATE
L5 --> GATE
L6 --> GATE

note bottom of GATE
  Held, not failed. The candidate architecture exists and carries the
  decisions the constraints force; the Reviewer lens's Major finding
  questions the subsystem partition against the Use-Case Model, and a
  second Major questions an unsourced figure. The sanction question is
  put to the stakeholder once the review is moderated and those Major
  findings are closed by the lens that raised them.
end note
@enduml
```

```plantuml
@startuml
title Project health state machine - Cuba Corp Portal at the LCO gate

[*] --> Healthy : Inception 1 artifacts registered

state "Healthy" as H
state "At-Risk" as A
state "Sanctioned - LCO passed" as S
state "No-Go - Inception iterates" as N

H --> A : a Major finding recorded at the milestone\nSoftware Architecture Document#F1\nTest Evaluation Summary#F1
A --> S : Major findings closed by the lens that raised them,\nreview moderated satisfactory,\nstakeholder confirms and sanctions
A --> N : a Critical finding recorded,\nor an exit criterion unmet

S --> [*] : Elaboration opens
N --> [*] : the phase iterates
@enduml
```

| Axis | Verdict | Evidence |
|---|---|---|
| Scope | Green | 11 declared FRs realised 1:1 by UC-001 – UC-011; every declared exclusion carried under «Not in scope»; nothing in the model outside the declared scope; no `[DERIVED]` and no `[SCOPE_QUESTION]` outstanding |
| Schedule | Green at the gate | One Inception iteration, six planned across the four phases; no date is projected and no duration is claimed by measurement; the roadmap's day labels are Iteration Plan#F3 |
| Cost | Green on the one legal currency | No token budget is declared and none is quoted; no forecast exists before the first phase closes (Iteration Plan ITP-SPEND, Pass); the human gate is bounded as R007 at 14 days of queue time, never added to agent time |
| Quality | Amber | Two Major findings of the Reviewer lens open at this milestone: Software Architecture Document#F1 (partition against no Volatility High use case), Test Evaluation Summary#F1 (unsourced test-effort share). Five Minor findings recorded by this lens |

Scope, schedule and cost are green on the evidence; quality is amber and it is the axis that holds this milestone. A project green on three axes and amber on one is not a green project — the amber axis is named here and it is the one the sanction turns on.

#### Vision

**Vision#F1** — `contained-defect`, Minor. The Features table restates UC-001's volatility as Low against the Use-Case Model's Medium; the companion "Offline clocking retry" row is Medium. Remediation: carry UC-001's volatility unchanged, or drop the Volatility column and cite UC-001 — the Use-Case Model owns that value.

The other 11 points Pass: all four STK-NNN and all sixteen CON-NNN are carried, FR-001 – FR-011 are each answered by a feature, every declared exclusion is under «Not in scope», and the four actors match the Use-Case Model's "Actors" under the same names.

#### Risk List

**Risk List#F1** — `contained-defect`, Minor. Risk Classification anchors its scale to "the IARI risk scale the Development Case cites (DC §9.10)"; the Development Case has no §9.10 and cites no risk scale. The List's own probability, impact and magnitude tables match the baseline scale and define none of their own. Remediation: cite the IARI risk scale directly and drop the anchor.

Risk retirement verified against the IARI scale — every magnitude is the band of its exposure:

```plantuml
@startuml
title Risk status at LCO - Management Reviewer lens: magnitude, strategy, stage that confronts it

hide empty members

package "High - exposure 15-25" {
  class "R003 - exposure 15\nAvoid" as R003 <<risk>> {
    trend = no measure taken in Inception
    confronted = Elaboration 1, Designer, Design Model
    grant = none required - avoid
    traces = UC-001, CON-006, COMP-002, COMP-008
  }
}

package "Significant - exposure 9-12" {
  class "R005 - exposure 10\nAvoid" as R005 <<risk>> {
    trend = no measure taken in Inception
    confronted = Elaboration 1, Designer, Design Model
    traces = NFR-001, CON-010, COMP-006, COMP-008
  }
  class "R001 - exposure 9\nAccept, grant held" as R001 <<risk>> {
    trend = no measure taken in Inception
    confronted = Elaboration 1, Tester, Architecture Test Execution
    grant = Riskpolicy, STK-003
    traces = FR-006, UC-010, COMP-005
  }
  class "R004 - exposure 9\nAvoid" as R004 <<risk>> {
    trend = no measure taken in Inception
    confronted = Elaboration 1, Designer, Design Model
    traces = FR-005, UC-003, COMP-003, COMP-009
  }
  class "R006 - exposure 9\nAvoid" as R006 <<risk>> {
    trend = no measure taken in Inception
    confronted = Elaboration 1, Software Architect, Architecture Baseline
    traces = UC-010, NFR-002, COMP-005, COMP-001
  }
}

package "Moderate - exposure 5-8" {
  class "R007 - exposure 8\nAccept" as R007 <<risk>> {
    trend = queue time at this gate 0:00:00
    basis = human gate, ceiling 14 days then suspend
    traces = BG-001
  }
  class "R002 - exposure 6\nAccept" as R002 <<risk>> {
    trend = not measurable before the first release
    grant = Riskpolicy, STK-003
    traces = UC-001, BG-003, BG-001
  }
}

note bottom
  Verified against the IARI scale: R003 3x5=15 High; R005 2x5=10,
  R001, R004, R006 3x3=9 Significant; R007 2x4=8, R002 3x2=6 Moderate.
  None is claimed retired, and none is retired: Inception identifies and
  classifies. Every avoid names its phase, its role and what that stage
  produces; every accept carries a mitigation and a contingency; every
  risk names its owner; every declared trace edge is registered.
  R003 - the one High risk - is confronted first, which is correct in
  magnitude terms and is the order the Iteration Plan states.
end note
@enduml
```

All other 10 points Pass. R003 is the one High risk, avoided and confronted first; the grant R001 stands on is the Riskpolicy paragraph recorded for STK-003 and is cited, not re-asked; the two excluded classes (Keycloak/AD availability, and development-organization risks) carry the reason each does not apply.

#### Iteration Plan

**Iteration Plan#F1** — `contained-defect`, Minor. E2 calls the Software Architect's stage "still to run" and withholds the viability answer on that ground; E6 says "partly evidenced"; work item 6, the Test Manager Resources row and E8 call the Test Evaluation Summary unwritten. Both artifacts are registered. The stale E8 wording has already produced a "Not met" verdict in the Iteration Assessment although nothing is missing. Remediation: restate the status column, work item 6, the Resources row and E8 against what the artifacts now show; reword E8 to point at the item that genuinely has nothing to record — Change Request, none raised.

**Iteration Plan#F2** — `contained-defect`, Minor. The Elaboration 1 confrontation order places R006 (9) and R004 (9) ahead of R005 (10) without declaring that the order follows the architectural stage sequence rather than exposure, while the Risk List's scoring record orders by exposure. Remediation: give one order across plan, Risk List and Software Architecture Document, and state the rule it follows.

**Iteration Plan#F3** — `contained-defect`, Minor. The coarse-roadmap gantt labels all six bars "lasts 1 day" while its own note states no duration in days is claimed; no phase has closed, so no elapsed actual exists. Remediation: one ordinal tick per iteration and no day count in the label.

The remaining 10 points Pass: seven objectives with the evidence that closes each; the four-milestone sequence and eleven work items with their owning roles; every work item a stage the IARI process runs in Inception; no exit criterion naming later-phase work; UC-001 – UC-011 named with the area each belongs to; no AC-NNN declared and none invented; the iteration's own exit criteria kept apart from the declared-criterion layer; no spend figure and no token box; both required diagrams present.

The plan's own record of what the iteration would deliver is sound in shape; the defects are in its status column, its ordering rule and one diagram label, and none changes what the iteration did.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

The consolidated ledger of every finding open at this milestone, copied from `read_artifact_findings` — which lens recorded it, on which artifact, at which severity. No finding is added, closed, or re-worded here: a finding is closed only by the lens that recorded it, and this round closes none.

```plantuml
@startuml
title LCO review record - the eight inspected artifacts, their verdicts and the findings open on them

hide empty members
skinparam classAttributeIconSize 0

package "Reviewed - Reviewer lens: 8 of 8 artifacts inspected" {
  class "Development Case\n13 points - Pass 13 - Fail 0\nopen findings 0" as DC
  class "Use-Case Model\n29 points - Pass 20 - NA 9\nopen findings 0" as UCM
  class "Supplementary Specification\n10 points - Pass 9 - NA 1\nopen findings 0" as SSP
  class "Vision\n12 points - Pass 11 - Fail 1\nopen findings 1 Minor (two lenses)" as VIS
  class "Risk List\n11 points - Pass 10 - Fail 1\nopen findings 1 Minor (two lenses)" as RSK
  class "Iteration Plan\n13 points - Pass 10 - Fail 3\nopen findings 4 Minor (two lenses)" as ITP
  class "Software Architecture Document\n16 points - Pass 13 - Fail 2 - NA 1\nopen findings 1 Major + 1 Minor" as SAD
  class "Test Evaluation Summary\n9 points - Pass 8 - Fail 1\nopen findings 1 Major" as TES
}

package "Management Reviewer lens: 3 of 3 artifacts inspected" {
  class "Vision - 12 points, 1 Fail" as M_VIS
  class "Risk List - 11 points, 1 Fail" as M_RSK
  class "Iteration Plan - 13 points, 3 Fail, 1 NA" as M_ITP
}

note bottom of SAD
  Software Architecture Document#F1 - Major, criterion subsystem-partition.
  The four domain subsystems rest on an area of change, but no use case
  carries Volatility High (UC-001, UC-003, UC-010 Medium; the rest Low).
  Open - holds the LCO sanction.
end note

note bottom of TES
  Test Evaluation Summary#F1 - Major, criterion unsourced-figure.
  A 30-50 % test-effort share attributed to a guideline with no citation
  and no marker; no phase closed, so no measured actual exists.
  Open - holds the LCO sanction.
end note

note bottom of UCM
  Business Reviewer lens: nothing to inspect -
  Business Modeling INACTIVE (business-process-led = false).
  Recorded as INACTIVE, not as a verdict.
end note

VIS --> M_VIS : inspected by both lenses
RSK --> M_RSK : inspected by both lenses
ITP --> M_ITP : inspected by both lenses

note bottom of ITP
  Four Minor findings of the Reviewer lens and three of the
  Management Reviewer lens: the two lenses found the same three
  defects in the plan (status column, confrontation order,
  duration label). Minor holds no milestone.
end note
@enduml
```

#### Open Critical findings — CONFIRMED

None. No lens recorded a Critical finding at this review, and `read_artifact_findings` returns none.

#### Open Major findings — CONFIRMED

| Artifact | findingKey | Lens | Criterion | Finding (verbatim) |
|---|---|---|---|---|
| Software Architecture Document | F1 | Reviewer | `subsystem-partition` | The subsystem partition rests on a volatility the Use-Case Model does not record. The four domain subsystems — COMP-002 Clocking Record, COMP-003 Clocking Report, COMP-004 News Publishing, COMP-005 Directory and Person Identity — are drawn on the areas of change the ADR names, but no use case of the Use-Case Model is marked «Volatility: High»: the three the Use-Case View and the ADRs turn on (UC-001, UC-003, UC-010) are Medium and the rest Low. As recorded, the partition cannot be checked against the model it is required to map to, and the three UCs that carry R003, R004, R001 and R006 are exactly the ones whose change exposure the architecture treats as the reason to partition. |
| Test Evaluation Summary | F1 | Reviewer | `unsourced-figure` | A quantitative claim is stated with no stakeholder source and no [ASSUMPTION] marker: test effort is planned at the upper band of a 30–50 % share of project effort, attributed to "the RUP guideline" with no citation. No figure of this kind exists in the declared scope, no phase has closed so no measured actual exists, and the project measures only tokens and elapsed time. The following sentence disclaiming the band as a planning constraint does not supply the source or the marker. |

Both hold on the artifact text: `read_artifact_findings` returns them with `"resolution": null`, the Use-Case Model's Use-Case Survey carries no use case at Volatility High, and the Test Evaluation Summary states the percentage with no citation and no marker. Neither is contradicted by any artifact, and neither is withdrawn by its lens.

#### Open Minor findings

| Artifact | findingKey | Lens | Finding (verbatim) |
|---|---|---|---|
| Vision | F1 | Reviewer | The Features table repeats a volatility the Use-Case Model owns and gives it a different value: the feature "Clock in / clock out", realized by UC-001, is marked Volatility Low, while UC-001 carries Volatility Medium in the Use-Case Survey. The companion row "Offline clocking retry" is Medium, so the two artifacts rank the same area of change in two different ways. |
| Vision | F1 | Management Reviewer | The Features table restates a value the Use-Case Model owns and gives it a different one: the feature "Clock in / clock out", realized by UC-001, carries Volatility Low, while UC-001 is Medium in the Use-Case Survey. The companion row "Offline clocking retry" is Medium, so the plan of record ranks the same area of change two ways. |
| Risk List | F1 | Reviewer | Risk Classification cites the risk scale to a place that does not hold: "the IARI risk scale the Development Case cites (DC §9.10)". The Development Case has no §9.10 and cites no risk scale. The probability, impact and magnitude tables reproduced in this List match the IARI baseline and are correct in themselves — the pointer is what fails. |
| Risk List | F1 | Management Reviewer | Risk Classification anchors its scale to a place that does not hold: "the IARI risk scale the Development Case cites (DC §9.10)". The Development Case has no §9.10 and cites no risk scale. The probability, impact and magnitude tables in this List match the IARI baseline scale and define no scale of their own, so only the pointer fails — but it fails where a reader would go to verify the scale. |
| Iteration Plan | F1 | Reviewer | The plan states a status of another artifact that the registry contradicts: work item 6, the Resources row for the Test Manager and exit criterion E8 all say the Test Evaluation Summary is not written this iteration because nothing is to record, while the Test Evaluation Summary is registered at this LCO milestone and carries the Evaluation Mission, a testability verdict per declared requirement and the risk-to-test binding. |
| Iteration Plan | F2 | Reviewer | The iteration-sequence diagram gives every iteration a duration in days ("[Inception 1] lasts 1 day", and the same for the other five), while the note of that diagram says no duration in days is claimed and the plan elsewhere states that an iteration ends when its exit criteria pass. No measurement supports a one-day duration: no phase has closed, so the plan holds no elapsed-time actual. |
| Iteration Plan | F3 | Reviewer | The confrontation order the plan gives for Elaboration 1 is not magnitude order: after R003 (exposure 15) the plan lists R006 (9) and R004 (9) before R005 (10), and R001 (9) last. The same stage-driven order is used in the Risk List's scoring record and in the Software Architecture Document's Use-Case View without any of the three saying the order follows the architectural stage sequence rather than increasing magnitude. |
| Iteration Plan | F4 | Reviewer | The exit-criterion statuses and the readiness assessment state a status the registry contradicts: E2 reports the Software Architect's stage as still to run and the viability question as withheld on that ground, while the Software Architecture Document is registered and carries the candidate architecture, the ADRs answering R003, R004, R005 and R006 and the Implementation View. The plan states a superseded state of the iteration at the milestone that reads it. |
| Iteration Plan | F1 | Management Reviewer | The plan states a status of the iteration that the artifacts contradict at the moment the milestone reads it. E2 declares the Software Architect's stage still to run and the viability question withheld on that ground; E6 calls the tool references partly evidenced; work item 6, the Test Manager's Resources row and exit criterion E8 declare the Test Evaluation Summary unwritten. The Software Architecture Document and the Test Evaluation Summary are both registered and carry the candidate architecture and the Evaluation Mission. A gate document read at the milestone states a superseded state of the iteration, and the stale wording of E8 has already produced a "Not met" verdict on it in the Iteration Assessment although nothing is missing. |
| Iteration Plan | F2 | Management Reviewer | The confrontation order the plan sets for Elaboration 1 is not magnitude order and is not declared to be anything else. After R003 (exposure 15) the row places R006 (9) and R004 (9) ahead of R005 (10), and R001 (9) last. The Iteration Assessment's adjustment A3 repeats the same order. The Risk List's own scoring record orders by exposure (R003 15, R005 10, then R001, R004, R006 at 9), so the plan of record and the risk record give two orders and neither says which rule it follows. |
| Iteration Plan | F3 | Management Reviewer | The iteration-sequence diagram claims a duration for every iteration — "lasts 1 day" on all six bars — while its own note states that no duration in days is claimed and the plan elsewhere states that an iteration ends when its exit criteria pass. No phase has closed, so no elapsed-time actual exists to support a duration; a reader of the roadmap takes a schedule claim from a diagram that disclaims one. |
| Software Architecture Document | F2 | Reviewer | Implementation View names the solution file "CubaCorp.Portal.sln", while the Integrator's CI regenerates the solution on every run as "CubaCorpPortal.sln". The manifest the architecture names is not the manifest the declared build produces. |

#### Artifacts with no finding

Development Case, Use-Case Model, Supplementary Specification — inspected by the Reviewer lens, no finding recorded on any of the three. Fourteen inspection lists carry no finding at all.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Seven findings at this milestone, all recorded on `Implementation Model` through `record_artifact_finding`: 0 Critical, 4 Major, 3 Minor. The four Major findings are the reason the disposition is `request_changes`.

```plantuml
@startuml
title Defect distribution - Code Reviewer lens, PR #1 (feature/E1-R003-clocking-press -> iteration/E1)

hide empty members
skinparam classAttributeIconSize 0

object "Implementation Model#F1" as F1
object "Implementation Model#F2" as F2
object "Implementation Model#F3" as F3
object "Implementation Model#F4" as F4
object "Implementation Model#F5" as F5
object "Implementation Model#F6" as F6
object "Implementation Model#F7" as F7

package "Major - 4, holds PR #1" {
  object "major" as MAJ
}
package "Minor - 3" {
  object "minor" as MIN
}

F1 : criterion = design-divergence
F1 : module = COMP-001, COMP-002..006, COMP-008
F1 : six-project layout not built; 2 projects,
F1 : Compile Include folds Platform into the host
F1 : and Npgsql referenced by two assemblies

F2 : criterion = untested-delivery
F2 : module = COMP-008, COMP-001, COMP-009
F2 : no test of any store class; Session throws;
F2 : R003 and R005 measured by SQL substring
F2 : FixedClock tested, CorporateClock not

F3 : criterion = design-divergence
F3 : module = COMP-001
F3 : CLS-012..CLS-017 not built; 7 minimal-API
F3 : routes; no route to CorrectAsync,
F3 : OwnMonthAsync or INewsEditorial

F4 : criterion = design-divergence
F4 : module = COMP-007
F4 : no AddOpenIdConnect, no UseAuthentication;
F4 : every route throws No authenticated session

F5 : criterion = contained-defect
F5 : module = COMP-004
F5 : EditAsync edits an Unpublished item

F6 : criterion = contained-defect
F6 : module = COMP-001
F6 : NEWS category filter silent, DIRECTORY 400

F7 : criterion = contained-defect
F7 : module = COMP-008
F7 : INT-009 commit()/rollback() not offered

MAJ --> F1
MAJ --> F2
MAJ --> F3
MAJ --> F4
MIN --> F5
MIN --> F6
MIN --> F7

note bottom
  Critical 0 - Major 4 - Minor 3 - Info 0
  Build: CI green, run 51932306918, commit bed695cc
  Build-tree coverage: all 71 changed files under src/ and tests/
  Traceability trailer: Implements: UC-001 - present
  Verdict: REQUEST CHANGES (review 6513805625)
end note
@enduml
```

```plantuml
@startuml
title Annotated findings - the nine SAD modules PR #1 touches, and where the four Major defects sit

skinparam componentStyle rectangle

package "src/ as the PR builds it (two projects)" {
  component "CubaCorpPortal/\nCOMP-001 Portal Web Surface\nProgram.cs, 7 minimal-API routes" as W
  component "CubaCorpPortal.Platform/\nCOMP-002..006 + COMP-007,008,009\nnamespaces only" as P
}

package "COMP-007 Access Guard" {
  component "ISessionIdentity\nSessionIdentityProvider\nISessionIdentity.cs" as G
}
package "COMP-008 Portal Data Store" {
  component "PortalDataStore\nClockingDayStore, NewsStore\nAuditStore, CategoryLinkRepository" as S
}
package "COMP-009 Corporate Clock" {
  component "CorporateClock\nICorporateClock" as C
}
package "External" {
  component "Keycloak OIDC\n(already deployed)" as KC
  component "Active Directory\nLDAP read-only" as AD
}

W --> P : Program.cs calls the interfaces
G --> KC : NO HANDLER
S ..> P : Compile Include folds\nPlatform into the host
P --> AD : LDAP read

note top of W
  F3 - design-divergence, Major.
  Design Model declares CLS-001..011 and
  CLS-012..CLS-017; the PR adds 7 minimal-API
  routes and no controller. No route reaches
  CorrectAsync (FR-009), OwnMonthAsync (FR-004)
  or any INewsEditorial operation (FR-001,
  FR-003, FR-010, FR-011).
end note

note right of G
  F4 - design-divergence, Major.
  No AddOpenIdConnect, no UseAuthentication,
  package referenced by no project.
  current() throws on the first call of
  every route - the product serves nothing.
end note

note left of P
  F1 - design-divergence, Major.
  SAD Implementation View fixes 6 projects;
  the PR builds 2. Both csproj carry
  Compile Include of Platform sources and
  both reference Npgsql + LDAP client.
  The compile-time interface boundary is gone.
end note

note bottom of S
  F2 - untested-delivery, Major.
  No test constructs any store class;
  PassThroughPortalStore.Session throws
  NotSupportedException. R003 asserted by
  Assert.Contains on the SQL text.
  F7 - contained-defect, Minor: INT-009
  commit()/rollback() not offered.
end note

note bottom of C
  F2 (part): CorporateClockTests exercises
  FixedClock.TodayInMadrid, not the
  CorporateClock.TodayInMadrid the product calls.
end note

note bottom of KC
  CON-003: Keycloak already deployed and
  federated to AD; the OIDC client is
  registered and the credentials are with
  the development team. Nothing gates F4.
end note
@enduml
```

#### PR #1 — feature/E1-R003-clocking-press → iteration/E1

**Disposition: CHANGES REQUESTED** (review 6513805625). Modules inspected: 9 of 9. CI green on `bed695cc7f76c34df8d816396883e11e322b97ad` (run 51932306918); the build-tree check passes — all 71 changed files land under `src/` and `tests/`; the PR body carries `Implements: UC-001`.

**Implementation Model#F1** — `design-divergence`, **Major**. The six-project layout the SAD §Implementation View and `docs/CONTRIBUTING.md` §4 fix is not the layout this PR builds. Only `src/CubaCorpPortal/` and `src/CubaCorpPortal.Platform/` exist under `src/`; the COMP-002, COMP-003, COMP-004, COMP-005 and COMP-006 sources are folded into `CubaCorpPortal.Platform` as namespaces. `src/CubaCorpPortal/CubaCorpPortal.csproj` and `tests/CubaCorpPortal.Tests/CubaCorpPortal.Tests.csproj` both compile `..\CubaCorpPortal.Platform\**\*.cs` by `Compile Include`, so the same types are compiled into two assemblies, and both reference Npgsql 11.0.0 and System.DirectoryServices.Protocols 11.0.1 — against §4's "Npgsql is referenced only by `CubaCorpPortal.Platform`, so no subsystem opens its own connection". The compile-time interface boundary the Implementation View names is not enforced. The csproj comment records the CI solution sync as the reason, but neither the SAD §Implementation View nor §4 was updated in this PR chain and no `[DEFERRED]` marker was raised.
*Remediation:* create the six projects and reference them with `ProjectReference`. If the CI solution sync genuinely refuses it, that is a Change Request on `.github/workflows/ci.yml` with the SAD §Implementation View and §4 updated in the same PR chain; a workaround hidden in `<Compile Include>` is not the remedy. Otherwise raise the `[DEFERRED — …]` marker.

**Implementation Model#F2** — `untested-delivery`, **Major**. The persistence layer and the web entry points ship with no test of their own. No test constructs `ClockingDayStore`, `PortalDataStore`, `NewsStore`, `AuditStore` or `CategoryLinkRepository`; `PassThroughPortalStore.Session` throws `NotSupportedException("the tests do not reach SQL.")`. R003 is verified only by `Assert.Contains("ux_clocking_press", Schema)` on the SQL text and by in-memory fakes that re-implement the semantics, so the `ON CONFLICT (ad_user_id, work_date, press_id) WHERE press_id IS NOT NULL DO NOTHING` path of `ClockingDayStore.AppendAsync` and `PortalDataStore.RequireTransaction`'s refusal of a write outside a transaction (R005) are untested. `RecordingAuditedWrite.Fail` and `PassThroughPortalStore.TransactionsOpened` are declared and never asserted, so the rollback claim in `ClockingService.CorrectAsync`'s comment has no test behind it. The seven endpoints of `Program.cs` are unexercised, including `if (!actor.IsHr) return Results.Forbid();`, which is the whole of the two-level model of CON-011. `CorporateClockTests.Today_is_the_Madrid_calendar_date_of_the_instant` exercises `FixedClock.TodayInMadrid`, not the `CorporateClock.TodayInMadrid` the product calls.
*Remediation:* ship the integration tests `docs/CONTRIBUTING.md` §4 "Tests" requires against PostgreSQL 18 — a replayed press yields one row (R003), an audit row that cannot be written rolls the subject write back (R005) — plus entry-point tests for the HR guard and the unauthenticated refusal, and a test of `CorporateClock.TodayInMadrid`. If the Tester's Architecture Test Execution is the stage that takes these measures, raise `[DEFERRED — …]` naming the Test Case that takes each.

**Implementation Model#F3** — `design-divergence`, **Major**. The web surface built is not the one the Design Model names, and three areas have no entry point at all. The Design Model declares boundary classes CLS-001–CLS-011 and controllers CLS-012 … CLS-017 in COMP-001; the PR adds seven minimal-API JSON routes in `Program.cs` and implements neither. No route reaches `IClockDay.CorrectAsync` (FR-009, UC-004), `IClockDay.OwnMonthAsync` (FR-004, UC-002) or any operation of `INewsEditorial` (FR-001, FR-003, FR-010, FR-011 — UC-006 to UC-009), so four of the eight audited actions of NFR-001 cannot be produced by the running product, and the tests that certify them certify code no product path calls. Nothing in this PR chain updates the Design Model or records a `[DEFERRED]` marker.
*Remediation:* expose the entry points, or state in the Design Model that a later branch carries them and raise `[DEFERRED — …]`. If minimal-API routes replace CLS-012–CLS-017, record that in Design Model §Interface Contracts in the same PR chain.

**Implementation Model#F4** — `design-divergence`, **Major**. The Access Guard has no OIDC handler behind it, so the product cannot serve a single request. CON-003 makes the portal an OpenID Connect client of the existing Keycloak and the SAD §Implementation View fixes `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.16; `Program.cs` registers no authentication — no `AddAuthentication`, no `AddOpenIdConnect`, no `UseAuthentication` — and no project references the package. `HttpContext.User` is therefore never populated, `SessionIdentityProvider.current()` throws `InvalidOperationException("No authenticated session …")` on the first call of every route, and the COMP-007 → Keycloak edge of the Logical View is an interface with no handler.
*Remediation:* wire the OIDC client the Implementation View names — authority, client id, scopes, and the claims `SessionClaimsOptions` reads (CON-003, CON-008). CON-003 records the client is already registered and its credentials are with the development team, so nothing gates this.

**Implementation Model#F5** — `contained-defect`, **Minor**. `NewsEditorialService.EditAsync` does not enforce the precondition INT-004 states for edit — "the item is published". It reads with `INewsStore.ReadAsync` (which returns an Unpublished item) and writes the draft over it, where `SetFeaturedAsync` guards the same state explicitly. *Remediation:* read with `ReadPublishedAsync`, or reject as `SetFeaturedAsync` does, and add a test for that path.

**Implementation Model#F6** — `contained-defect`, **Minor**. `GET /api/news?category=…` silently drops a value outside the four declared categories and returns the whole feed, while `GET /api/directory?category=…` answers 400 citing CON-001. *Remediation:* answer 400 for an unrecognised news category so the two filters agree.

**Implementation Model#F7** — `contained-defect`, **Minor**. The implemented INT-009 `IPortalStore` does not carry the operation set the Design Model §Interface Contracts lists: the contract gives `inTransaction(work)`, `commit()`, `rollback()`; the code gives `InTransactionAsync<T>(work, ct)` plus a `Session` property the contract does not mention. *Remediation:* bring the two into one statement in the same PR chain — update the INT-009 row or implement the contract as written.

**What passed, module by module.** Every mechanism goes through the interface the SAD names: `IPortalStore` for store access, `IClockDay` for clocking writes, `IAuditedWrite.append` for every audited write inside the caller's transaction; no controller holds a rule of its own; no identity is read from a request parameter and no access decision reads the worker category (CON-014). The baseline schema holds CON-001, CON-006, CON-010, CON-012, CON-013, CON-016 and R003 as constraints and indexes, with no delete path on a news item and no update or delete on a clocking row. `ICorporateClock` owns every UTC and Europe/Madrid conversion. The LDAP adapter is read-only, stateless, one projected and paged query per search (CON-002). The FR-005 export emits the eight columns in order, the Europe/Madrid month boundary, empty-not-zero for a missing clock-out, `HoursWorked` from the recorded instants, and `Corrected = Y` where HR touched the day. Dual coverage is present for the service layer, black-box and branch paths both; the gap F2 records is the store, the surface and one clock method.

## Resolutions and Actions
### Reviewer lens
<!-- review: Inception I1 -->

`read_artifact_findings(projectId)` returned no entry: this lens raises no prior finding on any artifact — this is the first milestone review of the cycle. Nothing to close, nothing to re-record under a `findingKey`; the nine findings above are all new and all open.

| Finding | Severity | Owner to act | Order |
|---|---|---|---|
| Software Architecture Document#F1 | Major | Software Architect, with the System Analyst on the volatility rating | Before any role builds on the Logical View partition |
| Test Evaluation Summary#F1 | Major | Test Manager | Before the milestone is sanctioned |
| Iteration Plan#F1, #F2, #F3, #F4 | Minor | Project Manager | In the owner's next turn, after the two Major findings |
| Software Architecture Document#F2 | Minor | Software Architect | In the owner's next turn |
| Vision#F1 | Minor | System Analyst | In the owner's next turn |
| Risk List#F1 | Minor | Project Manager | In the owner's next turn |

The two Major findings are held open at this milestone: the Software Architecture Document's partition cannot be checked against the Use-Case Model it is required to map to, and the test effort carries a quantitative claim with no source. No Critical finding is open, so no question is escalated to the stakeholder by this lens.

SCM state at this milestone: no open pull request, no branch carrying `ready-for-review`, no issue in the tracker, build of this project green on `main`. No pull request was disposed because none was open — the S1B state has nothing to approve, request changes on, or defer.

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

`read_artifact_findings(projectId)` returns no finding carrying `reviewerRole == ManagementReviewer`: this is the first milestone review of the cycle, so this lens closes no prior finding and re-records none under a `findingKey`. The five findings above are new and all open. No finding of the Reviewer or Business Reviewer lens is touched — each is closed only by the lens that raised it.

```plantuml
@startuml
title Defect distribution - Management Reviewer lens findings at LCO, by severity x artifact

object "Vision#F1" as V1
object "Risk List#F1" as R1
object "Iteration Plan#F1" as I1
object "Iteration Plan#F2" as I2
object "Iteration Plan#F3" as I3

package "Major - none recorded by this lens" {
  object "none" as MAJ
}

package "Critical - none recorded by this lens" {
  object "none" as CRIT
}

V1 : contained-defect, Minor
V1 : feature volatility Low vs UC-001 Medium
V1 : IARI-COPY

R1 : contained-defect, Minor
R1 : scale cited to DC 9.10, which does not exist
R1 : RSK-SCALE

I1 : contained-defect, Minor
I1 : E2/E6/E8 and work item 6 state a superseded
I1 : iteration state; TES called unwritten
I1 : IARI-COPY

I2 : contained-defect, Minor
I2 : confrontation order not exposure order
I2 : ITP-RISKS

I3 : contained-defect, Minor
I3 : gantt says 'lasts 1 day' against its own note
I3 : ITP-UNITS

note bottom
  Critical 0 - Major 0 - Minor 5 - Info 0 (this lens)
  Artifacts inspected 3 of 3, points 36, Pass 31, Fail 5, NotApplicable 1
  Findings open at the sanction are the Reviewer lens's two Major
  findings: Software Architecture Document#F1, Test Evaluation Summary#F1
end note
@enduml
```

| Finding | Level | Owner to act | Order |
|---|---|---|---|
| Iteration Plan#F1 | Minor | Project Manager | In the owner's next turn, after the phase's Critical and Major findings |
| Iteration Plan#F2 | Minor | Project Manager | Same turn |
| Iteration Plan#F3 | Minor | Project Manager | Same turn |
| Vision#F1 | Minor | System Analyst | In the owner's next turn |
| Risk List#F1 | Minor | Project Manager | In the owner's next turn |

The two Major findings of the Reviewer lens were named verbatim inside the sanction question put to STK-003, and the stakeholder sanctioned advancing past the Lifecycle Objectives milestone with both open, directing that they be fixed and closed in Elaboration. Neither is waived, closed or re-worded here.

| Open finding carried into Elaboration | Owner | What closes it |
|---|---|---|
| Software Architecture Document#F1 — the subsystem partition rests on a volatility the Use-Case Model does not carry | Software Architect, with the System Analyst on the volatility rating | The finding closed by the Reviewer lens, or the System Analyst re-assessing UC-001, UC-003 and UC-010 to Volatility High and the architect naming the UC-NNN per subsystem |
| Test Evaluation Summary#F1 — a test-effort figure with no stakeholder source and no marker | Test Manager | The figure dropped, or marked `[ASSUMPTION — requires validation]` with the reference it comes from, and the finding closed by the Reviewer lens |

The five Minor findings of this lens hold no milestone: each stays inside its artifact, no other role builds on the wrong part and no exit criterion depends on it. They are fixed by their owner in its next turn after the Critical and Major findings.

What the Project Manager must settle in Elaboration 1's plan, from this review: the risk confrontation order declared by the rule it follows (Iteration Plan#F2) — the order the Iteration Assessment's adjustment A3 repeats is the same one — and the plan's status column restated so the next milestone does not read a plan-time snapshot as the state of the iteration (Iteration Plan#F1).

The Riskpolicy grant stands and is not re-asked: R001, R002 and R007 are accepted under the paragraph recorded for STK-003, and R003, the one High risk, is avoided so no grant is required of it. Treatment cuts and defers no declared scope, which is the condition that paragraph sets.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

Round 1 of the moderation closed with no concern raised and none to answer. This is the project's first review event, so there is no earlier round of mine to follow up on and no prior concern of mine that a lens answered or dismissed.

| Escalation item | This round |
|---|---|
| Concerns raised on a lens's inspection | 0 — every recorded verdict holds against the artifact it was recorded on |
| Concerns answered by a lens | 0 — none was raised |
| Concerns still unanswered after the second call | 0 |
| Open Critical findings escalated to the stakeholder | 0 — none recorded in this phase |
| Findings overdue against a deadline | 0 — no finding has a deadline yet; this round assigns none and sets none |
| Non-compliance with review procedure | None — the Reviewer inspected 8 of 8 assigned artifacts, the Management Reviewer 3 of 3, and each recorded a verdict on every point of every list |

Finding closure at this round: **none** — `read_artifact_findings` returns no resolution object on any of the 14 findings, and a finding is closed only by the lens that recorded it. This round added no finding to any artifact and re-worded none.

What the process does next, in the order the milestone prescribes:

1. The two Major findings of the Reviewer lens — Software Architecture Document#F1 and Test Evaluation Summary#F1 — are reworked by the owner named in the lens's block, and closed by the Reviewer lens in a later moderation round. A Major finding of a milestone review is not sanctioned while it stands.
2. The Minor findings are the owners' work in their next turn, after the Critical and Major findings: two lenses recorded the same defect on the Vision and on the Risk List, and the Management Reviewer's F1 on the Iteration Plan subsumes the status-column defects the Reviewer lens recorded as F1 and F4.
3. The Management Reviewer puts the sanction question to the stakeholder, once, only when no Major finding remains open.
4. If the two Major findings are not closed in this cycle, the phase iterates on this review's record; no question is put to the stakeholder.

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

`read_artifact_findings(projectId)` returns no finding with `reviewerRole == CodeReviewer`: this is the lens's first code review of the cycle, so it closes no prior finding and re-records none under a `findingKey`. The seven findings above are new and all open. Findings of the `Reviewer` and `ManagementReviewer` lenses are not touched — each is closed only by the lens that recorded it.

| Finding | Severity | Owner to act | Order |
|---|---|---|---|
| Implementation Model#F4 | Major | Implementer | First — with no OIDC handler the product serves no request, so nothing else can be exercised |
| Implementation Model#F1 | Major | Implementer, with the Integrator on the CI path | Second — the project layout is the container the remaining rework lands in |
| Implementation Model#F3 | Major | Implementer, with the Designer on the Design Model | Third — the entry points the Design Model names |
| Implementation Model#F2 | Major | Implementer | Fourth — the store, surface and clock tests the fixed layout and surface make placeable |
| Implementation Model#F5 | Minor | Implementer | In the owner's next turn, after the four Major findings |
| Implementation Model#F6 | Minor | Implementer | In the owner's next turn, after the four Major findings |
| Implementation Model#F7 | Minor | Implementer, with the Designer on the Design Model | In the owner's next turn, after the four Major findings |

The four Major findings are held open against PR #1 and the PR carries no approval. Under `docs/CONTRIBUTING.md` §5 a review that finds a defect records a finding against the artifact it concerns, and the artifact's owner reworks it in its next turn.

What the Code Reviewer verifies when the branch is handed off again:

| Finding | What re-opens the gate |
|---|---|
| Implementation Model#F1 | Six projects under `src/` per SAD §Implementation View, `ProjectReference` between them, Npgsql and the LDAP client referenced by `CubaCorpPortal.Platform` alone — or a Change Request on `.github/workflows/ci.yml` with the SAD and §4 updated in the same chain — or a `[DEFERRED — …]` marker |
| Implementation Model#F2 | A test against PostgreSQL 18 for the replayed press (R003) and the audited write's rollback (R005), entry-point tests for the HR guard and the unauthenticated refusal, and a test of `CorporateClock.TodayInMadrid` — or a `[DEFERRED — …]` marker naming the Test Case |
| Implementation Model#F3 | Routes to `CorrectAsync`, `OwnMonthAsync` and `INewsEditorial`, or the Design Model recording the deferral, or the Design Model matching the minimal-API surface |
| Implementation Model#F5 | `EditAsync` refusing or excluding an Unpublished item |
| Implementation Model#F6 | One answer for an unparseable category across both endpoints |
| Implementation Model#F7 | The INT-009 row and the code in one statement |

The mechanism discipline the PR already satisfies is not re-litigated at the next hand-off: the interface seams, the store-held invariants, the immutable clocking row, the absence of a news delete path, the clock as the one owner of UTC and Europe/Madrid, and the read-only LDAP boundary all passed and stay passed.

## Disposition
### Reviewer lens
<!-- review: Inception I1 -->

**Approved with Changes.** No Critical finding; two Major findings open (Software Architecture Document#F1, Test Evaluation Summary#F1) and seven Minor.

| Question the LCO asks of the technical lens | Verdict |
|---|---|
| Is the scope agreed and bounded on the model? | Yes — eleven declared requirements realised 1:1 by eleven use cases, no element outside the declared scope, every declared exclusion carried into the Vision; the Development Case tailors without redefining the baseline. |
| Is the project viable on this candidate architecture? | Yes in substance — the six ADRs answer CON-002, CON-003, CON-005, CON-016, NFR-002 and NFR-004, put every race-sensitive invariant in the store, and bind R003 first. Not yet evidenced as required: the subsystem partition rests on a volatility the Use-Case Model does not carry (SAD#F1). |
| Are the initial risks identified and classified? | Yes — seven risks scored on the IARI scale, each with a strategy, a mitigation and a contingency, the one High risk avoided and confronted first; only the scale citation is wrong (Risk List#F1). |
| Is the process that governs the work recorded? | Yes — the Development Case is a thin plug-in over the baseline; the repository documents it references exist and its CI claims match the pipeline. |
| Is the test mission viable? | Yes — every declared requirement carries a testability verdict and every confrontable risk a named test; the test-effort figure is unsourced and must go (TES#F1). |
| Is the LCO milestone achieved? | Not by this lens — two Major findings are open and hold the sanction. |

Findings closed by this lens at this milestone: 0. Findings recorded: 9. Inspections recorded: 8 of 8 artifacts.

### Business Reviewer lens
<!-- review: Inception I1 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4**

DC §4 classification recorded by the Process Engineer: the project is not business-process-led. Stated rationale: the declared scope carries 11 functional requirements realising three discrete employee self-service areas — clock in/out with HR correction and monthly CSV export, HR news publication consumed read-only, and an employee directory read from Active Directory. No business process is modelled, automated end to end or optimized, and no business rule beyond the declared CON-001 and CON-011 constraints drives the design, so Business Modeling is inactive and the BusinessProcessAnalyst takes no stage.

Conclusion: BPA + BR are correctly INACTIVE for this engagement. No findings, no recommendations. Downstream reviewers (MR, RC) may treat the BM discipline as out-of-scope for the LCO milestone.

```plantuml
@startuml
title Business Modeling disposition - LCO milestone, Business Reviewer lens

object "DC 4 classification" as DC4
object "Declared scope" as SCOPE
object "Use-Case Model" as UCM
object "Business Modeling lens" as BRL

DC4 : isBusinessProcessLed = false
DC4 : isRealTimeSystem = false
DC4 : recorded by the Process Engineer

SCOPE : FR-001 .. FR-011 in three declared areas
SCOPE : no end-to-end business process chain
SCOPE : no business process modelled or optimised

UCM : business sections = 0
UCM : 11 system use cases, UC-001 .. UC-011
UCM : no business actor, business worker,
UCM : business entity or business use case
UCM : no Glossary produced (trigger not fired)

BRL : Verdict BR-OK-INACTIVE
BRL : findings = 0
BRL : inspections at this milestone = 0
BRL : BusinessProcessAnalyst takes no stage
BRL : downstream MR and RC may treat BM as out of scope

DC4 --> BRL : governs
SCOPE --> BRL : confirms
UCM --> BRL : confirms
@enduml
```

### Management Reviewer lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Conditional Go — the LCO milestone is sanctioned by the stakeholder.** The Review Coordinator closed moderation round 1 satisfactory with no concern raised and no Critical finding open; the single sanction questionnaire was then put to STK-003 and answered Yes to both propositions. The project proceeds to Elaboration with two Major findings still open, both directed by the stakeholder to be fixed and closed in Elaboration.

Stakeholder confirmation: CONFIRMED
Stakeholder sanction: GRANTED

**Stakeholder acceptance:** "Yes" — the project scope and objectives are accepted. "Yes" — advancement past the Lifecycle Objectives milestone is sanctioned, the question having carried the verdict Conditional Go and the open defects of this milestone (0 Critical, 2 Major) verbatim. "We can fix and close currently findings in elaboration."

```plantuml
@startuml
title LCO sanction - the single questionnaire the Management Reviewer puts to the stakeholder

actor "STK-003\nproject sponsor" as STK
participant "Management Reviewer" as MR
participant "Review Coordinator" as RC
database "Milestone gate" as GATE

RC -> MR : moderation round 1 satisfactory, 0 concerns\nno Critical finding open
MR -> MR : verdict prepared - Conditional Go\n0 Critical, 2 Major findings open at the LCO
MR -> STK : question 1 - do you accept the project scope and objectives
MR -> STK : question 2 - do you sanction advancing past the Lifecycle Objectives milestone\nverdict Conditional Go, 0 Critical, 2 Major open
MR -> STK : question 3 - anything the team must know
STK --> MR : 1 - Yes
STK --> MR : 2 - Yes
STK --> MR : 3 - we can fix and close currently findings in elaboration
MR -> MR : Stakeholder confirmation: CONFIRMED\nStakeholder sanction: GRANTED
MR -> GATE : record_milestone_auto_iterate(requiresIteration = false)
note over MR
  Questions 1 and 2 are yes_no and both are required.
  No item of the questionnaire carried a recommendation:
  a pre-filled sanction would not be a sanction.
  The two Major findings were put inside question 2 verbatim,
  with their artifact, level and criterion.
end note
@enduml
```

```plantuml
@startuml
title LCO verdict after the stakeholder answer - what is sanctioned and what stays open

hide empty members
skinparam classAttributeIconSize 0

package "Stakeholder answer - LCO sanction, STK-003" {
  class "Scope and objectives" as A1 <<answer>> {
    answer = Yes
    records = Stakeholder confirmation: CONFIRMED
  }
  class "Sanction to advance past LCO" as A2 <<answer>> {
    answer = Yes
    stated_with = verdict Conditional Go, 0 Critical, 2 Major
    records = Stakeholder sanction: GRANTED
  }
  class "Instruction" as A3 <<answer>> {
    answer = findings fixed and closed in Elaboration
    verbatim = We can fix and close currently findings in elaboration.
  }
}

package "Open at the LCO - carried into Elaboration, not waived" {
  class "Software Architecture Document#F1" as M1 <<Major>> {
    criterion = subsystem-partition
    lens = Reviewer
    status = open, resolution null
    action = fixed and closed in Elaboration
  }
  class "Test Evaluation Summary#F1" as M2 <<Major>> {
    criterion = unsourced-figure
    lens = Reviewer
    status = open, resolution null
    action = fixed and closed in Elaboration
  }
  class "Minor findings - 12" as MIN <<Minor>> {
    lens = Reviewer and Management Reviewer
    artifacts = Vision, Risk List, Iteration Plan, SAD
    action = fixed by their owners in their next turn
  }
}

A1 --> A2 : both answered Yes in one questionnaire
A2 --> A3 : instruction taken as given, no condition added
A2 --> M1 : sanction granted with the finding stated in the question
A2 --> M2
A2 --> MIN

note bottom of M1
  The sanction was asked and granted with both Major findings
  named verbatim inside the question: the stakeholder knew
  what it left open and directed that it be fixed and closed
  in Elaboration. No finding is closed by this record —
  closure is the lens's act and neither lens has closed one.
end note
@enduml
```

| Question the LCO milestone asks | Answer | Basis |
|---|---|---|
| Does this project warrant proceeding into Elaboration? | Yes — sanctioned by STK-003 | Eleven declared requirements realised 1:1 by eleven use cases, seven risks classified and treated, a candidate architecture answering every declared constraint, and a process that tailors the baseline without redefining it |
| Is scope agreed and bounded? | Yes — accepted by STK-003 | UC-001 – UC-011 realised 1:1 to FR-001 – FR-011; every declared exclusion under «Not in scope»; nothing outside the declared scope; no `[DERIVED]` and no `[SCOPE_QUESTION]` outstanding |
| Are the initial risks identified and classified? | Yes | R001 – R007 scored on the IARI scale, magnitude = the band of the exposure, a strategy each with mitigation and contingency; R003 (15, High) put first; the accepted ones stand on the Riskpolicy grant recorded for STK-003 |
| Is the plan feasible and acceptable? | Feasible, and acceptable on the stakeholder's answer | No spend figure, no date, no token box, no human unit; the human gate bounded as R007 at 14 days of queue time; the plan's defects are Minor and inside the artifact |
| Is the project healthy on scope, schedule, cost and quality? | Green, green, green, amber | Scope, schedule and cost green on the evidence; quality amber — the two Major findings open at this milestone |
| Is the process recorded and does the tailoring hold? | Yes | Development Case inherits the 26-role roster, the 16 CORE artifacts, ownership and the canonical intensity matrix; six OPTIONAL triggers recorded not fired; Project Management at High in Inception per matrix |
| Is anything blocking the move to Elaboration? | No — the stakeholder sanctioned with the two Major findings open | Software Architecture Document#F1 and Test Evaluation Summary#F1 are reworked and closed by the Reviewer lens that raised them in Elaboration |

**Findings closed by this lens at this milestone: 0. Findings recorded: 5, all Minor. Inspections recorded: 3 of 3 artifacts, 36 points.**

| Open finding at the sanction | Level | Owner to act | Where it closes |
|---|---|---|---|
| Software Architecture Document#F1 | Major | Software Architect, with the System Analyst on the volatility rating | Elaboration — fixed and closed by the Reviewer lens |
| Test Evaluation Summary#F1 | Major | Test Manager | Elaboration — fixed and closed by the Reviewer lens |
| Iteration Plan#F1, #F2, #F3 | Minor | Project Manager | Owner's next turn |
| Vision#F1 | Minor | System Analyst | Owner's next turn |
| Risk List#F1 | Minor | Project Manager | Owner's next turn |

The stakeholder's instruction governs how the open findings are handled: they are fixed and closed in Elaboration. No finding is closed, waived or withdrawn by this record — closure remains the act of the lens that recorded it.

The milestone verdict on iteration is recorded as no further iteration of Inception required, the stakeholder having confirmed what this milestone reviews and sanctioned advancing to Elaboration.

### Review Coordinator lens
<!-- review: Inception I1 -->

<!-- review: Inception I1 -->

**Moderation round 1 of at most 3: SATISFACTORY. Milestone: NOT ACHIEVED — the sanction is withheld.**

| Question the moderation asks | Answer | Basis |
|---|---|---|
| Did each lens that was assigned artifacts inspect them? | Yes | Reviewer 8 of 8 artifacts, 113 verdicts; Management Reviewer 3 of 3 artifacts, 36 verdicts; no point of any list left without a verdict |
| Did the lens with nothing to inspect record that, not a verdict? | Yes | Business Reviewer recorded Business Modeling INACTIVE (`business-process-led = false`, Development Case §4) with 0 inspections and 0 findings — a discipline that did not execute, never an approval |
| Does every recorded verdict hold against the artifact it was recorded on? | Yes | Every Pass and every NotApplicable was read against the artifact's own text; none is defeated by it. No VerdictsHold concern was warranted |
| Does any artifact contradict a source it cites? | No | The trace graph confirms what both lenses claimed: FR-001 – FR-011 each refined by one UC, UC-001 – UC-011 each realized by a component, R001 – R007 registered, no NO TRACE, no SUSPECT, no UNKNOWN LABEL |
| Does any repeated value differ from the one its owner gives? | Yes — and both lenses already recorded it | UC-001's volatility: the Use-Case Model says Medium, the Vision's Features table says Low — Vision#F1 under both lenses. No new concern: the defect is on the ledger |
| Does every open finding hold against what the artifact shows? | Yes | All 14 findings were checked against the artifact text and the trace graph. None is shown false |
| Must I raise a concern on any of it? | No | Round 1 raises 0 concerns. The lenses' findings are their output, and they hold |

**Round 1 of 3 is the last this review needs.** The review is moderated satisfactory and no lens must be called again. What remains is not a matter for moderation but for rework: the two open Major findings belong to the Reviewer lens that recorded them and the owners that must correct them.

**The milestone does not close here.** Two Major findings stand open — Software Architecture Document#F1 (criterion `subsystem-partition`: the four domain subsystems rest on an area of change while the Use-Case Model marks no use case Volatility High) and Test Evaluation Summary#F1 (criterion `unsourced-figure`: a 30–50 % test-effort share with no citation and no marker). No Critical finding is open, so nothing escalates to the stakeholder from this review; and the sanction question the Management Reviewer puts once is not put while a Major finding stands.

#### Review coverage and finding counts — this review event

This is the project's first review event: there is no prior review of any artifact, so no trend is computed and none is implied. The figures below are this event's own.

| Measure | This review |
|---|---|
| Review coverage — Reviewer lens | 8 of 8 assigned artifacts inspected; 113 inspection points, each with a verdict |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts inspected; 36 inspection points, each with a verdict |
| Review coverage — Business Reviewer lens | 0 assigned, 0 inspected — Business Modeling INACTIVE, nothing to inspect |
| Findings recorded at this milestone | 14 — 0 Critical, 2 Major, 12 Minor |
| Findings per inspected artifact | Software Architecture Document 2, Iteration Plan 7 (4 Reviewer, 3 Management Reviewer), Vision 2 (both lenses), Risk List 2 (both lenses), Test Evaluation Summary 1, Development Case / Use-Case Model / Supplementary Specification 0 |
| Findings closed at this milestone | 0 — no finding carries a resolution object; closure is the recording lens's act and no lens closed one |
| Findings re-recorded under a findingKey | 0 — no finding of any lens predates this review |
| Concerns raised by the moderation | 0 |
| Rework effort measured | Not measurable at this review: no finding has an owner's corrective work recorded against it yet, and this project measures effort in tokens and elapsed time only |

Coverage is the only effectiveness measure this first event can carry; defect density per KLOC and defect removal efficiency (defects found in review against defects found in test) have no denominator yet — no source line exists to count against and no test has executed, as the Test Evaluation Summary states. Both become reportable at the next milestone review, against this event as the baseline.

This block records the moderation of the review. It records no finding, and it does not assert the milestone verdict on iteration: that is the Management Reviewer's, after the stakeholder's single answer. **Nothing in this record marks the milestone, the iteration or the phase as achieved.**

### Code Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**CHANGES REQUESTED — PR #1.** One ready-for-review branch, one pull request opened and disposed; 4 Major and 3 Minor findings recorded against the Implementation Model.

| Question the code review asks | Verdict |
|---|---|
| Does the PR trace to a declared use case? | Yes — `Implements: UC-001` in the PR body; every element traces to FR-001, FR-003, FR-004, FR-005, FR-006, FR-009, FR-010 or FR-011 |
| Is the CI build green? | Yes — run 51932306918, commit `bed695cc7f76c34df8d816396883e11e322b97ad` |
| Do the changed files land inside the build tree? | Yes — 71 files, all under `src/` and `tests/` |
| Does the code follow `docs/CONTRIBUTING.md` §4? | No on the project layout (F1); yes on the version stack, the closed category list, UTC storage with Europe/Madrid display, the read-only AD fields and the sAMAccountName identifier |
| Is the delivery covered black-box and white-box? | No — the service layer is covered on both; the store, the surface and one clock method are not (F2) |
| Does the code match the SAD and the Design Model? | No — the compile-time boundary (F1), the web surface (F3) and the OIDC handler (F4) diverge, with no Design Model update and no `[DEFERRED]` marker in the PR chain |
| Are the declared invariants held by the store, not by a caller? | Yes — `ux_clocking_press`, the two day-pair partial indexes and `ux_news_featured` in `V001__baseline.sql`; no update or delete on a clocking row, no delete path on a news item |
| Is every audited write co-written in the caller's transaction? | Yes in the code — `IAuditedWrite.append` inside an open `IPortalStore` transaction on every audited path; not yet proven by a test (F2) |
| Is the PR approved? | No — four Major findings stand, so the verdict is `request_changes` |

| Disposition this turn | Count |
|---|---|
| PRs created by this lens | 1 — PR #1, base `iteration/E1` |
| PRs approved | 0 |
| PRs with changes requested | 1 |
| PRs left without a terminal decision | 0 |
| Findings recorded on `Implementation Model` | 7 — 0 Critical, 4 Major, 3 Minor |
| Prior findings of this lens closed | 0 |

PR #1 is terminal and the Integrator may not merge it: `scm_get_pull_request_review_state(1)` reads NONE before this verdict and CHANGES_REQUESTED after it. **Nothing in this block marks the iteration, the milestone or the phase as achieved.**
