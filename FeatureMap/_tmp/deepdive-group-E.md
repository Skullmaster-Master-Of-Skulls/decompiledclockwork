# Deep-dive Group E — M17 (Documents/Templates/Email), M18 (Reports Engine), M19 (Data Sync/Integration), M20 (Jobs/Scheduling)

Scope per the orchestrator's brief: a second, deeper pass over 4 already-mapped modules, opening the concrete
implementation classes behind the WCF/manager interfaces rather than trusting the interface call is clean.
Part 1/2 consolidate existing findings (module files, `PROGRESS.md`, `synthesis/improvement-opportunities.md`).
Part 3 is new source-reading work.

---

## Part 1 — NEEDS-HUMAN register

Deduplicated across each module's own `## Open questions` section and `PROGRESS.md`'s `## Open questions log`
(items 19, 22–28) plus its unnumbered Phase-4 addenda. Generic "every screen's layout is `[NEEDS-HUMAN]`"
rows are omitted (handled centrally). Each item cites every location it appears in.

### M17 — Documents, templates and email

1. **No UI caller found anywhere for template authoring** (create/update/delete a template or group, replace
   its file/email content) — only `TemplateClientManager`'s client-manager plumbing was found. Confirm whether
   this happens through a WinForms screen not present in this decompile, through direct DB administration by
   TechnoPro support, or not at all (institution's templates seeded once, never edited in-app). Refined by the
   live-DB export: 61 real template rows across 6 groups exist, so templates are genuinely in active use — this
   doesn't resolve *how* they're authored, but rules out "never turned on."
   *Sources: `modules/M17-documents-templates-email.md` Open question 1.*
2. **`AccommodationBatchLetterEmailsManager.SendLetters` (the batch accommodation-expiry-letter send) has no
   confirmed trigger of any kind** — not WCF-exposed, no Reports-engine caller, no job-engine caller, no UI
   caller. Confirm whether this feature actually runs today (e.g. via the undecompiled desktop client) or is
   dormant — if students are supposed to get expiry-warning letters, this may be silently broken.
   *Sources: `modules/M17-documents-templates-email.md` Open question 2 (same question as `PROGRESS.md` Open
   questions log item 19).*
3. **No UI or API reads the `emailhistory` write-only audit log back.** Confirm whether staff ever view sent-email
   history today (e.g. via a custom Report against the raw table) or whether the log is purely forensic. The
   live table holds 105,574 rows with no primary key at all — a large, heavily-written production log, making
   "is anyone reading this back" more consequential either way.
   *Sources: `modules/M17-documents-templates-email.md` Open question 3.*
4. `IMailMergingDoc.GenerateAccommodationLetterForExternalLogicRulesUser`'s caller/trigger was not traced —
   confirm what "external logic rules user" refers to and when this path (vs. the normal
   `AutoMailMergeAccommodationLetter`) is used.
   *Sources: `modules/M17-documents-templates-email.md` Open question 4.*
5. `user/misc/StudentLetters.aspx`'s exact role/relationship to `AccommodationsLetter(s).aspx` was not resolved.
   *Sources: `modules/M17-documents-templates-email.md` Open question 5.*
6. Which concrete backend (`DbFilesStorageManager` vs. `AzureFilesStorageManager`) is bound to
   `IFilesStorageManager` at this institution — a Unity container registration this pass didn't locate. Narrowed
   by live data (DB-blob metadata tables are empty and the DB-blob bytes tables/procs don't exist at all, ruling
   out `DbFilesStorageManager` ever having run successfully) but not fully resolved. Chiefly an M22 question;
   noted here because M17 raised it first.
   *Sources: `modules/M17-documents-templates-email.md` Open question 6.*
7. Whether the `EmailClassLibrary` legacy desktop helpers (Outlook-automation/`mailto:` composer) are still
   exercised depends on whether the WinForms-era tools that reference them (`ClockWorkAPI`, `ReportFunctions`)
   are still in use — tied to the project-wide "is the desktop client still installed" question.
   *Sources: `modules/M17-documents-templates-email.md` Open question 7.*

### M18 — Reports engine and extensibility

1. **Is the WinForms report-builder/parameter-editor stack actually installed and used today?**
   `Common.UI.WinForms.Reports` (named in dozens of `[ReportFunctionType(...)]` attributes),
   `Common.UI.ClientManager.WinForms.Core(.Impl).Reports` (imported by `ReportFunctions/TechnoProReports.cs`),
   and `Common.UI.Admin.WinForms` (holds `CtrlSummaryManagementViewsEditor`) are all referenced by name but
   **absent from this 255-folder decompile**. Confirm whether `ReportFunctions` actually runs against the
   modern WCF engine in production, or still runs some/all operations through its own 20,380-line legacy
   `ReportFunction.cs` engine.
   *Sources: `modules/M18-reports-engine.md` Open questions 1–2; `PROGRESS.md` Open questions log item 23
   (same question).*
2. **Do `SETTING_Reports_CreateOrEditReports`/`SETTING_AvailableReports`/`SETTING_Reports_AvailableReportGroups`
   actually gate anything today?** No read site was found anywhere in this decompile; if the WinForms UI above
   is genuinely gone, these settings may currently do nothing, leaving report creation/execution open to any
   authenticated user via direct `IReport` WCF calls. Tied to: **who, operationally, is allowed to author/run
   reports at UVic today**, and whether unrestricted "Execute C#"/SQL execution by any report-author-capable
   account is an accepted risk (informally restricted to a small admin group) or a genuine gap. Sharpened by the
   live DB: `SearchInfoExecuteLog` shows 119,337 recorded executions — not a rarely-hit corner.
   *Sources: `modules/M18-reports-engine.md` Open questions 3, 6, 7; `PROGRESS.md` Open questions log item 22
   (same cluster of questions).*
3. Is `MonitoringLists` a feature UVic has ever configured/used, or has it always been dead? No UI, manager, or
   DAO for it was found at any point in this decompile's history.
   *Sources: `modules/M18-reports-engine.md` Open question 4.*
4. Is `SummaryManagement` (either generation) a feature UVic has ever configured/used? Generation 1's hard-coded
   demo content ("Org Name"/"UTSC attendance" club-management sample rows) suggests this may be generic
   TechnoPro boilerplate never adapted for an accommodations-office customer at all, not a removed feature.
   *Sources: `modules/M18-reports-engine.md` Open question 5.*
5. **New from Phase 4**: `SearchChartInfo` (18 columns of chart/axis/colour/font config, FK'd from every
   report) has no corresponding C# entity anywhere and only 1 row exists in production (the shared default
   every report's FK currently points at). Was per-report charting ever a real, used feature (e.g. through the
   missing WinForms report-builder), or is this a vestigial column/table pair?
   *Sources: `modules/M18-reports-engine.md` Open question 8.*
6. **New from Phase 4**: `SearchFunctions.FunctionCode` has a live FK to `SearchFunctionCodes`, a lookup table
   with only 11 rows against ~156 `eFunctionType` enum members, yet 1,058 live `SearchFunctions` rows exist.
   Is the FK disabled/not trusted, or do most in-use step types genuinely fall within those 11 codes? Worth a
   direct query against live data if it matters to a rebuild's schema design.
   *Sources: `modules/M18-reports-engine.md` Open question 9.*
7. **New from Phase 4** (low-stakes): was `SearchInfoArchive` ever a real table at an earlier product version
   later consolidated into `SearchInfo.BuiltByTpro`/`TproNote`, or was the original code-only attribution simply
   a reasonable-sounding guess the live-schema check now corrects?
   *Sources: `modules/M18-reports-engine.md` Open question 10.*

### M19 — Data sync and integration

1. **Does `IUnivDataAccess` actually reach an external university database in any live deployment, or has it
   always pointed at Clockwork's own DB?** No code anywhere in this decompile ever populates the `"da"`
   app-wide cache slot its DAO checks first; confirm whether a missing-from-decompile WinForms client populates
   it at startup.
   *Sources: `modules/M19-data-sync-integration.md` Open question 1 (Business rule 6); `PROGRESS.md` Open
   questions log item 24 (same question).*
