# 00: Assembly Map

Evidence tags: `[CODE]` = confirmed by reading source. `[INFERRED]` = reasonable inference from names/structure, not fully traced.

Scope: all 255 top-level folders under `ClockworkProject/` (excluding `FeatureMap/` itself). **127 are first-party**
(TechnoPro/Clockwork code — `ClockWork*`, `Common.*`, `Databases`, `DynamicScreens`, `ReportFunctions`,
`EmailClassLibrary`, `EncryptionClassLibrary`, `ImportExportClassLibrary`, `UnivOleDb`, `AutoComboBox`,
`WCFExtras*`, `skmValidators`); **128 are third-party/BCL** (vendored open-source or Microsoft framework
assemblies, listed in §4).

---

## 1. Client/server topology — corrections to the plan's assumptions

This is the most important section to read before Phase 2: several of the plan's starting assumptions about
how the app is wired together turned out to be wrong, and getting this right changes how every module's
"UI entry points" section should be written.

1. **There is a WCF backbone, and there is a staff desktop client — but they're less central than the plan assumed.**
   `ClockWorkServer.Contracts` defines 170+ `[ServiceContract]` interfaces (1472 contract-attribute occurrences
   across 173 files) `[CODE]`. They are implemented server-side in `ClockWorkServer.Common.Services.Impl`
   (`<X>ServiceManager` classes) and consumed client-side via 377 generated proxy files in
   `ClockWorkServer.Client.Services` (`<X>ClientBaseProxy`/`<X>ReusableClientProxy`), obtained through
   `ClockWorkServer.Client.ServiceFactory.ClientServiceFactory.GetClientInstance<T>()` `[CODE]`.
   Real WinForms `Form` classes exist (`ClockWorkAPI\ClockWorkLoginDialog`, `DynamicScreens\ScreenEditor`) plus
   WCF duplex callbacks (`ClockWorkServer.Client.CallbackContracts\MessagingCallback`, posting
   login/logout/IM/attachment events back onto a captured `SynchronizationContext` — the classic
   marshal-onto-the-UI-thread pattern) `[CODE]`. **But the literal `.exe` shell project for this desktop
   client was not found anywhere in the 255-folder decompile** — it is built from `ClockWorkAPI` +
   `DynamicScreens` + `AutoComboBox` + the `ClockWorkServer.Client.*` proxy stack, but whatever project
   produces the actual executable either wasn't included in this decompilation or doesn't exist as a
   separate top-level folder. `[NEEDS-HUMAN]`: confirm with staff whether a desktop client is actually
   installed/used today, or whether it's legacy and the web portal has fully replaced it.
2. **`ClockWorkController` is NOT the desktop client** (the plan's own hint pointed here). It has no `Main`,
   no WinForms, no reference to `DynamicScreens`/`Common.Display`/`Common.IDisplay`. It's server/web-side
   business logic consumed in-process by `ClockWorkWeb`. `[CODE]`
3. **`ClockWorkWebAPI` and `ClockWorkWebAPIWeb` contain NO REST API** despite the name. A repo-wide grep for
   `ApiController`, `[Route(`, `[HttpGet]`, `[HttpPost]` found zero application-defined hits (only framework
   and Telerik internals). `ClockWorkWebAPI` is a second, older static-helper business layer parallel to
   `ClockWorkController` (with a `ClockWorkAPIReplacement/` in-progress rewrite subfolder); `ClockWorkWebAPIWeb`
   is legacy WebForms-era shared UI plumbing. **"WebAPI" in these folder names is historical, not architectural.** `[CODE]`
4. **The web app (`ClockWorkWeb`) does not use WCF at all for its own operation.** It's a hybrid ASP.NET
   MVC + legacy-WebForms app (`MvcApplication`/OWIN `Startup`, but also referencing `Telerik.Web.UI`/
   `AjaxControlToolkit`/`skmValidators`) that calls `ClockWorkController`/`Databases`/`Common.DAO.Impl`
   **directly, in-process** — it never references `ClockWorkServer.Client.Services` or `...ServiceFactory`.
   So the "WCF server" business logic and the web app are co-located in one deployment; only the WinForms
   desktop client is a genuine *remote* WCF caller. `[CODE]`
5. **There is no literal `ServiceHost`/`.svc`/`system.serviceModel` config anywhere in the decompile.** The
   closest thing to a WCF host entry point is `ClockWorkServer.Core.Impl\ServerExecutingContext`, an
   `ApplicationContext` that bootstraps on `HostingEnvironment.ApplicationPhysicalPath` — i.e. it runs
   *inside* an IIS/ASP.NET process. The exact activation mechanism (IIS WCF activation vs. something else)
   could not be confirmed from source. `[CODE]`/`[NEEDS-HUMAN]`
6. **There are actually three client-connection modes, not two.** The real switch point is
   `ClientServiceFactory.GetClientInstance<T>`, gated by the cache flag `ClientCache.IsClockWorkServerEnable`
   (key `"cClockWorkServerEnabled"`): (a) **WCF "through-server"** — `Common.ClientManager.Core` (confirmed
   WinForms-specific via its `UI/ClientManager/WinForms/...` subtree); (b) **local/direct** — falls back to
   `Activator.CreateInstance`-ing the server's own `<X>ServiceManager` class in-process, bypassing the network
   entirely (partially implemented in `Common.Local.ClientManager.Core`); (c) **REST** — implemented wholesale
   in `Common.Rest.ClientManager.Core` (143 files mirroring nearly the whole domain surface), presumably for a
   web/API/mobile consumer not otherwise identified in this decompile. `[CODE]`
7. **Background job engine is Hangfire-based, confirmed, living entirely in `Common.Core.Jobs`** (out of the
   ClockWork-core-26 scope): `RecurringJob.AddOrUpdate`/`RemoveIfExists` with cron strings from
   `JobSchedule.ToCron()`; concrete jobs under `ExecutingJobs/` include `ClockWorkServerBatchDataSyncJob`,
   `ClockWorkServerCertificateJob`, `ClockWorkServerDataSyncMoveDataIntoClockWork`, `ClockWorkServerDbMaintenanceJob`,
   `ClockWorkServerEmailReminderJob`, `ClockWorkServerRunReportJob`, `ClockWorkServerTminsJob`. `[CODE]`
   The Hangfire dashboard/storage bootstrap call (`UseSqlServerStorage`, `BackgroundJobServer`) was **not
   located** anywhere in the grepped first-party code — flagged as a gap for the M20 deep dive. `[NEEDS-HUMAN]`
8. **The generic `ClockWorkServerJob` system and Hangfire are two different schedulers.**
   `ClockWorkServerJobServiceManager` (WCF-exposed CRUD/enable/run-now surface, with a plugin-style job-type
   registry via `[ClockWorkServerJobExecutingAttribute]`) delegates to Hangfire for execution. Separately,
   `ServerExecutingContext` runs its own lightweight `System.Timers.Timer`-based scheduler for exactly two
   tasks (`ExpiredSessionsTimer`, `AppointmentsReminderTimer`) — a third, simpler mechanism. `[CODE]`
9. **Three distinct mechanisms for "talk to the university's other systems" exist at the code level — but
   M19's Phase 2 deep dive found all three are dead or have no confirmed caller.** `FlatFileDataSync` (CSV
   → `CUSTOM_*` tables via OLEDB), `UnivDataAccess` (generic ad-hoc OLEDB query facade — its DAO defaults
   to Clockwork's *own* database when no cache-populated connection exists, and nothing in the decompile
   ever populates that cache slot), and `ClockWorkBridge` (WCF over a local named pipe to a separate
   `DataSyncBridge.svc` process) all have zero confirmed callers. **The actual live SIS connectivity runs
   entirely through the Reports engine (M18)**: a staff-configured report (SQL-against-external-DB steps,
   Oracle steps, or flat-file-to-staging-table import) produces a result table that
   `DataSyncManager`/`DataSyncCourseManager` parses and diffs against Clockwork's own tables — see
   `modules/M19-data-sync-integration.md` for the full mechanism. `[CODE]`
10. **No ORM anywhere.** Despite `EntityFramework`/`EntityFramework.SqlServer` existing as vendored third-party
    folders, zero first-party classes derive from `DbContext`. Even the ASP.NET Identity user store
    (`ClockWorkUserStore`) is hand-built over the app's own DAO layer, not EF's `IdentityDbContext`. Data
    access is raw ADO.NET (dominant) plus named stored procedures (secondary) through a single chokepoint,
    `Databases.DatabaseLayer`/`DatabaseLayerFactory`. `[CODE]` See §5 and `db-objects-referenced.md`.

---

## 2. First-party assembly classification

### 2.1 Core (ClockWork* + shared business/WinForms libraries) — 26 folders

