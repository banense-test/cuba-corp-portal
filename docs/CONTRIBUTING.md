## Working with IARI

For how a change is requested, labelled and reviewed in this repository, this file holds over any other guide in it.

### 1. How a change is requested

Every change to this repository starts as an issue that is a change request: it carries `change-request` and states, in a sentence, what is wrong or what is wanted. A submitter declares the severity by consequence (`severity:blocker`, `severity:major`, `severity:minor`, `severity:trivial`); the Change Control Manager sets the priority by urgency and never derives it from the severity.

The Change Control Manager sets the state of the issue (`cr:new`, `cr:logged`, `cr:approved`, `cr:assigned`, `cr:complete`, `cr:rejected`, `cr:hold`, `cr:deferred-next-iteration`, `cr:deferred-next-release`) and its `assigned:<role-kebab>` label, which names the role that executes it. A change is executed only under an approved change request whose `assigned:` label names the executor. A change request carrying `impact:architectural` is parked under `needs-architect-review` until the Software Architect answers `architect:concurs` or `architect:rejects`.

Labels carry the meaning given in the table below and no other. A label written differently from that table reaches no role.

### 2. Labels

| Label | Means | Raised by | Read by |
|---|---|---|---|
| `change-request` | The issue is a change request. Every change request carries it. | Change Control Manager, Tester | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Reviewer, Test Manager, Tester, Change Control Manager, Software Architect |
| `cr:new` | State of a change request: new. | Change Control Manager | nobody |
| `cr:logged` | State of a change request: logged, waiting for triage and for the decision. | Change Control Manager, Tester | Change Control Manager |
| `cr:approved` | State of a change request: approved. The role its `assigned:` label names executes it. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer, Change Control Manager |
| `cr:assigned` | State of a change request: assigned. | Change Control Manager | nobody |
| `cr:complete` | State of a change request: complete. The correction is verified and the issue is closed. | Change Control Manager | nobody |
| `cr:rejected` | State of a change request: rejected. The issue is closed. | Change Control Manager | nobody |
| `cr:hold` | State of a change request: on hold. | Change Control Manager | nobody |
| `cr:deferred-next-iteration` | State of a change request: deferred to the next iteration. | Change Control Manager | nobody |
| `cr:deferred-next-release` | State of a change request: deferred to the next release. The issue is closed. | Change Control Manager | nobody |
| `assigned:<role-kebab>` | The role that executes an approved change request, its name in kebab-case. | Change Control Manager | Capsule Designer, Database Designer, Designer, Implementer, Process Engineer |
| `severity:blocker` | Fatal: the product, its build or its integration cannot be used. | Tester, Integrator, Change Control Manager | Configuration Manager, Integrator |
| `severity:major` | A major function is not performed. | Tester, Integrator, Change Control Manager | nobody |
| `severity:minor` | The function works; a minor annoyance. | Tester, Configuration Manager, Change Control Manager | nobody |
| `severity:trivial` | Cosmetic: no function is affected. | Tester, Change Control Manager | nobody |
| `priority:critical` | Urgent (resolve immediately). Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:high` | High. Holds the release. | Change Control Manager | Change Control Manager, Reviewer, Tester |
| `priority:medium` | Normal. Does not hold the release. | Change Control Manager | Change Control Manager |
| `priority:low` | Low. Does not hold the release. | Change Control Manager | Change Control Manager |
| `nature:defect` | Nature of the change: a defect. | Tester, Configuration Manager, Integrator, Change Control Manager, IARI | Reviewer, Test Manager, Tester, Implementer |
| `nature:enhancement` | Nature of the change: an enhancement. | Integrator, Change Control Manager | nobody |
| `nature:new-feature` | Nature of the change: a new feature. | Change Control Manager | nobody |
| `nature:refactoring` | Nature of the change: a refactoring. | Change Control Manager | nobody |
| `impact:architectural` | Impact of the change: architectural. The Software Architect decides on it before it is approved. | Change Control Manager | Change Control Manager |
| `impact:local` | Impact of the change: local. | Change Control Manager | nobody |
| `impact:cross-cutting` | Impact of the change: cross-cutting. | Change Control Manager | nobody |
| `needs-architect-review` | The change request is parked until the Software Architect decides on it. | Change Control Manager | Software Architect, Change Control Manager |
| `architect:concurs` | The Software Architect concurs with the change request parked for its decision. | Software Architect | Change Control Manager |
| `architect:rejects` | The Software Architect rejects the change request parked for its decision. | Software Architect | Change Control Manager |
| `ready-for-review` | On a branch: its work is handed off for code review. | Implementer | Code Reviewer, Integrator |
| `handoff:release-notes` | The issue is the release summary of an iteration, handed off for the Release Notes. | Integrator | Deployment Manager |
| `iteration-close` | The issue is the closing summary of an iteration. | Integrator | nobody |
| `naming-violation` | A branch name breaks the naming convention. | Configuration Manager | nobody |
| `integration-regression` | A merge left the integration line or the default branch red. | Integrator | nobody |
| `integration-blocked` | A pull request the Integrator could not merge. | Integrator | nobody |
| `missing-dependency` | An artifact the integration depends on is missing. | Integrator | nobody |
| `production-break` | A merged hotfix broke the default branch after the merge. | Integrator | nobody |
| `self-audit` | IARI's self-audit found that a role broke a process invariant. | IARI | IARI |
| `process-defect` | A defect of the process: a role broke one of its invariants. | IARI | nobody |

### 3. Branching and deployment

Branch naming, the integration line, baselines and tags are set in `docs/BRANCHING_STRATEGY.md`, owned by the Configuration Manager. How a build reaches the estate Infrastructure operates is set in `docs/DEPLOYMENT_STRATEGY.md`, owned by the Deployment Manager.

An Implementer hands a branch off for code review with `ready-for-review`, which the Code Reviewer and the Integrator read. A branch whose name breaks the naming convention is labelled `naming-violation` by the Configuration Manager. A merge that leaves the integration line or the default branch red is labelled `integration-regression` by the Integrator.

### 4. Code and test conventions

Each convention below is stated by the source named beside it — the Software Architecture Document section, the Design Model section or the declared constraint. Where no source establishes a convention, it is not stated here.

- **Platform.** A .NET application on `net10.0` — the enterprise version policy pin, anchored in the Software Architecture Document §Implementation View — with Razor Pages and no SPA (`docs/inputs/employee-portal-design.html`; CON-005). Target browsers: current versions of Chrome and Edge (CON-015).
- **Version stack.** `net10.0` governs `nuget`; PostgreSQL 18 major pinned, patch floats (NFR-004); Npgsql 11.0.0 for data access, `System.DirectoryServices.Protocols` 11.0.1 for LDAP and `Microsoft.AspNetCore.Authentication.OpenIdConnect` 10.0.16 for OIDC, all resolved for `net10.0` (Software Architecture Document §Implementation View). The `Microsoft.Extensions.*` abstractions arrive with Npgsql and are not referenced separately (Software Architecture Document §Implementation View). A package not in that table is added by change request.
- **Project layout.** One project per subsystem under `src/` and one test project per subsystem under `tests/`, as the Software Architecture Document §Implementation View maps them: `CubaCorpPortal` (COMP-001), `CubaCorpPortal.Clocking`, `.News`, `.Directory`, `.Audit`, `.Platform`. A dependency runs to an interface, never to another project's implementation.
- **Solution file.** The repository carries a committed `CubaCorpPortal.sln`, and it is inert: `.github/workflows/ci.yml` deletes it and regenerates it at every run from every `*.csproj` under `src/` and `tests/` (`rm -f CubaCorpPortal.sln CubaCorpPortal.slnx`, then `dotnet new sln -n CubaCorpPortal`). No project has to be registered in the committed file, and a stale copy cannot fail the build — the solution `dotnet restore` and `dotnet build` run against is the one regenerated in the same run (Software Architecture Document §Implementation View).
- **Persistence.** PostgreSQL 18 through Npgsql with explicit parameterised SQL — no object-relational mapper sits over the four stored records; `CubaCorpPortal.Platform` is the only project that references Npgsql and the LDAP client (`System.DirectoryServices.Protocols`), so no subsystem opens its own connection and none reaches Active Directory behind the Directory boundary (Software Architecture Document §Design Mechanisms and §Implementation View).
- **Mechanism entry points.** Every store access goes through `IPortalStore`, every clocking write through `IClockDay`, every audited write through `IAuditedWrite.append`; a path that opens a connection or writes directly bypasses the mechanism and is a design defect (Software Architecture Document §Design Mechanisms). A caller outside a subsystem reaches it through the interface it offers and no other member of it (Design Model §Interface Contracts).
- **Schema and invariants.** The four tables `TBL-001`–`TBL-004`, their constraints and their indexes — under the physical table and column names the Design Model §Persistent Data Classes gives — are that section's; a migration is forward-only. `V001__baseline.sql` creates the baseline and a later change is `V002__<slug>.sql`, applied in filename order, every statement guarded so a re-run leaves the schema unchanged, the whole script in one transaction, each paired with a `V002__<slug>.rollback.sql`; no ledger table is created and the applied state lives in the deployment runbook (Design Model §Persistent Data Classes). Every declared invariant is a constraint or an index of the store — `ux_clocking_press` on (ad_user_id, work_date, press_id), the two day-pair partial unique indexes `ux_clocking_day_open` and `ux_clocking_day_complete` scoped to `source = 'Employee'`, `ux_news_featured` over `is_featured` — and never a check-then-write in the caller (Software Architecture Document §Logical View; Design Model §Persistent Data Classes).
- **Audited writes.** Every audited write — news publish, edit, unpublish, feature; worker-category assign or clear; clocking correction or insertion — goes through `IAuditedWrite.append` inside the caller's open transaction, so the write and its audit row commit or neither does; no interceptor, no queue, no trigger (Software Architecture Document §Design Mechanisms; NFR-001).
- **Clocking.** A clocking row is appended, never updated and never deleted (CON-010); the recorded time is the server's UTC time at the first accepted request, never a browser-supplied time, and a replayed press carries the same `pressId` (Software Architecture Document §Design Mechanisms). The press path makes no hop to Active Directory: the session already carries the `sAMAccountName` (Software Architecture Document §Size and Performance; CON-008).
- **Client state.** The only state the browser holds is a failed clocking press, for up to 5 minutes: one `pressId` generated per press and replayed unchanged until it is delivered or the five minutes elapse. No service worker, no PWA, no installable app, no client cache of the directory or of the news (Software Architecture Document §Deployment View and §Design Mechanisms; CON-002).
- **Clocking report contract.** The eight columns of FR-005 in that order, the Europe/Madrid month boundary, `ClockOut` and `HoursWorked` empty — never a zero — when the clock-out is missing, `HoursWorked` computed from the recorded instants and not from the minute-rounded display values (FR-005; Software Architecture Document §Use-Case View). Both ways in — the clocking report screen and the HR-only `[Export CSV (HR)]` control in the header of the SCR-02 clocking-history card — call `IMonthReport.exportCsv(month)` on COMP-003: one implementation, one contract, no second export path (Software Architecture Document §Use-Case View and §Logical View).
- **Directory.** The six identity fields are read live from Active Directory over LDAP in one projected, paged, server-side-filtered query per search; no local copy, no cache, no write-back; an attribute AD holds empty is shown empty (CON-002; Software Architecture Document §Design Mechanisms).
- **Person data.** The portal stores AD user id → worker category and nothing else about a person (CON-016). Worker category is descriptive only — a directory column and a CSV column, and it decides no access (CON-014).
- **Identity and authorization.** The actor's identity and HR group membership are resolved once at OIDC sign-in (`ISessionIdentity`) and are never read from a request parameter; two levels only, from AD group membership (CON-003, CON-008, CON-011; Software Architecture Document §Design Mechanisms). The sidebar renders the HR entries for a member of the HR AD group only, and the controller checks the level again — a hidden entry is not a control (Software Architecture Document §Design Mechanisms; Design Model §Boundary Classes and Navigation Map).
- **Time.** Every date and instant comes through `ICorporateClock`: UTC at the store, Europe/Madrid at display and at the export month boundary; no class calls a date function or a timezone conversion directly (CON-004; Software Architecture Document §Design Mechanisms).
- **Worker categories.** The closed list Full-time, Part-time, Contractor, Intern — in the type and in a store constraint, not a lookup table, not configuration; a worker may have none and no default value is invented (CON-001, CON-009).
- **News.** No delete path exists — unpublishing sets the state and keeps the record (CON-012); at most one item is featured, held by a store index, and the flag is never set by a rule (CON-013, FR-010).
- **UI visual layer.** `docs/inputs/employee-portal-design.html` is authoritative — layout, components, states, palette, typography and the three views. A departure from it is a change request carrying `impact:architectural`. The UI language is English. The screens, the navigation topology and the UI patterns follow the Design Model §Boundary Classes and Navigation Map.
- **Web surface.** A controller resolves state and delegates every rule to the subsystem interface it calls; no rule is re-implemented in the web surface (Software Architecture Document §Logical View). Dependencies named in the Design Model are injected, never constructed (Design Model §Design Overview).
- **Tests.** One test project per subsystem under `tests/`; an integration test against PostgreSQL 18 asserts each declared invariant — a replayed press yields one row (R003), an audited write yields its audit row (R005), the FR-005 export contract including the empty-not-zero rule (R004), and the live LDAP read inside the three-second page load (R001, R006) (Software Architecture Document §Quality and §Implementation View).
- **Code style and CI.** `.editorconfig` carries the code-style configuration and `.github/workflows/` the CI configuration; both are owned by the Integrator.

### 5. What a review checks

- The change is the one the approved change request asked for, and the `assigned:` label names the role that executed it.
- The branch is named per `docs/BRANCHING_STRATEGY.md` and carries `ready-for-review` at hand-off.
- A change carrying `impact:architectural` has the Software Architect's `architect:concurs` before it is approved.
- Code follows the conventions in part 4: the design input for the UI visual layer, the closed worker-category list, UTC storage with Europe/Madrid display, read-only AD fields, the project layout and the version stack.
- An invariant the change touches is enforced by the store, not by a check in the caller; a clocking row is appended and never updated or deleted; no delete path exists on a news item.
- A schema change follows the migration convention of part 4: forward-only, every statement guarded so a re-run leaves the schema unchanged, one transaction, paired with its rollback file.
- No class opens its own connection or writes outside the mechanism: every store access through `IPortalStore`, every clocking write through `IClockDay`, every audited write through `IAuditedWrite` in the caller's transaction; no controller holds a rule of its own.
- An audited write the change adds or touches goes through `IAuditedWrite` in the caller's transaction, so the write and its audit row commit or neither does.
- The audit trail of NFR-001 is written for every audited action the change touches: news publication, edit and unpublish, and worker-category change (author plus timestamp); clocking correction and insertion (who, when, previous value, free-text reason).
- No identity is taken from a request parameter, and no access decision reads the worker category.
- No project is registered in `CubaCorpPortal.sln`: the CI regenerates the solution from every `*.csproj` under `src/` and `tests/` at every run.
- The FR-005 export stays one contract: both controls call `IMonthReport.exportCsv(month)`; no second export path is added.
- The clocking press path makes no hop to Active Directory: the clocking takes the `sAMAccountName` from the session.
- The change does not cut or defer declared scope.

A review that finds a defect records a finding against the artifact it concerns; the lens that raised the finding closes it, and the artifact's owner reworks it in its next turn.
