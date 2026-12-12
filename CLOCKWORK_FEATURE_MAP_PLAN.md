# Clockwork Feature Map: Agent Plan

> **How to run:** open Claude Code in `ClockworkProject/` with effort set to max and say:
> `Read CLOCKWORK_FEATURE_MAP_PLAN.md and execute it. Resume from FeatureMap/PROGRESS.md if it exists.`
> The plan is resumable. Every phase writes to disk and updates `FeatureMap/PROGRESS.md`, so a usage limit,
> a crash or `/clear` loses nothing. Start a fresh session and give the same instruction.

---

## 0. Mission and ground rules

**Goal:** produce a complete, evidence-backed functional specification of Clockwork (TechnoPro), covering
*what it does* and not *how its code is written*, so that a new university scheduling and accommodation
system can be designed to match and improve on it.

**Not the goal:** writing the new app, choosing its tech stack, or copying Clockwork code.

Rules for the agent (follow them in every phase):

1. **Read-only on source.** Never modify, move or delete anything outside `FeatureMap/`. All output goes in
   `FeatureMap/`.
2. **Clean-room output.** Describe behaviour, rules, data and workflows in plain language. Do not paste
   decompiled method bodies into the spec. Short identifiers (class, method, enum, stored-procedure names)
   are fine as evidence references.
3. **Every claim needs evidence.** Each feature, rule or field gets a source reference
   (`Folder/Path/File.cs` → `Class.Method`). Tag every item:
   - `[CODE]` confirmed by reading code
   - `[INFERRED]` likely, based on names or structure but not traced
   - `[NEEDS-HUMAN]` has to be confirmed in the running app or with staff
4. **Search directly.** Use Grep/Glob/Read on the decompiled `.cs` files. Do not build a vector index.
5. **Write as you go.** Never hold more than one module's findings only in context. Write each module file
   as soon as it's done, then update `PROGRESS.md`.
6. **Ignore third-party assemblies** except to note which capability each one implies (see §1.2).
7. **Subagents:** for Phase 2, dispatch one general-purpose subagent per module (up to 3–4 in parallel),
   each given the module template in §3 and its folder list. Don't use read-only "Explore" agents for deep
   dives: they read excerpts, and this work needs full method bodies.
8. **Don't guess UI layout.** The decompiled web project contains only `.cs` code-behind and controllers. The
   `.aspx`/`.cshtml` markup and the JavaScript are **not** in the DLLs. Screen layouts must be marked
   `[NEEDS-HUMAN]` and go on the walkthrough checklist (Phase 5).
9. **Database objects are not in the code.** Stored procedures, views and table definitions live in the
   Clockwork SQL Server database. Record every name you see called (Phase 4) and generate read-only export
   queries for the human to run.