| Folder | Layer | Files | Namespace root | Purpose | First-party refs |
|---|---|---|---|---|---|
| ClockWorkAPI | Staff desktop client (WinForms) + business logic | 155 | `ClockWorkAPI` | [CODE] Legacy "business API": static DB-backed domain helpers (`Accommodation`, `Staff`) mixed with real WinForms UI (`ClockWorkLoginDialog : Form`, `ItemEdit`) on DevComponents.DotNetBar. WCF client of `ClockWorkServer.Client.Services`. | AutoComboBox, ClockWorkServer.Client.Services, ClockWorkServer.Contracts, Common.Public, DynamicScreens, EmailClassLibrary, EncryptionClassLibrary, UnivOleDb |
| ClockWorkController | Business/domain logic (web-side) | 16 | `ClockWorkController` | [CODE] Static helpers (`Appointment`, `Accommodation`, `Student`, `ServiceProvider`, `Course`, `Instructor`, `Person`, `Email`, `Test`) querying the DB directly; consumed in-process by `ClockWorkWeb`. Not a desktop client. | ClockWorkServer.Contracts, ClockWorkWebAPIWeb, ClockWorkWebAPI, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Public, Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Databases, EncryptionClassLibrary |
| ClockWorkLogger | Infrastructure/utility | 6 | `ClockWorkLogger` | [CODE] Static wrapper (`CWLogger`) around vendored NLog; used everywhere. | — (NLog only) |
| ClockWorkModules | Data access (obsolete) | 2 | `ClockWorkModules` | [CODE] One class, `[Obsolete("Use Databases.DatabaseLayerFactory instead")]`. | Databases, EncryptionClassLibrary |
| ClockWorkServer.Client.CallbackContracts | WCF client-side plumbing | 6 | `TechnoPro.ClockWorkServer.Client.CallbackContracts` | [CODE] Duplex WCF callbacks (`MessagingCallback : IMessagingCallback`) — server push of login/logout/IM/attachment events to a connected desktop client. | ClockWorkServer.Contracts |
| ClockWorkServer.Client.Configuration | WCF client-side plumbing | 4 | `TechnoPro.ClockWorkServer.Client.Configuration` | [CODE] `WCFClientConfig(Manager)` — which endpoint/binding/server address the client uses. | Common.ClientManager.Core, Common.ClientManager.ICore, Common.Core, Common.ICore, Common.Public, Common.Win32 |
| ClockWorkServer.Client.Messaging.Core | WCF client-side plumbing | 11 | `TechnoPro.ClockWorkServer.Client.Messaging.Core` | [CODE] Client-side staff-to-staff IM engine (`MessagingManager`) on top of the duplex callbacks. | ClockWorkServer.Client.CallbackContracts, ClockWorkServer.Client.Services, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.Unity |
| ClockWorkServer.Client.ServiceFactory | WCF client-side plumbing | 2 | `TechnoPro.ClockWorkServer.Client.ServiceFactory` | [CODE] `ClientServiceFactory.GetClientInstance<T>()` — generic WCF (or Azure/MSMQ) proxy locator; the client/local/REST switch point (§1.6). | ClockWorkLogger, ClockWorkServer.Client.Services, Common.Public, Common.Unity |
| ClockWorkServer.Client.Services | WCF client-side plumbing | 377 | `TechnoPro.ClockWorkServer.Client.Services` | [CODE] One `<X>ClientBaseProxy`/`<X>ReusableClientProxy` pair per service interface; `Pool/` manages pooled WCF channels. | ClockWorkLogger, ClockWorkServer.Client.CallbackContracts, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.Public, Common.Unity, Common.WCF, Common.Win32, Common.WinServices, WCFExtrasPlus |
| ClockWorkServer.Common.Services.Impl | WCF service host/core | 166 | `TechnoPro.ClockWorkServer.Common.Services.Impl` | [CODE] Server-side `<X>ServiceManager` implementations of the contracts, each delegating to a `Common.Core.*`/`Common.ICore` domain manager. | ClockWorkLogger, ClockWorkServer.Contracts, ClockWorkServer.Core.Impl, Common.Core.AuthenticationAuthorization, Common.Core.AuthenticationCAS, Common.Core.ClockWorkAudit, Common.Core.Jobs, Common.Core.Ldap, Common.Core.Mappers, Common.Core.SpireDoc, Common.Core.UnivDataAccess, Common.Core, Common.DataStructure, Common.ICore, Common.Public, Common.TextFormat, Common.Unity, Common.Win32 |
| ClockWorkServer.Contracts | WCF service contracts/DTOs | 3226 | `TechnoPro` | [CODE] 170+ `[ServiceContract]` interfaces + ~2995 DTO files (one subfolder/domain) + WCF Faults. The client↔server contract boundary. | Common.DataStructure, Common.Public, Common.WCF, WCFExtrasPlus |
| ClockWorkServer.Core | WCF service host/core — empty shell | 1 | `ClockWorkServer.Core` | [CODE] Only `AssemblyInfo.cs` in this decompile. | — |
| ClockWorkServer.Core.Impl | WCF service host/core | 5 | `TechnoPro.ClockWorkServer.Core.Impl` | [CODE] `ServerExecutingContext : ApplicationContext` — IIS-hosted server process bootstrap, session-expiry/reminder timers, licensing, binding resolution. No `.svc`/`ServiceHost` found. | ClockWorkLogger, Common.Configuration, Common.Core, Common.ICore, Common.Public, Common.Unity, Common.Win32, Databases |
| ClockWorkWeb | Web UI (hybrid MVC + legacy WebForms) | 394 | `ClockWorkWeb` (code under `TechnoPro.ClockWorkWeb`) | [CODE] Main staff + student web portal. `MvcApplication`/OWIN `Startup` (ASP.NET Identity, `CLOCKWORK5_WEB` cookie). Calls DB/business logic in-process. | ClockWorkController, ClockWorkLogger, ClockWorkServer.Contracts, ClockWorkWebAPIWeb, ClockWorkWebAPI, Common.ClientManager.ClientCaching, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Compression, Common.Configuration, Common.Core, Common.DAO.Impl, Common.DataStructure, Common.ICore, Common.Public, Common.TextFormat, Common.UI.ClientManager.Web.Auth, Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Common.UI.Web.AccommodationsRequest, Common.UI.Web.ClockWork, Common.UI.Web.Entity, Common.UI.Web.Mappers, Common.UI.Web.Veterans, Common.UI.Web, Common.Unity, Databases, EncryptionClassLibrary, skmValidators |
| ClockWorkWebAPI | Business/domain logic (not REST, see §1.3) | 125 | `ClockWorkWebAPI` | [CODE] Second static-helper layer parallel to `ClockWorkController`, plus an in-progress `ClockWorkAPIReplacement/` rewrite. | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Configuration, Common.Core, Common.ICore, Common.Public, Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Common.UI.Web.Entity, Databases, EncryptionClassLibrary, UnivOleDb |
| ClockWorkWebAPIWeb | Web UI support (legacy WebForms helpers) | 28 | `ClockWorkWebAPIWeb` | [CODE] `ClockWorkWebPage`/`ClockWorkMasterPage`, `DynamicControl`/`DynamicScreenLayout` (renders DynamicScreens-style forms as web controls). | ClockWorkLogger, ClockWorkWebAPI, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Configuration, Common.Core, Common.ICore, Common.Public, Common.UI.Web.ClockWork, Databases, EncryptionClassLibrary, skmValidators |
| Databases | Data access (central chokepoint) | 12 | `Databases` | [CODE] `DatabaseLayer`/`DatabaseLayerFactory` — the single ADO.NET access point used throughout the app. | ClockWorkLogger, Common.Configuration, Common.Win32, EncryptionClassLibrary |
| DynamicScreens | Staff desktop client (WinForms) | 144 | `DynamicScreens` | [CODE] WinForms dynamic-screen designer/engine: `ScreenEditor : Form`, `AdminTools/*Editor`. | AutoComboBox, ClockWorkLogger, ClockWorkServer.Contracts, Common.Public, Common.Win32, EncryptionClassLibrary, UnivOleDb |
| ReportFunctions | Reports engine (WinForms) | 92 | `ReportFunctions` | [CODE] Staff reporting tool (`BatchEmailDialog : Form`), emails via EmailClassLibrary, formats via DynamicScreens. | AutoComboBox, ClockWorkAPI, ClockWorkLogger, ClockWorkServer.Contracts, Common.Core.Mappers, Common.Core, Common.DAO.Impl, Common.DataFileIO.cs, Common.ICore, Common.Public, Common.Win32, Databases, DynamicScreens, EmailClassLibrary, EncryptionClassLibrary, UnivOleDb |
| EmailClassLibrary | Document/email generation | 13 | `EmailClassLibrary` | [CODE] `EmailOut`/`EmailTemplate`/`SmtpSettings`, legacy MAPI interop, `MeetingRequest`. | — |
| EncryptionClassLibrary | Infrastructure (encryption) | 22 | `EncryptionClassLibrary` | [CODE] `IEncryption`/`EncryptionFactory` over AES/TripleDES/DPAPI; `BatchEncryptor`/`BatchDecryptor` for bulk column encryption. | — |
| ImportExportClassLibrary | Document/data import-export | 60 | `ImportExportClassLibrary` | [CODE] `CsvParser`, `FtpClient`; itextsharp/Spire.Doc/Spire.XLS/SharpZipLib-backed bulk student-data import and document export. | AutoComboBox, ClockWorkAPI, ClockWorkServer.Contracts, Common.Core, Common.ICore, Common.Public, Common.TextFormat, EmailClassLibrary, EncryptionClassLibrary, UnivOleDb |
| UnivOleDb | Data access (low-level) | 39 | `UnivOleDb22` (csproj mismatch vs. folder name) | [CODE] OLE DB/ADO.NET wrapper (`UnivConnection`, `UnivCommand`...) used by the WinForms-side tools. | Common.ClientManager.Core, Common.ClientManager.ICore, Common.Public |
| AutoComboBox | WinForms UI control library | 293 | `AutoComboBox` | [CODE] Shared custom WinForms controls (auto-completing combo boxes) used by every WinForms project. | ClockWorkServer.Contracts, Common.Compression, Common.Public, Common.Win32, EncryptionClassLibrary, UnivOleDb |
| WCFExtras | Third-party wrapper (vendored, treated first-party) | 32 | `WCFExtras` | [CODE] Open-source "wcfExtras" SOAP-header/WSDL-doc helper library, vendored. | — |
| WCFExtrasPlus | Third-party wrapper (vendored) | 33 | `WCFExtrasPlus` | [CODE] Extended fork of WCFExtras; the variant actually referenced by `ClockWorkServer.Contracts`/`Client.Services`. | — |
| skmValidators | Third-party wrapper (vendored) | 4 | `skmValidators` | [CODE] Vendored ASP.NET checkbox validator controls, used by `ClockWorkWeb`/`ClockWorkWebAPIWeb`. | — |

