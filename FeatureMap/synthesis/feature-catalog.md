# Feature catalog (Phase 7)

One master table of every feature ID catalogued across all 23 modules: module, actor, one-line description,
evidence tag, and a **usage signal** derived from the Phase 4 live-database export (row counts, last-modified
dates, and the "confirmed live"/"confirmed dead"/"zero callers" language already recorded in each module
file). This is the complete feature inventory behind `synthesis/rebuild-scope-draft.md`'s MVP/Phase 2/Drop
split — see each module's own file (`FeatureMap/modules/Mxx-*.md`) for full evidence and business-rule detail
behind any row.

**Usage signal methodology:** classified as `used heavily` / `used lightly` / `unused at UVic` / `unknown`.
Where a module's Phase 4 evidence was feature-group-level rather than per-feature (e.g. "Inventory is live
with real data" or "Alt-Format has zero rows in every table"), that same signal was applied to every feature
in the affected sub-area. `unknown` means no DB-level or code-level usage evidence was available either way —
it is not a guess. A parenthetical after a signal (e.g. "used heavily (historically; dormant since 2020)")
preserves nuance the plain four-way label would otherwise lose — see the cited module file for the full story.

**Evidence tag** is the claim-confidence tag from the plan's ground rules: `[CODE]` confirmed by reading
code, `[INFERRED]` likely but not traced, `[NEEDS-HUMAN]` needs confirmation outside the code — not to be
confused with the Usage signal column, which is a live-data observation, not a confidence level.

Total: 765 features across 23 modules (M01: 57, M02: 23, M03: 32, M04: 31, M05: 53, M06: 20, M07: 28, M08:
49, M09: 40, M10: 24, M11: 45, M12: 26, M13: 34, M14: 44, M15: 23, M16: 27, M17: 36, M18: 23, M19: 43, M20:
24, M21: 37, M22: 40, M23: 6).