10. **An interface call is not the end of the trace.** When a module cites an interface, WCF contract, or
    manager/DAO abstraction as evidence (e.g. "calls `IUnivDataAccess.ExecuteNonQuery`", "goes through
    `ICases`"), that is not the end of the investigation — it only names where the behaviour starts. Find the
    concrete class that actually implements it and read that. Bugs live in implementations, not interfaces:
    see Phase 8 for the methodology and a worked example. Never assume an interface-level description is
    correct or complete just because it compiles a sentence like "calls X to do Y" — confirm `X` actually
    does `Y`.

---

## 1. Phase 1: Orientation and inventory  *(one session)*

### 1.1 Assembly map → `FeatureMap/00-assembly-map.md`
For every top-level folder in `ClockworkProject/`:
- Classify it as **first-party** (TechnoPro/Clockwork) or **third-party**.
- For first-party folders, give its layer, file count, namespace root, one-line purpose, and its
  first-party project references (from the `.csproj`).
- Draw a Mermaid dependency graph of the first-party assemblies only.

Known first-party candidates (verify, and add any that are missing):
`ClockWork*` (API, Controller, Logger, Modules, Web, WebAPI, WebAPIWeb, Server.*), `Common.*`,
`Databases`, `DynamicScreens`, `ReportFunctions`, `EmailClassLibrary`, `EncryptionClassLibrary`,
`ImportExportClassLibrary`, `UnivOleDb`, `AutoComboBox`, `WCFExtras*`, `skmValidators`.

Find out and record:
- **Which clients exist.** Is there a staff desktop client (WinForms: `DynamicScreens`, `Common.Display`,
  `Common.IDisplay`, `ClockWorkController`?) in addition to the web portal (`ClockWorkWeb`) and the Web API?
  Identify the entry points (`Main`, `Global.asax`/`MvcApplication`, `Startup`, service hosts).
- How client and server talk (WCF contracts in `ClockWorkServer.Contracts`, REST in `ClockWorkWebAPI`).
- The background job host (Hangfire, `Common.Core.Jobs`, `ClockWorkServerJob`, `ClockWorkDailyJob`).

### 1.2 Third-party capability list → section inside `00-assembly-map.md`
List each third-party library once, with the capability it implies, e.g.:
Telerik (rich web UI grids/scheduler), Spire.Doc/PDF/XLS (document generation and merge), MailBee (email),
Microsoft.Exchange.WebServices and Google.Apis.Calendar (calendar sync), Hangfire and NCrontab (scheduled jobs),
Novell LDAP / ADFS / CAS / SAML (authentication), Renci.SshNet and FTP (file transfer), BarcodeLib (barcodes/cards),
itextsharp (PDF), Oracle.* (Oracle data source), SpeechLib (text-to-speech?). Confirm each one by finding
where it's used.

### 1.3 Domain inventory → `FeatureMap/01-domain-inventory.md`
Enumerate the entity domains in `Common.Public/TechnoPro/Common/Public/Entities/` (about 90 subfolders, about
1,230 files) and the DTO domains in `ClockWorkServer.Contracts/.../DTO/` (about 1,870 files). For each domain:
file count, key entity names, and key enums. Then assign every domain to one module in the master list
below, and add modules if needed. **No domain may be left unassigned.**

### 1.4 Master module checklist → `FeatureMap/PROGRESS.md`
Create it with one row per module: `status (todo/in-progress/done/verified)`, `owner session`, `output file`,
`open questions`. Starting module list (refine it after 1.3):

| ID | Module | Entity/DTO domains (starting point) |
|---|---|---|
| M01 | People, accounts and identity | People, UserAccount, Membership, Login, Authentication, Cards, MergeDuplicates, MarkedForDeletion, ConfidentialityAgreement |
| M02 | Permissions and user settings | UserSettingsPermissions, SettingsPermissionsGeneral, Settings, MiscTableSettings |
| M03 | Intake, cases and student files | Intake, Cases, ActionPlan, StudentFiles, Files, FileStorage, DropBox, Azure, SummaryManagement, MonitoringLists |
| M04 | Accommodations and requests | Accommodations, StudentAccommodationRequests, Academic, web Areas `Loa` and `ExternalAccess` (ExtAccommodationSingleLetter) |
| M05 | Appointments core | Appointments, AppointmentsCalendar, AppointmentsList, AppointmentsRecurring, AppointmentsPointOfContact, AppointmentLog, AppointmentBookingStudent |
| M06 | Availability, rooms and resources | AvailabilitySchedule, AvailabilitySchedule2, Room, Timers |
| M07 | Workshops | AppointmentsWorkshops, web `user/workshop2` |
| M08 | Test/exam booking and proctoring | AppointmentsTestBooking, AppointmentsTestExamViews, Common.DAO.AutoTestBooking, web `user/test` |
| M09 | Reminders, notifications and alerts | AppointmentsReminder, Notifications, AlertTrigger, Communications |
| M10 | Calendar sync | AppointmentSync, GoogleSync, Common.Core.Exchange, Common.Core.GoogleCalendar |
| M11 | Courses, terms and registrations | LookupCourses, CourseRegistrations |
| M12 | Instructor portal | web `user/instructor`, `ctrls/Instructor`, Common.UI.Web.Instructors |
| M13 | Service providers (notetakers, tutors, interpreters) | ServiceProvider, ServiceProvidersOriginal, Notetaking, Tutoring, Common.UI.Web.Interpreters, Invoicing |
| M14 | Alternative format and inventory | AlternativeFormat, Inventory, web Area `AlternateFormat` |
| M15 | Veterans | Vets, Veteran, Common.UI.Web.Veterans |
| M16 | Forms, surveys and workflows | DynamicForms, CustomForms, OnlineForms, RequiredSessionForm, Surveys, Workflows, Tasks |
| M17 | Documents, templates and email | MailMergeEntities, Templates, TPMailMan, Emailing, Common.MergedDocument*, EmailClassLibrary |
| M18 | Reports engine and extensibility | Reports (`eFunctionType` steps), ReportFunctions, Common.Reports.*, DynamicCompile, Common.DynamicCompiler |
| M19 | Data sync and integration | DataSync, UnivDataAccess, Common.Core.FlatFileDataSync, FTP/SFTP, ImportExportClassLibrary, Common.Core.ClockWorkBridge |
| M20 | Jobs and scheduling engine | ClockWorkServerJob, ClockWorkDailyJob, Common.Core.Jobs, Hangfire |
| M21 | Audit, snapshots and data lifecycle | ClockWorkAudit, Snapshot, ClockWorkSnapshot, DataMigration, Legacy |
| M22 | Platform and administration | Startup, InstanceInfo, Updates, Licensing, Encryption, Caching, ConnectionString, Database, OperationContexts, PerformanceTesting, ClockWorkServerConnection, Common.Web.Deploy* |

**Phase 1 exit:** every first-party folder is classified, every domain is assigned, and `PROGRESS.md` exists.

---

## 2. Phase 2: Module deep dives  *(the long phase; one or more modules per session)*

Process modules in this order. Core scheduling comes first because everything else hangs off it:
M01 → M02 → M11 → M05 → M06 → M08 → M04 → M03 → M07 → M09 → M13 → M12 → M16 → M17 → M14 → M10 → M15 → M18 → M19 → M20 → M21 → M22.

For each module, trace **outside-in**:
1. **Contracts:** the WCF service interfaces/operations and Web API controllers for this domain. *Every
   operation is a candidate feature.*
2. **Entities and DTOs:** fields, types, required/optional, relationships.
3. **Enums:** every value, because enums encode statuses, types, state machines and option lists. Record them all.
4. **Business logic:** the manager/core/impl classes behind each operation. Validation rules, calculations
   (for example extra-time multipliers, conflict detection, capacity, deadlines), state transitions, side
   effects (emails, audit rows, sync).
5. **Data access:** the DAO methods and the stored procedure, view or SQL text each one calls. Add every name to
   `FeatureMap/db-objects-referenced.md` (module, DAO method, object name, read/write).
6. **UI entry points:** web pages/controls/controllers (`ClockWorkWeb/TechnoPro/ClockWorkWeb/user|staff|admin|Areas|ctrls`)
   and staff-client screens. Record which role reaches each one.
7. **Permissions:** which permission or setting gates each operation or screen.
8. **Settings/toggles:** configuration flags that change behaviour. Add them to `FeatureMap/settings-catalog.md`.
9. **Jobs/events:** anything this module schedules or reacts to.
10. **Integrations:** external systems touched.

Write `FeatureMap/modules/Mxx-<name>.md` using the template in §3, then set the module to `done` in `PROGRESS.md`.

**Feature IDs:** give every feature a stable ID `CW-<MODULE>-<NNN>` (for example `CW-M08-014`) so later
documents (requirements, backlog, tests) can trace back to it.

---

## 3. Module file template

```markdown
# Mxx: <Module name>
Status: done | Sources: <list of folders read> | Coverage: <n> of <n> service operations mapped

## Purpose
2–4 sentences: what this module does for which users.

## Actors and roles
Who uses it (student, instructor, staff, admin, tutor, notetaker, proctor, system/job) and what each one can do.

## Features
| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|

## Business rules
Numbered list. Each rule is testable ("A test booking cannot start before the class sitting unless …"), with evidence and tag.

## Data model
Per entity: field, type, meaning, required, notes. Mermaid ER diagram for this module.

## Statuses and state machines
Each enum, with all its values. For lifecycle enums, a Mermaid stateDiagram with the transitions that the code enforces.

## Workflows
Step-by-step flows for key journeys (Mermaid sequence or flowchart where it helps).

## Notifications and documents
Emails, letters, templates, reminders triggered by this module: trigger, recipient, content source.

## Permissions and settings
Gates and configuration flags that affect this module.

## Integrations and jobs

## DB objects referenced
(also appended to db-objects-referenced.md)

## UI entry points
Page/control/controller → role → purpose. Layout = [NEEDS-HUMAN].

## Open questions [NEEDS-HUMAN]

## Pain points and improvement ideas
Only what the code shows (e.g. N+1 calls, per-row round trips, hard-coded limits, missing validation). Label it as observation.
```

---

## 4. Phase 3: Cross-cutting concerns → `FeatureMap/cross-cutting/`

One file each, once the related modules are done:
- `auth.md`: every authentication mode (local, LDAP, ADFS, CAS, SAML, external access), how a session or role is
  established, and SSO configuration points.
- `permissions-model.md`: the full permission list, how permissions are assigned (user/group/role), and the
  enforcement points. Build a role × permission matrix.
- `settings-catalog.md`: every setting key, its default, the module(s) it affects, and what changes.
- `reports-engine.md`: report structure, variables, every `eFunctionType` step type and what it does, how
  "Execute C#" and SQL steps run, scheduling, output formats. *(Existing knowledge: report scripts use
  `namespace ClockWorkDynamicCSharp { public class CSharp { public ReportReturnValue CustomEntry(ReportParameters args) } }`.
  The native batch sync is `Data_Sync_Update_All_Students` / `ClockWorkServerBatchDataSyncJob`.)*
- `jobs.md`: every scheduled/background job: trigger, frequency, what it does, failure handling.
- `notifications.md`: a consolidated list of every email/SMS/letter the system can send.
- `integrations.md`: every external system: direction, protocol, data, frequency.
- `audit-and-retention.md`: what is audited, snapshots, merge duplicates, marked-for-deletion lifecycle.
- `multi-tenancy-and-deployment.md`: instances, licensing, updates and client updater, installation model.

---

## 5. Phase 4: Data model reconstruction → `FeatureMap/data-model/`

1. From `db-objects-referenced.md`, produce `export-queries.sql`. These are **read-only** T-SQL queries for the human
   to run against the Clockwork SQL Server database:
   - tables and columns (`INFORMATION_SCHEMA.COLUMNS`), keys and FKs (`sys.foreign_keys`), indexes
   - stored procedure, view and function definitions for every referenced object (`OBJECT_DEFINITION` / `sys.sql_modules`)
   - **usage signals:** row count per table and the most recent created/modified date where such columns exist.
     *This shows which features UVic actually uses.*
2. **Stop and ask the human to run the queries** and save the results to `FeatureMap/data-model/db-export/`.
   Carry on with other phases while waiting.
3. Once the exports exist: build a global ERD (Mermaid, split by module), map entity ↔ table, and flag any business
   logic that lives in stored procedures rather than C#. Fold those rules back into the module files.

---

## 6. Phase 5: UI and role journeys → `FeatureMap/ui/`

1. `screen-inventory.md`: every page, control, controller action and staff-client screen found in code, with
   role, module, feature IDs and the code-behind events it handles (buttons/actions).
2. `role-journeys.md`: end-to-end journeys per role (student requests accommodations → books an exam →
   receives a reminder; instructor uploads an exam and confirms its terms; staff runs scheduling; etc.).
3. `walkthrough-checklist.md`: a checklist for the human to capture what the code can't show. For each
   screen: take a screenshot, note the fields shown, note anything not found in code. Group it by role so
   one test account per role can work through it. *(Optional later: an agent can do this walkthrough itself
   with a browser on a TEST instance only.)*

---

## 7. Phase 6: Verification  *(use a fresh subagent that did not write the map)*

1. **Coverage script:** write a small script (PowerShell or Python) that extracts from the source:
   all service-contract operations, all public enums and their values, all DTO/entity domains, all web
   pages/controllers. Then check that each one appears in some module file. Output `FeatureMap/coverage-report.md`
   with the percentage covered per category and the list of what's missing. **Target: 100% of operations, enums
   and domains.**
2. **Spot audit:** the reviewer subagent samples 30 random `[CODE]` claims across modules, re-reads the cited
   source and marks each one correct, partly correct or wrong. Record the results in `verification-log.md`.
   Fix the errors, and if more than 10% are wrong, re-check that module.
3. Loop: fill the gaps → rerun coverage → until the targets are met. Then mark modules `verified`.
4. **Full-coverage audit** *(repeatable, like Phase 8 — rerun on demand, e.g. when the user asks to "double
   check everything")*: the same spot-audit technique, scaled from a 30-claim sample to full coverage of
   every `[CODE]` claim in every module file, every `cross-cutting/*.md` file, the data-model trio
   (`erd.md`/`db-objects-referenced.md`/`settings-catalog.md`), and the UI/role-journey files — paired with
   re-verifying every bug-register "### Baseline" entry (not just "New" ones), since a full pass should cover
   both. Dispatch as parallel background agents (one per module cluster of ~4 modules, plus one each for
   cross-cutting/data-model/UI), each writing only to its own `_tmp/audit-*.md` fragment; the coordinating
   session alone merges every fragment into the permanent files — agents never touch shared files directly.
   Two recurring failure modes to watch for while merging (both found repeatedly in session 6, 2026-12-09):
   a **"zero references"/"never used" claim that doesn't hold up under a fresh targeted search** (each such
   claim needs its own independent check — a superficially identical sibling claim elsewhere may genuinely
   be dead while this one isn't), and **the same wrong fact restated in multiple files** (a module's Feature
   row, its Business Rule, its data-model section, the bug register, and one or more cross-cutting docs can
   all repeat one error — fix every occurrence found, not just the first). Delete the `_tmp/audit-*.md`
   fragments once fully merged, same as any other phase's working files.

---

## 8. Phase 7: Synthesis for the rebuild → `FeatureMap/synthesis/`

1. `feature-catalog.md`: one master table of every feature ID: module, actor, one-line description, evidence
   tag, **usage signal** (from the Phase 4 row counts: used heavily / lightly / unused at UVic / unknown).
2. `capability-overview.md`: a 2–3 page plain-language summary of everything Clockwork does, for stakeholders.
3. `improvement-opportunities.md`: pain points collected from all modules plus known UVic issues, e.g.
   the batch student/course sync takes about 4 hours because each student is synced one at a time;
   one-way daily sync into CAL ACOMS via `PKG_CLOCKWORK_LOAD`; features that are unused or duplicated.
4. `rebuild-scope-draft.md`: a proposed MVP / phase 2 / drop list, based on the usage signals. Label it
   **draft for discussion**. No tech-stack decisions.
5. Update `PROGRESS.md` to `complete`, with a summary of open `[NEEDS-HUMAN]` items.

---

## 9. Phase 8: Deep bug and open-question registers → `FeatureMap/synthesis/` *(repeatable — rerun anytime)*

Unlike Phases 1-7, this phase is never "done" for good. Rerun it whenever the module files change, a module is
added or revised, or simply to go another level deeper — each run **refreshes/extends** the two files below
rather than starting over (read the existing files first; in the `PROGRESS.md` session log, say what's new
this run vs. carried forward from a previous one).

### 9.1 `needs-human-register.md`
One consolidated, deduplicated register of every `[NEEDS-HUMAN]` item across the whole `FeatureMap/` tree.
Merge from: every module file's "Open questions [NEEDS-HUMAN]" section and any inline `[NEEDS-HUMAN]` tags
elsewhere in its body; `PROGRESS.md`'s "Open questions log"; `cross-cutting/*.md`; `ui/role-journeys.md`;
`synthesis/feature-catalog.md`; `synthesis/rebuild-scope-draft.md`. Rules:
- **One entry per distinct underlying question, never one per mention.** If the same question is tagged in
  three files, merge into one entry that cites all three — do not list it three times.
- Each entry: a short title, the module(s)/area it touches, a full plain-language explanation of what's being
  asked and why code alone can't answer it (what's at stake for a rebuild decision), and every file+section
  where it's evidenced.
