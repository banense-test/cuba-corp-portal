## Document Control
### Reviewer lens
<!-- review: Elaboration I2 -->

| Field | Value |
|---|---|
| Phase | Elaboration |
| Status | Draft |
| Milestone Target | LCA (end of Elaboration) — not yet achieved |
| Review event | LCA milestone review, Elaboration iteration 2, technical (Reviewer) lens |
| Work order date | 2026-12-26 |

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
<!-- review: Elaboration I2 -->

#### Review Scope and Criteria — Elaboration iteration 2, technical lens

Eleven artifacts of the work order inspected, each against the inspection list the process returns for it; every point answered with a verdict. Prior findings of this lens reconciled first, in a state of their own, before any new defect was recorded.

```plantuml
@startuml
title LCA compliance matrix - Elaboration iteration 2, Reviewer lens: every point of each inspection list answered

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Clean - every point Pass" {
  class "Development Case\n13 points - 13 Pass" as A1 <<Pass>>
  class "Vision\n12 points - 12 Pass" as A2 <<Pass>>
  class "Supplementary Specification\n10 points - 10 Pass" as A4 <<Pass>>
  class "Risk List\n11 points - 11 Pass" as A5 <<Pass>>
  class "Design Model\n21 points - 19 Pass, 2 NotApplicable\n(capsule points, real-time-system = false)" as A9 <<Pass>>
}

package "One failing point" {
  class "Use-Case Model\n29 points - 19 Pass, 9 NotApplicable (BIZ-*)\nFAIL IARI-TRACE -> F2 Major" as A3 <<Fail>>
  class "Iteration Plan\n13 points - 12 Pass\nFAIL IARI-COPY -> F7 Minor" as A6 <<Fail>>
  class "Software Architecture Document\n16 points - 15 Pass\nFAIL IARI-COPY -> F5 Minor" as A7 <<Fail>>
  class "Test Case\n14 points - 13 Pass\nFAIL IARI-COPY -> F2 Minor" as A10 <<Fail>>
}

package "Several failing points" {
  class "Test Evaluation Summary\n9 points - 6 Pass\nFAIL IARI-COPY -> F5, IARI-SCM -> F3, TES-DEFECTS -> F6" as A8 <<Fail>>
  class "Change Request\n12 points - 9 Pass, 1 NotApplicable (CRQ-RELEASE)\nFAIL IARI-SCM and CRQ-OPEN -> F1 Major" as A11 <<Fail>>
}

note bottom
  11 of 11 artifacts of the Work Order inspected at this milestone.
  160 points answered in total: 139 Pass, 12 NotApplicable, 9 Fail.
  Each Fail names the finding recorded for it.
  A point that fails nowhere records a finding: what shows an artifact was
  reviewed is its recorded inspection.
end note
@enduml
```

