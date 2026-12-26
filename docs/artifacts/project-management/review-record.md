## Document Control
### Reviewer lens
<!-- review: Elaboration I3 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved
- Review: LCA milestone review, Elaboration iteration 3, cycle 1
- Lens owner: Reviewer — technical discipline lens (Reviewer)
- Artifacts inspected at this milestone: 11 of 11 (Development Case, Vision, Use-Case Model, Supplementary Specification, Risk List, Iteration Plan, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case, Change Request)
- Findings of this lens at this milestone: 8 — 0 Critical, 2 Major, 6 Minor
- Prior findings of this lens disposed: 13 — 11 Resolved, 2 recorded again under their `findingKey`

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
- Verdict recorded: NO-GO — the LCA milestone is not sanctioned at Elaboration 2; Elaboration iterates (Elaboration 3)
- Stakeholder confirmation: CONFIRMED — the stakeholder accepted the restated Elaboration plan of record (Elaboration 3 as the iteration R008's avoidance adds to the phase, scope unchanged)
- Stakeholder sanction: REFUSED — the LCA sanction was not granted; the direction recorded is to fix and close the Major findings
- `record_milestone_auto_iterate`: requiresIteration = true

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
<!-- review: Elaboration I3 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Code Reviewer — implementation discipline lens, code review of the evolutionary architectural prototype, Elaboration iteration 3
- PR queue this turn: 1 ready-for-review branch (`feature/E3-R003-clocking-press`, CI green) and 2 open PRs of earlier hand-offs (#1, #9)
- PRs disposed: 1 of 1 — PR #14 (`feature/E3-R003-clocking-press` → `iteration/E3`) APPROVED (review 6516640719); PR #1 carries a supersession comment and no new finding
- Findings recorded by this lens on `Implementation Model` this iteration: 4 — 0 Critical, 0 Major, 2 Minor (#F11, #13), 2 Info (#F10, #F12)
- Prior findings of this lens reconciled this iteration: 4 — closed as Resolved 3 (#F8, #F2, #F9), left open 1 (#F10, re-recorded under its own findingKey), Deferred 0, Rejected 0
- Artifacts written by this lens: Review Record

## Review Scope and Criteria
### Reviewer lens
<!-- review: Elaboration I3 -->

#### Review scope and criteria — LCA milestone, Elaboration iteration 3

Eleven artifacts were inspected at this milestone, each against the inspection list `get_inspection_checklist` returns for it: 160 points, 145 Pass, 7 Fail, 12 NotApplicable. Every Fail names the finding recorded for it.

```plantuml
@startuml
title Compliance matrix - inspection points per artifact, Reviewer lens, LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Artifacts inspected - 11 of 11, every point of its list answered" {
  class "Development Case\n13 points | 12 Pass 1 Fail\nFail: IARI-COPY -> #F3" as A1 <<inspected>>
  class "Vision\n12 points | 12 Pass 0 Fail\nno finding" as A2 <<inspected>>
  class "Use-Case Model\n29 points | 21 Pass 8 NotApplicable 1 Fail\nFail: IARI-TRACE -> #F4\nNA: the nine BIZ- points (Business Modeling INACTIVE)" as A3 <<inspected>>
  class "Supplementary Specification\n10 points | 10 Pass 0 Fail\nno finding" as A4 <<inspected>>
  class "Risk List\n11 points | 10 Pass 1 Fail\nFail: IARI-COPY -> #F2" as A5 <<inspected>>
  class "Iteration Plan\n13 points | 11 Pass 1 NotApplicable 1 Fail\nFail: IARI-COPY -> #F8\nNA: ITP-ACCEPTANCE (no AC-NNN declared)" as A6 <<inspected>>
  class "Software Architecture Document\n16 points | 15 Pass 1 Fail\nFail: IARI-COPY -> #F7" as A7 <<inspected>>
  class "Test Evaluation Summary\n9 points | 6 Pass 3 Fail\nFail: IARI-COPY + IARI-SCM -> #F3,\nTES-DEFECTS -> #F8" as A8 <<inspected>>
  class "Design Model\n21 points | 19 Pass 2 NotApplicable 0 Fail\nNA: DSM-CAPSULES, DSM-CAPSULE-BEHAVIOUR\n(real-time-system = false)" as A9 <<inspected>>
  class "Test Case\n14 points | 14 Pass 0 Fail\nno finding" as A10 <<inspected>>
  class "Change Request\n12 points | 11 Pass 1 NotApplicable 0 Fail\nNA: CRQ-RELEASE (no release gate in Elaboration)" as A11 <<inspected>>
}

class "Total points answered: 160\nPass 145 | Fail 7 | NotApplicable 12\nFindings open of this lens: 2 Major, 9 Minor, 0 Critical" as TOT <<total>>

A1 --> TOT
A2 --> TOT
A3 --> TOT
A4 --> TOT
A5 --> TOT
A6 --> TOT
A7 --> TOT
A8 --> TOT
A9 --> TOT
A10 --> TOT
A11 --> TOT

note bottom
  One fail is one finding: Test Evaluation Summary#F3 answers both the
  IARI-COPY and the IARI-SCM point, Test Evaluation Summary#F8 answers
  TES-DEFECTS. Every Fail names the findingKey of the finding recorded.
end note
@enduml
```

| Criterion the lens applies | Where it was answered from |
|---|---|
| Every artifact of the Work Order inspected, every point of its list given a verdict | 11 inspections recorded through `record_artifact_inspection` |
| Artifacts the Work Order names as due and not registered | none — no `exit-criterion-unmet` finding for a missing artifact |
| Trace tree read against the artifacts that declare the labels | `get_trace_chain(rootLevel=Business)`: 41 roots, 8 «SUSPECT» links, none «NO TRACE» for a declared requirement |
| SCM state read as evidence | `scm_list_pull_requests(all)` — PR #17 open CHANGES_REQUESTED, PR #9 open CHANGES_REQUESTED, PR #1 open, PR #14 closed APPROVED; `scm_get_build_status` on `main` (52011246058, success) and `iteration/E3` (52007323998, failure, 10 failed); `scm_list_issues(all)` — 15 issues, 8 open change requests |
| Prior findings of this lens reconciled before any new defect was recorded | 13 disposed: 11 Resolved on the corrected text, 2 recorded again under their `findingKey` |

**SCM state at this review.** PR #14 (`feature/E3-R003-clocking-press` → `iteration/E3`) is merged with review state APPROVED (Code Reviewer, review 6516640719): the productive code of this iteration is on the integration line, and `Implementation Model#F8`, `#F2` and `#9` are closed. PR #17 (`iteration/E3` → `main`), the Elaboration 3 iteration-close pull request, is OPEN and CHANGES_REQUESTED by the Software Architect's Architecture Baseline Gate. `iteration/E3` is CI-red at run 52007323998 (135 executed, 10 failed, 0 skipped — Issue #21, Issue #16). `main` is green at run 52011246058 over a host that serves no declared function (Issue #6). PR #9 and PR #1 stand open with no terminal review decision (Issue #15). No pull request was created or merged by this lens, and no review decision was posted on any pull request at this milestone.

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

#### Lens participation and inspection coverage — as the Work Order states them

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 artifacts inspected, every point answered; 3 concerns raised on its inspection — 3 upheld, 0 dismissed, 0 without an answer |
| Business / BusinessReviewer | INACTIVE — did not evaluate this review | Nothing to inspect; Business Modeling INACTIVE (`business-process-led = false`, Development Case) |
| Management / ManagementReviewer | EXECUTED | 3 of 3 artifacts inspected, every point answered; 1 concern raised on its inspection — 1 upheld, 0 dismissed, 0 without an answer |

#### What this round verified, and against what

| Question the moderation asks | Input | Outcome |
|---|---|---|
| Does the artifact's own text defeat a Pass or NotApplicable verdict? | `read_artifact_inspections` for the re-recorded verdicts, read against the artifact each was recorded on | No concern — the round-1 re-recordings rest on the artifacts' own text |
| Does a repeated value differ from the one its owner gives? | The Risk List Scoring record (`R008` P5 × I4 = 20, `R003` P3 × I5 = 15) read against the artifacts that repeat an exposure | No new concern — the exposures the artifacts repeat are the ones the lenses already recorded, in the findings this review leaves open |
| Does an open finding hold against what the artifact and what it cites show? | `read_artifact(Change Request, section="Decisions and Status")` against the tracker; `get_trace_chain(rootId=UC-003, maxDepth=4)` | Both hold — `Issue #13` absent from the ledger's five open rows (`Change Request#F1`); `SEQ-002` still «SUSPECT → System Analyst» (`Use-Case Model#F2`) |
| Were the round-1 concerns answered? | `read_artifact_inspections` — every verdict, and each concern with its answer | Yes — 4 of 4 answered and upheld, each naming the finding recorded for it |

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

### Code Reviewer lens
<!-- review: Elaboration I3 -->

- Scope: the ready-for-review branch `feature/E3-R003-clocking-press`, opened as PR #14 against the Elaboration 3 integration line `iteration/E3`; 109 changed files, one commit head `4dbc230c69270e2b1e84405f91f32932ff1f7074`, CI run 51996894126
- Reviewed against: `Software Architecture Document` §Logical View, §Design Mechanisms, §Implementation View, §Quality; `Design Model` §Boundary Classes and Navigation Map, §Interface Contracts; `docs/CONTRIBUTING.md` §4 Code and test conventions and §5 What a review checks; the declared scope (FR-001 – FR-011, CON-001 – CON-016, NFR-001 – NFR-004, R001 – R003)
- Modules inspected: 9 of 9 of the SAD §Implementation View — COMP-001, COMP-002, COMP-003, COMP-004, COMP-005, COMP-006, COMP-007, COMP-008, COMP-009 — plus the two external edges (Keycloak OIDC, Active Directory read-only)
- Out of scope of this lens: the milestone verdict, the architecture-baseline gate and the risk retirement determination (Reviewer, Software Architect, Management Reviewer lenses); the change-request register (Change Control Manager)
- Prior findings of this lens reconciled: `Implementation Model#F8`, `#F2`, `#F9` closed as Resolved on the code of this branch; `#F10` left open and re-recorded under its own `findingKey`; `#F1` stays deferred under the approved change request Issue #2

| Criterion applied | What it tests on this PR |
|---|---|
| Programming guidelines conformance | each convention of `docs/CONTRIBUTING.md` §4 cited by the rule it breaks, not by preference |
| Dual coverage (black-box and white-box) | a case for the contract and a case for every branch, loop and error handler the change adds |
| Design Model conformance | class names, signatures and interface contracts against the Design Model, with a `[DEFERRED]` marker or a same-chain model update where they diverge |
| SAD conformance | the mechanism lands in the project and layer the Software Architecture Document names; no parallel solution, no second manifest, no file outside the build tree |
| Traceability trailer | a `UC-NNN` in the PR body or a commit trailer |
| Delivered element | the product builds the element a test names and calls it on the path its scenario takes |
| Store-enforced invariants | each declared invariant is a constraint or index, never a check-then-write in the caller |
| Build status as a hard gate | CI green on the PR head before any code-quality judgement |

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
<!-- review: Elaboration I3 -->

#### Findings — Elaboration iteration 3, technical lens

Eight findings of this lens stand at this milestone: 0 Critical, 2 Major, 6 Minor. Two of them are prior findings recorded again under their `findingKey` (Test Evaluation Summary#F3 Minor; Implementation Model#F1 Major); six are new — Use-Case Model#F4 (Major) and Development Case#F3, Software Architecture Document#F7, Iteration Plan#F8, Test Evaluation Summary#F8, Risk List#F2 (Minor). Thirteen prior findings of this lens were disposed in the reconciliation state before any new defect was recorded: eleven closed as Resolved on the corrected text, two recorded again.

```plantuml
@startuml
title Defect distribution - LCA milestone, Elaboration iteration 3, Reviewer lens: severity x artifact

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Major - 2 open at this milestone" {
  class "Use-Case Model#F4\ntrace-gap\n8 trace links stand SUSPECT to\nSystem Analyst: ACL-001, ACL-002,\nACL-005, INT-001, SEQ-001" as M1 <<Major>>
  class "Implementation Model#F1\nexit-criterion-unmet\nPR #17 CHANGES_REQUESTED,\niteration/E3 CI red (Issue #16, #21)" as M2 <<Major>>
}

package "Minor - 6 open at this milestone" {
  class "Test Evaluation Summary#F3\ncontained-defect (re-recorded)\nrun 52006393640 / 12 failed vs\nrun 52007323998 / 10 failed" as N1 <<Minor>>
  class "Test Evaluation Summary#F8\ncontained-defect\nIssue #21 omitted from\nDefects and Incidents" as N2 <<Minor>>
  class "Software Architecture Document#F7\ncontained-defect\nR009 stated as open cause;\nclosed Impl Model#F2 #F3 #F4 cited" as N3 <<Minor>>
  class "Iteration Plan#F8\ncontained-defect\nreadiness: no gate verdict exists;\nIssue #13 and #10 named blockers" as N4 <<Minor>>
  class "Development Case#F3\ncontained-defect\nR009 stated as open in two lines" as N5 <<Minor>>
  class "Risk List#F2\ncontained-defect\nsuperseded run 52006393640,\n12 failed as R008 cause" as N6 <<Minor>>
}

package "Critical - 0" {
  class "none" as CRIT <<none>> {
    nothing escalates to the stakeholder
  }
}

package "Prior findings of this lens - 13 disposed at this milestone" {
  class "Resolved - 11" as RES <<closed>> {
    Development Case#F2
    Use-Case Model#F2, #F3
    Iteration Plan#F7
    Software Architecture Document#F5, #F6
    Test Evaluation Summary#F5, #F6, #F7
    Test Case#F2
    Change Request#F1
  }
  class "Recorded again under key - 2" as RER <<open>> {
    Test Evaluation Summary#F3
    Implementation Model#F1
  }
}

RES --> M1 : closure precedes recording
RER --> N1 : re-recorded under its findingKey
RER --> M2 : re-recorded under its findingKey

note bottom of M2
  The finding that keeps the LCA unsanctioned on this lens:
  PR #17 (iteration/E3 to main) is CHANGES_REQUESTED by the
  Architecture Baseline Gate and the branch is CI-red.
end note

note bottom of N3
  Five Minor findings share one root: an artifact restates a
  status or a build fact another owner holds. The owner of the
  record is the Risk List, the issue tracker and the build status.
end note
@enduml
```

#### Implementation Model

- **Implementation Model#F1** (Major, `exit-criterion-unmet`, recorded again) — the iteration is still not delivered. PR #17 (`iteration/E3` → `main`), the Elaboration 3 iteration-close pull request, is OPEN and CHANGES_REQUESTED by the Software Architect's Architecture Baseline Gate: "the productive code is a real architecture baseline in the making, but the branch is CI-red on the mechanisms this gate certifies, so no baseline can be tagged." CI on `iteration/E3` is red at run 52007323998 (commit 30386a52): 135 executed, 10 failed, 0 skipped — Issue #21 (the integration classes `TRUNCATE` the one shared PostgreSQL 18 database) and Issue #16 (the schema/test path). Those failures sit on the very constraints the gate certifies as store-held invariants — `ux_clocking_day_open` / `_complete`, `ux_clocking_press`, `ux_news_featured`. No baseline is tagged and no architecture measure can run. Progress since the prior recording is real and does not close the finding: PR #14 merged into `iteration/E3` with review state APPROVED (review 6516640719), closing `Implementation Model#F8`, `#F2` and `#9`; the CI test job provisions a `postgres:18` service container so the integration cases execute instead of reporting Skipped. *Remediation:* clear the red before resubmitting — the Implementer serializes the integration classes (Issue #21) and fixes the schema apply / `TRUNCATE` path (Issue #16) on a `feature/E3-*` branch cut from `iteration/E3`, the Code Reviewer approves it, the Integrator merges with an APPROVED review state recorded (Issue #11), then resubmits PR #17 on a CI-green `iteration/E3` (correcting the `@endenduml` delimiter of Issue #18) for the Architecture Baseline Gate. The Code Reviewer emits the terminal decision on PR #9 and PR #1 that Issue #15 asks for.

#### Use-Case Model

- **Use-Case Model#F4** (Major, `trace-gap`) — eight trace links into this artifact stand «SUSPECT → System Analyst»: ACL-001 → UC-001, ACL-002 → UC-001, ACL-002 → UC-004, ACL-005 → UC-001, INT-001 → UC-001, INT-001 → UC-002, INT-001 → UC-004 and SEQ-001 → UC-001 (all Realizes). The Design Model's ends of these realizations changed in this iteration — the IClockDay contract, its analysis classes and the UC-001 realization — and the System Analyst, steward of the trace repository, has not reviewed the changed ends against the flows this artifact declares. The two links recorded in Elaboration 2 (SEQ-002 → UC-003, SEQ-008 → UC-002) are cleared (Use-Case Model#F2 closed as Resolved), but eight new ones hang unreviewed in their place, so UC-001, UC-002 and UC-004 do not read as a clean chain at the milestone. *Remediation:* the System Analyst reviews the eight links against the UC-001 / UC-002 / UC-004 flows as the Use-Case Specifications declare them and clears them, or corrects the flow where a realization carries a step the flow does not hold.

Traceability otherwise holds: UC-001 – UC-011 each carry a `Refines` edge from their declared FR-NNN; every declared requirement is reached; the SCR-02 screen-inventory row names UC-003 through the HR-only `[Export CSV (HR)]` control (Use-Case Model#F1 closed in Elaboration 2).

#### Development Case

- **Development Case#F3** (Minor, `contained-defect`) — two lines still state R009 as an open risk awaiting an Integrator stage, while the Risk List — which owns that status — records R009 retired at the Elaboration 3 close on the recorded CI result: the "Risk profile" row of §Tailoring Overview says R009 is answered "by the Integrator's stage that provisions the service", and the note of the Architectural Proof-of-Concept trigger says "R008 and R009 are avoided by ... the CI PostgreSQL service (Issue #10)". The service is provisioned and the integration cases execute with 0 Skipped. *Remediation:* name R008 as the open risk whose avoidance is the team's own change requests (Issue #21, Issue #16, the PR #17 resubmission) then the five measures, and drop R009 — or cite the Risk List by identifier without restating a status it owns.

Development Case#F2 is closed as Resolved: the organization-baseline diagram title no longer carries an iteration qualifier. Twelve of thirteen points Pass — deltas only, intensity per canonical matrix, Business Modeling and Discovery INACTIVE each with its reason, a verdict with its project fact for each of the six optional triggers, ownership untouched, tools by path and owner.

#### Software Architecture Document

- **Software Architecture Document#F7** (Minor, `contained-defect`) — three places state a status or a finding resolution another owner holds. §Use-Case View and §Quality's risk-driven validation plan present R009 as an open risk whose cause still stands ("the CI test job provisions no PostgreSQL 18 service (Issue #10), so the integration cases ... report Skipped") while the Risk List retired R009 at the Elaboration 3 close; the retirement-disposition diagram and table still carry R009 among the technical risks the document disposes of. The same §Quality paragraph grounds the untaken measures on `Implementation Model#F3`, `#F4` and `#F2`, which the Code Reviewer lens has closed as Resolved, while the live cause is Issue #16 and Issue #21. *Remediation:* cite the Risk List for R009's status and drop the statement that the CI test job provisions no service; name Issue #16 and Issue #21 as what blocks the three store-held measures; replace the closed Implementation Model findings with the open blocking record, or cite the findings by identifier without restating their resolution state.

Software Architecture Document#F5 and #F6 are closed as Resolved: the document no longer restates R008's exposure (it cites the Risk List) and "What the next iteration inherits" carries the order §Use-Case View and the Risk List hold. Fifteen of sixteen points Pass: nine elements behind ten interfaces, six ADRs with context, alternatives and consequences, four threads of control, every subsystem mapped to a «Volatility: High» use case or to the declared constraint that fixes it, the store-enforced invariants stated as the Design Model holds them.

Traceability: COMP-001 – COMP-009 hang from their `Derives`/`Realizes` sources in the tree; no component is «NO TRACE».

#### Iteration Plan

- **Iteration Plan#F8** (Minor, `contained-defect`) — the LCA readiness assessment states a state of the record that no longer holds, on three rows. It says "no Architecture Baseline Gate verdict exists" — the gate has since run on PR #17 and returned REQUEST CHANGES. Its "Is anything blocking?" row names Issue #13 (PR #1 targets the superseded workspace) and Issue #10 (the PostgreSQL cases report Skipped in CI) as blockers — Issue #13 is closed `cr:complete` on the supersession PR #14 and PR #17 effected, and the cases no longer skip: they execute 135 with 0 skipped and fail at the integration fixture (Issue #16, Issue #21). *Remediation:* restate the three rows — the gate verdict exists and is REQUEST CHANGES on PR #17; the blockers are Issue #16 and Issue #21 on `iteration/E3` CI, with Issue #6 for `main` and Issue #15 for the terminal decisions on PR #9 and PR #1; Issue #10 is executed with 0 Skipped.

Iteration Plan#F7 is closed as Resolved: the gantt note and the Stretch 4 note now cite the Risk List instead of restating R008's exposure. Eleven of thirteen points Pass; the one NotApplicable is ITP-ACCEPTANCE (no AC-NNN is declared, and the artifact states it mints none).

#### Test Evaluation Summary

- **Test Evaluation Summary#F3** (Minor, `contained-defect`, recorded again) — the summary still cites superseded CI runs: the test-infrastructure diagram names "main at run 51961594495 / commit b36ad169" as "the head of main the repository reports" and "iteration/E3 at run 52006393640 / commit b83e3182 — failure — 135 executed, 12 failed, 0 skipped", and "Regression scope" and the "Defects and Incidents" CI row repeat run 52006393640. The repository now reports `main` at run 52011246058 (commit 9022f6c3, success) and `iteration/E3` at run 52007323998 (commit 30386a52, failure, 10 of 135 failing) — the run the Test Case records as the build under test and Issue #21 cites. *Remediation:* restate the CI evidence against the builds the tools report now, in the test-infrastructure diagram, in "Regression scope" and in the CI row of "Defects and Incidents", so the summary and the Test Case cite one build and one failure count; attribute the 12-failed figure to Issue #16's record rather than presenting it as the branch's current state.
- **Test Evaluation Summary#F8** (Minor, `contained-defect`) — "Defects and Incidents" omits an open `nature:defect` issue: Issue #21 (`severity:major`, `priority:critical`, `cr:approved`, `assigned:implementer`), the integration classes `TRUNCATE` the one shared PostgreSQL 18 database — the defect the current red run 52007323998 names (10 of 135 fail, `PostgresNewsStoreTests.ux_news_featured_refuses_a_second_featured_row_at_the_store`). §Conclusions attributes the failures to "the integration fixture" but the defects table a milestone reader checks does not carry the issue that records that cause, while Issue #16 alone is listed. *Remediation:* add Issue #21 with its labels and its consequence, and restate the Issue #16 row so the two read as the pair the tracker holds.

Test Evaluation Summary#F5, #F6 and #F7 are closed as Resolved: R008 is stated at P5 × I4 = 20 in every place, Issue #13 and Issue #12 are in "Defects and Incidents", and no line of the body dates the artifact to another iteration. The mission verdict holds: the Evaluation Mission is not met, all five architecture measures are bound and none taken, the blocker is named (Issue #16 in this run, Issue #6 still open for `main`), and no pass rate or coverage figure is claimed.

#### Risk List

- **Risk List#F2** (Minor, `contained-defect`) — the List repeats a superseded build fact for R008's cause: "Twelve of those cases fail at the integration fixture" in §Scoring record and "the twelve PostgreSQL integration cases fail at their own fixture" in the R008 register row, while the branch's current run 52007323998 reports 135 executed, 10 failed, 0 skipped. R009's retirement rests on the service existing, not on the count, and still holds. *Remediation:* cite the run and count the tools report now and attribute the 12-failed figure to Issue #16's record.

No other finding: the scale is cited not defined, every risk carries probability, impact and the band of their product, each open risk names its owner and its strategy with the stage that removes its cause, the grant paragraph now ranks the three highest exposures correctly (R008, R003, R005), R009 is retired citing the record that removed its cause, and all nine risks hang in the tree with the `DependsOn` edges the Traceability table declares.

#### Test Case

No finding. Fourteen of fourteen points Pass. TC-001 – TC-060 each carry a `Tests` edge, every UC-001 – UC-011 and NFR-001 – NFR-004 is reached, the twenty-one uncovered ideas are enumerated in Coverage Gaps with their exposure, and Test Case#F2 is closed as Resolved: all three occurrences now carry R008 at P5 × I4 = 20 "as the Risk List scores it", and the measure-order note cites R003 at P3 × I5 = 15.

#### Change Request

No finding. Twelve of twelve points answered, one NotApplicable (CRQ-RELEASE — no release gate exists in Elaboration). Change Request#F1 is closed as Resolved: §Register and §Register metrics now match `scm_list_issues(state=all)` exactly — fourteen change requests registered, eight open (Issue #16, #21, #6, #10, #18, #15, #12, #4), six closed (`cr:complete`), each open row naming its executor, Issue #13 registered as closed on the supersession PR #14 / PR #17 effected, and Issue #19 carrying the one `architect:concurs` on record. One label discrepancy remains outside this lens: the Register names `Issue #4` as registered (not `cr:complete`), and the tracker agrees; no finding is owed.

#### Vision, Supplementary Specification, Design Model

No finding. Vision 12 of 12 points Pass — four stakeholders, thirteen declared exclusions under «Not in scope», FR-001 – FR-011 each answered by a feature, every feature consistent with every declared constraint. Supplementary Specification 10 of 10 points Pass — NFR-001 – NFR-004 and CON-001 – CON-016 each carried, each verifiable, none inventing a design or a figure the declared scope does not declare. Design Model 19 of 21 points Pass with two NotApplicable (the capsule points: `real-time-system = false`, the model carries no Capsules section) — forty-two design classes and analyses, ten interface contracts with signatures, preconditions and postconditions, four stored records, eight sequence diagrams; all four findings of Elaboration 2 (Design Model#F1 – #F4) stand Resolved.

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

#### Open Critical findings — CONFIRMED

None. No finding of severity Critical is open on any artifact of this phase; no Critical finding is confirmed and nothing escalates to the stakeholder through this lens.

```
[FINDINGS] read=all 21 open records across Iteration Plan, Risk List, Software Architecture Document, Test Evaluation Summary, Implementation Model, Development Case, Use-Case Model, Iteration Assessment, Test Case, Change Request (project-wide read_artifact_findings), unread=none, open Critical=0 [], open Major=6 [Implementation Model#F1, Implementation Model#F2, Implementation Model#F8, Use-Case Model#F2, Iteration Assessment#F3, Change Request#F1]
```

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
<!-- review: Elaboration I3 -->

#### Findings — Elaboration iteration 3, implementation discipline lens

Four findings of this lens stand on `Implementation Model` after this hand-off: 0 Critical, 0 Major, 2 Minor, 2 Info. One of the four (`#F10`) is a prior finding recorded again under its own `findingKey`; three are new (`#F11`, `#F12`, `#F13`). Three prior findings of this lens were closed as Resolved in the reconciliation state before any new defect was recorded.

```plantuml
@startuml
title Defect distribution - Code Reviewer lens, Elaboration iteration 3, PR #14

hide empty members
skinparam classAttributeIconSize 0

package "Critical - 0" {
  class "none" as CRIT <<none>> {
    nothing escalates to the stakeholder
  }
}

package "Major - 0 recorded this hand-off" {
  class "none" as MAJ <<none>> {
    the two Major findings of the previous
    hand-off are closed as Resolved
  }
}

package "Minor - 2, recorded this hand-off" {
  class "Implementation Model#F11\ncontained-defect\n[Worker categories] opens no\ndistinct state; manage bound and\nnever read" as N1 <<Minor>>
  class "Implementation Model#F13\ncontained-defect\nmiddleware answers 400 for every\nInvalidOperationException,\nincluding platform faults" as N2 <<Minor>>
}

package "Info - 2, observation" {
  class "Implementation Model#F10\nobservation\nPostgreSQL integration cases\nstill skip in CI; no service,\nno CUBA_PORTAL_TEST_POSTGRES" as I1 <<Info>>
  class "Implementation Model#F12\nobservation\nProgram.cs and the six AddPortal*\nextensions never built by any test" as I2 <<Info>>
}

package "Prior findings of this lens - 4, reconciled" {
  class "Resolved - 3" as RES <<closed>> {
    Implementation Model#F8 design-divergence - Major
    Implementation Model#F2 untested-delivery - Major
    Implementation Model#F9 contained-defect - Minor
  }
  class "Open and re-recorded - 1" as OPEN <<open>> {
    Implementation Model#F10 observation - Info
  }
}

RES --> MAJ : closure precedes recording
OPEN --> I1 : re-recorded under its findingKey
N1 --> N2 : a Minor holds no merge

note bottom
  PR #14 APPROVED (review 6516640719).
  CI green, run 51996894126 at 4dbc230c.
  Build-tree check: 109 changed files, all under src/ or tests/.
  Nine modules inspected of nine, plus the two external edges.
end note
@enduml
```

```plantuml
@startuml
title Annotated findings - the nine SAD modules PR #14 touches, third hand-off

skinparam componentStyle rectangle

package "src/CubaCorpPortal/ - COMP-001 Portal Web Surface" {
  component "Pages CLS-001..006 + _Layout\nIndex, Clocking, News, Directory,\nPublishNews, Report, Session" as W1
  component "Controllers CLS-012..018\n+ Program.cs + Authentication" as W2
  component "wwwroot\nclocking-press.js, site.css" as W3
}

package "src/CubaCorpPortal.Platform/ - COMP-002..006, 007, 008, 009\none project, namespaces + Compile Include\n[DEFERRED - requires Integrator, Issue #2]" {
  component "Clocking COMP-002, 003\nIClockDay, IMonthReport" as P1
  component "News COMP-004\nINewsFeed, INewsEditorial" as P2
  component "Directory COMP-005\nIPersonLookup, ICategoryLink" as P3
  component "Audit COMP-006\nIAuditedWrite" as P4
  component "Platform COMP-007, 008, 009\nIPortalStore, ISessionIdentity,\nICorporateClock" as P5
}

package "External" {
  component "Keycloak OIDC\nCON-003" as KC
  component "Active Directory\nLDAP read only, CON-002" as AD
  component "PostgreSQL 18\nNFR-004" as PG
}

W1 --> W2 : page handlers delegate the rule
W2 --> P1
W2 --> P2
W2 --> P3
W2 --> P4
W2 --> P5
W3 --> W1 : posts the client pressId
P1 --> P4
P2 --> P4
P3 --> P4
P1 --> P5
P2 --> P5
P3 --> P5
P4 --> P5
P5 --> PG : Npgsql explicit SQL
W2 --> KC : AddOpenIdConnect
P3 --> AD : LDAP read

note top of W1
  Implementation Model#F8 RESOLVED (Major).
  Index.cshtml carries the hidden pressId field and
  loads clocking-press.js; OnPostPressAsync(Guid pressId)
  passes the client key to IClockDay.PressAsync and
  mints none. A replay writes one row (R003).
  #F9 RESOLVED: [Correct day] per row opens the day
  panel prefilled from that row (Report.cshtml).
  #F11 Minor: the [Worker categories] sidebar entry
  passes manage=true, which DirectoryModel never reads.
end note

note right of W2
  Implementation Model#F13 Minor: the error middleware
  answers 400 for every InvalidOperationException,
  including PortalDataStore.RequireTransaction and the
  row reader - a server fault reads as a client error.
  #F12 Info: Program.cs and the six AddPortal*
  extensions are never built by a test.
end note

note bottom of P2
  Implementation Model#F2 RESOLVED (Major).
  PostgresNewsStoreTests, PostgresCategoryLinkTests and
  PostgresExportContractTests take NewsStore,
  CategoryLinkRepository and the FR-005 export contract
  against PostgreSQL 18. Pages compiled into the test
  project; PageHandlerTests covers the seven page models
  and the CON-011 Forbid guard of each HR handler.
end note

note bottom of PG
  Implementation Model#F10 Info, re-recorded: the
  PostgreSQL integration cases skip in CI until
  Issue #10 provisions a service and exports
  CUBA_PORTAL_TEST_POSTGRES.
end note

note bottom of AD
  Read-only adapter unchanged: no write, no cache,
  one projected paged server-filtered query per search.
end note

note bottom of KC
  PortalAuthenticationExtensions registers the cookie
  and AddOpenIdConnect 10.0.16 with PKCE and
  MapInboundClaims = false; FallbackPolicy requires an
  authenticated user for every route but /healthz.
end note
@enduml
```

#### PR #14 — feature/E3-R003-clocking-press → iteration/E3

**Disposition: APPROVED** (review 6516640719). Modules of the SAD §Implementation View inspected: 9 of 9 — COMP-001, COMP-002, COMP-003, COMP-004, COMP-005, COMP-006, COMP-007, COMP-008, COMP-009 — plus the two external edges (Keycloak OIDC, Active Directory). CI green on `4dbc230c69270e2b1e84405f91f32932ff1f7074` (run 51996894126). Build-tree check passes: 109 changed files, every one under `src/` or `tests/`, no second manifest. PR body carries `Implements: UC-001`. The base is `iteration/E3` — PR #1's base `iteration/E1` is the superseded workspace (Issue #13), so this reworked branch was cut from the Elaboration 3 integration line and reviewed as its own PR; PR #1 carries a supersession comment and no new finding.

**Implementation Model#F11** — `contained-defect`, **Minor**. The `[Worker categories]` sidebar entry opens SCR-04 in no distinct state. The Design Model's navigation note states that the two entries `[Directory]` and `[Worker categories]` open the same screen and that the second opens it in the category-management state; `Pages/Shared/_Layout.cshtml` links the entry as `/Directory?manage=true`, and `DirectoryModel.OnGetAsync` binds `bool manage` and never reads it — the two entries render an identical screen. FR-002 still holds (the `[Worker category]` control renders from `IsHr` alone), so nothing downstream builds on the missing state.
*Remediation:* render the category-management state when `manage` is true — the worker-category column and the `[Worker category]` control presented as the screen's subject — or drop the parameter and state the single-state reading in the Design Model §Boundary Classes and Navigation Map, in the same PR chain.

**Implementation Model#F13** — `contained-defect`, **Minor**. The error middleware in `src/CubaCorpPortal/Program.cs` answers 400 Bad Request for every `InvalidOperationException`, not only for the precondition refusals it means to answer. The same type is what the platform raises for a fault of its own — `PortalDataStore.RequireTransaction` ("No open transaction: a write runs inside IPortalStore.InTransactionAsync"), `PortalRowExtensions` ("Column 'x' is null and is required") and `ClockingDayStore` ("The clocking record was neither appended nor found") — so a server defect is reported to the caller as a client error and a genuine 500 disappears from the estate's logs.
*Remediation:* give the precondition refusals a type of their own, as `HrRequiredException`, `ClockingDayCompleteException`, `ReasonRequiredException` and `DayShapeInvalidException` already are, and map only those to 400 in the middleware.

**Implementation Model#F10** — `observation`, **Info** (persisting; re-recorded under its own `findingKey`). The PostgreSQL integration cases still do not run in CI: `PostgresTestDatabase.PrepareAsync` calls `Assert.Skip` when `CUBA_PORTAL_TEST_POSTGRES` is unset, and `.github/workflows/ci.yml` provisions no PostgreSQL service and sets no such variable for the test job — so the cases of the previous hand-off plus the three suites this PR adds (`PostgresNewsStoreTests`, `PostgresCategoryLinkTests`, `PostgresExportContractTests`) report Skipped on every run. The tests are honest — a measure not taken is never recorded as passed — but no CI run has yet exercised a store or the FR-005 export against the database.
*Recommendation for the Integrator (Issue #10) and the Tester:* provision a PostgreSQL 18 service in the test job and export `CUBA_PORTAL_TEST_POSTGRES`, so R003, R005 and R004 execute in CI instead of skipping.

**Implementation Model#F12** — `observation`, **Info**. The composition root is untouched by tests. `Program.cs` and the six `AddPortal*` extensions (`AddPortalPlatform`, `AddPortalAudit`, `AddPortalDirectory`, `AddPortalClocking`, `AddPortalNews`, `AddPortalAuthentication`) are never built: the test project compiles the Platform, Controllers and Pages sources and constructs every controller and page model by hand, so a missing or mis-scoped registration surfaces only at deployment. Two configuration sections are fail-fast at startup — `ConnectionStrings:Portal` and `Authentication:Oidc:Authority` with `ClientId` — and no file in the repository supplies them.
*Recommendation for the Implementer and the Deployment Manager:* add a registration test over a `ServiceCollection` for the six extensions with an in-memory configuration, and record the two required configuration sections in the deployment runbook `docs/DEPLOYMENT_STRATEGY.md` owns.

**What passed, module by module.** Mechanism discipline holds: every store access through `IPortalStore`/`IPortalSession`, every clocking write through `IClockDay`, every audited write through `IAuditedWrite` in the caller's transaction (correction, category assign/clear, news publish/edit/unpublish/feature); the schema holds CON-001, CON-006, CON-010, CON-012, CON-013, CON-016 and R003 as constraints and indexes (`ux_clocking_press`, `ux_clocking_day_open`/`_complete` scoped to `source='Employee'`, `ux_news_featured`); no delete path on a news item and no update or delete on a clocking row, also asserted by `NoDeletePathTests`; `ICorporateClock` owns every UTC and Europe/Madrid conversion; the LDAP adapter stays read-only, stateless and uncached (CON-002); identity comes from the session and never from a request parameter (CON-008, CON-011); no access decision reads the worker category (CON-014); the FR-005 export emits the eight columns in order, the Madrid month boundary, empty-not-zero for a missing clock-out and `HoursWorked` from the recorded instants.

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
<!-- review: Elaboration I3 -->

#### Resolutions and Actions — Elaboration iteration 3, technical lens

Thirteen findings of this lens were open at the open of this milestone. Each was disposed in the reconciliation state, before any new defect was recorded, on the artifact's current content: eleven closed as **Resolved** on the corrected text, two recorded again under their `findingKey` because the defect still stands.

```plantuml
@startuml
title Finding closure state - Reviewer lens, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Prior findings of this lens - 13 disposed" {
  class "Resolved - 11" as RES <<closed>> {
    f2 = Development Case#F2 - diagram title
    f2b = Use-Case Model#F2 - SUSPECT links cleared
    f3 = Use-Case Model#F3 - diagram title
    f7 = Iteration Plan#F7 - R008 exposure cited
    f5 = SAD#F5 - R008 exposure cited
    f6 = SAD#F6 - confrontation order restated
    f5t = Test Evaluation Summary#F5 - R008 at 20
    f6t = Test Evaluation Summary#F6 - Issue #13, #12 listed
    f7t = Test Evaluation Summary#F7 - iteration dating removed
    f2c = Test Case#F2 - R008 at 20, as the Risk List scores it
    f1cr = Change Request#F1 - ledger matches the tracker
  }
  class "Recorded again under key - 2" as RER <<open>> {
    f3t = Test Evaluation Summary#F3 - superseded CI runs
    f1im = Implementation Model#F1 - PR #17 not delivered
  }
}

package "New defects recorded this milestone - 6" {
  class "Major - 1" as NEWM <<Major>> {
    f4ucm = Use-Case Model#F4 trace-gap
  }
  class "Minor - 5" as NEWN <<Minor>> {
    f3dc = Development Case#F3
    f7sad = Software Architecture Document#F7
    f8itp = Iteration Plan#F8
    f8tes = Test Evaluation Summary#F8
    f2rl = Risk List#F2
  }
}

RES --> NEWM : closure precedes recording
RER --> NEWN : one key, one row, never a duplicate

note bottom
  No finding was deferred and none rejected at this milestone.
  Every closure rests on the artifact's own corrected text or on a
  tool result, never on a narrative claim: the trace tree for the
  Use-Case Model links, scm_list_issues for the Change Request
  ledger, scm_get_build_status for the CI facts.
end note
@enduml
```

| Artifact | findingKey | Was | Disposition | Basis |
|---|---|---|---|---|
| Development Case | F2 | Minor | Resolved | Organization-baseline diagram title carries no iteration qualifier |
| Use-Case Model | F2 | Major | Resolved | SEQ-002 → UC-003 and SEQ-008 → UC-002 no longer «SUSPECT» in the trace tree; the two links are absent from the Work Order's awaiting-review list |
| Use-Case Model | F3 | Minor | Resolved | Use-Case Diagram title reads "Cuba Corp Portal - Use-Case Diagram" |
| Iteration Plan | F7 | Minor | Resolved | Gantt note and Stretch 4 note cite the Risk List, restating no exposure; "What it inherits" cites it too |
| Software Architecture Document | F5 | Minor | Resolved | No occurrence of R008 at P4 × I4 = 16 remains; the press-key ADR, §Use-Case View, §Quality, the retirement table and "What the next iteration inherits" all cite the Risk List |
| Software Architecture Document | F6 | Minor | Resolved | "What the next iteration inherits" carries the order R003, then R006 and R001, then R004, then R005 |
| Test Evaluation Summary | F5 | Minor | Resolved | R008 stated at P5 × I4 = 20 in the "Testing risks" row, the measures closing paragraph and §Conclusions |
| Test Evaluation Summary | F6 | Minor | Resolved | Issue #13 and Issue #12 are in "Defects and Incidents" with their labels and consequences |
| Test Evaluation Summary | F7 | Minor | Resolved | No line of the body dates the artifact to another iteration; the workflow diagram partition reads "The integration line of this iteration" |
| Test Case | F2 | Minor | Resolved | All three occurrences carry R008 at P5 × I4 = 20 "as the Risk List scores it" |
| Change Request | F1 | Major | Resolved | §Register, §Register metrics and §Decisions and Status match `scm_list_issues(all)` exactly — 14 registered, 8 open, 6 `cr:complete` |
| Test Evaluation Summary | F3 | Minor | **recorded again** | The summary still cites run 51961594495 / `b36ad169` on `main` and run 52006393640 / `b83e3182` with 12 failed on `iteration/E3`; the tools report `main` at 52011246058 / `9022f6c3` and `iteration/E3` at 52007323998 / `30386a52` with 10 failed |
| Implementation Model | F1 | Major | **recorded again** | PR #17 (`iteration/E3` → `main`) is OPEN and CHANGES_REQUESTED by the Architecture Baseline Gate; `iteration/E3` is CI-red at run 52007323998 (10 of 135 failed) |

**Actions that follow from this milestone, by owner.** Each is the owner's work on the artifact or the record it names. No action cuts or defers declared scope.

| Action | Owner | Finding |
|---|---|---|
| Clear the red on `iteration/E3`: serialize the integration classes against the one PostgreSQL 18 database (Issue #21) and fix the schema apply / `TRUNCATE` path and the store test path (Issue #16) on a `feature/E3-*` branch cut from `iteration/E3`; Code Reviewer approves; merge with an APPROVED review state recorded (Issue #11) | Implementer, Code Reviewer, Integrator | Implementation Model#F1 |
| Resubmit PR #17 on a CI-green `iteration/E3` — correcting the `@endenduml` delimiter (Issue #18) — for the Architecture Baseline Gate; tag the baseline on the green merge commit; emit the terminal decision on PR #9 and PR #1 (Issue #15) | Integrator, Software Architect, Code Reviewer | Implementation Model#F1 |
| Review the eight «SUSPECT» links (ACL-001 → UC-001, ACL-002 → UC-001, ACL-002 → UC-004, ACL-005 → UC-001, INT-001 → UC-001, INT-001 → UC-002, INT-001 → UC-004, SEQ-001 → UC-001) against the UC-001 / UC-002 / UC-004 flows and clear them, or correct the flow where a realization carries a step the flow does not hold | System Analyst | Use-Case Model#F4 |
| Restate both lines that keep R009 open — the Organization assessment "Risk profile" row and the Proof-of-Concept trigger note — against the Risk List, which retired it | Process Engineer | Development Case#F3 |
| Cite the Risk List for R009's status, name Issue #16 and Issue #21 as the live block, and stop resting the untaken measures on the closed `Implementation Model#F2`, `#F3`, `#F4` | Software Architect | Software Architecture Document#F7 |
| Restate the LCA readiness rows: the gate verdict exists and is REQUEST CHANGES on PR #17; the blockers are Issue #16 and Issue #21 on `iteration/E3` CI, with Issue #6 for `main` and Issue #15 for the terminal decisions; Issue #10 is executed with 0 Skipped | Project Manager | Iteration Plan#F8 |
| Cite `main` at run 52011246058 / `9022f6c3` and `iteration/E3` at run 52007323998 / `30386a52` with 10 failed; add Issue #21 to "Defects and Incidents" with its labels and consequence | Test Manager | Test Evaluation Summary#F3, #F8 |
| Cite the current run and count for R008's cause and attribute the 12-failed figure to Issue #16's record | Project Manager | Risk List#F2 |

**The five architecture measures remain the LCA exit criterion nothing else substitutes for.** No measure is taken (0 of 5, the Test Evaluation Summary records); R003 at P3 × I5 = 15, R005 at 10 and R001, R004, R006 at 9 hold the score they held; R008 is held at P5 × I4 = 20; R009 is retired at the Elaboration 3 close on the CI service that executes its cases. The productive rework landed — PR #14 merged with review 6516640719 APPROVED and `Implementation Model#F8`, `#2` and `#9` closed — and the red of the first run that exercises a store is the integration fixture's own defect (Issue #21, Issue #16).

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

#### The open Major findings — what stands in front of the sanction

| Finding | Lens | Owner | What it holds |
|---|---|---|---|
| Implementation Model#F1 | Reviewer | Implementer, Integrator | `PR #9` (`iteration/E2` → `main`) is open and CHANGES_REQUESTED by the Architecture Baseline Gate; it integrates no productive code; no baseline is tagged |
| Implementation Model#F2 | Code Reviewer | Implementer | `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer untested; the FR-005 export contract asserted against the in-memory fake only |
| Implementation Model#F8 | Code Reviewer | Implementer | `IndexModel.OnPostPressAsync` mints `Guid.NewGuid()` per press; no screen carries the `pressId`, so R003's key is not on the product path |
| Use-Case Model#F2 | Reviewer | System Analyst | `SEQ-002 → UC-003` and `SEQ-008 → UC-002` stand `SUSPECT → System Analyst` in the trace tree |
| Change Request#F1 | Reviewer | Change Control Manager | The register omits `Issue #13` (`cr:logged`, `severity:major`, `priority:high`) from the register and from "Decisions and Status" |
| Iteration Assessment#F3 | Management Reviewer | Project Manager | Row 6 of "The seven objectives the Iteration Plan stated" reads Not met on `Software Architecture Document#F1` and `Test Evaluation Summary#F1`, which the ledger holds Resolved |

A Major finding holds the milestone while it stands. These six, together with 0 of the 5 architecture measures taken (Test Evaluation Summary) and an iteration-close PR integrating no productive code, are why the LCA is not achieved.

#### The open Minor findings and the Info

Fourteen Minor records and one Info record stand, listed in the ledger of the Findings block. They hold no milestone but the one that closes the cycle, and their owners fix them in their next turn after the Critical and Major findings. `Implementation Model#F10` is an observation the Integrator and the Tester may use — the PostgreSQL integration cases report Skipped in CI (`Issue #10`).

#### Concerns answered in this review

Four concerns were raised — three on the Reviewer lens's inspections, one on the Management Reviewer's. All four were upheld, each with the finding its lens recorded for it, and each point re-recorded Fail naming that finding. Moderation round 2 raised none.

| # | Lens | Artifact | Point | Answer | Finding |
|---|---|---|---|---|---|
| 1 | Reviewer | Test Evaluation Summary | IARI-DOC | Upheld — point re-recorded Fail | Test Evaluation Summary#F7 |
| 2 | Reviewer | Use-Case Model | IARI-DOC | Upheld — point re-recorded Fail | Use-Case Model#F3 |
| 3 | Reviewer | Development Case | IARI-DOC | Upheld — point re-recorded Fail | Development Case#F2 |
| 4 | Management Reviewer | Iteration Assessment | ITA-OBJECTIVES | Upheld — point re-recorded Fail | Iteration Assessment#F3 |

No concern is left without an answer, so the review closes moderated satisfactory. What stands in front of the milestone is the findings themselves, not the moderation.

#### No question is put to the stakeholder by this lens

No Critical finding is open, so nothing escalates. The review closes moderated satisfactory, so the sanction question is the Management Reviewer's to put — and no Major finding standing permits it. An open Critical holds the phase without asking anyone.

### Code Reviewer lens
<!-- review: Elaboration I3 -->

Closure of this lens's prior findings preceded the recording of the four findings of this hand-off: three were closed as Resolved through `resolve_artifact_finding`, one (`#F10`) was left open and re-recorded under its own `findingKey`. Findings of the other lenses are not touched here — each is closed only by the lens that recorded it.

```plantuml
@startuml
title Finding closure state - Code Reviewer lens, Elaboration iteration 3

hide empty members

package "Prior findings of this lens - 4, reconciled" {
  class "Closed Resolved - 3" as CLOSED <<closure>> {
    f8 = Implementation Model#F8 design-divergence
    f8 = the client-held pressId on the clocking card
    f2 = Implementation Model#F2 untested-delivery
    f2 = NewsStore, CategoryLinkRepository, Pages layer
    f9 = Implementation Model#F9 contained-defect
    f9 = [Correct day] per row, panel prefilled
  }
  class "Left open - 1, re-recorded" as OPEN <<open>> {
    f10 = Implementation Model#F10 observation
    f10 = same findingKey, still skips in CI
  }
}

package "Recorded at this hand-off - 4" {
  class "Major - 0" as NEW0 <<none>> {
    no Major holds PR #14
  }
  class "Minor - 2, Info - 2" as NEW1 <<minor>> {
    f11 = contained-defect, [Worker categories] state
    f13 = contained-defect, 400 for every fault
    f10 = observation, re-recorded
    f12 = observation, composition root untested
  }
}

CLOSED --> NEW0 : closure precedes recording
OPEN --> NEW1 : re-recorded under its findingKey
NEW0 --> NEW1 : zero Major, PR #14 approved

note bottom
  4 reconciled: 3 Resolved, 1 left open and re-recorded.
  PR #14 APPROVED (review 6516640719) - no Critical, no Major.
  PR #1 superseded by PR #14 (Issue #13); supersession comment posted.
  No Critical finding is open, so nothing escalates.
end note
@enduml
```

| Finding | Severity | Criterion | Owner to act | Order |
|---|---|---|---|---|
| Implementation Model#F11 | Minor | `contained-defect` | Implementer | In the owner's next turn — render the category-management state when `manage` is true, or state the single-state reading in the Design Model navigation map |
| Implementation Model#F13 | Minor | `contained-defect` | Implementer | In the owner's next turn — give the precondition refusals a type of their own so the middleware maps only those to 400 |
| Implementation Model#F10 | Info | `observation` | Integrator, Tester | Provision PostgreSQL 18 in the CI test job and export `CUBA_PORTAL_TEST_POSTGRES` (Issue #10) so the measures execute instead of skipping |
| Implementation Model#F12 | Info | `observation` | Implementer, Deployment Manager | A registration test over the six `AddPortal*` extensions, and the two required configuration sections recorded in the deployment runbook |

The deferral of `Implementation Model#F1` stands: the six-project layout the SAD §Implementation View maps is still not built, and both `src/CubaCorpPortal/CubaCorpPortal.csproj` and `tests/CubaCorpPortal.Tests/CubaCorpPortal.Tests.csproj` carry the `[DEFERRED — requires Integrator, Issue #2]` marker naming the approved change request that ends it. `Issue #2` closed `cr:complete` for the idempotent sync, but the csproj marker records that `dotnet sln add` on the regenerated `.slnx` still refuses a project whose `ProjectReference` chain names a project the solution already holds (CI run 51996279817), so the six ProjectReference projects remain unbuilt and the compile-time boundary is still not enforced — the marker is what keeps the divergence recorded rather than silent.

No action cuts or defers declared scope.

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

Stakeholder confirmation: CONFIRMED
Stakeholder sanction: REFUSED

Stakeholder acceptance: "Do you accept the restated Elaboration plan of record — the Iteration Plan now carries Elaboration 3 as the iteration R008's avoidance adds to the phase, with the Construction schedule behind it? (Its scope is unchanged: no declared requirement is cut or deferred.)" — Yes. "LCA review — my verdict: No-Go. Open defects at this milestone: 0 Critical, 6 Major. Knowing this, do you sanction advancing past the Lifecycle Architecture milestone?" — No. "Anything the team must know — a decision, a correction, a priority." — let's try to fix and close major findings.

```plantuml
@startuml
title Milestone decision and stakeholder sanction - LCA at the Elaboration 2 close, Management Reviewer lens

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
state "NO-GO - the LCA is not sanctioned at Elaboration iteration 2" as NoGo
NoGo : the architecture baseline is not certified
NoGo : no high-magnitude risk is retired on a recorded measure
NoGo : Elaboration iterates - Elaboration 3
NoGo --> Sanction
state "Sanction put to the stakeholder, once - the review is satisfactory" as Sanction
Sanction : Stakeholder confirmation: CONFIRMED
Sanction : Stakeholder sanction: REFUSED
Sanction : direction - fix and close the Major findings
Sanction --> Recorded
state "Recorded" as Recorded
Recorded : requiresIteration = true
Recorded --> [*]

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
| Are the high-magnitude risks retired? | No. 0 of 5 architecture measures taken; R008 re-scored upward to P5 × I4 = 20 with its trigger fired a second time; R003 15, R005 10, R001, R004, R006 at 9 unchanged; R009 raised at P3 × I3 = 9; no risk retired and none moved down |
| Did the iteration meet its own plan? | 4 of 10 exit criteria met (E1, E6, E9, E10); E2, E3, E4, E5, E7, E8 not met. All six objectives the Iteration Plan stated are answered met or not met with evidence; four are not met. One of those verdicts — row 6, "Close what the LCO milestone left" — does not hold on the ledger and is recorded as `Iteration Assessment#F3` (Major) |
| Is there anything only the stakeholder can unblock? | No. No Critical finding is open on any artifact. `Issue #6` (`severity:blocker`, `priority:critical`) and `Issue #10` are the team's own rework: CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only (CON-002) |
| Was any declared scope cut or deferred? | No. Eleven declared FRs realised 1:1 by UC-001 – UC-011, sixteen constraints, four NFR thresholds and three business goals carried. R008's contingency is an added Elaboration iteration, not a scope cut, and no token budget is declared so no box exists to cut against |
| Is the plan of record fit to carry Elaboration 3? | Yes, and the stakeholder accepted it: the roadmap holds three Elaboration iterations with the Construction schedule restated; "Next iteration plan" opens on R008 with the work its avoidance names (`Issue #6` — `Implementation Model#F8` and `#F2` — and `Issue #2`), then R009 with the CI PostgreSQL service (`Issue #10`), then the five measures in the confrontation order the plan and the Risk List state identically. Its spend is in the two currencies the system measures, the Inception measured actual is quoted once and correctly, and the Elaboration forecast carries `[ASSUMPTION — requires validation]` with its basis |

**What the stakeholder decided.** The stakeholder confirmed the restated Elaboration plan of record — the Iteration Plan carrying Elaboration 3 as the iteration R008's avoidance adds to the phase, with the Construction schedule behind it, scope unchanged — and refused the LCA sanction on the verdict and the six open Major findings put before them. The direction recorded is to fix and close the Major findings. No scope decision, no deferral and no condition beyond that direction was stated, and none is recorded here.

**What `Iteration Assessment#F3` changes in this verdict.** The iteration's record of its own objectives is the evidence the milestone reads for whether the iteration met its plan; row 6 states the closure of the two findings the LCO milestone left as not recorded, which the finding ledger contradicts — both are Resolved by the Reviewer in Elaboration iteration 1. The Major finding does not decide the milestone: 4 of 10 exit criteria met, 0 of 5 measures taken and no certified baseline do. It does mean the iteration's outcome is stated one objective short of the ledger, and the Project Manager restates row 6 to Met before the next review reads it.

**What closes the verdict.** Elaboration 3 opens with the residual rework of PR #1 — the client-held `pressId` (`Implementation Model#F8`) and the `NewsStore`, `CategoryLinkRepository`, Pages-layer and PostgreSQL export-contract tests (`Implementation Model#F2`) — with the PostgreSQL 18 service and `CUBA_PORTAL_TEST_POSTGRES` in the CI test job (`Issue #10`, R009), then the five measures in the confrontation order R003 → R006, R001 → R004 → R005, each with its result recorded against its Test Case, the Architecture Baseline Gate on the iteration-close PR and the baseline tagged. The LCA is sanctioned when both exit criteria hold on the record: the baseline certified, and the high-magnitude risks with a decreasing trend line on a recorded measure.

**The four findings of this lens** (Iteration Assessment#F3 Major; Iteration Plan#F6, Risk List#F2, Iteration Assessment#F2 Minor) are the Project Manager's in its next turn. The Major is the assessment's own record of the iteration's objectives; the three Minor are one figure stated wrongly or twice — R008's exposure, R009's ranking, and the assessment's claim about corrections that have not landed.

### Review Coordinator lens
<!-- review: Elaboration I2 -->

<!-- review: Elaboration I2 -->

#### What the milestone holds on

The technical lens and the management lens both reach the same conclusion from different directions: the architecture baseline is complete and consistent on the documents — nine components behind ten interfaces, six ADRs, nineteen analysis classes and thirty-nine design classes, ten interface contracts, four stored records, every declared alternative and exception flow carried — and it is **not proven**. No architecture measure has a recorded result; `PR #9` (`iteration/E2` → `main`) is open and CHANGES_REQUESTED by the Architecture Baseline Gate; no baseline is tagged.

The six open Major findings name the work: the iteration-close PR integrates no productive code (Implementation Model#F1), `NewsStore`, `CategoryLinkRepository` and the Razor Pages layer are untested (Implementation Model#F2), R003's press key is not on the product path (Implementation Model#F8), two Realizes edges into the Use-Case Model stand `SUSPECT` (Use-Case Model#F2), the ledger every role reads omits `Issue #13` (Change Request#F1), and the Iteration Assessment's row 6 states a closure the ledger contradicts (Iteration Assessment#F3).

#### What this round leaves

Nothing awaits an answer: the four concerns of round 1 were all upheld, each point re-recorded Fail naming the finding its lens recorded, and moderation round 2 raised none.

No question is put to the stakeholder by this lens: no Critical finding is open. The sanction question is the Management Reviewer's, and no Major finding standing permits it.

#### Disposition — moderation, Elaboration iteration 2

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

**Nothing in this record marks the milestone, the iteration or the phase as achieved.**

### Code Reviewer lens
<!-- review: Elaboration I3 -->

**Disposition of this lens: APPROVED** — PR #14 (`feature/E3-R003-clocking-press` → `iteration/E3`) is approved (review 6516640719). No Critical finding and no Major finding of this lens stands on `Implementation Model`. The two Minor findings hold no merge; their owner fixes them in the next turn. The iteration's LCA verdict is not this lens's to give, and this lens records no milestone as achieved.

```plantuml
@startuml
title Code review compliance matrix - PR #14, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Fail - 3" {
  class "Programming guidelines - project layout" as F1 <<Fail>> {
    result = one project per subsystem not built
    evidence = CubaCorpPortal.Platform + Compile Include
    finding = Implementation Model#F1, DEFERRED under Issue #2
  }
  class "Design Model conformance - SCR-04 state" as F2 <<Fail>> {
    result = [Worker categories] opens no distinct state
    evidence = DirectoryModel binds manage, never reads it
    finding = Implementation Model#F11 Minor
  }
  class "Error handling" as F3 <<Fail>> {
    result = 400 for every InvalidOperationException
    evidence = platform faults read as client errors
    finding = Implementation Model#F13 Minor
  }
}

package "Pass - 11" {
  class "CI build status" as P1 <<Pass>> {
    evidence = run 51996894126, 4dbc230c, success
  }
  class "Traceability trailer" as P2 <<Pass>> {
    evidence = PR body "Implements: UC-001"
  }
  class "Build-tree coverage" as P3 <<Pass>> {
    evidence = 109 changed files, all under src/ or tests/,
               no second manifest
  }
  class "Dual coverage - black-box and white-box" as P4 <<Pass>> {
    evidence = unit tests per service, PageHandlerTests,
               EntryPointTests, PostgreSQL integration suites
  }
  class "Delivered element - the product runs it" as P5 <<Pass>> {
    evidence = R003 press key on the clocking card
  }
  class "SAD mechanism entry points" as P6 <<Pass>> {
    evidence = IPortalStore, IClockDay, IAuditedWrite,
               ISessionIdentity, ICorporateClock
  }
  class "Store-enforced invariants" as P7 <<Pass>> {
    evidence = ux_clocking_press, ux_clocking_day_open/_complete,
               ux_news_featured, ck_worker_category
  }
  class "No delete or update path (CON-010, CON-012)" as P8 <<Pass>> {
    evidence = NoDeletePathTests over src/
  }
  class "Identity and authorization (CON-008, CON-011)" as P9 <<Pass>> {
    evidence = session actor; Forbid guard per HR page handler
  }
  class "Declared scope not cut or deferred" as P10 <<Pass>> {
    evidence = client-held 5-minute retry built, not deferred
  }
  class "FR-005 export contract (R004)" as P11 <<Pass>> {
    evidence = 8 columns, Madrid boundary, empty-not-zero,
               HoursWorked from recorded instants
  }
}

note bottom
  14 checklist points: 11 Pass, 3 Fail.
  Two Fail are Minor and hold no merge; the third carries
  the [DEFERRED - requires Integrator, Issue #2] marker.
  Verdict: APPROVED.
end note
@enduml
```

| Checklist point | Result | Evidence |
|---|---|---|
| CI build status is green | Pass | run 51996894126 on `4dbc230c69270e2b1e84405f91f32932ff1f7074` |
| Traceability trailer in the PR | Pass | PR #14 body: `Implements: UC-001` |
| Build-tree coverage of every changed file | Pass | 109 changed files, all under `src/` or `tests/`, no second manifest |
| Programming guidelines — the version stack | Pass | Npgsql 11.0.0, System.DirectoryServices.Protocols 11.0.1, OpenIdConnect 10.0.16 (`docs/CONTRIBUTING.md` §4) |
| Programming guidelines — project layout | Fail | the six projects of the SAD §Implementation View are not built; both csproj files carry the `[DEFERRED — requires Integrator, Issue #2]` marker — Implementation Model#F1 |
| Dual coverage — black-box and white-box | Pass | service unit suites, `PageHandlerTests`, `EntryPointTests`, the four PostgreSQL integration suites; a replayed press, a blank reason, a cross-midnight pair and a directory outage each have their case |
| Delivered element — the product runs what the tests cover | Pass | the press key of R003 is carried by the clocking card and reaches `IClockDay.PressAsync` — Implementation Model#F8 |
| SAD mechanism entry points | Pass | `IPortalStore`/`IPortalSession`, `IClockDay`, `IMonthReport`, `INewsFeed`, `INewsEditorial`, `IPersonLookup`, `ICategoryLink`, `IAuditedWrite`, `ISessionIdentity`, `ICorporateClock` |
| Store-enforced invariants | Pass | `ux_clocking_press`, `ux_clocking_day_open`/`_complete` scoped to `source='Employee'`, `ux_news_featured`, `ck_worker_category`, `ck_news_state` |
| No delete or update path on clocking or news | Pass | the schema and the absence of such SQL; `NoDeletePathTests` |
| Identity and authorization | Pass | session actor only (CON-008); the HR guard on every controller and every page handler (CON-011); no access decision reads the worker category (CON-014) |
| Time and timezone | Pass | `ICorporateClock` owns every UTC and Europe/Madrid conversion; no class calls a date function directly (CON-004) |
| FR-005 export contract | Pass | eight columns in order, the Madrid month boundary, empty-not-zero for a missing clock-out, `HoursWorked` from the recorded instants, `Corrected = Y` where HR touched the day |
| Declared scope not cut or deferred | Pass | the browser-held five-minute clocking retry is built, not deferred |

**What this lens leaves for the next turn.** The two Minor findings (`#F11`, `#F13`) and the two observations (`#F10` for the Integrator and the Tester via Issue #10, `#F12` for the Implementer and the Deployment Manager) are the owner's work; none holds the merge of PR #14. No Critical finding of this lens is open, so nothing escalates to the stakeholder through it. The five architecture measures are not taken here: the SAD §Implementation View layout is still unbuilt, and the PostgreSQL integration cases the PR adds still skip in CI until Issue #10 lands — so the measures R003, R005 and R004 rest on code that is merged but not yet measured in the pipeline.
