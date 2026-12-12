# M01: People, accounts and identity

Status: done | Sources: `Common.Public/.../Entities/{Authentication,Membership,People,UserAccount,Login,Cards,MergeDuplicates}`,
`ClockWorkServer.Contracts/.../DTO/{Authentication,Cards,Login,MergeDuplicates,People,UserAccount}`,
`ClockWorkServer.Contracts/.../I{People,PeopleGroup,AdminPeople,PeopleCache,StaffCommonInfo,StudentCommonInfo,UserAccount,ClockWorkAuthentication,CASAuthentication,Ldap,CardHub,MergeDuplicateStudent}.cs`,
`Common.Core/TechnoPro/Common/Core/{People,Membership,UserAccount,UserSettingsPermissions(UserAccountManager,PermissionManager)}`,
`Common.Core.AuthenticationAuthorization`, `Common.Core.AuthenticationADFS`, `Common.Core.AuthenticationCAS`, `Common.Core.Ldap`,
`Common.Core.Cards`, `Common.Core.MergeDuplicates`, `Common.DAO.Impl/.../{People,Membership,UserAccount}`,
`Common.UI.ClientManager.Web.Auth` (incl. `WebAuthenticationAuthorizationWebClientManager.cs`), `ClockWorkWeb/.../ctrls/ClockWorkLoginControl.cs`,
`ClockWorkWeb/.../custom/login/LoginS.cs`, `ClockWorkWeb/.../Controllers/AccountController.cs`, `ClockWorkWeb/.../user/misc/{LoginSelect,LoginPG,user_misc_Login}.cs`
Coverage: all service operations on `IPeople`, `IAdminPeople`, `IPeopleGroup`, `IPeopleCache`, `IStaffCommonInfo`, `IStudentCommonInfo`, `IUserAccount`,
`IClockWorkAuthentication`, `ICASAuthentication`, `ILdap`, `ICardHub`, `IMergeDuplicateStudent` mapped (47 of 47), plus the two login-method
operations on `IMiscTableSettings` relevant to this module. Web-tier (non-WCF) login/session flow mapped from `WebAuthenticationAuthorizationWebClientManager`
and `ClockWorkLoginControl`.

## Purpose

This module is the identity backbone of Clockwork: it defines every person record (student, staff, instructor, notetaker,
alternate contact, room, resource) and the groups they belong to; it authenticates users against ClockWork's own
credential store or an external SSO provider (LDAP/AD, CAS, Shibboleth, ADFS, PortalGuard, hash-token "Portal"); it issues
and tracks login sessions for both the web portal and the WinForms desktop client; and it manages account-level concerns
(passwords and password policy, login history, duplicate-person cleanup) that sit alongside — but are distinct from — the
person record itself. Every other module depends on this one to answer "who is this, and are they allowed to be here."

## Actors and roles

- **Student** — authenticates to reach the self-service web portal; resolved to a `PersonBase` with `CoreGroup=Students`.
- **Staff / admin** — authenticates via the same mechanisms; resolved to `CoreGroup=Staff`; group id `10` is the hard-coded
  "Admin" group that several checks treat as a full-access bypass (`PeopleGroupManager.IsAdmin`, `.HasManageUserRoomPermissions`) `[CODE]`.
- **Instructor, Notetaker, Alternate contact, Tutor** — each has its own identity-resolution branch in the SSO orchestrator
  (`eAuthorizationContextItemType`); not all are `People`-table rows (instructors/alt-contacts/notetakers are looked up via
  their own domain managers, not `PeopleManager`) `[CODE]`.
- **System / background timer** — `ExpiredSessionsTimer` inside `ServerExecutingContext` calls
  `MembershipManager.RemoveExpiredSessions()` to purge timed-out WinForms-client sessions `[CODE]` (confirmed in Phase 1,
  re-confirmed by reading `MembershipManager.cs`).
