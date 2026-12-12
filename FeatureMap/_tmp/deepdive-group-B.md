# Deep-dive pass: M05 (Appointments core), M06 (Availability/rooms/resources), M07 (Workshops), M08 (Test/exam booking and proctoring)

Scope and method: read the four module files in full, the `## Open questions log` and `## Security findings` sections of
`PROGRESS.md`, and `synthesis/improvement-opportunities.md` in full (Part 1/Part 2 baseline). Then opened the concrete
`Common.Core` manager classes and `Common.DAO`/`Common.DAO.Impl` DAO classes behind the WCF interfaces for all four
modules, plus the raw-SQL `ClockWorkWeb/user/workshop2` web code-behind, and traced the M08 Booker2
(`AutoBooker2Manager`/`AutoBooker2DAO`) extra-time/room-conflict code directly (Part 3, the new work).

Folder-mapping note: every folder named in the task brief existed exactly as suggested; no substitutions were needed.
Two things worth flagging as confirmed-not-deviations: `AppointmentLogDAO.cs` (M05) lives under the `Appointments` DAO
folder (not a separate `AppointmentLog` folder) exactly as the module file already notes, and `WorkshopAppointmentDAO.cs`
(M07) likewise lives under `Common.DAO.Impl/.../Appointments/` rather than `.../AppointmentsWorkshops/`, also already
flagged in the M07 module file's own Sources line. `Common.DAO.AutoTestBooking` (Booker2 + legacy `Booker.cs`) matched
the suggested mapping exactly.

---

## Part 1 — NEEDS-HUMAN register

### M05: Appointments core

**M05: When/how is the fast-load cache's write side actually triggered?**
`AppointmentFastLoadManager.RefreshAppointmentFastLoadTables` rolls the fast-load cutoff date forward (and ultimately
feeds the calendar read path and M08's `LoadTestsExams` FastLoad branch — the same cache mechanism is shared across
modules). No WCF contract, scheduled-job registration, or other call site was found anywhere in this decompile for the
write/refresh half, even though the Phase 4 DB export shows the cache tables hold real (if modest) data, so the
mechanism clearly runs *somehow*. Code alone cannot show whether this fires on a timer, on login, or via some
out-of-decompile desktop-client action — and a rebuild needs to know which, because the read path's correctness
(returning current vs. stale cached rows) depends on this cadence. Found in: `FeatureMap/modules/M05-appointments-core.md`
§ Open questions item 1 (also CW-M05-024 in § Features).

**M05: Two web pages (`avfeed.cs`, `user_appt_bookList.cs`) were found but not opened in depth**
Both live under `ClockWorkWeb/user/appt` alongside the already-documented `user_appt_book.cs`/`bookfrm.cs` booking
flow; a fourth page in the same folder, `user_TutorSchedule_MyUpcomingAppts.cs`, was newly catalogued this pass (and is
where the waitlist-promotion logic in Part 3 below actually lives). Whether `avfeed`/`bookList` are alternate UI
surfaces for the same booking engine or something materially different can't be settled without either reading them
in the same depth as the rest of the booking flow or watching them run. Found in: `FeatureMap/modules/M05-appointments-core.md`
§ Open questions item 2.