| Artifact inspected | Points | Pass | NotApplicable | Fail |
|---|---|---|---|---|
| Development Case | 13 | 13 | 0 | 0 |
| Vision | 12 | 12 | 0 | 0 |
| Use-Case Model | 29 | 19 | 9 (BIZ-*, Business Modeling INACTIVE) | 1 — IARI-TRACE (Use-Case Model#F2) |
| Supplementary Specification | 10 | 10 | 0 | 0 |
| Risk List | 11 | 11 | 0 | 0 |
| Iteration Plan | 13 | 12 | 0 | 1 — IARI-COPY (Iteration Plan#F7) |
| Software Architecture Document | 16 | 15 | 0 | 1 — IARI-COPY (Software Architecture Document#F5) |
| Test Evaluation Summary | 9 | 6 | 0 | 3 — IARI-COPY (F5), IARI-SCM (F3), TES-DEFECTS (F6) |
| Design Model | 21 | 19 | 2 (DSM-CAPSULES, DSM-CAPSULE-BEHAVIOUR) | 0 |
| Test Case | 14 | 13 | 0 | 1 — IARI-COPY (Test Case#F2) |
| Change Request | 12 | 9 | 1 (CRQ-RELEASE — Elaboration, no release gate) | 2 — IARI-SCM, CRQ-OPEN (Change Request#F1) |
| **Total** | **160** | **139** | **12** | **9** |

**Upstream artifacts read before the verdicts:** the Use-Case Model, the Supplementary Specification, the Software Architecture Document, the Design Model, the Risk List, the Test Case, the Test Evaluation Summary, the Change Request ledger — and the SCM state: four pull requests (`PR #9` open, `iteration/E2` → `main`, CHANGES_REQUESTED; `PR #1` open, `feature/E1-R003-clocking-press` → `iteration/E1`, CHANGES_REQUESTED; `PR #8` and `PR #3` closed), nine issues, `main` at run 51961594495, commit `b36ad169`, success. The trace tree was read at root level Business: no declared requirement and no use case is «NO TRACE»; two links stand «SUSPECT» (SEQ-002 → UC-003, SEQ-008 → UC-002), recorded as Use-Case Model#F2.

**What this lens inspects and what it does not.** This is the technical lens at a lifecycle milestone: it judges whether the artifacts collectively satisfy the LCA exit criteria and whether the artifacts a role builds on are sound and consistent. It gives no verdict to a pull request — `PR #9` is the Software Architect's to gate and the Integrator to deliver, and the sanction to proceed is the Management Reviewer's with the stakeholder.

| What is assessed | Where it is read |
|---|---|
| Does the architecture still agree with the Use-Case Model and with itself | Software Architecture Document — §Logical View, §Use-Case View, §Design Mechanisms, §Data View, §Traceability; Use-Case Survey volatility |
| Does the design realize every declared use case, on the contracts the architecture fixed | Design Model — Use-Case Realizations, Interface Contracts, Persistent Data Classes, Boundary Classes and Navigation Map, Traceability |
| Is the trace chain intact | `get_trace_chain(rootLevel=Business)` read against every declared `Realizes` / `Tests` / `Specifies` row |
| Do the artifacts state the score the risk owner holds | Risk List Scoring record read against every artifact that repeats an exposure |
| Do the facts an artifact states about the repository match the tools | `scm_list_pull_requests`, `scm_list_issues`, `scm_get_build_status`, `scm_get_pull_request_review_state(9)` |
| Was the use-case model derived from the declared scope only | Use-Case Survey Source column, Traceability table against FR-001 – FR-011 |
| Is the iteration delivered | the SCM state: the iteration-close PR of `iteration/E2` and whether a baseline is tagged |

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
<!-- review: Elaboration I2 -->

#### Findings — Elaboration iteration 2, technical lens

Ten findings of this lens stand at this milestone: 0 Critical, 3 Major, 7 Minor. Two of them are prior findings recorded again under their `findingKey` (Test Evaluation Summary#F3 Minor; Implementation Model#F1 Major); eight are new. Thirteen prior findings of this lens were closed as Resolved in the reconciliation state before any new defect was recorded.

```plantuml
@startuml
title Defect distribution - LCA milestone, Elaboration iteration 2, Reviewer lens: severity x artifact

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Major - 3" {
  class "Change Request#F1\nconsumed-defect\nledger omits open Issue #13" as M1 <<Major>>
  class "Use-Case Model#F2\ntrace-gap\nSEQ-002 and SEQ-008 suspect" as M2 <<Major>>
  class "Implementation Model#F1\nexit-criterion-unmet\nPR #9 CHANGES_REQUESTED, not delivered" as M3 <<Major>>
}

package "Minor - 7" {
  class "Software Architecture Document#F5, #F6\ncontained-defect\nR008 exposure 16 vs 20; confrontation order" as N1 <<Minor>>
  class "Iteration Plan#F7\ncontained-defect\nR008 exposure 16 vs 20" as N2 <<Minor>>
  class "Test Evaluation Summary#F3, #F5, #F6\ncontained-defect\nCI run superseded; R008 exposure; issues omitted" as N3 <<Minor>>
  class "Test Case#F2\ncontained-defect\nR008 exposure 16 vs 20" as N4 <<Minor>>
}

package "Reconciled at this milestone - 15 findings of this lens" {
  class "Resolved - 13" as R13 <<closed>> {
    Development Case#F1
    Use-Case Model#F1
    Iteration Plan#F5, #F6
    SAD#F3, #F4
    Test Evaluation Summary#F2, #F4
    Design Model#F1, #F2, #F3, #F4
    Test Case#F1
  }
  class "Recorded again under its key - 2" as R2 <<open>> {
    Test Evaluation Summary#F3 Minor
    Implementation Model#F1 Major
  }
}

M1 --> R2 : new
M3 --> R2 : F1 recorded again
N3 --> R2 : F3 recorded again

note bottom of M3
  The one finding that decides the milestone: the E2 iteration-close
  PR integrates no productive code, the Software Architect's
  Architecture Baseline Gate holds it, no baseline is tagged and no
  architecture measure can run.
end note

note bottom of R13
  Thirteen prior findings of this lens closed as Resolved on the
  corrected content; two recorded again under their findingKey.
end note
@enduml
```

#### Software Architecture Document

The document holds. Nine elements behind ten interfaces, six ADRs with context, alternatives and consequences, four threads of control, every subsystem mapped to a «Volatility: High» use case or to the declared constraint that fixes it, and the store-enforced invariants now stated as the Design Model holds them (Software Architecture Document#F3 closed). Two Minor findings stand:

- **Software Architecture Document#F5** (Minor, `contained-defect`) — five places state R008 at P4 × I4 = 16 (the press-key ADR Context, §Use-Case View, §Quality, the retirement-disposition diagram and table, "What the next iteration inherits") while the Risk List, which owns the score, re-scored it to P5 × I4 = 20 at the Elaboration 2 close. Cite the Risk List instead of restating the exposure, or restate all five.
- **Software Architecture Document#F6** (Minor, `contained-defect`) — "What the next iteration inherits" gives the confrontation order as "R003, R005, R001, R006, R004" while attributing it to the Risk List and this document's own §Use-Case View, which both give R003 → R006, R001 → R004 → R005. Restate the sentence or cite the order without restating it.

Traceability: COMP-001 – COMP-009 all hang from their `Derives`/`Realizes` sources in the tree; no component is «NO TRACE».

#### Design Model

Approved on the technical lens. All four prior findings closed as Resolved: the `Realizes` rows of CLS-001 – CLS-017 are in the trace tree (Design Model#F1 closed); the CLS-020 state machine declares exactly the three `DayState` values with `IsCorrected` as a flag (Design Model#F2 closed); SEQ-008 carries UC-002 EX1 and EX3 and SEQ-003 carries UC-010 A4 (Design Model#F3 closed); `toLocal` of INT-010 is now called in SEQ-002, SEQ-007 and SEQ-008 (Design Model#F4 closed). No new defect: 19 points Pass, 2 NotApplicable (the capsule points — real-time-system = false, the model carries no Capsules section).

Traceability: CLS-001 – CLS-039, ACL-001 – ACL-019, INT-001 – INT-010, SEQ-001 – SEQ-008 and TBL-001 – TBL-004 all hang in the tree. The two «SUSPECT» edges sit on SEQ-002 → UC-003 and SEQ-008 → UC-002 — recorded against the Use-Case Model, whose steward has not reviewed the changed end (Use-Case Model#F2).

#### Use-Case Model

Approved on the technical lens with one Major finding. Use-Case Model#F1 is closed as Resolved: the SCR-02 screen-inventory row now names UC-003 through the HR-only `[Export CSV (HR)]` control and the screen inventory is one set with the Design Model. All eleven use cases are specified at Elaboration depth, 1:1 to FR-001 – FR-011, with the three High-volatility use cases (UC-001, UC-003, UC-010) agreeing with the architecture.

- **Use-Case Model#F2** (Major, `trace-gap`) — two trace links into this artifact stand «SUSPECT → System Analyst» in the trace tree: SEQ-002 → UC-003 and SEQ-008 → UC-002 (Realizes). The Design Model changed both realizations — SEQ-002 gained the second export entry point (UC-003 A4 / UC-002 A4) and SEQ-008 gained the branch that renders the control — and the System Analyst, steward of the trace repository, has not reviewed the changed end. The System Analyst reviews the two realizations against the flows this artifact already declares and clears both links.

#### Supplementary Specification

No finding. All ten points Pass: NFR-001 – NFR-004 and CON-001 – CON-016 each carried, each sourced, each verifiable with its threshold or condition, none fixing a design the declared input does not fix, none in conflict with the Vision or the Use-Case Model, no TBD left in the text.

#### Vision

No finding. Twelve of twelve points Pass: four stakeholders, thirteen declared exclusions under «Not in scope», FR-001 – FR-011 each answered by a feature, every feature consistent with every declared constraint, actors named as the Use-Case Model names them.

#### Risk List

No finding. Eleven of eleven points Pass: the scale is cited not defined, every risk scored with the band of its product (R008 5×4=20 High, R003 3×5=15 High, R009 raised at 3×3=9 Significant), a strategy per risk with the stage that removes its cause, an owner per risk, the accepted Significant risks citing the Riskpolicy grant for STK-003, and the confrontation order named as the architecture's with the rule that sets it. No risk is recorded retired, and the List says so.

#### Iteration Plan

One Minor finding stands; the two Major findings of the previous milestone (Iteration Plan#F5, #F6) are closed as Resolved — "Risk confronted first" now opens on R008 with its avoidance work and "Is anything blocking?" answers Yes naming Issue #6.

- **Iteration Plan#F7** (Minor, `contained-defect`) — the roadmap gantt note and the Stretch 4 note of the critical chain state R008 (P4 × I4 = 16, High) while this artifact's own "What it inherits" row cites R008 at P5 × I4 = 20 from the Risk List. One artifact, two magnitudes; cite the Risk List or restate both to 20.

#### Test Evaluation Summary

Three Minor findings stand: Test Evaluation Summary#F2 (Issue #6 listed) and #F4 (High-risk count dropped, R008 row added) are closed as Resolved; #F3 is recorded again, and two new ones are recorded.

- **Test Evaluation Summary#F3** (Minor, `contained-defect`, recorded again) — the summary still cites run 51960603471 at `3bf724b8` as "the CI signal of this iteration" while `main` now stands at run 51961594495, commit `b36ad169` — the build the Test Case records as the build under test. One build per summary and Test Case.
- **Test Evaluation Summary#F5** (Minor, `contained-defect`) — R008 stated at P4 × I4 = 16 in "Testing risks", in "Measures taken against the mission" and in §Conclusions while the Risk List holds 20, in an artifact that opens the same table with "the scores are cited from the Risk List, which owns them".
- **Test Evaluation Summary#F6** (Minor, `contained-defect`) — "Defects and Incidents" omits two open `nature:defect` issues: Issue #13 (`severity:major`, `priority:high`, `cr:logged` — PR #1 targets the superseded workspace `iteration/E1`) and Issue #12 (`severity:minor`, `priority:low`).

The mission verdict itself holds: 0 of 5 architecture measures taken, 57 of 57 test cases Blocked, the blocker named (Issue #6).

#### Test Case

One Minor finding stands; Test Case#F1 is closed as Resolved (the High-risk count is gone and an R008 row is in "What no test confronts").

- **Test Case#F2** (Minor, `contained-defect`) — three occurrences attribute R008 at P4 × I4 = 16 to the Risk List ("as the Risk List scores it" — the coverage-map note, the "What no test confronts" row and the Coverage Gaps closing paragraph) while the Risk List now scores R008 at P5 × I4 = 20. Restate to 20 or drop the figure and cite the identifier.

Traceability: TC-001 – TC-057 each carry a `Tests` edge (66 registered); every UC-001 – UC-011 and NFR-001 – NFR-004 is reached; the twenty uncovered ideas are enumerated in Coverage Gaps with their exposure, rank 1 (exposure 15, the press key the clocking card must carry) at the top.

#### Change Request

- **Change Request#F1** (Major, `consumed-defect`) — the ledger every role reads to find the change request that names it is stale: the tracker holds eight change-request issues with six open, while the Register lists seven, the Register metrics count five open, and "Decisions and Status" carries five rows. The missing one is Issue #13 — `change-request`, `cr:logged`, `severity:major`, `priority:high`, raised by the Integrator at this iteration close: PR #1's base is the superseded workspace `iteration/E1`, so an approved rework would not reach the `iteration/E2` iteration-close PR. No executor reads from this ledger that the productive branch must be moved onto the integration line before the merge. Register Issue #13 with its tracker labels and restate the register and its metrics against the tracker.

#### Development Case

No finding. Thirteen of thirteen points Pass: deltas only, no baseline restated, intensity per canonical matrix, Business Modeling INACTIVE on `business-process-led = false`, Discovery INACTIVE per baseline, a verdict with its project fact for each of the six optional triggers, ownership untouched, tool references by path and owner. Development Case#F1 (the stale Risk profile count) is closed as Resolved.

### Management Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Findings — Elaboration iteration 2, project management lens

Three findings of this lens stand at this milestone: 0 Critical, 0 Major, 3 Minor. All three are new. Three prior findings of this lens (Iteration Plan#F4 Major, Iteration Plan#F5 Minor, Iteration Assessment#F1 Minor) were closed as Resolved in the reconciliation state before any new defect was recorded; none was deferred, rejected or re-recorded.

No finding of this lens holds the LCA milestone. The milestone is held by five Major findings of the Reviewer and Code Reviewer lenses and by the LCA exit criteria that fail on the record — set out under `#### LCA exit criteria — compliance`.

```plantuml
@startuml
title Defect distribution - Management Reviewer lens, LCA milestone, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

package "Minor - 3 recorded at this milestone" {
  class "Iteration Plan#F6\ncontained-defect\nR008 stated at P4 x I4 = 16 in the\ngantt note and the Stretch 4 note;\nthe Risk List holds P5 x I4 = 20" as N1 <<Minor>>
  class "Risk List#F2\ncontained-defect\nthe grant paragraph names R009 among\nthe three highest-exposure risks;\nR005 at exposure 10 outranks it" as N2 <<Minor>>
  class "Iteration Assessment#F2\ncontained-defect\nE8 and V3 assert corrections that the\nSoftware Architecture Document, Test\nEvaluation Summary and Test Case do not carry" as N3 <<Minor>>
}

package "Critical - 0, Major - 0 recorded by this lens" {
  class "Critical" as CRIT <<none>> {
    none
    nothing escalates to the stakeholder
  }
  class "Major" as MAJ <<none>> {
    none recorded by this lens
    five Majors of other lenses stand open
  }
}

package "Prior findings of this lens - reconciled this milestone" {
  class "Resolved - 3" as RES <<closed>> {
    Iteration Plan#F4 Major - boundary opens on R008
    Iteration Plan#F5 Minor - blocking row answers Yes, Issue #6
    Iteration Assessment#F1 Minor - Inception actual restated
  }
  class "Deferred 0 - Rejected 0 - recorded again 0" as OTHER <<none>>
}

N1 --> MAJ : recorded at this milestone
N2 --> MAJ : recorded at this milestone
N3 --> MAJ : recorded at this milestone
RES --> N1 : closure precedes new recording

note bottom
  Inspections recorded at this milestone:
  Risk List 10 Pass / 1 Fail; Iteration Plan 12 Pass / 1 Fail / 1 NotApplicable;
  Iteration Assessment 7 Pass / 1 Fail.
  Verdict recommended: NO-GO.
end note
@enduml
```

#### Iteration Plan

Two prior findings of this lens are closed as Resolved. Iteration Plan#F4 (Major) is fixed: "Next iteration plan" → "Risk confronted first" now opens on R008, with the work its avoidance names (Issue #6 — Implementation Model#F8 and #F2 — and Issue #2), R009 in the same Implementation stretch, then the mechanism measures in the confrontation order the plan declares; "What it must add" carries the residual rework. Iteration Plan#F5 (Minor) is fixed: "Is anything blocking?" answers Yes, naming Issue #6 (`severity:blocker`, `priority:critical`, Implementation Model#F3, #F4) with Issue #2, and states that neither is a stakeholder gate.

- **Iteration Plan#F6** (Minor, `contained-defect`) — the plan states two magnitudes for R008. The roadmap gantt note reads "Elaboration 3 is the iteration R008 (P4 x I4 = 16, High) adds to the phase" and the Stretch 4 note of the critical chain reads "R008 (P4 x I4 = 16, High) is avoided here", while the Risk List — which owns the score — re-scored R008 to P5 × I4 = 20 at the Elaboration 2 close and this plan's own "What it inherits" row cites R008 at P5 × I4 = 20. One artifact of record carries two exposures for the same risk, and the lower of the two is not the one the Risk List holds. *Remediation:* cite the Risk List by identifier in the gantt note and the Stretch 4 note instead of restating the exposure, or restate both to R008 (P5 × I4 = 20, High), so the plan gives one figure throughout.

The rest of the plan holds: the roadmap carries three Elaboration iterations with R008's contingency declared as the added iteration and declared scope neither cut nor deferred; the six iteration objectives and the ten exit criteria each name where they are evidenced and how they are judged, with no column stating another role's artifact status; the spend table carries the Inception measured actual and tags the Elaboration forecast `[ASSUMPTION — requires validation]` with its basis, with no token budget declared; the roadmap is unanchored, marks one ordinal tick per iteration and claims no duration in days, weeks or person-anything.

#### Risk List

- **Risk List#F2** (Minor, `contained-defect`) — "The grant this List cites" names R009 among "the three Highest-exposure risks — R008, R003 and R009", while the List's own Scoring record ranks R005 at exposure 10 above R009 at 9 — the three highest exposures are R008 (20), R003 (15) and R005 (10) — and classifies R009 Significant, not High. The grant paragraph misstates the exposure ranking and the magnitude class the List itself holds. *Remediation:* restate the paragraph against the Scoring record — the three highest-exposure risks are R008, R003 and R005, all avoided; name R009 separately as Significant (P3 × I3 = 9) and avoided by the Integrator's CI stage, so no grant is asked for it either.

No other finding on the List. The scale is cited from the IARI baseline and none is defined here; every risk — R008 5×4=20, R003 3×5=15, R005 2×5=10, R001, R004, R006 and R009 3×3=9, R007 2×4=8, R002 3×2=6 — carries its probability, its impact and a magnitude that is the band of their product; every open risk names its owner role, its strategy with the stage that removes its cause, a mitigation and a contingency; R001 and R002 cite the Riskpolicy grant recorded for STK-003 and the avoided risks ask for none; no risk is recorded retired and the List says so; each of the nine risks hangs in the trace tree with the `DependsOn` edges the Traceability table declares (read with `model_query_traces`).

#### Iteration Assessment

Iteration Assessment#F1 (Minor) is closed as Resolved: the Inception measurement block now states the recorded actual of the closed phase — 23,546,362 tokens, 1.1 h agent time, 10.0 h stakeholder queue time, 18 agent runs, 10 artifacts — and agrees with the assessment's own "Measurement taken this iteration" row.

- **Iteration Assessment#F2** (Minor, `contained-defect`) — two places state corrections to other artifacts that those artifacts do not carry. E8's evidence reads "the stale High-risk counts cite the Risk List, the Test Evaluation Summary lists Issue #6 and cites the current CI run", and V3 repeats it — while at this milestone the Software Architecture Document, the Test Evaluation Summary, the Test Case and the Iteration Plan still restate R008 at P4 × I4 = 16 (Software Architecture Document#F5, Test Evaluation Summary#F5, Test Case#F2, Iteration Plan#F7) and the Test Evaluation Summary still cites run 51960603471 at `3bf724b8` while `main` stands at run 51961594495, commit `b36ad169` (Test Evaluation Summary#F3, recorded again). *Remediation:* restate E8's evidence and V3 against what the artifacts hold — name the corrections that did land and state that the R008 exposure is still restated as 16 in four artifacts and the stale CI run is still cited, citing the five findings above.

The rest of the assessment holds: the four phase objectives and the six objectives the Iteration Plan stated each carry met or not met with the evidence that closes it; E1 – E10 each carry met or not met with the artifact or tool result; V1 – V4 each carry a root cause and the adjustment it forces in Elaboration 3; every metric states the goal it answers and the decision it enables, with tokens and agent time in one currency and human queue time reported apart and never added; the assessment declares no milestone verdict of its own.

#### Risk retirement — verified against the IARI scale

The LCA question is binary: have the high-magnitude risks been retired by evidence? At the Elaboration 2 close the answer is no. Every one of the five architecture measures is recorded **not taken** in the Test Evaluation Summary, R008 moved upward a second time and R009 was raised at this close. No risk retired, none moved down.

```plantuml
@startuml
title Risk retirement state machine - magnitude transitions from Inception to the Elaboration 2 close

hide empty members
skinparam classAttributeIconSize 0

state "Inception 1 close" as INCEPT
state "Elaboration 1 close" as ELAB1
state "Elaboration 2 close" as ELAB2
state "LCA - not sanctioned" as LCASTOP

INCEPT : R003 15 High - avoided at design level
INCEPT : R005 10 Significant - avoided
INCEPT : R001 9 Significant - accepted, STK-003 grant
INCEPT : R004 9 Significant - avoided
INCEPT : R006 9 Significant - avoided
INCEPT : R007 8 Moderate - accepted
INCEPT : R002 6 Moderate - accepted
INCEPT : no measure exists to retire a risk

ELAB1 : R008 16 High - RAISED HERE, avoided
ELAB1 : R003 15 High - design fixed, MEASURE NOT TAKEN
ELAB1 : R005 10 Significant - design fixed, MEASURE NOT TAKEN
ELAB1 : R001 9 Significant - never exercised
ELAB1 : R004 9 Significant - MEASURE NOT TAKEN
ELAB1 : R006 9 Significant - MEASURE NOT TAKEN
ELAB1 : 0 of 5 measures taken - NO RISK MOVED

ELAB2 : R008 20 High - RE-SCORED UPWARD, avoided
ELAB2 : R003 15 High - measure not taken again
ELAB2 : R005 10 Significant - unchanged
ELAB2 : R001, R004, R006 9 Significant - unchanged
ELAB2 : R009 9 Significant - RAISED HERE, avoided
ELAB2 : R007 8, R002 6 - unchanged
ELAB2 : 0 of 5 measures taken - NO RISK RETIRED

INCEPT --> ELAB1 : Elaboration 1 confronts the causes at design level
ELAB1 --> ELAB2 : the rework that did not land
ELAB2 --> LCASTOP : 0 of 5 measures, baseline not certified

note right of ELAB2
  A risk is re-scored on its measure and on nothing else.
  The Test Evaluation Summary of Elaboration 2 records
  all five architecture measures NOT TAKEN.
  PR #1 stands CHANGES_REQUESTED (review 6514958609)
  on Implementation Model#F8 and #F2.
end note

note bottom of LCASTOP
  The LCA exit criterion is unmet: no High or Significant
  risk has a decreasing trend line, R008 moved upward twice,
  and the architecture baseline is not certified.
end note
@enduml
```

#### LCA exit criteria — compliance

```plantuml
@startuml
title LCA milestone compliance matrix - Management Reviewer lens, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

package "Fail - 3" {
  class "Exit criteria E1 - E10" as X1 <<Fail>> {
    result = 4 met of 10
    met = E1, E6, E9, E10
    not met = E2, E3, E4, E5, E7, E8
    evidence = Iteration Assessment, Results Relative to Evaluation Criteria
  }
  class "Architecture baseline certified" as X2 <<Fail>> {
    result = not certified
    evidence = no Architecture Baseline Gate verdict
    evidence = iteration/E1 carries no CI run, no baseline tagged
    finding = Implementation Model#F1 Major (Reviewer lens)
  }
  class "High-magnitude risks retired" as X3 <<Fail>> {
    result = 0 of 5 architecture measures taken
    evidence = Test Evaluation Summary - five measures bound, none taken
    evidence = Risk List - no risk retired, R008 at P5 x I4 = 20, R009 raised
  }
}

package "Pass - 7" {
  class "Risk magnitude is the band of exposure" as P1 <<Pass>> {
    evidence = Scoring record - R008 20, R003 15, R005 10,
               R001/R004/R006/R009 9, R007 8, R002 6
  }
  class "Risk List re-scored on the record" as P2 <<Pass>> {
    evidence = Risk score movement - R008 moved on its second
               trigger firing, R009 raised, no risk retired
  }
  class "Iteration objectives stated met or missed" as P3 <<Pass>> {
    evidence = Iteration Assessment, Iteration Objectives Reached
  }
  class "Variances carry root cause and adjustment" as P4 <<Pass>> {
    evidence = V1 - V4, each with an adjustment for Elaboration 3
  }
  class "Next-iteration boundary grounded in the Risk List" as P5 <<Pass>> {
    evidence = Iteration Plan, Next iteration plan - R008 first,
               then R009, then R003 to R005 in stage order
  }
  class "Construction schedule restated, no scope cut" as P6 <<Pass>> {
    evidence = roadmap holds three Elaboration iterations;
               declared scope neither cut nor deferred
  }
  class "No Critical finding open" as P7 <<Pass>> {
    evidence = read_artifact_findings, every artifact - 0 Critical
  }
}

note bottom
  The 3 Fail hold the LCA sanction, together with the 5 Major findings
  open across the Reviewer and Code Reviewer lenses. The 7 Pass are the
  management artifacts' own content.
end note
@enduml
```

| LCA question | Verdict | Evidence |
|---|---|---|
| Is the architecture baselined and stable? | Not certified | The Software Architecture Document carries nine components, ten interfaces, six ADRs and the views, and the Design Model the design classes and interface contracts — on the documents the baseline is consistent. It is not certified: no Architecture Baseline Gate verdict exists, no iteration-close PR is merged and no baseline is tagged (Implementation Model#F1, Reviewer lens, Major) |
| Are the high-magnitude risks retired? | No | 0 of 5 architecture measures taken (Test Evaluation Summary); the Risk List records no risk retired, R008 re-scored to P5 × I4 = 20 and R009 raised |
| Is Construction viable? | Not yet answerable | Construction is viable when the LCA certifies the architecture proven; that rests on the same measures |
| Is the iteration's own plan met? | 4 of 10 exit criteria met | E1, E6, E9, E10 met; E2, E3, E4, E5, E7, E8 not met (Iteration Assessment) |
| Is anything blocking that only the stakeholder can unblock? | No | No Critical finding is open on any artifact; Issue #6 (`severity:blocker`, `priority:critical`) and Issue #10 are the team's own rework — CON-003 keeps the OIDC credentials with the development team and the AD read is read-only (CON-002) |
| Scope | No cut, no deferral | Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; no element outside the declared scope; R008's contingency is an added iteration, not a scope cut |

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
<!-- review: Elaboration I2 -->

#### Resolutions and Actions — Elaboration iteration 2, technical lens

Fifteen findings of this lens were open at the open of this milestone. Each was disposed in the reconciliation state, before any new defect was recorded, on the artifact's current content: thirteen closed as **Resolved** on the corrected text; two recorded again under their `findingKey` because the defect still stands.

| Artifact | findingKey | Was | Disposition | Basis |
|---|---|---|---|---|
| Development Case | F1 | Minor | Resolved | Risk profile row cites the Risk List and restates no score |
| Use-Case Model | F1 | Minor | Resolved | SCR-02 screen-inventory row names UC-003 through the HR-only export control |
| Iteration Plan | F5 | Major | Resolved | "Risk confronted first" opens on R008 with Issue #6 and Issue #2 named; "What it must add" carries the rework |
| Iteration Plan | F6 | Minor | Resolved | "Is anything blocking?" answers Yes naming Issue #6 and Issue #2 |
| Software Architecture Document | F3 | Minor | Resolved | §Data View and §Design Mechanisms state the two partial unique indexes over `source = 'Employee'`; the plain key is named as rejected |
| Software Architecture Document | F4 | Minor | Resolved | Press-key ADR Context cites R003 and names R008; R008 named in §Use-Case View, §Quality and "What the next iteration inherits" |
| Test Evaluation Summary | F2 | Minor | Resolved | Issue #6 is the first row of "Defects and Incidents", with its labels and what it puts at risk |
| Test Evaluation Summary | F4 | Minor | Resolved | High-risk count dropped; R008 row added to "Testing risks"; §Conclusions cites both High risks without a count |
| Design Model | F1 | Major | Resolved | `Realizes` edges of CLS-001 – CLS-017 registered and read in the tree |
| Design Model | F2 | Minor | Resolved | CLS-020 state machine declares the three `DayState` values; `IsCorrected` is a flag; SEQ-008 note agrees |
| Design Model | F3 | Minor | Resolved | SEQ-008 carries UC-002 EX1 and EX3; SEQ-003 carries UC-010 A4 |
| Design Model | F4 | Minor | Resolved | `toLocal` of INT-010 called in SEQ-002, SEQ-007 and SEQ-008 |
| Test Case | F1 | Minor | Resolved | High-risk count dropped; R008 row in "What no test confronts"; scores cited from the Risk List |
| Test Evaluation Summary | F3 | Minor | **recorded again** | The summary still cites run 51960603471 at `3bf724b8`; `main` stands at 51961594495, `b36ad169` |
| Implementation Model | F1 | Major | **recorded again** | `PR #9` (`iteration/E2` → `main`) is OPEN and CHANGES_REQUESTED; the iteration is not delivered |

**Actions that follow from this milestone.** Each is the owner's work on the artifact it names; no action is a scope cut, a deferral, or a parallel role added.

1. **The one thing that decides the LCA.** `Implementation Model#F1` — the iterative architecture baseline is not on the integration line. `PR #9` is the Software Architect's gate and reads CHANGES_REQUESTED: its diff carries the idempotent solution sync (`Issue #2`, closed `cr:complete`) and the removal of two stray paths (`Issue #4`), and no productive code. Before any merge: move the productive branch onto `iteration/E2` (`Issue #13`), close `Implementation Model#F8` (the client-held `pressId` on the clocking card) and `#F2` (the `NewsStore`, `CategoryLinkRepository` and Pages-layer tests), provision the PostgreSQL 18 service in the CI `test` job (`Issue #10`), have the Code Reviewer approve it and merge with an APPROVED review state recorded (`Issue #11`), then resubmit the iteration-close PR and tag the baseline.
2. **The risk record.** `Change Request#F1` — register Issue #13 so every role reads from the ledger that the productive branch must move onto the integration line; restate the register and its metrics against the tracker.
3. **The trace chain.** `Use-Case Model#F2` — the System Analyst reviews SEQ-002 against UC-003 and SEQ-008 against UC-002 and clears both «SUSPECT» links.
4. **One score, cited once.** `Software Architecture Document#F5`, `Iteration Plan#F7`, `Test Evaluation Summary#F5`, `Test Case#F2` — the four artifacts that repeat R008's exposure restate it to the P5 × I4 = 20 the Risk List holds, or drop the figure and cite the identifier.
5. **One order.** `Software Architecture Document#F6` — the confrontation order in "What the next iteration inherits" restated to the order §Use-Case View and the Risk List hold: R003 → R006, R001 → R004 → R005.
6. **One build.** `Test Evaluation Summary#F3` — the CI evidence restated against run 51961594495, commit `b36ad169`, the build the Test Case records as the build under test.
7. **Every open defect listed.** `Test Evaluation Summary#F6` — Issue #13 and Issue #12 added to "Defects and Incidents" with their labels and their consequence for the mission.

**The five architecture measures remain the LCA exit criterion nothing else substitutes for.** No measure is taken (0 of 5; 57 of 57 test cases Blocked); R003, R005, R004, R006 and R001 stand at the score they held; R008 was re-scored upward to P5 × I4 = 20 and R009 raised at P3 × I3 = 9 by the Risk List at this close.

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
<!-- review: Elaboration I2 -->

#### Disposition — Elaboration iteration 2, technical lens

**Verdict: Approved with Changes — the LCA milestone is NOT achieved.** No Critical finding; three Major and seven Minor findings of this lens stand at this milestone. This lens marks no milestone, iteration or phase as achieved.

| Question the LCA asks of the technical lens | Verdict |
|---|---|
| Is the architecture baseline sound and consistent with the Use-Case Model? | Yes — nine elements behind ten interfaces, six ADRs, every boundary an interface, every subsystem mapped to a «Volatility: High» use case or to the declared constraint that fixes it |
| Does the design realize all eleven declared use cases, on the contracts the architecture fixed? | Yes — 19 analysis classes, 39 design classes, ten interface contracts with preconditions and postconditions, four stored records; every declared alternative and exception flow carried; the boundary and controller layer now hangs in the trace tree |
| Is the trace chain intact? | Yes on the SAD, the Risk List, the Test Case and the Design Model; two links into the Use-Case Model stand «SUSPECT» (Use-Case Model#F2) — no declared requirement and no use case is «NO TRACE» |
| Do the artifacts state the score the risk owner holds, and one order, one build | No — four artifacts still repeat R008 at 16 where the Risk List holds 20; the SAD gives two confrontation orders; the Test Evaluation Summary cites a superseded CI run |
| Does the ledger every role reads name every open change request | No — Issue #13 (`cr:logged`, `severity:major`, `priority:high`) is absent from the Change Request register and from "Decisions and Status" (Change Request#F1) |
| Is the iteration delivered | No — `PR #9` (`iteration/E2` → `main`) is OPEN and CHANGES_REQUESTED by the Architecture Baseline Gate; it integrates no productive code; no baseline is tagged (Implementation Model#F1) |
| Are the architecture measures taken | No — 0 of 5; 57 of 57 test cases Blocked; `Issue #6` is a `severity:blocker`, `priority:critical` defect; the store measures report Skipped in CI (`Issue #10`) |
| Are the significant risks retired | No — R003, R005, R004, R006, R001 stand at the score they held; R008 re-scored to P5 × I4 = 20, High; R009 raised at P3 × I3 = 9, Significant |
| Does every artifact due at this milestone exist and carry its inspection | Yes — 11 of 11 inspected, every point answered; no artifact due and not registered |
| Is the LCA milestone achieved | Not by this lens — the architecture is baselined on the documents and **not proven**; three Major findings hold and the measures are untaken |

```plantuml
@startuml
title LCA technical lens disposition - Elaboration iteration 2: what the lens found and what stands in front of the milestone

hide empty members
skinparam classAttributeIconSize 0

package "Verdict of the technical lens" {
  class "Approved with Changes" as V <<verdict>> {
    critical = 0
    major = 3
    minor = 7
    priorClosed = 13 Resolved
    priorReRecorded = 2
    inspected = 11 of 11 artifacts
    milestone = NOT achieved
  }
}

package "The three Major findings" {
  class "Implementation Model#F1\nexit-criterion-unmet" as M1 <<Major>> {
    defect = PR #9 iteration-close CHANGES_REQUESTED
    evidence = integrates no productive code
    effect = no baseline tagged; 0 of 5 measures
    owner = Implementer, Integrator, Software Architect
  }
  class "Change Request#F1\nconsumed-defect" as M2 <<Major>> {
    defect = ledger omits Issue #13 (cr:logged, major)
    effect = no role reads that PR #1 must move to iteration/E2
    owner = Change Control Manager
  }
  class "Use-Case Model#F2\ntrace-gap" as M3 <<Major>> {
    defect = SEQ-002, SEQ-008 links SUSPECT -> System Analyst
    effect = the UC-003 and UC-002 edges are unreviewed
    owner = System Analyst
  }
}

package "The seven Minor findings - the owner's next turn" {
  class "Software Architecture Document#F5, #F6" as N1 <<Minor>>
  class "Iteration Plan#F7" as N2 <<Minor>>
  class "Test Evaluation Summary#F3, #F5, #F6" as N3 <<Minor>>
  class "Test Case#F2" as N4 <<Minor>>
}

package "Clean on this lens" {
  class "Design Model, Supplementary Specification, Vision, Risk List, Development Case" as C <<clean>> {
    points = all Pass
    note = Design Model 19 Pass, 2 NotApplicable (capsules)
  }
}

M1 --> V : holds the milestone
M2 --> V : holds the milestone
M3 --> V : holds the milestone
N1 --> V : does not hold
N2 --> V : does not hold
N3 --> V : does not hold
N4 --> V : does not hold
C --> V : no finding

note bottom of V
  This lens gives no verdict to a pull request: PR #9 is the Software
  Architect's gate, the Integrator delivers it, and the sanction is the
  Management Reviewer's with the stakeholder. Nothing here marks the
  milestone, the iteration or the phase as achieved.
end note
@enduml
```

**What this lens tells the milestone.**

- **The baseline holds on paper and not in the SCM.** The architecture baseline is complete and internally consistent — the decomposition agrees with the Use-Case Model, every boundary is an interface, the store holds every invariant a race could break, and the design realizations cover all eleven use cases with their declared paths. What the LCA requires beyond the documents is an *architecture proven*: `PR #9` integrates a skeleton, the Architecture Baseline Gate requests changes, no baseline is tagged and the five measures have no subject to run against.
- **Nothing about the baseline documents requires a scope decision.** No Critical finding is open, no `[SCOPE_QUESTION]` stands, so this lens puts no question to the stakeholder and recommends no scope change. Declared scope is neither cut nor deferred; the remedy for a phase that cannot close is another Elaboration iteration (R008's contingency, already planned as Elaboration 3 in the Iteration Plan).
- **The rework is bounded and named.** `Implementation Model#F8` (the press key the clocking card must carry into a retry — Coverage Gaps rank 1, exposure 15), `Implementation Model#F2` (the `NewsStore`, `CategoryLinkRepository`, Pages-layer and PostgreSQL export tests), `Issue #10` (the PostgreSQL 18 service in the CI `test` job) and `Issue #13` (the productive branch on the `iteration/E2` integration line) are the four items between this milestone and a measurable architecture.
- **Five artifacts are clean on this lens and carry no finding:** Design Model, Supplementary Specification, Vision, Risk List and Development Case — every point of their lists Pass; their content is what the next role builds on.
- **This lens's own findings close at its next turn**, on the corrected content, or are recorded again under their key.

### Business Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Disposition — Elaboration iteration 2, business modeling lens

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4.**

DC §4 classification recorded by the Process Engineer at the LCA: `isBusinessProcessLed = false` — the declared scope carries eleven functional requirements realising three discrete employee self-service areas (clocking with HR correction and CSV export, HR news publication read-only, employee directory read from AD); no end-to-end business process is modelled, automated or optimised. The Development Case sustains it: Business Modeling INACTIVE, the Business Process Analyst takes no stage in any phase, the Business Reviewer lens keeps its place in the milestone review sequence and inspects what the milestone puts before it.

This milestone puts **0 artifacts and 0 findings** before this lens. The Inception and Elaboration 1 INACTIVE verdicts are sustained.

```plantuml
@startuml
title Business Modeling lens at LCA - Elaboration iteration 2: recorded tailoring, and what the milestone puts before this lens

hide empty members
skinparam classAttributeIconSize 0

package "Recorded tailoring - unchanged through Elaboration" {
  class "DC section 4: business-process-led = false" as CLS <<recorded>> {
    classifiedAt = 2026-12-25, ProcessEngineer
    rationale = three discrete self-service areas
    effect = discipline INACTIVE in every phase
  }
  class "Development Case - Disciplines and Intensity" as DC <<recorded>> {
    Business Modeling = INACTIVE
    BusinessProcessAnalyst = no stage
    BusinessReviewer = keeps its place in the review sequence
  }
}

package "Assigned to this lens at this milestone (Work Order)" {
  class "Artifacts to inspect" as A <<count>> {
    assigned = 0
    stillWithoutInspection = 0
    alreadyInspected = 0
  }
  class "Open findings of the BusinessReviewer lens" as F <<count>> {
    open = 0
    toClose = 0
    toReRecord = 0
  }
}

package "Business modeling elements the discipline would owe if ACTIVE" {
  class "Business actors / workers / entities" as EL <<absent>>
  class "BUC model + use-case diagram" as BUC <<absent>>
  class "BUC realizations + activity diagrams" as REA <<absent>>
  class "Business rules with ID, source, attachment" as BR <<absent>>
  class "Derivation bridge - worker to system actor" as DBR <<absent>>
}

package "What the Use-Case Model actually carries" {
  class "Use-Case Model - Elaboration" as UCM <<present>> {
    businessSections = 0
    useCases = UC-001 .. UC-011 at system level
    actors = system actors and external systems
  }
  class "Declared constraints CON-001 .. CON-016" as CON <<present>> {
    home = Supplementary Specification
    owner = Requirements discipline
  }
}

CLS --> DC : sustained, not silently changed
DC --> A : assigns nothing to this lens
A --> EL : nothing to inspect, nothing due
F --> A : no finding to close or re-record
UCM --> EL : verified - zero business sections
UCM --> BUC : verified - no business use case stereotype
CON --> BR : business rules held outside BM

note bottom of A
  Business Modeling is INACTIVE: the absence of a business model is the
  recorded classification, not a defect. No finding is recorded, no
  question is put to the stakeholder.
end note

note bottom of UCM
  Nothing here marks the LCA milestone, this iteration or the phase
  as achieved.
end note
@enduml
```

| Question the business modeling lens asks at this LCA | Answer |
|---|---|
| Does the recorded classification still hold at Elaboration? | Yes — `isBusinessProcessLed = false`, sustained by the Development Case; the tailoring was not silently changed and no business section appeared in the Use-Case Model |
| Is a business model due at this milestone? | No — Business Modeling is INACTIVE at every intensity of the canonical matrix; no business modeling artifact is registered |
| Is there a BUC to test for the three-part completeness rule, a realization to count for coverage, or a derivation bridge to assess? | No — no BUC, no worker, no entity. The derivation bridge is FR-001 – FR-011 → UC-001 – UC-011, and the milestone facts report no declared requirement left untraced |
| Is there a business rules document to audit for ID, source, attachment and testable condition? | No — the declared business constraints CON-001 – CON-016 sit in the Supplementary Specification under the Requirements discipline |
| Is a Glossary owed? | No — its §5.2 trigger is NOT FIRED; no specialist, regulated or legal vocabulary requiring stakeholder-validated definitions |
| Is the Business-to-System Derivation Readiness Gate this lens's to issue? | No — with no business model the gate is vacuous; derivation runs from the declared requirements through UC-001 – UC-011 and is the Requirements lens's to gate |

**Conclusion.** Business Modeling is correctly INACTIVE for this engagement. No findings, no recommendations, no action carried into Construction. Business Modeling is out of scope for the LCA milestone and the Construction discipline may treat this lens as satisfied at zero surface.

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
