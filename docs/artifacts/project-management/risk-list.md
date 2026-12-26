## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Risk Classification
Every risk in this List is scored on the IARI risk scale — the baseline the Development Case inherits unchanged. This List defines no scale of its own: probability 1–5 and impact 1–5 are the scale's values, and the magnitude is the band the product of the two falls in — never a band chosen.

```plantuml
@startuml
title Risk List - classification structure: probability x impact = magnitude

hide empty members

package "Scale - the IARI risk scale, cited directly from the IARI baseline" {
  class "Low\nexposure 1-2" as LOW <<magnitude>>
  class "Minor\nexposure 3-4" as MINOR <<magnitude>>
  class "Moderate\nexposure 5-8" as MOD <<magnitude>>
  class "Significant\nexposure 9-12" as SIG <<magnitude>>
  class "High\nexposure 15-25" as HIGH <<magnitude>>
}

package "Registered risks - ordered by exposure, highest first" {
  class "R008\nLCA needs an iteration the phase did not plan\nP5 x I4 = 20" as R008 <<risk>>
  class "R003\nretried press recorded twice\nP3 x I5 = 15" as R003 <<risk>>
  class "R005\naudit row absent on a write\nP2 x I5 = 10" as R005 <<risk>>
  class "R001\nAD attribute completeness\nP3 x I3 = 9" as R001 <<risk>>
  class "R004\nCSV export contract defect\nP3 x I3 = 9" as R004 <<risk>>
  class "R006\nlive LDAP read over 3 s\nP3 x I3 = 9" as R006 <<risk>>
  class "R009\nstore measures cannot execute in CI\nP3 x I3 = 9" as R009 <<risk>>
  class "R007\nhuman gate past 14-day ceiling\nP2 x I4 = 8" as R007 <<risk>>
  class "R002\nclocking adoption\nP3 x I2 = 6" as R002 <<risk>>
}

R008 --> HIGH : High
R003 --> HIGH : High
R005 --> SIG : Significant
R001 --> SIG : Significant
R004 --> SIG : Significant
R006 --> SIG : Significant
R009 --> SIG : Significant
R007 --> MOD : Moderate
R002 --> MOD : Moderate

note bottom of HIGH
  R008 (P5 x I4 = 20) re-scored at the Elaboration 2 close: its
  trigger fired a second time - an Elaboration iteration closed with
  the architecture measures still not taken. AVOID by the residual
  rework of PR #1 (Issue #6) and the PostgreSQL 18 service in the CI
  test job (Issue #10), then the five measures. No grant asked:
  the cause is the team's own change requests.
  R003 (P3 x I5 = 15): a second row for a retried press makes
  CON-006 and CON-010 impossible to meet as declared - Impact 5.
  AVOID by the press key (CLS-022) and the store unique index;
  Implementation Model#F8 records the key is not carried by any
  screen. No grant asked. Confronted first by stage order.
end note

note bottom of SIG
  A Significant or High risk is ACCEPTED only on the stakeholder's grant.
  R001 - accept, granted in advance by STK-003 under the Riskpolicy.
  R004, R005, R006 - avoid: an Elaboration stage removes the cause,
  so no grant is asked for.
  R009 (P3 x I3 = 9) raised at the Elaboration 2 close - avoid: the
  Integrator's Architecture Build stage provisions the PostgreSQL 18
  service and exports CUBA_PORTAL_TEST_POSTGRES (Issue #10), which
  removes the cause. No grant asked.
end note

note bottom of MOD
  Moderate acceptance is the Project Manager's: mitigation and
  contingency are defined without a grant.
  R002 and R007 - accept, mitigation and contingency in
  Risk Mitigation and Contingency.
end note

class "Retired - not applicable" as NA <<disposition>>
note bottom of NA
  Any risk whose mechanism needs a development organization - staffing,
  skill shortfall, morale, friction between people: IARI executes with
  LLM agents and the stakeholder is the only human. Retired, not classified.
  Not registered, per the Riskpolicy: availability, configuration and
  ownership of Keycloak and Active Directory, and the human validation
  of them - the remedy is another iteration.
end note
@enduml
```

### Probability scale

| Probability | Level | Means |
|---|---|---|
| 1 | Very low | 10 % or less |
| 2 | Low | 11 % to 30 % |
| 3 | Medium | 31 % to 50 % |
| 4 | High | 51 % to 70 % |
| 5 | Very high | More than 70 % |

### Impact scale

| Impact | Level | Means |
|---|---|---|
| 1 | Very low | No deviation from the plan worth recording |
| 2 | Low | Extra work inside the current iteration; its objectives are still met |
| 3 | Medium | An iteration objective slips to a later iteration the phase already plans |
| 4 | High | The milestone slips — the phase needs an iteration it did not plan |
| 5 | Very high | Success is endangered — a declared requirement or constraint can no longer be met as declared |

