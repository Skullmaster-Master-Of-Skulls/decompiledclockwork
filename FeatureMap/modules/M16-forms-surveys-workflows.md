# M16: Forms, surveys and workflows

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{CustomForms,DynamicForms,OnlineForms,Surveys,Workflows}`
(26 + 121 + 7 + 6 + 4 files), `ClockWorkServer.Contracts/.../DTO/{CustomForms,DynamicForms,OnlineForms,Surveys,Workflows}`
(73 + 216 + 39 + 34 + 2), `ClockWorkServer.Contracts/.../{ICustomForm,ICustomData,ICustomField,ICustomFormListItem,
IDynamicForm,IDynamicData,IDynamicField,IDynamicDataForReports,IFormApproval,IFormApprovalSupervisor,
IFormApprovalTrainee,IOnlineForm,IOnlineFormQueue,ISurvey,ISurveyQueue}.cs`, `Common.Core/TechnoPro/Common/Core/
{CustomForms,DynamicForms,DynamicForms/FormApproval,DynamicForms/Legacy,OnlineForms,Surveys,Workflows}/*`,
`Common.Core.SpireDoc/AccommodationBatchLetterEmailsManager.cs`, `Common.ICore/ICore/{CustomForms,DynamicForms,
OnlineForms,Surveys,Workflows}/*`, `Common.DAO`/`Common.DAO.Impl` equivalents for all five domains (incl.
`QueryStorageDynamicData.cs`, `DynamicFormsDAO.cs`, `DynamicFieldDAO.cs`, `FormApprovalDAO.cs`, `OnlineFormDAO.cs`,
`OnlineFormQueueDAO.cs`, `SurveyDAO.cs`), `ClockWorkServer.Common.Services.Impl/*ServiceManager.cs` for all five,
`Common.UI.Web.DynamicControls/*` (11 files), `Common.UI.Web.DynamicForms/CtrlPerStudentData.cs`,
`ClockWorkWebAPIWeb/{DynamicControl,DynamicControlLayoutHelper,DynamicScreenLayout}.cs`,
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/{Forms,survey,Intake}/*`, `DynamicScreens/{ScreenEditor,DynamicScreen,
AdminTools}/*`, `Common.ClientManager.Core`/`Common.Rest.ClientManager.Core` equivalents (checked for real
callers, not just scaffolding), `Common.Core/TechnoPro/Common/Core/UserSettingsPermissions/PermissionManager.cs`,
`Common.Public/.../Entities/UserSettingsPermissions/UserPermissionEnum.cs`, `Common.Public/.../Entities/Settings/
{Setting,Group}.cs`. Also cross-checked `Common.Core/TechnoPro/Common/Core/Vets/VetsBenefitApplicationManager.cs`
and `Common.ClientManager.Core/ClientManager/Core/Vets/VetsBenefitApplicationClientManager.cs` to resolve the
CustomForms/Workflows "who actually calls this" question (M15 not yet written — see connections below, not
duplicated here). Coverage: all 5 confirmed service-contract groups mapped; every top-level manager class in
`Common.Core/{CustomForms,DynamicForms,OnlineForms,Surveys,Workflows}` opened and its caller graph traced.
**Phase 4 step 3 adds live-database confirmation** (read-only queries against the production SQL Server; see
`FeatureMap/data-model/db-export/`): `01-tables-and-columns.csv`, `04-all-procedures-views-functions.csv`,
`05-object-definitions1.json`/`05-object-definitions2.json` (view bodies), `06-row-counts.csv`,
`07-last-modified-dates.csv`. This resolves the full `eDynamicFormType`-postfix table-family inventory
(Business rule 11 and the new "Full dynamic-form-type inventory" subsection under Data model) and most of the
old Open question 3.

## Purpose

This module is the configurable-forms substrate the rest of Clockwork is built on. **Dynamic Forms** is a
single, data-driven engine — one `screens`/`dynamiccontrols` schema, one typed value-storage pattern repeated
per "form type" — that every other feature needing a flexible, admin-definable set of fields (accommodations,
session notes, intake, surveys, self-service online forms, per-appointment/per-case notes, alt-format,
inventory, waiting-list, etc.) is built on top of, rather than rolling its own schema. **Online Forms** and
**Surveys** are near-identical self-service wrappers around that engine for public/student form submission with
a staff triage queue. **Custom Forms** is a second, architecturally distinct (XML-document, GUID-keyed)
form/field engine that — in this decompile — survives only as an embedded data-capture library for the Vets
module, with its own form/field-authoring surface unreachable from any UI found. **Workflows** is a two-line
generic "named list of progress steps" model that, despite being designed for reuse, has no confirmed caller
anywhere, including in the one module (Vets) it was ostensibly built for. `[CODE]`

## Actors and roles

- **Staff/admin ("form designer")** — builds and maintains dynamic-form screens and their controls (via the
  WinForms `DynamicScreens.ScreenEditor`, gated by `CreateScreen`/`ModifyScreen` permission scoped to specific
  screen numbers), defines Online Forms and Surveys (title, wizard mode, login requirement, active window,
  confirmation-email templates, restricted group), triages Online Form/Survey submission queues (status,
  staff note), and — for a narrow trainee-supervision use case — approves or rejects trainee session notes.
  `[CODE]`
- **Trainee (counsellor-in-training)** — writes session notes on a gated dynamic screen, signs and submits
  them for supervisor approval, can be sent back for revision and re-submit. `[CODE]`
- **Supervisor** — reviews a trainee's submitted notes, approves (with their own e-signature), sends back, or
  un-approves. `[CODE]`
- **Student (logged in)** — fills in a login-required Online Form or Survey from their own session; views
  their own past submissions and (if enabled) their status. `[CODE]`
- **Anonymous public visitor** — can fill in and submit an Online Form or Survey that has `RequiresLogin=false`
  with no ClockWork account at all, gated only by an optional CAPTCHA. `[CODE]` (`Form.aspx`/`survey.aspx`
  code-behind — see Business rule 6)
- **System/report engine** — reads dynamic-forms data in bulk for reporting (`IDynamicDataForReports`, M18) and
  for batch operations (accommodation-letter batch email run, staff-drop-list reassignment at scale). `[CODE]`
- **Vets module (consumer, M15)** — the only confirmed real-world caller of the Custom Forms *data* engine;
  calls it directly in-process, bypassing its own WCF service. `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M16-001 | Define/manage a dynamic form ("screen") | Staff/admin | Create/update/delete a `DynamicForm` (`ScreenNum` is both its id and the thing every other table joins on), set its type (`eDynamicFormType`), title(s), enabled flag, optional sub-form, optional C# code-behind. Lookup by id(s), title substring, or "all forms as a tree grouped by group-name/form-type." | `[CODE]` `IDynamicForm`/`DynamicFormManager.CreateForm/UpdateForm/DeleteForm/LoadDynamicFormById/LoadAllForms/FindFormByTitleSubstringMatch`, `DynamicFormsDAO` (tables `screens`, `lookupgroups`) | [CODE] |
| CW-M16-002 | Define/manage fields (controls) and their option lists | Staff/admin | Create one or more `DynamicField` (`ControlId`, `eControlCode`, caption, order, validation strictness, 4 generic `Setting` slots + a string slot used differently per control type, mask, read-only/hide-caption flags), place them on a screen, and manage `DynamicListGroup`/`DynamicListItem` option lists for DropList/RadioGroup controls. | `[CODE]` `IDynamicField.CreateField(s)/LoadFieldsByForm/LoadFieldsAsTree/LoadFieldByName/CreateList/LoadListItems`, `DynamicFieldDAO` (tables `dynamiccontrols`, `dynamicscreencontrols`, `lookuplists`) | [CODE] |
| CW-M16-003 | Load captured dynamic-form data for a context | Student, Staff, System | Given a `(PrimaryId, SecondaryId)` context (e.g. `PersonId`+`CourseId`/`AppointmentId`/queue-item-id) plus a screen number and `eDynamicFormType`, returns every field's captured `DynamicData`, routed internally to the correct value table family (see Business rule 1). | `[CODE]` `IDynamicData.LoadData/LoadDataByFields/LoadDataByForm`, `DynamicDataManager.LoadData`, `DynamicDataDAO.GetDynamicDataItemQuery` | [CODE] |
| CW-M16-004 | Save captured dynamic-form data for a context | Student, Staff, System | Upserts one or more field values for a context; each save is routed per-control to the matching Insert/Update query for that form type + storage location. | `[CODE]` `IDynamicData.SaveData/SaveDataBase`, `DynamicDataManager`, `QueryStorageDynamicData` | [CODE] |
| CW-M16-005 | Export/import a form definition (and optionally its data) as XML | Staff/admin | `ExportFormsToXml`/`ExportFormsWithFieldsToXmlNew` produce a portable XML snapshot of one or more screens; `ImportFormFromXml`/`ImportFormsFromXmlNew` recreate/merge them, optionally into a different target screen number. Used for moving configuration between ClockWork instances (dev→prod, or TechnoPro→institution). | `[CODE]` `DynamicFormManager.ExportFormsToXml/ImportFormFromXml/ImportFromsFromXmlNew` | [CODE] |
| CW-M16-006 | Batch-load per-student dynamic data across many students | Staff, Reports (M18) | `LoadPerStudentDataForMultipleStudents(AsDataTable)` and `LoadAccommodationDataForMultipleStudentsAsDataTable` return one row/column set per student in a single round trip, for dashboards and batch letter/report generation. | `[CODE]` `IDynamicData.LoadPerStudentDataForMultipleStudentsAsDataTable` | [CODE] |
| CW-M16-007 | Cross-reference dynamic data into report-ready flat tables | Reports engine (M18) | `CrossReferenceDataIntoSingleTable`/`CrossReferencePerStudentData`/`CrossReferencePerAppointmentData`/`CrossReferenceAccommodationDataTemplateOnly(OrCourseSpecific)` pivot the per-type value tables into a single flat result set a report step can consume as a data source. `LoadStudentReportInfo` adds a second, `eDynamicStudentReportInfoType`-keyed summary view. Full step-type mechanics belong to M18 — noted here as the connection point only. | `[CODE]` `IDynamicDataForReports` | [CODE] |
| CW-M16-008 | Per-date recurring entries | Staff, Student | `eDynamicFormType.PerDate` ("PM") forms support multiple dated entries per person+appointment context rather than one value per field; `GetExistingPerDateEntry`/`CreatePerDateEntry`/`LoadPerDateEntries` manage that list (`PerDateEntry`/`PerDateEntryWithChildEntries`). | `[CODE]` `IDynamicData.CreatePerDateEntry/LoadPerDateEntries`, `DynamicPerDateDataManager` | [CODE] |
| CW-M16-009 | Per-form custom C# code-behind | Staff/admin (authoring), System (execution) | A `DynamicForm` can carry `CSharp_FormLoad`/`CSharp_FormSave`/`CSharp_Misc` source strings, compiled at runtime (legacy CodeDom, confirmed Phase 1 as one of `Common.DynamicCompiler`'s four scenarios) to run custom logic when a form loads/saves. No caller of the compiled hooks was traced in this pass (the compile scenario is confirmed; the invocation site is not) — `[NEEDS-HUMAN]`. | `[CODE]`/`[NEEDS-HUMAN]` `DynamicForm.CSharp_FormLoad/FormSave/Misc`, `Common.DynamicCompiler` | [CODE] |
| CW-M16-010 | Accommodation-letter generation parameters | Staff | `AccommodationLetterGenerateContext` packages who the letter is for (student/instructor/staff — `eAccommodationLetterGenerationForWhom`), which type (`eAccommodationLetterGenerationType`: student letter vs. professor letter), output format (`eAccommodationLetterGenerationOutputType`: PDF/HTML), course list and template override. Actual rendering/merge is M17; this module only defines the parameter shape. `eAccommodationLetterInstructorViewType` separately classifies *why* an instructor is allowed to view a letter (self-reg approval vs. letter already generated vs. non-expired accommodations). | `[CODE]` `AccommodationLetterGenerateContext` + 4 enums | [CODE] |
| CW-M16-011 | Accommodation batch-letter email run | Staff | `AccommodationBatchLetterEmailsManager.GetPotentialLettersToSendOut`/`SendLetters` find every student+course whose accommodation letter is due (or re-due) as of a given date and bulk-send it from a chosen template, with a `TestingMode` dry-run option; `MarkLetterSent`/`GetBatchLetterSentDates` track what's already gone out. Rendering/SMTP mechanics belong to M17 — noted as the connection point. | `[CODE]` `Common.Core.SpireDoc.AccommodationBatchLetterEmailsManager` | [CODE] |
| CW-M16-012 | Session-notes form-approval sign-off workflow | Trainee, Supervisor | A trainee creates a `FormApprovalForAppointment` for a specific dynamic screen+appointment, optionally signing it immediately; a supervisor approves (with signature), sends it back for revision, or un-approves; the trainee can re-submit after revision. Eligible screens/supervisor-vs-exempt groups are configured per logged-in user via an XML-serialized `OldUserSetting` (`SETTING_FormApprovalOptions`), not the general screen permission system. **No UI caller (web, WinForms, or DynamicScreens) was found for any of the three `IFormApproval*` contracts** — see Open questions. | `[CODE]`/`[NEEDS-HUMAN]` `IFormApproval`/`IFormApprovalTrainee`/`IFormApprovalSupervisor`, `FormApprovalManager`/`FormApprovalTraineeManager`/`FormApprovalSupervisorManager` | [CODE] |
| CW-M16-013 | Legacy dynamic-data save/load shim | System (intended) | `LegacyDynamicDataSaveLoadManager`/`ILegacyDynamicDataSaveLoadManager` exist with a full WCF service wrapper but **no caller besides their own service-manager registration was found anywhere** — same "built but bypassed" shape as other `Legacy*` classes found in M03/M04. | `[CODE]`/`[NEEDS-HUMAN]` | [CODE] |
| CW-M16-014 | Staff drop-list control reassignment at scale | Staff | `ChangeAssignedAdvisorBatch` and `GetNumberOfStudentsStaffIsAssignedToInStaffDropListControl` operate on the `StaffComboBox`/"Staff Drop List" control type (a dynamic field whose value is a staff person id, e.g. "assigned counsellor") to bulk-reassign or count a staff member's caseload for a given control. Overlaps with M22's `Data`/`IDataMaintenance` staff-drop-list domain — same underlying mechanism, different entry point. | `[CODE]` `IDynamicData.ChangeAssignedAdvisorBatch/GetNumberOfStudentsStaffIsAssignedToInStaffDropListControl` | [CODE] |
| CW-M16-015 | Define a custom form (as one XML document) | Staff/admin (intended) | `CustomForm` is a GUID-keyed row (`CustomFormId`, `FormTitle`, `Xml`, `IsHidden`) in a dedicated `CustomForm` table — the entire field layout lives inside the `Xml` blob, built/parsed via per-control-type serializers (`Common.Converter.CustomFormControls.*`, 13 control types). Full CRUD exists (`CreateCustomFormAsync`/`UpdateCustomFormAsync`/`DeleteCustomFormAsync`/`LoadFormById`/`LoadAllCustomForms`). **No UI caller found anywhere** (web, WinForms, DynamicScreens) — see Business rule 3/Open questions. | `[CODE]`/`[NEEDS-HUMAN]` `ICustomForm`, `CustomFormManager` | [CODE] |
| CW-M16-016 | Define custom data-instance fields and list items for a custom form | Staff/admin (intended) | `ICustomField.CreateDataInstanceAsync/UpdateDataInstanceAsync/DeleteDataInstanceAsync` manage `CustomDataInstance` field definitions (title, `eCustomDataPrimitiveType`, `eCustomDataPurposeCode` — see Business rule 4); `ICustomFormListItem` manages drop-list-style `CustomListItem`/`CustomListItemGroup` option lists. **No UI caller found for either.** | `[CODE]`/`[NEEDS-HUMAN]` `ICustomField`, `ICustomFormListItem`, `CustomFieldManager`, `CustomFormListItemManager` | [CODE] |
| CW-M16-017 | Save/load custom-form captured data | Vets module (M15) only | `CustomDataManager.SaveCustomFormsDataAsync`/`LoadCustomData` persist a `CustomDataSet` (a list of typed `CustomDataHolder`s — Boolean/String/Int/DateTime/File/ListItem/BooleanNullable — scoped by `CustomDataPerStudentContext`/`PerSemesterContext`/`PerDateContext`) into one of three generic tables (`CustomDataPerStudent`/`CustomDataPerSemester`/`CustomDataPerDate`). **This is the one genuinely live part of Custom Forms**, and its only confirmed caller is `VetsBenefitApplicationManager`, which instantiates `CustomDataManager` directly in-process — never through the `ICustomData` WCF contract. See Business rule 3. | `[CODE]` `ICustomData`, `CustomDataManager`, `Common.Core.Vets.VetsBenefitApplicationManager.SaveVetsRegistrationDataAsync/SaveVetsBenAppDataAsync/SaveVetsStudentAgreeDataAsync` | [CODE] |
| CW-M16-018 | Define/manage a self-service Online Form | Staff/admin | CRUD for `OnlineForm` (title, description, short code, which `DynamicForm`/screen backs it, wizard mode, login requirement, one-submission-only flag, CAPTCHA, active date window, restricted-to-group, student/staff confirmation-email templates). | `[CODE]` `IOnlineForm.CreateNewOnlineForm/UpdateOnlineForm/GetAllOnlineForms/GetActiveOnlineForms/Enable-/DisableOnlineForm`, `OnlineFormManager` | [CODE] |
| CW-M16-019 | Public/student Online Form submission | Anonymous visitor, Student | `user/Forms/Form.aspx?id=<OnlineFormId>` — gated by module-enabled setting and license check; if `RequiresLogin`, uses the student session, else fully anonymous. Checks a `eOnlineFormNotAvailableReason` set (NotFound/Deleted/Disabled/MissingForm/HasntStartedYet/AlreadyEnded/InvalidOnlineFormId/None) before rendering. Renders the backing screen via `DynamicScreenLayout.ControlsToScreen` (optionally as a multi-step Telerik `Wizard`). On submit: inserts a `people_onlineForm` row directly (see Pain points — bypasses the manager/DAO layer), saves the field data as `eDynamicFormType.OnlineForm` data keyed `(PersonId, PeopleOnlineFormId)`, optionally emails the student and/or staff a confirmation via a mail-merge template, redirects to a thank-you page. | `[CODE]` `ClockWorkWeb/user/Forms/Form.cs` | [CODE] |
| CW-M16-020 | Staff triage queue for Online Form submissions | Staff | Load/filter submissions by form/date range/counsellor/status; update a submission's status and/or staff note; delete a submission. Access to a given Online Form's queue is independently gated by a per-staff-user allow-list setting (see Permissions). | `[CODE]` `IOnlineFormQueue`, `OnlineFormQueueManager` | [CODE] |
| CW-M16-021 | Legacy fixed "Form A/B/C" per-student forms | Student (logged in) | Three hard-coded, institution-configured forms (`user/Forms/FormA\|B\|C.aspx`) under the `Group.SURVEYS` settings namespace — each tied to a fixed screen number and a specific "ok to fill in" checkbox control (`eDynamicFormType.PerStudent`, not the `Survey`/`OnlineForm` type). The checkbox must be checked (presumably by staff or another process) before the student can access the form; submitting deletes that checkbox value so a new grant is needed before it can be filled in again. Distinct, older/simpler mechanism from CW-M16-018/022, reusing core Dynamic Forms directly. Referenced from the student intake/registration flow (M03, not duplicated here). | `[CODE]` `ClockWorkWeb/user/Forms/user_Forms_FormA.cs`, Settings `SURVEYS_Form_A/B/C_*` | [CODE] |
| CW-M16-022 | Define/manage a Survey | Staff/admin | Field-for-field identical model and CRUD surface to Online Forms (CW-M16-018), under a separate `Survey`/`ISurvey` contract and `Group.SURVEYS` settings namespace. | `[CODE]` `ISurvey.CreateNewSurvey`, `SurveyManager` | [CODE] |
| CW-M16-023 | Public/student Survey submission | Anonymous visitor, Student | Identical mechanism to CW-M16-019: `user/survey/survey.aspx`, `eSurveyNotAvailableReason` gate, inserts into `people_survey` directly from the code-behind, saves data as `eDynamicFormType.Survey` keyed `(PersonId, PeopleSurveyId)`. | `[CODE]` `ClockWorkWeb/user/survey/survey.cs` | [CODE] |
| CW-M16-024 | Staff triage queue for Survey submissions | Staff | Mirrors CW-M16-020 exactly (status lookup, filtered load, status/note update, delete), under `ISurveyQueue`/`SurveyQueueManager`. | `[CODE]` `ISurveyQueue`, `SurveyQueueManager` | [CODE] |
| CW-M16-025 | Generic workflow / progress-step lookup | None confirmed | `WorkflowManager.LoadWorkflowAsync(eWorkflowType)` is the entire feature: load the named step list for a workflow type. `eWorkflowType` has exactly two members, `Unknown` and `Vets`. **No caller was found anywhere in the decompile, including inside the Vets module itself** — Vets builds its own `WorkflowDTO`/`ProgressStepDTO` objects directly in `VetsBenefitApplicationDAO` rather than calling this manager. See Business rule 5. | `[CODE]` `IWorkflowManager`(no WCF contract found), `WorkflowManager`, `WorkflowDAO` | [CODE] |
| CW-M16-026 | Screen-level permission gating | Staff (as enforced on all above) | `ViewScreen`/`ModifyScreen`/`CreateScreen` are `UserPermissionGroup.FORMS` permissions whose grant also carries a *set of screen numbers* it applies to; `PermissionManager.IsUserAllowedToView/Modify/CreateScreen(pid, screenNum)` is the actual gate checked before rendering or editing any dynamic screen — including Accommodations (screen 4, M04), session notes, and every Survey/OnlineForm's backing screen. Already identified at the general level in M01/M02; this module is its primary consumer. | `[CODE]` `UserPermissionEnum.ViewScreen/ModifyScreen/CreateScreen`, `PermissionManager.IsUserAllowedToViewScreen` et al. | [CODE] |
| CW-M16-027 | WinForms dynamic-screen designer | Staff/admin (desktop client) | `DynamicScreens.ScreenEditor` (+ `AdminTools/*Editor`) is the drag-and-drop staff tool for building/editing screens and their controls — the authoring counterpart to CW-M16-001/002. Confirmed real (4000+-line `DynamicScreen.cs`, a full `.Designer.cs`/`.resx` pair), not dead scaffold. Runs only as part of the WinForms desktop client whose host `.exe` project itself was not found in this decompile (Phase 1 open question — applies here too). | `[CODE]` `DynamicScreens/ScreenEditor.cs` | [CODE] |

## Business rules

1. **Every "form type" in the system shares one generic value-storage mechanism, confirmed to generalize
   beyond Accommodations.** `eDynamicFormType` (18 members, see Statuses) carries a `[DynamicFormType(TablePostFix,
   UseSecondaryContextId, PrimaryContextColumn, SecondaryContextColumn)]` attribute. For each of the four
   `eDynamicDataStorageLocation` flags (`MainInfo`/`OtherInfo`/`DateTimeInfo`/`ImageInfo`), there is a dedicated
   table named `{location}info{TablePostFix}` (e.g. `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops` for
   `PerStudent`; `maininfosurvey`.../`maininfoonlineform`... for `Survey`/`OnlineForm`; `maininfoaccommodationps`...
   for `Accommodation`, matching M04 exactly). The SQL for each combination is built once, at static-init time,
   by `string.Format` on a shared template with the postfix substituted in (`Common.DAO.Impl.DynamicForms.
   QueryStorageDynamicData`, e.g. `QI_PSMain`/`QI_SurveyMain`/`QI_AccommodationMain`). **This directly confirms
   M04's finding generalizes**: `Survey` and `OnlineForm` are themselves ordinary `eDynamicFormType` members with
   their own table family, not special-cased. The one piece of per-type customization is the *secondary* context
   column name: it's literally `appointmentid` for most types, but is string-replaced to `courseid` for
   Accommodation/AccommodationTemplateOnly, `people_surveyId` for Survey, and `people_onlineFormId` for OnlineForm
   — i.e. each self-service/queue-based form type scopes its data to its own submission-id column instead of a
   real appointment. `[CODE]` `QueryStorageDynamicData.QI_SurveyMain/QI_OnlineFormMain/QI_AccommodationMain`
2. **A second, smaller table family (`perappdata`, `perinstructordata`, `perinventorydata`, `perinvigilatordata`,
   `perstudentdata`, `pjadata`, `pjcdata`) exists alongside the `maininfo*`/`otherinfo*`/etc. family**, referenced
   from `DynamicFieldDAO` for cross-screen control-existence checks. Some of these names (`perinvigilatordata`,
   `pjcdata`) don't correspond to any `eDynamicFormType` member found in this pass. Not fully resolved — see Open
   questions. `[CODE]`/`[NEEDS-HUMAN]`
3. **Custom Forms' form/field *definition* authoring surface has no confirmed caller anywhere; only its *data
   capture* half is alive, and only inside Vets.** Every `ICustomForm`/`ICustomField`/`ICustomFormListItem`
   operation (create/update/delete a form, a field, a list item) is reachable only through its own WCF
   service-manager/client-proxy scaffolding — the same scaffolding that exists uniformly for every contract in
   the system regardless of use. No web page, WinForms screen, or `DynamicScreens` tool references `CustomForm`,
   `CustomFormManager`, `CustomFieldManager`, or `CustomFormListItemManager`. By contrast, `CustomDataManager`
   (just the "save/load values into `CustomDataPerStudent`/`PerSemester`/`PerDate`" half) is instantiated directly
   — `new CustomDataManager(this.OpContext)` — by `Common.Core.Vets.VetsBenefitApplicationManager`'s three
   `SaveVets*DataAsync` methods, bypassing the `ICustomData` WCF contract entirely (in-process call, consistent
   with the rest of `ClockWorkWeb`'s in-process business-logic pattern). `eCustomDataPurposeCode` — the field
   "purpose" tag on `CustomDataInstance` — has exactly six values: `None`, `PrimaryEmail`, `Phone`,
   `VeteranChapter`, `VeteranAdministratorStatus`, `VeteranCounsellorStatus`. Three of six existing values are
   Vets-specific, which strongly confirms Custom Forms today is not a general-purpose, independently-defined
   custom-field system in active use — it is Vets' embedded field-data-capture subsystem. **Conclusion for the
   open question**: Custom Forms is neither simply "dead" (M03's `ILegacyActionPlan` pattern) nor "a live parallel
   engine to Dynamic Forms" — it is a narrower, differently-built (XML-blob, GUID-keyed, 3-table) engine whose
   authoring half is unreached and whose data-capture half survives as a single consumer's embedded library.
   `[CODE]`
4. **Workflows is built but never called, even by its only intended consumer.** `eWorkflowType` has exactly two
   members (`Unknown`, `Vets`); `WorkflowManager.LoadWorkflowAsync` and `WorkflowProgressStepManager` have a full
   Entity→DTO→DAO-interface→DAO-impl→ICore-interface→Core-manager stack, but zero instantiation sites were found
   anywhere in the decompile (`grep` for `new WorkflowManager(`/`new WorkflowProgressStepManager(` returns
   nothing). The `WorkflowDTO`/`ProgressStepDTO` shapes that actually reach the wire are built by hand inside
   `Common.DAO.Impl.Vets.VetsBenefitApplicationDAO`/`QueryStorageVetsBenefitApplication`, embedded directly on
   `VetsBenefitApplicationDTO`/`VetsBenefitApplicationStatusDTO` — i.e. Vets reimplemented its own progress-step
   construction rather than calling the generic manager that exists for exactly this purpose. `[CODE]`
5. **Online Forms and Surveys are the same engine twice, down to the status taxonomy.** `OnlineForm`/`Survey`,
   `OnlineFormQueueItem`/`SurveyQueueItem`, `eOnlineFormStatusType`/`eSurveyStatusType` (both: New /
   PendingWorkingOnIt / PendingButWaiting / PendingWithProblem / Hold / ClosedComplete / ClosedIncomplete), and
   the web submission code-behinds (`Form.cs`/`survey.cs`) are structurally identical, differing only in table
   names (`OnlineForm`/`people_onlineForm` vs. `Survey`/`people_survey`) and settings namespace (`Group.ONLINEFORMS`
   vs. `Group.SURVEYS`). No behavioural difference was found beyond labelling/licensing. `[CODE]`
6. **A public Online Form/Survey submission can be entirely anonymous.** If `RequiresLogin=false`, `Form.aspx`/
   `survey.aspx` never looks up a `PersonId` at all (`num3=0`) and inserts a `people_onlineForm`/`people_survey`
   row with `personid=NULL`; the only gate is an optional CAPTCHA. If `RequiresLogin=true`, the page requires an
   authenticated ClockWork identity and (optionally) enforces `CanOnlyBeFilledInOnce` by checking for an existing
   non-deleted submission for that student+form before rendering. `[CODE]` `Form.cs.Page_Init/btn_submit_Click`
7. **The public submission pages write directly to the database and bypass their own manager/DAO layer.**
   `Form.cs`/`survey.cs`'s submit handlers run a raw `INSERT INTO people_onlineForm(...)`/`INSERT INTO
   people_survey(...)` via `DatabaseLayer.ExecuteNonQuery` directly in the ASPX code-behind to obtain the new
   queue-item id, then call `DynamicScreenLayout.SaveOnlineFormDynamicData`/`SaveSurveyDynamicData` for the field
   values — never going through `OnlineFormQueueManager`/`SurveyQueueManager`/their DAOs, whose only confirmed
   callers are the *staff-side* triage operations (load/update status/note, delete). `[CODE]`
8. **Online Form queue access is gated per-form by a staff allow-list, independent of the screen permission
   system.** `OnlineFormQueueManager`/`SurveyQueueManager` read `OldUserSetting.SETTING_OnlineForms_
   AllowedOnlineFormsInOnlineFormsQueue` for the logged-in staff user and throw `PermissionDeniedException` for
   any form id not in that list — a second, independent access-control layer on top of (not instead of) the
   general `ViewScreen` permission on the form's backing screen. `[CODE]` `OnlineFormQueueManager.
   LoadOnlineFormQueueItems/UpdateOnlineFormQueueItem*`
9. **Session-notes form approval is scoped per screen number via a user-level XML setting, not the general
   permission system.** `FormApprovalManager.GetActiveFormApprovalScreenNumsWithAdminStatus`/
   `GetFormApprovalScreenUserForLoggedInUserOptions` read `OldUserSetting.SETTING_FormApprovalOptions`
   (`IList<FormApprovalOptions>`, one entry per screen: `IsEnabled`, `ExemptGroupIds`, `SupervisorGroupIds`) —
   whether a given logged-in user sees approval UI for a screen, and whether they act as supervisor or trainee
   on it, is derived from this per-screen, per-group configuration, not from `ViewScreen`/`ModifyScreen`. `[CODE]`
10. **A WinForms-side per-field control implementation is referenced but not present in this decompile.**
    `eControlCode`'s `DynamicControlAttribute` carries a WinForms control class string (e.g.
    `TechnoPro.Common.UI.WinForms.DynamicFormsControls.Controls.DynamicCheckbox`) for several control types, but
    no `Common.UI.WinForms.DynamicFormsControls` project exists anywhere among the 255 top-level folders — the
    same gap as Phase 1's "desktop client .exe not found" finding; the web-side renderer
    (`Common.UI.Web.DynamicControls`) is fully present and real. `[CODE]`/`[NEEDS-HUMAN]`
11. **Live DB evidence confirms Business rule 1's one-table-family-per-postfix pattern generalizes to every
    `eDynamicFormType` member, and resolves most of old Open question 3.** Every postfix in the 18-member enum
    (Statuses) has a confirmed `maininfo{postfix}`/`otherinfo{postfix}`/`datetimeinfo{postfix}`/`imageinfo{postfix}`
    table quartet in the live schema, and — for essentially every postfix — a dedicated `{postfix-ish}data2`
    reporting VIEW that flattens the quartet into one row-per-value shape (decoding lookups, radio/checkbox/file
    rendering, staff-name resolution for `StaffComboBox`) — exactly the mechanics CW-M16-007's
    `CrossReferenceDataIntoSingleTable`-family operations describe. See the new "Full dynamic-form-type
    inventory" table under Data model for the complete, per-postfix confirmation. `[CODE: live schema export +
    05-object-definitions1.json]`
    The second, smaller `per*data` family Business rule 2 flagged as unreconciled (`perappdata`,
    `perinstructordata`, `perinventorydata`, `perinvigilatordata`, `perstudentdata`, `pjadata`, `pjcdata` — no
    trailing "2") turns out to be **mostly not live**: only `perappdata` and `perstudentdata` (bare, no "2")
    actually exist in the live schema, both as VIEWS dated 2012-10-18 — the same vintage as the original schema,
    and near-certainly an older generation that `DynamicFieldDAO`'s control-existence-check queries were written
    against before the `*data2` views existed. `perinstructordata`, `perinventorydata`, `perinvigilatordata`,
    `pjadata`, and `pjcdata` (bare, no "2") **do not exist anywhere in the live database** — neither as base
    tables (`01-tables-and-columns.csv`) nor as views/procs/functions (`04-all-procedures-views-functions.csv`).
    Only their `*2`-suffixed counterparts do. Whether `DynamicFieldDAO`'s hardcoded SQL for those 5 types
    actually already includes the "2" (most likely — easy to lose a trailing literal when reading a
    `string.Format` template across multiple source lines) or genuinely targets a now-missing object is
    `[NEEDS-HUMAN]` — but either way, the live schema closes the table-existence half of Open question 3.
    `[CODE: live schema export]`
    Separately, **`pjcdata2` is not a distinct postfix at all.** Read in full, it is a redundant/legacy VIEW
    that joins the exact same `infopm`/`maininfopm`/`otherinfopm`/`datetimeinfopm`/`imageinfopm` tables as
    `pmdata2` (i.e. `PerDate`/"PM"), just without `pmdata2`'s newer `StaffComboBox`-name-resolution and
    `SpecialControlType` output columns — the two view bodies are otherwise line-for-line the same query. No
    `MainInfoPJC`/`OtherInfoPJC`/`DateTimeInfoPJC`/`ImageInfoPJC`/`InfoPJC` table exists anywhere in the live
    schema. `[CODE: view dbo.pjcdata2, view dbo.pmdata2, live schema export]`
12. **Two `eDynamicFormType`-shaped postfixes exist at the DB level that were not among the 18 enum members
    found in the Phase 1-3 C# pass**, both provisioned through the exact same generic table-generation mechanism
    (identical `DataID`/`ScreenNum`/`personID`/`controlID`/`ControlValue`[/`appointmentID`] column shape as every
    confirmed postfix) and both completely unused live (0 rows in all four tables):
    - **`Hide`/`Hide2`** — `MainInfoHide`/`OtherInfoHide`/`DateTimeInfoHide`/`ImageInfoHide` and an identically
      shaped `Hide2` quartet. The live schema also has a `people_hide` table (`archiveid` PK, encrypted
      `firstname`/`middlename`/`lastname`/`student_no` stored as `varbinary`, `isactive`, `dateadded`/`whoadded`,
      `daterestored`/`whorestored`) — a soft-delete/suppress-a-person-record mechanism. `[INFERRED]` `Hide`/
      `Hide2` are the dynamic-form fields captured on whatever screen drives that hide/restore workflow (e.g. a
      reason code or authorization note), with `Hide2` most likely a second schema generation of one type
      rather than a distinct one — the same generational-replacement pattern confirmed for `PSArchive`→
      `PsArchive2` (Business rule 13). No module file documents `people_hide`/`Hide`/`Hide2` as of this pass;
      the table's shape points at **M01 (People/accounts/identity)** as the most likely home. `[NEEDS-HUMAN]`
      to confirm the actual `eDynamicFormType` member name(s) and whether `Hide`/`Hide2` are sequential
      generations or concurrently-used siblings.
    - **A postfix spelled `pie` in table names** (`maininfopie`/`otherinfopie`/`datetimeinfopie`/`imageinfopie`,
      decoded by view `perinvigilatordata2`) — same generic shape, `appointmentID` present and nullable. M08
      (Test/exam booking)'s `Sitting`/`Proctor` model already has a confirmed `invigilator` role with no
      dynamic-form-driven extra fields documented there. `[INFERRED]` this is a `PerInvigilator`-style type for
      admin-definable extra fields on an invigilation sitting, cross-referenced to **M08**; not mentioned in
      M08's file as of this pass. `[NEEDS-HUMAN]` to confirm the exact enum member name/value. `[CODE: live
      schema export]`
13. **PerStudent dynamic-form edit history has three uncoordinated generations of archive tables, and the one
    confirmed reporting view reads the middle, now-frozen generation.** Three separately-named table families
    all store "old value of a PerStudent dynamic-form field, plus who changed it and when": `archive_maininfops`/
    `archive_otherinfops`/`archive_datetimeinfops`/`archive_imageinfops` (37,785/66,675/21,153/0 rows — oldest
    naming style, prefix not suffix), `MainInfoPSArchive`/`OtherInfoPSArchive`/`DateTimeInfoPSArchive`/
    `ImageInfoPSArchive` (33,633/29,036/11,085/909 rows — the generation actually read by view
    `perstudentarchivedata2`, confirmed by its `FROM imageinfopsarchive ... UNION maininfopsarchive ...` body),
    and `MainInfoPsArchive2`/`OtherInfoPsArchive2`/`DateTimeInfoPsArchive2`/`ImageInfoPsArchive2` (129,664/
    212,452/**6,333,745**/6,048 rows — by far the largest, and given the row-count gap, almost certainly the
    generation actually being written to today). **No view was found reading the `*PsArchive2` generation** —
    the only confirmed audit-history reporting path (`perstudentarchivedata2`) is pointed at a generation that
    looks frozen relative to it. `eDynamicDataChangeAction` (`Unknown`/`Added`/`Modified`/`Deleted`, already
    listed under Statuses) is almost certainly the enum driving what gets written into whichever generation is
    live. The same prefix-style archive also exists for Accommodation — `archive_MainInfoAccommodationPS`
    (361,566 rows, larger than the live `MainInfoAccommodationPS` table itself at 294,419),
    `archive_OtherInfoAccommodationPS` (6,850), `archive_DateTimeInfoAccommodationPS` (30,451) — Accommodation's
    history was never migrated past the oldest generation. `PerInventory` ("PI") has its own, separate
    `MainInfoPIArchive`/`OtherInfoPIArchive` (11/433 rows) in the suffix style (no prefix-style, no "2"
    generation). No archive tables of any generation were found for `InstructorPM`, `OnlineForm`, `Survey`, or
    `Intake`. `[CODE: view dbo.perstudentarchivedata2, live schema row counts]`
