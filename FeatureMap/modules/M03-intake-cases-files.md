# M03: Intake, cases and student files

Status: done | Sources: `Common.Public/.../Entities/{ActionPlan,Cases,ConfidentialityAgreement,Data,Intake,RequiredSessionForm,StudentFiles,Legacy/ActionPlan}`,
`ClockWorkServer.Contracts/.../DTO/{ActionPlan,Cases,ConfidentialityAgreement,Data,Intake,RequiredSessionForm,StudentFiles,Legacy/ActionPlan}`,
`ClockWorkServer.Contracts/.../I{Cases,DataMaintenance,IntakeAccount,LegacyActionPlan,RequiredSessionForm,StudentConfidentialityAgreement,StudentFile,StudentFilesQueue}.cs`,
`Common.Core/.../{Cases,ConfidentialityAgreement,Data,Intake,RequiredSessionForm,StudentFiles,Legacy,AlertTrigger/AlertTriggerFunctions/AlertTriggerFunctionRequiredSessionForm.cs}`,
`Common.ICore/ICore/{Cases,ConfidentialityAgreement,Data,Intake,RequiredSessionForm,StudentFiles,Legacy}`,
`Common.DAO(.Impl)/.../{Cases,ConfidentialityAgreement,Data,Intake,RequiredSessionForm,StudentFiles,Legacy}`,
`ClockWorkServer.Common.Services.Impl/{CasesServiceManager,DataMaintenanceServiceManager,IntakeAccountServiceManager,LegacyActionPlanServiceManager,RequiredSessionFormServiceManager,StudentConfidentialityAgreementServiceManager}.cs`,
`Common.ClientManager.Core(.ICore)/.../{Cases,Data,Intake,Legacy,RequiredSessionForm,StudentFiles}`, `Common.Rest.ClientManager.Core/.../{Cases,Intake}`,
`ClockWorkWeb/.../user/Intake/*`, `ClockWorkWeb/.../user/student/{files,filesfeed,filesupload,ReqForm}.cs`,
`ClockWorkWeb/.../Areas/AlternateFormat/{Controllers/StudentConfidentialityAgreementController.cs,Infrastructure/AlternateFormatConfidentialityAgreementRequiredAttribute.cs}`,
`Common.UI.ClientManager.Web.Auth/WebAuthenticationAuthorizationWebClientManager.cs` (RequiredSessionForm interception logic),
`DynamicScreens/CustomControls/DynamicControls/{CaseDetail,CaseNewClient,PMTable}.cs`, `ClockWorkAPI/ActionPlanItem.cs`
Coverage: all operations on `ICases`, `IDataMaintenance`, `IIntakeAccount`, `IRequiredSessionForm`, `IStudentConfidentialityAgreement`, `IStudentFile`, `IStudentFilesQueue` mapped
(29 of 29); `ILegacyActionPlan` confirmed to declare **zero** operations — its one implementing class, consuming manager/DAO and WinForms client-manager proxy are all
documented below as orphaned. The real (desktop-client, non-WCF) Cases UI (`DynamicScreens.CustomControls.DynamicControls.CaseDetail`/`CaseNewClient`/`PMTable`) was
traced by direct SQL-string matching against the `infopc`/`infopcpeople` tables since it has no service-layer involvement at all.

## Purpose

This module covers three related but distinct pieces of the accommodations-office workflow: (1) **Intake** — a public,
unauthenticated web form through which a prospective student pre-registers before they have a real ClockWork account,
and the staff process that turns a pending intake entry into a real student record; (2) **Cases** — a generic
"case file" record (`infopc`/`infopcpeople`) that groups one or more people (a primary client, additional clients, and
respondents) under a title/status, used for incident/complaint-style case management rather than the day-to-day
accommodation file; and (3) **Student files** — a staff-configurable, categorized document-upload area where students
attach disability/supporting documentation to their record, with a staff-facing review queue. Two smaller pieces ride
along: a per-module **confidentiality agreement** signature gate (StudentFiles/Cases do not use it; only Alternate
Format does, see Business rules), and a **required session form** gate that can force a student to fill in a
configured dynamic-form screen before continuing to use the student web portal. `[CODE]`

## Actors and roles

- **Prospective student (unauthenticated/public)** — fills in the public intake registration form; identified only by
  name/student number/email + whatever dynamic fields the intake screen asks for, protected by a CAPTCHA. `[CODE]`
