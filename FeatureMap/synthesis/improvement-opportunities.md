# Improvement opportunities (Phase 7)

Pain points collected from all 23 modules, the known institutional issues named in the governing plan
document itself, and the cross-cutting architectural patterns found repeatedly across Phase 2-4. This feeds
`rebuild-scope-draft.md`'s cut/keep/fix decisions directly — nothing here is new evidence; it is a
consolidation of findings already recorded in `FeatureMap/PROGRESS.md` and each `FeatureMap/modules/Mxx-*.md`
file, which remain the source of truth for the underlying evidence.

## 1. Security findings (carried forward verbatim — flag for the institution before any rebuild is scoped)

These are genuine security weaknesses, not architecture/cleanup observations. See `PROGRESS.md`'s "Security
findings" section for full detail.

1. **Reports engine (M18)**: "Execute C#" report steps have no sandboxing at all (no AppDomain isolation, no
   code allow-list) — a script can import `Databases`/LDAP/filesystem assemblies freely. **Zero server-side
   permission checks exist on any of `IReport`'s 35 WCF operations (corrected 2026-12-09 from 26)** — any authenticated caller can
   create, edit, delete, or run any report, including ones with full raw DB write access.
2. **Calendar sync (M10)**: TLS certificate validation is unconditionally disabled for all Exchange EWS
   calls. A failed delegate-permission check falls back to treating partial read access as proof of write
   access too.
3. **Alt-Format (M14)**: the student portal's "licensed" authorization gate (4th of 4 stacked checks) is
   hardcoded `return true` — a permanent no-op.
4. **People/accounts (M01)**: native password verification falls back to plaintext comparison if the
   hashing provider throws (fails open, not closed). No brute-force lockout enforcement found despite
   `PasswordPolicy` fields existing for one.
5. **Data sync (M19)**: `IUnivDataAccess.ExecuteNonQuery` accepts arbitrary caller-supplied SQL with zero
   validation and zero permission check, defaulting to Clockwork's own production database.
6. **Jobs (M20)**: no permission check anywhere on `IClockWorkServerJob`/`IDailyJob` operations (create,
   schedule, run-now any job — including one job *type* that executes arbitrary admin-supplied raw SQL).
7. **Systemic pattern, M18/M19/M20/M22**: none of these modules' most powerful operations (arbitrary SQL/C#
   execution, job scheduling, `IWebSettings`/`ILicensing`/`IUpdater`/`IServerCache`/`IMiscTableSettings`) has
   any server-side permission check. Treat as one systemic gap, not four separate ones.
8. **Platform/admin (M22)**: two admin web pages (`admin_settings_update.aspx`, `admin_settings_report.aspx`)
   implement their own ad hoc raw-SQL re-authentication, bypassing the real permission system entirely —
   one of them lets an authenticated admin run *any* report id with arbitrary parameters this way.
9. **Live authorization regression (M11/M12)**: the live scalar function `dbo.InstructorAllowed` had its
   per-course `ePermissionForCourse` bitmask check **commented out in a schema change dated 2026-10-08**
   (days before the Phase 4 export), confirmed two independent ways. Every instructor is currently treated
   as allowed for every permission type regardless of configured access level. The sibling
   `dbo.AltContactAllowed` function was *not* touched. `[NEEDS-HUMAN]`: confirm with staff/vendor whether
   this was deliberate.
10. **Live production bug (M08)**: the staff test-booking grid's read methods hard-code calls to
    `sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`/`ClassTestDefinition*` — **none of which exist in
    the live database** — confirmed against the complete live object inventory. That part of the UI would
    throw a SQL error if invoked today.

## 2. Known UVic institutional pain points (named in the governing plan before this project started)

- **"The batch student/course sync takes about 4 hours because each student is synced one at a time."**
  Confirmed with code-level precision (M19): the sync loop is hardcoded per-student sequential, running two
  full Reports-engine executions per student; a working 4-way-parallel alternative
  (`DoDataSyncWithParallelProcessing`) sits unused in the same class, behind a dead `UseSingleThread` flag.
  Re-enabling it could be a quick, low-risk performance win worth testing even before a full rebuild.
- **"One-way daily sync into CAL ACOMS via `PKG_CLOCKWORK_LOAD`."** A `cal_acoms` schema (6 tables,
  Banner-SIS-shaped columns including `spriden_id`) was found in the live database, matching this
  description exactly — but **all 6 tables have zero rows right now**, and zero code or live SQL object
  anywhere references this schema. `[NEEDS-HUMAN]`: this contradicts the "currently running" framing of the
  known issue; ask staff directly whether the sync still runs, runs elsewhere, or was decommissioned.