### 2.2 Business/domain core — `Common.Core` + `Common.Core.*` — 20 folders

| Folder | Layer | Files | Namespace root | Purpose | First-party refs |
|---|---|---|---|---|---|
| Common.Core | Business/domain logic (core) | 356 | `Common.Core` | [CODE] ~75 `XxxManager : IXxxManager, IOperationContext` business-area subfolders (Appointments, Cases, StudentAccommodationRequests, Notetaking, AlternativeFormat, Intake, Workflows, Surveys, Veteran/Vets, Tutoring, CustomForms, DynamicForms, Settings, UserAccount, etc.) — the core case-management business logic. | ClockWorkLogger, Common.Barcode, Common.Converter, Common.Core.ApplicationSyncFactories, Common.Core.GoogleBooks, Common.Core.Ldap, Common.Core.Mappers, Common.DAO.AutoTestBooking, Common.DAO.Entity, Common.DAO.FileSign.Impl, Common.DAO.Impl, Common.DAO.MailBeeEmail, Common.DAO.Reports.Impl, Common.DAO, Common.DataFileIO.cs, Common.DataStructure, Common.Graphics, Common.ICore, Common.Public, Common.Security, Common.TextFormat, Common.Unity, Common.Web, Common.Win32, Common.WinServices, Common.Xml, Databases, EncryptionClassLibrary |
| Common.Core.ApplicationSyncFactories | Integration — calendar sync dispatch | 2 | `TechnoPro.Common.Core.ApplicationSyncFactories` | [CODE] `ApplicationSyncFactory.GetSyncFactory` switches `eApplicationSyncProviderName` (Exchange/GoogleCalendar) via reflection. Bug: misspelled enum value `MicrosofExchange` and any non-GoogleCalendar case both fall through to Exchange. | Common.ICore, Common.Public |
| Common.Core.AuthenticationADFS | Auth integration (SSO — SAML2) | 2 | `TechnoPro.Common.Core.AuthenticationADFS` | [CODE] `ADFS2AuthManager` — SAML2 token validation + Artifact Binding resolution via `Common.Security.Saml`. | ClockWorkLogger, Common.ICore, Common.Public, Common.Security.Saml |
| Common.Core.AuthenticationAuthorization | Auth/authz orchestration | 2 | `TechnoPro.Common.Core.AuthenticationAuthorization` | [CODE] `ClockWorkAuthenticationManager` — SSO orchestrator supporting native/Ldap/ActiveDirectory/CAS/Shibboleth/Portal(hash)/PortalGuard/Adfs (several implemented inline, not in a dedicated folder); resolves external identity to internal Student/Staff/Instructor record. | ClockWorkLogger, Common.Core.AuthenticationADFS, Common.Core.AuthenticationCAS, Common.Core.Ldap, Common.Core, Common.ICore, Common.Public, Common.Security.Saml, Common.Security, Common.Unity |
| Common.Core.AuthenticationCAS | Auth integration (SSO — CAS) | 2 | `TechnoPro.Common.Core.AuthenticationCAS` | [CODE] `CASAuthManager` — hand-rolled CAS 2.0 `serviceValidate` XML ticket validation. | ClockWorkLogger, Common.Core, Common.ICore, Common.Public |
| Common.Core.Azure | Infra — Azure Blob integration | 5 | `TechnoPro.Common.Core.Azure` | [CODE] `AzureStorageManager`/`AzureFilesStorageManager` wrap `CloudBlockBlob`; token-based (SAS) credentials. | ClockWorkServer.Contracts, Common.ClientManager.ICore, Common.ICore, Common.Public, Common.Security, Common.Unity |
| Common.Core.ClockWorkAudit | System self-diagnostics (NOT user audit) | 14 | `TechnoPro.Common.Core.ClockWorkAudit` | [CODE] `ClockWorkAuditManager` reflection-dispatches per `eClockWorkAuditType` to config/health-check handlers (SMTP, login/SSO, self-reg button, data-sync reports, DB, daily-job config). | Common.Core.Jobs, Common.Core.SpireDoc, Common.Core, Common.DAO.Impl, Common.DAO, Common.ICore, Common.Public |
| Common.Core.ClockWorkBridge | Data sync — WCF bridge to university data | 2 | `TechnoPro.Common.Core.ClockWorkBridge.DataSyncBridge` | [CODE] WCF client over a *local named pipe* (`net.pipe://localhost/ClockWorkBridge/DataSyncBridge.svc`) to a separate on-box process; `MoveLookupDataIntoClockWork` (import direction). | ClockWorkServer.Client.Services, Common.ICore, Common.WCF |
| Common.Core.Exchange | Calendar sync — Exchange | 4 | `TechnoPro.Common.Core.Exchange` | [CODE] `ExchangeSyncFactory : IApplicationSyncFactory` shim; actual EWS calls live in `Common.DAO.Exchange.Impl`. | ClockWorkLogger, Common.Core, Common.DAO.Exchange.Impl, Common.DAO, Common.ICore, Common.Public, Common.Unity |
| Common.Core.FlatFileDataSync | Data sync — flat file (CSV), OLEDB | 6 | `TechnoPro.Common.Core.FlatFileDataSync` | [CODE] `FlatFileSyncUtility` — CSV → `CUSTOM_courses`/`CUSTOM_data` tables via `UnivDataAdapter`; optional per-column encryption. Import direction. | ClockWorkLogger, EncryptionClassLibrary, UnivOleDb |
| Common.Core.Ftp | Infra — SFTP integration | 2 | `TechnoPro.Common.Core.Ftp` | [CODE] `FtpManager` — despite the name, always wires up SFTP (`SFtpClientDAO`), never plain FTP. | Common.DAO.SFTP.Client, Common.DAO, Common.ICore, Common.Public |
| Common.Core.GoogleBooks | Integration — Google Books lookup | 5 | `TechnoPro.Common.Core.GoogleBooks` | [CODE] `GoogleBookSearchProvider` — maps Google Books results to internal `BookSearchResult`, supports Alt-Format textbook search. | ClockWorkLogger, Common.ICore, Common.Public, Common.Web |
| Common.Core.GoogleCalendar | Calendar sync — Google | 4 | `TechnoPro.Common.Core.GoogleCalendar` | [CODE] Mirrors Exchange: `GoogleCalendarSyncFactory` shim; API calls in `Common.DAO.GoogleCalendar.Impl`. | Common.Core, Common.DAO.GoogleCalendar.Impl, Common.DAO, Common.ICore, Common.Public, Common.Unity |
| Common.Core.Jobs | Job scheduling — Hangfire | 10 | `TechnoPro.Common.Core.Jobs` | [CODE] `ClockWorkServerJobManager` — `RecurringJob.AddOrUpdate/RemoveIfExists`; `ExecutingJobs/` holds 7 concrete jobs (data sync, DB maintenance, email reminder, report run, certificate, "Tmins"). | ClockWorkLogger, Common.Core, Common.DAO.Impl, Common.DAO, Common.ICore, Common.Public, Common.Text, Common.Win32 |
| Common.Core.Ldap | Auth integration (LDAP/AD) | 3 | `TechnoPro.Common.Core.Ldap` | [CODE] Built on BCL `System.DirectoryServices.Protocols` (generic LDAPv3) + `System.DirectoryServices` (classic AD bind) — **not** Novell's library. `LdapManager.IsAuthenticatedDoubleBinding` (service-account bind-then-rebind-as-user). | ClockWorkLogger, Common.ICore, Common.Public |
| Common.Core.Mappers | Entity⇄DTO mapping (WCF boundary) | 560 | `TechnoPro.Common.Core.Mappers` | [CODE] AutoMapper-based; mirrors `Common.Core`'s domain folders, one `XxxMapper` per entity. The client/server serialization boundary. | ClockWorkServer.Contracts, Common.DataStructure, Common.Public, Common.TextFormat, Common.Win32 |
| Common.Core.SpireDoc | Document generation — mail merge orchestration | 4 | `TechnoPro.Common.Core.SpireDoc` | [CODE] `MailMergingDocManager`/`AccommodationBatchLetterEmailsManager` orchestrate letter generation; delegates rendering to `Common.DAO.SpireDoc.Impl`. | ClockWorkLogger, Common.Core, Common.DAO.Impl, Common.DAO.SpireDoc.Impl, Common.DAO, Common.ICore, Common.Public |
| Common.Core.UnivDataAccess | Data sync — generic university DB access | 2 | `TechnoPro.Common.Core.UnivDataAccess` | [CODE] `UnivDataAccessManager` — generic caller-supplied-SQL OLEDB facade; direction depends on caller. | Common.DAO.UnivDataAccess.Impl, Common.ICore, Common.Public, Common.Unity, UnivOleDb |
| Common.Core.Updates | Update/patch deployment engine | 14 | `TechnoPro.Common.Core.Updates` | [CODE] `ExecuteUpdateManager` with per-tier `IUpdateExecuter`s (server, desktop client, web, DB); packages/logs from Azure Blob; IIS app-pool mgmt via `Common.Core.Web.Deploy`. | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Compression, Common.Configuration, Common.Core.Azure, Common.Core.Web.Deploy, Common.Core, Common.DAO.FileSign.Impl, Common.DAO.Impl, Common.DAO, Common.ICore, Common.Public, Common.Web.Deploy, Common.Win32, Common.WinServices, Databases |
| Common.Core.Web.Deploy | Infra — IIS deployment management | 2 | `TechnoPro.Common.Core.Web.Deploy` | [CODE] `ApplicationPoolManager` wraps `Microsoft.Web.Administration`/`appcmd.exe` fallback. | Common.ICore, Common.Public, Common.Win32 |