14. **A generic per-screen "has this context got any data, and when was it last touched" tracker table sits
    alongside the four value tables, shared across postfixes.** `ScreenData` (`ScreenDataID` PK, `ScreenNum`,
    `personID`, nullable `appointmentID`, `dateModified`, `whoModified`; 75,013 rows — one of the more heavily
    used Dynamic Forms tables) is read by at least `CaseDAO.LoadCasesForDisplayForStudent` (M03) as an existence
    check, independent of which of the four value tables actually holds the field data. `ScreenDataAnonymous`
    (same shape, no `appointmentID` — 0 rows) and `ScreenDataAnonymous2` (0 rows, presumably a second generation
    mirroring the `*Archive`→`*Archive2` pattern) are the `Anonymous`-postfix equivalents. This is a new,
    previously-undocumented piece of the generic engine's own schema, distinct from `screens`/`dynamiccontrols`/
    `dynamicscreencontrols`. `[CODE: live schema export; cross-referenced via M03's CaseDAO usage]`
15. **Live row counts show most non-core `eDynamicFormType` postfixes are essentially unused in this production
    database.** `Anonymous` ("AN"), `PerWaitingList` ("WL"), `PerAltFormat` ("PAF"), `PerCase` ("PC"),
    `PerJustAppointment` ("PJA"), the unlisted "pie" postfix, and `Hide`/`Hide2` all show **0 rows** across
    every one of their Main/Other/DateTime/Image tables. `Survey` fares no better — its 4 value tables are all 0,
    and the `Survey` definition table itself has **0 rows** (no survey has ever been configured at this
    institution), along with `people_survey` (0 submissions). `OnlineForm` is barely better: 7 form definitions,
    4 submissions (`people_onlineform`), `MainInfoOnlineForm`=6, `OtherInfoOnlineForm`=4. `PerInventory` ("PI")
    and `PerAltFormat` ("PAF") both show effectively no generic-dynamic-form usage either (`MainInfoPI`=11 rows),
    consistent with M14's finding that the real alt-format/inventory data lives in the dedicated
    `AlternativeFormat_*`/`InventoryV2_*` schemas instead. By contrast `AccommodationPS` (294,419 live rows),
    `PS`/`PerStudent` (48,863), `InstructorPM` (130,721), and `PA`/`PerAppointment` (`ImageInfoPA` alone has
    124,076 rows, vs. 133/130 in Main/Other — heavy file/picture-type control usage) are all clearly live,
    heavily used form types. This is a strong usage-signal confirmation of Business rule 5 (Online Forms/
    Surveys "same engine twice") and feeds directly into Open question 6 and a new Pain point below. `[CODE:
    live schema row counts, 06-row-counts.csv]`