## 3. The dominant cross-cutting pattern: "built but bypassed"

A fully-built modern layered stack (WCF contract → service manager → `Common.Core` manager → DAO, often
with WinForms/REST/client-manager proxies too) exists for a feature, but has **zero confirmed callers**
anywhere — while the actual live UI bypasses the whole stack and talks to the database with raw,
hand-written SQL instead. Confirmed in 15+ of 23 modules (see `PROGRESS.md`'s "Cross-cutting pattern"
section for the full module-by-module list). **Working hypothesis**: the modern layered stack represents an
in-progress, largely-stalled rewrite effort, with the original WinForms-era or early-web-era code paths
still carrying production traffic. For a rebuild: never assume a feature's "proper" service-layer
implementation reflects what's actually running — always find and trust the code path with a confirmed live
UI caller or confirmed live DB activity (Phase 4's row counts settled several of these where code-level
"caller" signals were ambiguous or even actively misleading — e.g. Inventory is live despite no code caller
at all; Alt-Format has a caller but zero real usage).

A named sub-pattern: **byte-identical unbuilt WinForms/web control-library scaffold** masquerading as real
controls — found in M12 (`Common.UI.Web.Instructors.Controls`), M13 (`Common.UI.Web.Notetaking.Controls`),
and effectively M23 (zero implementations for any of 5 manager interfaces, not even stub exceptions).

## 4. Duplicated / parallel implementations (consolidation targets for a rebuild)

- **Permissions**: 10 separate, non-interoperating authorization mechanisms confirmed across the whole
  project (see `cross-cutting/permissions-model.md`) — most non-staff roles (Instructor, Alt Contact,
  Notetaker, Veteran Counselor/Administrator, Alt-Format Volunteer, Report author) are **not subject to the
  central permission system at all**.
- **Settings/configuration**: 4 real, mostly-uncoordinated settings stores (`OldUserSetting`, `misc`/
  `eMiscCode`, the modern `Setting`/`websettings2` catalog, `MiscSafe`) plus one misleadingly-named lookup
  helper.
- **Service providers**: 5-6 parallel representations of "service provider" across three rewrite
  generations (WinForms-era raw ADO, legacy layered WCF, current layered WCF — entirely unimplemented stubs
  — plus two web-side static ADO helpers), none of which cleanly replaced its predecessor.
- **Test/exam auto-booking**: 2-3 independently-maintained, nearly-full copies of the same booking
  algorithm (`Booker.cs` ~2,250 lines, `AutoBooker2Manager` ~2,900 lines, plus a third copy in
  `ClockWorkWebAPI`), switched by one boolean setting.
- **Email mechanisms**: three apparent mechanisms resolve to one live engine (TPMailMan → MailBee.NET) plus
  two dead branches (a WinForms-only Outlook-compose helper, an unused `MeetingRequest` class).
- **Document-merge pipelines**: one live Aspose-based pipeline; a structurally identical `Common.DAO.*`
  family is entirely dead; Spire.Doc is used only for mailing labels, not the main merge path.
- **"A student fills in a configurable form"**: three separate mechanisms do this (general Dynamic Forms,
  the Online Form/Survey self-service wrapper, and the legacy hard-coded "Form A/B/C" pattern) with no
  shared validation/status-transition model between them.
- **Appointment history/audit**: three independent, overlapping, uncalled history readers exist over the
  same `AppointmentLog`-written data, plus two separate, entirely unreachable Snapshot export/restore
  mechanisms, plus a near-unused generic `ModificationHistoryItem` mechanism used by exactly one entity.
- **Availability**: two unconnected models (v1 per-date windows, used by Tutoring/exam-room availability;
  v2 discrete time-blocks, desktop-client-only) serve different live consumers rather than one superseding
  the other — not itself a bug, but a rebuild should decide whether both shapes are still needed.

## 5. Correctness / data-integrity bugs (confirmed in code, several reinforced by the live DB export)

1. **M20 Jobs**: the batch-job chain swallows every per-step exception and always force-writes
   `LastRunStatus=Success` regardless of the step's real outcome — failures are invisible except in a
   separate execution-log table.
