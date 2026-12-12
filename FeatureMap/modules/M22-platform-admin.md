# M22: Platform and administration
Status: done | Sources: `Common.Public/.../Entities/{Adapters,Azure,Caching,ClockWorkServer,ClockWorkServerConnection,Common,ConnectionString,Database,DynamicCompile,FileStorage,FTP,InstanceInfo,PerformanceTesting,Settings,Startup,Updates}/**`, `ClockWorkServer.Contracts/.../DTO/{Adapters,Azure,Caching,ClockWorkServer,ClockWorkServerConnection,Common,Database,Encryption,FileStorage,Licensing,MiscTableSettings,Notifications,PerformanceTesting,Settings,Startup,Storages,TempFiles,Updates}/**`, `ClockWorkServer.Contracts/.../{IWebSettings,ISettings-adjacent,IMiscTableSettings,IReferenceTableSetting,ILicensing,IUpdater,IUpdaterRequired,IClientUpdate,IServerCache,IPeopleCache,IFileStorage}.cs`, `Common.ICore/ICore/Settings/**`, `Common.ICore/ICore/IMiscSafeManager.cs`, `Common.ICore/ICore/ILicensingManager.cs`, `Common.Core/.../Settings/**`, `Common.Core/.../LicensingManager.cs`, `Common.Core/.../MiscSafeManager.cs`, `Common.Core.Updates/**`, `Common.DynamicCompiler/**`, `Common.DAO.Impl/.../Settings/**`, `Common.DAO.Impl/.../{MiscSafeDAO,LicenseKeyDAO,Misc/MiscDAO,Updates/UpdateDAO}.cs`, `ClockWorkServer.Common.Services.Impl/{WebSettingsServiceManager,LicensingServiceManager}.cs`, `ClockWorkServer.Core.Impl/ServerExecutingContext.cs`, `Common.Core/.../ClockWorkServerConnection/ClockWorkServerConnectionInfoManager.cs`, `Common.Core.Azure/**`, `Common.ClientManager.Notifications/MultiUserSimultaneousAccess/**`, `ClockWorkWeb/.../admin/settings/*.cs`, `Common.Web.Deploy*/**` | Coverage: all 16 entity domains + 19 DTO domains in scope read; every WCF contract in scope (`IWebSettings`, `IMiscTableSettings`, `IReferenceTableSetting`, `ILicensing`, `IUpdater`, `IUpdaterRequired`, `IClientUpdate`, `IServerCache`, `IPeopleCache`, `IFileStorage`, `IClockWorkServerConnection`, `IClockWorkClientStartup`, `IClockWorkSasTokenProvider`) traced to its service-manager/manager/DAO implementation

## Purpose
This module is the platform substrate the other 21 feature modules sit on: it is how a client finds and
connects to the right ClockWork server instance, how institution-wide (not per-user) configuration and
licensed-module content is stored and read, how the application is patched/updated, how files are stored
behind a swappable backend, and a handful of small cross-cutting infrastructure services (server-side
caching/invalidation, runtime C# compilation, a dynamic DB-column lookup helper, internal load testing,
and a translation/"Adapters" layer used almost everywhere). It is a catch-all by design: these are the
domains Phase 1 could not attach to a specific student/staff-facing feature. `[CODE]`/`[INFERRED]`

## Actors and roles
- **System/server bootstrap** (`ServerExecutingContext`) — the actual "actor" for most of Connection/Startup:
  resolves its own connection info, loads the CAL license, starts the expired-session and appointments-reminder
  timers, warms the people cache. Not a human role. `[CODE]`
- **WinForms desktop client** (its `.exe` host project is absent from this decompile, consistent with every
  other module's finding) — the only confirmed consumer of `IClockWorkClientStartup`/`ClockWorkClientStartup`
  (bootstrap payload), `CacheClusterFull` (warm-cache bundle), and the `SettingSemantic`-driven settings/license
  editor controls (whose `Common.UI.WinForms`/`Common.UI.Admin.WinForms` assemblies are likewise absent). `[CODE]`/`[NEEDS-HUMAN]`
- **Admin/IT staff** — the only role with any confirmed web entry point into this module: three "local
  machine only" or re-authenticating diagnostic pages under `admin/settings/*` (install/connectivity checks,
  cache reset, ad-hoc report runner). No web UI was found for editing the `Setting`/`AppSetting` catalog,
  importing licenses, or managing server connection info — those appear to be WinForms-only, like M02's
  permission/old-setting editor. `[CODE]`/`[NEEDS-HUMAN]`
- **Every other module's manager code** — the real "actor" for the `Setting`/`AppSetting` catalog and the
  `Adapters`/`Caching`/`DynamicCompile`/`FileStorage` infrastructure: dozens of unrelated managers across
  M03/M05/M08/M09/M11/M14/M16/M17/M19 call into these services as plumbing, not as a screen a person opens. `[CODE]`

## Features

### Connection, startup and instance identity
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M22-001 | Server connection info resolution from the Windows registry | System | `ClockWorkServerConnectionInfoManager.GetClockWorkServerConnectionInfo` reads `TcpHostname`/`HttpHostname` from `HKLM\...\ClockWorkServer Application\<virtualdirectory>\...` — not a database row — keyed by the IIS virtual-application name. Returns null if either value is missing. | `ClockWorkServerConnectionInfoManager.cs` | [CODE] |
| CW-M22-002 | Preferred WCF binding negotiation | System | Server startup reads `OldUserSetting.SETTING_ClockWorkServer_PreferredBindingType` (M02 system) to pick `eBindingType` (NetTcp/Http/Msmq/NetPipe/Unspecified), defaulting to `NetTcpBinding` if unset/unparseable, then publishes a `ClockWorkServerPreferredConnectionInfo` into the in-process cache for clients to read. | `ServerExecutingContext.InitServerConnectionInfo` | [CODE] |
| CW-M22-003 | Client bootstrap handshake | WinForms desktop client | `IClockWorkClientStartup.GetClockWorkClientStartup` returns one `ClockWorkClientStartup` bundle: session-chooser default, room list, dynamic-form screens, academic sessions, the caller's resolved permission set, alert-trigger flags, and a server nonce/client-nonce pair (challenge-response material) — everything the desktop client needs before its first real screen. | `ClockWorkClientStartup.cs` (DTO `ClockWorkClientStartupDTO`) | [CODE] |
| CW-M22-004 | Per-person warm-cache bundle ("cache cluster") | WinForms desktop client | `CacheClusterFull` bulk-prefetches one person's old-settings, permissions, active dynamic forms, appointment types (incl. point-of-contact variant), groups, workshop definitions, show-time-as/icon/session lookup lists and non-data control codes in one call — despite the name, this is a per-client warm-cache payload, not a distributed cache cluster (see Pain points). | `CacheClusterFull.cs` | [CODE]/[INFERRED] (name vs. actual single in-process cache, see §CacheStorageManager below) |
| CW-M22-005 | Server self-bootstrap with DB-retry | System | `ServerExecutingContext()` tests DB connectivity at construction; if it fails, starts a 30-second retry timer instead of failing hard, and only runs `Init()` (licenses, connection info, timers, people cache, auth-session reload) once connectivity succeeds. | `ServerExecutingContext.cs` | [CODE] |
| CW-M22-006 | Multi-instance server naming | System (deployment) | `eClockWorkServerInstanceName` declares up to 6 named instances (`ClockWorkServer`, `ClockWorkServerTesting`, `ClockWorkServer2..5`) that can run side by side on one box, read from an app-setting (`serverinstancename`) at startup. | `eClockWorkServerInstanceName.cs`, `ServerExecutingContext()` ctor | [CODE] |
| CW-M22-007 | Expired-session cleanup timer | System | A daily (`TimeSpan.FromDays(1)`) timer calls `IMembershipManager.RemoveExpiredSessions()`; fires an `OnExpiredSessionsRemoved` event other code can subscribe to. | `ServerExecutingContext.InitTimers/ExpiredSessionsTimerElapsed` | [CODE] |
| CW-M22-008 | Appointments-reminder timer (raw key/value gated) | System | A second timer (interval and on/off both read from the `MiscSafe` store, keys `AppointmentsReminder.Enable`/`...TotalSecondsBetweenCheckingForAppsReminder`, default 60s/enabled) fires `AppointmentsReminderManager.LoadAppointmentsReminder` and raises `OnAppointmentsReminder` — a *third*, simpler scheduler alongside Hangfire (M20) and the generic `ClockWorkServerJob` system, confirming Phase 1's assembly-map finding #8. | `ServerExecutingContext.InitTimers/AppointmentsReminderTimerElapsed` | [CODE] |

