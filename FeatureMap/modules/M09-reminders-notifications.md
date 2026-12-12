# M09: Reminders, notifications and alerts

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{AlertTrigger,AppointmentsReminder,
Communications,Notifications,DropBox,Tasks}`, `Common.Core/TechnoPro/Common/Core/{AlertTrigger,
AppointmentsReminder,Communications,Tasks}`, `Common.ICore/ICore/{AlertTrigger,AppointmentsReminder,
Communications,Tasks}`, `Common.DAO`+`Common.DAO.Impl` `{AlertTrigger,AppointmentsReminder,Communications,
Tasks}` subfolders, `ClockWorkServer.Contracts` (`IAlertTrigger`, `IAppointmentsReminder`, `IMessaging`,
`ITask`, `ITaskGroup` + their DTO/root-namespace types), `ClockWorkServer.Common.Services.Impl`
(`AlertTriggerServiceManager`, `AppointmentsReminderServiceManager`, `TaskServiceManager`,
`TaskGroupServiceManager` — **no `IMessaging` implementation exists anywhere in the decompile**, see Key
finding below), `ClockWorkServer.Client.Messaging.Core` (`MessagingManager` + adapters),
`ClockWorkServer.Client.CallbackContracts` (`MessagingCallback`), `Common.ClientManager.Notifications`
(`ClientNotificationManager`, `AppointmentsReminderNotificationManager`, and the sibling
AppointmentNotifications/AlternateFormatNotifications/MultiUserSimultaneousAccess managers that share the
same transport, noted but not owned by this module), `Common.ClientManager.Core`+`ICore`+
`Common.Rest.ClientManager.Core` `{AlertTrigger,AppointmentsReminder,Tasks}` client-manager layers,
`Common.Converter/AlertTriggers` (serializer), `Common.Core.Mappers` (`InstantMessageMapper`,
`AttachmentInfoMapper`, `DropBoxUserMapper`, `AttachmentFileMapper` — the DropBox⇄Messaging binding
evidence), `ClockWorkServer.Core.Impl/ServerExecutingContext` (the reminder timer),
`Common.Core.Jobs/ExecutingJobs/ClockWorkServerEmailReminderJob`, `Common.Core/Cards/CardManager` (cross-ref
only), `Common.Public/.../Entities/Cards/eCardType`. Searched for UI callers across the whole decompile
(`ClockWorkWeb` 394 files, `ClockWorkWebAPI` 125 files, `ClockWorkAPI` 155 files, `DynamicScreens` 144
files, `ReportFunctions` 92 files) — results below. | Coverage: 28 of 28 WCF service operations mapped
across the 5 service contracts in scope (`IAlertTrigger` 2, `IAppointmentsReminder` 3, `IMessaging` 8,
`ITask` 11, `ITaskGroup` 4). `Communications` confirmed to have **no WCF contract or DTO at all**
(Entities + Core + DAO only). `Notifications` confirmed to have **no WCF contract, no DTO, no Core manager,
no DAO, and no dashboard-card loader** (Entities only — pure unimplemented scaffolding).

**Phase 4 addendum**: folded in confirmed evidence from a read-only export of the *live* production database
(`FeatureMap/data-model/db-export/`) — live schema (`01-tables-and-columns.csv`, `02-*-keys.csv`,
`03-indexes.csv`), the complete live object list (`04-all-procedures-views-functions.csv`), stored procedure
bodies (`05-object-definitions*.json`), and row-count/last-modified usage signals (`06-row-counts.csv`,
`07-last-modified-dates.csv`), cross-checked where useful against the C# source already read above. This
confirmed `Communications`' absence from the live database outright, found a real-but-still-orphaned DAO/Core
layer for `DropBox` that the original pass missed, and settled the `sp_LoadAppointmentsReminder`/
`sp_ChangeAppointmentsReminderStatus` open questions definitively. Each new/corrected finding below is marked
`[CODE: <object>]`.

## Key finding: this module is the clearest concentration of the "fully-built, zero-caller" pattern found anywhere in Clockwork so far

Four of this module's six sub-domains — `AlertTrigger`, `AppointmentsReminder`, `DropBox`/`IMessaging`, and
`Tasks` — each have a **complete, professional-grade modern layered stack** (entity → DAO → Core manager →
WCF contract → server `ServiceManager` → WCF-through-server client manager → REST client manager), yet a
project-wide search found **zero callers of any of it** in either real UI project (`ClockWorkWeb`,
`ClockWorkAPI`) or in the WinForms tooling (`DynamicScreens`, `ReportFunctions`). This is a stronger and more
widespread instance of the pattern the project brief flagged, concentrated entirely in one module:

- **`AlertTrigger`**: `IAlertTrigger.CheckForTriggerAlerts`/`AllowedToBookAppointmentForStudent` have no
  caller anywhere except each other's own definitions. The only other consumer found is
  `ClockWorkClientStartupManager` (M22, desktop-client login handshake), which calls
  `GetAlertTriggersForCurrentUser` purely to set two flags (`UseAlertTriggerSystem`,
  `AnyAlertTriggerDontAllowAppointmentBookingItems`) on the startup response DTO — and **those two flags are
  themselves never read anywhere** in the decompile. Separately, M05's own student-self-service booking rule
  chain (`StudentAppointmentBookingRuleFactory`, 10 rule managers in
  `Common.Core/AppointmentsCalendar/AppointmentBookingStudentRules/`) was independently confirmed (grep, zero
  hits) to **not** call `AllowedToBookAppointmentForStudent` either — so the two "can this student book an
  appointment" gatekeepers in the product never talk to each other. `[CODE]`
- **`AppointmentsReminder`**: the entity, DAO (`sp_LoadAppointmentsReminder`,
  `sp_ChangeAppointmentsReminderStatus`, 3 tables), Core manager, 3-op WCF contract (opt-out/exclusion-list +
  enable check) and all 3 client-manager implementations exist, but **nothing in the decompile ever calls
  `AddAppointmentReminder`/`UpdateAppointmentReminder`/`DeleteAppointmentReminder`** outside their own
  definitions — i.e. no code path creates a reminder row when a staff member books an appointment. The
  opt-out WCF ops (`AddMeToExclusionList`/`RemoveMeFromExclusionList`) likewise have no UI caller. **Phase 4
  DB export sharpens this further**: `sp_LoadAppointmentsReminder` is confirmed live, unchanged since its
  2013 creation, and its body is a plain filter (`AlreadyNotified=0 AND NotificationDatetime<=GETDATE() AND
  endDate>GETDATE()`) with no hidden logic — but `sp_ChangeAppointmentsReminderStatus`, the *only* operation
  that would ever set `AlreadyNotified=1`, **does not exist anywhere in the live database at all** (absent
  from the complete live object list, not merely uncalled). The write side of this feature was never
  provisioned in production, not just unused in code — closing Open question 3 definitively. `[CODE:
  sp_LoadAppointmentsReminder]`
- **`DropBox`/`IMessaging`** (see dedicated section below): the entities, all 4 AutoMapper bridge classes,
  and the full client-side messaging engine exist, but **no class implementing `IMessaging` server-side was
  found anywhere in the 166-file `ClockWorkServer.Common.Services.Impl` project, or anywhere else** — every
  other one of the 170+ WCF contracts in this codebase has a `<X>ServiceManager` implementation; this one
  does not. **Correction (Phase 4 export prompted a re-check of the C# that this module's original pass
  missed)**: a separate, complete, non-WCF persistence layer *does* exist —
  `Common.DAO.Impl.Messaging.DropBox_IM_DAO`/`DropBox_Att_DAO` (implementing `IIMDropBoxDAO`/
  `IAttachmentDropBoxDAO`) and `Common.Core.Messaging.MessagingDropBoxManager`/`AttachmentDropBoxManager`
  (implementing `IMessagingDropBoxManager`/`IAttachmentDropBoxManager`), with real working SQL against two
  confirmed-live tables, `Messaging_IMDropBox` and `Messaging_AttachmentDropBox` (not `DropBox_IM`/
  `DropBox_Attachment` — the live table names use a `Messaging_*DropBox` convention, different from the
  entity class names, which is almost certainly why the original pass concluded no DAO existed). This Core-
  manager layer is itself still orphaned — no caller of `MessagingDropBoxManager`/`AttachmentDropBoxManager`
  or their interfaces was found anywhere in the decompile either — **but it is a materially different gap
  from "no `IMessaging` implementation."** `IMessaging` (the WCF duplex contract — login/presence/push
  delivery) genuinely has no server implementation anywhere. Plain CRUD persistence of IMs/attachments is a
  separate, complete, directly-callable API that doesn't need `IMessaging` at all — and the live database
  shows it was actually exercised: `Messaging_AttachmentDropBox` has **2 rows** (real attachments were saved
  at some point), while `Messaging_IMDropBox` has **0 rows** (no chat message was ever persisted). `[CODE:
  Messaging_IMDropBox, Messaging_AttachmentDropBox, DropBox_IM_DAO, DropBox_Att_DAO, MessagingDropBoxManager,
  AttachmentDropBoxManager]`
- **`Tasks`**: full 7-layer stack (`TaskDAO`/`TaskGroupDAO` → `TaskManager`/`TaskGroupManager` →
  `TaskServiceManager`/`TaskGroupServiceManager` → `TaskClientManager`/`TaskGroupClientManager` (WCF) →
  `TaskRestClientManager`/`TaskGroupRestClientManager` (REST)), but zero references to any of
  `TaskManager`/`TaskGroupManager`/`ITaskClientManager`/`ITaskGroupClientManager` exist in `ClockWorkWeb` or
  `ClockWorkAPI`. **Phase 4 row counts**: `Tasks` has 41 rows and `TaskNotes` has 3, both last modified
  2017-07-07 and untouched since; `TaskClients` has 2 rows (no modified-date tracked); `TaskGroups` — the
  "folder" feature — has **0 rows**: nobody, ever, created a single task group/folder in this production
  database, even though 41 tasks exist. `[CODE]`

`[INFERRED]` The likely explanation, consistent with Phase 1's assembly-map finding that the WinForms desktop
client's `.exe` host project is itself missing from this decompile: these four features are desktop-client
screens (a student-record "alerts" panel, a reminder pop-up, an IM/chat window, a personal task pane) whose
UI code-behind simply was not included in the 255 folders decompiled, not features that were built and then
abandoned. **Phase 4 strengthens this reading rather than undermining it**: `Tasks`/`TaskNotes`/`TaskClients`
and `Messaging_AttachmentDropBox` all show small amounts of genuine historical production data (and
`Messaging_AttachmentDropBox`/`MessagingDropBoxManager` prove a real, callable, non-WCF persistence API
exists for DropBox) — consistent with a real desktop-client screen that called these Core managers
in-process (no WCF hop needed for plain save/list operations) having been used a handful of times, years
ago, by somebody. `[NEEDS-HUMAN]` Confirm with staff whether any of these four things (data-quality alert
popups when opening a student file, appointment reminder toasts, staff instant messaging, a personal task
list) are visible in the desktop client today, or whether they are all dead/legacy.

## Purpose

This module covers everything in Clockwork that proactively surfaces something to a staff member or (in one
unimplemented case) an instructor: a rules-based "this student record needs attention" alert engine
(`AlertTrigger`), appointment reminder scheduling and delivery (`AppointmentsReminder`), a passive log of
communications sent to students (`Communications`), an in-app alert-message data model for instructors
(`Notifications`, unimplemented), secure staff-to-staff instant messaging with file attachments and
read-receipts (`DropBox`, wired to a generic WCF duplex push channel also used to deliver appointment
reminders and other live notifications), and a personal/shared staff to-do list with its own due-date and
reminder fields (`Tasks`). `[CODE]`

## Actors and roles

- **Staff** — the only actor with code paths that reach any feature in this module: configures their own
  alert-trigger rule set (if a configuration screen exists, it was not found — see Open questions), would see
  alert results and appointment reminders in the (missing) desktop client, sends/receives instant messages
  and file attachments with other staff, creates/owns/shares personal or student-linked to-do tasks. `[CODE]`
- **Student** — plausible intended actor for `AppointmentsReminder`'s self-service opt-out
  (`AddMeToExclusionList`/`IsAppointmentsReminderEnable` take the caller's own id) and as the subject of
  `AlertTrigger` checks and `Tasks`' client-linking, but no student-portal (`ClockWorkWeb/user/...`) code path
  reaching any M09 WCF operation was found. `[CODE]`/`[NEEDS-HUMAN]`
- **Instructor** — the sole named actor in `eNotificationType`'s three real values
  (`Instructor_NewLoaAvailable`, `Instructor_TestExamWaitingForInfo`, `Instructor_TestExamWaitingForExamCopy`)
  — i.e. the in-app `Notifications` feature was designed specifically to tell instructors a letter of
  accommodation or exam-related item needs their attention (cross-ref M12), but is entirely unimplemented.
  `[CODE]`
- **System/job** — the `AppointmentsReminderTimer` (polls for due reminders), the Hangfire
  `ClockWorkServerEmailReminderJob` (a generic, unrelated report+mail-merge+email job that is the more likely
  real mechanism behind "appointment reminder emails" — see Integrations and jobs), and whatever (missing)
  server component would bridge the two into an actual `IMessaging` push. `[CODE]`/`[INFERRED]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M09-001 | Load the current staff user's configured alert-trigger rules | Staff (via System) | Reads a per-user setting (`SETTING_AlertsCode`, XML-serialized list of typed rule definitions) unless the user has `SETTING_AlertsDisabled` set; result is cached per-user in a database-backed cache keyed `"AlertTriggers"`. If a global "required session form" switch is on, synthesizes and appends one `RequiredSessionForm`-type rule per configured required form (not stored in the user's own XML), each forced to sort last (`OrderNum=99999999`). | `[CODE]` `AlertTriggerManager.GetAlertTriggersForCurrentUser`, `eSettingCode.SETTING_AlertsCode/SETTING_AlertsDisabled`, Setting `REQUIREDSESSIONFORM_RequiredFormsEnabled/RequiredFormInfos` | [CODE] |
