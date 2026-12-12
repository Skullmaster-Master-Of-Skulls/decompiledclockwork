# Cross-cutting: Authentication

Status: done | Synthesized from: `modules/M01-people-accounts-identity.md` (primary source),
`modules/M12-instructor-portal.md` (instructor login confirmation), `modules/M02-permissions-settings.md`
(authn/authz handoff), `00-assembly-map.md` §1.2/§4/§5 (third-party/BCL confirmation).
This is a synthesis document — no new source code was read. Every claim below is already evidenced in the
cited module files; see those files for full method-level detail.

## Scope note: authentication vs. authorization

This document covers **authentication** only — establishing *who* a caller is (native credentials, SSO,
session/ticket issuance, external-identity resolution). It stops at the point where an identity becomes a
`PersonId`/`InstructorId`/`NotetakerId`/`AlternateContactId` in a `ClockWorkIdentity`/`User` object. What
that identity is then *allowed to do* — permission codes, settings-driven access, the person/group/everyone
resolution model, the three independent permission mechanisms M02 found — is out of scope here and belongs
to the separate `permissions-model.md` deliverable (M02 is the primary source for that document). The one
handoff point to note: once `ClockWorkAuthenticationManager.AuthenticateAndAuthorizeUser` resolves an
identity, every subsequent request-level check (`UseAdminProgram`, `ViewScreen`/`ModifyScreen`/
`CreateScreen`, `OldUserSetting` reads, the hard-coded group-10 bypass) operates purely on the resolved
`PersonId`/group membership — authentication and authorization are cleanly sequential in the request
pipeline even though (per M02) authorization itself is internally fragmented across three uncoordinated
mechanisms. `[CODE]` (`modules/M02-permissions-settings.md` §Actors, §Business rules 1/4)

## Authentication modes

Clockwork supports **nine** distinct authentication-provider types plus a native credential-hashing path,
all orchestrated through one pluggable pipeline (`ClockWorkAuthenticationManager`). Every mode is configured
as an `AuthenticationContextItem` inside the `LOGIN_AuthenticationContext` setting (XML-serialized list,
each item with an `OrderId` and an `IsDisabled` flag) — multiple modes can be enabled simultaneously and are
tried in order until one succeeds. `[CODE]` (`M01` CW-M01-010, `eAuthenticationContextItemType`)

