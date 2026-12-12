# M15: Veterans

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{Veteran,Vets}` (5+20 files),
`ClockWorkServer.Contracts/.../DTO/{Veteran,Vets}` (5+33), `ClockWorkServer.Contracts/.../{IVeteran,
IVetsBenefitApplication,IVetsChapter}.cs`, `Common.Core/TechnoPro/Common/Core/{Veteran,Vets}/*`,
`Common.ICore/ICore/{Veteran,Vets}/*`, `Common.DAO/DAO/{Veteran,Vets}/*`, `Common.DAO.Impl/Common/DAO/Impl/
{Veteran,Vets}/*` (incl. `QueryStorage`), `ClockWorkServer.Common.Services.Impl/{Veteran,VetsBenefitApplication,
VetsChapter}ServiceManager.cs`, `Common.ClientManager.Core/ClientManager/Core/{Veteran,Vets}/*`,
`Common.ClientManager.ICore/{Veteran,Vets}/*`, `Common.Rest.ClientManager.Core/Vets/*`, `Common.Core.Mappers/
{Templates/Vets,Vets}/*`, `Common.UI.Web.Veterans` (all 9 files — controls + `VetTaskStep`/`eVetTaskStepType`
model), `Common.UI.Web.Entity/Veteran/*` (`VeteranDynamicFormIds`, `VeteranImportantAnswers`),
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/vet/*` (10 files: `Default`, `Login`, `register`, `ben`, `benchange`,
`agreement`, `vet`/`vet_noMenu` master pages, `err`), `ClockWorkWeb/TechnoPro/ClockWorkWeb/ctrls/vet/
CtrlVetChangeInRequestSummary.cs`, `custom/login/LoginS.cs` (Veterans post-login routing), `Common.Core/
TechnoPro/Common/Core/Cards/CardLoaders/CardLoaderVetsApplicationsStudent.cs` + `Common.Public/.../Entities/
Cards/{eCardType.cs,CardInfos/CardInfoVetsApplicationsStudent.cs}` (M01 Cards cross-reference), `Common.Public/
.../Entities/Settings/Setting.cs` (`VETERANS_*` group, 330000 range). Also cross-checked
`Common.Core/.../CustomForms/CustomDataManager.cs` usage (not re-derived, per M16) and `Common.DAO.Impl/.../
Workflows/WorkflowProgressStepDAO.cs` (`WorkflowProgress` table, per M16). Coverage: both confirmed WCF
service-contract groups (`IVeteran` 1 op, `IVetsBenefitApplication` 9 ops, `IVetsChapter` 2 ops) fully mapped;
every `Common.Core.{Veteran,Vets}` manager method opened; every web page/control under `user/vet`, `ctrls/vet`
and `Common.UI.Web.Veterans` opened in full (not excerpted).

## Purpose

This module lets a student who is a veteran (or VA-benefits dependent) register for and track a benefits
intake package each term, select which VA "chapter" (benefit program) applies to them, upload supporting VA
paperwork, consent to an agreement, and see a running status as a benefit counselor and then an administrator
review their file. It does this for the accessibility/accommodations office's wider institution — Veterans
support here is a thin, separate module bolted onto the same person/appointment/dynamic-forms substrate the
rest of Clockwork uses, not a benefits-administration system in its own right. `[CODE]`

**Central finding, stated up front because it inverts the Phase-1 working assumption**: the domain inventory
guessed `Veteran` was "the older/simpler model" and `Vets` "the fuller model superseding it." Tracing both all
the way through the business-logic/DAO/WCF/UI layers shows the **opposite relationship for what is actually
reachable**: the real, live, production student-facing Veterans wizard (`user/vet/*.aspx` +
`Common.UI.Web.Veterans.Controls.CtrlTaskCheckList`) is built almost entirely on the **generic Dynamic Forms
engine** (M16) plus exactly **one** `Veteran`/`IVeteran` WCF operation; it never references `Vets` at all. The
architecturally "fuller" `Vets` model (its own GUID-keyed SQL tables, a 5-step enum, a Custom-Forms-backed data
capture path, a Workflow/ProgressStep FK, staff screener/certifier fields) is completely built end-to-end
(DTO → WCF contract → service manager → business manager → DAO → designed-but-never-created tables) but **has
no UI caller anywhere in this decompile** — the only live thing that touches it is a dashboard card that will
always render empty because nothing ever creates a `Vets` benefit-application row. See Business rule 1 and
Open question 1 for the full evidence trail. `[CODE]`

**Phase 4 live-database confirmation**: a full export of the live production schema (every table, view,
procedure, and function actually present in the database — `data-model/db-export/01-tables-and-columns.csv` and
`04-all-procedures-views-functions.csv`) contains **zero** objects named `Vets`/`VetsBenefitApplication`/
`VetsChapter`/`VetsBenefitApplicationHistory`/`VetsBenefitApplicationStatusDetailNotes`, or anything else
matching `*vets*`/`*veteran*`. This upgrades the finding from "no caller was found in the decompiled code" to
"this model was never even provisioned in the production database" — model B is not dead-but-present data, it
is a fully-built code path with no backing storage to write to at all. The live system's actual storage for
model A — `InfoPM`/`MainInfoPM`/`MainInfoPS`/`DateTimeInfoPM` (M16's generic PerDate/PerStudent table family) —
is confirmed present with real rows (2,826 / 11,229 / 48,863 / 3,524 respectively). `[CODE: live schema export —
absence of all Vets*/Veteran* objects; presence of InfoPM, MainInfoPM, MainInfoPS, DateTimeInfoPM]`

## Actors and roles

- **Veteran student** — works through the task checklist: choose a term, register (if not already a
  Clockwork user), select a VA chapter, complete the benefit-request form (incl. document uploads), consent
  to an agreement, then watches for a benefit-counselor and an administrator decision; separately, can submit
  and review "change in benefit" requests for an existing package. `[CODE]`
- **Benefit counselor** and **Administrator** — two sequential staff reviewers of a submitted package. Neither
  is a distinct permission/role/`eCoreGroup` value anywhere in the codebase (confirmed by searching
  `UserSettingsPermissions` and `eCoreGroup`): the "review" is simply two more Dynamic Forms controls (a status
  drop-list + a note textbox each) on the same staff-facing screen as everything else, gated only by the
  generic screen-number `ViewScreen`/`ModifyScreen` permission (M02/M16's `UserPermissionEnum`) on whatever
  screen those controls live on. **No web page that renders that staff screen was found in this decompile** —
  see Open question 2. `[CODE]`/`[NEEDS-HUMAN]`
- **System/data-sync** — `register.aspx` calls the Reports engine (M18) and the Data-Sync preview API (M19) to
  pre-fill a new veteran's name/student number/email from the SIS feed before creating their Clockwork account.
  `[CODE]`
- **Dashboard/Cards system (M01/M22)** — loads a "VetsApplicationsStudent" card for every logged-in student;
  per Business rule 1 this card is wired to the unreached `Vets` model, so it is live code that currently
  always has nothing to show. `[CODE]`

## Features

### A. Live system (Veteran + generic Dynamic Forms, actually reachable from the web portal)

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M15-001 | Veterans module gate | Student | `user/vet/vet` master page and `LoginS.aspx`'s post-login router both check `Setting.MODULES_ENABLED_Veterans` (redirect to a "module disabled" page / skip the Veterans landing link) and `Group.VETERANS` licensing before any Veterans page renders. | `[CODE]` `ClockWorkWeb/user/vet/user_vet_vet.cs`, `custom/login/LoginS.cs` | [CODE] |
| CW-M15-002 | Veteran task checklist (7-step wizard) | Student | `CtrlTaskCheckList` renders 7 steps (`eVetTaskStepType`: ChooseTermDates → Register → SelectChapter → CompleteBenefitRequestForm → ConsentToAgreementForm → BenefitCounselorReview → AdministratorReview) as a checklist, computing per-step completion/lock state live on every page load (no persisted "current step" — see Business rule 2) and disabling all editing once the agreement is consented to. | `[CODE]` `Common.UI.Web.Veterans/CtrlTaskCheckList.cs` | [CODE] |
| CW-M15-003 | Term (session) selection | Student | A term chooser (`CtrlTermChooser`, restricted to current+next term) stored in the ASP.NET `Session["VetSelectedSession"]`; every other step is scoped to this term. Uses the ordinary M11 `Session`/`AcademicTerm` mechanism — **not** `Semester`. | `[CODE]` `CtrlTaskCheckList.InitializeControls`, `user_vet_Default.Page_Init` | [CODE] |
| CW-M15-004 | Register (create Clockwork account for a new veteran) | Student | `register.aspx`: looks up the entered/SSO username via a staff-configured Report (`VETERANS_DataSync_PreviewNotetakerDataReportId`, falling back to a Notetaking setting if unset — see Pain points), previews the matching SIS record through the Data-Sync preview API (M19) to pre-fill name/student number/email, creates the person record (`IPeopleClientManager.CreateUser`), runs a full data sync for that student, then emails a registration-confirmation (`VETERANS_Email_RegistrationConfirmation`). Skipped entirely if the user is already an authenticated Clockwork identity. | `[CODE]` `ClockWorkWeb/user/vet/user_vet_register.cs` | [CODE] |
| CW-M15-005 | Select VA chapter | Student | A `DropDownList` of `DynamicListItem`s (option list on the `VETERANS_ChapterCid` Dynamic Forms control) — picking one writes the same value into **both** a `PerDate` and a `PerStudent` dynamic-data record for the student (`eDynamicFormTypeDTO.PerDate` and `.PerStudent`, both via `SaveDataBase`). No VA-chapter-specific eligibility or business rule exists anywhere in code — see Business rule 3. | `[CODE]` `CtrlTaskCheckList.btnChapterSubmit_Click` | [CODE] |
| CW-M15-006 | Complete benefit-request form | Student | `ben.aspx` renders a Dynamic Forms screen chosen dynamically: it looks up a `DynamicForm` whose title substring-matches the text of the chapter the student picked (i.e., different VA chapters **can** show a different screen, if an admin created and titled one to match — see Business rule 3), else falls back to the static `VETERANS_PackageFormNum`. Saves to a `PerDate` entry (the "package" — see Business rule 4) plus a fixed `PerStudent` screen (`VETERANS_StaticPerStudentForm`). | `[CODE]` `ClockWorkWeb/user/vet/user_vet_ben.cs` | [CODE] |
| CW-M15-007 | Consent to agreement form | Student | `agreement.aspx` renders the `VETERANS_AgreementFormNum` screen against the same PerDate package; on submit, stamps a dynamic control literally named `VETERANS_PACKAGE_ENTRY_FOR_REVIEW` with `getdate()` via **raw inline SQL in the code-behind** (bypassing `DynamicScreenLayout`/any manager — see Pain points), then emails a confirmation (`VETERANS_Email_StudentConfirmationOnAgreementFormSubmit`). After this, `CtrlTaskCheckList.HasUserCompletedAgreementForm` returns true and the whole checklist becomes read-only (`allItemsAreDisabled`). | `[CODE]` `ClockWorkWeb/user/vet/user_vet_agreement.cs` | [CODE] |
| CW-M15-008 | Benefit counselor review (read-only to the student) | Benefit counselor (write, no UI found) / Student (read) | `VeteranClientManager.CounselorResult` reads a `VETERANS_CounselorStatusCid` drop-list value + a `VETERANS_CounselorNoteToStudentCid` note, both on the PerDate package, and reports "approved" if the status text contains "approved" (case-insensitive substring, not an enum/id compare — see Pain points). The student sees the note and Approved/Denied badge once set. | `[CODE]` `VeteranClientManager.CounselorResult` | [CODE] |
| CW-M15-009 | Administrator review (read-only to the student) | Administrator (write, no UI found) / Student (read) | Identical mechanism to CW-M15-008, using `VETERANS_AdminStatusCid`/`VETERANS_AdminNoteToStudentCid`. Both review steps use the exact same generic Dynamic Forms read/write primitives as every other control in the system — there is no Veterans-specific "approve"/"deny" operation anywhere. | `[CODE]` `VeteranClientManager.AdministratorResult` | [CODE] |
| CW-M15-010 | Submit a "change in benefit" request | Student | `benchange.aspx`: creates a new `PerDate` entry on the **separate** `VETERANS_ChangeInBenefitScreenNum` screen, renders/saves it generically, stamps a "submitted" dynamic field (`VETERANS_DATE_CHANGE_IN_BEN_SUBMIT_DATE`, looked up by **name**, cached 3h in `ClientCache` — a third lookup style alongside Setting-Cid and literal-SQL-by-name, see Pain points), then emails a confirmation (`VETERANS_Email_ChangeInBenefitRequestSubmissionConfirmation`). Gated by the same "current term not yet ended" check as every other step. | `[CODE]` `ClockWorkWeb/user/vet/user_vet_benchange.cs` | [CODE] |
| CW-M15-011 | View previous change-in-benefit submissions | Student | `CtrlVetChangeInRequestSummary` lists the student's past change-in-benefit `PerDate` entries (date + status) via the **one real WCF round trip in this whole module**, `IVeteran.LoadChangeInBenefitRequests`; a staff-configured cap (`VETERANS_MaxChangeInBenefitRequestSubmissions`) hides the "submit new request" button once reached. | `[CODE]` `IVeteran.cs`, `VeteranServiceManager`, `VeteranManager.LoadChangeInBenefitRequests`, `VeteranDAO.LoadBenefitRequests` | [CODE] |
| CW-M15-012 | Veterans-specific error/login pages | Student | `err.aspx` (generic error-code display, `UserErrorCode.VetRegister` used by the register flow) and `Login.aspx` (a Veterans-skinned copy of the standard login control, exempted from the auth filter). | `[CODE]` `user_vet_err.cs`, `user_vet_Login.cs` | [CODE] |

### B. Unreached rewrite (`Vets`) — fully built, zero confirmed callers

Documented in full per the plan's clean-room completeness requirement, even though Business rule 1 below
concludes this entire branch is unreachable in production.

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M15-013 | Create a Vets benefit application | None confirmed | `CreateVetsBenefitApplicationAsync(PersonId, SemesterId)` (+ `...CurrentSemesterAsync`/`...NextSemesterAsync` convenience wrappers resolving `Semester` via `SemesterManager`) inserts one `VetsBenefitApplication` row, idempotent per (PersonId, SemesterId). **No caller of any of the three creation operations was found anywhere** — this is the entry point the rest of model B depends on, and it is never invoked, so no `VetsBenefitApplication` row is ever created in practice. | `[CODE]`/`[NEEDS-HUMAN]` `VetsBenefitApplicationManager.CreateVetsBenefitApplication(CurrentSemester\|NextSemester)Async` | [CODE] |
| CW-M15-014 | Load a Vets application with wizard step-gating | None confirmed | `LoadBenefitApplicationBaseAndSingleStepData` computes a `MinPageAllow`/`MaxPageAllow` range from the completion booleans + `FinalStatus` (see Statuses), clamps the requested `PreferredStep` into that range, and returns only that step's data shape (`VetsBenefitApplicationRegistration`/`Chapter`/`BenApp`/`Agreement`/`Status` — all are the same base class cloned to a differently-named subtype with no extra fields, i.e. purely a step-tagging mechanism). | `[CODE]` `VetsBenefitApplicationManager.LoadBenefitApplicationBaseAndSingleStepData/SetVetsBenefitApplicationStatus/GetActualStepToGoTo` | [CODE] |
| CW-M15-015 | Save Vets chapter selection | None confirmed | `SaveVetsChapterAsync` updates `VetsBenefitApplication.ChapterId` and appends an `UpdatedChapter` history entry. | `[CODE]` `VetsBenefitApplicationManager.SaveVetsChapterAsync` | [CODE] |
| CW-M15-016 | Save Vets registration / benefit-application / student-agreement step data | None confirmed | All three `SaveVets{Registration,BenApp,StudentAgree}DataAsync` methods delegate field capture to **`CustomDataManager.SaveCustomFormsDataAsync`** (M16's CustomForms data-capture half — cross-referenced, not re-derived), scoped by a `CustomDataPerStudentContext`/`CustomDataPerSemesterContext`, then flip the matching `Completed` boolean and log a modification-type history entry. The caller must supply the `CustomDataInstance` GUIDs being saved — no code anywhere resolves "which field GUIDs belong to this chapter/step," so even a hypothetical future UI caller would need that mapping built first. | `[CODE]` `VetsBenefitApplicationManager.SaveVetsRegistrationDataAsync/SaveVetsBenAppDataAsync/SaveVetsStudentAgreeDataAsync` | [CODE] |
| CW-M15-017 | Vets chapter catalog management | None confirmed (read is reachable, write is not even wired to WCF) | `VetsChapterManager`/`VetsChapterDAO` has full CRUD (`GetChapters(Async)`, `CreateChapterAsync`, `UpdateChapterAsync`, `ChangeChapterDisabled`, `DeleteChapterAsync` — delete silently no-ops if any `VetsBenefitApplication` references the chapter). The WCF contract `IVetsChapter` exposes **only the two read operations** (`GetChapters`/`GetChaptersAsync`); create/update/delete/disable have no `[OperationContract]` at all, so they are unreachable even by a hypothetical new caller without first adding wire operations for them. | `[CODE]` `IVetsChapter.cs`, `VetsChapterManager.cs`, `VetsChapterDAO.cs` | [CODE] |
| CW-M15-018 | Vets benefit-application change history | System (write-only) | Every `Save*`/chapter-change call appends one row to `VetsBenefitApplicationHistory` (BenefitApplicationId, WhoEnteredPersonId, DateEntered, a `[Flags]` `eVetsBenefitApplicationModificationType` bitmask) and bumps `DateLastModified`/`WhoLastModifiedPersonId` on the parent row. **No load/read method for this table exists anywhere** — it is pure write-only audit exhaust, and there is no `Common.Public` entity class for it at all (referenced only as a raw table name in SQL). | `[CODE]` `VetsBenefitApplicationDAO.UpdateVetsBenefitApplicationModificationEntryAsync` | [CODE] |
| CW-M15-019 | Vets "change in benefit" amendment | None (unbuilt) | `VetsChangeInBenefitManager`'s three methods (`LoadChangeInBenefitApplicationByIdAsync`, `CreateChangeInBenefitApplicationAsync`, `LoadChangeInBenefitApplicationsByBenefitApplicationAsync`) are `throw new NotImplementedException()` with **no DAO support at all** — `IVetsChangeInBenefitDAO` is an empty marker interface with zero members, and no WCF contract (`IVetsChangeInBenefit`) exists. This is the least-built part of the whole module: not even scaffolding below the manager layer. The entity `VetsChangeInBenefitApplication` (with an embedded `CustomDataSet`) and its DTO/mapper exist but back nothing. | `[CODE]` `VetsChangeInBenefitManager.cs`, `IVetsChangeInBenefitDAO.cs` | [CODE] |
| CW-M15-020 | Veteran student benefit-status dashboard card | Student (recipient, via live Cards mechanism) | `CardLoaderVetsApplicationsStudent` (a real, registered `ICardLoader`, loaded by M01's confirmed-live `ICardHub`/`CardManager` reflection-based card system) calls `VetsBenefitApplicationManager.LoadStudentVeteranCardInfoAsync`, which reads **`VetsBenefitApplication`/`VetsChapter`/`Semester`** (joined, filtered to semesters not yet ended) into a `VetsStudentCardInfo` (an array of `VetsStudentCardInfoItem` summaries — chapter title, the three completion flags, final status, dates). Because nothing ever creates a `VetsBenefitApplication` row (CW-M15-013), this card loader always returns an empty array for every student in production — it is live, wired-up code with a permanently-empty data source. **"VetsStudentCardInfo" is a dashboard widget payload, not a physical or digital veteran ID/benefit card** — the name is a false lead. | `[CODE]` `CardLoaderVetsApplicationsStudent.cs`, `VetsBenefitApplicationDAO.LoadStudentVeteranCardInfoAsync` | [CODE] |
| CW-M15-021 | Staff "My Applications" / "Unassigned Applications" dashboard cards | Staff (declared, not implemented) | `eCardType.VetsApplicationStaffMyApplications`/`VetsApplicationStaffUnassignedApplications` exist (gated to `eCoreGroup.Staff`), implying an intended staff triage dashboard keyed by `VetsBenefitApplication.ScreenerPersonId`/`CertifierPersonId` (assigned vs. unassigned). **No `CardLoader` class for either value exists anywhere** in the decompile (only `CardLoaderVetsApplicationsStudent` is present) — confirms and resolves M01's open question 4 for the Veterans-specific cards: these two are declared and nothing else. | `[CODE]` `eCardType.cs`; absence confirmed by repo-wide search for `CardLoaderVetsApplicationStaff*` | [CODE] |
| CW-M15-022 | Agreement-form consent record (entity only) | None (unbuilt) | `AgreementFormConsent` (DateConsentedTo + StudentWhoConsentedPersonId) and its DTO/mapper exist with **zero DAO, zero manager method, zero caller anywhere** beyond the mapper file itself. In the live system (model A), "consented" is just the `StudentAgreeCompleted`/`StudentAgreed` boolean plus the raw-SQL `VETERANS_PACKAGE_ENTRY_FOR_REVIEW` timestamp (CW-M15-007) — this entity backs neither. | `[CODE]` `AgreementFormConsent.cs`; absence confirmed by repo-wide search | [CODE] |
| CW-M15-023 | Dead stubs on the older `Veteran` model itself | None | Two of `IVeteranManager`'s three methods are also unimplemented: `LoadBenefitApplicationByStudentAndSemester` and `LoadChapterByStudent` both `throw new NotImplementedException()` and have no WCF contract operation, no client-manager caller, nothing. Only `LoadChangeInBenefitRequests` (CW-M15-011) is real. So even model A's own older/simpler entities (`BenefitApplication`, `VeteranChapter`) are themselves unused — the live system doesn't read/write them at all; it works entirely through generic Dynamic Forms fields plus the one `ChangeInBenefitRequest` operation. | `[CODE]` `VeteranManager.cs` | [CODE] |

## Business rules

1. **`Vets` is not live; `Veteran` + generic Dynamic Forms is.** Exhaustive repo-wide search for the literal
   string `"Vets"` outside the `Vets` stack's own entity/DTO/mapper/DAO/manager/WCF/client-manager/REST files
   finds exactly one hit: `Common.Core.Cards.CardLoaders.CardLoaderVetsApplicationsStudent` (CW-M15-020), which
   only *reads* and always returns empty in practice. `ClockWorkWeb` (394 files), `Common.UI.Web.Veterans` (9
   files), `ClockWorkAPI`, and `DynamicScreens` contain **zero** references to `Vets`, `VetsBenefitApplication`,
   `VetsChapter`, or any `IVets*` contract. Conversely, the real student-facing wizard
   (`Common.UI.Web.Veterans.Controls.CtrlTaskCheckList`, `ClockWorkWeb/user/vet/*.aspx`) references only
   `IVeteran`/`VeteranClientManager` (one op) and the generic `IDynamicDataClientManager`/
   `IDynamicFieldClientManager`/`IDynamicFormsClientManager` contracts (M16). This flips the Phase-1 domain-
   inventory guess: `Veteran` (plus generic Dynamic Forms underneath it) is the live implementation; `Vets` is
   a complete, unreached rewrite — and per the Phase 4 live-schema export above, one that was never even
   provisioned: its tables do not exist in production, so "unreached" is not merely a code-path finding, it is
   the strongest form of dead: there is nowhere for a `Vets` row to live even if a caller were added back.
   `[CODE: live schema export]`
2. **The live wizard has no persisted "current step."** `CtrlTaskCheckList.GetShouldStepBeChecked` recomputes
   every step's checked/current state from scratch on every page load by re-reading the underlying Dynamic
   Forms data (does a PerDate package exist? is the chapter field set? does at least one saved value exist on
   the benefit-request/agreement screens? what do the counselor/admin status fields say?) — there is no
   `CurrentStep`/status column anywhere in model A. This is architecturally the opposite of model B, which
   stores `MinPageAllow`/`MaxPageAllow`/`PreferredStep` explicitly on the row. `[CODE]`
3. **No VA-chapter eligibility rule exists anywhere in code, in either model.** In the live system, "chapter"
   is a plain `DynamicListItem` drop-list value (option text/order configured by staff in the generic lookup-
   list editor, not Veterans-specific code); the only chapter-driven branching found is cosmetic — `ben.aspx`
   picks which *screen* to render by substring-matching the chapter's display text against `DynamicForm`
   titles (CW-M15-006), so different chapters can be given different-looking request forms if an admin names
   a screen to match, but there is no eligibility/validation logic. In model B, `VetsChapter.AssociatedFormId`
   (a GUID, presumably meant to point at a `CustomForm`) is populated by the DAO's record mapper but **never
   read by any caller** — an intended-but-unused per-chapter form link. The unused `VeteranDynamicFormIds`/
   `VeteranImportantAnswers` view-model classes (`Common.UI.Web.Entity.Veteran`, zero consumers found) still
   carry useful evidence of which VA program codes this was built around — see Data model note. `[CODE]`
4. **"The package" is a single Dynamic Forms `PerDate` entry per student per term**, created lazily (first
   write wins) on the `VETERANS_PackageFormNum` screen and keyed by `(PersonId, AppointmentId)` where
   `AppointmentId` is the PerDate entry's own surrogate id (`GetExistingPerDateEntry`/`CreatePerDateEntry`,
   M16's generic `eDynamicFormType.PerDate` mechanism) — not a `Vets`-style explicit `BenefitApplicationId`.
   Chapter selection, the benefit-request form, and the agreement form all write into the *same* PerDate
   entry; only the separate "change in benefit" flow (CW-M15-010) uses a different screen
   (`VETERANS_ChangeInBenefitScreenNum`) with its own PerDate entries. `[CODE]`
5. **Once a student has consented to the agreement, the entire checklist locks.**
   `HasUserCompletedAgreementForm` being true sets `allItemsAreDisabled`, which disables the chapter
   drop-list/submit button and forces every step's `disallowEditing`/enabled flag off — matching the
   `VetTaskStepType.ConsentToAgreementForm` tooltip text ("you will not be able to change any of your forms
   online after you submit your consent"). There is no unlock/reopen operation found anywhere. `[CODE]`
6. **Counselor/administrator "approved" is determined by matching a text status value prefix, not an id/enum
   compare.** `VeteranClientManager.CounselorResult`/`AdministratorResult` test
   `dynamicDataDTO.Value.ToString().IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0` — any status
   drop-list option whose display text happens to contain "approved" anywhere in it reads as approved; every
   other value (including a literally blank/unset status) reads as not-yet-decided (`null`), and the code
   cannot distinguish "denied" from "no decision yet" except by this null test — contrast with `Veteran`'s
   other status mechanism (`eVeteranRequestStatus`, CW-M15-011) which does the same approved/denied-by-text-
   prefix trick independently on a separate code path (`VeteranDAO.GetStatus`). `[CODE]`
7. **Deleting a Vets chapter is guarded (model B only).** `VetsChapterDAO.DeleteChapterAsync` only deletes if
   no `VetsBenefitApplication` currently references the chapter id; otherwise it silently no-ops and returns
   `false`. Unreachable in practice (no caller), but it is a real, deliberately-written guard. `[CODE]`
8. **`VetsBenefitApplication.ScreenerPersonId`, `CertifierPersonId`, `FinalStatus`, and `CurrentProgressId`
   are read in several places but never written anywhere.** No `Save*`/`Create*`/`Update*` method in
   `VetsBenefitApplicationManager`/`VetsBenefitApplicationDAO` sets any of these four columns — not even
   `CreateVetsBenefitApplicationAsync`'s own `INSERT` statement. So even setting aside "no UI caller exists,"
   the Status step of model B has **no business-logic operation that could ever populate it** — it is not
   just unreached, the approve/deny/assign-reviewer operations were never written at all. `[CODE]`
9. **Model B reads the real, shared `WorkflowProgress` table (M16's Workflow infrastructure) but never
   populates the FK that would make the join resolve.** `VetsBenefitApplicationDAO`'s queries `LEFT JOIN
   WorkflowProgress wp ON wp.ProgressId=vba.CurrentProgressId` and feed the row to the same
   `WorkflowProgressStepDAO.GetProgressStepFromRecord` helper the generic Workflow entities use (M16) — so
   this is a real, if partial, reuse of the Workflow table schema, not a hand-rolled parallel one as M16
   speculated. But because `CurrentProgressId` is never written (Business rule 8), the join is always `NULL`
   in practice; `VetsBenefitApplicationStatus.CurrentProgressStep` would always come back empty even if this
   code path were ever reached. `WorkflowManager.LoadWorkflowAsync(eWorkflowType)` (the "list every step for a
   workflow type" operation M16 found with zero callers) is still never called by Vets either way — Vets only
   ever resolves a *single* progress step by FK, which is a different, DAO-level operation from the one M16
   flagged as unused. `[CODE]`

## Data model

**Live system (model A) — all storage is generic Dynamic Forms (M16); no Veterans-specific tables except the
`PerDate` "header" row and the one read model below**

| Concept | Backing mechanism | Notes |
|---|---|---|
| The "package" (one per student per term) | `PerDate` entry (`infopm` row), screen = `Setting.VETERANS_PackageFormNum` | Created by `CreatePerDateEntry`; id = `AppointmentId` |
| Chapter selection | `DynamicData` value on control `Setting.VETERANS_ChapterCid`, written to both `PerDate` and `PerStudent` | Value = a `DynamicListItem` id from a staff-configured option list |
| Benefit-request form fields (incl. document uploads) | `DynamicData` values on whatever screen `ben.aspx` resolves (chapter-title match, else `Setting.VETERANS_PackageFormNum`) + a fixed `Setting.VETERANS_StaticPerStudentForm` screen | Field set is DB config, not code; `VeteranDynamicFormIds` (unused view-model) names the intended fields: VA chapters 30/33/35/1606/1607, document uploads for VA Forms 22-1995/22-5495, COE, military transcripts, SSS, Yellow Ribbon letter, parent/school letter, plus boolean "important answers" (new to institution, new VA claimant, transient, cross-enrolled, out-of-state, scholarship) `[INFERRED — named but unused class, never populated by any code found]` |
| Agreement consent | `DynamicData` value on `Setting.VETERANS_AgreementFormNum` + a raw-SQL timestamp on a control named `VETERANS_PACKAGE_ENTRY_FOR_REVIEW` | See Pain points re: raw SQL |
| Benefit-counselor decision | `DynamicData` on `Setting.VETERANS_CounselorStatusCid` (status) + `...CounselorNoteToStudentCid` (note) | Same PerDate package |
| Administrator decision | `DynamicData` on `Setting.VETERANS_AdminStatusCid` + `...AdminNoteToStudentCid` | Same PerDate package |
| Change-in-benefit request | Separate `PerDate` entry, screen = `Setting.VETERANS_ChangeInBenefitScreenNum`; "submitted" stamp on a control named `VETERANS_DATE_CHANGE_IN_BEN_SUBMIT_DATE` (looked up by name, cached) | `ChangeInBenefitRequest` (`PersonId`/`AppointmentId`/`Status`/`DateEntered`) is the read-model DTO for this, built by raw SQL against `infopm`/`maininfopm`/`LookupLists` |
| Previous change-in-benefit submissions status | `eVeteranRequestStatus` (text-prefix match, Business rule 6) | `Unspecified`("Pending")/`Approved`/`Denied` |

**Unreached rewrite (model B) — tables designed in code but confirmed absent from the live database (never
provisioned, not merely unused — `[CODE: live schema export]`)**

| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `VetsBenefitApplication` (table `VetsBenefitApplication`) | BenefitApplicationId | Guid (PK) | Identity | |
| | Student / PersonId | PersonBase / int FK | Who | |
| | Semester / SemesterId | Semester / int FK | Which term (M11's `Semester`, not `Session`) | Only confirmed consumer of `Semester` found anywhere — refines M11's note: it's specifically this unreached branch |
| | Chapter / ChapterId | VetsChapter / Guid FK | | |
| | StudentAgreed, BenAppCompleted, RegistrationCompleted | bool | Step-completion flags | Only fields any Save method actually writes |
| | PreferredStep | eVetsBenefitApplicationStep? | Last step the student asked to view | |
| | FinalStatus | eVetsRequestStatus | Never written (Business rule 8) | |
| | MinPageAllow / MaxPageAllow | eVetsBenefitApplicationStep | Computed on load, not persisted | |
| | ScreenerPersonId / CertifierPersonId | int | Never written (Business rule 8) | Presumably "benefit counselor" / "administrator" equivalents |
| | CurrentProgressStepId / CurrentProgressId | Guid | FK to `WorkflowProgress`, never written (Business rule 9) | |
| `VetsBenefitApplicationRegistration`/`Chapter`/`BenApp`/`Agreement`/`Status` | *(no own fields)* | subclasses of `VetsBenefitApplication` | Pure step-tag types for `LoadBenefitApplicationBaseAndSingleStepData`'s return shape | `Status` adds `Screener`/`Certifier`/`CurrentProgressStep`/`Notes` |
| `VetsChapter` (table `VetsChapter`) | ChapterId | Guid (PK) | | |
| | ChapterTitle / ChapterDescription | string | | |
| | AssociatedFormId | Guid | Read, never consumed (Business rule 3) | |
| | IsDisabled / OrderNum | bool / int | | |
| `VetsBenefitApplicationStatusDetailNotes` (table only, entity = `VetsRequestStatusNote`) | BenefitApplicationStatusDetailNotesId | int (PK) | | Read path exists (decrypted); no write path found anywhere |
| | ForStudent / Note / DateEntered / WhoEntered | bool/string/DateTime/PersonBase | | |
| `VetsBenefitApplicationHistory` (table only, no entity class) | — | — | BenefitApplicationId, WhoEnteredPersonId, DateEntered, ModificationType (bitmask) | Write-only (Business rule/CW-M15-018) |
| `VetsChangeInBenefitApplication` | ChangeInBenefitApplicationId | Guid (PK) | | Entity/DTO/mapper exist; zero DAO/manager support (CW-M15-019) |
| | DateCreated / WhoCreated / ChangeInBenefitFormCustomData | — | `CustomDataSet` (M16 CustomForms) | |
| `VetsRequestChangeAction` | ActionType / DateOfChange / WhoChanged | eVetsRequestChangeActionType / DateTime / PersonBase | **Confirmed unused**: zero references anywhere outside its own entity/DTO/mapper files — not the progress-tracking mechanism M16 speculated it might be | |
| `AgreementFormConsent` | DateConsentedTo / StudentWhoConsentedPersonId | DateTime / int | **Confirmed unused** (CW-M15-022) | |
| `VetsStudentCardInfo`/`VetsStudentCardInfoItem` | CurrentAndFutureItems[] / (per item) ChapterId, ChapterTitle, Semester, the 3 completion flags, FinalStatus, dates | — | Dashboard-card payload (CW-M15-020), **not** a physical/digital ID or benefit card | |

**Older `Veteran` entities (model A's own namesake entities — themselves unused, Business rule/CW-M15-023)**

| Entity | Field | Type | Notes |
|---|---|---|---|
| `BenefitApplication` | StudentPersonId, Semester, Chapter, CounselorStatus, AdministratorStatus, RegistrationComplete, ConsentAgreementComplete | — | Shape only — `LoadBenefitApplicationByStudentAndSemester` that would return it is a stub |
| `VeteranChapter` | ChapterTitle | string | Shape only — `LoadChapterByStudent` that would return it is a stub |
| `ChangeInBenefitRequest` | PersonId, AppointmentId, Status (`eVeteranRequestStatus`), DateEntered | — | The one entity in this whole module that **is** actually used (CW-M15-011) |

```mermaid
erDiagram
    PERSON ||--o{ InfoPM : "LIVE, confirmed in prod: one PerDate 'package' row per term"
    InfoPM ||--o{ MainInfoPM : "chapter/benefit-form/agreement/review field values"
    InfoPM ||--o{ DateTimeInfoPM : "date-typed field values (e.g. review-stamp)"
    PERSON ||--o{ MainInfoPS : "LIVE, confirmed in prod: static per-student fields"
    PERSON ||--o{ InfoPM : "LIVE: separate PerDate entry for change-in-benefit screen"

    InfoPM {
        int appointmentid PK "identity"
        int personid FK
        int screennum "which Dynamic Forms screen (M16)"
        datetime dateentered
        int whoentered
    }
    MainInfoPM {
        int DataID PK "identity"
        int appointmentid FK "-> InfoPM"
        int personid FK
        int controlid "which Dynamic Forms control"
        int controlvalue
    }
    DateTimeInfoPM {
        int DataID PK "identity"
        int appointmentid FK "-> InfoPM"
        int personid FK
        int controlid
        datetime controlvalue
    }
    MainInfoPS {
        int DataID PK
        int ScreenNum
        int PersonID FK
        int ControlID
        int ControlValue
    }

    VETS_BENEFIT_APPLICATION {
        guid BenefitApplicationId PK "table VetsBenefitApplication - DESIGNED ONLY, does not exist in live DB"
        int PersonId FK
        int SemesterId FK "only confirmed Semester consumer"
        guid ChapterId FK
        bool StudentAgreed
        bool BenAppCompleted
        bool RegistrationCompleted
        string FinalStatus "never written"
        guid CurrentProgressId "never written, FK to WorkflowProgress"
        int ScreenerPersonId "never written"
        int CertifierPersonId "never written"
    }
    VETS_CHAPTER {
        guid ChapterId PK "table VetsChapter - DESIGNED ONLY, does not exist in live DB"
        string ChapterTitle
        guid AssociatedFormId "read, never consumed"
        bool IsDisabled
    }
    VETS_BENEFIT_APPLICATION_HISTORY { guid BenefitApplicationId FK "table VetsBenefitApplicationHistory - write-only, and table is absent from live DB" }
    VETS_STATUS_DETAIL_NOTES { int Id PK "table VetsBenefitApplicationStatusDetailNotes - read path exists in code, no write path, and table is absent from live DB" }
    WORKFLOW_PROGRESS { guid ProgressId PK "shared with M16, real table; join from Vets always NULL since Vets side never existed" }
    CUSTOM_DATA_PER_STUDENT { int PersonId FK "M16 CustomForms - cross-ref" }
    CUSTOM_DATA_PER_SEMESTER { int PersonId FK "M16 CustomForms - cross-ref" }

    VETS_BENEFIT_APPLICATION ||--o| VETS_CHAPTER : "NEVER PROVISIONED: no UI caller, no live table"
    VETS_BENEFIT_APPLICATION ||--o{ VETS_BENEFIT_APPLICATION_HISTORY : "NEVER PROVISIONED"
    VETS_BENEFIT_APPLICATION ||--o{ VETS_STATUS_DETAIL_NOTES : "NEVER PROVISIONED"
    VETS_BENEFIT_APPLICATION ||--o| WORKFLOW_PROGRESS : "NEVER PROVISIONED, FK never set"
    VETS_BENEFIT_APPLICATION ||--o{ CUSTOM_DATA_PER_STUDENT : "NEVER PROVISIONED, field capture would use this"
    VETS_BENEFIT_APPLICATION ||--o{ CUSTOM_DATA_PER_SEMESTER : "NEVER PROVISIONED, field capture would use this"
```

Live-table PKs/columns above are read directly off the production schema export
(`[CODE: live schema export]` — `InfoPM` PK `appointmentid`; `MainInfoPM`/`DateTimeInfoPM`/`MainInfoPS` PK
`DataID`). The `InfoPM.appointmentid -> MainInfoPM/DateTimeInfoPM.appointmentid` link is enforced only by
convention/application code, not a live foreign key (M15 has no FK of its own — see Entity↔table mapping);
row counts confirm real production usage (`InfoPM` 2,826 rows, `MainInfoPM` 11,229, `MainInfoPS` 48,863,
`DateTimeInfoPM` 3,524). The four `Vets*` entities above are kept in the diagram only to visually mark what
does **not** exist — model B is design-only, not partially-built storage.

### Entity <-> table mapping

| Entity/concept (C#) | Live table | Status | Evidence |
|---|---|---|---|
| PerDate "package" header row (M16) | `InfoPM` | Confirmed present, PK `appointmentid`, 2,826 rows | `[CODE: live schema export]` |
| PerDate field value, non-date (M16) | `MainInfoPM` | Confirmed present, PK `DataID`, 11,229 rows | `[CODE: live schema export]` |
| PerDate field value, date/time (M16) | `DateTimeInfoPM` | Confirmed present, PK `DataID`, 3,524 rows | `[CODE: live schema export]` |
| PerStudent field value (M16) | `MainInfoPS` | Confirmed present, PK `DataID`, 48,863 rows | `[CODE: live schema export]` |
| `ChangeInBenefitRequest` | same `InfoPM`/`MainInfoPM`/`MainInfoPS` family, different `screennum` | Same confirmed tables, no dedicated table | `[CODE: live schema export]` |
| `BenefitApplication` / `VeteranChapter` (older `Veteran` model) | — none | No dedicated table ever existed; model A always used PerDate/PerStudent | `[INFERRED]` (absence consistent with code finding no table-backed DAO for either) |
| `VetsBenefitApplication` | `VetsBenefitApplication` | **Not present** — table does not exist in production | `[CODE: live schema export]` |
| `VetsChapter` | `VetsChapter` | **Not present** | `[CODE: live schema export]` |
| `VetsBenefitApplicationHistory` | `VetsBenefitApplicationHistory` | **Not present** | `[CODE: live schema export]` |
| `VetsBenefitApplicationStatusDetailNotes` | `VetsBenefitApplicationStatusDetailNotes` | **Not present** | `[CODE: live schema export]` |
| `VetsChangeInBenefitApplication`, `VetsRequestChangeAction`, `AgreementFormConsent` | — none | No table was ever designed for these (confirmed unused even at the entity level); consistent with absence | `[CODE: live schema export]` |

## Statuses and state machines

**`eVeteranRequestStatus`** (3 values, live — CW-M15-011): `Unspecified` (display "Pending"), `Approved`,
`Denied`.

**`eVetsRequestStatus`** (4 values, dead model): `Unspecified` ("Pending"), `InProgress` ("In-progress"),
`Approved`, `Denied`. Never actually set on any record (Business rule 8).

**`eVetsBenefitApplicationStep`** (5 values, dead model, each carries a `[VetsBenefitApplicationStep(title)]`
display string): `Registration` ("Register"), `ChapterSelection` ("Chapter"), `Application` ("Application"),
`Agreement` ("Agreement"), `Status` ("Status").

**`eVetsBenefitApplicationModificationType`** (`[Flags]`, 9 values + Unknown, dead model's audit bitmask):
`Unknown` = 0, `UpdatedFormData` = 1, `UpdatedChapter` = 2, `UpdatedStudentAgreeCompleted` = 4,
`UpdatedBenAppCompleted` = 8, `UpdatedRegistrationCompleted` = 16, `UpdatedPreferredStep` = 32,
`UpdatedFinalStatus` = 64, `UpdatedAssignedCounsellor` = 128, `UpdatedProgress` = 256. (Despite 9 named
reasons, only 4 are ever actually logged by a real caller: `UpdatedChapter`, `UpdatedRegistrationCompleted`,
`UpdatedBenAppCompleted`, `UpdatedStudentAgreeCompleted` — none of the other five is ever passed by any method
in `VetsBenefitApplicationManager`, consistent with `FinalStatus`/`ScreenerPersonId`/progress never being set.)

**`eVetTaskStepType`** (8 values incl. `Unknown`, live model, the wizard actually rendered — each carries a
`[VetTaskStep(title, url, description)]`): `Unknown`, `ChooseTermDates`, `Register` (→`register.aspx`),
`SelectChapter`, `CompleteBenefitRequestForm` (→`ben.aspx`), `ConsentToAgreementForm` (→`agreement.aspx`),
`BenefitCounselorReview`, `AdministratorReview`.

**`eVetsRequestChangeActionType`** (4 values, confirmed dead — Business rule/data model note): `Unknown`,
`Created`, `Modified`, `Deleted`.

```mermaid
stateDiagram-v2
    [*] --> ChooseTermDates : Student opens Veterans landing page
    ChooseTermDates --> Register : term picked (always "checked", no gate)
    Register --> SelectChapter : Clockwork account exists for this person
    SelectChapter --> CompleteBenefitRequestForm : a chapter DynamicListItem is saved
    CompleteBenefitRequestForm --> ConsentToAgreementForm : at least one value saved on the benefit-request screen
    ConsentToAgreementForm --> BenefitCounselorReview : agreement screen saved (PACKAGE_ENTRY_FOR_REVIEW stamped)\nchecklist becomes read-only from here on
    BenefitCounselorReview --> AdministratorReview : CounselorStatusCid value's text contains "approved"
    BenefitCounselorReview --> BenefitCounselorReview : CounselorStatusCid set to anything else (incl. "denied") - no distinct Denied end state, see Business rule 6
    AdministratorReview --> [*] : AdminStatusCid value's text contains "approved" (final; no onward step)
    AdministratorReview --> AdministratorReview : AdminStatusCid set to anything else
```

Note: this is a **re-evaluated-on-every-page-load** check sequence, not a stored/enforced state machine (M15
Business rule 2) — a staff member (or a direct DB edit) could set the admin status before the counselor
status and the checklist would simply show both as decided; nothing prevents out-of-order review.

## Workflows

**Live system — student journey end to end:**
```mermaid
flowchart TD
    A[Student opens /user/vet/default.aspx] --> B{Module enabled + licensed?}
    B -- no --> Z[Redirect: module disabled]
    B -- yes --> C{Already authenticated?}
    C -- no --> D[register.aspx: preview SIS record via Report + DataSync,\ncreate person, run data sync, email confirmation]
    C -- yes --> E[Pick/confirm term -> Session in ASP.NET Session state]
    D --> E
    E --> F[Select VA chapter: DynamicListItem saved to PerDate+PerStudent]
    F --> G[Complete benefit-request form: chapter-titled or default screen,\nPerDate package + fixed PerStudent screen, incl. document uploads]
    G --> H[Consent to agreement: agreement screen saved,\nraw-SQL review-timestamp set, email confirmation,\nchecklist locks]
    H --> I[Benefit counselor sets CounselorStatusCid/NoteCid\non some staff screen - not found in this decompile]
    I --> J[Administrator sets AdminStatusCid/NoteCid\non some staff screen - not found in this decompile]
    J --> K[Student sees Approved/Denied + note on checklist]
    K -.-> L[Student can submit a Change-in-Benefit request\n(benchange.aspx, capped by VETERANS_MaxChangeInBenefitRequestSubmissions)\nand review past ones (CtrlVetChangeInRequestSummary)]
```

**Unreached rewrite — the wizard it would drive, if anything called it:**
```mermaid
flowchart TD
    A[CreateVetsBenefitApplication(CurrentSemester/NextSemester)Async\nNO CALLER FOUND] --> B[LoadBenefitApplicationBaseAndSingleStepData\ncomputes Min/MaxPageAllow from completion flags]
    B --> C[SaveVetsChapterAsync]
    C --> D[SaveVetsRegistrationDataAsync / SaveVetsBenAppDataAsync\nvia CustomDataManager - M16]
    D --> E[SaveVetsStudentAgreeDataAsync]
    E --> F[Status step: reads FinalStatus/Screener/Certifier/CurrentProgressStep/Notes\nNONE OF THESE ARE EVER WRITTEN BY ANY METHOD FOUND]
```

## Notifications and documents

| Trigger | Recipient | Setting/source | Notes |
|---|---|---|---|
| Registration completed (new account created) | Student | `Setting.VETERANS_Email_RegistrationConfirmation`, from/signature via `eWebModule.Veterans` defaults | `register.aspx.CreateUserAndRunDataSync`, mail-merge (M17) + `IEmailClientManager`/`TPMailMan` |
| Agreement form submitted | Student | `Setting.VETERANS_Email_StudentConfirmationOnAgreementFormSubmit`, same from/signature defaults | `agreement.aspx.btn_agree_Click` |
| Change-in-benefit request submitted | Student | `Setting.VETERANS_Email_ChangeInBenefitRequestSubmissionConfirmation`, `Group.VETERANS` | `benchange.aspx.btn_save_Click` — uses a different `SendEmail` overload than the other two and does not set an explicit from/signature override (inconsistency, see Pain points) |
| Any Vets (model B) business event | None | — | No email/document call found anywhere in `VetsBenefitApplicationManager`/DAO |

## Permissions and settings

- **No Veterans-specific permission, role, or `eCoreGroup` value exists.** Student-side pages require only
  `GroupMembership.student` (`register.aspx`) or a general authenticated identity. Whatever staff screen sets
  the counselor/admin status fields would be governed, like every other Dynamic Forms screen, by the generic
  screen-numbered `UserPermissionEnum.ViewScreen`/`ModifyScreen` (M02/M16) — but that screen was not located in
  this decompile (Open question 2). `[CODE]`/`[NEEDS-HUMAN]`
- **`Setting.MODULES_ENABLED_Veterans`** + **`Group.VETERANS` licensing** — the module on/off switch, checked
  in the Veterans master page and the post-login router (`LoginS.aspx`). `[CODE]`
- **Live-system settings** (`Group.VETERANS` = 330000 range, all in the single `Setting` enum): `_LastModifiedTime`,
  `_ChapterCid`, `_ApplicationStatusTitle`, `_ApplicationStatusIntro`, `_CounselorStatusCid`,
  `_CounselorNoteToStudentCid`, `_AdminStatusCid`, `_AdminNoteToStudentCid`, `_PackageFormNum`,
  `_AgreementFormNum`, `_StaticPerStudentForm`, `_Email_StudentConfirmationOnAgreementFormSubmit`,
  `_DataSync_PreviewNotetakerDataReportId`, `_Email_RegistrationConfirmation`,
  `_MaxChangeInBenefitRequestSubmissions`, `_ChangeInBenefitScreenNum`, `_ChangeInBenefitStatusCid`,
  `_Email_ChangeInBenefitRequestSubmissionConfirmation` — 18 settings total, every one a screen number, a
  control id, an email template id, or display text. **No settings group exists for the `Vets` model at all**
  (zero `Setting`/`SettingManager`/`OldUserSetting` reads anywhere in `Common.Core.Vets`/`Common.DAO.Impl.Vets`)
  — it is the one part of this module that is architecturally self-contained rather than config-driven.
  `[CODE]` — forwarded for the centrally-merged `settings-catalog.md`.

## Integrations and jobs

- **M16 (Dynamic Forms / Custom Forms)**: model A is built entirely on the generic Dynamic Forms engine
  (`PerDate`/`PerStudent` table families, `DynamicData*ClientManager`); model B's three `SaveVets*DataAsync`
  methods are the confirmed sole caller of `CustomDataManager.SaveCustomFormsDataAsync` (already documented in
  M16 — not re-derived here). `[CODE]`
- **M11 (Courses/terms)**: model A uses `Session`/`AcademicTerm` (the ordinary term-chooser mechanism); model B
  is the one confirmed consumer of the separate `Semester` entity (refines M11's existing note — the consumer
  is specifically the unreached branch). `[CODE]`
- **M16 (Workflows)**: model B reads (never writes) the shared `WorkflowProgress` table via
  `WorkflowProgressStepDAO.GetProgressStepFromRecord` — a real, if inert, reuse of that infrastructure
  (Business rule 9), distinct from `WorkflowManager.LoadWorkflowAsync` which M16 found has zero callers
  anywhere including here. `[CODE]`
- **M18 (Reports) / M19 (Data sync)**: `register.aspx` runs a staff-configured Report to resolve a username to
  a student number, then calls the Data-Sync preview/full-sync APIs to pull SIS name/email and create the
  account. `[CODE]`
- **M17 (Mail merge/email)**: all three live-system confirmation emails go through
  `MailMergingEmailClientManager`/`IEmailClientManager` (M17's live TPMailMan/MailBee pipeline). `[CODE]`
- **M01/M22 (Cards dashboard)**: `CardLoaderVetsApplicationsStudent` is a real, reflection-discovered
  `ICardLoader` in the confirmed-live `ICardHub`/`CardManager` system (M01) — the only live touchpoint into
  model B, and it always returns an empty result (CW-M15-020). `[CODE]`
- **No scheduled/Hangfire job anywhere references `Veteran` or `Vets`.** `[CODE]`

## DB objects referenced

(Also forwarded for the centrally-merged `db-objects-referenced.md`.)

| Object | Type | Read/Write | Notes |
|---|---|---|---|
| `InfoPM` / `MainInfoPM` / `DateTimeInfoPM` | Tables | Read/Write | Live system's actual storage — M16's generic `PerDate` ("PM") table family; also directly queried by `VeteranDAO.LoadBenefitRequests` with hand-written SQL. **Confirmed present in live schema**, PKs `appointmentid`/`DataID`/`DataID`, 2,826/11,229/3,524 rows respectively. `[CODE: live schema export]` |
| `MainInfoPS` (+ family) | Tables | Read/Write | Live system's `PerStudent` ("PS") fields. **Confirmed present**, PK `DataID`, 48,863 rows. `[CODE: live schema export]` |
| `dynamiccontrols` / `dynamicscreencontrols` | Tables | Read | Queried directly by name (`VETERANS_PACKAGE_ENTRY_FOR_REVIEW`) in `agreement.aspx`'s code-behind, bypassing any DAO |
| `LookupLists` / `lookupgroups` | Tables | Read | Chapter + status drop-list option source |
| `VetsBenefitApplication` | Table (designed, not built) | — | **Confirmed absent from the live schema** — not merely dead code, the table itself was never created. `[CODE: live schema export]` |
| `VetsChapter` | Table (designed, not built) | — | **Confirmed absent**. `[CODE: live schema export]` |
| `VetsBenefitApplicationHistory` | Table (designed, not built) | — | **Confirmed absent**; no entity class either. `[CODE: live schema export]` |
| `VetsBenefitApplicationStatusDetailNotes` | Table (designed, not built) | — | **Confirmed absent**. `[CODE: live schema export]` |
| `WorkflowProgress` | Table | Read only (here) | Shared with M16; real live table, but the FK from Vets never populated (and Vets' own side never existed to populate it from) |
| `Semester` | Table | Read | M11's table; only reached via the dead model |
| `people` | Table | Read | Joined for display names in both models |
| `CustomDataPerStudent` / `CustomDataPerSemester` | Tables | Write (if ever reached) | M16's CustomForms tables — would have been the dead model's field-capture target, had it ever been wired up |

No stored procedures specific to Veteran/Vets were found in code, and the live `04-all-procedures-views-functions.csv`
export confirms zero procedures/views/functions named `*vets*` or `*veteran*` exist in the database either —
all access is inline ad-hoc SQL through `Databases.DatabaseLayer`, consistent with the dominant pattern found
across the rest of the system. `[CODE: live schema export]`

## UI entry points

Layout = `[NEEDS-HUMAN]` for every row (ASPX markup/Telerik configuration not in the decompiled DLLs).

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/user/vet/vet.master` (`user_vet_vet`) / `vet_noMenu.master` | Student | Veterans-section master pages; enforce module-enabled + licensing gate |
| `ClockWorkWeb/user/vet/Default.aspx` (`user_vet_Default`) | Student | Landing page hosting `CtrlTaskCheckList`; redirects to login if not authenticated |
| `ClockWorkWeb/user/vet/Login.aspx` (`user_vet_Login`) | Student | Veterans-skinned login page, exempted from the global auth filter |
| `ClockWorkWeb/user/vet/register.aspx` (`user_vet_register`) | Student | New-veteran account creation (CW-M15-004) |
| `ClockWorkWeb/user/vet/ben.aspx` (`user_vet_ben`) | Student | Benefit-request form (CW-M15-006) |
| `ClockWorkWeb/user/vet/agreement.aspx` (`user_vet_agreement`) | Student | Agreement/consent form (CW-M15-007) |
| `ClockWorkWeb/user/vet/benchange.aspx` (`user_vet_benchange`) | Student | Change-in-benefit request (CW-M15-010) |
| `ClockWorkWeb/user/vet/err.aspx` (`user_vet_err`) | Student | Generic error display |
| `ClockWorkWeb/ctrls/vet/CtrlVetChangeInRequestSummary` | Student | Past change-in-benefit submissions grid (CW-M15-011) |
| `Common.UI.Web.Veterans.Controls.CtrlTaskCheckList` | Student | The 7-step wizard/checklist itself (CW-M15-002), hosted on `Default.aspx` |
| Benefit-counselor / administrator review screen | Benefit counselor, Administrator | **Not found anywhere in this decompile** — see Open question 2 |
| Vets (model B) application wizard UI | — | **Not found anywhere** — see Business rule 1 |
| Vets chapter-catalog admin UI | Staff/admin (intended) | **Not found anywhere**; even if found, could only read (CW-M15-017) |

## Open questions `[NEEDS-HUMAN]`

1. **RESOLVED by Phase 4 live-database evidence.** A full export of the live production schema confirms zero
   `Vets*`/`Veteran*` tables, views, procedures, or functions exist anywhere in the database — not empty,
   genuinely never created. Combined with the code-level finding (zero UI callers, zero populated rows
   possible since the creation methods have no caller), this settles the question without needing to ask
   staff: the `Vets` model (model B) has never run in production at this site, at all, ever. `Vets`/`VetsChapter`/
   `VetsBenefitApplication*`/`VetsChangeInBenefitApplication`/`VetsRequestChangeAction`/`AgreementFormConsent`
   and their full DTO/WCF/client-manager/REST scaffolding are confirmed candidates to drop rather than port;
   a rebuild can treat model B purely as a design reference (Pain point 1) with no migration concern.
   `[CODE: live schema export]`
2. **Where do a benefit counselor and an administrator actually set their status/note fields today?** No web
   page, WinForms screen, or `DynamicScreens` tool referencing `VETERANS_CounselorStatusCid`/`AdminStatusCid`
   (by Setting key or literal control name) was found. Options not ruled out: a generic staff "view this
   student's dynamic-form data for screen N" tool elsewhere in the portal not named "vet", the WinForms desktop
   client (whose host `.exe` is itself missing from this decompile per Phase 1), or direct DB/report edits.
3. **Is the Reports-based username→student-number lookup in `register.aspx`
   (`VETERANS_DataSync_PreviewNotetakerDataReportId`, falling back to a *Notetaking* module setting,
   `NOTETAKINGB_ReportIdToRetreiveNotetakerStudentNumberFromUsername`) intentional reuse, or a copy-paste leftover
   from the Notetaking registration flow?** The fallback setting's name has nothing to do with Veterans.
4. Confirm whether `VeteranDynamicFormIds`/`VeteranImportantAnswers` (Common.UI.Web.Entity.Veteran, zero
   consumers found) are genuinely dead leftovers from an earlier, more explicit version of `ben.aspx`, or
   whether some other part of the system (a report, an export) is expected to populate/read them.
5. Confirm the actual VA chapters/program types in use today (the unused `VeteranDynamicFormIds` class names
   30/33/35/1606/1607) so the rebuild's chapter list matches what the institution actually needs — chapter
   values live entirely in DB-configured lookup-list rows, not in code, so this cannot be confirmed from source.

## Pain points and improvement ideas

*(Observations from the code only — not confirmed with staff.)*

1. **The one module most dominated by "built a whole second system, never wired it up."** Every other module
   in this project found at most a few unreached operations alongside a live feature; here the entire fuller,
   architecturally cleaner model (B) — its own tables, its own step enum, Custom-Forms-based field capture,
   Workflow-table integration, staff screener/certifier fields — has no caller for its one entry point
   (creating an application), so nothing downstream can ever run either. A rebuild should treat model B as a
   design sketch to learn from (it is, in several ways, a better-structured version of model A's idea) rather
   than code to port.
2. **Three different ways of locating "which Dynamic Forms control is this" inside the same handful of live
   pages**: by `Setting`-configured control id (`VETERANS_ChapterCid` etc. — the majority), by literal control
   *name* string queried directly against `dynamiccontrols` (`VETERANS_PACKAGE_ENTRY_FOR_REVIEW` in
   `agreement.aspx`), and by literal control name through `IDynamicFieldClientManager.LoadFieldByName`, cached
   in `ClientCache` (`VETERANS_DATE_CHANGE_IN_BEN_SUBMIT_DATE` in `benchange.aspx`). A rebuild should pick one
   mechanism.
3. **Two of the three live confirmation emails bypass the raw-SQL-in-code-behind pattern seen elsewhere in
   this project (M16), but `agreement.aspx`'s "mark package for review" write does not** — it runs a hand-built
   `IF EXISTS...UPDATE...ELSE INSERT` directly against `datetimeinfopm` from the ASPX code-behind instead of
   going through `DynamicScreenLayout.SaveDynamicData`/any manager, the same bypass pattern M16 flagged for
   Online Forms/Surveys.
4. **Approval/denial is detected by a case-insensitive substring match on free-text status display text**
   (`"approved"` anywhere in the string), in two independent places (`VeteranClientManager.CounselorResult`/
   `AdministratorResult` and `VeteranDAO.GetStatus`). Renaming a status option in the admin lookup-list editor
   (e.g. "Approved - pending paperwork" vs. "Not approved yet") would silently change outcomes with no code
   change and no validation catching the mismatch.
5. **The live wizard's step-unlock logic has no persisted audit trail at all** — unlike model B (which logs a
   modification-type history row per change, even though nothing reads it back), model A's `CtrlTaskCheckList`
   recomputes everything from current data on every page view with no record of who set the counselor/admin
   status, when, or what it changed from.
6. **`benchange.aspx`'s confirmation email uses a different `SendEmail` overload than `register.aspx`/
   `agreement.aspx`** and does not set the `eWebModule.Veterans` default from-address/signature dictionary
   entries the other two set explicitly — likely still works (the overload may default them internally) but
   is an inconsistency worth checking before relying on it in a rebuild.
7. **`IVetsChapter`'s WCF contract exposes only reads; the DAO/manager's create/update/delete/disable
   operations have no wire operation at all.** Even disregarding "no UI calls any of this," a hypothetical new
   caller could not reach chapter-CRUD without first adding contract operations — the asymmetry suggests the
   write side was deliberately held back (perhaps pending the admin UI that was never built) rather than
   simply forgotten alongside everything else.