### Magnitude band

| Magnitude | Exposure (P × I) | Acceptance is the stakeholder's grant |
|---|---|---|
| High | 15–25 | yes |
| Significant | 9–12 | yes |
| Moderate | 5–8 | no |
| Minor | 3–4 | no |
| Low | 1–2 | no |

### Scoring record

Decision enabled by this record: what each risk's strategy is, and whether its treatment needs the stakeholder's grant before it can be carried. This list is ordered by **exposure, highest first** — the scoring order. It is not the order in which the risks are confronted: the confrontation order is the architectural stage sequence and lives in Risk Mitigation and Contingency, where it is named as such.

| Risk | Probability | Impact | Exposure | Magnitude | Strategy | Grant required | Grant held |
|---|---|---|---|---|---|---|---|
| R008 | 5 Very high | 4 High | 20 | High | Avoid | no | — |
| R003 | 3 Medium | 5 Very high | 15 | High | Avoid | no | — |
| R005 | 2 Low | 5 Very high | 10 | Significant | Avoid | no | — |
| R001 | 3 Medium | 3 Medium | 9 | Significant | Accept | yes | Riskpolicy grant, STK-003 (cited in Risk Mitigation and Contingency) |
| R004 | 3 Medium | 3 Medium | 9 | Significant | Avoid | no | — |
| R006 | 3 Medium | 3 Medium | 9 | Significant | Avoid | no | — |
| R009 | 3 Medium | 3 Medium | 9 | Significant | Avoid | no | — |
| R007 | 2 Low | 4 High | 8 | Moderate | Accept | no | — |
| R002 | 3 Medium | 2 Low | 6 | Moderate | Accept | no | Riskpolicy grant, STK-003 |

**R008 is re-scored upward at the Elaboration 2 close and remains the highest exposure in the List.** Its trigger — an Elaboration iteration closes with the architecture measures still not taken — fired a second time. Elaboration 2 carried the rework as its first work and the rework did not land: `PR #1` stands CHANGES_REQUESTED (review 6514958609) on `Implementation Model#F8` and `#F2`, `Issue #6` is open, the PostgreSQL integration cases report Skipped in CI (`Issue #10`, `Implementation Model#F10`), and every one of the five architecture measures is again recorded not taken. The phase therefore needs the third Elaboration iteration the roadmap holds and may need one it did not plan — Probability 5 (more than 70 %). Impact stays 4: the phase still requires an iteration. It is **avoided, not accepted**, so no grant is asked: the cause is the team's own change requests and the remedy is their residual rework plus the measure.

**R003 is first in the confrontation order and keeps its score.** A retried press that records a second row leaves CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared — Impact 5. The measure was not taken in Elaboration 2, and `Implementation Model#F8` records that the press key is minted per request and carried by no screen, so the mechanism is not yet on the product path. A risk is re-scored on its measure and on nothing else: the score it held stands until the measure runs. It is avoided by the design decision and the store constraint the Design Model fixes, so no grant is asked for.

**R009 is raised at this close.** The CI test job provisions no PostgreSQL 18 service and sets no `CUBA_PORTAL_TEST_POSTGRES`, so the seven integration cases report Skipped on every run (`Issue #10`, `Implementation Model#F10`). R003, R005 and R004 are measured by those cases: a case that reports Skipped is a measure not taken, and the phase could close with the three store-held invariants unconfirmed by CI. It is avoided by the Integrator's stage that provisions the service — the stage removes the cause — so no grant is asked.

**No further score moves and no risk is retired.** Elaboration 2 recorded no measure, so R003, R005, R004, R006 and R001 stay at the score they held; R002 and R007 are measured elsewhere and neither moved.

### Dispositions not registered

| Item | Disposition | Reason |
|---|---|---|
| Availability, configuration or ownership of Keycloak and Active Directory | Not registered | The Riskpolicy excludes it: those systems are operated by STK-004, the OIDC client is already registered and its credentials are with the development team (CON-003), so nothing in the plan waits on it. |
| Delay of the human validation of the real Keycloak and AD pushing a milestone | Not registered | The Riskpolicy excludes it and names the remedy: another iteration. |
| Team staffing, skill shortfall, morale, friction between people | Retired — not applicable | Its mechanism needs a development organization. IARI executes with LLM agents; the stakeholder is the only human. No actor exists in this project, so the risk is not classified. |

## Risk Register
Rows are ordered by magnitude, highest first.

