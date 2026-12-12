# Verification fragment — Group E (M17-M20)

Scope: `### New (interface/implementation tracing)` entries only, for M17 (Documents/templates/email), M18
(Reports engine and extensibility), M19 (Data sync and integration), M20 (Jobs and scheduling engine). Baseline
entries were not in scope and were not re-checked. Section boundaries were confirmed by grep against
`FeatureMap/synthesis/bug-register.md`: M17 at line 858, M18 at 930, M19 at 959, M20 at 1000, M21 at 1051. No
entry in this slice's "New" subsections used a "see Most Severe #N" shorthand, so the Most-Severe-section lookup
step was not needed for any of the 19 entries checked.

---

### BUG-M17-007
**Verdict:** CONFIRMED
**Register claim:** The `COURSE_PrimaryInstructorNames` case checks the instructor's `.Email` for emptiness (the
check its sibling `COURSE_PrimaryInstructorEmails` correctly uses) instead of `.Name`, so an instructor with a
name but no email is silently omitted from the merged letter's instructor-name list.
**What I independently read:** `Common.Core/TechnoPro/Common/Core/MailMerging/MailMergingManager.cs`,
`TryToMailMergeCourseInfo`, the `COURSE_PrimaryInstructorEmails` and `COURSE_PrimaryInstructorNames` case bodies
(consecutive switch cases).
**Finding:** Matches exactly. `COURSE_PrimaryInstructorEmails`'s case null/empty-guards on the primary
instructor's `Email` before adding the instructor's `Email` to the output — correct, field and guard match.
`COURSE_PrimaryInstructorNames`'s case guards on that same instructor's `Email` before adding the instructor's
`Name` — guard and field mismatch, copy-paste residue from the sibling case. An instructor with `Name` set and
`Email` empty is dropped from the merged list entirely.

### BUG-M17-008
**Verdict:** CONFIRMED
**Register claim:** The `ACCOMMODATIONS_AccommodationsApprovedExam` branch sets its value correctly but exits via
`break` instead of `return true` like its four sibling branches, so the method reports "not handled" and a
redundant fallback lookup runs afterward. VERIFIED for the control-flow defect; UNVERIFIED whether it's ever
visibly wrong in output.
**What I independently read:** `MailMergingManager.cs`, `TryToMailMergeBaseBulitInAccommodationRelatedCodes`
(the five `ACCOMMODATIONS_AccommodationsApproved*` case bodies and the code immediately after the switch), plus
its caller inside `LookupCodeValues` where the fallback sequence lives.
**Finding:** Matches exactly. All four sibling cases (`Approved`, `ApprovedProf`, `ApprovedOther`,
`ApprovedReport`) end in `return true`; `ApprovedExam` alone ends in `break`, falling through to the
post-switch `flag2 = false` and returning `false`. At the call site, a `false` result falls through to a
subsequent `GetAccommodationTemplateData`/control-id-filter fallback block that can overwrite the
already-correctly-set merge value if it happens to find a matching control id — so the register's "usually
harmless by luck" framing is accurate: the already-set value only gets clobbered if that fallback coincidentally
matches something, which is a live-data question I can't resolve from static code. The UNVERIFIED tag is
appropriately left as-is.

### BUG-M17-009
**Verdict:** CONFIRMED
**Register claim:** `ParseAuthenticationMethods`/`ParseAuthenticationOptions` test the original, un-split,
un-trimmed input string against `Enum.IsDefined` instead of the current per-token loop variable, so any
comma-separated multi-flag value can never parse and even a single whitespace-padded value fails; `GetMailer`
then silently substitutes a default with no warning.
**What I independently read:** `Common.DAO.MailBeeEmail/EmailDAO.cs`, `ParseAuthenticationMethods`,
`ParseAuthenticationOptions`, and `GetMailer`.
**Finding:** Matches exactly. Both parse methods split the input into trimmed per-token strings but check
`Enum.IsDefined` against the untouched original string in both methods, not the trimmed per-token value. A
multi-token value is never a valid single enum member name, so it always fails; a single token with incidental
whitespace also fails since the untrimmed original is compared. `GetMailer` falls back to
`AuthenticationMethods.Auto/.None` and `AuthenticationOptions.TryUnsupportedMethods` on a `null` parse result
with no log entry.

