# Role journeys (Phase 5)

End-to-end journeys per role, synthesized from each module's "Actors and roles" and "Workflows" sections
(see `FeatureMap/modules/Mxx-*.md` for full step-by-step detail and evidence) and from
`FeatureMap/ui/screen-inventory.md` for the screens involved. Each journey names the modules it crosses and
flags where a step is confirmed live, confirmed dead/unreached, or `[NEEDS-HUMAN]`.

## Student

### Journey: request accommodations → register for a course → book a test/exam → receive a letter
1. **Register / intake** (M03) — a prospective student may self-register via the public intake form; staff
   conversion to a real account has **no confirmed UI caller** `[NEEDS-HUMAN]`. In practice, most students
   arrive already provisioned by the nightly SIS sync (M19).
2. **Course registration** (M11) — course/registration rows are normally created by the nightly data sync
   (M19), not typed in by the student; the student's own screens (M04/M08 course pickers) only *read* this
   data.
3. **Request accommodations** (M04) — student logs into `user/SelfRegC/courses.aspx`, sees registered
   courses, picks a per-course choice (full/none/custom) via `CtrlAccommodationRequestGroup`. The self-reg
   decision engine (CW-M04-020) auto-approves, sends back, or parks the request; an **instructor email with
   a secure letter link** fires on auto-approval (M17). Confirmed live and heavily used.
4. **Book a test/exam** (M08) — student uses the 8-step self-service wizard (`user/test/user_test_book`) to
   auto-find a bookable slot given their accommodations (Booker2); accommodated extra time/break are
   computed automatically. Confirmed live and heavily used.
5. **Receive a reminder** — **this step is confirmed broken/unreachable**: M09's appointment-reminder timer
   and `AppointmentsReminder` CRUD are fully built but have zero confirmed caller connecting a booked
   appointment to an actual reminder being sent, and the one plausible delivery channel (`IMessaging`) has
   no server-side implementation anywhere in the decompile. A student today gets **no automated reminder**
   through this path.
6. **View/print the accommodation letter** (M17, surfaced via M08/M12) — student views/downloads the
   auto-merged letter from the test-booking area or has it emailed via the hashed external-access link.
   Confirmed live.

### Journey: self-service appointment booking (counselling/advising)
1. Student browses configured booking "channels" (M05, XML-setting defined), picks a slot.
2. Booking runs through M05's pluggable rule chain (10 reflection-discovered rule managers: student → date
   → time → staff phases), the same engine Tutoring (M13) and Workshops (M07 "Path B") reuse.
3. On a full channel, the student can join a FIFO waitlist (CW-M05-051/052) — confirmed **unused at UVic**
   (0 live rows); the automatic promote-on-cancellation logic (CW-M05-053) has never fired in practice.

### Journey: workshops, tutoring, notetaking (secondary support services)
- **Workshops** (M07) — student browses `user/workshop2/workshops.aspx`, books a seat via a raw SQL insert
  with **no server-side capacity re-check** (a known race condition), gets a confirmation email. The staff
  "Path A" management stack behind it is built but has no confirmed `ClockWorkWeb` caller.
- **Tutoring** (M13/M06) — student searches for a tutor, views unbooked v1 availability, books through the
  same M05 rule engine as counselling appointments.
- **Notetaking** (M13) — student picks or is auto-assigned a notetaker per-course; four independent,
  overlapping raw-SQL/contract code paths exist for essentially the same data — a rebuild consolidation
  target. Live but lightly used (7-23 rows on most tables); **zero notes have ever actually been uploaded or
  downloaded** despite the full upload/download/sample-notes machinery (0 rows on both document tables).

### Journey: veteran benefits (M15)
Register (SIS-prefilled) → select term → select VA chapter → complete benefit-request form → consent to
agreement (locks the checklist) → a benefit counselor, then an administrator, set status fields on a staff
screen **not found anywhere in this decompile** `[NEEDS-HUMAN]` → student sees the decision via free-text
status matching. The architecturally cleaner "Model B" rewrite of this entire flow exists in the database
and code but has no caller anywhere — not a step a current student journey ever reaches.

