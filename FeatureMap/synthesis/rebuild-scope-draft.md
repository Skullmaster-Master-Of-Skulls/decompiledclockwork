# Rebuild scope — draft for discussion

**This is a draft for discussion, not a decision.** It proposes an MVP / Phase 2 / drop split based on
usage signals from the Phase 4 live-database export (approximate row counts and last-modified dates,
`FeatureMap/data-model/db-export/06-row-counts.csv` and `07-last-modified-dates.csv`, pulled 2026-11-04),
cross-referenced with the code-level findings from Phase 2/3. **It makes no technology/stack
recommendations** — only what to build, not how. Every item below is evidence-tagged; `[NEEDS-HUMAN]` items
are genuinely undecidable from code + data alone and need a direct answer from staff before being placed in
any bucket with confidence.

Methodology: a module/feature is read as **live** if its backing tables carry substantial row counts and/or
recent `last-modified` activity; **dormant** if it has substantial historical data but no recent activity;
and **never-live** if it has little or no data despite existing in the schema. None of these signals alone
prove a feature is *wanted* going forward — that's what the `[NEEDS-HUMAN]` items are for.

---

## MVP — core, must exist from day one

These carry the largest, most actively-touched data in the system, or are load-bearing infrastructure that
everything else depends on.

| Module | Why it's MVP |
|---|---|
| M01 People/accounts/identity | Foundational identity for every other module. `People`=7,058, `PeopleGroups`=7,404 rows [CODE: `06-row-counts.csv`]. |
| M02 Permissions/settings | Every module reads settings/permissions at runtime; nothing else works without it. `Settings`=3,534, `websettings2`=293 rows backing ~878 live setting codes (per `settings-catalog.md`). |
| M03 Intake/cases/student files | `OtherInfoPS`=106,202, `MainInfoPS`=48,863, `StudentCourseAccommodationRequest`=57,904 rows [CODE: `06-row-counts.csv`] — the student case file is the entry point to the whole accommodations workflow. **Scope the "Intake" sub-feature, not "Cases"**: `people_intake`'s newest row is dated 2022-07-13 — over four years stale — suggesting the public intake pipeline may have stopped receiving submissions; and the separate "Case" concept (`infopc`) has only 3 rows with *zero* people ever attached to one — confirmed built (full parallel WCF/desktop stack) but never really adopted. Both need a direct staff conversation; see Drop list and needs-human items below. |
| M04 Accommodations/requests | The single largest table in the whole system by a wide margin outside pure appointment logs: `MainInfoAccommodationPS`=294,419 rows, `AccommodationsApproval`=31,817 rows [CODE: `06-row-counts.csv`]. This is the core product. |
| M05 Appointments core | The largest tables in the database are here: `Appointments`=323,687, `Attendees`=521,559, `AppointmentMemos`=99,810 rows [CODE: `06-row-counts.csv`]. The operational heart of the system. Two sub-features are fully built in schema but **confirmed zero rows and no real caller**, which makes them cheap, already-designed options rather than net-new scope if the institution wants them: a complete FIFO general-appointment waitlist (distinct from — and more general than — the workshop waitlist columns that are dead at the app layer), and Zoom/Teams-shaped virtual-meeting support (join/start URLs, waiting room). Neither is MVP; both are worth a quick "do you want this" ask rather than silent omission. |
| M06 Availability/rooms/resources | Direct dependency of M05 — appointments can't be scheduled without it. `AvailabilitySchedule`=6,952 rows. (Note: the `Room`/`Seat` seating-chart sub-feature specifically has no confirmed UI caller — see open question 8 / the "needs a decision" list below; the core availability-scheduling part is unambiguously MVP.) |
| M08 Test/exam booking | `Exams`=26,235, `ExamFiles`=12,961 rows [CODE: `06-row-counts.csv`] — one of the heaviest-used sub-systems after core appointments/accommodations. Also the real home of `AccommodationsTest` (225,755 rows) — a previously-undocumented M04/M08-boundary table (per-exam accommodation-selection snapshots) that Phases 1-3 missed entirely since it has no C# stored-procedure wrapper, just inline SQL; found only via the live schema export. **Fix, don't replicate**: the staff booking-grid's `LoadBookingsFull`/`LoadBookingsSmall`/`ClassTestDefinition*` procedures no longer exist in the live database at all — those specific grid views would error out if used today (see Security findings in `PROGRESS.md`). |
| M11 Courses/terms/registrations | `Courses`=202,768, `LUCourses`=151,173 rows [CODE: `06-row-counts.csv`] — course context is required by M04, M08, M12, M13, and M19. |
| M16 Forms/surveys/workflows (the dynamic-forms engine) | Not a standalone feature — it's the generic infrastructure M01/M03/M04/M08/M12/M15 and others are built on (the `MainInfo<X>`/`OtherInfo<X>`/`DateTimeInfo<X>`/`ImageInfo<X>` table family and its screen/control configuration). A rebuild needs *some* answer to this pattern even if the answer is "replace it with typed tables per entity" — it can't simply be dropped. |
| M17 Documents/templates/email | `EmailHistory`=105,574 rows [CODE: `06-row-counts.csv`] — heavy, continuous use; this is the system's entire outbound-communication channel. |
| M18 Reports engine | `SearchInfoExecuteLog`=119,337 rows [CODE: `06-row-counts.csv`] — very heavily used. **Carry the reporting capability forward; do not carry forward the implementation** — the unsandboxed "Execute C#"/arbitrary-SQL design is a genuine security defect (see Security findings in `PROGRESS.md`), not a feature to replicate. |
| M19 Data sync/integration | Course/student data has to enter the system from the institution's SIS somehow; this is an operational necessity. **Consolidate, don't replicate**: of the (at least) four university-connectivity mechanisms found across this project (`FlatFileDataSync`, `UnivDataAccess`, `ClockWorkBridge`, and the newly-found `cal_acoms`/`PKG_CLOCKWORK_LOAD` staging schema), evidence suggests most are dead or dormant — a rebuild should design one clean sync path, not inherit the sprawl. |
| M20 Jobs/scheduling | The job-system migration question is now decisively resolved: the modern `ClockWorkServerJob` system ran again the same day as this export (`LastRunStartDatetime`=2026-11-04), with the most recent 200 execution-log rows 100% `Success`; the legacy `ClockWorkDailyJob`/`WindowsTaskJob` system is confirmed **retired, not merely dormant** — its task table is completely empty, though its result-history tables are intact. Build on the modern system only. **Fix, don't replicate**: the chain force-reports `Success` regardless of real step outcome — any rebuild needs real failure visibility, which the current system has never had. |
| M21 Audit/snapshots/lifecycle | `archive_appointments`=1,642,346 and `AppointmentsModifiedDates`=1,231,830 rows [CODE: `06-row-counts.csv`] — some form of history/audit trail at this scale is clearly load-bearing, not optional. |
| M22 Platform/administration | Every deployment needs configuration/admin capability by necessity. **Fix, don't replicate**: drop the ad hoc raw-SQL re-authentication admin pages (Security findings) rather than rebuilding them as-is. **Correction 2026-12-09**: licensing enforcement itself is *not* vestigial as this row previously claimed — `Group.LicensingProductName`/the "CAL" check have real, live enforcement paths gating 24+ pages and capping concurrent sessions, so a rebuild that wants license-gating needs to carry that behavior forward deliberately, not drop it as dead weight. Only M14's Alt-Format gate (hardcoded `return true`) is genuinely decorative and safe to drop as-is. |