2. **M19 Data sync**: the intake-to-account field-copy procedures pick the newest historical value by sort
   order but then `UPDATE` with no row-id filter — a latent risk of silently overwriting more history than
   intended, in a path confirmed to run on every finalized intake registration.
3. **M04 Accommodations**: `caching_AccommodationsModified` has a copy-paste bug — it unions the same
   archive table three times and never references two other real archive tables, silently missing their
   "last modified" signal.
4. **M05 Appointments**: the waitlist "skip" action always records an empty rejection reason instead of the
   real computed message (`skippedreason` is always written empty).
5. **M09 Reminders**: the only stored procedure that could ever mark a reminder "sent"
   (`sp_ChangeAppointmentsReminderStatus`) does not exist in the live database — the feature cannot be
   restored by re-wiring code alone; the procedure itself would need to be created from scratch.
6. **M13 Service providers**: `MergeDuplicateRequestsForTwoStudents` writes to the legacy
   `serviceproviderrequests` table from inside the *current* model's merge method — moot in practice since
   the current model's own table (`sprequest`) doesn't exist live at all, but still a design confusion worth
   fixing if the legacy model is kept.
7. **M22 Platform/admin**: `LicensingSystem_ProductInfo`, a table name referenced by one DAO method, does
   not exist in the live database — would throw if that specific method were ever called.
8. **M12 Instructor portal**: a scaffolded password-reset-by-token mechanism (`UserInstructor.token`/
   `tokenexpiry`) was never finished — the token is read and then discarded unused.
9. **M05 Appointments**: a student-booking rule class reports the wrong `RuleType` (copy-paste from the
   no-show rule), silently running validation in the wrong phase — currently harmless but a latent trap.
10. **M17 Documents**: a constructor bug silently discards every template-group's declared email-vs-document
    type; `emailtemplates`' physical columns have drifted badly from their names (the "attachments" column
    holds the subject; the "warning" column holds attachments XML).
11. **M07 Workshops**: no server-side capacity enforcement in either implementation — `MaxAttendeeCount` is
    faithfully stored but never checked against the live attendee count before an insert (a genuine race
    condition); three facilitator/apply/post-survey pages are fully built but 100% unreachable due to a
    one-line redirect bug.
12. **M14 Alt-Format/Inventory**: no double-booking protection for equipment loans/reservations (bare
    inserts, no overlap check, no DB constraint backstop); overdue-loan detection exists in code but has no
    scheduled job, reminder, or UI caller, so overdue equipment would silently sit overdue forever.
13. **M19 Data sync**: `sp_DataSync_LoadCustomCourses`'s live body has drifted entirely from its name —
    it returns an unrelated People listing (dated 2014), not course-staging data, a defect confirmed only by
    reading the live procedure body in Phase 4.

## 6. Per-module pain points (full detail, carried from each module's own "Pain points and improvement
ideas" section — see the cited module file for complete evidence)

### M01 — People, accounts and identity
- Two parallel "is logged in" mechanisms (ASP.NET session vs. Identity/OWIN cookie) double session state for
  no functional benefit.
- Password-policy fields exist but are never enforced for the native login path; native password validation
  degrades to plaintext comparison on a hashing-provider failure (also listed under Security findings).
- Two separate "is admin" concepts (hard-coded group id 10; WinForms `Role.Id==10`) bypass
  `UserPermissionEnum` independently.
- `GetStudentAccommodationExpiryDate`/`IsStudentsAccommodationsExpired` are `NotImplementedException` on a
  live-looking `IPeople` contract.
- Person/group search loads *all* rows into memory and filters client-side rather than pushing the
  predicate into SQL.

### M02 — Permissions and user settings
- Three independent, non-interoperating permission mechanisms (expanded to 10 across the whole project —
  see §4 above).
- An enum value's sign implicitly sets its default-allow/default-deny polarity — undocumented, error-prone.
- Group-permission updates don't proactively invalidate member caches (up to 10 minutes of stale "allowed").
- A fully-built, entirely-unused parallel settings data model (`UserSetting`/`LookupUserSetting`/etc.) was
  left in the codebase with no cleanup.

### M03 — Intake, cases and student files
- Two independent, non-interoperating "Case" implementations (modern `ICases` stack, uncalled; real desktop
  `CaseDetail` UI, raw ADO).
- The entire "Action Plan" feature (legacy and newer-looking models alike) is unreachable dead code.
- Intake conversion failures (legacy/course data sync) are swallowed as warnings — the account is created
  regardless, with no retry or staff notification.