### 2.3 Data access — `Common.DAO` + `Common.DAO.*` — 19 folders

| Folder | Layer | Files | Namespace root | Purpose | First-party refs |
|---|---|---|---|---|---|
| Common.DAO | Data access — interface layer | 209 | `TechnoPro.Common` | [CODE] ~200 `IxxxDAO` interfaces, the central contract for the DAO layer. Pure interfaces, no data access. | Common.DAO.Entity, Common.DataStructure, Common.Public |
| Common.DAO.AutoTestBooking | Data access — auto test/exam booking engine | 6 | `TechnoPro.Common.DAO.AutoTestBooking` | [CODE] Conflict/capacity engine: same-day test checks, room availability, extra-time/break-time calc. Legacy `Booker.cs` (2000+ lines) + deprecated variants. | ClockWorkLogger, Common.DAO, Common.Public, Databases |
| Common.DAO.Azure | Data access — interface (Azure Blob) | 2 | `TechnoPro.Common.DAO.Azure.Storage` | [CODE] `IAzureStorageDAO` — odd-one-out with its own dedicated interface project (not folded into Common.DAO). | Common.Public |
| Common.DAO.Azure.Impl | Data access — Azure Blob impl | 2 | `TechnoPro.Common.DAO.Azure.Impl` | [CODE] `AzureStorageDAO` — container-SAS blob download/list/append. | Common.DAO.Azure, Common.Public |
| Common.DAO.Entity | Data access — shared entity/enum defs | 4 | `TechnoPro.Common.DAO.Entity` | [CODE] Small POCO/enum library (e.g. `eExternalQueryDatabaseType`) consumed by the DAO layer; no data access itself. | — |
| Common.DAO.Exchange.Impl | Data access — Exchange calendar sync impl | 9 | `TechnoPro.Common.DAO.Exchange.Impl` | [CODE] Wraps EWS: `LoadAppointments`, `LoadAppointmentChanges`, `ResetSyncState`. | ClockWorkLogger, Common.DAO, Common.DAO.Impl, Common.Public |
| Common.DAO.FileSign.Impl | Data access / document security — PGP sign+encrypt | 7 | `TechnoPro.Common.DAO.FileSign.Impl` | [CODE] Full PGP encrypt+sign/decrypt+verify via BouncyCastle; has a **hardcoded PGP keypair + passphrase literal** in source. Defines its own `IFileSignDAO` (not via Common.DAO). | BouncyCastle.Crypto (3rd-party), Common.Win32 |
| Common.DAO.GoogleCalendar.Impl | Data access — Google Calendar v3 impl | 13 | `TechnoPro.Common.DAO.GoogleCalendar.Impl` | [CODE] `GoogleCalendarV3AppointmentDAO`, mirrors the Exchange impl's method surface. | AutoMapper (3rd-party), ClockWorkLogger, Common.DAO, Common.Public |
| Common.DAO.Helper | Data access — shared reader-mapping utility | 2 | `TechnoPro.Common.DAO.Helper` | [CODE] Extension methods on `DatabaseLayer` for generic reader→object/list mapping. | Databases |
| Common.DAO.Impl | Data access — main concrete implementation | 382 | `TechnoPro` | [CODE] ~380 `XxxDAO : IXxxDAO` classes covering nearly every business area. See §5 for SQL access pattern. | ClockWorkLogger, Common.Converter, Common.DAO, Common.DAO.Entity, Common.DAO.Helper, Common.DataStructure, Common.Public, Common.Security, Common.Unity, Common.Win32, Databases, EncryptionClassLibrary |
| Common.DAO.MailBeeEmail | Document/email generation impl — SMTP send | 3 | `TechnoPro.Common.DAO.MailBeeEmail` | [CODE] `EmailDAO` wraps MailBee.NET — outbound transport for reminders/letters/report notifications. | ClockWorkLogger, Common.DAO, Common.DAO.Impl, Common.Public, Common.TextFormat, Databases, EncryptionClassLibrary, MailBee.NET (3rd-party) |
| Common.DAO.MergedDocumentPdf | Document generation — PDF mail-merge | 2 | `TechnoPro.Common.DAO.MergedDocumentPdf` | [CODE] `PdfMergedDocument : IMergedDocument` on Aspose.PDF. | ClockWorkLogger, Common.DAO, Common.Public |
| Common.DAO.MergedDocumentText | Document generation — text mail-merge | 2 | `TechnoPro.Common.DAO.MergedDocumentText` | [CODE] `TextMergedDocument : IMergedDocument` on Aspose.Words. | ClockWorkLogger, Common.DAO, Common.Public |
| Common.DAO.MergedDocumentWord | Document generation — Word mail-merge | 2 | `TechnoPro.Common.DAO.MergedDocumentWord` | [CODE] `WordMergedDocument : IMergedDocument` on Aspose.Words. | ClockWorkLogger, Common.DAO, Common.Public |
| Common.DAO.Reports.Impl | Data access — custom reporting engine | 40 | `TechnoPro.Common.DAO.Reports.Impl` | [CODE] `ReportDAO` — ad-hoc SQL against ClockWork **or an arbitrary external DB** (SQL Server/OLEDB/ODBC per `eExternalQueryDatabaseType`); `TryToCompileCSharp` for the "Execute C#" step. | ClockWorkLogger, Common.Compression, Common.DAO, Common.DAO.Entity, Common.DataFileIO.cs, Common.DynamicCompiler, Common.Public, Common.TextFormat, Databases, EncryptionClassLibrary |
| Common.DAO.SFTP.Client | Data access — SFTP transfer impl | 2 | `TechnoPro.Common.DAO.SFTP.Client` | [CODE] `SFtpClientDAO` wraps Renci.SshNet. | ClockWorkLogger, Common.DAO, Common.Public, Renci.SshNet (3rd-party) |
| Common.DAO.Snapshot | Data access — config/data export (SQL-script gen) | 3 | `TechnoPro.Common.DAO.Snapshot` | [CODE] **Not** a per-record audit trail. `SnapshotDAO.GenerateSqlQueries` produces literal `INSERT` scripts (re-encrypting sensitive columns) to clone selected config/reference data onto another ClockWork DB instance. | Common.DAO, Common.Public, Databases, EncryptionClassLibrary |
| Common.DAO.SpireDoc.Impl | Document generation — Word/Excel mail-merge (Spire) | 3 | `TechnoPro.Common.DAO.SpireDoc.Impl` | [CODE] Second, separate mail-merge track on Spire.Doc/XLS (vs. the Aspose-based MergedDocument* track). | ClockWorkLogger, Common.DAO, Common.DAO.Entity, Common.DAO.Impl, Common.Graphics, Common.Public, Common.TextFormat, Spire.Doc/License/XLS (3rd-party) |
| Common.DAO.UnivDataAccess.Impl | Data access — generic university DB (OLEDB) | 2 | `TechnoPro.Common.DAO.UnivDataAccess.Impl` | [CODE] `UnivDataAccessDAO` — caller-supplied-SQL facade over `UnivOleDb`. | ClockWorkLogger, Common.DAO, Common.Public, Databases, UnivOleDb |

