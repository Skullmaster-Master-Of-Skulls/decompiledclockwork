# Deep-dive group A: M01-M04 (people/accounts/identity, permissions/settings, intake/cases/files, accommodations/requests)

Produced by a dedicated deep-dive pass over the already-written M01-M04 module docs plus direct reading of the
concrete implementation classes behind the interfaces those docs treated as black boxes. Clean-room: behavior
described in plain language; identifiers are evidence citations only.

---

## Part 1 — NEEDS-HUMAN register

Deduplicated across each module file's own "Open questions [NEEDS-HUMAN]" section, other inline `[NEEDS-HUMAN]`
tags in the module body, and `PROGRESS.md`'s "Open questions log". The generic "every screen's layout is
[NEEDS-HUMAN]" boilerplate is excluded (handled centrally).

### M01 — People, accounts and identity

**M01: No admin screen found anywhere for people/group/container management.** Context: `IAdminPeople`/
`IAdminGroup` have a complete WCF contract + service manager + client-proxy stack for looking up accounts by
username, and for group/container CRUD and membership management (CW-M01-030, 037-039) — but no consumer of
either interface exists in any decompiled web, WinForms-API, or DynamicScreens project. Either this is reachable
only from the desktop-client `.exe` host that isn't part of this decompile, or the functionality is effectively
retired and admins manage people/groups some other way (direct DB edits? a tool outside scope?). This matters for
a rebuild because it determines whether "manage people and groups" needs a new screen built from scratch or
whether it can be scoped out as something staff don't actually use through this path. Found in:
`modules/M01-people-accounts-identity.md` § Open questions #1, § Pain points #7.

