# M18: Reports engine and extensibility

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/Reports/**` (all entities, the
~156-member `eFunctionType` enum, and the `ReportFunctionExecutions/` parameter sub-entities/enums read in
full), `Common.Public/.../Entities/MonitoringLists/MonitorList.cs`, `Common.Public/.../Entities/SummaryManagement/*`,
`Common.Public/.../Entities/Adapters/MonitoringListAdapter.cs`, `Common.ICore/ICore/Reports/*`,
`Common.ICore/ICore/DynamicForms/IDynamicDataForReportsManager.cs`, `Common.Core/TechnoPro/Common/Core/Reports/ReportManager.cs`
+ `ReportFunctionExecutions/` (all ~85 `IReportFunctionExecute` strategy classes enumerated by name;
`ExecuteCSharp.cs`, `ExecuteCSharpCode.cs`, `LegacyOperation.cs`, `BatchDataSync.cs`,
`BatchEmailWithMailMerge3.cs` read in full as representative samples), `Common.Core/TechnoPro/Common/Core/DynamicCompile/DynamicCompileManager.cs`,
`Common.DynamicCompiler/*` (`CustomCompiler.cs`, `CustomCompilerEnvironment.cs`, `eCustomCompilerType.cs`,
`CompilerArgs/Reports/ReportParameters.cs` read in full), `Common.DAO/DAO/Reports/IReportDAO.cs`,
`Common.DAO.Entity/Reports/eExternalQueryDatabaseType.cs`, `Common.DAO.Reports.Impl/{ReportDAO.cs, CompilerUtility.cs,
QueryStorageReports.cs}` (grepped in full for SQL text/table/stored-procedure evidence), `Common.DAO.Reports.Impl/Legacy/*`
(case-counted and entity-enumerated), `Common.Reports.Core/**`, `Common.Reports.ICore/**`, `Common.Reports.Mappers/**`,
`Common.Reports.Public/**` (all read in full — small), `Common.Core.Mappers/MonitoringLists/MonitorListMapper.cs`,
`ClockWorkServer.Contracts/.../IReport.cs`, `IDynamicDataForReports.cs`, `DTO/MonitoringLists/MonitorListDTO.cs`,
`DTO/SummaryManagement/SummaryManagementInstanceDTO.cs`, `ClockWorkServer.Common.Services.Impl/ReportServiceManager.cs`,
`Common.Core.Jobs/ExecutingJobs/ClockWorkServerRunReportJob.cs`, `Common.ClientManager.Notifications/StudentOrDataChangedNotifications/*`,
`ClockWorkAPI/SummaryManagement/SummaryManagementView.cs`, `ClockWorkWeb/TechnoPro/ClockWorkWeb/admin/settings/admin_settings_report.cs`,
`ReportFunctions/**` (all 92 files enumerated; `Compiler.cs`, `CompilerReports.cs`, `TechnoProReports.cs`,
`VariablesInput.cs`, `FunctionCode.cs`, `ReportFunctionCore.cs`, `DB.cs` inspected for structure/imports; the
20,380-line `ReportFunction.cs` monolith confirmed to exist and mirror `eFunctionType` member-for-member via
its sibling `FunctionCode.cs`, but not read line-by-line), `Common.Public/.../UserSettingsPermissions/OldUserSettings/{eSettingCode.cs,
eOldUserSettingInputType.cs}` (grepped for every Reports/MonitorLists/SummaryManagement-related setting).
Cross-referenced, not re-derived: M19 (DataSync mechanism proper — only the Reports-side trigger point is
documented here), M20 (Jobs engine — only the `ClockWorkServerRunReportJob` hook is documented here), M17
(mail-merge/email engine — only the report step that calls it is documented here), M14 (`SchoolBookSearchProvider`,
already fully documented there as a Reports-engine consumer), M02 (`OldUserSetting`/`eSettingCode` mechanism),
M03 ("Lookup student" button), M09 (explicitly deferred the MonitoringLists/SummaryManagement module-assignment
decision to this module).
Coverage: 2 of 2 service contracts mapped — `IReport` (35 of 35 operations, corrected 2026-12-09 from 26) and `IDynamicDataForReports` (7 of
7 operations) — plus `MonitoringLists` and `SummaryManagement`, which have **zero** service-contract operations
(see Business rules/resolution below).

## Purpose

Clockwork ships a complete, general-purpose, user-buildable reporting engine: a report is an ordered pipeline
of typed "function" steps (SQL query, dynamic C# script, data transform, data-sync, batch email, etc.) that
each take the previous step's result table and produce a new one, ending in a result grid the caller can view,
export, email, or feed into another system. Beyond ad hoc reporting, this module is Clockwork's **generic
extensibility mechanism**: several other modules (M03, M08, M13, M14, M19) let staff point a setting at a
report ID so that a canned, staff-authored report becomes a data source or action inside that module's own
screens, without any code change. `[CODE]`

## Actors and roles

- **Staff (report author)** — builds/edits reports and their step pipelines, in the (largely missing-from-
  this-decompile) WinForms report-builder UI; no server-side permission check gates this role (see Business
  rules #1). `[CODE]`/`[NEEDS-HUMAN]`
- **Staff (report runner)** — picks a report from a list/tree and runs it, either from the WinForms client
  (`ReportFunctions`) or from a single web admin page (`admin/settings/admin_settings_report.aspx`). `[CODE]`
- **TechnoPro (vendor)** — ships its own built-in reports, signed and distributed as encrypted XML blobs
  (`IsBuiltByTproReport`), with a verify/revert mechanism if a client's copy is found to have drifted. `[CODE]`
- **Other modules, as callers** — M03 (intake "lookup student"), M08 (exam-booking action panel), M13
  (service-provider management page), M14 (alt-format book search, alt-format/inventory report-id allow-lists),
  M19 (student/course import-preview reports) each run a staff-configured report ID in-process via
  `ReportManager.ExecuteReport2`, using the engine as a generic "run this canned query/action" extensibility
  point. `[CODE]`
- **System/job** — `ClockWorkServerRunReportJob`, a generic Hangfire-backed job type (M20) that runs one
  report on a schedule with no interactive caller. `[CODE]`
- **Dynamic C# script author (staff)** — writes arbitrary C# inside a report step; the module provides no
  real sandbox (see Business rules #4-#7). `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M18-001 | Report authoring (CRUD) | Staff | Create/update/delete a `Report`: title, description, ordered `ReportFunction` steps, declared `ReportParameter`s, group membership, order number. | `IReportManager.CreateReport/UpdateReport/DeleteReport`; `ReportDAO.CreateClientReport/UpdateClientReport/DeleteClientReport` | [CODE] |
| CW-M18-002 | Report grouping and tree organization | Staff | Reports live in a hierarchy of named `ReportGroup`s (with a TechnoPro/client split); staff can create/delete groups and move/reorder reports and groups within and across groups, including an "alphabetize this group" bulk action. | `ReportManager.{CreateReportGroup,DeleteClientReportGroup,MoveReport,MoveGroup,ChangeReportOrderInSameReportGroup,ChangeReportGroupOrderInSameReportGroup,SortReportGroupMembersAlphabetically}`; `LoadReportForest`/`LoadReportGroupForest` build a `Forest<ReportOrGroup>`/`Forest<ReportGroup>` for tree display | [CODE] |
| CW-M18-003 | Step-type library (`eFunctionType`) | Staff | ~156 distinct step types a report's pipeline can be built from, each self-describing via a `[ReportFunctionType]` attribute (title, parameter-syntax help text, which WinForms parameter-editor control edits it, and whether it can run client-side). See Statuses for the category breakdown. | `eFunctionType`, `ReportFunctionTypeAttribute` | [CODE] |
| CW-M18-004 | Report execution engine with client/server step splitting | Staff, system, other modules | `ReportManager.ExecuteReport2` resolves which steps to run (respecting skip-lists/single-step re-run), groups consecutive steps that share the same `ExecuteThisFunctionOnClientIfPossible` flag into one `ExecuteReportPlanItem`, and runs each step via reflection: `Type.GetType("...ReportFunctionExecutions." + attribute.ExecutionClass)` + `Activator.CreateInstance`. The WCF layer (`ReportServiceManager.ExecuteReport`) re-derives/continues this plan across repeated calls so a WinForms client can ping-pong steps between its own process and the server. | `ReportManager.{RunFunction,ExecuteReport2,FigureOutExecutionPlan,GetReportFunctionsToRun}`; `ReportServiceManager.{ExecuteReport,CreateExecutionPlan}` | [CODE] |
| CW-M18-005 | SQL-based steps | Staff | `Sql_Query`/`SqlQueryExtended` run arbitrary parameterized SQL against the ClockWork DB; `Sql_Query_from_External_Table` runs arbitrary SQL against **any** externally-configured DB (connection string + `eExternalQueryDatabaseType`); `Execute_Basic_Oracle_Query` runs against an Oracle data source; `LoadPerStudentData`/`LoadPerAppointmentData`/`LoadPerDateData`/`LoadAccommodationData` are canned SQL loaders for Dynamic-Forms-backed per-student/appointment/date/accommodation data. | `ReportDAO.RunReportSql(External)`; execution classes `SqlQuery`, `SqlQueryExtended`, `SqlQueryFromExternalTable`, `OracleQuery`, `LoadPerStudentData` etc. | [CODE] |
| CW-M18-006 | "Execute C#" dynamic-script steps (modern and legacy) | Staff | A step's parameter text is a C# source file, compiled at run time (CodeDom/`CSharpCodeProvider`, confirmed non-Roslyn) into a class whose entry point the engine invokes by reflection. Two independently-implemented variants exist side by side (modern `Execute_CSharp`, legacy `Execute_Script`/`Execute_Script_2`) — see Business rules for exactly what each can access. | `ExecuteCSharpCode`→`CompilerUtility.ExecuteReport`→`CustomCompiler<ReportParameters,ReportReturnValue>`; `ExecuteCSharp`→`DynamicCompileManager.RunCustomReportCode`; plan's known fact `ClockWorkDynamicCSharp.CSharp.CustomEntry(ReportParameters)` confirmed in `CustomCompiler<P,R>.ExecuteCode` | [CODE] |
| CW-M18-007 | Legacy table-transformation step library | Staff | ~85 of the ~156 step types (rename/reorder/merge/split/dedupe/filter columns, string search-replace, date math, breakdown counts, etc.) share one `ExecutionClass="LegacyOperation"` and dispatch internally, by `eFunctionType` value, through one 85-case switch. A handful of superficially "Legacy:"-titled steps (e.g. `Sort`, `Rename_Columns`, `Add_New_Columns`, `Create_New_Boolean_Columns...`) in fact have their own modern per-type execution class instead of going through this switch. | `LegacyOperation`→`ReportDAO.ExecuteLegacyFunction`→`Common.DAO.Reports.Impl/Legacy/ReportFunctionsLegacy.cs` (85 `case eFunctionType.*` confirmed by count) | [CODE] |
| CW-M18-008 | Data-sync steps embedded in reports | Staff, system | A family of step types (`Data_Sync_Update_All_Students`, `DataSync_MoveDataIntoClockWork`, `DataSync_LoadDataFromClockWork`, `DataSync_FixTimetable`, `DataSync_FixAddressesForNotetaking`, `DataSync_ExecuteRestWebService`, `Import_User_Data`, `Write_Data_CUSTOM_DATA`/`_CUSTOM_COURSES`, `Data_Sync_Courses_2`, `Data_Sync_Lookup_Courses`, etc.) let a report pipeline itself perform or feed the university data-sync process. Confirmed trigger point: the `Data_Sync_Update_All_Students` step's execution class hands the current step's `DataTable` straight to `Common.Core.DataSync.DataSyncManager.RunBatchDataSync` — i.e. a report **is** how the native batch sync starts. The DataSync mechanism itself (`DataSyncManager`, `CUSTOM_DATA`/`CUSTOM_COURSES`, flat-file/OLEDB plumbing) is M19's subject, not re-derived here. | `BatchDataSync.ExecuteReportFunction` → `IDataSyncManager.RunBatchDataSync`; sibling `ReportFunctionExecutions/DataSync_*.cs` classes; parameter/enum types `DataSyncFixTimetableParameters`, `DataSyncMoveDataIntoClockWorkParameters`, `DataSyncLoadDataFromClockWorkParameters`, `eDataSyncFixTimetableTimeType`, `eDataSyncLoadDataFromClockWorkParametersType`, `eLoadAppointmentsType` all live in the Reports entity domain | [CODE] |
| CW-M18-009 | Batch email / mail-merge step | Staff | `Batch_Email_with_Mail_Merge_3` sends one mail-merged email per row of the current result table, logging a point-of-contact entry per send; a separate, older `Batch_Email_with_Mail_Merge` (hidden, `LegacyOperation`-coded) does the same via the legacy engine. Delegates entirely to M17's mail-merge/email engine and to the Appointments/PointOfContact manager (M05/M09) — not re-derived here. | `BatchEmailWithMailMerge3` (imports `Common.Core.MailMerging`, `Common.Core.Emailing`, `Common.Core.Templates`, `Common.Core.AppointmentsPointOfContact`) | [CODE] |
| CW-M18-010 | Column-level encrypt/decrypt steps | Staff | `Encrypt_Data`/`Decrypt_Data` (and several `LegacyOperation`-coded variants for dynamic data/appointment memos) encrypt or decrypt named columns of the current table in place, using the same production `IEncryption` the rest of the app uses. | `ReportDAO.EncryptData/DecryptData`; `eFunctionType.Encrypt_Data/Decrypt_Data/Decrypt_Dynamic_Data/Decrypt_and_fix_dynamic_data/Decrypt_and_Fix_Appointment_Memos` | [CODE] |
| CW-M18-011 | Dynamic-Forms cross-reference steps and standalone service | Staff, WinForms client | Given a table with `personid`/`appointmentid` columns and a list of Dynamic-Forms control IDs, merges each control's per-student/per-appointment/per-date/accommodation value in as a new column. Exposed both as report steps (`Cross_Reference_With_Per_Student_Data`, `CrossReferenceAccommodationData`, `CrossReference_With_Accommodations`, `ExpandListViewOrFileList`) and as a standalone WCF service (`IDynamicDataForReports`) the WinForms client can call directly (e.g. for a step running client-side) without a full report execution. | `IDynamicDataForReportsManager.{CrossReferenceDataIntoSingleTable,CrossReferencePerStudentData,CrossReferencePerAppointmentData,CrossReferencePerDateData,CrossReferenceAccommodationDataTemplateOnly,CrossReferenceAccommodationDataTemplateOrCourseSpecific,LoadStudentReportInfo(Async)}` | [CODE] |
| CW-M18-012 | TechnoPro-authored/signed report distribution and tamper check | TechnoPro, staff | A report can be marked `IsBuiltByTpro`, storing a PGP-signed-and-encrypted XML copy of its "as shipped" definition (`BuiltByTproSignedAndEncryptedReportXml`, verified via the same hard-coded-keypair `FileSignDAO` found in Phase 1). Staff can validate whether their copy still matches what TechnoPro shipped, or revert local edits back to it; vendor-owned groups/reports are protected from manual reordering. | `ReportManager.{ValidateClientReportBuiltByTproIsNotTamperedWithIsNotTamperedWith,RevertClientReportBuiltByTproToLastTproChange,UpdateClientReportBuiltByTpro,CreateClientReportBuiltByTpro}`; `Report.IsBuiltByTpro`/`IsTechnoProReport`; `ReportGroup.IsTechnoProGroup` guarded in `ChangeReportOrderInSameReportGroup`/`ChangeReportGroupOrderInSameReportGroup` | [CODE] |
| CW-M18-013 | Report import/export as XML | Staff | A report (or a whole selected set) can be exported to a self-contained XML document and re-imported — either as a personal copy for the importing user ("Copy of ...", new unique ID on collision) or as part of a system update (skips reports whose unique ID already exists). | `ReportManager.{ExportReportToXmlForUser,ExportReportToXmlForUpdatingSystem,ExportReportsToXmlForUser,ImportReportFromXmlForUser,ImportReportsFromXmlForUpdatingSystem}`; `ReportCollectionForExport`/`ReportForExport` | [CODE] |
| CW-M18-014 | Report cloning | Staff | Duplicates one or more reports in place (new report row(s), `IsBuiltByTpro` cleared, title prefixed "Clone of ..."). | `ReportManager.{CreateReportClone,CloneReport,CloneReports}` | [CODE] |
| CW-M18-015 | Formatted-report output templates | Staff | A report can carry zero or more `FormattedReport` binary templates (e.g. an Excel/Word layout the raw result table gets poured into), each with a checksum and order number. | `FormattedReport` entity; `IReportDAO.{CreateClientFormattedReport,UpdateClientFormattedReport,DeleteClientFormattedReport}` | [CODE] |
| CW-M18-016 | Report execution history | Staff, system | Every execution is recorded with who ran it, when, and from which location (`eReportExecutedFromLocation`); a report also tracks its own last-executed date/user directly on the `Report` row. Staff can also attach a free-text (rich-text) "TechnoPro note" to a report, independent of execution history. | `IReportDAO.RecordReportExecution`; `Report.{DateLastExecuted,WhoLastExecuted}`; `ReportManager.{LoadReportTechnoProNote,SaveReportTechnoProNote}` | [CODE] |
| CW-M18-017 | Scheduled report execution | System (job) | `ClockWorkServerRunReportJob` is a generic Hangfire job type (M20) whose only configuration is a report ID and an optional set of name/value report parameters (parsed from an XML parameter blob); on each run it builds a fresh `ReportManager` and calls `ExecuteReport2`, running unattended as `WhoAmI=0`. Scheduling, retry and failure handling belong to M20 and are not re-derived here. | `ClockWorkServerRunReportJob.{Init,Run,ParseParameters}` (`[ClockWorkServerJobExecuting("Run a report", ...)]`) | [CODE] |
| CW-M18-018 | Web-based ad hoc report runner | Staff/admin | The only confirmed web UI for running a report: a single WebForms page gates access by having the user re-type a username+password that's checked (decrypted in C#) against group id 10 members, then lets them type a report ID and a backtick-delimited parameter string, executes it through the WCF client-manager layer, and renders the primary result table in a Telerik `RadGrid`. | `admin_settings_report.{btn_runReport_Click,RadGrid1_NeedDataSource}` → `ReportClientManager.ExecuteReport(rid, eReportExecutedFromLocation.Web, parameters)` | [CODE] |
| CW-M18-019 | WinForms report-builder/runner tool (`ReportFunctions`) | Staff | The confirmed staff desktop reporting tool: dialogs for batch-email options (`BatchEmailDialog`/`BatchEmailOptions`), free-form parameter input (`InputList`, `VariablesInput`, `StringEdit`), and mailing-label generation (`MialingLabels`). Structurally it is a hybrid: it still contains a complete, original, pre-WCF standalone engine (`FunctionCode` — a byte-for-byte mirror of `eFunctionType` without attributes; a 20,380-line `ReportFunction.cs` monolith; `DB.cs`/`ReportFunctionCore.cs` talking to `UnivOleDb` directly) alongside newer glue code (`TechnoProReports.cs`) that imports a `Common.UI.ClientManager.WinForms.Core(.Impl).Reports` client-manager layer to talk to the *modern* engine described above. That WinForms client-manager assembly pair is referenced but **not present** in this decompile — the same "missing desktop client" gap Phase 1 flagged, here specific to Reports. Which of the two engines actually runs when a staff member clicks "run" could not be fully traced without it. | `ReportFunctions/{BatchEmailDialog,BatchEmailOptions,InputList,VariablesInput,StringEdit,MialingLabels}.cs` (`: Form`); `TechnoProReports.cs` imports; `FunctionCode.cs`/`ReportFunction.cs` size and enum-parity check | [CODE]/[NEEDS-HUMAN] |
| CW-M18-020 | Reports engine as generic cross-module extensibility point | Staff (configures), other modules (consume) | At least six other modules let staff point a setting at a report ID so that a staff-authored report becomes a data source or action embedded in that module's own screen, with no code change: M14's `SchoolBookSearchProvider` (already documented there) and its Alt-Format/Inventory "available reports" allow-lists, M08's exam-booking action-panel reports, M13's "Manage Service Providers" report list, M03's "Lookup student" button, and M19's import/preview-student report hooks. | Settings `SETTING_AlternateFormat_SchoolBookSearchProviderReportId`, `SETTING_AlternateFormat_User_Report_Ids`, `SETTING_Inventory_User_Report_Ids`, `SETTING_ExamBookingReportIds`, `SETTING_ServiceProviderReportNumbers`, `SETTING_reportId_lookupStudentByFirstOrLastName`, `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase`, `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase`, `SETTING_DataSync_BatchImportReportId`, `SETTING_DataSync_MoveDataIntoClockWorkReportid` | [CODE] |
| CW-M18-021 | `MonitoringLists` — **resolved: orphaned/unimplemented** | None (dead) | A `MonitorList` (`UniqueName`/`Title`/`ReportId`/`SubReportId`/`IsVisible`/`IsActive`) is a named "watch this report's matching records" dashboard-widget config, serialized to/from XML (`MonitoringListAdapter`) and intended to be stored in the per-user setting `SETTING_MonitorLists` ("Monitoring Lists (Summary Management)"). A full entity→DTO mapper exists (`MonitorListMapper`), but **no manager, no DAO, no WCF service contract, and no caller of the XML adapter or the setting exist anywhere in this decompile.** See Business rules #8. | `MonitorList`, `MonitorListDTO`, `MonitorListMapper`, `MonitoringListAdapter.{GetMonitorListsFromXml,GetXmlFromMonitorLists}`, `eSettingCode.SETTING_MonitorLists`; repo-wide search found no other reference to any of these | [CODE] |
| CW-M18-022 | `SummaryManagement` — **resolved: orphaned/unimplemented, two unconnected generations** | None (dead) | **Generation 1 (pre-WCF, WinForms):** `ClockWorkAPI.SummaryManagement.SummaryManagementView` renders a named "summary" grid tied to a `reportId`, backed by either a real report's `DataView` or one of four hard-coded canned demo tables (club/event/credit/notetaking sample data — not Clockwork accommodations data, apparently generic TechnoPro demo content). Driven by the per-user setting `SETTING_GroupedViews` (input type `SummaryManagementViews`, edited by a WinForms control, `CtrlSummaryManagementViewsEditor`, in a `Common.UI.Admin.WinForms` assembly **not present** in this decompile). **Generation 2 (WCF-era):** `SummaryManagementInstance`/`SummaryManagementInstanceDTO` add a `ScreenNumsToTriggerUpdateWhenChanged`/`Screens`/`EmailCidOnPerDateFormToUpdateWhenEmailSent`/`SummaryManagementType` shape matching the module's described intent (regenerate + email when watched Dynamic-Forms screens change) — but has **no mapper, manager, DAO, or service contract at all**. The one plausible live hook, `StudentOrDataChangedNotificationManager.NotifySummaryManagementsUpdateRequired` (an in-process WinForms-client event, not a server push), is **never called from anywhere** in this decompile. See Business rules #9. | `SummaryManagementView` (constructor never called anywhere); `SummaryManagementInstance`/`DTO`; `eSummaryManagementType`; `eSettingCode.SETTING_GroupedViews`/`eOldUserSettingInputType.SummaryManagementViews`; `StudentOrDataChangedNotificationManager.OnSummaryManagementsUpdateRequired` (zero external callers) | [CODE] |
| CW-M18-023 | Built-in canned parameter-collection forms | Staff | The `Parameters_Collection` step normally points at a staff-built Dynamic Form, but the engine ships three built-in fallback forms (compressed/serialized directly in attribute data) for the three most common parameter asks: a start/end date range, a plain student number, or an encrypted student number — so a report author doesn't have to build a Dynamic Form just to prompt for a date range. | `eReportBuiltInDynamicForm {None, StartDateAndEndDate, StudentNumber, EncryptedStudentNumber}`, `ReportBuildInDynamicFormAttribute` | [CODE] |

## Phase 4 live-database findings

A full export of the live production schema (`data-model/db-export/`) both confirms several existing findings
with hard usage numbers and surfaces a few DB objects this module's code-only pass did not have visibility
into:

- **`ReportLastExecutions` is confirmed to be a VIEW** (not a base table), consistent with how this file
  already treated it. `[CODE: live schema export]`
- **`SearchInfoExecuteLog` holds 119,337 rows in production** — confirming this is a heavily, continuously
  exercised path, not a rarely-hit one. This sharpens Business rule #1/Pain point 1 (no server-side permission
  check on any report operation, including arbitrary "Execute C#"/SQL steps): the live volume shows reports
  are run constantly, so the absence of any enforced authorization is a standing, actively-exercised exposure
  in practice, not a theoretical one. `[CODE: live schema export]`
- **`SearchInfoArchive` does not exist anywhere in the live database** — no table, view, procedure, or
  function by that name. This module's own DB-objects-referenced table had attributed it to "TechnoPro-built-
  report tamper/versioning support" (CW-M18-012); the live schema shows that mechanism's actual storage is two
  `varbinary` columns directly on `SearchInfo` itself (`BuiltByTpro`, `TproNote`), confirmed present. Either
  `SearchInfoArchive` is a different, now-decommissioned mechanism, or the earlier attribution was an
  inference that turns out not to match production — see Open questions. `[CODE: live schema export]`
- **Two DB objects not previously documented in this module's code-only pass**: `SearchFunctionCodes` (PK
  `FunctionCode`; 11 rows; FK target of `SearchFunctions.FunctionCode`) is a lookup table that only covers 11
  of the ~156 `eFunctionType` enum members the C# side defines — either this FK is not actually enforced
  against every function code in practice (1,058 live `SearchFunctions` rows almost certainly span far more
  than 11 distinct step types) or something about how function codes are validated was missed in the code-only
  pass; flagged `[NEEDS-HUMAN]`. `SearchChartInfo` (18 columns — chart title/axis titles/bar colours/font
  angle/size; FK target of `SearchInfo.searchChartInfoID`, which defaults to `1`) is a whole undocumented
  per-report **charting/graph display** feature with no corresponding entity found anywhere in
  `Common.Public.Entities.Reports` (the modern `ReportOptions` entity has formatting/sorting/grouping fields
  but nothing chart-related) — and it has exactly **1 row** in production, meaning every report that has a
  chart config at all shares the same single default row rather than each report having its own customized
  chart. This looks like surviving legacy-WinForms-era charting infrastructure (plausibly part of the missing
  `Common.UI.WinForms.Reports` assembly, Open question 1) that the modern engine kept an FK column for but
  never built a corresponding feature/UI around. `[CODE: live schema export]`
- **The `FormattedReport` output-template feature (CW-M18-015) has zero rows in production**: both
  `ReportFiles` and `ReportFileReportIdMatching` show 0 rows — the feature is fully built (DAO CRUD exists)
  but, at least in this snapshot, no institution has ever actually attached a bound Excel/Word output template
  to a report. `[CODE: live schema export]`
- **Core counts**: `SearchInfo` (reports) 243 rows, `SearchGroupInfo` (report groups) 26 rows, `SearchFunctions`
  (pipeline steps) 1,058 rows (~4.4 steps/report on average) — confirms the reporting engine is a real,
  actively-populated feature at this institution, consistent with Business rules #1-#2's concern being about a
  live, used system rather than a dormant one. `SearchInfo.DateLastModified`'s most recent value is within the
  last week of this export, confirming reports are still being actively edited, not just run. `[CODE: live
  schema export]`

## Business rules

1. **No server-side permission check gates any report operation.** `ReportServiceManager` (the WCF
   implementation of `IReport`) performs zero permission/role checks anywhere in `ExecuteReport`,
   `CreateReport`, `UpdateReport`, `DeleteReport`, or any other of its 35 operations (corrected 2026-12-09 from
   26 — independently triple-counted) — the only access
   restrictions found anywhere are (a) the client-side settings `SETTING_Reports_CreateOrEditReports`
   (true/false, default true) and `SETTING_AvailableReports`/`SETTING_Reports_AvailableReportGroups` (which
   report IDs/groups a user's menu shows), and (b) the one-off re-authentication gate on the single web runner
   page (rule #10). Any authenticated caller that knows or guesses a report ID can execute, edit, or delete it
   over the service, regardless of those settings. `[CODE]` (`ReportServiceManager.cs`, full method-by-method
   grep for permission/role checks — zero hits)
2. **The three "Reports" authorization settings are declared but never read anywhere in this decompile.**
   `SETTING_Reports_CreateOrEditReports`, `SETTING_AvailableReports`, and `SETTING_Reports_AvailableReportGroups`
   each appear exactly once in the codebase — their own `eSettingCode` declaration — with zero read sites
   found in `ClockWorkWeb`, `Common.Core`, `Common.Web.Security`, or anywhere else. Enforcement, if any, can
   only happen inside the missing WinForms report-builder/menu UI (see CW-M18-019). `[CODE]`/`[NEEDS-HUMAN]`
3. **Reports are executed in a client/server "ping-pong" plan, not a single call.** `ExecuteReport2`/
   `FigureOutExecutionPlan` groups consecutive steps sharing the same `ExecuteThisFunctionOnClientIfPossible`
   flag into one plan item; each WCF call to `ExecuteReport` executes exactly the steps matching the caller's
   own tier (`Request.RunningOnServer`) and stops at the first step belonging to the other tier, returning
   the partial plan so the caller (typically the WinForms client) can run its own steps locally and call back
   for the rest. `[CODE]` (`ReportManager.FigureOutExecutionPlan`; `ReportServiceManager.ExecuteReport`)
4. **Neither "Execute C#" variant enforces a security sandbox.** The legacy variant
   (`DynamicCompileManager.CompileCodeToAssembly`) explicitly references `Databases.dll` (the central ADO.NET
   DB chokepoint), `UnivOleDb.dll` (arbitrary external OLEDB connections), `EncryptionClassLibrary.dll`,
   `System.DirectoryServices(.Protocols).dll` (LDAP/AD), `System.Windows.Forms.dll`, and `ClockWorkAPI.dll`
   as default compiler references, on top of whichever extra assemblies the script itself lists via
   `import `/`imports ` lines — which are added to the compiler's reference list with **no allow-list check
   at all**. The modern variant's default reference list (`eCustomCompilerType.Reports`) is narrower
   (`EncryptionClassLibrary.dll` plus the `Common.Reports.*` assemblies — not `Databases.dll`/`UnivOleDb.dll`
   by default) but is extended by the exact same unchecked script-supplied-imports mechanism, so a script
   author only has to add one `imports Databases;` line to reach the same unrestricted DB access. Both
   variants run `CSharpCodeProvider.CompileAssemblyFromSource` with `GenerateInMemory=true` and load the
   result straight into the calling process — no separate AppDomain, no code-access-security policy, no
   restricted execution context. `[CODE]` (`DynamicCompileManager.CompileCodeToAssembly`;
   `CustomCompiler<P,R>.CompileCodeToAssembly`; `eCustomCompilerType.cs`'s `Reports` attribute)
5. **The "RO" (Report Object) layer that Phase 1 flagged as "the sandboxed API surface exposed into report
   execution" is not actually part of the report-execution path.** A repo-wide search for every constructor
   call to `DatabaseReportManager`, `EncryptionReportManager`, and `WebSettingReportManager` found exactly one
   caller of the first two (`WebSettingReportManager` itself, to decrypt a stored setting value) and **zero**
   callers from `ReportManager`, `ReportDAO`, `ExecuteCSharp`, `ExecuteCSharpCode`, `CustomCompiler`, or
   `DynamicCompileManager`. The only way a script ever reaches this layer is indirectly: the modern
   "Execute C#" wrapper-class template (`eCustomCompilerType.Reports`'s `PropertiesCode`) injects a helper
   method, `GetCustomSettingValue(eWebCustomSetting)`, that a script *may* call, which internally constructs a
   `WebSettingReportManager` to run one hard-coded query (`SELECT ... FROM websettings2 WHERE settingcode=@settingCode`)
   and decrypt the result. That is the entire reach of the "RO" layer in this decompile: one optional
   convenience helper for one setting lookup, not an enforced execution boundary. `[CODE]` (repo-wide grep for
   `new DatabaseReportManager`/`new EncryptionReportManager`/`new WebSettingReportManager`;
   `CustomCompilerTypeAttribute` on `eCustomCompilerType.Reports`)
6. **Answering the brief's question directly: a custom report script can do essentially anything the hosting
   process (ClockWork server or WinForms client, whichever tier the step is scheduled on) can do** — arbitrary
   parameterized SQL (including `INSERT`/`UPDATE`/`DELETE`/DDL) against the ClockWork database or any
   externally-reachable database, decryption of any column with the production encryption key, LDAP/AD binds,
   and (in the legacy variant) Windows Forms UI and file-system access — not a curated, safe subset. `[CODE]`
   (synthesis of rules #4-#5)
7. **Compiled script assemblies are cached by code hash for one minute** (legacy path, `ICacheStorageManager`
   keyed by `"DynamicCompileCode_" + cCode.GetHashCode()`) or indefinitely per `(code, compilerType)` combination
   (modern path, `CustomCompiler<P,R>`'s static `ThreadSafeDictionary`) — confirming and refining Phase 1's
   "cached by hash" note: the two "Execute C#" variants use two different cache lifetimes/keys, not one shared
   cache. `[CODE]`
8. **`MonitoringLists` module-fit resolution:** the mechanism (an XML-serialized, per-user list of
   `ReportId`/`SubReportId` "watches," surfaced through exactly one setting) is conceptually meaningless
   without the Reports engine — a `MonitorList` has no identity or behaviour apart from the `Report` it points
   at — so M18 is the correct home, confirming Phase 1's tentative placement. However, it is **not a working
   feature in this decompile**: there is no manager, DAO, WCF contract, or UI caller for it anywhere, only the
   entity/DTO/mapper/XML-adapter shape and the one setting that was presumably meant to hold the serialized
   list. `[CODE]`
9. **`SummaryManagement` module-fit resolution:** same reasoning — a "summary" is defined entirely in terms of
   a `ReportId` plus a set of Dynamic-Forms screen numbers, so M18 is the correct home — but like
   `MonitoringLists`, it is **not a working feature**: it exists as two unconnected generations of
   scaffolding (a pre-WCF WinForms renderer that is never instantiated, carrying hard-coded non-Clockwork demo
   data for its canned fallback views; and a WCF-era DTO/entity pair with zero mapper, manager, DAO, or
   service contract), plus one notification event that is wired up to fire but that nothing in this decompile
   ever triggers. `[CODE]`
10. **The one web-based report runner enforces its own, separate re-authentication step**, independent of
    the ASP.NET session/login already in effect: it re-collects a username and password, decrypts the stored
    password hash for any `userinfo` row whose person is in `peoplegroups` group id 10 and is active, and
    compares it in code — a fourth, independent permission mechanism alongside the three M02 already found
    (`UserPermissionEnum`, ad hoc `OldUserSetting` reads, the legacy WinForms bitmask cache). `[CODE]`
    (`admin_settings_report.btn_runReport_Click`)
11. **A report step declares, not infers, whether it can run on the client.** `ReportFunction.ExecuteThisFunctionOnClientIfPossible`
    is a stored boolean on each step, independent of whether the step's `eFunctionType` is itself marked
    `OnlyAvailableOnServer` in the type's attribute — i.e. the type metadata documents the *vendor's*
    recommendation, but the actual client/server split used at run time is whatever value is stored on that
    specific step instance. The per-user setting `SETTING_RunDataSyncReportsLocally` ("Run data sync reports
    locally, even if ClockWork server is running") is a blanket override of this for data-sync steps
    specifically. `[CODE]`/`[INFERRED]` (`ReportFunction.ExecuteThisFunctionOnClientIfPossible`;
    `eSettingCode.SETTING_RunDataSyncReportsLocally`)
12. **A report execution plan is capped at 10,000 iterations** of the client/server ping-pong before the
    server throws (`OperationOverflowException`) — a safety limit against a malformed or circular plan never
    converging. `[CODE]` (`ReportServiceManager.ExecuteReport`)

## Data model

| Entity | Key fields | Notes |
|---|---|---|
| `ReportBase`/`Report` | `ReportId`, `Title`, `Description`, `Functions[]`, `ReportParameters[]`, `GroupId`, `OrderNum`, `IsTechnoProReport`, `IsBuiltByTpro`, `BuiltByTproSignedAndEncryptedReportXml`, `ReportUniqueId`, `FormattedReports[]`, `ReportOptions`, `DateCreated/LastModified/LastExecuted` + who, `CreatedByLocation` | The report definition; `ReportBase` is a slimmer, display-oriented sibling shape. `[CODE]` |
| `ReportFunction` | `ReportFunctionId`, `FunctionCode (eFunctionType)`, `Title`, `Description`, `ExampleUsage`, `FunctionParameters[]`, `OrderNum`, `ExecuteThisFunctionOnClientIfPossible` | One pipeline step; `FunctionParameters` typically holds a single free-text blob interpreted per `eFunctionType`'s own syntax. `[CODE]` |
| `ReportGroup` | `GroupId`, `Title`, `Description`, `ParentGroupId`, `IsTechnoProGroup`, `OrderNum` | Tree container for reports; self-referencing hierarchy. `[CODE]` |
| `ReportOrGroup` | `Report`, `Group` | Union wrapper node used to build the mixed report/group `Forest`. `[CODE]` |
| `ReportParameter` | `Name`, `Value` (object) | Loosely-typed name/value pair; used both as a report's declared parameter and as a function step's parsed argument. `[CODE]` |
| `ReportOptions` | `ColumnFormattingRules[]`, `TableSortingRule[]`, `ColumnsToHide[]`, `RowFormattings[]`, `GroupingColumns[]`, `DontShowReportRunResults`, `NoteToUser` | Display/post-processing options for a report's result grid, not a pipeline step. `[CODE]` |
| `ColumnFormattingRule` | `ColumnName`, `FormattingString` | e.g. a `.ToString()`-style display format per column. `[CODE]` |
| `RowFormatting` | `ColumnName`, `ConditionType (eRowFormattingConditionType)`, `ConditionValue`, `BackColourArgB`, `ForeColourArgB`, `ApplyToRow` | Conditional row/cell highlighting rule. `[CODE]` |
| `FormattedReport` | `ReportFileId`, `Title`, `Description`, `FormattedReportTemplate (byte[])`, `FileChecksum`, `OrderNum` | A bound output template (e.g. Excel/Word) for a report's results. `[CODE]` |
| `ReportExecutionContext`/execution-log row | `WhoExecutedPersonId`, `ExecutionTimestamp`, `ExecutionLocation (eReportExecutedFromLocation)`, `ReportId`, `WhoExecuted` | One row per report run, written by `RecordReportExecution`; backed by table `SearchInfoExecuteLog` (see DB objects). `[CODE]` |
| `RunReportResult` | `Report`, `FunctionResults[] (RunFunctionResult)`, `PrimaryData`/`AdditionalData (RunFunctionData)`, `ReportStatus (RunStatus)`, `Started`/`Ended`, `ExecutionPlan`, `CurrentReportParameters[]` | The full in-flight/completed execution state passed between client and server across ping-pong calls. `[CODE]` |
| `RunFunctionData` | `Name`, `Table (DataTable)`, `AddToAdditionalData`, `IsPrimary`, `TableSort` | One named result table produced by a step. `[CODE]` |
| `RunStatus` | `ErrorMessage`, `LastStatusStep (eRunStatusStep)` | Per-step or per-report run status. `[CODE]` |
| `ReportExecutionPlan`/`ExecuteReportPlanItem` | `ExecutionSteps[]`/`NumIterations`; `ReportFunctionIdsToRun[]`, `HasCompleted`, `RunOnClient` | The client/server execution batching described in Business rule #3. `[CODE]` |
| `MonitorList` *(orphaned — CW-M18-021)* | `UniqueName` (key), `ReportId`, `SubReportId`, `IsVisible`, `IsActive`, `Title` | `[CODE]` |
| `SummaryManagementInstance` *(orphaned — CW-M18-022)* | `Title`, `ReportId`, `ButtonImage (byte[])`, `ScreenNumsToTriggerUpdateWhenChanged[]`, `Screens[]`, `EmailCidOnPerDateFormToUpdateWhenEmailSent`, `SummaryManagementType (eSummaryManagementType)` | `[CODE]` |

```mermaid
erDiagram
    ReportGroup ||--o{ ReportGroup : "parent of"
    ReportGroup ||--o{ Report : contains
    Report ||--o{ ReportFunction : "pipeline steps"
    Report ||--o{ ReportParameter : "declares"
    Report ||--o{ FormattedReport : "output templates"
    Report ||--|| ReportOptions : "display options"
    ReportFunction }o--|| eFunctionType : "typed as"
    Report ||--o{ ReportExecutionContext : "execution history"
    Report ||--o{ RunReportResult : "produces (at run time)"
    RunReportResult ||--o{ RunFunctionResult : "per-step result"
    RunReportResult ||--|| ReportExecutionPlan : "client/server plan"
    MonitorList }o--|| Report : "watches (orphaned)"
    SummaryManagementInstance }o--|| Report : "summarizes (orphaned)"
```

### Entity <-> table mapping

| Entity (C#) | Live table/view | Confirmed PK / FK | Row count | Notes |
|---|---|---|---|---|
| `Report`/`ReportBase` | `SearchInfo` | PK `SearchInfoID`; FK `SearchGroupID -> SearchGroupInfo`; FK `searchChartInfoID -> SearchChartInfo` | 243 | `[CODE: live schema export]` — `BuiltByTpro`/`TproNote` columns confirmed (CW-M18-012's tamper/note mechanism lives here, not in `SearchInfoArchive` — see below) |
| `ReportGroup` | `SearchGroupInfo` | PK `SearchGroupInfoID`; self-FK via `parentsearchgroupinfoid` (not a declared FK constraint, read as plain int) | 26 | `[CODE: live schema export]` |
| `ReportFunction` | `SearchFunctions` | PK `SearchFunctionID`; FK `SearchInfoID -> SearchInfo`; FK `FunctionCode -> SearchFunctionCodes` | 1,058 | `[CODE: live schema export]` — the `FunctionCode` FK target table has only 11 rows against ~156 enum members, see finding above |
| `eFunctionType` (enum) | `SearchFunctionCodes` | PK `FunctionCode` | 11 | `[CODE: live schema export]` — **not** naming-convention-only, a real FK exists, but is far short of covering the full enum; `[NEEDS-HUMAN]` whether/how this is reconciled |
| *(undocumented in C#)* | `SearchChartInfo` | PK `SearchChartInfoID` | 1 | `[CODE: live schema export]` — new finding, see above; no corresponding entity found in `Common.Public.Entities.Reports` |
| `FormattedReport` | `ReportFiles` | PK `reportfileid` | 0 | `[CODE: live schema export]` |
| (join: report <-> formatted report) | `ReportFileReportIdMatching` | PK (composite) `reportfileid, reportid` | 0 | `[CODE: live schema export]` |
| Execution-log row | `SearchInfoExecuteLog` | PK `SearchInfoExecuteLogId` | 119,337 | `[CODE: live schema export]` — see heavy-usage finding above |
| "TechnoPro tamper/versioning" (CW-M18-012) | **not** `SearchInfoArchive` — confirmed absent from live schema; actually `SearchInfo.BuiltByTpro`/`TproNote` columns | n/a | n/a | `[CODE: live schema export]` — corrects this module's own DB-objects-referenced table, see finding above |
| `MonitorList` (orphaned) | none found | — | — | `[CODE: live schema export]` — no `monitorlist`-named table/view anywhere live, consistent with "never built past the entity/XML-adapter layer" |
| `SummaryManagementInstance` (orphaned) | none found | — | — | `[CODE: live schema export]` — no `summarymanagement`-named table/view anywhere live, same conclusion |

```mermaid
erDiagram
    SearchGroupInfo ||--o{ SearchGroupInfo : "parent of (plain int, no FK constraint)"
    SearchGroupInfo ||--o{ SearchInfo : "SearchGroupID FK"
    SearchInfo ||--o{ SearchFunctions : "SearchInfoID FK"
    SearchFunctions }o--|| SearchFunctionCodes : "FunctionCode FK - only 11 rows vs ~156 enum members"
    SearchInfo }o--|| SearchChartInfo : "searchChartInfoID FK, defaults to 1 - undocumented in C#"
    SearchInfo ||--o{ ReportFileReportIdMatching : "reportid"
    ReportFileReportIdMatching }o--|| ReportFiles : "reportfileid"
    SearchInfo ||--o{ SearchInfoExecuteLog : "ReportId - 119,337 rows, heavily used"

    SearchInfo {
        int SearchInfoID PK
        varchar Title
        int SearchGroupID FK
        int searchChartInfoID FK "defaults to 1"
        varbinary BuiltByTpro "CW-M18-012 tamper check lives here, not SearchInfoArchive"
        varbinary TproNote
        uniqueidentifier ReportUniqueId
    }
    SearchGroupInfo {
        int SearchGroupInfoID PK
        varchar GroupTitle
        int parentsearchgroupinfoid "convention only, no FK"
    }
    SearchFunctions {
        int SearchFunctionID PK
        int SearchInfoID FK
        int FunctionCode FK
        nvarchar FunctionParameters
        bit RunOnClient
    }
    SearchFunctionCodes {
        int FunctionCode PK "only 11 rows"
        varchar FunctionDescription
    }
    SearchChartInfo {
        int SearchChartInfoID PK "only 1 row - shared default, not per-report"
        varchar ChartTitle
        varchar XTitle
        varchar YTitle
    }
    ReportFiles {
        int reportfileid PK "0 rows"
        image reportfile
    }
    ReportFileReportIdMatching {
        int reportfileid FK "0 rows"
        int reportid FK
    }
    SearchInfoExecuteLog {
        int SearchInfoExecuteLogId PK
        int ReportId FK
        datetime DateExecuted
    }
```

## Statuses and state machines

- **`eRunStatusStep`** (5): `Pending`, `Started`, `CompletedSuccessfully`, `Failed`, `FailedUnableToStart`.
  `[CODE]`
- **`eFunctionType`** — ~156 members (confirmed by attribute count), too large to list individually per the
  plan; categorized by behaviour (categories overlap slightly where a step serves two purposes):
  - SQL-based (ClockWork DB or arbitrary external DB/Oracle): ~12 — `Sql_Query`, `Sql_Query_from_External_Table`,
    `SqlQueryExtended`, `Execute_Basic_Oracle_Query`, `Pull_in_Data_Using_Sql`, `LoadPerStudentData`,
    `LoadPerAppointmentData`, `LoadPerDateData`, `LoadAccommodationData`, `PreDefinedStep_ActiveStudents*` (×3).
  - C#-script-based: 3 — `Execute_CSharp` (modern), `Execute_Script`, `Execute_Script_2` (legacy).
  - No-op: 1 — `NOP`.
  - Data-sync/integration: ~24 — `Data_Sync_Update_All_Students`, `DataSync_MoveDataIntoClockWork`,
    `DataSync_LoadDataFromClockWork`, `DataSync_FixTimetable`, `DataSync_FixAddressesForNotetaking`,
    `DataSync_ExecuteRestWebService`, `DataSync_AddLastDataSync`, `Import_User_Data(_TEST)`,
    `Write_Data_CUSTOM_DATA`/`_CUSTOM_COURSES`, `Data_Sync_Courses_2`, `Data_Sync_Lookup_Courses`,
    `Batch_Data_Sync_Old_Courses`, `DataSync_OldCourses`, `WriteCustomData`, `LoadCustomData`,
    `ImportCustomCourses`, `LoadOnlineIntakeData`, `DataSyncIntakeData`, `Convert_Timetable_to_ClockWork_Timetable`,
    `Import_Students_Courses`, `Data_Sync_Service_Provider_Data`/`_Courses`, `Data_Sync_Cross_Reference_Active_Courses`.
  - Email/mail-merge: 2 — `Batch_Email_with_Mail_Merge`, `Batch_Email_with_Mail_Merge_3`.
  - File import/export: ~14 — `ImportExcel`, `Import_CSV_File(_Directly_to_ClockWork_Table)`,
    `Import_Tab_Delimitered_Directly_to_ClockWork_Table`, `Import_MS_Access_Table`, `Import_from_formatted_text_file`,
    `Export_Data`, `Export_to_csv`, `Export_to_xml`, `Backup_ClockWork_Database`, `Write_Table_to_OleDb_Database`,
    `Delete_file`, `Execute_command_line`, `Consume_Web_Service`.
  - Encrypt/decrypt: 5 — `Encrypt_Data`, `Decrypt_Data`, `Decrypt_Dynamic_Data`, `Decrypt_and_fix_dynamic_data`,
    `Decrypt_and_Fix_Appointment_Memos`.
  - Dynamic-Forms/accommodation cross-reference: ~6 — `Cross_Reference_With_Per_Student_Data`,
    `CrossReferenceAccommodationData`, `CrossReference_With_Accommodations(2)`, `Cross_reference_per_app_data2`.
  - Run-another-report composition: 5 — `Run_Another_Report`, `Execute_and_Merge_in_Another_Report`,
    `Run_Another_Report_and_Concatenate(_UNIQUE)_Results_to_the_Current_Table`,
    `Run_Another_Report_Without_Collecting_Parameters_From_the_User`.
  - Everything else — ~85 legacy table/column-transform operations (rename/reorder/merge/split/dedupe/filter/
    sort/breakdown/string-replace/date-math/etc.), almost all `ExecutionClass="LegacyOperation"`, all but a
    handful marked `OnlyAvailableOnServer=true`. `[CODE]`
- **`eReportSource`** (`[Flags]`, 4): `Unknown=0`, `TechnoPro=1`, `Client=2`, `All=3`. `[CODE]`
- **`eReportExecutedFromLocation`** (6): `Unknown`, `Reports`, `ClockWorkClient`, `Web`, `ReportTp`,
  `ClockWorkAdmin`. `[CODE]`
- **`eExternalQueryDatabaseType`** (6, confirming Phase 1): `Unknown`, `sqlserver`, `oledb`, `factory`, `odbc`,
  `odbc2`. `[CODE]`
- **`eReportCompileLineWarningOrErrorType`** (2): `Error`, `Warning`. `[CODE]`
- **`eRowFormattingConditionType`** (13): `None`, `Equal`, `NotEqual`, `StartsWith`, `EndsWith`, `Contains`,
  `DoesNotContain`, `Greater`, `GreaterOrEqual`, `Less`, `LessOrEqual`, `Between`, `NotBetween`. `[CODE]`
- **`eReportBuiltInDynamicForm`** (4): `None`, `StartDateAndEndDate`, `StudentNumber`, `EncryptedStudentNumber`.
  `[CODE]`
- **`eSummaryManagementType`** (4, orphaned feature — CW-M18-022): `Unknown`, `StudentList`, `AppointmentList`,
  `CasesList`. `[CODE]`
- **`eDataSyncFixTimetableTimeType`** (3): `Unknown`, `StartTimeEndTime`, `StartDateTimeEndDateTime`. `[CODE]`
- **`eDataSyncFixTimetableDayOfWeekType`** (5): `Unknown`, `MTWRFSU`, `MTWTHFSSU`,
  `MondayTuesdayWednesdayThursdayFridaySaturdaySunday`, `MonTueWedThuFriSatSun`, `MoTuWeThFrSaSu` *(6 listed in
  source including `MoTuWeThFrSaSu`)*. `[CODE]`
- **`eDataSyncLoadDataFromClockWorkParametersType`** (3): `SingleTable`, `SingleTableEncryptedLookup`,
  `MultipleTables`. `[CODE]`
- **`eDataSyncMoveDataIntoClockWorkSourceFileType`** (4): `Unknown`, `Csv`, `CharacterDelimited`, `TabDelimited`.
  `[CODE]`
- **`eLoadAppointmentsType`** (3): `Appointments`, `TestsAndExams`, `WorkshopsAndEvents`. `[CODE]`
- **`eOracleQueryType`** (3): `Query`, `StoredProcedure`, `Function`. `[CODE]`
- **`eCustomDataLoadType`** (5): `Unknown`, `Csv`, `TabDelimited`, `Excel`, `CustomDelimited`. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Pending : report queued
    Pending --> Started : first step begins
    Started --> Started : next step (same tier)
    Started --> CompletedSuccessfully : all steps done
    Started --> Failed : a step throws / returns failure
    Pending --> FailedUnableToStart : report/report-id could not be loaded
    CompletedSuccessfully --> [*]
    Failed --> [*]
    FailedUnableToStart --> [*]
```

## Workflows

### Report execution with client/server step splitting

```mermaid
sequenceDiagram
    actor Staff
    participant Client as WinForms client / web page / job
    participant Svc as ReportServiceManager (IReport)
    participant RM as ReportManager
    participant Exec as IReportFunctionExecute (per step type)

    Staff->>Client: pick report + parameters, run
    Client->>Svc: ExecuteReport(reportId, params, RunningOnServer=false)
    Svc->>RM: LoadReport / CreateExecutionPlan
    Svc->>Svc: take steps from plan where RunOnClient == RunningOnServer-tier
    loop until a step belongs to the other tier
        Svc->>RM: ExecuteReport2 -> RunFunction(step)
        RM->>Exec: Activator.CreateInstance(ExecutionClass) ; ExecuteReportFunction()
        Exec-->>RM: RunFunctionResultWithData
    end
    RM-->>Svc: RunReportResult (+ remaining ExecutionPlan)
    Svc->>Svc: RecordReportExecution
    Svc-->>Client: ExecuteReportResp (result so far + plan)
    Client->>Client: if plan has client-side steps left, run them locally
    Client->>Svc: ExecuteReport(..., RunningOnServer=true) [continue]
    Note over Svc,RM: repeats until ExecutionPlan.ExecutionSteps all HasCompleted, capped at 10,000 iterations
```

### "Execute C#" compile-and-run

```mermaid
flowchart TD
    A[Staff writes C# in a report step's parameter text] --> B{Which variant?}
    B -- "Execute_CSharp (modern)" --> C[CompilerUtility.ExecuteReport]
    C --> D["CustomCompiler&lt;ReportParameters,ReportReturnValue&gt;<br/>wraps code in ClockWorkDynamicCSharp.CSharp.CustomEntry(args)"]
    D --> E[CSharpCodeProvider compiles in-memory assembly<br/>default refs: EncryptionClassLibrary, Common.Reports.*<br/>+ any assembly the script itself imports, unchecked]
    B -- "Execute_Script / _2 (legacy)" --> F[DynamicCompileManager.CompileCodeToAssembly]
    F --> G["wraps code in ClockWorkDynamicForms.ClockWorkRowScript.TableAction(...)<br/>default refs: Databases, UnivOleDb, EncryptionClassLibrary,<br/>System.Windows.Forms, System.DirectoryServices*, ClockWorkAPI<br/>+ any assembly the script itself imports, unchecked"]
    E --> H[Activator.CreateInstance + reflection-invoke entry point]
    G --> H
    H --> I[Returned DataTable becomes this step's result]
```

## Notifications and documents

- **Batch mail-merge email** (`Batch_Email_with_Mail_Merge_3`/`_Mail_Merge`): one merged email per result row,
  routed through M17's mail-merge/email engine; recipient and content are entirely report-data-driven, not a
  fixed template. `[CODE]`
- **TechnoPro-built-report "note"**: a free-text/rich-text note a staff member can attach to a report,
  independent of any notification channel — informational only. `[CODE]`
- No notification/email is wired to report scheduling, failure, or completion anywhere in this module —
  `ClockWorkServerRunReportJob`'s result (`ClockWorkServerJobRunningResult`) is handed back to the M20 job
  engine, whose own failure-handling/notification behaviour (if any) is M20's subject. `[CODE]`/`[NEEDS-HUMAN]`
- `SummaryManagementInstanceDTO.EmailCidOnPerDateFormToUpdateWhenEmailSent` implies an intended "summary
  changed because an email was just sent from this per-date form field" notification trigger, but as noted in
  CW-M18-022 this entire feature is unimplemented, so no such notification exists in practice. `[CODE]`

## Permissions and settings

No `eUserPermissionType`/dedicated-permission entries were found for Reports; access control is entirely
through `OldUserSetting`/`eSettingCode` values (per M02's "OldUserSetting is the real settings system"
finding), and — per Business rules #1-#2 — those settings are **not enforced server-side**.

| Key | Purpose | Enforcement found? |
|---|---|---|
| `SETTING_Reports_CreateOrEditReports` | Per-user: may this user create/edit reports at all? (default true) | Not read anywhere in this decompile `[NEEDS-HUMAN]` |
| `SETTING_AvailableReports` | Per-user: list of report IDs that should appear in their "Reports" menu | Not read anywhere in this decompile `[NEEDS-HUMAN]` |
| `SETTING_Reports_AvailableReportGroups` | Per-user: list of report group IDs available to them | Not read anywhere in this decompile `[NEEDS-HUMAN]` |
| `SETTING_RunDataSyncReportsLocally` | Per-user: force data-sync report steps to run on the WinForms client even when the server is reachable | Declared only; no read site found in this decompile, presumably consumed by the missing WinForms report runner `[NEEDS-HUMAN]` |
| `SETTING_MonitorLists` | Per-user: intended XML store for `MonitorList` watches (CW-M18-021) | Never read `[CODE]` |
| `SETTING_GroupedViews` (input type `SummaryManagementViews`) | Per-user: intended store for Generation-1 `SummaryManagementView` definitions (CW-M18-022) | Never read `[CODE]` |
| `SETTING_reportId_lookupStudentByFirstOrLastName` | Report ID backing M03's "Lookup student" button | Consumed by M03 (not re-derived here) `[CODE]` |
| `SETTING_ExamBookingReportIds` | Report IDs shown in M08's exam-booking action panel | Consumed by M08 `[CODE]` |
| `SETTING_ServiceProviderReportNumbers` | Report IDs shown on M13's "Manage Service Providers" page | Consumed by M13 `[CODE]` |
| `SETTING_ActiveStudentReportNumber` | A single canonical "active students" report ID, referenced generically | `[CODE]` |
| `SETTING_AlternateFormat_SchoolBookSearchProviderReportId`, `SETTING_AlternateFormat_User_Report_Ids`, `SETTING_Inventory_User_Report_Ids` | Report IDs embedded in M14's Alt-Format/Inventory screens | Consumed by M14 (already documented there) `[CODE]` |
| `SETTING_DataSync_BatchImportReportId`, `SETTING_DataSync_MoveDataIntoClockWorkReportid`, `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase`, `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase` | Report IDs that drive M19's import/preview/data-sync hooks | Consumed by M19 (not re-derived here) `[CODE]` |
| `SETTING_Reports_MailingLabels_cids`/`_Label1ChkCid`/`_Label2ChkCid`/`_Label1Template`/`_Label2Template` | Dynamic-control/template configuration for the `ReportFunctions` mailing-label tool (CW-M18-019) | `[CODE]` |

## Integrations and jobs

- **M20 (Jobs)**: `ClockWorkServerRunReportJob` is a generic Hangfire job type that runs one report on a
  schedule (report ID + optional parameters, parsed from an XML blob). Not re-derived further here. `[CODE]`
- **M19 (Data sync)**: the `Data_Sync_Update_All_Students`/`DataSync_*` report steps are the trigger point into
  the native batch data-sync mechanism (`Common.Core.DataSync.DataSyncManager.RunBatchDataSync` and siblings);
  several `eFunctionType` parameter sub-types living in this module's entity domain
  (`eDataSyncFixTimetableTimeType`, `eDataSyncLoadDataFromClockWorkParametersType`, `eLoadAppointmentsType`,
  etc.) exist purely to configure those steps. The sync mechanism itself is M19's subject. `[CODE]`
- **M17 (Documents/email)**: `Batch_Email_with_Mail_Merge(_3)` steps call directly into M17's mail-merge and
  email engines. `[CODE]`
- **M14 (Alt-format)**: already documented there — `SchoolBookSearchProvider` is a thin adapter that runs a
  staff-configured report via `IReportManager.ExecuteReport2` and maps the result columns
  (`externalid,isbn,authors,publisher,publisheddate,summary,title,url,thumbnailurl`) into book-search hits.
  Confirms the same "report as generic extensibility" pattern generalizes to at least five more settings
  across M03/M08/M13/M14/M19 (CW-M18-020). `[CODE]`
- **External databases**: `Sql_Query_from_External_Table`/`RunReportSqlExternal` let a report query any
  SQL Server/OLEDB/ODBC-reachable external database by connection string, independent of M19's own
  university-data mechanisms. `[CODE]`
- **Oracle**: `Execute_Basic_Oracle_Query` wraps `Common.OracleDatabase.OracleQuery` (confirmed in Phase 1) for
  Oracle-backed institutional data sources. `[CODE]`

## DB objects referenced

(Also to be appended to `db-objects-referenced.md` centrally — not edited directly by this module per
instructions.)

| Module | DAO method | Object name | Read/Write |
|---|---|---|---|
| M18 | `ReportDAO.LoadClientReportById`/`LoadClientReports`/`CreateClientReport`/`UpdateClientReport`/`DeleteClientReport` | `searchinfo` (the `Report` table — legacy "search" naming; live name `SearchInfo`, PK `SearchInfoID`, **243 rows**) | R/W |
| M18 | `ReportDAO.CreateClientReportGroup`/`LoadClientReportGroupById`/`UpdateGroupOrderNum`/`UpdateGroupParent` | `searchgroupinfo` (the `ReportGroup` table; live name `SearchGroupInfo`, PK `SearchGroupInfoID`, **26 rows**) | R/W |
| M18 | `ReportDAO.CreateClientReportFunction`/`UpdateClientReportFunction`/`DeleteClientReportFunction` | `searchfunctions` (the `ReportFunction` table; live name `SearchFunctions`, PK `SearchFunctionID`, **1,058 rows**) | R/W |
| M18 | *(not previously documented — Phase 4 finding)* | `SearchFunctionCodes` — lookup table FK'd from `SearchFunctions.FunctionCode`, PK `FunctionCode`, **11 rows** (far short of the ~156 `eFunctionType` members; `[NEEDS-HUMAN]`) | R |
| M18 | *(not previously documented — Phase 4 finding)* | `SearchChartInfo` — undocumented per-report chart/graph config, FK'd from `SearchInfo.searchChartInfoID` (default `1`), PK `SearchChartInfoID`, **1 row** | R/W (presumed; no C# caller located) |
| M18 | `ReportDAO.CreateClientFormattedReport`/`UpdateClientFormattedReport`/`DeleteClientFormattedReport` | `reportfiles` (the `FormattedReport` table; live name `ReportFiles`, PK `reportfileid`, **0 rows** — feature built, never used in production) | R/W |
| M18 | (join between reports and formatted-report files) | `ReportFileReportIdMatching`/`reportfilereportidmatching` (composite PK `reportfileid, reportid`, **0 rows**) | R/W |
| M18 | `ReportManager.MarkReportChange` / last-executed tracking | `ReportLastExecutions` — **confirmed a VIEW**, not a base table | R/W |
| M18 | `IReportDAO.RecordReportExecution` | `SearchInfoExecuteLog` (PK `SearchInfoExecuteLogId`, **119,337 rows** — heavily exercised in production, see Phase 4 findings above) | W |
| M18 | *(reattributed — Phase 4 finding)* | `SearchInfoArchive` — **confirmed absent from the live database** (no table/view/proc/function by this name exists); the TechnoPro tamper/versioning data this file previously attributed to it actually lives in `SearchInfo.BuiltByTpro`/`SearchInfo.TproNote` (both confirmed live columns) | — |
| M18 | `ReportDAO` utility SQL (string-splitting helpers used while building dynamic queries) | `splitorderids`, `splitstrings2` | R |
| M18 | `ReportDAO.RunReportSqlExternal` validation helper | `UniqueDatabaseName2` | R |
| M18 | general joins for who-created/who-modified/who-executed | `people` | R |
| M18 | `WebSettingReportManager.GetCustomWebSettingValue` | `websettings2` | R |
| M18 (orphaned) | *(none — never read)* | intended: setting value under `SETTING_MonitorLists` (99748) / `SETTING_GroupedViews`; confirmed no `monitorlist`/`summarymanagement`-named object exists live either | — |

## UI entry points

- `ReportFunctions/{BatchEmailDialog,BatchEmailOptions,InputList,VariablesInput,StringEdit,MialingLabels}.cs`
  — WinForms staff report-builder/runner dialogs (CW-M18-019). Layout = `[NEEDS-HUMAN]`.
- `ReportFunctions/TechnoProReports.cs` — glue class bridging the WinForms tool to the modern engine via a
  missing-from-decompile `Common.UI.ClientManager.WinForms.Core(.Impl).Reports` assembly pair. `[NEEDS-HUMAN]`
  to confirm this assembly's existence/role on a live installation.
- `TechnoPro.ClockWorkWeb.admin.settings.admin_settings_report` (`ClockWorkWeb/admin/settings/admin_settings_report.aspx`)
  — the one confirmed web page that runs a report ad hoc (staff/admin role, gated by the rule #10
  re-authentication check); renders results in a Telerik `RadGrid`. Layout = `[NEEDS-HUMAN]`.
- No other `ClockWorkWeb` page under `admin/`, `staff/`, or any `Areas/` folder references the Reports domain
  — student-facing report execution was not found anywhere (other modules consume reports in-process,
  server-side, never exposing the report-picker itself to students). `[CODE]`

## Open questions `[NEEDS-HUMAN]`

1. Is the WinForms report-builder/parameter-editor assembly (`Common.UI.WinForms.Reports`, referenced by name
   in dozens of `[ReportFunctionType(..., FunctionEditorWinFormsType=...)]` attributes) actually installed and
   used today, or has it been fully superseded by something else? It is not present anywhere in this 255-folder
   decompile — the same "missing desktop client" gap Phase 1 flagged generally, confirmed here specifically for
   Reports.
2. Likewise for `Common.UI.ClientManager.WinForms.Core`/`.Impl.Reports` (imported by `ReportFunctions/TechnoProReports.cs`)
   and `Common.UI.Admin.WinForms` (holds `CtrlSummaryManagementViewsEditor`) — neither exists in this decompile.
   Confirm whether `ReportFunctions` actually runs against the modern engine in production, or whether it still
   runs its own 20,380-line legacy `ReportFunction.cs` engine for some/all operations.
3. Do `SETTING_Reports_CreateOrEditReports`/`SETTING_AvailableReports`/`SETTING_Reports_AvailableReportGroups`
   actually gate anything today? No read site was found anywhere in this decompile; if the WinForms UI above is
   genuinely gone, these settings may currently do nothing, leaving report creation/execution open to any
   authenticated user via direct `IReport` WCF calls.
4. Is `MonitoringLists` (CW-M18-021) a feature UVic has ever configured/used, or has it always been dead? No
   UI, manager, or DAO for it was found at any point in this decompile's history as far as can be told from
   source alone.
5. Is `SummaryManagement` (CW-M18-022) — in either generation — a feature UVic has ever configured/used? The
   Generation-1 WinForms class's hard-coded demo content ("Org Name"/"UTSC attendance" club-management sample
   rows) suggests this may be generic TechnoPro boilerplate never adapted for an accommodations-office
   customer at all, not a removed or broken UVic feature.
6. Confirm the actual security expectations around "Execute C#" report steps (rules #4-#6): is unrestricted
   code execution by any report-author-capable account an accepted risk in the current deployment (e.g.
   because only a small trusted admin group can author reports), or is this a genuine gap the rebuild should
   close with real sandboxing? **Sharpened by Phase 4**: `SearchInfoExecuteLog` shows 119,337 recorded
   executions in production — this is not a rarely-used corner of the system, so whatever the answer, it
   applies to a heavily-trafficked path. `[CODE: live schema export]`
7. Who, operationally, is allowed to author/run reports at UVic today, given no enforced permission was found?
   Is it informally restricted to IT/admin staff, or does every staff account effectively have full report
   authoring and arbitrary-code-execution capability?
8. **New from Phase 4**: `SearchChartInfo` (18 columns of chart/axis/colour/font configuration, FK'd from
   every report via `SearchInfo.searchChartInfoID`) has no corresponding entity anywhere in
   `Common.Public.Entities.Reports`, and only 1 row exists in production (the shared default every report's
   FK currently points at). Was per-report charting ever a real, used feature at this institution (e.g.
   through the missing WinForms report-builder), or is this a vestigial column/table pair nothing has
   exercised beyond its default row? `[CODE: live schema export]`
9. **New from Phase 4**: `SearchFunctions.FunctionCode` has a live FK to `SearchFunctionCodes`, a lookup table
   with only 11 rows — far fewer than the ~156 `eFunctionType` members the C# enum defines, yet 1,058 live
   `SearchFunctions` rows exist. Either most step types in active use happen to fall within those 11 codes,
   the FK is disabled/not trusted (not visible from this export), or `SearchFunctionCodes` is a legacy
   artifact that stopped being maintained once the C#-side enum became the real source of truth. Worth a
   direct query against the live data (which `FunctionCode` values actually appear in `SearchFunctions`, and
   do they all satisfy the FK) if this matters to a rebuild's schema design. `[NEEDS-HUMAN]`
10. **New from Phase 4**: `SearchInfoArchive`, which this file previously assumed backed the TechnoPro tamper/
    versioning mechanism (CW-M18-012), does not exist in the live database at all — that mechanism's real
    storage is two columns directly on `SearchInfo` (`BuiltByTpro`, `TproNote`). Was `SearchInfoArchive` ever
    a real table at an earlier product version (and later consolidated into `SearchInfo`'s own columns), or
    was the original code-only attribution simply a reasonable-sounding guess that this live-schema check now
    corrects? Low-stakes either way, but worth a one-line confirmation if TechnoPro/staff know the history.

## Pain points and improvement ideas

*(Observations from the code only — not recommendations.)*

- **No server-side authorization on any report operation** (rule #1) is a significant exposure if report
  authorship is broader than a trusted admin group: any authenticated WCF caller can read, alter, or delete
  any report, or execute arbitrary C#/SQL server-side, regardless of the client-side menu-filtering settings.
- **"Execute C#" has no real sandbox** (rules #4-#6): both compiler paths accept any `imports`/`import` line
  the script author writes with no validation, and the legacy path's default references alone already include
  the main DB layer, raw OLEDB, encryption, LDAP/AD, and WinForms. A rebuild should treat this as a full-trust
  scripting capability, not a restricted extension point, and decide deliberately whether to keep, restrict,
  or remove it.
- **The "RO" layer (`Common.Reports.Core/ICore/Mappers/Public`) looks like an abandoned sandboxing design**:
  four whole projects exist to expose a narrow DB/Encryption/WebSetting surface, but the only thing that
  actually calls through it is one boilerplate-injected helper for one setting lookup. If the intent was ever
  to run report scripts in a genuinely separate/restricted process using this surface, that was never finished.
- **Two unrelated, disconnected "generations" of `SummaryManagement` exist with zero bridge between them**,
  and one of the two ships non-Clockwork demo data (club/event management sample rows) inside a production
  assembly — a sign this scaffolding was copied from, or shared with, a different TechnoPro product line and
  never finished for Clockwork.
- **`MonitoringLists` is fully-shaped (entity, DTO, mapper, XML (de)serializer, a dedicated setting) but has
  no manager, DAO, service, or caller anywhere** — a clean example of a feature that was scaffolded down to the
  serialization layer and then abandoned before any business logic was written.
- **The single web report-runner page re-implements its own ad hoc authentication** (decrypt-and-compare a
  password in C#, checked against a hard-coded group ID 10) instead of using the application's existing
  session/permission framework — a fourth, parallel permission mechanism (on top of the three M02 already
  found) that must be kept in sync by hand if group IDs or the permission model ever change.
- **Report parameters for the web runner travel in the URL query string** (`report.aspx?rid=...&pp=...`,
  backtick-delimited), which — depending on what a given report's parameters contain — risks exposing
  parameter values in browser history, proxy logs, or referrer headers.
- **`eFunctionType`'s ~85-member legacy "LegacyOperation" tail** is dispatched through one large switch
  (`ReportFunctionsLegacy.cs`) keyed by enum value with free-text, delimiter-encoded parameters (commas,
  backticks, newlines, `<NEWLINE>`/`<ENTER>` literal tokens) rather than structured parameters — error-prone to
  author correctly and effectively undocumented outside each step's one-line help string.
