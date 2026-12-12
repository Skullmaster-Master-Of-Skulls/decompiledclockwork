# M12: Instructor portal

Status: done | Sources: `Common.UI.Web.Instructors` (12 files, all read), `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/instructor`
(21 files, all read), `ClockWorkWeb/TechnoPro/ClockWorkWeb/ctrls/Instructor` (8 files incl.
`FinalExamUploadRequestsMode/*`, all read), `ClockWorkController/Instructor.cs`, `ClockWorkWebAPI/ClockWorkAPIReplacement/
{Instructor,Course,CourseContactInformation,CourseContactPermissionLevel}.cs`, `ClockWorkWebAPI/AuthenticationAuthorization/
{Utility,GroupMembership}.cs`, `Common.UI.ClientManager.Web.Auth/WebAuthenticationAuthorizationWebClientManager.cs`,
`Common.UI.ClientManager.Web.Core.Impl.Local/.../LookupCourses/InstructorClientHelper.cs`, `Common.UI.Web.Entity/
AuthenticationAuthorization/ClockWorkIdentity.cs`, `Common.Public/.../Entities/LookupCourses/ePermissionForCourse.cs`,
`ClockWorkWeb/.../ctrls/ClockWorkLoginControl.cs` (instructor branch), `eClockWorkWebPage.cs` (Instructor_* menu entries),
plus targeted grep across the repo for `INSTRUCTOR_*` settings, `sp_Instructor_*` stored procedures and `userinstructor`/
`lucoursedata`/`lucoursealternatecontact` table references. Cross-referenced (not re-read in depth): M01 (`People`,
auth engine), M04 (`Accommodations`), M08 (`AppointmentsTestBooking` — exam upload/acknowledgement business rules already
documented there), M11 (`LookupCourses`/`LookupInstructor`), M16 (`DynamicForms`/`DynamicScreenLayout`), M17 (mail-merge
letter generation). | Coverage: no WCF service contract exists for this module (confirmed — see Purpose); every
`.cs` file under the three source folders above was opened and traced; **11 of 11** classes in
`Common.UI.Web.Instructors.Controls` confirmed to be unbuilt scaffold with zero logic (see Purpose).

## Purpose

M12 is the self-service web portal through which a course's instructor — or a delegated "alternate contact"
(e.g. a TA or department assistant) — views which of their students have accommodations, views and
acknowledges accommodation letters, and submits/uploads the actual test or exam file plus its logistics
(date, time, duration) for a class test that accessibility-office staff will proctor. It is a thin
presentation layer: it owns no entity or DTO domain of its own. Every piece of data it shows or writes lives
in another module's model — course/instructor/alternate-contact records (M11 `LookupCourses`), accommodation
letters and dynamic-form data (M04/M16), class-test/exam-file records (M08 `AppointmentsTestBooking`), and
the login/identity resolution (M01 `Authentication`/`Membership`). `[CODE]`

**This module is confirmed to be presentation-only, as the plan anticipated** — but the investigation also
confirmed something stronger than "no domain was assigned": the dedicated control-library project
`Common.UI.Web.Instructors.Controls` that Phase 1 flagged as having "no first-party project references" is
not merely thin, it is **entirely unbuilt**. All 11 of its control classes (`CtrlCourseChooser`,
`CtrlInstructorQueue`, `CtrlStudentsInCourse`, `CtrlTestBasicInfo`, `CtrlTestCopyList`, `CtrlTestStudentList`,
`CtrlUploadTestCopy`, `CtrlAccommodationLetterForStudent`, `CtrlCourseUpcomingTests`, `CtrlInstructorCourseList`,
`CtrlInstructorTestForm`) are byte-for-byte the same 43-line Visual Studio "Web Custom Control" scaffold: a
single `Text` bindable property backed by ViewState, and a `RenderContents` override that writes that text
back out. None of them reference any client manager, DAO, or business-logic class, which is exactly why
Phase 1 found zero first-party `<ProjectReference>` entries on the project — there is nothing in it that
needs one. `[CODE]` This explains why the plan's hint (`Common.UI.Web.Instructors`) and the *actual* working
instructor portal (`ClockWorkWeb/user/instructor` pages + `ClockWorkWeb/ctrls/Instructor` user controls) are
two different, unrelated code trees: the named-after-the-feature control library was apparently scaffolded
early (one class per planned screen — the names map almost 1:1 onto the real pages) and then abandoned in
favour of building the real thing directly as ASP.NET WebForms pages/user controls in `ClockWorkWeb`. No
feature described below is implemented by any class in `Common.UI.Web.Instructors`.

There is also **no dedicated instructor WCF service contract** — a repo-wide search for `IInstructor*` under
`ClockWorkServer.Contracts` returns nothing `[CODE]`. The instructor pages call directly into M11's
`ILookupInstructorClientManager`/`ILookupCourseClientManager`, M08's `IClassTestDefinitionClientManager`/
`IExamFileClientManager`/`ITestBookingClientManager`/`IExamRequestClientManager`, M17's
`IMailMergingDocClientManager`, plus one small static helper class of their own
(`InstructorClientHelper`, in `Common.UI.ClientManager.Web.Core.Impl.Local`) that wraps a single stored
procedure for the one query the instructor letters screens need that isn't already exposed elsewhere. A
second, older static helper, `ClockWorkController.Instructor`, is a thin ADO.NET wrapper over the
`lucoursedata`/`lucoursealternatecontact` tables (not a business-logic manager) used by a couple of legacy
screens. `[CODE]`

## Actors and roles

- **Instructor** — a person record identified by `LookupInstructorDTO.InstructorId`, drawn from the course
  catalog (M11 `LookupCourses`), not from the core `People`/`Membership` model that students and staff use.
  Logging in resolves to an `InstructorId` the same way logging in as a student resolves to a `PersonId` —
  see Permissions below. `[CODE]`
- **Alternate contact** — a secondary, per-course delegate (`AlternateContactDTO`/`CourseContactInformation`,
  table `lucoursealternatecontact`) that a course can have in addition to its instructor — e.g. a TA or
  department admin. An alternate contact is a *separate* identity (`AlternateContactId`) with its own
  per-course permission-level flags (`ePermissionForCourse`: `ReceiveEmails` / `AccessTestInfoOnline` /
  `AccessAccommodationLettersOnline`, combinable) that independently gate which of the instructor portal's
  capabilities that specific delegate can use for that specific course. `[CODE]`
  `Common.Public/.../Entities/LookupCourses/ePermissionForCourse.cs`
- **Student** — never logs into this portal, but is the subject of everything the instructor sees (roster,
  accommodation letters, exam-request submissions); cross-ref M01/M04/M08.
- **Accessibility-office staff** — not a direct actor in this module's UI, but the implicit recipient of
  every notification email this module sends, and the actor who actually proctors the exam the instructor
  uploads a file for (M08).