| Feature ID | Module | Actor | Description | Evidence tag | Usage signal |
|---|---|---|---|---|---|
| CW-M01-001 | M01 | Student/Staff | Native ClockWork login: username+password checked against `userinfo` via `PasswordHashFactory`. | [CODE] | used lightly |
| CW-M01-002 | M01 | Student/Staff | LDAP/Active Directory login: binds to configured LDAP/AD server, supports double-binding/SSL. | [CODE] | unknown |
| CW-M01-003 | M01 | Student/Staff | CAS 2.0 SSO login: redirects to external CAS server, validates ticket via serviceValidate XML call. | [CODE] | unknown |
| CW-M01-004 | M01 | Student/Staff | Shibboleth login: reads identity from IIS Shibboleth secure server-variable args, no external call. | [CODE] | unknown |
| CW-M01-005 | M01 | Student/Staff | ADFS (SAML2) SSO login via Artifact Binding validation against configured ADFS endpoint/cert. | [CODE] | unknown |
| CW-M01-006 | M01 | Student/Staff | PortalGuard SSO login via SAML AuthRequest/LogoutRequest relayed through LoginPG.aspx. | [CODE] | unknown |
| CW-M01-007 | M01 | Student/Staff | "Portal" hash-token login: external portal signs username+timestamp with shared secret, ClockWork validates hash. | [CODE] | unknown |
| CW-M01-008 | M01 | Student/Staff | "Login via report": a ClockWork report can itself decide authenticated=1/0 and override identity fields. | [CODE] | unknown |
| CW-M01-009 | M01 | Student/Staff | Deprecated custom-login hook; superseded by CW-M01-008. | [CODE] | unused at UVic |
| CW-M01-010 | M01 | System | Multi-provider authentication orchestration: tries enabled providers in OrderId sequence until one succeeds. | [CODE] | used heavily |
| CW-M01-011 | M01 | System | Identity resolution: walks ordered AuthorizationContext to resolve external identity to internal id by username/email/number/custom field. | [CODE] | used heavily |
| CW-M01-012 | M01 | Student/Staff (web) | Web session establishment: stores ClockWorkIdentity in ASP.NET session + mirrors into Identity cookie. | [CODE] | used heavily |
| CW-M01-013 | M01 | Student/Staff (web) | "Login first without credentials": silent auth attempt using only env/server vars before showing login page. | [CODE] | unknown |
| CW-M01-014 | M01 | Student/Staff/Instructor/Notetaker/Tutor/Vet (web) | One shared `ClockWorkLoginControl` embedded by ~15 per-area login.aspx pages. | [CODE] | used heavily |
| CW-M01-015 | M01 | Staff (web) | Dedicated staff-only authentication shortcut, separate from the generic multi-group path. | [CODE] | used lightly |
| CW-M01-016 | M01 | Instructor (web) | On failed instructor login, optional feedback form emails the course + attempted username. | [CODE] | used lightly |
| CW-M01-017 | M01 | Student/Staff (web) | Logout: clears session identity, signs out Identity cookie, optional portal-close JS. | [CODE] | used heavily |
| CW-M01-018 | M01 | Staff (WinForms) | Desktop-client login (native/hash) via `MembershipManager.TryLogon`, issues an AuthenticationSession. | [CODE] | unused at UVic |
| CW-M01-019 | M01 | Admin (WinForms) | "Log in as another user": Role id 10 opens a session as a different named user. | [CODE] | unused at UVic |
| CW-M01-020 | M01 | System | Desktop session idle (8h) / absolute (2d) timeout lifecycle; Authenticate refreshes idle clock. | [CODE] | unused at UVic |
| CW-M01-021 | M01 | System | Concurrent-session/CAL licence enforcement counted by distinct client IP. | [CODE] | unused at UVic |
| CW-M01-022 | M01 | Admin (WinForms) | Admin change-another-user's-password (desktop), gated on Role id 10. | [CODE] | unused at UVic |
| CW-M01-023 | M01 | Staff (WinForms) | Self-service change password (desktop): validates current password, enforces policy. | [CODE] | unused at UVic |
| CW-M01-024 | M01 | Admin/self | Create password/credential, rejects duplicate usernames, enforces password policy. | [CODE] | used lightly |
| CW-M01-025 | M01 | Admin | Update/clear/remove password(s), gated by HasManageUserRoomPermissions. | [CODE] | used lightly |
| CW-M01-026 | M01 | Admin | Force password-change-on-next-login flag; invalidates cached User. | [CODE] | used lightly |
| CW-M01-027 | M01 | Admin | Password expiry date management, read by UserDAO.GetUser to force change if past. | [CODE] | used lightly |
| CW-M01-028 | M01 | System | Configurable password-policy enforcement (min length/char classes), cached 1 hour. | [CODE] | used lightly |
| CW-M01-029 | M01 | Admin | Password-policy administration via misc-setting store, gated on IsAdmin. | [CODE] | used lightly |
| CW-M01-030 | M01 | Admin | Lookup accounts by username, optionally including deactivated accounts. | [CODE] | unknown |
| CW-M01-031 | M01 | System | Login/version tracking: desktop client version, .NET versions, source IP recorded per person. | [CODE] | used lightly |
| CW-M01-032 | M01 | Staff | Create person/user; duplicate student number silently becomes add-to-groups on existing record. | [CODE] | used heavily |
| CW-M01-033 | M01 | Staff | Load/search people by id/student number/username/free-text name search. | [CODE] | used heavily |
| CW-M01-034 | M01 | Staff | Update person: name fields + optional group-membership reconciliation. | [CODE] | used heavily |
| CW-M01-035 | M01 | Staff | Soft delete/reactivate person via people.isactive toggle; list deactivated accounts. | [CODE] | used heavily |
| CW-M01-036 | M01 | Admin | Permanently delete students — hard delete, rolls back entirely on failure. | [CODE] | unknown |
| CW-M01-037 | M01 | Admin | Group CRUD; delete blocked while group still has members. | [CODE] | used heavily |
| CW-M01-038 | M01 | Admin | Group container management & ordering (containers by shared FullDescription). | [CODE] | used lightly |
| CW-M01-039 | M01 | Admin | Group membership management: add/remove members by person id list, member-count delete-guard. | [CODE] | used heavily |
| CW-M01-040 | M01 | Staff | Visibility-scoped people lists computed per caller from SETTING_GroupWith* settings, cached per session. | [CODE] | used heavily |
| CW-M01-041 | M01 | System | Group-by-title lookup (notetaker/tutor rosters) resolving a named group's members. | [CODE] | used heavily |
| CW-M01-042 | M01 | System | Bulk cache warm/seed (MSMQ) — one-way service pre-populating the all-people cache. | [CODE] | unknown |
| CW-M01-043 | M01 | Staff | Staff common info (email/phone/title) load/update. | [CODE] | used heavily |
| CW-M01-044 | M01 | Staff | Staff e-signature storage (per-staff dynamic-form field), counsellors can store on behalf of advisor. | [CODE] | used lightly |
| CW-M01-045 | M01 | Admin | Create/update staff with common info + group, validates required fields. | [CODE] | used heavily |
| CW-M01-046 | M01 | System/Staff | Staff lookup by email/group. | [CODE] | used heavily |
| CW-M01-047 | M01 | Staff | Student common info (counsellor, DOB, gender, email opt-in) load. | [CODE] | unused at UVic |
| CW-M01-048 | M01 | System | Student lookup by email via configured "email field" dynamic control. | [CODE] | unused at UVic |
| CW-M01-049 | M01 | Staff (counsellor) | "My students" (caseload) view: students with appointments/assigned advisor in date range. | [CODE] | used heavily |
| CW-M01-050 | M01 | Staff | Student summary: combined read of common info + appointments. | [CODE] | used heavily |
| CW-M01-051 | M01 | Staff | Active-students report feed via stored proc ActiveStudentPids. | [CODE] | used heavily |
| CW-M01-052 | M01 | System | Student-number lookup; GetTempStudentNumber mints placeholder numbers. | [CODE] | used heavily |
| CW-M01-053 | M01 | Staff/Admin | Duplicate-student detection: exact student-number collisions + name edit-distance candidates. | [CODE] | used lightly |
| CW-M01-054 | M01 | Staff/Admin | Duplicate-student merge preview: side-by-side dynamic-form field diffs. | [CODE] | used lightly |
| CW-M01-055 | M01 | Staff/Admin | Duplicate-student merge execution: merges data/appointments/cases/groups, deletes losing record. | [CODE] | used lightly |
| CW-M01-056 | M01 | Student/Staff | Logged-in user's dashboard cards, reflection-discovered, filtered by core-group. | [CODE] | used heavily |
| CW-M01-057 | M01 | Admin | Configured login method (SSO mode switch), system-wide. | [CODE] | used heavily |
| CW-M02-001 | M02 | System (any user) | Person→group→everyone permission resolution; person-level row takes priority. | [CODE] | used heavily |
| CW-M02-002 | M02 | System | Screen-level view/modify/create permission resolution into per-screen-number allow-lists. | [CODE] | used heavily |
| CW-M02-003 | M02 | Admin | Admin bypass of general permissions — every non-hidden, non-screen permission marked allowed. | [CODE] | used heavily |
| CW-M02-004 | M02 | System | Per-user permission result caching (10 minutes). | [CODE] | used heavily |
| CW-M02-005 | M02 | Admin | Load raw permission grants for a person or group (unresolved, for editing). | [CODE] | used heavily |
| CW-M02-006 | M02 | Admin | Replace all permission grants for a person/group in one transaction. | [CODE] | used heavily |
| CW-M02-007 | M02 | Admin (desktop) | Legacy bulk permission table load (raw DataTables, not UserPermission object model). | [CODE] | used lightly |
| CW-M02-008 | M02 | System | Person→group→everyone old-setting resolution, optionally via DB stored-proc override. | [CODE] | used heavily |
| CW-M02-009 | M02 | System | Typed setting-value accessors with attribute-declared default fallback. | [CODE] | used heavily |
| CW-M02-010 | M02 | Staff/Student (self), Admin (others) | Per-user personal setting get/set; empty/zero value deletes the row. | [CODE] | used heavily |
| CW-M02-011 | M02 | Admin | Group and "everyone" (groupid=-1) setting management. | [CODE] | used lightly |
| CW-M02-012 | M02 | System | Admin-only guard on viewing another person's/group's settings. | [CODE] | used heavily |
| CW-M02-013 | M02 | System | Old-setting cache (30 min) with broad invalidation across 6 related keys. | [CODE] | used heavily |
| CW-M02-014 | M02 | Admin | Cross-user/cross-group settings report for one setting code. | [CODE] | used lightly |
| CW-M02-015 | M02 | Admin (config) | Ribbon/menu button visibility feature-gating via dedicated settings. | [CODE] | used heavily |
| CW-M02-016 | M02 | Admin (config) | Field/control-level UI customization via comma-separated id-list settings. | [CODE] | used heavily |
| CW-M02-017 | M02 | System | REST API authorization built directly on an Old-setting boolean (Inventory handlers). | [CODE] | used heavily |
| CW-M02-018 | M02 | System | System-wide config stored as "everyone" old-settings (SMTP, DB name, server URLs). | [CODE] | used lightly |
| CW-M02-019 | M02 | System | Misc system flag store: one-time migration flags + config pointers. | [CODE] | used lightly |
| CW-M02-020 | M02 | Admin/Staff (desktop) | Legacy bitmask "appointment schedule view" permission cache, unrelated to UserPermissionEnum. | [CODE] | unknown |
| CW-M02-021 | M02 | Desktop client/Web/REST consumer | Three parallel client-access modes (WCF, REST, in-process). | [CODE] | used heavily |
| CW-M02-022 | M02 | Admin (cross-instance config cloning) | Config-snapshot cloning of permission/setting tables (M21 export tool). | [CODE] | unknown |
| CW-M02-023 | M02 | — | "Next-generation" UserSetting data model — no DAO/manager/mapper/WCF exposure anywhere. | [CODE] | unused at UVic |
| CW-M03-001 | M03 | Prospective student | Public intake self-registration form (register.aspx), optional CAPTCHA/SSO-first. | [CODE] | unused at UVic |
| CW-M03-002 | M03 | System | Block re-registration for an existing student number unless setting allows it. | [CODE] | unused at UVic |
| CW-M03-003 | M03 | System | Create pending intake entry + mail-merge confirmation email on submit. | [CODE] | unused at UVic |
| CW-M03-004 | M03 | System | Pre-intake readiness check (ReadyToIntake vs StudentNumberAlreadyExists). | [CODE] | unused at UVic |
| CW-M03-005 | M03 | Staff/System | Multi-department intake routing via XML "department chooser" setting. | [CODE] | unknown |
| CW-M03-006 | M03 | Staff | Staff pending-intake queue; no consuming screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-007 | M03 | Staff | Intake status/note workflow tracking; no consuming screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-008 | M03 | Staff (no UI found) | Convert intake entry into a real student account; creates or merges into existing person. | [CODE] | unused at UVic |
| CW-M03-009 | M03 | Staff (no UI found) | Reject/remove intake entries, marks people_intake rows inactive. | [CODE] | unused at UVic |
| CW-M03-010 | M03 | Staff (no UI found) | Re-sync a converted student's data on demand. | [CODE] | unused at UVic |
| CW-M03-011 | M03 | System | Intake-day shortcut routing to surveys/forms for already-resolved students. | [CODE] | unused at UVic |
| CW-M03-012 | M03 | Staff | Case record creation/editing via desktop CaseDetail, raw ADO bypassing ICases. | [CODE] | unused at UVic |
| CW-M03-013 | M03 | Staff | Case clients/respondents management; at least one client must remain. | [CODE] | unused at UVic |
| CW-M03-014 | M03 | Staff | Cross-case warning when adding a person already in another active case. | [CODE] | unused at UVic |
| CW-M03-015 | M03 | Staff | Case status resolved via LIKE '%status%' caption match on a dynamic control. | [CODE] | unused at UVic |
| CW-M03-016 | M03 | Staff (service layer only) | Case soft delete (infopc.isactive=0); no hard delete exists in service layer. | [CODE] | unused at UVic |
| CW-M03-017 | M03 | Staff/System | Case-linked appointments via apps.caseid column. | [CODE] | unused at UVic |
| CW-M03-018 | M03 | Staff (intended) | Case list/detail via WCF (ICases) — full stack, no UI consumer found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-019 | M03 | System | Case merge on duplicate-student merge: re-points infopcpeople rows. | [CODE] | unused at UVic |
| CW-M03-020 | M03 | — | Action Plan tasks/notes — orphaned, not reachable (empty contract, NotImplementedException client). | [CODE] | unused at UVic |
| CW-M03-021 | M03 | Student | Student confidentiality agreement — sign (per person+module). | [CODE] | unused at UVic |
| CW-M03-022 | M03 | System | Student confidentiality agreement — gate check (MVC AuthorizeAttribute). | [CODE] | unused at UVic |
| CW-M03-023 | M03 | System | Confidentiality agreement text is hard-wired to Alt-Format setting, not truly per-module. | [CODE] | unused at UVic |
| CW-M03-024 | M03 | Admin/System | Student file categories configured via one XML setting, not a table. | [CODE] | used lightly |
| CW-M03-025 | M03 | Student | Student document upload (self-service) via dynamic-file-storage engine. | [CODE] | used lightly |
| CW-M03-026 | M03 | Student | Student document list/download (self-service) by category. | [CODE] | used lightly |
| CW-M03-027 | M03 | Staff | Staff student-files review queue; no staff-facing screen found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M03-028 | M03 | System | Student-file status convention: lookup text ending "[closed]" treated as Closed. | [CODE] | used lightly |
| CW-M03-029 | M03 | Student (web) | Required Session Form gate: recurring per-session dynamic-form check, redirects if missing. | [CODE] | unknown |
| CW-M03-030 | M03 | Staff/System | Required Session Form as an Alert Trigger condition, can block booking. | [CODE] | unknown |
| CW-M03-031 | M03 | Student | Required Session Form per-rule completion email. | [CODE] | unknown |
| CW-M03-032 | M03 | Admin | Staff drop-list ("caseload") bulk reassignment; no UI found. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M04-001 | M04 | Student, Staff, System | Load a student's accommodations for a course, or fall back to template. | [CODE] | used heavily |
| CW-M04-002 | M04 | Staff | Load accommodation-value change history for a student+course. | [CODE] | used heavily |
| CW-M04-003 | M04 | Staff, System | Get/compute a student's accommodations expiry date. | [CODE] | used heavily |
| CW-M04-004 | M04 | Staff, System | Batch-load expiry dates for many students in one round trip. | [CODE] | used heavily |
| CW-M04-005 | M04 | Staff, Student (via UI) | Load a student's registered courses joined with resolved accommodations. | [CODE] | used heavily |
| CW-M04-006 | M04 | Staff, Student (via UI) | Load registered courses joined with accommodations AND the self-reg request record. | [CODE] | used heavily |
| CW-M04-007 | M04 | Staff | Clear a student's course (or template) accommodations, archiving before delete. | [CODE] | used heavily |
| CW-M04-008 | M04 | Staff, System | Mark an accommodation letter as issued; stamps courses.dateletterissued + log row. | [CODE] | used heavily |
| CW-M04-009 | M04 | Staff | Merge or replace one person/course's accommodations onto another (student-merge support). | [CODE] | used lightly |
| CW-M04-010 | M04 | Staff, Reports (M18) | Load active students with their template-level accommodations (batch/report query). | [CODE] | used heavily |
| CW-M04-011 | M04 | Staff, System | Find which of a set of courses a student has at least one checked-in accommodation for. | [CODE] | used heavily |
| CW-M04-012 | M04 | Student (self-reg), Staff | Submit/upsert a per-course accommodation request; DateApproved auto-computed. | [CODE] | used heavily |
| CW-M04-013 | M04 | Student, Staff | Load a student's course registrations joined with their request record, by date range. | [CODE] | used heavily |
| CW-M04-014 | M04 | Staff, System | Load a request by id / by student+course / by student+date range. | [CODE] | used heavily |
| CW-M04-015 | M04 | Staff | Update a request's notes/status fields directly. | [CODE] | used heavily |
| CW-M04-016 | M04 | Staff | Soft-delete a request (isactive=0), history/audit remains. | [CODE] | used heavily |
| CW-M04-017 | M04 | Staff | Load requests/course-registrations by status (staff worklist). | [CODE] | unknown |
| CW-M04-018 | M04 | Staff | Approve/deny/re-route a request's status; no UI caller found. | [CODE] | unknown |
| CW-M04-019 | M04 | Staff | Load the full change-history log for a student+course's requests. | [CODE] | used heavily |
| CW-M04-020 | M04 | Student, System | Student self-registration decision engine: auto-approve/send-back/park-pending logic. | [CODE] | used heavily |
| CW-M04-021 | M04 | System | Copy a student's template accommodations onto a specific course on self-reg completion. | [CODE] | used heavily |
| CW-M04-022 | M04 | Instructor | Instructor notification email on auto-approval, with secure letter link. | [CODE] | used heavily |
| CW-M04-023 | M04 | Staff/System (intended) | Retry instructor email for requests parked on missing instructor info; no caller found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M04-024 | M04 | Staff (config), System | Per-institution custom notification/letter-routing rules (SelfRegEmailLogicRule). | [CODE] | unknown |
| CW-M04-025 | M04 | Staff, Advisor | Staff/advisor notification emails, conditional on non-auto-approval or flagged accommodations. | [CODE] | used heavily |
| CW-M04-026 | M04 | Student | Student confirmation email + optional point-of-contact log entry. | [CODE] | used heavily |
| CW-M04-027 | M04 | Instructor/third party, Student | External/hashed-link student-letter download portal without normal login. | [CODE] | unknown |
| CW-M04-028 | M04 | External party | Single external accommodation-letter access page; no business logic found. | [CODE] | unknown |
| CW-M04-029 | M04 | Student (self-service) | Self-reg eligibility gating: course window + expiry + authorization control. | [CODE] | used heavily |
| CW-M04-030 | M04 | Staff (config) | Hidden / auto-approved accommodation controls for the self-reg checklist. | [CODE] | used heavily |
| CW-M04-031 | M04 | Staff/System (M08 boundary) | Per-exam-appointment accommodation selection snapshot (AccommodationsTest). | [CODE] | used heavily |
| CW-M05-001 | M05 | Staff, System | Create an appointment; atomic "ensure not double booked" variant available. | [CODE] | used heavily |
| CW-M05-002 | M05 | Staff | Update an appointment (full field set); pre-logs prior state before commit. | [CODE] | used heavily |
| CW-M05-003 | M05 | Staff | Update specific date/time or a named part of an appointment. | [CODE] | used heavily |
| CW-M05-004 | M05 | Staff | Delete an appointment: hard-deletes and all dependent rows in one call. | [CODE] | used heavily |
| CW-M05-005 | M05 | Staff | Cancel/un-cancel an appointment; workshop special-cased to remove one attendee. | [CODE] | used heavily |
| CW-M05-006 | M05 | Staff | Mark/un-mark an appointment tentative via app-code -1. | [CODE] | used lightly |
| CW-M05-007 | M05 | Staff | Recover a deleted appointment from its archived snapshot. | [CODE] | used lightly |
| CW-M05-008 | M05 | Staff | Load appointments for the calendar grid, with privacy redaction. | [CODE] | used heavily |
| CW-M05-009 | M05 | Staff | Load appointment(s) with explicit permission-restriction codes instead of silent redaction. | [CODE] | used heavily |
| CW-M05-010 | M05 | Staff | Merge the calendar with availability, holidays and course timetables. | [CODE] | used heavily |
| CW-M05-011 | M05 | Staff | Free-time search across one or more people, slot-stepped, capped at 100,000 iterations. | [CODE] | used heavily |
| CW-M05-012 | M05 | Staff, System (M10) | Load basic appointment info by user and date range (sync job feed). | [CODE] | used heavily |
| CW-M05-013 | M05 | System (M10) | Track an appointment's external id (Exchange/Google event id storage field). | [CODE] | used lightly |
| CW-M05-014 | M05 | Staff/Admin | Count appointments by type / bulk-retype all appointments of one type. | [CODE] | used lightly |
| CW-M05-015 | M05 | Staff | Insert/update an appointment memo, logged separately. | [CODE] | used heavily |
| CW-M05-016 | M05 | Staff, booking rules | Count non-cancelled appointments / consecutive no-shows for a person. | [CODE] | used heavily |
| CW-M05-017 | M05 | Staff | Load every uncancelled booked slot for a set of people over N days. | [CODE] | used heavily |
| CW-M05-018 | M05 | Staff | Load every distinct person a student has had at least one appointment with. | [CODE] | used lightly |
| CW-M05-019 | M05 | System/Staff (M01) | Merge appointments when two student records are merged. | [CODE] | used lightly |
| CW-M05-020 | M05 | Staff/Admin | Maintain appointment types and type groups, cached 3 hours. | [CODE] | used heavily |
| CW-M05-021 | M05 | Staff | Compute which appointment types a given user is allowed to see. | [CODE] | used heavily |
| CW-M05-022 | M05 | Staff/Admin | Maintain rooms, cancel reasons/groups, icons, show-time-as colours. | [CODE] | used heavily |
| CW-M05-023 | M05 | Staff | Assign/remove a room on an appointment, logged as Room modification. | [CODE] | used heavily |
| CW-M05-024 | M05 | System (internal) | Refresh the "fast load" appointment cache tables on semester-boundary cutoff. | [CODE]/[NEEDS-HUMAN] | used heavily |
| CW-M05-025 | M05 | Staff/Admin, System | Maintain and load statutory holidays; one-time legacy-schedule migration path. | [CODE] | used heavily |
| CW-M05-026 | M05 | Staff | Create/update/cancel/un-cancel/delete a List-view appointment (same table as calendar). | [CODE] | used heavily |
| CW-M05-027 | M05 | Staff | Mark in/no-show/confirmed on the grid, packed into attendee MiscCode. | [CODE] | used heavily |
| CW-M05-028 | M05 | Staff | Free-time search (grid variant), simpler than the recurring-aware calendar version. | [CODE] | used heavily |
| CW-M05-029 | M05 | Staff | Closed-day management: mark a staff person's day fully closed. | [CODE] | used lightly |
| CW-M05-030 | M05 | Staff | Availability-2 marker management (free-floating calendar annotations). | [CODE] | unused at UVic |
| CW-M05-031 | M05 | Staff | Generate the "medical calendar" print document for staff books. | [CODE] | unknown |
| CW-M05-032 | M05 | Staff/Admin | Fix availability/appointment mapping drift for a date range. | [CODE] | unknown |
| CW-M05-033 | M05 | Staff | Load/create a point-of-contact record (fixed 00:00-01:00 slot appointment). | [CODE] | used heavily |
| CW-M05-034 | M05 | Staff | Update/delete a point-of-contact record. | [CODE] | used heavily |
| CW-M05-035 | M05 | Staff | Create a point of contact from a free-text message. | [CODE] | used lightly |
| CW-M05-036 | M05 | Staff | Save an email as a point of contact (drag-email-onto-student workflow). | [CODE] | used lightly |
| CW-M05-037 | M05 | Staff | Determine which appointment types are allowed for points of contact. | [CODE] | used heavily |
| CW-M05-038 | M05 | Staff | Load the current recurring-appointment set by master group code. | [CODE] | used heavily |
| CW-M05-039 | M05 | Staff | Replace a recurring series' membership and dates in one operation. | [CODE] | used heavily |
| CW-M05-040 | M05 | Staff | Edit one instance vs. the whole series, per field group, via modify-behaviour flags. | [CODE] | used heavily |
| CW-M05-041 | M05 | Staff | Check per-user edit permission across an entire recurring set. | [CODE] | used lightly |
| CW-M05-042 | M05 | Staff | Propagate attendee changes across a recurring set, with notification payload. | [CODE] | used lightly |
| CW-M05-043 | M05 | Staff (M07) | Propagate a recurring workshop's max-attendee count to every instance. | [CODE] | used heavily |
| CW-M05-044 | M05 | Student | Discover configured self-service booking "channels" (XML-setting defined). | [CODE] | used heavily |
| CW-M05-045 | M05 | Student | Load bookable availability slots for a channel, cutoff-trimmed. | [CODE] | used heavily |
| CW-M05-046 | M05 | Student | Book a self-service appointment through the full rule chain. | [CODE] | used heavily |
| CW-M05-047 | M05 | Student (pre-check) | Validate a prospective booking without committing it. | [CODE] | used heavily |
| CW-M05-048 | M05 | Student (system enforcement) | Pluggable student-booking rule chain (10 reflection-discovered rule managers). | [CODE] | used heavily |
| CW-M05-049 | M05 | Staff (ban), Student (checked) | Ban/check-ban a student from online booking via dynamic-forms date field. | [CODE] | unknown |
| CW-M05-050 | M05 | Staff, Student (via rules) | Reusable double-booking check (overlap against non-cancelled appointments). | [CODE] | used heavily |
| CW-M05-051 | M05 | Student (web, implicit) | Join a general appointment waiting list, gated by setting, capped entries. | [CODE] | unused at UVic |
| CW-M05-052 | M05 | Student (web) | View/remove own waiting-list entries. | [CODE] | unused at UVic |
| CW-M05-053 | M05 | System (web event handler) | Automatic FIFO waitlist-to-booking promotion on cancellation. | [CODE] | unused at UVic |
| CW-M06-001 | M06 | Staff, Tutor | Define availability windows for a specific date; conflicting windows rejected per-window. | [CODE] | used heavily |
| CW-M06-002 | M06 | Staff, Tutor | Apply the same time windows across many dates in one call. | [CODE] | used heavily |
| CW-M06-003 | M06 | Staff, Tutor | Delete one specific availability window (exact date+time match). | [CODE] | used heavily |
| CW-M06-004 | M06 | Staff, Tutor | Delete many specific availability windows in one call. | [CODE] | used heavily |
| CW-M06-005 | M06 | Staff, Tutor | Clear all availability for an entire day (or days). | [CODE] | used heavily |
| CW-M06-006 | M06 | Staff, System, M08, M13 | Load a person's/room's availability windows for a date range or explicit date list. | [CODE] | used heavily |
| CW-M06-007 | M06 | Staff, M05, M08 | Load availability for many people/rooms and groups at once. | [CODE] | used heavily |
| CW-M06-008 | M06 | Student self-booking (M05/M13), System | Compute unbooked availability by subtracting booked appointment slots. | [CODE] | used heavily |
| CW-M06-009 | M06 | Staff, UI widgets | List which days in a range have any availability defined. | [CODE] | used heavily |
| CW-M06-010 | M06 | Staff/Admin (implied) | Maintain AvailabilityGroup categories; only load-all operation found. | [CODE] | used heavily |
| CW-M06-011 | M06 | System (M08 auto-booking) | Treat a physical exam room as a schedulable "person" for availability purposes. | [CODE] | used heavily |
| CW-M06-012 | M06 | Staff (desktop-client-only) | Create discrete bookable availability time-blocks (v2); overlap silently dropped. | [CODE] | unused at UVic |
| CW-M06-013 | M06 | Staff | Update/delete discrete availability time-blocks (v2); delete is hard, not soft. | [CODE] | unused at UVic |
| CW-M06-014 | M06 | M05 booking logic, Staff | Free-time search and overlap queries against v2 blocks. | [CODE] | unused at UVic |
| CW-M06-015 | M06 | Staff scheduling grid | Load v2 blocks for calendar rendering, merged with appointments. | [CODE] | unused at UVic |
| CW-M06-016 | M06 | M05 booking/cancel logic (internal) | Link/unlink a v2 block to the appointment booked into it. | [CODE] | unused at UVic |
| CW-M06-017 | M06 | Staff/Admin (maintenance) | Repair stale block-to-appointment links (drift correction). | [CODE] | unused at UVic |
| CW-M06-018 | M06 | Staff (no UI consumer found) | Maintain calendar "markers" (coloured, ordered label list); no consumer found. | [CODE] | unused at UVic |
| CW-M06-019 | M06 | Intended staff seating UI (no consumer) | Load full exam seat/room inventory for seating-chart display. | [CODE] | unused at UVic |
| CW-M06-020 | M06 | Intended tree-view UI (no consumer) | Project seat inventory into a hierarchical tree for UI binding. | [CODE] | unused at UVic |
| CW-M07-001 | M07 | Staff (Path A) | Create a workshop definition (template): title, capacity, fee, up to 3 facilitators. | [CODE] | used lightly |
| CW-M07-002 | M07 | Staff | Update a workshop definition. | [CODE] | used lightly |
| CW-M07-003 | M07 | Staff | Delete a workshop definition; soft-delete if ever scheduled, hard otherwise. | [CODE] | used lightly |
| CW-M07-004 | M07 | Staff | Load one workshop definition by id. | [CODE] | used heavily |
| CW-M07-005 | M07 | Staff | List all workshop definitions visible to the caller, scoped by allowed types. | [CODE] | used heavily |
| CW-M07-006 | M07 | Staff | List workshop definitions under one appointment type. | [CODE] | used heavily |
| CW-M07-007 | M07 | Staff/Admin | List appointment types flagged as workshop types. | [CODE] | used heavily |
| CW-M07-008 | M07 | Staff | Build a tree of workshop appointment types to their definitions. | [CODE] | used heavily |
| CW-M07-009 | M07 | Staff (Path A) | Create a scheduled workshop session (appointment + workshop link + capacity override). | [CODE] | used heavily |
| CW-M07-010 | M07 | Staff | Update a scheduled workshop session. | [CODE] | used heavily |
| CW-M07-011 | M07 | Staff | Load one workshop session by appointment id, scoped by allowed types. | [CODE] | used heavily |
| CW-M07-012 | M07 | Staff | Delete a scheduled workshop session (generic M05 cascading delete). | [CODE] | used heavily |
| CW-M07-013 | M07 | Staff | List sessions scheduled under one workshop definition, by date range. | [CODE] | used heavily |
| CW-M07-014 | M07 | Staff | List "orphan" workshop-type appointments not yet linked to a definition. | [CODE] | unknown |
| CW-M07-015 | M07 | Staff | Cancel a workshop session for every attendee at once. | [CODE] | used heavily |
| CW-M07-016 | M07 | Staff | Remove one attendee from a workshop session without cancelling it. | [CODE] | used heavily |
| CW-M07-017 | M07 | Staff | Un-cancel a workshop session. | [CODE] | used heavily |
| CW-M07-018 | M07 | Staff | Re-link / move a session between workshop definitions. | [CODE] | unknown |
| CW-M07-019 | M07 | Staff/System (recurring propagation) | Override the max-attendee count for one scheduled session. | [CODE] | used heavily |
| CW-M07-020 | M07 | Staff | Update narrow parts (date/time, recurring group) of a workshop session. | [CODE] | used heavily |
| CW-M07-021 | M07 | Staff | Insert/update a workshop session's memo. | [CODE] | used heavily |
| CW-M07-022 | M07 | Staff/Admin | List appointment types usable as "workshop groups" (internal-only). | [CODE] | used heavily |
| CW-M07-023 | M07 | Student | Browse published workshops with live seat counts (Path B). | [CODE] | used heavily |
| CW-M07-024 | M07 | Student | Book a workshop seat (Path B) via raw idempotent INSERT, no capacity re-check. | [CODE] | used heavily |
| CW-M07-025 | M07 | Prospective student | Self-register a new (non-ClockWork) student account (Path B). | [CODE] | used lightly |
| CW-M07-026 | M07 | Student | View upcoming workshop bookings (reuses M05's shared control). | [CODE] | used heavily |
| CW-M07-027 | M07 | Student | Submit a general comment/question (shared control, copy-paste page-enum tag). | [CODE] | used lightly |
| CW-M07-028 | M07 | Staff (facilitator)/Student | Facilitator attendance, apply, and post-survey screens — all unreachable (redirect bug). | [CODE] | unused at UVic |
| CW-M08-001 | M08 | Staff, Instructor | Define a class test (midterm/final) for a course. | [CODE] | used heavily |
| CW-M08-002 | M08 | Instructor | Instructor submits/edits test-specific info and marks test delivered. | [CODE] | used heavily |
| CW-M08-003 | M08 | Staff | Track instructor-contacted and test-picked-up bookkeeping. | [CODE] | used heavily |
| CW-M08-004 | M08 | Staff, Student | Load class tests for a course/date range, incl. exam-request shaping. | [CODE] | used heavily |
| CW-M08-005 | M08 | Instructor, Alt contact | Confirm instructor/alt-contact owns a class test before letting them edit it. | [CODE] | used heavily |
| CW-M08-006 | M08 | Student | Student submits an exam-request for staff to manually schedule. | [CODE] | unused at UVic |
| CW-M08-007 | M08 | Staff, Instructor | List which registered students have/haven't submitted an exam-request. | [CODE] | unused at UVic |
| CW-M08-008 | M08 | Student, Staff, System | Auto-find a bookable test/exam slot given student+course+accommodations. | [CODE] | used heavily |
| CW-M08-009 | M08 | Student, Staff, System | Commit an auto-found booking (create the appointment). | [CODE] | used heavily |
| CW-M08-010 | M08 | Staff | Auto-reschedule an existing test/exam booking in place. | [CODE] | used heavily |
| CW-M08-011 | M08 | Staff, System | Legacy "find potential bookings" path (debug-capable), separate entry point. | [CODE] | unknown |
| CW-M08-012 | M08 | Staff/Admin (config) | Per-instance switch between the two auto-booking algorithms. | [CODE] | used heavily |
| CW-M08-013 | M08 | Staff, System, (WCF) | Compute accommodated extra time for a test duration. | [CODE] | used heavily |
| CW-M08-014 | M08 | Staff, System, (WCF) | Compute accommodated break time for a test duration. | [CODE] | used heavily |
| CW-M08-015 | M08 | Staff, System | Apply the full special-accommodation rule set to a proposed test window. | [CODE] | used heavily |
| CW-M08-016 | M08 | Staff | Manually create/update/delete a test booking (manual-override path). | [CODE] | used heavily |
| CW-M08-017 | M08 | Staff, Student, Instructor | Load tests by date range, exam, sitting, student, or appointment id(s). | [CODE] | used heavily |
| CW-M08-018 | M08 | Staff | Load/update per-test accommodations with discrepancy flag. | [CODE] | used heavily |
| CW-M08-019 | M08 | Instructor | Instructor per-test dynamic-form data. | [CODE] | used heavily |
| CW-M08-020 | M08 | Staff | Exam status tracking per booked test (lookup-table driven). | [CODE] | used heavily |
| CW-M08-021 | M08 | Staff | Booking note / private note per test, settable independently. | [CODE] | used heavily |
| CW-M08-022 | M08 | Staff, System | Reconcile student-reported class date/time with the actual exam record. | [CODE] | used heavily |
| CW-M08-023 | M08 | Instructor, Staff | Upload/manage exam files, with instructor/alt-contact permission scoping. | [CODE] | used heavily |
| CW-M08-024 | M08 | Staff, System (housekeeping) | Purge old / past-course-end exam files (candidate identification only). | [CODE] | unknown |
| CW-M08-025 | M08 | Instructor | Instructor acknowledges receipt of exam-booking requests before uploading. | [CODE] | unknown |
| CW-M08-026 | M08 | Staff, Instructor | Load the instructor-acknowledgement state for a booking. | [CODE] | unknown |
| CW-M08-027 | M08 | Staff | Create/update/delete a sitting (room+time invigilation block). | [CODE] | unused at UVic |
| CW-M08-028 | M08 | Staff | Load sittings by id / date / date range. | [CODE] | unused at UVic |
| CW-M08-029 | M08 | Staff | Create/update/delete a proctor, reader, or scribe. | [CODE] | unused at UVic |
| CW-M08-030 | M08 | Staff | Load all proctors / readers / scribes, or by appointment/id. | [CODE] | unused at UVic |
| CW-M08-031 | M08 | Staff | Staff exam-management grid: full/small booking views. | [CODE] | unused at UVic |
| CW-M08-032 | M08 | Staff | Staff exam-management grid: class-test-definition view. | [CODE] | unused at UVic |
| CW-M08-033 | M08 | Staff | Staff exam-management grid: unbooked students (course-context worklist). | [CODE] | used heavily |
| CW-M08-034 | M08 | Staff | Staff exam-management grid: unbooked test/exam students (summary). | [CODE] | used heavily |
| CW-M08-035 | M08 | Staff | Persist/clear a staff user's custom grid layout per view type. | [CODE] | unknown |
| CW-M08-036 | M08 | Staff | Test/exam browser: flexible per-row column projection (flags-driven). | [CODE] | used heavily |
| CW-M08-037 | M08 | Staff | Seat/room picker scoped to midterm, final, or all rooms. | [CODE] | used heavily |
| CW-M08-038 | M08 | Staff | Seat lookup and seat-availability-by-date-range. | [CODE] | used heavily |
| CW-M08-039 | M08 | Staff | Final-exams read-model view, incl. unbooked-final-exams nag list. | [CODE] | used heavily |
| CW-M08-040 | M08 | Staff | Test-bookings read-model view with computed eTestBookingsStatus. | [CODE] | used heavily |
| CW-M08-041 | M08 | Student | Student self-service booking wizard (midterm test), 8-step, fully configurable. | [CODE] | used heavily |
| CW-M08-042 | M08 | Student | Student self-service booking wizard (final exam), parallel setting namespace. | [CODE] | used heavily |
| CW-M08-043 | M08 | Staff (config), Student | Restrict booking to staff-curated date/times instead of free self-booking. | [CODE] | unknown |
| CW-M08-044 | M08 | Student | View/print accommodation letter from the test-booking area. | [CODE] | used heavily |
| CW-M08-045 | M08 | Instructor | Instructor exam/final-exam upload flow, incl. acknowledgement gate. | [CODE] | used heavily |
| CW-M08-046 | M08 | Instructor | Instructor can view previously uploaded exams. | [CODE] | used heavily |
| CW-M08-047 | M08 | Student (self-service) | Gate self-booking by registration date window and per-course usage window. | [CODE] | unknown |
| CW-M08-048 | M08 | Staff (config) | Custom SQL gate on whether a student may book. | [CODE] | unknown |
| CW-M08-049 | M08 | Staff (config/dev) | Custom hook points inside the auto-booking algorithm (compiled-at-runtime code). | [CODE] | unknown |
| CW-M09-001 | M09 | Staff (via System) | Reads per-user alert-trigger rules (`SETTING_AlertsCode`), cached; appends synthesized "required session form" rules if enabled. | [CODE] | used lightly |
| CW-M09-002 | M09 | Staff/System | Clears cached alert-trigger rules for current user; confirmed caller is desktop-client login handshake. | [CODE] | used lightly |
| CW-M09-003 | M09 | Staff (intended) | Evaluates a staff user's alert triggers against a specific student (`CheckForTriggerAlerts`); no caller found. | [CODE] | unused at UVic |
| CW-M09-004 | M09 | Staff (intended) | Gates appointment booking on alert-trigger results (`AllowedToBookAppointmentForStudent`); not called anywhere. | [CODE] | unused at UVic |
| CW-M09-005 | M09 | Staff (intended) | "Existing data" trigger type — fires if a configured dynamic-form field has a value. | [CODE] | unused at UVic |
| CW-M09-006 | M09 | Staff (intended) | "Accommodations expiry date" trigger type — fires if expiry is empty or within warning window. | [CODE] | unused at UVic |
| CW-M09-007 | M09 | Staff (intended) | "Missing info" trigger type — fires for each configured field not filled in. | [CODE] | unused at UVic |
| CW-M09-008 | M09 | Staff (intended) | "Required session form" trigger type — synthesized server-side per active required-session-form. | [CODE] | unused at UVic |
| CW-M09-009 | M09 | Staff (intended) | "Invalid student number" trigger type — shape-based length/digits-only check. | [CODE] | unused at UVic |
| CW-M09-010 | M09 | System | Desktop-client startup stamps alert-trigger-configured/blocks-booking flags; neither flag read anywhere. | [CODE] | unused at UVic |
| CW-M09-011 | M09 | System | Scheduled timer scans for due appointment reminders via `sp_LoadAppointmentsReminder`. | [CODE] | unused at UVic |
| CW-M09-012 | M09 | System (intended) | CRUD on an `AppointmentReminder` row per appointment attendee; no caller populates it. | [CODE] | unused at UVic |
| CW-M09-013 | M09 | System (intended) | Bulk-flips `AlreadyNotified`; no caller anywhere, and the backing proc doesn't exist live. | [CODE] | unused at UVic |
| CW-M09-014 | M09 | Staff/Student (intended) | Opt out/back in of appointment reminders via exclusion list; no UI caller found. | [CODE] | unused at UVic |
| CW-M09-015 | M09 | System | Group inclusion list loaded (cached) but never consulted by the enable check. | [CODE] | unused at UVic |
| CW-M09-016 | M09 | Staff/Student (intended) | Checks whether reminders are enabled for the caller (global switch + exclusion list only). | [CODE] | unused at UVic |
| CW-M09-017 | M09 | Staff (intended, desktop) | Client-side registry-persisted reminder queue; populated only by CW-M09-027's IM push; no popup class found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M09-018 | M09 | System (other modules, intended) | Logs a communication send attempt; no sender module anywhere calls this. | [CODE] | unused at UVic |
| CW-M09-019 | M09 | Staff (intended) | View a student's communication history; no caller found (no WCF contract exists for this domain). | [CODE] | unused at UVic |
| CW-M09-020 | M09 | Instructor (intended) | In-app instructor notification data model only; no manager/DAO/contract/card-loader exists. | [CODE] | unused at UVic |
| CW-M09-021 | M09 | Staff | Staff messaging login/presence/connectivity check; no server-side `IMessaging` implementation found. | [CODE] | unused at UVic |
| CW-M09-022 | M09 | Staff | Send a private or broadcast instant message, maps to/from `DropBox_IM`. | [CODE] | unused at UVic |
| CW-M09-023 | M09 | Staff | Send a file attachment over the messaging channel, maps to/from `DropBox_Attachment(Info)`. | [CODE] | used lightly |
| CW-M09-024 | M09 | Staff | List online users/users by group/online groups. | [CODE] | unused at UVic |
| CW-M09-025 | M09 | Staff | Logout of the messaging channel. | [CODE] | unused at UVic |
| CW-M09-026 | M09 | System | Duplex push callbacks server→desktop client (login/logout, message, attachment). | [CODE] | unused at UVic |
| CW-M09-027 | M09 | System | Appointment-reminder delivery piggybacked on the messaging channel; sending side not found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M09-028 | M09 | System | Calendar-refresh/double-booking broadcasts on the same channel (cross-ref M05/M06, not owned here). | [CODE] | unknown |
| CW-M09-029 | M09 | System | Alt-format media-job broadcasts on the same channel (cross-ref M14, not owned here). | [CODE] | unused at UVic |
| CW-M09-030 | M09 | Staff | Create a task (title, description, due date, reminder, group, parent). | [CODE] | used lightly |
| CW-M09-031 | M09 | Staff | Update a task; re-syncs linked clients/notes by diff; self-parenting silently prevented. | [CODE] | used lightly |
| CW-M09-032 | M09 | Staff | Soft-delete a task (`isactive=0`). | [CODE] | used lightly |
| CW-M09-033 | M09 | Staff | Mark a task completed/not completed; completing forces Progress=100. | [CODE] | used lightly |
| CW-M09-034 | M09 | Staff | Hide a task from the default list via a 4th independent lifecycle flag. | [CODE] | used lightly |
| CW-M09-035 | M09 | Staff | Load tasks with Private/Shared/Assigned visibility toggles. | [CODE] | used lightly |
| CW-M09-036 | M09 | Staff | Load completed tasks in a date range (no `removefromlist` filter, unlike CW-M09-035). | [CODE] | used lightly |
| CW-M09-037 | M09 | Staff | Load tasks as a nested tree combining groups + tasks + sub-tasks. | [CODE] | used lightly |
| CW-M09-038 | M09 | Staff | Task groups (folders) CRUD, including nested sub-groups; hard-delete, no orphan handling. | [CODE] | unused at UVic |
| CW-M09-039 | M09 | Staff | Per-task threaded notes, encrypted at rest. | [CODE] | used lightly |
| CW-M09-040 | M09 | Staff | Link a task to one or more people ("clients") with per-link notes. | [CODE] | used lightly |
| CW-M10-001 | M10 | System | Provider dispatch — reflection-loads Exchange or Google sync factory per setting. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-002 | M10 | System | Full two-way reconciliation ("slow sync") per date-chunk. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-003 | M10 | System | Incremental two-way sync ("fast sync"), Exchange only. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-004 | M10 | System | Change-detection/conflict resolution (`CheckAppointmentDiff`). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-005 | M10 | System | Create a ClockWork appointment from an unmatched external appointment. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-006 | M10 | System | Create an external appointment from an unmatched ClockWork appointment. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-007 | M10 | System | Update the ClockWork appointment from an external change. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-008 | M10 | System | Update the external appointment from a ClockWork change (gated by delegate Write permission). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-009 | M10 | System | Remove a ClockWork appointment via sync (implemented as cancel, not hard delete). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-010 | M10 | System | Remove an external appointment via sync (real delete on Exchange/Google). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-011 | M10 | Admin/System (tooling, no caller found) | Find duplicate mappings: one external appointment, many ClockWork appointments. | [CODE] | unknown |
| CW-M10-012 | M10 | Admin/System (tooling, no caller found) | Find duplicate mappings: one ClockWork appointment, many external appointments. | [CODE] | unknown |
| CW-M10-013 | M10 | Admin/System (tooling, no caller found) | Merge/clean up duplicate mappings (both directions), report-only or acting. | [CODE] | unknown |
| CW-M10-014 | M10 | System | Exchange delegate-permission check via EWS `GetDelegates`, cached 24h. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-015 | M10 | System | Google Calendar delegate/sharing permission check via `CalendarList.List`. | [CODE] | unknown |
| CW-M10-016 | M10 | System | Calendar-sync license gating + rate-limited "invalid license" email. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-017 | M10 | System | Sync-user roster validation against licensed seat count. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-018 | M10 | Admin | Admin-maintained sync-user roster (XML-blob setting, dedicated editor semantic). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-019 | M10 | System | One-time `UniqueId2` backfill, Exchange only; Google implementation is a no-op. | [CODE] | unknown |
| CW-M10-020 | M10 | System | ClockWork ↔ external appointment field translation (adapter extension methods). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-021 | M10 | System | Exchange EWS connection bootstrap; always accepts any TLS certificate. | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-022 | M10 | System | Google Calendar service-account connection bootstrap (p12/json key file). | [CODE] | unknown |
| CW-M10-023 | M10 | System | Sync-relevant filtering (skip private/all-day/recurring-in-fast-sync). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M10-024 | M10 | Admin | Settings catalog for calendar sync (~24 settings under `CLOCKWORKAPPOINTMENTSYNC`). | [CODE] | used heavily (historically; dormant since 2020) |
| CW-M11-001 | M11 | Staff/Admin | Maintain the recurring academic-term calendar (replace whole term set, validated). | [CODE] | used lightly |
| CW-M11-002 | M11 | Staff/Admin, System | Validate an academic-term list for gaps/overlaps before save. | [CODE] | used lightly |
| CW-M11-003 | M11 | Staff, System, many modules | Look up the academic term for a date/today/all terms (cached). | [CODE] | used heavily |
| CW-M11-004 | M11 | Staff, UI term-choosers | Compute/step a "Session" (term + concrete year). | [CODE] | used heavily |
| CW-M11-005 | M11 | Staff | Legacy duplicate term/session surface on `ISession`, marked `[Obsolete]`. | [CODE] | unused at UVic |
| CW-M11-006 | M11 | Staff | Remember the last-chosen value in term-chooser UI widgets. | [CODE] | used lightly |
| CW-M11-007 | M11 | Staff/Admin | Maintain Semesters (plain date range); only confirmed consumer is M15 Veterans. | [CODE] | unused at UVic |
| CW-M11-008 | M11 | Staff, System (sync) | Create/import a lookup course, incl. sync-pipeline "base" shape. | [CODE] | used heavily |
| CW-M11-009 | M11 | Staff, System, many modules | Load a single course by id / by exam id. | [CODE] | used heavily |
| CW-M11-010 | M11 | Staff | Browse courses by subject+session, instructor, date, ids, or free-text search. | [CODE] | used heavily |
| CW-M11-011 | M11 | Staff/Admin | Bulk-shift a course date range across all matching courses. | [CODE] | used lightly |
| CW-M11-012 | M11 | Staff | Maintain subjects (course prefixes), shared lookup table with instructors. | [CODE] | used heavily |
| CW-M11-013 | M11 | Staff | Maintain course timetable (weekly meeting pattern). | [CODE] | used heavily |
| CW-M11-014 | M11 | Staff | Exempt a course from the nightly data sync. | [CODE] | used lightly |
| CW-M11-015 | M11 | Staff, M08 | Flag which courses have at least one class test defined. | [CODE] | used heavily |
| CW-M11-016 | M11 | Staff | Edit course note/credits/campus/location/department label (free text). | [CODE] | used lightly |
| CW-M11-017 | M11 | Staff | Maintain instructor lookup records (shared `lucoursedata` table). | [CODE] | used heavily |
| CW-M11-018 | M11 | Staff | Assign/remove instructor(s) on a course, incl. primary swap. | [CODE] | used heavily |
| CW-M11-019 | M11 | Staff | Exempt an instructor (or one assignment) from data sync. | [CODE] | used lightly |
| CW-M11-020 | M11 | Staff | Search instructors / all assigned instructors. | [CODE] | used lightly |
| CW-M11-021 | M11 | Instructor (M12), Staff | Load an instructor's own courses, incl. "with ≥1 registered student". | [CODE] | used heavily |
| CW-M11-022 | M11 | Instructor, Alt contact | Determine which courses an instructor/alt-contact is permitted to act on (bitmask). | [CODE] | used heavily |
| CW-M11-023 | M11 | Instructor (M12) | Get unique course-registration start dates for an instructor. | [CODE] | used lightly |
| CW-M11-024 | M11 | Instructor (M12), cross-ref M04 | Instructor roster: students with approved self-registration requests. | [CODE] | used lightly |
| CW-M11-025 | M11 | Instructor (M12), Staff | Load students + accommodation info for a set of courses. | [CODE] | used heavily |
| CW-M11-026 | M11 | Staff | Maintain alternate-contact lookup records. | [CODE] | unused at UVic |
| CW-M11-027 | M11 | Staff | Assign/remove an alternate contact on a course, incl. secondary. | [CODE] | unused at UVic |
| CW-M11-028 | M11 | Staff | Load alternate contacts by course / search. | [CODE] | unused at UVic |
| CW-M11-029 | M11 | Alternate contact | Get unique course-registration start dates for an alternate contact. | [CODE] | unused at UVic |
| CW-M11-030 | M11 | Staff/Admin | Bulk instructor-management list / merge two instructor records. | [CODE] | used lightly |
| CW-M11-031 | M11 | Staff | Register a student in a course (idempotent per student+course). | [CODE] | used heavily |
| CW-M11-032 | M11 | Staff | Change/drop a course registration's status. | [CODE] | used heavily |
| CW-M11-033 | M11 | Staff | Delete a course registration (hard delete). | [CODE] | used lightly |
| CW-M11-034 | M11 | Student, Staff, Instructor, many modules | Load a student's course list for a date window. | [CODE] | used heavily |
| CW-M11-035 | M11 | Staff | Load a student's courses with student-specific academic info (grade, tuition, etc.). | [CODE] | used heavily |
| CW-M11-036 | M11 | Staff, Instructor, many modules | Load a single student+course registration record. | [CODE] | used heavily |
| CW-M11-037 | M11 | Student (self-service), M08 | Determine which currently-registered courses a student can still book tests/exams for. | [CODE] | used heavily |
| CW-M11-038 | M11 | Student, Instructor, system | Gate course availability for an action by course-usage type (extension-days setting). | [CODE] | used heavily |
| CW-M11-039 | M11 | Cross-module (M08, M12, M13) | Check whether an instructor/alt-contact teaches a given student's course. | [CODE] | used heavily |
| CW-M11-040 | M11 | Staff, Instructor, Student | Track accommodation-letter lifecycle dates on a registration. | [CODE] | used heavily |
| CW-M11-041 | M11 | Student, Staff | Get unique course-registration start dates for a student. | [CODE] | used lightly |
| CW-M11-042 | M11 | Staff, cross-ref M09/M18 | List students with active courses and still-active accommodations (batch/report feed). | [CODE] | used lightly |
| CW-M11-043 | M11 | System/Staff, cross-ref M01 | Reconcile course registrations when merging duplicate students. | [CODE] | used lightly |
| CW-M11-044 | M11 | Student | Student self-registration course picker (cross-ref M04). | [CODE] | used heavily |
| CW-M11-045 | M11 | — | Department lookup record — full CRUD exists but is unreachable (no WCF contract, no caller). | [CODE] | unused at UVic |
| CW-M12-001 | M12 | Instructor, Alt contact | Instructor/alt-contact login through the shared unified login engine. | [CODE] | used heavily |
| CW-M12-002 | M12 | System | Resolve authenticated user as instructor or alternate contact. | [CODE] | used heavily |
| CW-M12-003 | M12 | Instructor | Report a login problem (emails office staff). | [CODE] | used lightly |
| CW-M12-004 | M12 | Staff (config) | Pilot-phase login restriction (`INSTRUCTOR_RestrictLoginTo`). | [CODE] | unknown |
| CW-M12-005 | M12 | Staff (config), System | Instructor module license/enable gate. | [CODE] | used heavily |
| CW-M12-006 | M12 | Instructor | Self-service password change against legacy `userinstructor.password` column. | [CODE] | unused at UVic |
| CW-M12-007 | M12 | Instructor, Alt contact | View list of own courses for a term. | [CODE] | used heavily |
| CW-M12-008 | M12 | Instructor, Alt contact | View students in a course with an available accommodation letter. | [CODE] | used heavily |
| CW-M12-009 | M12 | Instructor, Alt contact | View one student's accommodation letter (PDF, auto-mail-merged). | [CODE] | used heavily |
| CW-M12-010 | M12 | Instructor, Alt contact | View one student's accommodation letter (HTML, inline). | [CODE] | used lightly |
| CW-M12-011 | M12 | Instructor, Alt contact | Acknowledge having viewed a student's accommodation letter. | [CODE] | used heavily |
| CW-M12-012 | M12 | Instructor, Alt contact | Browse all accommodation letters across all own courses for a term. | [CODE] | used heavily |
| CW-M12-013 | M12 | Alt contact (subject), Staff (config elsewhere) | Per-course alternate-contact delegated permissions (`ePermissionForCourse`). | [CODE] | unused at UVic |
| CW-M12-014 | M12 | Instructor, Alt contact | Create a new class-test/exam definition from the portal. | [CODE] | used heavily |
| CW-M12-015 | M12 | Instructor, Alt contact | Edit an existing class test's date/time/duration and info. | [CODE] | used heavily |
| CW-M12-016 | M12 | Instructor, Alt contact | Instructor acknowledgement of exam-booking requests (single or per-student). | [CODE] | used heavily |
| CW-M12-017 | M12 | Instructor, Alt contact | Per-exam custom dynamic-form fields. | [CODE] | used heavily |
| CW-M12-018 | M12 | Instructor, Alt contact | Upload the exam/test file (staged, type/size checked). | [CODE] | used heavily |
| CW-M12-019 | M12 | Instructor, Alt contact | View/download/remove previously uploaded exam files for a course. | [CODE] | used heavily |
| CW-M12-020 | M12 | Staff, Instructor | Email notification on test/exam info update (+ second email if date/time changed). | [CODE] | used heavily |
| CW-M12-021 | M12 | Instructor, Alt contact | Final-exam request mode: propose three ranked candidate date/times. | [CODE] | unknown |
| CW-M12-022 | M12 | Instructor, Alt contact | Final-exam request mode: choose/reuse course and existing final-exam definition. | [CODE] | unknown |
| CW-M12-023 | M12 | Instructor, Alt contact | Final-exam request mode: view students who submitted exam requests. | [CODE] | unknown |
| CW-M12-024 | M12 | Instructor, Alt contact | Final-exam request mode: confirmation/summary screen. | [CODE] | unknown |
| CW-M12-025 | M12 | Instructor, Alt contact | Instructor portal landing/help page. | [CODE] | used heavily |
| CW-M12-026 | M12 | Instructor | Generic "not allowed"/error message page (catch-all redirect target). | [CODE] | used heavily |
| CW-M13-001 | M13 | Notetaker | Notetaker signup / new account creation (wizard). | [CODE] | used lightly |
| CW-M13-002 | M13 | Notetaker, System | Notetaker registration-completeness gate (via legacy manager). | [CODE] | used lightly |
| CW-M13-003 | M13 | Notetaker | Notetaker registers interest in additional courses. | [CODE] | used lightly |
| CW-M13-004 | M13 | Notetaker | Notetaker marks self unavailable / removes a course. | [CODE] | used lightly |
| CW-M13-005 | M13 | Notetaker | Notetaker uploads lecture notes for a course. | [CODE] | unused at UVic |
| CW-M13-006 | M13 | Notetaker, Student | Notetaker/notetakee upload or view sample notes. | [CODE] | unused at UVic |
| CW-M13-007 | M13 | Notetaker | Notetaker views own course list and upload status (raw inline SQL path). | [CODE] | used lightly |
| CW-M13-008 | M13 | Notetaker | Notetaker confidentiality agreement. | [CODE] | used lightly |
| CW-M13-009 | M13 | Student | Student views their courses needing/having a notetaker. | [CODE] | used lightly |
| CW-M13-010 | M13 | Student | Student chooses their own notetaker (second raw-SQL path). | [CODE] | used lightly |
| CW-M13-011 | M13 | Student (self-service), System | Assign a notetaker to a notetakee (the one clean-contract op in this flow). | [CODE] | used lightly |
| CW-M13-012 | M13 | Student | Cancel an assigned notetaker. | [CODE] | used lightly |
| CW-M13-013 | M13 | Student | Student downloads lecture notes; download history tracked (fourth raw-SQL path). | [CODE] | unused at UVic |
| CW-M13-014 | M13 | System | Equivalent-course notetaker/notes matching (shared setting read under two names). | [CODE] | used lightly |
| CW-M13-015 | M13 | System, Staff | Scheduled/manual purge of notes marked for deletion (Notetaking-private soft delete). | [CODE] | unused at UVic |
| CW-M13-016 | M13 | Staff (admin) | Admin DataSync self-test for notetaking (diagnostic, not approval). | [CODE] | unknown |
| CW-M13-017 | M13 | Student (tutee) | Student searches for a tutor (course-scoped, falls back to keyword). | [CODE] | unknown |
| CW-M13-018 | M13 | Student | Student views "My Tutors". | [CODE] | unknown |
| CW-M13-019 | M13 | Student | Student books a tutoring appointment via shared M05 booking rule engine. | [CODE] | unknown |
| CW-M13-020 | M13 | Tutor, Student | Tutor/tutee confidentiality agreement with resign-expiry. | [CODE] | unknown |
| CW-M13-021 | M13 | Student | Student reports "can't find a tutor" / "can't find availability". | [CODE] | unknown |
| CW-M13-022 | M13 | Tutor, Staff | New tutor registration (as new person or from existing student). | [CODE] | unknown |
| CW-M13-023 | M13 | Tutor | Tutor sets/edits/removes availability (on M06's AvailabilitySchedule). | [CODE] | unknown |
| CW-M13-024 | M13 | Tutor | Tutor manages bio/profile. | [CODE] | unknown |
| CW-M13-025 | M13 | Tutor | Tutor views own appointment calendar. | [CODE] | unknown |
| CW-M13-026 | M13 | Staff, System | Staff/system activates or deactivates a tutor (configurable DynamicForms flag). | [CODE] | unknown |
| CW-M13-027 | M13 | System | Tutor eligibility/status resolution (group + authorized flag + confidentiality). | [CODE] | unknown |
| CW-M13-028 | M13 | System | Tutee eligibility/status resolution (optional authorized flag + confidentiality). | [CODE] | unknown |
| CW-M13-029 | M13 | — | Generic service-provider roster CRUD — built, unimplemented stubs (current SP model). | [CODE] | unused at UVic |
| CW-M13-030 | M13 | — | Generic provider-application workflow — built, unimplemented (both models). | [CODE] | unused at UVic |
| CW-M13-031 | M13 | Notetaking (indirect) | Legacy provider identity lookup — the one real, working read path on the legacy model. | [CODE] | used lightly |
| CW-M13-032 | M13 | — | Automatic provider-to-request matching — unimplemented on both models. | [CODE] | unused at UVic |
| CW-M13-033 | M13 | — | Generic service-request CRUD (current model) — implemented, zero UI callers, table never provisioned. | [CODE] | unused at UVic |
| CW-M13-034 | M13 | Staff (indirect, via M01 merge) | Merge duplicate students' service-provider requests (writes legacy table). | [CODE] | used lightly |
| CW-M14-001 | M14 | Student, staff | Catalog search by course (equivalent-courses aware). | [CODE] | unused at UVic |
| CW-M14-002 | M14 | Student, staff | Catalog search by ISBN/title/publisher/category/free text. | [CODE] | unused at UVic |
| CW-M14-003 | M14 | Student | External book search (Google Books). | [CODE] | unused at UVic |
| CW-M14-004 | M14 | Student | External book search (institution-defined "School Book Provider" via Reports engine). | [CODE] | unused at UVic |
| CW-M14-005 | M14 | Student | Combined/filtered book search across one, both, or neither external provider. | [CODE] | unused at UVic |
| CW-M14-006 | M14 | Student, staff | New catalog entry creation inline when submitting a request. | [CODE] | unused at UVic |
| CW-M14-007 | M14 | Staff (catalog data entry) | Per-category custom metadata via Dynamic Forms. | [CODE] | unused at UVic |
| CW-M14-008 | M14 | Student | Shopping-cart style request submission (session-scoped cart). | [CODE] | unused at UVic |
| CW-M14-009 | M14 | Student | Format-eligibility restriction by accommodation (JSON setting mapping). | [CODE] | unused at UVic |
| CW-M14-010 | M14 | Student | Proof-of-purchase requirement and upload. | [CODE] | unused at UVic |
| CW-M14-011 | M14 | Staff only | Proof-of-purchase accept/reject (cascades across request lines). | [CODE] | unused at UVic |
| CW-M14-012 | M14 | Student | Student request status list / "My Files". | [CODE] | unused at UVic |
| CW-M14-013 | M14 | Student | Confidentiality agreement gate (per module, reuses M03 mechanism). | [CODE] | unused at UVic |
| CW-M14-014 | M14 | Student | Accommodation gate on the whole module. | [CODE] | unused at UVic |
| CW-M14-015 | M14 | Student | Module license gate (`AuthorizeCore` always returns true — a no-op). | [CODE] | unused at UVic |
| CW-M14-016 | M14 | Staff (no UI found) | Media-job creation. | [CODE] | unused at UVic |
| CW-M14-017 | M14 | Staff (no UI found) | Media-job priority (manually-set field, no auto-computation found). | [CODE]/[INFERRED] | unused at UVic |
| CW-M14-018 | M14 | Staff (no UI found) | Four-track job status (general/publisher/vendor/in-house). | [CODE] | unused at UVic |
| CW-M14-019 | M14 | Staff (no UI found) | Media-job cancellation (cascades rejection + email to linked requests). | [CODE] | unused at UVic |
| CW-M14-020 | M14 | Staff (no UI found) | Media-job completion (computes next request status per proof-of-purchase state). | [CODE] | unused at UVic |
| CW-M14-021 | M14 | Staff (no UI found) | Volunteer roster management (CRUD on `AlternateFormatVolunteer`). | [CODE] | unused at UVic |
| CW-M14-022 | M14 | Staff (no UI found) | Volunteer job assignment + active/inactive flag. | [CODE] | unused at UVic |
| CW-M14-023 | M14 | Staff/volunteer (no UI found) | Volunteer working-hours logging. | [CODE] | unused at UVic |
| CW-M14-024 | M14 | Staff (no UI found) | Vendor directory (CRUD address-book). | [CODE] | unused at UVic |
| CW-M14-025 | M14 | Staff (no UI found; auto-created too) | Publisher directory (CRUD address-book, also auto-created from catalog entry). | [CODE] | unused at UVic |
| CW-M14-026 | M14 | Staff (upload)/Student (download) | Media-content file storage and per-format completion aggregation. | [CODE] | unused at UVic |
| CW-M14-027 | M14 | Student, staff | Thumbnail/cover image resolution (local-first, external fallback). | [CODE] | unused at UVic |
| CW-M14-028 | M14 | Student (recipient) | Alt-format request/job email notifications (5 mail-merge trigger points). | [CODE] | unused at UVic |
| CW-M14-029 | M14 | Inventory admin (no UI found) | Multi-catalog / category tree (dot-delimited hierarchical categories). | [CODE] | used lightly |
| CW-M14-030 | M14 | Inventory admin (no UI found) | Catalog export/import as XML template, incl. TechnoPro starter-catalog mechanism. | [CODE] | used lightly |
| CW-M14-031 | M14 | Inventory admin, inventory user (no UI found) | Catalog/category access control (per-user allowed-catalog-ids, admin bypass). | [CODE] | used lightly |
| CW-M14-032 | M14 | Inventory admin (no UI found) | Product CRUD with server-generated barcode (computed inside the stored procedure). | [CODE] | used lightly |
| CW-M14-033 | M14 | Staff (via mail merge, M17) | Barcode image rendering (Code-39) for printing. | [CODE] | used lightly |
| CW-M14-034 | M14 | Inventory admin/user (no UI found) | Product search by name/serial/barcode/category/group (LIKE + full-text variants). | [CODE] | used lightly |
| CW-M14-035 | M14 | Inventory admin (no UI found) | Product grouping (free-form, independent of category). | [CODE] | used lightly |
| CW-M14-036 | M14 | Inventory admin (no UI found) | Product accessories, photo, and attachments. | [CODE] | used lightly |
| CW-M14-037 | M14 | Inventory admin (no UI found) | Product status (admin-defined lookup, not a fixed enum). | [CODE] | used lightly |
| CW-M14-038 | M14 | Inventory admin (no UI found) | Product history/audit snapshot (every change writes a tagged `InventoryProductSnapshot` row). | [CODE] | used lightly |
| CW-M14-039 | M14 | Staff/inventory user (no UI found) | Equipment loan creation (one transaction can cover N products; async point-of-contact). | [CODE] | used lightly |
| CW-M14-040 | M14 | Staff/inventory user (no UI found) | Equipment loan return (formal archive step via dedicated procedure). | [CODE] | used lightly |
| CW-M14-041 | M14 | Staff/inventory user (no UI found) | Overdue/due-soon loan detection; no scheduled job/reminder/UI caller uses it. | [CODE] | used lightly |
| CW-M14-042 | M14 | Staff/inventory user (no UI found) | Equipment reservation (same group/many-products shape as loans); no overlap check. | [CODE] | used lightly |
| CW-M14-043 | M14 | Staff/inventory user (no UI found) | Combined availability calendar (unions active loans + open reservations). | [CODE] | used lightly |
| CW-M14-044 | M14 | Staff (via mail merge, M17) | Inventory mail-merge fields (~25 codes for loan-agreement/letter templates). | [CODE] | used lightly |
| CW-M15-001 | M15 | Student | Veterans module gate (`MODULES_ENABLED_Veterans` + licensing). | [CODE] | used lightly |
| CW-M15-002 | M15 | Student | Veteran task checklist (7-step wizard), computed live on every page load. | [CODE] | used lightly |
| CW-M15-003 | M15 | Student | Term (session) selection, restricted to current+next term. | [CODE] | used lightly |
| CW-M15-004 | M15 | Student | Register (create Clockwork account for a new veteran), via Reports+DataSync preview. | [CODE] | used lightly |
| CW-M15-005 | M15 | Student | Select VA chapter (drop-list value written to PerDate + PerStudent). | [CODE] | used lightly |
| CW-M15-006 | M15 | Student | Complete benefit-request form (chapter-titled or static screen). | [CODE] | used lightly |
| CW-M15-007 | M15 | Student | Consent to agreement form (raw-SQL review-timestamp write; locks checklist). | [CODE] | used lightly |
| CW-M15-008 | M15 | Benefit counselor (write, no UI found) / Student (read) | Benefit counselor review (text-prefix "approved" match). | [CODE] | used lightly |
| CW-M15-009 | M15 | Administrator (write, no UI found) / Student (read) | Administrator review (same mechanism as CW-M15-008). | [CODE] | used lightly |
| CW-M15-010 | M15 | Student | Submit a "change in benefit" request (separate PerDate screen). | [CODE] | used lightly |
| CW-M15-011 | M15 | Student | View previous change-in-benefit submissions (the one real WCF round trip in the module). | [CODE] | used lightly |
| CW-M15-012 | M15 | Student | Veterans-specific error/login pages. | [CODE] | used lightly |
| CW-M15-013 | M15 | None confirmed | Create a Vets benefit application — no caller found anywhere, entry point the rest of model B depends on. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M15-014 | M15 | None confirmed | Load a Vets application with wizard step-gating. | [CODE] | unused at UVic |
| CW-M15-015 | M15 | None confirmed | Save Vets chapter selection. | [CODE] | unused at UVic |
| CW-M15-016 | M15 | None confirmed | Save Vets registration/benefit-application/student-agreement step data (via CustomDataManager). | [CODE] | unused at UVic |
| CW-M15-017 | M15 | None confirmed (read reachable; write not wired to WCF) | Vets chapter catalog management (full CRUD in code; WCF exposes only reads). | [CODE] | unused at UVic |
| CW-M15-018 | M15 | System (write-only) | Vets benefit-application change history (write-only audit, no read method exists). | [CODE] | unused at UVic |
| CW-M15-019 | M15 | None (unbuilt) | Vets "change in benefit" amendment — unimplemented, no DAO support at all. | [CODE] | unused at UVic |
| CW-M15-020 | M15 | Student (recipient, via live Cards mechanism) | Veteran student benefit-status dashboard card — live loader, permanently-empty data source. | [CODE] | unused at UVic |
| CW-M15-021 | M15 | Staff (declared, not implemented) | Staff "My Applications"/"Unassigned Applications" dashboard cards — declared, no loader class exists. | [CODE] | unused at UVic |
| CW-M15-022 | M15 | None (unbuilt) | Agreement-form consent record (entity only, zero DAO/manager/caller). | [CODE] | unused at UVic |
| CW-M15-023 | M15 | None | Dead stubs on the older `Veteran` model itself (2 of 3 `IVeteranManager` methods unimplemented). | [CODE] | unused at UVic |
| CW-M16-001 | M16 | Staff/admin | Define/manage a dynamic form ("screen"). | [CODE] | used heavily |
| CW-M16-002 | M16 | Staff/admin | Define/manage fields (controls) and their option lists. | [CODE] | used heavily |
| CW-M16-003 | M16 | Student, Staff, System | Load captured dynamic-form data for a context. | [CODE] | used heavily |
| CW-M16-004 | M16 | Student, Staff, System | Save captured dynamic-form data for a context. | [CODE] | used heavily |
| CW-M16-005 | M16 | Staff/admin | Export/import a form definition (and optionally its data) as XML. | [CODE] | unknown |
| CW-M16-006 | M16 | Staff, Reports (M18) | Batch-load per-student dynamic data across many students. | [CODE] | used heavily |
| CW-M16-007 | M16 | Reports engine (M18) | Cross-reference dynamic data into report-ready flat tables. | [CODE] | used heavily |
| CW-M16-008 | M16 | Staff, Student | Per-date recurring entries (`PerDate`/"PM"). | [CODE] | used heavily |
| CW-M16-009 | M16 | Staff/admin (authoring), System (execution) | Per-form custom C# code-behind (compiled at runtime); invocation site not traced. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M16-010 | M16 | Staff | Accommodation-letter generation parameters (who/type/output-format/courses). | [CODE] | used heavily |
| CW-M16-011 | M16 | Staff | Accommodation batch-letter email run (find due letters, bulk-send, dry-run option). | [CODE] | unknown |
| CW-M16-012 | M16 | Trainee, Supervisor | Session-notes form-approval sign-off workflow; no UI caller found for any of the three contracts. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-013 | M16 | System (intended) | Legacy dynamic-data save/load shim; no caller besides its own service-manager registration. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-014 | M16 | Staff | Staff drop-list control reassignment at scale (bulk reassign/count caseload). | [CODE] | used lightly |
| CW-M16-015 | M16 | Staff/admin (intended) | Define a custom form (as one XML document); no UI caller found anywhere. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-016 | M16 | Staff/admin (intended) | Define custom data-instance fields and list items for a custom form; no UI caller found. | [CODE]/[NEEDS-HUMAN] | unused at UVic |
| CW-M16-017 | M16 | Vets module (M15) only | Save/load custom-form captured data — the one genuinely live part of Custom Forms. | [CODE] | unused at UVic |
| CW-M16-018 | M16 | Staff/admin | Define/manage a self-service Online Form. | [CODE] | used lightly |
| CW-M16-019 | M16 | Anonymous visitor, Student | Public/student Online Form submission. | [CODE] | used lightly |
| CW-M16-020 | M16 | Staff | Staff triage queue for Online Form submissions. | [CODE] | used lightly |
| CW-M16-021 | M16 | Student (logged in) | Legacy fixed "Form A/B/C" per-student forms (checkbox-gated). | [CODE] | unknown |
| CW-M16-022 | M16 | Staff/admin | Define/manage a Survey (identical model/CRUD to Online Forms). | [CODE] | unused at UVic |
| CW-M16-023 | M16 | Anonymous visitor, Student | Public/student Survey submission. | [CODE] | unused at UVic |
| CW-M16-024 | M16 | Staff | Staff triage queue for Survey submissions. | [CODE] | unused at UVic |
| CW-M16-025 | M16 | None confirmed | Generic workflow/progress-step lookup; no caller anywhere, including inside Vets itself. | [CODE] | unused at UVic |
| CW-M16-026 | M16 | Staff (as enforced on all above) | Screen-level permission gating (`ViewScreen`/`ModifyScreen`/`CreateScreen`). | [CODE] | used heavily |
| CW-M16-027 | M16 | Staff/admin (desktop client) | WinForms dynamic-screen designer (authoring counterpart to CW-M16-001/002). | [CODE] | used lightly |
| CW-M17-001 | M17 | System | ~254 predefined mail-merge placeholder codes (`#<code>#`), grouped into 13 categories. | [CODE] | used heavily |
| CW-M17-002 | M17 | System | Resolves each requested merge code's real value by querying the relevant module given a context. | [CODE] | used heavily |
| CW-M17-003 | M17 | Staff, System | Scans an uploaded template (via Aspose) or stored email-template XML for every placeholder it contains. | [CODE] | used heavily |
| CW-M17-004 | M17 | Staff | Runs every known code against a sample record so staff can preview a template before using it live. | [CODE] | used lightly |
| CW-M17-005 | M17 | System | A lighter merge operation returning merged text/HTML directly rather than a whole document/email. | [CODE] | used lightly |
| CW-M17-006 | M17 | Staff, System | Fills an uploaded Word/Text/PDF/label template with merge-code values and returns a finished document. | [CODE] | used heavily |
| CW-M17-007 | M17 | Student, Instructor, Staff, System | Auto-generates a student's accommodation letter, picking the right template by settings/override-SQL. | [CODE] | used heavily |
| CW-M17-008 | M17 | Staff, System | Produces one combined document with a merged section per course, or combines several merge contexts. | [CODE] | used lightly |
| CW-M17-009 | M17 | Staff | Fills a label-grid template (Word table) with one merged cell per recipient, using Spire.Doc. | [CODE] | used lightly |
| CW-M17-010 | M17 | Staff | A variant of the multi-context merge for test/exam sittings, applying the institution's date/time format. | [CODE] | used lightly |
| CW-M17-011 | M17 | Staff | Builds an arbitrary multi-section tabular document from typed "print items" rather than a merge template. | [CODE] | unknown |
| CW-M17-012 | M17 | Staff | Merges a template and stores the result directly into a per-student dynamic-forms file field ("signature button"). | [CODE] | used lightly |
| CW-M17-013 | M17 | System | A separate WCF operation for generating an accommodation letter for an "external logic rules" user. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M17-014 | M17 | Student, Instructor | Web pages that call the auto-merge pipeline to let the logged-in user view/download their current letter. | [CODE] | used heavily |
| CW-M17-015 | M17 | Student, Instructor (external) | MVC "external access" area downloads a letter from an emailed hashed link without a normal login. | [CODE] | used lightly |
| CW-M17-016 | M17 | Instructor | A control recording the instructor's confirmation of having viewed a student's letter. | [CODE] | used lightly |
| CW-M17-017 | M17 | System | Builds an outgoing email from a stored template's content (or "email behind document" variant). | [CODE] | used heavily |
| CW-M17-018 | M17 | Staff, System | Builds a notification email and the merged letter document in one call and attaches the document. | [CODE] | used heavily |
| CW-M17-019 | M17 | System | Runs one template against a list of merge contexts and returns one finished message per context. | [CODE] | used lightly |
| CW-M17-020 | M17 | System | Base send operation: resolves SMTP settings and sends a fully-formed message through MailBee.NET. | [CODE] | used heavily |
| CW-M17-021 | M17 | System, Staff | Sends using caller-supplied SMTP settings instead of the institution's configured default. | [CODE] | used lightly |
| CW-M17-022 | M17 | System | Resolves the default "from" address through an explicit setting, then a 12-setting feature-area chain. | [CODE] | used heavily |
| CW-M17-023 | M17 | System | Batch-send wrapper with optional test mode, delay, icon-marking, and end-of-run summary email. | [CODE] | used lightly |
| CW-M17-024 | M17 | Staff, System | Scheduled/manual batch send of accommodation-expiry letters within configured calendar "campaign windows". | [CODE] | unused at UVic (fully built; no confirmed trigger found) |
| CW-M17-025 | M17 | System | Tracks and queries per-student/course last-sent date for the batch run (read side exposed over WCF). | [CODE] | unused at UVic (tied to CW-M17-024) |
| CW-M17-026 | M17 | Staff, System | Write-only sent-email audit log row (who/what/when/success), encrypted body, keyed by email type code. | [CODE] | used heavily (105,574 live rows) |
| CW-M17-027 | M17 | Staff, System | Loads a previously saved email attachment's bytes/filename by id. | [CODE] | used lightly |
| CW-M17-028 | M17 | Staff (desktop client only) | Full CRUD on a reusable document/email template, including field-mapping dictionary. | [CODE] | used lightly (61 live rows, no confirmed authoring UI) |
| CW-M17-029 | M17 | Staff, System | Templates organized into named groups; a fixed 15-member "meaning" taxonomy. | [CODE] | used heavily (6 live groups) |
| CW-M17-030 | M17 | System | Online Forms/Surveys and a DynamicScreens control load a configured template by id for confirmation emails. | [CODE] | used heavily |
| CW-M17-031 | M17 | Staff, System | Loading a `.pdf` template checks a separate product license ("Pdf Template"); Word/Text/HTML do not. | [CODE] | used lightly |
| CW-M17-032 | M17 | Staff | Opens the staff member's own Outlook or builds a `mailto:` link; legacy desktop tools only. | [CODE] | unknown |
| CW-M17-033 | M17 | — | Loads a PDF and lists its fillable AcroForm field names via Aspose.Pdf. | [CODE] | unused at UVic |
| CW-M17-034 | M17 | — | Builds `.ics`/`.vcs` calendar-invite content and sends via a standalone raw SMTP client. | [CODE] | unused at UVic |
| CW-M17-035 | M17 | System (many modules) | Generic DB-blob/Azure-blob file upload/download/delete with temp-vs-persistent staging. | [CODE] | unused at UVic |
| CW-M17-036 | M17 | System | WCF `IFileStorage.GetFile/SaveFile`, a naming collision with M22's software-update file distribution. | [CODE] | unknown |
| CW-M18-001 | M18 | Staff | Create/update/delete a `Report`: title, description, ordered function steps, declared parameters, group, order. | [CODE] | used heavily (243 live reports) |
| CW-M18-002 | M18 | Staff | Report grouping/tree organization: create/delete groups, move/reorder reports and groups, bulk alphabetize. | [CODE] | used heavily (26 live report groups) |
| CW-M18-003 | M18 | Staff | ~156 distinct self-describing step types a report's pipeline can be built from. | [CODE] | used heavily |
| CW-M18-004 | M18 | Staff, system, other modules | Execution engine resolving which steps to run and splitting them between client and server tiers. | [CODE] | used heavily (119,337 recorded executions) |
| CW-M18-005 | M18 | Staff | SQL-based steps: query the ClockWork DB, an arbitrary external DB, or Oracle; or canned loaders. | [CODE] | used heavily |
| CW-M18-006 | M18 | Staff | "Execute C#" dynamic-script steps (modern and legacy variants), compiled at runtime via CodeDom. | [CODE] | used heavily |
| CW-M18-007 | M18 | Staff | ~85 legacy table-transformation step types dispatched through one large switch. | [CODE] | used heavily |
| CW-M18-008 | M18 | Staff, system | Data-sync step family letting a report pipeline perform or feed the university data-sync process. | [CODE] | used heavily |
| CW-M18-009 | M18 | Staff | Batch email/mail-merge step sending one mail-merged email per result row (modern and legacy variants). | [CODE] | used lightly |
| CW-M18-010 | M18 | Staff | Column-level encrypt/decrypt steps on the current table's data. | [CODE] | used lightly |
| CW-M18-011 | M18 | Staff, WinForms client | Dynamic-Forms cross-reference steps and a standalone WCF service merging data into a table. | [CODE] | used lightly |
| CW-M18-012 | M18 | TechnoPro, staff | TechnoPro-authored/signed report distribution with tamper-check/revert; vendor-owned items protected. | [CODE] | used heavily |
| CW-M18-013 | M18 | Staff | Report (or set) export/import as self-contained XML, for personal copy or system update. | [CODE] | unknown |
| CW-M18-014 | M18 | Staff | Duplicates one or more reports in place with a new id and "Clone of..." title. | [CODE] | unknown |
| CW-M18-015 | M18 | Staff | A report can carry bound output templates (e.g. Excel/Word layout) with checksum and order. | [CODE] | unused at UVic |
| CW-M18-016 | M18 | Staff, system | Every execution recorded with who/when/location; reports track own last-executed date/user and a note. | [CODE] | used heavily (119,337 execution-log rows) |
| CW-M18-017 | M18 | System (job) | Generic Hangfire job type running a report ID with optional parameters unattended. | [CODE] | used heavily |
| CW-M18-018 | M18 | Staff/admin | The only confirmed web UI for running a report ad hoc, gated by re-authentication. | [CODE] | used lightly |
| CW-M18-019 | M18 | Staff | WinForms report-builder/runner tool, structurally a hybrid of an original pre-WCF engine and newer glue. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M18-020 | M18 | Staff (configures), other modules (consume) | At least six modules let staff point a setting at a report ID as a data source/action embedded in their own screen. | [CODE] | used heavily |
| CW-M18-021 | M18 | None | `MonitoringLists` — a "watch this report" dashboard-widget config, fully shaped but with no manager/DAO/contract/caller. | [CODE] | unused at UVic |
| CW-M18-022 | M18 | None | `SummaryManagement` — two unconnected generations, both unreachable; one ships non-Clockwork demo data. | [CODE] | unused at UVic |
| CW-M18-023 | M18 | Staff | Three built-in fallback parameter-collection forms (date range, student number, encrypted student number). | [CODE] | unknown |
| CW-M19-001 | M19 | System/job | Nightly batch student/course sync trigger: looks up a report-id setting and runs that report. | [CODE] | used heavily |
| CW-M19-002 | M19 | System/job | Per-student sequential batch loop; a working 4-way-parallel alternative exists but is never called. | [CODE] | used heavily |
| CW-M19-003 | M19 | System/job | Per-student full-report round trip — the sync unit of work, running two full report executions per student. | [CODE] | used heavily |
| CW-M19-004 | M19 | Student (indirectly), System | On-demand full sync for a newly self-registering student, called live from 5 web registration flows. | [CODE] | used heavily |
| CW-M19-005 | M19 | System, other modules | Course-only single-student sync, a narrower variant of the on-demand full sync. | [CODE] | used lightly |
| CW-M19-006 | M19 | System, staff (via other modules) | Read-only preview of a student's current SIS data with no write to Clockwork. | [CODE] | used lightly |
| CW-M19-007 | M19 | System | Course-catalog field-level diff and update (instructors, timetable, campus/department, note, credits). | [CODE] | used heavily |
| CW-M19-008 | M19 | System | Course registration add/drop/undrop diff against the SIS feed, with an end-of-term drop buffer. | [CODE] | used heavily |
| CW-M19-009 | M19 | Staff (sets), System (honours) | Three independent exemption flags suppressing sync at course/registration/instructor-assignment granularity. | [CODE] | used lightly |
| CW-M19-010 | M19 | System | Course-level dedup within one batch run so a shared course's fields are recalculated once per batch. | [CODE] | used heavily |
| CW-M19-011 | M19 | System | Auto-creates an instructor or subject on the fly if the SIS references one Clockwork doesn't have. | [CODE] | used lightly |
| CW-M19-012 | M19 | System | Final-exam class-test-definition sync from external exam date/time/location fields. | [CODE] | used lightly |
| CW-M19-013 | M19 | Staff/System (consumed by M13) | Notetaker external-course preview, resolving a notetaker's username to a student number. | [CODE] | used lightly |
| CW-M19-014 | M19 | System | Generic per-student field sync engine deciding per field whether to clear/update/do-nothing. | [CODE] | used heavily |
| CW-M19-015 | M19 | Student (self-service), System | Online-Intake-form SIS prefill and finalization/sync of the intake queue entry. | [CODE] | used heavily (2,657 live people_intake rows) |
| CW-M19-016 | M19 | System (via report steps) | Generic flat-file/table import into `CUSTOM_*` staging tables with encryption and column mapping. | [CODE] | used lightly |
| CW-M19-017 | M19 | System (via report steps) | Read-back of `CUSTOM_*` table data, decrypting and translating column names, including custom-SQL support. | [CODE] | used lightly |
| CW-M19-018 | M19 | System | Course-catalog bootstrap from a staged `CUSTOM_courses`-style table. | [CODE] | unused at UVic (confirmed defect: live proc returns unrelated data) |
| CW-M19-019 | M19 | System | Legacy "old courses" sync variant, a second parallel course-import code path. | [CODE]/[NEEDS-HUMAN] | unknown |
| CW-M19-020 | M19 | System | Batch-sync run logging (expected count up front, actual success count/error at end). | [CODE] | used heavily |
| CW-M19-021 | M19 | None (dead) | Legacy flat-file sync utility, hardcoded to two tables; zero callers, superseded by CW-M19-016/017. | [CODE] | unused at UVic |
| CW-M19-022 | M19 | None confirmed live | Generic ad hoc SQL execution facade; defaults to Clockwork's own DB, no validation or permission check. | [CODE] | unused at UVic |
| CW-M19-023 | M19 | None confirmed live | Schema introspection helpers (table/column existence check, parameter-substitution render). | [CODE] | unused at UVic |
| CW-M19-024 | M19 | None (dead) | Named-pipe bridge to a separate on-box process; zero callers. | [CODE] | unused at UVic |
| CW-M19-025 | M19 | TechnoPro (inferred) | One-time student-account creation from a legacy system, idempotent by student number. | [CODE] | unused at UVic |
| CW-M19-026 | M19 | TechnoPro (inferred) | Per-student/per-date/accommodation Dynamic-Forms data migration into shared storage. | [CODE] | unused at UVic |
| CW-M19-027 | M19 | TechnoPro (inferred) | Appointment migration with date validation and duplicate detection. | [CODE] | unused at UVic |
| CW-M19-028 | M19 | TechnoPro (inferred) | File migration into a file-list Dynamic-Forms control, skipping already-recorded files. | [CODE] | unused at UVic |
| CW-M19-029 | M19 | None (code doesn't exist) | Course and test/exam migration — declared with full signatures but both bodies are `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M19-030 | M19 | TechnoPro (inferred) | Migration preview mode (`PreviewOnly`) reporting what would happen without writing. | [CODE] | unused at UVic |
| CW-M19-031 | M19 | TechnoPro (inferred) | Generic string-to-string value remapping for staging data before migration. | [CODE] | unused at UVic |
| CW-M19-032 | M19 | TechnoPro (inferred) | Staging-table-to-migration-object parsing helpers. | [CODE] | unused at UVic |
| CW-M19-033 | M19 | None (unreached) | `IDataMigration` itself has no WinForms/REST/local client-manager layer and no confirmed caller anywhere. | [CODE] | unused at UVic |
| CW-M19-034 | M19 | None confirmed live | Duplicate lookup-course detection by Term/Duration/Subject/Course/Section/TimeOfDay with overlapping dates. | [CODE] | unused at UVic |
| CW-M19-035 | M19 | None confirmed live | Duplicate lookup-course merge, repointing ~24 table/column pairs to the surviving course. | [CODE] | unused at UVic |
| CW-M19-036 | M19 | None confirmed live | "Removing" a duplicate course disables triggers and shifts its dates 20 years into the past. | [CODE] | unused at UVic |
| CW-M19-037 | M19 | None confirmed live | Duplicate course-registration cleanup for students, keeping the most recent letter-issued row. | [CODE] | unused at UVic |
| CW-M19-038 | M19 | None confirmed live | Duplicate course-registration cleanup for service providers, with an inconsistent tie-break rule. | [CODE] | unused at UVic |
| CW-M19-039 | M19 | None (orphaned) | `MergeDuplicateCourses` has no WCF contract, service, client-manager, or job of any kind anywhere. | [CODE] | unused at UVic |
| CW-M19-040 | M19 | None confirmed live | Legacy Dynamic-Forms decrypted-data preview and bulk re-encrypt/decrypt across historical values. | [CODE] | unused at UVic |
| CW-M19-041 | M19 | None confirmed live | Legacy staff-signature extraction from a hand-rolled mini binary format. | [CODE] | unused at UVic |
| CW-M19-042 | M19 | None confirmed live | Legacy per-user web-setting lookup from `websettings2`, a second independent code path to the same table M18 reads. | [CODE] | unused at UVic |
| CW-M19-043 | M19 | None (orphaned) | Manager operations beyond their own WCF contract's surface (`SaveLegacyStudentNote`, unimplemented `GetPersonEmailPhone`). | [CODE] | unused at UVic |
| CW-M20-001 | M20 | System/admin | `ClockWorkServerJob` create/update keeps the DB row and Hangfire's recurring-job set in lock-step. | [CODE] | used heavily (10 live jobs, actively syncing) |
| CW-M20-002 | M20 | System/admin | Three schedule types (Daily/Weekly/Monthly) each compile to a 5-field cron string and serialize to XML. | [CODE] | used heavily |
| CW-M20-003 | M20 | System/admin | Enable/Disable a job toggles the DB flag and adds/removes the Hangfire recurring job together. | [CODE] | used heavily |
| CW-M20-004 | M20 | System/admin | Removes a job's DB row and its Hangfire recurring job; steps/logs cascade-delete at the DB level. | [CODE]/[NEEDS-HUMAN] | used lightly |
| CW-M20-005 | M20 | System/admin | "Run now" builds and enqueues the same Hangfire batch chain as the cron trigger. | [CODE] | used lightly |
| CW-M20-006 | M20 | System/admin | A job's steps run strictly in order as one Hangfire batch chain; inactive steps are skipped with a warning log. | [CODE] | used heavily |
| CW-M20-007 | M20 | System/admin | Plugin-style job-type registry reflecting over the one compiled assembly for discoverable job types. | [CODE] | used heavily |
| CW-M20-008 | M20 | System | Each step is run by resolving its class name via reflection and instantiating it. | [CODE] | used heavily |
| CW-M20-009 | M20 | System/admin | Per-job Windows-impersonation credentials are captured/encrypted/persisted but never read or applied. | [CODE] | unused at UVic |
| CW-M20-010 | M20 | System | Per-step execution logging with a per-run correlation GUID; logging is fire-and-forget. | [CODE] | used heavily (15,323 live execution-log rows) |
| CW-M20-011 | M20 | System/admin | Execution-log queries by job+date-range, or across all jobs for a date range. | [CODE] | unknown (no UI found to query) |
| CW-M20-012 | M20 | None (dead) | Fully-implemented DB-vs-Hangfire recurring-job reconciliation with zero callers anywhere. | [CODE] | unused at UVic |
| CW-M20-013 | M20 | System | Job type: Data Sync all students (wraps M19's `RunBatchDataSync`). | [CODE] | used heavily |
| CW-M20-014 | M20 | System | Job type: checks/renews the server's own WCF/HTTPS certificate. | [CODE] | unknown |
| CW-M20-015 | M20 | System | Job type: DB maintenance — the step's parameter text is a literal T-SQL script executed unsandboxed. | [CODE] | unknown |
| CW-M20-016 | M20 | System | Job type: sends automatic email reminders via a configured report + email template. | [CODE] | used heavily |
| CW-M20-017 | M20 | System | Job type: moves flat-file data into ClockWork lookup tables (wraps M19's `RunMoveDataIntoClockWork`). | [CODE] | unknown |
| CW-M20-018 | M20 | System | Job type: generic "run this report with these parameters" (no email behavior). | [CODE] | used heavily |
| CW-M20-019 | M20 | System | Job type: sleeps for a configured number of minutes to throttle a pipeline. | [CODE] | unknown |
| CW-M20-020 | M20 | System/admin | `ClockWorkDailyJob` legacy report-runner task CRUD (table + report + arguments + active flag). | [CODE] | unused at UVic (decommissioned) |
| CW-M20-021 | M20 | System (triggered externally) | `ClockWorkDailyJob` grouped run of every active task's report, continuing past individual failures. | [CODE]/[NEEDS-HUMAN] | unused at UVic (historically ran extensively) |
| CW-M20-022 | M20 | System | `ClockWorkDailyJob` two-level run logging (group-level + per-task). | [CODE] | unused at UVic |
| CW-M20-023 | M20 | System (self-diagnostic) | A `ClockWorkAudit` check decides which job system "should" be live and validates its shape/recency. | [CODE] | unknown |
| CW-M20-024 | M20 | System | Lightweight named-timer scheduler running 3 fixed, non-configurable `System.Timers.Timer`s in-process. | [CODE] | used lightly |
| CW-M21-001 | M21 | System/Staff (intended) | Runs every enabled self-diagnostic check in one pass, skipping any type flagged disabled. | [CODE] | unused at UVic |
| CW-M21-002 | M21 | System/Staff (intended) | Runs one named self-diagnostic check by reflection, swallowing load/run failures into a Failed result. | [CODE] | unused at UVic |
| CW-M21-003 | M21 | System (intended) | Check: login authentication/authorization context settings are configured and not all disabled. | [CODE] | unused at UVic |
| CW-M21-004 | M21 | System (intended) | Check: 5 configured data-sync preview/import reports return expected columns. | [CODE] | unused at UVic |
| CW-M21-005 | M21 | System (intended) | Check: settings that are supposed to point at a DynamicForms control id actually resolve to a real field. | [CODE] | unused at UVic |
| CW-M21-006 | M21 | System (intended) | Check: every active accommodation-letter template actually renders a real PDF mail-merge. | [CODE] | unused at UVic |
| CW-M21-007 | M21 | System (intended) | Check: every list/dropdown DynamicForms field's configured lookup list has items. | [CODE] | unused at UVic |
| CW-M21-008 | M21 | System (intended) | Check: scheduled-job configuration/recency for whichever job engine (new or legacy) is configured. | [CODE] | unused at UVic |
| CW-M21-009 | M21 | System (intended) | Check: point-of-contact appointment-type groups/types/screens are configured consistently. | [CODE] | unused at UVic |
| CW-M21-010 | M21 | System (intended) | Check: outbound email works by sending a real test email to a hardcoded TechnoPro address. | [CODE] | unused at UVic |
| CW-M21-011 | M21 | System (intended) | Check: 3 unrelated "best practice" legacy settings have specific expected values. | [CODE] | unused at UVic |
| CW-M21-012 | M21 | System (intended) | Check: database separation (files DB genuinely separate) and SQL-login role membership across 3 connections. | [CODE] | unused at UVic |
| CW-M21-013 | M21 | System (intended) | Check: self-registration per-user and per-instance accommodation-request flags agree. | [CODE] | unused at UVic |
| CW-M21-014 | M21 | System (intended) | Check: "Use ClockWork Server" flag is enabled. | [CODE] | unused at UVic |
| CW-M21-015 | M21 | System (intended, almost unused) | Lean "who/when created/modified" metadata type, populated for exactly one entity. | [CODE] | unused at UVic |
| CW-M21-016 | M21 | System | Shared static row-mapping helper reading 4 columns off any `IDataReader` for the above. | [CODE] | unused at UVic |
| CW-M21-017 | M21 | — | Rich "who/when" metadata variant with full `PersonBase` objects; zero consumers of any kind. | [CODE] | unused at UVic |
| CW-M21-018 | M21 | Admin/DBA (intended) | Exports selected config/reference data as a literal SQL insert script, re-encrypted for a destination key. | [CODE] | unused at UVic |
| CW-M21-019 | M21 | Admin/DBA (intended) | Exports selected table groups as a binary XML-DataSet snapshot file. | [CODE] | unused at UVic |
| CW-M21-020 | M21 | Admin/DBA (intended) | Restores a binary snapshot file into the current database, refusing unless the DB is near-empty. | [CODE] | unused at UVic |
| CW-M21-021 | M21 | System/Staff (intended, the one working piece) | Marks a specific list of record ids for deletion via a real stored procedure on a separate connection. | [CODE] | unused at UVic |
| CW-M21-022 | M21 | Staff (intended, broken) | Exempt/un-exempt an item from deletion — both DAO methods execute an empty SQL string. | [CODE] | unused at UVic |
| CW-M21-023 | M21 | Staff (intended) | Load or delete a single marked-for-deletion item by id — both `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M21-024 | M21 | Staff (intended) | Load all marked-for-deletion items of a type — `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M21-025 | M21 | Staff (intended) | Define/enable/disable a deletion job — every DAO operation runs empty SQL text or throws. | [CODE] | unused at UVic |
| CW-M21-026 | M21 | Staff/System (intended) | Discovers which records match a job's rule; only 1 of 10 type classes is a real, partial implementation. | [CODE] | unused at UVic |
| CW-M21-027 | M21 | Staff/System (intended) | Moves marked items into a temp/archive area — unimplemented/no-op for every type. | [CODE] | unused at UVic |
| CW-M21-028 | M21 | Staff/System (intended) | Permanently deletes temp items — `NotImplementedException` for every type. | [CODE] | unused at UVic |
| CW-M21-029 | M21 | Staff/System (intended) | Orchestrates running every active deletion job or one job now — both `NotImplementedException`. | [CODE] | unused at UVic |
| CW-M21-030 | M21 | System (infra, not a feature) | 7 plain per-subsystem `OperationContext` subclasses carrying 1-2 extra fields each. | [CODE] | used heavily |
| CW-M21-031 | M21 | System | One-way WCF appointment-log message fired on every appointment create/modify/delete. | [CODE]/[NEEDS-HUMAN] | used heavily |
| CW-M21-032 | M21 | System | Records one coalesced "what changed" row per appointment edit, collapsing rapid edits within 2 seconds. | [CODE] | used heavily (1,231,830 live rows) |
| CW-M21-033 | M21 | System | Records a deletion tombstone row on appointment delete. | [CODE] | used heavily (15,586 live rows) |
| CW-M21-034 | M21 | System | Snapshots the full appointment row before any change commits, called from 40+ sites across M05-M10. | [CODE] | used heavily (1,642,346 live rows) |
| CW-M21-035 | M21 | Staff (intended) | View a "what fields changed, by whom, when" list for an appointment, via a UNION query reader. | [CODE] | unused at UVic |
| CW-M21-036 | M21 | Staff (intended) | Reconstructs an appointment's full state at each history point via fuzzy timestamp attribution. | [CODE] | unused at UVic |
| CW-M21-037 | M21 | Staff (via M19 tooling) | Saves a legacy per-student dynamic-field note value. | [CODE] | unused at UVic |
| CW-M22-001 | M22 | System | Server connection info (hostnames) resolved from the Windows registry, keyed by IIS virtual-app name. | [CODE] | used heavily |
| CW-M22-002 | M22 | System | Preferred WCF binding negotiation read from a legacy setting at server startup. | [CODE] | used heavily |
| CW-M22-003 | M22 | WinForms desktop client | Client bootstrap handshake returning a one-shot startup bundle (rooms, forms, sessions, permissions, nonce). | [CODE] | unknown |
| CW-M22-004 | M22 | WinForms desktop client | Per-person warm-cache bundle ("cache cluster") bulk-prefetching settings/permissions/forms/lookup lists. | [CODE]/[INFERRED] | unknown |
| CW-M22-005 | M22 | System | Server self-bootstrap with DB connectivity retry before running full initialization. | [CODE] | used heavily |
| CW-M22-006 | M22 | System (deployment) | Declares up to 6 named server instances that can run side by side on one box. | [CODE] | used lightly |
| CW-M22-007 | M22 | System | Daily expired-session cleanup timer. | [CODE] | used heavily |
| CW-M22-008 | M22 | System | Appointments-reminder timer, interval/on-off gated by raw MiscSafe keys. | [CODE] | used lightly |
| CW-M22-009 | M22 | System (read by ~15 modules) | Institution-wide "Web Setting" catalog: ~878 codes across 33 licensable groups, per-server-instance. | [CODE] | used heavily (293/878 live rows) |
| CW-M22-010 | M22 | System | Setting read/write/cache manager with 30-minute sliding-expiration group/setting caching. | [CODE] | used heavily |
| CW-M22-011 | M22 | WinForms/Web/REST | Three-mode WCF access to the Setting catalog; 146 files in `ClockWorkWeb` alone reference it. | [CODE] | used heavily |
| CW-M22-012 | M22 | Admin (metadata only) | Setting groups declare a licensed-product link that no runtime code ever reads/enforces. | [CODE] | unused at UVic |
| CW-M22-013 | M22 | System | The single-row-per-code `misc` table accessed through four separate, redundant code paths. | [CODE] | used lightly (8 live rows) |
| CW-M22-014 | M22 | Admin (desktop) | WCF-exposed LDAP connection info + login method store over the `misc` table. | [CODE] | used lightly |
| CW-M22-015 | M22 | System | `MiscSafe`, a fourth, schema-free key/value store with no enum catalog. | [CODE] | used heavily (65 live rows) |
| CW-M22-016 | M22 | System (dropdown population) | Generic "all distinct values from a DB column" lookup, misleadingly named a settings mechanism. | [CODE] | used heavily |
| CW-M22-017 | M22 | Admin/IT (server box only) | Local-only install/connectivity diagnostic console (DB test, email test, log test, config encrypt/decrypt, LDAP test). | [CODE] | unknown |
| CW-M22-018 | M22 | Admin | Admin cache-reset page with its own ad hoc re-login check before clearing all server/web caches. | [CODE] | unknown |
| CW-M22-019 | M22 | Admin | Ad hoc "re-auth and run any report by id" admin page, independent of the main session. | [CODE] | unknown |
| CW-M22-020 | M22 | System (many modules) | Generic swappable file-storage abstraction (`IFileStorage`) over a DB-blob or Azure backend. | [CODE] | unused at UVic |
| CW-M22-021 | M22 | System | Azure Blob storage + short-lived SAS token issuance for client-direct blob access. | [CODE] | used lightly |
| CW-M22-022 | M22 | System | Signed/encrypted (PGP) file storage via a hardcoded-keypair implementation. | [CODE] | unknown |
| CW-M22-023 | M22 | System | Short-lived scratch-file staging before a file is attached to a final record. | [CODE] | unused at UVic |
| CW-M22-024 | M22 | System | Generic "FTP" connection utility that always actually wires up SFTP (Renci.SshNet), never plain FTP. | [CODE] | unknown |
| CW-M22-025 | M22 | System | Multi-tier patch/update execution across server/desktop/web/DB tiers with logging and optional email summary. | [CODE] | used heavily (14 live rows) |
| CW-M22-026 | M22 | WinForms desktop client (and web auto-updater) | WCF update distribution/check surface with no permission check on any operation. | [CODE] | used heavily |
| CW-M22-027 | M22 | System | Opt-in update-completion email notification, mail-merged via M17, skipped for hot-fixes. | [CODE] | used lightly |
| CW-M22-028 | M22 | System (ops) | Two parallel Windows auto-updater services running a daily jittered timer to check/apply web-tier updates. | [CODE] | used heavily |
| CW-M22-029 | M22 | Admin (desktop) | License key import and validation, storing keys and per-product validation parameters. | [CODE] | used lightly (21 live rows) |
| CW-M22-030 | M22 | System (several modules' admin paths) | Per-product license state check consulted by M10's calendar-sync admin and M17's letter generation. | [CODE] | used lightly |
| CW-M22-031 | M22 | System | Server-startup "CAL" license check, cached if valid; no WCF operation found gating on its result. | [CODE] | used heavily (runs every boot, unenforced) |
| CW-M22-032 | M22 | System (Reports/DynamicForms/MagneticCard/Authentication) | Shared runtime C#-compilation wrapper parameterized per consumer type. | [CODE] | used heavily |
| CW-M22-033 | M22 | Admin (via desktop/web) | Generic server-side cache invalidation by named cache-item type or wildcard. | [CODE] | unknown |
| CW-M22-034 | M22 | System | One-way people-cache preload signal, documented for MSMQ-based services. | [CODE] | unknown |
| CW-M22-035 | M22 | System | In-process, non-clustered `Dictionary`-backed cache store with its own expiry timer. | [CODE] | used heavily |
| CW-M22-036 | M22 | System (nearly every module) | Cross-cutting Entity/DTO "Adapters" translation layer spanning almost every business domain. | [CODE] | used heavily |
| CW-M22-037 | M22 | System/QA (not user-facing) | Internal performance/load-test harness for synthetic scenarios. | [CODE] | unused at UVic |
| CW-M22-038 | M22 | WinForms desktop client | "Someone else may be editing this" advisory broadcast — a peer ping, not a lock. | [CODE] | unused at UVic |
| CW-M22-039 | M22 | System (admin/migration tooling) | Legacy/batch encryption utility surface including a "find and re-encrypt legacy plaintext" batch operation. | [CODE] | unknown |
| CW-M22-040 | M22 | System | Connection-string/DB-connection value objects describing which DB a server instance/update step targets. | [CODE] | used heavily |
| CW-M23-001 | M23 | — | Create/delete invoice; add payment to invoice; close invoice — interface declared, zero implementing classes. | [CODE] | unused at UVic |
| CW-M23-002 | M23 | — | Create/update/delete a billable catalog item — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-003 | M23 | — | Attach/remove a payment against a specific invoice — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-004 | M23 | — | Create/update/delete a standalone payment — interface only, no implementation. | [CODE] | unused at UVic |
| CW-M23-005 | M23 | — | CRUD plus load line items within a payment — the only manager with read operations; still no implementation. | [CODE] | unused at UVic |
| CW-M23-006 | M23 | System (if ever called) | Outstanding-balance and per-item taxed-cost calculation logic living directly on entity classes. | [CODE] | unused at UVic (no live DB tables at all) |
