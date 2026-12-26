## Document Control
- Phase: Elaboration
- Status: Draft
- Milestone Target: end of Elaboration — not yet achieved

## Boundary Classes and Navigation Map
The user-interface realization of the Use-Case Model: the screens of the portal, the boundary and controller classes that own them, the navigation topology that connects them, the wireframes the Implementer builds from, and the UI patterns every screen follows. The visual layer is governed by the mandatory design input `docs/inputs/employee-portal-design.html` — layout, components, states, palette, typography, the three views and the HR Administrator actions. A departure from it is a Change Request with `impact:architectural`.

Everything in this section is derived from the Use-Case Model's **UI interaction flows** subsection and from CON-011 (two authorization levels), CON-013 (one featured item), CON-015 (current Chrome and Edge) and NFR-002 (3 s page load, 1 s clocking press).

Controller and boundary classes declared here carry `CLS-NNN` identifiers from the same series the Designer uses; the Designer continues the sequence from the next free number.

### Navigation Topology

A state machine over the six screens and the three dialogs. Every transition carries the user action that fires it and, where a condition decides it, the guard in brackets. No screen exists for permissions, for audit or for a news archive — none is in scope (CON-011, NFR-001, CON-012).

```plantuml
@startuml
title Navigation Topology - Cuba Corp Portal: every screen, every transition and its guard
hide empty description
skinparam state {
  BackgroundColor #FFFFFF
  BorderColor #1E7FB5
}

[*] --> SIGNIN
state "SCR-SIGNIN\nKeycloak OIDC sign-in (CON-003)" as SIGNIN
state "SCR-01 Home" as S1
state "SCR-02 Clocking history" as S2
state "SCR-03 News" as S3
state "SCR-04 Directory\n(in-scope state: category management,\nHR AD group only)" as S4
state "SCR-05 Publish news" as S5
state "SCR-06 Clocking report" as S6
state "D-EDIT Edit news form" as DEDIT
state "D-UNPUB Unpublish confirmation" as DUNPUB
state "D-DAY Day correction panel" as DDAY
state "END Session ended" as END

SIGNIN --> S1 : [session established]
SIGNIN --> END : [authentication refused]

S1 --> S2 : sidebar [Clock In/Out]
S1 --> S3 : sidebar [News] / [View all news]
S1 --> S4 : sidebar [Directory]
S1 --> S4 : sidebar [Worker categories]\n[actor in HR AD group] - opens the\ncategory-management state of SCR-04
S1 --> S5 : sidebar [Publish news]\n[actor in HR AD group]
S1 --> S6 : sidebar [Clocking report]\n[actor in HR AD group]

S2 --> S1 : sidebar [Home]
S2 --> S3 : sidebar [News]
S2 --> S4 : sidebar [Directory]

S3 --> S1 : sidebar [Home]
S3 --> S2 : sidebar [Clock In/Out]
S3 --> S4 : sidebar [Directory]
S4 --> S1 : sidebar [Home]
S4 --> S2 : sidebar [Clock In/Out]
S4 --> S3 : sidebar [News]

S3 --> DEDIT : [HR AD group] [Edit] on a published item
DEDIT --> S3 : [Save changes: required fields present]\n/ [Cancel]
DEDIT --> DEDIT : [Save: a required field is empty]\nrefusal shown, nothing written

S3 --> DUNPUB : [HR AD group] [Unpublish] on a published item
DUNPUB --> S3 : [Unpublish confirmed] / [Cancel]

S6 --> DDAY : [HR AD group] [Correct day]
DDAY --> S6 : [Save correction: reason given and\nday shape valid] / [Cancel]
DDAY --> DDAY : [Save: reason blank or day shape broken]\nrefusal shown, nothing written

S5 --> S3 : [Publish: required fields present]\n/ [Cancel]
S5 --> S5 : [Publish: title, body, date or\ncategory missing] refusal shown

S6 --> S1 : sidebar [Home]
S6 --> S2 : sidebar [Clock In/Out]
S6 --> S3 : sidebar [News]

note right of S1
  In-screen state, no transition of its own:
  the clocking card renders [Clock In] (accent) when no pair
  is open today, [Clock Out] (danger) when one is, and no
  button at all when a pair is completed (CON-006).
end note

note bottom of S3
  In-screen states: featured banner rendered / not rendered
  (CON-013); category chip All, General, HR, IT, Events;
  "no news matches the filter" (UC-005 A2);
  "the news cannot be read now" (UC-005 EX2).
  No archive screen exists.
end note

note bottom of S4
  In-screen states: person cards for the matches;
  "no employee matches" (UC-010 A1);
  "the directory cannot be read now" (UC-010 A2);
  the [Worker category] control on a card opens for a
  member of the HR AD group only (UC-011).
  The HR sidebar entry [Worker categories] opens this same
  screen in its category-management state - FR-002 puts the
  assignment on the directory screen itself, so there is no
  separate category screen.
end note

note bottom of S6
  In-screen states: the month table with one line per
  employee per day holding a clocking; "the export could
  not be produced" (UC-003 A3).
end note

note bottom of END
  Two ways to reach it: [Sign out] on the topbar of any
  screen, and the session expiring - which returns every
  screen to SCR-SIGNIN, not here.
  There is no screen for permissions, for audit or for a
  news archive; none is in scope (CON-011, NFR-001, CON-012).
end note

S1 --> SIGNIN : [session expired] - from every screen
S3 --> SIGNIN : [session expired]
S1 --> END : [Sign out]
@enduml
```

