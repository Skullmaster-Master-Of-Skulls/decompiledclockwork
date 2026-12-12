# Cross-cutting: Audit and retention

Status: done | Synthesized from (not re-derived): `modules/M21-audit-snapshots-lifecycle.md` (primary source —
all 7 mechanisms, every feature ID, business rule, data model and open question below carries that module's
own evidence tag; consult it for full method-level detail), `modules/M01-people-accounts-identity.md` (the
Students half of merge-duplicates, CW-M01-053 through 055), `modules/M19-data-sync-integration.md` (the
Courses half of merge-duplicates, CW-M19-034 through 039), and `PROGRESS.md`'s module checklist/security
findings (cross-module framing only). No new source code was read for this document.

## Why this document exists, and the one thing to internalize before reading further

Phase 1 filed `ClockWorkAudit`, `Snapshot`, `MarkedForDeletion` and `MergeDuplicates` under one module (M21)
because their names all evoke "audit," "data lifecycle," or "cleanup." **Tracing every one of them end to end
confirms they are not one system.** There is no "audit trail" in Clockwork in the sense a reader would assume
from the name — no table that logs "who changed what record, when, from what value, to what value" across the
product. What exists instead is **seven unrelated mechanisms**, built at different times for different
reasons, most unfinished or unreachable, plus two independent "merge duplicate records" tools that Phase 1's
domain boundaries split across two other modules (M01, M19). This document is the single place that gathers
all of it, so a rebuild team doesn't have to re-discover the same fragmentation module by module.

The honest one-line summary for a rebuild: **Clockwork retains almost nothing about its own history on
purpose, and the one piece of retention tooling it does have (soft-delete/purge) was never finished.** Treat
every claim of "audit" or "snapshot" capability in vendor documentation or institutional folklore with
suspicion until a `[NEEDS-HUMAN]` item below is actually confirmed with staff.

---

## 1. The seven mechanisms (M21), one by one

| # | Mechanism | What it actually does | Live / dead / partial | Evidence |
|---|---|---|---|---|
| 1 | **`ClockWorkAudit`** | A system **self-diagnostic health-checker**, not a user-action audit trail. `eClockWorkAuditType` has 13 enum values, but one (`Unknown`) is disabled with no handler class — so 12 independent check classes (`AuditHandlers.*`, corrected 2026-12-09 from "13 independent check classes") are reflection-dispatched, covering things like "are login settings configured," "do data-sync preview reports return the expected columns," "does outbound SMTP work," "are DB roles correct." Several checks have real side effects: the SMTP check sends a live test email to a hardcoded TechnoPro address (`admin@clockworks.ca`), and the accommodation-letter check renders a real PDF mail-merge against dummy `PersonId=1`. | **Fully built, zero confirmed callers anywhere** (`ClockWorkWeb`, `ClockWorkAPI`, `DynamicScreens`, `ReportFunctions`, `Common.Core.Jobs` all searched and empty). Reachable only in-process, not even over its own WCF op for "run everything." | `[CODE]` M21 §Features CW-M21-001–014, §Purpose |
| 2 | **`General`/`ModificationHistoryItem(Base)`** | A generic "who/when created/modified this record" metadata type — the thing a reader would expect to be the backbone of a real audit trail, inherited broadly. It is not. | **Used by exactly one entity in the entire ~1,375-file domain model** (`VetsBenefitApplication`, M15), as a composed field, never inheritance, and never shown in any UI. A second, richer variant (full `PersonBase` objects instead of raw ids) has **zero consumers of any kind**. | `[CODE]` M21 CW-M21-015–017, Business rule 9 |
| 3 | **`ClockWorkSnapshot` / `Common.DAO.Snapshot` / `Snapshot`** | **Two separate, unrelated config/data export tools**, both unreachable — see §2 below for what each was for. | **Both fully unreachable.** No WCF contract, no UI, no job trigger, for either. | `[CODE]` M21 CW-M21-018–020 |
| 4 | **`MarkedForDeletion`** | A soft-delete rule-and-job scaffold meant to flag, exempt, archive and purge aging records (exam files, alt-format files, notetaker files, archived appointments/reports, students, etc.). | **Not just unreached — internally broken.** See §3 below. | `[CODE]` M21 CW-M21-021–029, Business rules 12–15 |
| 5 | **`OperationContexts`** | Pure plumbing: 7 plain subclasses of a generic `OperationContext`, each adding the 1–2 extra fields one subsystem's managers/DAOs need. | Not a feature at all — infrastructure only, no enum, nothing persisted, no user-facing behaviour. | `[CODE]` M21 CW-M21-030 |
| 6 | **`AppointmentLog`** | The **one genuinely live, heavily-used mechanism** in this module: every appointment create/update/cancel/delete in M05 triggers it synchronously. Narrow in scope (see §4) and its read side is three overlapping, independently-built, uncalled history viewers. | **Live write side; dead read side.** | `[CODE]` M21 CW-M21-031–036, Business rules 16–19 |
| 7 | **`Legacy` (narrow slice)** | `AppointmentModifiedHistoryItem` (one of AppointmentLog's three read-side view-models — genuinely functional code, just "Legacy"-namespaced, not dead); `LegacyStudentNote` (a minor note-value DTO belonging to M19's legacy dynamic-data decrypt/migration tooling). `ActionPlanNote`/`Task` and `LegacyServiceProviderRequestDetail` are the same `Legacy` folder's other members, already covered by M03 (confirmed dead) and M13 (confirmed partially live) respectively — not re-derived here. | Mixed — see individual pointers. | `[CODE]` M21 §Key finding point 7 |