16. **`FormApproval` and Custom Forms' data-capture tables are all empty in the live database, strengthening two
    existing findings.** `FormApproval`, `FormApprovalComment`, and a third, previously undocumented physical
    table `FormApprovalSignature` are all **0 rows** — directly corroborating Open question 1's "no UI entry
    point found" with a usage-level confirmation: the session-notes approval workflow has never produced a
    single row at this institution, regardless of whether a UI exists for it elsewhere. Likewise `CustomForm`,
    `CustomDataInstance`, `CustomDataPerStudent`, `CustomDataPerSemester`, `CustomDataPerDate`, `CustomListItem`,
    `CustomListGroup`, and `CustomPerDateEntry` are **all 0 rows**. This doesn't contradict Business rule 3's
    code-level finding that `CustomDataManager` is reachable and wired up in-process from Vets (that finding is
    about what the code can do, confirmed by reading it) — it shows that even that one confirmed-live path has
    captured zero real data at this institution to date. `[CODE: live schema row counts]`

## Data model

**Dynamic Forms core**

| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `DynamicForm` (`DynamicFormBase`) | ScreenNum | int (PK=Id) | The form/screen's identity | Also the join key everywhere |
| | FormType | eDynamicFormType | Which table family + context columns this form uses | |
| | Title / SecondaryTitle | string | Display title(s) | |
| | IsEnabled / ShowAsButton | bool | Visibility toggles | |
| | SubForm | DynamicForm | Optional nested sub-form | |
| | CSharp_FormLoad/FormSave/Misc | string | Optional compiled C# hooks | See CW-M16-009 |
| | ColumnWidthPercent / BottomLess / GroupName / icons | various | Layout/grouping metadata for the designer | |
| `DynamicField` | ControlId | int (PK=Id) | The control's identity, global across all screens | |
| | ControlCode | eControlCode | Control type — drives rendering class + storage location + typed data-item class | |
| | ControlCaption / ControlName / OrderNum | string/int | Label and screen position | |
| | Args | Dictionary\<string,string\> | Free-form per-control extra config | |
| | Setting1-4 / Setting4String / Mask | int/string | Generic per-control-type parameters (meaning depends on ControlCode) — e.g. one `SettingN` slot doubles as the "is this field encrypted" flag per `eDynamicControlPropertyEncryptionProperty` | |
| | EnforceMethod | eEnforceType | Optional / Warning / Error — validation strictness | |
| | SpecialControlType | eSpecialControlType | Tags a handful of controls for cross-module meaning (e.g. Tutoring) | |
| `DynamicData` | DataId | int (PK=Id) | One captured value | |
| | Field | DynamicField | Which control this is a value for | |
| | Value / SecondaryValue | object | The captured value(s) | |
| | ValueId | int | FK into a list item, for DropList/RadioGroup | |
| `DynamicDataContext` | PrimaryId / SecondaryId | int | The `(PersonId, CourseId/AppointmentId/queue-item-id)` scoping key for a load/save call | |
| `DynamicDataItemBase<T>` (+ ~20 typed subclasses: Checkbox, Textbox, DropListGeneral, DateChooser, RadioButtonGroup, StaffDropList, FileList(+Row), Picture, RichTextbox, MultiLineTextbox, MultiCheckbox(+WithText/WithDroplist), ListView(+Row), BinaryFile, Accommodation-Checkbox/Textbox/DateChooser/DropList) | Field / Value | DynamicField / T | Typed read/write wrapper per `eControlCode.DynamicDataItemClass`; grouped here rather than enumerated individually per the module's scope note | `IDynamicDataSerializableItem` |
| `DynamicListGroup`/`DynamicListItem` | — | — | Option-list source for DropList/RadioGroup controls | tables `lookupgroups`/`lookuplists` |
| `FormApprovalForAppointment` | FormApprovalId | Guid (PK) | One approval case | |
| | ScreenNum / StudentPersonId / AppointmentId | int | What screen, whose notes, which appointment | |
| | CurrentState | eFormApprovalState | See state diagram | |
| | Comments | list of `FormApprovalComment` | Audit trail of status-change comments | |
| | ApprovalInfo | `FormApprovalApprovedInfo` | Who approved and when | |
| `AccommodationLetterGenerateContext` | StaffPersonId/StudentPersonId/InstructorId/AlternateContactId | int | Who's involved | |
| | LuCourseIds | list of int | Which courses the letter covers | |
| | LetterType/WhoGeneratingFor/OutputType | enums | See Statuses | |