## Phase 2 — real, but not day-one-critical

These have genuine, confirmed usage, but at a scale or role that suggests they can follow after the MVP core
ships, or need UX/workflow rework before they're worth re-implementing as-is.

| Module | Why Phase 2, not MVP |
|---|---|
| M07 Workshops | `AppointmentWorkshops`=28,158 rows but the `Workshops` definition table itself has only **2 rows** [CODE: `06-row-counts.csv`] — a handful of workshop types ran many sessions. Real usage, small surface area. Capacity limits and waitlists are confirmed never enforced in code (open question 9) — worth fixing in the rebuild rather than reproducing the no-op. |
| M09 Reminders/notifications (the reminder-sending part specifically) | Appointment reminders are plausibly load-bearing operationally, but `sp_ChangeAppointmentsReminderStatus` — the only mechanism that could ever mark a reminder as sent — is confirmed **absent from the live database entirely**, so nothing has ever been able to close the loop on a sent reminder. The module's other sub-features are confirmed dead or nearly so: `Communications` doesn't exist in the live schema at all, and `IMessaging`'s duplex/push half has no server-side implementation (a separate, simpler persistence layer for it does exist and has 2 real historical rows, but has no confirmed caller either). Rebuild the reminder-send path (and fix the status-tracking gap); do not reproduce the rest as-is. |
| M10 Calendar sync | Real historical scale (83,236 rows in `AppointmentMappingsClockWorkOutlook`, +85,198 in its GlobalAppointmentId variant, +2,036,750 archived), but **dormant since 2020-09-29** [CODE: `07-last-modified-dates.csv`] — six years with zero sync activity. This was clearly wanted once. Needs a direct "do you still want this" answer (see needs-human list) before committing engineering time; tentatively Phase 2 pending that answer, not MVP, since the institution has operated without it for years already. |
| M12 Instructor portal | Presentation-only over M08/M11/M04 data (no DB tables of its own). The core upload/acknowledgement workflow looks genuinely live (`InstructorPM` dynamic-form tables have 130K+53K rows, `LuCourseInstructor`=35,466 rows) — a legitimate Phase 2 slice once the underlying data modules exist, not a blocker for the MVP core. The alternate-contact-delegation sub-feature specifically is confirmed nearly unused (`lucoursealternatecontact`=1 row, created 2015, never touched since) — the strongest "fully built, never adopted" candidate for simplification in this module; consider dropping it rather than rebuilding it. |
| M13 Service providers (notetaking/tutoring/interpreting) | Confirmed genuinely live but very lightly used: `ServiceProviders`=7 rows, `ServiceProviderRequests`=23 rows [CODE: Phase 4 targeted check]. Worth asking whether this reflects a small program (rebuild faithfully, low priority) or a program held back by the matching-workflow being a stub — either way, not core-path for most users. |
| M14 Inventory (equipment loans) | Confirmed live with real, recent data (`InventoryV2_Product`=142 rows, `InventoryV2_ProductSnapshot`=852 rows, most recently modified 2026-04-07) despite zero UI callers anywhere in this decompile — it's evidently run through a client outside this decompile (most likely the missing WinForms host). Needs a replacement UI either way; not urgent for the web-facing MVP. **Note this is now scoped separately from Alt-Format** (see Drop list) — the two halves of old M14 have the opposite usage profile. |
| M15 Veterans | Serves a specific, smaller student population by nature. The live system already runs entirely on the generic DynamicForms path shared with M03/M16 (no dedicated tables), so most of the engineering cost is already covered by the M16 MVP item — this is really just "add the Veterans-specific screen config," a Phase 2 configuration task more than new engineering. |

