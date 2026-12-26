# Cuba Corp Portal — Deployment Strategy

## Document Control

- Phase: Elaboration
- Status: Draft
- Milestone Target: LCA (end of Elaboration) — not yet achieved
- Owner: Deployment Manager
- Governs: how a build leaves the repository and reaches the internal Windows Server estate Infrastructure operates (CON-005)

This is the repository document the Development Case names as the Deployment Manager's (`docs/DEPLOYMENT_STRATEGY.md`). It states the deployment mode, the target environments, the deployment topology refined against the Software Architecture Document's Deployment View, the deployment unit, the constraints and risks the deployment carries, the install order and the two acceptance gates. Release Notes, packaging and the release itself enter at Transition (DC §5.1).

## Deployment Mode

**Custom-built — single tenant, one instance, installed on the estate Infrastructure already operates.**

| Mode | Verdict | Basis |
|---|---|---|
| Custom-built | Selected | One organisation, one deployment, scope fixed by the declared constraints: CON-005 (.NET application on the internal Windows Server estate, operated by Infrastructure), NFR-004 (PostgreSQL 18 installed by Infrastructure on that same estate), CON-007 (reachable only from the corporate network). There is a single customer and a single install site. |
| Shrink-wrapped | Rejected | No packaged distribution to many customers exists; the configuration surface is one connection string, one LDAP endpoint and one OIDC client credential, and the scope is the declared 11 requirements and nothing wider. |
| Downloadable | Rejected | The portal is reachable only from the corporate network (CON-007) and is installed by Infrastructure on hosts the team does not operate. Nothing is published to a public channel. |

What the mode decides for everything below:

| Consequence | Effect on this deployment |
|---|---|
| One install site | No installer framework, no version-migration chain between customer installs, no per-customer configuration matrix. |
| Infrastructure installs and operates | The release is a versioned build output with an install checklist; Infrastructure holds host, service account and access to the estate (STK-004). |
| Scope is fixed by the declared constraints | No feature flags, no tenant configuration, no deployment switches beyond the three configuration values named in the deployment unit. |
| No distribution and no update service | No auto-update, no telemetry, no remote management endpoint is designed (CON-007 keeps the portal inside the corporate network). |

## Target Environments

No per-office environment exists: the three offices are network locations on the corporate network, and all share one Europe/Madrid timezone (CON-004). There is no separate staging tier, no cloud environment and no second instance — availability is the business window Monday–Friday 07:00–19:00 on one application node (NFR-003, CON-005).

| Environment | What it is | Operated by | Role in the deployment |
|---|---|---|---|
| Build environment | The Integrator's CI, `.github/workflows/ci.yml` — the `build` job on `windows-latest`, the `test` job on `ubuntu-latest` with a `postgres:18` service container (Issue #19, Issue #10) | Integrator | Produces the build of a tagged baseline; nothing is deployed here. The CI runner is build infrastructure, not a deployment node: CON-005 fixes where the portal runs, not the runner's operating system. CI state is read from the tools, never from this document. |
| Development site | A portal instance (application + database) on the estate | Infrastructure (STK-004) | Where the install and the acceptance checks are proven first — **Gate 1**. |
| Install site | The portal instance the employees use, on the same estate | Infrastructure (STK-004) | Where the acceptance checks are re-run as formalities — **Gate 2**; the user community is switched on here. |

Host assignment for the development site (which server, which database name, which service account) is Infrastructure's, confirmed at the Gate 1 install; it does not change this strategy.

## Deployment Topology

The topology refined against the Software Architecture Document's Deployment View, the Design Model's persistent data classes and the Implementation View's version stack: every node, every artifact placed on it and every path between them is named. No Deployment Model artifact is produced — the Development Case §5.2 trigger (`Elaboration phase + distributed / multi-node topology, or non-trivial multi-environment`) is recorded as not fired, and the topology lives in this document and in the Software Architecture Document's Deployment View.