**Reachability check.** Every screen is reachable from SCR-01 Home in one transition or one action; SCR-05 and SCR-06 are reachable only under the HR AD group guard (CON-011). No screen is a dead end: every screen carries the shell, and the shell carries the sidebar. The three dialogs are reachable only from the screen that owns them and return to it on both the confirm and the cancel path — no dialog is reachable directly from navigation.

**Sidebar entries are not screens.** The design input's sidebar carries seven entries, four of them employee-level and three HR-level. They map onto six screens: `Home` → SCR-01, `Clock In/Out` → SCR-02, `News` → SCR-03, `Directory` → SCR-04, `Publish news` → SCR-05, `Clocking report` → SCR-06, and `Worker categories` → SCR-04 in its category-management state, because FR-002 puts the assignment on the directory screen itself. No separate category screen exists.

**Screens and the use cases that render on them**

| Screen | Use cases | Boundary class | Controller |
|---|---|---|---|
| SCR-SIGNIN | every use case, as a precondition (CON-003) | Keycloak-hosted, not a portal screen | CLS-018 SessionController |
| SCR-01 Home | UC-001, the featured banner of UC-005 | CLS-001 HomePage | CLS-012 ClockingController |
| SCR-02 Clocking history | UC-002 | CLS-002 ClockingHistoryPage | CLS-013 ClockingHistoryController |
| SCR-03 News | UC-005; HR actions of UC-007, UC-008, UC-009 | CLS-003 NewsPage, CLS-010, CLS-009 | CLS-014 NewsController, CLS-016 PublishNewsController |
| SCR-04 Directory | UC-010; HR action of UC-011 | CLS-004 DirectoryPage | CLS-015 DirectoryController |
| SCR-05 Publish news | UC-006 | CLS-005 PublishNewsPage | CLS-016 PublishNewsController |
| SCR-06 Clocking report | UC-003; HR action of UC-004 | CLS-006 ClockingReportPage, CLS-008 | CLS-017 ClockingReportController |

### Boundary classes and their controllers

One boundary class per screen of the design input, plus the shared shell, the three dialogs and the one refusal message every screen reuses. One controller per screen group; a controller resolves state and delegates every rule to the subsystem the Software Architecture Document assigns it — no rule is re-implemented in the user-interface layer.