| Mode | How it works | Configuration | Evidence |
|---|---|---|---|
| **Native ClockWork credentials** | Username+password checked against `userinfo` table. Hash algorithm selectable via `PasswordHashFactory` (ClockWorkDefault, MD5, SHA-256, HMAC-SHA1, PBKDF2); legacy rows can be stored unencrypted (`IsEncrypted=false`). | Per-user row in `userinfo`; no separate enable/disable setting — always available as the fallback/default path. | M01 CW-M01-001, `UserDAO.ValidateUserPassword` |
| **LDAP (generic LDAPv3)** | Binds to a configured directory server via BCL `System.DirectoryServices.Protocols`; supports single-bind, SSL/TLS, and "double binding" (service-account pre-bind then rebind-as-user). | `LdapConnectionInfo` (server, port, lookup attribute, domain, auth type, SSL/TLS, double-binding flag) embedded in the `AuthenticationContextItem`'s `Args`. | M01 CW-M01-002, `LdapManager.LdapLogin/IsAuthenticatedDoubleBinding` |
| **Active Directory** | Same LDAP code path with `IsActiveDirectory`/`activedirectory` flag set, using BCL `System.DirectoryServices` for classic AD bind. Can be configured to **not** fall back to native credentials on AD failure (`DontAllowFallbackToClockWorkUsernamePasswordCheck`). | Same `LdapConnectionInfo` shape as LDAP, `IsActiveDirectory=true`. | M01 CW-M01-002, Business rule 3 |
| **CAS 2.0 SSO** | Redirects to an external CAS server; validates the returned ticket via a `serviceValidate` XML HTTP call, hand-parsed (`cas:authenticationSuccess`/`cas:user`). | `LOGIN_CAS_ServiceValidateUrl` (serviceValidate endpoint), `LOGIN_CollectCredentialsUrl` (also parsed for the CAS `service` return URL). | M01 CW-M01-003, `CASAuthManager.AuthenticateCAS` |
| **Shibboleth** | No outbound call by ClockWork itself — assumes an IIS Shibboleth module already authenticated the request; reads username/student-no/email out of secure server-variable args. | Configured via `AuthenticationArgs.SecureArgs` mapping (which server variables to read). | M01 CW-M01-004, `ClockWorkAuthenticationManager.TryToAuthenticateShibboleth` |
| **ADFS (SAML2)** | SAML2 token + Artifact Binding validation against a configured ADFS endpoint, built on a hand-rolled SAML2/WS-Trust/WS-Federation toolkit (`Common.Security.Saml`) layered on BCL `System.IdentityModel`/`System.ServiceModel.Security` — **no third-party SSO NuGet package** is used anywhere in the stack. | `AdfsParameters`: issuer name, certificate store/location/thumbprint, artifact-resolution URI. | M01 CW-M01-005, `ADFS2AuthManager`; `00-assembly-map.md` §4 (`Common.Security.Saml`), §5 ("SSO is hand-rolled on BCL identity plumbing") |
| **PortalGuard SSO** | Builds a SAML `AuthRequest`/`LogoutRequest` for an external PortalGuard IdP; the user is bounced through a dedicated relay page that the user never really "sees" (auto-redirects). | Configured as its own `AuthenticationContextItem`; relay page is `/user/misc/LoginPG.aspx`. | M01 CW-M01-006, `SamlAuthWebClientManager` |
| **"Portal" hash-token** | A trusted external portal signs username+timestamp(+extra fields) with a shared secret; ClockWork validates the hash (MD5/SHA-256/HMAC-SHA1/PBKDF2) and an optional token-timeout window, hex/base64 encoding configurable. | `ClockWorkHashAuthentication`/`HashAuthentication` payload shape (secret key, stamp time, seed); same `PasswordHashFactory` used for native credentials. | M01 CW-M01-007 |
| **"Login via report"** | A Clockwork report (arbitrary SQL or "Execute C#" — see `reports-engine.md`) decides `authenticated=1/0` itself and can override username/student-no/email — fully custom auth logic without a code change. | `LOGIN_PostAuthenticationReport` (report id); can run either as a primary provider or as a post-authentication override on top of any other mode. | M01 CW-M01-008/010 |
| **Deprecated custom-login hook** | `eAuthenticationContextItemType.Custom`, marked `[Obsolete]`, superseded by the report-based mode above. Listed for completeness; not a live configuration option. | — | M01 CW-M01-009 |

**PortalGuard note on naming**: despite the plan's phrasing ("Portal, hash-based"), the module files show two
*separate* mechanisms sharing the word "portal": the generic shared-secret **hash-token** mode (any trusted
external caller) and the **PortalGuard** product-specific SAML relay. They are independent entries in
`eAuthenticationContextItemType` and are not the same feature. `[CODE]`

**Multi-provider orchestration.** `SetupAuthenticationToDoList` builds the ordered, enabled-only provider
list from `LOGIN_AuthenticationContext` and `ExecuteAuthenticationTodoList` tries each in `OrderId` order,
stopping at the first success; the optional post-authentication report (CW-M01-008/010) can override the
final is-authenticated flag and identity fields regardless of which provider actually succeeded. `[CODE]`
(M01 CW-M01-010, Business rule 1)

**Instructor login is not a separate mode.** M12 confirmed that instructors and alternate contacts
authenticate through the exact same `ClockWorkAuthenticationClientManager.AuthenticateAndAuthorizeUser`
pipeline as students/staff/notetakers/tutors; `eWebPageTargetAudience.Instructor` only changes which login
page URL is shown and which failure/help text appears (`INSTRUCTOR_Login_Title`/`_Intro`/
`_Username_Label`/`_LoginFailedMessage`) — it is a skin on the shared login control
(`ClockWorkLoginControl`), not an independent auth mechanism. `[CODE]` (M12 Business rule 1, CW-M12-001)