- **System** — no scheduled job or background process was found that is specific to this module; file
  cleanup/retention for uploaded exam files is M08's concern (`ExamFileManager.LoadExamFileIdsOlderThanDate`).

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M12-001 | Instructor/alt-contact login | Instructor, Alt contact | Logs in through the same unified login engine as students/staff/notetakers/tutors (`ClockWorkLoginControl` with `LoginFormType="instructor"`), which calls the identical `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUser`/`ClockWorkAuthenticationClientManager.AuthenticateAndAuthorizeUser` path documented in M01. The only audience-specific behaviour is cosmetic (title/intro/username-label text, failure message) via `INSTRUCTOR_Login_*` settings. | `[CODE]` `ClockWorkLoginControl.TryToAuthenticate`, `user_instructor_Login.cs` | [CODE] |
| CW-M12-002 | Resolve authenticated user as instructor or alternate contact | System | On successful authentication the server-side `ClockWorkUserDTO` carries `ClockWorkIid`/`ClockWorkAltContactId` alongside the student `ClockWorkPid` and notetaker `ClockWorkNid`; whichever is non-zero determines what the session's `ClockWorkIdentity` is allowed to do. A person can in principle resolve to more than one role field at once (the code never asserts exclusivity). | `[CODE]` `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUser`, `ClockWorkIdentity` | [CODE] |
| CW-M12-003 | Report a login problem | Instructor | A "having trouble logging in" button, shown only for the instructor login form when `INSTRUCTOR_LoginProblems_Enabled` is on, emails `INSTRUCTOR_LoginProblems_Email` with the last-attempted username and (if resolvable from the return URL) the course the instructor was trying to reach. | `[CODE]` `ClockWorkLoginControl.btn_loginProblems_Click` | [CODE] |
| CW-M12-004 | Pilot-phase login restriction | Staff (config) | `INSTRUCTOR_RestrictLoginTo` holds a list of instructor ids; if non-empty and the logged-in instructor's id isn't on it, they're redirected to a "not allowed" page with message `INSTRUCTOR_ErrorMessage_Pilot` — a staged-rollout/pilot gate. | `[CODE]` `user_instructor_InstructorMaster.Page_Load` | [CODE] |
| CW-M12-005 | Instructor module license/enable gate | Staff (config), System | Every instructor master page checks `MODULES_ENABLED_Instructor` (redirects to a generic "not allowed" page if off) and calls `LicensingClientWebClientManager.CheckIsModuleLicensed(Group.INSTRUCTOR)`; an institution-wide banner message (`MODULES_MessageInstructor`) can also be shown. | `[CODE]` `user_instructor_InstructorMaster.Page_Load` | [CODE] |
| CW-M12-006 | Self-service password change (legacy) | Instructor | A dedicated "change my password" page checks the old password against a SHA1 hash stored in a standalone `userinstructor.password` column (keyed by email) and writes the new hash back to the same column — a credential store distinct from the core `People`/`Membership` login system. See Open questions: no caller for this table's `password` column was found in the *active* (non-legacy) authentication path. | `[CODE]` `user_instructor_ChangePwd.cs`, `QueryStorage.QS_Select_InstructorByEmail2`/`QS_UPDATE_UpdateInstructorPassword` | [CODE] |
| CW-M12-007 | View list of own courses for a term | Instructor, Alt contact | `courses.aspx` lists the courses the logged-in instructor/alt-contact teaches/supports in the selected term (M11 `LoadInstructorCoursesWithAtLeastOneStudentRegistered`), flagging which ones already have at least one class-test definition, with links through to that course's letters or tests. Session-cached per instructor+term. | `[CODE]` `user_instructor_courses.cs` | [CODE] |
| CW-M12-008 | View students in a course with an available accommodation letter | Instructor, Alt contact | `istudent.aspx` lists, for one chosen course, every student whose accommodation letter is currently allowed to be shown to this instructor (see Business rule 3), each annotated with the acknowledgement date if already confirmed. | `[CODE]` `user_instructor_istudent.cs`, `InstructorClientHelper.GetStudentsCoursesLettersAreAllowedForInstructorByInstructorAndCourse` | [CODE] |
| CW-M12-009 | View one student's accommodation letter (PDF) | Instructor, Alt contact | `iletter.aspx` auto-mail-merges and streams a PDF accommodation letter for one student+course (`IMailMergingDocClientManager.AutoMailMergeAccommodationLetter`, `WhoGeneratingFor=ForInstructor`) if the course hasn't ended (plus a configurable grace period) and the requester is actually assigned to that course. Letter *generation* itself is M17's mechanism. | `[CODE]` `user_instructor_iletter.cs` | [CODE] |
| CW-M12-010 | View one student's accommodation letter (HTML, inline) | Instructor, Alt contact | `ilettercontent.aspx` is the same check and merge as CW-M12-009 but renders the merge result as inline HTML (`OutputType=Html`) instead of downloading a PDF — a second rendering path for the same letter. | `[CODE]` `user_instructor_ilettercontent.cs` | [CODE] |
| CW-M12-011 | Acknowledge having viewed a student's accommodation letter | Instructor, Alt contact | A reusable control (`CtrlInstructorConfirmViewedLetter`) presents an "I agree" checkbox with a configurable message; submitting it stamps `DateLetterReturned` on the course registration (M11/M04) and emails the student a confirmation. Once confirmed, the control shows the confirmation date instead of the checkbox on later visits. | `[CODE]` `ctrls_Instructor_CtrlInstructorConfirmViewedLetter.cs` | [CODE] |
| CW-M12-012 | Browse all accommodation letters across all own courses for a term | Instructor, Alt contact | `letters.aspx` is the across-courses equivalent of CW-M12-008/009: one grid, one term, every (student, course) pair with a visible letter, each row linking straight to `iletter.aspx`. | `[CODE]` `user_instructor_letters.cs`, `InstructorClientHelper.GetStudentsCoursesLettersAreAllowedForByInstructorAndDateRange` | [CODE] |
| CW-M12-013 | Per-course alternate-contact delegated permissions | Alt contact (subject), Staff (config elsewhere) | An alternate contact's access to receiving emails, viewing test info online, and viewing accommodation letters online is independently controlled per course via `ePermissionForCourse`/`CourseContactPermissionLevel` flag combinations; the instructor portal's course chooser and letter/test screens all check the relevant bit before granting access. (Where staff actually set these flags was not found in this module's UI — likely a staff-side course-management screen outside this module's scope.) | `[CODE]` `ePermissionForCourse`, `ctrls_Instructor_CtrlInstructorCourseChooser.LoadCourses`/`SetSelectedItem` | [CODE] |
| CW-M12-014 | Create a new class-test/exam definition from the portal | Instructor, Alt contact | `ExamUpload.aspx?newtest=1` lets the instructor define a brand-new class test (course, date, start/end time → duration) rather than editing one staff already created; disabled entirely by `INSTRUCTOR_HideAddTestOption`, and gated by a separate "too close to today" cutoff (`INSTRUCTOR_CutoffNewClasTestCreateDate`). | `[CODE]` `user_instructor_ExamUpload.SetupForNewClassTestDefinition`, `user_instructor_UploadedExams.btn_addTest_Click` | [CODE] |
| CW-M12-015 | Edit an existing class test's date/time/duration and info | Instructor, Alt contact | `ExamUpload.aspx?examid=` loads an existing class-test definition (after re-confirming the requester is the assigned instructor/alt-contact — cross-ref M08 CW-M08-005) and lets them change date, start/end time and course-specific dynamic fields, subject to two independent cutoff windows (Business rule 6). | `[CODE]` `user_instructor_ExamUpload.SetupForExistingClassTestDefinition` | [CODE] |
| CW-M12-016 | Instructor acknowledgement of exam-booking requests (single or per-student) | Instructor, Alt contact | When `INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests` is on, the upload wizard requires either one Yes/No choice for the whole course or one per student in the roster grid (`INSTRUCTOR_InstructorConfirm_ConfirmEachStudent`) before the submit completes; full business rule already documented as M08 CW-M08-025/026 — this module is the UI that drives it. | `[CODE]` `user_instructor_ExamUpload.Submit`, `GetSingleInstructorAcknowledgeCode` | [CODE] |
| CW-M12-017 | Per-exam custom dynamic-form fields | Instructor, Alt contact | An institution-configurable set of extra fields (via the `DynamicScreenLayout`/`DynamicForms` engine — M16) is rendered into the upload wizard, keyed by `INSTRUCTOR_uploadscreennum` (or `INSTRUCTOR_OverrideExamInfoFormNum` for the read-only exam-info-confirmation page), and saved against the exam id as `ScreenType_InstructorPerExam` data. | `[CODE]` `CtrlInstructorTestExamDynamicFormData.cs` | [CODE] |
| CW-M12-018 | Upload the exam/test file | Instructor, Alt contact | The wizard's final step accepts one file (type-checked against `INSTRUCTOR_allowedfiletypes`, size-checked against the app's `httpRuntime.maxRequestLength`), stages it in session as a "temp exam file" (`visible=0` row in `examfiles`) so a user can change their mind, then on submit flips it visible and tags the class test as "delivered online". | `[CODE]` `user_instructor_ExamUpload.UploadFileAndRememberItForLater`/`TryToUsePreviouslyUploadedTempFileFromSession` | [CODE] |
| CW-M12-019 | View/download/remove previously uploaded exam files for a course | Instructor, Alt contact | `UploadedExams.aspx` lists every class test for the course with its upload/edit status, a per-row cutoff-aware "edit" link, and (via `CtrlInstructorExamUpload`) a grid of previously uploaded files with view/remove actions, permission-checked per M08's `LoadExamFilesByExamCheckProfAltContactPermissions`. | `[CODE]` `user_instructor_UploadedExams.cs`, `CtrlInstructorExamUpload.cs` | [CODE] |
| CW-M12-020 | Email notification on test/exam info update | Staff, Instructor | Submitting the upload wizard emails `INSTRUCTOR_Tests_EmailOnTestUpdate` (or `..._EmailOnExamUpdate` for final exams, falling back to the test template if no active exam template exists) with a mail-merge context built from the course/instructor/students/acknowledgement text; if the date/time or duration actually changed from what was previously stored, a *second*, separate email (`INSTRUCTOR_Email_ChangedDateTimeOfTest`) also fires with the old vs. new values. | `[CODE]` `user_instructor_ExamUpload.Submit` | [CODE] |
| CW-M12-021 | Final-exam request mode: propose three ranked candidate date/times | Instructor, Alt contact | A parallel upload flow (`FinalExamUpload.aspx` + `CtrlInstructorFinalExamDateTimeGrid`), active only when `EXAMBOOKING_FinalExamRequest_Enabled` is on and not disabled per-instructor-UI (`INSTRUCTOR_DisableExamRequestInterfaceForInstructors`): instead of fixing one date/time, the instructor ranks up to three candidate slots from an institution-configured grid of dates/times (`INSTRUCTOR_ExamRequestRules`, an XML setting), which staff presumably use to pick the actual final slot (not traced to a staff-side consumer in this pass). | `[CODE]` `CtrlInstructorFinalExamDateTimeGrid.cs` | [CODE] |
| CW-M12-022 | Final-exam request mode: choose/reuse course and existing final-exam definition | Instructor, Alt contact | `FinalExamUploadChooseCourse.aspx` lists the instructor's current/future courses; if a final-exam class-test definition already exists for the chosen course in the current session's date range, it's reused (picking the one with instructor-choice text already filled in, filtered by `INSTRUCTOR_CutoffForUpdatingTests`) rather than creating a duplicate. | `[CODE]` `FinalExamUploadChooseCourse.cs` | [CODE] |
| CW-M12-023 | Final-exam request mode: view students who submitted exam requests | Instructor, Alt contact | `CtrlInstructorExamStudentList` (gated by `INSTRUCTOR_InstructorConfirm_ShowStudentList`) lists students who filed an `ExamRequest` (M08 CW-M08-006) for the course, so the instructor can see who needs the final-exam slot they're proposing. | `[CODE]` `FinalExamUploadRequestsMode/CtrlInstructorExamStudentList.cs` | [CODE] |
| CW-M12-024 | Final-exam request mode: confirmation/summary screen | Instructor, Alt contact | `CtrlInstructorExamConfirmExamDetails` renders a single review screen (course, the three ranked dates, duration, dynamic-form summary, files to upload, previously uploaded files, and — if enabled — the requesting-student list) with a print button, before the instructor finalizes submission. | `[CODE]` `FinalExamUploadRequestsMode/CtrlInstructorExamConfirmExamDetails.cs` | [CODE] |
| CW-M12-025 | Instructor portal landing/help page | Instructor, Alt contact | `default.aspx`/`DefaultAuth.aspx` show a configurable welcome message (`INSTRUCTOR_WelcomeMessage`); if the logged-in identity turns out to have neither an `InstructorId` nor `AlternateContactId` but does have a plain `PersonId` (i.e. a student landed here), it redirects them to the student home page instead. | `[CODE]` `user_instructor_Default.cs`/`DefaultAuth.cs` | [CODE] |
| CW-M12-026 | Generic "not allowed"/error message page | Instructor | `Message.aspx?msgcode=` renders one of a small set of canned messages (not-allowed, not-allowed-to-add-exam) used as the catch-all redirect target from every access-control check in this module. | `[CODE]` `user_instructor_Message.cs` | [CODE] |

