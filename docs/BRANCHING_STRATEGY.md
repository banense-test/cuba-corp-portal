## Branching strategy — Cuba Corp Portal

Owner: Configuration Manager. Branch naming, the integration line, baselines and tags are set here; how a build reaches the estate Infrastructure operates is set in `docs/DEPLOYMENT_STRATEGY.md`.

This file is configuration-as-code: it states conventions and policies and never configuration status — CI state, build result or commit sha is read from the tools.

### 1. Configuration item identification

```plantuml
@startuml
title Cuba Corp Portal - configuration item identification: what a configuration item is, and the identity it carries

hide empty members

package "Code and tests - identified by file path" {
  class "src/<project>/**\nCubaCorp.Portal.Web, .Clocking, .News,\n.Directory, .Audit, .Platform" as SRC <<CI>>
  class "tests/<project>/**" as TST <<CI>>
}

package "Repository configuration - identified by file path" {
  class ".github/workflows/ci.yml" as CIF <<CI>>
  class ".editorconfig" as EDC <<CI>>
  class "docs/CONTRIBUTING.md" as CON <<CI>>
  class "docs/BRANCHING_STRATEGY.md" as BR <<CI>>
  class "docs/DEPLOYMENT_STRATEGY.md" as DEP <<CI>>
  class "docs/inputs/employee-portal-design.html" as DES <<CI>>
}

package "RUP artifacts - identified by canonical artifact name" {
  class "Vision, Use-Case Model, Supplementary Specification,\nSAD, Design Model, Test Case, Risk List, ..." as ART <<CI>>
}

package "History - the identity the tools return" {
  class "merge commit sha on main" as SHA <<CI>>
  class "baseline-<phase>-<L><n>-v{x}" as TAG <<baseline>>
  class "Issue #N - change request" as ISS <<CI>>
  class "release - the deployment unit" as REL <<CI>>
}

SRC --> SHA : committed
TST --> SHA : committed
ART --> SHA : written by upsert_artifact
TAG --> SHA : a tag names one merge commit of main
REL --> TAG : a release is created on a baseline tag
ISS --> SHA : the change request that authorised the work

note bottom of ART
  An artifact is never identified by a file path and never
  committed with scm_commit_files: it is written with
  upsert_artifact under its canonical name.
end note

note bottom of BR
  This file is the branching strategy itself: config-as-code,
  committed direct to main, no pull request. Conventions and
  policies only - never configuration status.
end note

note bottom of TAG
  Tag naming: phase in {elaboration, construction, transition},
  letter E or C or T before n, n integer within the phase,
  x integer starting at 1.
end note

note bottom of CIF
  An inert path is not a configuration item: the file whose
  directory name begins with a space - .github/workflows/ci.yml
  with a leading space in its directory name. No workflow reads
  it, no role edits it, it is outside the build tree and no
  branch names it. It is a recorded fact of the repository
  (Issue #12), never a naming violation.
end note
@enduml
```

| Configuration item | Identity | Who writes it |
|---|---|---|
| Source code under `src/` — one project per subsystem of the SAD Logical View: `CubaCorp.Portal.Web`, `.Clocking`, `.News`, `.Directory`, `.Audit`, `.Platform` | File path on a branch | Implementer, via `scm_push_code` |
| Tests under `tests/` | File path on a branch | Implementer, via `scm_push_code` |
| `.github/workflows/ci.yml`, `.editorconfig` | File path on `main` | Integrator, via `scm_commit_files` |
| `docs/CONTRIBUTING.md` | File path on `main` | Process Engineer |
| `docs/BRANCHING_STRATEGY.md` | File path on `main` | Configuration Manager — this file |
| `docs/DEPLOYMENT_STRATEGY.md` | File path on `main` | Deployment Manager |
| `docs/inputs/employee-portal-design.html` | File path — stakeholder input, authoritative for the UI visual layer and never edited by a project role | Stakeholder |
| RUP artifacts (Vision, Use-Case Model, Supplementary Specification, SAD, Design Model, Test Case, Risk List, Iteration Plan, Development Case, Test Evaluation Summary, Review Record, Iteration Assessment) | Canonical artifact name, written with `upsert_artifact` — never a file path, never committed with `scm_commit_files` | The owning role of each artifact |
| An inert path — no workflow reads it and no branch name names it (definition in §5) | Not a configuration item: no identity is assigned to it | Nobody — a fact of the repository, never a naming violation |
| A baseline | Tag name `baseline-<phase>-<L><n>-v{x}` on one merge commit of `main` | Integrator |
| A change | Issue `#N` carrying `change-request` | Any submitter; state machine owned by the Change Control Manager |
| A deployment unit of a Transition iteration | Release created on the release baseline tag | Configuration Manager |