**System-wide SSO mode switch.** `IMiscTableSettings.Get/SetLoginMethod` (`eLoginMethod`) exposes a small,
separate WCF service that toggles which SSO mode(s) are active system-wide — this sits alongside, not
instead of, the richer `LOGIN_AuthenticationContext` XML list; the exact relationship between the two
switches was not traced further than their both existing. `[CODE]`/`[NEEDS-HUMAN]` (M01 CW-M01-057)

## Session establishment

Clockwork has **two genuinely different session mechanisms** — one per client type — that are *not* the
same underlying concept, despite both ultimately tracing back to the same authentication pipeline:

### Web tier: dual "am I logged in" state, explicitly reconciled

On successful web authentication, the result is stored in **two parallel places simultaneously**:

1. **ASP.NET session** — a `ClockWorkIdentity` object (person/instructor/notetaker/alt-contact id + username
   + student number) stored under `Session["identity"]`.
2. **ASP.NET Identity / OWIN cookie** — the same identity mirrored into claims (`name`, `nameidentifier`,
   `pid`) on an `ApplicationCookie`.

`CustomAuthorizeAttribute.AuthorizeCore` checks *both* on every protected-page request. Because they are
independent stores (one in server-side session state, one in a client-held cookie validated against OWIN),
they can disagree — one authenticated, the other not (e.g. after a session timeout that doesn't also expire
the cookie, or vice versa). When that happens, the code calls an explicit `LogoutFromClockWork()` resync
rather than trusting either store alone. `[CODE]` (M01 CW-M01-012, Pain point 1)

This is flagged in M01 as an architectural observation, not a designed feature: `ClockWorkUserStore`/
`ApplicationUserManager` (the ASP.NET Identity side) are themselves mostly `NotImplementedException` stubs,
so the cookie's practical role appears to be "mirror of the real session state" rather than an independently
functional identity provider. The doubled state exists for no apparent functional benefit found in this
pass. `[CODE]` (M01 Pain point 1)

A related, narrower feature on the web tier: **"login first without credentials"**
(`LOGIN_LoginFirstWithoutCredenntials`, sic) makes every protected page silently attempt authentication from
environment/server variables alone (no form submit) before falling back to showing the login form — this is
how Shibboleth-style transparent SSO and report-based silent auth actually present themselves to the user.
`[CODE]` (M01 CW-M01-013)

**Logout** clears the session identity, signs out the Identity cookie, and — if
`GENERAL_InPortalEnvironment` is set — closes the browser window via `javascript: self.close()` instead of a
normal redirect (a portal-embedded-iframe accommodation). `[CODE]` (M01 CW-M01-017)

### Desktop (WinForms) client: ticket-based session with explicit lifecycle

The WinForms client (host `.exe` not present in this decompile, per Phase 1/M01 open question) uses a
completely different model: `MembershipManager.TryLogon` validates credentials (native/AD/hash) and issues
an `AuthenticationSession` (`Id` guid, `IssuedOn`, `LastCheckedTime`, `NeverExpires`, `User`,
`ClientParameters`, `TokenStatus`), persisted server-side to `ClockWorkServer_AuthenticationSession`. The
client holds an `AuthTicket` (`IsValid`, `IsSessionBased`, `SessionTicket`, `Username`, `User`) and presents
it on every subsequent call to `Authenticate(ticket)`, which refreshes the idle clock. This is a true
server-tracked session with its own expiry state machine:

- Idle timeout: 8 hours (`TokenMaxIdleTimeInterval`)
- Absolute lifetime cap: 2 days (`TokenMaxLifeTimeInterval`)
- Expired sessions are swept by a background timer (`ExpiredSessionsTimer` → `MembershipManager.RemoveExpiredSessions()`)
- Concurrent-session/CAL-licence enforcement is computed per session check, counted by **distinct client
  IP** (not distinct user) against the licensed seat count, flagging `AboveConcurrentUserLimit` and
  returning a list of who else is logged on.