*(26 features; this module has no WCF contract of its own, so "coverage" is measured as 100% of the 35
`.cs` files under its three home folders having been opened and traced, cross-referencing the underlying
operations already catalogued under M08/M11/M17 rather than re-numbering them here.)*

## Business rules

1. **Instructor/alt-contact identity is resolved by the same authentication engine as every other audience**
   (M01), not by a separate instructor-specific login mechanism. The `eWebPageTargetAudience.Instructor`
   value only changes *which login page URL* is shown and *which failure-help text* appears — the actual
   credential check (`ClockWorkAuthenticationClientManager.AuthenticateAndAuthorizeUser`) and group
   resolution are identical to the student/staff path. `[CODE]`
2. **A legacy, parallel local password store for instructors (`userinstructor.password`) still has a live
   self-service UI, but the authentication path that would check it is itself disabled.**
   `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUserLegacy` explicitly logs `"Legacy mode
   is not supported in this version!"` and returns `null` without delegating to
   `ClockWorkWebAPI.AuthenticationAuthorization.Utility` (the class whose `instructor`/`instructoremail`
   branches actually read `userinstructor.password`). `user_instructor_ChangePwd.aspx` has no gate on
   `IsInLegacyMode` and will happily hash and store a new password into that column regardless. See Pain
   points. `[CODE]`/`[INFERRED]` (that the column is genuinely unread today; confirm with staff/DB).
