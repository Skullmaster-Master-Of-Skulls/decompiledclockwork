# NEEDS-HUMAN register (Phase 8)

**Looking for a clean copy to hand to someone?** See
[`QUESTIONS-FOR-HUMANS.md`](../../QUESTIONS-FOR-HUMANS.md) at the repository root — same 181 questions and
priority tags, same wording, with the per-item source citations (the `*Found in:*` clauses below) removed
for readability. This file is the one with those citations intact: use it when you need to trace a
specific question back to the exact file/line/row count behind it.

Every distinct open question tagged `[NEEDS-HUMAN]` across the whole `FeatureMap/` tree, deduplicated to one
entry per underlying question (not one per mention) and grouped by module, plus a cross-cutting section for
questions that don't belong to a single module. Each entry states what's being asked, why code alone can't
answer it, what's at stake for a rebuild decision, and every file/section where it's evidenced.

**Excluded by design**: the blanket "a screen's exact layout can't be verified from decompiled DLLs" fact that
applies to every one of the 235 rows in `ui/screen-inventory.md` (ground rule 8) — that is one fact, not 235
questions. The place to act on it is `ui/walkthrough-checklist.md`, which already turns it into a per-screen
human checklist.

Produced 2026-11-06 from: all 23 module files' own "Open questions `[NEEDS-HUMAN]`" sections, `PROGRESS.md`'s
"Open questions log," `cross-cutting/*.md`, `ui/role-journeys.md`, and `synthesis/feature-catalog.md`/
`rebuild-scope-draft.md`.

**Priority tags added 2026-12-09** (see `PROGRESS.md` session 6 follow-up), the same day and in the same spirit
as `bug-register.md`'s severity tags: one reader (the orchestrator, not a subagent) went through every item
against one rubric, for consistency. This is a judgment call about how urgent each question is to go ask,
not an independently-verified fact — a different reader could reasonably place a given item one tier off.

### Priority key

