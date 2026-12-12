# M08: Test/exam booking and proctoring

Status: done | Sources: `Common.Public/.../Entities/AppointmentsTestBooking` (incl. `AutoTestBookingHelper`,
`ClassTestDefinitionViews`, `FullTest`, `TestBookingViews`, `TestExamBrowser`), `Entities/AppointmentsTestExamViews`
(`FinalExams`, `TestBookings`), `Common.Public/NewBooker/Entities/AutoTestBooking/Booker2` (30 files),
`Common.DAO.AutoTestBooking` (`AutoBooker2DAO`, `AutoTestBookingDAO`, `Legacy/Booker.cs`,
`Legacy/Deprecated/Accommodation.cs`, `Legacy/QueryStorage/QueryStorageBooker.cs`), `Common.Core/.../Core/AppointmentsTestBooking`
(11 managers incl. `AutoBooker2Manager`, `AutoTestBookingManager`, `TestBookingManager`, `SittingManager`,
`TestProctorManager`, `ExamRequestManager`, `ClassTestDefinitionManager`, `StudentClassTestInfoManager`,
`ExamFileManager`, `TestExamBookingViewManager`, `TestExamBrowserManager`, `TestExamSeatManager`),
`Common.ICore/ICore/AppointmentsTestBooking` (11 interfaces), `Common.DAO`/`Common.DAO.Impl` (`AppointmentsTestBooking`,
`AppointmentsTestExamViews` — 18 DAO/QueryStorage files), `ClockWorkServer.Contracts` (9 service contracts:
`ITestBooking`, `IClassTestDefinition`, `ISitting`, `ITestProctor`, `IExamRequest`, `IFinalExamsView`,
`ITestExamBookingView`, `ITestExamBrowser`, `ITestExamSeat`, plus `IAutoTestBooking`; `DTO/AppointmentsTestBooking`
255 files, `DTO/AppointmentsTestExamViews` 9 files), `ClockWorkServer.Common.Services.Impl`
(`AutoTestBookingServiceManager`, `TestBookingServiceManager`, `TestExamBookingViewServiceManager`,
`TestExamBrowserServiceManager`, and siblings for Sitting/Proctor/ExamRequest/FinalExamsView/TestExamSeat),
`ClockWorkWeb/user/test` (18 pages — student self-service wizard), `ClockWorkWeb/user/instructor` +
`ClockWorkWeb/ctrls/Instructor` (exam upload/acknowledgement), `Common.UI.Web.Instructors`. |
Coverage: 79 of 79 WCF operations mapped across the 9 core contracts (`ITestBooking` 18, `IClassTestDefinition` 17,
`ITestExamBookingView` 14, `ISitting` 9, `ITestProctor` 9, `IExamRequest` 5, `ITestExamSeat` 3, `IFinalExamsView` 2,
`ITestExamBrowser` 2) plus all 15 operations on `IAutoTestBooking`. Staff exam-management grid screens
(`eExamManagementViewGroup`/`eTestExamBookingGridViewType`) have no confirmed UI caller anywhere in this decompile
(web or desktop) — see Open questions.

## Purpose

This is the engine behind accommodated test and exam booking at the accessibility office: defining individual
midterm/final "class tests" per course section, letting students self-book (or staff book on their behalf) an
accommodated sitting of that test in a monitored room, automatically computing extra time and break time from
the student's approved accommodations, assigning invigilators/readers/scribes, and tracking the whole lifecycle
from instructor exam-upload through pickup. It is the single largest domain in Clockwork by file count (80
entity files, 255 DTO files) and the most business-rule-dense, because "how much extra time, in which room, with
which proctor, picked from which slots" is encoded as a configurable rule engine rather than hard-coded logic.
`[CODE]`

## Actors and roles

- **Student** — browses their own eligible courses, self-books (or requests) a midterm test or final exam time
  through a multi-step wizard, sees the auto-computed accommodated time/room, can view/print an accommodation
  letter, and (depending on settings) can select from a staff-curated list of pre-approved date/times instead of
  free self-booking. `[CODE]` (`user_test_book`, `user_test_bookexam*`, `TestWizardPage` enum)
- **Instructor / Alternate contact** — submits/uploads the actual test or exam file, supplies class date/time and
  location, optionally must formally acknowledge receipt of exam-booking requests before uploading, and can see
  which accommodated students are writing their test/exam and when. `[CODE]` (`user_instructor_ExamUpload`,
  `CtrlInstructorExamUpload`, `eInstructorAcknowledgedCode`)
- **Accessibility-office staff/admin** — defines class tests, manually books/reschedules/cancels sittings, assigns
  proctors/readers/scribes to sittings, runs the staff exam-management grids (bookings, class-test definitions,
  unbooked students, calendars), reviews exam-requests, and configures the auto-booking rule engine (rooms,
  assets, special-accommodation rules, extra-time formulas) via settings. `[CODE]`
- **Proctor / Reader / Scribe** — a staff-type person record (see `TestProctorManager`) assigned to invigilate,
  read aloud to, or scribe for one or more sittings; tracked with pay rate, confirmed/actual time in/out.
  `[CODE]` `Sitting`, `Proctor`