- Treat "screen layout can't be verified from decompiled DLLs" (true of every row of `ui/screen-inventory.md`)
  as **one** blanket entry, not 180+ line items — point to `ui/walkthrough-checklist.md` for the per-screen
  list instead of repeating it.
- Group entries by module (M01-M23), plus a "cross-cutting / platform" group for items that don't belong to
  one module (e.g. the missing desktop client).

### 9.2 `bug-register.md`
A comprehensive register of every bug, deficiency, and correctness/reliability/security problem found in
Clockwork — the product of a dedicated bug hunt, not just the pain points noticed incidentally while
documenting features. Two parts:

1. **Baseline** — everything already documented elsewhere (`improvement-opportunities.md` §1/§5/§6, each
   module file's "Pain points and improvement ideas" section). These are **VERIFIED** by construction (Phases
   2 and 4 already read the code for them).
2. **Interface-to-implementation tracing** — the technique for finding *new* bugs, and a standing requirement
   from here on (ground rule 10): for every interface, WCF contract, or manager/DAO abstraction a module file
   cites as evidence, find the concrete class that actually implements it and read the real method body. The
   implementation almost always mirrors the interface's location by folder name: business logic lives in
   `Common.Core/TechnoPro/Common/Core/<Area>/*Manager.cs`, data access in
   `Common.DAO.Impl/Common/DAO/Impl/<Area>/*DAO.cs`, against interfaces declared in `Common.Core.<Area>` /
   `Common.DAO/DAO/<Area>`. **Worked example** (`IUnivDataAccess`, traced 2026-11-06): the interface-level
   wrapper `UnivDataAccessManager` just forwards every call to `UnivDataAccessDAO`, whose real implementation
   turned out to retrieve new-row ids via `@@identity` instead of `SCOPE_IDENTITY()`; silently coerce any
   non-`int` `ExecuteScalar` result to `0` with no error; build `DoesTableExist`/`DoesColumnExist`'s SQL by
   string-concatenating their arguments directly into the query text with zero parameterization *and* swallow
   every exception with no logging at all; leave `ExecuteNonQuery`/`ExecuteScalar`/`ExecuteReader` with no
   try/catch whatsoever (inconsistent with sibling methods in the same class); return a live, open
   `SqlDataReader` with no disposal guarantee of its own; and hardcode the connection provider to the
   long-deprecated `SQLOLEDB` OLE DB driver. None of that was visible from the interface or from any module
   file that merely cited "`IUnivDataAccess.ExecuteNonQuery`" as a fact.
   Check every implementation for: raw SQL built by string-concatenating caller-supplied values instead of
   parameterizing (injection risk); `@@identity` vs `SCOPE_IDENTITY()`; exceptions caught and silently
   discarded, or handled inconsistently between sibling methods; a reader/connection/transaction left open
   with no guaranteed disposal; scalar/type-coercion results that silently default instead of surfacing an
   error; multi-step writes with no transaction wrapping; hardcoded values that should be configurable;
   concurrency/race conditions (check-then-act with no lock/constraint); and logic that contradicts what the
   citing module file assumed the method does.