**SQL access pattern** (the key Phase-4 input, detailed in §5 below and `db-objects-referenced.md`): dominant
raw ADO.NET with inline SQL through `Databases.DatabaseLayer`; secondary named stored procedures
(`sp_<Area>_<Verb>` convention, ~20 files); **no ORM usage anywhere**.

### 2.4 Presentation, entities, reports — `Common.UI.*`, `Common.Display`/`IDisplay`, `Common.Public`, `Common.Reports.*`, `Common.ICore`, `Common.Lookup`, `Common.Graphics` — 26 folders

| Folder | Layer | Files | Namespace root | Purpose | First-party refs |
|---|---|---|---|---|---|
| Common.ICore | Business/domain logic — interface layer | 249 | `TechnoPro.Common` | [CODE] The central interface repository for the `Common.Core` business-manager layer — `IxxxManager` per business area, mirroring `Common.DAO`'s role for the DAO layer. Referenced by nearly every WCF-service-impl and client-manager project. | Common.DataStructure, Common.Public, Common.Security.Saml, Common.Security, Common.Win32 |
| Common.UI.ClientManager.UnivAccessThroughServer | Client-server plumbing (web) | 3 | `TechnoPro.Common.UI.ClientManager.UnivAccessThroughServer` | [CODE] Proxies raw SQL against the university/SIS DB through the server's `IUnivDataAccess` WCF service, so web code never connects to it directly. | ClockWorkServer.Client.ServiceFactory, ClockWorkServer.Contracts |
| Common.UI.ClientManager.Web.Auth | Web auth/identity plumbing | 21 | `TechnoPro.Common.UI.ClientManager.Web.Auth` | [CODE] `ClockWorkUserStore`/`ApplicationUserManager` (ASP.NET Identity/OWIN), `SamlAuthWebClientManager`, permission/group helpers. | ClockWorkLogger, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Configuration, Common.Public, Common.Security.Saml, Common.UI.ClientManager.Web.Core, Common.UI.Web.Entity, Databases |
| Common.UI.ClientManager.Web.Core.Impl.Local | Client-server plumbing (web) — in-process impl | 31 | `Common.UI.ClientManager.Web.Core.Impl.Local` | [CODE] "Local" (non-WCF) implementations of the Web.Core interfaces for web-tier appointments/accommodations/notetaking/tutoring/mail-merge/upload/captcha/licensing. | ClockWorkLogger, ClockWorkServer.Client.ServiceFactory, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Configuration, Common.Core.Mappers, Common.Core, Common.DataStructure, Common.ICore, Common.Public, Common.TextFormat, Common.UI.ClientManager.Web.Auth, Common.UI.ClientManager.Web.Core, Common.UI.Web.Entity, Common.UI.Web.Mappers, Common.Unity, Common.Win32, Databases, EncryptionClassLibrary |
| Common.UI.ClientManager.Web.Core | Client-server plumbing (web) — interfaces | 28 | `TechnoPro.Common.UI.ClientManager.Web.Core` | [CODE] `IxxxWebClientManager` contracts that web UI code programs against. | ClockWorkServer.Contracts, Common.Public, Common.UI.Web.Entity |
| Common.UI.Web.AccommodationsRequest | Web UI controls — feature area | 9 | `TechnoPro.Common.UI.Web.AccommodationsRequest` | [CODE] Student self-registration/accommodation-request controls (course picker, request group). | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Public, Common.TextFormat, Common.UI.ClientManager.Web.Auth, Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Common.UI.Web.Entity |
| Common.UI.Web.Appointments | Web UI controls — feature area | 6 | `TechnoPro.Common.UI.Web.Appointments` | [CODE] Calendar/upcoming-appointments controls. | ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.UI.Web.ClockWork |
| Common.UI.Web.ClockWork | Web UI controls — shared toolkit | 16 | `TechnoPro.Common.UI.Web.ClockWork` | [CODE] General reusable WebForms controls (calendar, save/cancel bar, message box, grid, term chooser, upload). | Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Common.UI.Web.Entity |
| Common.UI.Web.DynamicControls | Web UI controls — dynamic-forms field level | 11 | `TechnoPro.Common.UI.Web.DynamicControls` | [CODE] `IDynamicWebControl` field renderers (checkbox/date/droplist/textbox/radio/file/label/panel). | ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore |
| Common.UI.Web.DynamicForms | Web UI controls — dynamic-forms composite | 2 | `TechnoPro.Common.UI.Web.DynamicForms.Controls` | [CODE] `CtrlPerStudentData` assembles DynamicControls into a full per-student form. | ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.DataStructure, Common.Public, Common.UI.Web.DynamicControls |
| Common.UI.Web.Entity | Web UI view-model layer | 91 | `TechnoPro.Common.UI.Web.Entity` | [CODE] Web-tier view-models/adapters by feature (auth, alt-format, test booking, course reg, dynamic forms, instructor, LDAP login, notetaking, veteran, etc.) consumed by ASPX pages. | ClockWorkServer.Contracts, Common.DataStructure, Common.Public |
| Common.UI.Web.Instructors | Web UI controls — feature area | 12 | `TechnoPro.Common.UI.Web.Instructors.Controls` | [CODE] Instructor-portal controls (course chooser, student-in-course list, test info/upload, accommodation letter, queue). No first-party refs. | — |
| Common.UI.Web.Interpreters | Web UI controls — empty stub | 1 | `Common.UI.Web.Interpreters` | [CODE] Only `AssemblyInfo.cs` — no classes. Likely scaffolding never built out (or retired). | — |
| Common.UI.Web.Mappers | Web UI mapping layer | 4 | `TechnoPro.Common.UI.Web.Mappers` | [CODE] AutoMapper profiles: `Common.Public` entities → `Common.UI.Web.Entity` view-models. | ClockWorkServer.Contracts, Common.Public, Common.UI.Web.Entity |
| Common.UI.Web.Notetaking | Web UI controls — feature area | 10 | `TechnoPro.Common.UI.Web.Notetaking.Controls` | [CODE] Notetaking-workflow controls (profile/confidentiality, course list, lecture-notes upload, potential-notetaker list). No first-party refs. | — |
| Common.UI.Web.Veterans | Web UI controls + workflow step model | 9 | `TechnoPro.Common.UI.Web.Veterans.Controls` | [CODE] Controls plus a step-based wizard model (`VetTaskStep`/`eVetTaskStepType`: ChooseTermDates→Register→SelectChapter→CompleteForm→Consent→CounselorReview→AdminReview). | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Public, Common.UI.ClientManager.Web.Core.Impl.Local, Common.UI.ClientManager.Web.Core, Common.UI.Web.ClockWork, Common.UI.Web.Entity, Common.UI.Web.Mappers |
| Common.UI.Web | Web UI view-model — thin legacy fragment | 2 | `TechnoPro.Common.UI.Web.NotetakingStudents.Entity` (mismatched name) | [CODE] One class, `DownloadedNoteWrapper` — a leftover notetaking-student UI fragment despite the generic project name. | ClockWorkServer.Contracts, Common.UI.Web.Entity |
| Common.Display | Display-string rendering — impl | 4 | `TechnoPro.Common.Display` | [CODE] `ClockWorkBaseDisplayString<T>` + concrete renderers (media content, inventory location) for list/detail views. | ClockWorkServer.Contracts, Common.IDisplay, Common.Public |
| Common.IDisplay | Display-string rendering — interface | 4 | `TechnoPro.Common.IDisplay` | [CODE] `IClockWorkDisplayString<T>`, `eDisplayFormatType {PlainText, Html}`. | — |
| Common.Graphics | Image utility helpers | 2 | `TechnoPro.Common.Graphics` | [CODE] Plain `System.Drawing` resize/thumbnail/JPEG-save extension methods. **Not** chart rendering. | — |
| Common.Public | Entities/domain model (core) | 1375 | `Common.Public` | [CODE] The central domain entity library: `TechnoPro/Common/Public/Entities` (1292 files, 93 subfolders — enumerated in `01-domain-inventory.md`) + `NewBooker/Entities/AutoTestBooking/Booker2` (30 files, a second-generation rewrite of the auto-test-booking algorithm, not a parallel domain model) + `Adapters`/`Exceptions`/`Interfaces`/`IoC`. Also hosts the reports-engine step-type enum `eFunctionType` (~160 members). | Common.DataStructure, Common.TextFormat, Common.Unity, Common.Win32, EncryptionClassLibrary |
| Common.Lookup | Third-party license constants | 2 | `TechnoPro.Common.Lookup` | [CODE] Hard-coded Aspose/MailBee/Spire license key constants. **Not** a dropdown/reference-data provider. | — |
| Common.Reports.Core | Reports engine — sandboxed service impls | 4 | `TechnoPro.Common.Reports.Core` | [CODE] Implements the restricted DB/encryption/web-settings API surface exposed into a running report's execution context. | Common.Core.UnivDataAccess, Common.ICore, Common.Public, Common.Reports.ICore, Common.Reports.Mappers, Common.Reports.Public, Databases, EncryptionClassLibrary |
| Common.Reports.ICore | Reports engine — interfaces | 4 | `TechnoPro.Common.Reports.ICore` | [CODE] Interfaces mirrored by Reports.Core. | Common.Reports.Public |
| Common.Reports.Mappers | Reports engine — RO↔domain mapping | 6 | `TechnoPro.Common.Reports.Mappers` | [CODE] AutoMapper "ROMapper" classes translating the reports "RO" model to/from domain/DAO objects. | Common.Public, Common.Reports.Public |
| Common.Reports.Public | Reports engine — public RO DTOs | 9 | `TechnoPro.Common.Reports.Public` | [CODE] Serializable "RO" (Report Object) DTOs/context interfaces. The step-type enum itself lives in `Common.Public`, not here. | — |