**Correcting a Phase-1 working assumption, confirmed by code**: `General`/`ModificationHistoryItem` was
assumed to be "the closest thing to a real audit trail, inherited by many entities." It is not — see row 2.
Nothing in Clockwork tracks who-changed-what generically; every entity that wants that information reinvents
the fields inline, if it bothers at all. `[CODE]` M21 §Key finding, Pain point 10

**No permission or role check gates any of this.** Every WCF-reachable operation in this module (`ClockWorkAudit`,
`AppointmentLog`) requires only a valid authenticated WCF session — no permission-table lookup. A search of
M02's full permission catalog found zero entries naming audit, snapshot, or deletion at all.
`MarkedForDeletion` and both Snapshot mechanisms have no WCF contract, so not even that minimal gate applies —
they are reachable only by writing new code directly against the Core/DAO classes. `[CODE]` M21 Business rule 8,
§Permissions and settings

---

## 2. Snapshot / export tooling: two unreachable tools, explained for rebuild purposes

Both tools are dead today, but understanding *what each was trying to do* matters for a rebuild deciding
whether to recreate this capability (e.g. "clone a configured instance for a new institution" or "disaster
recovery for reference data" are real needs even though Clockwork's own attempt never shipped a usable path).

### 2a. SQL-script generator (`Common.DAO.Snapshot.SnapshotDAO`) — 7 config areas

- **What it's for**: produce a literal, human-readable `INSERT INTO ...` SQL script that reproduces a
  snapshot of selected configuration/reference data, intended to be run against a **different** ClockWork
  database (e.g. a fresh institution's instance, or a staging copy).
- **Mechanism**: `GenerateSqlQueries(destinationPassword, eSnapshotArea[])` reflection-dispatches each
  requested area to its own `GenerateSqlQueriesToReproduce*` method, reading live rows from roughly 25
  config/reference tables and emitting `INSERT`/`IDENTITY_INSERT`/`GO`-wrapped text.
- **7 `eSnapshotArea` values**: `AppointmentTypes`, `OldSettingsAndPermissions`, `PeopleAndGroups`,
  `WebSettings`, `ControlsAndForms`, `Reports`, `MailMergeTemplates`.
- **Encryption handling**: any column flagged encrypted is **re-encrypted for the destination database's own
  key**, via an explicit `DestinationClockWorkDatabasePassword` parameter passed in by the caller — i.e. the
  tool was designed to move encrypted config data safely across instances with different encryption keys.
- **Reachability**: no WCF contract, no Core-manager wrapper, **no caller anywhere**.
- Evidence: `[CODE]` M21 CW-M21-018, Business rule 10; data-group list in M21 §Statuses `eSnapshotArea`.

### 2b. Binary export + restore tool (`Common.Core.ClockWorkSnapshots.ClockWorkSnapshotManager`) — 23 flags

- **What it's for**: a fuller, two-directional tool — export a point-in-time copy of selected table groups as
  a single binary file, and **restore** that file back into a (typically fresh) database. This is the closer
  of the two to what most people mean by "snapshot."
- **Mechanism (export)**: `GetClockWorkSnapshot(eSnapshotDataGroup flags)` resolves each requested group
  (23 `[Flags]` values, e.g. `DynamicForms`, `AppointmentTypes`, `Availability`, `Courses`, `Templates`,
  `Settings`, `WebSettings`, `Permissions`, `TestsExams`, `Departments`, `Surveys`, `DataAllPeople`,
  `DataRoomsOnly`, `DataStaffOnly`, `DataPeopleGroupMatchings`, plus `All`) to a fixed table-name list,
  reads every row of each existing table, **decrypts** flagged-encrypted columns using the **source**
  database's own key, and serializes the entire result as one XML `DataSet` inside a `BinaryFile`.
- **Mechanism (restore)**: `RestoreClockWorkSnapshot(BinaryFile, eSnapshotDataGroup, allowMultiUser=false)`
  parses the XML back, **refuses to run unless the destination `people` table has ≤1 row** (i.e. designed for
  a fresh/near-empty install, not merging into a live one) unless explicitly overridden, truncates/deletes
  matching tables in dependency order, and re-inserts every row — **re-encrypting** flagged columns with
  whatever key the restoring database already has.
- **Safety assumption baked in**: the "only one admin user" guard implies the intended operator is a DBA
  cloning configuration onto a brand-new instance, not an admin doing routine backup/restore.
- **Reachability**: fully built at Core-manager/DAO level, but **no WCF contract exists for it at all** (a
  bigger gap than 2a, which at least has no caller — this one has no contract to call), and no caller was
  found anywhere.
- Evidence: `[CODE]` M21 CW-M21-019–020, Business rules 10–11; full flag/table mapping in M21 §Statuses
  `eSnapshotDataGroup`.

**Rebuild framing**: both tools solve a real, recognizable need (config portability / environment cloning,
disaster recovery for reference data) that a rebuild should consider addressing deliberately — but neither
Clockwork implementation is usable today, and the re-encrypt-for-destination-key design in particular is the
kind of detail worth re-deriving from requirements rather than porting as-is. `[CODE]`/`[INFERRED]` M21
§Workflows ("Snapshot export/restore — intended flow, never observed being triggered")

---

## 3. Marked-for-deletion lifecycle: not just unreached, internally broken

This is the one mechanism in the whole module explicitly designed as a **retention/purge** system — the
direct answer to "how does Clockwork decide what old data to get rid of." It is the most important finding in
this document for a rebuild, because unlike everything else here it isn't merely *unreached* (a working
feature nobody wired a button to) — **it would fail even if someone did wire it up.**

**Intended lifecycle** (from the entity model, never actually observed running):

```mermaid
stateDiagram-v2
    [*] --> Added: MarkItemsForDeletion (the one working piece)
    Added --> Exempt: ExemptMarkedForDeletionItem [no-op, empty SQL]
    Exempt --> Added: UnExemptMarkedForDeletionItem [no-op, empty SQL]
    Added --> Archived: MoveMarkedItemsToTemp [NotImplementedException, every type]
    Archived --> Deleted: DeleteTempItems [NotImplementedException, every type]
    Added --> NoChange: re-run finds nothing new
```

**What actually works**: exactly one operation. `MarkItemsForDeletion(inProductionMode, type, ids)` calls
stored procedure `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` against a **separate `ClockWorkTracking`
database connection** (not the main ClockWork DB) and reads back an `Added`/`Deleted`/`NoChange` action per
id. No caller of even this one working method was found anywhere in the decompile — it is reachable only by
hand-calling the manager. `[CODE]` M21 CW-M21-021, Business rule 12

**What's broken, not just missing**:

- **Exempt/un-exempt is wired end-to-end but does nothing.** `IsExemptFromDeletion` exists as a real entity
  field; both DAO methods that would set/clear it execute a literal **empty SQL string** — not an exception,
  a silent no-op that looks successful. `[CODE]` M21 CW-M21-022
- **Listing or loading a single queued item is unimplemented**: `LoadMarkedForDeletionItemById`,
  `DeleteMarkedForDeletionItemById`, and — critically — `LoadMarkedForDeletionItemsByType` are all bare
  `throw new NotImplementedException()`. **There is no way, anywhere in this codebase, to list what is
  currently queued for deletion.** `[CODE]` M21 CW-M21-023–024
- **Job definitions can't actually be created, listed, or toggled.** Every `MarkedForDeletionJobDAO` method
  (`LoadAllJobs`, `LoadJobsByType`, `UpdateJob`, `EnableJob`, `DisableJob`) runs against an **empty SQL
  command-text string**, and its row-mapper is a bare `NotImplementedException`. `[CODE]` M21 CW-M21-025
- **9 of 10 per-record-type handler classes are empty stubs that don't implement their own interface.**
  `MarkedForDeletionFactory.GetInstance` reflects into a `MarkedForDeletion{Type}` class per
  `eMarkedForDeletionType` value (`AltFormatFiles`, `ArchivedAppointments`, `ArchivedReports`,
  `DynamicFormFileList`, `DynamicFormSingleFile`, `InventoryFiles`, `LookupCourses`, `NotetakerFiles`,
  `Students` — 9 of them) and **casts** the result to `MarkedForDeletion_Base`/`IMarkedForDeletion`. Those 9
  classes don't inherit or implement either — **the cast would throw `InvalidCastException` the moment the
  factory ever dispatched to one of them.** Only `ExamFiles` is a real, castable implementation. A separate
  11th type, `Exams` (distinct from `ExamFiles`), has **no handler class at all**, not even a broken one.
  `[CODE]` M21 CW-M21-026, Business rule 13; `eMarkedForDeletionType` full list in M21 §Statuses
- **Even the one real handler is itself incomplete.** `ExamFiles` only supports 2 of the 5
  `eMarkedForDeletionRuleType` values (`EntryOrCreationDate`, `AfterCourseEndDate`); the other 3 return an
  explicit "not implemented" error. Its "move to archive" step (`MoveMarkedItemsToTemp`) throws
  `NotImplementedException` without even calling the archive manager it constructs; that archive manager's
  own only method is a **silent no-op empty body**. Its "permanently delete" step (`DeleteTempItems`) is also
  `NotImplementedException`. `[CODE]` M21 CW-M21-027–028, Business rule 14
- **The orchestration that would tie discovery → mark → archive → delete into one scheduled run is
  unimplemented**, and confirmed **not wired into M20's Hangfire job engine** at all (no `ExecutingJobs/`
  class references `MarkedForDeletionJobManager`). `[CODE]` M21 CW-M21-029

