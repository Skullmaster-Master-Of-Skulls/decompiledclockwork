# M19: Data sync and integration

Status: done | Sources: `Common.Core/TechnoPro/Common/Core/{DataSync,DataMigration,MergeDuplicates,Legacy}/**` (all
manager classes read in full or near-full: `DataSyncManager.cs` 1637 lines full, `DataSyncCourseManager.cs` 1774
lines — core diff methods `SyncCourseRegistrations`/`SyncCourseRegChanges`/`SyncCourseChanges`/`DataSyncCourses`
read in full, remainder structure-mapped, `DataSyncDataManager.cs` 1128 lines structure-mapped + key methods read,
`DataSyncInfoManager.cs` 981 lines — `LoadDataSyncInfo`/`DataSyncInfo`/`DataSyncIntakeData` read,
`DataMigrationManager.cs` 2343 lines — every public operation read in full, `MergeDuplicateCoursesManager.cs` 337
lines full, `LegacyDynamicDataManager.cs`/`LegacyWebSettingsManager.cs` full), `Common.Core.FlatFileDataSync/**`
(all 6 files, `FlatFileSyncUtility.cs` full), `Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs` full,
`Common.Core.UnivDataAccess/UnivDataAccessManager.cs` full, `Common.DAO.UnivDataAccess.Impl/UnivDataAccessDAO.cs`
full, `Common.DAO.Impl/Common/DAO/Impl/{DataSync,MergeDuplicates,Legacy}/**` (`MergeDuplicateCoursesDAO.cs`,
`LegacyWebSettingsDAO.cs` full; `DataSyncDAO.cs`/`DataSyncCourseDAO.cs`/`LegacyDynamicDataDAO.cs` grepped for all
SQL table references), `ClockWorkServer.Contracts/.../{IDataSync,IDataSyncCourse,IDataMigration,IUnivDataAccess,
ILegacyDynamicData,ILegacyWebSettings}.cs` (all 6 contracts read in full — 31 operations total) + their DTO
folders (`DTO/DataSync` 54 files, `DTO/DataMigration` 19, `DTO/UnivDataAccess` 19, `DTO/Legacy/{DynamicData,
WebSettings}`), `ClockWorkServer.Common.Services.Impl/{DataSyncServiceManager,DataSyncCourseServiceManager,
DataMigrationServiceManager,UnivDataAccessServiceManager,LegacyDynamicDataServiceManager,
LegacyWebSettingsServiceManager}.cs` (all read, checked for permission gates — none found),
`Common.Public/TechnoPro/Common/Public/Entities/{DataSync,DataMigration,UnivDataAccess,MergeDuplicates}/**` (all
enums read in full; representative entities read for field lists), `Common.Core/Reports/ReportFunctionExecutions/
{BatchDataSync,BatchDataSyncOldCourses,DataSync_LoadDataFromClockWork,DataSync_MoveDataIntoClockWork,
DataSyncCourses2,DataSyncLookupCourses,DataSyncOldCourses,DataSyncIntakeData,ImportCustomCourses,
ImportUserData}.cs` (read/grepped to confirm the report↔manager call boundary), `Common.Core.Jobs/ExecutingJobs/
{ClockWorkServerBatchDataSyncJob,ClockWorkServerDataSyncMoveDataIntoClockWork}.cs` (read — only to confirm what
each one actually calls; scheduling mechanism itself left to M20), `ClockWorkWeb/.../user/{Intake,vet,workshop2,
TutoringTutors,appt}/**_register.cs`/`**_NewUser.cs` (grepped/read for `DataSyncClientManager` call sites),
`ClockWorkWeb/admin/settings/admin_settings_InstallCheck.cs` (grepped), `ClockWorkAPI/Course.cs` (grepped),
`Common.Public/.../Entities/UserSettingsPermissions/OldUserSettings/eSettingCode.cs` (grepped for every
`SETTING_DataSync*`/`SETTING_Report*ExternalDatabase*` key), repo-wide caller searches for every manager/contract
named above to establish which paths are live vs. orphaned.
Cross-referenced, not re-derived: M01 (`MergeDuplicateStudentManager`, the Students half of `MergeDuplicates` —
only the Courses half is documented here), M03 (`ILegacyActionPlan` — already confirmed fully dead), M13
(`ILegacyServiceProvider`-adjacent concepts under `ServiceProvidersOriginal`; Notetaking's own consumption of
`IDataSync.GetNotetakerPreviewExternalCoursesBy*`), M16 (`DynamicForms`/`DynamicData` storage that
`DataMigrationManager`/`LegacyDynamicDataManager` both write into/read from; `ICustomData`/`ILegacyDynamicDataSaveLoad`,
which live in the `CustomForms`/`DynamicForms` DTO domains, not `DataSync`/`Legacy` — out of scope here), M18
(confirmed and extended: the `Data_Sync_Update_All_Students` report step's hand-off to `DataSyncManager`; the
"report as generic extensibility point" pattern; the `websettings2` table also read by M18's `WebSettingReportManager`),
M20 (not deep-dived: `ClockWorkServerBatchDataSyncJob`/`ClockWorkServerDataSyncMoveDataIntoClockWork` scheduling
mechanics, and the generic `ClockWorkServerJob` engine itself — only *what* each job calls into is documented
here).
Coverage: 6 of 6 service contracts mapped — `IDataSync` (12/12 operations, corrected 2026-12-09 from 11 —
also adds `LoadDataSyncInfo`, `GetStudentPreviewDataByStudentNumberOrUsername`, `LoadCustomTableNames`,
`LoadCustomExternalColumnNames` to the enumerated operation list), `IDataSyncCourse` (4/4),
`IDataMigration` (5/5), `IUnivDataAccess` (7/7), `ILegacyDynamicData` (3/3), `ILegacyWebSettings` (1/1) — plus
every manager-level operation that exists but has **no** contract operation at all (`DataMigrationManager.
MigrateCourses/MigrateTestsAndExams/MigrateFiles`, `DataSyncDataManager.DataSyncBatchDataAndCourses`,
`LegacyDynamicDataManager.SaveLegacyStudentNote/GetPersonEmailPhone`), and the entire `MergeDuplicateCoursesManager`
stack, which has no contract at all.

## Phase 4 live-database findings

A full export of the live production schema and every stored-procedure/view/function body
(`data-model/db-export/`) confirms several of this module's SQL-side mechanisms, reveals the actual
conflict-resolution logic behind one of them, surfaces one confirmed defect, and resolves one cross-module
ownership question:

- **The six `sp_DataSync_dataSyncIntakeData_*`/`sp_intake_dataSyncIntakeData` procedures all exist live and
  are confirmed called from this module's own `DataSyncInfoDAO.cs`** (`sp_intake_dataSyncIntakeData`, the
  orchestrator) — this is the real implementation behind CW-M19-015/Online-Intake finalization, not a
  parallel/dead SQL-only path. Reading the bodies reveals conflict-resolution logic not visible from the C#
  side alone: `sp_intake_dataSyncIntakeData(@pid, @snume, @screennum, @deleteintakeentry)` finds the most
  recently added active `people_intake` row matching the (encrypted) student number, then cursors through
  that intake row's four staging tables (`maininfointake`/`otherinfointake`/`datetimeinfointake`/
  `imageinfointake` — all confirmed live and populated: 15,830/19,277/18/5,389 rows respectively) and calls
  the matching `_InsertOrUpdate` proc per field to copy each value onto the *real* person id, "overwrite
  existing data and insert new data (no delete)" per the proc's own comment; it also separately backfills a
  `DATEADDED` control into `DateTimeInfoPS` (guarded by a real `NOT EXISTS` check) if not already set, then —
  if `@deleteintakeentry=1` — soft-deactivates the intake queue row (`UPDATE people_intake SET isactive=0`,
  not a delete). `[CODE: sp_intake_dataSyncIntakeData, sp_DataSync_dataSyncIntakeData_Main/Other/Date/Image_InsertOrUpdate]`
- **Confirmed defect in the four `_InsertOrUpdate` procs**: each one computes `@lastEntry` as the *most
  recent* value (`ORDER BY dataid DESC`) to decide insert-vs-update, but the `UPDATE` statement's `WHERE`
  clause only filters on `(personid, controlid)` — it has no `dataid` scoping at all (the commented-out
  `--AND NOT controlvalue=@lastEntry` suggests the original author considered, then abandoned, a narrower
  guard). If more than one historical row ever exists for the same `(personid, controlid)` pair, this would
  update *every* one of them to the new value rather than updating only the most recent row — a latent
  data-correctness risk in a live, actively-exercised code path. `[CODE: sp_DataSync_dataSyncIntakeData_Main_InsertOrUpdate`
  (and its Other/Date/Image siblings)`]`