An identifier of a declared input family (`FR-`, `NFR-`, `STK-`, `AC-`, `CON-`, `BG-`, `R`) is copied from the declared scope and never minted by a role; every other element identifier (`UC-`, `COMP-`, `CLS-`, `TBL-`, `TC-`) is minted by its authority role only.

### 2. Branch topology

```plantuml
@startuml
skinparam componentStyle rectangle
title Cuba Corp Portal - branch topology: main, the iteration workspaces, the mechanism / feature branches, the Transition hotfixes

package "Stable line" {
  component "main" as MAIN <<branch>>
}

package "Integration workspaces - only the Integrator merges into these" {
  component "iteration/E{n}" as IE <<branch>>
  component "iteration/C{n}" as IC <<branch>>
}

package "Work branches" {
  component "feature/E{n}-{risk-id}[-{mechanism}]" as FE <<branch>>
  component "feature/C{n}-{uc-id}-{subject}" as FC <<branch>>
  component "chore/{subject}" as CH <<branch>>
}

package "Transition" {
  component "hotfix/T{n}-{subject}" as HF <<branch>>
}

MAIN --> IE : Integrator opens iteration/E{n}
IE --> FE : cut from iteration/E{n}
FE --> IE : Code Reviewer APPROVED - Integrator merges
IE --> MAIN : iteration-close PR, Software Architect APPROVED + CI green - Integrator merges at the iteration end and tags baseline-elaboration-E{n}-v{x}

MAIN --> IC : Integrator opens iteration/C{n}
IC --> FC : cut from iteration/C{n}
FC --> IC : Code Reviewer APPROVED - Integrator merges
IC --> MAIN : close PR APPROVED + CI green - merge at the iteration end - baseline-construction-C{n}-v{x}

MAIN --> HF : hotfix cut from main
HF --> MAIN : APPROVED - Integrator merges - baseline-transition-T{n}-v{x}
MAIN --> CH : repository maintenance
CH --> MAIN : Integrator merges

note right of MAIN
  Only the Integrator writes main and iteration/*.
  No release/* branch, no develop branch, no poc/* branch
  and no samples/poc/ directory: the Elaboration prototype
  is the real mechanism, built in src/ and kept.
  A baseline tag names a merge commit of main and nothing else.
end note

note bottom of IE
  At most one approved branch merged at a time, CI green after
  every merge. Competing candidates for one mechanism: the
  Software Architect selects the winner and the Integrator
  closes the loser PR - no branch is merged twice.
end note
@enduml
```

| Branch pattern | Cut from | Merged into by | Purpose |
|---|---|---|---|
| `main` | — | Integrator only | Stable line. Every baseline tag names a commit of `main`. |
| `iteration/E{n}` | `main` | Integrator (from `feature/E*`), then the Integrator opens `iteration/E{n} → main` at the iteration close | Elaboration integration workspace for iteration *n* |
| `iteration/C{n}` | `main` | Integrator (from `feature/C*`), then opens `iteration/C{n} → main` at the iteration close | Construction integration workspace for iteration *n* |
| `feature/E{n}-{risk-id}[-{mechanism}]` | `iteration/E{n}` | Integrator, when the Code Reviewer has APPROVED | Elaboration **evolutionary architectural mechanism** — the real mechanism in `src/`, not throwaway sample code |
| `feature/C{n}-{uc-id}-{subject}` | `iteration/C{n}` | Integrator, when the Code Reviewer has APPROVED | Construction UC realization |
| `hotfix/T{n}-{subject}` | `main` | Integrator, when REVIEWED (express review) | Transition hotfix |
| `chore/{subject}` | `main` | Integrator | Non-functional repository maintenance — this file, CI configuration |