**Custom Forms**

| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `CustomForm` | CustomFormId | Guid (PK) | The form's identity | Table `CustomForm` |
| | Xml | string | The entire field layout as one XML document | Parsed/built by `Common.Converter.CustomFormControls.*` |
| | Title / IsHidden | string/bool | | |
| `CustomDataInstance` | DataInstanceId | Guid (PK) | One field definition | |
| | DataType | eCustomDataPrimitiveType | String/Int/File/Boolean/DateTime/ListItem/BooleanNullable | |
| | Purpose | eCustomDataPurposeCode | None/PrimaryEmail/Phone/VeteranChapter/VeteranAdministratorStatus/VeteranCounsellorStatus | |
| `CustomDataHolder` (+ Boolean/BooleanNullable/DateTime/File/Int/ListItem/String subclasses) | DataInstanceId / DataType | Guid/enum | One typed captured value | Grouped in a `CustomDataHolderCollection` |
| `CustomDataSet` | Data / Context | list / `CustomDataContext` | A batch of values plus which context table they belong to | Context subtypes: PerStudent/PerSemester/PerDate |
| `CustomListItem`/`CustomListItemGroup` | ListItemId/ItemCaption/OrderNum | Guid/string/int | Option-list items for CustomForms' own DropList/RadioGroup-equivalent controls | |

**Online Forms / Surveys** (identical shape, shown once)

| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `OnlineForm`/`Survey` | OnlineFormId/SurveyId | int (PK=Id) | Definition identity | Table `OnlineForm`/`Survey` |
| | Title/Description/ShortCode | string | | |
| | Form | DynamicForm | The backing screen | |
| | UseWizard/RequiresLogin/CanOnlyBeFilledInOnce/Captcha | bool/bool/bool/int | Submission behaviour flags | |
| | StartDate/EndDate | DateTime? | Active window | |
| | RestrictedToGroup | Group | Optional visibility restriction | |
| | Student/StaffEmailConfirmationTemplateId | int | Mail-merge templates (M17) | |
| `OnlineFormQueueItem`/`SurveyQueueItem` | PeopleOnlineFormId/PeopleSurveyId | int (PK=Id) | One submission | Table `people_onlineForm`/`people_survey` |
| | Student/AssignedCounsellor | BasicPerson | | |
| | Status | OnlineFormStatus/SurveyStatus (wraps `eOnlineFormStatusType`/`eSurveyStatusType`) | | Table `people_onlineform_status`/equivalent |
| | DateEntered/StudentEmail/StaffNote | DateTime/string/string | | |

**Workflows**

| Entity | Field | Type | Meaning |
|---|---|---|---|
| `Workflow` | ProgressSteps | `ProgressStep[]` | The whole feature |
| `ProgressStep` | ProgressStepId | Guid (PK) | |
| | WorkflowType | eWorkflowType | Unknown / Vets |
| | Title/Description/ProgressStepNumber/ProgressStepTotalCount | string/string/int/int | "Step N of Total" display data |

### Full dynamic-form-type inventory (confirmed via live DB export)

Every postfix below was confirmed against the live production schema (`FeatureMap/data-model/db-export/`):
column shape in `01-tables-and-columns.csv`, object existence/type in `04-all-procedures-views-functions.csv`,
view bodies in `05-object-definitions1.json`, and liveness in `06-row-counts.csv` (Main/Other/DateTime/Image
row counts, in that order). "Owning/consuming module" names which other module file produces or primarily
consumes this postfix's data — see Integrations and jobs for the per-module cross-reference notes. `[CODE]`
unless marked otherwise.