- File items are stored as a single packed/delimited string per (student, control) row — no support for
  concurrent edits.
- Case "status" is resolved by `LIKE '%status%'` caption matching — renaming a control's caption silently
  breaks status lookup.
- No secondary indexes on any Intake/Case table beyond the clustered PK despite repeated filtering on an
  encrypted column.

### M04 — Accommodations and requests
- Two independent "approved" concepts with no confirmed reconciliation (a per-value flag vs. the
  per-request status).
- The missing-instructor-email retry path is fully implemented but has no caller — students can end up
  permanently stuck.
- Every request audit-log write is a detached, unawaited `Task.Run`.
- Self-reg's copy-to-course step always deletes-then-recopies from the template, silently destroying manual
  per-course overrides.
- Three independent, slightly-different SQL implementations of "resolve accommodations" exist live, with no
  confirmed caller for two of them.
- Nobody has ever recorded *who* approved an accommodation request despite 57,904 live requests — the
  tracking columns have zero code references anywhere.

### M05 — Appointments core
- Self-service booking "channels" are hand-maintained XML blobs with no referential integrity to the
  availability schedule they name.
- Free-time search is a naive linear scan, hard-capped at 100,000 iterations as a blunt safety valve.
- The booking-rule plugin mechanism resolves classes via a hard-coded namespace string + reflection, with no
  compile-time safety.
- The fast-load cache re-derives semester boundaries with hard-coded month constants, duplicating M11's
  proper configurable `AcademicTerm` concept.
- A fully-built FIFO appointment waitlist and Zoom/Teams-shaped virtual-meeting support both show zero rows
  and no real callers (built, never used).

### M06 — Availability, rooms and resources
- The entire `Room`/`Seat`/`SeatCollection`/`Forest*` stack has no confirmed UI consumer and 0 live rows.
- v2's overlap guard fails silently (a `WHERE NOT EXISTS` insert drops an overlapping block with no error
  returned).
- No authorization check exists anywhere in this module's service layer — any caller reaching the WCF
  endpoint can read/write any person's or room's availability.

### M07 — Workshops
- Two unconnected implementations of the same feature (modern WCF "Path A"; raw-SQL `user/workshop2`
  "Path B") coexist without calling each other.
- No server-side capacity enforcement anywhere (see §5 item 11).
- Settings-namespace confusion: `WORKSHOPS_*` vs `APPOINTMENTBOOKING_*` gate the same behaviour
  inconsistently.

### M08 — Test/exam booking and proctoring
- Two to three complete, independently-maintained copies of the auto-booking algorithm (see §4).
- Four extra-time percentage methods compute mathematically equivalent results from differently-scaled raw
  input — a common source of institution mis-configuration.
- Over 150 near-duplicate settings mirror each other across `TESTBOOKING_*`/`EXAMBOOKING_*` namespaces.
- Custom-SQL eligibility checks and a `CustomTestBookingRulesClass` hook point let an institution inject
  arbitrary executable logic via a setting value.
- A migration to a consolidated booking-grid query was started and abandoned mid-way: the old stored
  procedures the live C# still calls have since been dropped from the database (see Security findings #10).
- An entire predecessor "TestBooking" product schema (6 tables, 4 views, all confirmed 0 rows) was never
  cleaned out of the live database.

### M09 — Reminders, notifications and alerts
- Four independently fully-built modern stacks (`AlertTrigger`, `AppointmentsReminder`, `DropBox`/
  `IMessaging`, `Tasks`) have no confirmed caller anywhere in the UI layers. Phase 4 nuances this: `Tasks`/
  `Messaging_AttachmentDropBox` carry small real historical data; `AlertTrigger` and the reminder-push side
  show zero evidence of ever running.
- `IMessaging` has no server-side implementation class anywhere — the only one of 170+ WCF contracts with
  none found.
- Appointment reminders can never be marked "notified" — the backing procedure doesn't exist live (see §5
  item 5).
- The `Notifications` dashboard card silently fails every page load (`CardLoaderNotifications` doesn't
  exist).

### M10 — Calendar sync
- No discoverable trigger for the entire feature — sync-frequency settings are defined and parsed but never
  consulted by any scheduler found in the source.