2. **Is the `ClockWorkBridge`/`DataSyncBridge.svc` separate named-pipe process actually deployed/running
   anywhere**, given nothing in this decompile calls its operations (including the one Hangfire job whose name
   merely resembles it)? Legacy/retired, or caller simply outside this decompile?
   *Sources: `modules/M19-data-sync-integration.md` Open question 2 (CW-M19-024); `PROGRESS.md` Open questions
   log item 25 (same question).*
3. Is `IDataMigration` still used at all (e.g. by a TechnoPro-internal onboarding tool not in this decompile),
   or is it entirely vestigial — with `MigrateCourses`/`MigrateTestsAndExams` never finished because they were
   never actually needed?
   *Sources: `modules/M19-data-sync-integration.md` Open question 3.*
4. **Is `MergeDuplicateCoursesManager` ever run today** — by a separate internal/support tool not in this
   decompile, or has duplicate-course cleanup simply never been needed? It has no WCF contract, UI, or job of
   any kind at all (not just an unreached UI layer — the most thoroughly unreachable non-trivial feature found
   in the whole project).
   *Sources: `modules/M19-data-sync-integration.md` Open question 4 (CW-M19-034–039); `PROGRESS.md` Open
   questions log item 26 (same question).*
5. What, operationally, limits who can call `IUnivDataAccess.ExecuteNonQuery` (arbitrary parameterized SQL) or
   any other operation in this module, given zero server-side permission checks exist? Is network-level access
   to the WCF endpoint the only real control?
   *Sources: `modules/M19-data-sync-integration.md` Open question 5 (Business rule 7).*
6. Is `RunBatchDataSyncForOldCourses`/`ImportOldCourses` ("old courses") still an active, separate code path
   for some data source, or dead legacy from an earlier SIS integration?
   *Sources: `modules/M19-data-sync-integration.md` Open question 6 (CW-M19-019).*
7. **Confirm whether the real-world "~4 hour batch sync" is specifically the per-student sequential loop
   traced here**, and whether the dead 4-way-parallel code path (`DoDataSyncWithParallelProcessing`) was ever
   intentionally disabled or just forgotten — re-enabling it could be a quick, low-risk performance win worth
   testing even before a full rebuild. Also: is `LastDataSyncControlId` (scoping to changed students only)
   already used operationally to reduce the per-run student count?
   *Sources: `modules/M19-data-sync-integration.md` Open question 7; `PROGRESS.md` Open questions log item 27
   (same question).*
8. Does UVic actually use the `ReportFunctions/ClockWorkDataSync`/`ReportFunctions/DataSync` subtrees — a
   third, WinForms-local reimplementation of course-sync types, separate from both
   `DataSyncCourseManager` and the dead `FlatFileSyncUtility`? Extends M18's "ReportFunctions runs its own
   legacy pre-WCF engine" question specifically to data sync.
   *Sources: `modules/M19-data-sync-integration.md` Open question 8.*
9. **The `cal_acoms` schema (6 tables: `accommodations`, `advisors`, `course_netlinks`,
   `letter_accommodations`, `letters`, `student_advisors`) — is the one-way daily sync into CAL ACOMS (a known
   institutional pain point per `CLOCKWORK_FEATURE_MAP_PLAN.md` §8.3, via a destination-side Oracle package
   `PKG_CLOCKWORK_LOAD`) still running today?** All 6 tables are schema-complete (Banner-SIS-shaped columns
   like `spriden_id`) but hold **zero rows**, have **no FK relationships to anything**, and are touched by
   **no stored procedure/view/function anywhere in the live database or this decompile's C#** — a sync surface
   this review cannot trace from either the Clockwork-code or Clockwork-DB side. Confirm operationally whether
   it still runs (a SQL Agent job not captured in this export, a linked-server pull from Oracle, an external
   ETL tool, or a scheduled task entirely outside the database), runs elsewhere, or was decommissioned.
   *Sources: `modules/M19-data-sync-integration.md` Phase 4 live-database findings + Open question 9;
   `PROGRESS.md` unnumbered Phase-4 addendum ("`cal_acoms` schema identified...") immediately below the
   numbered Open questions log.*
10. Is the `sp_DataSync_LoadCustomCourses` mismatch (live body returns a paginated `people` listing, not
    course data, despite backing `CreateLookupCoursesFromCustomCoursesTable`) a known, already-worked-around
    issue, or a live latent bug? If that course-catalog-bootstrap path is ever actually invoked in production,
    confirm what currently happens (most likely an exception when course-parsing code looks for columns like
    `course`/`subject` that don't exist in a `people` result set).
    *Sources: `modules/M19-data-sync-integration.md` Open question 10 (Phase 4 finding).*
11. Do multiple historical `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops` rows ever actually exist
    for the same `(personid, controlid)` pair in production? If so, the `_InsertOrUpdate` procs' unscoped
    `UPDATE` (no `dataid` filter) would silently overwrite every historical row with the latest intake value —
    worth a direct `GROUP BY ... HAVING COUNT(*) > 1` check against production.
    *Sources: `modules/M19-data-sync-integration.md` Open question 11 (Phase 4 finding).*

### M20 — Jobs and scheduling engine

(Open questions 1–2 in the module file are marked **RESOLVED by Phase 4** — Hangfire is confirmed bootstrapped
somewhere outside this decompile, and `ClockWorkServerJob` is confirmed live while `ClockWorkDailyJob` is
confirmed retired. Not repeated here as open items.)

1. **Is there genuinely no staff-facing screen for `ClockWorkServerJob` administration today?** Full WCF+REST
   client-manager plumbing exists (`ClockWorkServerJobClientManager`/`ClockWorkServerJobRestClientManager`) and
   job-type attributes name specific WinForms control types (`CtrlClockWorkServerJobEmailReminderParameters`,
   `CtrlClockWorkServerJobReportParameters`), but no `Form`/`UserControl` by any such name and no caller of
   either client-manager class exist anywhere in `ClockWorkAPI`/`DynamicScreens`. Confirm whether IT staff
   manage jobs exclusively via direct DB edits, a tool not in this decompile, or a fixed set configured once at
   install time.
   *Sources: `modules/M20-jobs-scheduling.md` Open question 4; UI entry points section.*
2. Who, operationally, is allowed to create/edit/run/disable jobs, given no permission check exists in code
   (the same open question M18 raised for Reports)? Informally restricted to a small IT/admin group?
   *Sources: `modules/M20-jobs-scheduling.md` Open question 5.*
3. Were `ProcessKilled`/`StoppedWhileStillRunning`/`eClockWorkServerJobResult.Timeout` and the per-job `Timeout`
   field ever functional (implying a "stop a running job" admin action no longer in this codebase), or were
   they always aspirational and never implemented?
   *Sources: `modules/M20-jobs-scheduling.md` Open question 6.*
4. Is `SynchronizeServerRecurringJobs()` meant to run somewhere this decompile doesn't cover (a manual admin
   "resync" button in the missing desktop client, or a startup hook in whatever hosts the Hangfire worker), or
   is it genuinely dead code?
   *Sources: `modules/M20-jobs-scheduling.md` Open question 7.*
5. If `ClockWorkDailyJob` is/was live, where is/was the actual Windows Scheduled Task definition that calls
   `RunDailyJob`? The live-schema export confirms the *system* ran extensively in the past (historical result
   rows) and is now retired (empty task table), but can't show whether the external OS-level trigger entry
   still exists (now firing into a no-op) or was removed at the same time.
   *Sources: `modules/M20-jobs-scheduling.md` Open question 3.*