```plantuml
@startuml
skinparam componentStyle rectangle

title Cuba Corp Portal - deployment topology refined against the Software Architecture Document: nodes, artifacts placed on each, and the named paths between them

node "Corporate network (CON-007) - the only surface the portal is reachable from" as NET {

  node "Employee workstation - 3 offices (STK-002)\ncurrent Chrome / Edge (CON-015)" as WS {
    artifact "Portal pages\nRazor Pages, server-rendered, no SPA" as PAGE
    artifact "Retry buffer\nbrowser-held failed press, 5-minute window" as RBUF
  }

  node "Internal Windows Server estate - operated by Infrastructure (STK-004)" as ESTATE {

    node "Windows Server - application host (CON-005)" as APPHOST {
      artifact "CubaCorpPortal\nnet10.0 Release build, one process, one instance" as APP
      artifact "Portal configuration\n3 values - PostgreSQL connection string,\nLDAP endpoint, OIDC client credential" as CFG
      artifact "Installation checklist\nGate 1 and Gate 2 checks" as CHK
      artifact "Operations Guide\nwritten at Construction" as OPS
    }

    node "Windows Server - database node (NFR-004)" as DBNODE {
      database "PostgreSQL 18\nmajor pinned, patch floats" as PG
      artifact "Portal schema\nV001__baseline.sql - TBL-001 .. TBL-004" as SCH
    }
  }
}

node "External - operated by Infrastructure, not placed here by this project" as EXT {
  node "Keycloak\nOIDC provider, federated to AD (CON-003)" as KC
  node "Active Directory\nLDAP, read-only for the portal (CON-002)" as AD
}

PAGE --> APPHOST : HTTPS over the corporate network\npage load, clocking press, CSV download
RBUF ..> APPHOST : HTTPS - replays the same pressId\ninside the 5-minute window
APP --> PG : Npgsql 11.0.0 over TCP, inside the estate\nendpoint = configuration value 1
APP --> KC : HTTPS, OIDC authorization code\nendpoint = configuration value 3
APP --> AD : LDAPS, read-only, no write-back\nendpoint = configuration value 2
CFG ..> APP : read at start-up
SCH ..> PG : applied once by Infrastructure,\none transaction
CHK ..> APPHOST : executed at Gate 1 and Gate 2
OPS ..> APPHOST : read in operation

note bottom of KC
  Nothing is deployed, configured or hosted on this node by
  this project (CON-003): the OIDC client is already registered
  and its credentials are with the development team.
end note

note bottom of PG
  One instance, one node. No replica, no cluster, no failover
  role, no partition: availability is the business window
  Monday-Friday 07:00-19:00 (NFR-003).
end note

note bottom of WS
  Nothing is installed. No service worker, no PWA, no installable
  app, no client cache of the directory or the news - the browser
  holds only a failed clocking press, for up to 5 minutes (UC-001 A1).
end note

note bottom of APPHOST
  One application process carries all nine elements of the Logical
  View: COMP-001 Portal Web Surface, COMP-002 Clocking Record,
  COMP-003 Clocking Report, COMP-004 News Publishing, COMP-005
  Directory and Person Identity, COMP-006 Audit Trail, COMP-007
  Access Guard, COMP-008 Portal Data Store, COMP-009 Corporate Clock.
  No message broker, no background service, no queue, no per-office
  instance is deployed.
end note
@enduml
```

| Node | What is placed on it | Operated by | Constraint |
|---|---|---|---|
| Employee workstation (3 offices) | Nothing is installed: current Chrome or Edge runs the served pages; the browser holds only a failed clocking press for up to 5 minutes | The employee | CON-015, CON-007 |
| Application host | The single `net10.0` Release build, its three configuration values, the installation checklist, the Operations Guide | Infrastructure (STK-004) | CON-005 |
| Database node | PostgreSQL 18 and the portal schema `V001__baseline.sql` (`TBL-001`–`TBL-004`) | Infrastructure (STK-004) | NFR-004; major pinned, patch floats |
| Keycloak | Nothing — the existing OIDC provider, federated to AD | Infrastructure — outside this deployment | CON-003 |
| Active Directory | Nothing — read over LDAP, never written | Infrastructure — outside this deployment | CON-002 |

| Path | Between | Protocol | Carries |
|---|---|---|---|
| Page and action path | Workstation → application host | HTTPS over the corporate network | Page loads, the clocking press and its replayed `pressId`, the CSV download |
| Store path | Application → database node | Npgsql 11.0.0 over TCP inside the estate | The four stored records through `IPortalStore` |
| Sign-in path | Application → Keycloak | HTTPS, OIDC authorization code | `ISessionIdentity` resolved once at sign-in (COMP-007) |
| Directory path | Application → Active Directory | LDAPS, read-only | The six identity fields and the AD user id (COMP-005) — never a write |

