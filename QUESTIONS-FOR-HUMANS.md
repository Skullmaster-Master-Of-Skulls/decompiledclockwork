# Questions for Humans

This is the list of things about Clockwork that nobody could answer just by reading the code. While
rebuilding a functional picture of the system from its decompiled source, every module turned up things
that only a person — someone at UVic who uses or administers the system, or someone at TechnoPro who
built it — can actually answer: whether a screen is still used, whether an odd-looking behavior is
deliberate, what happened to a feature that's fully built but has zero data behind it.

**181 questions in total**, grouped the same way as the rest of this project: a short cross-cutting
section first, then one section per module. Nothing here requires reading code — if you know Clockwork
from the user or admin side, or from having worked on it at TechnoPro, you can answer most of these
directly.

## How to use the priority tags

Every question is tagged by how urgent it is to get an answer, **not** by how serious the underlying
issue would be if it turned out badly (that's a separate list, the bug register — not included here).
Work top to bottom:

- **`[BLOCKING]`** — answer these first. There are only 3. One of them (the very first question below)
  unlocks a large chunk of the rest of this list at once; the other two are tied to serious open
  questions about whether a real security/permissions gap is actually being hit in practice today.
- **`[HIGH]`** — directly decides whether a feature gets kept, rebuilt, or dropped, or is a live
  security/operational question with real current stakes. 29 of these.
- **`[MEDIUM]`** — worth knowing, shapes a detail or confirms a hunch, but nothing hinges on it. 59 of
  these.
- **`[LOW]`** — historical curiosity or a minor loose end. Answer these if you have time and enjoy
  solving small mysteries; nothing downstream is waiting on them. 89 of these.
- **`[RESOLVED]`** — already answered since this was first written (shown struck through, with the
  answer next to it). Kept in place rather than deleted so the history isn't lost. 1 of these so far.

**The 3 `[BLOCKING]` questions, to start with:**

1. **Cross-cutting #1** — is the old WinForms desktop staff client still installed and used? A huge
   number of other questions on this list reduce to "nobody can find a screen for this" — and in nearly
   every case, the missing screen would most plausibly live in that desktop client, which isn't part of
   what was decompiled. One answer here clears a lot of the rest of this list at once.
2. **M11 #6** — a permission check that controls who can see/edit a course (`InstructorAllowed`) has been
   silently disabled in the live system since October 8, 2026. Was that intentional, or is it a live bug
   that's been open for weeks?
3. **M18 #2** — the settings that are supposed to control who's allowed to author and run reports don't
   appear to be checked anywhere in the code. Reports actually get executed in production over 119,000
   times — so if nothing is really gating this, it's a live, currently-open door, not a theoretical one.

## Who should answer these

Two different audiences are mixed together below, and individual questions aren't labeled by audience
yet:

- **People who use or run Clockwork day to day** (accessibility-office staff, IT/admin at UVic) can
  answer most of these — anything about whether a feature is actually used, how something is handled in
  practice, or institutional history.
- **Whoever built or maintains the underlying code** (TechnoPro) is the better fit for questions about
  *why* the code behaves a certain way, or whether something is a deliberate design choice.

A handful of questions call out explicitly which of the two they think applies. If this list is going to
more than one person, it's worth a quick pass to split it by audience first.

Every question below traces back to a specific module or cross-cutting write-up — the section headers
(M01, M02, …) match the file names under `FeatureMap/modules/` and `FeatureMap/cross-cutting/` one-for-
one. The full version of this list, with exact file/line citations for every single item, is
[`FeatureMap/synthesis/needs-human-register.md`](FeatureMap/synthesis/needs-human-register.md) — go there
if you want to trace a specific question back to the exact evidence behind it.

---

## Cross-cutting / platform-wide

1. **[BLOCKING]** **Is the WinForms desktop staff client still installed and used today?** Its `.exe` host project is absent
   from this entire decompile, yet it is the only plausible home for every one of the following, each
   independently flagged as having no web UI caller anywhere: admin people/group/container management (M01,
   `IAdminPeople`/`IAdminGroup`); permissions/old-settings editing (M02); `Room`/`Seat` seating-chart management
   and `Availability2` block/marker editing (M06); workshop definition/session authoring, "Path A" (M07); staff
   exam-management grid screens (M08); alert-trigger panels, reminder pop-ups, staff instant messaging, and the
   personal task list (M09); notetaker/tutor application approval and roster management (M13); Alt-Format
   job/volunteer/vendor/publisher management, and day-to-day Inventory management despite Inventory having real,
   recently-modified live data (M14); veteran benefit counselor/administrator review screens (M15); the WinForms
   report-builder/parameter-editor stack (M18); `ClockWorkServerJob` administration (M20); and the
   `Setting`/`AppSetting` catalog editor, license import, and server-connection-info editor (M22). A single,
   direct answer ("yes, still installed," "no, replaced by X," or "no, and nobody uses these features any more")
   resolves a large fraction of this whole register at once. If the answer is "yes," confirm separately whether
   its host `.exe` project can be supplied for a future pass.
2. **[LOW]** **What is the actual WCF service-activation mechanism?** No `.svc` file, `ServiceHost` call, or
   `system.serviceModel` configuration was found anywhere in the decompile, despite ~170 WCF contracts
   demonstrably running in production.
3. **[MEDIUM]** **Does the REST client mode (`Common.Rest.ClientManager.Core`) have any real production consumer?** A full
   parallel REST transport exists alongside the WCF one; no confirmed caller was found project-wide. M22 raised
   the same question specifically for its own services (`WebSettingsRestClientManager`, etc.) — one answer likely
   resolves both.
4. **[MEDIUM]** **Is `Common.UI.Web.Interpreters` (an empty stub) genuinely unbuilt, or was an ASL/sign-language interpreting
   feature removed?** The data model has carried `eServiceProviderType.Interpreter`/`Real_time_captioner`/
   `Teamer`/`Coach`/`Custom1-5` since the oldest schema generation, across three successive service-provider
   rewrite generations, but no business logic, WCF operation, or UI screen for any of them was ever built. Does
   UVic currently offer this service through some mechanism entirely outside Clockwork?
5. **[LOW]** **Is the Hangfire bootstrap's exact configuration location recoverable, now that Phase 4 confirmed it runs
   somewhere outside this decompile?** Largely resolved as a "does it run" question (yes), but *where* it's
   configured remains outside what this review could trace. Low priority relative to the other cross-cutting
   items.

## M01 — People, accounts and identity

1. **[HIGH]** **No admin screen was found anywhere for people/group/container management.** See Cross-cutting #1. If the
   answer there is "no desktop client," this module needs a brand-new admin UI designed from scratch for
   username lookup and group/container CRUD+membership.
2. **[HIGH]** **Is any account lockout actually enforced for native ClockWork login?** `PasswordPolicy` fields exist with
   sensible defaults, but no counting/lockout logic was found for the path that actually authenticates native
   users, and the `userinfo` table itself has no column to persist a failed-attempt counter even if wired up.
3. **[MEDIUM]** **Where do password-reset/account-created notification emails live, if they exist at all?** No such email was
   found triggered from this module.
4. **[MEDIUM]** **Do the Veteran-group dashboard card types (`VetsApplicationStaffMyApplications` etc.) have real content, or
   are they placeholders?** Only one of several declared, enabled card types has a matching loader class — the
   others may error silently on every dashboard load, the same failure mode confirmed for M09's `Notifications`
   card.
5. **[HIGH]** **Which SSO mode(s) does UVic actually run today?** Nine provider types are supported, each with materially
   different security properties this review examined (plaintext fallback, LDAP STARTTLS cert bypass). Knowing
   which one(s) are actually enabled determines which specific security findings are live risks here, not
   academic ones.
6. **[HIGH]** **Is the WinForms desktop client still used** (see Cross-cutting #1), specifically for `MembershipManager`/
   `AuthTicket`/"login as" impersonation? This pass found the admin-role check for impersonation and
   password-reset is cached in-session for up to 2 days and never re-validated — if the client is still used,
   that's a live privilege-escalation-adjacent concern, not just an architecture note.
7. **[MEDIUM]** **Are `common`/`perstudentdata` genuinely dead code, a different database, or a renamed table pair?**
   `StudentCommonInfoManager.LoadStudentCommonInfo`/`LoadStudentByEmailAddress` query these names directly, but
   neither exists anywhere in the live schema under any name — calling either today would throw. If real,
   "load a student's common info" and "find a student by email" may have been broken for as long as this
   database has existed in its current form.
8. **[LOW]** **Is the `FK_People_NotetakeeInfo` foreign key (pointing the wrong direction, `People`→`NotetakeeInfo`)
   actually enforced, or a schema artifact?** As exported it would require every `People` row to have a matching
   `NotetakeeInfo` row, which is empty — almost certainly unenforced, not independently confirmed with a DBA.

## M02 — Permissions and user settings

1. **[HIGH]** **Is the WinForms desktop admin tool still used to manage permissions/old-settings** (see Cross-cutting #1),
   and if not, how are they actually changed today?
2. **[MEDIUM]** **Is the overlap between `eSettingCode`'s `System` group and M22's `AppSetting` catalog safe to collapse, or
   does it carry intentional per-tenant-vs-global distinctions?** Has any site ever configured these two
   mechanisms to hold *different* values for the same concept?
3. **[LOW]** **Was the fully-built, entirely-unused "next-generation" settings model
   (`UserSetting`/`LookupUserSetting`/etc.) an abandoned in-flight rewrite worth mining for design intent, or
   just forgotten scaffolding?**
4. **[MEDIUM]** **What settings does `ServerExecutingContext` actually read at server bootstrap?** Not traced line-by-line;
   affects what a rebuild's own bootstrap sequence needs to replicate.
5. **[MEDIUM]** **Is the legacy bitmask `AppPermissionsManager` ("view others' schedule" cache) still meaningfully used
   alongside the primary permission system, or fully superseded?**
6. **[LOW]** **Does `Groups` actually contain a literal `GroupID=-1` "everyone" row, or is the FK from
   `PermissionsGroups`/`SettingsGroups.groupID` disabled/untrusted for those rows?** Row-level data wasn't
   exported to confirm either way.

## M03 — Intake, cases and student files

1. **[HIGH]** **Where does staff actually process the pending-intake queue?** The relevant operations are fully implemented
   server-side with no caller found anywhere; two Reports-engine functions exist that could drive this instead
   of a dedicated screen, and `people_intake`'s newest row is over four years stale — the public intake pipeline
   may have simply stopped receiving submissions. A direct answer determines whether this is a screen to design,
   a report-action to replicate, or a dead workflow.
2. **[MEDIUM]** **Is staff ever notified that a new intake submission is waiting?** Distinct from #1 — no push notification
   of any kind was found for a new `people_intake` row.
3. **[HIGH]** **Where does staff review the student-files upload queue?** Same code-level gap as #1; the backing
   stored-procedure pair is never called by any decompiled code, and the flag table the queue is keyed from has
   exactly one row in its entire history.
4. **[MEDIUM]** **Is the `ICases` WCF stack consumed by anything at all, given the real Case UI is a WinForms dialog that
   bypasses it entirely?**
5. **[LOW]** **Is "Action Plan" dead because it was never used, or because historical data was purged before this
   export?** Now confirmed dead in data as well as code (0 rows) — worth knowing *why* there's no history, since
   "never used" vs. "purged" has different migration implications.
6. **[LOW]** **Should the confidentiality-agreement signing gate be module-generic as the code allows, or is Alternate
   Format the only module that should ever require it?** Zero students have ever actually signed one through
   this mechanism — does Alt-Format even require this today in practice?
7. **[HIGH]** **What is a "Case" actually used for at UVic, and should the feature be rebuilt at all?** Only 3 cases exist
   live, with zero people ever attached to any of them — strongly suggesting the feature was never adopted
   despite being built twice over.
8. **[MEDIUM]** **How is staff drop-list ("caseload") bulk reassignment actually invoked?** No UI consumer was found; this
   pass additionally found the write has no validation of the new staff id and no audit trail, raising the
   stakes on knowing whether this is a desktop-only tool, a one-off script, or genuinely unused.
9. **[LOW]** **Is any job expected to purge stale pending-intake rows or old closed student-file items?** No such job was
   found anywhere; 2,657 `people_intake` rows accumulate with no purge mechanism in evidence.
10. **[MEDIUM]** **Which Required Session Form rule(s) are configured and enabled at UVic, and is
    `DontAllowAppointmentBooking` actually set on any of them?** Determines whether this gate is a real booking
    blocker or just an advisory nudge.

## M04 — Accommodations and requests

1. **[HIGH]** **How do staff actually approve/deny a self-registered accommodation request today?** No UI caller was found
   for the approve/deny/worklist operations; 57,904 live requests exist, almost certainly mostly through
   auto-approval, but whatever fraction *did* go through manual review was never recorded as to who approved it.
   If a UI caller exists outside this decompile, what protects it matters before a rebuild designs its own
   approval workflow.
2. **[LOW]** **Does any retry mechanism exist for requests stuck on a missing instructor email?** The retry path is fully
   implemented but has no caller of any kind — confirm whether stuck requests are ever revisited or remain parked
   indefinitely.
3. **[LOW]** **What is `Areas/ExternalAccess/ExtAccommodationSingleLetterController` actually for?** One empty action, no
   business logic found.
4. **[LOW]** **Is the combined status value `PendingWaitingForStaff | PendingWaitingForStudent` ever actually written to
   the database?** The one place that branches on it treats it the same as an invalid value — may never be
   exercised in practice.
5. **[MEDIUM]** **Are the per-value "Approved" flag and per-request "Status==Approved" flag kept in sync by anything, or is
   this a known, tolerated gap?**
6. **[MEDIUM]** **Why does `StudentCourseAccommodationModificationRequestItem` have 0 rows despite its parent table having
   57,904?** Is "correct as-is" simply the dominant real path, is the recording code broken, or do change details
   bypass this table via free text? Changes whether this table needs to exist in a rebuild at all.
7. **[LOW]** **What is the `Flavour` column on the four `*InfoAccommodationPS` tables for?** Present on every row, not
   surfaced anywhere, not traced to any read/write.
8. **[HIGH]** **Does the one-way sync into the `cal_acoms` schema (a known pre-existing institutional pain point) still
   run?** All 6 tables have zero rows and zero code/live-SQL references anywhere — contradicts the "currently
   running" framing. Ask staff directly whether it still runs, runs elsewhere, or was decommissioned.
9. **[MEDIUM]** **Was `AccommodationsRooms` meant to restrict which rooms a room-limited accommodation can be used in?** A
   real, FK-backed, zero-usage table — was room-level restriction ever configured through a tool outside this
   decompile, or was this never-built scaffolding?

## M05 — Appointments core

1. **[MEDIUM]** **When/how is the fast-load cache's write side actually triggered?** No contract, job registration, or other
   call site was found for the refresh half, even though the cache tables hold real data — it clearly runs
   *somehow*, and the read path's correctness depends on knowing the cadence.
2. **[LOW]** **What do `avfeed.cs`/`user_appt_bookList.cs` actually do?** Found but not opened in the same depth as the
   rest of the booking flow.
3. **[LOW]** **Is there a dedicated "log a point of contact" staff screen anywhere?** No page/control creates one outside
   the general appointment-edit surface or a drag-an-email flow.
4. **[MEDIUM]** **Are the staff-side and student-side appointment cutoffs meant to track each other?** They're two separate
   settings with nothing keying them together — is drift a known, accepted behaviour, or a misconfiguration risk
   worth closing?
5. **[MEDIUM]** **Has the `CheckValidDateTime` rule's wrong-phase bug (BUG-M05-002) ever caused an observed symptom?**
   Currently harmless only by phase-ordering luck — has a settings change ever reordered the phases in a way that
   made this bite?
6. **[MEDIUM]** **Was the general appointment waitlist ever turned on anywhere?** Fully built end-to-end, 0 live rows — was
   this deliberately never adopted, or simply forgotten? Determines whether a rebuild carries it forward as
   wanted-but-dormant or drops it.
7. **[LOW]** **Was `AppointmentVirtualMeetings` (Zoom/Teams-shaped) ever wired up outside this decompile?** Fully modelled,
   0 live rows, no business logic anywhere reads/writes it — did a newer TechnoPro release (not in this
   codebase) activate it?

## M06 — Availability, rooms and resources

1. **[LOW]** **Does a desktop client that edits v2 (`Availability2*`) blocks/markers actually exist and get used?** See
   Cross-cutting #1; the practical "is it used" question is settled (0 live rows), but whether a capable client
   exists at all still matters for scoping.
2. **[HIGH]** **Is the `Room`/`Seat`/`SeatCollection` seating-chart stack used by anyone, anywhere?** A full 6-layer vertical
   slice with zero confirmed callers and 0 live rows in `Seat`/`SeatGroup`. Is exam-room seating handled through
   this, through some mechanism entirely outside this decompile, or never adopted? See Cross-cutting #1.
3. **[MEDIUM]** **Does CRUD for `AvailabilityGroup` or `SeatGroup` exist anywhere outside this decompile?** `AvailabilityGroup`
   has 26 live rows but no create/update/delete path found anywhere — how did they get there?
4. **[LOW]** **Is `Availability2Item.IsAvailable` ever meant to be `false`?** Every write sets it `true`; nothing reads it
   as a filter (confirmed again directly, see BUG-M06-005/the new-findings cross-check). Vestigial, or does
   something un-found flip it?
5. **[LOW]** **Is `FixAvailabilityAppointmentMappings` ever actually invoked on a schedule?** A real repair tool exposed
   only as an on-demand WCF operation; no Hangfire job calls it.
6. **[LOW]** **What is `AvailabilityGroup.Pattern` for?** Round-trips through every layer with no consumer anywhere reading
   it.
7. **[MEDIUM]** **Are `SeatAsset`/`SeatAssetAccommodation` (M06) the same physical equipment M14's `InventoryProduct` tracks,
   or genuinely separate catalogues?** No code link found either way — a business/data-model question, not a
   code question.

## M07 — Workshops

1. **[MEDIUM]** **Which desktop-client screen(s) actually drive workshop definitions/sessions (Path A)?** See Cross-cutting
   #1.
2. **[MEDIUM]** **Is `user/workshop2` (Path B) still the live, in-use student booking surface at this institution?** Hardcoded
   "Writing & Learning Centre"/OCAD-specific text in `Message.aspx` strongly suggests shared TechnoPro boilerplate
   rather than UVic-specific code; usage is confirmed heavy overall (28,158 session-link rows) but row counts
   can't show which surface (this one, the desktop client, or both) students/staff actually touch.
3. **[MEDIUM]** **Are the three unreachable workshop pages (attendance/apply/post-session) a deliberate pull or a
   regression?** All three are fully implemented but 100% unreachable due to a one-line redirect bug — if wanted,
   they need rebuilding from spec since the "live" version never runs.
4. **[MEDIUM]** **Does any permission check for `AddWorkshop`/`DeleteWorkshop` happen outside the traced code?** Catalog
   entries exist but no enforcement was found in any manager/DAO — decorative, or enforced via a desktop client's
   UI visibility only?
5. **[LOW]** **Is the workshop `Fee` field used for real billing anywhere, or fully vestigial?** No connection to
   `Invoicing` found, and the dedicated payment-tracking table holds 0 rows — has any institution ever actually
   collected a workshop fee through this system?
6. **[HIGH]** **Is workshop capacity enforcement/the waitlist a known gap, and is a waitlist wanted for the rebuild?** Code
   confirms capacity is never enforced and waitlist columns are unused (two separate half-built waitlist
   concepts exist); has staff/students ever actually hit an over-capacity session?
7. **[LOW]** **Was the `Workshops_purpose`/`Workshops_target` tagging feature ever used by tooling outside this
   decompile?** Zero C# references, 0 rows in all four related tables — is categorizing workshops by
   purpose/audience a capability staff actually want?

## M08 — Test/exam booking and proctoring

1. **[HIGH]** **Where are the staff exam-management grid screens actually presented, given their backing stored procedures
   don't exist live?** A live production bug (BUG-M08-001) if anyone has tried to open them; no UI consumer was
   found anywhere either. Is this reached by a desktop client (see Cross-cutting #1), a BI tool outside the
   application tier, or simply dead? Each implies a different rebuild action.
2. **[LOW]** **Who actually calls the legacy-algorithm WCF operations (`FindPotentialBookings`/`FindPotentialBookingsExplicit`)?**
   A second, independent entry point into the legacy booking algorithm with no caller found in the web tier.
3. **[LOW]** **Who actually sends the `EmailCoordinator` special-accommodation body the booking engine builds?** The
   engine constructs the email text but doesn't transmit it itself.
4. **[LOW]** **What actually triggers the instructor exam-update notification settings?** Setting keys exist with no send
   call site traced.
5. **[LOW]** **What scheduled job, if any, consumes the exam-file cleanup candidate lists?** Candidate-identifying methods
   exist with no caller under the jobs engine.
6. **[HIGH]** **Is `TESTBOOKING_UseOldPotentialRoomAlgorithm` on or off at this institution, and why?** Determines which of
   the two fully-implemented auto-booking engines (and which engine's bugs, including BUG-M08-010) actually
   matter here.
7. **[LOW]** **Does the exam-upload screen actually use a `RadAsyncUpload` control?** Only inferrable from markup-adjacent
   evidence outside this decompile.
8. **[MEDIUM]** **Who/what consumes `sp_Instructor_LoadExamsWithStudentsOnUpcomingDate`?** A ready-made staff worklist report
   with zero C# callers anywhere — most likely consumed directly by an external report/BI tool; if so, a rebuild
   needs to preserve it as a real integration point.
9. **[LOW]** **Are `ExamSitting`/`ExamRequest` (both 0 rows) genuinely unused, or handled through another mechanism
   entirely** (free-text notes, a spreadsheet outside Clockwork)? Candidates for simplification/removal if so.

## M09 — Reminders, notifications and alerts

1. **[MEDIUM]** **Is any part of this module visible in the desktop client today?** See Cross-cutting #1. The live DB shows
   real, if small and historically-frozen (2017-07-07), usage for `Tasks`/`TaskNotes`/`TaskClients` and 2 rows of
   `Messaging_AttachmentDropBox` — so "all four sub-domains are simply dead" is not a safe assumption.
2. **[HIGH]** **Where, if anywhere, does a server-side implementation of `IMessaging` actually live** — a separate
   undecompiled process, or was it never finished? Confirmed (BUG-M09-010) that zero server implementation exists
   in what was decompiled; this is the transport underneath DropBox messaging, reminder-push delivery,
   calendar-refresh broadcasts, and the multi-access-collision warning — if genuinely missing, all are currently
   inert, not merely unused.
3. **[HIGH]** **Does the institution actually use the generic `ClockWorkServerEmailReminderJob` (Hangfire) to send
   appointment-reminder emails, and against which Report + Email Template?** More plausible than the
   zero-row `AppointmentReminder` table as the real reminder-delivery mechanism; confirming which report/template
   it's pointed at (if any) requires joining live job/report/template data this pass didn't do.
4. **[LOW]** **Was the in-app `Notifications` concept (instructor LOA/exam-copy alerts) ever actually implemented in an
   earlier version, or dropped before being built?** No matching table exists anywhere in the live schema either.
5. **[LOW]** **What is the intended UI affordance of `DropBox_IM.RequiredResponse`/`RequiredReceivingConfirmation`?** Real,
   live columns with no consuming UI found in this decompile.
6. **[LOW]** **Does the 2-rows-vs-0-rows split between `Messaging_AttachmentDropBox` and `Messaging_IMDropBox` match
   staff's memory of how DropBox was actually used** (attachments only, never plain chat)? The single strongest
   piece of concrete usage evidence found for this module.
7. **[HIGH]** **Does every logged-in user's dashboard load actually silently error today because `CardLoaderNotifications`
   doesn't exist?** `eCardType.Notifications` is enabled for every core group; the loader class it reflects for
   doesn't exist anywhere. Worth a quick production-log check rather than more code tracing.

## M10 — Calendar sync

1. **[HIGH]** **What happened on 2020-09-29, and is the sync mechanism recoverable, or does it need rebuilding from
   scratch?** Confirmed the Outlook/Exchange sync ran for years then went dormant on that exact date (83,236
   mapping rows all max out there); *why* (credential/certificate expiry, an Exchange migration, a decommissioned
   server) isn't recoverable from code, since no trigger mechanism exists anywhere in the traced code.
2. **[MEDIUM]** **Who currently holds the shared Exchange delegate account's credentials and the Google service-account key
   file, and is `ClockWorkUsersToSync` actually maintained by anyone?** Could have been set up once and left
   running (or silently broken) with no admin UI currently pointed at it.
3. **[HIGH]** **Does the institution actually use Exchange, Google, both, or neither for staff mailboxes today?** Determines
   whether the entirely-dead `GoogleSync` code and the permanently "Outlook"-named schema are vestigial, or Google
   support was simply never finished being adopted.
4. **[LOW]** **Is the `ConnectToExchangeServer` ("local Outlook instance") setting a genuinely offered alternative anyone
   uses, or leftover from an older on-premise design?** No code path for this mode was found anywhere.
5. **[LOW]** **Was a self-service "connect your own calendar" experience ever planned?** The entity naming suggests this
   might have preceded the current admin-provisioned-only model.
6. **[MEDIUM]** **What product/process actually owns the January-2025 `CalendarSync_ExternalAppointmentInfo`/`Attendees`
   tables and their cleanup procedures, and is it live?** A structurally separate, newer object family with no
   C# caller anywhere and no mention in the vendor's own update-script bundle; 0 rows at export time is
   consistent with either idle staging or never-activated infrastructure.

## M11 — Courses, terms and registrations

1. **[LOW]** **What is `LookupInstructor.Percentage` actually for** (FTE share? payroll/teaching-load percentage)? No
   consumer found anywhere.
2. **[LOW]** **Is `lucoursealternatecontact.isactive` supposed to hide a deactivated contact, and where was that check
   meant to live?** Written on create/update but dropped by every read path; low stakes given the table has
   exactly 1 row ever.
3. **[MEDIUM]** **Is `eCourseUsageType.Unknown`/`.StudentAccommodationLetters` falling through to "no extension days"
   intentional, or a gap?**
4. **[LOW]** **Is Semester-scoped VA benefit periods an actual in-use feature, or planned-but-never-adopted?** The live
   `Semester` table has 0 rows — nothing has ever been written via any path.
5. **[LOW]** **Does the WinForms desktop client have its own course/term/registration screens beyond what's described
   here?** See Cross-cutting #1; not specifically searched for in the original pass.
6. **[BLOCKING]** **Is the `dbo.InstructorAllowed` bitmask disabling (live since 2026-10-08) an intentional product decision or
   an unnoticed regression — and is TechnoPro or local staff the right one to ask?** New evidence (BUG-M11-012)
   shows the vendor's own shipped update script already contains the disabled version — this shifts the question
   from "did our DBA do this" toward "did TechnoPro ship this, and does every customer get it." Also newly found:
   the structurally adjacent `ExamFileManager` check (M08/M11) never enforced the bitmask at all, suggesting a
   broader, longer-standing gap than just this one regression.
7. **[LOW]** **What is `LUCourseData.username`/`passwordhash` actually for** — dead legacy credential columns, or still
   meaningfully used by an untraced integration? Read-only/cosmetic use confirmed; no authentication path found.
8. **[LOW]** **Is `TermsLookup`/`sp_UpdateTermsLookupByTerm` still used by any external report or BI tool?** No C# consumer;
   its body hardcodes a literal `'2016-'`, reading as one-off 2016-era tooling unrelated to the live
   `AcademicTerm` mechanism.

## M12 — Instructor portal

1. **[MEDIUM]** **Is the legacy `userinstructor.password` self-service change-password page genuinely dead** now that its
   only read path is hard-disabled, **or is it a live bug locking instructors out of a feature they believe
   works?** The table has 1 live row; its `datelastloggedin` value would directly answer whether the page is used
   at all.
2. **[LOW]** **Where/how does staff actually set an alternate contact's `ePermissionForCourse` flags per course?** No
   writer UI was found inside M12; given the table has only 1 row ever created (2015), may be moot in practice.
3. **[LOW]** **Who actually consumes the three ranked candidate date/times an instructor submits in "final-exam request
   mode"?** No staff-side consumer found anywhere.
4. **[MEDIUM]** **Is the instructor portal actually used today, or do instructors interact with accommodations/exam logistics
   by email/paper instead?** Mixed signal: the alternate-contact delegate half looks unused (1 row ever), but
   core instructor-submitted exam data is heavily populated (130,721+53,128 rows) and `LuCourseInstructor` has
   35,466 rows — the core upload/acknowledgement workflow looks genuinely live even though this exact question
   can't be fully closed from data alone.
5. **[LOW]** **Is `icourse.aspx`/`iletter.aspx`'s older radio-button course-picker path still linked to from anywhere
   live, or orphaned markup with surviving code-behind?**
6. **[LOW]** **Is `dbo.courseemailcontact` (permission-bit-gated course email routing) actually consumed by anything?** No
   C# caller found.

## M13 — Service providers (notetakers, tutors, interpreters)

1. **[MEDIUM]** **Interpreter/captioning/other non-notetaking provider types were planned but never built — is there real
   institutional demand, and how is this handled today?** See Cross-cutting #4.
2. **[MEDIUM]** **Is provider-to-request matching actually performed manually by staff day to day?** Every propose/create-a-
   match method is an unimplemented stub on both generations; `ServiceProviderRequests` has 23 live rows, so
   assignments evidently happen somehow — by a human calling/emailing directly with no record in Clockwork, or a
   desktop screen (Cross-cutting #1)?
3. **[MEDIUM]** **No staff-facing screen for approving a new notetaker/tutor application or managing the roster was found
   anywhere.** See Cross-cutting #1.
4. **[LOW]** **Is the WinForms-era `ClockWorkAPI.ServiceProviders.*` tree actually exercised by the undecompiled desktop
   client** — specifically, does a "match a provider to a request" screen exist that calls the one coherent,
   zero-C#-caller stored procedure built for exactly this?
5. **[LOW]** **Is there any confirmed scheduler wiring for the lecture-note deletion-purge operations?** Moot today (0 live
   rows) but relevant the moment the feature is ever used.
6. **[LOW]** **Are `user/appt/TutorSchedule_*` and `user/test/TutorSchedule_MyUpcomingAppts2` an older/parallel tutoring-
   appointment area, not reconciled with the live `TutoringStudents`/`TutoringTutors`?**
7. **[LOW]** **Who owns the `common` table referenced by the legacy matching query?** Likely M01/M03, not confirmed.
8. **[MEDIUM]** **Does the 0-rows-despite-a-real-writer state of `serviceproviderrequestshistory` (BUG-M13-016) match staff's
   memory of whether students can actually cancel an assigned notetaker in practice?** The write path is now
   confirmed to be application code, not a trigger — only "has this ever actually been exercised" remains open.
9. **[HIGH]** **Does zero lecture notes ever uploaded/downloaded mean no institution using this database has ever had a
   notetaker upload notes *through Clockwork*** (as opposed to emailing them, or a different system)? Changes the
   rebuild-scope calculus for the whole upload/download/sample-notes machinery considerably if true.
10. **[MEDIUM]** **Is the Tutoring authorization-check inconsistency between two stored procedures (one checks the configured
    flag's value, the other only checks a row exists) actually reachable in practice** — would an explicitly
    unauthorized tutor really show up in search?
11. **[LOW]** **Is the light real-world usage of Notetaking/Tutoring because the program is genuinely small at this
    institution, or because it's underused/declining relative to potential demand?** Not answerable from code or
    schema alone.

## M14 — Alternative format and inventory

1. **[HIGH]** **Is there a staff screen for Alt-Format job/volunteer/vendor/publisher management anywhere outside this
   decompile?** See Cross-cutting #1. Every operation needed to run the conversion pipeline exists in code with
   zero confirmed caller, and the data confirms it (every Alt-Format table but one seeded lookup has 0 rows).
2. **[MEDIUM]** **Which external client actually manages Inventory day to day?** Largely resolved as "almost certainly a
   client outside this decompile, most likely the missing desktop host" (Cross-cutting #1) given real,
   recently-touched live data despite zero code-side UI callers across all three client modes — the residual
   question is *which* client, so a rebuild can scope a replacement rather than mistakenly treat Inventory as a
   removal candidate.
3. **[LOW]** **What are the actual live label values in the three admin-editable status lookup tables?** Row counts are
   known; the text labels aren't, and matter for confirming whether hardcoded strings elsewhere actually match.
4. **[MEDIUM]** **What sets `MediaRequestStatus.In_Progress`/`Ready_To_Pick_Up_or_Download`/`Delivered`?** No C# call site and
   none of the 36 traced stored procedures sets any of these — a staff screen not found, or direct DB edits only?
5. **[LOW]** **Who, if anyone, actually receives `InventoryV2_ReservationGroup.NotificationEmails` when `BeNotified=1`?**
   The storage location is confirmed; no sender code was found.
6. **[MEDIUM]** **Is `SETTING_AlternateFormat_EnableAlternateFormat` read anywhere as an actual hard gate?** No caller traced;
   if not read, the module is effectively always-on once a student clears the accommodation gate.
7. **[LOW]** **What does `INVENTORYSYSTEM_TempFilesPath` actually get used for?** Declared, no caller traced.
8. **[LOW]** **What is `AlternativeFormat.ContactInfo` actually for?** A generic contact shape with zero confirmed
   reader/writer.
9. **[HIGH]** **Is Alternative Format actually used at all, or has the portal simply never launched at this institution?**
   Every live table but the seeded status lookup is empty — changes whether a rebuild treats this as a live
   system with data to migrate or a reference implementation to adapt.
10. **[MEDIUM]** **Does anything actually enforce licensing where `AlternateFormatLicenseRequiredAttribute` hardcodes
    `return true` (BUG-M14-001)?** A genuine access-control gap as written, but a real, populated, generic
    per-product license mechanism also exists — was "Alternate Format" simply never registered as one of its
    product names (an omission) rather than a deliberate no-op?
11. **[MEDIUM]** **Were four specific image/download/attachment tables ever actually deployed to this database, or does the
    export simply predate them?** Bears on whether local thumbnail caching, download-audit logging, product
    images, and attached-file storage are silently non-functional right now.

## M15 — Veterans

1. **[HIGH]** **Where do a benefit counselor and an administrator actually set their status/note fields today?** No web,
   WinForms, or `DynamicScreens` tool referencing the relevant setting/control was found anywhere.
2. **[LOW]** **Is the Reports-based username→student-number lookup in `register.aspx` (falling back to Notetaking's own
   setting) intentional reuse, or a copy-paste leftover?** The fallback setting's name has nothing to do with
   Veterans.
3. **[LOW]** **Are `VeteranDynamicFormIds`/`VeteranImportantAnswers` (zero consumers) genuinely dead leftovers, or does
   some other part of the system expect to populate/read them?**
4. **[LOW]** **What are the actual VA chapters/program types in use today?** Chapter values live entirely in DB-configured
   lookup rows, not code — can't be confirmed from source.

## M16 — Forms, surveys and workflows

1. **[MEDIUM]** **Is the session-notes form-approval workflow actually used at this institution, and if so where does the UI
   live?** No caller found for any of the three contracts; all three backing tables are confirmed 0 live rows.
2. **[LOW]** **Has any institution ever defined a Custom Form through the running application, or was every live row
   inserted directly** (e.g. by TechnoPro during setup) rather than through a traceable UI? No caller found
   anywhere.
3. **[LOW]** **Where/when does `Common.DynamicCompiler`'s compiled code for a form's `CSharp_FormLoad/FormSave/Misc`
   actually get invoked during the form's lifecycle?** The compile scenario is confirmed; the invocation site at
   form load/save time was not located in any pass.
4. **[MEDIUM]** **Where do staff actually triage Online Form/Survey submissions today?** The manager operations are fully
   implemented and clearly staff-shaped, but no page/controller referencing them was located anywhere.
5. **[LOW]** **Does Surveys have its own module-enabled/licensing gate mirroring Online Forms'?** Not found in any pass;
   largely moot today since the live `Survey` table has 0 rows.
6. **[MEDIUM]** **What is the initial `eFormApprovalState` set to, and does "un-approve" really reset it away from
   `Approved`?** If it doesn't, a form could display "Approved" with no valid signature behind it — flagged for
   human verification before treating as a confirmed bug.
7. **[LOW]** **Is `WorkflowManager`/`WorkflowDAO` truly 100% unused in production, or does some module not grepped by name
   call it?** Zero instantiation sites found anywhere, including inside Vets, which reimplements the same idea
   independently instead of calling this manager.
8. **[LOW]** **Confirm the exact `eDynamicFormType` member name(s) behind two DB-confirmed-but-code-unconfirmed table-name
   postfixes** (`Hide`/`Hide2`, most plausibly M01's; a postfix spelled `pie`, most plausibly M08's).
9. **[HIGH]** **Which generation of the PerStudent dynamic-form edit-history archive is actually authoritative?** Three
   uncoordinated table families exist; the one confirmed reporting view reads the *middle* generation, not the
   largest one (6.3M rows) — confirm with staff/DBA which is current and whether any report is silently reading
   stale history.
10. **[LOW]** **Is `LegacyDynamicDataSaveLoadManager` ever actually used by anything beyond its own WCF registration?**
    Related: does the accommodation batch-letter run (M17) or this shim run on a schedule, or are both purely
    staff-triggered?
11. **[MEDIUM]** **Is the Online Form/Survey anonymous-submission-plus-raw-SQL-bypass architecture a known, accepted design, or
    an unintended gap?** The raw INSERT itself is safely parameterized (BUG-M16-007, not an injection gap), but
    the same code has a confirmed TOCTOU "once-only" bypass (BUG-M16-008) and non-transactional header+field save
    (BUG-M16-009) — neither reads as deliberate. Whether the residual risk is acceptable is a judgment call for
    staff.

## M17 — Documents, templates and email

1. **[MEDIUM]** **No UI caller found anywhere for template authoring** (create/update/delete a template or its content).
   Confirm whether this happens via a desktop screen (Cross-cutting #1), direct DB administration by TechnoPro
   support, or not at all. 61 real template rows across 6 groups prove templates are genuinely in active use —
   this doesn't resolve *how* they're authored, but rules out "never turned on."
2. **[HIGH]** **Does the accommodation-expiry batch letter mailer (`AccommodationBatchLetterEmailsManager.SendLetters`)
   actually run today?** No trigger of any kind was found — if students are supposed to get expiry-warning
   letters, this may be silently broken.
3. **[LOW]** **No UI or API reads the `emailhistory` write-only audit log back.** Do staff ever view sent-email history
   (e.g. via a custom Report), or is the log purely forensic? 105,574 rows, no primary key — a large, heavily-
   written log either way.
4. **[LOW]** **What does `IMailMergingDoc.GenerateAccommodationLetterForExternalLogicRulesUser`'s "external logic rules
   user" refer to, and when is this path used instead of the normal one?**
5. **[LOW]** **What is `user/misc/StudentLetters.aspx`'s exact relationship to `AccommodationsLetter(s).aspx`?**
6. **[MEDIUM]** **Which concrete file-storage backend is actually bound to `IFilesStorageManager` at this institution?**
   Narrowed by live data (the DB-blob path's own tables/procs don't exist, ruling it out) but not fully resolved.
   Chiefly an M22 question, raised first here.

## M18 — Reports engine and extensibility

1. **[HIGH]** **Is the WinForms report-builder/parameter-editor stack actually installed and used today?** See Cross-cutting
   #1. Three referenced assemblies are entirely absent from this decompile — confirm whether `ReportFunctions`
   runs against the modern WCF engine in production, or still runs some/all operations through its own
   20,380-line legacy engine.
2. **[BLOCKING]** **Do the report-creation/visibility-gating settings actually gate anything today?** No read site was found
   anywhere; if the WinForms UI is genuinely gone, report creation/execution via direct WCF calls may be open to
   any authenticated user. Tied to who, operationally, is allowed to author/run reports at UVic — sharpened by
   119,337 recorded live executions, not a rarely-hit corner.
3. **[LOW]** **Is `MonitoringLists` a feature UVic has ever configured/used, or has it always been dead?** No UI, manager,
   or DAO for it was found at any point.
4. **[LOW]** **Is `SummaryManagement` (either generation) a feature UVic has ever configured/used?** Generation 1's
   hard-coded demo content ("club management" sample rows) suggests unadapted TechnoPro boilerplate, not a
   removed feature.
5. **[LOW]** **Was per-report charting (`SearchChartInfo`) ever a real, used feature, or is it a vestigial column/table
   pair?** 18 columns of chart config, only 1 live row (the shared default every report currently points at).
6. **[LOW]** **Is the `SearchFunctions.FunctionCode`→`SearchFunctionCodes` FK disabled/not trusted, or do most in-use step
   types genuinely fall within its 11 rows against ~156 possible enum members?** 1,058 live `SearchFunctions`
   rows exist.
7. **[LOW]** **Was `SearchInfoArchive` ever a real table later consolidated into other columns, or was the original
   code-only attribution just a reasonable guess the live schema check now corrects?** Low stakes.

## M19 — Data sync and integration

1. **[HIGH]** **Does `IUnivDataAccess` actually reach an external university database in any live deployment, or has it
   always pointed at Clockwork's own DB?** Nothing in this decompile ever populates the app-wide cache slot its
   DAO checks first.
2. **[LOW]** **Is the `ClockWorkBridge`/`DataSyncBridge.svc` named-pipe process actually deployed/running anywhere?**
   Nothing in this decompile calls its operations, and its two read operations are independently confirmed broken
   anyway (BUG-M19-008) — legacy/retired, or caller simply outside this decompile?
3. **[LOW]** **Is `IDataMigration` still used at all** (e.g. by a TechnoPro-internal onboarding tool not in this
   decompile), **or entirely vestigial?**
4. **[LOW]** **Is `MergeDuplicateCoursesManager` ever run today** — by a tool not in this decompile, or has duplicate-
   course cleanup simply never been needed? The most thoroughly unreachable non-trivial feature found in the
   whole project (no contract, UI, or job of any kind).
5. **[HIGH]** **What, operationally, limits who can call `IUnivDataAccess.ExecuteNonQuery` (arbitrary SQL), given zero
   server-side permission checks exist?** Is network access to the WCF endpoint the only real control?
6. **[LOW]** **Is `RunBatchDataSyncForOldCourses`/`ImportOldCourses` still an active path for some data source, or dead
   legacy from an earlier SIS integration?**
7. **[MEDIUM]** **Is the real-world "~4 hour batch sync" specifically the per-student sequential loop traced here, and was
   the dead 4-way-parallel path ever intentionally disabled or just forgotten?** Re-enabling it could be a quick,
   low-risk performance win worth testing even before a rebuild. Also: is `LastDataSyncControlId` already used
   operationally to scope runs to changed students only?
8. **[LOW]** **Does UVic actually use the `ReportFunctions/ClockWorkDataSync`/`DataSync` subtrees** — a third, WinForms-
   local reimplementation of course-sync types?
9. **[HIGH]** **Is the one-way daily sync into the `cal_acoms` schema still running today?** All 6 tables are schema-
   complete (Banner-SIS-shaped columns) but hold zero rows, have no FK relationships to anything, and are touched
   by no stored procedure/view/function anywhere — a sync surface this review cannot trace from either the
   Clockwork-code or Clockwork-DB side. Confirm operationally whether it still runs (a SQL Agent job not in this
   export, a linked-server pull, an external ETL tool), runs elsewhere, or was decommissioned.
10. **[MEDIUM]** **Is the `sp_DataSync_LoadCustomCourses` mismatch (BUG-M19-003) a known, already-worked-around issue, or a
    live latent bug?** If that course-catalog-bootstrap path is ever actually invoked, what currently happens?
11. **[MEDIUM]** **Do multiple historical `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops` rows ever actually exist
    for the same (personid, controlid) pair in production?** If so, BUG-M19-002's unscoped `UPDATE` would silently
    overwrite history — worth a direct `GROUP BY ... HAVING COUNT(*) > 1` check against production.

## M20 — Jobs and scheduling engine

1. **[MEDIUM]** **Is there genuinely no staff-facing screen for `ClockWorkServerJob` administration today?** See
   Cross-cutting #1 — full client-manager plumbing exists and job-type attributes name specific WinForms control
   types, but no such control and no caller of either client-manager exists anywhere in the web/API projects.
2. **[MEDIUM]** **Who, operationally, is allowed to create/edit/run/disable jobs, given no permission check exists in code?**
   Informally restricted to a small IT/admin group?
3. **[LOW]** **Were `ProcessKilled`/`StoppedWhileStillRunning`/the per-job `Timeout` field ever functional** (implying a
   "stop a running job" admin action no longer in this codebase), **or always aspirational?**
4. **[LOW]** **Is `SynchronizeServerRecurringJobs()` meant to run somewhere this decompile doesn't cover** (a manual admin
   button in the missing desktop client, a startup hook in the Hangfire host), **or genuinely dead code?**
5. **[LOW]** **If `ClockWorkDailyJob` is/was live, where was the actual Windows Scheduled Task definition that calls
   `RunDailyJob`?** The export confirms the system ran extensively in the past and is now retired, but can't show
   whether the OS-level trigger entry still exists (now firing into a no-op) or was removed at the same time.
6. **[MEDIUM]** **Given the batch-job chain always force-reports `Success` regardless of real outcomes (BUG-M20-001/009), have
   job failures gone unnoticed historically?** Partially confirmed: the most recent 200 execution-log rows are
   100% `Success` — equally consistent with "jobs are genuinely fine" and "failures are real but invisible to
   this exact log" (and BUG-M20-010 shows even that log can silently fail to record a failure). Worth asking staff
   whether e.g. reminder emails or calendar pushes have ever silently stopped arriving.

## M21 — Audit, snapshots and data lifecycle

1. **[MEDIUM]** **Is `ClockWorkAudit` actually run today?** Zero callers were found anywhere (web, WinForms, jobs). Could
   TechnoPro support run it manually during a remote session via a tool not in this decompile? If it does run, it
   currently emails TechnoPro's own address and renders a real accommodation letter as side effects every time
   (BUG-M21-001/006).
2. **[LOW]** **Does the missing desktop client have a "view appointment history" button, and if so, which of the three
   independent readers does it call?** See Cross-cutting #1.
3. **[MEDIUM]** **Was either Snapshot mechanism ever used operationally** — e.g. to clone configuration onto a new
   institution's instance, or for disaster recovery — **and is either expected to work today?** Both are fully
   built at the DAO/Core layer with zero WCF contract, UI, or job trigger found anywhere.
4. **[MEDIUM]** **Is `MarkedForDeletion` planned to be finished, or was it abandoned mid-build?** Practically: does storage for
   exam files, alt-format files, notetaker files, or archived appointments/reports grow unbounded today, since
   confirmed (BUG-M21-013) nothing calls the dispatch factory at all?
5. **[LOW]** **Why do two near-duplicate generic "who/when" metadata types exist** (one with full person objects and zero
   consumers, one with raw ids and exactly one consumer)? Confirm with vendor/engineering history if available.
6. **[LOW]** **Were `MarkedForDeletionTypeAttribute`/`MarkedForDeletionRule`** (both completely empty classes) **meant to
   carry per-type configuration data**, mirroring a pattern `ClockWorkAuditTypeAttribute` uses, before work
   stopped?
7. **[LOW]** **Which specific M05 appointment-deletion code path writes the `'DEL'` audit-action value, and does any third
   value besides `'PRE'`/`'DEL'` exist?** Partially resolved: the live `DeletedAppointments` view confirms `'DEL'`
   is real and actively queried; the specific C#-side writer wasn't traced.
8. **[LOW]** **Does `IAppointmentLog`'s production endpoint actually activate over MSMQ, or over a normal WCF binding with
   the MSMQ-shaped DTOs simply unused?** Real MSMQ infrastructure exists and looks purpose-built for it; no
   binding config was found to confirm either way.
9. **[LOW]** **What is the `ClockWorkTracking` database used for in full?** Backs this module's one genuinely working
   operation plus unrelated tracking in M04 and M22 — full scope not traced.

## M22 — Platform and administration

1. **[MEDIUM]** **Is the WinForms desktop admin tool still how UVic manages the `Setting`/`AppSetting` catalog, licenses, and
   server connection info today?** See Cross-cutting #1.
2. **[LOW]** **Are this module's WCF contracts hosted differently from the rest of the product?** Bears on Cross-cutting
   #2 (the still-open WCF-activation-mechanism question).
3. **[LOW]** **Is the confirmed-missing Hangfire bootstrap also meant to run this module's scheduled update work, or is
   update scheduling entirely separate?**
4. **[LOW]** **Is the REST client mode for this module's services actually consumed by any real external client?** See
   Cross-cutting #3.
5. **[MEDIUM]** **Does UVic rely on the "someone else is editing" advisory warning today?** It depends on `IMessaging`
   (confirmed no server implementation), so staff may already be experiencing silent concurrent-edit conflicts
   with no warning ever appearing — worth checking against recent support tickets.
6. **[RESOLVED]** ~~Is the "CAL" product-key check actually enforced anywhere at runtime, or loaded-and-cached but never
   consulted?~~ **RESOLVED 2026-12-09:** yes — both it and `Group.LicensingProductName` have real enforcement
   paths (a 25-page web module-license gate, and a concurrent-session cap via `MembershipManager.
   SetTokenGrantedStatus`); only M14's license gate is genuinely decorative.
7. **[LOW]** **Why was `LicenseSystem_LicenseKeyInfo` created by a 2010-dated update script if no code anywhere
   subsequently reads or writes it?** An abandoned redesign, or a leftover from a different TechnoPro product
   line's update script?

## M23 — Billing/Invoicing

1. **[LOW]** **Is Billing/Invoicing used by UVic (or any TechnoPro customer) at all, through any mechanism outside this
   decompile** — e.g. does invoicing happen through the university's own financial/ERP system, and Clockwork's
   `Invoicing` entities were an abandoned attempt to bring that in-house? Confirmed dead at the code, WCF, UI,
   *and* live-database-schema layers, which narrows this to "does billing happen elsewhere" rather than "is this
   code reachable."
2. **[LOW]** **What was this domain actually meant to bill?** The data model never says. Three candidates were considered
   and none could be confirmed by any shared code/enum/table-name evidence: equipment loans (M14's entities carry
   no cost field at all), paid service-provider compensation (M13's rate-of-pay type is thematically similar but
   has zero code connection, and its own write paths are unimplemented stubs), or direct fee-for-service billing
   for accommodations. **Ask accessibility-office staff directly: does UVic bill anyone, for anything, through
   Clockwork, ever?**
3. **[LOW]** **Was this ever wired up in an older version and then stripped down to entities + interfaces during a
   refactor, or was it always aspirational and never built further?** The clean, consistent five-interface shape
   weakly favors "started and abandoned" over "never begun" — a guess, not a finding.