`[CODE]` (M01 CW-M01-018/020/021, `eSessionTokenStatus`)

**These are not the same session concept reconciled across clients** — the web tier has no equivalent of
`AuthenticationSession`/`AuthTicket` persisted rows or idle/absolute timeout constants, and the desktop tier
has no equivalent of the dual session/cookie store or the silent-login-first behaviour. They share only the
same upstream authentication *orchestrator* (`ClockWorkAuthenticationManager`/`MembershipManager` both
ultimately call into the same provider-list/lookup logic) — session *state* itself is maintained
independently per client type. `[CODE]`/`[INFERRED]` (synthesis of M01 §Workflows, §Statuses)

**Admin impersonation ("login as")** is a desktop-only, ticket-based feature: a caller whose session carries
WinForms `Role.Id==10` can call `TryLogon(username, password, logonAsUsername, ...)` to open a session *as*
a different named user without that user's password — the admin check is against the *caller's own already
-issued ticket*, not re-verified against the live DB per call. `[CODE]` (M01 CW-M01-019, Business rule 9)

## Identity resolution: external identity → internal ClockWork person

Regardless of which authentication mode succeeded, the result (a username/email/student-number, possibly
overridden by a post-authentication report) is passed through one resolution step:
`LookupAuthenticatedUserInClockWork`.

This walks an ordered **`AuthorizationContext`** (admin-configured, separate from the authentication-mode
list above) — one item per candidate actor type, each with its own lookup method and order:

- **Actor types declared** (`eAuthorizationContextItemType`, bit-combinable): `Staff`, `Student`,
  `Notetaking`, `Instructor`, `AlternateContact`, `Tutors`. **Corrected 2026-12-09:** of these, `Tutors` is
  declared and constructible but not actually dispatched — `LookupAuthenticatedUserInClockWork`'s switch has
  explicit cases only for `Staff`/`Student`/`Notetaking`, plus a `default:` branch that further distinguishes
  only `Instructor`/`AlternateContact`; anything else (including `Tutors`) falls into the "Unrecognized context
  item type" error-log path rather than being looked up. `[CODE]`
- **Lookup method per actor type** (`eLookupMethod`): `ByUsername`, `ByStudentNumberOrEmployeeId`,
  `ByEmail`, `ByCustomField` (an arbitrary dynamic-form field configured as the match key), or `Default`.
  `[CODE]`
