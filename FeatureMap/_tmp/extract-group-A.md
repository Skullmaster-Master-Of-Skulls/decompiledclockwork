# Extract Group A (M01-M08) — Screen inventory, Feature catalog, Pain points, Actors/Workflows

Source modules: M01-people-accounts-identity, M02-permissions-settings, M03-intake-cases-files,
M04-accommodations-requests, M05-appointments-core, M06-availability-rooms-resources, M07-workshops,
M08-test-exam-booking. Evidence tags (`[CODE]`/`[INFERRED]`/`[NEEDS-HUMAN]`) preserved from source files.

## Screen inventory rows

| Screen/Page/Control | Module | Role | Feature ID(s) | Purpose | Layout note |
|---|---|---|---|---|---|
| `ClockWorkLoginControl.cs` (user control, ~15 area login.aspx hosts) | M01 | all web roles | CW-M01-001,002,003,004,005,006,007,008,014,015 | Shared login form, dispatches to multi-provider/staff-only auth | Layout [NEEDS-HUMAN] |
| `custom/login/LoginS.cs` (logins.aspx) | M01 | all web roles | CW-M01-010,011,012,013 | SSO-return landing page; silent login + routing | Layout [NEEDS-HUMAN] |
| `user/misc/LoginSelect.cs` | M01 | all web roles | — | "Choose which login" chooser page | Layout [NEEDS-HUMAN] |
| `user/misc/LoginPG.cs` | M01 | all web roles | CW-M01-006 | PortalGuard SAML relay page | Layout [NEEDS-HUMAN] |
| `Controllers/AccountController.cs` (MVC) | M01 | all web roles | CW-M01-012,017 | Login/LogOff MVC actions | Layout [NEEDS-HUMAN] |
| *(no web/WinForms UI found)* — `IAdminPeople`/`IAdminGroup` | M01 | admin | CW-M01-030,037,038,039 | Person-by-username lookup, group/container CRUD, membership mgmt | no UI caller found |
| *(desktop client, host project not in decompile)* | M01 | staff/admin | CW-M01-018,019,022,023 | Desktop login, "login as", admin/self password reset | desktop client not in decompile |
| Desktop WinForms admin tool | M02 | admin | CW-M02-005,006,007,010,011 | The only place per-person/group/everyone permission/setting grants are edited | Layout [NEEDS-HUMAN]; .exe project absent from decompile |
| `ClockWorkWeb/admin/settings/*` | M02 | admin | — | Belongs to M22's `AppSetting` system, not this module | Layout [NEEDS-HUMAN] |
| *(no screen — consumed invisibly as a gate)* | M02 | system | CW-M02-017 | REST authorization / button-visibility gating | not a presented screen |
| `user/Intake/user_Intake_register.cs` (register.aspx) | M03 | public/prospective student | CW-M03-001,002,011 | Public intake self-registration form | Layout [NEEDS-HUMAN] |
| `user/Intake/{Default,IntakeMaster,IntakeMaster_noMenu,Login,msg,NotAllowed,thankyou}.cs` | M03 | public/prospective student | — | Supporting pages for intake area (landing/layout/SSO relay/messages) | Layout [NEEDS-HUMAN] |
| *(no staff UI found for intake queue processing)* | M03 | staff | CW-M03-006,007,008,009,010 | Pending-intake queue/status/conversion operations | no UI caller found |
| `DynamicScreens/.../CaseDetail.cs` | M03 | staff (desktop) | CW-M03-012,013 | Create/edit case + client/respondent list (raw ADO, bypasses `ICases`) | Layout [NEEDS-HUMAN] (WinForms designer not reviewed) |
| `DynamicScreens/.../CaseNewClient.cs` | M03 | staff (desktop) | CW-M03-013,014 | Add client/respondent picker with cross-case warning | Layout [NEEDS-HUMAN] |
| `DynamicScreens/.../PMTable.cs` | M03 | staff (desktop) | CW-M03-012 | Hosts/launches `CaseDetail` from a dynamic screen | Layout [NEEDS-HUMAN] |
| *(no web UI found for `ICases`)* | M03 | staff (intended) | CW-M03-018 | Full WCF+REST+client-manager stack, no caller found | no UI caller found |
| `user/student/files.cs` (files.aspx) | M03 | student | CW-M03-026 | List/download own student files by category | Layout [NEEDS-HUMAN] |
| `user/student/filesupload.cs` (filesupload.ashx) | M03 | student | CW-M03-025 | AJAX file-upload handler | no markup (handler, not a page) |
| `user/student/filesfeed.cs` | M03 | student | CW-M03-026 | Supporting feed/listing endpoint for files page | Layout [NEEDS-HUMAN] |
| *(no staff UI found for student-files review queue)* | M03 | staff | CW-M03-027,028 | Load/update student-files queue items | no UI caller found |
| `Areas/AlternateFormat/Controllers/StudentConfidentialityAgreementController.cs` | M03 | student | CW-M03-021,022,023 | Shows/records confidentiality-agreement signature (Alt Format only) | Layout [NEEDS-HUMAN] |
| `user/student/ReqForm.cs` (ReqForm.aspx) | M03 | student | CW-M03-029,031 | Required Session Form interstitial | Layout [NEEDS-HUMAN] |
| *(no admin UI found for RequiredSessionForm config / staff drop-list reassignment)* | M03 | admin | CW-M03-030,032 | Settings/DAO operations with no located screen | no UI caller found |
| `user/SelfRegC/courses.aspx` | M04 | Student | CW-M04-005,006,013 | Lists registered courses + accommodations + request status | Layout [NEEDS-HUMAN] |
| `user/SelfRegC/request.aspx` | M04 | Student | CW-M04-020,029,030 | Hosts self-reg checklist/submission form | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestGroup` | M04 | Student | CW-M04-020,026,029 | Core self-reg widget: 3-choice radio, checklist, agreement, submit | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestCoursesList` | M04 | Student | CW-M04-005,006 | Telerik grid of courses + status + "Request" action | Layout [NEEDS-HUMAN] |
| `Areas/Loa/Controllers/LoaLogicController` | M04 | Instructor/external recipient | CW-M04-024,027 | Hashed-link letter viewer/downloader, no normal login | Layout [NEEDS-HUMAN] |
| `Areas/ExternalAccess/Controllers/ExtAccommodationSingleLetterController` | M04 | External party | CW-M04-028 | Single `Index()` action, empty view-model — purpose unconfirmed | Layout [NEEDS-HUMAN] |
| *(staff approval/worklist screen for `PendingWaitingForStaff`)* | M04 | Staff | CW-M04-017,018 | Approve/deny/worklist for accommodation requests | not found in decompile; no UI caller found |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` | M05 | Staff | CW-M05-001,002,005,008,010 | Main staff calendar (Telerik `RadScheduler`) | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlAppointmentEdit` | M05 | Staff | CW-M05-002,003,015,022,023 | Appointment edit panel/dialog launched from calendar | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlStaffCalendarListView` | M05 | Staff | CW-M05-026,027,028 | List-view alternative to the calendar grid | Layout [NEEDS-HUMAN] |
| `staff/schedule/StaffCalendar`, `StaffCalendarList` | M05 | Staff | CW-M05-008,026 | Page hosts for the two calendar/list controls | Layout [NEEDS-HUMAN] |
| `ctrls/Common/CtrlCalendarSingleDayNavigator` | M05 | Staff | — | Shared day-navigation widget | Layout [NEEDS-HUMAN] |
| `user/appt/user_appt_book` | M05 | Student | CW-M05-044,045 | Self-service booking landing page (channel/slot picker) | Layout [NEEDS-HUMAN] |
| `user/appt/bookfrm` | M05 | Student | CW-M05-046,047 | Booking confirmation form | Layout [NEEDS-HUMAN] |
| `user/appt/avfeed` | M05 | Student | CW-M05-045 | Feed endpoint supporting booking calendar widget | [NEEDS-HUMAN] (not opened in depth) |
| `user/appt/user_appt_bookList` | M05 | Student | CW-M05-046 | List-style alternative to the calendar picker | [NEEDS-HUMAN] (not opened in depth) |
| `ctrls/MyUpcomingAppointmentsControl`, `user/misc/user_misc_MyUpcomingAppointments` | M05 | Student, Staff | CW-M05-052,053 | "My upcoming appointments" widget/page, waitlist self-remove | Layout [NEEDS-HUMAN] |
| `ctrls/appt/CtrlAppointmentMultiChooser` | M05 | Staff | — | Multi-select appointment picker control | Layout [NEEDS-HUMAN] |
| `ctrls/ctrls_AppointmentNotes` | M05 | Staff | CW-M05-015 | Appointment notes/memo control | Layout [NEEDS-HUMAN] |
| `Common.UI.Web.Appointments/Controls/CtrlAppointmentCalendar`, `CtrlUpcomingAppointments` | M05 | Staff/Student | — | Reusable calendar/upcoming-appointments controls | Layout [NEEDS-HUMAN] |
| *(no dedicated point-of-contact entry page found)* | M05 | Staff | CW-M05-033,035,036 | POC created from appointment-edit surface or email-drag flow | [NEEDS-HUMAN] no standalone page located |
| `user/TutoringTutors/user_TutoringTutors_availability` | M06 | Tutor | CW-M06-001,002 | Add v1 availability windows for upcoming dates | Layout [NEEDS-HUMAN] |
| `user/TutoringTutors/user_TutoringTutors_availabilityRemove` | M06 | Tutor | CW-M06-003,004,005 | Remove/clear v1 availability windows | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutor/CtrlSelectedAvailabilityTimeEdit` | M06 | Tutor | CW-M06-001,003 | Edit a single selected availability window | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutor/CtrlTutorCalendar`, `CtrlTutorListCalendar` | M06 | Tutor | CW-M06-006,007 | Calendar/list combining v1 availability with booked appointments | Layout [NEEDS-HUMAN] |
| `ctrls/Tutoring/Tutee/ScheduleAppointmentWizard/.../CtrlAvailabil` | M06 | Tutee/Student | CW-M06-008 | Shows a chosen tutor's unbooked v1 availability | Layout [NEEDS-HUMAN] |
| `user/TutoringStudents/user_TutoringStudents_book` | M06 | Student | CW-M06-008 | Lists unbooked availability across candidate tutors to pick a slot | Layout [NEEDS-HUMAN] |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` (v2 angle) | M06 | Staff | CW-M06-015 | General staff scheduling grid; no v2 `Availability2*` reference found | Layout [NEEDS-HUMAN]; [NEEDS-HUMAN] re v2 consumer |
| *(none found — seating chart)* | M06 | Staff | CW-M06-019,020 | No web page references `LoadAllSeats`/`SeatCollection`/`Forest*` | no UI caller found |
| `user/workshop2/Default.aspx` | M07 | Student | — | Portal landing/welcome page | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshops.aspx` | M07 | Student | CW-M07-023 | Live list of bookable sessions with seat counts | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshopbook.aspx` | M07 | Student | CW-M07-024 | Booking form / confirmation (raw-SQL attendee insert) | Layout [NEEDS-HUMAN] |
| `user/workshop2/MyUpcomingAppts.aspx` | M07 | Student | CW-M07-026 | Upcoming bookings (reuses M05's shared control) | Layout [NEEDS-HUMAN] |
| `user/workshop2/Newuser.aspx` | M07 | Prospective student | CW-M07-025 | Self-register a new (non-ClockWork) student account | Layout [NEEDS-HUMAN] |
| `user/workshop2/login.aspx` | M07 | Student | — | Area-specific login (exempted from normal auth wall) | Layout [NEEDS-HUMAN] |
| `user/workshop2/SubmitComment.aspx` | M07 | Student | CW-M07-027 | General comment/question form (shared control) | Layout [NEEDS-HUMAN] |
| `user/workshop2/thankyou.aspx` / `Message.aspx` | M07 | Student | — | Static confirmation / parameterized message page | Layout [NEEDS-HUMAN] |
| `user/workshop2/workshopattendance.aspx`, `workshopapply.aspx`, `workshoppost.aspx` | M07 | Facilitator/Student | CW-M07-028 | Attendance/apply/post-survey — all three unreachable (redirect bug) | Layout [NEEDS-HUMAN]; dead code |
| `user/workshop2/Workshop2.Master` | M07 | — | — | Area master page: module-enabled check, license check, menu | Layout [NEEDS-HUMAN] |
| `ClockWorkAPI/Workshops.cs` | M07 | Staff (WinForms) | CW-M07-014 (related) | Static helper supporting a desktop "find orphan workshop types" screen | [NEEDS-HUMAN]; desktop client not in decompile |
| `IWorkshopDefinition`/`IWorkshopAppointment` WCF + client-manager proxies | M07 | Staff (WinForms desktop, inferred) | CW-M07-001..022 | "Path A" management surface — no caller found inside `ClockWorkWeb` | no caller found inside ClockWorkWeb; desktop client not in decompile |
| `user/test/user_test_Default.aspx.cs` | M08 | Student | — | Test-booking area landing page | Layout [NEEDS-HUMAN] |
| `user/test/user_test_login.aspx.cs` | M08 | Student | — | Dedicated login gate for the test-booking area | Layout [NEEDS-HUMAN] |
| `user/test/user_test_book.aspx.cs` | M08 | Student | CW-M08-008,009,041 | Midterm-test self-service booking wizard | Layout [NEEDS-HUMAN] |
| `user/test/user_test_bookexam.aspx.cs`, `bookexam2.aspx.cs` | M08 | Student | CW-M08-042 | Final-exam self-service booking wizard (two variants) | Layout [NEEDS-HUMAN] |
| `user/test/user_test_bookexams.aspx.cs` | M08 | Student | CW-M08-042 | Plural variant — bulk/multiple-exam booking entry | Layout [NEEDS-HUMAN] |
| `user/test/user_test_AccommodationsLetter(s).aspx.cs` | M08 | Student | CW-M08-044 | View/print accommodation letter from the booking area | Layout [NEEDS-HUMAN] |
| `user/test/user_test_Thankyou.aspx.cs`, `ThankyouExam.aspx.cs`, `ThankyouExam2.aspx.cs` | M08 | Student | — | Wizard completion/confirmation pages | Layout [NEEDS-HUMAN] |
| `user/test/user_test_Message.aspx.cs` | M08 | Student | — | Generic message/error display page | Layout [NEEDS-HUMAN] |
| `user/test/CourseRegistrationWrapper.cs` | M08 | Student | — | Display wrapper around a course registration (cross-ref M11) | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_ExamUpload.aspx.cs` | M08 | Instructor | CW-M08-025,045 | Midterm exam-upload flow incl. acknowledgement gate | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_ExamUploadComplete(2).aspx.cs` | M08 | Instructor | CW-M08-045 | Upload confirmation pages | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_FinalExamUpload.aspx.cs`, `FinalExamUploadChooseCourse.cs` | M08 | Instructor | CW-M08-045 | Final-exam upload flow + course picker | Layout [NEEDS-HUMAN] |
| `user/instructor/user_instructor_UploadedExams.aspx.cs` | M08 | Instructor | CW-M08-046 | List of previously uploaded exam files | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorExamUpload.cs` | M08 | Instructor | CW-M08-045 | Reusable exam-upload control (Telerik `RadAsyncUpload`) | Layout [NEEDS-HUMAN] |
| `ctrls/Instructor/CtrlInstructorTestExamDynamicFormData.cs` | M08 | Instructor | CW-M08-019 | Renders per-test DynamicForms-driven extra fields | Layout [NEEDS-HUMAN] |
| `user/instructor/StudentInTestWrapper.cs` | M08 | Instructor | — | Display wrapper listing a student's test/exam info | Layout [NEEDS-HUMAN] |
| Staff exam-management grids (Bookings/Calendar/ClassTestDefinitions/UnbookedStudents) | M08 | Staff | CW-M08-031,032,033,034,035,036 | Staff grid screens for bookings/class tests/unbooked worklists | no caller found anywhere; desktop client not in decompile |

## Feature catalog rows

| Feature ID | Module | Actor | Description | Evidence tag | Usage signal |
|---|---|---|---|---|---|
| CW-M01-001 | M01 | Student/Staff | Native ClockWork login: username+password checked against `userinfo` via `PasswordHashFactory`. | [CODE] | used lightly |
| CW-M01-002 | M01 | Student/Staff | LDAP/Active Directory login: binds to configured LDAP/AD server, supports double-binding/SSL. | [CODE] | unknown |
| CW-M01-003 | M01 | Student/Staff | CAS 2.0 SSO login: redirects to external CAS server, validates ticket via serviceValidate XML call. | [CODE] | unknown |
| CW-M01-004 | M01 | Student/Staff | Shibboleth login: reads identity from IIS Shibboleth secure server-variable args, no external call. | [CODE] | unknown |
| CW-M01-005 | M01 | Student/Staff | ADFS (SAML2) SSO login via Artifact Binding validation against configured ADFS endpoint/cert. | [CODE] | unknown |
| CW-M01-006 | M01 | Student/Staff | PortalGuard SSO login via SAML AuthRequest/LogoutRequest relayed through LoginPG.aspx. | [CODE] | unknown |
| CW-M01-007 | M01 | Student/Staff | "Portal" hash-token login: external portal signs username+timestamp with shared secret, ClockWork validates hash. | [CODE] | unknown |
| CW-M01-008 | M01 | Student/Staff | "Login via report": a ClockWork report can itself decide authenticated=1/0 and override identity fields. | [CODE] | unknown |
| CW-M01-009 | M01 | Student/Staff | Deprecated custom-login hook; superseded by CW-M01-008. | [CODE] | unused at UVic |
| CW-M01-010 | M01 | System | Multi-provider authentication orchestration: tries enabled providers in OrderId sequence until one succeeds. | [CODE] | used heavily |
| CW-M01-011 | M01 | System | Identity resolution: walks ordered AuthorizationContext to resolve external identity to internal id by username/email/number/custom field. | [CODE] | used heavily |
| CW-M01-012 | M01 | Student/Staff (web) | Web session establishment: stores ClockWorkIdentity in ASP.NET session + mirrors into Identity cookie. | [CODE] | used heavily |
| CW-M01-013 | M01 | Student/Staff (web) | "Login first without credentials": silent auth attempt using only env/server vars before showing login page. | [CODE] | unknown |
| CW-M01-014 | M01 | Student/Staff/Instructor/Notetaker/Tutor/Vet (web) | One shared `ClockWorkLoginControl` embedded by ~15 per-area login.aspx pages. | [CODE] | used heavily |
| CW-M01-015 | M01 | Staff (web) | Dedicated staff-only authentication shortcut, separate from the generic multi-group path. | [CODE] | used lightly |
| CW-M01-016 | M01 | Instructor (web) | On failed instructor login, optional feedback form emails the course + attempted username. | [CODE] | used lightly |
| CW-M01-017 | M01 | Student/Staff (web) | Logout: clears session identity, signs out Identity cookie, optional portal-close JS. | [CODE] | used heavily |
| CW-M01-018 | M01 | Staff (WinForms) | Desktop-client login (native/hash) via `MembershipManager.TryLogon`, issues an AuthenticationSession. | [CODE] | unused at UVic |
| CW-M01-019 | M01 | Admin (WinForms) | "Log in as another user": Role id 10 opens a session as a different named user. | [CODE] | unused at UVic |
| CW-M01-020 | M01 | System | Desktop session idle (8h) / absolute (2d) timeout lifecycle; Authenticate refreshes idle clock. | [CODE] | unused at UVic |
| CW-M01-021 | M01 | System | Concurrent-session/CAL licence enforcement counted by distinct client IP. | [CODE] | unused at UVic |
| CW-M01-022 | M01 | Admin (WinForms) | Admin change-another-user's-password (desktop), gated on Role id 10. | [CODE] | unused at UVic |
| CW-M01-023 | M01 | Staff (WinForms) | Self-service change password (desktop): validates current password, enforces policy. | [CODE] | unused at UVic |
| CW-M01-024 | M01 | Admin/self | Create password/credential, rejects duplicate usernames, enforces password policy. | [CODE] | used lightly |
| CW-M01-025 | M01 | Admin | Update/clear/remove password(s), gated by HasManageUserRoomPermissions. | [CODE] | used lightly |
| CW-M01-026 | M01 | Admin | Force password-change-on-next-login flag; invalidates cached User. | [CODE] | used lightly |
| CW-M01-027 | M01 | Admin | Password expiry date management, read by UserDAO.GetUser to force change if past. | [CODE] | used lightly |
| CW-M01-028 | M01 | System | Configurable password-policy enforcement (min length/char classes), cached 1 hour. | [CODE] | used lightly |
| CW-M01-029 | M01 | Admin | Password-policy administration via misc-setting store, gated on IsAdmin. | [CODE] | used lightly |
| CW-M01-030 | M01 | Admin | Lookup accounts by username, optionally including deactivated accounts. | [CODE] | unknown |
| CW-M01-031 | M01 | System | Login/version tracking: desktop client version, .NET versions, source IP recorded per person. | [CODE] | used lightly |
| CW-M01-032 | M01 | Staff | Create person/user; duplicate student number silently becomes add-to-groups on existing record. | [CODE] | used heavily |
| CW-M01-033 | M01 | Staff | Load/search people by id/student number/username/free-text name search. | [CODE] | used heavily |
| CW-M01-034 | M01 | Staff | Update person: name fields + optional group-membership reconciliation. | [CODE] | used heavily |
| CW-M01-035 | M01 | Staff | Soft delete/reactivate person via people.isactive toggle; list deactivated accounts. | [CODE] | used heavily |
| CW-M01-036 | M01 | Admin | Permanently delete students — hard delete, rolls back entirely on failure. | [CODE] | unknown |
| CW-M01-037 | M01 | Admin | Group CRUD; delete blocked while group still has members. | [CODE] | used heavily |
| CW-M01-038 | M01 | Admin | Group container management & ordering (containers by shared FullDescription). | [CODE] | used lightly |
| CW-M01-039 | M01 | Admin | Group membership management: add/remove members by person id list, member-count delete-guard. | [CODE] | used heavily |
| CW-M01-040 | M01 | Staff | Visibility-scoped people lists computed per caller from SETTING_GroupWith* settings, cached per session. | [CODE] | used heavily |
| CW-M01-041 | M01 | System | Group-by-title lookup (notetaker/tutor rosters) resolving a named group's members. | [CODE] | used heavily |
| CW-M01-042 | M01 | System | Bulk cache warm/seed (MSMQ) — one-way service pre-populating the all-people cache. | [CODE] | unknown |
| CW-M01-043 | M01 | Staff | Staff common info (email/phone/title) load/update. | [CODE] | used heavily |
| CW-M01-044 | M01 | Staff | Staff e-signature storage (per-staff dynamic-form field), counsellors can store on behalf of advisor. | [CODE] | used lightly |
| CW-M01-045 | M01 | Admin | Create/update staff with common info + group, validates required fields. | [CODE] | used heavily |
| CW-M01-046 | M01 | System/Staff | Staff lookup by email/group. | [CODE] | used heavily |
| CW-M01-047 | M01 | Staff | Student common info (counsellor, DOB, gender, email opt-in) load. | [CODE] | unused at UVic |
| CW-M01-048 | M01 | System | Student lookup by email via configured "email field" dynamic control. | [CODE] | unused at UVic |
| CW-M01-049 | M01 | Staff (counsellor) | "My students" (caseload) view: students with appointments/assigned advisor in date range. | [CODE] | used heavily |
| CW-M01-050 | M01 | Staff | Student summary: combined read of common info + appointments. | [CODE] | used heavily |
| CW-M01-051 | M01 | Staff | Active-students report feed via stored proc ActiveStudentPids. | [CODE] | used heavily |
| CW-M01-052 | M01 | System | Student-number lookup; GetTempStudentNumber mints placeholder numbers. | [CODE] | used heavily |
| CW-M01-053 | M01 | Staff/Admin | Duplicate-student detection: exact student-number collisions + name edit-distance candidates. | [CODE] | used lightly |
| CW-M01-054 | M01 | Staff/Admin | Duplicate-student merge preview: side-by-side dynamic-form field diffs. | [CODE] | used lightly |
| CW-M01-055 | M01 | Staff/Admin | Duplicate-student merge execution: merges data/appointments/cases/groups, deletes losing record. | [CODE] | used lightly |
| CW-M01-056 | M01 | Student/Staff | Logged-in user's dashboard cards, reflection-discovered, filtered by core-group. | [CODE] | used heavily |
| CW-M01-057 | M01 | Admin | Configured login method (SSO mode switch), system-wide. | [CODE] | used heavily |
| CW-M02-001 | M02 | System (any user) | Person→group→everyone permission resolution; person-level row takes priority. | [CODE] | used heavily |
| CW-M02-002 | M02 | System | Screen-level view/modify/create permission resolution into per-screen-number allow-lists. | [CODE] | used heavily |
| CW-M02-003 | M02 | Admin | Admin bypass of general permissions — every non-hidden, non-screen permission marked allowed. | [CODE] | used heavily |
| CW-M02-004 | M02 | System | Per-user permission result caching (10 minutes). | [CODE] | used heavily |
| CW-M02-005 | M02 | Admin | Load raw permission grants for a person or group (unresolved, for editing). | [CODE] | used heavily |
| CW-M02-006 | M02 | Admin | Replace all permission grants for a person/group in one transaction. | [CODE] | used heavily |
| CW-M02-007 | M02 | Admin (desktop) | Legacy bulk permission table load (raw DataTables, not UserPermission object model). | [CODE] | used lightly |
| CW-M02-008 | M02 | System | Person→group→everyone old-setting resolution, optionally via DB stored-proc override. | [CODE] | used heavily |
| CW-M02-009 | M02 | System | Typed setting-value accessors with attribute-declared default fallback. | [CODE] | used heavily |
| CW-M02-010 | M02 | Staff/Student (self), Admin (others) | Per-user personal setting get/set; empty/zero value deletes the row. | [CODE] | used heavily |
| CW-M02-011 | M02 | Admin | Group and "everyone" (groupid=-1) setting management. | [CODE] | used lightly |
| CW-M02-012 | M02 | System | Admin-only guard on viewing another person's/group's settings. | [CODE] | used heavily |
| CW-M02-013 | M02 | System | Old-setting cache (30 min) with broad invalidation across 6 related keys. | [CODE] | used heavily |
| CW-M02-014 | M02 | Admin | Cross-user/cross-group settings report for one setting code. | [CODE] | used lightly |
| CW-M02-015 | M02 | Admin (config) | Ribbon/menu button visibility feature-gating via dedicated settings. | [CODE] | used heavily |
| CW-M02-016 | M02 | Admin (config) | Field/control-level UI customization via comma-separated id-list settings. | [CODE] | used heavily |
| CW-M02-017 | M02 | System | REST API authorization built directly on an Old-setting boolean (Inventory handlers). | [CODE] | used heavily |
| CW-M02-018 | M02 | System | System-wide config stored as "everyone" old-settings (SMTP, DB name, server URLs). | [CODE] | used lightly |
| CW-M02-019 | M02 | System | Misc system flag store: one-time migration flags + config pointers. | [CODE] | used lightly |
| CW-M02-020 | M02 | Admin/Staff (desktop) | Legacy bitmask "appointment schedule view" permission cache, unrelated to UserPermissionEnum. | [CODE] | unknown |
| CW-M02-021 | M02 | Desktop client/Web/REST consumer | Three parallel client-access modes (WCF, REST, in-process). | [CODE] | used heavily |
| CW-M02-022 | M02 | Admin (cross-instance config cloning) | Config-snapshot cloning of permission/setting tables (M21 export tool). | [CODE] | unknown |
| CW-M02-023 | M02 | — | "Next-generation" UserSetting data model — no DAO/manager/mapper/WCF exposure anywhere. | [CODE] | unused at UVic |
| CW-M03-001 | M03 | Prospective student | Public intake self-registration form (register.aspx), optional CAPTCHA/SSO-first. | [CODE] | unused at UVic |
| CW-M03-002 | M03 | System | Block re-registration for an existing student number unless setting allows it. | [CODE] | unused at UVic |
| CW-M03-003 | M03 | System | Create pending intake entry + mail-merge confirmation email on submit. | [CODE] | unused at UVic |
| CW-M03-004 | M03 | System | Pre-intake readiness check (ReadyToIntake vs StudentNumberAlreadyExists). | [CODE] | unused at UVic |
| CW-M03-005 | M03 | Staff/System | Multi-department intake routing via XML "department chooser" setting. | [CODE] | unknown |
| CW-M03-006 | M03 | Staff | Staff pending-intake queue; no consuming screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-007 | M03 | Staff | Intake status/note workflow tracking; no consuming screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-008 | M03 | Staff (no UI found) | Convert intake entry into a real student account; creates or merges into existing person. | [CODE] | unused at UVic |
| CW-M03-009 | M03 | Staff (no UI found) | Reject/remove intake entries, marks people_intake rows inactive. | [CODE] | unused at UVic |
| CW-M03-010 | M03 | Staff (no UI found) | Re-sync a converted student's data on demand. | [CODE] | unused at UVic |
| CW-M03-011 | M03 | System | Intake-day shortcut routing to surveys/forms for already-resolved students. | [CODE] | unused at UVic |
| CW-M03-012 | M03 | Staff | Case record creation/editing via desktop CaseDetail, raw ADO bypassing ICases. | [CODE] | unused at UVic |
| CW-M03-013 | M03 | Staff | Case clients/respondents management; at least one client must remain. | [CODE] | unused at UVic |
| CW-M03-014 | M03 | Staff | Cross-case warning when adding a person already in another active case. | [CODE] | unused at UVic |
| CW-M03-015 | M03 | Staff | Case status resolved via LIKE '%status%' caption match on a dynamic control. | [CODE] | unused at UVic |
| CW-M03-016 | M03 | Staff (service layer only) | Case soft delete (infopc.isactive=0); no hard delete exists in service layer. | [CODE] | unused at UVic |
| CW-M03-017 | M03 | Staff/System | Case-linked appointments via apps.caseid column. | [CODE] | unused at UVic |
| CW-M03-018 | M03 | Staff (intended) | Case list/detail via WCF (ICases) — full stack, no UI consumer found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-019 | M03 | System | Case merge on duplicate-student merge: re-points infopcpeople rows. | [CODE] | unused at UVic |
| CW-M03-020 | M03 | — | Action Plan tasks/notes — orphaned, not reachable (empty contract, NotImplementedException client). | [CODE] | unused at UVic |
| CW-M03-021 | M03 | Student | Student confidentiality agreement — sign (per person+module). | [CODE] | unused at UVic |
| CW-M03-022 | M03 | System | Student confidentiality agreement — gate check (MVC AuthorizeAttribute). | [CODE] | unused at UVic |
| CW-M03-023 | M03 | System | Confidentiality agreement text is hard-wired to Alt-Format setting, not truly per-module. | [CODE] | unused at UVic |
| CW-M03-024 | M03 | Admin/System | Student file categories configured via one XML setting, not a table. | [CODE] | used lightly |
| CW-M03-025 | M03 | Student | Student document upload (self-service) via dynamic-file-storage engine. | [CODE] | used lightly |
| CW-M03-026 | M03 | Student | Student document list/download (self-service) by category. | [CODE] | used lightly |
| CW-M03-027 | M03 | Staff | Staff student-files review queue; no staff-facing screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-028 | M03 | System | Student-file status convention: lookup text ending "[closed]" treated as Closed. | [CODE] | used lightly |
| CW-M03-029 | M03 | Student (web) | Required Session Form gate: recurring per-session dynamic-form check, redirects if missing. | [CODE] | unknown |
| CW-M03-030 | M03 | Staff/System | Required Session Form as an Alert Trigger condition, can block booking. | [CODE] | unknown |
| CW-M03-031 | M03 | Student | Required Session Form per-rule completion email. | [CODE] | unknown |
| CW-M03-032 | M03 | Admin | Staff drop-list ("caseload") bulk reassignment; no UI found. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M04-001 | M04 | Student, Staff, System | Load a student's accommodations for a course, or fall back to template. | [CODE] | used heavily |
| CW-M04-002 | M04 | Staff | Load accommodation-value change history for a student+course. | [CODE] | used heavily |
| CW-M04-003 | M04 | Staff, System | Get/compute a student's accommodations expiry date. | [CODE] | used heavily |
| CW-M04-004 | M04 | Staff, System | Batch-load expiry dates for many students in one round trip. | [CODE] | used heavily |
| CW-M04-005 | M04 | Staff, Student (via UI) | Load a student's registered courses joined with resolved accommodations. | [CODE] | used heavily |
| CW-M04-006 | M04 | Staff, Student (via UI) | Load registered courses joined with accommodations AND the self-reg request record. | [CODE] | used heavily |
| CW-M04-007 | M04 | Staff | Clear a student's course (or template) accommodations, archiving before delete. | [CODE] | used heavily |
| CW-M04-008 | M04 | Staff, System | Mark an accommodation letter as issued; stamps courses.dateletterissued + log row. | [CODE] | used heavily |
| CW-M04-009 | M04 | Staff | Merge or replace one person/course's accommodations onto another (student-merge support). | [CODE] | used lightly |
| CW-M04-010 | M04 | Staff, Reports (M18) | Load active students with their template-level accommodations (batch/report query). | [CODE] | used heavily |
| CW-M04-011 | M04 | Staff, System | Find which of a set of courses a student has at least one checked-in accommodation for. | [CODE] | used heavily |
| CW-M04-012 | M04 | Student (self-reg), Staff | Submit/upsert a per-course accommodation request; DateApproved auto-computed. | [CODE] | used heavily |
| CW-M04-013 | M04 | Student, Staff | Load a student's course registrations joined with their request record, by date range. | [CODE] | used heavily |
| CW-M04-014 | M04 | Staff, System | Load a request by id / by student+course / by student+date range. | [CODE] | used heavily |
| CW-M04-015 | M04 | Staff | Update a request's notes/status fields directly. | [CODE] | used heavily |
| CW-M04-016 | M04 | Staff | Soft-delete a request (isactive=0), history/audit remains. | [CODE] | used heavily |
| CW-M04-017 | M04 | Staff | Load requests/course-registrations by status (staff worklist). | [CODE] | unknown |
| CW-M04-018 | M04 | Staff | Approve/deny/re-route a request's status; no UI caller found. | [CODE] | unknown |
| CW-M04-019 | M04 | Staff | Load the full change-history log for a student+course's requests. | [CODE] | used heavily |
| CW-M04-020 | M04 | Student, System | Student self-registration decision engine: auto-approve/send-back/park-pending logic. | [CODE] | used heavily |
| CW-M04-021 | M04 | System | Copy a student's template accommodations onto a specific course on self-reg completion. | [CODE] | used heavily |
| CW-M04-022 | M04 | Instructor | Instructor notification email on auto-approval, with secure letter link. | [CODE] | used heavily |
| CW-M04-023 | M04 | Staff/System (intended) | Retry instructor email for requests parked on missing instructor info; no caller found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M04-024 | M04 | Staff (config), System | Per-institution custom notification/letter-routing rules (SelfRegEmailLogicRule). | [CODE] | unknown |
| CW-M04-025 | M04 | Staff, Advisor | Staff/advisor notification emails, conditional on non-auto-approval or flagged accommodations. | [CODE] | used heavily |
| CW-M04-026 | M04 | Student | Student confirmation email + optional point-of-contact log entry. | [CODE] | used heavily |
| CW-M04-027 | M04 | Instructor/third party, Student | External/hashed-link student-letter download portal without normal login. | [CODE] | unknown |
| CW-M04-028 | M04 | External party | Single external accommodation-letter access page; no business logic found. | [CODE] | unknown |
| CW-M04-029 | M04 | Student (self-service) | Self-reg eligibility gating: course window + expiry + authorization control. | [CODE] | used heavily |
| CW-M04-030 | M04 | Staff (config) | Hidden / auto-approved accommodation controls for the self-reg checklist. | [CODE] | used heavily |
| CW-M04-031 | M04 | Staff/System (M08 boundary) | Per-exam-appointment accommodation selection snapshot (AccommodationsTest). | [CODE] | used heavily |
| CW-M05-001 | M05 | Staff, System | Create an appointment; atomic "ensure not double booked" variant available. | [CODE] | used heavily |
| CW-M05-002 | M05 | Staff | Update an appointment (full field set); pre-logs prior state before commit. | [CODE] | used heavily |
| CW-M05-003 | M05 | Staff | Update specific date/time or a named part of an appointment. | [CODE] | used heavily |
| CW-M05-004 | M05 | Staff | Delete an appointment: hard-deletes and all dependent rows in one call. | [CODE] | used heavily |
| CW-M05-005 | M05 | Staff | Cancel/un-cancel an appointment; workshop special-cased to remove one attendee. | [CODE] | used heavily |
| CW-M05-006 | M05 | Staff | Mark/un-mark an appointment tentative via app-code -1. | [CODE] | used lightly |
| CW-M05-007 | M05 | Staff | Recover a deleted appointment from its archived snapshot. | [CODE] | used lightly |
| CW-M05-008 | M05 | Staff | Load appointments for the calendar grid, with privacy redaction. | [CODE] | used heavily |
| CW-M05-009 | M05 | Staff | Load appointment(s) with explicit permission-restriction codes instead of silent redaction. | [CODE] | used heavily |
| CW-M05-010 | M05 | Staff | Merge the calendar with availability, holidays and course timetables. | [CODE] | used heavily |
| CW-M05-011 | M05 | Staff | Free-time search across one or more people, slot-stepped, capped at 100,000 iterations. | [CODE] | used heavily |
| CW-M05-012 | M05 | Staff, System (M10) | Load basic appointment info by user and date range (sync job feed). | [CODE] | used heavily |
| CW-M05-013 | M05 | System (M10) | Track an appointment's external id (Exchange/Google event id storage field). | [CODE] | used lightly |
| CW-M05-014 | M05 | Staff/Admin | Count appointments by type / bulk-retype all appointments of one type. | [CODE] | used lightly |
| CW-M05-015 | M05 | Staff | Insert/update an appointment memo, logged separately. | [CODE] | used heavily |
| CW-M05-016 | M05 | Staff, booking rules | Count non-cancelled appointments / consecutive no-shows for a person. | [CODE] | used heavily |
| CW-M05-017 | M05 | Staff | Load every uncancelled booked slot for a set of people over N days. | [CODE] | used heavily |
| CW-M05-018 | M05 | Staff | Load every distinct person a student has had at least one appointment with. | [CODE] | used lightly |
| CW-M05-019 | M05 | System/Staff (M01) | Merge appointments when two student records are merged. | [CODE] | used lightly |
| CW-M05-020 | M05 | Staff/Admin | Maintain appointment types and type groups, cached 3 hours. | [CODE] | used heavily |
| CW-M05-021 | M05 | Staff | Compute which appointment types a given user is allowed to see. | [CODE] | used heavily |
| CW-M05-022 | M05 | Staff/Admin | Maintain rooms, cancel reasons/groups, icons, show-time-as colours. | [CODE] | used heavily |
| CW-M05-023 | M05 | Staff | Assign/remove a room on an appointment, logged as Room modification. | [CODE] | used heavily |
| CW-M05-024 | M05 | System (internal) | Refresh the "fast load" appointment cache tables on semester-boundary cutoff. | [CODE]/[NEEDS-HUMAN] | used heavily |
| CW-M05-025 | M05 | Staff/Admin, System | Maintain and load statutory holidays; one-time legacy-schedule migration path. | [CODE] | used heavily |
| CW-M05-026 | M05 | Staff | Create/update/cancel/un-cancel/delete a List-view appointment (same table as calendar). | [CODE] | used heavily |
| CW-M05-027 | M05 | Staff | Mark in/no-show/confirmed on the grid, packed into attendee MiscCode. | [CODE] | used heavily |
| CW-M05-028 | M05 | Staff | Free-time search (grid variant), simpler than the recurring-aware calendar version. | [CODE] | used heavily |
| CW-M05-029 | M05 | Staff | Closed-day management: mark a staff person's day fully closed. | [CODE] | used lightly |
| CW-M05-030 | M05 | Staff | Availability-2 marker management (free-floating calendar annotations). | [CODE] | unused at UVic |
| CW-M05-031 | M05 | Staff | Generate the "medical calendar" print document for staff books. | [CODE] | unknown |
| CW-M05-032 | M05 | Staff/Admin | Fix availability/appointment mapping drift for a date range. | [CODE] | unknown |
| CW-M05-033 | M05 | Staff | Load/create a point-of-contact record (fixed 00:00-01:00 slot appointment). | [CODE] | used heavily |
| CW-M05-034 | M05 | Staff | Update/delete a point-of-contact record. | [CODE] | used heavily |
| CW-M05-035 | M05 | Staff | Create a point of contact from a free-text message. | [CODE] | used lightly |
| CW-M05-036 | M05 | Staff | Save an email as a point of contact (drag-email-onto-student workflow). | [CODE] | used lightly |
| CW-M05-037 | M05 | Staff | Determine which appointment types are allowed for points of contact. | [CODE] | used heavily |
| CW-M05-038 | M05 | Staff | Load the current recurring-appointment set by master group code. | [CODE] | used heavily |
| CW-M05-039 | M05 | Staff | Replace a recurring series' membership and dates in one operation. | [CODE] | used heavily |
| CW-M05-040 | M05 | Staff | Edit one instance vs. the whole series, per field group, via modify-behaviour flags. | [CODE] | used heavily |
| CW-M05-041 | M05 | Staff | Check per-user edit permission across an entire recurring set. | [CODE] | used lightly |
| CW-M05-042 | M05 | Staff | Propagate attendee changes across a recurring set, with notification payload. | [CODE] | used lightly |
| CW-M05-043 | M05 | Staff (M07) | Propagate a recurring workshop's max-attendee count to every instance. | [CODE] | used heavily |
| CW-M05-044 | M05 | Student | Discover configured self-service booking "channels" (XML-setting defined). | [CODE] | used heavily |
| CW-M05-045 | M05 | Student | Load bookable availability slots for a channel, cutoff-trimmed. | [CODE] | used heavily |
| CW-M05-046 | M05 | Student | Book a self-service appointment through the full rule chain. | [CODE] | used heavily |
| CW-M05-047 | M05 | Student (pre-check) | Validate a prospective booking without committing it. | [CODE] | used heavily |
| CW-M05-048 | M05 | Student (system enforcement) | Pluggable student-booking rule chain (10 reflection-discovered rule managers). | [CODE] | used heavily |
| CW-M05-049 | M05 | Staff (ban), Student (checked) | Ban/check-ban a student from online booking via dynamic-forms date field. | [CODE] | unknown |
| CW-M05-050 | M05 | Staff, Student (via rules) | Reusable double-booking check (overlap against non-cancelled appointments). | [CODE] | used heavily |
| CW-M05-051 | M05 | Student (web, implicit) | Join a general appointment waiting list, gated by setting, capped entries. | [CODE] | unused at UVic |
| CW-M05-052 | M05 | Student (web) | View/remove own waiting-list entries. | [CODE] | unused at UVic |
| CW-M05-053 | M05 | System (web event handler) | Automatic FIFO waitlist-to-booking promotion on cancellation. | [CODE] | unused at UVic |
| CW-M06-001 | M06 | Staff, Tutor | Define availability windows for a specific date; conflicting windows rejected per-window. | [CODE] | used heavily |
| CW-M06-002 | M06 | Staff, Tutor | Apply the same time windows across many dates in one call. | [CODE] | used heavily |
| CW-M06-003 | M06 | Staff, Tutor | Delete one specific availability window (exact date+time match). | [CODE] | used heavily |
| CW-M06-004 | M06 | Staff, Tutor | Delete many specific availability windows in one call. | [CODE] | used heavily |
| CW-M06-005 | M06 | Staff, Tutor | Clear all availability for an entire day (or days). | [CODE] | used heavily |
| CW-M06-006 | M06 | Staff, System, M08, M13 | Load a person's/room's availability windows for a date range or explicit date list. | [CODE] | used heavily |
| CW-M06-007 | M06 | Staff, M05, M08 | Load availability for many people/rooms and groups at once. | [CODE] | used heavily |
| CW-M06-008 | M06 | Student self-booking (M05/M13), System | Compute unbooked availability by subtracting booked appointment slots. | [CODE] | used heavily |
| CW-M06-009 | M06 | Staff, UI widgets | List which days in a range have any availability defined. | [CODE] | used heavily |
| CW-M06-010 | M06 | Staff/Admin (implied) | Maintain AvailabilityGroup categories; only load-all operation found. | [CODE] | used heavily |
| CW-M06-011 | M06 | System (M08 auto-booking) | Treat a physical exam room as a schedulable "person" for availability purposes. | [CODE] | used heavily |
| CW-M06-012 | M06 | Staff (desktop-client-only) | Create discrete bookable availability time-blocks (v2); overlap silently dropped. | [CODE] | unused at UVic |
| CW-M06-013 | M06 | Staff | Update/delete discrete availability time-blocks (v2); delete is hard, not soft. | [CODE] | unused at UVic |
| CW-M06-014 | M06 | M05 booking logic, Staff | Free-time search and overlap queries against v2 blocks. | [CODE] | unused at UVic |
| CW-M06-015 | M06 | Staff scheduling grid | Load v2 blocks for calendar rendering, merged with appointments. | [CODE] | unused at UVic |
| CW-M06-016 | M06 | M05 booking/cancel logic (internal) | Link/unlink a v2 block to the appointment booked into it. | [CODE] | unused at UVic |
| CW-M06-017 | M06 | Staff/Admin (maintenance) | Repair stale block-to-appointment links (drift correction). | [CODE] | unused at UVic |
| CW-M06-018 | M06 | Staff (no UI consumer found) | Maintain calendar "markers" (coloured, ordered label list); no consumer found. | [CODE] | unused at UVic |
| CW-M06-019 | M06 | Intended staff seating UI (no consumer) | Load full exam seat/room inventory for seating-chart display. | [CODE] | unused at UVic |
| CW-M06-020 | M06 | Intended tree-view UI (no consumer) | Project seat inventory into a hierarchical tree for UI binding. | [CODE] | unused at UVic |
| CW-M07-001 | M07 | Staff (Path A) | Create a workshop definition (template): title, capacity, fee, up to 3 facilitators. | [CODE] | used lightly |
| CW-M07-002 | M07 | Staff | Update a workshop definition. | [CODE] | used lightly |
| CW-M07-003 | M07 | Staff | Delete a workshop definition; soft-delete if ever scheduled, hard otherwise. | [CODE] | used lightly |
| CW-M07-004 | M07 | Staff | Load one workshop definition by id. | [CODE] | used heavily |
| CW-M07-005 | M07 | Staff | List all workshop definitions visible to the caller, scoped by allowed types. | [CODE] | used heavily |
| CW-M07-006 | M07 | Staff | List workshop definitions under one appointment type. | [CODE] | used heavily |
| CW-M07-007 | M07 | Staff/Admin | List appointment types flagged as workshop types. | [CODE] | used heavily |
| CW-M07-008 | M07 | Staff | Build a tree of workshop appointment types to their definitions. | [CODE] | used heavily |
| CW-M07-009 | M07 | Staff (Path A) | Create a scheduled workshop session (appointment + workshop link + capacity override). | [CODE] | used heavily |
| CW-M07-010 | M07 | Staff | Update a scheduled workshop session. | [CODE] | used heavily |
| CW-M07-011 | M07 | Staff | Load one workshop session by appointment id, scoped by allowed types. | [CODE] | used heavily |
| CW-M07-012 | M07 | Staff | Delete a scheduled workshop session (generic M05 cascading delete). | [CODE] | used heavily |
| CW-M07-013 | M07 | Staff | List sessions scheduled under one workshop definition, by date range. | [CODE] | used heavily |
| CW-M07-014 | M07 | Staff | List "orphan" workshop-type appointments not yet linked to a definition. | [CODE] | unknown |
| CW-M07-015 | M07 | Staff | Cancel a workshop session for every attendee at once. | [CODE] | used heavily |
| CW-M07-016 | M07 | Staff | Remove one attendee from a workshop session without cancelling it. | [CODE] | used heavily |
| CW-M07-017 | M07 | Staff | Un-cancel a workshop session. | [CODE] | used heavily |
| CW-M07-018 | M07 | Staff | Re-link / move a session between workshop definitions. | [CODE] | unknown |
| CW-M07-019 | M07 | Staff/System (recurring propagation) | Override the max-attendee count for one scheduled session. | [CODE] | used heavily |
| CW-M07-020 | M07 | Staff | Update narrow parts (date/time, recurring group) of a workshop session. | [CODE] | used heavily |
| CW-M07-021 | M07 | Staff | Insert/update a workshop session's memo. | [CODE] | used heavily |
| CW-M07-022 | M07 | Staff/Admin | List appointment types usable as "workshop groups" (internal-only). | [CODE] | used heavily |
| CW-M07-023 | M07 | Student | Browse published workshops with live seat counts (Path B). | [CODE] | used heavily |
| CW-M07-024 | M07 | Student | Book a workshop seat (Path B) via raw idempotent INSERT, no capacity re-check. | [CODE] | used heavily |
| CW-M07-025 | M07 | Prospective student | Self-register a new (non-ClockWork) student account (Path B). | [CODE] | used lightly |
| CW-M07-026 | M07 | Student | View upcoming workshop bookings (reuses M05's shared control). | [CODE] | used heavily |
| CW-M07-027 | M07 | Student | Submit a general comment/question (shared control, copy-paste page-enum tag). | [CODE] | used lightly |
| CW-M07-028 | M07 | Staff (facilitator)/Student | Facilitator attendance, apply, and post-survey screens — all unreachable (redirect bug). | [CODE] | unused at UVic |
| CW-M08-001 | M08 | Staff, Instructor | Define a class test (midterm/final) for a course. | [CODE] | used heavily |
| CW-M08-002 | M08 | Instructor | Instructor submits/edits test-specific info and marks test delivered. | [CODE] | used heavily |
| CW-M08-003 | M08 | Staff | Track instructor-contacted and test-picked-up bookkeeping. | [CODE] | used heavily |
| CW-M08-004 | M08 | Staff, Student | Load class tests for a course/date range, incl. exam-request shaping. | [CODE] | used heavily |
| CW-M08-005 | M08 | Instructor, Alt contact | Confirm instructor/alt-contact owns a class test before letting them edit it. | [CODE] | used heavily |
| CW-M08-006 | M08 | Student | Student submits an exam-request for staff to manually schedule. | [CODE] | unused at UVic |
| CW-M08-007 | M08 | Staff, Instructor | List which registered students have/haven't submitted an exam-request. | [CODE] | unused at UVic |
| CW-M08-008 | M08 | Student, Staff, System | Auto-find a bookable test/exam slot given student+course+accommodations. | [CODE] | used heavily |
| CW-M08-009 | M08 | Student, Staff, System | Commit an auto-found booking (create the appointment). | [CODE] | used heavily |
| CW-M08-010 | M08 | Staff | Auto-reschedule an existing test/exam booking in place. | [CODE] | used heavily |
| CW-M08-011 | M08 | Staff, System | Legacy "find potential bookings" path (debug-capable), separate entry point. | [CODE] | unknown |
| CW-M08-012 | M08 | Staff/Admin (config) | Per-instance switch between the two auto-booking algorithms. | [CODE] | used heavily |
| CW-M08-013 | M08 | Staff, System, (WCF) | Compute accommodated extra time for a test duration. | [CODE] | used heavily |
| CW-M08-014 | M08 | Staff, System, (WCF) | Compute accommodated break time for a test duration. | [CODE] | used heavily |
| CW-M08-015 | M08 | Staff, System | Apply the full special-accommodation rule set to a proposed test window. | [CODE] | used heavily |
| CW-M08-016 | M08 | Staff | Manually create/update/delete a test booking (manual-override path). | [CODE] | used heavily |
| CW-M08-017 | M08 | Staff, Student, Instructor | Load tests by date range, exam, sitting, student, or appointment id(s). | [CODE] | used heavily |
| CW-M08-018 | M08 | Staff | Load/update per-test accommodations with discrepancy flag. | [CODE] | used heavily |
| CW-M08-019 | M08 | Instructor | Instructor per-test dynamic-form data. | [CODE] | used heavily |
| CW-M08-020 | M08 | Staff | Exam status tracking per booked test (lookup-table driven). | [CODE] | used heavily |
| CW-M08-021 | M08 | Staff | Booking note / private note per test, settable independently. | [CODE] | used heavily |
| CW-M08-022 | M08 | Staff, System | Reconcile student-reported class date/time with the actual exam record. | [CODE] | used heavily |
| CW-M08-023 | M08 | Instructor, Staff | Upload/manage exam files, with instructor/alt-contact permission scoping. | [CODE] | used heavily |
| CW-M08-024 | M08 | Staff, System (housekeeping) | Purge old / past-course-end exam files (candidate identification only). | [CODE] | unknown |
| CW-M08-025 | M08 | Instructor | Instructor acknowledges receipt of exam-booking requests before uploading. | [CODE] | unknown |
| CW-M08-026 | M08 | Staff, Instructor | Load the instructor-acknowledgement state for a booking. | [CODE] | unknown |
| CW-M08-027 | M08 | Staff | Create/update/delete a sitting (room+time invigilation block). | [CODE] | unused at UVic |
| CW-M08-028 | M08 | Staff | Load sittings by id / date / date range. | [CODE] | unused at UVic |
| CW-M08-029 | M08 | Staff | Create/update/delete a proctor, reader, or scribe. | [CODE] | unused at UVic |
| CW-M08-030 | M08 | Staff | Load all proctors / readers / scribes, or by appointment/id. | [CODE] | unused at UVic |
| CW-M08-031 | M08 | Staff | Staff exam-management grid: full/small booking views. | [CODE] | unused at UVic |
| CW-M08-032 | M08 | Staff | Staff exam-management grid: class-test-definition view. | [CODE] | unused at UVic |
| CW-M08-033 | M08 | Staff | Staff exam-management grid: unbooked students (course-context worklist). | [CODE] | used heavily |
| CW-M08-034 | M08 | Staff | Staff exam-management grid: unbooked test/exam students (summary). | [CODE] | used heavily |
| CW-M08-035 | M08 | Staff | Persist/clear a staff user's custom grid layout per view type. | [CODE] | unknown |
| CW-M08-036 | M08 | Staff | Test/exam browser: flexible per-row column projection (flags-driven). | [CODE] | used heavily |
| CW-M08-037 | M08 | Staff | Seat/room picker scoped to midterm, final, or all rooms. | [CODE] | used heavily |
| CW-M08-038 | M08 | Staff | Seat lookup and seat-availability-by-date-range. | [CODE] | used heavily |
| CW-M08-039 | M08 | Staff | Final-exams read-model view, incl. unbooked-final-exams nag list. | [CODE] | used heavily |
| CW-M08-040 | M08 | Staff | Test-bookings read-model view with computed eTestBookingsStatus. | [CODE] | used heavily |
| CW-M08-041 | M08 | Student | Student self-service booking wizard (midterm test), 8-step, fully configurable. | [CODE] | used heavily |
| CW-M08-042 | M08 | Student | Student self-service booking wizard (final exam), parallel setting namespace. | [CODE] | used heavily |
| CW-M08-043 | M08 | Staff (config), Student | Restrict booking to staff-curated date/times instead of free self-booking. | [CODE] | unknown |
| CW-M08-044 | M08 | Student | View/print accommodation letter from the test-booking area. | [CODE] | used heavily |
| CW-M08-045 | M08 | Instructor | Instructor exam/final-exam upload flow, incl. acknowledgement gate. | [CODE] | used heavily |
| CW-M08-046 | M08 | Instructor | Instructor can view previously uploaded exams. | [CODE] | used heavily |
| CW-M08-047 | M08 | Student (self-service) | Gate self-booking by registration date window and per-course usage window. | [CODE] | unknown |
| CW-M08-048 | M08 | Staff (config) | Custom SQL gate on whether a student may book. | [CODE] | unknown |
| CW-M08-049 | M08 | Staff (config/dev) | Custom hook points inside the auto-booking algorithm (compiled-at-runtime code). | [CODE] | unknown |

## Pain points rows

### M01
- Two parallel "is logged in" mechanisms (ASP.NET session key vs. Identity/OWIN cookie) double session state for no functional benefit; `CustomAuthorizeAttribute` has to resync them. `[CODE]`
- Password-policy fields (max failed attempts, lockout duration, previous-password reuse) are modeled and exposed but never enforced for the native ClockWork login path — brute-force protection may not exist in practice. `[CODE]`
- Native password validation degrades to a plaintext comparison if the hashing provider throws, instead of failing closed. `[CODE]`
- Two separate "is admin" concepts (hard-coded group id 10, and WinForms `Role.Id==10`) bypass the general `UserPermissionEnum` checks independently rather than through one mechanism. `[CODE]`
- `GetStudentAccommodationExpiryDate`/`IsStudentsAccommodationsExpired` are unimplemented (`NotImplementedException`) despite being exposed on the `IPeople` contract. `[CODE]`
- Person/group search loads *all* people and groups into memory and filters with LINQ client-side rather than pushing the predicate into SQL — a likely bottleneck as the table grows. `[CODE]`
- No admin UI was found anywhere for group/person management despite a full WCF+REST+client-proxy stack existing — either desktop-client-only or dead/retired functionality. `[CODE]`/`[NEEDS-HUMAN]`

### M02
- Three independent, non-interoperating permission mechanisms (`UserPermissionEnum`, ad hoc `OldUserSetting` boolean reads, legacy bitmask `AppPermissionsManager`) make "what can this user do" unanswerable from one place today. `[CODE]`
- Sign-of-enum-value as implicit default-allow/default-deny polarity is an undocumented convention; a new permission added with the "wrong" sign silently flips its default behaviour. `[CODE]`
- Group-permission updates don't proactively invalidate member caches, so a permission revoked from a group can still appear allowed to cached users for up to 10 minutes. `[CODE]`
- Broad same-key cache invalidation on every group/everyone setting change clears several unrelated-looking "allowed X" lists together — a sign they were historically settings-reads rather than first-class queries. `[CODE]`
- ~563 declared setting codes sit in one flat enum mixing per-user preference, feature toggle, UI-control wiring, and platform infrastructure config undifferentiated. `[CODE]`
- A fully-built but entirely unused parallel data model (`UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission`) was left in the codebase with no cleanup. `[CODE]`

### M03
- Two independent, non-interoperating implementations of "Case" exist: the modern `ICases` layered stack (apparently uncalled) vs. the real desktop `CaseDetail`/`CaseNewClient` UI (raw ADO against `infopc`/`infopcpeople`). `[CODE]`
- The entire "Action Plan" feature (legacy and newer-looking models alike) is unreachable dead code — empty WCF contract, `NotImplementedException` client-manager, an orphaned data class. `[CODE]`
- Intake conversion failures (legacy/course data sync) are swallowed as warnings — the new student account is created regardless, with no retry or staff notification. `[CODE]`
- Student file "categories" are entirely config-driven (one XML setting) and not validated against the dynamic screens they reference — a stale control id silently produces an empty category. `[CODE]`
- File items are stored as a single packed/delimited string per (student, control) row, not individual rows — no support for concurrent edits or partial updates. `[CODE]`
- Confidentiality-agreement text is hard-wired to an Alt-Format-named setting even though the signing mechanism is module-generic. `[CODE]`
- Staff drop-list reassignment is a blind bulk UPDATE with no validation that the new staff id is valid/active and no audit trail of who ran it. `[CODE]`
- Case "status" is resolved by `LIKE '%status%'` caption matching — renaming or duplicating a control's caption silently changes/breaks status lookup. `[CODE]`
- Two parallel, independently-maintained SQL read-paths exist for the same Intake dynamic-form data (`perintakedata2` vs. `intakedata2`), with one missing a decode case the other has. `[CODE]`
- Several FK-named columns (`OtherInfoPsFileUpload.FK_PersonId`, `OtherInfoPS.PersonID`, `ImageInfoPC.personid`) are not actually declared foreign keys. `[CODE]`
- `people_intake.IntakeUniqueId` has zero code references anywhere — possibly a removed or never-finished feature. `[CODE]`
- No secondary indexes exist on any Intake or Case table beyond the clustered PK, despite repeated filtering by the encrypted `student_no` column. `[CODE]`

### M04
- Two independent "approved" concepts exist with no confirmed reconciliation: a per-value `Approved` flag vs. the per-request `Status` — self-reg's copy-to-course step never sets the per-value flag.
- The retry path for missing-instructor-email requests (CW-M04-023) is fully implemented but has no caller — students can end up permanently stuck at `InstructorInfoMissing`.
- `eStudentCourseAccommodationRequestStatus` is marked `[Flags]` but the one combined-value case collapses to the generic "contact us" error bucket — the flags design appears never actually exercised.
- Every request audit-log write is a detached, unawaited `Task.Run` — a rebuild should decide deliberately whether audit completeness is a hard requirement.
- Self-reg's `CopyAccommodationsToCourse` always deletes-then-recopies from the template, silently destroying any manually-entered per-course accommodation override made outside the self-reg flow.
- No application-level permission gate was found for the approve/deny (`UpdateRequestStatus`) operation.
- Three independent, slightly-different SQL implementations of "template or per-course accommodations" resolution exist in the live database with no confirmed caller for two of them.
- `caching_AccommodationsModified` has a copy-paste bug: it unions the Main archive table three times and never references the Other/DateTime archive tables, missing their "last modified" signal. `[CODE]`
- Two separate approval-identity tracking mechanisms (`WhoApprovedPersonId`, `AccommodationsApproval.approvedby/approvedstatus/approveddate`) exist and neither is ever written by any traced code. `[CODE]`

### M05
- Self-service booking "channels" are configured as hand-maintained XML blobs in two Setting values, with no referential integrity to the actual M06 availability schedule they name.
- `PointOfContact.OverrideColour` is overloaded to store `ePointOfContactContext` rather than getting its own column.
- Confirmed bug: the `CheckValidDateTime` booking rule reports the wrong phase enum (copy-paste from the no-show rule class), currently harmless but a latent trap. `[CODE]`
- Free-time search is a naive single-threaded linear scan stepping one slot-duration at a time, hard-capped at 100,000 iterations as a blunt safety valve rather than a calculated bound.
- Three nearly-identical appointment-lifecycle surfaces exist for the same underlying `appointments` table (`IAppointment`, `IListAppointment`, recurring/point-of-contact variants) — a rebuild could likely collapse these.
- The booking-rule plugin mechanism resolves rule-manager classes via a hard-coded namespace-qualified string + reflection, with no compile-time safety against renames or mis-tagged phases.
- `GetAllowedAppTypeIds`'s super-admin check is a magic number (10) rather than a named constant.
- The fast-load cache re-derives semester boundaries with hard-coded month constants (Jan 1/May 1/Sep 1), duplicating M11's proper configurable `AcademicTerm` concept.
- `AppointmentNotesArchive`/`archive_*` tables implement a second, narrower "what happened to this appointment" trail alongside the general M21 audit log fed by the same calls.
- Two confirmed-dead normalized predecessor tables for self-service booking config sit in the schema alongside today's XML-blob `Channel`/`ChannelAvailability` settings.
- The waiting-list "skip" path silently discards its own rejection reason — `skippedreason` is always written empty even though the real message was computed. `[CODE]`

### M06
- The entire `Room`/`Seat`/`SeatCollection`/`Forest*` stack (full WCF/manager/DAO/3-client-mode/mapper/adapter vertical slice) has no confirmed UI consumer anywhere and 0 live rows.
- `SeatGroup` is a second fully-dead lookup entity — the table is real and present but no DAO loads or saves it; the one tree-builder bypasses it entirely.
- v2's overlap guard fails silently: `CreateAvailabilities`' `WHERE NOT EXISTS` insert drops an overlapping block with no error or indicator returned to the caller, unlike v1's explicit per-window conflict reporting.
- `isactive` on `Availability2Items` is write-only true — delete is always an unconditional hard `DELETE`, never a flip to 0.
- `IsAvailable` on `Availability2Item` is likewise always written true and never read as a filter — free/booked state is derived purely from `appointmentid IS NULL` instead.
- The v1 "weekly pattern" UX is reconstructed per-call client-side; the server has no concept of recurring availability to later bulk-edit or cancel.
- No authorization check exists anywhere in this module's service layer — any caller reaching the WCF endpoint can read/write any person's or room's availability.

### M07
- Two unconnected implementations of the same feature is the biggest structural issue: a modern `Common.Core`/WCF "Path A" stack and a raw-SQL `user/workshop2` "Path B" student portal coexist without calling each other.
- No server-side capacity enforcement anywhere, in either path — `MaxAttendeeCount` is faithfully read/written but never compared against the live attendee count before an insert, a genuine race condition.
- Dead code in the DAO layer: `QueryStorageWorkshopAppointments` declares six SQL constants never referenced by any caller.
- Two schema columns (`availableForOnlineBooking`, `waitingListMaxUsers`) are selected by every query but never surface in the object model; the same applies more completely to `WorkshopFeesPaid` and the `Workshops_purpose`/`Workshops_target` tag tables (all 0 rows, no real wiring).
- Settings-namespace confusion for "allow self-registration": `WORKSHOPS_*` vs `APPOINTMENTBOOKING_*` gate the same conceptual behaviour inconsistently across different pages of the same portal.
- Facilitator count is hard-capped at 3 by schema design (three fixed `personID`/`personID2`/`personID3` columns, not a join table).
- Student bookings bypass the appointment change-audit trail entirely (raw `INSERT`, no `AppointmentLogManager` call); three facilitator/apply/post-survey pages are fully implemented but 100% unreachable due to a one-line redirect bug at the top of `Page_Load`.

### M08
- Two complete, independently-maintained implementations of the same auto-booking algorithm exist side by side (legacy static `Booker.cs`, ~2,250 lines, vs. `AutoBooker2Manager`, ~2,900 lines), switched by one boolean setting — doubles the maintenance/testing burden for any future rule change.
- A third copy of the legacy booking algorithm exists in `ClockWorkWebAPI/TestBooking/Booker.cs`, adding even more duplication risk than the two already covered.
- Four extra-time percentage methods (`Percentage_1_33`/`_0_33`/`_33_0`, plus Booker2's `Percent_133_0`) compute mathematically equivalent results from differently-scaled raw input — a common source of institution mis-configuration.
- The 5-minute duration-rounding ceiling is hard-coded inline rather than a configurable setting.
- `eInstructorAcknowledgedCode` and `eClassTestType` both use raw ASCII character codes as their enum values — a brittle, error-prone pattern if either is ever extended.
- Over 150 near-duplicate settings mirror each other key-for-key across the `TESTBOOKING_*`/`EXAMBOOKING_*` namespaces, doubling configuration surface and drift risk.
- The custom-SQL eligibility check and `CustomTestBookingRulesClass` hook points both let an institution inject arbitrary executable logic via a setting value — a significant maintainability/security risk if carried forward verbatim.
- No access-control/permission check was found inside any of this module's WCF service managers.
- A migration to a consolidated booking-grid query (`LoadTestsExams2`) was started and abandoned mid-way: the old stored procedures the live C# still calls have since been dropped from the database, while the new proc + its matching constants class have no caller at all.
- A password-reset-by-token mechanism (`UserInstructor.token`/`tokenexpiry`) was scaffolded but never finished — the token read from `Context.Items` is discarded unused.
- An entire predecessor "TestBooking" product schema (6 tables, 4 views, all confirmed 0 rows) was never cleaned out of the live database.

## Actors and workflows summary

### M01
Actors:
- Student — authenticates to reach the self-service web portal; resolved to a `PersonBase` with `CoreGroup=Students`.
- Staff/admin — authenticates via the same mechanisms; group id 10 is a hard-coded full-access bypass.
- Instructor, Notetaker, Alternate contact, Tutor — each has its own SSO identity-resolution branch; not all are `People`-table rows.
- System/background timer — purges timed-out WinForms-client sessions on an interval.
- Admin impersonating another user — a Role-id-10 holder can open a session *as* another named user ("login as").

Workflows:
- Web login (generic, multi-provider) — user submits credentials (or page auto-attempts silently), orchestrator tries each enabled SSO/native provider in order, resolves to an internal identity, and establishes a web session.
- Duplicate-student merge — staff finds ranked candidate pairs, previews per-field diffs, then merges data/appointments/cases/groups onto the surviving person and deletes the losing one.

### M02
Actors:
- Admin staff — bypass essentially all non-screen permission checks; only ones who can view/edit another person's or group's permissions/settings.
- Regular staff/instructor/service-provider users — subject to person→group→everyone permission and setting resolution.
- Students — have at least one personal self-service setting; the bulk of ~560 setting codes are staff/admin-facing.
- System/background processes — server bootstrap, self-diagnostic audit, accommodation-letter mail-merge manager, Exchange sync admin, holiday-conversion migration all read settings to configure their own behaviour.
- REST API clients — gated in some places by handlers that read an Old-setting boolean directly as the authorization decision.
- Desktop (WinForms) admin tool — the only UI that edits raw permission/old-setting rows (the `.exe` itself is not in this decompile).

Workflows:
- Permission check with caching and admin bypass — resolve person > group > everyone (or admin bypass), cache the result 10 minutes.
- Old-setting resolution — resolve person > ordered groups > "everyone" via an optional DB stored-proc override or inline UNION, cache 30 minutes.
- Admin edits a person's permissions (desktop client only) — load raw grants, edit in UI, replace all rows for the target inside one transaction.

### M03
Actors:
- Prospective student (unauthenticated/public) — fills in the public intake registration form.
- Staff (accommodations office) — reviews pending-intake queue, opens/edits case files via the desktop client, reviews the student-files upload queue, bulk-reassigns caseloads.
- Admin — same staff capabilities plus whatever screen-level permissions gate the dynamic screens.
- Student (authenticated, web) — uploads/downloads own student files; gated by the Required Session Form and (for Alternate Format) the confidentiality agreement.
- System/background code — triggers legacy data sync + course-registration sync on intake-to-account conversion; merges cases when two student records are merged.

Workflows:
- Intake self-registration → staff conversion to a real account — public submits via register.aspx; staff review/conversion mechanism not located in this decompile; successful conversion creates or merges the student account and clears the intake row.
- Required Session Form interstitial — a student is redirected to fill a configured dynamic-form screen before reaching any other page, then returned to their original destination.

### M04
Actors:
- Student — views registered courses, self-registers each term/course, can view/download their own accommodation letter once approved.
- Accessibility-office staff/advisor — defines the accommodation catalogue, sets standing/per-course accommodations, reviews/approves self-reg change requests (no confirmed UI caller for the approval step).
- Instructor — receives an automated email with a secure link to the student's accommodation letter once auto-approved.
- Assigned advisor — a specific staff person attached to a student's case, optionally emailed on non-auto-approved or flagged requests.
- System/self-reg engine — classifies each submitted course into Approve / send-back-to-staff / park-pending-missing-instructor-email.
- External custom-logic-rule recipient — reachable via hashed link without a normal login.

Workflows:
- Student self-registration submission — student picks a choice per course, system runs eligibility checks and the approval decision engine, then fires the resulting set of emails.
- External custom-logic-rule letter access — a recipient matched by a custom rule gets a hashed, time-limited link; opening it re-validates and lets them download the letter without logging in.

### M05
Actors:
- Staff (counsellor/advisor/admin) — creates/edits/cancels/deletes/views appointments, manages recurring series, logs points of contact, defines types/rooms/cancel-reasons/holidays.
- Student (self-service web portal) — browses booking "channels," books slots subject to a pluggable rule chain, views own upcoming appointments.
- System/job — the fast-load cache refresher, the merge-duplicate-students appointment re-pointer, and (as a consumer) M10's calendar-sync job.

Workflows:
- Student self-service booking — browse channels, load bookable slots, run the rule chain (student → date → time → staff phases), book with the first eligible staff candidate.
- Staff creates/modifies/cancels an appointment (calendar) — load the merged calendar+availability+holiday+timetable feed, perform the action if permitted, log the change to the M21 audit trail.
- Editing a recurring series (one instance vs. whole set) — staff chooses edit scope; common fields always propagate to every instance, while Private/Locked/Attendees can be scoped to just the primary instance via modify-behaviour flags.

### M06
Actors:
- Staff (general) — defines own v1 availability windows; v2 time-blocks where wired up (desktop-client only).
- Tutor — the only confirmed web-UI actor for v1, sets/clears own per-date availability windows.
- Student/Tutee — reads a tutor's unbooked v1 availability to self-book a tutoring session.
- System/auto-booker (M08) — reads a room's v1 availability as a constraint when assigning an exam sitting to a room.
- System/booking channel (M05) — reads a staff/resource v1 availability group to compute a self-service channel's offer.
- Staff (scheduling grid) — the only confirmed actor for v2, reached only through the desktop-client WCF layer.
- Exam-seating UI (intended, no confirmed consumer) — would render a seating chart from the room/seat/asset inventory.

Workflows:
- Tutor sets availability, tutee books into it (v1) — the one confirmed end-to-end web flow; tutor adds windows, tutee sees unbooked sub-windows net of existing bookings and books one.
- Automated exam-room booking consults room availability (v1 reused for rooms) — M08's auto-booker resolves a room's person id and checks its v1 availability against the requested exam window.
- v2 block lifecycle on the scheduling grid — staff creates a block (silently dropped on overlap), a booking links it via FK, cancellation clears the FK, periodic repair re-validates the link.

### M07
Actors:
- Staff (facilitator/admin) — defines workshop templates, schedules sessions (single or recurring), relinks orphan appointments, cancels sessions, removes individual attendees, views rosters — reachable only through the WinForms desktop client (Path A).
- Student (self-service web portal) — browses published workshops with live seat counts, books a seat, optionally fills a per-booking dynamic form, receives a confirmation email.
- Prospective/non-ClockWork student — can self-register a minimal account through the workshop portal's own wizard if the institution allows it.
- System — no scheduled job; the only system behaviour is the synchronous confirmation email sent from the booking postback.

Workflows:
- Staff defines a workshop and schedules sessions (Path A, inferred UI) — create template, schedule session(s), optionally propagate capacity across a recurring series, link orphan appointments to a definition.
- Student books a seat (Path B, the actual live flow) — browse the published list with computed available spots, submit the booking form, raw-SQL idempotent attendee insert with no capacity re-check, confirmation email sent.

### M08
Actors:
- Student — browses eligible courses, self-books (or requests) a midterm/final sitting through a multi-step wizard, can view/print their accommodation letter.
- Instructor / Alternate contact — submits/uploads the test or exam file, supplies class date/time/location, optionally must acknowledge receipt before uploading.
- Accessibility-office staff/admin — defines class tests, manually books/reschedules/cancels sittings, assigns proctors, runs staff exam-management grids, configures the auto-booking rule engine.
- Proctor / Reader / Scribe — a staff-type person record assigned to invigilate, read aloud to, or scribe for one or more sittings.
- System/auto-booker — the Booker2/legacy algorithm that searches rooms/assets/times for a bookable slot given a student's accommodations.

Workflows:
- Auto-booking algorithm (default/Booker2 path) — student or staff requests a slot; same-day/holiday short-circuits checked first, then rooms are scored/ranked and special-accommodation rules applied, yielding a ranked potential-booking list or a structured failure; caller commits to create the appointment.
- Student self-service booking wizard (midterm/final exam) — an 8-step wizard (Welcome → Select Course → Class Date/Time → Instructor Info → Additional Requirements → Choose Accommodations → Select Test Time → Confirm) ending in a committed booking.
- Instructor exam-upload with acknowledgement gate — instructor optionally confirms Yes/No receipt of exam-booking requests (once or per student) before the file-upload step is allowed to proceed.
