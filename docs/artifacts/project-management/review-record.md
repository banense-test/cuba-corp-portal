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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Management Reviewer — project management lens, LCA milestone review, Elaboration iteration 2
- Work order date: 2026-12-26
- Artifacts inspected at this milestone: Risk List, Iteration Plan, Iteration Assessment (3 of 3 of the lens's assigned artifacts)
- Findings recorded by this lens at this milestone: 4 — 0 Critical, 1 Major, 3 Minor
- Prior findings of this lens reconciled at this milestone: 3 — closed as Resolved 3, Deferred 0, Rejected 0, re-recorded 0
- Moderation round 1: 1 concern on this lens's inspection — `Iteration Assessment` point `ITA-OBJECTIVES` — answered and upheld with `Iteration Assessment#F3`; the point re-recorded Fail naming it
- Verdict recommended: NO-GO — the LCA milestone is not sanctioned at Elaboration 2; Elaboration iterates (Elaboration 3)
- Stakeholder sanction: not asked at this review — no Critical finding is open; the Review Coordinator moderates first and the Management Reviewer puts the milestone question once the review is satisfactory

### Review Coordinator lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

| Field | Value |
|---|---|
| Phase | Elaboration |
| Status | Draft |
| Milestone Target | LCA (end of Elaboration) — not yet achieved |
| Review event | LCA milestone review, Elaboration iteration 2 |
| Work order date | 2026-12-26 |
| Moderation round | 1 of at most 3 — OPEN |
| Milestone verdict | not achieved |

- Moderation round: 1 of at most 3 — OPEN; 4 concerns raised, no answer recorded yet
- Lens participation in this review: Technical/Reviewer EXECUTED; Business/BusinessReviewer EXECUTED — nothing to inspect (INACTIVE, did not evaluate this review, never a verdict); Management/ManagementReviewer EXECUTED
- Inspection coverage in this review: Reviewer inspected 11 of 11 of its artifacts; Business Reviewer had nothing to inspect; Management Reviewer inspected 3 of 3 of its artifacts
- Concerns raised by this moderation: 4 — all VerdictsHold
- Findings open at this milestone: 17 records — 0 Critical, 5 Major, 11 Minor, 1 Info
- Milestone verdict: not achieved — no Critical finding is open, so nothing escalates to the stakeholder; five open Major findings stand in front of the sanction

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
  class "Vision\n12 points - 12 Pass" as A2 <<Pass>>
  class "Supplementary Specification\n10 points - 10 Pass" as A4 <<Pass>>
  class "Risk List\n11 points - 11 Pass" as A5 <<Pass>>
  class "Design Model\n21 points - 19 Pass, 2 NotApplicable\n(capsule points, real-time-system = false)" as A9 <<Pass>>
}

package "One failing point" {
  class "Development Case\n13 points - 12 Pass\nFAIL IARI-DOC -> F2 Minor" as A1 <<Fail>>
  class "Iteration Plan\n13 points - 12 Pass\nFAIL IARI-COPY -> F7 Minor" as A6 <<Fail>>
  class "Software Architecture Document\n16 points - 15 Pass\nFAIL IARI-COPY -> F5 Minor" as A7 <<Fail>>
  class "Test Case\n14 points - 13 Pass\nFAIL IARI-COPY -> F2 Minor" as A10 <<Fail>>
}

package "Several failing points" {
  class "Use-Case Model\n29 points - 18 Pass, 9 NotApplicable (BIZ-*)\nFAIL IARI-TRACE -> F2 Major, IARI-DOC -> F3 Minor" as A3 <<Fail>>
  class "Test Evaluation Summary\n9 points - 5 Pass\nFAIL IARI-COPY -> F5, IARI-SCM -> F3,\nTES-DEFECTS -> F6, IARI-DOC -> F7" as A8 <<Fail>>
  class "Change Request\n12 points - 9 Pass, 1 NotApplicable (CRQ-RELEASE)\nFAIL IARI-SCM and CRQ-OPEN -> F1 Major" as A11 <<Fail>>
}

note bottom
  11 of 11 artifacts of the Work Order inspected at this milestone.
  160 points answered in total: 136 Pass, 12 NotApplicable, 12 Fail.
  Each Fail names the finding recorded for it.
  IARI-DOC was re-recorded Fail on Test Evaluation Summary, Use-Case Model
  and Development Case after moderation round 1 showed the artifact's own
  text defeated the Pass.
end note
@enduml
```

| Artifact inspected | Points | Pass | NotApplicable | Fail |
|---|---|---|---|---|
| Development Case | 13 | 12 | 0 | 1 — IARI-DOC (Development Case#F2) |
| Vision | 12 | 12 | 0 | 0 |
| Use-Case Model | 29 | 18 | 9 (BIZ-*, Business Modeling INACTIVE) | 2 — IARI-TRACE (Use-Case Model#F2), IARI-DOC (Use-Case Model#F3) |
| Supplementary Specification | 10 | 10 | 0 | 0 |
| Risk List | 11 | 11 | 0 | 0 |
| Iteration Plan | 13 | 12 | 0 | 1 — IARI-COPY (Iteration Plan#F7) |
| Software Architecture Document | 16 | 15 | 0 | 1 — IARI-COPY (Software Architecture Document#F5) |
| Test Evaluation Summary | 9 | 5 | 0 | 4 — IARI-COPY (F5), IARI-SCM (F3), TES-DEFECTS (F6), IARI-DOC (F7) |
| Design Model | 21 | 19 | 2 (DSM-CAPSULES, DSM-CAPSULE-BEHAVIOUR) | 0 |
| Test Case | 14 | 13 | 0 | 1 — IARI-COPY (Test Case#F2) |
| Change Request | 12 | 9 | 1 (CRQ-RELEASE — Elaboration, no release gate) | 2 — IARI-SCM, CRQ-OPEN (Change Request#F1) |
| **Total** | **160** | **136** | **12** | **12** |

**Moderation round 1 — three IARI-DOC verdicts re-recorded Fail.** The Review Coordinator questioned the `IARI-DOC` Pass of this lens on Test Evaluation Summary, Use-Case Model and Development Case. Each concern was verified against the artifact's own text and upheld: the Test Evaluation Summary body opens "No architecture measure has been taken in Elaboration 1" and heads its coverage column "Coverage in Elaboration 1"; the Use-Case Diagram is titled "Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)"; the organization-baseline diagram is titled "Organization baseline - roles at work in Elaboration 1, disciplines active, tool references". Each artifact carries one finding for it (Test Evaluation Summary#F7, Use-Case Model#F3, Development Case#F2, all Minor, `contained-defect`), the point fails naming that finding, and the concern is upheld with its key.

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
| Does no line but Document Control date itself to another iteration | the diagram captions and section bodies of Development Case, Use-Case Model and Test Evaluation Summary, read against Document Control |

### Management Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Review event: LCA milestone review, Elaboration iteration 2, project management lens (Management Reviewer)
- Work order date: 2026-12-26
- Review type: Lifecycle Milestone Review (LCA) — exit-criteria lens, not feasibility and not completion

**Artifacts inspected, each against its own inspection list (`get_inspection_checklist`):**

| Artifact | Points | Pass | Fail | NotApplicable |
|---|---|---|---|---|
| Risk List | 11 | 10 | 1 (IARI-COPY — Risk List#F2) | 0 |
| Iteration Plan | 13 | 12 | 1 (IARI-COPY — Iteration Plan#F6) | 1 (ITP-ACCEPTANCE — no AC-NNN declared) |
| Iteration Assessment | 8 | 6 | 2 (ITA-OBJECTIVES and IARI-COPY — Iteration Assessment#F3) | 0 |

**Moderation round 1 — concern 1 on `ITA-OBJECTIVES`, upheld.** The Review Coordinator questioned the Verdict recorded on the Iteration Assessment's `ITA-OBJECTIVES` point, quoting the evidence of row 6 of "The seven objectives the Iteration Plan stated". The finding ledger was read for both findings that row names: `Software Architecture Document#F1` and `Test Evaluation Summary#F1` each carry a resolution with status **Resolved**, recorded by the Reviewer in Elaboration iteration 1. The concern holds — row 6's "Not met" rests on a status no finding entry carries. The finding `Iteration Assessment#F3` (Major, `consumed-defect`) was recorded for it, the `ITA-OBJECTIVES` and `IARI-COPY` points re-recorded Fail naming it, and the concern answered with its key.

**Upstream artifacts read to judge them:** the Risk List, the Iteration Plan and the Iteration Assessment in full — the three artifacts this lens owns the inspection of at this milestone — with the Iteration Assessment's exit-criteria record, the Risk List's Scoring record and the Iteration Plan's readiness assessment read against one another, and the trace graph read with `model_query_traces` for R001 – R009. The finding ledger was read for the Iteration Assessment, the Software Architecture Document, the Test Evaluation Summary and the project's open findings, to verify the statuses the Iteration Assessment states.

**Criteria applied at this review:**