- **Admin impersonating another user** — a user holding Role id `10` can call `MembershipManager.TryLogon(username, password,
  logonAsUsername, ...)` to open a session *as* another named user ("login as") `[CODE]`.

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M01-001 | Native ClockWork login | Student/Staff | Username+password checked against the `userinfo` table via `PasswordHashFactory` (ClockWorkDefault hash, with legacy plain/encrypted fallback). | `Common.DAO.Impl/Membership/UserDAO.cs → ValidateUserPassword`, `Common.Security.Hashing.PasswordHashFactory` | [CODE] |
| CW-M01-002 | LDAP / Active Directory login | Student/Staff | Binds to a configured LDAP/AD server (BCL `System.DirectoryServices[.Protocols]`); supports single-bind, SSL/TLS, and "double binding" (service-account pre-bind then rebind-as-user). AD mode reuses the LDAP code path with an `activedirectory` flag. | `Common.Core.Ldap/LdapManager.cs → LdapLogin/IsAuthenticated/IsAuthenticatedDoubleBinding`, `ClockWorkAuthenticationManager.TryToAuthenticateLdap/TryToAuthenticateActiveDirectory` | [CODE] |
| CW-M01-003 | CAS 2.0 SSO login | Student/Staff | Redirects to an external CAS server; validates the returned ticket via a `serviceValidate` XML HTTP call, hand-parsed (`cas:authenticationSuccess`/`cas:user`). | `Common.Core.AuthenticationCAS/CASAuthManager.cs → AuthenticateCAS`, `IClockWorkAuthentication`/`ICASAuthentication` contracts | [CODE] |
| CW-M01-004 | Shibboleth login | Student/Staff | Assumes an IIS Shibboleth module already authenticated the request; reads username/student-no/email out of secure server-variable args (`AuthenticationArgs.SecureArgs`), no external call made by ClockWork itself. | `ClockWorkAuthenticationManager.cs → TryToAuthenticateShibboleth` | [CODE] |
| CW-M01-005 | ADFS (SAML2) SSO login | Student/Staff | SAML2 token + Artifact Binding validation against a configured ADFS endpoint/certificate (`AdfsParameters`: issuer, cert store/thumbprint). | `Common.Core.AuthenticationADFS/ADFS2AuthManager.cs`, `Common.Public.../Authentication/ADFS/*` | [CODE] |
| CW-M01-006 | PortalGuard SSO login | Student/Staff | Builds a SAML `AuthRequest`/`LogoutRequest` for an external PortalGuard IdP; user is bounced through `/user/misc/LoginPG.aspx` as a relay page. | `Common.UI.ClientManager.Web.Auth/SamlAuthWebClientManager.cs`, `eAuthenticationContextItemType.PortalGuard` description | [CODE] |
| CW-M01-007 | "Portal" hash-token login | Student/Staff | A trusted external portal signs username+timestamp(+extra fields) with a shared secret; ClockWork validates the hash (MD5/SHA-256/HMAC-SHA1/PBKDF2) and an optional token-timeout window, with hex/base64 encoding options. | `Common.Security.Hashing.PasswordHashFactory`, `Common.Public.../Authentication.ClockWorkHashAuthentication/HashAuthentication`, `MembershipManager.ValidateClockWorkHashingAuthentication` | [CODE] |
| CW-M01-008 | "Login via report" | Student/Staff | A ClockWork report (arbitrary SQL/"Execute C#") can itself decide `authenticated=1/0` and optionally override username/student-no/email — used for fully custom auth logic without code changes. | `ClockWorkAuthenticationManager.cs → TryToAuthenticateClockWorkReport` | [CODE] |
| CW-M01-009 | Deprecated custom-login hook | Student/Staff | `Custom` context type is `[Obsolete]`; superseded by CW-M01-008. | `eAuthenticationContextItemType.Custom` attribute text | [CODE] |
| CW-M01-010 | Multi-provider authentication orchestration | System | `SetupAuthenticationToDoList` builds an ordered list of enabled providers (by `OrderId`) from the `LOGIN_AuthenticationContext` setting and tries each in turn until one succeeds; an optional post-authentication report can override the final is-authenticated/username/student-no/email. | `ClockWorkAuthenticationManager.cs → AuthenticateAndAuthorizeUser/ExecuteAuthenticationTodoList/TryToRunPostAuthenticationReport`, `Setting.LOGIN_PostAuthenticationReport` | [CODE] |
| CW-M01-011 | Identity resolution (external → internal) | System | After any provider succeeds, `LookupAuthenticatedUserInClockWork` walks an ordered `AuthorizationContext` (one item per actor type: Staff/Student/Notetaking/Instructor/AlternateContact) and resolves the external username/email/student-no to an internal id, by username, email, employee/student number, or an arbitrary custom dynamic-form field. | `ClockWorkAuthenticationManager.cs → LookupAuthenticated{Staff,Student,Notetaker,Instructor,AltContact}InClockWork` | [CODE] |
| CW-M01-012 | Web session establishment | Student/Staff (web) | On successful auth, a `ClockWorkIdentity` (person/instructor/notetaker/alt-contact id + username + student number) is stored in ASP.NET session (`Session["identity"]`) *and* mirrored into an ASP.NET Identity cookie (claims: name, nameidentifier, pid) — two parallel "am I logged in" mechanisms are checked by `CustomAuthorizeAttribute`. | `WebAuthenticationAuthorizationWebClientManager.cs → SetCurrentClockWorkIdentity/GetCurrentClockWorkIdentity`, `Authentication/CustomAuthorizeAttribute.cs` | [CODE] |
| CW-M01-013 | "Login first without credentials" | Student/Staff (web) | If `LOGIN_LoginFirstWithoutCredenntials` is on, every protected page silently attempts authentication using only environment/server variables (no form submit) before falling back to the login page — supports Shibboleth-style transparent SSO and report-based silent auth. | `WebAuthenticationAuthorizationWebClientManager.cs → TryToLoginRightNowWithoutCredentials`, `GetCurrentClockWorkIdentity_LoginIfNecessary` | [CODE] |
| CW-M01-014 | Shared generic login control | Student/Staff/Instructor/Notetaker/Tutor/Vet (web) | One `ClockWorkLoginControl` user control (username/password form, ASP.NET `Login` control) is embedded by ~15 different per-area `*login.aspx` pages, parameterized by `GroupsToAuthenticate`/labels; dispatches to staff-only or multi-group authentication. | `ClockWorkWeb/.../ctrls/ClockWorkLoginControl.cs` | [CODE] |
| CW-M01-015 | Staff-only authentication shortcut | Staff (web) | A dedicated `TryToAuthenticateStaff` path (separate from the generic multi-group path) used by staff-flagged login forms. | `WebAuthenticationAuthorizationWebClientManager.cs → TryToAuthenticateStaff` | [CODE] |
| CW-M01-016 | Instructor "login problems" report | Instructor (web) | On a failed instructor login, an optional feedback form emails the course + attempted username to a configured address/template. | `ClockWorkLoginControl.cs → btn_loginProblems_Click`, `Setting.INSTRUCTOR_LoginProblems_{Enabled,Email,Message}` | [CODE] |
| CW-M01-017 | Logout | Student/Staff (web) | Clears session identity, signs out the ASP.NET Identity cookie, and — if `GENERAL_InPortalEnvironment` is set — closes the browser window via `javascript: self.close()` instead of a normal redirect. | `WebAuthenticationAuthorizationWebClientManager.cs → Logout`, `AccountController.LogOff` | [CODE] |
| CW-M01-018 | Desktop-client login (native/hash) | Staff (WinForms) | `MembershipManager.TryLogon` validates username/password (optionally via AD first, with a "don't fall back" setting) or a signed hash token, then issues an `AuthenticationSession`. | `Common.Core/Membership/MembershipManager.cs → _TryLogon` (both overloads) | [CODE] |
| CW-M01-019 | "Log in as another user" (impersonation) | Admin (WinForms) | A caller with Role id `10` can open a session *as* a different named user without that user's password. | `MembershipManager.cs → TryLogon(username, password, logonAsUsername, ...)` | [CODE] |
| CW-M01-020 | Desktop session lifecycle & idle/absolute timeout | System | Sessions idle out after 8 hours (`TokenMaxIdleTimeInterval`) and are hard-capped at 2 days (`TokenMaxLifeTimeInterval`); `Authenticate(ticket)` refreshes `LastCheckedTime` on each check; expired sessions are deleted from cache + DB. | `MembershipManager.cs → Authenticate, GetAuthTicket, RemoveExpiredSessions`, constants `TokenMaxIdleTimeInterval`/`TokenMaxLifeTimeInterval` | [CODE] |
| CW-M01-021 | Concurrent-session / CAL licence enforcement | System | Desktop-client sessions are counted by distinct IP; if the count exceeds the licensed `Licenses.CAL` seat count, new/refreshed sessions are flagged `AboveConcurrentUserLimit` and the caller is given a list of who else is logged on. | `MembershipManager.cs → SetTokenGrantedStatus`, `eSessionTokenStatus` | [CODE] |
| CW-M01-022 | Admin change-another-user's-password (desktop) | Admin (WinForms) | Gated on Role id `10`; delegates to `UserManager.ChangeUserPasswordByAdmin` (set or clear). | `MembershipManager.cs → ChangeUserPasswordByAdmin` | [CODE] |
| CW-M01-023 | Self-service change password (desktop) | Staff (WinForms) | Validates current password, enforces password policy, re-hashes with `ClockWorkDefault`. | `Common.Core/Membership/UserManager.cs → ChangeUserPassword` | [CODE] |
| CW-M01-024 | Create password / credential | Admin/self | `IUserAccount.CreatePassword` — rejects duplicate usernames, enforces password policy before insert. | `IUserAccount.cs`, `UserAccountManager.cs → CreatePassword` | [CODE] |
| CW-M01-025 | Update / clear / remove password(s) | Admin | `UpdatePassword`, `UpdatePrimaryPassword`/`UpdatePrimaryPassword2` (student-number-keyed "primary" credential), `ClearAllPasswords`, `ClearPrimaryPassword`, `RemovePassword` — all gated by `HasManageUserRoomPermissions`. | `IUserAccount.cs`, `UserAccountManager.cs` | [CODE] |
| CW-M01-026 | Force password-change-on-next-login flag | Admin | `UpdatePasswordRequireChange`/`UpdatePrimaryPasswordRequireChange`; invalidates the cached `User` so the flag takes effect immediately. | `UserAccountManager.cs → UpdatePasswordRequireChange` | [CODE] |
| CW-M01-027 | Password expiry date management | Admin | `UpdatePrimaryPasswordExpiry` sets/clears a per-account expiry date, read by `UserDAO.GetUser` to force a change if past. | `UserAccountManager.cs → UpdatePrimaryPasswordExpiry`, `UserDAO.cs → GetUser` | [CODE] |
| CW-M01-028 | Password-policy enforcement | System | Configurable minimum total/lowercase/uppercase/special/numeric character counts; policy cached 1 hour; default policy (6 chars, 1 upper, 2 lower, lockout fields present) used when none configured. | `UserAccountManager.cs → ValidatePasswordAgainstPolicy/CheckPasswordRequirement/LoadPasswordPolicy/GetDefaultPasswordPolicy`, `PasswordPolicy` entity | [CODE] |
| CW-M01-029 | Password-policy administration | Admin | `UpdatePasswordPolicy`/`LoadPasswordPolicy` WCF ops; gated on `IsAdmin`; persisted via the generic misc-setting store (`MiscSafeManager`), not a dedicated table. | `IUserAccount.cs`, `UserAccountManager.cs → UpdatePasswordPolicy` | [CODE] |
| CW-M01-030 | Lookup accounts by username | Admin | `LoadPersonIdsWithUsername`/`LoadPersonsByUsername`, optionally including deactivated accounts. | `IAdminPeople.cs`, `UserAccountManager.cs`, `AdminPeopleManager.cs → LoadPersonsByUsername` | [CODE] |
| CW-M01-031 | Login/version tracking | System | On login, the desktop client's version, installed .NET versions and source IP are recorded per person (upsert) for support/diagnostics; queryable by date range. | `Common.Core/UserAccount/UserLoginTrackingManager.cs`, `UserLoginTrackingDAO.cs`, table `UserLogins` | [CODE] |
| CW-M01-032 | Create person / user | Staff | `CreateUser` — if a person with the same student number already exists, the "create" silently becomes an add-to-groups on the existing record instead of creating a duplicate row. | `IPeople.cs → CreateUser`, `PeopleManager.cs → CreateUser` | [CODE] |
| CW-M01-033 | Load / search people | Staff | By id, ids, student number, username (via `IAdminPeople`), free-text name/student-no search (`FindStudentBySearchString`, `FindUserGroupObjectBySearchString` — searches people *and* groups, split on comma for "Last, First"). | `IPeople.cs`, `PeopleManager.cs → LoadPerson*, FindStudentBySearchString, FindUserGroupObjectBySearchString` | [CODE] |
| CW-M01-034 | Update person | Staff | `UpdateUser` updates name fields and (optionally) reconciles group memberships to match the supplied `Groups` list (diff + add/remove). | `IPeople.cs → UpdateUser`, `PeopleManager.cs → UpdateUser` | [CODE] |
| CW-M01-035 | Soft delete / reactivate person | Staff | `DeleteUser(PersonId, JustDeactivate)` and `UnDeleteUser` toggle `people.isactive`; `LoadDeletedAccounts` lists deactivated accounts, optionally scoped to groups. | `IPeople.cs`, `PeopleManager.cs → DeleteUser/UnDeleteUser/LoadDeletedAccounts` | [CODE] |
| CW-M01-036 | Permanently delete students | Admin | `PermanentlyDeleteStudents` — hard delete, distinct from the soft-delete above; rolls back entirely on failure. | `StudentManagementManager.cs → PermanentlyDeleteStudents` | [CODE] |
| CW-M01-037 | Group CRUD | Admin | Create/update/delete a `Group`; delete is blocked while the group still has members. | `IPeople.cs`, `IAdminGroup.cs`/`AdminGroupManager.cs → CreateGroup/UpdateGroup/DeleteGroup` | [CODE] |
| CW-M01-038 | Group container management & ordering | Admin | Groups are organized under "containers" (by shared `FullDescription`); containers can be renamed, groups reordered within/behind containers. | `AdminGroupManager.cs → LoadAllGroupsAndContainers/UpdateGroupContainerTitle/UpdateGroupsOrders` | [CODE] |
| CW-M01-039 | Group membership management | Admin | Add/remove members by person id list; load members (optionally only deactivated accounts); member-count check used by delete-guard above. | `AdminGroupManager.cs → AddMembersToGroup/RemoveMembersFromGroup/LoadGroupMembers`, `PeopleManager.cs → AddUserToGroups/RemoveUserFromGroups` | [CODE] |
| CW-M01-040 | Visibility-scoped people lists | Staff | "Which students/staff/rooms/resources can I see" is computed per caller from `SETTING_GroupWith*ForDropList` settings (+ a raw-SQL variant for students) and a "use restrictive defaults" toggle, then cached per-user for the session. | `PeopleManager.cs → LoadAllowed{Student,Staff,Room,Resource}Pids, LoadStudents/LoadStaff/LoadRooms/LoadResources` | [CODE] |
| CW-M01-041 | Group-by-title lookup (notetaker/tutor rosters etc.) | System | `LoadUsersByGroupTitle`/`LoadusersByGroupTitleAndPersonIdList` resolve a named group (with a fallback alternate title) and return its members — used by other modules to find e.g. "all tutors". | `IPeopleGroup.cs`, `PeopleGroupManager.cs → LoadUsersByGroupTitle` | [CODE] |
| CW-M01-042 | Bulk cache warm/seed (MSMQ) | System | One-way `LoadAllUserObjectsIntoCache` service — pre-populates the all-people cache for a separate MSMQ-based consumer. | `IPeopleCache.cs` | [CODE] |
| CW-M01-043 | Staff common info (email/phone/title) | Staff | Load/update a staff member's contact info and job title; option to update just email+phone without touching other fields. | `IStaffCommonInfo.cs`, `StaffCommonInfoManager.cs → UpdateCommonInfo` | [CODE] |
| CW-M01-044 | Staff e-signature storage | Staff | Staff can upload/store a signature image (as a per-staff dynamic-form field, control id resolved via setting), retrieved for letter/mail-merge generation; counsellors can also store a signature *on behalf of* an assigned advisor. | `StaffCommonInfoManager.cs → {Save,Load}StaffStoredSignature*, {Save,Load}AssignedAdvisorSignature*` | [CODE] |
| CW-M01-045 | Create/update staff with common info + group | Admin | `CreateStaffWithCommonInfo`/`UpdateStaffWithCommonInfo` validate required fields then create the person and optionally add to a named group. | `StaffCommonInfoManager.cs → CreateStaffWithCommonInfo/ValidateStaffWithCommonInfo` | [CODE] |
| CW-M01-046 | Staff lookup by email/group | System/Staff | `LoadStaffByEmail`, `LoadStaffWithCommonInfoByGroupTitle<T>`. | `StaffCommonInfoManager.cs` | [CODE] |
| CW-M01-047 | Student common info (counsellor, DOB, gender, email opt-in) | Staff | Load a student's assigned counsellor + contact fields; `OkToEmail` flag gates bulk communications (see M09/M17). | `IStudentCommonInfo.cs`, `StudentCommonInfoManager.cs → LoadStudentCommonInfo` | [CODE] |
| CW-M01-048 | Student lookup by email (via dynamic field) | System | Looks up the dynamic-form control configured as "the email field" (`SETTING_EmailControlID`) and queries per-student data for a match — i.e. "email" isn't a fixed column, it's whatever field an admin configured. | `StudentCommonInfoManager.cs → LoadStudentByEmailAddress` | [CODE] |
| CW-M01-049 | "My students" (caseload) view | Staff (counsellor) | Students a counsellor has appointments with and/or is the assigned advisor for, within a date range, with cancelled/no-show appointment filters. | `IStudentCommonInfo.cs`, `StudentCommonInfoManager.cs → LoadMyStudents` (`sp_Students_MyStudents`) | [CODE] |
| CW-M01-050 | Student summary (info + appointments) | Staff | One combined read of a student's common info plus their appointments. | `StudentManagementManager.cs → LoadStudentSummary` | [CODE] |
| CW-M01-051 | Active-students report feed | Staff | `LoadActiveStudents(startDate,endDate)` via stored proc `ActiveStudentPids`. | `StudentManagementManager.cs → LoadActiveStudents` | [CODE] |
| CW-M01-052 | Student-number lookup | System | `LoadStudentNumber(PersonId)`; `GetTempStudentNumber` mints a placeholder number (via a disposable `uniqueids` row, or a GUID fallback) for accounts created without a real one. | `StudentManagementManager.cs`, `PeopleManager.cs → GetTempStudentNumber` | [CODE] |
| CW-M01-053 | Duplicate-student detection | Staff/Admin | Scans all students for (a) exact student-number collisions between different person ids and (b) near-duplicate full names (edit distance < 3), returning ranked candidate pairs. | `IMergeDuplicateStudent.cs → FindPotentialDuplicateStudents`, `MergeDuplicateStudentManager.cs → FindPotentialDuplicateStudents` | [CODE] |
| CW-M01-054 | Duplicate-student merge preview | Staff/Admin | Loads each candidate's appointments/courses/per-student dynamic-form data and diffs the dynamic-form values so staff can pick which value survives per field. | `MergeDuplicateStudentManager.cs → LoadDuplicateStudentPreviewInfo/GetDuplicateStudentPreviewInfo` | [CODE] |
| CW-M01-055 | Duplicate-student merge execution | Staff/Admin | Picks a surviving record (optionally correcting its student number), re-points per-field dynamic data, merges dynamic data, course registrations, appointments, service-provider requests, cases and group memberships from the losing record onto the surviving one, merges activation history, then deletes the losing person. | `IMergeDuplicateStudent.cs → MergeDuplicateStudents`, `MergeDuplicateStudentManager.cs → MergeDuplicateStudents` | [CODE] |
| CW-M01-056 | Logged-in user's dashboard cards | Student/Staff | Loads a role-filtered, parallel-executed set of dashboard "cards" (Announcements, Notifications, MyAccount, VetsApplications[Student/Staff variants], ReportsStaff) for the currently authenticated person; card types are discovered via reflection (`CardLoader<Type>`) and filtered by the caller's core-group membership. | `ICardHub.cs → LoadLoggedInUsersCardsAsync`, `Common.Core/Cards/CardManager.cs` | [CODE] |
| CW-M01-057 | Configured login method (SSO mode switch) | Admin | `GetLoginMethod`/`SetLoginMethod` on the misc-settings service control which SSO mode(s) are active system-wide. | `IMiscTableSettings.cs → Get/SetLoginMethod`, `eLoginMethod`/`eLoginMethodDTO` | [CODE] |

