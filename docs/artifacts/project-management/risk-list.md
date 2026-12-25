## Document Control

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved

## Risk Classification
Every risk in this List is scored on the IARI risk scale the Development Case cites (DC §9.10). This List defines no scale of its own: probability 1–5 and impact 1–5 are the scale's values, and the magnitude is the band the product of the two falls in — never a band chosen.

```plantuml
@startuml
title Risk List - classification structure: probability x impact = magnitude

hide empty members

package "Scale - the IARI risk scale, cited - no scale of this List's own" {
  class "Low\nexposure 1-2" as LOW <<magnitude>>
  class "Minor\nexposure 3-4" as MINOR <<magnitude>>
  class "Moderate\nexposure 5-8" as MOD <<magnitude>>
  class "Significant\nexposure 9-12" as SIG <<magnitude>>
  class "High\nexposure 15-25" as HIGH <<magnitude>>
}

package "Registered risks - Cuba Corp Portal" {
  class "R003\nretried press recorded twice\nP3 x I5 = 15" as R003 <<risk>>
  class "R002\nclocking adoption\nP3 x I2 = 6" as R002 <<risk>>
  class "R001\nAD attribute completeness\nP3 x I3 = 9" as R001 <<risk>>
  class "R004\nCSV export contract defect\nP3 x I3 = 9" as R004 <<risk>>
  class "R005\naudit row absent on a write\nP2 x I5 = 10" as R005 <<risk>>
  class "R006\nlive LDAP read over 3 s\nP3 x I3 = 9" as R006 <<risk>>
  class "R007\nhuman gate past 14-day ceiling\nP2 x I4 = 8" as R007 <<risk>>
}

R003 --> HIGH : High
R002 --> MOD : Moderate
R007 --> MOD : Moderate
R001 --> SIG : Significant
R004 --> SIG : Significant
R005 --> SIG : Significant
R006 --> SIG : Significant

note bottom of HIGH
  R003 is the one High risk: a second row for a retried press
  makes CON-006 (one pair per day) and CON-010 (immutable
  record) impossible to meet as declared - Impact 5.
  It is AVOIDED, not accepted: the Design Model fixes the
  idempotency key, so the grant rule does not apply.
  It is the first risk Elaboration confronts.
end note

note bottom of SIG
  A Significant or High risk is ACCEPTED only on the stakeholder's grant.
  R001 - accept, granted in advance by STK-003 under the Riskpolicy.
  R004, R005, R006 - avoid: an Elaboration stage removes the cause,
  so no grant is asked for.
end note

note bottom of MOD
  Moderate acceptance is the Project Manager's: mitigation and
  contingency are defined without a grant.
  R002 - accept, granted by STK-003 under the same Riskpolicy paragraph.
  R007 - accept, mitigation and contingency in Risk Mitigation and Contingency.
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

Decision enabled by this record: which risk the next iteration confronts first, and whether its treatment needs the stakeholder's grant before it can be carried.

| Risk | Probability | Impact | Exposure | Magnitude | Strategy | Grant required | Grant held |
|---|---|---|---|---|---|---|---|
| R001 | 3 Medium | 3 Medium | 9 | Significant | Accept | yes | Riskpolicy grant, STK-003 (cited in Risk Mitigation and Contingency) |
| R002 | 3 Medium | 2 Low | 6 | Moderate | Accept | no | Riskpolicy grant, STK-003 |
| R003 | 3 Medium | 5 Very high | 15 | High | Avoid | no | — |
| R004 | 3 Medium | 3 Medium | 9 | Significant | Avoid | no | — |
| R005 | 2 Low | 5 Very high | 10 | Significant | Avoid | no | — |
| R006 | 3 Medium | 3 Medium | 9 | Significant | Avoid | no | — |
| R007 | 2 Low | 4 High | 8 | Moderate | Accept | no | — |

**R003 is the one High risk of the project.** A retried press that records a second row leaves CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared — Impact 5. It is avoided, not accepted, so no grant is asked for; and it is the risk Elaboration confronts first, ahead of every other, because the write path it corrupts is the write path every other clocking use case runs through.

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
| R003 | A clocking press retried by the browser (UC-001 A1, up to 5 minutes) whose first request did in fact arrive records a second row, making CON-006 (at most one pair per employee per calendar day) and CON-010 (the record is never overwritten and never deleted) impossible to meet as declared. | Technical — data integrity | Project Manager | UC-001, CON-006 | Designer | Inception 1 |
| R005 | An audited write of NFR-001 (news publish, edit, unpublish; worker-category change; clocking correction or insertion) lands without its audit row, or a correction overwrites the original in place (CON-010), and the trail is lost with no in-portal screen to reveal it. | Technical — compliance | Project Manager | NFR-001, CON-010 | Designer | Inception 1 |
| R001 | The LDAP attributes the directory reads (job title, extension among the six of CON-002) may not be filled consistently across the three offices. If the live read is not exercised early, UC-010 shows gaps and the directory has no local copy to fall back on (CON-002, CON-016). | Technical — integration | Declared in the work order | UC-010, FR-006 | Software Architect | Inception 1 |
| R004 | The monthly CSV export ships a contract defect — wrong column order, a timezone boundary off Europe/Madrid (CON-004), a zero instead of an empty HoursWorked for a missing clock-out, or a wrong Corrected flag — and HR's report is silently corrupted (FR-005). | Technical — data contract | Project Manager | UC-003, FR-005 | Designer | Inception 1 |
| R006 | A live, read-only LDAP read on every directory search (CON-002 — no local copy is permitted) keeps the page load above the 3-second end-to-end target of NFR-002 on the corporate network. | Technical — performance | Project Manager | UC-010, NFR-002 | Software Architect | Inception 1 |
| R007 | A human gate — the stakeholder's single confirmation at a milestone — is not answered within the 14-day ceiling, so the process suspends and the milestone cannot be reached; BG-001's 3-month adoption window runs while the project waits. | Schedule — human queue time | Project Manager | BG-001 | Project Manager | Inception 1 |
| R002 | Some employees keep using Excel out of habit if the change is not communicated well, so the portal is not used for new clockings and BG-003 is not met. | External — adoption | Declared in the work order | UC-001, BG-003, BG-001 | Project Manager | Inception 1 |

### Risk score movement

Re-scored at the close of Inception iteration 1 against what the iteration produced. No risk is retired: no artifact of this iteration removes a cause, and none is retired on a candidate decision. The candidate architecture places each cause in a named element and assigns its confrontation to a named stage of Elaboration 1; the score moves when the measure is taken, not when the mechanism is named.

| Risk | Score at this close | What the iteration changed about it | The stage that takes the measure |
|---|---|---|---|
| R003 | P3 I5 = 15, High | Nothing measured. The Software Architecture Document's ADR fixes the idempotency key on (adUserId, workDate, pressId) held by the store (COMP-008), and the Process View states that the unique index serialises two presses in flight. The candidate names the mechanism; no test has shown a replayed press recording one row. | Elaboration 1, Designer — the Design Model fixes the key before any clocking code exists; then Tester — a press replayed with the same pressId records one row (UC-001 A1). |
| R005 | P2 I5 = 10, Significant | Nothing measured. The SAD's ADR fixes one audited-write mechanism (COMP-006) co-written in the transaction of the write it audits, and the Process View shows the pair rolling back together. No audited write of NFR-001 is implemented yet. | Elaboration 1, Designer — the one audited-write mechanism; then Tester — each of the five audited writes yields its audit row. |
| R001 | P3 I3 = 9, Significant | Nothing measured. The boundary around a person is now one subsystem (COMP-005) reading LDAP live; the attributes Active Directory actually holds have not been read across the three offices. The grant stands under the Riskpolicy recorded for STK-003. | Elaboration 1, Tester — the live LDAP read exercised against the three offices (Architecture Test Execution). |
| R004 | P3 I3 = 9, Significant | Nothing measured. The eight-column contract of FR-005 is specified in the Use-Case Model for UC-003 and carried to COMP-003; no export exists to test. | Elaboration 1, Designer — the export contract in the Design Model; then Tester — the Europe/Madrid boundary and the empty-not-zero tests. |
| R006 | P3 I3 = 9, Significant | Nothing measured. The SAD's Size and Performance section fixes the read path — one LDAP query per search, server-side filter, projected to the six attributes, paged, no per-entry lookup — and the architecture forbids a local copy or a cache (CON-002). The path has never been measured. | Elaboration 1, Tester — the directory page load measured end to end against NFR-002's 3 s. |
| R007 | P2 I4 = 8, Moderate | Nothing measured. Queue time at a human gate is 0:00:00 this iteration and the LCO approval gate has not yet been reached, so the ceiling stays at 14 days. | Measured at each milestone review it bounds — the Management Reviewer's single question to the stakeholder, in days of queue time, reported apart from agent time. |
| R002 | P3 I2 = 6, Moderate | Nothing measured. No release exists and no adoption is measurable; no declared scope was cut or deferred. | Measured after the first release against BG-001's 80 % of 200 employees within 3 months. |

The iteration raised no new risk and retired none. Every risk is now bound to the architecture element that carries its cause — recorded in Traceability — and to the Elaboration 1 stage that confronts it, in the order the SAD's Use-Case View states: R003 first, then R006 and R001 on the directory read path, then R004 and R005.

## Risk Mitigation and Contingency
```plantuml
@startuml
title Risk treatment path - the stage that confronts each risk, and where