### Journey: alternative-format materials and equipment loans (M14)
Student passes 4 stacked authorization gates (the 4th, "licensed," is a **hardcoded no-op** — a genuine
access-control gap) → searches the catalog (local, Google Books, or a staff-configured report-based
provider) → builds a cart → submits a request, optionally with proof-of-purchase → **the entire staff side
that would create/assign/track the resulting media job has no UI caller found anywhere** `[NEEDS-HUMAN]` →
if the mechanism were used, student would be notified and could download the finished file. Live DB
evidence shows this entire 36+-stored-procedure sub-system has **zero rows in every table** — the most
elaborately built, least-used feature in the whole codebase. Equipment loans (Inventory) are the inverse:
no UI of any kind was found for either staff or student, yet the DB shows **real, recently-modified data**
— it is almost certainly operated through a client outside this decompile (most likely the missing WinForms
desktop host).

## Instructor / Alternate contact

### Journey: view a student's accommodation letter and acknowledge it
1. Instructor logs in through the shared SSO engine, skinned for the instructor portal (M12/M01).
2. Views own courses for the term (`courses.aspx`), opens a course's student list (`istudent.aspx`).
3. Views a student's current accommodation letter (PDF via `iletter.aspx` or inline HTML via
   `ilettercontent.aspx`) — both call M17's auto-merge pipeline.
4. Checks the "I agree" acknowledgement control (CW-M17-016/M12-011); this stamps `DateLetterReturned` and
   emails the student. Confirmed live and heavily used.
5. An alternate contact can be delegated the same permission level per course
   (`ePermissionForCourse`) — but Phase 4 confirms **the permission bitmask check for instructors specifically
   was disabled in a 2026-10-08 schema change** (every instructor is currently treated as fully authorized
   regardless of configured level), while the structurally identical alt-contact check is still enforced.
   `[NEEDS-HUMAN]`: confirm whether this was deliberate.

### Journey: upload a test/exam file
1. Instructor creates/edits a class test's date/time/info (`ExamUpload.aspx`), optionally acknowledges
   receipt of exam-booking requests first (CW-M12-016).
2. Uploads the file via `CtrlInstructorExamUpload` (Telerik `RadAsyncUpload`); per-institution dynamic-form
   fields render alongside it (CW-M08-019/M12-017).
3. Submission flips the file visible, marks the test delivered, saves dynamic data, and sends a
   notification email (a second one if date/time changed) — this second check is computed **client-side
   from page-load hidden fields, not by comparing against the database at submit time** (M12 pain point).
4. For final exams, an instructor can instead use "request mode" to propose 3 ranked date/times — **no
   confirmed staff-side consumer was found for this feature anywhere** `[NEEDS-HUMAN]`.
5. Staff later proctor the exam via M08's staff screens (see Staff journey below).

## Accessibility-office staff (the dominant "staff" role across the system)

### Journey: review and schedule accommodated testing
1. Staff work the main calendar (`CtrlStaffCalendar`, M05) and the test/exam-management grids (M08) —
   **these staff grid screens have no confirmed UI caller found anywhere in this decompile**, and two of
   them (`LoadBookingsFull`/`LoadBookingsSmall`, `ClassTestDefinition*`) call stored procedures **confirmed
   absent from the live database** — a live production bug if that part of the UI is ever actually opened.
2. Staff manually create/reschedule/cancel a test booking using the same Booker2 auto-booking algorithm
   students use self-service, or override it manually (CW-M08-016).
3. Staff assign a room/proctor (M06/M08); the `Room`/`Seat` seating-chart stack has **zero confirmed UI
   consumers** despite being fully built, so seat/room assignment in practice likely happens through the
   missing desktop client or a manual process `[NEEDS-HUMAN]`.

