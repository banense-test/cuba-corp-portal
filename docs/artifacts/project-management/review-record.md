## Document Control
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Reviewer — technical lens, LCA milestone review, Elaboration iteration 1
- Artifacts inspected at this milestone: Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request (11 of 11)
- Findings recorded by this lens at this milestone: 15 — 0 Critical, 3 Major, 12 Minor
- Prior findings of this lens reconciled at this milestone: 9 — closed as Resolved 9, Deferred 0, Rejected 0, re-recorded 0
- Moderation round 2: concern 3 (Test Evaluation Summary, `IARI-COPY`) upheld with `Test Evaluation Summary#F4`; that artifact's inspection recorded again

### Business Reviewer lens
<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Business Reviewer — business modeling lens, LCA milestone review, Elaboration iteration 1
- Disposition: BR-OK-INACTIVE — Business Modeling NOT APPLICABLE per DC §4 (`business-process-led = false`)
- Artifacts inspected at this milestone: none — the Work Order assigns this lens no inspection
- Findings recorded by this lens at this milestone: 0 — 0 Critical, 0 Major, 0 Minor
- Prior findings of this lens reconciled at this milestone: 0 — no finding of this lens exists before this review

### Management Reviewer lens
<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Management Reviewer — project management lens, LCA milestone review, Elaboration iteration 1
- Artifacts inspected at this milestone: Risk List, Iteration Plan, Iteration Assessment (3 of 3)
- Findings recorded by this lens at this milestone: 3 — 0 Critical, 1 Major, 2 Minor
- Prior findings of this lens reconciled at this milestone: 5 — closed as Resolved 5, Deferred 0, Rejected 0, re-recorded 0
- Verdict recommended: NO-GO — the LCA milestone is not sanctioned at Elaboration 1; Elaboration iterates
- Stakeholder sanction: not asked at this review — no Critical finding is open

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Moderation round: 3 of at most 3 — CLOSED; the review is moderated satisfactory
- Lens participation in this review: Technical/Reviewer EXECUTED; Business/BusinessReviewer EXECUTED — nothing to inspect (INACTIVE, did not evaluate this review, never a verdict); Management/ManagementReviewer EXECUTED
- Inspection coverage in this review: Reviewer inspected 11 of 11 of its assigned artifacts; Business Reviewer had nothing to inspect; Management Reviewer inspected 3 of 3 of its assigned artifacts
- Concerns raised by this moderation: 3 — 3 upheld, 0 dismissed, 0 left without an answer
- Findings open at this milestone: 25 records — 0 Critical, 8 Major, 17 Minor
- Milestone verdict: not achieved — the eight open Major findings hold the LCA sanction; no Critical finding is open, so nothing escalates to the stakeholder

