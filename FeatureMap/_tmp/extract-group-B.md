# Group B extract — M09–M16

Source modules: M09 (reminders/notifications), M10 (calendar sync), M11 (courses/terms/registrations), M12
(instructor portal), M13 (service providers), M14 (alt-format/inventory), M15 (veterans), M16
(forms/surveys/workflows). This file is a mechanical extraction/cross-reference of those eight module files for
downstream synthesis; evidence tags (`[CODE]`/`[INFERRED]`/`[NEEDS-HUMAN]`) are carried forward from the source
files unchanged.

## Screen inventory rows

| Screen/Page/Control | Module | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|---|
| `Common.Core/Startup/ClockWorkClientStartupManager.cs` (desktop-client login handshake) | M09 | Staff | CW-M09-010 | Reads alert-trigger state at desktop-client login to set two DTO flags on the startup response | Layout `[NEEDS-HUMAN]`; desktop client .exe host project not in decompile |
| `Common.Core/Cards/CardManager.cs` Notifications dashboard-card loader | M09 | Staff (all) | CW-M09-020 | Would load an in-app "Notifications" dashboard card; loader class `CardLoaderNotifications` does not exist | Layout `[NEEDS-HUMAN]`; no UI caller found; card load silently fails every page load |
| Student-record alerts panel (implied desktop-client screen) | M09 | Staff | CW-M09-003, CW-M09-004, CW-M09-005, CW-M09-006, CW-M09-007, CW-M09-008, CW-M09-009 | Would show alert-trigger evaluation results when opening a student record | Layout `[NEEDS-HUMAN]`; no UI caller found anywhere; desktop client not in decompile |
| Appointment-reminder pop-up/toast (implied desktop-client screen) | M09 | Staff | CW-M09-017, CW-M09-027 | Would surface due appointment reminders pushed over the messaging channel | Layout `[NEEDS-HUMAN]`; no UI caller found anywhere; popup/dialog class not found |
| Staff IM/chat window with contacts list and file-drop (implied desktop-client screen) | M09 | Staff | CW-M09-021, CW-M09-022, CW-M09-023, CW-M09-024, CW-M09-025, CW-M09-026 | Would let staff send/receive instant messages and file attachments | Layout `[NEEDS-HUMAN]`; no UI caller found anywhere; desktop client not in decompile |
| Personal task list with tree view (implied desktop-client screen) | M09 | Staff | CW-M09-030 to CW-M09-040 | Would let staff manage personal/shared to-do tasks with reminders, notes, and folders | Layout `[NEEDS-HUMAN]`; no UI caller found anywhere; desktop client not in decompile |
| `ClockWorkWeb/admin/settings/admin_settings_Default.cs` (+`admin_settings_AppSettingsMaster.cs`), generic settings editor filtered to `CLOCKWORKAPPOINTMENTSYNC` group | M10 | Admin | CW-M10-018, CW-M10-024 | Configure calendar-sync credentials, sync roster, schedule, and skip-filters via the generic settings editor | Layout `[NEEDS-HUMAN]`; no dedicated calendar-sync screen found anywhere (web, WinForms, `ClockWorkController`, `ClockWorkWebAPI`); sync engine itself has zero exposure surface of any kind |
| `ClockWorkWeb/ctrls/Courses/ctrls_Courses_CtrlCurrentCourseChooser` | M11 | Student-context widget | CW-M11-034 | Dropdown of a student's registered courses for the current session, drives other screens | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | M11 | Staff/Instructor widget | CW-M11-021, CW-M11-022 | Course picker scoped by minimum `ePermissionForCourse`, manual "add course" fallback | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/SelfRegC/user_SelfRegC_courses` (Page) | M11 | Student | CW-M11-044 | Self-registration landing page: term chooser + course-request grid | Layout `[NEEDS-HUMAN]` |
| `Common.UI.Web.AccommodationsRequest/Controls/CtrlAccommodationRequestCoursesList` | M11 | Student | CW-M11-038, CW-M11-044 | Grid of student's courses with per-course "can request now" gating and request/letter-request events | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/instructor/user_instructor_courses` (Page) | M11 | Instructor (M12) | CW-M11-021 | Instructor's own course grid (RadGrid), term chooser, per-row commands | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/instructor/user_instructor_icourse` | M11 | Instructor (M12) | — | Single-course instructor detail page | Layout `[NEEDS-HUMAN]`; page itself not opened in this pass |
| `Common.UI.Web.Instructors/CtrlCourseChooser`, `CtrlInstructorCourseList`, `CtrlStudentsInCourse` | M11 | Instructor (M12) | — | Unimplemented `WebControl` stubs (render only a `Text` property); superseded by `ClockWorkWeb/ctrls/Instructor` controls | Dead scaffold, no layout to confirm |
| `ClockWorkWeb/user/NotetakingStudents/user_NotetakingStudents_courses`, `user/NotetakingNotetakers/user_NotetakingNotetakers_AddCourse` | M11 | Student/Notetaker (M13) | — | Course pickers reused by the notetaking workflow | Layout `[NEEDS-HUMAN]`; not deep-dived here, M13 scope |
| `ClockWorkWeb/user/TutoringStudents/CourseReg` | M11 | Student (M13) | — | Course picker reused by tutoring | Layout `[NEEDS-HUMAN]`; not deep-dived here, M13 scope |
| `ClockWorkWeb/user/test/CourseRegistrationWrapper` | M11 | Staff/Student (M08) | — | Display wrapper around a course registration for test-booking screens | Layout `[NEEDS-HUMAN]`; not deep-dived here, M08 scope |
| `DefaultAuth.aspx`/`default.aspx` (`user_instructor_Default`/`DefaultAuth`) | M12 | Instructor, Alt contact | CW-M12-025 | Landing/help page; welcome message; redirects stray students home | Layout `[NEEDS-HUMAN]`; no `.aspx` markup in decompile |
| `Login.aspx` (`user_instructor_Login`) | M12 | Instructor | CW-M12-001 | Instructor-skinned login form (shared `ClockWorkLoginControl`) | Layout `[NEEDS-HUMAN]` |
| `ChangePwd.aspx` (`user_instructor_ChangePwd`) | M12 | Instructor | CW-M12-006 | Legacy self-service password change against `userinstructor.password` | Layout `[NEEDS-HUMAN]` |
| `courses.aspx` (`user_instructor_courses`) | M12 | Instructor, Alt contact | CW-M12-007 | List of own courses for the selected term; links to letters/tests per course | Layout `[NEEDS-HUMAN]` |
| `icourse.aspx` (`user_instructor_icourse`) | M12 | Instructor | — | Older single-radio-button course picker, earlier path to `iletter.aspx` | Layout `[NEEDS-HUMAN]`; may be dead/orphaned markup |
| `istudent.aspx` (`user_instructor_istudent`) | M12 | Instructor, Alt contact | CW-M12-008 | Students in one course with a viewable accommodation letter | Layout `[NEEDS-HUMAN]` |
| `iletter.aspx` (`user_instructor_iletter`) | M12 | Instructor, Alt contact | CW-M12-009 | View/download one student's accommodation letter (PDF); hosts the "confirm viewed" control | Layout `[NEEDS-HUMAN]` |
| `ilettercontent.aspx` (`user_instructor_ilettercontent`) | M12 | Instructor, Alt contact | CW-M12-010 | Same letter, rendered inline as HTML instead of a PDF download | Layout `[NEEDS-HUMAN]` |
| `letters.aspx` (`user_instructor_letters`) | M12 | Instructor, Alt contact | CW-M12-012 | All letters across all own courses for a term, in one grid | Layout `[NEEDS-HUMAN]` |
| `ExamUpload.aspx` (`user_instructor_ExamUpload`) | M12 | Instructor, Alt contact | CW-M12-014, CW-M12-015, CW-M12-016, CW-M12-017, CW-M12-018 | Wizard: create/edit a class test's date/time/info and upload its file | Layout `[NEEDS-HUMAN]` |
| `FinalExamUploadChooseCourse.aspx` | M12 | Instructor, Alt contact | CW-M12-022 | Course picker entry point into the final-exam "request mode" flow | Layout `[NEEDS-HUMAN]` |
| `FinalExamUpload.aspx` (`user_instructor_FinalExamUpload`) | M12 | Instructor, Alt contact | CW-M12-021, CW-M12-023, CW-M12-024 | Final-exam request-mode wizard: ranked date/time grid, student list, confirmation, file upload | Layout `[NEEDS-HUMAN]` |
| `UploadedExams.aspx` (`user_instructor_UploadedExams`) | M12 | Instructor, Alt contact | CW-M12-019 | List of class tests for a course with upload/edit status; add-new-test entry point | Layout `[NEEDS-HUMAN]` |
| `ExamUploadComplete.aspx`/`ExamUploadComplete2.aspx` | M12 | Instructor, Alt contact | — | Post-submit thank-you page with links back to courses/tests, or to upload again | Layout `[NEEDS-HUMAN]` |
| `Message.aspx` (`user_instructor_Message`) | M12 | Instructor | CW-M12-026 | Generic error/not-allowed message page | Layout `[NEEDS-HUMAN]` |
| `ThankYou.aspx` (`user_instructor_ThankYou`) | M12 | Instructor | — | Generic thank-you page (content not traced beyond its existence) | Layout `[NEEDS-HUMAN]` |
| `InstructorMaster.master`/`InstructorMaster_noMenu.master` | M12 | — | CW-M12-004, CW-M12-005 | Shared chrome: menu, module-license check, pilot-restriction check, banner message | Layout `[NEEDS-HUMAN]` |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | M12 | — | CW-M12-013 | Reusable course dropdown, permission-level-filtered, used by `ExamUpload.aspx` | Layout `[NEEDS-HUMAN]` |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorConfirmViewedLetter` | M12 | — | CW-M12-011 | Reusable "I agree" letter-acknowledgement control | Layout `[NEEDS-HUMAN]` |
| `ctrls/Instructor/CtrlInstructorExamUpload` | M12 | — | CW-M12-018, CW-M12-019 | Reusable file-upload-and-previous-uploads-grid control | Layout `[NEEDS-HUMAN]` |
| `ctrls/Instructor/CtrlInstructorTestExamDynamicFormData` | M12 | — | CW-M12-017 | Reusable dynamic-forms field renderer for per-exam custom data | Layout `[NEEDS-HUMAN]` |
| `ctrls/Instructor/FinalExamUploadRequestsMode/*` (3 controls) | M12 | — | CW-M12-021, CW-M12-023, CW-M12-024 | Reusable pieces of the final-exam request-mode wizard (date grid, student list, confirmation) | Layout `[NEEDS-HUMAN]` |
| `Common.UI.Web.Instructors.Controls.*` (11 classes) | M12 | — | — | Dead scaffold — not used by any page above | No layout to confirm; abandoned control-library project |
| `user/NotetakingNotetakers/Login.aspx`, `profile.aspx`, `Default.aspx`, `help.aspx`, `err.aspx` | M13 | Notetaker | — | Login, profile edit, landing, help, generic error page | Layout `[NEEDS-HUMAN]`; no `.aspx` markup in decompile |
| `NotetakerApp.aspx`/`NotetakerAppNew.aspx` | M13 | Notetaker | CW-M13-007, CW-M13-001 | Returning-notetaker course list / new-notetaker signup wizard | Layout `[NEEDS-HUMAN]` |
| `AddCourse.aspx` | M13 | Notetaker | CW-M13-003 | Register interest in an additional course | Layout `[NEEDS-HUMAN]` |
| `DontRequireNotetaker.aspx`/`NotetakerBecomeUnavailable.aspx` (notetaker) | M13 | Notetaker | CW-M13-004 | Drop a course / mark self unavailable | Layout `[NEEDS-HUMAN]` |
| `NotesNotetaker.aspx` | M13 | Notetaker | CW-M13-005 | Upload/manage lecture notes for a course | Layout `[NEEDS-HUMAN]` |
| `SampleNotesNotetaker.aspx` | M13 | Notetaker | CW-M13-006 | Upload sample notes | Layout `[NEEDS-HUMAN]` |
| `Notetakingb.aspx`/`NotetakingB_nomenu.aspx` | M13 | Notetaker | — | Section master/landing pages | Layout `[NEEDS-HUMAN]` |
| `notetakererrcreate.aspx` | M13 | Notetaker | — | Error page specific to account-creation failure | Layout `[NEEDS-HUMAN]` |
| `SubmitComment.aspx` (notetaker) | M13 | Notetaker | — | Feedback/comment form | Layout `[NEEDS-HUMAN]` |
| `AdminTest.aspx` | M13 | Staff (admin) | CW-M13-016 | DataSync diagnostic tool, not an approval screen | Layout `[NEEDS-HUMAN]` |
| `user/NotetakingStudents/Login.aspx`, `Default.aspx`, `help.aspx` | M13 | Student | — | Login, landing, help | Layout `[NEEDS-HUMAN]` |
| `courses.aspx` (NotetakingStudents) | M13 | Student | CW-M13-009 | Student's per-course notetaker status list | Layout `[NEEDS-HUMAN]` |
| `ChooseNotetaker.aspx` | M13 | Student | CW-M13-010, CW-M13-011 | Pick a notetaker from the potential list | Layout `[NEEDS-HUMAN]` |
| `notesStudent.aspx` | M13 | Student | CW-M13-013 | Download lecture notes | Layout `[NEEDS-HUMAN]` |
| `DownloadHistory.aspx` | M13 | Student | CW-M13-013 | Download history | Layout `[NEEDS-HUMAN]` |
| `NotetakerInfo.aspx` | M13 | Student | — | View assigned notetaker's info (subject to anonymization setting) | Layout `[NEEDS-HUMAN]` |
| `SampleNotesStudent.aspx` | M13 | Student | CW-M13-006 | View a notetaker's sample notes before choosing them | Layout `[NEEDS-HUMAN]` |
| `DontRequireNotetaker.aspx` (student) | M13 | Student | — | Student-initiated "I don't need a notetaker" for a course | Layout `[NEEDS-HUMAN]` |
| `SubmitComment.aspx` (student) | M13 | Student | — | Feedback/comment form | Layout `[NEEDS-HUMAN]` |
| `Common.UI.Web.Notetaking.Controls.*` (9 classes) | M13 | — | — | Dead scaffold — not used by any page above | No layout to confirm; abandoned control-library project |
| `Common.UI.Web.Interpreters` | M13 | — | — | Empty project — no interpreter feature of any kind | No layout; empty project |
| `user/TutoringStudents/Login.aspx`, `Default.aspx`, `Help.aspx`, `TutoringStudents.aspx`(`_nomenu`) | M13 | Student | — | Login, landing, help, section master | Layout `[NEEDS-HUMAN]` |
| `TutoringStudents.aspx` search area / `ctrls/Tutoring/CtrlChooseCourseOrTutor` | M13 | Student | CW-M13-017 | Search for a tutor | Layout `[NEEDS-HUMAN]` |
| `MyTutors.aspx` | M13 | Student | CW-M13-018 | "My tutors" list | Layout `[NEEDS-HUMAN]` |
| `TutorProfile.aspx`/`ctrls/Tutoring/Tutee/FrmTutorProfileViewForStudent` | M13 | Student | — | View a tutor's profile before booking | Layout `[NEEDS-HUMAN]` |
| `book.aspx`, `Calendar.aspx`, `ConfirmBooking.aspx`, `TutorCalendarConfirmBooking.aspx` + `ScheduleAppointmentWizard/*` (3 controls) | M13 | Student | CW-M13-019 | Booking wizard | Layout `[NEEDS-HUMAN]` |
| `agreement.aspx` (tutee) | M13 | Student | CW-M13-020 | Tutee confidentiality agreement | Layout `[NEEDS-HUMAN]` |
| `SubmitComment.aspx` (tutee) | M13 | Student | — | Feedback form | Layout `[NEEDS-HUMAN]` |
| `user/TutoringTutors/Login.aspx`, `Default.aspx`, `WaitForApproval.aspx` | M13 | Tutor | — | Login, landing, pending-approval holding page | Layout `[NEEDS-HUMAN]` |
| `registration.aspx`/`app.aspx` | M13 | Tutor | CW-M13-022 | New tutor registration / application | Layout `[NEEDS-HUMAN]` |
| `agreement.aspx` (tutor) | M13 | Tutor | CW-M13-020 | Tutor confidentiality agreement | Layout `[NEEDS-HUMAN]` |
| `bio.aspx` | M13 | Tutor | CW-M13-024 | Bio/profile edit | Layout `[NEEDS-HUMAN]` |
| `availability.aspx`, `availabilityEdit.aspx`, `availabilityRemove.aspx` + `CtrlSelectedAvailabilityTime{Edit,View}` | M13 | Tutor | CW-M13-023 | Availability management | Layout `[NEEDS-HUMAN]` |
| `TutorCalendar.aspx`, `TutorCalendarList.aspx` + `CtrlTutor{Calendar,ListCalendar}` | M13 | Tutor | CW-M13-025 | Own appointment calendar | Layout `[NEEDS-HUMAN]` |
| `ctrls/Tutoring/Tutor/CtrlTutorMenu`, `TutorMenuItem.cs` | M13 | Tutor | — | Shared navigation chrome | Layout `[NEEDS-HUMAN]` |
| `ctrls/Tutoring/Tutee/CtrlSubmitCommentTutee`, `Tutor/CtrlSubmitCommentTutor` | M13 | Student, Tutor | — | Shared feedback-form controls | Layout `[NEEDS-HUMAN]` |
| `user/appt/TutorSchedule_Default/ConfirmBooking/Message/MyUpcomingAppts/NewUser/TutorMaster`, `user/test/TutorSchedule_MyUpcomingAppts2` | M13 | Student, Tutor | — | Older/parallel tutoring-appointment area, not traced in depth | Layout `[NEEDS-HUMAN]`; confirm whether still live or superseded |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` | M13 | Staff | — | Staff calendar control that also resolves tutor appointments (shared with M05/M06) | Layout `[NEEDS-HUMAN]` |
| (non-UI backing classes) `ClockWorkAPI/ServiceProviders/*`, `ClockWorkController/ServiceProvider.cs`, `ClockWorkWebAPI/ClockWorkAPIReplacement/ServiceProvider.cs` | M13 | — | CW-M13-031 | Backing classes for the generic service-provider concept; only `ClockWorkController.ServiceProvider` confirmed called (by `ChooseNotetaker.aspx`) | Not a UI entry point; no layout |
| `AlternateFormatHomeController` | M14 | Student | CW-M14-013, CW-M14-015 | Landing/welcome page (`[AllowAnonymous]`, settings-driven text) | Layout `[NEEDS-HUMAN]` |
| `StudentConfidentialityAgreementController` | M14 | Student | CW-M14-013 | Display + record signature of the module confidentiality agreement; gate for everything below | Layout `[NEEDS-HUMAN]` |
| `StudentRequestsController` | M14 | Student | CW-M14-001, CW-M14-002, CW-M14-006, CW-M14-009, CW-M14-010, CW-M14-012 | New request by course/search, create-new-catalog-content form, request list, proof-of-purchase upload | Layout `[NEEDS-HUMAN]` |
| `PendingRequestsCartController` | M14 | Student | CW-M14-008 | Session cart: view/add/submit/clear pending request lines before checkout | Layout `[NEEDS-HUMAN]` |
| `StudentFilesController` | M14 | Student | CW-M14-012, CW-M14-026 | "My Files" — paginated, term-filtered list of completed/downloadable files | Layout `[NEEDS-HUMAN]` |
| `MediaContentController` | M14 | Student | CW-M14-027 | Single action: streams a content item's thumbnail image | Layout `[NEEDS-HUMAN]` |
| `MessageHandlerController` | M14 | Student | CW-M14-013, CW-M14-014, CW-M14-015 | Terminal redirect targets for the four gate-failure cases | Layout `[NEEDS-HUMAN]` |
| (no staff-facing screen) Alt-format staff job/volunteer/vendor/publisher/catalog screens | M14 | Staff | CW-M14-016 to CW-M14-025 | Would manage media jobs, volunteers, vendors, publishers | **No UI caller found anywhere** (web, WinForms, DynamicScreens); layout moot |
| (no UI entry point) Inventory catalog/product/loan/reservation screens | M14 | Inventory admin, inventory user, staff | CW-M14-029 to CW-M14-044 | Would manage catalogs/categories/products/loans/reservations | **No UI entry point of any kind was found** in `ClockWorkWeb`, WinForms (`ClockWorkAPI`/`DynamicScreens`), or `ReportFunctions`; full 3-mode client-manager stack implemented with no caller |
| `ClockWorkWeb/user/vet/vet.master` (`user_vet_vet`)/`vet_noMenu.master` | M15 | Student | CW-M15-001 | Veterans-section master pages; enforce module-enabled + licensing gate | Layout `[NEEDS-HUMAN]` (ASPX/Telerik config not in decompile) |
| `ClockWorkWeb/user/vet/Default.aspx` | M15 | Student | CW-M15-002, CW-M15-003 | Landing page hosting `CtrlTaskCheckList`; redirects to login if not authenticated | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/Login.aspx` | M15 | Student | CW-M15-012 | Veterans-skinned login page, exempted from the global auth filter | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/register.aspx` | M15 | Student | CW-M15-004 | New-veteran account creation | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/ben.aspx` | M15 | Student | CW-M15-006 | Benefit-request form | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/agreement.aspx` | M15 | Student | CW-M15-007 | Agreement/consent form | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/benchange.aspx` | M15 | Student | CW-M15-010 | Change-in-benefit request | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/vet/err.aspx` | M15 | Student | CW-M15-012 | Generic error display | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/ctrls/vet/CtrlVetChangeInRequestSummary` | M15 | Student | CW-M15-011 | Past change-in-benefit submissions grid | Layout `[NEEDS-HUMAN]` |
| `Common.UI.Web.Veterans.Controls.CtrlTaskCheckList` | M15 | Student | CW-M15-002 | The 7-step wizard/checklist itself, hosted on `Default.aspx` | Layout `[NEEDS-HUMAN]` |
| Benefit-counselor/administrator review screen | M15 | Benefit counselor, Administrator | CW-M15-008, CW-M15-009 | Would let staff set counselor/admin status + note fields | **Not found anywhere in this decompile** |
| Vets (model B) application wizard UI | M15 | — | CW-M15-013 to CW-M15-020 | Would drive the unreached rewrite's wizard | **Not found anywhere**; model B has no UI, no live backing tables either |
| Vets chapter-catalog admin UI | M15 | Staff/admin (intended) | CW-M15-017 | Would manage VA chapter catalog | **Not found anywhere**; even if found, WCF contract exposes only reads |
| `DynamicScreens/ScreenEditor` (+`AdminTools/*Editor`) | M16 | Staff/admin (WinForms) | CW-M16-001, CW-M16-002, CW-M16-027 | Design/edit dynamic-form screens and controls | Layout `[NEEDS-HUMAN]`; WinForms designer layout not in decompiled DLLs |
| `ClockWorkWebAPIWeb/DynamicScreenLayout.cs` (`ControlsToScreen`, `SaveOnlineFormDynamicData`, `SaveSurveyDynamicData`) | M16 | — | CW-M16-003, CW-M16-004, CW-M16-019, CW-M16-023 | Shared rendering/save engine called by both self-service pages; not a page itself | Not a UI page; no layout |
| `Common.UI.Web.DynamicControls.Controls.Ctrl{CheckBox,DatePicker,DropList,FileChooser,Label,Panel,RadioGroup,TextBox}` | M16 | — | CW-M16-002 | Field-level web renderers per `eControlCode` (confirmed real, substantial) | Layout `[NEEDS-HUMAN]` |
| `Common.UI.Web.DynamicForms.CtrlPerStudentData` | M16 | — | CW-M16-003, CW-M16-004 | Composite control assembling a full PerStudent form from field-level controls | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/Forms/Form.aspx` (`Form.cs`) | M16 | Anonymous or Student | CW-M16-019 | Public/self-service Online Form submission | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/Forms/FormList.aspx`/`FormListFeed.aspx` | M16 | Student | CW-M16-018 | Lists available Online Forms | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/Forms/OnlineFormNotAvailable.aspx` | M16 | Anonymous or Student | CW-M16-019 | Unavailability message page (`eOnlineFormNotAvailableReason`) | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/Forms/FormA.aspx`/`FormB.aspx`/`FormC.aspx` | M16 | Student | CW-M16-021 | Legacy fixed per-student forms | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/survey/survey.aspx` (`survey.cs`) | M16 | Anonymous or Student | CW-M16-023 | Public/self-service Survey submission | Layout `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/survey/SurveyNotAvailable.aspx` | M16 | Anonymous or Student | CW-M16-023 | Mirrors `OnlineFormNotAvailable.aspx` | Layout `[NEEDS-HUMAN]` |
| Staff Online Form/Survey queue triage screen | M16 | Staff | CW-M16-020, CW-M16-024 | Would let staff load/filter/update submission status+note | **Not found** as a distinct page; `OnlineFormQueueManager`/`SurveyQueueManager` operations are confirmed but no caller page located — may be WinForms/`DynamicScreens` `[NEEDS-HUMAN]` |
| Session-notes form-approval UI (trainee sign/supervisor approve) | M16 | Trainee, Supervisor | CW-M16-012 | Would let a trainee sign/submit and a supervisor approve/send-back session notes | **Not found anywhere** |
| Custom Forms designer (form/field/list-item authoring) | M16 | Staff/admin (intended) | CW-M16-015, CW-M16-016 | Would author Custom Forms' XML-document form/field/list-item definitions | **Not found anywhere** |

## Feature catalog rows

| Feature ID | Module | Actor | Description | Evidence tag | Usage signal |
|---|---|---|---|---|---|
| CW-M09-001 | M09 | Staff (via System) | Reads per-user alert-trigger rules (`SETTING_AlertsCode`), cached; appends synthesized "required session form" rules if enabled | [CODE] | used lightly |
| CW-M09-002 | M09 | Staff/System | Clears cached alert-trigger rules for current user; confirmed caller is desktop-client login handshake | [CODE] | used lightly |
| CW-M09-003 | M09 | Staff (intended) | Evaluates a staff user's alert triggers against a specific student (`CheckForTriggerAlerts`); no caller found | [CODE] | unused at UVic |
| CW-M09-004 | M09 | Staff (intended) | Gates appointment booking on alert-trigger results (`AllowedToBookAppointmentForStudent`); not called by M05's own booking rule chain or anywhere else | [CODE] | unused at UVic |
| CW-M09-005 | M09 | Staff (intended) | "Existing data" trigger type — fires if a configured dynamic-form field has a value | [CODE] | unused at UVic |
| CW-M09-006 | M09 | Staff (intended) | "Accommodations expiry date" trigger type — fires if expiry is empty or within warning window | [CODE] | unused at UVic |
| CW-M09-007 | M09 | Staff (intended) | "Missing info" trigger type — fires for each configured field not filled in | [CODE] | unused at UVic |
| CW-M09-008 | M09 | Staff (intended) | "Required session form" trigger type — synthesized server-side per active required-session-form | [CODE] | unused at UVic |
| CW-M09-009 | M09 | Staff (intended) | "Invalid student number" trigger type — shape-based length/digits-only check | [CODE] | unused at UVic |
| CW-M09-010 | M09 | System | Desktop-client startup stamps alert-trigger-configured/blocks-booking flags; neither flag read anywhere | [CODE] | unused at UVic |
| CW-M09-011 | M09 | System | Scheduled timer scans for due appointment reminders via `sp_LoadAppointmentsReminder` | [CODE] | unused at UVic |
| CW-M09-012 | M09 | System (intended) | CRUD on an `AppointmentReminder` row per appointment attendee; no caller populates it | [CODE] | unused at UVic |
| CW-M09-013 | M09 | System (intended) | Bulk-flips `AlreadyNotified`; no caller anywhere, and the backing proc doesn't exist live | [CODE] | unused at UVic |
| CW-M09-014 | M09 | Staff/Student (intended) | Opt out/back in of appointment reminders via exclusion list; no UI caller found | [CODE] | unused at UVic |
| CW-M09-015 | M09 | System | Group inclusion list loaded (cached) but never consulted by the enable check | [CODE] | unused at UVic |
| CW-M09-016 | M09 | Staff/Student (intended) | Checks whether reminders are enabled for the caller (global switch + exclusion list only) | [CODE] | unused at UVic |
| CW-M09-017 | M09 | Staff (intended, desktop) | Client-side registry-persisted reminder queue; populated only by CW-M09-027's IM push; no popup class found | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M09-018 | M09 | System (other modules, intended) | Logs a communication send attempt; no sender module anywhere calls this | [CODE] | unused at UVic |
| CW-M09-019 | M09 | Staff (intended) | View a student's communication history; no caller found (no WCF contract exists for this domain) | [CODE] | unused at UVic |
| CW-M09-020 | M09 | Instructor (intended) | In-app instructor notification data model only; no manager/DAO/contract/card-loader exists | [CODE] | unused at UVic |
| CW-M09-021 | M09 | Staff | Staff messaging login/presence/connectivity check; no server-side `IMessaging` implementation found | [CODE] | unused at UVic |
| CW-M09-022 | M09 | Staff | Send a private or broadcast instant message, maps to/from `DropBox_IM` | [CODE] | unused at UVic |
| CW-M09-023 | M09 | Staff | Send a file attachment over the messaging channel, maps to/from `DropBox_Attachment(Info)` | [CODE] | used lightly |
| CW-M09-024 | M09 | Staff | List online users/users by group/online groups | [CODE] | unused at UVic |
| CW-M09-025 | M09 | Staff | Logout of the messaging channel | [CODE] | unused at UVic |
| CW-M09-026 | M09 | System | Duplex push callbacks server→desktop client (login/logout, message, attachment) | [CODE] | unused at UVic |
| CW-M09-027 | M09 | System | Appointment-reminder delivery piggybacked on the messaging channel; sending side not found | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M09-028 | M09 | System | Calendar-refresh/double-booking broadcasts on the same channel (cross-ref M05/M06, not owned here) | [CODE] | unknown |
| CW-M09-029 | M09 | System | Alt-format media-job broadcasts on the same channel (cross-ref M14, not owned here) | [CODE] | unused at UVic |
| CW-M09-030 | M09 | Staff | Create a task (title, description, due date, reminder, group, parent) | [CODE] | used lightly |
| CW-M09-031 | M09 | Staff | Update a task; re-syncs linked clients/notes by diff; self-parenting silently prevented | [CODE] | used lightly |
| CW-M09-032 | M09 | Staff | Soft-delete a task (`isactive=0`) | [CODE] | used lightly |
| CW-M09-033 | M09 | Staff | Mark a task completed/not completed; completing forces Progress=100 | [CODE] | used lightly |
| CW-M09-034 | M09 | Staff | Hide a task from the default list via a 4th independent lifecycle flag | [CODE] | used lightly |
| CW-M09-035 | M09 | Staff | Load tasks with Private/Shared/Assigned visibility toggles | [CODE] | used lightly |
| CW-M09-036 | M09 | Staff | Load completed tasks in a date range (no `removefromlist` filter, unlike CW-M09-035) | [CODE] | used lightly |
| CW-M09-037 | M09 | Staff | Load tasks as a nested tree combining groups + tasks + sub-tasks | [CODE] | used lightly |
| CW-M09-038 | M09 | Staff | Task groups (folders) CRUD, including nested sub-groups; hard-delete, no orphan handling | [CODE] | unused at UVic |
| CW-M09-039 | M09 | Staff | Per-task threaded notes, encrypted at rest | [CODE] | used lightly |
| CW-M09-040 | M09 | Staff | Link a task to one or more people ("clients") with per-link notes | [CODE] | used lightly |
| CW-M10-001 | M10 | System | Provider dispatch — reflection-loads Exchange or Google sync factory per setting | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-002 | M10 | System | Full two-way reconciliation ("slow sync") per date-chunk | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-003 | M10 | System | Incremental two-way sync ("fast sync"), Exchange only | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-004 | M10 | System | Change-detection/conflict resolution (`CheckAppointmentDiff`) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-005 | M10 | System | Create a ClockWork appointment from an unmatched external appointment | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-006 | M10 | System | Create an external appointment from an unmatched ClockWork appointment | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-007 | M10 | System | Update the ClockWork appointment from an external change | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-008 | M10 | System | Update the external appointment from a ClockWork change (gated by delegate Write permission) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-009 | M10 | System | Remove a ClockWork appointment via sync (implemented as cancel, not hard delete) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-010 | M10 | System | Remove an external appointment via sync (real delete on Exchange/Google) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-011 | M10 | Admin/System (tooling, no caller found) | Find duplicate mappings: one external appointment, many ClockWork appointments | [CODE] | unknown |
| CW-M10-012 | M10 | Admin/System (tooling, no caller found) | Find duplicate mappings: one ClockWork appointment, many external appointments | [CODE] | unknown |
| CW-M10-013 | M10 | Admin/System (tooling, no caller found) | Merge/clean up duplicate mappings (both directions), report-only or acting | [CODE] | unknown |
| CW-M10-014 | M10 | System | Exchange delegate-permission check via EWS `GetDelegates`, cached 24h | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-015 | M10 | System | Google Calendar delegate/sharing permission check via `CalendarList.List` | [CODE] | unknown |
| CW-M10-016 | M10 | System | Calendar-sync license gating + rate-limited "invalid license" email | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-017 | M10 | System | Sync-user roster validation against licensed seat count | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-018 | M10 | Admin | Admin-maintained sync-user roster (XML-blob setting, dedicated editor semantic) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-019 | M10 | System | One-time `UniqueId2` backfill, Exchange only; Google implementation is a no-op | [CODE] | unknown |
| CW-M10-020 | M10 | System | ClockWork ↔ external appointment field translation (adapter extension methods) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-021 | M10 | System | Exchange EWS connection bootstrap; always accepts any TLS certificate | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-022 | M10 | System | Google Calendar service-account connection bootstrap (p12/json key file) | [CODE] | unknown |
| CW-M10-023 | M10 | System | Sync-relevant filtering (skip private/all-day/recurring-in-fast-sync) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-024 | M10 | Admin | Settings catalog for calendar sync (~24 settings under `CLOCKWORKAPPOINTMENTSYNC`) | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M11-001 | M11 | Staff/Admin | Maintain the recurring academic-term calendar (replace whole term set, validated) | [CODE] | used lightly |
| CW-M11-002 | M11 | Staff/Admin, System | Validate an academic-term list for gaps/overlaps before save | [CODE] | used lightly |
| CW-M11-003 | M11 | Staff, System, many modules | Look up the academic term for a date/today/all terms (cached) | [CODE] | used heavily |
| CW-M11-004 | M11 | Staff, UI term-choosers | Compute/step a "Session" (term + concrete year) | [CODE] | used heavily |
| CW-M11-005 | M11 | Staff | Legacy duplicate term/session surface on `ISession`, marked `[Obsolete]` | [CODE] | unused at UVic |
| CW-M11-006 | M11 | Staff | Remember the last-chosen value in term-chooser UI widgets | [CODE] | used lightly |
| CW-M11-007 | M11 | Staff/Admin | Maintain Semesters (plain date range); only confirmed consumer is M15 Veterans | [CODE] | unused at UVic |
| CW-M11-008 | M11 | Staff, System (sync) | Create/import a lookup course, incl. sync-pipeline "base" shape | [CODE] | used heavily |
| CW-M11-009 | M11 | Staff, System, many modules | Load a single course by id / by exam id | [CODE] | used heavily |
| CW-M11-010 | M11 | Staff | Browse courses by subject+session, instructor, date, ids, or free-text search | [CODE] | used heavily |
| CW-M11-011 | M11 | Staff/Admin | Bulk-shift a course date range across all matching courses | [CODE] | used lightly |
| CW-M11-012 | M11 | Staff | Maintain subjects (course prefixes), shared lookup table with instructors | [CODE] | used heavily |
| CW-M11-013 | M11 | Staff | Maintain course timetable (weekly meeting pattern) | [CODE] | used heavily |
| CW-M11-014 | M11 | Staff | Exempt a course from the nightly data sync | [CODE] | used lightly |
| CW-M11-015 | M11 | Staff, M08 | Flag which courses have at least one class test defined | [CODE] | used heavily |
| CW-M11-016 | M11 | Staff | Edit course note/credits/campus/location/department label (free text) | [CODE] | used lightly |
| CW-M11-017 | M11 | Staff | Maintain instructor lookup records (shared `lucoursedata` table) | [CODE] | used heavily |
| CW-M11-018 | M11 | Staff | Assign/remove instructor(s) on a course, incl. primary swap | [CODE] | used heavily |
| CW-M11-019 | M11 | Staff | Exempt an instructor (or one assignment) from data sync | [CODE] | used lightly |
| CW-M11-020 | M11 | Staff | Search instructors / all assigned instructors | [CODE] | used lightly |
| CW-M11-021 | M11 | Instructor (M12), Staff | Load an instructor's own courses, incl. "with ≥1 registered student" | [CODE] | used heavily |
| CW-M11-022 | M11 | Instructor, Alt contact | Determine which courses an instructor/alt-contact is permitted to act on (bitmask) | [CODE] | used heavily |
| CW-M11-023 | M11 | Instructor (M12) | Get unique course-registration start dates for an instructor | [CODE] | used lightly |
| CW-M11-024 | M11 | Instructor (M12), cross-ref M04 | Instructor roster: students with approved self-registration requests | [CODE] | used lightly |
| CW-M11-025 | M11 | Instructor (M12), Staff | Load students + accommodation info for a set of courses | [CODE] | used heavily |
| CW-M11-026 | M11 | Staff | Maintain alternate-contact lookup records | [CODE] | unused at UVic |
| CW-M11-027 | M11 | Staff | Assign/remove an alternate contact on a course, incl. secondary | [CODE] | unused at UVic |
| CW-M11-028 | M11 | Staff | Load alternate contacts by course / search | [CODE] | unused at UVic |
| CW-M11-029 | M11 | Alternate contact | Get unique course-registration start dates for an alternate contact | [CODE] | unused at UVic |
| CW-M11-030 | M11 | Staff/Admin | Bulk instructor-management list / merge two instructor records | [CODE] | used lightly |
| CW-M11-031 | M11 | Staff | Register a student in a course (idempotent per student+course) | [CODE] | used heavily |
| CW-M11-032 | M11 | Staff | Change/drop a course registration's status | [CODE] | used heavily |
| CW-M11-033 | M11 | Staff | Delete a course registration (hard delete) | [CODE] | used lightly |
| CW-M11-034 | M11 | Student, Staff, Instructor, many modules | Load a student's course list for a date window | [CODE] | used heavily |
| CW-M11-035 | M11 | Staff | Load a student's courses with student-specific academic info (grade, tuition, etc.) | [CODE] | used heavily |
| CW-M11-036 | M11 | Staff, Instructor, many modules | Load a single student+course registration record | [CODE] | used heavily |
| CW-M11-037 | M11 | Student (self-service), M08 | Determine which currently-registered courses a student can still book tests/exams for | [CODE] | used heavily |
| CW-M11-038 | M11 | Student, Instructor, system | Gate course availability for an action by course-usage type (extension-days setting) | [CODE] | used heavily |
| CW-M11-039 | M11 | Cross-module (M08, M12, M13) | Check whether an instructor/alt-contact teaches a given student's course | [CODE] | used heavily |
| CW-M11-040 | M11 | Staff, Instructor, Student | Track accommodation-letter lifecycle dates on a registration | [CODE] | used heavily |
| CW-M11-041 | M11 | Student, Staff | Get unique course-registration start dates for a student | [CODE] | used lightly |
| CW-M11-042 | M11 | Staff, cross-ref M09/M18 | List students with active courses and still-active accommodations (batch/report feed) | [CODE] | used lightly |
| CW-M11-043 | M11 | System/Staff, cross-ref M01 | Reconcile course registrations when merging duplicate students | [CODE] | used lightly |
| CW-M11-044 | M11 | Student | Student self-registration course picker (cross-ref M04) | [CODE] | used heavily |
| CW-M11-045 | M11 | — | Department lookup record — full CRUD exists but is unreachable (no WCF contract, no caller) | [CODE] | unused at UVic |
| CW-M12-001 | M12 | Instructor, Alt contact | Instructor/alt-contact login through the shared unified login engine | [CODE] | used heavily |
| CW-M12-002 | M12 | System | Resolve authenticated user as instructor or alternate contact | [CODE] | used heavily |
| CW-M12-003 | M12 | Instructor | Report a login problem (emails office staff) | [CODE] | used lightly |
| CW-M12-004 | M12 | Staff (config) | Pilot-phase login restriction (`INSTRUCTOR_RestrictLoginTo`) | [CODE] | unknown |
| CW-M12-005 | M12 | Staff (config), System | Instructor module license/enable gate | [CODE] | used heavily |
| CW-M12-006 | M12 | Instructor | Self-service password change against legacy `userinstructor.password` column | [CODE] | unused at UVic |
| CW-M12-007 | M12 | Instructor, Alt contact | View list of own courses for a term | [CODE] | used heavily |
| CW-M12-008 | M12 | Instructor, Alt contact | View students in a course with an available accommodation letter | [CODE] | used heavily |
| CW-M12-009 | M12 | Instructor, Alt contact | View one student's accommodation letter (PDF, auto-mail-merged) | [CODE] | used heavily |
| CW-M12-010 | M12 | Instructor, Alt contact | View one student's accommodation letter (HTML, inline) | [CODE] | used lightly |
| CW-M12-011 | M12 | Instructor, Alt contact | Acknowledge having viewed a student's accommodation letter | [CODE] | used heavily |
| CW-M12-012 | M12 | Instructor, Alt contact | Browse all accommodation letters across all own courses for a term | [CODE] | used heavily |
| CW-M12-013 | M12 | Alt contact (subject), Staff (config elsewhere) | Per-course alternate-contact delegated permissions (`ePermissionForCourse`) | [CODE] | unused at UVic |
| CW-M12-014 | M12 | Instructor, Alt contact | Create a new class-test/exam definition from the portal | [CODE] | used heavily |
| CW-M12-015 | M12 | Instructor, Alt contact | Edit an existing class test's date/time/duration and info | [CODE] | used heavily |
| CW-M12-016 | M12 | Instructor, Alt contact | Instructor acknowledgement of exam-booking requests (single or per-student) | [CODE] | used heavily |
| CW-M12-017 | M12 | Instructor, Alt contact | Per-exam custom dynamic-form fields | [CODE] | used heavily |
| CW-M12-018 | M12 | Instructor, Alt contact | Upload the exam/test file (staged, type/size checked) | [CODE] | used heavily |
| CW-M12-019 | M12 | Instructor, Alt contact | View/download/remove previously uploaded exam files for a course | [CODE] | used heavily |
| CW-M12-020 | M12 | Staff, Instructor | Email notification on test/exam info update (+ second email if date/time changed) | [CODE] | used heavily |
| CW-M12-021 | M12 | Instructor, Alt contact | Final-exam request mode: propose three ranked candidate date/times | [CODE] | unknown |
| CW-M12-022 | M12 | Instructor, Alt contact | Final-exam request mode: choose/reuse course and existing final-exam definition | [CODE] | unknown |
| CW-M12-023 | M12 | Instructor, Alt contact | Final-exam request mode: view students who submitted exam requests | [CODE] | unknown |
| CW-M12-024 | M12 | Instructor, Alt contact | Final-exam request mode: confirmation/summary screen | [CODE] | unknown |
| CW-M12-025 | M12 | Instructor, Alt contact | Instructor portal landing/help page | [CODE] | used heavily |
| CW-M12-026 | M12 | Instructor | Generic "not allowed"/error message page (catch-all redirect target) | [CODE] | used heavily |
| CW-M13-001 | M13 | Notetaker | Notetaker signup / new account creation (wizard) | [CODE] | used lightly |
| CW-M13-002 | M13 | Notetaker, System | Notetaker registration-completeness gate (via legacy manager) | [CODE] | used lightly |
| CW-M13-003 | M13 | Notetaker | Notetaker registers interest in additional courses | [CODE] | used lightly |
| CW-M13-004 | M13 | Notetaker | Notetaker marks self unavailable / removes a course | [CODE] | used lightly |
| CW-M13-005 | M13 | Notetaker | Notetaker uploads lecture notes for a course | [CODE] | unused at UVic |
| CW-M13-006 | M13 | Notetaker, Student | Notetaker/notetakee upload or view sample notes | [CODE] | unused at UVic |
| CW-M13-007 | M13 | Notetaker | Notetaker views own course list and upload status (raw inline SQL path) | [CODE] | used lightly |
| CW-M13-008 | M13 | Notetaker | Notetaker confidentiality agreement | [CODE] | used lightly |
| CW-M13-009 | M13 | Student | Student views their courses needing/having a notetaker | [CODE] | used lightly |
| CW-M13-010 | M13 | Student | Student chooses their own notetaker (second raw-SQL path) | [CODE] | used lightly |
| CW-M13-011 | M13 | Student (self-service), System | Assign a notetaker to a notetakee (the one clean-contract op in this flow) | [CODE] | used lightly |
| CW-M13-012 | M13 | Student | Cancel an assigned notetaker | [CODE] | used lightly |
| CW-M13-013 | M13 | Student | Student downloads lecture notes; download history tracked (fourth raw-SQL path) | [CODE] | unused at UVic |
| CW-M13-014 | M13 | System | Equivalent-course notetaker/notes matching (shared setting read under two names) | [CODE] | used lightly |
| CW-M13-015 | M13 | System, Staff | Scheduled/manual purge of notes marked for deletion (Notetaking-private soft delete) | [CODE] | unused at UVic |
| CW-M13-016 | M13 | Staff (admin) | Admin DataSync self-test for notetaking (diagnostic, not approval) | [CODE] | unknown |
| CW-M13-017 | M13 | Student (tutee) | Student searches for a tutor (course-scoped, falls back to keyword) | [CODE] | unknown |
| CW-M13-018 | M13 | Student | Student views "My Tutors" | [CODE] | unknown |
| CW-M13-019 | M13 | Student | Student books a tutoring appointment via shared M05 booking rule engine | [CODE] | unknown |
| CW-M13-020 | M13 | Tutor, Student | Tutor/tutee confidentiality agreement with resign-expiry | [CODE] | unknown |
| CW-M13-021 | M13 | Student | Student reports "can't find a tutor" / "can't find availability" | [CODE] | unknown |
| CW-M13-022 | M13 | Tutor, Staff | New tutor registration (as new person or from existing student) | [CODE] | unknown |
| CW-M13-023 | M13 | Tutor | Tutor sets/edits/removes availability (on M06's AvailabilitySchedule) | [CODE] | unknown |
| CW-M13-024 | M13 | Tutor | Tutor manages bio/profile | [CODE] | unknown |
| CW-M13-025 | M13 | Tutor | Tutor views own appointment calendar | [CODE] | unknown |
| CW-M13-026 | M13 | Staff, System | Staff/system activates or deactivates a tutor (configurable DynamicForms flag) | [CODE] | unknown |
| CW-M13-027 | M13 | System | Tutor eligibility/status resolution (group + authorized flag + confidentiality) | [CODE] | unknown |
| CW-M13-028 | M13 | System | Tutee eligibility/status resolution (optional authorized flag + confidentiality) | [CODE] | unknown |
| CW-M13-029 | M13 | — | Generic service-provider roster CRUD — built, unimplemented stubs (current SP model) | [CODE] | unused at UVic |
| CW-M13-030 | M13 | — | Generic provider-application workflow — built, unimplemented (both models) | [CODE] | unused at UVic |
| CW-M13-031 | M13 | Notetaking (indirect) | Legacy provider identity lookup — the one real, working read path on the legacy model | [CODE] | used lightly |
| CW-M13-032 | M13 | — | Automatic provider-to-request matching — unimplemented on both models | [CODE] | unused at UVic |
| CW-M13-033 | M13 | — | Generic service-request CRUD (current model) — implemented, zero UI callers, table never provisioned | [CODE] | unused at UVic |
| CW-M13-034 | M13 | Staff (indirect, via M01 merge) | Merge duplicate students' service-provider requests (writes legacy table) | [CODE] | used lightly |
| CW-M14-001 | M14 | Student, staff | Catalog search by course (equivalent-courses aware) | [CODE] | unused at UVic |
| CW-M14-002 | M14 | Student, staff | Catalog search by ISBN/title/publisher/category/free text | [CODE] | unused at UVic |
| CW-M14-003 | M14 | Student | External book search (Google Books) | [CODE] | unused at UVic |
| CW-M14-004 | M14 | Student | External book search (institution-defined "School Book Provider" via Reports engine) | [CODE] | unused at UVic |
| CW-M14-005 | M14 | Student | Combined/filtered book search across one, both, or neither external provider | [CODE] | unused at UVic |
| CW-M14-006 | M14 | Student, staff | New catalog entry creation inline when submitting a request | [CODE] | unused at UVic |
| CW-M14-007 | M14 | Staff (catalog data entry) | Per-category custom metadata via Dynamic Forms | [CODE] | unused at UVic |
| CW-M14-008 | M14 | Student | Shopping-cart style request submission (session-scoped cart) | [CODE] | unused at UVic |
| CW-M14-009 | M14 | Student | Format-eligibility restriction by accommodation (JSON setting mapping) | [CODE] | unused at UVic |
| CW-M14-010 | M14 | Student | Proof-of-purchase requirement and upload | [CODE] | unused at UVic |
| CW-M14-011 | M14 | Staff only | Proof-of-purchase accept/reject (cascades across request lines) | [CODE] | unused at UVic |
| CW-M14-012 | M14 | Student | Student request status list / "My Files" | [CODE] | unused at UVic |
| CW-M14-013 | M14 | Student | Confidentiality agreement gate (per module, reuses M03 mechanism) | [CODE] | unused at UVic |
| CW-M14-014 | M14 | Student | Accommodation gate on the whole module | [CODE] | unused at UVic |
| CW-M14-015 | M14 | Student | Module license gate (`AuthorizeCore` always returns true — a no-op) | [CODE] | unused at UVic |
| CW-M14-016 | M14 | Staff (no UI found) | Media-job creation | [CODE] | unused at UVic |
| CW-M14-017 | M14 | Staff (no UI found) | Media-job priority (manually-set field, no auto-computation found) | [CODE]/[INFERRED] | unused at UVic |
| CW-M14-018 | M14 | Staff (no UI found) | Four-track job status (general/publisher/vendor/in-house) | [CODE] | unused at UVic |
| CW-M14-019 | M14 | Staff (no UI found) | Media-job cancellation (cascades rejection + email to linked requests) | [CODE] | unused at UVic |
| CW-M14-020 | M14 | Staff (no UI found) | Media-job completion (computes next request status per proof-of-purchase state) | [CODE] | unused at UVic |
| CW-M14-021 | M14 | Staff (no UI found) | Volunteer roster management (CRUD on `AlternateFormatVolunteer`) | [CODE] | unused at UVic |
| CW-M14-022 | M14 | Staff (no UI found) | Volunteer job assignment + active/inactive flag | [CODE] | unused at UVic |
| CW-M14-023 | M14 | Staff/volunteer (no UI found) | Volunteer working-hours logging | [CODE] | unused at UVic |
| CW-M14-024 | M14 | Staff (no UI found) | Vendor directory (CRUD address-book) | [CODE] | unused at UVic |
| CW-M14-025 | M14 | Staff (no UI found; auto-created too) | Publisher directory (CRUD address-book, also auto-created from catalog entry) | [CODE] | unused at UVic |
| CW-M14-026 | M14 | Staff (upload)/Student (download) | Media-content file storage and per-format completion aggregation | [CODE] | unused at UVic |
| CW-M14-027 | M14 | Student, staff | Thumbnail/cover image resolution (local-first, external fallback) | [CODE] | unused at UVic |
| CW-M14-028 | M14 | Student (recipient) | Alt-format request/job email notifications (5 mail-merge trigger points) | [CODE] | unused at UVic |
| CW-M14-029 | M14 | Inventory admin (no UI found) | Multi-catalog / category tree (dot-delimited hierarchical categories) | [CODE] | used lightly |
| CW-M14-030 | M14 | Inventory admin (no UI found) | Catalog export/import as XML template, incl. TechnoPro starter-catalog mechanism | [CODE] | used lightly |
| CW-M14-031 | M14 | Inventory admin, inventory user (no UI found) | Catalog/category access control (per-user allowed-catalog-ids, admin bypass) | [CODE] | used lightly |
| CW-M14-032 | M14 | Inventory admin (no UI found) | Product CRUD with server-generated barcode (computed inside the stored procedure) | [CODE] | used lightly |
| CW-M14-033 | M14 | Staff (via mail merge, M17) | Barcode image rendering (Code-39) for printing | [CODE] | used lightly |
| CW-M14-034 | M14 | Inventory admin/user (no UI found) | Product search by name/serial/barcode/category/group (LIKE + full-text variants) | [CODE] | used lightly |
| CW-M14-035 | M14 | Inventory admin (no UI found) | Product grouping (free-form, independent of category) | [CODE] | used lightly |
| CW-M14-036 | M14 | Inventory admin (no UI found) | Product accessories, photo, and attachments | [CODE] | used lightly |
| CW-M14-037 | M14 | Inventory admin (no UI found) | Product status (admin-defined lookup, not a fixed enum) | [CODE] | used lightly |
| CW-M14-038 | M14 | Inventory admin (no UI found) | Product history/audit snapshot (every change writes a tagged `InventoryProductSnapshot` row) | [CODE] | used lightly |
| CW-M14-039 | M14 | Staff/inventory user (no UI found) | Equipment loan creation (one transaction can cover N products; async point-of-contact) | [CODE] | used lightly |
| CW-M14-040 | M14 | Staff/inventory user (no UI found) | Equipment loan return (formal archive step via dedicated procedure) | [CODE] | used lightly |
| CW-M14-041 | M14 | Staff/inventory user (no UI found) | Overdue/due-soon loan detection; no scheduled job/reminder/UI caller uses it | [CODE] | used lightly |
| CW-M14-042 | M14 | Staff/inventory user (no UI found) | Equipment reservation (same group/many-products shape as loans); no overlap check | [CODE] | used lightly |
| CW-M14-043 | M14 | Staff/inventory user (no UI found) | Combined availability calendar (unions active loans + open reservations) | [CODE] | used lightly |
| CW-M14-044 | M14 | Staff (via mail merge, M17) | Inventory mail-merge fields (~25 codes for loan-agreement/letter templates) | [CODE] | used lightly |
| CW-M15-001 | M15 | Student | Veterans module gate (`MODULES_ENABLED_Veterans` + licensing) | [CODE] | used lightly |
| CW-M15-002 | M15 | Student | Veteran task checklist (7-step wizard), computed live on every page load | [CODE] | used lightly |
| CW-M15-003 | M15 | Student | Term (session) selection, restricted to current+next term | [CODE] | used lightly |
| CW-M15-004 | M15 | Student | Register (create Clockwork account for a new veteran), via Reports+DataSync preview | [CODE] | used lightly |
| CW-M15-005 | M15 | Student | Select VA chapter (drop-list value written to PerDate + PerStudent) | [CODE] | used lightly |
| CW-M15-006 | M15 | Student | Complete benefit-request form (chapter-titled or static screen) | [CODE] | used lightly |
| CW-M15-007 | M15 | Student | Consent to agreement form (raw-SQL review-timestamp write; locks checklist) | [CODE] | used lightly |
| CW-M15-008 | M15 | Benefit counselor (write, no UI found) / Student (read) | Benefit counselor review (text-prefix "approved" match) | [CODE] | used lightly |
| CW-M15-009 | M15 | Administrator (write, no UI found) / Student (read) | Administrator review (same mechanism as CW-M15-008) | [CODE] | used lightly |
| CW-M15-010 | M15 | Student | Submit a "change in benefit" request (separate PerDate screen) | [CODE] | used lightly |
| CW-M15-011 | M15 | Student | View previous change-in-benefit submissions (the one real WCF round trip in the module) | [CODE] | used lightly |
| CW-M15-012 | M15 | Student | Veterans-specific error/login pages | [CODE] | used lightly |
| CW-M15-013 | M15 | None confirmed | Create a Vets benefit application — no caller found anywhere, entry point the rest of model B depends on | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M15-014 | M15 | None confirmed | Load a Vets application with wizard step-gating | [CODE] | unused at UVic |
| CW-M15-015 | M15 | None confirmed | Save Vets chapter selection | [CODE] | unused at UVic |
| CW-M15-016 | M15 | None confirmed | Save Vets registration/benefit-application/student-agreement step data (via CustomDataManager) | [CODE] | unused at UVic |
| CW-M15-017 | M15 | None confirmed (read reachable; write not wired to WCF) | Vets chapter catalog management (full CRUD in code; WCF exposes only reads) | [CODE] | unused at UVic |
| CW-M15-018 | M15 | System (write-only) | Vets benefit-application change history (write-only audit, no read method exists) | [CODE] | unused at UVic |
| CW-M15-019 | M15 | None (unbuilt) | Vets "change in benefit" amendment — unimplemented, no DAO support at all | [CODE] | unused at UVic |
| CW-M15-020 | M15 | Student (recipient, via live Cards mechanism) | Veteran student benefit-status dashboard card — live loader, permanently-empty data source | [CODE] | unused at UVic |
| CW-M15-021 | M15 | Staff (declared, not implemented) | Staff "My Applications"/"Unassigned Applications" dashboard cards — declared, no loader class exists | [CODE] | unused at UVic |
| CW-M15-022 | M15 | None (unbuilt) | Agreement-form consent record (entity only, zero DAO/manager/caller) | [CODE] | unused at UVic |
| CW-M15-023 | M15 | None | Dead stubs on the older `Veteran` model itself (2 of 3 `IVeteranManager` methods unimplemented) | [CODE] | unused at UVic |
| CW-M16-001 | M16 | Staff/admin | Define/manage a dynamic form ("screen") | [CODE] | used heavily |
| CW-M16-002 | M16 | Staff/admin | Define/manage fields (controls) and their option lists | [CODE] | used heavily |
| CW-M16-003 | M16 | Student, Staff, System | Load captured dynamic-form data for a context | [CODE] | used heavily |
| CW-M16-004 | M16 | Student, Staff, System | Save captured dynamic-form data for a context | [CODE] | used heavily |
| CW-M16-005 | M16 | Staff/admin | Export/import a form definition (and optionally its data) as XML | [CODE] | unknown |
| CW-M16-006 | M16 | Staff, Reports (M18) | Batch-load per-student dynamic data across many students | [CODE] | used heavily |
| CW-M16-007 | M16 | Reports engine (M18) | Cross-reference dynamic data into report-ready flat tables | [CODE] | used heavily |
| CW-M16-008 | M16 | Staff, Student | Per-date recurring entries (`PerDate`/"PM") | [CODE] | used heavily |
| CW-M16-009 | M16 | Staff/admin (authoring), System (execution) | Per-form custom C# code-behind (compiled at runtime); invocation site not traced | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M16-010 | M16 | Staff | Accommodation-letter generation parameters (who/type/output-format/courses) | [CODE] | used heavily |
| CW-M16-011 | M16 | Staff | Accommodation batch-letter email run (find due letters, bulk-send, dry-run option) | [CODE] | unknown |
| CW-M16-012 | M16 | Trainee, Supervisor | Session-notes form-approval sign-off workflow; no UI caller found for any of the three contracts | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-013 | M16 | System (intended) | Legacy dynamic-data save/load shim; no caller besides its own service-manager registration | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-014 | M16 | Staff | Staff drop-list control reassignment at scale (bulk reassign/count caseload) | [CODE] | used lightly |
| CW-M16-015 | M16 | Staff/admin (intended) | Define a custom form (as one XML document); no UI caller found anywhere | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-016 | M16 | Staff/admin (intended) | Define custom data-instance fields and list items for a custom form; no UI caller found | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-017 | M16 | Vets module (M15) only | Save/load custom-form captured data — the one genuinely live part of Custom Forms, called in-process by Vets | [CODE] | unused at UVic |
| CW-M16-018 | M16 | Staff/admin | Define/manage a self-service Online Form | [CODE] | used lightly |
| CW-M16-019 | M16 | Anonymous visitor, Student | Public/student Online Form submission | [CODE] | used lightly |
| CW-M16-020 | M16 | Staff | Staff triage queue for Online Form submissions | [CODE] | used lightly |
| CW-M16-021 | M16 | Student (logged in) | Legacy fixed "Form A/B/C" per-student forms (checkbox-gated) | [CODE] | unknown |
| CW-M16-022 | M16 | Staff/admin | Define/manage a Survey (identical model/CRUD to Online Forms) | [CODE] | unused at UVic |
| CW-M16-023 | M16 | Anonymous visitor, Student | Public/student Survey submission | [CODE] | unused at UVic |
| CW-M16-024 | M16 | Staff | Staff triage queue for Survey submissions | [CODE] | unused at UVic |
| CW-M16-025 | M16 | None confirmed | Generic workflow/progress-step lookup; no caller anywhere, including inside Vets itself | [CODE] | unused at UVic |
| CW-M16-026 | M16 | Staff (as enforced on all above) | Screen-level permission gating (`ViewScreen`/`ModifyScreen`/`CreateScreen`) | [CODE] | used heavily |
| CW-M16-027 | M16 | Staff/admin (desktop client) | WinForms dynamic-screen designer (authoring counterpart to CW-M16-001/002) | [CODE] | used lightly |

## Pain points rows

### M09

- Four independently fully-built modern stacks (`AlertTrigger`, `AppointmentsReminder`, `DropBox`/`IMessaging`, `Tasks`) have no confirmed caller anywhere in the UI layers; Phase 4 shows `Tasks`/`TaskNotes`/`TaskClients`/`Messaging_AttachmentDropBox` carry small real historical data, so "drop all four" is not quite right — `AlertTrigger` and the reminder push side show zero evidence of running, `Tasks`/DropBox-attachments show small real old usage. `[CODE]`
- `IMessaging` has no server-side implementation class anywhere in the decompile, unlike every other one of 170+ WCF contracts; a separate complete non-WCF persistence layer for DropBox does exist and was missed by the original pass (found via the Phase 4 table-name cross-check). `[CODE]`
- Appointment reminders can never be marked "notified" — `sp_ChangeAppointmentsReminderStatus` doesn't exist in the live database at all, so restoring the bridge would require creating the procedure from scratch, not just re-wiring code. `[CODE]`
- Dead sub-path: `AppointmentsReminder_GroupInclusionList` is fully wired (query + cache) but its result is never consulted by `IsAppointmentsReminderEnable()`. `[CODE]`
- Copy-paste bug: the "accommodation expiry" alert shows the identical message text whether the date is missing or merely expiring/expired. `[CODE]`
- Inconsistent soft/hard delete across sibling tables: `Tasks.DeleteTask` is a soft flag; `TaskGroups.DeleteTaskGroup` is a real `DELETE` with no orphan handling for child tasks/sub-groups. `[CODE]`
- Inconsistent filtering between sibling queries: `LoadTasks` excludes `removefromlist=1`; `LoadCompletedTasks` has no such filter. `[CODE]`
- Three different, unrelated settings mechanisms coexist within this one small module: modern `Settings`/`eSettingCode`, legacy per-user `OldUserSettings`, and raw `IMiscSafeManager` key/value pairs. `[CODE]`
- `Communications` is pure dead weight as decompiled, and Phase 4 confirms the table itself was never provisioned in the live database at all — not merely an unused table, there never was one. `[CODE]`
- A previously-missed DropBox DAO/Core-manager layer was found only by working backwards from live table names (`Messaging_IMDropBox`/`Messaging_AttachmentDropBox` differ from the entity class names) — a methodology lesson for future passes. `[CODE]`
- `Notifications`' dashboard card silently fails every page load — `CardManager` reflects for a `CardLoaderNotifications` class that does not exist anywhere in the codebase.

### M10

- The entire feature has no discoverable trigger — sync-frequency settings (`SyncFequency`, `FastSyncFrequency`, `SlowSyncDayRunningTimeSchedule`) are defined and parsed but never consulted by any scheduler found in the source.
- TLS certificate validation is unconditionally disabled for all Exchange EWS traffic (`ServicePointManager.ServerCertificateValidationCallback` always returns `true`) — security-relevant.
- A failed delegate-permission *lookup* silently becomes Read+Write via a fallback "can I read it" probe, on both Exchange and Google, inside a broad outer `catch`.
- The Google p12 key-file passphrase is hardcoded (`"notasecret"`) — fine because it's Google's own public default, but notable alongside the TLS finding as part of a "crypto/identity shortcuts" pattern.
- Three different per-user/per-sync "last state" stores exist, none of them the `Setting` fields (`LastModifiedTime`/`LastSyncDate`) that look purpose-built for it and are never actually read or written.
- A dead duplicate enum/entity pair (`SyncAppointmentChange`/`eSyncAppointmentChangeType`) near-exactly duplicates the live `FastSync` shapes with zero references anywhere.
- The entire `GoogleSync` entity domain (`eEventEntryVisibility`) is dead code, despite the Google provider itself being fully implemented with real API calls.
- Every per-row exception inside `_DoFastSync`'s per-user loop and `FillUniqueId2FieldInDatabase`'s per-mapping loop is caught and silently discarded with no logging.
- The mapping table's schema is permanently Exchange/"Outlook"-flavoured even when used for Google mappings — a maintenance trap for anyone reading the database directly.
- `sp_AppSync_LoadAppointmentsSync` runs with a 120-second command timeout, the only query in this module given an extended timeout, suggesting observed slow performance.
- A vestigial local T-SQL flag (`@rm bit`, checking a `peoplegroups` group-3 membership) is declared and set in the attendee-upsert SQL but never referenced again in the same statement — dead leftover from a removed branch.

### M11

- `Department` is fully-built dead code — table, entity, DTO, mapper, manager, DAO all exist with real CRUD, but zero other classes reference it, no WCF contract exists, and the live table has 0 rows.
- `IDepartmentDAO.GetDepartments()` (the plural "load all") is literally unimplemented — `throw new NotImplementedException()` — even though its singular counterparts work; an immediate crash if ever wired up.
- `CourseRegistrationStatus` is a second dead lookup-list entity in the same domain with the same shape (full entity+DTO+mapper, zero load/save call sites), and no matching table exists live either.
- The `isactive` flag on alternate contacts is write-only — every SELECT includes it but the record-to-entity mapper never reads it, so no business logic can act on whether a contact is "active" (low real-world impact given only 1 live row).
- `Term`/`Duration` are un-normalized free text on every course row instead of a foreign key into `AcademicTerm`, risking drift and wasting storage across ~151,000 course rows.
- Near-identical ~40-line SQL text is copy-pasted six-plus times across `QueryStorageCourseRegistration`/`QueryStorageLookupCourses` — a schema change has to be hand-applied in every copy or a query silently breaks.
- `LoadCoursesStudentIsAllowedToBookTestsForNow`/`...FinalExamsForNow` are near-duplicate methods, a prime candidate for parametrizing into one method in a rebuild.
- No permission/authorization check was found at the service-manager layer for any operation in this module; enforcement, if it exists, lives entirely at the web-page/session layer (M02).

### M12

- An entire planned control-library project (`Common.UI.Web.Instructors.Controls`, 11 byte-identical scaffold classes) was apparently scaffolded and then completely abandoned in favour of rebuilding the same screens directly as WebForms pages.
- A self-service "change password" screen writes to a column (`userinstructor.password`) that the currently-active authentication path appears not to read, because the legacy auth branch that would check it is hard-disabled — instructors using the page may believe they changed something that changed nothing.
- Two independent, slightly different representations of "alternate contact permission level" coexist (`CourseContactPermissionLevel`, sequential 8-value enum, vs. `ePermissionForCourse`, `[Flags]` over the same 3 bits) in two different namespaces/projects.
- The "has the date/time changed" check that decides whether to send a second notification email is computed entirely client-side via hidden fields populated at page load, not by comparing against the database at submit time.
- Exam-upload file-size limits are an incidental side effect of the whole web application's global `httpRuntime.maxRequestLength`, not a dedicated, documented instructor-upload setting.
- The final-exam "request mode" ranked-date-times feature has no confirmed staff-side consumer in this pass — consistent with the "built but unreachable on one side" pattern flagged elsewhere.
- [Phase 4] The per-course permission-bit check for instructors has been actively disabled live (`dbo.InstructorAllowed`'s bitmask line is commented out and replaced with a bare assignment check), while the structurally identical check for alternate contacts (`dbo.AltContactAllowed`) is still enforced — deliberate simplification or unnoticed regression is not recoverable from the code alone.
- [Phase 4] A second "planned, scaffolded, never finished" feature: `UserInstructor.token`/`tokenexpiry` plus `ChangePwd.aspx`'s unused token placeholders look like a stalled password-reset flow that was never wired to logic.
- [Phase 4] The alternate-contact delegate feature and the plain multi-instructor feature are structurally identical (one primary slot + one junction table each) but have wildly different real-world adoption (35,466 rows vs. 0, plus only 1 alternate-contact identity ever created) — the strongest single candidate to simplify or cut.

### M13

- Five independent, overlapping representations of "service provider" exist simultaneously (WinForms-era raw ADO, a legacy layered WCF model, a current layered WCF model, and two separate web-side static ADO helper classes), spanning three rewrite attempts, none of which replaced its predecessor cleanly.
- The current "SP"-model's entire generic CRUD/application/matching surface is unimplemented stub code (`NotImplementedException` on essentially every manager method, and a WCF contract — `IServiceProviderMatching` — with literally zero operations), and Phase 4 confirms its physical tables were never even provisioned in the live database.
- The actual automatic service-provider-matching algorithm — the core idea the abstraction seems built around — was never implemented in either generation; Phase 4 confirms no stored procedure/view/function in the live database proposes or creates a match either, only a candidate-listing pair that is itself unreachable from any C# path.
- Within Notetaking, the same data is fetched at least four different ways: the clean `INotetaking` WCF contract, two independent raw-inline-SQL paths (notetaker's course list, student's "choose a notetaker"), and a fourth, previously-unnamed stored procedure (`sp_Notetaking_StudentNotes`) behind the download page — four paths that could silently drift out of sync.
- A student-record merge updates the legacy `serviceproviderrequests` table from inside the *current* model's merge method instead of its own `sprequest` table — confirmed moot since `sprequest` doesn't exist in the live database at all.
- A previously-undocumented, FK-linked, fully-empty shadow table (`serviceproviderrequestshistory`) exists live with no C# reference anywhere, found only via the Phase 4 export.
- Despite extensive upload/download/sample-notes/soft-delete machinery, the live database shows zero lecture notes have ever actually been uploaded or downloaded (`NotetakerDocument`/`NotetakerDocumentStudentDownloads` both 0 rows), even though the notetaker-identity/request side shows light real usage (7–23 rows).
- `sp_Tutoring_TutorSearch` and `sp_Tutoring_AllTutors` test "is this tutor authorized" differently at the SQL level — one checks the configured flag's value, the other only checks a row exists for that control id.
- `Common.UI.Web.Notetaking` is an entire abandoned 9-class control-library project, mirroring the exact mistake found in M12's `Common.UI.Web.Instructors.Controls`.
- Lecture notes have their own bespoke soft-delete mechanism (`NotetakerDocument.DeletionDate` + dedicated mark/unmark/purge operations) that duplicates, rather than reuses, the system-wide `MarkedForDeletion` engine (M21).
- Tutor/tutee "active"/"authorized" status is a configurable-but-optional DynamicForms flag — if the institution never configures it, every group member/every student is implicitly treated as authorized, an easy-to-miss "secure by configuration, not by default" gap.

### M14

- Whole-feature "dead" staff UI, twice over: this module repeats the "complete layered stack, zero UI caller" pattern at a larger scale — the entire staff half of Alt-Format *and* the entire Inventory feature (both halves), not just a sub-screen. "Does anyone actually use this" should be the first question before re-implementing either.
- No double-booking protection for equipment — `MakeLoan`/`MakeReservation` are bare inserts; nothing stops the same product being loaned and reserved for overlapping windows, and there is no DB constraint as a backstop.
- Overdue-loan detection exists (`GetOverDueDateActiveLoans`/`GetActiveLoansByDueDateInLessThan`) but has no scheduled job, no reminder-email setting, and no confirmed UI caller — overdue equipment would silently sit overdue forever.
- Permission checks are inconsistent across write operations — only `InventoryProductManager.DeleteProduct` enforces `IsInventoryAdmin` in the manager layer; create/update/loan/reservation have no equivalent check.
- Two different legacy setting-key prefixes for the same sub-domain (`SETTING_AlternateFormat_*` vs. `SETTING_AlternativeFormat_*`, alongside the newer `ALTERNATEFORMAT_*` enum family) suggest at least three separate rounds of settings-system evolution.
- Proof-of-purchase failures fail silently — `CreateStudentMediaRequest` logs and continues past a failure to create/resolve a catalog entry, leaving that request line un-persisted with no error surfaced beyond a log line.
- Inventory category membership is by plain string, not foreign key, matched by exact/`LIKE`/prefix queries throughout the DAO layer — renaming a category requires a careful cascading string update.
- Two near-duplicate "returned loan" shapes (`InventoryArchivedLoan` vs. `InventoryReturnedLoan`) exist for what is conceptually the same closed-loan record.
- The live schema has drifted from what the decompiled C#/SQL predicts, symmetrically in both sub-domains — some referenced tables don't exist live, and some live tables (added via a later refactor) aren't named anywhere in the earlier C#-grep pass.
- Two deprecated stored procedures (`sp_AlternateFormat_CancelMediaJob`/`MarkMediaJobAsCompleted` v1, headed `-- DEPRECATED!!!` in the database itself) are still live right next to their "2" replacements and were never dropped.
- Silent result truncation in catalog search — `SearchMediaContent`/`SearchMediaContentFile` and their equivalent-courses variants all cap at `TOP(100)` with no paging and no indication to the caller that results were cut off.

### M15

- The one module most dominated by "built a whole second system, never wired it up": the entire fuller, architecturally cleaner model (B) — its own tables, step enum, Custom-Forms field capture, Workflow-table integration, staff screener/certifier fields — has no caller for its one entry point (creating an application), so nothing downstream can ever run either; a rebuild should treat it as a design sketch, not code to port.
- Three different ways of locating "which Dynamic Forms control is this" exist inside the same handful of live pages: Setting-configured control id (majority), literal control name queried directly against `dynamiccontrols` (raw SQL), and literal control name through a cached client-manager lookup.
- `agreement.aspx`'s "mark package for review" write bypasses `DynamicScreenLayout.SaveDynamicData`/any manager with a hand-built `IF EXISTS...UPDATE...ELSE INSERT` directly against `datetimeinfopm` from the ASPX code-behind.
- Approval/denial is detected by a case-insensitive substring match on free-text status display text (`"approved"` anywhere in the string) in two independent places — renaming a status option in the admin lookup-list editor would silently change outcomes with no code change and no validation catching the mismatch.
- The live wizard's step-unlock logic has no persisted audit trail at all — unlike unused Model B (which logs, but never reads back, a modification-type history row), Model A recomputes everything from current data on every page view with no record of who set the counselor/admin status or when.
- `benchange.aspx`'s confirmation email uses a different `SendEmail` overload than `register.aspx`/`agreement.aspx` and does not set the explicit from-address/signature defaults the other two set.
- `IVetsChapter`'s WCF contract exposes only reads; create/update/delete/disable have no wire operation at all, suggesting the write side was deliberately held back rather than simply forgotten.

### M16

- Two fully-built, zero-caller feature surfaces in one module: Custom Forms' authoring CRUD and the entire Workflows engine are complete, layered implementations with no confirmed consumer anywhere — strong candidates to drop rather than port.
- Public self-service submission pages (`Form.cs`/`survey.cs`) bypass their own application's layering, running raw inline `INSERT` SQL directly in the ASPX code-behind instead of calling `OnlineFormManager`/`SurveyManager`, even though those classes exist and are used for every other operation on the same entities.
- Three different mechanisms exist for "a student fills in a configurable form": the general Dynamic Forms engine directly, the Online Form/Survey self-service wrapper, and the legacy hard-coded "Form A/B/C" pattern — a rebuild should consolidate to one.
- `eCustomDataPurposeCode` hard-codes three Vets-specific values into a supposedly generic Custom Forms enum, confirming the "generic" engine was in practice purpose-built for one consumer.
- Status fields (`eOnlineFormStatusType`/`eSurveyStatusType`) have no enforced transitions — staff can jump a submission to any status from any other, unlike the Accommodation-request status machine (M04).
- `UnApproveFormApproval` removes the supervisor's signature but was not observed to reset `CurrentState`, which — if accurate — would leave a form showing `Approved` with no valid signature backing it; flagged for human verification before treating as a confirmed bug.
- Dead retry/authoring surfaces mirror a pattern seen across multiple modules (M03's `ILegacyActionPlan`, M04's missing-instructor-email retry, this module's Custom Forms authoring and Workflows) — fully implemented WCF operations with a generated client-proxy stack but no real caller.
- The live database resolves old Open question 3's table/view confusion but surfaces a new one: 5 of 7 bare `per*data` names `DynamicFieldDAO` references don't exist live at all (only their `*2`-suffixed counterparts do) — if the C# genuinely queries the bare names, those existence checks are silently broken today.
- PerStudent dynamic-form edit history is split across three uncoordinated archive-table generations, and the one confirmed reporting view (`perstudentarchivedata2`) reads the stale, not the newest/largest, generation.
- Row counts show most non-core dynamic-form-type postfixes carry zero live data at this institution (`Anonymous`, `PerWaitingList`, `PerAltFormat`, `PerCase`, `PerJustAppointment`, `Survey`, `Hide`/`Hide2`, the "pie" postfix); only `PerStudent`, `PerAppointment`, `Accommodation`, `PerDate`, and `PerInstructor` show real production usage.

## Actors and workflows summary

### M09

(a) Actors:
- Staff — the only actor with code paths that reach any feature in this module: configures own alert-trigger rules, sends/receives staff instant messages and file attachments, creates/owns/shares personal or student-linked to-do tasks.
- Student — plausible intended actor for appointment-reminder self-service opt-out and as the subject of alert-trigger checks, but no student-portal code path reaching any M09 operation was found.
- Instructor — the sole named actor in the unimplemented in-app `Notifications` feature's three real values (new LOA available, exam waiting for info/copy).
- System/job — the `AppointmentsReminderTimer` (polls for due reminders), the Hangfire `ClockWorkServerEmailReminderJob` (generic, likely the real mechanism behind "reminder emails"), and whatever missing server component would bridge the timer into an actual `IMessaging` push.

(b) Workflows:
- Alert-trigger evaluation (intended; no confirmed caller) — staff screen calls `CheckForTriggerAlerts`, which loads the user's rules and dispatches per-type functions, ending in a grouped result set; no UI caller found.
- Appointment-reminder round trip (reconstructed from both ends; middle missing) — an appointment booking should create a reminder row, the timer polls and raises an in-process event, which should become an `InstantMessage` push to the desktop client's reminder queue; the translation step doesn't exist.
- Staff instant messaging (send side confirmed client+contract only; no server implementation) — a staff client calls `SendMessage`, which should map to a `DropBox_IM` row and route to the recipient via `IMessagingCallback`; no server-side `IMessaging` implementation exists to do this.

### M10

(a) Actors:
- System (the sync engine itself) — the only actor with a concrete code path; runs slow sync, fast sync, conflict resolution, and duplicate-mapping find/merge once configured, with no human interaction.
- Admin — configures the module entirely through system Settings (credentials, roster, on/off, schedule, skip-filters) via the generic settings editor; no dedicated setup screen was found.
- Staff or student end user — has no actor role in the traced code; a person's calendar is synced only because an admin listed their id against an external mailbox username.

(b) Workflows:
- Slow sync (full reconciliation, run per date-chunk) — license check, load external and ClockWork appointments for every roster user, resolve mappings, diff and queue create/update/delete actions, execute, log, move to next chunk.
- Fast sync (incremental, Exchange only) — support/license checks, validate sync users, load delta changes from both sides since saved state tokens, pre-process common changes (recency wins), queue and execute actions, save new state tokens.
- Duplicate-mapping find and merge (administrative tooling, no caller found) — group mappings by shared external/ClockWork id with count > 1, load both sides, either report proposed actions or execute cancel/delete on the extras.

### M11

(a) Actors:
- Student — sees own course list (current/past terms), which accommodation letters are issued, and which registered courses remain eligible for self-registration/test/exam booking right now.
- Instructor (primary or secondary) — sees taught courses and registered students; access gated by a per-course permission bitmask, not simply "is assigned."
- Alternate contact — a non-instructor contact attached to a course who can be granted the same permission bitmask as an instructor.
- Accessibility-office staff/admin — maintains the academic-term calendar, subjects, manual course/instructor/alt-contact edits, data-sync exemptions, and manual registration changes.
- System/job (data sync) — the actual source of truth for course/section/instructor/registration rows in normal operation (M19); this module's business rules exist largely to protect records from being overwritten by the next sync pass.

(b) Workflows:
- Session/term resolution used everywhere else in Clockwork — any module needing "this term's courses" resolves the current Session/AcademicTerm, then passes the resulting start/end dates into course/registration queries.
- Student "can I still act on this course" gate (self-reg letter request / test booking / exam booking) — checks today against course end date + a per-purpose extension-days setting, then removes courses blocked by a `CantBookOnline` special accommodation.
- Instructor/alt-contact course visibility — `dbo.InstructorAllowed`/`dbo.AltContactAllowed` SQL functions gate whether a course appears in the person's list based on the `ePermissionForCourse` bitmask (though the instructor-side bitmask check is now live-disabled, see Business rule 12).
- Merging duplicate students (cross-ref M01) — course registrations are reconciled (not concatenated) per precedence rules when two student person records are merged.

### M12

(a) Actors:
- Instructor — identified by `LookupInstructorDTO.InstructorId`, drawn from the course catalog (M11), not the core People/Membership model.
- Alternate contact — a secondary, per-course delegate with its own identity and independent per-course permission-level flags.
- Student — never logs into this portal, but is the subject of everything the instructor sees (roster, letters, exam-request submissions).
- Accessibility-office staff — not a direct actor in the UI, but the implicit recipient of every notification email this module sends, and the actor who proctors the exam the instructor uploads a file for (M08).
- System — no scheduled job or background process specific to this module was found.

(b) Workflows:
- Instructor uploads an exam/test file and it becomes available for proctoring — choose/confirm course and date/time, load/confirm the class-test definition, render per-institution dynamic fields, stage the file (visible=0), optional acknowledgement, submit (update exam row, flip file visible, mark delivered online, save dynamic data, send notification email(s)), staff later proctor via M08 screens.
- Instructor is prompted about a student's accommodation letter and acknowledges it — pick course then student's letter, check course-end+grace window, view the letter (PDF or HTML), if not yet acknowledged show the "I agree" checkbox, submitting stamps `DateLetterReturned` and emails the student.

### M13

(a) Actors:
- Student (notetakee) — requests/receives lecture notes for a course where they can't take their own notes.
- Notetaker — a separate identity (a `serviceproviders` row, not `PersonId`-based), created through its own signup flow and login.
- Student (tutee) — searches for and books appointments with a tutor using the ordinary `PersonId`.
- Tutor — an ordinary Clockwork person record distinguished by `CoreGroup=Tutors`/group membership 5.
- Accessibility-office staff — implicitly the recipient of signup/can't-find-tutor notification emails; no dedicated staff-facing approval or roster-management screen was found.
- System/job — no scheduled job specific to this module's live features was found; the one deletion-cleanup operation that exists has no confirmed scheduler wiring.

(b) Workflows:
- Becoming a notetaker and getting matched to a notetakee — signup wizard pulls SIS/course data, creates the legacy-table account and course-interest rows, emails staff/notetaker, student either chooses or is assigned a notetaker (institution-toggle dependent), notetaker uploads notes, notetakee downloads them (download logged).
- Student searches for and books a tutoring appointment — course-scoped search falling back to keyword search, booking runs through the shared M05 student-booking rule engine, with an optional "can't find a tutor/availability" staff-notification path.

### M14

(a) Actors:
- Student — searches the alt-format catalog, submits requests for course materials in an accessible format, uploads proof-of-purchase receipts when required, downloads completed files; gated behind four stacked MVC authorization filters.
- Accessibility-office staff ("in-house" producer) — implied owner of job/request approval, status changes, and proof-of-purchase decisions; no screen was found for any of it.
- Alternate-format volunteer — a Staff-type person record tagged "MediaVolunteer," assigned to media jobs and logging working hours.
- Vendor/publisher contact — address-book-style records, not system users, referenced by a job or catalog entry.
- Inventory admin — a per-user flag or general ClockWork admin; can see/manage every catalog, product, category, and catalog.
- Inventory user (non-admin staff) — restricted to catalogs listed in their own allowed-catalog-ids setting; no UI caller found for this role either.
- Borrower — any `PersonBase` (student or staff) a product can be loaned to; the entity model places no restriction on who can borrow.
- System/job — no scheduled job specific to either sub-domain was found, despite DAO-level support for overdue-loan and job-due-date queries.

(b) Workflows:
- Alternative-format request → delivery pipeline — student browses/searches (local catalog, Google Books, or School Book Provider report), builds a cart, submits a request, staff (no UI found) create/assign/track a media job through to completion, proof-of-purchase gate resolves next status, student is notified and downloads the file.
- Equipment loan and return — staff/inventory user picks product(s) (availability must be checked by the caller, no server enforcement), creates one loan-group transaction covering N products, writes an audit snapshot and an async case-management point-of-contact entry, later returns the loan via a dedicated archive-then-delete procedure with its own snapshot/point-of-contact entry.

### M15

(a) Actors:
- Veteran student — works through the 7-step task checklist (term, register, chapter, benefit form, agreement, counselor review, admin review); separately submits/reviews "change in benefit" requests.
- Benefit counselor / Administrator — two sequential staff reviewers of a submitted package; neither is a distinct permission/role value anywhere — "review" is just two more Dynamic Forms controls on an unfound staff screen.
- System/data-sync — `register.aspx` pre-fills a new veteran's name/student number/email from the SIS feed via a staff-configured Report and the Data-Sync preview API before creating their account.
- Dashboard/Cards system (M01/M22) — loads a "VetsApplicationsStudent" card for every logged-in student, wired to the unreached `Vets` model so it always has nothing to show.

(b) Workflows:
- Live system — student journey end to end: module gate check, register if not already authenticated (SIS preview + account creation + data sync + confirmation email), pick/confirm term, select VA chapter, complete benefit-request form, consent to agreement (locks the checklist), benefit counselor then administrator set status fields on an unfound staff screen, student sees the decision, can submit and review change-in-benefit requests.
- Unreached rewrite (Model B) — the wizard it would drive if anything called it: create a Vets benefit application (no caller found), load with step-gating, save chapter/registration/benefit-application/agreement data via CustomDataManager, reach a Status step whose fields (FinalStatus/Screener/Certifier/CurrentProgressStep) are never written by any method found.

### M16

(a) Actors:
- Staff/admin ("form designer") — builds/maintains dynamic-form screens and controls (WinForms `ScreenEditor`), defines Online Forms/Surveys, triages their submission queues, and approves/rejects trainee session notes for a narrow supervision use case.
- Trainee (counsellor-in-training) — writes session notes on a gated dynamic screen, signs and submits for supervisor approval, can be sent back for revision and re-submit.
- Supervisor — reviews a trainee's submitted notes, approves (with signature), sends back, or un-approves.
- Student (logged in) — fills in a login-required Online Form or Survey from their own session; views own past submissions and status.
- Anonymous public visitor — can fill in and submit a no-login Online Form or Survey with no ClockWork account, gated only by an optional CAPTCHA.
- System/report engine — reads dynamic-forms data in bulk for reporting (M18) and batch operations (accommodation-letter batch run, staff drop-list reassignment at scale).
- Vets module (consumer, M15) — the only confirmed real-world caller of the Custom Forms data-capture engine, calling it directly in-process rather than through its own WCF service.

(b) Workflows:
- Staff defines a Survey/Online Form and its backing screen — create the `DynamicForm`+fields on a new screen number, wrap it with title/wizard-mode/login-requirement/active-window/templates, form becomes listed to visitors.
- Public submission → staff triage (identical for Online Form and Survey) — availability-reason gate, optional login/one-submission-only check, render via `DynamicScreenLayout`, raw-SQL insert of the submission row, save dynamic field data, optional confirmation emails, staff load/filter the queue (gated by a per-staff allow-list) and update status/note.
- Session-notes form approval (no confirmed UI entry point found) — trainee writes notes and creates/optionally signs a `FormApprovalForAppointment`, supervisor approves (with signature)/sends back/un-approves, trainee updates and re-submits on send-back.