| Criterion | What it asks at the LCA |
|---|---|
| Architecture stability | Is the architecture baselined, certified and stable enough to build on? |
| Risk retirement | Have the high-magnitude technical risks a decreasing trend line on evidence — a recorded measure, not a design decision that names a mechanism? |
| Iteration objective traceability | Does the Iteration Assessment evaluate the iteration against the objectives the Iteration Plan stated, not against what happened to be delivered? |
| Plan feasibility | Is the plan of record sized in the two currencies the system measures, with no token box the project did not declare, and no declared scope cut or deferred against one? |
| Milestone criteria coverage | Is every LCA exit criterion answered with a pass or fail and the evidence that decides it? |
| Stakeholder acceptability | Obtained by asking the stakeholder at the sanction, once the review is satisfactory — not recorded as a defect when unasked |
| Verdict clarity | An unambiguous verdict: Go, No-Go or Conditional with its conditions |

**Entry state verified before reviewing:** all thirteen artifacts are registered at Elaboration, Draft; the three management artifacts read at this milestone are the current ones — the Iteration Assessment written by the Project Manager at the iteration close, the Risk List re-scored at that close, and the Iteration Plan restated for Elaboration 3. No artifact read at this review was a placeholder.

**What this lens did not review:** the technical artifacts carry the technical and code-review lenses' inspections (eleven artifacts, Reviewer; the Implementation Model, Code Reviewer); Business Modeling is INACTIVE (`business-process-led = false`) and was inspected by no lens.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Review Scope and Criteria — moderation, Elaboration iteration 2

Moderation round 2 of at most 3 of the LCA milestone review. This block records the moderation of the lenses' inspections: every artifact an executed lens inspected is read against every verdict recorded on it, and against the artifact that declares each element it cites. No finding is recorded here, no inspection is recorded here, no question is put to the stakeholder here.

```plantuml
@startuml
title Moderation round 2 of at most 3 - LCA milestone review, Elaboration iteration 2

start

partition "Read what round 1 left" {
  :read_artifact_inspections - the four concerns of round 1, each with its lens's answer;
  :read_artifact_findings - 21 records open: 0 Critical, 6 Major, 14 Minor, 1 Info on 10 artifacts;
}

partition "Verify the re-inspections against the artifacts" {
  :read the Test Evaluation Summary, the Iteration Assessment, the Change Request status and the trace chain;
  if (does the artifact's own text defeat a verdict the lens gave?) then (yes)
    :raise_inspection_concern on that lens;
  else (no)
    :no concern raised this round;
  endif
  :each of the four upheld concerns carries the finding recorded for it;
}

partition "Close the round" {
  :the review is satisfactory - 4 of 4 concerns answered and upheld, none without an answer;
  :no Critical finding open - nothing escalates to the stakeholder, no question is put by this lens;
  :six Major findings hold the LCA milestone - not achieved;
  :record_milestone_auto_iterate, requiresIteration false;
}

stop
@enduml
```

#### Lens participation and inspection coverage — as the Work Order states them

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 artifacts inspected, every point answered; 3 concerns raised on its inspection — 3 upheld, 0 dismissed, 0 without an answer |
| Business / BusinessReviewer | INACTIVE — did not evaluate this review | Nothing to inspect; Business Modeling INACTIVE (`business-process-led = false`, Development Case) |
| Management / ManagementReviewer | EXECUTED | 3 of 3 artifacts inspected, every point answered; 1 concern raised on its inspection — 1 upheld, 0 dismissed, 0 without an answer |

#### What this round verified, and against what

| Question the moderation asks | Input | Outcome |
|---|---|---|
| Does the artifact's own text defeat a Pass or NotApplicable verdict? | `read_artifact_inspections` for the re-recorded verdicts, read against the artifact each was recorded on | No concern — the round-1 re-recordings are on the artifacts' own text; the `SEQ-002 → UC-003` «SUSPECT» link that the Management Reviewer's finding names also stands at `read_artifact_inspections` |
| Does a repeated value differ from the one its owner gives? | The Risk List Scoring record (`R008` P5 × I4 = 20, `R003` P3 × I5 = 15) read against the artifacts that repeat an exposure | No new concern — the exposures the artifacts repeat are the ones the lenses already recorded, in the findings this round leaves open |
| Does an open finding hold against what the artifact and what it cites show? | `read_artifact(Change Request, section="Decisions and Status")` against the tracker; `get_trace_chain(rootId=UC-003, maxDepth=4)` | Both hold — `Issue #13` absent from the ledger's five open rows (`Change Request#F1`); `SEQ-002` still «SUSPECT → System Analyst» (`Use-Case Model#F2`) |
| Were the round-1 concerns answered? | `read_artifact_inspections` — every verdict, and each concern with its answer | Yes — 4 of 4 answered and upheld, each naming the finding recorded for it |

#### The consolidated finding ledger — this milestone

Copied from `read_artifact_findings`: 17 open records on 10 artifacts — 0 Critical, 5 Major, 11 Minor, 1 Info. No finding is added, closed or re-worded in this block.

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Implementation Model | F2 | Code Reviewer | Major | `untested-delivery` |
| Implementation Model | F8 | Code Reviewer | Major | `design-divergence` |
| Use-Case Model | F2 | Reviewer | Major | `trace-gap` |
| Change Request | F1 | Reviewer | Major | `consumed-defect` |
| Software Architecture Document | F5 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F6 | Reviewer | Minor | `contained-defect` |
| Risk List | F2 | Management Reviewer | Minor | `contained-defect` |
| Iteration Plan | F7 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F6 | Management Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F5 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F6 | Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F2 | Management Reviewer | Minor | `contained-defect` |
| Test Case | F2 | Reviewer | Minor | `contained-defect` |
| Implementation Model | F9 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F10 | Code Reviewer | Info | `observation` |

#### Review effectiveness — this review event

| Measure | This review (LCA, Elaboration iteration 2) |
|---|---|
| Review coverage — Reviewer lens | 11 of 11 assigned artifacts, every point of each list answered |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts, every point answered |
| Review coverage — Business Reviewer lens | Nothing to inspect — Business Modeling INACTIVE |
| Findings open at this milestone | 21 records — 0 Critical, 6 Major, 14 Minor, 1 Info |
| Concerns raised by this moderation | 4 — all `VerdictsHold`, 4 upheld, 0 dismissed, 0 without an answer |
| Rework effort measured | Not measurable at this round: no corrective work is recorded against a finding, and this project measures effort in tokens and elapsed time only |

Defect removal efficiency is not reportable: no test has executed — the Test Evaluation Summary records 0 of 5 architecture measures taken — so the denominator does not exist. Defect density per KLOC is not reportable: no source line count is recorded in any artifact read this round. No prior review event's figure is quoted as a trend.

#### Escalation state

| Escalation item | This round |
|---|---|
| Open Critical findings escalated to the stakeholder | 0 — no Critical finding exists in this phase |
| Findings overdue against a deadline | 0 — no finding carries a deadline; this round sets none |
| Non-compliance with review procedure | None — Reviewer 11 of 11, Management Reviewer 3 of 3, every point answered |
| Concerns still unanswered after the second call | 0 — this is the first call of round 1 |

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

<!-- review: Elaboration I2 -->

#### Findings — Elaboration iteration 2, technical lens