| Risk | Description | Type | Raised by | Traces to | Owner | Iterations open |
|---|---|---|---|---|---|---|
| R008 | The LCA milestone is reachable only through an iteration the phase did not plan: the five architecture measures are still not taken — the rework of PR #1 did not land and no product path on the integration line serves a declared function — so the residual rework consumes the third Elaboration iteration and the phase may need one its roadmap did not plan, moving the Construction schedule the Iteration Plan baselines by one. | Schedule — iteration count | Project Manager | BG-001 | Project Manager | Elaboration 1; Elaboration 2 |
| R003 | A clocking press retried by the browser (UC-001 A1, up to 5 minutes) whose first request did in fact arrive records a second row, making CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared. | Technical — data integrity | Project Manager | UC-001, CON-006 | Designer | Inception 1; Elaboration 1; Elaboration 2 |
| R005 | An audited write of NFR-001 (news publish, edit, unpublish; worker-category change; clocking correction or insertion) lands without its audit row, or a correction overwrites the original in place (CON-010), and the trail is lost with no in-portal screen to reveal it. | Technical — compliance | Project Manager | NFR-001, CON-010 | Designer | Inception 1; Elaboration 1; Elaboration 2 |
| R001 | The LDAP attributes the directory reads (job title, extension among the six of CON-002) may not be filled consistently across the three offices. If the live read is not exercised early, UC-010 shows gaps and the directory has no local copy to fall back on (CON-002, CON-016). | Technical — integration | Declared in the work order | UC-010, FR-006 | Software Architect | Inception 1; Elaboration 1; Elaboration 2 |
| R004 | The monthly CSV export ships a contract defect — wrong column order, a timezone boundary off Europe/Madrid (CON-004), a zero instead of an empty HoursWorked for a missing clock-out, or a wrong Corrected flag — and HR's report is silently corrupted (FR-005). | Technical — data contract | Project Manager | UC-003, FR-005 | Designer | Inception 1; Elaboration 1; Elaboration 2 |
| R006 | A live, read-only LDAP read on every directory search (CON-002 — no local copy is permitted) keeps the page load above the 3-second end-to-end target of NFR-002 on the corporate network. | Technical — performance | Project Manager | UC-010, NFR-002 | Software Architect | Inception 1; Elaboration 1; Elaboration 2 |
| R009 | The CI test job provisions no PostgreSQL 18 service and sets no test database variable, so the seven integration cases report Skipped on every run and the store-held invariants — CON-006, CON-010, CON-013 and the press key of R003 — are confirmed by no CI run; the phase can close with R003, R005 and R004 unmeasured by the pipeline that is the project's only quality signal. | Technical — verification | Project Manager | NFR-004, CON-006 | Integrator | Elaboration 2 |
| R007 | A human gate — the stakeholder's single confirmation at a milestone — is not answered within the 14-day ceiling, so the process suspends and the milestone cannot be reached; BG-001's 3-month adoption window runs while the project waits. | Schedule — human queue time | Project Manager | BG-001 | Project Manager | Inception 1; Elaboration 1; Elaboration 2 |
| R002 | Some employees keep using Excel out of habit if the change is not communicated well, so the portal is not used for new clockings and BG-003 is not met. | External — adoption | Declared in the work order | UC-001, BG-003, BG-001 | Project Manager | Inception 1; Elaboration 1; Elaboration 2 |

### Risk score movement

Re-scored at the Elaboration 2 close, against what the iteration proved. The iteration retires no risk: no measure was recorded, and a risk is re-scored on its measure and on nothing else. It raises one new risk, R009, and re-scores R008 upward.

