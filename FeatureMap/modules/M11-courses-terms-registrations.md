# M11: Courses, terms and registrations

Status: done | Sources: `Common.Public/.../Entities/Academic`, `Entities/CourseRegistrations`, `Entities/LookupCourses`
(incl. `LookupCourses/Management`, `LookupCourses/ExtendedDataSyncData`), `Common.Core/.../Core/Academic`,
`Core/CourseRegistrations`, `Core/LookupCourses`, `Common.ICore/ICore/Academic`, `ICore/CourseRegistrations`,
`ICore/LookupCourses`, `Common.DAO`+`Common.DAO.Impl` `Academic`/`CourseRegistrations`/`LookupCourses`
(incl. `LookupCourses/Management`), `Common.Core/.../Core/Departments`, `Common.ICore/ICore/Departments`,
`Common.DAO(.Impl)/.../Departments`, `ClockWorkServer.Contracts` (`IAcademicTerm`, `ISession`,
`ICourseRegistration`, `ILookupCourse`, `ILookupInstructor`, `ILookupSubject`, `IAlternateContact`,
`ILookupTimetableItem`, and the `DTO/Academic`, `DTO/CourseRegistrations`, `DTO/LookupCourses`, `DTO/Department`
folders), `ClockWorkServer.Common.Services.Impl` (`AcademicTermServiceManager`, `CourseRegistrationServiceManager`,
`LookupCourseServiceManager`, and the Session/Instructor/Subject/AlternateContact/TimetableItem service managers),
`Common.Core.Mappers` equivalents, `ClockWorkWeb` UI code-behind under `ctrls/Courses`, `ctrls/Instructor`,
`user/SelfRegC`, `user/instructor`, `Common.UI.Web.AccommodationsRequest`, `Common.UI.Web.Instructors`. |
Coverage: 86 of 86 WCF service operations mapped across 8 service contracts (`IAcademicTerm` 5, `ISession` 11,
`ICourseRegistration` 18, `ILookupCourse` 15, `ILookupInstructor` 17, `ILookupSubject` 7, `IAlternateContact` 11,
`ILookupTimetableItem` 2), plus 6 local-only `ISemesterManager` operations (no WCF contract — see §Open questions)
and 5 local-only `IDepartmentManager` operations (no WCF contract, and no consumer at all — see Department below).

## Purpose

This module is the read-mostly catalog of **what a course/section/term IS** at the host institution — subjects,
courses, sections, timetables, instructors and secondary contacts, the recurring academic-term calendar — and
the record of **a given student's registration in a given course**, including the lifecycle timestamps around
that course's accommodation letter (issued/returned/last-viewed). It underpins almost every other scheduling
module: test/exam booking (M08), accommodation requests and letters (M04), the instructor portal (M12),
notetaking/tutoring (M13) and alt-format (M14) all select "this student's courses" or "this instructor's
courses" through the managers documented here. `[CODE]`

The course/term/registration data itself is **not entered by Clockwork staff** in the normal case: it arrives
from the university's SIS/registrar via an external nightly sync process, covered separately in **M19 (Data
sync/integration)**. This module owns the resulting lookup tables and the read/query/manual-override operations
on top of them, not the sync mechanism. `[CODE]`/`[INFERRED]`

## Actors and roles

- **Student** — sees their own course list (current/past terms), which accommodation letters have been issued
  for which course, and which of their registered courses are still eligible for self-registration requests,
  test booking or exam booking right now. `[CODE]` (`CtrlAccommodationRequestCoursesList`, `user_SelfRegC_courses`,
  `CourseRegistrationManager.LoadCoursesStudentIsAllowedToBookTestsForNow/FinalExamsForNow`)
- **Instructor** (primary or secondary) — sees the courses they teach, the students registered in each, and
  can view/confirm accommodation letters; access to a given course is gated by a per-course permission bitmask
  (`ePermissionForCourse`), not simply "is assigned." `[CODE]` (`ctrls_Instructor_CtrlInstructorCourseChooser`,
  `ILookupInstructor.LoadInstructorsByCourse/LoadInstructorCourses`)
- **Alternate contact** — a non-instructor contact attached to a course (e.g. a department administrator or TA)
  who can be granted the same kind of permission bitmask as an instructor, without being an instructor record
  themselves. `[CODE]` (`AlternateContact` entity, `IAlternateContact` contract)