start
partition "Inception 1 - Project Manager, Project Initiation" {
  :R001, R002 scored on the IARI risk scale;
  :R003 - R007 raised by the team, numbered in the same series;
  :R001, R002, R007 accepted - grant of STK-003 under the Riskpolicy, cited;
  :R003 - R006 avoided - each cause assigned to an Elaboration stage;
  :R003 (P3 x I5 = 15, High) put first: no other risk is
  confronted before it;
}
partition "Elaboration 1 - Designer, Design Model - R003 first" {
  :R003 confronted: the clocking press carries an idempotency key, so a
  retried press whose first request did arrive records one row (UC-001 A1),
  and the at-most-one-pair-per-day rule of CON-006 is enforced by the write;
  note right
    Impact 5: a second row leaves CON-006 and CON-010
    impossible to meet as declared. Avoided - no grant asked.
  end note
}
partition "Elaboration 1 - Software Architect, Architecture Baseline (SAD)" {
  :R006 confronted: the directory read path (live LDAP read, no local
  copy - CON-002) is fixed against NFR-002's 3 s page load;
}
partition "Elaboration 1 - Designer, Design Model" {
  :R004 confronted: the export read and its eight-column contract (FR-005)
  are specified before any code exists (UC-003);
  :R005 confronted: one audited-write mechanism, so no write path of
  NFR-001 can bypass the audit row;
}
partition "Elaboration 1 - Tester, Architecture Test Execution" {
  :R001 confronted: the live LDAP read is exercised against the
  three offices and the attributes actually populated;
  :R006 measured end to end against NFR-002;
}
partition "Every iteration close - Project Manager, Iteration Assessment" {
  :re-score R001 - R007 against the evidence the iteration produced;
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

### The grant this List cites

R001, R002 and R007 are accepted under the Riskpolicy recorded for STK-003, which grants acceptance in advance for every risk whose mechanism is set by the declared constraints or lies outside the team's control and cannot be transferred, provided the treatment never cuts or defers declared scope. The grant is recorded here against the Riskpolicy paragraph, not re-asked. R003 is the only High risk and it is avoided, so no grant is required or asked for it.

### Strategy, mitigation and contingency per risk

| Risk | Magnitude | Strategy | Mitigation action | Contingency if it materializes | Trigger |
|---|---|---|---|---|---|
| R003 | High (P3 I5 = 15) | Avoid — Elaboration 1, Designer, Design Model | The Design Model fixes an idempotency key on the clocking press so a retried request that already arrived records no second row, and makes the write enforce the at-most-one-pair-per-day rule of CON-006. The cause — undecided retry semantics — is removed by that design decision, which is the first thing Elaboration 1 does. | A test of the retried press that shows two rows is a Major finding against the Design Model, fixed before any clocking implementation starts; no clocking use case is implemented while the retry semantics is undecided. | The design of UC-001 A1 leaves the retry semantics undecided, or a test shows two rows for one press. |
| R001 | Significant (P3 I3 = 9) | Accept — grant held (Riskpolicy, STK-003) | The live LDAP read of UC-010 is exercised against the three offices in Elaboration 1 by the Tester's Architecture Test Execution, before any directory screen is built on it. Gaps found are raised as a Change Request against the directory field set, or reported to STK-004 for AD data repair — never filled by a local copy (CON-002). | The directory shows the attributes AD actually holds; the gap is put to STK-004 as an AD data question and HR communicates the affected field to employees. No local copy and no sync job are built to compensate (CON-002, CON-016). | The test read returns an empty or inconsistent job-title or extension attribute for any of the three offices. |
| R004 | Significant (P3 I3 = 9) | Avoid — Elaboration 1, Designer, Design Model | The Design Model specifies the export read and its eight-column contract — EmployeeId as sAMAccountName (CON-008), the Europe/Madrid month boundary (CON-004), ClockOut and HoursWorked empty for a missing clock-out, Corrected Y when HR touched the day (FR-005) — before any export code exists, and a Test Case covers the boundary and the empty-not-zero rule. | A wrong export is a defect with a Change Request against the export; HR's report is regenerated from the corrected read. | The export contract is not specified in the Design Model, or a test of the month boundary or the empty-not-zero rule fails. |
| R005 | Significant (P2 I5 = 10) | Avoid — Elaboration 1, Designer, Design Model | The Design Model fixes one audited-write mechanism through which every audited write of NFR-001 passes, and specifies that a correction appends a new record carrying who, when, the previous value and the reason — never an in-place overwrite (CON-010). The cause — an unaudited write path — is removed by that single mechanism. | A write found without its audit row is a Major finding against the Design Model; the write path is routed through the mechanism and the missing row is written. | A design write path can reach the data without passing the audit mechanism, or a test finds a write with no audit row. |
| R006 | Significant (P3 I3 = 9) | Avoid — Elaboration 1, Software Architect, Architecture Baseline | The SAD fixes the directory read path — a live read-only LDAP query with no local copy (CON-002) — with the attribute projection and the query shape that keep the page inside NFR-002's 3 seconds, and NFR-002 is measured end-to-end including the page script. | The measured page load is reported in the Iteration Assessment; the read path is narrowed or the query corrected. A local copy is never the remedy — CON-002 forbids it, and a request for one is a Change Request. | The end-to-end measurement of the directory search exceeds 3 seconds on the corporate network. |
| R002 | Moderate (P3 I2 = 6) | Accept — grant held (Riskpolicy, STK-003) | The portal is usable at first release for the three declared areas so no employee has a reason to keep an Excel sheet: clocking responds in under 1 s (NFR-002) and the main screen carries clock in/out, news and directory. | HR communicates the change; the adoption gap is measured against BG-001 and reported in the Iteration Assessment. Scope is not cut and no forcing mechanism is invented — the portal offers no way to forbid Excel. | Adoption measured against BG-001's 80 % of 200 employees within 3 months. |
| R007 | Moderate (P2 I4 = 8) | Accept — mitigation and contingency are the Project Manager's | The Management Reviewer asks the stakeholder once per milestone, and the queue time is bounded at the 14-day ceiling and reported separately from agent time; the plan never assumes an answer date and projects no calendar date from one. | At the ceiling without an answer the process suspends and the Project Manager escalates to the sponsor; the remedy the Riskpolicy names is another iteration, never a cut or a deferral of declared scope. | A milestone question is unanswered at the 14-day ceiling. |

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

