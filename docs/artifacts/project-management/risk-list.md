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
```plantuml
@startuml
title Risk treatment path - the stage that confronts each risk, the decision in place, and the measure that closes it

start
partition "Inception 1 - Project Manager, Project Initiation" {
  :R001, R002 scored on the IARI risk scale;
  :R003 - R007 raised by the team, numbered in the same series;
  :R001, R002, R007 accepted - grant of STK-003 under the Riskpolicy, cited;
  :R003 - R006 avoided - each cause assigned to an Elaboration stage;
  :R003 (P3 x I5 = 15, High) put first: no other risk is
  confronted before it;
}
partition "Elaboration 1 - Designer, Design Model: the decisions that remove the causes" {
  :R003 - D2: the press carries an idempotency key (CLS-022 PressKey),
  the store holds the unique index ux_clocking_press, and a repeat of
  INT-001 press returns the stored row;
  :R005 - D3: one audited-write mechanism (CLS-035, INT-007) that runs
  inside the caller's open transaction, so the audited write and its
  audit row commit or neither does;
  :R004 - D4: the eight FR-005 cells in one value object (CLS-025),
  the Europe/Madrid month boundary (INT-010), the empty-not-zero rule;
  :R006 - D5: one projected, paged, server-filtered LDAP query per
  search (CLS-031) and one store query for the category join;
  :R001 - D5: a live read-only directory with no cache and no local
  copy (CON-002) - an attribute AD holds empty is shown empty;
}
partition "Elaboration 1 - Tester, Architecture Test Execution: NO measure taken" {
  :every measure is recorded NOT TAKEN in the Test Evaluation Summary;
  :no entry point serves the correction, own-month, export or editorial
  operations, and no OIDC handler was registered;
  :R008 raised (P4 x I4 = 16, High) - the LCA slips to an iteration
  the phase did not plan;
}
partition "Elaboration 2 - the rework, and the measure it still did not reach" {
  :Integrator - Issue #2: the CI solution sync made idempotent on main (744b1e1);
  :Implementer - Issue #6 rework on PR #1: the OIDC client wired (CON-003)
  and the entry points the Design Model names exposed;
  :Code Reviewer - PR #1 CHANGES REQUESTED (review 6514958609):
  Implementation Model#F8 - the press key is minted per request and no
  screen carries the pressId; Implementation Model#F2 - NewsStore,
  CategoryLinkRepository and the Pages layer untested;
  :the six-project layout deferred under Issue #2 (Implementation Model#F1);
  :Tester - the five measures bound and NOT TAKEN: no product path on the
  integration line (Issue #6 open) and the PostgreSQL integration cases
  report Skipped in CI (Issue #10, Implementation Model#F10);
}
partition "Elaboration 2 close - Project Manager, Iteration Assessment" {
  :re-score R001 - R008 on what the iteration proved;
  :R008 re-scored P5 x I4 = 20, High - its trigger fired a second time;
  :raise R009 (P3 x I3 = 9, Significant) - the CI test job provisions no
  PostgreSQL 18 service, so the store measures cannot execute in CI;
  :no risk retired and none moved downward: no measure was recorded;
}
partition "Elaboration 3 - the residual rework and the five measures" {
  :Implementer - the client-held pressId (Implementation Model#F8) and the
  untested repositories and Pages layer (Implementation Model#F2) on PR #1;
  :Integrator - Issue #10: a PostgreSQL 18 service in the CI test job and
  CUBA_PORTAL_TEST_POSTGRES exported, which removes R009's cause;
  :Code Reviewer - re-review; the Integrator merges PR #1 and the
  Architecture Baseline Gate sits on the iteration-close PR;
  :Tester - the five measures in the confrontation order, R003 first;
  note right
    No clocking write, no directory read, no export and no audited
    write is implemented ahead of the measure that confirms its decision.
    A measure NOT taken is not a measure passed.
  end note
}
partition "Milestone review - human gate" {
  :R007: the Management Reviewer asks the stakeholder once,
  whether the milestone is confirmed and the phase sanctioned;
  :queue time in days, measured apart from agent time;
  if (14 days without an answer?) then (yes)
    :the process suspends and the Project Manager escalates;
    :the remedy is another iteration;
  else (no)
  endif
}
stop
@enduml
```