## Drop list — confirmed dead; do not carry forward as-is

Each of these is dead at every layer checked (code AND live schema/data), not merely "unreferenced in the
part of the code we read."

| Item | Evidence |
|---|---|
| M23 Billing/Invoicing — the entire module | No DAO, no UI caller, no stored procedure, and now confirmed: no `invoice`/`payment`/`billing`/`taxrule`/`taxamount`-shaped table anywhere in the live schema. The only related object is a `PaymentMethods` lookup table with 3 rows, never read or written by any code found in Phase 2. Planned (hence the domain model exists) but never implemented at any layer, ever. |
| M15's "current" `Vets` data model (`VetsBenefitApplication`, `VetsChapter`, `VetsBenefitApplicationHistory`, `VetsBenefitApplicationStatusDetailNotes`) | These tables **do not exist anywhere in the live schema** — not empty, never provisioned. Stronger than "dead code with unused tables." Nothing to port; the live Veteran system (see Phase 2 list above) is the only real implementation. |
| M13's "current" ServiceProvider model (`spprovider`, `sprequest`, `sprequestcourse`, `sprequestevent`, +7 SP-prefixed lookup tables) | Same pattern as Vets — confirmed **absent from the live schema entirely**. The "legacy"-named tables are the only real implementation (see Phase 2 list above). |
| M09's `Communications` table/feature | Confirmed absent from the live schema (not just unreferenced in code). |
| M09's `IMessaging` (DropBox/secure staff messaging) | No server-side implementation anywhere in the code (open question 12) — effectively already non-functional; formally drop rather than silently carry the dead interface forward. |
| M11's `Departments` table | Confirmed 0 rows — orphaned, as suspected. |
| M06's `Room`/`Seat` seating-chart management stack | No UI caller found anywhere in the code for either role (open question 8). Tentatively drop, but see the needs-human item below before finalizing — a missing UI caller in *this* decompile isn't automatically proof of non-use, given the Inventory precedent. |
| The empty `cal_acoms` schema's current (non-)state | Six tables, zero rows each. Whatever the right call on the *sync itself* turns out to be (see needs-human below), there is nothing in the *current* schema worth porting — it holds no data. |
| M14 Alternative Format (textbook/media conversion requests) — **flagged for a human conversation before actually dropping, see note** | The single most elaborately-built sub-system in the entire codebase — 19 tables, 36+ stored procedures, a full student-facing portal — has **zero rows in every table** except a seeded status lookup. No request, media job, vendor, or publisher has ever existed in this production database. This is the starkest "built, never adopted" case found anywhere in this project; unlike the other drop-list items, the sunk engineering cost here is large enough that it's worth specifically asking whether the institution ever actually offered this service (under this or a different name/process) before writing it off, rather than treating the code-silence as the whole story. |
| M03 "Case" concept (`infopc`/`InfoPCPeople`, distinct from student Intake) | A full parallel data model and WCF/desktop UI exists, but only 3 case rows exist in production and not one person has ever been attached to any of them. Built, essentially never adopted — recommend confirming with staff before committing any rebuild effort here. |

