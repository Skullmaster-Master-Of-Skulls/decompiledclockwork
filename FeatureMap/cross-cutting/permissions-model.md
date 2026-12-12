# Cross-cutting: Permissions model

Status: done | Synthesis only, no new source reading beyond the module files and `PROGRESS.md` | Primary
sources: `modules/M02-permissions-settings.md` (the permission/old-setting model itself),
`modules/M22-platform-admin.md` (platform-scope permission gap + the 4-settings-mechanism map), plus the
"Actors and roles"/"Permissions and settings" sections of all other 21 module files (M01, M03–M21, M23).
Cross-references `cross-cutting/auth.md` (how a *session/identity* is established — this document starts
where that one ends: once you have an identity, what can you do with it) and `settings-catalog.md` (every
setting key; this document only reproduces the subset that functions as an access-control gate).

## 0. Headline finding

Clockwork has no single permission system. Across the 23 modules this synthesis found **at least ten
structurally different mechanisms** that decide "is this caller allowed to do this" — not three. Only one
of them (`UserPermissionEnum`/`IPermissionManager`) is the "real" permission system in the sense of having a
catalog, an admin editor (desktop-only), person/group/everyone resolution, and caching. Every other
mechanism is a one-off: an `OldUserSetting` boolean read directly inside an authorization handler, a
bitmask on a legacy entity, a hard-coded group-id check, a per-course bitmask enforced only inside a stored
procedure, a dynamic-form field repurposed as a yes/no gate, or — in the modules with the most powerful
operations (M18 Reports, M19 Data sync, M20 Jobs, M22 Platform) — **no mechanism at all**. None of these
interoperate: revoking access in one system does not revoke it in another, and for a large share of
operations traced in Phase 2, no form of access control beyond "has a valid authenticated session" was
found anywhere in the service-manager layer.

## 1. The permission model (`UserPermissionEnum`)

This is the one part of the system that looks and behaves like a real permission catalog.

- **73 declared values (corrected 2026-12-09 from "~52" — exact count via `[UserPermission(...)]` attribute count)**, grouped by `UserPermissionGroup` (7 groups): `USERSANDSTUDENTS`, `DISABILITY`,
  `APPOINTMENTS`, `EVENTSANDWORKSHOPS`, `MISC`, `CLOCKWORKADMIN`, `FORMS`. Representative members: `BookAppointments`,
  `ModifyAppointments`, `DeleteAppointments`, `DeleteAppointmentsIDidntCreate`, `CreateModifyAppWithNoAppType`,
  `ViewOthersSchedlue` [sic], `AddStudent`, `EditStudent`, `DeleteStudent`, `MergeTwoStudents`, `SeeStudentList`,
  `SeeStaffList`, `AddWorkshop`, `DeleteWorkshop`, `ViewWorkshopGroupInWorkshopsScreen`, `UseReports`,
  `UseAdminProgram`, `Admin_UsersResources`, `Admin_Appointments`, `Admin_Courses`, `Admin_Forms`, `Admin_Security`,
  `Admin_Misc`, `Admin_StudentWeb`, `Admin_ManageStudents`, `Admin_Diagnostic`, `Admin_SoftwareUpdates`,
  `Admin_Inventory`, `Admin_ClockWorkMainSettings`, `Admin_ToolsMenuItems`, `Admin_ManageRooms`, and the generic
  screen-level triad `ViewScreen`/`ModifyScreen`/`CreateScreen` (each parameterized by screen number, used for
  every DynamicForms/dynamic-screen gate app-wide — M01, M02, M16 are the heaviest consumers).
  `[CODE]` `modules/M02-permissions-settings.md` §Statuses

- **Assignment is person → group → everyone**, with person-level rows taking absolute precedence over
  group/everyone rows for the same code (not merged). Admins (`PeopleGroupManager.IsAdmin`, i.e. membership
  in the hard-coded group id `10`) bypass every non-screen, non-hidden permission without a stored-row
  lookup at all. `[CODE]` `PermissionManager.IsUserAllowed/LoadUserPermissionSet`

- **Polarity is encoded in the sign of the enum's numeric value**, not in a separate column:
  - *Negative* ("deny-style") codes — e.g. `BookAppointments`=-4, `DeleteAppointments`=-6, `EditStudent`=-8 —
    store `0`=allowed, non-zero=denied, and **default to allowed** when no row exists at all.
  - *Positive* ("grant-style") codes — e.g. `ViewScreen`, `UseAdminProgram`, `AddWorkshop` — store non-zero=allowed,
    and **default to denied** when no row exists.
  This means a newly-added permission's default-open/default-locked behaviour for every existing user is an
  implicit side effect of which sign its author picked, not an explicit design decision. `[CODE]` M02 Business
  rules 2–3.