**Net effect for a rebuild**: nothing in Clockwork has ever actually freed storage via this mechanism, even in
the single best-supported case (`ExamFiles`). If exam files, alt-format files, notetaker files, or archived
appointments/reports have been accumulating since go-live with no purge ever running, that is expected given
the code — not a configuration gap staff can fix, a build gap. `[NEEDS-HUMAN]` — confirm with staff/DBA
whether any of these storage areas show unbounded growth, which would corroborate this finding directly from
production data. `[CODE]`/`[NEEDS-HUMAN]` M21 Open question 4, Pain points 4–6

---

## 4. `AppointmentLog`: the one genuinely live mechanism, and its limits

This is the only mechanism in this entire cross-cutting area with a confirmed live write path. M05 triggers it
on every appointment create/update/cancel/delete, across 40+ call sites spanning M05/M06/M07/M08/M10's
appointment-mutating managers (cross-ref M05, not re-derived here).

**Write side (live)**:
- `LogAppModificationsPreChangeCommitted(appointmentId)` — called directly on the DAO (bypassing the
  Manager/WCF layer entirely) from nearly every appointment-mutating manager; inserts a full before-image of
  the appointment row (plus current attendee ids) into `archive_appointments`, tagged `auditaction='PRE'`.
- `LogAppCreation`/`LogAppModifications`/`LogAppDeletion` (`IAppointmentLog`, one-way WCF ops) — upsert one
  coalesced "what changed" row per (appointment, who, how) into `appointmentsmodifieddates` (collapsing edits
  by the same person within a 2-second window into one row), plus a deletion tombstone into
  `appointmentsdeleteddates` on delete.