3. **An instructor's or alt-contact's view of a student's accommodation letter is gated by a stack of
   independent conditions, all evaluated inside one stored procedure** (`sp_Instructor_GetStudentsCoursesLettersAllowed`):
   `INSTRUCTOR_LettersEnabled` must be on; the accommodation's expiry date (keyed by
   `TESTBOOKING_AccommodationsExpiryDateCid`, with `TESTBOOKING_AccommodationsTreatEmptyExpiryDateAsExpired`
   deciding how a blank expiry is treated) must not have passed, *unless* one of the "show anyway" escape
   hatches applies (`INSTRUCTOR_ShowStudentAccommodationLettersForStudentsWhereTheLetterWasGenerated`,
   `..._ForAnyStudentWithActiveAccommodationExpiryDate(AndSelfRegApproved)`); and a specific accommodation
   control id can be configured to suppress (or, inverted via `INSTRUCTOR_ReverseDontShowStudentAccommodationCid`,
   to be the *only* thing that allows) instructor visibility (`INSTRUCTOR_DontShowStudentAccommodationCid` —
   cross-ref M04's note on the same setting). `[CODE]`
4. **Viewing or re-generating a specific letter is separately gated by course-end-date + grace window**,
   independent of rule 3: `iletter.aspx`/`ilettercontent.aspx` both re-check that
   `course.EndDate + INSTRUCTOR_AccommodationLetterCourseEndDateAuthorizationExtensionInDays >= today` before
   allowing the merge/download to actually run, hiding the view buttons (showing only an "the course has
   ended" message) otherwise. `[CODE]`
5. **Acknowledging a letter and editing test info both require the requester to actually be assigned to the
   course** — `ICourseRegistrationClientManager.IsInstructorOrAltContactTeachingStudentsCourse` (letters) and
   a per-alt-contact/instructor `ePermissionForCourse` flag check (`AccessTestInfoOnline`) against the
   specific course's `LookupCourseDTO.Instructors`/`AlternateContacts` lists (tests) are both re-verified on
   every page load, not just at login. `[CODE]`
6. **Editing an existing class test's date/time is gated by two independent cutoff windows**, not one:
   `INSTRUCTOR_CutoffForUpdatingTests` gates the whole edit screen (past it, the entire row becomes
   unclickable with "Passed cutoff"); `INSTRUCTOR_CutoffForUpdatingTestDateTime` separately gates *just* the
   date/time fields (if its own cutoff has passed, the date/time inputs are disabled but other fields, e.g.
   the dynamic-form data, remain editable). Adding a brand-new test is gated by a third, independent cutoff,
   `INSTRUCTOR_CutoffNewClasTestCreateDate`. `[CODE]`
7. **Adding or editing a test/exam is also blocked once the course itself has ended**, with its own grace
   period (`INSTRUCTOR_TestExamCourseEndDateAuthorizationExtensionInDays`) distinct from rule 4's letter
   grace period — the two course-end extensions are configured and evaluated completely independently even
   though they serve an analogous purpose. `[CODE]`
8. **Submitting the upload wizard always sends a staff-facing notification email, and conditionally sends a
   second one.** The first (`INSTRUCTOR_Tests_EmailOnTestUpdate`/`..._EmailOnExamUpdate`) fires unconditionally
   on every successful submit; the second (`INSTRUCTOR_Email_ChangedDateTimeOfTest`) only fires if the
   date/time or duration the instructor just saved differs from what was loaded at the start of the edit —
   detected by comparing against hidden fields (`originalExamDate`/`originalExamDuration`) populated on page
   load, not by a server-side diff against the database. `[CODE]`
9. **The final-exam "request mode" flow (ranked candidate date/times) and the ordinary single-date upload
   flow are two separate, settings-gated UIs over the same `ClassTest`/`ExamFile` data**, not two different
   data models: `EXAMBOOKING_FinalExamRequest_Enabled` turns the feature on; if on, `UploadedExams.aspx`
   itself decides per-row whether to link to `FinalExamUpload.aspx` or the ordinary `ExamUpload.aspx` based
   on the stored `typecode` ('F' = final). `INSTRUCTOR_DisableExamRequestInterfaceForInstructors` can turn
   the *interface* back off for instructors specifically while leaving the underlying request data and
   setting on for other purposes. `[CODE]`
10. **File validation happens twice, with different allowances.** `INSTRUCTOR_allowedfiletypes` filters by
    extension both when selecting (client/server) and validating; the max file size is derived live from the
    web app's own `httpRuntime.maxRequestLength` config value (minus a 100-unit buffer) rather than from any
    instructor-specific setting — so the effective exam-file size ceiling is a side effect of a global ASP.NET
    setting, not a documented business rule. `[CODE]`
11. **A "staged" uploaded file survives navigation inside the wizard by being written to the database
    immediately as an invisible row**, not just held in server memory/session: `UploadTempExamFile`/
    `UploadTempExamFileReplace` insert into `examfiles` with `visible=0`; only on final submit does
    `TryToUsePreviouslyUploadedTempFileFromSession` flip it to `visible=1` and attach it to the real exam id.
    If the instructor clicks "upload again," the temp row is hard-deleted. `[CODE]`

### Business rules — confirmed/refined against the live database (Phase 4)

12. **For alternate contacts the per-course `ePermissionForCourse` bit-check is live and enforced at the SQL
    level; for instructors, the equivalent check has been deliberately disabled.** The two scalar functions
    that gate access are `dbo.AltContactAllowed(@lucourseid, @alternatecontactid, @permissionlevel)` and
    `dbo.InstructorAllowed(@lucourseid, @instructorid, @permissionlevel)`. `AltContactAllowed`'s live body still
    checks `(altpermissionlevel & @permissionlevel) > 0`. `InstructorAllowed`'s live body has that exact same
    check **commented out** (`--AND (@permissionlevel=-1 OR (instructorpermissionlevel & @permissionlevel)>0)`)
    and replaced with a bare "is this instructor assigned to this course at all" test — the `@permissionlevel`
    parameter is accepted but silently ignored. Both functions are live and called from `LookupInstructorDAO`/
    `QueryStorageLookupCourses` (M11), and `AltContactAllowed` is additionally called directly from M08's own
    `ExamFileManager` (the exam-file permission check, CW-M08-023). This is hard DB-level proof of — and the
    root cause for — this module's existing observation that "instructors themselves appear to have no
    equivalent per-course restriction": it is not an emergent property of there being no UI for it, it is a
    disabled check, left in the source as a commented-out line. `[CODE: dbo.InstructorAllowed, dbo.AltContactAllowed]`
13. **`sp_Instructor_GetStudentsCoursesLettersAllowed`'s visibility logic is three independently-OR'd
    pathways, not one primary gate with escape hatches as previously summarized.** Reading the live procedure
    body precisely: a (student, course) row is visible to the instructor/alt-contact if
    `InstructorNotAllowedToView` is false, **and** at least one of — (a) the student's self-registration
    request for that course has `status=8` (approved) — **this alone is always sufficient, unconditionally**;
    (b) `INSTRUCTOR_ShowStudentAccommodationLettersForAnyStudentWithActiveAccommodationExpiryDate` is on and the
    accommodation is not expired; (c) `INSTRUCTOR_ShowStudentAccommodationLettersForStudentsWhereTheLetterWasGenerated`
    is on and a letter was already issued. The `...AndSelfRegApproved` setting variant is not a fourth OR'd
    escape hatch — it is a **mode switch** that replaces the whole three-way OR with a single stricter AND
    (self-reg approved **and** accommodations not expired, simultaneously). Both the accommodation-expiry check
    and the `INSTRUCTOR_DontShowStudentAccommodationCid` suppression check are evaluated against the student's
    **template-level** accommodation data (`courseid=0` in `datetimeinfoaccommodationps`/`maininfoaccommodationps`),
    never a per-course override, even though per-course accommodation data exists elsewhere in the schema.
    The procedure also resolves "courses this instructor/alt-contact teaches" the same way `vInstructorList`/
    `vAlternateContactList` do (Business rule 15), and tolerates a course having no self-registration request
    row at all (`sr.isactive IS NULL OR sr.isactive=1`). `[CODE: dbo.sp_Instructor_GetStudentsCoursesLettersAllowed]`
14. **A previously-undocumented view, `courseemailcontact`, resolves the email-routing contact(s) for a course,
    gated by the `ReceiveEmails` permission bit on both sides.** It joins `lucourses` to the instructor's
    `LUCourseData` row requiring `luc.instructorpermissionlevel & 1 = 1`, and left-joins `lucoursealternatecontact`
    requiring `altc.altpermissionlevel & 1 = 1` — i.e. bit value 1 of `ePermissionForCourse` is confirmed to be
    `ReceiveEmails`, enforced at the SQL level for both roles (unlike `InstructorAllowed` above, this specific
    bit check for instructors is *not* disabled). No C# caller for this view was found in this pass; it may be
    consumed by M17's notification code via different SQL, or only by ad hoc/BI reporting. `[CODE: dbo.courseemailcontact]`
    / `[NEEDS-HUMAN]` (who calls it)
15. **A course's instructor and alternate contact each have both a single "primary" slot and a many-to-many
    junction table for additional ones — confirming the existing text's "Instructors/AlternateContacts lists"
    (plural) at the schema level.** `vInstructorList` unions `lucourses.instructorid` (the one primary slot,
    where `>0`) with the `lucourseinstructor` junction table; `vAlternateContactList` similarly unions
    `lucourses.alternatecontactid` with the `lucoursealtcontact` junction table (distinct from the
    `lucoursealternatecontact` master-identity table). `vInstructorPrimaryList` resolves one "effective"
    instructor per course: use `lucourses.instructorid` if set, otherwise fall back to the highest instructorid
    found for that course in `vInstructorList`. Live row counts show these two structurally-identical
    "additional contact" mechanisms are used completely differently in practice: the instructor junction
    table, `LuCourseInstructor` (PK: `lucourseid`+`instructorid`), has **35,466 rows** — multi-instructor
    courses are common and this path is heavily used — while its exact alt-contact counterpart,
    `LuCourseAltContact` (same composite-PK shape), has **0 rows**, and the entire master alternate-contact
    identity table `lucoursealternatecontact` has only **1 row ever** (created 2015-06-01, nothing since). So
    while a course can in principle have several instructors and several alternate contacts, in practice at
    most one course has ever had an alternate contact at all, and it was set up once in 2015. Cross-ref M11,
    which owns these tables/views; not re-documented in depth here.
    `[CODE: dbo.vInstructorList, dbo.vAlternateContactList, dbo.vInstructorPrimaryList, dbo.LuCourseInstructor, dbo.LuCourseAltContact, dbo.lucoursealternatecontact]`
16. **`UserInstructor`'s real column set is wider than previously documented, and reveals an unfinished
    token-based password-reset mechanism.** Live columns: `userinstructorid` (PK), `instructoremail`,
    `password`, **`token`**, **`tokenexpiry`**, **`datelastloggedin`**. `user_instructor_ChangePwd.cs` does read
    `Context.Items["token"]` on page load (into a local variable) and its markup has matching `p_token`/
    `lbl_token` placeholders — but the value is never used for anything, and `btn_submit_Click` only ever
    validates the *old password* against the stored SHA1 hash; `UserInstructor.token`/`tokenexpiry` are never
    read or compared anywhere in the decompiled application. This is functionally the same "planned, scaffolded,
    never finished" pattern already documented for `Common.UI.Web.Instructors.Controls` — a token/expiry-based
    reset flow was set up at the schema and UI-placeholder level but not actually wired to logic. No
    "forgot password" request page exists anywhere under the instructor folder to generate such a token in the
    first place. The whole table has **1 row live**, so this is moot in practice regardless.
    `[CODE: table dbo.UserInstructor, ClockWorkWeb/user/instructor/user_instructor_ChangePwd.cs]`

## Data model

This module owns no entity or DTO domain — see Purpose. The handful of types that exist *only* inside this
module's own view layer (not reused by any other module) are:

| Type | Fields (used here) | Meaning | Source |
|---|---|---|---|
| `StudentCourseLetterInfo` | `Student` (`BasicPersonDTO`), `CourseBase` (`LookupCourseBaseDTO`), `DateLetterIssued`, `DateLetterReturned`, `DateApproved` | One row of "this student's letter for this course, and whether/when the instructor has acknowledged it" — the shape returned by `sp_Instructor_GetStudentsCoursesLettersAllowed`. | `Common.UI.ClientManager.Web.Core.Impl.Local.LookupCourses.InstructorClientHelper` |
| `InstructorIdentityArgs` / `PrimaryAndSecondaryIdsRequiredArgs` | `InstructorId`, `AlternateContactId` (and generic `PrimaryId`/`SecondaryId` variants) | Plain event-args classes letting a reusable user control (course chooser, letter-confirmation control) ask its *hosting page* for the current identity, rather than resolving it itself — a dependency-inversion pattern used throughout this module's controls. | `ClockWorkWeb/ctrls/Instructor/InstructorIdentityArgs.cs` |
| `CourseContactInformation` (legacy helper) / `AlternateContactDTO` (current) | `Name`/`Email`/`Phone`/`Username`, `PermissionLevel` (`CourseContactPermissionLevel`), `InstructorId`, `AlternateContactId`, `Lucid` | The "alternate contact" record for a course — two parallel representations exist (an older ADO.NET-backed `ClockWorkWebAPI.ClockWorkAPIReplacement.CourseContactInformation` and the current `AlternateContactDTO` used by the WCF-backed course lookups); both model the same `lucoursealternatecontact` row. | `ClockWorkWebAPI/ClockWorkAPIReplacement/CourseContactInformation.cs`; cross-ref M11 |

Everything else referenced by this module's pages — `LookupCourseDTO`/`LookupInstructorDTO` (M11),
`ClassTestDTO`/`ExamFileDTO`/`StudentWritingTestDTO` (M08), `AccommodationLetterGenerateContextDTO`/
`BinaryFileDTO` (M17), `CourseRegistrationDTO` (M11/M04), `PersonBaseDTO`/`StudentCommonInfoDTO` (M01) — is
documented in those modules' files. `lucoursedata`/`lucoursealternatecontact`/`lucourseinstructor`/
`lucoursealtcontact` are all M11-owned lookup/junction tables this module reads/writes through M11's and its
own small helper's SQL. **`UserInstructor` is the one table this module genuinely owns outright** — no other
module references it.

### Data model ER diagram (Phase 4 — added; this module owns one real table)

```mermaid
erDiagram
    USERINSTRUCTOR {
        int userinstructorid PK
        string instructoremail
        string password "legacy SHA1 hash"
        string token "unused — see Business rule 16"
        datetime tokenexpiry "unused"
        datetime datelastloggedin
    }
    LOOKUP_COURSE ||--o| LOOKUP_INSTRUCTOR : "lucourses.instructorid, nullable (soft — M11)"
    LOOKUP_COURSE ||--o{ LOOKUP_INSTRUCTOR : "LuCourseInstructor junction (soft — M11, 35,466 rows live)"
    LOOKUP_COURSE ||--o| ALTERNATE_CONTACT : "lucourses.alternatecontactid, nullable (soft — M11)"
    LOOKUP_COURSE ||--o{ ALTERNATE_CONTACT : "LuCourseAltContact junction (soft — M11, 0 rows live)"
    ALTERNATE_CONTACT {
        int alternatecontactid PK
        string altname
        string altemail
        int altpermissionlevel "ePermissionForCourse bits"
    }
    LOOKUP_COURSE ||--o{ CLASS_TEST : "exams.lucourseid (M08, soft)"
    CLASS_TEST ||--o{ EXAM_FILE : "examfiles.examid (M08)"
    LOOKUP_COURSE ||--o{ TEST : "appointmentcourses.lucourseid (M08, soft)"
    TEST {
        int InstructorAcknowledgeValue "written by this module's upload wizard"
        datetime InstructorAcknowledgeDate "written by this module's upload wizard"
    }
```

`LOOKUP_COURSE`/`LOOKUP_INSTRUCTOR` are M11-owned (`LUCourses`/`LUCourseData`); `CLASS_TEST`/`EXAM_FILE`/`TEST`
are M08-owned (`Exams`/`ExamFiles`/`AppointmentCourses`) — included here only to show exactly which columns
this module's own code reads and writes on them (`QS_Update_ExamInfo`, the `examfiles.visible` staging flow,
`appointmentcourses.InstructorAcknowledgeValue/InstructorAcknowledgeDate`). `USERINSTRUCTOR` and
`ALTERNATE_CONTACT` have no enforced FK relationship to `LUCourses` at all — both links (`instructorid`/
`alternatecontactid` on `lucourses`, and the `lucourseinstructor`/`LuCourseAltContact` junction tables) are
plain int columns with no FK constraint in the live schema (checked against the complete live FK list).

### Entity <-> table mapping

| Conceptual entity | Real table(s) | PK | Notes |
|---|---|---|---|
| Instructor login/password | `UserInstructor` | `userinstructorid` | **The only table this module owns.** `password` = legacy SHA1 hash; `token`/`tokenexpiry` exist but are dead (Business rule 16); `datelastloggedin` exists but no usage signal was captured for it in this pass. **1 row live.** |
| Alternate contact (identity) | `lucoursealternatecontact` | `alternatecontactid` | M11-owned. **1 row live**, created 2015-06-01 — never touched since (Business rule 15). |
| Alternate contact (per-course, additional) | `LuCourseAltContact` (junction) | composite (`lucourseid`, `alternatecontactid`) | M11-owned. **0 rows live** — the junction path for "more than one alt contact per course" has never been used. |
| Instructor (per-course, additional) | `LuCourseInstructor` (junction) | composite (`lucourseid`, `instructorid`) | M11-owned; structurally parallel to `LuCourseAltContact`, but **heavily used**: **35,466 rows live**, vs. 0 for its alt-contact counterpart. Not deep-dived further — cross-ref M11. |
| Course's primary instructor/alt contact | `LUCourses.instructorid` / `LUCourses.alternatecontactid` | — | M11-owned columns; plain ints, no FK constraints. |
| Class test / exam file this module edits | `Exams`, `ExamFiles`, `AppointmentCourses` | `examid`, `examfileid`, `AppointmentCourseID` | M08-owned — see M08's module file for the full model. This module only writes specific columns (`dateoftest`/`testduration`/`instructoracknowledged` on `Exams`; `visible` on `ExamFiles`; `InstructorAcknowledgeValue`/`InstructorAcknowledgeDate` on `AppointmentCourses`). |

## Statuses and state machines

- **`CourseContactPermissionLevel`** (legacy, `ClockWorkWebAPI.ClockWorkAPIReplacement`): `None`,
  `Receive_emails`, `Update_test_info_online`, `Update_test_info_online_and_receive_emails`,
  `View_accommodation_letters_online`, `View_accommodation_letters_online_and_receive_emails`,
  `View_accommodation_letters_online_and_update_test_info_online`,
  `View_accommodation_letters_online_and_update_test_info_online_and_receive_emails`. `[CODE]`
- **`ePermissionForCourse`** (current, `[Flags]`): `NoPermission`(-1), `PassiveAcceptAll`(0),
  `ReceiveEmails`(1), `AccessTestInfoOnline`(2), `AccessAccommodationLettersOnline`(4), plus the four
  combined values (3/5/6/7). This is the same permission concept as the legacy enum above, re-expressed as
  independently combinable bit flags instead of one sequential value per combination. `[CODE]`
- **`eCantEditTestExamInfoReason`**: `Unknown`, `UserCancelled`, `CutoffTimeForEditingTestHasPassed`,
  `InstructorOrAltContactNotAllowed`, `CantAddTestCourseHasEnded` — the reason code passed back to
  `UploadedExams.aspx?reason=` when a test-edit attempt is redirected away; not a persisted status, just a
  one-shot UI explanation code. `[CODE]`
- **`eInstructorAcknowledgedCode`** (Y/N/Unknown ASCII-coded acknowledgement flag) is documented fully under
  M08 (CW-M08-013 business rule); this module's `ExamUpload.aspx` is simply the UI that writes it.
- No lifecycle state machine is owned by this module — the class-test/exam-file lifecycle it participates in
  (new → delivered-online → booked/proctored) belongs entirely to M08.

## Workflows

**Instructor uploads an exam/test file and it becomes available for proctoring:**

```mermaid
sequenceDiagram
    actor I as Instructor / Alt contact
    participant UP as ExamUpload.aspx (wizard)
    participant DF as DynamicScreenLayout (M16)
    participant EF as examfiles table (temp row)
    participant CT as ClassTestDefinitionClientManager (M08)
    participant DB as SQL Server (exams / appointmentcourses)
    participant Mail as EmailClientManager (M17 TPMailMan)
    participant Staff as Accessibility-office staff (M08)

    I->>UP: choose/confirm course, date, start/end time
    UP->>CT: LoadClassTestDefinitionByIdAndConfirmInstructorOrAltContact
    CT-->>UP: ClassTestDTO (or redirect: not allowed / cutoff passed / course ended)
    UP->>DF: render + capture per-institution dynamic fields
    I->>UP: select file to upload
    UP->>EF: UploadTempExamFile (visible=0, staged immediately)
    opt INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests
        I->>UP: Yes/No acknowledgement (once, or per student)
    end
    I->>UP: Submit
    UP->>DB: UPDATE exams SET dateoftest/testduration/instructoracknowledged (QS_Update_ExamInfo)
    UP->>EF: flip temp row visible=1, attach to examid
    UP->>DB: MarkTestDeliveredOnline(examid)
    UP->>DF: SaveDynamicData (ScreenType_InstructorPerExam)
    UP->>Mail: send INSTRUCTOR_Tests_EmailOnTestUpdate/EmailOnExamUpdate (+ ChangedDateTimeOfTest if changed)
    UP-->>I: redirect to ExamUploadComplete.aspx
    Note over Staff,DB: Staff later see the delivered/visible exam file via M08's staff exam-management screens and assign a sitting/proctor.
```

**Instructor is prompted about a student's accommodation letter and acknowledges it:**

```mermaid
flowchart TD
    A[Instructor opens courses.aspx] --> B[istudent.aspx: pick course]
    B --> C[iletter.aspx: pick student's letter]
    C --> D{Course ended + grace period passed?}
    D -- yes --> E[Show 'course has ended' message; no view buttons]
    D -- no --> F[View PDF or HTML letter<br/>AutoMailMergeAccommodationLetter - M17]
    F --> G{Already acknowledged<br/>DateLetterReturned set?}
    G -- yes --> H[Show confirmation date, no checkbox]
    G -- no --> I[Show 'I agree' checkbox + message]
    I --> J[Instructor checks box, submits]
    J --> K[SetDateLetterReturnedByStudentAndCourse - M11/M04]
    K --> L[Email student: INSTRUCTOR_AccommodationLetter_EmailToStudentOnInstructorAcknowledgeReceived]
    L --> H
```

## Notifications and documents

All email *sending* goes through M17's `IEmailClientManager`/mail-merge engine; this module only decides
*when* to call it and *which* setting-keyed template to use:

- **Login problem report** → `INSTRUCTOR_LoginProblems_Email` (to office staff), triggered by the
  "login problems" button on the instructor login form. `[CODE]`
- **Accommodation-letter acknowledgement confirmation** → `INSTRUCTOR_AccommodationLetter_EmailToStudentOnInstructorAcknowledgeReceived`
  (to the student), triggered when the instructor checks "I agree" on a letter. `[CODE]`
- **Test/exam info update** → `INSTRUCTOR_Tests_EmailOnTestUpdate` or `INSTRUCTOR_Tests_EmailOnExamUpdate`
  (falls back to the test template if no active exam-specific template is configured), triggered on every
  successful upload-wizard submit. `[CODE]`
- **Test/exam date or duration changed** → `INSTRUCTOR_Email_ChangedDateTimeOfTest`, triggered only when the
  submitted date/time/duration differs from what was loaded, in addition to the update email above. `[CODE]`
- **Accommodation letter document itself** (PDF/HTML) is generated by M17's
  `AutoMailMergeAccommodationLetter`, templated via `INSTRUCTOR_AccommodationLetterTemplateId`/
  `INSTRUCTOR_AccommodationLetterHTMLTemplateId` — cross-ref M17 for the merge engine, M04/M16 for the
  accommodation data merged into it.

## Permissions and settings

**Access control.** No dedicated instructor role/permission exists in M02's permission model — access is
entirely identity-based (does the session's `ClockWorkIdentity` have an `InstructorId` or
`AlternateContactId` greater than zero?) plus the per-course `ePermissionForCourse` flags on the alternate
contact (instructors themselves appear to have no equivalent per-course restriction — if you're the course's
assigned instructor, every capability is available subject only to the global settings below). `[CODE]`

**Module/feature toggles:**
`MODULES_ENABLED_Instructor`, `MODULES_MessageInstructor`, `INSTRUCTOR_LettersEnabled`, `INSTRUCTOR_TestsEnabled`,
`INSTRUCTOR_DontAllowInstructorToUploadTestsExams`, `INSTRUCTOR_HideAddTestOption`,
`INSTRUCTOR_DisableExamRequestInterfaceForInstructors`, `EXAMBOOKING_FinalExamRequest_Enabled` (cross-ref M08).

**Login/access:** `INSTRUCTOR_ForceLoginOnInstructionsDefaultPage`, `INSTRUCTOR_RestrictLoginTo`,
`INSTRUCTOR_InstructorLoginDebugMode`, `INSTRUCTOR_Login_Title`, `INSTRUCTOR_Login_Intro`,
`INSTRUCTOR_Login_Username_Label`, `INSTRUCTOR_Login_LoginFailedMessage`, `INSTRUCTOR_LoginProblems_Enabled`,
`INSTRUCTOR_LoginProblems_Email`, `INSTRUCTOR_LoginProblems_Message`, `INSTRUCTOR_ErrorMessage_Pilot`,
`INSTRUCTOR_ErrorMessage_NotRegistered`, `INSTRUCTOR_WelcomeMessage`, `INSTRUCTOR_contactInfo`.

**Letters:** `INSTRUCTOR_AccommodationLetterTemplateId`, `INSTRUCTOR_AccommodationLetterHTMLTemplateId`,
`INSTRUCTOR_AccommodationLetterCourseEndDateAuthorizationExtensionInDays`,
`INSTRUCTOR_RedirectEmailLinksForIndividualLettersToLettersPage`,
`INSTRUCTOR_InstructorAccommodationLetterConfirmationMessage`, `INSTRUCTOR_InstructorAccommodationLetterIAgreeText`,
`INSTRUCTOR_AccommodationLetter_EmailToStudentOnInstructorAcknowledgeReceived`,
`INSTRUCTOR_ShowStudentAccommodationLettersForStudentsWhereTheLetterWasGenerated`,
`INSTRUCTOR_ShowStudentAccommodationLettersForAnyStudentWithActiveAccommodationExpiryDate(AndSelfRegApproved)`,
`INSTRUCTOR_DontShowStudentAccommodationCid`, `INSTRUCTOR_ReverseDontShowStudentAccommodationCid` (cross-ref
M04, which also references the latter two), plus cross-referenced `TESTBOOKING_AccommodationsExpiryDateCid`/
`TESTBOOKING_AccommodationsTreatEmptyExpiryDateAsExpired` (M08).

**Tests/exams:** `INSTRUCTOR_uploadscreennum`, `INSTRUCTOR_OverrideExamInfoFormNum`,
`INSTRUCTOR_uploadScreenExemptControlIds`, `INSTRUCTOR_allowedfiletypes`, `INSTRUCTOR_InvalidFileFormatUploadMessage`,
`INSTRUCTOR_CutoffForUpdatingTests`, `INSTRUCTOR_CutoffForUpdatingTestDateTime`, `INSTRUCTOR_CutoffNewClasTestCreateDate`,
`INSTRUCTOR_TestExamCourseEndDateAuthorizationExtensionInDays`, `INSTRUCTOR_TestConfirmationDateTimeMessage`,
`INSTRUCTOR_SubmitTestPageIntro`, `INSTRUCTOR_SubmitFileInstructions`, `INSTRUCTOR_ConfirmExamDetaislIntroMessage`
(sic — typo in the source setting name), `INSTRUCTOR_Tests_InstructionsForStudentsList`,
`INSTRUCTOR_Tests_TestSubmitPageFinalNote`, `INSTRUCTOR_Tests_FinalExamSubmitPageFinalNote`,
`INSTRUCTOR_InstructorThankyouForSubmittingExamInfoMessage`, `INSTRUCTOR_DontAskIfTestOrExam`,
`INSTRUCTOR_CourseListInstructionsText`, `INSTRUCTOR_ExamListInstructionsText`, `INSTRUCTOR_ExamRequestRules`
(XML-configured date/time grid). Acknowledgement-of-receipt settings
(`INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests(_AcknowledgeMessage/_QuestionsMessage)`,
`INSTRUCTOR_InstructorConfirm_ConfirmEachStudent`, `INSTRUCTOR_InstructorConfirm_ShowStudentList`) are
shared with/already documented under M08.

**Notifications:** `INSTRUCTOR_Tests_EmailOnTestUpdate`, `INSTRUCTOR_Tests_EmailOnExamUpdate`,
`INSTRUCTOR_Email_ChangedDateTimeOfTest` (also M08).

All ~56 `INSTRUCTOR_*` setting keys found in this pass are listed above or in M08's module file; none were
found that this module alone defines without also being read by M08's exam-booking code, confirming the
settings namespace is shared rather than cleanly partitioned per module.

## Integrations and jobs

None found specific to this module. It calls M17's mail-merge/email engine and M16's `DynamicScreenLayout`
engine synchronously, in-request; no background job, scheduled task, or external-system integration was
found anywhere under its three source folders.

## DB objects referenced

(Also to be merged into `db-objects-referenced.md` centrally.)

| Object | Type | Read/Write | Caller |
|---|---|---|---|
| `sp_Instructor_GetStudentsCoursesLettersAllowed` | Stored procedure | Read | `InstructorClientHelper` (all 4 overloads) |
| `sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved` | Stored procedure | Read | `LookupInstructorDAO` (M11 — noted here because of the name, not re-documented) |
| `userinstructor` (`password` column) | Table | Read/Write | `user_instructor_ChangePwd.cs` (live UI); also read by the disabled legacy `ClockWorkWebAPI.AuthenticationAuthorization.Utility` auth branch |
| `lucoursedata` | Table (M11-owned) | Read | `ClockWorkController.Instructor`, `QS_Select_CourseInfo` |
| `lucoursealternatecontact` | Table (M11-owned) | Read/Write | `ClockWorkController.Instructor.LoadAlternateContact`, `CourseContactInformation.LookupAlternateContactId` (inline INSERT) |
| `exams` | Table (M08-owned) | Write | `QS_Update_ExamInfo` ("UPDATE exams SET lucourseid=,dateoftest=,testduration=,instructoracknowledged= WHERE examid=") |
| `examfiles` | Table (M08-owned) | Read/Write | `user_instructor_ExamUpload.cs` (inline SELECT/UPDATE/DELETE for the `visible=0` staging pattern — Business rule 11) |
| `appointmentcourses` (`InstructorAcknowledgeValue`/`InstructorAcknowledgeDate`) | Table (M08-owned) | Write | `user_instructor_ExamUpload.Submit` (per-student acknowledgement inline UPDATE) |

Inline SQL text constants referenced (in `ClockWorkWebAPI.QueryStorage`/`ClockWorkAPI.QueryStorage`, not
stored procedures): `QS_Select_CourseInfo`, `QS_Select_InstructorByEmail2`, `QS_Select_InstructorByUsername`,
`QS_UPDATE_UpdateInstructorPassword`, `QS_Update_ExamInfo`.

### Additional objects confirmed from the live database (Phase 4)

| Object | Type | Role | Notes |
|---|---|---|---|
| `dbo.InstructorAllowed` | Scalar function | Permission gate | Confirms + explains Business rule 12 — the `@permissionlevel` bit-check is commented out in the live body; only course assignment is checked. Live caller: `LookupInstructorDAO`/`QueryStorageLookupCourses` (M11). `[CODE]` |
| `dbo.AltContactAllowed` | Scalar function | Permission gate | Live body still enforces `(altpermissionlevel & @permissionlevel) > 0`. Live callers: `LookupInstructorDAO`/`QueryStorageLookupCourses` (M11) **and** M08's `ExamFileManager` directly. `[CODE]` |
| `dbo.courseemailcontact` | View | Read | Resolves per-course email contact(s) gated by the `ReceiveEmails` bit (value 1) on both instructor and alt-contact sides (Business rule 14). No C# caller found. `[CODE]` / `[NEEDS-HUMAN]` |
| `dbo.instructordata` | View | Read | Generic DynamicForms per-type view (M16) for type "InstructorPM"; backs this module's per-exam dynamic-form fields (CW-M12-017). Confirmed live and heavily used — see M08's module file for the row-count evidence. Not re-documented here; cross-ref M16/M08. |
| `dbo.vInstructorList` / `dbo.vAlternateContactList` / `dbo.vInstructorPrimaryList` | Views | Read | M11-owned; confirm the "one primary + many via junction table" shape for both instructors and alt contacts (Business rule 15). Not re-documented in depth — cross-ref M11. |
| `dbo.LuCourseInstructor` / `dbo.LuCourseAltContact` | Tables (junctions, M11-owned) | Read | Back `vInstructorList`/`vAlternateContactList`'s UNION. Row counts: 35,466 vs. 0 (Business rule 15). |
| `dbo.UserInstructor` | Table | Read/Write | Full live column list: `userinstructorid` (PK), `instructoremail`, `password`, `token`, `tokenexpiry`, `datelastloggedin` — the last three not previously documented (Business rule 16). **1 row live.** |
| `dbo.sp_Instructor_LoadExamsWithStudentsOnUpcomingDate` | Stored procedure | Read | No caller anywhere in the decompile; touches this module via `instructordata` (instructor per-exam submission flag). Documented in depth in M08's module file (Business rule 30) since `exams`/`examfiles` are its core subject; cross-ref only here. `[CODE]` / `[NEEDS-HUMAN]` |

## UI entry points

All pages are ASP.NET WebForms under `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/instructor/`, using the
`user_instructor_InstructorMaster(_noMenu)` master page and a 3-item top menu (`Courses`, `Accommodation
letters`, `Help` — per `eClockWorkWebPage.Instructor_*`, confirmed from the enum attributes, not guessed).
Layout = `[NEEDS-HUMAN]` throughout (no `.aspx` markup in the decompile — code-behind only).

| Page/control | Role | Purpose |
|---|---|---|
| `DefaultAuth.aspx` / `default.aspx` (code-behind `user_instructor_Default`) | Instructor, Alt contact | Landing/help page; welcome message; redirects stray students home. |
| `Login.aspx` (`user_instructor_Login`) | Instructor | Instructor-skinned login form (shared `ClockWorkLoginControl`). |
| `ChangePwd.aspx` (`user_instructor_ChangePwd`) | Instructor | Legacy self-service password change against `userinstructor.password` (see Open questions). |
| `courses.aspx` (`user_instructor_courses`) | Instructor, Alt contact | List of own courses for the selected term; links to letters/tests per course. |
| `icourse.aspx` (`user_instructor_icourse`) | Instructor | Older single-radio-button course picker feeding into `iletter.aspx` (parallel/earlier path to `istudent.aspx`). |
| `istudent.aspx` (`user_instructor_istudent`) | Instructor, Alt contact | Students in one course with a viewable accommodation letter. |
| `iletter.aspx` (`user_instructor_iletter`) | Instructor, Alt contact | View/download one student's accommodation letter (PDF); hosts the "confirm viewed" control. |
| `ilettercontent.aspx` (`user_instructor_ilettercontent`) | Instructor, Alt contact | Same letter, rendered inline as HTML instead of a PDF download. |
| `letters.aspx` (`user_instructor_letters`) | Instructor, Alt contact | All letters across all own courses for a term, in one grid. |
| `ExamUpload.aspx` (`user_instructor_ExamUpload`) | Instructor, Alt contact | Wizard: create/edit a class test's date/time/info and upload its file; hosts `CtrlInstructorCourseChooser`, `CtrlInstructorTestExamDynamicFormData`, `CtrlInstructorExamUpload`. |
| `FinalExamUploadChooseCourse.aspx` (`FinalExamUploadChooseCourse`) | Instructor, Alt contact | Course picker entry point into the final-exam "request mode" flow. |
| `FinalExamUpload.aspx` (`user_instructor_FinalExamUpload`) | Instructor, Alt contact | Final-exam request-mode wizard: ranked date/time grid, student list, confirmation, file upload. Hosts `CtrlInstructorFinalExamDateTimeGrid`, `CtrlInstructorExamStudentList`, `CtrlInstructorExamConfirmExamDetails`. |
| `UploadedExams.aspx` (`user_instructor_UploadedExams`) | Instructor, Alt contact | List of class tests for a course with upload/edit status; add-new-test entry point; per-row previously-uploaded-files grid. |
| `ExamUploadComplete.aspx` / `ExamUploadComplete2.aspx` (`user_instructor_ExamUploadComplete(2)`) | Instructor, Alt contact | Post-submit thank-you page with links back to courses/tests, or to upload again. |
| `Message.aspx` (`user_instructor_Message`) | Instructor | Generic error/not-allowed message page. |
| `ThankYou.aspx` (`user_instructor_ThankYou`) | Instructor | Generic thank-you page (content not traced beyond its existence — short file). |
| `InstructorMaster.master` / `InstructorMaster_noMenu.master` | — | Shared chrome: menu, module-license check, pilot-restriction check, banner message. |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | — | Reusable course dropdown, permission-level-filtered, used by `ExamUpload.aspx`. |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorConfirmViewedLetter` | — | Reusable "I agree" letter-acknowledgement control, used by `iletter.aspx`/`ilettercontent.aspx`. |
| `ctrls/Instructor/CtrlInstructorExamUpload` | — | Reusable file-upload-and-previous-uploads-grid control, used by `ExamUpload.aspx`. |
| `ctrls/Instructor/CtrlInstructorTestExamDynamicFormData` | — | Reusable dynamic-forms field renderer for per-exam custom data. |
| `ctrls/Instructor/FinalExamUploadRequestsMode/*` (3 controls) | — | Reusable pieces of the final-exam request-mode wizard (date grid, student list, confirmation summary). |
| **`Common.UI.Web.Instructors.Controls.*`** (11 classes) | — | **Dead scaffold — not used by any page above.** See Purpose. |

## The "instructor queue" — resolved

The plan's question #3 asked what `Common.UI.Web.Instructors.Controls.CtrlInstructorQueue` is for. The
answer is definitive: **nothing** — it is one of the 11 unbuilt scaffold classes (see Purpose), with no
logic beyond rendering a `Text` property. There is no instructor worklist/queue feature anywhere in the
actually-built `ClockWorkWeb/user/instructor` pages either; the closest equivalent live features are
`UploadedExams.aspx` (a per-course list of class tests needing upload/edit) and `istudent.aspx`/`letters.aspx`
(per-course or cross-course lists of letters needing acknowledgement) — both scoped to one instructor's own
courses, not a shared staff-facing queue. `[CODE]`

## Open questions [NEEDS-HUMAN]

1. Is the legacy `userinstructor.password` column (changeable via `ChangePwd.aspx`) read by *any* currently
   active authentication path, or is it genuinely dead now that `IsInLegacyMode`/`TryToAuthenticateUserLegacy`
   is disabled? If dead, `ChangePwd.aspx` should be flagged for removal in a rebuild rather than reproduced.
   **Live-database follow-up (Phase 4):** `UserInstructor` also has `token`/`tokenexpiry` columns and
   `ChangePwd.aspx`'s code-behind has a vestigial, unused `Context.Items["token"]` read — evidence of a
   second, token-based reset mechanism that was scaffolded but never wired up (Business rule 16). The whole
   table has **1 row live**, and that row's `datelastloggedin` value would directly answer whether this page
   is used at all — worth a direct look by staff/DBA rather than further code tracing.
2. Where/how does staff actually set an alternate contact's `ePermissionForCourse` flags
   (`ReceiveEmails`/`AccessTestInfoOnline`/`AccessAccommodationLettersOnline`) per course? No UI caller for
   writing these flags was found inside this module — presumably a staff-side course/instructor-management
   screen outside M12's scope; confirm which module (likely M11) actually owns that screen.
   **Live-database follow-up (Phase 4):** the *read* side is now fully confirmed instead — `dbo.AltContactAllowed`
   enforces these bits at the SQL level (live), while the instructor equivalent, `dbo.InstructorAllowed`, has
   its bit-check commented out and only checks course assignment (Business rule 12). Given
   `lucoursealternatecontact` has only 1 row ever created, the question of "where staff set these flags" may
   be moot in practice for alt contacts specifically — but the same question for instructors is now sharper:
   **confirm with staff whether disabling the instructor-side permission-bit check was a deliberate product
   decision** (e.g. "any assigned instructor gets full access, no finer-grained tiers") **or an unnoticed
   regression** — the commented-out line, rather than a missing one, suggests a deliberate change at some
   point, but the reasoning behind it isn't recoverable from the code alone.
3. Who actually consumes the three ranked candidate date/times an instructor submits in "final-exam request
   mode" (`ExamRequestInstructorChoices`)? No staff-side UI reading/acting on this text was found in this
   pass — confirm it isn't another "built but unreachable" feature in the pattern already flagged for other
   modules in `PROGRESS.md`.
4. Confirm with staff whether the instructor portal is actually used today at UVic, or whether instructors
   interact with accommodations/exam logistics by email/paper instead — several settings
   (`INSTRUCTOR_DontAllowInstructorToUploadTestsExams`, `INSTRUCTOR_HideAddTestOption`) suggest an institution
   can turn large parts of this off, and `INSTRUCTOR_RestrictLoginTo` suggests it may still be in a
   pilot/rollout phase for at least some instructors.
   **Live-database follow-up (Phase 4) — mixed signal, doesn't fully resolve this:** the alternate-contact
   half of the portal is confirmed almost entirely unused (`lucoursealternatecontact`=1 row ever,
   `LuCourseAltContact`=0 rows, `UserInstructor`=1 row), but the instructor-submitted per-exam dynamic form
   data this module writes (`instructordata`/InstructorPM) is heavily populated (130,721 + 53,128 rows across
   its sub-tables — see M08's module file) and `LuCourseInstructor` (multi-instructor-per-course) has 35,466
   rows. So: the *core* instructor upload/acknowledgement workflow this module drives looks genuinely live and
   well-used; it is specifically the *alternate-contact delegate* feature (and the legacy password page) that
   look dormant, not the module as a whole.
5. `icourse.aspx`/`iletter.aspx`'s older radio-button course-picker path (CW-M12 UI entry point `icourse.aspx`)
   looks like an earlier version of the `istudent.aspx` flow — confirm whether it's still linked to from
   anywhere live or is dead/orphaned markup with surviving code-behind.
6. Screen layout for every page above is unknown (`.aspx` markup not in the decompile) — add all pages in
   the table above to the Phase 5 walkthrough checklist.
7. **[New, Phase 4]** Confirm with staff whether `dbo.courseemailcontact` (which resolves per-course email
   routing gated by the `ReceiveEmails` permission bit) is actually consumed by anything — no C# caller was
   found for it in this pass, so either something outside the traced application reads it directly, or M17's
   notification code resolves the same information a different way and this view is itself unused. See
   Business rule 14.

## Pain points and improvement ideas

- **An entire planned control-library project (`Common.UI.Web.Instructors.Controls`, 11 classes) was
  apparently scaffolded and then completely abandoned** in favour of rebuilding the same screens directly as
  WebForms pages elsewhere — pure dead weight in the codebase (observation, confirmed by reading all 11
  files; see Purpose).
- **A self-service "change password" screen writes to a column that the currently-active authentication
  path appears not to read**, because the only code that would read `userinstructor.password` lives in a
  `TryToAuthenticateUserLegacy` branch that is hard-disabled with a logged error. If true, instructors who
  use this page believe they changed something that changed nothing — a user-facing correctness bug, not
  just a cleanliness issue (observation; see Open question 1).
- **Two independent, slightly different representations of "alternate contact permission level" coexist**
  (`CourseContactPermissionLevel`, a sequential 8-value enum, vs. `ePermissionForCourse`, a `[Flags]` enum
  over the same three underlying bits) — functionally equivalent but maintained as two separate types in two
  different namespaces/projects, one of them in the "ClockWorkAPIReplacement" rewrite tree (observation).
- **The "has the date/time changed" check that decides whether to send a second notification email is done
   entirely in the ASP.NET page via hidden fields populated at page load**, not by comparing against the
  database at submit time — a page that's reloaded, resubmitted, or tampered with client-side could
  suppress or spuriously trigger the "test rescheduled" email (observation).
- **File-size limits for exam uploads are an incidental side effect of the whole web application's global
  `httpRuntime.maxRequestLength`**, not a dedicated, documented instructor-upload setting — an administrator
  changing that global ASP.NET setting for an unrelated reason silently changes how large an exam file an
  instructor can submit (observation).
- **The final-exam "request mode" ranked-date-times feature has no confirmed staff-side consumer** found in
  this pass (see Open question 3) — consistent with the "built but unreachable on one side" pattern already
  flagged for several other modules in `PROGRESS.md`.
- **[Phase 4] The per-course permission-bit check for instructors is not merely undocumented — it has been
  actively disabled in the live database, while the structurally identical check for alternate contacts is
  still enforced.** `dbo.InstructorAllowed`'s live body has its `(instructorpermissionlevel & @permissionlevel)>0`
  line commented out and replaced with a bare course-assignment check; the sibling `dbo.AltContactAllowed`
  still enforces the equivalent bit-check live. Whether this asymmetry is deliberate ("instructors always get
  full access, only delegates get finer-grained tiers") or an unnoticed regression is not recoverable from the
  code alone — see Business rule 12 and Open question 2. A rebuild should resolve this explicitly rather than
  silently inheriting whichever behaviour the commented-out line happens to produce today.
- **[Phase 4] A second "planned, scaffolded, never finished" feature was found, in the same spirit as the
  11 dead `Common.UI.Web.Instructors.Controls` classes.** `UserInstructor.token`/`tokenexpiry` and
  `ChangePwd.aspx`'s `p_token`/`lbl_token` placeholders look like the start of a token-based password-reset
  flow, but the code never validates against those columns, there is no page anywhere that generates such a
  token, and the table has only 1 row live regardless (Business rule 16). This is the third instance of this
  exact pattern now confirmed across M08/M12 (the other two: the unbuilt control library, and the stalled
  `LoadTestsExams2` migration documented in M08) — worth calling out as a recurring project-management
  signature (features started, partially scaffolded, then abandoned) rather than three unrelated findings.
- **[Phase 4] The alternate-contact delegate feature and the plain multi-instructor feature are structurally
  identical (one primary slot + one junction table each) but have wildly different real-world adoption**:
  `LuCourseInstructor` has 35,466 rows; `LuCourseAltContact` has 0, and the master `lucoursealternatecontact`
  identity table has exactly 1 row, created in 2015 and never touched again. If a rebuild is looking for
  features to simplify or cut, the alternate-contact delegate concept (CW-M12's "Alt contact" actor throughout
  this module) is the strongest single candidate in this module: fully built, end-to-end, and essentially
  never used.