#### Inception

Documentation and configuration only — no product code (Development Case §4). The artifacts of the phase and the repository documents are committed; the repository's CI configuration and the implementation baseline are the Integrator's. **No baseline is created in Inception**: the architecture is not stable yet, and the first baseline is tagged at the close of Elaboration iteration 1.

#### Elaboration — the evolutionary architectural mechanism

The architectural prototype is evolutionary: it becomes the Construction baseline, not throwaway code. A technical risk (R001 – R007 in the Risk List) is retired by analysis, recorded by the Software Architect as a process fact, or by building the **real** mechanism in `src/` on a `feature/E{n}-{risk-id}[-{mechanism}]` branch cut from `iteration/E{n}`.

- The Code Reviewer opens and reviews each mechanism PR, whose base is `iteration/E{n}`, at production standard.
- The Integrator merges the APPROVED mechanism into `iteration/E{n}`.
- Where the Architect records competing `candidates`, the Architect selects the winner and the Integrator closes the loser's PR — the loser branch is never merged.
- At the iteration close the Integrator opens `iteration/E{n} → main`. Once the Software Architect APPROVES it, the Integrator merges it **at the iteration's end** and tags the baseline.
- There is **no** `samples/poc/` directory and **no** ephemeral `poc/*` branch anywhere in this repository.

#### Construction — feature branches

UC realizations on `feature/C{n}-{uc-id}-{subject}` cut from `iteration/C{n}`. The Code Reviewer reviews; the Integrator merges APPROVED work into `iteration/C{n}` and opens `iteration/C{n} → main` at each iteration's close; once the Software Architect approves it, the Integrator merges it at the iteration's end and tags the baseline.

#### Transition — hotfixes

`hotfix/T{n}-{subject}` cut from `main`, express review. The Integrator merges to `main` and tags the release baseline; the Configuration Manager creates the release on that tag.

### 3. Naming conventions

| Kind | Canonical pattern | Conforming | Non-conforming |
|---|---|---|---|
| Elaboration mechanism branch | `feature/E{n}-{risk-id}[-{mechanism}]` | `feature/E1-R003-clocking-retry` | `poc-clock`, `feature/e1_r003` |
| Construction feature branch | `feature/C{n}-{uc-id}-{subject}` | `feature/C1-uc001-clock-in` | `fix-stuff-john`, `feature/login` |
| Elaboration workspace | `iteration/E{n}` | `iteration/E1` | `iter-e1`, `sprint-1` |
| Construction workspace | `iteration/C{n}` | `iteration/C2` | `integration` |
| Transition hotfix | `hotfix/T{n}-{subject}` | `hotfix/T1-export-boundary` | `hotfix-now` |
| Repository maintenance | `chore/{subject}` | `chore/branching-strategy` | `misc`, `tmp` |
| Baseline tag | `baseline-<phase>-<L><n>-v{x}` | `baseline-construction-C2-v1` | `v1.2-final-final-FIXED` |

Rules the patterns carry:

- `{n}` is an integer, the iteration number **within its phase**, counting from 1. `E1` and `C1` are two different iterations of two different phases; the number never restarts mid-phase and never repeats.
- `{L}` is the single letter of the phase: `E` for elaboration, `C` for construction, `T` for transition. The phase word in the tag is written in full: `elaboration`, `construction`, `transition`.
- `{x}` is an integer starting at `1`; it grows **only** on a re-baseline after an explicit rollback of the baseline it replaces.
- `{risk-id}` is the risk identifier as the Risk List registers it (`R001` … `R007`), never a composed handle. `{uc-id}` is the use-case identifier as the Use-Case Model registers it (`UC-001` …), written in lower case in the branch name.
- `{subject}` is lower-case kebab-case, short, and names the change in a word.
- Branch prefixes in use: `feature/`, `iteration/`, `hotfix/`, `chore/`. Any branch outside these families is a naming violation.