Thirteen findings of this lens stand at this milestone: 0 Critical, 3 Major, 10 Minor. Two of them are prior findings recorded again under their `findingKey` (Test Evaluation Summary#F3 Minor; Implementation Model#F1 Major); eleven are new, three of them recorded in moderation round 1 for the IARI-DOC defects the artifact's own text carried. Thirteen prior findings of this lens were closed as Resolved in the reconciliation state before any new defect was recorded.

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

package "Minor - 10" {
  class "Software Architecture Document#F5, #F6\ncontained-defect\nR008 exposure 16 vs 20; confrontation order" as N1 <<Minor>>
  class "Iteration Plan#F7\ncontained-defect\nR008 exposure 16 vs 20" as N2 <<Minor>>
  class "Test Evaluation Summary#F3, #F5, #F6\ncontained-defect\nCI run superseded; R008 exposure; issues omitted" as N3 <<Minor>>
  class "Test Case#F2\ncontained-defect\nR008 exposure 16 vs 20" as N4 <<Minor>>
  class "Use-Case Model#F3\ncontained-defect\ndiagram title dates it to iteration 1" as N5 <<Minor>>
  class "Development Case#F2\ncontained-defect\nbaseline diagram titled Elaboration 1" as N6 <<Minor>>
  class "Test Evaluation Summary#F7\ncontained-defect\nbody dates it to Elaboration 1" as N7 <<Minor>>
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
N5 --> R2 : recorded in moderation round 1
N6 --> R2 : recorded in moderation round 1
N7 --> R2 : recorded in moderation round 1

note bottom of M3
  The one finding that decides the milestone: the E2 iteration-close
  PR integrates no productive code, the Software Architect's
  Architecture Baseline Gate holds it, no baseline is tagged and no
  architecture measure can run.
end note

note bottom of N7
  F3, F2 and F7 are the three IARI-DOC defects moderation round 1
  showed the artifact's own text carried. The Pass recorded on that
  point was defeated by a quote; the verdict is re-recorded Fail and
  the concern upheld.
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

Approved on the technical lens with one Major and one Minor finding. Use-Case Model#F1 is closed as Resolved: the SCR-02 screen-inventory row now names UC-003 through the HR-only `[Export CSV (HR)]` control and the screen inventory is one set with the Design Model. All eleven use cases are specified at Elaboration depth, 1:1 to FR-001 – FR-011, with the three High-volatility use cases (UC-001, UC-003, UC-010) agreeing with the architecture.

- **Use-Case Model#F2** (Major, `trace-gap`) — two trace links into this artifact stand «SUSPECT → System Analyst» in the trace tree: SEQ-002 → UC-003 and SEQ-008 → UC-002 (Realizes). The Design Model changed both realizations — SEQ-002 gained the second export entry point (UC-003 A4 / UC-002 A4) and SEQ-008 gained the branch that renders the control — and the System Analyst, steward of the trace repository, has not reviewed the changed end. The System Analyst reviews the two realizations against the flows this artifact already declares and clears both links.
- **Use-Case Model#F3** (Minor, `contained-defect`) — the Use-Case Diagram caption dates the artifact to another iteration: its PlantUML title reads "Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)", while this review closes Elaboration iteration 2. A diagram title is not Document Control; the artifact's own caption places it in Elaboration iteration 1. *Remediation:* drop the iteration qualifier from the title and check the remaining diagram captions for the same dating.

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

Four Minor findings stand: Test Evaluation Summary#F2 (Issue #6 listed) and #F4 (High-risk count dropped, R008 row added) are closed as Resolved; #F3 is recorded again, #F5 and #F6 stand, and #F7 was recorded in moderation round 1.

- **Test Evaluation Summary#F3** (Minor, `contained-defect`, recorded again) — the summary still cites run 51960603471 at `3bf724b8` as "the CI signal of this iteration" while `main` now stands at run 51961594495, commit `b36ad169` — the build the Test Case records as the build under test. One build per summary and Test Case.
- **Test Evaluation Summary#F5** (Minor, `contained-defect`) — R008 stated at P4 × I4 = 16 in "Testing risks", in "Measures taken against the mission" and in §Conclusions while the Risk List holds 20, in an artifact that opens the same table with "the scores are cited from the Risk List, which owns them".
- **Test Evaluation Summary#F6** (Minor, `contained-defect`) — "Defects and Incidents" omits two open `nature:defect` issues: Issue #13 (`severity:major`, `priority:high`, `cr:logged` — PR #1 targets the superseded workspace `iteration/E1`) and Issue #12 (`severity:minor`, `priority:low`).
- **Test Evaluation Summary#F7** (Minor, `contained-defect`) — the artifact dates itself to Elaboration iteration 1 throughout its body, an iteration other than the one this review closes. §Test Summary opens "No architecture measure has been taken in Elaboration 1: no product path reaches the mechanisms the iteration's risks turn on"; the "Testability per declared requirement" table's coverage column is headed "Coverage in Elaboration 1"; the "Measures taken against the mission" table names "Elaboration 2, Tester" as the stage that takes each of the five measures; and the test-workflow diagram carries a partition "Elaboration 2 - the measures this iteration leaves open". *Remediation:* restate every iteration-dating line to the iteration this review closes — the §Test Summary opening sentence, the coverage column header, every "Stage that takes it" cell and the diagram partition — so Document Control stays the only carrier of the iteration and milestone metadata.

The mission verdict itself holds: 0 of 5 architecture measures taken, 57 of 57 test cases Blocked, the blocker named (Issue #6).

#### Test Case

One Minor finding stands; Test Case#F1 is closed as Resolved (the High-risk count is gone and an R008 row is in "What no test confronts").

- **Test Case#F2** (Minor, `contained-defect`) — three occurrences attribute R008 at P4 × I4 = 16 to the Risk List ("as the Risk List scores it" — the coverage-map note, the "What no test confronts" row and the Coverage Gaps closing paragraph) while the Risk List now scores R008 at P5 × I4 = 20. Restate to 20 or drop the figure and cite the identifier.

Traceability: TC-001 – TC-057 each carry a `Tests` edge (66 registered); every UC-001 – UC-011 and NFR-001 – NFR-004 is reached; the twenty uncovered ideas are enumerated in Coverage Gaps with their exposure, rank 1 (exposure 15, the press key the clocking card must carry) at the top.

#### Change Request

- **Change Request#F1** (Major, `consumed-defect`) — the ledger every role reads to find the change request that names it is stale: the tracker holds eight change-request issues with six open, while the Register lists seven, the Register metrics count five open, and "Decisions and Status" carries five rows. The missing one is Issue #13 — `change-request`, `cr:logged`, `severity:major`, `priority:high`, raised by the Integrator at this iteration close: PR #1's base is the superseded workspace `iteration/E1`, so an approved rework would not reach the `iteration/E2` iteration-close PR. No executor reads from this ledger that the productive branch must be moved onto the integration line before the merge. Register Issue #13 with its tracker labels and restate the register and its metrics against the tracker.

#### Development Case

One Minor finding stands; Development Case#F1 (the stale Risk profile count) is closed as Resolved. Twelve of thirteen points Pass: deltas only, no baseline restated, intensity per canonical matrix, Business Modeling INACTIVE on `business-process-led = false`, Discovery INACTIVE per baseline, a verdict with its project fact for each of the six optional triggers, ownership untouched, tool references by path and owner.

- **Development Case#F2** (Minor, `contained-defect`) — the organization-baseline diagram of §Tailoring Overview is titled "Organization baseline - roles at work in Elaboration 1, disciplines active, tool references", dating the artifact to Elaboration iteration 1 while the tailoring this section carries is Elaboration 2's — the optional artifact triggers are re-evaluated at the open of Elaboration 2 and the Risk profile row names the Elaboration 2 close (Implementation Model#F2, Implementation Model#F8). One artifact, two iterations: its caption names the previous one. *Remediation:* remove the iteration number from the diagram title and check the artifact's other captions for the same dating.

### Management Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Findings — Elaboration iteration 2, project management lens

Four findings of this lens stand at this milestone: 0 Critical, 1 Major, 3 Minor. All four are new. Three prior findings of this lens (Iteration Plan#F4 Major, Iteration Plan#F5 Minor, Iteration Assessment#F1 Minor) were closed as Resolved in the reconciliation state before any new defect was recorded; none was deferred, rejected or re-recorded.

`Iteration Assessment#F3` was recorded in moderation round 1, when the Review Coordinator's concern on the `ITA-OBJECTIVES` point was verified against the finding ledger and upheld.

```plantuml
@startuml
title Defect distribution - Management Reviewer lens, LCA milestone, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

package "Major - 1 recorded at this milestone" {
  class "Iteration Assessment#F3\nconsumed-defect\nrow 6 of the objectives the plan stated\nreads Not met on two findings the ledger\nholds Resolved - Software Architecture\nDocument#F1 and Test Evaluation Summary#F1" as M1 <<Major>>
}

package "Minor - 3 recorded at this milestone" {
  class "Iteration Plan#F6\ncontained-defect\nR008 stated at P4 x I4 = 16 in the\ngantt note and the Stretch 4 note;\nthe Risk List holds P5 x I4 = 20" as N1 <<Minor>>
  class "Risk List#F2\ncontained-defect\nthe grant paragraph names R009 among\nthe three highest-exposure risks;\nR005 at exposure 10 outranks it" as N2 <<Minor>>
  class "Iteration Assessment#F2\ncontained-defect\nE8 and V3 assert corrections that the\nSoftware Architecture Document, Test\nEvaluation Summary and Test Case do not carry" as N3 <<Minor>>
}

package "Critical - 0" {
  class "Critical" as CRIT <<none>> {
    none
    nothing escalates to the stakeholder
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

N1 --> M1 : recorded at this milestone
N2 --> M1 : recorded at this milestone
N3 --> M1 : recorded at this milestone
RES --> N1 : closure precedes new recording

note bottom
  Iteration Assessment#F3 was recorded when the Review Coordinator's
  concern 1 on ITA-OBJECTIVES was upheld; the point ITA-OBJECTIVES and
  IARI-COPY now read Fail naming it. Inspections recorded at this
  milestone: Risk List 10 Pass / 1 Fail; Iteration Plan 12 Pass /
  1 Fail / 1 NotApplicable; Iteration Assessment 6 Pass / 2 Fail.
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
- **Iteration Assessment#F3** (Major, `consumed-defect`) — row 6 of "The seven objectives the Iteration Plan stated" — "Close what the LCO milestone left" — carries the verdict **Not met** on a finding status the ledger contradicts. Its evidence reads "`Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded", while `read_artifact_findings` returns a resolution with status **Resolved** on both, recorded by the Reviewer in Elaboration iteration 1 — Software Architecture Document#F1 at 2026-12-26T12:03:20Z and Test Evaluation Summary#F1 at 2026-12-26T12:03:21Z — and no finding the LCO milestone left stands open at this milestone. The objective was to close what the LCO left; the record shows it closed and the verdict says it is not. The milestone review's determination of whether the iteration reached the objectives its plan stated rests on this table, so the iteration's outcome is stated one objective short of the ledger. *Remediation:* restate row 6 to **Met**, with the ledger as its evidence — Software Architecture Document#F1 and Test Evaluation Summary#F1 carry a Resolved resolution recorded by the Reviewer in Elaboration iteration 1, and the Minor findings the LCO milestone left are closed; delete the sentence "closure is the Reviewer lens's act and no resolution is recorded", which states a status no finding entry holds. Where the artifact counts the objectives the iteration met against the plan's seven, state four met (1, 3, 6, 7) and three not met (2, 4, 5).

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
    note = row 6 fails on the ledger - Iteration Assessment#F3 Major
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
  The 3 Fail hold the LCA sanction, together with the six Major findings
  open across the Reviewer, Code Reviewer and Management Reviewer lenses.
  The 7 Pass are the management artifacts' own content.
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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Concerns raised in this round — moderation round 1

Four concerns, all `VerdictsHold`, each on a Pass verdict the artifact's own text defeats. Each rests on a quote copied from the artifact it names. No answer is recorded yet.

| # | Lens | Artifact | Point | The verdict it questions | The quote it rests on | Why the quote defeats the verdict |
|---|---|---|---|---|---|---|
| 1 | Reviewer | Test Evaluation Summary | IARI-DOC | Pass — "Document Control: Phase Elaboration, Status Draft, Milestone Target LCA — not yet achieved" | "No architecture measure has been taken in Elaboration 1: no product path reaches the mechanisms the iteration's risks turn on." (§Test Summary) | The artifact's own body dates it to Elaboration 1 — the testability column reads "Coverage in Elaboration 1" and the measures table names Elaboration 2 as the stage that takes them — which is another iteration than the one this review closes |
| 2 | Reviewer | Use-Case Model | IARI-DOC | Pass — "Document Control: Phase Elaboration, Status Draft, Milestone Target end of Elaboration — not yet achieved; the Use-Case Diagram title reads «Elaboration, iteration 1», one diagram caption only" | "title Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)" (§Use-Case Diagram) | The evidence the Pass quotes is itself the defect: the diagram title dates the artifact to Elaboration iteration 1, the iteration this review does not close |
| 3 | Reviewer | Development Case | IARI-DOC | Pass — "Document Control: Phase Elaboration, Status Draft, Milestone Target LCA — not yet achieved" | "title Organization baseline - roles at work in Elaboration 1, disciplines active, tool references" (§Tailoring Overview) | The organization-baseline diagram titles itself to Elaboration 1 while the artifact carries Elaboration 2's tailoring — its triggers are "re-evaluated at the open of Elaboration 2" |
| 4 | Management Reviewer | Iteration Assessment | ITA-OBJECTIVES | Pass — "each with met or not met and the evidence that closes it" | "`Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded" (§Iteration Objectives Reached, the seven objectives the Iteration Plan stated, row 6) | `read_artifact_findings` returns a resolution object with status Resolved for both findings, recorded by the Reviewer in Elaboration iteration 1 — the "Not met" verdict that rests on them states a status the finding ledger contradicts |

#### Answers given to the concerns of an earlier round

None. This is round 1 of this review: no concern of an earlier round exists on this milestone's inspections.

#### Open Critical findings — CONFIRMED

None. No finding of severity Critical is open on any artifact of this phase; no Critical finding is confirmed and nothing escalates to the stakeholder through this lens.

```
[FINDINGS] read=all 21 open records across Iteration Plan, Risk List, Software Architecture Document, Test Evaluation Summary, Implementation Model, Development Case, Use-Case Model, Iteration Assessment, Test Case, Change Request (project-wide read_artifact_findings), unread=none, open Critical=0 [], open Major=6 [Implementation Model#F1, Implementation Model#F2, Implementation Model#F8, Use-Case Model#F2, Iteration Assessment#F3, Change Request#F1]
```

#### Concerns raised in this round — moderation round 2

None. Every verdict recorded by an executed lens was read against the artifact it was recorded on, and against the artifact that declares each element it cites. No Pass verdict is defeated by the artifact's own text; no artifact contradicts the artifact that declares an element it cites; no repeated value differs from the one its owner gives; no open finding is shown not to hold by what the artifact and its sources show.

Two checks against their sources confirmed that a verdict and an open finding still hold:

| Check | Read | Result |
|---|---|---|
| `Change Request` — "Decisions and Status" read against the tracker: does the ledger's omission that `Change Request#F1` records still stand? | `read_artifact(Change Request, section="Decisions and Status")` | Five open rows — `Issue #6`, `#10`, `#11`, `#12`, `#4`; `Issue #13` absent. `Change Request#F1` holds |
| `get_trace_chain(UC-003)` — do the two links `Use-Case Model#F2` records still stand unreviewed? | `get_trace_chain(rootId=UC-003, maxDepth=4)` | `SEQ-002 (Logical/Sequence) [Realizes] «SUSPECT → System Analyst»`. `Use-Case Model#F2` holds |

#### The concerns of round 1 — the answers given to them

| # | Lens | Artifact | Point | The quote the concern rested on | Answer | Finding |
|---|---|---|---|---|---|---|
| 1 | Reviewer | Test Evaluation Summary | IARI-DOC | "No architecture measure has been taken in Elaboration 1: no product path reaches the mechanisms the iteration's risks turn on." (§Test Summary) | Upheld — point re-recorded Fail | Test Evaluation Summary#F7 |
| 2 | Reviewer | Use-Case Model | IARI-DOC | "title Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)" (§Use-Case Diagram) | Upheld — point re-recorded Fail | Use-Case Model#F3 |
| 3 | Reviewer | Development Case | IARI-DOC | "title Organization baseline - roles at work in Elaboration 1, disciplines active, tool references" (§Tailoring Overview) | Upheld — point re-recorded Fail | Development Case#F2 |
| 4 | Management Reviewer | Iteration Assessment | ITA-OBJECTIVES | "`Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded" (§Iteration Objectives Reached, row 6) | Upheld — point re-recorded Fail | Iteration Assessment#F3 |

Four concerns raised in round 1: four upheld, none dismissed, none left without an answer. Each lens re-recorded the point Fail naming the finding it recorded for it. No further concern was raised in round 2, so the moderation closes here.

#### Concerns raised in this review

Four concerns, all `VerdictsHold`, each on a Pass verdict the artifact's own text defeats. Each rests on a quote copied from the artifact it names. All four were answered: upheld, and the point re-recorded Fail naming the finding recorded for it. Moderation round 2 raised none — every verdict of every executed lens was read against the artifact it was recorded on and against the artifact that declares each element it cites, and none is defeated.

| # | Lens | Artifact | Point | The quote the concern rests on | Answer | Finding |
|---|---|---|---|---|---|---|
| 1 | Reviewer | Test Evaluation Summary | IARI-DOC | "No architecture measure has been taken in Elaboration 1: no product path reaches the mechanisms the iteration's risks turn on." (§Test Summary) | Upheld — point re-recorded Fail | Test Evaluation Summary#F7 |
| 2 | Reviewer | Use-Case Model | IARI-DOC | "title Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)" (§Use-Case Diagram) | Upheld — point re-recorded Fail | Use-Case Model#F3 |
| 3 | Reviewer | Development Case | IARI-DOC | "title Organization baseline - roles at work in Elaboration 1, disciplines active, tool references" (§Tailoring Overview) | Upheld — point re-recorded Fail | Development Case#F2 |
| 4 | Management Reviewer | Iteration Assessment | ITA-OBJECTIVES | "`Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded" (§Iteration Objectives Reached, row 6) | Upheld — point re-recorded Fail | Iteration Assessment#F3 |

Four raised, four upheld, none dismissed, none left without an answer.

Two checks against their sources confirmed that an open finding still holds:

| Check | Read | Result |
|---|---|---|
| `Change Request` — "Decisions and Status" read against the tracker: does the ledger's omission that `Change Request#F1` records still stand? | `read_artifact(Change Request, section="Decisions and Status")` | Five open rows — `Issue #6`, `#10`, `#11`, `#12`, `#4`; `Issue #13` absent. `Change Request#F1` holds |
| `get_trace_chain(UC-003)` — do the two links `Use-Case Model#F2` records still stand unreviewed? | `get_trace_chain(rootId=UC-003, maxDepth=4)` | `SEQ-002 (Logical/Sequence) [Realizes] «SUSPECT → System Analyst»`. `Use-Case Model#F2` holds |

#### The consolidated finding ledger — this milestone

Copied from `read_artifact_findings`: 21 open records on 10 artifacts — 0 Critical, 6 Major, 14 Minor, 1 Info. No finding is added, closed or re-worded in this block.

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Implementation Model | F2 | Code Reviewer | Major | `untested-delivery` |
| Implementation Model | F8 | Code Reviewer | Major | `design-divergence` |
| Use-Case Model | F2 | Reviewer | Major | `trace-gap` |
| Change Request | F1 | Reviewer | Major | `consumed-defect` |
| Iteration Assessment | F3 | Management Reviewer | Major | `consumed-defect` |
| Software Architecture Document | F5 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F6 | Reviewer | Minor | `contained-defect` |
| Risk List | F2 | Management Reviewer | Minor | `contained-defect` |
| Iteration Plan | F7 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F6 | Management Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F5 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F6 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F7 | Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F2 | Management Reviewer | Minor | `contained-defect` |
| Test Case | F2 | Reviewer | Minor | `contained-defect` |
| Development Case | F2 | Reviewer | Minor | `contained-defect` |
| Use-Case Model | F3 | Reviewer | Minor | `contained-defect` |
| Implementation Model | F9 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F10 | Code Reviewer | Info | `observation` |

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

**Moderation round 1 — three concerns answered, all upheld.** The Review Coordinator questioned the `IARI-DOC` Pass this lens recorded on three artifacts. Each concern was verified against the artifact's own text and upheld, the point re-recorded Fail naming its finding, and the concern answered with that key.

| Artifact | Concern | Quote the concern rests on | Disposition | Finding |
|---|---|---|---|---|
| Test Evaluation Summary | IARI-DOC, concern 1 | "No architecture measure has been taken in Elaboration 1 …" (§Test Summary) | Upheld — the body dates the artifact to Elaboration 1: the §Test Summary opening, the "Coverage in Elaboration 1" column header, "Elaboration 2, Tester" as the stage that takes the measures, the diagram partition naming Elaboration 2 | Test Evaluation Summary#F7 |
| Use-Case Model | IARI-DOC, concern 1 | "title Cuba Corp Portal - Use-Case Diagram (Elaboration, iteration 1)" (§Use-Case Diagram) | Upheld — the diagram caption dates the artifact to Elaboration iteration 1; a diagram title is not Document Control | Use-Case Model#F3 |
| Development Case | IARI-DOC, concern 1 | "title Organization baseline - roles at work in Elaboration 1, disciplines active, tool references" (§Tailoring Overview) | Upheld — the organization-baseline caption dates the artifact to Elaboration 1 while the tailoring it carries is Elaboration 2's | Development Case#F2 |

**Actions that follow from this milestone.** Each is the owner's work on the artifact it names; no action is a scope cut, a deferral, or a parallel role added.

1. **The one thing that decides the LCA.** `Implementation Model#F1` — the iterative architecture baseline is not on the integration line. `PR #9` is the Software Architect's gate and reads CHANGES_REQUESTED: its diff carries the idempotent solution sync (`Issue #2`, closed `cr:complete`) and the removal of two stray paths (`Issue #4`), and no productive code. Before any merge: move the productive branch onto `iteration/E2` (`Issue #13`), close `Implementation Model#F8` (the client-held `pressId` on the clocking card) and `#F2` (the `NewsStore`, `CategoryLinkRepository` and Pages-layer tests), provision the PostgreSQL 18 service in the CI `test` job (`Issue #10`), have the Code Reviewer approve it and merge with an APPROVED review state recorded (`Issue #11`), then resubmit the iteration-close PR and tag the baseline.
2. **The risk record.** `Change Request#F1` — register Issue #13 so every role reads from the ledger that the productive branch must move onto the integration line; restate the register and its metrics against the tracker.
3. **The trace chain.** `Use-Case Model#F2` — the System Analyst reviews SEQ-002 against UC-003 and SEQ-008 against UC-002 and clears both «SUSPECT» links.
4. **One score, cited once.** `Software Architecture Document#F5`, `Iteration Plan#F7`, `Test Evaluation Summary#F5`, `Test Case#F2` — the four artifacts that repeat R008's exposure restate it to the P5 × I4 = 20 the Risk List holds, or drop the figure and cite the identifier.
5. **One order.** `Software Architecture Document#F6` — the confrontation order in "What the next iteration inherits" restated to the order §Use-Case View and the Risk List hold: R003 → R006, R001 → R004 → R005.
6. **One build.** `Test Evaluation Summary#F3` — the CI evidence restated against run 51961594495, commit `b36ad169`, the build the Test Case records as the build under test.
7. **Every open defect listed.** `Test Evaluation Summary#F6` — Issue #13 and Issue #12 added to "Defects and Incidents" with their labels and their consequence for the mission.
8. **No line but Document Control dates the artifact to another iteration.** `Test Evaluation Summary#F7`, `Use-Case Model#F3`, `Development Case#F2` — the iteration-dating lines of each artifact (the §Test Summary opening, the coverage column header, the "Stage that takes it" cells and the diagram partition; the Use-Case Diagram title; the organization-baseline title) are restated to the iteration this review closes, or the iteration qualifier is dropped from the title. Document Control stays the only carrier of phase, status and milestone metadata.

**The five architecture measures remain the LCA exit criterion nothing else substitutes for.** No measure is taken (0 of 5; 57 of 57 test cases Blocked); R003, R005, R004, R006 and R001 stand at the score they held; R008 was re-scored upward to P5 × I4 = 20 and R009 raised at P3 × I3 = 9 by the Risk List at this close.

### Management Reviewer lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Resolutions and actions — Elaboration iteration 2, project management lens

Three findings of this lens were open at the open of this milestone. Each was disposed in the reconciliation state, on the artifact's current content, before any new defect was recorded: three closed as **Resolved**; none deferred, none rejected, none re-recorded.

| Artifact | findingKey | Was | Disposition | Basis |
|---|---|---|---|---|
| Iteration Plan | F4 | Major | Resolved | "Risk confronted first" opens on R008 with the work its avoidance names (Issue #6 — Implementation Model#F8 and #F2 — and Issue #2), R009 in the same Implementation stretch, then R003 → R006, R001 → R004 → R005; "What it must add" carries the residual rework |
| Iteration Plan | F5 | Minor | Resolved | "Is anything blocking?" answers Yes — Issue #6 (`severity:blocker`, `priority:critical`, Implementation Model#F3, #F4) with Issue #2, and states neither is a stakeholder gate |
| Iteration Assessment | F1 | Minor | Resolved | The Inception measurement block states the recorded actual of the closed phase: 23,546,362 tokens, 1.1 h agent time, 10.0 h stakeholder queue, 18 agent runs, 10 artifacts |

#### Project health — four axes

```plantuml
@startuml
title Project health scorecard - four axes, Management Reviewer lens, LCA milestone, Elaboration iteration 2

hide empty members
skinparam classAttributeIconSize 0

package "Scope - GREEN" {
  class "Scope" as SCOPE <<axis>> {
    status = Green
    evidence = 11 declared FR realised 1:1 by UC-001 to UC-011
    evidence = 16 CON, 4 NFR, 3 BG carried; no undeclared element
    evidence = no scope cut or deferred against a box
    finding = none
  }
}

package "Schedule - RED" {
  class "Schedule" as SCHED <<axis>> {
    status = Red
    evidence = R008 re-scored upward to P5 x I4 = 20, High
    evidence = the phase needs a third Elaboration iteration
    evidence = 0 of 5 measures; no baseline gate; no baseline tag
    finding = R008, R009 in the Risk List
  }
}

package "Cost - AMBER" {
  class "Cost" as COST <<axis>> {
    status = Amber
    evidence = no token budget declared - no box, no cut
    evidence = Elaboration 2 measured 52,106,813 tokens,
               1:50:08 agent time - below Elaboration 1
    evidence = Elaboration has not closed: no phase actual
    finding = none open of this lens
  }
}

package "Quality - RED" {
  class "Quality" as QUAL <<axis>> {
    status = Red
    evidence = 0 of 5 architecture measures taken
    evidence = PR #1 CHANGES_REQUESTED (review 6514958609)
    evidence = 6 Major findings open across lenses
    finding = Implementation Model#F1,#F2,#F8; Use-Case Model#F2;
               Change Request#F1; Iteration Assessment#F3
  }
}

package "The verdict these four axes force" {
  class "Recommendation" as RECO <<verdict>> {
    verdict = NO-GO - the LCA is not sanctioned at Elaboration 2
    path = Elaboration iterates (Elaboration 3)
    remedy = residual rework of PR #1, CI PostgreSQL service,
             then the five measures
    sanction = not asked at this review; 0 Critical open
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
  the documents and is neither certified nor proven.
end note
@enduml
```

| Axis | Verdict | Evidence |
|---|---|---|
| Scope | Green | Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; no element outside the declared scope; no declared scope cut or deferred |
| Schedule | Red | R008 re-scored to P5 × I4 = 20 and the phase needs a third Elaboration iteration; 0 of 5 architecture measures taken; no Architecture Baseline Gate verdict and no baseline tag; E2, E3, E4, E5, E7, E8 of the iteration's exit criteria not met |
| Cost | Amber | No token budget declared — no box, no cut. Elaboration 2 measured 52,106,813 tokens and 1:50:08 of agent time, below Elaboration 1's 64,100,372 and 3:22:40; Elaboration has not closed so no phase actual is quoted. The second clock was shorter and the milestone still did not move — the shortfall was one work item's output |
| Quality | Red | 0 of 5 architecture measures taken; PR #1 CHANGES_REQUESTED (review 6514958609) with Implementation Model#F8 and #F2; six Major findings open across the Reviewer, Code Reviewer and Management Reviewer lenses (Implementation Model#F1, #F2, #F8; Use-Case Model#F2; Change Request#F1; Iteration Assessment#F3); the PostgreSQL integration cases report Skipped in CI (`Issue #10`) |

#### Actions this review places on the owners

| Action | Owner | Finding or criterion it answers |
|---|---|---|
| Restate row 6 of the seven objectives the Iteration Plan stated to Met on the ledger, and drop the sentence that no resolution is recorded; where the artifact counts objectives met against the plan, state four met (1, 3, 6, 7) and three not met (2, 4, 5) | Project Manager | Iteration Assessment#F3 |
| Restate E8's evidence and V3 against what the artifacts hold: the corrections that landed, and that the R008 exposure is still 16 in four artifacts and the stale CI run still cited | Project Manager | Iteration Assessment#F2 |
| Restate the roadmap gantt note and the Stretch 4 note to R008 at P5 × I4 = 20, or cite the Risk List without restating the exposure | Project Manager | Iteration Plan#F6 |
| Restate "The grant this List cites" against the Scoring record — the three highest-exposure risks are R008, R003 and R005; R009 is Significant and avoided | Project Manager | Risk List#F2 |
| Rework PR #1 on Implementation Model#F8 (the client-held `pressId` on the clocking card) and #F2 (`NewsStore`, `CategoryLinkRepository` and Pages-layer tests, the export contract against PostgreSQL), then re-review and merge | Implementer, then Code Reviewer, then Integrator | Implementation Model#F8, #F2 |
| Provision the PostgreSQL 18 service in the CI test job and export `CUBA_PORTAL_TEST_POSTGRES` | Integrator | Issue #10, R009 |
| Clear the two `SUSPECT` trace links SEQ-002 → UC-003 and SEQ-008 → UC-002 | System Analyst | Use-Case Model#F2 |
| Register Issue #13 in the change request ledger and restate the register against the tracker | Change Control Manager | Change Request#F1 |
| Then take the five measures in the confrontation order R003 → R006, R001 → R004 → R005, with the result recorded against its Test Case, and certify the baseline on the iteration-close PR | Tester, Software Architect, Integrator | E2, E4, E5, E7 |

No action cuts or defers declared scope. The remedy for R008 is a third Elaboration iteration; adding agent roles in parallel is not the remedy and no declared scope is cut against a token box — no budget is declared.

#### What the milestone turns on

The LCA sanction rests on two exit criteria of the phase and neither is met on the record:

1. **The architecture baseline is not certified.** No Architecture Baseline Gate verdict exists, no iteration-close PR is merged and no baseline is tagged (`Implementation Model#F1`, Reviewer lens, Major); `PR #9` reads CHANGES_REQUESTED carrying the idempotent solution sync and no productive code.
2. **The high-magnitude risks are not retired.** 0 of 5 architecture measures taken; R008 re-scored upward to P5 × I4 = 20, R003 still 15, R005 10, R001, R004 and R006 at 9, R009 raised at 9; no risk retired and none moved down.

Neither is a stakeholder gate: CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only (CON-002), so the remedy is the team's own rework in Elaboration 3. No Critical finding is open on any artifact, so nothing escalates to the stakeholder.

#### Moderation round 1 — concern on this lens's inspection

| Artifact | Point | Quote the concern rests on | Disposition | Finding |
|---|---|---|---|---|
| Iteration Assessment | ITA-OBJECTIVES | "`Software Architecture Document#F1` and `Test Evaluation Summary#F1` are corrected in the artifacts' content and remain open: closure is the Reviewer lens's act and no resolution is recorded" (§Iteration Objectives Reached, the seven objectives the Iteration Plan stated, row 6) | Upheld — `read_artifact_findings` returns a resolution with status Resolved on both findings, recorded by the Reviewer in Elaboration iteration 1 | Iteration Assessment#F3 (Major, `consumed-defect`) |

The concern was verified against the ledger, not against memory: Software Architecture Document#F1 carries a Resolved resolution dated 2026-12-26T12:03:20Z and Test Evaluation Summary#F1 one dated 2026-12-26T12:03:21Z, both with `resolverRole` Reviewer and phase Elaboration, iteration 1; no finding the LCO milestone left is listed open. The `ITA-OBJECTIVES` point and the `IARI-COPY` point were re-recorded Fail naming `Iteration Assessment#F3`, and the concern answered with its key. No earlier finding of this lens was questioned, so none was withdrawn.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### What this round leaves — the follow-up

| Item | State at this round | Who answers |
|---|---|---|
| Concern 1 — Test Evaluation Summary, IARI-DOC (Reviewer) | Answered — upheld, point re-recorded Fail | Reviewer lens — Test Evaluation Summary#F7 |
| Concern 2 — Use-Case Model, IARI-DOC (Reviewer) | Answered — upheld, point re-recorded Fail | Reviewer lens — Use-Case Model#F3 |
| Concern 3 — Development Case, IARI-DOC (Reviewer) | Answered — upheld, point re-recorded Fail | Reviewer lens — Development Case#F2 |
| Concern 4 — Iteration Assessment, ITA-OBJECTIVES (Management Reviewer) | Answered — upheld, point re-recorded Fail | Management Reviewer — Iteration Assessment#F3 |
| Concerns raised in round 2 | None — every verdict read against the artifact it was recorded on holds | — |

Every concern raised in this review is answered. No concern is left without an answer after the second call, so the review closes moderated satisfactory. What stands in front of the milestone is the findings themselves, not the moderation.

#### The five open Major findings — what stands in front of the sanction

| Finding | Lens | Owner | What it holds |
|---|---|---|---|
| Implementation Model#F1 | Reviewer | Implementer, Integrator | `PR #9` (`iteration/E2` → `main`) is open and CHANGES_REQUESTED by the Architecture Baseline Gate; it integrates no productive code; no baseline is tagged |
| Implementation Model#F2 | Code Reviewer | Implementer | `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer untested; the FR-005 export contract asserted against the in-memory fake only |
| Implementation Model#F8 | Code Reviewer | Implementer | `IndexModel.OnPostPressAsync` mints `Guid.NewGuid()` per press; no screen carries the `pressId`, so R003's key is not on the product path |
| Use-Case Model#F2 | Reviewer | System Analyst | `SEQ-002 → UC-003` and `SEQ-008 → UC-002` stand `SUSPECT → System Analyst` in the trace tree |
| Change Request#F1 | Reviewer | Change Control Manager | The register omits `Issue #13` (`cr:logged`, `severity:major`, `priority:high`) from the register and from "Decisions and Status" |

A Major finding holds the milestone while it stands. The five above are why the LCA is not achieved at this round, together with the fact that 0 of the 5 architecture measures were taken (Test Evaluation Summary) and the iteration-close PR integrates no productive code.

#### The eleven open Minor findings and the one Info

Recorded, each within the artifact it sits in; they hold no milestone but the one that closes the cycle, and their owners fix them in their next turn after the Critical and Major findings. `Implementation Model#F10` is an observation the Integrator and the Tester may use — the PostgreSQL integration cases report Skipped in CI (`Issue #10`).

#### No question is put to the stakeholder by this lens

No Critical finding is open, so nothing escalates. The review closes moderated satisfactory, so the sanction question is the Management Reviewer's to put — and no Major finding standing permits it. The sanction is asked once the review is satisfactory and the findings that hold the milestone are cleared; an open Critical holds the phase without asking anyone.

#### The six open Major findings — what stands in front of the sanction

| Finding | Lens | Owner | What it holds |
|---|---|---|---|
| Implementation Model#F1 | Reviewer | Implementer, Integrator | `PR #9` (`iteration/E2` → `main`) is open and CHANGES_REQUESTED by the Architecture Baseline Gate; it integrates no productive code; no baseline is tagged |
| Implementation Model#F2 | Code Reviewer | Implementer | `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer untested; the FR-005 export contract asserted against the in-memory fake only |
| Implementation Model#F8 | Code Reviewer | Implementer | `IndexModel.OnPostPressAsync` mints `Guid.NewGuid()` per press; no screen carries the `pressId`, so R003's key is not on the product path |
| Use-Case Model#F2 | Reviewer | System Analyst | `SEQ-002 → UC-003` and `SEQ-008 → UC-002` stand `SUSPECT → System Analyst` in the trace tree |
| Change Request#F1 | Reviewer | Change Control Manager | The register omits `Issue #13` (`cr:logged`, `severity:major`, `priority:high`) from the register and from "Decisions and Status" |
| Iteration Assessment#F3 | Management Reviewer | Project Manager | Row 6 of "The seven objectives the Iteration Plan stated" reads Not met on `Software Architecture Document#F1` and `Test Evaluation Summary#F1`, which the ledger holds Resolved |

A Major finding holds the milestone while it stands. These six, together with 0 of the 5 architecture measures taken (Test Evaluation Summary) and an iteration-close PR integrating no productive code, are why the LCA is not achieved.

#### The fourteen open Minor findings and the one Info

Recorded, each within the artifact it sits in; they hold no milestone but the one that closes the cycle, and their owners fix them in their next turn after the Critical and Major findings. `Implementation Model#F10` is an observation the Integrator and the Tester may use — the PostgreSQL integration cases report Skipped in CI (`Issue #10`).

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

<!-- review: Elaboration I2 -->

#### Disposition — Elaboration iteration 2, technical lens

**Verdict: Approved with Changes — the LCA milestone is NOT achieved.** No Critical finding; three Major and ten Minor findings of this lens stand at this milestone. This lens marks no milestone, iteration or phase as achieved.

| Question the LCA asks of the technical lens | Verdict |
|---|---|
| Is the architecture baseline sound and consistent with the Use-Case Model? | Yes — nine elements behind ten interfaces, six ADRs, every boundary an interface, every subsystem mapped to a «Volatility: High» use case or to the declared constraint that fixes it |
| Does the design realize all eleven declared use cases, on the contracts the architecture fixed? | Yes — 19 analysis classes, 39 design classes, ten interface contracts with preconditions and postconditions, four stored records; every declared alternative and exception flow carried; the boundary and controller layer now hangs in the trace tree |
| Is the trace chain intact? | Yes on the SAD, the Risk List, the Test Case and the Design Model; two links into the Use-Case Model stand «SUSPECT» (Use-Case Model#F2) — no declared requirement and no use case is «NO TRACE» |
| Do the artifacts state the score the risk owner holds, and one order, one build | No — four artifacts still repeat R008 at 16 where the Risk List holds 20; the SAD gives two confrontation orders; the Test Evaluation Summary cites a superseded CI run |
| Does the ledger every role reads name every open change request | No — Issue #13 (`cr:logged`, `severity:major`, `priority:high`) is absent from the Change Request register and from "Decisions and Status" (Change Request#F1) |
| Does any line but Document Control date an artifact to another iteration | No — three artifacts defeat IARI-DOC on their own text: the Test Evaluation Summary body and coverage header say Elaboration 1 (Test Evaluation Summary#F7), the Use-Case Diagram title says iteration 1 (Use-Case Model#F3), the organization-baseline title says Elaboration 1 (Development Case#F2) |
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
    minor = 10
    priorClosed = 13 Resolved
    priorReRecorded = 2
    inspected = 11 of 11 artifacts
    moderation = round 1 concerns upheld, all three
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

package "The ten Minor findings - the owner's next turn" {
  class "Software Architecture Document#F5, #F6" as N1 <<Minor>>
  class "Iteration Plan#F7" as N2 <<Minor>>
  class "Test Evaluation Summary#F3, #F5, #F6, #F7" as N3 <<Minor>>
  class "Test Case#F2" as N4 <<Minor>>
  class "Use-Case Model#F3\nIARI-DOC: diagram title dates it to iteration 1" as N5 <<Minor>>
  class "Development Case#F2\nIARI-DOC: baseline diagram titled Elaboration 1" as N6 <<Minor>>
}

package "Clean on this lens" {
  class "Design Model, Supplementary Specification, Vision, Risk List" as C <<clean>> {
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
N5 --> V : does not hold
N6 --> V : does not hold
C --> V : no finding

note bottom of V
  This lens gives no verdict to a pull request: PR #9 is the Software
  Architect's gate, the Integrator delivers it, and the sanction is the
  Management Reviewer's with the stakeholder. Nothing here marks the
  milestone, the iteration or the phase as achieved.
end note
@enduml
```

**Moderation round 1 — what this lens answered.** The Review Coordinator raised three concerns on this lens's inspections, all on the `IARI-DOC` point; each was verified in the artifact and upheld: the point now reads Fail naming the finding recorded for it, and the concern is answered with that key. No finding of this lens was questioned, so none was withdrawn.

**What this lens tells the milestone.**

- **The baseline holds on paper and not in the SCM.** The architecture baseline is complete and internally consistent — the decomposition agrees with the Use-Case Model, every boundary is an interface, the store holds every invariant a race could break, and the design realizations cover all eleven use cases with their declared paths. What the LCA requires beyond the documents is an *architecture proven*: `PR #9` integrates a skeleton, the Architecture Baseline Gate requests changes, no baseline is tagged and the five measures have no subject to run against.
- **Nothing about the baseline documents requires a scope decision.** No Critical finding is open, no `[SCOPE_QUESTION]` stands, so this lens puts no question to the stakeholder and recommends no scope change. Declared scope is neither cut nor deferred; the remedy for a phase that cannot close is another Elaboration iteration (R008's contingency, already planned as Elaboration 3 in the Iteration Plan).
- **The rework is bounded and named.** `Implementation Model#F8` (the press key the clocking card must carry into a retry — Coverage Gaps rank 1, exposure 15), `Implementation Model#F2` (the `NewsStore`, `CategoryLinkRepository`, Pages-layer and PostgreSQL export tests), `Issue #10` (the PostgreSQL 18 service in the CI `test` job) and `Issue #13` (the productive branch on the `iteration/E2` integration line) are the four items between this milestone and a measurable architecture.
- **Four artifacts are clean on this lens and carry no finding:** Design Model, Supplementary Specification, Vision and Risk List — every point of their lists Pass; their content is what the next role builds on.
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
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Disposition — Management Reviewer lens

**Verdict: NO-GO. The Lifecycle Architecture milestone is not sanctioned at Elaboration iteration 2. Elaboration iterates — Elaboration 3.**

This verdict is on the milestone, not on the lens. The management artifacts this lens inspected carry one Major and three Minor findings of its own. What holds the LCA is the exit criterion the phase turns on and the findings across the lenses that state it: the architecture baseline is not certified and no high-magnitude risk is retired on evidence.

```plantuml
@startuml
title Milestone decision - LCA at the Elaboration 2 close, Management Reviewer lens

hide empty methods

[*] --> Assessed
state "Assessed on the record" as Assessed
Assessed : exit criteria E1-E10 - 4 met of 10
Assessed : 0 of 5 architecture measures taken
Assessed : Risk List - no risk retired; R008 at P5 x I4 = 20
Assessed : R009 raised at P3 x I3 = 9
Assessed --> Gate
state "Gate test" as Gate <<choice>>
Gate --> Critical : any open Critical finding?
Gate --> Major : no Critical, any open Major?
Gate --> Sanction : neither
state "Critical - escalate" as Critical
Critical : 0 open - nothing escalates to the stakeholder
state "Major - 6 open across lenses" as Major
Major : Implementation Model#F1, #F2, #F8
Major : Use-Case Model#F2
Major : Change Request#F1
Major : Iteration Assessment#F3 - this lens
Major --> NoGo
state "NO-GO" as NoGo
NoGo : the LCA is not sanctioned at Elaboration 2
NoGo : Elaboration iterates - Elaboration 3
NoGo : sanction question NOT put to the stakeholder
NoGo --> [*]
state "Sanction" as Sanction
Sanction : the Management Reviewer asks the stakeholder once
Sanction --> [*]

note bottom of NoGo
  A Major finding holds the milestone while it stands; the LCA exit
  criterion fails on the record as well. The remedy is the team's own
  rework in Elaboration 3 - no scope cut, no deferral, no agent
  parallelism, no token box.
end note
@enduml
```

| Question the sanction turns on | Finding of this lens |
|---|---|
| Is the architecture baselined, certified and stable? | On the documents the baseline is consistent — nine components, ten interfaces, six ADRs, the views, the design classes and interface contracts. It is not **certified**: no Architecture Baseline Gate verdict, no iteration-close PR merged, no baseline tagged. `Implementation Model#F1` (Major, Reviewer lens) states the same on the iteration |
| Are the high-magnitude risks retired? | No. 0 of 5 architecture measures taken; R008 re-scored upward to P5 × I4 = 20 with its trigger fired a second time; R003 15, R005 10, R001, R004, R006 at 9 unchanged; no risk retired and none moved down |
| Did the iteration meet its own plan? | 4 of 10 exit criteria met (E1, E6, E9, E10); E2, E3, E4, E5, E7, E8 not met. All six objectives the Iteration Plan stated are answered met or not met with evidence; four are not met. One of those verdicts — row 6, "Close what the LCO milestone left" — does not hold on the ledger and is recorded as `Iteration Assessment#F3` (Major) |
| Is there anything only the stakeholder can unblock? | No. No Critical finding is open on any artifact. `Issue #6` (`severity:blocker`, `priority:critical`) and `Issue #10` are the team's own rework: CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only (CON-002) |
| Was any declared scope cut or deferred? | No. Eleven declared FRs realised 1:1 by UC-001 – UC-011, sixteen constraints, four NFR thresholds and three business goals carried. R008's contingency is an added Elaboration iteration, not a scope cut, and no token budget is declared so no box exists to cut against |
| Is the plan of record fit to carry Elaboration 3? | Yes. The roadmap holds three Elaboration iterations with the Construction schedule restated; "Next iteration plan" opens on R008 with the work its avoidance names (`Issue #6` — `Implementation Model#F8` and `#F2` — and `Issue #2`), then R009 with the CI PostgreSQL service (`Issue #10`), then the five measures in the confrontation order the plan and the Risk List state identically. Its spend is in the two currencies the system measures, the Inception measured actual is quoted once and correctly, and the Elaboration forecast carries `[ASSUMPTION — requires validation]` with its basis |

**What `Iteration Assessment#F3` changes in this verdict.** The iteration's record of its own objectives is the evidence the milestone reads for whether the iteration met its plan; row 6 states the closure of the two findings the LCO milestone left as not recorded, which the finding ledger contradicts — both are Resolved by the Reviewer in Elaboration iteration 1. The Major finding does not decide the milestone: 4 of 10 exit criteria met, 0 of 5 measures taken and no certified baseline do. It does mean the iteration's outcome is stated one objective short of the ledger, and the Project Manager restates row 6 to Met before the next review reads it.

**The stakeholder sanction is not asked at this review.** No Critical finding is open, so nothing escalates; the Review Coordinator moderates the review first, and the Management Reviewer puts the milestone question once the review is satisfactory. This review therefore records `requiresIteration = true` for the phase.

**What closes the verdict.** Elaboration 3 opens with the residual rework of PR #1 — the client-held `pressId` (`Implementation Model#F8`) and the `NewsStore`, `CategoryLinkRepository`, Pages-layer and PostgreSQL export-contract tests (`Implementation Model#F2`) — with the PostgreSQL 18 service and `CUBA_PORTAL_TEST_POSTGRES` in the CI test job (`Issue #10`, R009), then the five measures in the confrontation order R003 → R006, R001 → R004 → R005, each with its result recorded against its Test Case, the Architecture Baseline Gate on the iteration-close PR and the baseline tagged. The LCA is sanctioned when both exit criteria hold on the record: the baseline certified, and the high-magnitude risks with a decreasing trend line on a recorded measure.

**The four findings of this lens** (Iteration Assessment#F3 Major; Iteration Plan#F6, Risk List#F2, Iteration Assessment#F2 Minor) are the Project Manager's in its next turn. The Major is the assessment's own record of the iteration's objectives; the three Minor are one figure stated wrongly or twice — R008's exposure, R009's ranking, and the assessment's claim about corrections that have not landed.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### Disposition — moderation, Elaboration iteration 2, round 1

**Moderation round 1 of at most 3: OPEN — the review is NOT YET moderated satisfactory. Milestone: NOT ACHIEVED.**

| Question the moderation answers | Verdict |
|---|---|
| Did each executed lens conduct its inspection to the standard the process sets? | Yes — Reviewer 11 of 11 assigned artifacts, Management Reviewer 3 of 3, every point of every list answered with a verdict and its evidence; no artifact due at this milestone and not registered |
| Does every Pass verdict hold against the artifact's own text? | No — four verdicts are defeated by the artifact's own text (concerns 1–4), and their lenses are called to answer |
| Does every open finding hold against the artifact it was recorded on? | Yes — the 17 open records hold; none was questioned |
| Is the review satisfactory? | Not yet — four concerns await their answers |
| Is the LCA milestone achieved? | No — five open Major findings stand, 0 of the 5 architecture measures were taken, and the iteration-close PR integrates no productive code |
| Is anything escalated to the stakeholder? | No — no Critical finding is open |

#### What the milestone holds on

The technical lens and the management lens both reach the same conclusion from different directions: the architecture baseline is complete and consistent on the documents — nine components behind ten interfaces, six ADRs, nineteen analysis classes and thirty-nine design classes, ten interface contracts, four stored records, every declared alternative and exception flow carried — and it is **not proven**. No architecture measure has a recorded result; `PR #9` (`iteration/E2` → `main`) is open and CHANGES_REQUESTED by the Architecture Baseline Gate; no baseline is tagged.

The five open Major findings name the work: the iteration-close PR integrates no productive code (Implementation Model#F1), `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer are untested (Implementation Model#F2), R003's press key is not on the product path (Implementation Model#F8), two Realizes edges into the Use-Case Model stand `SUSPECT` (Use-Case Model#F2), and the ledger every role reads omits `Issue #13` (Change Request#F1).

#### What this round leaves

The Reviewer lens is called to answer concerns 1, 2 and 3 and the Management Reviewer lens concern 4 — each upheld, with the finding it records for it, or dismissed, with its reason. Until they answer, the round stays open; a concern still without an answer after the second call leaves the review unsatisfactory, and the phase iterates without asking the stakeholder.

No question is put to the stakeholder by this lens: no Critical finding is open. The sanction question is the Management Reviewer's and it is not put while a Major finding stands.

**Nothing in this record marks the milestone, the iteration or the phase as achieved.**

#### Disposition — moderation, Elaboration iteration 2, round 2

**Moderation round 2 of at most 3: CLOSED — the review is satisfactory. Milestone: NOT ACHIEVED.**

| Question the moderation answers | Verdict |
|---|---|
| Did each executed lens conduct its inspection to the standard the process sets? | Yes — Reviewer 11 of 11 assigned artifacts, Management Reviewer 3 of 3, every point of every list answered with a verdict and its evidence; Business Modeling INACTIVE, nothing to inspect |
| Does every Pass verdict hold against the artifact's own text? | Yes — four Pass verdicts were defeated in round 1 and each lens re-recorded the point Fail naming the finding it recorded; no verdict is defeated in round 2 |
| Does every open finding hold against the artifact it was recorded on? | Yes — 21 open records (0 Critical, 6 Major, 14 Minor, 1 Info); the two checked against their sources in this round hold |
| Is the review satisfactory? | Yes — four concerns raised, four answered and upheld, none without an answer |
| Is the LCA milestone achieved? | No — six open Major findings stand, 0 of the 5 architecture measures were taken, and the iteration-close PR integrates no productive code |
| Is anything escalated to the stakeholder? | No — no Critical finding is open |

```plantuml
@startuml
title Moderation round 2 of at most 3 - LCA milestone review, Elaboration iteration 2

start

partition "Read what round 1 left" {
  :read_artifact_inspections - the four concerns of round 1, each with its lens's answer;
  :read_artifact_findings - 21 records open: 0 Critical, 6 Major, 14 Minor, 1 Info on 10 artifacts;
}

partition "Verify the re-inspections against the artifacts" {
  :read the Test Evaluation Summary, the Iteration Assessment, the Change Request status and the trace chain;
  if (does the artifact's own text defeat a verdict the lens gave?) then (yes)
    :raise_inspection_concern on that lens;
  else (no)
    :no concern raised this round;
  endif
  :each of the four upheld concerns carries the finding recorded for it;
}

partition "Close the round" {
  :the review is satisfactory - 4 of 4 concerns answered and upheld, none without an answer;
  :no Critical finding open - nothing escalates to the stakeholder, no question is put by this lens;
  :six Major findings hold the LCA milestone - not achieved;
  :record_milestone_auto_iterate, requiresIteration false;
}

stop
@enduml
```

#### Lens participation and inspection coverage — as the Work Order states them

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 artifacts inspected, every point answered; 3 concerns raised on its inspection — 3 upheld, 0 dismissed, 0 without an answer |
| Business / BusinessReviewer | INACTIVE — did not evaluate this review | Nothing to inspect; Business Modeling INACTIVE (`business-process-led = false`, Development Case) |
| Management / ManagementReviewer | EXECUTED | 3 of 3 artifacts inspected, every point answered; 1 concern raised on its inspection — 1 upheld, 0 dismissed, 0 without an answer |

#### The consolidated finding ledger — this milestone

Copied from `read_artifact_findings`: 21 open records on 10 artifacts — 0 Critical, 6 Major, 14 Minor, 1 Info. No finding is added, closed or re-worded in this block.

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Implementation Model | F2 | Code Reviewer | Major | `untested-delivery` |
| Implementation Model | F8 | Code Reviewer | Major | `design-divergence` |
| Use-Case Model | F2 | Reviewer | Major | `trace-gap` |
| Change Request | F1 | Reviewer | Major | `consumed-defect` |
| Iteration Assessment | F3 | Management Reviewer | Major | `consumed-defect` |
| Software Architecture Document | F5 | Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F6 | Reviewer | Minor | `contained-defect` |
| Risk List | F2 | Management Reviewer | Minor | `contained-defect` |
| Iteration Plan | F7 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F6 | Management Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F5 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F6 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F7 | Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F2 | Management Reviewer | Minor | `contained-defect` |
| Test Case | F2 | Reviewer | Minor | `contained-defect` |
| Development Case | F2 | Reviewer | Minor | `contained-defect` |
| Use-Case Model | F3 | Reviewer | Minor | `contained-defect` |
| Implementation Model | F9 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F10 | Code Reviewer | Info | `observation` |

#### Review effectiveness — this review event

| Measure | This review (LCA, Elaboration iteration 2) |
|---|---|
| Review coverage — Reviewer lens | 11 of 11 assigned artifacts, every point of each list answered |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts, every point answered |
| Review coverage — Business Reviewer lens | Nothing to inspect — Business Modeling INACTIVE |
| Findings open at this milestone | 21 records — 0 Critical, 6 Major, 14 Minor, 1 Info |
| Concerns raised by this moderation | 4 — all `VerdictsHold`, 4 upheld, 0 dismissed, 0 without an answer |
| Rework effort measured | Not measurable at this round: no corrective work is recorded against a finding, and this project measures effort in tokens and elapsed time only |

Defect removal efficiency is not reportable: no test has executed — the Test Evaluation Summary records 0 of 5 architecture measures taken — so the denominator does not exist. Defect density per KLOC is not reportable: no source line count is recorded in any artifact read this round. No prior review event's figure is quoted as a trend.

#### Escalation state

| Escalation item | This round |
|---|---|
| Open Critical findings escalated to the stakeholder | 0 — no Critical finding exists in this phase |
| Findings overdue against a deadline | 0 — no finding carries a deadline; this round sets none |
| Non-compliance with review procedure | None — Reviewer 11 of 11, Management Reviewer 3 of 3, every point answered |
| Concerns still unanswered after the second call | 0 — all four concerns of this review are answered |

No question is put to the stakeholder by this lens: no Critical finding is open, so nothing escalates. The sanction question is the Management Reviewer's to put, once the review is satisfactory and the findings that hold the milestone are cleared.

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