**M05: No standalone "log a point of contact" staff screen was located**
Points of contact (CW-M05-033) are a real, heavily-modelled feature (quick-log for a non-meeting interaction), but no
page/control in this decompile creates one outside the general appointment-edit surface (with a POC-flagged type) or
the drag-an-email-onto-a-student flow. Whether staff actually have/use a dedicated "new point of contact" button
somewhere in the UI (code-behind not captured by this pass's folder scope, or desktop-client) matters for a rebuild
deciding whether a dedicated quick-log screen is a real requirement or not. Found in: `FeatureMap/modules/M05-appointments-core.md`
§ Open questions item 3.

**M05: Are the staff-side and student-side appointment cutoffs meant to track each other?**
Staff editing/deleting is gated by `SETTING_Appointments_DisallowCreatingEditingDeletingCutoff`; student self-service
booking/cancelling is gated by the separate `APPOINTMENTBOOKING_CutoffForBooking`/`CutoffForCancelling`. Nothing in
code keys them together, so they can drift apart per-institution with no error raised. This is a configuration-intent
question only staff can answer (is independent drift a known, accepted behaviour at UVic, or an unnoticed
misconfiguration risk the rebuild should close by unifying the two cutoffs). Found in: `FeatureMap/modules/M05-appointments-core.md`
§ Open questions item 5 (Business rule 6).

**M05: Has the `CheckValidDateTime` rule's wrong-phase bug ever caused an observed symptom?**
The underlying defect (`StudentAppointmentBookingRuleStudentCheckValidDateTimeManager.RuleType` returns the wrong enum
value) is independently re-confirmed by direct code read in this pass — see Part 2 and Part 3. It is currently harmless
only because the `MinStudent` phase always runs before any date/time field is consulted; whether it has ever actually
misfired in production (e.g., during a settings change that reordered phases) is something only staff/support logs
can answer, and matters for how urgently a rebuild needs to fix the phase tagging vs. just note it. Found in:
`FeatureMap/modules/M05-appointments-core.md` § Open questions item 6 (Business rule 8).

**M05: Was the general appointment waitlist (`APPOINTMENTBOOKING_useWaitingList`) ever turned on anywhere?**
The feature (join waitlist → FIFO eligibility-rechecked promotion on cancellation → dynamic-form carryover) is fully
built and wired end-to-end in both the web and legacy desktop-API layers, yet the live DB shows 0 rows in `waitinglist`
and all four `*WL` shadow tables. Confirming with staff/vendor whether this was deliberately never adopted (vs. simply
unknown/forgotten) determines whether a rebuild should carry it forward as a wanted-but-dormant feature or drop it.
Found in: `FeatureMap/modules/M05-appointments-core.md` § Open questions item 8 (Business rule 13).

**M05: Was `AppointmentVirtualMeetings` (Zoom/Teams-shaped table) ever wired up outside this decompile?**
Schema is fully modelled (host/join URLs, waiting room, mute-on-entry, join-before-host) with 0 live rows and the only
C# reference being a generic appointment-id-renumbering utility list — no business logic creates, reads, or displays a
virtual-meeting link anywhere found. This parallels the already-flagged M10 "newer mechanism possibly outside this
decompile" pattern; only staff/vendor can confirm whether a newer TechnoPro release (not in this codebase) activated
it. Found in: `FeatureMap/modules/M05-appointments-core.md` § Open questions item 9 (Business rule 14).

### M06: Availability, rooms and resources

**M06: Does a desktop client that edits v2 (`Availability2*`) blocks/markers actually exist and get used?**
No `ClockWorkWeb` page/control calls `CreateAvailabilities`/`UpdateAvailability`/`DeleteAvailability`/any
`Availability2Marker` CRUD operation; the only reachable path is the WCF client-manager layer used by a WinForms
desktop client whose `.exe` host project is missing from this decompile. The Phase 4 DB export settles the practical
question (`Availability2Items`=0 rows, `Availability2Marker`=0 rows — nobody is using it today regardless), but a
rebuild scoping decision ("is v2 a wanted-but-unused feature, or safe to drop entirely") still needs to know whether a
desktop client capable of this exists at all. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md`
§ Open questions item 1.

**M06: Is the `Room`/`Seat`/`SeatCollection`/seating-chart stack used by anyone, anywhere?** *(duplicate — merged)*
This is the same underlying question asked in two places: the module file's own Open question 2 ("is the seating-chart
stack used at all? — fully built end to end... zero consumers found anywhere in this decompile") and `PROGRESS.md`'s
numbered Open questions log item 8 ("No UI caller found anywhere for the `Room`/`Seat` seating-chart management stack
— confirm whether exam-room seat layouts are actually configured through this, or through some other mechanism
entirely"), echoed again in `synthesis/improvement-opportunities.md` §7's rebuild-gap list. All three describe one
fact pattern: a full vertical slice (WCF contract, service manager, business manager, DAO, three client-manager modes,
a DTO mapper, a tree-shaping adapter) with zero confirmed callers in web or any available WinForms project, and the
live DB confirms 0 rows in both `Seat` and `SeatGroup` — so there is no seat inventory to display even if a consumer
were found. What's at stake for a rebuild: whether exam-room seating assignment is handled today through some
mechanism entirely outside this decompile (worth carrying forward) or has simply never been adopted (safe to drop the
whole stack rather than reproduce ~6 layers of unused code). Found in: `FeatureMap/modules/M06-availability-rooms-resources.md`
§ Open questions item 2 and § Pain points item 1; `FeatureMap/PROGRESS.md` § Open questions log item 8;
`FeatureMap/synthesis/improvement-opportunities.md` §7.

**M06: Does CRUD for `AvailabilityGroup` or `SeatGroup` exist anywhere outside this decompile?**
Only load-all was found for `AvailabilityGroup` — no create/update/delete anywhere in the traced code — yet the live
table has 26 rows, so groups clearly were created *somehow* (direct DB edit, a missing admin screen, or seeded once
per installation). `SeatGroup` has no load/save anywhere and is confirmed 0 rows, consistent with being wholly unused.
Only staff/IT can say how the 26 `AvailabilityGroup` rows actually got there, which matters for whether a rebuild needs
an admin screen for this concept at all. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md`
§ Open questions item 3.

**M06: Is `Availability2Item.IsAvailable` ever meant to be `false`?**
Every write path sets it `true`; no query result anywhere is filtered or branched on it being `false` (confirmed again
directly in Part 3 below). Confirming whether this is simply vestigial (matching the `isactive`-on-alt-contact pattern
already found elsewhere) or whether some other, un-found code path flips it is something only staff/vendor knowledge
can settle. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md` § Open questions item 4.

**M06: Is `FixAvailabilityAppointmentMappings` ever actually invoked on a schedule?**
It's a real repair tool (re-derives drifted block↔appointment links from actual time overlap) exposed only as an
on-demand WCF operation; no Hangfire job in `Common.Core.Jobs` was found calling it. Whether staff run it manually,
some other mechanism calls it automatically, or it's effectively dead despite being needed, is a live-operations
question. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md` § Open questions item 5.

**M06: What is `AvailabilityGroup.Pattern` for?**
The field round-trips through every layer (entity → DTO → mapper) with no consumer anywhere reading it for anything
(e.g. a hatch/stripe pattern on a calendar cell). Its intended UI meaning can only come from someone who has seen the
original design or a running instance with varying `Pattern` values. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md`
§ Open questions item 6.

**M06: Are `SeatAsset`/`SeatAssetAccommodation` (M06, sourced from M08 settings) the same physical equipment M14's
`InventoryProduct` tracks, or genuinely separate catalogues?**
No direct code link was found between the two in this pass. This bears directly on a rebuild's data model: tracking
the same assistive-technology hardware twice under two unrelated systems vs. one unified inventory is a real design
fork that needs a staff/business answer, not a code answer. Found in: `FeatureMap/modules/M06-availability-rooms-resources.md`
§ Open questions item 7.

### M07: Workshops

**M07: Which desktop-client screen(s) actually drive workshop definitions/sessions (Path A)?**
`WorkshopDefinitionClientManager`/`WorkshopAppointmentClientManager` have no caller anywhere inside `ClockWorkWeb`; the
only plausible consumer is a WinForms staff desktop client whose `.exe` host project is missing from this decompile
(same gap noted project-wide in `00-assembly-map.md`). Whether workshop templates/sessions today are actually
maintained through that desktop surface, or through some other mechanism entirely, can only be confirmed by staff or
by finding that client. Found in: `FeatureMap/modules/M07-workshops.md` § Open questions item 1.

**M07: Is `user/workshop2` (Path B) still the live, in-use student booking surface at this institution?**
Hard-coded "Writing & Learning Centre"/OCAD-specific text in `Message.aspx` strongly suggests this is old, shared
TechnoPro boilerplate rather than UVic-specific code. The module is confirmed heavily used overall (28,158 scheduled-session
link rows, 2,410 archived) but row counts can't distinguish whether that volume came through this raw-SQL student
portal, the desktop-client manager stack, or both — only staff can say which surface students/staff actually touch
today, which matters enormously for scoping a rebuild of "the" workshop booking UI. Found in: `FeatureMap/modules/M07-workshops.md`
§ Open questions item 2 (Business rule 13).

**M07: Are the three unreachable workshop pages (`workshopattendance`/`workshopapply`/`workshoppost`) a deliberate
pull or a regression?**
All three have real, non-trivial, readable implementations (attendance grid/no-show toggle, dynamic-form "apply"/
"post-session" flows) but are 100% unreachable due to an unconditional `Response.Redirect("workshops.aspx", true)` as
the first line of `Page_Load` (independently re-confirmed by direct read in this pass — see Part 3). If the facilitator
attendance screen is actually wanted, it needs to be rebuilt from spec since the "live" version never runs; if it was
deliberately pulled, it's simply dead weight not worth reproducing. Only staff can say which. Found in:
`FeatureMap/modules/M07-workshops.md` § Open questions item 3 (CW-M07-028).

**M07: Does any permission check for `AddWorkshop`/`DeleteWorkshop` happen outside the traced `Common.Core` layer?**
Permission-catalog entries exist (`UserPermissionEnum`) but no enforcement was found in any manager/DAO method traced
in this or the prior pass. If enforcement happens only as UI button visibility in a desktop client not in this
decompile, that's very different from the permissions being effectively decorative — only staff/vendor confirmation
(or finding that client) resolves which. Found in: `FeatureMap/modules/M07-workshops.md` § Open questions item 4
(Business rule 10).

**M07: Is the workshop `Fee` field used for real billing anywhere, or fully vestigial?**
No connection to the `Invoicing` domain was found, and the dedicated `WorkshopFeesPaid` payment-tracking table — itself
schema-aware to the C# layer via a generic utility list — holds 0 live rows. Whether any institution has ever actually
collected a workshop fee through this system (vs. handling payment entirely outside Clockwork) is a billing-process
question for staff, and determines whether a rebuild needs to design real fee collection or can treat it as
never-implemented. Found in: `FeatureMap/modules/M07-workshops.md` § Open questions item 5 (Business rule 14).

**M07: Workshop capacity enforcement and the waitlist — known gap, and is a waitlist wanted?** *(duplicate — merged)*
`PROGRESS.md`'s numbered Open questions log item 9 asks: "Confirm with staff whether workshop capacity limits and
waitlists are expected to work today — code shows capacity is never enforced and waitlist columns are unused." The
module file's own Open question 6 asks the adjacent, rebuild-facing half of the same issue: whether a waitlist is
wanted going forward, given there are *two* half-built, unconnected waitlist concepts in this codebase — the
`Workshops.waitingListMaxUsers` column (abandoned at the schema level, never mapped to the object model) and the
separate, fully-built, cross-module M05 waitlist mechanism (`dbo.waitinglist`) that is itself confirmed at 0 rows
system-wide and was never wired to the workshop portal. The underlying non-enforcement of `MaxAttendeeCount` is a
confirmed code-level defect (VERIFIED — see Part 2), but whether staff/students have ever actually experienced an
over-capacity workshop session in practice, and whether a waitlist is a real institutional want for the rebuild, are
both questions only staff can answer. Found in: `FeatureMap/PROGRESS.md` § Open questions log item 9;
`FeatureMap/modules/M07-workshops.md` § Open questions item 6 (Business rules 4 and 5).

**M07: Was the `Workshops_purpose`/`Workshops_target` tagging feature ever used by tooling outside this decompile?**
Zero C# references of any kind exist for these two tag-junction tables (unlike the adjacent `WorkshopFeesPaid`, which
at least appears in one generic utility list) — confirmed 0 rows in all four related tables. Whether categorizing
workshops by purpose/target audience is a capability staff actually want for the rebuild is a product question, not a
code one, since there is no existing implementation to evaluate either way. Found in: `FeatureMap/modules/M07-workshops.md`
§ Open questions item 7 (Business rule 14).

### M08: Test/exam booking and proctoring

**M08: Where are the staff exam-management grid screens actually presented, given their backing stored procedures
don't exist live?** *(duplicate — merged, includes the dedicated Security-findings entry)*
This is one underlying fact, described from two angles in two places. `PROGRESS.md`'s "Security findings" section
(near the top, flagged as a live production bug, not just an architecture note) states: `TestExamBookingViewDAO`'s
staff booking-grid read methods (CW-M08-031/032) hard-code calls to `sp_TestBooking_LoadBookingsFull`,
`LoadBookingsSmall` (+`ByAppId`), and the `ClassTestDefinition*` procedures — confirmed against the complete 189-object
live database inventory, **none of these procedures exist anywhere in the live database** — so that part of the UI
would throw a SQL error if invoked today, and it's worth confirming with staff whether anyone has actually hit this in
practice or whether that part of the UI has been silently unusable. The module file's own Open question 1 asks the
companion half: no web page, WinForms `Form`, or `DynamicScreens` consumer was found anywhere for these
Bookings/Calendar/ClassTestDefinitions grid screens in the first place — the only reachable path is the generic
WCF-client-manager stack Phase 1 already identified as WinForms-desktop-only, and that desktop client's own project was
never located. A newer, richer replacement procedure (`LoadTestsExams2`) was deployed to the database and a C#
constants class was clearly written to call it, but the actual DAO methods were never switched over — an apparently
stalled migration (see Part 2, Business rule 26/Pain point 10, already VERIFIED at the code+DB level). What's
genuinely open: whether this grid is reached by a desktop client not in this decompile (and has therefore been broken
for every user of it since whenever those procedures were dropped), is a reporting/BI tool outside the traced
application tier, or is simply dead and nobody has tried to use it — each implies a different rebuild action (fix the
dangling proc reference and keep the screen, vs. don't bother rebuilding it at all). Found in: `FeatureMap/PROGRESS.md`
§ Security findings (the `M08 — live production bug` entry near the top) and
`FeatureMap/synthesis/improvement-opportunities.md` §1 item 10; `FeatureMap/modules/M08-test-exam-booking.md`
§ Open questions item 1 (Business rule 26).

**M08: Who actually calls the legacy-algorithm WCF operations (`FindPotentialBookings`/`FindPotentialBookingsExplicit`)?**
No caller was found in `ClockWorkWeb` for this second, independent entry point into the legacy `Booker.cs` algorithm
(distinct from the `TryToFindBooking`→setting-gated fallback path). Confirming whether a desktop client, an external
integration, or a report calls this directly matters for whether a rebuild needs to preserve this entry point
separately from the main booking flow. Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 2.

**M08: Who actually sends the `EmailCoordinator` special-accommodation body the booking engine builds?**
The booking engine constructs an email body string (`emailBodySb`) for this special-accommodation type but does not
itself transmit it — the actual send call site (likely in the manual-booking UI or a batch job) was not traced in
either this or the prior pass. Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 3
(Business rule 7).

**M08: What actually triggers the instructor exam-update notification settings?**
`INSTRUCTOR_Email_ChangedDateTimeOfTest`/`INSTRUCTOR_Tests_EmailOnExamUpdate`/`EmailOnTestUpdate` exist as setting
keys only; no send call site was traced. Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions
item 4.

**M08: What scheduled job (if any) consumes the exam-file cleanup candidate lists?**
`ExamFileManager.LoadExamFileIdsOlderThanDate`/`LoadExamFileIdsWhereCourseEndDateIsInThePast` identify candidate rows
for cleanup, but no caller was found under `Common.Core.Jobs`/`ExecutingJobs`. Found in: `FeatureMap/modules/M08-test-exam-booking.md`
§ Open questions item 5 (CW-M08-024).

**M08: Is `TESTBOOKING_UseOldPotentialRoomAlgorithm` on or off at this institution, and why?**
This single boolean setting determines which of the two fully-implemented, independently-maintained auto-booking
algorithms (legacy static `Booker.cs` vs. the default `AutoBooker2Manager`) actually runs in production right now —
a question that materially affects which engine's bugs (including the new finding in Part 3 below, found in the
Booker2 path) actually matter at this site, and can only be answered by checking the live configuration or asking
staff. Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 6 (Business rule 1).

**M08: Does the exam-upload screen actually use a `RadAsyncUpload` control?**
Only inferrable from Phase 1's markup-adjacent evidence, not from the code-behind read in either pass (the `.aspx`
markup itself is outside this decompile per the project's own ground rules). Needs confirming on a running instance.
Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 7.

**M08: Who/what consumes `sp_Instructor_LoadExamsWithStudentsOnUpcomingDate`?**
This stored procedure is a ready-made "exams coming up in N days that still need instructor follow-up" staff worklist
report, parameterized and fully functional against the live schema, but no `.cs` file anywhere in the decompiled
application calls it by name. It most likely is consumed directly by an external report, SQL Agent job, or BI tool
outside the traced application tier — if so, a rebuild needs to know this is a real integration point to preserve, not
dead code to drop. Found in: `FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 8 (Business rule 30).

**M08: Are `ExamSitting`/`ExamRequest` (both 0 live rows) genuinely unused, or handled through another mechanism
entirely?**
If UVic manages invigilator/room assignment for sittings via free-text notes or a spreadsheet outside Clockwork
instead of the `Sitting` feature family (CW-M08-027–030), and never directs students to the "request a slot" flow
instead of self-booking (`ExamRequest`, CW-M08-006/007), both are strong candidates for simplification or removal in a
rebuild — but that can only be confirmed by asking staff how these processes actually work today. Found in:
`FeatureMap/modules/M08-test-exam-booking.md` § Open questions item 9.

---

## Part 2 — Bug register baseline (already-documented, code-level evidence from earlier phases)

All entries below are **VERIFIED** per the source documents; several were independently re-confirmed by direct code
read during this pass (noted inline).

### M05 — Appointments core

- **M05: Waitlist "skip" always records an empty rejection reason.** The promotion-on-cancel loop's skip branch
  (`AppsControl1_AppointmentCancelled`) always writes an empty string to `waitinglist.skippedreason` instead of the
  real message `Appointment.IsUserAllowedToBook` computed (captured in a local `text` variable that is never used). —
  *Independently re-confirmed by direct read in Part 3 below; see the deeper finding there.* Evidence:
  `ClockWorkWeb/user/appt/user_TutorSchedule_MyUpcomingAppts.cs` line ~85; `FeatureMap/modules/M05-appointments-core.md`
  Business rule 13 / Pain point 11; `FeatureMap/synthesis/improvement-opportunities.md` §5 item 4.
- **M05: A student-booking rule class reports the wrong `RuleType`.**
  `StudentAppointmentBookingRuleStudentCheckValidDateTimeManager.RuleType` returns
  `eStudentAppointmentBookingRuleType.MaxNumberOfNoShows` (copy-pasted from the no-show rule class) instead of
  `.CheckValidDateTime`, so its date/time-sanity checks run in the wrong rule-chain phase. Currently harmless only
  because the `MinStudent` phase always runs before any date/time field is consulted. — *Independently re-confirmed by
  direct read of all 10 rule-manager classes in Part 3; confirmed to be the only such mistake among them.* Evidence:
  `Common.Core/TechnoPro/Common/Core/AppointmentsCalendar/AppointmentBookingStudentRules/StudentAppointmentBookingRuleStudentCheckValidDateTimeManage.cs`
  line 18; `FeatureMap/modules/M05-appointments-core.md` Business rule 8 / Pain point 3;
  `FeatureMap/synthesis/improvement-opportunities.md` §5 item 9.
- **M05: Self-service booking "channels" are hand-maintained XML blobs in two Setting values, with no referential
  integrity** to the M06 availability schedule they reference. `AppointmentBookingStudentDAO.GetAllChannels` does no
  database query at all, only parses the XML strings. Evidence: `FeatureMap/modules/M05-appointments-core.md` Pain
  point 1.
- **M05: Free-time search is a naive single-threaded linear scan**, stepping one slot-duration at a time across the
  whole search window, hard-capped at 100,000 iterations as a blunt safety valve rather than a calculated bound.
  Evidence: `BaseAppointmentManager.FreeTimeSearch`; `FeatureMap/modules/M05-appointments-core.md` Business rule 12 /
  Pain point 4.
- **M05: The booking-rule plugin mechanism resolves manager classes via a hard-coded, namespace-qualified string**
  (`Type.GetType(...)` + `Activator.CreateInstance`) rather than a typed factory/DI registration — a class rename
  silently breaks the chain at runtime with no compile-time check. Evidence:
  `StudentAppointmentBookingRuleFactory.GetAllStudentRuleManagers`; `FeatureMap/modules/M05-appointments-core.md` Pain
  point 6.
- **M05: The "fast load" cache re-derives semester boundaries with hard-coded month constants** (Jan 1/May 1/Sep 1)
  that duplicate, without referencing, M11's properly-configurable `AcademicTerm` concept. Evidence:
  `AppointmentFastLoadManager.RefreshAppointmentFastLoadTables`; `FeatureMap/modules/M05-appointments-core.md` Pain
  point 8.
- **M05: A fully-built FIFO appointment waitlist and Zoom/Teams-shaped virtual-meeting support are both built,
  wired end-to-end, and confirmed at zero live rows** (`dbo.waitinglist` and `dbo.AppointmentVirtualMeetings`).
  Evidence: `FeatureMap/modules/M05-appointments-core.md` Business rules 13–14; `FeatureMap/synthesis/improvement-opportunities.md`
  §6 M05 subsection.
- **M05: `PointOfContact.OverrideColour` is overloaded** to store `ePointOfContactContext` rather than an actual
  colour override, repurposing a field whose name/sibling usage elsewhere is "calendar colour override." Evidence:
  `FeatureMap/modules/M05-appointments-core.md` Pain point 2.
- **M05: `GetAllowedAppTypeIds`'s "ask on behalf of someone else" gate is a hard-coded magic number (`10`)** rather
  than a named super-admin constant. Evidence: `AppointmentTypeManager.GetAllowedAppTypeIds`;
  `FeatureMap/modules/M05-appointments-core.md` Business rule 10 / Pain point 7.
- **M05: `AppointmentNotesArchive`/`archive_*` tables re-implement a narrow undo mechanism alongside M21's general
  audit log**, fed by the same create/update/cancel/delete calls — two parallel "what happened to this appointment"
  trails for two different purposes. Evidence: `FeatureMap/modules/M05-appointments-core.md` Pain point 9.
- **M05: Two confirmed-dead, normalized predecessor tables for self-service booking config**
  (`OnlineAppBookingAppTypeCounsellorMatching`, `web_counsellingbooking_studentallowedapptypes`) sit unused next to
  today's XML-blob `Channel` settings. Evidence: `FeatureMap/modules/M05-appointments-core.md` Pain point 10.
- **M05: Three nearly-identical appointment-lifecycle surfaces** (`IAppointment`/calendar, `IListAppointment`/grid,
  recurring/point-of-contact variants) all ultimately call the same handful of `BaseAppointmentDAO` methods — a
  consolidation candidate. Evidence: `FeatureMap/modules/M05-appointments-core.md` Pain point 5.

### M06 — Availability, rooms and resources

- **M06: The entire `Room`/`Seat`/`SeatCollection`/`Forest*` stack has no confirmed UI consumer and 0 live rows.**
  Evidence: `FeatureMap/modules/M06-availability-rooms-resources.md` Pain point 1; `FeatureMap/synthesis/improvement-opportunities.md`
  §6 M06 subsection.
- **M06: `SeatGroup` is a second, fully-dead lookup entity** — entity/DTO/mapper all exist, the table is real and
  present live (confirmed 0 rows), but no DAO method anywhere loads or saves a row, and `RoomManager.LoadAllSeats`
  hard-codes an empty list for it. Evidence: `FeatureMap/modules/M06-availability-rooms-resources.md` Pain point 2.
- **M06: v2's overlap guard fails silently.** `CreateAvailabilities`' insert is gated only by a `WHERE NOT EXISTS`
  clause with no feedback: an overlapping block is simply never written, with no exception, no partial-result entry,
  and no indication anything was skipped. — *Independently re-confirmed in Part 3, which also found two further
  instances of the same/a worse pattern on sibling methods.* Evidence: `ListAppointmentDAO.CreateAvailabilities`
  (`QueryStorageListAppointments.QI_AVAILABILITY`); `FeatureMap/modules/M06-availability-rooms-resources.md` Business
  rule 5 / Pain point 3; `FeatureMap/synthesis/improvement-opportunities.md` §6 M06 subsection.
- **M06: `isactive` is write-only on `Availability2Items`** — every insert sets it `1`, every read filters on `=1`,
  but `DeleteAvailability` is an unconditional hard `DELETE`, never a flip to `0`. Evidence: `FeatureMap/modules/M06-availability-rooms-resources.md`
  Pain point 4.
- **M06: `IsAvailable` on `Availability2Item` looks like dead weight** — always written `true`, never read as a
  filter condition anywhere (free/booked state is derived purely from `appointmentid IS NULL`). — *Independently
  re-confirmed in Part 3.* Evidence: `FeatureMap/modules/M06-availability-rooms-resources.md` Pain point 5.
- **M06: The v1 "weekly pattern" UX is reconstructed per-call, not modelled** — availability is stored per concrete
  date with no server-side recurrence definition; any "repeat weekly" behaviour is the calling UI expanding dates and
  calling the batch-add operation once per week. Evidence: `FeatureMap/modules/M06-availability-rooms-resources.md`
  Pain point 6.
- **M06: No authorization check exists anywhere in this module's service layer** — any caller reaching the WCF
  endpoint can read or write any person's or room's availability. Evidence:
  `AvailabilityScheduleServiceManager`/`RoomServiceManager`/the `ListAppointmentServiceManager` Availability2 methods;
  `FeatureMap/modules/M06-availability-rooms-resources.md` Business rule 9 / Pain point 7.

### M07 — Workshops

- **M07: Two unconnected implementations of the same feature** — the modern `Common.Core`/WCF "Path A" management
  stack and the raw-SQL `user/workshop2` "Path B" student portal read/write the same three tables without ever
  calling each other. Evidence: `FeatureMap/modules/M07-workshops.md` Headline finding;
  `FeatureMap/synthesis/improvement-opportunities.md` §6 M07 subsection.
- **M07: No server-side capacity enforcement anywhere, in either path — a genuine race condition.**
  `MaxAttendeeCount`/`MaxAttendeeDefaultCount` are faithfully stored but never compared against the live attendee
  count before an insert; the only "available spots" computation is a read-only listing query that merely hides the
  Book button client-side. — *Independently re-confirmed by direct read of `workshopbook.aspx.cs`'s submit handler in
  Part 3, which found an additional, previously-undocumented defect in the adjacent listing query's own capacity
  signal.* Evidence: `WorkshopAppointmentDAO`/`AppointmentAttendeeManager`;
  `user_workshop2_workshopbook.btn_submit_Click`; `FeatureMap/modules/M07-workshops.md` Business rule 4;
  `FeatureMap/synthesis/improvement-opportunities.md` §5 item 11.
- **M07: Dead SQL-constant code in the DAO layer.** `QueryStorageWorkshopAppointments.cs` declares six SQL-constant
  fields never referenced by any caller; `WorkshopAppointmentDAO` inlines its own, slightly different copies instead.
  Evidence: `FeatureMap/modules/M07-workshops.md` Pain points.
- **M07: Several schema-level features are fully dead at the application layer** — `Workshops.availableForOnlineBooking`/
  `waitingListMaxUsers` are selected by every query but never mapped onto the object model; `WorkshopFeesPaid` (payment
  tracking) and `Workshops_purpose`/`Workshops_target` (category tagging, 4 tables) are confirmed 0 rows live with no
  (or minimal) C# reference at all. Evidence: `FeatureMap/modules/M07-workshops.md` Business rule 14 / Pain points.
- **M07: Settings-namespace confusion for "allow self-registration."** The gate is checked as
  `WORKSHOPS_allowNonClockWorkStudentsToRegister` on some pages and the unrelated M05 setting
  `APPOINTMENTBOOKING_allowNonClockWorkStudentsToRegister` on others (including the live `MyUpcomingAppts.aspx`) — an
  administrator enabling one but not the other gets inconsistent behaviour with no warning anywhere. Evidence:
  `FeatureMap/modules/M07-workshops.md` Business rule 7 / Pain points.
- **M07: A workshop definition is hard-capped at exactly 3 facilitators** by schema design (`personID`/`personID2`/
  `personID3` columns rather than a join table). Evidence: `FeatureMap/modules/M07-workshops.md` Business rule 8 /
  Pain points.
- **M07: Student bookings through the live portal bypass the appointment change-audit trail entirely** — the raw
  `INSERT INTO attendees` in `workshopbook.aspx` never calls `AppointmentLogManager`, unlike every other attendee-add
  path in the system. — *Independently re-confirmed by direct read in Part 3 (no `AppointmentLogManager`/`AppointmentLogDAO`
  reference anywhere in `user_workshop2_workshopbook.cs`).* Evidence: `FeatureMap/modules/M07-workshops.md` Business
  rule 12 / Pain points.
- **M07: Three facilitator-facing pages are fully implemented but 100% unreachable** due to an unconditional
  `Response.Redirect("workshops.aspx", true)` as the first statement of each page's `Page_Load`. — *Independently
  re-confirmed by direct read of `user_workshop2_workshopattendance.cs` in Part 3.* Evidence:
  `user_workshop2_workshopattendance.Page_Load`/`workshopapply.Page_Load`/`workshoppost.Page_Load`;
  `FeatureMap/modules/M07-workshops.md` CW-M07-028; `FeatureMap/synthesis/improvement-opportunities.md` §5 item 11.

### M08 — Test/exam booking and proctoring

- **M08: Live production bug — the staff test-booking grid's read methods call stored procedures that no longer
  exist in the live database.** `TestExamBookingViewDAO`'s backing methods for CW-M08-031/032 hard-code
  `sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`(+`ByAppId`)/`ClassTestDefinition*`, none of which exist in the
  complete 189-object live database inventory — that part of the UI would throw a SQL error if invoked today. A newer
  procedure (`LoadTestsExams2`) was deployed but the application code that would call it was never switched over.
  Evidence: `FeatureMap/PROGRESS.md` § Security findings (M08 entry); `FeatureMap/synthesis/improvement-opportunities.md`
  §1 item 10; `FeatureMap/modules/M08-test-exam-booking.md` Business rule 26 / Pain point 10.
- **M08: Two to three complete, independently-maintained copies of the auto-booking algorithm exist side by side**
  (legacy static `Booker.cs`, ~2,250 lines; `AutoBooker2Manager`, ~2,900 lines; a third copy noted in
  `ClockWorkWebAPI/TestBooking/Booker.cs`), switched by one boolean setting — any business-rule change has to be
  evaluated for, and potentially ported into, multiple engines. — *Independently re-confirmed by directly reading
  `AutoBooker2Manager`'s extra-time/break-time formulas in Part 3 and checking they match the already-documented
  legacy formulas exactly.* Evidence: `FeatureMap/modules/M08-test-exam-booking.md` Business rule 1 / Pain points 1–2;
  `FeatureMap/synthesis/improvement-opportunities.md` §4.
- **M08: Four extra-time percentage methods are mathematically equivalent, computed from differently-scaled raw
  input** — a common source of institution mis-configuration (entering "33" when the method expects "0.33", etc.). —
  *Independently re-confirmed directly in `AutoBooker2Manager.CalculateExtraTimeAdditionalMinutes` in Part 3.*
  Evidence: `FeatureMap/modules/M08-test-exam-booking.md` Business rule 4 / Pain point 3.
- **M08: The 5-minute start-time rounding ceiling is hard-coded inline**, not configurable per institution. —
  *Independently re-confirmed directly in `AutoBooker2Manager.RoundDuration` in Part 3.* Evidence:
  `FeatureMap/modules/M08-test-exam-booking.md` Pain point 4.
- **M08: `eInstructorAcknowledgedCode`'s and `eClassTestType`'s numeric values are raw ASCII character codes**
  (`'Y'`/`'N'`/`'?'`; `'N'`/`'F'`) rather than conventional 0/1/2 enum values — unusual and error-prone if extended.
  Evidence: `FeatureMap/modules/M08-test-exam-booking.md` Pain points 5–6.
- **M08: Over 150 near-duplicate settings mirror each other key-for-key across the `TESTBOOKING_*`/`EXAMBOOKING_*`
  namespaces** rather than sharing one parameterized-by-test-type group. Evidence: `FeatureMap/modules/M08-test-exam-booking.md`
  Pain point 7.
- **M08: Custom-SQL eligibility checks and `CustomTestBookingRulesClass` hook points let an institution inject
  arbitrary executable logic via a setting value** — the same extensibility-as-attack-surface family already flagged
  for M18's "Execute C#" report steps. Evidence: `FeatureMap/modules/M08-test-exam-booking.md` Pain point 8.
- **M08: No access-control/permission check was found inside any of this module's WCF service managers.** Evidence:
  `FeatureMap/modules/M08-test-exam-booking.md` Pain point 9.
- **M08: A scaffolded password-reset-by-token mechanism for instructors was never finished** (`UserInstructor.token`/
  `tokenexpiry` read and then discarded unused) — cross-ref M12 for the fuller picture. Evidence:
  `FeatureMap/modules/M08-test-exam-booking.md` Pain point 11.
- **M08: An entire predecessor "TestBooking" product schema (6 tables, 4 views, all confirmed 0 rows) was never
  cleaned out of the live database.** Evidence: `FeatureMap/modules/M08-test-exam-booking.md` Business rule 27 / Pain
  point 12.

---

## Part 3 — New findings (interface/implementation tracing)

### M05: `CheckIfDoubleBooked` and `GetDoubleBookedAttendees` disagree on whether a back-to-back booking counts as a
conflict

File: `Common.DAO.Impl/Common/DAO/Impl/Appointments/AppointmentAttendeeDAO.cs → CheckIfDoubleBooked` /
`→ GetDoubleBookedAttendees` (also exposed via `IsAttendeeDoubleBooked`).

`CheckIfDoubleBooked` (the method CW-M05-050 documents as the single reusable double-booking check used by both the
staff and student booking-rule managers, and reused directly in the booking path) tests
`app.startDate < @enddate AND app.endDate > @startdate` — a **strict/exclusive** overlap test: an appointment that
ends at exactly the instant a new one starts is *not* a conflict. `GetDoubleBookedAttendees` (backing the separately
WCF-exposed `IsAttendeeDoubleBooked`/`GetDoubleBookedAttendees` operations) tests
`NOT ( a.enddate<@sd OR a.startdate>@ed )`, which is algebraically `a.enddate>=@sd AND a.startdate<=@ed` — an
**inclusive** overlap test where that exact same back-to-back case *is* flagged as a conflict. A third, independent
double-booking guard in the same assembly, `BaseAppointmentDAO.CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked`'s
own `IF NOT EXISTS` clause, agrees with `CheckIfDoubleBooked` (exclusive), which rules out the inconsistency being a
universal convention in this codebase that `GetDoubleBookedAttendees` simply documents differently — it is a genuine
boundary-logic mismatch between two "is this person already booked in this window" checks that exist side by side in
one class.

Concrete failure scenario: any caller of `IsAttendeeDoubleBooked`/`GetDoubleBookedAttendees` (reachable today only via
the `IAppointmentAttendee` WCF contract — no caller was found inside `ClockWorkWeb` or any `Common.Core` manager in
this decompile, so it is most likely reached, if at all, via the WinForms desktop client) would reject a back-to-back
10:00–11:00/11:00–12:00 pairing that the student/staff self-service booking path (`CheckIfDoubleBooked`) would happily
allow, with no shared test or documentation anywhere explaining why the two disagree.

VERIFIED (read both SQL statements directly; the boundary operators are unambiguously different) — real-world impact
depends on whether anything actually calls the inclusive-boundary method, which I could not confirm in this decompile.

### M05: The one method documented as "fails atomically" to prevent double-booking has no actual atomicity guarantee

File: `Common.DAO.Impl/Common/DAO/Impl/Appointments/BaseAppointmentDAO.cs → CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked`.

The module file (CW-M05-001) describes this as the variant that "fails atomically if any of them already has a
conflicting appointment." Reading the actual SQL: it is a single batch of `IF NOT EXISTS(<overlap check>) BEGIN INSERT
... SET @appointmentid=SCOPE_IDENTITY() END ELSE SET @appointmentid=0`, executed with no `BEGIN TRAN`/`COMMIT`, no
`WITH (HOLDLOCK, UPDLOCK)`/`SERIALIZABLE` hint on the `IF NOT EXISTS` subquery, and no backing unique constraint in the
schema. Under SQL Server's default READ COMMITTED isolation, a plain `SELECT` inside an `IF NOT EXISTS` does not hold
a lock through to the subsequent `INSERT` — this is the textbook unsafe "check-then-insert" race in T-SQL. Two
concurrent calls for overlapping windows involving the same person can both evaluate the `NOT EXISTS` check as true
before either commits, and both insert a conflicting appointment.

This is not a theoretical, unreached corner: a repo-wide trace of every caller of
`CreateAppointmentEnsureUsersNotDoubleBooked`/`CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked` found exactly
two call sites, both live, high-concurrency, self-service paths — `AppointmentBookingStudentManager.TryToBookStudentAppointment`
(CW-M05-046, the student online booking engine, which explicitly tries multiple candidate staff on the same slot "until
one passes the staff-double-booking check") and `TutorManager.CreateAppointmentEnsureUsersNotDoubleBooked` (M13
tutoring self-booking). Concrete failure scenario: two students (or a student and a staff member) submit overlapping
booking requests for the same staff/tutor at nearly the same instant; both requests' `IF NOT EXISTS` checks run before
either `INSERT` commits, both succeed, and the staff/tutor ends up double-booked — exactly the outcome this method's
name promises can't happen.

VERIFIED (read the exact T-SQL text directly; no isolation hint, transaction wrapper, or unique constraint backs the
check) — how often two requests land close enough in time to actually collide in production is unobservable from code
alone.

### M05: `DbTransaction`/`runInTransaction` parameters are decorative — no multi-step appointment write is actually
atomic

Files: `Common.DAO.Impl/Common/DAO/Impl/Appointments/BaseAppointmentDAO.cs` (all methods) and
`Common.Core/TechnoPro/Common/Core/Appointments/AppointmentAttendeeManager.cs` (the `runInTransaction` parameter on
every write method).

Every write method on `BaseAppointmentDAO` (`DeleteMemo`, `DeleteCancelledReason`, `DeleteIcons`, `DeleteAttendees`,
`DeleteAppointmentWorkshopInfo`, `DeleteTestExamInfo`, `DeleteAppData`, `DeleteMainAppointment`,
`CreateBaseBasicAppointment`, `CreateBaseExtendedAppointment`, `CreateBaseExtendedAppointmentExtendedParts`,
`UpdateBaseBasicAppointment`, `UpdateBaseExtendedAppointment`, `InsertOrUpdateAppointmentMemo`,
`InsertOrUpdateAppointmentRoom`, etc.) accepts a `DbTransaction transaction = null` parameter, and
`DeleteAppointment(int, DbTransaction)` threads that parameter through 8 sequential sub-calls as if the whole cascade
were transactional. It is not: every one of these methods calls the plain
`DatabaseManager.ExecuteNonQuery(sql, parameters)` overload, never the transaction-aware
`ExecuteNonQueryTransaction(sql, transaction, parameters)` overload that `Databases/DatabaseLayer.cs` actually provides
— so the `transaction` argument is accepted and silently discarded at every call site in this class. A repo-wide check
confirms this isn't just an oversight at the call site: there are **zero calls to `BeginTransaction()` anywhere** in
M05's `Common.Core` or `Common.DAO.Impl` folders, so no caller in this module ever even has a real `DbTransaction`
object to pass in the first place. (`AppointmentAttendeeManager`'s parallel `runInTransaction` boolean doesn't open a
real transaction either — regardless of its value, the DAO call beneath it is always passed a literal `null`
transaction; the flag only toggles whether the audit pre/post-log calls happen inline.)

Concrete failure scenario: `DeleteAppointment` runs 8 independently auto-committed `DELETE`s (memo, cancelled-reason,
icons, attendees, workshop-link, test/exam info, archived dynamic-form data, then the `appointments` row itself) with
no try/catch anywhere in the chain. A transient SQL error (timeout, deadlock, dropped connection) between any two steps
leaves a partially-deleted, orphaned appointment — e.g. attendees/memo/icons already gone but the `appointments` row
(and its `appointmentworkshops`/`appointmentcourses` links) still present, a "ghost" booking with nobody on it that
still occupies its calendar slot. Symmetrically, `CreateBaseExtendedAppointment` commits its `INSERT INTO appointments`
immediately (via `SCOPE_IDENTITY()`), then `CreateBaseExtendedAppointmentExtendedParts` inserts the memo/cancel-info/
attendees/room as further, separately-committed statements — a failure partway through leaves a live appointment row
with zero attendees: for a self-service booking, a slot that looks booked (and blocks everyone else) but actually has
no one on it.

VERIFIED (read `BaseAppointmentDAO.cs` in full, confirmed the `Databases/DatabaseLayer.cs` method set includes a
distinctly-named transaction-aware overload that is never called, and confirmed zero `BeginTransaction` calls anywhere
in this module's Core/DAO folders) — note the identical dead-parameter pattern recurs in M08's
`TestBookingDAO.CreateTestExamInfo(..., DbTransaction transaction = null)`, suggesting this is a wider cross-module
convention-without-substance, not a one-off.

### M05: A failed waitlist-promotion transaction is silently treated as a success, leaking the waitlisted student's
form data onto the wrong record

File: `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/appt/user_TutorSchedule_MyUpcomingAppts.cs → AppsControl1_AppointmentCancelled`.

This deepens the already-documented "waitlist skip always records an empty rejection reason" bug (Part 2 above) by
tracing the *success* path of the same method, not just the skip path. When a waitlisted candidate passes the
eligibility re-check (`flag2` true), the method opens a real transaction (`clockWork.BeginDbTransaction()`), runs the
delete-old-attendee + insert-new-attendee swap inside it via `ExecuteNonQueryTransaction`, and either commits or
rolls back in a bare `catch { RollbackDbTransaction(dbTransaction); }` with **no logging and no re-throw**. Critically,
execution does not stop, return, or check success after that `try`/`catch` block: regardless of whether the swap
committed or silently rolled back, the method unconditionally proceeds to (1) copy the candidate's `*wl` shadow-table
dynamic-form answers (`maininfowl`/`otherinfowl`/`datetimeinfowl`/`imageinfowl`) into the live per-appointment `*pa`
tables under that candidate's person id and the appointment id, (2) permanently delete their `waitinglist` row, and
(3) `break` out of the loop, ending promotion attempts for that appointment entirely.

Concrete failure scenario: the attendee-swap transaction fails for any reason (deadlock, constraint violation,
connection blip) — a realistic possibility precisely because this code path runs concurrently with other calendar
writes. The candidate was never actually added as an attendee (the insert rolled back), yet the system still copies
their personal dynamic-form answers into the appointment's live data tables as if they were attending, deletes their
waitlist entry so they can never be reconsidered, and stops processing the rest of the waitlist — leaving the vacated
slot with no attendee at all while the waitlist for that slot is incorrectly treated as exhausted, and leaving orphaned
per-appointment dynamic-form data attributed to a student who isn't actually on the appointment.

VERIFIED (read the full method; the absence of any `return`/`continue`/success check between the `catch` block and the
subsequent data-copy/delete/`break` is unambiguous in the decompiled control flow).

### M06: `CreateAvailability` (the singular, non-batch v2 create path) has the identical silent-overlap defect as
`CreateAvailabilities`

File: `Common.DAO.Impl/Common/DAO/Impl/AppointmentsList/ListAppointmentDAO.cs → CreateAvailability(int, DateTime, DateTime, int, string)`
(line 264), compared against the already-documented `→ CreateAvailabilities(List<Availability2Item>)` (line 412).

Both methods execute byte-for-byte the same
`INSERT INTO Availability2Items (...) SELECT ... WHERE NOT EXISTS(SELECT availability2itemid FROM availability2items
WHERE personid=@pid AND NOT ( enddatetime <= @startdatetime OR startdatetime >= @enddatetime))` text. The module file's
existing finding cites only the batch form (`CreateAvailabilities`); the singular `CreateAvailability` sibling carries
the exact same silent-no-op-on-overlap defect and was not previously called out by name.

Concrete failure scenario: identical to the already-documented one, just through whichever caller uses the singular
form instead of the batch form — a proposed block that overlaps an existing one for the same person is silently never
inserted, with the method returning whatever `SCOPE_IDENTITY()` happens to be (cast to `int` from the single-row result
set, which can itself throw if the `WHERE NOT EXISTS` produced zero rows and the result set is empty, depending on how
`DatabaseManager.ExecuteQuery` handles an empty `DataTable`).

VERIFIED (read both method bodies directly; the SQL text is identical).

### M06: `UpdateAvailability` has no overlap protection at all — not even the existing silent one

File: `Common.DAO.Impl/Common/DAO/Impl/AppointmentsList/ListAppointmentDAO.cs → UpdateAvailability(List<Availability2Item>)`
(line 432).

Unlike `CreateAvailability`/`CreateAvailabilities`, which at least attempt (silently) to block an overlapping insert,
`UpdateAvailability`'s SQL is a bare `UPDATE availability2items SET colourargb=@colourargb,note=@note,
startdatetime=@startdatetime,enddatetime=@enddatetime WHERE availability2itemid=@id` — no overlap check of any kind
against that person's other blocks.

Concrete failure scenario: a staff user edits an existing v2 block's start/end time (e.g., dragging it on a scheduling
grid) to a window that now overlaps a different block already on their calendar; the edit succeeds unconditionally,
producing two overlapping "available" blocks for the same person where the create path would have at least (silently)
refused one of them. This means the already-known "silent overlap guard" pain point actually understates the gap: the
create path has a (broken) guard, but the edit path has none whatsoever.

VERIFIED (read the method body directly; no `WHERE NOT EXISTS`, no pre-update overlap `SELECT`, no application-level
check before the `UPDATE`).

### M07: The raw-SQL student booking INSERT uses `@@identity`, and the surrounding idempotency guard makes the wrong
case the common one

File: `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/workshop2/user_workshop2_workshopbook.cs → user_workshop2_workshopbook.btn_submit_Click`
(line 84).

```
INSERT INTO attendees (appointmentid,personid)
    SELECT @appid,@pid
        WHERE NOT EXISTS(SELECT attendeeid FROM attendees WHERE appointmentid=@appid AND personid=@pid)
; SELECT attendeeid,appointmentid FROM attendees WHERE attendeeid=@@identity
```

This is the same unsafe-identity-retrieval pattern already centrally flagged for `UnivDataAccessDAO.FillReturnIdentity`
(`@@identity` instead of `SCOPE_IDENTITY()`), independently reintroduced here in the live student-facing workshop
booking page. It is made materially worse by the surrounding `WHERE NOT EXISTS` guard, whose entire purpose is to make
a repeat submission a safe no-op: when a student who is *already* booked re-submits (double-click, browser
back-and-resubmit, or simply revisiting the booking URL after already being registered — not a rare edge case for a
public-facing booking form), the `INSERT` legitimately inserts zero rows, so `@@identity` is left holding whatever that
pooled connection's last unrelated identity-producing statement produced (a stray value from a different request that
happens to reuse the same connection out of the pool, or `NULL` if none yet) rather than the existing attendee's row.
The subsequent `SELECT ... WHERE attendeeid=@@identity` then returns either no rows, or — on a busy, heavily
connection-pooled site — a completely unrelated attendee/appointment row. That result feeds directly into the
`?appid=...` query string on the post-booking redirect to `myupcomingappts.aspx`.

Concrete failure scenario: a student double-clicks "Book" (or re-visits the booking link after already booking); the
confirmation redirect either drops the appointment id from its query string or, on a connection reused from a
different concurrent request, points at a stray/unrelated appointment id. The booking confirmation **email** itself is
unaffected (it is built from the original `appId`/`studentPid` method parameters, not from this query), so the blast
radius is the post-booking redirect/display, not data corruption or a wrong email recipient.

VERIFIED (read the exact SQL text and surrounding control flow directly) for the `@@identity`-is-the-wrong-mechanism
defect; UNVERIFIED for how often the "stray row from a different request" sub-case (vs. the harmless "no rows found"
sub-case) actually fires in production, since that depends on connection-pool reuse timing I cannot observe from code.

### M07: The workshop listing query's `isavailable` column is inverted relative to its own name and to the adjacent,
correctly-computed `AvailableSpots` column

File: `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/workshop2/user_workshop2_workshops.cs → user_workshop2_workshops.RadGrid1_NeedDataSource`
(the SQL text at line 108).

The same `SELECT` that computes the already-documented `AvailableSpots` (`CASE WHEN aw.maxattendees > 0 THEN
(aw.maxattendees - COUNT(att.attendeeid)) ELSE NULL END`, correctly getting smaller as the session fills) also computes
a second, previously-undocumented capacity signal in the same row:

```
CASE WHEN COUNT(att.attendeeid) - aw.maxattendees > 0 THEN '1'
ELSE '0'
END AS isavailable
```

This is backwards from what the column name says: `isavailable` is `'1'` only when the session is *already over*
capacity (attendee count exceeds `maxattendees`), and `'0'` in every other case — including when the session has
plenty of open seats. The neighbouring `AvailableSpots` expression in the very same query gets the sign right; this
one does not.

Concrete failure scenario: `isavailable` is not read anywhere in this `.cs` file's own `RadGrid1_NeedDataSource`/
`WorkshopItemWrapper`-building code (only `AvailableSpots`, `duration`, `appointmentid`, and `alreadybookedappid` are
read from the `DataTable` in C#), so if it is consumed at all it would have to be via a direct markup-level data
binding expression in the corresponding `.aspx` file — which, per this project's own stated limitation, is not part of
this decompile and so cannot be confirmed either way. If it *is* bound anywhere (e.g., to a "Full" badge or to disable
a booking link independently of the `AvailableSpots <= 0` check the module file already documents), it would show
sessions as "available" exactly when they are full or under capacity, and as "not available" only once they are
already oversold — the opposite of the intended meaning.

VERIFIED for the SQL logic itself (the arithmetic is unambiguous on direct reading); UNVERIFIED for whether this
column is actually consumed anywhere, since the `.aspx` markup that would confirm or refute a live symptom is outside
this decompile.

### M08: No conflict re-validation exists between the auto-booker's room/time search and the actual booking commit —
the accommodated-room-booking engine can double-book a room

Files: `Common.Core/TechnoPro/Common/Core/AppointmentsTestBooking/AutoTestBookingManager.cs → AutoBookTestOrExam` /
`→ AutoBookTestOrExamPreview`, `Common.Core/TechnoPro/Common/Core/AppointmentsTestBooking/TestBookingManager.cs →
CreateTest`, `Common.DAO.Impl/Common/DAO/Impl/Appointments/BaseAppointmentDAO.cs → CreateBaseExtendedAppointment`.

`AutoBookTestOrExam` first calls `AutoBookTestOrExamPreview`, which runs the full, sophisticated
`AutoBooker2Manager.TryToBookTest`/`TryToFindBooking` search (room scoring, asset matching, special-accommodation
rules, same-day-same-course and holiday short-circuits — all documented in the module file's Business rules 1–18) to
find a candidate room and time. That search is **entirely read-only** — it loads room availability and existing
appointments but writes nothing. Only *after* the preview returns a successful candidate does `AutoBookTestOrExam`
build a `TestForEdit2` (with `Room = autoBookTestExamResult.PotentialRoom` and the found start/end time) and call
`TestBookingManager.CreateTest`, which in turn calls the plain, **unguarded**
`BaseAppointmentDAO.CreateBaseExtendedAppointment` — confirmed by direct reading to be a straight
`INSERT INTO appointments ... SET @appointmentid=SCOPE_IDENTITY()` with no `WHERE NOT EXISTS`, no overlap check, and no
re-validation that the chosen room is still free at the chosen time. (Contrast with M05's `CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked`,
documented elsewhere in this report as itself racy — M08's commit path doesn't even have *that* weak a guard. The room
is then simply attached to the new appointment as an "attendee" via `InsertOrUpdateAppointmentRoom`, which only checks
whether the room is already attached to *this* appointment id, not whether it is booked on any *other* overlapping
appointment.)

Concrete failure scenario: two auto-booking requests run close together in time — either two different students whose
searches both land on the same scarce accessible/quiet exam room during a busy midterm or finals period, or a retry/
double-submit of the same request — and both `AutoBookTestOrExamPreview` calls see the room as free (since neither has
committed an appointment yet) and are both offered that room+slot. Both then proceed to `CreateTest`, and
`CreateBaseExtendedAppointment` happily inserts two separate, independently-committed `appointments` rows, each
occupying the same physical room for an overlapping window — two students double-booked into what should be a single-
occupant accommodated test room, discovered only when someone actually shows up. This directly undermines the one
guarantee this entire subsystem exists to provide, and — because exam/testing rooms are a far scarcer, more contested
resource during peak weeks than workshop seats or a single staff member's calendar — is arguably the highest-impact
booking-race finding of this whole pass.

VERIFIED (traced the full call chain from `AutoBookTestOrExam` down to the literal `INSERT` text in
`BaseAppointmentDAO.CreateBaseExtendedAppointment`; confirmed no lock, transaction-isolation hint, unique constraint,
or re-validation exists anywhere between the search and the commit) — whether this has actually produced an observed
double-booking in production depends on real concurrent load I cannot observe from code alone.