- Each actor-type branch calls its own domain manager — `LookupAuthenticatedStaffInClockWork`,
  `...StudentInClockWork`, `...NotetakerInClockWork`, `...InstructorInClockWork`,
  `...AltContactInClockWork` — **not** all through `PeopleManager**: instructors, alternate contacts and
  notetakers are *not* rows in the core `People` table at all; they're resolved via M11's course/instructor
  lookup and M13's notetaker model respectively. `[CODE]` (M01 CW-M01-011; M12 confirms the
  instructor/alt-contact side, Actors section)
- The result is a `ClockWorkUser`/`ClockWorkUserDTO` that can carry **up to four populated id fields
  simultaneously** — `ClockWorkPid` (student/staff `PersonId`), `ClockWorkIid` (`InstructorId`),
  `ClockWorkNid` (`NotetakerId`), `ClockWorkAltContactId` — because the code never asserts exclusivity; a
  single external identity could in principle resolve to more than one actor type at once. `[CODE]` (M01
  CW-M01-011 data model; M12 CW-M12-002 — explicitly notes the lack of an exclusivity assertion)
- Whichever id field is non-zero drives downstream UI routing (e.g. `LoginS.aspx` routes to instructor/
  notetaker/vet/default home based on which field(s) resolved) and which portal's capabilities are available
  — see M12 Permissions ("access is entirely identity-based: does the session's `ClockWorkIdentity` have an
  `InstructorId` or `AlternateContactId` greater than zero").

**"Email" is itself a resolved, not fixed, concept.** For students, the email address used both for login
lookup and elsewhere is not a fixed database column — it's whatever dynamic-form control
`SETTING_EmailControlID` points at, configured per institution. `[CODE]` (M01 CW-M01-048, Business rule 15)

## SSO configuration points

What an administrator sets to enable/point at a given provider:

| Setting / mechanism | Governs |
|---|---|
| `LOGIN_AuthenticationContext` | The ordered, enable/disable list of authentication providers (XML-serialized `AuthenticationContextItem[]`), each carrying its own provider-specific `Args` payload (LDAP connection info, CAS URLs, ADFS parameters, hash-token secret, etc.). |
| `LOGIN_AuthorizationContext` | The ordered list of actor types + lookup method to try when resolving an authenticated external identity to an internal id (see Identity resolution above). |
| `LOGIN_PostAuthenticationReport` | Report id whose result can override the final authenticated/username/student-no/email outcome, regardless of provider. |
| `LOGIN_CollectCredentialsUrl` | External/legacy login URL; doubles as the source the CAS `service` return-URL parameter is parsed from. |
| `LOGIN_CAS_ServiceValidateUrl` | The CAS `serviceValidate` endpoint to call. |
| `LdapConnectionInfo` (embedded in an `AuthenticationContextItem.Args`) | Server name, port, lookup attribute, domain, auth type, SSL/TLS on/off, double-binding on/off, pre-bind (double-binding) credentials, `IsActiveDirectory` flag. Cross-ref M22: `IMiscTableSettings` is confirmed to also carry LDAP connection info via the legacy `eMiscCode.LdapSettings` path (see below) — a second, older configuration surface for the same concept. |
| `AdfsParameters` (embedded in an `AuthenticationContextItem.Args`) | Issuer name, certificate store location/name, certificate thumbprint, artifact-resolution URI/token endpoint. |
| PortalGuard relay (`/user/misc/LoginPG.aspx`) | No settings catalogued beyond the `AuthenticationContextItem` entry itself; IdP endpoint/cert presumably carried in that item's `Args` (not itemized further in M01). `[NEEDS-HUMAN]` |
| `eMiscCode.LoginMethod` / `eMiscCode.LdapSettings` | **Legacy** misc-code store ("is this an AD shop" flag + AD domain) read specifically by the **desktop-client** login path — a second, older configuration surface that coexists with `LOGIN_AuthenticationContext` rather than being superseded by it. `[CODE]` (M01 Settings table) |
| `IMiscTableSettings.Get/SetLoginMethod` (`eLoginMethod`) | A small, separate WCF-exposed system-wide SSO-mode switch (see Authentication modes above). |
| `LOGIN_EnableVerboseLoggingForAuthenticationAuthorization` | Trace-level logging through the entire auth pipeline (diagnostic, not functional). |
| `LOGIN_LoginFirstWithoutCredenntials` (sic — misspelled in source) | Enables the silent/transparent pre-attempt described under Session establishment. |
| `GENERAL_InPortalEnvironment` | Changes logout behaviour (close window vs. redirect) — relevant when ClockWork is embedded in an institutional portal iframe, which is also the deployment context PortalGuard/hash-token "Portal" auth targets. |
| `INSTRUCTOR_Login_*` (`_Title`, `_Intro`, `_Username_Label`, `_LoginFailedMessage`), `INSTRUCTOR_RestrictLoginTo`, `INSTRUCTOR_LoginProblems_*` | Cosmetic/pilot-rollout configuration for the instructor-skinned login page — not a separate auth mode (see Authentication modes, instructor note). |
| `MODULES_ENABLED_Instructor` / `_Notetaking(b)` / `_Veterans` | Post-login landing-page routing (`LoginS.aspx`) based on which resolved id field is populated and which modules are licensed/enabled. |

**Multiple configuration eras coexist.** As with M22's finding on the settings system generally, LDAP/AD
configuration has at least two independent surfaces (the modern `LdapConnectionInfo`-in-XML approach via
`LOGIN_AuthenticationContext`, and the legacy `eMiscCode.LdapSettings` misc-code read only by the desktop
client) that were not found to be kept in sync with each other automatically. `[CODE]`/`[INFERRED]`

## Known weaknesses

Carried forward verbatim from `PROGRESS.md`'s "Security findings" section and M01's Pain points — **not
softened**:

1. **Native password verification fails open to plaintext comparison.** `UserDAO.ValidateUserPassword`: if
   the stored row's `IsEncrypted` flag is false, the hashing provider's `ValidatePassword` is used; if *that
   call throws*, the code catches the exception and falls back to literal string equality. A corrupt or
   mismatched hash format therefore degrades to a plaintext comparison rather than failing closed. `[CODE]`
   (M01 Business rule 2, Pain point 3)

2. **No brute-force lockout enforcement found for native login**, despite `PasswordPolicy` modeling the
   fields for it. `PasswordPolicy.MaxFailedAttempts`, `LockoutDurationMinutes`, and
   `NumPreviousPasswordsCantUse` are defined, have sensible defaults
   (`UserAccountManager.GetDefaultPasswordPolicy`), and are even exposed through
   `IUserAccount.UpdatePasswordPolicy` for admin configuration — but no code path that counts failed
   attempts, locks an account, or checks password history was found anywhere in `Common.Core`/
   `Common.DAO.Impl` for the native ClockWork credential path. The only *real* lockout implementation found
   (`ApplicationUserManager.Create`'s `UserLockoutEnabledByDefault`/5-attempts/5-minutes) sits on the ASP.NET
   Identity side, which `ApplicationSignInManager.PasswordSignInAsync` bypasses entirely by delegating
   straight to `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUser` — so that lockout logic
   likely never actually runs either. **Net effect: brute-force protection on login may not exist in
   practice.** `[CODE]` (M01 Pain point 2; this is the same dual-session-store mechanism flagged above —
   the unused ASP.NET Identity path is where the only lockout code lives, and it's bypassed)

3. **Instructor legacy local-credential path is hard-disabled — dead, or a live user-facing bug?** A
   standalone credential store (`userinstructor.password`, SHA1-hashed, keyed by email, a distinct store
   from `userinfo`) has a **live self-service change-password page** (`user_instructor_ChangePwd.aspx`) that
   validates the old password and writes a new hash back to that column with no gate on legacy-mode status.
   But the only read path that would ever check that column —
   `WebAuthenticationAuthorizationWebClientManager.TryToAuthenticateUserLegacy` — explicitly logs `"Legacy
   mode is not supported in this version!"` and returns `null` without delegating to the class
   (`ClockWorkWebAPI.AuthenticationAuthorization.Utility`) whose `instructor`/`instructoremail` branches
   actually read that column. **This status is ambiguous, not resolved**: it reads as dead code (the
   write-path survives, the read-path is disabled), but if instructors still use the change-password page
   believing it works, this is a live correctness bug — they change a credential that authenticates nothing.
   `[CODE]`/`[INFERRED]` that the column is genuinely unread today (M12 Business rule 2, open question 1,
   Pain point). **Flagged as an open question below, not resolved as "dead."**