### Journey: manage accommodation requests and casework
1. Staff review the self-registration decision engine's output (most requests auto-resolve); the
   **approve/deny worklist screen for requests parked `PendingWaitingForStaff` was not found anywhere**
   `[NEEDS-HUMAN]` — how staff actually clear this queue today is unconfirmed.
2. Case management (M03) happens through a **WinForms desktop dialog writing directly to `infopc`/
   `infopcpeople` via raw ADO**, bypassing the fully-built modern `ICases` WCF stack entirely — the "built
   but bypassed" pattern repeated across many modules. Live DB confirms Cases is essentially unadopted
   (3 rows, zero people ever attached to one).
3. The "staff drop-list" mechanism (M03/M16) exists as a blind bulk `UPDATE` with no validation of the new
   staff id and no audit trail — but like the M08 staff grids above, it has **no confirmed UI caller found
   anywhere** in this decompile (screen-inventory.md and walkthrough-checklist.md both hedge this the same
   way), so it is a built-but-unreached capability, not something staff actively do today; treat the pain
   point as latent unless `[NEEDS-HUMAN]` confirms a caller (web, desktop, or otherwise) actually exists.

### Journey: run and configure reports (the system's dominant extensibility point)
1. Staff build/edit reports via a largely-WinForms-only builder tool (M18) with pipelines of up to ~156 step
   types, including unsandboxed "Execute C#" steps.
2. Most reports run invisibly, in-process, as the generic "point a setting at a report ID" extensibility
   pattern used by at least 6 other modules (M03/M08/M13/M14/M19 and the nightly data sync itself).
3. The one confirmed web UI for running a report ad hoc (`admin_settings_report.aspx`) re-implements its own
   authentication (decrypt-and-compare against group id 10) instead of using the real permission system —
   and **no server-side permission check exists on any of the 26 report WCF operations** at all, a flagged
   security finding.

## Admin / IT

### Journey: platform administration
1. Admin edits permissions/settings almost entirely through the **WinForms desktop client, whose host
   `.exe` project is absent from this decompile** `[NEEDS-HUMAN]` — the web portal has no equivalent screen
   for the Setting/AppSetting catalog, license import, or server connection info.
2. Three narrow web admin pages exist under `admin/settings/*`: a local-machine-only diagnostic console, a
   cache-reset page, and the ad hoc report-runner page — each implements **its own independent re-
   authentication** instead of the normal permission system.
3. Jobs (M20) and server updates (M22) run unattended via Hangfire/Windows-service timers once configured;
   **no screen of any kind was found for creating/editing/running a `ClockWorkServerJob`** `[NEEDS-HUMAN]`
   — any authenticated WCF caller can administer every job, including one that executes arbitrary
   admin-supplied raw SQL, since no permission check exists at that layer either.

## System / background jobs (the actual dominant "actor" for several modules)

### Journey: nightly student/course data sync
1. A Hangfire job (M20) fires nightly, looks up a staff-configured report id, and runs it (M18/M19) —
   confirmed live, ran the same day as the Phase 4 export.
2. The sync loop is **hardcoded per-student sequential** despite a working 4-way-parallel alternative sitting
   unused in the same class — this is the code-level explanation for the plan's known "~4 hour batch sync"
   pain point.
3. Student self-registration (Intake/Vet/Workshop2/Tutoring) also triggers an **immediate single-student
   sync** outside the nightly batch.
4. The job's `LastRunStatus` is **not trustworthy** — every step's exceptions are swallowed before Hangfire
   sees them, so a run can silently fail every individual step yet still report `Success` at the job level.

### Journey: calendar sync (confirmed dormant, not never-built)
Ran for years against Exchange/Google with full two-way reconciliation, delegate-permission checks, and
conflict resolution — then **went completely dormant on 2020-09-29** (last-modified dates on the mapping
tables max out there) with no code change recorded; the trigger mechanism (a job or timer) simply isn't
present anywhere in this decompile today. `[NEEDS-HUMAN]`: ask staff what changed around that date — six
years ago, not two months, so this is a long-cold trail rather than a recent regression.