- `[CODE]` M21 CW-M21-031–034, Business rule 17

**The gap that matters for "what is actually auditable today"**: `AppointmentLogDAO.LogAppModifications` only
ever sets **5 of the 11** `changed_*` columns the table has (`room`, `memo`, `attendees`, `cancelled`,
`icons`) — the other 6 (`description`, `noshow`, `course`, `other1`, `other2`, `datetime`) exist in the schema
but no write path in this decompile ever sets them. That maps to only **5 of roughly 17** possible
`eAppointmentModifiedItemType` flag values. **A date/time move, a course change, or a no-show mark is
invisible to every history viewer in this module even though the appointment itself did change.** `[CODE]`
M21 CW-M21-032, Business rule 16, Pain point 3

**Read side (dead — three overlapping, independently-built, uncalled viewers)**:

| Viewer | What it reconstructs | Reachability |
|---|---|---|
| `ILegacyAppointment.LoadAsAppointmentModifiedHistory` (`AppointmentModifiedHistoryItem`) | A `UNION` query over `appointments`+`appointmentsmodifieddates`+`people`: one row per Created/Modified/Deleted event, with a comma-joined list of which changed-flags were set. Full WCF + REST + WinForms client-manager stack. A **byte-for-byte duplicate of the same SQL** also exists directly in the WinForms tier (`ClockWorkAPI.HistoryLog`, raw ADO, bypassing WCF entirely). | No caller found for either copy anywhere in this decompile. |
| `AppointmentHistoryManager.LoadAppointmentChangeLog` | A richer, independent reconstruction: replays every `archive_appointments`/`archive_attendees`/`archive_appointmentMemos` snapshot for the appointment as a fully typed `BaseBasicAppointment`, attributing each snapshot to a staff member by **fuzzy-matching timestamps against `appointmentsmodifieddates` within a 2-second window** (no FK exists between the two tables), and synthesizing a single "Added" entry from the live row if no history exists yet. | **No WCF contract, no ServiceManager, no caller of any kind** — more unreachable than the other two, which at least have a WCF stack. |
| `ClockWorkAPI.HistoryLog` (WinForms-only, raw SQL) | Same query as the first viewer, duplicated directly in the WinForms tier. | No caller found within `ClockWorkAPI` itself; presumably meant to back a "view history" button on a desktop-client appointment dialog whose own code is outside this decompile. |