4. **Two parallel "is this admin" concepts**, both of which bypass finer-grained checks (cross-ref
   authorization handoff note above): hard-coded `Group.Id==10` (`PeopleGroupManager.IsAdmin`, checked by
   the web/WCF tier) and WinForms `Role.Id==10` (`MembershipManager`, checked by the desktop tier) — neither
   is the same object as the `UserPermissionEnum`/`OldUserSetting` permission model that M02 documents as
   the "real" authorization system, yet both act as unconditional bypasses around it wherever they appear.
   `[CODE]` (M01 Pain point 4)

5. **Dual web-tier session state** (ASP.NET session + Identity cookie, reconciled by an explicit resync
   call — see Session establishment above) is itself a latent-inconsistency risk, not just an architectural
   oddity: a request could observe one store authenticated and the other not, depending on timing of
   expiry/cookie-domain issues. `[CODE]` (M01 Pain point 1)

6. **Concurrent-session licence enforcement counts by distinct client IP, not distinct user** — multiple
   users behind the same NAT/proxy IP are undercounted against the CAL seat limit; this is a licensing-
   accuracy observation adjacent to, not strictly a security weakness of, the auth system itself. `[CODE]`
   (M01 Business rule 11)

## Open questions `[NEEDS-HUMAN]`

Carried forward from M01 and M12 where directly relevant to authentication (authorization-side open
questions are left to `permissions-model.md`):