| CW-M09-002 | Clear the cached alert-trigger rules for the current user | Staff/System | Forces the next load to re-read from the setting rather than the cache; the only confirmed caller is the desktop-client login handshake (`ClockWorkClientStartupManager`, M22). | `[CODE]` `IAlertTriggerManager.ClearAlertTriggersForCurrentUser` | [CODE] |
| CW-M09-003 | Evaluate a staff user's alert triggers against a specific student | Staff (intended) | `CheckForTriggerAlerts(studentPersonId)`: loads the caller's configured rules, groups them by type, dispatches each group to a per-type "alert trigger function," and returns a nested result (`AlertTriggerForUserSet` → `AlertTriggerForUserGroup[]` → `AlertTriggerForUser[]`) carrying a message, arbitrary string args, and a per-alert "don't allow appointment booking" flag. No caller found (see Key finding). | `[CODE]` `IAlertTrigger.CheckForTriggerAlerts`, `AlertTriggerManager.CheckForTriggerAlerts` | [CODE] |
| CW-M09-004 | Gate appointment booking on alert-trigger results | Staff (intended) | `AllowedToBookAppointmentForStudent(studentPersonId)` re-runs CW-M09-003 and returns false if *any* resulting alert across any type has `DontAllowAppointmentBooking=true`. Not called by M05's own student-booking rule chain (confirmed independently) or anywhere else. | `[CODE]` `IAlertTrigger.AllowedToBookAppointmentForStudent`, `AlertTriggerManager.AllowedToBookAppointmentForStudent` | [CODE] |
| CW-M09-005 | "Existing data" trigger type | Staff (intended) | Fires if the student has a value in at least one of the rule's configured dynamic-form fields (scoped to a per-student or per-appointment dynamic form); message is a generic `"Important information ({cid})"`. | `[CODE]` `AlertTriggerFunctionExistingInfo`, entity `AlertTriggerDefinitionExistingInfo(Base)` | [CODE] |
| CW-M09-006 | "Accommodations expiry date" trigger type | Staff (intended) | Fires if the student's accommodation-expiry date is empty (only when the rule's `ShouldWarnIfExpiryDateIsEmpty` is set) or falls within `NumberOfDaysEarlyToWarn + 1` days of today (including already-passed dates). See Business rule 5 for a message-text bug. | `[CODE]` `AlertTriggerFunctionExpiredAccommodations` | [CODE] |
| CW-M09-007 | "Missing info" trigger type | Staff (intended) | Fires once per configured dynamic-form field the student has *not* filled in; the inverse of CW-M09-005. | `[CODE]` `AlertTriggerFunctionMissingInfo` | [CODE] |
| CW-M09-008 | "Required session form" trigger type | Staff (intended) | Fires if the student has not completed one of the globally-configured "required session forms" for the current session; unlike the other 4 types, these rule instances are synthesized server-side per CW-M09-001 rather than hand-configured by the staff user, and are flagged `IsForInternalUseOnly`. | `[CODE]` `AlertTriggerFunctionRequiredSessionForm`, `IRequiredSessionFormManager.LoadInfoPmIdForCurrentSession` (M03) | [CODE] |
| CW-M09-009 | "Invalid student number" trigger type | Staff (intended) | Fires if the student's student number fails a configurable min-length, max-length, and (optionally) digits-only check. | `[CODE]` `AlertTriggerFunctionTempStudentNumber` | [CODE] |
| CW-M09-010 | Desktop-client startup reflects alert-trigger state | System | At WinForms client login/startup, the handshake response is stamped with whether the user has any alert triggers configured at all and whether any of them would block booking — but see Key finding: neither flag is read anywhere. | `[CODE]` `ClockWorkClientStartupManager` → `ClockWorkClientStartup.UseAlertTriggerSystem/AnyAlertTriggerDontAllowAppointmentBookingItems` (M22) | [CODE] |
| CW-M09-011 | Scheduled scan for due appointment reminders | System | A `System.Timers.Timer` (`AppointmentsReminderTimer`, inside the IIS-hosted `ServerExecutingContext`, **not** the Hangfire engine) fires every N seconds (configurable, default 60) and loads all due/not-yet-notified reminders via a stored procedure, then raises an in-process `.NET` event with the batch. Enabled/disabled and timed via two raw key-value settings, not the normal `Settings`/`eSettingCode` system. | `[CODE]` `ServerExecutingContext.InitTimers/AppointmentsReminderTimerElapsed`, `IMiscSafeManager` keys `AppointmentsReminder.Enable`/`AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder`, proc `sp_LoadAppointmentsReminder` | [CODE] |
| CW-M09-012 | Create / update / delete a reminder row for an appointment attendee | System (intended) | CRUD on one `AppointmentReminder` row per (appointment, attendee) pair: start/end time, subject, the datetime it should fire, and already-notified/was-deleted flags. Delete is a soft flag (`WasDeleted=1`), not a row removal. No caller found anywhere (see Key finding) — nothing populates this table when an appointment is booked. | `[CODE]` `IAppointmentsReminderManager.AddAppointmentReminder/UpdateAppointmentReminder/DeleteAppointmentReminder`, table `AppointmentsReminder_Notification` | [CODE] |
| CW-M09-013 | Mark reminders as already-notified | System (intended) | Bulk-flips `AlreadyNotified` for a list of reminder ids via `sp_ChangeAppointmentsReminderStatus`. Like CW-M09-012, has no caller anywhere in the decompile — including from the timer in CW-M09-011, which loads reminders but never marks them notified. | `[CODE]` `IAppointmentsReminderManager.ChangeAppointmentsReminderNotificationStatus` | [CODE] |
| CW-M09-014 | Opt out / opt back in of appointment reminders | Staff/Student (intended) | `AddMeToExclusionList`/`RemoveMeFromExclusionList` add/remove the caller's own person id from a dedicated exclusion-list table; the in-process cache key `AppointmentReminderPeopleExclusionList` is invalidated on change. No UI caller found. | `[CODE]` `IAppointmentsReminder.AddMeToExclusionList/RemoveMeFromExclusionList`, table `AppointmentsReminder_PeopleExclusionList` | [CODE] |
| CW-M09-015 | Group inclusion list (loaded, never consulted) | System | `LoadGroupInclusionList`/table `AppointmentsReminder_GroupInclusionList` exist and are loaded (with caching), but `IsAppointmentsReminderEnable()` never reads the result — a group-based opt-in path that is wired halfway and then dropped. | `[CODE]` `AppointmentsReminderManager.LoadGroupInclusionList` (compare to `IsAppointmentsReminderEnable`) | [CODE] |
| CW-M09-016 | Check whether reminders are enabled for the caller | Staff/Student (intended) | Combines a global on/off raw setting with a check that the caller isn't on the people-exclusion list (CW-M09-014); does **not** check the group-inclusion list (CW-M09-015). | `[CODE]` `IAppointmentsReminder.IsAppointmentsReminderEnable`, `AppointmentsReminderManager.IsAppointmentsReminderEnable` | [CODE] |
| CW-M09-017 | Client-side reminder queue (registry-persisted) | Staff (intended, desktop client) | `AppointmentsReminderNotificationManager` keeps an in-memory/registry-persisted list of active (not-yet-dismissed, not-yet-expired) reminders, re-displays them on a timer, and exposes dismiss/dismiss-all; populated only by CW-M09-027's IM push. No actual popup/dialog class was found (consistent with the missing desktop-client host project). | `[CODE]` `AppointmentsReminderNotificationManager.NotifyAppointmentsReminder/Dismiss/DismissALL`, registry key `ClockWork\ActiveAppointmentReminderList` | [CODE]/[NEEDS-HUMAN] |
| CW-M09-018 | Log a communication send attempt | System (other modules, intended) | Inserts one row per attempted send: recipient, who sent it, timestamp, method flags (email/text), success flag, error message, subject/body — all free-text fields encrypted at rest. Intended to be written by whichever module actually sends something, but **no sender module anywhere in the decompile calls this** (TPMailMan/`EmailManager`/`EmailDAO` were checked and do not reference it). | `[CODE]` `ICommunicationsSentManager.AddCommicationSendAttempt(Async)`, table `Communications` | [CODE] |
| CW-M09-019 | View a student's communication history | Staff (intended) | Loads all `Communications` rows for a person, newest last, joined to the sender's name. No caller found anywhere (no WCF contract/DTO exists for this domain at all, so it could only ever be called in-process). | `[CODE]` `ICommunicationsSentManager.LoadStudentCommunicationHistory(Async)` | [CODE] |
| CW-M09-020 | In-app instructor notification (data model only) | Instructor (intended) | `Notification`/`NotificationContext` model a titled, prioritized, typed message tied to a student/staff/instructor/course/service-provider context, for exactly 3 instructor-facing situations (new LOA available, exam waiting for info, exam waiting for a copy). **No Core manager, no DAO, no WCF contract, and no dashboard card-loader class exist** — this is pure unbuilt scaffolding; see Pain points for the dashboard-card consequence. | `[CODE]` entities only, `eNotificationType`/`eNotificationPriority` | [CODE] |
| CW-M09-021 | Staff messaging login / presence / connectivity check | Staff | `IMessaging.Login()`/`CheckConnectivity()` establish the caller's presence on the duplex IM channel; the client reconnects/pings every 60s. Requires a stateful WCF session (`SessionMode.Required`) with a registered callback contract — unlike every other contract in the product. No server-side implementation of `IMessaging` was found (see Key finding). | `[CODE]` `IMessaging.Login/CheckConnectivity`, `MessagingManager` (client) | [CODE] |
| CW-M09-022 | Send a private or broadcast instant message | Staff | A staff user types a message to one named user or broadcasts to everyone; server-side the message would map to/from a `DropBox_IM` row (`From`, `To`, free text, required-response and required-receiving-confirmation flags, read flag) via a confirmed AutoMapper binding. | `[CODE]` `IMessaging.SendMessage`, `ClientNotificationManager.SendMessageAsync/SendPrivateMessageAsync/SendMessageToEveryoneAsync`, `InstantMessageMapper` ↔ `DropBox_IM` | [CODE] |
| CW-M09-023 | Send a file attachment over the messaging channel | Staff | Attachments map to/from `DropBox_Attachment`/`DropBox_AttachmentInfo` (filename, extension, description, size, sender/recipient, read flag, binary payload) via two more confirmed mappers. | `[CODE]` `IMessaging.SendAttachment`, `AttachmentFileMapper`/`AttachmentInfoMapper` ↔ `DropBox_Attachment(Info)` | [CODE] |
| CW-M09-024 | List online users / users by group / online groups | Staff | Presence/roster queries for building a chat "who's online" list, optionally filtered to a named group. | `[CODE]` `IMessaging.GetOnlineUsers/GetOnlineUsers(OnlineUsersRequest)/GetOnlineGroups`, `DropBoxUserMapper` ↔ `DropBox_User` | [CODE] |
| CW-M09-025 | Logout of the messaging channel | Staff | Ends the caller's IM session/presence. | `[CODE]` `IMessaging.Logout` | [CODE] |
| CW-M09-026 | Duplex push callbacks from server to desktop client | System | 4 one-way callback methods the (missing) server would invoke on a connected client: login/logout presence changes, message delivery, attachment-received. | `[CODE]` `IMessagingCallback.NotifyLogin/NotifyLogout/MessageDelivery/NotifyAttachment`, `MessagingCallback` | [CODE] |
| CW-M09-027 | Appointment-reminder delivery piggybacked on the messaging channel | System | The client's `ClientNotificationManager` inspects every delivered `InstantMessage`; if its `Code == MessageCode.APPOINTMENTS_REMINDER`, the message body is deserialized back into a `List<AppointmentReminder>` and handed to CW-M09-017's queue. This is the only evidence in the decompile of how a server-side reminder (CW-M09-011) would ever reach a human — and the server-side code that would translate the timer's `.NET` event into this specific `InstantMessage` was not found (same missing-`IMessaging`-impl gap as the rest of this channel). | `[CODE]` `ClientNotificationManager.CurrentInstance_OnMessageDelivery` (`MessageCode.APPOINTMENTS_REMINDER` branch) | [CODE]/[NEEDS-HUMAN] |
| CW-M09-028 | Calendar-refresh / double-booking broadcasts (cross-ref M05/M06, not owned here) | System | The same channel also carries `AppointmentCreated/Modified/Deleted` calendar-refresh pushes and `AskIfAnyoneCreatingNewAppointment`/`MultiAccess_*` double-booking/concurrent-edit broadcasts. Noted here only because it shares this module's transport; the business logic belongs to M05/M06/M22, not deep-dived. | `[CODE]` `ClientNotificationManager` `eMessageTypeCode` switch, `AppointmentNotificationManager`, `MultiUserSimultaneousAccessNotificationManager` | [CODE] |
| CW-M09-029 | Alt-format media-job broadcasts (cross-ref M14, not owned here) | System | Same channel, `AlternateFormat_*` message codes refresh the alt-format desktop UI's media-job/student-request lists. Noted for the same reason as CW-M09-028. | `[CODE]` `StudentMediaRequestNotificationManager`, `MediaJobsNotificationManager` | [CODE] |
| CW-M09-030 | Create a task | Staff | Inserts a `Tasks` row (title, description, due date, reminder datetime, icon, priority, order, progress, optional task-group, optional parent task for subtasking) plus any linked `TaskClients`/`TaskNotes`. | `[CODE]` `ITask.CreateTask`, `TaskManager.CreateTask`, `TaskDAO.CreateTask` | [CODE] |
| CW-M09-031 | Update a task | Staff | Full update of the task's fields; re-syncs its `TaskClients` and `TaskNotes` by diffing against the posted lists (deletes rows no longer present, updates/inserts the rest). Self-parenting is silently prevented (see Business rules). | `[CODE]` `ITask.UpdateTask`, `TaskDAO.UpdateTask` | [CODE] |
| CW-M09-032 | Soft-delete a task | Staff | Sets `isactive=0`; the row and its notes/clients are kept. | `[CODE]` `ITask.DeleteTask`, `TaskDAO.DeleteTask` | [CODE] |
| CW-M09-033 | Mark a task completed / not completed | Staff | Completing forces `Progress` to 100; un-completing leaves `Progress` at whatever it was. | `[CODE]` `ITask.ChangeTaskCompletedStatus`, `TaskDAO.ChangeTaskCompletedStatus` | [CODE] |
| CW-M09-034 | Hide a task from the default list | Staff | `removefromlist` is a 4th, independent lifecycle flag (distinct from completed/isactive) that hides a task from `LoadTasks` without completing or deleting it; see Business rules for an inconsistency with `LoadCompletedTasks`. | `[CODE]` `ITask.ChangeRemoveFromListStatus`, `TaskDAO.ChangeRemoveFromListStatus` | [CODE] |
| CW-M09-035 | Load tasks with Private / Shared / Assigned visibility toggles | Staff | Three independent boolean switches control which tasks come back: "private" (mine, flagged private), "shared" (**any** non-private task regardless of owner — not a targeted share list), "assigned" (I'm a linked `TaskClient`). Always excludes hidden (CW-M09-034) and inactive tasks. | `[CODE]` `ITask.LoadTasks`, `TaskDAO.LoadTasks` | [CODE] |
| CW-M09-036 | Load completed tasks in a date range | Staff | Same 3 visibility switches, filtered to completed tasks whose entered/modified/due date falls in the given range; unlike CW-M09-035 this query has **no** `removefromlist` filter. | `[CODE]` `ITask.LoadCompletedTasks`, `TaskDAO.LoadCompletedTasks` | [CODE] |
| CW-M09-037 | Load tasks as a nested tree | Staff | Combines CW-M09-035/036 with the task-group tree (CW-M09-038) and each task's `PrimaryTaskId` to build one `Forest<TaskOrGroup>`: groups are folders (recursively nested by `ParentTaskGroupId`), tasks are leaves or, if another task names them as `PrimaryTaskId`, sub-trees under that parent task. | `[CODE]` `ITask.LoadTasksAsTree/LoadCompletedTasksAsTree`, `TaskManager.ConvertTaskListToForest` | [CODE] |
| CW-M09-038 | Task groups (folders), including nested sub-groups | Staff | CRUD for named folders that tasks can be filed under; folders have their own owner, order, private flag, and optional parent folder. Delete is a **hard** SQL `DELETE` (unlike `Tasks`' soft delete), with no cascade/orphan handling found for child tasks or sub-groups left pointing at the deleted id. | `[CODE]` `ITaskGroup.CreateNewTaskGroup/DeleteTaskGroup/UpdateTaskGroup/LoadGroups`, table `TaskGroups` | [CODE] |
| CW-M09-039 | Per-task threaded notes | Staff | Free-text notes attached to a task, each with its own who/when-entered and who/when-last-modified, encrypted at rest; loadable independently of the parent task. | `[CODE]` `ITask.LoadTaskNotesByTaskId`, table `TaskNotes` | [CODE] |
| CW-M09-040 | Link a task to one or more people ("clients") with per-link notes | Staff | A task can name any number of people (in practice, students) it concerns, each with its own encrypted note field; this is the hook that lets a personal to-do item double as a per-student follow-up reminder. | `[CODE]` table `TaskClients`, `TaskClient` entity | [CODE] |

## Business rules

1. **Alert-trigger rules are per-staff-user, not global/admin-configured.** `SETTING_AlertsCode` is a legacy
   per-person "Old User Setting" (M02), so each staff member who uses the feature maintains their own XML
   rule set; there is no "company-wide alert policy" screen implied by the code. `[CODE]`
   `AlertTriggerManager.GetAlertTriggersForCurrentUser`
2. **A per-user kill-switch (`SETTING_AlertsDisabled`) suppresses trigger evaluation entirely** regardless of
   whatever rules are configured. `[CODE]`
3. **"Required session form" rules are force-injected, not user-configured.** Whenever the global setting
   `REQUIREDSESSIONFORM_RequiredFormsEnabled` is on, one synthetic rule per active required-session-form is
   appended to *every* user's rule set (sorted last via `OrderNum=99999999`), independent of what that user
   actually chose to configure. `[CODE]`
4. **Booking is blocked if *any* resulting alert says so, across all rule types at once** — `AllowedToBookAppointmentForStudent`
   is a simple "any" over the full flattened result set, not scoped per rule type. `[CODE]`
5. **Bug: the "accommodation expiry" alert always shows the same message text.** Whether the student's
   expiry date is empty or merely expiring/expired, `AlertTriggerFunctionExpiredAccommodations` sets
   `MessageToUser = "Accommodation expiry date is not filled in"` in both branches — misleading when the date
   *is* filled in but simply due soon. `[CODE]` (also listed under Pain points)
6. **A "temp student number" alert fires only if the number fails length and/or digits-only checks** — a
   short-enough, long-enough, numeric-enough number never triggers regardless of whether it is actually a
   real/permanent student number; the check is purely shape-based. `[CODE]`
7. **Appointment reminders are only scanned while a raw global switch is on**, polled on an interval set by a
   second raw key — both read through `IMiscSafeManager`, a **third** settings mechanism distinct from both
   the modern `Settings`/`eSettingCode` system and the legacy per-user `OldUserSettings` system used elsewhere
   in this same module (rule 1). `[CODE]` `ServerExecutingContext.InitTimers`
8. **Reminder opt-out is purely a people-exclusion list; the parallel group-inclusion list is loaded but never
   consulted.** `IsAppointmentsReminderEnable()` checks the global switch and the caller's presence on
   `AppointmentsReminder_PeopleExclusionList` only. `[CODE]` (also a Pain point)
9. **No code path marks a reminder "already notified," and this is now fully confirmed, not just inferred
   from C#.** The timer (CW-M09-011) only ever reads reminders; `ChangeAppointmentsReminderNotificationStatus`
   has no caller anywhere. Phase 4's live-schema export settles the "confirm the procedure body" question
   from the previous pass two ways at once: `sp_LoadAppointmentsReminder`'s body is exactly the plain filter
   it appeared to be from its name — `WHERE AlreadyNotified=0 AND NotificationDatetime<=GETDATE() AND
   endDate>GETDATE()`, no hidden logic — **and `sp_ChangeAppointmentsReminderStatus`, the only thing that
   could ever set `AlreadyNotified=1`, does not exist anywhere in the live database at all.** So a due
   reminder is not just "unconfirmed as notified" — there is no live mechanism, C# or SQL, that could ever
   mark one notified. It would be re-reported on every timer tick until its appointment's `endDate` passes,
   at which point `sp_LoadAppointmentsReminder`'s own filter drops it (it ages out silently, not because
   anything "handled" it). `[CODE: sp_LoadAppointmentsReminder]` — resolves Open question 3.
10. **Appointment-reminder delivery is piggybacked on the staff instant-messaging duplex channel**, as a
    generic `InstantMessage` tagged `MessageCode.APPOINTMENTS_REMINDER` whose body is a serialized
    `List<AppointmentReminder>` — confirmed from the *receiving* side (`ClientNotificationManager`); the
    *sending* side (wherever `ServerExecutingContext.OnAppointmentsReminder` would be translated into this
    message and pushed to the right connected client) was not found, because no class implements `IMessaging`
    server-side at all. `[CODE]`/`[INFERRED]`
11. **`DropBox_IM`/`DropBox_User`/`DropBox_Attachment(Info)` are confirmed, by AutoMapper registration, to be
    the server-side domain model backing the `IMessaging` wire contract's `InstantMessage`/`IM_User`/
    `AttachmentFile`/`AttachmentInfo` DTOs.** This answers Phase 1's open question directly: yes, `IMessaging`
    is the contract for the `DropBox` entity domain — the two were simply never visibly connected because the
    DTOs live in the `ClockWorkServer.Contracts` root namespace (not a `DTO/DropBox` subfolder) and are named
    differently from their entities. `[CODE]` `Common.Core.Mappers.InstantMessageMapper/AttachmentInfoMapper/
    DropBoxUserMapper/AttachmentFileMapper`. **Phase 4 closes the remaining half of this question**:
    `DropBox_IM`/`DropBox_Attachment(Info)` are themselves backed by two confirmed-live tables,
    `Messaging_IMDropBox`/`Messaging_AttachmentDropBox` (field-for-field match: `ID`/`ToID`/`FromID`/
    `Message`/`IssuedOn`/`RequiredResponse`/`ReqReceivingConfirmation`/`WasRead` for the IM table;
    `ID`/`ToID`/`FromID`/`BinaryData`/`IssuedOn`/`Filename`/`Extension`/`Description`/
    `ReqReceivingConfirmation`/`WasRead`/`SizeInBytes` for the attachment table), accessed through a
    previously-missed `DropBox_IM_DAO`/`DropBox_Att_DAO` + `MessagingDropBoxManager`/`AttachmentDropBoxManager`
    layer (see Key finding). `DropBox_User` alone still has **no backing table** — `ToID`/`FromID` are plain
    `varchar(250)` identity strings resolved at save-time via a generic external `IUserDAO.GetUser(username)`
    membership lookup, not a Clockwork `PersonId` or a dedicated presence table — confirming presence/identity
    for this feature is deliberately decoupled from `People`. `[CODE: Messaging_IMDropBox,
    Messaging_AttachmentDropBox]`
12. **Task visibility is 3 independent booleans, not a single "owner or shared-with-me" model.** "Shared"
    means *any* non-private task system-wide, not a targeted share list; "assigned" means the caller is linked
    as a `TaskClient`; a task can satisfy more than one simultaneously. `[CODE]` `TaskDAO.LoadTasks`
13. **A task can't be its own parent.** `UpdateTask` silently clears `PrimaryTaskId` if it equals the task's
    own id, rather than rejecting the update. `[CODE]`
14. **Completing a task always sets progress to 100%; un-completing does not roll progress back.** `[CODE]`
    `TaskDAO.ChangeTaskCompletedStatus`
15. **`Tasks`/`TaskNotes`/`TaskClients` free-text fields are encrypted at rest** (the same column-level
    `IEncryption` used throughout the app) — including the per-link note on a `TaskClient`, which may contain
    case information about a student. `[CODE]`
16. **`Communications` is append-only** in the C# that was written for it — no code anywhere updates or
    deletes an existing `Communications` row once logged (nor, per the Key finding, does any code ever create
    one). **Phase 4 confirms this table has never been more than designed**: `Communications` does not exist
    anywhere in the live database (absent from the live schema and the complete live object list, not merely
    empty) — the "no sender module calls this" finding from reading C# alone is now a database fact as well.
    Framing should read "designed but never provisioned," the same correction made for M13's current
    service-provider schema. `[CODE]`
17. **`IMessaging` is the only contract in the product requiring a stateful duplex session**
    (`SessionMode.Required` + `CallbackContract`) — every other contract in `ClockWorkServer.Contracts` is a
    plain request/response call. `[CODE]`
18. *(New, Phase 4)* **The DropBox persistence layer was actually used, at least twice, by something.**
    `Messaging_AttachmentDropBox` has 2 live rows even though no C# caller of
    `MessagingDropBoxManager`/`AttachmentDropBoxManager`/`DropBox_Att_DAO` was found anywhere in this
    decompile — the strongest concrete evidence in this module that at least one of the "fully-built,
    zero-caller" stacks really was exercised by a real person, almost certainly through the undecompiled
    WinForms desktop client calling the Core-manager layer in-process (no WCF/`IMessaging` hop required for a
    plain save). `Messaging_IMDropBox` (chat messages), by contrast, has 0 rows — nobody ever sent a plain
    text IM, or if they did, it was never persisted. `[CODE: Messaging_AttachmentDropBox,
    Messaging_IMDropBox]`
19. *(New, Phase 4)* **`TaskGroups` — the folder/organization feature for `Tasks` — has 0 rows live, while
    `Tasks` itself has 41 and `TaskNotes`/`TaskClients` have 3/2.** Every task that exists was created without
    ever being filed into a group, despite `CreateNewTaskGroup`/`LoadGroups`/the nested-folder tree
    (CW-M09-037/038) all being fully implemented. Combined with `Tasks`/`TaskNotes` both having their last
    modification frozen at the same instant (2017-07-07 12:03:17), this reads as a single historical burst of
    use (or a one-time data migration) rather than ongoing usage. `[CODE: Tasks, TaskGroups, TaskNotes]`

## Data model

`AlertTrigger` definitions are **not** a database table: a staff user's rule set is an array of
`AlertTriggerDefinitionBase`-derived objects, XML-serialized by `Common.Converter.AlertTriggers.AlertTriggerFactory`
and stored as the *value* of one per-user setting row (M02's `settings` table, `settingcode='SETTING_AlertsCode'`).
Each concrete subtype (`ExistingInfo`, `ExpiredAccommodations`, `MissingInfo`, `RequiredSessionForm`,
`TempStudentNumber`) adds its own fields on top of the shared base (`Name`, `Note`, `OrderNum`, `IsDisabled`,
`DontAllowAppointmentBooking`). `Notification`/`NotificationContext` are likewise never persisted (no DAO
exists). The remaining four sub-domains are real tables:

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| `AppointmentReminder` | AppointmentReminderID | int (PK) | row id | yes | table `AppointmentsReminder_Notification`, confirmed live, **0 rows** |
| | AppointmentID | int | the appointment this reminder is for | yes | FK to M05's `appointments`, not enforced in C# **or in the live DB** (no FK constraint found) |
| | AttendeePersonID | int | which attendee gets this reminder | yes | FK to People (M01), likewise not enforced in the live DB |
| | StartDate / EndDate | datetime | copy of the appointment's time window at reminder-creation time | yes | not re-synced if the appointment moves (no update caller found) |
| | Subject | string | encrypted free text | no | |
| | NotificationDatetime | datetime | when the reminder should fire | yes | |
| | AlreadyNotified | bool | has this fired | yes | never set to true anywhere in code (rule 9) — **and the one proc that could set it, `sp_ChangeAppointmentsReminderStatus`, does not exist in the live database at all** |
| | WasDeleted | bool | soft-delete flag | yes | |
| `CommunicationBase`/`Communication` | CommunicationId | int (PK) | row id | yes | **table `Communications` confirmed absent from the live database entirely — designed but never provisioned, not merely empty** |
| | PersonId | int | recipient | yes | FK People |
| | DateSendAttempted | datetime | when logged | yes | `getdate()` server-side |
| | SendAttemptedMethods | `eCommunicationSendMethod` (flags) | which channel(s) were attempted | yes | |
| | SentSuccessfully | bool | outcome | yes | |
| | ErrorMessage | string | encrypted | no | |
| | WhoSentPersonId | int | staff sender | no | nullable FK People |
| | Subject / Body | string | encrypted free text | no | |
| `Notification` | UniqueId | string (PK) | | yes | never populated anywhere |
| | Title / Description | string | | no | |
| | Context | `NotificationContext` | which student/staff/instructor/course/provider this is about | no | |
| | NotificationType | `eNotificationType` | | yes | |
| | Priority | `eNotificationPriority` | | yes | |
| `DropBox_User` | Username | string (PK) | | yes | **confirmed, Phase 4: still no backing table.** `ToID`/`FromID` on the two tables below are plain `varchar(250)` identity strings resolved via an external `IUserDAO.GetUser(username)` membership lookup at save time, not a dedicated presence table and not a `PersonId` FK |
| | FullName / Email / Phone | string | | no | |
| | Roles | List\<string\> | | no | |
| `DropBox_IM` | Id | int (PK) | | yes | **table `Messaging_IMDropBox`, confirmed live** via a previously-missed DAO (`DropBox_IM_DAO`)/Core manager (`MessagingDropBoxManager`) layer — **0 rows** |
| | Message | string | | yes | |
| | RequiredResponse / RequiredReceivingConfirmation | bool | | no | live columns `RequiredResponse`/`ReqReceivingConfirmation`, both default `0` |
| | IssuedOn | datetime | | yes | default `getdate()` |
| | From | `DropBox_User` | | yes | stored as `FromID varchar(250)` |
| | To | string | recipient username | yes | stored as `ToID varchar(250)` |
| | Parameters | Dictionary\<string,string\> | arbitrary structured payload (e.g. reminder list) | no | not a live column — this is wire-DTO-only, serialized into `Message` |
| | WasRead | bool | read receipt | yes | default `0` |
| `DropBox_Attachment`/`Info` | Id | int (PK) | | yes | `DropBox_Attachment.Id` delegates to `Info.Id`; **table `Messaging_AttachmentDropBox`, confirmed live** via the same previously-missed DAO/manager layer (`DropBox_Att_DAO`/`AttachmentDropBoxManager`) — **2 rows**, the strongest usage evidence found anywhere in this module (see Key finding, Business rule 18) |
| | Filename / Extension / Description | string | | no | |
| | From / To | `DropBox_User` / string | | yes | stored as `FromID`/`ToID varchar(250)` |
| | RequiredReceivingConfirmation / WasRead | bool | | no | live column `ReqReceivingConfirmation`, default `0` |
| | SizeInBytes | int | | no | |
| | BinaryData | byte[] | file payload | yes (on `Attachment`) | live column type `varbinary(-1)` |
| `Task` | TaskId | int (PK) | | yes | table `Tasks`, confirmed live, **41 rows**, last modified 2017-07-07 |
| | Owner | PersonBase | | no | nullable in DB (`DBNull` if none) |
| | Title / Description | string | Description encrypted | Title required | |
| | DueDate / Reminder | datetime? | | no | two independent optional dates |
| | IsCompleted | bool | | yes | forces Progress=100 when set true |
| | IconId / OrderNum / Progress | int | display/sort/progress-bar | yes | |
| | Priority | `eTaskPriority` | | yes | |
| | OverrideColourArgb | int? | | no | |
| | TaskGroup | `TaskGroup` | folder | no | 0/none if absent — **and, per the live data, always absent: `TaskGroups` has 0 rows** |
| | PrimaryTaskId | int? | parent task (subtasking) | no | self-reference, can't equal own id |
| | IsPrivate | bool | | yes | drives visibility rule 12 |
| | Notes / Clients | List | | no | child collections; tables `TaskNotes` (3 rows)/`TaskClients` (2 rows), both confirmed live |
| `TaskGroup` | TaskGroupId | int (PK) | | yes | table `TaskGroups`, confirmed live, **0 rows** — nobody has ever created one (Business rule 19) |
| | Owner | PersonBase | | no | |
| | Description | string | plaintext (not encrypted, unlike Task.Description) | yes | |
| | OrderNum / IsActive / IsPrivate | | | yes | |
| | ParentTaskGroupId | int | nested-folder parent | no | 0 = root; hard-delete leaves children orphaned |
| `TaskNote` | TaskNoteId | int (PK) | | yes | table `TaskNotes`, confirmed live, **3 rows**, last modified 2017-07-07 |
| | WhoEntered/WhoLastModified + dates | | | yes | |
| | Notes | string | encrypted | yes | |
| `TaskClient` | TaskClientId | int (PK) | | yes | table `TaskClients`, confirmed live, **2 rows** |
| | Client | PersonBase | the linked person (typically a student) | yes | |
| | Notes | string | encrypted, per-link | no | |

All PK/FK/row-count facts above are from the Phase 4 live-schema export (`01-tables-and-columns.csv`,
`02-primary-keys.csv`, `02-foreign-keys.csv`, `06-row-counts.csv`, `07-last-modified-dates.csv`). No FK
constraint was found, in the live database, from `Tasks`/`TaskNotes`/`TaskClients` to each other (the live
FKs found are only `Tasks.personID`→`People.PersonID` and `Tasks.taskGroupID`→`TaskGroups.TaskGroupID` and
`TaskGroups.personID`→`People.PersonID`) — `TaskNotes.TaskId`/`TaskClients.TaskId` are name-convention joins
only, not enforced. `[CODE]`

All boxes below reflect confirmed live columns/PKs (Phase 4 export) except `COMMUNICATION`, which is kept
only to document the C#-only design — it is **never provisioned** in the live database (see Data model
table). Real table names are noted where they differ from the entity name. No FK constraint in the live
database links `AppointmentsReminder_Notification`/`_PeopleExclusionList`/`_GroupInclusionList` to each other
or to `appointments`/`people` — all joins in this feature are naming-convention only.

```mermaid
erDiagram
    APPOINTMENT_REMINDER {
        int AppointmentReminderID PK
        int AppointmentID "no enforced FK, 0 rows live"
        int AttendeePersonID "no enforced FK"
        datetime StartDate
        datetime EndDate
        string Subject
        datetime NotificationDatetime
        bool AlreadyNotified "sp_ChangeAppointmentsReminderStatus absent live"
        bool WasDeleted
    }
    APPOINTMENTSREMINDER_PEOPLEEXCLUSIONLIST {
        int PersonID PK "0 rows live"
    }
    APPOINTMENTSREMINDER_GROUPINCLUSIONLIST {
        int GroupID PK "0 rows live, loaded but never consulted"
    }
    COMMUNICATION {
        int CommunicationId PK "NEVER PROVISIONED - table absent from live DB"
        int PersonId FK
        datetime DateSendAttempted
        int SendAttemptedMethods
        bool SentSuccessfully
        int WhoSentPersonId FK
        string Subject
        string Body
    }
    NOTIFICATION {
        string UniqueId PK "no table - design only"
        string Title
        int NotificationType
        int Priority
    }
    NOTIFICATION_CONTEXT {
        int StudentPersonId FK
        int StaffPersonId FK
        int InstructorId FK
    }
    DROPBOX_USER {
        string Username PK "no backing table, confirmed live"
        string FullName
        string Email
    }
    DROPBOX_IM {
        int Id PK "table Messaging_IMDropBox, 0 rows live"
        string Message
        string From "stored as FromID varchar(250)"
        string To "stored as ToID varchar(250)"
        bool WasRead
    }
    DROPBOX_ATTACHMENT_INFO {
        int Id PK "table Messaging_AttachmentDropBox, 2 rows live"
        string Filename
        string From "stored as FromID varchar(250)"
        string To "stored as ToID varchar(250)"
    }
    DROPBOX_ATTACHMENT {
        int Id PK
        bytes BinaryData
    }
    TASK {
        int TaskId PK "table Tasks, 41 rows live"
        int OwnerPersonId FK
        string Title
        datetime DueDate
        datetime Reminder
        bool IsCompleted
        bool IsPrivate
        int TaskGroupId FK
        int PrimaryTaskId "no enforced FK"
    }
    TASK_GROUP {
        int TaskGroupId PK "table TaskGroups, 0 rows live"
        int OwnerPersonId FK
        string Description
        bool IsPrivate
        int ParentTaskGroupId "no enforced FK"
    }
    TASK_NOTE {
        int TaskNoteId PK "table TaskNotes, 3 rows live"
        int TaskId "no enforced FK"
        string Notes
    }
    TASK_CLIENT {
        int TaskClientId PK "table TaskClients, 2 rows live"
        int TaskId "no enforced FK"
        int ClientPersonId FK
        string Notes
    }

    TASK }o--|| TASK_GROUP : "filed under (FK enforced)"
    TASK }o--o| TASK : "sub-task of, PrimaryTaskId (no enforced FK)"
    TASK_GROUP }o--o| TASK_GROUP : "nested under, ParentTaskGroupId (no enforced FK)"
    TASK ||--o{ TASK_NOTE : "has (name-convention join)"
    TASK ||--o{ TASK_CLIENT : "links (name-convention join)"
    DROPBOX_ATTACHMENT ||--|| DROPBOX_ATTACHMENT_INFO : "wraps"
    DROPBOX_IM }o--|| DROPBOX_USER : "From (no backing table for DROPBOX_USER)"
    DROPBOX_ATTACHMENT_INFO }o--|| DROPBOX_USER : "From (no backing table for DROPBOX_USER)"
    NOTIFICATION ||--|| NOTIFICATION_CONTEXT : "has (design only, no table)"
```

Note: `AlertTrigger` has no box above because it is not a table (see note above the table); `AppointmentReminder`
and `Communication` both also carry a person FK into M01's `People` table, not reproduced here.
`AppointmentsReminder_PeopleExclusionList`/`_GroupInclusionList` are drawn unconnected deliberately — they
are independent tables keyed by `PersonID`/`GroupID` respectively, not FK-linked to
`AppointmentsReminder_Notification` or to each other in the live schema.

## Statuses and state machines

**`eAlertTriggerType`** (6 values — enum + `[AlertTriggerType]` attribute title/description on each):
`Unknown` ("Not in use," disabled/internal), `ExistingInfo` ("Existing data"), `ExpiredAccommodations`
("Accommodations expiry date"), `MissingInfo` ("Missing info"), `RequiredSessionForm` ("Required session
form," internal-use-only — synthesized, not user-configured), `TempStudentNumber` ("Invalid student
number"). `[CODE]`

**`eCommunicationSendMethod`** (`[Flags]`, 4 values): `Unknown = 0`, `Email = 1`, `TextMessage = 2`,
`EmailAndTextMessage = 3`. `[CODE]`

**`eNotificationType`** (4 values): `Unknown`, `Instructor_NewLoaAvailable`,
`Instructor_TestExamWaitingForInfo`, `Instructor_TestExamWaitingForExamCopy`. `[CODE]`

**`eNotificationPriority`** (8 values): `Unknown`, `NoPriority`, `Lower`, `Low`, `Medium`, `High`, `Higher`,
`Critical`. `[CODE]`

**`eTaskPriority`** (5 values): `NotSpecified`, `Low`, `Medium`, `High`, `ReallyHigh`. `[CODE]`

**`eTaskPart`** (`[Flags]`, 4 values): `None = 0`, `Clients = 1`, `Notes = 2`, `All = 3` — controls whether a
task load also eager-loads its notes/clients. `[CODE]`

Supporting enums on the shared messaging channel (not explicitly requested but needed to read the workflow):
**`MessageCode`** (7 values): `ERROR_MESSAGE`, `SERVER_INFO_MESSAGE`, `SYSTEM_MESSAGE`, `STUDENT_WAITING`,
`DOUBLE_LOGIN`, `APPOINTMENTS_REMINDER`, `REGULAR_MESSAGE = 100` (the value DropBox chat messages use).
**`MessageType`** (2 values): `Private`, `Public`. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Active: CreateTask
    Active --> Completed: ChangeTaskCompletedStatus(true)\n[Progress forced to 100]
    Completed --> Active: ChangeTaskCompletedStatus(false)\n[Progress unchanged]
    Active --> Hidden: ChangeRemoveFromListStatus(true)
    Hidden --> Active: ChangeRemoveFromListStatus(false)
    Completed --> Hidden: ChangeRemoveFromListStatus(true)
    Active --> Deleted: DeleteTask [isactive=0, soft]
    Completed --> Deleted: DeleteTask
    Hidden --> Deleted: DeleteTask
    Deleted --> [*]
    note right of Hidden
        IsCompleted and RemoveFromList are
        independent booleans, not a single
        field — states shown are the
        reachable combinations that matter
        for LoadTasks/LoadCompletedTasks
        visibility (business rule 12).
    end note
```

```mermaid
stateDiagram-v2
    [*] --> Pending: AddAppointmentReminder (no caller found)
    Pending --> Notified: ChangeAppointmentsReminderNotificationStatus(true)\n(no caller found anywhere)
    Pending --> Deleted: DeleteAppointmentReminder [WasDeleted=1, row kept]
    Notified --> Deleted: DeleteAppointmentReminder
```

## Workflows

**Alert-trigger evaluation (intended; no confirmed caller — see Key finding):**
```mermaid
sequenceDiagram
    participant UI as Staff screen (not found in decompile)
    participant Svc as AlertTriggerServiceManager
    participant Mgr as AlertTriggerManager
    participant Fn as AlertTriggerFunction*(5 types)
    UI->>Svc: CheckForTriggerAlerts(studentPersonId)
    Svc->>Mgr: CheckForTriggerAlerts
    Mgr->>Mgr: GetAlertTriggersForCurrentUser()\n(per-user Setting + cache + synthesized RequiredSessionForm rules)
    loop per distinct eAlertTriggerType present
        Mgr->>Fn: CheckForTriggerAlerts(rules of this type, studentPersonId)
        Fn-->>Mgr: AlertTriggerForUser[] (message, args, DontAllowAppointmentBooking)
    end
    Mgr-->>Svc: AlertTriggerForUserSet (grouped by type)
    Svc-->>UI: CheckForTriggerAlertsResp
```

**Appointment-reminder round trip (reconstructed from both ends; the middle is missing):**
```mermaid
flowchart LR
    A["Appointment booked/updated (M05)"] -.->|"no code path found"| B[("AppointmentsReminder_Notification row")]
    B --> C["AppointmentsReminderTimer\n(ServerExecutingContext, polls every N sec)"]
    C -->|"sp_LoadAppointmentsReminder"| D["ServerExecutingContext.OnAppointmentsReminder event"]
    D -.->|"no subscriber found\n(would need an IMessaging impl)"| E["InstantMessage\nCode=APPOINTMENTS_REMINDER"]
    E --> F["IMessagingCallback.MessageDelivery\n(duplex push to desktop client)"]
    F --> G["ClientNotificationManager\n(deserializes List&lt;AppointmentReminder&gt;)"]
    G --> H["AppointmentsReminderNotificationManager\n(queue, registry-persisted)"]
    H -.->|"popup/toast class not found"| I["Staff sees a reminder"]
```

**Staff instant messaging (send side confirmed client+contract only; no server implementation found):**
```mermaid
sequenceDiagram
    participant A as Staff desktop client A
    participant Svc as IMessaging (no implementation found)
    participant B as Staff desktop client B
    A->>Svc: SendMessage(InstantMessage{To="userB", Code=REGULAR_MESSAGE})
    Note over Svc: Would map InstantMessage -> DropBox_IM\n(InstantMessageMapper, confirmed registered)\nand persist + route it - no such code found
    Svc->>B: IMessagingCallback.MessageDelivery(msg)
    B->>B: ClientNotificationManager fires OnUserMessageReceived
```

## Notifications and documents

- **Appointment reminders**: content = the appointment's subject/start/end, delivered (when the missing
  bridge exists) as an in-app push over the IM duplex channel, not an email. `[CODE]`/`[INFERRED]`
- **A separate, generic email-reminder mechanism exists and is the more likely real-world path for "appointment
  reminder" emails**: `ClockWorkServerEmailReminderJob` (Hangfire, M20) is not specific to the
  `AppointmentReminder` entity at all — it's parameterized entirely by an arbitrary `ReportId` (M18) and
  `EmailTemplateId` (M17): it runs the configured report, mail-merges each result row against the template via
  `MailMergingEmailManager`, and sends via `EmailManager`/`TPMailMan` (M17). An institution wanting "remind
  students of upcoming appointments by email" would most plausibly configure a Report that selects
  soon-due appointments and point this generic job at it + a letter template, entirely bypassing the
  `AppointmentReminder` entity/table documented above. `[CODE]`/`[INFERRED]` Cross-ref M17 (email), M18
  (reports), M20 (jobs) — not deep-dived here.
- **Alert-trigger messages**: short in-app strings only (`MessageToUser`, e.g. `"Accommodation expiry date is
  not filled in"`, `"Important information ({cid})"`, `"Requires valid student number"`) — never emailed.
  `[CODE]`
- **`Communications`**: intended to be the audit trail of every email/text actually sent to a student by *some
  other* module, but (per the Key finding) nothing writes to it in the code read for this module — and Phase
  4 confirms the table itself was never provisioned in the live database at all, so this was never just "an
  empty, unreachable log," it never existed to be written to in the first place. `[CODE]`
- **Instant messages / attachments**: ad hoc, staff-typed, not template-driven.

## Permissions and settings

- No permission flag or role check gates any operation in this module beyond requiring a valid authenticated
  WCF session (confirmed by reading `AlertTriggerServiceManager`, `AppointmentsReminderServiceManager`,
  `TaskServiceManager`, `TaskGroupServiceManager` — none consult `IPermissionManager`/group membership).
  `[CODE]`
- **Alert triggers**: configured per-user via the legacy `OldUserSettings` mechanism (M02) —
  `eSettingCode.SETTING_AlertsCode` (serialized XML rule set) and `SETTING_AlertsDisabled` (per-user
  kill-switch), stored in M02's `settings` table keyed by `personid`+`settingcode`. No admin/role-restricted
  configuration screen was found anywhere; if one exists it is desktop-client-only and outside this decompile.
  `[CODE]`/`[NEEDS-HUMAN]`
- **Required-session-form injection**: global, not per-user — `Setting.REQUIREDSESSIONFORM_RequiredFormsEnabled`
  (bool) / `REQUIREDSESSIONFORM_RequiredFormInfos` (XML list), cross-ref M03/M16. `[CODE]`
- **Appointment reminders**: a **third, distinct** settings mechanism — raw un-grouped keys read through
  `IMiscSafeManager` (`AppointmentsReminder.Enable`, `AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder`)
  — separate from both the modern `Settings`/`eSettingCode` catalog and the legacy per-user `OldUserSettings`
  system used by alert triggers. `[CODE]`
- **Dashboard card**: `eCardType.Notifications` is declared enabled (`IsDisabled` not set) and allowed for
  every core group (`[CardType(new eCoreGroup[] { eCoreGroup.Unknown })]`), i.e. intended to be visible to
  all logged-in users once implemented — see Pain points for what actually happens today. `[CODE]`
- **Tasks**: no settings found; visibility is entirely the 3 ownership/sharing booleans in business rule 12,
  not a permission or setting.

## Integrations and jobs

- **AlertTrigger is evaluated strictly on-demand, never on a schedule** — confirmed by grepping the Hangfire
  job folder (`Common.Core.Jobs`) for any reference, which returned nothing. It does not connect to M20's job
  engine at all. `[CODE]`
- **AppointmentsReminder's own scheduler is the `System.Timers.Timer`-based mechanism inside
  `ServerExecutingContext`** (the "third, simpler" scheduler noted in the Phase 1 assembly map alongside the
  expired-sessions timer) — **not** the Hangfire/`Common.Core.Jobs` engine that M20 documents. Cross-ref M20
  for the Hangfire engine itself; not re-documented here. `[CODE]`
- **`ClockWorkServerEmailReminderJob`** *is* a Hangfire/M20 job, but — see Notifications and documents above
  — it is a generic report+mail-merge+email runner unrelated in code to the `AppointmentReminder` entity;
  it is cross-referenced here only because its self-description ("Send automatic email reminders") and
  parameters strongly suggest it is the actual mechanism behind appointment-reminder emails in production.
  Cross-ref M17, M18, M20.
- **Appointment reminders, staff IM, calendar-refresh and double-booking warnings, and alt-format job-list
  changes all share one transport**: the `IMessaging` WCF duplex contract plus
  `Common.ClientManager.Notifications`'s `ClientNotificationManager` message-code dispatch. This module owns
  the contract and the reminder/IM traffic on it; the calendar-refresh traffic belongs to M05/M06 and the
  alt-format traffic to M14 — noted here as a shared cross-cutting mechanism, not duplicated.
- **Cards (M01/M22)**: `eCardType.Notifications` is a declared dashboard-widget slot for this module's in-app
  `Notification` concept; the widget-loading mechanism itself (`CardManager`) is M01/M22's, not re-documented
  here.
- **No integration found** between this module's `AlertTrigger.AllowedToBookAppointmentForStudent` and M05's
  own student-booking rule chain (`StudentAppointmentBookingRuleFactory`) — the two gatekeepers are
  independent and neither calls the other (confirmed by grep in both directions).

## DB objects referenced

(Also to be folded into the centrally-merged `db-objects-referenced.md` by the maintainer — not edited here
per instructions.)

| Object | Type | R/W | Used by |
|---|---|---|---|
| `sp_LoadAppointmentsReminder` | stored procedure, **confirmed live, body read in full (Phase 4)** | R | `AppointmentsReminderDAO.LoadAppointmentsReminder` — body is the plain filter `AlreadyNotified=0 AND NotificationDatetime<=GETDATE() AND endDate>GETDATE()` |
| `sp_ChangeAppointmentsReminderStatus` | stored procedure | W | `AppointmentsReminderDAO.ChangeAppointmentsReminderNotificationStatus` (no caller above it) — **Phase 4: confirmed absent from the live database entirely, not merely uncalled** |
| `AppointmentsReminder_Notification` | table, **confirmed live, 0 rows** | R/W | `AppointmentsReminderDAO`; also in `AppointmentDAO.RecoverDeletedAppointment`'s generic child-table re-point list (M05) |
| `AppointmentsReminder_PeopleExclusionList` | table, **confirmed live, 0 rows** | R/W | `AppointmentsReminderDAO` |
| `AppointmentsReminder_GroupInclusionList` | table, **confirmed live, 0 rows** | R | `AppointmentsReminderDAO.LoadGroupInclusionList` (result never consulted) |
| `Communications` | table | R/W | `CommunicationsSentDAO` — **Phase 4: confirmed absent from the live database entirely, never provisioned** |
| `Messaging_IMDropBox` | table, **newly found via Phase 4 export, confirmed live, 0 rows — real table backing `DropBox_IM`, not previously documented** | R/W | `DropBox_IM_DAO` (`Common.DAO.Impl.Messaging`) → `MessagingDropBoxManager` (both previously missed; zero further callers found) |
| `Messaging_AttachmentDropBox` | table, **newly found via Phase 4 export, confirmed live, 2 rows — real table backing `DropBox_Attachment`/`Info`, not previously documented** | R/W | `DropBox_Att_DAO` (`Common.DAO.Impl.Messaging`) → `AttachmentDropBoxManager` (both previously missed; zero further callers found, yet 2 live rows exist) |
| `People` | table | R (joined) | `CommunicationsSentDAO`, `TaskDAO`, `TaskGroupDAO` — owned by M01, not introduced here |
| `Tasks` | table, **confirmed live, 41 rows, last modified 2017-07-07** | R/W | `TaskDAO` |
| `TaskGroups` | table, **confirmed live, 0 rows** | R/W | `TaskGroupDAO`, `TaskDAO` (joined) |
| `TaskNotes` | table, **confirmed live, 3 rows, last modified 2017-07-07** | R/W | `TaskDAO` |
| `TaskClients` | table, **confirmed live, 2 rows** | R/W | `TaskDAO` |
| `splitorderids(@ids, ',')` | table-valued function | R | `TaskDAO.UpdateTask` (diffing client/note id lists) |
| `settings` / `settingsgroups` | tables | R (M02-owned) | `OldSettingDAO`; referenced here because `SETTING_AlertsCode`/`SETTING_AlertsDisabled` live there |
| *(none found)* | — | — | `AlertTrigger` definitions themselves are not a table — see Data model note |
| *(none found — `DropBox_User` only)* | — | — | `DropBox_User` alone has no DAO/table; **corrected (Phase 4)**: `DropBox_IM`/`DropBox_Attachment(Info)` DO have a DAO and a live backing table — see `Messaging_IMDropBox`/`Messaging_AttachmentDropBox` rows above |
| *(none found)* | — | — | `Notification`/`NotificationContext` — no DAO exists |

## UI entry points

**None confirmed.** A project-wide search of both real UI projects (`ClockWorkWeb`, 394 files;
`ClockWorkWebAPI`/`ClockWorkWebAPIWeb`, 153 files) and the WinForms tooling (`ClockWorkAPI`, 155 files;
`DynamicScreens`, 144 files; `ReportFunctions`, 92 files) found zero references to any manager, client-manager,
or WCF client proxy for `AlertTrigger`, `AppointmentsReminder`, `IMessaging`/`DropBox`, or `Tasks`. The only
code that touches this module from outside its own layers is:

- `Common.Core/Startup/ClockWorkClientStartupManager.cs` (M22) — reads alert-trigger state at desktop-client
  login to populate two DTO flags that are themselves never read. Layout = `[NEEDS-HUMAN]`.
- `Common.Core/Cards/CardManager.cs` (M01/M22) — would load a "Notifications" dashboard card by reflecting for
  a `CardLoaderNotifications` class that does not exist (see Pain points). Layout = `[NEEDS-HUMAN]`.

Every screen implied by this module's entities (a student-record alerts panel, a reminder toast/dialog, a
staff IM/chat window with a contacts list and file-drop, a personal task list with a tree view) would live in
the WinForms desktop client, whose `.exe` host project is confirmed (Phase 1) to be absent from this
decompile. Layout = `[NEEDS-HUMAN]` for all of them.

## Open questions `[NEEDS-HUMAN]`

1. Is any part of this module actually visible in the desktop client today — a student-record alert panel, a
   reminder pop-up, staff instant messaging, or a personal task list? If the desktop client is confirmed
   retired (Phase 1's open question 1), all four of `AlertTrigger`, `AppointmentsReminder`'s push side,
   `DropBox`/`IMessaging`, and `Tasks` are candidates for "not used at all" in the rebuild-scope synthesis.
   **Refined by Phase 4**: this can no longer be "all four, fully unused" — the live database shows real
   historical activity for two of them: `Tasks`/`TaskNotes`/`TaskClients` have 41/3/2 rows (frozen since
   2017-07-07), and `Messaging_AttachmentDropBox` has 2 rows. `AlertTrigger` has no table of its own to check
   (it lives inside a `settings` row) and `AppointmentsReminder`'s own table is genuinely 0 rows. The open
   question narrows to: confirm with staff whether that historical `Tasks`/DropBox-attachment activity came
   from the desktop client (most consistent with the evidence) or from a one-time migration/import, and
   whether any of it is still in active use today.
2. Where, if anywhere, does the server-side implementation of `IMessaging` live? It is the one WCF contract in
   the entire 170+-contract codebase with no `ClockWorkServer.Common.Services.Impl` implementation found —
   confirm whether it's a separate out-of-process host (like M19's `DataSyncBridge.svc`) that wasn't
   decompiled, or whether the feature was simply never finished server-side. **Still open after Phase 4** —
   the DB export cannot show C# that isn't there — but Phase 4 did find and correct a related gap: a
   complete, non-WCF persistence layer for DropBox (`DropBox_IM_DAO`/`DropBox_Att_DAO` +
   `MessagingDropBoxManager`/`AttachmentDropBoxManager`) was missed by the original pass and is now
   documented (Key finding, Business rule 11). That layer doesn't need `IMessaging` to persist an IM or
   attachment — so this question is now specifically about the *duplex push/presence* half of the feature,
   not persistence.
3. ~~What does `sp_LoadAppointmentsReminder` actually filter on, and does any other mechanism ever populate
   `AppointmentsReminder_Notification` or mark rows notified?~~ **RESOLVED by Phase 4.**
   `sp_LoadAppointmentsReminder`'s body is exactly the plain filter its name suggests, and
   `sp_ChangeAppointmentsReminderStatus` — the only thing that could ever mark a row notified — does not
   exist anywhere in the live database. No DB trigger could be ruled out from this export (trigger
   definitions weren't part of it), but no other mechanism is needed to explain the observed behaviour: a due
   reminder is simply never marked notified, by anything, anywhere.
4. Does UVic actually use the generic `ClockWorkServerEmailReminderJob` (configured against some Report +
   Email Template) to send appointment-reminder emails today? If so, which Report/Template — this would be a
   good target for the Phase 4 DB export to confirm via `ClockWorkServerJob`/`Reports` row data. **Still
   open** — this would require joining `ClockWorkServerJob_JobInfo`/`Reports`/`EmailTemplates` row data (M18/
   M20/M17-owned tables) to find a job parameterized toward an "upcoming appointments" report, which wasn't
   targeted by this pass's leads; flagging for a future targeted check rather than resolving speculatively.
5. ~~Is the `Communications` log ever populated by direct SQL from a stored procedure, or by a code path
   outside this decompile?~~ **RESOLVED by Phase 4.** The `Communications` table does not exist anywhere in
   the live database — not empty, absent from the live schema and the complete live object list. It was
   designed (entity, DAO, manager) but never provisioned in production, full stop; there is no table for any
   mechanism, in or out of this decompile, to have populated.
6. Was `Notifications` (the in-app instructor alert concept) ever implemented anywhere outside this entity
   scaffolding — e.g. an older version of the product, or a planned feature that was dropped? The dashboard
   card slot for it exists and is enabled, suggesting it was at least partially planned. **Still open** — no
   table named anything like `Notification`/`Notifications` was found in the live schema either, consistent
   with "design only," but doesn't positively confirm a dropped-feature history.
7. Confirm the intended meaning of `DropBox_IM.RequiredResponse`/`RequiredReceivingConfirmation` and whether
   there's a UI affordance for them (e.g. a "must acknowledge" message) — inferable from field names only.
   **Still open** — Phase 4 confirms both columns are real (`RequiredResponse`/`ReqReceivingConfirmation` on
   live `Messaging_IMDropBox`, defaulting to `0`), but a live schema export can't reveal UI intent beyond the
   column names already known.
8. *(New, Phase 4)* `Messaging_AttachmentDropBox` has 2 rows but `Messaging_IMDropBox` has 0 — someone saved
   file attachments through this feature at least twice, but apparently never sent a plain text IM through
   it (or it was never persisted). Is this consistent with staff's memory of how the desktop client's DropBox
   feature was actually used (e.g. attachments only, no chat)?

## Pain points and improvement ideas

*(Observations from the code only.)*

- **The single biggest observation for this module**: four independently fully-built modern stacks
  (`AlertTrigger`, `AppointmentsReminder`, `DropBox`/`IMessaging`, `Tasks`) have no confirmed caller anywhere
  in the decompiled UI layers — a concentration of the "built but unreachable" pattern far higher than any
  other module reviewed so far. **The Phase 4 row counts this bullet originally deferred to are now in**:
  `AppointmentsReminder_Notification`/`_PeopleExclusionList`/`_GroupInclusionList` and `Communications` are
  confirmed at 0 rows (`Communications` doesn't even exist as a table); `TaskGroups` is 0 rows; but `Tasks`
  (41), `TaskNotes` (3), `TaskClients` (2), and `Messaging_AttachmentDropBox` (2) all have **real, if tiny
  and historical (frozen since 2017 for the Task tables), production data** — so "drop all four from scope"
  is not quite right. The honest rebuild-scope read is: `AlertTrigger` and `AppointmentsReminder`'s push side
  show zero evidence of ever running; `Tasks` and DropBox-attachments show small amounts of real, old usage
  worth a direct staff conversation before being dropped.
- **`IMessaging` has no server-side implementation class in this decompile at all**, unlike every other one of
  170+ WCF contracts in the product — either a missing assembly/process, or a feature that was speced
  (entities, 4 mappers, full client engine) but never finished server-side. **Correction**: this is true of
  the WCF duplex contract specifically. A separate, complete, non-WCF persistence layer for DropBox
  (`DropBox_IM_DAO`/`DropBox_Att_DAO` + `MessagingDropBoxManager`/`AttachmentDropBoxManager`) does exist and
  was missed by the original pass — it was found by cross-checking the Phase 4 live-schema export's real
  table names (`Messaging_IMDropBox`/`Messaging_AttachmentDropBox`) back against the C# source. That layer
  is itself still uncalled by anything found in this decompile, but it is a materially smaller gap than "no
  server-side code at all."
- **Appointment reminders can never be marked "notified"** in the code found — if the missing bridge to
  `IMessaging` were ever restored without also restoring a call to
  `ChangeAppointmentsReminderNotificationStatus`, every due reminder would repeat on every timer tick
  forever. **Confirmed, not just inferred, by Phase 4**: `sp_ChangeAppointmentsReminderStatus` does not exist
  in the live database at all, so restoring the bridge today would require creating that procedure from
  scratch — it isn't lying dormant waiting to be called.
- **Dead sub-path**: `AppointmentsReminder_GroupInclusionList`/`LoadGroupInclusionList` is fully wired
  (query + cache) but its result is never used by `IsAppointmentsReminderEnable()`.
- **Copy-paste bug**: the "accommodation expiry" alert shows the identical message
  (`"Accommodation expiry date is not filled in"`) whether the date is missing or merely expiring/expired.
- **Inconsistent soft/hard delete across sibling tables in the same feature**: `Tasks.DeleteTask` is a soft
  flag (`isactive=0`); `TaskGroups.DeleteTaskGroup` is a real `DELETE`, with no code found to re-point or null
  out child tasks/sub-groups that referenced the deleted group id.
- **Inconsistent filtering between sibling queries**: `TaskDAO.LoadTasks` excludes `removefromlist=1` rows;
  `TaskDAO.LoadCompletedTasks` has no such filter, so a task hidden-and-then-completed can still resurface in
  a "completed tasks" report.
- **Three different, unrelated settings mechanisms are in play within one small module**: the modern
  `Settings`/`eSettingCode` catalog (required-session-form injection), the legacy per-user `OldUserSettings`
  system (alert-trigger rule storage), and raw `IMiscSafeManager` key/value pairs (appointment-reminder
  enable/interval) — a rebuild should not assume one settings model covers "reminders and alerts" behaviour.
- **`Communications` is pure dead weight as decompiled**: a full log table, DAO, and manager with both a
  write path and a read path, and literally nothing in the codebase calls either. **Confirmed by Phase 4,
  more precisely than "dead weight"**: the table itself does not exist in the live database — it was
  designed and coded but never provisioned, so this isn't a case of a real table silently going unused;
  there was never a real table at all. Either every module that sends a communication to a student was
  supposed to log here and none actually do, or this was superseded by something else (e.g. M17's own
  `EmailHistoryLoggerItem`/`Emailing` log, not deep-dived here) before ever being provisioned.
- **A previously-missed DAO/Core-manager layer for DropBox was found by working backwards from the live
  schema export** — the live tables are named `Messaging_IMDropBox`/`Messaging_AttachmentDropBox`, not
  `DropBox_IM`/`DropBox_Attachment` as the entity classes are, which is almost certainly why a grep-driven
  pass for "DropBox"-named DAOs came up empty the first time. Worth noting as a methodology lesson for any
  future pass: live/physical table names in this codebase do not reliably match entity class names, and a
  table-name-first search (now possible via the Phase 4 export) catches things an entity-name-first search
  misses.
- **`Notifications`' dashboard card silently fails every page load.** `eCardType.Notifications` is enabled
  for all users, but `CardManager.LoadLoggedInUsersCardsAsync` resolves a card loader by reflecting for a
  type named `"CardLoaderNotifications"` that does not exist anywhere in the codebase — every logged-in user's
  dashboard load triggers a caught exception and a logged error for a card slot that can never render.

## Module-fit recommendations (per the task brief)

- **`DropBox`/`IMessaging` → keep documented under M09, do not carve out a dedicated "secure messaging"
  module.** Even though it is a real, distinct feature (staff-to-staff IM with attachments and read
  receipts), it is small (4 entities, 1 contract), its WCF duplex-push half is entirely missing from this
  decompile (its plain persistence half is not — see Key finding/Business rule 11's Phase 4 correction), and
  — more importantly — it is technically inseparable from this module's own appointment-reminder delivery
  mechanism and from M05/M06/M14's live-push notifications: all of them are just different `MessageCode`/
  `eMessageTypeCode` values on the same duplex channel. Splitting it out would mean either duplicating the
  transport description in two places or leaving the reminder-delivery story in M09 incomplete. Recommend a
  short cross-cutting note in Phase 3 (e.g. `cross-cutting/notifications.md`) describing
  `Common.ClientManager.Notifications`/`IMessaging` as the one shared real-time push transport consumed by
  M05, M06, M09 and M14, with this module's write-up as the canonical detail on the IM/attachment/reminder
  side of it.
- **`Tasks` → M09, not M22.** Recommend M22's author does not duplicate this domain. Rationale: `Tasks` has a
  `Reminder` datetime field directly analogous to `AppointmentReminder.NotificationDatetime`, it is a
  personal/shared to-do-with-optional-reminder tool in the same "something needs a staff member's attention"
  spirit as this module's other on-demand features (`AlertTrigger`, the unimplemented in-app `Notifications`),
  and it shares no code, table, or concept with M22's actual membership (platform bootstrap, licensing,
  encryption, caching, connection strings) — it would be a worse fit there than here, even though the fit here
  is itself imperfect (a task is self-managed, not something the system proactively alerts anyone about).