- **Accessibility-office staff/admin** — maintains the academic-term calendar, subjects, manual course/instructor/
  alternate-contact edits, course-level data-sync exemptions, and manually registers/drops/deletes a student's
  course registration (used for exceptions the nightly sync doesn't cover). `[CODE]`
- **System/job (data sync)** — the actual source of truth for course, section, instructor and registration rows
  in normal operation; see M19. Business rules in this module (e.g. `eRegistrationStatus`, exemption flags)
  exist specifically to let staff protect records from being overwritten/dropped by the next sync pass. `[CODE]`/
  `[INFERRED]` — cross-reference only, not traced here.

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M11-001 | Maintain the recurring academic-term calendar | Staff/Admin | Staff can replace the whole set of "academic terms" (named, recurring month/day windows with no year, e.g. Fall/Winter/Spring/Summer) in one operation; the new set is validated before being accepted. | `[CODE]` `IAcademicTerm.ChangeCurrentAcademicTerms`, `AcademicTermManager.ChangeCurrentAcademicTerms` | [CODE] |
| CW-M11-002 | Validate an academic-term list for gaps/overlaps | Staff/Admin, System | Before a proposed term list is saved, every term's month/day span is plotted onto a 365-day year wheel; the result is one of Unknown/Succeeded/Gap/Overlap/Empty/InvalidDate. A non-"Succeeded" result blocks the save. | `[CODE]` `AcademicTermManager.ValidateAcademicTermList`, enum `eSessionListValidationResult` | [CODE] |
| CW-M11-003 | Look up the academic term for a date / today / all terms | Staff, System, many other modules | Given any date, resolve which academic term it falls in (looking backward to the previous term if the date is before any defined window); also load the full in-memory-cached term list. | `[CODE]` `IAcademicTerm.GetCurrentAcademicTerm/GetAcademicTerm/LoadAcademicTerms`, `AcademicTermManager.GetAcademicTerm` (caches in `ICacheStorageManager["academicTerms"]`) | [CODE] |
| CW-M11-004 | Compute/step a "Session" (a term instantiated for one year) | Staff, UI term-chooser widgets | A `Session` is an `AcademicTerm` combined with a concrete year, giving real `StartDate`/`EndDate`. Operations step forward/back N terms, jump to "today's" session, copy a session, or resolve the session containing an arbitrary date. This is the unit most other course/registration queries are scoped by. | `[CODE]` `ISession` contract, `SessionManager` (`AddSession/SubtractSession/GotoSession/GoToTodaysSession/CopySession/GetSession`) | [CODE] |
| CW-M11-005 | Legacy duplicate term/session surface (`ISession`) | Staff | `ISession.GetCurrentAcademicTerm` and `ISession.LoadAcademicTerms` are marked `[Obsolete("Use IAcademicTerm instead")]` on the wire contract itself — a superseded op kept for client back-compat. | `[CODE]` `ISession.cs` `[Obsolete]` attributes | [CODE] |
| CW-M11-006 | Remember the last-chosen value in term-chooser UI widgets | Staff | A single stored default date is set/read so a term-chooser control can re-open on the value the user last picked. | `[CODE]` `ISession.SetSessionChooserDefaultValue/GetSessionChooserDefaultValue`, `SessionDAO` | [CODE] |
| CW-M11-007 | Maintain Semesters (separate from academic terms) | Staff/Admin | A `Semester` is a plain staff-entered date range (title + start/end date, its own table) with full CRUD plus "current"/"next"/"by id" lookups. Despite being in this module's assigned entity domain, its only confirmed consumer anywhere in the codebase is the Veterans module (M15), which scopes VA benefit-application periods by it. It is not used by the course/registration logic in this module. | `[CODE]` `ISemesterManager` (no WCF contract — called in-process), `VetsBenefitApplicationManager` | [CODE] |
| CW-M11-008 | Create/import a lookup course | Staff, System (sync) | Creates a new course-section row, including the lighter "base" shape used by the sync pipeline (`CreateLookupCourseBase`) and a variant that builds a course directly from an external-sync course record. | `[CODE]` `ILookupCourse.CreateLookupCourse/CreateLookupCourseBase`, `LookupCourseManager.CreateLookupCourseFromExternalCourse` | [CODE] |
| CW-M11-009 | Load a single course by id / by exam id | Staff, System, many modules | Loads one course's full detail (subject, instructors, alternate contacts, timetable) by its own id, or indirectly via an exam id (used by test/exam booking, M08). | `[CODE]` `ILookupCourse.LoadCourseByLuCourseId`, `LookupCourseManager.LoadLookupCourseByExamId` | [CODE] |
| CW-M11-010 | Browse courses by subject+session, instructor, date, ids or free-text search | Staff | A family of list queries: all courses for a subject within a session window, all courses for an instructor, all courses active in a date range, courses matching a set of ids, or courses matching a free-text search string (subject/course/section concatenation). | `[CODE]` `ILookupCourse.LoadCoursesBySubjectAndSession/LoadCourseBasesBySearchString`, `LookupCourseDAO` (`QS_COURSES_BY_INSTRUCTOR`, `QS_COURSES_BASE_BY_SEARCH_STRING`, `QS_COURSES_BY_IDS`, etc.) | [CODE] |
| CW-M11-011 | Bulk-shift a course date range | Staff/Admin | Staff can list the distinct (StartDate,EndDate) pairs in use across all courses in a window, then re-point every course matching one old date pair to a new one in a single update — a bulk correction tool, not a per-course edit. | `[CODE]` `ILookupCourse.LoadUniqueCourseDateRangesBySession/UpdateCourseDateRange/LoadCoursesInDateRange`, `LookupCourseDAO.QU_UPDATE_COURSE_DATE_RANGE` | [CODE] |
| CW-M11-012 | Maintain subjects (course prefixes / departments-as-subject-labels) | Staff | CRUD + several lookup variants (by id, by session, by subject code, by subject description, all) for the "Subject" lookup list that every course references (e.g. "BIOL", "Biology"). Subjects and instructors share one physical lookup table, distinguished by a type flag. | `[CODE]` `ILookupSubject` (7 ops), `QueryStorageLookupCourses` (`lucoursedata` with `lookuplisttype=0`) | [CODE] |
| CW-M11-013 | Maintain course timetable (meeting pattern) | Staff | Loads/saves the weekly meeting-time/room pattern (per day of week, start/end minutes, room) attached to a course. | `[CODE]` `ILookupTimetableItem.LoadLookupTimetableItem/SaveLookupTimetableItems` | [CODE] |
| CW-M11-014 | Exempt a course from the nightly data sync | Staff | Marks a specific course (or a set, by id) as exempt so the external sync process will not overwrite/drop it on its next run — an escape hatch for manually-corrected or manually-created course rows. Cross-references M19. | `[CODE]` `ILookupCourse.LoadIsLookupCourseExemptFromDataSync/UpdateLookupCourseExemptionFromDataSync` | [CODE] |
| CW-M11-015 | Flag which courses have at least one class test defined | Staff, M08 | Given a set of course ids and a date window, returns which of those courses have at least one exam/class-test record — used to drive "can this course be used for test booking" UI. | `[CODE]` `ILookupCourse.LoadLookupCourseIdsWithAtLeastOneClassTestDefinition` | [CODE] |
| CW-M11-016 | Edit course note/credits/campus/location/department label | Staff | Free-text fields on a course (note, campus, location, department label, credit value) can be corrected manually; `department` here is a plain string on the course row, not a foreign key (see Department, below). | `[CODE]` `LookupCourseDAO` (`QU_COURSE`, `QU_COURSE_CREDITS`, `QU_COURSE_NOTE`) | [CODE] |
| CW-M11-017 | Maintain instructor lookup records | Staff | CRUD plus lookup-by-username/employee-id/email for the instructor record, which (like subjects) lives in the shared `lucoursedata` lookup table. | `[CODE]` `ILookupInstructor.LoadInstructor/SaveInstructor/LoadInstructorByUsername/LoadInstructorByEmployeeId/LoadInstructorByEmail` | [CODE] |
| CW-M11-018 | Assign/remove instructor(s) on a course, incl. primary swap | Staff | A course has exactly one "primary" instructor (`lucourses.instructorid`) plus zero or more secondary instructors (`lucourseinstructor` table); assigning a second instructor while none is primary promotes them to primary instead of creating a secondary row, and removing the primary promotes the next secondary automatically. | `[CODE]` `ILookupInstructor.AssignInstructorToCourse/RemoveInstructorFromCourse`, `QueryStorageInstructor.QU_INSTRUCTOR_ASSIGNMENT/QD_INSTRUCTOR_ASSIGNMENT`, `LookupCourseManager.ReplacePrimaryInstructor/ClearPrimaryInstructor` | [CODE] |
| CW-M11-019 | Exempt an instructor (or one instructor-course assignment) from data sync | Staff | Mirrors CW-M11-014 for instructors: either the whole instructor record or a single instructor-to-course assignment can be flagged exempt so sync won't overwrite it. | `[CODE]` `ILookupInstructor.UpdateInstructorDataSyncExemption`, `LookupCourseManager.UpdateCourseInstructorExemption` | [CODE] |
| CW-M11-020 | Search instructors / all assigned instructors | Staff | Free-text search across instructor name/email/phone/username/employee id, and a "load every instructor currently assigned to any course" listing. | `[CODE]` `ILookupInstructor.LoadInstructorsBySearchString/LoadAllAssignedInstructors` | [CODE] |
| CW-M11-021 | Load an instructor's own courses (incl. "with ≥1 registered student") | Instructor (M12), Staff | Feeds the instructor portal's course chooser; one variant filters to only courses that currently have at least one active student registration, so an instructor isn't shown empty sections. | `[CODE]` `ILookupInstructor.LoadInstructorCourses/LoadInstructorCoursesWithAtLeastOneStudentRegistered` | [CODE] |
| CW-M11-022 | Determine which courses an instructor/alt-contact is permitted to act on | Instructor, Alternate contact | A per-instructor-per-course (or per-alt-contact-per-course) bitmask (`ePermissionForCourse`) controls whether that person may receive emails about the course and/or see test info / accommodation letters online for it; course lists for instructors/alt-contacts are filtered through DB functions that test this bitmask. | `[CODE]` `ILookupInstructor.FindAllCoursesAnInstructorOrAltContactIsAllowed` (via `LookupInstructorDAO`), SQL functions `dbo.InstructorAllowed`/`dbo.AltContactAllowed`, enum `ePermissionForCourse` | [CODE] |
| CW-M11-023 | Get unique course-registration start dates for an instructor | Instructor (M12) | Returns the distinct course-start dates across everything an instructor teaches — used to populate a term-chooser with only dates that actually have content. | `[CODE]` `ILookupInstructor.GetUniqueCourseRegistrationStartDatesByInstructor` | [CODE] |
| CW-M11-024 | Instructor roster: students with approved self-registration requests | Instructor (M12), cross-ref M04 | For a given instructor/alt-contact and date window, lists students whose course self-registration request was approved (and, optionally, whose accommodations haven't expired / letter not yet generated) — calls stored procedure `sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved`. | `[CODE]` `ILookupInstructor.GetStudentsWithApprovedRequestsByCourseDate` | [CODE] |
| CW-M11-025 | Load students + accommodation info for a set of courses | Instructor (M12), Staff | For an arbitrary list of course ids, returns each registered student plus whether they have an active accommodation-expiry date, letter-issued/returned dates, and whether an "instructor cannot see this student's accommodations" flag is set — calls stored procedure `sp_CourseReg_GetStudentsWithAccommInfosForCourses`. | `[CODE]` `ILookupInstructor.LoadStudentsWithCourseAndAccommodationInfosByCourses`, `CourseRegistrationManager.LoadStudentsWithCourseAndAccommodationInfosByCourseIds` | [CODE] |
| CW-M11-026 | Maintain alternate-contact lookup records | Staff | CRUD plus lookup-by-username/employee-id/email for "alternate contact" — a non-instructor person who can be given the same course-level permission bitmask as an instructor. | `[CODE]` `IAlternateContact` (11 ops), `AlternateContactDAO` | [CODE] |
| CW-M11-027 | Assign/remove an alternate contact on a course, incl. secondary | Staff | Mirrors CW-M11-018: a course has one "primary" alternate contact plus zero or more secondary ones (`lucoursealtcontact`), with the same promote-on-remove behaviour. | `[CODE]` `IAlternateContact.AssignAlternateContactToCourse/RemoveAlternateContactFromCourse` | [CODE] |
| CW-M11-028 | Load alternate contacts by course / search | Staff | Lists alternate contacts attached to a specific course, or searches across all alternate contacts by name/email/phone/username/employee id. | `[CODE]` `IAlternateContact.LoadAlternateContactsByCourse/LoadAlternateContactsBySearchString` | [CODE] |
| CW-M11-029 | Get unique course-registration start dates for an alternate contact | Alternate contact | Same purpose as CW-M11-023, scoped to an alternate contact instead of an instructor. | `[CODE]` `IAlternateContact.GetUniqueCourseRegistrationStartDatesByAlternateContact` | [CODE] |
| CW-M11-030 | Bulk instructor-management list / merge two instructor records | Staff/Admin | An admin-only "all instructors" management view joins every instructor to every course+student they touch in one flat list; a separate operation re-points every course-assignment from a source instructor id onto a destination instructor id and deletes the source (used to fix duplicate instructor records). | `[CODE]` `LookupInstructorManagementDAO`, `QueryStorageLookupInstructorManagement.QS_ALL_LOOKUP_INSTRUCTORS_FOR_MANAGEMENT/QU_SWAP_INSTRUCTORS/QD_INSTRUCTOR` | [CODE] |
| CW-M11-031 | Register a student in a course | Staff | Manually creates a course registration; if a (student, course) pair already has a registration row (even a previously-dropped one), the existing row is reactivated (status cleared) rather than a duplicate being inserted — registration is idempotent per (student, course). Optionally marks the new/reactivated registration exempt from data sync. | `[CODE]` `ICourseRegistration.RegisterStudentInCourse`, `QueryStorageCourseRegistration.QI_COURSE_REGISTRATION` | [CODE] |
| CW-M11-032 | Change / drop a course registration's status | Staff | Directly sets a registration's status (see `eRegistrationStatus` below), most commonly to mark it Dropped. | `[CODE]` `ICourseRegistration.ChangeCourseRegistrationStatus` | [CODE] |
| CW-M11-033 | Delete a course registration | Staff | Hard-deletes a single registration row by its registration id (not a soft-delete/status change). | `[CODE]` `ICourseRegistration.DeleteCourseRegistration`, `QueryStorageCourseRegistration.QD_COURSE_REGISTRATION` | [CODE] |
| CW-M11-034 | Load a student's course list for a date window | Student, Staff, Instructor, many modules | The core "what is this student registered in" query, scoped by a start/end date window (typically a Session) and an include-or-exclude-dropped-courses flag; also available in bulk for a list of person ids, and for "all active students" in a window. | `[CODE]` `ICourseRegistration.LoadStudentsCourses`, `CourseRegistrationManager.LoadStudentsCoursesBatch/LoadActiveStudentsWithCourses` | [CODE] |
| CW-M11-035 | Load a student's courses with student-specific academic info | Staff | A richer variant of CW-M11-034 that also returns grade, in-progress grade, tuition cost, registration date and a free-text registration note per course. | `[CODE]` `ICourseRegistration.LoadStudentsCoursesWithStudentSpecificInfos`, entity `CourseStudentSpecific` | [CODE] |
| CW-M11-036 | Load a single student+course registration record | Staff, Instructor, many modules | Looks up exactly one registration by (student, course) pair — the building block several other checks are built on. | `[CODE]` `ICourseRegistration.LoadCourseRegistrationsByStudentAndCourse` | [CODE] |
| CW-M11-037 | Determine which currently-registered courses a student can still book tests/exams for | Student (self-service), M08 | Starts from the student's courses in the current Session, then extends each course's effective end date by a configurable number of days (different settings for test booking vs. final-exam booking), and finally removes any course where the student holds an "accommodation that disallows online booking" special-accommodation flag — reporting back whether any course was removed for that reason. | `[CODE]` `CourseRegistrationManager.LoadCoursesStudentIsAllowedToBookTestsForNow/LoadCoursesStudentIsAllowedToBookFinalExamsForNow`, Settings `TESTBOOKING_CourseEndDateAuthorizationExtensionInDays`/`EXAMBOOKING_...`, `TESTBOOKING_SpecialAccommodations`/`EXAMBOOKING_SpecialAccommodations` | [CODE] |
| CW-M11-038 | Gate course availability for an action by course-usage type | Student, Instructor, system | A single check (`IsCourseCurrentlyInScopeForActionByStudentOrProf`) decides whether "now" is still within the allowed window to act on a course for a given purpose (self-registration letter request, test booking, exam booking, instructor accommodation letters, instructor test/exam booking), each purpose reading its own "extra days after course end" setting. Two enum values (`Unknown`, `StudentAccommodationLetters`) fall through to a plain "today ≤ course end date" check with no extension — see Pain points. | `[CODE]` `LookupCourseClientManager.IsCourseCurrentlyInScopeForActionByStudentOrProf`, enum `eCourseUsageType` | [CODE] |
| CW-M11-039 | Check whether an instructor/alt-contact teaches a given student's course | Cross-module (M08, M12, M13) | A reusable yes/no check: given a student+course, is a specific instructor id and/or alternate-contact id actually attached to that course registration's course — used by other modules to gate roster/record visibility. | `[CODE]` `ICourseRegistration.IsInstructorOrAltContactTeachingStudentsCourse` | [CODE] |
| CW-M11-040 | Track accommodation-letter lifecycle dates on a registration | Staff, Instructor, Student | Four timestamp fields per registration — date letter issued, date letter returned, date last viewed by instructor, date last viewed by student — can each be set individually by (student,course) pair or by registration id, singly or in bulk over a list of course ids. The letter's *content* is generated elsewhere (M17 mail-merge); this module only tracks the lifecycle dates. | `[CODE]` `ICourseRegistration.SetDateLetterIssuedByStudentAndCourse`/...`ByCourses` (8 ops total), `CourseRegistrationManager.SetProfLastViewedLetters/SetStudentLastViewedLetters` | [CODE] |
| CW-M11-041 | Get unique course-registration start dates for a student | Student, Staff | Same purpose as CW-M11-023/029, scoped to a single student — populates term-chooser widgets with only dates that have content for that student. | `[CODE]` `ICourseRegistration.GetUniqueCourseRegistrationStartDatesByStudent` | [CODE] |
| CW-M11-042 | List students with active courses and still-active accommodations | Staff, cross-ref M09/M18 | For a date window, lists every student who both has an active (non-dropped) course registration in that window and has an accommodation whose expiry date (per a configurable control id) is still in the future — a feed for batch jobs/reports rather than an interactive screen. | `[CODE]` `CourseRegistrationManager.LoadStudentsWithActiveRegisteredCoursesAndActiveAccommodations`, Setting `TESTBOOKING_AccommodationsExpiryDateCid` | [CODE] |
| CW-M11-043 | Reconcile course registrations when merging duplicate students | System/Staff, cross-ref M01 | When two student (person) records are merged, their course registrations are reconciled rather than concatenated: a dropped registration on the surviving record is discarded if the duplicate has a non-dropped registration for the same course; for courses registered on both, the kept row's letter-issued/returned/viewed dates are widened to the latest of either, data-sync exemption is OR'd, and course notes are concatenated; remaining non-duplicate registrations are re-pointed to the surviving person id. | `[CODE]` `CourseRegistrationManager`/`CourseRegistrationDAO.MergeCourseRegistrations` | [CODE] |
| CW-M11-044 | Student self-registration course picker (cross-ref M04) | Student | The student-facing course list control used during self-registration shows each of the student's registered courses, computes per-course whether a new accommodation-letter request or request-change is currently allowed (via CW-M11-038's usage-type gate) and whether the student's existing accommodation-expiry date already disqualifies the course, then raises a request/letter-request event consumed by M04's `StudentAccommodationRequests` logic. This module supplies the course/registration data and the usage-type gate only; the request/approval workflow itself belongs to M04. | `[CODE]` `CtrlAccommodationRequestCoursesList`, `user_SelfRegC_courses` | [CODE] |
| CW-M11-045 | Department lookup record (CRUD exists, but unreachable) | — | A `Department` entity/DTO/manager/DAO exists with full CRUD (`GetDepartments` plural is unimplemented — throws `NotImplementedException`), but there is **no WCF service contract** for it and **no other class anywhere in the decompiled solution calls `DepartmentManager`, `DepartmentDAO`, or maps `DepartmentDTO`** outside the mapper's own file. The `department` field actually stored on a course (`lucourses.department`, entity `LookupCourseBase.Department`) is a free-text string, not a foreign key to this table. This looks like a feature that was scaffolded (manager/DAO/mapper/table) and then abandoned before being wired to anything. | `[CODE]` `DepartmentManager`, `DepartmentDAO`, `DepartmentDTOMapper`; absence confirmed by repo-wide search | [CODE] |

## Business rules

1. A course registration is **idempotent per (student, course)**: registering a student who already has a
   (possibly dropped) registration row for that course reactivates the existing row instead of inserting a
   duplicate. `[CODE]` `QueryStorageCourseRegistration.QI_COURSE_REGISTRATION`
2. A course/section's `Term`/`Duration` are **free-text labels on the course row**, not foreign keys into the
   `AcademicTerm`/`Session` model; the Session mechanism (CW-M11-004) only controls which courses are *selected*
   by date-range overlap, it never constrains what a course's own term/duration strings say. `[CODE]`/`[INFERRED]`
3. An academic term is defined only by **month/day, with no year** — the same `AcademicTerm` row recurs every
   year, and `ValidateAcademicTermList` forbids any two terms' annual month/day spans from overlapping or
   leaving a gap across the full 365-day year. A date before the earliest term's window in a given year is
   *intended* to resolve to the *previous* year's last term, not null — but the code's actual `i==0` fallback
   branch literally returns the same term object unchanged rather than performing an explicit lookup of the
   previous year's last term; whether that is behaviorally equivalent depends on `LoadAcademicTerms`'s sort
   order (not independently verified). This is separate from, but related to, the Dec/Jan-wrapping-term defect
   already confirmed at BUG-M11-009/Most Severe #8, where this same method is shown to contradict this business
   rule outright. `[CODE]` `AcademicTermManager.GetAcademicTerm/ValidateAcademicTermList`
4. `Subject` and `Instructor` are two different *logical* entities stored in **one shared physical lookup table**
   (`lucoursedata`), distinguished only by a `lookuplisttype` flag (0=subject, 1=instructor). `[CODE]` `QueryStorageLookupCourses`
5. A course has exactly one **primary** instructor (`lucourses.instructorid`) and zero or more secondary
   instructors in a join table (`lucourseinstructor`); removing the primary promotes the next secondary (if any)
   to primary automatically. The same pattern applies to alternate contacts (`lucoursealtcontact`). `[CODE]`
   `QueryStorageInstructor.QU_INSTRUCTOR_ASSIGNMENT/QD_INSTRUCTOR_ASSIGNMENT`
6. Instructor/alternate-contact visibility into a course is gated by a **bitmask** (`ePermissionForCourse`), not
   simple assignment — e.g. an instructor can be assigned to a course but have `PassiveAcceptAll` (receive
   nothing) rather than `ReceiveEmails`/`AccessTestInfoOnline`/`AccessAccommodationLettersOnline`. `[CODE]`
   `dbo.InstructorAllowed`/`dbo.AltContactAllowed` SQL functions
7. "Active" course registrations are filtered everywhere by `registrationstatus IS NULL OR NOT registrationstatus
   = 2` (i.e. anything other than `Dropped`) rather than by an explicit "IsActive" flag — `Normal` (0) and
   `NormalAndExemptFromDataSync` (8) both count as active. `[CODE]` (pervasive pattern across
   `QueryStorageCourseRegistration`)
8. Whether "now" is still within the window to act on a course for a given purpose (letter request, test
   booking, exam booking, instructor variants) depends on a **per-purpose configurable number of extra days**
   past the course's end date (`eCourseUsageType` → `Setting`); two usage-type values have no mapped setting
   and silently fall back to "no extension," which may or may not be intentional. `[CODE]`/`[INFERRED]`
   `LookupCourseClientManager.IsCourseCurrentlyInScopeForActionByStudentOrProf`
9. A student can be blocked from booking a course's test/exam online if they hold a "special accommodation"
   flagged `CantBookOnline` that is checked in for that course — in that case the course is silently dropped
   from the "allowed to book" list and a boolean flag is raised so the caller can tell the student some courses
   were hidden for this reason. `[CODE]` `CourseRegistrationManager.LoadCoursesStudentIsAllowedToBookTestsForNow`
10. When two student (person) records are merged, course registrations are **reconciled, not concatenated**:
    see CW-M11-043 for the exact precedence rules (dropped-vs-active, max() of letter dates, OR of exemption
    flags, concatenation of notes). `[CODE]` `CourseRegistrationDAO.MergeCourseRegistrations`
11. `eRegistrationStatus` is a plain `enum` (not `[Flags]`) with values 0, 2 and 8 and large unexplained gaps
    (1, 3–7 unused) — consistent with it having originally been designed as a bitmask and then simplified, but
    not confirmed. `[INFERRED]`
12. **Significant finding: the instructor-side permission-bitmask check described in Business rule 6 was disabled
    in a live schema change dated 2026-10-08, roughly four weeks before this evidence was captured.** Reading the
    live function body of `dbo.InstructorAllowed` shows its bitmask test
    (`(instructorpermissionlevel & @permissionlevel)>0` for the primary instructor, `(permissionlevel &
    @permissionlevel)>0` for secondary instructors via `LuCourseInstructor`) has been **commented out** and replaced
    with a bare "is this person assigned to the course at all" check — i.e. **any instructor, primary or secondary,
    is now treated as allowed for every permission type** (`ReceiveEmails`/`AccessTestInfoOnline`/
    `AccessAccommodationLettersOnline`) regardless of their actual stored `ePermissionForCourse` value. The sibling
    function `dbo.AltContactAllowed` was **not** touched by the same change (still dated 2012, still correctly
    bitmask-checks `altpermissionlevel`) — so alternate-contact permission gating still works as documented, only
    the instructor side is affected. The commented-out original logic is left in place (not deleted), which reads
    like a deliberate hotfix/workaround rather than accidental corruption, but the intent isn't knowable from the
    SQL alone. This directly narrows Business rule 6 for instructors specifically — flagged prominently in Open
    questions as it may be a significant, currently-live authorization regression (instructors could now see
    test-info/accommodation-letter data online that `PassiveAcceptAll`/partial-permission assignments were meant to
    withhold from them) or an intentional simplification. `[CODE: scalar functions dbo.InstructorAllowed,
    dbo.AltContactAllowed]`
13. **The email-eligibility check is a separate code path from `InstructorAllowed`/`AltContactAllowed` and still
    correctly enforces the bitmask for both instructors and alternate contacts.** View `courseemailcontact` joins
    the primary instructor only `WHERE luc.instructorpermissionlevel & 1 = 1` and the primary alternate contact only
    `WHERE altc.altpermissionlevel & 1 = 1` (bit `1` = `ReceiveEmails`) — so Business rule 12's regression is
    specific to the "allowed to view test info/accommodation letters online" check, not to whether an
    instructor/alt-contact receives course-related emails. `[CODE: view dbo.courseemailcontact]`
14. **`vInstructorPrimaryList` (consumed by M04, M08 and M17 — not previously documented in this module) resolves
    "the one instructor for this course" with a documented fallback**: use `lucourses.instructorid` if set
    (`>0`); otherwise fall back to an arbitrary secondary instructor — specifically `MAX(instructorid)` among the
    course's `vInstructorList` rows. Any caller needing a single instructor reference for a course with secondaries
    but no primary gets a non-deterministic-by-business-meaning (highest-id) pick, not an explicit "no instructor"
    result. `[CODE: view dbo.vInstructorPrimaryList]`
15. **`LUCourses.CrossListCode`/`EquivalentCode`** (previously undocumented columns, both default to a sentinel —
    `-1` and `0` respectively — meaning "not set") are the data fields behind the `EquivalentCoursesAlt` function's
    cross-listed/equivalent-course matching (`luc.crosslistcode>0 AND luc2.crosslistcode=luc.crosslistcode`, or
    `luc.EquivalentCode>0 AND luc2.EquivalentCode=luc.EquivalentCode`), which in turn is the data-level mechanism
    behind M02's `ManageCrossListedCourses` permission. `[CODE: function dbo.EquivalentCoursesAlt]`
16. **The `EquivalentCourses`/`EquivalentCoursesAlt` function family lives in this module's schema territory
    (operates purely on `lucourses` columns: term/subjectid/course/instructorid/crosslistcode/EquivalentCode/
    timeofday) but has no consumer inside this module's own C# code** — the confirmed consumers are M13 (Notetaking:
    `NotetakingManager`/`NotetakeeManager`/`NotetakingDAO`, matching notetakers/students across equivalent
    sections) and M14 (AlternativeFormat: `MediaContentManager`/`MediaContentDAO`, matching alt-format textbook
    requests across equivalent sections), each selecting a function variant via its own setting (`eSettingCode.cs`
    confirms `SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction` for the M14 path). The plain
    `EquivalentCourses2`/`3`/`4` variants and the `EquivalentCoursesChooser` dispatcher function (which picks among
    `EquivalentCourses`/`2`/`3`/`4` by a `@choosernum` parameter) have **no literal-name match anywhere in the C#
    source** — the live M14 procedures call `EquivalentCoursesAlt`/`EquivalentCoursesAlt_UserDefined` directly, not
    through the chooser dispatcher, so `EquivalentCourses2`/`3`/`4`/`EquivalentCoursesChooser` appear to be unused
    alternates kept in the schema rather than live code paths. `[CODE: functions dbo.EquivalentCourses(2/3/4),
    dbo.EquivalentCoursesChooser; search of all .cs files]`