## Business rules

1. Authentication providers are tried in the configured `OrderId` sequence and stop at the first success; a disabled
   (`IsDisabled`) provider is skipped entirely. `[CODE]` (`ClockWorkAuthenticationManager.SetupAuthenticationToDoList`)
2. Native ClockWork password check against `userinfo`: if the stored row's `IsEncrypted` flag is false, the hashing
   provider's `ValidatePassword` is used; if that call throws, the code falls back to literal string equality — so a
   corrupt/mismatched hash format degrades to a plaintext comparison rather than failing closed. `[CODE]` (`UserDAO.ValidateUserPassword`)
   — flagged as a security observation, see Pain points.
3. Active-Directory login can be configured to **not** fall back to the native ClockWork password check
   (`DontAllowFallbackToClockWorkUsernamePasswordCheck`); when set, an AD failure is final. `[CODE]` (`MembershipManager._TryLogon`)
4. A person record is only matched as a duplicate-create target by exact, case-insensitive student number; `CreateUser`
   never creates two active people with the same student number — it silently converts the second "create" into a
   group-membership add on the existing record. `[CODE]` (`PeopleManager.CreateUser`)
5. A group cannot be deleted while it has one or more members (`AbortedDueToRuleBreak`). `[CODE]` (`AdminGroupManager.DeleteGroup`)
6. Group id `10` is a hard-coded "admin" bypass: `PeopleGroupManager.IsAdmin`/`HasManageUserRoomPermissions` both short-circuit
   to "allowed" for anyone in group 10, before any permission-table lookup. `[CODE]`
7. Most `UserAccount`/people-admin operations require `HasManageUserRoomPermissions`: true if the target is group-10 admin,
   **or** the caller has `UseAdminProgram` **and** (`Admin_UsersResources` **or** `Admin_ManageStudents`). `[CODE]` (`PeopleGroupManager.HasManageUserRoomPermissions`)
8. Password-policy character-class checks (`MinimumLength{Lowercase,Uppercase,SpecialCharacter,Numeric}`) are only enforced
   if `EnforcePasswordPolicy` is true and a configured minimum is ≥ 1; a minimum of 0 or less for an individual class means
   that class is never checked. `[CODE]` (`UserAccountManager.CheckPasswordRequirement`)
9. "Login as another user" and admin password reset both require the *caller's* session to carry Role id `10` — looked up
   from the already-authenticated ticket, not re-checked against the live DB per call. `[CODE]` (`MembershipManager.TryLogon`/`ChangeUserPasswordByAdmin`)
10. Desktop-client sessions idle out after 8 hours of inactivity and are hard-capped at 2 days of total lifetime, whichever
    comes first; `Authenticate(ticket)` refreshes the idle clock on every successful check. `[CODE]` (`MembershipManager` constants + `Authenticate`)
