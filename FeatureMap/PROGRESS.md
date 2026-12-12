# Clockwork Feature Map — Progress

Last updated: 2026-12-09 (session 6) — **all 7 phases complete; Phase 8 run once (session 4) and independently
re-verified twice (session 5's 6-agent spot pass, and session 6's full-coverage pass below).**

## Phase status

| Phase | Status | Notes |
|---|---|---|
| Phase 1: Orientation and inventory | **done** | See `00-assembly-map.md`, `01-domain-inventory.md`. Added M23 (new module). |
| Phase 2: Module deep dives | **done** | All 23 modules complete, 761 features catalogued (CW-M01-001 through CW-M23-006). See module checklist below. |
| Phase 3: Cross-cutting concerns | **done** | All 8 `cross-cutting/*.md` files done, `settings-catalog.md` finalized. See session log for the headline findings (10 non-interoperating permission mechanisms; 4 settings mechanisms; single-tenant-per-deployment; vestigial licensing). |
| Phase 4: Data model reconstruction | **done** | DB export landed 2026-11-04 (`data-model/db-export/`). All 23 module files updated with confirmed live-schema ER diagrams, entity<->table mappings, and DB-sourced business rules (8 batched subagent passes, see session log). Global `data-model/erd.md` assembled. Dozens of previously-undocumented tables/procs/views/functions folded in; several major findings (see Security findings and session log). |
| Phase 5: UI and role journeys | **done** | `ui/screen-inventory.md` (235 screens/entry-points across 23 modules), `ui/role-journeys.md`, `ui/walkthrough-checklist.md` all written 2026-11-05 (session 3). |
| Phase 6: Verification | **done** | `coverage-report.md` and `verification-log.md` written 2026-11-05 by a fresh subagent that did not write the map, per plan §7. Entity/DTO domains: 100%. WCF operations: 98.4% effective coverage (21 ops across 5 small interfaces genuinely unmentioned — listed in full in the report). Enums: 91.3% effective coverage (24 genuinely unmentioned, concentrated in M01/M16/M22 — listed in full). Pages/controllers: ~99.7-100% effective. 30-claim spot audit: **30/30 correct, 0% wrong/partly-wrong — no module flagged for re-check** (plan's 10% threshold not approached). |
| Phase 7: Synthesis for the rebuild | **done** | `synthesis/rebuild-scope-draft.md` (2026-11-04), `synthesis/feature-catalog.md` (765-row master table, all 23 modules, with usage signals), `synthesis/capability-overview.md`, `synthesis/improvement-opportunities.md` all complete 2026-11-05 (session 3). |
| Phase 8: Deep bug and open-question registers *(repeatable)* | **run once (2026-11-06), verified once (2026-11-07), fully re-verified once (2026-12-09)** | `synthesis/needs-human-register.md` (181 deduplicated open questions across 23 modules + 5 cross-cutting — see
session 6; the "160" figure in the original 2026-11-06 writeup was already stale by the time of re-verification,
having not tracked small additions made along the way) and `synthesis/bug-register.md` (now 281 distinct bug ids — 280 written session 4 per plan §9, plus 1 new incidental finding from session 6's full-coverage pass, BUG-M17-016). New technique established and used for every module: trace every cited interface/DAO/manager down to its concrete implementing class instead of trusting the interface call was clean (ground rule 10). Session 5 independently re-verified all 106 "new" bug-register entries with six fresh agents (no shared context): 86 confirmed exactly as written, 19 confirmed with a wording correction (now folded in), 0 fabricated/unreproducible. Session 6 then re-verified all 176 "Baseline" entries too (0 fabricated, 13 corrected) and scaled the separate Phase 6 spot-audit to full `[CODE]`-claim coverage of every module/cross-cutting/data-model/UI file. See session log for headline new findings and verification results. **This phase is designed to be rerun** — it is not marked "done" the way Phases 1-7 are. |

## Phase 1 summary

- **127 first-party folders** classified (layer, file count, namespace root, purpose, project refs) in
  `00-assembly-map.md`; **128 third-party/BCL folders** confirmed via grep-based usage check (§4 of that
  file). One first-party folder (`Common.ICore`) was initially missed by the parallel classification agents
  and added directly after a diff against the full folder listing — double-checked no other folder was
  missed.
- **93 Entity domains** + **83 DTO domains** enumerated in `01-domain-inventory.md`, all assigned to a
  module. No domain left unassigned (plan requirement met).
- **One new module added: M23 Billing/Invoicing** (the `Invoicing` entity domain — Invoice/Payment/TaxRule —
  fits none of M01–M22).
- Several of the plan's working assumptions were corrected by evidence — see
  `00-assembly-map.md` §5 for the full list. Highlights: no REST API exists despite `ClockWorkWebAPI`
  naming; `ClockWorkAudit` is a system self-diagnostic tool, not a user-action audit trail; no ORM is
  actually used (raw ADO.NET + stored procs); SSO is hand-rolled on BCL identity plumbing, not a third-party
  package; the real letter-merge pipeline runs on Aspose, not Spire.
- Several domain-naming mismatches/legacy-vs-current pairs flagged for Phase 2 attention — see
  `01-domain-inventory.md` §3–4 (`ServiceProvidersOriginal`/`ServiceProviderOriginal`, `Veteran`/`Vets`,
  `CustomForms`/`DynamicForms`, `AvailabilitySchedule`/`AvailabilitySchedule2`, two unrelated "Notifications"
  domains across the two trees, `DropBox`, `Tasks`, `MonitoringLists`/`SummaryManagement`).
- `db-objects-referenced.md` seeded with ~20 stored procedures and a sample of inline-SQL table names found
  while surveying the DAO layer; confirmed the dominant DB-access pattern (raw ADO.NET, `sp_<Area>_<Verb>`
  procs for complex cases, no EF).

## Module checklist (Phase 2)

**Verification note (Phase 6, 2026-11-05):** a fresh subagent with no prior involvement in writing this map
independently sampled 30 `[CODE]` claims across 13 modules (M01, M02, M05, M08, M09, M11, M14, M16, M17,
M19, M20, M21, M22) by re-reading the cited source directly — **all 30 were judged Correct, 0 wrong or
partly-wrong**, well under the plan's 10% re-check threshold. Combined with the coverage-script results
(100% of Entity/DTO domains, 98.4%/91.3%/~100% effective coverage of WCF operations/enums/pages once naming
conventions are accounted for — see `coverage-report.md` for the small number of genuine, listed-in-full
gaps), all 23 module statuses below are treated as **verified** per the plan's Phase 6 exit criterion,
without rewriting each row's status cell individually.

Processing order (per plan §2, with M23 appended at the end since it's small/peripheral):
M01 → M02 → M11 → M05 → M06 → M08 → M04 → M03 → M07 → M09 → M13 → M12 → M16 → M17 → M14 → M10 → M15 → M18 →
M19 → M20 → M21 → M22 → **M23**.

| ID | Module | Status | Owner session | Output file | Open questions |
|---|---|---|---|---|---|
| M01 | People, accounts and identity | **done** | session 1 | modules/M01-people-accounts-identity.md | Resolved: `Cards` → better fit M22 (generic widget shell); `MergeDuplicates` splits — Students half is M01 (confirmed), Courses half (`MergeDuplicateCoursesManager`) belongs to M11/M19 and is **not yet documented anywhere** — pick up in M11 or M19. Native login has no brute-force lockout enforcement found; password-hash failure fails open to plaintext compare — flag for security review. |
| M02 | Permissions and user settings | **done** | session 1 | modules/M02-permissions-settings.md | Resolved: `OldUserSetting`/`eSettingCode` (563 codes) is the real, actively-wired settings system; the "new"-looking `UserSetting`/`LookupUserSetting` model is dead scaffold with zero DAO/manager/WCF wiring — ignore it for the rebuild. M02/M22 split is structurally clean but functionally leaky (some `eSettingCode` "System" entries are institution-wide config, conceptually M22). Three independent, non-interoperating permission-check mechanisms found (`UserPermissionEnum`, ad hoc `OldUserSetting` reads in `Common.Web.Security`, legacy bitmask cache in WinForms `AppPermissionsManager`) — note for `permissions-model.md` (Phase 3). |
| M03 | Intake, cases and student files | **done** | session 1 | modules/M03-intake-cases-files.md | Resolved: `Data`/staff-drop-list confirmed M03 (caseload reassignment via dynamic "staff drop-list" fields). `ILegacyActionPlan` confirmed **dead** (empty WCF stub, zero callers) — and so is its would-be successor (`ActionTask`, mapper-only, no manager/DAO/service). **Major finding**: the modern layered `ICases`→`CaseManager`→`CaseDAO` stack has zero callers anywhere; the real production Case UI is a WinForms dialog writing directly to `infopc`/`infopcpeople` via raw ADO, bypassing the service layer entirely — same "built but bypassed" pattern as M04/M06/M07/M11 (see cross-cutting note below). |
| M04 | Accommodations and requests | **done** | session 1 | modules/M04-accommodations-requests.md | Resolved: confirmed accommodations are **not** an independent data model — `AccommodationData` wraps a generic `DynamicData` object, `IAccommodations`'s DTOs live under `DTO/DynamicForms/`, and every accommodation "type" is a dynamic-forms control on a hardcoded screen. The `accommodations` table is metadata *about* a dynamic control, not a parallel system — tight coupling to M16 confirmed, document them together. Found dead code (an instructor-email retry path with no callers) and a data-integrity bug (self-reg completion destructively overwrites manual per-course staff edits). No UI caller found for staff approve/deny. **Follow-up from M13**: Notetaking (M13) computes per-course notetaker eligibility from this module's accommodation self-registration/approval/expiry status (`QueryStorageNotetakee` joins `StudentCourseAccommodationRequest`) — cross-reference this when M04 is revisited/verified. |
| M05 | Appointments core | **done** | session 1 | modules/M05-appointments-core.md | Resolved: `AppointmentsCalendar` belongs entirely to M05 (zero Exchange/Google references found) — the Phase 1 M10 assignment was a naming collision between two unrelated domains sharing a folder name; M10 stays scoped to `AppointmentSync`/`GoogleSync`. Confirmed bug: a student-booking rule class reports the wrong `RuleType`, silently running validation in the wrong phase — flag for correctness review. |
| M06 | Availability, rooms and resources | **done** | session 1 | modules/M06-availability-rooms-resources.md | Resolved: v1 (`AvailabilitySchedule`) is per-concrete-date availability (not recurring as assumed), used by Tutoring (M13) and reused unmodified for M08's exam-room open-hours; v2 (`Availability2Item`) is a richer datetime-range/FK-linked model reachable only via WCF client-manager (no web UI found) — both live, serving different consumers, not v1-vs-v2 supersession. Entire `Room`/`Seat`/`SeatCollection` stack has zero confirmed UI consumers (same "built but unreachable" pattern as M11's `Department`). |
| M07 | Workshops | **done** | session 1 | modules/M07-workshops.md | Resolved: `WorkshopDefinition`→`WorkshopAppointment` is template→instance (ordinary M05 appointment with `AppType.IsWorkshop=true`); `WorkshopDefinitionOrAppType` is just a UI tree-node wrapper, not a shared type system. **Finding**: this module has two disconnected implementations — the modern stack has no `ClockWorkWeb` callers; the live student booking portal (`user/workshop2`) bypasses it entirely with raw hand-written SQL. Capacity is never enforced server-side (race condition); waitlist is unused DB columns only; three facilitator pages are unreachable due to a redirect bug. |
| M08 | Test/exam booking and proctoring | **done** | session 1 | modules/M08-test-exam-booking.md | Resolved: Booker2 is **confirmed live**, not in-progress — both the legacy `Booker.cs` and the `AutoBooker2Manager`/Booker2 engine are fully live, switchable via the per-instance setting `TESTBOOKING_UseOldPotentialRoomAlgorithm` (default routes to Booker2). A third copy of the booking logic exists in `ClockWorkWebAPI`. Staff exam-management grid screens have no UI caller found anywhere in this decompile — reinforces the missing-desktop-client open question. |
| M09 | Reminders, notifications and alerts | **done** | session 1 | modules/M09-reminders-notifications.md | Resolved: `DropBox`/`IMessaging` confirmed to be the same thing (AutoMapper bindings prove it) — but `IMessaging` has **no server-side implementation anywhere** (the only one of 170+ WCF contracts with none found); kept under M09 since reminders are pushed as `InstantMessage` over the same channel. `Tasks` resolved to **M09** (own `Reminder` field, shares nothing with M22). **Major finding**: 4 of 6 sub-domains are fully-built modern stacks with zero UI callers — strongest concentration of the "built but bypassed" pattern yet. `Communications` log has no writer AND no reader (fully dead). Live bug: the `Notifications` dashboard card is enabled for all users but its loader class doesn't exist — every login silently errors. |
| M10 | Calendar sync | **done** | session 1 | modules/M10-calendar-sync.md | Resolved: the missing DTO domain is genuinely missing — zero `[ServiceContract]`, zero DTO folder, zero client-manager, zero job, zero timer, zero audit check for calendar sync anywhere in the decompile. **Strongest instance of "built but zero exposure" found** — not just an unreached UI, but no discovered trigger of any kind calls `CalendarSyncManager.DoFastSync`/`DoSlowSync`. **Security findings**: TLS certificate validation is unconditionally disabled for all Exchange EWS calls; one shared delegate/service-account credential accesses every synced person's calendar (no per-user OAuth); a failed delegate-permission check falls back to treating partial read access as proof of write access. `GoogleSync` entity domain and a `SyncAppointmentChange`/`eSyncAppointmentChangeType` pair confirmed fully dead code. |
| M11 | Courses, terms and registrations | **done** | session 1 | modules/M11-courses-terms-registrations.md | `Department` confirmed dead/unreachable code (full manager+DAO+mapper, zero WCF contract, zero callers) — do not carry forward. `CourseRegistrationStatus` also orphaned (zero call sites). Pick up the undocumented `MergeDuplicateCoursesManager` (SIS-course-dedup, flagged by M01) here or in M19. `Semester`'s only real consumer is M15 (Veterans), not this module — note the cross-reference when writing M15. |
| M12 | Instructor portal | **done** | session 1 | modules/M12-instructor-portal.md | Confirmed presentation-only (no entity/DTO domain, no `IInstructor*` contract). **Major finding**: all 11 classes the plan pointed to (`Common.UI.Web.Instructors.Controls`) are byte-identical unbuilt VS scaffold — the real, working instructor portal lives in a completely different tree, `ClockWorkWeb/user/instructor` (21 pages) + `ClockWorkWeb/ctrls/Instructor` (8 controls). Instructor login uses the same unified SSO as students/staff — "instructor" is a login-page skin, not a separate auth mechanism. A legacy local-credential path (`userinstructor.password`) has a live self-service change-password page but the only read path is hard-disabled — likely dead/broken, flag for review. Instructor "final-exam request mode" (propose 3 ranked date/times) has no confirmed staff-side consumer. |
| M13 | Service providers (notetakers, tutors, interpreters) | **done** | session 1 | modules/M13-service-providers.md | Resolved: `ServiceProvidersOriginal` is **partially live** (3 read-only lookup methods genuinely called by live Notetaking UI; its "apply"/"auto-match" workflows are stubs). The newer "current" SP-prefixed model is almost entirely dead (stub methods, zero UI callers) despite being the architecturally "proper" one. Found a **5th and 6th parallel ServiceProvider representation** beyond Phase 1's two (a WinForms-era `ClockWorkAPI.ServiceProviders.*` tree, and two web-side static ADO helper classes). Interpreters: confirmed the data model planned for it from day one (`Interpreter`/`Real_time_captioner`/`HearingInterpreter`/`Captioning` enum values exist) but it was never built — only Notetaking shipped. `Common.UI.Web.Notetaking` is also dead scaffold (same mistake pattern M12 found for Instructors) — corrects Phase 1's classification. Notetaking kept in M13 but flagged as computing eligibility from M04's accommodation-approval status — cross-reference needed in M04. Found a likely bug: `MergeDuplicateRequestsForTwoStudents` writes to the legacy table instead of its own. |
| M14 | Alternative format and inventory | **done** | session 1 | modules/M14-altformat-inventory.md | **Major finding**: student-facing Alt-Format catalog search is a real, fully live MVC Area with 4 stacked authorization gates — but the 4th ("licensed") check is hardcoded `return true`, a no-op security gate. The entire staff half of Alt-Format (job creation/assignment, volunteer roster, vendor/publisher CRUD) and **all of Inventory** (both roles) have zero UI callers found anywhere, despite Inventory being fully implemented across 3 client modes plus a separate ASP.NET-**Core** claims-auth layer (different framework from ClockWorkWeb) — strong evidence of an intended external API consumer not present in this decompile. Neither loans nor reservations enforce no-double-booking anywhere in code. Discovered a second alt-format search provider beyond Google Books: "SchoolBookProvider" is actually a thin adapter running a staff-configured Reports-engine report (M18 connection). |
| M15 | Veterans | **done** | session 1 | modules/M15-veterans.md | **Resolved — inverts Phase 1's naming-based guess**: `Veteran` (assumed legacy by name) plus generic DynamicForms (M16) is the real, live system (`user/vet/*.aspx`, a 7-step wizard, confirmed substantial real code). `Vets` (assumed current/fuller by name) is fully built end-to-end but has **zero UI callers anywhere** — its only live touchpoint is a dashboard card that always renders empty since nothing ever creates a `VetsBenefitApplication` row. Confirms the "legacy-named ≠ dead" lesson cuts both ways: sometimes the plainly-named one is the live one. `VetsStudentCardInfo` is a dashboard widget, not a physical ID card. No VA-chapter eligibility logic exists anywhere — just a dropdown. Counselor/admin approval is a case-insensitive substring match on free text. No staff review UI found for the live system. |
| M16 | Forms, surveys and workflows | **done** | session 1 | modules/M16-forms-surveys-workflows.md | Resolved: `CustomForms` is neither dead nor a general parallel engine — its authoring CRUD has zero callers, but its data-capture half is genuinely live as **Vets' (M15) embedded field-capture library** (3 of 6 `eCustomDataPurposeCode` values are literally Veteran-named). Confirmed in code (not inferred) that the `*infoaccommodationps`-style storage pattern M04 found generalizes across all 18 `eDynamicFormType` values via `QueryStorageDynamicData`. Public Online Form/Survey submission pages bypass their own Manager/DAO with raw inline SQL (anonymous submission possible). `Workflows`/`eWorkflowType` has zero callers anywhere, including inside Vets itself. Session-notes `FormApproval` workflow has a full state machine but no UI caller found. |
| M17 | Documents, templates and email | **done** | session 1 | modules/M17-documents-templates-email.md | Resolved: `FileStorage` belongs to **M22**, not M17 — it's the software-update file-distribution mechanism plus a generic swappable DB/Azure blob store used by other modules (M16's `CustomDataManager` confirmed as a caller), with zero calls from M17's own code. Resolved: merge pipeline is **one pipeline** (Aspose, loaded via `Assembly.LoadFrom`/`eAllowedExtensionGroup`) — the `Common.DAO.MergedDocument*` trio is confirmed dead; Spire.Doc is used only for mailing labels. Resolved: three email mechanisms are one live engine (`TPMailMan` DTOs → `MailBeeEmail`/MailBee.NET) plus two dead branches (`EmailClassLibrary` opens the staff member's own Outlook via WinForms only; `MeetingRequest` has zero callers). **Major finding**: `AccommodationBatchLetterEmailsManager.SendLetters` — the batch accommodation-expiry-letter mailer — has no caller of any kind anywhere. Confirmed constructor bug discards every template-group's declared type; `emailtemplates` columns are badly misnamed vs. actual content. |
| M18 | Reports engine and extensibility | **done** | session 1 | modules/M18-reports-engine.md | Resolved: both `MonitoringLists` and `SummaryManagement` belong here but are **orphaned/unimplemented** (not just UI-unreached — the manager/DAO/service layer itself is missing; `SummaryManagement` Gen-1 even contains hard-coded non-Clockwork demo data, apparent unadapted vendor boilerplate). **Critical security findings — see flagged items below**: "Execute C#" report steps are NOT sandboxed (no AppDomain isolation, scripts can `imports Databases;`/LDAP/filesystem with zero allow-list check; the "RO" layer Phase 1 assumed was the sandbox boundary is just an optional convenience wrapper with one caller); **zero server-side permission checks exist on any of the 26 `IReport` WCF operations** — any authenticated caller can create/edit/delete/run any report; the three settings that look like they should gate this are declared but never read anywhere. Confirmed the "point a setting at a report ID and run it as a generic data source/action" extensibility pattern (first seen in M14's SchoolBookProvider) recurs across M03/M08/M13/M14/M19. |
| M19 | Data sync and integration | **done** | session 1 | modules/M19-data-sync-integration.md | **Major correction**: all three Phase-1 "distinct university-connectivity mechanisms" (FlatFileDataSync/UnivDataAccess/ClockWorkBridge) are confirmed dead/no-caller — real SIS connectivity runs entirely through the Reports engine (M18). Picked up the `MergeDuplicateCoursesManager` (flagged by M01) — fully built, zero contract/UI/job of any kind, the most thoroughly unreached non-trivial feature found yet. **Confirms the plan's known "4-hour batch sync" pain point**: the nightly sync is per-student sequential (one full report round-trip per student, sometimes two), with a 4-way-parallel alternative built but never called (a dead `UseSingleThread` flag). `IUnivDataAccess.ExecuteNonQuery` has zero query validation and zero permission check — a second independent instance of M18's unsandboxed-extensibility finding. `DataMigration`'s own stated scope (`MigrateCourses`/`MigrateTestsAndExams`) was never finished, and the whole contract has no confirmed caller of any kind. |
| M20 | Jobs and scheduling engine | **done** | session 1 | modules/M20-jobs-scheduling.md | Resolved definitively: the Hangfire storage/dashboard bootstrap is confirmed **missing** — no first-party call site configures it anywhere in the 255-folder decompile (if real, no Hangfire-scheduled job would ever run). `ClockWorkDailyJob` (Windows Task Scheduler-based) is confirmed the older predecessor to `ClockWorkServerJob` (Hangfire-based) — both can have live rows simultaneously, no runtime switch between them. **Reliability bug**: the Hangfire batch-job chain swallows all per-step exceptions and always force-writes `LastRunStatus=Success` regardless of actual outcome — failures are invisible except in the separate execution-log table. No permission check found on any job operation (mirrors M18). |
| M21 | Audit, snapshots and data lifecycle | **done** | session 1 | modules/M21-audit-snapshots-lifecycle.md | Confirmed: 7 genuinely unrelated mechanisms bundled under one module, documented as such. `General`/`ModificationHistoryItem` — assumed to be "the closest thing to a real audit trail" — is actually used by exactly **one** entity in the ~1,375-file domain model (Vets, as a composed field), never shown in any UI; a second, richer variant has zero consumers. `MarkedForDeletion` is not just unreached but internally unfinished — 9 of 10 type-handlers are empty stubs that would throw `InvalidCastException` if the factory ever dispatched to them. Found **two separate, parallel, entirely unreachable** snapshot/export tools (not one). `AppointmentLog` is the one genuinely live mechanism here (M05 triggers it on every mutation) but only 5 of ~17 change-types are actually persisted, and its read side is three independent, overlapping, uncalled history viewers. |
| M22 | Platform and administration | **done** | session 1 | modules/M22-platform-admin.md | **Resolved the multi-module settings-system question definitively**: 4 real mechanisms exist (`OldUserSetting`/`eSettingCode` [M02, per-user/group], `misc`/`eMiscCode` [global, hit by 4 uncoordinated DAOs], the "modern Setting catalog" `Setting`/`AppSetting`/`websettings2` [per-server-instance, ~878 codes, heavily used live — the one other modules kept half-finding], `MiscSafe` [free-text keys, no catalog]) plus one misleadingly-named unrelated helper (`IReferenceTableSetting`, just a dropdown-population utility). Resolved the M22 `Notifications`/multi-access mechanism: advisory-only IM broadcast with no real lock — and since it rides on `IMessaging` (M09 confirmed has no server implementation), this warning likely never fires in production. Extended the "no server-side permission check" systemic finding to `IWebSettings`/`ILicensing`/`IUpdater`/`IServerCache`/`IMiscTableSettings`. Found two ad hoc admin pages with their own raw-SQL re-authentication bypassing the normal permission system entirely. Server connection info is read from the **Windows registry**, not the DB. |
| M23 | Billing/Invoicing *(new, proposed in Phase 1)* | **done** | session 1 | modules/M23-billing-invoicing.md | Resolved: confirmed **effectively entirely dead** — zero WCF contract/DTO coverage, and critically **zero implementing classes for any of its 5 manager interfaces anywhere in the decompile** (not even `NotImplementedException` stubs, which every other "dead" feature found elsewhere at least had). No connection found to Inventory loans (M14) or service-provider pay (M13) despite being plausible candidates — what this was ever meant to bill remains unresolved. |

## Security findings (flag for immediate attention — not just architecture notes)

Unlike the general "built but bypassed" pattern below, these are genuine security weaknesses found during
Phase 2, not just incomplete-rewrite artifacts. Carry these into `synthesis/improvement-opportunities.md`
verbatim in Phase 7, and consider whether they warrant flagging to the institution before a rebuild is even
scoped:

- **M18 (Reports engine)**: "Execute C#" report steps have no sandboxing (no AppDomain isolation, no code
  allow-list) — a script can import `Databases`/LDAP/filesystem assemblies with no restriction. **Zero
  server-side permission checks exist on any of the 26 `IReport` WCF operations** — any authenticated
  caller can create, edit, delete, or run any report, including ones with full raw DB write access via
  `IDatabaseReportManager.ExecuteNonQuery`. The three settings that look like they should gate report
  creation/visibility are declared but never actually read by any code.
- **M10 (Calendar sync)**: TLS certificate validation is unconditionally disabled for all Exchange EWS
  calls. A failed delegate-permission check falls back to treating "I could read a few appointments" as
  proof of write access too.
- **M14 (Alt-Format)**: the student portal's "licensed" authorization gate (4th of 4 stacked checks) is
  hardcoded `return true` — a no-op.
- **M01 (People/accounts)**: native password verification falls back to plaintext comparison if the
  hashing provider throws (fails open, not closed). No brute-force lockout enforcement found for native
  login despite `PasswordPolicy` fields existing.
- **M19 (Data sync)**: `IUnivDataAccess.ExecuteNonQuery` accepts arbitrary caller-supplied SQL with zero
  query validation and zero server-side permission check — a second, independent instance of M18's
  unsandboxed-extensibility finding, and one that defaults to running against Clockwork's own production
  database.
- **M20 (Jobs)**: no permission check found anywhere on `IClockWorkServerJob`/`IDailyJob` operations
  (create/schedule/run-now any job) — mirrors M18's finding for reports.
- **General pattern across M18/M19/M20/M22**: none of these modules' most powerful operations (M18's
  arbitrary SQL/C# execution, M19's arbitrary SQL, M20's job scheduling, M22's `IWebSettings`/`ILicensing`/
  `IUpdater`/`IServerCache`/`IMiscTableSettings`) has any server-side permission check on its WCF
  operations. Worth treating as one systemic finding, not several separate ones, when writing
  `improvement-opportunities.md`.