Two further fragility notes worth carrying into any rebuild that wants to keep per-appointment history:
the 2-second fuzzy-timestamp attribution can misattribute or drop the "who" under any clock skew or
near-simultaneous edits by two staff members, and `archive_appointments.auditaction` has at least two values
observed (`'PRE'`, written here; `'del'`, read by `AppointmentHistoryDAO` but written by M05 code not traced
in M21) with the full value set unconfirmed. `[CODE]`/`[NEEDS-HUMAN]` M21 CW-M21-035–036, Business rules 18–19,
Open question 7

---

## 5. Merge-duplicates: both halves, side by side

Phase 1 placed the `MergeDuplicates` entity folder under M01, then Phase 2 found it actually contains **two
unrelated sub-features** that only share a folder name: one merges duplicate *person* records (an M01/identity
concern), the other merges duplicate *course* records (an M11/M19 data-sync-hygiene concern). They are
presented together here because they are conceptually the same feature — "detect records that are really the
same thing and merge them" — just applied to two different entities, split across two modules purely by Phase
1's domain boundaries, and because their reachability outcomes couldn't be more different: one is confirmed
live, the other is the single most thoroughly unreached non-trivial feature found in the whole project.

### 5a. Students (M01) — confirmed live

- **Detection**: `IMergeDuplicateStudent.FindPotentialDuplicateStudents` scans all students for (a) exact
  student-number collisions between different person ids, and (b) near-duplicate full names (Levenshtein edit
  distance < 3) — a heuristic, not a guaranteed duplicate. `[CODE]` M01 CW-M01-053, Business rule 13
- **Preview**: `LoadDuplicateStudentPreviewInfo` loads each candidate's appointments/courses/per-student
  dynamic-form data and diffs the dynamic-form values so staff can choose which value survives, field by
  field. `[CODE]` M01 CW-M01-054
- **Merge execution**: `MergeDuplicateStudents` keeps one caller-chosen `PersonId` (`eDuplicateItemToUse`,
  optionally correcting its student number), re-points per-field dynamic data, merges dynamic data, course
  registrations, appointments, service-provider requests, cases and group memberships from the losing record
  onto the surviving one, merges activation history, then deletes the losing person. It calls directly into
  `PeopleManager.UpdateUser`/`AddUserToGroups`/`DeleteUser` — squarely a person-identity operation, which is
  why M01 is its correct home. `[CODE]` M01 CW-M01-055, Business rule 12