- **Staff (accommodations office)** — reviews the pending-intake queue, sets intake status/notes, converts an intake
  entry into a real student account, opens/edits case files (via the desktop client's dynamic-screen `Case` control),
  reviews the student-files upload queue, and bulk-reassigns a departing/overloaded staff member's caseload
  ("staff drop-list reassignment"). `[CODE]`
- **Admin** — same staff capabilities, plus whatever screen-level `ModifyScreen`/`ViewScreen` permissions gate the
  dynamic screens these features render on top of (no feature-specific permission beyond that was found — see
  Permissions and settings). `[INFERRED]`
- **Student (authenticated, web)** — uploads/downloads their own student files; is interrupted by the Required
  Session Form gate on the student web portal if one is pending; signs a confidentiality agreement when the gate for
  a given module (Alternate Format, in the only wired-up case found) requires it. `[CODE]`
- **System/background code** — `IntakeAccountManager.CreateRealStudentAccountFromIntakeAndRemoveIntake` triggers a
  legacy data sync and a course-registration sync as part of account creation; `MergeDuplicateStudentManager` (M01)
  calls `CaseManager.MergeCasesForTwoStudents` when two student records are merged. `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M03-001 | Public intake self-registration form | Prospective student | Unauthenticated page (`/user/Intake/register.aspx`) collecting first/last name, student number, email and a configurable dynamic-form screen (default screen 65, `Setting.INTAKE_FormNum`); optional CAPTCHA (`INTAKE_HideCaptcha`); can optionally require the student to log in first via SSO (`INTAKE_RequireStudentsToLoginFirst`) and pre-fill/lock fields from a SIS data-sync preview. | `ClockWorkWeb/.../user/Intake/user_Intake_register.cs → Page_Load/btn_submit_click` | [CODE] |
| CW-M03-002 | Block re-registration for an existing student number | System | If `INTAKE_AllowStudentToFillOutIntakeFormIfTheirStudentNumberIsAlreadyInClockWork` is off and the submitted student number already has a `PersonBase` record, the submission is rejected and the user is redirected to `NotAllowed.aspx?code=incw`. | `user_Intake_register.cs → btn_submit_click` | [CODE] |
| CW-M03-003 | Create pending intake entry + confirmation email | System | On submit, inserts a row into `people_intake`, saves the dynamic-screen answers tagged to the new pseudo-person id (`ScreenType_Intake`), and sends a mail-merge confirmation (`Setting.INTAKE_StudentConfirmation`) with the student's name/number/email merged in. | `IntakeAccountDAO.CreateNewIntakeAccount`, `user_Intake_register.cs → btn_submit_click` | [CODE] |
| CW-M03-004 | Pre-intake readiness check | System | `GetIntakeStatuses` returns `ePreIntakeStatus` per student number: `ReadyToIntake` if no matching active ClockWork person exists (or the caller can't see them, or multi-department intake is enabled), else `StudentNumberAlreadyExists`. | `IIntakeAccount.GetIntakeStatuses`, `IntakeAccountManager.GetIntakeStatuses` | [CODE] |
| CW-M03-005 | Multi-department intake routing | Staff/System | An optional setting (`SETTING_Intake_MultiDepartmentIntakeSettings`, XML) names a dynamic "department chooser" control; when enabled, a student number that already exists in ClockWork can still be intaken again (merged into the same person, see CW-M03-008) instead of being blocked, and the pending-queue view groups/filters by the selected department value. | `IntakeAccountManager.LoadPendingIntakeEntryQueueItems/GetIntakeStatuses`, `MultiDepartmentIntakeSettings` entity, `IntakeAccountDAO.LoadPendingIntakeEntryQueueItems` | [CODE] |
| CW-M03-006 | Staff pending-intake queue (no UI found) | Staff | `LoadPendingIntakeEntries`/`LoadPendingIntakeEntryQueueItems` return all active `people_intake` rows grouped by student number (merging multiple submissions for the same person), joined against `people` to flag an `existingpid` if that student number is already a real account. No consuming screen was found in the decompiled web or WinForms-API projects — see Open questions. | `IIntakeAccount.LoadPendingIntakeEntries/LoadPendingIntakeEntryQueueItems`, `IntakeAccountDAO` | [CODE]/[NEEDS-HUMAN] |
| CW-M03-007 | Intake status/note workflow tracking (no UI found) | Staff | Staff can tag one or more intake entries (by person id) with an admin-configured status (`people_intake_status`, a GUID-keyed lookup list with title/description/colour/order) and a free-text note; both are stored encrypted on `people_intake`. | `IIntakeAccount.UpdateActiveIntakeStatus/UpdateActiveIntakeNote/UpdateActiveIntakeStatusAndNote`, `IntakeAccountManager`, `IntakeAccountDAO` | [CODE]/[NEEDS-HUMAN] |
| CW-M03-008 | Convert intake entry into a real student account | Staff (no UI found) | The core intake→case pipeline step. Builds a new `PersonBase` (CoreGroup=Students) from the intake row; if the student number is new, creates it; if it already exists in ClockWork **and** multi-department intake is enabled, instead adds the new group id(s) to the existing person (a merge, not a duplicate-create). On success, triggers a legacy data sync, an intake-specific data sync (if multi-department), and a course-registration sync; marks the intake row(s) inactive; and if the intake had an email and a configured "email field" control exists (`SETTING_EmailControlID`), writes it into the student's per-student dynamic data. | `IIntakeAccount.CreateRealStudentAccountFromIntakeAndRemoveIntake`, `IntakeAccountManager.CreateRealStudentAccountFromIntakeAndRemoveIntake` | [CODE] |
| CW-M03-009 | Reject/remove intake entries | Staff (no UI found) | `RemoveIntake(student_no)` / `RemoveIntakes(personIds)` mark `people_intake` rows inactive without creating an account — used both internally (after successful conversion) and presumably for rejecting unwanted submissions. | `IIntakeAccount.RemoveIntake/RemoveIntakes`, `IntakeAccountManager/IntakeAccountDAO` | [CODE] |
| CW-M03-010 | Re-sync a converted student's data on demand | Staff (no UI found) | `SyncIntakeData(snum, removeIntakesWhenDone)` re-runs the intake-specific data sync for an already-converted student, optionally clearing the intake row afterward. | `IIntakeAccount.SyncIntakeData`, `IntakeAccountManager.SyncIntakeData` | [CODE] |
| CW-M03-011 | Intake-day shortcut routing to surveys/forms | System | On loading the registration page, if `INTAKE_SendClockWorkStudentsWithPidToFirstAvailableForm` is on and the visitor already resolves to a real student, they are redirected straight to the first of Form A/B/C they haven't yet completed instead of seeing the intake form at all. | `user_Intake_register.cs → Page_Load/IsStudentAllowedToFillInForm` | [CODE] |
| CW-M03-012 | Case record creation and editing (desktop client) | Staff | The actual, used Case UI: a WinForms dialog (`CaseDetail`) rendered as a `PMTable`-hosted custom dynamic-screen control. Creating a case inserts a new `infopc` row (case number = 2-digit year + generated id), lets staff fill in whatever dynamic fields are configured on the case screen, and sets a free-text title. This path talks to the database directly via raw ADO/OleDb (`UnivDataAdapter`) — it does **not** go through `CaseManager`/`CaseDAO`/`ICases` at all. | `DynamicScreens/CustomControls/DynamicControls/CaseDetail.cs → LoadCaseDetail/Save`, `PMTable.cs` | [CODE] |
| CW-M03-013 | Case clients/respondents management | Staff | Within the case dialog, staff add people to the case as Primary Client, Client, or Respondent (`infopcpeople.usertype`, matching `eCaseClientType`); at least one client must remain (removing the last one is blocked with a message box). | `CaseDetail.cs → AddNewClientRespondent/btn_removeSelectedClientRespondent_Click`, `CaseNewClient.cs` | [CODE] |
| CW-M03-014 | Cross-case warning when adding a person to a case | Staff | When picking a person to add as a client/respondent, the "add client" dialog looks up and lists every *other* active case that person is already part of (title, date, status, who entered it), so staff can spot a person already under an open case before adding them to a new one. | `CaseNewClient.cs → LookupCrossRefCases` | [CODE] |
| CW-M03-015 | Case status (dynamic-form-driven) | Staff | A case has no dedicated status column; "status" is whichever dynamic control on the case screen has a caption containing "status" (found by a `LIKE '%status%'` lookup against `DynamicScreenControls`/`DynamicControls`), with its value stored in `pcdata2`/looked up via `lookuplists`. | `CaseDAO.LoadCaseById/LoadCasesForDisplayForStudent`, `CaseNewClient.cs → LookupCrossRefCases` | [CODE] |
| CW-M03-016 | Case soft delete | Staff (service layer only; no UI found) | `DeleteCase` sets `infopc.isactive=0`; no hard delete exists in the service layer. | `ICases.DeleteCase`, `CaseManager/CaseDAO.DeleteCase` | [CODE] |
| CW-M03-017 | Case-linked appointments | Staff/System | Appointments carry an optional `caseid` column (`apps.caseid`); `LoadBasicAppointmentsByCase` returns all appointments tied to a given case, joined with type/group/show-as metadata. | `ICases.LoadBasicAppointmentsByCase`, `CaseDAO.LoadBasicAppointmentsByCase(Async)` | [CODE] |
| CW-M03-018 | Case list/detail via WCF (full stack, no UI consumer found) | Staff (intended) | `ICases` exposes `LoadCasesForDisplayForStudent`, `LoadCaseById`, `CreateCase`, `UpdateCase`, `DeleteCase`, `LoadBasicAppointmentsByCase` with a complete server manager/DAO and WinForms + REST client-manager implementations — but no caller was found in `ClockWorkWeb`, `ClockWorkAPI`, or `DynamicScreens` (the real desktop Case UI bypasses this entire stack, see CW-M03-012). | `ICases.cs`, `CasesClientManager.cs`, `CasesRestClientManager.cs` | [CODE]/[NEEDS-HUMAN] |
| CW-M03-019 | Case merge on duplicate-student merge | System | When two student records are merged (M01), `CaseManager.MergeCasesForTwoStudents` re-points every `infopcpeople` row from the losing person id to the surviving one, so cases follow the merged identity. | `CaseManager/CaseDAO.MergeCasesForTwoStudents`, cross-referenced from M01's `MergeDuplicateStudentManager` | [CODE] |
| CW-M03-020 | Action Plan tasks/notes on a student file — **orphaned, not reachable** | — | A generic to-do/note mechanism tied to a person (tables `studentfiletasks_task`/`studentfiletasks_note`/`studentfiletasks_completed`) with who's-responsible (`eWhoResponsible`), completion status, and staff/student notes. The manager+DAO (`LegacyActionPlanManager`/`DAO`) have real SQL and would work if called, but: the WCF contract `ILegacyActionPlan` declares **zero operations**; its WinForms client-manager implementation (`LegacyActionPlanClientManager`) throws `NotImplementedException` on every method; and the one apparent WinForms data-holder (`ClockWorkAPI.ActionPlanItem`) is never instantiated anywhere in the decompile. A second, newer-looking entity pair (`ActionTask`/`ActionTaskCompletionStatus`, DTOs + AutoMapper profiles only) has no manager, no DAO, and no service operation at all. | `ILegacyActionPlan.cs`, `LegacyActionPlanServiceManager.cs`, `LegacyActionPlanClientManager.cs`, `LegacyActionPlanManager/DAO.cs`, `ClockWorkAPI/ActionPlanItem.cs`, `Common.Core.Mappers/ActionPlan/ActionTaskMapper.cs` | [CODE] |
| CW-M03-021 | Student confidentiality agreement — sign | Student | Records a timestamped signature for a (person, module) pair into `Student_ConfidentialityAgreement`; the module tag is caller-supplied on every WCF call (any `eClockWorkModules` value), but the only wired-up web caller found passes `Alternate_Format`. | `IStudentConfidentialityAgreement.RecordSignedConfidentialityAgreement`, `StudentConfidentialityAgreementManager/DAO`, `StudentConfidentialityAgreementController.SignConfidentialityAgreement` | [CODE] |
| CW-M03-022 | Student confidentiality agreement — gate check | System | `IsConfidentialityAgreementSigningRequired(pid)` returns true unless a signed row already exists for (pid, module); wired up as an MVC `AuthorizeAttribute` (`AlternateFormatConfidentialityAgreementRequiredAttribute`) that redirects an un-signed student to the sign page and back via `returnUrl`. Only the Alternate Format area applies this attribute in the decompiled web project. | `AlternateFormatConfidentialityAgreementRequiredAttribute.cs`, `StudentConfidentialityAgreementDAO.IsConfidentialityAgreementSigningRequired` | [CODE] |
| CW-M03-023 | Confidentiality agreement text is not actually per-module | System | `GetStudentConfidentialityAgreementText` ignores the `Module` it's given and always returns `Setting.ALTERNATEFORMAT_StudentConfidentialityAgreementText` — so while *signature tracking* is genuinely per-module, the *displayed agreement text* is hard-wired to the Alternate Format setting regardless of which module calls it. | `StudentConfidentialityAgreementManager.GetStudentConfidentialityAgreementText` | [CODE] |
| CW-M03-024 | Student file categories (configured, not a table) | Admin/System | "Categories" and their fields are not database rows — they're parsed on every call from one XML setting (`STUDENTFILES_FilesToShow`) into `StudentFileCategory[]`/`StudentFileCategoryField[]`, each field pointing at a dynamic-form control id, a form type (`PerStudent` is the only real value), and a field type (`SingleFileControl` or `FileListControl`), plus an optional filename filter. | `StudentFilesCategoryManager.GetStudentFileCategories`, `StudentFileCategory/Field` entities | [CODE] |
| CW-M03-025 | Student document upload (self-service) | Student | `/user/student/filesupload.ashx` saves an uploaded file onto the one configured upload control (`Setting.STUDENTFILES_FileUploadControlId`) via the generic dynamic-file-storage engine, renames it to embed the student number, flags the student's record as having a pending review item, and sends a confirmation email (`STUDENTFILES_Email_SuccessfulUploadNotification`). | `filesupload.cs`, `StudentFilesCategoryManager.UploadStudentFile(Async)` | [CODE] |
| CW-M03-026 | Student document list/download (self-service) | Student | `/user/student/files.aspx` lists the student's own uploaded/available files by category (grouping single-file and file-list dynamic controls, applying each field's optional filename filter) and streams a file back on `?action=download&id=`. Gated by module licensing (`Group.STUDENTFILES`). | `files.cs`, `StudentFilesCategoryManager.LoadStudentFileDescriptions(Async)` | [CODE] |
| CW-M03-027 | Staff student-files review queue (no UI found) | Staff | `LoadStudentFilesQueueItems` returns, per student, every uploaded file with a status (from a configurable lookup list tied to the upload control's `setting1`) plus student/staff comments; can filter out students whose files are all "closed" and restrict by a start date. Staff update an item's status/comments via `UpdateStudentFilesQueueStudentItem`, which also flips the student's "has pending upload" flag off once every item for them is closed. No staff-facing screen was found in the decompiled web project. | `IStudentFilesQueue.LoadStudentFilesQueueItems/UpdateStudentFilesQueueStudentItem`, `StudentFilesQueueManager/DAO` | [CODE]/[NEEDS-HUMAN] |
| CW-M03-028 | Student-file status convention ("[closed]" suffix) | System | File status options come from a lookup-list group tied to the upload control; whichever lookup text ends with the literal suffix `[closed]` (per `StudentFileStatusTypeAttribute`) is treated as `eStudentFileStatusType.Closed`, everything else defaults to `Open` — a string-convention state machine, not a dedicated status column. | `StudentFilesQueueDAO.GetStatusTypeFromStatusString`, `eStudentFileStatusType`/`StudentFileStatusTypeAttribute` | [CODE] |
| CW-M03-029 | Required Session Form gate (recurring, per-session) | Student (web) | Not an intake/orientation one-time gate: on (re)checking every ~10 minutes per web session, if `REQUIREDSESSIONFORM_RequiredFormsEnabled` is on and the logged-in person is a student, every enabled rule in `REQUIREDSESSIONFORM_RequiredFormInfos` is checked against whether a `PerDateEntry` already exists for that rule's screen for the *current session* (date-scoped, via `SessionManager.GetSession(now)`); the first missing one forces a redirect to `/user/student/ReqForm.aspx` before the student can reach any other (non-exempt) page, and back to their original destination after submitting. | `WebAuthenticationAuthorizationWebClientManager.GetRequiredSessionFormForStudentToFillIn`, `ReqForm.cs`, `RequiredSessionFormManager.LoadInfoPmIdForCurrentSession/ForSession` | [CODE] |
| CW-M03-030 | Required Session Form as an Alert Trigger condition | Staff/System | The same "is this session's form filled in" check also exists as a reusable Alert Trigger function (`AlertTriggerFunctionRequiredSessionForm`, part of M09's alert engine): it can raise a staff-visible/system alert per student, and each rule carries its own `DontAllowAppointmentBooking` flag that, if set, is intended to block appointment booking rather than merely warn. | `AlertTriggerFunctionRequiredSessionForm.cs → CheckForTriggerAlerts` | [CODE] |
| CW-M03-031 | Required Session Form per-rule completion email | Student | On submitting the gate form, if the matched rule has an `EmailTemplate` marked active, a mail-merge email (with the form title/name merged in) is sent to the student. | `ReqForm.cs → btn_submit_Click` | [CODE] |
| CW-M03-032 | Staff drop-list ("caseload") bulk reassignment (no UI found) | Admin | Finds every student whose configured "staff drop-list" dynamic field (e.g. an assigned-counsellor dropdown, `maininfops.controlvalue`) points at a given staff person, then bulk-updates all of them to a different staff person in one `UPDATE`. This is the feature Phase 1 flagged as better-fitting M03 than generic M22 — confirmed: it is specifically about reassigning a student caseload/case-ownership field, matching the WinForms `DynamicControlWrapper_StaffDropList` control type used to build such fields on dynamic screens. | `IDataMaintenance.LoadAssignmentsForStaffDropList/ReassignStaffDropList`, `DataMaintenanceManager/DAO`, `DynamicScreens/DynamicControlWrappers/DynamicControlWrapper_StaffDropList.cs` | [CODE]/[NEEDS-HUMAN] (no UI consumer found) |

## Business rules

1. A new intake submission for a student number that already exists in ClockWork is rejected outright unless
   `INTAKE_AllowStudentToFillOutIntakeFormIfTheirStudentNumberIsAlreadyInClockWork` is on. `[CODE]` (`user_Intake_register.cs`)
2. Converting an intake entry to a real account only *creates* a new person when the student number doesn't already
   exist; if it does exist, the only way the conversion proceeds at all is if multi-department intake is enabled, in
   which case the "new" account creation becomes an add-groups-to-existing-person operation instead. Without
   multi-department intake enabled, a pre-existing student number always yields
   `FailedStudentNumberAlreadyExistsInClockWork`. `[CODE]` (`IntakeAccountManager.CreateRealStudentAccountFromIntakeAndRemoveIntake`)
3. Every newly intaken account is implicitly added to group id `1` (`gids.Add(1)` if not already present) regardless
   of which groups were explicitly requested. `[CODE]` (same method)
4. Intake conversion always attempts a legacy data sync and a course-registration sync; a failure in either is logged
   as a warning but does **not** abort account creation or roll back the new person record — the account is created
   even if the sync fails. `[CODE]` (same method, `try/catch` around the sync calls only)
5. An intake's email is only copied onto the new/merged student record if a dynamic-field control is configured via
   `SETTING_EmailControlID` — otherwise the intake's email is simply discarded once the `people_intake` row is marked
   inactive. `[CODE]` (same method)
6. A case must always have at least one client; the desktop UI blocks removing the last remaining client/respondent
   row from a case. `[CODE]` (`CaseDetail.cs → btn_removeSelectedClientRespondent_Click`)
7. A case's "status" is not a dedicated column — it is resolved at read time by finding whichever dynamic control on
   the case's configured screen has a caption containing the word "status", so renaming/removing that control on the
   screen silently changes or breaks status display/lookup for every case. `[CODE]` (`CaseDAO.LoadCaseById`,
   `CaseNewClient.LookupCrossRefCases`)
8. Deleting a case is always a soft delete (`isactive=0`) at the service-layer (`ICases`); the desktop `CaseDetail`
   dialog has no delete action at all, only client/respondent removal and save. `[CODE]`
9. A student document's review status is derived from a string-matching convention: any configured status option
   whose display text ends with the literal substring `[closed]` is treated as closed; everything else, including an
   unrecognized or missing status, defaults to `Open`. `[CODE]` (`StudentFilesQueueDAO.GetStatusTypeFromStatusString`)
10. The student-files "has a pending upload" flag on a student's record is recomputed every time staff save queue
    changes: it is set to true if *any* remaining file item for that student is not `Closed`, and false otherwise —
    i.e., it tracks "does this student have at least one open file", not a per-file flag. `[CODE]`
    (`StudentFilesQueueManager.UpdateStudentFilesQueueStudentItem(Async)`)
11. The Required Session Form gate only applies to students (`CoreGroup=Students` or member of group 1), never to
    staff/instructors/other roles, and only if `REQUIREDSESSIONFORM_RequiredFormsEnabled` is on; the result is cached
    in the ASP.NET session for 10 minutes before being re-checked. `[CODE]`
    (`WebAuthenticationAuthorizationWebClientManager.GetRequiredSessionFormForStudentToFillIn`)
12. A page can opt itself out of the Required Session Form gate (`ExemptThisPageFromRequiredSessionFormCheck`) — the
    gate's own target page (`ReqForm.aspx`) does this to avoid an infinite redirect loop. `[CODE]`
13. The confidentiality-agreement "is signing required" check and the "record signed" write are both scoped to a
    caller-supplied `eClockWorkModules` value, so in principle a student could need to sign separately per module —
    but the agreement *text itself* is not module-scoped (see CW-M03-023), and only Alternate Format was found
    actually enforcing the gate. `[CODE]`
14. Staff drop-list reassignment is a blind bulk `UPDATE`: it does not validate that the "new" staff person id is
    actually a staff member, is active, or is different from the old one, and performs no audit/logging of which
    students were moved beyond a single try/catch around the whole operation. `[CODE]` (`DataMaintenanceDAO.ReassignStaffDropList`)
15. **Intake conversion and pre-fill are exposed as configurable Reports-engine (M18) "Report Functions", not a
    fixed page flow.** `DataSyncIntakeData` and `LoadOnlineIntakeData`
    (`Common.Core/.../Reports/ReportFunctionExecutions/`) both implement `IReportFunctionExecute` — the plugin
    interface a staff-defined custom Report (M18) can attach to a column/button so that running the report (or
    clicking its action) executes server logic per matched row. `DataSyncIntakeData` takes the first row's
    `student_no` and calls `DataSyncInfoManager.DataSyncIntakeData` (→ `sp_intake_dataSyncIntakeData`, see rule 16);
    `LoadOnlineIntakeData` calls `LoadOnlineIntakeFormDataAndMergeWithExternalData` (→ stored proc
    `LoadIntakeData`, which reads view `intakedata2`) to pull back a student's previously-submitted intake
    answers. This is the most likely real answer to "where does staff actually process the pending-intake
    queue" (Open question 1): **a staff-configured custom Report with one of these functions attached**, not a
    dedicated screen — still `[NEEDS-HUMAN]` to confirm which report, if any, is actually wired this way at
    UVic, but it materially narrows the search from "screen not found anywhere" to "look in the Reports
    module's saved report definitions." `[CODE]` (`DataSyncIntakeData.cs`, `LoadOnlineIntakeData.cs`,
    `DataSyncInfoDAO.cs`)
16. **The intake→student data copy is a cursor-driven, per-field upsert, not a bulk copy, and auto-stamps a
    "date added" field once.** `sp_intake_dataSyncIntakeData` finds the most recently-added active
    `people_intake` row for the student number, then for each of the four intake value tables
    (`maininfoIntake`/`otherinfoIntake`/`datetimeinfoIntake`/`imageinfoIntake`) cursors through every row
    (optionally filtered to one screen's controls) and calls a matching `sp_DataSync_dataSyncIntakeData_*_InsertOrUpdate`
    helper proc to insert-or-update the equivalent `*infops` (per-student) row — existing per-student data for
    the same control is overwritten, but nothing already in `*infops` that has no intake counterpart is ever
    deleted. If a dynamic control literally named `DATEADDED` exists on the system, and the student doesn't
    already have a date-time value for it, the proc also stamps it from the intake row's own `dateadded` — but
    only once (it checks for an existing value first). Finally, if `@deleteintakeentry=1` (the default), the
    `people_intake` row(s) for that student number are marked `isactive=0`. `[CODE]` (`sp_intake_dataSyncIntakeData`)
17. **"Assigned counsellor/advisor" (cited elsewhere as `common.assignedcounsellorpid`, see M04) and the
    "staff drop-list" field reassigned by CW-M03-032 are confirmed to be the exact same dynamic-forms control.**
    The `common` view (itself confirmed to be a **view**, not a table — see Entity<->table mapping) resolves
    `assignedcounsellorpid`/`assignedcounsellorfirst`/`assignedcounsellorlast` by joining `maininfops` on
    whichever `ControlID` is configured via `SettingsGroups` row `settingcode=99671`. `sp_studentfiles_getfilesqueue`
    (CW-M03-027) independently resolves its own "assigned counsellor" display columns the same way, using the
    identical `settingcode=99671` lookup. `DataMaintenanceDAO.LoadAssignmentsForStaffDropList`/
    `ReassignStaffDropList` (CW-M03-032) operate on that same `maininfops` control by a configured control id.
    In other words, "staff drop-list field", "assigned counsellor", and "assigned advisor" are three names in
    the code/docs for **one** per-student dynamic control. `[CODE]` (`dbo.common` view definition,
    `sp_studentfiles_getfilesqueue`)
18. **The staff student-files review queue has real, live SQL plumbing that no decompiled caller invokes.**
    `sp_studentfiles_getfilesqueue`/`sp_studentfiles_getfilesqueue_bystudent` are fully-formed stored procedures
    (filter by open/closed, a start date, join in the student's email and assigned-counsellor display columns
    via the same setting-driven control lookups as rule 17) but a repository-wide search found **zero**
    references to either name anywhere in the decompiled C#. Combined with `OtherInfoPsFileUpload` (the
    "has a pending item" flag table the queue is keyed from) having exactly **one row in its entire live
    history**, this is consistent with either a desktop-client-only screen outside this decompile, or a feature
    that was built and deployed at the database level but has seen at most minimal real staff use — refines but
    does not fully resolve Open question 2. `[CODE]`

## Data model

Field lists are representative, not exhaustive — see source for full shape.

| Entity | Domain | Key fields | Notes |
|---|---|---|---|
| `IntakeEntry` / `IntakeEntryQueueItem` | Intake | PersonIds[], FirstName, LastName, StudentNumber, Email, Ip, DateAdded, Status(`IntakeStatus`), Note, ExistingClockWorkStudentPersonId | One row per **grouped** student number (multiple submissions merged); `IntakeEntryQueueItem` adds the selected-department value/title for multi-department intake. |
| `IntakePerson` | Intake | FirstName, MiddleName, LastName, StudentNumber, Email | Lightweight read of a single pending intake row by student number. |
| `IntakeUserAccount` | Intake | PersonId(=pseudo id on create), FirstName, MiddleName, LastName, StudentNumber, Email, IpAddress | The write-model for creating a new `people_intake` row. |
| `IntakeStatus` | Intake | IntakeStatusId(Guid), Title, Description, BackgroundColor, IsInactive, OrderNum | Admin-configurable workflow-tracking lookup (`people_intake_status`) — distinct from `ePreIntakeStatus`. |
| `MultiDepartmentIntakeSettings` | Intake | IsEnabled, DepartmentChooserControlId, LookupIdToUserGroupMapping | Deserialized from one XML setting value. |
| `CreateRealStudentAccountFromIntakeResult` | Intake | PersonId, Status(`eCreateRealStudentAccountFromIntakeStatus`) | Return value of the conversion step. |
| `CaseBase` / `Case` / `CaseForDisplay` | Cases | InfoPcId, CaseNumber, Title, DateEntered, WhoEntered, Status, Clients / DynamicFormDataSummary | `Case` carries full `Clients`; `CaseForDisplay` carries a dynamic-form data summary for list views instead. |
| `CaseClient` | Cases | Client(`PersonBase`), ClientType(`eCaseClientType`) | One row per person attached to a case. |
| `ActionTask` / `ActionTaskCompletionStatus` | ActionPlan | TaskId, WhoResponsible(`eWhoResponsible`), Student, DateAdded, LastDateModified, WhoAdded, WhoLastModified, Description, StaffNotes, StudentNotes, OrderNum, CompletionStatus | **Orphaned** — DTOs/mapper exist, no manager/DAO/service operation uses them (see CW-M03-020). |
| `ActionPlanNote` / `ActionPlanTask` (Legacy) | Legacy.ActionPlan | NoteId/TaskId, PersonId, WhoAdded/WhoLastModified, NoteGroup/Group, Description, StaffNotes, StudentNotes, CompletedId, OrderNum, DateAdded | Backed by real tables (`studentfiletasks_note`/`_task`/`_completed`) but **unreachable** — see CW-M03-020. |
| `StudentConfidentialityAgreement` | ConfidentialityAgreement | StudentConfidentialityAgreementId, SignedOn, Student, ModuleName(`eClockWorkModules`) | One row per (person, module) signature. |
| `StaffDropListAssignment` / `ReassignStaffDropListResult` | Data | DataId, Student(`BasicPerson`) / ErrorMessage, WasSuccessful | `StaffDropListAssignment` = one student currently assigned to the queried staff member via a configured dynamic field. |
| `StudentFileCategory` / `StudentFileCategoryField` | StudentFiles | Title(=Id), Fields[], IsDisabled / ControlId, FormType(`eStudentFileCategoryFormType`), FieldType(`eStudentFileCategoryFieldType`), NoteColumns[], FilenameFilter | Parsed from XML setting, not a table. |
| `StudentFilesQueueStudentItem` / `StudentFilesQueueFileItem` | StudentFiles | PersonId, Name/Email/Counsellor fields, FileItems[] / FileId, Status(`StudentFilesStatus`), StudentComment, StaffComment, DateAdded, FileName, WasModified | The staff queue read/write model; file items are packed into a single delimited string column (`otherinfops.controlvalue`), not individual rows. |
| `StudentFilesLookupStatus` / `StudentFilesStatus` | StudentFiles | Title, StatusType(`eStudentFileStatusType`) | Status option metadata vs. a specific file's current status. |
| `RequiredSessionFormItem` | RequiredSessionForm | RequiredSessionFormItemId, ScreenNum, Title, Disabled, Intro, EmailTemplate(`TPMailMessage`), OrderNum, Name | One admin-configured rule; all rules for the system live in one XML setting (`REQUIREDSESSIONFORM_RequiredFormInfos`). |

### ER diagram

**Confirmed against the live database** (Phase 4 step 3 — see `FeatureMap/data-model/db-export/`). Every table
below is real; relationships are drawn as a declared FK (`--`) where `02-foreign-keys.csv` actually has one,
or as a dotted naming-convention-only link (`..`) where the code joins tables with no declared constraint —
confirmed to be the dominant pattern here, same as the rest of ClockWork. `[CODE]`

```mermaid
erDiagram
    PEOPLE_INTAKE }o..|| PEOPLE_INTAKE_STATUS : "IntakeStatusId (naming convention only - no FK declared)"
    PEOPLE_INTAKE ..|| PEOPLE : "same student_no once converted (no FK - personid here is a pre-account pseudo-id)"
    PEOPLE_INTAKE ||..o{ INTAKE_DYNAMIC_VALUES : "personid (convention only - zero FKs on any *Intake value table)"
    INTAKE_DYNAMIC_VALUES }o..|| DYNAMICCONTROLS : "controlid (decoded by view intakedata2 or perintakedata2 - two parallel views, see Pain points)"

    INFOPC ||--o{ INFOPCPEOPLE : "FK_infopcpeople_infopc_Personid (infopcpeople.infopcid -> infopc.personid)"
    INFOPCPEOPLE }o--|| PEOPLE : "FK_infopcpeople_people_Personid"
    INFOPC ||--o{ CASE_DYNAMIC_VALUES : "FK on Main/Other/DateTimeInfoPC personid; ImageInfoPC has NO such FK (inconsistent)"
    CASE_DYNAMIC_VALUES }o..|| DYNAMICCONTROLS : "controlid (decoded by view pcdata2, incl. the 'status' caption lookup, CW-M03-015)"
    INFOPC ||--o{ APPS : "apps.caseid (no declared FK)"

    STUDENT_CONFIDENTIALITYAGREEMENT }o--|| PEOPLE : "declared FK, ON DELETE CASCADE - table has 0 rows live"

    STUDENTFILETASKS_TASK }o--|| STUDENTFILETASKS_COMPLETED : "FK_task_completed"
    STUDENTFILETASKS_TASK }o..|| PEOPLE : "personid, convention only (nullable) - table has 0 rows live"
    STUDENTFILETASKS_NOTE }o..|| PEOPLE : "personid, convention only (nullable) - table has 0 rows live"

    OTHERINFOPSFILEUPLOAD }o..|| PEOPLE : "FK_PersonId - column name implies a FK, none is actually declared"
    OTHERINFOPSFILEUPLOAD ||..o{ OTHERINFOPS : "same PersonID + a setting-chosen ControlID (the upload control) - convention only"
    MAININFOPS }o--|| PEOPLE : "FK_MainInfoPS_People - staff drop-list / 'assigned counsellor' field, settingcode=99671 (CW-M03-032; same field backs the common view's assignedcounsellorpid, see Business rules)"
    OTHERINFOPS }o..|| PEOPLE : "PersonID, convention only (unlike MainInfoPS, OtherInfoPS has NO declared FK to People)"

    PEOPLE_INTAKE {
        int personid "PK, identity"
        string firstname "varbinary(8000), encrypted"
        string lastname "varbinary(8000), encrypted"
        string student_no "varbinary(8000), encrypted"
        string email "varbinary(8000), encrypted"
        bool isactive
        string ip "varchar(255)"
        datetime dateadded
        guid IntakeStatusId "nullable, no FK"
        string note "varbinary(max), encrypted"
        guid IntakeUniqueId "default newid(); zero references found anywhere in the decompiled C#"
    }
    PEOPLE_INTAKE_STATUS {
        guid IntakeStatusId "PK, default newid()"
        string Title "varchar(255)"
        string Description "varchar(max)"
        int BackgroundColor "nullable"
        bool IsInActive
        int OrderNum
    }
    INTAKE_DYNAMIC_VALUES {
        int DataID "PK identity; one of maininfoIntake/otherinfoIntake/datetimeinfoIntake/imageinfoIntake"
        int personid "the intake pseudo-personid, not people.personid"
        int controlid
        variant controlvalue "int/varbinary/datetime/varbinary+metadata depending on flavour"
    }
    INFOPC {
        int personid "PK, identity = InfoPcId"
        string student_no "varbinary(8000), encrypted = CaseNumber"
        datetime dateentered "default getdate()"
        int whoentered
        string description "text"
        string title "varchar(8000)"
        bool isactive "default 1"
    }
    INFOPCPEOPLE {
        int infopcid "PK (composite), FK -> INFOPC.personid"
        int personid "PK (composite), FK -> PEOPLE.PersonID"
        int usertype "eCaseClientType, default 0"
    }
    CASE_DYNAMIC_VALUES {
        int DataID "PK identity; one of MainInfoPC/OtherInfoPC/DateTimeInfoPC/ImageInfoPC"
        int personid "= infopc.personid"
        int controlid
        variant controlvalue
        int screennum "default 0"
    }
    STUDENT_CONFIDENTIALITYAGREEMENT {
        int StudentConfidentialityAgreementId "PK, identity"
        int PersonId "FK -> PEOPLE, ON DELETE CASCADE"
        datetime SignedConfidentialityAgreementOn "default getdate()"
        string ModuleName "varchar(500)"
    }
    STUDENTFILETASKS_TASK {
        int taskid "PK, identity"
        int personid "nullable, convention only"
        int whoresponsiblecode "nullable"
        int completedid "FK -> STUDENTFILETASKS_COMPLETED"
        string staffnotes "image"
        string studentnotes "image"
    }
    STUDENTFILETASKS_NOTE {
        int noteid "PK, identity"
        int personid "nullable, convention only"
        string staffnotes "image"
    }
    STUDENTFILETASKS_COMPLETED {
        int completedid "PK, identity"
        string title "varchar(5000)"
        bool meanscomplete
    }
    OTHERINFOPSFILEUPLOAD {
        int OtherInfoPsFileUploadId "PK, identity"
        int FK_PersonId "name implies a FK - none is actually declared"
        bool IsAtLeastOneFileStatusOpen
        datetime LastUpdated
    }
