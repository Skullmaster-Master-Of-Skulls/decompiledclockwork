# Cross-cutting: Jobs and scheduled/background work

Status: done | Synthesized from (not re-derived): `modules/M20-jobs-scheduling.md` (primary source — the two
job systems, all 7 concrete Hangfire jobs, the timer mechanism, the missing-bootstrap finding, the
reliability bug), `modules/M19-data-sync-integration.md` (batch data-sync job's real trigger chain),
`modules/M18-reports-engine.md` (report-running job's real behaviour), `modules/M09-reminders-notifications.md`
(appointment-reminder's actual delivery path and the separate timer mechanism), and `PROGRESS.md`'s Security
findings section (systemic no-permission-check pattern). No new source code was read for this document — every
claim below carries forward its originating module's evidence tag; consult that module file for the full
method-level trace.

## Why this document exists

Clockwork has **three unconnected mechanisms** that could all reasonably be called "a job," and work meant for
one path sometimes quietly runs through another. This document is the single place that lists every
scheduled/background unit of work across all three, independent of which module happens to own the underlying
feature, so that "what runs automatically in Clockwork, and does it actually run" can be answered in one place.

The three mechanisms:

1. **`ClockWorkServerJob`** — the modern engine. Hangfire-backed, cron-scheduled, multi-step pipelines of
   typed "executing jobs." **Confirmed-missing Hangfire bootstrap — see the dedicated section below before
   trusting anything else in this document.**
2. **`ClockWorkDailyJob`** — the older predecessor. A thin DB wrapper around an external Windows Scheduled
   Task that, once a day, runs every active report in a named group.
3. **`ServerExecutingContext` / `TimerManager`** — a lightweight, non-configurable, in-process named-timer
   scheduler living inside the IIS-hosted server. Three fixed `System.Timers.Timer`s, no cron, no staff
   configuration, no persistence.

`[CODE]` (M20 Purpose section; confirmed by full read of all three mechanisms' source)

---

## Job inventory

| Job / mechanism | Trigger / schedule | What it does | Failure handling | Evidence |
|---|---|---|---|---|
| **`ClockWorkServerBatchDataSyncJob`** (Hangfire step type) | Cron, via a `ClockWorkServerJob`'s schedule, or "run now" | Calls `DataSyncManager.RunBatchDataSync()`, which looks up `SETTING_DataSync_BatchImportReportId` and runs that report; the report's `Data_Sync_Update_All_Students` step hands its result table back into the same manager, which then syncs every listed student **sequentially, one at a time** (a built 4-way-parallel alternative, `DoDataSyncWithParallelProcessing`, exists but is never called — the `UseSingleThread` flag that looks like it should select it is read and then ignored). This is the code-level explanation for the known "~4 hour batch sync" pain point. | Step-level exception is caught and logged, never rethrown — see Reliability bug below. Per-student errors inside the sync loop are caught per student (M19 `DataSyncManager`), but the job step itself always reports success to Hangfire regardless. | `Common.Core.Jobs/ExecutingJobs/ClockWorkServerBatchDataSyncJob.cs` → `DataSyncManager.RunBatchDataSync`/`DataSyncStudent` (M19 CW-M19-001/002/003); M20 CW-M20-013 |
| **`ClockWorkServerCertificateJob`** | Cron or "run now" | Checks this ClockWork server instance's own WCF/HTTPS certificate in the Windows cert store; renews/swaps it if missing, expiring within 2 days, or superseded by a newer non-self-signed cert with the same subject; rewrites WCF binding config and registry bookkeeping. Server's own TLS cert, not student/university-facing. | Same swallow-and-force-success pattern as every other step (see Reliability bug). No notification on success or failure — only `CWLogger` trace entries and config/registry writes. | `ExecutingJobs/ClockWorkServerCertificateJob.cs`; M20 CW-M20-014 |
| **`ClockWorkServerDataSyncMoveDataIntoClockWork`** | Cron or "run now" | Calls `DataSyncManager.RunMoveDataIntoClockWork()` — a Reports-engine-triggered move of flat-file/staged data into Clockwork's own lookup tables. **Despite its name closely matching `ClockWorkBridge`'s `MoveLookupDataIntoClockWork` named-pipe operation, it does not call the bridge** — M19 traced this and confirmed the bridge has zero callers anywhere; this job uses the Reports-engine path instead. | Same swallow-and-force-success pattern (see Reliability bug). | `ExecutingJobs/ClockWorkServerDataSyncMoveDataIntoClockWork.cs`; M19 CW-M19-024; M20 CW-M20-017 |
| **`ClockWorkServerDbMaintenanceJob`** | Cron or "run now" | Not a canned operation — the job step's `Parameters` text *is* a literal T-SQL script, split on `go`/`GO` and executed batch-by-batch via `DatabaseDAO.ExecuteCommands`. Equivalent in power (and lack of sandboxing) to M18's unsandboxed "Execute C#"/external-SQL report steps, but with no reporting-engine wrapper at all around it. | Same swallow-and-force-success pattern (see Reliability bug) — a maintenance script that fails partway still reports `Success` at the job level. | `ExecutingJobs/ClockWorkServerDbMaintenanceJob.cs`; M20 CW-M20-015 |
| **`ClockWorkServerEmailReminderJob`** | Cron or "run now" | Generic "run a report, then mail-merge+email the result" step: runs a configured report (XML params: `ReportId` + name/value pairs); if the report's own last step isn't already a batch-email step, mail-merges the result table against a configured `EmailTemplateId` and sends via the email engine (test-mode/delay/admin-copy/send-report options available). Not specific to appointments — the "appointment reminder" use case is a configuration convention (a `ClockWorkAudit` health check expects exactly 3 of these configured, for test/midterm/appointment reminders). **This, not the dedicated `AppointmentReminder` entity/table (M09), is the realistic mechanism behind actual appointment-reminder emails** — M09 traced the `AppointmentReminder` table's full CRUD and found no caller creates a row in it at all. | Same swallow-and-force-success pattern (see Reliability bug). | `ExecutingJobs/ClockWorkServerEmailReminderJob.cs`; M20 CW-M20-016/023; M09 Notifications section ("a separate, generic email-reminder mechanism...the more likely real-world path") |
| **`ClockWorkServerRunReportJob`** | Cron or "run now" | Generic "run this report with these XML-configured parameters" step — no email behavior, just `ReportManager.ExecuteReport2`. The identical generic-extensibility pattern M18 documents elsewhere (point a setting at a report ID; the report becomes the actual logic). | Same swallow-and-force-success pattern (see Reliability bug). | `ExecutingJobs/ClockWorkServerRunReportJob.{Init,Run,ParseParameters}`; M18 CW-M18-017; M20 CW-M20-018 |
| **`ClockWorkServerTminsJob`** ("T minutes") | Cron or "run now", as a pipeline step between other steps | Literally `Thread.Sleep(TimeSpan.FromMinutes(n))` (default 3); a parameterized delay used to space out a multi-step job's pipeline. Its `JobName` display string does a cosmetic `"ClockWorkServerTminsJob".Replace("T", n.ToString())` — no functional effect, purely a log-message quirk. | Same swallow-and-force-success pattern (see Reliability bug), though a sleep step has nothing to fail at. | `ExecutingJobs/ClockWorkServerTminsJob.cs`; M20 CW-M20-019 |
| **`ClockWorkDailyJob` grouped run** (legacy system) | An external Windows Scheduled Task (definition/trigger executable **not present** in this decompile) calling `IDailyJob.RunDailyJob(groupId)`, presumably once a day | Loads every active `DailyJobTask` in the group and runs each task's configured report in turn via `ReportManager.ExecuteReport2` — same underlying report engine as the modern `ClockWorkServerRunReportJob`, just reached through the older `windowstaskjob` table instead of `ClockWorkServerJob_JobInfo`. | **Materially different from the Hangfire chain**: each task's execution is individually try/caught inside the group's loop, so one failing task is recorded and the loop continues to the next task — failure isolation is per-task, not all-or-nothing, and (unlike the Hangfire chain) a task's own failure is NOT silently converted to overall success — it is recorded as `Successful=false` on its own `WindowsTaskJobResult` row. | `DailyJobManager.RunDailyJob`; M20 CW-M20-021/022, Business rule 9 |
| **Appointment-reminder polling** (`AppointmentsReminderTimer`) | In-process `System.Timers.Timer` inside `ServerExecutingContext` (the IIS-hosted server's bootstrap object) — **not Hangfire, not `ClockWorkDailyJob`** — interval configurable via raw `IMiscSafeManager` key `AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder` (default 60s), on/off via `AppointmentsReminder.Enable` | Loads all due/not-yet-notified `AppointmentReminder` rows via `sp_LoadAppointmentsReminder` and raises an in-process .NET event (`ServerExecutingContext.OnAppointmentsReminder`) with the batch — intended to feed a near-real-time reminder push over the staff instant-messaging duplex channel. | **Dead end.** No subscriber to the raised event exists anywhere in the decompile (would require a server-side `IMessaging` implementation, which M09 confirmed does not exist). Also: no code anywhere ever calls `ChangeAppointmentsReminderNotificationStatus` to mark a reminder "already notified," so if the underlying stored procedure doesn't filter already-fired ones itself, a due reminder would be re-reported every tick indefinitely. | `ServerExecutingContext.{InitTimers,OnAppointmentsReminder}`; M09 CW-M09-011/013/027, Business rule 9/10; M20 CW-M20-024 |
| **Expired-session cleanup** (`ExpiredSessionsTimer`) | Fixed 24-hour in-process `System.Timers.Timer`, hard-coded, not staff-configurable | Calls `IMembershipManager.RemoveExpiredSessions`. | Not traced in detail by any module (out of scope for M20's job-reliability findings — this is routine housekeeping, not a pipeline with steps that can partially fail). | `ServerExecutingContext.InitTimers`; M20 CW-M20-024 |
| **Startup DB-connectivity retry** (`CheckDatabaseConnectivityTimer`) | Transient in-process timer, 30s interval, only while the DB is unreachable at server startup; self-removes once connected | Retries the server's initial database connection. | Self-limiting by design (removes itself on success); not a recurring production job. | `ServerExecutingContext.InitTimers`; M20 CW-M20-024 |

---

## 1. The 7 Hangfire-based `ClockWorkServerJob` executors

These are `IClockWorkServerExecutingJob` implementations, discovered at the service layer by reflecting over
the assembly that defines that interface (`Common.Core.Jobs.dll`) for every concrete, non-abstract type —
there is no external plugin-loading mechanism; a step's `JobType` string must name a class in exactly that
assembly's `ExecutingJobs` namespace. Each is wired into a `ClockWorkServerJobStep` on a parent
`ClockWorkServerJobInfo`, and runs as one link in a Hangfire batch chain (`BatchJob.StartNew` +
`ContinueWith`, in `OrderNum` order) when the parent job's cron fires or an admin (if one could reach the
missing UI) clicks "run now." Full behavioural detail for all 7 is in the table above; see M20 CW-M20-013
through CW-M20-019 for the underlying method-level evidence. `[CODE]`

## 2. The older `ClockWorkDailyJob` system (Windows Task Scheduler-based)

`ClockWorkDailyJob` is a distinct, older predecessor to `ClockWorkServerJob` — not a dead/superseded system.
M20 confirmed **both systems can have live rows simultaneously, with no runtime code switching between
them**: a `DailyJobTask` (table `windowstaskjob`) pairs a `TaskGroupId` with a `Report` and an active flag;
`RunDailyJob(groupId)` is expected to be invoked once a day by an external Windows Scheduled Task entry —
that OS-level trigger definition, and whatever small executable actually calls it, are **not present in this
decompile**. The only operator-visible signal of "which system is the real one at this institution" is
`MiscTableSettings` id 1340, read **only** by a `ClockWorkAudit` self-diagnostic (M21) that validates one
shape or the other depending on its value — it does not gate or disable either job engine. `[CODE]` (M20
CW-M20-020/021/023, Business rules 9–10)

This matters for the rebuild: do not assume `ClockWorkServerJob` has fully replaced `ClockWorkDailyJob` in
production. Confirm which (or both) has rows with recent `LastRun*`/`lastrunstartdate` values before deciding
whether the daily-job path needs to be carried forward. `[NEEDS-HUMAN]` (M20 Open question 2)

## 3. The `ServerExecutingContext`/`TimerManager` lightweight mechanism

Genuinely a third, separate thing from both job systems above — not a lightweight Hangfire alternative and
not a `ClockWorkDailyJob` variant. `ClockWorkServerTimer` is an in-memory value object with no DAO, no DTO,
and no WCF contract; `TimerManager`/`ITimerManager` wraps each one in a real `System.Timers.Timer`. Exactly
**3 named timers** exist, all hard-coded at server startup inside `ServerExecutingContext` (the same
bootstrap object that also does licensing checks and connection-info caching — M22 territory, not
re-documented here): `ExpiredSessionsTimer`, `AppointmentsReminderTimer`, and the transient
`CheckDatabaseConnectivityTimer`. None of the three is configurable by staff beyond the two raw
`IMiscSafeManager` keys that gate the reminder timer's on/off state and polling interval. `[CODE]` (M20
CW-M20-024)

The appointment-reminder timer is the one of the three with a documented downstream consumer intent (feeding
a reminder to a connected desktop client over the staff IM channel) — and, per M09, that downstream path dead-
ends at a missing server-side `IMessaging` implementation. See the inventory row above. `[CODE]`/`[INFERRED]`

---

## 4. The confirmed-missing Hangfire bootstrap — the single most important open question in this document

**If this is genuinely missing in the live production deployment (not just missing from this decompile), none
of the 7 Hangfire-based `ClockWorkServerJob` executors above would ever actually run — ever, on any schedule,
including the nightly batch data sync.**

M20 ran a repo-wide grep for every Hangfire bootstrap/activation call across **all 255 top-level folders** of
the decompile: `UseSqlServerStorage`, `BackgroundJobServer`, `GlobalConfiguration.Configuration`,
`JobActivator.Current =`, `JobStorage.Current =`. Matches were found **only** inside the vendored
`Hangfire.Core`/`Hangfire.Pro`/`Hangfire.SqlServer` library source itself (framework internals and the
library's own extension-method definitions) and inside an unrelated, same-named `GlobalConfiguration` class
used for ASP.NET Web API routing (`System.Web.Http.WebHost`/`ClockWorkWeb.MvcApplication`) — a naming
collision, not a Hangfire bootstrap. **No first-party code anywhere in this decompile calls
`GlobalConfiguration.Configuration.UseSqlServerStorage(...)` or constructs a `BackgroundJobServer`.** `[CODE]`
(M20 Open question 1; this was M20's specific mandate — Phase 1 had already flagged the gap tentatively, and
M20 confirmed it as genuine, not a search miss)

What Clockwork's first-party code *does* call correctly and extensively is the client side of the Hangfire
API — `RecurringJob.AddOrUpdate`/`RecurringJob.RemoveIfExists` (register/unregister a cron job) and
`BatchJob.StartNew`/`ContinueWith` (chain job steps) — every time a `ClockWorkServerJob` is created, updated,
enabled, disabled, or run now (M20 CW-M20-001/003/005). All of that code assumes a Hangfire storage backend
and worker server are already running somewhere; nothing in this decompile is that worker, or configures where
its storage lives.

Two explanations are both consistent with the evidence, and this decompile cannot distinguish them:

- The bootstrap exists but lives outside the 255-folder decompile — e.g. a machine-level startup hook, an IIS
  module, or a separate Windows Service host project that simply wasn't captured.
- The bootstrap genuinely does not exist in production, in which case every `RecurringJob.AddOrUpdate`
  registration and every `BatchJob` enqueue silently does nothing — the DB row updates, Hangfire's own
  `Hangfire.Schema`/`Hangfire.Job` tables (if they even exist in the live database) never get picked up by a
  worker, and no `ClockWorkServerJob` has ever actually executed its steps.

**How to resolve this operationally** (restated from M20 Open question 1, the concrete next step for whoever
has access to the live server): check whether `Hangfire.Schema`/`Hangfire.Job`-family tables exist in the live
ClockWork SQL Server database and have rows, check whether a Hangfire dashboard URL is reachable on the
server, and compare `ClockWorkServerJob_JobInfo.LastRunStartDatetime`/`LastRunEndDatetime` values against
calendar reality (do the "last run" timestamps look like they actually happened on schedule, or are they
stale/null?). If `ClockWorkDailyJob`'s independent Windows-Scheduled-Task path is the one institution staff
actually rely on, that may be the reason nobody has noticed the Hangfire-based system silently doing nothing —
see Open question 2 above. `[NEEDS-HUMAN]` (M20 Open questions 1–4)

## 5. The reliability bug — failures are invisible except in the raw execution-log table

Independent of whether Hangfire's bootstrap exists at all, **if the chain does run, its job-level status
cannot be trusted.**

`ClockWorkServerJobManager.ExecuteJobStep`/`ExecuteFirstJobStep` wrap each step's entire execution body in a
try/catch that logs the exception to `ClockWorkServerJob_ExecutionLogs` and then **swallows it — never
rethrows**. Because of that, the underlying Hangfire job for each step always completes in Hangfire's own
"Succeeded" state, no matter what the step's `IClockWorkServerExecutingJob.Run()` actually did or threw.
Hangfire.Pro's `BatchJob.ContinueWith` (both the per-step continuations and the final rollup continuation) use
`BatchContinuationOptions.OnlyOnSucceededState` by default, and ClockWork's code never overrides that
default — so the chain always proceeds step-to-step and always reaches the final continuation, which
**unconditionally writes `eClockWorkServerJobResult.Success`** to `ClockWorkServerJob_JobInfo.LastRunStatus`.

The practical consequence: **a run in which every single step logged `Error` in the execution-log table can
still show `LastRunStatus = Success` on the parent job row.** The only place a run's real, per-step outcome
survives is `ClockWorkServerJob_ExecutionLogs.JobExecutionStatus` — which is also written fire-and-forget
(`Task.Run(...)`, not awaited), so there's a second, smaller risk of losing the final log entry of a run to a
race with process shutdown or the next chained step. `[CODE]` (M20 Business rules 4, 10; CW-M20-010; Pain
points)

A second, related gap: if the whole Hangfire batch never completes at all (a worker crash or process recycle
mid-chain), there is **no terminal state at all** for that run — `ProcessKilled`, `Timeout`, and
`StoppedWhileStillRunning` are declared `eClockWorkServerJobResult` values but are never assigned anywhere in
this codebase. The job row is left showing `Running` with no end time until the next scheduled run overwrites
it. The per-job `Timeout` field (default 20 hours) is likewise captured and persisted but never read or
enforced — a runaway step just runs until it finishes or the host process is killed. `[CODE]` (M20 Business
rules 5–6)

**Implication for the rebuild and for day-to-day operations today**: any dashboard, alert, or staff workflow
built against `ClockWorkServerJob_JobInfo.LastRunStatus`/`LastRunMessage` alone would be silently wrong.
Confirming whether job failures have in fact gone unnoticed historically requires checking
`ClockWorkServerJob_ExecutionLogs` directly (flagged in `PROGRESS.md` Open question 28) — this is a Phase 4
(DB export) action item, not something resolvable from source code alone. `[NEEDS-HUMAN]`

By contrast, `ClockWorkDailyJob`'s grouped run uses a materially different (and more honest) failure model:
each task's report execution is individually try/caught inside the group's own loop, so one failing task is
recorded as `Successful=false` on its own result row and the loop simply continues to the next task — a task
failure is never silently converted into an overall-success signal the way the Hangfire chain's is. `[CODE]`
(M20 Business rule 9)

## 6. No permission check on job create/schedule/run-now operations

This is one instance of the systemic finding logged in `PROGRESS.md`'s "Security findings" section, which
spans M18 (Reports), M19 (Data sync), M20 (Jobs — this document), and M22 (platform settings/licensing/
updater): **none of these modules' most powerful WCF operations has any server-side permission check beyond
the standard session-identifier validation.**

For jobs specifically: a full method-by-method review of both `ClockWorkServerJobServiceManager` (the WCF
implementation of `IClockWorkServerJob`) and `DailyJobServiceManager` (`IDailyJob`) found **zero** permission
or role-check hits. Any account that can reach the WCF endpoint with a valid session can create, edit,
enable/disable, run-now, or delete **any** job — including a `ClockWorkServerDbMaintenanceJob` step, whose
"parameters" are literally arbitrary admin-supplied T-SQL executed against the production database with
whatever privileges the ClockWork service account holds. No `eUserPermissionType` member and no named
`eSettingCode`/`OldUserSetting` entry related to job administration exists anywhere in this decompile to even
attempt such a gate. `[CODE]` (M20 Business rule 11; Permissions and settings section)

A vendor-shipped job also gets **no special protection**: `IsSystemJob` is selected on every read and exposed
on the DTO, but neither `CreateClockWorkServerJob` nor `UpdateClockWorkServerJob` ever writes it, and no code
anywhere checks it before allowing an edit/disable/delete — unlike M18's analogous `IsTechnoProReport`/
`IsTechnoProGroup`, which do get tamper/reorder protection. `[CODE]` (M20 Business rule 7)

This mirrors M18's identical finding for the Reports engine (zero permission checks on any of `IReport`'s 35
operations, corrected 2026-12-09 from 26) and M19's for `IUnivDataAccess` (arbitrary SQL, zero permission check) — `PROGRESS.md` explicitly
flags treating M18/M19/M20/M22 together as **one systemic finding**, not four separate ones, when this feeds
`synthesis/improvement-opportunities.md` in Phase 7. `[CODE]`

In practice, the only plausible real-world mitigation for jobs specifically is that **no UI was found for
`ClockWorkServerJob`/`ClockWorkDailyJob` administration anywhere in this decompile at all** — not in
`ClockWorkWeb`, not in `ClockWorkAPI`/`DynamicScreens` (the WinForms-era tooling), and not as a web admin page.
Full client-side WCF/REST plumbing exists (`ClockWorkServerJobClientManager`, `ClockWorkServerJobRestClientManager`)
and even names specific WinForms parameter-editor control types the missing UI would have used
(`CtrlClockWorkServerJobEmailReminderParameters`, `CtrlClockWorkServerJobReportParameters`) — but no caller of
that plumbing exists anywhere in this decompile. Whether this means job administration is informally
restricted today to whoever has the (missing-from-decompile) desktop client, or is done by direct database
edits to `ClockWorkServerJob_JobInfo`/`_JobSteps`, is unconfirmed. `[CODE]`/`[NEEDS-HUMAN]` (M20 UI entry
points section; Open questions 4–5)

---

## Open questions carried forward `[NEEDS-HUMAN]`

(Full detail in `modules/M20-jobs-scheduling.md` Open questions; restated here because they are jobs-specific
and load-bearing for this document's two headline findings.)

1. Where is Hangfire's storage/dashboard bootstrap actually configured — and if it genuinely isn't, does
   `HangFire.Schema`/`HangFire.Job`-family tables even exist with rows in the live database? (Section 4 above)
2. Is `ClockWorkDailyJob` or `ClockWorkServerJob` the actual live system at this institution today — check
   `MiscTableSettings` id 1340 and whether `windowstaskjob` or `ClockWorkServerJob_JobInfo` rows show recent
   `LastRun*` activity.
3. If `ClockWorkDailyJob` is or was live, where is the actual Windows Scheduled Task definition that calls
   `RunDailyJob`? No installer artifact or trigger executable was found in this decompile.
4. Is there genuinely no staff-facing screen for job administration today, or does it exist in a tool outside
   this decompile?
5. Who is operationally allowed to create/edit/run/disable jobs, given no permission check exists in code?
6. Were `ProcessKilled`/`StoppedWhileStillRunning`/`Timeout` (and the per-job `Timeout` field) ever functional,
   implying a "stop a running job" admin action that no longer exists, or were they always aspirational?
7. Is `SynchronizeServerRecurringJobs()` — a fully-implemented, self-healing DB-vs-Hangfire reconciliation
   method with **zero callers anywhere** — meant to run from a startup hook or admin "resync" button this
   decompile doesn't capture, or is it genuinely dead code?
8. Have job failures gone unnoticed historically because of the reliability bug in Section 5? Check
   `ClockWorkServerJob_ExecutionLogs` directly once the Phase 4 DB export is available (`PROGRESS.md` Open
   question 28).
9. (M09, cross-referenced) Does `sp_LoadAppointmentsReminder` itself filter out already-notified reminders, or
   — since no C# code ever marks one notified — would a due reminder be re-reported on every timer tick
   indefinitely?