**The confrontation order, and the rule that sets it.** The risks are confronted in the order of the architectural stage sequence the Software Architecture Document's Use-Case View states — the risk carried by the use case the architecture realizes first is confronted first: **R003** (UC-001, COMP-002) → **R006, R001** (UC-010, COMP-005) → **R004** (UC-003, COMP-003) → **R005** (UC-004, COMP-006 Audit Trail). The order is not exposure order: R005's exposure of 10 is met in the Designer's audited-write stage, after R004 and after the directory read path. The Scoring record above is ordered by exposure and is the scoring list; the Iteration Plan and the Software Architecture Document's Use-Case View give this same confrontation order.

**R008 precedes that order and opens Elaboration 3.** It is not a mechanism measure: it is the reason no mechanism measure could run. The residual rework of PR #1 (`Issue #6`, whose open findings are `Implementation Model#F8` and `#F2`) and the CI PostgreSQL service (`Issue #10`) are the first work of the next iteration, because until the product path carries the mechanism and the store tests execute there is no subject for a measure to run against. **R009 is the same shape**: it gates the three store measures (R003, R005, R004) and is avoided at the Integrator's stage in the same iteration.

### The grant this List cites

R001, R002 and R007 are accepted under the Riskpolicy recorded for STK-003, which grants acceptance in advance for every risk whose mechanism is set by the declared constraints or lies outside the team's control and cannot be transferred, provided the treatment never cuts or defers declared scope. The grant is recorded here against the Riskpolicy paragraph, not re-asked.

**The three Highest-exposure risks — R008 (20), R003 (15) and R005 (10) — are all avoided, so no grant is asked for any of them**: R008's cause is removed by the team's own change requests (`Issue #6`, `Issue #10`, then the five measures), R003's by a design decision and the store unique index, R005's by the single audited-write mechanism. **R009 (P3 × I3 = 9) is Significant and not High, and it is avoided by the Integrator's CI stage (`Issue #10`), so no grant is asked for it either**; the Scoring record ranks it below R005's exposure of 10.

### Strategy, mitigation and contingency per risk