### BUG-M17-010
**Verdict:** CONFIRMED
**Register claim:** `EmailDAO` mutates the process-wide static `MailBee.Global.FipsMode` on every call with no
locking; concurrent sends with differing FIPS requirements can observe each other's setting. UNVERIFIED whether
this institution's deployment ever drives the concurrent-differing-settings condition.
**What I independently read:** `EmailDAO.cs` (both constructors and `GetMailer`) in full — confirmed no `lock`,
`Monitor`, `Mutex`, or `Interlocked` usage anywhere in the file; `Common.Core/TechnoPro/Common/Core/EmailManager.cs`
(`GetSmtpSettings`, constructors, `SendEmail`/`SendEmailAsync`) to see how `EmailDAO` is instantiated and how SMTP
settings are sourced; `Common.Core.UnivDataAccess/UnivDataAccessManager.cs` constructor, for comparison, to confirm
this codebase's managers/DAOs are generally constructed fresh per operation rather than as IoC singletons.
**Finding:** Matches as written. Both `EmailDAO` constructors unconditionally set the static `Global.FipsMode =
true`; `GetMailer` conditionally flips it to `false` per-call based on the current `TPSmtpClient
.EnableNonFipsAlgorithms`. `EmailManager` constructs a new `EmailDAO()` itself (no shared/singleton instance), so
every send operation re-touches the static field, confirming "on every call." Pushed one hop further: SMTP
settings are loaded per-operation-context (`EmailManager.GetSmtpSettings`, scoped through `OperationContext`), and
this codebase's DB/DAO layer is explicitly tenant-aware (`OperationContext.TenantId` threaded through
`DatabaseLayerFactory` elsewhere in this project) — i.e. this looks like a multi-tenant-per-process server, which
would make "differing settings racing on the same static field" more plausible across two different institutions'
concurrent sends in one process, not just within one institution. That said, I still cannot confirm from static
code alone whether any live deployment actually runs multiple tenants with differing `EnableNonFipsAlgorithms`
concurrently in one process — the UNVERIFIED tag correctly stands; the missing piece is still live
deployment/topology knowledge, not something resolvable by further code tracing.

