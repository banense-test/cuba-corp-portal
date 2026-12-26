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
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

- Lens: Management Reviewer — project management lens, LCA milestone review, Elaboration iteration 3
- Work order date: 2026-12-26
- Artifacts inspected at this milestone: Risk List, Iteration Plan, Iteration Assessment — 3 of 3 of the lens's assigned artifacts; 32 inspection points answered, 28 Pass, 3 Fail, 1 NotApplicable
- Findings of this lens at this milestone: 3 — 0 Critical, 0 Major, 3 Minor
- Prior findings of this lens reconciled at this milestone: 4 — closed as Resolved 4, Deferred 0, Rejected 0, re-recorded 0
- Verdict recorded: NO-GO — the Lifecycle Architecture milestone is not sanctioned at Elaboration 3
- Sanction question: not put to the stakeholder this round — the moderation of this review is not yet closed, and two Major findings of the other lenses stand open

### Review Coordinator lens
<!-- review: Elaboration I3 -->

| Field | Value |
|---|---|
| Phase | Elaboration |
| Status | Draft |
| Milestone Target | LCA (end of Elaboration) — not yet achieved |
| Review event | LCA milestone review, Elaboration iteration 3 |
| Work order date | 2026-12-26 |
| Moderation round | 2 of at most 3 — CLOSED, satisfactory |
| Milestone verdict | not achieved |

- Lens participation in this review: Technical/Reviewer EXECUTED; Business/BusinessReviewer INACTIVE — did not evaluate this review (nothing to inspect); Management/ManagementReviewer EXECUTED.
- Inspection coverage in this review: Reviewer inspected 11 of 11 of its artifacts; Business Reviewer had nothing to inspect; Management Reviewer inspected 3 of 3 of its artifacts.
- Concerns raised by this moderation: 3, all `CopiesMatchTheirOwner` on the Reviewer lens's inspection of the Test Evaluation Summary, all raised in round 1 — 3 upheld, 0 dismissed, 0 without an answer. Round 2 raised 0.
- Findings open at this milestone: 16 records on 8 artifacts — 0 Critical, 2 Major, 12 Minor, 2 Info.
- Milestone verdict: not achieved — no Critical finding is open, so nothing escalates to the stakeholder; two open Major findings (`Implementation Model#F1`, `Use-Case Model#F4`) stand in front of the sanction.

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

Eleven artifacts were inspected at this milestone, each against the inspection list `get_inspection_checklist` returns for it: 160 points, 139 Pass, 8 Fail, 13 NotApplicable. Every Fail names the finding recorded for it.

```plantuml
@startuml
title Compliance matrix - inspection points per artifact, Reviewer lens, LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Artifacts inspected - 11 of 11, every point of its list answered" {
  class "Development Case\n13 points | 12 Pass 1 Fail\nFail: IARI-COPY -> #F3" as A1 <<inspected>>
  class "Vision\n12 points | 12 Pass 0 Fail\nno finding" as A2 <<inspected>>
  class "Use-Case Model\n29 points | 19 Pass 9 NotApplicable 1 Fail\nFail: IARI-TRACE -> #F4\nNA: the nine BIZ- points (Business Modeling INACTIVE)" as A3 <<inspected>>
  class "Supplementary Specification\n10 points | 10 Pass 0 Fail\nno finding" as A4 <<inspected>>
  class "Risk List\n11 points | 10 Pass 1 Fail\nFail: IARI-COPY -> #F2" as A5 <<inspected>>
  class "Iteration Plan\n13 points | 11 Pass 1 NotApplicable 1 Fail\nFail: IARI-COPY -> #F8\nNA: ITP-ACCEPTANCE (no AC-NNN declared)" as A6 <<inspected>>
  class "Software Architecture Document\n16 points | 15 Pass 1 Fail\nFail: IARI-COPY -> #F7" as A7 <<inspected>>
  class "Test Evaluation Summary\n9 points | 6 Pass 3 Fail\nFail: IARI-COPY + IARI-SCM -> #F3,\nTES-DEFECTS -> #F8" as A8 <<inspected>>
  class "Design Model\n21 points | 19 Pass 2 NotApplicable 0 Fail\nNA: DSM-CAPSULES, DSM-CAPSULE-BEHAVIOUR\n(real-time-system = false)" as A9 <<inspected>>
  class "Test Case\n14 points | 14 Pass 0 Fail\nno finding" as A10 <<inspected>>
  class "Change Request\n12 points | 11 Pass 1 NotApplicable 0 Fail\nNA: CRQ-RELEASE (no release gate in Elaboration)" as A11 <<inspected>>
}

class "Total points answered: 160\nPass 139 | Fail 8 | NotApplicable 13\nFindings open of this lens: 2 Major, 6 Minor, 0 Critical" as TOT <<total>>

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
  The eight Fail points map to seven findings: Test Evaluation Summary#F3
  answers both the IARI-COPY and the IARI-SCM point, Test Evaluation
  Summary#F8 answers TES-DEFECTS, and the other six points map one to one.
  Every Fail names the findingKey of the finding recorded for it.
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
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Review scope and criteria — LCA milestone, Elaboration iteration 3, project management lens

Review type: Lifecycle Milestone Review (LCA) — exit-criteria lens, not feasibility and not completion. The three project management artifacts the Work Order assigns this lens were inspected, each against the list `get_inspection_checklist` returns for it: 32 points, 28 Pass, 3 Fail, 1 NotApplicable. Every Fail names the finding recorded for it.

```plantuml
@startuml
title Compliance matrix - inspection points per artifact, Management Reviewer lens, LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Artifacts inspected - 3 of 3 of the lens's assignment" {
  class "Risk List\n11 points | 10 Pass 1 Fail\nFail: IARI-COPY -> Risk List#F3" as A1 <<inspected>>
  class "Iteration Plan\n13 points | 11 Pass 1 Fail 1 NotApplicable\nFail: IARI-COPY -> Iteration Plan#F7\nNA: ITP-ACCEPTANCE (no AC-NNN declared)" as A2 <<inspected>>
  class "Iteration Assessment\n8 points | 7 Pass 1 Fail\nFail: IARI-COPY -> Iteration Assessment#F4" as A3 <<inspected>>
}

class "Total points answered: 32\nPass 28 | Fail 3 | NotApplicable 1\nFindings of this lens: 0 Critical, 0 Major, 3 Minor" as TOT <<total>>

A1 --> TOT
A2 --> TOT
A3 --> TOT

note bottom
  All three Fail points are one root: an artifact restates a state
  another owner holds. No point fails on the risk scale, the scoring,
  the strategies, the owners, the roadmap, the exit criteria, the
  spend policy or the assessment's own record of the iteration.
end note
@enduml
```

**Upstream and record read to judge them:** the Risk List, Iteration Plan and Iteration Assessment in full, read against one another (the Scoring record against the plan's confrontation order, the readiness assessment against the assessment's exit criteria); the finding ledger in full (`read_artifact_findings` over all artifacts — 9 records open, 2 Major, 6 Minor, 1 Info); `model_query_traces` for R001 – R009 (all nine hang with the 26 `DependsOn` edges the Traceability table declares). The Work Order's Milestone Facts — 8 trace links awaiting review (System Analyst), no declared requirement untraced, 11 artifacts written since the prior milestone review — were read as the record, not taken from any artifact's text.

**Criteria applied at this LCA.**

| Criterion | What it asks at the LCA |
|---|---|
| Architecture stability | Is the architecture baselined, certified and stable enough to build on? |
| Risk retirement | Have the high-magnitude technical risks a decreasing trend line on evidence — a recorded measure, not a design decision naming a mechanism? |
| Iteration objective traceability | Does the Iteration Assessment evaluate the iteration against the objectives the Iteration Plan stated? |
| Plan feasibility | Is the plan sized in the two currencies the system measures, with no token box the project did not declare, and no declared scope cut or deferred against one? |
| Milestone criteria coverage | Is every exit criterion answered with a pass or fail and the evidence that decides it? |
| Conditional verdict enforcement | Were the conditions of the prior No-Go of Elaboration 2 resolved on the record? |
| Stakeholder acceptability | Obtained by asking the stakeholder at the sanction — not recorded as a defect while unasked |
| Verdict clarity | An unambiguous verdict: Go, No-Go, or Conditional with its conditions |

**Entry state verified before reviewing:** the three management artifacts are registered at Elaboration, Draft, and each carries Document Control at this phase and the LCA milestone target marked not yet achieved. The Iteration Assessment read at this close was written by the Project Manager before the review, the Risk List re-scored at the Elaboration 3 close, the Iteration Plan restated for this iteration. No artifact read was a placeholder.

**What this lens did not review:** the technical artifacts carry the Reviewer and Code Reviewer lenses' inspections; the Development Case, Vision, Use-Case Model, Supplementary Specification, Software Architecture Document, Test Evaluation Summary, Design Model, Test Case and Change Request were read here only as upstream to judge the three management artifacts against them. Business Modeling is INACTIVE (`business-process-led = false`).

**Prior state carried into this review — the Elaboration 2 No-Go and its conditions.** The stakeholder refused the LCA sanction at Elaboration 2 with the direction to fix and close the Major findings. Six Major findings stood then; two stand now: `Iteration Assessment#F3` was the one this lens owned and it is closed as Resolved at this milestone, and `Implementation Model#F1`, `#F2`, `#F8`, `Use-Case Model#F2`, `Change Request#F1` were closed or replaced by the lenses that recorded them. What remains open at this milestone is recorded in the Findings block of this lens's record and in the Review Coordinator's ledger.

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