- **M22**: two admin web pages (`admin_settings_update.aspx`, `admin_settings_report.aspx`) implement
  their own ad hoc "re-type your password" re-authentication with raw SQL against `userinfo`/
  `peoplegroups`, bypassing the normal permission system entirely — `admin_settings_report.aspx` in
  particular lets an authenticated admin run *any* report id with arbitrary parameters this way.
- **M11/M12 — live authorization regression, confirmed independently twice via Phase 4** (once reading the
  function body directly for M11, once tracing its actual C# callers for M12): the live scalar function
  `dbo.InstructorAllowed` had its per-course `ePermissionForCourse` bitmask check **commented out** in a
  schema change dated **2026-10-08** (days before this export) and replaced with a bare "is this instructor
  assigned to the course" test — every instructor is currently treated as allowed for every permission type
  (viewing test info, accommodation letters online, etc.) regardless of their configured access level. The
  sibling function `dbo.AltContactAllowed` was *not* touched and still enforces its bitmask correctly, which
  argues against this being an intentional design change. **`[NEEDS-HUMAN]`**: confirm with staff/vendor
  whether this was deliberate before a rebuild decides whether to carry the current (unchecked) behavior
  forward or restore the original check.
- **M08 — live production bug, confirmed via Phase 4**: `TestExamBookingViewDAO`'s staff booking-grid read
  methods (CW-M08-031/032) hard-code calls to `sp_TestBooking_LoadBookingsFull`, `LoadBookingsSmall`
  (+`ByAppId`), and the `ClassTestDefinition*` procedures — **none of which exist anywhere in the live
  database** (confirmed against the complete 189-object live inventory). Those specific staff grid views
  would throw a SQL error if invoked today. (The sibling `UnbookedStudents`/`TestExamBrowser` operations are
  unaffected — they call `sp_TestBooking_UnbookedStudents`, which is still live.) Worth confirming with staff
  whether anyone has actually hit this in practice, or whether that part of the UI has been silently unusable.

## Cross-cutting pattern (feeds Phase 7 `improvement-opportunities.md`)

A recurring architectural pattern has shown up in 15 of 16 modules written so far: a fully-built modern
layered stack (WCF contract → service manager → `Common.Core` manager → `Common.DAO` DAO, often with
WinForms/REST/local client-manager proxies too) exists for a feature, but has **zero confirmed callers**
anywhere in the decompile — while the actual live UI (usually a `ClockWorkWeb` page or a WinForms dialog)
bypasses the whole stack and talks to the database with raw, hand-written SQL instead. Seen in: M03 (Case
management — real UI is a WinForms dialog hitting `infopc`/`infopcpeople` directly), M04 (staff
approve/deny has no UI caller for the modern stack at all), M06 (`Room`/`Seat` seating-chart stack has zero
UI consumers), M07 (student workshop booking bypasses the manager/DAO layer with raw SQL), M09 (4 of 6
sub-domains fully built, zero UI callers — the strongest concentration yet), M11 (`Department` is fully
built but entirely unreachable — no WCF contract even exists for it), M12 (an entire project,
`Common.UI.Web.Instructors.Controls`, is byte-identical unbuilt scaffold), M13 (same scaffold mistake found
again in `Common.UI.Web.Notetaking`, plus a whole second "current" ServiceProvider data model that's almost
entirely stub methods), M14 (the entire staff side of Alt-Format, and *all* of Inventory for both roles —
strongest instance yet, reinforced by Inventory's separate ASP.NET-Core auth layer suggesting an intended
external consumer never built or not in this decompile), M16 (the session-notes `FormApproval` workflow
has a full state machine but no UI caller), M17 (`AccommodationBatchLetterEmailsManager.SendLetters`, the
batch accommodation-expiry mailer, has no caller of any kind), M10 (**the most extreme instance yet** —
calendar sync has no discovered exposure surface of *any* kind, not even an unreached one: no contract, no
DTO, no client-manager, no job, no timer), M15 (`Vets`, the model Phase 1 *guessed* was current based on
naming, turned out to be the dead one — the live system is the plainly-named `Veteran` plus generic
DynamicForms), M18 (`MonitoringLists`/`SummaryManagement` are missing even a manager/DAO layer, not just a
UI caller — and `SummaryManagement` Gen-1 contains hard-coded demo data suggesting unadapted vendor
boilerplate shipped as-is), M19 (all three Phase-1 "university connectivity" mechanisms plus
`MergeDuplicateCoursesManager` plus `DataMigration` — the most concentrated cluster of dead/unreached
features in one module yet), M21 (two separate unreachable snapshot tools; `MarkedForDeletion`'s
unfinished internal state; three overlapping uncalled audit-log viewers), M23 (**the most extreme instance
in the whole project**: all 5 manager interfaces have zero implementing classes anywhere — not even the
`NotImplementedException` stubs every other "dead" feature at least had). **Working hypothesis**: the modern layered stack may represent an in-progress (and
largely stalled) rewrite effort, with the original WinForms-era or early-web-era code paths still carrying
production traffic. This matters a lot for a rebuild: don't assume a feature's "proper" service-layer
implementation reflects what's actually running — always find and trust the code path with a confirmed
live UI caller. A sub-pattern worth naming separately: **byte-identical unbuilt VS scaffold** masquerading
as real controls (found twice now, M12 and M13) — when a `Common.UI.Web.*` project has suspiciously few or
no project references, check whether its classes actually do anything before trusting Phase 1's
classification of it. Track this per module in the checklist below; synthesize fully in Phase 7.

## Open questions log

Carried forward from Phase 1 (`00-assembly-map.md` §6), plus new ones from Phase 2:

1. Is a WinForms desktop staff client still installed/used today, or has the web portal replaced it? The
   client's literal `.exe` host project was not found in this decompile.
2. What is the actual WCF service-activation mechanism (no `.svc`/`ServiceHost`/`system.serviceModel` config
   found anywhere)?
3. Where does Hangfire's storage/dashboard bootstrap (`UseSqlServerStorage`, `BackgroundJobServer`) actually
   get called?
4. Is `Common.UI.Web.Interpreters` (empty stub) genuinely unbuilt, or was an ASL/sign-language interpreting
   feature removed? Does the institution currently offer this service?
5. Confirm whether the REST client mode (`Common.Rest.ClientManager.Core`) has any real production consumer.
6. (M03) No UI caller found anywhere for the staff drop-list caseload-reassignment tool (`IDataMaintenance`)
   — confirm with staff whether this feature is used (e.g. via the WinForms client not in this decompile).
7. (M04) No UI caller found anywhere for staff accommodation request approve/deny (`UpdateRequestStatus`) —
   how do staff actually approve/deny self-registered accommodation requests today?
8. (M06) No UI caller found anywhere for the `Room`/`Seat` seating-chart management stack — confirm whether
   exam-room seat layouts are actually configured through this, or through some other mechanism entirely.
9. (M07) Confirm with staff whether workshop capacity limits and waitlists are expected to work today —
   code shows capacity is never enforced and waitlist columns are unused.
10. (M12) Is the legacy `userinstructor.password` self-service change-password page actually dead (its only
    read path is hard-disabled with a "not supported in this version" error), or is this a live bug
    locking instructors out of a feature they think works?
11. (M12) No staff-side consumer found for the instructor "propose 3 ranked final-exam date/times" feature
    — confirm with staff whether/how these proposals are actually reviewed today.
12. (M09) `IMessaging` (DropBox/secure staff messaging) has no server-side implementation anywhere — is
    this feature actually usable today, or has it been non-functional for a long time?
13. (M09) The `Notifications` dashboard card is enabled for all users but its loader class doesn't exist —
    does every login actually silently error today, or is there a catch-all somewhere this investigation
    missed? Worth a quick production-log check.
14. (M13) Confirm with staff whether notetaker/tutor/service-provider matching is done manually day-to-day
    (consistent with the "apply"/"auto-match" workflows being stubs) — if so, the rebuild should treat
    matching as a staff-driven manual process, not something to re-automate by default.
15. (M13) Does the institution want interpreter/captioning services added? The data model has planned for
    it since the earliest schema (`eServiceProviderType.Interpreter`/`Real_time_captioner`) but it was
    never built — this is a real gap, not a removed feature, worth flagging for the rebuild-scope draft.
16. (M14) **Security**: the Alt-Format student portal's 4th authorization gate ("licensed") is hardcoded
    `return true` — confirm whether licensing is actually enforced some other way, or whether this is a
    genuine access-control gap.
17. (M14) Is Inventory (equipment loans) actually used at this institution at all? Zero UI callers found
    for either role, across all three client modes plus a separate framework's auth layer — strongest
    "is this feature even live" signal found so far.
    **[CONFIRMED via Phase 4 DB export, 2026-11-04]**: Inventory **is** live with real data —
    `InventoryV2_Product` has 142 rows, `InventoryV2_ProductSnapshot` has 852 rows, most recently modified
    2026-04-07 (~7 months before this export). Zero code-side UI callers + real, recently-modified data means
    it's almost certainly managed through a client not present in this decompile (most likely the missing
    WinForms desktop host, see open question 1) rather than being dead. Not a candidate to drop in a
    rebuild-scope decision — it needs a replacement UI, not a removal.
