# Screen inventory (Phase 5)

Every page, control, controller action, and staff-client screen found in the decompiled source, with its
module, the role(s) that reach it, the feature IDs it most plausibly implements, and a layout note. This is
assembled mechanically from each module file's own "UI entry points" section (written during Phase 2 and
refined during Phase 4) — see `FeatureMap/modules/Mxx-*.md` for the full evidence trail behind each row.

**Methodology and limits:** the decompiled web project (`ClockWorkWeb/`) contains only `.cs` code-behind and
MVC controllers — the `.aspx`/`.cshtml` markup and JavaScript are not in the DLLs. **Every screen's visual
layout is therefore `[NEEDS-HUMAN]`** regardless of how confidently its behaviour is documented; this is
called out per-row only where it carries additional information (e.g. "no UI caller found", "desktop client
not in decompile"). Rows with no concrete page/control (e.g. "no UI entry point found anywhere") are included
deliberately — a confirmed *absence* of a screen is itself a finding for Phase 6 verification and the
rebuild-scope draft, not a gap in this inventory.

Feature ID cross-references were made by matching each UI entry point against the feature(s) it most
plausibly implements, per the owning module's own Features table. Where no specific ID could be determined
confidently, the cell reads "—".

Total: 235 screen/entry-point rows across 23 modules (M01: 7, M02: 3, M03: 11, M04: 6, M05: 11, M06: 8, M07:
11, M08: 17, M09: 4, M10: 1, M11: 9, M12: 21, M13: 29, M14: 9, M15: 13, M16: 13, M17: 10, M18: 4, M19: 5,
M20: 4, M21: 7, M22: 5, M23: 1).

## M01 — People, accounts and identity

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `ClockWorkLoginControl.cs` (user control, ~15 area login.aspx hosts) | all web roles | CW-M01-001,002,003,004,005,006,007,008,014,015 | Shared login form, dispatches to multi-provider/staff-only auth | Layout [NEEDS-HUMAN] |
| `custom/login/LoginS.cs` (logins.aspx) | all web roles | CW-M01-010,011,012,013 | SSO-return landing page; silent login + routing | Layout [NEEDS-HUMAN] |
| `user/misc/LoginSelect.cs` | all web roles | — | "Choose which login" chooser page | Layout [NEEDS-HUMAN] |
| `user/misc/LoginPG.cs` | all web roles | CW-M01-006 | PortalGuard SAML relay page | Layout [NEEDS-HUMAN] |
| `Controllers/AccountController.cs` (MVC) | all web roles | CW-M01-012,017 | Login/LogOff MVC actions | Layout [NEEDS-HUMAN] |
| *(no web/WinForms UI found)* — `IAdminPeople`/`IAdminGroup` | admin | CW-M01-030,037,038,039 | Person-by-username lookup, group/container CRUD, membership mgmt | no UI caller found |
| `ClockWorkAPI/ClockWorkLoginDialog(PasswordChange).cs`, `InputPassword.cs` (called from `Authorization.cs`/`ConnectionBaseInfo.cs`) | staff/admin | CW-M01-018,019,023 | Desktop login, "login as" (Ctrl/Shift at login, admin-gated), self-service password change | Layout [NEEDS-HUMAN] (WinForms designer not reviewed) — real, fully-wired dialogs sitting in `ClockWorkAPI` itself; only the top-level host `.exe` project is missing, not this UI code |
| *(no UI caller found anywhere)* | admin | CW-M01-022 | Admin resets another user's password (`ChangeUserPasswordByAdmin`) | no UI caller found |

## M02 — Permissions and user settings

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| Desktop WinForms admin tool | admin | CW-M02-005,006,007,010,011 | The only place per-person/group/everyone permission/setting grants are edited | Layout [NEEDS-HUMAN]; .exe project absent from decompile |
| `ClockWorkWeb/admin/settings/*` | admin | — | Belongs to M22's `AppSetting` system, not this module | Layout [NEEDS-HUMAN] |
| *(no screen — consumed invisibly as a gate)* | system | CW-M02-017 | REST authorization / button-visibility gating | not a presented screen |

## M03 — Intake, cases and student files

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/Intake/user_Intake_register.cs` (register.aspx) | public/prospective student | CW-M03-001,002,011 | Public intake self-registration form | Layout [NEEDS-HUMAN] |
| `user/Intake/{Default,IntakeMaster,IntakeMaster_noMenu,Login,msg,NotAllowed,thankyou}.cs` | public/prospective student | — | Supporting pages for intake area (landing/layout/SSO relay/messages) | Layout [NEEDS-HUMAN] |
| *(no staff UI found for intake queue processing)* | staff | CW-M03-006,007,008,009,010 | Pending-intake queue/status/conversion operations | no UI caller found |
| `DynamicScreens/.../CaseDetail.cs` | staff (desktop) | CW-M03-012,013 | Create/edit case + client/respondent list (raw ADO, bypasses `ICases`) | Layout [NEEDS-HUMAN] (WinForms designer not reviewed) |
| `DynamicScreens/.../CaseNewClient.cs` | staff (desktop) | CW-M03-013,014 | Add client/respondent picker with cross-case warning | Layout [NEEDS-HUMAN] |
| `DynamicScreens/.../PMTable.cs` | staff (desktop) | CW-M03-012 | Hosts/launches `CaseDetail` from a dynamic screen | Layout [NEEDS-HUMAN] |
| *(no web UI found for `ICases`)* | staff (intended) | CW-M03-018 | Full WCF+REST+client-manager stack, no caller found | no UI caller found |
| `user/student/files.cs` (files.aspx) | student | CW-M03-026 | List/download own student files by category | Layout [NEEDS-HUMAN] |
| `user/student/filesupload.cs` (filesupload.ashx) | student | CW-M03-025 | AJAX file-upload handler | no markup (handler, not a page) |
| `user/student/filesfeed.cs` | student | CW-M03-026 | Supporting feed/listing endpoint for files page | Layout [NEEDS-HUMAN] |
| *(no staff UI found for student-files review queue)* | staff | CW-M03-027,028 | Load/update student-files queue items | no UI caller found |
| `Areas/AlternateFormat/Controllers/StudentConfidentialityAgreementController.cs` | student | CW-M03-021,022,023 | Shows/records confidentiality-agreement signature (Alt Format only) | Layout [NEEDS-HUMAN] |
| `user/student/ReqForm.cs` (ReqForm.aspx) | student | CW-M03-029,031 | Required Session Form interstitial | Layout [NEEDS-HUMAN] |
| *(no admin UI found for RequiredSessionForm config / staff drop-list reassignment)* | admin | CW-M03-030,032 | Settings/DAO operations with no located screen | no UI caller found |

## M04 — Accommodations and requests

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/SelfRegC/courses.aspx` | Student | CW-M04-005,006,013 | Lists registered courses + accommodations + request status | Layout [NEEDS-HUMAN] |
| `user/SelfRegC/request.aspx` | Student | CW-M04-020,029,030 | Hosts self-reg checklist/submission form | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestGroup` | Student | CW-M04-020,026,029 | Core self-reg widget: 3-choice radio, checklist, agreement, submit | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestCoursesList` | Student | CW-M04-005,006 | Telerik grid of courses + status + "Request" action | Layout [NEEDS-HUMAN] |
| `Areas/Loa/Controllers/LoaLogicController` | Instructor/external recipient | CW-M04-024,027 | Hashed-link letter viewer/downloader, no normal login | Layout [NEEDS-HUMAN] |
| `Areas/ExternalAccess/Controllers/ExtAccommodationSingleLetterController` | External party | CW-M04-028 | Single `Index()` action, empty view-model — purpose unconfirmed | Layout [NEEDS-HUMAN] |
| *(staff approval/worklist screen for `PendingWaitingForStaff`)* | Staff | CW-M04-017,018 | Approve/deny/worklist for accommodation requests | not found in decompile; no UI caller found |

## M05 — Appointments core

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `ctrls/Staff/Calendar/CtrlStaffCalendar` | Staff | CW-M05-001,002,005,008,010 | Main staff calendar (Telerik `RadScheduler`) | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlAppointmentEdit` | Staff | CW-M05-002,003,015,022,023 | Appointment edit panel/dialog launched from calendar | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlStaffCalendarListView` | Staff | CW-M05-026,027,028 | List-view alternative to the calendar grid | Layout [NEEDS-HUMAN] |
| `staff/schedule/StaffCalendar`, `StaffCalendarList` | Staff | CW-M05-008,026 | Page hosts for the two calendar/list controls | Layout [NEEDS-HUMAN] |
| `ctrls/Common/CtrlCalendarSingleDayNavigator` | Staff | — | Shared day-navigation widget | Layout [NEEDS-HUMAN] |
| `user/appt/user_appt_book` | Student | CW-M05-044,045 | Self-service booking landing page (channel/slot picker) | Layout [NEEDS-HUMAN] |
| `user/appt/bookfrm` | Student | CW-M05-046,047 | Booking confirmation form | Layout [NEEDS-HUMAN] |
| `user/appt/avfeed` | Student | CW-M05-045 | Feed endpoint supporting booking calendar widget | [NEEDS-HUMAN] (not opened in depth) |
| `user/appt/user_appt_bookList` | Student | CW-M05-046 | List-style alternative to the calendar picker | [NEEDS-HUMAN] (not opened in depth) |
| `ctrls/MyUpcomingAppointmentsControl`, `user/misc/user_misc_MyUpcomingAppointments` | Student, Staff | CW-M05-052,053 | "My upcoming appointments" widget/page, waitlist self-remove | Layout [NEEDS-HUMAN] |
| *(no dedicated point-of-contact entry page found)* | Staff | CW-M05-033,035,036 | POC created from appointment-edit surface or email-drag flow | [NEEDS-HUMAN] no standalone page located |

## M06 — Availability, rooms and resources

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/TutoringTutors/user_TutoringTutors_availability` | Tutor | CW-M06-001,002 | Add v1 availability windows for upcoming dates | Layout [NEEDS-HUMAN] |
| `user/TutoringTutors/user_TutoringTutors_availabilityRemove` | Tutor | CW-M06-003,004,005 | Remove/clear v1 availability windows | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutor/CtrlSelectedAvailabilityTimeEdit` | Tutor | CW-M06-001,003 | Edit a single selected availability window | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutor/CtrlTutorCalendar`, `CtrlTutorListCalendar` | Tutor | CW-M06-006,007 | Calendar/list combining v1 availability with booked appointments | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutee/ScheduleAppointmentWizard/.../CtrlAvailabil` | Tutee/Student | CW-M06-008 | Shows a chosen tutor's unbooked v1 availability | Layout [NEEDS-HUMAN] |
| `user/TutoringStudents/user_TutoringStudents_book` | Student | CW-M06-008 | Lists unbooked availability across candidate tutors to pick a slot | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` (v2 angle) | Staff | CW-M06-015 | General staff scheduling grid; no v2 `Availability2*` reference found | Layout [NEEDS-HUMAN]; [NEEDS-HUMAN] re v2 consumer |
| *(none found — seating chart)* | Staff | CW-M06-019,020 | No web page references `LoadAllSeats`/`SeatCollection`/`Forest*` | no UI caller found |

## M07 — Workshops

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/workshop2/Default.aspx` | Student | — | Portal landing/welcome page | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshops.aspx` | Student | CW-M07-023 | Live list of bookable sessions with seat counts | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshopbook.aspx` | Student | CW-M07-024 | Booking form / confirmation (raw-SQL attendee insert) | Layout [NEEDS-HUMAN] |
| `user/workshop2/MyUpcomingAppts.aspx` | Student | CW-M07-026 | Upcoming bookings (reuses M05's shared control) | Layout [NEEDS-HUMAN] |
| `user/workshop2/Newuser.aspx` | Prospective student | CW-M07-025 | Self-register a new (non-ClockWork) student account | Layout [NEEDS-HUMAN] |
| `user/workshop2/login.aspx` | Student | — | Area-specific login (exempted from normal auth wall) | Layout [NEEDS-HUMAN] |
| `user/workshop2/SubmitComment.aspx` | Student | CW-M07-027 | General comment/question form (shared control) | Layout [NEEDS-HUMAN] |
| `user/workshop2/thankyou.aspx` / `Message.aspx` | Student | — | Static confirmation / parameterized message page | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshopattendance.aspx`, `workshopapply.aspx`, `workshoppost.aspx` | Facilitator/Student | CW-M07-028 | Attendance/apply/post-survey — all three unreachable (redirect bug) | Layout [NEEDS-HUMAN]; dead code |
| `user/workshop2/Workshop2.Master` | — | — | Area master page: module-enabled check, license check, menu | Layout [NEEDS-HUMAN] |
| `ClockWorkAPI/Workshops.cs` + `IWorkshopDefinition`/`IWorkshopAppointment` WCF stack | Staff (WinForms, inferred) | CW-M07-001..022 | "Path A" management surface — no caller found inside `ClockWorkWeb` | no caller found inside ClockWorkWeb; desktop client not in decompile |

## M08 — Test/exam booking and proctoring

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/test/user_test_Default.aspx.cs` | Student | — | Test-booking area landing page | Layout [NEEDS-HUMAN] |
| `user/test/user_test_login.aspx.cs` | Student | — | Dedicated login gate for the test-booking area | Layout [NEEDS-HUMAN] |
| `user/test/user_test_book.aspx.cs` | Student | CW-M08-008,009,041 | Midterm-test self-service booking wizard | Layout [NEEDS-HUMAN] |
| `user/test/user_test_bookexam.aspx.cs`, `bookexam2.aspx.cs` | Student | CW-M08-042 | Final-exam self-service booking wizard (two variants) | Layout [NEEDS-HUMAN] |
| `user/test/user_test_bookexams.aspx.cs` | Student | CW-M08-042 | Plural variant — bulk/multiple-exam booking entry | Layout [NEEDS-HUMAN] |
| `user/test/user_test_AccommodationsLetter(s).aspx.cs` | Student | CW-M08-044 | View/print accommodation letter from the booking area | Layout [NEEDS-HUMAN] |
| `user/test/user_test_Thankyou.aspx.cs`, `ThankyouExam.aspx.cs`, `ThankyouExam2.aspx.cs` | Student | — | Wizard completion/confirmation pages | Layout [NEEDS-HUMAN] |
| `user/test/user_test_Message.aspx.cs` | Student | — | Generic message/error display page | Layout [NEEDS-HUMAN] |
| `user/test/CourseRegistrationWrapper.cs` | Student | — | Display wrapper around a course registration (cross-ref M11) | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_ExamUpload.aspx.cs` | Instructor | CW-M08-025,045 | Midterm exam-upload flow incl. acknowledgement gate | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_ExamUploadComplete(2).aspx.cs` | Instructor | CW-M08-045 | Upload confirmation pages | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_FinalExamUpload.aspx.cs`, `FinalExamUploadChooseCourse.cs` | Instructor | CW-M08-045 | Final-exam upload flow + course picker | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_UploadedExams.aspx.cs` | Instructor | CW-M08-046 | List of previously uploaded exam files | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorExamUpload.cs` | Instructor | CW-M08-045 | Reusable exam-upload control (Telerik `RadAsyncUpload`) | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorTestExamDynamicFormData.cs` | Instructor | CW-M08-019 | Renders per-test DynamicForms-driven extra fields | Layout [NEEDS-HUMAN] |
| `user/instructor/StudentInTestWrapper.cs` | Instructor | — | Display wrapper listing a student's test/exam info | Layout [NEEDS-HUMAN] |
| Staff exam-management grids (Bookings/Calendar/ClassTestDefinitions/UnbookedStudents) | Staff | CW-M08-031,032,033,034,035,036 | Staff grid screens for bookings/class tests/unbooked worklists | no caller found anywhere; desktop client not in decompile |

## M09 — Reminders, notifications and alerts

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `Common.Core/Startup/ClockWorkClientStartupManager.cs` (desktop-client login handshake) | Staff | CW-M09-010 | Reads alert-trigger state at desktop-client login to set two DTO flags on the startup response | Layout [NEEDS-HUMAN]; desktop client .exe host project not in decompile |
| `Common.Core/Cards/CardManager.cs` Notifications dashboard-card loader | Staff (all) | CW-M09-020 | Would load an in-app "Notifications" dashboard card; loader class `CardLoaderNotifications` does not exist | Layout [NEEDS-HUMAN]; no UI caller found; card load silently fails every page load |
| Student-record alerts panel (implied desktop-client screen) | Staff | CW-M09-003..009 | Would show alert-trigger evaluation results when opening a student record | Layout [NEEDS-HUMAN]; no UI caller found anywhere; desktop client not in decompile |
| Appointment-reminder pop-up/toast + staff IM/chat window + personal task list (implied desktop-client screens) | Staff | CW-M09-017,021-027,030-040 | Would surface reminders, let staff IM/chat, manage personal to-do tasks | Layout [NEEDS-HUMAN]; no UI caller found anywhere; desktop client not in decompile |

## M10 — Calendar sync

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `ClockWorkWeb/admin/settings/admin_settings_Default.cs` (+`admin_settings_AppSettingsMaster.cs`), generic settings editor filtered to `CLOCKWORKAPPOINTMENTSYNC` group | Admin | CW-M10-018,024 | Configure calendar-sync credentials, sync roster, schedule, and skip-filters via the generic settings editor | Layout [NEEDS-HUMAN]; no dedicated calendar-sync screen found anywhere (web, WinForms, `ClockWorkController`, `ClockWorkWebAPI`); sync engine itself has zero exposure surface of any kind |

## M11 — Courses, terms and registrations

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `ClockWorkWeb/ctrls/Courses/ctrls_Courses_CtrlCurrentCourseChooser` | Student-context widget | CW-M11-034 | Dropdown of a student's registered courses for the current session, drives other screens | Layout [NEEDS-HUMAN] |
| `ClockWorkWeb/ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | Staff/Instructor widget | CW-M11-021,022 | Course picker scoped by minimum `ePermissionForCourse`, manual "add course" fallback | Layout [NEEDS-HUMAN] |
| `ClockWorkWeb/user/SelfRegC/user_SelfRegC_courses` | Student | CW-M11-044 | Self-registration landing page: term chooser + course-request grid | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.AccommodationsRequest/Controls/CtrlAccommodationRequestCoursesList` | Student | CW-M11-038,044 | Grid of student's courses with per-course "can request now" gating | Layout [NEEDS-HUMAN] |
| `ClockWorkWeb/user/instructor/user_instructor_courses` | Instructor (M12) | CW-M11-021 | Instructor's own course grid (RadGrid), term chooser, per-row commands | Layout [NEEDS-HUMAN] |
| `ClockWorkWeb/user/instructor/user_instructor_icourse` | Instructor (M12) | — | Single-course instructor detail page | Layout [NEEDS-HUMAN]; not opened in depth |
| `Common.UI.Web.Instructors/CtrlCourseChooser`, `CtrlInstructorCourseList`, `CtrlStudentsInCourse` | Instructor (M12) | — | Unimplemented `WebControl` stubs — superseded by `ClockWorkWeb/ctrls/Instructor` | Dead scaffold, no layout to confirm |
| `ClockWorkWeb/user/NotetakingStudents/.../courses`, `user/NotetakingNotetakers/.../AddCourse` | Student/Notetaker (M13) | — | Course pickers reused by the notetaking workflow (`AddCourse` is on the notetaker side, not under `NotetakingStudents`) | Layout [NEEDS-HUMAN]; M13 scope |
| `ClockWorkWeb/user/TutoringStudents/CourseReg`, `user/test/CourseRegistrationWrapper` | Student (M13/M08) | — | Course pickers reused by tutoring/test-booking | Layout [NEEDS-HUMAN]; M13/M08 scope |

## M12 — Instructor portal

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `DefaultAuth.aspx`/`default.aspx` | Instructor, Alt contact | CW-M12-025 | Landing/help page; welcome message; redirects stray students home | Layout [NEEDS-HUMAN] |
| `Login.aspx` | Instructor | CW-M12-001 | Instructor-skinned login form (shared `ClockWorkLoginControl`) | Layout [NEEDS-HUMAN] |
| `ChangePwd.aspx` | Instructor | CW-M12-006 | Legacy self-service password change against `userinstructor.password` | Layout [NEEDS-HUMAN] |
| `courses.aspx` | Instructor, Alt contact | CW-M12-007 | List of own courses for the selected term; links to letters/tests per course | Layout [NEEDS-HUMAN] |
| `icourse.aspx` | Instructor | — | Older single-radio-button course picker, earlier path to `iletter.aspx` | Layout [NEEDS-HUMAN]; may be dead/orphaned markup |
| `istudent.aspx` | Instructor, Alt contact | CW-M12-008 | Students in one course with a viewable accommodation letter | Layout [NEEDS-HUMAN] |
| `iletter.aspx` | Instructor, Alt contact | CW-M12-009 | View/download one student's accommodation letter (PDF) | Layout [NEEDS-HUMAN] |
| `ilettercontent.aspx` | Instructor, Alt contact | CW-M12-010 | Same letter, rendered inline as HTML instead of a PDF download | Layout [NEEDS-HUMAN] |
| `letters.aspx` | Instructor, Alt contact | CW-M12-012 | All letters across all own courses for a term, in one grid | Layout [NEEDS-HUMAN] |
| `ExamUpload.aspx` | Instructor, Alt contact | CW-M12-014..018 | Wizard: create/edit a class test's date/time/info and upload its file | Layout [NEEDS-HUMAN] |
| `FinalExamUploadChooseCourse.aspx` | Instructor, Alt contact | CW-M12-022 | Course picker entry point into the final-exam "request mode" flow | Layout [NEEDS-HUMAN] |
| `FinalExamUpload.aspx` | Instructor, Alt contact | CW-M12-021,023,024 | Final-exam request-mode wizard: ranked date/time grid, student list, confirmation, file upload | Layout [NEEDS-HUMAN] |
| `UploadedExams.aspx` | Instructor, Alt contact | CW-M12-019 | List of class tests for a course with upload/edit status | Layout [NEEDS-HUMAN] |
| `ExamUploadComplete.aspx`/`ExamUploadComplete2.aspx` | Instructor, Alt contact | — | Post-submit thank-you page | Layout [NEEDS-HUMAN] |
| `Message.aspx` | Instructor | CW-M12-026 | Generic error/not-allowed message page | Layout [NEEDS-HUMAN] |
| `ThankYou.aspx` | Instructor | — | Generic thank-you page | Layout [NEEDS-HUMAN] |
| `InstructorMaster.master`/`InstructorMaster_noMenu.master` | — | CW-M12-004,005 | Shared chrome: menu, module-license check, pilot-restriction check, banner message | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | — | CW-M12-013 | Reusable course dropdown, permission-level-filtered | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/ctrls_Instructor_CtrlInstructorConfirmViewedLetter` | — | CW-M12-011 | Reusable "I agree" letter-acknowledgement control | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorExamUpload`, `CtrlInstructorTestExamDynamicFormData`, `FinalExamUploadRequestsMode/*` | — | CW-M12-017..019,021,023,024 | Reusable upload/dynamic-field/final-exam-wizard controls | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.Instructors.Controls.*` (11 classes) | — | — | Dead scaffold — not used by any page above | No layout to confirm; abandoned control-library project |

## M13 — Service providers (notetakers, tutors, interpreters)

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/NotetakingNotetakers/Login.aspx`, `profile.aspx`, `Default.aspx`, `help.aspx`, `err.aspx` | Notetaker | — | Login, profile edit, landing, help, generic error page | Layout [NEEDS-HUMAN] |
| `NotetakerApp.aspx`/`NotetakerAppNew.aspx` | Notetaker | CW-M13-007,001 | Returning-notetaker course list / new-notetaker signup wizard | Layout [NEEDS-HUMAN] |
| `AddCourse.aspx` | Notetaker | CW-M13-003 | Register interest in an additional course | Layout [NEEDS-HUMAN] |
| `DontRequireNotetaker.aspx`/`NotetakerBecomeUnavailable.aspx` (notetaker) | Notetaker | CW-M13-004 | Drop a course / mark self unavailable | Layout [NEEDS-HUMAN] |
| `NotesNotetaker.aspx` | Notetaker | CW-M13-005 | Upload/manage lecture notes for a course | Layout [NEEDS-HUMAN] |
| `SampleNotesNotetaker.aspx` | Notetaker | CW-M13-006 | Upload sample notes | Layout [NEEDS-HUMAN] |
| `Notetakingb.aspx`/`NotetakingB_nomenu.aspx`, `notetakererrcreate.aspx`, `SubmitComment.aspx` (notetaker) | Notetaker | — | Section master/landing, account-creation error page, feedback form | Layout [NEEDS-HUMAN] |
| `AdminTest.aspx` | Staff (admin) | CW-M13-016 | DataSync diagnostic tool, not an approval screen | Layout [NEEDS-HUMAN] |
| `user/NotetakingStudents/Login.aspx`, `Default.aspx`, `help.aspx`, `courses.aspx` | Student | CW-M13-009 | Login, landing, help, per-course notetaker status list | Layout [NEEDS-HUMAN] |
| `ChooseNotetaker.aspx` | Student | CW-M13-010,011 | Pick a notetaker from the potential list | Layout [NEEDS-HUMAN] |
| `notesStudent.aspx`, `DownloadHistory.aspx` | Student | CW-M13-013 | Download lecture notes; download history | Layout [NEEDS-HUMAN] |
| `NotetakerInfo.aspx` | Student | — | View assigned notetaker's info (subject to anonymization setting) | Layout [NEEDS-HUMAN] |
| `SampleNotesStudent.aspx` | Student | CW-M13-006 | View a notetaker's sample notes before choosing them | Layout [NEEDS-HUMAN] |
| `DontRequireNotetaker.aspx` (student), `SubmitComment.aspx` (student) | Student | — | "I don't need a notetaker"; feedback form | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.Notetaking.Controls.*` (9 classes), `Common.UI.Web.Interpreters` | — | — | Dead scaffold; empty interpreter project | No layout to confirm; abandoned/empty projects |
| `user/TutoringStudents/Login.aspx`, `Default.aspx`, `Help.aspx`, `TutoringStudents.aspx`(`_nomenu`) | Student | — | Login, landing, help, section master | Layout [NEEDS-HUMAN] |
| `TutoringStudents.aspx` search area / `ctrls/Tutoring/CtrlChooseCourseOrTutor` | Student | CW-M13-017 | Search for a tutor | Layout [NEEDS-HUMAN] |
| `MyTutors.aspx`, `TutorProfile.aspx` | Student | CW-M13-018 | "My tutors" list; view a tutor's profile before booking | Layout [NEEDS-HUMAN] |
| `book.aspx`, `Calendar.aspx`, `ConfirmBooking.aspx`, `TutorCalendarConfirmBooking.aspx` + `ScheduleAppointmentWizard/*` | Student | CW-M13-019 | Booking wizard | Layout [NEEDS-HUMAN] |
| `agreement.aspx` (tutee), `SubmitComment.aspx` (tutee) | Student | CW-M13-020 | Tutee confidentiality agreement; feedback form | Layout [NEEDS-HUMAN] |
| `user/TutoringTutors/Login.aspx`, `Default.aspx`, `WaitForApproval.aspx` | Tutor | — | Login, landing, pending-approval holding page | Layout [NEEDS-HUMAN] |
| `registration.aspx`/`app.aspx` | Tutor | CW-M13-022 | New tutor registration / application | Layout [NEEDS-HUMAN] |
| `agreement.aspx` (tutor), `bio.aspx` | Tutor | CW-M13-020,024 | Tutor confidentiality agreement; bio/profile edit | Layout [NEEDS-HUMAN] |
| `availability.aspx`, `availabilityEdit.aspx`, `availabilityRemove.aspx` + `CtrlSelectedAvailabilityTime{Edit,View}` | Tutor | CW-M13-023 | Availability management | Layout [NEEDS-HUMAN] |
| `TutorCalendar.aspx`, `TutorCalendarList.aspx` + `CtrlTutor{Calendar,ListCalendar}` | Tutor | CW-M13-025 | Own appointment calendar | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutor/CtrlTutorMenu`, `TutorMenuItem.cs`, shared feedback controls | Tutor/Student | — | Shared navigation chrome; shared feedback-form controls | Layout [NEEDS-HUMAN] |
| `user/appt/TutorSchedule_Default/ConfirmBooking/Message/MyUpcomingAppts/NewUser/TutorMaster`, `user/test/TutorSchedule_MyUpcomingAppts2` | Student, Tutor | — | Older/parallel tutoring-appointment area, not traced in depth | Layout [NEEDS-HUMAN]; confirm whether still live or superseded |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` | Staff | — | Staff calendar control that also resolves tutor appointments (shared with M05/M06) | Layout [NEEDS-HUMAN] |
| (non-UI backing classes) `ClockWorkAPI/ServiceProviders/*`, `ClockWorkController/ServiceProvider.cs`, `ClockWorkWebAPI/ClockWorkAPIReplacement/ServiceProvider.cs` | — | CW-M13-031 | Backing classes for the generic service-provider concept; only `ClockWorkController.ServiceProvider` confirmed called | Not a UI entry point; no layout |

## M14 — Alternative format and inventory

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `AlternateFormatHomeController` | Student | CW-M14-013,015 | Landing/welcome page (`[AllowAnonymous]`, settings-driven text) | Layout [NEEDS-HUMAN] |
| `StudentConfidentialityAgreementController` | Student | CW-M14-013 | Display + record signature of the module confidentiality agreement; gate for everything below | Layout [NEEDS-HUMAN] |
| `StudentRequestsController` | Student | CW-M14-001,002,006,009,010,012 | New request by course/search, create-new-catalog-content form, request list, proof-of-purchase upload | Layout [NEEDS-HUMAN] |
| `PendingRequestsCartController` | Student | CW-M14-008 | Session cart: view/add/submit/clear pending request lines before checkout | Layout [NEEDS-HUMAN] |
| `StudentFilesController` | Student | CW-M14-012,026 | "My Files" — paginated, term-filtered list of completed/downloadable files | Layout [NEEDS-HUMAN] |
| `MediaContentController` | Student | CW-M14-027 | Single action: streams a content item's thumbnail image | Layout [NEEDS-HUMAN] |
| `MessageHandlerController` | Student | CW-M14-013,014,015 | Terminal redirect targets for the four gate-failure cases | Layout [NEEDS-HUMAN] |
| (no staff-facing screen) Alt-format staff job/volunteer/vendor/publisher/catalog screens | Staff | CW-M14-016 to CW-M14-025 | Would manage media jobs, volunteers, vendors, publishers | **No UI caller found anywhere** (web, WinForms, DynamicScreens); layout moot |
| (no UI entry point) Inventory catalog/product/loan/reservation screens | Inventory admin, inventory user, staff | CW-M14-029 to CW-M14-044 | Would manage catalogs/categories/products/loans/reservations | **No UI entry point of any kind was found** in `ClockWorkWeb`, WinForms (`ClockWorkAPI`/`DynamicScreens`), or `ReportFunctions`; full 3-mode client-manager stack implemented with no caller |

## M15 — Veterans

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/vet/vet.master`/`vet_noMenu.master` | Student | CW-M15-001 | Veterans-section master pages; enforce module-enabled + licensing gate | Layout [NEEDS-HUMAN] (ASPX/Telerik config not in decompile) |
| `user/vet/Default.aspx` | Student | CW-M15-002,003 | Landing page hosting `CtrlTaskCheckList`; redirects to login if not authenticated | Layout [NEEDS-HUMAN] |
| `user/vet/Login.aspx` | Student | CW-M15-012 | Veterans-skinned login page, exempted from the global auth filter | Layout [NEEDS-HUMAN] |
| `user/vet/register.aspx` | Student | CW-M15-004 | New-veteran account creation | Layout [NEEDS-HUMAN] |
| `user/vet/ben.aspx` | Student | CW-M15-006 | Benefit-request form | Layout [NEEDS-HUMAN] |
| `user/vet/agreement.aspx` | Student | CW-M15-007 | Agreement/consent form | Layout [NEEDS-HUMAN] |
| `user/vet/benchange.aspx` | Student | CW-M15-010 | Change-in-benefit request | Layout [NEEDS-HUMAN] |
| `user/vet/err.aspx` | Student | CW-M15-012 | Generic error display | Layout [NEEDS-HUMAN] |
| `ctrls/vet/CtrlVetChangeInRequestSummary` | Student | CW-M15-011 | Past change-in-benefit submissions grid | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.Veterans.Controls.CtrlTaskCheckList` | Student | CW-M15-002 | The 7-step wizard/checklist itself, hosted on `Default.aspx` | Layout [NEEDS-HUMAN] |
| Benefit-counselor/administrator review screen | Benefit counselor, Administrator | CW-M15-008,009 | Would let staff set counselor/admin status + note fields | **Not found anywhere in this decompile** |
| Vets (model B) application wizard UI | — | CW-M15-013 to CW-M15-020 | Would drive the unreached rewrite's wizard | **Not found anywhere**; model B has no UI, no live backing tables either |
| Vets chapter-catalog admin UI | Staff/admin (intended) | CW-M15-017 | Would manage VA chapter catalog | **Not found anywhere**; even if found, WCF contract exposes only reads |

## M16 — Forms, surveys and workflows

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `DynamicScreens/ScreenEditor` (+`AdminTools/*Editor`) | Staff/admin (WinForms) | CW-M16-001,002,027 | Design/edit dynamic-form screens and controls | Layout [NEEDS-HUMAN]; WinForms designer layout not in decompiled DLLs |
| `ClockWorkWebAPIWeb/DynamicScreenLayout.cs` | — | CW-M16-003,004,019,023 | Shared rendering/save engine called by both self-service pages; not a page itself | Not a UI page; no layout |
| `Common.UI.Web.DynamicControls.Controls.Ctrl{CheckBox,DatePicker,DropList,FileChooser,Label,Panel,RadioGroup,TextBox}` | — | CW-M16-002 | Field-level web renderers per `eControlCode` | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.DynamicForms.CtrlPerStudentData` | — | CW-M16-003,004 | Composite control assembling a full PerStudent form from field-level controls | Layout [NEEDS-HUMAN] |
| `user/Forms/Form.aspx` | Anonymous or Student | CW-M16-019 | Public/self-service Online Form submission | Layout [NEEDS-HUMAN] |
| `user/Forms/FormList.aspx`/`FormListFeed.aspx` | Student | CW-M16-018 | Lists available Online Forms | Layout [NEEDS-HUMAN] |
| `user/Forms/OnlineFormNotAvailable.aspx` | Anonymous or Student | CW-M16-019 | Unavailability message page | Layout [NEEDS-HUMAN] |
| `user/Forms/FormA.aspx`/`FormB.aspx`/`FormC.aspx` | Student | CW-M16-021 | Legacy fixed per-student forms | Layout [NEEDS-HUMAN] |
| `user/survey/survey.aspx`, `SurveyNotAvailable.aspx` | Anonymous or Student | CW-M16-023 | Public/self-service Survey submission + unavailability page | Layout [NEEDS-HUMAN] |
| Staff Online Form/Survey queue triage screen | Staff | CW-M16-020,024 | Would let staff load/filter/update submission status+note | **Not found** as a distinct page; operations confirmed but no caller page located |
| Session-notes form-approval UI (trainee sign/supervisor approve) | Trainee, Supervisor | CW-M16-012 | Would let a trainee sign/submit and a supervisor approve/send-back session notes | **Not found anywhere** |
| Custom Forms designer (form/field/list-item authoring) | Staff/admin (intended) | CW-M16-015,016 | Would author Custom Forms' XML-document form/field/list-item definitions | **Not found anywhere** |

## M17 — Documents, templates and email

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/instructor/iletter.aspx`/`ilettercontent.aspx` | Instructor | CW-M17-007,014 | View/download a student's current accommodation letter for a course | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorConfirmViewedLetter` | Instructor | CW-M17-016 | Confirm having reviewed/received the letter | Layout [NEEDS-HUMAN] |
| `user/test/AccommodationsLetter.aspx`/`AccommodationsLetters.aspx` | Student | CW-M17-014 | View/download own accommodation letter(s) | Layout [NEEDS-HUMAN] |
| `user/misc/StudentLetters.aspx` | Student/Staff (unconfirmed) | — | A letters list/landing page distinct from the two above | Layout [NEEDS-HUMAN]; relationship unresolved [NEEDS-HUMAN] |
| `Areas/Loa/Controllers/LoaLogicController` (`DownloadLetter`/`DownloadLetters`) | Student, Instructor (unauthenticated, hashed link) | CW-M17-015 | External-access letter download without a normal login | Layout [NEEDS-HUMAN] |
| `user/Forms/Form.cs`, `user/survey/survey.cs` (confirmation email) | System (M16) | CW-M17-030 | Load a confirmation-email template by id and send it after form/survey submission | Layout [NEEDS-HUMAN] |
| `DynamicScreens/Controls/CtrlLinkLabel` | Staff (WinForms) | CW-M17-030 | A dynamic-screen control that downloads a template's attached document file | Layout [NEEDS-HUMAN] |
| (no UI found) `ITemplate` write operations | — | CW-M17-028 | No confirmed UI caller anywhere for creating/editing/deleting a template or group | no UI caller found anywhere [NEEDS-HUMAN] |
| (no UI found) email-history viewing; `AccommodationBatchLetterEmailsManager.SendLetters` | — | CW-M17-026,024 | No confirmed UI/API caller reads `emailhistory`; no confirmed caller of the batch-expiry mailer at all | no UI caller found anywhere [NEEDS-HUMAN] |
| `ReportFunctions.BatchEmailDialog`/`ReportFunctionParameterControl_BatchEmail3` | Staff | CW-M17-023 (cross-ref CW-M18-009) | Old desktop reporting tool's batch-email configuration screen | Layout [NEEDS-HUMAN]; desktop client not fully in decompile |

## M18 — Reports engine and extensibility

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `ReportFunctions/{BatchEmailDialog,BatchEmailOptions,InputList,VariablesInput,StringEdit,MialingLabels}.cs` | Staff | CW-M18-019 | WinForms staff report-builder/runner dialogs | Layout [NEEDS-HUMAN] |
| `ReportFunctions/TechnoProReports.cs` | Staff | CW-M18-019 | Glue class bridging the WinForms tool to the modern engine via a missing client-manager assembly pair | Layout [NEEDS-HUMAN]; desktop client assembly not present in decompile |
| `admin/settings/admin_settings_report.aspx` | Staff/admin | CW-M18-018 | The one confirmed web UI for running a report ad hoc (re-auth gated), renders results in a Telerik RadGrid | Layout [NEEDS-HUMAN] |
| (no UI found) student-facing report execution | — | — | No other `ClockWorkWeb` page references the Reports domain; other modules consume reports in-process, server-side | no UI caller found anywhere |

## M19 — Data sync and integration

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `user/Intake/user_Intake_register.cs`, `user/vet/user_vet_register.cs`, `user/workshop2/user_workshop2_Newuser.cs`, `user/TutoringTutors/user_TutoringTutors_registration.cs`, `user/appt/user_TutorSchedule_NewUser.cs` | Student | CW-M19-004 | Student self-registration pages that each trigger an on-demand full data sync | Layout [NEEDS-HUMAN] |
| `admin/settings/admin_settings_InstallCheck.aspx` | Staff/admin | CW-M19-013 | Install-health diagnostic page including a "notetaker data sync test" button | Layout [NEEDS-HUMAN] |
| `user/NotetakingNotetakers/{AddCourse,AdminTest,NotetakerAppNew}.cs` | Staff (M13 Notetaking) | CW-M19-013 | Notetaking pages consuming `IDataSync`'s notetaker-preview operations | Layout [NEEDS-HUMAN] |
| (no UI found) `IDataMigration`/`MergeDuplicateCoursesManager`/`IUnivDataAccess`/`ILegacyDynamicData`/`ILegacyWebSettings`/`ClockWorkBridge` | — | CW-M19-022/023/024/025-033/034-039/040-043 | No UI entry point of any kind found for any operation of these mechanisms | no UI caller found anywhere [NEEDS-HUMAN] |
| (no dedicated UI) `DataSyncInfo` report-id settings and sync-tuning settings | Staff (inferred) | — | Presumably editable through the generic settings administration screen (M02) | Layout [NEEDS-HUMAN]; no dedicated settings UI found |

## M20 — Jobs and scheduling engine

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| (no screen found) `ClockWorkServerJob` administration | IT/admin staff (intended) | CW-M20-001-012 | Full client-side WCF/REST plumbing exists but no caller/screen was found anywhere | Layout [NEEDS-HUMAN]; desktop client not present in decompile |
| `ClockWorkAPI.ClockWorkDailyJob.CreateDailyJob` (minimal plumbing) | IT/admin staff (intended) | CW-M20-020 | Static helper that inserts a `windowstaskjob` row; not part of any identifiable Form | Layout [NEEDS-HUMAN] |
| (no UI found) any `ClockWorkWeb` page for Jobs | — | — | This module has no web-portal surface whatsoever; exclusively an IT/ops-facing capability by design | no UI caller found anywhere |
| (external, not in decompile) Windows Scheduled Task invoking `RunDailyJob` | External OS-level actor | CW-M20-021 | Would invoke `ClockWorkDailyJob.RunDailyJob(groupId)` once a day | trigger executable/installer artifact not present in decompile [NEEDS-HUMAN] |

## M21 — Audit, snapshots and data lifecycle

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| (no UI found) `ClockWorkAudit` (run-everything or single-check) | System/Staff (intended) | CW-M21-001,002 | Run system self-diagnostic checks | no UI caller found anywhere [NEEDS-HUMAN] |
| (no UI found) `General`/`ModificationHistoryItem` | — | CW-M21-015,017 | No UI surface for the one entity (`VetsBenefitApplication`) that carries this metadata | no UI caller found anywhere |
| (no UI found) Snapshot export/restore (both mechanisms) | Admin/DBA (intended) | CW-M21-018,019,020 | Config/reference-data export-to-file and restore-from-file | no UI caller found anywhere [NEEDS-HUMAN] |
| (no UI found) `MarkedForDeletion` (all operations) | Staff (intended) | CW-M21-021-029 | No WCF contract exists for this domain at all, so no client could call it regardless | no UI caller found anywhere (also no WCF layer) |
| (implicit, via M05 screens) `AppointmentLog` write side | System (fired implicitly) | CW-M21-031-034 | Triggered automatically by appointment create/update/cancel/delete screens | cross-ref M05 for the actual screens |
| `ClockWorkAPI.HistoryLog` (WinForms, desktop) | Staff (desktop, intended) | CW-M21-035 | Presumably wired to a "view appointment history" button on a desktop appointment dialog | Layout [NEEDS-HUMAN]; desktop dialog code outside decompile |
| (no UI found) `Legacy`/`LegacyStudentNote` | — | CW-M21-037 | Part of M19's legacy dynamic-data admin tooling | no UI caller found anywhere; cross-ref M19 |

## M22 — Platform and administration

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| `admin/settings/admin_settings_InstallCheck.aspx` | Admin/IT (local-machine only, `Request.IsLocal` gated) | CW-M22-017 | DB connectivity/decrypt smoke test, test email send, test log entry/error, web.config encrypt/decrypt, ad hoc LDAP test, notetaker data-sync lookup | Layout [NEEDS-HUMAN] |
| `admin/settings/admin_settings_update.aspx` | Admin | CW-M22-018 | Independently re-authenticates; clears all server/web/Setting-catalog caches | Layout [NEEDS-HUMAN] |
| `admin/settings/admin_settings_report.aspx` | Admin | CW-M22-019 | A second independent re-auth (raw SQL against `userinfo`/`peoplegroups`); runs any report id with free-text parameters | Layout [NEEDS-HUMAN] |
| `admin/settings/admin_settings_Default.aspx` | Admin | — | Thin landing page (one hyperlink field, no logic beyond that) | Layout [NEEDS-HUMAN] |
| (no web UI found) Setting/AppSetting catalog editing, license import, server connection info, update scheduling | Admin (intended, presumed WinForms) | CW-M22-009,029,001,025/026 | Presumed WinForms-desktop-only admin screens | desktop client/`Common.UI.WinForms`/`Common.UI.Admin.WinForms` not present in decompile [NEEDS-HUMAN] |

## M23 — Billing/Invoicing

| Screen/Page/Control | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|
| (no UI found) Billing/Invoicing — entire module | — | — | No WinForms screen, no web page/control, no report dialog references any Invoicing type anywhere | no UI caller found anywhere; module unimplemented at every layer (code, WCF, UI, and live DB schema) |