The three endpoints are configuration values and nothing else: one connection string, one LDAP endpoint, one OIDC client credential. No port, host name or service account is fixed in this document — that assignment is Infrastructure's, confirmed at the Gate 1 install, and it changes no part of this topology.

The configuration keys the application reads, so Infrastructure supplies them under the names the code binds (Implementation Model#F12): `ConnectionStrings:Portal` (the PostgreSQL connection string), `Authentication:Oidc:Authority` and `Authentication:Oidc:ClientId` (the Keycloak authority and the already-registered client id, CON-003), `Authentication:Oidc:ClientSecret` (optional in the code — supplied with the same registered client), and the LDAP endpoint the directory reads. `ConnectionStrings:Portal`, `Authentication:Oidc:Authority` and `Authentication:Oidc:ClientId` are fail-fast at start-up: the process refuses to start while any of them is blank, so a missing value surfaces at the Gate 1 start-up step and not on the first request. No file in the repository supplies any of them.

The three offices are network locations on the corporate network, not deployment nodes: no per-office instance and no replication between offices (CON-004 — one timezone, no normalization to design).

### The deployment unit and what each node receives

The deployment unit is the **SCM release**: the release baseline tag the Integrator writes at the iteration's end (`docs/BRANCHING_STRATEGY.md` §4) together with the Release build produced from it — versioned, tagged, traceable. Its notes are the Release Notes, drafted at Transition.

```plantuml
@startuml
skinparam componentStyle rectangle
hide empty members

title Deployment unit - what each artifact of the release contains, and on which node it is placed

package "Release unit - the build of one baseline tag (docs/BRANCHING_STRATEGY.md 4)" {
  artifact "A1 - CubaCorpPortal net10.0 Release build" as A1 {
    component "COMP-001 Portal Web Surface\nRazor Pages host, OIDC handler, session" as W
    component "COMP-002 Clocking Record\nCOMP-003 Clocking Report" as CLK
    component "COMP-004 News Publishing" as NEWS
    component "COMP-005 Directory and Person Identity\nLDAP read-only, category link" as DIR
    component "COMP-006 Audit Trail" as AUD
    component "COMP-007 Access Guard" as GUARD
    component "COMP-008 Portal Data Store\nNpgsql 11.0.0, explicit SQL" as STORE
    component "COMP-009 Corporate Clock" as CLOCK
  }
  artifact "A2 - V001__baseline.sql\nportal schema, one transaction" as A2 {
    component "TBL-001 clocking_record" as T1 <<table>>
    component "TBL-002 audit_record" as T2 <<table>>
    component "TBL-003 news_item" as T3 <<table>>
    component "TBL-004 worker_category_link" as T4 <<table>>
  }
  artifact "A3 - portal configuration\nconnection string, LDAP endpoint, OIDC client credential" as A3
  artifact "A4 - installation checklist\nGate 1 and Gate 2 checks" as A4
  artifact "A5 - Release Notes\nwritten at Transition" as A5
  artifact "A6 - Operations Guide\nwritten at Construction" as A6
}

node "Application host - Windows Server (CON-005)" as APPHOST
node "Database node - PostgreSQL 18 (NFR-004)" as DBNODE
node "Employee workstation - Chrome / Edge (CON-015)" as WS

A1 --> APPHOST : placed on
A3 --> APPHOST : placed on
A2 --> DBNODE : applied to
A4 --> APPHOST : checklist used by Infrastructure
A5 --> WS : read by the user community
A6 --> APPHOST : read by Infrastructure in operation

note bottom of A1
  One process, one instance, no message broker, no background
  service, no queue, no per-office instance: none is declared.
  Every project under src/ compiles into this one build; the
  deployment places no per-subsystem node and does not depend
  on how many projects the layout holds (Software Architecture
  Document, Implementation View).
end note

note bottom of A3
  Three values and no more, under the keys the code binds:
  ConnectionStrings:Portal,
  Authentication:Oidc:Authority and :ClientId, and the
  LDAP endpoint. No worker-category configuration (CON-001),
  no permission configuration (CON-011), no feature flag
  (CON-013): none exists.
end note

note bottom of A6
  No training deliverable is planned: no Technical Writer stage
  precedes Construction in the Iteration Plan's phase profile.
  A request for one is a Change Request.
end note
@enduml
```

| Artifact | Content | Built or owned by | Placed on |
|---|---|---|---|
| Application build | The `net10.0` Release build of the solution under `src/` — every project under `src/` compiled into one process; the layout is the Software Architecture Document §Implementation View's | Integrator's CI (`.github/workflows/ci.yml`, build job) | Application host |
| Portal schema | `V001__baseline.sql` — `TBL-001`–`TBL-004`, one transaction, guarded statements, re-runnable | Database Designer (Design Model, Persistent Data Classes) | Database node |
| Portal configuration | Three values under the keys the code binds: `ConnectionStrings:Portal`, `Authentication:Oidc:Authority` with `Authentication:Oidc:ClientId`, and the LDAP endpoint | Infrastructure supplies; the OIDC credential is with the development team (CON-003) | Application host |
| Installation checklist | The Gate 1 and Gate 2 checks below | Deployment Manager (this document) | Application host |
| Operations Guide | How the running portal is operated | Technical Writer, at Construction | Application host |
| Release Notes | Features delivered, known issues, migration notes, acceptance verdict | Deployment Manager, at Transition | Read by the user community |

Not in the release: a realm or client provisioning for Keycloak, any change to Active Directory, any local copy of employee data (CON-002, CON-016), any service worker or PWA asset, and any audit view screen (NFR-001). **No data migration is designed**: the portal records clockings from first use, the directory is read live from Active Directory (CON-002), the worker-category link starts empty (CON-009), and BG-003 asks only that Excel stops being used for *new* clockings.

The design contract the schema fixes is what the install checks read: `ux_clocking_press` holds the press key of R003; the two partial unique indexes scoped to the employee-recorded rows, `ux_clocking_day_open` and `ux_clocking_day_complete`, hold CON-006 while leaving the day free for an HR-appended correction row (CON-010); `ux_news_featured` holds CON-013; and an HR correction appends to `TBL-001` with its `TBL-002` row in the same transaction (NFR-001).

### Install order and the two acceptance gates

```plantuml
@startuml
title Install on the estate - the order Infrastructure executes, and the check that closes each step

start
partition "Gate 1 - development site (proved once, where a failure costs nothing)" {
  :Release baseline tagged by the Integrator;
  :CI build and test of that baseline green\n(.github/workflows/ci.yml, build job and test job);
  if (build and tests green?) then (no)
    :release is not cut; the defect returns as a Change Request or a finding;
    stop
  else (yes)
  endif
  :PostgreSQL 18 present on the database node (NFR-004, major 18);
  :apply V001__baseline.sql - one transaction,\nfour tables or none (TBL-001 .. TBL-004);
  :verify the schema: ux_clocking_press,\nux_clocking_day_open, ux_clocking_day_complete,\nux_news_featured present;
  :place the net10.0 Release build on the application host;
  :supply the three configuration values -\nPostgreSQL connection, LDAP endpoint,\nOIDC client credential (CON-003);
  :start the single application process;
  :sign in through Keycloak - an AD-authenticated session\nwith the HR level from AD group membership (CON-011);
  :search the directory - the live LDAP read returns entries (R001);
  :press Clock In - one row in TBL-001;
  :replay the same pressId - no second row (R003);
  :export one calendar month - the eight FR-005 columns in order,\nEurope/Madrid boundary, empty-not-zero;
  :HR corrects a clocking - one appended row and one\nTBL-002 row in the same transaction (NFR-001);
  :measure page load under 3 s and clocking under 1 s\nend to end on the corporate network (NFR-002);
  if (every Gate 1 check passed?) then (no)
    :remedy at the owning artifact; the release is not cut;
    stop
  else (yes)
  endif
}

partition "Gate 2 - install site (the same checks re-run as formalities)" {
  :the same install on the instance the employees use;
  :re-run every Gate 1 check as a formality;
  :confirm availability inside Monday-Friday 07:00-19:00;
  :render the three views in current Chrome and Edge (CON-015);
  if (any check failed?) then (yes)
    :remedy inside the same environment, then re-run the check;
    stop
  else (no)
  endif
  :record the acceptance verdict in the Release Notes;
  :pilot cohort, then rollout to the user community (R002, BG-001);
}
stop
@enduml
```

| Gate | Where | Checks | Failure handling |
|---|---|---|---|
| **Gate 1 — development site** | The development-site instance on the estate | The checks below, in the order the diagram gives them | The defect goes back as a Change Request or a finding against the artifact that owns it; the release is not cut while a Gate 1 check fails. |
| **Gate 2 — install site** | The install-site instance on the estate | The same checks re-run on the instance employees will use, as formalities | Remedy inside the same environment and re-run; the Release Notes carry the verdict. |

| Check | What is verified | Contract it reads |
|---|---|---|
| Build of the baseline | CI build and test jobs green on the tagged baseline | `.github/workflows/ci.yml` |
| Configuration and start-up | `ConnectionStrings:Portal`, `Authentication:Oidc:Authority` and `Authentication:Oidc:ClientId` supplied — the process refuses to start while any of them is blank — and the single process then answers `/healthz`, with every other route requiring an authenticated session | Implementation Model#F12, CON-003, CON-011 |
| Schema applied | `V001__baseline.sql` applied in one transaction; the four tables present, or none | Design Model, Persistent Data Classes |
| Invariants present | `ux_clocking_press`, `ux_clocking_day_open`, `ux_clocking_day_complete`, `ux_news_featured` present in the database | R003, CON-006, CON-013 |
| Sign-in | OIDC sign-in through the existing Keycloak returns an AD-authenticated session carrying the HR group level | CON-003, CON-011 |
| Directory read | The live LDAP read returns entries for a search across the three offices | R001, CON-002 |
| Clocking press and replay | One press writes one row in `TBL-001`; the same `pressId` replayed writes no second row | R003 |
| Monthly export | One calendar month exports the eight FR-005 columns in order, Europe/Madrid boundary, empty (never zero) for a missing clock-out | FR-005, R004 |
| Audited correction | An HR correction appends to `TBL-001` and writes its `TBL-002` row in the same transaction | NFR-001, CON-010 |
| Performance | Page load under 3 s and clocking under 1 s, measured end to end on the corporate network | NFR-002 |

**What a green CI run does not prove.** The `test` job of `.github/workflows/ci.yml` now provisions a `postgres:18` service container and exports `CUBA_PORTAL_TEST_POSTGRES` (Issue #10, Issue #19), so the store-level suites execute against PostgreSQL 18 in CI instead of reporting Skipped. That container is not the database node: it is a throw-away service on the runner, with the job's own user, password and database name, created and torn down per run. The schema, invariant and store checks at Gate 1 remain the first execution of the portal schema and of the store contracts on the database node Infrastructure installs (NFR-004) — they are not a formality, and Gate 1 is not passed on a green CI run alone.

The two gates are distinct: Gate 1 proves the install and the behaviour on a site where a failure costs nothing; Gate 2 is the formal confirmation on the live site. The install on the estate is Infrastructure's operation (CON-005); the Deployment Manager supplies the checklist above and records the verdict in the Release Notes.

## Deployment Constraints

| Constraint | What it fixes in the deployment |
|---|---|
| CON-005 | The portal is a .NET application on the internal Windows Server estate Infrastructure already runs; Infrastructure operates it. |
| CON-007 | The portal is reachable only from the internal corporate network. No external-facing endpoint, no public DNS name, no reverse proxy to the internet. |
| NFR-004 | PostgreSQL 18 — major pinned, patch floats — installed by Infrastructure on the same estate. No separate database host and no cluster is declared. |
| NFR-003 | Availability is Monday–Friday 07:00–19:00 with fault tolerance inside the corporate network. No failover role, no replica and no 24/7 arrangement is designed. |
| CON-003 | Keycloak is not ours: no realm design, no client provisioning script, no hosting, and no Keycloak node in this project's deployment. The client is already registered and its credential is with the development team. |
| CON-002 | No write-back to Active Directory and no local copy of employee data in the deployment: the application reads the directory live and the schema holds only the AD user id → category link (CON-016). |
| CON-004 | One Europe/Madrid timezone across the three offices; the store holds UTC. No timezone configuration per node. |
| CON-015 | Current Chrome and Edge on the corporate browsers — server-rendered pages, no SPA, no service worker, no installable app. |
| CON-011 | The two authorization levels come from AD group membership read at sign-in; nothing is configured per user in the deployment. |
| CON-009 | The worker-category link starts empty for everyone; the deployment seeds nothing. |

## Deployment Risks

Every risk below is cited by its identifier from the Risk List, which owns its scoring; no exposure is restated here. The table names the bearing each risk has on the deployment and the gate check or gate step that answers it.

| Risk | Bearing on the deployment | How the deployment answer treats it |
|---|---|---|
| R008 | The release baseline can be tagged only when the build serves its declared function; the rework that makes that true is the first work of the iteration that precedes the tag. | Gate 1 opens on a tagged baseline whose CI build and test jobs are green and runs every check below against the product itself, not against a build that serves nothing. No gate step is waived while the product cannot serve a declared function. |
| R003 | The clocking press is the one write every employee performs; a replayed press that writes a second row is a deployment defect visible on day one. | Gate 1 replays the same `pressId` and reads `TBL-001`: one row, not two. `ux_clocking_press` is verified present with the schema. |
| R001 | The directory screen is only as complete as the AD attributes across the three offices. | The Gate 1 install runs the live LDAP read against the directory across the three offices; a gap is an AD data question to Infrastructure, never a local copy (CON-002). |
| R004 | The monthly export is the artefact HR takes out of the portal; a wrong column, boundary or empty-not-zero rendering is a deployment defect. | Gate 1 exports one calendar month and reads the eight FR-005 columns in order, the Europe/Madrid boundary, and the empty-not-zero rendering for a missing clock-out. |
| R005 | An audited write that lands without its audit row is a compliance defect found only when the trail is read. | Gate 1 performs an HR correction and reads `TBL-001` and `TBL-002` directly: one appended row and one audit row in the same transaction (NFR-001, CON-010). |
| R006 | The directory page load carries a live LDAP read with no cache; the corporate-network page-load threshold is where it bears. | Gate 1 measures page load under 3 s end to end with the directory page included (NFR-002). |
| R007 | Milestone and acceptance confirmations queue on the stakeholder. | Gate 2's acceptance verdict is recorded in the Release Notes; queue time is measured apart from agent time. No calendar date is projected from an estimate. |
| R002 | Adoption after the install site goes live — BG-001's 80 % of 200 employees in 3 months, BG-003. | The portal is usable for all three declared areas at first release; HR communicates the change. No forcing mechanism is invented and no Excel access is blocked. |

Availability, configuration and ownership of Keycloak and Active Directory are not registered risks of this project (Riskpolicy): those systems are operated by Infrastructure, and the remedy if a human validation delays a milestone is another iteration.

## Beta Test Programme and Rollout

No feedback screen exists in the declared scope and none is invented: the beta programme uses the channels the organisation already has.

| Element | Plan |
|---|---|
| Cohort | HR (STK-003) and a pilot cohort of employees drawn from the three offices, on the install site; size confirmed with STK-003 before rollout (BG-001 measures 80 % of 200 employees). |
| Duration | Bounded by the Transition 1 iteration; ends when the exit criteria below are met. |
| Feedback channel | Through HR outside the portal, as the scope statement already provides for clocking corrections; feedback is logged as findings or Change Requests by the role that owns the artifact concerned. |
| What the cohort exercises | All three areas: clock in and out including the browser-held retry, the news feed with its featured banner, the directory search and the category filter. |
| Exit criteria | Gate 2 checks pass on the install site; no Critical or Major finding open against the deployed behaviour; the audit trail shows the recorded rows of NFR-001 read directly from the database. |
| Rollout | The remaining employees are switched on by HR communication after the beta exit; adoption measured against BG-001 and reported in the Iteration Assessment. |

## Deployment Activities by Phase

| Phase | Deployment Manager at work | What happens |
|---|---|---|
| Inception | Yes | Mode, environments, topology sketch, constraints, risks, gates. |
| Elaboration | Yes | The topology is refined against the Software Architecture Document's Deployment View; the deployment unit, the configuration keys the application binds and both gate checklists carry the contract the Design Model and the Implementation Model fix (the four tables, the press key of R003, the FR-005 columns, the fail-fast configuration keys). No deployment is executed. |
| Construction | No — not at work this phase per the Iteration Plan | No deployment activity; the release baseline is built and tested by the Integrator's CI. |
| Transition | Yes | Packaging, the two gates, the beta programme, the Release Notes and their acceptance verdict. |

## Not in This Deployment

No Keycloak deployment, configuration or client provisioning (CON-003). No change to Active Directory (CON-002). No local copy, sync job, reconciliation screen or conflict resolution for employee data. No data migration. No cluster, replica or failover role (NFR-003). No external-facing endpoint (CON-007). No PWA, service worker, installable app or client cache of directory or news (offline behaviour is the browser-held clocking retry alone). No audit view screen (NFR-001). No training deliverable is planned in the Iteration Plan's phase profile; a request for one is a Change Request.