```

Notes on what changed vs. the pre-DB-export version of this diagram: `pcdata2` turned out to be a **view**, not
a base table — it decodes the four real per-case value tables (`MainInfoPC`/`OtherInfoPC`/`DateTimeInfoPC`/
`ImageInfoPC`, grouped above as `CASE_DYNAMIC_VALUES`) joined to `dynamiccontrols`/`lookuplists`, exactly
mirroring the generic per-type "decode" view pattern M16 documents for every other dynamic-form type — this one
is just the Case-specific (`infopc`) instance of it. `[CODE]` Same story for Intake: `maininfoIntake`/
`otherinfoIntake`/`datetimeinfoIntake`/`imageinfoIntake` (`INTAKE_DYNAMIC_VALUES` above) are decoded by **two**
views, `intakedata2` and `perintakedata2` — see Pain points for why that's two, not one. `[CODE]`

### Entity <-> table mapping

Entities/DTOs from `01-domain-inventory.md` (domains `ActionPlan`, `Cases`, `ConfidentialityAgreement`,
`Data`, `Intake`, `RequiredSessionForm`, `StudentFiles`) against their real live table(s)/view(s), confirmed
against the DB export: `[CODE]`

| Entity / DTO | Domain | Live table(s) / view(s) | Notes |
|---|---|---|---|
| `IntakeEntry`/`IntakeEntryQueueItem`/`IntakePerson`/`IntakeUserAccount` | Intake | `people_intake` | Grouped-by-student_no read vs. single-row write — same table either way. |
| `IntakeStatus` | Intake | `people_intake_status` | 4 rows configured live — see Open questions. Linked from `people_intake.IntakeStatusId` by convention only, no FK. |
| *(intake dynamic-form answers)* | Intake | `maininfoIntake`/`otherinfoIntake`/`datetimeinfoIntake`/`imageinfoIntake`, decoded by view `perintakedata2` (used by `IntakeAccountDAO`) **or** view `intakedata2` (used only by proc `LoadIntakeData`) | Two parallel read-paths for the same data — see Pain points. |
| `MultiDepartmentIntakeSettings` | Intake | *(none — XML setting value, not a table)* | `SETTING_Intake_MultiDepartmentIntakeSettings`. |
| `CreateRealStudentAccountFromIntakeResult` | Intake | *(no dedicated table — return value only)* | Writes land on `people`/`peoplegroups` (M01) + `people_intake.isactive`. |
| `CaseBase`/`Case`/`CaseForDisplay` | Cases | `infopc` | `personid` column is actually the case's own identity (`InfoPcId`). |
| `CaseClient` | Cases | `infopcpeople` | Composite PK `(infopcid, personid)` — a person can appear at most once per case. |
| *(case "status"/dynamic fields)* | Cases | `MainInfoPC`/`OtherInfoPC`/`DateTimeInfoPC`/`ImageInfoPC`, decoded by view `pcdata2` | FK-backed to `infopc.personid` for Main/Other/DateTime; **not** for Image (schema inconsistency). |
| `ActionTask`/`ActionTaskCompletionStatus` | ActionPlan | *(no live table — orphaned DTO pair, see CW-M03-020)* | Confirmed: the tables that would back a *newer* Action Plan model don't exist separately from the Legacy ones below. |
| `ActionPlanNote`/`ActionPlanTask` (Legacy) | Legacy.ActionPlan | `StudentFileTasks_note`/`StudentFileTasks_task` (+ `StudentFileTasks_completed` lookup) | **0 rows in `_note` and `_task` live** — confirms dead in data, not just in code (see Open questions). |
| `StudentConfidentialityAgreement` | ConfidentialityAgreement | `Student_ConfidentialityAgreement` | **0 rows live** — see Open questions. |
| `StaffDropListAssignment`/`ReassignStaffDropListResult` | Data | `MainInfoPS` (one dynamic control, chosen by `SettingsGroups` row with `settingcode=99671`) | Same control backs the `common` view's `assignedcounsellorpid`/`assignedcounsellorfirst`/`assignedcounsellorlast` — see Business rules. |
| `StudentFileCategory`/`StudentFileCategoryField` | StudentFiles | *(none — XML setting `STUDENTFILES_FilesToShow`, not a table)* | |
| `StudentFilesQueueStudentItem`/`StudentFilesQueueFileItem` | StudentFiles | `OtherInfoPS` (packed value) + `OtherInfoPsFileUpload` (open/closed flag + last-updated) | `OtherInfoPsFileUpload` has exactly **1 row, ever** (last touched 2024-03-25) — see Open questions. |
| `StudentFilesLookupStatus`/`StudentFilesStatus` | StudentFiles | *(derived from `lookuplists`, no dedicated table)* | Shared generic lookup-list mechanism, see M16/M02. |
| `RequiredSessionFormItem` | RequiredSessionForm | *(none — XML setting `REQUIREDSESSIONFORM_RequiredFormInfos`, not a table)* | Completion is recorded generically via `PerDateEntry`/`infopm` (M16's per-date dynamic-form family), not an M03-specific table. |

## Statuses and state machines

### `eWhoResponsible` (ActionPlan — orphaned feature)
Unknown · AssignedToStudent · AssignedToStaff · AssignedToStudentAndStaff `[CODE]`

### `eCaseClientType`
PrimaryClient(0) · Client(1) · Respondent(2) `[CODE]`

### `ePreIntakeStatus`
Unknown · ReadyToIntake · StudentNumberAlreadyExists `[CODE]`

### `eCreateRealStudentAccountFromIntakeStatus`
Unknown · SuccessfullyCreatedStudentAccount · FailedUnknown · FailedStudentNumberAlreadyExistsInClockWork `[CODE]`

### `eStudentFileStatusType`
Unknown · Open · Closed (matched by a configurable lookup-text suffix, literal `[closed]`) `[CODE]`

### `eStudentFileCategoryFormType`
Unknown · PerStudent (the only value actually produced anywhere) `[CODE]`

### `eStudentFileCategoryFieldType`
Unknown · SingleFileControl · FileListControl `[CODE]`

### `eClockWorkModules` (used as the ConfidentialityAgreement module tag)
Unknown · ClockWork · Testbooking · Notetaking · Service_Providers · Alternate_Format · Inventory_System `[CODE]`

### Intake → case/account pipeline

```mermaid
stateDiagram-v2
    [*] --> PendingIntake : public register.aspx submit (CW-M03-001/003)
    PendingIntake --> PendingIntake : staff sets IntakeStatus/Note (CW-M03-007, no UI found)
    PendingIntake --> Rejected : RemoveIntake/RemoveIntakes (CW-M03-009)
    PendingIntake --> RealStudentAccount : CreateRealStudentAccountFromIntakeAndRemoveIntake succeeds (CW-M03-008)
    PendingIntake --> PendingIntake : conversion fails (FailedUnknown / FailedStudentNumberAlreadyExistsInClockWork) - row stays active
    RealStudentAccount --> [*] : people_intake row marked isactive=0
    Rejected --> [*]
