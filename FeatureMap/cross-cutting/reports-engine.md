# Cross-cutting: Reports engine and generic extensibility

Status: done | Synthesized from (not re-derived): `modules/M18-reports-engine.md` (primary source -- report
structure, the full `eFunctionType` category breakdown, the "Execute C#"/SQL execution mechanics, the
security findings, the `ReportFunctions` engine-duplication question), `modules/M19-data-sync-integration.md`
(confirms the `Data_Sync_Update_All_Students` report step is the real trigger for the native batch sync, and
that all three Phase-1 "SIS connectivity" mechanisms are dead -- real connectivity runs through this engine),
`modules/M20-jobs-scheduling.md` and `cross-cutting/jobs.md` (confirms `ClockWorkServerRunReportJob` is a thin
wrapper around `ReportManager.ExecuteReport2`), `modules/M14-altformat-inventory.md` (the `SchoolBookProvider`
book-search adapter), and `modules/M03-intake-cases-files.md`, `M08-test-exam-booking.md`,
`M13-service-providers.md` (the other settings-driven report consumers M18 catalogued). No new source code was
read for this document; every claim below carries forward its originating module's evidence tag -- consult that
module file for the full method-level trace. `PROGRESS.md`'s "Security findings" section is also carried
forward verbatim where noted.

## Why this document exists

The plan's brief for this file was: "report structure, variables, every `eFunctionType` step type and what it
does, how 'Execute C#' and SQL steps run, scheduling, output formats." M18 already did that investigative work
for its own module. This document exists to (1) pull that story into one standalone reference that doesn't
require reading the full M18 module file, and (2) do the one thing M18 couldn't do by itself: consolidate
*every* place in the rest of the codebase where some other module treats "run a staff-configured report" as a
generic, pluggable data source or action -- a pattern that recurs often enough across modules that a rebuild
needs to treat it as a first-class architectural decision, not an incidental detail of the reporting feature.

**Headline finding, stated up front because it matters more than any structural detail below**: Clockwork's
reporting engine is not just a reporting tool. It is the application's de facto generic extensibility and
integration layer -- the actual mechanism behind the nightly student/course sync with the SIS, several
"pluggable" search/data panels, and at least one scheduled background job type -- and it has **no server-side
permission check of any kind**, and its "Execute C#" step type has **no sandbox of any kind**. Any authenticated
caller who can reach the `IReport` WCF service can read, edit, run, or delete any report, including one that
executes arbitrary C# or arbitrary SQL (including DDL) against the production database or any externally
reachable database.

---

## 1. Report structure

A report (`Report`, table `searchinfo` -- legacy "search" naming carried into the schema) is an ordered pipeline
of typed steps. The object model:

