# Verification fragment — Group C (M09–M12)

Scope: independent re-verification of the `### New (interface/implementation tracing)` subsections for
M09 (Reminders/notifications/alerts), M10 (Calendar sync), M11 (Courses/terms/registrations), and M12
(Instructor portal) in `FeatureMap/synthesis/bug-register.md`. Baseline entries were skipped per
assignment. Module section boundaries confirmed via `grep -n "^## M"`: M09 lines 484–543, M10 544–598,
M11 599–645, M12 646–670 (file is 1252 lines total; no drift from the stated starting point).

All 21 in-scope BUG-IDs were independently re-traced into the actual decompiled source (opening DAO
implementations one hop past any Manager forwarding call, per the task's own tracing rule). Three entries
(`BUG-M11-009`, `BUG-M11-010`, `BUG-M11-012`) are "see Most Severe #N" references; for each I first read
the corresponding Most Severe item (#8, #9, #15 respectively, lines ~76–120) to get the real Evidence
citation, then verified that citation directly.

---

### BUG-M09-010
**Verdict:** CONFIRMED
**Register claim:** `IMessaging`'s zero-server-implementation status is confirmed with certainty — the only two implementing classes anywhere in the decompile are client-side WCF duplex proxies.
**What I independently read:** `ClockWorkServer.Contracts/ClockWorkServer/Contracts/IMessaging.cs` (the `[ServiceContract]` interface) and both implementing classes, `MessagingClientBaseProxy.cs` and `MessagingReusableClientProxy.cs`, in `ClockWorkServer.Client.Services/Proxies/`.
**Finding:** Confirmed. A repo-wide search for `IMessaging` implementers turns up exactly two classes, both under `ClockWorkServer.Client.Services.Proxies`. `MessagingClientBaseProxy : DuplexClientBase<IMessaging>, IMessaging, IService` implements every method by forwarding straight to `base.Channel.X(...)` — standard client-side WCF duplex-proxy plumbing, not business logic. `MessagingManager` (the higher-level client-side wrapper that uses this proxy) implements only `IDisposable`, not `IMessaging` itself, so it isn't a third implementer. No server-side implementation exists anywhere in the decompile.

### BUG-M09-011
**Verdict:** CONFIRMED
**Register claim:** `ChangeAppointmentsReminderNotificationStatus` has no try/catch and would propagate an unhandled SQL exception immediately if called; the sibling `AddAppointmentReminder` correctly uses `SCOPE_IDENTITY()`.
**What I independently read:** `AppointmentsReminderDAO.cs` (both methods), and one hop further into `Databases/DatabaseLayer.cs`'s `_ExecuteStoredProcedure` and `Retry<T>` to check nothing beneath the DAO swallows the exception first.
**Finding:** Confirmed. `ChangeAppointmentsReminderNotificationStatus` calls `ExecuteStoredProcedure("sp_ChangeAppointmentsReminderStatus", ...)` with no surrounding try/catch anywhere in the method. `DatabaseLayer._ExecuteStoredProcedure` catches `DbException` only to log it and `throw;` again, and `DatabaseLayer.Retry<T>` only intercepts-and-retries SQL error numbers 1205 (deadlock) and -2 (timeout) — any other error, including a missing stored procedure, rethrows immediately. `AddAppointmentReminder` in the same file does use `SCOPE_IDENTITY()` correctly (`...set @appreminderid = SCOPE_IDENTITY()`).

### BUG-M09-012
**Verdict:** CONFIRMED
**Register claim:** `AlertTriggerManager.GetAlertTriggersForCurrentUser` caches the unsorted rule list because the cache write happens before the in-place sort, so cache hits return rules out of order and split same-type groups downstream.
**What I independently read:** `AlertTriggerManager.cs`, specifically `GetAlertTriggersForCurrentUser()` and `CheckForTriggerAlerts()`.
**Finding:** Confirmed, mechanism traced end to end. On a cache miss, the method builds an in-memory `list`, calls `userDatabaseCacheStorageManager.Insert(..., array2 ?? list.ToArray())` — a snapshot taken from the still-*unsorted* `list` — and only afterward calls `list.Sort(...)` before returning a freshly-sorted `list.ToArray()` for the current call. Because `List<T>.ToArray()` copies into a new array, the cached array is a separate object that never gets sorted; later calls read it straight back out of cache with no re-sort. `CheckForTriggerAlerts` groups entries into "same type" batches by scanning for contiguous runs of equal `AlertTriggerType`, so unsorted input causes it to split one type into multiple non-contiguous groups (extra calls into the per-type function, extra `AlertTriggerForUserGroup` entries) — matching the claimed downstream effect exactly, with nothing actually dropped.

### BUG-M09-013
**Verdict:** CONFIRMED
**Register claim:** `AlertTriggerDAO`'s two public methods run broken/empty SQL text (`"SELECT DISTINCT controlid FROM "` with no table name, and a literal `""`) and have zero callers anywhere.
**What I independently read:** `AlertTriggerDAO.cs` (`FindFieldsFilledInForUserPerStudent`, `FindFieldsFilledInForUserPerAppointment`, and the shared private `FindFieldsFilledInForUser` helper), plus a repo-wide search for all three method names and for `IAlertTriggerDAO`/`AlertTriggerDAO`.
**Finding:** Confirmed. `FindFieldsFilledInForUserPerStudent` passes query text `"SELECT DISTINCT controlid FROM "` (truncated, no table) and `FindFieldsFilledInForUserPerAppointment` passes `""` into the shared helper, which runs whatever it's given via `ExecuteQueryReader`. A repo-wide search finds no caller of either public method, and in fact no caller or container registration of `IAlertTriggerDAO`/`AlertTriggerDAO` at all outside their own declaration files and the `.csproj` compile entry — the whole interface is orphaned, not just these two methods, which is consistent with (and slightly stronger than) the claim as written.

### BUG-M09-014
**Verdict:** CONFIRMED
**Register claim:** `MessagingDropBoxManager.Save` reads the drop-box notification-email-active setting and then does nothing with it in either branch.
**What I independently read:** `MessagingDropBoxManager.cs → Save`.
**Finding:** Confirmed exactly. `Save` persists the IM via the real DAO (`this.IM_DropBox.Save(im)`), then reads `CLOCKWORKSERVER_DROPBOX_NOTIFICATION_EMAIL_ACTIVE`, and its `if (!settingValue) { }` block is completely empty with no `else` branch at all — no email is sent regardless of the setting's value.

### BUG-M09-015
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `DropBox_IM_DAO.Save` dereferences two user lookups with no null-check, risking a `NullReferenceException`; tagged VERIFIED for the code, UNVERIFIED whether the lookup can actually return null in practice.
**What I independently read:** `DropBox_IM_DAO.cs → Save`, then one hop further into `Common.DAO.Impl/.../Membership/UserDAO.cs → GetUser(string username)`.
**Finding:** The code-level defect is exactly as described: `Save` calls `userDAO.GetUser(item.From.Username)` and `userDAO.GetUser(item.To)` and immediately reads `.Id` off both results with no null-check on either. Pushing the trace the required extra hop resolves the UNVERIFIED half: `UserDAO.GetUser` runs `select * from Messaging_Users where username=@username` and explicitly executes `return null;` whenever the reader finds no row — a deterministic, unconditional behavior for *any* unmatched username, not something contingent on what happens to be in a particular live database snapshot. **Corrected tag: this should read VERIFIED, not UNVERIFIED**, that the lookup returns null for a username absent from `Messaging_Users` — confirmed directly from `GetUser`'s own control flow (query → `dataReader.Read()` check → explicit `null` on no match), independent of live data.

### BUG-M09-016
**Verdict:** CONFIRMED
**Register claim:** `TaskDAO.UpdateTask`'s "no notes at all" cleanup branch references `@ids`, copy-pasted from a different statement, but never supplies it, which would throw; the parallel Clients branch doesn't have this bug.
**What I independently read:** `TaskDAO.cs → UpdateTask`, both the Clients-handling and Notes-handling sections, including each one's `else` ("no items at all") branch.
**Finding:** Confirmed exactly. The Notes-side `else` branch (hit when `Task.Notes == null`) builds a parameter array containing only `@taskid`, but reuses the full cleanup SQL text `DELETE FROM tasknotes WHERE taskid=@taskid AND NOT tasknoteid IN (SELECT orderid ... FROM splitorderids(@ids,','))`, which still references `@ids` — guaranteed "Must declare the scalar variable '@ids'" the moment `UpdateTask` is called with `Task.Notes == null`. The sibling Clients-side `else` branch (hit when `Task.Clients == null`) correctly uses the simpler `DELETE FROM taskclients WHERE taskid=@taskid`, with no `@ids` reference at all — confirming the Notes branch is an isolated copy-paste slip, not a systemic pattern.

### BUG-M09-017
**Verdict:** CONFIRMED
**Register claim:** `TaskDAO.GetTasksFromReader` joins Notes and Clients independently with no correlation, producing an N×M cross-product that duplicates each note once per client and vice versa whenever a task has 2+ of each.
**What I independently read:** `TaskDAO.cs` — the shared SQL text used by `LoadTaskById`/`LoadTasks`/`LoadCompletedTasks` (two independent `LEFT JOIN`s, to `TaskNotes` and to `TaskClients`, both keyed only on `TaskId`, not to each other) and `GetTasksFromReader`'s row-processing loop.
**Finding:** Confirmed. The SQL joins `TaskNotes` and `TaskClients` to `Tasks` independently, so a task with N notes and M clients yields N×M rows in the result set. `GetTasksFromReader` unconditionally appends a note (whenever `tasknoteid` is non-null) and a client (whenever `client_personid` is non-null) for every row it reads for that task — so each distinct note gets added once per client row it's paired with, and vice versa, exactly the described duplication. I cannot verify the cited live-data counts ("3 notes, 2 clients across 41 tasks") from static code, but that figure is offered only as context for why it hasn't visibly surfaced yet, not as part of the core mechanism, which is fully confirmed.

### BUG-M10-010
**Verdict:** CONFIRMED
**Register claim:** The Exchange `ExchangeService` object is a permanent process-static singleton; a credential/URL/autodiscover change only takes effect after an app-pool restart.
**What I independently read:** `Common.DAO.Exchange.Impl/Adapters/SyncOperationContextAdapter.cs → GetExchangeService`.
**Finding:** Confirmed exactly. `SyncOperationContextAdapter` is a `static class` holding a `private static ExchangeService exchangeService` field. `GetExchangeService` returns the cached instance immediately if non-null, and only builds — and permanently caches — a new one, reading `OpContext.SyncSettings.SyncConnection`'s credentials/URL/autodiscover flag, the first time it is called in the process. Nothing anywhere invalidates or rebuilds it afterward. (Same method also independently corroborates the module's baseline TLS-validation finding, since its `CertificateValidationCallBack` unconditionally returns `true` — not in scope here, but consistent with being the right file.)

### BUG-M10-011
**Verdict:** CONFIRMED
**Register claim:** `AppointmentSyncMappingDAO.CreateMapping`'s second insert (into the GlobalAppointmentId lookup table) has no existence guard, running unconditionally on every call.
**What I independently read:** `AppointmentSyncMappingDAO.cs → CreateMapping`.
**Finding:** Confirmed exactly. The first statement (insert into `AppointmentMappingsClockWorkOutlook`) is wrapped in `IF NOT EXISTS(...)`. The second statement — a bare `INSERT INTO AppointmentMappingsClockWorkOutlookGlobalAppointmentId (uniqueid, OutlookGlobalAppointmentId) VALUES (...)` — has no existence check of any kind and executes every time `CreateMapping` runs. I cannot verify the specific "1,962-row surplus" live-data figure from static code, but the code mechanism that would produce such a surplus is exactly as described.

### BUG-M10-012
**Verdict:** CONFIRMED
**Register claim:** `UpdateMappingExternalChange`'s backfill guard uses inverted logic (`IS NOT NULL OR <> ''` instead of `IS NULL OR = ''`), permanently blocking backfill for mappings created with an empty (not null) UniqueId2 — exactly what `CreateMapping` writes; a sibling query in the same file uses the correct form.
**What I independently read:** `AppointmentSyncMappingDAO.cs → UpdateMappingExternalChange` and `CreateMapping` (to confirm what it writes for a null `UniqueId2`), plus the file's other UniqueId2-related queries (`LoadAllMappingsWithNoUniqueId2`, both `FindDuplicateMappingsOne...` methods) for comparison.
**Finding:** Confirmed exactly, mechanism included. The guard condition is `(UniqueId2 is not null or UniqueId2 <> '')`; since `IS NOT NULL` alone is true for both empty and non-empty strings, this condition is true for any non-null UniqueId2 regardless of content — so the enclosing `IF NOT EXISTS(...)` only lets the backfill `UPDATE` run when UniqueId2 is literally `NULL`, never when it's `''`. `CreateMapping` writes `@uniqueid2 = mapping.ExternalApplicationUniqueAppointmentId2 ?? string.Empty` — empty string, never null, for a brand-new external appointment — so the backfill guard can never fire for ordinary new rows. `LoadAllMappingsWithNoUniqueId2` in the same file uses the correct idiom (`UniqueId2 is NULL or UniqueId2 = ''`), and both `FindDuplicateMappingsOne...` queries use the correct complementary form (`is not null and <> ''`), confirming the buggy line is an isolated slip rather than an alternate intentional design.

### BUG-M10-013
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** The duplicate-creation guard exists only for the "ClockWork→external" create direction, not the reverse; `CalendarSyncManager.ExecuteSyncActions`'s `CreateExternalAppointment` case has no re-check immediately before creating, unlike its sibling, so two overlapping sync runs could both create an external counterpart for the same appointment.
**What I independently read:** `CalendarSyncManager.cs → ExecuteSyncActions` (both the `CreateClockWorkAppointment` and `CreateExternalAppointment` switch cases, in full) and `ClockWorkSyncAppointmentManager.cs → CreateClockWorkSyncAppointment`.
**Finding:** The underlying defect and both specific locations are confirmed exactly, but the directional label in the claim's first sentence is backwards relative to the case the claim itself then names — worth a wording fix. `ClockWorkSyncAppointmentManager.CreateClockWorkSyncAppointment` (invoked from the `CreateClockWorkAppointment` switch case, i.e. pulling an *external* appointment into ClockWork) calls `AppointmentSyncMappingManager.LoadMappingByExternalId(exapp)` as a fresh re-check immediately before deciding whether to insert — that is the guarded direction. `ExecuteSyncActions`'s `CreateExternalAppointment` case (pushing a *ClockWork* appointment out to create its external counterpart — i.e. the actual "ClockWork→external" direction) calls `ExternalAppointmentManager.CreateAppointment(externalAppointment)` directly, gated only by an in-memory attendee-count/mapping-reference check, with no equivalent fresh database re-check beforehand. So the guard exists for the *external→ClockWork* direction, not "ClockWork→external" as the claim states, and it's the reverse of that stated direction (i.e., `CreateExternalAppointment`, which actually *is* ClockWork→external) that lacks it. **Corrected first sentence:** "The duplicate-creation guard exists only for the external→ClockWork create direction (`ClockWorkSyncAppointmentManager.CreateClockWorkSyncAppointment`'s fresh `LoadMappingByExternalId` re-check), not the reverse." The rest of the claim — which specific case lacks the guard, and the overlapping-sync-runs race this enables — is accurate as written.

