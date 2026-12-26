## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved

## Risk Classification
Every risk in this List is scored on the IARI risk scale — the baseline the Development Case inherits unchanged. This List defines no scale of its own: probability 1–5 and impact 1–5 are the scale's values, and the magnitude is the band the product of the two falls in — never a band chosen. One risk is retired at the Elaboration 3 close on the record that removed its cause; the other eight stand.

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
  class "R007\nhuman gate past 14-day ceiling\nP2 x I4 = 8" as R007 <<risk>>
  class "R002\nclocking adoption\nP3 x I2 = 6" as R002 <<risk>>
}

package "Retired at the Elaboration 3 close" {
  class "R009\nstore measures cannot execute in CI\nP3 x I3 = 9" as R009 <<risk>>
}

R008 --> HIGH : High
R003 --> HIGH : High
R005 --> SIG : Significant
R001 --> SIG : Significant
R004 --> SIG : Significant
R006 --> SIG : Significant
R007 --> MOD : Moderate
R002 --> MOD : Moderate
R009 --> SIG : retired

note bottom of HIGH
  R008 (P5 x I4 = 20) held at the Elaboration 3 close: its trigger - an
  Elaboration iteration closes with the architecture measures still not
  taken - fired a third time. AVOID by repairing the integration fixture
  (Issue #21, Issue #16), resubmitting the iteration-close PR #17 and
  then taking the five measures. No grant asked.
  R003 (P3 x I5 = 15): a second row for a retried press makes CON-006
  and CON-010 impossible to meet as declared - Impact 5. AVOID by the
  press key (CLS-022) and the store unique index; the key is now on the
  product path (Implementation Model#F8 closed) and the measure is not
  taken.
end note

note bottom of SIG
  A Significant or High risk is ACCEPTED only on the stakeholder's grant.
  R001 - accept, granted in advance by STK-003 under the Riskpolicy.
  R004, R005, R006 - avoid: an Elaboration stage removes the cause, so
  no grant is asked for.
  R009 (P3 x I3 = 9) was avoid - the Integrator's stage provisioned the
  PostgreSQL 18 service and exported CUBA_PORTAL_TEST_POSTGRES
  (Issue #10, Issue #19). RETIRED at the Elaboration 3 close on the
  recorded CI result: CI run 52006393640 executes 135 cases, 0 Skipped.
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
| R009 | 3 Medium | 3 Medium | 9 | Significant | Retired at the Elaboration 3 close — cause removed | no | — |
| R007 | 2 Low | 4 High | 8 | Moderate | Accept | no | — |
| R002 | 3 Medium | 2 Low | 6 | Moderate | Accept | no | Riskpolicy grant, STK-003 |

**R008 is held at P5 × I4 = 20 and remains the highest exposure in the List.** Its trigger — an Elaboration iteration closes with the architecture measures still not taken — fired a third time. Elaboration 3 carried the residual rework as its first work and the rework landed: `PR #14` merged into `iteration/E3` with review 6516640719 APPROVED, `Implementation Model#F8` and `#F2` closed, the CI test job provisions a `postgres:18` service container and CI run 52006393640 executes 135 cases with 0 Skipped. Twelve of those cases fail at the integration fixture (`Issue #16`, `Issue #21`), so no store measure reaches its assertion, the directory page load and the live LDAP read have no recorded measurement, and the iteration-close PR #17 is held. Three Elaboration iterations are spent and the phase still needs one: the phase now requires an iteration its roadmap did not plan — Probability 5 (more than 70 %) and Impact 4. It is **avoided, not accepted**, so no grant is asked: the cause is the team's own change requests and the remedy is their repair plus the measure.

**R009 is retired at this close, on the record that removed its cause.** R009 registered that the CI test job provisions no PostgreSQL 18 service and sets no `CUBA_PORTAL_TEST_POSTGRES`, so the integration cases report Skipped on every run and the store-held invariants are confirmed by no CI run. The Test Evaluation Summary records the removal: the CI test job provisions the `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`), and CI run 52006393640 on `iteration/E3`, commit `b83e3182`, executes 135 cases with 0 Skipped. The cause it names no longer exists; what the run then exposed — the integration fixture defect — is the mechanism of R008 and is named in R008's entry.

**R003 is first in the confrontation order and keeps its score.** A retried press that records a second row leaves CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared — Impact 5. The press key now reaches the server from the clocking card (`Implementation Model#F8` closed) and the store unique index `ux_clocking_press` holds the key in `TBL-001`; the measure is not taken, because the store cases fail at the integration fixture (`Issue #16`).

**No other score moves and no other risk is retired.** No architecture measure reached its assertion this iteration, so R003, R005, R004, R006 and R001 hold the score they held; R002 and R007 are measured elsewhere and neither moved. A risk is re-scored on its measure and on nothing else.

### Dispositions not registered

| Item | Disposition | Reason |
|---|---|---|
| Availability, configuration or ownership of Keycloak and Active Directory | Not registered | The Riskpolicy excludes it: those systems are operated by STK-004, the OIDC client is already registered and its credentials are with the development team (CON-003), so nothing in the plan waits on it. |
| Delay of the human validation of the real Keycloak and AD pushing a milestone | Not registered | The Riskpolicy excludes it and names the remedy: another iteration. |
| Team staffing, skill shortfall, morale, friction between people | Retired — not applicable | Its mechanism needs a development organization. IARI executes with LLM agents; the stakeholder is the only human. No actor exists in this project, so the risk is not classified. |

## Risk Register
Rows are ordered by magnitude, highest first. One risk — R009 — is recorded retired at this close, with the record that removed its cause.

| Risk | Description | Type | Raised by | Traces to | Owner | Iterations open |
|---|---|---|---|---|---|---|
| R008 | The LCA milestone is reachable only through an iteration the phase did not plan: the five architecture measures are still not taken — the residual rework landed on the integration line (PR #14) but the twelve PostgreSQL integration cases fail at their own fixture, so no store measure reaches its assertion and the iteration-close PR #17 is held — so the phase now needs a fourth Elaboration iteration its roadmap did not plan, moving the Construction schedule the Iteration Plan baselines by one. | Schedule — iteration count | Project Manager | BG-001 | Project Manager | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R003 | A clocking press retried by the browser (UC-001 A1, up to 5 minutes) whose first request did in fact arrive records a second row, making CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared. | Technical — data integrity | Project Manager | UC-001, CON-006 | Designer | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R005 | An audited write of NFR-001 (news publish, edit, unpublish; worker-category change; clocking correction or insertion) lands without its audit row, or a correction overwrites the original in place (CON-010), and the trail is lost with no in-portal screen to reveal it. | Technical — compliance | Project Manager | NFR-001, CON-010 | Designer | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R001 | The LDAP attributes the directory reads (job title, extension among the six of CON-002) may not be filled consistently across the three offices. If the live read is not exercised early, UC-010 shows gaps and the directory has no local copy to fall back on (CON-002, CON-016). | Technical — integration | Declared in the work order | UC-010, FR-006 | Software Architect | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R004 | The monthly CSV export ships a contract defect — wrong column order, a timezone boundary off Europe/Madrid (CON-004), a zero instead of an empty HoursWorked for a missing clock-out, or a wrong Corrected flag — and HR's report is silently corrupted (FR-005). | Technical — data contract | Project Manager | UC-003, FR-005 | Designer | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R006 | A live, read-only LDAP read on every directory search (CON-002 — no local copy is permitted) keeps the page load above the 3-second end-to-end target of NFR-002 on the corporate network. | Technical — performance | Project Manager | UC-010, NFR-002 | Software Architect | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R007 | A human gate — the stakeholder's single confirmation at a milestone — is not answered within the 14-day ceiling, so the process suspends and the milestone cannot be reached; BG-001's 3-month adoption window runs while the project waits. | Schedule — human queue time | Project Manager | BG-001 | Project Manager | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R002 | Some employees keep using Excel out of habit if the change is not communicated well, so the portal is not used for new clockings and BG-003 is not met. | External — adoption | Declared in the work order | UC-001, BG-003, BG-001 | Project Manager | Inception 1; Elaboration 1; Elaboration 2; Elaboration 3; next iteration |
| R009 | The CI test job provisions no PostgreSQL 18 service and sets no test database variable, so the integration cases report Skipped on every run and the store-held invariants — CON-006, CON-010, CON-013 and the press key of R003 — are confirmed by no CI run. **Retired at the Elaboration 3 close**: the CI test job provisions the `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (`Issue #10`, `Issue #19`), and CI run 52006393640 on `iteration/E3` executes 135 cases with 0 Skipped — Test Evaluation Summary, Test infrastructure and resources. | Technical — verification | Project Manager | NFR-004, CON-006 | Integrator | Elaboration 2; Elaboration 3 — retired |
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