18. (M16) Confirm whether the Online Form/Survey anonymous-submission + raw-SQL-bypass pattern is a known,
    accepted design or an unintended gap (data integrity / validation bypass risk).
19. (M17) **Confirm with staff**: does the accommodation-expiry batch letter-mailer
    (`AccommodationBatchLetterEmailsManager.SendLetters`) actually run today? No caller of any kind was
    found — if students are supposed to receive expiry-warning letters, this may be silently broken.
20. (M10) Is calendar sync actually in use at all? No trigger of any kind was found — confirm with staff
    whether this is a dead/removed feature, or whether a missing piece (a job, a timer) was simply not
    included in this decompile.
    **[CONFIRMED via Phase 4 DB export, 2026-11-04]**: it was heavily used, but is now dormant, not never-used.
    `AppointmentMappingsClockWorkOutlook` has 83,236 rows (+85,198 in the GlobalAppointmentId variant, +
    2,036,750 more in its `_Archive` table), but `ClockWorkLastModifiedDate`/`OutlookLastModifiedDate` both
    max out at **2020-09-29** — over 6 years stale as of this export. Reclassify from "possibly never shipped"
    to "ran for years, then the trigger mechanism (job/timer) was removed or broke around Sept 2020 and nobody
    rebuilt it." Worth asking staff directly what changed around that date (Exchange migration? credential
    expiry given the disabled-TLS-validation finding in M10's security notes?).