### 2.5 Infrastructure/utility — remaining `Common.*` — 36 folders

| Folder | Layer | Files | Namespace root | Purpose | First-party refs |
|---|---|---|---|---|---|
| Common.Barcode | Barcode generation (wraps BarcodeLib) | 2 | `TechnoPro.Common.Barcode` | [CODE] `ProductBarcodeAdapter` renders Code-39 for **inventory/equipment products**, not student ID cards. | ClockWorkLogger |
| Common.ClientManager.ClientCaching | Client-server communication/caching | 3 | `TechnoPro.Common.ClientManager.ClientCaching` | [CODE] `ClientCache` — process-wide session/cache object; holds the `IsClockWorkServerEnable` master switch (§1.6). | ClockWorkServer.Contracts, Common.Public, Common.Unity |
| Common.ClientManager.Core | Client-server communication/caching | 166 | `TechnoPro.Common` | [CODE] ~60 domain-subfolder `*ClientManager` classes — the WinForms desktop client's WCF "through-server" implementation layer. | ClockWorkServer.Client.ServiceFactory, ClockWorkServer.Client.Services, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.ClientManager.ICore, Common.ClientManager.Notifications, Common.Configuration, Common.Converter, Common.Core.Mappers, Common.Core, Common.DataStructure, Common.ICore, Common.Public, Common.Unity, Common.WCF, Common.Win32 |
| Common.ClientManager.ICore | Client-server communication/caching — interfaces | 161 | `TechnoPro.Common.ClientManager.ICore` | [CODE] `I*ClientManager` per domain; implemented 3 ways (WCF/REST/local — §1.6). | ClockWorkServer.Contracts, Common.DataStructure, Common.Public |
| Common.ClientManager.Notifications | Client-server communication/caching | 40 | `TechnoPro.Common.ClientManager.Notifications` | [CODE] Client push/callback managers (reminders, double-booking, media-job events, multi-access warnings) over the WCF duplex channel. | ClockWorkServer.Client.CallbackContracts, ClockWorkServer.Client.Messaging.Core, ClockWorkServer.Client.Services, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.Public, Common.Unity, Common.Win32 |
| Common.Compression | Infrastructure/utility | 4 | `TechnoPro.Common.Compression` | [CODE] `CompressDataAdapter` wraps SharpZipLib + Ionic.Zip + Lzma side-by-side (pluggable algorithm strategy, not redundant leftovers). | — |
| Common.Configuration | Infrastructure/utility | 4 | `TechnoPro.Common.Configuration` | [INFERRED] Custom App/Web.config section reader. | ClockWorkLogger |
| Common.Converter | Infrastructure/utility | 45 | `TechnoPro.Common.Converter` | [CODE] Serializer/factories for Alert-Trigger definitions and Custom-Form-Control definitions. | ClockWorkServer.Contracts, Common.DataStructure, Common.Public |
| Common.DataFileIO.cs | Infrastructure/utility (wraps Spire) | 14 | `TechnoPro.Common.DataFileIO.cs` | [CODE] `CsvStream`/`TabStream`/`ExcelUtility`/`DataTableUtility` — flat-file import/export. | — |
| Common.DataStructure | Infrastructure/utility | 28 | `TechnoPro.Common.DataStructure` | [CODE] Generic shared types: `ThreadSafeDictionary`, `Money`/`Currency`, `Chunk`, `Pair`, `Range`, `Tree`/`Forest`. | — |
| Common.DataTables | Infrastructure/utility | 6 | `TechnoPro.Common.DataTables` | [CODE] `TableJoiner`/`DataTableAdapter` — in-memory `DataTable` join/merge. | — |
| Common.DynamicCompiler | Infrastructure (runtime code execution) | 24 | `TechnoPro.Common.DynamicCompiler` | [CODE] `CSharpCodeProvider`-based (CodeDom, **not Roslyn**) runtime C# compilation for 4 scenarios: Dynamic Forms, Reports ("Execute C#"), Magnetic Card encoding, custom Authentication. | Common.DataStructure |
| Common.Local.ClientManager.Core | Client-server communication/caching — local mode | 2 | `TechnoPro.Common.Local.ClientManager.Core.AlternateFormat` | [CODE] `MediaContentLocalClientManager` — the local/direct mode example; only partially implemented (one method; rest `NotImplementedException`). | AutoMapper, ClockWorkServer.Contracts, Common.ClientManager.ICore, Common.ICore, Common.Public, Common.Unity |
| Common.MergedDocumentPdf | Document generation (wraps Aspose.PDF) | 2 | `TechnoPro.Common.MergedDocumentPdf` | [CODE] `PdfMergedDocument` — fills AcroForm fields from merge codes; near-duplicate of `Common.DAO.MergedDocumentPdf` (likely a legacy pre-refactor copy). | Common.Public |
| Common.MergedDocumentText | Document generation (wraps Aspose.Words) | 2 | `TechnoPro.Common.MergedDocumentText` | [INFERRED, same pattern] `TextMergedDocument`. | Common.Public |
| Common.MergedDocumentWord | Document generation (wraps Aspose.Words) | 2 | `TechnoPro.Common.MergedDocumentWord` | [INFERRED, same pattern] `WordMergedDocument`. | Common.Public |
| Common.OracleDatabase | Infra — Oracle data access (wraps ODP.NET) | 2 | `TechnoPro.Common.OracleDatabase` | [CODE] `OracleQuery.ExecuteQuery` — report "function execution" against an external Oracle-backed institutional data source. | ClockWorkLogger, Common.Public |
| Common.Pdf | Document generation (wraps Aspose.PDF) | 2 | `TechnoPro.Common.Pdf` | [CODE] `PdfFormUtility.ExtractUniqueCodes` — discovers mail-merge placeholder codes in an uploaded PDF template. | — |
| Common.Rest.ClientManager.Core | Client-server communication/caching — REST mode | 143 | `TechnoPro.Common.Rest.ClientManager.Core` | [CODE] HTTP/REST implementation of the `Common.ClientManager.ICore` interfaces — the third connection mode (§1.6). | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.ClientManager.ICore, Common.ClientManager.Notifications, Common.Converter, Common.Core.Mappers, Common.DataStructure, Common.Public, Common.Unity, Common.Web.Security |
| Common.Security | Security — password hashing | 11 | `TechnoPro.Common.Security.Hashing` | [CODE] `PasswordHashFactory` — MD5/SHA-256/HMAC-SHA1/PBKDF2-SHA1/ClockWorkDefault. Plain hashing, **not** SAML/SSO. | — |
| Common.Security.Saml | Security — SSO/federation (SAML2/WS-Trust) | 29 | `TechnoPro.Common.Security.Saml` | [CODE] Hand-rolled SAML2/WS-Trust/WS-Federation toolkit built entirely on BCL `System.IdentityModel`/`System.ServiceModel.Security` — no dedicated SSO NuGet package. Backs ADFS/CAS SSO. | ClockWorkLogger |
| Common.Text | Infrastructure/utility | 2 | `TechnoPro.Common.Text` | [CODE] One extension method: `{key}`-style placeholder substitution. | — |
| Common.TextFormat | Infrastructure (wraps Aspose.Words/HtmlAgilityPack) | 4 | `TechnoPro.Common.TextFormat.Adapters` | [INFERRED] HTML⇄plain-text conversion and text-comparison helpers. | — |
| Common.Threading | Infrastructure/utility | 3 | `TechnoPro.Common.Threading` | [INFERRED] `QueuedBackgroundWorker` — sequential background-work queue. | — |
| Common.Unity | Infra — DI/IoC (wraps Unity) | 19 | `TechnoPro.Common.Unity` | [CODE] `ObjectFactory` — app-wide IoC container entry point used pervasively. | ClockWorkLogger |
| Common.WCF | Infra — WCF hosting | 32 | `TechnoPro.Common.WCF` | [CODE] `ClockWorkServerBaseServiceHost`/`BindingHelper` + declarative service attributes (binding/size/timeout/streaming/anonymous). Backs the WCF "through-server" mode. | ClockWorkLogger, Common.WinServices |
| Common.Web.Deploy | Client auto-updater infra (wraps Microsoft.Web.Administration) | 2 | `TechnoPro.Common.Web.Deploy` | [CODE] `WebApplicationManager` — IIS app-pool start/configure, `appcmd.exe` fallback. | ClockWorkLogger, Common.Win32 |
| Common.Web.Deploy.ClientUpdater | Client auto-updater | 2 | `TechnoPro.Common.Web.Deploy.ClientUpdater` | [CODE] `WebClientUpdaterManager` — updates **ClockWorkWeb** (not the WinForms client): checks server, verifies signature, backs up, recycles app pool, swaps files. | ClockWorkLogger, ClockWorkServer.Contracts, Common.ClientManager.ClientCaching, Common.ClientManager.Core, Common.ClientManager.ICore, Common.Compression, Common.Core.Updates, Common.Core, Common.ICore, Common.Public, Common.Security, Common.Unity, Common.Win32 |
| Common.Web.Deploy.ClientUpdater3Service | Windows service host | 4 | `TechnoPro.Common.Web.Deploy.ClientUpdater3Service` | [CODE] `WebClient3UpdaterService` — daily timer (default 4am, jittered) running `WebClientUpdaterManager.Run()` for the "v3" ClockWorkWeb line. | ClockWorkLogger, Common.ClientManager.Core, Common.Web.Deploy.ClientUpdater, Common.WinServices |
| Common.Web.Deploy.ClientUpdaterService | Windows service host | 4 | `TechnoPro.Common.Web.Deploy.ClientUpdaterService` | [CODE] `WebUpdaterService` — same pattern, "classic" ClockWorkWeb line. | ClockWorkLogger, Common.ClientManager.Core, Common.Web.Deploy.ClientUpdater, Common.WinServices |
| Common.Web.Security | Security — web authorization policies | 36 | `TechnoPro.Common.Web.Security` | [CODE] Paired `*Requirement`/`*Handler` classes (e.g. `InventoryAdminRequirement`) for fine-grained REST-layer authorization. | Common.ICore, Common.Public, Common.Unity |
| Common.Web | Infrastructure (HTTP helper) | 3 | `Common.Web` | [CODE] `UrlAdapter`/`MyClient` — HEAD check, image download. | — |
| Common.WebServices | Infra — legacy SOAP client (wraps WSE3) | 2 | `TechnoPro.Common.WebServices.Helpers` | [CODE] `WsProxy.CallWebService` — dynamic proxy for classic ASMX/WSDL partner services, with WS-Security tokens. | ClockWorkLogger |
| Common.Win32 | Infra — Windows/OS interop | 23 | `TechnoPro.Common.Win32` | [CODE] `RegistryHelper`, `FileSystem`, `Certificate`, `DPAPIEncryption`, `UAC`, printing, sounds. | ClockWorkLogger, EncryptionClassLibrary |
| Common.WinServices | Windows service host toolkit (not itself hosted) | 4 | `Common.WinServices` | [CODE] `WinService` — `ServiceController` wrapper (start/stop/install/`SetRecoveryOptions`) used by the updater services. | Common.Win32 |
| Common.Xml | Infrastructure/utility | 4 | `TechnoPro.Common.Xml` | [CODE] `XmlDataTableConverter`/`XmlStreamConverter` — XML⇄tabular bridge. | Common.DataStructure |