17. **`LUCourseData` (the shared subject+instructor lookup table) carries its own legacy `username`/`passwordhash`
    columns** — distinct from the already-documented legacy password column on M12's `userinstructor` table. The
    only confirmed read is cosmetic/administrative: the bulk "all instructors" management view
    (`LookupInstructorManagementDAO.QS_ALL_LOOKUP_INSTRUCTORS_FOR_MANAGEMENT`, CW-M11-030) selects both columns for
    display alongside every other instructor field. No code path that authenticates an instructor against this
    particular `passwordhash` was found in this pass — flagged in Open questions. `[CODE: table dbo.LUCourseData;
    Common.DAO.Impl/LookupCourses/Management/QueryStorageLookupInstructorManagement.cs]`
18. **A new view, `lookup_courses` (created 2026-10-08, the same date as several other recently-touched objects —
    see M01's findings), independently reimplements a month/day "which term is this course's start date in" match**
    against `luCourseSessionDate`, separate from and not obviously equivalent to `AcademicTermManager.GetAcademicTerm`'s
    C# logic (e.g. it is not obvious this SQL version handles a term window that wraps across a calendar year the
    same way CW-M11-003/Business rule 3 says the C# does). No C# call site references `lookup_courses` by name — the
    one text match found (`Reports/eFunctionType.cs`) is an unrelated enum member, not a DAO call — so this looks
    like either a not-yet-wired-up replacement for `vLookupCourses`, or a view built specifically for ad hoc use by
    the Reports engine (M18), which queries views directly rather than through compiled DAOs. `[CODE: view
    dbo.lookup_courses]` `[INFERRED]` for the Reports-engine explanation.
19. `dbo.sp_UpdateTermsLookupByTerm` and its target table `dbo.TermsLookup` (`TermLookupID`, `Month`, `Day`,
    `TermName`) are **not part of this module's live `AcademicTerm`/`lucoursesessiondate` mechanism at all** — the
    procedure's body hardcodes the literal string `'2016-'` when reconstructing dates (per its header comment,
    authored 2016-01-19), and no C# file references `TermsLookup` anywhere. This reads as one-off DBA/reporting
    tooling unrelated to the application's own term calendar, not a feature to document further. `[CODE: stored
    procedure dbo.sp_UpdateTermsLookupByTerm]`

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **AcademicTerm** (table `lucoursesessiondate`) | TermId | int (PK) | Identity | required | |
| | Title | string | Display name (e.g. "Fall") | required | |
| | StartMonthDay / EndMonthDay | DateTime (month/day only) | Recurring annual window | required | Year component ignored |
| **Session** (no table — computed value object) | AcademicTerm | AcademicTerm | The term pattern used | required | |
| | StartDate / EndDate | DateTime | AcademicTerm's month/day instantiated for one year | required | Not persisted |
| **Semester** (table `semester`) | SemesterId | int (PK) | Identity | required | Consumed by M15 only |
| | SemesterTitle | string | Display name | required | |
| | StartDate / EndDate | DateTime | Concrete date range | required | |
| **LookupSubject** (table `lucoursedata`, `lookuplisttype=0`) | SubjectId | int (PK) | Identity | required | |
| | SubjectCode | string | Short code (e.g. "BIOL") | optional | |
| | SubjectDescription | string | Full name | optional | |
| | SubjectEmail | string | Contact email | optional | |
| **LookupInstructor** (table `lucoursedata`, `lookuplisttype=1`) | InstructorId | int (PK) | Identity | required | |
| | Name / Username / Email / Phone / EmployeeId / ExternalId | string | Contact info | optional | |
| | IsPrimary | bool | Primary vs. secondary on a given course | derived | Set by the assignment query |
| | Percentage | int | Unclear — not consumed elsewhere found | optional | `[NEEDS-HUMAN]` |
| | IsExemptFromDataSync / IsExemptAssignmentFromDataSync | bool | Sync-protection flags | optional | |
| | PermissionLevel | `ePermissionForCourse` | What this instructor may do for the course in context | optional | |
| **AlternateContact** (table `lucoursealternatecontact`) | AlternateContactId | int (PK) | Identity | required | |
| | Name / Email / Phone / Username / EmployeeId | string | Contact info | optional | |
| | PermissionLevel | int (`ePermissionForCourse` bits) | Course-level permission bitmask | optional | |
| | *(db-only)* isactive | bit | Active/inactive flag | n/a | Selected by every query but **never mapped onto the entity** — see Pain points |
| **LookupCourseBase/LookupCourse** (table `lucourses`) | LuCourseId | int (PK) | Identity | required | |
| | StartDate / EndDate | DateTime | Course/section date range | required | |
| | Duration, Term | string | Free-text labels | optional | Not FK'd to AcademicTerm |
| | Subject | LookupSubject | FK `subjectid` | optional | |
| | Course, Section, TimeOfDay | string | Section identifiers | optional | |
| | Campus, Department, Location | string | Free-text labels | optional | `Department` is a string, not FK |
| | CourseNote | string | Staff note | optional | |
| | Credits | decimal | Credit value | optional | |
| | Instructors | List\<LookupInstructor\> | Primary + secondary | optional | (`LookupCourse` only) |
| | TimetableItems | List\<LookupTimetableItem\> | Meeting pattern(s) | optional | (`LookupCourse` only) |
| | AlternateContacts | List\<AlternateContact\> | Primary + secondary | optional | (`LookupCourse` only) |
| | IsExemptFromDataSync, ExternalCourseId, BatchDataSyncLogId | — | Sync bookkeeping | optional | cross-ref M19 |
| **LookupTimetableItem** (table `timetable`) | TimetableId | int (PK) | Identity | required | |
| | TimetableType | char | 'C' = course meeting pattern | required | |
| | DayOfWeek, StartTime, EndTime | — | Weekly meeting slot | optional | |
| | Room | string | Room label | optional | |
| **CourseRegistrationBase/CourseRegistration** (table `courses`) | CoursesId | int (PK) | Identity | required | |
| | RegistrationStatus | `eRegistrationStatus` | Normal / Dropped / NormalAndExemptFromDataSync | required | |
| | Student | PersonBase | FK `personid` (M01) | required | |
| | Course | LookupCourseBase/LookupCourse | FK `lucourseid` | required | |
| | DateAdded, WhoAdded | DateTime, PersonBase | Audit of manual registration | optional | |
| | DateLetterIssued/Returned, Date(Student/Instructor)LastViewed | DateTime? | Letter lifecycle dates | optional | See CW-M11-040 |
| | CourseNote | string | Free-text note | optional | |
| | IsExemptFromDataSync, ExemptedInstructorAssignments | — | Sync bookkeeping | optional | cross-ref M19 |
| | CourseAccommodationRequestBase | CourseRequestBase | cross-ref M04 | optional | |
| **CourseStudentSpecific** (embedded in `courses`) | GradeLetter/Number, InProgressGrade(Letter/Number), TuitionCost, RegistrationDate, RegistrationNote | — | Per-student academic detail on the registration | optional | |
| **CourseRegistrationWithAccommodations** (join object, not a table) | CourseReg | CourseRegistration | The registration | required | |
| | CourseOrTemplateAccommodations | List\<AccommodationData\> | cross-ref M04 | optional | |
| | IsUsingTemplateAccommodations | bool? | cross-ref M04 | optional | |
| **CourseRegistrationStatus** (entity + DTO + mapper exist) | CourseRegistrationStatusId, Title, Description, IsRegistered | — | A lookup-list shape for registration statuses | n/a | **No manager/DAO method anywhere loads or saves it** — dead, like Department |
| **Department** (table `Departments`) | Id, Name, Description, Institution | — | See CW-M11-045 | n/a | Unreachable — no consumer anywhere |

Confirmed against the live schema export. `[CODE: live schema export]`

```mermaid
erDiagram
    LUCOURSEDATA ||--o{ LUCOURSES : "subjectid (FK_LUCourses_LUCourseData)"
    LUCOURSEDATA ||--o{ LUCOURSES : "instructorid (FK_LUCourses_LUCourseData1) -- same table as subject, lookupListType discriminates"
    LUCOURSES ||--o{ LUCOURSEINSTRUCTOR : "lucourseid -- NO declared FK (naming convention only)"
    LUCOURSES ||--o{ TIMETABLE : "lucourseid (FK_timetable_lucourses)"
    LUCOURSES ||--o{ COURSES : "LUCourseID (FK_Courses_LUCourses)"
    LUCOURSES ||--o| LUCOURSEALTERNATECONTACT : "alternatecontactid -- NO declared FK (naming convention only)"
    LUCOURSES ||--o{ LUCOURSEALTCONTACT : "lucourseid -- NO declared FK (naming convention only)"
    PEOPLE ||--o{ COURSES : "personID (FK_Courses_People)"

    LUCOURSES {
        int LUCourseID PK
        datetime StartDate
        datetime EndDate
        varchar Term "free text, not FK'd to luCourseSessionDate"
        int SubjectID FK
        int InstructorID FK "primary instructor"
        int alternatecontactid "primary alt contact -- no FK"
        int instructorpermissionlevel "default 256 -- outside ePermissionForCourse's 0-7 range, see Open questions"
        int CrossListCode "default -1; drives function EquivalentCoursesAlt"
        int EquivalentCode "default 0; drives function EquivalentCoursesAlt"
        varchar department "plain string, never FK'd to Departments"
    }
    LUCOURSEDATA {
        int luCourseDataID PK
        int lookupListType "0=subject, 1=instructor -- shared table"
        varchar username "legacy credential column, read-only use found -- see Open questions"
        varchar passwordhash "legacy credential column, read-only use found"
        int PermissionLevel
    }
    LUCOURSEINSTRUCTOR {
        int lucourseid "no FK"
        int instructorid "no FK"
        bit ExemptAssignmentFromDataSync
    }
    LUCOURSEALTERNATECONTACT {
        int alternatecontactid PK
        int altpermissionlevel
        bit isactive "default 1, write-only -- see Pain points"
    }
    LUCOURSEALTCONTACT {
        int lucourseid "no FK"
        int alternatecontactid "no FK"
    }
    TIMETABLE {
        int timetableid PK
        int lucourseid FK
        char timetabletype "'C' = course meeting pattern"
    }
    LUCOURSESESSIONDATE {
        int LUCourseSessionDateID PK
        varchar Description "live column name -- NOT 'Title'"
        int startMonth
        int startDay
        int endMonth
        int endDay
    }
    SEMESTER {
        int SemesterId PK
        varchar SemesterTitle
        datetime StartDate
        datetime EndDate
    }
    COURSES {
        int CoursesID PK
        int personID FK
        int luCourseID FK
        int registrationstatus "eRegistrationStatus"
        datetime DateLetterIssued
        datetime DateLetterReturned
    }
```

**Footnotes** (`[CODE: live schema export]` unless noted):
- **The primary instructor/subject FK on `LUCourses` itself is enforced** (`FK_LUCourses_LUCourseData`/`_LUCourseData1`),
  but **none of the secondary/join tables are** — `LuCourseInstructor`, `lucoursealternatecontact` (even as the
  target of `LUCourses.alternatecontactid`), and `LuCourseAltContact` all have **zero declared FKs** anywhere in the
  live schema. This is a real architectural inconsistency, not just a documentation gap: the primary relationship is
  DB-enforced, every secondary/alternate relationship is naming-convention-only.
- **Live usage is extremely lopsided for the alternate-contact mechanism**: `lucoursealternatecontact` has **1** live
  row and `LuCourseAltContact` (secondary assignments) has **0** — this feature is essentially unused at this
  institution, despite being fully coded. Contrast with the heavily-used course/instructor tables: `LUCourses`
  151,173 rows, `Courses` (registrations) 202,768 rows, `timetable` 92,317 rows, `LuCourseInstructor` 35,466 rows,
  `LUCourseData` 7,098 rows.
- **`Departments` has 0 live rows** — directly confirms CW-M11-045/Pain point 1's "fully-built dead code" finding;
  not only is there no C# consumer, there has never been a single row of data either.
- **`Semester` has 0 live rows** — its only documented consumer (M15 Veterans) has apparently never actually been
  used to scope a real benefit-application period at this institution, despite the mechanism being fully wired.
- **`luCourseSessionDate` (AcademicTerm) has only 3 live rows**, and its display-name column is actually called
  `Description`, not `Title` as previously modeled in the entity table below (corrected).

### Entity <-> table mapping

Entities from `01-domain-inventory.md`'s Academic/CourseRegistrations/LookupCourses rows, against the confirmed
live tables/views/functions. `[CODE: live schema export]`

| Entity (domain) | Live table(s)/view(s) | Notes |
|---|---|---|
| `AcademicTerm` (Academic) | `lucoursesessiondate` | Display column is `Description`, not `Title`; only 3 live rows. |
| `Semester` (Academic) | `Semester` | 0 live rows — see footnote above. |
| `LookupSubject` (LookupCourses) | `lucoursedata` (`lookuplisttype=0`) | |
| `LookupInstructor` (LookupCourses) | `lucoursedata` (`lookuplisttype=1`) + `lucourses.instructorid` (primary) + `lucourseinstructor` (secondary, no FK) | Also carries legacy `username`/`passwordhash` columns — see Business rules. |
| `AlternateContact` (LookupCourses) | `lucoursealternatecontact` + `lucourses.alternatecontactid` (primary, no FK) + `lucoursealtcontact` (secondary, no FK) | 1 live row total. |
| `LookupCourseBase`/`LookupCourse` (LookupCourses) | `lucourses` | Carries `CrossListCode`/`EquivalentCode`, previously undocumented — see Business rules. |
| `LookupTimetableItem` (LookupCourses) | `timetable` (`timetabletype='C'`) | |
| `CourseRegistrationBase`/`CourseRegistration` (CourseRegistrations) | `courses` | FK to both `People` and `LUCourses`. |
| `CourseRegistrationStatus` (CourseRegistrations) | No table found with this shape; `eRegistrationStatus`'s 3 live values are stored directly as an int on `courses.registrationstatus` | Confirms existing "dead lookup-list entity" finding — no separate status table exists live either. |
| `Department` (Departments, M11-owned but orphaned) | `Departments` | **0 live rows** — confirms dead code at the data level too. |
| *(new, cross-module)* "primary instructor, with secondary fallback" | view `vInstructorPrimaryList` | Consumed by M04, M08, M17 — not previously documented anywhere. See Business rules. |
| *(new, cross-module)* course-equivalency matching | functions `EquivalentCourses`(2/3/4), `EquivalentCoursesAlt`(+`_UserDefined`), `EquivalentCoursesChooser` | Live in `lucourses`'s own schema territory but consumed by M13 (Notetaking) and M14 (AlternativeFormat), not by this module's own code. |

## Statuses and state machines

**`eRegistrationStatus`** (not `[Flags]`): `Normal` = 0, `Dropped` = 2, `NormalAndExemptFromDataSync` = 8.

```mermaid
stateDiagram-v2
    [*] --> Normal : RegisterStudentInCourse (new pair)
    Normal --> Dropped : ChangeCourseRegistrationStatus(Dropped) / sync detects student left course
    Dropped --> Normal : RegisterStudentInCourse (same pair reactivates row) / sync detects re-registration
    Normal --> NormalAndExemptFromDataSync : RegisterStudentInCourse(isExempt=true)
    NormalAndExemptFromDataSync --> Dropped : ChangeCourseRegistrationStatus(Dropped)
```
`[CODE]` `CourseRegistrationDAO` (`QI_COURSE_REGISTRATION`, `QU_COURSE_REGISTRATION_STATUS`), `DataSyncCourseManager`
(cross-ref M19, flips Normal↔Dropped as the external feed changes).

**`eSessionListValidationResult`** (outcome of validating a proposed academic-term list, not a persisted
lifecycle): `Unknown`, `Succeeded`, `Gap`, `Overlap`, `Empty`, `InvalidDate`. `[CODE]`

**`ePermissionForCourse`** (`[Flags]`, bitmask on an instructor/alt-contact *per course*): `NoPermission` = -1,
`PassiveAcceptAll` = 0, `ReceiveEmails` = 1, `AccessTestInfoOnline` = 2, `AccessAccommodationLettersOnline` = 4,
plus every combination (3, 5, 6, 7) as named convenience values. `[CODE]`

**`eCourseUsageType`** (selects which "extra days past course end" setting applies, see CW-M11-038):
`Unknown`, `StudentAccommodationLetterRequests`, `StudentAccommodationLetters`, `StudentTestBooking`,
`StudentExamBooking`, `InstructorAccommodationLetters`, `InstructorTestBooking`, `InstructorExamBooking`. `[CODE]`

## Workflows

**Session/term resolution used everywhere else in Clockwork:**
```mermaid
flowchart TD
    A[Any module needs "this term's courses"] --> B[SessionManager.GetCurrentSession / GoToTodaysSession]
    B --> C[AcademicTermManager.GetAcademicTerm(DateTime.Now)]
    C --> D[Load cached AcademicTerm list, find the term whose month/day window contains today]
    D --> E[Session.StartDate/EndDate = term's month/day + current year]
    E --> F[Pass Session.StartDate/EndDate into LoadStudentsCourses / LoadCoursesBySubjectAndSession / etc.]
```

**Student "can I still act on this course" gate (self-reg letter request / test booking / exam booking):**
```mermaid
flowchart TD
    A[Student's registered courses in current Session] --> B{eCourseUsageType for the action}
    B --> C[Look up matching extension-in-days Setting]
    C --> D{Today <= course.EndDate + extension days?}
    D -- no --> X[Course excluded from the allowed list]
    D -- yes --> E{Student holds a CantBookOnline special accommodation checked in for this course? (test/exam only)}
    E -- yes --> X
    E -- no --> Y[Course included, action allowed]
```

**Instructor/alt-contact course visibility:**
```mermaid
flowchart TD
    A[Instructor or Alternate Contact requests their course list] --> B[dbo.InstructorAllowed / dbo.AltContactAllowed SQL function]
    B --> C{ePermissionForCourse bitmask includes the needed bit?}
    C -- no --> X[Course omitted from the list]
    C -- yes --> Y[Course included]
```

**Merging duplicate students (cross-ref M01):** see Business rule 10 / CW-M11-043 — not re-diagrammed here.

## Notifications and documents

This module does not send email or generate documents itself. It supplies the **data** that other modules'
notifications/documents depend on:
- The four letter-lifecycle timestamps per registration (CW-M11-040) are read by the accommodation-letter
  mail-merge pipeline (M17) and the accommodation-request workflow (M04) to decide whether a letter is
  outstanding/overdue, but the letter template and generation logic live in M17.
- Course/instructor/subject display strings (`LookupCourseManager.GetCourseDescription/GetSubjectDescription`)
  are used to build human-readable course labels inside letters and emails composed elsewhere. `[CODE]`

## Permissions and settings

- **`ePermissionForCourse`** bitmask (per instructor/alt-contact, per course) — gates email/test-info/letter
  visibility; enforced via `dbo.InstructorAllowed`/`dbo.AltContactAllowed`. `[CODE]`
- **Settings** (all in the single large `Setting` enum, `Common.Public.Entities.Settings`) read by this module:
  - `SELFREGC_CourseEndDateAuthorizationExtensionInDays`
  - `TESTBOOKING_CourseEndDateAuthorizationExtensionInDays`, `TESTBOOKING_SpecialAccommodations`,
    `TESTBOOKING_AccommodationsExpiryDateCid`
  - `EXAMBOOKING_CourseEndDateAuthorizationExtensionInDays`, `EXAMBOOKING_SpecialAccommodations`
  - `INSTRUCTOR_AccommodationLetterCourseEndDateAuthorizationExtensionInDays`,
    `INSTRUCTOR_TestExamCourseEndDateAuthorizationExtensionInDays`, `INSTRUCTOR_DontShowStudentAccommodationCid`
  `[CODE]` — forwarded for the centrally-merged `settings-catalog.md`.
- No role/permission check was found inside the WCF service-manager layer itself (`CourseRegistrationServiceManager`/
  `LookupCourseServiceManager` are thin pass-throughs with no access-control code); authorization for staff-side
  operations appears to rely on the general staff-login/permission gate at the web-page level (see M02), not on
  anything specific to this module. `[INFERRED]`

## Integrations and jobs

- **M19 (Data sync/integration)** is the primary upstream producer of `LookupCourse`/`LookupInstructor`/
  `CourseRegistration` rows via the nightly SIS feed; `eRegistrationStatus` and the several `IsExemptFromDataSync`
  flags documented here exist specifically to let this module's manual edits survive that sync. Not deep-dived
  here per scope. `[CODE]`/`[INFERRED]`
- **M04 (Accommodations and requests)** consumes course/registration data for the student self-registration
  course picker (CW-M11-044) and the per-course accommodation-request workflow; `eStudentCourseAccommodationRequestStatus.Approved`
  (value 8, defined in M04's own enum) is read directly inside this module's `sp_CourseReg_GetStudentsWithAccommInfosForCourses`
  result mapping to compute `SelfRegIsApproved`. `[CODE]`
- **M08 (Test/exam booking)** consumes `LoadCoursesStudentIsAllowedToBookTestsForNow/FinalExamsForNow` and
  `LoadLookupCourseIdsWithAtLeastOneClassTestDefinition`. `[CODE]`
- **M12 (Instructor portal)** consumes the instructor-scoped course/roster operations (CW-M11-021–025). `[CODE]`
- **M15 (Veterans)** is the only confirmed consumer of the `Semester` entity/manager (CW-M11-007). `[CODE]`
- **M01 (People/MergeDuplicates)** triggers `MergeCourseRegistrations` when two student records are merged
  (CW-M11-043). `[CODE]`

## DB objects referenced

(Also forwarded for the centrally-merged `db-objects-referenced.md`.)

**Tables:** `lucourses` (courses/sections — live PK `LUCourseID`, 151,173 rows), `lucoursedata` (shared
subject+instructor lookup, `lookuplisttype` 0/1 — 7,098 rows, carries legacy `username`/`passwordhash` columns, see
Business rule 17), `lucourseinstructor` (secondary instructors — 35,466 rows, **no declared FK**), `lucoursealternatecontact`
(alternate-contact master — **1 live row**, **no declared FK** even from `LUCourses.alternatecontactid`),
`lucoursealtcontact`/`LuCourseAltContact` (secondary alternate-contact assignment — **0 live rows**, **no declared
FK**), `timetable` (92,317 rows, FK-backed to `LUCourses`), `lucoursesessiondate` (academic terms — display column
is `Description` not `Title`; **3 live rows**), `semester` (M15's Semester — **0 live rows**), `courses` (course
registrations — 202,768 rows, FK-backed to both `People` and `LUCourses`), `StudentCourseAccommodationRequest`
(read-only join, owned by M04), `exams` (read-only join, owned by M08), `people`/`peoplemingroup` (read-only join,
owned by M01), `Departments` (orphaned, CW-M11-045 — **0 live rows**, confirming it's dead at the data level too),
`TermsLookup` (new finding — unrelated one-off reporting table, see Business rule 19, no C# consumer).

**Views:** `vInstructorList`, `vAlternateContactList` (both confirmed: UNION of the primary FK-column on `lucourses`
with the corresponding no-FK join table, exactly as Business rule 5 describes), `vLookupCourses` (the full
join-everything projection backing the `LookupCourse` entity shape), `vInstructorPrimaryList` (new finding — "one
instructor per course, with fallback," consumed by M04/M08/M17, not previously documented — see Business rule 14),
`courseemailcontact` (new finding — bitmask-filtered instructor+alt-contact email recipients, see Business rule 13),
`lookup_courses` (new finding — recently-added, no confirmed consumer, see Business rule 18).

**Functions:** `dbo.InstructorAllowed` (scalar — **bitmask check disabled as of 2026-10-08, see Business rule 12**),
`dbo.AltContactAllowed` (scalar, permission-bit check, unchanged since 2012), `splitorderids` (table-valued, CSV-id
splitting), `EquivalentCourses`/`2`/`3`/`4`, `EquivalentCoursesAlt`(+`_UserDefined`), `EquivalentCoursesChooser` (new
findings — live in this module's schema but consumed by M13/M14, see Business rule 16).

**Stored procedures:** `ActiveStudentPids` (invoked via `EXEC ... INTO #tpids`, inside
`CourseRegistrationDAO.LoadActiveStudentsWithCourses`), `sp_CourseReg_GetStudentsWithAccommInfosForCourses`
(`CourseRegistrationDAO.LoadStudentsWithCourseAndAccommodationInfosByCourseIds`),
`sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved` (`LookupInstructorDAO.GetStudentsWithApprovedRequestsByCourseDate`),
`sp_UpdateTermsLookupByTerm` (new finding — one-off DBA tooling, not part of the live term mechanism, see Business
rule 19).

All other data access in this module is inline ad-hoc SQL through `Databases.DatabaseLayer`, not stored
procedures. `[CODE]`

## UI entry points

(Layout = `[NEEDS-HUMAN]` for all rows — only code-behind/controller classes are confirmed here.)

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/ctrls/Courses/ctrls_Courses_CtrlCurrentCourseChooser` | Student-context widget | Dropdown of a student's registered courses for the current session, used to drive other screens. `[CODE]` |
| `ClockWorkWeb/ctrls/Instructor/ctrls_Instructor_CtrlInstructorCourseChooser` | Staff/Instructor widget | Course picker scoped by minimum `ePermissionForCourse`, with manual "add course" fallback and an `OnInstructorIdentityRequired` event. `[CODE]` |
| `ClockWorkWeb/user/SelfRegC/user_SelfRegC_courses` (`Page`) | Student | Self-registration landing page: term chooser + `CtrlAccommodationRequestCoursesList`; handles course-request and letter-request submission events (raised into M04). `[CODE]` |
| `Common.UI.Web.AccommodationsRequest/Controls/CtrlAccommodationRequestCoursesList` | Student | Grid of the student's courses with per-course "can request now" gating (CW-M11-038) and request/letter-request events. `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_courses` (`Page`) | Instructor (M12) | Instructor's own course grid (RadGrid), term chooser, per-row commands. `[CODE]` |
| `ClockWorkWeb/user/instructor/user_instructor_icourse` | Instructor (M12) | Single-course instructor detail page (not opened in this pass). `[NEEDS-HUMAN]` |
| `Common.UI.Web.Instructors/CtrlCourseChooser`, `CtrlInstructorCourseList`, `CtrlStudentsInCourse` | Instructor (M12) | Unimplemented `WebControl` stubs (render only a `Text` property) — the real controls living in `ClockWorkWeb/ctrls/Instructor` appear to supersede these; likely dead scaffolding. `[CODE]` |
| `ClockWorkWeb/user/NotetakingStudents/user_NotetakingStudents_courses`, `user/NotetakingNotetakers/user_NotetakingNotetakers_AddCourse` | Student/Notetaker (M13) | Course pickers reused by the notetaking workflow. `[CODE]` (not deep-dived — M13 scope) |
| `ClockWorkWeb/user/TutoringStudents/CourseReg` | Student (M13) | Course picker reused by tutoring. `[CODE]` (not deep-dived — M13 scope) |
| `ClockWorkWeb/user/test/CourseRegistrationWrapper` | Staff/Student (M08) | Display wrapper around a course registration for test-booking screens. `[CODE]` (not deep-dived — M08 scope) |

## Open questions `[NEEDS-HUMAN]`

1. ~~Is `Department`/`DepartmentManager`/`DepartmentDAO` genuinely dead code~~ **Resolved/strengthened**
   `[CODE: live schema export]`: the live `Departments` table has **0 rows**. Combined with the already-confirmed
   absence of any C# consumer, this is as dead as a feature can be — both the code path and the data are empty.
   Safe to treat as confirmed-dead for rebuild purposes; no further staff confirmation needed on this point.
2. `CourseRegistrationStatus` (the lookup-list entity/DTO/mapper, distinct from the `eRegistrationStatus` enum)
   has no load/save method on any manager or DAO interface found — confirm it is unused, or find its consumer.
   **Refined** `[CODE: live schema export]`: no table matching this shape exists live either (`eRegistrationStatus`'s
   3 values are stored directly as a plain int on `courses.registrationstatus`), reinforcing that this is dead on
   both sides.
3. `LookupInstructor.Percentage` — no consumer of this field was found in this pass; confirm its purpose (FTE
   share of a course? teaching-load percentage for payroll/reporting?). *(DB evidence doesn't resolve this — the
   column wasn't independently re-examined in the live schema pull; still open.)*
4. The `isactive` column on `lucoursealternatecontact` is written by `UpdateAlternateContact`/`CreateAlternateContact`
   (defaulted `true` on create) but is selected and then **silently dropped** by every read path — confirm
   whether "deactivating" an alternate contact is supposed to hide them anywhere, and if so, where that check
   was meant to live. **Refined** `[CODE: live schema export]`: with only **1** live row in `lucoursealternatecontact`
   and **0** in `LuCourseAltContact`, this gap has had essentially no real-world impact at this institution so far
   — lower priority for the rebuild than it might otherwise be, though still worth fixing in principle.
5. `eCourseUsageType.Unknown` and `.StudentAccommodationLetters` have no case in
   `IsCourseCurrentlyInScopeForActionByStudentOrProf`'s switch and fall through to "no extension days" — confirm
   whether that is intentional (e.g. "letters," once issued, never need an extension) or a gap.
6. `ISemesterManager` has no WCF service contract (`ISemester` was searched for and not found) — confirm whether
   Semester CRUD is reachable from any UI at all (staff client screen not in this decompile?), since its only
   found consumer (`VetsBenefitApplicationManager`) only *reads* current/next/by-id, never creates or updates one
   in the code paths traced. **Refined** `[CODE: live schema export]`: the live `Semester` table has **0 rows** —
   not only is the write path unconfirmed, nothing has ever actually been written, by any path. Ask staff directly
   whether Semester-scoped VA benefit periods are a feature actually in use, or planned-but-never-adopted.
7. Confirm with staff whether the WinForms desktop client (if still in use — see `00-assembly-map.md` open
   question 1) has its own course/term/registration management screens beyond what's described here; this
   decompile's `DynamicScreens`/`ClockWorkAPI` projects were not searched for course-specific screens in this pass.
8. **New, high-priority** `[CODE]`+`[NEEDS-HUMAN]`: is the disabling of `InstructorAllowed`'s permission-bitmask
   check (Business rule 12, live change dated 2026-10-08) an intentional product decision, or an unintentional
   regression? As currently live, every instructor assigned to a course — regardless of their stored
   `ePermissionForCourse` value — is allowed full access (test info, accommodation letters online) that the
   bitmask was designed to selectively withhold. This directly affects what student accommodation data an
   instructor can see online and should be confirmed with staff/the vendor before the rebuild either carries the
   current (unchecked) behaviour forward or restores the original bitmask check.
9. **New** `[CODE]`+`[NEEDS-HUMAN]`: what is `LUCourseData.username`/`passwordhash` (Business rule 17) actually
   for? It's read (for display only, in the admin bulk instructor-management view) but no authentication code
   path consuming it was found — confirm whether this is a dead legacy credential column (like M12's separate
   `userinstructor` password column) or still meaningfully populated/used by some integration not traced here.
10. **New** `[CODE]`+`[NEEDS-HUMAN]`: is `TermsLookup`/`sp_UpdateTermsLookupByTerm` (Business rule 19) still used
    by any external report or BI tool? It has no C# consumer and looks like 2016-era one-off tooling unrelated to
    the live `AcademicTerm` mechanism — confirm it's safe to leave out of the rebuild entirely.

## Pain points and improvement ideas

*(Observations from the code only — not confirmed with staff.)*

1. **`Department` is fully-built dead code.** A table, entity, DTO, AutoMapper profile, manager interface+impl,
   and DAO interface+impl all exist for "Department," with real CRUD SQL — but zero other classes in the
   solution reference any of it, and it has no WCF contract. Either a removed feature or a never-finished one;
   either way it's pure maintenance weight with no behaviour behind it.
2. **`IDepartmentDAO.GetDepartments()` (the plural "load all") is literally unimplemented** — `throw new
   NotImplementedException()` — even though its singular counterparts (`GetDepartment(id)`/`GetDepartment(name)`)
   work. If this bones ever gets wired up, that's an immediate crash.
3. **`CourseRegistrationStatus` is a second dead lookup-list entity** in the same domain, with the same shape
   (full entity+DTO+mapper, zero load/save call sites) — suggests a pattern of partially-built admin screens in
   this area that never shipped.
4. **The `isactive` flag on alternate contacts is write-only.** Every SELECT in `AlternateContactDAO` includes
   `ac.isactive`, but the record-to-entity mapper never reads it into the `AlternateContact` object — so no
   business logic anywhere can actually act on whether an alternate contact is "active." If there's a
   deactivate-this-contact UI, it silently does nothing downstream.
5. **`Term`/`Duration` are un-normalized free text on every course row**, duplicated across potentially
   thousands of course/section rows per term, instead of a foreign key into `AcademicTerm`. This both wastes
   storage and makes it possible for a course's `Term` string to drift out of sync with the actual
   `AcademicTerm` definitions (nothing validates them against each other).
6. **Near-identical ~40-line SQL text is copy-pasted six-plus times** across `QueryStorageCourseRegistration`
   and `QueryStorageLookupCourses` (the "course + subject + instructor + timetable + alternate contacts" join),
   varying only in the `WHERE` clause — a maintenance hazard: a schema change (e.g. a renamed column) has to be
   hand-applied in every copy or a query silently breaks.
7. **`CourseRegistrationManager.LoadCoursesStudentIsAllowedToBookTestsForNow` and
   `...FinalExamsForNow` are near-duplicate methods** (identical structure, different Setting keys) — a prime
   candidate for parametrizing into one method in a rebuild.
8. **No permission/authorization check found at the service-manager layer** for any operation in this module —
   if a caller can reach the WCF endpoint at all, every CRUD/load operation runs. This may be fine if enforcement
   genuinely lives entirely at the web-page/session layer (M02), but it means this module's own code offers no
   defence in depth.
