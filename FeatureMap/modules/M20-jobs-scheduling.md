# M20: Jobs and scheduling engine

Status: done | Sources: `Common.Core.Jobs/**` (`ClockWorkServerJobManager.cs`, `IClockWorkServerExecutingJob.cs`,
all 7 `ExecutingJobs/*.cs` read in full), `Common.Public/.../Entities/ClockWorkServerJob/**` (all 11 files:
`ClockWorkServerJobInfo`, `ClockWorkServerJobStep`, `ClockWorkServerJobSchedule`(abstract)+`Daily`/`Weekly`/
`MonthlySchedule`, `ClockWorkServerJobExecutionLog`, `ClockWorkServerJobRunningResult`,
`ClockWorkServerJobExecutingAttribute`, `eClockWorkServerJobResult`), `Common.Public/.../Entities/
ClockWorkDailyJob/{DailyJobTask,DailyJobTaskResult}.cs`, `Common.Public/.../Entities/Timers/
ClockWorkServerTimer.cs`, `Common.ICore/ICore/ClockWorkServerJob/IClockWorkServerJobManager.cs`,
`Common.ICore/ICore/ClockWorkDailyJob/IDailyJobManager.cs`, `Common.ICore/ICore/Timers/ITimerManager.cs`,
`Common.Core/.../ClockWorkDailyJob/DailyJobManager.cs`, `Common.Core/.../Timers/TimerManager.cs`,
`Common.DAO.Impl/.../ClockWorkServerJob/{ClockWorkServerJobDAO.cs,QueryStorage/ClockWorkServerJobQueryStorage.cs}`,
`Common.DAO.Impl/.../ClockWorkDailyJob/{DailyJobDAO.cs,QueryStorageDailyJob.cs}`, `ClockWorkServer.Contracts/
.../{IClockWorkServerJob.cs,IDailyJob.cs}` + their `DTO/ClockWorkServerJob/**` (10 shape files found by name;
~61 total per Phase 1 count including one Req/Resp pair per operation) and `DTO/ClockWorkDailyJob/**` (13
files, all accounted for), `ClockWorkServer.Common.Services.Impl/{ClockWorkServerJobServiceManager.cs,
DailyJobServiceManager.cs}`, `Common.ClientManager.Core/.../ClockWorkServerJob/ClockWorkServerJobClientManager.cs`,
`Common.ClientManager.ICore/.../IClockWorkServerJobClientManager.cs`, `Common.Rest.ClientManager.Core/.../
ClockWorkServerJobRestClientManager.cs` (existence/surface confirmed, not read line-by-line),
`ClockWorkAPI/ClockWorkDailyJob.cs`, `ClockWorkServer.Core.Impl/ServerExecutingContext.cs` (full read, for the
Timer mechanism and its 3 named timers), `Common.Core.ClockWorkAudit/AuditHandlers/DailyJob.cs` (M21's file,
read here as the key cross-module evidence resolving the DailyJob-vs-ServerJob question), `Common.Core.Mappers/
{ClockWorkServerJob,ClockWorkDailyJob}/**` (existence confirmed), plus a repo-wide grep sweep for Hangfire
bootstrap keywords (`UseSqlServerStorage`, `BackgroundJobServer`, `GlobalConfiguration`, `JobActivator`,
`JobStorage.Current =`) across all 255 top-level folders, and targeted greps confirming several fields/enum
values are captured but never read (`Impersonate`, `Timeout`, `IsSystemJob`, `ProcessKilled`/
`StoppedWhileStillRunning`/`eClockWorkServerJobResult.Timeout`, `Arguments`, `SynchronizeServerRecurringJobs`
callers, `ClockWorkServerJobQueryStorage`/`QueryStorageDailyJob` callers). Cross-referenced, not re-derived:
M19 (`ClockWorkServerBatchDataSyncJob`→`DataSyncManager.RunBatchDataSync`,
`ClockWorkServerDataSyncMoveDataIntoClockWork`→`DataSyncManager.RunMoveDataIntoClockWork`/`ClockWorkBridge`),
M18 (`ClockWorkServerRunReportJob`→`ReportManager.ExecuteReport2`, and the generic "report as extensibility
point" pattern), M17 (mail-merge/email engine called by the email-reminder job), M09 (the
`AppointmentsReminderTimer`'s downstream event-to-notification path — already traced and found to dead-end
there), M21 (`ClockWorkAudit`'s `DailyJob` self-diagnostic handler, M22 (`ServerInstanceInfo`/
`eClockWorkServerInstanceName`/multi-instance context, licensing, certificate/binding plumbing touched by
`ServerExecutingContext`).

Coverage: 11 of 11 `IClockWorkServerJob` operations mapped, 7 of 7 `IDailyJob` operations mapped (18 of 18
total service operations for this module), all 7 `IClockWorkServerExecutingJob` concrete job types read and
documented, the non-WCF `ITimerManager`/`ClockWorkServerTimer` in-process mechanism fully traced to its one
consumer.

## Purpose

Clockwork has **three independent, non-overlapping scheduling mechanisms**, all documented in this module.
(1) `ClockWorkServerJob` is the modern, flexible, Hangfire-backed engine: staff define a named job with a
daily/weekly/monthly cron-style schedule and an ordered pipeline of typed steps (data sync, report, email
reminder, DB maintenance, certificate check, delay), each independently enable/disable-able, with full
execution history. (2) `ClockWorkDailyJob` is its older predecessor: a thin database wrapper around an
external **Windows Scheduled Task** that, once a day, runs every active report in a named group and logs the
result — no cron flexibility, no multi-step pipeline, no plugin job types, just "run these reports." (3) A
separate, much simpler **named-timer scheduler** (`ClockWorkServerTimer`/`TimerManager`) exists purely
in-process inside the IIS-hosted server, running exactly three fixed `System.Timers.Timer`s (session-expiry
cleanup, appointment-reminder polling, and a transient startup database-connectivity retry) that are not
configurable by staff at all. `[CODE]`

## Actors and roles

- **System/Hangfire worker** — dequeues and runs `ClockWorkServerJob` steps on their cron schedule, or
  on-demand via "run now"; no human is involved once a job is scheduled. `[CODE]`
- **IT/admin staff (intended)** — would create, edit, enable/disable, run-now, and review the history of
  `ClockWorkServerJob`s and `ClockWorkDailyJob` tasks through the WinForms desktop client. **No such screen
  was found anywhere in this decompile** (see UI entry points) — the full WCF(+REST) client-manager plumbing
  exists, but nothing in `ClockWorkAPI`/`DynamicScreens` calls it. `[CODE]`/`[NEEDS-HUMAN]`
- **Any authenticated WCF caller** — in practice, because no permission check exists in either
  `ClockWorkServerJobServiceManager` or `DailyJobServiceManager` beyond a valid session, any account that can
  reach the WCF endpoint can fully administer every job, including ones that execute arbitrary admin-supplied
  SQL. `[CODE]`
- **External OS-level actor (Windows Task Scheduler)** — for `ClockWorkDailyJob` only: something outside this
  decompile (an installer-configured Scheduled Task entry, presumably invoking a small trigger executable) is
  expected to call `IDailyJob.RunDailyJob(groupId)` once a day; that trigger piece is not present in the
  decompile. `[CODE]`/`[NEEDS-HUMAN]`
- **Other modules, as callers** — M18 (Reports), M19 (DataSync), M17 (mail-merge/email) are invoked *by* this
  module's job steps, not the reverse; they do not configure jobs themselves. `[CODE]`

