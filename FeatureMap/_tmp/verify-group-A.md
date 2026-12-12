# Verification fragment — Group A (M01-M04)

Independent double-check of the "### New (interface/implementation tracing)" entries in
`FeatureMap/synthesis/bug-register.md` for modules M01 (People, accounts and identity), M02 (Permissions and user
settings), M03 (Intake, cases and student files), and M04 (Accommodations and requests). Baseline entries were out
of scope and not touched. Module section boundaries were re-confirmed by grep for `^## M` headers rather than
trusting the line numbers in the assignment (M01 starts at line 124, M02 at 179, M03 at 216, M04 at 273, M05 at
321 in the version reviewed).

---

## M01 — People, accounts and identity

### BUG-M01-006
**Verdict:** CONFIRMED
**Register claim:** A hardcoded cryptographic shared secret in `MembershipManager.ValidateClockWorkHashingAuthentication` authorizes the desktop hash-login path and a REST authorization handler, unlike the correctly-implemented web-SSO hash path next to it; VERIFIED for the secret/desktop path, UNVERIFIED whether the REST handler is registered live.
**What I independently read:** `MembershipManager.cs` (`ValidateClockWorkHashingAuthentication`, `_TryLogon(ClockWorkHashAuthentication,...)`), `HashMessageHandler.cs`, `ClockWorkAuthenticationManager.cs` (`TryToAuthenticationPortalHashing`), and a repo-wide grep for `AddAuthorization`/`AuthorizationPolicy` registrations.
**Finding:** Confirmed exactly as written. `ValidateClockWorkHashingAuthentication` builds a `HashingOperationContext` with a literal, hardcoded `HashingKey` string literal and feeds it to `HashingAuthenticationManager.ValidateClockWorkHash`; it is called from the desktop hash-login path `_TryLogon(ClockWorkHashAuthentication,...)` and from `HashMessageHandler` (an ASP.NET Core `AuthorizationHandler<HashMessageRequirement, ClockWorkHashAuthentication>` — the "REST authorization handler"). By contrast, `ClockWorkAuthenticationManager.TryToAuthenticationPortalHashing` (the web-SSO/"Portal" hash path) sources its `HashingKey` from `SettingManager.CurrentInstance.GetSettingValue<string>(Setting.LOGIN_Hashing_Authentication_key)` — a real configured setting, not a literal. A repo-wide search found no `AddAuthorization`/policy registration anywhere tying `HashMessageRequirement` to a live endpoint, so the REST-handler-registration half is correctly left UNVERIFIED — that data genuinely isn't present in this source tree, not a shortcut by the original pass.

### BUG-M01-007
**Verdict:** CONFIRMED
**Register claim:** `MembershipManager.TryLogon`'s "login as another user" overload returns a misleading `true` with a null ticket, or crashes with `NullReferenceException`, whenever the caller's own password check fails; confirmed live because `ServerExecutingContext` subscribes to the triggering event at startup.
**What I independently read:** `MembershipManager.cs` (`TryLogon(string,string,string,ClientParameters,out AuthenticationSession)` and `_TryLogon`), `ClockWorkServer.Core.Impl/ServerExecutingContext.cs` (`InitUserLogon`, `Init`), `MembershipServiceManager.cs` (`LogonAsUser`).
**Finding:** Confirmed. The method's final block — raising `OnUserLogon` and `return true;` — sits outside the `if (flag2)` (impersonation-lookup) branch, so it runs unconditionally even when the admin's own `_TryLogon` call failed (in which case `ticket` is left `null`). With no subscriber this silently returns `true` with a null ticket; with a subscriber, `ticket.User.UserId` throws `NullReferenceException`. `ServerExecutingContext.InitUserLogon()` subscribes `membershipManager_OnUserLogon` to `OnUserLogon`, and is called unconditionally from `Init()` once connected to the database — i.e. on ordinary server bootstrap, confirming the crash path is live. Also confirmed this overload's only real entry point is the dedicated WCF operation `MembershipServiceManager.LogonAsUser(Credential, logonAsUsername)`, supporting the "login as another user" framing.