```

### Student files queue (per uploaded file item)

```mermaid
stateDiagram-v2
    [*] --> Open : student uploads file (CW-M03-025)
    Open --> Open : staff adds/edits StaffComment, status unchanged
    Open --> Closed : staff sets a status whose lookup text ends in "[closed]" (CW-M03-027/028)
    Closed --> Open : staff changes status back to a non-"[closed]" option
    Closed --> [*] : file remains in otherinfops; "closed" items excluded from default queue view
```

### Required Session Form gate (per student web session)

```mermaid
stateDiagram-v2
    [*] --> Checked_NoFormDue : REQUIREDSESSIONFORM_RequiredFormsEnabled off, or caller not a student, or all rules satisfied for current session
    [*] --> FormDue : an enabled rule has no PerDateEntry for the student's current session (CW-M03-029)
    FormDue --> FormDue : student navigates elsewhere - redirected back to ReqForm.aspx
    FormDue --> Checked_NoFormDue : student submits ReqForm.aspx (PerDateEntry created, optional email sent CW-M03-031)
    Checked_NoFormDue --> FormDue : >10 min elapsed and a different/new rule now applies
```

## Workflows

### Intake self-registration → staff conversion to a real account

```mermaid
sequenceDiagram
    actor S as Prospective student
    participant Reg as user_Intake_register.aspx
    participant IAM as IntakeAccountManager (server)
    actor Staff as Staff (mechanism not found in decompile)
    participant Conv as CreateRealStudentAccountFromIntakeAndRemoveIntake

    S->>Reg: fill name/student#/email + dynamic fields, pass CAPTCHA
    Reg->>IAM: CreateNewIntakeAccount
    IAM-->>Reg: new people_intake row (pseudo pid)
    Reg->>Reg: save dynamic-screen data tagged to pseudo pid
    Reg->>S: confirmation email (INTAKE_StudentConfirmation)
    Note over Staff: LoadPendingIntakeEntries / UpdateActiveIntakeStatus /<br/>CreateRealStudentAccountFromIntakeAndRemoveIntake all exist<br/>server-side but no calling UI was found - NEEDS-HUMAN
    Staff->>Conv: (assumed) reviews queue, triggers conversion
    Conv->>Conv: create or merge-into-existing PersonBase
    Conv->>Conv: legacy data sync + course sync (best-effort)
    Conv->>Conv: RemoveIntake (mark people_intake inactive)
    Conv-->>Staff: SuccessfullyCreatedStudentAccount / Failed*