### Code Reviewer lens
<!-- review: Elaboration I2 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Code Reviewer — implementation discipline lens, code review of the evolutionary architectural prototype, Elaboration iteration 2
- PR queue this turn: 2 open PRs — PR #1 (`feature/E1-R003-clocking-press` → `iteration/E1`, reworked) and PR #3 (`chore/remove-stray-paths` → `main`)
- PRs disposed: 2 of 2 — PR #1 CHANGES REQUESTED (review 6514958609); PR #3 APPROVED (review 6514958701)
- Findings recorded by this lens on `Implementation Model` this iteration: 4 — 0 Critical, 2 Major (#F2 persisting, #F8 new), 1 Minor (#F9), 1 Info (#F10)
- Prior findings of this lens reconciled this iteration: 7 — closed as Resolved 6, left open 1 (#F2, re-recorded under its own findingKey), Deferred 0, Rejected 0
- Artifacts written by this lens: Review Record

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I1 -->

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
| `read_artifact` on all eleven artifacts and on the Review Record, and on the Risk List again in the moderation round | The text every verdict rests on |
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
TES : Pass = 6
TES : Fail = 3
TES :   TES-DEFECTS -> F2
TES :   IARI-SCM -> F3
TES :   IARI-COPY -> F4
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
  Pass 132 - Fail 12 - NotApplicable 16
  Failing points: SAD SAD-MECHANISMS; Design Model IARI-TRACE, DSM-STATES,
  DSM-REALIZED, DSM-USED; Use-Case Model IARI-COPY; Development Case
  IARI-COPY; Iteration Plan IARI-COPY and ITP-RISKS;
  Test Evaluation Summary TES-DEFECTS, IARI-SCM and IARI-COPY.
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
<!-- review: Elaboration I1 -->

#### LCA review scope and criteria

The Management Reviewer lens reviews the Lifecycle Architecture milestone at the close of Elaboration iteration 1. It inspects three project management artifacts against their inspection lists — Risk List, Iteration Plan, Iteration Assessment — and judges the six LCA exit criteria against the artifacts that carry them.

```plantuml
@startuml
title LCA exit-criteria compliance table - Management Reviewer lens, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

package "LCA exit criteria - the question the milestone asks" {

  class "LCA-1\nArchitecture baselined" as L1 <<criterion>> {
    verdict = PARTIAL - on the documents only
    evidence = SAD: nine components, ten named interfaces, six ADRs, five views
    evidence = Design Model: 19 ACL, 39 CLS, INT-001..INT-010, TBL-001..TBL-004
    not met = E3 - no Architecture Baseline Gate verdict,
    not met = the iteration-close PR iteration/E1 -> main was refused (Issue #5)
  }

  class "LCA-2\nHigh-magnitude risks retired" as L2 <<criterion>> {
    verdict = FAIL
    evidence = R008 16 High, R003 15 High, R005 10, R001/R004/R006 9
    evidence = 0 of 5 architecture measures taken (Test Evaluation Summary)
    not met = a design mechanism named is not a risk retired
    not met = E8 fails: no recorded result per measure
  }

  class "LCA-3\nExecutable architecture in the SCM" as L3 <<criterion>> {
    verdict = FAIL
    evidence = PR #1 CHANGES_REQUESTED, 4 Major of the Code Reviewer lens
    evidence = Implementation Model#F1 layout, #F2 untested, #F3 no entry point, #F4 no OIDC handler
    not met = E7 - iteration/E1 identical to main, no CI run, no baseline tagged
  }

  class "LCA-4\nConstruction plan credible on measured actuals" as L4 <<criterion>> {
    verdict = PARTIAL
    evidence = plan carries the closed Inception actual in tokens and elapsed time
    evidence = forecast tagged [ASSUMPTION - requires validation], basis named
    not met = the next-iteration boundary omits R008 (Iteration Plan#F4)
  }

  class "LCA-5\nPrior milestone conditions closed" as L5 <<criterion>> {
    verdict = PARTIAL
    evidence = LCO 2 Major: SAD#F1, Test Evaluation Summary#F1
    not met = E9 - both corrected in content, neither closed by its lens
    not met = 5 Minor of this lens at LCO closed this round (Resolved)
  }

  class "LCA-6\nHealth on four axes" as L6 <<criterion>> {
    verdict = RED on two axes
    evidence = scope green, cost amber
    evidence = schedule red - R008: the phase needs an unplanned iteration
    evidence = quality red - 4 Major on Implementation Model, 0 of 5 measures
  }

  class "Sanction gate" as GATE <<gate>> {
    verdict = NO-GO at this review
    holds = Implementation Model#F1 - #F4 Major
    holds = Iteration Plan#F4 Major
    holds = Software Architecture Document#F1 Major (open)
    holds = Test Evaluation Summary#F1 Major (open)
    critical = none - nothing needs a stakeholder decision to unblock
  }
}

L1 --> GATE
L2 --> GATE
L3 --> GATE
L4 --> GATE
L5 --> GATE
L6 --> GATE

note bottom of GATE
  Recommendation: the LCA milestone is NOT sanctioned at Elaboration 1.
  Elaboration iterates (Elaboration 2). The architecture is baselined on
  the documents and the design holds; it is neither executable nor proven.
  R008 (P4 x I4 = 16, High) is the reason the phase needs a third iteration
  its roadmap did not plan, and its avoidance is the stated remedy.
  No Critical finding is open: no question is put to the stakeholder at
  this review.
end note
@enduml
```

| Artifact inspected | Inspection list | Verdict |
|---|---|---|
| Risk List | 11 points | 11 Pass, 0 Fail |
| Iteration Plan | 13 points | 11 Pass, 2 Fail (IARI-COPY, ITP-RISKS) |
| Iteration Assessment | 8 points | 7 Pass, 1 Fail (IARI-COPY) |

The review rests on the artifacts of the phase — Vision, Use-Case Model, Supplementary Specification, Software Architecture Document, Design Model, Test Case, Test Evaluation Summary, Development Case, Change Request — read as the evidence behind each criterion, and on the Risk List, the Iteration Plan and the Iteration Assessment as the artifacts this lens inspects.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Moderation round 3 of at most 3 of the LCA milestone review — the closing round. This block records the moderation of the lenses' inspections, not an inspection of its own: no finding is recorded, closed or re-worded here, no inspection is recorded here, and no question is put to the stakeholder here.

#### What this round verifies

| Question the moderation asks | How it was checked | Outcome |
|---|---|---|
| Does the artifact's own text defeat a Pass or a NotApplicable verdict? | Each executed lens's inspected artifacts read against every verdict recorded on them | None — the three defeats found in rounds 1 and 2 were answered upheld by the Reviewer lens and its three findings are in the ledger |
| Does the artifact contradict an artifact that declares an element it cites? | `model_get_upstream` on the elements the inspected artifacts cite | None — `CLS-001` and `CLS-012` return no link, confirming `Design Model#F1` |
| Does a value the artifact repeats differ from the one its owner gives? | Read against the declaring artifact | None new this round: the Risk List's Scoring record carries two High risks, R008 (16) and R003 (15), and the three artifacts that repeated the count as one now carry their findings |
| Does an open finding hold against what the artifact shows? | Every open finding read against the artifact it was recorded on | None questioned — all 25 hold |

#### Inputs consulted this round

| Input | What it settled |
|---|---|
| `read_artifact_inspections` | Every verdict of the three lenses on every point, and the three concerns with the lens's answers |
| `read_artifact_findings`, read per artifact for all 13 registered artifacts | The ledger: 25 open records — 0 Critical, 8 Major, 17 Minor — each with its criterion and no resolution object |
| `get_inspection_checklist` on the Test Evaluation Summary | The question `IARI-COPY` asks — the point concern 3 was answered on |
| `read_artifact` on the Test Evaluation Summary, the Iteration Plan, the Risk List, the Vision, the Iteration Assessment | The text the verdicts and the open findings rest on |
| `model_get_upstream(CLS-001)`, `model_get_upstream(CLS-012)` | No trace link returned — `Design Model#F1` holds |
| The Work Order's lens participation and inspection coverage | Reviewer EXECUTED, 11 of 11 assigned artifacts; Business Reviewer EXECUTED, nothing to inspect; Management Reviewer EXECUTED, 3 of 3 assigned artifacts |

#### Lens participation as this round records it

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 assigned artifacts inspected, every point answered |
| Business / BusinessReviewer | EXECUTED — nothing to inspect | 0 of 0; Business Modeling INACTIVE (`business-process-led = false`, Development Case) — INACTIVE, did not evaluate this review, never a verdict |
| Management / ManagementReviewer | EXECUTED | 3 of 3 assigned artifacts inspected, every point answered |

### Code Reviewer lens
<!-- review: Elaboration I2 -->

Lens: Code Reviewer — implementation discipline. Review type: pull-request code review at the second Elaboration hand-off of the evolutionary architectural prototype. Criteria: `docs/CONTRIBUTING.md` §4 conventions and §5 review checks; dual coverage (black-box and white-box); conformance to the Software Architecture Document §Implementation View and to the Design Model §Interface Contracts and §Boundary Classes and Navigation Map; the acceptance criteria of the risk the branch retires (R003, and R005 for the audited write); traceability to a declared use case; build-tree coverage; SCM evidence (CI status).

Entry criteria: the branch of PR #1 was re-handled for review with the four Major and three Minor findings of Elaboration iteration 1 reworked; the CI run for the handed-off commit completed; the Software Architecture Document, the Design Model §Interface Contracts and §Boundary Classes and Navigation Map, `docs/CONTRIBUTING.md` and `.github/workflows/ci.yml` were re-read before the diff was judged.

```plantuml
@startuml
title Compliance matrix - code review checklist, PR #1 second hand-off, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

package "Checklist rows - 12, answered" {
  class "CR-01 Traceability trailer" as R1 <<Pass>> {
    Implements: UC-001 in the PR body
  }
  class "CR-02 CI build green" as R2 <<Pass>> {
    run 51958848751, success,
    commit 25c7307c
  }
  class "CR-03 Build-tree coverage" as R3 <<Pass>> {
    105 changed files, all under src/
    and tests/; one solution manifest
    generated by ci.yml
  }
  class "CR-04 Version stack" as R4 <<Pass>> {
    net10.0, Npgsql 11.0.0, LDAP 11.0.1,
    OpenIdConnect 10.0.16
  }
  class "CR-05 Project layout" as R5 <<Deferred>> {
    six projects still not built; carries
    the [DEFERRED — Issue #2] marker —
    Implementation Model#F1 closed Resolved
  }
  class "CR-06 Mechanism entry points" as R6 <<Pass>> {
    every store access via IPortalStore,
    clocking writes via IClockDay,
    audited writes via IAuditedWrite
    in the caller transaction
  }
  class "CR-07 Web surface conformance" as R7 <<Fail>> {
    controllers and Pages exist;
    SCR-06 correction panel diverges
    — Implementation Model#F9
  }
  class "CR-08 Identity and authorization" as R8 <<Pass>> {
    OIDC handler wired, FallbackPolicy
    authenticated, controller re-checks
    the HR level; no identity from a
    request parameter
  }
  class "CR-09 Store-held invariants" as R9 <<Pass>> {
    ux_clocking_press, day-pair partial
    indexes, ux_news_featured; no update
    or delete on a clocking row, no news
    delete path
  }
  class "CR-10 Dual coverage" as R10 <<Fail>> {
    integration tests for three stores
    and the controllers; NewsStore,
    CategoryLinkRepository and the Pages
    untested — Implementation Model#F2
  }
  class "CR-11 R003 mechanism on the product path" as R11 <<Fail>> {
    pressId minted server-side in
    IndexModel.OnPostPressAsync —
    Implementation Model#F8
  }
  class "CR-12 FR-005 export contract" as R12 <<Pass>> {
    eight columns in order, Madrid month
    boundary, empty not zero, hours from
    the recorded instants, Corrected Y/N
  }
}

note bottom
  Pass 8 - Fail 3 (F8, F2 Major; F9 Minor) - Deferred 1 (F1, Issue #2)
  Info 1 outside the checklist: the PostgreSQL measures Skip in CI (F10)
  Verdict: REQUEST CHANGES — 2 Major open
end note
@enduml
```

| Checklist row | Verdict | Evidence |
|---|---|---|
| CR-01 Traceability trailer | Pass | PR body carries `Implements: UC-001`; the mechanisms trace to FR-004, FR-005, FR-006, FR-007, FR-008, FR-009, FR-010, FR-011 |
| CR-02 CI build green | Pass | run 51958848751, success, commit `25c7307ce4964247f50f08c0d703f85278ddf137` |
| CR-03 Build-tree coverage | Pass | 105 changed files, every one under `src/` or `tests/`; no second manifest — `CubaCorpPortal.sln` stays generated by `.github/workflows/ci.yml` |
| CR-04 Version stack | Pass | `net10.0`; Npgsql 11.0.0; System.DirectoryServices.Protocols 11.0.1; Microsoft.AspNetCore.Authentication.OpenIdConnect 10.0.16 — the SAD §Implementation View table |
| CR-05 Project layout | Deferred | six projects still not built; both csproj files carry `[DEFERRED — requires Integrator, Issue #2]` — `Implementation Model#F1` closed Resolved |
| CR-06 Mechanism entry points | Pass | `IPortalStore` for store access, `IClockDay` for clocking writes, `IAuditedWrite` inside the caller's transaction; no controller holds a rule |
| CR-07 Web surface conformance | Fail | controllers CLS-012–CLS-018 and pages CLS-001–CLS-006 exist; the SCR-06 day correction panel departs from the Design Model and the mandatory design input — `Implementation Model#F9` |
| CR-08 Identity and authorization | Pass | OIDC wired, fallback policy authenticated, controller re-checks the HR level, identity never from a request parameter |
| CR-09 Store-held invariants | Pass | `ux_clocking_press`, `ux_clocking_day_open`, `ux_clocking_day_complete`, `ux_news_featured` in `V001__baseline.sql`; no update or delete on a clocking row, no delete path on a news item |
| CR-10 Dual coverage | Fail | PostgreSQL integration tests cover `PortalDataStore`, `ClockingDayStore`, `AuditStore` and the controllers; `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer (the product's entry points) are untested — `Implementation Model#F2` |
| CR-11 R003 mechanism on the product path | Fail | `IndexModel.OnPostPressAsync` mints `Guid.NewGuid()` per press; no screen emits a `pressId` — `Implementation Model#F8` |
| CR-12 FR-005 export contract | Pass | eight columns in order, Europe/Madrid month boundary, empty-not-zero, `HoursWorked` from the recorded instants, `Corrected = Y/N` |

### Business Reviewer lens
<!-- review: Elaboration I1 -->

Review point: Lifecycle Milestone (LCA) — business modeling lens. The question this lens asks of the phase: does the business model, where the project has one, give a sound, traceable and unambiguous foundation for the Requirements discipline to derive system use cases from?

**Scenario assessment.** The Business Modeling scenario of this engagement is *no business model* — recorded, not inferred: the Process Engineer's DC §4 classification at LCA states `business-process-led = false`. The declared scope realises eleven functional requirements into three discrete employee self-service areas (clock in/out with HR correction and monthly CSV export; HR news publication consumed read-only; employee directory read from Active Directory); no business process is modelled, automated end to end or optimised. Business Modeling is therefore INACTIVE at every intensity of the canonical matrix, and the Business Process Analyst takes no stage in any phase.

| Input consulted | What it settled |
|---|---|
| `get_dc_classification(projectId)` | `isBusinessProcessLed: false`, `isRealTimeSystem: false`, classified 2026-12-25T21:21:09Z — the recorded classification this lens is bound by, not a claim it re-tests |
| `list_artifacts(projectId)` — 13 artifacts | No Business Modeling artifact is registered; no Use-Case Model business section is due this phase |
| Development Case — Disciplines and Intensity, Roles and Ownership, Optional Artifact Triggers | Business Modeling INACTIVE with its reason; the Business Process Analyst takes no stage; Glossary NOT TRIGGERED (no specialist vocabulary to validate — terms fixed by CON-001, CON-006, CON-008) |
| Use-Case Model (read in full) | Business Modeling content = 0: actors are the system actors Employee and HR staff plus the external systems Active Directory and Keycloak; UC-001 – UC-011 map 1:1 to FR-001 – FR-011; FCU-001 – FCU-011 are system-level activity flows. No business actor, business worker, business entity or business use case stereotype appears |
| `read_artifact_findings(projectId)` | No finding carries `reviewerRole == BusinessReviewer` — nothing of this lens to reconcile and none raised |
| Work Order — "Your Inspection at this Milestone" | 0 artifacts assigned to this lens, 0 still without its inspection, 0 already inspected — no inspection list is owed and none is recorded |

```plantuml
@startuml
title Business Reviewer lens - LCA milestone review, Elaboration iteration 1

object "DC section 4 classification" as DC4
object "Development Case" as DC
object "Use-Case Model" as UCM
object "Supplementary Specification" as SSP
object "Finding ledger" as LED

DC4 : isBusinessProcessLed = false
DC4 : isRealTimeSystem = false
DC4 : classified 2026-12-25T21:21:09Z

DC : Business Modeling INACTIVE with its reason
DC : BusinessProcessAnalyst takes no stage, any phase
DC : Glossary NOT TRIGGERED

UCM : business sections = 0
UCM : UC-001 .. UC-011, 1:1 to FR-001 .. FR-011
UCM : FCU-001 .. FCU-011 system activity flows

SSP : CON-001 .. CON-016 carried as constraints
SSP : no business rule document to audit

LED : findings with reviewerRole BusinessReviewer = 0
LED : nothing to close, nothing re-recorded

DC4 --> DC : governs the tailoring
DC --> UCM : Business Modeling content absent by rule
DC --> SSP : business constraints live here
DC4 --> LED : no lens finding to reconcile
@enduml
```

The Use-Case Model was read to verify the absence rather than assumed from the Inception record: a project recorded not business-process-led that nonetheless produced business-level sections would carry the defect of an unrecorded tailoring change. It carries none.

## Findings
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Fifteen findings at this milestone: 0 Critical, 3 Major, 12 Minor, 0 Info. Each is recorded through `record_artifact_finding` under the key cited here; the remediation follows the recording, `record_artifact_inspection` carries the verdict per point.

```plantuml
@startuml
title Defect distribution - findings by severity x artifact, LCA technical lens, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

object "Implementation Model#F1" as IMF1
object "Design Model#F1" as DMF1
object "Iteration Plan#F5" as ITPF5
object "Design Model#F2" as DMF2
object "Design Model#F3" as DMF3
object "Design Model#F4" as DMF4
object "SAD#F3" as SADF3
object "SAD#F4" as SADF4
object "Test Case#F1" as TCF1
object "Test Evaluation Summary#F2" as TESF2
object "Test Evaluation Summary#F3" as TESF3
object "Test Evaluation Summary#F4" as TESF4
object "Development Case#F1" as DCF1
object "Use-Case Model#F1" as UCMF1
object "Iteration Plan#F6" as ITPF6

package "Major - 3, hold the milestone" {
  object "major" as MAJ
}
package "Minor - 12" {
  object "minor" as MIN
}
package "Critical - none recorded by this lens" {
  object "critical" as CRIT
}

IMF1 : criterion = exit-criterion-unmet
IMF1 : no iteration-close PR was opened for iteration/E1
IMF1 : PR #1 CHANGES_REQUESTED, 4 Major; iteration/E1
IMF1 : identical to main, no CI run, no baseline tagged

DMF1 : criterion = trace-gap
DMF1 : CLS-001..CLS-017 declared Realizes rows,
DMF1 : no link in the trace tree - the whole
DMF1 : boundary/controller layer hangs under no UC

ITPF5 : criterion = consumed-defect
ITPF5 : 'Next iteration plan' opens on R003 and omits
ITPF5 : R008 (16, High) which the Risk List says
ITPF5 : precedes the order and opens Elaboration 2

DMF2 : contained-defect
DMF2 : CLS-020 state machine has 4 states,
DMF2 : DayState enum has 3 + IsCorrected flag

DMF3 : contained-defect
DMF3 : UC-002 EX1, EX3 and UC-010 A4 have no
DMF3 : branch in SEQ-008 / SEQ-003

DMF4 : contained-defect
DMF4 : INT-010 toLocal has no caller in any
DMF4 : use-case realization

SADF3 : contained-defect
SADF3 : day-pair key stated as a plain unique key
SADF3 : on (adUserId, workDate) - forbids the HR
SADF3 : correction row CON-010 requires

SADF4 : contained-defect
SADF4 : ADR Context: 'R003 is the one High risk'
SADF4 : - the Risk List carries two, R008 (16)
SADF4 : and R003 (15); R008 named nowhere

TCF1 : contained-defect
TCF1 : 'every idea of the one High risk'
TCF1 : in the coverage map note - the Risk List
TCF1 : carries two High risks, R008 and R003

TESF2 : contained-defect
TESF2 : Defects and Incidents omits Issue #6
TESF2 : (severity:blocker, priority:critical)

TESF3 : contained-defect
TESF3 : CI evidence cites superseded run 51934064508,
TESF3 : main is at 51941776330 / db667416

TESF4 : contained-defect
TESF4 : Conclusions: 'R003 (UC-001, COMP-002, the
TESF4 : one High risk)' - the Risk List carries two
TESF4 : High risks, R008 (16) and R003 (15);
TESF4 : Testing risks lists R002, R007 only

DCF1 : contained-defect
DCF1 : Risk profile row says seven risks and
DCF1 : R003 highest; the Risk List has eight, R008 first

UCMF1 : contained-defect
UCMF1 : Screen inventory gives SCR-02 to UC-002 alone;
UCMF1 : the design input's HR export control is UC-003

ITPF6 : contained-defect
ITPF6 : LCA readiness answers 'No known blocker'
ITPF6 : while Issue #6 is a severity:blocker defect

MAJ --> IMF1
MAJ --> DMF1
MAJ --> ITPF5
MIN --> DMF2
MIN --> DMF3
MIN --> DMF4
MIN --> SADF3
MIN --> SADF4
MIN --> TCF1
MIN --> TESF2
MIN --> TESF3
MIN --> TESF4
MIN --> DCF1
MIN --> UCMF1
MIN --> ITPF6

note bottom
  Critical 0 - Major 3 - Minor 12 - Info 0 (this lens, this milestone)
  Prior findings of this lens reconciled: 9 closed as Resolved
  (Vision#F1, Risk List#F1, Iteration Plan#F1 - #F4,
   Software Architecture Document#F1 and #F2, Test Evaluation Summary#F1)
  Artifacts clean of findings: Supplementary Specification, Vision,
  Risk List, Change Request
  SCM: PR #1 CHANGES_REQUESTED (Code Reviewer lens, 4 Major, 3 Minor)
  left open; PR #3 repository maintenance, left open to Elaboration 2;
  no iteration-close PR exists (Issue #5); Issue #6 blocker open
  main CI green run 51941776330 at db667416
end note
@enduml
```

```plantuml
@startuml
title Annotated findings - where in the model the three Major defects sit

skinparam componentStyle rectangle

package "Design Model - Traceability, CLS-001 .. CLS-017" {
  component "Boundary classes\nCLS-001..CLS-011" as B
  component "Controllers\nCLS-012..CLS-018" as C
  component "Design classes\nCLS-019..CLS-039" as D
}
package "Use-Case Model - UC-001 .. UC-011" {
  usecase "UC-001..UC-011\nrealized" as U
}
package "iteration/E1 integration line" {
  component "main / iteration/E1\nidentical, skeleton host only" as LINE
}

B --> C : delegates every rule
C ..> U : Realizes — DECLARED, NOT IN TREE
D ..> U : Realizes — registered

note right of B
  Design Model#F1 - trace-gap, Major.
  The Traceability table declares a Realizes row for
  CLS-001 .. CLS-017; model_get_upstream returns no
  link for CLS-001, CLS-006, CLS-012.
  CLS-018 and CLS-019 onwards hang correctly.
  Remediation: register the declared Realizes edges.
end note

note bottom of LINE
  Implementation Model#F2 Major (Code Reviewer lens) +
  Issue #6 severity:blocker: no entry point serves a
  declared function; no OIDC handler. PR #1 is
  CHANGES_REQUESTED and was never merged, so
  iteration/E1 carries no commit ahead of main and the
  iteration-close PR was refused (Issue #5).
  Implementation Model#F1 - exit-criterion-unmet, Major.
end note

note bottom of U
  Iteration Plan#F5 - consumed-defect, Major.
  'Next iteration plan' opens on R003 and omits R008
  (P4 x I4 = 16, High) which the Risk List says
  'precedes that order and opens Elaboration 2'.
  A second role (Software Architect, Implementer,
  Integrator) plans Elaboration 2 from this row.
end note
@enduml
```

#### Implementation Model

**Implementation Model#F1** — `exit-criterion-unmet`, **Major**. No iteration-close PR was opened for `iteration/E1`, so the iteration is not delivered. The repository refused it — "No commits between main and iteration/E1" (Issue #5) — because the one mechanism PR #1 (`feature/E1-R003-clocking-press` → `iteration/E1`) is CHANGES_REQUESTED with four Major findings of the Code Reviewer lens and was never merged. `iteration/E1` is identical to `main`, carries no CI run of its own, no baseline is tagged, and no architecture measure could run against a product serving a declared function (0 of 5 measures taken; 55 of 55 test cases Blocked).

*Remediation:* the Implementer reworks PR #1 against Implementation Model#F1–#F4 (wire the OIDC client CON-003 provides, expose the entry points the Design Model names, restore the six-project `ProjectReference` layout once Issue #2 makes the solution sync idempotent, ship the store and entry-point tests); the Code Reviewer re-reviews and approves; the Integrator opens and, once APPROVED and CI-green, merges the iteration-close PR `iteration/E1 → main` and tags `baseline-elaboration-E1-v1`.

#### Software Architecture Document

**Software Architecture Document#F3** — `contained-defect`, Minor. §Data View and §Design Mechanisms state the day-pair key of CON-006 as a plain unique key on `(adUserId, workDate)`; taken literally it forbids HR-appended correction rows on the same day and contradicts CON-010 (a correction appends a second row). The Design Model scopes the key to the employee-recorded rows (two partial unique indexes over `source = 'Employee'`) and records the divergence in its own text. *Remediation:* restate the invariant in both sections as the Design Model holds it.

**Software Architecture Document#F4** — `contained-defect`, Minor. The ADR "the retried clocking press is idempotent by a press key held in the store" states in its Context "R003 is the one High risk (P3 × I5 = 15)". The Risk List — the owner of the risk scores — carries two High risks at this milestone: R008 (P4 × I4 = 16, raised at the Elaboration 1 close) and R003 (P3 × I5 = 15). R008 is named nowhere in the document, neither in "Risk resolution status" nor in "What the next iteration inherits", which enumerate only R003, R005, R001, R006 and R004. *Remediation:* drop the count and cite the Risk List — "R003 (P3 × I5 = 15, High) is the risk this press key removes the cause of" — and name both High risks wherever the document enumerates the open risks.

Prior findings reconciled: **#F1** (`subsystem-partition`, Major) — Resolved: the Logical View now names, per subsystem, the use case it rests on and that use case's volatility, and the Use-Case Model's Use-Case Survey marks UC-001, UC-003 and UC-010 «Volatility: High» — the same three. **#F2** (`contained-defect`, Minor) — Resolved: the Implementation View names `CubaCorpPortal.sln` as generated by `.github/workflows/ci.yml` at every run.

All other 14 points of the SAD list Pass, and the architecture's substance holds: ten interface contracts, six ADRs each with context, alternatives and consequences, every race-sensitive invariant a store constraint, the Deployment View inside the corporate network with Keycloak and AD left undeployed, the Risk-driven validation plan binding R003, R005, R006, R004, R001 to a mechanism and a closing stage.

#### Design Model

**Design Model#F1** — `trace-gap`, **Major**. The Traceability table declares a `Realizes` row for each of CLS-001 – CLS-017 (the boundary and controller classes of COMP-001), but the trace tree carries no link for any of them: `model_get_upstream` returns no trace link for CLS-001, CLS-006 or CLS-012, while CLS-018 and CLS-019 onwards hang correctly. The whole web-surface layer declared in "Boundary Classes and Navigation Map" therefore hangs under no use case, so the declared rows and the chain disagree. *Remediation:* register the `Realizes` edges for CLS-001 – CLS-017 exactly as the table states them, and re-check that the table and the graph name the same set.

**Design Model#F2** — `contained-defect`, Minor. The CLS-020 ClockingDay state machine names four states (None, Open, Complete, Corrected) while the `DayState` enumeration declares three (None, Open, Complete) and correction is the separate flag `IsCorrected`; SEQ-008 also describes the list as "None | Open | Complete | Corrected". *Remediation:* state one set — add Corrected to the enumeration, or restate the Corrected state as Complete/Open with `IsCorrected = true`.

**Design Model#F3** — `contained-defect`, Minor. Three declared alternative/exception flows carry no branch in their realization: UC-002 EX1 (store unreadable) and UC-002 EX3 (a day holding more than one pair shown as recorded) in SEQ-008, and UC-010 A4 (an HR actor's entry offers the category action) in SEQ-003. *Remediation:* add the three branches, or state in the realization note which element carries each.

**Design Model#F4** — `contained-defect`, Minor. `toLocal(instant : DateTime)` of INT-010 ICorporateClock is declared in the Interface Contracts and on CLS-032 and is called by no use-case realization — every message in SEQ-001 – SEQ-008 reaches `utcNow`, `todayInMadrid`, `monthBoundary` or `toUtc` only. *Remediation:* show the display conversion in the realizations that render local times, or drop `toLocal` from INT-010 and name the operation that serves the display.

All other 15 points Pass, and the design's substance holds: 19 analysis classes each landing in one of the nine subsystems, 39 design classes, ten interface contracts with preconditions and postconditions, the four stored records with their constraints and indexes, the eight design decisions (D1–D8) each naming the class and the interface that hold it, and the boundary/navigation map covering all six screens with every forbidden control declared absent.

#### Iteration Plan

**Iteration Plan#F5** — `consumed-defect`, **Major**. The boundary the plan fixes for Elaboration 2 does not name the highest-exposure risk the Risk List carries. "Next iteration plan" → "Risk confronted first" opens on R003 and lists R006, R001, R004, R005 then R007 and R002 — R008 (P4 × I4 = 16, High, raised at the Elaboration 1 close) is absent, while the Risk List states "R008 precedes that order and opens Elaboration 2" and names the rework of PR #1 (Issue #6) and the idempotent solution sync (Issue #2) as the first work of the next iteration. The "What it must add" row omits that rework too. The Software Architect, the Implementer and the Integrator plan Elaboration 2 from this row. *Remediation:* restate "Next iteration plan" against the Risk List as it stands — put R008 first with the work its avoidance names (Issue #6, Issue #2), then the confrontation order of the mechanism measures; add the rework to "What it must add".

**Iteration Plan#F6** — `contained-defect`, Minor. The LCA readiness assessment answers "Is anything blocking?" with "No known blocker", while the issue tracker holds Issue #6 (`severity:blocker`, `priority:critical`) and the Test Case records the smoke gate Fail with all 55 cases Blocked. *Remediation:* restate the row against the tracker and the Test Case.

Prior findings reconciled: **#F1** — Resolved (work item 17 now names the Test Evaluation Summary as produced; E8 binds the risk measures; the Change Request wording is "once a change request exists"). **#F2** — Resolved (the gantt carries one ordinal tick per iteration and its note states no duration in days is claimed; the Inception actual is carried in tokens and elapsed time). **#F3** — Resolved (the plan declares the confrontation order follows the architectural stage sequence, and names the same sequence as the Risk List and the SAD Use-Case View). **#F4** — Resolved (the Evaluation Criteria state no column states another role's artifact status; the readiness assessment is restated against the artifacts as they stand: "Is the architecture baselined? | Yes, on the documents", "Is the architecture proven? | No", "Is the milestone achieved? | Not yet").

All other 9 points Pass: six objectives with their evidence, the milestone sequence and 22 work items each with an owning role, every work item a stage the IARI process runs in Elaboration, all eleven UCs named, no spend figure invented, no human unit and no calendar date, both required diagrams present.

#### Use-Case Model

**Use-Case Model#F1** — `contained-defect`, Minor. The screen inventory assigns SCR-02 Clocking history to UC-002 alone, while the mandatory design input renders an `[Export CSV (HR)]` control in the clocking-history card header and the Design Model records SCR-02 as a second entry point to UC-003's export — stating the divergence in its own text. *Remediation:* amend the SCR-02 row to name UC-003 as the second use case rendering there.

All other 19 points Pass (9 NotApplicable — the BIZ- family, Business Modeling INACTIVE): eleven UCs 1:1 to FR-001 – FR-011, all carrying Trigger/Precondition/Postcondition, alternatives and exceptions, main flows of three to nine steps, and an activity diagram that agrees with the text; no cross-cutting mechanism modelled as a use case; the three High use cases are the architectural-significant ones.

#### Development Case

**Development Case#F1** — `contained-defect`, Minor. The "Risk profile" row of the Organization assessment repeats a count and an ordering the Risk List no longer holds: it records seven risks with R003 (15, High) highest, while the Risk List carries eight — R008 (P4 × I4 = 16, High) heads the Scoring record. *Remediation:* restate the row against the Risk List as it now stands, or cite the Risk List instead of repeating the scores.

All other 12 points Pass: a thin plug-in over the baseline (no roster, catalog or intensity matrix restated); intensity per canonical matrix with no deviation; Business Modeling and Discovery INACTIVE with their reasons; all six OPTIONAL triggers NOT TRIGGERED with the project fact each is judged on; no ownership reassigned; tool references by path and owner only; the measurement policy states what this project does with each quantity.

#### Supplementary Specification

No finding. 10 of 10 points Pass: all four NFR-NNN and all sixteen CON-NNN carried; every requirement states its declared source and a verifiable threshold with its unit; the NFR-002 thresholds are end-to-end as declared; no value invented where the scope gives none ("Figures the declared scope does not give" table); no `TBD` and no open question left in the text.

#### Vision

No finding. 12 of 12 points Pass. **Vision#F1** (Minor, Inception) is Resolved: the Features section now opens with "Volatility is not restated here: the Use-Case Model owns that value" and the table carries no Volatility column.

#### Risk List

No finding. 10 of 11 points Pass; one NotApplicable (RSK-RETIRED — no risk retired this iteration, which the List states). **Risk List#F1** (Minor, Inception) is Resolved: the scale is now cited directly to the IARI baseline. Eight risks are scored on the IARI scale with a magnitude that is the band of the exposure (R008 16, R003 15, R005 10, R001/R004/R006 9, R007 8, R002 6); the two accepted Significant risks cite the STK-003 Riskpolicy grant; every risk names its owner, its strategy and the stage that confronts it.

#### Test Evaluation Summary

**Test Evaluation Summary#F2** — `contained-defect`, Minor. "Defects and Incidents" does not list every open defect the repository tracks: it lists Issue #4, #2 and #5 and omits Issue #6 (`severity:blocker`, `priority:critical`), raised by the Tester's own Architecture Test Execution and the record of the smoke-gate failure this summary's whole Test Summary rests on. *Remediation:* add Issue #6 with its labels and what it puts at risk.

**Test Evaluation Summary#F3** — `contained-defect`, Minor. The CI evidence cited throughout is a superseded run (51934064508 at 77c3f76) while `main` stands at run 51941776330, commit db667416 — the build the Test Case names as the build under test and Issue #6 is raised against. *Remediation:* restate the CI evidence against the current run.

**Test Evaluation Summary#F4** — `contained-defect`, Minor. §Conclusions repeats a count of High risks the Risk List — the owner of the scores — does not hold: the closing paragraph writes "R003 (UC-001, COMP-002, the one High risk)". At this milestone the Risk List carries two High risks: R008 (P4 × I4 = 16, raised at the Elaboration 1 close) and R003 (P3 × I5 = 15). R008 is named nowhere in this artifact, and the "Testing risks — what a test can confront and what no test confronts" table enumerates only R002 and R007 as confronted by no test. The measure order the paragraph states holds (R003 first among the mechanism measures, as the Iteration Plan and the SAD Use-Case View give it); the count it is phrased on is not the owner's, and the one risk raised at this close is absent from the table a milestone reader checks for what no test confronts. *Remediation:* drop the count and cite the Risk List — "R003 (P3 × I5 = 15, High)" — add an R008 row to the "Testing risks" table naming it confronted by no test and what closes it (the rework of PR #1, Issue #6, the idempotent solution sync, Issue #2, then the five measures), and name both High risks wherever the artifact enumerates the open risks.

Prior finding reconciled: **#F1** (`unsourced-figure`, Major) — Resolved: the unsourced percentage is gone and the Metrics section states that test effort is not sized until a test execution exists to size it from.

All other 6 points Pass: the Evaluation Mission is stated and judged; every figure comes from the Test Case verdicts or a CI run by id; what no test confronts is stated with the risk it leaves; the Conclusions state the mission is not met and recommend carrying the five measures into Elaboration 2.

#### Test Case

**Test Case#F1** — `contained-defect`, Minor. The Test Case Catalog coverage-map legend note states "No gap sits at exposure 15, 12 or 11: every idea of the one High risk carries a registered case", and the measure-order diagram repeats "The one High risk" against R003. The Risk List — the owner of the risk scores — carries two High risks at this milestone: R008 (P4 × I4 = 16, raised at the Elaboration 1 close) and R003 (P3 × I5 = 15). The coverage fact the sentence states holds (the highest uncovered exposure in Coverage Gaps is 10, rank 5); the count it is phrased on is not the one the owner gives. *Remediation:* drop the count and cite the Risk List — "every idea of R003 (P3 × I5 = 15) carries a registered case" — and name R008 (P4 × I4 = 16, High) wherever the artifact enumerates the risks no test confronts, as that table already does for R002 and R007.

All other 13 points Pass: 55 test cases each with failure scenario, threshold, level and observable interface point; every UC-001 – UC-011 and NFR-001 – NFR-004 covered by at least one TC; 16 coverage gaps enumerated by exposure rank with their targets; verdicts name the build (db667416) and every Blocked verdict names its blocker and Issue #6; trace edges registered for all 55.

#### Change Request

No finding. 9 of 12 points Pass; 3 NotApplicable (no stakeholder rework, no CR closed as complete yet, not Transition). The register matches the tracker exactly: three `change-request` issues (#6, #2, #4), all `cr:approved` with an executor, none deferred or waiting for the Architect; Issue #5 correctly outside the register.

#### SCM state — no phase-discipline finding

PR #1 (`feature/E1-R003-clocking-press` → `iteration/E1`) is the evolutionary architectural mechanism retiring R003 — legitimate Elaboration work based on the integration line. In scope, already held CHANGES_REQUESTED by the Code Reviewer lens, and not flagged here. PR #3 (`chore/remove-stray-paths` → `main`) removes two stray paths under approved Issue #4, carries no product code and no Construction-scope work; it was inspected and left open to its scheduled Elaboration 2 stage. No `scm-phase-discipline` finding.

### Management Reviewer lens
<!-- review: Elaboration I1 -->

This lens records three findings at this milestone: 0 Critical, 1 Major, 2 Minor. Five findings of this lens carried from the LCO milestone are closed as Resolved in this round.

```plantuml
@startuml
title Defect distribution - Management Reviewer lens, LCA milestone, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

object "Iteration Plan#F4" as F4
object "Iteration Plan#F5" as F5
object "Iteration Assessment#F1" as AF1

package "Major - 1, holds the milestone" {
  object "major" as MAJ
}
package "Minor - 2" {
  object "minor" as MIN
}
package "Critical - none recorded by this lens" {
  object "critical" as CRIT
}

F4 : criterion = consumed-defect
F4 : 'Next iteration plan' opens on R003 and omits R008
F4 : (P4 x I4 = 16, High), which the Risk List says
F4 : 'precedes that order and opens Elaboration 2'

F5 : criterion = contained-defect
F5 : LCA readiness answers 'No known blocker' while
F5 : Issue #6 is severity:blocker, priority:critical
F5 : and the smoke gate is Fail with 55 TC Blocked

AF1 : criterion = contained-defect
AF1 : Inception measurement block states 14,656,935 tokens,
AF1 : 13 invocations, 8 artifacts - the recorded actual is
AF1 : 23,546,362 tokens, 18 runs, 10 artifacts

MAJ --> F4
MIN --> F5
MIN --> AF1

note bottom
  Critical 0 - Major 1 - Minor 2 - Info 0 (this lens, this milestone)
  Prior findings of this lens reconciled as Resolved: 5
  (Vision#F1, Risk List#F1, Iteration Plan#F1, #F2, #F3)
  Management artifacts inspected: Risk List 11/11 Pass,
  Iteration Plan 11 of 13 Pass, Iteration Assessment 7 of 8 Pass
end note
@enduml
```

#### Iteration Plan

**Iteration Plan#F4** — `consumed-defect`, **Major**. The boundary the plan fixes for Elaboration 2 does not name the highest-exposure risk the Risk List carries. "Next iteration plan" → "Risk confronted first" opens on R003 and lists R006, R001, R004, R005, then R007 and R002 — R008 (P4 × I4 = 16, High, raised at the Elaboration 1 close and highest in the Scoring record) is absent, while the Risk List states "R008 precedes that order and opens Elaboration 2" and names the rework of PR #1 (Issue #6) and the idempotent solution sync (Issue #2) as the first work of the next iteration. "What it must add" omits that rework too. The Software Architect, the Implementer and the Integrator plan Elaboration 2 from this row, and the plan of record and the risk record give two different first items for the next iteration. *Remediation:* restate "Next iteration plan" against the Risk List as it stands — R008 first, with the work its avoidance names (Issue #6, Issue #2), then the confrontation order of the mechanism measures (R003 → R006, R001 → R004 → R005); add the rework and the solution sync to "What it must add".

**Iteration Plan#F5** — `contained-defect`, Minor. The LCA readiness assessment answers "Is anything blocking?" with "No known blocker", while the issue tracker holds Issue #6 (`severity:blocker`, `priority:critical`), the Test Case records the smoke gate Fail with all 55 cases Blocked, and the Test Evaluation Summary answers the same question "Yes". At the milestone whose sanction turns on readiness, the plan states a blocking status its companion artifacts contradict. *Remediation:* restate the row against the tracker and the Test Evaluation Summary — the blocker is Issue #6 with Issue #2, and neither is a stakeholder gate, since CON-003 keeps the OIDC credentials with the development team and the AD read is read-only (CON-002).

#### Risk List

No finding. 11 of 11 points Pass. Eight risks are scored on the IARI scale with a magnitude that is the band of the exposure (R008 16, R003 15, R005 10, R001/R004/R006 9, R007 8, R002 6); every risk names its owner role, its strategy, a mitigation and a contingency, and the stage that confronts it; R001 and R002 cite the Riskpolicy grant recorded for STK-003; no risk is retired and the List states it. **Risk List#F1** (Minor, Inception) is Resolved: the scale is cited directly to the IARI baseline.

#### Iteration Assessment

**Iteration Assessment#F1** — `contained-defect`, Minor. The accumulated record of the closed Inception phase states a spend, an elapsed time, an invocation count and an artifact count that differ from the measured actual of that phase and from a row of this same artifact: the block reads 14,656,935 tokens, 0:36:46.6272655 of agent time, 13 invocations, 8 artifacts and 0:00:00 of queue time, while the recorded actual is 23,546,362 tokens, 1.1 h of agent time, 18 agent runs, 10 artifacts and 10.0 h of stakeholder queue, and the "Measurement taken this iteration" table cites Inception as 23,546,362 tokens. *Remediation:* restate the Inception measurement block to the recorded actual in every place it appears.

All other 7 points Pass: four phase objectives and seven iteration objectives each carry a met/not met verdict with the evidence; E1 – E11 each carry met or not met with the artifact or tool result; V1 – V5 each carry a root cause and an adjustment for Elaboration 2; every metric states the decision it serves; the milestone verdict is left to the review that follows.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

The consolidated ledger of every finding open at this milestone, copied from `read_artifact_findings`. No finding is added, closed or re-worded here: a finding is closed only by the lens that recorded it.

```plantuml
@startuml
title Open findings at the LCA milestone - 25 records by lens and severity

hide empty members
skinparam classAttributeIconSize 0

package "Reviewer lens - 15 records" {
  class "Major - 3" as RM <<Major>> {
    designModel = Design Model#F1  trace-gap
    plan = Iteration Plan#F5  consumed-defect
    implModel = Implementation Model#F1  exit-criterion-unmet
  }
  class "Minor - 12" as Rm <<Minor>> {
    designModel = Design Model#F2, #F3, #F4
    sad = Software Architecture Document#F3, #F4
    testCase = Test Case#F1
    testSummary = Test Evaluation Summary#F2, #F3, #F4
    tailoring = Development Case#F1
    useCaseModel = Use-Case Model#F1
    plan = Iteration Plan#F6
  }
}

package "Management Reviewer lens - 3 records" {
  class "Major - 1" as MM <<Major>> {
    plan = Iteration Plan#F4  consumed-defect
  }
  class "Minor - 2" as Mm <<Minor>> {
    plan = Iteration Plan#F5
    assessment = Iteration Assessment#F1
  }
}

package "Code Reviewer lens - 7 records" {
  class "Major - 4" as CM <<Major>> {
    implModel = Implementation Model#F1, #F2, #F3, #F4
  }
  class "Minor - 3" as Cm <<Minor>> {
    implModel = Implementation Model#F5, #F6, #F7
  }
}

package "Business Reviewer lens - 0" {
  class "none" as BR <<none>> {
    Business Modeling INACTIVE
    did not evaluate this review
  }
}

package "Critical - 0, by any lens" {
  class "No open Critical" as CRIT <<none>> {
    escalation to the stakeholder = none
  }
}

RM --> CRIT : none
MM --> CRIT : none
CM --> CRIT : none

note bottom
  Totals: 25 records - 0 Critical - 8 Major - 17 Minor.
  A finding is open unless it carries a resolution object
  (read_artifact_findings, read per artifact).
  The eight Major hold the LCA sanction; the seventeen Minor hold no milestone.
end note
@enduml
```

#### Open Critical findings — CONFIRMED

None. `read_artifact_findings` returns no Critical finding on any artifact at this milestone, so no finding is listed as confirmed here and nothing escalates to the stakeholder.

#### Open findings — the consolidated ledger

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Implementation Model | F1 | Code Reviewer | Major | `design-divergence` |
| Implementation Model | F2 | Code Reviewer | Major | `untested-delivery` |
| Implementation Model | F3 | Code Reviewer | Major | `design-divergence` |
| Implementation Model | F4 | Code Reviewer | Major | `design-divergence` |
| Design Model | F1 | Reviewer | Major | `trace-gap` |
| Iteration Plan | F5 | Reviewer | Major | `consumed-defect` |
| Iteration Plan | F4 | Management Reviewer | Major | `consumed-defect` |
| Implementation Model | F5 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F6 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F7 | Code Reviewer | Minor | `contained-defect` |
| Design Model | F2 | Reviewer | Minor | `contained-defect` |
| Design Model | F3 | Reviewer | Minor | `contained-defect` |
| Design Model | F4 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F3 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F4 | Reviewer | Minor | `contained-defect` |
| Test Case | F1 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F2 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F4 | Reviewer | Minor | `contained-defect` |
| Development Case | F1 | Reviewer | Minor | `contained-defect` |
| Use-Case Model | F1 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F6 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F5 | Management Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F1 | Management Reviewer | Minor | `contained-defect` |

Totals: 25 records — 0 Critical, 8 Major, 17 Minor. Seventeen distinct artifact and finding-key pairs: `Implementation Model#F1` and `Iteration Plan#F5` are recorded by two lenses each, and the Management Reviewer's `Iteration Plan#F4` and `#F5` state the same two defects as the Reviewer's `#F5` and `#F6`.

#### Artifacts with no finding

Vision, Supplementary Specification, Risk List and Change Request — inspected by the Reviewer lens with no finding recorded on any of them. The Risk List was also inspected by the Management Reviewer lens with no finding.

#### The findings the moderation round produced

`Software Architecture Document#F4` and `Test Case#F1`, both Minor of the `contained-defect` criterion, recorded by the Reviewer lens in answer to concerns 1 and 2 of round 1. Both repeat the count of High risks as one where the Risk List — which owns the score — carries two: R008 (P4 × I4 = 16) and R003 (P3 × I5 = 15). Concern 3 of this round raises the same defect on the Test Evaluation Summary; the finding is the Reviewer lens's to record if it upholds.

#### What the open findings hold

The eight Major findings hold the LCA sanction; the sixteen Minor findings hold no milestone.

#### The eight open Major findings, verbatim as recorded

| Artifact | findingKey | Lens | Finding (verbatim) |
|---|---|---|---|
| Implementation Model | F1 | Reviewer | No iteration-close PR was opened for iteration/E1, so the iteration is not delivered. The repository refused it — "No commits between main and iteration/E1" (Issue #5) — because the one mechanism PR #1 (feature/E1-R003-clocking-press → iteration/E1) is CHANGES_REQUESTED with four Major findings of the Code Reviewer lens (Implementation Model#F1, #F2, #F3, #F4) and was never merged. iteration/E1 is therefore identical to main, carries no CI run of its own, no baseline is tagged, and no architecture measure could run against a product that serves a declared function (Test Evaluation Summary: 0 of 5 measures taken; Test Case: 55 of 55 Blocked). |
| Implementation Model | F1 | Code Reviewer | PR #1: the six-project layout the Software Architecture Document §Implementation View and docs/CONTRIBUTING.md §4 fix is not the layout this PR builds. Only two projects exist under src/ — src/CubaCorpPortal/ and src/CubaCorpPortal.Platform/ — where the SAD maps CubaCorpPortal (COMP-001), CubaCorpPortal.Clocking, CubaCorpPortal.News, CubaCorpPortal.Directory, CubaCorpPortal.Audit and CubaCorpPortal.Platform; the COMP-002, COMP-003, COMP-004, COMP-005 and COMP-006 sources are folded into CubaCorpPortal.Platform under the namespaces CubaCorpPortal.Audit / .Clocking / .Directory / .News. |
| Implementation Model | F2 | Code Reviewer | PR #1: the persistence layer and the web entry points ship with no test of their own. No test constructs ClockingDayStore, PortalDataStore, NewsStore, AuditStore or CategoryLinkRepository; PassThroughPortalStore answers Session with throw new NotSupportedException("the tests do not reach SQL."). |
| Implementation Model | F3 | Code Reviewer | PR #1: the web surface built is not the one the Design Model names, and three areas have no entry point at all. The Design Model declares boundary classes CLS-001–CLS-011 and controllers CLS-012 ClockingController, CLS-013 ClockingHistoryController, CLS-014 NewsController, CLS-015 DirectoryController, CLS-016 PublishNewsController and CLS-017 ClockingReportController in COMP-001; the PR adds seven minimal-API JSON routes in src/CubaCorpPortal/Program.cs and implements neither the controllers nor the boundary classes. |
| Implementation Model | F4 | Code Reviewer | PR #1: the Access Guard has no OIDC handler behind it, so the product cannot serve a single request. CON-003 makes the portal an OpenID Connect client of the existing Keycloak, and the SAD §Implementation View fixes Microsoft.AspNetCore.Authentication.OpenIdConnect 10.0.16 for it; docs/CONTRIBUTING.md §4 Identity records that the actor and the HR level are resolved once at OIDC sign-in. src/CubaCorpPortal/Program.cs registers no authentication — no AddAuthentication / AddOpenIdConnect and no UseAuthentication — and neither CubaCorpPortal.csproj nor the test project references the package. |
| Design Model | F1 | Reviewer | The Traceability table declares a Realizes row for each of CLS-001 – CLS-017 (the boundary and controller classes of COMP-001: CLS-001 HomePage … CLS-011 RefusalMessage, CLS-012 ClockingController … CLS-017 ClockingReportController), but the trace tree carries no link for any of them — CLS-001, CLS-006 and CLS-012 return no trace links, while CLS-018 and CLS-019 onwards hang correctly. |
| Iteration Plan | F5 | Reviewer | The boundary the plan fixes for Elaboration 2 does not name the highest-exposure risk the Risk List carries. The "Risk confronted first" row of "Next iteration plan" opens with R003 and lists R006, R001, R004, R005 then R007 and R002 — R008 (P4 x I4 = 16, High, raised at the Elaboration 1 close) is absent, while the Risk List states "R008 precedes that order and opens Elaboration 2". |
| Iteration Plan | F4 | Management Reviewer | The boundary the plan fixes for Elaboration 2 does not name the highest-exposure risk the Risk List carries. "Next iteration plan" → "Risk confronted first" opens on R003 and lists R006, R001, R004, R005, then R007 and R002 — R008 (P4 × I4 = 16, High, raised at the Elaboration 1 close and highest in the Scoring record) is absent. |

Every one of the eight holds: `read_artifact_findings` returns each with no resolution object, `model_get_upstream(CLS-001)` and `model_get_upstream(CLS-012)` return no trace links, the Risk List's Scoring record carries R008 at 16, High, first, and the Iteration Plan's "Next iteration plan" row opens on R003.

#### The three findings the moderation produced

`Software Architecture Document#F4`, `Test Case#F1` and `Test Evaluation Summary#F4` — all Minor of the `contained-defect` criterion, recorded by the Reviewer lens in answer to the three concerns this moderation raised. Each repeats a count of High risks as one where the Risk List — which owns the score — carries two: R008 (P4 × I4 = 16) and R003 (P3 × I5 = 15).

### Code Reviewer lens
<!-- review: Elaboration I2 -->

Four findings of this lens stand on `Implementation Model` after this hand-off: 0 Critical, 2 Major (`#F2` persisting, `#F8` new), 1 Minor (`#F9`), 1 Info (`#F10`). Six of the seven findings recorded at the previous hand-off were reconciled as Resolved; `#F2` persists and is re-recorded under its own `findingKey`.

```plantuml
@startuml
title Defect distribution - Code Reviewer lens, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

object "Implementation Model#F2" as F2
object "Implementation Model#F8" as F8
object "Implementation Model#F9" as F9
object "Implementation Model#F10" as F10

package "Major - 2, hold PR #1" {
  object "major" as MAJ
}
package "Minor - 1" {
  object "minor" as MIN
}
package "Info - 1, observation" {
  object "info" as INF
}

F2 : criterion = untested-delivery
F2 : persists from the previous hand-off
F2 : NewsStore and CategoryLinkRepository
F2 : untested; the Razor Pages layer untested;
F2 : FR-005 export not asserted against PostgreSQL

F8 : criterion = design-divergence
F8 : new this hand-off
F8 : IndexModel.OnPostPressAsync mints
F8 : Guid.NewGuid() per press - R003's
F8 : pressId is never carried by a screen

F9 : criterion = contained-defect
F9 : SCR-06 has no [Correct day] control;
F9 : free-text AdUserId instead of the row

F10 : criterion = observation
F10 : the PostgreSQL integration tests Skip in
F10 : CI - no service, no CUBA_PORTAL_TEST_POSTGRES

MAJ --> F2
MAJ --> F8
MIN --> F9
INF --> F10

note bottom
  Critical 0 - Major 2 - Minor 1 - Info 1 (this iteration, this lens)
  Prior findings of this lens reconciled: 6 closed as Resolved
  (#F1 project layout now a DEFERRED marker under Issue #2, #F3 entry
  points, #F4 OIDC handler, #F5 edit precondition, #F6 category filter,
  #F7 INT-009 contract); #F2 persists under its own findingKey.
  SCM: PR #1 CHANGES_REQUESTED (review 6514958609); PR #3 APPROVED
  (review 6514958701); CI green run 51958848751 at 25c7307c;
  build-tree check: 105 changed files, all under src/ and tests/
end note
@enduml
```

```plantuml
@startuml
title Annotated findings - the nine SAD modules PR #1 touches, second hand-off

skinparam componentStyle rectangle

package "src/ as the PR builds it, iteration 2" {
  component "CubaCorpPortal/\nCOMP-001 Portal Web Surface\nControllers CLS-012..018, Pages CLS-001..006,\nProgram.cs, Authentication" as W
  component "CubaCorpPortal.Platform/\nCOMP-002..006 + COMP-007,008,009\nnamespaces, Compile Include\n[DEFERRED Issue #2]" as P
}
package "COMP-008 Portal Data Store" {
  component "PortalDataStore, ClockingDayStore\nAuditStore, NewsStore, CategoryLinkRepo" as S
}
package "COMP-004 News Publishing" {
  component "NewsFeedService\nNewsEditorialService" as N
}
package "External" {
  component "Keycloak OIDC\n(CON-003)" as KC
  component "Active Directory\n(LDAP read only)" as AD
  component "PostgreSQL 18\n(NFR-004)" as PG
}

W --> P : controllers delegate every rule
P --> S : IPortalStore / IPortalSession
S --> PG : Npgsql explicit SQL
W --> KC : OIDC sign-in
P --> AD : LDAP read

note top of W
  F8 - design-divergence, Major.
  Pages/Index.cshtml.cs OnPostPressAsync calls
  _clockDay.PressAsync(actor.AdUserId, Guid.NewGuid()).
  No screen emits a pressId - no script under wwwroot,
  no hidden field - so R003's key is not on the
  product path. The browser-held retry of the Scope
  Statement is not built.
  F9 - contained-defect, Minor: SCR-06 has no
  [Correct day] control; free-text AdUserId.
end note

note left of P
  Implementation Model#F1 resolved: the six-project
  divergence now carries the [DEFERRED — requires
  Integrator, Issue #2] marker in both csproj files.
  #F3, #F4, #F5, #F6, #F7 resolved in the code.
end note

note right of S
  F2 - untested-delivery, Major, persists.
  PostgreSQL integration tests now cover
  PortalDataStore, ClockingDayStore, AuditStore.
  No test constructs NewsStore or
  CategoryLinkRepository; the Pages layer is not
  compiled into the test project at all.
  F10 - Info: those tests Skip in CI -
  CUBA_PORTAL_TEST_POSTGRES is unset.
end note

note bottom of KC
  #F4 resolved: AddPortalAuthentication wires
  AddOpenIdConnect, UseAuthentication,
  UseAuthorization, FallbackPolicy.
end note

note bottom of AD
  Read-only adapter unchanged: no write,
  no cache, one projected paged query.
end note
@enduml
```

#### PR #1 — feature/E1-R003-clocking-press → iteration/E1

**Disposition: CHANGES REQUESTED** (review 6514958609). Modules of the SAD §Implementation View inspected: 9 of 9 — COMP-001, COMP-002, COMP-003, COMP-004, COMP-005, COMP-006, COMP-007, COMP-008, COMP-009 — plus the two external edges (Keycloak OIDC, Active Directory). CI green on `25c7307ce4964247f50f08c0d703f85278ddf137` (run 51958848751). Build-tree check passes: 105 changed files, every one under `src/` or `tests/`, no second manifest. PR body carries `Implements: UC-001`.

**Implementation Model#F8** — `design-divergence`, **Major**. The press key of R003 is not on the product's clocking path. `Pages/Index.cshtml.cs` `OnPostPressAsync` calls `_clockDay.PressAsync(actor.AdUserId, Guid.NewGuid(), ct)` — a fresh GUID minted per request. No screen emits or holds a `pressId`: `wwwroot` contains only `site.css` and the form carries no hidden field. A replayed press — double-click, a browser retry of the POST, a resubmission after a lost response — therefore carries a different key and is treated as a second press: the open day is closed with a clock-out at whatever instant the retry lands, or a second employee row is written, which is what R003's mechanism exists to prevent. The press key is honoured only on `POST /api/clocking/press`, a route no screen of the product posts to. The browser-held retry the Scope Statement includes and `docs/CONTRIBUTING.md` §4 "Client state" fixes is not built.
*Remediation:* have the clocking card generate the `pressId` once per press in the browser and post it with the form, carried unchanged across a retry until confirmed or five minutes elapse, and pass the client's `pressId` to `IClockDay.PressAsync` instead of minting one; add a page-level test that a replayed submission with the same `pressId` writes one row. If the client-held retry belongs to a later branch, say so in the Design Model and raise `[DEFERRED — …]` naming it.

**Implementation Model#F2** — `untested-delivery`, **Major** (persisting; re-recorded under its own `findingKey`). The rework ships a PostgreSQL 18 integration suite (`PostgresClockingStoreTests`, `PostgresPortalStoreTests`) over `PortalDataStore`, `ClockingDayStore` and `AuditStore`, and `EntryPointTests` over the seven controllers, which resolves the larger part of the finding. What remains uncovered: no test constructs `NewsStore` or `CategoryLinkRepository`, so the category-link upsert and clear, the news `UPDATE … RETURNING` and `ClearFeaturedAsync` are exercised only by in-memory fakes; the Razor Pages layer — the product's actual entry points — has no test at all, the test project compiling `src/CubaCorpPortal/Controllers/**/*.cs` and no Page source, so the seven page models and the CON-011 guard each page handler holds are unexercised; and the FR-005 export contract (R004) is asserted against the in-memory fake only, not against PostgreSQL as `docs/CONTRIBUTING.md` §4 "Tests" requires.
*Remediation:* add the two repository integration tests; compile the Pages sources into the test project and add page-handler tests for the HR guard; assert the export contract against PostgreSQL. If a Test Case takes the live-LDAP measure (R001, R006), raise `[DEFERRED — …]` naming that case.

**Implementation Model#F9** — `contained-defect`, **Minor**. SCR-06 does not render the day correction panel the Design Model and the mandatory design input declare: there is no `[Correct day]` control on any row of the month table (the Design Model's topology reaches it as `S6 --> DDAY : [HR AD group] [Correct day]`), the panel is a permanent card below the table whose employee is a free-text input, and it shows no recorded-as-it-stands values. *Remediation:* render the `[Correct day]` control per row and prefill the panel from that row; a departure from the mandatory design input is a Change Request carrying `impact:architectural`.

**Implementation Model#F10** — `observation`, **Info**. The PostgreSQL measures exist but do not run in CI: `PostgresTestDatabase.PrepareAsync` calls `Assert.Skip` when `CUBA_PORTAL_TEST_POSTGRES` is unset, and `.github/workflows/ci.yml` provisions no PostgreSQL service and sets no such variable, so the seven integration cases report Skipped on every run. The test is honest — a measure not taken is never recorded as passed — but no CI run has exercised a store against the database. *Recommendation for the Integrator and the Tester:* provision a PostgreSQL 18 service in the test job and export the variable, so R003, R005 and R004 execute in CI instead of skipping.

#### PR #3 — chore/remove-stray-paths → main

**Disposition: APPROVED** (review 6514958701). Repository maintenance only: the diff deletes two stray paths a malformed commit left on `main` — a file named `files` and a duplicate `github/workflows/ci.yml` — under the approved change request Issue #4. No product code, no test, no use-case realisation; neither path is inside the build tree CI covers, and the real `.github/workflows/ci.yml` is untouched. No finding. The Integrator merges it in the stage it scheduled.

#### Prior findings of this lens — reconciled

Six of the seven findings recorded at the previous hand-off are closed as Resolved; `#F2` persists and is re-recorded above under its own `findingKey`.

| findingKey | Criterion | Severity | Disposition | Evidence of the fix |
|---|---|---|---|---|
| F1 | `design-divergence` | Major | Resolved | six-project divergence now recorded as `[DEFERRED — requires Integrator, Issue #2]` in `src/CubaCorpPortal/CubaCorpPortal.csproj` and `tests/CubaCorpPortal.Tests/CubaCorpPortal.Tests.csproj`, naming the approved change request that ends it |
| F2 | `untested-delivery` | Major | open — re-recorded | PostgreSQL integration tests for three stores and controller entry-point tests landed; `NewsStore`, `CategoryLinkRepository` and the Pages layer remain untested |
| F3 | `design-divergence` | Major | Resolved | controllers CLS-012–CLS-018 under `Controllers/`, boundaries CLS-001–CLS-006 as Razor Pages; routes reach `CorrectAsync`, `OwnMonthAsync` and all four `INewsEditorial` operations |
| F4 | `design-divergence` | Major | Resolved | `PortalAuthenticationExtensions` registers `AddAuthentication` + `AddOpenIdConnect`; `Program.cs` calls `UseAuthentication()`/`UseAuthorization()` with an authenticated-user fallback policy; package 10.0.16 referenced |
| F5 | `contained-defect` | Minor | Resolved | `EditAsync` reads with `ReadPublishedAsync` and refuses an unpublished item; `An_unpublished_item_cannot_be_edited_and_writes_no_audit_row` |
| F6 | `contained-defect` | Minor | Resolved | both category filters refuse an unrecognised value with 400; `NewsController.TryParseCategory` and its tests |
| F7 | `contained-defect` | Minor | Resolved | Design Model §Interface Contracts INT-009 row restated to `inTransaction(work)` over `IPortalSession`, matching `InTransactionAsync` + `Session` |

#### What passed, module by module

Mechanism discipline holds throughout the reworked code: every store access through `IPortalStore`, every clocking write through `IClockDay`, every audited write through `IAuditedWrite` inside the caller's transaction; no controller holds a rule of its own; no identity is taken from a request parameter and no access decision reads the worker category (CON-014); the schema holds CON-001, CON-006, CON-010, CON-012, CON-013, CON-016 and R003 as constraints and indexes, with no delete path on a news item and no update or delete on a clocking row; `ICorporateClock` owns every UTC and Europe/Madrid conversion; the LDAP adapter stays read-only, stateless and uncached (CON-002); the FR-005 export emits the eight columns in order, the Europe/Madrid month boundary, empty-not-zero for a missing clock-out and `HoursWorked` from the recorded instants.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

Findings recorded by this lens at this milestone: **0** — no Critical, no Major, no Minor, no Info. No `record_artifact_finding` call was made, and none is owed: this lens inspected no artifact and no business modeling element exists to carry a defect.

```plantuml
@startuml
title Defect distribution - Business Reviewer lens, LCA milestone, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

package "Critical - 0" {
  class "none" as CRIT <<none>>
}
package "Major - 0" {
  class "none" as MAJ <<none>>
}
package "Minor - 0" {
  class "none" as MIN <<none>>
}
package "Info - 0" {
  class "none" as INF <<none>>
}

class "Business Modeling elements reviewed" as REV <<scope>> {
  elements = 0 - Business Modeling INACTIVE per DC 4
  artifacts inspected = 0 - Work Order assigns none
  inspection lists owed = 0 - none recorded
  findings = 0 Critical, 0 Major, 0 Minor, 0 Info
}

REV --> CRIT : nothing recorded
REV --> MAJ : nothing recorded
REV --> MIN : nothing recorded
REV --> INF : nothing recorded

note bottom of REV
  An empty defect register is the correct output here, not an
  unexercised gate: the discipline it governs produced nothing
  to review because DC 4 records the project as not
  business-process-led. The absence of business sections in the
  Use-Case Model was verified against the artifact, not assumed.
end note
@enduml
```

No finding is re-recorded under a `findingKey`: the ledger carries no finding with `reviewerRole == BusinessReviewer`, at any phase. Findings of the Reviewer, Management Reviewer and Code Reviewer lenses are those lenses' and are not touched here.

## Resolutions and Actions
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Nine prior findings of this lens were open at the start of this milestone, raised at the LCO review. Each was reconciled in the closure state before any new defect was recorded: a defect fixed in the current content is closed by `resolve_artifact_finding` (status Resolved) with the evidence of the correction; a defect that stood would have been re-recorded under its `findingKey`. All nine proved fixed and all nine are Resolved; none was re-recorded.

| Artifact | findingKey | Severity | Disposition | Evidence of the fix |
|---|---|---|---|---|
| Vision | F1 | Minor | Resolved | Features section opens "Volatility is not restated here: the Use-Case Model owns that value"; no Volatility column in the table |
| Risk List | F1 | Minor | Resolved | Risk Classification cites "the IARI risk scale — the baseline the Development Case inherits unchanged"; no DC §9.10 anchor remains |
| Iteration Plan | F1 | Minor | Resolved | Work item 17 and the Test Manager row name the Test Evaluation Summary as produced; E8 binds the risk measures; Change Request wording "once a change request exists" |
| Iteration Plan | F2 | Minor | Resolved | Gantt carries one ordinal tick per iteration; note states no duration in days is claimed; Inception actual carried in tokens and elapsed time |
| Iteration Plan | F3 | Minor | Resolved | The plan declares the confrontation order follows the architectural stage sequence; plan, Risk List and SAD Use-Case View give one order and one rule |
| Iteration Plan | F4 | Minor | Resolved | Evaluation Criteria state "No column states the status of another role's artifact"; readiness restated against the artifacts ("architecture baselined: Yes, on the documents"; "proven: No") |
| Software Architecture Document | F1 | **Major** | Resolved | Logical View names per subsystem the UC it rests on and that UC's volatility; the Use-Case Survey now marks UC-001, UC-003, UC-010 «Volatility: High» — the same three; the rest name the constraint that fixes them |
| Software Architecture Document | F2 | Minor | Resolved | Implementation View names `CubaCorpPortal.sln` as generated by `.github/workflows/ci.yml` at every run; the obsolete `CubaCorp.Portal.sln` is gone |
| Test Evaluation Summary | F1 | **Major** | Resolved | The unsourced 30–50 % figure is gone; the Metrics section states test effort is not sized until a test execution exists to size it from |

```plantuml
@startuml
title Prior findings of the Reviewer lens reconciled at the LCA milestone

hide empty members

object "Vision#F1" as V1
object "Risk List#F1" as R1
object "Iteration Plan#F1" as I1
object "Iteration Plan#F2" as I2
object "Iteration Plan#F3" as I3
object "Iteration Plan#F4" as I4
object "SAD#F1" as S1
object "SAD#F2" as S2
object "Test Evaluation Summary#F1" as T1

package "Resolved - defect fixed in the current content" {
  object "resolved" as RES
}

V1 : Minor — volatility column dropped
R1 : Minor — IARI scale cited directly
I1 : Minor — TES stated as produced
I2 : Minor — ordinal tick, no day count
I3 : Minor — stage-sequence order declared
I4 : Minor — status column removed
S1 : Major — UC-001/003/010 now Volatility High in both artifacts
S2 : Minor — solution name aligned to the CI
T1 : Major — unsourced percentage removed

RES --> V1
RES --> R1
RES --> I1
RES --> I2
RES --> I3
RES --> I4
RES --> S1
RES --> S2
RES --> T1

note bottom
  Total disposed: 9 of 9 — Resolved 9, Deferred 0, Rejected 0, re-recorded 0
  Of these, 2 were Major (SAD#F1, Test Evaluation Summary#F1) — the two Major
  findings the stakeholder directed be fixed and closed in Elaboration.
  No prior finding of this lens remains open.
end note
@enduml
```

#### Actions on the twelve new findings

| Finding | Severity | Criterion | Owner to act | Order |
|---|---|---|---|---|
| Implementation Model#F1 | Major | `exit-criterion-unmet` | Implementer with the Integrator | First — rework PR #1, then open and merge the iteration-close PR so the iteration is delivered |
| Design Model#F1 | Major | `trace-gap` | Designer | Before the Design Model is consumed again — register the `Realizes` edges for CLS-001 – CLS-017 |
| Iteration Plan#F5 | Major | `consumed-defect` | Project Manager | Before Elaboration 2 is planned — put R008 (16, High) first with its avoidance work (Issue #6, Issue #2) |
| Design Model#F2 | Minor | `contained-defect` | Designer | Owner's next turn, after the Major findings |
| Design Model#F3 | Minor | `contained-defect` | Designer | Owner's next turn |
| Design Model#F4 | Minor | `contained-defect` | Designer | Owner's next turn |
| Software Architecture Document#F3 | Minor | `contained-defect` | Software Architect | Owner's next turn |
| Test Evaluation Summary#F2 | Minor | `contained-defect` | Test Manager | Owner's next turn |
| Test Evaluation Summary#F3 | Minor | `contained-defect` | Test Manager | Owner's next turn |
| Development Case#F1 | Minor | `contained-defect` | Process Engineer | Owner's next turn |
| Use-Case Model#F1 | Minor | `contained-defect` | System Analyst | Owner's next turn |
| Iteration Plan#F6 | Minor | `contained-defect` | Project Manager | Owner's next turn |

No Critical finding is open, so no question escalates to the stakeholder by this lens. The three Major findings hold the LCA sanction; the nine Minor findings hold no milestone.

```plantuml
@startuml
title Finding closure state at the LCA review - what this lens closed, what it recorded open

hide empty members

package "Reconciled at this milestone - 9 prior findings of this lens" {
  class "Closed Resolved - 9" as CLOSED <<closure>> {
    vision = Vision#F1
    riskList = Risk List#F1
    plan = Iteration Plan#F1, #F2, #F3, #F4
    sad = Software Architecture Document#F1 (Major), #F2
    test = Test Evaluation Summary#F1 (Major)
  }
}

package "Recorded open at this milestone - 12 new findings" {
  class "Open Major - 3" as OPEN1 <<open>> {
    impl = Implementation Model#F1 exit-criterion-unmet
    dm = Design Model#F1 trace-gap
    plan = Iteration Plan#F5 consumed-defect
  }
  class "Open Minor - 9" as OPEN2 <<open>> {
    dm = Design Model#F2, #F3, #F4
    sad = Software Architecture Document#F3
    test = Test Evaluation Summary#F2, #F3
    dc = Development Case#F1
    ucm = Use-Case Model#F1
    plan = Iteration Plan#F6
  }
}

CLOSED --> OPEN1 : closure precedes recording
OPEN1 --> OPEN2 : a Minor holds no milestone, a Major does

note bottom of OPEN1
  A Major finding of a milestone review is not sanctioned while it
  stands. The three Major findings of this lens hold the LCA.
  No Critical finding was recorded, so nothing escalates.
end note
@enduml
```

#### Actions on the fourteen new findings

| Finding | Severity | Criterion | Owner to act | Order |
|---|---|---|---|---|
| Implementation Model#F1 | Major | `exit-criterion-unmet` | Implementer with the Integrator | First — rework PR #1, then open and merge the iteration-close PR so the iteration is delivered |
| Design Model#F1 | Major | `trace-gap` | Designer | Before the Design Model is consumed again — register the `Realizes` edges for CLS-001 – CLS-017 |
| Iteration Plan#F5 | Major | `consumed-defect` | Project Manager | Before Elaboration 2 is planned — put R008 (16, High) first with its avoidance work (Issue #6, Issue #2) |
| Design Model#F2 | Minor | `contained-defect` | Designer | Owner's next turn, after the Major findings |
| Design Model#F3 | Minor | `contained-defect` | Designer | Owner's next turn |
| Design Model#F4 | Minor | `contained-defect` | Designer | Owner's next turn |
| Software Architecture Document#F3 | Minor | `contained-defect` | Software Architect | Owner's next turn |
| Software Architecture Document#F4 | Minor | `contained-defect` | Software Architect | Owner's next turn — cite the Risk List instead of repeating the count of High risks |
| Test Case#F1 | Minor | `contained-defect` | Test Designer | Owner's next turn — cite the Risk List instead of repeating the count of High risks |
| Test Evaluation Summary#F2 | Minor | `contained-defect` | Test Manager | Owner's next turn |
| Test Evaluation Summary#F3 | Minor | `contained-defect` | Test Manager | Owner's next turn |
| Development Case#F1 | Minor | `contained-defect` | Process Engineer | Owner's next turn |
| Use-Case Model#F1 | Minor | `contained-defect` | System Analyst | Owner's next turn |
| Iteration Plan#F6 | Minor | `contained-defect` | Project Manager | Owner's next turn |

No Critical finding is open, so no question escalates to the stakeholder by this lens. The three Major findings hold the LCA sanction; the eleven Minor findings hold no milestone.

```plantuml
@startuml
title Finding closure state at the LCA review - what this lens closed, what it recorded open

hide empty members

package "Reconciled at this milestone - 9 prior findings of this lens" {
  class "Closed Resolved - 9" as CLOSED <<closure>> {
    vision = Vision#F1
    riskList = Risk List#F1
    plan = Iteration Plan#F1, #F2, #F3, #F4
    sad = Software Architecture Document#F1 (Major), #F2
    test = Test Evaluation Summary#F1 (Major)
  }
}

package "Recorded open at this milestone - 14 new findings" {
  class "Open Major - 3" as OPEN1 <<open>> {
    impl = Implementation Model#F1 exit-criterion-unmet
    dm = Design Model#F1 trace-gap
    plan = Iteration Plan#F5 consumed-defect
  }
  class "Open Minor - 11" as OPEN2 <<open>> {
    dm = Design Model#F2, #F3, #F4
    sad = Software Architecture Document#F3, #F4
    testCase = Test Case#F1
    test = Test Evaluation Summary#F2, #F3
    dc = Development Case#F1
    ucm = Use-Case Model#F1
    plan = Iteration Plan#F6
  }
}

CLOSED --> OPEN1 : closure precedes recording
OPEN1 --> OPEN2 : a Minor holds no milestone, a Major does

note bottom of OPEN1
  A Major finding of a milestone review is not sanctioned while it
  stands. The three Major findings of this lens hold the LCA.
  No Critical finding was recorded, so nothing escalates.
end note

note bottom of OPEN2
  Two of the eleven Minors (SAD#F4, Test Case#F1) were recorded in the
  moderation round: both repeat a count of High risks from the Risk
  List as one where the Risk List carries two (R008 16, R003 15).
end note
@enduml
```

#### Actions on the new findings

| Finding | Severity | Criterion | Owner to act | Order |
|---|---|---|---|---|
| Implementation Model#F1 | Major | `exit-criterion-unmet` | Implementer with the Integrator | First — rework PR #1, then open and merge the iteration-close PR so the iteration is delivered |
| Design Model#F1 | Major | `trace-gap` | Designer | Before the Design Model is consumed again — register the `Realizes` edges for CLS-001 – CLS-017 |
| Iteration Plan#F5 | Major | `consumed-defect` | Project Manager | Before Elaboration 2 is planned — put R008 (16, High) first with its avoidance work (Issue #6, Issue #2) |
| Design Model#F2 | Minor | `contained-defect` | Designer | Owner's next turn, after the Major findings |
| Design Model#F3 | Minor | `contained-defect` | Designer | Owner's next turn |
| Design Model#F4 | Minor | `contained-defect` | Designer | Owner's next turn |
| Software Architecture Document#F3 | Minor | `contained-defect` | Software Architect | Owner's next turn |
| Software Architecture Document#F4 | Minor | `contained-defect` | Software Architect | Owner's next turn — cite the Risk List instead of repeating the count of High risks |
| Test Case#F1 | Minor | `contained-defect` | Test Designer | Owner's next turn — cite the Risk List instead of repeating the count of High risks |
| Test Evaluation Summary#F2 | Minor | `contained-defect` | Test Manager | Owner's next turn — add Issue #6 (`severity:blocker`) to Defects and Incidents |
| Test Evaluation Summary#F3 | Minor | `contained-defect` | Test Manager | Owner's next turn — restate the CI evidence against run 51941776330 / db667416 |
| Test Evaluation Summary#F4 | Minor | `contained-defect` | Test Manager | Owner's next turn — cite the Risk List instead of repeating the count of High risks, and give R008 (16, High) its row in the Testing risks table |
| Development Case#F1 | Minor | `contained-defect` | Process Engineer | Owner's next turn |
| Use-Case Model#F1 | Minor | `contained-defect` | System Analyst | Owner's next turn |
| Iteration Plan#F6 | Minor | `contained-defect` | Project Manager | Owner's next turn |

No Critical finding is open, so no question escalates to the stakeholder by this lens. The three Major findings hold the LCA sanction; the twelve Minor findings hold no milestone.

```plantuml
@startuml
title Finding closure state at the LCA review - what this lens closed, what it recorded open

hide empty members

package "Reconciled at this milestone - 9 prior findings of this lens" {
  class "Closed Resolved - 9" as CLOSED <<closure>> {
    vision = Vision#F1
    riskList = Risk List#F1
    plan = Iteration Plan#F1, #F2, #F3, #F4
    sad = Software Architecture Document#F1 (Major), #F2
    test = Test Evaluation Summary#F1 (Major)
  }
}

package "Recorded open at this milestone - 15 new findings" {
  class "Open Major - 3" as OPEN1 <<open>> {
    impl = Implementation Model#F1 exit-criterion-unmet
    dm = Design Model#F1 trace-gap
    plan = Iteration Plan#F5 consumed-defect
  }
  class "Open Minor - 12" as OPEN2 <<open>> {
    dm = Design Model#F2, #F3, #F4
    sad = Software Architecture Document#F3, #F4
    testCase = Test Case#F1
    test = Test Evaluation Summary#F2, #F3, #F4
    dc = Development Case#F1
    ucm = Use-Case Model#F1
    plan = Iteration Plan#F6
  }
}

CLOSED --> OPEN1 : closure precedes recording
OPEN1 --> OPEN2 : a Minor holds no milestone, a Major does

note bottom of OPEN1
  A Major finding of a milestone review is not sanctioned while it
  stands. The three Major findings of this lens hold the LCA.
  No Critical finding was recorded, so nothing escalates.
end note

note bottom of OPEN2
  Three of the twelve Minors (SAD#F4, Test Case#F1, Test Evaluation
  Summary#F4) were recorded in the moderation round: each repeats a count
  of High risks from the Risk List as one where the Risk List carries two
  - R008 (16) and R003 (15).
end note
@enduml
```

### Management Reviewer lens
<!-- review: Elaboration I1 -->

#### Risk retirement — verified against the IARI scale

The risk-retirement question at LCA is binary: have the high-magnitude risks been retired by evidence? The answer at Elaboration 1 is no. Every one of the five architecture measures is recorded **not taken** in the Test Evaluation Summary, and the Risk List raises R008 (P4 × I4 = 16, High) at this close. No risk moved down; one was added above all others.

```plantuml
@startuml
title Risk retirement state machine - magnitude transitions from Inception to Elaboration 1 close

hide empty members
skinparam classAttributeIconSize 0

state "Inception 1 close" as INCEPT
state "Elaboration 1 close" as ELAB1
state "Elaboration 2 - the remedy" as ELAB2

INCEPT : R003 15 High - avoid, Designer, Design Model
INCEPT : R005 10 Significant - avoid, Designer
INCEPT : R001 9 Significant - accept, STK-003 grant
INCEPT : R004 9 Significant - avoid, Designer
INCEPT : R006 9 Significant - avoid, Software Architect
INCEPT : R007 8 Moderate - accept, human gate
INCEPT : R002 6 Moderate - accept, STK-003 grant
INCEPT : no measure exists to retire a risk

ELAB1 : R008 16 High - RAISED HERE, avoid
ELAB1 : R003 15 High - design fixed, MEASURE NOT TAKEN
ELAB1 : R005 10 Significant - design fixed, MEASURE NOT TAKEN
ELAB1 : R001 9 Significant - design fixed, MEASURE NOT TAKEN
ELAB1 : R004 9 Significant - design fixed, MEASURE NOT TAKEN
ELAB1 : R006 9 Significant - design fixed, MEASURE NOT TAKEN
ELAB1 : R007 8 Moderate - LCO gate answered, LCA not reached
ELAB1 : R002 6 Moderate - no release, not measurable
ELAB1 : 0 of 5 measures taken - NO RISK MOVED

ELAB2 : R008 avoided first - Issue #6 (Implementer),
ELAB2 : Issue #2 (Integrator), then the five measures
ELAB2 : R003, R006, R001, R004, R005 re-scored on
ELAB2 : the recorded measure and on nothing else

INCEPT --> ELAB1 : Elaboration 1 confronts the causes at design level
ELAB1 --> ELAB2 : the rework and the measure it re-opens
ELAB1 --> ELAB1 : a mechanism named is not a risk retired

note right of ELAB1
  A risk is re-scored on its measure and on nothing else.
  Every one of the five architecture measures is recorded
  NOT TAKEN in the Test Evaluation Summary: no product
  path reaches the mechanism under test
  (Implementation Model#F3, #F4) and the store and the
  entry points carry no test (#F2).
  R008 is the only movement: raised at this close at
  P4 x I4 = 16, High, highest exposure in the List.
end note

note bottom of ELAB2
  The LCA gate turns on this transition. A Risk List whose
  top risks have not moved since Inception is the signal this
  review is required to act on: no sanction while 0 of 5
  measures are taken.
end note
@enduml
```

| Risk | Exposure | Magnitude | Trend since Inception | Evidence |
|---|---|---|---|---|
| R008 | P4 × I4 = 16 | High | raised at this close | 0 of 5 measures taken; the rework consumes Elaboration 2 |
| R003 | P3 × I5 = 15 | High | unchanged | design fixed (CLS-022, `ux_clocking_press`); measure not taken (Implementation Model#F3, #F4) |
| R005 | P2 × I5 = 10 | Significant | unchanged | audited-write mechanism fixed (CLS-035, INT-007); measure not taken (#F2, #F3) |
| R001 | P3 × I3 = 9 | Significant | unchanged | live read path designed (CLS-031); never exercised against the three offices |
| R004 | P3 × I3 = 9 | Significant | unchanged | export contract fixed (CLS-025, INT-010); measure not taken (#F3) |
| R006 | P3 × I3 = 9 | Significant | unchanged | read path designed; path never measured |
| R007 | P2 × I4 = 8 | Moderate | LCO gate answered | LCA gate not reached; ceiling stays 14 days |
| R002 | P3 × I2 = 6 | Moderate | not measurable | no release exists |

No High or Significant risk was accepted without a grant: R001 and R002 cite the Riskpolicy grant recorded for STK-003; R008 and R003 are avoided, so no grant is asked.

#### Project health — four axes

```plantuml
@startuml
title Project health scorecard - four axes, Management Reviewer lens, LCA milestone, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

package "Scope - GREEN" {
  class "Scope" as SCOPE <<axis>> {
    status = Green
    evidence = 11 declared FR realised 1:1 by UC-001..UC-011
    evidence = 16 CON, 4 NFR, 3 BG carried; no element outside declared scope
    evidence = no scope cut or deferred against a box
    finding = none
  }
}

package "Schedule - RED" {
  class "Schedule" as SCHED <<axis>> {
    status = Red
    evidence = R008 P4 x I4 = 16 High raised at this close
    evidence = LCA slips to an iteration the phase did not plan
    evidence = 0 of 5 architecture measures taken; no baseline tagged
    finding = Iteration Plan#F4 Major (next-iteration boundary omits R008)
  }
}

package "Cost - AMBER" {
  class "Cost" as COST <<axis>> {
    status = Amber
    evidence = no token budget declared - no box, no cut
    evidence = measured actual 64,100,372 tokens, 3:22:40 agent time
    evidence = 2.7x the forecast floor of 23,546,362 tokens
    finding = Iteration Assessment#F1 Minor (Inception actual restated wrongly)
  }
}

package "Quality - RED" {
  class "Quality" as QUAL <<axis>> {
    status = Red
    evidence = 0 of 5 architecture measures taken; 55 TC Blocked
    evidence = PR #1 CHANGES_REQUESTED - 4 Major, 3 Minor (Code Reviewer lens)
    evidence = no OIDC handler - the product serves no request
    finding = 4 Major on Implementation Model, 2 Major of the Reviewer lens
  }
}

package "The verdict these four axes force" {
  class "Recommendation" as RECO <<verdict>> {
    verdict = NO-GO - the LCA is not sanctioned at Elaboration 1
    path = Elaboration iterates (Elaboration 2)
    remedy = the rework (Issue #6, Issue #2), then the five measures
    sanction = none asked of the stakeholder at this review
  }
}

SCOPE --> RECO : one of four green - not a green project
SCHED --> RECO : red
COST --> RECO : amber
QUAL --> RECO : red

note bottom
  A project green on three axes and red on one is not a green project;
  here it is green on one, amber on one and red on two. The two red axes
  are the milestone's own exit criteria: the architecture is baselined on
  the documents and is neither executable nor proven.
  No Critical finding is open, so nothing is put to the stakeholder at
  this review; the Review Coordinator moderates first.
end note
@enduml
```

| Axis | Verdict | Evidence |
|---|---|---|
| Scope | Green | Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; no element outside the declared scope; no scope cut or deferred against a box |
| Schedule | Red | R008 (P4 × I4 = 16, High) raised at this close: the LCA slips to an iteration the phase did not plan. 0 of 5 architecture measures taken; no baseline tagged; Iteration Plan#F4 Major open |
| Cost | Amber | No token budget declared — no box, no cut. Measured actual 64,100,372 tokens and 3:22:40 of agent time against the 23,546,362-token forecast floor; the Iteration Assessment's Inception figure is wrong (Iteration Assessment#F1) |
| Quality | Red | 0 of 5 architecture measures taken, 55 test cases Blocked, PR #1 CHANGES_REQUESTED with four Major findings of the Code Reviewer lens, no OIDC handler in the running product; two Major findings of the Reviewer lens open (SAD#F1, Test Evaluation Summary#F1) |

Cost is amber, not red: the spend rose without a declared budget being exceeded, because none is declared. Schedule and quality are red, and they are the two axes the LCA milestone turns on.

#### Resolutions and actions — findings of this lens closed this round

Five findings of this lens carried from the LCO milestone were closed as **Resolved** through `resolve_artifact_finding`, each against the artifact content as it now stands.

| Artifact | Finding | Resolution | Where the correction was verified |
|---|---|---|---|
| Vision | #F1 (Minor) | Resolved | "## Features" opens "Volatility is not restated here: the Use-Case Model owns that value"; no Volatility column in the table or the wbs |
| Risk List | #F1 (Minor) | Resolved | "## Risk Classification" cites the IARI risk scale directly; the DC §9.10 anchor is gone from prose and diagram |
| Iteration Plan | #F1 (Minor) | Resolved | Evaluation Criteria states no column states another role's artifact status; work item 17 and the Resources row name the Test Evaluation Summary as produced; E8 is the risk-measures criterion |
| Iteration Plan | #F2 (Minor) | Resolved | Current iteration plan declares the confrontation order follows the architectural stage sequence; Risk List gives the same rule and sequence |
| Iteration Plan | #F3 (Minor) | Resolved | The gantt carries ordinal markers only; its note states no duration in days, weeks or person-anything is claimed |

#### Actions this review places on the owners

| Action | Owner | Finding it answers |
|---|---|---|
| Restate "Next iteration plan" so R008 opens Elaboration 2 with Issue #6 and Issue #2, then the five measures in the confrontation order | Project Manager | Iteration Plan#F4 |
| Restate the "Is anything blocking?" row of the LCA readiness assessment against Issue #6, the smoke gate Fail and the Test Evaluation Summary | Project Manager | Iteration Plan#F5 |
| Restate the Inception measurement block to the recorded actual (23,546,362 tokens, 1.1 h, 18 agent runs, 10 artifacts, 10.0 h queue) | Project Manager | Iteration Assessment#F1 |
| Close the two Major findings this milestone leaves open — Software Architecture Document#F1 and Test Evaluation Summary#F1 — by the Reviewer lens that recorded them; the defects are corrected in the artifacts' content | Reviewer | E9 |
| Rework PR #1 against Implementation Model#F1 – #F4 — wire the OIDC client CON-003 provides, expose the entry points the Design Model names, restore the six-project layout, ship the store and entry-point tests | Implementer, Integrator | Implementation Model#F1 – #F4 |
| Merge the iteration-close PR and tag the baseline once PR #1 is approved, then run the Architecture Baseline Gate and the five measures | Integrator, Software Architect, Tester | E3, E7, E8 |

No action cuts or defers declared scope. The remedy for R008 is Elaboration 2, and a third Elaboration iteration if the measures are still not taken — never agent parallelism and never a scope cut.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

Moderation of the LCA milestone review, round 3 of at most 3 — closed. This block records the moderation only: no finding is recorded, closed or re-worded here, and no inspection is recorded here.

#### Concerns raised in this round

| Concern | Lens | Artifact | Kind | The quote it rests on | Place | Owner set against |
|---|---|---|---|---|---|---|
| 3 | Reviewer | Test Evaluation Summary | `CopiesMatchTheirOwner` | "UC-001, COMP-002, the one High risk)" | §Conclusions — the paragraph naming the order the measures enter Elaboration 2 | Risk List |

The Risk List carries two High risks at this milestone — R008 (P4 × I4 = 16, raised at the Elaboration 1 close and heading its Scoring record) and R003 (P3 × I5 = 15). The Test Evaluation Summary repeats the count as one, and its "Testing risks" table enumerates R002 and R007 as confronted by no test while naming no R008. `IARI-COPY` was answered Pass on evidence drawn from the Use-Case Survey's volatility column and the Test Case verdict tally — neither of which is the Risk List, which owns the score.

| Concern | Status |
|---|---|
| 3 | raised — awaiting the Reviewer lens's answer |

```plantuml
@startuml
title LCA review moderation - round 2 of at most 3, Elaboration iteration 1

hide empty methods

[*] --> R1
state "Round 1 - OPEN" as R1
state "Round 1 - answered, both upheld" as R1A
state "Round 2 - OPEN" as R2
state "Round 2 - answered" as R2A

R1 --> R1A : 2 concerns on the Reviewer lens\nSoftware Architecture Document#F4, Test Case#F1\nboth inspections recorded again, IARI-COPY Fail
R1A --> R2 : the Test Evaluation Summary repeats\nthe count of High risks as one
R2 --> R2A : the lens answers concern 3 -\nupheld with the finding it records,\nor dismissed with its reason
R2A --> [*]

note bottom of R1
  2 concerns of round 1: both upheld, 0 dismissed,\n0 left without an answer.
end note

note bottom of R2
  24 findings open - 0 Critical, 8 Major, 16 Minor.
  No Critical: nothing escalates to the stakeholder.
  Eight Major findings hold the LCA sanction.
end note
@enduml
```

#### Concerns answered from an earlier round

| Concern | Lens | Artifact | Kind | The quote it rested on | Answer |
|---|---|---|---|---|---|
| 1 | Reviewer | Software Architecture Document | `CopiesMatchTheirOwner` | "R003 is the one High risk (P3 × I5 = 15)" | Upheld — `Software Architecture Document#F4` recorded; the inspection recorded again with `IARI-COPY` failing |
| 2 | Reviewer | Test Case | `CopiesMatchTheirOwner` | "No gap sits at exposure 15, 12 or 11: every idea of the one High risk carries a registered case." | Upheld — `Test Case#F1` recorded; the inspection recorded again with `IARI-COPY` failing |

Both concerns of round 1 were resolved by the Reviewer lens upholding them: 2 upheld, 0 dismissed, 0 without an answer. The two findings they produced are open in the ledger, each a Minor of the `contained-defect` criterion.

#### Concerns still unanswered after the second call

None. Concern 3 has been raised once; a concern still without an answer after its second call leaves the review unsatisfactory, and the phase iterates without asking the stakeholder.

#### What holds without a concern

| Verification | Outcome |
|---|---|
| Every `Fail` verdict names the finding that carries it | Each `Fail` verdict of the two inspecting lenses names its `findingKey`; no `Fail` verdict stands without a finding |
| Every `NotApplicable` verdict rests on a recorded artifact fact | 16 points: 9 `BIZ-` points of the Use-Case Model (Business Modeling INACTIVE), 2 capsule points (`real-time-system = false`), `RSK-RETIRED`, `ITP-ACCEPTANCE` (no `AC-NNN` declared), 3 `CRQ-` points not yet applicable |
| Every open finding holds against the artifact text and the trace graph | 25 open records checked; none is shown false by its artifact |
| `model_get_upstream(CLS-001)`, `model_get_upstream(CLS-012)` | No trace links returned — `Design Model#F1` holds |
| `read_artifact(Iteration Plan)` — "Next iteration plan" | The row "Risk confronted first" still opens on R003 and names no R008 — `Iteration Plan#F5` (Reviewer) and `#F4` (Management Reviewer) hold |
| `read_artifact(Iteration Plan)` — LCA readiness assessment | "Is anything blocking? | No known blocker" still stands against Issue #6 — `Iteration Plan#F6` (Reviewer) and `#F5` (Management Reviewer) hold |
| The lens with nothing to inspect recorded that, not a verdict | Business Reviewer — Business Modeling INACTIVE, 0 inspections, 0 findings, did not evaluate this review |
| An artifact due at this milestone and not registered | None — 11 artifacts inspected by the Reviewer lens, 3 by the Management Reviewer lens, the Implementation Model carried by the Code Reviewer lens |

#### Finding closure at this round

None. No finding open at this milestone carries a resolution object; closure is the recording lens's act and this moderation neither records nor closes one.

#### Escalation state

| Escalation item | This round |
|---|---|
| Open Critical findings escalated to the stakeholder | 0 — no Critical finding exists in this phase |
| Findings overdue against a deadline | 0 — no finding carries a deadline; this round sets none |
| Non-compliance with review procedure | None — Reviewer 11 of 11 assigned artifacts, Management Reviewer 3 of 3, every point of every list answered |
| Concerns still unanswered after the second call | 0 — all three concerns are answered |

#### What the process does next

The review is moderated satisfactory and no Critical finding is open. The Management Reviewer asks the stakeholder, once, whether they confirm what the milestone reviews and sanction advancing; that question is the Management Reviewer's to put. Eight Major findings are open at this milestone, and a Major finding holds the milestone while it stands: the LCA is not sanctioned at Elaboration 1 and Elaboration iterates. The Major findings are their owners' rework in their next turn, and each is closed by the lens that recorded it.

#### Concerns raised by this moderation — all three answered, all three upheld

| # | Round | Lens | Artifact | Kind | The quote it rests on | Place | Owner set against | Answer |
|---|---|---|---|---|---|---|---|---|
| 1 | 1 | Reviewer | Software Architecture Document | `CopiesMatchTheirOwner` | "R003 is the one High risk (P3 × I5 = 15)" | §Architectural Goals and Constraints — the ADR on the retried clocking press | Risk List | Upheld — `Software Architecture Document#F4`; the inspection recorded again with `IARI-COPY` failing |
| 2 | 1 | Reviewer | Test Case | `CopiesMatchTheirOwner` | "No gap sits at exposure 15, 12 or 11: every idea of the one High risk carries a registered case." | §Test Case Catalog — the coverage map legend note | Risk List | Upheld — `Test Case#F1`; the inspection recorded again with `IARI-COPY` failing |
| 3 | 2 | Reviewer | Test Evaluation Summary | `CopiesMatchTheirOwner` | "UC-001, COMP-002, the one High risk)" | §Conclusions — the paragraph naming the order the measures enter Elaboration 2 | Risk List | Upheld — `Test Evaluation Summary#F4`; the inspection recorded again with `IARI-COPY` failing |

3 raised — 3 upheld, 0 dismissed, 0 left without an answer. Each concern rested on the fact that the Risk List — the artifact that owns the risk scores — carries two High risks at this milestone: R008 (P4 × I4 = 16, raised at the Elaboration 1 close and heading its Scoring record) and R003 (P3 × I5 = 15). Each of the three artifacts repeated the count as one, and each had answered `IARI-COPY` Pass on evidence that did not reach the Risk List.

```plantuml
@startuml
title Concern lifecycle - the moderation of the LCA review, three concerns, all answered

hide empty methods

[*] --> Raised
state "Raised" as Raised
Raised : quote copied character for character
Raised : from the artifact it names
Raised : the declaring artifact set against it
Raised --> Answered : the lens called
state "Answered" as Answered
Answered : answer_inspection_concern
Answered --> Upheld : the verdict does not hold
Answered --> Dismissed : the lens gives its reason
state "Upheld" as Upheld
Upheld : the lens records the finding
Upheld : the inspection is recorded again
Upheld --> [*]
Dismissed --> [*]

note bottom
  1 - Software Architecture Document, CopiesMatchTheirOwner, upheld
      - Software Architecture Document#F4
  2 - Test Case, CopiesMatchTheirOwner, upheld
      - Test Case#F1
  3 - Test Evaluation Summary, CopiesMatchTheirOwner, upheld
      - Test Evaluation Summary#F4
  3 raised - 3 upheld - 0 dismissed - 0 left without an answer
end note
@enduml
```

#### Concerns raised in this closing round

None. Each executed lens's inspected artifacts were read again against the verdicts recorded on them — the Reviewer lens's eleven and the Management Reviewer lens's three — and no Pass or NotApplicable verdict read this round is defeated by the artifact's own text, no artifact contradicts one that declares an element it cites, no repeated value differs from the one its owner gives, and no open finding is shown false. The review is therefore moderated satisfactory.

### Code Reviewer lens
<!-- review: Elaboration I2 -->

Closure of this lens's prior findings preceded the recording of the four findings of this hand-off: six were closed as Resolved through `resolve_artifact_finding`, one (`#F2`) was left open and re-recorded under its own `findingKey`. Findings of the other lenses are not touched here — each is closed only by the lens that recorded it.

```plantuml
@startuml
title Finding closure state - Code Reviewer lens, Elaboration iteration 2

hide empty members

package "Prior findings of this lens - 7, reconciled" {
  class "Closed Resolved - 6" as CLOSED <<closure>> {
    f1 = Implementation Model#F1 design-divergence
    f1 = now DEFERRED under Issue #2
    f3 = Implementation Model#F3 design-divergence
    f4 = Implementation Model#F4 design-divergence
    f5 = Implementation Model#F5 contained-defect
    f6 = Implementation Model#F6 contained-defect
    f7 = Implementation Model#F7 contained-defect
  }
  class "Left open - 1, re-recorded" as OPEN <<open>> {
    f2 = Implementation Model#F2 untested-delivery
    f2 = same findingKey, occurrence count risen
  }
}

package "Recorded at this hand-off - 4" {
  class "Major - 2" as NEW1 <<Major>> {
    f2 = untested-delivery (persisting)
    f8 = design-divergence (new)
  }
  class "Minor - 1, Info - 1" as NEW2 <<minor>> {
    f9 = contained-defect
    f10 = observation
  }
}

CLOSED --> NEW1 : closure precedes recording
OPEN --> NEW1 : re-recorded under its findingKey
NEW1 --> NEW2 : a Major holds PR #1, a Minor does not

note bottom
  7 reconciled: 6 Resolved, 1 left open and re-recorded.
  4 findings stand on the Implementation Model: 0 Critical,
  2 Major, 1 Minor, 1 Info.
  PR #1 CHANGES REQUESTED (review 6514958609); PR #3 APPROVED.
  No Critical finding is open, so nothing escalates.
end note
@enduml
```

| Finding | Severity | Criterion | Owner to act | Order |
|---|---|---|---|---|
| Implementation Model#F8 | Major | `design-divergence` | Implementer | First — the press key of R003 must reach the product path: the clocking card generates and posts the `pressId` and `OnPostPressAsync` passes it unchanged |
| Implementation Model#F2 | Major | `untested-delivery` | Implementer | Second — the `NewsStore` and `CategoryLinkRepository` integration tests, the Pages layer compiled into the test project with page-handler guard tests, and the export contract asserted against PostgreSQL |
| Implementation Model#F9 | Minor | `contained-defect` | Implementer | In the owner's next turn, after the two Major findings — the `[Correct day]` control per row and the panel prefilled from it |
| Implementation Model#F10 | Info | `observation` | Integrator, Tester | Provision PostgreSQL 18 in the CI test job and export `CUBA_PORTAL_TEST_POSTGRES` so the measures execute instead of skipping |

The deferral of `Implementation Model#F1` is tracked by the approved change request Issue #2 (the idempotent solution sync, assigned to the Integrator); the `[DEFERRED — …]` marker in both csproj files names it and stands until it lands.

No action cuts or defers declared scope: the clocking retry of the Scope Statement is built, not deferred — `Implementation Model#F8` records that it is not there yet.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

No prior finding of this lens is open and none was closed at this milestone: `read_artifact_findings` returns no entry with `reviewerRole == BusinessReviewer`. The Business Reviewer lens has taken no closure step, and the Inception INACTIVE disposition is sustained, not re-issued as a finding.

| Action this lens leaves for another role | Owner | Reason |
|---|---|---|
| None | — | No business modeling element exists that any role builds on, so no derivation gap can be named for the Requirements discipline. System use case derivation runs from the declared requirements through UC-001 – UC-011, not through a business model |

```plantuml
@startuml
title Finding closure state - Business Reviewer lens, LCA milestone, Elaboration iteration 1

hide empty members

package "Prior findings of this lens" {
  class "Open before this milestone - 0" as PRIOR <<none>> {
    ledger = no finding with reviewerRole BusinessReviewer
    atAnyPhase = verified by read_artifact_findings
  }
}
package "Closure at this milestone" {
  class "Resolved - 0" as RES <<none>>
  class "Deferred - 0" as DEF <<none>>
  class "Rejected - 0" as REJ <<none>>
  class "Re-recorded under findingKey - 0" as RER <<none>>
}
package "This milestone" {
  class "New findings - 0" as NEW <<none>> {
    record_artifact_finding calls = 0
    resolve_artifact_finding calls = 0
    record_artifact_inspection calls = 0
  }
}

PRIOR --> RES : nothing to close
PRIOR --> DEF : nothing to defer
PRIOR --> REJ : nothing to reject
PRIOR --> RER : nothing to re-record
NEW --> PRIOR : nothing added

note bottom
  The closure state is empty because the lens has never raised a
  finding: Business Modeling has been INACTIVE since the classification
  was recorded. Findings of the other lenses stay open on their own
  ledgers and are not affected by this block.
end note
@enduml
```

## Disposition
### Reviewer lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Approved with Changes — the LCA milestone is NOT achieved.** No Critical finding; three Major findings open (Implementation Model#F1, Design Model#F1, Iteration Plan#F5) and twelve Minor findings; nine prior findings of this lens closed as Resolved.

| Question the LCA asks of the technical lens | Verdict |
|---|---|
| Is the architecture baseline sound and consistent with the Use-Case Model? | Yes — nine elements, ten interface contracts, six ADRs, every boundary an interface; the three High use cases (UC-001, UC-003, UC-010) now agree between the Use-Case Model and the SAD (SAD#F1 closed) |
| Does every subsystem map to a «Volatility: High» use case? | Yes — COMP-002 on UC-001, COMP-003 on UC-003, COMP-005 on UC-010; the remaining elements name the declared constraint that fixes them |
| Does the design realize all eleven declared use cases? | Yes — 19 analysis classes, 39 design classes, ten interface contracts with preconditions and postconditions, four stored records; the Realizes edges for the boundary/controller layer are declared but not in the tree (Design Model#F1) |
| Are the architecture measures taken? | No — 0 of 5. `iteration/E1` is identical to `main`; PR #1 is CHANGES_REQUESTED; Issue #6 is a `severity:blocker` defect; 55 of 55 test cases Blocked |
| Is the iteration delivered? | No — no iteration-close PR was opened for `iteration/E1` (Implementation Model#F1, Issue #5); no baseline tagged |
| Are the significant risks retired? | No — R003, R005, R004, R006, R001 stay open at the score they held; R008 (16, High) raised at this close; the Elaboration 2 boundary omits R008 (Iteration Plan#F5) |
| Is the trace chain intact? | Yes on the Use-Case Model, the SAD, the Risk List, the Test Case; one gap on the Design Model (Design Model#F1) |
| Does every artifact due at this milestone exist and carry its inspection? | Yes — 11 of 11 inspected; no artifact due and not registered |
| Is the LCA milestone achieved? | Not by this lens — three Major findings are open and hold the sanction |

```plantuml
@startuml
title LCA technical lens disposition - the milestone gate and what stands in front of it

hide empty members
skinparam classAttributeIconSize 0

package "LCA technical lens verdict" {
  class "Approved with Changes" as V <<verdict>> {
    critical = 0
    major = 3 open
    minor = 12 open
    prior = 9 closed as Resolved
    milestone = NOT achieved
  }
}

package "What holds the LCA sanction - 3 Major findings" {
  class "Implementation Model#F1\ncriterion exit-criterion-unmet" as M1 <<Major>> {
    defect = no iteration-close PR for iteration/E1
    effect = the iteration is not delivered
    effect = no baseline tagged; 0 of 5 measures taken
    owner = Implementer with the Integrator
  }
  class "Design Model#F1\ncriterion trace-gap" as M2 <<Major>> {
    defect = Realizes rows for CLS-001..CLS-017 absent from the tree
    effect = the web-surface layer hangs under no use case
    owner = Designer
  }
  class "Iteration Plan#F5\ncriterion consumed-defect" as M3 <<Major>> {
    defect = Elaboration 2 boundary omits R008 (16, High)
    effect = the next plan starts without the top risk
    owner = Project Manager
  }
}

package "What does not hold the milestone" {
  class "12 Minor findings" as MINOR <<Minor>> {
    design = Design Model#F2, #F3, #F4
    sad = Software Architecture Document#F3, #F4
    testCase = Test Case#F1
    test = Test Evaluation Summary#F2, #F3, #F4
    tailoring = Development Case#F1
    useCase = Use-Case Model#F1
    plan = Iteration Plan#F6
    effect = owner's next turn, after Critical and Major
  }
  class "Clean artifacts" as CLEAN <<clean>> {
    clean = Supplementary Specification, Vision,
    clean = Risk List, Change Request
    scm = PR #1 in-flight, in scope, not flagged
    scm = PR #3 repository maintenance, left open to Elaboration 2
    scm = no scm-phase-discipline violation
  }
}

M1 --> V : holds
M2 --> V : holds
M3 --> V : holds
MINOR --> V : does not hold
CLEAN --> V : no finding

note bottom of V
  This lens gives no verdict to a pull request: the iteration-close PR
  is the Software Architect's to gate, the Integrator delivers it, and
  the sanction to proceed is the Management Reviewer's with the
  stakeholder. The milestone is not marked achieved here.
end note
@enduml
```

| Finding | Severity | Disposition at this milestone |
|---|---|---|
| Vision#F1, Risk List#F1, Iteration Plan#F1–#F4, Software Architecture Document#F1–#F2, Test Evaluation Summary#F1 | Major 2, Minor 7 | closed by this lens — Resolved 9 |
| Implementation Model#F1, Design Model#F1, Iteration Plan#F5 | Major 3 | open |
| Design Model#F2–#F4, SAD#F3–#F4, Test Case#F1, Test Evaluation Summary#F2–#F4, Development Case#F1, Use-Case Model#F1, Iteration Plan#F6 | Minor 12 | open |

Findings closed by this lens at this milestone: 9. Findings recorded: 15. Inspections recorded: 11 of 11 artifacts; three of them (Software Architecture Document, Test Case, Test Evaluation Summary) recorded again in the moderation round.

**The moderation round — all three concerns upheld.** The Review Coordinator challenged three `IARI-COPY` verdicts that had been recorded Pass. Each challenge holds against the text: the Software Architecture Document's press-key ADR calls R003 "the one High risk", the Test Case's coverage-map note says "every idea of the one High risk carries a registered case", and the Test Evaluation Summary's Conclusions name "R003 (UC-001, COMP-002, the one High risk)" while its "Testing risks" table enumerates only R002 and R007. The Risk List — which owns the score — carries two High risks at this milestone: R008 (P4 × I4 = 16), heading its Scoring record, and R003 (P3 × I5 = 15). `Software Architecture Document#F4`, `Test Case#F1` and `Test Evaluation Summary#F4` are recorded for the three defects, each a Minor (`contained-defect`, no remediation outside its own artifact), the inspection of each artifact is recorded again with `IARI-COPY` failing on that key, and each concern is answered upheld. On the Test Evaluation Summary the summary's own mission is unaffected: the five mechanism measures, their thresholds and the verdict that none was taken stand as recorded.

**The one thing that decides the LCA.** The architecture baseline and the design hold — the partition agrees with the Use-Case Model, every boundary is an interface, and the four stored records carry every invariant a race could break. What does not hold is that the architecture is *proven*: no architecture measure has run, because no product entry point serves a declared function and the iteration-close PR was never opened. `Implementation Model#F1` is the defect that records it, and the rework of PR #1 (Issue #6) with the idempotent solution sync (Issue #2) is what re-opens the five measures — before Elaboration 2 can be planned without its top risk, which `Iteration Plan#F5` records.

### Business Reviewer lens
<!-- review: Elaboration I1 -->

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4.** The LCA milestone is **not** marked achieved by this block and nothing here asserts it.

```plantuml
@startuml
title Business Modeling coverage at LCA - Business Reviewer lens, Elaboration iteration 1

hide empty members
skinparam classAttributeIconSize 0

package "DC section 4 classification recorded by the ProcessEngineer" {
  class "business-process-led = false" as CLASS <<classification>> {
    rationale = three discrete self-service areas, no end-to-end process
    effect = BusinessProcessAnalyst takes no stage in any phase
    effect = Business Modeling INACTIVE at every intensity of the matrix
  }
}

package "Business Modeling elements expected when the discipline is ACTIVE - found at this milestone" {
  class "Business actors" as BA <<absent>>
  class "Business workers" as BW <<absent>>
  class "Business entities" as BE <<absent>>
  class "Business use cases + use-case diagram" as BUC <<absent>>
  class "Business use-case realizations" as BUR <<absent>>
  class "Business activity diagrams" as BAD <<absent>>
  class "Business rules with ID, source, attachment" as BRU <<absent>>
  class "Glossary - OPTIONAL, trigger NOT FIRED" as GLO <<absent>>
}

package "What the Use-Case Model carries at Elaboration" {
  class "Use-Case Model" as UCM <<present>> {
    actors = Employee, HR staff (system actors)
    actors = Active Directory, Keycloak (external systems)
    useCases = UC-001 .. UC-011, each 1:1 to FR-001 .. FR-011
    activity = FCU-001 .. FCU-011, system flows
    businessSections = 0
  }
}

BA : count = 0 - not expected
BW : count = 0 - not expected
BE : count = 0 - not expected
BUC : count = 0 - not expected
BUR : count = 0 - not expected
BAD : count = 0 - not expected
BRU : count = 0 - not expected; the declared CON-001 .. CON-016 sit in the Supplementary Specification
GLO : count = 0 - no specialist vocabulary to validate

CLASS --> BA : nothing to review
CLASS --> BUC : nothing to review
UCM --> BA : verified - no business-actor stereotype
UCM --> BUC : verified - no business-use-case stereotype

note bottom
  No business modeling artifact exists and none is due: the declared scope
  realises three discrete employee self-service areas, and the Use-Case Model
  states all eleven use cases at system level. The absence is the recorded
  classification, not a defect - no finding is recorded.
end note
@enduml
```

| Question the business modeling lens asks at LCA | Answer |
|---|---|
| Does the recorded classification still hold at Elaboration? | Yes — `isBusinessProcessLed = false`, and the Use-Case Model produced this phase carries zero business sections; the tailoring was not silently changed |
| Is a business model due at this milestone? | No — Business Modeling is INACTIVE at every intensity of the canonical matrix and no business modeling artifact is registered |
| Is there a business use case to verify against the three-part completeness test, a realization to verify for coverage, or a derivation bridge to assess? | No — there is no BUC, no worker, no entity; the derivation bridge is the declared requirements to UC-001 – UC-011, and the Work Order's Milestone Facts report no declared requirement left untraced |
| Is there a business rules document to audit for ID, source, attachment and testable condition? | No business rule document exists — the declared CON-001 – CON-016 carry the business constraints in the Supplementary Specification, where the Requirements discipline owns them |
| Is a Glossary owed? | No — its §5.2 trigger is recorded NOT FIRED at the Elaboration 1 open (no specialist, regulated or legal vocabulary; terms fixed by CON-001, CON-006, CON-008) |
| Is the Construction readiness verdict this lens's to give? | No — with no business model, the Business-to-System Derivation Readiness Gate is vacuous here; the derivation runs from FR-001 – FR-011 through UC-001 – UC-011 and is the Requirements lens's to gate |

**Conclusion.** Business Modeling is correctly INACTIVE for this engagement. No findings, no recommendations, no action carried into Construction. The Construction discipline may treat the business modeling lens as out of scope for the LCA milestone; the eleven declared requirements trace to UC-001 – UC-011 without a business model as an intermediary.

### Management Reviewer lens
<!-- review: Elaboration I1 -->

#### Disposition — Lifecycle Architecture milestone, Elaboration iteration 1

**Verdict: NO-GO at this review — the LCA milestone is not yet achieved. Elaboration iterates (Elaboration 2).**

The burden of proof at a lifecycle milestone rests on the project team, and it is not discharged here. The architecture baseline exists on the documents and the design holds: the Software Architecture Document carries nine components behind ten named interfaces, six ADRs and the five views, and the Design Model fixes the decisions the architecture left to design level. What the milestone requires beyond the documents — an architecture baseline *certified*, an executable architecture in the SCM, and the high-magnitude risks *retired by measure* — is not there.

| Criterion | Verdict | Evidence |
|---|---|---|
| LCA-1 Architecture baselined | Partial — documents only | E3: the Architecture Baseline Gate has no iteration-close PR to sit on (Issue #5); `iteration/E1` carries no commit ahead of `main` |
| LCA-2 High-magnitude risks retired | Fail | E8: 0 of 5 architecture measures taken; R003, R005, R001, R004, R006 unchanged; R008 (16, High) raised |
| LCA-3 Executable architecture in the SCM | Fail | E7: PR #1 CHANGES_REQUESTED with Implementation Model#F1 – #F4 Major; no OIDC handler; no baseline tagged |
| LCA-4 Construction plan credible on measured actuals | Partial | Plan built on the closed Inception actual in tokens and elapsed time; the forecast is tagged [ASSUMPTION — requires validation]; the next-iteration boundary omits R008 (Iteration Plan#F4) |
| LCA-5 Prior milestone conditions closed | Partial | E9: the two LCO Major findings are corrected in the artifacts' content and open for the Reviewer lens; this lens's five LCO Minor findings closed as Resolved this round |
| LCA-6 Four-axis health | Red on two axes | Schedule red, quality red, cost amber, scope green |

**Findings this lens records at this milestone:** 0 Critical, 1 Major, 2 Minor. **Prior findings of this lens closed:** 5 Resolved. **Open Major findings against the phase:** Implementation Model#F1 – #F4 (Code Reviewer lens), Software Architecture Document#F1 and Test Evaluation Summary#F1 (Reviewer lens), Iteration Plan#F4 (this lens).

**No Critical finding is open**, so no question is put to the stakeholder at this review: nothing here needs a decision only the stakeholder can take. The stakeholder's sanction is asked once the Review Coordinator has moderated the review and found it satisfactory, and this lens recommends that sanction not be given at Elaboration 1.

**What the next iteration must discharge, in order:**

1. The Implementer reworks PR #1 — wire the OIDC client CON-003 already provides (Implementation Model#F4), expose the entry points the Design Model names (#F3), restore the six-project layout once the Integrator makes the solution sync idempotent (#F1, Issue #2), ship the store and entry-point tests (#F2) — and the Integrator merges the iteration-close PR and tags the baseline.
2. The Software Architect runs the Architecture Baseline Gate on that PR.
3. The Tester takes the five measures in the confrontation order — R003 (UC-001), then R006 and R001 (UC-010), then R004 (UC-003), then R005 (UC-004) — and each risk is re-scored on its recorded result and on nothing else.
4. The Reviewer lens closes Software Architecture Document#F1 and Test Evaluation Summary#F1; this lens closes or re-records its own three findings above.

Declared scope is neither cut nor deferred to reach the gate. The remedy if Elaboration 2 closes with the measures still not taken is a third Elaboration iteration (R008's contingency) — never agent parallelism, and never a scope cut.

```plantuml
@startuml
title LCA review sequence - Management Reviewer lens: inspection, findings, and the path to a sanction

hide empty members

actor "Management Reviewer" as MR
participant "Risk List" as RL
participant "Iteration Plan" as IP
participant "Iteration Assessment" as IA
participant "Review Coordinator" as RC
actor "Stakeholder (STK-003)" as ST

MR -> RL : inspect 11 points
RL --> MR : 11 Pass
MR -> IP : inspect 13 points
IP --> MR : 11 Pass, 2 Fail (F4 Major, F5 Minor)
MR -> IA : inspect 8 points
IA --> MR : 7 Pass, 1 Fail (F1 Minor)
MR -> MR : reconcile 5 prior LCO findings -> 5 Resolved
MR -> RC : recommendation NO-GO, Elaboration iterates
RC -> RC : moderate the review, read every verdict against the artifacts
alt review satisfactory and no open Critical
  RC -> MR : call again at the sanction
  MR -> ST : ask once - confirm the milestone and sanction the phase
  ST --> MR : answer
else the review unsatisfactory
  RC -> MR : question the inspection (at most twice)
  MR -> RC : answer every concern
end

note right of MR
  This round: no question is put to the stakeholder.
  No Critical finding is open. The sanction question
  follows the Review Coordinator's moderation.
end note
@enduml
```

#### Sanction — Lifecycle Architecture milestone, Elaboration iteration 1

**Verdict: NO-GO. The LCA milestone is not achieved and the phase does not advance. Elaboration iterates (Elaboration 2).**

The review was moderated satisfactory by the Review Coordinator (round 3 closed, three concerns raised and all three upheld, none unanswered), my three assigned artifacts carry my inspection of this milestone (Risk List, Iteration Plan, Iteration Assessment — every point of each list answered), and no Critical finding is open. The sanction question is therefore put to the stakeholder, once.

**Stakeholder confirmation: CONFIRMED**
**Stakeholder sanction: REFUSED**

| Question put to the stakeholder | Answer |
|---|---|
| Do you accept the Iteration Plan for this Elaboration iteration (its scope, its sequence of work, and the resources it commits)? | Yes |
| LCA review — my verdict: No-Go. Open defects at this milestone: 0 Critical, 8 Major. Knowing this, do you sanction advancing past the Lifecycle Architecture milestone? | No |
| Anything the team must know — a decision, a correction, a priority. | Not answered |

Stakeholder acceptance: "Yes — do you accept the Iteration Plan for this Elaboration iteration (its scope, its sequence of work, and the resources it commits)? Yes"; "LCA review — my verdict: No-Go. Open defects at this milestone: 0 Critical, 8 Major. Knowing this, do you sanction advancing past the Lifecycle Architecture milestone? No". No reason was given with the refusal and none is recorded for the stakeholder.

```plantuml
@startuml
title LCA sanction gate - stakeholder answer, Elaboration iteration 1

hide empty methods

[*] --> Moderated
state "Review moderated satisfactory" as Moderated
state "Sanction question put to the stakeholder" as ASKED
state "Elaboration 1 Iteration Plan accepted" as ACC
state "Sanction of the LCA refused" as REF
state "Elaboration iterates - Elaboration 2" as ITER

Moderated --> ASKED : no Critical finding open
ASKED --> ACC : Stakeholder confirmation: CONFIRMED
ASKED --> REF : Stakeholder sanction: REFUSED
ACC --> REF
REF --> ITER : requiresIteration = true
ITER --> [*]

note bottom of REF
  Eight Major findings open at this milestone.
  The LCA milestone is not achieved and no phase
  advances. No reason was given with the refusal.
end note
@enduml
```

| What the sanction rests on | State at this review |
|---|---|
| Review moderated satisfactory | Yes — three concerns raised, three upheld, none left without an answer |
| Management Reviewer inspection at this milestone | Risk List 11 of 11 Pass, Iteration Plan 11 of 13 Pass, Iteration Assessment 7 of 8 Pass |
| Open Critical findings | 0 |
| Open Major findings | 8 — Iteration Plan#F4 (this lens), Iteration Plan#F5 and Implementation Model#F1 (Reviewer lens), Implementation Model#F1–#F4 (Code Reviewer lens), Design Model#F1 (Reviewer lens) |
| Open Minor findings | 17 |
| Stakeholder confirmation of what the milestone reviews | CONFIRMED |
| Stakeholder sanction to advance | REFUSED |
| Verdict recorded | `requiresIteration = true` — Elaboration iterates |

The eight Major findings hold the milestone and the stakeholder withheld the sanction; both point the same way. The remedy is Elaboration 2: the Implementer reworks PR #1 against Implementation Model#F1–#F4 (wire the OIDC client CON-003 provides, expose the entry points the Design Model names, restore the six-project `ProjectReference` layout once the solution sync is idempotent, ship the store and entry-point tests), the Code Reviewer re-reviews and approves, the Integrator merges the iteration-close PR and tags the baseline, the Software Architect runs the Architecture Baseline Gate, and the Tester takes the five architecture measures in the confrontation order — R003 (UC-001) → R006, R001 (UC-010) → R004 (UC-003) → R005 (UC-004) — re-scoring each risk on its recorded measure and on nothing else. The Project Manager restates the Elaboration 2 boundary against the Risk List (Iteration Plan#F4, #F5).

No declared scope is cut or deferred to reach the gate: the remedy for a phase that cannot close is another iteration, never a scope cut.

### Review Coordinator lens
<!-- review: Elaboration I1 -->

<!-- review: Elaboration I1 -->

**Moderation round 3 of at most 3: CLOSED — the review is moderated satisfactory. Milestone: NOT ACHIEVED — the eight open Major findings hold the LCA sanction.**

```plantuml
@startuml
title Moderation round 3 of at most 3 - what closed and what it leaves

hide empty methods

[*] --> R1
state "Round 1" as R1
state "Round 2" as R2
state "Round 3 - CLOSED" as R3
state "Review moderated satisfactory" as SAT
state "Sanction gate" as GATE

R1 --> R2 : 2 concerns raised, 2 upheld
R2 --> R3 : 1 concern raised
R3 --> SAT : 3 concerns answered - 3 upheld,\n0 dismissed, 0 without an answer
SAT --> GATE : no Critical finding open
GATE --> [*]

note right of SAT
  Every inspected artifact read against
  every verdict recorded on it:
  no Pass or NotApplicable defeated by the text,
  no open finding shown false.
  Coverage: Reviewer 11 of 11,
  Management Reviewer 3 of 3.
end note

note bottom of GATE
  Eight open Major findings hold the LCA sanction.
  The sanction question is the Management Reviewer's,
  and it is not put while a Major stands.
  Milestone: NOT ACHIEVED.
end note
@enduml
```

#### Review coverage and finding counts — this review event

| Measure | This review (LCA) | Prior review event (LCO) |
|---|---|---|
| Review coverage — Reviewer lens | 11 of 11 assigned artifacts, every point of each list answered | 8 of 8 assigned artifacts |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts, every point answered | 3 of 3 assigned artifacts |
| Review coverage — Business Reviewer lens | 0 of 0 — Business Modeling INACTIVE, nothing to inspect | 0 of 0 |
| Findings open at this milestone | 24 records — 0 Critical, 8 Major, 16 Minor | 14 records — 0 Critical, 2 Major, 12 Minor |
| Concerns raised by this moderation | 3 — 2 upheld (round 1), 1 awaiting answer (round 2) | 0 |
| Findings closed at this milestone | 0 — no finding carries a resolution object | 0 |
| Rework effort measured | Not measurable at this review: no corrective work is recorded against a finding, and this project measures effort in tokens and elapsed time only | — |

Defect removal efficiency is not reportable: no test has executed — the Test Evaluation Summary records 0 of 5 architecture measures taken and the Test Case records 55 of 55 Blocked — so the denominator does not exist. Defect density per KLOC is not reportable: no source line count is recorded in any artifact read this round.

Review coverage holds at 100% of the assigned surface on both lenses that had artifacts to inspect: 14 of 14 artifacts inspected against a checklist, every point answered. The finding count rose from 14 to 24 across the two events (2 Major to 8), the rise carried by the Implementation Model, whose four Code Reviewer Major findings are what blocks the iteration's delivery.

#### What this round leaves

No question is put to the stakeholder: no Critical finding is open. The review is not yet moderated satisfactory — concern 3 is unanswered — so the sanction question is not put, and eight open Major findings would in any case withhold it.

The Reviewer lens is called once more to answer concern 3: upheld, with the finding it records, or dismissed, with its reason. Until it answers, the round stays open; a concern still without an answer after its second call leaves the review unsatisfactory and the phase iterates without asking the stakeholder.

**Nothing in this record marks the milestone, the iteration or the phase as achieved.**

#### Open Critical findings — CONFIRMED

None. `read_artifact_findings` returns no Critical finding on any artifact at this milestone, so no finding is listed as confirmed and nothing escalates to the stakeholder.

#### Open findings — the consolidated ledger

Copied from `read_artifact_findings`: 24 records, 0 Critical, 8 Major, 16 Minor. No finding is added, closed or re-worded in this block.

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Implementation Model | F1 | Code Reviewer | Major | `design-divergence` |
| Implementation Model | F2 | Code Reviewer | Major | `untested-delivery` |
| Implementation Model | F3 | Code Reviewer | Major | `design-divergence` |
| Implementation Model | F4 | Code Reviewer | Major | `design-divergence` |
| Design Model | F1 | Reviewer | Major | `trace-gap` |
| Iteration Plan | F5 | Reviewer | Major | `consumed-defect` |
| Iteration Plan | F4 | Management Reviewer | Major | `consumed-defect` |
| Implementation Model | F5 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F6 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F7 | Code Reviewer | Minor | `contained-defect` |
| Design Model | F2 | Reviewer | Minor | `contained-defect` |
| Design Model | F3 | Reviewer | Minor | `contained-defect` |
| Design Model | F4 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F3 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F4 | Reviewer | Minor | `contained-defect` |
| Test Case | F1 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F2 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Development Case | F1 | Reviewer | Minor | `contained-defect` |
| Use-Case Model | F1 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F6 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F5 | Management Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F1 | Management Reviewer | Minor | `contained-defect` |

The two Minor findings round 1 produced — `Software Architecture Document#F4` and `Test Case#F1` — are rows 16 and 17 above. Both were upheld by the Reviewer lens and are open.

The eight Major findings hold the LCA sanction: the iteration is not delivered (`Implementation Model#F1`, Reviewer lens), the compile-time boundary, the store tests, the entry points and the OIDC handler are not built (`Implementation Model#F1` – `#F4`, Code Reviewer lens), the boundary and controller trace layer hangs under no use case (`Design Model#F1`), and the Elaboration 2 boundary omits R008 (`Iteration Plan#F5` and `#F4`).

#### Lens participation and coverage — this review event

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 assigned artifacts inspected, every point answered |
| Business / BusinessReviewer | EXECUTED — nothing to inspect | 0 of 0; Business Modeling INACTIVE (`business-process-led = false`, Development Case) — INACTIVE, did not evaluate this review, never a verdict |
| Management / ManagementReviewer | EXECUTED | 3 of 3 assigned artifacts inspected, every point answered |

#### Review effectiveness — this review event

| Measure | This review (LCA) |
|---|---|
| Review coverage — Reviewer lens | 11 of 11 assigned artifacts, every point of each list answered |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts, every point answered |
| Review coverage — Business Reviewer lens | 0 of 0 — Business Modeling INACTIVE, nothing to inspect |
| Findings open at this milestone | 25 records — 0 Critical, 8 Major, 17 Minor |
| Findings recorded at this milestone | 22 — Reviewer 15, Management Reviewer 3, Code Reviewer 7, less 3 pairs stated by two lenses |
| Concerns raised by this moderation | 3 — all upheld, 0 dismissed, 0 without an answer |
| Findings closed at this milestone | 9 prior findings of the Reviewer lens and 5 of the Management Reviewer lens closed as Resolved during the review |
| Rework effort measured | Not measurable at this review: no corrective work is recorded against a finding, and this project measures effort in tokens and elapsed time only |

Defect removal efficiency is not reportable: no test has executed — the Test Evaluation Summary records 0 of 5 architecture measures taken and the Test Case records 55 of 55 Blocked — so the denominator does not exist. Defect density per KLOC is not reportable: no source line count is recorded in any artifact read this round.

Review coverage holds at 100% of the assigned surface on both lenses that had artifacts to inspect: 14 of 14 artifacts inspected against a checklist, every point answered. No prior review event's figure is restated as a trend, because this is the first review whose concerns were moderated.

#### Escalation state

| Escalation item | This round |
|---|---|
| Open Critical findings escalated to the stakeholder | 0 — no Critical finding exists in this phase |
| Findings overdue against a deadline | 0 — no finding carries a deadline; this round sets none |
| Non-compliance with review procedure | None — Reviewer 11 of 11, Management Reviewer 3 of 3, every point answered |
| Concerns still unanswered after the second call | 0 |

No question is put to the stakeholder by this lens. The sanction question is the Management Reviewer's, and a Major finding holds the milestone while it stands: eight are open.

**Nothing in this record marks the milestone, the iteration or the phase as achieved.**

### Code Reviewer lens
<!-- review: Elaboration I2 -->

**CHANGES REQUESTED — PR #1; APPROVED — PR #3.** Two open pull requests disposed; 2 Major, 1 Minor and 1 Info finding stand on the Implementation Model.

| Question the code review asks | Verdict |
|---|---|
| Does the PR trace to a declared use case? | Yes — `Implements: UC-001` in the PR body |
| Is the CI build green? | Yes — run 51958848751, commit `25c7307ce4964247f50f08c0d703f85278ddf137` |
| Do the changed files land inside the build tree? | Yes — 105 files, all under `src/` and `tests/` |
| Does the code follow `docs/CONTRIBUTING.md` §4? | Yes on the version stack, the closed category list, UTC storage with Europe/Madrid display, the read-only AD fields, the sAMAccountName identifier, the mechanism entry points; the project layout is Deferred under Issue #2 (`#F1` closed) |
| Is the delivery covered black-box and white-box? | No — `NewsStore`, `CategoryLinkRepository` and the whole Razor Pages layer are untested (`#F2`) |
| Does the code match the SAD and the Design Model? | Yes on the OIDC handler, the entry points and the controller/boundary surface; the SCR-06 correction panel departs from the Design Model and the mandatory design input (`#F9`) |
| Is the R003 mechanism on the product's clocking path? | No — `OnPostPressAsync` mints `Guid.NewGuid()` per press; no screen carries a `pressId` (`#F8`) |
| Are the declared invariants held by the store, not by a caller? | Yes — `ux_clocking_press`, the two day-pair partial indexes and `ux_news_featured`; no update or delete on a clocking row, no delete path on a news item |
| Is every audited write co-written in the caller's transaction? | Yes in the code; the rollback is asserted against PostgreSQL |
| Is the PR approved? | No on PR #1 — two Major findings stand; yes on PR #3 |

| Disposition this turn | Count |
|---|---|
| PRs in the queue | 2 — PR #1 (reworked mechanism), PR #3 (repository maintenance) |
| PRs approved | 1 — PR #3 |
| PRs with changes requested | 1 — PR #1 |
| PRs left without a terminal decision | 0 |
| Findings recorded on `Implementation Model` this iteration | 4 — 0 Critical, 2 Major, 1 Minor, 1 Info |
| Prior findings of this lens closed | 6 — Resolved |

```plantuml
@startuml
title Code review disposition - Elaboration iteration 2, two PRs, both terminal

hide empty members

package "PR #1 feature/E1-R003-clocking-press -> iteration/E1" {
  class "CHANGES REQUESTED" as P1 <<verdict>> {
    review = 6514958609
    ci = green, run 51958848751, 25c7307c
    modules = 9 of 9 inspected
    major = F8 design-divergence, F2 untested-delivery
    minor = F9 contained-defect
    info = F10 observation
    resolved = F1, F3, F4, F5, F6, F7
  }
}

package "PR #3 chore/remove-stray-paths -> main" {
  class "APPROVED" as P3 <<verdict>> {
    review = 6514958701
    diff = 2 stray paths removed, Issue #4
    productCode = none
    findings = none
  }
}

class "Integrator" as I <<role>> {
  action = merges only APPROVED PRs
}

P1 --> I : may not merge while CHANGES_REQUESTED
P3 --> I : may merge in its scheduled stage

note bottom of P1
  PR #1 is terminal and the Integrator may not merge it:
  scm_get_pull_request_review_state(1) reads CHANGES_REQUESTED.
  Implementation Model#F8 is the R003 mechanism absent from the
  product path; #F2 is the same untested-delivery defect recorded
  at the previous hand-off, re-recorded under its findingKey.
end note

note bottom
  Nothing in this block marks the iteration, the milestone or the
  phase as achieved.
end note
@enduml
```

**What re-opens the gate on PR #1.** Implementation Model#F8: the clocking card generates and posts the `pressId` once per press, carried unchanged across a retry until confirmed or five minutes elapse, and `IndexModel.OnPostPressAsync` passes that pressId to `IClockDay.PressAsync` rather than minting one — or a `[DEFERRED — …]` marker in the Design Model naming the branch that carries the client-held retry. Implementation Model#F2: integration tests for `NewsStore` and `CategoryLinkRepository`, the Pages sources compiled into the test project with page-handler tests for the HR guard, and the FR-005 export contract asserted against PostgreSQL.

**The one thing that decides the next hand-off.** The evolutionary prototype now serves requests: the OIDC client is wired, the entry points of the Design Model exist, the audited write commits or rolls back in one transaction, and the baseline schema holds every declared invariant. What is not yet true is that R003's press key reaches the product's clocking path rather than an unattached JSON route — `Implementation Model#F8` is the defect that records it. The measures the Risk List needs for R003, R005 and R004 must also run in CI rather than skip (`#F10`).