### 4. Baseline identification and pedigree

```plantuml
@startuml
title Cuba Corp Portal - baseline pedigree: one baseline per iteration, tagged by the Integrator at the iteration end

[*] --> Open
state "Iteration in progress\niteration/E{n} or iteration/C{n} open, approved work merged into it" as Open
Open --> ClosePROpen : Integrator opens iteration/<letter><n> -> main at the iteration close
state "Iteration-close PR open\nstays open during the iteration - its normal state" as ClosePROpen
ClosePROpen --> ClosePROpen : a finding returns the work to its owner\nno baseline is held or blocked on it
ClosePROpen --> Approved : Software Architect APPROVED and CI green
state "Approved + CI green\nsame commit of the close PR" as Approved
Approved --> ClosePROpen : CI red - the iteration takes the work back
Approved --> Merged : Integrator merges at the iteration end
state "Merge commit on main" as Merged
Merged --> Tagged : Integrator tags baseline-<phase>-<L><n>-v{x}
state "Baseline tag on the merge commit\nbaseline-elaboration-E{n}-v{x}\nbaseline-construction-C{n}-v{x}\nbaseline-transition-T{n}-v{x}" as Tagged
Tagged --> [*]
Tagged --> Rebased : explicit rollback, then a re-baseline
state "Re-baseline\nx becomes x+1 on the same phase and iteration" as Rebased
Rebased --> Tagged

note right of Open
  No baseline exists mid-iteration. The Inception phase creates
  no baseline: the architecture is not stable yet.
end note

note bottom of Tagged
  {x} starts at 1 and grows only on a re-baseline after an
  explicit rollback. A second tag on the same phase and
  iteration without a rollback is not a v2 - it is a
  naming-violation issue.
end note
@enduml
```

| Baseline tag | Names | Created when |
|---|---|---|
| `baseline-elaboration-E{n}-v{x}` | The Elaboration architecture baseline of iteration *n* | The Integrator tags the merge commit of the APPROVED, CI-green `iteration/E{n} → main` close PR, at the iteration's end |
| `baseline-construction-C{n}-v{x}` | The Construction iteration baseline of iteration *n* | The Integrator tags the merge commit of the APPROVED, CI-green `iteration/C{n} → main` close PR, at the iteration's end |
| `baseline-transition-T{n}-v{x}` | The Transition release baseline of release *n* | The Integrator tags the merge commit of the APPROVED `hotfix/T{n}-*` merge, at the release's end |

A baseline is defensible exactly when all four hold, and the tag name says which phase and iteration it closes:

1. It names **one merge commit of `main`** — never a branch head, never a commit on a work branch.
2. That merge commit is the one of an **iteration-close PR** the Software Architect has **APPROVED**.
3. That commit is **CI-green**.
4. It is written **at the iteration's end**, by the **Integrator**, and by no other role.

No baseline is created mid-iteration. A re-baseline of the same phase and iteration bumps `{x}` and follows an explicit rollback recorded as a change request.

### 5. Configuration management policies

```plantuml
@startuml
title Cuba Corp Portal - configuration audit: naming sweep and the escalation it produces

start
:Configuration Manager sweeps the branches and tags of the repository;
if (a branch or tag name conforms to the scheme?) then (yes)
  :no action - it is identified for dashboards and for the Integrator;
else (no)
  :scm_create_issue with labels severity:minor + nature:defect + naming-violation;
  :the issue states the offending name and the conforming name it should have;
  :the branch is NOT renamed and NOT deleted by the Configuration Manager;
  :the Change Control Manager triages it like any other change request;
endif
if (the sweep finds an inert path - a path outside the build tree that no workflow reads?) then (yes)
  :no issue is filed - an inert path is a recorded fact of the repository, never a naming violation;
  :no role edits or deletes it;
else (no)
endif
note right
  An inert path - recorded in section 1 - is the file whose directory name
  begins with a space. It is outside the build tree, no workflow reads it,
  no branch name names it, and no role edits or deletes it.
end note
if (an iteration-close PR is still open during the iteration?) then (yes)
  :no issue is filed - an open close PR is the normal state;
  :the Integrator merges it at the iteration end;
else (no)
endif
:status stays in the tools - branch, PR, tag and issue graph;
note right
  No status document is written and no "baseline blocked" issue
  is ever filed. Dashboards query the graph directly.
end note
stop
@enduml
```