- **Caching is asymmetric and can go stale under revocation.** A person-level permission change invalidates
  that person's own cache immediately; a *group*-level change does not proactively invalidate any member's
  cached permission set — members keep their old (possibly now-wrong) resolved permissions for up to the
  10-minute TTL. `[CODE]` M02 Business rule 5.

- **Who is actually subject to this system at all is narrower than it looks.** `UserPermissionEnum` resolves
  against a `PersonId` (the `People`/`Membership` identity used by students and staff). Several other roles
  this codebase treats as first-class actors are resolved via *different* identity fields on
  `ClockWorkIdentity` and have **no footprint in `UserPermissionEnum` at all**: Instructor, Alternate Contact
  (M12), Notetaker (M13), and — per M15 — there is no Veterans-specific role/permission/`eCoreGroup` value
  either. Tutors are the one exception: a Tutor *is* an ordinary `PersonId`-based record (just tagged
  `CoreGroup=Tutors`/group id 5), so in principle `UserPermissionEnum` could apply to them, but no
  Tutoring-specific permission code was found. `[CODE]` M01, M11, M12, M13, M15.

## 2. Enforcement mechanisms found (more than the three originally flagged)

Phase 2 flagged three non-interoperating mechanisms up front (M02, M22). Scanning every module's
"Permissions and settings" section for this synthesis surfaced **seven more**, all independent of each
other and of the three originally flagged. None of the ten below defers to, checks, or invalidates any of
the others.

| # | Mechanism | Where enforced | Scope / granularity | Evidence |
|---|---|---|---|---|
| 1 | **`UserPermissionEnum` via `IPermissionManager`** | `PermissionManager.IsUserAllowed`/`IsUserAllowedTo{View,Modify,Create}Screen`, consulted directly by a handful of managers (M01 admin ops, M05 appointment special-permission checks, M16 dynamic-screen access) | Person/group/everyone; 73 codes (corrected 2026-12-09 from ~52) + per-screen-number lists | M02 CW-M02-001..006; M05 "Permissions and settings"; M16 "Permissions and settings" |
| 2 | **Ad hoc `OldUserSetting`/`eSettingCode` boolean or list reads used *as* the authorization decision** | `Common.Web.Security`'s Inventory REST `AuthorizationHandler`s (`InventoryAdminHandler` etc., M02 CW-M02-017); M16's Online-Forms-queue and session-notes-approval checks (`PermissionDeniedException` thrown directly from the manager layer on an `OldUserSetting` list, not from `IPermissionManager`); M14's Inventory admin/catalog-ACL settings (`SETTING_Inventory_IsInventoryAdmin`, `SETTING_Inventory_AllowedCatalogIds`) | Per-user/group values from the M02 settings system, read directly instead of through the permission system | M02 CW-M02-017; M16 "Permissions and settings"; M14 "Permissions and settings" |
| 3 | **Legacy bitmask cache `ClockWorkAPI.AppPermissionsManager`** (WinForms) | `IsWhoAmIAllowed_allMatch/anyMatch` against an in-memory `Dictionary<personId,intBitmask>` fed by `App.GetPersonPermissionsForUser` | Desktop-client-only, "appointment schedule view" permission, structurally unrelated to `UserPermissionEnum` | M02 CW-M02-020 |
| 4 | **Hard-coded group-id-`10` ("admin") literal checks, scattered outside `IPermissionManager`** | M01's WCF `Role` id `10` check for impersonation/admin password-reset (a *session-ticket* role field, confirmed by M01 as *not* the same mechanism as `PeopleGroupManager.IsAdmin`'s own group-10 check); M05's `GetAllowedAppTypeIds` hard-codes group id `10` as the only caller allowed to ask about someone else; M22's `admin_settings_report.aspx` re-checks group `10` membership with its own raw SQL | Ad hoc, one-off re-implementations of "is this person a super-admin," each independently coded | M01 CW-M01-019/022; M05 CW-M05-021/Business rule 10; M22 CW-M22-019 |
| 5 | **Per-course instructor/alternate-contact bitmask (`ePermissionForCourse`)** | `dbo.InstructorAllowed`/`dbo.AltContactAllowed` (stored procedures) | Per-course, three combinable flags (`ReceiveEmails`/`AccessTestInfoOnline`/`AccessAccommodationLettersOnline`); a completely separate authorization model from `UserPermissionEnum`, scoped to the Instructor Portal only | M11 "Permissions and settings"; M12 "Permissions and settings" |
| 6 | **Dynamic-form "authorized" control-id values reused as yes/no access gates** | Arbitrary per-student/per-tutor DynamicForms field values, read directly by feature code as a boolean | `NOTETAKINGB_NotetakerApprovedForAllCoursesCid` (M13), `TUTORING_TutorIsAuthorizedCid`/`StudentIsAuthorizedCid` (M06/M13), `SELFREGC_ControlIdToAuthorizeStudentForAccommodationsRequestSystem` (M04) — configured and stored entirely outside both the permission system and the typed settings catalog | M04, M06, M13 "Permissions and settings" |
| 7 | **Stacked ASP.NET MVC `AuthorizeAttribute` filters** | M14's Alt-Format Area: `ClockWorkRegisteredStudentRequired` → `AlternateFormatAccommodationRequired` → `AlternateFormatConfidentialityAgreementRequired` → `AlternateFormatLicenseRequired` | A fourth, ASP.NET-native authorization layer, independent of the WCF-side mechanisms above — and its 4th gate is a confirmed no-op (`return true` unconditionally) | M14 "Permissions and settings"; M14 Security findings |
| 8 | **Ad hoc raw-SQL "re-type your password" re-authentication**, bypassing the whole permission system | `admin_settings_update.aspx` (clears all caches) and `admin_settings_report.aspx` (runs *any* report id with free-text parameters) each independently re-check username/password against `userinfo`/`peoplegroups` with their own SQL | A second, parallel "login" concept that exists purely inside two admin pages, with no relationship to the session established at normal login | M22 CW-M22-018/019 |
| 9 | **Network-topology-only gating (no identity check at all)** | `admin_settings_InstallCheck.aspx` redirects away unless `Request.IsLocal` — i.e. the only "permission" is being on the server box itself | Not a permission check in any conventional sense; included here because it is the sole access control on that page (DB connectivity test, SMTP test, `web.config` section encrypt/decrypt, ad hoc LDAP credential test) | M22 CW-M22-017 |
| 10 | **Identity-type-as-authorization** (no permission check of any kind, by design) | Instructor Portal (M12), Notetaker identity (M13): simply possessing a non-zero `InstructorId`/notetaker id on the resolved `ClockWorkIdentity` is the entire authorization model — there is no further permission or role check once that identity resolves | M12 "Permissions and settings"; M13 "Permissions and settings" |

