# M04: Accommodations and requests

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/Accommodations` (4 files),
`Common.Public/TechnoPro/Common/Public/Entities/StudentAccommodationRequests` (24 files, incl.
`SelfRegEmail/` and `SelfRegProcessing/` subfolders), `ClockWorkServer.Contracts/.../DTO/Accommodations` (4),
`ClockWorkServer.Contracts/.../DTO/DynamicForms` (request/response DTOs for `IAccommodations` — see Business
rule 1), `ClockWorkServer.Contracts/.../DTO/StudentAccommodationRequests` (34),
`ClockWorkServer.Contracts/IAccommodations.cs`, `IStudentAccommodationReq.cs`, `ISelfReg.cs`,
`Common.Core/TechnoPro/Common/Core/DynamicForms/AccommodationsManager.cs`,
`Common.Core/TechnoPro/Common/Core/StudentAccommodationRequests/*` (`StudentAccommodationRequestManager`,
`SelfRegManager` — 1829 lines, `SelfRegTrackingManager`, `SelfRegAccommodationLetterDeliveryManager`),
`Common.Core/TechnoPro/Common/Core/Legacy/LegacyAccommodationManager.cs`,
`Common.ICore/ICore/DynamicForms/IAccommodationsManager.cs`,
`Common.ICore/ICore/StudentAccommodationRequests/*`,
`Common.DAO.Impl/Common/DAO/Impl/DynamicForms/AccommodationsDAO.cs` (989 lines),
`Common.DAO.Impl/Common/DAO/Impl/StudentAccommodationRequests/*` (`StudentAccommodationRequestDAO`,
`SelfRegDAO`, `SelfRegTrackingDAO`, `QueryStorageStudentAccommodationRequest`),
`ClockWorkServer.Common.Services.Impl/{AccommodationsServiceManager,StudentAccommodationReqServiceManager,
SelfRegServiceManager}.cs`, `Common.UI.Web.AccommodationsRequest/*` (9 files — student self-reg controls),
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/SelfRegC/*` (student pages), `ClockWorkWeb/.../Areas/Loa/*`,
`ClockWorkWeb/.../Areas/ExternalAccess/*`. Settings catalogue cross-checked in
`Common.Public/TechnoPro/Common/Public/Entities/Settings/Setting.cs` (SELFREGC_* block, lines ~242-378).
Coverage: 19 of 19 WCF operations mapped (`IAccommodations` 7, `IStudentAccommodationReq` 10, `ISelfReg` 2).

## Purpose

This module is how a student's approved disability/accommodation profile gets captured, how that profile is
applied to a specific course registration, and how a student self-manages ("self-registers") whether their
standing accommodations still apply at the start of each course — triggering an automated approval and
instructor-notification workflow instead of requiring staff to touch every case. `[CODE]` It sits directly on
top of the Dynamic Forms engine (M16): there is no independent "accommodation" data store — see Business rule
1, the single most important fact about this module. `[CODE]`

## Actors and roles

- **Student** — views their registered courses, self-registers each term/course by confirming, requesting
  changes to, or requesting additional accommodations; can view/download their own accommodation letter once
  approved. `[CODE]` (`Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestGroup`,
  `ClockWorkWeb/user/SelfRegC/*`)
- **Accessibility-office staff/advisor** — defines the accommodation catalogue (as dynamic-form controls on
  the fixed "Accommodations" screen, screen #4 — see Business rule 1), sets a student's standing/template
  accommodations and per-course overrides, reviews and approves/denies self-reg change requests via the WCF
  contract (`UpdateRequestStatus`), and is the recipient of advisor/special-accommodation notification emails.
  `[CODE]`. **No concrete UI caller for the staff-facing approve/deny operation was found in this decompile**
  — see Open questions.
- **Instructor** — receives an automated email with a secure link to the student's accommodation letter once
  a request is auto-approved; can view/download the letter from the instructor portal (M12). `[CODE]`
  (`SelfRegManager.SendInstructorEmail`, `Areas/Loa/LoaLogicController`)
- **Assigned advisor** — a specific staff person attached to a student's case (`common.assignedcounsellorpid`
  — see M03), optionally emailed whenever a self-reg request isn't auto-approved, carries a note from the
  student, or contains a "special" (flagged) accommodation. `[CODE]`
- **System/self-reg engine** — the `SelfRegManager.ProcessSelfRegRequest` decision logic that classifies each
  submitted course into Approve / send-back-to-staff / park-pending-missing-instructor-email and fires the
  resulting emails. `[CODE]`
- **External custom-logic-rule recipient** — an arbitrary email address or hashed-link student-letter portal
  reachable without a normal login, driven by per-institution `SelfRegEmailLogicRule`s (see Workflows §3).
  `[CODE]` (`Areas/Loa/LoaLogicController`)

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M04-001 | Load a student's accommodations for a specific course, or fall back to their template | Student, Staff, System | Returns the student's accommodation values for `(PersonId, CourseId)`; if no per-course override row exists, transparently returns the student's `CourseId=0` "template" (standing) values instead, and reports which case applied. | `[CODE]` `IAccommodations.LoadAccommodationsByStudentAndCourseOrTemplate`, `AccommodationsManager`/`AccommodationsDAO` | [CODE] |
| CW-M04-002 | Load the accommodation-value change history for a student+course | Staff | Returns `DynamicDataChange` rows (one per historical edit) sourced from the `AccommodationsApproval` archive table, scoped to edits since a given date. | `[CODE]` `IAccommodations.LoadAccommodationChanges`, `AccommodationsDAO.LoadAccommodationChanges` | [CODE] |
| CW-M04-003 | Get/compute a student's accommodations expiry date | Staff, System | Reads the value of whichever dynamic control is configured (by control-id setting) as "the" expiry-date field, scoped to the student's template (`courseid=0`) row. | `[CODE]` `IAccommodations.GetStudentAccommodationsExpiryDate`, Setting `TESTBOOKING_AccommodationsExpiryDateCid` | [CODE] |
| CW-M04-004 | Batch-load expiry dates for many students | Staff, System | Same as CW-M04-003 but for an arbitrary list of person ids in one round trip (sync and async variants). | `[CODE]` `IAccommodationsManager.LoadAccommodationExpiryDatesForStudents(Async)` | [CODE] |
| CW-M04-005 | Load a student's registered courses joined with their accommodations | Staff, Student (via UI) | Drives the course-list dashboards: one row per course registration in a date range, each carrying the resolved (per-course-or-template) accommodation list. Optionally also folds in "offline"/template-only (non-course) accommodations. | `[CODE]` `IAccommodations.LoadStudentsRegisteredCoursesWithAccommodations` | [CODE] |
| CW-M04-006 | Load registered courses joined with BOTH accommodations and the self-reg request record | Staff, Student (via UI) | Same as CW-M04-005 but also left-joins the `StudentCourseAccommodationRequest` row (status, advisor, notes) for each course — the query that backs the student's "my courses" self-reg landing page. | `[CODE]` `IAccommodations.LoadStudentsRegisteredCoursesWithAccommodationsAndRequests` | [CODE] |
| CW-M04-007 | Clear a student's course (or template) accommodations | Staff | Archives the current values into `AccommodationsApproval` (tagged as a "Deleted" change, carrying a `RequiresApproval` flag) then deletes them from the four per-flavour value tables. Used before re-applying a different accommodation set. | `[CODE]` `IAccommodations.ClearAccommodations`, `AccommodationsDAO.ClearAccommodations` | [CODE] |
| CW-M04-008 | Mark an accommodation letter as issued | Staff, System | Stamps `courses.dateletterissued=now()` for the given course(s) and appends a row to `accommodationloaissued` (issuance log, method=0). Triggered manually by staff or as a side effect of other flows (e.g. legacy LOA logging). | `[CODE]` `IAccommodations.MarkAccommodationLetterIssued` | [CODE] |
| CW-M04-009 | Merge or replace one person/course's accommodations onto another | Staff | Used by the duplicate-student-merge flow (M01/M22): either adds the source's values only where the destination has none ("merge") or wholesale deletes-then-copies ("replace"), always skipping a configured ignore-list (e.g. the accommodations-expiry-date control). | `[CODE]` `IAccommodations.MergeOrReplaceAccommodations` | [CODE] |
| CW-M04-010 | Load active students with their template-level accommodations (batch/report query) | Staff, Reports (M18) | A reporting-oriented read: for every "active" student (per a stored `ActiveStudentPids` procedure) returns their template (course-independent) accommodation data set. | `[CODE]` `IAccommodationsManager.LoadActiveStudentsWithTemplateAccommodations` | [CODE] |
| CW-M04-011 | Find which of a set of courses a student has at least one checked-in accommodation for | Staff, System | Given a set of control ids and course ids, returns which courses actually have a non-null/non-zero value recorded for any of those controls — used to decide which per-course rows are "real" vs. empty. | `[CODE]` `IAccommodationsManager.LoadCoursesStudentHasAtLeastOneAccommodationCheckedIn` | [CODE] |
| CW-M04-012 | Submit/upsert a per-course accommodation request | Student (via self-reg), Staff | Inserts a new `StudentCourseAccommodationRequest`, or — if one already exists for that `(PersonId, LuCourseId)` — updates it in place rather than creating a duplicate. `DateApproved` is computed automatically from status (see Business rule 6). | `[CODE]` `IStudentAccommodationReq.AddRequest`, `StudentAccommodationRequestDAO.AddRequest` | [CODE] |
| CW-M04-013 | Load a student's course registrations joined with their request record, by date range | Student, Staff | The read that backs the self-reg "my courses" screen: course + resolved accommodations + (if any) the active request and its status. | `[CODE]` `IStudentAccommodationReq.LoadCourseRegistrationsWithRequestByStudentAndDate`, `StudentAccommodationRequestManager` | [CODE] |
| CW-M04-014 | Load a request by id / by student+course / by student+date range | Staff, System | Simple lookups used throughout the workflow and history screens. | `[CODE]` `IStudentAccommodationReq.LoadRequestById`, `LoadRequestsByStudentAndDate`, `StudentAccommodationRequestManager.LoadRequestByStudentAndCourse` | [CODE] |
| CW-M04-015 | Update a request's notes/status fields directly | Staff | Generic update of an existing request row (status, Note1, Note2); `DateApproved` is recomputed the same way as on insert. | `[CODE]` `IStudentAccommodationReq.UpdateRequest` | [CODE] |
| CW-M04-016 | Soft-delete a request | Staff | Sets `isactive=0`; the row and its modification items remain in the DB for audit/history but drop out of every "active" query. | `[CODE]` `IStudentAccommodationReq.DeleteRequest`, `StudentAccommodationRequestDAO.DeleteRequest` | [CODE] |
| CW-M04-017 | Load requests/course-registrations by status (staff worklist) | Staff | Returns every request matching a (possibly bitwise-combined) status filter, optionally restricted to a course-date range. The natural "pending requests needing staff attention" query. | `[CODE]` `IStudentAccommodationReq.LoadCourseRegistrationsWithRequestByStatus`, `QueryStorageStudentAccommodationRequest.QS_REQUESTS_BY_STATUS` | [CODE] |
| CW-M04-018 | Approve/deny/re-route a request's status | Staff | The single operation that moves a request between `PendingWaitingForStaff` / `PendingWaitingForStudent` / `Denied` / `Approved` / `InstructorInfoMissing` (see state diagram). **No UI caller found** — see Open questions. | `[CODE]` `IStudentAccommodationReq.UpdateRequestStatus` | [CODE] |
| CW-M04-019 | Load the full change-history log for a student+course's requests | Staff | Calls the one confirmed stored procedure in this module, `sp_SelfReg_AccommodationRequestHistory`, returning Added/Updated/Deleted entries with who/when/old-status. | `[CODE]` `IStudentAccommodationReq.LoadStudentCourseAccommodationRequestHistory` | [CODE] |
| CW-M04-020 | Student self-registration decision engine | Student, System | Given the student's choice (correct-as-is / need-additional / need-change-or-remove) and the accommodations they checked/unchecked per course, decides per course whether to auto-approve, park pending missing instructor email, or send back to staff — see Workflows §1. | `[CODE]` `ISelfReg.ProcessSelfRegRequest`, `SelfRegManager.ProcessSelfRegRequest` | [CODE] |
| CW-M04-021 | Copy a student's template accommodations onto a specific course on self-reg completion | System | For every approved/auto-processed course, deletes any existing per-course accommodation rows then re-copies the student's template (`courseid=0`) values across — except control ids the student unchecked ("Remove" modification items) or that are configured to be skipped. | `[CODE]` `SelfRegDAO.CopyAccommodationsToCourse` | [CODE] |
| CW-M04-022 | Instructor notification email on auto-approval | Instructor | Sent only when request status is `Approved` and the course's instructor has an email on file; skipped if an accommodation-specific "don't show to instructor" dynamic control is checked for that student. Contains a secure (base64+encrypted, time-stamped) link to `user/instructor/iletter.aspx`. | `[CODE]` `SelfRegManager.TryToSendInstructorEmail`/`SendInstructorEmail`, Setting `INSTRUCTOR_DontShowStudentAccommodationCid` | [CODE] |
| CW-M04-023 | Retry instructor email for requests parked on missing instructor info | Staff/System (intended) | `SelfRegManager.SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests` re-attempts the instructor email for every `InstructorInfoMissing` request whose course hasn't ended, and promotes it to `Approved` on success. **No caller found anywhere in the decompile** (not a job, not a WCF op, not a web page) — appears to be dead/unreachable code. | `[CODE]`/`[NEEDS-HUMAN]` | [CODE] |
| CW-M04-024 | Per-institution custom notification/letter-routing rules | Staff (config), System | `SelfRegEmailLogicRule`s (XML setting `SELFREGC_LogicEmailsRules`), each matching on student/accommodation data via `SelfRegDataFieldMatchingRule`s, can cancel the normal instructor email and/or fire an extra email (to arbitrary `NotificationEmails`) with a hashed link into the external student-letter portal. Gated per-rule by the requesting staff user's group membership. | `[CODE]` `SelfRegManager.FindRulesThatMatch`/`FindLogicRuleThatApplies`, `eSelfRegEmailLogicType` | [CODE] |
| CW-M04-025 | Staff/advisor notification emails | Staff, Advisor | Always sends one staff-notification email per self-reg submission; conditionally emails the student's assigned advisor when at least one course wasn't auto-approved or carried a student note, and separately when at least one checked accommodation is flagged "special" (`SELFREGC_SpecialAccommodationControlIds`). | `[CODE]` `SelfRegManager.ExecutePostJobListExecuteActions`/`SendAssignedAdvisorEmail*` | [CODE] |
| CW-M04-026 | Student confirmation email + optional point-of-contact log entry | Student | Confirms submission to the student; if `SELFREGC_CreatePocsForSubmittedRequests` is on, also logs a point-of-contact (M05) record of the interaction. | `[CODE]` `SelfRegManager.SendOneStudentEmail` | [CODE] |
| CW-M04-027 | External/hashed-link student-letter download portal | Instructor/third party, Student | `Areas/Loa/LoaLogicController` lets a recipient who matched a custom logic rule view/download the student's accommodation letter(s) for allowed courses via a signed (hash + plaintext + 120-day-expiring) URL, without a normal login. | `[CODE]` `LoaLogicController.StudentLetters/DownloadLetter(s)`, `SelfRegManager.GetCoursesAllowedBySelfRegCustomLogicRulesToViewLoaFor` | [CODE] |
| CW-M04-028 | Single external accommodation-letter access page | External party | `Areas/ExternalAccess/ExtAccommodationSingleLetterController` — a controller with one `Index()` action and an empty view-model; no business logic found in this decompile. `[NEEDS-HUMAN]` what, if anything, this page actually does beyond rendering a (not-decompiled) view. | `[CODE]` | [CODE] |
| CW-M04-029 | Student self-reg eligibility gating (course window + expiry + authorization control) | Student (self-service) | A course is only offered for self-reg while `today <= course.EndDate + SELFREGC_CourseEndDateAuthorizationExtensionInDays`; if `SELFREGC_DontAllowStudentsToCompleteSelfRegForCoursesStartingAfterAccommodationsExpiryDate` is on, courses starting after the student's accommodations-expiry date are excluded entirely; a configurable dynamic control (`SELFREGC_ControlIdToAuthorizeStudentForAccommodationsRequestSystem`) can block a specific student from the whole feature with a custom message. | `[CODE]` `CtrlAccommodationRequestGroup.MyInit`, Setting block above | [CODE] |
| CW-M04-030 | Hidden / auto-approved accommodation controls | Staff (config) | Accommodation controls can be fully hidden from the self-reg checklist (optionally auto-approved, `SELFREGC_HiddenControlIds_AutoApproveHiddenAccommodations`) or shown-but-not-uncheckable (`SELFREGC_VisibleButUncheckableControlIds_AutoApproveHiddenAccommodations`) — lets an institution keep sensitive/fixed accommodations out of student self-service control. | `[CODE]` `SelfRegManager.ProcessAccommodations` | [CODE] |
| CW-M04-031 | Per-exam-appointment accommodation selection snapshot | Staff/System (Test booking, M08 boundary) | Found via DB export, not previously documented: when a specific control needs to be "turned on" for a specific exam appointment, the system snapshots the student's current accommodation value (resolved via `AccommodationsCourseOrTemplate`) into table `AccommodationsTest`, keyed by `(ExamId, AppointmentId, PersonId, ControlId)`; a parallel delete path removes specific controls from a sitting. Decoded for display by view `accommodationstestdata`. 225,755 live rows, modified as recently as late 2025 — a heavily-used mechanism. | `[CODE]` `TestBookingDAO` (inline SQL), `ClockWorkAPI/Test.cs → GetAccommodationsChecked`, view `accommodationstestdata` | [CODE] |

## Business rules

1. **"Accommodations" are not an independent data model — they are a specially-tagged use of the Dynamic
   Forms engine (M16), on one fixed dynamic screen.** `[CODE]` Concrete evidence, strongest first:
   - `AccommodationData : IDynamicDataHoldingObject` — its `Data` property is a plain `DynamicData` (the same
     class every other dynamic form field uses), and its `Detail` property (`ExtendedAccommodationInfo`) is
     pure descriptive metadata (approved/expiry/note/group/type) layered on top. `AccommodationData.cs`
   - The entire `IAccommodations` WCF contract's request/response DTOs (`LoadAccommodationChangesReq`,
     `ClearAccommodationsReq`, `MergeOrReplaceAccommodationsReq`, etc.) are physically filed under the
     `DTO/DynamicForms/` namespace/folder, not `DTO/Accommodations/` — Phase 1's observation confirmed.
   - `eDynamicFormType` (the fixed taxonomy of every dynamic-form "type" in the whole system — `PerStudent`,
     `PerAppointment`, `Survey`, `PerCase`, …) has a dedicated member, `Accommodation`
     (`[DynamicFormType("AccommodationPS", true, PersonId, CourseId)]`) and a template-only sibling
     `AccommodationTemplateOnly` (`CourseId` omitted). Accommodations are one of roughly fifteen first-class
     dynamic-form types, keyed by `(PersonId, CourseId)`.
   - `AccommodationsDAO`'s SQL is built entirely on the generic dynamic-forms value tables
     (`maininfoaccommodationps`, `otherinfoaccommodationps`, `datetimeinfoaccommodationps`,
     `imageinfoaccommodationps` — one per data-type "flavour", the per-student/per-course variant of the
     generic `*infops` family) joined to `dynamicscreencontrols`/`dynamiccontrols` filtered to
     **`screenNum=4`**, the hard-coded dynamic-screen number reserved for the "Accommodations" form. The
     `accommodations` table is a *definition/catalogue* table — one row per accommodation type, keyed by
     `controlid` (a dynamic-forms control id) — carrying fixed boolean columns (`extratime`, `isalone`,
     `needscomputer`, `needsreaderscribe`, `availableinallrooms`, `isgroup`, `tapedexams`, `other`,
     `enlarged`, `showonletter`, `showonreport`) that `AccommodationsDAO.GetExtendedAccommodationInfoFromRecord`
     maps straight onto the `eAccommodationType`/`eAccommodationGroup` bit flags. In other words: **the fixed
     `eAccommodationGroup`/`eAccommodationType` taxonomy is metadata *about* a dynamic-forms control**, not a
     parallel catalogue — defining a new accommodation type means defining a new dynamic control on screen 4
     and tagging it with these flag columns, not adding a row to some separate accommodations table that
     stands apart from Dynamic Forms. `[CODE]`
   - `courseid=0` on any of the four value tables means "template" (the student's standing accommodations,
     independent of any course); `courseid>0` means a per-course override. `dbo.AccommodationsCourseOrTemplate`
     (a SQL scalar function) resolves which applies for a given student+course, and `AccommodationData` always
     carries whichever one actually has data. `[CODE]` `AccommodationsDAO.LoadAccommodationsByStudentAndCourseOrTemplate`
   - Several `SELFREGC_*`/`TESTBOOKING_*`/`INSTRUCTOR_*` settings are themselves typed as "pick a dynamic
     control id" (`SettingSemantic.CONTROLID_PERSTUDENT`/`CONTROLIDS_ACCOMMODATIONS`) — e.g. the accommodations
     expiry date and the "don't show to instructor" flag are each just a configured reference to a specific
     dynamic control on screen 4, not hard-coded columns. `[CODE]`
   - **Implication for a rebuild:** M04 and M16 cannot be cleanly separated without either (a) keeping
     accommodations as a thin, metadata-tagged subset of a generic custom-fields engine, or (b) deliberately
     promoting accommodations to a first-class, independently-modeled entity (which the current system
     explicitly does not do). `[INFERRED]`
2. **A student has at most one *active* request per course.** `AddRequest` looks for an existing
   `StudentCourseAccommodationRequest` row by `(personid, lucourseid)` and updates it in place instead of
   inserting a duplicate; there is no history of "requests" as distinct rows, only one current row per course
   plus a side audit trail (Business rule 5). `[CODE]` `StudentAccommodationRequestDAO.AddRequest`
3. **Self-registration's outcome depends on three things, checked in order:** (1) whether the student's
   accommodations have expired relative to the course start date (if `SELFREGC_DontAllow...` is on) → the
   course is aborted/skipped entirely; (2) what the student indicated
   (`eSelfRegCoursesAccommodationsStatus`) — anything other than "my accommodations are correct" always routes
   to staff (`PendingWaitingForStaff`), regardless of `SELFREGC_NeverApprove`; (3) if accommodations are
   correct-as-is, `SELFREGC_NeverApprove` forces staff review anyway, otherwise the system tries to
   auto-approve. `[CODE]` `SelfRegManager.ProcessSelfRegRequest`
4. **Auto-approval still depends on the instructor having an email on file.** Even on the "happy path" (no
   changes requested, auto-approve allowed, no matching rule cancels the professor email), if the course's
   primary instructor has no email address the request is parked at `InstructorInfoMissing` rather than
   `Approved` — i.e. the system will not mark a request Approved while it cannot actually notify the
   instructor (except when a matching `SelfRegEmailLogicRule` has `CancelProfEmail` set, which approves
   without ever requiring an instructor email). `[CODE]` `SelfRegManager.ProcessSelfRegRequest`
5. **Every insert/update/delete on a request writes a point-in-time snapshot to a separate audit database
   (`DatabaseLayerFactory.ClockWorkTracking`), not the main `ClockWork` connection** — `archive_StudentCourseAccommodationRequest`,
   tagged `Added`/`Updated`/`Deleted` (`eStudentCourseAccommodationRequestHistoryItemHowModified`, encoded as a
   single character). This write is fire-and-forget (`Task.Run`, not awaited by the caller) and failures are
   only logged, never surfaced — if the tracking database is unreachable the main operation still succeeds.
   `[CODE]` `StudentAccommodationRequestManager.AddArchiveEntryFor*Async`,
   `StudentAccommodationRequestDAO.CreateNewArchiveEntry`
6. **`DateApproved` is a derived field, not independently settable.** Every write path (`AddRequest`,
   `UpdateRequest`, `UpdateRequestStatus`) recomputes it with the same SQL pattern: cleared to `NULL` whenever
   status isn't `Approved` (8); stamped to `getdate()` the first time status becomes `Approved` if it wasn't
   already set; left unchanged if it was already `Approved` and stays `Approved`. `[CODE]`
   `StudentAccommodationRequestDAO.AddRequest/UpdateRequest/UpdateRequestStatus`
7. **Deleting a request is a soft delete** (`isactive=0`); every "load" query filters `isactive=1`, so a
   deleted request simply stops appearing anywhere (including the staff worklist and the student's course
   list) but its history/audit rows remain. `[CODE]` `StudentAccommodationRequestDAO.DeleteRequest`
8. **Clearing accommodations is itself an auditable, optionally-approval-gated action**: before deleting the
   four per-flavour value rows, `ClearAccommodations` snapshots them into `AccommodationsApproval` tagged
   `status=4` (the "Deleted" value of the *data-change* enum, `eDynamicDataChangeAction` — a different enum
   from the request-status one) together with the caller-supplied `RequiresApproval` flag, so a clear can be
   reviewed/undone from the change-history view (CW-M04-002) even though the live data is already gone.
   `[CODE]` `AccommodationsDAO.ClearAccommodations`
9. **On self-reg completion, per-course accommodation values are a full copy-then-filter from the student's
   template, not an edit of what was there before.** `CopyAccommodationsToCourse` deletes all four per-course
   value rows for that student+course and re-inserts from the `courseid=0` template, excluding (a) control ids
   the student explicitly unchecked (an `eStudentCourseAccommodationModificationType.Remove` item) and (b)
   control ids configured to be skipped (hidden-and-not-auto-propagated accommodations). This means per-course
   overrides made outside the self-reg flow are destroyed the next time the student self-registers for that
   course. `[CODE]` `SelfRegDAO.CopyAccommodationsToCourse` [INFERRED: destructive-overwrite consequence]
10. **The request-status enum is marked `[Flags]` but is used almost entirely as a single discrete value**,
    and the one place that explicitly branches on a *combined* value
    (`PendingWaitingForStaff | PendingWaitingForStudent`) routes it to the same generic "Unknown, please
    contact us" bucket as an actually-invalid value — i.e. combining the flags produces a result
    indistinguishable from an error, suggesting the `[Flags]` attribute is vestigial rather than load-bearing.
    `[CODE]` `CourseWithStudentAccommodationRequestView.Status` — see Pain points.
11. **Instructors can be hidden from seeing that a *particular* student has accommodations at all**, via a
    configurable dynamic control (`INSTRUCTOR_DontShowStudentAccommodationCid`); if set and checked for that
    student, the auto-approval instructor-notification email is suppressed outright (status returns
    `FailedProfNotAllowedToSeeStudentAccommodationLetter`) even though the request itself is still marked
    `Approved`. `[CODE]` `SelfRegManager.TryToSendInstructorEmail`
12. **`dbo.AccommodationsCourseOrTemplate`'s real logic, confirmed by reading the live function body**: given
    `(PersonId, LuCourseId)`, it checks whether *any* of the four per-flavour value tables has at least one row
    for that exact `(personid, courseid=lucid)` pair **whose `controlid` is one placed on screen 4** (the
    Accommodations screen) — if so, returns the course id (use the per-course override); otherwise returns `0`
    (fall back to template). `[CODE]` `dbo.AccommodationsCourseOrTemplate`. **This same "template or course"
    resolution is independently re-implemented two more times in the live database** — view
    `accommodationtemplateorcourse` (joins `Courses`/`LUCourses`/`accommodationdata` and takes
    `MAX(courseid)` where `courseid = the course OR courseid = 0`, with no screen-4 restriction) and view
    `studentcourseaccommodations` (joins `courses` to `accommodationdata` on an exact course-id match only,
    `COALESCE`'d to 0 on no match). All three should agree in the overwhelmingly common case. **Corrected
    2026-12-09:** "none of the three has a confirmed caller for the two views" is wrong — **two** of the three
    have a confirmed caller: `AccommodationsCourseOrTemplate` itself (the function) is called pervasively from
    the DAO/stored-proc layer (`AccommodationsDAO`, `TestBookingDAO`, the SQL behind `ClockWorkAPI/Test.cs`), and
    the view `studentcourseaccommodations` is called from `ClockWorkController.Accommodation.LoadAccommodations`'s
    single-course path via `QueryStorage.QS_Select_StudentAccommodations`. Only the view
    `accommodationtemplateorcourse` is confirmed to have zero callers. See Pain points.
13. **A student's accommodations can be "pinned" per exam appointment, as a one-time copy that then lives
    independently of the student's ongoing template/course data.** Table `AccommodationsTest`
    (`ExamId, PersonId, ControlId, AppointmentId, WhoSelected, DateModified, ValBytes/ValInt/ValDate`, no
    declared PK or FK) is **new, not previously documented anywhere in Phases 1-3** despite having **225,755
    rows** and being modified as recently as 2025-12-28 — a heavily-used, live mechanism. The write path
    (found in `TestBookingDAO`): when a specific exam/appointment needs accommodation control `@cid` turned on
    for student `@pid`, the code first checks `NOT EXISTS` for that exact `(examid, appointmentid, personid,
    controlid)` tuple; if none exists, it resolves the student's *current* value for that control via
    `accommodationdata`/`AccommodationsCourseOrTemplate` and inserts a frozen copy, stamping `whoselected`/
    `datemodified`. A separate delete path removes specific control ids for a given appointment+person. The
    decode view `accommodationstestdata` (also new/undocumented) mirrors `accommodationdata`'s decode logic
    but reads from `AccommodationsTest` joined through `appointmentcourses`/`accommodationdata`/`Accommodations`
    instead. This is a genuine M04/M08 boundary feature — the per-sitting accommodation checklist used by
    Test/Exam booking (M08) is built entirely on M04's accommodation catalogue/value model but snapshots it
    into its own table once a control is "picked" for a specific appointment. `[CODE]`
    (`Common.DAO.Impl/.../AppointmentsTestBooking/TestBookingDAO.cs`, `ClockWorkAPI/Test.cs`,
    view `accommodationstestdata`) — cross-reference for M08.
14. **`Accommodations.showOnLetter` (and its per-value override, `*InfoAccommodationPS.showonletter`) are
    bit-flags stored as `int`, not plain booleans — confirmed by live SQL, not just inferred from the column
    type.** `TestBookingDAO`'s read of `accommodationstestdata`/`accommodationdata` filters on
    `ad.showonletter & 2 = 2` specifically when building the test-booking accommodation checklist, implying
    bit value `2` means something like "show on the test/exam accommodation list" as a distinct flag from
    whatever bit `1` (or other bits) mean for the general letter. The exact full bit-meaning table was not
    found documented anywhere in code (settings, enums, or comments) — `[NEEDS-HUMAN]`/`[CODE]` (existence of
    the bit-test itself is `[CODE]`; the full meaning of each bit is not confirmed).
15. **The Reports engine (M18) has a direct, confirmed read path onto accommodation data that bypasses
    `AccommodationsDAO`/`IAccommodations` entirely.** View `accommodationdataactive` (a filtered variant of
    `accommodationdata` — excludes expired/offline/declined values and restricts to controls actually on
    screen 4) is read by `ReportFunctions/ReportFunction.cs` and `Common.DAO.Reports.Impl/Legacy/ReportFunction.cs`,
    as well as by the WinForms-API `AccommodationList`/`Accommodation` classes (`ClockWorkAPI`/
    `ClockWorkWebAPI`) and `DynamicDataForReportsDAO`. This view was not previously documented at all. `[CODE]`
16. **Two separate "who/when approved this" tracking mechanisms exist in the schema and neither is ever used
    by any code found in this decompile.** `StudentCourseAccommodationRequest.WhoApprovedPersonId` (request
    level) and `AccommodationsApproval.approvedby`/`.approvedstatus`/`.approveddate` (per-value level) all have
    **zero references anywhere in the decompiled C#** — confirmed by a repository-wide search, not just within
    `AccommodationsDAO`. The only `AccommodationsApproval` column actually written by any code is
    `requiresapproval` (set once, by `ClearAccommodations` — Business rule 8). This directly bears on Open
    question 1: even where the system *does* track something close to "this was approved," it never records
    *who* approved it. `[CODE]`
17. **`AccommodationsRooms` (`AccommodationRoomID` PK, FK to `Accommodations.AccommodationID`, plus `personID`
    and `isActive`) is a real, FK-backed table with 0 rows live and 0 references anywhere in the decompiled
    C#.** Its column shape (accommodation type + an `isActive` flag, `availableInAllRooms` already existing as
    a boolean on the catalogue) suggests it was meant to hold room-level exceptions for accommodations not
    "available in all rooms," but it was apparently never wired up to any code path. `[CODE]`
18. **A completely separate, unrelated schema (`cal_acoms`) coexists in the same live database**, with tables
    `accommodations`, `advisors`, `course_netlinks`, `letter_accommodations`, `letters`, `student_advisors` —
    thematically overlapping M04 (accommodations/letters/advisors) but using a snake_case naming convention
    found nowhere else in ClockWork, and confirmed to have **zero references anywhere in the decompiled C#**
    and **zero rows in every one of its tables**. This is almost certainly either an abandoned
    integration/migration scaffold or a wholly separate product sharing the physical database server — it is
    explicitly **not** part of the ClockWork application as decompiled, and nothing here should be read as a
    claim about what it does. Flagged for staff confirmation only. `[CODE]`/`[NEEDS-HUMAN]`

## Data model

**`AccommodationData`** (the per-student-per-course accommodation value + its fixed metadata)
| Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|
| Data | `DynamicData` | The actual captured value (checkbox/date/text/etc.) for one dynamic control | Yes | Generic Dynamic Forms value object; `Field.ControlId` identifies which accommodation |
| Detail | `ExtendedAccommodationInfo` | Fixed metadata about this accommodation value | No | Populated only when loaded via the accommodations-specific query path |

**`ExtendedAccommodationInfo`**
| Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|
| ShowOnLetter | bool | Whether this accommodation prints on the generated letter | — | |
| Approved | bool | Whether *this specific value* has been approved | — | Distinct from the per-request `Status` — see Pain points |
| Offline | bool | Marks this as an "offline"/non-course accommodation | — | |
| ExpiryDate | DateTime? | Per-value expiry (rare; usually the student-level expiry control is used instead) | No | |
| Note / Rationale / RecommendedButDeclinedDetail | string | Staff free text, encrypted at rest | No | |
| RecommendedButDeclined | bool | Staff recommended it, student declined | — | |
| SessionDateEntered | DateTime? | When the value was entered during a session | No | |
| LongDescription / ShortCode | string | Display text for the accommodation type/control | — | Comes from the `accommodations` catalogue row |
| Group | `eAccommodationGroup` | Bit-flag category | — | |
| AccommodationType | `eAccommodationType` | Bit-flag type | — | |

**`StudentCourseAccommodationRequest`**
| Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|
| StudentCourseAccommodationRequestId | int | PK | Yes | |
| LuCourseId | int | Course this request is for | Yes | |
| Student | PersonBase | Who the request is for | Yes | |
| CourseBase | LookupCourseBaseWithPrimaryInstructor | Course + instructor snapshot | No | Populated on some read paths only |
| Status | `eStudentCourseAccommodationRequestStatus` | Current state | Yes | See state diagram |
| DateRequested | DateTime? | When the student submitted | No | |
| AccommodationChangesRequested / AdditionalAccommodationsRequested | bool | Flags mirroring the student's self-reg choice | — | |
| WhoEntered / DateEntered | PersonBase / DateTime | Audit of creation | — | |
| Note1 / Note2 | string | Encrypted free text (student note / staff note) | No | |
| AccommodationModificationRequests | list of `StudentCourseAccommodationModificationRequestItem` | The specific per-control changes requested | — | |
| AssignedAdvisor | PersonBase | Snapshot of the student's case advisor at read time | No | From `common.assignedcounsellorpid` (M03) |
| DateApproved | DateTime? | Derived — see Business rule 6 | — | |

**`StudentCourseAccommodationModificationRequestItem`**
| Field | Type | Meaning |
|---|---|---|
| StudentCourseAccommodationModificationRequestItemId | int | PK |
| RequestedAccommodationData | `DynamicData` (`Field.ControlId` only populated) | Which accommodation control this item is about |
| ModificationType | `eStudentCourseAccommodationModificationType` | Remove / Change |
| Note1 / Note2 | string | Encrypted free text |
| Status | `eStudentCourseAccommodationRequestStatus` | Per-item status (usually mirrors the parent) |

**`StudentCourseAccommodationRequestHistoryItem`** — one row per audit entry (Added/Updated/Deleted), carrying
a full snapshot of the request's fields at that point plus who/when.

**`SelfRegCourseInfo`** (LuCourseId, CourseDescription, EncodedLucidForUrl) — one per course the student is
self-registering for in a single submission. **`SelfRegCheckedAccommodation`** (ControlId, IsChecked, Text) —
one per accommodation checkbox state the student submitted. **`SelfRegEmailLogicRule`** (LogicType, Title,
DataMatchingRules, EmailTemplateId, LetterTemplateId, IsDisabled, CancelProfEmail, AuthorizedGroupId,
NotificationEmails) — one per configured custom routing rule, stored as XML in `SELFREGC_LogicEmailsRules`.

**Confirmed against the live database** (Phase 4 step 3 — see `FeatureMap/data-model/db-export/`). Real
column names/PKs below; relationships are drawn as a declared FK (`--`) only where `02-foreign-keys.csv`
actually has one — which, outside the one `REQUEST_MODIFICATION_ITEM -> STUDENT_COURSE_ACCOMMODATION_REQUEST`
link, is **nowhere** in this module. Every other relationship shown (`..`) is naming-convention only. `[CODE]`

```mermaid
erDiagram
    ACCOMMODATION_CATALOG {
        int AccommodationID "PK, identity"
        int ControlID "FK -> DynamicControls; -1 default"
        string longDescription "varchar(2000)"
        string shortCode "varchar(25)"
        int showOnLetter "int, NOT bool - bit-flags (bit 2 = eligible for test-booking display, see Business rules)"
        int showOnEmail "int - newly confirmed column, not previously documented"
        bool extraTime
        bool isAlone
        bool needsComputer
        bool needsReaderScribe
        bool availableInAllRooms "default 1"
        int groupID "newly confirmed column - not traced to eAccommodationGroup in the one mapping helper checked, but is SELECTed by at least one live query"
        bool isGroup
        bool tapedExams
        bool other
        bool enlarged
        int showOnReport "int, NOT bool"
    }
    DYNAMIC_CONTROL {
        int ControlID "PK"
        int ScreenNum "4 = Accommodations"
    }
    ACCOMMODATION_VALUE {
        int DataID "PK identity; one of MainInfoAccommodationPS/OtherInfoAccommodationPS/DateTimeInfoAccommodationPS/imageinfoaccommodationps"
        int PersonID "convention only - NO declared FK to People (unlike most *PS tables)"
        int ControlID "FK -> DynamicControls (declared on Main/Other/DateTime; NOT on image flavour)"
        int CourseID "0 = template; default -1 on insert, not 0 (see Business rules)"
        int Flavour "newly confirmed column, default -1 - purpose not traced; NOT selected by the accommodationdata decode view"
        bool offline
        bool approved
        datetime expirydate
        string altlongdescription "varbinary(8000), encrypted - newly confirmed column"
        string note "varbinary(8000), encrypted"
        int showonletter "per-VALUE override of the catalogue's showOnLetter, default 1"
        datetime sessiondateentered
        bool recommendedbutdeclined
        string rationale "varbinary(8000), encrypted"
        string recommendedbutdeclineddetail "varbinary(8000), encrypted"
        datetime datemodified
        int whomodified "nullable"
    }
    ACCOMMODATION_CHANGE_LOG {
        int AccommodationsApprovalId "PK identity"
        int personid "convention only, no FK"
        int controlid "convention only, no FK"
        int lucourseid "default 0"
        int status "eDynamicDataChangeAction, default 1"
        bool requiresapproval "default 0 - the only one of the 4 approval-tracking columns actually written by any code found"
        bool approvedstatus "default 0 - confirmed ZERO C# references anywhere in the decompile"
        int approvedby "nullable - confirmed ZERO C# references anywhere in the decompile"
        datetime approveddate "nullable - confirmed ZERO C# references anywhere in the decompile"
        bool isactive "default 1"
    }
    ACCOMMODATIONSTEST {
        int ExamId "no PK declared; app-level NOT EXISTS check prevents duplicates"
        int personid
        int controlid
        int AppointmentId
        int whoselected "nullable"
        datetime datemodified
        string valbytes "varbinary(8000), encrypted"
        int valint "nullable"
        datetime valdate "nullable"
    }
    STUDENT_COURSE_ACCOMMODATION_REQUEST {
        int StudentCourseAccommodationRequestId "PK identity"
        int personid "convention only, no FK; default 0"
        int lucourseid "convention only, no FK; default 0"
        int status "eStudentCourseAccommodationRequestStatus, default 0"
        datetime daterequested
        int WhoApprovedPersonId "nullable - confirmed ZERO C# references anywhere in the decompile"
        datetime DateApproved "nullable"
        int WhoEnteredPersonId "default 0"
        datetime DateEntered
        string Note1 "varbinary(max), encrypted"
        string Note2 "varbinary(max), encrypted"
        bool isactive "default 1"
    }
    REQUEST_MODIFICATION_ITEM {
        int StudentCourseAccommodationModificationRequestItemId "PK identity"
        int StudentCourseAccommodationRequestId "FK -> STUDENT_COURSE_ACCOMMODATION_REQUEST (the ONE declared FK in this whole module)"
        int controlid "nullable, convention only"
        int modificationtype "Remove or Change, default 0"
        int Status "default 0"
    }
    REQUEST_HISTORY_ARCHIVE {
        string note "lives in a SEPARATE ClockWorkTracking database/connection - not present in this export"
    }
    STUDENT {
        int PersonID "PK"
    }
    COURSE {
        int LUCourseID "PK"
    }

    DYNAMIC_CONTROL ||--|| ACCOMMODATION_CATALOG : "FK_Accommodations_DynamicControls"
    STUDENT ||..o{ ACCOMMODATION_VALUE : "personid, convention only"
    DYNAMIC_CONTROL ||..o{ ACCOMMODATION_VALUE : "controlid - FK declared except on the image flavour"
    COURSE ||..o{ ACCOMMODATION_VALUE : "courseid (0=template), convention only"
    ACCOMMODATION_VALUE ||..o{ ACCOMMODATION_CHANGE_LOG : "archived into, convention only (no FK)"
    ACCOMMODATION_VALUE ||..o{ ACCOMMODATIONSTEST : "seeded from, at first selection, via dbo.AccommodationsCourseOrTemplate() - see Business rules"
    COURSE ||..o{ ACCOMMODATIONSTEST : "via appointmentcourses.lucourseid (M08/M11 boundary)"
    STUDENT ||..o{ STUDENT_COURSE_ACCOMMODATION_REQUEST : "personid, convention only"
    COURSE ||..o{ STUDENT_COURSE_ACCOMMODATION_REQUEST : "lucourseid, convention only"
    STUDENT_COURSE_ACCOMMODATION_REQUEST ||--o{ REQUEST_MODIFICATION_ITEM : "FK_StudentCourseAccommodationModificationRequestItem... - declared FK"
    STUDENT_COURSE_ACCOMMODATION_REQUEST ||..o{ REQUEST_HISTORY_ARCHIVE : "audited in a separate database - see Business rule 5"
```

Note: `AccommodationsRooms` (`AccommodationRoomID` PK, FK to `Accommodations.AccommodationID`, plus a
`personID` column and `isActive` flag) is omitted from the diagram above — it is a real, FK-backed table in
the live schema with **zero rows and zero references anywhere in the decompiled C#**, i.e., built but never
adopted; see Business rules and Open questions.

### Entity <-> table mapping

Entities/DTOs from `01-domain-inventory.md` (domains `Accommodations`, `StudentAccommodationRequests`)
against their real live table(s)/view(s), confirmed against the DB export: `[CODE]`

| Entity / DTO | Domain | Live table(s) / view(s) | Notes |
|---|---|---|---|
| `AccommodationData` | Accommodations | `MainInfoAccommodationPS`/`OtherInfoAccommodationPS`/`DateTimeInfoAccommodationPS`/`imageinfoaccommodationps`, decoded by view `accommodationdata` | `imageinfoaccommodationps` has **0 rows live** — no accommodation at UVic is currently image/file-typed. |
| *(active-only accommodation read)* | Accommodations | view `accommodationdataactive` | **New, not previously documented.** Filters `accommodationdata` to non-expired, non-offline, non-declined, screen-4-only rows; confirmed consumed by the Reports engine (M18, `ReportFunctions/ReportFunction.cs`) and `ClockWorkAPI`/`ClockWorkWebAPI`'s `AccommodationList`/`Accommodation` classes. |
| `ExtendedAccommodationInfo` | Accommodations | `Accommodations` (catalogue) joined to the value tables above | Catalogue is keyed by its own `AccommodationID` identity, with `ControlID` as a separate FK column to `DynamicControls` — not literally keyed by `ControlID` as previously described. |
| *(per-exam-appointment accommodation selection)* | Accommodations / boundary with M08 | table `AccommodationsTest`, decoded by view `accommodationstestdata` | **New, not previously documented anywhere in Phases 1-3.** See Business rules and Features. |
| *(accommodation-type-to-room restriction)* | Accommodations | table `AccommodationsRooms` | **New, not previously documented.** FK-backed to `Accommodations`, but **0 rows and 0 C# references** — built, never adopted. |
| `DynamicDataChange` (per-value change log) | Accommodations | `AccommodationsApproval` | 31,817 rows live (real usage) — but its `approvedby`/`approvedstatus`/`approveddate` columns have **zero C# references**; only `requiresapproval` is ever written. See Business rules. |
| *(per-value audit trail, distinct from `AccommodationsApproval`)* | Accommodations | `archive_MainInfoAccommodationPS` (361,566 rows) / `archive_OtherInfoAccommodationPS` (6,850) / `archive_DateTimeInfoAccommodationPS` (30,451) | **New, not previously documented.** No `archive_ImageInfoAccommodationPS` exists (consistent with 0 rows in the live table). |
| *(accommodation letter issuance)* | Accommodations | `accommodationloaissued` | 1,985 rows live. Carries an `loa` (`image`) column for the letter document itself, not just a log line — not previously documented. |
| *(template-vs-per-course resolution — THREE parallel implementations)* | Accommodations | scalar function `dbo.AccommodationsCourseOrTemplate`; views `accommodationtemplateorcourse` and `studentcourseaccommodations` | The two views are **new, not previously documented**; corrected 2026-12-09 — only `accommodationtemplateorcourse` lacks a confirmed C# caller, `studentcourseaccommodations` is called via `ClockWorkController.Accommodation.LoadAccommodations` — see Pain points for why having three implementations of the same logic matters regardless. |
| *(cache-invalidation signal)* | Accommodations | view `caching_AccommodationsModified` (+ dead table `caching_AccommodationsModified_deprecated`, 0 rows) | **New, not previously documented.** Confirmed consumer: `MergeDuplicateCoursesManager` (M19/M22 boundary). Contains a copy-paste bug — see Business rules. |
| `StudentCourseAccommodationRequest` | StudentAccommodationRequests | `StudentCourseAccommodationRequest` | 57,904 rows live — heavily used. `WhoApprovedPersonId` column has **zero C# references**. |
| `StudentCourseAccommodationModificationRequestItem` | StudentAccommodationRequests | `StudentCourseAccommodationModificationRequestItem` | **0 rows live**, despite the parent table's 57,904 rows — see Open questions. |
| `StudentCourseAccommodationRequestHistoryItem` | StudentAccommodationRequests | `archive_StudentCourseAccommodationRequest` (separate `ClockWorkTracking` connection — not in this DB export) | Unconfirmed by this pass; same caveat as the original module write-up. |
| *(reporting utility — not accommodation-specific itself)* | StudentAccommodationRequests / boundary with M11 | table-valued functions `StudentsWithApprovedAccommodationRequests`, `StudentsWithRegisteredCourses` | **New, not previously documented.** Neither has a confirmed C# caller — likely Reports-engine (M18) building blocks. `StudentsWithRegisteredCourses` has no accommodation logic at all and arguably belongs equally to M11. |
| `SelfRegCourseInfo`/`SelfRegCheckedAccommodation`/`SelfRegEmailLogicRule` | StudentAccommodationRequests (SelfReg) | *(no tables — request-scoped DTOs / one XML setting)* | Unchanged from the code-only pass. |

## Statuses and state machines

**`eAccommodationGroup`** (`[Flags]`): `None=0`, `Classroom=1`, `TestExam=2`, `Other=4`, `Report=8`.

**`eAccommodationType`** (`[Flags]`): `Unknown=0`, `ExtraTime=1`, `AloneRoom=2`, `NeedsComputer=4`,
`NeedsReaderScribe=8`, `AvailableInAllRooms=16`, `GroupRoom=32`, `TapedExams=64`, `Other=128`,
`EnlargedText=256`.

**`eStudentCourseAccommodationRequestStatus`** (`[Flags]`, but see Business rule 10): `Unknown=0`,
`PendingWaitingForStaff=1`, `PendingWaitingForStudent=2`, `Denied=4`, `Approved=8`,
`InstructorInfoMissing=16`.

**`eStudentCourseAccommodationModificationType`**: `none`, `Remove`, `Change`.

**`eStudentCourseAccommodationRequestHistoryItemHowModified`**: `Unknown=63` ('?'), `Deleted=100` ('d'),
`Updated=117` ('u'), `Added=110` ('n') — stored as a single ASCII character in the archive DB.

**`eTryToSendInstructorEmailStatus`**: `Unknown`, `Success`, `FailedMissingProfEmail`,
`FailedStatusNotApproved`, `FailedProfNotAllowedToSeeStudentAccommodationLetter`, `FailedUnspecified`.

**`eSelfRegCoursesAccommodationsStatus`**: `Unknown=-1`, `MyAccommodationsAreCorrectTheWayTheyAre=0`,
`INeedAdditionalAccommodations=1`, `INeedToChangeOrRemoveAnAccommodation=2` — the three choices a student
picks once per self-reg submission (applies to every selected course in that submission).

**`eSelfRegEmailLogicType`**: `Unknown`, `PerStudentData`, `AccommodationData` — what kind of field a custom
`SelfRegDataFieldMatchingRule` matches against.

```mermaid
stateDiagram-v2
    [*] --> NoRequest : course registered, never self-reg'd
    NoRequest --> PendingWaitingForStaff : student requests change/addition,\nor SELFREGC_NeverApprove is on
    NoRequest --> Approved : auto-approve path succeeds\n(instructor email sent or cancelled by rule)
    NoRequest --> InstructorInfoMissing : auto-approve path,\ninstructor has no email on file

    PendingWaitingForStaff --> Approved : staff UpdateRequestStatus\n(no confirmed UI caller)
    PendingWaitingForStaff --> Denied : staff UpdateRequestStatus\n(no confirmed UI caller)
    PendingWaitingForStaff --> PendingWaitingForStudent : staff updates accommodations,\nasks student to re-submit (inferred)

    PendingWaitingForStudent --> PendingWaitingForStaff : student re-submits self-reg,\nchose a change/addition
    PendingWaitingForStudent --> Approved : student re-submits self-reg,\nchose "correct as-is", auto-approved
    PendingWaitingForStudent --> InstructorInfoMissing : student re-submits,\ninstructor still has no email

    InstructorInfoMissing --> Approved : SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests\n(dead code - no caller found)

    Approved --> [*] : terminal (letter sent/confirmed)
    Denied --> [*] : terminal unless staff re-opens (no traced path)

    NoRequest --> Deleted : DeleteRequest (soft, isactive=0)
    PendingWaitingForStaff --> Deleted : DeleteRequest
    PendingWaitingForStudent --> Deleted : DeleteRequest
    Denied --> Deleted : DeleteRequest
    Approved --> Deleted : DeleteRequest
    InstructorInfoMissing --> Deleted : DeleteRequest
    Deleted --> [*]
```

## Workflows

**1. Student self-registration submission** (`ISelfReg.ProcessSelfRegRequest`)
```mermaid
flowchart TD
    A[Student opens self-reg course list] --> B{Course still eligible?\ncourse end date + extension days\n>= today, and not past\naccommodations-expiry gate}
    B -- no --> Z[Course excluded from list]
    B -- yes --> C[Student picks one of three choices\n+ checks/unchecks accommodations\n+ optional note]
    C --> D{Choice ==\n"correct as-is"?}
    D -- no --> E[Status = PendingWaitingForStaff]
    D -- yes --> F{SELFREGC_NeverApprove\non?}
    F -- yes --> E
    F -- no --> G{Matching email-logic rule\nwith CancelProfEmail?}
    G -- yes --> H[Status = Approved, no instructor email]
    G -- no --> I{Course instructor\nhas an email?}
    I -- no --> J[Status = InstructorInfoMissing]
    I -- yes --> K[Status = Approved, send instructor email]
    E --> L[AddRequest upsert + CopyAccommodationsToCourse]
    H --> L
    J --> L
    K --> L
    L --> M[Staff notification email - always]
    L --> N{Any course not approved\nor has a note?}
    N -- yes --> O[Assigned-advisor email]
    L --> P{Any checked accommodation\nis 'special'?}
    P -- yes --> Q[Special-accommodation advisor email]
    L --> R[Student confirmation email\n+ optional POC log entry]
    L --> S[Custom logic-rule emails,\nper matching SelfRegEmailLogicRule]
```

**2. Approval/notification trigger point** — the actual outbound SMTP send (M17's `TPMailMan`/
`Common.DAO.MailBeeEmail`) is out of scope here; this module's responsibility ends at
`SelfRegManager.SendEmail(...)` being called with a template setting key and merge args. `[CODE]`

**3. External custom-logic-rule letter access** — a student whose course matched a `SelfRegEmailLogicRule`
gets a hashed, time-limited (120-day) link mailed to the rule's `NotificationEmails`; opening it
(`LoaLogicController.StudentLetters`) re-validates the hash, re-derives which courses are still allowed via
`GetCoursesAllowedBySelfRegCustomLogicRulesToViewLoaFor`, and lets the recipient download the letter(s)
(`DownloadLetter`/`DownloadLetters`) without a normal account login. `[CODE]`

## Notifications and documents

| Trigger | Recipient | Setting (template) | Notes |
|---|---|---|---|
| Self-reg: request auto-approved | Instructor | `SELFREGC_Email_InstructorNotification` | Contains a secure link to `user/instructor/iletter.aspx`; suppressed if instructor has no email or is blocked by `INSTRUCTOR_DontShowStudentAccommodationCid` |
| Self-reg: every submission | Staff (general) | `SELFREGC_Email_StaffNotification` | Always sent |
| Self-reg: not auto-approved, or student left a note | Assigned advisor (fallback: general) | via `SendAssignedAdvisorEmail`, gated by `SELFREGC_SendEmailToAssignedAdvisor` | |
| Self-reg: at least one "special" accommodation checked | Assigned advisor (fallback: Cc/Bcc) | `SELFREGC_Email_SpecialAccommodationStaffNotification` | List of special control ids from `SELFREGC_SpecialAccommodationControlIds` |
| Self-reg: every submission | Student | `SELFREGC_Email_StudentConfirmation` | Optional POC log entry (`SELFREGC_CreatePocsForSubmittedRequests`) |
| Self-reg: per matching custom rule | Arbitrary addresses | `SelfRegEmailLogicRule.EmailTemplateId` | Includes a hashed student-letter portal link |
| Instructor-missing retry (`SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests`) | Instructor | `SELFREGC_Email_InstructorNotification` | **Unreachable** — no caller found |
| Accommodation letter itself (document) | Student / Instructor | `SELFREGC_OverrideAccommodationLetterTemplateId` (optional override) | Generation mechanics belong to M17 (mail-merge); this module only decides *when* to mark it issued (CW-M04-008) and whether the student may download it (`SELFREGC_AllowStudentsToDownloadTheirLetter`) |

## Permissions and settings

No dedicated "approve accommodation request" permission constant was found gating `UpdateRequestStatus` in
this decompile (consistent with Open questions: no UI caller was found either). Access to the self-reg pages
themselves is gated by the general student-login/session mechanism (M01), not a feature-specific permission.

Settings (all under `Group.SELFREGC` unless noted; full defaults/help text captured in `Setting.cs`):

| Setting | Purpose |
|---|---|
| `SELFREGC_ConfidentialityAgreement` / `_ShowConfidentialityAgreementAsHtml` / `_ConfidentialityFormNum` (obsolete) | Confidentiality-agreement text shown before self-reg |
| `SELFREGC_HelpText` / `_InfoText` / `_Wording_*` (11 settings) | All student-facing copy, fully overridable per institution |
| `SELFREGC_NeverApprove` | Global kill-switch forcing every self-reg submission to staff review |
| `SELFREGC_SendEmailToAssignedAdvisor` | Toggles the conditional advisor email |
| `SELFREGC_ControlIdToAuthorizeStudentForAccommodationsRequestSystem` + `_MessageOnFail` | Per-student dynamic-control gate blocking the whole feature |
| `SELFREGC_SpecialAccommodationControlIds` + `_Email_SpecialAccommodationStaffNotification` | "Priority" accommodation flagging + its advisor email |
| `SELFREGC_CourseEndDateAuthorizationExtensionInDays` | Course-eligibility window extension (cross-referenced in M11) |
| `SELFREGC_HiddenControlIds_AutoApproveHiddenAccommodations` / `_VisibleButUncheckableControlIds_AutoApproveHiddenAccommodations` | Control which accommodations the student can see/uncheck |
| `SELFREGC_LogicEmailsRules` | XML-serialized `SelfRegEmailLogicRule[]` — custom routing engine |
| `SELFREGC_OverrideAccommodationLetterTemplateId` | Per-institution PDF letter template override |
| `SELFREGC_AllowStudentsToDownloadTheirLetter` | Student self-download of their own letter |
| `SELFREGC_AllAccommodationsShouldBeUncheckedByDefault` / `_DisableCheckAllCheckNoneButtonsForAccommodations` | Checklist UI behaviour |
| `SELFREGC_DontAllowStudentsToCompleteSelfRegForCoursesStartingAfterAccommodationsExpiryDate` | Expiry-date eligibility gate |
| `SELFREGC_AllowStudentsToSubmitANoteWhenCompletingTheirSelfRegRequests` | Shows/hides the free-text note box |
| `SELFREGC_CreatePocsForSubmittedRequests` | Logs a Point-of-Contact per submission (M05) |
| `SELFREGC_ReactivateStudentsOnSubmit` | `[Obsolete("Reactivation is deprecated")]` |
| `TESTBOOKING_AccommodationsExpiryDateCid` (cross-module, M08) | Which dynamic control holds the expiry date |
| `INSTRUCTOR_DontShowStudentAccommodationCid` (cross-module, M12) | Which dynamic control blocks instructor visibility |

## Integrations and jobs

No scheduled job in this module was found to call any of its managers (see CW-M04-023 — the one method that
looks job-shaped, `SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests`, has no caller at
all). `[CODE]` Outbound email transport (M17/`TPMailMan`) and letter document generation (M17/mail-merge) are
the only confirmed integration points; both are invoked synchronously (fire-and-forget for email send, inline
for letter generation in `LoaLogicController`).

## DB objects referenced

Confirmed live against `FeatureMap/data-model/db-export/` (Phase 4 step 3); corrections to earlier
(code-only) assumptions and genuinely new objects are called out explicitly. `[CODE]`

| Object | Type (confirmed live) | Read/Write | Notes |
|---|---|---|---|
| `accommodations` | **Table** (222 rows — confirmed real usage) | Read | Accommodation-type catalogue; keyed by its own `AccommodationID`, with `ControlID` as a separate FK to `DynamicControls` (corrected: not literally keyed by `ControlID`) |
| `accommodationdata` | **VIEW** (confirmed, not ambiguously "table/view") | Read | Rolled-up decode of the four per-flavour value tables; also special-cases `controlcode=100` ("staff-picker" type accommodation controls) to show a staff name instead of a raw value — not previously documented |
| `accommodationdataactive` | **VIEW — new, not previously documented.** | Read | Filters `accommodationdata` to non-expired/non-offline/non-declined/screen-4-only rows; confirmed consumer: Reports engine (M18) `ReportFunction.cs` (both copies), `ClockWorkAPI`/`ClockWorkWebAPI` `AccommodationList`/`Accommodation`, `DynamicDataForReportsDAO` |
| `maininfoaccommodationps` / `otherinfoaccommodationps` / `datetimeinfoaccommodationps` / `imageinfoaccommodationps` | Tables (294,419 / 4,304 / 6,215 / **0** rows respectively; Main/Other actively modified within the last two weeks of this export, DateTime last touched 2024-05-16) | Read/Write | Each carries a previously-undocumented `Flavour` column (default -1, purpose not traced, not surfaced by the `accommodationdata` view) in addition to the documented fields |
| `accommodationsapproval` | Table (**31,817 rows** — real usage) | Read/Write | Change-log/approval archive for individual accommodation values. Carries `approvedstatus`/`approvedby`/`approveddate` columns with **zero C# references found** — only `requiresapproval` is ever written (see Business rule 16) |
| `archive_maininfoaccommodationps` / `archive_otherinfoaccommodationps` / `archive_datetimeinfoaccommodationps` | **Tables — new, not previously documented.** (361,566 / 6,850 / 30,451 rows) | Write (presumably trigger- or DAO-driven; writer not traced in this pass) | The real per-*value*-edit audit trail, distinct from `accommodationsapproval`. No `archive_imageinfoaccommodationps` exists (consistent with 0 live rows in the base table) |
| `accommodationloaissued` | Table (**1,985 rows**) | Read/Write | Letter-issuance log. Carries an `loa` (`image`) column for the letter document itself — not previously documented; not confirmed whether it's actually populated by current code or legacy-only |
| `accommodationstestdata` | **VIEW — new, not previously documented.** | Read | Decodes `AccommodationsTest` (below) the same way `accommodationdata` decodes the four `*infoaccommodationps` tables |
| `AccommodationsTest` | **Table — new, not previously documented.** (**225,755 rows**, modified as recently as 2025-12-28 — heavily used) | Read/Write | Per-exam-appointment accommodation selection snapshot; no declared PK or FK. See Business rule 13/Feature CW-M04-031 |
| `AccommodationsRooms` | **Table — new, not previously documented.** (0 rows) | none found | FK-backed to `Accommodations`, but zero C# references anywhere — built, never adopted |
| `accommodationtemplateorcourse` | **VIEW — new, not previously documented.** | Read (no confirmed caller) | A second, view-based implementation of "template or course" — see Business rule 12/Pain points |
| `studentcourseaccommodations` | **VIEW — new, not previously documented.** | Read (confirmed caller: `ClockWorkController.Accommodation.LoadAccommodations`) | A third implementation of "template or course" — see Business rule 12/Pain points |
| `caching_AccommodationsModified` (+ dead table `caching_AccommodationsModified_deprecated`, 0 rows) | **VIEW — new, not previously documented.** | Read | Cache-invalidation signal; confirmed consumer `MergeDuplicateCoursesManager` (M19/M22 boundary); contains a copy-paste bug (unions the Main archive table three times, never includes Other/DateTime) — see Business rules |
| `StudentsWithApprovedAccommodationRequests` | **Table-valued function — new, not previously documented.** | Read (no confirmed caller) | Students with an `Approved` request whose course overlaps a date range — likely a Reports-engine (M18) building block |
| `StudentsWithRegisteredCourses` | **Table-valued function — new, not previously documented.** | Read (no confirmed caller) | Active students with a non-cancelled course registration in a date range — no accommodation logic at all; equally belongs to M11 |
| `dynamicscreencontrols` / `dynamiccontrols` / `screens` | Tables | Read | Generic Dynamic Forms control/screen definitions; screen #4 = Accommodations |
| `StudentCourseAccommodationRequest` | Table (**57,904 rows** — heavily used) | Read/Write | Per-course request header. `WhoApprovedPersonId` column has **zero C# references found** (see Business rule 16) |
| `StudentCourseAccommodationModificationRequestItem` | Table (**0 rows live**) | Read/Write | Per-control change items on a request — the only FK-backed table in this entire module (to `StudentCourseAccommodationRequest`); see Open questions for why it's empty despite 57,904 parent rows |
| `archive_StudentCourseAccommodationRequest` | Table (separate `ClockWorkTracking` connection — not present in this DB export) | Write | Request-level audit trail |
| `courses` | Table | Read/Write | `dateletterissued`, `dateletterreturned` columns read/updated by this module |
| `lucourses`, `lucoursedata`, `vinstructorprimarylist` | Tables/view | Read | Course/instructor lookups joined into request/accommodation reads |
| `common` | **VIEW** (corrected — confirmed by M03's parallel check of the same object) | Read | Advisor columns (`assignedcounsellorpid`/`-first`/`-last`) are resolved from a `maininfops` dynamic control chosen by a setting (`settingcode=99671`), not stored directly — same mechanism as M03's staff drop-list field (cross-reference M03 Business rule 17) |
| `sp_SelfReg_AccommodationRequestHistory` | Stored procedure | Read | The one real stored procedure confirmed via the WCF/service layer in this module |
| `dbo.AccommodationsCourseOrTemplate` | SQL scalar function | Read | Resolves template-vs-per-course scoping — confirmed exact logic, see Business rule 12 |
| `ActiveStudentPids` | Stored procedure (called from `AccommodationsDAO`) | Read | Feeds the batch "active students" report query |
| *(out of scope)* `cal_acoms` schema (`accommodations`, `advisors`, `course_netlinks`, `letter_accommodations`, `letters`, `student_advisors`) | Separate schema, 6 tables, **0 rows in all of them** | none — zero C# references | Thematically overlaps M04 but is not part of the decompiled ClockWork application; flagged for staff awareness only, see Business rule 18 |

## UI entry points

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/user/SelfRegC/courses.aspx` (`user_SelfRegC_courses`) | Student | Lists registered courses with current accommodations + request status (via `CtrlAccommodationRequestCoursesList`) |
| `ClockWorkWeb/user/SelfRegC/request.aspx` (`user_SelfRegC_request`) | Student | Hosts `CtrlAccommodationRequestGroup` — the self-reg checklist/submission form |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestGroup` | Student | Core self-reg widget: three-choice radio, accommodation checklist, confidentiality agreement, optional note, Submit/Cancel |
| `Common.UI.Web.AccommodationsRequest.Controls.CtrlAccommodationRequestCoursesList` | Student | Telerik grid of courses + status + "Request" action |
| `ClockWorkWeb/Areas/Loa/Controllers/LoaLogicController` (`StudentLetters`, `DownloadLetter(s)`) | Instructor/external recipient | Hashed-link letter viewer/downloader for custom logic-rule recipients |
| `ClockWorkWeb/Areas/ExternalAccess/Controllers/ExtAccommodationSingleLetterController` | External party | Single `Index()` action, empty view-model — purpose beyond rendering an undecompiled view not confirmed |
| Staff approval/worklist screen for `PendingWaitingForStaff` requests | Staff | **Not found** in this decompile (web, WinForms, or DynamicScreens) — see Open questions |

Layout for all of the above = `[NEEDS-HUMAN]` (ASPX/MVC markup and Telerik grid configuration are not in the
decompiled DLLs).

## Open questions [NEEDS-HUMAN]

1. **No UI caller was found for `IStudentAccommodationReq.UpdateRequestStatus` or
   `LoadCourseRegistrationsWithRequestByStatus`** (the staff approve/deny/worklist operations) anywhere in
   `ClockWorkWeb`, `ClockWorkAPI`, or `DynamicScreens`. **Refined by DB evidence**: `StudentCourseAccommodationRequest`
   has **57,904 live rows** — the request mechanism itself is clearly heavily used (almost certainly mostly
   through the auto-approval self-reg path, CW-M04-020/021, which never calls `UpdateRequestStatus` at all).
   But `WhoApprovedPersonId` on that table, and `approvedby`/`approvedstatus`/`approveddate` on the separate
   per-value `AccommodationsApproval` table, all have **zero references anywhere in the decompiled C#**
   (Business rule 16) — so even in whatever fraction of those 57,904 requests *did* go through a manual
   staff decision, the system never recorded who made it. This doesn't resolve where/whether
   `UpdateRequestStatus` has a UI caller, but it does establish that if one exists, it isn't using the
   schema's own "who approved" columns — still needs confirmation against the live app or with
   accessibility-office staff.
2. **`SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests` has no caller anywhere** —
   confirm whether a retry mechanism for "instructor email missing" requests exists at all in production, or
   whether such requests are stuck at `InstructorInfoMissing` until a staff member manually edits the request.
3. **`Areas/ExternalAccess/ExtAccommodationSingleLetterController`** has no logic beyond returning an empty
   view — confirm in the running app what this page is for and whether it's actually reachable/used.
4. Whether the `eStudentCourseAccommodationRequestStatus` combined value `PendingWaitingForStaff |
   PendingWaitingForStudent` (3) is ever actually written to the database, or whether it's purely a
   theoretical case the status-display code defensively (if confusingly) handles. Not resolvable from row
   counts alone (would need to inspect actual `status` values, which this export's read-only queries did not
   collect per-row).
5. Confirm with staff whether "ExtendedAccommodationInfo.Approved" (a per-value flag) and
   "StudentCourseAccommodationRequest.Status==Approved" (the per-request flag) are kept in sync by any process
   not found in this pass, or whether staff must set both independently. Still unresolved — no new evidence
   either way from the DB export.
6. The master module list in the plan also assigns the `Academic` domain and web Area `Loa`/`ExternalAccess`
   to M04; `Academic` (the single `Semester` entity) is a date-scoping lookup used by M11's course/term model
   and has no module-specific logic of its own — confirmed out-of-scope here, already covered as part of M11.
7. **New — why does `StudentCourseAccommodationModificationRequestItem` have 0 rows live despite its parent
   table having 57,904 rows?** This table is supposed to hold the specific per-control "Remove"/"Change"
   items a student requested when they picked anything other than "my accommodations are correct as-is"
   (`eSelfRegCoursesAccommodationsStatus`). Zero rows means either (a) essentially every one of those 57,904
   requests was the "correct as-is" / auto-approve path and modification items genuinely never fire in
   practice at UVic, (b) the modification-item-recording code path is broken/unreachable despite being fully
   implemented, or (c) modification details are tracked some other way (e.g., only in `Note1`/`Note2` free
   text) that bypasses this table entirely. Confirm with staff whether "request a change" self-reg submissions
   actually happen, and if so, check whether this table should have rows for them.
8. **New — what is the `Flavour` column on the four `*InfoAccommodationPS` tables actually for?** It's
   present on every row (default -1) but is not selected by the `accommodationdata` decode view, and no
   read/write of this specific column was traced in the time available for this pass — confirm whether it's
   live/meaningful or a vestigial column.
9. **New — what is `cal_acoms`?** A same-database, differently-named-convention schema (`accommodations`,
   `advisors`, `letters`, `letter_accommodations`, `course_netlinks`, `student_advisors`) with zero rows and
   zero code references. Confirm with DB/infrastructure staff whether this is a retired integration, an
   abandoned migration target, or an entirely separate product sharing the SQL Server instance — it is not
   part of the ClockWork application as decompiled and this spec makes no claim about its behavior.
10. **New — is `AccommodationsRooms` meant to restrict which rooms an accommodation (e.g., one not
    "available in all rooms") can be used in?** The table is FK-backed to `Accommodations` but has 0 rows and
    0 code references — confirm with staff whether room-level accommodation restrictions were ever configured
    through some other now-removed tool, or whether this was scaffolding for a feature that was never built.

## Pain points and improvement ideas

- **Two independent "approved" concepts with no confirmed reconciliation.** A single accommodation *value*
  can be `Approved` (on `ExtendedAccommodationInfo`) independently of whether the *request* that produced it
  is `Approved` (on `StudentCourseAccommodationRequest.Status`). No code path in this module keeps the two in
  sync automatically — self-reg's `CopyAccommodationsToCourse` does not set the per-value `Approved` flag at
  all when copying template values onto a course. Observation, not confirmed as a bug, but worth checking
  against real data.
- **Dead/unreachable retry path for missing-instructor-email requests** (CW-M04-023): a fully-implemented
  method with no caller suggests either a removed job/feature or a gap where students can end up permanently
  stuck once an instructor is initially missing an email, even after the course data is later fixed.
- **`[Flags]` enum with no real multi-value usage** (`eStudentCourseAccommodationRequestStatus`) — the one
  explicit combined-value case in the UI collapses to the "contact us" error bucket, suggesting the flags
  design was never actually exercised and could be simplified to a plain discrete enum in a rebuild.
- **Fire-and-forget audit writes** (Business rule 5): every request audit-log write is a detached
  `Task.Run` with failures only logged — a rebuild should decide deliberately whether audit completeness is a
  hard requirement (and if so, make the write transactional/awaited) rather than inheriting this "best effort"
  behaviour.
- **Self-reg silently destroys manually-entered per-course accommodation overrides** (Business rule 9): any
  staff edit made directly to a student's per-course accommodation values will be wiped out the next time that
  student self-registers for the same course, since `CopyAccommodationsToCourse` always deletes-then-recopies
  from the template. This could surprise staff who edit a specific course's accommodations outside the self-reg
  flow.
- **No application-level permission gate found for the approve/deny operation** — if a UI caller is eventually
  located (Open question 1), confirm what role/permission actually protects it; its absence from the traced
  code is itself worth flagging for the rebuild's permission model.
- **Three independent, slightly-different implementations of "template or per-course accommodations" exist in
  the live database**: scalar function `dbo.AccommodationsCourseOrTemplate` (screen-4-scoped, called pervasively
  by the application), and two views — `accommodationtemplateorcourse` (confirmed zero callers) and
  `studentcourseaccommodations` (**corrected 2026-12-09:** this one does have a confirmed caller,
  `ClockWorkController.Accommodation.LoadAccommodations`'s single-course path via `QueryStorage.
  QS_Select_StudentAccommodations`) — that compute approximately the same thing by different SQL. A maintainer
  fixing a scoping bug in one has no reason to know the other two exist, and two call paths disagreeing on edge
  cases is a real, live risk, not just a hypothetical one. Observation, `[CODE]`.
- **`caching_AccommodationsModified` has a copy-paste bug**: its definition unions
  `SELECT ... FROM archive_MainInfoAccommodationPS` three times and never references
  `archive_OtherInfoAccommodationPS`/`archive_DateTimeInfoAccommodationPS` at all (both of which are real,
  populated tables — 6,850 and 30,451 rows respectively) — so this cache-invalidation signal silently misses
  "last modified" information for Other- and DateTime-typed accommodation edits. It also still unions in
  `caching_AccommodationsModified_deprecated` (0 rows) by name, so the "deprecated" table hasn't actually been
  decoupled from the "current" view. Observation, `[CODE]` (direct comparison of the view definition against
  the live table list).
- **Two separate approval-identity tracking mechanisms exist and neither is used**:
  `StudentCourseAccommodationRequest.WhoApprovedPersonId` and `AccommodationsApproval.approvedby`/
  `.approvedstatus`/`.approveddate` all have zero C# references. A rebuild should decide deliberately whether
  to track approver identity (useful for audit/compliance in an accessibility office) rather than carrying
  forward unused columns. Observation, `[CODE]`.
- **`AccommodationsRooms` is a fully-formed, FK-backed, zero-usage table** — built (with an `isActive` flag
  and a FK to `Accommodations`) but never wired to any code path found in this decompile, and empty in
  production. A candidate for dropping in a rebuild unless staff recall a room-restriction feature that used
  it via some other (e.g. desktop-only) path not in scope here. Observation, `[CODE]`.
- **A same-database, unrelated-looking schema (`cal_acoms`) sits alongside ClockWork's own `dbo` schema** with
  zero rows and zero code references — worth a one-time housekeeping conversation (is it safe to drop?) even
  though it's out of scope for this spec. Observation, `[CODE]`.