### BUG-M01-008
**Verdict:** CONFIRMED
**Register claim:** An admin's "login as"/password-reset privilege survives in an already-issued desktop session for up to its full 2-day lifetime after admin group membership is revoked, because roles are loaded once at login and never reloaded on refresh.
**What I independently read:** `MembershipManager.cs` (`Authenticate`, `Refresh`, `GetAuthTicket`, `TokenMaxIdleTimeInterval`/`TokenMaxLifeTimeInterval`), `AuthenticationSessionAdapter.cs` (`IsTimeout`), `UserDAO.cs` (`GetUser(IDataRecord)`, `GetRoles`).
**Finding:** Confirmed. `Authenticate(ticket)` only looks up the cached in-memory session and, if not timed out, calls `Refresh()`, which merely bumps `LastCheckedTime` — no role reload anywhere in that path. `IsTimeout()` lets a session survive up to `TokenMaxLifeTimeInterval` (2 days) provided it's touched within each `TokenMaxIdleTimeInterval` (8 hours). Roles are populated exactly once, inside `UserDAO.GetUser(IDataRecord)` via `GetRoles(userID)` (a fresh `Groups`/`PeopleGroups`/`People` query), which only runs during initial login (`_TryLogon` → `userManager.GetUser`) — never during `Authenticate`/`Refresh`/`GetAuthTicket`'s refresh path.

### BUG-M01-009
**Verdict:** CONFIRMED
**Register claim:** `userinfo` has no failed-attempt-count or lockout-until column, so a lockout mechanism couldn't persist a counter without a schema change.
**What I independently read:** `UserAccountDAO.cs` (`LoadPassword`), `FeatureMap/data-model/db-export/01-tables-and-columns.csv` (`userinfo` rows).
**Finding:** Confirmed at the schema level, not just in the SELECT list. `LoadPassword` selects `username,pass,personid,requirepasswordchange,lastpasswordchangedate,passwordexpirydate,isencrypted`. The schema export confirms `userinfo` has exactly these 7 columns and nothing resembling a failed-attempt counter or lockout timestamp — the column genuinely doesn't exist, it isn't merely unused.

### BUG-M01-010
**Verdict:** CONFIRMED
**Register claim:** Admin-configured setting `SETTING_GroupWithStudentForDropList_SQL` is spliced unparameterized into a live, frequently-cached "which students can I see" query with no exception handling.
**What I independently read:** `PeopleManager.cs` (`LoadAllowedStudentPids`), `PeopleDAO.cs` (`LoadAllowedStudentPids(string,List<int>,bool)`), `OldUserSettingManager.cs` (`GetAllUserSettings`).
**Finding:** Confirmed. `PeopleManager.LoadAllowedStudentPids()` reads the setting as a raw string, does a literal `.Replace("@whoamiid", whoAmI.ToString())` substitution, and `PeopleDAO` concatenates it directly (`"...WHERE p.isactive=1 AND " + studentSpecificSql`), run via `ExecuteQueryReader` with no try/catch anywhere in the method. `OldUserSettingManager.GetAllUserSettings` caches the per-user settings list (including this one) for 30 minutes via `UserDatabaseCacheStorageManager`, substantiating "frequently-cached" — worth noting it's the *setting value* that's cached, not the query's result set; the DB query itself still runs on every call. The "low severity, only a privileged settings-admin can set the value" assessment is reasonable.

### BUG-M01-011
**Verdict:** CONFIRMED
**Register claim:** `MergeDuplicateStudentDAO.MergeDuplicateStudents` is a dead, empty no-op.
**What I independently read:** `MergeDuplicateStudentDAO.cs`.
**Finding:** Confirmed exactly — `public void MergeDuplicateStudents(DuplicateStudentSet DuplicateStudentSet) { }` has a completely empty body.