21. (M15) Confirm with staff how veteran-benefit applications are actually reviewed/approved today — no
    staff-side review UI was found for the live (`Veteran`) system.
22. (M18) Given the lack of permission checks on report WCF operations and the unsandboxed "Execute C#"
    step, confirm whether report-builder access is restricted some other way in practice (e.g. the
    WinForms report-builder tool simply isn't distributed to most staff) — this needs resolving before
    any rebuild carries the same extensibility model forward.
23. (M18) `ReportFunctions` (the WinForms report-builder UI) references `Common.UI.ClientManager.WinForms.
    Core.Reports`, `Common.UI.WinForms.Reports`, and `Common.UI.Admin.WinForms` — none of which exist in
    this decompile. Confirm whether the legacy pre-WCF report engine or the newer WCF-backed one is what
    actually runs in production.
24. (M19) Does `IUnivDataAccess` actually reach an external university database in any live deployment,
    or has it — in practice — always pointed at Clockwork's own DB (nothing in this decompile populates
    the cache slot its DAO checks first)?
25. (M19) Is the `ClockWorkBridge`/`DataSyncBridge.svc` separate process actually deployed/running
    anywhere, given nothing in this decompile calls its named-pipe operations?
26. (M19) Is `MergeDuplicateCoursesManager` ever run today — by a separate internal/support tool not in
    this decompile, or has duplicate-course cleanup simply never been needed in practice?
27. (M19) Confirm whether the real-world "~4 hour batch sync" is specifically the per-student sequential
    loop traced here (CW-M19-002/003), and whether the dead 4-way-parallel code path
    (`DoDataSyncWithParallelProcessing`) was ever intentionally disabled or just forgotten — re-enabling it
    could be a quick, low-risk performance win worth testing even before a full rebuild.
28. (M20) Given the batch-job chain always force-reports `Success` regardless of real step outcomes,
    confirm with staff whether job failures have gone unnoticed historically (check the
    `ClockWorkServerJob_ExecutionLogs` table directly once the DB export is available, per Phase 4).
    **[PARTIALLY CONFIRMED via Phase 4 DB export, 2026-11-04]**: the most recent 200 execution-log rows
    (spanning 2026-07-30 to 2026-11-04 — daily JobId 1/Step 1, daily JobId 9/Step 10, weekly JobId 23/Step 25)
    are **100% `Success`**, so recent job health looks clean on its face. This doesn't settle the underlying
    code concern, though: the log would show "Success" even if a step's real work silently failed internally,
    since that's exactly the bug M20 found (the chain force-reports success regardless of actual step
    outcome). A clean log is consistent with both "jobs are genuinely fine" and "failures are real but
    invisible to this exact log" — still worth asking staff whether e.g. reminder emails or calendar pushes
    have ever silently stopped arriving.
29. (M22) What was `Group.LicensingProductName` ever meant to gate, given nothing reads it, and is the
    server-startup "CAL" license check actually enforced anywhere, or is it loaded-but-unchecked like
    M14's hardcoded-true license bug?
30. (M22) Was the multi-access "editing collision" warning ever reliable in practice, or has it always
    silently failed to fire (its transport, `IMessaging`, has no server-side implementation per M09)?
    Worth asking staff whether they've ever seen this warning appear.
31. (M23) What was `Invoicing` ever meant to bill — equipment loan fees/fines, paid service-provider
    compensation, or a student/department fee-for-service — given it shares no code, enum, or evidence
    trail with either M13 (service-provider pay) or M14 (inventory loans)? Phase 4's DB export is the only
    way left to check whether `invoice`/`payment`-shaped tables even exist with real data in them.
    **[CONFIRMED via Phase 4 DB export, 2026-11-04]**: no `invoice`/`payment`/`billing`/`taxrule`/`taxamount`-
    shaped table exists anywhere in the live schema. The *only* related object is a `PaymentMethods` lookup
    table with 3 rows (never read or written by any code found in Phase 2). Billing/Invoicing is confirmed
    dead at every layer — code, UI, and now schema. Treat as a feature that was planned (hence the domain
    model) but never implemented anywhere, not a removed one. Safe to scope out of a 1:1 rebuild entirely,
    or build fresh if the institution actually wants billing.

**Additional Phase 4 DB-export confirmations (2026-11-04), not tied to a single numbered question above:**
- (M15) The `Vets`-prefixed tables (`VetsBenefitApplication`, `VetsChapter`, `VetsBenefitApplicationHistory`,
  `VetsBenefitApplicationStatusDetailNotes`) **do not exist anywhere in the live database schema** — not
  empty, genuinely absent from `sys.tables`. This is stronger than "dead code with unused tables": the
  "current" Vets model was never even provisioned in production. The live Veteran system is 100% the
  generic DynamicForms-backed path M15 already documented as primary.
- (M13) `spprovider`/`sprequest`/`sprequestcourse`/`sprequestevent` likewise **do not exist** in the live
  schema — same pattern as Vets. `ServiceProviders` (7 rows) and `ServiceProviderRequests` (23 rows) are the
  only live tables, confirming the "legacy" names are what's actually running, with very light real-world
  usage (small program, or underused — worth asking staff which).
- (M11) `Departments` confirmed 0 rows — the orphaned-table suspicion was correct.
- (M09) `Communications` confirmed absent from the live schema (not just unreferenced in code) — fully dead,
  consistent with M09's finding.
- **`cal_acoms` schema identified — this is NOT random legacy cruft, correcting an earlier note in this file**:
  a `cal_acoms` schema exists in the live database (6 tables: `accommodations`, `advisors`, `course_netlinks`,
  `letter_accommodations`, `letters`, `student_advisors`), entirely separate from the `dbo` schema everything
  else lives in. `CLOCKWORK_FEATURE_MAP_PLAN.md` §8.3 *already* names a known institutional pain point: "a
  one-way daily sync into CAL ACOMS via `PKG_CLOCKWORK_LOAD`" — `PKG_CLOCKWORK_LOAD` is an Oracle PL/SQL
  package naming convention, and this schema's columns include `spriden_id` (the Banner SIS person
  surrogate-key column name) plus `term_code`/`subject_code`/`course_number`/`section_number`/`netlink_id` —
  this is near-certainly the local staging/mirror of that sync, not unrelated dead weight. **But all 6 tables
  have zero rows right now** — contradicting the "known issue" framing as a currently-running sync. Possible
  explanations, none confirmed: the sync was decommissioned since the plan was written; it now runs through a
  different destination and this schema is a stale staging remnant; or it's cleared/truncated between runs for
  operational reasons and isn't actually dead. **[NEEDS-HUMAN]**: ask staff directly whether the CAL ACOMS sync
  still runs. This is squarely relevant to M19 (data-sync/integration) and its open questions about which
  university-connectivity mechanism is actually live — folding into M19's module file now.