**M01: Is any account lockout actually enforced for native ClockWork login?** Context: `PasswordPolicy` has
`MaxFailedAttempts`/`LockoutDurationMinutes` fields with sensible defaults and a WCF operation to edit them, but
no counting/lockout logic was found anywhere in `Common.Core`/`Common.DAO.Impl` for the path that actually
authenticates native ClockWork users (`WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUser`).
The one *real* lockout implementation found sits on the ASP.NET Identity path, which the live login flow bypasses
entirely. This deep-dive pass independently confirmed the `userinfo` table itself has no failed-attempt-count or
lockout-until column (see Part 3), meaning even if the code were wired up, there's nowhere to persist the counter
without a schema change — raising the stakes on getting a direct answer before a rebuild decides whether to carry
this gap forward. Found in: `modules/M01-people-accounts-identity.md` § Open questions #2, § Pain points #2
(cross-reference Part 3 new finding on `userinfo`'s columns).

**M01: Where do password-reset / account-created notification emails live, if they exist at all?** Context: no
such email was found triggered from this module. The only confirmed outbound notification in M01 is the
instructor "login problems" feedback email. If UVic expects users to receive a reset link or welcome email on
account creation, it must be implemented elsewhere (M17's mail-merge engine?) or is missing entirely — a rebuild
needs to know which before deciding whether "send a password reset email" is an existing behavior to preserve or
a net-new feature to add. Found in: `modules/M01-people-accounts-identity.md` § Open questions #3, §
Notifications and documents.

**M01: Do the Veteran-group dashboard card types have real content, or are they placeholders?** Context: `eCardType`
values like `VetsApplicationStaffMyApplications`/`...UnassignedApplications`/`ReportsStaff` are declared as
enabled dashboard cards, but only `CardInfo` (base) and `CardInfoVetsApplicationsStudent` were found among the
Cards entity files. If the others have no matching `CardLoader<Type>` implementation, the dashboard either shows
nothing for those cards or errors silently (the same failure mode M09 confirmed for the `Notifications` card).
Matters for scoping how much of the dashboard-card system needs rebuilding vs. is already partially broken.
Found in: `modules/M01-people-accounts-identity.md` § Open questions #4.

**M01: Which SSO mode(s) does UVic actually run today?** Context: nine authentication provider types are
supported (native, LDAP, AD, CAS, Shibboleth, ADFS, PortalGuard, hash-token "Portal", login-via-report), each
with materially different security properties this deep-dive pass examined (see Part 3's LDAP/TLS and hash-key
findings). Live row counts hint at an SSO-dominant deployment (`userinfo` has only 89 rows against 7,058 `People`
rows) but can't prove which provider(s) are actually enabled, nor whether the LDAP connection (if used) is
configured in a mode (STARTTLS) that this pass found has no certificate validation at all (Part 3). Getting a
direct answer determines which of the nine provider implementations actually matters for a rebuild and which
security findings are live risks vs. moot for this institution. Found in:
`modules/M01-people-accounts-identity.md` § Open questions #5.

**M01: Is the WinForms desktop client (and therefore `MembershipManager`/`AuthTicket`/"login as" impersonation)
still installed and used?** Context: `ClockWorkServer_AuthenticationSession` (desktop-client sessions) has 0 live
rows and `UserLogins` has only 71 rows total; neither appears in the last-modified-dates export. This is
consistent with light-to-no current desktop usage but doesn't prove retirement. This directly affects how much
weight a rebuild should put on preserving desktop-only features this pass traced in depth — admin password reset,
"login as another user", and the concurrent-session/CAL licence check (Part 3 found the admin-role check for both
of the first two is cached in-session and never re-validated against a live DB row, so if the client is still
used this is a live privilege-escalation-adjacent concern, not just an architecture note). Found in:
`modules/M01-people-accounts-identity.md` § Open questions #6.

**M01: Are `common`/`perstudentdata` genuinely dead code, a different database, or a renamed pair of tables?**
Context: `StudentCommonInfoManager.LoadStudentCommonInfo`/`.LoadStudentByEmailAddress` query these two table names
directly by inline SQL, but neither exists anywhere in the live schema export under any name or near-variant.
Calling either today would throw "Invalid object name." Confirming which explanation is correct determines
whether "load a student's common info" (counsellor, DOB, gender, email opt-in) and "find a student by email" are
reachable at all in production, or have been broken for as long as this database has existed in its current form.
Found in: `modules/M01-people-accounts-identity.md` § Open questions #7.

**M01: Is the `FK_People_NotetakeeInfo` foreign key (pointing the wrong direction, from `People` to the M13-owned
`NotetakeeInfo`) actually enforced, or a schema artifact from old data?** Context: as exported, every `People`
row would need a matching `NotetakeeInfo` row to satisfy this FK, but `NotetakeeInfo` has 0 rows while `People`
has 7,058 — meaning it's almost certainly unenforced (e.g. added `WITH NOCHECK`), but this wasn't independently
confirmed with a DBA. Matters for whether a rebuild's schema needs to account for this relationship at all.
Found in: `modules/M01-people-accounts-identity.md` § Open questions #8.

### M02 — Permissions and user settings

**M02: Is the WinForms desktop admin tool still used to manage permissions/old-settings, and if not, how are they
actually changed today?** Context: the entire desktop client project and the `Common.UI.Admin.WinForms` assembly
that hosts the per-setting-type editor controls (e.g. `CtrlOldSettingTrueFalse`) are both absent from this
decompile, and no web UI for per-user/group permission or setting management was found either. Without a direct
answer, it's unclear whether a rebuild needs to design a brand-new admin UI for this from scratch (most likely)
or whether some other, undiscovered tool handles it. Found in: `modules/M02-permissions-settings.md` § Open
questions #1, § Actors and roles, § UI entry points.

**M02: Is the overlap between `eSettingCode`'s `System` group and M22's `AppSetting` catalog safe to collapse, or
does it carry intentional per-tenant-vs-global distinctions?** Context: SMTP transport, default DB/department
name, ClockWork server URL, and data-sync toggles are stored as "everyone"-level Old-setting rows even though
they're conceptually identical to what the modern `Setting`/`AppSetting` system is for. The scope split between
M02 and M22 is structurally clean (separate tables/DAOs/managers) but not functionally clean. A rebuild team
needs to know whether any site has ever configured these two mechanisms to hold *different* values for ostensibly
the same concept (which would mean they're not simply duplicative) before merging them. Found in:
`modules/M02-permissions-settings.md` § Open questions #2, § Permissions and settings.

**M02: Was the "next-generation" `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` model
(and the `eOldUserSettingVisibilityLevel` enum) an abandoned in-flight rewrite, or just dead scaffolding?** Context:
this parallel data model has zero DAO, manager, mapper, or WCF wiring anywhere in the codebase — confirmed both
by exhaustive C# search and by the DB-side scan (no matching table/proc/view exists either). If it represents
design intent (e.g. richer per-setting metadata via `SemanticType`) that was abandoned mid-rewrite rather than
simply forgotten, that intent might be worth mining for the rebuild's settings model design. Otherwise it's safe
to ignore entirely. Found in: `modules/M02-permissions-settings.md` § Open questions #3.

**M02: What settings does `ServerExecutingContext` actually read at server bootstrap?** Context: the server
bootstrap resolves `IOldUserSettingManager` at startup, but the exact settings it reads weren't traced line-by-line
in the original pass (likely `SETTING_UseClockWorkServer`/`SETTING_ClockWorkServer_PreferredBindingType` but not
confirmed). This affects what a rebuild's own bootstrap/config-loading sequence needs to replicate. Found in:
`modules/M02-permissions-settings.md` § Open questions #4.

**M02: Is the legacy bitmask `AppPermissionsManager` ("view others' schedule" cache) still meaningfully used
alongside the negative-valued `UserPermissionEnum` schedule permissions, or fully superseded?** Context: this is
a third, independent, in-memory permission mechanism in the legacy WinForms business layer, unrelated to the
primary `UserPermissionEnum` system. If it's genuinely superseded, a rebuild can ignore it; if it's still
consulted anywhere live, it's one more mechanism the permission model needs to account for. Found in:
`modules/M02-permissions-settings.md` § Open questions #5.

**M02: Does `Groups` actually contain a literal `GroupID = -1` row, or is the FK from `PermissionsGroups`/
`SettingsGroups.groupID` to `Groups.GroupID` disabled/untrusted for the "everyone" rows?** Context: both tables'
`groupID` column carries a declared, seemingly-enforced FK to `Groups.GroupID`, but a `-1` ("everyone") row would
need `Groups` to actually contain a row with that id (requiring `IDENTITY INSERT`, since `GroupID` is an identity
column) to satisfy a real FK. Row-level data wasn't exported, so this couldn't be confirmed. A rebuild's schema
needs to know whether "the everyone bucket is a sentinel value with a disabled constraint" or "there's a real
placeholder group row" before deciding how to represent the same concept. Found in:
`modules/M02-permissions-settings.md` § Open questions #7.

### M03 — Intake, cases and student files

**M03: Where does staff actually process the pending-intake queue?** Context: `LoadPendingIntakeEntries`,
`UpdateActiveIntakeStatus(AndNote)`, `CreateRealStudentAccountFromIntakeAndRemoveIntake`, and `RemoveIntake(s)` are
all fully implemented server-side with no caller found in any decompiled web, WinForms-API, or DynamicScreens
project. Two leads narrow this: two Reports-engine (M18) plugin functions (`DataSyncIntakeData`,
`LoadOnlineIntakeData`) exist specifically so a staff-configured custom Report can drive this instead of a
dedicated screen; and `people_intake`'s newest row is dated 2022-07-13 — over four years stale as of this
writing — suggesting the public intake pipeline may have stopped receiving new submissions around then. A direct
answer determines whether "staff review a pending-intake queue" is a screen a rebuild must design, a
report-attached action to replicate, or a dead workflow nobody needs rebuilt at all. Found in:
`modules/M03-intake-cases-files.md` § Open questions #1, § Business rule 15.

**M03: Is staff ever notified that a new intake submission is waiting?** Context: distinct from the question
above (which is about *where* staff would process the queue if they looked) — no email, alert, or any other
notification mechanism was found that tells staff a new `people_intake` row exists at all. If the queue is
processed only by someone manually checking a report or screen on their own initiative, with no push notification,
that's a workflow gap worth surfacing even if the "where's the screen" question above gets answered. Found in:
`modules/M03-intake-cases-files.md` § Notifications and documents.

**M03: Where does staff review the student-files upload queue?** Context: same code-level gap as above for
`IStudentFilesQueue.LoadStudentFilesQueueItems`/`UpdateStudentFilesQueueStudentItem`. The DB export adds that a
fully-formed stored-procedure pair (`sp_studentfiles_getfilesqueue`/`_bystudent`) exists and is **never called by
any decompiled code at all**, and the flag table the whole queue is keyed from (`OtherInfoPsFileUpload`) has
exactly one row in its entire history (last touched 2024-03-25). This, combined with this pass's own finding that
the write path crashes on a null file-item list (Part 3), suggests this feature sees at most minimal real use —
worth confirming directly rather than assuming it needs full-fidelity rebuilding. Found in:
`modules/M03-intake-cases-files.md` § Open questions #2.

**M03: Is the `ICases` WCF stack (`CaseManager`/`CaseDAO`/full client-proxy set) consumed by anything at all?**
Context: the real, live Case UI (`CaseDetail`/`CaseNewClient`/`PMTable`, a WinForms dialog) bypasses this entire
modern stack and writes to `infopc`/`infopcpeople` directly via raw ADO. No caller of `ICases` was found anywhere.
Confirming whether it's genuinely unused (a parallel implementation nobody wired up) or has some consumer outside
this decompile changes whether a rebuild can safely ignore it. Found in: `modules/M03-intake-cases-files.md` §
Open questions #3.

**M03: Is "Action Plan" (to-do/notes on a student file) dead because it was never used, or because historical
data was migrated/purged out before this export?** Context: this is now **confirmed dead in data as well as in
code** — `studentfiletasks_task` and `studentfiletasks_note` both have 0 live rows, on top of the WCF contract
declaring zero operations and the WinForms client-manager throwing `NotImplementedException` on every method.
Still worth a direct answer on *why* there's no historical data, since "never used" vs. "purged" has different
implications for whether any migration work is needed. Found in: `modules/M03-intake-cases-files.md` § Open
questions #4.

**M03: Should the confidentiality-agreement signing gate be module-generic (as the code allows) or is Alternate
Format the only module that should ever require it?** Context: the mechanism (`eClockWorkModules`-scoped
signature tracking) supports per-module signatures, but only Alternate Format's controller actually enforces the
gate, and the *displayed agreement text* is hard-wired to the Alternate Format setting regardless of which module
calls it (a latent bug if ever reused — see Part 2). New data point: `Student_ConfidentialityAgreement` has 0
rows live, meaning no student has ever actually signed one through this mechanism — raising the question of
whether Alternate Format even requires this today in practice. Found in: `modules/M03-intake-cases-files.md` §
Open questions #5.

**M03: What is a "Case" actually used for at UVic, and should the feature be rebuilt at all?** Context: `infopc`
has only 3 rows live and `infopcpeople` has 0 — meaning no person has ever been attached to any of the 3 existing
cases. Combined with the Primary-Client/Client/Respondent model suggesting incident/complaint-style use, this
strongly suggests Cases has never been adopted in production despite being fully built twice over (modern stack
+ real desktop UI). Worth a direct confirmation before deciding whether this is a core workflow or a
droppable/low-priority feature. Found in: `modules/M03-intake-cases-files.md` § Open questions #6.

**M03: How is staff drop-list ("caseload") bulk reassignment actually invoked?** Context: no UI consumer was
found for `IDataMaintenance.ReassignStaffDropList` anywhere in the decompile. The DB export confirms the field
it operates on is shared with the `common` view's `assignedcounsellorpid` and the student-files queue's "assigned
counsellor" column (all the same `maininfops` control, `settingcode=99671`), but because that control's values
live mixed into a 48,863-row shared table, usage can't be isolated by row count alone. This pass additionally
found the reassignment write itself has no validation that the new staff id is valid/active and no audit trail
(see Part 2) — worth knowing whether this blind bulk `UPDATE` is a desktop-only tool, a one-off script, or
genuinely unused before deciding how much hardening a rebuild needs here. Found in:
`modules/M03-intake-cases-files.md` § Open questions #7; **PROGRESS.md Open questions log #6** (same underlying
question, independently logged).

**M03: Is any job expected to purge stale pending-intake rows or old closed student-file items?** Context: no
scheduled/background job specific to intake, cases, or student files was found anywhere. `people_intake` carries
2,657 rows (newest dated 2022-07-13) with no purge mechanism in evidence — if an institution expects these to
eventually clear out, that housekeeping doesn't currently exist in any form this pass could find. Found in:
`modules/M03-intake-cases-files.md` § Integrations and jobs.

**M03: Which Required Session Form rule(s), if any, are configured and enabled at UVic, and is
`DontAllowAppointmentBooking` actually set on any of them?** Context: the rules live entirely in one XML setting
value and completions are recorded generically via M16's `PerDateEntry` mechanism, so this can't be resolved from
row counts in isolation. If `DontAllowAppointmentBooking` is set anywhere, this gate is a real booking blocker,
not just an advisory nudge — materially different stakes for a rebuild. Found in:
`modules/M03-intake-cases-files.md` § Open questions #8.

### M04 — Accommodations and requests

**M04: How do staff actually approve/deny a self-registered accommodation request today?** Context: no UI caller
was found anywhere for `IStudentAccommodationReq.UpdateRequestStatus`/`LoadCourseRegistrationsWithRequestByStatus`
(the staff approve/deny/worklist operations). `StudentCourseAccommodationRequest` has 57,904 live rows — clearly
heavily used, almost certainly mostly through the auto-approval self-reg path (which never calls
`UpdateRequestStatus` at all) — but `WhoApprovedPersonId` and the separate per-value `AccommodationsApproval`
approval-identity columns all have zero code references anywhere, so even whatever fraction of those 57,904
requests *did* go through a manual staff decision, the system never recorded who made it. This pass additionally
found no application-level permission constant gates this operation at all (see Part 2) — if a UI caller exists
outside this decompile, confirming what protects it (and who actually clicks "approve") is important before a
rebuild designs its own approval workflow and audit trail. Found in: `modules/M04-accommodations-requests.md` §
Open questions #1; **PROGRESS.md Open questions log #7** (same underlying question, independently logged).

**M04: Does any retry mechanism exist for requests stuck on a missing instructor email?**
Context: `SelfRegManager.SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests` is fully
implemented (re-attempts the instructor email for every `InstructorInfoMissing` request whose course hasn't
ended, promoting it to `Approved` on success) but has no caller anywhere — not a job, not a WCF operation, not a
web page. If instructor data is fixed after the fact (e.g. a missing email gets added), confirm whether anything
ever revisits those stuck requests, or whether they remain parked indefinitely until a staff member manually edits
them. Found in: `modules/M04-accommodations-requests.md` § Open questions #2, § Pain points.

**M04: What is `Areas/ExternalAccess/ExtAccommodationSingleLetterController` actually for?** Context: this
controller has exactly one `Index()` action and an empty view-model, with no business logic found in the
decompile. Confirm in the running app whether this page is reachable/used and what it's meant to do beyond
rendering an undecompiled view. Found in: `modules/M04-accommodations-requests.md` § Open questions #3.

**M04: Is the combined status value `PendingWaitingForStaff | PendingWaitingForStudent` (3) ever actually written
to the database?** Context: `eStudentCourseAccommodationRequestStatus` is marked `[Flags]`, but the one place
that explicitly branches on this combined value routes it to the same generic "contact us" error bucket as an
invalid value — suggesting the flags design may never be exercised in practice. This wasn't resolvable from row
counts alone since the export didn't collect per-row status values. Found in:
`modules/M04-accommodations-requests.md` § Open questions #4.

**M04: Are the per-value "Approved" flag and the per-request "Status==Approved" flag kept in sync by anything?**
Context: a single accommodation *value* can be marked `Approved` (on `ExtendedAccommodationInfo`) independently
of whether the *request* that produced it is `Approved` — no code path in this module keeps the two in sync
automatically, and self-reg's `CopyAccommodationsToCourse` does not set the per-value flag at all when copying
template values onto a course. Confirm with staff whether this is a known, tolerated gap or should be treated as
a real data-integrity bug to fix in a rebuild. Found in: `modules/M04-accommodations-requests.md` § Open
questions #5.

**M04: Why does `StudentCourseAccommodationModificationRequestItem` have 0 rows despite its parent table having
57,904?** Context: this table should hold the specific per-control "Remove"/"Change" items a student requested
when they picked anything other than "my accommodations are correct as-is." Zero rows means either (a) almost
every one of those 57,904 requests went through the auto-approve "correct as-is" path and modification items
genuinely never fire in practice, (b) the recording code path is broken despite being fully implemented, or (c)
change details are tracked only in free-text `Note1`/`Note2` and bypass this table entirely. Confirm which, since
it changes whether this table needs to exist in a rebuild at all. Found in:
`modules/M04-accommodations-requests.md` § Open questions #7.

**M04: What is the `Flavour` column on the four `*InfoAccommodationPS` tables for?** Context: present on every
row (default -1) but not surfaced by the `accommodationdata` decode view, and no read/write of this specific
column was traced. Confirm whether it's live/meaningful (and if so what it encodes) or safely droppable as
vestigial. Found in: `modules/M04-accommodations-requests.md` § Open questions #8.

**M04: What is the separate `cal_acoms` schema (6 tables: `accommodations`, `advisors`, `course_netlinks`,
`letter_accommodations`, `letters`, `student_advisors`), and does the one-way sync into it that the governing plan
names as a known pain point still run?** Context: this schema exists in the live database with Banner-SIS-shaped
columns (`spriden_id`, `term_code`, etc.) matching the plan's own pre-existing note about "a one-way daily sync
into CAL ACOMS via `PKG_CLOCKWORK_LOAD`" — but all 6 tables have zero rows right now and zero code or live SQL
object anywhere references this schema. This contradicts a "currently running" framing; possible explanations
(decommissioned, now runs through a different destination, or truncated between runs) are all unconfirmed.
Primarily an M19 (data-sync) question, but directly touches M04's own accommodations/letters domain by name —
flagged here too since it was independently found during this module's own pass. Found in:
`modules/M04-accommodations-requests.md` § Business rule 18, § Open questions #9; **PROGRESS.md**'s "Additional
Phase 4 DB-export confirmations" addendum (same `cal_acoms` finding, there attributed primarily to M19).

**M04: Was `AccommodationsRooms` meant to restrict which rooms a "not available in all rooms" accommodation can
be used in?** Context: this is a real, FK-backed table (to `Accommodations`) with a `personID`/`isActive` shape
suggesting room-level exceptions, but it has 0 rows and 0 code references anywhere. Confirm whether room-level
accommodation restrictions were ever configured through some other, now-removed tool, or whether this was
scaffolding for a feature that was never built — determines whether a rebuild needs this concept at all. Found
in: `modules/M04-accommodations-requests.md` § Business rule 17, § Open questions #10.

---

## Part 2 — Bug register baseline (already-documented, VERIFIED)

Pulled from `synthesis/improvement-opportunities.md` §1 (Security), §5 (Correctness), and §6 (per-module), plus
each module file's own "Pain points and improvement ideas" section where it had items not already folded into
the synthesis document. All tagged **VERIFIED** per the task brief (these already have code-level evidence from
earlier phases).

### M01

**M01: Dual "am I logged in" mechanisms on the web tier.** The ASP.NET session key `"identity"` and the ASP.NET
Identity/OWIN cookie both track login state in parallel; `CustomAuthorizeAttribute.AuthorizeCore` checks both and
can observe one authenticated while the other isn't, forcing an explicit `LogoutFromClockWork()` resync call. The
Identity-cookie side (`ClockWorkUserStore`/`ApplicationUserManager`) is mostly `NotImplementedException` stubs
anyway. Evidence: `WebAuthenticationAuthorizationWebClientManager.cs`, `Authentication/CustomAuthorizeAttribute.cs`.

**M01: Native login has no enforced brute-force protection, and password verification fails open.**
`PasswordPolicy.MaxFailedAttempts`/`LockoutDurationMinutes` exist with sensible defaults but no code path counts
failed attempts or locks an account for the native ClockWork credential path; the only real lockout logic sits on
the ASP.NET Identity path the live login flow bypasses. Separately, `UserDAO.ValidateUserPassword`'s hashing
check falls back to a literal plaintext string comparison if the hashing provider throws, rather than failing
closed. Evidence: `Common.Core/UserSettingsPermissions/UserAccountManager.cs → GetDefaultPasswordPolicy`,
`Common.DAO.Impl/Membership/UserDAO.cs → ValidateUserPassword` (also carried under Security findings).

**M01: Two independent, uncoordinated "is this an administrator" concepts.** Hard-coded group id `10`
(`PeopleGroupManager.IsAdmin`) and WinForms `Role.Id==10` (`MembershipManager`) each act as an unconditional
bypass around the general `UserPermissionEnum` permission table, checked independently in different code paths
for the same underlying question. Evidence: `PeopleGroupManager.cs`, `MembershipManager.cs`.

**M01: `IPeople` contract exposes operations that are unimplemented stubs.**
`GetStudentAccommodationExpiryDate`/`IsStudentsAccommodationsExpired` on `IPeopleManager` throw
`NotImplementedException` despite being on the live `IPeople` WCF contract — any caller of that operation today
gets a server exception. Evidence: `PeopleManager.cs`.

**M01: Person/group search loads everything into memory and filters client-side.**
`FindUserGroupObjectBySearchString`/`SearchForPersonObject` call `LoadAllUserObjects(true)` + `LoadGroups()` then
filter with LINQ rather than pushing the predicate into SQL — fine at small scale, a likely bottleneck as the
people table grows. Evidence: `PeopleManager.cs`.

### M02

**M02: Ten (project-wide), at minimum three (within this module alone), independent non-interoperating permission
mechanisms.** `UserPermissionEnum` via `IPermissionManager`, ad hoc `OldUserSetting` boolean reads in
`Common.Web.Security`'s REST authorization handlers, and the legacy in-memory bitmask `AppPermissionsManager`
each answer "can this user do X" with no shared model. Evidence: `PermissionManager.cs`,
`Common.Web.Security/.../InventoryAdminHandler.cs`, `ClockWorkAPI/AppPermissionsManager.cs`.

**M02: A permission code's sign silently sets its default-allow/default-deny polarity.** Negative (deny-style)
codes default to allowed when no row exists at all; positive (grant-style) codes default to denied. This
convention isn't documented anywhere in code — adding a new permission with the "wrong" sign silently flips its
behavior for every user with no explicit grant. Evidence: `PermissionManager.cs → IsUserAllowed`,
`PermissionDAO.cs → GetIsAllowedFromPermission/GetPermissionValueFromIsAllowed`.

**M02: Group-permission updates don't proactively invalidate member caches.** Updating a person's own permissions
clears that person's cache; updating a *group's* permissions does not clear the cached permission sets of that
group's members, who see stale "allowed" results for up to the 10-minute cache TTL. Evidence:
`PermissionManager.cs → UpdateJustUserOrGroupPermissions`.

**M02: Broad, same-key cache invalidation on every group/everyone setting change.** Any group- or everyone-level
`OldUserSetting` change clears 6 related cache keys together (`uAllowedAppointmentTypes`, `uUserSettings`,
`uAllowedResourcePids`, `uAllowedRoomPids`, `uAllowedStaffPids`, `uAllowedStudentPids`) regardless of which
specific setting changed — a sign these lists were historically implemented as settings reads rather than
first-class queries, and unnecessarily broad invalidation blast radius. Evidence:
`OldUserSettingManager.cs → cacheKeys` (not carried into `improvement-opportunities.md`'s condensed list;
module's own Pain points section only).

**M02: ~563 declared setting codes live in one flat, undifferentiated enum.** True per-user preferences,
per-institution feature toggles, UI-control-id wiring, and system-wide infrastructure config (SMTP, DB name,
server URLs) are all mixed into a single `eSettingCode` enum with only a loose `eOldUserSettingGroup` tag bolted
on — a candidate for re-modelling into clearly separated categories in a rebuild. Evidence: `eSettingCode.cs`
(not carried into `improvement-opportunities.md`'s condensed list; module's own Pain points section only).

**M02: A fully-built, entirely-unused parallel settings data model was left in the codebase.**
`UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` has no DAO, manager, mapper, or WCF
wiring anywhere — a maintenance/clarity hazard for anyone reading the code cold. Evidence: absence confirmed by
exhaustive search, both C#-side and DB-side.

### M03

**M03: Two independent, non-interoperating "Case" implementations.** The modern layered `ICases`→`CaseManager`→
`CaseDAO` stack (plus full WCF/REST/WinForms client-manager proxies) has no live caller; the actual production
Case UI (`CaseDetail`/`CaseNewClient`, WinForms) bypasses it entirely and writes to `infopc`/`infopcpeople`
directly via raw ADO/OleDb. Evidence: `DynamicScreens/CustomControls/DynamicControls/CaseDetail.cs` vs.
`Common.Core/Cases/CaseManager.cs`.

**M03: The entire "Action Plan" feature is unreachable dead code.** An empty WCF contract (`ILegacyActionPlan`),
a WinForms client-manager that throws `NotImplementedException` on every method, and an orphaned WinForms data
class not even wired to its own fields correctly — the underlying tables and DAO logic would work if connected to
anything, but nothing connects to them. Evidence: `ILegacyActionPlan.cs`, `LegacyActionPlanClientManager.cs`,
`ClockWorkAPI/ActionPlanItem.cs`.

**M03: Intake-conversion data-sync failures are swallowed as warnings.** If the post-creation legacy/course data
sync throws during `CreateRealStudentAccountFromIntakeAndRemoveIntake`, the exception is logged and ignored — the
new student account is left in place regardless, with no automatic retry or staff notification. Evidence:
`IntakeAccountManager.cs → CreateRealStudentAccountFromIntakeAndRemoveIntake`.

**M03: Student file items are stored as a single packed/delimited string per (student, control) row, not as
individual rows.** Every status/comment update round-trips and rewrites the entire encoded list for that student.
Evidence: `StudentFilesQueueDAO.cs → UpdateStudentFilesQueueStudentItem(Async)` (this deep-dive pass found a
concrete consequence of this design — a lost-update race and a null-reference crash — see Part 3).

**M03: Case "status" is resolved by `LIKE '%status%'` caption matching against dynamic-screen controls.**
Renaming a control's caption, or having more than one control with "status" in its caption on the same screen,
silently changes or breaks which field is treated as the case status. Evidence: `CaseDAO.cs → LoadCaseById`,
`CaseNewClient.cs → LookupCrossRefCases`.

**M03: No secondary indexes exist on any Intake or Case table beyond the clustered PK**, including `people_intake`,
which is repeatedly filtered by its encrypted (and therefore unindexable-by-content) `student_no` column — a
full scan every time. Low risk at the current 2,657-row scale, worth flagging for a rebuild's schema design.
Evidence: `03-indexes.csv`.

**M03: Student-file "categories" are entirely configuration-driven and never validated against the dynamic
screens they reference.** A typo'd or stale `ControlId` in the `STUDENTFILES_FilesToShow` XML setting silently
produces an empty category rather than an error. Evidence: `StudentFilesCategoryManager.cs → GetStudentFileCategories`
(module's own Pain points section only).

**M03: The confidentiality-agreement text is hard-wired to an Alternate-Format-named setting even though the
signing mechanism itself is module-generic.** Any future caller passing a different `eClockWorkModules` value
would still see the Alternate Format wording — a latent bug if this gate is ever reused for another module.
Evidence: `StudentConfidentialityAgreementManager.cs → GetStudentConfidentialityAgreementText` (module's own Pain
points section only).

**M03: Staff drop-list reassignment has no validation or audit trail.** It's a single `UPDATE ... WHERE
controlvalue=@old` with no check that the new staff id is a valid/active staff person and no record kept of who
ran the reassignment or which students were moved, beyond whatever the caller separately loaded beforehand.
Evidence: `DataMaintenanceDAO.cs → ReassignStaffDropList` (module's own Pain points section only).

**M03: Two parallel, independently-maintained SQL read-paths exist for the same Intake dynamic-form data.**
`IntakeAccountDAO`'s inline SQL reads view `perintakedata2` (includes special handling for a `controlcode=100`
staff-lookup control); the Reports-engine plugin path (`LoadOnlineIntakeData` → stored proc `LoadIntakeData`)
reads a different, near-duplicate view, `intakedata2`, that's missing that same staff-lookup handling. A future
fix to one decode bug would very likely miss the other. Evidence: direct comparison of both view definitions
(module's own Pain points section only).

**M03: Several FK-shaped or FK-named columns are not actually declared foreign keys.**
`OtherInfoPsFileUpload.FK_PersonId` is named like a foreign key but has no FK constraint; `OtherInfoPS.PersonID`
has no declared FK to `People` even though its sibling `MainInfoPS.PersonID` does; `ImageInfoPC.personid` has no
declared FK to `InfoPC` even though its three sibling tables do. None of this breaks anything today (the
application never relies on cascade/referential-integrity behavior here), but it's a real data-integrity gap a
rebuild should decide whether to close. Evidence: `02-foreign-keys.csv` (module's own Pain points section only).

**M03: `people_intake.IntakeUniqueId` is a schema column with zero code consumers.** A `uniqueidentifier`
defaulting to `newid()` on every intake row, never referenced anywhere in the decompiled C# — possibly a removed
or never-finished feature (e.g. a non-guessable confirmation-email link). Evidence: repository-wide search
(module's own Pain points section only).

### M04

**M04: Two independent "approved" concepts with no confirmed reconciliation.** A per-*value* `Approved` flag
(`ExtendedAccommodationInfo.Approved`) is tracked independently of the per-*request* `Status==Approved`, and
self-reg's `CopyAccommodationsToCourse` never sets the per-value flag when copying template values onto a course.
Evidence: `AccommodationData.cs`, `SelfRegDAO.cs → CopyAccommodationsToCourse`.

**M04: A fully-implemented missing-instructor-email retry path has no caller anywhere.**
`SendLetterAndMarkRequestApprovedForPreviouslyMissingInstructorRequests` would re-attempt and promote
`InstructorInfoMissing` requests to `Approved`, but nothing calls it — students whose instructor was initially
missing an email can be stuck indefinitely. Evidence: `SelfRegManager.cs`.

**M04: Every accommodation-request audit-log write is a detached, unawaited `Task.Run`.** Writes to the separate
`ClockWorkTracking` database for request history are fire-and-forget; failures are only logged, never surfaced,
so the main operation succeeds even if the audit trail silently fails to record it. Evidence:
`StudentAccommodationRequestManager.cs → AddArchiveEntryFor*Async`.

**M04: Self-registration destructively overwrites manually-entered per-course accommodation overrides.**
`CopyAccommodationsToCourse` always deletes then re-copies from the student's template on every self-reg
completion for that course — any staff edit made directly to a student's per-course accommodations outside the
self-reg flow is wiped out the next time the student self-registers for that same course. Evidence:
`SelfRegDAO.cs → CopyAccommodationsToCourse`.

**M04: Three independent, slightly different SQL implementations of "resolve template-vs-per-course
accommodations" exist live**, with only one (`dbo.AccommodationsCourseOrTemplate`, screen-4-scoped) having a
confirmed caller; the other two (views `accommodationtemplateorcourse` and `studentcourseaccommodations`) have
no confirmed caller and compute approximately — not exactly — the same thing. A maintainer fixing a scoping bug in
one has no reason to know the other two exist. Evidence: direct comparison of all three definitions.

**M04: Nobody has ever recorded *who* approved an accommodation request, despite 57,904 live requests.**
`StudentCourseAccommodationRequest.WhoApprovedPersonId` and `AccommodationsApproval.approvedby`/`.approvedstatus`/
`.approveddate` all have zero C# references anywhere in the decompile. Evidence: repository-wide search.

**M04: `caching_AccommodationsModified` has a copy-paste bug.** Its definition unions `archive_MainInfoAccommodationPS`
three times and never references `archive_OtherInfoAccommodationPS`/`archive_DateTimeInfoAccommodationPS` at all
(both real, populated tables — 6,850 and 30,451 rows respectively), so this cache-invalidation signal silently
misses "last modified" information for Other- and DateTime-typed accommodation edits; it also still unions in the
0-row `_deprecated` table by name. Evidence: direct comparison of the view definition against the live table list
(also listed in `improvement-opportunities.md` §5 item 3 — same bug, two citations).

**M04: `eStudentCourseAccommodationRequestStatus` is marked `[Flags]` with no real multi-value usage.** The one
place that explicitly branches on a combined value collapses it to the same generic "contact us" error bucket as
an invalid value, suggesting the flags design was never actually exercised. Evidence:
`CourseWithStudentAccommodationRequestView.Status` usage (module's own Pain points section only).

**M04: No application-level permission gate was found anywhere for the request approve/deny operation.**
If a UI caller for `UpdateRequestStatus` is ever located outside this decompile, its absence from the traced code
is itself worth flagging — a rebuild's permission model needs to decide deliberately what protects this action
rather than inheriting an apparent gap. Evidence: absence confirmed across `StudentAccommodationRequestManager.cs`
and the WCF service layer (module's own Pain points section only).

**M04: `AccommodationsRooms` is a fully-formed, FK-backed, zero-usage table.** Built with an `isActive` flag and a
real FK to `Accommodations`, but never wired to any code path and empty in production — a candidate for dropping
in a rebuild unless staff recall a room-restriction feature that used it via a path outside this decompile.
Evidence: schema + repository-wide search (module's own Pain points section only).

---

## Part 3 — New findings (interface/implementation tracing)

Methodology: triaged class/method names across the mapped folders, then deep-read the highest-risk subset —
writes, identity/security logic, and the pain points the module docs had already flagged as worth deepening.
Every finding below is new relative to Parts 1-2 (not a restatement of the baseline).

### M01 — People, accounts and identity

**M01: A hardcoded cryptographic shared secret, baked into the shipped `Common.Core.dll`, authorizes a live
desktop-login path and a REST authorization handler.** `MembershipManager.ValidateClockWorkHashingAuthentication`
constructs a `HashingOperationContext` with a literal, hardcoded `HashingKey` string
(`"$Ys5+TBS!)yV~XW|B%>+\S2zBY'^sKx,j~7zJj95#<G%l4)A'wnV^6d/=M=;UK#%x+%$SQ#F';v|3Ty_~?/|kY!.NK|eyXT6I}.L~|0_FgfK]\!6o/9,/HpE~De93}uB"`)
and calls `HashingAuthenticationManager.ValidateClockWorkHash`, which HMACs
`username + timestamp + seed + HashingKey` and compares it to the caller-supplied hash. This exact method is
called from two live places: `MembershipManager.TryLogon(ClockWorkHashAuthentication, ...)` (the WinForms desktop
client's hash-based login, CW-M01-018) and `Common.Web.Security/Authorization/Requirement/HashMessageHandler.cs`
(an ASP.NET Core `AuthorizationHandler<HashMessageRequirement, ClockWorkHashAuthentication>`). Neither reads the
key from a setting or any other per-institution source — contrast with the web "Portal" SSO hash-login path
(`ClockWorkAuthenticationManager.TryToAuthenticationPortalHashing`, CW-M01-007), which correctly builds its
`HashingOperationContext` with `HashingKey = settingValue` (an admin-configured secret) and calls the sibling
method `ValidateHash`, not `ValidateClockWorkHash`. Concrete scenario: anyone who has the decompiled/
disassembled `Common.Core.dll` (as this very project demonstrates is trivial) can compute a valid HMAC for any
known username using this literal key, with no per-institution secret to guess — sufficient to authenticate via
the desktop hash-login path, and to pass `HashMessageHandler`'s authorization check if that policy is registered
on any live endpoint. Evidence: `Common.Core/TechnoPro/Common/Core/Membership/MembershipManager.cs →
ValidateClockWorkHashingAuthentication` (the literal), `Common.Core/TechnoPro/Common/Core/Authentication/
HashingAuthenticationManager.cs → ValidateClockWorkHash`, `Common.Web.Security/Authorization/Requirement/
HashMessageHandler.cs`. **VERIFIED** for the hardcoded-secret fact and the desktop-login call path (both read
directly); **UNVERIFIED** whether `HashMessageHandler`'s authorization policy is actually registered on any live
REST endpoint (no registration site was found in this pass, so that specific exposure is unconfirmed).

**M01: `MembershipManager.TryLogon`'s "login as another user" overload can return `true` with a null session, or
crash, when the caller's own password check fails.**
`TryLogon(string username, string password, string logonAsUsername, ClientParameters clientParameters, out
AuthenticationSession ticket)` computes `bool flag = this._TryLogon(username, password, clientParameters, out
ticket)` (the caller's own credential check) and `bool flag2 = flag && !string.IsNullOrEmpty(logonAsUsername)`.
The impersonation branch (role-10 check, resolve target user, issue their ticket) only runs `if (flag2)`. If
`flag` is `false` — the caller's own password was wrong — `flag2` is also `false` regardless of whether
`logonAsUsername` was supplied, so the impersonation block is skipped entirely and execution falls through to an
unconditional tail: it fires the `OnUserLogon` event with `ticket.User.UserId` (where `ticket` is still `null`,
since `_TryLogon` only ever reassigns it on success) and then unconditionally `return true`. If `OnUserLogon` has
no subscriber, the method returns `true` with `out ticket = null` — a caller that trusts the boolean return value
without also null-checking `ticket` would misread a failed login as successful. If `OnUserLogon` *does* have a
subscriber, the line constructing `new OnLogonEventArgs(username, ticket.User.UserId, ...)` throws a
`NullReferenceException` before the method can return anything. This is not a hypothetical: `ClockWorkServer.Core.Impl/
ServerExecutingContext.cs` subscribes to `membershipManager.OnUserLogon` unconditionally during server startup
(`membershipManager.OnUserLogon += this.membershipManager_OnUserLogon;`), so in a running server process every
failed-password call to this specific overload throws rather than cleanly reporting "wrong password." Concrete
trigger: an admin using "log in as another user" who mistypes their *own* password (not the target's) gets a
server-side exception instead of a normal authentication failure. Evidence:
`Common.Core/TechnoPro/Common/Core/Membership/MembershipManager.cs → TryLogon(string, string, string,
ClientParameters, out AuthenticationSession)` (lines ~85-128), cross-referenced against
`ClockWorkServer.Core.Impl/ServerExecutingContext.cs` (`OnUserLogon` subscription). **VERIFIED** — both the logic
defect and the live event subscription were read directly.

**M01: An admin's "login as" and admin-password-reset privilege survives in an already-issued desktop session for
up to its full 2-day lifetime, even after their admin group membership (group 10) is revoked.** `User.Roles` is
populated once, at login time, by `UserDAO.GetRoles` (a query against `PeopleGroups`/`Groups` at that instant) and
stored on the in-memory `User`/`AuthenticationSession` object. `MembershipManager.Authenticate(Guid ticket)` (the
per-request session-validity check) and `GetAuthTicket`'s refresh path both call `Refresh(session)`, which only
updates `LastCheckedTime` — neither re-queries `PeopleGroups` or reloads `Roles`. Both of the role-10 gated
operations this pass traced (`TryLogon(..., logonAsUsername, ...)`'s admin check, and
`ChangeUserPasswordByAdmin`'s admin check) read `authTicket.User.Roles` from this same cached, never-refreshed
object. Concrete scenario: an admin is removed from group 10 while they still hold a live desktop session (idle
timeout 8h, absolute cap 2 days per `TokenMaxIdleTimeInterval`/`TokenMaxLifeTimeInterval`); for the remainder of
that session's lifetime they can still impersonate other users and reset other users' passwords, because the
authorization check never consults the database again. Evidence: `Common.Core/TechnoPro/Common/Core/Membership/
MembershipManager.cs → Authenticate, Refresh, GetAuthTicket, TryLogon(..., logonAsUsername, ...),
ChangeUserPasswordByAdmin`; `Common.DAO.Impl/Common/DAO/Impl/Membership/UserDAO.cs → GetRoles`. **VERIFIED** — the
full call chain from login through to both gated operations was read directly with no role-reload found anywhere
in it.

**M01: Exact citation for the existing "fails open to plaintext" claim.**
`Common.DAO.Impl/Common/DAO/Impl/Membership/UserDAO.cs → ValidateUserPassword` (public bool method, ~lines
152-182): when the loaded `UserInfoPassword.IsEncrypted` is `true`, the method does a direct string-equality
comparison (`userInfoPassword.Password == password`) by design (the stored value is a decrypted plaintext,
compared to the submitted plaintext — not itself a bug). When `IsEncrypted` is `false` (the normal hashed-password
case), it calls `PasswordHashFactory.GetHashingProvider(eHashingType.ClockWorkDefault).ValidatePassword(password,
userInfoPassword.Password, null)` inside a bare `try`; the `catch` block (no exception filter, no logging)
falls back to the *exact same* literal string-equality comparison used for the "already decrypted" branch —
comparing the submitted plaintext password against whatever string is stored in the `pass` column, which under
normal write paths (`UserAccountDAO.CreatePassword/UpdatePassword/UpdatePassword2`, all of which hash via
`CreateHash` before storing) is a hash string, not plaintext. **VERIFIED** — read directly, confirms the module
doc's existing claim precisely. Practical severity note (new nuance, not in the original claim): since the
fallback compares against a *hash* string in the normal case, it does not by itself grant access unless the
submitted password literally equals that hash text — the real risk is for any account whose `pass` column was
ever populated with a literal plaintext value under `isencrypted=0` through some path other than the three normal
write methods (e.g. a direct DB edit, or a future bug in another write path), for which this fallback would then
silently accept it.

**M01: The `userinfo` table itself has no column to support brute-force lockout, even if the application code
were wired up to try.** `UserAccountDAO`'s full projection of the table (`LoadPassword`'s `SELECT username,pass,
personid,requirepasswordchange,lastpasswordchangedate,passwordexpirydate,isencrypted FROM userinfo`) and its
`GetUserInfoPasswordFromRecord` mapper read exactly those seven columns — no failed-attempt counter and no
lockout-until timestamp exist anywhere in the schema this DAO touches. This strengthens the existing "no
brute-force lockout enforcement" finding from "the code doesn't do it" to "the code couldn't persist a counter
for this without a schema change even if someone wired it up." Evidence: `Common.DAO.Impl/Common/DAO/Impl/
UserAccount/UserAccountDAO.cs → LoadPassword, GetUserInfoPasswordFromRecord`. **VERIFIED**.

**M01: An admin-configured raw-SQL setting is concatenated directly into a live, frequently-cached query with no
parameterization.** `Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs → LoadAllowedStudentPids(string
studentSpecificSql, List<int> gids, bool useRestrictive)` builds `"SELECT DISTINCT p.personid FROM people p LEFT
JOIN peoplegroups pg ON pg.personid=p.personid WHERE p.isactive=1 AND " + studentSpecificSql` and executes it via
`ExecuteQueryReader(text)` with **no parameters at all**. The caller,
`Common.Core/TechnoPro/Common/Core/People/PeopleManager.cs → LoadAllowedStudentPids()`, sources
`studentSpecificSql` from `eSettingCode.SETTING_GroupWithStudentForDropList_SQL` (an Old-setting string value) and
does only a literal-token substitution (`text.Replace("@whoamiid", whoAmI.ToString())`, where `whoAmI` is the
caller's own int person id — not attacker-influenceable) before handing it straight to the DAO. Whoever can edit
this one setting value controls arbitrary SQL spliced into this query verbatim; the setting's own name signals
this is intentional ("_SQL" raw-fragment design), not an accidental user-input vector, but it is still a
textbook injection-shaped construction with zero defense in depth. There is also no `try`/`catch` anywhere in
`LoadAllowedStudentPids` (DAO or Manager), so a syntactically broken fragment in this one setting throws an
unhandled SQL exception on **every** call to resolve "which students can I see" system-wide (this call is the
primary "visible students" scoping function per CW-M01-040, cached per session but recomputed on every cache
miss) — a single mistyped admin setting can break student visibility for every caller until fixed. Evidence:
`Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs → LoadAllowedStudentPids`, `Common.Core/TechnoPro/Common/
Core/People/PeopleManager.cs → LoadAllowedStudentPids`. **VERIFIED** for the construction and absence of error
handling; severity is scoped by the fact that only an already-privileged settings-admin can supply the value.

**M01: `MergeDuplicateStudentManager.MergeDuplicateStudents` performs 9-10 sequential cross-subsystem writes with
zero transaction wrapping anywhere in the call chain.** The method calls, in order: (conditionally)
`peopleManager.UpdateUser` (correct student number), `dynamicDataManager.SaveData` (per-field merge-pick values),
`dynamicDataManager.MergeAllData`, `courseRegistrationManager.MergeCourseRegistrations`,
`appointmentManager.MergeAllAppointments`, `serviceRequestManager.MergeDuplicateRequestsForTwoStudents`,
`caseManager.MergeCasesForTwoStudents`, `peopleManager.AddUserToGroups`, `studentActivationManager.MergeActivations`,
and finally `peopleManager.DeleteUser(student2.PersonId, true)` — each a separate call into a different
manager/DAO, with no `try`/`catch`, no `TransactionScope`, and no DB-level transaction spanning any of it. This is
not a one-off oversight: a repository-wide search confirms `System.Transactions.TransactionScope` is used
**nowhere** in any first-party Clockwork assembly (every hit is in a third-party/BCL assembly); the codebase has
no ambient-transaction mechanism anywhere that could be silently protecting this call. The DAO layer elsewhere in
this same codebase demonstrably knows how to do this correctly —
`Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/PermissionDAO.cs → UpdateJustUserOrGroupPermissions`
wraps its delete-then-reinsert sequence in an explicit `BeginDbTransaction`/`Commit`/`Rollback` with logging — but
that pattern was not applied to the much higher-risk, much longer multi-subsystem merge operation. Concrete
failure scenario: if any one of the later calls throws (e.g. `MergeAllAppointments` hits a lock timeout, or
`MergeCasesForTwoStudents` fails on a constraint), every earlier call has already committed — dynamic data,
course registrations, and/or appointments may already be re-pointed to the surviving student while cases/groups/
activation history are not, and the losing student record is never deactivated (since `DeleteUser` is the very
last call) — producing a half-merged pair of people records with no automatic way to detect or finish the merge.
This directly contradicts the M01 module file's own Workflow-section sequence diagram, which describes the final
step as `DeleteUser(loserPersonId, JustDeactivate=false... -> hard path via StudentActivationManager.
MergeActivations)` — the actual code passes `JustDeactivate=true` (confirmed below), so even a *successful* merge
never hard-deletes the loser; the existing diagram's "hard path" framing doesn't match the code. Evidence:
`Common.Core/TechnoPro/Common/Core/MergeDuplicates/MergeDuplicateStudentManager.cs → MergeDuplicateStudents`
(lines ~166-246); absence of `TransactionScope` confirmed project-wide; contrast confirmed in
`Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/PermissionDAO.cs → UpdateJustUserOrGroupPermissions`.
**VERIFIED** — the method body, the project-wide absence of any transaction mechanism, and the contradiction with
the existing workflow diagram were all read/confirmed directly.

**M01: `MergeDuplicateStudentDAO.MergeDuplicateStudents` is a dead, empty no-op method.** Its entire body is `{ }`
— it does nothing. A repository-wide search confirms the Manager's own `MergeDuplicateStudents` method (which
holds a `dao` field of this exact type, constructed in its constructor) never calls `this.dao.MergeDuplicateStudents(...)`
at all — the real merge work happens entirely through other managers, as described above, leaving this DAO method
permanently unreachable. Harmless in isolation (nothing calls it), but a maintenance trap for anyone who assumes
the DAO layer does the actual merging. Evidence: `Common.DAO.Impl/Common/DAO/Impl/MergeDuplicates/
MergeDuplicateStudentDAO.cs → MergeDuplicateStudents`. **VERIFIED**.

**M01: `PeopleDAO.DeleteUser`'s hard-delete branch always throws, and has zero live callers anywhere in the
decompile.** `public bool DeleteUser(int PersonId, bool JustDeactivate)`: when `JustDeactivate` is `true`, it sets
`people.isactive=0`; when `false`, it unconditionally `throw new AbortedDueToSafetyCheck("Full delete of users is
currently not implemented.")`. A repository-wide search for a literal `false` argument to any `DeleteUser(...,
...)` call found none — every caller, including the duplicate-student merge, always passes `true`. This means the
"hard delete" half of the documented CW-M01-035 feature is not merely rare, it is **completely unreachable** by
any traced code path; the only way to exercise it is to call it with `false` directly, which will always fail.
Evidence: `Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs → DeleteUser`; `Common.Core/TechnoPro/Common/Core/
People/PeopleManager.cs → DeleteUser` (thin forward, no extra logic); repository-wide grep for `DeleteUser(...,
false)` / `JustDeactivate: false`. **VERIFIED**.

**M01: `PeopleDAO.CreateUser` performs three sequential, untransacted writes.** Insert into `people` (retrieving
the new id via `SCOPE_IDENTITY()` — correctly, unlike the M03 finding below), then a separate `INSERT INTO
peopledatesadded`, then a separate `INSERT INTO peoplegroups` — three distinct round trips, no transaction. If the
second or third insert fails (e.g. a malformed group-id list), the new `people` row is already committed,
producing a person record with no `peopledatesadded` audit row and/or no group memberships at all. Lower blast
radius than the merge-duplicate-students finding, but the same underlying systemic gap. Evidence:
`Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs → CreateUser`. **VERIFIED**.

**M01: LDAP/AD login over STARTTLS unconditionally disables server-certificate validation, with no configuration
option to turn validation back on.** `Common.Core.Ldap/LDAP.cs → BindTLS(string uPassword, out Exception ex)` sets
`this.connection.SessionOptions.VerifyServerCertificate = (LdapConnection conn, X509Certificate cert) => true;`
unconditionally — i.e. for every call, regardless of any setting — immediately before
`StartTransportLayerSecurity(null)` and `Bind()`. This is called live via `LDAP.IsAuthenticatedWithTLS_V3`, which
`MembershipManager._TryLogon`'s Active-Directory path and the general LDAP login path can reach. This is distinct
from (and less defensible than) the certificate bypass in the sibling class `Common.Core.Ldap/LdapManager.cs`
(lines ~103/197), which is correctly gated behind an explicit admin opt-out flag
(`this.LdapConnection.DontVerifyServerCertificate`) — `LDAP.cs`'s `BindTLS` has no equivalent gate at all: any
institution whose LDAP/AD connection is configured to use STARTTLS (as opposed to LDAPS-over-SSL or a plain bind)
gets no certificate validation, period, with no way to opt back in short of a code change. The identical defect
is duplicated verbatim across three separate assemblies (`Common.Core.Ldap/LDAP.cs`, `ClockWorkAPI/LDAP.cs`,
`ClockWorkWebAPI/LDAP.cs`), each with its own `BindTLS` method doing the same unconditional bypass. This is the
same class of defect already documented for M10's Exchange calendar sync (TLS cert validation unconditionally
disabled) — confirming the pattern recurs independently in a second, unrelated subsystem. Evidence:
`Common.Core.Ldap/LDAP.cs → BindTLS, IsAuthenticatedWithTLS_V3` (and the duplicate copies in `ClockWorkAPI/LDAP.cs`,
`ClockWorkWebAPI/LDAP.cs`); contrast confirmed in `Common.Core.Ldap/LdapManager.cs`. **VERIFIED** for the code
defect and its live call path; **UNVERIFIED** whether any given live institution's LDAP connection is actually
configured in STARTTLS mode (vs. LDAPS or a plain bind) rather than one of the other modes this specific defect
doesn't touch — see also Part 1's open question on which SSO mode UVic runs.

### M02 — Permissions and user settings

**M02: A legacy query-builder concatenates a caller-supplied int directly into SQL text instead of
parameterizing it.** `Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/PermissionDAO.cs →
LegacyLoadUserAndGroupPermissionTables(int pid, ...)` builds `"... WHERE NOT p.permissiongroupid IS NULL AND
pg.personid=" + pid.ToString()` (and a second concatenation for the `UNION`'s `ordernum` sentinel). Not
exploitable today since `pid` is a strongly-typed `int` parameter with no way to smuggle SQL metacharacters
through it, but it is a textbook injection-shaped anti-pattern sitting in the same class as `LoadUserPermissions`
and `LoadJustUserPermissions`, which both correctly parameterize the identical kind of query a few lines away —
any future refactor that relaxes the parameter's type would turn this into a real injection point with no other
code change needed. Evidence: `PermissionDAO.cs → LegacyLoadUserAndGroupPermissionTables`. **VERIFIED** for the
construction; **UNVERIFIED**/low-severity as a live exploit given the strongly-typed int parameter.

**M02: Old-setting value saves race under concurrency, and the backing tables have no unique-constraint backstop
to prevent duplicate rows.** `Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/OldSettingDAO.cs →
CreateOrUpdatePersonSettingValue`, `CreateOrUpdateGroupSettingValue`, and `SetUserPersonalSettingValue` (the method
backing CW-M02-010's "writing an empty value deletes, otherwise upserts" behavior) all use an `IF EXISTS(...)
UPDATE ... ELSE INSERT ...` pattern with no transaction, no locking hint, and no atomic `MERGE`. The live schema
export confirms `Settings` has only a clustered primary key on `SettingID` (the identity column) and `SettingsGroups`
only on `SettingGroupID` — **no unique index exists on `(personid, settingcode)` or `(groupid, settingcode)`**.
Concrete scenario: two near-simultaneous saves of the same person+setting-code (e.g. a double-submitted form, two
browser tabs, or a retried WCF call) can both evaluate the `IF EXISTS` check as false before either commits its
`INSERT`, producing two rows for the same logical setting. Every read path (`LoadPersonSettings`,
`LoadAllUserSettings`, `GetUserPersonalSettingValue`) has no de-duplication logic, so once duplicate rows exist,
which one "wins" when the setting is resolved becomes arbitrary row-order luck rather than defined behavior — a
real, silent data-integrity bug, not just a theoretical race. The equivalent check-then-act pattern in
`Common.DAO.Impl/Common/DAO/Impl/UserAccount/UserAccountDAO.cs`/`UserDAO.cs`'s password-table writes is safer by
comparison because `userinfo`'s real key (`username`) is backed by a genuine unique index per the module's own ER
notes, so an equivalent race there would surface as a key-violation error rather than silently creating an
ambiguous duplicate. Evidence: `OldSettingDAO.cs → CreateOrUpdatePersonSettingValue, CreateOrUpdateGroupSettingValue,
SetUserPersonalSettingValue`; `FeatureMap/data-model/db-export/03-indexes.csv` (confirms `PK_Settings`/
`PK_SettingsGroups` are the only indexes on either table). **VERIFIED** — both the code pattern and the schema gap
backing it were confirmed directly.

**M02: The same check-then-act pattern exists on the `misc` table, with lower severity since it is PK-backed.**
`Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/MiscCodeDAO.cs → SaveMiscCodeValue`/
`SaveMiscCodeValueAsync` use an identical `IF EXISTS(...) UPDATE ELSE INSERT` with no transaction, but `misc.misccode`
*is* the table's declared primary key (confirmed per the module's own ER notes) — so a genuine race here would
surface as a duplicate-key exception on the losing `INSERT` rather than silently creating an ambiguous row. Lower
practical risk than the `Settings`/`SettingsGroups` case above since `eMiscCode` values are mostly one-time
migration flags unlikely to be written concurrently, but it is the same anti-pattern recurring a third time in
this module. Evidence: `MiscCodeDAO.cs → SaveMiscCodeValue`. **VERIFIED**.

### M03 — Intake, cases and student files

**M03: `IntakeAccountDAO.CreateNewIntakeAccount` retrieves the newly-inserted `people_intake` row's id via
`@@identity`, not `SCOPE_IDENTITY()`.** The SQL is `INSERT INTO people_intake (...) VALUES (...)\r\nSET
@pid=(SELECT TOP 1 CAST(@@identity AS int) AS pid FROM people_intake)`. `@@identity` returns the last identity
value inserted in the current *session*, across *any* table — not scoped to this statement or this table. If any
trigger on `people_intake` (or a stored procedure it calls) ever inserts into a different identity-column table as
a side effect, this call would silently return the wrong person id for the just-created pending intake row, which
then gets used as the key for every subsequent dynamic-screen-answer save and the confirmation email. This is the
same unsafe pattern already flagged centrally for `UnivDataAccessDAO.FillReturnIdentity` — confirmed here
independently in a completely different file or module, i.e., it is not a one-off, isolated instance project-wide.
Evidence: `Common.DAO.Impl/Common/DAO/Impl/Intake/IntakeAccountDAO.cs → CreateNewIntakeAccount`. **VERIFIED** for
the code pattern; **UNVERIFIED** whether any trigger actually exists on `people_intake` today that would make this
bite in practice (no trigger definition for this specific table was found in the DB export's object list, but
triggers aren't always captured the same way as procedures/views in that export).

**M03: Converting an intake entry for a student number that already exists (multi-department intake) silently
overwrites that existing student's name fields with whatever the new, possibly-unauthenticated public submission
contained.** `IntakeAccountManager.CreateRealStudentAccountFromIntakeAndRemoveIntake` builds a fresh `PersonBase`
with `FirstName`/`MiddleName`/`LastName` taken from the just-submitted `IntakePerson` (the public intake form's
own data), and — in the branch where the student number already matches a real, active person
(`num2 > 0`) and multi-department intake is enabled — sets `personBase.PersonId = num3` (the *existing* person's
id) and calls `peopleManager.UpdateUser(personBase, true)`. `PeopleManager.UpdateUser` calls
`this.dao.UpdateUser(User)` **unconditionally** regardless of the group-reconciliation flag, and
`PeopleDAO.UpdateUser` always runs `UPDATE people SET firstname=@fne,middlename=@mne,lastname=@lne [,student_no=@sne]
WHERE personid=@pid` — i.e. it always overwrites the name columns, with no comparison to the existing values and
no opt-out. Concrete scenario: a student number that already belongs to an active ClockWork account is submitted
again through the public, unauthenticated intake form (`INTAKE_RequireStudentsToLoginFirst` off) with a different
name typed in; converting that second submission (which multi-department intake is specifically designed to allow,
per CW-M03-005/008) silently overwrites the real student's stored first/middle/last name with whatever was typed
on the public form, with no staff review step and no diff/confirmation. Evidence: `Common.Core/TechnoPro/Common/
Core/Intake/IntakeAccountManager.cs → CreateRealStudentAccountFromIntakeAndRemoveIntake` (the "already exists"
branch); `Common.Core/TechnoPro/Common/Core/People/PeopleManager.cs → UpdateUser(PersonBase, bool)`;
`Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs → UpdateUser`. **VERIFIED** — the full call chain was read
directly; severity depends on the (unconfirmed, see Part 1) `INTAKE_RequireStudentsToLoginFirst` setting and
whether multi-department intake is actually enabled at a given institution.

**M03: `StudentFilesQueueDAO.UpdateStudentFilesQueueStudentItem`/`...Async` throw a `NullReferenceException` when
called with a `null` file-items list — exactly the input the method's own subsequent logic is written to handle
as a valid "delete the row" case.** Both the sync and async versions compute `string val = text;` (where `text`
is `null` whenever the `allUpdatedFileItemsForStudent` parameter is `null`) and immediately call
`val.Replace('\0'.ToString(), " | ")` to build an unused debug-only string — this throws before the method ever
reaches its own `if (string.IsNullOrWhiteSpace(val))` branch, which deletes the `otherinfops` row and is clearly
the method's intended handling for "this student now has zero remaining file items." The caller,
`StudentFilesQueueManager.UpdateStudentFilesQueueStudentItem(Async)`, forwards whatever
`allUpdatedFileItemsForStudent` it's given straight to the DAO with no null-check of its own. Evidence:
`Common.DAO.Impl/Common/DAO/Impl/StudentFiles/StudentFilesQueueDAO.cs → UpdateStudentFilesQueueStudentItem,
UpdateStudentFilesQueueStudentItemAsync`; `Common.Core/TechnoPro/Common/Core/StudentFiles/
StudentFilesQueueManager.cs → UpdateStudentFilesQueueStudentItem(Async)` (no null-guard). **VERIFIED** for the
crash path itself (read directly); **UNVERIFIED** whether any real caller (the WCF operation has no confirmed UI
consumer per the module's own Open questions) ever actually passes `null` rather than an empty list in practice.

**M03: The same packed-string update is a classic lost-update race with no optimistic-concurrency guard.**
Beyond the already-documented "every update rewrites the whole encoded list" pain point, this deep-dive pass
confirmed the exact mechanism is a read-the-current-blob, recompute-the-whole-blob, then
`IF NOT EXISTS(...) INSERT ELSE UPDATE` write — on `otherinfops`, a table the module's own ER notes already flag
as having no declared FK to `People` (unlike its sibling `MainInfoPS`) and, per the live schema export, no unique
constraint on `(personid, controlid)` either. Concrete scenario: two staff members concurrently update different
file items for the *same* student (one edits file A's status, another edits file B's comment); both read the
current packed list, both independently recompute a new full list from their own view of it, and whichever write
lands last silently overwrites the other's change with no error, no conflict detection, and no merge — the
earlier edit simply vanishes. Evidence: `Common.DAO.Impl/Common/DAO/Impl/StudentFiles/StudentFilesQueueDAO.cs →
UpdateStudentFilesQueueStudentItem, UpdateStudentFilesQueueStudentItemAsync`. **VERIFIED**.

### M04 — Accommodations and requests

**M04: `AddRequest`'s single-batch check-then-insert has no database-level backstop, so concurrent double-submission
can create two active rows for the same (student, course) — violating the module's own documented "at most one
active request per course" invariant.** `StudentAccommodationRequestDAO.AddRequest` runs one SQL batch that first
`SELECT`s for an existing `StudentCourseAccommodationRequestId` by `(personid, lucourseid)`, then either `UPDATE`s
it or `INSERT`s a new row (correctly using `SCOPE_IDENTITY()`, not `@@identity` — this part is done right). The
live schema export confirms `StudentCourseAccommodationRequest` has only a clustered primary key on the identity
column `StudentCourseAccommodationRequestId` — **no unique index exists on `(personid, lucourseid)`** to let the
database itself prevent or detect a duplicate. Under SQL Server's default READ COMMITTED isolation, two
near-simultaneous calls to `AddRequest` for the same student+course (e.g. a network retry re-sending the self-reg
submission, or a double-click) can both evaluate the existence check before either transaction's `INSERT`
commits, producing two live rows for what the business rules document as a single-row-per-course concept. Every
downstream read (`LoadRequestByStudentAndCourse`, the self-reg "my courses" screen) assumes at most one row exists
per (person, course); which of two duplicate rows a given query happens to return becomes undefined. Evidence:
`Common.DAO.Impl/Common/DAO/Impl/StudentAccommodationRequests/StudentAccommodationRequestDAO.cs → AddRequest`;
`FeatureMap/data-model/db-export/03-indexes.csv` (confirms the only index on this table is the clustered PK).
**VERIFIED**.

**M04: `AccommodationsDAO.ClearAccommodations` is a single, untransacted multi-statement SQL batch — a failure
partway through leaves a partial clear while the archive record claims a complete one.** The method sends one
batch: an `INSERT INTO AccommodationsApproval ... SELECT ... FROM accommodationdata` (archiving *all four*
data-flavor rows as "Deleted"), followed by four separate `DELETE` statements, one per flavor table
(`maininfoaccommodationps`/`otherinfoaccommodationps`/`datetimeinfoaccommodationps`/`imageinfoaccommodationps`).
Ad hoc SQL batches auto-commit each statement individually unless explicitly wrapped in a transaction, which this
one is not. Concrete scenario: if, say, the third `DELETE` (datetime-flavor) fails partway (lock timeout,
constraint violation), the archive insert and the first two deletes have already committed — `accommodationdata`
now shows a partial clear (main/other gone, datetime/image still present) while `AccommodationsApproval` has
already recorded a full "Deleted" snapshot for all four flavors as of the attempt, i.e. the audit trail the module
docs describe as letting staff "review/undo" a clear (CW-M04-007/Business rule 8) would misrepresent what actually
happened. Evidence: `Common.DAO.Impl/Common/DAO/Impl/DynamicForms/AccommodationsDAO.cs → ClearAccommodations`.
**VERIFIED**.

**M04: `MergeAccommodations`/`ReplaceAccommodations` are likewise four sequential, untransacted per-flavor
`INSERT...SELECT` statements — a failure partway leaves a half-merged (or half-replaced) accommodation set.**
Both methods send one batch containing four near-identical `INSERT INTO <flavor>accommodationps (...) SELECT ...
FROM <flavor>accommodationps WHERE personid=@sourcepid AND courseid=@sourcelucid AND NOT EXISTS(...)` statements —
one per data-flavor table — again with no transaction. If the second statement (other-flavor) fails after the
first (main-flavor) has already committed, the destination person/course ends up with main-type accommodation
values transferred but not other/datetime/image-type ones, with no error distinguishing "fully merged" from
"partially merged." These two methods are the ones `IAccommodations.MergeOrReplaceAccommodations` (CW-M04-009)
exposes for the duplicate-student-merge flow — meaning this compounds directly with the already-flagged lack of
any transaction around `MergeDuplicateStudentManager.MergeDuplicateStudents` itself (see M01 findings above): a
single student merge operation can leave accommodations in a half-merged state with no higher-level transaction to
catch or roll back any part of it. Evidence: `Common.DAO.Impl/Common/DAO/Impl/DynamicForms/AccommodationsDAO.cs →
MergeAccommodations, ReplaceAccommodations`. **VERIFIED**.

**M04: `SelfRegManager.ProcessSelfRegRequest`'s per-course processing loop has no try/catch and no transaction —
a crash partway through a multi-course self-reg submission leaves already-processed courses fully committed (with
real side effects, including instructor emails already sent) while later courses in the same submission are never
touched at all, and the student never receives any confirmation for the courses that did succeed.** The method
builds one `SelfRegSingleCourseJob` per course the student selected, decides each job's `Action`
(`Approve`/`MarkMissingProf`/`MarkBackToStaff`/`Abort`), then iterates all jobs in a single `foreach` loop. Inside
that loop, for every course being processed, it calls `requestParameters2.StudentAccommodationRequestMan.AddRequest(pid,
request)` (creates/updates the request row), then
`requestParameters2.Dao.CopyAccommodationsToCourse(pid, requestParameters2.LuCourseId, ...)` (copies/overwrites the
course's accommodation values from the template), and — if the job was approved with an instructor to notify —
`SelfRegManager.TryToSendInstructorEmail(...)`, which sends a real email. None of this loop body is wrapped in a
`try`/`catch`, and (consistent with the rest of this codebase) nothing wraps it in a database transaction either.
The student/staff/advisor confirmation and notification emails (CW-M04-025/026, "always sends one staff
notification," "confirms submission to the student") are computed and sent only *after* this loop completes, based
on the full `jobs` list collected along the way. Concrete scenario: a student self-registers for 5 courses in one
submission; course 3's `AddRequest` or `CopyAccommodationsToCourse` call throws (e.g. a transient DB error, or a
course whose dynamic-form screen configuration changed mid-session); courses 1-2 are already fully committed —
their request rows exist with whatever status was computed, their course accommodations have already been
copied/overwritten from the template, and if either was auto-approved with a professor on file, that instructor
has already been emailed a secure link to the accommodation letter — but the call to `ProcessSelfRegRequest`
throws before reaching the student-confirmation/staff-notification email code, so the student gets an error page
and **no email at all** for courses 1-2, even though those two courses were already fully processed with
real-world side effects (an instructor was already notified). Courses 4-5 are never touched. The student has no
way to tell, from what they were shown, which of their 5 courses actually went through. Evidence: `Common.Core/
TechnoPro/Common/Core/StudentAccommodationRequests/SelfRegManager.cs → ProcessSelfRegRequest` (the per-course
decision loop at roughly lines 556-623, and the write/email loop at roughly lines 637-672 that calls `AddRequest`/
`CopyAccommodationsToCourse`/`TryToSendInstructorEmail` per course with no surrounding try/catch or transaction).
**VERIFIED** for the loop structure, the absence of error handling around it, and the per-course side effects
(request write, accommodation copy, instructor email) all happening inside the loop before any aggregate
completion step; the exact code that sends the final student/staff confirmation emails is later in this
1,828-line file beyond what this pass directly re-read line-by-line, but the structural fact that is the basis of
this finding — writes and real-world side effects happen per-iteration, with nothing to catch or compensate for a
mid-loop exception — was confirmed by direct reading of the loop itself.
