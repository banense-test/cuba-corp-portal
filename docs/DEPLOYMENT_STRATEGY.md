# Cuba Corp Portal — Deployment Strategy

## Document Control

- Phase: Inception
- Status: Draft
- Milestone Target: LCO (end of Inception) — not yet achieved
- Owner: Deployment Manager
- Governs: how a build leaves the repository and reaches the internal Windows Server estate Infrastructure operates (CON-005)

This is the repository document the Development Case names as the Deployment Manager's (`docs/DEPLOYMENT_STRATEGY.md`). It states the deployment mode, the target environments, the initial topology, the constraints and risks the deployment carries, and the two acceptance gates. It is refined against the Software Architecture Document's Deployment View in Elaboration. Release Notes, packaging and the release itself enter at Transition (DC §5.1).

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
| Scope is fixed by the declared constraints | No feature flags, no tenant configuration, no deployment switches beyond the three configuration values named in the Bill of Materials. |
| No distribution and no update service | No auto-update, no telemetry, no remote management endpoint is designed (CON-007 keeps the portal inside the corporate network). |

## Target Environments

No per-office environment exists: the three offices are network locations on the corporate network, and all share one Europe/Madrid timezone (CON-004). There is no separate staging tier, no cloud environment and no second instance — availability is the business window Monday–Friday 07:00–19:00 on one application node (NFR-003, CON-005).

| Environment | What it is | Operated by | Role in the deployment |
|---|---|---|---|
| Build environment | The Integrator's CI, `.github/workflows/ci.yml`, on Windows runners — the build and test jobs | Integrator | Produces the build of a tagged baseline; nothing is deployed here. Evidence of the build for the current baseline: run 51852932669 on `main`. |
| Development site | A portal instance (application + database) on the estate | Infrastructure (STK-004) | Where the install and the acceptance checks are proven first — **Gate 1**. |
| Install site | The portal instance the employees use, on the same estate | Infrastructure (STK-004) | Where the acceptance checks are re-run as formalities — **Gate 2**; the user community is switched on here. |

Host assignment for the development site (which server, which database name, which service account) is Infrastructure's, confirmed at the Gate 1 install; it does not change this strategy.

## Deployment Unit and Packaging

The deployment unit is the **SCM release**: the release baseline tag (per `docs/BRANCHING_STRATEGY.md`) together with the Release build produced from it — versioned, tagged, traceable. Its notes are the Release Notes, drafted at Transition.

Bill of materials of one release:

| Item | Content | Built or owned by |
|---|---|---|
| Application build | The `net10.0` Release build of the solution under `src/` | Integrator's CI |
| Portal schema | The PostgreSQL 18 schema script (clocking, audit, news, worker-category link) | Database Designer, in Elaboration / Construction |
| Portal configuration | Three values and no more: the PostgreSQL 18 connection string, the LDAP endpoint for the read-only directory query, the already-registered Keycloak OIDC client credential (CON-003) | Infrastructure supplies; the OIDC credential is with the development team |
| Installation checklist | The Gate 1 and Gate 2 checks of this document | Deployment Manager |
| Release Notes | Features delivered, known issues, acceptance verdict | Deployment Manager, at Transition |
| Operations guide | How the running portal is operated and watched | Technical Writer, at Construction |

Nothing else is in the release. Not packaged, not shipped, not installed: a realm or client provisioning for Keycloak, any change to Active Directory, any local copy of employee data (CON-002, CON-016), any service worker or PWA asset (the offline behaviour is the browser-held clocking retry only), and any audit view screen (NFR-001 — the trail is read directly from the database).

**No data migration is designed.** There is nothing to migrate into the portal: the portal records clockings from first use, the directory is read live from Active Directory (CON-002), the worker category starts empty (CON-009), and BG-003 asks only that Excel stops being used for *new* clockings. No import path, no Excel conversion and no back-fill is in the release.

## Initial Deployment Topology

```plantuml
@startuml
skinparam componentStyle rectangle
title Deployment strategy - initial topology: what the deployment places on each node, and the paths between them

node "Corporate network - the only reachable surface (CON-007)" as NET {

  node "Employee workstation - 3 offices (STK-002)" as WS {
    artifact "Portal pages\nRazor Pages, current Chrome / Edge (CON-015)" as PAGES
    artifact "Retry buffer\nbrowser-held failed press, up to 5 minutes" as RBUF
  }

  node "Internal Windows Server estate - operated by Infrastructure (STK-004)" as ESTATE {
    node "Application host - Windows Server (CON-005)" as APPHOST {
      artifact "Cuba Corp Portal\nnet10.0 Release build" as APP
      artifact "Portal configuration\nPostgreSQL connection, LDAP endpoint, OIDC credential" as CFG
    }
    node "Database node - same estate (NFR-004)" as DBHOST {
      database "PostgreSQL 18\nmajor pinned, patch floats" as DB
      artifact "Portal schema\nclocking, audit, news, category link" as SCHEMA
    }
  }
}

cloud "Keycloak - OIDC provider (CON-003)\noperated by Infrastructure, not deployed here" as KC
cloud "Active Directory - LDAP (CON-002)\noperated by Infrastructure, not deployed here" as AD

WS --> APPHOST : HTTPS, corporate network\npage load, clocking press, CSV export
APP --> DB : Npgsql 11.0.0, inside the estate\nno second hop to AD on the press path
APP --> KC : OIDC authorization code
APP --> AD : LDAPS read-only\nno write-back
CFG ..> APP : read at start-up
SCHEMA ..> DB : created at install
RBUF ..> APP : replays the same pressId

note right of KC
  Not part of this deployment: no realm, no client
  provisioning, no hosting (CON-003). The client is
  already registered and its credential is with the
  development team, so sign-in is testable from day one.
end note
note bottom of APPHOST
  One application instance. No cluster, no replica,
  no second node: availability is the business window
  Monday-Friday 07:00-19:00 (NFR-003). The three offices
  are network locations, not deployment nodes (CON-004).
end note
@enduml
```