---

## 3. Dependency graph (layer-level)

The full project-reference edge list (500+ edges across 127 assemblies) is in §2's tables. This diagram shows
the dominant dependency direction between layers, which is what matters for planning a rebuild.

```mermaid
graph TD
    subgraph Clients
        WinForms["WinForms staff client<br/>(ClockWorkAPI, DynamicScreens,<br/>ReportFunctions, ImportExportClassLibrary,<br/>AutoComboBox)"]
        Web["ClockWorkWeb<br/>(hybrid MVC + WebForms)"]
    end

    subgraph ClientPlumbing["Client-server plumbing (3 modes)"]
        WCFProxy["Common.ClientManager.Core<br/>(WCF through-server)"]
        RestProxy["Common.Rest.ClientManager.Core<br/>(REST)"]
        LocalProxy["Common.Local.ClientManager.Core<br/>(local/direct, partial)"]
        ClientCache["Common.ClientManager.ClientCaching"]
    end

    subgraph Contracts["WCF contract boundary"]
        Contracts1["ClockWorkServer.Contracts<br/>(170+ ServiceContracts, ~3000 DTOs)"]
        ClientSvc["ClockWorkServer.Client.Services<br/>(377 proxy classes)"]
        ServerImpl["ClockWorkServer.Common.Services.Impl<br/>(ServiceManagers)"]
    end

    subgraph BizCore["Business/domain core"]
        CommonCore["Common.Core + Common.Core.*<br/>(XxxManager classes, ~75 areas)"]
        CommonICore["Common.ICore<br/>(IXxxManager interfaces)"]
        Mappers["Common.Core.Mappers<br/>(AutoMapper, Entity<->DTO)"]
    end

    subgraph DataAccess["Data access"]
        DAOImpl["Common.DAO.Impl<br/>(~380 XxxDAO classes)"]
        DAOIface["Common.DAO<br/>(~200 IxxxDAO interfaces)"]
        DbLayer["Databases<br/>(DatabaseLayer - single ADO.NET chokepoint)"]
    end

    subgraph Entities["Domain model"]
        CommonPublic["Common.Public<br/>(1375 files, 93 entity domains)"]
    end

    subgraph ExternalSystems["External systems"]
        SqlServer[("SQL Server<br/>(ClockWork DB)")]
        UnivDB[("University SIS/Oracle DB")]
        Exchange["MS Exchange / Google Calendar"]
        SSO["ADFS / CAS / LDAP / AD"]
    end

    WinForms -->|"WCF proxy"| ClientSvc
    Web -->|"in-process call"| CommonCore
    Web -.->|"in-process call"| DAOImpl

    ClientSvc --> Contracts1
    ServerImpl --> Contracts1
    WCFProxy --> ClientSvc
    RestProxy -.-> Contracts1
    LocalProxy -.->|"Activator.CreateInstance"| ServerImpl

    ServerImpl --> CommonCore
    ServerImpl --> CommonICore
    CommonCore --> CommonICore
    CommonCore --> Mappers
    Mappers --> Contracts1
    Mappers --> CommonPublic

    CommonCore --> DAOIface
    CommonCore --> DAOImpl
    DAOImpl --> DAOIface
    DAOImpl --> DbLayer
    DbLayer --> SqlServer

    CommonCore --> CommonPublic
    DAOImpl --> CommonPublic
    Contracts1 --> CommonPublic

    CommonCore -->|"Common.Core.UnivDataAccess /<br/>FlatFileDataSync / ClockWorkBridge"| UnivDB
    CommonCore -->|"Common.Core.Exchange /<br/>GoogleCalendar"| Exchange
    CommonCore -->|"Common.Core.AuthenticationADFS/CAS/Ldap"| SSO
```

---

## 4. Third-party capability list

Methodology: grepped first-party folders for `using <Namespace>`/fully-qualified usage of each vendor
namespace, excluding hits inside the vendor's own source folder. "Confirmed usage" lists only first-party
call sites found this way.