- Hangfire's live tables (`HangFire.Job`=32, `.State`=96, `.Hash`=92, `.Set`=49, `.AggregatedCounter`=37,
  `.List`=181, all with recent `CreatedAt` timestamps) confirm the scheduler is genuinely active in
  production, not just a configured-but-unused dependency.

## Session log

- Session 1 (2026-11-03): Completed Phase 1. Created `FeatureMap/` tree. Dispatched 10 parallel research
  subagents (6 for assembly classification/third-party capability, 4 for domain inventory). Caught and
  fixed one gap (`Common.ICore` missed by the classification agents) via a diff against the full folder
  listing. Merged all findings into `00-assembly-map.md`, `01-domain-inventory.md`, seeded
  `db-objects-referenced.md`. Finalized the Phase 2 module checklist (22 original + 1 new = 23 modules).
  Cleaned up `FeatureMap/_tmp/`. Started Phase 2: dispatched M01, M02, M11 in parallel, all completed and
  merged (125 features total across the three). Created `settings-catalog.md`, appended new DB objects.
  Surfaced one undocumented feature (`MergeDuplicateCoursesManager`, SIS-course dedup) to be picked up by
  whichever of M11/M19 writes it. Dispatched and merged second batch: M05, M06, M08 (119 more features,
  244 total). Resolved three Phase 1 open questions: `AppointmentsCalendar`→M05 (naming collision, not
  M10), `AvailabilitySchedule`/`AvailabilitySchedule2` are parallel models for different consumers (not
  v1-superseded-by-v2), Booker2 is confirmed live (toggled by a setting, not in-progress). Noted a growing
  "built but unreachable — no UI consumer found" pattern (M11 `Department`, M06 `Room`/`Seat` stack) that
  should feed `synthesis/improvement-opportunities.md` in Phase 7. Dispatched and merged third batch: M04,
  M03, M07 (90 more features, 334 total across 8 modules). Confirmed Accommodations is built entirely on
  top of DynamicForms (M04-M16 tight coupling), `ILegacyActionPlan` is dead code, and the "built but
  bypassed by raw-SQL UI" pattern recurred enough (M03/M04/M06/M07/M11) to write up as a named
  cross-cutting finding for Phase 7 (see new section above). Dispatched fourth batch (M09, M13, M12); M09
  and M13 failed mid-run when the session hit its monthly spend limit (no output written, safe to
  re-dispatch from scratch); M12 completed and was merged (26 more features, 360 total across 9 modules) —
  found the plan's pointer for this module (`Common.UI.Web.Instructors.Controls`) is dead VS scaffold and
  the real instructor portal lives in `ClockWorkWeb/user/instructor` instead.
- Session 1 continued (2026-11-04, after usage-limit reset): Re-dispatched M09 and M13 from scratch (no
  partial output from the failed runs). Both completed and merged (74 more features, 434 total across 13
  modules). Resolved remaining Phase 1 open questions: `DropBox`=`IMessaging` confirmed (no server
  implementation exists though), `Tasks`→M09, `ServiceProvidersOriginal` is partially live (unlike the
  fully-dead `ILegacyActionPlan`/`Department`), Interpreters was planned but never built. Expanded the
  cross-cutting "built but bypassed" pattern note with a named sub-pattern (byte-identical dead VS
  scaffold, found twice: M12 and M13). 13 of 23 modules done. Dispatched and merged sixth batch: M16, M17,
  M14 (107 more features, 541 total across 16 modules). Resolved `CustomForms` (it's Vets' embedded
  data-capture library, not dead/parallel), `FileStorage` (M22, not M17), the Aspose-vs-Spire merge-pipeline
  split (one live pipeline on Aspose, Spire only for labels), and the three-email-mechanisms question (one
  live engine plus two dead branches). Flagged a security gap (M14's "licensed" check hardcoded to pass)
  and a possibly-broken student-facing feature (M17's expiry-letter mailer has no caller). 16 of 23 modules
  done. Dispatched seventh batch (M10, M15, M18); all three hit the usage limit mid-run and failed before
  writing output. After the limit reset, resumed all three via SendMessage to their existing agent ids
  (preserving their research context) rather than re-dispatching fresh agents. All three completed and
  merged (70 more features, 611 total across 19 modules). Two more pattern inversions found:
  `Vets`/`Veteran` (M15) — the plainly-named one turned out to be live, the "fuller" one dead, opposite of
  M15's own naming intuition; M10 is the most extreme "zero exposure surface" case yet (no contract, no
  job, no timer at all). **Logged real security findings** (not just architecture gaps) in a new dedicated
  PROGRESS.md section: unsandboxed report C# execution with zero permission checks on any report operation
  (M18), disabled TLS cert validation for calendar sync (M10), a hardcoded-true license check (M14), and
  fail-open plaintext password fallback (M01). 19 of 23 modules done. Dispatched eighth batch (M19, M20,
  M21 — the last modules before M22/M23). M20 and M21 completed normally. M19's agent hit the usage limit
  during its final report-back message, but had already finished and written a complete, well-formed
  module file before the error — verified all 14 template sections present and read the key sections
  directly instead of re-dispatching. Merged all three (104 more features, 715 total across 22 modules).
  **Major correction**: M19 found all three Phase-1 "university connectivity" mechanisms are dead — real
  SIS data arrives entirely through the Reports engine (M18); updated `00-assembly-map.md` §1.9 to reflect
  this. M19 also confirms the plan's known "~4 hour batch sync" pain point with code evidence (per-student
  sequential loop, dead parallel alternative) and picked up the `MergeDuplicateCoursesManager` gap M01
  flagged. M20 definitively confirmed the missing Hangfire bootstrap and found a reliability bug (job
  failures are invisible — the batch chain always force-reports success). M21 confirmed 7 unrelated
  mechanisms, found `MarkedForDeletion` is internally unfinished, and found two separate unreachable
  snapshot tools. Noted a systemic security pattern: none of the three most powerful modules (M18 SQL/C#
  execution, M19 arbitrary SQL, M20 job scheduling) has any server-side permission check. 22 of 23 modules
  done — only M22 (Platform/administration) and M23 (Billing/Invoicing) remain.
- Session 1 continued: dispatched and merged the final two modules, M22 and M23 (46 more features, **761
  total across all 23 modules — Phase 2 complete**). M22 definitively resolved the multi-module settings-
  system question that M02/M09/M16/M19/M20 had each partially bumped into: there are 4 real, mostly
  uncoordinated settings mechanisms (`OldUserSetting`, `misc`/`eMiscCode`, the "modern Setting catalog"
  `websettings2` — the one everyone else kept half-finding — and `MiscSafe`), plus one misleadingly-named
  unrelated helper. M22 also found the multi-access edit-collision warning rides on `IMessaging`, which
  M09 already confirmed has no server implementation — so it likely never fires; extended the systemic
  no-permission-check finding further; and found two admin pages with their own raw-SQL re-auth bypassing
  the whole permission system. M23 confirmed Billing/Invoicing is the most thoroughly dead feature found
  in the entire project — not even stub implementations exist for any of its 5 manager interfaces. **Phase
  2 is done.** Moving to Phase 3 (cross-cutting concerns): `auth.md`, `permissions-model.md`,
  `settings-catalog.md` (finalize), `reports-engine.md`, `jobs.md`, `notifications.md`, `integrations.md`,
  `audit-and-retention.md`, `multi-tenancy-and-deployment.md`.
- Session 1 continued: wrote `cross-cutting/auth.md` (synthesis only, no new source reading) from M01
  (primary), M12 (instructor-login confirmation), M02 (authn/authz handoff point), and `00-assembly-map.md`
  §4/§5 (BCL/SSO confirmation). Covers all 9 authentication modes (native, LDAP, AD, CAS, Shibboleth, ADFS,
  PortalGuard, hash-token "Portal", login-via-report) plus the deprecated custom hook; the two genuinely
  different session mechanisms (web dual session/cookie store vs. desktop ticket/`AuthenticationSession`
  model — confirmed *not* the same underlying concept, just a shared upstream orchestrator);
  `LookupAuthenticatedUserInClockWork`'s external-to-internal identity resolution (up to 4 id fields
  populatable at once, no exclusivity assertion); the SSO configuration-point catalog (cross-referencing
  M22's `IMiscTableSettings`/legacy `eMiscCode.LdapSettings` finding); and carried forward, verbatim and
  unsoftened, the fail-open plaintext-password fallback, the apparent absence of brute-force lockout on the
  native path, and flagged (not resolved) the instructor legacy-credential-path ambiguity as a genuine open
  question rather than asserting it's dead. 7 open questions logged for human follow-up.
- Session 1 continued: three more Phase 3 files completed in the same batch as `auth.md` (synthesis only,
  no new source reading). `cross-cutting/jobs.md` — full job inventory (7 Hangfire executors, the
  `ClockWorkDailyJob` predecessor, 3 `ServerExecutingContext` timers) from M09/M18/M19/M20; explains the
  confirmed-missing Hangfire bootstrap and the force-always-`Success` reliability bug. `cross-cutting/
  notifications.md` — consolidated ~25-row table of every email/letter/in-app/IM notification from
  M05/M07/M09/M14/M17; confirmed SMS doesn't exist anywhere beyond one unused enum value; clarified that
  the dead `IMessaging` channel breaks DropBox, the multi-access warning, reminder delivery, calendar-
  refresh broadcasts, and alt-format job broadcasts all at once (one root cause, several symptoms).
  `cross-cutting/integrations.md` — 10-system table from M10/M17/M19 plus cross-references; confirmed SFTP
  has no live caller anywhere in Phase 2 despite being fully built, and that the legacy ASMX/SOAP `WsProxy`
  client is completely unused across all 23 modules. All four Phase 3 batch-1 files done. Next: dispatch
  the remaining 4 (`permissions-model.md`, `reports-engine.md`, `audit-and-retention.md`,
  `multi-tenancy-and-deployment.md`); `settings-catalog.md` just needs a final light pass, not a full
  rewrite, since it was built incrementally through Phase 2.
- Session 1 continued: wrote `cross-cutting/multi-tenancy-and-deployment.md` (synthesis only, no new source
  reading) from M22 (primary — `InstanceInfo`/`ClockWorkServerConnectionInfoManager`/`Startup`/`Licensing`/
  `Updates`), `00-assembly-map.md` §1/§2.2/§2.5 (client/server topology, `Common.Core.Updates`/
  `Common.Web.Deploy*`), M20 (`ClockWorkServerCertificateJob`), M14/M17 (license-gated features). Concluded
  Clockwork is **single-tenant per deployment**: `eClockWorkServerInstanceName`'s "named instance" concept
  is a same-box multi-copy mechanism (e.g. prod+testing side by side), not multi-institution tenancy — no
  `InstitutionId`/`TenantId`-style column was found anywhere across all 23 modules, and the Setting catalog/
  license keys are scoped per server instance (= per deployment), not per tenant inside a shared install.
  Traced licensing end-to-end and confirmed it is **largely vestigial**: only one feature gate in the whole
  survey (`"Pdf Template"`, M17) actually enforces a license; `Group.LicensingProductName` is never read,
  the server-startup "CAL" check is loaded but never consulted, and Alt-Format's license gate (M14) is a
  hardcoded no-op. Restated the deployment topology (web+WCF co-located in one IIS process; desktop client
  the only genuine remote WCF caller) and the two ClockWorkWeb auto-updater Windows services in full detail,
  plus the separate certificate-renewal job (M20) as a third "keep the deployment healthy" mechanism.
  Flagged the registry-based server-connection-discovery mechanism (M22) as a container/IaC-incompatible
  deployment dependency split across three config stores (registry, `OldUserSetting`, Setting catalog).
  Carried forward prominently: the missing desktop-client `.exe`, the missing WCF activation mechanism, and
  all licensing-enforcement open questions. No PROGRESS.md rows changed besides the phase-status line and
  this entry.
- Session 1 continued: wrote `cross-cutting/audit-and-retention.md` (synthesis only, no new source reading)
  from M21 (primary — all 7 "audit"-adjacent mechanisms traced end to end), M01 (Students half of
  merge-duplicates, confirmed live), M19 (Courses half of merge-duplicates, confirmed fully built with zero
  contract/UI/job of any kind). States upfront that "audit" is not one system in Clockwork: lists all 7 M21
  mechanisms (`ClockWorkAudit` self-diagnostic, `General`/`ModificationHistoryItem` near-unused metadata, two
  separate unreachable Snapshot export/restore tools, `MarkedForDeletion`'s unfinished soft-delete scaffold,
  `OperationContexts` plumbing, `AppointmentLog` the one live mechanism with three dead readers, and the
  `Legacy` overlap) with live/dead/partial status and evidence per mechanism. Explains what both Snapshot
  tools (7-area SQL-script generator; 23-flag binary export+restore) were *for*, for a rebuild team deciding
  whether to recreate that capability. Documents `MarkedForDeletion`'s internal breakage in full (empty-SQL
  no-ops, 9 of 10 type-handlers would throw `InvalidCastException`, unimplemented archive/delete steps).
  Presents both merge-duplicates halves (Students/M01 live, Courses/M19 built-but-zero-exposure) side by side
  since they're one conceptual feature split by Phase 1's module boundaries. Closes with an explicit
  retained-today vs. intended-but-unfinished framing and a rebuild priority list. Updated the Phase 3 status
  row: 6 of 9 cross-cutting files now done (`auth.md`, `jobs.md`, `notifications.md`, `integrations.md`,
  `multi-tenancy-and-deployment.md`, `audit-and-retention.md`); `permissions-model.md`,
  `settings-catalog.md` (finalize), `reports-engine.md` remain.