- **Reachability**: this is the one merge-duplicates half with a confirmed path to a real caller (M01 traced
  the WCF contract through to its client-manager layers; see M01 for the full UI-caller picture — not fully
  resolved there either, see M01 Open question 1, but materially further along than the Courses half below).

### 5b. Courses (M19) — fully built, zero exposure of any kind

- **Detection**: `MergeDuplicateCoursesManager.LoadPossibleDuplicateCourses(StartDate, EndDate)` loads all
  courses in a date range, sorts by Term+Duration+Subject+Course+Section+TimeOfDay+StartDate, and groups
  adjacent rows into a `DuplicateCourseSet` whenever two courses share all of
  Term/Duration/Subject/Course/Section/TimeOfDay **and** their date ranges overlap. "Duplicate" here means the
  SIS feed appears to have produced two course-catalog rows for what is really one offering — a data-sync
  byproduct, not a person-identity concern, which is why it belongs with M11/M19 rather than M01 despite
  living in the same `MergeDuplicates` entity folder. `[CODE]` M19 CW-M19-034, Business rule 11
- **Merge execution**: `MergeCourses` picks the first course in each duplicate set as the survivor and, for
  every other member, queues a `ChangeLucid` action (repoint the duplicate's `LuCourseId` to the survivor's)
  across roughly 24 hardcoded table/column pairs (appointments, course registrations, accommodation
  letters/approvals, exam requests, email history, notetaker documents, service-provider requests, timetable,
  and more), plus a `RemoveLookupCourse` action per duplicate — all inside one DB transaction that rolls back
  entirely on any error. `[CODE]` M19 CW-M19-035
- **"Removing" a duplicate course doesn't delete it**: the DAO disables all triggers on `lucourses`, shifts
  the duplicate's start/end dates 20 years into the past, then re-enables triggers — a soft-removal that
  relies on every other query's "current term" date filtering to hide the row, not an actual deletion.
  3 of the 6 `eDuplicateCourseMergeActionType` values (`RemoveCourseRegistration`,
  `RemoveServiceProviderCourseRegistration`, `UpdateCourseRegistrationInfo`) are declared but never produced or
  handled — vestigial (a 4th, `None`, is also never produced/handled, but as the zero/default sentinel rather
  than a real action type it isn't counted among the "vestigial" ones; corrected 2026-12-09 to spell this out,
  since a literal count of non-produced/handled values is 4 of 6, not 3).
  `[CODE]` M19 CW-M19-036, Business rules 12–13
- Two related cleanup operations exist alongside the main merge (duplicate course-*registration* cleanup for
  students and for service providers) with **inconsistent tie-break rules between the two** (one keeps the
  most-recently-lettered row, the other keeps whichever row the query happens to return first) and both always
  report a hardcoded `null` result regardless of outcome. `[CODE]` M19 CW-M19-037–038, Business rule 14
- **Reachability — the standout finding**: unlike the Students half, **no `IMergeDuplicateCourses` WCF
  contract exists anywhere** — not the interface, not a service manager, not any client-manager mode (WinForms/
  REST/local), not a job. Only the manager, its `ICore` interface, its DAO, and a rich supporting entity model
  (including several richer-preview entity types with no apparent consumer at all) exist. M19 calls this "more
  thoroughly unreachable than almost any other orphaned feature found across the whole project" — not just an
  unreached UI layer on top of a built service stack (the usual "built but bypassed" pattern seen in 15+ other
  modules), but **no service-exposure layer was ever built for it in the first place.** `[CODE]` M19 CW-M19-039

**Rebuild framing**: both are legitimate, well-designed data-quality tools solving real problems (duplicate
people from re-registration, duplicate courses from repeated/overlapping SIS imports). The Students tool is a
reasonable template to carry forward functionally (detection heuristic + diff preview + guided merge). The
Courses tool's *logic* (term/section/time-based duplicate detection, FK repoint across ~24 tables) is sound
and worth reusing conceptually, but confirm with staff first whether duplicate-course cleanup has ever actually
been needed in practice (M19 Open question 26) before assuming it needs a UI in the rebuild at all — it may be
a problem that stopped occurring once SIS import discipline improved, not an active gap.