| Entity | Role |
|---|---|
| `Report`/`ReportBase` | The report definition: title, description, its ordered `ReportFunction[]` steps, its declared `ReportParameter[]`, group membership (`ReportGroup`), order number, TechnoPro-authorship/signing metadata, bound `FormattedReport[]` output templates, and `ReportOptions` (display/post-processing rules). |
| `ReportFunction` | One pipeline step: a `FunctionCode` (`eFunctionType` value), a title/description/example-usage, a `FunctionParameters` blob (almost always one free-text string whose syntax is defined per step type -- not structured data), an order number, and a per-step `ExecuteThisFunctionOnClientIfPossible` flag. |
| `ReportGroup` | A self-referencing tree container reports and sub-groups live in; a TechnoPro/client split flag protects vendor-owned groups from reordering. |
| `ReportParameter` | A loosely-typed name/value pair -- used both for a report's declared input parameters and for a step's parsed argument values. |
| `ReportContext` (runtime) | Not a single class but the state threaded through execution: `RunReportResult` (the report, its per-step `RunFunctionResult[]`, the current/primary/additional result `DataTable`s, `RunStatus`, start/end times, the remaining `ExecutionPlan`, and the caller's current `ReportParameter[]`) is what a WinForms client and the server pass back and forth across the "ping-pong" execution described in Section 3. |
| `FormattedReport` | A bound output template (e.g. an Excel/Word layout) a report's raw result table can be poured into -- `[CODE]`. |
| `ReportOptions` | Column formatting rules, row highlight rules, column hide list, grouping columns, and a "don't show results" flag -- post-processing of the primary result table before display, not a pipeline step itself. |

Each step takes the previous step's result table (a plain in-memory `DataTable`, no typed schema) and produces
a new one; the report's final/primary table is what gets shown, exported, mailed, or handed to whatever
in-process caller invoked the report. There is no declared input/output schema anywhere in the model -- a
step's parameter text, and the shape of the table it hands onward, is defined entirely by convention within
that step type's own execution class.

Evidence: `modules/M18-reports-engine.md` Data model section (full entity table + Mermaid ER diagram), Purpose
section. `[CODE]`

---

## 2. Every `eFunctionType` step category

`eFunctionType` has **~156 members**, confirmed by `[ReportFunctionType]` attribute count -- too many to list
individually (per the plan's own instruction), so M18 categorized them by behaviour. Every category found is
carried forward here; counts are approximate where M18's own count was approximate:

| Category | Approx. count | Representative members | How it runs |
|---|---|---|---|
| **SQL-based** (ClockWork DB or external) | ~12 | `Sql_Query`, `SqlQueryExtended`, `Sql_Query_from_External_Table`, `Execute_Basic_Oracle_Query`, `Pull_in_Data_Using_Sql`, `LoadPerStudentData`/`LoadPerAppointmentData`/`LoadPerDateData`/`LoadAccommodationData`, `PreDefinedStep_ActiveStudents*` (x3) | Parameterized SQL text executed via `ReportDAO.RunReportSql`/`RunReportSqlExternal`/Oracle query wrapper -- see Section 3. |
| **C#-script-based** | 3 | `Execute_CSharp` (modern), `Execute_Script`, `Execute_Script_2` (legacy) | CodeDom in-memory compile + reflection-invoke -- see Section 3. |
| **No-op** | 1 | `NOP` | Does nothing; a placeholder/spacer step. |
| **Data-sync/integration** | ~24 | `Data_Sync_Update_All_Students`, `DataSync_MoveDataIntoClockWork`, `DataSync_LoadDataFromClockWork`, `DataSync_FixTimetable`, `DataSync_FixAddressesForNotetaking`, `DataSync_ExecuteRestWebService`, `Import_User_Data(_TEST)`, `Write_Data_CUSTOM_DATA`/`_CUSTOM_COURSES`, `Data_Sync_Courses_2`, `Data_Sync_Lookup_Courses`, `Batch_Data_Sync_Old_Courses`, `DataSync_OldCourses`, `Data_Sync_Service_Provider_Data`/`_Courses`, `Data_Sync_Cross_Reference_Active_Courses`, etc. | Each has its own `IReportFunctionExecute` class; several hand their current result table straight into `Common.Core.DataSync.DataSyncManager` (M19) -- see Section 6. |
| **Email/mail-merge** | 2 | `Batch_Email_with_Mail_Merge`, `Batch_Email_with_Mail_Merge_3` | Sends one mail-merged email per result row via M17's mail-merge/email engine; logs a point-of-contact entry per send. |
| **File import/export** | ~14 | `ImportExcel`, `Import_CSV_File(_Directly_to_ClockWork_Table)`, `Import_Tab_Delimitered_Directly_to_ClockWork_Table`, `Import_MS_Access_Table`, `Import_from_formatted_text_file`, `Export_Data`, `Export_to_csv`, `Export_to_xml`, `Backup_ClockWork_Database`, `Write_Table_to_OleDb_Database`, `Delete_file`, `Execute_command_line`, `Consume_Web_Service` | File-system/OLEDB I/O, including a literal shell-command-execution step (`Execute_command_line`) and a database-backup step. **`Consume_Web_Service` is dispatched (via `ReportFunction.ConsumeWebService0`, corrected 2026-12-09) to `Common.WebServices.WsProxy.CallWebService`** — the legacy SOAP client `integrations.md` previously logged as having zero callers anywhere; this step is that caller. |
| **Encrypt/decrypt** | 5 | `Encrypt_Data`, `Decrypt_Data`, `Decrypt_Dynamic_Data`, `Decrypt_and_fix_dynamic_data`, `Decrypt_and_Fix_Appointment_Memos` | Encrypts/decrypts named columns in place using the production `IEncryption` key -- any report author can decrypt arbitrary columns. |
| **Dynamic-Forms/accommodation cross-reference** | ~6 | `Cross_Reference_With_Per_Student_Data`, `CrossReferenceAccommodationData`, `CrossReference_With_Accommodations(2)`, `Cross_reference_per_app_data2` | Joins in a Dynamic-Forms control's per-student/per-appointment/per-date/accommodation value as a new column; also exposed as a standalone WCF service (`IDynamicDataForReports`), not only as report steps. |
| **Run-another-report composition** | 5 | `Run_Another_Report`, `Execute_and_Merge_in_Another_Report`, `Run_Another_Report_and_Concatenate(_UNIQUE)_Results_to_the_Current_Table`, `Run_Another_Report_Without_Collecting_Parameters_From_the_User` | Reports can call other reports as sub-pipelines, with or without merging/concatenating results. |
| **Legacy table/column-transform ("`LegacyOperation`")** | ~85 (the largest single category) | Rename/reorder/merge/split/dedupe/filter/sort columns, string search-replace, date math, breakdown counts, etc. | All but a handful share one `ExecutionClass="LegacyOperation"` and dispatch via one 85-case switch keyed by `eFunctionType` (`ReportFunctionsLegacy.cs`); nearly all are `OnlyAvailableOnServer=true`. A handful of superficially "Legacy:"-titled steps (`Sort`, `Rename_Columns`, `Add_New_Columns`, etc.) actually have their own modern per-type execution class rather than going through this switch. |

These categories sum to roughly 156; the exact boundary between "data-sync" and "file import/export" and a
few single-purpose outliers (`Parameters_Collection`'s built-in canned forms, discussed in M18's CW-M18-023) is
M18's own categorization, carried forward unchanged.

Evidence: `modules/M18-reports-engine.md` CW-M18-003 through CW-M18-023; Statuses and state machines section
(`eFunctionType` category breakdown). `[CODE]`

---

## 3. How "Execute C#" and SQL steps actually run

### SQL-based steps

- `Sql_Query`/`SqlQueryExtended` run arbitrary parameterized SQL against the ClockWork database itself via
  `ReportDAO.RunReportSql`.
- `Sql_Query_from_External_Table` runs arbitrary SQL against **any** externally-configured database, selected
  by connection string plus `eExternalQueryDatabaseType` (`Unknown`, `sqlserver`, `oledb`, `factory`, `odbc`,
  `odbc2`), via `ReportDAO.RunReportSqlExternal`.
- `Execute_Basic_Oracle_Query` wraps `Common.OracleDatabase.OracleQuery` for Oracle-backed institutional data
  sources, with its own sub-type (`eOracleQueryType`: `Query`, `StoredProcedure`, `Function`).
- None of these paths perform query validation or a permission check before execution (Section 7).

### "Execute C#" -- two independently-implemented, non-sandboxed variants

There are **two separate script-compilation pipelines**, not one, both confirmed to use **CodeDom
(`CSharpCodeProvider.CompileAssemblyFromSource`), not Roslyn**:

1. **Modern (`Execute_CSharp`)**: `ExecuteCSharpCode` -> `CompilerUtility.ExecuteReport` ->
   `CustomCompiler<ReportParameters,ReportReturnValue>`. The script body is wrapped in a generated class
   matching the plan's known fact -- `namespace ClockWorkDynamicCSharp { public class CSharp { public
   ReportReturnValue CustomEntry(ReportParameters args) } }` -- confirmed in `CustomCompiler<P,R>.ExecuteCode`.
   Default compiler references (`eCustomCompilerType.Reports`) are narrower: `EncryptionClassLibrary.dll` plus
   the `Common.Reports.*` assemblies -- notably **not** `Databases.dll`/`UnivOleDb.dll` by default.
2. **Legacy (`Execute_Script`/`Execute_Script_2`)**: `ExecuteCSharp` -> `DynamicCompileManager.RunCustomReportCode`
   -> `DynamicCompileManager.CompileCodeToAssembly`, wrapping the script in
   `ClockWorkDynamicForms.ClockWorkRowScript.TableAction(...)`. Its default reference list is already broad:
   `Databases.dll` (the central ADO.NET chokepoint), `UnivOleDb.dll` (arbitrary external OLEDB connections),
   `EncryptionClassLibrary.dll`, `System.DirectoryServices(.Protocols).dll` (LDAP/AD), `System.Windows.Forms.dll`,
   and `ClockWorkAPI.dll`.

**Security finding -- stated prominently, not softened: neither variant enforces a sandbox.** Both run
`CSharpCodeProvider.CompileAssemblyFromSource` with `GenerateInMemory=true` and load the resulting assembly
straight into the calling process -- no separate AppDomain, no code-access-security policy, no restricted
execution context. Whatever extra assemblies the script itself lists via `import`/`imports` lines are added to
the compiler's reference list with **no allow-list check at all** -- so even the narrower modern variant's
default reference set is irrelevant in practice: a script author only has to add one `imports Databases;` line
to reach the exact same unrestricted DB access as the legacy variant. The practical conclusion (M18's own
synthesis): **a custom report script can do essentially anything the hosting process -- the ClockWork server or
a WinForms client, whichever tier the step is scheduled on -- can do**: arbitrary parameterized SQL (including
`INSERT`/`UPDATE`/`DELETE`/DDL) against the ClockWork database or any externally reachable database, decryption
of any column with the production encryption key, LDAP/AD binds, and (legacy variant) Windows Forms UI and
file-system access. This is full-trust scripting, not a curated safe subset.

A secondary architectural finding worth flagging to anyone evaluating whether some narrower API already
contains this: a four-project "RO" (Report Object) layer (`Common.Reports.Core/ICore/Mappers/Public`) looks
like it was meant to be the sandboxed surface exposed into report execution. It is not. A repo-wide search for
every constructor call to `DatabaseReportManager`, `EncryptionReportManager`, and `WebSettingReportManager`
found **zero** callers from `ReportManager`, `ReportDAO`, `ExecuteCSharp`, `ExecuteCSharpCode`,
`CustomCompiler`, or `DynamicCompileManager`. The only way a script reaches this layer at all is indirectly:
the modern wrapper-class template injects one optional helper, `GetCustomSettingValue(eWebCustomSetting)`,
which a script *may* call, which runs one hard-coded `SELECT ... FROM websettings2` query. That one optional
convenience lookup is the entire reach of the "RO" layer -- not an enforced execution boundary.

Compiled script assemblies are cached: by code hash for one minute (legacy path, via `ICacheStorageManager`),
or indefinitely per `(code, compilerType)` (modern path, a static `ThreadSafeDictionary`) -- two different
cache lifetimes/keys, not one shared cache.

Evidence: `modules/M18-reports-engine.md` CW-M18-006; Business rules 4-7. `[CODE]`

---

## 4. Scheduling

Reports are triggered four ways:

1. **Interactively** -- WinForms client (`ReportFunctions`) or the single web admin page
   (`admin/settings/admin_settings_report.aspx`).
2. **In-process, by another module** -- M03/M08/M13/M14/M19 call `ReportManager.ExecuteReport2` directly with a
   staff-configured report ID (Section 6 below).
3. **`ClockWorkServerRunReportJob`** -- a generic Hangfire-backed `ClockWorkServerJob` step type (M20) whose only
   configuration is a report ID plus an optional set of name/value parameters parsed from an XML blob; on each
   run it builds a fresh `ReportManager` and calls `ExecuteReport2`, unattended, as `WhoAmI=0`.
4. **`ClockWorkDailyJob`'s grouped run** (the older, Windows-Task-Scheduler-based predecessor system) -- loads
   every active `DailyJobTask` in a group and runs each task's configured report via the same
   `ReportManager.ExecuteReport2`, just reached through the `windowstaskjob` table instead of
   `ClockWorkServerJob_JobInfo`.

The full job-system mechanics (the confirmed-missing Hangfire bootstrap, the two parallel job engines, the
reliability bug that force-writes `Success` regardless of a step's actual outcome, the complete job inventory)
are already documented in **`cross-cutting/jobs.md`** -- this document does not re-explain them. The two points
that matter specifically for reports: `ClockWorkServerRunReportJob` has no logic of its own beyond
`ReportManager.ExecuteReport2` (see `jobs.md` Section 1, row "`ClockWorkServerRunReportJob`"), and `jobs.md`'s
Section 4 ("confirmed-missing Hangfire bootstrap") applies in full to scheduled reports -- if that bootstrap
genuinely does not exist in production, no report-running job of any kind has ever actually fired on its
schedule, including the nightly batch student/course sync (Section 6 below).

Evidence: `modules/M18-reports-engine.md` CW-M18-017; `cross-cutting/jobs.md` Sections 1, 4-5. `[CODE]`

---

## 5. Output formats

A report can produce, depending on its pipeline and caller:

- **A raw in-memory result table** (`DataTable`) -- the universal intermediate and default output; this is what
  gets rendered in the web admin runner's Telerik `RadGrid`, or handed back to an in-process caller like
  `SchoolBookSearchProvider` (Section 6) for its own mapping into a different shape.
- **A formatted document** -- zero or more bound `FormattedReport` templates (e.g. an Excel/Word layout) the
  result table gets poured into.
- **CSV/XML export** -- dedicated step types (`Export_to_csv`, `Export_to_xml`, `Export_Data`) write the current
  table out in that format as a pipeline step rather than as a post-run display option.
- **A batch-merged email per row** -- `Batch_Email_with_Mail_Merge(_3)` turns the result table into one
  mail-merged email per row rather than a displayed/exported table at all.
- **Display formatting metadata without changing the data** -- `ReportOptions` (column formatting rules, row
  highlight rules, hidden columns, grouping columns) is applied to the primary result table at display time,
  independent of the pipeline itself; a report can also be flagged to suppress showing results entirely
  (`DontShowReportRunResults`), e.g. for a report that's really an action (data-sync, mail-merge) rather than a
  thing to look at.
- **A side-effect with no returned table that matters** -- several categories (data-sync, file import, database
  backup, encrypt/decrypt in place) are really actions; their "output" is the side effect, and the result table
  passed to the next step is often just bookkeeping (row counts, status).

Evidence: `modules/M18-reports-engine.md` Data model (`ReportOptions`, `FormattedReport`, `RunFunctionData`);
`eFunctionType` category table in Section 2 above (File import/export, Email/mail-merge rows). `[CODE]`

---

## 6. The generic extensibility pattern -- every "point a setting at a report ID" instance

This is the architectural pattern this document exists specifically to consolidate: **at least six other
places in Clockwork let staff configure a setting that holds a report ID, and some other module then treats
that report as a pluggable data source or action, with zero code change required to add or alter the
behaviour.** M18 found this because of its own module's shape; it could not see across modules to count every
instance. Doing that count is this document's main value-add. All instances found across Phase 2:

| Consumer module | What it does | Setting(s) | Evidence |
|---|---|---|---|
| **M19 -- Data sync and integration** | The nightly batch student sync, and the "move data into ClockWork" job, are each really just "run this report." `DataSyncManager.RunBatchDataSync()` reads `SETTING_DataSync_BatchImportReportId`, calls `ReportManager.ExecuteReport2` on it, and the report's own `Data_Sync_Update_All_Students` step hands its result table straight back into `DataSyncManager` to drive the actual per-student diff/sync loop. `RunMoveDataIntoClockWork()` is the same shape with `SETTING_DataSync_MoveDataIntoClockWorkReportid`. M19 additionally confirmed that all three of Phase 1's assumed "distinct SIS connectivity mechanisms" (`FlatFileDataSync`, `UnivDataAccess`, `ClockWorkBridge`) are dead/uncalled -- **real SIS connectivity at this institution runs entirely through this pattern**, not through any of those three. | `SETTING_DataSync_BatchImportReportId`, `SETTING_DataSync_MoveDataIntoClockWorkReportid`, `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase`, `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase` | `modules/M19-data-sync-integration.md` Business rule 15, Workflows; `modules/M18-reports-engine.md` CW-M18-008/020 |
| **M20 -- Jobs and scheduling** | `ClockWorkServerRunReportJob` (a generic Hangfire job step type) and `ClockWorkDailyJob`'s grouped run are themselves nothing but "look up a configured report ID and call `ReportManager.ExecuteReport2`" -- the job system doesn't know or care what the report does. | Report ID stored per job/task row, not a global setting | `cross-cutting/jobs.md` Section 1; `modules/M18-reports-engine.md` CW-M18-017 |
| **M14 -- Alternative format and inventory** | `SchoolBookProvider`, one of the two book-search providers behind the student-facing Alt-Format catalog search, is not a real external integration at all -- it's a thin adapter that runs a staff-configured report via `ReportManager.ExecuteReport2` and maps fixed result-column names (`externalid,isbn,authors,publisher,publisheddate,summary,title,url,thumbnailurl`) into book-search hit objects. Separately, Alt-Format and Inventory each also have an "available reports" allow-list setting exposed in their own screens. | `SETTING_AlternateFormat_SchoolBookSearchProviderReportId`, `SETTING_AlternateFormat_User_Report_Ids`, `SETTING_Inventory_User_Report_Ids` | `modules/M14-altformat-inventory.md` Workflows/Integrations sections; `modules/M18-reports-engine.md` CW-M18-020 |
| **M08 -- Test/exam booking and proctoring** | The staff exam-booking screen's action panel offers a configurable list of reports as quick actions/data pulls, separate from the module's own `CustomTestBookingRulesClass`/custom-SQL-eligibility hook (a related but distinct instance of "run arbitrary configured logic," documented in M08 itself, not a report-ID pattern). | `SETTING_ExamBookingReportIds` | `modules/M18-reports-engine.md` CW-M18-020 (consuming setting cited there; M08's own module file documents the sibling custom-SQL/rules-class hook separately, M08 Integrations and jobs section) |
| **M13 -- Service providers** | The "Manage Service Providers" staff page shows a configurable list of reports; separately, Notetaking carries two settings that point at reports used to preview a notetaker's registered courses and to resolve a notetaker's student number from their username -- both explicitly delegated to "the generic custom-report engine rather than hard-coded," in M13's own words. | `SETTING_ServiceProviderReportNumbers`, `ReportIdToPreviewNotetakerRegisteredCourses`, `ReportIdToRetreiveNotetakerStudentNumberFromUsername` | `modules/M13-service-providers.md` (Integrations and jobs section); `modules/M18-reports-engine.md` CW-M18-020 |
| **M03 -- Intake, cases and student files** | The "Lookup student" button (searching by first/last name) runs a staff-configured report rather than a hard-coded query. | `SETTING_reportId_lookupStudentByFirstOrLastName` | `modules/M18-reports-engine.md` CW-M18-020 (M03's own module file does not separately re-document this consuming call site) |

**Why this matters for a rebuild**: in Clockwork's architecture, "add a new pluggable data source" or "add a
new configurable action to screen X" did not require a code deployment -- it required writing a new report and
pointing a setting at its ID. That is a real, intentional extensibility design, not an accident, and it's the
load-bearing reason the Reports engine ended up as the de facto generic extensibility and integration layer
described in the headline finding above. Any rebuild that wants to keep this flexibility needs a deliberate
replacement for it (a real plugin/extension model, a sandboxed scripting layer, or a narrower set of declared
integration points) rather than reintroducing "any setting can point to an unsandboxed arbitrary-code runner."

Evidence for the pattern as a whole: `modules/M18-reports-engine.md` CW-M18-020 (where M18 itself names this
pattern and lists the settings, drawing on its own cross-references into M03/M08/M13/M14/M19); the module-level
citations in the table above fill in what each consumer's own file says about its half of the connection.
`[CODE]`

---

## 7. Security findings -- stated prominently, not softened

These carry forward verbatim from `modules/M18-reports-engine.md` Business rules 1-2 and 10, and from
`PROGRESS.md`'s dedicated "Security findings" section, which explicitly asks that this be treated as one
systemic finding (spanning M18/M19/M20/M22) rather than several unrelated ones:

1. **Zero server-side permission checks exist on any of `IReport`'s 35 WCF operations (corrected 2026-12-09 from 26 — independently triple-counted).** `ReportServiceManager`
   (the WCF implementation of `IReport`) performs no permission/role check anywhere in `ExecuteReport`,
   `CreateReport`, `UpdateReport`, `DeleteReport`, or any other operation. Any authenticated caller that knows or
   guesses a report ID can execute, edit, or delete it over the service -- including a report whose steps include
   arbitrary C# execution or arbitrary external-database SQL (`IDatabaseReportManager`-class write access).
2. **"Execute C#" report steps have no sandboxing of any kind** -- no AppDomain isolation, no code allow-list, no
   restricted execution context (Section 3 above, in full).
3. **Three settings that look like they should gate report authorship/visibility are declared but never read
   anywhere in this decompile**: `SETTING_Reports_CreateOrEditReports` (per-user: may this user create/edit
   reports at all? default `true`), `SETTING_AvailableReports` (which report IDs show in a user's menu), and
   `SETTING_Reports_AvailableReportGroups` (which report groups are visible to them). Each appears exactly once
   in the codebase -- its own `eSettingCode` declaration -- with zero read sites found in `ClockWorkWeb`,
   `Common.Core`, `Common.Web.Security`, or anywhere else. If they are enforced at all, it can only be inside the
   missing WinForms report-builder/menu UI (Section 8 below) -- a UI this decompile does not contain.
4. **The one confirmed web-based report runner enforces its own separate, ad hoc re-authentication**, independent
   of the ASP.NET session/login already in effect: `admin_settings_report.aspx` re-collects a username and
   password, decrypts the stored password hash for any `userinfo` row in `peoplegroups` group id 10, and compares
   it in code -- a fourth, independent permission mechanism alongside the three M02 already found
   (`UserPermissionEnum`, ad hoc `OldUserSetting` reads, the legacy WinForms bitmask cache) -- and it lets an
   authenticated admin run *any* report ID with arbitrary parameters via this bypass, with report parameters
   traveling in the URL query string (backtick-delimited), which risks exposure in browser history, proxy logs,
   or referrer headers.

**Net effect for a rebuild**: today, report authorship and execution are gated only by client-side menu
filtering (itself based on settings that are never actually read) and by whatever informal, out-of-band
restriction (e.g. "only IT staff have the WinForms report-builder installed") might exist operationally -- not
by anything the server enforces. This is one of the most significant findings in the entire Phase 2 investigation
and should be flagged to the institution, not just to the rebuild's design doc.

`[CODE]` (`modules/M18-reports-engine.md` Business rules 1-2, 10; `PROGRESS.md` Security findings section)

---

## 8. Open question: which `ReportFunctions` engine actually runs in production?

The WinForms staff reporting tool, `ReportFunctions` (92 files), is structurally a hybrid, and this decompile
cannot resolve which half of it is live:

- It contains a **complete, original, pre-WCF standalone engine**: `FunctionCode` (a byte-for-byte mirror of
  `eFunctionType` without the modern attributes), a **20,380-line `ReportFunction.cs` monolith**, and
  `DB.cs`/`ReportFunctionCore.cs` talking to `UnivOleDb` directly -- none of this goes anywhere near the
  WCF-era `ReportManager`/`ReportServiceManager` engine documented in Sections 1-6 above.
- It also contains **newer glue code**, `TechnoProReports.cs`, that imports a
  `Common.UI.ClientManager.WinForms.Core(.Impl).Reports` client-manager assembly pair to talk to the modern,
  WCF-backed engine -- but **that assembly pair is not present anywhere in this 255-folder decompile**, the same
  "missing desktop client" gap Phase 1 flagged generally, here confirmed specifically for Reports.

Because the client-manager assembly that would prove which path `TechnoProReports.cs` actually exercises at
run time is missing, **which engine runs live when a staff member clicks "run" in `ReportFunctions` could not
be fully traced from this decompile.** This is flagged as the open question it is, not resolved one way or the
other:

- If the legacy 20,380-line engine is what actually runs, then everything in Sections 1-7 above (the modern
  `ReportManager`/WCF/CodeDom pipeline) describes a parallel system that may be comparatively under-used in
  practice, and the legacy engine's own security/behaviour profile (not independently re-audited here) would be
  the one that matters operationally.
- If the modern engine is what actually runs (with `TechnoProReports.cs`'s glue code as the real, working bridge,
  just missing its dependency from this decompile), then Sections 1-7 describe the live system faithfully, and
  the 20,380-line legacy monolith may be dead weight carried along in the same project for historical reasons.

Resolving this requires either access to a live installation's `ReportFunctions` deployment (to see which
assemblies actually exist alongside it) or asking staff which code path a known reproducible bug/behaviour
traces to. `[NEEDS-HUMAN]` (`modules/M18-reports-engine.md` CW-M18-019; Open questions 22-23 in `PROGRESS.md`)

---

## Cross-references

- `cross-cutting/jobs.md` -- the three job/scheduling mechanisms (`ClockWorkServerJob`, `ClockWorkDailyJob`,
  `ServerExecutingContext` timers), the confirmed-missing Hangfire bootstrap, and the force-always-`Success`
  reliability bug that applies to every report run triggered through a job.
- `modules/M19-data-sync-integration.md` -- the DataSync mechanism itself (student/course diff logic, the
  sequential-not-parallel batch loop behind the ~4-hour sync pain point) once a report hands its result table
  over; not re-derived here.
- `modules/M14-altformat-inventory.md` -- `SchoolBookSearchProvider`'s own column-mapping details.
- `modules/M03-intake-cases-files.md`, `modules/M08-test-exam-booking.md`, `modules/M13-service-providers.md` --
  each consuming module's own screen/feature context for its report-ID setting(s), beyond the one-line summary
  in Section 6's table.
- `PROGRESS.md` -- Security findings section (the systemic no-permission-check pattern across M18/M19/M20/M22)
  and Open questions log items 22-27.
- `cross-cutting/permissions-model.md` -- the Reports-engine instance of the systemic "most powerful WCF
  operations have no server-side permission check" finding (Section 7 above) should be cross-cited there too.