## Features

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M20-001 | `ClockWorkServerJob` create/update with live Hangfire sync | System/admin | Creating or updating a job writes `ClockWorkServerJob_JobInfo`(+steps), then immediately calls `RecurringJob.AddOrUpdate(jobId, RunClockWorkServerJobNow, cron, TimeZoneInfo.Local, "default")` if `IsActive`, or `RecurringJob.RemoveIfExists(jobId)` if not — the DB row and the Hangfire recurring-job set are kept in lock-step on every write. | `ClockWorkServerJobManager.{CreateClockWorkServerJob,UpdateClockWorkServerJob}` | [CODE] |
| CW-M20-002 | Three schedule types compiled to a 5-field cron string | System/admin | `ClockWorkServerJobDailySchedule`/`WeeklySchedule`/`MonthlySchedule` each implement `ToCron(startTime)`. Daily and Weekly support an `AvoidWeekends` flag that collapses Saturday/Sunday out of the schedule; Monthly has no such option (minutes/hours from `StartTime`, explicit day list, explicit month list, no weekday restriction at all). Each type also serializes itself to/from a small custom XML blob (`SaveToXml`/`ClockWorkServerJobSchedule.FromXml`, dispatching on the XML root element's tag name via `Type.GetType`) stored in the `JobSchedule` column. | `ClockWorkServerJob{DailySchedule,WeeklySchedule,MonthlySchedule}.ToCron/SaveToXml`; `ClockWorkServerJobSchedule.FromXml` | [CODE] |
| CW-M20-003 | Enable / Disable a job | System/admin | Toggles `IsJobActive` in the DB and adds/removes the corresponding Hangfire recurring job in the same call (`EnableClockWorkServerJob` re-reads the job and re-registers its cron; `DisableClockWorkServerJob` just removes it from Hangfire). | `ClockWorkServerJobManager.{EnableClockWorkServerJob,DisableClockWorkServerJob}` | [CODE] |
| CW-M20-004 | Remove a job | System/admin | Deletes the `ClockWorkServerJob_JobInfo` row and removes the Hangfire recurring job; job steps/logs are not explicitly cleaned up in this method (relies on DB-level cascade, not confirmed from C#). | `ClockWorkServerJobManager.RemoveClockWorkServerJob` | [CODE]/[NEEDS-HUMAN] |
| CW-M20-005 | Run a job immediately ("run now") | System/admin | `RunClockWorkServerJobNow(jobId)` builds and enqueues the same Hangfire batch chain used by the cron trigger, bypassing the schedule entirely — same code path as a normal scheduled fire. | `ClockWorkServerJobManager.RunClockWorkServerJobNow` (static overload called by both Hangfire's cron and the WCF operation) | [CODE] |
| CW-M20-006 | Multi-step ordered pipeline per job | System/admin | A job's `JobSteps` run strictly in `OrderNum` order as one Hangfire batch chain (`BatchJob.StartNew` + successive `ContinueWith`). A step with `IsActive=false` is skipped with a `Warning`-level execution-log entry instead of running; leading inactive steps are skipped when picking the chain's first step. | `ClockWorkServerJobManager.RunClockWorkServerJobNow` (static) | [CODE] |
| CW-M20-007 | Plugin-style job-type registry | System/admin | `GetClockWorkServerJobTypes` reflects over the assembly containing `IClockWorkServerExecutingJob` (i.e. `Common.Core.Jobs.dll` itself) for every concrete, non-abstract implementer, and returns each one's `[ClockWorkServerJobExecutingAttribute]` metadata (display title, parameter-help text, and the name of a WinForms control type meant to edit its parameters) — the catalog a job-step editor would offer. Confined to types compiled into that one assembly; there is no external plugin-loading mechanism. | `ClockWorkServerJobServiceManager.GetClockWorkServerJobTypes` | [CODE] |
| CW-M20-008 | Step execution by reflection | System | Each step is actually run by resolving `Type.GetType("TechnoPro.Common.Core.Jobs.ExecutingJobs." + jobStep.JobType)` and `Activator.CreateInstance`-ing it — any class in that namespace implementing `IClockWorkServerExecutingJob` is runnable this way whether or not it carries the discovery attribute. | `ClockWorkServerJobManager.ExecuteJobStep` | [CODE] |
| CW-M20-009 | Per-job Windows-impersonation credentials (captured, unused) | System/admin | A job may optionally store a Domain/Username/Password (`ClockWorkServerJobInfo.Impersonate`); the password is encrypted at rest with the app's production `IEncryption` and decrypted on load. No code in `Common.Core.Jobs` reads or applies `Impersonate` anywhere in the execution path — it is captured and persisted but never acted on. | `ClockWorkServerJobDAO.{CreateClockWorkServerJob,GetClockWorkServerJobInfoFromReader}`; absence confirmed by targeted search of `Common.Core.Jobs` for `.Impersonate`/`WindowsIdentity`/`LogonUser` | [CODE] (capture) / absence confirmed [CODE] |
| CW-M20-010 | Per-step execution logging with run correlation | System | Every step execution writes a `ClockWorkServerJobExecutionLog` row (status, start/end time, message, server IP) tagged with a per-run `TransactionId` (one new `Guid` per "run now"/scheduled fire), so all steps belonging to one run can be grouped. Logging itself is fire-and-forget (`Task.Run(...)`, not awaited). | `ClockWorkServerJobManager.{ExecuteJobStep,AddJobExecutingLog}` | [CODE] |
| CW-M20-011 | Execution-log queries | System/admin | History can be queried by job id + date range, or across all jobs for a date range. | `IClockWorkServerJobManager.{GetClockWorkServerExecutingLogsByJob,GetClockWorkServerExecutingLogs}` | [CODE] |
| CW-M20-012 | Recurring-job reconciliation (orphaned) | None (dead) | `SynchronizeServerRecurringJobs()` is a fully-implemented method that diffs the DB's active-job list against Hangfire's own `GetRecurringJobs()`, removing Hangfire entries with no matching active DB job and re-adding/updating the rest — exactly the kind of self-healing bootstrap step one would expect to run on application start. **No caller exists anywhere in this decompile.** | `ClockWorkServerJobManager.SynchronizeServerRecurringJobs`; repo-wide search found only its own declaration/definition, no invocation site | [CODE] |
| CW-M20-013 | Job: Data Sync all students | System | Runs `DataSyncManager.RunBatchDataSync()`. Already fully documented in M19 — cross-referenced only. | `ClockWorkServerBatchDataSyncJob` (`[ClockWorkServerJobExecuting("Data Sync all students")]`) | [CODE] |
| CW-M20-014 | Job: Check server certificate | System | Checks the WCF/HTTPS certificate bound to this ClockWorkServer instance in the Windows certificate store (`LocalMachine\My`); if it's missing, expiring within 2 days, or a newer real (non-self-signed) replacement with the same subject is found, generates or swaps in a new certificate, grants `NETWORK SERVICE`/`IIS_IUSRS` read access, rewrites `system.serviceModel.behaviors.config` from a `.pattern.config` template, and records old/new certificate identity in the registry so the next run can tell old self-signed certs apart from real ones. This is renewal of the **server's own TLS/WCF certificate**, not a university-wide or student-facing certificate. | `ClockWorkServerCertificateJob` | [CODE] |
| CW-M20-015 | Job: DB maintenance (arbitrary SQL script) | System | "Maintenance" is not a canned operation — the job step's `Parameters` text *is* a literal T-SQL script, split into batches on `go`/`GO` separators and executed in sequence via `DatabaseDAO.ExecuteCommands`. Equivalent in capability (and lack of sandboxing) to M18's "Execute C#"/"Sql_Query_from_External_Table" no-sandbox finding, except here it runs with no reporting-engine wrapper at all. | `ClockWorkServerDbMaintenanceJob` | [CODE] |
| CW-M20-016 | Job: Send automatic email reminders | System | Runs a configured report (XML parameters: `ReportId` + optional name/value report parameters); if the report's own last step isn't already a batch-email step, mail-merges the report's primary result table against a configured `EmailTemplateId` and sends via the email engine, with test-mode/delay/admin-copy/send-report options. The class itself is generic (any report + any template); the specific "test/midterm/appointment reminder" use case is a configuration convention, confirmed by the `ClockWorkAudit` health check expecting exactly 3 of these configured (cross-ref M09, M17, M18). | `ClockWorkServerEmailReminderJob` | [CODE] |
| CW-M20-017 | Job: Move flat-file data into ClockWork lookup tables | System | Runs `DataSyncManager.RunMoveDataIntoClockWork()`. Already covered in M19 (ties to `ClockWorkBridge.MoveLookupDataIntoClockWork`) — cross-referenced only. | `ClockWorkServerDataSyncMoveDataIntoClockWork` | [CODE] |
| CW-M20-018 | Job: Run a report | System | Generic "run this report with these parameters" step, XML-configured the same way as CW-M20-016 but with no email behavior. Already documented in M18 — cross-referenced only. | `ClockWorkServerRunReportJob` | [CODE] |
| CW-M20-019 | Job: Sleep for T minutes | System | Literally `Thread.Sleep(TimeSpan.FromMinutes(n))` (default 3 if the parameter is missing/unparseable); "Tmins" = "T minutes," a parameterized delay step, presumably used to throttle/space out a multi-step job's pipeline. Its `JobName` property does a cosmetic `"ClockWorkServerTminsJob".Replace("T", n.ToString())` for log messages only — purely a display-string quirk, no functional effect. | `ClockWorkServerTminsJob` | [CODE] |
| CW-M20-020 | `ClockWorkDailyJob`: legacy report-runner tasks (CRUD) | System/admin | A `DailyJobTask` (table `windowstaskjob`) pairs a `TaskGroupId` with a `Report` (`ReportBase`, via `searchinfoid`) plus free-text `Arguments`, a description and an active flag. Full CRUD + "load by group"/"load all active groups" exist over WCF (`IDailyJob`). | `DailyJobManager`/`DailyJobDAO`; `IDailyJob` contract | [CODE] |
| CW-M20-021 | `ClockWorkDailyJob`: grouped run | System (triggered externally) | `RunDailyJob(groupId)` loads every active task in the group and runs each task's report in turn (via `ReportManager.ExecuteReport2`), continuing to the next task even if one throws (each task's execution is individually try/caught, unlike the ClockWorkServerJob chain). Intended to be invoked once a day by an external Windows Scheduled Task — that OS-level trigger definition and any invoking executable are **not present** in this decompile. | `DailyJobManager.RunDailyJob` | [CODE]/[NEEDS-HUMAN] |
| CW-M20-022 | `ClockWorkDailyJob`: two-level run logging | System | Each group-run writes one `windowstaskjobsetresults` row (start/end/result/comment for the whole batch) plus one `WindowsTaskJobResult` row per task (success flag + message), and updates the task's own `lastrunstartdate`/`lastrunenddate`/`lastrunresult` columns on `windowstaskjob`. | `DailyJobDAO.{LogDailyJobRunStart,LogDailyJobRunEnd,LogDailyJobTaskRunStart,LogDailyJobTaskRunEnd}` | [CODE] |
| CW-M20-023 | Dual-system health check (which scheduler is "live") | System (self-diagnostic) | A `ClockWorkAudit` check (M21) reads `MiscTableSettings` id 1340 ("1yestrue" = truthy) to decide which of the two systems *should* be active, then validates accordingly: for the new system, expects an active batch-data-sync job and ≥3 email-reminder job steps, each having run within the last 2 days; for the old system, expects the same shape among active `DailyJobTask`s, plus a minimum run duration sanity check (≥1 minute). This setting is read **only** by this diagnostic — no runtime code in `ClockWorkServerJobManager`/`DailyJobManager` consults it to change behavior; both systems can have live rows simultaneously regardless of its value. | `Common.Core.ClockWorkAudit.AuditHandlers.DailyJob.ExecuteAudit` (M21's file; read here as the key evidence resolving this module's open question) | [CODE] |
| CW-M20-024 | Lightweight named-timer scheduler | System | A separate, non-configurable mechanism: `ServerExecutingContext` (the IIS-hosted server bootstrap) registers named `ClockWorkServerTimer` value-objects (`Name`, `TimeInterval` in ms, `Enabled`, a `TimeElapsedFunc` callback) with the singleton `TimerManager.Current`, which wraps each one in a real `System.Timers.Timer` keyed by name. Exactly 3 timers exist, all hard-coded in `ServerExecutingContext`: a transient `CheckDatabaseConnectivityTimer` (30s, only while the DB is unreachable at startup, self-removes once connected), `ExpiredSessionsTimer` (fixed 24h, calls `IMembershipManager.RemoveExpiredSessions`), and `AppointmentsReminderTimer` (interval and on/off gated by raw `IMiscSafeManager` keys `AppointmentsReminder.Enable`/`AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder`, default 60s, fires an in-process `.NET` event consumed — per M09's own finding — by no subscriber in this decompile). `ClockWorkServerTimer` is never persisted and has no WCF exposure; `TimerManager`/`ClockWorkServerTimer` are used nowhere else in the codebase. | `ServerExecutingContext.{InitTimers,ctor}`; `TimerManager`/`ITimerManager` | [CODE] |

## Phase 4 live-database findings

The live schema export decisively resolves Open questions #1 and #2 (which job system is actually live today)
and confirms CW-M20-004's unresolved cleanup question:

- **`ClockWorkServerJob` (the modern system) is confirmed actively running in production as of this export.**
  `ClockWorkServerJob_JobInfo.LastRunStartDatetime`/`LastRunEndDatetime` show a most-recent value of
  `2026-11-04 04:00:02.900`/`04:00:36.340` — the same calendar day this schema export was taken (2026-11-04,
  22:13). A sample of `ClockWorkServerJob_ExecutionLogs` (15,323 rows total) shows runs every day going back
  to at least 2026-07-30, firing on a daily cron (observed around 01:00 and 04:00 server time) for at least
  two distinct job/step combinations, every sampled row logging `Success`. This also answers Open question #1
  (whether Hangfire's storage/dashboard bootstrap exists somewhere outside the decompile): it must, since jobs
  are demonstrably firing on schedule and completing. `[CODE: live schema export]`
- **`ClockWorkDailyJob` (the legacy system) is confirmed decommissioned, not merely dormant.** The live
  `WindowsTaskJob` table (the `DailyJobTask`-backing table — note live casing is singular `WindowsTaskJob`,
  not `windowstaskjob`/`windowstaskjobs`; cosmetic under SQL Server's default case-insensitive collation,
  same pattern already noted for `ClockworkserverJob_ExecutionLogs`) has **0 rows** — no task definitions
  exist at all, so `DailyJobManager.RunDailyJob(groupId)` would find nothing to run even if the external
  Windows Scheduled Task still fired it. Its `lastrunstartdate`/`lastrunenddate` columns both show `NULL` as
  the most-recent value for the same reason (no rows). **But its result/log tables are not empty**:
  `WindowsTaskJobResult` holds 1,549 historical rows and `WindowsTaskJobSetResults` holds 963 — i.e. this
  system clearly ran extensively in the past (hundreds of grouped runs, well over a thousand individual task
  results) before its task-definition table was emptied out. This is exactly the "legacy-but-still-populated-
  with-history" pattern: the history was kept, the active configuration was removed. Confirms and sharpens
  Open question #2: **the new system is live; the old one is retired, with its run history preserved but its
  ability to run at all removed** (not just "nothing currently scheduled" — the task list itself is gone).
  `[CODE: live schema export]`
- **CW-M20-004's unresolved cleanup question is now answered**: `ClockWorkServerJob_JobSteps.FK_JobId` and
  `ClockWorkServerJob_ExecutionLogs.FK_JobId` are both confirmed real foreign keys to
  `ClockWorkServerJob_JobInfo.JobId` with `ON DELETE CASCADE` — so `RemoveClockWorkServerJob` deleting the
  `JobInfo` row does reliably cascade-delete that job's steps and its entire execution-log history at the
  database level, even though no C# code does this explicitly. By contrast, no FK constraint of any kind
  exists among `WindowsTaskJob`/`WindowsTaskJobResult`/`WindowsTaskJobSetResults` — the legacy system's tables
  are linked only by convention (plain int columns), a genuine schema-maturity difference between the two
  systems, not just an application-layer one. `[CODE: live schema export]`

## Business rules

1. **Create/Update always keeps the DB row and Hangfire's recurring-job set synchronized in the same call** —
   there is no "save without scheduling" or "schedule without saving" state. `[CODE]` (CW-M20-001)
2. **A job's `IsActive` flag is the single source of truth for whether it's registered with Hangfire** at
   all — `EnableClockWorkServerJob`/`DisableClockWorkServerJob` are just `UpdateClockWorkServerJob` plus the
   matching `RecurringJob` call, and the job-type's own `OnlyAvailableOnServer`-style constraints (as seen in
   M18's Reports engine) have no equivalent here — any step type can run on any schedule. `[CODE]`
3. **Monthly schedules cannot avoid weekends; Daily and Weekly can.** `ClockWorkServerJobMonthlySchedule` has
   no `AvoidWeekends` property at all, unlike its two siblings — an inconsistency across an otherwise parallel
   class hierarchy. `[CODE]` (also a Pain point)
4. **The step chain always "succeeds" at the Hangfire level, regardless of what each step actually did.**
   `ExecuteJobStep`/`ExecuteFirstJobStep` wrap their entire body in a try/catch that logs and swallows every
   exception, never rethrowing — so the underlying Hangfire job for each step always ends in the "Succeeded"
   state. Hangfire.Pro's `IBatchAction.ContinueWith` (and the final rollup `ContinueWith`) default their
   `options` parameter to `BatchContinuationOptions.OnlyOnSucceededState`, and the ClockWork code never
   overrides that default — so the chain always proceeds step-to-step and always reaches the final
   continuation, which unconditionally writes `eClockWorkServerJobResult.Success` to the job row. **A run in
   which every individual step logged `Error` can still leave `ClockWorkServerJob_JobInfo.LastRunStatus`
   showing `Success`.** The only place real per-step outcome survives is
   `ClockWorkServerJob_ExecutionLogs.JobExecutionStatus`. `[CODE]` (`ClockWorkServerJobManager.RunClockWorkServerJobNow`
   static overload; `Hangfire.Pro/BatchJobClientExtensions.cs` default parameter) — also a Pain point.
5. **If the whole Hangfire batch never completes at all** (worker crash, process recycle before the chain
   finishes), there is no path that marks the job `Error`/`Timeout`/`StoppedWhileStillRunning` — those three
   `eClockWorkServerJobResult` values are declared but never assigned anywhere in this codebase. The job row
   is left showing whatever `UpdateClockWorkServerJobLastRunForBegin` wrote (`Running`, with no end time)
   until the next run overwrites it. `[CODE]`
6. **A job's `Timeout` (default 20 hours, editable) is captured and persisted but never read or enforced**
   anywhere in `Common.Core.Jobs` — there is no cancellation token, no Hangfire job-timeout configuration tied
   to it, nothing. A runaway step runs until it finishes or the process is killed. `[CODE]`
7. **`IsSystemJob` is read-only from the API's point of view**: it's selected in every read query and exposed
   on the DTO, but neither `CreateClockWorkServerJob` nor `UpdateClockWorkServerJob` writes it, and no code
   anywhere checks it — unlike M18's analogous `IsTechnoProReport`/`IsTechnoProGroup`, which *do* get
   tamper/reorder protection, a vendor-shipped `ClockWorkServerJob` has no special protection from being
   edited, disabled, or deleted through the same generic API. `[CODE]`
8. **`ClockWorkDailyJob.Arguments` is stored and editable but never consumed** — `DailyJobManager.RunDailyJob`
   loads each `DailyJobTask` and runs its `ReportBase.ReportId`, never reading `Arguments`. `[CODE]`
9. **A `DailyJob` group run does not stop on a task failure**: each task's report execution is individually
   try/caught inside the group's `foreach` loop, so one failing task is recorded and the loop continues to the
   next task — a materially different failure-isolation model from `ClockWorkServerJob`'s all-steps-in-one-
   Hangfire-batch-chain approach (rule 4). `[CODE]` (`DailyJobManager.RunDailyJob`)
10. **Which of the two job systems is "the real one" is an operator-set flag consulted only by a
    self-diagnostic, not by any runtime scheduling code.** `MiscTableSettings` id 1340 tells the
    `ClockWorkAudit` "DailyJob" health check which shape to validate against; it does not gate, enable, or
    disable either `ClockWorkServerJobManager` or `DailyJobManager` — both can have live, independently
    functioning rows at the same time regardless of this flag's value. `[CODE]` (CW-M20-023)
11. **No permission or role check gates any operation in either `ClockWorkServerJobServiceManager` or
    `DailyJobServiceManager`** beyond the standard WCF session/header validation (`InvalidSessionIdentifierFault`)
    — any authenticated caller can create, edit, run-now, enable/disable, or delete any job, including DB-
    maintenance jobs that execute admin-supplied raw SQL. `[CODE]` (full method-by-method review of both
    service-manager classes — zero permission-check hits) — mirrors M18's identical finding for the Reports
    engine.
12. **No code in this decompile calls Hangfire's own bootstrap/activation APIs** (`GlobalConfiguration
    .Configuration.UseSqlServerStorage(...)`, `new BackgroundJobServer(...)`, `JobActivator.Current = ...`) —
    see Open questions #1 for the full account of this gap. `[CODE]`

## Data model

| Entity | Key fields | Notes |
|---|---|---|
| `ClockWorkServerJobInfo` | `JobId`, `Title`, `Notes`, `StartTime` (TimeSpan), `JobSchedule`, `Timeout` (default 20h, unenforced), `IsActive`, `JobUniqueId` (Guid), `LastRunStartDatetime`/`LastRunEndDatetime`/`LastRunStatus`/`LastRunMessage`, `JobSteps[]`, `Impersonate` (optional, captured but unused — see Business rules #6), `IsSystemJob` (read-only from the API — see Business rules #7) | Table `ClockWorkServerJob_JobInfo`. `[CODE]` |
| `ClockWorkServerJobInfo.Credentials` | `Domain`, `Username`, `Password` (encrypted at rest) | Nested type; see Business rules #6. `[CODE]` |
| `ClockWorkServerJobStep` | `StepId`, `JobId`, `JobType` (string — the executing-job class name), `Title`, `Notes`, `Parameters` (free text, shape depends on `JobType`), `OrderNum`, `IsActive` | Table `ClockWorkServerJob_JobSteps`. `[CODE]` |
| `ClockWorkServerJobSchedule` (abstract) + `Daily`/`Weekly`/`MonthlySchedule` | `StartTime`; `Daily`: `AvoidWeekends`; `Weekly`: `AvoidWeekends`, `DaysOfWeek[]`; `Monthly`: `DaysOfMonth[]`, `MonthsOfYear[]` | Persisted as a small custom XML blob in the `JobSchedule` column (not 3 separate tables); `FromXml` dispatches on the XML root element's local name via `Type.GetType`. `[CODE]` |
| `ClockWorkServerJobExecutionLog` | `ExecutionLogId`, `Step` (joined back via `FK_JobId`/`FK_StepId`), `Status` (`eClockWorkServerJobResult`), `StartTime`, `EndTime`, `Message`, `ServerIpAddress`, `TransactionId` (Guid, correlates all steps of one run) | Table `ClockWorkServerJob_ExecutionLogs` (insert uses the literal casing `ClockworkserverJob_ExecutionLogs` — same table, SQL Server default collation is case-insensitive). `[CODE]` |
| `ClockWorkServerJobRunningResult` | `JobName`, `Status`, `Message` | Transient only — the return value of `IClockWorkServerExecutingJob.Run()`; never itself persisted (its contents feed an `ExecutionLog` row). `[CODE]` |
| `ClockWorkServerJobExecutingAttribute` | `Title`, `ParametersDescription`, `ControlParametersType` | Declarative metadata attribute on each concrete job-type class; read by `GetClockWorkServerJobTypes`. `[CODE]` |
| `DailyJobTask` | `WindowsTaskJobId`, `IsActive`, `Arguments` (captured, unused — Business rules #8), `LastRunStartDate`/`LastRunEndDate`/`LastRunResult`, `GroupId`, `Description`, `OrderNum`, `ReportBase` (the report it runs) | Table `windowstaskjob`; the `WindowsTaskJobId`/table-name naming is the primary evidence this was literally built around Windows Task Scheduler integration. `[CODE]` |
| `DailyJobTaskResult` | `WindowsTaskJobResultId`, `WindowsTaskJobId`, `ReportId`, `TaskGroupId`, `RunStartDate`/`RunEndDate`, `Successful`, `RunResult` | Table `WindowsTaskJobResult` — one row per task per group-run. `[CODE]` |
| *(group-run log, no dedicated entity class)* | `taskgroupid`, `runstartdate`/`runenddate`, `runresult`, `runcomment` | Table `windowstaskjobsetresults` — one row per whole group invocation; only ever written/read via raw SQL in `DailyJobDAO`, no C# entity class wraps it. `[CODE]` |
| `ClockWorkServerTimer` | `Name` (= `Id`, string key), `TimeInterval` (ms), `Enabled`, `TimeElapsedFunc` (`Action<object, ElapsedEventArgs>`) | Entity-only, in-memory value object — no DAO, no DTO, no WCF contract; exists solely as the argument shape to `ITimerManager.AddTimer`. `[CODE]` |

```mermaid
erDiagram
    ClockWorkServerJobInfo ||--o{ ClockWorkServerJobStep : "ordered steps (FK_JobId, ON DELETE CASCADE)"
    ClockWorkServerJobInfo ||--o{ ClockWorkServerJobExecutionLog : "run history (FK_JobId, ON DELETE CASCADE)"
    ClockWorkServerJobStep ..o{ ClockWorkServerJobExecutionLog : "FK_StepId column - convention only, no FK constraint"
    ClockWorkServerJobInfo ||--|| ClockWorkServerJobSchedule : "JobSchedule (XML blob)"
    ClockWorkServerJobSchedule ||--|| ClockWorkServerJobDailySchedule : "subtype"
    ClockWorkServerJobSchedule ||--|| ClockWorkServerJobWeeklySchedule : "subtype"
    ClockWorkServerJobSchedule ||--|| ClockWorkServerJobMonthlySchedule : "subtype"
    DailyJobTask }o..|| Report : "runs (searchinfoid, M18) - convention only, no FK constraint"
    DailyJobTask ..o{ DailyJobTaskResult : "per-task run log - convention only, no FK constraint"
    DailyJobTask ..o{ WindowsTaskJobSetResult : "grouped under (taskgroupid) - convention only, no FK constraint"

    ClockWorkServerJobInfo {
        int JobId PK
        datetime LastRunStartDatetime "live: 2026-11-04, confirmed active"
        datetime LastRunEndDatetime
        bit IsActive
    }
    ClockWorkServerJobStep {
        int JobStepId PK
        int FK_JobId FK
    }
    ClockWorkServerJobExecutionLog {
        int JobLogId PK
        int FK_JobId FK
        int FK_StepId "no enforced FK"
        varchar JobExecutionStatus
        datetime StartTime
        datetime EndTime
    }
    DailyJobTask {
        int WindowsTaskJobID PK
        datetime lastrunstartdate "live: NULL, table is empty"
    }
    DailyJobTaskResult {
        int WindowsTaskJobResultId PK
    }
    WindowsTaskJobSetResult {
        int WindowsTaskJobSetResultsID PK
    }
```

Live row counts confirming the above (`[CODE: live schema export]`): `ClockWorkServerJob_JobInfo` 10,
`ClockWorkServerJob_JobSteps` 10, `ClockWorkServerJob_ExecutionLogs` 15,323; `WindowsTaskJob` (= `DailyJobTask`)
**0**, `WindowsTaskJobResult` 1,549, `WindowsTaskJobSetResults` 963 — see Phase 4 findings above for what this
means for which system is actually live.

### Entity <-> table mapping

| Entity (C#) | Live table | Confirmed PK / FK | Row count | Notes |
|---|---|---|---|---|
| `ClockWorkServerJobInfo` | `ClockWorkServerJob_JobInfo` | PK `JobId` | 10 | `[CODE: live schema export]` — `LastRunStartDatetime` most recent = today, confirms live |
| `ClockWorkServerJobStep` | `ClockWorkServerJob_JobSteps` | PK `JobStepId`; FK `FK_JobId -> ClockWorkServerJob_JobInfo.JobId` (CASCADE) | 10 | `[CODE: live schema export]` — real, enforced FK |
| `ClockWorkServerJobExecutionLog` | `ClockWorkServerJob_ExecutionLogs` | PK `JobLogId`; FK `FK_JobId -> ClockWorkServerJob_JobInfo.JobId` (CASCADE); `FK_StepId` column has no FK constraint | 15,323 | `[CODE: live schema export]` — confirms CW-M20-004's cascade-delete question |
| `DailyJobTask` | `WindowsTaskJob` (singular; module text's `windowstaskjob` is the same table, cosmetic casing) | PK `WindowsTaskJobID`; no FK constraints to `SearchInfo`/anything | **0** | `[CODE: live schema export]` — confirmed empty; system decommissioned |
| `DailyJobTaskResult` | `WindowsTaskJobResult` | PK `WindowsTaskJobResultId`; no FK constraints | 1,549 | `[CODE: live schema export]` — historical data preserved despite task table being empty |
| *(group-run log, no entity)* | `WindowsTaskJobSetResults` | PK `WindowsTaskJobSetResultsID`; no FK constraints | 963 | `[CODE: live schema export]` — same pattern |

## Statuses and state machines

- **`eClockWorkServerJobResult`** (9 values, corrected 2026-12-09 from 8 — the list below was already complete, only the count label was wrong; numeric, confirmed): `UnKnown = -2`, `ProcessKilled = -1`,
  `Success = 0`, `SuccessWithWarnings = 1`, `Error = 2`, `Warning = 3`, `StoppedWhileStillRunning = 4`,
  `Timeout = 5`, `Running = 6`. Only `Success`, `SuccessWithWarnings`, `Error`, `Warning`, `Running`, and
  `UnKnown` (the DAO's fallback when the DB column is empty) are ever actually assigned anywhere in this
  decompile — `ProcessKilled`, `StoppedWhileStillRunning`, and `Timeout` are declared but dead, consistent
  with a never-implemented "stop a running job" admin capability (see Business rules #5, Open questions #6).
  `[CODE]`
- No separate status enum exists for `DailyJobTask`/`DailyJobTaskResult`; success/failure is a plain `bool`
  (`Successful`) plus a free-text `RunResult` message. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Inactive: CreateClockWorkServerJob(IsActive=false)
    [*] --> Scheduled: CreateClockWorkServerJob(IsActive=true)\nRecurringJob.AddOrUpdate(cron)
    Inactive --> Scheduled: EnableClockWorkServerJob /\nUpdateClockWorkServerJob(IsActive=true)
    Scheduled --> Inactive: DisableClockWorkServerJob /\nUpdateClockWorkServerJob(IsActive=false)\nRecurringJob.RemoveIfExists
    Scheduled --> Running: cron fires, or RunClockWorkServerJobNow
    Running --> Running: next active step\n(Hangfire batch ContinueWith,\nOnlyOnSucceededState)
    Running --> Scheduled: all steps dequeued without a Hangfire-level\nexception → LastRunStatus forced to Success\n(rule 4, regardless of each step's own result)
    Running --> Running: batch worker crashes/process recycles before\nthe chain finishes → stuck showing Running,\nno EndDatetime (rule 5 — ProcessKilled/Timeout/\nStoppedWhileStillRunning are never actually set)
    Scheduled --> [*]: RemoveClockWorkServerJob
    Inactive --> [*]: RemoveClockWorkServerJob
```

## Workflows

### ClockWorkServerJob: scheduled or run-now execution

```mermaid
sequenceDiagram
    actor Admin as IT/admin (intended — no UI found)
    participant Hangfire
    participant Mgr as ClockWorkServerJobManager
    participant DAO as ClockWorkServerJobDAO
    participant Step as IClockWorkServerExecutingJob (per step)

    Admin->>Mgr: CreateClockWorkServerJob / RunClockWorkServerJobNow
    Mgr->>Hangfire: RecurringJob.AddOrUpdate(cron) [create/update path]
    Hangfire->>Mgr: cron fires → RunClockWorkServerJobNow(jobId) [static]
    Mgr->>DAO: GetClockWorkServerJobById
    Mgr->>Hangfire: BatchJob.StartNew → Enqueue(ExecuteFirstJobStep)
    loop each remaining active step, in OrderNum order
        Mgr->>Hangfire: ContinueWith(ExecuteJobStep) [default: OnlyOnSucceededState]
    end
    Hangfire->>Step: Activator.CreateInstance(JobType) ; Init(serverInstance, Parameters) ; Run()
    Step-->>Mgr: ClockWorkServerJobRunningResult (Status, Message)
    Mgr->>DAO: AddClockWorkServerExecutingLog (fire-and-forget Task.Run)
    Note over Mgr,Step: Run() exceptions are caught inside ExecuteJobStep\nand logged — never rethrown, so Hangfire always\nsees this step as "Succeeded"
    Hangfire->>Mgr: final ContinueWith [OnlyOnSucceededState] → UpdateClockWorkServerJobLastRunForEnd(Success)
    Mgr->>DAO: writes LastRunStatus=Success unconditionally
```

### ClockWorkDailyJob: legacy grouped run

```mermaid
flowchart TD
    A["Windows Scheduled Task fires\n(definition not in this decompile)"] --> B["IDailyJob.RunDailyJob(groupId)"]
    B --> C["DailyJobManager.RunDailyJob"]
    C --> D["LogDailyJobRunStart → windowstaskjobsetresults row"]
    D --> E{for each active\nDailyJobTask in group}
    E --> F["LogDailyJobTaskRunStart → WindowsTaskJobResult row"]
    F --> G["ReportManager.ExecuteReport2(task.ReportBase.ReportId)"]
    G -->|success or exception, caught individually| H["LogDailyJobTaskRunEnd\n(updates WindowsTaskJobResult + windowstaskjob)"]
    H --> E
    E -->|all tasks done| I["LogDailyJobRunEnd → windowstaskjobsetresults"]
```

## Notifications and documents

- **`ClockWorkServerEmailReminderJob`** mail-merges a report's result rows against a configured email
  template and sends through the standard email engine (cross-ref M17); the convention of configuring 3 such
  job steps for test/midterm/appointment reminders is a staff configuration choice checked by the `ClockWorkAudit`
  diagnostic (CW-M20-023), not something hard-coded in the job class itself. `[CODE]`
- **`ClockWorkServerRunReportJob`** sends whatever notification the configured *report* itself triggers (e.g.
  a `Batch_Email_with_Mail_Merge_3` step, M18) — the job class has no notification logic of its own. `[CODE]`
- **`AppointmentsReminderTimer`**'s fired event (`ServerExecutingContext.OnAppointmentsReminder`) is the one
  mechanism in this module intended to feed a *different*, near-real-time reminder path (via the staff
  instant-messaging duplex channel) — M09 already traced this and found **no subscriber exists** anywhere in
  this decompile, so in practice this specific path delivers nothing. Not re-derived here; see M09 rule 10 and
  its reconstructed round-trip diagram. `[CODE]`/`[INFERRED]` (cross-ref only)
- **`ClockWorkServerCertificateJob`** and **`ClockWorkServerDbMaintenanceJob`** produce no user-facing
  notification at all — only `CWLogger` trace/info entries and (for the certificate job) registry/config-file
  writes. `[CODE]`

## Permissions and settings

No `eUserPermissionType` member and no named `eSettingCode`/`OldUserSetting` entry related to job
administration exist anywhere in this decompile (confirmed by a targeted search of the permission enum file
and a repo-wide search for any setting name containing "Job"). Access control for both `IClockWorkServerJob`
and `IDailyJob` is **only** the standard WCF session check — see Business rules #11.

| Key | Mechanism | Purpose | Enforcement found? |
|---|---|---|---|
| `MiscTableSettings` id 1340 | Raw numeric-ID settings table (`IMiscTableSettingsManager.LoadMiscSettingValue(int)`) — a third settings mechanism, distinct from both the modern `Settings`/`eSettingCode` system and the legacy per-user `OldUserSettings` system (M02) | Tells the `ClockWorkAudit` "DailyJob" diagnostic which of the two job systems should be live (truthy = new `ClockWorkServerJob`; falsy/empty = old `ClockWorkDailyJob`) | Read only by the audit handler (CW-M20-023); no runtime scheduling code reads it `[CODE]` |
| `AppointmentsReminder.Enable` | Raw key/value via `IMiscSafeManager` (a fourth settings mechanism) | Turns the `AppointmentsReminderTimer` on/off | `ServerExecutingContext.InitTimers` `[CODE]` |
| `AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder` | Same `IMiscSafeManager` mechanism | Polling interval for `AppointmentsReminderTimer`, default 60s if unset/unparseable | `ServerExecutingContext.InitTimers` `[CODE]` |
| Per-step `ReportId`/`EmailTemplateId`/report parameters | Not a settings-catalog entry at all — stored as free-text XML in the job step's own `Parameters` column | Configures `ClockWorkServerRunReportJob`/`ClockWorkServerEmailReminderJob` per step instance | By construction — each job step is self-contained `[CODE]` |
| `SETTING_ClockWorkServer_PreferredBindingType` | `OldUserSetting`/`eSettingCode` (M02's system) | Read once at server startup for WCF binding selection — M22 territory, only brushed against this module via `ServerExecutingContext` | Cross-reference only, not re-derived here `[CODE]` |

## Integrations and jobs

- **M19 (Data sync)**: `ClockWorkServerBatchDataSyncJob` and `ClockWorkServerDataSyncMoveDataIntoClockWork`
  are thin job-engine wrappers around `DataSyncManager.RunBatchDataSync`/`RunMoveDataIntoClockWork`. Not
  re-derived here. `[CODE]`
- **M18 (Reports engine)**: `ClockWorkServerRunReportJob` and the report-running half of
  `ClockWorkServerEmailReminderJob` both call `ReportManager.ExecuteReport2`; `ClockWorkDailyJob` tasks call
  the exact same method. The reports engine is itself the generic extensibility point M18 describes — M20
  is one of its callers, alongside M03/M08/M13/M14/M19. `[CODE]`
- **M17 (Mail-merge/email)**: `ClockWorkServerEmailReminderJob` calls `MailMergingManager`/
  `MailMergingEmailManager`/`EmailManager` directly. `[CODE]`
- **M09 (Reminders)**: convention-level link only (3 configured email-reminder job steps per CW-M20-023); the
  `AppointmentsReminderTimer`'s event path is a *separate*, dead-ended mechanism already documented in M09.
  `[CODE]`
- **M21 (Audit)**: `Common.Core.ClockWorkAudit.AuditHandlers.DailyJob` is the one piece of code in this
  decompile that treats `ClockWorkServerJob` and `ClockWorkDailyJob` as two sides of the same concern — it is
  M21's file, used here only as evidence. `[CODE]`
- **M22 (Platform)**: `ServerExecutingContext` (the job/timer host) also does licensing checks, server
  connection-info caching, and people-table cache warmup on startup — all M22 territory, not re-derived here
  beyond noting it's the same bootstrap object that owns the Timer mechanism (CW-M20-024). `[CODE]`
- **Hangfire (third-party)**: `RecurringJob.AddOrUpdate`/`RemoveIfExists` (Hangfire.Core) and
  `BatchJob.StartNew`/`ContinueWith` (Hangfire.Pro's batch-grouping extension) are the only Hangfire APIs
  called from first-party code anywhere in this decompile — confirmed once more during this module's own
  sweep. **The bootstrap that would make any of this actually run — `GlobalConfiguration.Configuration
  .UseSqlServerStorage(connectionString)` and starting a `BackgroundJobServer` — was not found anywhere.**
  See Open questions #1 for the full account of this search. `[CODE]`

## DB objects referenced

(Also to be appended to `db-objects-referenced.md` centrally — not edited directly by this module per
instructions.)

| Module | DAO method | Object name | Read/Write |
|---|---|---|---|
| M20 | `ClockWorkServerJobDAO.{GetClockWorkServerJobs,GetActiveClockWorkServerJobs,GetClockWorkServerJobById,CreateClockWorkServerJob,RemoveClockWorkServerJob,EnableClockWorkServerJob,DisableClockWorkServerJob,UpdateClockWorkServerJobLastRun*}` | `ClockWorkServerJob_JobInfo` — **confirmed live**, PK `JobId`, 10 rows, most recent run today | R/W |
| M20 | `ClockWorkServerJobDAO.{GetClockWorkServerJobStepsByJobId,GetClockWorkServerJobStepById,AddClockWorkServerJobStep,RemoveClockWorkServerJobStep}` | `ClockWorkServerJob_JobSteps` — **confirmed live**, PK `JobStepId`, 10 rows, real FK to `JobInfo` (CASCADE) | R/W |
| M20 | `ClockWorkServerJobDAO.{AddClockWorkServerExecutingLog,GetClockWorkServerExecutingLogs(ByJob)}` | `ClockWorkServerJob_ExecutionLogs` (insert literal-cased `ClockworkserverJob_ExecutionLogs`, same table) — **confirmed live**, PK `JobLogId`, 15,323 rows spanning at least 2026-07-30 to 2026-11-04, real FK to `JobInfo` (CASCADE) | R/W |
| M20 | `ClockWorkServerJobDAO.AddClockWorkServerJobStep`/`UpdateClockWorkServerJobStep` | `sp_ClockWorkServerJob_AddJobStep` | exec (W) |
| M20 | `ClockWorkServerJobDAO.RemoveClockWorkServerJobStep` | `sp_ClockWorkServerJob_RemoveJobStep` | exec (W) |
| M20 | `ClockWorkServerJobDAO.UpdateClockWorkServerJobStep` | `sp_ClockWorkServerJob_UpdateJobStep` | exec (W) |
| M20 | `ClockWorkServerJobDAO.UpdateClockWorkServerJob` | `sp_ClockWorkServerJob_UpdateJob` | exec (W) |
| M20 | `DailyJobDAO.{LoadDailyJobTasks,LoadDailyJobTasksByGroup,LoadDailyJobTaskById,UpdateDailyJobTask,CreateDailyJobTask,DeleteDailyJobTask,ChangeTaskActiveStatus,GetActiveDailyJobGroups,LogDailyJobTaskRunEnd}` | `windowstaskjob` (live table name is singular `WindowsTaskJob`, PK `WindowsTaskJobID`) — **confirmed live but 0 rows**: the task-definition table is completely empty in production | R/W |
| M20 | `DailyJobDAO.{LoadDailyJobTasks,LoadDailyJobTaskById}` (join) | `searchinfo` (the `Report`/`ReportBase` table, M18) | R |
| M20 | `DailyJobDAO.{LogDailyJobRunStart,LogDailyJobRunEnd}` | `windowstaskjobsetresults` (live: `WindowsTaskJobSetResults`, PK `WindowsTaskJobSetResultsID`) — **confirmed live**, 963 rows (historical only, no FK constraints to anything) | R/W |
| M20 | `DailyJobDAO.{LogDailyJobTaskRunStart,LogDailyJobTaskRunEnd}` | `WindowsTaskJobResult` — **confirmed live**, PK `WindowsTaskJobResultId`, 1,549 rows (historical only, no FK constraints) | R/W |
| M20 | `ClockWorkAPI.ClockWorkDailyJob.CreateDailyJob` (legacy WinForms-side static helper, inserts directly) | `windowstaskjob` | W |
| M20 (dead) | `ClockWorkServerJobQueryStorage`/`QueryStorageDailyJob` (const SQL strings) | duplicates of the same tables/procs above | — (never referenced by their own DAOs; see Pain points) |
| M20 | `ClockWorkServerDbMaintenanceJob.Run` | arbitrary, admin-supplied T-SQL (no fixed object — the job step's `Parameters` text itself) | R/W (unrestricted) |
| M20 | `MiscTableSettingsManager.LoadMiscSettingValue(1340)` | `misctablesettings`-style table (exact table name not confirmed from this module's reads; M02/M22 own this mechanism) | R |
| M20 | `IMiscSafeManager.GetValue("AppointmentsReminder.Enable"/"...TotalSecondsBetweenCheckingForAppsReminder")` | raw key/value settings store (table not confirmed from this module's reads) | R |

## UI entry points

- **No screen of any kind was found for `ClockWorkServerJob`.** Full client-side plumbing exists —
  `Common.ClientManager.Core.../ClockWorkServerJobClientManager` (WCF "through-server" mode) and
  `Common.Rest.ClientManager.Core.../ClockWorkServerJobRestClientManager` (REST mode) both implement the
  complete `IClockWorkServerJobClientManager` surface, and the job-type attribute metadata names specific
  WinForms control types (`CtrlClockWorkServerJobEmailReminderParameters`,
  `CtrlClockWorkServerJobReportParameters`) that a parameter editor would need — but no Form/UserControl by
  any such name, and no caller of either client-manager class, exists anywhere in `ClockWorkAPI`,
  `DynamicScreens`, or `AutoComboBox`. Same "missing desktop client" gap Phase 1 and M18 both already flagged,
  confirmed again here. Layout = `[NEEDS-HUMAN]`. `[CODE]`/`[NEEDS-HUMAN]`
- **`ClockWorkDailyJob` has even less client-side plumbing**: only the raw generated WCF proxy pair
  (`DailyJobClientBaseProxy`/`DailyJobReusableClientProxy`) exists; there is no `Common.ClientManager.Core`/
  `ICore` wrapper layer for it at all. The only non-generated code that touches it client-side is
  `ClockWorkAPI.ClockWorkDailyJob.CreateDailyJob` — one static helper that inserts a `windowstaskjob` row; it
  is not part of any identifiable Form and does not itself create or register a Windows Scheduled Task.
  `[CODE]`
- **No `ClockWorkWeb` page references `ClockWorkServerJob` or `DailyJob` at all** (confirmed by a targeted
  search of the whole web project) — this module has no web-portal surface whatsoever; it is exclusively an
  IT/ops-facing capability by design. `[CODE]`
- **The external Windows Scheduled Task that would invoke `ClockWorkDailyJob.RunDailyJob`** (and whatever
  small trigger executable it runs) is not present in this decompile at all — consistent with it being an
  installer/ops-configured artifact outside the application's own code. `[NEEDS-HUMAN]`

## Open questions `[NEEDS-HUMAN]`

1. **RESOLVED by Phase 4.** Where is Hangfire's storage/dashboard bootstrap actually configured? This was
   Phase 1's flagged gap and this module's specific mandate to resolve. A full repo-wide grep found no
   first-party bootstrap code (see the original analysis below, kept for the record) — but the live
   `ClockWorkServerJob_ExecutionLogs` data settles the practical question regardless: 15,323 rows with the
   most recent run completing on 2026-11-04 (the same day as this export), on a consistent daily cron. The
   bootstrap unquestionably exists and runs somewhere in the live deployment — it is simply not in this
   decompile's 255 folders (most likely a machine-level startup hook, IIS module, or separate Windows Service
   host project not captured here). `[CODE: live schema export]`
   <br>*(Original analysis, still accurate as a statement of what this decompile does and doesn't contain):*
   A full repo-wide grep for `UseSqlServerStorage`,
   `BackgroundJobServer`, `GlobalConfiguration.Configuration`, `JobActivator.Current =`, and
   `JobStorage.Current =` across **all 255 top-level folders** (not just the previously-grepped ones) found
   matches **only** inside the vendored `Hangfire.Core`/`Hangfire.Pro`/`Hangfire.SqlServer` library source
   itself (framework internals, doc comments, and the library's own extension-method definitions) and inside
   the unrelated `System.Web.Http.WebHost`/`ClockWorkWeb.MvcApplication` ASP.NET Web API config (a
   different, same-named `GlobalConfiguration` class used only for WebAPI routing, not Hangfire).
2. **RESOLVED by Phase 4.** Is `ClockWorkDailyJob` (old) or `ClockWorkServerJob` (new) actually the live
   system at this institution today? **`ClockWorkServerJob` is live**: `ClockWorkServerJob_JobInfo`'s most
   recent `LastRunStartDatetime`/`LastRunEndDatetime` is today (2026-11-04), with 15,323 historical execution-
   log rows. **`ClockWorkDailyJob` is retired, not merely unused**: its task-definition table (`WindowsTaskJob`)
   has **0 rows** — nothing for it to run even if its external trigger still fired — while its result tables
   (`WindowsTaskJobResult` 1,549 rows, `WindowsTaskJobSetResults` 963 rows) prove it ran extensively in the
   past. The `MiscTableSettings` id 1340 flag itself was not independently queried this pass (its value isn't
   captured in this schema-level export), but the row-count evidence above answers the underlying question
   more directly than that flag would anyway. `[CODE: live schema export]`
3. **Partially answered by Phase 4, still open operationally.** If `ClockWorkDailyJob` is or was live, where
   is/was the actual Windows Scheduled Task definition that calls `RunDailyJob`? Phase 4 confirms the *system*
   was live (historical result rows) and is now retired (empty task table) — but the external OS-level trigger
   artifact itself is still not present in this decompile, and this export can't show whether that Scheduled
   Task entry still exists (now firing into a no-op) or was removed at the same time the task table was
   cleared. No installer artifact, no `schtasks` invocation, and no small trigger console application were
   found anywhere in this 255-folder decompile.
4. **Is there genuinely no staff-facing screen for `ClockWorkServerJob` administration today?** Confirm
   whether IT staff manage jobs exclusively via direct database edits to `ClockWorkServerJob_JobInfo`/
   `_JobSteps`, through a tool not included in this decompile, or a fixed/rarely-touched set configured once
   at install time.
5. **Who, operationally, is allowed to create/edit/run/disable jobs**, given no permission check exists in
   code (same open question M18 raised for Reports)? Is this informally restricted to a small IT/admin group?
6. **Were `ProcessKilled`/`StoppedWhileStillRunning`/`eClockWorkServerJobResult.Timeout` and the per-job
   `Timeout` field ever functional** (implying a "stop a running job" admin action that no longer exists in
   this codebase), or were they always aspirational and never implemented?
7. **Is `SynchronizeServerRecurringJobs()` meant to run somewhere this decompile doesn't cover** (e.g. a
   manual admin "resync" button in the missing desktop client, or a startup hook in whatever hosts the
   Hangfire worker), or is it genuinely dead code?

## Pain points and improvement ideas

*(Observations from the code only — not recommendations.)*

- **A job's own `LastRunStatus` is not trustworthy.** Because every step's exceptions are swallowed before
  Hangfire ever sees them, and both the per-step and final-rollup continuations default to
  `BatchContinuationOptions.OnlyOnSucceededState`, a run can log `Error` on every individual step in
  `ClockWorkServerJob_ExecutionLogs` and still have `ClockWorkServerJob_JobInfo.LastRunStatus` end up
  `Success`. Any future dashboard or alerting built against the job-level status column alone would be
  silently wrong; only the execution-log table tells the truth.
- **A genuinely interrupted run (worker crash/process recycle) has no terminal state at all** — it just stays
  showing `Running` with no end time until the next run overwrites it, because `ProcessKilled`/`Timeout`/
  `StoppedWhileStillRunning` are declared but never assigned.
- **Three separate fields/mechanisms are captured, persisted, round-tripped through the WCF/DTO layer, and
  then never actually used by the execution engine**: per-job `Timeout` (no enforcement), per-job
  `Impersonate` credentials (never applied), and `ClockWorkDailyJob.Arguments` (never read). Each looks, from
  the API surface alone, like a working feature.
- **`IsSystemJob` has no protective effect**, unlike the Reports engine's analogous `IsTechnoProReport`/
  `IsTechnoProGroup` (M18), which do get tamper/reorder protection — a vendor-shipped job can be edited,
  disabled, or deleted through the exact same generic API as any staff-created one.
- **No permission check anywhere** (rule 11) means the DB-maintenance job type — arbitrary admin-supplied raw
  SQL, executed with whatever privileges the ClockWork service account has — is reachable by any authenticated
  WCF caller, not just a trusted admin subset.
- **Two whole classes of named SQL-string constants (`ClockWorkServerJobQueryStorage`,
  `QueryStorageDailyJob`) are dead** — their own DAOs re-embed the identical SQL text as local literals
  instead of referencing them, so every query exists twice in the source with no mechanism keeping the two
  copies in sync.
- **`SynchronizeServerRecurringJobs()` is fully implemented, logging-rich, self-healing code with zero
  callers** — the same "built down to the working layer and never wired up" pattern M18 found with
  `MonitoringLists`.
- **Per-step execution logging is fire-and-forget** (`Task.Run(...)` without awaiting or tracking the task),
  so a log write can lose a race with process shutdown or the next chained step, risking silently missing the
  final log entry of a run.
- **Monthly schedules can't avoid weekends** while Daily and Weekly can — a minor but real inconsistency in
  an otherwise parallel three-way class hierarchy, and something a rebuild should either intentionally keep
  or deliberately fix.
- **The entire Hangfire scheduling API is called correctly and extensively throughout this module, but (per
  Open questions #1) the piece that would make any of it actually execute could not be located** — if that
  bootstrap genuinely doesn't exist on the live server, this module's single biggest risk is that none of its
  cron-scheduled work (data sync, email reminders, DB maintenance, certificate renewal) runs at all, and the
  only reason the institution wouldn't notice immediately is that `ClockWorkDailyJob`'s independent
  Windows-Scheduled-Task path may be covering for it.