Every finding gets **VERIFIED** (the implementation was actually read and the defect is unambiguous) or
**UNVERIFIED** (a suspected pattern, or confirmed at one layer but the caller-side impact wasn't fully traced)
— never left untagged or assumed one way by default.

Format: grouped by module (M01-M23), each entry carrying a stable id (`BUG-Mxx-NNN`), a short title, a
plain-language description, its evidence citation(s), and the VERIFIED/UNVERIFIED tag. Close with a short
"most severe" top-N list across the whole project (security and data-integrity bugs first) for a reader who
only has time for one section.

**How to run/rerun this phase:** dispatch subagents grouped by module — 3-6 modules per subagent is a
reasonable split, matched to how deep each group needs to go — each producing one
`FeatureMap/_tmp/deepdive-group-X.md` fragment covering (a) that group's NEEDS-HUMAN extraction, (b) that
group's bug-register baseline, and (c) that group's new interface-tracing findings. Merge centrally into the
two files (never let subagents write the shared files directly, per §11's concurrent-write-race lesson); keep
or retire the `_tmp` fragments afterward, matching Phase 5-7 practice. Update `PROGRESS.md`'s phase table and
session log the same way every other phase does — note explicitly which modules got a fresh pass this run.

**Recommended follow-up — verify the new findings:** interface-tracing findings are produced fast, often under
real token/time pressure, and are never cross-checked by the agent that wrote them. After any run that adds new
findings, dispatch one fresh agent per module group (no shared context with the pass that produced the
findings or with each other) to re-open every cited file/method itself — not trust the register's prose — and
classify each "New" entry as CONFIRMED / CONFIRMED-WITH-CORRECTION / NOT-REPRODUCIBLE, writing one
`FeatureMap/_tmp/verify-group-X.md` fragment each (same centralized-merge discipline: verifiers never edit the
shared files directly). Fold corrections into `bug-register.md` in place rather than appending a separate
errata section, and note the pass (date, module grouping, result tally) in the register's own intro and in
`PROGRESS.md`'s session log. Session 5 (2026-11-07) ran this once across all 106 "New" entries existing at the
time: 86 confirmed exactly as written, 19 confirmed with a wording/attribution/count correction, 0 fabricated
or unreproducible — cheap insurance against the speed this phase otherwise runs at.

---

## 10. Final output structure

```
FeatureMap/
  PROGRESS.md
  00-assembly-map.md
  01-domain-inventory.md
  db-objects-referenced.md
  settings-catalog.md
  modules/M01-…md … M22-…md
  cross-cutting/*.md
  data-model/export-queries.sql, db-export/, erd.md
  ui/screen-inventory.md, role-journeys.md, walkthrough-checklist.md
  coverage-report.md, verification-log.md
  synthesis/feature-catalog.md, capability-overview.md, improvement-opportunities.md, rebuild-scope-draft.md,
    needs-human-register.md, bug-register.md
```

## 11. Session discipline (for the agent)

- At the start of each session: read `PROGRESS.md`, pick the next `todo` module or phase, and mark it `in-progress`.
- At the end of each module: write its file, update `PROGRESS.md` and `db-objects-referenced.md`, then continue.
- If the context gets heavy, finish the current module file, update `PROGRESS.md` and tell the human to start a
  new session with the same instruction.
- Never mark something `done` that has unread folders. Record what was skipped and why.
- Phase 8 is repeatable: re-running it to deepen `needs-human-register.md`/`bug-register.md` is always a valid
  "next step" to suggest even after every other phase shows `complete`.