## Needs a human decision before scoping

These have genuinely ambiguous or contradictory signals. Don't place engineering estimate against any of
these until someone with institutional knowledge weighs in.

| Item | The contradiction | What to ask |
|---|---|---|
| CAL ACOMS sync (`cal_acoms` schema / `PKG_CLOCKWORK_LOAD`) | `CLOCKWORK_FEATURE_MAP_PLAN.md` names this as a **known current pain point** ("one-way daily sync into CAL ACOMS"), and the schema's columns (`spriden_id` — a Banner SIS column name, `term_code`/`course_number`/`section_number`) confirm it's a real integration, not legacy cruft — but all 6 tables currently hold **zero rows**, have **zero foreign-key constraints to anything**, and — checked directly — appear in **zero stored-procedure/view/function bodies anywhere in the live database** and zero first-party C# code. This export can't see trigger definitions, so a trigger-based write path isn't fully excluded, but no other SQL-side mechanism is visible at all. | Does this sync still run today? If yes, how — nothing found on the Clockwork side writes to this schema, so either a trigger does it invisibly, or the real pull happens from the Oracle/CAL ACOMS side directly against some other source. If no, when did it stop, and is it still wanted? |
| M10 Calendar sync | 83,236+ rows of real historical sync activity, but dormant since **2020-09-29** — six years. | Was this intentionally turned off, or did it silently break (note: M10 also has a disabled-TLS-certificate-validation security finding — a credential or cert expiry around that date is a plausible cause)? Is it still wanted? |
| M20 job failure visibility | The most recent 200 execution-log rows are 100% `Success`, but the code force-reports `Success` regardless of a step's real outcome — a clean log doesn't rule out real, invisible failures. | Have staff ever noticed reminders, syncs, or other scheduled work silently not happening? |
| M06 Seat/Room seating-chart management | No UI caller found in this decompile (same signal that, for Inventory, turned out to mean "used via a client outside this decompile," not "unused"). | Are exam-room seat layouts configured through Clockwork at all, by any client, or through some entirely separate process? |
| M13 service-provider/notetaker/tutor matching | The underlying SQL-level matching functions (`ActiveServiceProvidersByCourse`, `AssignedServiceProvidersByCourse`, `sp_ServiceProviders_PotentialByCourseWithAssigned`) are real, correct, and complete — but every C# bridge found to them is itself either a dead stub (`ServiceProviderOriginalProviderManager.LoadProvidersByProviderTypeAndDate` throws `NotImplementedException`) or entirely absent (the stored proc has zero C# callers at all). Net effect is unchanged from the original finding — still effectively a stub end-to-end — just confirmed one layer deeper, with the DB-side logic being real and reusable if a rebuild wants it. | Is matching done manually today, or does the undecompiled WinForms desktop client call this SQL-level logic directly (bypassing the web/API C# entirely)? |
| M07 Workshop capacity/waitlists | Code confirms these are never enforced. | Do staff currently manage capacity/waitlists manually outside the system, or has this simply never been needed? |