6. **Given the batch-job chain always force-reports `Success` regardless of real step outcomes, confirm with
   staff whether job failures have gone unnoticed historically.** Already **partially confirmed** via the Phase
   4 DB export: the most recent 200 execution-log rows (2026-07-30 through 2026-11-04) are 100% `Success` — a
   clean log, but this is equally consistent with "jobs are genuinely fine" and "failures are real but
   invisible to this specific log," since that's exactly the bug this module found. Worth asking staff directly
   whether e.g. reminder emails or calendar pushes have ever silently stopped arriving.
   *Sources: `PROGRESS.md` Open questions log item 28 (partially-confirmed addendum) — this module's own file
   documents the underlying mechanism (rule 4) without restating this specific human-facing question as a
   numbered Open question, so it is carried here from `PROGRESS.md` only.*

---

## Part 2 — Bug register baseline (already-documented, pre-existing findings)

All tagged **VERIFIED** (carried forward from prior sessions' code reading, per
`synthesis/improvement-opportunities.md` and the module files' own "Pain points" sections).

### M17

1. **Constructor bug silently discards every template-group-meaning's declared email-vs-document type.**
   `TemplateGroupMeaningAttribute`'s constructor takes a `TemplateType` argument but its body unconditionally
   stores `eTemplateType.Unknown` regardless. *Evidence: `improvement-opportunities.md` §5 item 10, §6 M17;
   `modules/M17-documents-templates-email.md` Business rule 3, Pain points.* (Re-verified in Part 3 below with
   an exact file/line citation.)
2. **The physical `emailtemplates` table has drifted from its own column names**: the "email behind document"
   write path stores the *subject* in the column literally named `eattachments`, and the *attachments* XML in
   the column named `warningifmissingcodes`; `errorifmissingcodes` is reused to store the field-mapping
   dictionary. *Evidence: `improvement-opportunities.md` §5 item 10, §6 M17.* (Re-verified in Part 3 with exact
   SQL-statement line citations.)
3. **Two structurally identical Aspose-based document-merge implementations exist, and one — the
   `Common.DAO.MergedDocumentWord/Text/Pdf` family — is entirely dead**, never named by the one attribute that
   decides which implementation to load. *Evidence: `improvement-opportunities.md` §6 M17.*
4. **The batch accommodation-letter-expiry-notification feature is fully implemented against real settings and
   real SQL, but has no confirmed trigger of any kind** — not even exposed over its own WCF contract (which
   exposes only the read side, `GetBatchLetterSentDates`). *Evidence: `improvement-opportunities.md` §6 M17.*
5. **The email-history audit log is architecturally write-only** — one `LogItem` method, no load/query
   counterpart anywhere, despite the data being encrypted at rest as if meant to be retrievable. *Evidence:
   `improvement-opportunities.md` §6 M17.*
6. **`MailMergingManager` is a single ~7,100-line class with on the order of 250 near-identical per-merge-code
   switch branches**, one manager instance reaching into a dozen other modules' managers directly. *Evidence:
   `improvement-opportunities.md` §6 M17.* (Spot-checked for genuine logic divergence in Part 3 — two real bugs
   found among the near-duplicates, see below.)

### M18

1. **No server-side authorization on any report operation; "Execute C#" has no real sandbox.** Zero permission
   checks on any of 26 `IReport` WCF operations; both "Execute C#" compiler paths accept any
   `imports`/`import` line the script author writes with no validation, and the legacy path's default
   references alone include the main DB layer, raw OLEDB, encryption, LDAP/AD, and WinForms. *Evidence:
   `improvement-opportunities.md` §1 item 1, §6 M18; `modules/M18-reports-engine.md` Business rules 1,4–6.*
   (Gone one level deeper in Part 3 — exact compiler classes and reference lists cited, plus a previously-
   undocumented cache defect.)
2. **Two unrelated, disconnected generations of `SummaryManagement` exist with zero bridge between them**, one
   shipping non-Clockwork demo data (club/event management sample rows) inside a production assembly.
   *Evidence: `improvement-opportunities.md` §6 M18.*
3. **`MonitoringLists` is fully shaped (entity, DTO, mapper, XML (de)serializer, a dedicated setting) but has
   no manager, DAO, service, or caller anywhere** — scaffolded down to the serialization layer and then
   abandoned. *Evidence: `improvement-opportunities.md` §6 M18.*
4. **Report parameters for the one web runner page travel in the URL query string**
   (`report.aspx?rid=...&pp=...`, backtick-delimited), risking exposure in browser history/proxy logs/referrer
   headers. *Evidence: `improvement-opportunities.md` §6 M18.*

### M19

1. **`IUnivDataAccess.ExecuteNonQuery`/`Fill`/`ExecuteScalar` accept arbitrary caller-supplied SQL text with
   zero query validation and zero server-side permission check**, defaulting to Clockwork's own production
   database rather than an external one. *Evidence: `improvement-opportunities.md` §1 item 5, §6 M19.* (This
   is the `IUnivDataAccess`/`UnivDataAccessManager` stack already traced centrally — see Part 3's pre-supplied
   findings, which this item summarizes.)
2. **The intake-to-account field-copy procedures pick the newest historical value by sort order but then
   `UPDATE` with no row-id filter** — a latent risk of silently overwriting more history than intended, in a
   path confirmed to run on every finalized intake registration (2,657 live `people_intake` rows). *Evidence:
   `improvement-opportunities.md` §5 item 2; `modules/M19-data-sync-integration.md` Phase 4 findings.*
3. **`sp_DataSync_LoadCustomCourses`'s live body has drifted entirely from its name** — it returns a
   paginated `people` listing (not course-staging data), dated 2014-11-21 vs. the sibling intake procs'
   2026-10-08 recreation date. *Evidence: `improvement-opportunities.md` §5 item 13; `modules/
   M19-data-sync-integration.md` Phase 4 findings.*
4. **The "~4 hour batch sync" has a precise, reproducible code explanation**: hardcoded sequential per-student
   loop with a working 4-way-parallel alternative sitting unused behind a dead `UseSingleThread` flag, and —
   more fundamentally — every student costs at least one (usually two) full Reports-engine executions of its
   own. *Evidence: `improvement-opportunities.md` §2, §6 M19.*
5. **All three of Phase 1's "university connectivity" mechanisms are dead/unreached** —
   `FlatFileSyncUtility` (superseded, zero callers), `ClockWorkBridge`'s named-pipe bridge (zero callers), and
   `UnivDataAccessManager` (no confirmed caller, defaults to Clockwork's own DB). Real SIS connectivity runs
   entirely through the Reports engine (M18). *Evidence: `improvement-opportunities.md` §6 M19.*
6. **`MergeDuplicateCoursesManager` is the most thoroughly unreached non-trivial feature found in the whole
   project** — not just a UI gap but a complete absence of any WCF contract, service, client-manager, or job.
   *Evidence: `improvement-opportunities.md` §6 M19.*
7. **`RemoveLookupCourse`'s "remove" disables all triggers on `lucourses` and shifts the duplicate's dates 20
   years into the past rather than deleting the row** — bypasses whatever change-tracking those triggers exist
   to enforce. *Evidence: `improvement-opportunities.md` §6 M19.*

### M20

1. **The batch-job chain swallows every per-step exception and always force-writes `LastRunStatus=Success`**
   regardless of the step's real outcome — failures are invisible except in the separate execution-log table.
   *Evidence: `improvement-opportunities.md` §5 item 1; `modules/M20-jobs-scheduling.md` Business rule 4.*
   (Exact file/method citation, plus whether the "separate execution-log table" is itself trustworthy, in
   Part 3 below.)
2. **No permission check anywhere on `IClockWorkServerJob`/`IDailyJob` operations** (create, schedule, run-now
   any job — including a job *type* that executes arbitrary admin-supplied raw SQL). *Evidence:
   `improvement-opportunities.md` §1 item 6.*
3. **Systemic pattern across M18/M19/M20/M22**: none of these modules' most powerful operations (arbitrary
   SQL/C# execution, job scheduling, `IWebSettings`/`ILicensing`/`IUpdater`/`IServerCache`/
   `IMiscTableSettings`) has any server-side permission check — one systemic gap, not several separate ones.
   *Evidence: `improvement-opportunities.md` §1 item 7.*
4. **A genuinely interrupted run (worker crash/process recycle) has no terminal state at all** — stays
   `Running` with no end time until the next run overwrites it, because `ProcessKilled`/`Timeout`/
   `StoppedWhileStillRunning` are declared but never assigned. *Evidence: `improvement-opportunities.md` §6
   M20; `modules/M20-jobs-scheduling.md` Business rule 5.*
5. **`IsSystemJob` has no protective effect** — a vendor-shipped job can be edited/disabled/deleted through
   the same generic API as any staff-created one, unlike M18's analogous `IsTechnoProReport`/`IsTechnoProGroup`
   which *do* get tamper/reorder protection. *Evidence: `improvement-opportunities.md` §6 M20; Business rule 7.*
6. **`SynchronizeServerRecurringJobs()` is fully implemented, logging-rich, self-healing code with zero
   callers anywhere.** *Evidence: `improvement-opportunities.md` §6 M20; CW-M20-012.*
7. **The Hangfire bootstrap that makes any of this actually execute could not be located anywhere in this
   255-folder decompile**, even though live data proves the scheduled work does run — it exists entirely
   outside this decompile. *Evidence: `improvement-opportunities.md` §6 M20 (RESOLVED-by-Phase-4 framing in
   the module file itself).*

---

## Part 3 — New findings (interface/implementation tracing)

### M19 `IUnivDataAccess` — traced centrally by orchestrator (verbatim, folded in per instructions)

These six findings were produced by the orchestrator's own central trace of
`Common.Core.UnivDataAccess/UnivDataAccessManager.cs` → `Common.DAO.UnivDataAccess.Impl/UnivDataAccessDAO.cs`
and were **not** re-read by this pass. Tag: **VERIFIED** — "(traced centrally by orchestrator)".

1. **`FillReturnIdentity` retrieves the new row id via `@@identity`, not `SCOPE_IDENTITY()`** — wrong if any
   trigger inserts into another identity-column table concurrently. *(traced centrally by orchestrator)*
2. **`ExecuteScalar` silently coerces any non-`int` scalar result to `0` with no error** — a real
   `SUM`/`COUNT(bigint)`/string/GUID result is indistinguishable from a legitimate zero. *(traced centrally by
   orchestrator)*
3. **`DoesTableExist`/`DoesColumnExist` build SQL by raw string-concatenating their `tableName`/`colName`
   arguments directly into the query text** — no parameterization (SQL-injection vector if either argument is
   ever influenced by a non-admin value) — **and** swallow every exception silently with zero logging.
   *(traced centrally by orchestrator)*
4. **`ExecuteNonQuery`/`ExecuteScalar`/`ExecuteReader` have NO try/catch at all** (unlike `Fill`), so any SQL
   exception from a raw write — the dominant write path across the whole application per M19's own findings —
   propagates completely unlogged at this layer. *(traced centrally by orchestrator)*
5. **`ExecuteReader` hands back a live, open `SqlDataReader` with no `using`/try-finally in the DAO itself** —
   a connection-pool leak risk entirely dependent on every caller's own discipline. *(traced centrally by
   orchestrator)*
