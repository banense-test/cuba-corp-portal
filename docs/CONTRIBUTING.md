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

Each convention below is stated by the source named beside it; where no source establishes a convention, it is not stated here yet — the architecture sets it in Elaboration and its owner writes it into this file.

- **Platform.** A .NET application on `net10.0`, Razor Pages, no SPA (`docs/inputs/employee-portal-design.html`; CON-005). Target browsers: current versions of Chrome and Edge (CON-015).
- **UI visual layer.** `docs/inputs/employee-portal-design.html` is authoritative — layout, components, states, palette, typography and the three views. A departure from it is a change request carrying `impact:architectural`. The UI language is English.
- **Time.** Clockings are stored in UTC and displayed in Europe/Madrid (CON-004). The CSV export uses Europe/Madrid local time, ISO 8601 dates and 24-hour `HH:mm` times (FR-005).
- **Worker categories.** The closed list Full-time, Part-time, Contractor, Intern — not configurable, no fifth value without a change request (CON-001).
- **Employee identity.** The identifier written to the CSV export is the AD `sAMAccountName`, read from the authenticated session and written as-is (CON-008).
- **Employee fields.** Name, job title, department, office, email and extension are read from Active Directory over LDAP and are read-only in the portal — no edit form, no local copy (CON-002). Worker category is stored as a link, AD user id to category (CON-016).
- **Code style and CI.** `.editorconfig` carries the code-style configuration and `.github/workflows/` the CI configuration; both are owned by the Integrator.

### 5. What a review checks

- The change is the one the approved change request asked for, and the `assigned:` label names the role that executed it.
- The branch is named per `docs/BRANCHING_STRATEGY.md` and carries `ready-for-review` at hand-off.
- A change carrying `impact:architectural` has the Software Architect's `architect:concurs` before it is approved.
- Code follows the conventions in part 4: the design input for the UI visual layer, the closed worker-category list, UTC storage with Europe/Madrid display, read-only AD fields.
- The audit trail of NFR-001 is written for every audited action the change touches: news publication, edit and unpublish, and worker-category change (author plus timestamp); clocking correction and insertion (who, when, previous value, free-text reason).
- The change does not cut or defer declared scope.

A review that finds a defect records a finding against the artifact it concerns; the lens that raised the finding closes it, and the artifact's owner reworks it in its next turn.