**Practical implication:** because these ten mechanisms don't interoperate, "what can user X do" cannot be
answered from any single table or admin screen today, and a permission revoked in one system (say,
`UserPermissionEnum`) has no effect on access granted through another (say, an `OldUserSetting` boolean, a
dynamic-form "authorized" flag, or simply being an Instructor-typed identity). A rebuild should converge on
one model; see `synthesis/improvement-opportunities.md` (Phase 7) for the consolidated recommendation.

## 3. Role × permission matrix

### 3a. Role × `UserPermissionEnum` applicability

Most roles in Clockwork are **not** subject to `UserPermissionEnum` at all — they are authorized (if at
all) by one of the other nine mechanisms in §2. This table shows, per role, whether the central permission
system applies, and if so, how.

| Role | Subject to `UserPermissionEnum`? | How | Evidence |
|---|---|---|---|
| **Student** | Partially | No student-facing `UserPermissionEnum` codes found; students are gated by session/role attributes (`[ClockWorkRegisteredStudentRequired]` etc.) and by module-specific settings, not by this permission catalog. | M03, M04, M14 |
| **Staff (general)** | Yes | Full person→group→everyone resolution; most `UserPermissionEnum` codes are staff-facing (appointments, students, courses, forms). | M01, M02, M05 |
| **Admin (group id 10)** | Yes, but bypasses it | `PeopleGroupManager.IsAdmin` short-circuits to "allowed" for every non-screen, non-hidden code without a stored-row lookup. | M02 CW-M02-003 |
| **Instructor** | No | Identity resolved via `InstructorId`, not `PersonId`; authorized instead by mechanism #5 (`ePermissionForCourse`) and module settings/toggles. | M11, M12 |
| **Alternate Contact** | No | Same as Instructor; own `AlternateContactId`, same `ePermissionForCourse` mechanism. | M11, M12 |
| **Notetaker** | No | Own identity field, no M02 involvement; gated by mechanism #6 (dynamic-form "authorized" flags) if gated at all. | M13 |
| **Tutor** | Not confirmed | Ordinary `PersonId` + group-5 membership — *could* be gated by `UserPermissionEnum` in principle, but no Tutoring-specific code was found; actual gate (if any) is a DynamicForms "authorized" flag (mechanism #6). | M06, M13 |
| **Proctor / Reader / Scribe** | Not found | Staff-type person record; no dedicated permission code found for sitting assignment. | M08 |
| **Veteran Benefit Counselor / Administrator** | No | Confirmed: no distinct permission/role/`eCoreGroup` value anywhere; "review" is two DynamicForms controls on a staff screen gated only by the generic `ViewScreen`/`ModifyScreen` for whatever screen number those controls live on (itself unlocated — no web page renders that screen in this decompile). | M15 |
| **Alt-Format Volunteer** | No | A `Staff`-type person record tagged by group title only; no permission code found. | M14 |
| **Inventory admin / Inventory user** | No (parallel ACL) | Gated entirely by mechanism #2 (`SETTING_Inventory_IsInventoryAdmin`, `SETTING_Inventory_AllowedCatalogIds`), not by `UserPermissionEnum`. | M14 |
| **Report author / runner** | No | No `eUserPermissionType` entry exists for Reports at all (confirmed absence); the settings that look like they should gate this (`SETTING_Reports_CreateOrEditReports`, `SETTING_AvailableReports`, `SETTING_Reports_AvailableReportGroups`) are declared but never read by any code in this decompile. | M18 |
| **System / background job** | N/A | Runs as `WhoAmI=0`; not a permission subject. | M19, M20 |
| **Desktop WinForms admin tool** | Yes (editor) | The only confirmed UI that edits raw `UserPermissionEnum`/`OldUserSetting` rows per person/group/everyone — but the `.exe` host project itself is absent from this decompile. | M02 |
| **REST API consumer** | Partially, via a different path | Not routed through `IPermissionManager` for Inventory; routed through mechanism #2 instead. | M02 CW-M02-017 |

### 3b. Role × module/feature-area — gate mechanism and enforcement status

This is the practical "who can do what, checked how" table: one row per module in Phase-2 processing order,
the primary actor(s) from that module's own "Actors and roles" section, the gate that was actually found
(if any), and whether it is enforced **server-side** (i.e. in the WCF service-manager/manager layer, not
just hidden in a UI). Cells marked **NONE FOUND** are expanded with full evidence in §4.

| Module | Primary actor(s) | Gate found | Enforced server-side? | Evidence |
|---|---|---|---|---|
| M01 People/accounts | Student, Staff, Admin | `UserPermissionEnum` (`UseAdminProgram`+`Admin_UsersResources`/`Admin_ManageStudents`), `ViewScreen`/`ModifyScreen`/`CreateScreen`, WCF `Role` id 10 (impersonation) | Yes | M01 §Permissions |
| M02 Permissions/settings | Admin (self), Staff/Student (self-service) | `IPermissionManager` + admin-only guard (`PermissionDeniedException`) on viewing another person's/group's settings | Yes | M02 Business rule 8 |
| M03 Intake/cases/files | Prospective student (public), Staff, Student | **NONE FOUND** for Cases, Intake, StudentFiles, or staff drop-list reassignment; student pages use generic role attributes only | No | M03 §Permissions |
| M04 Accommodations | Student, Staff, Instructor | **NONE FOUND** for staff approve/deny (`UpdateRequestStatus`); student self-reg gated only by generic login | No (no code gates approve/deny at all) | M04 §Permissions |
| M05 Appointments core | Staff, Student | `UserPermissionEnum` (`DeleteAppointments`, `DeleteAppointmentsIDidntCreate`, `CreateModifyAppWithNoAppType`, `ModifyAppointments`, `ViewOthersSchedlue`) + hard-coded group-10 check | Yes | M05 §Permissions |
| M06 Availability/rooms | Staff, Tutor | **NONE FOUND** — confirmed no Room/Seat/Availability-specific `eUserPermissionType` value and no authorization check in any service-manager class | No | M06 §Permissions |
| M07 Workshops | Staff, Student | `UserPermissionEnum` codes exist (`ViewWorkshopGroupInWorkshopsScreen`, `AddWorkshop`, `DeleteWorkshop`) **but no enforcement of them was found in the traced manager/DAO code** — a declared-but-unenforced case, distinct from "no code exists" | No (declared, unread) | M07 §Permissions |
| M08 Test/exam booking | Student, Instructor, Staff, Proctor | **NONE FOUND** inside the WCF service-manager layer; only a baked-in "confirm instructor/alt-contact owns this course" check on specific reads | No (one narrow exception) | M08 §Permissions |
| M09 Reminders/alerts/tasks | Staff, Student, Instructor | **NONE FOUND** beyond a valid session; confirmed by reading `AlertTriggerServiceManager`/`AppointmentsReminderServiceManager`/`TaskServiceManager`/`TaskGroupServiceManager` | No | M09 §Permissions |
| M10 Calendar sync | Admin (config only) | **NONE FOUND**; gating is whatever generically protects the settings screen plus per-provider license check | No | M10 §Permissions |
| M11 Courses/terms | Staff, Instructor, Alt contact | `ePermissionForCourse` bitmask (mechanism #5) for instructor/alt-contact course access; **no role check inside `CourseRegistrationServiceManager`/`LookupCourseServiceManager`** for staff-side ops | Yes (instructor/alt-contact), No (staff ops) | M11 §Permissions |
| M12 Instructor portal | Instructor, Alt contact | Identity-type-as-authorization (mechanism #10) + `ePermissionForCourse` for alt-contacts | Partial (alt-contact only) | M12 §Permissions |
| M13 Service providers | Notetaker, Tutor, Student | DynamicForms "authorized" flags (mechanism #6); **no staff-facing approval/roster-management screen found anywhere** | No (no real permission involvement) | M13 §Permissions |
| M14 Alt-Format/Inventory | Student, Staff, Inventory admin/user | Stacked MVC `AuthorizeAttribute`s (mechanism #7, 4th gate is a no-op) for Alt-Format; `OldUserSetting`-based ACL (mechanism #2) for Inventory | Partial — Alt-Format 3 of 4 real; Inventory yes but parallel to the real permission system | M14 §Permissions |
| M15 Veterans | Student, Counselor, Administrator | **NONE FOUND** — no Veterans-specific permission/role/`eCoreGroup`; counselor/admin review is an unlocated generic screen gate | No (effectively unconfirmable) | M15 §Permissions |
| M16 Forms/surveys/workflows | Staff, Trainee, Supervisor, Student, Anonymous | `ViewScreen`/`ModifyScreen`/`CreateScreen` (heaviest consumer in the app); `SETTING_FormApprovalOptions`/`SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue` enforced via `PermissionDeniedException` in the manager layer (not just UI) | Yes | M16 §Permissions |
| M17 Documents/templates/email | Staff (template authoring) | **NONE FOUND** for templates, mail-merging, email, or file storage anywhere in this module's own code | No | M17 §Permissions |
| M18 Reports engine | Staff (author/runner) | **NONE FOUND** on any of `IReport`'s 35 WCF operations (corrected 2026-12-09 from 26), including arbitrary SQL/"Execute C#" execution | No | M18 §Permissions; PROGRESS.md Security findings |
| M19 Data sync/integration | System/job, Staff (config only) | **NONE FOUND** on any operation, including `IUnivDataAccess.ExecuteNonQuery` (arbitrary SQL against Clockwork's own DB by default) | No | M19 §Permissions; PROGRESS.md Security findings |
| M20 Jobs/scheduling | System/Hangfire, "any authenticated WCF caller" | **NONE FOUND** on `IClockWorkServerJob`/`IDailyJob` — any authenticated caller can create/edit/schedule/run-now any job, including steps that execute arbitrary SQL via M18/M19 | No | M20 §Permissions; PROGRESS.md Security findings |
| M21 Audit/snapshots/lifecycle | Staff (intended, unreached) | **NONE FOUND**; `MarkedForDeletion` and both Snapshot mechanisms have no WCF contract at all, so not even a session check applies — reachable only by writing new code | No (and partly not reachable regardless) | M21 §Permissions |
| M22 Platform/admin | Admin/IT, System | **NONE FOUND** on `IWebSettings`/`IMiscTableSettings`/`ILicensing`/`IUpdater`/`IServerCache`/`IPeopleCache`/`IReferenceTableSetting`; the only real access control is session-/IIS-level (`Request.IsLocal`) or the two ad hoc re-auth pages (mechanisms #8–9) | No (except the two ad hoc pages) | M22 §Permissions; PROGRESS.md Security findings |
| M23 Billing/Invoicing | — (no live actor) | N/A — no implementation exists at all, so nothing is reachable to gate | N/A | M23 §Permissions |

## 4. Consolidated ungated/no-permission-check findings

This section pulls together, in one place, every module where Phase 2 confirmed **zero server-side
permission check** on a real (or potentially real) operation — the single most important section of this
document for a pre-rebuild security review. Ordered by severity of what the ungated operation can actually
do, not by module number.

### 4a. Arbitrary code/SQL execution with zero permission check (most severe)

- **M18 (Reports engine):** "Execute C#" report steps run with no AppDomain isolation and no code
  allow-list — a script can `import Databases`/LDAP/filesystem assemblies freely. **Zero permission checks
  exist on any of `IReport`'s 35 WCF operations (corrected 2026-12-09 from 26 — independently triple-counted)**
  — any authenticated caller can create, edit, delete, or
  run any report, including ones with full raw DB write access via `IDatabaseReportManager.ExecuteNonQuery`.
  The three settings that look like they should gate report creation/visibility
  (`SETTING_Reports_CreateOrEditReports`, `SETTING_AvailableReports`, `SETTING_Reports_AvailableReportGroups`)
  are declared but never read by any code in this decompile. `[CODE]`
- **M19 (Data sync):** `IUnivDataAccess.ExecuteNonQuery` accepts arbitrary caller-supplied SQL with zero
  query validation and zero permission check, defaulting to Clockwork's own production database connection.
  `[CODE]`
- **M20 (Jobs):** no permission check on `IClockWorkServerJob`/`IDailyJob` — any authenticated caller can
  create/schedule/run-now any job, including job steps that themselves call into M18's unsandboxed report
  engine or M19's arbitrary-SQL operation. `[CODE]`
- **M22 (Platform):** `admin_settings_report.aspx` independently re-authenticates with its own raw SQL
  against `userinfo`/`peoplegroups`, then lets the caller run **any** report id with free-text
  pipe-delimited parameters — a second, parallel path into the same M18 unsandboxed engine, protected only
  by that page's own bespoke check (mechanism #8), not by the main permission system. `[CODE]`

### 4b. Platform/configuration operations with zero permission check

- **M22 (Platform):** no permission check on any operation of `IWebSettings` (save/clear-cache the entire
  institution-wide Setting catalog), `IMiscTableSettings` (LDAP connection info, login method), `ILicensing`
  (import/validate license keys), `IUpdater`/`IUpdaterRequired`/`IClientUpdate` (push/pull update files),
  `IServerCache`/`IPeopleCache` (invalidate every server cache), or `IReferenceTableSetting`. `[CODE]`
- **M02 (Permissions/settings itself):** the REST Inventory authorization handlers decide access from an
  `OldUserSetting` boolean read directly, bypassing `IPermissionManager` — not literally "no check," but a
  check that lives outside the permission system entirely, with the same practical effect (a permission
  revoked centrally has no bearing on this path). `[CODE]`

### 4c. Feature/business operations with zero permission check

- **M03 (Intake/cases/files):** no dedicated permission for Cases, Intake queue, Student Files queue, or
  staff caseload-reassignment ("drop-list") — these screens (if they exist outside the desktop client) are,
  at best, gated by the generic `ViewScreen`/`ModifyScreen` check, unconfirmed. `[CODE]`/`[NEEDS-HUMAN]`
- **M04 (Accommodations):** no permission constant gates `UpdateRequestStatus` (staff approve/deny a
  self-registered accommodation request) — consistent with the fact that no UI caller for this operation was
  found either. `[CODE]`
- **M06 (Availability/rooms/seats):** confirmed no Room/Seat/Availability-specific permission value exists
  anywhere, and no authorization check in any service-manager class in the module. `[CODE]`
- **M07 (Workshops):** `ViewWorkshopGroupInWorkshopsScreen`/`AddWorkshop`/`DeleteWorkshop` are declared in the
  `UserPermissionEnum` catalog but **never consulted** by any traced manager/DAO code — catalog entries with
  no enforcement, a distinct failure mode from modules with no catalog entry at all. `[CODE]`
- **M08 (Test/exam booking):** no access-control code inside the test-booking service-manager layer itself;
  the one exception is a baked-in "does this instructor/alt-contact own this course" check on specific reads.
  `[CODE]`
- **M09 (Reminders/alerts/tasks):** no permission flag or role check on any `AlertTrigger`/
  `AppointmentsReminder`/`Task`/`TaskGroup` operation beyond a valid authenticated session. `[CODE]`
- **M10 (Calendar sync):** no sync-specific permission flag anywhere; gating is whatever generic admin
  permission protects the settings screen plus a per-provider license check (also unenforced-in-practice
  per M22's licensing findings). `[CODE]`
- **M11 (Courses/terms):** no role/permission check inside `CourseRegistrationServiceManager`/
  `LookupCourseServiceManager` for staff-side operations (the module's one real gate, `ePermissionForCourse`,
  only covers instructor/alt-contact course access, not staff CRUD). `[CODE]`
- **M13 (Service providers):** no staff-facing screen for approving a new notetaker/tutor application or
  managing the roster was found anywhere — whatever sets the "authorized" dynamic-form flags that gate these
  roles happens, if at all, through a generic DynamicForms edit screen outside this module's own code.
  `[CODE]`/`[NEEDS-HUMAN]`
- **M15 (Veterans):** confirmed no Veterans-specific permission, role, or `eCoreGroup` value exists anywhere
  in the codebase; benefit-counselor/administrator review relies on the generic `ViewScreen`/`ModifyScreen`
  gate for a staff screen that was never located in this decompile — meaning this module's staff-side access
  control cannot even be confirmed to exist, let alone be enforced. `[CODE]`/`[NEEDS-HUMAN]`
- **M16 (Forms/Workflows):** Custom Forms *authoring* and *Workflows* have no permission or setting gate of
  any kind — consistent with both having no confirmed UI caller either. (Contrast with the same module's
  Dynamic Forms/Online Forms/session-notes paths, which genuinely are gated — see §3b.) `[CODE]`
- **M17 (Documents/templates/email):** no permission code or `Common.Web.Security` requirement/handler
  specific to templates, mail-merging, email, or file storage anywhere in this module. The one precise fact
  confirmed: template *authoring* has no caller anywhere except the generic WinForms/REST/local
  client-manager plumbing — no web page of any kind invokes it. `[CODE]`/`[NEEDS-HUMAN]`
- **M21 (Audit/snapshots/lifecycle):** no permission flag for any mechanism in this module. `ClockWorkAudit`
  and `AppointmentLog` have at least a WCF-session gate; `MarkedForDeletion` and both Snapshot export/restore
  mechanisms have **no WCF contract at all**, so there isn't even a session check standing between them and
  anyone who could write code to call the Core/DAO classes directly. `[CODE]`

### 4d. Pattern across 4a–4c

The modules with the most powerful, most dangerous operations (M18 arbitrary C#/SQL, M19 arbitrary SQL, M20
job scheduling, M22 platform config/licensing/updates) are consistently the ones with **zero** permission
checks, while several ordinary business-feature modules (M03, M04, M06, M08, M09, M10, M13, M15, M17, M21)
also have no permission check but are lower-severity because the data they touch is narrower. The two
modules that *do* implement ad hoc re-authentication (M22's two admin pages) did so by writing a second,
parallel, bespoke login check rather than by using the existing `UserPermissionEnum`/`IPermissionManager`
system that was sitting right there — itself informative: the pattern suggests the developers who built
these particular screens either didn't know about or didn't trust the central permission system.

## 5. Settings vs. permissions: where the boundary blurs

`settings-catalog.md` documents the four real settings/configuration mechanisms M22 definitively mapped
(`OldUserSetting`/M02, `misc`/`eMiscCode`, the modern `Setting`/`AppSetting` catalog, `MiscSafe`) plus the
misleadingly-named `IReferenceTableSetting` lookup helper. This section only covers how that settings
machinery gets used **as if it were the permission system** — a distinction worth keeping sharp for a
rebuild, since collapsing "is this feature turned on" and "is this caller allowed to use it" together is
part of why Clockwork ended up with ten enforcement mechanisms instead of one.

- **`MODULES_ENABLED_*` flags are feature *enablement*, not access control.** `MODULES_ENABLED_Instructor`,
  `MODULES_ENABLED_Workshops`, `MODULES_ENABLED_Veterans`, `MODULES_ENABLED_OnlineForms`,
  `MODULES_ENABLED_TestBooking`, `MODULES_ENABLED_SelfReg`, etc. are per-instance (or, per M02's finding,
  sometimes per-user/group) on/off switches checked at the top of a module's master page or controller —
  if off, every caller (regardless of role) sees a "module disabled"/"not allowed" page. This is a product
  toggle, not a security boundary: it does not distinguish between roles. **Corrected 2026-12-09:** the
  parallel `Group.LicensingProductName` metadata (per M22 CW-M22-012) is **not** "declared but never read" as
  previously stated here — `LicensingClientManager.GetProductStatus(Group)` reads it directly, and
  `LicensingClientWebClientManager.CheckIsModuleLicensed`/`IsModuleLicensed` — reachable from 24 first-party
  `ClockWorkWeb` pages — use it to redirect to a "not licensed" page. So "module enabled" and "module
  licensed" are two independent, uncoordinated-with-each-other gates, both real, layered on top of whatever
  real permission/role check (if any) exists underneath. `[CODE]` M01, M07, M12, M15, M16; M22 CW-M22-012.
- **Several modules use an `OldUserSetting` value as a genuine, enforced per-user ACL — functionally a
  permission, structurally a setting.** `SETTING_Inventory_IsInventoryAdmin` (boolean "is this user an
  inventory admin") and `SETTING_Inventory_AllowedCatalogIds` (concatenated-int-list ACL of which catalogs a
  non-admin inventory user may touch) are the clearest case: these are read directly as the authorization
  decision for Inventory operations (M02 CW-M02-017, M14), with no `UserPermissionEnum` involvement at all.
  The same pattern recurs, less formally, in the DynamicForms "authorized" control-id flags (mechanism #6,
  §2) used by Notetaking/Tutoring/Self-Reg. **Recommendation for the rebuild:** any setting that is actually
  functioning as a per-user/per-catalog access-control list should be modelled as a permission, not a
  setting, even if the legacy schema stores it the same way M02's other ~560 `eSettingCode` values are
  stored. `[CODE]`
- **Some settings-gated flows *are* enforced server-side, closing the gap between "hidden in the UI" and
  "actually blocked."** M16's `SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue` and
  `SETTING_FormApprovalOptions` both throw `PermissionDeniedException` from inside the manager layer if a
  staff member's settings don't include the form/queue they're trying to access — this is meaningfully
  different from (and better than) a setting that merely controls what a page chooses to render. Worth
  preserving this enforcement pattern specifically, even while consolidating the underlying mechanism.
  `[CODE]` M16 §Permissions.
- **The `eSettingCode.System`/M22-`AppSetting` overlap M02 already flagged (institution-wide config like
  SMTP, DB name, server URL stored as "everyone"-level `OldUserSetting` rows, functionally identical to what
  the modern per-instance `Setting`/`AppSetting` catalog is for) is a duplication of *storage*, not of
  *access control* — neither copy has a permission check of its own (§4b), so the duplication doesn't
  create a distinct security question, just a configuration-clarity one already covered in
  `settings-catalog.md`.** `[CODE]` M02 Business rule 18; M22 §Definitive settings/configuration inventory.

## 6. Open questions `[NEEDS-HUMAN]`

1. Given ten non-interoperating enforcement mechanisms, is there any institutional documentation (even
   informal) of which mechanism is understood to be authoritative for which feature area today? This
   synthesis found no code-level arbitration between them.
2. For the modules with literally no permission check on powerful operations (M18 report C#/SQL execution,
   M19 arbitrary SQL, M20 job scheduling, M22 platform config/licensing/updates) — is reachability in
   practice limited by something outside this decompile (e.g. the WinForms admin tool, which is the only
   confirmed caller for several of these, simply isn't distributed to most staff)? This is the same question
   M18's own open questions raised; this document treats it as unresolved, not assumed-safe.
3. Is the per-course `ePermissionForCourse` bitmask (mechanism #5) ever edited through any UI found in this
   decompile, or — like several other staff-facing admin screens — is it desktop-client-only and therefore
   invisible to this pass?
4. For M15 (Veterans) specifically: since no staff screen that renders the benefit-counselor/administrator
   review controls was ever located, can staff confirm whether this review step is reachable at all today,
   and if so, through what UI?
5. Should the rebuild preserve the sign-of-enum-value polarity convention (§1) at all, or replace it with an
   explicit allow/deny column per permission — given how easy the current convention is to get backwards
   when adding a new permission?

## 7. Recommendation for the rebuild (carried into `synthesis/improvement-opportunities.md`, Phase 7)

Converge on **one** permission model with: (a) a single catalog of permissions (merging `UserPermissionEnum`,
the per-course `ePermissionForCourse` bitmask, and the Inventory-style settings-as-ACL pattern into one
shape), (b) one resolution order (person/group/role/everyone, explicit and documented, not sign-dependent),
(c) one enforcement point per operation — ideally a single authorization check reused by WCF, REST, and web
MVC alike instead of three separate stacks (`IPermissionManager` calls, `AuthorizationHandler`s, MVC
`AuthorizeAttribute`s) — and (d) mandatory, non-optional permission checks on every operation that can
execute arbitrary SQL/C#, schedule jobs, or alter platform-wide configuration, closing the gap documented in
§4 before any of that functionality is carried forward.