| Postfix | `eDynamicFormType` member | Real-world feature | Main / Other / DateTime / Image rows | Reporting view(s) | Owning/consuming module | Tag |
|---|---|---|---|---|---|---|
| `PS` | `PerStudent`, `PerStaff` | Generic per-student/per-staff screens — whichever feature staff define a "PerStudent" screen for (session notes, checklists, M03's assigned-counsellor staff-drop-list field, etc.) | 48,863 / 106,202 / 25,465 / 5,769 | `perstudentdata2` (+ legacy `perstudentdata`, 2012) | Generic/cross-cutting — no single owner; concrete consumers include M03 | [CODE] heavily live |
| `PA` | `PerAppointment`, `PerStaffAppointment`(=20) | Per-appointment custom fields | 133 / 130 / 0 / 124,076 | `perappdata2` (+ legacy `perappdata`, 2012) | M05 (appointments-core) — M05's own file already says these tables are "owned by M16" | [CODE] live; heavy Image usage (file/picture controls) |
| `AN` | `Anonymous` | Likely predecessor to OnlineForm/Survey for anonymous web submissions, now superseded | 0 / 0 / 0 / *(no Image table provisioned)* | *(no `data2` view found)* | Generic/M16 | [CODE] table exists, 0 rows; [INFERRED] history |
| `AccommodationPS` | `Accommodation`, `AccommodationTemplateOnly` | Accommodation records (course-scoped or template-only) | 294,419 / 4,304 / 6,215 / 0 | `accommodationdata`, `accommodationdataactive` (active-only, `screennum=4`), `accommodationtemplateorcourse` (course-vs-template resolver) | M04 (accommodations-requests) | [CODE] by far the heaviest-used type; see also `AccommodationsTest`/`accommodationstestdata` (M08 exam-sitting snapshot, 225,755 rows) and Business rule 13 |
| `PM` | `PerDate`(=25) | Per-date recurring entries ("PerDateEntry", CW-M16-008); header table `InfoPM` | 11,229 / 7,845 / 3,524 / 7 (header `InfoPM` = 2,826) | `pmdata2` (+ redundant alias `pjcdata2`, see Business rule 11) | Generic (various screens) / M16 itself | [CODE] live |
| `InstructorPM` | `PerInstructor`(=30) | Per-appointment instructor-side fields | 130,721 / 53,128 / 0 / 0 | `perinstructordata2` | M12 (instructor-portal) — not yet cross-referenced there | [CODE] live; [INFERRED] owner |
| `PC` | `PerCase`(=51) | "Case" (incident/complaint-style) fields; header `InfoPC` + bridge `InfoPCpeople` | 0 / 0 / 0 / 0 (header `InfoPC` = 3, `InfoPCpeople` = 0) | `pcdata2` | M03 (intake-cases-files) — already fully documented there (`CaseDAO`, `eCaseClientType`) | [CODE] confirmed; essentially dormant (3 cases ever created, 0 people ever linked) |
| `WL` | `PerWaitingList`(=210) | Per-waiting-list-entry fields | 0 / 0 / 0 / 0 (header `WaitingList` = 0) | *(no `data2` view found)* | M05 (appointments-core) — M05's own ER diagram already cross-references these 4 tables to `eDynamicFormType.PerWaitingList=210` | [CODE] confirmed, zero live usage |
| `PI` | `PerInventory`(=220) | Per-inventory-item fields, alongside M14's own fixed `InventoryV2_*` schema | 11 / 421 / 0 / 0 (+ `PIArchive` 11 / 433 / 0 / 0) | `perinventorydata2` | M14 (altformat-inventory) | [CODE] confirmed, negligible usage — real inventory data lives in `InventoryV2_*` instead |
| `Survey` | `Survey`(=250) | Self-service survey | 0 / 0 / 0 / 0 | `persurveydata2` | M16 itself | [CODE] confirmed; `Survey` definition table and `people_survey` are both 0 rows — never configured at this institution |
| `OnlineForm` | `OnlineForm`(=255) | Self-service online form | 6 / 4 / 0 / 0 | `peronlineformdata2` | M16 itself | [CODE] confirmed; 7 form definitions, 4 submissions — negligible but non-zero |
| `PAF` | `PerAltFormat`(=260) | Per-alt-format-request fields | 0 / 0 / 0 / 0 (+ `PAFArchive` all 0) | `peraltformatdata2` | M14 (altformat-inventory) | [CODE] confirmed, zero usage — real data in `AlternativeFormat_*` tables |
| `PJA` | `PerJustAppointment`(=270) | Appointment-only fields; `pjadata2`'s own SELECT re-labels `appointmentid` as `PersonID`, confirming the appointment (not a person) is the operative key even though `MainInfoPJA` has its own `personID` column | 0 / 0 / 0 / 0 | `pjadata2` | M05 (appointments-core) — not yet cross-referenced there | [CODE] confirmed, zero usage; [INFERRED] owner |
| `Intake` | `PerIntake`(=230) | Student intake/registration form fields | 15,830 / 19,277 / 18 / 5,389 | `perintakedata2` **and** `intakedata2` — two parallel live read-paths (`IntakeAccountDAO` vs. stored proc `LoadIntakeData`), not legacy-vs-current; see M03's own Pain points for the full story | M03 (intake-cases-files) — already fully documented there | [CODE] confirmed, live |
| *(none — "PJC")* | *not a real postfix* | `pjcdata2` is a redundant view alias reading `PerDate`'s own tables (see Business rule 11) | — (shares `PM`'s tables above) | `pjcdata2` (alias only) | same as `PM` | [CODE] resolved: no distinct table family exists |
| `Hide` | *no confirmed enum member name* | Fields on the "hide/suppress a person record" workflow (`people_hide`) | 0 / 0 / 0 / 0 | *(no `data2` view found)* | M01 (people-accounts-identity), inferred — not yet cross-referenced there | [CODE] table+columns confirmed generic shape; [NEEDS-HUMAN] enum name; [INFERRED] feature/owner |
| `Hide2` | *no confirmed enum member name* | Same workflow as `Hide`, likely a 2nd schema generation of one type | 0 / 0 / 0 / 0 | *(no `data2` view found)* | same as `Hide` | same caveats as `Hide` |
| `pie` (table-name spelling) | *no confirmed enum member name* | Per-invigilation-sitting fields | 0 / 0 / 0 / 0 | `perinvigilatordata2` | M08 (test-exam-booking), inferred — not yet cross-referenced there | [CODE] table+columns confirmed generic shape; [NEEDS-HUMAN] enum name; [INFERRED] feature/owner |

```mermaid
erDiagram
    SCREEN {
        int ScreenNum PK
        string FormType "eDynamicFormType - selects which postfix's table family below"
        string Title
        bool IsEnabled
    }
    DYNAMIC_CONTROL {
        int ControlId PK
        string ControlCode "eControlCode - selects StorageLocation"
        int Setting1
        int Setting3 "often encryption flag"
    }
    LOOKUP_LIST { int ListId PK }
    LOOKUP_LIST_ITEM { int ItemId PK }
    SCREEN_DATA {
        int ScreenDataID PK
        int ScreenNum FK
        int PersonID FK
        int AppointmentID FK "nullable"
        datetime DateModified
    }
    VALUE_TABLE_FAMILY {
        int DataId PK
        int PersonId FK
        int ControlId FK
        int ScreenNum
        int AppointmentId "secondary context - meaning varies by postfix, see inventory table above"
        variant ControlValue "int/varbinary/datetime/varbinary+metadata depending on which of the 4 tables"
    }
    ARCHIVE_VALUE_TABLE_FAMILY {
        int ArchiveDataId PK
        int PersonId
        int ControlId
        variant OldControlValue
        datetime DateEntered
        int WhoEntered
        bool WasDeleted
    }
    ONLINE_FORM {
        int OnlineFormId PK
        int ScreenNum FK
        bool RequiresLogin
    }
    ONLINE_FORM_SUBMISSION {
        int PeopleOnlineFormId PK
        int OnlineFormId FK
        int PersonId FK "nullable - anonymous allowed"
        int StatusId FK
    }
    SURVEY {
        int SurveyId PK
        int ScreenNum FK
    }
    SURVEY_SUBMISSION {
        int PeopleSurveyId PK
        int SurveyId FK
        int PersonId FK
        int StatusId FK
    }
    FORM_APPROVAL {
        guid FormApprovalId PK
        int ScreenNum FK
        int StudentPersonId FK
        int AppointmentId FK
        string CurrentState "eFormApprovalState - 0 live rows"
    }
    FORM_APPROVAL_COMMENT { guid FormApprovalId FK }
    FORM_APPROVAL_SIGNATURE { guid FormApprovalId FK }
    CUSTOM_FORM {
        guid CustomFormId PK
        string Xml "whole schema, one document - 0 live rows"
    }
    CUSTOM_DATA_INSTANCE {
        guid DataInstanceId PK
        string Purpose "incl. 3 Vets-specific values - 0 live rows"
    }
    CUSTOM_DATA_PER_STUDENT { int PersonId FK guid DataInstanceId FK }
    PERSON { int PersonId PK }

    SCREEN ||--o{ DYNAMIC_CONTROL : "placed on (dynamicscreencontrols)"
    SCREEN ||--o{ SCREEN_DATA : "existence/freshness tracker, one row per context (75,013 rows live)"
    DYNAMIC_CONTROL ||--o{ VALUE_TABLE_FAMILY : "value in maininfo{postfix}/otherinfo{postfix}/datetimeinfo{postfix}/imageinfo{postfix}"
    VALUE_TABLE_FAMILY ||--o{ ARCHIVE_VALUE_TABLE_FAMILY : "edit/delete history - postfix-dependent, up to 3 uncoordinated generations for PS (Business rule 13)"
    DYNAMIC_CONTROL ||--o{ LOOKUP_LIST : "DropList/RadioGroup source"
    LOOKUP_LIST ||--o{ LOOKUP_LIST_ITEM : contains
    PERSON ||--o{ VALUE_TABLE_FAMILY : owns
    SCREEN ||--|| ONLINE_FORM : wraps
    ONLINE_FORM ||--o{ ONLINE_FORM_SUBMISSION : "filled in as"
    ONLINE_FORM_SUBMISSION ||--o{ VALUE_TABLE_FAMILY : "data keyed (PersonId, PeopleOnlineFormId) - postfix OnlineForm"
    SCREEN ||--|| SURVEY : wraps
    SURVEY ||--o{ SURVEY_SUBMISSION : "filled in as - postfix Survey, 0 live rows"
    SCREEN ||--o{ FORM_APPROVAL : "gates sign-off for - 0 live rows"
    FORM_APPROVAL ||--o{ FORM_APPROVAL_COMMENT : has
    FORM_APPROVAL ||--o| FORM_APPROVAL_SIGNATURE : has
    CUSTOM_FORM ||--o{ CUSTOM_DATA_INSTANCE : "defines (no UI caller found, 0 live rows)"
    CUSTOM_DATA_INSTANCE ||--o{ CUSTOM_DATA_PER_STUDENT : "value captured in (Vets only, in-process; 0 live rows)"
    PERSON ||--o{ CUSTOM_DATA_PER_STUDENT : owns
```

Short reference (see the full inventory table above for row counts/owners): **live/heavily used** —
`PS`, `PA`, `AccommodationPS`, `PM`, `InstructorPM`, `Intake` — **negligible** — `PI`, `OnlineForm` —
**zero live rows** — `AN`, `WL`, `PAF`, `PC`, `PJA`, `pie`, `Hide`, `Hide2`, `Survey` — **not a real postfix** —
`PJC` (alias of `PM`).

### Entity <-> table mapping

Entities/DTOs from this module's Data model tables above against their confirmed live table(s)/view(s):