```

### Required Session Form interstitial

```mermaid
sequenceDiagram
    actor St as Student
    participant Master as UserMasterR (master page)
    participant WAM as WebAuthenticationAuthorizationWebClientManager
    participant Req as ReqForm.aspx

    St->>Master: request any student-portal page
    Master->>WAM: GetRequiredSessionFormForStudentToFillIn(pid)
    WAM->>WAM: check session cache (10 min) / else query enabled rules vs PerDateEntry for current session
    alt a rule's screen has no entry for this session
        WAM-->>Master: RequiredSessionFormItem
        Master->>St: redirect to ReqForm.aspx (original URL remembered)
        St->>Req: fill in dynamic form, submit
        Req->>Req: CreatePerDateEntry + SaveDynamicData (ScreenType_PerDate)
        Req->>St: optional mail-merge email (rule's EmailTemplate)
        Req->>St: redirect back to original destination
    else no rule pending
        WAM-->>Master: null
        Master->>St: page loads normally
    end
```

## Notifications and documents

- **Intake confirmation email** — `Setting.INTAKE_StudentConfirmation`, mail-merge with email/firstname/lastname/student_no/from/signature; sent on successful public intake submission. `[CODE]` (`user_Intake_register.cs`)
- **Student-file upload success email** — `Setting.STUDENTFILES_Email_SuccessfulUploadNotification`, merged with filename/comment; sent on successful self-service upload. `[CODE]` (`filesupload.cs`)
- **Required Session Form completion email** — per-rule `RequiredSessionFormItem.EmailTemplate` (a `TPMailMessage`), sent only if that template `IsActive`; merged with the rule's title/name. `[CODE]` (`ReqForm.cs`)
- **Instructor/staff notification of intake queue** — not found; no email was located that notifies staff a new intake entry is waiting for review. `[NEEDS-HUMAN]`
- **Confidentiality agreement** — no email found; it's a web page the student must view and click through, not a document that's sent. `[CODE]`

## Permissions and settings

**Permissions**: no feature-specific `UserPermissionEnum` value was found for Cases, Intake, StudentFiles, or staff
drop-list reassignment. Student-facing pages are gated by generic authentication/role attributes
(`[ClockWorkRegisteredStudentRequired]`, `[AlternateFormatAccommodationRequired]`,
`[AlternateFormatConfidentialityAgreementRequired]` on the Alternate Format controllers that happen to touch
`StudentFiles`/`ConfidentialityAgreement`). Staff-side screens for Cases/Intake-queue/StudentFiles-queue/drop-list
reassignment were not found in the decompiled web project at all, so whatever permission gates them could not be
confirmed — most likely the generic screen-level `ViewScreen`/`ModifyScreen` check (per M01) if they are dynamic
screens, or a desktop-client-only permission not visible in this decompile. `[CODE]`/`[NEEDS-HUMAN]`

**Settings**:

| Key | Effect |
|---|---|
| `INTAKE_FormNum` | Dynamic screen number shown on the public intake form (default 65 if unset). |
| `INTAKE_RequireStudentsToLoginFirst` | Forces SSO login before showing the intake form. |
| `INTAKE_SendClockWorkStudentsWithPidToFirstAvailableForm` | Redirects an already-resolved student straight to Form A/B/C instead of the intake form. |
| `INTAKE_AllowStudentToFillOutIntakeFormIfTheirStudentNumberIsAlreadyInClockWork` | Allows/blocks re-submission for a student number that already exists. |
| `INTAKE_HideCaptcha` | Hides the CAPTCHA control on the public form. |
| `INTAKE_RegistrationInstructions` | Free-text instructions shown on the form. |
| `INTAKE_EmailCid` | Dynamic control id to use as the email field instead of the built-in textbox. |
| `INTAKE_StudentConfirmation` | Mail-merge template id/name for the confirmation email. |
| `SETTING_Intake_MultiDepartmentIntakeSettings` | XML blob → `MultiDepartmentIntakeSettings` (enabled flag, department-chooser control id, lookup→group mapping). |
| `SETTING_EmailControlID` | Which dynamic control is "the" student email field (shared with M01) — used to copy an intake's email onto the new account. |
| `STUDENTFILES_FilesToShow` | XML blob defining student-file categories/fields (see CW-M03-024). |
| `STUDENTFILES_FileUploadControlId` | The single dynamic control id all student-file uploads/queue items are stored against. |
| `STUDENTFILES_StudentFilesIntro` / `_FileUploadInstructions` | Page text on the student files page. |
| `STUDENTFILES_SuccessfulUploadMessage` / `_FileTooLargeUploadMessage` / `_InvalidFileFormatUploadMessage` | Client-facing upload result messages. |
| `STUDENTFILES_EnableStudentFileUploads` | Shows/hides the upload panel. |
| `STUDENTFILES_AllowedFileTypes` | Comma-separated allowed extensions (client-side filter). |
| `STUDENTFILES_Email_SuccessfulUploadNotification` | Mail-merge template for the upload-success email. |
| `ALTERNATEFORMAT_StudentConfidentialityAgreementText` / `_PageTitleText` / `_PageText` | Agreement text and page copy — always Alt-Format-scoped regardless of caller's Module (CW-M03-023). |
| `REQUIREDSESSIONFORM_RequiredFormsEnabled` | Master on/off switch for the Required Session Form gate. |
| `REQUIREDSESSIONFORM_RequiredFormInfos` | XML blob → `RequiredSessionFormItem[]` (all configured rules). |
| `Group.STUDENTFILES` (module licensing) | Student files page checks `IsModuleLicensed(Group.STUDENTFILES)` and shows a "not licensed" panel if off. |

## Integrations and jobs

- **Legacy data sync + course sync on account creation** — `IDataSyncDataManager.DataSyncDataLegacy`/`DataSyncIntakeData`
  and `IDataSyncCourseManager.DataSyncCourses` are invoked (best-effort) immediately after a real student account is
  created from an intake entry; this is the hand-off point into M19's sync engine. `[CODE]`
- **Reports engine (M18) hand-off for intake conversion/pre-fill** — confirmed at the SQL level: `DataSyncIntakeData`
  and `LoadOnlineIntakeData` are `IReportFunctionExecute` plugins (live under `Reports/ReportFunctionExecutions/`,
  not under Intake), meaning a staff-built custom Report can be configured to run the intake→student conversion
  (`sp_intake_dataSyncIntakeData`) or the online-intake pre-fill (`LoadIntakeData`/`intakedata2`) against whichever
  rows the report returns. See Business rule 15 — this is the most concrete lead found for Open question 1. `[CODE]`
- **Dynamic-file-storage engine** — student file uploads/downloads are implemented entirely on top of the generic
  per-student dynamic-file-storage manager (`IDynamicFileStorageManager`) shared with the Dynamic Forms module (M16),
  not a dedicated file store. `[CODE]`
- **Alert Trigger engine** — Required Session Form rules can also surface as alerts via
  `AlertTriggerFunctionRequiredSessionForm` (M09). `[CODE]`
- No scheduled/background job specific to intake, cases, or student files was found (e.g. no job purges old pending
  intake rows or old "closed" student-file items). `[NEEDS-HUMAN]`

## DB objects referenced

Confirmed live against `FeatureMap/data-model/db-export/` (Phase 4 step 3); corrections to earlier
(code-only) assumptions are called out explicitly. `[CODE]`

| Object | Type (confirmed live) | Used by (DAO/UI) | R/W |
|---|---|---|---|
| `people_intake` | table (2,657 rows; newest `dateadded` 2022-07-13 — see Open questions) | IntakeAccountDAO | R/W |
| `people_intake_status` | table (4 rows configured) | IntakeAccountDAO | R |
| `infopc` | table (**3 rows live**) | CaseDAO, DynamicScreens `CaseDetail`/`CaseNewClient`/`PMTable` | R/W |
| `infopcpeople` | table (**0 rows live**) | CaseDAO, DynamicScreens `CaseDetail`/`CaseNewClient` | R/W |
| `pcdata2` | **VIEW** (corrected from "table") — decodes `MainInfoPC`/`OtherInfoPC`/`DateTimeInfoPC`/`ImageInfoPC` | CaseDAO (case "status" lookup), `CaseNewClient` (cross-ref case status) | R |
| `MainInfoPC` / `OtherInfoPC` / `DateTimeInfoPC` / `ImageInfoPC` | table (new — the per-case dynamic value tables `pcdata2` decodes; FK to `infopc.personid` except `ImageInfoPC`) | via `pcdata2`/dynamic screens on `infopc` | R/W |
| `screendata` | table (75,013 rows — generic, not case-specific) | CaseDAO (`LoadCasesForDisplayForStudent` existence check) | R |
| `DynamicScreenControls` / `DynamicControls` / `dynamiccontrols` | table | CaseDAO (status control lookup), StudentFilesQueueDAO (upload control's lookup group) | R |
| `lookuplists` | table | StudentFilesQueueDAO (status options), `CaseNewClient` (case status text) | R |
| `apps` | table/view (confirmed live object is actually a **VIEW** named `apps`, not a base table) | CaseDAO.LoadBasicAppointmentsByCase(Async) | R |
| `AppointmentTypes` / `AppointmentTypeGroups` / `AppointmentShowTimeAs` / `peoplegroups` | table | CaseDAO.LoadBasicAppointmentsByCase(Async) | R |
| `studentfiletasks_note` | table (**0 rows live**) | LegacyActionPlanDAO (orphaned, unreachable) | R/W |
| `studentfiletasks_task` | table (**0 rows live**) | LegacyActionPlanDAO (orphaned, unreachable) | R/W |
| `studentfiletasks_completed` | table (4 rows — lookup config only, not usage evidence) | LegacyActionPlanDAO (join only, orphaned) | R |
| `Student_ConfidentialityAgreement` | table (**0 rows live**) | StudentConfidentialityAgreementDAO | R/W |
| `maininfops` | table (48,863 rows, generic/shared) | DataMaintenanceDAO (staff drop-list field value, settingcode=99671) | R/W |
| `OtherInfoPsFileUpload` | table (**1 row, ever**; last touched 2024-03-25) | StudentFilesQueueDAO (`IsAtLeastOneFileStatusOpen`, `LastUpdated`); also read by new finding `sp_studentfiles_getfilesqueue(_bystudent)` (no C# caller found) | R |
| `OtherInfoPS` / `otherinfops` | table (106,202 rows, generic/shared; **no declared FK to `People`**, unlike `MainInfoPS`) | StudentFilesQueueDAO (packed file-item list per student/control) | R/W |
| `people` | table | CaseDAO, IntakeAccountDAO, StudentFilesQueueDAO, DataMaintenanceDAO (joins) | R |
| `common` | **VIEW** (corrected from "table") — see Business rule 17; resolves `assignedcounsellorpid`/`-first`/`-last` from a `maininfops` control chosen by `settingcode=99671` | StudentFilesQueueDAO (student email/assigned counsellor) | R |
| `maininfoIntake` / `otherinfoIntake` / `datetimeinfoIntake` / `imageinfoIntake` | table (15,830 / 19,277 / 18 / 5,389 rows respectively) | IntakeAccountDAO.LoadIntakeFormData (via `perintakedata2`), `DataSyncInfoDAO` (via `intakedata2`/`LoadIntakeData`) | R |
| `perintakedata2` | **VIEW** (corrected from "table") — decodes the four Intake value tables; the one actually used by `IntakeAccountDAO.LoadIntakeFormData`'s inline SQL | IntakeAccountDAO.LoadIntakeFormData | R |
| `intakedata2` | **VIEW — new, not previously documented.** A near-duplicate of `perintakedata2` (missing its `controlcode=100` staff-lookup handling); the only confirmed consumer is stored proc `LoadIntakeData` | `LoadIntakeData` proc, called by `DataSyncInfoDAO.LoadOnlineIntakeFormData` (M19-adjacent, cross-ref Business rule 15) | R |
| `LoadIntakeData` | **stored procedure — new, not previously documented.** Loads one intake entry's dynamic-form answers by student number from `intakedata2` | `DataSyncInfoDAO.LoadOnlineIntakeFormData`, exposed as Report Function `LoadOnlineIntakeData` (M18) | R |
| `sp_intake_dataSyncIntakeData` (+ 4 helper procs `sp_DataSync_dataSyncIntakeData_{Main,Other,Date,Image}_InsertOrUpdate`) | **stored procedures — new, not previously documented.** Copies one converted student's intake answers into `*infops`; see Business rule 16 | `DataSyncInfoDAO.DataSyncIntakeData`, exposed as Report Function `DataSyncIntakeData` (M18) | R/W |
| `sp_studentfiles_getfilesqueue` / `sp_studentfiles_getfilesqueue_bystudent` | **stored procedures — new, not previously documented.** Backing query for the staff student-files review queue (CW-M03-027); **zero callers found in the decompiled C#** | none found — see Open question 2 | R |
| `sp_DATABASETEMP_FixImageInfoTable1` | **stored procedure — new, not previously documented.** A generic, parameterized (`@tablename`) one-off schema-migration script (converts an `image` column to `varbinary(max)`, adds/backfills a `metadata` column, installs a keep-it-filled trigger) — not specific to any one `*image*` table or module; noted here only because it would have applied to `imageinfoIntake` at some point. No feature entry warranted. | one-off maintenance | — |
| `splitorderids` | table function | IntakeAccountDAO (bulk person-id-list operations) | R |

## UI entry points

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/.../user/Intake/user_Intake_register.cs` (`register.aspx`) | public/prospective student | Public intake self-registration form. Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../user/Intake/{user_Intake_Default,IntakeMaster,IntakeMaster_noMenu,Login,msg,NotAllowed,thankyou}.cs` | public/prospective student | Supporting pages for the intake area (landing, layout master, SSO relay, messages, rejection, thank-you). Layout `[NEEDS-HUMAN]`. |
| *(no staff UI found for intake queue processing)* | staff | `IIntakeAccount`'s queue/status/conversion operations have no caller in the decompiled web or WinForms-API projects — see Open questions. |
| `DynamicScreens/CustomControls/DynamicControls/CaseDetail.cs` | staff (desktop client) | WinForms dialog to create/edit a case, its dynamic-screen fields, and its client/respondent list. Layout `[NEEDS-HUMAN]` (WinForms designer file not reviewed). |
| `DynamicScreens/CustomControls/DynamicControls/CaseNewClient.cs` | staff (desktop client) | WinForms "add client/respondent" picker with cross-case warning. Layout `[NEEDS-HUMAN]`. |
| `DynamicScreens/CustomControls/DynamicControls/PMTable.cs` | staff (desktop client) | Hosts/launches `CaseDetail` from a dynamic screen (list of a student's cases). Layout `[NEEDS-HUMAN]`. |
| *(no web UI found for `ICases`)* | staff (intended) | Full WCF+REST+client-manager stack exists but has no caller anywhere in this decompile. |
| `ClockWorkWeb/.../user/student/files.cs` (`files.aspx`) | student | List/download own student files by category. Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../user/student/filesupload.cs` (`filesupload.ashx`) | student | AJAX file-upload handler. No markup (handler, not a page). |
| `ClockWorkWeb/.../user/student/filesfeed.cs` | student | Supporting feed/listing endpoint for the files page. Layout `[NEEDS-HUMAN]`. |
| *(no staff UI found for the student-files review queue)* | staff | `IStudentFilesQueue`'s load/update operations have no caller in the decompiled web or WinForms-API projects. |
| `ClockWorkWeb/.../Areas/AlternateFormat/Controllers/StudentConfidentialityAgreementController.cs` | student | Shows and records the confidentiality-agreement signature (Alternate Format only). Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../user/student/ReqForm.cs` (`ReqForm.aspx`) | student | The Required Session Form interstitial itself. Layout `[NEEDS-HUMAN]`. |
| *(no admin UI found for `REQUIREDSESSIONFORM_RequiredFormInfos`/staff drop-list reassignment)* | admin | Both are plain settings/DAO operations with no screen located in this decompile. |

## Open questions `[NEEDS-HUMAN]`

1. **Where does staff actually process the pending-intake queue? — REFINED by DB evidence.** `LoadPendingIntakeEntries`, `UpdateActiveIntakeStatus(AndNote)`, `CreateRealStudentAccountFromIntakeAndRemoveIntake`, and `RemoveIntake(s)` are all fully implemented server-side but have no caller anywhere in the decompiled `ClockWorkWeb`, `ClockWorkAPI`, or `DynamicScreens` projects. The DB export adds two concrete, previously-invisible leads: (a) two `IReportFunctionExecute` plugins (`DataSyncIntakeData`, `LoadOnlineIntakeData` — Business rule 15) exist specifically to let a **staff-configured Reports-engine (M18) report** drive intake conversion/pre-fill, which is a plausible real answer to "where does this happen" that doesn't require a dedicated screen at all; and (b) `people_intake` has 2,657 total rows but its **newest `dateadded` is 2022-07-13** — over four years stale as of this writing (2026-11-04) — strongly suggesting the public intake self-registration pipeline (CW-M03-001) stopped receiving *new* submissions around mid-2022, which would equally explain why no active "process the queue" screen was ever found: there may be nothing left to process. Confirm with staff (i) whether a saved Report with one of those functions attached is how this was/is done, and (ii) whether Intake was deliberately retired/replaced around 2022 or whether the 2022 cutoff is an artifact of this particular database copy.
2. **Where does staff review the student-files upload queue? — REFINED by DB evidence.** Same code-level gap for `IStudentFilesQueue.LoadStudentFilesQueueItems`/`UpdateStudentFilesQueueStudentItem`. The DB export adds: a live, fully-formed stored-procedure pair (`sp_studentfiles_getfilesqueue`/`_bystudent`, Business rule 18) that **no decompiled code calls at all** — not even indirectly — and the flag table the whole queue is keyed from (`OtherInfoPsFileUpload`) has exactly **one row in its entire history** (last touched 2024-03-25). Together these suggest this feature, if used, is used by at most a handful of students/staff interactions total — confirm whether it's a desktop-only screen or effectively unused.
3. **Where is the `ICases` WCF stack actually consumed, if anywhere?** The real, used Case UI (`CaseDetail`/`CaseNewClient`/`PMTable`) talks to `infopc`/`infopcpeople` directly via raw ADO and never calls `CaseManager`/`CaseDAO`/`ICases`. Confirm whether `ICases` is simply unused (a parallel implementation that was never wired up) or is consumed by some other client not in this decompile.
4. **Is "Action Plan" (`ActionTask`/`ActionPlanTask`/`eWhoResponsible`) truly dead at UVic, or did it work in an older version? — RESOLVED (dead in data too).** `studentfiletasks_task` and `studentfiletasks_note` both have **0 rows in the live database** — this isn't just unreachable code, there is no historical data either. Either this feature was never actually used at UVic, or any historical data was purged/migrated away before this export. Still `[NEEDS-HUMAN]` to confirm which, but "migrate historical action-plan data" is no longer a rebuild concern either way — there's nothing to migrate in the current database.
5. **Should the confidentiality-agreement text be per-module?** Confirm whether UVic only ever uses this gate for Alternate Format (matching what the code wires up) or whether staff believe it should also apply to Testbooking/Notetaking/Service_Providers/Inventory_System as the generic mechanism would allow. New data point: `Student_ConfidentialityAgreement` has **0 rows live** — no student has ever actually signed one through this mechanism, so even the one wired-up (Alternate Format) case may not be in active use. Confirm whether Alternate Format currently requires a confidentiality agreement at all at UVic.
6. **What exactly is a "Case" used for at UVic? — LARGELY RESOLVED by row counts: it isn't, in practice.** `infopc` has only **3 rows live**, and `infopcpeople` has **0 rows** — meaning not one single person (client, primary client, or respondent) has ever been attached to any of those 3 cases. Combined with the Primary Client/Client/Respondent model suggesting incident/complaint/conduct-style use, this strongly indicates the Cases feature, while fully built (both the modern `ICases` stack and the real desktop `CaseDetail` UI), has essentially never been adopted in production at UVic — the 3 rows are plausibly test/demo data rather than real case files. Still worth a direct confirmation with staff, but a rebuild should treat this as a low-priority/possibly-droppable feature pending that confirmation, not a core workflow to faithfully replicate.
7. **Where/how is the staff drop-list reassignment tool actually invoked? — still open, no direct usage signal available.** No UI consumer was found for `IDataMaintenance`. The DB export confirms the field it operates on is a specific `maininfops` dynamic control (`settingcode=99671`, Business rule 17) shared with the `common` view's `assignedcounsellorpid` and the student-files queue's "assigned counsellor" column — but because that control's values live mixed in with every other dynamic field inside the generic, heavily-used `MainInfoPS` table (48,863 rows total, not broken out per control in this export), row counts can't isolate how often *reassignment specifically* happens vs. normal per-student editing of the field. Confirm with staff whether it's desktop-client-only, a one-off admin script, or genuinely unused.
8. **Confirm current usage of Required Session Form at UVic** — which rule(s), if any, are configured and enabled, and whether `DontAllowAppointmentBooking` is actually set on any of them (which would make this a real booking blocker, not just an advisory nudge). Not resolvable from this DB export (the rules live in one XML setting value, and completions are recorded generically via M16's `PerDateEntry` mechanism, not an M03-specific table that could be row-counted in isolation).

## Pain points and improvement ideas

*(Observations only — labelled where the code itself shows the issue.)*

1. **Two independent, non-interoperating implementations of "Case" exist.** The modern layered stack
   (`ICases`→`CaseManager`→`CaseDAO`, plus full WCF/REST/WinForms client-manager proxies) appears to have no live
   caller, while the actual UI in production (`DynamicScreens.CustomControls.DynamicControls.CaseDetail`/`CaseNewClient`)
   bypasses all of it and writes to `infopc`/`infopcpeople` with hand-rolled SQL through a raw OleDb adapter. Anyone
   maintaining or extending "Cases" has to know which of the two paths is actually live. Observation, `[CODE]`.
2. **The entire "Action Plan" feature (both the legacy and newer-looking entity models) is unreachable dead code**:
   an empty WCF contract (`ILegacyActionPlan`), a WinForms client-manager that throws `NotImplementedException` on
   every method, and an orphaned WinForms data class (`ActionPlanItem`) that isn't even wired to its own fields
   correctly in its `DataRow` constructor. The underlying tables and real DAO logic exist and would work if connected
   to anything. Observation, `[CODE]`.
3. **Intake conversion failures are swallowed as warnings.** If the post-creation data sync throws, the exception is
   logged and ignored — the new student account is left in place regardless, with no automatic retry or staff
   notification. Observation, `[CODE]` (`IntakeAccountManager.CreateRealStudentAccountFromIntakeAndRemoveIntake`).
4. **Student file "categories" are entirely configuration-driven (one XML setting), not validated against the
   dynamic screens they reference** — a typo'd or stale `ControlId` in `STUDENTFILES_FilesToShow` would silently
   produce an empty category rather than an error. Observation, `[CODE]`.
5. **File items are stored as a single packed/delimited string per (student, control) row**, not as individual
   rows — every status/comment update round-trips and rewrites the entire encoded list for that student. This is a
   workable design at small scale but doesn't support concurrent edits or partial updates cleanly. Observation,
   `[CODE]` (`StudentFilesQueueDAO.UpdateStudentFilesQueueStudentItem(Async)`).
6. **The confidentiality-agreement text is hard-wired to an Alternate-Format-named setting even though the signing
   mechanism is module-generic**, so any future caller passing a different `eClockWorkModules` value would still see
   the Alt-Format agreement text — a latent bug if this is ever reused for another module. Observation, `[CODE]`.
7. **Staff drop-list reassignment has no validation or audit trail** — it's a single `UPDATE ... WHERE controlvalue=@old`
   with no check that `@new` is a valid/active staff id and no record kept of who ran the reassignment or exactly
   which students were affected (beyond what the caller separately loaded via `LoadAssignmentsForStaffDropList`
   beforehand). Observation, `[CODE]`.
8. **Case "status" resolution by caption string-matching (`LIKE '%status%'`)** means renaming a dynamic control's
   caption, or having more than one control with "status" in its caption on the same screen, can silently change
   which field is treated as the case status. Observation, `[CODE]`.
9. **Two parallel, independently-maintained SQL read-paths exist for the same Intake dynamic-form data**,
   mirroring the already-documented "two Cases implementations" problem (pain point 1): `IntakeAccountDAO`'s
   inline SQL reads view `perintakedata2` (2018, includes special handling for a `controlcode=100`
   staff-lookup control), while stored proc `LoadIntakeData` — called only via the Reports-engine plugin
   `LoadOnlineIntakeData` — reads a *different*, near-duplicate view, `intakedata2`, that's missing that same
   staff-lookup handling. A future maintainer fixing a decode bug in one view would very likely not know to fix
   the other. Observation, `[CODE]` (confirmed by direct comparison of both view definitions).
10. **Several "FK_"-prefixed or FK-shaped columns turn out not to be declared foreign keys at all.**
    `OtherInfoPsFileUpload.FK_PersonId` is named as if it were a foreign key but has no FK constraint in the
    live schema; `OtherInfoPS.PersonID` has no declared FK to `People` even though its sibling table
    `MainInfoPS.PersonID` does; and `ImageInfoPC.personid` has no declared FK to `InfoPC` even though its three
    sibling tables (`MainInfoPC`/`OtherInfoPC`/`DateTimeInfoPC`) do. None of this breaks anything today (the
    application never relies on cascade/referential-integrity behaviour here), but it's a real data-integrity
    gap a rebuild should decide whether to close. Observation, `[CODE]` (`02-foreign-keys.csv`).
11. **A schema column with no code consumer**: `people_intake.IntakeUniqueId` (`uniqueidentifier`, default
    `newid()`) exists on every intake row but has zero references anywhere in the decompiled C# — possibly a
    removed or never-finished feature (e.g., a non-guessable confirmation-email link, as an alternative to the
    sequential `personid`). Observation, `[CODE]`.
12. **No secondary indexes exist on any Intake or Case table** beyond the clustered primary key on `DataID`/
    `personid` — including `people_intake`, which the live code repeatedly filters by the encrypted
    `student_no` column (necessarily a full scan since it's also encrypted, not just unindexed). Low risk at
    current row counts (2,657 rows), but worth flagging for a rebuild's schema design. Observation, `[CODE]`
    (`03-indexes.csv`).