| Third-party library | Capability it implies | Confirmed usage (first-party folder + example) | Tag |
|---|---|---|---|
| Telerik.Web.UI | Rich WebForms UI: grids/scheduler/upload/captcha | `ClockWorkWeb\ctrls\Staff\Calendar\*` (RadScheduler staff/tutor calendars), `ctrls\Tutoring\**`, `ctrls\Instructor\*ExamUpload*` (RadAsyncUpload), `admin\settings\*`; `ClockWorkWebAPIWeb\DynamicScreenLayout.cs` | [CODE] |
| Telerik.Web.UI.Skins | Telerik visual theming | No C# `using` found — applied declaratively via web.config/.skin/ASPX markup (outside this grep's reach) | [INFERRED] |
| Spire.Doc | Word generation/mail-merge | `Common.DAO.SpireDoc.Impl\MailMergingDocDAO`, `Common.Core.SpireDoc\MailMergingDocManager`, `ImportExportClassLibrary\MSOffice\MailMergeWord.cs` | [CODE] |
| Spire.Pdf | PDF generation/manipulation | **Zero first-party usage found** — vendor source present but appears unused; PDF is actually done via Aspose.Pdf/itextsharp | not found |
| Spire.XLS | Excel generation/export | `Common.DAO.SpireDoc.Impl\MailMergingListDAO`, `Common.DataFileIO.cs\Excel\*`, `ImportExportClassLibrary\MSOffice\ExcelUtility.cs` | [CODE] |
| Spire.Common | Shared Spire.* base library | Transitive only (pulled in by Spire.Doc/XLS) | not found (transitive) |
| Spire.DataExport (+.ResourceMgr) | Multi-format data export engine | `Common.DataFileIO.cs\Csv\CsvUtility.cs`, `Excel\ExcelUtility.cs` | [CODE] |
| MailBee.NET | SMTP email send, MIME | `Common.DAO.MailBeeEmail\EmailDAO.cs` | [CODE] |
| Microsoft.Exchange.WebServices (+.Auth) | Exchange calendar/contacts sync | `Common.DAO.Exchange.Impl\ExchangeAppointmentDAO.cs`, `ExchangeContactsDAO.cs` | [CODE] |
| Google.Apis.Calendar.v3 (+Google.Apis.*) | Google Calendar sync | `Common.DAO.GoogleCalendar.Impl\V3\GoogleCalendarV3AppointmentDAO.cs` | [CODE] |
| Hangfire.Core | Background job execution engine | `Common.Core.Jobs\ClockWorkServerJobManager.cs` — `RecurringJob.AddOrUpdate/RemoveIfExists`. Only first-party consumer found. | [CODE] |
| Hangfire.Pro | Batch job grouping | Same file, `using Hangfire.Batches` alongside Hangfire.Core | [CODE] |
| Hangfire.SqlServer | SQL Server job storage | **Bootstrap/activation call (`UseSqlServerStorage`) not located anywhere in grepped first-party code** — gap, flag for M20 deep dive | [INFERRED] (present, activation site not found) |
| NCrontab | Cron parsing | No direct first-party usage; only Hangfire's own internal use | not found (transitive via Hangfire) |
| Novell.Directory.Ldap | LDAP auth | `ClockWorkWebAPI\LoginLDAP.cs` — **note**: `Common.Core.Ldap` itself uses BCL `System.DirectoryServices.Protocols` instead, not this library | [CODE] |
| Microsoft Owin / ADFS / CAS / SAML | SSO | Hand-rolled on BCL `System.IdentityModel`/`System.ServiceModel.Security`/`System.Security.Cryptography.Xml` — no dedicated SSO NuGet package | [CODE] (BCL-based) |
| Renci.SshNet | SFTP transfer | `Common.DAO.SFTP.Client\SFtpClientDAO.cs` | [CODE] |
| BarcodeLib | Barcode image generation | `Common.Barcode\ProductBarcodeAdapter.cs` | [CODE] |
| itextsharp | HTML→PDF rendering, PDF form fill | `ClockWorkWebAPI\ClockWorkAPIReplacement\HtmlToPdf.cs`, `ImportExportClassLibrary\PdfTemplatesClass.cs` | [CODE] |
| Oracle.DataAccess | Oracle DB access (unmanaged ODP.NET) | `Common.OracleDatabase\OracleQuery.cs` — for report-function queries against an external Oracle institutional data source | [CODE] |
| Oracle.ManagedDataAccess | Oracle DB access (managed ODP.NET) | Only via `Common.DynamicCompiler\CustomCompiler.cs` string-replacing `Oracle.DataAccess`→`Oracle.ManagedDataAccess` for runtime-compiled custom scripts | [CODE] (indirect) |
| AutoMapper | DTO⇄Entity mapping | Pervasive: `Common.Core.Mappers\**` (hundreds of classes), `Common.Core.GoogleBooks\Mappers\*` | [CODE] |
| EntityFramework / .SqlServer | ORM | **Not used as an ORM anywhere** — zero first-party `DbContext`; even the Identity user store is hand-built, not EF-backed | not found (present, unused) |
| AjaxControlToolkit | Legacy AJAX extenders | `ClockWorkWeb\**` broadly, `Common.UI.Web.DynamicControls\CtrlFileChooser.cs` | [CODE] |
| log4net | Logging | **Zero first-party usage** — vestigial reference | not found |
| NLog | Logging | `ClockWorkLogger\cwlog.cs`/`CWLogger.cs` — the actual logging engine | [CODE] |
| BouncyCastle.Crypto | Cryptography | `Common.DAO.FileSign.Impl\PGP\*` — PGP file encryption only; `EncryptionClassLibrary` uses only BCL crypto | [CODE] |
| HtmlAgilityPack | HTML parsing | `Common.TextFormat\TextFormatAdapter.cs` | [CODE] |
| ICSharpCode.SharpZipLib | Zip compression | `Common.Compression\CompressDataAdapter.cs`, `ImportExportClassLibrary\Zip.cs` | [CODE] |
| Ionic.Zip.Reduced | Zip compression (alt) | `Common.Compression\CompressDataAdapter.cs` — same file, deliberately alongside SharpZipLib/Lzma | [CODE] |
| Lzma | LZMA compression | `Common.Compression\CompressDataAdapter.cs` — same file | [CODE] |
| Zlib.Portable | Deflate/zlib | Transitive only (via Ionic.Zip.Reduced) | not found (transitive) |
| Microsoft.AspNet.Identity.* / Owin | Local-account auth | `Common.UI.ClientManager.Web.Auth\Authentication\*`, `ClockWorkWeb\Startup.cs` — custom `IUserStore`, not EF-backed | [CODE] |
| SpeechLib | Text-to-speech | **Present and used** — `ClockWorkWeb\SpeechLib\*` (SAPI COM interop) generates spoken audio CAPTCHAs for visually-impaired users (`ctrls_Common_Captcha_CaptchaControl.cs`) | [CODE] |
| *(bonus)* Aspose.Words / Aspose.Pdf | Word/PDF mail-merge | `Common.DAO.MergedDocumentWord/Text/Pdf`, `Common.MergedDocumentWord/Text/Pdf` — referenced but not decompiled (licensed binary not in source drop). **The real letter-merge pipeline runs on Aspose, not Spire.** | [CODE] (out-of-scope discovery) |

---

## 5. Key corrections vs. the plan's working assumptions

The plan (§1.2, §4) speculated about several integrations. Confirmed corrections from Phase 1:

- **No REST API exists** despite `ClockWorkWebAPI`/`ClockWorkWebAPIWeb` naming (§1.3).
- **ClockWorkAudit is a system self-diagnostic/config health-checker, not a user-action audit trail.**
- **`Common.DAO.Snapshot` is a config/data export-to-SQL-script cloning tool, not a point-in-time per-record audit mechanism.**
- **Dominant DB access is raw ADO.NET with inline SQL** through `Databases.DatabaseLayer`, with a secondary
  `sp_<Area>_<Verb>` stored-procedure convention (~20 call sites found so far — see `db-objects-referenced.md`).
  **No ORM (EF) is actually used**, despite being present as a dependency.
- **`Common.Core.Ldap` uses BCL `System.DirectoryServices.Protocols`, not Novell's library** (Novell.Directory.Ldap
  is used in exactly one place instead: `ClockWorkWebAPI\LoginLDAP.cs`).
- **SSO (ADFS/CAS/SAML) is hand-rolled on BCL identity/WS-* plumbing** — no dedicated third-party SSO package.
- **SpeechLib is present and used** — for spoken-audio CAPTCHAs, not general text-to-speech.
- **The real letter/document mail-merge pipeline runs on Aspose.Words/Aspose.Pdf** (referenced but not
  decompiled), a separate, parallel track from the Spire.Doc/XLS-based merge path in `Common.DAO.SpireDoc.Impl`.
- **`Common.Barcode` generates inventory/equipment barcodes, not student ID cards.**
- **The `Common.Web.Deploy*` auto-updater updates the ClockWorkWeb ASP.NET web app, not the WinForms desktop client** — it's a daily-timer Windows Service (`WebClientUpdaterService`/`WebClient3UpdaterService`, two parallel version lines), not a ClickOnce mechanism.
- **`Common.DynamicCompiler` uses legacy CodeDom (`CSharpCodeProvider`), not Roslyn.**

---

## 6. Open questions `[NEEDS-HUMAN]`

1. Is a WinForms desktop staff client still installed/used at the institution today, or has the web portal
   fully replaced it? The client's literal `.exe` host project was not found in this decompile.
2. What is the actual WCF service-activation mechanism (no `.svc`/`ServiceHost`/`system.serviceModel` config
   found anywhere)?
3. Where does Hangfire's storage/dashboard bootstrap (`UseSqlServerStorage`, `BackgroundJobServer`) actually
   get called? Not found in any grepped first-party file.
4. Is `Common.UI.Web.Interpreters` (empty stub) genuinely unbuilt, or was an interpreter-booking feature
   removed/retired? Does the institution currently offer ASL/sign-language interpreting as a service?
5. Confirm whether the REST client mode (`Common.Rest.ClientManager.Core`) is actually used in production by
   any consumer (mobile app? external integration?) — no such consumer was found in this decompile.