| Node | What is deployed on it | Operated by | Constraint |
|---|---|---|---|
| Employee workstation | Nothing is installed: the portal is served as pages to current Chrome or Edge; the browser holds only a failed clocking press for up to 5 minutes | The employee | CON-015, CON-007 |
| Application host | The single Cuba Corp Portal application instance and its configuration | Infrastructure (STK-004) | CON-005 |
| Database node | PostgreSQL 18 and the portal schema; installed by Infrastructure on the same estate | Infrastructure (STK-004) | NFR-004 |
| Keycloak | Existing OIDC provider, federated to Active Directory, already in place | Infrastructure — outside this deployment | CON-003 |
| Active Directory | The directory the portal reads over LDAP; read-only | Infrastructure — outside this deployment | CON-002 |

Node count is fixed by the architecture: one application node, one database node, both on the estate, both inside the corporate network. No message broker, no background service, no queue and no per-office instance is deployed — none is declared.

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

Every exposure below is scored in the Risk List; this strategy raises no new risk and references the registered ones.

| Risk | Bearing on the deployment | How the deployment answer treats it |
|---|---|---|
| R001 (Significant) | The directory screen is only as complete as the AD attributes across the three offices. | The Gate 1 install runs the live LDAP read against the directory; a gap is an AD data question to Infrastructure, never a local copy (CON-002). |
| R002 (Moderate) | Adoption after the install site goes live — BG-001's 80 % of 200 employees in 3 months, BG-003. | The portal is usable for all three declared areas at first release; HR communicates the change. No forcing mechanism is invented and no Excel access is blocked. |
| R007 (Moderate) | The milestone and acceptance confirmations queue on the stakeholder, ceiling 14 days. | Gate 2's acceptance verdict is recorded in the Release Notes; queue time is measured apart from agent time. No calendar date is projected from an estimate. |
| Riskpolicy exclusions | Availability, configuration and ownership of Keycloak and Active Directory; delay of their human validation. | Not registered as risks: those systems are operated by Infrastructure, and the remedy if validation delays a milestone is another iteration. |

## Release Path and the Two Acceptance Gates

```plantuml
@startuml
title Release path - from the release baseline to the install site, two acceptance gates

start
:Configuration Manager cuts the release
on the release baseline tag;
:Integrator's CI builds and tests that baseline
(.github/workflows/ci.yml, build job and test job);
if (Gate 1 - development-site gate:\nCI build and every test project green?) then (no)
  :the release is not cut; the defect goes back
  as a Change Request or a finding;
  stop
else (yes)
  :package the Release build of the application
  and the portal schema;
endif
:Infrastructure installs PostgreSQL 18 on the estate (NFR-004)
and creates the portal database;
:Infrastructure installs the application build on the
application host and supplies its configuration;
if (Gate 2 - install-site gate:\nthe install checks of this document pass?) then (no)
  :remedy inside the same environment, then the check is re-run;
  stop
else (yes)
  :Release Notes record the acceptance verdict;
  :pilot cohort, then rollout to the user community (R002, BG-001);
endif
stop
@enduml
```

| Gate | Where | Checks | Failure handling |
|---|---|---|---|
| **Gate 1 — development site** | The development-site instance on the estate | The release baseline builds and every test project is green in `.github/workflows/ci.yml`; the application starts against PostgreSQL 18 with the supplied configuration; sign-in through the existing Keycloak returns an AD-authenticated session with its AD group level (CON-003, CON-011); the directory search returns entries over LDAP (R001); a clocking press records once and its replay records no second row (R003); the monthly CSV export of a calendar month carries FR-005's columns in order; an HR correction leaves its audit row (NFR-001); page load under 3 s and clocking under 1 s as measured end-to-end on the corporate network (NFR-002). | The defect goes back as a Change Request or a finding against the artifact that owns it; the release is not cut while a Gate 1 check fails. |
| **Gate 2 — install site** | The install-site instance on the estate | The same install checks re-run on the instance employees will use, as formalities: start-up, sign-in, directory read, one clocking recorded and its export row, the three views rendered in Chrome and Edge, availability inside the 07:00–19:00 window. | Remedy inside the same environment and re-run; the Release Notes carry the verdict. |

The two gates are distinct: Gate 1 proves the install and the behaviour on a site where a failure costs nothing; Gate 2 is the formal confirmation on the live site. The install on the estate is Infrastructure's operation (CON-005); the Deployment Manager supplies the checklist of the table above and records the verdict in the Release Notes.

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
| Inception | Yes | This document: mode, environments, initial topology, constraints, risks, gates. |
| Elaboration | Yes | The topology is refined against the SAD Deployment View; the two gate checklists are updated with the contract the Design Model fixes (FR-005 columns, R003 press key). No deployment is executed. |
| Construction | No — not at work this phase per the Iteration Plan | No deployment activity; the release baseline is built and tested by the Integrator's CI. |
| Transition | Yes | Packaging, the two gates, the beta programme, the Release Notes and their acceptance verdict. |

## Not in This Deployment

No Keycloak deployment, configuration or client provisioning (CON-003). No change to Active Directory (CON-002). No local copy, sync job, reconciliation screen or conflict resolution for employee data. No data migration. No cluster, replica or failover role (NFR-003). No external-facing endpoint (CON-007). No PWA, service worker, installable app or client cache of directory or news (offline behaviour is the browser-held clocking retry alone). No audit view screen (NFR-001). No training deliverable is planned in the Iteration Plan's phase profile; a request for one is a Change Request.
