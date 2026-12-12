# M10: Calendar sync

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{AppointmentSync,GoogleSync}` (all 38+1
files), `Common.ICore/ICore/AppointmentSync` (7 interfaces: `IApplicationSyncFactory`,
`IApplicationSyncAdministrationManager`, `IExternalAppointmentManager`, `IClockWorkSyncAppointmentManager`,
`IAppointmentSyncMappingManager`, `IAppointmentSyncSettingsManager`, `ICalendarSyncManager`),
`Common.Core/TechnoPro/Common/Core/AppointmentSync` (`CalendarSyncManager`, `ClockWorkSyncAppointmentManager`,
`AppointmentSyncMappingManager`, `AppointmentSyncSettingsManager` — read in full, including the 2360-line
`CalendarSyncManager.cs`), `Common.Core.ApplicationSyncFactories`, `Common.Core.Exchange`,
`Common.Core.GoogleCalendar` (all read in full), `Common.DAO/DAO/AppointmentSync` (5 interfaces),
`Common.DAO.Impl/Common/DAO/Impl/AppointmentSync` (`ClockWorkSyncDAO`, `AppointmentSyncMappingDAO`,
`QueryStorageAppointments`, `QueryStorageAppointmentMappings` — read in full), `Common.DAO.Exchange.Impl`
(`ExchangeSyncAdministrationDAO`, `SyncOperationContextAdapter`), `Common.DAO.GoogleCalendar.Impl`
(`GoogleCalendarSyncAdministrationV3DAO`, `CalendarServiceAdapter`, `DelegatePermissionAdapter`),
`Common.Public/.../Entities/Settings/{Setting,Group}.cs` (settings catalog entries for this domain),
`Common.Core/MiscSafeManager.cs` + `Common.DAO.Impl/MiscSafeDAO.cs` (fast-sync state-token persistence).
Negative-result searches (repo-wide grep, confirming absence) across `ClockWorkServer.Contracts` (contracts
and DTO tree), `ClockWorkWeb`, `ClockWorkAPI`, `ClockWorkController`, `ClockWorkWebAPI`, `Common.Core.Jobs`
(incl. every `[ClockWorkServerJobExecuting]`-tagged class), `Common.ClientManager.Core`/`.ICore`,
`Common.Rest.ClientManager.Core`, `Common.UI.ClientManager.Web.Core*` — see finding below. |
Coverage: **0 of 0 WCF service operations** — no `[ServiceContract]` interface and no DTO folder exist for
this domain anywhere in the decompile (confirmed, not just "not found" — see §"What happened to the WCF
contract?" below). Instead, all ~45 methods/properties across the module's 7 internal
`Common.ICore.AppointmentSync` manager interfaces were traced end-to-end into DAO calls and real third-party
API calls (Exchange Web Services / Google Calendar API v3) for both providers.

## What happened to the missing DTO domain? (answering the brief's central question)

Phase 1 could not find a `DTO/AppointmentSync` or `DTO/GoogleSync` folder and flagged this as possibly meaning
the sync contract is exposed as extension operations on a differently-named interface. **That is not what's
going on.** A targeted search found zero hits for any of the following, anywhere in the 255-folder decompile,
outside the `AppointmentSync`/sync-engine files themselves:
- A `[ServiceContract]` interface named or containing `Sync`, `Exchange`, `GoogleCalendar`, `ExternalAppointment`
  or `ApplicationSync` (the only `Sync`-matching contracts found, `IDataSync`/`IDataSyncCourse`, belong to the
  **completely unrelated** M19 SIS/course-data-sync domain — "DataSync" is a different feature that happens to
  share the word "Sync"). `[CODE]`
- A DTO file or folder for calendar sync anywhere under `ClockWorkServer.Contracts/.../DTO/`. `[CODE]`
- A WinForms client-manager (`Common.ClientManager.Core`/`.ICore`), a REST client-manager
  (`Common.Rest.ClientManager.Core`), or a web client-manager (`Common.UI.ClientManager.Web.Core*`) for this
  domain — the three parallel "client talks to server" stacks documented in `00-assembly-map.md` §1.6 all skip
  this domain entirely. `[CODE]`
- Any caller of `CalendarSyncManager`, `ICalendarSyncManager`, `ApplicationSyncFactory.GetSyncFactory`, or the
  `DoFastSync`/`DoSlowSync` methods anywhere outside the sync classes calling each other. `[CODE]`
- Any Hangfire job type: the plugin-style job registry (`[ClockWorkServerJobExecuting(...)]`, confirmed by
  grep) has **exactly 7 registered job types** system-wide (`Data Sync all students`, `Check server
  certificate`, `Move flat file data into ClockWork lookup tables for data sync`, `Db maintenance`,
  `Send automatic email reminders`, `Run a report`, `Sleep for T minutes`) — none is calendar sync. `[CODE]`
- Any of `ServerExecutingContext`'s three lightweight `System.Timers.Timer` tasks (`CheckDatabaseConnectivityTimer`,
  `ExpiredSessionsTimer`, `AppointmentsReminderTimer` — the latter two already known from Phase 1) — none is
  calendar sync. `[CODE]`
- Any audit check: `eClockWorkAuditType`'s 11 values (login, data-sync reports, control-ids, accommodation
  letters, list controls, daily job, point-of-contact, SMTP, misc, database, self-reg button,
  using-ClockWork-server) include nothing about calendar sync. `[CODE]`

**Conclusion: calendar sync is not merely under-documented in the DTO inventory — it has no distributed-access
surface of any kind, and no discovered trigger of any kind, anywhere in this decompile.** `CalendarSyncManager`
is a fully-built, fully-wired, in-process-only engine (DAO → Core manager → Factory → real EWS/Google API
calls) that nothing in the source calls. This is the "modern stack with zero callers" pattern named in the
other 15 modules' write-ups, taken to its most extreme form found so far: those modules at least had *a*
exposure surface (a WCF contract, a web page) sitting unreached; here there is no exposure surface at all,
which rules out "a UI nobody uses" and points instead at one of: (a) a separate out-of-decompile trigger —
consistent with two gaps Phase 1 already flagged (the missing Hangfire `UseSqlServerStorage`/dashboard
bootstrap call, and the missing WinForms desktop-client `.exe` host project) — perhaps a dedicated Windows
Service or scheduled task, analogous to `Common.Web.Deploy.ClientUpdaterService`/`ClientUpdater3Service` or
`Common.Core.ClockWorkBridge`'s separate `DataSyncBridge.svc` process, that isn't part of this decompile; or
(b) a fully-built feature that was retired/disabled and left in the codebase. `[CODE]`/`[NEEDS-HUMAN]`

**[CONFIRMED via Phase 4 DB export, 2026-11-04] — this was option (a)/(b) resolved by data, not speculation: it
ran for years, then stopped.** `AppointmentMappingsClockWorkOutlook` (the live mapping table this engine reads
and writes) holds **83,236 rows** (+85,198 more in its `GlobalAppointmentId` lookup variant, +2,036,750 more
in `AppointmentMappingsClockWorkOutlook_Archive`) — far too much real mapping data to have been produced by
anything other than a genuinely running sync engine, over a long period. But `ClockWorkLastModifiedDate`/
`OutlookLastModifiedDate` on every one of those 83,236 live rows **max out at 2020-09-29** (the archive
table's timestamps max out one day earlier/at the same moment: 2020-09-29). **Reclassify this module from
"possibly never shipped / zero exposure surface" to "ran for years, then the out-of-decompile trigger
mechanism (job/timer/service) was removed or broke around September 2020, and nobody has re-pointed it at
anything since."** The complete absence of any trigger surface in this decompile (still true, still worth
treating as a real finding) is therefore most likely explained by (a), not (b): whatever Windows
Service/scheduled task actually called `DoSlowSync`/`DoFastSync` was never part of this code snapshot at all
— it stopped running (or was decommissioned) in Sept 2020, consistent with this decompile itself potentially
post-dating that event. Worth asking staff directly what changed in September 2020 (an Exchange migration?
credential/certificate expiry, especially given the disabled-TLS-validation finding in this module's own
security notes? a server decommission?). See also the second, newer finding below — a *different* calendar
sync-adjacent mechanism was added to the live database as recently as January 2025, well after this one went
quiet. `[CODE]`

## Second DB-confirmed finding: a separate, newer external-appointment staging mechanism (created ~Jan 2025),
## not present anywhere in this decompile's C# source

Two leads from the Phase 4 DB export point at something that is almost certainly **not** the same system as
`CalendarSyncManager`/`AppointmentMappingsClockWorkOutlook` documented above:

- **`proc_CalendarSync_DeleteExternalAppointmentBackup`** and **`proc_CalendarSync_RemoveOldExternalAppointments`**
  — two stored procedures using the `proc_` naming convention (every other procedure in this entire database,
  including this module's own `sp_AppSync_LoadAppointmentSync(s)`, uses `sp_<Area>_<Verb>`). Both were
  **created 2025-01-09 and have never been altered since** (`create_date` = `modify_date` exactly). Their
  bodies (read in full):
  - `proc_CalendarSync_DeleteExternalAppointmentBackup(@extappid)` — deletes one specific row (by `ExtAppId`)
    from `CalendarSync_ExternalAppointmentAttendees` and `CalendarSync_ExternalAppointmentInfo`. Shaped like a
    "mark this one external item as fully processed, clean it up" call.
  - `proc_CalendarSync_RemoveOldExternalAppointments()` (no parameters) — a retention/janitor sweep: deletes
    every row from both tables whose `LastModifiedDate` is more than 24 hours old. `[CODE: proc
    dbo.proc_CalendarSync_DeleteExternalAppointmentBackup`, `proc dbo.proc_CalendarSync_RemoveOldExternalAppointments]`
- **`CalendarSync_ExternalAppointmentInfo`** (`ExtAppInfoId` PK, `ExtAppId` varchar, `Subject`, `Memo`
  varbinary, `Location`, `StartDate`/`EndDate`, `IsPrivate`/`IsRecurring`/`IsAllDayEvent`, `Organizer`,
  `LastModifiedDate`, `CreationDatetime`, `Timestamp`) and **`CalendarSync_ExternalAppointmentAttendees`**
  (`ExtAppAttendeeId` PK, `ExtAppId`, `AttendeeId`, `AttendeeName`, `IsOrganizer`) — a table pair shaped almost
  exactly like this module's own `ExternalAppointment`/`ExternalAttendee` entities (same fields: subject,
  memo, location, start/end, privacy/recurring/all-day flags, organizer, last-modified) but under a
  **completely different table-naming convention** (`CalendarSync_ExternalAppointment*` vs.
  `AppointmentMappingsClockWorkOutlook*`) and with **no insert path found anywhere** — not in these two procs
  (both are delete-only), not in `CalendarSyncManager`/`ClockWorkSyncDAO`/any other class in this decompile
  (confirmed by a repo-wide grep for both table names: zero hits in any `.cs` file), and not in the vendor's
  own self-update script bundle (`Common.Core.Updates/Resources/UpdateResources.resx` — which *does* contain
  the `CREATE FUNCTION`/`CREATE PROCEDURE` text for other objects like `LoadAppointments`, confirming it is
  the real channel this installation's schema updates normally arrive through — but has **zero** matches for
  `CalendarSync_ExternalAppointment` or `proc_CalendarSync`). `[CODE]`

**Verdict — both row counts are zero, which cuts against, not for, "second mechanism is actively running
today":** `06-row-counts.csv` shows **`CalendarSync_ExternalAppointmentInfo` = 0 rows** and
**`CalendarSync_ExternalAppointmentAttendees` = 0 rows**. Given the design is clearly a transient staging
area (one proc deletes a single processed row by id, the other purges anything older than 24 hours), a
reading of "it runs constantly and we simply caught it empty between cycles" cannot be ruled out from a
point-in-time row count alone — but neither can it be confirmed. What **is** confirmed, and is the real
finding here: **this is new, vendor-foreign infrastructure, introduced to this specific database in January
2025 — more than four years after the original Outlook sync went quiet — that reads/writes tables and procs
nowhere in this C# decompile.** That means one of two things, and the DB export alone cannot settle which:
(a) a newer release of ClockWork (one this decompile pre-dates) added a second, differently-architected
external-calendar-staging mechanism that *is* presumably driven by something — most plausibly a scheduled
task or Windows Service running outside this application's traced code, writing into
`CalendarSync_ExternalAppointmentInfo`/`Attendees` and relying on these two procs to clean up after itself —
and it happens to be idle/between-cycles at export time; or (b) the tables/procs were provisioned (by a
vendor patch or support engineer) in anticipation of a sync revival that was never actually turned on, and
have sat completely unused since. **Either way, this is evidence calendar sync at this institution is not a
closed question from 2020** — something calendar-sync-shaped was added to the schema in 2025, independent of
anything in this decompile, and whether it is live right now cannot be determined from static DB evidence;
only staff/IT (or a repeat row-count check a day apart) can settle it. `[CODE]`/`[NEEDS-HUMAN]`

## Purpose

A server-side engine that keeps a staff or student person's ClockWork appointments in sync, in both
directions, with one external calendar provider (Microsoft Exchange via EWS, or Google Calendar via the
Calendar API v3) using a single centrally-configured service/delegate identity rather than per-user OAuth.
It detects which side changed, resolves conflicts by recency, pushes/pulls creates/updates/cancellations
accordingly, and separately offers duplicate-mapping detection/cleanup tooling. The Exchange and Google
implementations share one algorithm (`CalendarSyncManager`) and swap out only the provider-specific DAO
(`ExchangeAppointmentDAO` / `GoogleCalendarV3AppointmentDAO`) and administration DAO behind a factory. `[CODE]`

## Actors and roles

- **System (the sync engine itself)** — the only actor with a concrete code path in this module. Everything
  described below (slow sync, fast sync, conflict resolution, duplicate-mapping find/merge) runs as
  server-side logic with no human interaction once configured. `[CODE]`
- **Admin** — the only human actor found: configures the module entirely through system **Settings**
  (connection credentials, which ClockWork people are synced to which external mailbox/calendar username,
  on/off switches, schedule, skip-filters). No dedicated "Calendar Sync Setup" screen was found; settings are
  edited (if at all) through the generic settings editor, filtered to the `CLOCKWORKAPPOINTMENTSYNC` group.
  `[CODE]`/`[NEEDS-HUMAN]` (layout)
- **Staff or student end user** — **has no actor role in the traced code.** There is no self-service "connect
  your Exchange/Google account" flow, no OAuth consent screen, and no per-user toggle found anywhere. A
  person's calendar is synced only because an admin listed their `personid` against an external mailbox
  username in one setting value; the person themselves does nothing. This directly contradicts the natural
  reading of entity names like `SyncApplicationConnection` (singular, but it is one *shared* connection record
  for the whole institution, not one per end user). `[CODE]` — see Business rule 1 and the open question below.

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M10-001 | Provider dispatch | System | `ApplicationSyncFactory.GetSyncFactory` reads `SyncOperationContext.AppSyncProviderName` (`eApplicationSyncProviderName`: `MicrosofExchange` [sic] or `GoogleCalendar`) and reflection-loads the matching factory (`ExchangeSyncFactory` or `GoogleCalendarSyncFactory`), each of which builds the provider's `IExternalAppointmentManager` + `IApplicationSyncAdministrationManager` pair. | `[CODE]` `ApplicationSyncFactory.GetSyncFactory/GetExchangeSyncFactory/GetGoogleCalendarSyncFactory` | [CODE] |
| CW-M10-002 | Full two-way reconciliation ("slow sync") | System | For each configured sync user, loads **every** appointment on both sides across a date window, matches them up by mapping/identity, and for every unmatched or differing pair decides and queues the correcting action (create/update/delete on whichever side is behind). Runs in date "chunks" (see Business rule 6). | `[CODE]` `ICalendarSyncManager.DoSlowSync()/DoSlowSync(start,end)`, `CalendarSyncManager._DoSlowSync` | [CODE] |
| CW-M10-003 | Incremental two-way sync ("fast sync") | System | For each configured sync user, asks each side for only what **changed** since a saved per-user "sync state" token/timestamp, matches the changed items, and queues corrective actions — far cheaper than a full reconciliation, but only supported by Exchange (`SupportsFastSync()` returns `true` for Exchange, `false` for Google). | `[CODE]` `ICalendarSyncManager.DoFastSync`, `CalendarSyncManager._DoFastSync`, `IExternalAppointmentManager.SupportsFastSync` | [CODE] |
| CW-M10-004 | Change-detection / conflict resolution | System | `CheckAppointmentDiff` is the single arbiter of "who changed last" between a ClockWork appointment and its mapped external counterpart — see Business rule 2 for the full algorithm. | `[CODE]` `ClockWorkSyncAppointmentManager.CheckAppointmentDiff` | [CODE] |
| CW-M10-005 | Create a ClockWork appointment from an unmatched external appointment | System | When an external (Exchange/Google) appointment has no mapping row yet and isn't already pending, inserts a new row into `appointments`/`attendees`/`appointmentmemos` and records the new mapping; skipped if the external appointment is already cancelled. | `[CODE]` `eClockWorkExternalApplicationSyncActionType.CreateClockWorkAppointment` branch in `CalendarSyncManager.ExecuteSyncActions`, `ClockWorkSyncAppointmentManager.CreateClockWorkSyncAppointment` | [CODE] |
| CW-M10-006 | Create an external appointment from an unmatched ClockWork appointment | System | When a ClockWork appointment has no mapping row yet (and has at least one attendee), pushes it to the external calendar via the provider's `CreateAppointment`, then records the mapping; skipped if the ClockWork appointment is already cancelled. | `[CODE]` `eClockWorkExternalApplicationSyncActionType.CreateExternalAppointment` branch, `ExchangeAppointmentManager.CreateAppointment`/`GoogleCalendarAppointmentManager.CreateAppointment` | [CODE] |
| CW-M10-007 | Update the ClockWork appointment from an external change | System | When `CheckAppointmentDiff` says the external side changed last, converts it to ClockWork shape and updates the existing `appointments` row (date/time, cancelled, hidden, subject, location) plus attendees and memo. | `[CODE]` `eClockWorkExternalApplicationSyncActionType.UpdateClockWorkAppointment` branch, `ClockWorkSyncAppointmentManager.UpdateClockWorkSyncAppointment`, `ClockWorkSyncDAO.UpdateClockWorkSyncAppointment` | [CODE] |
| CW-M10-008 | Update the external appointment from a ClockWork change | System | When `CheckAppointmentDiff` says ClockWork changed last, rebuilds the external-shape appointment (preserving the existing Organizer) and calls the provider's `UpdateAppointment` — gated by delegate **Write** permission (CW-M10-014/015). | `[CODE]` `eClockWorkExternalApplicationSyncActionType.UpdateExternalAppointment` branch, `ExchangeAppointmentManager.UpdateAppointment`/`GoogleCalendarAppointmentManager.UpdateAppointment` | [CODE] |
| CW-M10-009 | Remove a ClockWork appointment via sync | System | "Delete" on the ClockWork side is implemented as a **cancel**, not a hard delete: `CancelClockWorkSyncAppointment` calls the ordinary appointment-cancel path with reason text `"Cancelled by Outlook Sync"` (visible in M05's cancel-reason/audit trail), then the mapping row is deleted. | `[CODE]` `eClockWorkExternalApplicationSyncActionType.DeleteClockWorkAppointment` branch, `ClockWorkSyncAppointmentManager.CancelClockWorkSyncAppointment` | [CODE] |
| CW-M10-010 | Remove an external appointment via sync | System | Calls the provider's `DeleteAppointment` (a real delete on Exchange/Google) and then deletes the mapping row. | `[CODE]` `eClockWorkExternalApplicationSyncActionType.DeleteExternalAppointment` branch, `ExchangeAppointmentManager.DeleteAppointment`/`GoogleCalendarAppointmentManager.DeleteAppointment` | [CODE] |
| CW-M10-011 | Find duplicate mappings: one external appointment, many ClockWork appointments | Admin/System (tooling, no caller found) | Scans the mapping table (joined to future-dated `appointments` rows) for an external `UniqueId2` that is mapped from more than one ClockWork appointment, loads each side, and returns the sets for review. | `[CODE]` `ICalendarSyncManager.FindDuplicateMappingsOneExternalMultipleClockWork`, SQL constant `QS_DUPLICATE_MAPPINGS_ONE_EXTERNAL_MULTIPLE_CLOCKWORK` | [CODE] |
| CW-M10-012 | Find duplicate mappings: one ClockWork appointment, many external appointments | Admin/System (tooling, no caller found) | Mirror of CW-M10-011 in the other direction. | `[CODE]` `ICalendarSyncManager.FindDuplicateMappingsOneClockWorkMultipleExternal`, SQL constant `QS_DUPLICATE_MAPPINGS_ONE_CLOCKWORK_MULTIPLE_EXTERNAL` | [CODE] |
| CW-M10-013 | Merge/clean up duplicate mappings (both directions) | Admin/System (tooling, no caller found) | Given the sets found above and a `doAction` flag, either just reports what *would* happen or actually acts: direction "one-CW-many-external" cancels the extra ClockWork appointments and deletes their mappings; direction "one-external-many-CW" deletes the extra external appointments and their mappings. Every attempted action is individually try/caught and reported back with `Completed`/`ErrorMessage`. | `[CODE]` `ICalendarSyncManager.MergeDuplicateMappingsOneClockWorkMultipleExternal/MergeDuplicateMappingsOneExternalMultipleClockWork` | [CODE] |
| CW-M10-014 | Exchange delegate-permission check | System | Resolves the shared delegate account's `DelegateFolderPermissionLevel` on a target user's Calendar folder via EWS `GetDelegates`, maps `Editor`→Read+Write, `Reviewer`/`Author`→Read, `None`/unset→None; if the delegate lookup itself is inconclusive or throws, **falls back to attempting a live read** (`FindAppointments`) and, if that succeeds, grants **Read+Write** anyway (see Pain points). Cached 24h per delegate+target pair. | `[CODE]` `ExchangeSyncAdministrationDAO.GetDelegatePermissionLevel`, `ExchangeSyncAdministrationManager.GetDelegatePermissionLevel` (cache) | [CODE] |
| CW-M10-015 | Google Calendar delegate/sharing permission check | System | Lists every calendar the service account can see (`CalendarList.List`) and maps each entry's Google `AccessRole` (`owner`/`writer`→Read+Write, `reader`/`freeBusyReader`→Read, else None) into a process-static lookup by calendar id; falls back to attempting a live `Events.List` read (granting Read+Write on success) only if the calendar isn't in that list. | `[CODE]` `GoogleCalendarSyncAdministrationV3DAO.GetDelegatePermissionLevel/LoadDelegateCalendarPermissions`, `DelegatePermissionAdapter.ToDelegatePermissionLevel` | [CODE] |
| CW-M10-016 | Calendar-sync license gating + notification | System | Every `DoSlowSync`/`DoFastSync` run first checks `GetCalendarSyncLicenseStatus` (per-provider product key: `"Outlook Calendar Sync"` or `"Sync between ClockWork and Google Calendar."`); if not `Licensed`, the whole run is skipped and (rate-limited to once/day via the `miscsafe` key/value store) an "invalid license" email is mail-merged and sent. | `[CODE]` `CalendarSyncManager.DoSlowSync/DoFastSync`, `ExchangeSyncAdministrationManager.GetCalendarSyncLicenseStatus`, Setting `CLOCKWORKAPPOINTMENTSYNC_InvalidLicenseEmail` | [CODE] |
| CW-M10-017 | Sync-user roster validation against licensed seat count | System | Before every run, `ValidateSyncUsers` drops (into `DisabledSyncUsers`) any configured user lacking both Read+Write delegate permission, then further drops any users beyond the number of licensed seats (`LicenseKeyInfo.NLicenses`), sending a (rate-limited weekly) "exceeded licences" email naming the affected user. | `[CODE]` `CalendarSyncManager.ValidateSyncUsers`, Setting `CLOCKWORKAPPOINTMENTSYNC_ExceededTotalSyncUserLicencesEmail` | [CODE] |
| CW-M10-018 | Admin-maintained sync-user roster | Admin | The list of which ClockWork people are synced is one XML-blob setting (`ClockWorkUsersToSync`) with a dedicated editor semantic (`SettingSemantic.CLOCKWORKSYNCUSERS` — implying a purpose-built list-editing grid in the settings UI, not a raw textbox), parsed into `personid` / `exchangeusername` (field name is literally "exchange" even for Google) / `syncisenabled` triples. | `[CODE]` `AppointmentSyncSettingsManager.ParseSyncUsers`, Setting `CLOCKWORKAPPOINTMENTSYNC_ClockWorkUsersToSync` | [CODE] |
| CW-M10-019 | One-time UniqueId2 backfill (Exchange only) | System | `FillUniqueId2FieldInDatabase`, gated by a one-shot flag (`eMiscCode.IsAppointmentSyncUniqueId2MappingFilled`), walks every mapping missing the newer `UniqueId2` identifier and re-resolves/fills it from Exchange; the Google implementation of the same interface method is a no-op (Google never needed a second id scheme). Every per-row failure is silently swallowed (empty `catch`). | `[CODE]` `ExchangeSyncAdministrationManager.FillUniqueId2FieldInDatabase`, `GoogleCalendarSyncAdministrationManager.FillUniqueId2FieldInDatabase` (no-op) | [CODE] |
| CW-M10-020 | ClockWork ↔ external appointment field translation | System | `ToExternalCalendarAppointment`/`ToClockWorkSyncAppointment`/`MergeWithAppointment` adapter extension methods (on the entities) translate between the two shapes; all-day detection uses two different fixed time-of-day heuristics on each side (ClockWork: 00:01–23:59; the point-of-contact 00:00–01:00 pattern from M05 is explicitly excluded from the sync change-feed query instead — see Business rule 5). | `[CODE]` `ClockWorkSyncAppointment`/`ExternalAppointment` adapter usage in `CalendarSyncManager.ExecuteSyncActions` | [CODE] |
| CW-M10-021 | Exchange EWS connection bootstrap | System | Builds one process-static `ExchangeService` using basic `WebCredentials` (the shared delegate username/password setting), a 30-minute timeout, and either EWS Autodiscover or an explicit endpoint URL depending on a setting; **always accepts any TLS certificate** (see Pain points). | `[CODE]` `SyncOperationContextAdapter.GetExchangeService` | [CODE] |
| CW-M10-022 | Google Calendar service-account connection bootstrap | System | Builds a `CalendarService` authenticated as a **service account** (not a per-user OAuth consent) from either a legacy `.p12` key file (hardcoded hardcoded passphrase `"notasecret"`, the Google-documented default) or a modern `.json` key file, scoped to `Calendar`+`CalendarReadonly`. | `[CODE]` `CalendarServiceAdapter.CreateGoogleCalendarService` | [CODE] |
| CW-M10-023 | Sync-relevant filtering | System | Three independent skip-filters applied before any comparison: `SkipPrivateAppointments`, `SkipAllDayAppointments`, and (fast sync only) `SkipRecurringAppointmentsInFastSync` (recurring masters are instead expanded into up to 30 days of individual occurrences unless this is set). | `[CODE]` `CalendarSyncManager._DoFastSync/_DoSlowSync`, `SyncApplicationSettings.Skip*` | [CODE] |
| CW-M10-024 | Settings catalog for calendar sync | Admin | ~24 settings under settings-Group `CLOCKWORKAPPOINTMENTSYNC`, with admin-facing titles/descriptions/defaults baked into the `Setting` enum itself (richer inline documentation than most settings groups) — see Permissions and settings below. | `[CODE]` `Common.Public/.../Entities/Settings/Setting.cs` lines ~415-473 | [CODE] |

## Business rules

1. **There is no per-user consent/connection flow; one shared identity accesses every configured person's
   calendar via delegate/impersonation rights.** For Exchange, one delegate username/password
   (`CLOCKWORKAPPOINTMENTSYNC_DelegateUserName`/`DelegatePassword`) must have been granted Editor/Reviewer
   delegate access on each target mailbox's Calendar folder by someone with Exchange admin rights (outside
   ClockWork entirely); for Google, one service account (identified by a `.p12`/`.json` key file) must have
   been granted access to each target calendar, either via domain-wide delegation or explicit calendar
   sharing (also outside ClockWork). ClockWork's own role in "connecting" a person is limited to adding their
   `personid`/external-mailbox-username pair to the admin-maintained roster setting (CW-M10-018). `[CODE]`
2. **Conflict resolution is last-write-wins by timestamp, with field-value and attendee-count fallbacks when
   timestamps are inconclusive.** `CheckAppointmentDiff` compares each side's current `LastModifiedTime`
   against the time recorded in the mapping row at last sync (±1 second tolerance): if **both** sides moved
   since the mapping was last updated, whichever has the *later* `LastModifiedTime` wins outright; if only one
   side moved, that side wins; if **neither** side's timestamp looks like it moved (e.g. a mapping that never
   recorded one), it falls back to comparing `IsCancelled`, start/end time (±1 minute) and `Location` — if any
   differ, the more-recently-modified side still wins; if those also match, it falls back once more to
   comparing how many *sync-roster* attendees each side lists (not total attendees) — a mismatch there is
   treated as a change by whichever side has *more* such attendees; only if every one of these comparisons
   agrees is the pair declared `AppointmentsAreEqual` (no action). This is the same decision function used by
   both slow sync (full field comparison) and, pre-filtered, by fast sync (`PreProcessChangesList` resolves
   "both sides reported a change for the same appointment in this window" the same way — later
   `LastModifiedDate` wins — before the heavier per-field comparison even runs). `[CODE]`
   `ClockWorkSyncAppointmentManager.CheckAppointmentDiff`, `CalendarSyncManager.PreProcessChangesList`
3. **"Delete" means different things on each side.** Deleting the ClockWork side of a mapped pair is
   implemented as a soft **cancel** with a fixed, sync-attributed reason (`"Cancelled by Outlook Sync"`),
   never a hard delete — the row and its history survive. Deleting the external side is a real delete against
   Exchange/Google. In both directions the mapping row itself is always hard-deleted once the action
   completes. `[CODE]` `ClockWorkSyncAppointmentManager.CancelClockWorkSyncAppointment`
4. **Creating a new mapping is guarded against duplicate inserts from a race, but only at the point of
   insert, not earlier.** `CreateClockWorkSyncAppointment` re-checks for an existing mapping by external id
   immediately before inserting and no-ops (returning the already-mapped id) if one exists; `ExecuteSyncActions`
   additionally validates the mapping's identifiers aren't all empty (`IsValidExternalMapping`) before
   persisting it. Earlier phases of the algorithm (`FigureOutSyncActions*`) also skip queuing a
   create-action if an equivalent one is already queued or an existing mapping is found — but these are
   same-process, same-run checks, not a database-level uniqueness constraint. `[CODE]`
5. **Point-of-contact pseudo-appointments (M05) are structurally excluded from the ClockWork change-feed query
   used by fast sync.** The `sp`-free inline SQL behind `LoadAppointmentChanges` explicitly filters out any
   row whose start/end times match the fixed `:00→:60`-minute pattern that M05 uses to mark a point-of-contact
   row — so point-of-contact entries are never candidates for push-to-external-calendar. All-day ClockWork
   appointments use a different, also-fixed pattern (00:01 start / 23:59 end) and are *not* excluded this way
   (they're excluded instead, optionally, by the `SkipAllDayAppointments` setting). `[CODE]`
   `ClockWorkSyncDAO.LoadAppointmentChanges` (`QS_CLOCKWORK_APP_CHANGES_FROM_DATE`)
6. **Slow sync always runs in fixed-size day "chunks," sequentially, even when invoked with no explicit
   range.** `DoSlowSync()` (no args) walks forward from today in `SyncIntervalInDays`-day windows,
   `SyncIntervalCount` times (defaults: 14 days × 2 = 4 weeks), calling `_DoSlowSync` once per chunk and
   logging+continuing past any chunk that throws — so a failure in week 2 does not prevent week 1 or week 3
   from running, but also does not retry week 2. `DoSlowSync(start,end)` (the explicit-range overload used by
   CW-M10-002's DAO constants and by the mapping-dedup finders) is not itself chunked. `[CODE]`
   `CalendarSyncManager.DoSlowSync`
7. **Fast sync's own delta query degrades, rather than fails, once the saved sync-state token is more than 8
   hours stale.** Both sides' `LoadAppointmentChanges` implementations check
   `LastSyncDateTime.AddHours(8) < DateTime.Now` (or `ClockWorkSyncState` being null) and, if true, silently
   call `ResetSyncState` to obtain a **fresh** baseline token instead of using the stale one — for Exchange
   this re-synchronizes the EWS sync-collection cursor from "now," for ClockWork it's simply
   `SELECT GETDATE()`. Either way, any change that happened in the stale window is not reported as a delta;
   a full slow sync is the only way such a change gets picked up. A second, independent 45-day threshold
   inside the ClockWork-side SQL switches the underlying change-log query from the lean
   `AppointmentsFastLoad` cache table (cross-ref M05's "fast load" feature, CW-M05-024) to scanning the full
   `appointments` table directly when the requested sync-state is older than 45 days. `[CODE]`
   `ExchangeAppointmentManager.LoadAppointmentChanges`, `ClockWorkSyncAppointmentManager.LoadAppointmentChanges`,
   `ClockWorkSyncDAO.LoadAppointmentChanges`
8. **A recurring master appointment is never synced as a single external-calendar item in fast sync — it is
   expanded into up to 30 days of individual occurrences (unless skipped by setting).** This is the one case
   where fast sync does more work per change than slow sync, which treats every instance uniformly. `[CODE]`
   `CalendarSyncManager.FigureOutFastSyncActionsForExternalCalendar`
9. **A non-licensed instance or an over-the-seat-count user is silently excluded from every run, not just
   warned once.** Both checks (CW-M10-016/017) re-run at the top of every `DoSlowSync`/`DoFastSync`/
   `ValidateSyncUsers` call; the notification emails are each independently rate-limited (license: 1/day,
   exceeded-seats: 1/week per affected user) via string-keyed timestamps in the generic `miscsafe` table, not
   a dedicated notification-log table. `[CODE]`
10. **[Confirmed via Phase 4 DB export] This module's primary (Outlook/Exchange) mechanism ran in production
    for years and went dormant on a specific date, rather than never having run at all.** The live
    `AppointmentMappingsClockWorkOutlook` table carries 83,236 rows of real mapping data (+85,198 in its
    `GlobalAppointmentId` variant, +2,036,750 archived) — a volume only a genuinely operating sync engine
    could produce — yet every single one of `ClockWorkLastModifiedDate`/`OutlookLastModifiedDate`'s values
    maxes out at **2020-09-29**. Nothing in this decompile explains why — no trigger of any kind was found
    either for the period when it evidently *was* running or for why it stopped — so whatever process drove
    it (Hangfire job, Windows Service, scheduled task) was entirely outside this code snapshot, and something
    about it (a credential/certificate expiry, an Exchange-side migration, a decommissioned server) ended on
    that date. `[CODE]` A structurally separate, much newer object family
    (`CalendarSync_ExternalAppointmentInfo`/`Attendees`, `proc_CalendarSync_*`) was added to this same
    database in January 2025 — see the "Second DB-confirmed finding" section above — but it is not evidence
    the *original* mechanism resumed; it reads as independent, newer infrastructure. `[CODE]`/`[NEEDS-HUMAN]`

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **ClockWorkSyncAppointment** (table `appointments`, the same table as M05) | AppointmentId | int (= Id) | Identity | required | |
| | StartDateTime / EndDateTime | DateTime | Window | required | |
| | AppointmentType | ClockWorkSyncAppType | Type id + description | optional | |
| | Location / Subtitle / Memo | string | Encrypted free text | optional | subtitle/location stripped of app-type prefix on re-sync |
| | IsCancelled / IsPrivate / IsAllDayEvent | bool | Lifecycle/visibility/shape flags | required | all-day = 00:01–23:59 heuristic |
| | LastModifiedTime | DateTime | Drives conflict resolution | required | from `lastdatemodified`/`dateadded` |
| | Attendees | List\<ClockWorkSyncAttendee\> | Who's on it | required | |
| | Mapping | ClockWorkExternalAppMapping | Link to the external side | optional | null until first synced |
| **ClockWorkSyncAttendee** (table `attendees`) | AttendeeId | int (= Id) | Identity | required | |
| | Attendee | ClockWorkSyncPersonBase | Person (id/first/last/student_no) | required | |
| | IsNoShow / MiscCode | bool / int | Carried through from M05's attendee model | optional | not used by sync logic itself |
| **ExternalAppointment** (provider-neutral shape) | UniqueId (= Id) | string | Provider item id (e.g. EWS ItemId / Google event id) | required | |
| | UniqueId2 | string | A second, more-stable identifier (Exchange only needed this historically) | optional | preferred comparison key |
| | LegacyGlobalAppointmentId | string | iCalUid-style global id | optional | fallback comparison key |
| | StartDate / EndDate | DateTime | Window | required | |
| | Subject / Memo / Location | string | Display fields | optional | |
| | Attendees | IList\<ExternalAttendee\> | Includes the organizer | required | |
| | Organizer | ExternalAttendee (derived) | First attendee tagged `EVENT_ORGANIZER`, else first attendee | derived | |
| | IsCancelled / IsPrivate / IsAllDayEvent / IsRecurring | bool | Lifecycle/shape flags | required | |
| | AppointmentType | ExternalAppointmentType | Single / Occurrence / Exception / RecurringMaster | required | |
| | Mapping | ClockWorkExternalAppMapping | Link to the ClockWork side | optional | |
| | LastModifiedTime | DateTime | Drives conflict resolution | required | |
| **ExternalAttendee** | Username (= Id) | string | Provider mailbox/account identifier | required | |
| | Name | string | Display name | optional | |
| | AttendeeType | eAttendeeType | Attendee vs. organizer | required | |
| | MailboxType | eMailboxType | Mailbox vs. Group (groups block editability — Business rule under CW-M10-014) | required | |
| | ResponseStatus | string | e.g. `"needsAction"` | optional | free-text, not an enum |
| | Self / Organizer / Optional | bool? | Provider RSVP-style flags | optional | |
| **ClockWorkExternalAppMapping** (table `AppointmentMappingsClockWorkOutlook` + `AppointmentMappingsClockWorkOutlookGlobalAppointmentId`) | ClockWorkAppointmentId | int | FK to `appointments` | required | |
| | ExternalApplicationUniqueAppointmentId (+`2`) | string | Provider id(s) | optional | table/column literally named "Outlook" for both providers |
| | ExternalApplicationGlobalAppointmentId | string | iCalUid-style id | optional | stored in the second lookup table |
| | ExternalApplicationMasterRecurrenceAppointmentId | string | Parent recurring-series id | optional | |
| | ClockWorkLastUpdatedDate / ExternalApplicationLastUpdatedDate | DateTime? | Snapshot of each side's `LastModifiedTime` as of last sync | optional | the two values `CheckAppointmentDiff` compares against |
| **SyncApplicationSettings** (built from Settings, cached process-wide) | SyncIsActive / FastSyncIsActive | bool | Master on/off per sync type | required | |
| | SyncConnection | SyncApplicationConnection | The one shared credential | required | |
| | SyncUsers / DisabledSyncUsers | List\<ClockWorkExternalApplicationSyncUser\> | The roster (CW-M10-018) | required | |
| | SyncIntervalInDays / SyncIntervalCount | int | Slow-sync chunking | required | default 14×2 |
| | SkipAllDayAppointments / SkipPrivateAppointments / SkipRecurringAppointmentsInFastSync | bool | Filters (CW-M10-023) | required | |
| | SlowSyncDayRunningTimeSchedule | IList\<TimeSpan\> | Times of day slow sync is meant to run | optional | parsed from a newline list; defaults to 12:00 and 20:00 — **not itself enforced as a trigger anywhere traced** |
| **SyncApplicationConnection** | UserCredentials | Credentials (Username/Password) | The Exchange delegate account | optional (Exchange) | |
| | ServiceCredentials | ServiceAccountCredentials (ClientId/Email/PKCS12 filename) | The Google service account | optional (Google) | |
| | ApplicationUrl / ApplicationVersion / UseAutoDiscoverUrl | string/string/bool | EWS endpoint config | optional | |
| **ClockWorkExternalApplicationSyncUser** | ClockWorkUser | PersonBase | Who (ClockWork side) | required | |
| | ExternalApplicationUsername | string | Who (provider side) | required | field literally named for Exchange |
| | SyncIsEnabled | bool | Roster membership | required | |
| **DuplicateAppointmentSyncMapping** (request/response shape, not persisted) | ClockWorkAppointments | IList\<ClockWorkSyncAppointment\> | The ClockWork side(s) of a found duplicate set | required | |
| | ExternalAppointments | IList\<ExternalAppointment\> | The external side(s) | required | |
| **ClockWorkExternalApplicationSyncAction** (in-memory only) | SyncAction | eClockWorkExternalApplicationSyncActionType | What to do | required | |
| | ClockWorkAppointment / ExternalAppointment | — | The two sides (either may be null) | optional | |
| **FastSync shapes** (`ClockWorkSyncAppointmentChange`, `ExternalSyncAppointmentChange`, their Request/Response pairs) | — | — | Lightweight delta records: id, change type, mapping, last-modified date, is-private/is-all-day flags | — | distinct from, and parallel to, the now-dead `SyncAppointmentChange`/`eSyncAppointmentChangeType` pair (Pain points) |

```mermaid
erDiagram
    CLOCKWORK_SYNC_APPOINTMENT ||--o{ CLOCKWORK_SYNC_ATTENDEE : "attendees (table: attendees)"
    CLOCKWORK_SYNC_ATTENDEE ||--|| CLOCKWORK_SYNC_PERSON_BASE : "attendee (table: people)"
    CLOCKWORK_SYNC_APPOINTMENT ||--|| CLOCKWORK_SYNC_APP_TYPE : "apptype"
    CLOCKWORK_SYNC_APPOINTMENT ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING : "Mapping"
    EXTERNAL_APPOINTMENT ||--o{ EXTERNAL_ATTENDEE : "Attendees (incl. Organizer)"
    EXTERNAL_APPOINTMENT ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING : "Mapping"
    CLOCKWORK_EXTERNAL_APP_MAPPING {
        int AppointmentMappingsClockWorkOutlookid PK
        int ClockWorkAppointmentId "nullable, FK to appointments by convention only"
        string OutlookGlobalAppointmentId "nullable"
        datetime ClockWorkLastModifiedDate "nullable; live rows max out 2020-09-29"
        datetime OutlookLastModifiedDate "nullable; live rows max out 2020-09-29"
        string UniqueId2 "nullable"
        string MasterRecurrenceAppointmentId "nullable"
    }
    CLOCKWORK_EXTERNAL_APP_MAPPING }o--|| CLOCKWORK_SYNC_APPOINTMENT : "ClockWorkAppointmentId (table: dbo.AppointmentMappingsClockWorkOutlook, 83236 rows, [CODE] no DB-level FK found)"
    CLOCKWORK_EXTERNAL_APP_MAPPING ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING_GLOBAL_ID : "OutlookGlobalAppointmentId = UniqueId (table: dbo.AppointmentMappingsClockWorkOutlookGlobalAppointmentId, 85198 rows)"
    DUPLICATE_APPOINTMENT_SYNC_MAPPING }o--o{ CLOCKWORK_SYNC_APPOINTMENT : "ClockWorkAppointments"
    DUPLICATE_APPOINTMENT_SYNC_MAPPING }o--o{ EXTERNAL_APPOINTMENT : "ExternalAppointments"
    CLOCKWORK_EXTERNAL_APPLICATION_SYNC_ACTION ||--o| CLOCKWORK_SYNC_APPOINTMENT : "ClockWorkAppointment"
    CLOCKWORK_EXTERNAL_APPLICATION_SYNC_ACTION ||--o| EXTERNAL_APPOINTMENT : "ExternalAppointment"
    SYNC_APPLICATION_SETTINGS ||--|| SYNC_APPLICATION_CONNECTION : "SyncConnection (one shared credential)"
    SYNC_APPLICATION_SETTINGS ||--o{ CLOCKWORK_EXTERNAL_APPLICATION_SYNC_USER : "SyncUsers / DisabledSyncUsers"
    CLOCKWORK_EXTERNAL_APPLICATION_SYNC_USER ||--|| CLOCKWORK_SYNC_PERSON_BASE : "ClockWorkUser"

    %% Second, newer DB-confirmed mechanism (created ~Jan 2025) — NOT part of this decompile's C# source.
    %% Shape-similar to EXTERNAL_APPOINTMENT/EXTERNAL_ATTENDEE above but a totally separate table family,
    %% naming convention and (as far as this decompile shows) code path. Drawn disconnected deliberately.
    CALENDARSYNC_EXTERNAL_APPOINTMENT_INFO {
        int ExtAppInfoId PK
        string ExtAppId "staging key, not a FK to anything in this decompile"
        string Subject
        varbinary Memo
        string Location
        datetime StartDate
        datetime EndDate
        bit IsPrivate
        bit IsRecurring
        bit IsAllDayEvent
        string Organizer
        datetime LastModifiedDate "purge key, see proc_CalendarSync_RemoveOldExternalAppointments"
    }
    CALENDARSYNC_EXTERNAL_APPOINTMENT_ATTENDEES {
        int ExtAppAttendeeId PK
        string ExtAppId "naming-convention link only, no DB FK"
        string AttendeeId
        string AttendeeName
        bit IsOrganizer
    }
    CALENDARSYNC_EXTERNAL_APPOINTMENT_INFO ||--o{ CALENDARSYNC_EXTERNAL_APPOINTMENT_ATTENDEES : "ExtAppId [CODE] naming-convention only, no DB-level FK found — both tables 0 rows live"
```
`CALENDARSYNC_EXTERNAL_APPOINTMENT_INFO`/`_ATTENDEES` are drawn with **no relationship at all** to
`EXTERNAL_APPOINTMENT`/`CLOCKWORK_EXTERNAL_APP_MAPPING` above — despite the strong naming/shape resemblance,
nothing in this decompile (code or schema) ties the two families together; see the "Second DB-confirmed
finding" section above. `[CODE]`

### Entity <-> table mapping

Confirmed against the live schema export (`FeatureMap/data-model/db-export/`):

| Entity | Table(s) | PK | Notes |
|---|---|---|---|
| ClockWorkSyncAppointment | `dbo.appointments` (shared with M05) | `AppointmentID` | Same physical table M05 owns; this module reads/writes it directly for create/update, and via `AppointmentManager.CancelAppointment` for cancel (Business rule 3). `[CODE]` |
| ClockWorkExternalAppMapping | `dbo.AppointmentMappingsClockWorkOutlook` (+ `dbo.AppointmentMappingsClockWorkOutlookGlobalAppointmentId`) | `AppointmentMappingsClockWorkOutlookid` (+ its own `...GlobalAppointmentIdid`) | **83,236 rows** (+**85,198** in the GlobalAppointmentId variant, +**2,036,750** in `_Archive`). No DB-level FK from `ClockWorkAppointmentId` to `appointments` was found (convention only) — confirmed via `02-foreign-keys.csv`. `ClockWorkLastModifiedDate`/`OutlookLastModifiedDate` max out at **2020-09-29** on every live row — see the dormant-since-2020 finding above. `[CODE]` |
| ExternalAppointment / ExternalAttendee | **No table in this decompile's traced code** — provider-neutral shapes materialized live from EWS/Google API calls, never persisted by this module except via the mapping table above. `[CODE]` | n/a | |
| *(new, second mechanism, unconnected)* — shape-equivalent to ExternalAppointment/ExternalAttendee | `dbo.CalendarSync_ExternalAppointmentInfo` / `dbo.CalendarSync_ExternalAppointmentAttendees` | `ExtAppInfoId` / `ExtAppAttendeeId` | See "Second DB-confirmed finding" above. **0 rows live in both**; no C# code anywhere in this decompile inserts into either. `[CODE]` |
| SyncApplicationSettings / SyncApplicationConnection / ClockWorkExternalApplicationSyncUser | Settings catalog only (`websettings2`, cross-ref M22) | n/a | No dedicated table — entirely Setting-value-driven, including the `ClockWorkUsersToSync` roster (XML blob, same anti-pattern as M05's `Channel` settings). `[CODE]` |
| Fast-sync per-user state tokens | `dbo.miscsafe` (generic key/value, cross-ref M22) | `safekey` | String-keyed (`ExSyncState:<username>`, `CWSyncState:<personid>`), not a dedicated table. `[CODE]` |

## Statuses and state machines

All 11 `AppointmentSync`-domain enums plus `GoogleSync`'s one enum, every value:

- **`eApplicationSyncProviderName`**: `MicrosofExchange` (sic — misspelled in source), `GoogleCalendar`. `[CODE]`
- **`eAttendeeType`**: `EVENT_ATTENDEE`, `EVENT_ORGANIZER`. `[CODE]`
- **`eClockWorkExternalApplicationAppointmentCompareResult`**: `AppointmentsAreEqual`, `ClockWorkChangedLast`,
  `ExternalApplicationChangedLast`. `[CODE]`
- **`eClockWorkExternalApplicationSyncActionType`**: `Unknown`, `DoNothing`, `CreateClockWorkAppointment`,
  `CreateExternalAppointment`, `UpdateClockWorkAppointment`, `UpdateExternalAppointment`,
  `DeleteClockWorkAppointment`, `DeleteExternalAppointment`. (`Unknown`/`DoNothing` are never actually
  constructed by `FigureOutSyncActions*`/`FigureOutFastSyncActions*` — only the six concrete action values are
  ever queued; `ExecuteSyncActions` explicitly no-ops on `DoNothing` as a defensive branch.) `[CODE]`
- **`eDuplicateAppointmentSyncMappingAction`**: `Unknown`, `CancelledClockWorkAppointment`, `DeletedMapping`,
  `DeletedExternalAppointment`. `[CODE]`
- **`eMailboxType`**: `Mailbox`, `Group`. `[CODE]`
- **`eSyncAppointmentChangeType`**: `Unknown`, `Added`, `Modified`, `Deleted`. **Confirmed dead** — this enum
  and its carrier entity (`SyncAppointmentChange`) have zero references anywhere outside their own declaring
  file; superseded by the FastSync-namespace pair below. `[CODE]`
- **`eSyncAppointmentComparisonIdType`**: `ClockWorkAppId`, `GlobalAppId`, `UniqueId`, `UniqueId2` — the
  ordered identity-comparison workflow each provider manager declares (Exchange non-recurring:
  UniqueId2→UniqueId→GlobalAppId; Exchange recurring: UniqueId2→UniqueId; Google non-recurring: UniqueId only;
  Google recurring: ClockWorkAppId→UniqueId). `[CODE]`
- **`DelegatePermissionLevel`** (`[Flags] : byte`): `None` = 0, `Read` = 1, `Write` = 2 (combined `Read|Write`
  = 3 is used throughout but has no named member). `[CODE]`
- **`ExternalAppointmentType`**: `Single`, `Occurrence`, `Exception`, `RecurringMaster`. `[CODE]`
- **`eAppointmentSyncChangeType`** (in the `FastSync` sub-namespace, distinct from the dead
  `eSyncAppointmentChangeType` above): `Added`, `Modified`, `Deleted` — mirrors the database's
  `howModifiedCode` convention (0 = Added/new-row, 2 = Deleted/cancelled-or-archived, else = whatever
  `appointmentsmodifieddates.howModifiedCode` recorded). `[CODE]`
- **`eEventEntryVisibility`** (`GoogleSync`'s only member): `Confidential`, `Private`, `Public`, `Default`.
  **Confirmed dead** — zero references anywhere in the decompile outside its own declaring file; the entire
  1-file `GoogleSync` entity domain is unused. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> BothSidesMapped : appointment has a mapping on both sides
    [*] --> OnlyOneSideHasIt : appointment unmapped, seen on one side only

    BothSidesMapped --> CheckAppointmentDiff
    CheckAppointmentDiff --> AppointmentsAreEqual : neither side materially changed
    CheckAppointmentDiff --> ClockWorkChangedLast : CW changed (alone, or more recently than external)
    CheckAppointmentDiff --> ExternalApplicationChangedLast : external changed (alone, or more recently than CW)

    AppointmentsAreEqual --> DoNothing
    ClockWorkChangedLast --> UpdateExternalAppointment : CW side not cancelled
    ClockWorkChangedLast --> DeleteExternalAppointment : CW side cancelled
    ExternalApplicationChangedLast --> UpdateClockWorkAppointment : external side not cancelled
    ExternalApplicationChangedLast --> DeleteClockWorkAppointment : external side cancelled

    OnlyOneSideHasIt --> CreateClockWorkAppointment : seen only externally, external not cancelled, no existing mapping/pending action
    OnlyOneSideHasIt --> CreateExternalAppointment : seen only in ClockWork, CW not cancelled, has attendees, no existing mapping/pending action
    OnlyOneSideHasIt --> DoNothing : already mapped or already queued elsewhere (race guard) or cancelled-so-skip

    UpdateExternalAppointment --> MappingTimestampsRefreshed
    UpdateClockWorkAppointment --> MappingTimestampsRefreshed
    CreateClockWorkAppointment --> MappingCreated
    CreateExternalAppointment --> MappingCreated
    DeleteExternalAppointment --> MappingDeleted
    DeleteClockWorkAppointment --> MappingDeleted : (ClockWork side is only *cancelled*, not hard-deleted)
```

## Workflows

**Slow sync (full reconciliation, run per date-chunk):**
```mermaid
flowchart TD
    A[DoSlowSync chunk: syncStart..syncEnd] --> B[License check: GetCalendarSyncLicenseStatus]
    B -->|not Licensed| B1[Send rate-limited invalid-license email, abort]
    B -->|Licensed| C[FillUniqueId2FieldInDatabase, ValidateSyncUsers]
    C --> D[LoadExternalAppointments for every roster user, in range]
    C --> E[LoadClockWorkAppointments for every roster user, in range]
    D --> F[Resolve/refresh mappings; detect rotated external unique ids via LegacyGlobalAppointmentId]
    E --> F
    F --> G[FigureOutSyncActionsForClockWork: for each mapped CW appt, diff or queue create/delete]
    F --> H[FigureOutSyncActionsForExternalCalendar: for each mapped external appt, diff or queue create/delete]
    G --> I[ExecuteSyncActions: push/pull, write mapping table]
    H --> I
    I --> J[Log counts; move to next chunk]
```

**Fast sync (incremental, Exchange only):**
```mermaid
flowchart TD
    A[DoFastSync] --> B{ExternalAppointmentManager.SupportsFastSync?}
    B -->|No - Google| Z[Log 'not supported', abort]
    B -->|Yes - Exchange| C{FastSyncIsActive setting + Licensed?}
    C -->|No| Z2[Abort / send invalid-license email]
    C -->|Yes| D[ValidateSyncUsers]
    D --> E[Per roster user: load external changes since saved ExSyncState token]
    D --> F[Per roster user: load ClockWork changes since saved CWSyncState token]
    E --> G[Apply Skip filters: private, all-day]
    F --> G
    G --> H[Split into: common changes both sides / CW-only / external-only]
    H --> I[PreProcessChangesList: for common changes, keep only the more-recently-modified side]
    I --> J[FigureOutFastSyncActionsForExternalCalendar: Added recurring masters expand to 30 days of occurrences]
    I --> K[FigureOutFastSyncActionsForClockWorkCalendar]
    J --> L[ExecuteSyncActions]
    K --> L
    L --> M[Save new ExSyncState / CWSyncState tokens to miscsafe]
```

**Duplicate-mapping find and merge (administrative tooling, no caller found):**
```mermaid
flowchart TD
    A[FindDuplicateMappingsOne*] --> B[SQL: group mappings by UniqueId2 / by ClockWorkAppointmentId having count > 1, for future-dated appointments]
    B --> C[Load both sides for each duplicate group]
    C --> D[Return DuplicateAppointmentSyncMapping sets for review]
    D --> E{doAction?}
    E -->|false, report only| F[Return proposed DuplicateAppointmentSyncMappingAction list, Completed=false]
    E -->|true| G[One-CW-many-external: cancel extra CW appointments + delete their mappings]
    E -->|true| H[One-external-many-CW: delete extra external appointments + delete their mappings]
    G --> I[Return action list with Completed/ErrorMessage per item]
    H --> I
```

## Notifications and documents

Two mail-merge-templated emails, both sent through the shared `TPMailMan`/MailBee engine (M17), both
rate-limited via timestamp strings in the generic `miscsafe` key/value table rather than a dedicated log:
- **Invalid/expired license** (`CLOCKWORKAPPOINTMENTSYNC_InvalidLicenseEmail`) — sent at most once/day,
  whenever a sync run finds the calendar-sync product key not `Licensed`. Recipient resolved from web-settings
  placeholders in the template itself (`#~value`websettingid=...~#`), not a fixed address. `[CODE]`
- **Exceeded sync-user licence count** (`CLOCKWORKAPPOINTMENTSYNC_ExceededTotalSyncUserLicencesEmail`) — sent
  at most once/week per affected user, naming the dropped user's email, how many users are currently active,
  and the total licensed seat count. `[CODE]`

No appointment-level email (create/update/cancel) is sent by this module itself — any reminder email a synced
appointment triggers is M09's `AppointmentsReminder` mechanism, out of scope here, keyed off the appointment
row this module writes.

## Permissions and settings

No sync-specific user permission flag was found anywhere in the traced code (cross-ref M02 for the general
permission system) — gating is purely: (a) whichever generic admin permission already protects the settings
screen; (b) the per-provider license check (CW-M10-016); (c) the Exchange/Google delegate permission actually
granted to the shared service identity outside ClockWork.

All settings live under Settings-Group `CLOCKWORKAPPOINTMENTSYNC` (id 290000), confirmed from the `Setting`
enum's own inline admin-facing metadata:

| Setting | Sub-group | Semantic | Default | Purpose |
|---|---|---|---|---|
| `AppointmentSyncIsActive` | _Main settings | BOOLEAN | true | Master on/off for slow sync |
| `AppointmentFastSyncIsActive` | Advanced Outlook settings | BOOLEAN | true | On/off for fast sync |
| `ConnectToExchangeServer` | _Exchange settings | BOOLEAN | true | Documented as "connect to Exchange Server vs. local Outlook instance" — **confirmed unread by any code in this pass; the "local Outlook" mode has no traced implementation** |
| `ServerUrl` | _Main settings | TEXT | "" | EWS endpoint or (per its own description) Google base URL |
| `ServerVersion` | _Main settings | TEXT | "Exchange2007_SP1" | `ExchangeVersion` enum name |
| `UseAutodiscoverUrl` | Advanced settings | BOOLEAN | false | EWS Autodiscover vs. explicit URL |
| `DelegateUserName` / `DelegatePassword` | _Main settings | TEXT / PASSWORD | "" | The one shared Exchange delegate credential |
| `GoogleServiceAccountEmail` / `GoogleServiceAccountClientId` / `GoogleServiceAccountPKCS12Filename` | (Google) | TEXT | — | The one shared Google service-account identity |
| `ClockWorkUsersToSync` | Sync settings | CLOCKWORKSYNCUSERS (dedicated roster editor) | "" | The admin-maintained sync roster (CW-M10-018) |
| `SyncFequency` [sic] | Advanced Google settings | INTEGER | 30 | Minutes between runs — **not read by any scheduler traced in this decompile** (see major finding) |
| `SyncChunkDayCount` / `SyncChunkIterationCount` | Advanced settings | INTEGER | 14 / 2 | Slow-sync chunking (Business rule 6) |
| `PagingSize` | Advanced settings | INTEGER | 25 | EWS result page size |
| `SkipAllDayAppointments` / `SkipPrivateAppointments` / `SkipRecurringAppointmentsInFastSync` | Advanced (various) | BOOLEAN | false | Filters (CW-M10-023) |
| `ShowNonExternalApplicationUsersInExternalAppointmentMemo` | _Main settings | BOOLEAN | false | Whether non-synced attendees' names leak into the pushed external appointment's memo |
| `ExceededTotalSyncUserLicencesEmail` / `InvalidLicenseEmail` | Advanced settings | EMAIL_TEMPLATE | (full templates) | Notifications (above) |
| `LastModifiedTime` / `LastSyncDate` | (hidden) | DATETIME | — | **Defined and marked internal, but confirmed never read or written anywhere in the traced code** — likely vestigial; the engine actually tracks per-user state via `miscsafe` keys instead |

No row exists for `FastSyncFrequency`/`TimeToWaitBeforeStartNewFastSyncInMinutes` or
`SlowSyncDayRunningTimeSchedule` in the `Setting` enum excerpt read, even though `SyncApplicationSettings`
has fields for them (`CLOCKWORKAPPOINTMENTSYNC_FastSyncFrequency` is read by
`AppointmentSyncSettingsManager` — the enum excerpt above is not necessarily exhaustive past line ~473;
treat the setting list as representative, not guaranteed-complete). `[CODE]`/`[NEEDS-HUMAN]`

## Integrations and jobs

- **Microsoft Exchange** via `Microsoft.Exchange.WebServices` (EWS Managed API): `ExchangeService`,
  `GetDelegates`, `FindAppointments`, EWS sync-collection tokens (via `ResetSyncState`/the `SyncState`
  string). Real, confirmed third-party calls — not a stub. `[CODE]`
- **Google Calendar API v3** via `Google.Apis.Calendar.v3`/`Google.Apis.Auth.OAuth2`: `CalendarService`,
  `Events.List`/`Events.Get` (via the DAO), `CalendarList.List`, `ServiceAccountCredential`. Real, confirmed
  third-party calls — not a stub. `[CODE]`
- **Licensing** (`LicensingManager`/`LicenseKeyInfo`/`ProductLicenseState`: `NoneLicense`, `OutdatedLicense`,
  `NotValidLicense`, `Licensed`) — cross-ref M22; this module is the only one seen so far to gate *itself*
  behind a named, per-feature product key rather than a generic app-wide license. `[CODE]`
- **Jobs/triggers — not found in this decompile, and [CONFIRMED by Phase 4 DB export] not running since
  2020-09-29.** See the headline finding above: no Hangfire job type, no `ServerExecutingContext` timer, no
  WCF-exposed "run sync now," and no UI button anywhere in this decompile calls `DoFastSync`/`DoSlowSync`. The
  `SyncFequency`/`FastSyncFrequency`/`SlowSyncDayRunningTimeSchedule` settings exist and are parsed into
  `SyncApplicationSettings`, strongly implying a scheduler was intended to read them, but no such scheduler
  was located — and the live mapping-table timestamps confirm whatever did call it stopped on that date, not
  merely that this decompile's snapshot doesn't capture it. `[CODE]`/`[NEEDS-HUMAN]`
- **A second, newer, differently-shaped external-appointment mechanism was added to this live database in
  January 2025** (`proc_CalendarSync_DeleteExternalAppointmentBackup`/`RemoveOldExternalAppointments`,
  `CalendarSync_ExternalAppointmentInfo`/`Attendees`) — four and a half years after the original sync went
  quiet, and confirmed absent from this decompile's C# source and from its vendor self-update script bundle
  alike. Both staging tables read 0 rows at export time, which is consistent with either an actively-cycling
  process (rows created and purged within the same day by design) or with provisioned-but-never-activated
  infrastructure — row counts alone cannot tell the two apart. See "Second DB-confirmed finding" above.
  `[CODE]`/`[NEEDS-HUMAN]`

## DB objects referenced

| Object | Type | Read/Write | Notes |
|---|---|---|---|
| `appointments` | table | R/W | Shared with M05; sync inserts/updates rows directly (not through M05's manager for create/update, though cancel does go through `AppointmentManager.CancelAppointment`) |
| `attendees` | table | R/W | Shared with M05/M01 |
| `appointmentmemos` | table | R/W | Shared with M05 |
| `appointmentsmodifieddates` | table | R | Change log keyed by `howModifiedCode`; feeds fast sync's ClockWork-side delta query |
| `AppointmentsFastLoad` | table | R | Shared with M05's "fast load" cache (CW-M05-024); used by the delta query only when the sync-state is within 45 days |
| `archive_appointments` / `archive_attendees` | tables | R | Shared with M21; consulted so a hard-deleted ClockWork appointment still shows up as a "Deleted" change |
| `peoplegroups`, `people` | tables | R | Shared with M01; `people` supplies attendee display names |
| `AppointmentMappingsClockWorkOutlook` | table | R/W | **The** mapping table (columns literally use "Outlook" naming for both providers) |
| `AppointmentMappingsClockWorkOutlookGlobalAppointmentId` | table | R/W | Secondary lookup: provider UniqueId ↔ iCalUid-style GlobalAppointmentId |
| `miscsafe` | table | R/W | Generic key/value store (cross-module); this module uses it for fast-sync per-user state tokens (`ExSyncState:<username>`, `CWSyncState:<personid>`) and notification-email throttling |
| `sp_AppSync_LoadAppointmentSync` | stored procedure | R | Loads one ClockWork sync appointment by id. Confirmed body: joins `appointments`→`AppointmentMemos`/`AppointmentTypes`/`AppointmentLastModifiedDate`/`AppointmentMappingsClockWorkOutlook`/`...GlobalAppointmentId`. Created 2015-10-29, never altered since. `[CODE]` |
| `sp_AppSync_LoadAppointmentsSync` | stored procedure | R | Bulk load by person ids + date range; 120s command timeout (cross-ref Pain points). **Confirmed body detail, not previously documented:** it has the exact same fast-load cutoff branch as M05's `LoadAppointments`/`LoadAppointmentsFastLoad` (CW-M05-024) — reads `miscsafedate`'s single `AppFastLoadCutoffDate` row and, if the requested start date is on/after it, joins `AttendeesFastLoad`/`AppointmentsFastLoad`/`AppointmentMemosFastLoad` instead of the live tables. So M10's own slow-sync load is subject to the same partially-stale cache M05 documents (workshop/course sub-tables of that cache are 0 rows — a slow-sync run touching a workshop appointment within the cutoff window would read it back with no workshop link). `[CODE]` |
| *(new, found via complete proc/view/function list, not previously documented)* `proc_CalendarSync_DeleteExternalAppointmentBackup` | stored procedure | W (delete) | Deletes one row (by `ExtAppId`) from `CalendarSync_ExternalAppointmentAttendees`/`CalendarSync_ExternalAppointmentInfo`. Created 2025-01-09, `proc_` naming (unique in this database). See "Second DB-confirmed finding" above. `[CODE]` |
| *(new)* `proc_CalendarSync_RemoveOldExternalAppointments` | stored procedure | W (delete) | Purges rows from the same two tables older than 24h by `LastModifiedDate`. Created 2025-01-09. `[CODE]` |
| *(new)* `CalendarSync_ExternalAppointmentInfo` / `CalendarSync_ExternalAppointmentAttendees` | tables | — (no traced writer) | Staging tables for the second mechanism above. 0 rows live. `[CODE]` |
| *(found, orphaned — cross-ref M05)* `LoadAppointmentsSync` (bare, no `sp_`/`AppSync_` prefix) | stored procedure | — (no caller found) | Near-identical shape to `sp_AppSync_LoadAppointmentSync`'s non-fast-load branch, plus a point-of-contact exclusion filter neither `sp_AppSync_*` proc has. Created 2013-04-05 (one edit, 2015-05-06) — **predates** the `sp_AppSync_*` pair (created 2015-10-29) by ~2.5 years. Read in full; no caller found anywhere in this decompile. Most likely an abandoned early prototype of the sync load query, superseded before the properly-namespaced pair was built, never dropped. `[CODE]`/`[INFERRED]`

## UI entry points

No dedicated screen was found anywhere in this decompile for connecting a calendar, running a sync, or
reviewing duplicate mappings. The only UI surface this module's settings are known to be reachable from is
the generic admin settings editor:
- `ClockWorkWeb/admin/settings/admin_settings_Default.cs` (+ `admin_settings_AppSettingsMaster.cs`) — Admin —
  generic settings list/editor, filterable to the `CLOCKWORKAPPOINTMENTSYNC` group; the `ClockWorkUsersToSync`
  setting has its own editor semantic (`CLOCKWORKSYNCUSERS`) implying a dedicated roster-grid control exists
  inside it. Layout = `[NEEDS-HUMAN]`. `[CODE]` (class exists) / `[NEEDS-HUMAN]` (layout, and whether this
  group is actually exposed there today)
- No equivalent found in the WinForms client (`ClockWorkAPI`), `ClockWorkController`, or `ClockWorkWebAPI`.
  `[CODE]` (absence confirmed by repo-wide grep)

## Open questions `[NEEDS-HUMAN]`

1. **[RESOLVED — reframed, not closed — by Phase 4 DB export]** Is calendar sync actually running at this
   institution today, and if so, what triggers it? No WCF contract, DTO, Hangfire job, timer, or UI caller of
   any kind was found for `CalendarSyncManager`/`DoFastSync`/`DoSlowSync` anywhere in this decompile — that
   part stands. **What's now settled: the original Outlook/Exchange sync was not a dead-on-arrival feature —
   it demonstrably ran for years and stopped on 2020-09-29** (`AppointmentMappingsClockWorkOutlook`'s 83,236
   live rows all have `ClockWorkLastModifiedDate`/`OutlookLastModifiedDate` maxing out that day). **What's now
   newly open instead: a second, structurally unrelated external-appointment mechanism
   (`CalendarSync_ExternalAppointment*`/`proc_CalendarSync_*`) was added to this same database in January
   2025** — confirm with staff/IT (a) what changed on 2020-09-29 for the original mechanism, and (b) what the
   January 2025 objects are for and whether they're currently wired to anything (they read 0 rows at export
   time, which doesn't resolve whether they're active).
2. If either mechanism is running: **who currently holds the shared Exchange delegate account's credentials
   and the Google service-account key file**, and is the roster (`ClockWorkUsersToSync`) actually
   populated/maintained? If nobody remembers configuring this, it may have been set up once and left running
   (or left broken) with no admin UI currently pointed at it.
3. **Does the institution actually use Exchange, Google, both, or neither** for staff mailboxes today? This
   determines whether the dead `GoogleSync`/`eEventEntryVisibility` code and the "Outlook"-named database
   schema are purely vestigial or whether Google support was simply never finished being adopted.
4. Is the `ConnectToExchangeServer` ("local Outlook instance") mode a genuinely offered alternative that
   staff use, or is it leftover from an even older on-premise/COM-interop design that predates the current
   pure-EWS implementation? No code path for "local Outlook" was found.
5. Was a self-service "connect your calendar" experience ever planned or available in an earlier version
   (the entity name `SyncApplicationConnection` and the brief's own framing both suggest this might have been
   the intent), or has this always been purely admin-provisioned?
6. **[NEW]** What product/process actually owns `CalendarSync_ExternalAppointmentInfo`/`Attendees` and the two
   `proc_CalendarSync_*` cleanup procedures? They postdate this decompile's own self-update script bundle
   (confirmed absent from `Common.Core.Updates/Resources/UpdateResources.resx`), use a naming convention
   (`proc_`/`CalendarSync_Prefix`) found nowhere else in the database, and have no C# caller in this codebase
   — strongly suggesting either a newer ClockWork release not captured here, or a bespoke script/service
   added directly against the database. Given they shape-mirror `ExternalAppointment`/`ExternalAttendee`
   almost exactly, confirm whether this is a planned replacement for the 2020-dormant Outlook sync, and if so,
   whether it's actually been turned on.

## Pain points and improvement ideas

Observations from the code, not recommendations:

- **The entire feature has no discoverable trigger.** Beyond being unreachable from any UI, there is no
  evidence in this decompile of *anything* calling the sync engine on a schedule — the settings for sync
  frequency (`SyncFequency`, `FastSyncFrequency`, `SlowSyncDayRunningTimeSchedule`) are defined, parsed into
  `SyncApplicationSettings`, and then never consulted by any scheduler found in the source.
- **TLS certificate validation is unconditionally disabled for all Exchange EWS traffic.**
  `SyncOperationContextAdapter.GetExchangeService` sets
  `ServicePointManager.ServerCertificateValidationCallback` to a lambda that always returns `true` — any EWS
  endpoint, including one impersonated by an attacker, is implicitly trusted. Security-relevant; flag for review.
- **A failed delegate-permission *lookup* silently becomes Read+Write via a fallback "can I read it" probe.**
  Both `ExchangeSyncAdministrationDAO.GetDelegatePermissionLevel` and the Google equivalent treat "I was able
  to read a few appointments from this calendar" as proof of *write* access too, not just read — on Exchange
  this fallback also fires inside a broad outer `catch (Exception)`, so a transient EWS error on the
  permission check, followed by a successful one-off read, is enough to grant Write.
- **The Google p12 key-file passphrase is hardcoded** (`"notasecret"` — Google's own documented default for
  that format), which is fine *because* it's Google's public default, but worth noting next to the TLS
  finding above as part of the same "crypto/identity shortcuts" pattern in this module.
- **Three different per-user/per-sync "last state" stores, none of them the `Setting` fields that look
  purpose-built for it.** Fast sync's own cursor lives in the generic `miscsafe` key/value table
  (string-keyed by username/personid), while `CLOCKWORKAPPOINTMENTSYNC_LastModifiedTime`/`LastSyncDate` are
  defined in the Setting catalog, hidden from the admin UI, and never actually read or written by any traced
  code — likely a leftover from an earlier, simpler single-global-state design before per-user fast sync was
  built.
- **A dead duplicate enum/entity pair**: `SyncAppointmentChange`/`eSyncAppointmentChangeType` (top-level
  `AppointmentSync` namespace) is a near-exact duplicate of the live `FastSync.ClockWorkSyncAppointmentChange`/
  `ExternalSyncAppointmentChange`/`eAppointmentSyncChangeType` trio, with zero references anywhere — almost
  certainly an earlier draft of the fast-sync shape, left in place after the real one was built alongside it
  instead of replacing it.
- **The entire `GoogleSync` entity domain (`eEventEntryVisibility`) is dead code** — defined, never
  referenced. Combined with the Google provider otherwise being fully implemented (real Calendar API v3
  calls), this specific enum looks like a planned-but-dropped feature (controlling the pushed event's
  visibility) rather than evidence Google support itself is incomplete.
- **Every per-row exception inside `_DoFastSync`'s per-user loop, and inside `FillUniqueId2FieldInDatabase`'s
  per-mapping loop, is caught and silently discarded** (`catch (Exception ex) { }`, no logging) — a sync
  failure for one user/mapping produces no diagnostic trail at all, only an absence of expected log lines.
- **The mapping table's schema is permanently Exchange-flavoured.** `AppointmentMappingsClockWorkOutlook`/
  `AppointmentMappingsClockWorkOutlookGlobalAppointmentId` and their `Outlook*`-prefixed columns are used
  unchanged for Google Calendar mappings too — functionally fine (since the DAO/mapper layer abstracts it)
  but a maintenance trap for anyone reading the database directly.
- **`sp_AppSync_LoadAppointmentsSync` runs with a 120-second command timeout** (`CommandOverrideSettingsTimeout120`),
  the only query in this module given an extended timeout — suggests this bulk load has been observed to run
  slowly in practice, consistent with it joining/decrypting attendee and memo data for every synced person's
  appointments in a date range in one call.
- **A vestigial, always-false-feeling local variable**: the attendee-upsert SQL in `ClockWorkSyncDAO`
  (`UpdateSyncAttendees`) declares and sets a `@rm bit` flag (checking `peoplegroups` group id 3 membership)
  that is never referenced anywhere else in the same statement — dead T-SQL left over from a removed branch.