```plantuml
@startuml
title Boundary and controller classes - the portal's screens and the controls each one exposes

hide empty members
skinparam classAttributeIconSize 0
skinparam packageStyle rectangle

package "Boundary classes - one per screen of the design input (CON-015: current Chrome and Edge)" {

  class "CLS-001 HomePage" as B1 <<boundary>> {
    renders = greeting, date, clocking card,
               featured banner, "View all news"
    controls = [Clock In] / [Clock Out]
               (state-dependent, FR-007)
    realizes = UC-001
  }

  class "CLS-002 ClockingHistoryPage" as B2 <<boundary>> {
    renders = current month table
    controls = none - read only
    realizes = UC-002
  }

  class "CLS-003 NewsPage" as B3 <<boundary>> {
    renders = featured banner, newest-first list
    controls = category chips
               [Edit] / [Unpublish] / featured flag
               (HR AD group only)
    realizes = UC-005, UC-007, UC-008, UC-009
  }

  class "CLS-004 DirectoryPage" as B4 <<boundary>> {
    renders = search row, person cards
    controls = [Search]
               [Worker category] (HR AD group only)
    realizes = UC-010, UC-011
  }

  class "CLS-005 PublishNewsPage" as B5 <<boundary>> {
    renders = Title, Body, Date, Category select,
              featured checkbox
    controls = [Publish] / [Cancel]
    realizes = UC-006
  }

  class "CLS-006 ClockingReportPage" as B6 <<boundary>> {
    renders = month selector, month table
    controls = [Export CSV]
               [Correct day] (HR AD group only)
    realizes = UC-003, UC-004
  }
}

package "Shared boundary parts and dialogs" {
  class "CLS-007 PortalShell" as B7 <<boundary>> {
    renders = topbar (identity chip, [Sign out]),
              sidebar, content area
    controls = four employee nav entries always;
               three HR nav entries for the
               HR AD group only
  }
  class "CLS-008 DayCorrectionPanel" as B8 <<boundary>> {
    controls = Clock In, Clock Out, reason,
               [Save correction] / [Cancel]
    realizes = UC-004
  }
  class "CLS-009 UnpublishDialog" as B9 <<boundary>> {
    controls = [Unpublish] / [Cancel]
    realizes = UC-008
  }
  class "CLS-010 EditNewsForm" as B10 <<boundary>> {
    controls = prefilled Title, Body, Date,
               Category, featured flag,
               [Save changes] / [Cancel]
    realizes = UC-007
  }
  class "CLS-011 RefusalMessage" as B11 <<boundary>> {
    renders = what is missing or refused,
              and why - never a silent failure
  }
}

package "Controllers - one per screen group, holding no rule of its own" {
  class "CLS-012 ClockingController" as C1 <<controller>> {
    realizes = UC-001
  }
  class "CLS-013 ClockingHistoryController" as C2 <<controller>> {
    realizes = UC-002
  }
  class "CLS-014 NewsController" as C3 <<controller>> {
    realizes = UC-005
  }
  class "CLS-015 DirectoryController" as C4 <<controller>> {
    realizes = UC-010
  }
  class "CLS-016 PublishNewsController" as C5 <<controller>> {
    realizes = UC-006, UC-007, UC-008, UC-009
  }
  class "CLS-017 ClockingReportController" as C6 <<controller>> {
    realizes = UC-003, UC-004
  }
  class "CLS-018 SessionController" as C7 <<controller>> {
    realizes = the session precondition
               of every use case (CON-003)
  }
}

B7 --> B1
B7 --> B2
B7 --> B3
B7 --> B4
B7 --> B5
B7 --> B6

B3 --> B10
B3 --> B9
B6 --> B8
B11 ..> B1
B11 ..> B5
B11 ..> B8
B11 ..> B10

B1 --> C1
B2 --> C2
B3 --> C3
B3 --> C5
B4 --> C4
B5 --> C5
B6 --> C6
B7 --> C7

note bottom of B7
  The shell is the only place the two authorization levels (CON-011)
  are visible: an HR entry is rendered only for a member of the HR
  AD group. Hiding an entry is not the check - the controller checks
  again, because a hidden entry is not a control.
end note

note bottom of B11
  Every refusal and every degraded state the use cases declare has a
  rendered message: the required field (UC-006 A1, UC-007 A1), the
  reason required (UC-004 A1), the day shape (UC-004 A2), "no employee
  matches" (UC-010 A1), "the directory cannot be read now" (UC-010
  A2), "the news cannot be read now" (UC-005 EX2), "the export could
  not be produced" (UC-003 A3), "the month has no clockings"
  (UC-002 A1), "no news matches the filter" (UC-005 A2).
end note

note bottom of C7
  The session controller resolves the actor's identity and their HR
  group membership from the authenticated session (CON-003, CON-008).
  No screen and no controller accepts an employee identifier from a
  request parameter.
end note
@enduml
```

### Wireframes — the primary screens