- TLS validation disabled; delegate-permission fallback (see Security findings #2).
- Every per-row exception inside the fast-sync and unique-id-backfill loops is caught and silently
  discarded with no logging.
- The mapping table's schema is permanently Exchange/"Outlook"-flavoured even when used for Google
  mappings.

### M11 — Courses, terms and registrations
- `Department` is fully-built dead code (0 live rows, zero callers, zero WCF contract);
  `IDepartmentDAO.GetDepartments()` is literally unimplemented.
- `Term`/`Duration` are un-normalized free text on every course row instead of a foreign key, across
  ~151,000 course rows.
- Near-identical ~40-line SQL text is copy-pasted six-plus times across two query-storage classes.
- No permission/authorization check was found at the service-manager layer for any operation in this
  module.

### M12 — Instructor portal
- An entire planned control-library project (11 byte-identical scaffold classes) was abandoned in favour of
  rebuilding the same screens directly as WebForms pages.
- The self-service password-change screen writes to a column the active auth path appears not to read.
- The "has the date/time changed" check for a second notification email is computed client-side from
  page-load hidden fields, not by comparing against the database at submit time.
- The alternate-contact delegate feature and the plain multi-instructor feature are structurally identical
  but have wildly different real-world adoption (35,466 rows vs. 0) — a strong simplification candidate.

### M13 — Service providers (notetakers, tutors, interpreters)
- Five to six independent, overlapping representations of "service provider" (see §4).
- The current "SP" model's entire generic CRUD/matching surface is unimplemented stub code, and its tables
  were never even provisioned live.
- The actual automatic service-provider-matching algorithm — the core idea the abstraction is built around —
  was never implemented in either generation.
- Despite extensive upload/download machinery, the live database shows **zero lecture notes have ever
  actually been uploaded or downloaded**.
- Tutor/tutee "active"/"authorized" status is a configurable-but-optional flag — if never configured, every
  member is implicitly treated as authorized ("secure by configuration, not by default").

### M14 — Alternative format and inventory
- Whole-feature "dead" staff UI, twice over, at a larger scale than any other module (see §3).
- No double-booking protection for equipment (see §5 item 12); overdue-loan detection has no scheduled job
  or UI caller.
- Permission checks are inconsistent across write operations — only `DeleteProduct` enforces
  `IsInventoryAdmin`.
- Two deprecated stored procedures, headed `-- DEPRECATED!!!` in the database itself, are still live next
  to their "2" replacements and were never dropped.
- Silent result truncation in catalog search (`TOP(100)` with no paging, no indication results were cut
  off).

### M15 — Veterans
- An entire fuller, architecturally cleaner model ("Model B") was built — own tables, step enum, Custom
  Forms integration, staff screener/certifier fields — and never wired up; its one entry point has no
  caller, so nothing downstream can ever run.
- Approval/denial is detected by case-insensitive substring match on free-text status display text in two
  independent places.
- The live wizard's step-unlock logic has no persisted audit trail — it recomputes everything from current
  data with no record of who set a status or when.

### M16 — Forms, surveys and workflows
- Two fully-built, zero-caller feature surfaces (Custom Forms authoring CRUD; the entire Workflows engine).
- Public self-service submission pages bypass their own application's layering with raw inline `INSERT` SQL.
- Three different mechanisms exist for "a student fills in a configurable form" (see §4).
- Status fields have no enforced transitions — staff can jump a submission to any status from any other.
- 5 of 7 bare `per*data` table/view names a DAO references don't exist live at all (only the `*2`-suffixed
  counterparts do) — if the C# genuinely queries the bare names, those existence checks are silently broken
  today.

### M17 — Documents, templates and email
- A constructor bug and column-name drift on `emailtemplates` (see §5 item 10).
- Two structurally identical Aspose-based merge implementations exist; one family is entirely dead.
- The batch accommodation-letter-expiry mailer is fully implemented against real settings/SQL but has no
  confirmed trigger of any kind.
- The email-history audit log is write-only — one `LogItem` method, no load/query counterpart, despite the
  data being encrypted as if meant to be retrievable.
- `MailMergingManager` is a single ~7,100-line class with on the order of 250 near-identical switch
  branches — a maintainability concern independent of correctness.

