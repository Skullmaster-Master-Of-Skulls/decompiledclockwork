# Extract — Group C (M17–M23)

Source modules: M17 (Documents/Templates/Email), M18 (Reports Engine), M19 (Data Sync/Integration),
M20 (Jobs/Scheduling), M21 (Audit/Snapshots/Lifecycle), M22 (Platform/Admin), M23 (Billing/Invoicing).

## Screen inventory rows

| Screen/Page/Control | Module | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|---|
| `user/instructor/iletter.aspx` / `ilettercontent.aspx` | M17 | Instructor | CW-M17-007, CW-M17-014 | View/download a student's current accommodation letter for a course | Layout `[NEEDS-HUMAN]` (no .aspx/view markup in decompile, code-behind only) |
| `ctrls/Instructor/CtrlInstructorConfirmViewedLetter` | M17 | Instructor | CW-M17-016 | Confirm having reviewed/received the letter | Layout `[NEEDS-HUMAN]` |
| `user/test/AccommodationsLetter.aspx` / `AccommodationsLetters.aspx` | M17 | Student | CW-M17-014 | View/download own accommodation letter(s) | Layout `[NEEDS-HUMAN]` |
| `user/misc/StudentLetters.aspx` | M17 | Student/Staff (role not confirmed) | — | A letters list/landing page distinct from the two above; purpose not fully traced | Layout `[NEEDS-HUMAN]`; relationship to AccommodationsLetter(s).aspx unresolved `[NEEDS-HUMAN]` |
| `Areas/Loa/Controllers/LoaLogicController` (`DownloadLetter`/`DownloadLetters`) | M17 | Student, Instructor (unauthenticated, hashed link) | CW-M17-015 | External-access letter download without a normal login | Layout `[NEEDS-HUMAN]` |
| `user/Forms/Form.cs`, `user/survey/survey.cs` | M17 | System (M16) | CW-M17-030 | Load a confirmation-email template by id and send it after form/survey submission | Layout `[NEEDS-HUMAN]` |
| `DynamicScreens/Controls/CtrlLinkLabel` | M17 | Staff (WinForms) | CW-M17-030 | A dynamic-screen control that downloads a template's attached document file | Layout `[NEEDS-HUMAN]` |
| (no UI found) `ITemplate` write operations | M17 | — | CW-M17-028 | No confirmed UI caller anywhere for creating/editing/deleting a template or group — only generic client-manager plumbing | no UI caller found anywhere `[NEEDS-HUMAN]` |
| (no UI found) email-history viewing | M17 | — | CW-M17-026 | No confirmed UI or API caller reads `emailhistory` back | no UI caller found anywhere `[NEEDS-HUMAN]` |
| (no UI found) `AccommodationBatchLetterEmailsManager.SendLetters` | M17 | — | CW-M17-024 | No confirmed caller at all — not WCF-exposed, no Reports/job caller | no UI caller found anywhere `[NEEDS-HUMAN]` |
| `ReportFunctions.BatchEmailDialog`/`ReportFunctionParameterControl_BatchEmail3` | M17 | Staff | CW-M17-023 (cross-ref CW-M18-009) | Old desktop reporting tool's batch-email configuration screen | Layout `[NEEDS-HUMAN]`; desktop client not fully in decompile |
| `ReportFunctions/{BatchEmailDialog,BatchEmailOptions,InputList,VariablesInput,StringEdit,MialingLabels}.cs` | M18 | Staff | CW-M18-019 | WinForms staff report-builder/runner dialogs | Layout `[NEEDS-HUMAN]` |
| `ReportFunctions/TechnoProReports.cs` | M18 | Staff | CW-M18-019 | Glue class bridging the WinForms tool to the modern engine via a missing client-manager assembly pair | Layout `[NEEDS-HUMAN]`; desktop client assembly not present in decompile |
| `admin/settings/admin_settings_report.aspx` | M18 | Staff/admin | CW-M18-018 | The one confirmed web UI for running a report ad hoc (re-auth gated), renders results in a Telerik RadGrid | Layout `[NEEDS-HUMAN]` |
| (no UI found) student-facing report execution | M18 | — | — | No other `ClockWorkWeb` page references the Reports domain; other modules consume reports in-process, server-side | no UI caller found anywhere |
| `user/Intake/user_Intake_register.cs`, `user/vet/user_vet_register.cs`, `user/workshop2/user_workshop2_Newuser.cs`, `user/TutoringTutors/user_TutoringTutors_registration.cs`, `user/appt/user_TutorSchedule_NewUser.cs` | M19 | Student | CW-M19-004 | Student self-registration pages that each trigger an on-demand full data sync | Layout `[NEEDS-HUMAN]` |
| `admin/settings/admin_settings_InstallCheck.aspx` | M19 | Staff/admin | CW-M19-013 | Install-health diagnostic page including a "notetaker data sync test" button | Layout `[NEEDS-HUMAN]` |
| `user/NotetakingNotetakers/{AddCourse,AdminTest,NotetakerAppNew}.cs` | M19 | Staff (M13 Notetaking) | CW-M19-013 | Notetaking pages consuming `IDataSync`'s notetaker-preview operations | Layout `[NEEDS-HUMAN]` |
| (no UI found) `IDataMigration`/`MergeDuplicateCoursesManager`/`IUnivDataAccess`/`ILegacyDynamicData`/`ILegacyWebSettings`/`ClockWorkBridge` | M19 | — | CW-M19-022/023/024/025–033/034–039/040–043 | No UI entry point of any kind found for any operation of these mechanisms | no UI caller found anywhere `[NEEDS-HUMAN]` |
| (no dedicated UI) `DataSyncInfo` report-id settings and sync-tuning settings | M19 | Staff (inferred) | — | Presumably editable through the generic settings administration screen (M02); no DataSync-specific settings UI found | Layout `[NEEDS-HUMAN]`; no dedicated settings UI found |
| (no screen found) `ClockWorkServerJob` administration | M20 | IT/admin staff (intended) | CW-M20-001–012 | Full client-side WCF/REST plumbing exists but no caller/screen was found anywhere | Layout `[NEEDS-HUMAN]`; desktop client not present in decompile |
| `ClockWorkAPI.ClockWorkDailyJob.CreateDailyJob` (minimal plumbing) | M20 | IT/admin staff (intended) | CW-M20-020 | Static helper that inserts a `windowstaskjob` row; not part of any identifiable Form | Layout `[NEEDS-HUMAN]` |
| (no UI found) any `ClockWorkWeb` page for Jobs | M20 | — | — | This module has no web-portal surface whatsoever; exclusively an IT/ops-facing capability by design | no UI caller found anywhere |
| (external, not in decompile) Windows Scheduled Task invoking `RunDailyJob` | M20 | External OS-level actor | CW-M20-021 | Would invoke `ClockWorkDailyJob.RunDailyJob(groupId)` once a day | trigger executable/installer artifact not present in decompile `[NEEDS-HUMAN]` |
| (no UI found) `ClockWorkAudit` (run-everything or single-check) | M21 | System/Staff (intended) | CW-M21-001, CW-M21-002 | Run system self-diagnostic checks | no UI caller found anywhere `[NEEDS-HUMAN]` |
| (no UI found) `General`/`ModificationHistoryItem` | M21 | — | CW-M21-015, CW-M21-017 | No UI surface for the one entity (`VetsBenefitApplication`) that carries this metadata | no UI caller found anywhere |
| (no UI found) Snapshot export/restore (both mechanisms) | M21 | Admin/DBA (intended) | CW-M21-018, CW-M21-019, CW-M21-020 | Config/reference-data export-to-file and restore-from-file | no UI caller found anywhere `[NEEDS-HUMAN]` |
| (no UI found) `MarkedForDeletion` (all operations) | M21 | Staff (intended) | CW-M21-021–029 | No WCF contract exists for this domain at all, so no client could call it regardless | no UI caller found anywhere (also no WCF layer) |
| (implicit, via M05 screens) `AppointmentLog` write side | M21 | System (fired implicitly) | CW-M21-031–034 | Triggered automatically by appointment create/update/cancel/delete screens | cross-ref M05 for the actual screens, not re-documented here |
| `ClockWorkAPI.HistoryLog` (WinForms, desktop) | M21 | Staff (desktop, intended) | CW-M21-035 | Presumably wired to a "view appointment history" button on a desktop appointment dialog | Layout `[NEEDS-HUMAN]`; desktop dialog code outside decompile, no caller found within `ClockWorkAPI` itself |
| (no UI found) `Legacy`/`LegacyStudentNote` | M21 | — | CW-M21-037 | Part of M19's legacy dynamic-data admin tooling; UI (if any) belongs to that module | no UI caller found anywhere; cross-ref M19 |
| `admin/settings/admin_settings_InstallCheck.aspx` | M22 | Admin/IT (local-machine only, `Request.IsLocal` gated) | CW-M22-017 | DB connectivity/decrypt smoke test, test email send, test log entry/error, web.config encrypt/decrypt, ad hoc LDAP test, notetaker data-sync lookup | Layout `[NEEDS-HUMAN]` |
| `admin/settings/admin_settings_update.aspx` | M22 | Admin | CW-M22-018 | Independently re-authenticates; clears all server/web/Setting-catalog caches | Layout `[NEEDS-HUMAN]` |
| `admin/settings/admin_settings_report.aspx` | M22 | Admin | CW-M22-019 | A second independent re-auth (raw SQL against `userinfo`/`peoplegroups`); runs any report id with free-text parameters | Layout `[NEEDS-HUMAN]` |
| `admin/settings/admin_settings_Default.aspx` | M22 | Admin | — | Thin landing page (one hyperlink field, no logic beyond that) | Layout `[NEEDS-HUMAN]` |
| (no web UI found) Setting/AppSetting catalog editing, license import, server connection info, update scheduling | M22 | Admin (intended, presumed WinForms) | CW-M22-009, CW-M22-029, CW-M22-001, CW-M22-025/026 | Presumed WinForms-desktop-only admin screens, per `SettingSemantic`'s `WinFormsEditorControlClass` pointers | desktop client/`Common.UI.WinForms`/`Common.UI.Admin.WinForms` not present in decompile `[NEEDS-HUMAN]` |
| (no UI found) Billing/Invoicing — entire module | M23 | — | — | No WinForms screen, no web page/control, no report dialog references any Invoicing type anywhere | no UI caller found anywhere; no screen to describe — module unimplemented at every layer (code, WCF, UI, and live DB schema) |