Salt wireframes for the six screens and the day correction panel, matching the design input's layout. The Implementer builds from these; the palette, typography and spacing tokens are the design input's and are not repeated here.

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [Clocking report]
      [Worker categories]
    } |
    {
      "Good morning, Miguel"
      "Monday, June 22 - 08:14 - Corporate network"
      .
      { "Today's clocking" | "(*) Present since 08:02" }
      {
         "08:14" | [Clock Out]
      }
      "Clock-in recorded today at 08:02. Press Clock Out when your shift ends."
      "The record is immediate (< 1 s) and is audited with your username and the exact time."
      .
      { "Featured" | "" }
      {
        { "HR" | "**New summer schedule starting July 1**" | "Compressed hours 7:00-15:00 Monday to Friday." }
      }
      [View all news ->]
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [**Clock In/Out**]
      [News]
      [Directory]
    } |
    {
      "My clocking history - June 2026"
      .
      {
        # | Date | Clock In | Clock Out | Hours | Status
        | Mon Jun 22 | 08:02 | -- | -- | In progress
        | Fri Jun 19 | 07:58 | 17:03 | 9.08 | Complete
        | Thu Jun 18 | 08:10 | 17:00 | 8.83 | Complete
        | Wed Jun 17 | 08:05 | 16:58 | 8.88 | Complete
      }
      .
      "No correction action exists here. To fix a day, ask HR."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [**News**]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [Clocking report]
    } |
    {
      { HR | **New summer schedule starting July 1** | "Compressed hours 7:00-15:00 Monday to Friday." }
      .
      "News and announcements"
      { [**All**] | [General] | [HR] | [IT] | [Events] }
      .
      { HR - Jun 20, 2026 - by Laura Gomez | **New summer schedule starting July 1**
        Compressed hours 7:00-15:00 Monday to Friday during July and August. }
      .
      { IT - Jun 18, 2026 - by IT Support | **Corporate email migration on Saturday**
        Email service will be unavailable on Saturday from 8:00 to 12:00. }
      .
      { Events - Jun 15, 2026 - by Laura Gomez | **Open house - Havana office**
        We hold our annual open house on Friday the 27th. }
      .
      "HR only:  [Edit]  [Unpublish]  [ ] Featured on the home banner"
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "MT  Miguel Torres - Engineering - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [**Directory**]
    } |
    {
      "Employee directory"
      { "Search by name..." | [^All departments^] | [^All offices^] | [^All categories^] | [Search] }
      .
      {
        { **LG  Laura Gomez** - HR Director
          Department : HR
          Office     : Havana
          Email      : l.gomez@cubacorp.cu
          Extension  : 1201
          Category   : Full-time
          [Worker category]
        } | {
          **MT  Miguel Torres** - Software Engineer
          Department : Engineering
          Office     : Havana
          Email      : m.torres@cubacorp.cu
          Extension  : 1450
          Category   : --
          [Worker category]
        } | {
          **AR  Ana Ramirez** - IT Analyst
          Department : IT
          Office     : Santiago
          Email      : a.ramirez@cubacorp.cu
          Extension  : 2310
          Category   : Contractor
          [Worker category]
        }
      }
      .
      "Corporate data only. Name, job title, department, office, email and extension are read from Active Directory - read only, never edited here. Worker category is the one field the portal owns; HR assigns or clears it from this screen."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [**Publish news**]
      [Clocking report]
      [Worker categories]
    } |
    {
      "Publish news"
      .
      { Title    | "New summer schedule starting July 1                " }
      { Date     | "2026-06-20                                       " }
      { Category | [^HR                ^] }
      { Body     |
        "Compressed hours 7:00-15:00 Monday to Friday during
        July and August. Each office will announce its own
        exceptions.                                          "
      }
      { | [X] Featured on the home banner }
      .
      { "Ticking this clears the featured flag on the item
        currently on the home banner." | [Cancel] | [Publish] }
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    {
      [Home]
      [Clock In/Out]
      [News]
      [Directory]
      .
      --
      "HR ADMINISTRATOR"
      [Publish news]
      [**Clocking report**]
      [Worker categories]
    } |
    {
      "Clocking report"  { [^June 2026^] | [Export CSV] }
      .
      {
        # | Employee | Date | Clock In | Clock Out | Hours | Corrected | |
        | m.torres | Mon Jun 22 | 08:02 | -- | -- | N | [Correct day]
        | m.torres | Fri Jun 19 | 07:58 | 17:03 | 9.08 | N |
        | a.ramirez | Fri Jun 19 | 09:00 | 17:30 | 8.50 | Y |
        | l.gomez | Thu Jun 18 | 08:10 | 17:00 | 8.83 | N |
      }
      .
      "One line per employee per day that has at least one clocking. Days with no clockings produce no line."
      "Export covers the calendar month, Europe/Madrid: EmployeeId, FullName, WorkerCategory, Date, ClockIn, ClockOut, HoursWorked, Corrected."
      "A missing clock-out exports ClockOut and HoursWorked EMPTY - never a zero."
    }
  }
}
@endsalt
```

```plantuml
@startsalt
{
  {* Employee Portal - Cuba Corp | "LG  Laura Gomez - HR - Havana" | [Sign out] }
  {
    "Correct or insert a clocking - Miguel Torres - Mon Jun 22"
    .
    {
      "Recorded as it stands"
      { Date | Mon Jun 22 }
      { Clock In | 08:02 }
      { Clock Out | -- }
      .
      "Corrected or inserted values"
      { Clock In  | "08:02      " }
      { Clock Out | "17:00      " }
      { Reason    | "                                        " }
      { | "Required. Free text." }
      .
      { [Cancel] | [Save correction] }
      .
      "The original record is never overwritten and never deleted - the correction appends."
    }
  }
}
@endsalt
```

### UI Patterns — the conventions every screen follows

Published once, for the Designer detailing the view classes, the Implementer building the screens and the Technical Writer documenting them. A new screen or control that departs from a pattern here is a Change Request to the mandatory design input.

| Pattern | Rule | Source |
|---|---|---|
| One shell, one navigation | Topbar (product name, identity chip, `Sign out`) + sidebar + content area on every screen. The sidebar is the only navigation; there is no breadcrumb and no back button in the content area. | design input |
| Two-level visibility | The sidebar exposes the four employee entries to everyone; the three HR entries render only for a member of the HR AD group. Hiding an entry is not the check — the controller checks again. | CON-011 |
| One primary action per screen | Each screen carries at most one primary button. Home's primary is the clocking button; the publish form's is `Publish`; the day panel's is `Save correction`. | design input, FR-007 |
| State-dependent primary control | The clocking button renders `Clock In` (accent green) when no pair is open today, `Clock Out` (danger red) when one is, and no button at all when a pair is completed. Its state is read from the recorded day, never from the browser's clock. | FR-007, CON-006 |
| Confirmation over confirmation page | A successful write closes the form or panel and shows the result in place — no separate success page, no modal success box. Only a destructive-looking act (unpublish) asks first. | design input, UC-001, UC-008 |
| Refusal in place | A refused write leaves the form open and states, next to the field or above the actions, what is missing or refused and why. Nothing is written and nothing silently fails. | UC-004 A1, UC-004 A2, UC-006 A1, UC-007 A1 |
| Empty means unknown, not zero | A missing clock-out renders as a dash on screen and as an empty field in the export — never `0` and never `00:00`. A worker with no category renders as a dash. | FR-005, CON-009 |
| Read-only fields look read-only | The six AD-sourced fields render as text, not as disabled inputs: no field chrome, no edit form, no save action on the card. A disabled input invites the user to look for the way to enable it. | CON-002 |
| One banner, one featured item | The featured banner renders at the top of the news view and on Home only when exactly one item is featured; with none featured the space is not rendered at all — no empty placeholder. | CON-013 |
| Filter chips, not a query builder | News filtering is a row of chips — `All`, `General`, `HR`, `IT`, `Events` — with the active one highlighted. No drop-down, no date range, no sort control. | design input, FR-008 |
| Tables read as lists, not grids | One row per calendar day (clocking history) or per employee per day (clocking report). No inline editing; the correction action opens the day panel. | design input, FR-005 |
| Time presentation | `HH:mm` 24-hour, Europe/Madrid, no seconds. The running clock on Home is Europe/Madrid. The export keeps the same formats. | CON-004, FR-005 |
| Dates in the interface | Human-readable (`Mon Jun 22`) on screen; ISO 8601 (`2026-06-22`) in the export and in the news date field. | design input, FR-005 |
| Identity is never an input | The actor's identity and HR group membership come from the authenticated session. No screen or controller takes an employee identifier from a query parameter or a form field. | CON-003, CON-008, CON-011 |
| No silent partial answer | Where a source cannot be read (AD, the store), the screen states it and shows no rows — a partial list is never presented as the answer. | UC-010 A2, UC-005 EX2, UC-002 EX1 |
| Accessibility | AA contrast, visible focus, targets at least 40 px, keyboard-only usable — as the design input declares. The clocking button is a single large target; every chip, card action and dialog button is keyboard reachable; focus is never trapped outside a dialog. | design input, CON-015 |
| Target browsers | Current Chrome and Edge on the corporate network; responsive web only, no native app. | CON-015 |
| UI language | English, as the design input declares. | design input |

**Controls the interface does not have.** Each absence is a declared constraint — an implementer who adds one breaches the requirement: no edit form or save action on the directory fields (CON-002); no self-service correction action for the employee (FR-009); no delete, archive or restore on a news item (CON-012); no second featured item and no automatic feature rule (CON-013, FR-010); no draft or save-draft state on a news item (FR-003); no audit view screen (NFR-001); no permission or role administration screen (CON-011); no day with no clocking shown as an absence or a zero (FR-005); no news archive screen and no paging of one (FR-008).

### Usability criteria these screens are built against

Each criterion is measurable and is checked against the screen named. Where the declared scope states no threshold, the criterion says so and no figure is invented.

| Criterion | Target | Where it is checked | Source |
|---|---|---|---|
| Clocking press completes | Under 1 second, press to confirmation shown | SCR-01, the clocking card | NFR-002 |
| Page load, every screen | Under 3 seconds, browser request to displayed and usable | each of the six screens | NFR-002 |
| A clocking is reachable without hunting | One press from the first screen after sign-in — the clocking card is on Home, the landing screen | SCR-01 | FR-007, design input |
| A mistake in a day has a visible route | No correction control exists on SCR-02; the employee is told to ask HR | SCR-02 | FR-009 |
| The featured banner is unambiguous | At most one banner rendered; none rendered when no item is featured | SCR-01, SCR-03 | CON-013 |
| Every refusal is explained | A refused write states what is missing and writes nothing | SCR-05, SCR-06, D-DAY, D-EDIT | UC-004 A1, UC-006 A1, UC-007 A1 |
| Empty is distinguishable from zero | A missing clock-out renders as a dash and exports empty | SCR-02, SCR-06, the CSV | FR-005 |
| Directory data is visibly read-only | No input element on any AD-sourced field; no save action on a card for them | SCR-04 | CON-002 |
| Keyboard-only operation | Every control reachable and operable from the keyboard, focus visible throughout | all six screens | design input, CON-015 |
| Contrast | AA contrast on text, chips, status tags and the two clocking button states | all six screens | design input |
| Target size | Interactive targets at least 40 px | all six screens | design input |

No task-completion time, error-rate ceiling, learning-curve maximum or usability-test population is declared in the declared scope, and none is invented here. No accessibility standard beyond the design input's own AA / visible-focus / 40 px / keyboard-only statement is declared.

## Traceability
| Element | Traces From | Link Type | Traces To |
|---|---|---|---|
| CLS-001 | UC-001, FR-007 | Realizes | — |
| CLS-002 | UC-002, FR-004 | Realizes | — |
| CLS-003 | UC-005, FR-008 | Realizes | — |
| CLS-004 | UC-010, FR-006 | Realizes | — |
| CLS-005 | UC-006, FR-011 | Realizes | — |
| CLS-006 | UC-003, FR-005 | Realizes | — |
| CLS-007 | UC-001, CON-011 | Realizes | — |
| CLS-008 | UC-004, FR-009 | Realizes | — |
| CLS-009 | UC-008, FR-001 | Realizes | — |
| CLS-010 | UC-007, FR-003 | Realizes | — |
| CLS-011 | UC-004, UC-005, UC-006, UC-007, UC-010 | Realizes | — |
| CLS-012 | UC-001 | Realizes | — |
| CLS-013 | UC-002 | Realizes | — |
| CLS-014 | UC-005, UC-009 | Realizes | — |
| CLS-015 | UC-010, UC-011 | Realizes | — |
| CLS-016 | UC-006, UC-007, UC-008, UC-009 | Realizes | — |
| CLS-017 | UC-003, UC-004 | Realizes | — |
| CLS-018 | CON-003, CON-011 | Realizes | — |
| ACL-001 | UC-001 | Realizes | — |
| ACL-002 | UC-001, UC-004 | Realizes | — |
| ACL-003 | UC-001, UC-002, UC-004 | Realizes | — |
| ACL-004 | UC-001, UC-004 | Realizes | — |
| ACL-005 | UC-001 | Realizes | — |
| ACL-006 | UC-003 | Realizes | — |
| ACL-007 | UC-003 | Realizes | — |
| ACL-008 | UC-003 | Realizes | — |
| ACL-009 | UC-003 | Realizes | — |
| ACL-010 | UC-010 | Realizes | — |
| ACL-011 | UC-010 | Realizes | — |
| ACL-012 | UC-010 | Realizes | — |
| ACL-013 | UC-011 | Realizes | — |
| ACL-014 | UC-010, UC-011, UC-003 | Realizes | — |
| ACL-015 | CON-003, CON-011 | Derives | — |
| ACL-016 | UC-010, UC-003 | Realizes | — |
| ACL-017 | CON-004 | Derives | — |
| ACL-018 | CON-003, CON-008, CON-011 | Derives | — |
| ACL-019 | NFR-001, CON-010 | Derives | — |