- **Confirmed defect in `sp_DataSync_LoadCustomCourses`** — the proc backing `DataSyncCourseDAO.LoadCustomCoursesTable`,
  which in turn backs `DataSyncCourseManager.CreateLookupCoursesFromCustomCoursesTable` (CW-M19-018, "reads a
  paged, previously-imported staging table and creates any `LookupSubject`/`LookupCourse` rows that don't
  already exist"). The live procedure's actual body is `SELECT personid, firstname, lastname FROM people
  ORDER BY personid OFFSET...FETCH NEXT...` — a generic paginated **People** listing with zero relationship to
  courses, `CUSTOM_courses`, or any course-shaped column. Calling this feature today would hand course-import
  parsing code a People result set instead of course-staging data; this looks like a stale/copy-pasted proc
  body that was never updated to match its name and caller, not a working course-catalog bootstrap. Dated
  evidence supports "long stale": this proc's `create_date`/`modify_date` is `2014-11-21`, while the sibling
  intake procs above show `2026-10-08` (i.e. recreated far more recently, plausibly during a restore/migration
  of this environment) — `sp_DataSync_LoadCustomCourses` was not part of that more recent batch.
  `[CODE: sp_DataSync_LoadCustomCourses]`
- **Module-ownership resolved: `sp_DATABASE_DeleteStudent`/`sp_DATABASE_DeleteStudentData` are M01's, not
  M19's.** Both exist live; both are confirmed called only from `Common.DAO.Impl/People/StudentManagementDAO.cs`
  (`sp_DATABASE_DeleteStudent @pid`, inside a transaction, as part of deleting a student record) — squarely
  M01 (People/accounts/identity) territory. No M19 code (`DataSync`/`DataMigration`/`MergeDuplicates`/`Legacy`)
  references either procedure. Not documented further here; left for M01's module file.
  `[CODE: StudentManagementDAO.cs]`
- **New finding: the `cal_acoms` schema** (6 tables: `accommodations`, `advisors`, `course_netlinks`,
  `letter_accommodations`, `letters`, `student_advisors` — separate from `dbo`) is almost certainly the local
  staging/mirror side of the one-way daily sync into "CAL ACOMS" that `CLOCKWORK_FEATURE_MAP_PLAN.md` §8.3
  already names as a known institutional pain point (describing a destination package `PKG_CLOCKWORK_LOAD`,
  an Oracle PL/SQL naming convention — i.e. that package plausibly lives on the CAL ACOMS/Oracle side, not
  here). Column evidence supports this: `student_advisors.spriden_id` is the Banner SIS person
  surrogate-key column name; `course_netlinks`/`letter_accommodations`/`letters` all key off
  `term_code`/`subject_code`/`course_number`/`section_number`; `letters` carries `enrolled`/`released`/
  `acknowledged` status columns matching an accommodation-letter delivery/acknowledgement workflow. **However,
  all 6 tables show 0 rows in this snapshot, none has any FK relationship to any other table (confirmed via
  `02-foreign-keys.csv` — zero hits for `cal_acoms` on either side of a constraint), and a schema-wide search
  of every stored procedure, view, and function body in the live database (`04-all-procedures-views-functions.csv`
  cross-checked against `05-object-definitions1.json`/`05-object-definitions2.json`) found zero references to
  `cal_acoms` anywhere** — no SQL-Server-side proc/view/function reads or writes these tables. This export does
  not capture trigger definitions, so a trigger-based write path cannot be fully ruled out from this evidence
  alone, but no other SQL-side mechanism is visible. Three explanations remain open, and this evidence doesn't
  cleanly settle which: (1) the sync has been decommissioned since the plan note was written and this schema
  is a stale remnant; (2) the write path runs from the Oracle/CAL ACOMS side *pulling* from Clockwork (e.g. a
  linked-server query reading `dbo.*` directly), making `cal_acoms.*` here an unused leftover staging design
  that was never actually the mechanism; or (3) rows are loaded and then fully cleared between runs for
  operational reasons, so a 0-row snapshot is simply a between-runs artifact rather than evidence of disuse.
  No first-party C# code anywhere in this decompile references `cal_acoms` either (repo-wide search, M19's
  own `UnivDataAccess`/`FlatFileDataSync`/`ClockWorkBridge` mechanisms — already found dead/unreached in
  Business rule 15 — do not name it). **Status: `[NEEDS-HUMAN]`**, cross-referencing this module's existing
  "all three university-connectivity mechanisms are unreached" finding (Business rule 15) and Open questions
  1/2 about external-database connectivity generally — `cal_acoms` is evidence of a *fourth*, Oracle-side-named
  integration surface this decompile cannot trace in either direction.

## Purpose

This module covers everything Clockwork does to move data between itself and the outside world, plus two
closely related data-quality/back-compat mechanisms that live in the same entity domains. Concretely: (1)
**DataSync** — keeping a student's course registrations, personal data, and the course/instructor/timetable
catalog itself up to date from the university's student-information-system (SIS) feed, both as a nightly batch
and as an on-the-spot single-student sync triggered by self-registration; (2) **DataMigration** — a one-time,
white-glove tool for importing a brand-new customer's historical student/appointment/file/accommodation data
from whatever system they used before Clockwork, built but — per the evidence below — never actually wired to
any caller in this decompile; (3) **UnivDataAccess** — a generic, caller-supplied-SQL WCF facade originally
named for "university data access" that, by default, actually talks to Clockwork's *own* database, not an
external one; (4) **MergeDuplicateCourses** — an undocumented (until now) data-quality tool, parallel to M01's
student-merge tool, that detects and merges duplicate course and course-registration records, almost certainly
a byproduct of repeated/overlapping SIS imports; (5) two narrow **Legacy** bridging services
(`ILegacyDynamicData`, `ILegacyWebSettings`) for bulk-previewing/re-encrypting historical Dynamic-Forms data and
reading one old settings table. `[CODE]`

A recurring, important finding threads through all five: Phase 1 named three "genuinely distinct" mechanisms
for university-system connectivity (`FlatFileDataSync`, `UnivDataAccess`, `ClockWorkBridge`). Phase 2 tracing
found **all three are either dead code or have no confirmed caller** — the *actual* live SIS connectivity runs
entirely through the Reports engine (M18): a staff-configured report (any mix of SQL-against-an-external-DB
steps, Oracle steps, or a flat-file-to-staging-table import) produces a result table that `DataSyncManager`/
`DataSyncCourseManager` then parses and diffs against Clockwork's own tables. See Business rules and Pain
points below. `[CODE]`

## Actors and roles

- **System/job** — the dominant actor. A Hangfire job (M20) calls `DataSyncManager.RunBatchDataSync()` nightly
  (or on whatever schedule M20's job config specifies); a second job calls `RunMoveDataIntoClockWork()`. Both
  are thin wrappers that run a staff-configured report; the actual student/course diff logic executes
  unattended, as `WhoAmI=0`. `[CODE]`
- **Student (self-registering)** — indirectly triggers an immediate, single-student data sync by completing
  Intake registration, Vet benefits registration, Workshop self-registration, Tutoring-tutor registration, or
  the Tutor-Schedule "new user" flow — each of these five live web pages calls
  `IDataSyncClientManager.RunFullDataSyncForExistingStudent` as part of account setup, so their own course/
  personal data is pulled from the SIS the moment their Clockwork account exists, without waiting for the
  nightly batch. `[CODE]`
- **Staff/admin** — configures *which report* performs each sync role (six report-id settings, see Permissions
  and settings) via the generic settings mechanism (M02); has one confirmed diagnostic page
  (`admin_settings_InstallCheck.aspx`) with a "test notetaker data sync" button. No confirmed UI was found for
  staff to run `MergeDuplicateCourses`, `DataMigration`, or `UnivDataAccess` operations directly — see Open
  questions. `[CODE]`/`[NEEDS-HUMAN]`
- **TechnoPro implementation staff (inferred)** — the only plausible operator of `IDataMigration`: a
  one-time-use, WCF-only contract (no WinForms/REST/local client-manager layer exists for it at all, unlike
  every other contract in this module) with zero confirmed callers anywhere in this decompile. Most likely
  driven by a bespoke onboarding tool/script not included in this decompile. `[CODE]`/`[NEEDS-HUMAN]`
- **Report author (staff)** — indirectly a data-sync actor: because every sync operation (batch or
  single-student) ultimately runs a staff-authored report, the report author effectively defines what "the SIS
  feed" means for a given Clockwork instance (which external DB/table/flat file it reads, what columns map to
  what). `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M19-001 | Nightly batch student/course sync trigger | System/job | `DataSyncManager.RunBatchDataSync()` (no args) looks up `SETTING_DataSync_BatchImportReportId`, and runs that report. The report itself (staff-configured) typically contains a `Data_Sync_Update_All_Students` step, which hands its result table to the *other* overload, `RunBatchDataSync(DataTable, DataSyncBatchParameters)` — i.e. the nightly batch is two layers of indirection: job → "which report to run" setting → report pipeline → back into the manager with the actual student list. | `DataSyncManager.RunBatchDataSync()` (L348); `ClockWorkServerBatchDataSyncJob.Run()` calls it; `BatchDataSync.ExecuteReportFunction` calls the DataTable overload | [CODE] |
| CW-M19-002 | Per-student sequential batch loop | System/job | The batch overload builds one student-number list from the handed-off table, then calls `DoDataSyncWithoutParallelProcessing`, which iterates the list **one student at a time**, calling `DataSyncStudent` synchronously for each. A 4-way-parallel alternative (`DoDataSyncWithParallelProcessing`, `MaxDegreeOfParallelism=4`) exists in the same class but is **never called** — the `UseSingleThread` flag that superficially looks like it should select between them is read into a local variable that is then never used again. See Pain points. | `DataSyncManager.RunBatchDataSync(DataTable,...)` → private static `RunBatchDataSync` (L1327) hardcodes the call to `DoDataSyncWithoutParallelProcessing` (L1360); dead sibling `DoDataSyncWithParallelProcessing` (L1400) | [CODE] |
| CW-M19-003 | Per-student full-report round trip (the sync unit of work) | System/job | For each student number, `DataSyncStudent` runs the configured "Import Student Data" report *and then* the "Import Student Courses" report, each as its own complete Reports-engine execution parameterized with that one student's number (`studentno`/`student_no`). Nothing about the SIS pull is batched across students — every student causes at least one, usually two, full report executions. | `DataSyncManager.DataSyncStudent` (L1462); confirmed independently by `DataSyncCourseManager.DataSyncCourses(string,int)` (L1111), which performs the identical single-student `ExecuteReport2` call when invoked on its own | [CODE] |
| CW-M19-004 | On-demand full sync for a newly self-registering student | Student (indirectly), System | `IDataSync.RunFullDataSyncForExistingStudent(Student_no, DontSyncData, DontSyncCourses)` runs the same "Import Student Data"/"Import Student Courses" reports as the batch, once, for one student — called live from 5 web self-registration flows the moment an account is created, so a student doesn't have to wait for the nightly batch to see their real courses. | `DataSyncManager.RunFullDataSyncForExistingStudent` (L460); callers: `user_Intake_register.cs`, `user_vet_register.cs`, `user_workshop2_Newuser.cs`, `user_TutoringTutors_registration.cs`, `user_TutorSchedule_NewUser.cs` (all via `new DataSyncClientManager()`) | [CODE] |
| CW-M19-005 | Course-only single-student sync | System, other modules | `RunCourseDataSyncByStudentNumber`/`RunCourseDataSyncById` run only the "Import Student Courses" report for one student — a narrower variant of CW-M19-004 used where only course data is needed. | `DataSyncManager.RunCourseDataSyncByStudentNumber/ById` (L404/447) | [CODE] |
| CW-M19-006 | Student data preview (no write) | System, staff (via other modules) | `PreviewDataSyncData(Student_no)` runs the "Preview Student Data" report (a *different*, staff-configured, presumably read-only report id) and returns the raw external field name/value pairs with no write to Clockwork — a dry-run look at what the SIS currently has for a student. | `DataSyncManager.PreviewDataSyncData` (L555); `DataSyncInfo.PreviewStudentDataReportId` | [CODE] |
| CW-M19-007 | Course catalog field-level diff and update | System | `DataSyncCourseManager.SyncCourseChanges` compares each external course row against its matched `LookupCourse` and updates, independently: primary/secondary instructor list (with auto-promotion of a fallback primary if the primary is removed), timetable items (day/time/room, add/remove sets), campus, department, course note (all four only touched together, as one update, if campus *or* department changed), and credits (silently, with no result record). Each change type produces its own `eDataSyncCourseLookupCourseAction` result row except credits. | `DataSyncCourseManager.SyncCourseChanges` (L748), `CompareInstructorLists`/`CompareTimetableLists` (L1006-1050) | [CODE] |
| CW-M19-008 | Course registration add/drop/undrop diff | System | Per student-course pair: SIS still lists it but Clockwork shows `Dropped` → **un-drop**; SIS no longer lists it and Clockwork shows it active → **drop**, *unless* the course's end date is within `SETTING_DataSync_DropCourseEndDateBuffer` days (a protective "don't drop a registration right at the end of term just because one sync cycle missed it" rule); SIS lists a course Clockwork doesn't have yet → **add** (creates a new course-registration row). | `DataSyncCourseManager.SyncCourseRegistrations` (L488); `eDataSyncCourseRegistrationAction` | [CODE] |
| CW-M19-009 | Per-course and per-instructor-assignment data-sync exemptions | Staff (sets the flag elsewhere), System (honours it) | A course can be flagged `IsExemptFromDataSync` (skips *all* field-level sync for that course); a course registration can be flagged `NormalAndExemptFromDataSync` (skips registration add/drop/undrop for that one student-course pair only); an instructor assignment can be flagged `IsExemptAssignmentFromDataSync` (that specific instructor won't be removed by the secondary-instructor diff even if the SIS feed stops listing them, unless they're still present in the external list). | `SyncCourseRegistrations` L498 (course-level), `SyncCourseChanges` L766/778/792/850 (course and per-assignment level) | [CODE] |
| CW-M19-010 | Course-level dedup within one batch run | System | Before diffing a course's own fields, the batch path skips any external course row whose matched Clockwork course was already touched earlier in the *same* `BatchDataSyncLogId` run — so a course shared by hundreds of students only has its Subject/Instructor/Timetable/Campus/etc. fields recalculated once per batch, not once per enrolled student. This does **not** reduce the per-student report round trip (CW-M19-003); it only avoids redundant course-field writes once the data has already been fetched. | `DataSyncCourseManager.SyncCourseChanges` L750 (`Where` filter on `BatchDataSyncLogId`) | [CODE] |
| CW-M19-011 | Instructor and subject auto-create | System | If an external course references an instructor or subject Clockwork doesn't have, `FindInstructorCreateIfNecessary`/`FindSubjectCreateIfNecessary` create it on the fly rather than failing the course sync. | `DataSyncCourseManager.FindInstructorCreateIfNecessary` (L1345), `FindSubjectCreateIfNecessary` (L1551) | [CODE] |
| CW-M19-012 | Final-exam class-test-definition sync | System | For each synced course, `SyncClassTestDefinitionsForFinalExams` locates/creates the matching `ClassTest` (final-exam) definition from external exam date/time/location fields, unless the whole feature is disabled by `SETTING_DataSync_DisableFinalExamSync`. Links to M08's exam/proctoring domain, not re-derived here. | `DataSyncCourseManager.SyncClassTestDefinitionsForFinalExams` (L674); `eSettingCode.SETTING_DataSync_DisableFinalExamSync` | [CODE] |
| CW-M19-013 | Notetaker external-course preview | Staff/System (consumed by M13) | `GetNotetakerPreviewExternalCoursesByStudentNumber/ByUserName`, `GetNotetakerPreviewData(ByStudentNumber)` resolve a notetaker's username to a student number (via a configurable report or a "username is actually the student number" setting) and return their current external course list, without writing anything — used by Notetaking (M13) to show/verify a notetaker's courses, and exercised directly by the one confirmed staff diagnostic page (`admin_settings_InstallCheck.aspx`, "notetaker data sync test" button). | `DataSyncManager.GetNotetakerPreviewData*` (L756-1013); `ClockWorkAPI/Course.cs` admin page's `btn_notetakerDataSyncTest_Click` | [CODE] |
| CW-M19-014 | Generic per-student field sync engine | System | `DataSyncInfoManager.DataSyncInfo(...)`/`DataSyncDataManager` is a second, more general sync engine (independent of the course-sync one): given external data rows, a column→Clockwork-field mapping, and `DataSyncInfoSettings` (`OverwriteClockWorkValuesWithExternalEmptyValue`, `DynamicFormType`, `AutomaticallyCreateLookupListItemsIfTheyDontExistInClockWork`), it decides per field whether to `ClearClockWorkField`, `UpdateClockWorkField`, or do nothing, and reports `eDataSyncActionResultType` per field. This is the mechanism behind generic per-student data sync (as opposed to the specific "ImportStudentDataReportId" report flow) and behind Intake prefill (next row). | `DataSyncInfoManager.DataSyncInfo` (L114-227), `FigureOutActions` (L227), `GetValueToWrite` (L451); `DataSyncDataManager.MakeAJobPlan`/`RunDataSyncActions` (parallel implementation) | [CODE] |
| CW-M19-015 | Online-Intake-form SIS prefill and finalization | Student (self-service), System | `DataSyncInfoManager.LoadOnlineIntakeFormData(AndMergeWithExternalData)` pre-fills an online intake form with the applicant's SIS data as they register (reduces manual re-entry); `DataSyncIntakeData(student_no)`/`DataSyncDataManager.DataSyncIntakeData(student_no, deleteIntakeEntry)` sync and optionally finalize/clear the intake queue entry once a real account exists. Cross-references M03 (Intake). | `DataSyncInfoManager.LoadOnlineIntakeFormData*` (L827-942), `DataSyncIntakeData` (L942); `DataSyncDataManager.DataSyncIntakeData` (L1016); report step `ReportFunctionExecutions/DataSyncIntakeData.cs` | [CODE] |
| CW-M19-016 | Generic flat-file / arbitrary-table → `CUSTOM_*` table import | System (via report steps) | `DataSyncManager.CopyCsvDataToCustomTable`/`CopyTabDelimitedDataToCustomTable`/`CopyCharacterDelimitedDataToCustomTable`/`CopyXmlDataToCustomData<T>` each: truncate the target `CUSTOM_<name>` table, build/overwrite an external-column↔Clockwork-column mapping in `CUSTOM_ExternalInternalMappings`, encrypt every column except the designated student-number column, and bulk-insert rows. This is the **current, generalized, actually-wired** replacement for Phase 1's `FlatFileSyncUtility` (see CW-M19-021, dead). Exposed as Reports-engine step types `DataSync_MoveDataIntoClockWork`/`CustomDataWrite`. | `DataSyncManager.CopyCsvDataToCustomTable` (L1014) + siblings; `ReportFunctionExecutions/DataSync_MoveDataIntoClockWork.cs` | [CODE] |
| CW-M19-017 | Read-back of `CUSTOM_*` table data | System (via report steps) | `LoadCustomData`/`LoadCustomDataByEncryptedLookupField`/`LoadCustomDataWithCustomSql` read a `CUSTOM_*` table back out, decrypting non-key columns and translating Clockwork column names back to the external names from the mapping table. `LoadCustomDataWithCustomSql` additionally supports a report author writing SQL against `CUSTOM_tablename alias.externalColumnName` directly, rewriting it via regex into the real internal column name before executing. Exposed as report step `DataSync_LoadDataFromClockWork`/`CustomDataLoad`. | `DataSyncManager.LoadCustomData*` (L629-1244); `ReportFunctionExecutions/DataSync_LoadDataFromClockWork.cs` | [CODE] |
| CW-M19-018 | Course-catalog bootstrap from a staged `CUSTOM_courses`-style table | System | `CreateLookupCoursesFromCustomCoursesTable` reads a paged, previously-imported staging table and creates any `LookupSubject`/`LookupCourse` rows that don't already exist — the bridge between a raw flat-file course import and a usable course catalog entry. | `DataSyncCourseManager.CreateLookupCoursesFromCustomCoursesTable` (L289, L1426) | [CODE] |
| CW-M19-019 | Legacy "old courses" sync variant | System | `RunBatchDataSyncForOldCourses`/`DataSyncStudentOldCourses`/`ImportOldCourses`/`DataSyncOldCourses` is a second, older, parallel course-import code path (its own report-id override, its own per-student loop) still present alongside the main course-sync path; relationship (superseded vs. still-used-for-something) not fully resolved. | `DataSyncManager.RunBatchDataSyncForOldCourses` (L1265); `DataSyncCourseManager.ImportOldCourses` (L1476) | [CODE]/[NEEDS-HUMAN] |
| CW-M19-020 | Batch-sync run logging | System | Each batch run gets a `BatchDataSyncLog` row created up front with the expected student count, then updated at the end with the actual successful-student count and any top-level error message. No UI was found that reads this table back. | `DataSyncDAO.GetNewBatchDataSyncLogId`/`UpdateBatchSync`; table `BatchDataSyncLog` | [CODE] |
| CW-M19-021 | Legacy flat-file sync utility — **dead** | None (dead) | `Common.Core.FlatFileDataSync.FlatFileSyncUtility` (Phase 1's "mechanism #1") is a self-contained, hardcoded-to-two-tables (`CUSTOM_courses`/`CUSTOM_data`) CSV-import utility over raw OLEDB (`UnivDataAdapter`) — it even contains its own internal superseded/`[Obsolete]` overload. **Zero callers found anywhere** in this decompile; fully superseded by the generalized CW-M19-016/017. | `Common.Core.FlatFileDataSync/FlatFileSyncUtility.cs` (461 lines); repo-wide caller search: none | [CODE] |
| CW-M19-022 | Generic ad hoc SQL execution facade | None confirmed live | `IUnivDataAccess`/`UnivDataAccessManager` (Phase 1's "mechanism #2") executes caller-supplied SQL text + parameters (`Fill`, `ExecuteScalar`, `ExecuteNonQuery`, `ExecuteReader`, `FillReturnIdentity`) with **no query validation or allow-list** and **no permission check** on the WCF operation. **Its default connection is Clockwork's own database**, not an external one (see Business rules) — it only reaches an external system if something populates an app-wide cache slot that nothing in this decompile sets. Its dedicated web-tier wrapper (`Common.UI.ClientManager.UnivAccessThroughServer`) and the one theoretical report-script pathway into it (via M18's "RO layer") both have no confirmed caller either. | `UnivDataAccessManager.cs`; `UnivDataAccessDAO.GetDa()` (builds OLEDB conn string from `DatabaseLayer.ConnectionString`, i.e. Clockwork's own DB); caller search: only `UnivDataAccessServiceManager` and M18's unused `DatabaseReportManager` | [CODE] |
| CW-M19-023 | Schema introspection helpers | None confirmed live | `DoesTableExist`/`DoesColumnExist`/`GetSQLCommandParametersFilledIn` are small utility operations on the same `IUnivDataAccess` contract (check for a table/column's existence; render a parameterized SQL string with its parameter values substituted in, for logging/debugging). | `IUnivDataAccess.cs`; `UnivDataAccessDAO.DoesTableExist/DoesColumnExist/GetSQLCommandParametersFilledIn` | [CODE] |
| CW-M19-024 | Named-pipe bridge to a separate on-box process — **dead, and Phase 1's tentative link corrected** | None (dead) | `Common.Core.ClockWorkBridge.DataSyncBridgeClientManager` (Phase 1's "mechanism #3") is a WCF client over `net.pipe://localhost/ClockWorkBridge/DataSyncBridge.svc` (no pipe-transport security) exposing `LoadStudentDataPreview`, `LoadStudentDataAndCourses`, and `MoveLookupDataIntoClockWork`. **Zero callers anywhere in this decompile**, including the Hangfire job whose *name* (`ClockWorkServerDataSyncMoveDataIntoClockWork`) closely matches the bridge's own operation name — tracing that job (see CW-M19-001's sibling) shows it actually calls `DataSyncManager.RunMoveDataIntoClockWork()`, a Reports-engine trigger, **not** the bridge. This corrects Phase 1's tentative assumption that the job "ties to" the bridge. | `Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs`; `Common.Core.Jobs/ExecutingJobs/ClockWorkServerDataSyncMoveDataIntoClockWork.cs` (calls `DataSyncManager.RunMoveDataIntoClockWork`, not the bridge); caller search for the bridge class: none | [CODE] |
| CW-M19-025 | One-time student-account creation from a legacy system | TechnoPro (inferred) | `IDataMigration.CreateStudents` creates a Clockwork `PersonBase` + group membership for each incoming `MigrationStudent` with a student number, skipping (as success) any student who already has a non-deleted Clockwork account. `PreviewMode=true` fakes success (placeholder `PersonId=9999999`) without touching the database. | `DataMigrationManager.CreateStudents` (L849) | [CODE] |
| CW-M19-026 | Per-student/per-date/accommodation Dynamic-Forms data migration | TechnoPro (inferred) | `MigrateStudentData`/`MigrateStudentPerDateData`/`MigrateAccommodations` write migrated field values into the *same* Dynamic-Forms storage (`otherinfops`/`otherinfopa`/`otherinfoaccommodationps`) every other module uses, via a `MigrationMapperDataItem` (external data name(s) → Clockwork control id). Idempotent by default: a pre-load of which (person, control) pairs already have data lets a re-run skip fields already migrated unless `clearExistingDataWhenMigrationDataIsEmpty` is set. | `DataMigrationManager.MigrateStudentData` (L959), `MigrateStudentPerDateData` (L1329), `MigrateAccommodations` (L2090), `WriteDynamicData` (L227) | [CODE] |
| CW-M19-027 | Appointment migration with duplicate detection | TechnoPro (inferred) | `MigrateAppointments` validates each incoming appointment's dates (rejects anything with a missing/pre-1940/inverted date range), optionally checks for an already-existing Clockwork appointment with the exact same start time and exact same attendee-person-id set before creating a new one (`AvoidDuplicatAppointmentsEnabled`, default true — note the parameter's own name is missing an "e", a cosmetic/internal-only typo), and requires both the student and staff member to already exist in Clockwork. | `DataMigrationManager.MigrateAppointments` (L1818), `AppsMatch` (L1583), `IsAppointmentDateTimesOk` (L1610) | [CODE] |
| CW-M19-028 | File migration into a file-list Dynamic-Forms control | TechnoPro (inferred) | `MigrateFiles` requires the data mapper's first entry to target a valid file-list control, loads each student's existing file-list value, skips any external file that's already recorded (by filename), and appends the rest with today's date and a "Migrated file" label. | `DataMigrationManager.MigrateFiles` (L1616) | [CODE] |
| CW-M19-029 | Course and test/exam migration — **declared but never implemented** | None (code doesn't exist) | `MigrateCourses` and `MigrateTestsAndExams` are real public operations with full parameter signatures and dedicated entity types (`MigrationCourse` wraps a `DataSyncExternalCourse`; `MigrationTestExam : MigrationAppointment`) — but both method bodies are a bare `throw new NotImplementedException();` (`MigrateCourses` at least pre-processes the student list first; `MigrateTestsAndExams` doesn't do anything before throwing). Despite the entity domain's names (and Phase 1's listing) implying migration covers courses and test/exam bookings, that capability was never written. | `DataMigrationManager.MigrateCourses` (L1539), `MigrateTestsAndExams` (L1550) | [CODE] |
| CW-M19-030 | Migration preview mode | TechnoPro (inferred) | Every migration operation takes a `PreviewOnly` flag; when set, each operation reports what *would* happen (including a literal `"In Preview Mode"` status message on file migration) without writing to the database — lets an implementer dry-run a batch before committing it. | Present on all 6 implemented `DataMigrationManager` operations | [CODE] |
| CW-M19-031 | Generic value remapping for staging data | TechnoPro (inferred) | `ApplyDataMapping`/`MapItem` rewrites exact-match old string values to new ones in a staging `DataTable`, column by column (e.g. normalizing a legacy system's coded values to what Clockwork expects) before the rest of the migration pipeline runs. Only string-to-string mappings are implemented, even though a `DataTableItemMapping` base class suggests other mapping kinds were anticipated. | `DataMigrationManager.ApplyDataMapping`/`MapItem` (L2197) | [CODE] |
| CW-M19-032 | Staging-table → migration-object parsing helpers | TechnoPro (inferred) | `GetMigrationDataFromTable` (two overloads, for per-student data and for appointments) parses a `DataTable` plus a compact `"ExtCol1,ExtCol2=123,OtherCol=456"` mapping string into `MigrationStudent`/`MigrationMapperDataItem`/`MigrationStudentWithData`/`MigrationAppointment` objects — strongly suggesting the intended operator flow was "run a report to stage legacy data into a table, then call this," though no such caller exists in this decompile. | `DataMigrationManager.GetMigrationDataFromTable` (L919, L1556) | [CODE] |
| CW-M19-033 | `IDataMigration` itself has no confirmed caller | None (unreached) | Unlike every other contract in this decompile, `IDataMigration` has **no** WinForms/REST/local client-manager layer at all — only the raw WCF client proxy exists. A repo-wide search for `new DataMigrationManager(` found only the service manager; a search of `ClockWorkWeb`/`ClockWorkAPI`/`DynamicScreens`/`ReportFunctions`/`Common.Core.Jobs` for "DataMigration" found zero hits. The entire feature set (CW-M19-025 through 032) is fully built and WCF-reachable, but nothing in this decompile ever calls it. | Repo-wide caller searches (see Sources) | [CODE] |
| CW-M19-034 | Duplicate lookup-course detection | None confirmed live (no contract/UI/job) | `MergeDuplicateCoursesManager.LoadPossibleDuplicateCourses(StartDate, EndDate)` loads all courses in a date range, sorts by Term+Duration+Subject+Course+Section+TimeOfDay+StartDate, and groups adjacent rows into a `DuplicateCourseSet` whenever two courses share the same Term/Duration/Subject/Course/Section/TimeOfDay **and** their date ranges overlap — i.e. "duplicate" means the SIS feed appears to have created two (or more) course-catalog rows for what is really one offering. | `MergeDuplicateCoursesManager.LoadPossibleDuplicateCourses`/`CoursesAreEqual` (L79-124) | [CODE] |
| CW-M19-035 | Duplicate lookup-course merge | None confirmed live | `MergeCourses` picks the first course in each duplicate set as the surviving one and, for every other member, queues a `ChangeLucid` action (repoint the duplicate's `LuCourseId` to the survivor's) across ~24 hardcoded table/column pairs (appointments, course registrations, accommodation letters/approvals, exam requests, email history, notetaker documents, service-provider requests ×2 columns, timetable, etc.), plus a `RemoveLookupCourse` action per duplicate. Executed as one DB transaction; rolls back entirely on any error. | `MergeDuplicateCoursesManager.MergeCourses`/`GetActionsForTablesAndColumns` (L142-329); `MergeDuplicateCoursesDAO.ExecuteCourseMergeActions` | [CODE] |
| CW-M19-036 | "Remove" a duplicate lookup course = date-shift, not delete | None confirmed live | The DAO's handling of `RemoveLookupCourse` does **not** delete the `lucourses` row. It disables **all** triggers on the `lucourses` table, shifts the duplicate's `startdate`/`enddate` 20 years into the past, then re-enables triggers — a soft-removal that pushes the row out of any "current term" filtering instead of deleting it. 3 of the 6 `eDuplicateCourseMergeActionType` values (`RemoveCourseRegistration`, `RemoveServiceProviderCourseRegistration`, `UpdateCourseRegistrationInfo`) are declared but never produced by `MergeCourses` and never handled by `ExecuteCourseMergeActions` (treated as a no-op). | `MergeDuplicateCoursesDAO.ExecuteCourseMergeActions` (L140-210), `eDuplicateCourseMergeActionType` | [CODE] |
| CW-M19-037 | Duplicate course-registration cleanup (students) | None confirmed live | `MergeDuplicateCourseRegistrationsWithSameLuCourseIdForStudents` finds students with more than one active `courses` row for the same `LuCourseId` in a date range, keeps the row with the most recent `DateLetterIssued` (copying that date onto the keeper), and marks every other duplicate row `registrationstatus=2` (dropped). Always returns `null` regardless of outcome — the `List<DuplicateCourseMergeResult>` return type is never actually populated. | `MergeDuplicateCoursesDAO.MergeDuplicateCourseRegistrationsWithSameLuCourseIdForStudents` (L32-95) | [CODE] |
| CW-M19-038 | Duplicate course-registration cleanup (service providers) | None confirmed live | Same concept applied to `ServiceProviderApplicationCourses` (duplicate provider+type+course assignments) — but the tie-break rule differs from CW-M19-037: it simply keeps whichever duplicate row comes back first from the query (no "most recent date" comparison), an inconsistency between the two otherwise-parallel cleanup operations. Also always returns `null`. | `MergeDuplicateCoursesDAO.MergeDuplicateCourseRegistrationsWithSameLuCourseIdForServiceProviders` (L98-137) | [CODE] |
| CW-M19-039 | `MergeDuplicateCourses` has no contract, service, client-manager, UI, or job of any kind | None (orphaned) | Unlike the Students half of `MergeDuplicates` (M01's `IMergeDuplicateStudent`, a real WCF contract with full client-manager layers), **no `IMergeDuplicateCourses` contract exists anywhere** in this decompile — not the WCF interface, not a service manager, not any client-manager mode, not a job. The only things that exist are the manager, its `ICore` interface, its DAO, and a rich supporting entity model (`DuplicateCourse(Set)`, `DuplicateCourseMergeAction/Result`, plus unused richer-preview entities `DuplicateCourseAltContactAssignment`, `DuplicateCourseClassTestDefinition`, `DuplicateCourseInstructorAssignment`, `DuplicateCourseRegistrationInfo`, `DuplicateCourseServiceProvider*`, `DuplicateCourseStudentReportedInfo`, `DuplicateCourseTimetable`, `LookupCourseRelatedInfo`). This is the feature M01/M11 flagged as undocumented ("the Courses half of MergeDuplicates"); it is now fully traced and found to be more thoroughly unreachable than almost any other orphaned feature found across the whole project — not just an unreached UI layer, but no WCF layer was ever built for it at all. | Repo-wide search for `IMergeDuplicateCourses`/`MergeDuplicateCoursesServiceManager`/`MergeDuplicateCoursesClientManager`/any job reference: zero hits | [CODE] |
| CW-M19-040 | Legacy Dynamic-Forms decrypted-data preview and bulk re-encrypt/decrypt | None confirmed live | `ILegacyDynamicData.GetDynamicDataDecryptedPreviewItems(ScreenNum, ControlId)` loads every stored value for one Dynamic-Forms control across `otherinfops`/`otherinfopa`/`otherinfoaccommodationps` (whichever table matches the control's form type) and decrypts each one for preview; `ReverseEncryptionOnData` re-writes every one of those values either encrypted or decrypted, in bulk, for that control — i.e. a tool for flipping a field's encryption state after the fact across all its historical data. Full WCF/client-manager layering exists (WCF, WinForms-mode, REST) but **no UI or other caller was found anywhere**. | `LegacyDynamicDataManager.GetDynamicDataDecryptedPreviewItems`/`ReverseEncryptionOnData` (L37-180); caller search beyond the stack itself: none | [CODE] |
| CW-M19-041 | Legacy staff-signature extraction | None confirmed live | `LookupStaffSignatureBase64(pid)` reads a staff member's signature image out of `imageinfops` (control id resolved from a hardcoded setting lookup, code 99719) — the stored bytes are a hand-rolled mini file format (6-byte length header + `;`-delimited `filename=...` metadata + raw image bytes), parsed by `ExtractImageBytes`, and returned as a base64 string. | `LegacyDynamicDataManager.LookupStaffSignatureBase64`/`ExtractImageBytes` (L70-189) | [CODE] |
| CW-M19-042 | Legacy per-user web-setting lookup | None confirmed live | `ILegacyWebSettings.GetWebSettingValue(webSetting, instanceName)` reads one decrypted string value from the `websettings2` table by numeric code + instance name — the **same table** M18 found being read by the Reports engine's `WebSettingReportManager` (via a different, single-enum-driven API). Two independent code paths read the same legacy settings table with different calling conventions. | `LegacyWebSettingsDAO.GetWebSettingValue` (`SELECT settingstringvalue FROM websettings2 WHERE instancename=@iname AND settingcode=@code`); cross-ref M18 `WebSettingReportManager.GetCustomWebSettingValue` | [CODE] |
| CW-M19-043 | Manager operations that exist beyond their own WCF contract's surface | None confirmed live | `LegacyDynamicDataManager` additionally implements `SaveLegacyStudentNote` (writes an arbitrary `(PersonId, ControlId, ControlValue)` triple) and `GetPersonEmailPhone` (a bare `throw new NotImplementedException()`) — neither is exposed by the 3-operation `ILegacyDynamicData` WCF contract; they're reachable only via the WinForms/REST client-manager modes calling the `ICore` interface directly, and no caller of either was found in this decompile. | `LegacyDynamicDataManager.SaveLegacyStudentNote`/`GetPersonEmailPhone` (L191-203); contract/manager method-count mismatch confirmed against `ILegacyDynamicDataManager` | [CODE] |

## Business rules

1. **The nightly batch sync is strictly sequential, one student at a time, with a working parallel alternative
   left unused.** `RunBatchDataSync`'s private core always calls `DoDataSyncWithoutParallelProcessing`; the
   4-way-parallel `DoDataSyncWithParallelProcessing` method exists in the same class, fully implemented
   (`Parallel.ForEach` with `MaxDegreeOfParallelism=4` and a lock-protected counter), but is never invoked from
   anywhere. The `UseSingleThread` option that looks like it should select between the two is read into a local
   variable that the method then never uses again. `[CODE]` (`DataSyncManager.cs` L1327-1360, L1400,L1438)
2. **Each student in the batch costs at least one, usually two, complete Reports-engine executions**, each
   independently re-running the external SIS query/report pipeline parameterized to that one student. There is
   no bulk "pull all changed students' data in one query" path anywhere in `DataSyncManager`/`DataSyncCourseManager` —
   confirmed independently in three places (`DataSyncStudent`, `DataSyncManager.RunCourseDataSyncByStudentNumber`,
   `DataSyncCourseManager.DataSyncCourses(string,int)`). Together with rule 1, this is the direct, code-level
   explanation for the real-world observation that the batch student/course sync takes hours because each
   student is synced individually. `[CODE]`
3. **A course's own fields are only re-diffed once per batch run, not once per enrolled student**, via a
   `BatchDataSyncLogId` check — a genuine (partial) mitigation the original authors built in, but one that only
   avoids redundant *writes*, not the redundant per-student *report execution* that rule 2 describes. `[CODE]`
   (`DataSyncCourseManager.SyncCourseChanges` L750)
4. **A course registration is never dropped within `SETTING_DataSync_DropCourseEndDateBuffer` days of the
   course's end date**, even if the SIS feed stops reporting it — logged as "avoided dropping" instead.
   `[CODE]` (`SyncCourseRegistrations` L536-552)
5. **Three independent exemption flags can each suppress sync at a different granularity**: a whole course
   (`IsExemptFromDataSync`, skips all field-level sync), one student's registration in a course
   (`NormalAndExemptFromDataSync`, skips add/drop/undrop only), and one instructor's assignment to a course
   (`IsExemptAssignmentFromDataSync`, protects that specific assignment from removal). `[CODE]`
6. **`IUnivDataAccess` defaults to Clockwork's own database, not an external one.** Its DAO lazily builds its
   OLEDB connection from `Databases.DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork,...)`'s
   own connection string (prefixed `Provider=SQLOLEDB;`) unless a `UnivDataAdapter` has already been placed in
   an app-wide cache under the key `"da"` — and no code anywhere in this decompile ever sets that cache key.
   `[CODE]` (`UnivDataAccessDAO.GetDa()`; `UnivDataAccessManager` constructor reads, never writes, the `"da"`
   cache slot) `[NEEDS-HUMAN]` to confirm whether a live deployment's (missing-from-decompile) WinForms client
   populates this at startup, or whether `IUnivDataAccess` has in practice always targeted Clockwork's own DB.
7. **No permission or role check exists on any operation of `IDataSync`, `IDataSyncCourse`, `IDataMigration`,
   `IUnivDataAccess`, `ILegacyDynamicData`, or `ILegacyWebSettings`.** All 6 service managers are pure pass-throughs
   to their Core managers; the only gate is the standard WCF session-identifier check every contract in the
   application shares. This repeats M18's "zero server-side permission checks" finding for a second,
   independent set of contracts — one of which (`IUnivDataAccess.ExecuteNonQuery`) is arbitrary parameterized
   SQL execution. `[CODE]`
8. **Migration is idempotent by design, not by accident.** `CreateStudents` treats an already-existing (by
   student number) non-deleted account as success without recreating it; `MigrateStudentData`/`MigrateAccommodations`
   pre-load which (person, control-id) pairs already have data and skip writing those unless the caller
   explicitly asks to clear-and-overwrite; `MigrateFiles` skips any external file already present by filename;
   `MigrateAppointments` skips creating a duplicate when an appointment with the identical start time and
   identical attendee set already exists. A migration batch can safely be re-run. `[CODE]`
9. **`MigrateCourses` and `MigrateTestsAndExams` are not partially built — they are unconditional
   `throw new NotImplementedException()`,** despite having full parameter signatures, dedicated entity types
   (`MigrationCourse`, `MigrationTestExam`), and an `AvoidDuplicateAppointmentsEnabled` parameter on the latter
   that is never read. Of the entity-name-implied migration scope (students, appointments, files, courses,
   test/exams), only students, appointments, files, and generic per-student/per-date/accommodation field data
   are actually implemented. `[CODE]`
10. **No part of `IDataMigration` has any confirmed caller.** Unlike every other contract in this module (and
    almost every contract found elsewhere in the project), it has no WinForms-mode, REST-mode, or local-mode
    client-manager implementation at all — only the raw WCF client proxy exists, and nothing in `ClockWorkWeb`,
    `ClockWorkAPI`, `DynamicScreens`, `ReportFunctions`, or the job engine references "DataMigration" in any
    form. `[CODE]`
11. **A "duplicate" lookup course means same Term+Duration+Subject+Course+Section+TimeOfDay with overlapping
    date ranges** — not an exact row-for-row duplicate, and not based on any external/SIS identifier.
    `[CODE]` (`MergeDuplicateCoursesManager.CoursesAreEqual`)
12. **Merging duplicate courses never deletes the losing course row** — it is "removed" by disabling all
    triggers on `lucourses` and shifting its date range 20 years into the past, then re-enabling triggers.
    `[CODE]` (`MergeDuplicateCoursesDAO.ExecuteCourseMergeActions`)
13. **Half of `eDuplicateCourseMergeActionType`'s values are vestigial.** `RemoveCourseRegistration`,
    `RemoveServiceProviderCourseRegistration`, and `UpdateCourseRegistrationInfo` are declared, never constructed
    by `MergeCourses`, and silently no-op'd if they ever reached `ExecuteCourseMergeActions`. `[CODE]`
14. **The two duplicate-course-*registration* cleanup operations use inconsistent tie-break rules**: the
    student-registration cleanup keeps the row with the latest `DateLetterIssued`; the service-provider-request
    cleanup keeps whichever row the query happens to return first, with no date comparison at all. Both report
    their result as a hardcoded `null` regardless of what they actually did. `[CODE]`
15. **All three of Phase 1's distinct "university connectivity" mechanisms are unreached in this decompile.**
    `FlatFileSyncUtility` (flat-file-to-two-hardcoded-tables, OLEDB) has zero callers, superseded by
    `DataSyncManager`'s own generalized `Copy*ToCustomTable` methods; `ClockWorkBridge`'s named-pipe
    `MoveLookupDataIntoClockWork` operation has zero callers, including from the job whose name merely
    resembles it; `UnivDataAccessManager` has no confirmed live caller and defaults to Clockwork's own
    database per rule 6. The actually-live SIS connectivity is entirely mediated by the Reports engine (M18):
    whatever SQL-against-an-external-database, Oracle, or flat-file-import step a staff-authored report
    contains is "the integration," configuration-only and invisible to source-code tracing. `[CODE]`
16. **`ILegacyWebSettings` and M18's `WebSettingReportManager` read the same `websettings2` table through two
    independent, differently-shaped code paths** (one keyed by `(int code, string instanceName)` over WCF, one
    keyed by a single `eWebCustomSetting` enum from inside a report script) — not literal duplication of the
    same operation, but two maintained entry points into the same legacy settings store. `[CODE]`

## Data model

| Entity | Key fields | Meaning | Notes |
|---|---|---|---|
| `DataSyncInfo` | `PreviewStudentDataReportId`, `ImportStudentDataReportId`, `ImportStudentCoursesReportId`, `BatchDataSyncReportId`, `MoveDataIntoClockWorkReportId`, `GroupsReportId` | The six report ids that define "what the SIS feed is" for every sync operation in this module; loaded from six global `OldUserSetting` values. | `[CODE]` |
| `DataSyncBatchParameters` | `LastDataSyncControlId`, `AllowedTimeToRun`, `UseSingleThread`, `OverrideImportStudentCoursesReportId`, `OverrideImportStudentDataReportId` | Options passed into the batch-sync entry point from its calling report step. `UseSingleThread` is read but has no effect (rule 1). | `[CODE]` |
| `DataSyncResult`/`DataSyncError` | `Status (eDataSyncStatus)`, `SyncError.ErrorMessage` | Outcome of a single-student sync call. | `[CODE]` |
| `DataSyncExternalCourse` | `Subject`, `Course`, `Section`, `Term`, `Duration`, `Campus`, `Department`, `CourseNote`, `Credits`, `Instructors[]`, `TimetableItems[]`, `StudentSpecificInfo`, `FinalExamInfos[]`, `MatchingClockWorkLookupCourse` | One parsed external-course row plus its resolved Clockwork match (if any); the central unit `DataSyncCourseManager` diffs. | `[CODE]` |
| `DataSyncExternalCourseInstructor` | `Name`, `Email`, `Phone`, `IsPrimary`, `ClockWorkInstructor` | One instructor row parsed from the external feed. | `[CODE]` |
| `DataSyncExternalCourseStudentSpecific` | per-registration custom fields, `IsEmpty` | Student-specific course data (e.g. a special note) carried alongside the course row; synced "non-empty fields only," never blanking an existing value. | `[CODE]` |
| `DataSyncExternalCourseSyncResult` | `ExternalCourse`, `Lucid`, `InstructorId`, `LookupCourseAction`, `CourseRegistrationAction`, `InstructorAction`, `MiscAction`, `ErrorAction`, `Msg` | One diff/change record emitted by the course-sync engine; one external course can emit several of these. | `[CODE]` |
| `DataSyncInfoSettings` | `OverwriteClockWorkValuesWithExternalEmptyValue`, `DynamicFormType`, `AutomaticallyCreateLookupListItemsIfTheyDontExistInClockWork` | Options for the generic field-sync engine (CW-M19-014). | `[CODE]` |
| `DataSyncInfoAction`/`DataSyncInfoActionResult` | `ActionType (eDataSyncInfoActionType)`, `Result (eDataSyncActionResultType)` | One planned/executed generic field action. | `[CODE]` |
| `DataSyncDataItemJob` | item + `eDataSyncDataItemChangeStatus` | One planned Add/Update/Delete/DoNothing action from `DataSyncDataManager`'s parallel generic engine. | `[CODE]` |
| `QueryRequest` | `Sql`, `Parameters[] (CommonParameter)` | Caller-supplied SQL text plus parameters — the entire input shape of `IUnivDataAccess`. | `[CODE]` |
| `QueryResult` | `DataTable`, `Id`, `ErrorMessage` | Generic result shape — `Id` doubles as "rows affected" (`ExecuteNonQuery`) or "new identity value" (`FillReturnIdentity`). | `[CODE]` |
| `CommonParameter` | `Name`, `Value`, `DbType?` | One SQL parameter. | `[CODE]` |
| `MigrationStudent` | `StudentNumber` (key), `FirstName`, `MiddleName`, `LastName`, `ClockWorkGroupIds[]` (default `[1]`) | A student to create or attach migrated data to. | `[CODE]` |
| `MigrationMapperDataItem` | `DataNamesOrdered[]`, `ClockWorkCid` | Maps one or more external field names to one Clockwork Dynamic-Forms control id; multiple external names get concatenated (`\0`-joined) into a single synthetic field. | `[CODE]` |
| `MigrationDataItem` | `DataName` (key), `DataValue` | One migrated field value for one student/appointment. | `[CODE]` |
| `MigrationAppointment` | `StartDateTime`, `EndDateTime`, `Subject`, `Memo`, `StudentId`, `StaffId`, `Location`, `IsCancelled/Tentative/NoShow/Private`, `ExternalAppId`, `DataItems[]` | A legacy appointment to migrate. | `[CODE]` |
| `MigrationTestExam : MigrationAppointment` | + `Course (MigrationCourse)` | Specialization for exam-booking migration — **declared, never used** (CW-M19-029). | `[CODE]` |
| `MigrationCourse` | `ExternalCourse (DataSyncExternalCourse)` | Reuses DataSync's own course-row type — **declared, never used**. | `[CODE]` |
| `MigrationFile` | `StudentNumber`, `FilenameWithPath` | One file to attach to a student's file-list control. | `[CODE]` |
| `MigrationCreateStudentResult` | `StudentNumber`, `PersonId`, `Status (eMigrationCreateStudentStatus)` | Outcome of one `CreateStudents` row. | `[CODE]` |
| `MigrationDataItemResult` | `StudentNumber`, `DataItemName`, `DataItemValue`, `Status (eMigrationDataItemStatus)`, `ErrorMessage` | Outcome of one migrated field. | `[CODE]` |
| `MigrationAppointmentItemResult` | `ExternalAppointment`, `Status (eMigrationAppointmentItemStatus)`, `ErrorMessage` | Outcome of one migrated appointment (also reused, slightly oddly, as the status type for `MigrateFiles` results). | `[CODE]` |
| `DuplicateCourseSet` | `DuplicateCoursesWithInfo[] (DuplicateCourse)` | One group of ≥2 courses judged duplicates of each other. | `[CODE]` |
| `DuplicateCourse` | `LookupCourse`, `CourseRelatedInfo`, `MergeResult` | One member of a duplicate set. | `[CODE]` |
| `DuplicateCourseMergeAction` | `ActionType (eDuplicateCourseMergeActionType)`, `OldLucid`, `NewLucid`, `TableAndColumnToApplyTo` | One planned repoint/removal action. | `[CODE]` |
| `TableAndColumn` | `Table (eClockWorkTable)`, `Column (eClockWorkColumn)`, `OtherColumnName` | Generic table/column reference, shared with M01's student-merge engine. | `[CODE]` |
| `DuplicateCourseMergeResult` | `Status (eDuplicateCourseMergeStatus)`, `ErrorMessage`, `Action` | Outcome of one merge action (or a batch start/end marker). | `[CODE]` |
| `DynamicDataDecryptedPreviewItem` | `DataId`, `ControlValue (byte[])`, `ControlValuePlainText` | One decrypted preview of a stored Dynamic-Forms value, keyed to the row in `otherinfops`/`otherinfopa`/`otherinfoaccommodationps`. | `[CODE]` |
| `LegacyStudentNote` | `PersonId`, `ControlId`, `ControlValue` | A note value write target for the (unreachable) `SaveLegacyStudentNote`. | `[CODE]` |

```mermaid
erDiagram
    DataSyncInfo ||--o{ DataSyncExternalCourse : "report ids drive parsing of"
    DataSyncExternalCourse ||--o{ DataSyncExternalCourseInstructor : "has"
    DataSyncExternalCourse ||--o{ DataSyncExternalCourseSyncResult : "produces"
    DataSyncExternalCourse ||--|| LookupCourse : "matches (M11)"
    DataSyncInfoSettings ||--o{ DataSyncInfoAction : "configures"
    DataSyncInfoAction ||--|| DataSyncInfoActionResult : "yields"
    QueryRequest ||--|| QueryResult : "UnivDataAccess request/response"
    MigrationStudent ||--o{ MigrationDataItem : "carries"
    MigrationMapperDataItem ||--o{ MigrationDataItem : "maps"
    MigrationStudent ||--o{ MigrationCreateStudentResult : "CreateStudents result"
    MigrationAppointment ||--|| MigrationAppointmentItemResult : "MigrateAppointments result"
    MigrationTestExam }o--|| MigrationCourse : "declared, unused"
    MigrationTestExam --|> MigrationAppointment : "is-a"
    DuplicateCourseSet ||--o{ DuplicateCourse : "contains"
    DuplicateCourse ||--|| DuplicateCourseMergeResult : "merge outcome"
    DuplicateCourseMergeAction ||--|| TableAndColumn : "applies to"
    DynamicDataDecryptedPreviewItem }o--|| LegacyStudentNote : "same storage family (otherinfo*)"
```

### Entity <-> table mapping

| Entity/mechanism (C#) | Live table(s) | Confirmed PK | Row count | Notes |
|---|---|---|---|---|
| `CUSTOM_*` generic staging (CW-M19-016/017) | `CUSTOM_<name>` (dynamic), `CUSTOM_ExternalInternalMappings` | n/a (dynamic) | not individually queried this pass | naming-convention-only link, confirmed by DAO method names |
| `BatchDataSyncLog` (CW-M19-020) | `BatchDataSyncLog` | not confirmed this pass | — | `[CODE]` existence confirmed in Phase 2; not re-queried here |
| Online-Intake prefill/finalize (CW-M19-015) | `people_intake` (PK not re-derived here), `maininfointake`/`otherinfointake`/`datetimeinfointake`/`imageinfointake` | — | 2,657 / 15,830 / 19,277 / 18 / 5,389 | `[CODE: live schema export]` — all confirmed live and populated; real mechanism, not dead scaffolding |
| Intake sync target (same feature) | `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops`, `DateTimeInfoPS` | — | — | `[CODE: live schema export]` — M16's generic PerStudent family, confirmed live (see M15/M16 for shared schema) |
| `DataSyncExternalCourse` match target | `lucourses`, `lucoursedata`, `lucourseinstructor`, `timetable`, `lucoursealternatecontact`/`LuCourseAltContact` | not re-derived this pass | — | `[CODE]` confirmed via live DAO SQL text (`DataSyncCourseDAO`), not re-queried against the schema export this pass |
| *(claimed by CW-M19-018, actually unrelated)* | `people` | — | — | `[CODE: live schema export]` — `sp_DataSync_LoadCustomCourses`'s real body reads `people`, not a `CUSTOM_courses`-shaped table; see confirmed defect above |
| *(no corresponding entity anywhere in this module, or any module)* | `cal_acoms.*` (6 tables) | each has its own int identity PK | 0 (all six) | `[CODE: live schema export]` — write-only staging target with no first-class Clockwork entity; see Phase 4 finding above. If a rebuild needs to model this, it would be a new concept, not a mapping of an existing one |
| `sp_DATABASE_DeleteStudent*` (not this module's) | — | — | — | belongs to M01; see Phase 4 finding above |

```mermaid
erDiagram
    PEOPLE_INTAKE ||--o{ MAININFOINTAKE : "staged PerStudent fields"
    PEOPLE_INTAKE ||--o{ OTHERINFOINTAKE : "staged PerStudent fields (encrypted)"
    PEOPLE_INTAKE ||--o{ DATETIMEINFOINTAKE : "staged date fields"
    PEOPLE_INTAKE ||--o{ IMAGEINFOINTAKE : "staged image fields"
    MAININFOINTAKE }o..o{ MAININFOPS : "sp_DataSync_dataSyncIntakeData_Main_InsertOrUpdate copies by (personid,controlid) - no dataid scoping, see defect"
    OTHERINFOINTAKE }o..o{ OTHERINFOPS : "..._Other_InsertOrUpdate, same pattern"
    DATETIMEINFOINTAKE }o..o{ DATETIMEINFOPS : "..._Date_InsertOrUpdate, same pattern"
    IMAGEINFOINTAKE }o..o{ IMAGEINFOPS : "..._Image_InsertOrUpdate, same pattern"

    PEOPLE_INTAKE {
        int personid "fake/intake person id"
        varchar student_no "encrypted"
        bit isactive "soft-deactivated on finalize, not deleted"
        datetime dateadded
    }

    CAL_ACOMS_LETTERS {
        int letter_id PK
        varchar term_code
        varchar subject_code
        varchar course_number
        varchar section_number
        varchar student_number
        varchar enrolled
        datetime2 released
        varchar acknowledged
    }
    CAL_ACOMS_STUDENT_ADVISORS {
        int student_advisor_id PK
        varchar spriden_id "Banner SIS person surrogate key"
        varchar advisor_id
    }
    CAL_ACOMS_ACCOMMODATIONS { int accommodation_id PK }
    CAL_ACOMS_ADVISORS { int advisors_table_id PK }
    CAL_ACOMS_COURSE_NETLINKS { int course_netlink_id PK }
    CAL_ACOMS_LETTER_ACCOMMODATIONS { int letter_accommodation_id PK }
```

The `cal_acoms` block above is drawn with **no relationship lines to anything** deliberately — zero FK
constraints exist among the six tables or to any `dbo` table (confirmed, `02-foreign-keys.csv`), and zero
rows exist in any of them. This is an accurate, not incomplete, picture of an isolated schema island.
`[CODE: live schema export]`

## Statuses and state machines

- **`eDataSyncStatus`** (4): `Unknown`, `CompletedSuccessfully`, `Failed`, `FailedCantFindStudentNumber`. `[CODE]`
- **`eDataSyncCourseRegistrationAction`** (5): `eNoChange`, `eAdded`, `eDropped`, `eIgnoredDueToCourseDataSyncExemption`, `eUnDropped`. `[CODE]`
- **`eDataSyncCourseLookupCourseAction`** (18): `eNoChange`, `eUpdatedPrimaryInstructor`, `eUpdatedInstructorList`, `eUpdatedAltContactList`, `eChangedLocation`, `eSetLocation`, `eChangedCampus`, `eSetCampus`, `eUpdatedTimetable`, `eCreatedCourse`, `eRemovedSecondaryInstructor`, `eAddedSecondaryInstructor`, `eCreateFinalExam`, `eUpdateFinalExam`, `eUpdatedCampus`, `eUpdatedDepartment`, `eSetDepartment`, `eUpdatedCourseNote`. `[CODE]`
- **`eDataSyncCourseInstructorAction`** (3): `eNoChange`, `eCreatedInstructor`, `eUpdatedInstructorNameEmailPhone`. `[CODE]`
- **`eDataSyncCourseMiscAction`** (3): `eNoAction`, `eCreatedSubject`, `eSkippedSyncBecauseOfEmptyCourseListButMarkedCid8`. `[CODE]`
- **`eDataSyncCourseError`** (6): `eNoError`, `eFailedToCreateCourse`, `eUnknownError`, `eUnableToLocateStudentPersonId`, `eMissingMatchingClockWorkCourse`, `eUnableToLocateNotetakerServiceProviderId`. `[CODE]`
- **`eDataSyncDataItemChangeStatus`** (5): `Unknown`, `DoNothing`, `Update`, `Delete`, `Add`. `[CODE]`
- **`eDataSyncDataItemStatus`** (3): `Unknown`, `Successful`, `Failed`. `[CODE]`
- **`eDataSyncDataStatus`** (5): `Unknown`, `Successful`, `SuccessfulNoData`, `FailedStudentNotInClockWork`, `Failed`. `[CODE]`
- **`eDataSyncActionResultType`** (7, corrected 2026-12-09 from 6 — the list below was already complete, only the count label was wrong): `Unknown`, `ClockWorkDataClearedSuccess`, `ClockWorkDataUpdatedSuccess`, `ClockWorkDataClearedFail`, `ClockWorkDataUpdatedFail`, `FailBecauseStudentNoNotFound`, `FailedToParseExternalData`. `[CODE]`
- **`eDataSyncInfoActionType`** (3): `NoAction`, `ClearClockWorkField`, `UpdateClockWorkField`. `[CODE]`
- **DTO-side mirrors (6, same member sets as their Entity-side counterparts above)**: `eDataSyncStatusDTO`, `eDataSyncCourseRegistrationActionDTO`, `eDataSyncCourseLookupCourseActionDTO`, `eDataSyncCourseInstructorActionDTO`, `eDataSyncCourseMiscActionDTO`, `eDataSyncCourseErrorDTO`. `[CODE]`
- **`eMigrationCreateStudentStatus`** (`[Flags]`, 5 + `Unknown=0`): `Successful=1`, `Failed=2`, `StudentAlreadyExistsInClockWork=4`, `MissingStudentNumber=8`, `FailedToCreatePersonInClockWorkDatabase=16`. `[CODE]`
- **`eMigrationDataItemStatus`** (`[Flags]`, 13 + `Unknown=0`): `Successful=1`, `Failed=2`, `Ignored=4`, `MissingStudent=8`, `NoData=16`, `SuccessfulAndNoData=17`, `MissingMapper=32`, `MissingClockWorkField=64`, `UnSupportedControlCode=128`, `InvalidData=256`, `FailedToFindLookupListItem=512`, `CantFindOrCreatePerDateEntryId=1024`, `SuccessfulDeleteData=2048`, `FailedToParseBase64FileData=4096`, `SuccessfulSkippedBecauseDataAlreadyExistsInClockWork=8192`. `[CODE]`
- **`eMigrationAppointmentItemStatus`** (`[Flags]`, 7 + `Unknown=0`): `Successful=1`, `Failed=2`, `Ignored=4`, `MissingClockWorkStudent=8`, `MissingClockWorkStaff=16`, `InvalidDateTimes=32`, `AppAlreadyExistsInClockWork=64`, `UnableToCreateAppInClockWorkDatabase=128`. `[CODE]`
- **`eMigrationExternalCourseStatus`** (4): `Unknown`, `Successful`, `Failed`, `Ignored` — belongs to the never-implemented `MigrateCourses` operation. `[CODE]`
- **`eDuplicateCourseMergeActionType`** (6): `None`, `ChangeLucid`, `RemoveCourseRegistration` *(never produced/handled)*, `RemoveServiceProviderCourseRegistration` *(never produced/handled)*, `UpdateCourseRegistrationInfo` *(never produced/handled)*, `RemoveLookupCourse`. `[CODE]`
- **`eDuplicateCourseMergeStatus`** (7): `Unknown`, `Success`, `Failed`, `TestModeNotRun`, `BatchProcessStarted`, `BatchProcessCompletedSuccessfully`, `BatchProcessFailedInterrupted`. `[CODE]`
- **`eDuplicateCourseInfoTable`** (9): `Unknown`, `LuCourses`, `LuCourseInstructor`, `LuCourseAltContact`, `Courses`, `Exams`, `AppointmentCourses`, `ServiceProviderRequests`, `ServiceProviderApplicationCourses`, `Timetable`. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Normal : SIS reports registration
    Normal --> Dropped : SIS stops reporting it AND days-to-course-end > DropCourseEndDateBuffer
    Normal --> Normal : SIS stops reporting it BUT days-to-course-end <= buffer (drop skipped, logged)
    Dropped --> Normal : SIS reports it again (eUnDropped)
    NormalAndExemptFromDataSync --> NormalAndExemptFromDataSync : never touched by sync (exemption flag)
    [*] --> [*] : no ClockWork row yet + SIS reports it -> new row created (eAdded)
```

## Workflows

### Nightly batch sync (confirmed per-student, sequential)

```mermaid
sequenceDiagram
    participant Job as ClockWorkServerBatchDataSyncJob (M20)
    participant DSM as DataSyncManager
    participant RM as ReportManager (M18)
    participant Loop as DoDataSyncWithoutParallelProcessing
    participant DS as DataSyncStudent (per student)

    Job->>DSM: RunBatchDataSync()
    DSM->>RM: ExecuteReport2(SETTING_DataSync_BatchImportReportId)
    Note over RM: report pipeline includes a Data_Sync_Update_All_Students step
    RM->>DSM: RunBatchDataSync(studentsTable, params) [step hands off here]
    DSM->>DSM: build student-number list, create BatchDataSyncLog row
    DSM->>Loop: DoDataSyncWithoutParallelProcessing(list, DataSyncStudent)
    loop for each student, one at a time
        Loop->>DS: DataSyncStudent(options, snum)
        DS->>RM: ExecuteReport2(ImportStudentDataReportId, snum)
        DS->>RM: ExecuteReport2(ImportStudentCoursesReportId, snum)
        Note over DS: course-level fields only re-diffed once per BatchDataSyncLogId,<br/>but the report round trip above still happens every time
    end
    DSM->>DSM: UpdateBatchSync(logId, successCount, error)
```

### On-demand sync at self-registration

```mermaid
flowchart LR
    A[Student completes Intake / Vet / Workshop2 / TutoringTutors / TutorSchedule registration] --> B[ClockWorkWeb page calls DataSyncClientManager.RunFullDataSyncForExistingStudent]
    B --> C[DataSyncManager.RunFullDataSyncForExistingStudent]
    C --> D[ReportManager.ExecuteReport2 - ImportStudentDataReportId]
    D --> E[ReportManager.ExecuteReport2 - ImportStudentCoursesReportId]
    E --> F[Student sees their real SIS courses immediately, no nightly-batch wait]
```

### Duplicate course detection and merge

```mermaid
flowchart TD
    A[LoadPossibleDuplicateCourses: load all courses in date range] --> B[Sort by Term.Duration.Subject.Course.Section.TimeOfDay.StartDate]
    B --> C{Adjacent rows share same Term/Duration/Subject/Course/Section/TimeOfDay AND overlapping dates?}
    C -- yes --> D[Group into a DuplicateCourseSet]
    C -- no --> E[Not a duplicate]
    D --> F[Pick first course in set as survivor]
    F --> G[Queue ChangeLucid action per duplicate x ~24 table/column pairs]
    F --> H[Queue RemoveLookupCourse action per duplicate]
    G --> I[ExecuteCourseMergeActions: one DB transaction]
    H --> I
    I --> J[ChangeLucid -> UPDATE table SET col=newLucid WHERE col=oldLucid]
    I --> K[RemoveLookupCourse -> disable triggers, shift lucourses dates -20 years, re-enable triggers]
```

## Notifications and documents

No email, letter, or notification of any kind was found triggered by any mechanism in this module. The batch
sync's only record of what happened is the `BatchDataSyncLog` row (expected count / success count / error
message) and NLog trace/debug/warn/error log lines — no notification is sent to staff on sync failure, and no
UI was found that even displays `BatchDataSyncLog`'s contents. Migration operations return in-memory result
lists to whatever (unconfirmed) caller invoked them; nothing persists or emails those results either. `[CODE]`

## Permissions and settings

No `eUserPermissionType` entry and no server-side permission check of any kind gates any operation in this
module (Business rule 7) — the generic session-identifier check every WCF operation in the application shares
is the only barrier. Settings are all global (`OldUserSetting`, "Everyone" scope), not per-user:

| Key | Purpose | Enforcement found? |
|---|---|---|
| `SETTING_DataSync_BatchImportReportId` | Which report the nightly batch job runs | Read by `DataSyncManager.RunBatchDataSync()` `[CODE]` |
| `SETTING_DataSync_MoveDataIntoClockWorkReportid` | Which report the "move data into ClockWork" job runs | Read by `DataSyncManager.RunMoveDataIntoClockWork()` `[CODE]` |
| `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase` | Maps to `DataSyncInfo.ImportStudentDataReportId` | Read by `DataSyncInfoManager.LoadDataSyncInfo` `[CODE]` |
| `SETTING_ReportNumberToRunForImportingStudentCourses` | Maps to `DataSyncInfo.ImportStudentCoursesReportId` | Read by `DataSyncInfoManager.LoadDataSyncInfo` `[CODE]` |
| `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase` | Maps to `DataSyncInfo.PreviewStudentDataReportId` | Read by `DataSyncInfoManager.LoadDataSyncInfo` `[CODE]` |
| `SETTING_ReportNumberToRunForGettingGroupMembershipsForStudentsFromExternalDatabase` | Maps to `DataSyncInfo.GroupsReportId` | Read by `DataSyncInfoManager.LoadDataSyncInfo` `[CODE]` |
| `SETTING_DataSync_DropCourseEndDateBuffer` | Days-before-course-end under which a registration is never auto-dropped | Read by `DataSyncCourseManager.SyncCourseRegistrations` `[CODE]` |
| `SETTING_DataSync_DisableFinalExamSync` | Globally turns off final-exam class-test-definition sync | Read by `DataSyncCourseManager.SyncClassTestDefinitionsForFinalExams` `[CODE]` |
| `SETTING_RunDataSyncReportsLocally` *(cross-ref M18)* | Forces data-sync report steps to run on the WinForms client even when the server is reachable | Declared; consumed by the (missing-from-decompile) WinForms report runner per M18 `[NEEDS-HUMAN]` |
| `NOTETAKINGB_UsernameIsActuallyStudentNumber` / `NOTETAKINGB_ReportIdToRetreiveNotetakerStudentNumberFromUsername` | How to resolve a notetaker's username to a student number for course preview | Read by `DataSyncManager.GetStudentNumberForNotetakerUserName` `[CODE]` |

No sync-schedule/frequency setting exists in this module's own scope — the nightly batch's actual cadence is
whatever cron schedule M20's generic `ClockWorkServerJob`/Hangfire engine assigns to
`ClockWorkServerBatchDataSyncJob`; not re-derived here. `[CODE]`/cross-ref M20.

Who can trigger a sync or migration: no permission check was found anywhere (rule 7), so in principle any
authenticated WCF caller could invoke any operation in this module, including arbitrary SQL via
`IUnivDataAccess.ExecuteNonQuery`. In practice, reachability is what limits exposure — most of these operations
have no confirmed UI caller at all (see Features). `[CODE]`/`[NEEDS-HUMAN]` for what, if anything, restricts
this operationally today.

## Integrations and jobs

- **M20 (Jobs)**: `ClockWorkServerBatchDataSyncJob` → `DataSyncManager.RunBatchDataSync()`; `ClockWorkServerDataSyncMoveDataIntoClockWork`
  → `DataSyncManager.RunMoveDataIntoClockWork()` (**not** the `ClockWorkBridge`, correcting Phase 1 — see
  CW-M19-024). Scheduling/retry mechanics are M20's subject, not re-derived here. `[CODE]`
- **M18 (Reports engine)**: the actual mechanism for "what does the SIS feed look like" — every sync operation
  in this module ultimately runs a staff-authored report; the `DataSync_*`/`CustomData*`/`Import_User_Data`
  step-type family (already catalogued by M18) is this module's report-facing surface. `[CODE]`
- **M03 (Intake)**: `DataSyncInfoManager`/`DataSyncDataManager`'s Intake-specific methods pre-fill and finalize
  the online intake form with SIS data. `[CODE]`
- **M13 (Service providers/Notetaking)**: `IDataSync.GetNotetakerPreviewExternalCoursesBy*`/`GetNotetakerPreviewData*`
  consumed by Notetaking to preview a notetaker's current external courses. `[CODE]`
- **M11 (Courses)**: `DataSyncCourseManager` writes directly into M11's `LookupCourse`/`LookupInstructor`/`LookupSubject`/
  timetable tables; `MergeDuplicateCoursesManager` (CW-M19-034/035) is the course-side counterpart to M01's
  student-merge tool and operates on the same tables. `[CODE]`
- **External SIS/university database**: never reached directly by any code traced in this module (Business
  rule 15) — only indirectly, through whatever a staff-authored report is configured to query.
  `[CODE]`/`[NEEDS-HUMAN]`
- **A separate on-box `DataSyncBridge.svc` process**: referenced by `ClockWorkBridge`'s named-pipe endpoint
  address, but that process (if it exists at all in a live deployment) has no confirmed caller from anything in
  this decompile. `[CODE]`/`[NEEDS-HUMAN]`

## DB objects referenced

(Also to be appended to `db-objects-referenced.md` centrally — not edited directly by this module per
instructions.)

| Module | DAO method | Object name | Read/Write |
|---|---|---|---|
| M19 | `DataSyncDAO.GetDatabaseCustomColumnNames`/`WriteCustomDataRow`/`DeleteAllCustomData`/`LoadCustomData` | `CUSTOM_<name>` (dynamically named, e.g. `CUSTOM_courses`, `CUSTOM_data`) | R/W |
| M19 | `DataSyncDAO.WriteCustomDataMappings`/`LoadCustomDataMappings(ForMultipleTables)` | `CUSTOM_ExternalInternalMappings` | R/W |
| M19 (dead) | `FlatFileSyncUtility.LoadCustomDataMappings`/`WriteCustomDataMappings` | `CUSTOM_ExternalInternalMappings` (same table, unreachable second writer) | R/W |
| M19 | `DataSyncDAO.GetNewBatchDataSyncLogId`/`UpdateBatchSync` | `BatchDataSyncLog` | R/W |
| M19 | `DataSyncDAO` string-splitting helper | `splitstrings2` | R |
| M19 | `DataSyncCourseDAO` course lookup/join queries | `LUCourses`/`lucourses`, `lucourseinstructor`, `lucoursedata`, `timetable`, `lucoursealternatecontact`/`LuCourseAltContact` | R/W |
| M19 | `DataSyncCourseDAO` string-splitting helper | `splitorderids` | R |
| M19 | `MergeDuplicateCoursesDAO.MergeDuplicateCourseRegistrationsWithSameLuCourseIdForStudents` | `courses`, `lucourses` | R/W |
| M19 | `MergeDuplicateCoursesDAO.MergeDuplicateCourseRegistrationsWithSameLuCourseIdForServiceProviders` | `serviceproviderapplicationcourses`, `lucourses` | R/W |
| M19 | `MergeDuplicateCoursesDAO.ExecuteCourseMergeActions` | `lucourses` + ~24 referencing tables: `AccommodationEmailsSent`, `AccommodationLetterOutPending`, `AccommodationLoaIssued`, `AccommodationsApproval`, `AppointmentCourses`, `Appointments`, `Archive_AppointmentCourses`, `Archive_exams`, `Cache_lucourses_simplifiedCrosslisted`, `Caching_AccommodationsModified`, `Courses`, `EmailHistory`, `EmailOut`, `ExamImportLog`, `ExamRequest`, `Exams`, `LuCourseInstructor`, `NotetakerDocument`, `ServiceProviderApplicationCourses`, `ServiceProviderNotes`, `ServiceProviderRequests`, `ServiceProviderRequestsHistory`, `TestsSubmitted`, `Timetable` | W |
| M19 | `LegacyDynamicDataDAO.GetDynamicDataDecryptedPreviewItemsForPerStudentData`/re-encrypt/re-decrypt | `otherinfops` | R/W |
| M19 | `LegacyDynamicDataDAO` (per-appointment variants) | `otherinfopa` | R/W |
| M19 | `LegacyDynamicDataDAO` (accommodation variants) | `otherinfoaccommodationps` | R/W |
| M19 | `LegacyDynamicDataDAO.LookupStaffSignature` | `imageinfops`, `settingsgroups` (hardcoded settingcode 99719 lookup) | R |
| M19 | `LegacyWebSettingsDAO.GetWebSettingValue` | `websettings2` (also read by M18's `WebSettingReportManager`) | R |
| M19 | `UnivDataAccessDAO.*` | caller-supplied SQL text — no fixed table; defaults to Clockwork's own database (rule 6) | R/W (arbitrary) |
| M19 | `DataMigrationManager` (no dedicated DAO/tables of its own) | writes through M16's `DynamicDataDAO` (`otherinfops`/`otherinfopa`/`otherinfoaccommodationps`), M01's `PeopleManager` (`people`/group tables), M05's appointment DAO, and M03/M16's file-list control storage | R/W |
| M19 | `DataSyncInfoDAO` → `sp_intake_dataSyncIntakeData` (orchestrator; confirmed live) | `people_intake` (2,657 rows), `maininfointake`/`otherinfointake`/`datetimeinfointake`/`imageinfointake` (15,830/19,277/18/5,389 rows) | R |
| M19 | same orchestrator, per-field fan-out (confirmed live) | `sp_DataSync_dataSyncIntakeData_Main_InsertOrUpdate` → `maininfops`; `..._Other_InsertOrUpdate` → `otherinfops`; `..._Date_InsertOrUpdate` → `datetimeinfops`; `..._Image_InsertOrUpdate` → `imageinfops`; also writes `DateTimeInfoPS` directly for the `DATEADDED` backfill | R/W — see confirmed defect above (UPDATE not scoped by `dataid`) |
| M19 | `DataSyncCourseDAO.LoadCustomCoursesTable` → `sp_DataSync_LoadCustomCourses` (confirmed live, confirmed stale/mismatched body) | `people` (not any course-shaped table — see confirmed defect above) | R |
| M19 *(not — see Phase 4 finding; belongs to M01)* | `Common.DAO.Impl/People/StudentManagementDAO.cs` | `sp_DATABASE_DeleteStudent`/`sp_DATABASE_DeleteStudentData` | R/W — cross-referenced only, documented in M01 |
| M19 *(status `[NEEDS-HUMAN]` — see Phase 4 finding)* | no confirmed reader/writer anywhere (SQL-side or C#-side) in this decompile | `cal_acoms.accommodations`/`advisors`/`course_netlinks`/`letter_accommodations`/`letters`/`student_advisors` (separate schema, 0 rows each, no FKs) | none found |

## UI entry points

- `ClockWorkWeb/.../user/Intake/user_Intake_register.cs`, `user/vet/user_vet_register.cs`,
  `user/workshop2/user_workshop2_Newuser.cs`, `user/TutoringTutors/user_TutoringTutors_registration.cs`,
  `user/appt/user_TutorSchedule_NewUser.cs` — student self-registration pages; each calls
  `DataSyncClientManager.RunFullDataSyncForExistingStudent` as part of account creation. Role: student.
  Layout = `[NEEDS-HUMAN]`.
- `ClockWorkWeb/admin/settings/admin_settings_InstallCheck.aspx` (`admin_settings_InstallCheck.cs`) — staff/admin
  install-health page; includes a confirmed "notetaker data sync test" button
  (`btn_notetakerDataSyncTest_Click`) that calls `INotetakingClientDataSyncWebClientManager.GetNotetakerAndCourseInfo`
  and displays the resolved notetaker name, matched external courses, data source, student number, and
  username. The rest of this page's checks belong to `Common.Core.ClockWorkAudit` (M21), not re-derived here.
  Role: staff/admin. Layout = `[NEEDS-HUMAN]`.
- `ClockWorkWeb/.../user/NotetakingNotetakers/{AddCourse,AdminTest,NotetakerAppNew}.cs` — Notetaking pages
  (M13's domain) that consume `IDataSync`'s notetaker-preview operations; not re-documented here beyond the
  cross-reference.
- No UI entry point of any kind was found for: `IDataMigration` (any operation), `MergeDuplicateCoursesManager`
  (any operation), `IUnivDataAccess` (any operation), `ILegacyDynamicData` (any operation), `ILegacyWebSettings`
  (any operation), or the `ClockWorkBridge` named-pipe operations. `[CODE]`
- The six `DataSyncInfo` report-id settings and the `DropCourseEndDateBuffer`/`DisableFinalExamSync` settings
  are plain `OldUserSetting` values; they are presumably editable through the same generic settings
  administration screen M02 already documents, not a dedicated DataSync settings page — no DataSync-specific
  settings UI was found. `[CODE]`/`[NEEDS-HUMAN]`

## Open questions `[NEEDS-HUMAN]`

1. Does `IUnivDataAccess` actually reach an external university database in any live deployment? No code in
   this decompile ever populates the `"da"` cache slot its DAO checks before falling back to Clockwork's own
   database connection string — confirm whether a WinForms-client startup routine (not present in this
   decompile) does this, or whether the feature has, in practice, always pointed at Clockwork's own DB.
2. Is the `ClockWorkBridge`/`DataSyncBridge.svc` separate process actually deployed and running at UVic (or any
   site), given that nothing in this decompile calls its named-pipe operations? Is it legacy/retired, or is its
   caller simply outside this decompile (e.g., invoked by an external script)?
3. Is `IDataMigration` still used at all — e.g., by a TechnoPro-internal onboarding tool not included in this
   decompile — or is it entirely vestigial from an early customer's onboarding, with `MigrateCourses`/
   `MigrateTestsAndExams` never finished because they were never actually needed in practice?
4. Is `MergeDuplicateCoursesManager` ever run today? Given it has no WCF contract, UI, or job of any kind, is
   there a separate internal tool (e.g. a TechnoPro support script using the server's assemblies directly, or a
   SQL script) that performs the equivalent cleanup when duplicate courses are noticed, or has this simply never
   been needed/run?
5. What, operationally, limits who can call `IUnivDataAccess.ExecuteNonQuery` (arbitrary parameterized SQL) or
   any other operation in this module, given zero server-side permission checks were found? Is network-level
   access to the WCF endpoint the only real control?
6. Is `RunBatchDataSyncForOldCourses`/`ImportOldCourses` ("old courses") still an active, separate code path for
   some data source, or is it dead legacy left over from an earlier SIS integration — its relationship to the
   main course-sync path was not fully resolved.
7. Confirm whether the real-world "batch sync takes about 4 hours" report is specifically about the student/course
   batch traced in CW-M19-001-003, and whether disabling `DontSyncData`/scoping to changed students only (via
   `LastDataSyncControlId`) is already used operationally to reduce the student count processed per run.
8. Does UVic (or any site) actually use the `ReportFunctions/ClockWorkDataSync`/`ReportFunctions/DataSync`
   subtrees — a third, WinForms-local, apparently self-contained reimplementation of course-sync types
   (`DataSyncAction`, `DataSyncCourse`, `DataSyncInstructor`, etc.) found inside the legacy report-builder tool,
   separate from both `Common.Core.DataSync.DataSyncCourseManager` and the dead `FlatFileSyncUtility`? This
   extends M18's already-flagged "ReportFunctions runs its own legacy pre-WCF engine" open question
   specifically to data sync, and was not traced further here (out of this module's evidence budget).
9. **New from Phase 4 — `cal_acoms` schema.** Is the one-way daily sync into CAL ACOMS (named as a known
   institutional pain point in `CLOCKWORK_FEATURE_MAP_PLAN.md` §8.3, via a destination-side package
   `PKG_CLOCKWORK_LOAD`) still running today? The live `cal_acoms.*` staging tables that most plausibly
   correspond to it are schema-complete but hold zero rows, have no FK relationships to anything, and are
   touched by no stored procedure, view, or function found anywhere in the live database or this decompile's
   C# — so this export cannot confirm the sync is active, decommissioned, or simply pulled from the Oracle
   side directly against `dbo.*` (bypassing `cal_acoms` as a staging layer entirely). This is a **fourth**
   university-connectivity surface alongside the three (`FlatFileSyncUtility`/`ClockWorkBridge`/
   `UnivDataAccessManager`) Business rule 15 already found dead/unreached — unlike those three, this one isn't
   even traceable from the Clockwork side at all, since whatever runs `PKG_CLOCKWORK_LOAD` lives outside both
   this decompile and (per the proc/view/function search) this database. Confirm operationally whether this
   sync still runs, and if so, by what mechanism (a SQL Agent job not captured in this export, a linked-server
   pull from the Oracle side, an external ETL tool, or a scheduled task outside the database entirely).
   `[NEEDS-HUMAN]`
10. **New from Phase 4** — is the `sp_DataSync_LoadCustomCourses` mismatch (live body returns a paginated
    `people` listing, not course data, despite backing `CreateLookupCoursesFromCustomCoursesTable`) a known,
    already-worked-around issue, or a live latent bug? If `DataSyncCourseManager.CreateLookupCoursesFromCustomCoursesTable`
    is ever actually invoked in production, confirm what currently happens (an exception when the course-parsing
    code looks for columns like `course`/`subject` that don't exist in a `people` result set, or something
    else) — this evidence makes it very unlikely this specific course-catalog-bootstrap path currently works
    at all, if it is reachable. `[CODE: live schema export]`/`[NEEDS-HUMAN]` operational impact.
11. **New from Phase 4** — do multiple historical `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops` rows
    ever actually exist for the same `(personid, controlid)` pair in production? If so, the `_InsertOrUpdate`
    procs' unscoped `UPDATE` (no `dataid` filter) would silently overwrite every historical row with the
    latest intake value, not just the most recent one — worth a direct data check
    (`SELECT personid, controlid, COUNT(*) ... GROUP BY ... HAVING COUNT(*) > 1`) against production if this
    matters to data-integrity assumptions in a rebuild. `[NEEDS-HUMAN]`

## Pain points and improvement ideas

*(Observations from the code only — not recommendations.)*

- **The "batch sync takes about 4 hours because each student is synced one at a time" issue has a precise,
  reproducible code explanation**: the batch loop is hardcoded to its sequential path even though a working
  4-way-parallel alternative exists unused in the same class (`DoDataSyncWithParallelProcessing`), and — more
  fundamentally — every student causes at least one, usually two, complete Reports-engine executions of its own
  (the "Import Student Data"/"Import Student Courses" reports, each independently querying/parsing the SIS feed
  for that one student). A course shared by many students at least avoids re-diffing its own fields more than
  once per batch run, but that optimization doesn't touch the per-student report round trip that dominates the
  cost.
- **Three "university connectivity" mechanisms Phase 1 identified as architecturally distinct are, in this
  decompile, either dead code or unreached**: `FlatFileSyncUtility` (superseded internally, zero callers),
  `ClockWorkBridge`'s named-pipe bridge (zero callers, including from the job whose name coincidentally matches
  its own operation name), and `UnivDataAccessManager` (no confirmed caller, and defaults to Clockwork's own
  database rather than an external one). A team planning a rebuild should not assume any of these three
  represent live integration patterns to preserve — the live pattern is "a staff-authored report queries
  wherever it's configured to query."
- **`IUnivDataAccess.ExecuteNonQuery`/`Fill`/`ExecuteScalar` accept arbitrary caller-supplied SQL text with zero
  query validation and zero server-side permission check** — the same unsandboxed-extensibility pattern M18
  already flagged for "Execute C#" report steps, here as a second, independent WCF surface. Combined with
  defaulting to Clockwork's own database (not even requiring an external-system foothold), this is a
  significant exposure if the operation is reachable by any authenticated session.
- **`MergeDuplicateCoursesManager` is the most thoroughly unreached non-trivial feature found in this module**:
  not merely a UI gap (the usual "built but bypassed" pattern elsewhere in the project) but a complete absence
  of any WCF contract, service manager, client-manager mode, or job — despite a fully worked-out detection
  algorithm, a 24-table merge action list, and 9 supporting "related info" entity types for a richer preview
  that itself is never populated. If duplicate courses are a real, recurring data-quality problem (plausible,
  given the "built but never wired up" nature of this tool suggests someone *did* encounter the problem once),
  there is currently no supported way to run this fix except by hand-authoring a call into the server's own
  assemblies.
- **Migration's own stated scope was never fully delivered**: `MigrateCourses` and `MigrateTestsAndExams` are
  unconditional `NotImplementedException`s behind full public signatures and dedicated entity types, and the
  entire `IDataMigration` contract — including the parts that *are* implemented — has no confirmed caller
  anywhere in this decompile, unlike every other contract in the project (no WinForms/REST/local client-manager
  layer was even built for it). A rebuild should not assume this tool was ever exercised end-to-end as shipped.
- **Two duplicate-course-registration cleanup operations that look like a matched pair use different,
  undocumented tie-break rules** (latest-letter-issued-date for students vs. first-row-returned for service
  providers) and both discard their own result type (`return null`), which would make any future caller unable
  to learn what was actually changed without re-querying the database.
- **`RemoveLookupCourse`'s implementation (disable all triggers, shift dates 20 years, re-enable triggers)
  is a surprising way to implement "remove"** — it depends on every other part of the system treating a
  20-years-expired course as effectively invisible, and disabling *all* triggers on `lucourses` for the
  duration (even briefly, inside a transaction) bypasses whatever change-tracking or derived-data logic those
  triggers exist to enforce.
- **A minor naming/typo observation**: `DataMigrationManager.MigrateAppointments`'s duplicate-avoidance
  parameter is spelled `AvoidDuplicatAppointmentsEnabled` (missing the "e" in "Duplicate") — purely cosmetic
  since it's an internal parameter name never exposed through the WCF contract (which spells
  `AllowDuplicateAppointmentsToBeCreated` correctly), but worth normalizing in a rebuild for readability.
- **(Phase 4) `sp_DataSync_LoadCustomCourses`'s live body has drifted entirely away from its name and
  caller's expectations** — it returns a paginated `people` listing, not course-staging data, despite backing
  a "bootstrap the course catalog from staged data" feature (CW-M19-018). Confirmed by reading the live
  procedure body, not inferred; a rebuild should not assume this specific SQL object's current behaviour
  matches its apparent purpose.
- **(Phase 4) The intake-to-real-account field-copy procs compute "most recent value" but then update by
  `(personid, controlid)` with no `dataid` filter** — a latent risk of silently overwriting more history than
  intended if a control ever accumulates more than one row per person, in a path confirmed to run for every
  finalized intake registration (2,657 live `people_intake` rows).