---

## 6. What's actually retained/auditable today vs. what was clearly intended but never finished

This is the framing a rebuild team should walk away with.

**Actually retained and auditable today** (the entire list):
- Per-appointment change history, narrowly — 5 of ~17 possible change types, write side only confirmed live;
  all three ways to *read* it back are unreached. (§4)
- One benefit-application entity (`VetsBenefitApplication`) has who/when-created/modified metadata, never
  shown in any UI. (§1, row 2)
- Student-record merge history is folded into the surviving record implicitly (groups, data, activation
  history) but there is no separate "a merge happened" log beyond whatever the surviving record's own fields
  show. (§5a)
- That's it. Nothing else in this document represents data Clockwork is actually accumulating and could show
  someone today.

**Clearly intended but never finished or never exposed**:
- A general self-diagnostic tool for institution/vendor support (`ClockWorkAudit`) — built, unreachable.
- A generic who/when-changed-it metadata type meant to be inherited broadly (`ModificationHistoryItem`) — built,
  essentially unused.
- Two config/data export-and-restore tools for cloning or backing up a Clockwork instance — both built, neither
  has any way to be triggered.
- A soft-delete/purge system for aging files and records — built just enough to reveal it was abandoned
  mid-construction: one working "mark" operation, no working exempt/list/archive/delete operations, 9 of 10
  record-type handlers would crash if ever dispatched to.
- Two of the three appointment-history *readers* that would make the one live write-side mechanism actually
  useful to staff.
- A duplicate-course merge tool with sound logic but zero exposure surface of any kind — the most extreme
  "built but unreachable" case found anywhere in the project (cross-ref `PROGRESS.md`'s "built but bypassed"
  pattern note, which this is a more extreme variant of: not bypassed by a raw-SQL UI, simply never exposed at
  all).

**For the rebuild, in priority order**:
1. If the institution needs to know "who changed this appointment and how," decide this deliberately rather
   than porting the existing read side — none of the three viewers works today, and the write side itself
   drops most change types.
2. If storage growth from exam files, alt-format files, or archived appointments/reports is a real operational
   problem, `MarkedForDeletion`'s *design* (rule-driven, per-type handlers, exempt flag, archive-then-delete
   staging) is a reasonable shape to rebuild from scratch — but confirm the growth problem actually exists in
   production data first (Phase 4 DB export row counts will show this directly).
2. If config portability across environments is wanted, don't port either Snapshot mechanism as-is; both have
   real design ideas (area/flag-scoped selection, re-encryption for the destination's key) worth keeping, but
   neither was ever proven to work end-to-end since nothing ever called them.
4. Keep the Students merge-duplicates workflow (detection → diff preview → guided merge) — it's live, used,
   and a sound pattern. Treat the Courses merge-duplicates tool as optional scope pending the `[NEEDS-HUMAN]`
   question below.

## Open questions carried forward `[NEEDS-HUMAN]`

(Full list and context in M21's own Open-questions section; the subset most relevant to a rebuild scoping
decision is repeated here.)

1. Is `ClockWorkAudit` actually run today by TechnoPro support via a tool not in this decompile, or is it
   genuinely dead? If run, it currently emails TechnoPro's own address and renders a real accommodation letter
   as side effects — worth knowing regardless.
2. Does storage for exam files, alt-format files, notetaker files, or archived appointments/reports grow
   unbounded today because `MarkedForDeletion` has never actually purged anything? Phase 4's row-count export
   should answer this directly.
3. Was either Snapshot mechanism ever used operationally (cloning a new institution's instance, disaster
   recovery), and is either expected to work today?
4. Does the WinForms desktop client (missing from this decompile) have a working "view appointment history"
   button wired to any of the three read-side viewers?
5. Is `MergeDuplicateCoursesManager` (Courses half of merge-duplicates) ever run today by a separate
   internal/support tool not in this decompile, or has duplicate-course cleanup simply never been needed in
   practice? This determines whether it needs to be in rebuild scope at all.
6. What is the complete set of values `archive_appointments.auditaction` can take, and which M05 code path
   writes the `'del'` value that `AppointmentHistoryDAO` reads (only `'PRE'`'s writer was traced here)?