### Settings / configuration — see the dedicated investigation below for the full picture
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M22-009 | Institution-wide "Web Setting" catalog | System (read by ~15 other modules' managers) | `Setting`/`Group`/`LookupSetting`/`AppSetting` — ~878 declared setting codes across 33 licensable `Group`s, each with a `SettingSemantic` (type + optional WinForms editor class + optional default value, which can itself be a full HTML page or an XML email template), scoped **per server instance** (`InstanceName`, default `"ClockWork"`), not per-user. This is the "modern Setting catalog" other modules' Phase 2 passes referenced but could not place. | `Setting.cs` (878 members), `Group.cs` (33 groups), `SettingSemantic.cs` (28 semantics) | [CODE] |
| CW-M22-010 | Setting read/write/cache manager | System | `WebSettingManager`(current)/`SettingManager`(`[Obsolete]`) implement `IWebSettingManager`/`ISettingManager`: get one setting or a whole group, save, remove-group-from-cache, clear-all-cache, list known instance names; both cache per-group and per-setting with a 30-minute sliding expiration via `ICacheStorageManager`. | `WebSettingManager.cs`, `SettingManager.cs` | [CODE] |
| CW-M22-011 | Three-mode access to the Setting catalog | WinForms client / Web (in-process) / REST consumer | WCF contract `IWebSettings` (`WebSettingsServiceManager`) exposes get-by-group/get-one/get-from-string/save/clear-cache; a `WebSettingsRestClientManager` and `WebSettingsClientManager` mirror the app-wide 3-mode pattern (§00-assembly-map.md §1.6). 146 files across `ClockWorkWeb` alone reference this stack, confirming it is heavily used in the live web app (e.g. Alt-Format student portal, Instructor controls), not dead scaffolding. | `IWebSettings.cs`, `WebSettingsServiceManager.cs`, `WebSettingsRestClientManager.cs`, `WebSettingsClientManager.cs` | [CODE] |
| CW-M22-012 | Setting groups declare *and enforce* a licensed-product link | Admin, System | Each `Group` carries a `LicensingProductName` (e.g. `NOTETAKINGB`→"Online Notetaking", `INVENTORYSYSTEM`→"Inventory System", `REQUIREDSESSIONFORM`→"Required Forms"). **Corrected 2026-12-09 (previously stated as unenforced — wrong):** `LicensingClientManager.GetProductStatus(Group)`/`LicensingRestClientManager.GetProductStatus(Group)` read `GroupDataAttribute.LicensingProductName`; `LicensingClientWebClientManager.CheckIsModuleLicensed`/`IsModuleLicensed` gate 25 real call sites across `ClockWorkWeb` master/code-behind pages, redirecting to `/misc/licensing.aspx` (via `NavigatorClientManager.GotoModuleNotLicensedWarningPage`) when a module's product is unlicensed — a real, functioning module-level license gate. | `Group.cs`, `GroupDataAttribute.cs`, `LicensingClientManager.cs`/`LicensingRestClientManager.cs`, `LicensingClientWebClientManager.cs`, `NavigatorClientManager.cs` | [CODE] |
| CW-M22-013 | Single-row-per-code `misc` table, read/written through four separate, redundant code paths | System | The same `misc` table (`misccode`/`miscstring`) is accessed by: (a) `MiscCodeDAO`/`eMiscCode` (M02's one-time migration flags), (b) `MiscTableSettingsDAO`/`IMiscTableSettingsManager` (this module, WCF-exposed as `IMiscTableSettings`, used for LDAP connection-info blob + login method), (c) a third, independent `Misc/MiscDAO` class with its own generic string-key get/save, and (d) at least one inline ad hoc query in `LookupCourses/SessionDAO`. All four hit the identical table/columns with near-identical SQL. | `MiscCodeDAO.cs`, `MiscTableSettingsDAO.cs`, `Misc/MiscDAO.cs`, `LookupCourses/SessionDAO.cs` | [CODE] |
| CW-M22-014 | WCF-exposed LDAP connection info + login method store | Admin (desktop) | `IMiscTableSettings` (`LoadMiscSettingValue/SaveMiscSettingValue/Load-/SaveLdapConnectionInfo/Get-/SetLoginMethod`) is the WCF front door onto the `misc` table slice above, consumed by the install-check web diagnostic page for testing LDAP settings. | `IMiscTableSettings.cs`, `admin_settings_InstallCheck.cs` | [CODE] |
| CW-M22-015 | `MiscSafe` — a fourth, schema-free key/value store | System | `IMiscSafeManager`/`MiscSafeDAO` read/write table `miscsafe` (`safekey` uppercased / `safevalue`), with **no enum catalog at all** — callers pass arbitrary string keys. The one confirmed caller is the server bootstrap, which reads `"AppointmentsReminder.Enable"` and `"AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder"` to configure the reminder timer (CW-M22-008) — exactly the raw-key pattern M09/M20 flagged. | `MiscSafeDAO.cs`, `MiscSafeManager.cs`, `ServerExecutingContext.InitTimers` | [CODE] |
| CW-M22-016 | Generic "all distinct values from a DB column" lookup (misleadingly named) | System (dropdown population) | `IReferenceTableSetting`/`ReferenceTableSettingDAO.GetValues` runs `SELECT DISTINCT <col>,<idcol> FROM <table>` (or a caller-supplied override SQL) against an arbitrary table/column, with optional per-column decryption — **this is not a settings store at all**, despite the name; it is a generic reference-data/dropdown-population helper. | `IReferenceTableSetting.cs`, `ReferenceTableSettingDAO.cs` | [CODE] |
| CW-M22-017 | Local-only install/connectivity diagnostic console | Admin/IT (on the server box only) | `admin_settings_InstallCheck.aspx` 302-redirects away unless `Request.IsLocal`; exposes buttons to test DB connectivity + show/decrypt one `firstname` value, send a test email, write a test log entry/error, encrypt/decrypt `web.config` sections (`connectionStrings`, SMTP settings, `appSettings`) via `RSAProtectedConfigurationProvider`, test an arbitrary LDAP server/credential pair entered on the page, and run one notetaker data-sync test lookup. | `admin_settings_InstallCheck.cs` | [CODE] |
| CW-M22-018 | Admin cache-reset page with a second, ad hoc login check | Admin | `admin_settings_update.aspx` re-authenticates the typed username/password, then checks `IsUserAdminOrInSettingsListOfStaffPidsAllowedToLoginAsAnother` before clearing: the ASP.NET `HttpContext.Cache`, the Setting-catalog cache (`IWebSettingsClientManager.ClearSettingsCache`), several named `IServerCache` sub-items (dynamic-form field caches, test-booking rooms/assets/rules/special-accommodations), and the whole in-process `ICacheStorageManager`. | `admin_settings_update.cs` | [CODE] |
| CW-M22-019 | Ad hoc "re-auth and run any report by id" admin page | Admin | `admin_settings_report.aspx` independently re-checks a username/password against `userinfo`/`peoplegroups` (group 10) with raw SQL, then on success lets the caller run **any** report id with free-text backtick-delimited parameters (corrected from "pipe-delimited") from the querystring via `IReportClientManager.ExecuteReport` — a second, parallel admin-auth mechanism distinct from the main session, feeding straight into M18's already-flagged unsandboxed/unpermissioned report engine. | `admin_settings_report.cs` | [CODE] |

### Storage (files, blobs, FTP)
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M22-020 | Generic swappable file-storage abstraction | System (many other modules) | `IFileStorage.GetFile/SaveFile` plus `BasicFileInfo`/`FileIdentifier`/`InMemoryFile`/`StreamingFile`/`eFileSource`/`eServerStorageSpecialFolders` form a storage-backend-agnostic file layer. Confirmed by M17's Phase 2 pass to back the software-update distribution mechanism (CW-M22-025/026) and to be used directly by other modules (e.g. M16's `CustomDataManager`) as a generic DB-blob/Azure-blob store — not by M17's own document/mail-merge code. | `FileStorage/*.cs`, `IFileStorage.cs`; cross-ref `modules/M17-documents-templates-email.md` | [CODE] |
| CW-M22-021 | Azure Blob storage + SAS token issuance | System | `AzureStorageManager`/`AzureFilesStorageManager` (`Common.Core.Azure`) wrap `CloudBlockBlob`; `IClockWorkSasTokenProvider` issues short-lived, token-based (SAS) client credentials so a caller can talk to blob storage without the server proxying every byte. | `Common.Core.Azure/*.cs`, DTO `Azure/GetBlobSasUriReq/Resp`, `TokenBasedClientCredentialsDTO` | [CODE] |
| CW-M22-022 | Signed/encrypted file storage (PGP) | System | `Storages` DTOs (`DecryptAndVerifyReq/Resp`) front `IFileSign.DecryptAndVerify(UsingFileSystem)`, backed by `Common.DAO.FileSign.Impl`'s full PGP encrypt+sign/decrypt+verify implementation (BouncyCastle) — already flagged by Phase 1 as containing a hardcoded PGP keypair/passphrase literal. | `DTO/Storages/*.cs`; cross-ref `00-assembly-map.md` §2.3 | [CODE] |
| CW-M22-023 | Short-lived scratch-file staging | System | `ITempFile` (9 operations: `AddNewTempFile`(+Async)/`DeleteOldTempFiles`/`DownloadTempFile`(+Async)/`DeleteTempFiles`/`DeleteTempFile`(+Async)/`CopyTempFilesToInstructorExamUploadAndDeleteTempFile` — corrected from just the first two named) and `TempFileContext`/`eTempFileUsage` stage an uploaded file temporarily before it's attached to a final record (e.g. Instructor Exam Upload, confirmed by the dedicated copy-and-delete operation; also student file, media job, etc.) and cleaned up after. | `DTO/TempFiles/*.cs`, `Files/TempFileContext.cs`, `ITempFile.cs` | [CODE] |
| CW-M22-024 | Generic SFTP connection utility | System | `FtpConnectionInfo`/`FtpFileInfo` value objects back `Common.Core.Ftp`'s `FtpManager`, which — despite the "FTP" name on both the entity domain and the manager — always wires up `SFtpClientDAO` (Renci.SshNet), never plain FTP (Phase 1 finding, reconfirmed here). | `FTP/*.cs`; cross-ref `00-assembly-map.md` §2.2 (`Common.Core.Ftp`) | [CODE] |

### Updates and licensing
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M22-025 | Multi-tier patch/update execution | System | `IExecuteUpdateManager`/`ExecuteUpdateManager` runs an ordered list of `IUpdateExecuter`s (one per tier: server/desktop client/web/DB, per Phase 1's assembly map), each tagged with an `ExecutionOrder`, logging to `UpdatingSystem_UpdateStatus` and optionally emailing a result summary. | `ExecuteUpdateManager.cs`, `IUpdateExecuter.cs`, `UpdateDAO.cs` | [CODE] |
| CW-M22-026 | WCF update distribution/check surface | WinForms desktop client (and the web auto-updater) | `IUpdater` (`GetUpdate`/`GetAvailableUpdates`/`ApplyUpdate`/`GetOnScheduleUpdates`/`CancelOnScheduleUpdates`/`UploadUpdateFiles`/`ForceUpdatingServiceToRun`), plus separate `IUpdaterRequired`/`IClientUpdate` contracts. No permission check was found on any of these operations (same pattern already flagged for M18/M19/M20's most powerful operations). | `IUpdater.cs`, `IUpdaterRequired.cs`, `IClientUpdate.cs` | [CODE] |
| CW-M22-027 | Update-completion email notification | System | After running updates, `ExecuteUpdateManager.SendNotificationEmailsAsync` checks `Setting.AUTOMATICUPDATING_EnableEmailNotification` (Group `AUTOMATICUPDATING`, this module's own Setting catalog) and, if enabled, mail-merges a result email (filenames, update type, institution name) via M17's `MailMergingEmailManager`. | `ExecuteUpdateManager.cs` | [CODE] |
| CW-M22-028 | Web-app auto-updater Windows services | System (ops) | Two parallel Windows services (`WebClientUpdaterService`/`WebClient3UpdaterService`, "classic" vs. "v3" `ClockWorkWeb` lines) run a daily, jittered (~4am) timer calling `WebClientUpdaterManager.Run()`: check server, verify package signature, back up, recycle the IIS app pool, swap files. Confirmed in Phase 1; this module owns the `IUpdateExecuter`/`IUpdater` side it calls into. | `Common.Web.Deploy.ClientUpdaterService`/`ClientUpdater3Service`; cross-ref `00-assembly-map.md` §2.5 | [CODE] |
| CW-M22-029 | License key import and validation | Admin (desktop) | `ILicensing`/`LicensingManager` import a license key (`ImportKey`), validate it isn't expired and isn't older than an already-applied key (`IsValidLicense`), store per-product validation parameters (`SaveValidationParameters`), and read keys from an exported file (`FromFile`). Keys live in `LicenseSystem_LicenseInfo`; per-product validation parameters in `LicenseSystem_ProductInfo` (one query site instead calls it `LicensingSystem_ProductInfo` — an inconsistent/typo'd table reference, see Pain points). | `LicensingManager.cs`, `LicenseKeyDAO.cs`, `ILicensing.cs` | [CODE] |
| CW-M22-030 | Per-product license state check | System (several other modules' admin paths) | `GetProductState(productName)`/`GetLicenseState(key)` return `ProductLicenseState`/`LicenseState` (NoneLicense/NotValidLicense/OutdatedLicense/Licensed, or Invalid/Outdated/Updated) by validating the stored key against cached `LicenseProductInfo` parameters and expiry. Confirmed callers outside this module: `ExchangeSyncAdministrationManager`/`GoogleCalendarSyncAdministrationManager` (M10), `Common.Core.Updates` (CW-M22-031), `MailMergingDocManager` (M17 letter generation). | `LicensingManager.GetProductState/GetLicenseState` | [CODE] |
| CW-M22-031 | Server-startup "CAL" license check | System | `ServerExecutingContext.LoadLicences` looks up a license keyed `"CAL"` ("ClockWork Server" / client-access-license style) at boot and caches it only if `LicenseState.Updated`; also computes `ServerLicenseStatus` lazily via `GetProductState("ClockWork Server", ...)`. No server-side WCF operation was found gating on this status, however (consistent with M14's confirmed hardcoded-true license bug and the systemic "declared but not enforced" pattern seen elsewhere in this module). | `ServerExecutingContext.cs` | [CODE] |
| CW-M22-032 | Shared runtime-C#-compilation wrapper | System (Reports/DynamicForms/MagneticCard/Authentication) | `DynamicCompileAssembly` (this module's only entity) wraps a compiled-at-runtime C# source string plus the loaded `Assembly`; the actual CodeDom-based compiler (`Common.DynamicCompiler.CustomCompiler`, confirmed **not Roslyn**) is parameterized per `eCustomCompilerType` (`Reports`, `DynamicForms`, `MagneticCard`, and a 4th Authentication variant), each with its own default assembly-reference/using list. Directly ties to M18's confirmed-unsandboxed "Execute C#" report step and M16's dynamic-forms custom compiler. | `DynamicCompileAssembly.cs`, `Common.DynamicCompiler/eCustomCompilerType.cs`, `CustomCompiler.cs`; cross-ref `modules/M18-reports-engine.md`, `modules/M16-forms-surveys-workflows.md` | [CODE] |

### Caching, Adapters, PerformanceTesting, multi-access notification
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M22-033 | Generic server-side cache invalidation | Admin (via desktop/web) | `IServerCache` (`ClearServerCache`/`ClearServerCacheAllSubItems`/`ClearAllUsersCache`/`ClearCacheItems`) lets a caller invalidate specific `eServerCacheItemType` entries (19 values: allowed-pid lists, dynamic-form field caches, app-type lookups, custom-auth-field caches, etc.) by key or wildcard. The only confirmed caller is the admin cache-reset page (CW-M22-018). | `IServerCache.cs`, `eServerCacheItemType.cs` | [CODE] |
| CW-M22-034 | One-way people-cache preload | System | `IPeopleCache.LoadAllUserObjectsIntoCache` is explicitly documented in its own XML comment as "one-way... for use in Msmq-based services" — a fire-and-forget cache-warm signal, distinct from the synchronous `InitPeopleTableCache` the server already runs on its own boot (CW-M22-005). | `IPeopleCache.cs` | [CODE] |
| CW-M22-035 | In-process, non-clustered cache store | System | `CacheStorageManager`/`ICacheStorageManager` is a plain in-memory `Dictionary`-backed store with its own background expiry timer — there is no distributed/clustered cache technology (no AppFabric/Redis/etc.) anywhere in the decompile, despite the `CacheClusterFull` entity's name (CW-M22-004) implying one. Each IIS worker process/instance has its own independent cache. | `CacheStorageManager.cs` | [CODE] |
| CW-M22-036 | Cross-cutting Entity↔DTO/display "Adapters" layer | System (nearly every module) | Confirmed per Phase 1: 45 Entity-tree + 23 DTO-tree `*Adapter` classes with no enum/lifecycle of their own, spanning almost every business domain (`PersonBaseAdapter`, `AppointmentAdapter`, `DynamicFormsAdapter`/`DynamicDataAdapter`, `AuthenticationAdapter`, `ServiceProviderAdapter`, `RoomAdapter`, `SettingSemanticAdapter`/`SettingAdapter`, `NotificationAdapters` (the `MultiAccessInfo` string round-trip, CW-M22-038), etc.) — a mapping/translation utility layer, not a feature area in its own right. | `Entities/Adapters/*.cs`, `DTO/Adapters/*.cs` | [CODE] |
| CW-M22-037 | Internal performance/load-test harness | System/QA (not user-facing) | `IPerformanceTest` (2 operations, corrected from 1 named: `SearchForPersonPerformanceTest` and `LoadAppointmentsPerformanceTestReq/Resp`) and `PerformanceTestResult`/`PerformanceTestTimeTaken` record timed-execution results for synthetic load scenarios (e.g. bulk appointment loads, person search) — confirmed Phase 1 as a dev/QA tool, not reachable by any real user role. | `PerformanceTesting/*.cs`, `DTO/PerformanceTesting/*.cs`, `IPerformanceTest.cs` | [CODE] |
| CW-M22-038 | "Someone else may be editing this" advisory broadcast (not a lock) | WinForms desktop client | When a user starts editing an appointment, a student's accommodations, or a per-student/per-date dynamic-forms screen, `MultiUserSimultaneousAccessNotificationManager` broadcasts an `InstantMessage` (code 5500, payload = serialized `MultiAccessInfo`/`eMultiAccessType`: Appointment/Accommodations/PerStudentForm/PerDateForm) to every other connected client over the duplex messaging channel. Any client already "on" that same context replies (code 5501); the original sender's `OnAnotherUserIsAlreadyEditingMessageReceived` event fires so its UI can warn the user. There is no server-side lock, queue, or record of who is editing what — it is a peer-broadcast courtesy ping, and **the whole mechanism rides on the `IMessaging`/duplex-callback channel that M09's Phase 2 pass confirmed has no server-side implementation anywhere** — meaning this warning most likely never fires in production today. | `MultiUserSimultaneousAccessNotificationManager.cs`, `MultiAccessInfo.cs`/`MultiAccessContext.cs`/`eMultiAccessType.cs`; cross-ref `modules/M09-reminders-notifications.md` (`IMessaging` has no server implementation) | [CODE] |
| CW-M22-039 | Legacy/batch encryption utility surface | System (admin/migration tooling) | `ILegacyEncryption` (7 operations, corrected from 3 named: `Encrypt`/`Decrypt`/`DecryptLegacyDataItemsNeedingDecryptionReq/Resp`/`EncryptOrDecryptNameDataTableBatch`/`EncryptData`/`DecryptData`/`EncodeUrlVariable`) is a WCF-exposed wrapper over `EncryptionClassLibrary`'s `IEncryption`/`EncryptionFactory` (AES/TripleDES/DPAPI), including a batch "find and re-encrypt legacy plaintext columns" operation. | `DTO/Encryption/*.cs`, `ILegacyEncryption.cs` | [CODE] |
| CW-M22-040 | Connection-string/DB-connection value objects | System | `DbConnectionInfo`/`ClockWorkConnectionString`/`ClockWorkApplicationConnectionString` are plain value objects carrying server/database/credential fields, used by `ServerInstanceInfo` (CW-M22-focused) and the Updates/DB-tier executer to describe which database a given server instance or update step targets. | `ConnectionString/*.cs`, `Database/DbConnectionInfo.cs` | [CODE] |

## Phase 4 live-database findings

- **Open question 6 RESOLVED**: `LicensingSystem_ProductInfo` does not exist anywhere in the live database —
  only `LicenseSystem_ProductInfo` (singular "License," 21 rows) does. Every one of `LicenseKeyDAO`'s
  SQL-text methods (`GetProductKey`, `GetKeys`, `GetSupportPlanKey`, `Save`) is confirmed, by reading the
  literal SQL, to query `LicenseSystem_LicenseInfo` (the 21-row license-key table), never
  `LicensingSystem_ProductInfo` or `LicenseSystem_ProductInfo` directly for those operations — so the
  `LicensingSystem_ProductInfo`/`LicenseSystem_ProductInfo` naming split named in CW-M22-029 is confirmed to
  be exactly what the open question guessed: **a typo in one DAO method (`GetProductNames`) referencing a
  table that does not exist**; if that specific method is ever actually called, it would fail with an
  invalid-object-name SQL error rather than silently returning nothing. `[CODE: live schema export]`
- **New table found, confirmed dead: `LicenseSystem_LicenseKeyInfo`.** A third license-related table (10
  encrypted-varbinary columns — the same shape as `LicenseSystem_LicenseInfo`'s 8 plus two extra,
  `SupportStartDate`/`SupportEndDate`) exists live with **0 rows**. A repo-wide search found it referenced in
  exactly one place outside this schema export: a literal, idempotent `CREATE TABLE` script
  (`IF NOT EXISTS...CREATE TABLE [LicenseSystem_LicenseKeyInfo]...`, dated in its own comment
  "03/26/2010") embedded inside `Common.Core.Updates/Resources/UpdateResources.resx` — i.e. this module's own
  database-patch/update system (CW-M22-025) is what creates this table, as part of a schema-update script
  from 2010. **No DAO, manager, or business-logic code anywhere references this table by name** — confirmed
  by a full-repo search outside the resource file. This is a genuinely dead table, created by this module's
  own Updates mechanism well over a decade ago and never subsequently used by any read or write path.
  `[CODE: live schema export, Common.Core.Updates/Resources/UpdateResources.resx]`
- **Row counts for the license tables** (CW-M22-029/031, Open question 7): `LicenseSystem_LicenseInfo` 21
  rows, `LicenseSystem_ProductInfo` 21 rows — a small, stable set of product/license entries, consistent with
  licensing being configured once and rarely touched. **Not evidence of dead/vestigial enforcement** — see
  the corrected finding below (Pain points): the mechanism these rows feed is confirmed live and enforced,
  just infrequently reconfigured. `[CODE: live schema export]`
- **`UpdatingSystem_UpdateStatus` confirmed live with 14 rows**, columns `ID`/`FileType`/`AddSize`/`IsPublic`/
  `Status`/`Filename` — no date/timestamp column exists on this table at all, so it cannot directly reveal
  *when* each update ran, but the 14 rows themselves are a real, small deployment/version history: each
  appears to represent one tracked update-package file and its apply status (`IsPublic` distinguishing
  public vs. hotfix-style releases per CW-M22-027's "skipped entirely for hot-fix files" note). `[CODE: live
  schema export]`
- **Settings-catalog usage, answering Open question 8's `websettings2` half**: only **293** rows exist in
  `websettings2` against the ~878 declared `Setting` codes — roughly two-thirds of all possible settings have
  never been customized at this institution and are running purely on their coded `[SettingData]` attribute
  defaults (Business rule 2). This is a concrete number for how much of the Setting catalog is actually
  "live configuration" versus unused surface area. `[CODE: live schema export]`
- **`MiscSafe` usage, answering Open question 8's `miscsafe` half**: 65 rows exist in `miscsafe`, far more
  than the 2 keys (`AppointmentsReminder.Enable`/`...TotalSecondsBetweenCheckingForAppsReminder`) this
  decompile's code-only pass could enumerate — concretely confirming Business rule 5's point that there is no
  way to know the full set of `MiscSafe` keys from source alone; roughly 63 other keys are in live use that
  this decompile's code doesn't name anywhere. `[CODE: live schema export]`
- **`misc` table usage**: only 8 rows — small and consistent with the "one-time migration-completion flags"
  framing (CW-M22-013), not a heavily-used store despite having four separate, uncoordinated code paths that
  could write to it. `[CODE: live schema export]`

## Business rules
1. **Setting-catalog scope is per server instance, not per user.** `WebSettingManager`/`SettingManager` key every cache entry and DB row by `InstanceName` (default `"ClockWork"`); the Setting catalog has nothing to do with who is logged in. `[CODE]` `SettingDAO.cs`
2. **A Setting with no stored row falls back to its declared `[SettingData]`/`[DatetimeModifiedSetting]` attribute default**, which can itself be a full HTML page or a complete XML email template literal embedded in the enum's attribute — not just a scalar. `[CODE]` `LookupSetting.GetDefaultValue`, `Setting.cs`
3. **`ISettingManager` is formally obsolete in favour of `IWebSettingManager`/`WebSettingManager`**, but both still exist, both still work, and both are still referenced from different call sites — a live, not-yet-cleaned-up migration. `[CODE]` `[Obsolete("Use IWebSettingManager instead")]` on `ISettingManager`; `[Obsolete("Use WebSettingManager instead")]` on `SettingManager`
4. **Four code paths write the same `misc` table**, with no coordination between them beyond happening to use the same `misccode`/`miscstring` columns (CW-M22-013). A value written by one is visible to all, but each has its own enum/typing conventions (`eMiscCode`, raw `int code`, raw `string key`). `[CODE]`
5. **`MiscSafe` keys are free-text strings, always upper-cased on write/read**, with no declared catalog anywhere in code — there is no way to enumerate "all MiscSafe keys the app might read" without grepping for literal string constants. `[CODE]` `MiscSafeDAO.cs`
6. **A `Group`'s `LicensingProductName` is enforced, but at the page-gate level, not at the Setting level.**
   No code path checks it before showing, saving, or evaluating a `Setting` directly — that decoupling is real.
   But `LicensingClientWebClientManager.CheckIsModuleLicensed`/`IsModuleLicensed` do check it, gating 25 real
   `ClockWorkWeb` master/code-behind pages and redirecting to `/misc/licensing.aspx` when a module's product is
   unlicensed. So the module's *settings themselves* are unguarded by license status, but the module's *pages*
   generally are — via a separate mechanism than the Setting system itself. `[CODE]`
   `LicensingClientWebClientManager.CheckIsModuleLicensed`
7. **Update notification emails are opt-in per instance** via `Setting.AUTOMATICUPDATING_EnableEmailNotification`, and are skipped entirely for files flagged as hot-fixes. `[CODE]` `ExecuteUpdateManager.SendNotificationEmailsAsync`
8. **A newer-dated license for the same product silently wins** — `LicensingManager.IsValidLicense` rejects an incoming key only if a currently-applied key for that product has a *later* `IssuedDate`; it does not otherwise reconcile conflicting keys. `[CODE]` `LicensingManager.IsValidLicense`
9. **No permission check was found on any WCF operation in this module's scope** (`IWebSettings`, `IMiscTableSettings`, `ILicensing`, `IUpdater`/`IUpdaterRequired`/`IClientUpdate`, `IServerCache`, `IPeopleCache`, `IReferenceTableSetting`) — this extends the systemic finding already logged for M18/M19/M20 to platform configuration, licensing, update distribution, and cache invalidation as well. `[CODE]` (absence confirmed across the listed service-manager classes)
10. **The multi-access "someone else is editing" warning is advisory only — there is no lock and no last-write-wins arbitration beyond whatever the database's own row-update semantics provide.** Two staff members can both open and both save the same appointment/accommodation/form; the second save simply overwrites the first with no conflict detection at the data layer. `[CODE]`/`[INFERRED]` (no lock table or optimistic-concurrency check found accompanying `MultiAccessInfo`)

## Data model

### Entities (selected; full per-domain field lists are in the Features table's cited files)
| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `Setting` | *(enum value itself)* | `Setting` | one of ~878 codes | carries `[SettingData]`/`[DatetimeModifiedSetting]` attribute with name/subgroup/description/`Group`/`SettingSemantic`/default value/hidden flag |
| `Group` | *(enum value itself)* | `Group` | one of 35 licensable module groupings | carries `[GroupData]`: display name, icon, description, default signature/from Setting ids, `LicensingProductName` (enforced at the page-gate level — see CW-M22-012), `IsActive` |
| `LookupSetting` | Setting, SettingDataAttribute, Group, Name, SubGroup, GroupName, Description, SystemType, SemanticType, HasDefaultValue, IsHidden | | derived read-only view over a `Setting`'s attribute metadata | |
| `AppSetting` | LookupSetting, Value, UserComment | | the actual stored/resolved value for one Setting in one instance | |
| `ServerInstanceInfo` (: `InstanceInfo`) | ClockWorkServerInstanceName, ProgramFilesFolder, X509FindType/Value, ClockWorkServerDbConnectionInfo, ClockWorkTrackingDbConnectionInfo, ClockWorkFilesDbConnectionInfo, PatchUsername/Password, ContainsPatchCredentials | | identifies one running server instance + its 3 DB connections + patch creds | |
| `ClockWorkServerConnectionInfo` | VirtualDirectory, Certificate, HttpHostname/Port, TcpHostname/Port, IISVersion, IdentityDNS | | read from the Windows registry, cached, served to clients | |
| `ClockWorkClientStartup` | SessionChooserDefaultValue, Rooms, DefaultBackGroundImage, Screens, Sessions, UserPermissionIsAllowedSet, UseAlertTriggerSystem, AnyAlertTriggerDontAllowAppointmentBookingItems, ServerNonce, ServerCNonce | | one-shot desktop-client bootstrap payload | |
| `CacheClusterFull` (: `BusinessBase<int>`) | PersonId, UserSettings, UserPermissions, OverrideDtpNowAdjusted, ActiveDynamicForms, AppointmentTypesWithExtendedInfo (+PointOfContact variant), Groups, WorkshopDefinitions, AppointmentShowTimeAsLookupList, AppointmentIconLookupList, SessionLookupList, DynamicScreenNonDataControlCodes | | per-person warm-cache bundle, not a cache-cluster technology | |
| `LicenseKeyInfo` | ProductName, LicenseKey, LicenseType, IssuedDate, ExpiryDate | | row in `LicenseSystem_LicenseInfo` | |
| `LicenseProductInfo` | ProductName, ProductParameters | | row in `LicenseSystem_ProductInfo` | |
| `ServerCacheItem` | *(key, value, type)* | | `eServerCacheItemType` (20 values, corrected from 19) tags what a cache entry represents for selective invalidation | |
| `MultiAccessInfo` | AccessType (`eMultiAccessType`), Context (`MultiAccessContext`), WhoIsAccessingPersonId, WhoIsAccessingDisplayName | | advisory broadcast payload, not a lock record | |
| `DynamicCompileAssembly` | Code (string), Assembly — corrected from "SourceCode"/"CompiledAssembly" | | wraps one runtime-compiled C# assembly; `eCustomCompilerType` picks the import/using preset | |

### ER diagram
```mermaid
erDiagram
    SERVERINSTANCE {
        string InstanceName
        string ProgramFilesFolder
        string PatchUsername
    }
    SETTINGGROUP {
        int GroupCode "33 groups"
        string LicensingProductName "enforced via page gate, not at Setting level"
    }
    SETTING {
        int SettingCode "~878 codes"
        string SemanticType
    }
    APPSETTING {
        string InstanceName
        int SettingCode
        binary EncryptedValue
    }
    MISCTABLE {
        int MiscCode
        string MiscString
    }
    MISCSAFE {
        string SafeKey "free text, upper-cased"
        string SafeValue
    }
    LICENSEKEY {
        string ProductName
        string LicenseKey
        datetime ExpiryDate
    }
    UPDATESTATUS {
        string FileType
        bool IsPublic
        int AddSize
    }
    MULTIACCESSINFO {
        int AccessType
        int WhoIsAccessingPersonId
    }

    SETTINGGROUP ||--o{ SETTING : "contains"
    SETTING ||--o{ APPSETTING : "value stored per instance (websettings2)"
    SERVERINSTANCE ||--o{ APPSETTING : "scopes"
    SERVERINSTANCE ||--o{ LICENSEKEY : "licensed against"
    SERVERINSTANCE ||--o{ UPDATESTATUS : "receives"
    MISCTABLE ||--|| MISCTABLE : "shared by 4 redundant DAOs"
    MULTIACCESSINFO }o--|| SERVERINSTANCE : "broadcast only, no persisted row"
    LICENSEKEY ..o{ DEADLICENSEKEYINFO : "confirmed dead - see Phase 4 findings"

    DEADLICENSEKEYINFO {
        int ID PK "table LicenseSystem_LicenseKeyInfo - CONFIRMED DEAD, 0 rows, no code reference"
        varbinary LicenseKey
        varbinary SupportStartDate "only in this table, never written"
        varbinary SupportEndDate "only in this table, never written"
    }
```

Live row counts confirming the diagram above (`[CODE: live schema export]`): `websettings2` 293 rows (PK
`websettingid`) against ~878 declared `Setting` codes; `misc` 8 rows (no PK declared); `miscsafe` 65 rows
(PK is the key itself, `safekey`); `LicenseSystem_LicenseInfo` 21 rows (PK `ID`); `LicenseSystem_ProductInfo`
21 rows (PK `ID`); `LicenseSystem_LicenseKeyInfo` 0 rows, confirmed unreferenced by any code — see Phase 4
findings above; `UpdatingSystem_UpdateStatus` 14 rows (PK `ID`, no date column). `LicensingSystem_ProductInfo`
(the name CW-M22-029 flagged as possibly a typo) **does not exist** — confirmed, see Phase 4 findings.

### Entity <-> table mapping

| Entity/mechanism (C#) | Live table | Confirmed PK | Row count | Notes |
|---|---|---|---|---|
| `AppSetting`/`Setting`/`Group`/`LookupSetting` | `websettings2` | PK `websettingid` | 293 | `[CODE: live schema export]` — vs. ~878 declared codes, see Phase 4 findings |
| `eMiscCode` + this module's `IMiscTableSettings` + the 2 other ad hoc paths (4 code paths, 1 table) | `misc` | no PK declared | 8 | `[CODE: live schema export]` |
| `MiscSafe` free-text key/value store | `miscsafe` | PK `safekey` (the key itself) | 65 | `[CODE: live schema export]` — only 2 of 65 keys are named anywhere in code |
| `LicenseKeyInfo` | `LicenseSystem_LicenseInfo` | PK `ID` | 21 | `[CODE: live schema export]` — the real, actively-queried table |
| `LicenseProductInfo` | `LicenseSystem_ProductInfo` | PK `ID` | 21 | `[CODE: live schema export]` |
| *(no entity — confirmed dead)* | `LicenseSystem_LicenseKeyInfo` | PK `ID` | 0 | `[CODE: live schema export]` — created by this module's own Updates script, never used; see Phase 4 findings |
| *(the name `GetProductNames` queries, per CW-M22-029)* | `LicensingSystem_ProductInfo` — **does not exist** | — | — | `[CODE: live schema export]` — confirmed typo, resolves Open question 6 |
| Update-run tracking | `UpdatingSystem_UpdateStatus` | PK `ID` | 14 | `[CODE: live schema export]` — no date column, see Phase 4 findings |
| `ServerInstanceInfo` | — (Windows registry, `HKLM\...\ClockWorkServer Application\<instance>\...`) | n/a | n/a | not a DB object at all — naming-convention/deployment link only |

## Statuses and state machines
None of this module's enums represent a code-enforced lifecycle with transitions; all are classification/type
enums. Full value lists (clean-room: names only):
- **`eBindingType`** (5): `Unspecified`, `NetTcpBinding`, `HttpBinding`, `MsmqBinding`, `NetPipeBinding`
- **`eClockWorkServerInstanceName`** (6): `ClockWorkServer`, `ClockWorkServerTesting`, `ClockWorkServer2`, `ClockWorkServer3`, `ClockWorkServer4`, `ClockWorkServer5`
- **`eClockWorkStartupMode`** (5): `Calendar`, `Test_Booking`, `Service_Provider`, `Alternate_Format`, `Inventory_System`
- **`eServerCacheItemType`** (19): `Unknown`, `allUserObjects`, `allGroups`, `allRoomGroups`, `uAllowedStudentPids`, `uAllowedStaffPids`, `uAllowedRoomPids`, `uAllowedResourcePids`, `uDynamicFormFields`, `uDynamicFormFieldsTree`, `uDynamicFieldCid_Email`, `uDynamicForm_LookupList`, `uAllowedPidsCombined`, `uAllowedAppTypeIds`, `uAllActiveAppTypes`, `uAllInactiveAppTypes`, `uAllUserObjectsBiggestPid`, `uWebAuthenticationCustomFieldStaff`, `uWebAuthenticationCustomFieldStudent`, `uAllAppTypesWithGroups`
- **`eMultiAccessType`** (5): `Unknown`, `Appointment`, `PerStudentForm`, `PerDateForm`, `Accommodations`
- **`SettingSemantic`** (35, corrected — direct count of the list below, not 28): `INTEGER`, `XML`, `HTML`, `TEXT`, `IMAGE`, `REFERENCE_ARRAY`, `COLOR`, `DATETIME`, `BOOLEAN`, `EMAIL_TEMPLATE`, `CHANNELS`, `SCHEDULE_TYPES`, `ASSETS`, `TESTRULES`, `ROOMS`, `SPECIALACCOMMODATIONS`, `PASSWORD`, `CSHARPCODE`, `LOGINAUTHENTICATIONMETHODS`, `CLOCKWORKSYNCUSERS`, `CUTOFFTIME`, `TIME`, `AUTHORIZATION_CONTEXT`, `AUTHENTICATION_CONTEXT`, `CONTROLID_PERSTUDENT`, `CONTROLID_ACCOMM`, `CONTROLID_PERDATE`, `CONTROLID_PERAPP`, `CONTROLIDS_PERSTUDENT`, `REQUIRED_SESSION_FORMS`, `STUDENT_FILES_RULES`, `CONTROLIDS_ACCOMMODATIONS`, `CAMPUSES_WITH_EMAILTEMPLATEIDS`, `ACCOMMODATIONS_ALTFORMATTYPES_MAPPINGS`, `APPOINTMENTBOOKING_PRECALENDAR_QUESTIONNAIRE`
- **`FormSettingType`** (5): `STRING`, `INTEGER`, `BOOLEAN`, `REFERENCE_ARRAY`, `PASSWORD`
- **`Group`** (35, corrected — direct count of the list below, not 33; full list with `LicensingProductName` is in `Group.cs`): `APPOINTMENTBOOKING`, `CLUBS`, `GENERAL`, `INSTRUCTOR`, `KIOSK`, `LDAP`, `LOG`, `LOGIN`, `MODULES`, `NOTETAKING`, `NOTETAKINGB`, `SELFREGISTRATION`(obsolete, use `SELFREGC`), `TESTBOOKING`, `UNKNOWN`, `WORKSHOPS`, `NOTETAKINGSCANNER`, `CUSTOM`, `ACCOMMODATIONS`, `EXAMBOOKING`, `OTHER`, `INVENTORYSYSTEM`, `STAFF`, `TESTBOOKINGALT`, `CLOCKWORKSERVER`, `CLOCKWORKAPPOINTMENTSYNC`, `INTAKE`, `SELFREGC`, `AUTOMATICUPDATING`, `VETERANS`, `TUTORING`, `ALTERNATEFORMAT`, `SURVEYS`, `REQUIREDSESSIONFORM`, `STUDENTFILES`, `ONLINEFORMS`
- **`eExecuteUpdateStatus`** — referenced (`Updated`/`Error` seen in evidence); full list not re-transcribed here, see `Common.Public/.../Updates/eExecuteUpdateStatus.cs` for Phase 4 extraction
- **`ProductLicenseState`** (4): `NoneLicense`, `NotValidLicense`, `OutdatedLicense`, `Licensed`
- **`LicenseState`** (3): `Invalid`, `Outdated`, `Updated`
- **`eCustomCompilerType`** (4, `Common.DynamicCompiler`, out-of-scope assembly but directly backs this module's `DynamicCompileAssembly`): `Reports`, `DynamicForms`, `MagneticCard`, and a 4th Authentication-scenario variant

## Workflows

**Server boot sequence**
```mermaid
flowchart TD
    A[ServerExecutingContext constructed] --> B{DB reachable?}
    B -- no --> C[Start 30s retry timer]
    C --> B
    B -- yes --> D[Init]
    D --> E[LoadLicences: cache 'CAL' key if valid]
    D --> F[InitServerConnectionInfo: read registry hostnames + OldSetting binding type]
    D --> G[InitTimers: ExpiredSessions daily + AppointmentsReminder MiscSafe-gated]
    D --> H[InitUserLogon: subscribe membership OnUserLogon]
    D --> I[InitPeopleTableCache: warm people cache]
    D --> J[Reload active auth sessions]
```

**Setting resolution (`WebSettingManager.GetSetting`)**
```mermaid
flowchart TD
    A[GetSetting(Setting)] --> B{Group cached for this instance?}
    B -- yes --> C[Return match from cached group list]
    B -- no --> D{Setting itself cached?}
    D -- yes --> C
    D -- no --> E[Query websettings2 by instance+settingcode]
    E --> F{Row found?}
    F -- yes --> G[Deserialize/decrypt stored value]
    F -- no --> H[Use LookupSetting attribute default value]
    G & H --> I[Cache 30 min, return AppSetting]
```

**Multi-access advisory broadcast**
```mermaid
sequenceDiagram
    participant A as Staff A (desktop client)
    participant Chan as Duplex messaging channel (IMessaging — no server impl, per M09)
    participant B as Staff B (desktop client)

    A->>Chan: InstantMessage code=5500, MultiAccessInfo(AccessType, Context, WhoIsAccessing)
    Chan-->>B: broadcast (if channel were live)
    B->>B: OnQueryAreYouEditingThisData: am I editing the same Context?
    alt B is editing the same record
        B->>Chan: InstantMessage code=5501, same MultiAccessInfo
        Chan-->>A: deliver reply
        A->>A: OnAnotherUserIsAlreadyEditingMessageReceived fires (UI warning)
    else B is not
        Note over B: no reply sent
    end
    Note over A,B: No lock, no server record — both can still save; last write wins at the DB layer
```

## Notifications and documents
- **Update-run completion email** — triggered by `ExecuteUpdateManager` after any update batch when `Setting.AUTOMATICUPDATING_EnableEmailNotification` is true; content is mail-merged (M17 `MailMergingEmailManager`) with filenames/update type/execution time/institution name; skipped for hot-fix files. `[CODE]`
- **`SettingSemantic.EMAIL_TEMPLATE`-typed Settings carry full XML email-template literals as their declared default value** (e.g. Alt-Format's "ready to download"/"proof of purchase rejected" notification emails seen while reading `Setting.cs`) — these are *content* for other modules' notifications (M14 in the examples found), not notifications this module sends itself; this module is simply where that templated content lives and is resolved from. `[CODE]`
- No other email/letter/in-app notification is triggered directly by this module. `[CODE]` (absence confirmed for Connection/Startup, Storage, Caching, Licensing proper)

## Permissions and settings
- **No server-side permission check was found on any WCF operation in this module's scope** — `IWebSettings`, `IMiscTableSettings`, `ILicensing`, `IUpdater`/`IUpdaterRequired`/`IClientUpdate`, `IServerCache`, `IPeopleCache`, and `IReferenceTableSetting` all lack any `IsUserAllowed`/admin check in their service-manager implementations. This is the same systemic gap already logged for M18 (reports)/M19 (raw SQL)/M20 (jobs) in `PROGRESS.md`, now confirmed to extend to platform settings, licensing, update distribution, and cache invalidation too. `[CODE]`
- **The only confirmed access control in this module is session-/IIS-level, not permission-level**: `admin_settings_InstallCheck` requires `Request.IsLocal` (must be on the server box itself); `admin_settings_update`/`admin_settings_report` each re-run their own ad hoc username/password (+ admin-group or "allowed to log in as another" check) independent of the normal login session. `[CODE]`
- **Settings catalog** — see `CW-M22-009..012` above; this module *is* one of the settings catalogs for Phase 3's `settings-catalog.md` (alongside M02's `OldUserSetting`, the shared `misc` table, and `MiscSafe` — see the definitive mapping below).
- **This module reads M02's `OldUserSetting` system in exactly one confirmed place**: `SETTING_ClockWorkServer_PreferredBindingType` (server startup, CW-M22-002) — otherwise the two settings systems are structurally and operationally independent, reconfirming M02's own finding that the split is "structurally clean but functionally leaky."

### Definitive settings/configuration inventory (the investigation this module was asked to resolve)
Four genuinely distinct persistent configuration/settings mechanisms exist, plus one unrelated namesake:

1. **`OldUserSetting`/`eSettingCode`** (M02's subject) — person/group/"everyone" scoped, ~563 declared codes, tables `settings`/`settingsgroups`. Confirmed by M02 as the dominant, actively-used settings system for per-user/role preferences and feature toggles.
2. **`misc`/`eMiscCode`** — a single global row per enum code (table `misc`), used for one-time migration-completion flags and a few config pointers. Owned conceptually by M02 (`MiscCodeManager`), but **this module (M22) adds a second, WCF-exposed front door to the identical table** (`IMiscTableSettings`/`MiscTableSettingsDAO`, used specifically for the LDAP connection-info blob and login method) — and a third and fourth ad hoc front door exist too (CW-M22-013). Not four different stores; one table, four uncoordinated code paths.
3. **`Setting`/`AppSetting`/`Group`/`LookupSetting`/`SettingSemantic`** (this module, CW-M22-009..012) — the "modern Setting catalog" that M09 and M16 referenced as something distinct from `OldUserSetting` without being able to place it. Confirmed: it is per-**server-instance** (not per-user), ~878 codes across 33 licensable Groups, table `websettings2`, full WCF (`IWebSettings`)/REST/WinForms three-mode exposure, heavily used live across ~15+ other modules (TestBooking, FinalExamsView, CourseRegistrations, DataSync, DynamicForms, Intake, MailMerging, Notetaking, SpireDoc letter generation, StudentAccommodationRequests, StudentFiles, Tutoring, AlertTrigger, Updates, ClockWorkServerConnection). This is where rich content (full HTML pages, XML email templates) and institution-wide module configuration live, as opposed to M02's per-user toggles.
4. **`MiscSafe`** (`IMiscSafeManager`/`MiscSafeDAO`, table `miscsafe`) — a fourth store with no enum catalog at all: arbitrary uppercased string keys, confirmed used by the server bootstrap for operational flags (`AppointmentsReminder.Enable`/`...TotalSeconds...`). The same raw-key pattern M09 and M20 independently found elsewhere.
5. **`IReferenceTableSetting`** — despite its name, **not a settings store**; a generic "distinct values from an arbitrary DB column" lookup used to populate dropdown/reference lists (CW-M22-016). Should not be conflated with the four real settings mechanisms above when writing `settings-catalog.md`.

**Recommendation for `settings-catalog.md` (Phase 3):** model axis 1 = scope (per-user/group/everyone vs. per-server-instance vs. global-single-row vs. free-text-flag), axis 2 = content richness (scalar vs. rich-content/template). Collapse the four `misc`-table front doors into one. Treat `IReferenceTableSetting` as a separate "reference data lookup" capability, not a settings mechanism.

## Integrations and jobs
- **Hangfire/`ClockWorkServerJob` (M20)** and **the server's own two `System.Timers.Timer`s** (expired-session cleanup, appointments-reminder, CW-M22-007/008) are three independent scheduling mechanisms, confirming Phase 1's assembly-map finding #8 from this module's own evidence. `[CODE]`
- **Azure Blob Storage** — used by `FileStorage`/`Common.Core.Azure` for update-package distribution and as a generic blob backend for other modules' file storage. `[CODE]`
- **Windows Registry** — the server's own connection info (hostnames) is read from `HKLM\...\ClockWorkServer Application\<instance>\...`, not a database or config file; this is a deployment/installer dependency worth flagging for any rebuild's infrastructure-as-code plan. `[CODE]`
- **IIS / `Microsoft.Web.Administration`** — the Updates engine's web-tier executer and the two auto-updater Windows services manage IIS app pools directly (start/stop/recycle), with an `appcmd.exe` shell fallback (Phase 1 finding, this module's scope). `[CODE]`
- **M17 (MailMerging)** — consumed by the Updates email-notification path (CW-M22-027) and by `MailMergingDocManager`'s license check (CW-M22-030). `[CODE]`
- **M10 (Calendar sync)** — `ExchangeSyncAdministrationManager`/`GoogleCalendarSyncAdministrationManager` call this module's `LicensingManager.GetProductState` as part of their admin checks. `[CODE]`
- **M18 (Reports)** — shares the `Common.DynamicCompiler` runtime-compilation engine (CW-M22-032) and is the destination of the ad hoc admin report-runner page (CW-M22-019). `[CODE]`
- **M16 (DynamicForms/CustomForms)** — shares the same compiler (`DynamicForms` `eCustomCompilerType`) and consumes `IFileStorage` via `CustomDataManager` (confirmed by M17's Phase 2 pass). `[CODE]`

## DB objects referenced
| Object | Type | Used by | Read/Write |
|---|---|---|---|
| `websettings2` | table — **confirmed live**, PK `websettingid`, 293 rows | `SettingDAO.GetSettings/GetSetting/Save/GetInstanceNames` | R/W |
| `misc` | table — **confirmed live**, no PK, 8 rows | `MiscCodeDAO` (M02), `MiscTableSettingsDAO` (this module), `Misc/MiscDAO`, `LookupCourses/SessionDAO` (inline) — four code paths, one table | R/W |
| `miscsafe` | table — **confirmed live**, PK `safekey`, 65 rows (only 2 keys named in code) | `MiscSafeDAO.Save/GetValue/GetKeys` | R/W |
| `LicenseSystem_LicenseInfo` | table — **confirmed live**, PK `ID`, 21 rows | `LicenseKeyDAO.GetProductKey/GetKeys/GetSupportPlanKey/Save` | R/W |
| `LicenseSystem_ProductInfo` | table — **confirmed live**, PK `ID`, 21 rows | `LicenseKeyDAO.GetProductsInfo/SaveValidationParameters` | R/W |
| `LicensingSystem_ProductInfo` | **confirmed does not exist in the live database** — resolves Open question 6: `LicenseKeyDAO.GetProductNames`'s SQL text names a table that was never created; every other `LicenseKeyDAO` method correctly queries `LicenseSystem_LicenseInfo` | `LicenseKeyDAO.GetProductNames` | R (would fail if ever called — invalid object name) |
| `LicenseSystem_LicenseKeyInfo` *(not previously documented — Phase 4 finding)* | table — **confirmed live but 0 rows**; created by a 2010-dated schema-update script embedded in `Common.Core.Updates/Resources/UpdateResources.resx` (this module's own Updates mechanism); **zero business-logic code anywhere references it** | none — confirmed dead | none |
| `UpdatingSystem_UpdateStatus` | table — **confirmed live**, PK `ID`, 14 rows, no date column | `UpdateDAO.GetAvailableUpdates/GetAllExecutionStatus` | R/W |
| `people` | table | `admin_settings_InstallCheck` (connectivity/decryption smoke test) | R |
| `userinfo`, `peoplegroups` | tables | `admin_settings_report` (ad hoc admin re-auth check) | R |
| HKLM registry: `ClockWorkServer Application\<instance>\{TcpHostname,HttpHostname}` | Windows registry, not a DB object | `ClockWorkServerConnectionInfoManager.GetClockWorkServerConnectionInfo` | R |

All other access in this module's scope is inline parameterized SQL through `Databases.DatabaseLayer`; no additional
named stored procedures were found beyond the ones listed above. `[CODE]`

## UI entry points
- **`ClockWorkWeb/admin/settings/admin_settings_InstallCheck.aspx`** — Admin/IT, local-machine-only (redirects off-box requests): DB connectivity + decrypt smoke test, test email send, test log entry/error, web.config section encrypt/decrypt, ad hoc LDAP connection test, one notetaker-data-sync lookup. Layout = `[NEEDS-HUMAN]`. `[CODE]`
- **`ClockWorkWeb/admin/settings/admin_settings_update.aspx`** — Admin, re-authenticates independently of the normal session: clears all server/web/Setting-catalog caches after confirming admin-or-login-as-another rights. Layout = `[NEEDS-HUMAN]`. `[CODE]`
- **`ClockWorkWeb/admin/settings/admin_settings_report.aspx`** — Admin, a second independent re-auth (raw SQL against `userinfo`/`peoplegroups`): runs any report id with free-text parameters. Layout = `[NEEDS-HUMAN]`. `[CODE]`
- **`ClockWorkWeb/admin/settings/admin_settings_Default.aspx`** — thin landing page (one hyperlink field, no logic beyond that). Layout = `[NEEDS-HUMAN]`. `[CODE]`
- **No web UI was found for**: editing the `Setting`/`AppSetting` catalog's values, importing/viewing license keys, viewing/editing server connection info, or configuring update schedules. Given the `SettingSemantic` attribute's `WinFormsEditorControlClass` pointers (all into the absent `Common.UI.WinForms`/`Common.UI.Admin.WinForms` assemblies), these are presumed WinForms-desktop-only admin screens — the same missing-desktop-client gap M02 already flagged. `[CODE]`/`[NEEDS-HUMAN]`

## Open questions `[NEEDS-HUMAN]`
1. Is the WinForms desktop admin tool (absent `.exe`/`Common.UI.Admin.WinForms`/`Common.UI.WinForms` assemblies) still how UVic manages the `Setting`/`AppSetting` catalog, licenses, and server connection info today — or has this all moved to direct DB/registry edits, or a tool not in this decompile? (Same open question M02 raised for permissions/old-settings; this module shows it applies to at least three more admin surfaces.)
2. Confirm whether the WCF service-activation mechanism question from Phase 1 (`00-assembly-map.md` §6.2, no `.svc`/`ServiceHost` found) has any bearing specific to this module's contracts (`IWebSettings`, `ILicensing`, `IUpdater`, etc.) — are they hosted differently from the rest?
3. Is the Hangfire bootstrap gap M20 confirmed missing also meant to run any of this module's scheduled work (e.g. `GetOnScheduleUpdates`/`CancelOnScheduleUpdates` imply a job-like scheduling concept inside `IUpdater` itself) — or is update scheduling entirely separate from Hangfire/`ClockWorkServerJob`?
4. Is the REST client mode (`WebSettingsRestClientManager`, etc.) for this module's services actually consumed by any real external client, consistent with Phase 1's open question about whether the app-wide REST mode has a confirmed production consumer?
5. Does UVic rely on the "someone else is editing" advisory warning (CW-M22-038) today? Given it depends on the `IMessaging` channel M09 confirmed has no server implementation, staff may already be experiencing silent concurrent-edit conflicts (last-write-wins) without any warning ever appearing — worth a direct check against recent support tickets.
6. **RESOLVED by Phase 4.** `LicensingSystem_ProductInfo` does not exist in the live database at all — only
   `LicenseSystem_ProductInfo` does, and every `LicenseKeyDAO` method's SQL text was confirmed (by reading
   the literal query strings) to correctly target `LicenseSystem_LicenseInfo`/`LicenseSystem_ProductInfo`,
   **except** `GetProductNames`, whose query names the nonexistent `LicensingSystem_ProductInfo` — confirmed
   as a plain typo that would throw an invalid-object-name SQL error if that one method were ever actually
   called. `[CODE: live schema export]`
7. ~~Is the "CAL" product key (CW-M22-031, server-startup client-access-license check) actually enforced anywhere at runtime...?~~ **RESOLVED 2026-12-09:** yes — `MembershipManager.SetTokenGrantedStatus` reads the cached "CAL" key to cap concurrent sessions against `NLicenses`, setting `eSessionTokenStatus.AboveConcurrentUserLimit`. See the corrected CW-M22-012/Business rule 6 above.
8. **RESOLVED by Phase 4.** Row counts for `websettings2` (293 rows, vs. ~878 declared `Setting` codes —
   roughly two-thirds of all possible settings run on coded defaults, never customized), `misc` (8 rows —
   a small set of one-time flags), `miscsafe` (65 rows — far more keys in live use than the 2 named anywhere
   in code), and `LicenseSystem_LicenseInfo`/`LicenseSystem_ProductInfo` (21 rows each) now give concrete
   numbers for how much of each configuration surface is actually customized at this institution versus left
   at defaults — useful for scoping a rebuild's configuration surface, per the original question's intent.
   `[CODE: live schema export]`
9. **New from Phase 4.** Why was `LicenseSystem_LicenseKeyInfo` created (by a 2010-dated schema-update script
   embedded in `Common.Core.Updates/Resources/UpdateResources.resx`) if no code anywhere subsequently reads
   or writes it? Was this an abandoned redesign (adding `SupportStartDate`/`SupportEndDate` tracking to
   licenses) that TechnoPro started and never finished switching over to, or a leftover from a different
   product line's update script that happened to get bundled into ClockWork's own updater? `[NEEDS-HUMAN]`

## Pain points and improvement ideas
- **Four independent, uncoordinated code paths write the identical `misc` table** (`MiscCodeDAO`, `MiscTableSettingsDAO`, `Misc/MiscDAO`, and inline SQL in `SessionDAO`) — a clear consolidation target; a rebuild should have exactly one key/value config DAO. *(observation, [CODE])*
- **Five total settings/config mechanisms (four real + one misleadingly-named lookup helper) with no shared abstraction, naming convention, or admin surface** make "where would this config value live" and "how do I find every setting that affects feature X" genuinely hard to answer today without reading source — directly validated by the fact that three *other* modules' Phase 2 passes (M09, M16, and by implication M20) referenced "the modern Setting catalog" without being able to identify or place it until this module traced it. *(observation, [CODE])*
- **Corrected 2026-12-09:** `Group.LicensingProductName` and the server-startup "CAL" license cache are **not**
  vestigial — both have real, live, working enforcement paths. `LicensingProductName` gates 25 `ClockWorkWeb`
  page master files via `LicensingClientWebClientManager.CheckIsModuleLicensed` (see CW-M22-012); the cached
  "CAL" key is read by `MembershipManager.SetTokenGrantedStatus` to cap concurrent sessions against the
  license's `NLicenses`. The one piece that genuinely is unused is the lazily-computed
  `ServerExecutingContext.ServerLicenseStatus` *property* itself (zero readers) — not the underlying mechanisms.
  This contrasts with, rather than parallels, M14's hardcoded-true license gate, which really is decorative.
  *(observation, [CODE])*
- **No permission check on any of this module's WCF operations** (Settings save/clear-cache, license import, update distribution, server-cache invalidation) extends the systemic gap already flagged for M18/M19/M20 — any authenticated caller (any logged-in staff/student session, depending on how broadly session tokens are issued) could in principle clear all caches, import a license key, or push/pull update files. *(observation, [CODE])*
- **`CacheClusterFull`'s name promises a distributed cache cluster; the actual implementation (`CacheStorageManager`) is a single in-process `Dictionary`** with no cross-instance coordination — in a multi-instance deployment (six named server instances are supported per `eClockWorkServerInstanceName`), each instance's cache is independent, so a cache-clear on one instance does not propagate to the others. *(observation, [CODE])*
- **Server connection info coming from the Windows registry rather than the database or a config file** is an unusual, easy-to-miss deployment dependency for anyone trying to script/automate a ClockWork install or move it to containers. *(observation, [CODE])*
- **Two independent, ad hoc "second login" checks exist on top of the normal session** (`admin_settings_update`'s re-auth, `admin_settings_report`'s raw-SQL-against-`userinfo` re-auth) instead of reusing the one real permission system — each is its own small, easy-to-get-wrong security surface, and `admin_settings_report` in particular hands the caller the ability to run any report id with arbitrary parameters once past its own bespoke check. *(observation, [CODE])*
- **The multi-access warning mechanism appears non-functional in practice** because it depends on `IMessaging`, which M09 confirmed has no server-side implementation at all — meaning the advisory "someone else is editing this" dialog likely never appears today, leaving concurrent edits to silently last-write-win. *(observation, [CODE])*