| Risk | Magnitude | Strategy | Mitigation action | Contingency if it materializes | Trigger |
|---|---|---|---|---|---|
| R008 | High (P5 I4 = 20) | Avoid — Elaboration 3, Implementer (Issue #6) and Integrator (Issue #10, then the merge) | The residual rework of PR #1 is the first work of Elaboration 3: the Implementer carries the client-held `pressId` from the clocking card to the server (`Implementation Model#F8`) and ships the repository, Pages-layer and export tests (`Implementation Model#F2`); the Integrator provisions the PostgreSQL 18 service in the CI test job (`Issue #10`), merges PR #1 and opens the iteration-close PR. The five measures then run in the confrontation order, R003 first. No measure is taken against a product path that does not carry the mechanism. | The phase runs an Elaboration iteration its roadmap did not plan, and the Construction schedule the Iteration Plan baselines moves by one; declared scope is neither cut nor deferred. Adding agent parallelism and cutting declared scope are not remedies. | An Elaboration iteration closes with the architecture measures still not taken. |
| R003 | High (P3 I5 = 15) | Avoid — Elaboration 1, Designer, Design Model; measure in Elaboration 3 | The Design Model fixes D2: the press carries an idempotency key (`CLS-022 PressKey` on adUserId, workDate, pressId), the store holds the unique index `ux_clocking_press`, and `INT-001 press` returns the stored row on a repeat. The at-most-one-pair-per-day rule of CON-006 is held by two partial unique indexes in `TBL-001`. `Implementation Model#F8` fixes what is left: the browser must generate and carry the `pressId` so the key reaches the server twice. The measure that confirms it is the Tester's, once the entry point carries the key. | A test of the retried press that shows two rows is a Major finding against the Design Model, fixed before any clocking implementation starts; no clocking use case is implemented while the retry semantics is unconfirmed. | The design of UC-001 A1 leaves the retry semantics undecided, or a test shows two rows for one press. |
| R005 | Significant (P2 I5 = 10) | Avoid — Elaboration 1, Designer, Design Model; measure in Elaboration 3 | The Design Model fixes D3: one audited-write mechanism (`CLS-035 AuditedWriteService`, `INT-007 IAuditedWrite`) through which every audited write of NFR-001 passes, running inside the caller's open `IPortalStore` transaction so the two commit or neither does; a correction appends a new `ClockingRecord` carrying who, when, the previous value and the reason — never an in-place overwrite (CON-010). Measure: each of the five audited writes yields its audit row, and a failed audit row rolls the write back. `Implementation Model#F2` names the tests still owed — `NewsStore` and `CategoryLinkRepository`; `Issue #10` names the CI service they need. | A write found without its audit row is a Major finding against the Design Model; the write path is routed through the mechanism and the missing row is written. | A design write path can reach the data without passing the audit mechanism, or a test finds a write with no audit row. |
| R001 | Significant (P3 I3 = 9) | Accept — grant held (Riskpolicy, STK-003) | The live LDAP read of UC-010 is exercised against the three offices by the Tester's measure, before any directory screen is built on it. The Design Model keeps the read live and read-only through one stateless adapter (`CLS-031`) with no cache, and shows an attribute AD holds empty as empty (CON-002). Gaps found are raised as a Change Request against the directory field set, or reported to STK-004 for AD data repair — never filled by a local copy (CON-002, CON-016). | The directory shows the attributes AD actually holds; the gap is put to STK-004 as an AD data question and HR communicates the affected field to employees. No local copy and no sync job are built to compensate (CON-002, CON-016). | The test read returns an empty or inconsistent job-title or extension attribute for any of the three offices. |
| R004 | Significant (P3 I3 = 9) | Avoid — Elaboration 1, Designer, Design Model; measure in Elaboration 3 | The Design Model fixes D4: the eight FR-005 cells live in one value object (`CLS-025 ReportRow`) with the column order in `ToCsvLine()`, the month boundary comes from `INT-010 ICorporateClock` (`monthBoundary`, Europe/Madrid), `EmployeeId` is the sAMAccountName from the session (CON-008), and `ClockOut` and `HoursWorked` are empty — never zero — for a missing clock-out. A Test Case covers the boundary and the empty-not-zero rule. `Implementation Model#F2` requires the contract be asserted against PostgreSQL, not the in-memory fake only. | A wrong export is a defect with a Change Request against the export; HR's report is regenerated from the corrected read. | The export contract is not specified in the Design Model, or a test of the month boundary or the empty-not-zero rule fails. |
| R006 | Significant (P3 I3 = 9) | Avoid — Elaboration 1, Software Architect, Architecture Baseline; measure in Elaboration 3 | The architecture and the design fix the directory read path: a live read-only LDAP query (`CLS-031`), filtered server-side, projected to the six attributes, paged, with one store query for the category join (`INT-006 forUserIds`) and no per-entry lookup or cache. NFR-002 is measured end to end including the page script, in Chrome or Edge on the corporate network. | The measured page load is reported in the Iteration Assessment; the read path is narrowed or the query corrected. A local copy is never the remedy — CON-002 forbids it, and a request for one is a Change Request. | The end-to-end measurement of the directory search exceeds 3 seconds on the corporate network. |
| R009 | Significant (P3 I3 = 9) | Avoid — Elaboration 3, Integrator, `.github/workflows/ci.yml` test job (Issue #10) | The Integrator provisions a PostgreSQL 18 service in the CI test job and exports `CUBA_PORTAL_TEST_POSTGRES`, so the seven integration cases execute instead of reporting Skipped. Until that lands, the Test Evaluation Summary records R003, R005 and R004 as measures not taken, and no CI run counts as evidence for a store-held invariant. | The store measures are taken outside CI against a PostgreSQL 18 instance the tests reach, with the run id recorded against the Test Case — and the CI gap stays open as `Issue #10` until the service is provisioned. A Skipped case is never read as a pass. | A CI run on the integration line reports the seven integration cases Skipped. |
| R007 | Moderate (P2 I4 = 8) | Accept — mitigation and contingency are the Project Manager's | The Management Reviewer asks the stakeholder once per milestone, and the queue time is bounded at the 14-day ceiling and reported separately from agent time; the plan never assumes an answer date and projects no calendar date from one. | At the ceiling without an answer the process suspends and the Project Manager escalates to the sponsor; the remedy the Riskpolicy names is another iteration, never a cut or a deferral of declared scope. | A milestone question is unanswered at the 14-day ceiling. |
| R002 | Moderate (P3 I2 = 6) | Accept — grant held (Riskpolicy, STK-003) | The portal is usable at first release for the three declared areas so no employee has a reason to keep an Excel sheet: clocking responds in under 1 s (NFR-002) and the main screen carries clock in/out, news and directory. | HR communicates the change; the adoption gap is measured against BG-001 and reported in the Iteration Assessment. Scope is not cut and no forcing mechanism is invented — the portal offers no way to forbid Excel. | Adoption measured against BG-001's 80 % of 200 employees within 3 months. |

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