### M18 — Reports engine and extensibility
- No server-side authorization on any report operation; "Execute C#" has no real sandbox (see Security
  findings #1).
- Two unrelated, disconnected generations of `SummaryManagement` exist with zero bridge between them, one
  shipping non-Clockwork demo data in a production assembly.
- `MonitoringLists` is fully shaped down to the serialization layer and then abandoned — no manager, DAO,
  service, or caller anywhere.
- Report parameters for the one web runner page travel in the URL query string.

### M19 — Data sync and integration
- The 4-hour batch sync's precise code explanation (see §2).
- All three Phase-1 "university connectivity" mechanisms are dead/unreached — real SIS connectivity runs
  entirely through the Reports engine.
- `IUnivDataAccess` arbitrary SQL execution (see Security findings #5).
- `MergeDuplicateCoursesManager` is the most thoroughly unreached non-trivial feature found in the whole
  project — not just a UI gap but a complete absence of any WCF contract, service, client-manager, or job.
- `RemoveLookupCourse`'s "remove" disables triggers and shifts dates 20 years into the past rather than
  deleting — bypasses whatever change-tracking those triggers exist to enforce.

### M20 — Jobs and scheduling engine
- `LastRunStatus` is not trustworthy (see §5 item 1).
- A genuinely interrupted run (worker crash) has no terminal state at all — stays `Running` until the next
  run overwrites it.
- `IsSystemJob` has no protective effect — a vendor-shipped job can be edited/disabled/deleted through the
  same generic API as any staff-created one.
- `SynchronizeServerRecurringJobs()` is fully implemented, logging-rich, self-healing code with zero
  callers.
- The Hangfire bootstrap that makes any of this actually execute could not be located anywhere in this
  255-folder decompile, even though live data proves the scheduled work does run — it exists entirely
  outside this decompile.

### M21 — Audit, snapshots and data lifecycle
- `ClockWorkAudit`'s accommodation-letter check is not a dry validation — it renders a real PDF mail-merge
  using a hardcoded dummy `PersonId=1` every time it runs, touching real data if that id is a real person.
- `eAppointmentModifiedItemType` defines far more change-types than `AppointmentLogDAO` ever persists (5 of
  11 changed-columns tracked) — a date/time move or no-show mark is invisible to every history viewer.
- 9 of 10 `MarkedForDeletionImplementations` type-handler classes don't implement their own interface — the
  factory's cast would throw `InvalidCastException` for any of them.
- The generic `ModificationHistoryItem` mechanism is used by exactly one entity out of ~1,375 in the domain
  model, and even that usage is never displayed in the web UI.
- Both Snapshot export mechanisms (SQL-script and binary) are fully built at the DAO/Core layer but have no
  WCF contract, UI, or job trigger anywhere.

### M22 — Platform and administration
- Four independent, uncoordinated code paths write the identical `misc` table.
- **Corrected 2026-12-09**: `Group.LicensingProductName` and the server-startup "CAL" license cache are
  **not** vestigial — both have real, live enforcement paths (`LicensingProductName` gates 24+ `ClockWorkWeb`
  pages; the cached "CAL" value caps concurrent sessions). Only M14's Alt-Format license gate is genuinely
  decorative (hardcoded `return true`) — see `modules/M22-platform-admin.md` Pain points.
- `CacheClusterFull`'s name promises a distributed cache; the actual implementation is a single in-process
  `Dictionary` with no cross-instance coordination.
- Server connection info comes from the Windows registry rather than the database or a config file — an
  unusual, easy-to-miss deployment dependency.

### M23 — Billing/Invoicing
- `InvoiceItem.Quantity` is captured but never used in any cost calculation — both `Subtotal()` and
  `TotalCostWithTaxes()` would ignore it entirely if this module were ever exercised.
- The whole module should be treated as a reference sketch of a plausible shape only, never exercised
  end-to-end — its untested assumptions (single currency, no refund/void/credit-note concept) should be
  revisited, not inherited, if the institution wants real billing in the rebuild.

## 7. Functional gaps worth a deliberate rebuild decision (not bugs — things that were apparently intended
but never finished)

- Interpreter/captioning services were planned from the earliest schema (`eServiceProviderType.Interpreter`/
  `Real_time_captioner`) but never built (M13) — a real gap, not a removed feature.
- Appointment reminders cannot be delivered end-to-end today in any form found in this decompile (M09) —
  if UVic relies on reminders arriving, confirm what mechanism (if any) actually sends them.
- No automatic service-provider matching exists anywhere (M13) — matching is, and should be assumed to
  remain, a manual staff process.
- No seating-chart management reaches any UI (M06) — confirm how exam-room seating is actually configured
  today before assuming it needs rebuilding as-is.