| Entity / DTO | Group | Live table(s) / view(s) | Notes |
|---|---|---|---|
| `DynamicForm` (`DynamicFormBase`) | Dynamic Forms core | `screens` | PK `ScreenNum`; 42 rows live |
| `DynamicField` | Dynamic Forms core | `dynamiccontrols`, `dynamicscreencontrols` | 4,396 / 2,391 rows live |
| `DynamicData` (generic) | Dynamic Forms core | `maininfo{postfix}`/`otherinfo{postfix}`/`datetimeinfo{postfix}`/`imageinfo{postfix}`, one quartet per `eDynamicFormType` member | See Full dynamic-form-type inventory above |
| *(existence/freshness tracker — not a DTO)* | Dynamic Forms core | `ScreenData` / `ScreenDataAnonymous` / `ScreenDataAnonymous2` | 75,013 / 0 / 0 rows; read by M03's `CaseDAO` |
| `DynamicListGroup`/`DynamicListItem` | Dynamic Forms core | `lookupgroups` / `lookuplists` | 133 / 668 rows |
| `PerDateEntry`/`PerDateEntryWithChildEntries` | Dynamic Forms core | `InfoPM` (header, 2,826 rows) + `maininfopm`/`otherinfopm`/`datetimeinfopm`/`imageinfopm` | CW-M16-008 |
| *(archived dynamic-form values — not a DTO)* | Dynamic Forms core | PS: `archive_maininfops`-family, `MainInfoPSArchive`-family, `MainInfoPsArchive2`-family (3 generations); AccommodationPS: `archive_MainInfoAccommodationPS`-family; PI: `MainInfoPIArchive`/`OtherInfoPIArchive` | See Business rule 13 — generations not reconciled |
| `FormApprovalForAppointment` | Dynamic Forms core | `FormApproval`, `FormApprovalComment`, `FormApprovalSignature` | All 0 rows live |
| `AccommodationLetterGenerateContext` | Dynamic Forms core | *(no dedicated table — parameter object only)* | Rendering is M17 |
| `CustomForm` | Custom Forms | `CustomForm` | 0 rows live |
| `CustomDataInstance` | Custom Forms | `CustomDataInstance` | 0 rows live |
| `CustomDataHolder`/`CustomDataSet` | Custom Forms | `CustomDataPerStudent` / `CustomDataPerSemester` / `CustomDataPerDate` | All 0 rows live |
| `CustomListItem`/`CustomListItemGroup` | Custom Forms | `CustomListItem` / `CustomListGroup` | 0 rows live; DB table is `CustomListGroup` (no "Item" infix) vs. the DTO's `CustomListItemGroup` |
| `OnlineForm` | Online Forms | `OnlineForm` | 7 rows live |
| `OnlineFormQueueItem` | Online Forms | `people_onlineform`, `people_onlineform_status` | 4 / 7 rows live |
| `Survey` | Surveys | `Survey` | 0 rows live |
| `SurveyQueueItem` | Surveys | `people_survey`, `people_survey_status` | 0 / 7 rows live |
| `Workflow`/`ProgressStep` | Workflows | *(no table found — confirmed again; `WorkflowDAO`'s body has no `FROM`/`INTO` SQL text)* | See Business rule 4 |

## Statuses and state machines

**`eDynamicFormType`** (18 members — the table-family selector, see Business rule 1): `PerStudent` ("PS"),
`PerAppointment` ("PA"), `Anonymous` ("AN"), `Accommodation` ("AccommodationPS", course-scoped),
`AccommodationTemplateOnly` ("AccommodationPS", no course), `PerStaffAppointment`=20 ("PA"), `PerStaff` ("PS"),
`PerDate`=25 ("PM"), `PerInstructor`=30 ("InstructorPM"), `PerCase`=51 ("PC"), `PerWaitingList`=210 ("WL"),
`PerInventory`=220 ("PI"), `Survey`=250, `OnlineForm`=255, `PerAltFormat`=260 ("PAF"), `PerJustAppointment`=270
("PJA"), `PerIntake`=230 ("Intake"), `UnknownLegacy`=999999.

**`eControlCode`** (the control-type catalogue; ~49 members, most mapped 1:1 to a `DynamicDataItemClass`):
`Unknown`, `TextBox`, `CheckBox`, `DropList`, `RadioButton`(deprecated→reuses Checkbox), `Label`, `Date`, `Time`,
`HorizontalRule`, `BlankSpace`, `ListView`, `MyCheckBox`=12(deprecated), `MyTextBox`=11(deprecated), `Indent`=13,
`RadioGroup`, `FileList`=20, `Picture`, `DynamicTable`=25(deprecated→ListView), `PanelStart`=30, `PanelClose`,
`TabControlStart`, `TabPageStart`, `TabPageClose`, `TabControlClose`, `TableControl`=40(deprecated→ListView),
`ColumnBreak`=50, `StaffComboBox`=100, `SchoolYearChooser`=200, `MaskedTextBox`=300, `ListSelect`, `File`=400,
`MultiCheckBox`=500, `MultiCheckBoxText`=510, `MultiCheckBoxDropList`=520, `MultiLabelHeader`=530,
`RtfTextBox`=600, `MultiLineTextBox`=620, `AccommodationCheckBox`=700, `AccommodationTextBox`,
`AccommodationDatePicker`, `AccommodationDropList`, `FormSettings`=800, `DynamicControlsChooser`,
`MultiDatabaseitemChooser`, `InfoDisplayBox`, `CalcButton`, `PMTable`, `CaseComboBox`, `EmailHistory`,
`AppointmentHistory`. Each carries a `StorageLocation` (which of the 4 value tables it uses), an optional
encryption-flag mapping, and the web/WinForms rendering class.

**`eFormApprovalState`**: `Unknown`, `WaitingForTraineeToSign`, `WaitingForSupervisorToApprove`,
`WaitingForTraineeToUpdateNotes`, `Approved`.

```mermaid
stateDiagram-v2
    [*] --> WaitingForTraineeToSign : CreateFormApprovalForm, no signature yet [INFERRED initial state]
    WaitingForTraineeToSign --> WaitingForSupervisorToApprove : CreateFormApprovalForm with trainee signature
    WaitingForSupervisorToApprove --> Approved : ApproveForm (requires supervisor signature)
    WaitingForSupervisorToApprove --> WaitingForTraineeToUpdateNotes : SendFormBackToTrainee
    WaitingForTraineeToUpdateNotes --> WaitingForSupervisorToApprove : ReSubmitFormApprovalForm
    Approved --> Approved : UnApproveFormApproval removes supervisor signature\n(status field itself not observed to change - see Pain points)
```

**`eAccommodationLetterGenerationForWhom`**: `ForStudent`, `ForInstructor`, `ForStaff`.
**`eAccommodationLetterGenerationOutputType`**: `Pdf`, `Html`.
**`eAccommodationLetterGenerationType`**: `Unknown`, `StudentLetter`, `ProfLetter`.
**`eAccommodationLetterInstructorViewType`**: `Unknown`, `SelfRegApproved`, `LetterWasGenerated`,
`SelfRegApprovedOrLetterWasGenerated`, `StudentHasNonExpiredAccommodations`.

**`eOnlineFormStatusType`** / **`eSurveyStatusType`** (identical 7-value sets): `New`, `PendingWorkingOnIt`,
`PendingButWaiting`, `PendingWithProblem`, `Hold`, `ClosedComplete`, `ClosedIncomplete`. **Not an enforced state
machine** — `UpdateOnlineFormQueueItemStatus`/equivalent accepts any status id with no transition validation;
staff can set a submission directly to any of the 7 values at any time.

**`eOnlineFormNotAvailableReason`** / **`eSurveyNotAvailableReason`** (identical sets, traced through code
flow rather than the enum file directly): `None`, `NotFound`, `Deleted`, `Disabled`, `MissingForm`,
`HasntStartedYet`, `AlreadyEnded`, `InvalidOnlineFormId`/`InvalidSurveyId` — the pre-render availability gate.

**`eWorkflowType`**: `Unknown`, `Vets` (2 members — see Business rule 4).

**Long tail (grouped, not individually enumerated per module scope)**: `eCustomControlType` (16 members:
Unknown + CheckBox/TextBox/DropList/RichTextBox/RadioGroup/GroupBox/Label/Captcha/BlankSpace/TextBoxNumber/
File/FileList/CustomYesNoChooser/GroupBoxPopup/TextBoxList), `eCustomDataPrimitiveType` (8: Unknown/String/Int/
File/Boolean/DateTime/ListItem/BooleanNullable), `eCustomDataPurposeCode` (6, see Business rule 3),
`eCustomDataStringTextType` (PlainText/Rtf), `eEnforceType` (Optional/Warning/Error), `eDynamicDataStorageType`
(`[Flags]` None/Encrypted/Compressed), `eDynamicDataStorageLocation` (`[Flags]` Unknown/MainInfo/OtherInfo/
DateTimeInfo/ImageInfo), `eDynamicDataContextColumnName` (Unknown/PersonId/AppointmentId/CourseId),
`eDynamicDataChangeAction` (Unknown/Added/Modified/Deleted=4), `eQueryType` (Unknown/Insert/InsertOrUpdate/
Update/Delete/Load), `eSpecialControlType`/`eSpecialControlTypeGroup` (2 real values, both Tutoring-related),
`eDynamicStudentReportInfoType` (M18 reporting tag, not opened in this pass).

## Workflows

**1. Staff defines a Survey/Online Form and its backing screen**
```mermaid
flowchart TD
    A[Staff: ScreenEditor or admin UI] --> B[CreateForm: DynamicForm + DynamicFields on a new ScreenNum]
    B --> C[Staff: CreateNewOnlineForm / CreateNewSurvey\nwraps the ScreenNum with title, wizard mode,\nlogin requirement, window, templates]
    C --> D[Form is listed to anonymous/student visitors\nvia GetActiveOnlineForms / equivalent]
```

**2. Public submission → staff triage** (identical for Online Form and Survey)
```mermaid
flowchart TD
    A[Visitor opens Form.aspx?id=N] --> B{eOnlineFormNotAvailableReason\n== None?}
    B -- no --> Z[Redirect to OnlineFormNotAvailable.aspx]
    B -- yes --> C{RequiresLogin?}
    C -- yes --> D[Resolve PersonId from session;\noptionally block if CanOnlyBeFilledInOnce\nand a prior submission exists]
    C -- no --> E[PersonId = NULL - anonymous]
    D --> F[Render screen via DynamicScreenLayout.ControlsToScreen]
    E --> F
    F --> G[Visitor fills fields, clicks submit]
    G --> H[Raw INSERT INTO people_onlineForm/people_survey\nget new queue-item id]
    H --> I[SaveOnlineFormDynamicData / SaveSurveyDynamicData\n- DynamicData keyed PersonId,QueueItemId]
    I --> J{Confirmation templates set?}
    J -- yes --> K[Email student and/or staff via mail-merge, M17]
    J -- no --> L[Redirect to thank-you page]
    K --> L
    L --> M[Staff: LoadOnlineFormQueueItems/LoadAllowedOnlineForms\nfiltered by their SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue]
    M --> N[Staff: UpdateOnlineFormQueueItemStaffNoteAndStatus]
```

**3. Session-notes form approval** (no confirmed UI entry point — mechanics only)
```mermaid
flowchart TD
    A[Trainee writes notes on a gated dynamic screen] --> B[CreateFormApprovalForm\noptionally with trainee e-signature]
    B --> C{Signed at creation?}
    C -- yes --> D[WaitingForSupervisorToApprove]
    C -- no --> E[WaitingForTraineeToSign]
    E --> F[Trainee signs later - no separate op traced\nbeyond CreateOrUpdateFormApprovalTraineeSignature]
    F --> D
    D --> G{Supervisor decision}
    G -- approve --> H[ApproveForm + supervisor signature -> Approved]
    G -- send back --> I[SendFormBackToTrainee -> WaitingForTraineeToUpdateNotes]
    I --> J[Trainee updates notes, ReSubmitFormApprovalForm]
    J --> D
```

## Notifications and documents

| Trigger | Recipient | Setting/source | Notes |
|---|---|---|---|
| Online Form submitted | Student | `OnlineForm.StudentEmailConfirmationTemplateId` | Mail-merge template (M17); sent via `IEmailClientManager.SendEmail` |
| Online Form submitted | Staff | `OnlineForm.StaffEmailConfirmationTemplateId` | Same mechanism |
| Survey submitted | Student/Staff | `Survey.Student/StaffEmailConfirmationTemplateId` | Identical to Online Form |
| Legacy Form A/B/C submitted | Student | `SURVEYS_Form_A/B/C_ConfirmationEmail` | Sent via `IEmailClientManager`, same template-driven mechanism |
| Accommodation letter batch run | Student/Instructor | Chosen `TemplateId` at run time | `AccommodationBatchLetterEmailsManager.SendLetters` — generation/merge mechanics are M17 |
| Session-notes approval status change | None confirmed | — | `FormApproval*Manager` only writes comments; no email-send call found in this pass |

## Permissions and settings

- **`UserPermissionEnum.ViewScreen`/`ModifyScreen`/`CreateScreen`** (`UserPermissionGroup.FORMS`,
  `PermissionSemantic.Form`) — the primary gate on every dynamic screen (forms, Accommodations, session notes,
  Online Form/Survey backing screens). A grant carries a *set of screen numbers*, checked via
  `PermissionManager.IsUserAllowedToViewScreen/ModifyScreen/CreateScreen(pid, screenNum)`. Already found gating
  dynamic-screen access generally in M01/M02; this module is its heaviest consumer. `[CODE]`
- **`OldUserSetting.SETTING_FormApprovalOptions`** (per logged-in user, XML `IList<FormApprovalOptions>`) —
  which screens have form-approval enabled for that user, which groups are exempt, which groups act as
  supervisor. Independent of `ViewScreen`/`ModifyScreen`. `[CODE]`
- **`OldUserSetting.SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue`** (per staff user, concatenated
  int list of allowed `OnlineFormId`s) — a second, independent gate on which Online Form queues a staff member
  may see/triage; enforced with `PermissionDeniedException` inside the manager layer, not just hidden in the
  UI. The Surveys queue mirrors this pattern (not independently confirmed to use the identical setting key,
  but the same code shape). `[CODE]`
- **`Setting.MODULES_ENABLED_OnlineForms`** + **`LicensingClientWebClientManager.IsModuleLicensed(Group.ONLINEFORMS)`**
  — module-level kill switch and license check on the public Online Form page; no equivalent explicit check was
  found in `survey.cs` for Surveys in this pass (`[NEEDS-HUMAN]` to confirm whether Surveys has its own
  module/license gate or relies on the same one). `[CODE]`/`[NEEDS-HUMAN]`
- **Settings groups**: `Group.SURVEYS=360000` (incl. the legacy `SURVEYS_Form_A/B/C_*` block: `_ScreenNum`,
  `_Title`, `_ConfirmationEmail`, `_CheckboxControlIndicatingOkToFillInNewForm`, one triplet per fixed form) and
  `Group.ONLINEFORMS=390000` (`ONLINEFORMS_StudentFilesIntro`, `ONLINEFORMS_ShowFormSubmissionStatus`,
  `_LastModifiedTime`). **No settings group exists for Dynamic Forms, Custom Forms, or Workflows themselves** —
  Dynamic/Custom Forms are configured entirely by creating rows (screens/controls or CustomForm/CustomDataInstance
  records), not through the app-settings catalogue. `[CODE]`
- No permission or setting specific to Custom Forms or Workflows authoring was found, consistent with those
  surfaces having no UI caller. `[CODE]`

## Integrations and jobs

- **M17 (Documents/email)**: Online Form/Survey/Form-A-B-C confirmation emails and the accommodation-letter
  batch run both hand off to mail-merge templates and `IEmailClientManager`/`TPMailMan` for actual rendering and
  SMTP delivery — this module only decides *when* to send and *which* template. `[CODE]`
- **M18 (Reports engine)**: `IDynamicDataForReports`'s cross-reference operations are the sanctioned way a
  report pulls dynamic-forms data as flat columns; `eDynamicStudentReportInfoType` tags the kind of summary
  info returned. `[CODE]`
- **M15 (Vets, not yet written)**: the sole confirmed consumer of Custom Forms' data-capture half
  (`CustomDataManager`) and the entity that `eWorkflowType`/`eCustomDataPurposeCode` were evidently built for,
  even though Vets bypasses `WorkflowManager` entirely and calls `CustomDataManager` in-process rather than via
  WCF. `[CODE]`
- **M03 (Intake, not duplicated here)**: the legacy "Form A/B/C" pages are referenced from
  `user/Intake/register.cs`, tying this module's oldest form mechanism into the intake/registration flow.
  `[CODE]`
- **Common.DynamicCompiler**: confirmed (Phase 1) as the runtime-compilation engine behind `DynamicForm`'s
  `CSharp_FormLoad/FormSave/Misc` hooks; this pass did not find the invocation site that actually runs the
  compiled code at form load/save time. `[NEEDS-HUMAN]`
- No scheduled/Hangfire job in this module's own code was found calling into any of these managers; the
  accommodation batch-letter run and Legacy save/load shim both look job-shaped but have no confirmed scheduled
  trigger (the batch-letter run's `TestingMode` parameter suggests it's actually staff-triggered on demand, not
  a cron job). `[CODE]`/`[NEEDS-HUMAN]`
- **Phase 4 cross-reference notes** (DB-evidence-driven; see the Full dynamic-form-type inventory table for
  detail — named here per-module so each module's own file can pick these up):
  - **M03 (Intake/Cases, already Phase-4-confirmed)**: `pcdata2`/`infopc`/`infopcpeople` (`PerCase`, "PC") and
    `maininfoIntake`-family/`intakedata2`+`perintakedata2` (`PerIntake`, "Intake") are M03's own, already fully
    documented DB objects — no gap to fill, just the cross-reference. `[CODE]`
  - **M04 (Accommodations, not yet Phase-4-confirmed as of this pass)**: owns `Accommodation`/
    `AccommodationTemplateOnly` ("AccommodationPS") — by far the heaviest-used dynamic-form type (294,419 live
    rows) — plus the newly-confirmed `accommodationdataactive`/`accommodationtemplateorcourse` views and the
    `archive_MainInfoAccommodationPS`-family history. `[CODE]`
  - **M05 (Appointments, already Phase-4-confirmed)**: M05's own file already cross-references
    `PerAppointment`/`PerStaffAppointment` ("PA") and `PerWaitingList` ("WL") back to this module ("owned by
    M16"); Phase 4 additionally surfaces `PerJustAppointment` ("PJA") as a likely-M05 type not yet
    cross-referenced there. `[CODE]`/`[INFERRED]`
  - **M08 (Test/exam booking)**: `AccommodationsTest`/`accommodationstestdata` (the exam-sitting snapshot of a
    student's accommodations) and the newly-found `pie`-postfix tables/`perinvigilatordata2` both plausibly
    belong in M08's invigilator/proctor domain — neither cross-referenced there yet. `[CODE]`/`[INFERRED]`
  - **M12 (Instructor portal)**: owns `PerInstructor` ("InstructorPM") — confirmed live (130,721/53,128
    Main/Other rows) — not yet cross-referenced in M12's own file. `[INFERRED]`
  - **M14 (Alt format/inventory, not yet Phase-4-confirmed)**: owns `PerAltFormat` ("PAF") and `PerInventory`
    ("PI") — both confirmed to exist but carry negligible/zero live rows; M14's own dedicated
    `AlternativeFormat_*`/`InventoryV2_*` schemas appear to hold the real data instead. `[CODE]`
  - **M01 (People/accounts/identity)**: the newly-found `people_hide`/`MainInfoHide`/`MainInfoHide2`
    (person-record hide/suppress workflow) most plausibly belongs here — not found cross-referenced in M01's
    own file as of this pass. `[INFERRED]`/`[NEEDS-HUMAN]`
  - **M21 (Audit/snapshots/lifecycle)**: the three-generation PerStudent/Accommodation archive-table confusion
    (Business rule 13) is squarely this module's territory and not yet cross-referenced there. `[CODE]`/
    `[NEEDS-HUMAN]`

## DB objects referenced

| Object | Type | Read/Write | Notes |
|---|---|---|---|
| `screens` | Table | Read/Write | One row per `DynamicForm`, PK = ScreenNum |
| `dynamiccontrols` | Table | Read/Write | One row per `DynamicField`, global control definitions |
| `dynamicscreencontrols` | Table | Read/Write | Places a control on a screen with ordering |
| `DynamicScreenControls` / `DynamicScreenNonDataControls` | View(s) | Read | Layout-helper projections used by `DynamicFormsDAO`/`DynamicFieldDAO` |
| `lookupgroups` / `lookuplists` | Tables | Read/Write | Option-list source for DropList/RadioGroup controls |
| `maininfo{postfix}` / `otherinfo{postfix}` / `datetimeinfo{postfix}` / `imageinfo{postfix}` | Tables (one family per `eDynamicFormType`: `ps`, `pa`, `an`, `accommodationps`, `pm`, `instructorpm`, `pc`, `wl`, `pi`, `survey`, `onlineform`, `paf`, `pja`, `intake`) | Read/Write | The core value storage (Business rule 1); `accommodationps` family detailed in M04 |
| `perappdata` / `perinstructordata` / `perinventorydata` / `perinvigilatordata` / `perstudentdata` / `pjadata` / `pjcdata` | Tables | Read | Second table family referenced by `DynamicFieldDAO` for control-existence checks; not fully reconciled with `eDynamicFormType` — see Open questions |
| `FormApproval` | Table | Read/Write | PK `FormApprovalId` (Guid); carries `CurrentState` |
| `FormApprovalComment` | Table | Write | Append-only comment/audit trail |
| `CustomForm` | Table | Read/Write | PK `CustomFormId` (Guid); whole schema in `Xml` column |
| `CustomDataPerStudent` / `CustomDataPerSemester` / `CustomDataPerDate` | Tables | Read/Write | The only live Custom Forms tables (Vets data capture) |
| `OnlineForm` | Table | Read/Write | Form definitions |
| `people_onlineForm` | Table | Read/Write | Submissions/queue items; PK `people_onlineFormId` |
| `people_onlineform_status` | Table | Read | Lookup for `eOnlineFormStatusType` |
| `Survey` | Table | Read/Write | Form definitions |
| `people_survey` | Table | Read/Write | Submissions/queue items; PK `people_surveyId` |
| `people_survey_status` (name inferred by symmetry with `people_onlineform_status`) | Table | Read | `[INFERRED]` |
| `splitorderids` | Table-valued function | Read | Generic CSV-of-ids splitter used across several DAOs here |
| `AppointmentTypes`, `common` | Tables | Read | Joined in for display context in `DynamicFieldDAO`/`OnlineFormQueueDAO` |
| `ScreenData` / `ScreenDataAnonymous` / `ScreenDataAnonymous2` | Tables | Read | Generic per-screen existence/freshness tracker (Business rule 14); 75,013 / 0 / 0 rows |
| `perappdata2`/`perinstructordata2`/`perintakedata2`/`perinventorydata2`/`perinvigilatordata2`/`peronlineformdata2`/`perstudentarchivedata2`/`perstudentdata2`/`persurveydata2`/`peraltformatdata2`/`pjadata2`/`pjcdata2`/`pmdata2`/`intakedata2`/`pcdata2` | Views | Read | The confirmed per-postfix "decode" reporting views (Business rule 11); see Full dynamic-form-type inventory table for which 4 base tables each reads |
| `accommodationdataactive` | View | Read | Active-only projection of `accommodationdata`, scoped to `screennum=4` |
| `accommodationstestdata` / `AccommodationsTest` | View / Table | Read | Exam-sitting snapshot of a student's accommodations (`ExamId` column); cross-references M08 — 225,755 live rows |
| `accommodationtemplateorcourse` | View | Read | Resolves whether a course uses its own or the template accommodation row |
| `MainInfoHide`/`OtherInfoHide`/`DateTimeInfoHide`/`ImageInfoHide` and `*Hide2` equivalents | Tables | Read/Write | Business rule 12; all 0 rows live |
| `maininfopie`/`otherinfopie`/`datetimeinfopie`/`imageinfopie` | Tables | Read/Write | Business rule 12; decoded by `perinvigilatordata2`; all 0 rows live |
| `people_hide` | Table | Read/Write | Person-record hide/suppress/restore audit table (Business rule 12) |
| `InfoPM` | Table | Read/Write | Header table for `PerDateEntry` (CW-M16-008); 2,826 rows |
| `InfoPC` / `InfoPCpeople` | Tables | Read/Write | Case header + people-bridge; owned by M03 (`CaseDAO`) |
| `WaitingList` | Table | Read/Write | Header table for `PerWaitingList`; owned by M05; 0 rows live |
| `archive_maininfops`/`archive_otherinfops`/`archive_datetimeinfops`/`archive_imageinfops`, `MainInfoPSArchive`-family, `MainInfoPsArchive2`-family | Tables | Read/Write | Three uncoordinated archive generations for PerStudent (Business rule 13) |
| `archive_MainInfoAccommodationPS`/`archive_OtherInfoAccommodationPS`/`archive_DateTimeInfoAccommodationPS` | Tables | Read/Write | Accommodation's own archive family (Business rule 13) |
| `MainInfoPIArchive`/`OtherInfoPIArchive` | Tables | Read/Write | PerInventory's own archive family (Business rule 13) |
| `FormApprovalSignature` | Table | Read/Write | Third physical table behind `FormApprovalForAppointment.ApprovalInfo`; 0 rows live, not previously listed |
| (No table found for `Workflow`/`ProgressStep`) | — | — | `WorkflowDAO.LoadWorkflowAsync`'s body is a compiler-generated async stub; no `FROM`/`INTO` SQL text was found, and it has no caller regardless — see Business rule 4 |

## UI entry points

| Page/control | Role | Purpose |
|---|---|---|
| `DynamicScreens/ScreenEditor` (+ `AdminTools/*Editor`) | Staff/admin (WinForms) | Design/edit dynamic-form screens and controls (CW-M16-001/002/027) |
| `ClockWorkWebAPIWeb/DynamicScreenLayout.cs` (`ControlsToScreen`, `SaveOnlineFormDynamicData`, `SaveSurveyDynamicData`) | — | Shared rendering/save engine called by both self-service pages below; not a page itself |
| `Common.UI.Web.DynamicControls.Controls.Ctrl{CheckBox,DatePicker,DropList,FileChooser,Label,Panel,RadioGroup,TextBox}` | — | Field-level web renderers per `eControlCode` (confirmed real, substantial — not dead scaffold) |
| `Common.UI.Web.DynamicForms.CtrlPerStudentData` | — | Composite control assembling a full PerStudent form from the field-level controls |
| `ClockWorkWeb/user/Forms/Form.aspx` (`Form.cs`) | Anonymous or Student | Public/self-service Online Form submission (CW-M16-019) |
| `ClockWorkWeb/user/Forms/FormList.aspx` / `FormListFeed.aspx` | Student | Lists available Online Forms |
| `ClockWorkWeb/user/Forms/OnlineFormNotAvailable.aspx` | Anonymous or Student | Unavailability message page (`eOnlineFormNotAvailableReason`) |
| `ClockWorkWeb/user/Forms/FormA.aspx` / `FormB.aspx` / `FormC.aspx` | Student | Legacy fixed per-student forms (CW-M16-021) |
| `ClockWorkWeb/user/survey/survey.aspx` (`survey.cs`) | Anonymous or Student | Public/self-service Survey submission (CW-M16-023) |
| `ClockWorkWeb/user/survey/SurveyNotAvailable.aspx` | Anonymous or Student | Mirrors `OnlineFormNotAvailable.aspx` |
| Staff Online Form/Survey queue triage screen | Staff | **Not found** as a distinct page in this decompile — the `OnlineFormQueueManager`/`SurveyQueueManager` operations it would call are confirmed, but no ASPX/controller referencing them was located; likely exists but outside the folders searched, or is a WinForms/`DynamicScreens` screen `[NEEDS-HUMAN]` |
| Session-notes form-approval UI (trainee sign / supervisor approve) | Trainee, Supervisor | **Not found anywhere** — see Open questions |
| Custom Forms designer (form/field/list-item authoring) | Staff/admin (intended) | **Not found anywhere** — see Business rule 3 |

Layout for all of the above = `[NEEDS-HUMAN]` (ASPX markup/Telerik configuration and WinForms designer layout
are not in the decompiled DLLs).

## Open questions [NEEDS-HUMAN]

1. **No UI entry point was found for the session-notes form-approval workflow** (`IFormApproval`/
   `IFormApprovalTrainee`/`IFormApprovalSupervisor`) in web, WinForms, or `DynamicScreens` code. Confirm with
   staff whether trainee/supervisor sign-off is actually used at UVic today, and if so, where the screen lives
   (a `DynamicScreens` screen not matched by name, or a part of the app not in this decompile). **Phase 4
   update**: live-DB row counts strongly support "not used" — `FormApproval`, `FormApprovalComment`, and
   `FormApprovalSignature` all have **0 rows** in production. `[CODE]` Still `[NEEDS-HUMAN]` to rule out a
   recently-reset/migrated database as the explanation instead.
2. **No UI entry point was found for Custom Forms' form/field/list-item authoring** (`ICustomForm`/
   `ICustomField`/`ICustomFormListItem`). Confirm whether any institution has ever defined a Custom Form through
   the running app, or whether every `CustomForm`/`CustomDataInstance` row in the live database was inserted
   directly (e.g. by TechnoPro during setup) rather than through a traceable UI.
3. **[Largely RESOLVED by Phase 4 live-DB evidence — see Business rule 11.]** The second `per*data` table
   family (`perappdata`, `perinstructordata`, `perinventorydata`, `perinvigilatordata`, `perstudentdata`,
   `pjadata`, `pjcdata`) referenced by `DynamicFieldDAO` is confirmed to be a family of reporting **views**
   (not legacy pre-split tables), near-identical to the `*data2` views in the new "Full dynamic-form-type
   inventory" table. Of the 7 bare (no "2") names, only `perappdata`/`perstudentdata` still exist live (as
   2012-vintage views); the other 5 don't exist in the live schema under those exact names — only their
   `*2`-suffixed counterparts do — and `pjcdata` was never a distinct postfix at all (`pjcdata2` is a redundant
   alias view over the `PM`/`PerDate` tables). Residual, still `[NEEDS-HUMAN]`: confirm whether
   `DynamicFieldDAO`'s hardcoded SQL for `perinstructordata`/`perinventorydata`/`perinvigilatordata`/`pjadata`
   (no "2") is a latent bug (querying objects that don't exist in the live schema) or whether the actual C#
   string literal already includes the "2" and the Phase 1-3 read simply didn't capture a trailing digit.
4. **`Common.DynamicCompiler`'s invocation site for `DynamicForm.CSharp_FormLoad/FormSave/Misc`** was not
   located in this pass (the compile scenario is confirmed from Phase 1; where/when the compiled code actually
   runs during a form's lifecycle is not). Confirm whether any institution currently uses this hook.
5. **No staff-facing Online Form/Survey queue triage page was located** despite the manager operations existing
   and being clearly staff-shaped. Confirm where/how staff actually triage submissions today.
6. Confirm whether Surveys has its own module-enabled/licensing gate (mirroring `Setting.MODULES_ENABLED_
   OnlineForms` + `Group.ONLINEFORMS` licensing on the Online Form page) — not found in `survey.cs` in this
   pass. **Phase 4 update**: largely moot in practice at this institution — the live `Survey` table itself has
   **0 rows** (no survey has ever been configured), vs. `OnlineForm`'s 7 definitions/4 submissions. `[CODE]`
7. Confirm the exact initial `eFormApprovalState` set by `FormApprovalDAO.CreateFormApproval` (inferred but not
   directly read in this pass) and whether `UnApproveFormApproval` actually resets `CurrentState` away from
   `Approved` (it removes the supervisor signature and adds a comment, but no explicit status-field update was
   seen in the manager method — possible gap, see Pain points).
8. Confirm whether `WorkflowManager`/`WorkflowDAO` is truly 100% unused in production, or whether some other,
   not-yet-written module (M17 documents, M18 reports, or a web Area not grepped by name) calls it.
9. **Confirm the `eDynamicFormType` member name(s)/values behind three DB-confirmed-but-code-unconfirmed
   postfixes**: `Hide`, `Hide2` (backing `people_hide`'s suppress-a-person-record workflow — likely M01) and
   the postfix spelled `pie` in table names (backing `perinvigilatordata2` — likely M08's invigilator/proctor
   domain). All three have the full generic 4-table shape but 0 live rows, and none turned up in the Phase 1-3
   C# enum read. `[CODE]` tables confirmed; `[NEEDS-HUMAN]` enum names and exact feature intent.
10. **Confirm which generation of the PerStudent dynamic-form archive is authoritative.** Three differently-
    named table families (`archive_maininfops`-style, `MainInfoPSArchive`-style, `MainInfoPsArchive2`-style)
    all appear to serve the same "edit/delete history" purpose; the only confirmed reporting view
    (`perstudentarchivedata2`) reads the middle generation, not the largest/newest-looking one
    (`DateTimeInfoPsArchive2` alone has 6.3M rows). Confirm with staff/DBA which generation is actually
    current, and whether any report or admin screen is silently reading stale history. See Business rule 13.

## Pain points and improvement ideas

- **Two fully-built, zero-caller feature surfaces in one module**: Custom Forms' authoring CRUD and the entire
  Workflows engine are complete, layered (DTO→WCF→Manager→DAO) implementations with no confirmed consumer
  anywhere in the decompile — a rebuild should treat both as strong candidates to drop rather than port, pending
  the Open-questions confirmation. Observation, not confirmed as unused in production.
- **Public self-service submission pages bypass their own application's layering.** `Form.cs`/`survey.cs` run
  raw inline SQL (`INSERT INTO people_onlineForm/people_survey`) directly in the ASPX code-behind instead of
  calling `OnlineFormManager`/`SurveyManager`, even though those classes exist and are used for every other
  operation on the same entities. A rebuild should route all writes through one layer; right now the "create a
  submission" path and the "read/triage a submission" path don't share code at all.
- **Three different mechanisms exist for "a student fills in a configurable form"**: the general Dynamic Forms
  engine directly (accommodations, session notes, etc.), the Online Form/Survey self-service wrapper (admin-
  defined, queue-triaged), and the legacy hard-coded "Form A/B/C" pattern (fixed screens, manual checkbox-gate
  reset). A rebuild should consolidate to one configurable mechanism rather than three.
- **`eCustomDataPurposeCode` hard-codes three Vets-specific values into a supposedly generic Custom Forms
  enum** (`VeteranChapter`, `VeteranAdministratorStatus`, `VeteranCounsellorStatus`), confirming the "generic"
  engine was in practice purpose-built for one consumer — a sign the abstraction never paid for itself.
- **Status fields with no enforced transitions** (`eOnlineFormStatusType`/`eSurveyStatusType`) mean staff can
  jump a submission to any status from any other with no workflow guard, unlike the Accommodation-request
  status machine in M04. Not necessarily wrong, but inconsistent with how the rest of the system models status.
- **`UnApproveFormApproval` removes the supervisor's signature but was not observed to reset `CurrentState`**,
  which — if accurate — would leave a form showing `Approved` with no valid signature backing it. Flagged for
  human verification (Open question 7) before treating it as a confirmed bug.
- **Dead retry/authoring surfaces mirror a pattern seen across multiple modules** (M03's `ILegacyActionPlan`,
  M04's `UpdateRequestStatus`/missing-instructor-email retry, this module's Custom Forms authoring and
  Workflows): fully implemented WCF operations with a generated client-proxy stack but no real caller. Worth a
  single cross-cutting inventory in Phase 3 rather than re-discovering it module by module.
- **The live database resolves Open question 3's table/view confusion but surfaces a new one**: of the 7 bare
  `per*data` names `DynamicFieldDAO` references for control-existence checks, 5 don't exist in the live schema
  at all (only their `*2`-suffixed counterparts do) — see Business rule 11. If the C# genuinely queries the
  bare names, those 5 existence checks are silently broken today.
- **PerStudent dynamic-form edit history is split across three uncoordinated archive-table generations, and
  the one reporting view reads the stale one.** `perstudentarchivedata2` (the only confirmed audit-history
  view) queries `*PSArchive` (33,633/29,036/11,085/909 rows) while `*PsArchive2` (129,664/212,452/**6,333,745**/
  6,048 rows) looks like where new history is actually landing. A rebuild's audit/history feature should start
  from the newest generation, not replicate this view's current target. See Business rule 13 / Open question 10.
- **Row counts show most of the non-core dynamic-form-type postfixes carry zero live data at this
  institution**: `Anonymous`, `PerWaitingList`, `PerAltFormat`, `PerCase`, `PerJustAppointment`, `Survey`, and
  the two newly-found `Hide`/`Hide2`/`pie`-shaped postfixes are all at 0 rows; `OnlineForm`/`PerInventory` are
  in the single digits/low tens. Combined with the existing "zero-caller" findings (Custom Forms authoring,
  Workflows, `FormApproval`), this is a strong signal for Phase 7's rebuild-scope exercise: most of this
  module's breadth is unused in practice, and only `PerStudent`, `PerAppointment`, `Accommodation`, `PerDate`,
  and `PerInstructor` show real production usage. See Business rule 15.