11. Concurrent-session licensing is counted by **distinct client IP**, not by distinct logged-in user — two sessions from
    the same IP count once. `[CODE]` (`AuthenticationSessionAdapter`/`GetAllSessionsWithDistinctIpAddress` via `SetTokenGrantedStatus`)
12. A duplicate-student merge always keeps one `PersonId` and deletes the other; which one survives is caller-chosen
    (`eDuplicateItemToUse`), and the student number can be corrected as part of the same operation. Appointments, course
    registrations, service-provider requests, cases, dynamic-form data, group memberships and activation history are all
    re-pointed to the surviving id before the losing person is deleted. `[CODE]` (`MergeDuplicateStudentManager.MergeDuplicateStudents`)
13. Duplicate-student *candidates* are found two ways: exact (case-insensitive) student-number collision between different
    person ids, or a full-name Levenshtein edit distance under 3 — the latter is a name-similarity heuristic, not a
    guaranteed duplicate. `[CODE]` (`MergeDuplicateStudentManager.FindPotentialDuplicateStudents`)
14. Dashboard cards are filtered to the caller by `eCoreGroup` membership via a `CardTypeAttribute`; a card whose allowed
    groups include `Unknown` is shown to everyone (used for Announcements/Notifications/MyAccount). `[CODE]` (`eCardType`, `CardManager.GetPreferredAndAllowedCardTypesForUser`)
15. "Email address" for a student is not a fixed database column read by this module — it is resolved through whichever
    dynamic-form control the `SETTING_EmailControlID` setting points at. `[CODE]` (`StudentCommonInfoManager.LoadStudentByEmailAddress`)
16. **Staff contact info (email/phone/title/signature) is likewise not a fixed column** — `CommonStaff`/`CommonStaffByGroup`
    look up the controlling control-id from `settingsgroups` (codes 428=email, 429=phone, 443=title, 99719=signature,
    taking the most group-specific row via `ORDER BY groupid DESC`) and join `otherinfops`/`imageinfops` on that id,
    also returning a per-field `IsEncrypted` flag sourced from `dynamiccontrols.setting3`. This is the same
    control-id-indirection pattern as Business rule 15, now confirmed for staff as well as students.
    `[CODE: stored procedures dbo.CommonStaff, dbo.CommonStaffByGroup]`
17. **"Staff contact field via configurable control id" has at least three non-unified live implementations.** The
    `Staff` and `staffinfo` views (both unchanged since 2012) resolve the control id from `settingsgroups` with no
    group-precedence ordering and read `OtherInfoPS`/the legacy `perstudentdata2` table respectively; `CommonStaff`/
    `CommonStaffByGroup` (both created 2026-10-08) read `otherinfops`/`imageinfops` and do apply `ORDER BY groupid
    DESC`. The brand-new `Messaging_Users` view (also created 2026-10-08) still joins to the legacy `staffinfo` view
    for email/phone rather than to the newer procedures — i.e. even the newest code didn't converge on one mechanism.
    `[CODE: views dbo.Staff, dbo.staffinfo, dbo.Messaging_Users; stored procedures dbo.CommonStaff, dbo.CommonStaffByGroup]`
18. **`Messaging_Users` is a VIEW, not a table** (`FROM People u INNER JOIN userinfo ... LEFT OUTER JOIN staffinfo ...
    WHERE u.isactive=1`) — resolves the discrepancy flagged for this pass; db-objects-referenced.md's "table" label
    reflects what a C#-only read of `UserDAO` could tell (a `SELECT ... FROM Messaging_Users` looks identical whether
    hitting a table or a view). Deactivated accounts are excluded from it entirely. `[CODE: view dbo.Messaging_Users]`