### BUG-M10-014
**Verdict:** CONFIRMED
**Register claim:** The Google p12 private key is loaded with `X509KeyStorageFlags.Exportable`, a minor additional exposure if an attacker gets a code-execution foothold; low severity since the passphrase is already public; tagged UNVERIFIED for real-world impact.
**What I independently read:** `Common.DAO.GoogleCalendar.Impl/Adapters/CalendarServiceAdapter.cs → CreateGoogleCalendarService`, plus a search of the same assembly for any further export/dump of the resulting certificate or key material.
**Finding:** Confirmed exactly — `new X509Certificate2(text2, "notasecret", X509KeyStorageFlags.Exportable)`, the same line that also substantiates the baseline hardcoded-passphrase finding. I looked for a further hop that could resolve the UNVERIFIED real-world-impact tag (e.g., somewhere else in the code that actually calls `.Export(...)`/reads `PrivateKey` off this certificate, which would turn a latent capability into exercised behavior) and found none — the flag is never used by ClockWork's own code beyond constructing the credential object. This particular UNVERIFIED tag is inherently a judgment about external attacker behavior after a hypothetical foothold, not a live-wiring question, so there is no further internal code hop that would resolve it either way; leaving it UNVERIFIED is correct.

### BUG-M10-015
**Verdict:** CONFIRMED
**Register claim:** Exactly five completely empty (no-logging) catch blocks exist in `CalendarSyncManager.cs`, all for license/seat-count notification emails plus the per-sync-user loop.
**What I independently read:** Every one of the 18 `catch` blocks in `CalendarSyncManager.cs`, checking each body individually.
**Finding:** Confirmed exactly, including the count. Of 18 catch blocks in the file, exactly 5 have fully empty bodies: three inside the "invalid license" notification-email try blocks (in `DoSlowSync(DateTime,DateTime)`, `DoFastSync()`, and the parameterless `DoSlowSync()`), one inside `ValidateSyncUsers()`'s "exceeded total sync licenses" notification-email try block, and one wrapping the entire per-user iteration inside `_DoFastSync()`. Every other catch block in the file logs via `CWLogger.Logger.Error`/`ErrorException` before continuing or returning. This is a precise match to "license/seat-count notification emails plus the per-sync-user loop," and the five-count is exhaustive (I checked all 18).