6. **The connection provider is hardcoded to `"Provider=SQLOLEDB;"`** — a Microsoft-deprecated, unsupported
   OLE DB driver for SQL Server. *(traced centrally by orchestrator)*

**M18 connection confirmed by this pass**: `Common.Reports.Core/Common/DatabaseReportManager.cs` (the
`IDatabaseReportManager` implementation reachable from inside a report's "Execute C#" step via the "RO" helper
layer) is **not a separate implementation** — its constructor does
`this._dataAccessManager = new UnivDataAccessManager(...)` and every one of its 7 operations
(`DoesTableExist`, `DoesColumnExist`, `GetSQLCommandParametersFilledIn`, `FillReturnIdentity`, `Fill`,
`ExecuteScalar`, `ExecuteNonQuery`, `ExecuteReader`) is a one-line pass-through to that same
`UnivDataAccessManager` instance. **All six findings above apply identically** to any report script that
resolves `IDatabaseReportManager` — there is no independent bug surface here, just the same bugs reachable
through a second front door. *File: `Common.Reports.Core/Common/DatabaseReportManager.cs:18-78`.* **VERIFIED.**

---

### M17 — new findings

**M17-NEW-1. Copy-paste bug: `COURSE_PrimaryInstructorNames` gates on the wrong field, silently dropping
instructor names.**
`MailMergingManager.TryToMailMergeCourseInfo`, case `eMailMergeCode.COURSE_PrimaryInstructorNames`
(`Common.Core/TechnoPro/Common/Core/MailMerging/MailMergingManager.cs:4121-4141`): for each course, it calls
`lookupCourse4.GetPrimaryInstructor()` and then gates whether to add that instructor's **name** to the result
list on `!string.IsNullOrEmpty(primaryInstructor7.Email)` (line 4131) — the exact emptiness check used by the
immediately-preceding, structurally-identical case `COURSE_PrimaryInstructorEmails` (lines 4065-4085), which
correctly checks `Email` before adding `Email`. In the `Names` case the *value added* was changed from
`.Email` to `.Name` (line 4134), but the *gating condition* was never updated to match.
**Concrete failure scenario**: a course's primary instructor has a `Name` set but no `Email` on file (plausible
— sync/import doesn't always populate email) → the merge code `#COURSE_PrimaryInstructorNames#` silently omits
that instructor's name from the comma-joined list entirely, even though the name is available, purely because
their email happens to be blank. This directly affects accommodation letters/documents that use this code to
list a course's instructor(s) by name.
**VERIFIED** — read directly; the mismatched field reference is unambiguous.

**M17-NEW-2. `break` instead of `return true` in the accommodation-codes switch — one branch reports
"unhandled" after correctly resolving its value, triggering a needless (and in other conditions, destructive)
fallback.**
`MailMergingManager.TryToMailMergeBaseBulitInAccommodationRelatedCodes`, case
`eMailMergeCode.ACCOMMODATIONS_AccommodationsApprovedExam`
(`Common.Core/TechnoPro/Common/Core/MailMerging/MailMergingManager.cs:5179-5185`): correctly computes the
approved-exam-accommodations list and calls `Code.Item.SetMailMergeValue(...)`, then does `break;` — unlike
all four structurally identical sibling cases in the same switch (`AccommodationsApproved`,
`...ApprovedProf`, `...ApprovedOther`, `...ApprovedReport`, lines 5165-5199), each of which ends with
`return true;`. Because this switch has no `default:` label, `break` falls through to `flag2 = false;`
(line 5327) and the method returns **`false`** — "I did not handle this code" — despite having just set the
correct value.
Traced the caller (`MailMergingManager`'s main `LookupCodeValues` dispatch chain,
`MailMergingManager.cs:6565-6585`): when this method returns `false`, the dispatch chain unconditionally falls
through into the next fallback (`GetAccommodationTemplateData`/DynamicForms-template matching by control id,
lines 6570-6585), which only overwrites the already-set value if it happens to find a non-empty match for the
same `cids`. For `ACCOMMODATIONS_AccommodationsApprovedExam` specifically, this fallback is very unlikely to
find anything (it is not a DynamicForms control-backed code), so in the common case the already-correct value
likely survives by coincidence — **but** this is confirmed to be inconsistent with all 4 sibling cases, wastes
a redundant lookup on every resolution of this one code, and means a future caller/rebuild that trusts the
boolean return value (rather than inspecting `Code.Item` directly) would incorrectly conclude the code was
never resolved.
**VERIFIED** for the control-flow defect itself (unambiguous: 1 of 5 textually-parallel cases uses the wrong
exit mechanism). **UNVERIFIED** whether this is ever visibly wrong in a real generated letter — depends on
exactly what happens after the full dispatch chain exhausts all fallbacks still showing `flag2=false`, which
extends further than this pass traced in the 7,114-line file.

