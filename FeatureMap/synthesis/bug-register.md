# Bug register (Phase 8)

A dedicated bug hunt, not just the pain points noticed incidentally while documenting features. Two kinds of
entry:

- **Baseline** — bugs already documented in each module file and consolidated in `improvement-opportunities.md`.
  All tagged **VERIFIED** (Phases 2/4 already read the code for these).
- **New (interface/implementation tracing)** — found by taking every interface, WCF contract, or manager/DAO
  abstraction a module file cited as evidence and opening the *concrete class that actually implements it*,
  then reading that implementation like a debugger instead of trusting the interface call was clean. This is
  the technique ground rule 10 and plan §9.2 require going forward. Tagged **VERIFIED** (the implementation was
  read directly and the defect is unambiguous) or **UNVERIFIED** (a confirmed code-level defect whose real-world
  frequency, or whether any live caller actually triggers it, wasn't independently traced).

IDs are stable: `BUG-Mxx-NNN`, baseline entries first within each module, then new findings. Evidence citations
use `Folder/Path/File.cs → Class.Method` per the plan's clean-room convention — no decompiled method bodies are
reproduced here beyond short illustrative SQL fragments where the SQL text itself *is* the bug.

Produced 2026-11-06 by six parallel deep-dive passes (one per module group) plus one trace done centrally by the
orchestrator (`IUnivDataAccess`, used as the worked example in plan §9.2). Source fragments:
`FeatureMap/_tmp/deepdive-group-{A..F}.md`.

Independently re-verified 2026-11-07 by six fresh agents (no shared context with the pass that produced the
findings, or with each other), one per module group, each re-opening every cited file/method itself rather than
trusting this register's prose — the same interface-to-implementation discipline this register itself requires,
applied to the register. Checked only the "New (interface/implementation tracing)" entries (106 of them, including
the Most Severe section's own cross-references); Baseline entries were out of scope. Result: 86 confirmed exactly
as written, 19 confirmed with a wording/precision correction (folded into the entries below), 1 UNVERIFIED tag
flipped to VERIFIED on new evidence (BUG-M09-015), **0 found fabricated or unreproducible**. Verification fragments:
`FeatureMap/_tmp/verify-group-{A..F}.md`.

Fully re-verified again 2026-12-09 (all 176 Baseline entries this time, not just the 106 New ones — see
`PROGRESS.md` session 6): 0 fabricated, 13 corrected. Severity tags (below) were added in the same pass, by the
orchestrator reading every entry directly rather than by a subagent, specifically so the scale is applied the
same way end to end.

### Severity key

Added 2026-12-09 for triage — not part of the original Phase 8 methodology, and not re-verified by a second
reader the way the VERIFIED/UNVERIFIED tags are. Each entry gets exactly one tag, judged on real-world impact
*as the code stands today* (confirmed-dead code is capped at Low no matter how bad it would be if it ever ran;
an uncertain live trigger — tagged **UNVERIFIED** in the entry's own text — generally caps its ceiling too):

- **`[CRITICAL]`** — exploitable with no special access, affects every installation/tenant or a whole class of
  user, or crashes/compromises the whole server process on a confirmed-live path. Drop everything.
- **`[HIGH]`** — confirmed-live, real and reasonably likely to bite someone — a security gap, a silent
  data-integrity or wrong-output defect with real reach, or a crash that takes down more than one request. Fix
  soon, not eventually.
- **`[MEDIUM]`** — a real, live-reachable bug, but with bounded blast radius, a narrower trigger, or an
  already-partial mitigation elsewhere in the code. Worth fixing; not an emergency.
- **`[LOW]`** — confirmed-dead/unreachable code, a cosmetic or observability-only issue, a purely architectural
  smell with no demonstrated wrong-behavior, or a finding the register itself frames as moot/resolved/harmless.

These are one reader's calibrated judgment call, not a second independently-verified fact like the VERIFIED tag
— treat relative ordering (is A worse than B) as more trustworthy than the absolute label on any one entry.

Breakdown across all 281 entries: **6 Critical, 44 High, 97 Medium, 134 Low.** The 6 Critical entries are
BUG-M01-006, BUG-M11-001, BUG-M18-001, BUG-M22-007, BUG-M22-010, and BUG-M22-013 — start there.

---

## Most severe (read this section first)

1. **[BUG-M22-013] [CRITICAL] A single hardcoded TripleDES key, baked into `EncryptionClassLibrary.dll`, is shared by every
   Clockwork installation everywhere, and the path using it is confirmed live.** `EncryptionClassLibrary/TripleDES.cs`'s
   parameterless constructor hardcodes a literal 24-byte key + 8-byte IV. `EncryptionFactory.GetEncryption(EncryptionType.TripleDES_192bit)`
   (the one-arg, no-password overload) routes straight to it, and that exact call is a field initializer in
   `ClockWorkClientConnectionInfoClientManager.cs` and a constructor-assigned field in `ClockWorkClientConnectionInfoDAO.cs`
   (set before either class's first use) — both instantiated by
   real WCF-client-bootstrap and server-connection-discovery infrastructure. Anyone who decompiles the shipped DLL
   (trivial — this is how the finding was made) has the complete key material for every installation's
   client-connection-info encryption. **VERIFIED.**
2. **[BUG-M01-006] [CRITICAL] A hardcoded cryptographic shared secret authorizes the desktop hash-login path and a REST
   authorization handler.** `MembershipManager.ValidateClockWorkHashingAuthentication` HMACs with a literal,
   hardcoded `HashingKey` string — never read from a setting, unlike the correctly-implemented web SSO hash path
   next to it. Anyone with the decompiled DLL can compute a valid hash for any known username. **VERIFIED** for
   the hardcoded secret and the desktop-login call path; **UNVERIFIED** whether the REST handler that also uses
   it is registered on any live endpoint.
3. **[BUG-M22-007] [CRITICAL] A missing registry value crashes server bootstrap with an unhandled `NullReferenceException`,
   not a silent misconfiguration.** `ServerExecutingContext.InitServerConnectionInfo()` dereferences the object
   `ClockWorkServerConnectionInfoManager.GetClockWorkServerConnectionInfo()` returns with zero null-check; that
   manager returns `null` outright if the registry's `TcpHostname`/`HttpHostname` values are missing. `Init()` is
   called from the constructor and from a 30-second DB-retry timer's elapsed callback, neither wrapped in
   try/catch — the timer case throws unhandled on a ThreadPool thread, which crashes the hosting process.
   **VERIFIED.**
4. **[BUG-M08-010] [HIGH] The test/exam auto-booker can double-book a room.** Booker2's room/time search
   (`AutoBooker2Manager.TryToBookTest`) is entirely read-only; the actual commit
   (`TestBookingManager.CreateTest` → `BaseAppointmentDAO.CreateBaseExtendedAppointment`) is a plain, unguarded
   `INSERT` with no re-validation that the room is still free. Two concurrent auto-booking requests landing on the
   same scarce accessible exam room during finals week can both be offered it and both commit — the one guarantee
   this subsystem exists to provide. **VERIFIED.**
5. **[BUG-M05-014] [HIGH] The method documented as "fails atomically" to prevent double-booking has no atomicity at
   all.** `BaseAppointmentDAO.CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked` is a plain
   `IF NOT EXISTS(...) INSERT` with no isolation hint, transaction, or unique constraint — the textbook unsafe
   check-then-insert race. Two confirmed live, high-concurrency callers use it:
   `AppointmentBookingStudentManager.TryToBookStudentAppointment` (student self-service booking) and
   `TutorManager.TryToBookTutorAppointment` (tutoring), which calls `AppointmentManager.CreateAppointmentEnsureUsersNotDoubleBooked`.
   **VERIFIED.**
6. **[BUG-M19-001 / BUG-M18-005] [HIGH] The project's central raw-SQL data-access layer (`IUnivDataAccess`) has six
   confirmed defects, reachable from at least two independent front doors.** `UnivDataAccessManager` forwards
   every call to `UnivDataAccessDAO`, which: retrieves new-row ids via `@@identity` not `SCOPE_IDENTITY()`;
   silently coerces any non-`int` `ExecuteScalar` result to `0`; builds `DoesTableExist`/`DoesColumnExist`'s SQL
   by string-concatenating arguments with zero parameterization while swallowing every exception with no logging;
   leaves `ExecuteNonQuery`/`ExecuteScalar`/`ExecuteReader` with no exception handling at all; hands back an open
   `SqlDataReader` with no disposal guarantee; and hardcodes the connection provider to the long-deprecated
   `SQLOLEDB` driver. `Common.Reports.Core/DatabaseReportManager.cs` (M18's `IDatabaseReportManager`, reachable
   from any "Execute C#" report step) is confirmed to be a thin wrapper over a separate instance of the *same*
   `UnivDataAccessManager` class — not a shared singleton, but the identical implementation and defects — so all six
   bugs apply there too. **VERIFIED**, full detail under M19 and M18 below.
7. **[BUG-M22-009] [HIGH] Four uncoordinated writers share one table with no primary key, so a race doesn't error — it
   silently duplicates rows forever.** `MiscCodeDAO`, `MiscTableSettingsDAO`, `MiscDAO`, and `SessionDAO` each
   write `misc` via an unguarded `IF EXISTS...UPDATE...ELSE INSERT`, and the live schema confirms `misc.misccode`
   has no unique constraint. Two concurrent writers for the same code can both pass the check and both insert —
   the second `INSERT` doesn't fail, it just creates a silent, permanent duplicate that every subsequent read
   resolves non-deterministically. **VERIFIED.**
8. **[BUG-M11-009] [HIGH]** *(bracket ID corrected 2026-12-09 — this is the `AcademicTermManager` year-wrap
   defect documented in the M11 module section as BUG-M11-009, not BUG-M11-001, which is the unrelated
   `InstructorAllowed` regression; the module's own "see Most Severe #8" cross-reference from BUG-M11-009 was
   already correct, only this heading's bracket tag had drifted.)* **The method nearly every "current session's courses" query depends on cannot resolve a
   year-wrapping academic term.** `AcademicTermManager.GetAcademicTerm` computes a negative date span for any
   Dec–Jan-style term (the stored start/end share one arbitrary reference year), so a date inside that term's own
   starting-year span resolves to `null`, and a date in its following-year tail resolves to the *first* term
   sorted, not the correct wrap-around one — directly contradicting the module's own documented business rule.
   **VERIFIED.**
9. **[BUG-M11-010] [HIGH]** *(bracket ID corrected 2026-12-09 — the actual ID for this `LoadStudentsCoursesBatch`
   crash, per the M11 module section and its own "see Most Severe #9" cross-reference, is BUG-M11-010, not
   BUG-M11-002, which is the unrelated dead `Department` entity.)* **A Reports-engine function guarantees a crash the instant it runs.**
   `CourseRegistrationDAO.LoadStudentsCoursesBatch` is a bare `throw new NotImplementedException()`, and it has a
   real, confirmed caller: `CrossReferenceActiveCourses`, a pluggable `IReportFunctionExecute` any staff member
   with report access can configure into a report. Running that report crashes unconditionally, with no
   workaround available to the report's author or runner. **VERIFIED.**
10. **[BUG-M01-012] [HIGH] A full student-record merge runs 9-10 cross-subsystem writes with no transaction anywhere,
    and no ambient-transaction mechanism exists anywhere in the codebase to fall back on.**
    `MergeDuplicateStudentManager.MergeDuplicateStudents` calls nine or ten separate managers in sequence
    (dynamic data, course registrations, appointments, service-provider requests, cases, groups, activation,
    delete) with zero try/catch and zero `TransactionScope` — confirmed absent project-wide. Any failure partway
    through leaves a half-merged pair of people records with no automatic way to detect or finish the merge.
    **VERIFIED.**
11. **[BUG-M04-014] [HIGH] A crash partway through multi-course self-registration leaves already-processed courses fully
    committed — including real emails already sent — with no confirmation to the student for any of them.**
    `SelfRegManager.ProcessSelfRegRequest`'s per-course loop writes the request, copies accommodations, and emails
    the instructor *inside* the loop, with no try/catch and no transaction; the `Task.Run` that fires the
    student/staff confirmation emails sits textually after the entire loop, so a mid-loop crash means *zero*
    confirmation emails for any course in the batch, not just the unprocessed ones. **VERIFIED.**
12. **[BUG-M18-001] [CRITICAL] (reinforced) "Execute C#" report steps have no sandbox, no permission check on any of 35
    `IReport` operations** *(corrected 2026-12-09 from "26" — see BUG-M18-001 below)* **, and — newly found — the modern path's own compile cache is structurally dead, so every
    execution recompiles from scratch with no throttling effect at all.** `CustomCodeCacheKey` overloads `==` but
    never overrides `Equals`/`GetHashCode`, so the `Dictionary`-based cache can never hit; the "thread-safe"
    dictionary backing it is a bare, unsynchronized `Dictionary` subclass. **VERIFIED.**
13. **[BUG-M01-013] [HIGH] LDAP/AD login over STARTTLS unconditionally disables certificate validation, with no opt-out,
    duplicated verbatim across three assemblies.** `Common.Core.Ldap/LDAP.cs → BindTLS` (and identical copies in
    `ClockWorkAPI`/`ClockWorkWebAPI`) sets the certificate callback to always return `true`, unlike the sibling
    `LdapManager.cs`'s equivalent, which is at least gated behind an explicit admin opt-out flag. The same defect
    class as M10's Exchange TLS finding, recurring independently in a second subsystem. **VERIFIED** for the code
    and call path; **UNVERIFIED** whether any given institution's LDAP mode is actually STARTTLS.
14. **[BUG-M09-002] [HIGH] `IMessaging` has genuinely zero server-side implementations anywhere — confirmed with
    certainty, not just "not found."** The only two classes implementing the interface are client-side WCF duplex
    proxies required to by their own base classes. This is the transport underneath DropBox messaging,
    reminder-push delivery, calendar-refresh broadcasts, and the multi-user-edit-collision warning — all
    currently inert as a result, not merely unused. **VERIFIED.**
15. **[BUG-M11-012] [HIGH]** *(bracket ID corrected 2026-12-09 — the module section files this under BUG-M11-012,
    with its own "see Most Severe #15" cross-reference; BUG-M11-005 is the unrelated write-only
    alternate-contact `isactive` finding.)* **The vendor's own shipped self-update script already contains the disabled `InstructorAllowed`
    bitmask check, sitting next to a still-enforced `AltContactAllowed` script in the same resource file.**
    `Common.Core.Updates/Resources/UpdateResources.resx` carries both functions; only the instructor one has its
    bitmask line commented out, byte-for-byte matching the live database's defect. This reframes the already-known
    2026-10-08 regression: the right people to ask whether it's deliberate are TechnoPro, not just local staff.
    **VERIFIED.**

---

## M01 — People, accounts and identity

### Baseline
- **BUG-M01-001.** **[MEDIUM]** Dual "am I logged in" mechanisms (ASP.NET session key vs. Identity/OWIN cookie) can disagree,
  forcing an explicit resync call; the Identity-cookie side is mostly unimplemented stubs anyway. *Evidence:*
  `WebAuthenticationAuthorizationWebClientManager.cs`, `Authentication/CustomAuthorizeAttribute.cs`. **VERIFIED.**
- **BUG-M01-002.** **[HIGH]** No brute-force lockout is enforced for native ClockWork login despite `PasswordPolicy` fields
  existing; password verification falls back to a literal plaintext comparison if the hashing provider throws.
  *Evidence:* `UserAccountManager.GetDefaultPasswordPolicy`, `UserDAO.cs → ValidateUserPassword`. **VERIFIED.**
- **BUG-M01-003.** **[MEDIUM]** Two independent, uncoordinated "is this an administrator" concepts (hard-coded group id 10 in
  two different places) bypass the general permission table. *Evidence:* `PeopleGroupManager.cs`,
  `MembershipManager.cs`. **VERIFIED.**
- **BUG-M01-004.** **[MEDIUM]** `PeopleManager.GetStudentAccommodationExpiryDate`/`IsStudentsAccommodationsExpired` are both
  unimplemented (`NotImplementedException`) stubs — but only `IsStudentsAccommodationsExpired` is a stub "on a
  live WCF contract" (`IPeople`). **Corrected 2026-12-09:** `GetStudentAccommodationExpiryDate` is declared only
  on the internal `IPeopleManager`/`IPeopleDAO` interface pair, is never WCF-exposed at all, and has zero callers
  anywhere — unreachable dead code, a stronger/different defect than "stub on a live contract." *Evidence:*
  `PeopleManager.cs`, `IPeople.cs` (209 lines, full contract read — declares `IsStudentsAccommodationsExpired`
  only). **VERIFIED.**
- **BUG-M01-005.** **[LOW]** Person/group search loads everything into memory and filters client-side rather than pushing
  the predicate into SQL. *Evidence:* `PeopleManager.cs`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M01-006.** **[CRITICAL]** Hardcoded cryptographic shared secret for the desktop hash-login path — see Most Severe #2.
  **VERIFIED** / **UNVERIFIED** (REST-handler registration).
- **BUG-M01-007.** **[HIGH]** `MembershipManager.TryLogon`'s "login as another user" overload returns misleading `true` with
  a null session, or crashes with an `NullReferenceException`, whenever the *caller's own* password check fails —
  confirmed live, since `ServerExecutingContext` subscribes to the event that triggers the crash
  unconditionally at startup. Concretely: an admin who mistypes their *own* password while trying to impersonate
  someone gets a server exception instead of a normal login failure. *Evidence:*
  `MembershipManager.cs → TryLogon(string,string,string,ClientParameters,out AuthenticationSession)`;
  `ClockWorkServer.Core.Impl/ServerExecutingContext.cs`. **VERIFIED.**
- **BUG-M01-008.** **[HIGH]** An admin's "login as"/password-reset privilege survives in an already-issued desktop session
  for up to its full 2-day lifetime after their admin group membership is revoked — roles are loaded once at
  login and never reloaded on refresh. *Evidence:* `MembershipManager.cs → Authenticate, Refresh, GetAuthTicket`;
  `UserDAO.cs → GetRoles`. **VERIFIED.**
- **BUG-M01-009.** **[MEDIUM]** `userinfo` itself has no failed-attempt-count or lockout-until column — even a wired-up
  lockout couldn't persist a counter without a schema change. *Evidence:* `UserAccountDAO.cs → LoadPassword`.
  **VERIFIED.**
- **BUG-M01-010.** **[MEDIUM]** An admin-configured raw-SQL setting (`SETTING_GroupWithStudentForDropList_SQL`) is spliced
  directly into a live, frequently-cached "which students can I see" query with zero parameterization and zero
  exception handling — a single mistyped setting breaks student visibility system-wide until fixed. *Evidence:*
  `PeopleDAO.cs → LoadAllowedStudentPids`; `PeopleManager.cs → LoadAllowedStudentPids`. **VERIFIED** for the
  construction; low severity in practice since only an already-privileged settings-admin can set the value.
- **BUG-M01-011.** **[LOW]** `MergeDuplicateStudentDAO.MergeDuplicateStudents` is a dead, empty no-op — a maintenance trap
  for anyone who assumes the DAO layer does the actual merge work (it happens entirely in the Manager layer, via
  other managers; see BUG-M01-012). *Evidence:* `MergeDuplicateStudentDAO.cs`. **VERIFIED.**
- **BUG-M01-012.** **[HIGH]** `MergeDuplicateStudents` has no transaction across 9-10 sequential writes — see Most Severe
  #10.
- **BUG-M01-013.** **[HIGH]** LDAP STARTTLS cert validation disabled in 3 assemblies — see Most Severe #13.
- **BUG-M01-014.** **[LOW]** `PeopleDAO.DeleteUser`'s hard-delete branch (`JustDeactivate=false`) always throws and has
  zero live callers anywhere — the "hard delete" half of a documented feature is completely unreachable. The
  existing M01 workflow diagram's "hard path" framing for the merge-duplicate flow doesn't match what the code
  actually does (it always passes `true`). *Evidence:* `PeopleDAO.cs → DeleteUser`. **VERIFIED.**
- **BUG-M01-015.** **[MEDIUM]** `PeopleDAO.CreateUser` performs three sequential, untransacted writes (`people`,
  `peopledatesadded`, `peoplegroups`) — a failure on the second/third leaves a person record with no audit row
  and/or no group memberships. *Evidence:* `PeopleDAO.cs → CreateUser`. **VERIFIED.**

---

## M02 — Permissions and user settings

### Baseline
- **BUG-M02-001.** **[MEDIUM]** Ten project-wide (at least three within this module alone) independent, non-interoperating
  permission mechanisms answer "can this user do X" with no shared model. *Evidence:* `PermissionManager.cs`,
  `Common.Web.Security/.../InventoryAdminHandler.cs`, `ClockWorkAPI/AppPermissionsManager.cs`. **VERIFIED.**
- **BUG-M02-002.** **[MEDIUM]** A permission code's sign silently sets its default-allow/default-deny polarity — undocumented
  anywhere, error-prone to extend. *Evidence:* `PermissionManager.cs → IsUserAllowed`; `PermissionDAO.cs`.
  **VERIFIED.**
- **BUG-M02-003.** **[MEDIUM]** Group-permission updates don't proactively invalidate member caches — up to 10 minutes of
  stale "allowed" results. *Evidence:* `PermissionManager.cs → UpdateJustUserOrGroupPermissions`. **VERIFIED.**
- **BUG-M02-004.** **[LOW]** Any settings save that goes through `OldUserSettingManager.SaveSettings` clears 6 unrelated
  cache keys together regardless of which one changed — unnecessarily broad invalidation blast radius.
  **Corrected 2026-12-09:** this is not limited to group/everyone-level changes as originally stated — `SaveSettings`
  is shared by `UpdateGroupSettings` (group/everyone) **and** `UpdateUserSettings` (a person-level bulk-settings
  WCF operation), so a person-level bulk save triggers the identical full 6-key clear. Only the narrower,
  single-value `SetUserPersonalSettingValue` path (routine personal-preference writes) bypasses `SaveSettings`
  and does not trigger it. *Evidence:* `OldUserSettingManager.cs`. **VERIFIED.**
- **BUG-M02-005.** **[LOW]** ~563 setting codes live in one flat, undifferentiated enum mixing true preferences, feature
  toggles, UI wiring, and system config. *Evidence:* `eSettingCode.cs`. **VERIFIED.**
- **BUG-M02-006.** **[LOW]** A fully-built, entirely-unused parallel settings data model
  (`UserSetting`/`LookupUserSetting`/etc.) has zero wiring anywhere. *Evidence:* exhaustive search. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M02-007.** **[LOW]** `PermissionDAO.LegacyLoadUserAndGroupPermissionTables` concatenates a caller-supplied `int`
  directly into SQL text instead of parameterizing it, in the same class as two sibling methods that correctly
  parameterize the identical kind of query. Not exploitable today (strongly-typed `int`), but a future type
  relaxation would turn it into a real injection point with no other change needed. *Evidence:* `PermissionDAO.cs
  → LegacyLoadUserAndGroupPermissionTables`. **VERIFIED** for the construction; low severity today.
- **BUG-M02-008.** **[MEDIUM]** `Settings`/`SettingsGroups` value saves use an unguarded check-then-act with no unique
  constraint backing `(personid, settingcode)`/`(groupid, settingcode)` — confirmed against the live schema.
  Two near-simultaneous saves of the same person+setting can create silent duplicate rows, and no read path
  de-duplicates — which row "wins" becomes arbitrary. *Evidence:* `OldSettingDAO.cs →
  CreateOrUpdatePersonSettingValue, CreateOrUpdateGroupSettingValue, SetUserPersonalSettingValue`;
  `data-model/db-export/03-indexes.csv`. **VERIFIED.**
- **BUG-M02-009.** **[HIGH]** The identical check-then-act pattern exists on `misc` via `MiscCodeDAO.SaveMiscCodeValue` — this
  is the *same* `misc` table and the *same* no-primary-key defect already covered by Most Severe #7/BUG-M22-009, not
  a milder variant of it. `misccode` has no unique constraint or primary key of any kind (confirmed against the live
  schema export, which lists zero indexes for table `misc`), so a race here produces exactly the same silent,
  permanent duplicate row that Most Severe #7 describes, rather than failing with a key violation. *Evidence:*
  `MiscCodeDAO.cs → SaveMiscCodeValue`; `data-model/db-export/03-indexes.csv`. **VERIFIED.**

---

## M03 — Intake, cases and student files

### Baseline
- **BUG-M03-001.** **[MEDIUM]** Two independent, non-interoperating "Case" implementations — the real Case UI is a WinForms
  dialog writing directly to `infopc`/`infopcpeople` via raw ADO, entirely bypassing `CaseManager`/`CaseDAO`/`ICases`.
  **Corrected 2026-12-09:** "the modern `ICases` stack has no live caller" is too absolute — scope this to the
  `ICases` WCF operations specifically (`LoadCasesForDisplayForStudent`/`LoadCaseById`/`CreateCase`/`UpdateCase`/
  `DeleteCase`/`LoadBasicAppointmentsByCase`, which do have zero callers). The underlying `CaseManager`/`CaseDAO`
  class pair has one confirmed live, in-process (non-WCF) caller: `MergeDuplicateStudentManager.
  MergeCasesForTwoStudents` (M01's duplicate-student merge flow — see BUG-M03-019/CW-M03-019). *Evidence:*
  `DynamicScreens/.../CaseDetail.cs` vs. `Common.Core/Cases/CaseManager.cs`. **VERIFIED.**
- **BUG-M03-002.** **[LOW]** The entire "Action Plan" feature is unreachable dead code at every layer. *Evidence:*
  `ILegacyActionPlan.cs`, `LegacyActionPlanClientManager.cs`. **VERIFIED.**
- **BUG-M03-003.** **[MEDIUM]** Intake-conversion data-sync failures are swallowed as warnings; the new account is created
  regardless, with no retry or staff notification. *Evidence:* `IntakeAccountManager.cs →
  CreateRealStudentAccountFromIntakeAndRemoveIntake`. **VERIFIED.**
- **BUG-M03-004.** **[LOW]** Student file items are stored as one packed/delimited string per (student, control) row —
  every update rewrites the whole encoded list. *Evidence:* `StudentFilesQueueDAO.cs`. **VERIFIED.**
- **BUG-M03-005.** **[MEDIUM]** Case "status" is resolved by `LIKE '%status%'` caption matching — a renamed control caption
  silently breaks the lookup. *Evidence:* `CaseDAO.cs → LoadCaseById`. **VERIFIED.**
- **BUG-M03-006.** **[LOW]** No secondary indexes exist on any Intake/Case table beyond the clustered PK, despite repeated
  filtering on an encrypted (unindexable) column. *Evidence:* `03-indexes.csv`. **VERIFIED.**
- **BUG-M03-007.** **[LOW]** Student-file "categories" are config-driven and never validated against the dynamic screens
  they reference — a stale `ControlId` silently produces an empty category. *Evidence:*
  `StudentFilesCategoryManager.cs`. **VERIFIED.**
- **BUG-M03-008.** **[LOW]** The confidentiality-agreement text is hard-wired to an Alternate-Format-named setting even
  though the signing mechanism is module-generic — a latent bug if ever reused. *Evidence:*
  `StudentConfidentialityAgreementManager.cs`. **VERIFIED.**
- **BUG-M03-009.** **[MEDIUM]** Staff drop-list caseload reassignment has no validation of the new staff id and no audit
  trail — a blind bulk `UPDATE`. *Evidence:* `DataMaintenanceDAO.cs → ReassignStaffDropList`. **VERIFIED.**
- **BUG-M03-010.** **[MEDIUM]** Two parallel, independently-maintained SQL read-paths exist for the same Intake dynamic-form
  data, and only one has a staff-lookup-control fix the other is missing. *Evidence:* direct comparison of
  `perintakedata2`/`intakedata2`. **VERIFIED.**
- **BUG-M03-011.** **[LOW]** Several FK-shaped or FK-named columns are not actually declared foreign keys
  (`OtherInfoPsFileUpload.FK_PersonId`, `OtherInfoPS.PersonID`, `ImageInfoPC.personid`). *Evidence:*
  `02-foreign-keys.csv`. **VERIFIED.**
- **BUG-M03-012.** **[LOW]** `people_intake.IntakeUniqueId` is a schema column with zero code consumers anywhere. *Evidence:*
  repository-wide search. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M03-013.** **[MEDIUM]** `IntakeAccountDAO.CreateNewIntakeAccount` retrieves the new row's id via `@@identity`, not
  `SCOPE_IDENTITY()` — the same unsafe pattern as `UnivDataAccessDAO`, confirmed independently in a different
  module. If a trigger on `people_intake` ever inserts into another identity-column table, this would return the
  wrong person id, which then keys every subsequent dynamic-screen-answer save and the confirmation email.
  *Evidence:* `IntakeAccountDAO.cs → CreateNewIntakeAccount`. **VERIFIED** for the pattern; **UNVERIFIED** whether
  a qualifying trigger exists today.
- **BUG-M03-014.** **[HIGH]** Converting a second intake submission for an already-existing student (multi-department
  intake) silently overwrites that student's name fields with whatever the new, possibly-unauthenticated public
  submission contained — no staff review, no diff, no opt-out. *Evidence:* `IntakeAccountManager.cs →
  CreateRealStudentAccountFromIntakeAndRemoveIntake`; `PeopleManager.cs → UpdateUser`; `PeopleDAO.cs → UpdateUser`.
  **VERIFIED**; severity depends on the (unconfirmed) `INTAKE_RequireStudentsToLoginFirst` setting.
- **BUG-M03-015.** **[MEDIUM]** `StudentFilesQueueDAO.UpdateStudentFilesQueueStudentItem(Async)` throws a
  `NullReferenceException` on exactly the `null` input its own downstream logic is written to treat as "delete
  the row" — it crashes before ever reaching that branch. Traced one hop further into the WCF layer: both
  `StudentFilesQueueServiceManager` (server-side) and `StudentFilesQueueClientManager` (client-side proxy)
  explicitly preserve a `null` list end-to-end with no `??`-style default to empty — nothing in the WCF plumbing
  sanitizes it, though the actual UI/code-behind call site that decides what to send was not found anywhere in this
  decompile. *Evidence:* `StudentFilesQueueDAO.cs`;
  `StudentFilesQueueManager.cs` (no null-guard); `StudentFilesQueueServiceManager.cs`;
  `StudentFilesQueueClientManager.cs`. **VERIFIED** for the crash path; **UNVERIFIED** whether any real
  caller passes `null` rather than an empty list.
- **BUG-M03-016.** **[MEDIUM]** The same packed-string file-item update is a classic lost-update race with no optimistic-
  concurrency guard — two staff concurrently editing different file items for the same student can have one
  edit silently overwrite the other with no error. *Evidence:* `StudentFilesQueueDAO.cs`. **VERIFIED.**

---

## M04 — Accommodations and requests

### Baseline
- **BUG-M04-001.** **[MEDIUM]** Two independent "approved" concepts (a per-value flag vs. per-request status) with no
  confirmed reconciliation; self-reg's course-copy step never sets the per-value flag. *Evidence:*
  `AccommodationData.cs`, `SelfRegDAO.cs → CopyAccommodationsToCourse`. **VERIFIED.**
- **BUG-M04-002.** **[MEDIUM]** A fully-implemented missing-instructor-email retry path has no caller anywhere — students can
  be stuck indefinitely. *Evidence:* `SelfRegManager.cs`. **VERIFIED.**
- **BUG-M04-003.** **[LOW]** Every accommodation-request audit-log write is a detached, unawaited `Task.Run` — failures are
  only logged, never surfaced. *Evidence:* `StudentAccommodationRequestManager.cs`. **VERIFIED.**
- **BUG-M04-004.** **[HIGH]** Self-registration destructively deletes-then-recopies a course's accommodations from the
  template on every completion, wiping any manual staff edit made outside the self-reg flow. *Evidence:*
  `SelfRegDAO.cs → CopyAccommodationsToCourse`. **VERIFIED.**
- **BUG-M04-005.** **[MEDIUM]** Three independent, slightly different SQL implementations of "resolve template-vs-per-course
  accommodations" exist live. **Corrected 2026-12-09:** "only one has a confirmed caller" is wrong — **two** of
  the three have a confirmed caller: `dbo.AccommodationsCourseOrTemplate` (the scalar function, called pervasively
  from `AccommodationsDAO`/`TestBookingDAO`/etc.) and the view `dbo.studentcourseaccommodations` (called from
  `ClockWorkController.Accommodation.LoadAccommodations`'s single-course path via `QueryStorage.
  QS_Select_StudentAccommodations`). Only the view `dbo.accommodationtemplateorcourse` is confirmed to have zero
  callers. *Evidence:* direct comparison of all three. **VERIFIED.**
- **BUG-M04-006.** **[MEDIUM]** Nobody has ever recorded *who* approved an accommodation request, despite 57,904 live
  requests — the tracking columns have zero code references. *Evidence:* repository-wide search. **VERIFIED.**
- **BUG-M04-007.** **[MEDIUM]** `caching_AccommodationsModified` unions the same archive table three times and never
  references two other real, populated archive tables — silently missing their "last modified" signal.
  *Evidence:* view definition vs. live table list. **VERIFIED.**
- **BUG-M04-008.** **[LOW]** `eStudentCourseAccommodationRequestStatus` is marked `[Flags]` with no real multi-value usage
  ever exercised. *Evidence:* `CourseWithStudentAccommodationRequestView.Status` usage. **VERIFIED.**
- **BUG-M04-009.** **[HIGH]** No application-level permission gate exists anywhere for the request approve/deny operation.
  *Evidence:* absence confirmed across the manager and service layers. **VERIFIED.**
- **BUG-M04-010.** **[LOW]** `AccommodationsRooms` is a fully-formed, FK-backed, zero-usage table. *Evidence:* schema +
  repository-wide search. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M04-011.** **[MEDIUM]** `StudentAccommodationRequestDAO.AddRequest`'s check-then-insert has no unique-index backstop
  on `(personid, lucourseid)` — confirmed against the live schema — so concurrent double-submission can create
  two active request rows for the same student+course, violating the documented "one active request per course"
  rule; every downstream read assumes exactly one row exists. *Evidence:*
  `StudentAccommodationRequestDAO.cs → AddRequest`; `03-indexes.csv`. **VERIFIED.**
- **BUG-M04-012.** **[MEDIUM]** `AccommodationsDAO.ClearAccommodations` is one untransacted multi-statement batch: if a later
  `DELETE` fails after the archive insert and earlier deletes have committed, the audit trail records a complete
  "Deleted" snapshot that doesn't match the actual (partial) result — the "review/undo" feature this audit trail
  exists for would show something false. *Evidence:* `AccommodationsDAO.cs → ClearAccommodations`. **VERIFIED.**
- **BUG-M04-013.** **[LOW]** `MergeAccommodations`/`ReplaceAccommodations` are likewise four untransacted per-flavor
  statements — a mid-batch failure leaves a half-merged/half-replaced accommodation set with no way to tell
  "fully done" from "partially done." The only caller of either method is `AccommodationsManager.MergeOrReplaceAccommodations`,
  which itself has no confirmed caller anywhere in the decompiled source outside its own WCF/REST plumbing — it is
  **not** invoked by `MergeDuplicateStudentManager.MergeDuplicateStudents` (BUG-M01-012) or by
  `MergeDuplicateCoursesManager`, so an earlier "compounds directly with BUG-M01-012" framing of this entry was
  unsupported by the call graph and has been removed. *Evidence:* `AccommodationsDAO.cs → MergeAccommodations,
  ReplaceAccommodations`; `AccommodationsManager.cs → MergeOrReplaceAccommodations`. **VERIFIED** the untransacted-write
  defect; **UNVERIFIED** that this method is reachable from any application-level caller today.
- **BUG-M04-014.** **[HIGH]** `SelfRegManager.ProcessSelfRegRequest`'s per-course loop has no try/catch and no transaction —
  see Most Severe #11.

---

## M05 — Appointments core

### Baseline
- **BUG-M05-001.** **[LOW]** The waitlist "skip" action always records an empty rejection reason instead of the real
  computed message. *Evidence:* `user_TutorSchedule_MyUpcomingAppts.cs`. **VERIFIED.**
- **BUG-M05-002.** **[MEDIUM]** A student-booking rule class reports the wrong `RuleType` (copy-pasted from the no-show rule),
  silently running its check in the wrong phase — currently harmless only by phase-ordering luck; confirmed to be
  the only such mistake among all 10 rule-manager classes. *Evidence:*
  `StudentAppointmentBookingRuleStudentCheckValidDateTimeManage.cs`. **VERIFIED.**
- **BUG-M05-003.** **[LOW]** Self-service booking "channels" are hand-maintained XML blobs with no referential integrity to
  the availability schedule they name. *Evidence:* `AppointmentBookingStudentDAO.GetAllChannels`. **VERIFIED.**
- **BUG-M05-004.** **[LOW]** Free-time search is a naive linear scan, hard-capped at 100,000 iterations as a blunt safety
  valve. *Evidence:* `BaseAppointmentManager.FreeTimeSearch`. **VERIFIED.**
- **BUG-M05-005.** **[MEDIUM]** The booking-rule plugin mechanism resolves classes via a hard-coded namespace string +
  reflection — a rename silently breaks the chain at runtime. *Evidence:*
  `StudentAppointmentBookingRuleFactory.GetAllStudentRuleManagers`. **VERIFIED.**
- **BUG-M05-006.** **[MEDIUM]** The fast-load cache re-derives semester boundaries with hard-coded month constants instead of
  M11's configurable `AcademicTerm`. *Evidence:* `AppointmentFastLoadManager.RefreshAppointmentFastLoadTables`.
  **VERIFIED.**
- **BUG-M05-007.** **[LOW]** A fully-built FIFO waitlist is wired end-to-end and confirmed at zero live rows. The
  Zoom/Teams-shaped `AppointmentVirtualMeetings` table is also confirmed at zero live rows, but — unlike the
  waitlist — it is not "wired" at all: a repo-wide search found zero C# references to it of any kind (not even
  in `AppointmentDAO.RecoverDeletedAppointment`'s delete-recovery rename list, which does cover `WaitingList`
  and ~23 other appointment-related tables). It is pure schema-only dead weight, not a wired-but-unused
  feature. *Evidence:* `dbo.waitinglist`, `dbo.AppointmentVirtualMeetings`. **VERIFIED (corrected).**
- **BUG-M05-008.** **[LOW]** `PointOfContact.OverrideColour` is overloaded to store `ePointOfContactContext` rather than an
  actual colour override. *Evidence:* module file. **VERIFIED.**
- **BUG-M05-009.** **[LOW]** `GetAllowedAppTypeIds`'s "ask on behalf of someone else" gate is a hard-coded magic number
  (`10`) rather than a named constant. *Evidence:* `AppointmentTypeManager.GetAllowedAppTypeIds`. **VERIFIED.**
- **BUG-M05-010.** **[LOW]** `AppointmentNotesArchive`/`archive_*` re-implement a narrow undo mechanism alongside M21's
  general audit log, fed by the same calls. *Evidence:* module file. **VERIFIED.**
- **BUG-M05-011.** **[LOW]** Two confirmed-dead, normalized predecessor tables for self-service booking config sit unused
  next to the live XML-blob `Channel` settings. *Evidence:* module file. **VERIFIED.**
- **BUG-M05-012.** **[LOW]** Three nearly-identical appointment-lifecycle surfaces ultimately call the same handful of DAO
  methods — a consolidation candidate. *Evidence:* module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M05-013.** **[LOW]** `CheckIfDoubleBooked` (exclusive overlap test) and `GetDoubleBookedAttendees`/
  `IsAttendeeDoubleBooked` (inclusive overlap test) disagree on whether a back-to-back booking is a conflict — a
  third guard elsewhere in the same assembly (`BaseAppointmentDAO.CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked`)
  agrees with the exclusive version, ruling out a universal codebase convention.
  Any caller of the WCF-exposed inclusive check would reject a pairing the student/staff booking path happily
  allows. A dedicated search for a caller (WinForms client manager, REST client manager, every `.config` file) found
  none — only plumbing (proxy forwarding, DTOs, the service manager's own implementation) and no static WCF
  endpoint registration, so there may be no in-decompile caller at all. *Evidence:* `AppointmentAttendeeDAO.cs →
  CheckIfDoubleBooked, GetDoubleBookedAttendees`. **VERIFIED**
  for the boundary mismatch; **UNVERIFIED** whether anything actually calls the inclusive method.
- **BUG-M05-014.** **[HIGH]** `CreateBaseExtendedAppointmentEnsureUsersNotDoubleBooked` has no real atomicity — see Most
  Severe #5.
- **BUG-M05-015.** **[HIGH]** Every `DbTransaction`/`runInTransaction` parameter threaded through `BaseAppointmentDAO`'s
  create/update/delete methods is decorative: all calls use the plain `ExecuteNonQuery` overload, never the
  transaction-aware one, and zero `BeginTransaction()` calls exist anywhere in this module's Core/DAO folders.
  `DeleteAppointment`'s 8-step cascade and `CreateBaseExtendedAppointment`'s multi-insert sequence are therefore
  not atomic — a transient failure mid-sequence leaves an orphaned "ghost" appointment or a booked-looking slot
  with zero attendees. The identical dead-parameter pattern recurs in M08's `TestBookingDAO.CreateTestExamInfo`.
  *Evidence:* `BaseAppointmentDAO.cs` (all write methods); `AppointmentAttendeeManager.cs`. **VERIFIED.**
- **BUG-M05-016.** **[HIGH]** A failed waitlist-promotion attendee-swap transaction is silently rolled back and then treated
  as a success regardless: the method unconditionally copies the candidate's personal dynamic-form data onto the
  live appointment and permanently deletes their waitlist entry, with no success check between the `catch` block
  and that cleanup. A transient DB failure during the swap leaves an unattended slot, an exhausted-looking
  waitlist, and orphaned personal data attributed to someone who was never actually added. *Evidence:*
  `user_TutorSchedule_MyUpcomingAppts.cs → AppsControl1_AppointmentCancelled`. **VERIFIED.**

---

## M06 — Availability, rooms and resources

### Baseline
- **BUG-M06-001.** **[LOW]** The entire `Room`/`Seat`/`SeatCollection`/`Forest*` stack has no confirmed UI consumer and 0
  live rows. *Evidence:* module file. **VERIFIED.**
- **BUG-M06-002.** **[LOW]** `SeatGroup` is a second, fully-dead lookup entity — `RoomManager.LoadAllSeats` hard-codes an
  empty list for it. *Evidence:* module file. **VERIFIED.**
- **BUG-M06-003.** **[MEDIUM]** `CreateAvailabilities`' insert is gated only by a silent `WHERE NOT EXISTS` — an overlapping
  block is simply never written, with no error or indication. *Evidence:* `ListAppointmentDAO.CreateAvailabilities`.
  **VERIFIED.**
- **BUG-M06-004.** **[LOW]** `isactive` is write-only on `Availability2Items` — every insert sets it `1`, every read filters
  on `=1`, but delete is an unconditional hard `DELETE`. *Evidence:* module file. **VERIFIED.**
- **BUG-M06-005.** **[LOW]** `IsAvailable` on `Availability2Item` is always written `true`, never written `false` anywhere.
  It is read as a filter condition in two queries (`LoadOverlappingAvailabilitiesWithAppointment`,
  `LoadOverlappingAvailabilities`) — but since it's never written false, that filter is currently a no-op; two
  other queries (`FreeTimeSearch`, `LoadAvailability`) genuinely don't filter on it at all. Net effect is the
  same as originally stated (the flag does no real work), but "never read as a filter anywhere" overstated it.
  *Evidence:* module file. **VERIFIED (corrected).**
- **BUG-M06-006.** **[LOW]** The v1 "weekly pattern" UX is reconstructed per-call, not modelled — no server-side recurrence
  definition exists. *Evidence:* module file. **VERIFIED.**
- **BUG-M06-007.** **[HIGH]** No authorization check exists anywhere in this module's service layer — any WCF caller can
  read/write any person's or room's availability. *Evidence:* `AvailabilityScheduleServiceManager`,
  `RoomServiceManager`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M06-008.** **[LOW]** `ListAppointmentDAO.CreateAvailability` (the singular, non-batch create) shares `CreateAvailabilities`'s
  SQL text byte-for-byte, but binds its start/end parameters under mismatched names (`@sdt`/`@edt` instead of the
  `@startdatetime`/`@enddatetime` the SQL text itself references) — so calling it throws a SQL parameter-binding
  error ("Must declare the scalar variable '@startdatetime'") rather than reproducing `CreateAvailabilities`'s
  silent-overlap bug. No caller of this overload was found anywhere in the decompile, on any DAO interface or from
  any Manager/WCF/UI code, so as traced it also appears to be dead code. *Evidence:* `ListAppointmentDAO.cs →
  CreateAvailability`. **VERIFIED.**
- **BUG-M06-009.** **[MEDIUM]** `ListAppointmentDAO.UpdateAvailability` has no overlap protection at all — not even a silent
  one. A staff user dragging an existing v2 block to a new time can create two overlapping "available" blocks for
  the same person unconditionally; the create path at least attempts (silently) to block this, the edit path
  doesn't try. *Evidence:* `ListAppointmentDAO.cs → UpdateAvailability`. **VERIFIED.**

---

## M07 — Workshops

### Baseline
- **BUG-M07-001.** **[MEDIUM]** Two unconnected implementations of the same feature (modern WCF "Path A"; raw-SQL
  `user/workshop2` "Path B") read/write the same tables without ever calling each other. *Evidence:* module file.
  **VERIFIED.**
- **BUG-M07-002.** **[HIGH]** No server-side capacity enforcement anywhere, in either path — a genuine race condition on a
  faithfully-stored `MaxAttendeeCount`. *Evidence:* `WorkshopAppointmentDAO`; `user_workshop2_workshopbook.cs`.
  **VERIFIED.**
- **BUG-M07-003.** **[LOW]** Dead SQL-constant fields declared in the DAO's query-storage class are never referenced (confirmed
  exactly — zero references anywhere, including in the DAO itself). Of the 10 dead constants, 6 have a DAO method
  with an exact, verbatim-duplicate inline copy of the same SQL text (not "slightly different" — identical down to
  whitespace and inline comments); the other 4 have no DAO counterpart of any kind. *Evidence:*
  `QueryStorageWorkshopAppointments.cs`. **VERIFIED (corrected).**
- **BUG-M07-004.** **[LOW]** Several schema-level features are fully dead at the application layer
  (`availableForOnlineBooking`/`waitingListMaxUsers` selected but never mapped; `WorkshopFeesPaid`,
  `Workshops_purpose`/`_target` confirmed 0 rows). *Evidence:* module file. **VERIFIED.**
- **BUG-M07-005.** **[MEDIUM]** Settings-namespace confusion: "allow self-registration" is checked under two unrelated setting
  keys on different pages, with no warning if they disagree. *Evidence:* module file. **VERIFIED.**
- **BUG-M07-006.** **[LOW]** A workshop definition is hard-capped at exactly 3 facilitators by schema design (3 discrete
  columns, not a join table). *Evidence:* module file. **VERIFIED.**
- **BUG-M07-007.** **[MEDIUM]** Student bookings through the live portal bypass the appointment change-audit trail entirely —
  the raw `INSERT` never calls `AppointmentLogManager`, unlike every other attendee-add path. *Evidence:*
  `user_workshop2_workshopbook.cs`. **VERIFIED.**
- **BUG-M07-008.** **[MEDIUM]** Three facilitator-facing pages are fully implemented but 100% unreachable due to an
  unconditional redirect as the first line of `Page_Load`. *Evidence:* `user_workshop2_workshopattendance.cs` and
  siblings. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M07-009.** **[MEDIUM]** The raw-SQL student booking `INSERT` retrieves the new row via `@@identity`, and its own
  `WHERE NOT EXISTS` idempotency guard makes the *wrong* case the common one: when a student who's already booked
  re-submits (double-click, back-and-resubmit), the `INSERT` legitimately inserts zero rows, so `@@identity`
  holds a stray value from the pooled connection's last unrelated statement — the booking confirmation email is
  unaffected (built from method parameters), but the post-booking redirect can point at an unrelated appointment.
  *Evidence:* `user_workshop2_workshopbook.cs → btn_submit_Click`. **VERIFIED** for the `@@identity` defect;
  **UNVERIFIED** how often the stray-row case (vs. harmless no-rows) actually fires.
- **BUG-M07-010.** **[LOW]** The workshop listing query's `isavailable` column is arithmetically inverted relative to its
  own name and to the correctly-computed `AvailableSpots` column right next to it in the same `SELECT` —
  `isavailable='1'` only when the session is *already over* capacity. Not read anywhere in the traced C#; if bound
  in the `.aspx` markup (outside this decompile) it would show full sessions as available and open ones as not.
  *Evidence:* `user_workshop2_workshops.cs → RadGrid1_NeedDataSource`. **VERIFIED** for the SQL logic;
  **UNVERIFIED** whether it's consumed anywhere.

---

## M08 — Test/exam booking and proctoring

### Baseline
- **BUG-M08-001.** **[HIGH]** The staff test-booking grid's read methods hard-code stored procedures that no longer exist in
  the live database — a confirmed live production bug. *Evidence:* `TestExamBookingViewDAO.cs`; live DB object
  inventory. **VERIFIED.**
- **BUG-M08-002.** **[MEDIUM]** Two to three complete, independently-maintained copies of the auto-booking algorithm exist
  side by side, switched by one boolean setting. *Evidence:* `Booker.cs`, `AutoBooker2Manager.cs`,
  `ClockWorkWebAPI/TestBooking/Booker.cs`. **VERIFIED.**
- **BUG-M08-003.** **[MEDIUM]** Four extra-time percentage methods are mathematically equivalent but computed from
  differently-scaled raw input — a common source of institution mis-configuration. *Evidence:*
  `AutoBooker2Manager.CalculateExtraTimeAdditionalMinutes`. **VERIFIED.**
- **BUG-M08-004.** **[LOW]** The 5-minute start-time rounding ceiling is hard-coded inline, not configurable per
  institution. *Evidence:* `AutoBooker2Manager.RoundDuration`. **VERIFIED.**
- **BUG-M08-005.** **[LOW]** `eInstructorAcknowledgedCode`/`eClassTestType`'s numeric values are raw ASCII character codes
  rather than conventional enum values. *Evidence:* module file. **VERIFIED.**
- **BUG-M08-006.** **[LOW]** Over 150 near-duplicate settings mirror each other key-for-key across `TESTBOOKING_*`/
  `EXAMBOOKING_*` namespaces. *Evidence:* module file. **VERIFIED.**
- **BUG-M08-007.** **[MEDIUM]** Custom-SQL eligibility checks and `CustomTestBookingRulesClass` hooks let an institution inject
  arbitrary executable logic via a setting value — the same extensibility-as-attack-surface family as M18.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M08-008.** **[HIGH]** No access-control/permission check was found inside any of this module's WCF service managers.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M08-009.** **[LOW]** A scaffolded password-reset-by-token mechanism for instructors was never finished — the token
  is read and discarded. *Evidence:* `UserInstructor.token`/`tokenexpiry`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M08-010.** **[HIGH]** No conflict re-validation between Booker2's search and the actual commit — room double-booking.
  See Most Severe #4.

---

## M09 — Reminders, notifications and alerts

### Baseline
- **BUG-M09-001.** **[MEDIUM]** Four fully-built modern stacks (`AlertTrigger`, `AppointmentsReminder`, `DropBox`/`IMessaging`,
  `Tasks`) each have no confirmed UI caller; two carry small real historical data, two show zero evidence of ever
  running. *Evidence:* module file. **VERIFIED.**
- **BUG-M09-002.** **[HIGH]** `IMessaging` has no server implementation anywhere — see Most Severe #14.
- **BUG-M09-003.** **[MEDIUM]** Reminders can never be marked "notified" — the one procedure that could set it doesn't exist
  live. *Evidence:* `sp_ChangeAppointmentsReminderStatus`. **VERIFIED.**
- **BUG-M09-004.** **[MEDIUM]** The `Notifications` dashboard card silently fails every page load — `CardLoaderNotifications`
  doesn't exist. *Evidence:* `CardManager.LoadLoggedInUsersCardsAsync`. **VERIFIED.**
- **BUG-M09-005.** **[LOW]** A group-inclusion list is fully wired (query + cache) but never actually consulted by
  `IsAppointmentsReminderEnable()`. *Evidence:* module file. **VERIFIED.**
- **BUG-M09-006.** **[LOW]** Copy-paste bug: the same message is shown for two different accommodation-expiry states.
  *Evidence:* `AlertTriggerFunctionExpiredAccommodations`. **VERIFIED.**
- **BUG-M09-007.** **[LOW]** Inconsistent soft/hard delete within one feature: `Tasks.DeleteTask` is a soft flag,
  `TaskGroups.DeleteTaskGroup` is a real `DELETE` with no orphan handling. *Evidence:* module file. **VERIFIED.**
- **BUG-M09-008.** **[LOW]** Inconsistent filtering between sibling queries: `LoadTasks` excludes removed items,
  `LoadCompletedTasks` doesn't. *Evidence:* `TaskDAO.cs`. **VERIFIED.**
- **BUG-M09-009.** **[LOW]** `Communications` is confirmed absent from the live database, not just unreferenced in code —
  designed, never provisioned. *Evidence:* module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M09-010.** **[HIGH]** `IMessaging`'s zero-server-implementation status confirmed with certainty: the only two
  implementing classes in the whole decompile are client-side WCF duplex proxies. *Evidence:* repo-wide search.
  **VERIFIED.**
- **BUG-M09-011.** **[LOW]** Exact crash citation for the "reminder can never be marked notified" finding:
  `ChangeAppointmentsReminderNotificationStatus` has no try/catch and would propagate an unhandled SQL exception
  the instant it's called (the sibling `AddAppointmentReminder` correctly uses `SCOPE_IDENTITY()`). *Evidence:*
  `AppointmentsReminderDAO.cs`. **VERIFIED.**
- **BUG-M09-012.** **[LOW]** `AlertTriggerManager.GetAlertTriggersForCurrentUser` caches the *unsorted* rule list — sorting
  happens after the cache write, so every cache-hit (every call after the first) returns rules in the wrong
  order. Downstream grouping-by-type logic assumes sorted input, so cached reads can split one user's same-type
  rules into multiple non-contiguous groups: more, smaller DB round-trips and a result shape nothing downstream
  expects (though no alert is actually dropped). *Evidence:* `AlertTriggerManager.cs`. **VERIFIED.**
- **BUG-M09-013.** **[LOW]** `AlertTriggerDAO`'s two public methods execute broken/empty SQL text
  (`"SELECT DISTINCT controlid FROM "` with no table name; a literal empty string) and have zero callers anywhere
  — a second, independent dead stack nested inside the already-mostly-dead `AlertTrigger` domain; even if the
  module's "no caller" problem were fixed, this specific DAO doesn't work. *Evidence:* `AlertTriggerDAO.cs`.
  **VERIFIED.**
- **BUG-M09-014.** **[LOW]** `MessagingDropBoxManager.Save` reads the notification-email-active setting and then does
  nothing with it in either branch — the `if` block is empty with no `else`. No email is ever sent regardless of
  the setting, inside the real (non-`IMessaging`) persistence layer that *does* work. *Evidence:*
  `MessagingDropBoxManager.cs → Save`. **VERIFIED.**
- **BUG-M09-015.** **[MEDIUM]** `DropBox_IM_DAO.Save` dereferences two user-lookup results with no null-check — a typo'd
  username or a since-deleted membership record would throw an unhandled `NullReferenceException` instead of a
  graceful error. Traced one hop further into `UserDAO.GetUser(string)`: it explicitly `return null;`s whenever no
  row matches the given username — a deterministic code-level fact, not a live-data maybe. *Evidence:*
  `DropBox_IM_DAO.cs → Save`; `UserDAO.cs → GetUser(string)`. **VERIFIED.**
- **BUG-M09-016.** **[MEDIUM]** `TaskDAO.UpdateTask`'s "no notes at all" cleanup branch references a SQL parameter (`@ids`)
  copy-pasted from a different statement but never supplies it — would throw "must declare the scalar variable"
  if ever hit. The parallel Clients-handling branch doesn't have this bug, confirming it's an isolated slip.
  *Evidence:* `TaskDAO.cs → UpdateTask`. **VERIFIED.**
- **BUG-M09-017.** **[LOW]** `TaskDAO.GetTasksFromReader` joins Notes and Clients independently with no correlation,
  producing an N×M cross-product whenever one task has 2+ notes **and** 2+ clients — each note duplicated once
  per client and vice versa. Live data (3 notes, 2 clients across 41 tasks total) plausibly means this hasn't yet
  visibly corrupted a result set, but it's reproducible the moment such a task exists. *Evidence:* `TaskDAO.cs →
  GetTasksFromReader`. **VERIFIED.**

---

## M10 — Calendar sync

### Baseline
- **BUG-M10-001.** **[HIGH]** TLS certificate validation is unconditionally disabled for all Exchange EWS calls. *Evidence:*
  `SyncOperationContextAdapter.cs`. **VERIFIED.**
- **BUG-M10-002.** **[HIGH]** A failed delegate-permission check silently becomes full read+write, not just read. *Evidence:*
  module file. **VERIFIED.**
- **BUG-M10-003.** **[MEDIUM]** No discoverable trigger exists for the whole feature — sync-frequency settings are defined and
  parsed but never consulted by any scheduler. *Evidence:* module file. **VERIFIED.**
- **BUG-M10-004.** **[MEDIUM]** Every per-row exception in the fast-sync/backfill loops is silently swallowed with no logging.
  *Evidence:* `_DoFastSync`, `FillUniqueId2FieldInDatabase`. **VERIFIED** (refined below).
- **BUG-M10-005.** **[LOW]** The mapping table schema is permanently "Outlook"-flavoured even when used for Google mappings.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M10-006.** **[LOW]** The Google p12 key passphrase is hardcoded (`"notasecret"` — Google's own published default).
  *Evidence:* module file. **VERIFIED.**
- **BUG-M10-007.** **[LOW]** A dead duplicate enum/entity pair (`SyncAppointmentChange`/`eSyncAppointmentChangeType`)
  duplicates the live `FastSync.*` trio with zero references. *Evidence:* module file. **VERIFIED.**
- **BUG-M10-008.** **[LOW]** The entire `GoogleSync` entity domain (`eEventEntryVisibility`) is dead — defined, never
  referenced. *Evidence:* module file. **VERIFIED.**
- **BUG-M10-009.** **[LOW]** A vestigial unused local SQL variable (`@rm bit`) is declared/set and never used in the same
  statement. *Evidence:* `ClockWorkSyncDAO.UpdateSyncAttendees`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M10-010.** **[MEDIUM]** The Exchange connection object is a permanent process-static singleton — an admin's credential,
  URL, or autodiscover change takes effect only after an app-pool restart; the setting layer re-reads fresh values
  every time, but the cached `ExchangeService` object built from the old ones is never rebuilt. *Evidence:*
  `SyncOperationContextAdapter.cs → GetExchangeService`. **VERIFIED.**
- **BUG-M10-011.** **[MEDIUM]** `AppointmentSyncMappingDAO.CreateMapping`'s second insert (into the GlobalAppointmentId lookup
  table) has no existence guard at all, unconditionally running every call — this plausibly explains the module's
  own previously-unexplained 1,962-row surplus in that table versus the primary mapping table in live production
  data. *Evidence:* `AppointmentSyncMappingDAO.cs → CreateMapping`. **VERIFIED**, with corroborating live-data
  evidence.
- **BUG-M10-012.** **[MEDIUM]** `UpdateMappingExternalChange`'s "backfill `UniqueId2` once known" guard uses inverted boolean
  logic (`IS NOT NULL OR <> ''` instead of `IS NULL OR = ''`), permanently blocking the backfill for any mapping
  created with an empty (not null) `UniqueId2` — exactly what `CreateMapping` writes for new external
  appointments. A sibling query in the same file uses the correct form, confirming this is an isolated
  copy-paste slip. This plausibly explains why a separate one-time backfill job had to exist at all. *Evidence:*
  `AppointmentSyncMappingDAO.cs → UpdateMappingExternalChange`. **VERIFIED.**
- **BUG-M10-013.** **[MEDIUM]** The duplicate-creation guard exists only for the external→ClockWork create direction
  (`ClockWorkSyncAppointmentManager.CreateClockWorkSyncAppointment`'s fresh `LoadMappingByExternalId` re-check), not
  the reverse — `CalendarSyncManager.ExecuteSyncActions`'s `CreateExternalAppointment` case (the actual
  ClockWork→external direction) has no re-check immediately before creating, unlike its sibling. Two overlapping
  sync runs could both create an external counterpart for the same appointment. *Evidence:*
  `ClockWorkSyncAppointmentManager.cs`;
  `CalendarSyncManager.cs → ExecuteSyncActions`. **VERIFIED.**
- **BUG-M10-014.** **[LOW]** The Google p12 private key is loaded with `X509KeyStorageFlags.Exportable` — a minor additional
  exposure (key material can be pulled back out of memory) if an attacker gets any code-execution foothold in the
  process; low severity since the passphrase is public anyway. *Evidence:* `CalendarServiceAdapter.cs →
  CreateGoogleCalendarService`. **UNVERIFIED** real-world impact.
- **BUG-M10-015.** **[MEDIUM]** Exactly five completely empty (no logging) `catch` blocks exist in `CalendarSyncManager.cs`,
  all for license/seat-count notification emails plus the per-sync-user loop — narrower than "all of fast sync
  swallows errors." The per-user swallow also means a failing user's sync cursor token is never advanced, so a
  persistent (non-transient) cause repeats forever with only the simple absence of that user's log lines as a
  signal. *Evidence:* `CalendarSyncManager.cs` (five specific catch blocks cited by line). **VERIFIED.**

---

## M11 — Courses, terms and registrations

### Baseline
- **BUG-M11-001.** **[CRITICAL]** Live authorization regression: `dbo.InstructorAllowed`'s bitmask check was commented out in a
  2026-10-08 schema change — every instructor now passes every permission type regardless of configured access.
  *Evidence:* live function definition. **VERIFIED** (reframed below with vendor-origin evidence).
- **BUG-M11-002.** **[LOW]** `Department` is fully-built dead code, confirmed dead at the data layer too (0 rows, zero
  callers, zero WCF contract). *Evidence:* module file. **VERIFIED.**
- **BUG-M11-003.** **[LOW]** `IDepartmentDAO.GetDepartments()` is a bare unimplemented stub. *Evidence:* module file.
  **VERIFIED.**
- **BUG-M11-004.** **[LOW]** `CourseRegistrationStatus` is a second dead lookup entity with no matching live table either.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M11-005.** **[LOW]** Alternate-contact `isactive` is write-only — every `SELECT` includes it, the reader never maps
  it. *Evidence:* module file. **VERIFIED.**
- **BUG-M11-006.** **[LOW]** `Term`/`Duration` are un-normalized free text duplicated across ~151,000 course rows instead of
  an FK. *Evidence:* module file. **VERIFIED.**
- **BUG-M11-007.** **[LOW]** Near-identical ~40-line SQL text is copy-pasted six-plus times across two query-storage
  classes — confirmed in Part 3 to appear verbatim in 6 separate methods in `CourseRegistrationDAO.cs` alone.
  *Evidence:* direct comparison. **VERIFIED.**
- **BUG-M11-008.** **[HIGH]** No permission/authorization check exists at the service-manager layer for any operation in
  this module. *Evidence:* `CourseRegistrationServiceManager`, `LookupCourseServiceManager`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M11-009.** **[HIGH]** `AcademicTermManager.GetAcademicTerm` cannot resolve a year-wrapping term — see Most Severe #8.
- **BUG-M11-010.** **[HIGH]** `CourseRegistrationDAO.LoadStudentsCoursesBatch` always throws with a confirmed live caller —
  see Most Severe #9.
- **BUG-M11-011.** **[HIGH]** `ExamFileManager`'s instructor/alt-contact exam-file-view permission check
  (`IsInstructorOrAltContactAllowedToViewExamFiles`) does not call `InstructorAllowed`/`AltContactAllowed` at
  all — it only checks plain list membership on the course, with no `ePermissionForCourse` bit check for either
  role. This corrects the existing module doc's claim that `AltContactAllowed` is called here (likely a
  mischaracterization from the superficially similar method name) and reveals a broader, pre-existing gap than
  the 2026-10-08 regression: alt-contact exam-file visibility may never have been permission-gated at all.
  *Evidence:* `ExamFileManager.cs → IsInstructorOrAltContactAllowedToViewExamFiles`. **VERIFIED.**
- **BUG-M11-012.** **[HIGH]** The vendor's own shipped self-update script already contains the disabled `InstructorAllowed`
  check — see Most Severe #15.
- **BUG-M11-013.** **[LOW]** A third, unused query (`QS_ALLOWED_LUCIDS_BY_INSTRUCTOR_OR_ALTCONTACT`) has its own, more
  severe permission gap — the instructor half of its `UNION ALL` has no bitmask check at all, and only queries
  the secondary-instructor table, omitting primary instructors — but has zero callers anywhere, so zero live
  impact today. *Evidence:* `QueryStorageInstructor.cs`. **VERIFIED**, dead code.
- **BUG-M11-014.** **[MEDIUM]** Promoting a secondary instructor to primary when the primary is removed picks an arbitrary,
  unordered row (`SELECT TOP 1` with no `ORDER BY`) — which instructor gets promoted can silently vary between
  otherwise-identical runs on different days. Weaker than the already-documented `vInstructorPrimaryList`
  fallback, which is at least deterministic. *Evidence:* `QueryStorageInstructor.cs → QD_INSTRUCTOR_ASSIGNMENT`.
  **VERIFIED.**

---

## M12 — Instructor portal

### Baseline
- **BUG-M12-001.** **[LOW]** An entire planned control-library project (11 classes) is byte-identical unbuilt VS scaffold,
  abandoned in favour of rebuilding the same screens directly as WebForms pages. *Evidence:*
  `Common.UI.Web.Instructors.Controls`. **VERIFIED.**
- **BUG-M12-002.** **[MEDIUM]** The self-service password-change screen writes to a column the active auth path appears not to
  read. *Evidence:* `userinstructor.password`. **VERIFIED.**
- **BUG-M12-003.** **[MEDIUM]** The "has the date/time changed" check for a second notification email is computed client-side
  from page-load hidden fields, not by comparing against the database at submit time. *Evidence:* module file
  (refined below). **VERIFIED.**
- **BUG-M12-004.** **[LOW]** A scaffolded password-reset-by-token mechanism was never finished — the token is read and
  discarded. *Evidence:* `UserInstructor.token`/`tokenexpiry`. **VERIFIED.**
- **BUG-M12-005.** **[LOW]** The alternate-contact delegate feature and the plain multi-instructor feature are structurally
  identical but have wildly different real-world adoption (35,466 rows vs. 0). *Evidence:* module file.
  **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M12-006.** **[MEDIUM]** The "date/time changed" check compares two plain, unsigned ASP.NET `HiddenField` controls (not
  ViewState-MAC-protected) rather than a fresh database read. Concretely, a user with browser dev tools could edit
  the posted hidden-field value before submitting to suppress the "test rescheduled" email even when a real
  reschedule occurred, or fabricate a spurious one. *Evidence:* `user_instructor_ExamUpload.cs`. **VERIFIED.**

---

## M13 — Service providers (notetakers, tutors, interpreters)

### Baseline
- **BUG-M13-001.** **[LOW]** Five independent, overlapping representations of "service provider" exist across three
  rewrite generations: a WinForms-era raw-ADO layer, the legacy layered WCF model, the current layered WCF
  model, and two separate web-side static ADO helper classes. *Evidence:* module file. **VERIFIED (corrected:
  "five," not "five to six" — independently enumerated, no sixth found).**
- **BUG-M13-002.** **[MEDIUM]** The actual automatic provider-matching algorithm was never implemented in either generation —
  every propose/create-a-match method throws `NotImplementedException`. *Evidence:* module file. **VERIFIED.**
- **BUG-M13-003.** **[LOW]** `MergeDuplicateRequestsForTwoStudents` (current model) writes to the legacy
  `serviceproviderrequests` table instead of its own model's table — moot since the current model's table doesn't
  exist live, but a design confusion if the legacy model is kept. *Evidence:* `ServiceRequestDAO.cs →
  MergeDuplicateRequestsForTwoStudents`. **VERIFIED.**
- **BUG-M13-004.** **[LOW]** Despite extensive upload/download/soft-delete machinery, the live database shows zero lecture
  notes have ever actually been uploaded or downloaded. *Evidence:* module file. **VERIFIED.**
- **BUG-M13-005.** **[MEDIUM]** Tutor/tutee "authorized" status is a configurable-but-optional flag — if never configured,
  every member is implicitly treated as authorized. This holds for the singular `TutorManager.GetTutorStatus`
  and `StudentTuteeManager.GetTuteeStatus`. It does **not** hold for the bulk/list variant
  `TutorManager.GetTutorStatuses` (used for staff list screens), which inverts the polarity on the exact same
  unconfigured case — it returns `TutorNotActive` for every tutor instead of implicitly active. A genuine
  code-level contradiction between two sibling methods, not just a documentation gap: a staff list screen built
  on `GetTutorStatuses` would show every tutor inactive at an institution that never configured the flag, while
  a single-tutor lookup via `GetTutorStatus` would show the same tutor as active. *Evidence:* module file.
  **VERIFIED (corrected).**
- **BUG-M13-006.** **[LOW]** Interpreter/captioning services were planned from the earliest schema but never built.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M13-007.** **[MEDIUM]** Within Notetaking, the same data is fetched via at least four independent raw-SQL/contract
  paths that could silently drift out of sync. *Evidence:* module file. **VERIFIED.**
- **BUG-M13-008.** **[LOW]** `serviceproviderrequestshistory` exists live with no DAO reference found in the original
  pass — resolved by this pass, see BUG-M13-016 (`NotetakingDAO.CancelNotetakerAssignment` is the actual writer;
  BUG-M13-014 is an unrelated finding about a different method). *Evidence:* module file. **(corrected
  cross-reference: BUG-M13-016, not BUG-M13-014.)**
- **BUG-M13-009.** **[MEDIUM]** `sp_Tutoring_TutorSearch` and `sp_Tutoring_AllTutors` test "is this tutor authorized"
  differently at the SQL level. *Evidence:* module file. **VERIFIED.**
- **BUG-M13-010.** **[LOW]** Lecture notes have their own bespoke soft-delete mechanism, duplicating rather than reusing the
  system-wide `MarkedForDeletion` engine. *Evidence:* module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M13-011.** **[MEDIUM]** `NotetakingDAO.LoadMatchingNotetakersWithLectureNoteUploadsByCourse` never calls `.Read()` on
  its reader and discards its result on every path — corrects the module doc's "fully implemented" framing.
  Any caller gets an exception or always `null`, never actual matches. *Evidence:* `NotetakingDAO.cs`.
  **VERIFIED.**
- **BUG-M13-012.** **[MEDIUM]** `AssignNotetaker` only emails the notetaker on the *first* student assigned to a given
  notetaker+course — later students assigned to the same notetaker for the same course get no notification sent
  at all, though the assignment itself succeeds. *Evidence:* `NotetakingDAO.cs → AssignNotetaker`;
  `user_NotetakingStudents_ChooseNotetaker.cs`. **VERIFIED.**
- **BUG-M13-013.** **[LOW]** `NotetakingManager.CreateNotetakerAccount` throws an unhandled `NullReferenceException` for a
  null `Provider` (unconditionally) or a null `Provider.Person` (whenever `Provider.UserName` is also null/empty,
  true by default) instead of its own documented graceful-reject path — a separate validation line runs regardless
  of which earlier branch fired. Backs a WCF-exposed operation. The one UI caller found (the notetaker-signup
  wizard) already avoids this via its own required-field validators and UserName-defaulting logic, so the real
  exposure is a caller invoking the WCF operation (or its REST mirror) directly, bypassing that UI. *Evidence:*
  `NotetakingManager.cs → CreateNotetakerAccount`; `user_NotetakingNotetakers_NotetakerAppNew.cs`. **VERIFIED** for
  the defect and that the one known UI caller avoids it; **UNVERIFIED** for any caller that invokes the WCF/REST
  operation directly.
- **BUG-M13-014.** **[MEDIUM]** `CreateOrRetrieveSpAppIdForCourses` uses `@@identity` instead of `SCOPE_IDENTITY()` and
  hardcodes `whoentered=1` for every application regardless of who the actual actor is — every
  `serviceproviderapplications` row is permanently mis-attributed, and the id-return is one schema change away
  from silently returning the wrong row. This is the one call site inside the confirmed-live
  "register interest in additional courses" flow. *Evidence:* `NotetakingDAO.cs →
  CreateOrRetrieveSpAppIdForCourses`. **VERIFIED.**
- **BUG-M13-015.** **[LOW]** `RegisterNotetakerInCourse` is a second, previously-undocumented "register for a course"
  method with multiple independent defects (a literal `TODO!!!` token in its SQL, unbound parameters, a wrong
  table name, and an unconditional downstream `NotImplementedException`) — confirmed zero callers anywhere, so
  dormant, not live-biting. *Evidence:* `NotetakingDAO.cs → RegisterNotetakerInCourse`. **VERIFIED.**
- **BUG-M13-016.** **[LOW]** `CancelNotetakerAssignment` is the actual writer of `serviceproviderrequestshistory` (resolving
  BUG-M13-008/the open question), but runs its archive-then-clear sequence as one untransacted multi-statement
  batch — an interruption between steps could leave the two tables inconsistent. *Evidence:* `NotetakingDAO.cs →
  CancelNotetakerAssignment`. **VERIFIED** the write path; **UNVERIFIED** whether the missing transaction has ever
  actually caused an inconsistency (table has 0 live rows).
- **BUG-M13-017.** **[LOW]** `AssignNotetaker`'s overwrite of an existing assignment is not archived to
  `serviceproviderrequestshistory`, unlike the cancel path — a reassignment leaves no trace of the prior
  assignment. *Evidence:* `NotetakingDAO.cs → AssignNotetaker`. **VERIFIED**, minor severity.
- **BUG-M13-018.** **[LOW]** `NotetakingDAO.CreateNotetakerAccount` logs the normal "already registered" outcome as an
  `Error`-level log entry, identical to a genuine failure — obscures real failures in the same log.
  *Evidence:* `NotetakingDAO.cs → CreateNotetakerAccount`. **VERIFIED**, observability-only.

---

## M14 — Alternative format and inventory

### Baseline
- **BUG-M14-001.** **[HIGH]** The Alt-Format student portal's 4th-of-4 authorization gate ("licensed") is hardcoded
  `return true` — a permanent no-op. *Evidence:* `AlternateFormatLicenseRequiredAttribute`. **VERIFIED.**
- **BUG-M14-002.** **[MEDIUM]** No overlap/double-booking check on equipment loans/reservations — refined below, the
  row-creation itself *is* transactional. *Evidence:* module file (refined by BUG-M14-012). **VERIFIED.**
- **BUG-M14-003.** **[LOW]** The entire staff half of Alt-Format and all of Inventory (both roles) have zero UI callers
  found anywhere — the largest instance of the "built but bypassed" pattern in the project. *Evidence:* module
  file. **VERIFIED.**
- **BUG-M14-004.** **[MEDIUM]** Permission checks are inconsistent across Inventory write operations — only `DeleteProduct`
  enforces `IsInventoryAdmin`. *Evidence:* `InventoryProductManager.cs`. **VERIFIED.**
- **BUG-M14-005.** **[LOW]** Two stored procedures headed `-- DEPRECATED!!!` in the database itself are still live next to
  their "2" replacements and were never dropped. *Evidence:* module file. **VERIFIED.**
- **BUG-M14-006.** **[MEDIUM]** Catalog search silently truncates results at `TOP(100)` with no count returned and no paging.
  *Evidence:* `MediaContentDAO.cs` (confirmed at the C# layer too, see BUG-M14-016). **VERIFIED.**
- **BUG-M14-007.** **[LOW]** Two different legacy setting-key prefixes cover the same sub-domain across at least three
  rounds of settings evolution. *Evidence:* module file. **VERIFIED.**
- **BUG-M14-008.** **[MEDIUM]** Proof-of-purchase/catalog-creation failures fail silently — the request line is simply never
  persisted, with only a log line. *Evidence:* `CreateStudentMediaRequest`. **VERIFIED.**
- **BUG-M14-009.** **[LOW]** Inventory category membership is matched by string, not FK — renaming a category requires a
  cascading string update across every product row. *Evidence:* module file. **VERIFIED.**
- **BUG-M14-010.** **[LOW]** Two near-duplicate "returned loan" shapes exist for the same conceptual closed-loan record.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M14-011.** **[LOW]** The live schema has drifted from the C#/SQL-only prediction in both directions (some referenced
  tables don't exist live; some live tables weren't named in the earlier pass). *Evidence:* module file.
  **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M14-012.** **[MEDIUM]** `MakeLoan`/`MakeReservation` ARE transactionally safe for the rows they write (refining, not
  repeating, BUG-M14-002) — but neither checks for an existing overlapping active loan/reservation on the same
  product *before* inserting, and no unique constraint backs this up either. Two concurrent calls for the same
  product can both commit, leaving one physical item double-booked. *Evidence:* `InventoryLoanDAO.cs → MakeLoan`;
  `InventoryReservationDAO.cs → MakeReservation`. **VERIFIED.**
- **BUG-M14-013.** **[LOW]** `MakeLoan`'s post-commit audit-snapshot loop silently skips a product with no log if its record
  can't be re-read immediately after being inserted — that loan gets no audit snapshot and never shows up in
  point-of-contact history, with zero error surfaced anywhere. The product being re-read is backed by a live FK
  (`FK_InventoryV2_ActiveLoan_InventoryV2_Product`), so it must already have existed for the loan insert to succeed
  at all — the lookup can only fail if the product is deleted/altered in the narrow window between the loan
  transaction's commit and this read, which is why real-world frequency is low but not zero. *Evidence:*
  `InventoryLoanDAO.cs → MakeLoan`; `InventoryLoanManager.cs`. **UNVERIFIED** real-world frequency; code-level gap
  confirmed.
- **BUG-M14-014.** **[LOW]** Inventory's point-of-contact creation uses the same unawaited, unobserved `Task.Run`
  fire-and-forget pattern already flagged for M04's audit log — if the call throws, the loan/return itself has
  already committed but the contact-history entry silently never gets created. *Evidence:*
  `InventoryLoanManager.cs → MakeLoan, ReturnLoan`. **VERIFIED.**
- **BUG-M14-015.** **[LOW]** `GoogleBookSearchProvider`'s constructor is `this.OpContext = this.OpContext;` — a
  self-assignment typo that discards the real `opContext` parameter; `OpContext` is always `null` on every
  instance. No current method in the class reads it back, so there's no observed effect today, but it would
  resurface silently the moment any tenant-aware/request-scoped behavior is added. The sibling
  `SchoolBookSearchProvider` does this correctly and actually uses the value. *Evidence:*
  `GoogleBookSearchProvider.cs`. **VERIFIED.**
- **BUG-M14-016.** **[MEDIUM]** Confirmed the `TOP(100)` catalog-search truncation is invisible at every C# layer above the
  stored procedure — no row-count check, no truncation flag, no paging parameters sent. *Evidence:*
  `MediaContentDAO.cs`. **VERIFIED**, refines BUG-M14-006.

---

## M15 — Veterans

### Baseline
- **BUG-M15-001.** **[LOW]** An entire fuller, architecturally cleaner "Model B" (`Vets`) was built and never wired up —
  its tables are confirmed absent from the live database entirely. *Evidence:* module file. **VERIFIED.**
- **BUG-M15-002.** **[HIGH]** Approval/denial is detected by a free-text match in two independent places — refined below;
  the module doc calls it a "prefix" match, the actual code is more permissive. *Evidence:* module file (refined
  by BUG-M15-006). **VERIFIED.**
- **BUG-M15-003.** **[LOW]** The live wizard's step-unlock logic has no persisted audit trail — everything is recomputed
  from current data with no record of who set a status or when. *Evidence:* `CtrlTaskCheckList`. **VERIFIED.**
- **BUG-M15-004.** **[LOW]** Three different mechanisms exist for "locate which Dynamic Forms control is this" within a
  handful of live pages. *Evidence:* module file. **VERIFIED.**
- **BUG-M15-005.** **[LOW]** `agreement.aspx`'s "mark package for review" write bypasses the normal save manager entirely,
  running a hand-built upsert directly against `datetimeinfopm` from the code-behind. *Evidence:* module file.
  **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M15-006.** **[HIGH]** `VeteranClientManager.CounselorResult`/`AdministratorResult` use a true substring-anywhere
  match (`IndexOf`), not a prefix match as previously described — a status option named "Not Approved",
  "Disapproved", or "Previously Approved, Now Under Review" would report as **approved**, since nothing
  constrains how staff word a status drop-list option. *Evidence:* `VeteranClientManager.cs → CounselorResult,
  AdministratorResult`. **VERIFIED** — this is exactly the "not approved contains approved" scenario this pass
  was asked to check for.
- **BUG-M15-007.** **[MEDIUM]** The sibling change-in-benefit status check (`VeteranDAO.GetStatus`) correctly uses `StartsWith`
  (safer than BUG-M15-006), but has a different bug: any non-blank status text that doesn't literally start with
  "approved" collapses to **Denied** — a genuinely "Pending"/"In Review" status, entered as real text, is
  unreachable; only a completely empty value ever shows as Pending. *Evidence:* `VeteranDAO.cs → GetStatus`.
  **VERIFIED.**

---

## M16 — Forms, surveys and workflows

### Baseline
- **BUG-M16-001.** **[LOW]** Two fully-built, zero-caller feature surfaces: Custom Forms' authoring CRUD and the entire
  Workflows engine. *Evidence:* module file. **VERIFIED.**
- **BUG-M16-002.** **[LOW]** Public self-service submission pages bypass their own application's layering with raw inline
  `INSERT` SQL — refined below: this is a layering bypass, not an injection vulnerability (the `INSERT` is fully
  parameterized via a `DbParameter[]` array). *Evidence:* module file (refined by BUG-M16-007, not BUG-M16-008 —
  BUG-M16-008 is the unrelated "can only be filled in once" double-submission gap). **VERIFIED (corrected
  cross-reference).**
- **BUG-M16-003.** **[LOW]** Three different mechanisms exist for "a student fills in a configurable form," with no shared
  validation/status-transition model. *Evidence:* module file. **VERIFIED.**
- **BUG-M16-004.** **[LOW]** Status fields have no enforced transitions — staff can jump a submission to any status from
  any other. *Evidence:* module file. **VERIFIED.**
- **BUG-M16-005.** **[LOW]** `eCustomDataPurposeCode` hard-codes three Vets-specific values into a supposedly generic enum.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M16-006.** **[MEDIUM]** PerStudent dynamic-form edit history is split across three uncoordinated archive-table
  generations, and the one confirmed reporting view reads the stale(r) one. *Evidence:* module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M16-007.** **[LOW]** *(Non-finding, correction.)* The anonymous-facing Online Form/Survey submission `INSERT` is
  fully parameterized — directly checked for injection risk as the highest-value target in this group, and there
  isn't one. The "raw SQL" framing is accurate about architecture (bypasses the Manager layer), not about
  security. *Evidence:* `Form.cs → btn_submit_Click`; `survey.cs → btn_submit_Click`. **VERIFIED.**
- **BUG-M16-008.** **[MEDIUM]** "Can only be filled in once" is checked only at `Page_Init` (every page *load*) and never
  re-checked at submission time — a second browser tab, a stale reloaded page, or a slow-connection back/forward
  navigation lets a "once only" form be submitted twice, silently violating the rule staff configured it to
  enforce. Confirmed in both Online Forms and Surveys. *Evidence:* `Form.cs`, `survey.cs`. **VERIFIED.**
- **BUG-M16-009.** **[MEDIUM]** The submission header row and its field-value data are written as two separate, non-
  transactional operations — a failure saving field data leaves an orphaned, field-incomplete header row visible
  to staff triage, while the student never reaches the thank-you page and has no way to know their submission
  "worked." *Evidence:* `Form.cs`, `survey.cs`. **VERIFIED.**
- **BUG-M16-010.** **[LOW]** Definitively resolves the module's own open question: every DAO method querying the `per*data`
  table family already uses the live "2"-suffixed names — an exhaustive whole-codebase grep found zero bare
  (non-"2") references to any of the five previously-uncertain table names. No DAO method would throw today.
  *Evidence:* `DynamicFieldDAO.cs → IsListItemSavedSomewhere`; repository-wide grep. **VERIFIED**, resolved
  non-issue.

---

## M17 — Documents, templates and email

### Baseline
- **BUG-M17-001.** **[MEDIUM]** A constructor silently discards every template-group-meaning's declared email-vs-document
  type. *Evidence:* `TemplateGroupMeaningAttribute`. **VERIFIED** (exact citation below).
- **BUG-M17-002.** **[MEDIUM]** The physical `emailtemplates` table has drifted from its own column names (subject stored in
  the "attachments" column; attachments XML stored in the "warning" column). *Evidence:* module file (exact
  citation below). **VERIFIED.**
- **BUG-M17-003.** **[LOW]** Two structurally identical Aspose-based merge implementations exist; one family is entirely
  dead. *Evidence:* module file. **VERIFIED.**
- **BUG-M17-004.** **[LOW]** The batch accommodation-letter-expiry feature is fully implemented against real settings/SQL
  but has no confirmed trigger of any kind. *Evidence:* `AccommodationBatchLetterEmailsManager.SendLetters`.
  **VERIFIED.**
- **BUG-M17-005.** **[LOW]** The email-history audit log is architecturally write-only — one `LogItem` method, no load/query
  counterpart, despite the data being encrypted as if meant to be retrievable. *Evidence:* module file.
  **VERIFIED.**
- **BUG-M17-006.** **[LOW]** `MailMergingManager` is a single ~7,100-line class with ~250 near-identical switch branches.
  *Evidence:* module file (spot-checked for genuine divergence, see BUG-M17-007/008). **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M17-007.** **[MEDIUM]** `COURSE_PrimaryInstructorNames` gates on `.Email` emptiness — the exact check its sibling
  `COURSE_PrimaryInstructorEmails` correctly uses for *its* own field — instead of `.Name`. An instructor with a
  name on file but no email silently has their name omitted from the merged letter's instructor list entirely.
  *Evidence:* `MailMergingManager.cs → TryToMailMergeCourseInfo`, case `COURSE_PrimaryInstructorNames`.
  **VERIFIED.**
- **BUG-M17-008.** **[LOW]** One branch of the accommodation-codes switch (`ACCOMMODATIONS_AccommodationsApprovedExam`) uses
  `break` instead of `return true` after correctly setting its value — unlike all four structurally identical
  sibling branches — so the method reports "I did not handle this code" despite having just handled it, triggering
  a redundant (usually harmless by luck) fallback lookup. *Evidence:* `MailMergingManager.cs →
  TryToMailMergeBaseBulitInAccommodationRelatedCodes`. **VERIFIED** for the control-flow defect; **UNVERIFIED**
  whether it's ever visibly wrong in a generated letter.
- **BUG-M17-009.** **[MEDIUM]** `EmailDAO.ParseAuthenticationMethods`/`ParseAuthenticationOptions` check the original,
  un-split, un-trimmed string against `Enum.IsDefined` instead of the current loop token — any comma-separated
  multi-flag auth setting can never parse, and even a single value with incidental whitespace silently fails too.
  `GetMailer` then silently substitutes its own default with no warning — the only visible symptom is a generic
  SMTP auth failure that gives no hint the configured setting was ignored. *Evidence:* `EmailDAO.cs →
  ParseAuthenticationMethods, ParseAuthenticationOptions`. **VERIFIED.**
- **BUG-M17-010.** **[LOW]** `EmailDAO` mutates the process-wide static `MailBee.Global.FipsMode` on every call with no
  locking — concurrent sends with differing FIPS requirements can observe each other's setting under a
  multi-threaded WCF host. *Evidence:* `EmailDAO.cs`. **UNVERIFIED** whether this institution's deployment ever
  drives the specific concurrent-differing-settings condition that makes the race observable.
- **BUG-M17-011.** **[HIGH]** No recursion-depth or cycle guard on nested-template merges — a self-referential
  `InsertedDocumentInfo` chain recurses without bound and would `StackOverflowException` the entire
  ClockWorkServer process (uncatchable in .NET), not just fail one request. *Evidence:*
  `MailMergingDocDAO.cs → GenerateSingleOutputDocument`. **VERIFIED** for the missing guard; practical trigger
  depends on an unconfirmed self-referential template configuration.
- **BUG-M17-012.** **[LOW]** The mailing-label trailing-cell-clear loop re-indexes the table by the wrong loop variable (the
  column counter instead of the row counter) in its bound check — harmless for uniform grids, but for a label
  template with fewer rows than columns it throws (caught, logged as a warning) and silently leaves some trailing
  cells with stale leftover content instead of blanking them. *Evidence:* `MailMergingDocDAO.cs →
  GenerateOutputFileMailingLabels`. **VERIFIED.**
- **BUG-M17-013.** **[LOW]** `GenerateDocumentFromPrintCodes` has zero exception handling, unlike its two siblings in the
  same class, and dereferences a `table` variable that's `null` until a `TableStart` print-item appears — a
  malformed item ordering throws an unhandled `NullReferenceException` straight through the DAO/Manager/WCF
  boundary instead of degrading to `null` like its siblings. The only confirmed real-world caller
  (`ListAppointmentManager.GeneratePrintCode`, via the `PrintMedicalCalendar` WCF operation) always emits a
  `TableHeader`+`TableStart` pair before any row item, so it cannot currently trigger this crash — the unguarded
  method itself remains a latent risk for any other/future caller. *Evidence:* `MailMergingDocDAO.cs →
  GenerateDocumentFromPrintCodes`; `ListAppointmentManager.cs → GeneratePrintCode`. **VERIFIED** for the code and
  that the one known caller is safe; **UNVERIFIED** for any other caller.
- **BUG-M17-014.** **[MEDIUM]** `GenerateOutputFile`/`GenerateOutputFileMailingLabels` swallow every exception into a silent
  `null` return with no error detail passed to the caller — a corrupt template, a licensing error, or a bad
  merge-code value all look identical to the caller: a missing document, with the real cause visible only in
  server logs nobody but ops sees. Concretely, this cuts both ways in practice: of the two real callers in
  `MailMergingDocManager`, `MailMergeAccommodationSingleEmailWithLetterAsAttachment` null-checks the returned
  `BinaryFile` and simply skips the attachment, while its sibling `MailMergeAccommodationEmailsWithLettersAsAttachments`
  does not and would throw an unhandled `NullReferenceException` for that whole batch operation. *Evidence:*
  `MailMergingDocDAO.cs`; `Common.Core.SpireDoc/MailMergingDocManager.cs`. **VERIFIED** for the pattern and for both
  concrete caller outcomes.
- **BUG-M17-015.** **[MEDIUM]** `TemplateManager.UpdateTemplate` null-guards a *comparison* but not the *call* that follows it —
  updating only a template's title or field-mappings while correctly leaving `Group=null` (since it isn't
  changing) throws a `NullReferenceException`, because the method dereferences `Template.Group.TemplateGroupId`
  directly at the call site instead of the null-safe local it computed one line above for exactly this purpose.
  This is the exact method that transitively produces BUG-M17-002's column-drift bug. *Evidence:*
  `TemplateManager.cs → UpdateTemplate`; `TemplateDAO.cs → ReplaceTemplateEmailBehindDocument`. **VERIFIED** for
  the defect; reachability depends on the still-open "is template authoring ever called" question.
- **BUG-M17-016** **[MEDIUM]** *(found 2026-12-09 during full-coverage audit)*. `AccommodationBatchLetterEmailsManager.SendLetters`'s
  "re-send if accommodations were modified after the last letter was sent" rule never actually fires: in the
  nested condition that is supposed to implement it, **both** branches (the "not modified since last sent" branch
  and the "was modified" branch alike) set `ShouldSend = false`. Net effect: once a letter has been sent once for
  a student/course, it is never re-sent again regardless of any later accommodation modification — contradicting
  the module's own Business Rule 9 and Features CW-M17-024/025, which describe the intended design, not the
  actual runtime behavior. *Evidence:* `AccommodationBatchLetterEmailsManager.cs → SendLetters` (full 274-line
  file read). **VERIFIED.**

---

## M18 — Reports engine and extensibility

### Baseline
- **BUG-M18-001.** **[CRITICAL]** No server-side authorization on any of `IReport`'s WCF operations; "Execute C#" has no real
  sandbox. **Corrected 2026-12-09:** the operation count is **35, not 26** — independently triple-counted
  (`[OperationContract]` attribute count, `Req Request);` signature count, and manual enumeration all agree on
  35). The substantive finding (zero permission checks anywhere in `ReportServiceManager`; no real sandbox) is
  unaffected and remains fully confirmed. *Evidence:* module file. **VERIFIED** (reinforced below by
  BUG-M18-005).
- **BUG-M18-002.** **[LOW]** Two unrelated, disconnected generations of `SummaryManagement` exist with zero bridge between
  them, one shipping non-Clockwork demo data inside a production assembly. *Evidence:* module file. **VERIFIED.**
- **BUG-M18-003.** **[LOW]** `MonitoringLists` is fully shaped down to the serialization layer and then abandoned — no
  manager, DAO, service, or caller anywhere. *Evidence:* module file. **VERIFIED.**
- **BUG-M18-004.** **[MEDIUM]** Report parameters for the one web runner page travel in the URL query string, risking exposure
  in browser history/proxy/referrer logs. *Evidence:* module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M18-005.** **[HIGH]** The modern "Execute C#" compile cache is structurally dead: `CustomCodeCacheKey` overloads
  `==`/`!=` but never overrides `Equals`/`GetHashCode`, so the `Dictionary`-based cache (keyed by a brand-new
  key object on every call) can never hit — every single modern-path "Execute C#" execution recompiles from
  scratch. Compounding this, the cache dictionary itself (`ThreadSafeDictionary<S,T>`) is a bare, zero-
  synchronization `Dictionary` subclass despite its name, mutated with no locking — a real risk of a thrown
  exception or corrupted internal state under concurrent executions (119,337 recorded report executions live).
  The *legacy* "Execute C#" path's cache, by contrast, works correctly. This directly revises the module's own
  Business Rule 7, which assumed the modern cache worked. *Evidence:* `Common.DynamicCompiler/CustomCodeCacheKey.cs`,
  `CustomCompiler.cs`; `Common.DataStructure/ThreadSafeDictionary.cs`. **VERIFIED.**
- **BUG-M18-006.** **[HIGH]** `IDatabaseReportManager.ExecuteNonQuery` (and all its sibling operations) is confirmed to be a
  one-line pass-through to a separate instance of the *same* `UnivDataAccessManager` class used by M19's
  `IUnivDataAccess` — not a shared singleton (the class has no singleton/static-instance pattern anywhere; every
  consumer, this one included, constructs its own), but the identical implementation and defects. All six
  BUG-M19-001 findings apply identically to any report script that resolves this interface. *Evidence:*
  `Common.Reports.Core/DatabaseReportManager.cs`; `Common.Core.UnivDataAccess/UnivDataAccessManager.cs`. **VERIFIED.**

---

## M19 — Data sync and integration

### Baseline
- **BUG-M19-001.** **[HIGH]** `IUnivDataAccess`'s six confirmed defects — see Most Severe #6 for the full description.
  *Evidence:* `Common.Core.UnivDataAccess/UnivDataAccessManager.cs`; `Common.DAO.UnivDataAccess.Impl/UnivDataAccessDAO.cs`.
  **VERIFIED.**
- **BUG-M19-002.** **[MEDIUM]** The intake-to-account field-copy procedures pick the newest historical value by sort order but
  `UPDATE` with no row-id filter — a latent risk of overwriting more history than intended, on a path confirmed
  to run on every finalized intake registration. *Evidence:* module file. **VERIFIED.**
- **BUG-M19-003.** **[MEDIUM]** `sp_DataSync_LoadCustomCourses`'s live body has drifted entirely from its name — it returns an
  unrelated People listing, not course-staging data. *Evidence:* live procedure body. **VERIFIED.**
- **BUG-M19-004.** **[LOW]** The "~4 hour batch sync" has a precise code explanation: a hardcoded sequential per-student
  loop with a working 4-way-parallel alternative sitting unused behind a dead flag. *Evidence:* module file.
  **VERIFIED.**
- **BUG-M19-005.** **[LOW]** All three of the originally-assumed "university connectivity" mechanisms are dead/unreached —
  real SIS connectivity runs entirely through the Reports engine. *Evidence:* module file. **VERIFIED.**
- **BUG-M19-006.** **[LOW]** `MergeDuplicateCoursesManager` is the most thoroughly unreached non-trivial feature found in
  the whole project — no WCF contract, service, client-manager, or job of any kind. *Evidence:* module file.
  **VERIFIED.**
- **BUG-M19-007.** **[MEDIUM]** `RemoveLookupCourse`'s "remove" disables all triggers on `lucourses` and shifts dates 20 years
  into the past rather than deleting — bypasses whatever change-tracking those triggers enforce. *Evidence:*
  module file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M19-008.** **[LOW]** `DataSyncBridgeClientManager.GetItemsFromStudentDataList` builds a result list inside a loop and
  never appends to it — the named-pipe bridge's two student-data read operations (`LoadStudentDataPreview`,
  `LoadStudentDataAndCourses`) always return an empty collection, independent of whether anything calls them
  today. Even a future caller or rebuild component invoking this class would silently get nothing back.
  *Evidence:* `Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs`. **VERIFIED.**
- **BUG-M19-009.** **[LOW]** `DataMigrationManager.IsAppointmentDateTimesOk` compares calendar dates, not full timestamps,
  so a same-day appointment with an inverted time range (end before start) incorrectly passes — but a second,
  stricter full-`DateTime` check later in `MigrateAppointments` catches the gap before any appointment is
  created, so the net pipeline is currently correct despite the weaker standalone helper. *Evidence:*
  `DataMigrationManager.cs`. **VERIFIED**; confirmed-harmless today, latent if the weaker helper is ever reused
  alone.
- **BUG-M19-010.** **[LOW]** `MigrateCourses`/`MigrateTestsAndExams` are bare `NotImplementedException` throws (one after
  some student-list preprocessing, one immediately) — already known to have no confirmed caller; precise line
  citations only, no new defect. *Evidence:* `DataMigrationManager.cs`. **VERIFIED.**

---

## M20 — Jobs and scheduling engine

### Baseline
- **BUG-M20-001.** **[HIGH]** The batch-job chain swallows every per-step exception and always force-writes
  `LastRunStatus=Success` regardless of the step's real outcome. *Evidence:* module file (exact citation below).
  **VERIFIED.**
- **BUG-M20-002.** **[HIGH]** No permission check anywhere on `IClockWorkServerJob`/`IDailyJob` operations. *Evidence:*
  module file. **VERIFIED.**
- **BUG-M20-003.** **[HIGH]** Systemic pattern across M18/M19/M20/M22: none of these modules' most powerful operations has
  any server-side permission check. *Evidence:* `improvement-opportunities.md` §1. **VERIFIED.**
- **BUG-M20-004.** **[MEDIUM]** A genuinely interrupted run (worker crash) has no terminal state at all — stays `Running`
  until the next run overwrites it. *Evidence:* module file. **VERIFIED.**
- **BUG-M20-005.** **[MEDIUM]** `IsSystemJob` has no protective effect — a vendor-shipped job can be edited/disabled/deleted
  through the same generic API as any staff-created one. *Evidence:* module file. **VERIFIED.**
- **BUG-M20-006.** **[LOW]** `SynchronizeServerRecurringJobs()` is fully implemented, logging-rich, self-healing code with
  zero callers anywhere. *Evidence:* module file. **VERIFIED.**
- **BUG-M20-007.** **[LOW]** The Hangfire bootstrap that makes any of this execute could not be located anywhere in this
  decompile, even though live data proves the scheduled work does run. *Evidence:* module file. **VERIFIED**
  (RESOLVED-by-Phase-4: it exists, just outside this decompile).

### New (interface/implementation tracing)
- **BUG-M20-008.** **[LOW]** `ClockWorkServerJob`'s Core-layer manager exists but lives in a standalone top-level project
  (`Common.Core.Jobs`), unlike its own predecessor `ClockWorkDailyJob`'s manager, which is nested inside
  `Common.Core` — though standalone-top-level placement is itself a pre-existing, common convention in this codebase
  (also used by Ldap, Ftp, UnivDataAccess, and ClockWorkBridge), not unique to M20. The real asymmetry worth noting
  for a rebuild is narrower than "unlike every other module": it's that M20's own old and new implementations don't
  follow the same convention as *each other*. *Evidence:* directory structure. **VERIFIED.**
- **BUG-M20-009.** **[HIGH]** Precise citation for BUG-M20-001: `ClockWorkServerJobManager.RunClockWorkServerJobNow`'s final
  Hangfire continuation hardcodes `eClockWorkServerJobResult.Success` as a literal, and only runs because
  `ExecuteJobStep`'s catch block logs but never rethrows, so Hangfire's `OnlyOnSucceededState` never sees a
  faulted step. *Evidence:* `Common.Core.Jobs/ClockWorkServerJobManager.cs`. **VERIFIED.**
- **BUG-M20-010.** **[MEDIUM]** The "more trustworthy" per-step execution log is itself wrapped in a silent-swallow try/catch
  with no retry — if the log *write* fails (a transient DB blip), that step's outcome is unrecorded anywhere but
  a text log line, while `LastRunStatus` is still force-written `Success` regardless. All three call sites that
  invoke this logging from inside `ExecuteJobStep` (the success path, the step-type-not-found path, and the
  catch-block path) do so via un-awaited `Task.Run`, so even a successful log write can be abandoned mid-flight on
  a process recycle. *Evidence:* `ClockWorkServerJobManager.cs → ExecuteJobStep, AddJobExecutingLog`;
  `Common.DAO.Impl/.../ClockWorkServerJobDAO.cs → AddClockWorkServerExecutingLog`. **VERIFIED.**
- **BUG-M20-011.** **[HIGH]** `ServerExecutingContext.ExpiredSessionsTimerElapsed` re-throws after logging, unlike its
  sibling `AppointmentsReminderTimerElapsed`, which only logs — an unhandled exception escaping a
  `System.Timers.Timer.Elapsed` callback on .NET Framework crashes the entire hosting process, not just that one
  timer tick, taking every other in-flight request/job/timer down with it. The underlying operation
  (`RemoveExpiredSessions()`) is a normal DB call that can transiently fail exactly like any other DB call
  elsewhere in this codebase that *is* defensively caught. *Evidence:*
  `ClockWorkServer.Core.Impl/ServerExecutingContext.cs`. **VERIFIED.**
- **BUG-M20-012.** **[MEDIUM]** `DailyJobManager.RunDailyJob`'s group-level `runresult` field is always written as an empty
  string — a `StringBuilder` is declared before the per-task loop and never appended to anywhere, yet is still
  passed as the result value. Every group-run row the legacy job system has ever written (963 live historical
  rows) has an empty `runresult` — the same "official status field lies" problem BUG-M20-001 documents for the
  modern system, independently present in the legacy one too. *Evidence:* `DailyJobManager.cs → RunDailyJob`;
  `DailyJobDAO.cs → LogDailyJobRunEnd`. **VERIFIED.**

---

## M21 — Audit, snapshots and data lifecycle

### Baseline
- **BUG-M21-001.** **[HIGH]** `ClockWorkAudit`'s accommodation-letter check renders a real PDF mail-merge using a hardcoded
  dummy `PersonId=1` every time it runs — touches real data if that id is a real person. *Evidence:*
  `AuditHandlers/AccommodationLetters.cs` (exact citation below). **VERIFIED.**
- **BUG-M21-002.** **[MEDIUM]** `eAppointmentModifiedItemType` defines far more change-types than `AppointmentLogDAO` ever
  persists (5 of 11 columns tracked) — a date/time move or no-show mark is invisible to every history viewer.
  *Evidence:* `AppointmentLogDAO.cs` (exact citation below). **VERIFIED.**
- **BUG-M21-003.** **[LOW]** 9 of 10 `MarkedForDeletionImplementations` type-handler classes don't implement their own
  interface — the factory's cast would throw `InvalidCastException` for any of them. *Evidence:*
  `MarkedForDeletionFactory.GetInstance` (refined below). **VERIFIED.**
- **BUG-M21-004.** **[LOW]** The generic `ModificationHistoryItem` mechanism is used by exactly one entity out of ~1,375 in
  the domain model, and even that usage is never displayed in the web UI. *Evidence:* module file. **VERIFIED.**
- **BUG-M21-005.** **[LOW]** Both Snapshot export mechanisms are fully built at the DAO/Core layer but have no WCF contract,
  UI, or job trigger anywhere. *Evidence:* module file (spot-checked, no new defect). **VERIFIED.**
- **BUG-M21-006.** **[MEDIUM]** `ClockWorkAudit`'s SMTP check hardcodes a TechnoPro-owned destination address
  (`admin@clockworks.ca`) — if ever run, it silently emails the vendor every time. *Evidence:*
  `AuditHandlers/Smtp.cs` (exact citation below). **VERIFIED.**
- **BUG-M21-007.** **[LOW]** `MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem`/`UnExemptMarkedForDeletionItem` and
  essentially all of `MarkedForDeletionJobDAO` execute literally empty SQL command-text — silently "successful"
  no-ops. *Evidence:* module file. **VERIFIED.**
- **BUG-M21-008.** **[LOW]** Even the one semi-complete type handler (`ExamFiles`) can only find/mark candidates for 2 of 5
  rule types — "move to temp" and "permanently delete" are unimplemented stubs, so no code path can ever actually
  reclaim storage. *Evidence:* module file (refined below). **VERIFIED.**
- **BUG-M21-009.** **[LOW]** Two independent, un-synchronized copies of the appointment-history SQL query exist, plus a
  third, richer, independent reconstruction alongside both — a future fix to one wouldn't apply to the others.
  *Evidence:* `LegacyAppointmentDAO`, `ClockWorkAPI.HistoryLog`, `AppointmentHistoryManager`. **VERIFIED.**
- **BUG-M21-010.** **[MEDIUM]** "Who made this change" attribution is a nearest-timestamp match within a 2-second window
  between two tables with no foreign key between them — fragile under clock skew or near-simultaneous edits.
  *Evidence:* `AppointmentHistoryDAO.cs`. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M21-011.** **[LOW]** Exact reflection/dispatch mechanics for `ClockWorkAuditManager.ExecuteAudit`: builds a type
  name string, instantiates it, and wraps the call in one catch-all that turns any failure — type-not-found,
  constructor failure, or the handler's own logic throwing — into one synthetic "Basic audit handler execution
  failed" result, losing the real cause. *Evidence:* `Common.Core.ClockWorkAudit/ClockWorkAuditManager.cs →
  ExecuteAudit`. **VERIFIED.**
- **BUG-M21-012.** **[MEDIUM]** The "fabricate a dummy identity, drive a live subsystem" pattern (BUG-M21-001/BUG-M21-006)
  recurs in `AuditHandlers/DataSyncReports.cs`: four of five checks hardcode a dummy student number (`"1234567"`) or
  username (`"technopro"`) and feed them into `IReportManager.ExecuteReport2` against whatever report id the
  institution has configured for data-sync import/preview settings — a real, generically-extensible report
  execution, exactly like `AccommodationLetters` drives a real mail-merge. The fifth check ("Batch data sync")
  invokes the same `ExecuteReport2` path with zero parameters instead of a dummy value. *Evidence:*
  `AuditHandlers/DataSyncReports.cs`. **VERIFIED** that fabricated input drives a real report execution;
  **UNVERIFIED** whether any specific configured report performs a write keyed off the dummy value.
- **BUG-M21-013.** **[LOW]** `MarkedForDeletionFactory.GetInstance` has zero callers anywhere in the decompile — the
  orchestration layer that should call it (`MarkedForDeletionJobManager`'s three methods) is itself all bare
  `NotImplementedException` — so BUG-M21-003's `InvalidCastException` scenario is not merely "would throw if ever
  dispatched," it's unreachable from any confirmed call path, full stop. Separately: `eMarkedForDeletionType.Exams`
  has no implementation class at all (distinct from `ExamFiles`, which does) — `Type.GetType` returns `null`, and
  the factory returns `null` rather than throwing, a different failure shape (a future `NullReferenceException`
  on the *next* call) than the other 9 types' `InvalidCastException`. *Evidence:*
  `Common.Core/TechnoPro/Common/Core/MarkedForDeletion/MarkedForDeletionFactory.cs → GetInstance`;
  `MarkedForDeletionJobManager.cs`. **VERIFIED.**
- **BUG-M21-014.** **[LOW]** `MarkedForDeletionExamFiles` — the one handler that does implement its interface — calls
  `.Value` on a nullable `DateTime? CutoffDate` with no null-check for the `EntryOrCreationDate` rule type; a job
  configured with that rule type but no cutoff date throws `InvalidOperationException`, caught only as a raw
  stack-trace dump in the result's `ErrorMessage`, not a clean validation message. Its `MoveMarkedItemsToTemp` method
  constructs an `IMarkedForDeletionArchiveManager` and then immediately throws `NotImplementedException` without
  calling anything on it; `DeleteTempItems` is an even barer stub — it throws `NotImplementedException` directly,
  with no manager construction at all. `MarkedForDeletionArchiveManager.MoveExamFilesToArchives`
  itself is a completely empty method body with no exception, no logging, nothing. *Evidence:*
  `MarkedForDeletionImplementations/MarkedForDeletionExamFiles.cs`; `MarkedForDeletionArchiveManager.cs`.
  **VERIFIED.**
- **BUG-M21-015.** **[HIGH]** Exact SQL confirmed for BUG-M21-002: `AppointmentLogDAO.LogAppModifications`'s upsert only ever
  sets 5 of 11 `changed_*` columns and coalesces via a 2-second `DATEDIFF` window. New finding: neither
  `LogAppModifications` nor `LogAppModificationsPreChangeCommitted` has any try/catch at all — and the latter is
  called synchronously (not on a background thread), immediately before the real write, from 10+ appointment-mutating
  managers across M05/M06/M07/M08/M10, skipped only when the caller's own `runInTransaction`/`RunInTransaction` flag
  is `true`. Neither call actually shares a database transaction with the write it accompanies (the paired write
  passes `transaction=null`; no ambient transaction mechanism exists anywhere in this codebase) — "in-transaction"
  describes the gating flag, not a real shared `DbTransaction`. A transient failure here still aborts the entire
  primary appointment operation it accompanies, not just the logging. Separately, in several of these same methods
  (e.g. `AppointmentManager.UpdateAppointment`, `RecurringAppointmentManager.UpdateRecurringGroupCode`), the
  corresponding **post**-change `LogAppModifications` call is dispatched via `Task.Run(...)` — fire-and-forget with
  no error handling — unlike the synchronous pre-change call, sharpening this asymmetry. *Evidence:*
  `Common.DAO.Impl/.../AppointmentLogDAO.cs`. **VERIFIED.**

---

## M22 — Platform and administration

### Baseline
- **BUG-M22-001.** **[HIGH]** Four independent, uncoordinated code paths write the identical `misc` table. *Evidence:*
  module file (confirmed as a genuine race in Part 3, see BUG-M22-009). **VERIFIED.**
- **BUG-M22-002.** **[LOW]** ~~`Group.LicensingProductName` and the server-startup "CAL" license cache are both loaded/
  declared but have no confirmed enforcement point.~~ **NOT REPRODUCIBLE — both halves contradicted by real,
  live, wired-up code.** `LicensingClientManager.GetProductStatus(Group)`/`LicensingRestClientManager.
  GetProductStatus(Group)` both read `GroupDataAttribute.LicensingProductName`; `LicensingClientWebClientManager.
  CheckIsModuleLicensed`/`IsModuleLicensed` gate 25 real call sites across `ClockWorkWeb` master/code-behind
  pages, redirecting to `/misc/licensing.aspx` (via `NavigatorClientManager.GotoModuleNotLicensedWarningPage`)
  when a module's product is unlicensed — a real, functioning module-level license gate. Separately, the
  cached "CAL" key (`ServerExecutingContext.LoadLicences` → `ICacheStorageManager["Licenses.CAL"]`) is read by
  `MembershipManager.SetTokenGrantedStatus` (2 live call sites in the login/session flow) to compare current
  concurrent-session count against the license's `NLicenses`, setting `eSessionTokenStatus.
  AboveConcurrentUserLimit`, consumed client-side by `ClientCredential.cs`. The one narrow sub-claim that does
  hold: the lazily-computed `ServerExecutingContext.ServerLicenseStatus` *property* itself genuinely has zero
  readers. *Evidence:* module file. **CORRECTED 2026-12-09 — see also CW-M22-012/Business rule 6 in the module
  file, and needs-human-register.md M22 Open question 7, which this independently resolves.**
- **BUG-M22-003.** **[MEDIUM]** `CacheClusterFull`'s name promises a distributed cache; the actual implementation is a single
  in-process `Dictionary` with no cross-instance coordination. *Evidence:* `CacheStorageManager.cs`. **VERIFIED.**
- **BUG-M22-004.** **[MEDIUM]** Server connection info comes from the Windows registry rather than the database or a config
  file. *Evidence:* module file (exact path nailed down in Part 3, see BUG-M22-007). **VERIFIED.**
- **BUG-M22-005.** **[LOW]** Five total settings/config mechanisms (four real + one misleadingly-named helper) with no
  shared abstraction make "where would this live" genuinely hard to answer. *Evidence:* module file. **VERIFIED.**
- **BUG-M22-006.** **[MEDIUM]** The multi-access "someone else is editing" warning depends on `IMessaging` (confirmed no
  server implementation, BUG-M09-002/010) — the advisory dialog likely never appears today. *Evidence:* module
  file. **VERIFIED.**

### New (interface/implementation tracing)
- **BUG-M22-007.** **[CRITICAL]** Registry-missing-value crashes server bootstrap — see Most Severe #3. Full registry path:
  `HKLM\Software\TechnoPro\ClockWorkServer Application\<VirtualDirectory>\{TcpHostname, HttpHostname, TcpPort,
  HttpPort, IdentityDNS, CertificatePublicKey, CertificateSubjectName, CertificateThumbprint, IISVersion}`, always
  read via `KEY_WOW64_32KEY` regardless of hosting-process bitness; the underlying `RegistryHelper.ReadRegistry<T>`
  silently returns `default(T)` for any missing subkey/value with no exception or log, so the two `int`-typed port
  reads resolve to `0` with zero indication anything is wrong even in the non-crashing case. *Evidence:*
  `Common.Core/.../ClockWorkServerConnection/ClockWorkServerConnectionInfoManager.cs`;
  `Common.Win32/RegistryHelper.cs`; `ClockWorkServer.Core.Impl/ServerExecutingContext.cs → InitServerConnectionInfo,
  Init, CheckDatabaseConnectivity`. **VERIFIED.**
- **BUG-M22-008.** **[MEDIUM]** Two independent implementations resolve `SETTING_ClockWorkServer_PreferredBindingType` with
  two different fallback defaults and scopes: the server's own bootstrap hardcodes `WhoAmI=0` and defaults to
  `NetTcpBinding`; `ClockWorkServerConnectionInfoManager.GetClockWorkServerPreferedBindingType()` uses the caller's
  own `OpContext.WhoAmI` and defaults to `Unspecified`. If the setting is ever unset, a client asking "what
  binding should I use?" could be told `Unspecified` while the server already booted assuming `NetTcpBinding` —
  two reimplementations of the same lookup that have silently drifted apart. *Evidence:*
  `ServerExecutingContext.cs → InitServerConnectionInfo`; `ClockWorkServerConnectionInfoManager.cs →
  GetClockWorkServerPreferedBindingType`. **VERIFIED.**
- **BUG-M22-009.** **[HIGH]** All four `misc`-table writers confirmed at exact sites, confirmed as a genuine race, not a
  theoretical one — see Most Severe #7. Additional defect found while reading these:
  `MiscTableSettingsDAO.SaveMiscSettingValue` declares its `@code` parameter as `DbType.String` even though `code`
  is a C# `int` and the column is the same one the sibling read method correctly types as `DbType.Int32`.
  *Evidence:* `MiscCodeDAO.cs`, `MiscTableSettingsDAO.cs`, `MiscDAO.cs`, `SessionDAO.cs`. **VERIFIED** the race
  (schema confirmed PK-less); **UNVERIFIED** whether the type mismatch actually causes a runtime failure versus
  silent ADO coercion.
- **BUG-M22-010.** **[CRITICAL]** A hardcoded, shared TripleDES key is confirmed live — see Most Severe #1. *Evidence:*
  `EncryptionClassLibrary/TripleDES.cs`; `EncryptionFactory.cs`;
  `Common.ClientManager.Core/.../ClockWorkClientConnectionInfoClientManager.cs`;
  `Common.DAO.Impl/.../ClockWorkClientConnectionInfoDAO.cs`. **VERIFIED.**
- **BUG-M22-011.** **[MEDIUM]** `AESEncryption()`'s parameterless constructor hardcodes a 257-character literal passphrase for
  AES-256 key/IV derivation — the same anti-pattern as BUG-M22-010, confirmed present in shipped code, but no live
  one-arg caller of `EncryptionFactory.GetEncryption(EncryptionType.AES_256bit)` was found in this decompile (the
  only confirmed one-arg caller uses TripleDES). *Evidence:* `EncryptionClassLibrary/AESEncryption.cs`. **VERIFIED**
  the hardcoded secret exists; **UNVERIFIED/likely dormant** that it's invoked anywhere today.
- **BUG-M22-012.** **[HIGH]** `EncryptionFactory.GetBytes`/`GetBytesLegacy` derive encryption keys from a real per-institution
  password, but through a hardcoded, shared salt (`"Cl0ckW0rk Ent3rpr1$3"`, or the even weaker sequential
  `{0..7}` for the legacy/TripleDES path via the obsolete `PasswordDeriveBytes` API) — every installation's
  password-derived keys share the same salt. For the modern AES-256 path specifically, the IV is worse than merely
  "derived from the same stream" as the key: each call constructs a *fresh* `Rfc2898DeriveBytes(password, salt)`,
  and because PBKDF2's output is deterministic from byte 0 for a fixed `(password, salt, iterations)`, the 16-byte
  IV is byte-for-byte **identical** to the key's first 16 bytes. (The legacy `PasswordDeriveBytes` path differs: it
  calls `.GetBytes()` twice on one shared, stateful instance, whose documented behavior continues the derivation
  rather than restarting it, so that path's key/IV bytes are a non-overlapping continuation, not a duplicate.)
  *Evidence:* `EncryptionClassLibrary/EncryptionFactory.cs → GetBytes, GetBytesLegacy`.
  **VERIFIED.**
- **BUG-M22-013.** **[CRITICAL]** Hardcoded TripleDES key — see BUG-M22-010/Most Severe #1 (listed once here for module
  completeness).
- **BUG-M22-014.** **[MEDIUM]** `LegacyEncryptionDAO.DecryptData` re-fetches a fresh decryptor on failure and then never calls
  it — dead retry logic — and falls through to returning `""`, indistinguishable from a legitimately blank field,
  for sensitive fields including `PrivateNote`/`RecommendedToStudentButDeclinedDetail`/`TextForLetter`. The common
  base class has the identical silent-failure shape built in (`Decrypt` returns `""`, `Encrypt` returns `null`),
  and `TripleDES.Decrypt`'s own three-level fallback returns the literal `".?."` if all three attempts fail — the
  same "silent fake value on total failure" anti-pattern found three times in this one area. *Evidence:*
  `Common.DAO.Impl/.../Encryption/LegacyEncryptionDAO.cs → DecryptData`;
  `EncryptionClassLibrary/BaseEncryptionClass.cs`; `EncryptionClassLibrary/TripleDES.cs → Decrypt`. **VERIFIED.**
- **BUG-M22-015.** **[MEDIUM]** Two independent string→`EncryptionType` parsers have drifted apart: `BaseEncryptionClass.ParseEncryptionType`
  has no path that can ever produce `AES_256bit` (the literal `"aes_256bit"` falls through to a default of
  `TripleDES_192bit`); the sibling `EncryptionTypeAdapter.ParseEncryptionType` correctly maps it. A third, inline
  copy in the legacy report engine (M18) reproduces the same AES-blind-spot default. *Evidence:*
  `EncryptionClassLibrary/BaseEncryptionClass.cs`; `EncryptionClassLibrary/Adapters/EncryptionTypeAdapter.cs`.
  **VERIFIED** the inconsistency exists; **UNVERIFIED/out of scope** whether any M22 call path (as opposed to
  M18's) reaches the broken parser with a live "aes_256bit" string.
- **BUG-M22-016.** **[LOW]** A second, independent registry subtree (`HKLM\Software\TechnoPro\Connections\...`) stores
  named-connection-string routing info using the identical silently-defaults-on-missing `RegistryHelper` pattern as
  BUG-M22-007 — confirming the registry-config pattern is broader than one call-out. Checked, rather than assumed,
  whether this specific entity stores credentials in plaintext: it does not — `ClockWorkConnectionString` carries
  only `Name`/`Server`/`InstanceName`/`Port`/`BindingType`, no username/password field. *Evidence:*
  `Common.DAO.Impl/.../ConnectionString/ClockWorkConnectionStringDAO.cs`;
  `Common.Public/.../ConnectionString/ClockWorkConnectionString.cs`. **VERIFIED** (includes one ruled-out concern,
  reported as checked rather than assumed).

---

## M23 — Billing/Invoicing

### Baseline
- **BUG-M23-001.** **[LOW]** `InvoiceItem.Quantity` is captured but never used in any cost calculation. *Evidence:* module
  file. **VERIFIED**, moot — module is unreachable at every layer.
- **BUG-M23-002.** **[LOW]** The whole module should be treated as a reference sketch only, never exercised end-to-end;
  untested assumptions (single currency, no refund/void/credit-note concept) shouldn't be inherited as-is.
  *Evidence:* module file. **VERIFIED.**
- **BUG-M23-003.** **[LOW]** `TaxRule`/`TaxAmount` address tax jurisdictions by bare array index with no lookup of what
  index N means. *Evidence:* module file. **VERIFIED**, moot.
- **BUG-M23-004.** **[LOW]** `InvoicePayment.PaymentId` is a plain `int`, not a navigation property, unlike every other
  relationship in the same file set. *Evidence:* module file. **VERIFIED**, moot.

### New (interface/implementation tracing)
None. A fresh, whole-solution grep for `*Invoice*Manager`/`*Payment*Manager`/`*Billing*`/`*TaxRule*` found zero
implementing classes anywhere beyond the already-documented dead entity files — independently reconfirming "0 of
17 interface operations have any implementing class anywhere in the decompile" (counting every method declared
across all 5 Invoicing manager interfaces: `IInvoicableItemManager` (3), `IInvoiceManager` (4),
`IInvoicePaymentManager` (2), `IPaymentItemManager` (5), `IPaymentManager` (3)). There is no concrete
implementation layer to trace for a module with no implementations at all.

---

## Cross-cutting observations from this pass

- **`@@identity` instead of `SCOPE_IDENTITY()` recurs independently in at least four unrelated files**:
  `UnivDataAccessDAO.FillReturnIdentity` (M19, the central/worked example), `IntakeAccountDAO.CreateNewIntakeAccount`
  (M03), `NotetakingDAO.CreateOrRetrieveSpAppIdForCourses` (M13), and the raw-SQL workshop booking `INSERT` (M07).
  Worth a single project-wide grep-and-fix sweep in any rebuild, or even in the current codebase, rather than
  treating each as an isolated finding.
- **Untransacted multi-statement writes are the single most common defect shape found**, appearing in M01
  (merge-duplicate-students, create-user), M04 (clear/merge/replace accommodations, self-reg per-course loop),
  M05 (every `BaseAppointmentDAO` write method), M13 (cancel-notetaker-assignment), and M16 (form submission).
  This is systemic, not module-specific: no ambient transaction mechanism (`TransactionScope` or equivalent)
  exists anywhere in the first-party codebase.
- **Hardcoded secrets/keys recur independently at least three times**: M01's `HashingKey` (desktop hash-login),
  M22's TripleDES key (client-connection-info encryption, confirmed live) and AES passphrase (dormant), and
  M22's PBKDF2/legacy key-derivation salts. All four are extractable from the shipped DLLs with no special
  access — the same underlying anti-pattern (secrets compiled into distributable code rather than per-institution
  configuration), found in three unrelated subsystems.
- **Unconditional TLS/certificate-validation bypass recurs independently twice**: M10's Exchange EWS calls and
  M01's LDAP STARTTLS path (itself duplicated across three assemblies) — six total call sites across two modules
  with no certificate validation and no opt-out.
- **Silent "fake success"/empty-value-on-failure sentinels recur at least five times**: M22's encryption layer
  (three separate instances), M01's `UnivDataAccessDAO.ExecuteScalar` coercing to `0`, and M20's always-blank
  `runresult` field — all share the shape "a real failure becomes a plausible-looking default value with no
  error," the hardest class of bug to notice in production because nothing ever throws.