- Session 1 continued: wrote `cross-cutting/permissions-model.md` (synthesis only, no new source reading)
  from M02 and M22 in full plus the "Actors and roles"/"Permissions and settings" sections of all other 21
  module files. Headline finding: the three non-interoperating permission mechanisms M02/M22 had already
  flagged turn out to be a floor, not the full picture — this pass found **seven more**, for ten total:
  ad hoc `OldUserSetting` booleans used as the authorization decision (M02/M14/M16), the legacy WinForms
  bitmask cache (M02), scattered hard-coded group-id-10 literal checks independent of `PeopleGroupManager
  .IsAdmin` (M01/M05/M22), a per-course instructor/alt-contact bitmask enforced only inside stored
  procedures (`ePermissionForCourse`, M11/M12), DynamicForms "authorized" control-id values reused as
  yes/no access gates (M04/M06/M13), stacked MVC `AuthorizeAttribute` filters with a confirmed no-op 4th
  gate (M14), the two ad hoc raw-SQL re-authentication admin pages (M22), network-topology-only gating via
  `Request.IsLocal` (M22), and bare identity-type-as-authorization for Instructor/Notetaker (M12/M13) where
  simply having a non-zero id in that identity field is the entire access model. Built a role ×
  `UserPermissionEnum`-applicability table (most non-staff roles — Instructor, Alt Contact, Notetaker,
  Veteran Counselor/Administrator, Alt-Format Volunteer, Report author — are **not subject to the central
  permission system at all**) and a module × actor × gate × enforced-server-side table covering all 23
  modules. Consolidated, in one place, every confirmed-ungated operation found across Phase 2 (previously
  scattered across M03/M04/M06/M07/M08/M09/M10/M11/M13/M15/M16/M17/M18/M19/M20/M21/M22's individual files
  and PROGRESS.md's own Security findings section), split by severity (arbitrary code/SQL execution first,
  then platform config, then ordinary business features) — noting M07's `AddWorkshop`/`DeleteWorkshop`/
  `ViewWorkshopGroupInWorkshopsScreen` as a distinct failure mode (catalog entries exist but are never
  read, vs. modules with no catalog entry at all) and M21's `MarkedForDeletion`/Snapshot tools as not even
  having a WCF contract to put a session check on. Cross-referenced (without duplicating) M22's 4-settings-
  mechanism finding to show where settings function as de facto permissions (`SETTING_Inventory_IsInventoryAdmin`/
  `_AllowedCatalogIds`) versus mere feature-enablement (`MODULES_ENABLED_*`, which is a product toggle with
  no role distinction, further decoupled from licensing since `Group.LicensingProductName` is never read)
  versus settings that genuinely are enforced server-side via `PermissionDeniedException` (M16's Online-Forms-
  queue/session-notes-approval settings). Updated the Phase 3 status row: 7 of 9 cross-cutting files now
  done; `settings-catalog.md` (finalize) and `reports-engine.md` remain.
- Session 1 continued: wrote `cross-cutting/reports-engine.md` (synthesis only) from M18 (primary) plus
  M19/M20/M14/M08/M13/M03 for the cross-module "point a setting at a report ID" extensibility pattern.
  Covers report structure, every `eFunctionType` category (SQL/C#-script/no-op/data-sync/email/file-import-
  export/encrypt-decrypt/DynamicForms/run-another-report/legacy-tail), the confirmed non-sandboxed
  Execute-C# mechanism, scheduling (cross-referencing `jobs.md` rather than duplicating it), output formats,
  a consolidated table of all 6 generic-extensibility consumer instances, and the carried-forward security
  findings (zero permission checks on 26 `IReport` ops, 3 never-read gating settings, the ad hoc re-auth
  report runner). Left the `ReportFunctions` WinForms-vs-WCF engine-duplication question open per M18.