<!-- review: Elaboration I3 -->

#### Findings — Elaboration iteration 3, technical lens

Nine findings of this lens stand at this milestone: 0 Critical, 2 Major, 7 Minor. Two of them are prior findings recorded again under their `findingKey` (Test Evaluation Summary#F3 Minor; Implementation Model#F1 Major); seven are new — Use-Case Model#F4 (Major) and Development Case#F3, Software Architecture Document#F7, Iteration Plan#F8, Test Evaluation Summary#F8, Risk List#F2, Test Evaluation Summary#F9 (Minor). Thirteen prior findings of this lens were disposed in the reconciliation state before any new defect was recorded: eleven closed as Resolved on the corrected text, two recorded again.

Test Evaluation Summary#F9 was recorded when the Review Coordinator's three concerns on the IARI-COPY point of that artifact were upheld: the defect table repeated Issue #13, Issue #19 and Issue #11 as open or parked where the tracker and the Change Request ledger, which own their state, record all three `cr:complete`. The point was re-recorded Fail naming that finding.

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

package "Minor - 7 open at this milestone" {
  class "Test Evaluation Summary#F3\ncontained-defect (re-recorded)\nrun 52006393640 / 12 failed vs\nrun 52007323998 / 10 failed" as N1 <<Minor>>
  class "Test Evaluation Summary#F8\ncontained-defect\nIssue #21 omitted from\nDefects and Incidents" as N2 <<Minor>>
  class "Test Evaluation Summary#F9\ncontained-defect\nIssue #13, #19, #11, #20 repeated\nas open where the tracker holds\nall four cr:complete" as N7 <<Minor>>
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
  Six Minor findings share one root: an artifact restates a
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
- **Test Evaluation Summary#F9** (Minor, `contained-defect`) — "Defects and Incidents" repeats the state of three change requests as the superseded state the tracker no longer holds, while opening with the claim that "The tracker is the authority for the state of each issue, and it is read here, never summarised": Issue #13 carries `cr:logged` and "it stays open in the tracker" where the tracker holds it closed `cr:complete` (superseded by PR #14); Issue #19 carries the parked gate label `needs-architect-review` where the tracker removes it and records `cr:complete` with `architect:concurs`; Issue #11 carries `cr:approved, assigned:integrator` where the tracker records `cr:complete` with no executor, honoured at the PR #14 merge. Issue #20 is listed among the issues presented as open although the tracker closes it `cr:complete`, and the label sets of Issue #16, Issue #18 and Issue #15 are quoted short of the labels the tracker holds. *Remediation:* restate every row from `scm_list_issues(state=open)`, carry only the issues the tracker reports open (Issue #16, #21, #6, #10, #18, #15, #12, #4), reduce Issue #13, #19, #11 and #20 to a one-line closed record each, quote the full label set of every row kept, and add the Issue #21 row the open tracker holds.

Test Evaluation Summary#F5, #F6 and #F7 are closed as Resolved: R008 is stated at P5 × I4 = 20 in every place, Issue #13 and Issue #12 are in "Defects and Incidents", and no line of the body dates the artifact to another iteration. The mission verdict holds: the Evaluation Mission is not met, all five architecture measures are bound and none taken, the blocker is named (Issue #16 in this run, Issue #6 still open for `main`), and no pass rate or coverage figure is claimed.

#### Risk List

- **Risk List#F2** (Minor, `contained-defect`) — the List repeats a superseded build fact for R008's cause: "Twelve of those cases fail at the integration fixture" in §Scoring record and "the twelve PostgreSQL integration cases fail at their own fixture" in the R008 register row, while the branch's current run 52007323998 reports 135 executed, 10 failed, 0 skipped. R009's retirement rests on the service existing, not on the count, and still holds. *Remediation:* cite the run and count the tools report now and attribute the 12-failed figure to Issue #16's record.

No other finding: the scale is cited not defined, every risk carries probability, impact and the band of their product, each open risk names its owner and its strategy with the stage that removes its cause, the grant paragraph now ranks the three highest exposures correctly (R008, R003, R005), R009 is retired citing the record that removed its cause, and all nine risks hang in the tree with the `DependsOn` edges the Traceability table declares.

#### Test Case

No finding. Fourteen of fourteen points Pass. TC-001 – TC-060 each carry a `Tests` edge, every UC-001 – UC-011 and NFR-001 – NFR-004 is reached, the twenty-one uncovered ideas are enumerated in Coverage Gaps with their exposure, and Test Case#F2 is closed as Resolved: all three occurrences now carry R008 at P5 × I4 = 20 "as the Risk List scores it", and the measure-order note cites R003 at P3 × I5 = 15.

#### Change Request

No finding. Twelve points answered: eleven Pass, one NotApplicable (CRQ-RELEASE — no release gate exists in Elaboration). Change Request#F1 is closed as Resolved: §Register, §Register metrics and §Decisions and Status now match `scm_list_issues(state=all)` exactly — fourteen change requests registered, eight open (Issue #16, #21, #6, #10, #18, #15, #12, #4), six closed `cr:complete`, each open row naming its executor, Issue #13 registered as closed on the supersession PR #14 / PR #17 effected, and Issue #19 the one `architect:concurs` on record.

#### Vision, Supplementary Specification, Design Model

No finding. Vision 12 of 12 points Pass — four stakeholders, thirteen declared exclusions under «Not in scope», FR-001 – FR-011 each answered by a feature, every feature consistent with every declared constraint. Supplementary Specification 10 of 10 points Pass — NFR-001 – NFR-004 and CON-001 – CON-016 each carried, each verifiable, none inventing a design or a figure the declared scope does not declare. Design Model 19 of 21 points Pass with two NotApplicable (the capsule points: `real-time-system = false`, the model carries no Capsules section) — 19 analysis classes and 39 design classes, ten interface contracts with signatures, preconditions and postconditions, four stored records, eight sequence diagrams; all four findings of Elaboration 2 (Design Model#F1 – #F4) stand Resolved.

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Findings — Elaboration iteration 3, project management lens

Three findings of this lens stand at this milestone: 0 Critical, 0 Major, 3 Minor — all three new, on the `IARI-COPY` point of each artifact's inspection list. The four prior findings of this lens were disposed in the reconciliation state before any new defect was recorded: all four closed as Resolved on the corrected text. None was deferred, rejected or re-recorded.

```plantuml
@startuml
title Defect distribution - Management Reviewer lens, LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Critical - 0" {
  class "none" as CRIT <<none>> {
    nothing escalates to the stakeholder
  }
}

package "Major - 0 recorded this milestone" {
  class "none" as MAJ <<none>> {
    the one Major this lens held at
    Elaboration 2 is corrected and
    closed as Resolved here
  }
}

package "Minor - 3, recorded at this milestone" {
  class "Risk List#F3\ncontained-defect\nrun 52006393640 with 12 failed restated;\nR008 iterations open begins at Inception 1" as N1 <<Minor>>
  class "Iteration Plan#F7\ncontained-defect\nreadiness: no gate verdict exists;\nIssue #13 and Issue #10 named as blockers" as N2 <<Minor>>
  class "Iteration Assessment#F4\ncontained-defect\nsame gate state in E7 and the O1 note;\nrun 52006393640 with 12 failed in four places" as N3 <<Minor>>
}

package "Prior findings of this lens - 4 reconciled this milestone" {
  class "Resolved - 4" as RES <<closed>> {
    Risk List#F2 - grant paragraph
    Iteration Plan#F6 - R008 exposure cited
    Iteration Assessment#F2 - E8 and V3 restated
    Iteration Assessment#F3 Major - row 6 reads Met
  }
  class "Deferred 0 - Rejected 0 - recorded again 0" as OTHER <<none>>
}

RES --> MAJ : closure precedes recording

note bottom of N3
  One root for all three: an artifact restates a state another
  owner holds. The Architecture Baseline Gate owns its verdict;
  the build status owns the failure count.
end note

note bottom
  Inspections recorded at this milestone: Risk List 11 points
  (10 Pass / 1 Fail); Iteration Plan 13 points (11 Pass /
  1 Fail / 1 NotApplicable); Iteration Assessment 8 points
  (7 Pass / 1 Fail). 32 points answered: 28 Pass, 3 Fail,
  1 NotApplicable. Verdict recommended: NO-GO.
end note
@enduml
```

#### Risk List

`Risk List#F2` (Minor) is closed as Resolved: "The grant this List cites" now matches the Scoring record — the three Highest-exposure risks are named as R008 (20), R003 (15) and R005 (10), all avoided, and R009 is named separately as Significant (P3 × I3 = 9), avoided by the Integrator's CI stage and now retired, with the Scoring record noted as ranking it below R005.

- **Risk List#F3** (Minor, `contained-defect`) — two values the List repeats differ from the record that owns them. The CI record: the Scoring record reads "CI run 52006393640 executes 135 cases with 0 Skipped. Twelve of those cases fail at the integration fixture (Issue #16, Issue #21)", the R008 register row repeats "the twelve PostgreSQL integration cases fail at their own fixture", and the R008 mitigation row reads "so the twelve failing cases reach their assertion" — while `iteration/E3` stands at run 52007323998, commit 30386a52: 135 executed, 10 failed, 0 skipped. The 12-failed figure is Issue #16's record of the earlier run, not the branch's state now. And the R008 register row gives "Iterations open" as "Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration", while the List's own treatment diagram places R008's raising in Elaboration 1 and R009's row correctly begins at Elaboration 2 — R008 did not exist at the Inception close. *Remediation:* cite `iteration/E3` at run 52007323998, commit 30386a52, 135 executed / 10 failed / 0 skipped in the Scoring record, the R008 register row and the R008 mitigation row, and attribute the 12-failed figure to Issue #16's record — R009's retirement rests on the service being provisioned and the cases executing at 0 Skipped, which holds at the current run. Start R008's "Iterations open" at Elaboration 1, as R009's begins at Elaboration 2.

Ten of eleven points Pass: the scale is cited from the baseline and none is defined here; every risk carries probability, impact and a magnitude that is the band of their product (R008 5×4=20, R003 3×5=15, R005 2×5=10, R001/R004/R006/R009 3×3=9, R007 2×4=8, R002 3×2=6); every open risk names its strategy with the stage that removes its cause, an owner role, a mitigation and a contingency; R001 cites the Riskpolicy grant for STK-003 and the avoided risks ask for none; R009's retirement cites the CI service and the Test Evaluation Summary section that records it; all nine risks hang in the trace tree with the 26 `DependsOn` edges the Traceability table declares.

#### Iteration Plan

`Iteration Plan#F6` (Minor) is closed as Resolved: the roadmap gantt note and the Stretch 4 note of the critical chain now cite the Risk List for R008's exposure instead of restating it, and no occurrence of P4 × I4 = 16 remains in the plan.

- **Iteration Plan#F7** (Minor, `contained-defect`) — the "LCA readiness assessment — Project Manager" states a state of the record the gate and the tracker supersede, on two rows. "Is the architecture baselined?" answers "It is not certified: no Architecture Baseline Gate verdict exists and no baseline is tagged" — the Software Architect's Architecture Baseline Gate has run on the iteration-close PR #17 and returned REQUEST CHANGES, so a verdict exists and is negative. "Is anything blocking?" names "Issue #13 (PR #1 targets the superseded workspace iteration/E1) and Issue #10 (the PostgreSQL cases report Skipped in CI)" — Issue #13 is closed `cr:complete` on the supersession PR #14 and PR #17 effected, and the integration cases no longer report Skipped: they execute 135 with 0 skipped and fail at the integration fixture (Issue #16, Issue #21). The readiness table a milestone reader consults names a blocker list, and a gate state, that the record contradicts. *Remediation:* restate the rows — the gate verdict exists and is REQUEST CHANGES on PR #17; the blockers are Issue #16 (`severity:blocker`, `priority:critical`) and Issue #21 (`severity:major`, `priority:critical`) on `iteration/E3` CI, with Issue #6 for `main` and Issue #15 for the terminal decisions on PR #9 and PR #1; Issue #10 is executed with the cases executing at 0 Skipped.

Eleven of thirteen points Pass and one is NotApplicable (ITP-ACCEPTANCE — no AC-NNN is declared, and the plan's AC layer records itself empty and mints none). The roadmap carries seven iterations across four phases with the milestone sequence and the four human gates, an UNANCHORED gantt with one ordinal tick per iteration and no duration claimed, and the Elaboration 3 critical chain named stretch by stretch; the six objectives each name the evidence that closes them; work items 1 – 25 each name an owner and an exit criterion, every one a stage the IARI process runs in Elaboration, with the roles that take no stage named; the twelve use cases addressed are named by identifier with the risk each carries; R008 opens the iteration at the highest exposure, then the confrontation order R003 → R006, R001 → R004 → R005 with the rule that sets it stated; the spend table quotes the Inception measured actual once and tags the Elaboration forecast `[ASSUMPTION — requires validation]` with its basis, with no token budget declared and no declared scope cut.

#### Iteration Assessment

`Iteration Assessment#F2` (Minor) is closed as Resolved: E8's evidence and V3 now name the corrections that landed and were closed and the findings still standing, each by identifier, and the sentence asserting corrections the artifacts did not carry is gone. `Iteration Assessment#F3` (Major) is closed as Resolved: row 6 of the Elaboration 2 record — "Close what the LCO milestone left" — now reads **Met**, with the ledger as its evidence (`Software Architecture Document#F1` and `Test Evaluation Summary#F1` hold a Resolved resolution recorded by the Reviewer lens in Elaboration iteration 1), the sentence "closure is the Reviewer lens's act and no resolution is recorded" is deleted, and the header states four met (1, 3, 6, 7) and three not met (2, 4, 5).

- **Iteration Assessment#F4** (Minor, `contained-defect`) — two states of the record are restated after they were superseded. The gate: the E7 row reads "No Architecture Baseline Gate verdict exists" and the note of the "Establish Architecture Baseline" objective reads "no Architecture Baseline Gate verdict is recorded" — the Architecture Baseline Gate has run on PR #17 and returned REQUEST CHANGES. The CI run: the "Address High-Risk Elements" objective, the E4 row, V1's root cause and the notes of both objectives diagrams cite run 52006393640 with "12 failed" / "12 of 135 cases fail" as the branch's state — the current run of `iteration/E3` is 52007323998 at commit 30386a52, 135 executed, 10 failed, 0 skipped, and the 12-failed figure belongs to Issue #16's record of the earlier run. No objective or exit-criterion verdict moves on the corrected record. *Remediation:* restate both states without changing a verdict — the gate verdict exists and is REQUEST CHANGES on PR #17; cite `iteration/E3` at run 52007323998, commit 30386a52, 135 executed / 10 failed / 0 skipped in the E4 row, the "Address High-Risk Elements" objective, V1's root cause and both diagram notes, attributing the 12-failed figure to Issue #16's record.

Seven of eight points Pass: the four phase objectives and the seven the Iteration Plan stated each carry a met or not met verdict with the evidence that closes it; E1 – E10 each carry met or not met with the artifact or tool result (4 met — E1, E4, E6, E9 — and 6 not met); V1 – V4 each carry a root cause and the adjustment it forces in the next iteration; every metric states the goal it answers and the decision it enables, with tokens and agent time in one currency and human queue time reported apart and never added, and no per-iteration velocity derived; the assessment declares no milestone verdict of its own.

#### Risk retirement — verified against the IARI scale

The LCA question is binary: have the high-magnitude risks been retired by evidence? At the Elaboration 3 close the answer is one cause removed, no risk retired on a measure. R009 is retired on the record that removed its cause — the CI test job provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES`, and the cases execute with 0 Skipped. R008 is held at P5 × I4 = 20, its trigger fired a third time. R003, R005, R004, R006 and R001 hold the score they held. All five architecture measures are recorded **not taken** in the Test Evaluation Summary.

```plantuml
@startuml
title Risk retirement state machine - magnitude transitions, Inception to the Elaboration 3 close

hide empty members
skinparam classAttributeIconSize 0

state "Inception 1 close" as INCEPT
state "Elaboration 1 close" as ELAB1
state "Elaboration 2 close" as ELAB2
state "Elaboration 3 close" as ELAB3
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
ELAB1 : R003 15, R005 10, R001/R004/R006 9 - measure NOT TAKEN
ELAB1 : 0 of 5 measures taken - NO RISK MOVED

ELAB2 : R008 20 High - RE-SCORED UPWARD, avoided
ELAB2 : R009 9 Significant - RAISED HERE, avoided
ELAB2 : 0 of 5 measures taken - NO RISK RETIRED

ELAB3 : R009 RETIRED - the CI service exists, 0 Skipped
ELAB3 : R008 20 High - held; trigger fired a third time
ELAB3 : R003 15, R005 10, R001/R004/R006 9 - unchanged
ELAB3 : 0 of 5 measures taken - NO RISK RETIRED ON A MEASURE
ELAB3 : PR #14 merged APPROVED - rework on the integration line

INCEPT --> ELAB1 : Elaboration 1 confronts the causes at design level
ELAB1 --> ELAB2 : the rework that did not land
ELAB2 --> ELAB2 : R009 raised, R008 re-scored upward
ELAB2 --> ELAB3 : residual rework merged, CI service provisioned
ELAB3 --> LCASTOP : 0 of 5 measures, baseline not certified

note right of ELAB3
  A risk is re-scored on its measure and on nothing else.
  R009 was retired on a removed cause, not on a measure.
  The Test Evaluation Summary records all five architecture
  measures NOT TAKEN. PR #17 stands CHANGES_REQUESTED.
end note

note bottom of LCASTOP
  The LCA exit criterion is unmet: no High or Significant risk
  has a decreasing trend line on a recorded measure, R008 moved
  upward twice and is held at its third trigger, and the
  architecture baseline is not certified.
end note
@enduml
```

#### LCA exit criteria — compliance

```plantuml
@startuml
title LCA milestone compliance matrix - Management Reviewer lens, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Exit criteria of the phase - E1 to E10" {
  class "Exit criteria E1 - E10" as X1 <<Fail>> {
    result = 4 met of 10
    met = E1, E4, E6, E9
    not met = E2, E3, E5, E7, E8, E10
    evidence = Iteration Assessment, Results Relative to Evaluation Criteria
  }
}

package "The two criteria the LCA turns on - both FAIL" {
  class "Architecture baseline certified" as X2 <<Fail>> {
    result = not certified
    evidence = Architecture Baseline Gate verdict on PR #17 is
               REQUEST CHANGES
    evidence = iteration/E3 CI-red, run 52007323998, 10 of 135 failed
    evidence = no baseline tagged
    finding = Implementation Model#F1 Major (Reviewer lens)
  }
  class "High-magnitude risks retired on evidence" as X3 <<Fail>> {
    result = 0 of 5 architecture measures taken
    evidence = Test Evaluation Summary - five bound, none taken
    evidence = Risk List - one risk retired (R009) on a removed
               cause; R008 held at P5 x I4 = 20
  }
}

package "Management content that PASSES" {
  class "Risk magnitude is the band of exposure" as P1 <<Pass>> {
    evidence = Scoring record - R008 20, R003 15, R005 10,
               R001/R004/R006/R009 9, R007 8, R002 6
  }
  class "Risk List re-scored on the recorded measure" as P2 <<Pass>> {
    evidence = R009 retired on the removed cause; R008 held;
               the other six hold their score
  }
  class "Iteration objectives stated met or missed" as P3 <<Pass>> {
    evidence = Iteration Assessment, Iteration Objectives Reached
    note = row 6 of the Elaboration 2 record reads Met on the ledger
  }
  class "Variances carry root cause and adjustment" as P4 <<Pass>> {
    evidence = V1 - V4, each with an adjustment for the next iteration
  }
  class "Next-iteration boundary grounded in the Risk List" as P5 <<Pass>> {
    evidence = Iteration Plan - the fixture repair first (Issue #21,
               Issue #16), then the five measures in the order
  }
  class "Plan sized in the two measured currencies" as P6 <<Pass>> {
    evidence = Inception actual quoted once; Elaboration forecast
               tagged ASSUMPTION; no token budget declared
  }
  class "No Critical finding open" as P7 <<Pass>> {
    evidence = read_artifact_findings, all artifacts - 0 Critical
  }
  class "No declared scope cut or deferred" as P8 <<Pass>> {
    evidence = 11 FR realised 1:1 by UC-001 - UC-011;
               16 CON, 4 NFR, 3 BG carried
  }
}

note bottom
  One risk retired on a cause, no risk retired on a measure: the
  five architecture measures are recorded not taken.
end note
@enduml
```

| LCA question | Verdict | Evidence |
|---|---|---|
| Is the architecture baselined and stable? | Not certified | On the documents the baseline is consistent — nine components, ten interfaces, six ADRs, the views, the design classes and interface contracts. It is not certified: the Architecture Baseline Gate on PR #17 returned REQUEST CHANGES, `iteration/E3` is CI-red at run 52007323998 (10 of 135 failed), no baseline is tagged (`Implementation Model#F1`, Reviewer lens, Major) |
| Are the high-magnitude risks retired? | No | 0 of 5 architecture measures taken (Test Evaluation Summary). One risk retired on a removed cause (R009, the CI service); R008 held at P5 × I4 = 20 with its trigger fired a third time; R003 15, R005 10, R001/R004/R006 9 unchanged. No High or Significant risk has a decreasing trend line on a recorded measure |
| Is Construction viable? | Not yet answerable | Construction is viable when the LCA certifies the architecture proven; that rests on the same five measures |
| Did the iteration meet its own plan? | 4 of 10 exit criteria met | E1, E4, E6, E9 met; E2, E3, E5, E7, E8, E10 not met (Iteration Assessment). Four of the seven plan objectives are not met (1, 3, 4); four of the phase's own objectives are two met, two not |
| Were the Elaboration 2 No-Go's Major findings resolved? | Partly | Four of the six were closed by the lenses that recorded them; two stand open at this milestone (`Implementation Model#F1`, `Use-Case Model#F4`) and three new Minor of this lens are recorded. The direction to fix and close the Major findings has advanced the record and has not finished it |
| Is anything blocking that only the stakeholder can unblock? | No | No Critical finding is open on any artifact. Issue #16 (`severity:blocker`, `priority:critical`) and Issue #21 are the team's own rework — CON-003 keeps the OIDC credentials with the development team, the AD read is read-only (CON-002) |
| Scope | No cut, no deferral | Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; no element outside the declared scope; R008's contingency is an added iteration, not a scope cut, and no token budget is declared so no box exists to cut against |

### Review Coordinator lens
<!-- review: Elaboration I3 -->

#### Open Critical findings — CONFIRMED

None. No finding of severity Critical is open on any artifact of this phase; nothing is confirmed as an open Critical, and nothing escalates to the stakeholder through this lens.

```
[FINDINGS] read=Development Case, Implementation Model, Iteration Assessment, Iteration Plan, Change Request, Risk List, Software Architecture Document, Test Evaluation Summary, Use-Case Model (project-wide read_artifact_findings), unread=none, open Critical=0 [], open Major=2 [Implementation Model#F1, Use-Case Model#F4]
```

#### The consolidated finding ledger — this milestone

Copied from `read_artifact_findings`: 16 open records on 8 artifacts — 0 Critical, 2 Major, 12 Minor, 2 Info. No finding is added, closed or re-worded in this block.

| Artifact | findingKey | Lens | Severity | Criterion |
|---|---|---|---|---|
| Implementation Model | F1 | Reviewer | Major | `exit-criterion-unmet` |
| Use-Case Model | F4 | Reviewer | Major | `trace-gap` |
| Development Case | F3 | Reviewer | Minor | `contained-defect` |
| Risk List | F2 | Reviewer | Minor | `contained-defect` |
| Risk List | F3 | Management Reviewer | Minor | `contained-defect` |
| Iteration Plan | F8 | Reviewer | Minor | `contained-defect` |
| Iteration Plan | F7 | Management Reviewer | Minor | `contained-defect` |
| Software Architecture Document | F7 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F3 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F8 | Reviewer | Minor | `contained-defect` |
| Test Evaluation Summary | F9 | Reviewer | Minor | `contained-defect` |
| Iteration Assessment | F4 | Management Reviewer | Minor | `contained-defect` |
| Implementation Model | F11 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F13 | Code Reviewer | Minor | `contained-defect` |
| Implementation Model | F10 | Code Reviewer | Info | `observation` |
| Implementation Model | F12 | Code Reviewer | Info | `observation` |

```plantuml
@startuml
title Open findings at the LCA milestone - Elaboration iteration 3, by severity and artifact

hide empty members
skinparam classAttributeIconSize 0

package "Major - 2 open" {
  class "Implementation Model#F1\nexit-criterion-unmet\nReviewer" as M1 <<Major>>
  class "Use-Case Model#F4\ntrace-gap\nReviewer" as M2 <<Major>>
}

package "Minor - 12 open" {
  class "Development Case#F3\nReviewer" as N1 <<Minor>>
  class "Risk List#F2 / F3\nReviewer / Management Reviewer" as N2 <<Minor>>
  class "Iteration Plan#F8 / F7\nReviewer / Management Reviewer" as N3 <<Minor>>
  class "Software Architecture Document#F7\nReviewer" as N4 <<Minor>>
  class "Test Evaluation Summary#F3 / F8 / F9\nReviewer" as N5 <<Minor>>
  class "Iteration Assessment#F4\nManagement Reviewer" as N6 <<Minor>>
  class "Implementation Model#F11 / F13\nCode Reviewer" as N7 <<Minor>>
}

package "Info - 2 open" {
  class "Implementation Model#F10 / F12\nCode Reviewer" as I1 <<Info>>
}

package "Critical - 0" {
  class "none" as C0 <<none>> {
    nothing escalates to the stakeholder
  }
}

note bottom
  Copied from read_artifact_findings: 16 records on 8 artifacts.
  No finding is added, closed or re-worded in this block.
end note
@enduml
```

#### What the two Major findings hold

A Major finding holds the milestone while it stands. Both stand at this milestone on the lens that recorded them, and both were checked against what the artifacts and the trace tree show at round 2.

| Finding | Lens | What it holds | Checked at round 2 |
|---|---|---|---|
| Implementation Model#F1 | Reviewer | the Elaboration 3 iteration-close `PR #17` (`iteration/E3` → `main`) is OPEN and CHANGES_REQUESTED by the Architecture Baseline Gate, `iteration/E3` is CI-red at run 52007323998 (135 executed, 10 failed, 0 skipped — `Issue #21`, `Issue #16`), no baseline is tagged, no architecture measure can run | read on the Reviewer lens's Findings and Disposition: the finding holds — no resolution object is recorded and the Iteration Assessment, Risk List and Software Architecture Document each state the same red |
| Use-Case Model#F4 | Reviewer | eight trace links into the Use-Case Model stand «SUSPECT → System Analyst» (ACL-001, ACL-002, ACL-005, INT-001, SEQ-001 → UC-001; ACL-002, INT-001 → UC-004; INT-001 → UC-002, all Realizes) | `get_trace_chain(rootId=UC-001)`: the five links under UC-001 stand «SUSPECT → System Analyst», exactly as the finding records — the finding holds |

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

package "New defects recorded this milestone - 7" {
  class "Major - 1" as NEWM <<Major>> {
    f4ucm = Use-Case Model#F4 trace-gap
  }
  class "Minor - 6, F9 recorded on the upheld concerns" as NEWN <<Minor>> {
    f3dc = Development Case#F3
    f7sad = Software Architecture Document#F7
    f8itp = Iteration Plan#F8
    f8tes = Test Evaluation Summary#F8
    f2rl = Risk List#F2
    f9tes = Test Evaluation Summary#F9 - CR states repeated
           where the tracker holds them cr:complete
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

#### Concerns of the Review Coordinator answered at this milestone

Three concerns were raised on this lens's inspection of the Test Evaluation Summary, all on the IARI-COPY point. All three were upheld, each with **Test Evaluation Summary#F9**, recorded for them, and the point was re-recorded Fail naming that finding.

| # | Artifact | Point | The quote | Answer | Finding |
|---|---|---|---|---|---|
| 1 | Test Evaluation Summary | IARI-COPY | "No measure turns on it; it stays open in the tracker" (§Defects and Incidents, Issue #13 row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |
| 2 | Test Evaluation Summary | IARI-COPY | "labels `change-request, nature:defect, severity:minor, impact:architectural, needs-architect-review`" (§Defects and Incidents, Issue #19 row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |
| 3 | Test Evaluation Summary | IARI-COPY | "labels `change-request, nature:defect, impact:local, severity:minor, priority:high, cr:approved, assigned:integrator, self-audit, process-defect`" (§Defects and Incidents, Issue #11 row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |

#### Actions that follow from this milestone, by owner

Each is the owner's work on the artifact or the record it names. No action cuts or defers declared scope.

| Action | Owner | Finding |
|---|---|---|
| Clear the red on `iteration/E3`: serialize the integration classes against the one PostgreSQL 18 database (Issue #21) and fix the schema apply / `TRUNCATE` path and the store test path (Issue #16) on a `feature/E3-*` branch cut from `iteration/E3`; Code Reviewer approves; merge with an APPROVED review state recorded (Issue #11) | Implementer, Code Reviewer, Integrator | Implementation Model#F1 |
| Resubmit PR #17 on a CI-green `iteration/E3` — correcting the `@endenduml` delimiter (Issue #18) — for the Architecture Baseline Gate; tag the baseline on the green merge commit; emit the terminal decision on PR #9 and PR #1 (Issue #15) | Integrator, Software Architect, Code Reviewer | Implementation Model#F1 |
| Review the eight «SUSPECT» links (ACL-001 → UC-001, ACL-002 → UC-001, ACL-002 → UC-004, ACL-005 → UC-001, INT-001 → UC-001, INT-001 → UC-002, INT-001 → UC-004, SEQ-001 → UC-001) against the UC-001 / UC-002 / UC-004 flows and clear them, or correct the flow where a realization carries a step the flow does not hold | System Analyst | Use-Case Model#F4 |
| Restate both lines that keep R009 open — the Organization assessment "Risk profile" row and the Proof-of-Concept trigger note — against the Risk List, which retired it | Process Engineer | Development Case#F3 |
| Cite the Risk List for R009's status, name Issue #16 and Issue #21 as the live block, and stop resting the untaken measures on the closed `Implementation Model#F2`, `#F3`, `#F4` | Software Architect | Software Architecture Document#F7 |
| Restate the LCA readiness rows: the gate verdict exists and is REQUEST CHANGES on PR #17; the blockers are Issue #16 and Issue #21 on `iteration/E3` CI, with Issue #6 for `main` and Issue #15 for the terminal decisions; Issue #10 is executed with 0 Skipped | Project Manager | Iteration Plan#F8 |
| Cite `main` at run 52011246058 / `9022f6c3` and `iteration/E3` at run 52007323998 / `30386a52` with 10 failed; add Issue #21 to "Defects and Incidents" with its labels and consequence | Test Manager | Test Evaluation Summary#F3, #F8 |
| Restate every row of "Defects and Incidents" from `scm_list_issues(state=open)`: carry only the issues the tracker reports open, reduce Issue #13, #19, #11 and #20 to a one-line closed record each, quote the full label set of every row kept, and add the Issue #21 row | Test Manager | Test Evaluation Summary#F9 |
| Cite the current run and count for R008's cause and attribute the 12-failed figure to Issue #16's record | Project Manager | Risk List#F2 |

**The five architecture measures remain the LCA exit criterion nothing else substitutes for.** No measure is taken (0 of 5, the Test Evaluation Summary records); R003 at P3 × I5 = 15, R005 at 10 and R001, R004, R006 at 9 hold the score they held; R008 is held at P5 × I4 = 20; R009 is retired at the Elaboration 3 close on the CI service that executes its cases. The productive rework landed — PR #14 merged with review 6516640719 APPROVED and `Implementation Model#F8`, `#2` and `#9` closed — and the red of the first run that exercises a store is the integration fixture's own defect (Issue #21, Issue #16).

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Resolutions and actions — Elaboration iteration 3, project management lens

Four findings of this lens were open at the open of this milestone. Each was disposed in the reconciliation state, on the artifact's current content, before any new defect was recorded: four closed as **Resolved**; none deferred, none rejected, none re-recorded.

```plantuml
@startuml
title Finding closure state - Management Reviewer lens, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Prior findings of this lens - 4 disposed" {
  class "Resolved - 4" as RES <<closed>> {
    f2rl = Risk List#F2 Minor - grant paragraph
         restated: R008, R003, R005 highest; R009 Significant
    f6ip = Iteration Plan#F6 Minor - R008 exposure cited
         from the Risk List, not restated
    f2ia = Iteration Assessment#F2 Minor - E8 and V3 restated
         against what the artifacts hold
    f3ia = Iteration Assessment#F3 Major - row 6 reads Met
         on the ledger
  }
  class "Deferred 0 - Rejected 0 - recorded again 0" as OTHER <<none>>
}

package "New defects recorded this milestone - 3" {
  class "Minor - 3, no Major, no Critical" as NEW <<Minor>> {
    f3rl = Risk List#F3 Minor
    f7ip = Iteration Plan#F7 Minor
    f4ia = Iteration Assessment#F4 Minor
  }
}

RES --> NEW : closure precedes recording

note bottom
  Every closure rests on the artifact's own corrected text, read
  before the closure. No finding was deferred and none rejected.
  One Major of this lens closed; none recorded.
end note
@enduml
```

| Artifact | findingKey | Was | Disposition | Basis |
|---|---|---|---|---|
| Risk List | F2 | Minor | Resolved | "The grant this List cites" now names the three Highest-exposure risks as R008 (20), R003 (15) and R005 (10), all avoided, and R009 separately as Significant (P3 × I3 = 9) and retired, below R005 |
| Iteration Plan | F6 | Minor | Resolved | The roadmap gantt note and the Stretch 4 note cite the Risk List for R008's exposure; no occurrence of P4 × I4 = 16 remains in the plan |
| Iteration Assessment | F2 | Minor | Resolved | E8's evidence and V3 separate the corrections that landed and were closed from the findings still standing, each by identifier; the sentence asserting corrections the artifacts did not carry is gone |
| Iteration Assessment | F3 | Major | Resolved | Row 6 of the Elaboration 2 record reads **Met**, on the ledger: `Software Architecture Document#F1` and `Test Evaluation Summary#F1` Resolved by the Reviewer in Elaboration iteration 1; the sentence "closure is the Reviewer lens's act and no resolution is recorded" is deleted and the header states four met (1, 3, 6, 7) |

#### Actions this milestone places on the owners

| Action | Owner | Finding |
|---|---|---|
| Cite `iteration/E3` at run 52007323998, commit 30386a52, 135 executed / 10 failed / 0 skipped in the Scoring record, the R008 register row and the R008 mitigation row; attribute the 12-failed figure to Issue #16's record; start R008's "Iterations open" at Elaboration 1 | Project Manager | Risk List#F3 |
| Restate the LCA readiness rows: the Architecture Baseline Gate verdict exists and is REQUEST CHANGES on PR #17; the blockers are Issue #16 and Issue #21 on `iteration/E3` CI, with Issue #6 for `main` and Issue #15 for the terminal decisions on PR #9 and PR #1; Issue #10 is executed with 0 Skipped | Project Manager | Iteration Plan#F7 |
| Restate the gate state in the E7 row and the O1 note, and the CI run and count in the E4 row, the "Address High-Risk Elements" objective, V1's root cause and both diagram notes — with no verdict moved | Project Manager | Iteration Assessment#F4 |
| Repair the integration fixture on `iteration/E3`: serialize the integration classes against the one PostgreSQL 18 database (Issue #21) and fix the schema apply / `TRUNCATE` path (Issue #16); Code Reviewer approves; Integrator merges with an APPROVED review state recorded (Issue #11) | Implementer, Code Reviewer, Integrator | Implementation Model#F1 (Reviewer lens, Major) |
| Resubmit PR #17 on a CI-green `iteration/E3` for the Architecture Baseline Gate; tag the baseline on the green merge commit; emit the terminal decision on PR #9 and PR #1 (Issue #15) | Integrator, Software Architect, Code Reviewer | Implementation Model#F1 |
| Review the eight «SUSPECT» links (ACL-001, ACL-002, ACL-005, INT-001, SEQ-001 → UC-001; ACL-002, INT-001 → UC-004; INT-001 → UC-002) against the UC-001 / UC-002 / UC-004 flows and clear them, or correct the flow where a realization carries a step the flow does not hold | System Analyst | Use-Case Model#F4 (Reviewer lens, Major) |
| Then take the five architecture measures in the confrontation order R003 → R006, R001 → R004 → R005, each with its result recorded against its Test Case, and tag the baseline | Tester, Software Architect, Integrator | E5, E7 |

No action cuts or defers declared scope. No token budget is declared, so no box exists to cut against.

#### What the milestone turns on

The LCA sanction rests on two exit criteria of the phase, and neither is met on the record:

1. **The architecture baseline is not certified.** The Architecture Baseline Gate on PR #17 returned REQUEST CHANGES; `iteration/E3` is CI-red at run 52007323998 (135 executed, 10 failed, 0 skipped — Issue #21, Issue #16); no baseline is tagged. The productive rework did land — PR #14 merged with review 6516640719 APPROVED, closing `Implementation Model#F8`, `#F2` and `#9` — so the iteration advanced and did not close.
2. **No high-magnitude risk is retired on a measure.** 0 of 5 architecture measures taken; R009 is retired on the cause the CI service removed; R008 is held at P5 × I4 = 20 with its trigger fired a third time; R003 15, R005 10, R001, R004 and R006 9 unchanged.

Neither is a stakeholder gate: CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only (CON-002), so the remedy is the team's own rework. No Critical finding is open on any artifact, so nothing escalates to the stakeholder.

The Elaboration 2 direction — fix and close the Major findings — was advanced this iteration: four of the six Major findings the stakeholder was shown were closed by the lenses that recorded them, and one Major of this lens is closed here. Two Major findings stand: `Implementation Model#F1` (the iteration not delivered) and `Use-Case Model#F4` (eight trace links unreviewed).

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
<!-- review: Elaboration I3 -->

#### Disposition — LCA milestone, Elaboration iteration 3, technical lens

**Overall disposition: Rejected for the milestone — two Major findings of this lens stand open (Use-Case Model#F4, Implementation Model#F1) and seven Minor; 0 Critical.**

```plantuml
@startuml
title Technical lens disposition - LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Per-artifact verdict - technical lens" {
  class "Approved - no finding" as P1 <<Approved>> {
    Vision - 12 of 12 Pass
    Supplementary Specification - 10 of 10 Pass
    Design Model - 19 Pass, 2 NotApplicable
    Test Case - 14 of 14 Pass
    Change Request - 11 Pass, 1 NotApplicable
  }
  class "Approved with Minor findings" as P2 <<Approved>> {
    Development Case - #F3
    Risk List - #F2
    Iteration Plan - #F8
    Software Architecture Document - #F7
    Test Evaluation Summary - #F3, #F8, #F9
  }
  class "Not approved on this lens - Major open" as P3 <<Rejected>> {
    Use-Case Model - #F4 trace-gap, 8 SUSPECT links
    Implementation Model - #F1 exit-criterion-unmet,
    iteration not delivered
  }
}

class "Overall technical disposition: REJECTED for the milestone\n2 Major, 7 Minor open of this lens, 0 Critical" as OVER <<verdict>> {
  critical = 0 - nothing escalates to the stakeholder
  major = Use-Case Model#F4, Implementation Model#F1
  minor = 7 - they hold no milestone
  escalation = none
}

P1 --> OVER : five artifacts clean
P2 --> OVER : Minor only, approved by default
P3 --> OVER : the Major findings hold the milestone

note bottom of OVER
  The architecture is baselined on the documents and the productive
  rework is on the iteration integration line (PR #14, APPROVED).
  It is not certified: PR #17 is CHANGES_REQUESTED and iteration/E3
  is CI-red. 0 of 5 architecture measures taken.
  The milestone sanction is not this lens's to give; no Critical
  finding is open, so nothing is put to the stakeholder by it.
end note
@enduml
```

| Artifact | Technical-lens verdict | Evidence |
|---|---|---|
| Vision | Approved | 12 of 12 points Pass; no finding |
| Supplementary Specification | Approved | 10 of 10 points Pass; NFR-001 – NFR-004 and CON-001 – CON-016 carried, verifiable, none inventing a figure |
| Use-Case Model | Rejected — Major open | Use-Case Model#F4: eight trace links stand «SUSPECT → System Analyst». 19 Pass, 9 NotApplicable |
| Design Model | Approved | 19 Pass, 2 NotApplicable (the capsule points); 19 analysis classes, 39 design classes, 10 interface contracts, 4 stored records, 8 sequence diagrams; all Elaboration 2 findings Resolved |
| Test Case | Approved | 14 of 14 points Pass; no finding |
| Change Request | Approved | 11 Pass, 1 NotApplicable; the ledger now matches the tracker exactly |
| Software Architecture Document | Approved with Minor | Software Architecture Document#F7. Fifteen of sixteen points Pass; the decomposition, interfaces, ADRs and store-held invariants hold |
| Test Evaluation Summary | Approved with Minor | Test Evaluation Summary#F3 (recorded again), #F8, #F9. The mission verdict holds: 0 of 5 measures taken. The IARI-COPY point is Fail on #F9, recorded on the three concerns of the Review Coordinator this lens upheld |
| Risk List | Approved with Minor | Risk List#F2. Scores, strategies, owners and the retirement record hold |
| Iteration Plan | Approved with Minor | Iteration Plan#F8. The roadmap, objectives, exit criteria and spend policy hold |
| Development Case | Approved with Minor | Development Case#F3. Deltas only, triggers audited, ownership untouched |
| Implementation Model | Rejected — Major open | Implementation Model#F1: PR #17 CHANGES_REQUESTED, `iteration/E3` CI-red (Issue #16, Issue #21), no baseline tagged, no measure runnable |

**What the LCA question answers on this lens.** The architecture is baselined on the documents — nine elements behind ten interfaces, six ADRs, four threads of control, the design that fixes the press key, the audited write and the export contract. It is not proven and not certified: the productive rework is on the iteration integration line (PR #14 merged with review 6516640719 APPROVED) and the first CI run that exercises a store against PostgreSQL 18 fails in its own integration fixture — 10 of 135 cases on `iteration/E3` at run 52007323998 (Issue #21, Issue #16) — so all five architecture measures are recorded not taken and no baseline is tagged. One thing decides the milestone on this lens: `Implementation Model#F1`. The two Major findings stand open; the seven Minor findings hold no milestone and their owners fix them in their next turn.

**No question is put to the stakeholder by this lens.** No Critical finding is open on any artifact, so nothing escalates; every finding of this lens is answerable by an agent role of the project — the System Analyst for Use-Case Model#F4, the Test Manager for Test Evaluation Summary#F9, and the team's own rework for Implementation Model#F1 (CON-003 keeps the OIDC client credentials with the development team and the AD read is read-only, CON-002). The Management Reviewer's sanction question is not this lens's to put; the two Major findings open prevent it being put at this milestone.

**Pull requests.** No pull request was created, reviewed or merged by this lens at this milestone, and no review decision was posted. PR #14 (`feature/E3-R003-clocking-press` → `iteration/E3`) is merged with review state APPROVED (Code Reviewer, review 6516640719). PR #17 (`iteration/E3` → `main`) is OPEN and CHANGES_REQUESTED by the Software Architect's Architecture Baseline Gate — the verdict carried in `Implementation Model#F1`. PR #9 and PR #1 stand open with no terminal review decision (Issue #15). No pull request in this repository bypasses the iteration integration line: PR #14 merged onto `iteration/E3`, and PR #17 targets `main` from it as the iteration-close pull request the Branching Strategy prescribes.

**Scope.** No declared scope is cut or deferred. Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; every element traces to the declared scope and no marker is open.

### Business Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Disposition — Elaboration iteration 3, business modeling lens

**Verdict: [BR-OK-INACTIVE] — Discipline NOT APPLICABLE per DC §4.**

DC §4 records `isBusinessProcessLed = false`, classified by the Process Engineer: the declared scope carries eleven functional requirements realising three discrete employee self-service areas (clocking with HR correction and monthly CSV export, HR news consumed read-only, employee directory read from Active Directory); no end-to-end business process is modelled, automated or optimised. The Development Case sustains it — Business Modeling INACTIVE, the Business Process Analyst takes no stage in any phase, the Business Reviewer lens keeps its place in the milestone review sequence and inspects what the milestone puts before it.

This milestone puts **0 artifacts and 0 findings** before this lens. No business modeling artifact is registered; no finding of the BusinessReviewer lens stands open on any artifact.

```plantuml
@startuml
title Business modeling lens at the LCA milestone - Elaboration iteration 3: recorded tailoring and business-model coverage map

hide empty members
skinparam classAttributeIconSize 0

package "Recorded tailoring - DC section 4, sustained at this iteration" {
  class "business-process-led = false" as CLS <<recorded>> {
    classifiedBy = ProcessEngineer
    rationale = three discrete self-service areas
    effect = Business Modeling INACTIVE in every phase
  }
  class "Development Case - Disciplines and Intensity" as DC <<recorded>> {
    Business Modeling = INACTIVE
    BusinessProcessAnalyst = takes no stage
    BusinessReviewer = keeps its milestone place
  }
}

package "Business model coverage expected at LCA - 0 owed, 0 present" {
  class "Business actors, workers, entities" as C1 <<NotApplicable>> {
    expected = 0
    present = 0
  }
  class "BUC model and its use-case diagram" as C2 <<NotApplicable>> {
    expected = 0
    present = 0
  }
  class "BUC realizations - sequence, activity" as C3 <<NotApplicable>> {
    expected = 0
    coverage = 0 of 0 significant BUCs
  }
  class "Business rules with ID, source, attachment" as C4 <<NotApplicable>> {
    expected = 0
    home = CON-001 to CON-016, Supplementary Specification
  }
  class "Derivation bridge - worker to system actor" as C5 <<NotApplicable>> {
    expected = 0
    derivation = FR-001 to FR-011 through UC-001 to UC-011
  }
}

package "What this milestone puts before this lens" {
  class "Artifacts assigned for inspection" as A <<count>> {
    assigned = 0
    stillWithoutInspection = 0
    alreadyInspected = 0
  }
  class "Open findings of the BusinessReviewer lens" as F <<count>> {
    open = 0
    toClose = 0
    toReRecord = 0
  }
  class "Use-Case Model - Elaboration" as UCM <<present>> {
    businessSections = 0
    useCases = UC-001 to UC-011, system level
  }
}

CLS --> DC : sustained, not silently changed
DC --> A : assigns nothing to this lens
A --> C1 : nothing owed, nothing inspected
F --> A : nothing to close, nothing to re-record
C1 ..> C5 : all NotApplicable
UCM --> C2 : verified - no business use case stereotype

note bottom of A
  Verdict: BR-OK-INACTIVE - discipline NOT APPLICABLE per DC section 4.
  No finding recorded. Nothing escalates to the stakeholder.
  Nothing in this block marks a milestone, iteration or phase as achieved.
end note
@enduml
```

| Question the business modeling lens asks at this LCA | Answer | Where checked |
|---|---|---|
| Does the recorded classification still hold at Elaboration iteration 3? | Yes — `isBusinessProcessLed = false`, `classifiedAtUtc` 2026-12-25; the tailoring was not silently changed and no business section appeared in the Use-Case Model | `get_dc_classification`; Development Case §Disciplines and Intensity |
| Is a business model due at this milestone? | No — Business Modeling is INACTIVE at every intensity of the canonical matrix; no business modeling artifact is registered against this project | `list_artifacts` — 13 artifacts, none business modeling |
| Is there a BUC to test for the three-part completeness rule, a realization to count for coverage, or a derivation bridge to assess? | No — the Use-Case Model carries UC-001 – UC-011 as system use cases with system actors (Employee, HR staff, Active Directory, Keycloak); no business actor, worker, entity or BUC exists. The derivation bridge runs FR-001 – FR-011 → UC-001 – UC-011 and the milestone facts report no declared requirement left untraced | Use-Case Model §Use-Case Diagram, §Actors, §Use-Case Survey, §Traceability; Work Order Milestone Facts |
| Is a business rules document to audit for ID, source, attachment and testable condition? | No — the declared business constraints CON-001 – CON-016 sit in the Supplementary Specification under the Requirements discipline; a business model that would carry its own rule set does not exist because the discipline is inactive | Use-Case Model; declared scope |
| Is a Glossary owed? | No — its §5.2 trigger is NOT FIRED; no specialist, regulated or legal vocabulary requiring stakeholder-validated definitions | Development Case §Optional Artifact Triggers |
| Is the Business-to-System Derivation Readiness Gate this lens's to issue? | No — with no business model the gate is vacuous; derivation runs from the declared requirements through UC-001 – UC-011 and is the Requirements lens's to gate | Use-Case Model §Traceability |
| Are any findings of this lens open to close or re-record? | No — the finding ledger holds 17 open records, none emitted by the BusinessReviewer lens | `read_artifact_findings` |

**Conclusion.** Business Modeling is correctly INACTIVE for this engagement: the absence of a business model is the recorded classification, not a defect. No findings, no recommendations, no action carried into Construction. Business Modeling is out of scope for the LCA milestone and the Construction discipline may treat this lens as satisfied at zero surface.

The two Major findings that hold this milestone — Use-Case Model#F4 and Implementation Model#F1 — belong to the Reviewer lens and are no business modeling defect: neither concerns a business use case, a business rule attachment, or the derivation bridge from a business model.

### Management Reviewer lens
<!-- review: Elaboration I3 -->

<!-- review: Elaboration I3 -->

#### Disposition — Management Reviewer lens

**Verdict: NO-GO. The Lifecycle Architecture milestone is not sanctioned at Elaboration iteration 3. Elaboration needs a fourth iteration.**

This verdict is on the milestone, not on the lens. The three management artifacts this lens inspected carry three Minor findings of its own and no Major; what holds the LCA is the exit criterion the phase turns on and the two Major findings that stand across the lenses: the architecture baseline is not certified and no high-magnitude risk is retired on a recorded measure.

No sanction question is put to the stakeholder this round: the review stands mid-moderation and two Major findings stand open.

#### Project health — four axes

```plantuml
@startuml
title Project health scorecard - four axes, Management Reviewer lens, LCA milestone, Elaboration iteration 3

hide empty members
skinparam classAttributeIconSize 0

package "Scope - GREEN" {
  class "Scope" as SCOPE <<axis>> {
    status = Green
    evidence = 11 declared FR realised 1:1 by UC-001 to UC-011
    evidence = 16 CON, 4 NFR, 3 BG carried
    evidence = no undeclared element; no scope cut or deferred
    finding = none
  }
}

package "Schedule - RED" {
  class "Schedule" as SCHED <<axis>> {
    status = Red
    evidence = R008 held at P5 x I4 = 20; the phase needs a
               fourth Elaboration iteration it did not plan
    evidence = 0 of 5 architecture measures taken
    evidence = no baseline gate pass; no baseline tag
    finding = none of this lens; R008 in the Risk List
  }
}

package "Cost - AMBER" {
  class "Cost" as COST <<axis>> {
    status = Amber
    evidence = no token budget declared - no box, no cut
    evidence = Elaboration 3 measured 53,209,309 tokens,
               3:02:25 agent time
    evidence = Elaboration has not closed: no phase actual
    finding = none of this lens
  }
}

package "Quality - RED" {
  class "Quality" as QUAL <<axis>> {
    status = Red
    evidence = 0 of 5 architecture measures taken
    evidence = PR #17 CHANGES_REQUESTED; iteration/E3 CI-red
    evidence = 2 Major findings open across lenses
    finding = Implementation Model#F1 and Use-Case Model#F4
  }
}

package "What the four axes force" {
  class "Recommendation" as RECO <<verdict>> {
    verdict = NO-GO - the LCA is not sanctioned at Elaboration 3
    path = Elaboration needs a fourth iteration
    remedy = repair the integration fixture (Issue #21, #16),
             then the five measures and the baseline tag
    sanction = not asked this round; 0 Critical open
  }
}

SCOPE --> RECO : one of four green - not a green project
SCHED --> RECO : red
COST --> RECO : amber
QUAL --> RECO : red

note bottom
  Green on one axis, amber on one, red on two. The two red axes are
  the LCA's own exit criteria: the architecture is baselined on the
  documents and is neither certified nor proven.
end note
@enduml
```

| Axis | Verdict | Evidence |
|---|---|---|
| Scope | Green | Eleven declared FRs realised 1:1 by UC-001 – UC-011; sixteen constraints, four NFR thresholds and three business goals carried; no element outside the declared scope; no declared scope cut or deferred |
| Schedule | Red | R008 held at P5 × I4 = 20 and the phase needs a fourth Elaboration iteration it did not plan; 0 of 5 architecture measures taken; 4 of 10 exit criteria met (E1, E4, E6, E9); no baseline tagged |
| Cost | Amber | No token budget declared — no box, no cut. Elaboration 3 measured 53,209,309 tokens and 3:02:25 of agent time (Elaboration 2: 52,106,813 and 1:50:08; Elaboration 1: 64,100,372 and 3:22:40). Elaboration has not closed, so no phase actual is quoted and no per-iteration velocity derived. The clock rose and the milestone still did not move |
| Quality | Red | 0 of 5 architecture measures taken; PR #17 CHANGES_REQUESTED by the Architecture Baseline Gate and `iteration/E3` CI-red at run 52007323998 (10 of 135 failed — Issue #21, Issue #16); two Major findings open across the lenses (`Implementation Model#F1`, `Use-Case Model#F4`); 3 Minor of this lens |

| Question the sanction turns on | Answer of this lens |
|---|---|
| Is the architecture baselined, certified and stable? | Baselined on the documents and **not certified**: the Architecture Baseline Gate on PR #17 returned REQUEST CHANGES, `iteration/E3` is CI-red on the store mechanisms, no baseline is tagged. `Implementation Model#F1` (Major, Reviewer lens) states it on the iteration |
| Are the high-magnitude risks retired? | No. One risk retired on a removed cause (R009, the CI service); 0 of 5 architecture measures taken; R008 held at P5 × I4 = 20, R003 15, R005 10, R001/R004/R006 9 unchanged. No High or Significant risk has a decreasing trend line on a recorded measure |
| Did the iteration meet its own plan? | 4 of 10 exit criteria met and 6 not met; four of the seven plan objectives are not met (1, 3, 4) |
| Is there anything only the stakeholder can unblock? | No. 0 Critical findings open; Issue #16 (`severity:blocker`, `priority:critical`) and Issue #21 are the team's own rework (CON-003, CON-002) |
| Was any declared scope cut or deferred? | No. R008's contingency is an added Elaboration iteration, not a scope cut, and no token budget is declared so no box exists to cut against |
| Were the Elaboration 2 No-Go's Major findings closed? | Partly. Four of six were closed by the lenses that recorded them; two stand (`Implementation Model#F1`, `Use-Case Model#F4`) and three new Minor of this lens are recorded |

**What the stakeholder decided at Elaboration 2, and what carries into this round.** The stakeholder accepted the restated Elaboration plan of record — Elaboration 3 as the iteration R008's avoidance adds to the phase, scope unchanged — and refused the LCA sanction on the verdict and the six open Major findings put before them, with the direction to fix and close the Major findings. That direction has been advanced: four of the six Major findings are closed and the productive rework is on the integration line (PR #14, APPROVED, review 6516640719). The sanction question is put again only once the moderation of this review is satisfactory and no Major finding stands; it is not put this round.

**What closes the verdict.** Elaboration opens a fourth iteration with the integration fixture repair — the integration classes serialized against the one PostgreSQL 18 database (Issue #21) and the schema apply / `TRUNCATE` path (Issue #16) — then the resubmission of PR #17 for the Architecture Baseline Gate and the baseline tag, then the five measures in the confrontation order R003 → R006, R001 → R004 → R005, each with its result recorded against its Test Case. The LCA is sanctioned when both exit criteria hold on the record: the baseline certified, and the high-magnitude risks with a decreasing trend line on a recorded measure.

**The three findings of this lens** (`Risk List#F3`, `Iteration Plan#F7`, `Iteration Assessment#F4`, all Minor) are the Project Manager's in its next turn. They are one root: an artifact restates a state another owner holds — the Architecture Baseline Gate's verdict in two artifacts, the build failure count in two others, and one risk's own first-iteration column against the List's own treatment diagram.

### Review Coordinator lens
<!-- review: Elaboration I3 -->

#### Moderation — LCA milestone review

**Moderation round 2 of at most 3: CLOSED — satisfactory. Concerns raised this round: 0. Milestone: NOT ACHIEVED.**

```plantuml
@startuml
title Moderation round 2 of at most 3 - LCA milestone review, Elaboration iteration 3

start
:read_artifact_inspections - 11 Reviewer inspections, 3 Management Reviewer
inspections, Business Reviewer nothing to inspect;
:read_artifact_findings - 16 records open: 0 Critical, 2 Major, 12 Minor, 2 Info;
:read the artifacts each executed lens inspected against the verdicts recorded;
if (does an artifact's own text defeat a Pass verdict or an open finding?) then (yes)
  :raise_inspection_concern;
else (no)
  :no concern raised in this round;
endif
:round 1 concerns - 3, all upheld, each with Test Evaluation Summary#F9;
:record the block: concerns, answers, open Critical CONFIRMED (none);
:record_milestone_auto_iterate(requiresIteration: false);
stop
@enduml
```

#### Lens participation and inspection coverage — as the Work Order states them

| Lens | Participation | Coverage |
|---|---|---|
| Technical / Reviewer | EXECUTED | 11 of 11 artifacts inspected, every point answered; 3 concerns raised on its inspection — 3 upheld, 0 dismissed, 0 without an answer |
| Business / BusinessReviewer | INACTIVE — did not evaluate this review | Nothing to inspect; Business Modeling INACTIVE (`business-process-led = false`, Development Case) |
| Management / ManagementReviewer | EXECUTED | 3 of 3 artifacts inspected, every point answered; no concern raised on its inspection |

#### Concerns raised in this review, and the answers given to them

Round 2 raised none: every verdict of every executed lens was read against the artifact it was recorded on, and every open finding its lens recorded was checked against what the artifact and what it cites show. The three concerns of round 1 were answered by the lens that inspected — each upheld, each naming the finding recorded for it.

| # | Round | Lens | Artifact | Point | The quote the concern rests on | Answer | Finding |
|---|---|---|---|---|---|---|---|
| 1 | 1 | Reviewer | Test Evaluation Summary | IARI-COPY | "No measure turns on it; it stays open in the tracker" (§Defects and Incidents, `Issue #13` row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |
| 2 | 1 | Reviewer | Test Evaluation Summary | IARI-COPY | "labels `change-request, nature:defect, severity:minor, impact:architectural, needs-architect-review`" (§Defects and Incidents, `Issue #19` row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |
| 3 | 1 | Reviewer | Test Evaluation Summary | IARI-COPY | "labels `change-request, nature:defect, impact:local, severity:minor, priority:high, cr:approved, assigned:integrator, self-audit, process-defect`" (§Defects and Incidents, `Issue #11` row) | Upheld — point re-recorded Fail | Test Evaluation Summary#F9 |

Three raised, three upheld, none dismissed, none left without an answer. No concern of earlier rounds remains dismissed-while-standing.

#### What round 2 verified, and against what

| Question the moderation asks | Input | Outcome |
|---|---|---|
| Does the artifact's own text defeat a Pass verdict? | Reviewer's verdicts on the Test Evaluation Summary read against the artifact (IARI-COPY → Fail on `Test Evaluation Summary#F9`, IARI-SCM → Fail on `#F3`, TES-DEFECTS → Fail on `#F8`; TES-EVIDENCE Pass) | No concern — the three Fail verdicts are borne out by the artifact's own text: `Issue #13` shown `cr:logged` and "it stays open in the tracker", `Issue #19` shown `needs-architect-review`, `Issue #21` absent from the defect table, run 52006393640 cited in the infrastructure diagram, "Regression scope" and the CI row |
| Does the artifact contradict an artifact that declares an element it cites? | Reviewer's and Management Reviewer's open findings read against the artifacts they name — Risk List §Risk Register, Development Case §Tailoring Overview, Software Architecture Document §Quality, Iteration Plan §Evaluation Criteria, Iteration Assessment | No concern — every one holds on the artifact's current text: the R008 `Iterations open` column begins at Inception 1, the Development Case "Risk profile" row still says R009 is answered "by the Integrator's stage that provisions the service", the SAD §Quality still grounds the untaken measures on `Implementation Model#F3` and `#F4`, the Iteration Plan readiness rows still say "no Architecture Baseline Gate verdict exists" and name `Issue #13` and `Issue #10`, the Iteration Assessment E7 row reads "No Architecture Baseline Gate verdict exists" |
| Does a repeated value differ from the one its owner gives? | The values the artifacts repeat — the CI run and failure count, the gate verdict — against the Change Request ledger (`§Decisions and Status`) and the tracker record the lenses cite | No concern — the divergences are already the open Minor findings this review leaves (`Risk List#F2`, `Risk List#F3`, `Iteration Plan#F8`, `Iteration Plan#F7`, `Iteration Assessment#F4`, `Test Evaluation Summary#F3`, `Software Architecture Document#F7`, `Development Case#F3`) |
| Does an open finding hold against what the artifact and what it cites show? | `get_trace_chain(rootId=UC-001, maxDepth=3)` against `Use-Case Model#F4`; `read_artifact(Change Request, section="Decisions and Status")` against the ledger | Both hold — ACL-001, ACL-002, ACL-005, INT-001 and SEQ-001 stand «SUSPECT → System Analyst» under UC-001 exactly as `Use-Case Model#F4` records; the ledger's eight open rows carry one executor each |

A verdict nothing defeats is not questioned. This round leaves the review satisfactory on moderation; what stands in front of the milestone is the two Major findings the lenses recorded, not the moderation.

#### Every open Critical finding — CONFIRMED

None. `read_artifact_findings` returns no record of severity Critical for this phase, so no Critical finding is confirmed and nothing escalates to the stakeholder through this lens. **No question is put to the stakeholder by this lens**: the review is satisfactory and no Critical is open, and the sanction is the Management Reviewer's to ask — the two Major findings open (`Implementation Model#F1`, `Use-Case Model#F4`) prevent that question being put at this milestone.

#### Review effectiveness — this review event

| Measure | This review (LCA, Elaboration iteration 3) |
|---|---|
| Review coverage — Reviewer lens | 11 of 11 assigned artifacts, every point of each list answered |
| Review coverage — Management Reviewer lens | 3 of 3 assigned artifacts, every point answered |
| Review coverage — Business Reviewer lens | Nothing to inspect — Business Modeling INACTIVE |
| Findings open at this milestone | 16 records on 8 artifacts — 0 Critical, 2 Major, 12 Minor, 2 Info |
| Concerns raised by this moderation | 3 — all `CopiesMatchTheirOwner`, all on Test Evaluation Summary; 3 upheld, 0 dismissed, 0 without an answer |
| Rework effort measured | Not measurable at this round: no corrective work is recorded against a finding, and this project measures effort in tokens and elapsed time only |

Defect removal efficiency is not reportable: no test has executed — the Test Evaluation Summary records 0 of 5 architecture measures taken — so the denominator does not exist. Defect density per KLOC is not reportable: no source line count is recorded in any artifact read this round. No prior review event's figure is quoted as a trend.

#### Escalation state

| Escalation item | This round |
|---|---|
| Open Critical findings escalated to the stakeholder | 0 — no Critical finding exists in this phase |
| Findings overdue against a deadline | 0 — no finding carries a deadline; this round sets none |
| Non-compliance with review procedure | None — Reviewer 11 of 11, Management Reviewer 3 of 3, every point answered; a lens that did not execute is recorded INACTIVE, never as a verdict |
| Concerns still unanswered after the second call | 0 — all three concerns of this review are answered |

**Nothing in this record marks the milestone, the iteration or the phase as achieved.** The Lifecycle Architecture milestone is not achieved at Elaboration iteration 3.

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