### BUG-M01-012
**Verdict:** CONFIRMED
**Register claim:** (Most Severe #10) `MergeDuplicateStudentManager.MergeDuplicateStudents` runs 9-10 cross-subsystem writes with zero try/catch and zero `TransactionScope`, and no ambient-transaction mechanism exists anywhere in the codebase.
**What I independently read:** `MergeDuplicateStudentManager.cs` (`MergeDuplicateStudents`), plus a repo-wide grep for `TransactionScope`.
**Finding:** Confirmed. The method calls, in sequence, with no try/catch and no `TransactionScope` anywhere: `peopleManager.UpdateUser` (conditional on a student-number correction), `dynamicDataManager.SaveData`, `dynamicDataManager.MergeAllData`, `courseRegistrationManager.MergeCourseRegistrations`, `appointmentManager.MergeAllAppointments`, `serviceRequestManager.MergeDuplicateRequestsForTwoStudents`, `caseManager.MergeCasesForTwoStudents`, `peopleManager.AddUserToGroups`, `studentActivationManager.MergeActivations`, `peopleManager.DeleteUser` — 9 or 10 writes depending on whether the conditional branch fires. A repo-wide search for `TransactionScope` only finds matches inside third-party framework assemblies (EntityFramework, Hangfire, System.Transactions, etc.); none of TechnoPro's own application code uses it anywhere.

### BUG-M01-013
**Verdict:** CONFIRMED
**Register claim:** (Most Severe #13) LDAP STARTTLS certificate validation is unconditionally disabled, duplicated across 3 assemblies, unlike `LdapManager.cs`'s gated equivalent.
**What I independently read:** `Common.Core.Ldap/LDAP.cs`, `ClockWorkAPI/LDAP.cs`, `ClockWorkWebAPI/LDAP.cs` (all `BindTLS`), `Common.Core.Ldap/LdapManager.cs`.
**Finding:** Confirmed. All three `BindTLS` copies set `connection.SessionOptions.VerifyServerCertificate = (conn, cert) => true;` unconditionally before `StartTransportLayerSecurity`, with no flag check anywhere nearby. `LdapManager.cs` only installs the identical always-true callback `if ((this.LdapConnection.SSL || this.LdapConnection.TLS) && this.LdapConnection.DontVerifyServerCertificate)` — i.e. gated behind an explicit opt-out flag — confirming the described contrast.

### BUG-M01-014
**Verdict:** CONFIRMED
**Register claim:** `PeopleDAO.DeleteUser`'s hard-delete branch (`JustDeactivate=false`) always throws and has zero live callers; the merge-duplicate flow actually always passes `true`.
**What I independently read:** `PeopleDAO.cs` (`DeleteUser`), and a repo-wide grep of every `.DeleteUser(` call site plus every reference to the `JustDeactivate` parameter through the Manager/service/WCF-client/REST-client layers.
**Finding:** Confirmed. `DeleteUser` deactivates (`UPDATE people SET isactive=0`) when `JustDeactivate=true`, else `throw new AbortedDueToSafetyCheck(...)`. The capability is fully wired end-to-end (DAO → Manager → WCF service → WCF client proxies → REST client manager), but every actual application-level call site (`MediaVolunteerManager`, `TestProctorManager`, `MergeDuplicateStudentManager`) passes a literal `true`; no caller anywhere in the decompiled tree passes `false`. `MergeDuplicateStudentManager.cs:245` confirms `peopleManager.DeleteUser(student2.PersonId, true)`.

### BUG-M01-015
**Verdict:** CONFIRMED
**Register claim:** `PeopleDAO.CreateUser` performs three sequential, untransacted writes (`people`, `peopledatesadded`, `peoplegroups`).
**What I independently read:** `PeopleDAO.cs` (`CreateUser`).
**Finding:** Confirmed. Three separate database calls in sequence — `INSERT INTO people` (capturing the new id via `SCOPE_IDENTITY()`), then `INSERT INTO peopledatesadded`, then `INSERT INTO peoplegroups` — with no try/catch or transaction wrapping any of them.

---

## M02 — Permissions and user settings

### BUG-M02-007
**Verdict:** CONFIRMED
**Register claim:** `PermissionDAO.LegacyLoadUserAndGroupPermissionTables` concatenates a caller-supplied `int` unparameterized, unlike two sibling methods in the same class.
**What I independently read:** `PermissionDAO.cs` (`LegacyLoadUserAndGroupPermissionTables`, `LoadUserPermissions`, `LoadJustUserPermissions`).
**Finding:** Confirmed. The group-permissions half of `LegacyLoadUserAndGroupPermissionTables` builds `"...WHERE NOT p.permissiongroupid IS NULL AND pg.personid=" + pid.ToString()` and a second UNION clause by raw string concatenation, executed via `ExecuteQuery(text)` with no `DbParameter` array at all for that call. `LoadUserPermissions` and `LoadJustUserPermissions`, in the same class, both parameterize the identical kind of filter via `@pid`.

### BUG-M02-008
**Verdict:** CONFIRMED
**Register claim:** `Settings`/`SettingsGroups` value saves use an unguarded check-then-act with no unique constraint backing `(personid,settingcode)`/`(groupid,settingcode)`; concurrent saves can create silent duplicate rows.
**What I independently read:** `OldSettingDAO.cs` (`CreateOrUpdatePersonSettingValue`, `CreateOrUpdateGroupSettingValue`, `SetUserPersonalSettingValue`), `FeatureMap/data-model/db-export/03-indexes.csv` (`Settings`, `SettingsGroups`).
**Finding:** Confirmed. All three methods run `IF EXISTS(...) BEGIN UPDATE... END ELSE BEGIN INSERT... END` with no transaction or locking hint. The schema export shows `Settings` and `SettingsGroups` each have only a clustered PK on their own identity column (`SettingID` / `SettingGroupID`) — no unique index on `(PersonId,SettingCode)` or `(GroupId,SettingCode)` anywhere.

### BUG-M02-009
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** The same check-then-act pattern exists on `misc` via `MiscCodeDAO.SaveMiscCodeValue`, but is "lower severity" there because `misccode` is a real primary key (so a race surfaces as a key violation, not a silent duplicate).
**What I independently read:** `MiscCodeDAO.cs` (`SaveMiscCodeValue`, `SaveMiscCodeValueAsync`), `FeatureMap/data-model/db-export/03-indexes.csv` and `01-tables-and-columns.csv` (`misc` table), and the "Most severe" section's item #7 (`BUG-M22-009`), which describes the same `misc` table.
**Finding:** The check-then-act claim is correct — `SaveMiscCodeValue` runs `IF EXISTS(SELECT misccode FROM misc WHERE misccode=@misccode) UPDATE ... ELSE INSERT ...` with no transaction. But the severity claim is backwards and directly contradicts the register's own Most-Severe item #7 (`BUG-M22-009`) about this *exact same table*: `03-indexes.csv` has **zero** index/PK rows for table `misc` at all (only the unrelated `miscsafe` and `miscsafedate` tables have primary keys), and `01-tables-and-columns.csv` shows `misccode` as a plain non-identity `int` column, not a primary key. A race here does not surface as a key violation — it produces exactly the same silent, permanent duplicate row that Most-Severe #7 already describes for this table. Corrected text: "The identical check-then-act pattern exists on `misc` via `MiscCodeDAO.SaveMiscCodeValue` — this is the *same* `misc` table and the *same* no-primary-key defect already covered by Most Severe #7/BUG-M22-009, not a milder variant of it. `misccode` has no unique constraint or primary key of any kind (confirmed via `03-indexes.csv`, which lists zero indexes for table `misc`), so concurrent writes for the same code silently duplicate the row exactly as BUG-M22-009 describes, rather than failing with a key violation."

---

## M03 — Intake, cases and student files

### BUG-M03-013
**Verdict:** CONFIRMED
**Register claim:** `IntakeAccountDAO.CreateNewIntakeAccount` retrieves the new row's id via `@@identity`, not `SCOPE_IDENTITY()`; VERIFIED for the pattern, UNVERIFIED whether a qualifying trigger on `people_intake` exists.
**What I independently read:** `IntakeAccountDAO.cs` (`CreateNewIntakeAccount`), and `FeatureMap/data-model/db-export/04-all-procedures-views-functions.csv` (attempting to resolve the UNVERIFIED trigger question).
**Finding:** Confirmed for the pattern — the `INSERT` is immediately followed by `SET @pid=(SELECT TOP 1 CAST(@@identity AS int) AS pid FROM people_intake)`, using `@@identity` rather than `SCOPE_IDENTITY()`. I tried to push the UNVERIFIED half further by looking for a trigger definition on `people_intake` in the schema export; none is available. `04-all-procedures-views-functions.csv` only captures `SQL_STORED_PROCEDURE`/`VIEW`/`SQL_*_FUNCTION` object types (confirmed by listing its distinct `type_desc` values — no `SQL_TRIGGER` appears), and the project's data-model export has no trigger-listing file at all. This isn't a shortcut by the original pass; the data needed to resolve it simply isn't present in this clean-room source tree, so UNVERIFIED remains the correct tag.

### BUG-M03-014
**Verdict:** CONFIRMED
**Register claim:** Converting a second multi-department intake submission for an already-existing student silently overwrites that student's name fields with the new submission's values, with no staff review, diff, or opt-out.
**What I independently read:** `IntakeAccountManager.cs` (`CreateRealStudentAccountFromIntakeAndRemoveIntake`), `PeopleManager.cs` (`UpdateUser`), `PeopleDAO.cs` (`UpdateUser`).
**Finding:** Confirmed. When an existing student with a matching student number is found and multi-department intake is enabled, the method builds a new `PersonBase` using `FirstName`/`MiddleName`/`LastName` taken directly from the brand-new intake submission, sets its `PersonId` to the existing student's id, and calls `peopleManager.UpdateUser(personBase, true)` unconditionally — no comparison against the existing values, no staff review step, no opt-out. `PeopleDAO.UpdateUser`'s SQL runs `UPDATE people SET firstname=@fne,middlename=@mne,lastname=@lne ...` in *both* branches of its own IF/ELSE (the only difference being whether `student_no` is also updated), so the name fields are always overwritten regardless.

### BUG-M03-015
**Verdict:** CONFIRMED
**Register claim:** `StudentFilesQueueDAO.UpdateStudentFilesQueueStudentItem(Async)` throws `NullReferenceException` on exactly the `null` input its own downstream logic is written to treat as "delete the row," crashing before reaching that branch; the manager has no null-guard; VERIFIED for the crash, UNVERIFIED for a real null-passing caller.
**What I independently read:** `StudentFilesQueueDAO.cs` (`UpdateStudentFilesQueueStudentItem` and its `Async` twin), `StudentFilesQueueManager.cs` (both overloads), `StudentFilesQueueServiceManager.cs` (the WCF service implementation), `StudentFilesQueueClientManager.cs` (the WCF client manager).
**Finding:** Confirmed, and pushed one hop further toward the real-caller question. Both DAO methods set the encoded string to `null` when the input list is `null` (exactly the value the later `string.IsNullOrWhiteSpace(val)` check is written to treat as "delete the row"), but immediately call `val.Replace(...)` to build a debug-only string first — an unguarded instance-method call on what can be a null reference, throwing `NullReferenceException` before the delete-branch check is ever reached. `StudentFilesQueueManager` forwards the list with no null-check in either overload. Tracing one hop further: `StudentFilesQueueServiceManager.UpdateStudentFilesQueueStudentItem` (the live WCF service entry point) and `StudentFilesQueueClientManager` (the client-side proxy) both explicitly preserve a `null` `AllUpdatedFileItemsForStudent` end-to-end (`if (allUpdatedFileItemsForStudent == null) { list = null; }` server-side; the client manager assigns the caller's value straight onto the request DTO with no `??` fallback) — nothing in the WCF plumbing sanitizes null to an empty list. I could not find the actual UI/code-behind call site that decides what to send in the first place anywhere in the decompiled tree (checked `Common.UI.Web.*` and the rest of the repo), so whether a real caller ever sends `null` rather than `new List<>()` remains genuinely unresolved — UNVERIFIED stays correct, but the extra hop shows the crash is one missing default-value away from being wire-reachable, not purely theoretical.

### BUG-M03-016
**Verdict:** CONFIRMED
**Register claim:** The same packed-string file-item update is a lost-update race with no optimistic-concurrency guard.
**What I independently read:** `StudentFilesQueueDAO.cs` (`UpdateStudentFilesQueueStudentItem`/`Async`).
**Finding:** Confirmed. The entire per-(student,control) file list is packed into one `controlvalue` blob and the update statement is `UPDATE otherinfops SET controlvalue=@val WHERE personid=@pid AND controlid=@cid` — keyed only on `(personid,controlid)`, with no rowversion/timestamp/version column anywhere in the WHERE clause. Two staff loading, editing different items, and saving concurrently will have the later save blindly overwrite the earlier one's full snapshot with no error.

---

## M04 — Accommodations and requests

### BUG-M04-011
**Verdict:** CONFIRMED
**Register claim:** `StudentAccommodationRequestDAO.AddRequest`'s check-then-insert has no unique-index backstop on `(personid,lucourseid)`.
**What I independently read:** `StudentAccommodationRequestDAO.cs` (`AddRequest`), `FeatureMap/data-model/db-export/03-indexes.csv` (`StudentCourseAccommodationRequest`).
**Finding:** Confirmed. `AddRequest` runs `SET @existingid=(SELECT TOP 1 ... WHERE personid=@pid AND lucourseid=@lucid) IF NOT @existingid IS NULL ... UPDATE ... ELSE ... INSERT ...` with no transaction or locking hint. The schema export shows `StudentCourseAccommodationRequest` has only a clustered PK on its own identity column (`StudentCourseAccommodationRequestId`) — no unique index on `(personid,lucourseid)`.

### BUG-M04-012
**Verdict:** CONFIRMED
**Register claim:** `AccommodationsDAO.ClearAccommodations` is one untransacted multi-statement batch; a `DELETE` failing after the archive insert leaves a "Deleted" audit snapshot that doesn't match the actual partial result.
**What I independently read:** `AccommodationsDAO.cs` (`ClearAccommodations`).
**Finding:** Confirmed. A single `ExecuteNonQuery` call sends one `INSERT INTO AccommodationsApproval` (the archive snapshot, `status=4`) followed by four separate `DELETE` statements against `maininfoaccommodationps`/`otherinfoaccommodationps`/`datetimeinfoaccommodationps`/`imageinfoaccommodationps`, with no `BEGIN TRAN`/`COMMIT` in the SQL text and no C#-level transaction or try/catch around the call. A failure partway through the deletes leaves the archive row claiming a complete deletion that didn't fully happen.

### BUG-M04-013
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `MergeAccommodations`/`ReplaceAccommodations` are likewise four untransacted per-flavor statements; these back the duplicate-student merge flow, compounding directly with BUG-M01-012's missing transaction one level up.
**What I independently read:** `AccommodationsDAO.cs` (`MergeAccommodations`, `ReplaceAccommodations`), `AccommodationsManager.cs` (`MergeOrReplaceAccommodations`), `MergeDuplicateStudentManager.cs` (`MergeDuplicateStudents`, re-read specifically for this check), `MergeDuplicateCoursesManager.cs`, and a repo-wide grep for every caller of `MergeOrReplaceAccommodations`/`.MergeAccommodations(`/`.ReplaceAccommodations(`.
**Finding:** The technical defect is correctly described — `MergeAccommodations` is 4 untransacted per-flavor `INSERT...SELECT` statements and `ReplaceAccommodations` is 4 untransacted per-flavor `DELETE`+`INSERT` pairs, both sent as one multi-statement batch via a single `ExecuteNonQuery` with no transaction. But the attribution to "the duplicate-student merge flow" is not supported by the call graph. I re-read `MergeDuplicateStudentManager.MergeDuplicateStudents` (BUG-M01-012's method) in full; it never calls `AccommodationsManager.MergeOrReplaceAccommodations` (the only caller of these two DAO methods) or either DAO method directly — it merges dynamic data, course registrations, appointments, service requests, cases, groups, and activations, with no accommodations step at all. A repo-wide search for every caller of `MergeOrReplaceAccommodations`/`MergeAccommodations`/`ReplaceAccommodations` turns up only WCF/REST plumbing (`AccommodationsServiceManager`, the WCF contract, the client proxy, the REST client manager) — no Manager anywhere in the decompiled tree calls it, including `MergeDuplicateCoursesManager`, which reassigns accommodation-related tables through a separate, generic `eClockWorkTable`-keyed mechanism instead. Corrected text: "`MergeAccommodations`/`ReplaceAccommodations` are likewise four untransacted per-flavor statements — a mid-batch failure leaves a half-merged/half-replaced accommodation set with no way to tell 'fully done' from 'partially done.' The only caller of either method is `AccommodationsManager.MergeOrReplaceAccommodations`, which itself has no confirmed caller anywhere in the decompiled source outside its own WCF/REST plumbing (service manager, client proxies, contracts) — it is **not** invoked by `MergeDuplicateStudentManager.MergeDuplicateStudents` (BUG-M01-012) or by `MergeDuplicateCoursesManager`. The claimed link to the duplicate-student merge flow, and the resulting 'compounds with BUG-M01-012' framing, is unsupported by the current call graph and should be tagged UNVERIFIED rather than VERIFIED."

### BUG-M04-014
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `SelfRegManager.ProcessSelfRegRequest`'s per-course loop has no try/catch and no transaction — see Most Severe #11.
**What I independently read:** `SelfRegManager.cs` (`ProcessSelfRegRequest`, `ExecutePostJobListExecuteActions`), and the "Most severe" section's item #11 text near the top of `bug-register.md`.
**Finding:** The underlying defect is fully confirmed and is in fact slightly worse than the summary implies: the `foreach (SelfRegSingleCourseJob ... in jobs)` loop calls `StudentAccommodationRequestMan.AddRequest`, `Dao.CopyAccommodationsToCourse`, and (conditionally) `TryToSendInstructorEmail` with no try/catch anywhere in the loop body, and the `Task.Run(() => ExecutePostJobListExecuteActions(...))` call that fires the student/staff confirmation emails sits textually *after* the loop — so it never runs at all if the loop throws partway through. That means not only do already-processed courses stay committed with real instructor emails already sent, but literally zero confirmation emails fire for *any* course, not just the ones left unprocessed. However, Most-Severe item #11's own bracketed self-reference tag is wrong: it reads "**[BUG-M04-012]**" in the register, but `BUG-M04-012` is a distinct, already-independently-described defect (`AccommodationsDAO.ClearAccommodations`, see above) — the ID that actually matches this content, and that cross-references "see Most Severe #11" from the M04 module list, is `BUG-M04-014`. Corrected text: Most Severe item #11 should be tagged "**[BUG-M04-014]**", not "**[BUG-M04-012]**".

---

## Summary

Checked 21 "New (interface/implementation tracing)" entries across M01-M04 (M01: BUG-M01-006 through BUG-M01-015,
10 entries; M02: BUG-M02-007 through BUG-M02-009, 3 entries; M03: BUG-M03-013 through BUG-M03-016, 4 entries; M04:
BUG-M04-011 through BUG-M04-014, 4 entries). **18 CONFIRMED**, **3 CONFIRMED-WITH-CORRECTION**
(BUG-M02-009 — the `misc` table has no primary key at all, contradicting the register's own claim that `misccode`
is a real PK there and directly conflicting with Most-Severe #7/BUG-M22-009's description of the identical table;
BUG-M04-013 — the core defect is real but its "backs the duplicate-student merge flow" / "compounds with
BUG-M01-012" attribution has no supporting caller anywhere in the decompiled tree; BUG-M04-014 — the defect is
real and confirmed, but Most-Severe item #11's own bracketed ID tag misidentifies itself as `[BUG-M04-012]`
instead of `[BUG-M04-014]`), **0 NOT-REPRODUCIBLE**. No entry in this slice turned out to be fabricated or to
describe code that doesn't exist as claimed; every defect mechanism held up under direct re-reading of the DAO
implementations (and, where cited, the live schema export). The three corrections found are internal-consistency
and attribution problems in the register's prose rather than false positives about the underlying code.