19. **The "active student" definition is admin-overridable at the DB layer.** `ActiveStudentPids` and its newer
    table-valued-function equivalent `ActiveStudentPersonIds` (which generalizes the same logic to an arbitrary
    `@studentGroupId`, not just the Students group, and also matches the appointment-type-group's description against
    that group id) both read a single `misc` row (code 1300 = `eMiscCode.ActiveStudentsDefinitionCode`) holding a
    3-character flag string that independently toggles whether "active" means added-in-range, had qualifying
    appointment attendance in-range, and/or has an overlapping course registration — silently overriding the
    procedure/function's own default parameters when the flag is set. `ActiveStudentPersonIds` delegates its final
    result through `ActiveStudentPersonIdsCustomFilter`, a table-valued function that is a deliberate, currently-unmodified
    passthrough extension hook (same "DB-layer override point" pattern already found in M02's `LoadUserSettings`).
    `[CODE: stored procedure dbo.ActiveStudentPids; functions dbo.ActiveStudentPersonIds, dbo.ActiveStudentPersonIdsCustomFilter]`
20. **"Permanently delete students" (CW-M01-036) is a ~70-table cascading hard delete, invisible from the C#-only
    pass.** `StudentManagementDAO.PermanentlyDeleteStudents` wraps all target students in one DB transaction and, per
    student: (a) runs `EXEC sp_DATABASE_DeleteStudent @pid`, which calls the generic, existence-checked
    `sp_DATABASE_DeleteStudentData @pid,@tablename,@colname` helper once per table across nearly every other module
    (accommodations, alt-format, exam/test, availability, notetaking, permissions/settings, service-provider requests,
    student files, tasks, workshops, mail/messaging, and several `archive_*`/`*Archive2` tables), then deletes any
    `files` rows referenced by the student's file-upload dynamic-form answers, then finally `DELETE FROM people`; and
    (b) inserts one row into `generallog` (logtype=99) holding an encrypted, partially-obfuscated name string (first
    initial of first/middle/last name + first 3 characters of student number) before the batch commits — a minimal
    forensic trace of who was deleted and by whom (`whodidit`=`OpContext.WhoAmI`). Both procedures are actively called
    from `StudentManagementDAO.cs`, not DBA-only tooling. `[CODE: stored procedures dbo.sp_DATABASE_DeleteStudent,
    dbo.sp_DATABASE_DeleteStudentData; Common.DAO.Impl/People/StudentManagementDAO.cs]`
21. `sp_DATABASE_DeleteStudent`'s table list omits `UserLogins` — a permanently-deleted student who ever logged into
    the desktop client leaves an orphaned `UserLogins` row behind (harmless in practice since no FK enforces
    referential integrity there either). `[CODE: stored procedure dbo.sp_DATABASE_DeleteStudent]`

## Data model

Core entities (Entities tree unless noted). Field lists are representative, not exhaustive — see source for full shape.

| Entity | Domain | Key fields | Notes |
|---|---|---|---|
| `PersonBase` | People | PersonId, FirstName, MiddleName, LastName, Student_no, CoreGroup, Groups, IsActivated | The universal person row; `CoreGroup` is a bit-combinable enum (Students/Staff/Rooms/Resources/Tutors/Admin). |
| `BasicPerson` | People | PersonId, FirstName, MiddleName, LastName, StudentNumber | Lightweight projection. |
| `StaffCommonInfo` | People | PersonId, Email, Phone, Title, SignatureDataId | 1:1 with a staff `PersonBase`. |
| `StudentCommonInfo` | People | PersonId, Email, OkToEmail, AssignedCounsellor(+contact fields), Phone, DateOfBirth, Gender | 1:1 with a student `PersonBase`. |
| `Group` | People | GroupId, Description, FullDescription (container), VisibleInCalendar, OrderNum | `FullDescription` groups multiple `Group`s into a UI "container". |
| `UserGroupObject` / `UserGroupObjectId` | People | ObjectId(Type+Id), DisplayName, Person | Generic handle used by search results that can be a person *or* a group. |
| `User` | Membership | UserId, FirstName, LastName, Name(=Id), Roles, AuthenticationSession, RequirePasswordChange | The WinForms-client in-memory login/session principal — distinct from `PersonBase`. |
| `Role` | Membership | Id, Name | Role id `10` = admin (hard-coded check). |
| `AuthenticationSession` | Membership | Id(Guid), IssuedOn, LastCheckedTime, NeverExpires, User, ClientParameters, TokenStatus | Persisted to `ClockWorkServer_AuthenticationSession`. |
| `AuthTicket` | Membership | IsValid, IsSessionBased, SessionTicket, Username, User | Returned to the desktop client on `Authenticate`. |
| `LogonUserInfo` | Membership | Firstname, Lastname, Username(=Id) | Shown to an over-licence caller as "who else is logged on." |
| `PasswordPolicy` | UserAccount | MinimumLength{Total,Lowercase,Uppercase,SpecialCharacter,Numeric}, NumPreviousPasswordsCantUse, AutoPasswordExpiryNumDays, MaxFailedAttempts, LockoutDurationMinutes, EnforcePasswordPolicy | `NumPreviousPasswordsCantUse`, `MaxFailedAttempts`, `LockoutDurationMinutes` are **not observed to be enforced anywhere** in the code read — see Pain points. |
| `UserInfoPassword` | UserAccount | PersonId, UserName, Password, RequiresPasswordChange, LastPasswordChangeDate, PasswordExpiryDate, IsEncrypted | Maps to table `userinfo`. |
| `LoginInfo` | UserAccount | PersonId, LoginDate, Ip, ClockWorkVersion, NetVersions | Maps to table `UserLogins` (self-healing — DAO checks the table exists first). |
| `ClockWorkUser` | Authentication | Username, StudentNumber, ClockWorkPid/Iid/Nid/AltContactId | The resolved-identity result of SSO lookup; up to 4 different internal ids can be populated depending on which actor types matched. |
| `AuthorizationContext`/`AuthorizationContextItem` | Authentication | ContextItemType(Staff/Student/Notetaking/Instructor/AlternateContact), LookupMethod, LookupMethodCid, UsernamePostfix, OrderId | Admin-configured — which actor types to try resolving, in what order, by what lookup method. |
| `AuthenticationContext`/`AuthenticationContextItem` | Authentication | ContextItemType(ClockWork/Ldap/ActiveDirectory/CAS/Shibboleth/Portal/PortalGuard/Adfs), Args, OrderId, IsDisabled | Admin-configured — which SSO providers are active, in what order. |
| `LdapConnectionInfo` | Authentication | ServerName, Port, LookupAttribute, Domain, AuthType, SSL/TLS, IsDoubleBinding, IsActiveDirectory, Pre*(double-binding) | Full LDAP/AD bind configuration. |
| `CASAuthenticationOptions` / `CASAuthenticationResult` | Authentication | CASServiceValidateUrl/CASLoginUrl/CASLogoutUrl; IsAuthenticated/UserName/ReturnAttributes | |
| `AdfsParameters` / `AdfsAuthenticationResult` | Authentication | IssuerName, UriToken, StoreLocation/Name, CertificateThumbprint; IsAuthenticated/ClaimEntries | |
| `ClockWorkHashAuthentication`/`HashAuthentication` | Authentication | Username, StampTime, Seed, HashValue(+SecretKey) | Shared-secret hash-token auth payloads. |
| `CardInfo` / `CardLayout` / `CardInfoVetsApplicationsStudent` | Cards | Layout; (subtype) CardInfo→VetsStudentCardInfo | Base + one observed specialization; other `eCardType` values presumably have sibling `CardInfo*` subclasses not enumerated here. |
| `DuplicateStudent` / `DuplicateStudentSet` / `PotentialDuplicateStudentSet` | MergeDuplicates (Students) | Student, PerStudentDataItems, Appointments, Courses / Student1, Student2, CorrectStudentNumber, StudentToKeep, DuplicateDataItems / EditDistance | See Pain points re: module-fit of the *Courses* half of `MergeDuplicates`. |

### ER diagram

Confirmed against the live schema export (`FeatureMap/data-model/db-export/`). Solid FK-backed edges are labelled with
the real constraint name; edges with **no declared FK** (table names only line up by convention) are labelled
"naming convention only." `[CODE: live schema export]`

```mermaid
erDiagram
    PEOPLE ||--o{ PEOPLEGROUPS : "PersonID (FK_PeopleGroups_People)"
    GROUPS ||--o{ PEOPLEGROUPS : "GroupID (FK_PeopleGroups_Groups)"
    PEOPLE ||--o{ USERINFO : "personid (FK_userinfo_People) -- 0..n per person"
    PEOPLE ||--o{ PEOPLEDATESADDED : "personID + whoAdded (FK x2: FK_PeopleDatesAdded_People/_People1)"
    PEOPLE ||--o{ PEOPLEPREVIOUSYEARS : "personid (FK_PeoplePreviousYears_People)"
    PEOPLE ||--o| DATETIMEINFOACCOMMODATIONPS : "PersonID (FK_DateTimeInfoAccommodationPS_People) -- M04-owned table, read here for email/expiry-cid lookups"
    PEOPLE ||--o| USERLOGINS : "PersonId -- naming convention only, NO declared FK"
    PEOPLE ||--o| CLOCKWORKSERVER_AUTHENTICATIONSESSION : "no linking column at all -- session keys off an encrypted Username blob, not PersonID"

    PEOPLE {
        int PersonID PK
        varbinary firstName "encrypted at rest"
        varbinary lastName "encrypted at rest"
        varbinary student_no "encrypted at rest"
        varbinary middleName "encrypted at rest, nullable"
        bit isActive
        datetime dateAdded
    }
    GROUPS {
        int GroupID PK
        varchar description
        bit isPrimary
        bit viewAppsVisible
        varchar fullDescription "UI 'container' grouping -- string match only, no FK"
        int ordernum
    }
    PEOPLEGROUPS {
        int PersonGroupID PK
        int GroupID FK
        int PersonID FK
        bit isPrimaryGroup
        tinyint ordernum
    }
    USERINFO {
        varbinary username PK "IX_username is the real PK, NOT personid"
        varbinary pass
        int personid FK
        bit requirepasswordchange
        datetime lastpasswordchangedate
        datetime passwordexpirydate
        bit isencrypted
    }
    USERLOGINS {
        int PersonId PK "PK IS the person id: one upsert row per person, not a history log"
        datetime LoginDate
        varbinary ip
        varchar ClockWorkVersion
        varchar NetVersion
    }
    PEOPLEDATESADDED {
        int PeopleDatesAddedID PK
        int personID FK
        datetime dateAdded
        int whoAdded FK
    }
    PEOPLEPREVIOUSYEARS {
        int peoplePreviousYearsID PK
        int personid FK
        datetime dateactive "read, UNION'd with People.dateAdded, by view StudentActivationDates"
    }
    DATETIMEINFOACCOMMODATIONPS {
        int DataID PK
        int PersonID FK
        int ControlID FK
        datetime controlValue
        datetime expirydate
    }
    CLOCKWORKSERVER_AUTHENTICATIONSESSION {
        varchar ID PK "varchar(50), not a GUID-typed column"
        datetime IssuedOn
        bit NeverExpires
        varbinary Username "encrypted/binary -- no FK to People possible"
        varbinary ClientParameters
    }
```

**Footnotes (all `[CODE: live schema export]` unless noted):**
- **`Messaging_Users` is confirmed a VIEW, not a base table** — `CREATE VIEW [Messaging_Users] ... FROM People u INNER
  JOIN userinfo ui ON u.PersonID=ui.personid LEFT OUTER JOIN staffinfo si ON si.personid=u.PersonID WHERE u.isactive=1`.
  It is not drawn as an ER box above because it's derived, not stored; db-objects-referenced.md's existing "table" label
  for it (from the C#-only pass, which can't distinguish a view from a table through `SELECT ... FROM Messaging_Users`)
  is superseded by this finding. Deactivated people disappear from it entirely (`WHERE u.isactive=1`). `[CODE: view dbo.Messaging_Users]`
- **`common` and `perstudentdata`** — the two tables `StudentCommonInfoManager.LoadStudentCommonInfo`
  (`QS_COMMON_INFO`) and `.LoadStudentByEmailAddress` (`QS_STUDENT_BY_EMAIL`) query directly by inline SQL — **do not
  exist anywhere in the live schema export**, under any schema, exact name or near-variant. See Open questions #8.
- **People's PII columns are stored `varbinary` (encrypted), not plain text** — `firstName`/`lastName`/`student_no`/
  `middleName` are all `varbinary`. Not visible from the C#-only pass (the entity-level `PersonBase.FirstName` etc. are
  plain `string` after the DAO decrypts them).
- Hard-coded core-group ids, confirmed via views `peoplestudents`/`Staff`: **1 = Students, 2 = Staff, 3 = Rooms,
  4 = Resources** (in addition to the already-documented `10` = Admin bypass).
- `UserLogins`/`ClockWorkServer_AuthenticationSession` relationships to `People` are **naming-convention only** — no
  FK exists (and `AuthenticationSession` doesn't even have a `PersonID`-shaped column to put one on).

### Entity <-> table mapping

Entities from `01-domain-inventory.md`'s People/Membership/UserAccount/Authentication/Cards/MergeDuplicates(Students)
rows, against the confirmed live table(s)/view(s). `[CODE: live schema export]` unless noted.

| Entity (domain) | Live table(s)/view(s) | Notes |
|---|---|---|
| `PersonBase`/`BasicPerson` (People) | `People` | PK `PersonID`; PII columns `varbinary` (encrypted). |
| `Group`/`UserGroupObject` (People) | `Groups`, `PeopleGroups` | Many-to-many via declared FKs; `FullDescription` "container" grouping is string-match only. |
| `StaffCommonInfo` (People) | **No dedicated table.** Resolved at query time via `otherinfops`/`imageinfops` (control-ids from `settingsgroups` codes 428/429/443/99719, per `CommonStaff`/`CommonStaffByGroup`) **or** via legacy `perstudentdata2` (per view `staffinfo`) | Two non-unified live mechanisms — see Business rules 16-17. |
| `StudentCommonInfo` (People) | Expected `common` + `perstudentdata` per inline SQL — **neither exists in the live schema export** | `[NEEDS-HUMAN]` — see Open questions #8. |
| `User`/`Role`/`AuthTicket`/`LogonUserInfo` (Membership) | No dedicated table; `Role.Id==10` is a hard-coded constant, not a row | In-memory/session constructs only. |
| `AuthenticationSession` (Membership) | `ClockWorkServer_AuthenticationSession` | PK `ID` (varchar(50)); no FK to `People` — linked only via an encrypted `Username` blob; 0 live rows (see Open questions #6). |
| `UserInfoPassword` (UserAccount) | `userinfo` | PK is `username`, not `personid` — confirms 0..n credentials per person; 89 live rows against 7,058 `People` rows. |
| `LoginInfo` (UserAccount) | `UserLogins` | PK is `PersonId` itself — confirms the upsert-per-person design (CW-M01-031); no declared FK to `People`; 71 live rows total. |
| `PasswordPolicy` (UserAccount) | None — persisted via the generic misc-setting store (CW-M01-029), not a dedicated table | Consistent with prior finding. |
| `DuplicateStudent`/`DuplicateStudentSet`/`PotentialDuplicateStudentSet` (MergeDuplicates) | Computed at query time from `People`/`PeopleGroups` + name edit-distance; no dedicated table | |
| `CardInfo`/`CardLayout` (Cards) | None found — reflection-driven, no DB backing | |
| *(cross-ref)* "active student" feed (CW-M01-051) | `ActiveStudentPids` (proc, 2013) / `ActiveStudentPersonIds` (TVF, 2026) | Both gated by `misc` row 1300 — see Business rule 19. |
| *(cross-ref)* `Messaging_Users` (M01 `UserDAO` + M09 DropBox) | VIEW over `People`+`userinfo`+`staffinfo` | Confirmed VIEW, not a table. |

## Statuses and state machines

### `eSessionTokenStatus` (desktop-client session, `[Flags]`)

Only two values; not really a multi-step lifecycle so much as a point-in-time licence-capacity flag recomputed on every
`Authenticate`/`GetAuthTicket` call.

```mermaid
stateDiagram-v2
    [*] --> BelowConcurrentUserLimit : session created/refreshed, distinct-IP sessions <= CAL seats
    [*] --> AboveConcurrentUserLimit : session created/refreshed, distinct-IP sessions > CAL seats
    BelowConcurrentUserLimit --> AboveConcurrentUserLimit : seat count later exceeded
    AboveConcurrentUserLimit --> BelowConcurrentUserLimit : seat count later drops
```

### Desktop-client session lifecycle (derived from `MembershipManager`, not a single enum but an explicit state machine in code)

```mermaid
stateDiagram-v2
    [*] --> Active : TryLogon succeeds (native/AD/hash) -> AuthenticationSession created
    Active --> Active : Authenticate(ticket) before idle timeout -> LastCheckedTime refreshed
    Active --> Expired : idle > 8h (TokenMaxIdleTimeInterval) OR age > 2d (TokenMaxLifeTimeInterval)
    Active --> LoggedOut : Logout(ticket) called explicitly
    Expired --> [*] : session + cache row deleted (RemoveExpiredSessions / on next Authenticate)
    LoggedOut --> [*] : session + cache row deleted immediately
```

### Account active/deactivated (people.isactive)

```mermaid
stateDiagram-v2
    [*] --> Active : CreateUser
    Active --> Deactivated : DeleteUser(pid, JustDeactivate=true)
    Deactivated --> Active : UnDeleteUser
    Active --> PermanentlyDeleted : StudentManagementManager.PermanentlyDeleteStudents
    Deactivated --> PermanentlyDeleted : StudentManagementManager.PermanentlyDeleteStudents
    PermanentlyDeleted --> [*]
```

### `eAuthenticationContextItemType` (admin-configured SSO provider list — not a per-login state machine, but the full option set)

Unknown(hidden) · ClockWork · Ldap · ActiveDirectory · CAS · Shibboleth · Portal · Custom (deprecated, hidden) · PortalGuard · Adfs
`[CODE]`

### `eAuthorizationContextItemType` (which actor tables to try resolving an authenticated external identity against)

Unknown=0, Staff=1, Student=2, (3=unused/reserved), Notetaking=4, Instructor=8, AlternateContact=16, Tutors=32 `[CODE]`

### `eLookupMethod` (how to match an external identity to an internal one, per actor type)

Default=0, ByUsername=1, ByStudentNumberOrEmployeeId=2, ByEmail=4, ByCustomField=8 `[CODE]`

## Workflows

### Web login (generic, multi-provider)

```mermaid
sequenceDiagram
    actor U as User
    participant LC as ClockWorkLoginControl
    participant WAM as WebAuthenticationAuthorizationWebClientManager
    participant CAM as ClockWorkAuthenticationManager (server)
    participant SSO as External SSO (LDAP/CAS/ADFS/PortalGuard)

    U->>LC: submit username + password (or page auto-attempts with env vars)
    LC->>WAM: TryToAuthenticateUser(username, password, args, groups)
    WAM->>CAM: AuthenticateAndAuthorizeUser(...)
    CAM->>CAM: build ordered provider list from LOGIN_AuthenticationContext
    loop each enabled provider, in OrderId order
        CAM->>SSO: attempt (native check / LDAP bind / CAS ticket validate / SAML / hash)
        SSO-->>CAM: success or failure
    end
    CAM->>CAM: optional post-authentication report can override result
    CAM->>CAM: LookupAuthenticatedUserInClockWork (resolve to PersonId/InstructorId/NotetakerId/AltContactId)
    CAM-->>WAM: AuthenticationAndAuthorizationResult
    WAM->>WAM: SetCurrentClockWorkIdentity (ASP.NET session + Identity cookie)
    WAM-->>LC: PassedAuthentication true/false
    LC-->>U: redirect to default.aspx (success) or re-show form with failure message
```

### Duplicate-student merge

```mermaid
sequenceDiagram
    actor Staff
    participant MDS as MergeDuplicateStudentManager
    participant PM as PeopleManager
    participant Other as Appointment/Course/ServiceRequest/Case managers

    Staff->>MDS: FindPotentialDuplicateStudents(GroupId)
    MDS-->>Staff: ranked PotentialDuplicateStudentSet[] (exact snum match + name edit-distance<3)
    Staff->>MDS: LoadDuplicateStudentPreviewInfo(pair)
    MDS-->>Staff: side-by-side per-student dynamic-form field diffs
    Staff->>MDS: MergeDuplicateStudents(DuplicateStudentSet with per-field choices + survivor)
    MDS->>PM: UpdateUser (correct student number on survivor, if supplied)
    MDS->>Other: Merge{DynamicData,CourseRegistrations,Appointments,ServiceRequests,Cases}
    MDS->>PM: AddUserToGroups (carry over loser's group memberships)
    MDS->>PM: DeleteUser(loserPersonId, JustDeactivate=false... -> hard path via StudentActivationManager.MergeActivations)
    MDS-->>Staff: done
```

## Notifications and documents

- **Instructor login-problems email** — sent via `EmailClientManager.SendEmail(Setting.INSTRUCTOR_LoginProblems_Email, ...)`
  with course description + attempted username merged in; template/recipient fully configurable. `[CODE]`
- No other module-specific outbound notification was found in this module (password-reset emails, account-created emails,
  etc. were not located here — if they exist, they likely live in M17's mail-merge/TPMailMan engine and are triggered
  from elsewhere). `[NEEDS-HUMAN]`

## Permissions and settings

**Permissions** (`UserPermissionEnum`, enforced via `PeopleGroupManager`/`PermissionManager`, cross-cutting with M02):
- `UseAdminProgram` + (`Admin_UsersResources` **or** `Admin_ManageStudents`) — required for most People/UserAccount admin
  operations unless the caller is in group `10` (hard admin bypass). `[CODE]`
- `ViewScreen` / `ModifyScreen` / `CreateScreen` (parameterized by screen number) — generic screen-level gate checked by
  `PermissionClientManager` on the web tier. `[CODE]`
- Role id `10` (WinForms `Membership.Role`) — separate, session-ticket-based admin check used for impersonation and
  admin password resets; **not** the same mechanism as `UserPermissionEnum`/group-10 above (two parallel admin concepts). `[CODE]`

**Settings** (`Setting`/`eSettingCode`/`eMiscCode` keys read in this module):
| Key | Effect |
|---|---|
| `LOGIN_AuthenticationContext` | XML-serialized list of enabled SSO providers + order + per-provider args. |
| `LOGIN_AuthorizationContext` | XML-serialized list of actor types to resolve + lookup method + order. |
| `LOGIN_PostAuthenticationReport` | Report id whose result can override the final authentication outcome/identity fields. |
| `LOGIN_CollectCredentialsUrl` | External/legacy login URL; also parsed for the CAS `service` return URL. |
| `LOGIN_CAS_ServiceValidateUrl` | CAS `serviceValidate` endpoint. |
| `LOGIN_EnableVerboseLoggingForAuthenticationAuthorization` | Verbose trace logging through the whole auth pipeline. |
| `LOGIN_LoginFirstWithoutCredenntials` (sic) | Enables silent/transparent auth attempt before showing the login form. |
| `GENERAL_InPortalEnvironment` | Changes logout behaviour to close the browser window instead of redirecting. |
| `INSTRUCTOR_LoginProblems_Enabled` / `_Email` / `_Message` | Instructor login-problems feedback feature. |
| `MODULES_ENABLED_Instructor` / `_Notetaking(b)` / `_Veterans` | Post-login landing-page routing in `LoginS.aspx`. |
| `eMiscCode.LoginMethod` / `LdapSettings` | Legacy misc-code store for "is this an AD shop" + AD domain, read by the desktop-client login path. |
| `eSettingCode.SETTING_GroupWith{Student,Staff,Room,Resource,GroupIds}ForDropList[_SQL]` | Per-caller visibility scoping for people/group lists. |
| `eSettingCode.SETTING_Use_Restrictive_Default_Settings_and_Permissions` | Switches the above between "default to visible-in-calendar groups" and "default to nothing." |
| `eSettingCode.SETTING_EmailControlID` | Which dynamic-form control is "the" student email field. |
| `eLoginMethod` / `IMiscTableSettings.Get/SetLoginMethod` | System-wide SSO-mode switch exposed as its own tiny WCF service. |

## Integrations and jobs

- **LDAP/Active Directory** — outbound bind to an institution-configured directory server (§ CW-M01-002). `[CODE]`
- **CAS server** — outbound HTTPS `serviceValidate` call (§ CW-M01-003). `[CODE]`
- **ADFS** — SAML2 token/Artifact Binding validation against an institution ADFS endpoint (§ CW-M01-005). `[CODE]`
- **PortalGuard** — SAML request/response relay through `/user/misc/LoginPG.aspx` (§ CW-M01-006). `[CODE]`
- **Expired-session sweep** — `ServerExecutingContext`'s `ExpiredSessionsTimer` calls `MembershipManager.RemoveExpiredSessions()`
  on an interval (confirmed in Phase 1; this module supplies the logic it calls). `[CODE]`
- **MSMQ cache seeding** — `IPeopleCache.LoadAllUserObjectsIntoCache` is a one-way operation, implying an MSMQ or similar
  async consumer seeds/refreshes the people cache from outside the normal request path. `[INFERRED]`

## DB objects referenced

(Also to be merged centrally into `db-objects-referenced.md` — listed here per-module as instructed.)

| Object | Type | Used by (DAO) | R/W |
|---|---|---|---|
| `people` | table | PeopleDAO, StudentManagementDAO, UserAccountDAO (via `userinfo` join) | R/W |
| `peoplegroups` | table | PeopleDAO, PeopleGroupDAO, AdminGroupDAO, GroupDAO | R/W |
| `groups` / `Groups` | table | PeopleDAO, PeopleGroupDAO, AdminGroupDAO, GroupDAO | R/W |
| `common` | table **[NOT FOUND in live schema export — see Open questions #8]** | PeopleDAO (`QS_COMMON_INFO`) | R |
| `perstudentdata` | table **[NOT FOUND in live schema export — see Open questions #8]** | PeopleDAO (`QS_STUDENT_BY_EMAIL`) | R |
| `userinfo` | table (PK is `username`, not `personid` — confirmed 0..n credentials/person) | UserAccountDAO, UserDAO (Membership) | R/W |
| `Messaging_Users` | **view** (corrected from "table" — `CREATE VIEW` over `People`+`userinfo`+`staffinfo`, `WHERE isactive=1`) `[CODE: live schema export]` | UserDAO (Membership) — get-user/roles/exists lookups | R |
| `UserLogins` | table | UserLoginTrackingDAO | R/W (self-checks table existence first) |
| `peoplelastaddition` | table | PeopleDAO (`QS_LAST_PERSON_ADDED`) | R |
| `peopledatesadded` | table | PeopleDAO (insert on create), StudentActivationDAO (merge) | R/W |
| `peoplepreviousyears` | table | StudentActivationDAO (merge) | W |
| `uniqueids` | table | PeopleDAO (`GetTempStudentNumber`) | R/W (insert-then-delete scratch row) |
| `ClockWorkServer_AuthenticationSession` | table | AuthenticationSessionDAO | R/W |
| `DynamicScreenControls` / `DynamicControls` | table | PeopleDAO (`QS_STUDENT_ACCOMMODATION_EXPIRY_DATE`) | R |
| `DateTimeInfoAccommodationPS` | table | PeopleDAO (same) | R |
| `sp_Students_MyStudents` | stored proc | StudentCommonInfoDAO | R |
| `LoadPersonByPersonId` | stored proc | PeopleDAO | R |
| `LoadPersonsByPersonIds` | stored proc | PeopleDAO | R |
| `LoadPersonByStudentNumber` | stored proc | PeopleDAO | R |
| `CommonStaff` | stored proc | StaffCommonInfoDAO | R |
| `CommonStaffByGroup` | stored proc | StaffCommonInfoDAO | R |
| `ActiveStudentPids` | stored proc | StudentManagementDAO | R |
| `splitorderids` / `SplitOrderIDs` | table function | pervasive — converts a CSV id list into rows | R |
| `ActiveStudentPersonIds` | table-valued function (new, created 2026-10-08 — generalized successor to `ActiveStudentPids`) | not yet seen called from a C# site in this pass — confirmed only via live schema | R |
| `ActiveStudentPersonIdsCustomFilter` | table-valued function (unmodified passthrough override hook, since 2014) | called internally by `ActiveStudentPersonIds` | R |
| `CommonStaff` / `CommonStaffByGroup` | stored procs (re-created 2026-10-08; same names already listed above — definitions now confirmed, see Business rules 16-17) | StaffCommonInfoDAO | R |
| `sp_DATABASE_DeleteStudent` | stored proc (new finding — ~70-table cascading hard delete) | `StudentManagementDAO.PermanentlyDeleteStudents` | — (orchestrates deletes) |
| `sp_DATABASE_DeleteStudentData` | stored proc (new finding — generic existence-checked single-table/column deleter, called once per table by the above) | `StudentManagementDAO.PermanentlyDeleteStudents` | W (delete) |
| `generallog` | table (new finding — shared cross-module audit-log table; likely belongs conceptually to M21, documented here only because M01's hard-delete writes to it) | `StudentManagementDAO.PermanentlyDeleteStudents` (logtype=99) | W |
| `Staff` | view (new finding, unchanged since 2012 — see Business rule 17) | — (not yet matched to a C# call site in this pass) | R |
| `staffinfo` | view (new finding, unchanged since 2012 — reads legacy `perstudentdata2`, see Business rule 17) | consumed by `Messaging_Users` view | R |
| `perstudentdata2` | table (new finding — legacy generic per-person value store, `PersonID`/`ControlID`/`valtext`/`valbytes`/`valbytesisencrypted`; distinct from the not-found `perstudentdata`) | read by view `staffinfo` | R |
| `otherinfops` / `imageinfops` | tables (M04/M16-owned "*InfoPS" dynamic-forms family; read here by `CommonStaff`/`CommonStaffByGroup` for staff email/phone/title/signature) | — | R |
| `PeopleMinGroup` | view (new finding — `SELECT personid, MIN(groupid) FROM peoplegroups GROUP BY personid`) | not yet matched to a C# call site in this pass | R |
| `peoplestudents` | view (new finding — flattens each person's membership in hard-coded groups 1/2/3/4 into `studentgroup`/`staffgroup`/`roomgroup`/`resourcegroup` columns; confirms the 1=Students/2=Staff/3=Rooms/4=Resources id convention) | consumed by view `attendeesstudents` | R |
| `attendeesstudents` | view (new finding — joins `attendees`+`peoplestudents`; really an M05 Appointments concern, included here only because `peoplestudents` is M01-owned) | cross-ref M05 | R |
| `StudentActivationDates` | view (new finding — UNIONs `People.dateAdded` for current Students-group members with `PeoplePreviousYears.dateactive`, i.e. the full multi-year reactivation timeline for a student) | not yet matched to a C# call site in this pass | R |

## UI entry points

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/.../ctrls/ClockWorkLoginControl.cs` (user control) | all web roles | The one real login form; hosted by ~15 area-specific `*login.aspx` pages (student, staff, instructor, test, workshop2, notetaking (x2), tutoring (x2), vet, survey, forms, intake, appt, selfregc). Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../custom/login/LoginS.cs` (`custom/login/logins.aspx`) | all web roles | Default SSO-return landing page: attempts silent login, then routes to instructor/notetaker/vet/default home based on resolved identity + enabled modules. Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../user/misc/LoginSelect.cs` | all web roles | "Choose which login" chooser page when more than one login URL is configured per audience. Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../user/misc/LoginPG.cs` | all web roles | PortalGuard SAML relay page (auto-redirects, never actually seen by the user). Layout `[NEEDS-HUMAN]`. |
| `ClockWorkWeb/.../Controllers/AccountController.cs` (MVC) | all web roles | `Login`/`LogOff` MVC actions; `Login` just redirects into the WebForms login flow above — confirms the MVC/WebForms hybrid noted in Phase 1. |
| *(no web or WinForms UI found)* | admin | `IAdminPeople`/`IAdminGroup` (person-by-username lookup, group/container CRUD, membership management) have full WCF
contract + client-proxy + REST-manager stacks but **no caller was found** in `ClockWorkWeb`, `ClockWorkAPI`, or `DynamicScreens`
in this decompile — see Open questions. |
| *(desktop client, host project not in decompile)* | staff/admin | `MembershipManager`/`UserManager` (login, "login as", password reset) are consumed only via `Common.ClientManager.Core` proxies with no `.exe` host found — consistent with Phase 1 finding #1. |

## Open questions `[NEEDS-HUMAN]`

1. Where is the admin screen for managing people, groups and group containers (CW-M01-030, 037–039)? No consumer of
   `IAdminPeople`/`IAdminGroup` was found in any decompiled UI project. Confirm whether this is desktop-client-only
   (and thus in the missing `.exe` host) or has been retired.
2. Is any account-lockout actually enforced for the native ClockWork web/desktop login path? `PasswordPolicy.MaxFailedAttempts`
   /`LockoutDurationMinutes` exist as data fields with default values, but no counting/lockout logic was found consuming
   them outside the likely-dead ASP.NET Identity `ApplicationUserManager` path (see Pain points #2).
3. Confirm whether password-reset/account-created emails exist somewhere else in the system (M17?) — none were found
   triggered from this module.
4. Confirm whether `Veteran`-group `VetsApplicationStaffMyApplications`/`...UnassignedApplications`/`ReportsStaff` card types
   each have their own `CardInfo` subclass and `CardLoader<Type>` class with real content — only `CardInfo` (base) and
   `CardInfoVetsApplicationsStudent` were found among the 5 Cards entity files; the others may be thin/placeholder.
5. Confirm current production SSO mode(s) at UVic (LDAP/AD vs CAS vs ADFS vs Shibboleth vs native) to prioritize which
   provider's behaviour matters most for the rebuild. **Refined by live row counts** `[CODE: live schema export]`:
   `userinfo` (native ClockWork credential rows) has only **89** rows against **7,058** `People` rows — i.e. native
   login is plausible for well under 2% of accounts — which is consistent with (but doesn't by itself prove) an
   SSO-dominant deployment; still need staff confirmation of which provider(s) are actually enabled.
6. Confirm whether the WinForms desktop client (and therefore `Membership`/`AuthTicket`/"login as" impersonation) is still
   installed/used today — same open question raised at the Phase-1 level, directly relevant here since it's half of this
   module's login surface. **Refined by live data** `[CODE: live schema export]`: `ClockWorkServer_AuthenticationSession`
   (desktop-client sessions) has **0** live rows, and `UserLogins` (populated only by desktop-client logins per
   CW-M01-031) has only **71** rows in total; neither table appears in the `07-last-modified-dates.csv` export, so
   recency can't be independently confirmed from that file. These numbers are consistent with light-to-no current
   desktop-client usage but don't conclusively prove it's retired — still needs a direct staff answer.
7. **New** `[CODE]`+`[NEEDS-HUMAN]`: `common` and `perstudentdata` — the two tables `StudentCommonInfoManager.
   LoadStudentCommonInfo` (`QS_COMMON_INFO`) and `.LoadStudentByEmailAddress` (`QS_STUDENT_BY_EMAIL`) query directly
   by inline SQL — were searched for and **not found anywhere in the live schema export**, under any schema or
   near-variant name (the closest matches, `Common_FileStore`/`Common_FileType`, are unrelated file-storage tables;
   a `perstudentdata2` table does exist but is a different, legacy staff-contact store used only by view `staffinfo`
   — see Business rule 17). Confirm with staff whether `LoadStudentCommonInfo`/`LoadStudentByEmailAddress` (CW-M01-047/048)
   are genuinely dead/unreachable code in production today (would throw "Invalid object name" if ever executed against
   this database), whether they target a different database/connection than the one exported, or whether the tables
   were renamed at some point not reflected in the C# inline SQL.
8. **New** `[CODE]`+`[NEEDS-HUMAN]`: the live schema has FK `FK_People_NotetakeeInfo` defined with `People.PersonID` as
   the *referencing* column and `NotetakeeInfo.PersonID` (M13-owned) as the *referenced* column — i.e. as literally
   exported, every `People` row would need a matching `NotetakeeInfo` row. Live data contradicts this being actively
   enforced (`People`=7,058 rows, `NotetakeeInfo`=0 rows), so it is almost certainly unenforced (e.g. added
   `WITH NOCHECK` against pre-existing data) rather than a real invariant — but confirm with a DBA rather than assuming.

## Module-fit decisions (as requested)

**`Cards` → recommend reassigning to M22, not M01.** `ICardHub` exposes exactly one operation
(`LoadLoggedInUsersCardsAsync`), which is a generic, reflection-driven dashboard-widget *shell*: it takes whatever
`eCardType` values are enabled and allowed for the caller's `eCoreGroup`, and dynamically dispatches to a
`CardLoader<Type>` class for each one. The shell itself has no People/identity-specific logic beyond using the current
`OpContext.WhoAmI` and `PersonBase.Groups` — the same identity primitives every other module's permission checks use.
The actual *content* of each card (Vets applications, Reports) belongs to other modules (M15, M18); "Announcements",
"Notifications" and "MyAccount" are generic placeholders with no business logic found attached to them in this pass.
Documented here in full as instructed, but the dashboard-shell mechanism is a better fit for M22 (generic platform
infrastructure) than for person-identity management. `[CODE]`-based judgement call; not a hard either/or.

**`MergeDuplicates` → confirm M01 for the *Students* half; the *Courses* half belongs with M11/M19, not M01.**
`IMergeDuplicateStudent`/`MergeDuplicateStudentManager` is squarely a person-identity operation: it detects duplicate
*person* records (by student number / name similarity) and merges two `PersonBase` identities into one, directly calling
`PeopleManager.UpdateUser/AddUserToGroups/DeleteUser`. That supports the DTO-pass's M01 call over the Entities-pass's M22
call. However, the same `MergeDuplicates` *entity* folder also contains a parallel, unrelated `Courses` subtree
(`DuplicateCourse*`, `MergeDuplicateCoursesManager`) that detects/merges duplicate *course* records — a data-sync/SIS
cleanup concern with no connection to person identity at all. That half should be documented under M11 (Courses) or M19
(Data sync), not here. This module's Features/Business-rules/Data-model sections above cover the Students half only;
the Courses half is **not yet documented anywhere** and should be picked up by whichever of M11/M19 is written next.

## Pain points and improvement ideas

*(Observations only — labelled where the code itself shows the issue.)*

1. **Two independent "is this person logged in" mechanisms run in parallel on the web tier**: the ASP.NET session key
   `"identity"` (`ClockWorkIdentity`) and the ASP.NET Identity/OWIN cookie (`ApplicationCookie`, claims-based). 
   `CustomAuthorizeAttribute.AuthorizeCore` checks both and can show one authenticated while the other isn't, triggering
   an explicit `LogoutFromClockWork()` call to resync them. This doubles the session state that has to be kept consistent
   for no apparent functional benefit, since `ClockWorkUserStore`/`ApplicationUserManager` are themselves mostly
   `NotImplementedException` stubs. Observation, `[CODE]`.
2. **Password-policy fields that are defined but not enforced.** `PasswordPolicy.NumPreviousPasswordsCantUse`,
   `MaxFailedAttempts`, and `LockoutDurationMinutes` are modeled, have sensible defaults
   (`UserAccountManager.GetDefaultPasswordPolicy`), and are even exposed through `IUserAccount.UpdatePasswordPolicy` — but
   no code path that counts failed attempts, locks an account, or checks password history was found anywhere in
   `Common.Core`/`Common.DAO.Impl` for the native ClockWork credential path. The only *real* lockout implementation
   found (`ApplicationUserManager.Create`'s `UserLockoutEnabledByDefault`/5-attempts/5-minutes) sits on the ASP.NET
   Identity path that `ApplicationSignInManager.PasswordSignInAsync` bypasses by delegating straight to
   `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUser` — so that lockout logic likely never actually
   runs either. Net effect: brute-force protection on login may not exist in practice. Observation, `[CODE]`.
3. **Native password validation degrades to plaintext comparison on a hashing-provider exception**, rather than failing
   closed (`UserDAO.ValidateUserPassword`'s `catch` block). Observation, `[CODE]`.
4. **Two separate "is admin" concepts** — hard-coded group id `10` (`PeopleGroupManager.IsAdmin`) and WinForms `Role.Id==10`
   (`MembershipManager`) versus the general `UserPermissionEnum` permission table — are checked independently in different
   code paths for conceptually the same "is this an administrator" question, with group-10 membership acting as an
   unconditional bypass around the finer-grained permission checks everywhere it appears. Observation, `[CODE]`.
5. **`GetStudentAccommodationExpiryDate`/`IsStudentsAccommodationsExpired` on `IPeopleManager` are unimplemented**
   (`throw new NotImplementedException()`), despite being exposed on the `IPeople` contract
   (`IsStudentsAccommodationsExpired`). Any caller of that WCF operation today would get a server exception. Observation,
   `[CODE]`.
6. **`FindUserGroupObjectBySearchString`/`SearchForPersonObject` build their candidate lists by loading *all* people and
   groups into memory per call (`LoadAllUserObjects(true)` + `LoadGroups()`), then filtering client-side with LINQ** rather
   than pushing the search predicate into SQL — fine at small-institution scale, a likely bottleneck as the people table
   grows. Observation, `[CODE]`.
7. **No admin UI for group/person management was found anywhere in the decompiled web, WinForms-API, or DynamicScreens
   projects**, despite a full WCF contract + REST + client-proxy stack existing for it (`IAdminPeople`/`IAdminGroup`).
   Either this functionality is exclusively reachable from the (not-included) desktop-client host, or it is dead/retired
   functionality — worth confirming before deciding whether to carry it into a rebuild. Observation, `[CODE]`+`[NEEDS-HUMAN]`.
