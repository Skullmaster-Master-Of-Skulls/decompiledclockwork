# M21: Audit, snapshots and data lifecycle

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{ClockWorkAudit,ClockWorkSnapshot,
Snapshot,General,MarkedForDeletion,OperationContexts,Legacy/{Appointment,DynamicData,ActionPlan,
ServiceProviders}}` (all files read), `Common.Core.ClockWorkAudit` (`ClockWorkAuditManager` + all 12
`AuditHandlers/*.cs` read in full), `Common.ICore/ICore/{ClockWorkAudit,ClockWorkSnapshots,MarkedForDeletion,
Legacy}`, `Common.Core/TechnoPro/Common/Core/{ClockWorkSnapshots,MarkedForDeletion(+
MarkedForDeletionImplementations, all 10 type handlers read),AppointmentLog,Legacy,
Appointments/AppointmentHistoryManager.cs}`, `Common.DAO`/`Common.DAO.Impl` equivalents for all of the above,
`Common.DAO.Snapshot` (`SnapshotDAO.cs`, `Encryptors.cs` — read in full), `ClockWorkServer.Contracts`
(`IClockWorkAudit`, `IAppointmentLog`, `ILegacyAppointment` + `DTO/{ClockWorkAudit,AppointmentLog,General,
Legacy/{Appointment,DynamicData}}`), `ClockWorkServer.Common.Services.Impl`
(`ClockWorkAuditServiceManager`, `AppointmentLogServiceManager`, `LegacyAppointmentServiceManager`),
`Common.ClientManager.Core`/`.ICore` + `Common.Rest.ClientManager.Core` (`ClockWorkAudit`, `Legacy/Appointment`
client managers), `Common.Core.Mappers` (`General`, `Legacy/{Appointment,DynamicData}`), `Common.WCF`
(`MsmqServiceHost.cs`, `MsmqAdapter.cs` — cross-ref infra), `ClockWorkAPI/HistoryLog.cs`. Searched for
callers/UI entry points across `ClockWorkWeb` (394 files), `ClockWorkAPI` (155), `DynamicScreens` (144),
`ReportFunctions` (92), `Common.ClientManager.Core`, `Common.Rest.ClientManager.Core`, `Common.Core.Jobs` —
results below, mechanism by mechanism. Cross-referenced without re-deriving: M05 (`AppointmentLog`'s trigger
side, `eAppointmentChangeLogEntryType`/`eHowModifiedCode`/`eAppointmentModifiedItemType`), M03
(`ILegacyActionPlan`/`ActionPlanNote`/`ActionPlanTask` — confirmed dead, see M03), M13
(`LegacyServiceProviderRequestDetail`/`ServiceProvidersOriginal` — confirmed partially live, see M13), M19
(the full `ILegacyDynamicData` contract that `LegacyStudentNote` is one DTO of), M20 (the Hangfire job engine
that nothing in this module actually uses), M02/M22 (the `Settings`/`eSettingCode` values several audit
checks read, owned elsewhere). | Coverage: all operations on `IClockWorkAudit` (1), `IAppointmentLog` (3),
`ILegacyAppointment` (1) mapped — 5 of 5. **`MarkedForDeletion` and both `ClockWorkSnapshot`/`Snapshot`
export mechanisms confirmed to have no WCF contract at all** (Core/DAO-level only, zero callers found).
**`AppointmentHistoryManager.LoadAppointmentChangeLog` confirmed to have no WCF contract either** (Core-manager-only).

## Key finding: this module is seven unrelated mechanisms, not one "audit" system — and most of them are either unreachable, unfinished, or both

Phase 1 already flagged that `ClockWorkAudit` is a self-diagnostic tool, not a user-action audit trail, and
that `Common.DAO.Snapshot` is a config-export tool, not a point-in-time audit mechanism. Tracing all seven
domains assigned to this module end-to-end confirms that framing and goes further: **there is no "audit
system" in Clockwork in the sense a reader would assume from the name.** Each mechanism below was built by a
different part of the product for a different reason, most were never finished and/or never wired up to any
caller, and the one piece that *is* genuinely live and heavily used (`AppointmentLog`'s write side) is a
narrow per-appointment change log, not a general audit trail. Specifically, correcting the plan's own working
assumption about `General`/`ModificationHistoryItem`: **it is not "the closest thing to a real audit trail,
inherited by many entities" — it is used by exactly one entity in the entire ~1,375-file domain model**
(`VetsBenefitApplication`), and even that one usage is never displayed in the web UI. See §2 below.

1. **`ClockWorkAudit`** — a system self-diagnostic/config health-checker. Fully built (Core manager → WCF
   contract → WCF `ServiceManager` → WCF client manager → REST client manager), reflection-dispatching to 12
   independent check classes. **Zero callers found anywhere** (`ClockWorkWeb`, `ClockWorkAPI`,
   `DynamicScreens`, `ReportFunctions`, `Common.Core.Jobs` all searched, all empty). `[CODE]`
2. **`General`/`ModificationHistoryItem(Base)`** — a generic "who/when created/modified this record" type.
   Used by exactly one entity (`VetsBenefitApplication`), as a composed property, not inheritance; the richer
   of its two variants has zero users at all. Not a general audit mechanism in practice. `[CODE]`
3. **`ClockWorkSnapshot`/`Common.DAO.Snapshot`/`Snapshot`** — confirmed **two separate, both fully
   unreachable** config/data export mechanisms: a literal SQL-insert-script generator
   (`Common.DAO.Snapshot.SnapshotDAO`, 7 `eSnapshotArea` groups) and a binary (XML `DataSet`) export **and
   restore** tool (`Common.Core.ClockWorkSnapshots.ClockWorkSnapshotManager`, 22 `eSnapshotDataGroup` flags).
   Neither has a WCF contract, a UI caller, or a job trigger. `[CODE]`
4. **`MarkedForDeletion`** — a soft-delete rule/job queueing scaffold. Unlike the others, this one is not
   just *unreached*, it is substantially **unfinished internally**: empty SQL command strings, `NotImplementedException`,
   and 9 of its 10 per-record-type handler classes are empty placeholder classes incompatible with their own
   factory. `[CODE]`
5. **`OperationContexts`** — confirmed pure infrastructure: 7 plain data subclasses of the generic
   `OperationContext`, each adding one or two fields a particular manager/DAO needs, threaded through
   `OperationContext` parameters. Not a feature, not persisted, no enum. `[CODE]`
6. **`AppointmentLog`** — the one genuinely live, heavily-used mechanism here: every appointment create/
   update/cancel/delete call in M05 triggers it. But it is narrow (5 of ~17 possible change-types are
   actually captured) and its *read* side turns out to be **three** overlapping, independently-built history
   viewers sharing the same two write-side tables, none of which has a confirmed UI caller. `[CODE]`
7. **`Legacy`** (narrow slice only, per scope) — `ActionPlanNote`/`Task` and `LegacyServiceProviderRequestDetail`
   are already covered: see M03 (confirmed dead) and M13 (confirmed partially live) respectively, one-line
   pointers only, not re-investigated here. `AppointmentModifiedHistoryItem` turned out to be a genuine,
   working appointment-history **view-model** (one of the three readers in point 6) — not legacy-dead at all,
   just "Legacy"-namespaced. `LegacyStudentNote` is a minor note-value DTO belonging to M19's
   `ILegacyDynamicData` legacy-data decrypt/migration tooling — described here at the scope requested, full
   contract left to M19. `[CODE]`

## Purpose

This module documents seven mechanisms that Phase 1 grouped together because their names evoke "audit,"
"snapshot," or "lifecycle," but which are **not one system**: (1) `ClockWorkAudit`, a system
self-diagnostic/config health-checker aimed at TechnoPro support or an institution admin, not a record of
user actions; (2) `General`/`ModificationHistoryItem`, a generic created/modified metadata type that turns
out to be almost entirely unused; (3) two independent, both-unreachable config/reference-data export tools
under the "Snapshot" name, for cloning settings/permissions/templates/reference data onto another Clockwork
instance; (4) `MarkedForDeletion`, an unfinished soft-delete rule-and-job scaffold for purging old
files/records across several subsystems; (5) `OperationContexts`, internal plumbing with no user-facing
behaviour; (6) `AppointmentLog`, a real and heavily-used per-appointment change log (write side) with three
overlapping, independently-built history viewers (read side); (7) two specific legacy entities
(`AppointmentModifiedHistoryItem`, `LegacyStudentNote`) carved out of a 9-file `Legacy` domain whose other
members are already documented in M03/M13. `[CODE]`

## Actors and roles

- **System** — the only actor with a *confirmed* live code path in this module: every appointment mutation in
  M05 automatically fires `AppointmentLog`'s write side (`LogAppModificationsPreChangeCommitted` and
  `LogAppCreation`/`LogAppModifications`/`LogAppDeletion`). `[CODE]`
- **Staff (intended, not confirmed reachable)** — would view an appointment's change history (three different
  ways exist in code, see §6), would trigger a config snapshot export/restore, would define and run
  deletion-rule jobs, would run or review audit checks. For all four of these, no UI caller was found
  anywhere in this decompile. `[CODE]`/`[NEEDS-HUMAN]`
- **TechnoPro vendor support (inferred)** — `ClockWorkAudit`'s SMTP check sends a real test email to a
  hardcoded `admin@clockworks.ca` address (TechnoPro's own domain, not the institution's), and several other
  checks ("is the new job system configured," "are DB roles correct," "is self-reg configured consistently")
  read like a remote-support diagnostic script rather than an institution-admin feature. `[CODE]`/`[INFERRED]`
- **Admin/DBA (would-be, unreachable)** — the natural actor for Snapshot export/restore (its own safety check
  — "there should only be one admin user in this database" — assumes a DBA cloning config onto a fresh
  instance) and for defining `MarkedForDeletion` rules, but no code path reaches either. `[INFERRED]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M21-001 | Run every enabled self-diagnostic check | System/Staff (intended) | `IClockWorkAudit` has one WCF op taking a single `eClockWorkAuditType`; the in-process `ClockWorkAuditManager.ExecuteFullAudit()` loops every type whose `[ClockWorkAuditType]` attribute isn't `IsDisabled` and runs each — but `ExecuteFullAudit` itself is **not** exposed on the WCF contract, only the single-type op is, so "run everything" is reachable only in-process. | `[CODE]` `IClockWorkAuditManager.ExecuteFullAudit`, `IClockWorkAudit.ExecuteAudit` | [CODE] |
| CW-M21-002 | Run one named self-diagnostic check | System/Staff (intended) | `ExecuteAudit(AuditType)` reflection-loads `TechnoPro.Common.Core.ClockWorkAudit.AuditHandlers.{AuditType}`, instantiates it, and calls its `ExecuteAudit()`; a load/instantiate/run failure is caught and turned into one `Failed` check rather than throwing. No caller found anywhere (web, WinForms, jobs). | `[CODE]` `ClockWorkAuditManager.ExecuteAudit`, `ClockWorkAuditServiceManager`, `ClockWorkAuditClientManager`, `ClockWorkAuditRestClientManager` | [CODE] |
| CW-M21-003 | Check: login settings configured | System (intended) | Loads the `LOGIN_AuthenticationContext`/`LOGIN_AuthorizationContext` XML settings (M01/M22) and fails if either is missing or every context item in it is disabled. Does not check that the configuration actually *works*, only that it exists. | `[CODE]` `AuditHandlers.LoginSettings` | [CODE] |
| CW-M21-004 | Check: data-sync preview/import reports | System (intended) | Runs 5 configured report ids (M18) with dummy parameters (e.g. `studentno=1234567`) and checks the result has the expected columns, distinguishing hard failures (missing required columns) from warnings (missing optional columns like `middlename`). | `[CODE]` `AuditHandlers.DataSyncReports` | [CODE] |
| CW-M21-005 | Check: dynamic-field control ids referenced by settings | System (intended) | Confirms 10 `eSettingCode` values and 1 modern `Setting` that are supposed to point at a DynamicForms control id (M16) actually resolve to a real field. | `[CODE]` `AuditHandlers.ControlIdsInSettings` | [CODE] |
| CW-M21-006 | Check: accommodation letter templates render | System (intended) | Loads every template in the `accommodations` template group (M17) and actually **renders a real PDF mail-merge** for each, using a hardcoded dummy context (`PersonId=1`), to prove the merge pipeline and template are both working — a live side effect, not a passive read. | `[CODE]` `AuditHandlers.AccommodationLetters` | [CODE] |
| CW-M21-007 | Check: list/dropdown controls have non-empty lookup lists | System (intended) | For every active DynamicForms screen (M16), finds every droplist/radio/multi-checkbox/file-list/staff-combo/listview/accommodation-droplist field and confirms its configured lookup-list group actually has items (or, for staff combo boxes, that a group id is configured at all). | `[CODE]` `AuditHandlers.ListControls` | [CODE] |
| CW-M21-008 | Check: scheduled-job configuration and recency | System (intended) | Branches on a raw misc-setting (`LoadMiscSettingValue(1340)`) to decide whether the institution is on the new Hangfire job system (M20) or the legacy Windows Scheduled Task system; checks the batch data-sync job and 3 expected email-reminder jobs exist and ran within the last 2 days. | `[CODE]` `AuditHandlers.DailyJob` | [CODE] |
| CW-M21-009 | Check: point-of-contact appointment types configured | System (intended) | Confirms the `SETTING_PointOfContactAppointmentTypeGroupIds` setting (M09/M05) names real appointment-type groups, that app types exist in them, and that each has an associated per-appointment DynamicForms screen. | `[CODE]` `AuditHandlers.PointOfContact` | [CODE] |
| CW-M21-010 | Check: outbound email works | System (intended) | Sends a **real** test email via `EmailManager`/`TPMailMan` (M17) from and to a hardcoded `admin@clockworks.ca` address and checks the send result status. | `[CODE]` `AuditHandlers.Smtp` | [CODE] |
| CW-M21-011 | Check: 3 unrelated "best practice" settings | System (intended) | Confirms `ButtonHide-Notify-Staff`=true, `Use-Old-Test-Screen`=false, `Use-Student-Middlenames`=true (all legacy `OldUserSettings`, M02) — no stated rationale in code, reads as a TechnoPro-authored checklist. | `[CODE]` `AuditHandlers.Misc` | [CODE] |
| CW-M21-012 | Check: database separation and role membership | System (intended) | Confirms the "files" database is a genuinely separate database from the main ClockWork DB, and checks SQL-login role membership (via `sp_helpuser`) on three distinct connections: the main DB, the files DB, and the DB-patch/update connection. | `[CODE]` `AuditHandlers.Database`, `ClockWorkAuditDAO.GetCurrentUserPrivileges` (`sp_helpuser`) | [CODE] |
| CW-M21-013 | Check: self-registration button configuration consistency | System (intended) | Fails unless the per-user `SETTING_UseAccommodationRequests` (M02) and the per-instance `MODULES_ENABLED_SelfReg` (M22) flags **agree** (both on or both off) — a mismatch is reported as a configuration error either way. | `[CODE]` `AuditHandlers.SelfRegButton` | [CODE] |
| CW-M21-014 | Check: "Use ClockWork Server" flag enabled | System (intended) | Single boolean check of `SETTING_UseClockWorkServer` (ties to Phase 1's `ClientCache.IsClockWorkServerEnable`/client-connection-mode switch, M22). | `[CODE]` `AuditHandlers.UsingClockWorkServer` | [CODE] |
| CW-M21-015 | Generic "who/when created/modified" metadata (lean variant) | System (intended, almost unused) | `ModificationHistoryItemBase` (`DateCreated`, `WhoCreatedPersonId`, `DateLastModified`, `WhoLastModifiedPersonId`, raw ints) is populated by exactly one DAO row-mapper call in the whole codebase, for one entity. | `[CODE]` `VetsBenefitApplicationDAO` → `ModificationHistoryItemDAO.GetModificationHistoryItemBaseFromRecord` | [CODE] |
| CW-M21-016 | Shared row-mapping helper for the above | System | A `static` convenience method, not a DAO operation in the normal sense — reads 4 columns (optionally prefixed) off *any* `IDataReader` and builds a `ModificationHistoryItemBase`. `IModificationHistoryItemDAO` itself declares **zero** members; this static method is the DAO class's only real content. | `[CODE]` `ModificationHistoryItemDAO.GetModificationHistoryItemBaseFromRecord`, `IModificationHistoryItemDAO` (empty interface) | [CODE] |
| CW-M21-017 | Generic "who/when created/modified" metadata (rich variant) | — | `ModificationHistoryItem` (same 4 concepts, but `WhoCreated`/`WhoLastModified` are full `PersonBase` objects) has a complete entity+DTO+mapper, but **zero consumers of any kind** — no entity holds one, no DAO populates one. Pure dead scaffolding. | `[CODE]` `ModificationHistoryItem.cs`, `ModificationHistoryItemMapper.cs` (no other caller found) | [CODE] |
| CW-M21-018 | Export selected config/reference data as a literal SQL insert script | Admin/DBA (intended) | `SnapshotDAO.GenerateSqlQueries(destinationPassword, eSnapshotArea[])` reflection-dispatches each requested `eSnapshotArea` (7 values) to its own `GenerateSqlQueriesToReproduce*` method, which reads live rows from ~25 config/reference tables and emits literal `INSERT INTO` statement text (wrapped in `IDENTITY_INSERT`/`GO`), **re-encrypting** any flagged-encrypted column using the *destination* database's own encryption key/password rather than the source's. No WCF contract, no Core-manager wrapper, no caller anywhere. | `[CODE]` `Common.DAO.Snapshot.SnapshotDAO`, `ISnapshotDAO` | [CODE] |
| CW-M21-019 | Export selected table groups as a binary snapshot file | Admin/DBA (intended) | `IClockWorkSnapshotManager.GetClockWorkSnapshot(eSnapshotDataGroup flags)` (22 flag values, corrected from 23) resolves each requested group to a fixed table-name list, reads every row of each table that exists, decrypts flagged-encrypted columns with the **source's** encryption, and serializes the whole thing as one XML `DataSet` (`WriteXml` with schema) inside a `BinaryFile`. Fully built (Core manager → DAO), but **no WCF contract exists for it at all**, and no caller was found anywhere. | `[CODE]` `ClockWorkSnapshotManager.GetClockWorkSnapshot`, `ClockWorkSnapshotDAO` | [CODE] |
| CW-M21-020 | Restore a binary snapshot file into the current database | Admin/DBA (intended) | `RestoreClockWorkSnapshot(BinaryFile, eSnapshotDataGroup, allowMultiUser=false)` parses the XML `DataSet` back, **refuses to proceed unless the destination `people` table has ≤1 row** (i.e. a fresh/near-empty install) unless explicitly overridden, then truncates (or deletes) each matching table in dependency order and re-inserts every row (re-encrypting flagged columns with the destination's key), reporting per-table row counts/errors. Same reachability gap as CW-M21-019: no contract, no caller. | `[CODE]` `ClockWorkSnapshotManager.RestoreClockWorkSnapshot`, `ClockWorkSnapshotDAO.RestoreClockWorkSnapshot` | [CODE] |
| CW-M21-021 | Mark a specific list of record ids for deletion | System/Staff (intended, the one working piece) | `MarkItemsForDeletion(inProductionMode, type, ids)` is the single genuinely functional operation in this whole domain: it calls stored procedure `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` (against a separate `ClockWorkTracking` database connection, not the main ClockWork DB) and reads back an `Added`/`Deleted`/`NoChange` action per id. **No caller of this method was found anywhere** in the decompile either, though — it is reachable only by hand-calling the manager. | `[CODE]` `MarkedForDeletionItemDAO.MarkItemsForDeletion`, proc `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` | [CODE] |
| CW-M21-022 | Exempt / un-exempt an item from deletion | Staff (intended, broken) | `IsExemptFromDeletion` exists as an entity field, and `ExemptMarkedForDeletionItem`/`UnExemptMarkedForDeletionItem` exist as DAO methods — but **both execute `ExecuteNonQuery("")`**, a literal empty SQL string. The feature is wired end-to-end but does nothing. | `[CODE]` `MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem/UnExemptMarkedForDeletionItem` | [CODE] |
| CW-M21-023 | Load or delete a single marked-for-deletion item by id | Staff (intended) | `LoadMarkedForDeletionItemById`/`DeleteMarkedForDeletionItemById` both `throw new NotImplementedException()`. | `[CODE]` `MarkedForDeletionItemDAO` | [CODE] |
| CW-M21-024 | Load all marked-for-deletion items of a given type | Staff (intended) | `LoadMarkedForDeletionItemsByType` also `throw new NotImplementedException()` — there is no way, anywhere in this codebase, to list what is currently queued for deletion. | `[CODE]` `MarkedForDeletionItemDAO.LoadMarkedForDeletionItemsByType` | [CODE] |
| CW-M21-025 | Define / enable / disable a deletion job | Staff (intended) | `MarkedForDeletionJob` (type, rule type, `NumDays`/`CutoffDate`/`CustomReportId`, `IsActive`, `Memo`, free-form `Args` dictionary) is a real, reasonably rich entity — but every one of its DAO operations (`LoadAllJobs`, `LoadJobsByType`, `UpdateJob`, `EnableJob`, `DisableJob`) executes against an **empty SQL command-text string**, and the row-mapper (`GetMarkedForDeletionJobFromRecord`) is a bare `NotImplementedException`. No job can actually be created, listed, or toggled. | `[CODE]` `MarkedForDeletionJobDAO` (all methods) | [CODE] |
| CW-M21-026 | Discover which records currently match a job's rule | Staff/System (intended) | `IMarkedForDeletion.FigureOutNewItemsToBeMarkedForDeletion(job, runInProductionMode)`, dispatched per `eMarkedForDeletionType` by `MarkedForDeletionFactory` reflecting into `MarkedForDeletion{Type}` classes. **Only 1 of 10 type classes (`ExamFiles`) is a real implementation**, and even it only supports 2 of the 5 `eMarkedForDeletionRuleType` values (returns an explicit "not implemented" error for the other 3). The other 9 (`AltFormatFiles`, `ArchivedAppointments`, `ArchivedReports`, `DynamicFormFileList`, `DynamicFormSingleFile`, `InventoryFiles`, `LookupCourses`, `NotetakerFiles`, `Students`) are **empty classes that don't implement `IMarkedForDeletion` or inherit `MarkedForDeletion_Base` at all** — if the factory ever resolved one of them, the cast in `GetInstance` would throw. | `[CODE]` `MarkedForDeletionFactory.GetInstance`, `MarkedForDeletionExamFiles` (real), 9 empty sibling classes | [CODE] |
| CW-M21-027 | Move marked items into a temporary/archive area before purge | Staff/System (intended) | `MoveMarkedItemsToTemp` on `MarkedForDeletionExamFiles` constructs a `MarkedForDeletionArchiveManager` and then immediately `throw new NotImplementedException()` without calling it; that archive manager's own only method, `MoveExamFilesToArchives`, is a **silent no-op empty method body** (not even a `NotImplementedException`). | `[CODE]` `MarkedForDeletionExamFiles.MoveMarkedItemsToTemp`, `MarkedForDeletionArchiveManager.MoveExamFilesToArchives` | [CODE] |
| CW-M21-028 | Permanently delete temp items | Staff/System (intended) | `DeleteTempItems` on `MarkedForDeletionExamFiles` is `throw new NotImplementedException()`. Nothing in this system can ever actually free storage, even for the one type with real discovery logic. | `[CODE]` `MarkedForDeletionExamFiles.DeleteTempItems` | [CODE] |
| CW-M21-029 | Orchestrate: run every active job / run one job now | Staff/System (intended) | `MarkedForDeletionJobManager.ExecuteAllActiveMarkedForDeletionJobs()` and `ExecuteMarkedForDeletionJob(id)` (the two methods that would tie discovery → mark → move → delete together into one run, and that an M20 scheduled job would call) are both `throw new NotImplementedException()`. Confirmed **not referenced by any Hangfire job** in `Common.Core.Jobs`. | `[CODE]` `MarkedForDeletionJobManager.ExecuteAllActiveMarkedForDeletionJobs/ExecuteMarkedForDeletionJob` | [CODE] |
| CW-M21-030 | Per-subsystem operation-context plumbing | System (infra, not a feature) | 7 plain subclasses of `OperationContext`, one per subsystem, each adding the 1–2 extra fields that subsystem's managers/DAOs need (IIS app-pool name/runtime version; Azure storage key; which module a confidentiality-agreement gate applies to; a batch-data-sync log id; the server file-storage folder path; the list of service-provider types; the resolved instance name). Confirmed used internally wherever that subsystem's `OperationContext` parameter is constructed — not a user-facing feature, no enum, nothing persisted. | `[CODE]` `ApplicationPoolOperationContext`, `AzureStorageOperationContext`, `ConfidentialityAgreementOperationContext`, `DataSyncOperationContext`, `FileStorageOperationContext`, `ServiceProvidersOperationContext`, `SettingsOperationContext` | [CODE] |
| CW-M21-031 | Fire a one-way appointment-log message on create/modify/delete | System | `IAppointmentLog` (`LogAppCreation`/`LogAppModifications`/`LogAppDeletion`, all `[OperationContract(IsOneWay=true)]`) is the WCF surface M05 calls on every appointment mutation (cross-ref M05, already documented as the trigger point, not re-derived here). The three request DTOs inherit `BaseMsmqMessageReq` (`SecureToken`+`NRetries`), and genuine MSMQ WCF-hosting infrastructure exists (`Common.WCF.MsmqServiceHost`/`MsmqAdapter`, real `net.msmq://` endpoints/queue creation) — but the service-manager implementation itself is a plain synchronous call, and no `.svc`/binding config confirms whether the live endpoint actually runs over MSMQ or a normal binding. | `[CODE]`/`[NEEDS-HUMAN]` `IAppointmentLog`, `AppointmentLogServiceManager`, `BaseMsmqMessageReq`, `MsmqServiceHost` | [CODE] |
| CW-M21-032 | Record a coalesced "what changed" entry per appointment edit | System | `AppointmentLogDAO.LogAppModifications` upserts one `appointmentsmodifieddates` row per (appointment, who-modified, how-modified-code) combination, **collapsing** any further edits by the same person within 2 seconds into the same row (OR-ing the changed-flag columns) rather than inserting a new row each time. Only 5 of the table's 11 `changed_*` columns are ever set by this method (`room`, `memo`, `attendees`, `cancelled`, `icons`) — the other 6 (`description`, `noshow`, `course`, `other1`, `other2`, `datetime`) exist in the schema (confirmed from the read-side query) but are never written here. | `[CODE]` `AppointmentLogDAO.LogAppModifications`, table `appointmentsmodifieddates` | [CODE] |
| CW-M21-033 | Record a deletion tombstone | System | On deletion specifically, also inserts one row into `appointmentsdeleteddates` (appointment id, who, when) — a separate, smaller table from the modified-dates one. | `[CODE]` `AppointmentLogDAO.LogAppModifications` (delete branch), table `appointmentsdeleteddates` | [CODE] |
| CW-M21-034 | Snapshot the full appointment row before any change commits | System | `LogAppModificationsPreChangeCommitted(appointmentId)` is called directly on the DAO (bypassing the Manager/WCF layer entirely) from essentially every appointment-mutating manager in M05/M06/M07/M08/M10 (`AppointmentManager`, `BaseAppointmentManager`, `ListAppointmentManager`, `AppointmentAttendeeManager`, `AppointmentIconManager`, `AppointmentCancelInfoManager`, `WorkshopAppointmentManager`, `TestBookingManager`, `RecurringAppointmentManager`, `PointOfContactManager`, `ClockWorkSyncAppointmentManager` — 40+ call sites). It inserts a full before-image of the `appointments` row (plus a baked-in list of current attendee person-ids) into `archive_appointments`, tagged `auditaction='PRE'`. Despite having its own WCF request DTO (`LogAppModificationsPreChangeCommittedReq`), **it has no corresponding WCF operation** on `IAppointmentLog` — the DTO is unused scaffolding; the real call path is direct and synchronous. | `[CODE]` `AppointmentLogDAO.LogAppModificationsPreChangeCommitted`, table `archive_appointments` | [CODE] |
| CW-M21-035 | View a simple "what fields changed, by whom, when" list for an appointment | Staff (intended) | `ILegacyAppointment.LoadAsAppointmentModifiedHistory` → `LegacyAppointmentManager`/`LegacyAppointmentDAO` runs a `UNION` query over `appointments`+`appointmentsmodifieddates`+`people` producing one `AppointmentModifiedHistoryItem` per Created/Modified/Deleted event (`Action`, `ActionDate`, `ActionBy`, and `ActionDetails` = comma-joined list of which of the 11 `changed_*` flags were set). Fully built with WCF + REST + WinForms client-manager layers. **A byte-for-byte duplicate of the same SQL** also exists directly in the WinForms tier (`ClockWorkAPI.HistoryLog.GetAppointmentModifiedHistory`, using raw `UnivDataAdapter`/`TripleDES`, bypassing WCF entirely) — but **no caller was found for either copy** anywhere in this decompile. | `[CODE]` `ILegacyAppointment`, `LegacyAppointmentDAO.LoadAsAppointmentModifiedHistory`, `ClockWorkAPI.HistoryLog.GetAppointmentModifiedHistory` | [CODE] |
| CW-M21-036 | Reconstruct an appointment's full state at each point in its history | Staff (intended) | `IAppointmentHistoryManager.LoadAppointmentChangeLog(appId)` is a **third, independent and richer** history reader: it replays every `archive_appointments`/`archive_attendees`/`archive_appointmentMemos` snapshot for the appointment (fully rehydrated as a typed `BaseBasicAppointment`, via the same loader helpers used for a *live* appointment, not just a list of changed-column names), attributes each one to a staff member by **fuzzy-matching timestamps against `appointmentsmodifieddates` within a 2-second window** (the two tables have no FK between them), and synthesizes a single "Added" entry from the live row if no history exists yet. **This Core manager has no WCF contract, no ServiceManager, and no caller of any kind** — more unreachable than CW-M21-035, which at least has a full WCF stack. | `[CODE]` `AppointmentHistoryManager.LoadAppointmentChangeLog`, `AppointmentHistoryDAO` | [CODE] |
| CW-M21-037 | Save a legacy per-student dynamic-field note value | Staff (via M19 tooling) | `LegacyStudentNote` (`PersonId`, `ControlId`, `ControlValue`) is a minimal single-value note object saved via `LegacyDynamicDataManager.SaveLegacyStudentNote` → `LegacyDynamicDataDAO.SaveLegacyStudentNote`, part of the legacy-encrypted-DynamicData preview/re-encryption toolset (`GetDynamicDataDecryptedPreviewItems`/`ReverseEncryptionOnData`) whose full `ILegacyDynamicData` WCF contract belongs to M19 (not re-derived here per scope). | `[CODE]` `LegacyStudentNote`, `LegacyDynamicDataManager.SaveLegacyStudentNote` | [CODE] |

## Phase 4 live-database findings

- **`sp_MAINT_MARKEDFORDELETION_MarkForDeletion` is confirmed absent from this schema export — expected, not
  a contradiction.** The live database export covers the main `ClockWork` connection; this module's own text
  already establishes the procedure runs on a *separate* `ClockWorkTracking` connection (Business rule 12).
  Its absence here is consistent with, not contrary to, that finding — it simply wasn't captured because this
  export is scoped to the main database. `[CODE: live schema export]`
- **`sp_helpuser` is also confirmed absent from this export, for a different, equally expected reason: it is
  a genuine built-in SQL Server system stored procedure** (lists role memberships for the current login),
  not first-party Clockwork code — system procedures live in `master` and aren't returned by a query scoped
  to user-created objects. This module's own prose and DB-objects table already label it correctly
  ("SQL Server system procedure"); this resolves any ambiguity the centrally-tracked
  `db-objects-referenced.md`'s bare one-line mention of `sp_helpuser` (with no qualifying context) might
  otherwise suggest — it is infrastructure CW-M21-012's audit check calls *against* three connections, not
  custom Clockwork code on any of them. `[CODE: live schema export]`
- **Module-ownership resolved: `AppointmentLastModifiedDate` and `DeletedAppointments` are both M21's, not
  M05's.** Both are confirmed live views; reading their bodies settles the question by showing both are built
  directly on tables this module's own `AppointmentLog` write-side already owns, not on M05's live
  `appointments`/`attendees` tables:
  - `AppointmentLastModifiedDate` is `SELECT appointmentid, MAX(datemodified) AS lastdatemodified FROM
    appointmentsmodifieddates GROUP BY appointmentid` — a thin convenience view directly over
    `appointmentsmodifieddates` (CW-M21-032's own table). `[CODE: AppointmentLastModifiedDate]`
  - `DeletedAppointments` is a much richer view joining `archive_appointments` (filtered
    `WHERE a.auditaction='DEL'`) to `archive_attendees`, `people`, `AppointmentTypes`/`AppointmentTypeGroups`,
    `archive_AppointmentMemos`, `AppointmentCancelledReason`/`CancelReason`, `AppointmentShowTimeAs`, and a
    previously-undocumented table, `AppointmentNotesArchive` (archived PerAppointment Dynamic-Forms control
    values: `dataid`/`personid`/`appointmentid`/`controlid`/`controlvalueint`/`controlvaluedatetime`/
    `controlvaluebinary`, 311 rows) — i.e. a full reconstruction of a deleted appointment's details,
    attendees, cancellation reason, memo, and archived custom-field values in one query. This **directly and
    partially resolves Open question 7**: `'DEL'` (uppercase, SQL Server's default collation makes this
    case-insensitive against the C# side's `'del'`) is confirmed as a real, used `auditaction` value with a
    dedicated reader built around it — though which M05 write path sets it remains outside this module's
    evidence (M05 territory, per the open question's own scope). `[CODE: DeletedAppointments]`
- **Row-count confirmation that `AppointmentLog`'s write side is the heavily-used mechanism this module
  already identified it as**: `archive_appointments` 1,642,346 rows, `AppointmentsModifiedDates` 1,231,830,
  `archive_attendees` 133,955, `archive_appointmentMemos` 18,153, `appointmentsdeleteddates` 15,586. The live
  `AppointmentsModifiedDates` table is confirmed to have exactly the 11 `changed_*` columns Business rule 16
  describes (`changed_datetime/description/room/memo/attendees/cancelled/noshow/course/other1/other2/icons`)
  — matching the predicted column list precisely. `[CODE: live schema export]`

## Business rules

1. **`ClockWorkAudit`'s "run everything" mode skips any type flagged `IsDisabled`** in its
   `[ClockWorkAuditType]` attribute — currently only `Unknown`. `[CODE]` `ClockWorkAuditManager.ExecuteFullAudit`
2. **A check-handler load/run failure is swallowed into a single `Failed` check, not thrown** — the audit
   system is defensive about its own checks misbehaving. `[CODE]` `ClockWorkAuditManager.ExecuteAudit`
3. **The SMTP check sends a real email to a hardcoded TechnoPro-owned address** (`admin@clockworks.ca`), not
   a configurable or institution-specific one. `[CODE]` `AuditHandlers.Smtp`
4. **The accommodation-letter check performs a real mail-merge render** for every active template in the
   `accommodations` group, using a hardcoded dummy `PersonId=1` — a live side effect disguised as a passive
   diagnostic. `[CODE]` `AuditHandlers.AccommodationLetters`
5. **The daily-job check's entire logic branches on which job engine is configured** (new Hangfire vs. legacy
   Windows Scheduled Task), read from a raw numeric misc-setting key (`1340`), not the modern `Settings` catalog.
   `[CODE]` `AuditHandlers.DailyJob`
6. **"Has this job run recently" is always a hardcoded >2-day staleness threshold**, reused identically by both
   the new-engine and old-engine branches of the daily-job check. `[CODE]` `AuditHandlers.DailyJob`
7. **The self-reg-button check fails on disagreement, not on either flag's value** — it is satisfied by both
   flags being off just as much as by both being on; only a mismatch between the per-user and per-instance
   settings is flagged. `[CODE]` `AuditHandlers.SelfRegButton`
8. **No permission or role check gates any `ClockWorkAudit`/`AppointmentLog` WCF operation** beyond requiring
   an authenticated WCF session — confirmed by reading every `ServiceManager` in this module; none consult
   `IPermissionManager`/group membership, and a project-wide search of M02's permission-flag catalog found no
   entry naming audit, snapshot, or deletion at all. `[CODE]`
9. **`ModificationHistoryItemBase` is populated for exactly one entity** (`VetsBenefitApplication`), via a
   shared static row-mapper that reads 4 optionally-prefixed columns off any `IDataReader` — it is not a base
   class any entity inherits, and the richer `ModificationHistoryItem` (full `PersonBase`) variant has zero
   consumers at all. `[CODE]`
10. **Both Snapshot export mechanisms re-encrypt sensitive columns for the *destination* database's key**, not
    the source's — `SnapshotDAO` takes an explicit `DestinationClockWorkDatabasePassword` parameter;
    `ClockWorkSnapshotManager.GetClockWorkSnapshot` decrypts with the source's key (plaintext in the exported
    file) and `RestoreClockWorkSnapshot` re-encrypts with whatever key the restoring database already has.
    `[CODE]`
11. **`RestoreClockWorkSnapshot` refuses to run against a database with more than one person row**, unless
    explicitly overridden — i.e. it is designed for restoring onto a fresh/near-empty install, not merging
    into a live one. `[CODE]` `ClockWorkSnapshotDAO.RestoreClockWorkSnapshot`
12. **`MarkItemsForDeletion` runs against a separate `ClockWorkTracking` database connection**, not the main
    `ClockWork` connection used by almost everything else in this module and most of the rest of the product.
    `[CODE]` `MarkedForDeletionItemDAO`
13. **`MarkedForDeletionFactory.GetInstance` would throw an `InvalidCastException` for 9 of the 10 record
    types** it is meant to support, because those 9 implementation classes don't inherit `MarkedForDeletion_Base`
    or implement `IMarkedForDeletion` at all — only `ExamFiles` is a valid, castable implementation. `[CODE]`
14. **Even the one working type handler (`ExamFiles`) only supports 2 of the 5 `eMarkedForDeletionRuleType`
    values** (`EntryOrCreationDate`, `AfterCourseEndDate`); the other 3 return an explicit "not implemented"
    error rather than silently doing nothing. `[CODE]` `MarkedForDeletionExamFiles.FigureOutNewItemsToBeMarkedForDeletion`
15. **`MarkedForDeletionItem.IsExemptFromDeletion` cannot actually be set or cleared** — both DAO methods for
    it execute an empty SQL string. `[CODE]` `MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem/UnExemptMarkedForDeletionItem`
16. **`AppointmentLogDAO.LogAppModifications` only tracks 5 of the 11 `changed_*` columns the read-side history
    query expects**, and only 5 of the ~17 bit-flags in `eAppointmentModifiedItemType` (M05) map to any column
    at all — a date/time, course, or no-show change is invisible to every history viewer in this module even
    though the appointment itself did change. `[CODE]` `AppointmentLogDAO.LogAppModifications` vs.
    `LegacyAppointmentDAO.LoadAsAppointmentModifiedHistory`'s column list
17. **`LogAppModificationsPreChangeCommitted` is called directly on the DAO from Core managers**, never through
    `AppointmentLogManager`/the WCF contract — it is a synchronous, in-transaction side effect of nearly every
    appointment write, not a logged/queued message despite its own DTO's MSMQ-shaped base class. `[CODE]`
18. **`AppointmentHistoryDAO` attributes an archived appointment snapshot to "who changed it" by nearest
    timestamp within a 2-second window**, not a foreign key — two edits within 2 seconds of each other, or a
    clock/latency skew exceeding 2 seconds, can misattribute or drop the "who." `[CODE]` `AppointmentHistoryDAO.LoadAppointmentRawHistoryItems`
19. **If an appointment has no archive/modified-dates rows at all, the rich history reader synthesizes exactly
    one "Added" entry** from the live appointment's own booked-by/booked-date fields, so every appointment
    shows at least one history entry even if it was never edited. `[CODE]` `AppointmentHistoryManager.LoadAppointmentChangeLog`

## Data model

Most of this module has **no table of its own** — `AuditCheck`/`AuditResult` (ClockWorkAudit),
`AppointmentModifiedHistoryItem`/`AppointmentChangeLogEntry` (the two richer history view-models), and all of
`OperationContexts` are computed-on-demand objects, not persisted rows. `ModificationHistoryItemBase` is 4
columns embedded on whichever table uses it (in this codebase, only the Vets benefit-application table). The
Snapshot mechanisms read/write dozens of *other modules'* tables dynamically by name (listed in full under
Statuses below) rather than owning any table themselves. The two sub-domains below are the only ones with a
real, module-owned schema.

**`MarkedForDeletion`** (entity model; the DAO layer that would populate/query it is almost entirely
unimplemented — see Business rules 13–15):

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| `MarkedForDeletionItem` | MarkedForDeletionId | Guid | row id | yes | `BusinessBase<string>` — `Id` is actually `MarkedForDeletionItemId` (see below), this is a second, separate Guid field |
| | MarkedForDeletionItemId | string | the underlying record's own id, as a string | yes | plain independent auto-property — corrected: does **not** delegate to `BusinessBase.Id` (contrast `MarkedForDeletionJob.MarkedForDeletionJobId`, which does) |
| | RuleType | `eMarkedForDeletionRuleType` | which rule flagged it | yes | |
| | IsExemptFromDeletion | bool | override flag | yes | settable in the entity; DAO methods to set it are no-ops (rule 15) |
| | CreatedByPersonId / CreatedDate | int / DateTime | who/when queued | yes | |
| | ArchivedDate / DeletedDate | DateTime? | lifecycle timestamps | no | nothing in code ever sets either (CW-M21-027/028 unimplemented) |
| `MarkedForDeletionJob` | MarkedForDeletionJobId | Guid | row id | yes | `BusinessBase<Guid>` |
| | MarkedForDeletionType | `eMarkedForDeletionType` | which record kind this job targets | yes | |
| | RuleType | `eMarkedForDeletionRuleType` | which strategy | yes | |
| | NumDays | int | age threshold (days) for date-based rules | no | used by `AfterCourseEndDate` in the one working handler |
| | CutoffDate | DateTime? | absolute threshold alternative to `NumDays` | no | used by `EntryOrCreationDate` in the one working handler |
| | CustomReportId | int | a Report (M18) to run for the `Custom` rule type | no | no handler implements `Custom` at all |
| | Args | Dictionary\<string,string\> | free-form extra parameters, XML-serialized in the DB | no | |
| | IsActive / Memo / DateLastRun / DateLastModified / WhoLastModifiedPersonId | — | job bookkeeping | yes/no | `DateLastRun` is never set anywhere (the run orchestration is unimplemented) |
| `MarkedForDeletionRule` | *(none)* | — | — | — | **Completely empty class** — zero fields. The actual rule parameters live directly on `MarkedForDeletionJob` (above), not on this type despite its name. `[CODE]`/observation |
| `MarkedForDeletionTypeAttribute` | *(none)* | — | — | — | **Also completely empty** — unlike `ClockWorkAuditTypeAttribute` (which carries title/description/`IsDisabled`), this attribute class has no properties and is not applied to `eMarkedForDeletionType`'s members anywhere. `[CODE]`/observation |

**`AppointmentLog`** write-side tables (owned here; `appointments`/`archive_attendees`/`archive_appointmentMemos`
belong to M05, referenced read-only):

| Table | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `appointmentsmodifieddates` | AppointmentsModifiedDatesID | int (PK) | | |
| | appointmentID / personID | int | which appointment, who changed it | |
| | howmodifiedcode | int (`eHowModifiedCode`) | InsertUpdate / Delete | |
| | datemodified | datetime | | updated in place within the 2-second coalescing window |
| | changed_room / changed_memo / changed_attendees / changed_cancelled / changed_icons | bool | the 5 change-types this module's write path actually sets | OR-ed across coalesced edits |
| | changed_description / changed_noshow / changed_course / changed_other1 / changed_other2 / changed_datetime | bool | columns that exist (confirmed from the read-side query) but **no write path in this decompile ever sets them** | rule 16 |
| `appointmentsdeleteddates` | appointmentid / personid / datedeleted | int/int/datetime | deletion tombstone | insert-only |
| `archive_appointments` | (full appointment column set) + auditaction | varies | before-image snapshot | `auditaction='PRE'` written here; a `'del'` value is read by `AppointmentHistoryDAO` but written elsewhere (M05's delete path, not traced here) `[NEEDS-HUMAN]` |

```mermaid
erDiagram
    MARKED_FOR_DELETION_JOB {
        guid MarkedForDeletionJobId PK
        int MarkedForDeletionType
        int RuleType
        int NumDays
        datetime CutoffDate
        int CustomReportId
        bool IsActive
        string Memo
    }
    MARKED_FOR_DELETION_ITEM {
        guid MarkedForDeletionId PK
        string MarkedForDeletionItemId
        int RuleType
        bool IsExemptFromDeletion
        int CreatedByPersonId
        datetime CreatedDate
        datetime ArchivedDate
        datetime DeletedDate
    }
    MARKED_FOR_DELETION_JOB ||..o{ MARKED_FOR_DELETION_ITEM : "would produce (discovery unimplemented)"

    APPOINTMENTS_MODIFIED_DATES {
        int AppointmentsModifiedDatesID PK
        int appointmentID FK
        int personID FK
        int howmodifiedcode
        datetime datemodified
        bool changed_room
        bool changed_memo
        bool changed_attendees
        bool changed_cancelled
        bool changed_icons
    }
    APPOINTMENTS_DELETED_DATES {
        int appointmentid FK
        int personid FK
        datetime datedeleted
    }
    ARCHIVE_APPOINTMENTS {
        int AppointmentID FK
        string auditaction "'PRE' (this module writes) and 'DEL' (M05 writes, confirmed via DeletedAppointments view)"
        datetime dateAdded
    }
    APPOINTMENT_LAST_MODIFIED_DATE_VIEW {
        int appointmentid "view AppointmentLastModifiedDate"
        datetime lastdatemodified "MAX(datemodified) GROUP BY appointmentid"
    }
    DELETED_APPOINTMENTS_VIEW {
        datetime auditdatetime "view DeletedAppointments"
        int appointmentid
        int personid
    }
    APPOINTMENT_NOTES_ARCHIVE {
        int ArchiveDataID PK "table AppointmentNotesArchive"
        int appointmentid FK
        int controlid "PerAppointment Dynamic-Forms field, M16"
    }

    APPOINTMENTS_MODIFIED_DATES ||--|| APPOINTMENT_LAST_MODIFIED_DATE_VIEW : "GROUP BY MAX - confirmed [CODE] M21's, not M05's"
    ARCHIVE_APPOINTMENTS ||--|| DELETED_APPOINTMENTS_VIEW : "WHERE auditaction='DEL' - confirmed [CODE] M21's, not M05's"
    DELETED_APPOINTMENTS_VIEW ||--o{ APPOINTMENT_NOTES_ARCHIVE : "joined for archived custom-field values"
```

### Entity <-> table mapping

| Entity/concept (C#) | Live table/view | Confirmed PK | Row count | Notes |
|---|---|---|---|---|
| `AppointmentLogDAO.LogAppModifications` write target | `AppointmentsModifiedDates` | PK `AppointmentsModifiedDatesID` | 1,231,830 | `[CODE: live schema export]` — 11 `changed_*` columns confirmed, matches Business rule 16 exactly |
| `AppointmentLogDAO` delete-tombstone target | `appointmentsdeleteddates` | PK `appointmentsdeleteddatesid` | 15,586 | `[CODE: live schema export]` |
| `AppointmentLogDAO.LogAppModificationsPreChangeCommitted` write target | `archive_appointments` | no PK found in this export (append-only audit table) | 1,642,346 | `[CODE: live schema export]` |
| Read-side reconstruction source | `archive_attendees` / `archive_appointmentMemos` | not re-derived this pass | 133,955 / 18,153 | `[CODE: live schema export]` — M05-owned, referenced read-only here |
| *(not previously documented — Phase 4 finding)* | `AppointmentNotesArchive` | PK `ArchiveDataID` | 311 | `[CODE: live schema export]` — archived PerAppointment Dynamic-Forms values (M16 concept), surfaced via `DeletedAppointments` |
| `AppointmentModifiedHistoryItem` reader (CW-M21-035, naming-convention mapping only — no dedicated table of its own) | computed from `appointments`+`appointmentsmodifieddates`+`people` (UNION query) | n/a | n/a | `[CODE]` confirmed in code; not a stored view |
| *(not an entity — resolved module-ownership, see Phase 4 findings above)* | `AppointmentLastModifiedDate` (VIEW) | n/a (view) | n/a | `[CODE: live schema export]` — M21's, confirmed by body |
| *(not an entity — resolved module-ownership, see Phase 4 findings above)* | `DeletedAppointments` (VIEW) | n/a (view) | n/a | `[CODE: live schema export]` — M21's, confirmed by body |
| `MarkedForDeletionItem`/`Job` | would-be tables, not independently confirmed this pass; the one working operation goes through `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` on the separate `ClockWorkTracking` connection | — | — | `[CODE]`/`[NEEDS-HUMAN]` — out of scope for the main-DB export, see Phase 4 findings above |
| Snapshot export/restore targets | dozens of other modules' own tables, read/written dynamically by name | — | — | naming-convention-only link in every case; not re-verified row-by-row this pass since both mechanisms are confirmed unreachable |

## Statuses and state machines

**`eAuditStatus`** (4 values): `Pending`, `CompletedSuccessful`, `CompletedSuccessfulWithWarnings`, `Failed`. `[CODE]`

**`eClockWorkAuditType`** (13 values, one per handler class): `Unknown` (disabled), `LoginSettings`,
`DataSyncReports`, `ControlIdsInSettings`, `AccommodationLetters`, `ListControls`, `DailyJob`,
`PointOfContact`, `Smtp`, `Misc`, `Database`, `SelfRegButton`, `UsingClockWorkServer`. Each carries a
`[ClockWorkAuditType(title, description, IsDisabled)]` attribute. `[CODE]`

**`eSnapshotArea`** (7 values, SQL-script generator): `AppointmentTypes`, `OldSettingsAndPermissions`,
`PeopleAndGroups`, `WebSettings`, `ControlsAndForms`, `Reports`, `MailMergeTemplates` — each carries a
`[SnapshotArea("GenerateSqlQueriesToReproduce...")]` attribute naming the method `SnapshotDAO` reflects into. `[CODE]`

**`eSnapshotDataGroup`** (`[Flags]`, binary export/restore, 22 non-`None` values + `All`, corrected from 23): `None`=0,
`DynamicForms`=1, `AppointmentCancelled`=2, `AppointmentIcon`=4, `AppointmentShowTimeAs`=8,
`AppointmentTypes`=16, `Availability`=32, `Courses`=64, `Templates`=128, `Groups`=256, `Misc`=512,
`Settings`=1024, `SettingsGroups`=2048, `WebSettings`=4096, `Permissions`=8192, `PermissionsGroups`=16384,
`TestsExams`=32768, `Departments`=65536, `Surveys`=131072, `DataAllPeople`=262144, `DataRoomsOnly`=524288,
`DataStaffOnly`=1048576, `DataPeopleGroupMatchings`=2097152, `All`=4194303. Each flag maps to a hardcoded list
of table names inside `ClockWorkSnapshotDAO.GetTables` (e.g. `DynamicForms`→`accommodations`,
`accommodationsrooms`, `dynamiccontrols`, `dynamicscreencontrols`, `dynamicscreennondatacontrols`,
`lookupgroups`, `lookuplists`, `screens`; `Settings`→`settings`; `WebSettings`→`websettings2`
(`settingstringvalue` encrypted); `TestsExams`→`examstatuslookup`; etc.) `[CODE]`

**`eMarkedForDeletionType`** (12 values incl. `Unknown`): `Unknown`, `AltFormatFiles`, `InventoryFiles`,
`DynamicFormSingleFile`, `DynamicFormFileList`, `NotetakerFiles`, `ExamFiles`, `Students`, `LookupCourses`,
`Exams`, `ArchivedAppointments`, `ArchivedReports`. Note: **no implementation class exists for `Exams`**
(distinct from `ExamFiles`, which does) — 10 implementation classes cover 10 of the 11 non-`Unknown` values,
leaving `Exams` with no handler at all in addition to the 9 empty-stub handlers. `[CODE]`

**`eMarkedForDeletionRuleType`** (6 values incl. `Unknown`): `Unknown`, `EntryOrCreationDate`,
`LastActivityDate`, `Custom`, `AfterCourseEndDate`, `IsOrphaned`. `[CODE]`

**`eMarkItemForDeletionActionType`** (4 values): `Unknown`, `Added`, `Deleted`, `NoChange` — the only enum in
this sub-domain actually produced by working code (read back from `sp_MAINT_MARKEDFORDELETION_MarkForDeletion`). `[CODE]`

Cross-referenced, not re-documented (owned by M05): **`eAppointmentModifiedItemType`** (`[Flags]`, ~17 values:
`DateTime`, `AppType`, `Cancelled`, `Locked`, `Private`, `SubTitle`, `Attendees`, `Room`, `Location`,
`ShowTimeAs`, `Memo`, `Icons`, `TestInfo`, `WorkshopInfo`, `ExtraAttendeesCount`, `NoShow`, +more — see
M05), **`eHowModifiedCode`** (`Unknown`, `InsertUpdate`, `Delete`), **`eAppointmentChangeLogEntryType`**
(`Unknown`, `Added`, `Deleted`, `Modified` — this is the enum `AppointmentHistoryManager`/`AppointmentChangeLogEntry`
actually use, not `eHowModifiedCode`). `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Added: MarkItemsForDeletion (working)
    Added --> Exempt: ExemptMarkedForDeletionItem\n[no-op, empty SQL — never actually happens]
    Exempt --> Added: UnExemptMarkedForDeletionItem\n[no-op, empty SQL]
    Added --> Archived: MoveMarkedItemsToTemp\n[NotImplementedException for every type]
    Archived --> Deleted: DeleteTempItems\n[NotImplementedException for every type]
    Added --> NoChange: re-run finds nothing new
    note right of Archived
        No code path in this decompile
        ever reaches Archived or Deleted.
        The diagram shows the INTENDED
        lifecycle implied by the entity's
        own fields (ArchivedDate, DeletedDate),
        not an observed one.
    end note
```

## Workflows

**`ClockWorkAudit` — single-check execution (no confirmed caller for the WCF op either):**
```mermaid
sequenceDiagram
    participant Caller as (no caller found anywhere)
    participant Svc as ClockWorkAuditServiceManager
    participant Mgr as ClockWorkAuditManager
    participant H as AuditHandlers.{Type}
    Caller->>Svc: ExecuteAudit(ExecuteAuditReq{AuditType})
    Svc->>Mgr: ExecuteAudit(AuditType)
    Mgr->>Mgr: reflect: AuditHandlers.{AuditType}
    Mgr->>H: new(opContext).ExecuteAudit()
    H-->>Mgr: AuditResult (Checks: title/status/note per sub-check)
    Mgr-->>Svc: AuditResult
    Svc-->>Caller: ExecuteAuditResp
```

**`AppointmentLog` — the one real workflow in this module, write side (cross-ref M05 for the trigger points
themselves) plus its three independent, unreached readers:**
```mermaid
flowchart TD
    A["M05 manager mutates an appointment\n(create/update/cancel/delete)"] -->|"direct DAO call"| B["LogAppModificationsPreChangeCommitted\narchive_appointments (auditaction='PRE')"]
    A -->|"LogAppCreation / LogAppModifications / LogAppDeletion\n(IAppointmentLog, one-way)"| C["appointmentsmodifieddates\n(upsert, 2s coalescing window)"]
    A -.->|"delete only"| D["appointmentsdeleteddates"]

    B --> E1["Reader 1: ILegacyAppointment.LoadAsAppointmentModifiedHistory\nUNION query -> changed-field-name list"]
    C --> E1
    B --> E2["Reader 2: AppointmentHistoryManager.LoadAppointmentChangeLog\nfull row reconstruction + 2s fuzzy who-attribution"]
    C --> E2
    E1 -.-> F1["WinForms duplicate: ClockWorkAPI.HistoryLog\n(same SQL, bypasses WCF)"]

    E1 -.->|"no caller found"| G["Staff UI"]
    E2 -.->|"no caller found, no WCF contract at all"| G
    F1 -.->|"no caller found"| G
```

**Snapshot export/restore — intended flow, never observed being triggered:**
```mermaid
flowchart LR
    Admin["Admin/DBA (would-be)"] -.->|"no UI/WCF path found"| Export["GetClockWorkSnapshot(dataGroups)\nor SnapshotDAO.GenerateSqlQueries(areas)"]
    Export --> File["BinaryFile (XML DataSet)\nor SQL script text"]
    File -.->|"no UI/WCF path found"| Restore["RestoreClockWorkSnapshot(file, dataGroups)\n[only if destination has <=1 person row]"]
    Restore --> DB2[("destination ClockWork DB")]
```

## Notifications and documents

- **`ClockWorkAudit`'s SMTP check** sends one real test email (`"ClockWork Audit Test Email"`, body `"Test"`)
  from and to the hardcoded `admin@clockworks.ca` whenever it runs — the only genuine outbound notification
  this module can produce. `[CODE]`
- **`ClockWorkAudit`'s accommodation-letter check** renders a real PDF mail-merge per active template (dummy
  `PersonId=1` context) but neither saves nor sends it — the rendered bytes are only checked for non-zero
  length, then discarded. `[CODE]`
- No other mechanism in this module sends email, generates a saved/delivered document, or produces any other
  notification.

## Permissions and settings

- **No dedicated permission flag exists for any mechanism in this module** — a search of M02's permission
  catalog for audit/snapshot/deletion-related entries returned nothing. Where a WCF contract exists at all
  (`ClockWorkAudit`, `AppointmentLog`), the only gate is a valid authenticated WCF session; `MarkedForDeletion`
  and both Snapshot mechanisms have no WCF contract, so not even that minimal gate applies to them — they are
  reachable only by writing new code against the Core/DAO classes directly. `[CODE]`
- Settings consumed (not owned) by `ClockWorkAudit`'s checks, cross-referenced to their owning module:
  `LOGIN_AuthenticationContext`/`LOGIN_AuthorizationContext` (M01/M22), a raw misc-setting key `1340`
  ("which job engine," M20/M22), `SETTING_DataSync_BatchImportReportId` + 3 more report-id OldUserSettings +
  `NOTETAKINGB_ReportIdToRetreiveNotetakerStudentNumberFromUsername` (M19/M13), 10 `eSettingCode` control-id
  values + `TESTBOOKING_AccommodationsExpiryDateCid` (M16/M08), `SETTING_PointOfContactAppointmentTypeGroupIds`
  (M09/M05), `SETTING_ButtonHide_NotifyStaff`/`SETTING_UseOldTestScreen`/`SETTING_UseStudentMiddleNames`
  (M02), `SETTING_UseAccommodationRequests` + `MODULES_ENABLED_SelfReg` (M02/M22), `SETTING_UseClockWorkServer`
  (M22). None of these are introduced by this module; they are listed here only because an audit check reads
  them. `[CODE]`
- **No setting of any kind controls `MarkedForDeletion` rule definitions** — rule parameters
  (`RuleType`/`NumDays`/`CutoffDate`/`CustomReportId`/`Args`) live directly on the `MarkedForDeletionJob`
  entity's own columns, not in the `Settings`/`eSettingCode` catalog. `[CODE]`
- **No setting of any kind controls either Snapshot mechanism.** `[CODE]`

## Integrations and jobs

- **`ClockWorkAudit` is not scheduled anywhere** — confirmed by grepping the entire Hangfire job folder
  (`Common.Core.Jobs`) for any reference, which returned nothing. It is on-demand only, and nothing calls it
  on demand either. `[CODE]`
- **`MarkedForDeletion` is designed to be a recurring job system** (`MarkedForDeletionJob.DateLastRun`/`IsActive`
  exist for exactly that reason) but **is not wired into M20's Hangfire engine** — no `ExecutingJobs/` class
  references `MarkedForDeletionJobManager`, and that manager's own run-orchestration methods are unimplemented
  anyway (CW-M21-029). Cross-ref M20 for the job engine itself, not re-derived here. `[CODE]`
- **Neither Snapshot mechanism is scheduled or job-triggered.** `[CODE]`
- **`AppointmentLog`'s write side is triggered synchronously, in-process, by M05's own appointment-mutating
  code** — not a job, not a queue consumer in observed behaviour despite the MSMQ-shaped DTO base class.
  Cross-ref M05. `[CODE]`
- **A separate `ClockWorkTracking` database connection** (distinct from the main `ClockWork` connection) backs
  `MarkItemsForDeletion`'s one working stored procedure; the same connection name is also used by M04's
  self-registration tracking (`SelfRegTrackingDAO`) and M22's instance-info/DB-patch tracking
  (`ServerInstanceInfoManager`, `DatabasePatchUpdateExecuter`) — noted here as a shared piece of
  infrastructure, not owned by this module. `[NEEDS-HUMAN]` to confirm its exact scope/purpose with staff/DBA.
- **Genuine MSMQ WCF-hosting infrastructure exists** (`Common.WCF.MsmqServiceHost`/`MsmqAdapter`: real
  `net.msmq://localhost/private/...` endpoints, real `System.Messaging` queue creation/permissioning) and
  looks purpose-built for `IAppointmentLog`'s `BaseMsmqMessageReq`-shaped DTOs — but, consistent with Phase 1's
  product-wide finding that no `.svc`/`system.serviceModel` activation config exists anywhere in this
  decompile, there is no confirmed evidence either way that the live `IAppointmentLog` endpoint is actually
  activated over MSMQ rather than a normal WCF binding. `[CODE]`/`[NEEDS-HUMAN]`

## DB objects referenced

(Also to be folded into the centrally-merged `db-objects-referenced.md` by the maintainer — not edited here
per instructions.)

| Object | Type | R/W | Used by |
|---|---|---|---|
| `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` | stored procedure (on `ClockWorkTracking` connection) | R/W | `MarkedForDeletionItemDAO.MarkItemsForDeletion` (no caller above it). **Confirmed absent from the Phase 4 main-DB export** — expected, since it lives on the separate `ClockWorkTracking` connection this export doesn't cover, not a contradiction. `[CODE: live schema export]` |
| `sp_helpuser` | SQL Server **system** stored procedure (confirmed absent from the Phase 4 export — it lives in `master`, not as first-party Clockwork code; resolves any ambiguity in the centrally-tracked file's bare mention) | R | `ClockWorkAuditDAO.GetCurrentUserPrivileges`, run against 3 connections (main DB, files DB, patch DB) `[CODE: live schema export]` |
| `appointmentsmodifieddates` | table — **confirmed live**, `AppointmentsModifiedDates`, PK `AppointmentsModifiedDatesID`, 1,231,830 rows, 11 `changed_*` columns confirmed matching Business rule 16 | R/W | `AppointmentLogDAO`, `AppointmentHistoryDAO`, `LegacyAppointmentDAO`, `ClockWorkAPI.HistoryLog`; also the sole source of the confirmed-M21 view `AppointmentLastModifiedDate` |
| `appointmentsdeleteddates` | table — **confirmed live**, PK `appointmentsdeleteddatesid`, 15,586 rows | W | `AppointmentLogDAO.LogAppModifications` (delete branch) |
| `archive_appointments` | table — **confirmed live**, 1,642,346 rows, no PK found | R/W | `AppointmentLogDAO.LogAppModificationsPreChangeCommitted` (writes `'PRE'`), `AppointmentHistoryDAO` (reads, incl. a `'DEL'` tag written elsewhere in M05 — **confirmed as a real value** via the `DeletedAppointments` view's `WHERE auditaction='DEL'`, now confirmed M21's own view, see Phase 4 findings) |
| `archive_attendees` / `archive_appointmentMemos` | table — **confirmed live**, 133,955 / 18,153 rows | R | `AppointmentHistoryDAO` (write side belongs to M05, not traced here) |
| `AppointmentNotesArchive` *(not previously documented — Phase 4 finding)* | table — **confirmed live**, PK `ArchiveDataID`, 311 rows | R | Joined by the `DeletedAppointments` view for archived PerAppointment Dynamic-Forms field values (M16 concept) |
| `AppointmentLastModifiedDate` *(not previously documented — Phase 4 finding, module ownership resolved)* | VIEW — **confirmed live**, `SELECT appointmentid, MAX(datemodified) FROM appointmentsmodifieddates GROUP BY appointmentid` | R | Convenience view over this module's own write-side table; no confirmed caller found in code this pass, but unambiguously M21's by schema |
| `DeletedAppointments` *(not previously documented — Phase 4 finding, module ownership resolved)* | VIEW — **confirmed live**, joins `archive_appointments`/`archive_attendees`/`archive_AppointmentMemos`/`AppointmentCancelledReason`/`CancelReason`/`AppointmentShowTimeAs`/`AppointmentNotesArchive`/`people` | R | Full deleted-appointment reconstruction; no confirmed caller found in code this pass, but unambiguously M21's by schema — resolves Open question 7's `'DEL'`-value half |
| `attendees` / `appointments` / `people` | table | R | `AppointmentLogDAO`, `LegacyAppointmentDAO`, `AppointmentHistoryManager` — owned by M05/M01, referenced read-only here |
| system catalog views (`sysforeignkeys`, `sysobjects`, `sys.objects`, `INFORMATION_SCHEMA.COLUMNS`) | system views | R | `ClockWorkSnapshotDAO` (dependency-ordering + schema discovery for export/restore) |
| ~25 config/reference tables (`LookupGroups`, `LookupLists`, `dynamiccontrols`, `dynamicscreencontrols`, `screens`, `websettings2`, `SearchDynamicControls`/`Screens`/`ScreenControls`, `SearchGroupInfo`, `SearchInfo`, `SearchFunctions`, `EmailTemplate*`, `AppointmentTypeGroups`, `AppointmentTypes`, `workshops`, `settings`, `settingsgroups`, `permissions`, `permissionsgroups`, `groups`, `peoplegroups`, `people`, `userinfo`) | table | R | `Common.DAO.Snapshot.SnapshotDAO` — each owned by another module; listed in full under Statuses (`eSnapshotArea`), not duplicated row-by-row here since this DAO has zero callers |
| ~30 config/reference tables (`accommodations`, `dynamiccontrols`, `lookupgroups`/`lookuplists`, `screens`, `appointmentcancelledreason`/`cancelreason`, `appointmenticoninfo`, `appointmentshowtimeas`, `appointmenttypegroups`/`appointmenttypes`, `availabilitygroup`, `lucoursesessiondate`/`lutermdurationdates`/`dateranges`, `emailtemplate*`, `groups`/`groupscustom`, `misc`/`miscsafe`, `settings`/`settingsgroups`, `websettings2`, `permissionsgroups`, `examstatuslookup`, `departmentgroups`/`departments`, `survey`, + any other table named at runtime) | table | R/W | `ClockWorkSnapshotDAO.GetClockWorkSnapshot/RestoreClockWorkSnapshot` — full mapping under Statuses (`eSnapshotDataGroup`), not duplicated row-by-row |

## UI entry points

- **`ClockWorkAudit`**: none found anywhere (`ClockWorkWeb`, `ClockWorkAPI`, `DynamicScreens`, `ReportFunctions`
  all searched). `[CODE]`/`[NEEDS-HUMAN]` confirm with TechnoPro/staff whether this is run via a support tool
  not present in this decompile.
- **`General`/`ModificationHistoryItem`**: none found — not even on the one web surface
  (`Common.UI.Web.Veterans`/`ClockWorkWeb`) for the one entity that carries it. `[CODE]`
- **Both Snapshot mechanisms**: none found anywhere. `[CODE]`/`[NEEDS-HUMAN]`
- **`MarkedForDeletion`**: none found anywhere — unsurprising, since no WCF contract exists for a web/WinForms
  client to call in the first place. `[CODE]`
- **`OperationContexts`**: not applicable (infrastructure, never user-facing).
- **`AppointmentLog` write side**: triggered implicitly by whatever UI performs an appointment create/update/
  cancel/delete — cross-ref M05 for those actual screens (`ClockWorkWeb/staff/schedule`, `user/appt`, etc.),
  not re-documented here.
- **`AppointmentLog` read side**: `ClockWorkAPI.HistoryLog` (class `ClockWorkAPI.HistoryLog`, compiled into
  the WinForms project, layout `[NEEDS-HUMAN]`) is presumably wired to a "view history" button/menu item on a
  desktop-client appointment dialog, but that dialog's own code is outside this decompile (consistent with
  Phase 1's "WinForms client `.exe` host project missing" gap) — no caller found within `ClockWorkAPI` itself.
  The WCF-reachable equivalent (`ILegacyAppointment`/`LegacyAppointmentClientManager`) and the richer
  `AppointmentHistoryManager.LoadAppointmentChangeLog` likewise have no confirmed caller anywhere. `[CODE]`/`[NEEDS-HUMAN]`
- **`Legacy`/`LegacyStudentNote`**: part of M19's legacy-dynamic-data admin tooling; UI entry point (if any)
  belongs to that module's write-up, not re-derived here.

## Open questions `[NEEDS-HUMAN]`

1. Is `ClockWorkAudit` actually run today — e.g. by TechnoPro support staff during a remote session, via a
   tool not included in this decompile — or is it genuinely dead code? If it is run, note that it currently
   emails TechnoPro's own address and renders a real accommodation letter as side effects.
2. Does the WinForms desktop client (missing from this decompile) have a "view appointment history" button
   wired to `ClockWorkAPI.HistoryLog`, to `ILegacyAppointment`, to `AppointmentHistoryManager`'s richer
   reconstruction, to more than one of the three, or to none of them?
3. Was either Snapshot mechanism (`SnapshotDAO`'s SQL-script generator, or `ClockWorkSnapshotManager`'s
   binary export/restore) ever used operationally — for example to clone configuration onto a new
   institution's instance, or for disaster recovery — and is either one expected to work today?
4. Is `MarkedForDeletion` planned to be finished, or was it abandoned mid-build? Practically: does storage for
   exam files, alt-format files, notetaker files, or archived appointments/reports grow unbounded today
   because no purge mechanism has ever actually run?
5. Confirm with the vendor/engineering history (if available) why two near-duplicate generic "who/when"
   metadata types exist (`ModificationHistoryItem` with full `PersonBase` objects, `ModificationHistoryItemBase`
   with raw person-id ints) when the richer one has zero users and the leaner one has exactly one.
6. Were `MarkedForDeletionTypeAttribute` and `MarkedForDeletionRule` (both empty classes) meant to carry
   per-type title/description/configuration data, mirroring `ClockWorkAuditTypeAttribute`'s pattern, before
   work on this feature stopped?
7. **Partially resolved by Phase 4.** What is the complete set of values `archive_appointments.auditaction`
   can take, and which M05 code path writes the `'DEL'` value `AppointmentHistoryDAO` reads? The live
   `DeletedAppointments` view (`WHERE a.auditaction='DEL'`) confirms `'DEL'` is a real, actively-queried value
   with a dedicated reconstruction view built around it — so this is not a hypothetical/unused tag. Still
   open: which specific M05 appointment-deletion code path writes it (that's a C#-side trace, not visible
   from the view's own SQL), and whether any third `auditaction` value besides `'PRE'`/`'DEL'` exists.
   `[CODE: live schema export]`/`[NEEDS-HUMAN]` for the M05 writer.
8. Does `IAppointmentLog`'s production endpoint actually activate over MSMQ (`net.msmq://`, using the real
   `MsmqServiceHost`/`MsmqAdapter` infrastructure that exists in `Common.WCF`), or over a normal WCF binding
   with the MSMQ-shaped request DTOs simply unused? No `.svc`/binding configuration was found to confirm
   either way (consistent with the product-wide gap Phase 1 flagged).
9. What is the `ClockWorkTracking` database used for in full — it backs this module's one working stored
   procedure plus unrelated tracking in M04/M22, suggesting a small, separate "telemetry" database whose full
   scope wasn't traced here.

## Pain points and improvement ideas

Observations, `[CODE]` unless noted:

1. `ClockWorkAudit`'s SMTP check hardcodes a TechnoPro-owned destination address (`admin@clockworks.ca`)
   rather than a configurable one — if this check is ever actually run by an institution, it silently emails
   the vendor every time, which is worth knowing about before relying on it.
2. `ClockWorkAudit`'s accommodation-letter check is not a dry validation — it renders a real PDF mail-merge
   using a hardcoded dummy `PersonId=1` every time it runs. If `PersonId=1` happens to be a real person's
   record at some institution, a "diagnostic" would merge their real field values into a real accommodation
   letter template as an unintended side effect (the file is discarded afterward, but the render itself still
   touches real data).
3. `eAppointmentModifiedItemType` defines far more change-types than `AppointmentLogDAO.LogAppModifications`
   ever persists — 5 of 11 `changed_*` columns, and 5 of roughly 17 possible flag values. A date/time move,
   course change, or no-show mark is invisible to every appointment-history viewer in the product despite the
   richer flag value always being passed in by the caller.
4. `MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem`/`UnExemptMarkedForDeletionItem` and essentially all
   of `MarkedForDeletionJobDAO` execute **literally empty SQL command-text strings** — not merely
   unimplemented (which at least fails loudly), but silently "successful" no-ops that would mislead a future
   developer who trusts the method signature.
5. 9 of 10 `MarkedForDeletionImplementations` type-handler classes are empty placeholder classes that don't
   implement their own `IMarkedForDeletion` interface — if `MarkedForDeletionFactory.GetInstance` is ever
   called for any type other than `ExamFiles`, the cast inside it will throw an `InvalidCastException` at
   runtime, not fail gracefully.
6. Even the one semi-complete type handler (`ExamFiles`) can only *find and mark* candidates (and only for 2
   of its 5 possible rule types) — the "move to temp" and "permanently delete" steps are unimplemented stubs,
   so no code path in this product can ever actually reclaim storage, even in the best case.
7. Two independent, un-synchronized copies of the same appointment-history SQL query exist — one reached
   (in principle) via WCF (`LegacyAppointmentDAO`), one called directly in the WinForms tier
   (`ClockWorkAPI.HistoryLog`) — a future fix or schema change applied to one would silently not apply to the
   other.
8. A third, richer, entirely separate appointment-history reconstruction (`AppointmentHistoryManager.
   LoadAppointmentChangeLog`) exists alongside the two above, sharing the same underlying tables but with no
   WCF contract of its own — three overlapping ways to answer "what happened to this appointment," with no
   evidence any of the three is actually reachable from a UI in this decompile.
9. `AppointmentHistoryDAO`'s "who made this change" attribution is a nearest-timestamp match within a 2-second
   window between two tables with no foreign key between them — fragile under any clock skew, request
   latency, or near-simultaneous edits by different staff.
10. The generic `ModificationHistoryItemBase`/`ModificationHistoryItem` mechanism — positioned by its name and
    shape as a reusable "who/when" audit base for any entity — is in practice used by exactly one entity out
    of roughly 1,375 entity files in the domain model, and even that one usage is never displayed anywhere in
    the web UI. Treat it as near-dead scaffolding, not a rebuild-worthy generic audit mechanism; most other
    entities that do track who/when created or modified a record reinvented the fields inline instead of
    using this shared type.
11. Both Snapshot export mechanisms (SQL-script and binary export/restore) are fully built at the DAO/Core
    layer but have no WCF contract, no UI, and no job trigger anywhere — if any institution currently depends
    on cloning Clockwork configuration between environments, that capability is not reachable through any
    supported path in this codebase today.