**M17-NEW-3. `EmailDAO.ParseAuthenticationMethods`/`ParseAuthenticationOptions` check the wrong variable —
multi-value SMTP auth settings can never parse, and single values are fragile to whitespace.**
`Common.DAO.MailBeeEmail/EmailDAO.cs:52-78` (`ParseAuthenticationMethods`) and `:81-107`
(`ParseAuthenticationOptions`): both methods split the input string `s` on commas into per-token `text`
values, then on every loop iteration check `Enum.IsDefined(typeof(AuthenticationMethods), s)` —
**`s`, the original, un-split, un-trimmed whole string — not `text`, the current token** (lines 64 and 93).
`Enum.IsDefined` requires an exact member-name match, so:
- Any comma-separated multi-flag value (e.g. `"Login,Plain"`, intended to OR two auth methods together) always
  fails `IsDefined` (since `"Login,Plain"` is not itself a member name) — the loop body that would `Enum.Parse`
  and OR the individual tokens together is **never reached for any multi-value input**, and the method returns
  `null`.
- Even a single value with incidental leading/trailing whitespace (e.g. `"Login "` from a careless admin
  settings edit) fails the same way, because `s` is checked un-trimmed while `text` is trimmed.
When the method returns `null`, `EmailDAO.GetMailer` (lines 118-127) silently substitutes its own
auto-selected default (`AuthenticationMethods.Auto`/`.None`, `AuthenticationOptions.TryUnsupportedMethods`)
instead of the administrator's configured value — with **no exception, warning, or log entry anywhere**. Since
`EmailDAO` is the one live SMTP engine behind every outbound Clockwork email (confirmed in M17's module file),
a configured multi-method or whitespace-padded `AuthenticationMethods`/`AuthenticationOptions` setting is
silently discarded and replaced by a guess, with the only visible symptom being a generic SMTP
authentication failure (or, worse, a different-than-intended auth method succeeding) that gives no hint the
setting was never actually applied.
**VERIFIED** — read directly; `s` vs. `text` is unambiguous in both methods, which share the identical bug.

**M17-NEW-4. `EmailDAO` mutates process-wide static MailBee state (`Global.FipsMode`) per call, with no
locking — a race condition under concurrent sends with differing settings.**
Both `EmailDAO` constructors (`Common.DAO.MailBeeEmail/EmailDAO.cs:28-36`, `:39-44`) unconditionally set the
static `MailBee.Global.FipsMode = true` and `Global.LicenseKey = "..."` on every instantiation; `GetMailer`
(line 114-117) then conditionally flips `Global.FipsMode = false` if the *current call's* `TPSmtpClient
.EnableNonFipsAlgorithms` is set. `Global.FipsMode` is a MailBee library-wide static property, not
per-instance/per-thread state, and nothing in this class (or its callers, so far as traced) synchronizes
access to it. In a multi-threaded WCF host handling concurrent `SendEmail(s)` calls with different
`TPSmtpClient` settings (e.g. one override-settings send with `EnableNonFipsAlgorithms=true` racing an
ordinary send that expects FIPS mode), one thread's in-flight send could observe the other thread's FIPS-mode
setting rather than its own.
**UNVERIFIED** — the unsynchronized global-mutable-state pattern is confirmed by direct reading (unambiguous),
but whether this institution's deployment ever actually drives concurrent sends with differing
`EnableNonFipsAlgorithms` values (the only condition under which the race is observable) was not traced.

**M17-NEW-5. No recursion-depth/cycle guard on nested-template merges — a self-referential `InsertedDocumentInfo`
chain would `StackOverflowException` the whole server process.**
`MailMergingDocDAO.GenerateSingleOutputDocument`
(`Common.DAO.SpireDoc.Impl/MailMergingDocDAO.cs:257-351`): when a merge code resolves to an
`InsertedDocumentInfo` (meaning "insert this other template's merged output here," line 282-295), the method
recursively calls **itself** (line 292) to render the referenced template, using the *same* `codes` list from
the outer call, with no tracking of which `TemplateId`s have already been visited in the current call chain
and no depth limit. If Template A inserts Template B, and (directly or via a longer chain) B's content — or A
itself — resolves a code that inserts A again, this recurses without bound. `StackOverflowException` cannot be
caught in .NET and terminates the process immediately, meaning this would crash the entire ClockWorkServer
process, not just fail one document-generation request.
**VERIFIED** for the code-level absence of any cycle/depth guard (unambiguous on reading). Practical trigger
requires a specific (self-referential) template-authoring configuration, which this pass has no evidence
either confirms or rules out in the live template set.

**M17-NEW-6. Wrong loop-bound variable in the mailing-label trailing-cell-clear logic.**
`MailMergingDocDAO.GenerateOutputFileMailingLabels`
(`Common.DAO.SpireDoc.Impl/MailMergingDocDAO.cs:211-223`): after filling the label grid, leftover trailing
cells in the partially-filled last row are cleared via
`for (int m = num3; m < table.Rows.Count; m++) { for (int n = 0; n < table.Rows[n].Cells.Count; n++) { ... table.Rows[m].Cells[n] ... } }`
— the **inner loop's bound check** re-indexes the table by `table.Rows[n]` (`n`, the *column*-index counter)
instead of `table.Rows[m]` (`m`, the row actually being cleared, which the loop body itself correctly uses at
`table.Rows[m].Cells[n]`). For a uniform-column label grid where every row happens to have the same cell count
this is harmless by coincidence; for a label template whose row count is smaller than its column count,
`table.Rows[n]` eventually indexes past the end of the table and throws. This specific throw **is** caught by
the method's own surrounding `try/catch` (lines 191-228, logged only as a `CWLogger.Logger.Warn`), so it does
not crash the request — but it means the trailing-cell clear silently aborts partway through, leaving some
trailing label cells on the generated sheet with stale leftover content (e.g. placeholder/sample text from the
master row) instead of being blanked.
**VERIFIED** — read directly; `table.Rows[n]` vs. `table.Rows[m]` in the loop condition is unambiguous.

**M17-NEW-7. `GenerateDocumentFromPrintCodes` has no exception handling at all (unlike its two sibling
methods), and a malformed `printItems` ordering throws an unhandled `NullReferenceException`.**
`MailMergingDocDAO.GenerateDocumentFromPrintCodes`
(`Common.DAO.SpireDoc.Impl/MailMergingDocDAO.cs:959-1148`) has **zero try/catch** anywhere in its 190 lines —
in sharp contrast to its two siblings in the same class, `GenerateOutputFile` (lines 409-455) and
`GenerateOutputFileMailingLabels` (lines 73-254), both of which wrap their entire body in a try/catch and
return `null` on any failure. Additionally, the local `table` variable (`Table table = null;`, line 986) is
only ever assigned inside the `case eDocumentPrintItemType.TableStart:` branch (line 1049); if the caller's
`printItems` list ever contains a `Regular` item (line 999: `TableRow tableRow = table.Rows[num + 1];`) before
any `TableStart` item has appeared, `table` is still `null` and the call throws an unhandled
`NullReferenceException` straight through the DAO/Manager/WCF boundary — a different failure mode (crash vs.
silent null) from its two siblings, for the same class of caller-data-dependent input.
**VERIFIED** — read the full method; confirmed no try/catch anywhere and confirmed the null-until-`TableStart`
hazard. Whether any current caller ever actually supplies a malformed `printItems` ordering was not traced
(this feature's own callers were already flagged by M17's module file as not fully confirmed).

**M17-NEW-8. `GenerateOutputFile`/`GenerateOutputFileMailingLabels` swallow every exception into a silent
`null` return.**
Both methods (`Common.DAO.SpireDoc.Impl/MailMergingDocDAO.cs:409-455` and `:73-254`) catch `Exception` broadly
around their entire body and, on any failure (corrupt template bytes, an Aspose/Spire licensing or rendering
error, a bad merge-code value, anything), log via `CWLogger.Logger.Error`/`.Warn` and return `null` — with no
distinguishing error detail passed back to the caller at all. Any caller that forwards a `null` `BinaryFile`
without an explicit, meaningful null-check (e.g. straight into an email attachment or a file-download response)
would surface a generic downstream null-reference error or a silently empty/missing document, with the actual
cause visible only in server logs that students/instructors/most staff never see.
**VERIFIED** for the swallow-into-`null` pattern itself (read directly, unambiguous). **UNVERIFIED** how
gracefully the upstream caller (`MailMergingDocManager.OutputFile`/`AutoMailMergeAccommodationLetter` etc.)
actually handles a `null` result — that chain was not re-traced in this pass.

**M17-NEW-9. `TemplateManager.UpdateTemplate` null-guards a *comparison* but not the *call* that follows —
updating a template's title/field-mappings without an explicit `Group` throws.**
`Common.Core/TechnoPro/Common/Core/Templates/TemplateManager.cs:189-220`: line 192 defensively computes
`text = (Template.Group == null) ? "" : Template.Group.TemplateGroupId` purely for the *comparison* that
decides whether anything changed (line 194). But if that comparison trips `flag = true` (title, group, or
field-mappings differ) it calls, at line 197:
`this.UpdateTemplateTitleAndGroup(Template.TemplateId, Template.Group.TemplateGroupId, ...)` —
dereferencing **`Template.Group.TemplateGroupId` directly, unguarded**, not the null-safe `text` local
computed one line above for exactly this purpose. A caller that builds a `Template` to update only the title
or only the field-mappings (reasonably leaving `Group = null` since it isn't being changed) hits a
`NullReferenceException` and the whole update aborts — even though the method's own logic clearly anticipated
and handled a null `Group` as a valid input shape, just not at this particular call site. This is the exact
method the module doc's already-documented `emailtemplates` column-drift finding (Part 2 item 2 above)
transitively calls — confirming `TemplateManager.UpdateTemplate` → `TemplateDAO.ReplaceTemplateEmailBehindDocument`
(`Common.DAO.Impl/Common/DAO/Impl/Templates/TemplateDAO.cs:594-645`, the `eattachments=@esubject` /
`warningifmissingcodes=@eattach` swap at line 643) as the precise call chain and SQL statement behind that
baseline finding.
**VERIFIED** — read directly; the unguarded `Template.Group.TemplateGroupId` one line below a guarded
equivalent is unambiguous. Real-world reachability depends on the still-open "no confirmed UI caller for
template authoring" question (Part 1 above) — if nothing actually calls `UpdateTemplate` today, this is latent,
not actively biting.

**Supporting confirmation (not a new bug)**: `TemplateDAO.GetEmailBehindDocumentTemplateFromReader`
(`Common.DAO.Impl/Common/DAO/Impl/Templates/TemplateDAO.cs:321-327`) computes
`flag3 = ReaderContainsColumn(reader,"bodytype") || reader["bodytype"] is DBNull` and then, if `flag3`, casts
`(int)reader["bodytype"]` — backwards logic (should guard *against* DBNull, not *on* it; a literal DBNull
value would throw `InvalidCastException` on the cast). Checked the live schema
(`FeatureMap/data-model/db-export/01-tables-and-columns.csv`): `EmailTemplates.BodyType` is `is_nullable=0`
with `default_value=((0))`, so this cannot currently be hit against production data — confirmed not to be a
live-biting bug today, only a backwards-but-dead guard. Not escalated to a numbered finding above given zero
current impact, but worth a rebuild not copying this logic verbatim.

---

### M18 — new findings

**M18-NEW-1. The modern "Execute C#" compiler's cache is structurally dead — every execution recompiles from
scratch — and the shared cache dictionary it never successfully uses is also not thread-safe despite its name.**
This directly revises Business Rule 7 in `modules/M18-reports-engine.md` ("cached indefinitely per (code,
compilerType) combination... `CustomCompiler<P,R>`'s static `ThreadSafeDictionary`"), which assumed the cache
works because the plumbing *looks* like a cache. Tracing the two classes involved:
- `Common.DynamicCompiler/CustomCodeCacheKey.cs:25-80` overloads `operator ==`/`operator !=` with full
  value-equality logic (comparing `CompilerType`, `CompilerTypeSecondary`, the code text, and the imports
  list) — but **never overrides `object.Equals()` or `object.GetHashCode()`**.
- `Common.DynamicCompiler/CustomCompiler.cs:85-117` (`CompileCode`) calls
  `cachedCompilers.ContainsKey(key)`/the indexer on a `ThreadSafeDictionary<CustomCodeCacheKey,
  CustomCodeCacheValue>` (a `Dictionary<S,T>` subclass — see next bullet), and
  `GetCurrentCodeCacheKey()` (lines 120-128) constructs a **brand-new** `CustomCodeCacheKey` instance on
  every single call.
`Dictionary<TKey,TValue>`'s `ContainsKey`/indexer/`Add` use `EqualityComparer<TKey>.Default`, which — because
`CustomCodeCacheKey` is a plain reference type with no `IEquatable<T>` and no `Equals`/`GetHashCode`
override — falls back to `object`'s default **reference** equality/identity hash. The carefully-implemented
`==` operator is simply never consulted by the dictionary. Result: a lookup for a key object constructed this
call can never match a key object stored on a previous call, **even for byte-identical C# script text** — the
cache always misses, and every single "Execute C#" (modern path) report-function execution pays the full cost
of `CSharpCodeProvider.CompileAssemblyFromSource` from scratch, contradicting the module's own prior
documentation of this as a working, if blunt, cache.
- Separately: `Common.DataStructure/ThreadSafeDictionary.cs` is, in its entirety,
  `public class ThreadSafeDictionary<S, T> : Dictionary<S, T> { }` — an empty subclass adding **no
  synchronization whatsoever**. `CustomCompiler<P,R>.CachedCompilers` is a `private static` instance of this
  type (one per closed generic `CustomCompiler<P,R>`), mutated from `SetAssemblyToCache`/
  `ClearCurrentCodeCacheKey` (lines 60-80) with no `lock`/`Monitor`/concurrent-safe type anywhere in the class.
  A plain `Dictionary<TKey,TValue>` is not safe for concurrent `Add`/`Remove` calls from multiple threads
  without external synchronization; concurrent "Execute C#" step executions (plausible given the live
  `SearchInfoExecuteLog`'s 119,337 recorded executions) racing on this shared static dictionary risk a thrown
  `ArgumentException`/`InvalidOperationException` or corrupted internal dictionary state — independent of,
  and compounding, the cache-never-hits defect above.
By contrast, the **legacy** "Execute C#" path's cache
(`Common.Core/TechnoPro/Common/Core/DynamicCompile/DynamicCompileManager.cs:106-126`, keyed by
`"DynamicCompileCode_" + cCode.GetHashCode()` in an `ICacheStorageManager`) **does** work correctly — it
re-verifies `cCode.Equals(dynamicCompileAssembly.Code)` after a hash-keyed hit before trusting it (line 118),
correctly guarding against hash collisions. So the two "Execute C#" variants' caching behavior is not merely
"two different lifetimes" as previously documented, but "one correct cache and one completely non-functional
one," an asymmetry not previously surfaced.
**VERIFIED** — read `CustomCodeCacheKey.cs`, `CustomCompiler.cs`, and `ThreadSafeDictionary.cs` directly; the
missing `Equals`/`GetHashCode` override and the bare `Dictionary<S,T>` subclass are unambiguous .NET semantics,
not a matter of interpretation.

**M18-NEW-2. `IDatabaseReportManager.ExecuteNonQuery` is confirmed to be the same `UnivDataAccessManager` stack,
not an independent implementation** — see the dedicated subsection above (directly answers the orchestrator's
explicit question). **VERIFIED.**

---

### M19 — new findings

**M19-NEW-1. `DataSyncBridgeClientManager.GetItemsFromStudentDataList` builds a result list it never returns
— the named-pipe bridge's two data-retrieval operations always return empty student data, independent of the
"no confirmed caller" question.**
`Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs:29-45`:
```
private IList<DataSyncBridgeStudentDataCollection> GetItemsFromStudentDataList(...)
{
    List<DataSyncBridgeStudentDataCollection> list = new List<DataSyncBridgeStudentDataCollection>();
    foreach (List<DataSyncBridgeStudentDataItem> list2 in items)
    {
        List<DataSyncBridgeStudentDataItem> list3 = new List<DataSyncBridgeStudentDataItem>();
        foreach (...) { list3.Add(...); }
        // list3 is never added to `list`, and goes out of scope here
    }
    return list;   // always empty — nothing was ever appended to it
}
```
The outer `list` (the method's actual return value) is declared once before the loop and **never appended to
anywhere inside it** — each iteration's `list3` is built up and then simply discarded. This method is called
by both `LoadStudentDataPreview` (line 18-26) and `LoadStudentDataAndCourses` (line 48-60) — the bridge's two
student-data read operations — meaning **both always return an empty student-data collection**, regardless of
what the `net.pipe://localhost/ClockWorkBridge/DataSyncBridge.svc` WCF service actually sent back over the
pipe. (`MoveLookupDataIntoClockWork`, the bridge's third operation, does not call this helper and is
unaffected.)
This directly answers the orchestrator's question for this class: independent of `DataSyncBridgeClientManager`
having zero confirmed callers today (per the module's CW-M19-024/Business rule 15), its own internal logic is
separately broken — even if a future rebuild or an external caller this review missed invoked it, the two
primary read operations would silently come back empty every time.
**VERIFIED** — read directly; `list` is provably never mutated after its declaration.

**M19-NEW-2 (minor, confirmed-harmless-today). `DataMigrationManager.IsAppointmentDateTimesOk`'s date-range
check compares calendar dates, not full timestamps — but a second, stricter check inside `MigrateAppointments`
catches the gap before any appointment is created.**
`Common.Core/TechnoPro/Common/Core/DataMigration/DataMigrationManager.cs:1610-1613`:
`IsAppointmentDateTimesOk` returns true if, among other checks, `app.EndDateTime.Date >= app.StartDateTime.Date`
— comparing only the **calendar date**, so a same-day appointment with an end time earlier than its start time
(e.g. 14:00–10:00 on the same day) passes this specific check despite being an inverted range. However,
`MigrateAppointments`'s own per-item validation later in the same pipeline
(`Common.Core/TechnoPro/Common/Core/DataMigration/DataMigrationManager.cs:1918`) re-checks with full
`DateTime` precision — `migrationAppointmentInternal4.EndDateTime < migrationAppointmentInternal4.StartDateTime`
— and correctly flags any such row `InvalidDateTimes` before an appointment is ever created, so the net
pipeline behavior is currently correct end-to-end despite the weaker first-pass helper. Flagged only because
`IsAppointmentDateTimesOk` is a standalone, independently-named helper that reads as a complete validator and
could mislead a future caller (or a rebuild re-using it alone, without the second check) into accepting a
same-day-inverted appointment.
**VERIFIED** for both the weaker check and the fact the second check currently compensates for it (both read
directly in the same pass); no live-biting defect currently exists in `MigrateAppointments` itself as a result.

**M19-NEW-3. Mapping deviation: `Common.Core.ApplicationSyncFactories` is M10 (calendar sync) territory, not
M19.** The orchestrator's brief lists this directory under M19 sources. Reading
`Common.Core.ApplicationSyncFactories/ApplicationSyncFactory.cs` (71 lines) confirms it is a small
Exchange-vs-Google-Calendar provider-selection factory (`GetSyncFactory`/`GetExchangeSyncFactory`/
`GetGoogleCalendarSyncFactory`, dynamically loading `Common.Core.Exchange`/`Common.Core.GoogleCalendar` by
`Assembly.Load` + reflection) for M10's calendar-sync subsystem — unrelated to M19's SIS student/course data
sync despite the similarly-general "sync" naming. No M19-relevant logic or bug found there; noted as a mapping
deviation per the task's instructions rather than folded into M19's findings. (The enum value name
`eApplicationSyncProviderName.MicrosofExchange`, missing a "t," is a cosmetic typo already implicitly covered
by M10's own domain, not re-flagged here.)

**Re-verified citations (already-documented, Part 2 baseline — confirmed re-findable, no new content)**:
- `sp_DataSync_LoadCustomCourses` (Part 2 M19 item 3) — re-confirmed present at
  `FeatureMap/data-model/db-export/05-object-definitions.csv` (grep match on `sp_DataSync_LoadCustomCourses`).
- `sp_DataSync_dataSyncIntakeData_Main_InsertOrUpdate`/`sp_intake_dataSyncIntakeData` (Part 2 M19 item 2) —
  re-confirmed present in the same export file.
- `DataMigrationManager.MigrateCourses`/`MigrateTestsAndExams` (Part 2 baseline, already fully documented) —
  re-confirmed by direct read: `MigrateCourses`
  (`Common.Core/TechnoPro/Common/Core/DataMigration/DataMigrationManager.cs:1539-1547`) pre-processes the
  student list (lines 1541-1545) then unconditionally `throw new NotImplementedException();` (line 1546);
  `MigrateTestsAndExams` (lines 1550-1553) throws immediately with no preprocessing at all. No new defect;
  precise line citation only.

---

### M20 — new findings

**M20-NEW-1. Architectural asymmetry confirmed: `ClockWorkServerJob`'s Core-layer manager exists, but lives in
a standalone top-level project, not nested inside `Common.Core` like its predecessor.**
Directly answers the orchestrator's specific verification request. `ClockWorkServerJobManager.cs` and all 7
`IClockWorkServerExecutingJob` implementations live in **`Common.Core.Jobs`** — a separate, standalone
top-level project (sibling to, not a subfolder of, `Common.Core`) — confirmed by directory listing:
`Common.Core.Jobs/ClockWorkServerJobManager.cs` and `Common.Core.Jobs/ExecutingJobs/*.cs` (7 files). This
breaks the convention every other module in this project (including this module's own older sibling) follows:
`ClockWorkDailyJob`'s manager correctly sits at
`Common.Core/TechnoPro/Common/Core/ClockWorkDailyJob/DailyJobManager.cs`. The DAO side for the modern system
*does* follow the normal nested convention
(`Common.DAO.Impl/Common/DAO/Impl/ClockWorkServerJob/ClockWorkServerJobDAO.cs`). So there is a genuine
Core-layer business-logic manager for the modern job system — contrary to a "DAO-only" guess — it is simply
organized as an independently-compiled project rather than a `Common.Core` subfolder, for reasons not
determinable from source alone (plausibly: Hangfire/third-party dependencies isolated to their own assembly,
or a later addition bolted on without being merged into `Common.Core` proper). **VERIFIED** (directory
structure fact, not inferred).

**M20-NEW-2. Precise citation for the already-documented force-success/exception-swallowing bug.**
`Common.Core.Jobs/ClockWorkServerJobManager.cs`, static method `RunClockWorkServerJobNow(ClockWorkServerOperationContext,
int)` (lines 263-338): the final Hangfire batch continuation (lines 328-337) unconditionally enqueues a call to
`UpdateClockWorkServerJobLastRunForEnd` with `Expression.Constant(eClockWorkServerJobResult.Success, ...)`
(line 334) — a hardcoded literal, not derived from any step's actual outcome. This continuation only runs
because every per-step execution is wrapped in a swallow-everything try/catch in the sibling static method
`ExecuteJobStep` (lines 351-389): the catch block (380-388) logs via `CWLogger.Logger.ErrorException` and
writes an execution-log entry with `eClockWorkServerJobResult.Error`, but **never rethrows** — so Hangfire's
`BatchContinuationOptions.OnlyOnSucceededState` (used both per-step at line 318 and for the final rollup at
line 337) never sees a faulted step and always proceeds to the hardcoded-`Success` write. **VERIFIED.**

**M20-NEW-3. The "more trustworthy" per-step execution log is itself wrapped in a silent-swallow try/catch —
if the log write fails, there is no record anywhere of what actually happened.**
Directly answers the orchestrator's follow-up question. `AddJobExecutingLog`
(`Common.Core.Jobs/ClockWorkServerJobManager.cs:392-411`, the method that writes the real per-step
`result.Status` into `ClockWorkServerJob_ExecutionLogs` — the one place M20's own Pain points section says "the
truth" survives) wraps its single DAO call in its own try/catch (lines 394-410) that, on **any** exception from
`AddClockWorkServerExecutingLog` (e.g. a transient DB timeout/deadlock while inserting the log row), just logs
via `CWLogger.Logger.ErrorException` and swallows it — no retry, no second write attempt, no escalation.
Confirmed down to the DAO layer: `ClockWorkServerJobDAO.AddClockWorkServerExecutingLog`
(`Common.DAO.Impl/Common/DAO/Impl/ClockWorkServerJob/ClockWorkServerJobDAO.cs:332-351`) is a single
`databaseLayer.ExecuteNonQuery(...)` INSERT with no try/catch of its own and no transaction — so a failure
anywhere in that single INSERT (correctly using `SCOPE_IDENTITY()`, not the `@@identity` bug seen elsewhere in
this project) bubbles straight up into the Manager's swallow. **Net effect**: if the execution-log write itself
fails at the exact moment a step also failed (or even succeeded), that step's *entire* outcome — both the
(already-unreliable) job-level status and the per-step execution-log row — can end up completely unrecorded
anywhere but a `CWLogger` text-log line, with the job's `LastRunStatus` still force-written to `Success`
regardless (M20-NEW-2). Compounding this, both call sites that invoke `AddJobExecutingLog` from inside
`ExecuteJobStep` (lines 365-368 and 374-377) do so via **un-awaited `Task.Run(...)`** (fire-and-forget,
already flagged generally in the module's Pain points as a race risk against process shutdown) — meaning even
a successful log write can be abandoned mid-flight if the worker process recycles between the step finishing
and the background task completing, with no exception surfacing anywhere since nothing observes the task.
**VERIFIED** — read `ClockWorkServerJobManager.cs` and `ClockWorkServerJobDAO.cs` directly; the nested
try/catch-and-swallow at both the Manager and (absence of one at the) DAO layer is unambiguous.

**M20-NEW-4. `ServerExecutingContext.ExpiredSessionsTimerElapsed` re-throws after logging, unlike its sibling
`AppointmentsReminderTimerElapsed` — risking a full ClockWorkServer process crash from a transient failure in
a daily cleanup task.**
`ClockWorkServer.Core.Impl/ServerExecutingContext.cs`: `AppointmentsReminderTimerElapsed` (lines 201-222)
wraps its body in try/catch and, on exception, only logs via `CWLogger.Logger.ErrorException` (line 220) — a
safely defensive timer-elapsed handler. Its sibling, `ExpiredSessionsTimerElapsed` (lines 236-254) — invoked
on the same kind of `System.Timers.Timer.Elapsed` callback, fixed at a 24-hour interval (`InitTimers`,
line 318: `_defaultExpiredSessionTimerInterval`) — catches, logs identically (line 251), and then **explicitly
re-throws** (`throw;`, line 252). On .NET Framework, an unhandled exception that escapes a
`System.Timers.Timer.Elapsed` handler (invoked on a ThreadPool worker thread with no further catch frame above
it) is not swallowed by the timer or the CLR — it crashes the process, per the .NET 2.0+ default
unhandled-exception-on-a-non-UI-thread policy. Since `IMembershipManager.RemoveExpiredSessions()` is a real DB
operation (session cleanup) that can transiently fail (connection blip, deadlock, timeout) exactly like any
other DB call elsewhere in this codebase that *is* defensively caught, this one inconsistent handler means a
single transient failure during the daily expired-session sweep could terminate the entire ClockWorkServer
process — not just fail that one timer tick — taking down every other in-flight WCF request, Hangfire-hosted
job, and the other two timers (`AppointmentsReminderTimer`, `CheckDatabaseConnectivityTimer`) along with it.
**VERIFIED** — read the full file; the `throw;` at line 252 vs. the absence of one in the structurally parallel
handler is unambiguous, and the process-crash consequence follows from documented, non-speculative .NET
Framework unhandled-exception-handling behavior for ThreadPool-dispatched timer callbacks.

**M20-NEW-5. `ClockWorkDailyJob`'s group-level run-result field is always written empty — a second, independent
instance of "the official status field lies," this time for the legacy job system.**
`DailyJobManager.RunDailyJob` (`Common.Core/TechnoPro/Common/Core/ClockWorkDailyJob/DailyJobManager.cs:82-128`):
declares `StringBuilder stringBuilder = new StringBuilder();` at line 87, before the per-task loop, and
**never calls `.Append(...)` on it anywhere in the method** — confirmed by a full-file grep for every reference
to the variable (exactly 2 hits: its declaration and its single use). At line 126, it is nonetheless passed as
the `runResult` argument to `this.dao.LogDailyJobRunEnd(num, stringBuilder.ToString(), text.ToString())`.
Checked the DAO signature (`Common.DAO.Impl/Common/DAO/Impl/ClockWorkDailyJob/DailyJobDAO.cs:238-248`):
`LogDailyJobRunEnd(int WindowsTaskJobSetResultsId, string runResult, string runComment)` writes `runResult`
into the `windowstaskjobsetresults.runresult` column and `runComment` (correctly built from the per-task
`text` summary, e.g. `"id=1, reportid=5, success=True; ..."`) into `runcomment`. **Every group-run row this
legacy system has ever written therefore has an empty-string `runresult` column** — confirmed consistent with
the live schema (`FeatureMap/data-model/db-export/01-tables-and-columns.csv`:
`WindowsTaskJobSetResults.runresult` is a nullable `varchar` with default `NULL`, and the code writes `""`,
not `NULL`, on every call). This parallels, for the *older* job system, exactly what M20's existing findings
already document for the *newer* one (`ClockWorkServerJob_JobInfo.LastRunStatus` always force-written
`Success`) — except here the failure mode is an always-blank field rather than an always-wrong one, equally
defeating any monitoring built against "the group-level result column," with the real per-task detail only
recoverable from the free-text `runcomment` blob (`WindowsTaskJobResult`/`windowstaskjobsetresults` table,
963 live historical rows per the module's Phase 4 findings — this bug has been silently present across that
entire history).
**VERIFIED** — read the full method body and confirmed via grep that `stringBuilder` is never appended to;
cross-checked the DAO parameter mapping and the live schema's column shape.

---

## Summary of mapping deviations found

- **M19 `Common.Core.ApplicationSyncFactories`** (listed as an M19 source directory in the brief) is actually
  M10 (calendar sync, Exchange/Google Calendar provider selection) territory — no M19-relevant logic there.
- **M20 `ClockWorkServerJob`'s Core-layer manager** exists (contrary to a plausible "DAO-only" reading of the
  brief's framing) but lives in a standalone top-level project, `Common.Core.Jobs`, not nested inside
  `Common.Core` — an asymmetry worth a rebuild noting explicitly, not a missing layer.
- No other source-directory mismatches were found; all other listed directories (M17's `MailMerging`/
  `Templates`/`Emailing`/`MailBeeEmail`/`MergedDocument*`/`SpireDoc.Impl`/`EmailClassLibrary`, M18's `Reports`/
  `DynamicCompile`/`Common.Reports.*`/`Common.DynamicCompiler`, M19's `DataSync`/`DataMigration`/
  `FlatFileDataSync`/`ClockWorkBridge`, M20's `ClockWorkDailyJob`/`Common.Core.Jobs`/`ClockWorkServer.Core.Impl`)
  matched the brief exactly.