### BUG-M11-009
**Verdict:** CONFIRMED
**Register claim:** (points to Most Severe #8) `AcademicTermManager.GetAcademicTerm` cannot resolve a year-wrapping (e.g. Dec–Jan) academic term: a date inside that term's own starting-year span resolves to null, and a date in its following-year tail resolves to the first term in sort order instead of the correct wrap-around term.
**What I independently read:** `Common.Core/.../LookupCourses/AcademicTermManager.cs → GetAcademicTerm` and `LoadAcademicTerms` (for the sort order terms are stored/iterated in).
**Finding:** Confirmed, and I traced the exact mechanism for both halves of the claim. For a Dec1–Jan31-style term, `EndMonthDay - StartMonthDay` is a negative `TimeSpan` (both share one arbitrary reference year, and Jan is chronologically before Dec within it), so the computed term-end (`dateTime.Add(timeSpan)`) lands *before* the computed term-start for any real target year. For a date in the term's December portion, this makes the term's own range check impossible to satisfy, `date < start` is also false, so the loop exhausts every term in the list and falls through to `return null;`. For a date in the term's January tail (e.g. Jan 15), the loop reaches whichever term is *first* in the day-of-year-sorted list, finds `date < that term's start` true, and — because that term is at index 0 — takes the early-return branch that hands back the term at index 0 itself (not the real wrap-around term). Both behaviors match the claim exactly.

### BUG-M11-010
**Verdict:** CONFIRMED
**Register claim:** (points to Most Severe #9) `CourseRegistrationDAO.LoadStudentsCoursesBatch` is a bare `throw new NotImplementedException()` with a real, confirmed caller: the pluggable report function `CrossReferenceActiveCourses`.
**What I independently read:** `CourseRegistrationDAO.cs → LoadStudentsCoursesBatch`, `CourseRegistrationManager.cs → LoadStudentsCoursesBatch` (the pass-through), and `Common.Core/.../Reports/ReportFunctionExecutions/CrossReferenceActiveCourses.cs → ExecuteReportFunction`.
**Finding:** Confirmed exactly. The DAO method's entire body is `throw new NotImplementedException();`. `CourseRegistrationManager.LoadStudentsCoursesBatch` forwards straight to it with no try/catch. `CrossReferenceActiveCourses` (which implements `IReportFunctionExecute`, the pluggable report-step interface) calls `courseRegistrationManager.LoadStudentsCoursesBatch(...)` unconditionally as soon as its primary report table has a populated `student_no` column — there is no try/catch anywhere in `ExecuteReportFunction`, so running this report function will always throw.

### BUG-M11-011
**Verdict:** CONFIRMED
**Register claim:** `ExamFileManager.IsInstructorOrAltContactAllowedToViewExamFiles` does not call `InstructorAllowed`/`AltContactAllowed` at all — only plain list membership, with no `ePermissionForCourse` bit check for either role.
**What I independently read:** `Common.Core/.../AppointmentsTestBooking/ExamFileManager.cs → IsInstructorOrAltContactAllowedToViewExamFiles` and its two callers (`LoadExamFilesByExamCheckProfAltContactPermissions`, `LoadExamFileByIdCheckProfAltContactPermissions`).
**Finding:** Confirmed exactly. The method loads the course's `LookupCourse` and checks only whether `InstructorId` appears in `lookupCourse.Instructors` or `AltContactId` appears in `lookupCourse.AlternateContacts` — plain membership tests, with no permission-bit/`ePermissionForCourse` check anywhere in the method and no reference to `InstructorAllowed`/`AltContactAllowed` anywhere in the file (confirmed by grepping the file for both names).

### BUG-M11-012
**Verdict:** CONFIRMED
**Register claim:** (points to Most Severe #15) The vendor's own shipped self-update script in `UpdateResources.resx` contains both the `InstructorAllowed` function (with its bitmask check commented out) and a still-enforced `AltContactAllowed` function, byte-for-byte matching the live database's defect.
**What I independently read:** `Common.Core.Updates/Resources/UpdateResources.resx`, the full `CREATE FUNCTION [InstructorAllowed]` and `CREATE FUNCTION [AltContactAllowed]` script blocks.
**Finding:** Confirmed exactly. `InstructorAllowed`'s live SQL has two `EXISTS` branches; in both, the line actually executed omits the `(@permissionlevel=-1 OR (... & @permissionlevel)>0)` bitmask check, and the original line that included it is preserved directly above it, commented out with `--` (so there are two commented-out bitmask-check lines here, not just one — a minor detail beyond what the claim states, but it doesn't contradict it). `AltContactAllowed`'s single `EXISTS` branch keeps its `(@permissionlevel=-1 OR (altpermissionlevel & @permissionlevel)>0)` check live and uncommented. The asymmetry is exactly as described.

### BUG-M11-013
**Verdict:** CONFIRMED
**Register claim:** `QS_ALLOWED_LUCIDS_BY_INSTRUCTOR_OR_ALTCONTACT`'s instructor half of its `UNION ALL` has no bitmask check at all and only queries the secondary-instructor table, omitting primary instructors; it has zero callers anywhere.
**What I independently read:** `Common.DAO.Impl/.../LookupCourses/QueryStorageInstructor.cs` (the constant's full SQL text) and a repo-wide search for callers of that constant name.
**Finding:** Confirmed exactly. The `UNION ALL`'s first branch (`SELECT lucourseid FROM lucourseinstructor WHERE instructorid=@iid`) has no `@permissionlevel` reference at all and queries only `lucourseinstructor` (the secondary/additional-instructor join table, distinct elsewhere in the same file from `lucourses.instructorid`, the primary-instructor column) — so a course's primary instructor who isn't also listed as a secondary instructor gets nothing from this branch. The second (alt-contact) branch does carry the `(@permissionlevel=-1 OR (altpermissionlevel & @permissionlevel)>0)` check. A repo-wide search for `QS_ALLOWED_LUCIDS_BY_INSTRUCTOR_OR_ALTCONTACT` turns up only its own declaration — no callers anywhere in the compiled C# source.

### BUG-M11-014
**Verdict:** CONFIRMED
**Register claim:** Promoting a secondary instructor to primary when the primary is removed picks an arbitrary, unordered row (`SELECT TOP 1` with no `ORDER BY`).
**What I independently read:** `QueryStorageInstructor.cs → QD_INSTRUCTOR_ASSIGNMENT`, and its live use — the identical SQL text, inlined rather than referencing the constant — in `Common.DAO.Impl/.../LookupCourses/LookupInstructorDAO.cs → RemoveInstructorFromCourse`.
**Finding:** Confirmed exactly. After clearing the primary instructor, if any secondary instructors remain on the course, the script runs `SET @acid=(SELECT TOP 1 instructorid FROM lucourseinstructor WHERE lucourseid=@lucid)` with no `ORDER BY` — SQL Server gives no ordering guarantee for an un-ordered `TOP 1`, so which row comes back can vary from run to run. `RemoveInstructorFromCourse` (a real, callable public DAO method) executes this exact text, confirming the defect is live and reachable, not merely a declared-but-unused constant.

### BUG-M12-006
**Verdict:** CONFIRMED
**Register claim:** The "has the date/time changed" check compares two plain, unsigned ASP.NET `HiddenField` controls (not ViewState-MAC-protected) rather than a fresh database read, so a user with dev tools could edit the posted value to suppress or fabricate the "test rescheduled" notification.
**What I independently read:** `ClockWorkWeb/.../user/instructor/user_instructor_ExamUpload.cs`: the page-load assignment of `originalExamDate`/`originalExamDuration`, the submit-time comparison against the newly-submitted date/duration, and the `HiddenField` field declarations.
**Finding:** Confirmed exactly, mechanism fully traced. On page load, `originalExamDate.Value`/`originalExamDuration.Value` (both declared as plain `protected HiddenField` controls) are populated from the DB-loaded exam's current start date/duration. On submit — after already writing the new date/duration to the database — the code re-parses `this.originalExamDate.Value`/`this.originalExamDuration.Value`, i.e. whatever came back in the posted form data, not a fresh read of the exam's prior stored value, and compares that against the newly-submitted date/duration to decide whether to fire the `INSTRUCTOR_Email_ChangedDateTimeOfTest` notification. Standard ASP.NET `HiddenField` controls render as plain `<input type="hidden">` elements outside the MAC-protected `__VIEWSTATE` blob, so nothing server-side stops a client from editing that value before posting — exactly the tamper scenario the claim describes.

---

## Summary

21 of 21 in-scope "New" entries checked across M09–M12. **19 CONFIRMED**, **2 CONFIRMED-WITH-CORRECTION**
(`BUG-M09-015`: the UNVERIFIED tag should flip to VERIFIED now that `UserDAO.GetUser`'s explicit
null-on-no-match return has been traced directly; `BUG-M10-013`: the underlying defect and both cited
methods are correct, but the claim's own directional label — "ClockWork→external" — is backwards relative
to the specific case it then names as unguarded), **0 NOT-REPRODUCIBLE**. Every mechanism claimed in this
slice — cache-before-sort ordering bugs, inverted boolean guards, missing bitmask checks, unordered
`TOP 1` picks, unsigned hidden-field tamper paths, empty catch blocks, orphaned dead DAOs, and the
year-wrap date-arithmetic bug — was independently reproduced by reading the cited (or, where the entry
pointed at Most Severe, the underlying) file and method directly, following Manager-to-DAO forwarding
one hop deeper wherever that's where the real logic lived. No claim in this slice was found to be
fabricated, mislocated, or contradicted by a guard/try-catch/transaction the original pass missed.