Cross-phase invariants, which hold in every phase of this project:

| Invariant | Rule |
|---|---|
| Write authority on the stable lines | Only the Integrator writes `main` and `iteration/*`. No other role pushes or merges there. |
| Hand-off label | `ready-for-review` is the Implementer → Code Reviewer hand-off on a branch. A branch without it is not reviewed. |
| Review chain | Code Reviewer per feature branch; Software Architect per iteration-close PR. The Configuration Manager reads that chain to report configuration status and never holds a merge on it. |
| Baseline authority | Only the Integrator writes a `baseline-*` tag, and only on the merge commit of an APPROVED, CI-green iteration-close PR. |
| One approved branch at a time | The Integrator merges one APPROVED branch into an integration workspace, then confirms CI green before the next merge. |
| Docs are commits, code is PRs | Repository documentation — this file, `docs/CONTRIBUTING.md`, `docs/DEPLOYMENT_STRATEGY.md` — and CI configuration are committed direct to `main` by their owning role: no PR, no review label. Source code and tests reach `main` only through the branch and review chain above. |
| No mid-iteration baseline | Baselines are created at iteration ends only. A partially integrated workspace is never tagged. |
| Naming violations are escalated, never auto-renamed | A branch or tag outside the scheme of §3 is raised as an issue carrying `severity:minor` + `nature:defect` + `naming-violation`. The branch is not renamed or deleted by the Configuration Manager. |
| An inert path is a recorded fact, never a naming violation | A path outside the build tree that no workflow reads and no branch name names — recorded in §1 — raises no `naming-violation` issue and no issue of any other kind. No role edits or deletes it. |
| Change control is the Change Control Manager's | The state machine of a change request (`cr:new` → `cr:approved` → `cr:complete`) and the approval decisions are the Change Control Manager's; the Configuration Manager consumes their outcome via the branches and PRs they authorise. |
| Status is read, never written down | Progress, aging, distribution and trends are queried by dashboards directly from the branch, PR, tag and issue graph. No status report is upserted as an artifact, and no configuration status (CI state, build result, sha) is written into this file. |
| Audit lives in the tools | The configuration audit is the CI status of a branch, the branch protection on `main` and `iteration/*`, and the Integrator's tag message. No audit findings document is produced. |
| The release is created from a baseline | In Transition the deployment unit of an iteration is the SCM release the Configuration Manager creates on the release baseline the Integrator tagged in it, with the Release Notes the Deployment Manager wrote. No release baseline, no release. |

#### Branch lifecycle

1. The Integrator opens `iteration/E{n}` or `iteration/C{n}` from `main`.
2. An Implementer cuts a work branch from that workspace per the naming scheme of §3, pushes to it, and labels it `ready-for-review`.
3. The Code Reviewer reviews the PR with base `iteration/<letter><n>` and APPROVES.
4. The Integrator merges the APPROVED branch into the workspace and confirms CI green.
5. At the iteration close the Integrator opens `iteration/<letter><n> → main`. That PR stays open during the iteration; it is merged at the iteration's end once the Software Architect APPROVES it and CI is green.
6. The Integrator tags the merge commit with the baseline tag of §4.

A work branch is deleted after its merge. A workspace branch is deleted after its close PR is merged and its baseline is tagged.

#### Change control touchpoints

| Event | Branch/PR outcome |
|---|---|
| A change request approved by the Change Control Manager with `assigned:<role>` | The assigned role executes it on a conforming branch; the branch name carries the `{uc-id}` or `{risk-id}` the change request names |
| A change request carrying `impact:architectural` | Parks under `needs-architect-review`; no branch is cut for it until the Software Architect answers `architect:concurs` |
| A change request rejected, on hold or deferred | No branch exists for it |
| A finding returned by a review lens | The work returns to its owner on the same branch; no issue is filed for a finding, and no baseline is held on it |