- **System/auto-booker** — the `AutoBooker2`/legacy `Booker` algorithm that, given a student + course + class
  test window + that student's accommodations, searches rooms/assets/times for a bookable slot and either
  returns a booking or a structured reason it could not. `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M08-001 | Define a class test (midterm/final) for a course | Staff, Instructor | Creates the "class test definition" (`ClassTest`/`ExamId`): course, exam type (Midterm/FinalExam), class date/time window, location, external exam id. This is the thing students then book a *sitting* against. | `[CODE]` `IClassTestDefinition.CreateClassTestDefinition`, `ClassTestDefinitionManager` | [CODE] |
| CW-M08-002 | Instructor submits/edits test-specific info and marks test delivered | Instructor | `UpdateInstructorSubmittedTestInfo`, `MarkTestDelivered` record who/when an instructor confirmed the class-test details are correct and that the test was physically delivered/returned. | `[CODE]` `ClassTestDefinitionManager.MarkTestDelivered/UpdateInstructorSubmittedTestInfo` | [CODE] |
| CW-M08-003 | Track instructor-contacted and test-picked-up bookkeeping | Staff | Free-text note + date fields recording when staff contacted the instructor about a test, and when/by whom a physical paper test was picked up. | `[CODE]` `ClassTestDefinitionManager.UpdateInstructorContactedInfo/UpdateTestPickedUp` | [CODE] |
| CW-M08-004 | Load class tests for a course/date range, incl. exam-request shaping | Staff, Student | Several read shapes: by course, by appointment, by id, filtered/joined for the exam-request flow, or for a display grid over a date range. | `[CODE]` `IClassTestDefinition` (17 ops) | [CODE] |
| CW-M08-005 | Confirm instructor/alt-contact owns a class test before letting them edit it | Instructor, Alt contact | `LoadClassTestDefinitionByIdAndConfirmInstructorOrAltContact` checks the requesting instructor/alt-contact id is actually attached to the test's course before returning it — an authorization gate baked into the read, not a separate permission check. | `[CODE]` `ClassTestDefinitionManager.LoadClassTestDefinitionByIdAndConfirmInstructorOrAltContact` | [CODE] |
| CW-M08-006 | Student submits an exam-request (for staff to manually schedule) | Student | A lighter-weight alternative to self-booking: student records they need a final exam scheduled for a course, with instructor name/email and a free-text description; staff later turns this into an actual booking. | `[CODE]` `IExamRequest`, `ExamRequestManager.CreateExamRequest` | [CODE] |
| CW-M08-007 | List which registered students have/haven't submitted an exam-request | Staff, Instructor | `LoadStudentsRegisteredInCourseWithStudentListWhoSubmittedExamRequests` cross-references course roster against submitted requests. | `[CODE]` `ExamRequestManager` | [CODE] |
| CW-M08-008 | Auto-find a bookable test/exam slot (student or staff initiated) | Student, Staff, System | Given student+course+accommodations+requested class date/time, searches rooms/assets/time offsets for a slot that satisfies capacity, schedule-conflict, timetable, and special-accommodation rules; returns either a ranked list of potential bookings or a structured failure/warning. This is the algorithm documented in detail under Business rules/Workflows. | `[CODE]` `IAutoTestBooking.TryToFindBooking`, `AutoBooker2Manager.TryToBookTest` | [CODE] |
| CW-M08-009 | Commit an auto-found booking (create the appointment) | Student, Staff, System | `AutoBookTestOrExam`/preview variant turns a successful `TryToFindBooking` result into a real `Test` appointment via `TestBookingManager.CreateTest`, tagging it "Scheduled using batch scheduler". | `[CODE]` `AutoTestBookingManager.AutoBookTestOrExam/AutoBookTestOrExamPreview` | [CODE] |
| CW-M08-010 | Auto-reschedule an existing test/exam booking | Staff | Re-runs the auto-booker against the test's own class-test window, and on success moves the existing appointment's date/time/room/break-time in place (via `SwapAttendee` for the room) rather than deleting/recreating it. | `[CODE]` `AutoTestBookingManager.AutoRescheduleTestOrExam/AutoRescheduleTestOrExamPreview` | [CODE] |
| CW-M08-011 | Legacy "find potential bookings" path (debug-capable) | Staff, System | A parallel, older entry point (`FindPotentialBookingsExplicit`/`FindPotentialBookings`) that calls the static `Booker.FindPotentialTestBookings` algorithm directly; supports a `DebugMode` that emits human-readable warnings about the request (e.g. "no virtual rooms available"). Still wired to the WCF contract and reachable as a fallback — see CW-M08-012 and Business rule 1. | `[CODE]` `IAutoTestBookingManager.FindPotentialBookings(Explicit)`, `Booker.DoDebugCheckOnSettings` | [CODE] |
| CW-M08-012 | Per-instance switch between the two auto-booking algorithms | Staff/Admin (config) | Setting `TESTBOOKING_UseOldPotentialRoomAlgorithm` makes `TryToFindBooking` route through the legacy static `Booker.cs` algorithm (`TryToFindBookingUsingOldAlgorithm`) instead of the default `AutoBooker2Manager.TryToBookTest`. Both algorithms are live code paths; this is a deliberate compatibility/rollback toggle, not dead legacy code. | `[CODE]` `AutoTestBookingManager.TryToFindBooking` | [CODE] |
| CW-M08-013 | Compute accommodated extra time for a test duration | Staff, System, (WCF) | Given a class-test duration and the student's accommodations, applies the matching "extra time" special-accommodation rule's formula and returns the resulting minutes. Exposed directly on the WCF contract so other callers (e.g. manual booking screens) can preview the number before committing. See Business rules 4–6. | `[CODE]` `IAutoTestBooking.CalculateExtraTime`, `AutoTestBookingManager.CalculateExtraTime` → `AutoBooker2Manager.CalculateExtraTimeAdditionalMinutes` (or legacy `Booker.CalculateExtraTime`) | [CODE] |
| CW-M08-014 | Compute accommodated break time for a test duration | Staff, System, (WCF) | Mirrors CW-M08-013 for "break time" accommodations (extra pauses rather than extended end time); capped by an optional per-rule maximum. | `[CODE]` `IAutoTestBooking.CalculateBreakTime`, `AutoBooker2Manager.CalculateBreakTimeAdditionalMinutes` | [CODE] |
| CW-M08-015 | Apply the full special-accommodation rule set to a proposed test window | Staff, System | Runs every configured special-accommodation rule (extra time, break, time-of-day shift, days-rest, max-per-day, start/end-of-day slide, snap-time, add-icon, email-coordinator, cannot-book-online) against one proposed booking, in a fixed priority order, and returns the adjusted start/end time plus human-readable private notes explaining each adjustment. | `[CODE]` `AutoBooker2Manager.SetupSpecialAccommodationActionsRequired`, legacy `Booker.ApplySpecialAccommodationRules` | [CODE] |
| CW-M08-016 | Manually create/update/delete a test booking (appointment) | Staff | Full CRUD on the booked test appointment itself (`Test`/`TestForEdit2`), including attendees, room, booking note, private note, break time, exam files and sitting — the manual-override path alongside auto-booking. | `[CODE]` `ITestBooking.CreateTest/UpdateTest/DeleteTest`, `TestBookingManager` | [CODE] |
| CW-M08-017 | Load tests by date range, exam, sitting, student, or appointment id(s) | Staff, Student, Instructor | A family of read operations scoping the booked-test list by every axis the UI needs (calendar view, roster view, single student, single exam). | `[CODE]` `ITestBooking.LoadTests/LoadTestsByExamId/LoadTestsBySittingId/LoadTestsByStudent` | [CODE] |
| CW-M08-018 | Load/update per-test accommodations ("accommodations for test") | Staff | Each booked test carries its own snapshot of which accommodation control-ids actually apply and whether there's a discrepancy between the student's standing accommodations and what was used for this particular booking (`AccommodationForTest.Discrepency`). | `[CODE]` `ITestBooking.LoadTestAccommodations/UpdateTestAccommodations`, `AccommodationForTest` | [CODE] |
| CW-M08-019 | Instructor per-test dynamic-form data | Instructor | Instructors can fill in a configurable (DynamicForms-driven) set of extra fields per class test (e.g. special instructions), loaded/saved separately from the core test record. | `[CODE]` `ITestBooking.LoadInstructorFormData/UpdateInstructorFormData` | [CODE] |
| CW-M08-020 | Exam status tracking per booked test | Staff | Each booked test (`StudentClassTest`) carries an `ExamStatus` (a lookup-table-driven status, not a fixed enum) that staff can change, e.g. to reflect the test was collected, is missing, etc. | `[CODE]` `StudentClassTestInfoManager.UpdateExamStatus/LoadExamStatusByAppointmentId` | [CODE] |
| CW-M08-021 | Booking note / private note per test | Staff | Separate "booking note" (potentially visible to the student) and "private note" (staff-only) fields, settable independently or together. | `[CODE]` `StudentClassTestInfoManager.UpdateBookingAndPrivateNote/UpdateBookingNote/UpdatePrivateNote` | [CODE] |
| CW-M08-022 | Reconcile student-reported class date/time with the actual exam record | Staff, System | `UpdateStudentReportedClassDateAndTimeToMatchExamClassDateAndTime` overwrites a student's self-reported class date/time with the authoritative class-test record — used after auto-reschedule so the two don't drift apart. | `[CODE]` `StudentClassTestInfoManager`, called from `AutoRescheduleTestOrExam` | [CODE] |
| CW-M08-023 | Upload/manage exam files | Instructor, Staff | Upload a physical exam file (binary) tied to a class test; load with/without file data, with/without deleted files, with a permission check scoped to the requesting instructor/alt-contact's authority over that exam's course. | `[CODE]` `IExamFileManager`/`ExamFileManager.LoadExamFilesByExamCheckProfAltContactPermissions` | [CODE] |
| CW-M08-024 | Purge old / past-course-end exam files | Staff, System (housekeeping) | `LoadExamFileIdsOlderThanDate`/`LoadExamFileIdsWhereCourseEndDateIsInThePast` identify candidate exam-file rows for cleanup (presumably consumed by a scheduled job, not traced to one in this pass). | `[CODE]` `ExamFileManager` | [CODE] |
| CW-M08-025 | Instructor acknowledges receipt of exam-booking requests before uploading | Instructor | When setting `INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests` is on, the exam-upload page requires the instructor to pick Yes/No ("I acknowledge" vs. "I have questions") either once for the whole upload or per student, before the file upload proceeds; the choice and timestamp are written to `appointmentcourses.InstructorAcknowledgeValue/InstructorAcknowledgeDate`. | `[CODE]` `user_instructor_ExamUpload`, Setting `INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests(_AcknowledgeMessage/_QuestionsMessage)`, `eInstructorAcknowledgedCode` | [CODE] |
| CW-M08-026 | Load the instructor-acknowledgement state for a booking | Staff, Instructor | `LoadInstructorAcknowledgedStudent` returns the stored Yes/No/Unknown value plus its display text and acknowledgement date for a given appointment. | `[CODE]` `TestBookingManager.LoadInstructorAcknowledgedStudent`, `InstructorAcknowledgedStudent` | [CODE] |
| CW-M08-027 | Create/update/delete a sitting (a room+time invigilation block) | Staff | A `Sitting` groups one or more test appointments under one invigilator, room, scheduled vs. actual time, pay rate and private/invigilator notes; appointments are linked to a sitting via `SetSittingOnAppointment`/unlinked via `ClearSittingOnAppointment`. | `[CODE]` `ISitting`, `SittingManager` | [CODE] |
| CW-M08-028 | Load sittings by id / date / date range | Staff | Read access patterns for the staff scheduling grid and proctor-assignment screens. | `[CODE]` `ISitting.LoadSittingById/LoadSittingsByDate/LoadSittingsByDateRange` | [CODE] |
| CW-M08-029 | Create/update/delete a proctor, reader, or scribe | Staff | Each is a lightweight staff-type person record (see `Proctor : StaffWithCommonInfo`) created into a distinct user group with a generated placeholder id prefixed P/R/S respectively (`CreateProctor`/`CreateReader`/`CreateScribe` all funnel into one private helper). | `[CODE]` `ITestProctor`, `TestProctorManager.CreateProctor/CreateReader/CreateScribe` | [CODE] |
| CW-M08-030 | Load all proctors / readers / scribes, or by appointment/id | Staff | Supports populating assignment pickers and looking up who is assigned to a given booked test. | `[CODE]` `ITestProctor.LoadAllProctors/LoadAllReaders/LoadAllScribes/LoadProctorsByAppointmentId` | [CODE] |
| CW-M08-031 | Staff exam-management grid: full/small booking views | Staff | Two parallel read shapes (`TestBookingFull`/`TestBookingSmall`) over the same underlying bookings, by date range, by exam id, or by a specific set of appointment ids; "full" includes extended per-institution custom columns, "small" is a lighter projection, both filterable to hide cancelled. | `[CODE]` `ITestExamBookingView.LoadTestsFull/LoadTestsSmall`, stored procs `sp_TestBooking_LoadBookingsFull(ByAppId)`/`sp_TestBooking_LoadBookingsSmall(ByAppId)` | [CODE] |
| CW-M08-032 | Staff exam-management grid: class-test-definition view | Staff | A lighter, definition-level (not per-booking) grid for browsing class tests themselves within a date range. | `[CODE]` `ITestExamBookingView.LoadClassTestDefinitionsSmall`, `ClassTestDefinitionSmall` | [CODE] |
| CW-M08-033 | Staff exam-management grid: unbooked students | Staff | Lists students registered in a course who have not yet booked a sitting for its class test — the main "who still needs to book" worklist. | `[CODE]` `ITestExamBookingView.LoadUnbookedStudentsSmall`, stored proc `sp_TestBooking_UnbookedStudents` | [CODE] |
| CW-M08-034 | Staff exam-management grid: unbooked test/exam students (summary) | Staff | A higher-level cross-exam "unbooked" worklist distinct from CW-M08-033's per-course-context one. | `[CODE]` `TestExamBookingViewManager.LoadUnbookedTestExamStudents`, `UnbookedTestExamStudent` | [CODE] |
| CW-M08-035 | Persist/clear a staff user's custom grid layout per view type | Staff | Each of the grid view types (Bookings/Calendar/ClassTestDefinitions/UnbookedStudents) can have its column layout saved compressed into a centralized (institution-wide, not per-user) setting and cleared back to default. | `[CODE]` `TestExamBookingViewManager.SaveTestExamBookingLayoutToCentralizedSetting/ClearTestExamBookingLayoutInCentralizedSetting`, `eTestExamBookingGridViewType` | [CODE] |
| CW-M08-036 | Test/exam browser: flexible per-row column projection | Staff | `TestExamBrowserManager` returns one row per appointment with a caller-selected combination of column groups (invigilator info, course info, accommodations, sitting info, break minutes, etc. via `[Flags] eTestExamColumnGroup`) rather than a fixed shape — a "pick your columns" report-style view. | `[CODE]` `ITestExamBrowser.LoadTestExamRows`, `eTestExamColumnGroup` | [CODE] |
| CW-M08-037 | Seat/room picker scoped to midterm, final, or all rooms | Staff | `LoadAllowedSeats(eTestExamSeatType)` restricts the room/seat picker to only rooms configured as available for midterms or finals (via the auto-booker's own `LoadAvailableRooms`), plus any rooms the current staff user has pinned via a personal "room groups to show" setting; `AllRooms` bypasses the type filter entirely. | `[CODE]` `ITestExamSeat.LoadAllowedSeats`, `TestExamSeatManager`, Setting-group `SETTING_Tests_RoomGroupsToShow` | [CODE] |
| CW-M08-038 | Seat lookup and seat-availability-by-date-range | Staff | `LoadSeatById`/`LoadRoomsWithAvailability` support the manual booking screen's room picker, excluding a caller-supplied set of room ids (e.g. the room already assigned). | `[CODE]` `ITestExamSeat.LoadSeatById/LoadRoomsWithAvailability` | [CODE] |
| CW-M08-039 | Final-exams read-model view | Staff | A dedicated light view (`FinalExamsViewLight`) and a "potential final exam booking" shape, separate from the midterm-oriented `TestBookingsView*`, plus the unbooked-final-exams stored-proc-backed query. | `[CODE]` `IFinalExamsView`, stored proc `sp_TestBooking_UnbookedFinalExams`, `FinalExamsViewDAO` | [CODE] |
| CW-M08-040 | Test-bookings read-model view with computed status | Staff | `TestBookingsViewFull/Light` compute a derived `eTestBookingsStatus` (Booked/NoStudents/DroppedCourse/Cancelled/NoShow/Tentative/AccommodationsModified) per row rather than storing it — a summary status for grid/calendar colour-coding. | `[CODE]` `TestBookingsViewDAO`, `eTestBookingsStatus` | [CODE] |
| CW-M08-041 | Student self-service booking wizard (midterm test) | Student | An 8-step wizard (`TestWizardPage`: Welcome → SelectACourse → ClassDateTime → InstructorInfo → AdditionalRequirements → ChooseAccommodations → SelectYourTestTime → ConfirmAndComplete) driving `TryToFindBooking`/commit, with nearly every label, instruction and step-skip behaviour configurable via `TESTBOOKING_*` settings. | `[CODE]` `user_test_book.aspx.cs`, `TestWizardPage` enum, `Setting.TESTBOOKING_WizardSetting_*`/`CustomWizardStepRewording_*` | [CODE] |
| CW-M08-042 | Student self-service booking wizard (final exam) | Student | The same wizard pattern against the parallel `EXAMBOOKING_*` setting namespace and `user_test_bookexam(2)` pages; supports a distinct "final exam request" window (`EXAMBOOKING_FinalExamRequest_Enabled/FinalsStartDate/FinalsEndDate`). | `[CODE]` `user_test_bookexam.aspx.cs`, `user_test_bookexam2.aspx.cs`, `Setting.EXAMBOOKING_*` | [CODE] |
| CW-M08-043 | Restrict booking to staff-curated date/times instead of free self-booking | Staff (config), Student | Settings `(TESTBOOKING|EXAMBOOKING)_AllowStudentToSelectFromApprovedDateTimes`/`StudentAllowedToSelectOwnDateTime`/`StudentAllowedToSelectPreviousClassTestDefinitions(FromRegistrar)` let an institution turn the wizard from "student picks any available time" into "student picks from a pre-approved list," per booking type. | `[CODE]` Setting enum values above | [CODE] |
| CW-M08-044 | View/print accommodation letter from the test-booking area | Student | `user_test_AccommodationsLetter(s).aspx.cs` lets a student view or print their accommodation letter from within the test-booking UI (letter content/generation itself belongs to M17). | `[CODE]` `user_test_AccommodationsLetter.cs`, `user_test_AccommodationsLetters.cs` | [CODE] |
| CW-M08-045 | Instructor exam/final-exam upload flow | Instructor | `user_instructor_ExamUpload`/`FinalExamUpload`/`FinalExamUploadChooseCourse` walk the instructor through choosing a course, confirming/entering class-test details, optionally acknowledging receipt (CW-M08-025), and uploading the exam file; a completion page confirms. Connects to M12 (instructor portal) for the surrounding shell. | `[CODE]` `ClockWorkWeb/user/instructor/user_instructor_ExamUpload*`, `user_instructor_FinalExamUpload`, `CtrlInstructorExamUpload` | [CODE] |
| CW-M08-046 | Instructor can view previously uploaded exams | Instructor | `user_instructor_UploadedExams.aspx.cs` lists exam files the instructor has already submitted. | `[CODE]` `user_instructor_UploadedExams.cs` | [CODE] |
| CW-M08-047 | Gate self-booking by registration date window and per-course usage window | Student (self-service) | Separate `(TESTBOOKING|EXAMBOOKING)_RegistrationStartDate/EndDate` (an absolute calendar cutoff window for the whole booking feature) and `EnforceRegistrationDateRange` stack on top of the per-course "usage in scope" gate documented in M11 (`eCourseUsageType`), so a course can be individually in/out of scope even while the feature itself is globally open. | `[CODE]` Setting enum values; cross-ref M11 `eCourseUsageType` | [CODE] |
| CW-M08-048 | Custom SQL gate on whether a student may book | Staff (config) | `(TESTBOOKING|EXAMBOOKING)_CustomAllowStudentToBookCheckSql(Enabled)` lets an institution plug in arbitrary SQL that must return true before a student is allowed to book — an escape hatch for institution-specific eligibility rules not otherwise modelled. | `[CODE]` Setting enum values | [CODE] |
| CW-M08-049 | Custom hook points inside the auto-booking algorithm itself | Staff (config/dev) | `CustomTestBookingRulesClass` (legacy) exposes `FindPotentialBookingsStart/Mid/End` hook methods invoked at specific points inside `Booker.FindPotentialTestBookings`, driven by compiled-C#-at-runtime settings (`*_code_FindPotentialBookingsStart/Mid/End/Misc`) — the same dynamic-compilation mechanism used elsewhere in Clockwork (see M18). | `[CODE]` `CustomTestBookingRulesClass`, Setting `*_code_FindPotentialBookings*` | [CODE] |

*(49 features listed; several contract operations map many-to-one onto a feature row, e.g. the 9 `ITestExamBookingView`
load variants collapse into CW-M08-031/032/033/035. All 79+15 WCF operations are represented in the rows above.)*

## Business rules

1. **Two generations of the auto-booking algorithm coexist and are switched per-instance, not by code deletion.**
   The default path (`AutoBooker2Manager.TryToBookTest`, the "Booker2"/`NewBooker` rewrite) is used by every
   production entry point found with a UI caller: the student self-service wizards (CW-M08-041/042), staff
   auto-book/preview/reschedule (CW-M08-009/010), and the WCF-exposed extra-time/break-time calculators
   (CW-M08-013/014). Setting `TESTBOOKING_UseOldPotentialRoomAlgorithm` (boolean) switches the *same* entry
   point (`TryToFindBooking`) to instead call the original static `Booker.cs` algorithm
   (`Common.DAO.AutoTestBooking/Legacy/Booker.cs`, ~2,250 lines) via `TryToFindBookingUsingOldAlgorithm`. A
   second, independent entry point (`FindPotentialBookings`/`FindPotentialBookingsExplicit`, CW-M08-011) calls
   the legacy algorithm directly regardless of that setting, but no caller for *that* entry point was found in
   `ClockWorkWeb` — it appears reachable only via the WCF contract/service-manager pass-through. `[CODE]`
   `AutoTestBookingManager.TryToFindBooking`/`TryToFindBookingUsingOldAlgorithm`
2. **Same-day-same-course conflict check runs first and short-circuits the whole search.** Unless
   `AllowStudentsToBookSameCourseSameDay` is set (driven by `IgnoreTwoTestsSameCourseSameDay` or an existing
   booking being rescheduled), `DoesStudentHaveAnExistingTestWithClassDateMatching` is checked before anything
   else; a match immediately returns `StudentAlreadyBookedATestForThisClassDateTime` with no further processing
   (no room search, no accommodation rules applied). `[CODE]` `AutoBooker2Manager.TryToBookTest`
3. **A holiday on the class-test date also short-circuits before any room search.** Checked immediately after
   the same-day conflict check, via a cached per-date holiday lookup. `[CODE]` `AutoBooker2Manager.TryToBookTest`
4. **Extra time has (at least) seven calculation methods, selected per special-accommodation rule via a `type`
   argument**, both in the legacy engine (`CalculateExtraTimeMethod`: Guess, MinPerHour, Percentage_1_33,
   Percentage_0_33, Percentage_33_0, FlatRate, MinPerHourInTwoControls) and in Booker2 (`eExtraTimeType`: adds an
   eighth variant, `Percent_133_0`, not present in the legacy enum). All percentage-style methods are
   mathematically equivalent once normalized — they differ only in what *format* the underlying accommodation's
   stored value is assumed to be in:
   - `MinPerHour`/`MinutesPerHour`: value = extra minutes granted per 60 minutes of class time; extra minutes =
     `classDuration × (value/60)`.
   - `Percentage_1_33`/`Percent_1_33`: value is a **total-time multiplier** already expressed as e.g. `1.33`;
     extra minutes = `classDuration × (value − 1)`.
   - `Percentage_0_33`/`Percent_0_33`: value is the **extra fraction alone**, e.g. `0.33` for 33% extra; extra
     minutes = `classDuration × value` directly.
   - `Percentage_33_0`/`Percent_33_0`: value is the **extra fraction as a whole percent**, e.g. `33`; extra
     minutes = `classDuration × (value/100)`.
   - `Percent_133_0` (Booker2 only): value is the **total-time percent**, e.g. `133`; extra minutes =
     `classDuration × ((value − 100)/100)`.
   - `FlatRate`/`FlatTime`: value is used directly as a fixed number of extra minutes, ignoring class duration.
   - `MinPerHourInTwoControls`: looks at a *second* accommodation control's text; if that text matches a
     configured `flattimetext` substring, a fixed `flattimeamount` is granted; otherwise a number is extracted
     from the second control's text and used as the "hours" denominator in a ratio against the first control's
     value.
   A `flattimetext` match on the **primary** control's own caption/value short-circuits to a flat number of
   minutes regardless of method. The legacy engine's public-facing `GetExtraTimePercent`/`ApplyExtraTime` frame
   the result as a *new total duration*, rounded up to the nearest 5 minutes; Booker2's
   `CalculateExtraTimeAdditionalMinutes` frames the same arithmetic as *additional* minutes directly — the two
   are equivalent but expressed differently, and Booker2 adds a hard ceiling of 2,440 additional minutes
   regardless of rule. `[CODE]` `Accommodation.GetExtraTimePercent/ApplyExtraTime` (legacy),
   `AutoBooker2Manager.CalculateExtraTimeAdditionalMinutes` (Booker2)
5. **Break time uses the same method vocabulary as extra time, plus an "ignore if checked" override and an
   optional cap.** Each break-time special-accommodation rule can specify `mintesttime` (don't grant a break
   below this class duration), `max` (cap the resulting break minutes), `ignoreifcheckedcontrolid`/
   `ignoreifcheckedvalue` (skip entirely if another named accommodation control is present with a matching
   value), in addition to the same `type`/`flattimetext`/`flattimeamount`/`secondcid` vocabulary as extra time.
   `[CODE]` `Booker.CalculateBreakTime`, `AutoBooker2Manager.CalculateBreakTimeAdditionalMinutes`
6. **If multiple extra-time or break-time rules match a student's accommodations, the largest result wins** —
   both engines compute every matching rule's result and take the maximum, not the sum. `[CODE]`
   `Booker.CalculateExtraTime(classDurationInMinutes, IList<AccommodationBasic>, ...)` (`.Max()`)
7. **Special-accommodation rules apply in a fixed priority order governed by `SpecialAccommodationTypeOrder`**
   (legacy) / `eSpecialAccommodationType`'s declared `OrderNum` + an apply-method bucket (Booker2):
   `SnapTime` → (bucketed) `Extra_Time` → `Breaks` → `AddIcon`/`EmailCoordinator`/`TimeOfDay` →
   `MaxPerDay`/`DaysRest` → `StartEndOfDaySlide`, with `AfterPotentialBookingFound` (start-time rounding to the
   nearest 5 minutes) always applied last, after a potential slot is found. `CantBookOnline` is a terminal rule:
   as soon as it is encountered, the whole rule-application function returns `null` (no booking), independent of
   ordering with any other rule. `[CODE]` `Booker.ApplySpecialAccommodationRules`,
   `AutoBooker2Manager.SetupSpecialAccommodationActionsRequired`
8. **A special-accommodation rule can target a *second* control instead of the one it's nominally keyed to** —
   `Breaks` rules with no direct accommodation match but a configured `secondcid` fall back to that second
   control (used for "if student has accommodation X, grant break time keyed off the *value* of accommodation
   Y"). `[CODE]` `Booker.ApplySpecialAccommodationRules`
9. **Virtual rooms may be double-booked by design; regular rooms may not.** When searching for a slot, virtual
   and super-virtual rooms (`RoomType.VirtualRoom/SuperVirtualRoom`) are allowed to host multiple simultaneous
   sittings (used for "no physical room needed" accommodation delivery, e.g. extended-time-only bookings),
   while `RegularRoom` bookings are checked against existing room double-booking before being offered. `[CODE]`
   `Booker.FindPotentialTestBookings`, `TryToBookRoomRoomUsage`
10. **Room selection can be restricted by campus, and can map one "home" room's availability onto several
    physical rooms.** `(TESTBOOKING|EXAMBOOKING)_RestrictCoursesToCampus(_EnableMatchCampusToRoom)` filters the
    candidate room pool to the course's own campus; `TESTBOOKING_RoomAvailabilityMappings` (or, if absent, a
    single `OverrideRoomAvailabilityPid`) lets several rooms share one "availability calendar" room's schedule
    rather than each needing its own. `[CODE]` `AutoTestBookingManager.TryToFindBooking`,
    `Booker.GetAvailabilitySchedule(overridePid, ...)`
11. **Rooms are scored and ranked by how well they match required assets, not just filtered.** `GetRoomScore`
    penalizes rooms missing a required asset and rewards (negatively weights, i.e. prefers) rooms that support
    exactly what's required without excess; super-virtual rooms are always scored lowest-preference (`-100`)
    so a true physical/virtual match is tried first. `[CODE]` `AutoBooker2Manager.GetRoomScore`
12. **A test rule can require the booked slot to overlap the original class time by a minimum window, or can
    search a bounded range of minutes before/after the class time instead.** `TestRule.EnforceOverlapWithClassTime`
    switches between these two search strategies; rules can independently allow/exclude virtual vs. non-virtual
    rooms and can be configured to shift a found time to align with a room's start/end-of-day availability
    boundary (`ShiftTimeToMatchStartOfDay/EndOfDay`) or around other courses' timetables
    (`ShiftTimeAroundTimetable`). `[CODE]` `TestRule`, `Booker.FindPotentialTestBookings`
13. **An instructor's exam-upload cannot proceed without an acknowledgement, if the setting requires one.**
    When `INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests` is on, the instructor must select Yes/No
    (mapped to `eInstructorAcknowledgedCode.Yes`/`No`, stored as single printable characters 'Y'/'N' — the
    enum's numeric values are literally the ASCII codes of those characters) either once per upload session or
    once per student (`INSTRUCTOR_InstructorConfirm_ConfirmEachStudent`), persisted to
    `appointmentcourses.InstructorAcknowledgeValue/InstructorAcknowledgeDate`, before the file upload step runs.
    `[CODE]` `user_instructor_ExamUpload.cs`, `eInstructorAcknowledgedCode`
14. **Proctor/Reader/Scribe are three labels over one underlying staff-record mechanism**, distinguished only by
    which user-group list and ID prefix (`P`/`R`/`S`) `CreateProctor`/`CreateReader`/`CreateScribe` pass into one
    shared private helper — there is no separate table or type hierarchy per sub-type beyond `eProctorSubType`
    labelling. `[CODE]` `TestProctorManager`
15. **A sitting is the unit of invigilation, not of booking** — one `Sitting` (room + scheduled/actual time +
    invigilator + pay info) can have multiple test appointments linked to it via
    `SittingManager.SetSittingOnAppointment`, modelling one proctor covering several students' accommodated
    tests in the same room/block rather than one proctor per student. `[CODE]` `SittingManager`,
    `SittingBase`/`Sitting`
16. **The seat/room picker is narrowed by test type, then widened by a staff user's personal room-group
    preference.** `TestExamSeatManager.LoadAllowedSeats` first restricts to rooms the auto-booker itself would
    consider available for Midterm or Final (unless `AllRooms` is requested, which skips the type filter
    entirely), then unions in any rooms from the groups listed in the per-user setting
    `SETTING_Tests_RoomGroupsToShow`. `[CODE]` `TestExamSeatManager.LoadAllowedSeats`
17. **Each booked test can carry a snapshot of accommodations actually used that differs from the student's
    standing accommodation record, with an explicit discrepancy flag.** `AccommodationForTest.Discrepency`
    (plus a free-text `DiscrepencyMessage`) lets staff see when what was applied to a specific booking no longer
    matches the student's current approved accommodations (e.g. after a later accommodation change). `[CODE]`
    `AccommodationForTest`
18. **Several high-impact booking gates stack on top of each other and must all pass**: the student must be
    within the global registration date window (if enforced), the course must be in scope by
    `eCourseUsageType`'s date-extension rule (M11), the student must not hold a `CantBookOnline` special
    accommodation for the course, any configured custom-SQL eligibility check must return true, and (for exams)
    the course may additionally require an approved accommodation-letter request, a generated LOA, and/or
    instructor confirmation of LOA receipt before booking is allowed at all. `[CODE]` Setting enum values
    `EXAMBOOKING_OnlyAllowBookingForCoursesThatHave*`

### Business rules — confirmed/refined against the live database (Phase 4)

19. **The live database confirms the exact SQL behind the computed booking status shown on grids.**
    `LoadTestsExams`, `LoadTestsExams2`, and the parameter-free view `testsexams` all compute an identical
    `Status` expression: no matching student attendee → "No students"; a dropped registration
    (`registrationstatus=2`) → "Dropped"; a cancelled appointment → "Cancelled"; a no-show attendee →
    "No-show"; `appcode=-1` → "Tentative"; an `accommodationsapproval` row dated after the appointment's own
    last-modified date → "Accommodations modified"; otherwise → "Booked" — a 1:1 match to `eTestBookingsStatus`
    (CW-M08-040). All three objects' WHERE clauses require a real appointment row to exist at all, so the
    "class test defined but nothing booked yet" state is structurally never produced by this query family
    (the dead `WHEN a.AppointmentID IS NULL THEN 'New'` branch they all also contain can never be reached, for
    the same reason). `[CODE: dbo.LoadTestsExams, dbo.LoadTestsExams2, dbo.testsexams]`
20. **"Accommodations modified" is detected by comparing two dates, not a dedicated flag column.** A booking is
    flagged `AccommodationsModified` when the student has an `accommodationsapproval` row dated later than the
    appointment's own last-modified date (`appointmentsmodifieddates`/`AppointmentsLastDateModified`) — i.e. the
    student's accommodations were approved/changed strictly after this specific booking was last touched.
    `[CODE: dbo.LoadTestsExams2]`
21. **`AccommodationForTest`'s "snapshot" is not a separate table — it is two `varbinary` columns directly on
    the booking row.** `AppointmentCourses.testnote` (surfaced everywhere in the grid queries as
    "ExamAccommodations") and `AppointmentCourses.studentnote` (surfaced as "AccommodationGroups") hold the
    per-booking accommodation snapshot described in Business rule 17; the module's generic staff free-text note
    is the separate `AppointmentCourses.privatenote2` column. A further column, `AppointmentCourses.autobookingnotes`
    (varchar), is a strong structural candidate for where the auto-booker's human-readable special-accommodation
    adjustment explanation (Business rule 7) is persisted per booking, though no C# write call to this specific
    column was traced in this pass. `[CODE: table dbo.AppointmentCourses]` / `[INFERRED]` (autobookingnotes' writer)
22. **"Test picked up" bookkeeping is modelled at two levels but, in the live data, only ever used at one.** Both
    `Exams` (class-test level) and `AppointmentCourses` (per-booking level) carry parallel
    `testpickedupdate`/`testpickedupnote` columns, but every one of `AppointmentCourses`' 70,850 live rows has
    `testpickedupdate=NULL`, while `Exams.testpickedupdate` has real values (most recent 2024-05-17) — staff
    record a test's physical pickup once per class test, never once per student booking, despite the schema
    supporting the latter. `[CODE: tables dbo.Exams, dbo.AppointmentCourses — 06/07 row-count and last-modified export]`
23. **An exam status can be configured to be hidden from the student-facing UI.** `ExamStatusLookup.HideFromStudent`
    (bit) lets staff mark specific statuses (of the 6 currently configured institution-wide) as staff-only —
    not previously documented. `[CODE: table dbo.ExamStatusLookup]`
24. **A sitting tracks the invigilator's actual worked time separately from the sitting's own actual occupancy
    window.** `ExamSitting` carries both `actualtimein`/`actualtimeout` (the sitting's own observed start/end)
    and a second, independent pair, `actualinvigilatortimein`/`actualinvigilatortimeout`, specifically for the
    invigilator's clocked hours (alongside `rateofpay`/`paymethod`/`PayDate`) — the two can legitimately differ,
    e.g. an invigilator clocking in before the first student arrives. `[CODE: table dbo.ExamSitting]`
25. **`LoadTestsExams`'s "FastLoad" variant is a live, self-triggering optimization, not a disconnected dead
    proc.** `LoadTestsExams` itself checks a configurable cutoff date (a `miscsafedate` row keyed
    `'AppFastLoadCutoffDate'`, maintained via `sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate`) and, when the
    requested `@startdate` is on/after that cutoff, internally `EXEC`s `LoadTestsExamsFastLoad` against a
    parallel set of `*FastLoad` cache tables instead of running the full query — which is why no C# caller was
    found for `LoadTestsExamsFastLoad` directly: it is only ever invoked from inside `LoadTestsExams` itself, in
    T-SQL. `[CODE: dbo.LoadTestsExams, dbo.LoadTestsExamsFastLoad, dbo.sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate]`
26. **A newer "LoadTestsExams2" generation of the booking-grid queries was deployed to the database but never
    wired into the application — the old generation it was meant to replace no longer exists.**
    `TestExamBookingViewDAO`'s live methods backing `ITestExamBookingView.LoadTestsFull/LoadTestsSmall/
    LoadClassTestDefinitionsSmall(WithExtendedInfo)/LoadTestFullByAppId/LoadTestSmallByAppId/
    LoadClassTestDefinitionSmallByExamId(WithExtendedInfo)` (CW-M08-031/032) still hard-code calls to
    `sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`(`ByAppId`)/`ClassTestDefinitions`/
    `ClassTestDefinitionWithExtendedInfo`(`ByExamId`) — **none of which exist anywhere in the live database**
    (checked against the complete live object inventory of 189 procs/views/functions; only
    `sp_TestBooking_UnbookedStudents` and `sp_TestBooking_UnbookedFinalExams` survive of the whole
    `sp_TestBooking_*` family). A richer successor procedure, `LoadTestsExams2` (adds sitting/room/invigilator
    display columns and a test-type filter), does exist live and is referenced by name from a sibling
    `QueryStorageTestExamBookingView` constants class in the same source folder — but that constants class is
    itself referenced by nothing else anywhere in the decompile. Net effect: every one of those specific
    "staff exam-management grid" read operations would throw a SQL "could not find stored procedure" error if
    invoked today, which corroborates — and sharpens — Open question 1's finding of no UI caller: even a
    hypothetical desktop-client caller would fail against the current schema. By contrast,
    `LoadUnbookedStudentsSmall`/`LoadUnbookedTestExamStudents` (CW-M08-033/034) both call the still-live
    `sp_TestBooking_UnbookedStudents` directly — the *same* proc backs both features, which differ only in which
    DTO the result is mapped to — and `TestExamBrowserManager`/`ITestExamBrowser.LoadTestExamRows` (CW-M08-036)
    is backed by the still-live `LoadTestsExams`, so those paths remain functional.
    `[CODE: Common.DAO.Impl/AppointmentsTestBooking/TestExamBookingViewDAO.cs + QueryStorageTests/*, live sys.objects inventory]`
27. **A complete, separate legacy "TestBooking" product schema sits dormant in the database, fully retired.**
    Six tables (`TestBooking_Student`, `TestBooking_Student_External`, `TestBooking_TestRequest`,
    `TestBooking_TestRequestBooked`, `TestBooking_TestRequest_History`, `TestBooking_Cancellation`) and four
    views built on them (`TestBooking_Active_External_Students`, `TestBooking_Active_Internal_Students`,
    `TestBooking_TestBooked_4_Viewing`, `TestBooking_TestRequest_4_Viewing`) model an entire older
    test-request/booking/invigilator-assignment workflow, complete with its own student/external-institution/
    sign-posted/cancellation concepts — every one of the six tables has **0 rows** live, and none of the four
    views has any caller anywhere in the decompiled C#. This is almost certainly the data side of the
    already-noted `ClockWorkWebAPI/TestBooking/Booker.cs` legacy code copy (pain point 2) — a predecessor system
    fully superseded by the `exams`/`examsitting`/`examrequest` schema, never cleaned out of the live database.
    `[CODE: tables/views listed above — 04/06 live export]`
28. **`accommodations.showonletter` is a bitmask, and bit value 2 marks an accommodation as "test-related."**
    `sp_TestBooking_UnbookedFinalExams` (the final-exams nag-list feature, CW-M08-039) only includes a
    student/course pair if the student holds at least one accommodation with `(showonletter & 2) = 2` — cross-ref
    M04 for the full bitmask meaning. `[CODE: dbo.sp_TestBooking_UnbookedFinalExams]`
29. **`Exams.filename` is not a file name in current use — it is read as the class's location text.** Despite
    its name (and despite `ExamFiles.filename` being the real uploaded-file-name column), both
    `LoadTestsExams2` and `CUSTOM_LoadTestsExams2` select `e.filename AS classlocation`. `[CODE: dbo.LoadTestsExams2]`
30. **`sp_Instructor_LoadExamsWithStudentsOnUpcomingDate` is a staff worklist report with no caller anywhere in
    the decompiled application.** Parameterized by a days-ahead window, final-vs-midterm, and two yes/no
    filters ("has the instructor submitted a file/comment yet" — via `exams.usercomment`/`examfiles` existence;
    "has the instructor submitted their per-exam dynamic form yet" — via an `instructordata`/InstructorPM row
    existing for the exam, see M16), it produces exactly the kind of "exams coming up in the next week that
    still need instructor follow-up" list a staff reminder process would use — but no `.cs` file anywhere in
    this decompile calls it by name. It most likely is consumed directly by an external report, SQL Agent job,
    or BI tool outside the traced application tier. Cross-ref M12 — the "has the instructor submitted their
    form" half reads M12's own per-exam dynamic-form data. `[CODE: dbo.sp_Instructor_LoadExamsWithStudentsOnUpcomingDate]`
    / `[NEEDS-HUMAN]` (actual consumer — see Open questions)

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **ClassTestBase/ClassTest** (table `exams`) | ExamId | int (PK) | Identity (aliases `Id`) | required | |
| | StartDateTime/EndDateTime | DateTime | The class's own scheduled test window | required | |
| | ExamType | `eClassTestType` | Midterm / FinalExam | required | |
| | Course | LookupCourseBase | FK (M11) | required | |
| | Location, ExternalExamId | string | | optional | |
| | TestDeliveredMessage, TestPickedUpDate/Note | — | Physical-paper-test lifecycle | optional | `ClassTest` only |
| | InstructorContactedDate/Note | — | Staff follow-up bookkeeping | optional | `ClassTest` only |
| | InstructorAcknowledged | char? | Y/N/Unknown (ASCII-coded) | optional | see Business rule 13 |
| | Description, PrivateNote | string | | optional | |
| **Test/TestBase** (table `appointments`+`appointmentcourses`, extends `BaseExtendedAppointment`) | (appointment fields) | — | Start/end/room/attendees inherited | required | M05 base |
| | ClassTestInfo | ClassTestBase | The class test this booking is against | required | |
| | StudentClassTestInfo | StudentClassTestBase | Per-student/course link row | required | |
| | BreakTimeMinutes | int | Applied break time | optional | `Test` only |
| **StudentClassTestBase/StudentClassTest** (table `appointmentcourses`) | AppointmentCourseId | int (PK) | Identity | required | |
| | Course | LookupCourseBase | FK (M11) | required | |
| | ExamStatus | ExamStatus (lookup) | Current status of this booking | optional | not a fixed C# enum |
| **ExamStatus** (table `examstatuslookup`) | ExamStatusLookupId | int (PK) | | required | institution-configurable lookup list |
| | Title, ColourArgB | string, int | Display label + grid colour | optional | |
| **Sitting/SittingBase** (table `examsitting`) | SittingId | int (PK) | Identity | required | |
| | Room | AppointmentRoom | FK (M06) | optional | |
| | Location, Title | string | | optional | |
| | ExamDate | DateTime | | required | |
| | Invigilator | PersonBase | FK to a Proctor-type person | optional | |
| | ScheduledStartDateTime/EndDateTime | DateTime? | Planned window | optional | |
| | ActualTimeIn/Out | DateTime? | Actual invigilation window | optional | `Sitting` only |
| | InvigilatorConfirmed | int | Confirmation flag/level | optional | `Sitting` only |
| | RateOfPay, PayDate | double, DateTime? | Pay bookkeeping | optional | `Sitting` only |
| | Cancelled, IsPrivate | bool | | optional | |
| | VirtualMin/MaxDateTimeFromBookings | DateTime? | Computed span across linked bookings for virtual rooms | optional | `Sitting` only |
| **Proctor** (extends `StaffWithCommonInfo`, M01 `people` table) | (person fields) | — | Inherited staff record | required | |
| | (no extra fields — `eProctorSubType` is metadata about *which creation method* was used, not a stored field on this class) | | | | |
| **ExamRequest** (table `examrequest`) | ExamRequestId | int (PK) | Identity | required | |
| | Course | LookupCourseBaseWithPrimaryInstructor | FK (M11) | required | |
| | Student | PersonBase | FK (M01) | required | |
| | DateEntered | DateTime | | required | |
| | InstructorName/Email | string | Free-text, may not match a real `LookupInstructor` | optional | |
| | AccommodationsSelected | List\<AccommodationData\> | cross-ref M04 | optional | |
| | ClassTestStartDateTime/EndDateTime, ClassTestDescription | — | Student-reported class info | optional | |
| | InstructorSubmittedDescription | string | | optional | |
| **AccommodationForTest** | DynamicFieldData | DynamicData | cross-ref M16 | required | |
| | UseForTest | bool | Whether this accommodation applies to this specific booking | required | |
| | Discrepency, DiscrepencyMessage | bool, string | See Business rule 17 | optional | |
| **ExamFile** (table `examfiles`) | ExamFileId | int (PK) | Identity | required | |
| | (binary file fields) | — | cross-ref M17 file storage | required | |
| **TryToBookContext** (Booker2, not persisted) | PersonId, LuCourseId, ClassTestDate, ClassStartTime, ClassTestMinutes | — | The ask | required | |
| | AccommodationsToUse | List\<TryToBookAccommodationToUse\> | | optional | |
| | CourseCampus | string | | optional | |
| **TryToBookResult** (Booker2, not persisted) | PotentialBookings | List\<TryToBookPotentialBooking\> | Ranked candidate slots | optional | |
| | Failures/Warnings | List\<TryToBookFailure/Warning\> | Structured reasons | optional | |
| | Messages/DebuggingLogItems | List\<string\> | Free-text trace | optional | |
| | IconIdsToBookWith, AppliedBreakMinutes | — | Side-effects of rule application | optional | |

```mermaid
erDiagram
    LOOKUP_COURSE ||--o{ CLASS_TEST : "exams.lucourseid (soft — no FK constraint)"
    CLASS_TEST ||--o{ TEST : "appointments.examid (FK_Appointments_Exams_examid)"
    TEST ||--|| APPOINTMENT : "extends (M05) — appointments.appointmentid (PK)"
    TEST ||--|| STUDENT_CLASS_TEST : "appointmentcourses.appointmentid (FK_AppointmentCourses_Appointments)"
    STUDENT_CLASS_TEST }o--o| EXAM_STATUS : "appointmentcourses.examstatuslookupid, nullable (FK_appointmentcourses_teststatus)"
    TEST }o--o| SITTING : "appointments.sittingid, nullable (soft — no FK constraint)"
    TEST }o--o| APPOINTMENT_ROOM : "appointment's own room (M06, via caching_appointments.roompid) — distinct from a Sitting's room"
    SITTING }o--o| PROCTOR : "examsitting.invigilatorpid -> people.personid (soft — no FK)"
    SITTING }o--o| APPOINTMENT_ROOM : "examsitting.roompid -> people.personid (soft — rooms are People rows, M06)"
    TEST ||--o{ EXAM_FILE : "examfiles.examid (FK_exams_examfiles)"
    LOOKUP_COURSE ||--o{ EXAM_REQUEST : "examrequest.lucourseid (soft — no FK; keyed to the course, not to a CLASS_TEST row)"
    EXAM_REQUEST }o--o| TEST : "examrequest.appointmentid, nullable (soft — set only once staff manually books the request)"
    EXAM_REQUEST ||--o{ EXAM_REQUEST_ACCOMMODATION : "examrequestaccommodations.ExamRequestId (soft — no FK constraint)"
    EXAM_REQUEST }o--|| PERSON_STUDENT : "examrequest.personid (soft — no FK, M01)"
    TEST }o--|| PERSON_STUDENT : "attendees.personid, via Attendees (M05/M01)"
```

`ACCOMMODATION_FOR_TEST` (Business rule 17) is deliberately **not** a box in this diagram: the live schema
confirms it is not a separate table at all, just the `testnote`/`studentnote` (varbinary) columns living
directly on `STUDENT_CLASS_TEST` (table `appointmentcourses`) — see Business rule 21. `[CODE: table dbo.AppointmentCourses]`
`APPOINTMENT_ROOM` is M06's room catalog (also just `People` rows in a room-type group); a booked test can be
tied to a room two different ways that are **not** the same thing — the appointment's own room (general M06
room assignment, via a `caching_appointments` cache table) and, separately, whichever room the *sitting*
it's linked to was given (`examsitting.roompid`) — confirmed by `LoadTestsExams`/`LoadTestsExams2` joining both
independently. `[CODE: dbo.LoadTestsExams, dbo.LoadTestsExams2]`

### Entity <-> table mapping

| Conceptual entity | Real table(s) | PK | Notes |
|---|---|---|---|
| `LOOKUP_COURSE` | `LUCourses` (M11) | `LUCourseID` | Cross-ref M11; not re-documented here. |
| `CLASS_TEST`/`ClassTestBase` | `Exams` | `examid` | `lucourseid` is a plain int column, no FK constraint to `LUCourses`. `filename` column is read as "classlocation" in `LoadTestsExams2`, not an actual file name (Business rule 29). |
| `TEST`/`TestBase` | `Appointments` + `AppointmentCourses` | `Appointments.AppointmentID`; `AppointmentCourses.AppointmentCourseID` | `Appointments.examid` is a real, enforced FK to `Exams.examid`. `Appointments.sittingid` is a plain nullable int, no FK to `ExamSitting`. |
| `STUDENT_CLASS_TEST`/`StudentClassTestBase` | `AppointmentCourses` | `AppointmentCourseID` | `ExamStatusLookupId` is a real, enforced FK (nullable). `testnote`/`studentnote` = the `AccommodationForTest` snapshot (Business rule 21); `privatenote2` = generic staff note; `autobookingnotes` = likely auto-booker explanation text (Business rule 21); `testpickedupdate`/`testpickedupnote` exist but are unused in practice (Business rule 22). |
| `EXAM_STATUS`/`ExamStatus` | `ExamStatusLookup` | `ExamStatusLookupId` | Only 6 rows configured live. Carries `HideFromStudent` (Business rule 23), not previously documented. |
| `SITTING`/`SittingBase` | `ExamSitting` | `sittingid` | **0 rows live** — see Usage signals below. `invigilatorpid`/`roompid` are plain int columns into `People`, no FK constraints. Carries a second actual-time pair for invigilator pay (Business rule 24) and a `paymethod` int column not previously documented. |
| `PROCTOR`/`Proctor` | `People` (M01) | `PersonID` | Cross-ref M01; `eProctorSubType` is metadata about creation method only, confirmed by `Groups.description IN ('invigilator','invigilators','proctor','proctors')` lookups inside `LoadTestsExams`/`LoadTestsExams2`/`testsexams`. |
| `EXAM_FILE`/`ExamFile` | `ExamFiles` | `examfileid` | Real, enforced FK `examid -> Exams.examid`. **12,961 rows live.** |
| `EXAM_REQUEST`/`ExamRequest` | `ExamRequest` | `ExamRequestId` | **0 rows live.** No FK constraints at all (personid/lucourseid/appointmentid are all soft/plain int columns) — confirmed by a repo-wide check of the live FK list. |
| `EXAM_REQUEST_ACCOMMODATION`/`AccommodationData` (for a request) | `ExamRequestAccommodations` | `ExamRequestAccommodationId` | **0 rows live** (follows from `ExamRequest` itself being empty). Just an `ExamRequestId`+`controlid` pair, no FK constraints. |
| `APPOINTMENT_ROOM` | `People` (M01/M06 — rooms are People rows) | `PersonID` | Two independent links exist for a given test: the appointment's own room (general M06 assignment) and the sitting's room (`examsitting.roompid`) — see note under the diagram. |
| `AccommodationForTest` | *(not a table)* | — | See note under the diagram and Business rule 21. |
| — | `UserInstructor`, `LUCourseAltContact`, `lucoursealternatecontact` | — | M12-owned/adjacent; not part of this module's own ER — see M12's module file. |

### Usage signals (live DB snapshot, 2026-11)

Row counts confirm which parts of this module are actually exercised in production versus fully dormant:

| Table | Row count | Reading |
|---|---|---|
| `Exams` | 26,235 | **Live, heavily used.** `lastmodified` most recent 2025-12-28. |
| `ExamFiles` | 12,961 | **Live, heavily used.** |
| `AppointmentCourses` | 70,850 | **Live** (M05/M08 shared). |
| `ExamStatusLookup` | 6 | Live — a small, institution-curated lookup list, not a large catalog. |
| `AppointmentsFastLoad` | 254 | Live but small — a short rolling cache window, not a full mirror. |
| `ExamSitting` | **0** | **Confirmed unused.** The entire Sitting/invigilation-block feature (CW-M08-027–030, Proctor/Reader/Scribe-to-sitting assignment) has never produced a row in production, despite being fully implemented in code. |
| `ExamRequest` / `ExamRequestAccommodations` | **0 / 0** | **Confirmed unused.** The student exam-request pre-booking-ask flow (CW-M08-006/007) has never been used in production. |
| `ExamsFastLoad` / `AppointmentCoursesFastLoad` | 0 / 0 | Empty at snapshot time, but structurally live — these back the internal FastLoad routing in `LoadTestsExams` (Business rule 25); likely a rolling/transient cache rather than a genuinely unused feature. `[INFERRED]` |
| `ExamImportLog` / `ExamImportLogCode` | 0 / 0 | Present but unused; the only C# reference is from the cross-cutting duplicate-course-merge utility (`MergeDuplicateCoursesManager`/`eClockWorkTable`), not from any exam-booking workflow — likely a vestigial hook for a never-exercised merge scenario rather than a dedicated M08 feature. `[CODE]` |

This directly answers the module's own Open question 1 in spirit: not only is there no UI caller for the staff
exam-management grids, but the entire Sitting and ExamRequest feature families — which those grids and several
other features are built to manage — have **zero rows of real usage** to manage in the first place.

## Statuses and state machines

**`eClassTestType`**: `Unknown`, `Midterm` (=78/'N'), `FinalExam` (=70/'F'). `[CODE]`

**`eTestExamSettingType`**: `Midterm`, `Final` — a parallel enum that maps 1:1 onto `eClassTestType` via
`TestExamSettingTypeAttribute`, used wherever the auto-booker needs "which setting namespace" (`TESTBOOKING_*`
vs `EXAMBOOKING_*`) rather than the raw test-type value. `[CODE]`

**`eProctorSubType`**: `Proctor`, `Reader`, `Scribe`. `[CODE]`

**`eTestExamSeatType`**: `Midterm`, `Final`, `AllRooms`. `[CODE]`

**`eAutoTestBookingContext`**: `Unknown`, `StudentBooking`, `StaffBooking` — selects which settings/behaviour
variant the auto-booker uses (e.g. staff bookings don't require accommodations to proceed). `[CODE]`

**`eTestBookingTestType`** (legacy helper, narrower than `eClassTestType`): `Unknown`, `Midterm`, `FinalExam`. `[CODE]`

**`eInstructorAcknowledgedCode`**: `Invalid` (0), `Unknown` (63, `'?'`), `Yes` (89, `'Y'`), `No` (78, `'N'`) — values
are literally the ASCII codes of the stored single-character flag. `[CODE]`

**`RoomType`** (legacy): `unknown`, `RegularRoom`, `VirtualRoom`, `SuperVirtualRoom`.
**`eRoomType`** (Booker2, same concept): `Unknown`, `RegularRoom`, `VirtualRoom`, `SuperVirtualRoom`. `[CODE]`

**`SpecialAccommodationType`** (legacy): `Unknown`, `Extra_Time`(100), `Breaks`(200), `AddIcon`(300),
`EmailCoordinator`(400), `CantBookOnline`(500), `TimeOfDay`(600), `MaxPerDay`(700), `DaysRest`(800),
`StartEndOfDaySlide`(900), `SnapTime`(1000).
**`eSpecialAccommodationType`** (Booker2, same values, each decorated with an `ApplyMethod` + `OrderNum` via
`SpecialAccommodationTypeAttribute`) — identical member set. `[CODE]`

**`eSpecialAccommodationApplyMethod`** (Booker2 — when in the booking pipeline a rule type fires):
`Unknown`, `OnInvestigatingNewDateOrTime`, `OnInitialization`, `AfterBookingCompleted`,
`PreCheckWhenStudentBooking`, `SnapTime`, `AfterPotentialBookingFound`. `[CODE]`

**`CalculateExtraTimeMethod`** (legacy, nested in `Accommodation`): `Guess`, `MinPerHour`, `Percentage_1_33`,
`Percentage_0_33`, `Percentage_33_0`, `FlatRate`, `MinPerHourInTwoControls`.
**`eExtraTimeType`** (Booker2): `Unknown`, `MinutesPerHour`, `Percent_1_33`, `Percent_0_33`, `Percent_33_0`,
`FlatTime`, `Percent_133_0` (new 7th value, no legacy equivalent). `[CODE]`

**`eBreakTimeType`** (Booker2): `Unknown`, `MinutesPerHour`, `Percent_1_33`, `Percent_0_33`, `Percent_33_0`,
`FlatTime`, `MinPerHourInTwoControls`, `Percent_133_0`. `[CODE]`

**`eTryToBookFailureType`** (Booker2): `Unknown`, `ClassTestIsAHoliday`, `StudentAlreadyBookedATestForThisClassDateTime`,
`NoAccommodationsToUse`, `StudentIsDoubleBooked`.
**`eTryToBookWarningType`**: `Unknown`, `NoAccommodationsToUse`.
**`eTryToBookRuleRoomUsage`**: `UseNone`, `UseVirtualRoomsOnly`, `UseNonVirtualRoomsOnly`,
`UseBothVirtualAndNonVirtualRooms`. `[CODE]`

**`eTestBookingsStatus`** (computed, read-model only — not a persisted lifecycle column): `Unknown`, `Booked`,
`NoStudents`, `DroppedCourse`, `Cancelled`, `NoShow`, `Tentative`, `AccommodationsModified`. `[CODE]`

**`eExamManagementQueryType`**: `Bookings`, `BookingsSmall`, `Calendar`, `ClassTestDefinitions`,
`UnbookedStudents`, `ReportCustom`.
**`eExamManagementViewGroup`**: `Lists`, `CustomLists`, `Calendars`.
**`eExamManagementViewType`**: `GridWithDateNavigator`, `GridNoNavigator`, `Calendar`.
**`eTestExamBookingGridViewType`**: `Unknown`, `Bookings`, `Calendar`, `ClassTestDefinitions`, `UnbookedStudents`. `[CODE]`

**`eTestExamColumnGroup`** (`[Flags]`): `None`, `BaseColumns`(1), `InvigilatorInfo`(2), `AlternateContactInfo`(4),
`InstructorInfo`(8), `CourseInfo`(16), `ClassDateTime`(32), `ActualDateTime`(64), `Accommodations`(128),
`InstructorContactedInfo`(256), `TestPickedUpInfo`(512), `SittingInfo`(1024), `StudentReportedClassTime`(2048),
`AssignedAdvisor`(4096), `BreakMinutes`(8192), `All`(16384). `[CODE]`

**Booking lifecycle (derived — no single persisted "status" enum covers the whole lifecycle; this is the union
of `eTestBookingsStatus` display logic plus the stored booking/cancellation state it's computed from):**

```mermaid
stateDiagram-v2
    [*] --> Requested : Student submits ExamRequest (optional pre-booking ask)
    [*] --> Booked : TryToFindBooking succeeds and is committed (auto) or staff creates Test manually
    Requested --> Booked : Staff manually books from the request
    Booked --> Tentative : Setting (TESTBOOKING|EXAMBOOKING)_BookTestsAsTentative is on
    Tentative --> Booked : Staff confirms
    Booked --> AccommodationsModified : Student's accommodations change after booking (discrepancy flagged)
    Booked --> Cancelled : Staff/student cancels
    Booked --> DroppedCourse : Student drops the course (cross-ref M11 eRegistrationStatus)
    Booked --> NoShow : Student does not attend (staff-marked)
    Booked --> Booked : AutoRescheduleTestOrExam (date/time/room/break-time updated in place)
```

## Workflows

**Auto-booking algorithm (default / Booker2 path), student or staff initiated:**

```mermaid
sequenceDiagram
    actor Caller as Student or Staff
    participant UI as user_test_book / user_test_bookexam (or staff manual-book screen)
    participant Mgr as AutoTestBookingManager.TryToFindBooking
    participant B2 as AutoBooker2Manager.TryToBookTest
    participant DAO as AutoBooker2DAO
    participant DB as SQL Server

    Caller->>UI: choose course + class date/time + accommodations
    UI->>Mgr: TryToFindBooking(testType, staffIsBooking, pid, lucid, ...)
    Mgr->>Mgr: check Setting TESTBOOKING_UseOldPotentialRoomAlgorithm
    alt setting is off (default)
        Mgr->>Mgr: LoadBaseAutoTestBookingSettings (rooms, assets, rules, special accommodations)
        Mgr->>B2: TryToBookTest(context, searchOptions, environment)
        B2->>DAO: DoesStudentHaveAnExistingTestWithClassDateMatching
        alt conflict found
            DAO-->>B2: true
            B2-->>Mgr: Failure: StudentAlreadyBookedATestForThisClassDateTime
        else no conflict
            B2->>B2: check holiday on class date
            B2->>B2: SetupSpecialAccommodationActionsRequired (sort/bucket rules)
            B2->>B2: compute asset/accommodation levels, GetRoomsToInvestigate (score + rank rooms)
            loop per candidate room/time
                B2->>DB: load room + student schedules, apply rules (extra time, break, time-of-day, days-rest, max-per-day...)
                B2->>B2: CantBookOnline rule? -> abort with null
            end
            B2-->>Mgr: TryToBookResult (PotentialBookings ranked, or Failures/Warnings)
        end
    else setting is on (legacy fallback)
        Mgr->>Mgr: TryToFindBookingUsingOldAlgorithm -> FindPotentialBookings -> Booker.FindPotentialTestBookings
        Mgr-->>Mgr: adapt legacy PotentialTest list into TryToBookResult shape
    end
    Mgr-->>UI: TryToBookResult
    UI->>Caller: show potential time(s) / room, or failure reason
    Caller->>UI: confirm
    UI->>Mgr: AutoBookTestOrExam (or TestBookingManager.CreateTest for manual)
    Mgr->>DB: insert appointment + appointmentcourses row
```

**Student self-service booking wizard (midterm test, mirrors exam):**

```mermaid
flowchart LR
    A[Welcome] --> B[SelectACourse]
    B --> C[ClassDateTime]
    C --> D[InstructorInfo]
    D --> E[AdditionalRequirements]
    E --> F[ChooseAccommodations]
    F --> G[SelectYourTestTime]
    G --> H[ConfirmAndComplete]
    G -. TryToFindBooking .-> G
    H -- commit --> I[Test appointment created]
```
Every step's label/instruction text and several steps' visibility are driven by `TESTBOOKING_WizardSetting_*`/
`CustomWizardStepRewording_*` settings; `SelectYourTestTime` can itself be restricted to a staff-curated list of
approved date/times instead of free search, per `(TESTBOOKING|EXAMBOOKING)_AllowStudentToSelectFromApprovedDateTimes`.
`[CODE]`

**Instructor exam-upload with acknowledgement gate:**

```mermaid
flowchart TD
    A[Instructor opens Exam Upload] --> B{Setting INSTRUCTOR_InstructorMustAcknowledgeReceiptOfExamRequests?}
    B -- No --> F[Select file, upload]
    B -- Yes --> C{ConfirmEachStudent?}
    C -- No, once for all --> D[Single Yes/No choice]
    C -- Yes, per student --> E[Yes/No choice per student in list]
    D --> G[Write InstructorAcknowledgeValue/Date to appointmentcourses]
    E --> G
    G --> F
    F --> H[ExamFile stored; upload-complete page shown]
```

## Notifications and documents

- **Student booking confirmation emails**: `(TESTBOOKING|EXAMBOOKING)_Email_StudentBookingConfirmation` (to the
  student) and `..._StudentBookingConfirmationForInstructor` (to the instructor), each with its own
  `..._TemplateRules` mail-merge template rule set — cross-ref M17 for the merge/template mechanism itself.
  `[CODE]`
- **Instructor change notifications**: `INSTRUCTOR_Email_ChangedDateTimeOfTest`,
  `INSTRUCTOR_Tests_EmailOnExamUpdate`/`EmailOnTestUpdate` fire when a booked test's date/time changes (e.g.
  via auto-reschedule). `[CODE]` (setting evidence; trigger call site not traced in this pass — `[INFERRED]`
  that these fire from `AutoRescheduleTestOrExam`/`UpdateTest`.)
- **Special-accommodation coordinator email**: the `EmailCoordinator` special-accommodation type accumulates a
  body of accommodation titles into an `emailBodySb` string builder during rule application
  (`TESTBOOKING_SpecialAccommodationsEmailTemplate`); the actual send is not wired up inside the booker itself
  — it returns the body for a caller to send. `[CODE]`/`[NEEDS-HUMAN]` (confirm who actually sends this and when)
- **Missing-instructor-email fallback notice**: `TESTBOOKING_InstructorEmail_MissingEmailForInstructorEmailTemplate`
  — a template used when a course's instructor record has no email on file. `[CODE]`
- **Accommodation letter**: generated/viewed from `user_test_AccommodationsLetter(s)`, but the template/merge
  logic itself is M17 scope. `[CODE]`

## Permissions and settings

No access-control code was found inside the test-booking WCF service-manager layer itself
(`TestBookingServiceManager`, `AutoTestBookingServiceManager`, etc. are thin pass-throughs) — consistent with the
pattern seen in M11; authorization appears to rely on the page/session-level staff login and the baked-in
"confirm instructor/alt-contact owns this course" checks on specific read operations (CW-M08-005). `[INFERRED]`

Settings catalogued (forwarded to the centrally-merged `settings-catalog.md`) — **over 150 distinct keys** found
under the `TESTBOOKING_*` and `EXAMBOOKING_*` namespaces (near-mirror sets for midterm vs. final-exam booking)
plus the `INSTRUCTOR_*` exam-upload/acknowledgement settings. Highlights beyond those already named in the
Features/Business rules sections:
- `MODULES_ENABLED_TestBooking`/`MODULES_ENABLED_Instructor`/`MODULES_ENABLED_SelfReg` — top-level feature
  on/off switches for the whole module and its neighbours.
- `(TESTBOOKING|EXAMBOOKING)_StudentsAllowedToBookTests/Exams` — per-institution master student-self-booking
  toggle, independent of the module being enabled at all.
- `(TESTBOOKING|EXAMBOOKING)_MaxDuration(UseTimetable)` — a hard ceiling on booked duration, optionally derived
  from the course's own timetable entry instead of a flat number.
- `(TESTBOOKING|EXAMBOOKING)_BufferMinutesPre/Post` — padding added around a booking purely for room-conflict
  checking purposes.
- `(TESTBOOKING|EXAMBOOKING)_NonNegotiableAccommodationCids` — accommodation control-ids that cannot be opted
  out of in the wizard's "choose accommodations" step.
- `(TESTBOOKING|EXAMBOOKING)_SpecialAccommodationsToIgnore` — lets an institution disable specific
  special-accommodation rules without deleting their configuration.
- `TESTBOOKING_RestrictLoginTo`/`INSTRUCTOR_RestrictLoginTo` — scope the self-service/instructor login surface.
- `(TESTBOOKING|EXAMBOOKING)_ErrorMessage_Pilot`/`_ModuleInactive`/`_NoCourses`/`_AccommodationsExpired`/
  `_MissingPerStudentData`/`_NotInRegistrationDateRange` — fully customizable user-facing error copy per
  failure mode, rather than hard-coded strings.
- `SETTING_Tests_RoomGroupsToShow` (an `OldUserSetting`, per-user) — staff user's preferred room-group filter
  for the seat picker (CW-M08-037).
`[CODE]`

## Integrations and jobs

- **M01 (People)** — Proctor/Reader/Scribe are staff-type person records; student bookings link to the core
  person record for attendee/schedule-conflict checks. `[CODE]`
- **M04 (Accommodations)** — every accommodation calculation (extra time, break time, special accommodations,
  `AccommodationForTest` snapshots, `ExamRequest.AccommodationsSelected`) reads from the student's approved
  accommodation data defined in M04. `[CODE]`
- **M05 (Appointments core)** — `Test`/`TestBase` extend the base appointment entities; booking/cancelling a
  test is an appointment create/cancel under the hood. `[CODE]`
- **M06 (Rooms)** — `AppointmentRoom`/seat picking (CW-M08-037/038) is this module's view onto M06's room
  catalog; `IAvailabilityScheduleManager` supplies room availability for Booker2's room-schedule lookups.
  `[CODE]`
- **M11 (Courses)** — class tests and bookings key off `LookupCourseBase`; the "is this course still in scope"
  gate documented in M11 (`eCourseUsageType`) stacks with this module's own registration-date-window settings
  (Business rule 18). `[CODE]`
- **M16 (DynamicForms)** — instructor per-test form data (CW-M08-019) and `AccommodationForTest`'s
  `DynamicFieldData` are DynamicForms-backed. `[CODE]`
- **M17 (Documents/email)** — booking-confirmation emails and accommodation letters are composed/sent through
  the mail-merge/email engines documented there; this module only supplies trigger points and data. `[CODE]`
- **M18 (Reports/dynamic compile)** — the custom-SQL booking-eligibility check and the `CustomTestBookingRulesClass`
  hook points both use the same "compile and run arbitrary code/SQL from a setting" mechanism documented in
  M18. `[CODE]`
- **Housekeeping (job not identified in this pass)** — `ExamFileManager.LoadExamFileIdsOlderThanDate`/
  `LoadExamFileIdsWhereCourseEndDateIsInThePast` look like they feed a scheduled cleanup job, but no caller was
  found in `Common.Core.Jobs`'s `ExecutingJobs/` in this pass. `[NEEDS-HUMAN]`

## DB objects referenced

(Also forwarded for the centrally-merged `db-objects-referenced.md`.)

**Tables:** `exams` (class test definitions), `appointments`/`appointmentcourses` (bookings — note
`InstructorAcknowledgeValue`/`InstructorAcknowledgeDate` columns live on `appointmentcourses`), `examsitting`
(sittings), `examstatuslookup` (exam-status lookup list), `examfiles`, `examrequest`,
`examrequestaccommodations`, `accommodationstest`, `accommodationdata`, `accommodations`,
`accommodationsapproval`, `attendees`, `apps`, `appointmenttypes`/`appointmenttypegroups`,
`appointmentcancelledreason`/`cancelreason`, `appointmentmemos`, `appointmentshowtimeas`,
`appointmentslastdatemodified`, `availabilityschedule`, `courses` (registrations, read-only join, M11),
`lucourses`/`lucoursedata` (read-only join, M11), `timetable` (read-only join, M11), `people`/`peoplegroups`
(read-only join, M01), `dynamiccontrols`/`dynamicscreencontrols` (read-only join, M16).

**Views:** `vinstructorlist`, `vinstructorprimarylist`, `valternatecontactlist` (all read-only joins, M11).

**Functions:** `splitorderids`, `splitstrings` (table-valued, CSV splitting — used pervasively by the
auto-booker to pass id lists into SQL).

**Stored procedures:**
`sp_TestBooking_ClassTestDefinitionByExamId`, `sp_TestBooking_ClassTestDefinitionWithExtendedInfo`(+`ByExamId`),
`sp_TestBooking_ClassTestDefinitions`, `sp_TestBooking_LoadBookingsFull`(+`ByAppId`),
`sp_TestBooking_LoadBookingsSmall`(+`ByAppId`), `sp_TestBooking_UnbookedStudents`,
`sp_TestBooking_UnbookedFinalExams`. All other data access in this module is inline ad-hoc SQL through
`Databases.DatabaseLayer`, matching the pattern found across the rest of the system. `[CODE]`

**Confirmed against the live database (Phase 4) — ⚠ the `sp_TestBooking_ClassTestDefinition*` and
`sp_TestBooking_LoadBookings*` procedures named above do not actually exist in the live database**; only
`sp_TestBooking_UnbookedStudents` and `sp_TestBooking_UnbookedFinalExams` survive. See Business rule 26 for the
full explanation (a stalled migration to `LoadTestsExams2`).

- **`LoadTestsExams`** (stored proc) — the live backing query for `ITestExamBrowser.LoadTestExamRows`
  (CW-M08-036, called from `TestExamBrowserDAO`); one row per booked test/exam appointment with course,
  student, instructor, invigilator, room, accommodation-snapshot, and computed-status columns. Internally
  self-routes to `LoadTestsExamsFastLoad` for date ranges past a configurable cutoff (Business rule 25).
  `[CODE]`
- **`LoadTestsExams2`** — a richer superset of `LoadTestsExams` (adds sitting/room/invigilator display columns,
  a test-type filter, and a dynamic-forms-driven "counsellor" column) deployed live but not actually called
  from anywhere reachable in the application (Business rule 26). `[CODE]`
- **`LoadTestsExamsFastLoad`** — the cache-table (`*FastLoad`) variant of `LoadTestsExams`, invoked only from
  inside `LoadTestsExams` itself via `EXEC`, never directly from C#. `[CODE]`
- **`CUSTOM_LoadTestsExams2`** — a simplified, institution-override-shaped variant of `LoadTestsExams2` (same
  output column shape, but instructor/invigilator/sitting/alt-contact detail blanked out) with no caller found
  anywhere; consistent with the `CUSTOM_*` institution-SQL-override convention used elsewhere (M18), but not
  currently wired up. `[CODE]`
- **`testsexams`** (view) — a parameter-free mirror of `LoadTestsExams2`'s full row shape (no date filter, no
  caller found in C#); most likely intended for direct staff/BI/report consumption against the database.
  `[CODE]`
- **`sittingbookingsminmax`**/**`sittings2`** (views) — `sittingbookingsminmax` groups `appointments` by
  `sittingid` to compute booking/actual min-max spans; `sittings2` joins that onto `ExamSitting` to produce
  `EffectiveScheduledStart/End`. This is the live SQL shape of the `VirtualMin/MaxDateTimeFromBookings` computed
  `Sitting` fields already in this module's Data model. No C# caller found for either view; moot in practice
  today since `ExamSitting` has 0 rows. `[CODE]`
- **`TestBooking_Active_External_Students`**, **`TestBooking_Active_Internal_Students`**,
  **`TestBooking_TestBooked_4_Viewing`**, **`TestBooking_TestRequest_4_Viewing`** (views) — confirmed dead;
  see Business rule 27 (a fully-retired legacy "TestBooking" product schema, 0 rows, 0 callers). `[CODE]`
- **`sp_Instructor_LoadExamsWithStudentsOnUpcomingDate`** — staff worklist report, no caller found anywhere in
  the decompile; see Business rule 30. `[CODE]`
- **`sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate`** / **`miscsafedate`** (table) — maintain the cutoff date that
  drives `LoadTestsExams`'s internal FastLoad routing (Business rule 25). `[CODE]`
- **`instructordata`** (view) — the generic DynamicForms per-type-data view (see M16) instantiated for type
  "InstructorPM"; backs CW-M08-019/CW-M12-017. Confirmed its `appointmentid` column is actually populated with
  the **examid**, not a true appointment id (consistent with the FK `FK_Maininfoinstructorpm_exam` pointing
  `MainInfoInstructorPM.appointmentid -> Exams.examid`, and with `sp_Instructor_LoadExamsWithStudentsOnUpcomingDate`'s
  own join `instructordata id WHERE id.appointmentid=e.examid`). Live and heavily used:
  `MainInfoInstructorPM`=130,721 rows, `OtherInfoInstructorPM`=53,128 rows (both far exceed `Exams`' 26,235 —
  multiple dynamic-form fields are stored per exam); `ImageInfoInstructorPM`/`DateTimeInfoInstructorPM`=0 rows
  (those two field subtypes are simply never configured). `[CODE]`
- **`perinvigilatordata2`** — the same generic per-type pattern for the "invigilator" (Proctor) person type;
  confirmed called from the generic `DynamicFieldDAO`/`QueryStorageDynamicField` (M16). Not duplicated here —
  see M16. `[CODE]`

## UI entry points

(Layout = `[NEEDS-HUMAN]` for all rows — only code-behind/controller classes are confirmed here.)

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/user/test/user_test_Default.aspx.cs` | Student | Test-booking area landing page. `[CODE]` |
| `ClockWorkWeb/user/test/user_test_login.aspx.cs` | Student | Dedicated login gate for the test-booking area (`TESTBOOKING_RestrictLoginTo`). `[CODE]` |
| `ClockWorkWeb/user/test/user_test_book.aspx.cs` | Student | Midterm-test self-service booking wizard; hosts `TryToFindBooking`. `[CODE]` |
| `ClockWorkWeb/user/test/user_test_bookexam.aspx.cs`, `user_test_bookexam2.aspx.cs` | Student | Final-exam self-service booking wizard (two variants found). `[CODE]` |
| `ClockWorkWeb/user/test/user_test_bookexams.aspx.cs` | Student | Plural variant — bulk/multiple-exam booking entry (not deep-dived further). `[CODE]` |
| `ClockWorkWeb/user/test/user_test_AccommodationsLetter(s).aspx.cs` | Student | View/print accommodation letter from the booking area. `[CODE]` |
| `ClockWorkWeb/user/test/user_test_Thankyou.aspx.cs`, `ThankyouExam.aspx.cs`, `ThankyouExam2.aspx.cs` | Student | Wizard completion/confirmation pages. `[CODE]` |
| `ClockWorkWeb/user/test/user_test_Message.aspx.cs` | Student | Generic message/error display page for the booking area. `[CODE]` |
| `ClockWorkWeb/user/test/CourseRegistrationWrapper.cs` | Student | Display wrapper around a course registration for test-booking screens (cross-ref M11). `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_ExamUpload.aspx.cs` | Instructor | Midterm exam-upload flow incl. acknowledgement gate. `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_ExamUploadComplete(2).aspx.cs` | Instructor | Upload confirmation pages. `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_FinalExamUpload.aspx.cs`, `FinalExamUploadChooseCourse.cs` | Instructor | Final-exam upload flow + course picker. `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_UploadedExams.aspx.cs` | Instructor | List of previously uploaded exam files. `[CODE]` |
| `ClockWorkWeb/ctrls/Instructor/CtrlInstructorExamUpload.cs` | Instructor | Reusable exam-upload control (Telerik `RadAsyncUpload`-backed per Phase 1 markup evidence — markup not in this decompile). `[CODE]`/`[NEEDS-HUMAN]` (confirm upload control in the .aspx markup) |
| `ClockWorkWeb/ctrls/Instructor/CtrlInstructorTestExamDynamicFormData.cs` | Instructor | Renders the per-test DynamicForms-driven extra fields (CW-M08-019). `[CODE]` |
| `ClockWorkWeb/user/instructor/StudentInTestWrapper.cs` | Instructor | Display wrapper listing a student's test/exam info on instructor-facing pages. `[CODE]` |
| **Staff exam-management grids** (`eExamManagementViewGroup`/`eTestExamBookingGridViewType`-driven Bookings/Calendar/ClassTestDefinitions/UnbookedStudents screens) | Staff | **No caller found anywhere in `ClockWorkWeb`, `ClockWorkAPI`, or `DynamicScreens` in this decompile** — only reachable through the generic WCF client-manager stack (`Common.ClientManager.Core`/`ClockWorkServer.Client.Services`), which Phase 1 confirmed is WinForms-desktop-client-specific. The desktop client's own screen code was not located in this decompile (see `00-assembly-map.md` open question 1). `[CODE]` (plumbing) / `[NEEDS-HUMAN]` (actual screen) |

## Open questions `[NEEDS-HUMAN]`

1. Where are the staff exam-management grid screens (Bookings/Calendar/ClassTestDefinitions/UnbookedStudents —
   `ITestExamBookingView`, `ITestExamBrowser`) actually presented to staff? No web page, WinForms `Form`, or
   `DynamicScreens` consumer was found in this decompile; they are only reachable through the generic
   WCF-client-manager stack that Phase 1 identified as WinForms-desktop-only, and that desktop client's own
   project was not located. Confirm with staff whether this is a live desktop-client screen, a reporting
   add-on not in this decompile, or effectively unused.
   **Live-database follow-up (Phase 4, partially resolved — sharper, not fully answered):** the specific
   stored procedures the "Bookings"/"ClassTestDefinitions" grid operations call
   (`sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`(`ByAppId`), `sp_TestBooking_ClassTestDefinition*`)
   **do not exist anywhere in the live production database** (checked against the complete 189-object live
   inventory). So even if a desktop-client caller exists, those specific operations would fail outright against
   today's schema. A newer, richer replacement proc (`LoadTestsExams2`) was deployed but the application code
   that would call it is itself unreferenced by anything — an apparently stalled migration. This still doesn't
   locate a live caller, but it substantially strengthens the "effectively unused" hypothesis for at least the
   Bookings/ClassTestDefinitions grid variants (the UnbookedStudents and TestExamBrowser variants, by contrast,
   remain fully functional — see Business rule 26). Still `[NEEDS-HUMAN]` to confirm with staff.
2. `FindPotentialBookingsExplicit`/`FindPotentialBookings` (the legacy-algorithm WCF operations, CW-M08-011) have
   no caller found in `ClockWorkWeb` — confirm whether anything (desktop client, an external integration, a
   report) actually invokes these directly, separately from the `TryToFindBooking`→setting-gated fallback path.
3. Who actually sends the `EmailCoordinator` special-accommodation body (`emailBodySb`) that the booking engine
   builds but does not itself transmit? Confirm the calling code (likely in the manual-booking UI or a
   batch job) that reads this string and emails it.
4. Confirm the trigger point for `INSTRUCTOR_Email_ChangedDateTimeOfTest`/`INSTRUCTOR_Tests_EmailOnExamUpdate`/
   `EmailOnTestUpdate` — evidence is the setting keys only; the actual send call site was not traced in this
   pass.
5. Confirm what scheduled job (if any) consumes `ExamFileManager.LoadExamFileIdsOlderThanDate`/
   `LoadExamFileIdsWhereCourseEndDateIsInThePast` — no caller was found under `Common.Core.Jobs/ExecutingJobs`.
6. Confirm whether UVic currently has `TESTBOOKING_UseOldPotentialRoomAlgorithm` on or off, and why — this
   single setting determines which of the two fully-implemented auto-booking algorithms actually runs in
   production right now.
7. The Telerik `RadAsyncUpload` control's presence in the exam-upload screens could only be confirmed from
   Phase 1's markup-adjacent evidence, not from the code-behind read in this pass (the `.aspx` markup itself is
   not in this decompile per the plan's rule 8) — confirm on a running instance.
8. **[New, Phase 4]** No caller for `sp_Instructor_LoadExamsWithStudentsOnUpcomingDate` (a staff "exams coming
   up in N days that still need instructor follow-up" worklist report) was found anywhere in the decompiled
   application — web, WCF contracts, or `Common.Core.Jobs`. Confirm whether an external report, SQL Agent job,
   or BI tool calls it directly against the database outside the traced application tier, and if so, whether it
   should be formally documented as an integration point in a rebuild. See Business rule 30.
9. **[New, Phase 4]** Is `ExamSitting` (0 rows live) genuinely never used at this institution, or does UVic
   manage invigilator/room assignment for sittings through some other mechanism entirely (e.g. free-text on
   the booking itself, or a spreadsheet outside Clockwork)? If the former, the entire Sitting feature family
   (CW-M08-027–030) is a candidate for simplification or removal in a rebuild. Likewise for `ExamRequest`
   (CW-M08-006/007, also 0 rows) — confirm whether students are ever actually directed to use the
   "request a slot" flow instead of self-booking, or whether it was built but never adopted operationally.

## Pain points and improvement ideas

*(Observations from the code only — not confirmed with staff.)*

1. **Two complete, independently-maintained implementations of the same auto-booking algorithm exist
   side by side** (legacy static `Booker.cs`, ~2,250 lines, vs. `AutoBooker2Manager`, ~2,900 lines), switched by
   a single boolean setting. Any future business-rule change (e.g. a new extra-time formula) has to be
   evaluated for, and potentially ported into, both engines to keep behaviour consistent across institutions
   that may be on either setting value — a significant ongoing maintenance and testing burden a rebuild should
   not inherit.
2. **A third copy of the legacy booking algorithm exists in `ClockWorkWebAPI/TestBooking/Booker.cs`** (noted in
   Phase 1's assembly map as a parallel older business layer) — not traced in depth here, but its mere existence
   alongside the two already documented suggests even more duplication risk than the two covered above.
3. **The `Percentage_1_33`/`Percentage_0_33`/`Percentage_33_0` (and Booker2's `Percent_133_0`) methods all
   compute mathematically equivalent results from differently-scaled raw input** — four configuration options
   that exist only because historical accommodation data was entered in four different numeric conventions.
   A rebuild could normalize to one stored representation (e.g. always "extra fraction, 0–1") and eliminate
   three of the four methods, removing a common source of mis-configuration (entering "33" when the method
   expects "0.33", or vice versa).
4. **The booking engine mutates test duration based on a 5-minute-rounding ceiling hard-coded inline**
   (`ApplyExtraTime`'s `num = 5` rounding constant; Booker2's `RoundDuration`'s `% 5` logic) rather than as a
   configurable setting — any institution wanting 10- or 15-minute granularity cannot configure it.
5. **`eInstructorAcknowledgedCode`'s numeric values are raw ASCII codes of display characters** (63/'?',
   89/'Y', 78/'N') rather than a conventional 0/1/2 enum — functionally fine but an unusual, error-prone pattern
   if extended (adding a new acknowledgement option requires picking an unused printable character, not just
   the next integer).
6. **`eClassTestType`'s values (`Midterm`=78, `FinalExam`=70) are also raw ASCII codes** ('N' and 'F' presumably,
   for a single-character DB column) — the same brittle pattern recurs independently in a second enum in this
   module.
7. **Over 150 near-duplicate settings across the `TESTBOOKING_*`/`EXAMBOOKING_*` namespaces** mirror each other
   key-for-key (e.g. `TESTBOOKING_MaxDuration`/`EXAMBOOKING_MaxDuration`) rather than sharing one
   parameterized-by-test-type setting group — doubles the configuration surface area and the chance of the two
   drifting out of sync for institutions that want midterm and final-exam booking to behave identically.
8. **The custom-SQL eligibility check and the `CustomTestBookingRulesClass` hook points both let an institution
   inject arbitrary executable logic via a setting value** — powerful for customization but a significant
   attack surface/maintainability risk if a rebuild carries the same pattern forward verbatim (same family of
   concern as M18's "Execute C#" report steps).
9. **No access-control/permission check was found inside any of this module's WCF service managers** —
   consistent with the pattern already flagged in M11; if this is intentional (enforcement entirely at the
   page/session layer) it should be explicitly documented, since the WCF surface itself offers no defence in
   depth for a determined caller that can reach it directly (e.g. the desktop client, or any REST-mode consumer).
10. **[Phase 4] A migration to a consolidated booking-grid query was started and then abandoned mid-way.** The
    database has a newer `LoadTestsExams2` proc (and an institution-override shape, `CUSTOM_LoadTestsExams2`)
    plus a C# constants class (`QueryStorageTestExamBookingView`) clearly written to call it — but the actual
    DAO methods still hard-code the old `sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`/
    `ClassTestDefinition*` names, and those old procedures have since been dropped from the live database
    entirely. The result is dead code on both sides: live C# methods calling procedures that no longer exist,
    and a live procedure + a constants class that nothing calls. A rebuild should treat this as one already-
    half-finished piece of technical debt rather than three independent ones.
11. **[Phase 4] A password-reset-by-token mechanism was scaffolded but never finished, mirroring the pattern
    already flagged for `Common.UI.Web.Instructors.Controls`.** `UserInstructor` has `token`/`tokenexpiry`
    columns, and `user_instructor_ChangePwd.cs`/its markup have a `Context.Items["token"]` read plus matching
    `p_token`/`lbl_token` placeholders — but the code never validates against `UserInstructor.token`/`tokenexpiry`
    anywhere; the token value read from `Context.Items` is discarded unused, and the only working submit path
    is the "know your old password" one. See M12 for the fuller picture of this table (1 row live).
12. **[Phase 4] An entire predecessor "TestBooking" product schema (6 tables, 4 views, all confirmed 0 rows) was
    never cleaned out of the live database** — see Business rule 27. Harmless at runtime, but one more thing a
    schema-level rebuild assessment has to recognize as noise rather than a feature to reproduce.