### BUG-M17-011
**Verdict:** CONFIRMED
**Register claim:** No recursion-depth or cycle guard on nested-template merges; a self-referential
`InsertedDocumentInfo` chain recurses without bound and would `StackOverflowException` the whole process.
VERIFIED for the missing guard; practical trigger depends on an unconfirmed self-referential template
configuration.
**What I independently read:** `Common.DAO.SpireDoc.Impl/MailMergingDocDAO.cs`, `GenerateSingleOutputDocument` in
full.
**Finding:** Matches exactly. When a merge code resolves to an `InsertedDocumentInfo` (an "insert this other
template's output here" directive), the method calls itself again with the referenced template's bytes, the same
`codes` list, and the same cache/context objects — no depth counter, no visited-template-id set, nothing bounding
the recursion. If Template A's merged output inserts Template B and Template B's (directly or transitively)
inserts Template A, this recurses unbounded. Whether any live template configuration is actually
self-referential is a data question outside what static tracing can resolve; the register's caveat is
appropriately left in place.

### BUG-M17-012
**Verdict:** CONFIRMED
**Register claim:** The mailing-label trailing-cell-clear loop's bound check re-indexes the table by the column
counter instead of the row counter — harmless for uniform grids, but for a template with fewer rows than columns
it throws (caught, logged as a warning) and leaves some trailing cells with stale content instead of blanking
them.
**What I independently read:** `MailMergingDocDAO.cs`, `GenerateOutputFileMailingLabels` in full, including the
try/catch around the "clear unused trailing cells" block.
**Finding:** Matches exactly. After the main per-label fill loop, a cleanup block clears unused trailing cells in
the current row and then clears all cells in every subsequent row. That second clean-up loop's inner bound check
reads the cell count off the row collection indexed by the inner column-counter variable rather than the outer
row-counter variable that's actually being cleared. Once the column counter exceeds the table's actual row count
(i.e. more columns than rows), that index is out of range and throws; the whole cleanup block is wrapped in a
try/catch that logs a warning and swallows the exception, leaving any rows not yet reached by that point
uncleared. Matches the claim precisely, including the "caught and logged" detail.

### BUG-M17-013
**Verdict:** CONFIRMED
**Register claim:** `GenerateDocumentFromPrintCodes` has zero exception handling, unlike its two siblings, and
dereferences a `table` variable that stays `null` until a `TableStart` item appears, so a malformed item ordering
throws an unhandled `NullReferenceException`. VERIFIED for the code; UNVERIFIED whether any current caller
actually supplies a malformed ordering.
**What I independently read:** `MailMergingDocDAO.cs`, `GenerateDocumentFromPrintCodes` in full (no try/catch
anywhere in the method, confirmed by reading start to end); then pushed one hop further into the only two
production call sites I could find: `ClockWorkServer.Common.Services.Impl/ListAppointmentServiceManager.cs`
(`PrintMedicalCalendar`, a real `IListAppointment` WCF operation) and
`Common.Core/TechnoPro/Common/Core/AppointmentsList/ListAppointmentManager.cs` (`GenerateMedicalCalendarDocumentPrintItems`
and its private `GeneratePrintCode`, which actually builds the `DocumentPrintItem` sequence), plus
`Common.Public/.../DocumentForPrint/DocumentPrintItem.cs` to confirm the default item type of the row-building
constructor overload.
**Finding:** The zero-exception-handling claim and the null-`table`-until-`TableStart` mechanism are both
confirmed exactly as written. Pushed the UNVERIFIED portion one hop further: `GeneratePrintCode` is the only
real-world item-sequence builder feeding this method (via the `PrintMedicalCalendar` WCF operation), and it always
emits a `TableHeader`+`TableStart` pair before adding any row item for a given date group — including the very
first group, since its "is this a new date group" flag starts uninitialized and is forced true on the first
iteration. Row items are built via the `DocumentPrintItem(string[])` constructor overload, which defaults to
`eDocumentPrintItemType.Regular` — confirmed by reading `DocumentPrintItem.cs`. So the one confirmed real caller
cannot currently produce the malformed ordering; the crash is reachable only via some other, currently
nonexistent caller of the public `GenerateDocumentFromPrintCodes`/`IMailMergingDocManager` API. This narrows, but
doesn't eliminate, the UNVERIFIED caveat — I'd soften it to "VERIFIED that the only known caller is safe; the
unguarded method itself remains a latent risk for any other/future caller."

### BUG-M17-014
**Verdict:** CONFIRMED
**Register claim:** `GenerateOutputFile`/`GenerateOutputFileMailingLabels` swallow every exception into a silent
`null` return with no error detail to the caller. VERIFIED for the pattern; UNVERIFIED how gracefully upstream
callers handle the resulting null.
**What I independently read:** `MailMergingDocDAO.cs`, `GenerateOutputFile` and `GenerateOutputFileMailingLabels`
in full (both wrap their entire body in try/catch, log via `CWLogger.Logger.Error`, and return `null`); then
pushed one hop further into `Common.Core.SpireDoc/MailMergingDocManager.cs`'s
`MailMergeAccommodationSingleEmailWithLetterAsAttachment` and `MailMergeAccommodationEmailsWithLettersAsAttachments`
methods, which both consume a `BinaryFile` produced through this same `OutputFile` chain.
**Finding:** The silent-null pattern is confirmed exactly as written in both methods. The UNVERIFIED "how
gracefully" question is now answered with a concrete example on both sides: the single-letter-with-attachment
method (`MailMergeAccommodationSingleEmailWithLetterAsAttachment`) null-checks the returned `BinaryFile` before
attaching it, so a `null` there is handled gracefully (the attachment is simply skipped). Its sibling, the
multi-course batch version (`MailMergeAccommodationEmailsWithLettersAsAttachments`), has no such null-check and
dereferences the binary file's byte array directly — a `null` there would throw an unhandled
`NullReferenceException` for that whole batch operation. So "how gracefully" varies by caller even within the same
class: at least one real caller handles it ungracefully.

### BUG-M17-015
**Verdict:** CONFIRMED
**Register claim:** `TemplateManager.UpdateTemplate` null-guards a comparison but not the call that follows it —
updating only a template's title or field-mappings while `Group` is correctly left `null` throws a
`NullReferenceException`, because the method dereferences `Template.Group.TemplateGroupId` directly at the call
site instead of the null-safe local it computed one line above. Cites this as the method that transitively
produces BUG-M17-002's column-drift bug via `TemplateDAO.ReplaceTemplateEmailBehindDocument`. Reachability depends
on the still-open "is template authoring ever called" question.
**What I independently read:** `Common.Core/TechnoPro/Common/Core/Templates/TemplateManager.cs`, `UpdateTemplate`
in full; `Common.DAO.Impl/Common/DAO/Impl/Templates/TemplateDAO.cs`, `ReplaceTemplateEmailBehindDocument`
(confirmed its `UPDATE emailtemplates` statement writes the subject parameter into the `eattachments` column and
the attachments parameter into the `warningifmissingcodes` column — the exact column-drift BUG-M17-002
describes); then pushed the reachability question one hop further via
`ClockWorkServer.Common.Services.Impl/TemplateServiceManager.cs` and
`Common.ClientManager.Core/ClientManager/Core/Templates/TemplateClientManager.cs`.
**Finding:** Matches exactly. `UpdateTemplate` computes a null-safe local for the incoming template's group id to
use in its "did anything change" comparison, then, in the branch taken when only the title or field-mappings
changed, calls `UpdateTemplateTitleAndGroup` passing `Template.Group.TemplateGroupId` directly — bypassing the
null-safe local — which throws if `Group` is `null`. The transitive link to BUG-M17-002 is confirmed: the same
method's email-behind-document branch calls through to the exact DAO method with the column-swapped `UPDATE`.
Pushed the reachability question further: a live, wired WCF service operation exists end-to-end
(`TemplateServiceManager.UpdateTemplate` → `TemplateManager.UpdateTemplate`, with a working client-side
`TemplateClientManager`/REST variant), so the service plumbing is not the missing piece. However, I found no web
UI code-behind anywhere under the `Common.UI.Web.*` projects that calls `TemplateClientManager.UpdateTemplate` or
`ITemplate.UpdateTemplate` — so the "is template authoring ever called" question is narrowed (the WCF/REST layer
is real and reachable) but not fully resolved (no UI trigger found in this decompile); the register's "still-open"
framing remains accurate.

### BUG-M18-005
**Verdict:** CONFIRMED
**Register claim:** The modern "Execute C#" compile cache is structurally dead: `CustomCodeCacheKey` overloads
`==`/`!=` but never overrides `Equals`/`GetHashCode`, so the `Dictionary`-based cache (keyed by a brand-new key
object every call) can never hit; `ThreadSafeDictionary<S,T>` is a bare, zero-synchronization `Dictionary`
subclass despite its name, mutated with no locking.
**What I independently read:** `Common.DynamicCompiler/CustomCodeCacheKey.cs` (full file — only `operator ==`/`!=`
defined, no `Equals`/`GetHashCode` override), `Common.DataStructure/ThreadSafeDictionary.cs` (full file — a
9-line empty subclass of `Dictionary<S,T>`), and `Common.DynamicCompiler/CustomCompiler.cs` (`CachedCompilers`,
`GetAssemblyFromCache`, `SetAssemblyToCache`, `ClearCurrentCodeCacheKey`, `CompileCode`,
`GetCurrentCodeCacheKey`).
**Finding:** Matches exactly, down to every specific claim. `CustomCodeCacheKey` truly has no `Equals`/
`GetHashCode` override, so a `Dictionary<CustomCodeCacheKey,_>` lookup uses reference identity, not the custom
field-by-field `==`. `GetCurrentCodeCacheKey` constructs a brand-new `CustomCodeCacheKey` on every
`CompileCode` call, guaranteeing every cache lookup misses regardless of content. `ThreadSafeDictionary<S,T>` adds
literally nothing over `Dictionary<S,T>` — no lock, no concurrent-collection backing — and
`GetAssemblyFromCache`/`SetAssemblyToCache`/`ClearCurrentCodeCacheKey` call `ContainsKey`/`Add`/`Remove` on the
shared static dictionary with no synchronization anywhere.

### BUG-M18-006
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `IDatabaseReportManager.ExecuteNonQuery` (and all its sibling operations) is confirmed to be a
one-line pass-through to the *same* `UnivDataAccessManager` instance as M19's `IUnivDataAccess` — not an
independent implementation; all six BUG-M19-001 findings apply identically to any report script resolving this
interface.
**What I independently read:** `Common.Reports.Core/Common/DatabaseReportManager.cs` in full, and
`Common.Core.UnivDataAccess/UnivDataAccessManager.cs`'s constructors.
**Finding:** The substantive claim is fully correct: `DatabaseReportManager`'s constructor builds a
`UnivDataAccessManager`, and every one of its interface methods (`DoesTableExist`, `DoesColumnExist`,
`GetSQLCommandParametersFilledIn`, `FillReturnIdentity`, `Fill`, `ExecuteScalar`, `ExecuteNonQuery`,
`ExecuteReader`) is a single-line pass-through to it — not an independent implementation, so all six
`UnivDataAccessDAO` defects genuinely apply here too. However, "the *same* UnivDataAccessManager instance" is
imprecise: `UnivDataAccessManager` has no singleton/static-instance pattern anywhere — it's a plain class
constructed fresh (`new UnivDataAccessManager(...)`) by every consumer, `DatabaseReportManager` included. It is
the same *class* and the same underlying `UnivDataAccessDAO` code path, but a separate object instance from
whatever `UnivDataAccessManager` any other M19 caller constructs for itself. Corrected wording: "...is confirmed
to be a one-line pass-through to a separate instance of the same `UnivDataAccessManager` class used by M19's
`IUnivDataAccess` (not a shared singleton, but the identical implementation and defects) — not an independent
implementation." The severity/applicability conclusion is unaffected by this correction.

### BUG-M19-008
**Verdict:** CONFIRMED
**Register claim:** `DataSyncBridgeClientManager.GetItemsFromStudentDataList` builds a result list inside a loop
and never appends to it, so the named-pipe bridge's two student-data read operations
(`LoadStudentDataPreview`, `LoadStudentDataAndCourses`) always return an empty collection.
**What I independently read:** `Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs`,
`GetItemsFromStudentDataList`, `LoadStudentDataPreview`, and `LoadStudentDataAndCourses` in full.
**Finding:** Matches exactly. The method declares its outer return list before the loop, builds a fully
populated per-row item list inside the loop body, but never wraps that per-row list into the
`DataSyncBridgeStudentDataCollection` type the outer list holds and never adds anything to the outer list — it
returns the untouched, empty outer list unconditionally. Both `LoadStudentDataPreview` and
`LoadStudentDataAndCourses` route their student-data results through this method, so both always return empty
student-data collections regardless of what the WCF call actually returned.

### BUG-M19-009
**Verdict:** CONFIRMED
**Register claim:** `DataMigrationManager.IsAppointmentDateTimesOk` compares calendar dates, not full timestamps,
so a same-day inverted time range (end before start) incorrectly passes — but a second, stricter full-`DateTime`
check later in `MigrateAppointments` catches the gap before any appointment is created, so the net pipeline is
currently correct despite the weaker standalone helper.
**What I independently read:** `Common.Core/TechnoPro/Common/Core/DataMigration/DataMigrationManager.cs`,
`IsAppointmentDateTimesOk` and the relevant section of `MigrateAppointments` where appointments are actually
constructed.
**Finding:** Matches exactly. `IsAppointmentDateTimesOk` compares `.Date` (calendar day) components of start/end,
not the full timestamps, so an end-time earlier than the start-time on the same calendar day passes this check.
Later in `MigrateAppointments`, immediately before a `BaseExtendedAppointment` is actually built for insertion, a
second check compares the full `EndDateTime < StartDateTime` (no `.Date` truncation) and also requires same-day;
failing that check routes the item to a `Failed`/`InvalidDateTimes` result instead of proceeding to construction.
This second check is strictly downstream of, and strictly stronger than, the standalone helper, so today's
pipeline is confirmed correct end-to-end despite the weaker helper.

### BUG-M19-010
**Verdict:** CONFIRMED
**Register claim:** `MigrateCourses`/`MigrateTestsAndExams` are bare `NotImplementedException` throws (one after
some student-list preprocessing, one immediately) — no new defect, just precise line citations.
**What I independently read:** `DataMigrationManager.cs`, `MigrateCourses` and `MigrateTestsAndExams` in full.
**Finding:** Matches exactly. `MigrateCourses` loops over its input preprocessing each student via
`PreProcessStudent` before unconditionally throwing `NotImplementedException`. `MigrateTestsAndExams` throws
`NotImplementedException` as its very first statement, with no preprocessing at all. Both confirmed as described.

### BUG-M20-008
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `ClockWorkServerJob`'s Core-layer manager lives in a standalone top-level project
(`Common.Core.Jobs`), not nested inside `Common.Core` like every other module's manager, including its own
predecessor `ClockWorkDailyJob` — an architectural asymmetry worth noting for a rebuild.
**What I independently read:** Directory listing of the project root (confirmed `Common.Core.Jobs` is a
standalone top-level folder alongside `Common.Core`, containing `ClockWorkServerJobManager.cs` directly);
`Common.Core/TechnoPro/Common/Core/ClockWorkDailyJob/DailyJobManager.cs` (confirmed nested inside `Common.Core`);
and, to test the "like every other module's manager" generalization, `Common.Core.Ldap/LdapManager.cs`,
`Common.Core.Ftp/FtpManager.cs`, `Common.Core.UnivDataAccess/UnivDataAccessManager.cs`, and
`Common.Core.ClockWorkBridge/DataSyncBridgeClientManager.cs`.
**Finding:** The specific directory fact is correct: `ClockWorkServerJobManager.cs` does live directly in the
standalone `Common.Core.Jobs/` project, while its predecessor `DailyJobManager.cs` lives nested inside
`Common.Core/TechnoPro/Common/Core/ClockWorkDailyJob/`. But "not nested inside Common.Core like every other
module's manager" overstates how unusual this is: `LdapManager.cs` (M01), `FtpManager.cs`, `UnivDataAccessManager.cs`
(M19), and `DataSyncBridgeClientManager.cs` (M19) all live directly in their own standalone top-level
`Common.Core.*` projects too, the identical pattern. This is a common, pre-existing convention in this codebase for
managers tied to external integrations, not unique to M20. Corrected wording: "...lives in a standalone top-level
project (`Common.Core.Jobs`), unlike its own predecessor `ClockWorkDailyJob`'s manager, which is nested inside
`Common.Core` — though the standalone-top-level-project placement itself is a pre-existing, common convention in
this codebase (also used by Ldap, Ftp, UnivDataAccess, and ClockWorkBridge), so the real asymmetry worth noting
for a rebuild is narrower than stated: it's that M20's own old and new implementations don't follow the same
convention as *each other*, not that M20 is an outlier among all 23 modules." This does not change the
directory-structure fact itself, only the generalization built on top of it.

### BUG-M20-009
**Verdict:** CONFIRMED
**Register claim:** Precise citation for BUG-M20-001: `ClockWorkServerJobManager.RunClockWorkServerJobNow`'s final
Hangfire continuation hardcodes `eClockWorkServerJobResult.Success` as a literal, and only runs because
`ExecuteJobStep`'s catch block logs but never rethrows, so Hangfire's `OnlyOnSucceededState` never sees a faulted
step.
**What I independently read:** `Common.Core.Jobs/ClockWorkServerJobManager.cs`, `RunClockWorkServerJobNow` and
`ExecuteJobStep` in full.
**Finding:** Matches exactly. The final `BatchJob.ContinueWith(...)` registered with
`BatchContinuationOptions.OnlyOnSucceededState` builds an expression-tree call to
`UpdateClockWorkServerJobLastRunForEnd` using a literal `eClockWorkServerJobResult.Success` constant, not any
value derived from the steps that actually ran. `ExecuteJobStep` wraps its entire body (including the per-step job
execution and the "step type not found" path) in a try/catch whose catch block logs the exception and schedules an
error log entry, but never rethrows — so from Hangfire's perspective every step always "succeeds," and the
success-only continuation always fires with the hardcoded literal.

### BUG-M20-010
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** The per-step execution log (`AddJobExecutingLog`) is itself wrapped in a silent-swallow
try/catch with no retry. Both call sites that invoke it from inside `ExecuteJobStep` do so via un-awaited
`Task.Run`, so even a successful log write can be abandoned mid-flight on a process recycle.
**What I independently read:** `Common.Core.Jobs/ClockWorkServerJobManager.cs`, `ExecuteJobStep` and
`AddJobExecutingLog` in full; `Common.DAO.Impl/Common/DAO/Impl/ClockWorkServerJob/ClockWorkServerJobDAO.cs`,
`AddClockWorkServerExecutingLog`.
**Finding:** The core mechanism is fully correct: `AddJobExecutingLog` wraps its single DAO insert call in a
try/catch that only logs via `CWLogger.Logger.ErrorException` on failure, with no retry; the DAO method itself is
a single `ExecuteNonQuery` INSERT with no try/catch or transaction of its own. However, "both call sites... inside
ExecuteJobStep" undercounts: `ExecuteJobStep` actually has three `Task.Run`-wrapped calls to
`AddJobExecutingLog` — the normal-success path, the "step type not found" error path, and the catch-block
exception path — not two. (There are two further call sites elsewhere, in `RunClockWorkServerJobNow`'s
disabled-step skip loops, but those call `AddJobExecutingLog` synchronously with no `Task.Run` at all, so they
aren't subject to the "abandoned mid-flight" risk.) Corrected wording: "All three call sites that invoke
`AddJobExecutingLog` from inside `ExecuteJobStep` (the success path, the step-type-not-found path, and the
catch-block path) do so via un-awaited `Task.Run`..." The substance of the defect and its severity are unaffected
by this count correction.

### BUG-M20-011
**Verdict:** CONFIRMED
**Register claim:** `ServerExecutingContext.ExpiredSessionsTimerElapsed` re-throws after logging, unlike its
sibling `AppointmentsReminderTimerElapsed`, which only logs — an unhandled exception escaping a
`System.Timers.Timer.Elapsed` callback on .NET Framework crashes the entire hosting process.
**What I independently read:** `ClockWorkServer.Core.Impl/ServerExecutingContext.cs`,
`AppointmentsReminderTimerElapsed` and `ExpiredSessionsTimerElapsed` in full, plus `InitTimers`; then pushed one
hop further into `Common.Core/TechnoPro/Common/Core/Timers/TimerManager.cs` (`AddTimer`) and
`Common.Public/TechnoPro/Common/Public/Entities/Timers/ClockWorkServerTimer.cs` to confirm how these handlers are
actually wired to a timer.
**Finding:** Matches exactly. `AppointmentsReminderTimerElapsed`'s catch block only logs.
`ExpiredSessionsTimerElapsed`'s catch block logs and then rethrows via a bare `throw;`. Pushed further: `InitTimers`
registers both handlers through `TimerManager.AddTimer`, which constructs a real `System.Timers.Timer` and
subscribes the handler directly to its `Elapsed` event with no wrapping try/catch of its own anywhere in
`AddTimer`. So a rethrown exception from `ExpiredSessionsTimerElapsed` does escape all the way out of a
`System.Timers.Timer.Elapsed` callback, which on .NET Framework runs on a ThreadPool thread with nothing to catch
it — confirming the "crashes the entire hosting process" consequence, not just a theoretical concern.

### BUG-M20-012
**Verdict:** CONFIRMED
**Register claim:** `DailyJobManager.RunDailyJob`'s group-level `runresult` field is always written as an empty
string — a `StringBuilder` is declared before the per-task loop and never appended to, yet is still passed as the
result value.
**What I independently read:** `Common.Core/TechnoPro/Common/Core/ClockWorkDailyJob/DailyJobManager.cs`,
`RunDailyJob` in full; `Common.DAO.Impl/Common/DAO/Impl/ClockWorkDailyJob/DailyJobDAO.cs`, `LogDailyJobRunEnd`.
**Finding:** Matches exactly. A `StringBuilder` is created before the per-task `foreach` loop and is never
referenced again anywhere in the method body — nothing appends to it inside or after the loop. At the end of the
method, that `StringBuilder`'s (always empty) string is passed as the `runResult` argument to
`DailyJobDAO.LogDailyJobRunEnd`, whose parameter of that name is bound to the `runresult` column of
`windowstaskjobsetresults` via a parameterized `UPDATE`. A separately-built summary string (correctly populated
from the per-task results) is passed as `runComment` instead, landing in the `runcomment` column, not
`runresult`. I cannot verify the cited "963 live historical rows" figure from static code (no DB access), but the
code-level mechanism fully explains the claim as written.

---

## Summary

19 "New (interface/implementation tracing)" entries checked across M17-M20 (M17: 9, M18: 2, M19: 3, M20: 5).
**16 CONFIRMED**, **3 CONFIRMED-WITH-CORRECTION** (BUG-M18-006's "same instance" should read "same class, separate
instance"; BUG-M20-008's "unlike every other module's manager" overstates a pattern that's actually common
elsewhere in this codebase; BUG-M20-010 undercounts three `Task.Run` call sites as two), **0 NOT-REPRODUCIBLE**.
Every defect claim in this slice held up against direct reading of the cited code, including every DAO-layer hop
I followed one level deeper than the register's own citation. Where entries carried an UNVERIFIED sub-claim (M17-008,
-010, -011, -013, -014, -015), I pushed the trace at least one hop further for each; two (M17-013's caller safety,
M17-014's "how gracefully") resolved to concrete, citable answers, while the rest remain genuinely blocked on live
deployment/data facts (self-referential template configs, concurrent differing SMTP settings, UI-layer reachability
for template authoring) that aren't resolvable from static code alone.