- **`[BLOCKING]`** — the answer either (a) resolves or reframes a large fraction of the rest of this register
  at once (right now, just the desktop-client question — see Cross-cutting #1), or (b) bears directly on a
  live `CRITICAL`-tier finding in `bug-register.md` whose real-world exposure depends on the answer (the
  `InstructorAllowed` regression's intent, M11 #6; whether anything actually gates report authoring given the
  unsandboxed "Execute C#" step, M18 #2). Ask these first, independent of rebuild timeline.
- **`[HIGH]`** — directly determines a keep/rebuild/drop scope call for a specific feature or module, or is a
  live security/operational-practice question whose answer changes real, current risk exposure (which SSO
  modes run today; whether a known institutional pain point like the `cal_acoms` sync is still active).
- **`[MEDIUM]`** — real and worth asking, but narrower: it shapes an implementation detail, confirms a
  suspected state, or resolves an ambiguity without by itself flipping a keep/drop decision.
- **`[LOW]`** — historical curiosity, a cosmetic/unexplained column or table, or a question the entry's own
  text already frames as low-stakes (e.g. "low stakes given the table has exactly 1 row ever"). Answering it
  satisfies curiosity more than it changes a rebuild decision.
- **`[RESOLVED]`** — the question was open when first logged but has since been answered within this project
  (shown struck through); kept in place rather than deleted, per this register's stable-entry convention.

Breakdown across all 181 entries: **3 Blocking, 29 High, 59 Medium, 89 Low, 1 Resolved.** Start with the 3
Blocking items: Cross-cutting #1 (is the WinForms desktop client still installed/used — unlocks a large part
of this register at once), M11 #6 (was the live `InstructorAllowed` permission regression deliberate), and
M18 #2 (do the report-authoring gating settings actually gate anything, given 119,337 recorded live
executions through an unsandboxed C#-execution engine).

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
   its host `.exe` project can be supplied for a future pass. *Found in:* `PROGRESS.md` Open questions log item 1
   and "Summary of open `[NEEDS-HUMAN]` items"; restated independently in nearly every module file's own Open
   questions section (see the module-specific entries below for each feature's own texture/evidence).
2. **[LOW]** **What is the actual WCF service-activation mechanism?** No `.svc` file, `ServiceHost` call, or
   `system.serviceModel` configuration was found anywhere in the decompile, despite ~170 WCF contracts
   demonstrably running in production. *Found in:* `PROGRESS.md` Open questions log item 2.
3. **[MEDIUM]** **Does the REST client mode (`Common.Rest.ClientManager.Core`) have any real production consumer?** A full
   parallel REST transport exists alongside the WCF one; no confirmed caller was found project-wide. M22 raised
   the same question specifically for its own services (`WebSettingsRestClientManager`, etc.) — one answer likely
   resolves both. *Found in:* `PROGRESS.md` Open questions log item 5; `M22-platform-admin.md` Open question 4.
4. **[MEDIUM]** **Is `Common.UI.Web.Interpreters` (an empty stub) genuinely unbuilt, or was an ASL/sign-language interpreting
   feature removed?** The data model has carried `eServiceProviderType.Interpreter`/`Real_time_captioner`/
   `Teamer`/`Coach`/`Custom1-5` since the oldest schema generation, across three successive service-provider
   rewrite generations, but no business logic, WCF operation, or UI screen for any of them was ever built. Does
   UVic currently offer this service through some mechanism entirely outside Clockwork? *Found in:* `PROGRESS.md`
   Open questions log item 4; `M13-service-providers.md` Open question 1.
5. **[LOW]** **Is the Hangfire bootstrap's exact configuration location recoverable, now that Phase 4 confirmed it runs
   somewhere outside this decompile?** Largely resolved as a "does it run" question (yes), but *where* it's
   configured remains outside what this review could trace. Low priority relative to the other cross-cutting
   items. *Found in:* `PROGRESS.md` Open questions log item 3; `M20-jobs-scheduling.md` Open questions 1-2
   (marked resolved-by-Phase-4 for the "does it run" half only).

---

## M01 — People, accounts and identity

1. **[HIGH]** **No admin screen was found anywhere for people/group/container management.** See Cross-cutting #1. If the
   answer there is "no desktop client," this module needs a brand-new admin UI designed from scratch for
   username lookup and group/container CRUD+membership. *Found in:* `M01-people-accounts-identity.md` Open
   question 1.
2. **[HIGH]** **Is any account lockout actually enforced for native ClockWork login?** `PasswordPolicy` fields exist with
   sensible defaults, but no counting/lockout logic was found for the path that actually authenticates native
   users, and the `userinfo` table itself has no column to persist a failed-attempt counter even if wired up.
   *Found in:* `M01-people-accounts-identity.md` Open question 2.
3. **[MEDIUM]** **Where do password-reset/account-created notification emails live, if they exist at all?** No such email was
   found triggered from this module. *Found in:* `M01-people-accounts-identity.md` Open question 3.
4. **[MEDIUM]** **Do the Veteran-group dashboard card types (`VetsApplicationStaffMyApplications` etc.) have real content, or
   are they placeholders?** Only one of several declared, enabled card types has a matching loader class — the
   others may error silently on every dashboard load, the same failure mode confirmed for M09's `Notifications`
   card. *Found in:* `M01-people-accounts-identity.md` Open question 4.
5. **[HIGH]** **Which SSO mode(s) does UVic actually run today?** Nine provider types are supported, each with materially
   different security properties this review examined (plaintext fallback, LDAP STARTTLS cert bypass). Knowing
   which one(s) are actually enabled determines which specific security findings are live risks here, not
   academic ones. *Found in:* `M01-people-accounts-identity.md` Open question 5.
6. **[HIGH]** **Is the WinForms desktop client still used** (see Cross-cutting #1), specifically for `MembershipManager`/
   `AuthTicket`/"login as" impersonation? This pass found the admin-role check for impersonation and
   password-reset is cached in-session for up to 2 days and never re-validated — if the client is still used,
   that's a live privilege-escalation-adjacent concern, not just an architecture note. *Found in:*
   `M01-people-accounts-identity.md` Open question 6.
7. **[MEDIUM]** **Are `common`/`perstudentdata` genuinely dead code, a different database, or a renamed table pair?**
   `StudentCommonInfoManager.LoadStudentCommonInfo`/`LoadStudentByEmailAddress` query these names directly, but
   neither exists anywhere in the live schema under any name — calling either today would throw. If real,
   "load a student's common info" and "find a student by email" may have been broken for as long as this
   database has existed in its current form. *Found in:* `M01-people-accounts-identity.md` Open question 7.
8. **[LOW]** **Is the `FK_People_NotetakeeInfo` foreign key (pointing the wrong direction, `People`→`NotetakeeInfo`)
   actually enforced, or a schema artifact?** As exported it would require every `People` row to have a matching
   `NotetakeeInfo` row, which is empty — almost certainly unenforced, not independently confirmed with a DBA.
   *Found in:* `M01-people-accounts-identity.md` Open question 8.

## M02 — Permissions and user settings

1. **[HIGH]** **Is the WinForms desktop admin tool still used to manage permissions/old-settings** (see Cross-cutting #1),
   and if not, how are they actually changed today? *Found in:* `M02-permissions-settings.md` Open question 1.
2. **[MEDIUM]** **Is the overlap between `eSettingCode`'s `System` group and M22's `AppSetting` catalog safe to collapse, or
   does it carry intentional per-tenant-vs-global distinctions?** Has any site ever configured these two
   mechanisms to hold *different* values for the same concept? *Found in:* `M02-permissions-settings.md` Open
   question 2.
3. **[LOW]** **Was the fully-built, entirely-unused "next-generation" settings model
   (`UserSetting`/`LookupUserSetting`/etc.) an abandoned in-flight rewrite worth mining for design intent, or
   just forgotten scaffolding?** *Found in:* `M02-permissions-settings.md` Open question 3.
4. **[MEDIUM]** **What settings does `ServerExecutingContext` actually read at server bootstrap?** Not traced line-by-line;
   affects what a rebuild's own bootstrap sequence needs to replicate. *Found in:* `M02-permissions-settings.md`
   Open question 4.
5. **[MEDIUM]** **Is the legacy bitmask `AppPermissionsManager` ("view others' schedule" cache) still meaningfully used
   alongside the primary permission system, or fully superseded?** *Found in:* `M02-permissions-settings.md`
   Open question 5.
6. **[LOW]** **Does `Groups` actually contain a literal `GroupID=-1` "everyone" row, or is the FK from
   `PermissionsGroups`/`SettingsGroups.groupID` disabled/untrusted for those rows?** Row-level data wasn't
   exported to confirm either way. *Found in:* `M02-permissions-settings.md` Open question 7.

## M03 — Intake, cases and student files

1. **[HIGH]** **Where does staff actually process the pending-intake queue?** The relevant operations are fully implemented
   server-side with no caller found anywhere; two Reports-engine functions exist that could drive this instead
   of a dedicated screen, and `people_intake`'s newest row is over four years stale — the public intake pipeline
   may have simply stopped receiving submissions. A direct answer determines whether this is a screen to design,
   a report-action to replicate, or a dead workflow. *Found in:* `M03-intake-cases-files.md` Open question 1.
2. **[MEDIUM]** **Is staff ever notified that a new intake submission is waiting?** Distinct from #1 — no push notification
   of any kind was found for a new `people_intake` row. *Found in:* `M03-intake-cases-files.md` Notifications
   section.
3. **[HIGH]** **Where does staff review the student-files upload queue?** Same code-level gap as #1; the backing
   stored-procedure pair is never called by any decompiled code, and the flag table the queue is keyed from has
   exactly one row in its entire history. *Found in:* `M03-intake-cases-files.md` Open question 2.
4. **[MEDIUM]** **Is the `ICases` WCF stack consumed by anything at all, given the real Case UI is a WinForms dialog that
   bypasses it entirely?** *Found in:* `M03-intake-cases-files.md` Open question 3.
5. **[LOW]** **Is "Action Plan" dead because it was never used, or because historical data was purged before this
   export?** Now confirmed dead in data as well as code (0 rows) — worth knowing *why* there's no history, since
   "never used" vs. "purged" has different migration implications. *Found in:* `M03-intake-cases-files.md` Open
   question 4.
6. **[LOW]** **Should the confidentiality-agreement signing gate be module-generic as the code allows, or is Alternate
   Format the only module that should ever require it?** Zero students have ever actually signed one through
   this mechanism — does Alt-Format even require this today in practice? *Found in:* `M03-intake-cases-files.md`
   Open question 5.
7. **[HIGH]** **What is a "Case" actually used for at UVic, and should the feature be rebuilt at all?** Only 3 cases exist
   live, with zero people ever attached to any of them — strongly suggesting the feature was never adopted
   despite being built twice over. *Found in:* `M03-intake-cases-files.md` Open question 6.
8. **[MEDIUM]** **How is staff drop-list ("caseload") bulk reassignment actually invoked?** No UI consumer was found; this
   pass additionally found the write has no validation of the new staff id and no audit trail, raising the
   stakes on knowing whether this is a desktop-only tool, a one-off script, or genuinely unused. *Found in:*
   `M03-intake-cases-files.md` Open question 7; **PROGRESS.md Open questions log item 6** (same question).
9. **[LOW]** **Is any job expected to purge stale pending-intake rows or old closed student-file items?** No such job was
   found anywhere; 2,657 `people_intake` rows accumulate with no purge mechanism in evidence. *Found in:*
   `M03-intake-cases-files.md` Integrations section.
10. **[MEDIUM]** **Which Required Session Form rule(s) are configured and enabled at UVic, and is
    `DontAllowAppointmentBooking` actually set on any of them?** Determines whether this gate is a real booking
    blocker or just an advisory nudge. *Found in:* `M03-intake-cases-files.md` Open question 8.

## M04 — Accommodations and requests

1. **[HIGH]** **How do staff actually approve/deny a self-registered accommodation request today?** No UI caller was found
   for the approve/deny/worklist operations; 57,904 live requests exist, almost certainly mostly through
   auto-approval, but whatever fraction *did* go through manual review was never recorded as to who approved it.
   If a UI caller exists outside this decompile, what protects it matters before a rebuild designs its own
   approval workflow. *Found in:* `M04-accommodations-requests.md` Open question 1; **PROGRESS.md Open questions
   log item 7** (same question).
2. **[LOW]** **Does any retry mechanism exist for requests stuck on a missing instructor email?** The retry path is fully
   implemented but has no caller of any kind — confirm whether stuck requests are ever revisited or remain parked
   indefinitely. *Found in:* `M04-accommodations-requests.md` Open question 2.
3. **[LOW]** **What is `Areas/ExternalAccess/ExtAccommodationSingleLetterController` actually for?** One empty action, no
   business logic found. *Found in:* `M04-accommodations-requests.md` Open question 3.
4. **[LOW]** **Is the combined status value `PendingWaitingForStaff | PendingWaitingForStudent` ever actually written to
   the database?** The one place that branches on it treats it the same as an invalid value — may never be
   exercised in practice. *Found in:* `M04-accommodations-requests.md` Open question 4.
5. **[MEDIUM]** **Are the per-value "Approved" flag and per-request "Status==Approved" flag kept in sync by anything, or is
   this a known, tolerated gap?** *Found in:* `M04-accommodations-requests.md` Open question 5.
6. **[MEDIUM]** **Why does `StudentCourseAccommodationModificationRequestItem` have 0 rows despite its parent table having
   57,904?** Is "correct as-is" simply the dominant real path, is the recording code broken, or do change details
   bypass this table via free text? Changes whether this table needs to exist in a rebuild at all. *Found in:*
   `M04-accommodations-requests.md` Open question 7.
7. **[LOW]** **What is the `Flavour` column on the four `*InfoAccommodationPS` tables for?** Present on every row, not
   surfaced anywhere, not traced to any read/write. *Found in:* `M04-accommodations-requests.md` Open question 8.
8. **[HIGH]** **Does the one-way sync into the `cal_acoms` schema (a known pre-existing institutional pain point) still
   run?** All 6 tables have zero rows and zero code/live-SQL references anywhere — contradicts the "currently
   running" framing. Ask staff directly whether it still runs, runs elsewhere, or was decommissioned. *Found in:*
   `M04-accommodations-requests.md` Business rule 18; `PROGRESS.md`'s "Additional Phase 4 DB-export
   confirmations" addendum (primarily an M19 question, independently surfaced here too).
9. **[MEDIUM]** **Was `AccommodationsRooms` meant to restrict which rooms a room-limited accommodation can be used in?** A
   real, FK-backed, zero-usage table — was room-level restriction ever configured through a tool outside this
   decompile, or was this never-built scaffolding? *Found in:* `M04-accommodations-requests.md` Open question 10.

## M05 — Appointments core

1. **[MEDIUM]** **When/how is the fast-load cache's write side actually triggered?** No contract, job registration, or other
   call site was found for the refresh half, even though the cache tables hold real data — it clearly runs
   *somehow*, and the read path's correctness depends on knowing the cadence. *Found in:*
   `M05-appointments-core.md` Open question 1.
2. **[LOW]** **What do `avfeed.cs`/`user_appt_bookList.cs` actually do?** Found but not opened in the same depth as the
   rest of the booking flow. *Found in:* `M05-appointments-core.md` Open question 2.
3. **[LOW]** **Is there a dedicated "log a point of contact" staff screen anywhere?** No page/control creates one outside
   the general appointment-edit surface or a drag-an-email flow. *Found in:* `M05-appointments-core.md` Open
   question 3.
4. **[MEDIUM]** **Are the staff-side and student-side appointment cutoffs meant to track each other?** They're two separate
   settings with nothing keying them together — is drift a known, accepted behaviour, or a misconfiguration risk
   worth closing? *Found in:* `M05-appointments-core.md` Open question 5.
5. **[MEDIUM]** **Has the `CheckValidDateTime` rule's wrong-phase bug (BUG-M05-002) ever caused an observed symptom?**
   Currently harmless only by phase-ordering luck — has a settings change ever reordered the phases in a way that
   made this bite? *Found in:* `M05-appointments-core.md` Open question 6.
6. **[MEDIUM]** **Was the general appointment waitlist ever turned on anywhere?** Fully built end-to-end, 0 live rows — was
   this deliberately never adopted, or simply forgotten? Determines whether a rebuild carries it forward as
   wanted-but-dormant or drops it. *Found in:* `M05-appointments-core.md` Open question 8.
7. **[LOW]** **Was `AppointmentVirtualMeetings` (Zoom/Teams-shaped) ever wired up outside this decompile?** Fully modelled,
   0 live rows, no business logic anywhere reads/writes it — did a newer TechnoPro release (not in this
   codebase) activate it? *Found in:* `M05-appointments-core.md` Open question 9.

## M06 — Availability, rooms and resources

1. **[LOW]** **Does a desktop client that edits v2 (`Availability2*`) blocks/markers actually exist and get used?** See
   Cross-cutting #1; the practical "is it used" question is settled (0 live rows), but whether a capable client
   exists at all still matters for scoping. *Found in:* `M06-availability-rooms-resources.md` Open question 1.
2. **[HIGH]** **Is the `Room`/`Seat`/`SeatCollection` seating-chart stack used by anyone, anywhere?** A full 6-layer vertical
   slice with zero confirmed callers and 0 live rows in `Seat`/`SeatGroup`. Is exam-room seating handled through
   this, through some mechanism entirely outside this decompile, or never adopted? See Cross-cutting #1. *Found
   in:* `M06-availability-rooms-resources.md` Open question 2; **PROGRESS.md Open questions log item 8**;
   `synthesis/improvement-opportunities.md` §7 (all three describe the same fact pattern).
3. **[MEDIUM]** **Does CRUD for `AvailabilityGroup` or `SeatGroup` exist anywhere outside this decompile?** `AvailabilityGroup`
   has 26 live rows but no create/update/delete path found anywhere — how did they get there? *Found in:*
   `M06-availability-rooms-resources.md` Open question 3.
4. **[LOW]** **Is `Availability2Item.IsAvailable` ever meant to be `false`?** Every write sets it `true`; nothing reads it
   as a filter (confirmed again directly, see BUG-M06-005/the new-findings cross-check). Vestigial, or does
   something un-found flip it? *Found in:* `M06-availability-rooms-resources.md` Open question 4.
5. **[LOW]** **Is `FixAvailabilityAppointmentMappings` ever actually invoked on a schedule?** A real repair tool exposed
   only as an on-demand WCF operation; no Hangfire job calls it. *Found in:* `M06-availability-rooms-resources.md`
   Open question 5.
6. **[LOW]** **What is `AvailabilityGroup.Pattern` for?** Round-trips through every layer with no consumer anywhere reading
   it. *Found in:* `M06-availability-rooms-resources.md` Open question 6.
7. **[MEDIUM]** **Are `SeatAsset`/`SeatAssetAccommodation` (M06) the same physical equipment M14's `InventoryProduct` tracks,
   or genuinely separate catalogues?** No code link found either way — a business/data-model question, not a
   code question. *Found in:* `M06-availability-rooms-resources.md` Open question 7.

## M07 — Workshops

1. **[MEDIUM]** **Which desktop-client screen(s) actually drive workshop definitions/sessions (Path A)?** See Cross-cutting
   #1. *Found in:* `M07-workshops.md` Open question 1.
2. **[MEDIUM]** **Is `user/workshop2` (Path B) still the live, in-use student booking surface at this institution?** Hardcoded
   "Writing & Learning Centre"/OCAD-specific text in `Message.aspx` strongly suggests shared TechnoPro boilerplate
   rather than UVic-specific code; usage is confirmed heavy overall (28,158 session-link rows) but row counts
   can't show which surface (this one, the desktop client, or both) students/staff actually touch. *Found in:*
   `M07-workshops.md` Open question 2.
3. **[MEDIUM]** **Are the three unreachable workshop pages (attendance/apply/post-session) a deliberate pull or a
   regression?** All three are fully implemented but 100% unreachable due to a one-line redirect bug — if wanted,
   they need rebuilding from spec since the "live" version never runs. *Found in:* `M07-workshops.md` Open
   question 3.
4. **[MEDIUM]** **Does any permission check for `AddWorkshop`/`DeleteWorkshop` happen outside the traced code?** Catalog
   entries exist but no enforcement was found in any manager/DAO — decorative, or enforced via a desktop client's
   UI visibility only? *Found in:* `M07-workshops.md` Open question 4.
5. **[LOW]** **Is the workshop `Fee` field used for real billing anywhere, or fully vestigial?** No connection to
   `Invoicing` found, and the dedicated payment-tracking table holds 0 rows — has any institution ever actually
   collected a workshop fee through this system? *Found in:* `M07-workshops.md` Open question 5.
6. **[HIGH]** **Is workshop capacity enforcement/the waitlist a known gap, and is a waitlist wanted for the rebuild?** Code
   confirms capacity is never enforced and waitlist columns are unused (two separate half-built waitlist
   concepts exist); has staff/students ever actually hit an over-capacity session? *Found in:* `PROGRESS.md` Open
   questions log item 9; `M07-workshops.md` Open question 6.
7. **[LOW]** **Was the `Workshops_purpose`/`Workshops_target` tagging feature ever used by tooling outside this
   decompile?** Zero C# references, 0 rows in all four related tables — is categorizing workshops by
   purpose/audience a capability staff actually want? *Found in:* `M07-workshops.md` Open question 7.

## M08 — Test/exam booking and proctoring

1. **[HIGH]** **Where are the staff exam-management grid screens actually presented, given their backing stored procedures
   don't exist live?** A live production bug (BUG-M08-001) if anyone has tried to open them; no UI consumer was
   found anywhere either. Is this reached by a desktop client (see Cross-cutting #1), a BI tool outside the
   application tier, or simply dead? Each implies a different rebuild action. *Found in:* `PROGRESS.md` Security
   findings (M08 entry) and `synthesis/improvement-opportunities.md` §1 item 10; `M08-test-exam-booking.md` Open
   question 1.
2. **[LOW]** **Who actually calls the legacy-algorithm WCF operations (`FindPotentialBookings`/`FindPotentialBookingsExplicit`)?**
   A second, independent entry point into the legacy booking algorithm with no caller found in the web tier.
   *Found in:* `M08-test-exam-booking.md` Open question 2.
3. **[LOW]** **Who actually sends the `EmailCoordinator` special-accommodation body the booking engine builds?** The
   engine constructs the email text but doesn't transmit it itself. *Found in:* `M08-test-exam-booking.md` Open
   question 3.
4. **[LOW]** **What actually triggers the instructor exam-update notification settings?** Setting keys exist with no send
   call site traced. *Found in:* `M08-test-exam-booking.md` Open question 4.
5. **[LOW]** **What scheduled job, if any, consumes the exam-file cleanup candidate lists?** Candidate-identifying methods
   exist with no caller under the jobs engine. *Found in:* `M08-test-exam-booking.md` Open question 5.
6. **[HIGH]** **Is `TESTBOOKING_UseOldPotentialRoomAlgorithm` on or off at this institution, and why?** Determines which of
   the two fully-implemented auto-booking engines (and which engine's bugs, including BUG-M08-010) actually
   matter here. *Found in:* `M08-test-exam-booking.md` Open question 6.
7. **[LOW]** **Does the exam-upload screen actually use a `RadAsyncUpload` control?** Only inferrable from markup-adjacent
   evidence outside this decompile. *Found in:* `M08-test-exam-booking.md` Open question 7.
8. **[MEDIUM]** **Who/what consumes `sp_Instructor_LoadExamsWithStudentsOnUpcomingDate`?** A ready-made staff worklist report
   with zero C# callers anywhere — most likely consumed directly by an external report/BI tool; if so, a rebuild
   needs to preserve it as a real integration point. *Found in:* `M08-test-exam-booking.md` Open question 8.
9. **[LOW]** **Are `ExamSitting`/`ExamRequest` (both 0 rows) genuinely unused, or handled through another mechanism
   entirely** (free-text notes, a spreadsheet outside Clockwork)? Candidates for simplification/removal if so.
   *Found in:* `M08-test-exam-booking.md` Open question 9.

## M09 — Reminders, notifications and alerts

1. **[MEDIUM]** **Is any part of this module visible in the desktop client today?** See Cross-cutting #1. The live DB shows
   real, if small and historically-frozen (2017-07-07), usage for `Tasks`/`TaskNotes`/`TaskClients` and 2 rows of
   `Messaging_AttachmentDropBox` — so "all four sub-domains are simply dead" is not a safe assumption. *Found in:*
   `M09-reminders-notifications.md` Open question 1; Key finding; Business rules 18-19.
2. **[HIGH]** **Where, if anywhere, does a server-side implementation of `IMessaging` actually live** — a separate
   undecompiled process, or was it never finished? Confirmed (BUG-M09-010) that zero server implementation exists
   in what was decompiled; this is the transport underneath DropBox messaging, reminder-push delivery,
   calendar-refresh broadcasts, and the multi-access-collision warning — if genuinely missing, all are currently
   inert, not merely unused. *Found in:* `M09-reminders-notifications.md` Open question 2; `PROGRESS.md` Open
   questions log item 12.
3. **[HIGH]** **Does the institution actually use the generic `ClockWorkServerEmailReminderJob` (Hangfire) to send
   appointment-reminder emails, and against which Report + Email Template?** More plausible than the
   zero-row `AppointmentReminder` table as the real reminder-delivery mechanism; confirming which report/template
   it's pointed at (if any) requires joining live job/report/template data this pass didn't do. *Found in:*
   `M09-reminders-notifications.md` Open question 4.
4. **[LOW]** **Was the in-app `Notifications` concept (instructor LOA/exam-copy alerts) ever actually implemented in an
   earlier version, or dropped before being built?** No matching table exists anywhere in the live schema either.
   *Found in:* `M09-reminders-notifications.md` Open question 6.
5. **[LOW]** **What is the intended UI affordance of `DropBox_IM.RequiredResponse`/`RequiredReceivingConfirmation`?** Real,
   live columns with no consuming UI found in this decompile. *Found in:* `M09-reminders-notifications.md` Open
   question 7.
6. **[LOW]** **Does the 2-rows-vs-0-rows split between `Messaging_AttachmentDropBox` and `Messaging_IMDropBox` match
   staff's memory of how DropBox was actually used** (attachments only, never plain chat)? The single strongest
   piece of concrete usage evidence found for this module. *Found in:* `M09-reminders-notifications.md` Open
   question 8.
7. **[HIGH]** **Does every logged-in user's dashboard load actually silently error today because `CardLoaderNotifications`
   doesn't exist?** `eCardType.Notifications` is enabled for every core group; the loader class it reflects for
   doesn't exist anywhere. Worth a quick production-log check rather than more code tracing. *Found in:*
   `M09-reminders-notifications.md` Pain points; `PROGRESS.md` Open questions log item 13.

## M10 — Calendar sync

1. **[HIGH]** **What happened on 2020-09-29, and is the sync mechanism recoverable, or does it need rebuilding from
   scratch?** Confirmed the Outlook/Exchange sync ran for years then went dormant on that exact date (83,236
   mapping rows all max out there); *why* (credential/certificate expiry, an Exchange migration, a decommissioned
   server) isn't recoverable from code, since no trigger mechanism exists anywhere in the traced code. *Found
   in:* `M10-calendar-sync.md` Open question 1; `PROGRESS.md` Open questions log item 20.
2. **[MEDIUM]** **Who currently holds the shared Exchange delegate account's credentials and the Google service-account key
   file, and is `ClockWorkUsersToSync` actually maintained by anyone?** Could have been set up once and left
   running (or silently broken) with no admin UI currently pointed at it. *Found in:* `M10-calendar-sync.md` Open
   question 2.
3. **[HIGH]** **Does the institution actually use Exchange, Google, both, or neither for staff mailboxes today?** Determines
   whether the entirely-dead `GoogleSync` code and the permanently "Outlook"-named schema are vestigial, or Google
   support was simply never finished being adopted. *Found in:* `M10-calendar-sync.md` Open question 3.
4. **[LOW]** **Is the `ConnectToExchangeServer` ("local Outlook instance") setting a genuinely offered alternative anyone
   uses, or leftover from an older on-premise design?** No code path for this mode was found anywhere. *Found
   in:* `M10-calendar-sync.md` Open question 4.
5. **[LOW]** **Was a self-service "connect your own calendar" experience ever planned?** The entity naming suggests this
   might have preceded the current admin-provisioned-only model. *Found in:* `M10-calendar-sync.md` Open
   question 5.
6. **[MEDIUM]** **What product/process actually owns the January-2025 `CalendarSync_ExternalAppointmentInfo`/`Attendees`
   tables and their cleanup procedures, and is it live?** A structurally separate, newer object family with no
   C# caller anywhere and no mention in the vendor's own update-script bundle; 0 rows at export time is
   consistent with either idle staging or never-activated infrastructure. *Found in:* `M10-calendar-sync.md`
   "Second DB-confirmed finding"; Open question 6.

## M11 — Courses, terms and registrations

1. **[LOW]** **What is `LookupInstructor.Percentage` actually for** (FTE share? payroll/teaching-load percentage)? No
   consumer found anywhere. *Found in:* `M11-courses-terms-registrations.md` Open question 3.
2. **[LOW]** **Is `lucoursealternatecontact.isactive` supposed to hide a deactivated contact, and where was that check
   meant to live?** Written on create/update but dropped by every read path; low stakes given the table has
   exactly 1 row ever. *Found in:* `M11-courses-terms-registrations.md` Open question 4.
3. **[MEDIUM]** **Is `eCourseUsageType.Unknown`/`.StudentAccommodationLetters` falling through to "no extension days"
   intentional, or a gap?** *Found in:* `M11-courses-terms-registrations.md` Open question 5.
4. **[LOW]** **Is Semester-scoped VA benefit periods an actual in-use feature, or planned-but-never-adopted?** The live
   `Semester` table has 0 rows — nothing has ever been written via any path. *Found in:*
   `M11-courses-terms-registrations.md` Open question 6.
5. **[LOW]** **Does the WinForms desktop client have its own course/term/registration screens beyond what's described
   here?** See Cross-cutting #1; not specifically searched for in the original pass. *Found in:*
   `M11-courses-terms-registrations.md` Open question 7.
6. **[BLOCKING]** **Is the `dbo.InstructorAllowed` bitmask disabling (live since 2026-10-08) an intentional product decision or
   an unnoticed regression — and is TechnoPro or local staff the right one to ask?** New evidence (BUG-M11-012)
   shows the vendor's own shipped update script already contains the disabled version — this shifts the question
   from "did our DBA do this" toward "did TechnoPro ship this, and does every customer get it." Also newly found:
   the structurally adjacent `ExamFileManager` check (M08/M11) never enforced the bitmask at all, suggesting a
   broader, longer-standing gap than just this one regression. *Found in:*
   `M11-courses-terms-registrations.md` Open question 8; `M12-instructor-portal.md` Open question 2 (second
   half); `PROGRESS.md` Security findings section and the unnumbered item following Open questions log #28;
   `synthesis/improvement-opportunities.md` §1 item 9.
7. **[LOW]** **What is `LUCourseData.username`/`passwordhash` actually for** — dead legacy credential columns, or still
   meaningfully used by an untraced integration? Read-only/cosmetic use confirmed; no authentication path found.
   *Found in:* `M11-courses-terms-registrations.md` Open question 9.
8. **[LOW]** **Is `TermsLookup`/`sp_UpdateTermsLookupByTerm` still used by any external report or BI tool?** No C# consumer;
   its body hardcodes a literal `'2016-'`, reading as one-off 2016-era tooling unrelated to the live
   `AcademicTerm` mechanism. *Found in:* `M11-courses-terms-registrations.md` Open question 10.

## M12 — Instructor portal

1. **[MEDIUM]** **Is the legacy `userinstructor.password` self-service change-password page genuinely dead** now that its
   only read path is hard-disabled, **or is it a live bug locking instructors out of a feature they believe
   works?** The table has 1 live row; its `datelastloggedin` value would directly answer whether the page is used
   at all. *Found in:* `M12-instructor-portal.md` Business rule 2, Open question 1; `PROGRESS.md` Open questions
   log item 10.
2. **[LOW]** **Where/how does staff actually set an alternate contact's `ePermissionForCourse` flags per course?** No
   writer UI was found inside M12; given the table has only 1 row ever created (2015), may be moot in practice.
   *Found in:* `M12-instructor-portal.md` Open question 2 (first half).
3. **[LOW]** **Who actually consumes the three ranked candidate date/times an instructor submits in "final-exam request
   mode"?** No staff-side consumer found anywhere. *Found in:* `M12-instructor-portal.md` Open question 3;
   `PROGRESS.md` Open questions log item 11.
4. **[MEDIUM]** **Is the instructor portal actually used today, or do instructors interact with accommodations/exam logistics
   by email/paper instead?** Mixed signal: the alternate-contact delegate half looks unused (1 row ever), but
   core instructor-submitted exam data is heavily populated (130,721+53,128 rows) and `LuCourseInstructor` has
   35,466 rows — the core upload/acknowledgement workflow looks genuinely live even though this exact question
   can't be fully closed from data alone. *Found in:* `M12-instructor-portal.md` Open question 4.
5. **[LOW]** **Is `icourse.aspx`/`iletter.aspx`'s older radio-button course-picker path still linked to from anywhere
   live, or orphaned markup with surviving code-behind?** *Found in:* `M12-instructor-portal.md` Open question 5.
6. **[LOW]** **Is `dbo.courseemailcontact` (permission-bit-gated course email routing) actually consumed by anything?** No
   C# caller found. *Found in:* `M12-instructor-portal.md` Open question 7.

## M13 — Service providers (notetakers, tutors, interpreters)

1. **[MEDIUM]** **Interpreter/captioning/other non-notetaking provider types were planned but never built — is there real
   institutional demand, and how is this handled today?** See Cross-cutting #4. *Found in:*
   `M13-service-providers.md` Open question 1; `PROGRESS.md` Open questions log item 15.
2. **[MEDIUM]** **Is provider-to-request matching actually performed manually by staff day to day?** Every propose/create-a-
   match method is an unimplemented stub on both generations; `ServiceProviderRequests` has 23 live rows, so
   assignments evidently happen somehow — by a human calling/emailing directly with no record in Clockwork, or a
   desktop screen (Cross-cutting #1)? *Found in:* `M13-service-providers.md` "Key open question"; Business rule
   13; `PROGRESS.md` Open questions log item 14.
3. **[MEDIUM]** **No staff-facing screen for approving a new notetaker/tutor application or managing the roster was found
   anywhere.** See Cross-cutting #1. *Found in:* `M13-service-providers.md` Actors and roles, Permissions and
   settings, Open question 2.
4. **[LOW]** **Is the WinForms-era `ClockWorkAPI.ServiceProviders.*` tree actually exercised by the undecompiled desktop
   client** — specifically, does a "match a provider to a request" screen exist that calls the one coherent,
   zero-C#-caller stored procedure built for exactly this? *Found in:* `M13-service-providers.md` Open question 3.
5. **[LOW]** **Is there any confirmed scheduler wiring for the lecture-note deletion-purge operations?** Moot today (0 live
   rows) but relevant the moment the feature is ever used. *Found in:* `M13-service-providers.md` Open question 4.
6. **[LOW]** **Are `user/appt/TutorSchedule_*` and `user/test/TutorSchedule_MyUpcomingAppts2` an older/parallel tutoring-
   appointment area, not reconciled with the live `TutoringStudents`/`TutoringTutors`?** *Found in:*
   `M13-service-providers.md` Open question 5.
7. **[LOW]** **Who owns the `common` table referenced by the legacy matching query?** Likely M01/M03, not confirmed.
   *Found in:* `M13-service-providers.md` Open question 6.
8. **[MEDIUM]** **Does the 0-rows-despite-a-real-writer state of `serviceproviderrequestshistory` (BUG-M13-016) match staff's
   memory of whether students can actually cancel an assigned notetaker in practice?** The write path is now
   confirmed to be application code, not a trigger — only "has this ever actually been exercised" remains open.
   *Found in:* `M13-service-providers.md` Open question 8.
9. **[HIGH]** **Does zero lecture notes ever uploaded/downloaded mean no institution using this database has ever had a
   notetaker upload notes *through Clockwork*** (as opposed to emailing them, or a different system)? Changes the
   rebuild-scope calculus for the whole upload/download/sample-notes machinery considerably if true. *Found in:*
   `M13-service-providers.md` Open question 9.
10. **[MEDIUM]** **Is the Tutoring authorization-check inconsistency between two stored procedures (one checks the configured
    flag's value, the other only checks a row exists) actually reachable in practice** — would an explicitly
    unauthorized tutor really show up in search? *Found in:* `M13-service-providers.md` Business rule 20.
11. **[LOW]** **Is the light real-world usage of Notetaking/Tutoring because the program is genuinely small at this
    institution, or because it's underused/declining relative to potential demand?** Not answerable from code or
    schema alone. *Found in:* `PROGRESS.md` Open questions log, unnumbered addendum under item 31.

## M14 — Alternative format and inventory

1. **[HIGH]** **Is there a staff screen for Alt-Format job/volunteer/vendor/publisher management anywhere outside this
   decompile?** See Cross-cutting #1. Every operation needed to run the conversion pipeline exists in code with
   zero confirmed caller, and the data confirms it (every Alt-Format table but one seeded lookup has 0 rows).
   *Found in:* `M14-altformat-inventory.md` Open question 1.
2. **[MEDIUM]** **Which external client actually manages Inventory day to day?** Largely resolved as "almost certainly a
   client outside this decompile, most likely the missing desktop host" (Cross-cutting #1) given real,
   recently-touched live data despite zero code-side UI callers across all three client modes — the residual
   question is *which* client, so a rebuild can scope a replacement rather than mistakenly treat Inventory as a
   removal candidate. *Found in:* `M14-altformat-inventory.md` Open question 2; `PROGRESS.md` Open questions log
   item 17.
3. **[LOW]** **What are the actual live label values in the three admin-editable status lookup tables?** Row counts are
   known; the text labels aren't, and matter for confirming whether hardcoded strings elsewhere actually match.
   *Found in:* `M14-altformat-inventory.md` Open question 3.
4. **[MEDIUM]** **What sets `MediaRequestStatus.In_Progress`/`Ready_To_Pick_Up_or_Download`/`Delivered`?** No C# call site and
   none of the 36 traced stored procedures sets any of these — a staff screen not found, or direct DB edits only?
   *Found in:* `M14-altformat-inventory.md` Open question 4.
5. **[LOW]** **Who, if anyone, actually receives `InventoryV2_ReservationGroup.NotificationEmails` when `BeNotified=1`?**
   The storage location is confirmed; no sender code was found. *Found in:* `M14-altformat-inventory.md` Open
   question 5.
6. **[MEDIUM]** **Is `SETTING_AlternateFormat_EnableAlternateFormat` read anywhere as an actual hard gate?** No caller traced;
   if not read, the module is effectively always-on once a student clears the accommodation gate. *Found in:*
   `M14-altformat-inventory.md` Open question 6.
7. **[LOW]** **What does `INVENTORYSYSTEM_TempFilesPath` actually get used for?** Declared, no caller traced. *Found in:*
   `M14-altformat-inventory.md` Open question 7.
8. **[LOW]** **What is `AlternativeFormat.ContactInfo` actually for?** A generic contact shape with zero confirmed
   reader/writer. *Found in:* `M14-altformat-inventory.md` Open question 8.
9. **[HIGH]** **Is Alternative Format actually used at all, or has the portal simply never launched at this institution?**
   Every live table but the seeded status lookup is empty — changes whether a rebuild treats this as a live
   system with data to migrate or a reference implementation to adapt. *Found in:* `M14-altformat-inventory.md`
   Open question 9.
10. **[MEDIUM]** **Does anything actually enforce licensing where `AlternateFormatLicenseRequiredAttribute` hardcodes
    `return true` (BUG-M14-001)?** A genuine access-control gap as written, but a real, populated, generic
    per-product license mechanism also exists — was "Alternate Format" simply never registered as one of its
    product names (an omission) rather than a deliberate no-op? *Found in:* `M14-altformat-inventory.md` Open
    question 10; `PROGRESS.md` Open questions log item 16; Security findings section.
11. **[MEDIUM]** **Were four specific image/download/attachment tables ever actually deployed to this database, or does the
    export simply predate them?** Bears on whether local thumbnail caching, download-audit logging, product
    images, and attached-file storage are silently non-functional right now. *Found in:*
    `M14-altformat-inventory.md` Open question 11.

## M15 — Veterans

1. **[HIGH]** **Where do a benefit counselor and an administrator actually set their status/note fields today?** No web,
   WinForms, or `DynamicScreens` tool referencing the relevant setting/control was found anywhere. *Found in:*
   `M15-veterans.md` Actors and roles, Open question 2; `PROGRESS.md` Open questions log item 21.
2. **[LOW]** **Is the Reports-based username→student-number lookup in `register.aspx` (falling back to Notetaking's own
   setting) intentional reuse, or a copy-paste leftover?** The fallback setting's name has nothing to do with
   Veterans. *Found in:* `M15-veterans.md` Open question 3.
3. **[LOW]** **Are `VeteranDynamicFormIds`/`VeteranImportantAnswers` (zero consumers) genuinely dead leftovers, or does
   some other part of the system expect to populate/read them?** *Found in:* `M15-veterans.md` Open question 4.
4. **[LOW]** **What are the actual VA chapters/program types in use today?** Chapter values live entirely in DB-configured
   lookup rows, not code — can't be confirmed from source. *Found in:* `M15-veterans.md` Open question 5.

## M16 — Forms, surveys and workflows

1. **[MEDIUM]** **Is the session-notes form-approval workflow actually used at this institution, and if so where does the UI
   live?** No caller found for any of the three contracts; all three backing tables are confirmed 0 live rows.
   *Found in:* `M16-forms-surveys-workflows.md` Open question 1.
2. **[LOW]** **Has any institution ever defined a Custom Form through the running application, or was every live row
   inserted directly** (e.g. by TechnoPro during setup) rather than through a traceable UI? No caller found
   anywhere. *Found in:* `M16-forms-surveys-workflows.md` Open question 2.
3. **[LOW]** **Where/when does `Common.DynamicCompiler`'s compiled code for a form's `CSharp_FormLoad/FormSave/Misc`
   actually get invoked during the form's lifecycle?** The compile scenario is confirmed; the invocation site at
   form load/save time was not located in any pass. *Found in:* `M16-forms-surveys-workflows.md` Open question 4.
4. **[MEDIUM]** **Where do staff actually triage Online Form/Survey submissions today?** The manager operations are fully
   implemented and clearly staff-shaped, but no page/controller referencing them was located anywhere. *Found
   in:* `M16-forms-surveys-workflows.md` Open question 5.
5. **[LOW]** **Does Surveys have its own module-enabled/licensing gate mirroring Online Forms'?** Not found in any pass;
   largely moot today since the live `Survey` table has 0 rows. *Found in:* `M16-forms-surveys-workflows.md` Open
   question 6.
6. **[MEDIUM]** **What is the initial `eFormApprovalState` set to, and does "un-approve" really reset it away from
   `Approved`?** If it doesn't, a form could display "Approved" with no valid signature behind it — flagged for
   human verification before treating as a confirmed bug. *Found in:* `M16-forms-surveys-workflows.md` Open
   question 7.
7. **[LOW]** **Is `WorkflowManager`/`WorkflowDAO` truly 100% unused in production, or does some module not grepped by name
   call it?** Zero instantiation sites found anywhere, including inside Vets, which reimplements the same idea
   independently instead of calling this manager. *Found in:* `M16-forms-surveys-workflows.md` Open question 8.
8. **[LOW]** **Confirm the exact `eDynamicFormType` member name(s) behind two DB-confirmed-but-code-unconfirmed table-name
   postfixes** (`Hide`/`Hide2`, most plausibly M01's; a postfix spelled `pie`, most plausibly M08's). *Found in:*
   `M16-forms-surveys-workflows.md` Open question 9.
9. **[HIGH]** **Which generation of the PerStudent dynamic-form edit-history archive is actually authoritative?** Three
   uncoordinated table families exist; the one confirmed reporting view reads the *middle* generation, not the
   largest one (6.3M rows) — confirm with staff/DBA which is current and whether any report is silently reading
   stale history. *Found in:* `M16-forms-surveys-workflows.md` Open question 10.
10. **[LOW]** **Is `LegacyDynamicDataSaveLoadManager` ever actually used by anything beyond its own WCF registration?**
    Related: does the accommodation batch-letter run (M17) or this shim run on a schedule, or are both purely
    staff-triggered? *Found in:* `M16-forms-surveys-workflows.md` CW-M16-013; Integrations and jobs section.
11. **[MEDIUM]** **Is the Online Form/Survey anonymous-submission-plus-raw-SQL-bypass architecture a known, accepted design, or
    an unintended gap?** The raw INSERT itself is safely parameterized (BUG-M16-007, not an injection gap), but
    the same code has a confirmed TOCTOU "once-only" bypass (BUG-M16-008) and non-transactional header+field save
    (BUG-M16-009) — neither reads as deliberate. Whether the residual risk is acceptable is a judgment call for
    staff. *Found in:* `PROGRESS.md` Open questions log item 18.

## M17 — Documents, templates and email

1. **[MEDIUM]** **No UI caller found anywhere for template authoring** (create/update/delete a template or its content).
   Confirm whether this happens via a desktop screen (Cross-cutting #1), direct DB administration by TechnoPro
   support, or not at all. 61 real template rows across 6 groups prove templates are genuinely in active use —
   this doesn't resolve *how* they're authored, but rules out "never turned on." *Found in:*
   `M17-documents-templates-email.md` Open question 1.
2. **[HIGH]** **Does the accommodation-expiry batch letter mailer (`AccommodationBatchLetterEmailsManager.SendLetters`)
   actually run today?** No trigger of any kind was found — if students are supposed to get expiry-warning
   letters, this may be silently broken. *Found in:* `M17-documents-templates-email.md` Open question 2;
   `PROGRESS.md` Open questions log item 19.
3. **[LOW]** **No UI or API reads the `emailhistory` write-only audit log back.** Do staff ever view sent-email history
   (e.g. via a custom Report), or is the log purely forensic? 105,574 rows, no primary key — a large, heavily-
   written log either way. *Found in:* `M17-documents-templates-email.md` Open question 3.
4. **[LOW]** **What does `IMailMergingDoc.GenerateAccommodationLetterForExternalLogicRulesUser`'s "external logic rules
   user" refer to, and when is this path used instead of the normal one?** *Found in:*
   `M17-documents-templates-email.md` Open question 4.
5. **[LOW]** **What is `user/misc/StudentLetters.aspx`'s exact relationship to `AccommodationsLetter(s).aspx`?** *Found in:*
   `M17-documents-templates-email.md` Open question 5.
6. **[MEDIUM]** **Which concrete file-storage backend is actually bound to `IFilesStorageManager` at this institution?**
   Narrowed by live data (the DB-blob path's own tables/procs don't exist, ruling it out) but not fully resolved.
   Chiefly an M22 question, raised first here. *Found in:* `M17-documents-templates-email.md` Open question 6.

## M18 — Reports engine and extensibility

1. **[HIGH]** **Is the WinForms report-builder/parameter-editor stack actually installed and used today?** See Cross-cutting
   #1. Three referenced assemblies are entirely absent from this decompile — confirm whether `ReportFunctions`
   runs against the modern WCF engine in production, or still runs some/all operations through its own
   20,380-line legacy engine. *Found in:* `M18-reports-engine.md` Open questions 1-2; `PROGRESS.md` Open
   questions log item 23.
2. **[BLOCKING]** **Do the report-creation/visibility-gating settings actually gate anything today?** No read site was found
   anywhere; if the WinForms UI is genuinely gone, report creation/execution via direct WCF calls may be open to
   any authenticated user. Tied to who, operationally, is allowed to author/run reports at UVic — sharpened by
   119,337 recorded live executions, not a rarely-hit corner. *Found in:* `M18-reports-engine.md` Open questions
   3, 6, 7; `PROGRESS.md` Open questions log item 22.
3. **[LOW]** **Is `MonitoringLists` a feature UVic has ever configured/used, or has it always been dead?** No UI, manager,
   or DAO for it was found at any point. *Found in:* `M18-reports-engine.md` Open question 4.
4. **[LOW]** **Is `SummaryManagement` (either generation) a feature UVic has ever configured/used?** Generation 1's
   hard-coded demo content ("club management" sample rows) suggests unadapted TechnoPro boilerplate, not a
   removed feature. *Found in:* `M18-reports-engine.md` Open question 5.
5. **[LOW]** **Was per-report charting (`SearchChartInfo`) ever a real, used feature, or is it a vestigial column/table
   pair?** 18 columns of chart config, only 1 live row (the shared default every report currently points at).
   *Found in:* `M18-reports-engine.md` Open question 8.
6. **[LOW]** **Is the `SearchFunctions.FunctionCode`→`SearchFunctionCodes` FK disabled/not trusted, or do most in-use step
   types genuinely fall within its 11 rows against ~156 possible enum members?** 1,058 live `SearchFunctions`
   rows exist. *Found in:* `M18-reports-engine.md` Open question 9.
7. **[LOW]** **Was `SearchInfoArchive` ever a real table later consolidated into other columns, or was the original
   code-only attribution just a reasonable guess the live schema check now corrects?** Low stakes. *Found in:*
   `M18-reports-engine.md` Open question 10.

## M19 — Data sync and integration

1. **[HIGH]** **Does `IUnivDataAccess` actually reach an external university database in any live deployment, or has it
   always pointed at Clockwork's own DB?** Nothing in this decompile ever populates the app-wide cache slot its
   DAO checks first. *Found in:* `M19-data-sync-integration.md` Open question 1; `PROGRESS.md` Open questions log
   item 24.
2. **[LOW]** **Is the `ClockWorkBridge`/`DataSyncBridge.svc` named-pipe process actually deployed/running anywhere?**
   Nothing in this decompile calls its operations, and its two read operations are independently confirmed broken
   anyway (BUG-M19-008) — legacy/retired, or caller simply outside this decompile? *Found in:*
   `M19-data-sync-integration.md` Open question 2; `PROGRESS.md` Open questions log item 25.
3. **[LOW]** **Is `IDataMigration` still used at all** (e.g. by a TechnoPro-internal onboarding tool not in this
   decompile), **or entirely vestigial?** *Found in:* `M19-data-sync-integration.md` Open question 3.
4. **[LOW]** **Is `MergeDuplicateCoursesManager` ever run today** — by a tool not in this decompile, or has duplicate-
   course cleanup simply never been needed? The most thoroughly unreachable non-trivial feature found in the
   whole project (no contract, UI, or job of any kind). *Found in:* `M19-data-sync-integration.md` Open question
   4; `PROGRESS.md` Open questions log item 26.
5. **[HIGH]** **What, operationally, limits who can call `IUnivDataAccess.ExecuteNonQuery` (arbitrary SQL), given zero
   server-side permission checks exist?** Is network access to the WCF endpoint the only real control? *Found
   in:* `M19-data-sync-integration.md` Open question 5.
6. **[LOW]** **Is `RunBatchDataSyncForOldCourses`/`ImportOldCourses` still an active path for some data source, or dead
   legacy from an earlier SIS integration?** *Found in:* `M19-data-sync-integration.md` Open question 6.
7. **[MEDIUM]** **Is the real-world "~4 hour batch sync" specifically the per-student sequential loop traced here, and was
   the dead 4-way-parallel path ever intentionally disabled or just forgotten?** Re-enabling it could be a quick,
   low-risk performance win worth testing even before a rebuild. Also: is `LastDataSyncControlId` already used
   operationally to scope runs to changed students only? *Found in:* `M19-data-sync-integration.md` Open question
   7; `PROGRESS.md` Open questions log item 27.
8. **[LOW]** **Does UVic actually use the `ReportFunctions/ClockWorkDataSync`/`DataSync` subtrees** — a third, WinForms-
   local reimplementation of course-sync types? *Found in:* `M19-data-sync-integration.md` Open question 8.
9. **[HIGH]** **Is the one-way daily sync into the `cal_acoms` schema still running today?** All 6 tables are schema-
   complete (Banner-SIS-shaped columns) but hold zero rows, have no FK relationships to anything, and are touched
   by no stored procedure/view/function anywhere — a sync surface this review cannot trace from either the
   Clockwork-code or Clockwork-DB side. Confirm operationally whether it still runs (a SQL Agent job not in this
   export, a linked-server pull, an external ETL tool), runs elsewhere, or was decommissioned. *Found in:*
   `M19-data-sync-integration.md` Phase 4 findings; Open question 9; `PROGRESS.md`'s unnumbered addendum
   ("`cal_acoms` schema identified...").
10. **[MEDIUM]** **Is the `sp_DataSync_LoadCustomCourses` mismatch (BUG-M19-003) a known, already-worked-around issue, or a
    live latent bug?** If that course-catalog-bootstrap path is ever actually invoked, what currently happens?
    *Found in:* `M19-data-sync-integration.md` Open question 10.
11. **[MEDIUM]** **Do multiple historical `maininfops`/`otherinfops`/`datetimeinfops`/`imageinfops` rows ever actually exist
    for the same (personid, controlid) pair in production?** If so, BUG-M19-002's unscoped `UPDATE` would silently
    overwrite history — worth a direct `GROUP BY ... HAVING COUNT(*) > 1` check against production. *Found in:*
    `M19-data-sync-integration.md` Open question 11.

## M20 — Jobs and scheduling engine

1. **[MEDIUM]** **Is there genuinely no staff-facing screen for `ClockWorkServerJob` administration today?** See
   Cross-cutting #1 — full client-manager plumbing exists and job-type attributes name specific WinForms control
   types, but no such control and no caller of either client-manager exists anywhere in the web/API projects.
   *Found in:* `M20-jobs-scheduling.md` Open question 4.
2. **[MEDIUM]** **Who, operationally, is allowed to create/edit/run/disable jobs, given no permission check exists in code?**
   Informally restricted to a small IT/admin group? *Found in:* `M20-jobs-scheduling.md` Open question 5.
3. **[LOW]** **Were `ProcessKilled`/`StoppedWhileStillRunning`/the per-job `Timeout` field ever functional** (implying a
   "stop a running job" admin action no longer in this codebase), **or always aspirational?** *Found in:*
   `M20-jobs-scheduling.md` Open question 6.
4. **[LOW]** **Is `SynchronizeServerRecurringJobs()` meant to run somewhere this decompile doesn't cover** (a manual admin
   button in the missing desktop client, a startup hook in the Hangfire host), **or genuinely dead code?** *Found
   in:* `M20-jobs-scheduling.md` Open question 7.
5. **[LOW]** **If `ClockWorkDailyJob` is/was live, where was the actual Windows Scheduled Task definition that calls
   `RunDailyJob`?** The export confirms the system ran extensively in the past and is now retired, but can't show
   whether the OS-level trigger entry still exists (now firing into a no-op) or was removed at the same time.
   *Found in:* `M20-jobs-scheduling.md` Open question 3.
6. **[MEDIUM]** **Given the batch-job chain always force-reports `Success` regardless of real outcomes (BUG-M20-001/009), have
   job failures gone unnoticed historically?** Partially confirmed: the most recent 200 execution-log rows are
   100% `Success` — equally consistent with "jobs are genuinely fine" and "failures are real but invisible to
   this exact log" (and BUG-M20-010 shows even that log can silently fail to record a failure). Worth asking staff
   whether e.g. reminder emails or calendar pushes have ever silently stopped arriving. *Found in:* `PROGRESS.md`
   Open questions log item 28.

## M21 — Audit, snapshots and data lifecycle

1. **[MEDIUM]** **Is `ClockWorkAudit` actually run today?** Zero callers were found anywhere (web, WinForms, jobs). Could
   TechnoPro support run it manually during a remote session via a tool not in this decompile? If it does run, it
   currently emails TechnoPro's own address and renders a real accommodation letter as side effects every time
   (BUG-M21-001/006). *Found in:* `M21-audit-snapshots-lifecycle.md` Open question 1; Business rules 3-4; Pain
   points 1-2.
2. **[LOW]** **Does the missing desktop client have a "view appointment history" button, and if so, which of the three
   independent readers does it call?** See Cross-cutting #1. *Found in:* `M21-audit-snapshots-lifecycle.md` Open
   question 2.
3. **[MEDIUM]** **Was either Snapshot mechanism ever used operationally** — e.g. to clone configuration onto a new
   institution's instance, or for disaster recovery — **and is either expected to work today?** Both are fully
   built at the DAO/Core layer with zero WCF contract, UI, or job trigger found anywhere. *Found in:*
   `M21-audit-snapshots-lifecycle.md` Open question 3.
4. **[MEDIUM]** **Is `MarkedForDeletion` planned to be finished, or was it abandoned mid-build?** Practically: does storage for
   exam files, alt-format files, notetaker files, or archived appointments/reports grow unbounded today, since
   confirmed (BUG-M21-013) nothing calls the dispatch factory at all? *Found in:*
   `M21-audit-snapshots-lifecycle.md` Open question 4.
5. **[LOW]** **Why do two near-duplicate generic "who/when" metadata types exist** (one with full person objects and zero
   consumers, one with raw ids and exactly one consumer)? Confirm with vendor/engineering history if available.
   *Found in:* `M21-audit-snapshots-lifecycle.md` Open question 5.
6. **[LOW]** **Were `MarkedForDeletionTypeAttribute`/`MarkedForDeletionRule`** (both completely empty classes) **meant to
   carry per-type configuration data**, mirroring a pattern `ClockWorkAuditTypeAttribute` uses, before work
   stopped? *Found in:* `M21-audit-snapshots-lifecycle.md` Open question 6.
7. **[LOW]** **Which specific M05 appointment-deletion code path writes the `'DEL'` audit-action value, and does any third
   value besides `'PRE'`/`'DEL'` exist?** Partially resolved: the live `DeletedAppointments` view confirms `'DEL'`
   is real and actively queried; the specific C#-side writer wasn't traced. *Found in:*
   `M21-audit-snapshots-lifecycle.md` Open question 7.
8. **[LOW]** **Does `IAppointmentLog`'s production endpoint actually activate over MSMQ, or over a normal WCF binding with
   the MSMQ-shaped DTOs simply unused?** Real MSMQ infrastructure exists and looks purpose-built for it; no
   binding config was found to confirm either way. *Found in:* `M21-audit-snapshots-lifecycle.md` Open question 8.
9. **[LOW]** **What is the `ClockWorkTracking` database used for in full?** Backs this module's one genuinely working
   operation plus unrelated tracking in M04 and M22 — full scope not traced. *Found in:*
   `M21-audit-snapshots-lifecycle.md` Open question 9.

## M22 — Platform and administration

1. **[MEDIUM]** **Is the WinForms desktop admin tool still how UVic manages the `Setting`/`AppSetting` catalog, licenses, and
   server connection info today?** See Cross-cutting #1. *Found in:* `M22-platform-admin.md` Open question 1.
2. **[LOW]** **Are this module's WCF contracts hosted differently from the rest of the product?** Bears on Cross-cutting
   #2 (the still-open WCF-activation-mechanism question). *Found in:* `M22-platform-admin.md` Open question 2.
3. **[LOW]** **Is the confirmed-missing Hangfire bootstrap also meant to run this module's scheduled update work, or is
   update scheduling entirely separate?** *Found in:* `M22-platform-admin.md` Open question 3.
4. **[LOW]** **Is the REST client mode for this module's services actually consumed by any real external client?** See
   Cross-cutting #3. *Found in:* `M22-platform-admin.md` Open question 4.
5. **[MEDIUM]** **Does UVic rely on the "someone else is editing" advisory warning today?** It depends on `IMessaging`
   (confirmed no server implementation), so staff may already be experiencing silent concurrent-edit conflicts
   with no warning ever appearing — worth checking against recent support tickets. *Found in:*
   `M22-platform-admin.md` Open question 5; `PROGRESS.md` Open questions log item 30.
6. **[RESOLVED]** ~~Is the "CAL" product-key check actually enforced anywhere at runtime, or loaded-and-cached but never
   consulted?~~ **RESOLVED 2026-12-09:** yes — both it and `Group.LicensingProductName` have real enforcement
   paths (a 25-page web module-license gate, and a concurrent-session cap via `MembershipManager.
   SetTokenGrantedStatus`); only M14's license gate is genuinely decorative. *Found in:*
   `M22-platform-admin.md` Open question 7 (now resolved); `PROGRESS.md` Open questions log item 29.
7. **[LOW]** **Why was `LicenseSystem_LicenseKeyInfo` created by a 2010-dated update script if no code anywhere
   subsequently reads or writes it?** An abandoned redesign, or a leftover from a different TechnoPro product
   line's update script? *Found in:* `M22-platform-admin.md` Open question 9.

## M23 — Billing/Invoicing

1. **[LOW]** **Is Billing/Invoicing used by UVic (or any TechnoPro customer) at all, through any mechanism outside this
   decompile** — e.g. does invoicing happen through the university's own financial/ERP system, and Clockwork's
   `Invoicing` entities were an abandoned attempt to bring that in-house? Confirmed dead at the code, WCF, UI,
   *and* live-database-schema layers, which narrows this to "does billing happen elsewhere" rather than "is this
   code reachable." *Found in:* `M23-billing-invoicing.md` Open question 1.
2. **[LOW]** **What was this domain actually meant to bill?** The data model never says. Three candidates were considered
   and none could be confirmed by any shared code/enum/table-name evidence: equipment loans (M14's entities carry
   no cost field at all), paid service-provider compensation (M13's rate-of-pay type is thematically similar but
   has zero code connection, and its own write paths are unimplemented stubs), or direct fee-for-service billing
   for accommodations. **Ask accessibility-office staff directly: does UVic bill anyone, for anything, through
   Clockwork, ever?** *Found in:* `M23-billing-invoicing.md` Open question 2; `PROGRESS.md` Open questions log
   item 31 (confirms no invoice/payment-shaped table exists anywhere in the live schema — the "does the table
   exist" half is resolved, the "what was it ever meant to bill" half is not); `PROGRESS.md`'s "Project complete"
   summary.
3. **[LOW]** **Was this ever wired up in an older version and then stripped down to entities + interfaces during a
   refactor, or was it always aspirational and never built further?** The clean, consistent five-interface shape
   weakly favors "started and abandoned" over "never begun" — a guess, not a finding. *Found in:*
   `M23-billing-invoicing.md` Open question 4.