| Risk | Score at this close | What the iteration changed about it | The stage that takes the measure |
|---|---|---|---|
| R008 | P5 I4 = 20, High — re-scored upward from P4 I4 = 16 | Its trigger fired a second time: Elaboration 2 closed with every one of the five architecture measures still not taken. The rework it names did not land — `PR #1` stands CHANGES_REQUESTED (review 6514958609) with `Implementation Model#F8` (the press key is minted per request and carried by no screen) and `#F2` (NewsStore, CategoryLinkRepository and the Pages layer untested) open against it; the six-project layout is deferred under `Issue #2` (`Implementation Model#F1`); `Issue #6` is open. The phase needs the third Elaboration iteration and may need one its roadmap did not plan — probability above 70 %. Impact stays 4: the phase still needs an iteration. | Elaboration 3, Implementer (the residual Issue #6 rework) and Integrator (Issue #10, then the merge), then the Tester's five measures |
| R003 | P3 I5 = 15, High — unchanged | No measure was taken. `Implementation Model#F8` records that `IndexModel.OnPostPressAsync` mints `Guid.NewGuid()` per press, so the press key is not on the product path and the R003 measure has no subject even on the reworked branch. The design decision holds (`CLS-022`, `ux_clocking_press`). | Elaboration 3, Implementer (the client-held pressId), Integrator (merge), then Tester |
| R005 | P2 I5 = 10, Significant — unchanged | No measure was taken. `Implementation Model#F2` persists: no test constructs `NewsStore` or `CategoryLinkRepository` and the Pages layer is not compiled into the test project; `Issue #10` reports the audit integration cases skip in CI. | Elaboration 3, Implementer (`#F2`), Integrator (Issue #10), then Tester |
| R001 | P3 I3 = 9, Significant — unchanged | No measure was taken: the directory read has no entry point on the integration line. The boundary around a person stays one subsystem (COMP-005) reading LDAP live through a stateless adapter (`CLS-031`) with no write and no cache. The grant stands under the Riskpolicy recorded for STK-003. | Elaboration 3, Tester |
| R004 | P3 I3 = 9, Significant — unchanged | No measure was taken. The export contract stays fixed in design (`CLS-025 ReportRow`, `INT-010`, the empty-not-zero rule) and is asserted against the in-memory fake only (`Implementation Model#F2`); `Issue #10` reports the PostgreSQL cases skip in CI. | Elaboration 3, Implementer (`#F2`), Integrator (Issue #10), then Tester |
| R006 | P3 I3 = 9, Significant — unchanged | No measure was taken: the directory has no entry point on the integration line, and the end-to-end measurement needs a corporate browser on the estate Infrastructure operates (CON-005, CON-015). | Elaboration 3, Tester |
| R009 | P3 I3 = 9, Significant — raised at this close | Raised from the pipeline state read at this close: `.github/workflows/ci.yml` provisions no PostgreSQL 18 service and sets no `CUBA_PORTAL_TEST_POSTGRES`, so the seven integration cases report Skipped on every run (`Implementation Model#F10`, `Issue #10`). R003, R005 and R004 are measured by those cases. | Elaboration 3, Integrator — Issue #10, the CI test job |
| R007 | P2 I4 = 8, Moderate — unchanged | The LCA gate of Elaboration 1 was reached and answered; the gate of this iteration is not reached. The ceiling stays at 14 days and queue time is measured at each milestone review it bounds, reported apart from agent time. | Measured at each milestone review it bounds |
| R002 | P3 I2 = 6, Moderate — unchanged | No release exists and no adoption is measurable; no declared scope was cut or deferred. | Measured after the first release against BG-001's 80 % of 200 employees within 3 months |

**A design mechanism named is not a risk retired.** The Test Evaluation Summary of Elaboration 2 records all five architecture measures not taken. No risk was re-classified downward and none retired. R008 is re-scored upward and R009 is the one addition.

## Risk Mitigation and Contingency
R001, R002 and R007 are accepted under the Riskpolicy recorded for STK-003, which grants acceptance in advance for every risk whose mechanism is set by the declared constraints or lies outside the team's control and cannot be transferred, provided the treatment never cuts or defers declared scope. The grant is recorded here against the Riskpolicy paragraph, not re-asked.

**The three Highest-exposure risks — R008 (20), R003 (15) and R005 (10) — are all avoided, so no grant is asked for any of them**: R008's cause is removed by the team's own change requests (Issue #6, Issue #10, then the five measures), R003's by a design decision and the store unique index, R005's by the single audited-write mechanism. **R009 (P3 × I3 = 9, Significant) is avoided too, by the Integrator's CI stage (`Issue #10`), so no grant is asked for it either** — it is Significant and not High, and it sits in the Scoring record below R005.
## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| R001 | — | DependsOn | FR-006 |
| R001 | — | DependsOn | UC-010 |
| R001 | — | DependsOn | COMP-005 |
| R002 | — | DependsOn | UC-001 |
| R002 | — | DependsOn | BG-003 |
| R002 | — | DependsOn | BG-001 |
| R003 | — | DependsOn | UC-001 |
| R003 | — | DependsOn | CON-006 |
| R003 | — | DependsOn | COMP-002 |
| R003 | — | DependsOn | COMP-008 |
| R004 | — | DependsOn | FR-005 |
| R004 | — | DependsOn | UC-003 |
| R004 | — | DependsOn | COMP-003 |
| R004 | — | DependsOn | COMP-009 |
| R005 | — | DependsOn | NFR-001 |
| R005 | — | DependsOn | CON-010 |
| R005 | — | DependsOn | COMP-006 |
| R005 | — | DependsOn | COMP-008 |
| R006 | — | DependsOn | UC-010 |
| R006 | — | DependsOn | NFR-002 |
| R006 | — | DependsOn | COMP-005 |
| R006 | — | DependsOn | COMP-001 |
| R007 | — | DependsOn | BG-001 |
| R008 | — | DependsOn | BG-001 |
| R009 | — | DependsOn | NFR-004 |
| R009 | — | DependsOn | CON-006 |
| R009 | — | DependsOn | COMP-008 |