## Feature catalog rows

| Feature ID | Module | Actor | Description | Evidence tag | Usage signal |
|---|---|---|---|---|---|
| CW-M17-001 | M17 | System | ~254 predefined mail-merge placeholder codes (`#<code>#`), grouped into 13 categories, each typed with a description/example/expected type. | [CODE] | used heavily |
| CW-M17-002 | M17 | System | Resolves each requested merge code's real value by querying the relevant module given a context (student/course/appointment/etc.). | [CODE] | used heavily |
| CW-M17-003 | M17 | Staff, System | Scans an uploaded template (via Aspose) or stored email-template XML for every placeholder it contains, for UI discovery. | [CODE] | used heavily |
| CW-M17-004 | M17 | Staff | Runs every known code against a sample record so staff can preview what a template would produce before using it live. | [CODE] | used lightly |
| CW-M17-005 | M17 | System | A lighter merge operation returning merged text/HTML directly rather than a whole document/email. | [CODE] | used lightly |
| CW-M17-006 | M17 | Staff, System | Fills an uploaded Word/Text/PDF/label template with merge-code values and returns a finished document. | [CODE] | used heavily |
| CW-M17-007 | M17 | Student, Instructor, Staff, System | Auto-generates a student's accommodation letter, picking the right template by settings/override-SQL and by who it's for. | [CODE] | used heavily |
| CW-M17-008 | M17 | Staff, System | Produces one combined document with a merged section per course, or combines several merge contexts into one document. | [CODE] | used lightly |
| CW-M17-009 | M17 | Staff | Fills a label-grid template (Word table) with one merged cell per recipient, using Spire.Doc. | [CODE] | used lightly |
| CW-M17-010 | M17 | Staff | A variant of the multi-context merge for test/exam sittings, applying the institution's date/time display format. | [CODE] | used lightly |
| CW-M17-011 | M17 | Staff | Builds an arbitrary multi-section tabular document from typed "print items" rather than a merge template. | [CODE] | unknown |
| CW-M17-012 | M17 | Staff | Merges a template and stores the result directly into a per-student dynamic-forms file field ("signature button"). | [CODE] | used lightly |
| CW-M17-013 | M17 | System | A separate WCF operation for generating an accommodation letter for an "external logic rules" user; trigger not traced. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M17-014 | M17 | Student, Instructor | Web pages that call the auto-merge pipeline to let the logged-in user view/download their current letter. | [CODE] | used heavily |
| CW-M17-015 | M17 | Student, Instructor (external) | MVC "external access" area downloads a letter from an emailed hashed link without a normal login. | [CODE] | used lightly |
| CW-M17-016 | M17 | Instructor | A control recording the instructor's confirmation of having viewed a student's letter. | [CODE] | used lightly |
| CW-M17-017 | M17 | System | Builds an outgoing email from a stored template's content (or "email behind document" variant), replacing placeholders. | [CODE] | used heavily |
| CW-M17-018 | M17 | Staff, System | Builds a notification email and the merged letter document in one call and attaches the document. | [CODE] | used heavily |
| CW-M17-019 | M17 | System | Runs one template against a list of merge contexts and returns one finished message per context (e.g. per data-table row). | [CODE] | used lightly |
| CW-M17-020 | M17 | System | Base send operation: resolves SMTP settings and sends a fully-formed message through MailBee.NET. | [CODE] | used heavily |
| CW-M17-021 | M17 | System, Staff | Sends using caller-supplied SMTP settings instead of the institution's configured default. | [CODE] | used lightly |
| CW-M17-022 | M17 | System | Resolves the default "from" address through an explicit setting, then a 12-setting feature-area chain, then the sender's own address. | [CODE] | used heavily |
| CW-M17-023 | M17 | System | Batch-send wrapper with optional test mode, delay, icon-marking, and end-of-run summary email. | [CODE] | used lightly |
| CW-M17-024 | M17 | Staff, System | Scheduled/manual batch send of accommodation-expiry letters within configured calendar "campaign windows." | [CODE] | unused at UVic (fully built; no confirmed trigger of any kind found — not WCF-exposed, no job/Reports caller) |
| CW-M17-025 | M17 | System | Tracks and queries per-student/course last-sent date for the batch run (read side exposed over WCF). | [CODE] | unused at UVic (tied to CW-M17-024's unreachable feature) |
| CW-M17-026 | M17 | System | Write-only sent-email audit log row (who/what/when/success), encrypted body, keyed by email type code. | [CODE] | used heavily (105,574 live rows) |
| CW-M17-027 | M17 | Staff, System | Loads a previously saved email attachment's bytes/filename by id. | [CODE] | used lightly |
| CW-M17-028 | M17 | Staff (desktop client only) | Full CRUD on a reusable document/email template, including field-mapping dictionary. | [CODE] | used lightly (61 live template rows exist, but no confirmed authoring UI/caller found) |
| CW-M17-029 | M17 | Staff, System | Templates organized into named groups; a fixed 15-member "meaning" taxonomy lets features ask for a group by stable key. | [CODE] | used heavily (6 live groups) |
| CW-M17-030 | M17 | System | Online Forms/Surveys and a DynamicScreens control load a configured template by id for their own confirmation emails. | [CODE] | used heavily |
| CW-M17-031 | M17 | Staff, System | Loading a `.pdf` template checks a separate product license ("Pdf Template"); Word/Text/HTML do not. | [CODE] | used lightly |
| CW-M17-032 | M17 | Staff | Opens the staff member's own Outlook (compose window, not sent) or builds a `mailto:` link; legacy desktop tools only. | [CODE] | unknown (depends on whether legacy WinForms desktop tools are still used) |
| CW-M17-033 | M17 | — | Loads a PDF and lists its fillable AcroForm field names via Aspose.Pdf. | [CODE] | unused at UVic (zero confirmed callers anywhere) |
| CW-M17-034 | M17 | — | Builds `.ics`/`.vcs` calendar-invite content and sends via a standalone raw SMTP client. | [CODE] | unused at UVic (zero confirmed callers anywhere) |
| CW-M17-035 | M17 | System (many modules) | Generic DB-blob/Azure-blob file upload/download/delete with temp-vs-persistent staging (recommended home M22, not an M17 feature). | [CODE] | unused at UVic (FileStorage_Files/TempFiles 0 rows; bytes tables and supporting procs don't exist live) |
| CW-M17-036 | M17 | System | WCF `IFileStorage.GetFile/SaveFile`, a naming collision — its real implementation is M22's software-update file distribution. | [CODE] | unknown (belongs to M22's domain; not independently verified here) |
| CW-M18-001 | M18 | Staff | Create/update/delete a `Report`: title, description, ordered function steps, declared parameters, group, order. | [CODE] | used heavily (243 live reports, recently modified) |
| CW-M18-002 | M18 | Staff | Report grouping/tree organization: create/delete groups, move/reorder reports and groups, bulk alphabetize. | [CODE] | used heavily (26 live report groups) |
| CW-M18-003 | M18 | Staff | ~156 distinct self-describing step types a report's pipeline can be built from. | [CODE] | used heavily |
| CW-M18-004 | M18 | Staff, system, other modules | Execution engine resolving which steps to run and splitting them between client and server tiers via reflection. | [CODE] | used heavily (119,337 recorded executions) |
| CW-M18-005 | M18 | Staff | SQL-based steps: query the ClockWork DB, an arbitrary external DB, or Oracle; or canned per-student/appointment loaders. | [CODE] | used heavily |
| CW-M18-006 | M18 | Staff | "Execute C#" dynamic-script steps (modern and legacy variants), compiled at runtime via CodeDom. | [CODE] | used heavily |
| CW-M18-007 | M18 | Staff | ~85 legacy table-transformation step types dispatched through one large switch. | [CODE] | used heavily |
| CW-M18-008 | M18 | Staff, system | Data-sync step family letting a report pipeline perform or feed the university data-sync process. | [CODE] | used heavily (cross-ref M19/M20: batch sync job confirmed live) |
| CW-M18-009 | M18 | Staff | Batch email/mail-merge step sending one mail-merged email per result row (modern and legacy variants). | [CODE] | used lightly |
| CW-M18-010 | M18 | Staff | Column-level encrypt/decrypt steps on the current table's data. | [CODE] | used lightly |
| CW-M18-011 | M18 | Staff, WinForms client | Dynamic-Forms cross-reference steps and a standalone WCF service merging per-student/appointment/date data into a table. | [CODE] | used lightly |
| CW-M18-012 | M18 | TechnoPro, staff | TechnoPro-authored/signed report distribution with tamper-check/revert; vendor-owned items protected from reorder. | [CODE] | used heavily (BuiltByTpro/TproNote columns confirmed live on SearchInfo) |
| CW-M18-013 | M18 | Staff | Report (or set) export/import as self-contained XML, for personal copy or system update. | [CODE] | unknown |
| CW-M18-014 | M18 | Staff | Duplicates one or more reports in place with a new id and "Clone of..." title. | [CODE] | unknown |
| CW-M18-015 | M18 | Staff | A report can carry bound output templates (e.g. Excel/Word layout) with checksum and order. | [CODE] | unused at UVic (ReportFiles/ReportFileReportIdMatching confirmed 0 rows) |
| CW-M18-016 | M18 | Staff, system | Every execution recorded with who/when/location; reports also track own last-executed date/user and a free-text note. | [CODE] | used heavily (119,337 execution-log rows) |
| CW-M18-017 | M18 | System (job) | Generic Hangfire job type running a report ID with optional parameters unattended. | [CODE] | used heavily (cross-ref M20: job system confirmed live, ran today) |
| CW-M18-018 | M18 | Staff/admin | The only confirmed web UI for running a report ad hoc, gated by re-authentication against group id 10. | [CODE] | used lightly |
| CW-M18-019 | M18 | Staff | WinForms report-builder/runner tool, structurally a hybrid of an original pre-WCF engine and newer client-manager glue. | [CODE]/[NEEDS-HUMAN] | unknown (desktop client existence/usage not confirmed) |
| CW-M18-020 | M18 | Staff (configures), other modules (consume) | At least six modules let staff point a setting at a report ID so a staff report becomes a data source/action embedded in their own screen. | [CODE] | used heavily |
| CW-M18-021 | M18 | None | `MonitoringLists` — a "watch this report" dashboard-widget config, fully shaped but with no manager, DAO, contract, or caller anywhere. | [CODE] | unused at UVic (resolved orphaned/unimplemented) |
| CW-M18-022 | M18 | None | `SummaryManagement` — two unconnected generations, both unreachable; one ships non-Clockwork demo data. | [CODE] | unused at UVic (resolved orphaned/unimplemented) |
| CW-M18-023 | M18 | Staff | Three built-in fallback parameter-collection forms (date range, student number, encrypted student number) shipped compressed in attribute data. | [CODE] | unknown |
| CW-M19-001 | M19 | System/job | Nightly batch student/course sync trigger: looks up a report-id setting and runs that report. | [CODE] | used heavily (cross-ref M20: job confirmed live, ran today) |
| CW-M19-002 | M19 | System/job | Per-student sequential batch loop; a working 4-way-parallel alternative exists but is never called. | [CODE] | used heavily |
| CW-M19-003 | M19 | System/job | Per-student full-report round trip — the sync unit of work, running two full report executions per student. | [CODE] | used heavily |
| CW-M19-004 | M19 | Student (indirectly), System | On-demand full sync for a newly self-registering student, called live from 5 web registration flows. | [CODE] | used heavily |
| CW-M19-005 | M19 | System, other modules | Course-only single-student sync, a narrower variant of the on-demand full sync. | [CODE] | used lightly |
| CW-M19-006 | M19 | System, staff (via other modules) | Read-only preview of a student's current SIS data with no write to Clockwork. | [CODE] | used lightly |
| CW-M19-007 | M19 | System | Course-catalog field-level diff and update (instructors, timetable, campus/department, note, credits). | [CODE] | used heavily |
| CW-M19-008 | M19 | System | Course registration add/drop/undrop diff against the SIS feed, with an end-of-term drop buffer. | [CODE] | used heavily |
| CW-M19-009 | M19 | Staff (sets), System (honours) | Three independent exemption flags suppressing sync at course/registration/instructor-assignment granularity. | [CODE] | used lightly |
| CW-M19-010 | M19 | System | Course-level dedup within one batch run so a shared course's fields are recalculated once per batch. | [CODE] | used heavily |
| CW-M19-011 | M19 | System | Auto-creates an instructor or subject on the fly if the SIS references one Clockwork doesn't have. | [CODE] | used lightly |
| CW-M19-012 | M19 | System | Final-exam class-test-definition sync from external exam date/time/location fields. | [CODE] | used lightly |
| CW-M19-013 | M19 | Staff/System (consumed by M13) | Notetaker external-course preview, resolving a notetaker's username to a student number. | [CODE] | used lightly |
| CW-M19-014 | M19 | System | Generic per-student field sync engine deciding per field whether to clear/update/do-nothing. | [CODE] | used heavily |
| CW-M19-015 | M19 | Student (self-service), System | Online-Intake-form SIS prefill and finalization/sync of the intake queue entry. | [CODE] | used heavily (confirmed live: 2,657 people_intake rows, four staging tables populated) |
| CW-M19-016 | M19 | System (via report steps) | Generic flat-file/table import into `CUSTOM_*` staging tables with encryption and column mapping. | [CODE] | used lightly |
| CW-M19-017 | M19 | System (via report steps) | Read-back of `CUSTOM_*` table data, decrypting and translating column names, including custom-SQL support. | [CODE] | used lightly |
| CW-M19-018 | M19 | System | Course-catalog bootstrap from a staged `CUSTOM_courses`-style table. | [CODE] | unused at UVic (confirmed defect: live proc body returns an unrelated People listing, dated 2014, not refreshed with the rest of the live intake procs) |
| CW-M19-019 | M19 | System | Legacy "old courses" sync variant, a second parallel course-import code path. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M19-020 | M19 | System | Batch-sync run logging (expected count up front, actual success count/error at end). | [CODE] | used heavily |
| CW-M19-021 | M19 | None (dead) | Legacy flat-file sync utility, hardcoded to two tables; zero callers, superseded by CW-M19-016/017. | [CODE] | unused at UVic |
| CW-M19-022 | M19 | None confirmed live | Generic ad hoc SQL execution facade; defaults to Clockwork's own DB, no validation or permission check. | [CODE] | unused at UVic (no confirmed live caller) |
| CW-M19-023 | M19 | None confirmed live | Schema introspection helpers (table/column existence check, parameter-substitution render). | [CODE] | unused at UVic |
| CW-M19-024 | M19 | None (dead) | Named-pipe bridge to a separate on-box process; zero callers, including the job whose name resembles it. | [CODE] | unused at UVic |
| CW-M19-025 | M19 | TechnoPro (inferred) | One-time student-account creation from a legacy system, idempotent by student number. | [CODE] | unused at UVic (IDataMigration has no confirmed caller anywhere) |
| CW-M19-026 | M19 | TechnoPro (inferred) | Per-student/per-date/accommodation Dynamic-Forms data migration into shared storage. | [CODE] | unused at UVic |
| CW-M19-027 | M19 | TechnoPro (inferred) | Appointment migration with date validation and duplicate detection. | [CODE] | unused at UVic |
| CW-M19-028 | M19 | TechnoPro (inferred) | File migration into a file-list Dynamic-Forms control, skipping already-recorded files. | [CODE] | unused at UVic |
| CW-M19-029 | M19 | None (code doesn't exist) | Course and test/exam migration — declared with full signatures but both bodies are unconditional `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M19-030 | M19 | TechnoPro (inferred) | Migration preview mode (`PreviewOnly`) reporting what would happen without writing. | [CODE] | unused at UVic |
| CW-M19-031 | M19 | TechnoPro (inferred) | Generic string-to-string value remapping for staging data before migration. | [CODE] | unused at UVic |
| CW-M19-032 | M19 | TechnoPro (inferred) | Staging-table-to-migration-object parsing helpers. | [CODE] | unused at UVic |
| CW-M19-033 | M19 | None (unreached) | `IDataMigration` itself has no WinForms/REST/local client-manager layer and no confirmed caller anywhere. | [CODE] | unused at UVic |
| CW-M19-034 | M19 | None confirmed live | Duplicate lookup-course detection by Term/Duration/Subject/Course/Section/TimeOfDay with overlapping dates. | [CODE] | unused at UVic (no contract/UI/job of any kind) |
| CW-M19-035 | M19 | None confirmed live | Duplicate lookup-course merge, repointing ~24 table/column pairs to the surviving course in one transaction. | [CODE] | unused at UVic |
| CW-M19-036 | M19 | None confirmed live | "Removing" a duplicate course disables triggers and shifts its dates 20 years into the past rather than deleting it. | [CODE] | unused at UVic |
| CW-M19-037 | M19 | None confirmed live | Duplicate course-registration cleanup for students, keeping the most recent letter-issued row. | [CODE] | unused at UVic |
| CW-M19-038 | M19 | None confirmed live | Duplicate course-registration cleanup for service providers, with an inconsistent tie-break rule vs. CW-M19-037. | [CODE] | unused at UVic |
| CW-M19-039 | M19 | None (orphaned) | `MergeDuplicateCourses` has no WCF contract, service, client-manager, or job of any kind anywhere. | [CODE] | unused at UVic |
| CW-M19-040 | M19 | None confirmed live | Legacy Dynamic-Forms decrypted-data preview and bulk re-encrypt/decrypt across historical values. | [CODE] | unused at UVic |
| CW-M19-041 | M19 | None confirmed live | Legacy staff-signature extraction from a hand-rolled mini binary format. | [CODE] | unused at UVic |
| CW-M19-042 | M19 | None confirmed live | Legacy per-user web-setting lookup from `websettings2`, a second independent code path to the same table M18 reads. | [CODE] | unused at UVic |
| CW-M19-043 | M19 | None confirmed live | Manager operations beyond their own WCF contract's surface (`SaveLegacyStudentNote`, unimplemented `GetPersonEmailPhone`). | [CODE] | unused at UVic |
| CW-M20-001 | M20 | System/admin | `ClockWorkServerJob` create/update keeps the DB row and Hangfire's recurring-job set in lock-step. | [CODE] | used heavily (10 live jobs, actively syncing) |
| CW-M20-002 | M20 | System/admin | Three schedule types (Daily/Weekly/Monthly) each compile to a 5-field cron string and serialize to XML. | [CODE] | used heavily |
| CW-M20-003 | M20 | System/admin | Enable/Disable a job toggles the DB flag and adds/removes the Hangfire recurring job together. | [CODE] | used heavily |
| CW-M20-004 | M20 | System/admin | Removes a job's DB row and its Hangfire recurring job; steps/logs cascade-delete at the DB level. | [CODE]/[NEEDS-HUMAN] | used lightly |
| CW-M20-005 | M20 | System/admin | "Run now" builds and enqueues the same Hangfire batch chain as the cron trigger, bypassing the schedule. | [CODE] | used lightly |
| CW-M20-006 | M20 | System/admin | A job's steps run strictly in order as one Hangfire batch chain; inactive steps are skipped with a warning log. | [CODE] | used heavily |
| CW-M20-007 | M20 | System/admin | Plugin-style job-type registry reflecting over the one compiled assembly for discoverable job types. | [CODE] | used heavily |
| CW-M20-008 | M20 | System | Each step is run by resolving its class name via reflection and instantiating it. | [CODE] | used heavily |
| CW-M20-009 | M20 | System/admin | Per-job Windows-impersonation credentials are captured/encrypted/persisted but never read or applied anywhere. | [CODE] | unused at UVic (captured but confirmed never consumed) |
| CW-M20-010 | M20 | System | Per-step execution logging with a per-run correlation GUID; logging is fire-and-forget. | [CODE] | used heavily (15,323 live execution-log rows) |
| CW-M20-011 | M20 | System/admin | Execution-log queries by job+date-range, or across all jobs for a date range. | [CODE] | unknown (no UI found to query, despite plentiful data) |
| CW-M20-012 | M20 | None (dead) | Fully-implemented DB-vs-Hangfire recurring-job reconciliation with zero callers anywhere. | [CODE] | unused at UVic |
| CW-M20-013 | M20 | System | Job type: Data Sync all students (wraps M19's `RunBatchDataSync`). | [CODE] | used heavily |
| CW-M20-014 | M20 | System | Job type: checks/renews the server's own WCF/HTTPS certificate. | [CODE] | unknown |
| CW-M20-015 | M20 | System | Job type: DB maintenance — the step's parameter text is a literal T-SQL script executed unsandboxed. | [CODE] | unknown |
| CW-M20-016 | M20 | System | Job type: sends automatic email reminders via a configured report + email template. | [CODE] | used heavily (cross-ref M09: 3 configured instances expected and checked) |
| CW-M20-017 | M20 | System | Job type: moves flat-file data into ClockWork lookup tables (wraps M19's `RunMoveDataIntoClockWork`). | [CODE] | unknown |
| CW-M20-018 | M20 | System | Job type: generic "run this report with these parameters" (no email behavior). | [CODE] | used heavily |
| CW-M20-019 | M20 | System | Job type: sleeps for a configured number of minutes to throttle a pipeline. | [CODE] | unknown |
| CW-M20-020 | M20 | System/admin | `ClockWorkDailyJob` legacy report-runner task CRUD (table + report + arguments + active flag). | [CODE] | unused at UVic (task table confirmed 0 rows, system decommissioned) |
| CW-M20-021 | M20 | System (triggered externally) | `ClockWorkDailyJob` grouped run of every active task's report, continuing past individual failures. | [CODE]/[NEEDS-HUMAN] | unused at UVic (0 rows to run today; historically ran extensively — 1,549/963 result rows) |
| CW-M20-022 | M20 | System | `ClockWorkDailyJob` two-level run logging (group-level + per-task). | [CODE] | unused at UVic (historical data only, no new runs possible) |
| CW-M20-023 | M20 | System (self-diagnostic) | A `ClockWorkAudit` check decides which job system "should" be live and validates its shape/recency. | [CODE] | unknown (the audit system itself is confirmed never called anywhere, per M21) |
| CW-M20-024 | M20 | System | Lightweight named-timer scheduler running 3 fixed, non-configurable `System.Timers.Timer`s in-process. | [CODE] | used lightly (ExpiredSessions/DB-retry timers presumably function; AppointmentsReminderTimer's fired event has no subscriber per M09) |
| CW-M21-001 | M21 | System/Staff (intended) | Runs every enabled self-diagnostic check in one pass, skipping any type flagged disabled. | [CODE] | unused at UVic (zero callers found anywhere) |
| CW-M21-002 | M21 | System/Staff (intended) | Runs one named self-diagnostic check by reflection, swallowing load/run failures into a Failed result. | [CODE] | unused at UVic |
| CW-M21-003 | M21 | System (intended) | Check: login authentication/authorization context settings are configured and not all disabled. | [CODE] | unused at UVic |
| CW-M21-004 | M21 | System (intended) | Check: 5 configured data-sync preview/import reports return expected columns. | [CODE] | unused at UVic |
| CW-M21-005 | M21 | System (intended) | Check: settings that are supposed to point at a DynamicForms control id actually resolve to a real field. | [CODE] | unused at UVic |
| CW-M21-006 | M21 | System (intended) | Check: every active accommodation-letter template actually renders a real PDF mail-merge. | [CODE] | unused at UVic |
| CW-M21-007 | M21 | System (intended) | Check: every list/dropdown DynamicForms field's configured lookup list has items. | [CODE] | unused at UVic |
| CW-M21-008 | M21 | System (intended) | Check: scheduled-job configuration/recency for whichever job engine (new or legacy) is configured. | [CODE] | unused at UVic |
| CW-M21-009 | M21 | System (intended) | Check: point-of-contact appointment-type groups/types/screens are configured consistently. | [CODE] | unused at UVic |
| CW-M21-010 | M21 | System (intended) | Check: outbound email works by sending a real test email to a hardcoded TechnoPro address. | [CODE] | unused at UVic |
| CW-M21-011 | M21 | System (intended) | Check: 3 unrelated "best practice" legacy settings have specific expected values. | [CODE] | unused at UVic |
| CW-M21-012 | M21 | System (intended) | Check: database separation (files DB genuinely separate) and SQL-login role membership across 3 connections. | [CODE] | unused at UVic |
| CW-M21-013 | M21 | System (intended) | Check: self-registration per-user and per-instance accommodation-request flags agree. | [CODE] | unused at UVic |
| CW-M21-014 | M21 | System (intended) | Check: "Use ClockWork Server" flag is enabled. | [CODE] | unused at UVic |
| CW-M21-015 | M21 | System (intended, almost unused) | Lean "who/when created/modified" metadata type, populated for exactly one entity. | [CODE] | unused at UVic (one entity, VetsBenefitApplication, never displayed in web UI) |
| CW-M21-016 | M21 | System | Shared static row-mapping helper reading 4 columns off any `IDataReader` for the above. | [CODE] | unused at UVic |
| CW-M21-017 | M21 | — | Rich "who/when" metadata variant with full `PersonBase` objects; zero consumers of any kind. | [CODE] | unused at UVic |
| CW-M21-018 | M21 | Admin/DBA (intended) | Exports selected config/reference data as a literal SQL insert script, re-encrypted for a destination key. | [CODE] | unused at UVic (no WCF contract, no Core wrapper, no caller anywhere) |
| CW-M21-019 | M21 | Admin/DBA (intended) | Exports selected table groups as a binary XML-DataSet snapshot file. | [CODE] | unused at UVic (no WCF contract exists at all) |
| CW-M21-020 | M21 | Admin/DBA (intended) | Restores a binary snapshot file into the current database, refusing unless the DB is near-empty. | [CODE] | unused at UVic |
| CW-M21-021 | M21 | System/Staff (intended, the one working piece) | Marks a specific list of record ids for deletion via a real stored procedure on a separate connection. | [CODE] | unused at UVic (no caller found anywhere despite a working implementation) |
| CW-M21-022 | M21 | Staff (intended, broken) | Exempt/un-exempt an item from deletion — both DAO methods execute an empty SQL string. | [CODE] | unused at UVic |
| CW-M21-023 | M21 | Staff (intended) | Load or delete a single marked-for-deletion item by id — both `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M21-024 | M21 | Staff (intended) | Load all marked-for-deletion items of a type — `NotImplementedException`; no way to list the queue. | [CODE] | unused at UVic |
| CW-M21-025 | M21 | Staff (intended) | Define/enable/disable a deletion job — every DAO operation runs empty SQL text or throws. | [CODE] | unused at UVic |
| CW-M21-026 | M21 | Staff/System (intended) | Discovers which records match a job's rule; only 1 of 10 type classes is a real, partial implementation. | [CODE] | unused at UVic |
| CW-M21-027 | M21 | Staff/System (intended) | Moves marked items into a temp/archive area — unimplemented/no-op for every type. | [CODE] | unused at UVic |
| CW-M21-028 | M21 | Staff/System (intended) | Permanently deletes temp items — `NotImplementedException` for every type. | [CODE] | unused at UVic |
| CW-M21-029 | M21 | Staff/System (intended) | Orchestrates running every active deletion job or one job now — both `NotImplementedException`, not referenced by Hangfire. | [CODE] | unused at UVic |
| CW-M21-030 | M21 | System (infra, not a feature) | 7 plain per-subsystem `OperationContext` subclasses carrying 1–2 extra fields each. | [CODE] | used heavily (confirmed used internally wherever that subsystem's operation context is constructed) |
| CW-M21-031 | M21 | System | One-way WCF appointment-log message fired on every appointment create/modify/delete. | [CODE]/[NEEDS-HUMAN] | used heavily |
| CW-M21-032 | M21 | System | Records one coalesced "what changed" row per appointment edit, collapsing rapid edits within 2 seconds. | [CODE] | used heavily (1,231,830 live rows) |
| CW-M21-033 | M21 | System | Records a deletion tombstone row on appointment delete. | [CODE] | used heavily (15,586 live rows) |
| CW-M21-034 | M21 | System | Snapshots the full appointment row before any change commits, called from 40+ sites across M05–M10. | [CODE] | used heavily (1,642,346 live rows) |
| CW-M21-035 | M21 | Staff (intended) | View a "what fields changed, by whom, when" list for an appointment, via a UNION query reader. | [CODE] | unused at UVic (no caller found for either of its two copies) |
| CW-M21-036 | M21 | Staff (intended) | Reconstructs an appointment's full state at each history point via fuzzy timestamp attribution; no WCF contract at all. | [CODE] | unused at UVic |
| CW-M21-037 | M21 | Staff (via M19 tooling) | Saves a legacy per-student dynamic-field note value. | [CODE] | unused at UVic (cross-ref M19: no caller found) |
| CW-M22-001 | M22 | System | Server connection info (hostnames) resolved from the Windows registry, keyed by IIS virtual-app name. | [CODE] | used heavily |
| CW-M22-002 | M22 | System | Preferred WCF binding negotiation read from a legacy setting at server startup. | [CODE] | used heavily |
| CW-M22-003 | M22 | WinForms desktop client | Client bootstrap handshake returning a one-shot startup bundle (rooms, forms, sessions, permissions, nonce). | [CODE] | unknown |
| CW-M22-004 | M22 | WinForms desktop client | Per-person warm-cache bundle ("cache cluster") bulk-prefetching settings/permissions/forms/lookup lists. | [CODE]/[INFERRED] | unknown |
| CW-M22-005 | M22 | System | Server self-bootstrap with DB connectivity retry before running full initialization. | [CODE] | used heavily |
| CW-M22-006 | M22 | System (deployment) | Declares up to 6 named server instances that can run side by side on one box. | [CODE] | used lightly |
| CW-M22-007 | M22 | System | Daily expired-session cleanup timer. | [CODE] | used heavily |
| CW-M22-008 | M22 | System | Appointments-reminder timer, interval/on-off gated by raw MiscSafe keys. | [CODE] | used lightly (event has no subscriber per M09 cross-ref) |
| CW-M22-009 | M22 | System (read by ~15 modules) | Institution-wide "Web Setting" catalog: ~878 codes across 33 licensable groups, per-server-instance. | [CODE] | used heavily (293/878 live rows; used across 15+ modules) |
| CW-M22-010 | M22 | System | Setting read/write/cache manager with 30-minute sliding-expiration group/setting caching. | [CODE] | used heavily |
| CW-M22-011 | M22 | WinForms/Web/REST | Three-mode WCF access to the Setting catalog; 146 files in `ClockWorkWeb` alone reference it. | [CODE] | used heavily |
| CW-M22-012 | M22 | Admin (metadata only) | Setting groups declare a licensed-product link that no runtime code ever reads/enforces. | [CODE] | unused at UVic (absence of enforcement confirmed) |
| CW-M22-013 | M22 | System | The single-row-per-code `misc` table accessed through four separate, redundant code paths. | [CODE] | used lightly (8 live rows) |
| CW-M22-014 | M22 | Admin (desktop) | WCF-exposed LDAP connection info + login method store over the `misc` table. | [CODE] | used lightly |
| CW-M22-015 | M22 | System | `MiscSafe`, a fourth, schema-free key/value store with no enum catalog. | [CODE] | used heavily (65 live rows vs. only 2 keys confirmed in code) |
| CW-M22-016 | M22 | System (dropdown population) | Generic "all distinct values from a DB column" lookup, misleadingly named a settings mechanism. | [CODE] | used heavily |
| CW-M22-017 | M22 | Admin/IT (server box only) | Local-only install/connectivity diagnostic console (DB test, email test, log test, config encrypt/decrypt, LDAP test). | [CODE] | unknown |
| CW-M22-018 | M22 | Admin | Admin cache-reset page with its own ad hoc re-login check before clearing all server/web caches. | [CODE] | unknown |
| CW-M22-019 | M22 | Admin | Ad hoc "re-auth and run any report by id" admin page, independent of the main session. | [CODE] | unknown |
| CW-M22-020 | M22 | System (many modules) | Generic swappable file-storage abstraction (`IFileStorage`) over a DB-blob or Azure backend. | [CODE] | unused at UVic (cross-ref M17: metadata tables 0 rows, bytes tables don't exist live) |
| CW-M22-021 | M22 | System | Azure Blob storage + short-lived SAS token issuance for client-direct blob access. | [CODE] | used lightly (update-package distribution plausibly live; generic FileStorage use confirmed unused) |
| CW-M22-022 | M22 | System | Signed/encrypted (PGP) file storage via a hardcoded-keypair implementation. | [CODE] | unknown |
| CW-M22-023 | M22 | System | Short-lived scratch-file staging before a file is attached to a final record. | [CODE] | unused at UVic (cross-ref M17: `tempfiles` table confirmed live but 0 rows) |
| CW-M22-024 | M22 | System | Generic "FTP" connection utility that always actually wires up SFTP (Renci.SshNet), never plain FTP. | [CODE] | unknown |
| CW-M22-025 | M22 | System | Multi-tier patch/update execution across server/desktop/web/DB tiers with logging and optional email summary. | [CODE] | used heavily (14 live `UpdatingSystem_UpdateStatus` rows) |
| CW-M22-026 | M22 | WinForms desktop client (and web auto-updater) | WCF update distribution/check surface with no permission check on any operation. | [CODE] | used heavily |
| CW-M22-027 | M22 | System | Opt-in update-completion email notification, mail-merged via M17, skipped for hot-fixes. | [CODE] | used lightly |
| CW-M22-028 | M22 | System (ops) | Two parallel Windows auto-updater services running a daily jittered timer to check/apply web-tier updates. | [CODE] | used heavily |
| CW-M22-029 | M22 | Admin (desktop) | License key import and validation, storing keys and per-product validation parameters. | [CODE] | used lightly (21 live rows, small stable set) |
| CW-M22-030 | M22 | System (several modules' admin paths) | Per-product license state check consulted by M10's calendar-sync admin and M17's letter generation. | [CODE] | used lightly |
| CW-M22-031 | M22 | System | Server-startup "CAL" license check, cached if valid; no WCF operation found gating on its result. | [CODE] | used heavily (runs every boot, though effectively unenforced) |
| CW-M22-032 | M22 | System (Reports/DynamicForms/MagneticCard/Authentication) | Shared runtime C#-compilation wrapper parameterized per consumer type. | [CODE] | used heavily (cross-ref M18: Execute-C# path confirmed heavily exercised) |
| CW-M22-033 | M22 | Admin (via desktop/web) | Generic server-side cache invalidation by named cache-item type or wildcard. | [CODE] | unknown |
| CW-M22-034 | M22 | System | One-way people-cache preload signal, documented for MSMQ-based services. | [CODE] | unknown |
| CW-M22-035 | M22 | System | In-process, non-clustered `Dictionary`-backed cache store with its own expiry timer. | [CODE] | used heavily |
| CW-M22-036 | M22 | System (nearly every module) | Cross-cutting Entity/DTO "Adapters" translation layer spanning almost every business domain. | [CODE] | used heavily |
| CW-M22-037 | M22 | System/QA (not user-facing) | Internal performance/load-test harness for synthetic scenarios. | [CODE] | unused at UVic (confirmed dev/QA tool, not reachable by any real role) |
| CW-M22-038 | M22 | WinForms desktop client | "Someone else may be editing this" advisory broadcast — a peer ping, not a lock. | [CODE] | unused at UVic (rides on a duplex channel M09 confirmed has no server implementation) |
| CW-M22-039 | M22 | System (admin/migration tooling) | Legacy/batch encryption utility surface including a "find and re-encrypt legacy plaintext" batch operation. | [CODE] | unknown |
| CW-M22-040 | M22 | System | Connection-string/DB-connection value objects describing which DB a server instance/update step targets. | [CODE] | used heavily |
| CW-M23-001 | M23 | — | Create/delete invoice; add payment to invoice; close invoice — interface declared, zero implementing classes. | [CODE] | unused at UVic |
| CW-M23-002 | M23 | — | Create/update/delete a billable catalog item — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-003 | M23 | — | Attach/remove a payment against a specific invoice — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-004 | M23 | — | Create/update/delete a standalone payment — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-005 | M23 | — | CRUD plus load line items within a payment — the only manager with read operations; still no implementation. | [CODE] | unused at UVic |
| CW-M23-006 | M23 | System (if ever called) | Outstanding-balance and per-item taxed-cost calculation logic living directly on entity classes. | [CODE] | unused at UVic (working, self-consistent code, never invoked by anything outside its own class hierarchy; no live DB tables at all) |

## Pain points rows

### M17
- A constructor bug silently discards every template-group-meaning's declared email-vs-document type (`TemplateGroupMeaningAttribute` always stores `Unknown`). `[CODE]`
- The physical `emailtemplates` table has drifted badly from its column names: the attachments column holds the subject, the "warning" column holds attachments XML, and a validation-sounding column holds the field-mapping dictionary. `[CODE]`
- The template document's bytes are stored as hex-encoded text (`emisc`) via a SQL text-to-binary decoding trick, not a native binary column. `[CODE]`
- `eTemplateGroupMeaning.InventoryProduct` and `EmailStudent` both match the group title `"inventory"`, so the two meanings are not actually distinguishable from stored data alone. `[CODE]`
- Two structurally identical Aspose-based document-merge implementations exist; the `Common.DAO.*` family is entirely dead and never named by the one attribute that decides which to load. `[CODE]`
- A standalone PDF-form utility and a standalone calendar-invite class (with its own independent raw-SMTP path) both have zero confirmed callers anywhere. `[CODE]`
- The batch accommodation-letter-expiry-notification feature is fully implemented against real settings/SQL but has no confirmed trigger of any kind — not even its own WCF contract exposes the send side. `[CODE]`
- The email-history audit log is architecturally write-only: one `LogItem` method, no load/query counterpart anywhere, despite the data being encrypted as if meant to be retrievable. `[CODE]`
- `GenerateDocumentFromPrintCodes`'s hard-coded column headers ("Time, Name, Patient ID, Medicare, Birthdate, Telephone") read like a medical/clinic scheduling screen, not an accessibility office — likely copy-pasted from a different TechnoPro product. `[CODE]`
- Two DAOs in the same email/file-attachment feature make opposite assumptions about whether the optional separate "Files" database exists — one falls back gracefully, one would throw. `[CODE]`
- `MailMergingManager` is a single 7,115-line class with on the order of 250 near-identical per-merge-code switch branches — a maintainability concern independent of correctness. `[CODE]`

### M18
- No server-side authorization on any report operation: any authenticated WCF caller can read, alter, or delete any report, or execute arbitrary C#/SQL server-side. `[CODE]`
- "Execute C#" has no real sandbox: both compiler paths accept any `imports`/`import` line unchecked, and the legacy path's default references alone include the DB layer, raw OLEDB, encryption, LDAP/AD, and WinForms. `[CODE]`
- The "RO" layer (four projects exposing a narrow DB/Encryption/WebSetting surface) looks like an abandoned sandboxing design — only one boilerplate-injected helper for one setting lookup actually calls through it. `[CODE]`
- Two unrelated, disconnected generations of `SummaryManagement` exist with zero bridge between them, one shipping non-Clockwork demo data in a production assembly. `[CODE]`
- `MonitoringLists` is fully-shaped (entity, DTO, mapper, XML serializer, dedicated setting) but has no manager, DAO, service, or caller anywhere — scaffolded down to the serialization layer and then abandoned. `[CODE]`
- The single web report-runner page re-implements its own ad hoc authentication (decrypt-and-compare a password, checked against a hard-coded group id) instead of using the app's session/permission framework. `[CODE]`
- Report parameters for the web runner travel in the URL query string, risking exposure in browser history, proxy logs, or referrer headers. `[CODE]`
- `eFunctionType`'s ~85-member legacy "LegacyOperation" tail is dispatched through one large switch with free-text, delimiter-encoded parameters — error-prone and effectively undocumented outside a one-line help string. `[CODE]`

### M19
- The real-world "batch sync takes about 4 hours" issue has a precise code explanation: the loop is hardcoded sequential despite a working 4-way-parallel alternative sitting unused in the same class, and every student costs at least one, usually two, full Reports-engine executions of its own. `[CODE]`
- All three "university connectivity" mechanisms Phase 1 identified as architecturally distinct (`FlatFileSyncUtility`, `ClockWorkBridge`, `UnivDataAccessManager`) are, in this decompile, either dead code or unreached — the live pattern is "a staff-authored report queries wherever it's configured to query." `[CODE]`
- `IUnivDataAccess.ExecuteNonQuery`/`Fill`/`ExecuteScalar` accept arbitrary caller-supplied SQL with zero query validation and zero server-side permission check, and default to Clockwork's own database. `[CODE]`
- `MergeDuplicateCoursesManager` is the most thoroughly unreached non-trivial feature found in this module: not just a UI gap but a complete absence of any WCF contract, service manager, client-manager mode, or job. `[CODE]`
- Migration's own stated scope was never fully delivered: `MigrateCourses`/`MigrateTestsAndExams` are unconditional `NotImplementedException`s, and the entire `IDataMigration` contract has no confirmed caller anywhere — no client-manager layer was even built for it, unlike every other contract in the project. `[CODE]`
- The two duplicate-course-registration cleanup operations use different, undocumented tie-break rules (latest-letter-date vs. first-row-returned) and both discard their own result type (`return null`). `[CODE]`
- `RemoveLookupCourse`'s "remove" (disable all triggers, shift dates 20 years, re-enable triggers) is a surprising implementation that bypasses whatever change-tracking logic those triggers exist to enforce. `[CODE]`
- A minor typo: `MigrateAppointments`'s duplicate-avoidance parameter is spelled `AvoidDuplicatAppointmentsEnabled`, missing the "e." `[CODE]`
- (Phase 4) `sp_DataSync_LoadCustomCourses`'s live body has drifted entirely from its name and caller's expectations — it returns a paginated People listing, not course-staging data. `[CODE: live schema export]`
- (Phase 4) The intake-to-real-account field-copy procedures compute "most recent value" but then update by `(personid, controlid)` with no `dataid` filter — a latent risk of silently overwriting more history than intended, in a path confirmed to run for every finalized intake registration. `[CODE: live schema export]`

### M20
- A job's `LastRunStatus` is not trustworthy: because every step's exceptions are swallowed before Hangfire sees them, a run can log `Error` on every individual step yet still show `Success` at the job level. `[CODE]`
- A genuinely interrupted run (worker crash/process recycle) has no terminal state at all — it just stays `Running` with no end time until the next run overwrites it. `[CODE]`
- Three fields/mechanisms (per-job `Timeout`, per-job `Impersonate` credentials, `ClockWorkDailyJob.Arguments`) are captured, persisted, and round-tripped through the API, then never actually used by the execution engine. `[CODE]`
- `IsSystemJob` has no protective effect, unlike the Reports engine's analogous `IsTechnoProReport`/`IsTechnoProGroup` — a vendor-shipped job can be edited, disabled, or deleted through the same generic API as any staff-created one. `[CODE]`
- No permission check anywhere means the DB-maintenance job type (arbitrary admin-supplied raw SQL) is reachable by any authenticated WCF caller, not just a trusted admin subset. `[CODE]`
- Two whole classes of named SQL-string constants are dead — their own DAOs re-embed the identical SQL text as local literals instead of referencing them, so each query exists twice with nothing keeping the copies in sync. `[CODE]`
- `SynchronizeServerRecurringJobs()` is fully implemented, logging-rich, self-healing code with zero callers — the same "built down to the working layer and never wired up" pattern M18 found with `MonitoringLists`. `[CODE]`
- Per-step execution logging is fire-and-forget (unawaited `Task.Run`), risking a lost final log entry on process shutdown or a fast next step. `[CODE]`
- Monthly schedules can't avoid weekends while Daily and Weekly can — a minor inconsistency in an otherwise parallel three-way class hierarchy. `[CODE]`
- The Hangfire bootstrap that would make any of this actually execute could not be located anywhere in this 255-folder decompile, even though the live database proves the scheduled work does run — meaning the bootstrap exists somewhere entirely outside this decompile. `[CODE]`

### M21
- `ClockWorkAudit`'s SMTP check hardcodes a TechnoPro-owned destination address rather than a configurable one — if ever run, it silently emails the vendor every time. `[CODE]`
- `ClockWorkAudit`'s accommodation-letter check is not a dry validation — it renders a real PDF mail-merge using a hardcoded dummy `PersonId=1` every time it runs, touching real data if that id is a real person. `[CODE]`
- `eAppointmentModifiedItemType` defines far more change-types than `AppointmentLogDAO` ever persists (5 of 11 changed-columns, 5 of ~17 flag values) — a date/time move, course change, or no-show mark is invisible to every history viewer. `[CODE]`
- `MarkedForDeletionItemDAO`'s exempt/un-exempt methods and essentially all of `MarkedForDeletionJobDAO` execute literally empty SQL command-text strings — silently "successful" no-ops, not even failing loudly. `[CODE]`
- 9 of 10 `MarkedForDeletionImplementations` type-handler classes are empty placeholder classes that don't implement their own interface — the factory's cast would throw `InvalidCastException` for any of them. `[CODE]`
- Even the one semi-complete type handler (`ExamFiles`) can only find/mark candidates for 2 of 5 rule types; the move-to-temp and permanently-delete steps are unimplemented stubs, so no code path can ever actually reclaim storage. `[CODE]`
- Two independent, un-synchronized copies of the same appointment-history SQL query exist (one WCF-reachable, one called directly in the WinForms tier) — a future fix applied to one would silently not apply to the other. `[CODE]`
- A third, richer, entirely separate appointment-history reconstruction exists alongside the two above, sharing the same tables but with no WCF contract of its own. `[CODE]`
- `AppointmentHistoryDAO`'s "who made this change" attribution is a nearest-timestamp match within a 2-second window between two tables with no foreign key — fragile under clock skew or near-simultaneous edits. `[CODE]`
- The generic `ModificationHistoryItemBase`/`ModificationHistoryItem` mechanism is used by exactly one entity out of ~1,375 in the domain model, and even that usage is never displayed in the web UI — near-dead scaffolding, not a rebuild-worthy generic audit mechanism. `[CODE]`
- Both Snapshot export mechanisms are fully built at the DAO/Core layer but have no WCF contract, UI, or job trigger anywhere — if any institution depends on cloning config between environments, that path isn't supported today. `[CODE]`

### M22
- Four independent, uncoordinated code paths write the identical `misc` table — a clear consolidation target for a rebuild. `[CODE]`
- Five total settings/config mechanisms (four real plus one misleadingly-named lookup helper) with no shared abstraction or admin surface make "where would this config value live" genuinely hard to answer without reading source. `[CODE]`
- `Group.LicensingProductName` and the server-startup "CAL" license cache are both loaded/declared but have no confirmed enforcement point — license enforcement in this codebase looks largely vestigial/decorative. `[CODE]`
- No permission check on any of this module's WCF operations (settings save/clear-cache, license import, update distribution, server-cache invalidation) extends the systemic gap already flagged for M18/M19/M20. `[CODE]`
- `CacheClusterFull`'s name promises a distributed cache cluster; the actual implementation is a single in-process `Dictionary` with no cross-instance coordination across the up-to-6 supported server instances. `[CODE]`
- Server connection info coming from the Windows registry rather than the database or a config file is an unusual, easy-to-miss deployment dependency for anyone trying to script/automate an install. `[CODE]`
- Two independent, ad hoc "second login" checks exist on top of the normal session instead of reusing the one real permission system — each is its own small, easy-to-get-wrong security surface. `[CODE]`
- The multi-access "someone else is editing" warning mechanism appears non-functional in practice because it depends on a duplex-messaging channel confirmed to have no server-side implementation at all. `[CODE]`

### M23
- `InvoiceItem.Quantity` is captured but never used in any cost calculation — both `Subtotal()` and `TotalCostWithTaxes()` return the item's own cost directly with no multiplication by quantity; a billing-correctness bug had this ever gone live. `[CODE]`
- `TaxRule`/`TaxAmount` address tax jurisdictions by bare array index with no corresponding lookup of what index N means — "multi-slot" tax calculation, not true named multi-jurisdiction tax support. `[CODE]`
- `InvoicePayment.PaymentId` is a plain `int`, not a navigation property to `Payment`, unlike every other relationship in this same small file set — an inconsistency to resolve before any rebuild. `[CODE]`
- If a rebuild wants genuine billing/invoicing, this module should be treated as a reference sketch of a plausible shape only, never exercised end-to-end — its untested assumptions (single currency, no invoice-status enum beyond open/closed-by-date, no refund/void/credit-note concept) should all be revisited, not inherited. `[INFERRED]`

## Actors and workflows summary

### M17
Actors:
- Student / Instructor — download their own generated accommodation letter from the web portal (logged in, or via a hashed external-access link); instructor can confirm having reviewed a letter.
- Accessibility-office staff — implicit recipients of most automated notification emails; the only role able to create/edit a template, and only through the WinForms desktop client.
- System/other modules — the heaviest actor: every module needing to notify someone or produce a letter/label/report calls into this module's managers rather than owning its own send logic.
- TechnoPro support (desktop client only) — the one confirmed caller of the Template library's write operations.

Workflows:
- Auto-generating and delivering a student's accommodation letter (triggered by self-registration approval, a portal view, or the unreachable batch-expiry run; ends with the letter available for download via web page or hashed link).
- Scheduled/manual batch accommodation-expiry letter run (intended: finds stale letters within configured campaign windows and emails them with the letter attached; no confirmed trigger found).
- General outbound system email (any module builds a message directly or via mail-merge, then sends through `EmailManager` → MailBee.NET → SMTP, optionally logging to the write-only history table).

### M18
Actors:
- Staff (report author) — builds/edits reports and step pipelines via a largely-missing-from-decompile WinForms report-builder UI; no server-side permission check gates this role.
- Staff (report runner) — picks and runs a report from the WinForms client or the one web admin page.
- TechnoPro (vendor) — ships its own signed, encrypted built-in reports with a verify/revert mechanism.
- Other modules, as callers — M03/M08/M13/M14/M19 each run a staff-configured report id in-process as a generic extensibility point.
- System/job — `ClockWorkServerRunReportJob` runs one report on a schedule with no interactive caller.
- Dynamic C# script author (staff) — writes arbitrary C# inside a report step with no real sandbox.

Workflows:
- Report execution with client/server step splitting (a "ping-pong" plan lets steps alternate between the WinForms client and the server tier until all steps complete, capped at 10,000 iterations).
- "Execute C#" compile-and-run (staff writes C# in a step's parameter text; compiled in-memory via CodeDom through one of two independent variants — modern or legacy — then reflection-invoked).

### M19
Actors:
- System/job — the dominant actor: a Hangfire job calls `RunBatchDataSync()` nightly; the actual student/course diff logic runs unattended.
- Student (self-registering) — indirectly triggers an immediate single-student data sync by completing any of 5 live self-registration flows.
- Staff/admin — configures which report performs each sync role via settings; has one confirmed diagnostic page.
- TechnoPro implementation staff (inferred) — the only plausible operator of the one-time-use, zero-caller `IDataMigration` contract.
- Report author (staff) — indirectly a data-sync actor, since every sync operation ultimately runs a staff-authored report.

Workflows:
- Nightly batch student/course sync (confirmed per-student, sequential: job → report → manager hand-off → per-student report round trip).
- On-demand sync at self-registration (student completes Intake/Vet/Workshop2/TutoringTutors/TutorSchedule registration → immediate SIS pull, no nightly-batch wait).
- Duplicate course detection and merge (load courses in a date range, group adjacent duplicates by key fields and overlapping dates, repoint ~24 table/column pairs to a survivor, soft-remove the rest by date-shifting 20 years) — fully built but unreached in practice.

### M20
Actors:
- System/Hangfire worker — dequeues and runs `ClockWorkServerJob` steps on their cron schedule or on-demand; no human involved once scheduled.
- IT/admin staff (intended) — would create/edit/enable/run-now/review job history through the WinForms desktop client; no such screen was found anywhere in this decompile.
- Any authenticated WCF caller — in practice can fully administer every job, including ones that execute arbitrary admin-supplied SQL, since no permission check exists.
- External OS-level actor (Windows Task Scheduler) — for `ClockWorkDailyJob` only, expected to call `RunDailyJob` once a day; the trigger piece itself is not present in the decompile.
- Other modules, as callers — M18/M19/M17 are invoked by this module's job steps, not the reverse.

Workflows:
- `ClockWorkServerJob`: scheduled or run-now execution (cron fires, or admin run-now → Hangfire batch chain runs each active step in order → execution log written per step → job row unconditionally marked Success regardless of individual step outcomes).
- `ClockWorkDailyJob`: legacy grouped run (external Windows Scheduled Task fires → runs every active task's report in a group, continuing past individual task failures → two-level logging) — now decommissioned (task-definition table empty, though extensive historical run data remains).

### M21
Actors:
- System — the only actor with a confirmed live code path: every appointment mutation in M05 automatically fires `AppointmentLog`'s write side.
- Staff (intended, not confirmed reachable) — would view appointment history (three different ways exist in code), trigger a config snapshot export/restore, define/run deletion-rule jobs, or run/review audit checks; no UI caller found for any of these.
- TechnoPro vendor support (inferred) — `ClockWorkAudit`'s SMTP check and several other checks read like a remote-support diagnostic script, not an institution-admin feature.
- Admin/DBA (would-be, unreachable) — the natural actor for Snapshot export/restore and for defining `MarkedForDeletion` rules, but no code path reaches either.

Workflows:
- `ClockWorkAudit` single-check execution (no confirmed caller for the WCF operation either; reflects into a handler class, swallows load/run failures into one Failed check).
- `AppointmentLog` write side plus its three independent, unreached readers (M05 appointment mutation → pre-change snapshot + modified/deleted-dates write → three overlapping history readers, none with a confirmed UI caller).
- Snapshot export/restore (intended flow, never observed being triggered: export to a binary file or SQL script → restore only permitted if the destination database has ≤1 person row).

### M22
Actors:
- System/server bootstrap (`ServerExecutingContext`) — resolves its own connection info, loads the CAL license, starts the expired-session and appointments-reminder timers, warms the people cache; not a human role.
- WinForms desktop client (host project absent from decompile) — the only confirmed consumer of the client-bootstrap handshake, warm-cache bundle, and settings/license editor controls.
- Admin/IT staff — the only role with any confirmed web entry point: three local-machine-only or re-authenticating diagnostic pages under `admin/settings/*`.
- Every other module's manager code — the real "actor" for the Setting/AppSetting catalog and the Adapters/Caching/DynamicCompile/FileStorage infrastructure, used as plumbing by dozens of unrelated managers.

Workflows:
- Server boot sequence (constructed → DB-reachability retry loop → `Init`: load licenses, connection info, timers, user-logon subscription, people-cache warmup).
- Setting resolution (`WebSettingManager.GetSetting`: check group cache → check setting cache → query `websettings2` → fall back to the coded attribute default → cache for 30 minutes).
- Multi-access advisory broadcast (staff A starts editing a record → broadcast over the duplex messaging channel → staff B replies if editing the same record → staff A's UI shows a warning) — likely non-functional in practice since the channel has no confirmed server-side implementation.

### M23
Actors:
- No actor interacts with this module today, because nothing exposes it.
- Staff (inferred, never confirmed) — `Invoice.WhoEntered`/`Payment.WhoCollected` are typed as the same `PersonBase` used for Clockwork staff elsewhere, suggesting a staff user would have created invoices and collected payments.
- Student or department (inferred, unconfirmed) — no field on any Invoicing entity names a payer/billed party at all.
- System/job — no scheduled job, batch process, or report step anywhere references any Invoicing type.

Workflows:
- None confirmed — there is no code path (manager implementation, DAO, WCF operation, UI page, or job) that constructs, persists, or displays an Invoice/Payment graph anywhere in this decompile. The only describable "workflow" is the pure-calculation chain that would run if something supplied data: `InvoicableItem.CostWithTaxes` → `TaxRule.Calculate` → `TaxAmount` lookups → rolled up by `Invoice.TotalAmountDue`, netted against applied payments.