- Session 1 continued: finalized `settings-catalog.md` — rewrote its opening "Key finding" section to
  reflect M22's definitive 4-mechanism answer (the version merged mid-Phase-2 only knew about 2). **Phase 3
  is now complete: all 8 `cross-cutting/*.md` files written, `settings-catalog.md` finalized.** Headline
  Phase 3 findings: authorization is enforced by 10 separate, non-interoperating mechanisms, not 1 (most
  non-staff roles aren't subject to the "real" one at all); configuration is split across 4 separate,
  mostly-uncoordinated settings stores; Clockwork is single-tenant-per-deployment, not multi-tenant; and
  licensing enforcement is largely vestigial (declared in multiple places, actually checked in almost
  none). Moving to Phase 4 (data model reconstruction): generating `data-model/export-queries.sql` from the
  accumulated evidence in `db-objects-referenced.md`, then pausing to ask the user to run it against the
  live database, per the plan's explicit instruction to stop here (Phases 5-7 can proceed while waiting,
  per the plan, but several of their conclusions — especially Phase 7's usage-signal-based rebuild-scope
  draft — depend on the DB export's row counts).
- Session 1 continued: generated `data-model/export-queries.sql` (read-only T-SQL: full schema dump,
  PK/FK/index reconstruction, every stored-proc/view/function definition — both a full live-DB dump and a
  narrower code-confirmed-names-only version, approximate row counts via partition stats, a dynamic-SQL
  scan for last-modified dates on any table with a plausible date column, and 9 targeted checks resolving
  specific open questions: does any invoice/payment table exist at all (M23), are job failures silently
  happening (M20), is calendar sync/Vets/Inventory/the current ServiceProvider model/Department/
  Communications genuinely unused (M10/M15/M14/M13/M11/M09)). Created `data-model/db-export/README.md`
  with the expected file-naming convention. **Stopping here per the plan's explicit instruction**: this
  needs the human to run it against the live database and save results before Phase 4 step 3 (ERD) can
  proceed. Pausing to report this milestone to the user rather than silently continuing through Phases
  5-7, since Phase 4 now genuinely depends on their action.
- Session 2 (2026-11-04/05): Human ran `export-queries.sql` against the live DB and saved results to
  `data-model/db-export/`. Resolved the Phase 1-3 targeted open questions directly from row counts/
  last-modified dates/object inventory (see Open questions log items 17/20/28/31 and the unnumbered
  addenda below them) — headline results: Inventory (M14) is live despite zero UI callers (managed by a
  client outside this decompile); calendar sync (M10) ran for years and went dormant exactly 2020-09-29;
  Billing (M23) confirmed dead at the DB layer too; Vets (M15) and the "current" ServiceProvider model
  (M13) were never provisioned in production at all (not merely unused); discovered a previously-unknown
  `cal_acoms` schema matching the plan's own known "CAL ACOMS sync" pain point, empty and unreferenced by
  any code or live SQL object — `[NEEDS-HUMAN]`. Wrote `synthesis/rebuild-scope-draft.md` (Phase 7) using
  these usage signals. Dispatched 8 batched subagents (up to 4 parallel at a time, one retry round after
  all 8 hit a shared rate limit mid-run and were resumed via SendMessage with no lost work) to fold the DB
  export into all 23 module files for Phase 4 step 3: corrected Mermaid ER diagrams against the confirmed
  live schema, added "Entity <-> table mapping" sections, and read ~150 live stored procedures/views/
  functions (many invisible to the C# decompile entirely) to fold new business logic back in. Major new
  findings beyond the targeted checks: a live authorization regression in `dbo.InstructorAllowed`
  (bitmask check commented out 2026-10-08, confirmed two independent ways — see Security findings); the
  staff test-booking grid (M08) calls stored procedures that no longer exist in the live DB at all — a
  live production bug; a previously-undocumented, heavily-used table `AccommodationsTest` (225,755 rows,
  M04/M08 boundary) missed entirely by Phases 1-3; M14's Alternative Format sub-domain (36+ stored
  procedures, the most elaborately built sub-system in the whole codebase) has **zero rows in every
  table** except a seeded lookup — essentially unused despite being the most invested-in feature, the
  inverse of Inventory; M16's full dynamic-form-type postfix inventory resolved (`PM`, `PJA`, `PC`, `PI`,
  `Hide`/`Hide2` identified; `PJC` debunked as not a real distinct type); M05 has a fully-built FIFO
  appointment waitlist and Zoom/Teams-shaped virtual-meeting support, both with zero rows and no real
  callers (built, never used); M09's "no server-side messaging implementation" finding was nuanced (not
  reversed) by a separate persistence layer that was missed in Phase 2 and has 2 real rows; M20's job
  system migration resolved decisively (modern `ClockWorkServerJob` ran again the day of this export;
  legacy `WindowsTaskJob`'s task table is empty, confirming retirement); M03's Cases feature confirmed
  essentially unadopted (3 rows, zero people ever attached to one); nobody has ever recorded *who*
  approved an accommodation request despite 57,904 live requests (the tracking columns have zero code
  references anywhere). Full detail is in each module's own file; no PROGRESS.md/db-objects-referenced.md
  edits were made by the subagents themselves (centralized here afterward to avoid concurrent-write
  races, per the lesson learned in Phase 3).
- **Session 3 (2026-11-05): Phases 5, 6 and 7 completed — the plan is now fully executed.** Dispatched 4
  parallel subagents: three "extraction" agents (grouped M01-M08, M09-M16, M17-M23) each read their 7-8
  module files in full and produced one temp file with four sections (screen-inventory rows, feature-
  catalog rows with a usage-signal classification, condensed pain-points, and an actors/workflows summary)
  — this single read pass fed both Phase 5 and Phase 7 without re-reading all 23 module files twice. A
  fourth, independent subagent (explicitly briefed as a fresh reviewer who had not written any of the map,
  per plan §7) ran Phase 6 verification in parallel: wrote a Python coverage-check script plus a 30-claim
  spot audit. All four completed without incident (no rate-limit interruptions this time). Orchestrator
  merged the three extraction outputs into `ui/screen-inventory.md` (235 rows) and `synthesis/
  feature-catalog.md` (765 rows, all carried forward from the module files' own Features tables), then
  wrote `ui/role-journeys.md` and `ui/walkthrough-checklist.md` directly (cross-module synthesis, not a
  mechanical merge) and `synthesis/improvement-opportunities.md` (consolidating the three groups' pain-
  points sections with this file's own Security findings and Cross-cutting pattern sections, plus the
  plan's two named UVic pain points) and `synthesis/capability-overview.md` (written from accumulated
  project knowledge, not re-derived from the extraction files). Phase 6's results: 100% Entity/DTO domain
  coverage; 98.4%/91.3%/~100% effective coverage of WCF operations/enums/pages-controllers once naming
  conventions are accounted for (each category's small number of genuine gaps listed in full in
  `coverage-report.md`); 30/30 spot-audited `[CODE]` claims confirmed correct (0% wrong rate, no module
  flagged for re-check). Temp extraction files left in `_tmp/` for traceability. **No new DB objects or
  module-file corrections resulted from Phase 6** — the map held up against independent review.
- **Session 4 (2026-11-06): Phase 8 added to the plan and run for the first time.** The user asked for two new,
  repeatable deliverables: a full `[NEEDS-HUMAN]` register, and a comprehensive bug register that specifically
  does NOT stop at "calls `IFoo.Bar`" — every interface citation had to be traced to its concrete implementing
  class and read like a debugger, not assumed correct. Added Phase 8 (§9) and ground rule 10 to
  `CLOCKWORK_FEATURE_MAP_PLAN.md` to make this a standing, rerunnable practice rather than a one-off. Traced
  `IUnivDataAccess`/`UnivDataAccessManager`→`UnivDataAccessDAO` centrally as the worked example (found 6 defects:
  `@@identity` misuse, silent scalar-type coercion, unparameterized+unlogged `DoesTableExist`/`DoesColumnExist`,
  missing exception handling on 3 of 7 methods, an undisposed-reader leak risk, and a hardcoded deprecated
  `SQLOLEDB` driver) — then dispatched 6 parallel subagents (grouped ~4 modules each: M01-04, M05-08, M09-12,
  M13-16, M17-20, M21-23), each tasked with (a) extracting every module's `[NEEDS-HUMAN]` item with full context,
  (b) compiling already-documented bugs as a verified baseline, and (c) tracing the interfaces specific to its
  modules into `Common.Core`/`Common.DAO.Impl` (and named sibling projects) for new defects, tagged
  VERIFIED/UNVERIFIED. Three of the six (M09-12, M13-16, M17-20) hit the session's usage/rate limit mid-run after
  writing most of their research but before writing output; resumed via `SendMessage` to each one's existing
  agent id once the limit reset, preserving their accumulated context rather than re-dispatching fresh agents —
  all three completed cleanly on resume. Merged all six `_tmp/deepdive-group-*.md` fragments (4,061 lines total)
  centrally into `synthesis/needs-human-register.md` (160 deduplicated questions: 5 cross-cutting + one list per
  module, explicitly excluding the 181-row blanket "screen layout is NEEDS-HUMAN" boilerplate as a single
  pointer to `ui/walkthrough-checklist.md` instead) and `synthesis/bug-register.md` (280 distinct `BUG-Mxx-NNN`
  ids: a "most severe" top-15 list, then baseline + new findings per module, then a short cross-cutting-patterns
  section). Headline new findings: a hardcoded, shared TripleDES key in `EncryptionClassLibrary.dll` confirmed
  reachable from live client-connection-info code in every installation (M22); a missing registry value crashes
  server bootstrap with an unhandled `NullReferenceException` rather than silently misconfiguring (M22); the
  test/exam auto-booker has no re-validation between its room search and its commit, so it can double-book a
  room (M08); the one method M05 documents as "fails atomically" against double-booking has no atomicity at all,
  and is used by two live, high-concurrency self-service booking paths; `AcademicTermManager.GetAcademicTerm`
  cannot correctly resolve a Dec-Jan-wrapping academic term, contradicting the module's own documented business
  rule, and sits under nearly every "current session's courses" query (M11); a Reports-engine function
  (`CrossReferenceActiveCourses`) has a confirmed live caller into a method that always throws
  `NotImplementedException` (M11); the vendor's own shipped self-update script already contains the disabled
  `InstructorAllowed` bitmask check next to a still-enforced `AltContactAllowed` script, reframing who should be
  asked whether the 2026-10-08 regression was deliberate (M11); `IDatabaseReportManager` (M18) turned out to be a
  thin wrapper over the *same* `UnivDataAccessManager` stack as M19, so all 6 of its bugs apply there too; and the
  modern "Execute C#" report-compile cache is structurally dead (a missing `Equals`/`GetHashCode` override means
  the dictionary lookup can never hit), so every execution recompiles from scratch with zero throttling effect
  (M18). `_tmp/deepdive-group-*.md` left in place for traceability, matching Phase 5-7 practice. No module-file
  corrections were needed — Phase 8's new findings supplement the existing module docs rather than contradict
  them, with one partial exception noted directly in `bug-register.md`/`needs-human-register.md`: M16's "raw SQL
  bypass" framing is corrected to clarify it is a layering bypass, not a SQL-injection vulnerability (the
  anonymous-facing INSERT is confirmed fully parameterized).
- **Session 5 (2026-11-07): Phase 8's new findings independently re-verified by six fresh agents.** The user
  asked to verify the "new" (interface-tracing) bug-register findings with a fresh agent, since they'd been
  produced quickly under real time pressure and never double-checked. Dispatched 6 fresh general-purpose agents
  with no shared context — one per the same module grouping as the original dispatch (M01-04, M05-08, M09-12,
  M13-16, M17-20, M21-23) — each re-opening every cited file/method itself and classifying every entry as
  CONFIRMED / CONFIRMED-WITH-CORRECTION / NOT-REPRODUCIBLE, per the same "don't trust the interface call, read the
  implementation" discipline the findings themselves were built on. Two agents (M01-04, M09-12) hit the shared
  usage/rate limit mid-run and were resumed via `SendMessage` to their existing agent ids rather than re-dispatched,
  preserving their accumulated work. Result across all 106 checked entries (every "New" entry plus the Most
  Severe section's cross-references): **86 CONFIRMED exactly as written, 19 CONFIRMED-WITH-CORRECTION, 0
  NOT-REPRODUCIBLE** — no finding turned out to be fabricated, mislocated, or contradicted by a guard/try-catch/
  transaction the original pass missed; every correction was a wording/attribution/count precision issue, not a
  retraction. Merged all 6 `_tmp/verify-group-*.md` fragments (1,041 lines total, left in place for traceability)
  centrally into `bug-register.md`: fixed the 19 corrections in place (including 4 that also appeared in the
  "Most severe" section, which quotes some module entries verbatim), flipped one UNVERIFIED tag to VERIFIED on new
  evidence (BUG-M09-015's null-return behavior, traced one hop deeper into `UserDAO.GetUser`), and added a short
  verification-methodology note to the register's intro. Headline corrections: Most Severe #11's own bracketed
  self-reference tag was wrong (`[BUG-M04-012]` instead of `[BUG-M04-014]`) and is now fixed; the AES passphrase
  in `EncryptionClassLibrary/AESEncryption.cs` is 257 characters, not "~150" as originally estimated; the AES-256
  IV is byte-for-byte identical to the key's first 16 bytes (not merely "derived from the same stream"), a more
  severe version of the original claim; and BUG-M02-009 had the severity backwards — it described the exact same
  no-primary-key `misc` table as Most Severe #7/BUG-M22-009, not a milder variant of it. No corrections required
  touching `needs-human-register.md`, which was out of scope for this pass (open questions, not verifiable
  code-level claims, so there was nothing for a fresh agent to independently confirm or refute).

- **Session 6 (2026-12-09): Full-coverage double-check of the entire map, at the user's request ("let's double
  check everything").** Two tasks run together, scoped by the user picking both options of a clarifying
  question: **(A)** re-verify every "### Baseline" bug-register entry (not just the "New" ones session 5
  covered) across all 23 modules, and **(B)** scale session 4's/Phase 6's 30-claim spot-audit up to full
  `[CODE]`-claim coverage of all 23 module files, all 8 `cross-cutting/*.md` files, the data-model trio
  (`data-model/erd.md`, `db-objects-referenced.md`, `settings-catalog.md`), and the 3 UI/role-journey files.
  Run as 9 parallel background agents (6 module-cluster groups of ~4 modules each, plus one each for
  cross-cutting, data-model, and UI), each writing only to its own `_tmp/audit-*.md` fragment; the
  coordinating session alone merged every fragment into the permanent files (same centralized-merge
  discipline as session 4's dispatch). All 9 agents hit the account-wide usage/rate-limit (HTTP 429)
  multiple times over the run and were resumed in place via `SendMessage` rather than restarted from scratch.
  - **Task A result: 176 Baseline entries re-verified across M01–M23. Zero fabricated or unreproducible
    findings.** 162 confirmed exactly as written; 13 confirmed with a wording/detail correction (now folded
    into `bug-register.md`); 1 (BUG-M22-002, the licensing-enforcement claim) flipped to NOT-REPRODUCIBLE —
    see below, this was the session's single biggest substantive correction.
  - **Task B result: several hundred individual `[CODE]` claims checked across all 34 target files** (every
    module file, every cross-cutting file, the data-model trio, and the 3 UI files). The large majority
    (roughly 85-90% file-by-file) were judged Correct exactly as written; every Partly-wrong/Wrong verdict
    was traced to source and, where it changed a substantive conclusion rather than a cosmetic count, folded
    into the affected file(s) — often more than one, since the same fact is frequently restated in a module
    file, the bug register, and one or more cross-cutting docs, and every occurrence needed its own fix, not
    just the first one found.
  - **Headline correction — licensing enforcement is real, not vestigial.** Three files
    (`bug-register.md` BUG-M22-002, `modules/M22-platform-admin.md`, and both
    `cross-cutting/multi-tenancy-and-deployment.md` and `cross-cutting/permissions-model.md`) had independently
    concluded `Group.LicensingProductName` is "declared but never read" and the server-startup "CAL" license
    check is "loaded but unconsumed." Both are wrong: `LicensingClientManager.GetProductStatus`/
    `LicensingClientWebClientManager.CheckIsModuleLicensed` read `LicensingProductName` and gate 24+
    first-party `ClockWorkWeb` pages on it; `MembershipManager.SetTokenGrantedStatus` reads the cached CAL
    value to cap concurrent sessions. Only M14's Alt-Format fourth gate remains a genuine hardcoded no-op —
    it does not generalize to a systemic pattern the way all four affected documents had claimed.
  - **New defect found incidentally** (not a documentation fix): `BUG-M17-016` —
    `AccommodationBatchLetterEmailsManager.SendLetters`'s "re-send if modified since last sent" rule sets
    `ShouldSend = false` in **both** branches of the deciding if/else, so a letter already sent once for a
    student/course is never re-sent again regardless of later accommodation changes, contradicting M17's own
    Business rule 9.
  - **Recurring numeric corrections** (each appeared in 2-4 places and needed fixing everywhere it did): the
    `IReport` WCF contract has **35** operations, not 26 (`bug-register.md`, `modules/M18-reports-engine.md`,
    `cross-cutting/permissions-model.md`, `cross-cutting/reports-engine.md`); `UserPermissionEnum` has **73**
    declared values, not ~52 (`modules/M02-permissions-settings.md`, `cross-cutting/permissions-model.md`);
    `Group.cs` has **35** members, not 33 (`modules/M22-platform-admin.md`); the `ReportFunctions.FunctionCode`
    enum has **128** members, not ~156 (`data-model/erd.md`, `db-objects-referenced.md`); Alt-Format has **19**
    `AlternativeFormat_*` tables and **38** `sp_AlternateFormat_*` procedures, not 18/32
    (`db-objects-referenced.md`, two places).
  - **`data-model/erd.md`'s solid-vs-dotted mermaid convention (solid = DB-enforced FK) was violated in 6+
    places** across M03/M05/M11/M16/M17×3/M18×2/M19×2 — a relationship drawn solid with no backing FK
    constraint, or (once, M17's `TempFiles`→`TempFileContext`) drawn to a table that doesn't exist under any
    name/casing in the live schema. All now corrected to dotted with an inline note, or removed where the
    target table is phantom.
  - **"Zero references"/"never used" claims that didn't hold up under a fresh search** — the exact failure
    mode this pass was asked to watch for. Clearest case: M13's `serviceproviderrequestshistory` was claimed
    dead (0 rows, 0 C# references) in both `erd.md` and `db-objects-referenced.md`; in fact
    `NotetakingDAO.CancelNotetakerAssignment` writes to it end-to-end through a real web page. Contrast with
    superficially identical claims (`AccommodationsRooms`, `Workshops_purpose`/`_target`) that *were*
    independently reconfirmed dead — the lesson (now noted in the data-model audit) is that each such claim
    needs its own check, not a pattern-matched assumption.
  - No BUG-ID was renumbered or removed. One new entry was legitimately added (BUG-M17-016, above); all
    other bug-register changes were in-place corrections to existing entries' wording.
  - `CLOCKWORK_FEATURE_MAP_PLAN.md` §7 (Phase 6) got a new step 4 documenting this session's
    "scale the spot-audit to full coverage" technique as a standing, repeatable practice (matching how §9/
    Phase 8 is already marked repeatable), so a future "double check everything" request has a methodology
    to point to instead of re-deriving one.
  - **Follow-up same session: added a `[CRITICAL]`/`[HIGH]`/`[MEDIUM]`/`[LOW]` severity tag to all 281
    `bug-register.md` entries**, at the user's request, for triage. One reader (the orchestrator, not a
    subagent) tagged every entry directly against one rubric for consistency; see the register's own
    "Severity key" section (top of file) for the rubric and the caveat that this is a judgment call, not an
    independently-verified fact like VERIFIED/UNVERIFIED. Final breakdown: **6 Critical, 44 High, 97 Medium,
    134 Low.** The 6 Critical entries: BUG-M01-006 (hardcoded desktop-login secret), BUG-M11-001 (live
    instructor-permission bypass), BUG-M18-001 (unsandboxed, unauthorized arbitrary-C#-execution in reports),
    BUG-M22-007 (missing registry value crashes server bootstrap), BUG-M22-010/BUG-M22-013 (hardcoded
    shared TripleDES key, same underlying defect kept as two IDs for module completeness).
  - **Incidental find while reading every entry for severity: the "Most severe" section's own bracket-tag
    IDs had drifted from the real IDs for 3 of its 15 items**, all in M11 — items #8, #9, and #15 pointed at
    `BUG-M11-001`/`BUG-M11-002`/`BUG-M11-005` (unrelated M11 bugs) instead of the correct
    `BUG-M11-009`/`BUG-M11-010`/`BUG-M11-012`. The module section's own "see Most Severe #N" cross-references
    were already correct; only the Most-Severe section's bracket tags needed fixing. Also re-synced
    Most-Severe item #12's stale "26" `IReport`-operation count to the already-corrected "35". All fixed in
    place with an inline note explaining the correction.
  - **Second follow-up same session: applied the same triage treatment to `synthesis/needs-human-register.md`**
    (unprompted — the natural sibling to the bug-register severity pass, since both Phase-8 registers are
    explicitly "designed to be extended on a future pass, not treated as final"). Added a
    `[BLOCKING]`/`[HIGH]`/`[MEDIUM]`/`[LOW]`/`[RESOLVED]` priority-to-resolve tag to all 181 open-question
    entries (the register's own "160" count was already stale — see above), under a purpose-built rubric
    documented in the register's own new "Priority key" section (distinct axis from bug severity: this one
    measures how urgent/valuable it is to go ask the question, not impact-if-true). One reader again, for
    consistency. Final breakdown: **3 Blocking, 29 High, 59 Medium, 89 Low, 1 Resolved.** The 3 Blocking
    items: Cross-cutting #1 (desktop client — unlocks a large fraction of the register at once), M11 #6 (was
    the live `InstructorAllowed` regression deliberate), M18 #2 (do the report-gating settings actually gate
    the unsandboxed C#-execution engine, sharpened by 119,337 recorded live executions). Verified via grep
    against the live file: 181 numbered items, 0 untagged, 0 double-tagged.
  - **Session 7 (2026-12-10): SME-handoff review surfaced two stale restatements session 6's full-coverage
    pass missed.** The user asked what should be handed to a subject-matter expert and whether the files had
    proper context; checking the synthesis-tier docs for self-consistency (the exact failure mode session 6
    was built to catch) found the "26→35 `IReport`-operations" correction and the "licensing is largely
    vestigial→actually enforced" reversal had each been fixed in their primary files but left stale in one
    or two others session 6's file list didn't cover: `cross-cutting/jobs.md` (still said 26), `modules/
    M22-platform-admin.md` (one DB-objects-referenced bullet still invoked the old "largely vestigial"
    framing even though this same file's own Pain points section already had the correction),
    `synthesis/improvement-opportunities.md` (both stale facts), and — most consequential —
    `synthesis/rebuild-scope-draft.md`, whose M22 row told a rebuild team to "drop the vestigial licensing
    checks," an actual actionable recommendation built on the reversed premise. All five fixed in place.
    **Lesson for future full-coverage passes**: extend the search to the `synthesis/` tier explicitly, not
    just `modules/`+`cross-cutting/`+`data-model/` — a corrected fact can still hide in a downstream
    consolidation document that quotes the original.

## Project complete

All 7 phases of `CLOCKWORK_FEATURE_MAP_PLAN.md` are done as of 2026-11-05; Phase 8 (repeatable, §9) has now
been run once as of 2026-11-06 and independently verified once as of 2026-11-07. Final deliverable count: 23
module files (761 features, `CW-M01-001` through
`CW-M23-006`), 8 cross-cutting files, a settings catalog, a DB-objects catalog, a full data-model export +
global ERD, 3 UI/role-journey files, a coverage report and verification log, 4 Phase-7 synthesis documents
(feature catalog, capability overview, improvement opportunities, rebuild-scope draft), and 2 Phase-8
registers (`synthesis/needs-human-register.md`, `synthesis/bug-register.md`) — see §10 of the plan for the
full file tree, now fully populated.

**The full, deduplicated list of every open `[NEEDS-HUMAN]` item is `synthesis/needs-human-register.md`**
(181 items, grouped by module plus a cross-cutting section, each now tagged with a priority-to-resolve rating
— 3 Blocking, 29 High, 59 Medium, 89 Low, 1 Resolved, see session 6) and **the full bug inventory — including new
defects found by tracing every cited interface down to its concrete implementation, not just the pain points
noticed incidentally while documenting features — is `synthesis/bug-register.md`** (281 distinct ids; every
interface-tracing finding has now been independently re-verified once, and every Baseline finding re-verified
once, see session log). Both
are designed to be extended on a future pass, not treated as final. The bullets below are a short,
non-exhaustive "if you only read one thing" summary of the former; see the register itself for the complete
list:

- **Desktop client questions (span nearly every module)**: is the WinForms desktop client still installed
  and used at all? Its `.exe` host project is absent from this decompile, yet it's the only plausible home
  for Jobs administration, Settings/Permissions editing, Room/Seat management, Workshop "Path A" management,
  and Inventory management — all screens this review could not locate anywhere else.
- **The 2026-10-08 `dbo.InstructorAllowed` permission regression** — deliberate or an unnoticed bug?
  (Security finding #9.)
- **Whether the CAL ACOMS sync (`cal_acoms` schema, 0 live rows) still runs, runs elsewhere, or was
  decommissioned** — directly relevant to a known pre-existing institutional pain point.
- **Whether Alt-Format's 36+-stored-procedure sub-system (zero rows in every table) should be rebuilt,
  simplified, or dropped**, given it's simultaneously the most-invested-in and least-used feature found.
- **Whether veteran-application review, accommodation-request approve/deny, and several other staff
  worklists happen through a tool outside this decompile or are genuinely unreachable today** — each is
  listed individually in the Open questions log (items 6-21) and in `ui/walkthrough-checklist.md` §9.
- **Whether calendar sync, appointment reminders, and the internal staff-messaging channel should be
  rebuilt as designed, redesigned, or dropped** — all three are fully-engineered but have no working
  delivery path in this decompile today.
- **Whether Billing/Invoicing (M23) and the Vets "Model B" rewrite (M15) represent real institutional
  intent to revisit, or are safe to drop entirely** — both are confirmed unimplemented/unreached at every
  layer including the live database schema.

See `synthesis/rebuild-scope-draft.md` for how these items currently map to MVP / Phase 2 / Drop /
needs-human-decision, `synthesis/improvement-opportunities.md` for the narrative pain-point and security
writeup, and the two Phase 8 registers (`synthesis/bug-register.md`, `synthesis/needs-human-register.md`)
for the complete, itemized versions of both.