## Cross-cutting design issues that apply regardless of scope

These aren't module-inclusion decisions — they're design defects present throughout whatever gets rebuilt,
and should inform *how* the MVP is built even though this document makes no technology recommendations:

- **"Built but bypassed"**: a fully-built modern service layer exists for a large share of features with
  zero live callers, while production traffic runs through raw hand-written SQL instead (found in 15+ of 23
  modules). A rebuild should not assume an existing abstraction layer was ever validated in production.
- **10 separate, non-interoperating permission-enforcement mechanisms** and **4 uncoordinated settings
  stores** — see `cross-cutting/permissions-model.md` and `cross-cutting/settings-catalog.md`. Any rebuild
  needs exactly one of each, by design, from the start.
- **Security defects that must not be carried forward as-is**: unsandboxed "Execute C#"/arbitrary-SQL report
  steps with no permission checks (M18), the same pattern in `IUnivDataAccess` (M19), no permission check on
  job scheduling (M20), disabled TLS certificate validation for calendar sync (M10), a hardcoded-`true`
  license/authorization gate (M14), a fail-open plaintext password fallback with no brute-force lockout
  (M01), and two ad hoc raw-SQL re-authentication admin pages that bypass the permission system entirely
  (M22). Full detail in `PROGRESS.md`'s Security findings section.
- **Two more defects found during Phase 4's live-schema pass, confirmed as current, not historical**: the
  `dbo.InstructorAllowed` per-course permission bitmask check was found commented out as of a database
  change dated 2026-10-08 (days before this export) — every instructor is currently treated as allowed for
  every permission type, confirmed independently two ways; and the staff test-booking grid calls stored
  procedures that no longer exist in the live database at all, so that specific grid would error out if
  used today. Neither should be carried forward silently — confirm intent on the first, and fix the second
  outright regardless of intent (there's no scenario where a missing procedure is the right behavior).
- **A latent data-integrity defect in the intake-sync procedures** (M19): the four `sp_DataSync_
  dataSyncIntakeData_*_InsertOrUpdate` procedures select the most recent historical row via `ORDER BY
  dataid DESC` but then run their `UPDATE` with no `dataid` filter — if a person ever accumulates more than
  one historical row for the same field, every one of them would be silently overwritten, not just the
  latest. Worth a real fix, not a faithful port, if intake sync is rebuilt.
- **Single-tenant per deployment** (confirmed — no tenant/institution column found anywhere): a rebuild can
  simplify by dropping any multi-tenancy abstraction the current system doesn't actually use, unless there's
  a business reason to add real multi-tenancy that didn't exist before.

---

*Compiled from Phases 1-4 evidence; revised 2026-11-05 after Phase 4 step 3 (the 23-module DB-fold-in pass)
landed, which is where the M14 split, the `AccommodationsTest`/Cases/Alt-Format findings, and the two newly
confirmed live defects came from. Update again once Phase 5 (UI/role journeys) and Phase 6 (verification)
are complete — some `[NEEDS-HUMAN]` items above may resolve once those land.*