1. **Is any account-lockout actually enforced for the native ClockWork web/desktop login path, in
   production?** `PasswordPolicy.MaxFailedAttempts`/`LockoutDurationMinutes` exist as configurable fields
   with defaults, but no consuming logic was found outside the likely-bypassed ASP.NET Identity path. (M01
   open question 2)
2. **Confirm current production SSO mode(s) in actual use** (LDAP/AD vs. CAS vs. ADFS vs. Shibboleth vs.
   PortalGuard vs. native) to prioritize which provider's behaviour matters most for a rebuild — all nine
   modes are code-supported but `LOGIN_AuthenticationContext` is a per-instance runtime configuration this
   decompile cannot resolve. (M01 open question 5)
3. **Is the WinForms desktop client (and therefore the `AuthTicket`/`AuthenticationSession`/"login as"
   impersonation model) still installed/used today**, given its host `.exe` project is not present in this
   decompile? This directly determines whether the ticket-based session model above is still a live half of
   the authentication surface or a legacy path only. (M01 open question 6; Phase 1 open question 1)
4. **Is the instructor legacy local-credential path (`userinstructor.password`) genuinely dead, or is
   `ChangePwd.aspx` a live bug that silently does nothing for instructors who use it?** This needs a direct
   answer before deciding whether to carry the legacy credential store into a rebuild at all, or whether to
   warn affected users first. (M12 open question 1; Known weakness 3 above)
5. **Where/how is PortalGuard's IdP endpoint/certificate actually configured?** M01 catalogued its
   relay-page mechanism but not an itemized settings list the way LDAP/CAS/ADFS got — confirm whether this
   is because it's rarely used, or because the configuration lives in the same `AuthenticationContextItem.
   Args` blob undifferentiated from the others. `[NEEDS-HUMAN]`
6. **Confirm whether password-reset/account-created emails exist somewhere else in the system** (likely
   M17's mail-merge/TPMailMan engine) — none were found triggered from the authentication module itself.
   (M01 open question 3)
7. **Confirm whether `IMiscTableSettings.Get/SetLoginMethod` (`eLoginMethod`) and
   `LOGIN_AuthenticationContext` are kept in sync, or represent two independently-settable "which SSO mode"
   switches that could disagree.** Not traced further in M01. `[NEEDS-HUMAN]`

## See also

- `modules/M01-people-accounts-identity.md` — full feature list (CW-M01-001 through CW-M01-057), business
  rules, data model (ER diagram), session-lifecycle state diagrams, and DB objects for everything
  summarized above.
- `modules/M12-instructor-portal.md` — confirms instructor/alt-contact login is the shared SSO pipeline, and
  the legacy local-credential dead-path finding.
- `modules/M02-permissions-settings.md` — where authentication hands off to authorization; the
  person/group/everyone permission-resolution model and the three independent, uncoordinated permission
  mechanisms live there, not here.
- `cross-cutting/permissions-model.md` *(separate deliverable)* — full role × permission matrix.
- `00-assembly-map.md` §4 (third-party capability list) and §5 (corrected assumptions) — confirms no
  dedicated SSO NuGet package exists; SSO is hand-rolled on BCL `System.IdentityModel`/
  `System.ServiceModel.Security`/`System.Security.Cryptography.Xml` via the first-party
  `Common.Security.Saml` toolkit, and that `Common.Core.Ldap` uses BCL `System.DirectoryServices[.Protocols]`
  rather than the Novell LDAP library the plan's working assumptions had flagged (Novell's library is used
  in exactly one unrelated place, `ClockWorkWebAPI/LoginLDAP.cs`).
