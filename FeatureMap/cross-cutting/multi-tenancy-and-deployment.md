# Cross-cutting: Multi-tenancy, Licensing and Deployment

Status: done | Synthesized from: `modules/M22-platform-admin.md` (primary source — `InstanceInfo`,
`ClockWorkServer`/`ClockWorkServerConnection`, `Startup`, `Licensing`, `Updates` findings), `00-assembly-map.md`
§1 and §2.2/§2.5 (client/server topology corrections, `Common.Core.Updates`/`Common.Web.Deploy*` findings),
`modules/M20-jobs-scheduling.md` (`ClockWorkServerCertificateJob`), `modules/M14-altformat-inventory.md` and
`modules/M17-documents-templates-email.md` (license-gated features), `PROGRESS.md` open-questions log. This
is a synthesis document — no new source code was read beyond confirming a few cross-references. Every claim
below is already evidenced in the cited module/assembly-map files; see those for full method-level detail.

## 1. Instance / multi-tenancy model

**Conclusion: Clockwork is single-tenant per deployment, with an internal notion of "named server instance"
that supports running several independent deployments side by side on the same box — it is not a
shared-database, multi-institution SaaS model.** `[CODE]`/`[INFERRED]`

Evidence:

- `ServerInstanceInfo`/`InstanceInfo` identify **one running server process**: `ClockWorkServerInstanceName`,
  `ProgramFilesFolder`, an X.509 certificate selector, and three separate DB connection strings
  (`ClockWorkServerDbConnectionInfo`, `ClockWorkTrackingDbConnectionInfo`, `ClockWorkFilesDbConnectionInfo`)
  plus patch credentials. There is no institution/tenant foreign key anywhere in this object — it describes a
  *deployment*, not a *customer*. `modules/M22-platform-admin.md` data model table, CW-M22 ER diagram. `[CODE]`
- `eClockWorkServerInstanceName` enumerates **up to six named instances**
  (`ClockWorkServer`, `ClockWorkServerTesting`, `ClockWorkServer2`..`ClockWorkServer5`) that can run
  side-by-side on one box, selected at boot from an app-setting (`serverinstancename`). This is a
  **multi-instance-per-box** mechanism (e.g. production + testing side by side), not a multi-tenant one —
  each named instance still points at its own set of DB connection strings via `ServerInstanceInfo`, so
  "instance" here means "a separate running copy of the whole application," not "a institution's slice of a
  shared copy." `modules/M22-platform-admin.md` CW-M22-006. `[CODE]`
- The Setting catalog (`Setting`/`AppSetting`/`Group`, ~878 codes) is scoped **per server instance**
  (`InstanceName`, default `"ClockWork"`), not per institution and not per user — confirming that
  "instance" throughout this codebase means "one deployment of the whole product," addressable by name for
  config purposes, not a tenant-partitioning key inside a shared database. `modules/M22-platform-admin.md`
  Business rule 1, CW-M22-009. `[CODE]`
- `ClockWorkServerConnectionInfo` (virtual directory, hostnames/ports, certificate, IIS version) is likewise
  keyed by the **IIS virtual-application name**, i.e. one registry subtree per deployed instance on a given
  box — see §5 below. `modules/M22-platform-admin.md` CW-M22-001. `[CODE]`
- Nothing in any module (across all 23) implements row-level tenant scoping (no `InstitutionId`/`TenantId`
  column referenced anywhere in the 23 module files or in `db-objects-referenced.md`). Every entity domain
  surveyed in Phase 1/2 assumes a single institution's data in a single database.
- Licensing (§2) is **per product, per license key**, imported once per deployment (`LicenseSystem_LicenseInfo`
  has no instance/tenant column either) — consistent with "one license set per installed copy," not
  "per-tenant entitlements inside one shared install."

**What "instance" does *not* mean here:** it is easy to misread `eClockWorkServerInstanceName` /
`InstanceName` as evidence of multi-tenancy because the vocabulary overlaps with SaaS terminology. The
evidence instead points to UVic running (at most) a small number of **named, side-by-side copies of the same
product** — e.g. a production instance and a testing instance — each with its own database connections,
Setting catalog values, and registry entries. This is operationally equivalent to **one deployment per
institution** (the plan's framing), with "instance" as an internal deployment-slot label rather than a
tenant-partitioning concept. `[INFERRED]` — confirm directly with UVic/vendor whether any other institution's
Clockwork deployment shares infrastructure with UVic's; nothing in the decompile suggests it does.

**Licensing is instance-aware, which reinforces the single-tenant-per-deployment reading.** Each `Group`
(of the 35 Setting groups, corrected 2026-12-09 from 33) carries a `LicensingProductName` tying a feature area
to a licensed product (e.g. `NOTETAKINGB`→"Online Notetaking", `INVENTORYSYSTEM`→"Inventory System") — i.e.
the product is designed so a given institution's deployment can have some modules licensed and others not.
**Corrected 2026-12-09:** this link is in fact enforced (see §2) — licensing varies **per deployment** (one
license set per installed instance), not per end-user or per sub-tenant within one deployment, exactly as
designed. `modules/M22-platform-admin.md` CW-M22-012. `[CODE]`.

## 2. Licensing

### 2.1 The mechanism, end to end

| Step | What happens | Evidence |
|---|---|---|
| Import | `ILicensing.ImportKey`/`LicensingManager` import a license key, typically from an exported file (`FromFile`). | `modules/M22-platform-admin.md` CW-M22-029 |
| Store | Keys land in `LicenseSystem_LicenseInfo` (`ProductName`, `LicenseKey`, `LicenseType`, `IssuedDate`, `ExpiryDate`); per-product validation parameters live in `LicenseSystem_ProductInfo` (one DAO method instead queries `LicensingSystem_ProductInfo` — an inconsistent/typo'd table reference, flagged as a pain point). | CW-M22-029 |
| Validate | `LicensingManager.IsValidLicense` checks expiry and rejects an incoming key only if a **currently-applied key for the same product has a later `IssuedDate`** — otherwise a newer-dated key for the same product silently wins, with no other conflict reconciliation. | CW-M22-029, Business rule 8 |
| Query | `GetProductState(productName)`/`GetLicenseState(key)` return `ProductLicenseState` (`NoneLicense`/`NotValidLicense`/`OutdatedLicense`/`Licensed`) or `LicenseState` (`Invalid`/`Outdated`/`Updated`) for any caller that wants to gate on licensing. | CW-M22-030 |
| Confirmed callers | `ExchangeSyncAdministrationManager`/`GoogleCalendarSyncAdministrationManager` (M10 calendar sync admin checks), `Common.Core.Updates` (update-run notification gating), `MailMergingDocManager` (M17's `"Pdf Template"` license — see below), and the server-startup `"CAL"` check (next row). | CW-M22-030 |
| Server boot | `ServerExecutingContext.LoadLicences` looks up a license keyed `"CAL"` (client-access-license style, read as "ClockWork Server") at boot and caches it only if `LicenseState.Updated`. | CW-M22-031 |

### 2.2 Corrected 2026-12-09 — these were previously logged as "confirmed gaps," but both have real,
### live enforcement paths once `LicensingClientManager`/`LicensingClientWebClientManager` are traced

1. **`Group.LicensingProductName` IS read, and IS enforced — at the page level.** `LicensingClientManager.
   GetProductStatus(Group)`/`LicensingRestClientManager.GetProductStatus(Group)` both read
   `GroupDataAttribute.LicensingProductName` directly. `LicensingClientWebClientManager.
   CheckIsModuleLicensed(Group)`/`IsModuleLicensed(Group)` consume that result and redirect to
   `/misc/licensing.aspx` (via `NavigatorClientManager.GotoModuleNotLicensedWarningPage`) when a module's
   product is unlicensed — a repo-wide search found **24 first-party `ClockWorkWeb` pages** wired to this gate
   (vet services, student files, tutoring ×2, intake ×2, notetaking ×2, self-registration ×2, surveys ×2,
   testing ×3, workshops, staff schedule, instructor portal). The narrower claim that nothing hides
   *Setting-catalog visibility itself* based on this property remains true — the gate operates at the page
   level, not the Setting level — but the broader "licensing-to-feature-gating link... does not exist in code"
   conclusion was wrong. `modules/M22-platform-admin.md` CW-M22-012, Business rule 6. `[CODE]`.
2. **The server-startup "CAL" license check IS consumed — to cap concurrent sessions.**
   `ServerExecutingContext.LoadLicences` caches the CAL license state into `ICacheStorageManager["Licenses.CAL"]`;
   `MembershipManager.SetTokenGrantedStatus` (2 live call sites in the login/session flow) reads that cached
   value's `NLicenses` and compares it against the current count of distinct-IP-address sessions, setting
   `eSessionTokenStatus.AboveConcurrentUserLimit` when exceeded — consumed client-side by `ClientCredential.cs`.
   The one piece that genuinely has zero readers is the lazily-computed `ServerExecutingContext.
   ServerLicenseStatus` *property* itself — not the underlying cached key.
   `modules/M22-platform-admin.md` CW-M22-031, open question 7 (now resolved); `PROGRESS.md` open question 29.
   `[CODE]`.
3. **One confirmed feature-level license gate in the app is a hardcoded no-op** (this one finding stands
   uncorrected): M14's Alt-Format student portal has four stacked authorization gates before a student can use
   the catalog search; the fourth ("licensed") gate —
   `AlternateFormatLicenseRequiredAttribute.AuthorizeCore` — unconditionally `return true`s. The attribute
   and its "not licensed" redirect page both exist; the check itself does nothing. This is a real, separate,
   narrower vestigial gate — it does not generalize to licensing enforcement elsewhere in the app, per the
   corrections above. `modules/M14-altformat-inventory.md` CW-M14-015. `[CODE]`
4. **One license check does work as designed** (previously framed as "the exception to the pattern" — with
   items 1-2 above corrected, it no longer is the only one): M17's document-template engine checks a
   `"Pdf Template"` product license (via `AllowedExtensionGroupAttribute.ClockWorkLicenseKey`
   → `LicensingManager.GetProductState`) before loading a `.pdf` mail-merge template; Word/Text/HTML
   templates carry no license key and are always treated as licensed.
   `modules/M17-documents-templates-email.md` CW-M17-031. `[CODE]`

**Net assessment, corrected 2026-12-09:** licensing infrastructure (key storage, import, expiry/state
resolution) is real and functions, **and** two real enforcement mechanisms sit on top of it: a page-level
module-license gate reachable from 24 `ClockWorkWeb` pages, and a concurrent-session CAL-license cap reachable
from the login flow. M14's Alt-Format gate remains a genuine, narrow, hardcoded-true no-op — but it is the
exception, not the rule: licensing enforcement in this codebase is **not** largely vestigial, contrary to what
this document previously concluded. `[CODE]`

## 3. Installation / deployment topology

Restating Phase 1's confirmed topology (`00-assembly-map.md` §1) as the deployment model for this document:

1. **One deployment = one IIS-hosted process.** `ClockWorkWeb` (hybrid ASP.NET MVC + legacy WebForms) and the
   WCF "server" business logic (`ClockWorkServer.Core.Impl.ServerExecutingContext`, an `ApplicationContext`
   bootstrapped from `HostingEnvironment.ApplicationPhysicalPath`) are **co-located in the same deployment** —
   the web app calls `ClockWorkController`/`Databases`/`Common.DAO.Impl` **directly, in-process**, and never
   goes through `ClockWorkServer.Client.Services`/`ClientServiceFactory`. There is no separate "app server"
   box in the architecture the web tier talks to. `00-assembly-map.md` §1.4. `[CODE]`
2. **The optional WinForms desktop client is the one genuinely remote WCF caller.** It is built from
   `ClockWorkAPI` + `DynamicScreens` + `AutoComboBox` + the `ClockWorkServer.Client.*` proxy stack
   (377 generated proxy classes against 170+ `[ServiceContract]` interfaces), and would run on staff
   workstations, connecting over the network to the IIS-hosted server process. `00-assembly-map.md` §1.1.
   `[CODE]`
3. **No literal `.svc` file or `system.serviceModel` config section was found anywhere in the decompile — but
   a real `ServiceHost`/`ServiceHostFactory` implementation does exist (corrected 2026-12-09).**
   `Common.WCF/ClockWorkServerBaseServiceHost.cs` (`: ServiceHost`) and
   `Common.WCF/ClockWorkServerBaseServiceHostFactory.cs` (`: ServiceHostFactory`, overriding
   `CreateServiceHost` to construct either a `ClockWorkServerDiscoveryServiceHost` or a plain
   `ClockWorkServerBaseServiceHost`) are complete, working, first-party implementations, not stubs — the
   earlier "no ServiceHost... was found" wording overstated the absence. What remains genuinely unconfirmed:
   nothing outside those two mutually-referencing files constructs a `ClockWorkServerBaseServiceHost`, and no
   `ServiceRoute`/`RouteTable.Routes`-based activation registration referencing the factory was found either —
   so the factory exists in full working form but has no confirmed activation trigger in this decompile.
   **Carry this forward as an open question** (see §6), but a rebuild team should know this WCF-hosting code
   exists to study/reuse, not assume none does. `00-assembly-map.md` §1.5, §6.2. `[CODE]`/`[NEEDS-HUMAN]`
4. **Three client-connection modes exist at the code level**, switched via `ClientServiceFactory.GetClientInstance<T>`
   gated by the `"cClockWorkServerEnabled"` cache flag: (a) WCF "through-server" (`Common.ClientManager.Core`,
   WinForms-specific — the desktop client's real path); (b) local/direct, bypassing the network by
   `Activator.CreateInstance`-ing the server's own `<X>ServiceManager` in-process (`Common.Local.ClientManager.Core`,
   only partially implemented); (c) REST (`Common.Rest.ClientManager.Core`, 143 files mirroring nearly the
   whole domain surface) for a web/API/mobile consumer **not otherwise identified in this decompile** — no
   confirmed production consumer was found for mode (c) anywhere across all 23 modules. `00-assembly-map.md`
   §1.6. `[CODE]`
5. **The desktop client's literal `.exe` host project is missing from the decompile.** Every piece needed to
   build it exists (`ClockWorkLoginDialog : Form`, `ScreenEditor : Form`, the duplex-callback plumbing, the
   WCF proxy layer) but no top-level folder in the 255-folder decompile is the actual executable shell.
   `00-assembly-map.md` §1.1, §6.1; carried forward in every module's "missing desktop client" cross-reference
   (M02, M03, M06, M08, M18, M22). `[NEEDS-HUMAN]` — see §6.

**Summary deployment diagram** (clean-room restatement, not from source markup):

```mermaid
flowchart TD
    subgraph OneInstallation["One ClockWork installation = one IIS site/app pool"]
        IIS["IIS worker process"]
        Web["ClockWorkWeb<br/>(MVC + legacy WebForms,<br/>student/staff/instructor web portal)"]
        Server["ServerExecutingContext<br/>(WCF 'server' business logic,<br/>in-process with Web)"]
        DB1[("ClockWork SQL Server DB")]
        IIS --> Web
        Web -->|"in-process call"| Server
        Web -->|"in-process call"| DB1
        Server --> DB1
    end

    Desktop["WinForms staff desktop client<br/>(.exe host project not found in decompile)<br/>ClockWorkAPI + DynamicScreens + AutoComboBox"]
    Registry[("Windows Registry on each client machine<br/>HKLM...ClockWorkServer Application...")]

    Desktop -->|"WCF over network<br/>(NetTcp/Http/Msmq/NetPipe)"| Server
    Desktop -.->|"reads connection info"| Registry
```

## 4. The client auto-updater mechanism

Two parallel Windows-Service-hosted updaters exist, confirmed in Phase 1 and owned conceptually by M22. Both
update **the ClockWorkWeb ASP.NET application, not the WinForms desktop client** — despite the naming
temptation to assume otherwise, there is no ClickOnce-style or similar mechanism found anywhere that
auto-updates the desktop `.exe`.

| Aspect | "Classic" line | "v3" line |
|---|---|---|
| Windows service | `Common.Web.Deploy.ClientUpdaterService` → `WebUpdaterService` | `Common.Web.Deploy.ClientUpdater3Service` → `WebClient3UpdaterService` |
| Trigger | Daily timer, jittered around ~4am | Same pattern, same jitter window |
| Core logic | `WebClientUpdaterManager.Run()` (shared by both) | Same shared manager |
| Steps | (1) Check server for an available update, (2) verify the package's digital signature, (3) back up the current deployment, (4) recycle the IIS application pool, (5) swap in the new files | Same steps, targeting the "v3" `ClockWorkWeb` line |

Evidence: `00-assembly-map.md` §2.2 (`Common.Core.Updates`), §2.5 (`Common.Web.Deploy*`), §5 ("The
`Common.Web.Deploy*` auto-updater updates the ClockWorkWeb ASP.NET web app, not the WinForms desktop
client... a daily-timer Windows Service... two parallel version lines, not a ClickOnce mechanism");
`modules/M22-platform-admin.md` CW-M22-028. `[CODE]`

**The broader multi-tier patch engine behind this (`Common.Core.Updates`, Phase 1's "existing knowledge").**
`ExecuteUpdateManager`/`IExecuteUpdateManager` orchestrate an ordered list of `IUpdateExecuter`s, one per
deployment tier — **server, desktop client, web, and database** — each tagged with an `ExecutionOrder`,
logging results to `UpdatingSystem_UpdateStatus` and optionally emailing a completion summary. Update
packages and execution logs are stored in **Azure Blob Storage** (`Common.Core.Azure`), with IIS app-pool
management (start/stop/recycle) going through `Microsoft.Web.Administration` with an `appcmd.exe` shell
fallback. `modules/M22-platform-admin.md` CW-M22-025, CW-M22-027; `00-assembly-map.md` §2.2, §2.5. `[CODE]`

- The WCF-exposed distribution/check surface for this engine is `IUpdater`
  (`GetUpdate`/`GetAvailableUpdates`/`ApplyUpdate`/`GetOnScheduleUpdates`/`CancelOnScheduleUpdates`/
  `UploadUpdateFiles`/`ForceUpdatingServiceToRun`), plus `IUpdaterRequired`/`IClientUpdate`. **No permission
  check was found on any of these operations** — the same systemic no-permission-check gap already logged
  for M18/M19/M20/M22's other powerful operations extends to update distribution too.
  `modules/M22-platform-admin.md` CW-M22-026. `[CODE]` (absence confirmed).
- Update-run completion emails are opt-in per instance via `Setting.AUTOMATICUPDATING_EnableEmailNotification`
  and are skipped for files flagged as hot-fixes. `modules/M22-platform-admin.md` CW-M22-027, Business rule 7.
  `[CODE]`
- A separate, simpler mechanism — `ClockWorkServerCertificateJob` (a Hangfire-scheduled job documented in
  M20) — checks and, if needed, renews the **server's own TLS/WCF certificate** in the Windows certificate
  store (`LocalMachine\My`): if missing, expiring within 2 days, or superseded by a newer real certificate
  with the same subject, it generates/swaps a new one, grants `NETWORK SERVICE`/`IIS_IUSRS` read access,
  rewrites `system.serviceModel.behaviors.config` from a template, and records old/new certificate identity
  in the registry. This is infrastructure-certificate renewal for the running instance, not a
  student/university-wide certificate and not part of the application-update pipeline above — a third,
  independent "keep the deployment healthy" mechanism worth listing alongside the two web updaters.
  `modules/M20-jobs-scheduling.md` CW-M20-014. `[CODE]`

## 5. Server connection discovery (Windows registry, not DB or config file)

**Finding (M22):** `ClockWorkServerConnectionInfoManager.GetClockWorkServerConnectionInfo` reads the
server's own TCP/HTTP hostnames from the **Windows registry** —
`HKLM\...\ClockWorkServer Application\<virtualdirectory>\...` — keyed by the IIS virtual-application name,
not from a database row or an application config file. It returns null if either `TcpHostname` or
`HttpHostname` is missing. `modules/M22-platform-admin.md` CW-M22-001. `[CODE]`

**Operational implications for deployment/rebuild:**

- This is a **per-machine registry dependency**, not a centrally-managed setting. Any machine that needs to
  resolve "where is the ClockWork server" — most relevantly, every WinForms desktop-client workstation, and
  the server box itself for its own self-description — needs the correct registry keys written under its
  own `HKLM` hive, under a subtree named after the IIS virtual directory. A config file or database row
  alone will not get a client talking to the right server; **registry provisioning has to be part of the
  install/imaging process** for any machine running the desktop client (whatever that client turns out to
  be — see §6). `[CODE]`/`[INFERRED]`
- Combined with the preferred-binding-type setting
  (`OldUserSetting.SETTING_ClockWorkServer_PreferredBindingType`, read at server startup to choose
  NetTcp/Http/Msmq/NetPipe, defaulting to NetTcp) and the per-instance IIS virtual-directory keying, this
  means a full description of "how does a client find and talk to server instance X" is split across **three
  places**: the Windows registry (hostnames/ports/certificate/IIS version), M02's `OldUserSetting` system
  (binding type), and the Setting catalog (various operational settings) — none of which is a single source
  of truth. `modules/M22-platform-admin.md` CW-M22-001/002. `[CODE]`
- **Flag for any rebuild:** this registry-based discovery mechanism is easy to miss when scripting or
  automating an install (it won't show up in a `web.config`/`appsettings.json` diff), and is fundamentally
  incompatible with container-style deployment without an explicit registry-seeding step. A rebuild that
  wants infrastructure-as-code should replace this with a config-file or environment-variable-based discovery
  mechanism rather than preserving the registry dependency. `modules/M22-platform-admin.md` Pain points
  section ("Server connection info coming from the Windows registry rather than the database or a config file
  is an unusual, easy-to-miss deployment dependency..."). `[CODE]` (observation).

## 6. Open questions carried forward `[NEEDS-HUMAN]`

These are not new findings — each is already logged in `PROGRESS.md` and/or the cited module files, and is
restated here because this deliverable is where they converge:

1. **Is the WinForms desktop staff client still installed/used today, or has the web portal fully replaced
   it?** The client's literal `.exe` host project was not found anywhere in the 255-folder decompile, even
   though every supporting piece (`ClockWorkAPI`, `DynamicScreens`, `AutoComboBox`, the full
   `ClockWorkServer.Client.*` proxy stack, the registry-based connection discovery in §5, the
   `IClockWorkClientStartup`/`CacheClusterFull` bootstrap payloads in M22) assumes it exists. Reinforced
   independently by at least six other modules (M02, M03, M06, M08, M18, M22) each finding a staff-facing
   feature with "no UI caller found anywhere in this decompile" whose most plausible explanation is a
   WinForms screen not included in this source drop. `00-assembly-map.md` §6.1; `PROGRESS.md` open question
   1. `[NEEDS-HUMAN]`
2. **What is the actual WCF service-activation trigger?** A complete first-party `ServiceHost`/
   `ServiceHostFactory` implementation exists (`Common.WCF/ClockWorkServerBaseServiceHost(Factory).cs`,
   corrected 2026-12-09 — see §2.3/§1 item 3 above), but no `.svc` file, `system.serviceModel` configuration,
   or `ServiceRoute`/code-based activation registration referencing that factory was found anywhere in the
   decompile; `ServerExecutingContext` runs inside the IIS worker process but how incoming WCF calls actually
   get routed to the factory (IIS-hosted WCF activation, or some other mechanism entirely) could not be
   confirmed from source. This bears directly on how a rebuild would need to host its own equivalent server
   component. `00-assembly-map.md` §1.5, §6.2; `modules/M22-platform-admin.md` open question 2; `PROGRESS.md`
   open question 2. `[NEEDS-HUMAN]`
3. **Is the desktop client even still used today at UVic**, or has it been fully superseded by the web
   portal, with any residual admin tasks (Setting-catalog editing, license import, server connection-info
   management — all confirmed to have **no web UI** per M22 CW-M22-017..019, only local/re-auth diagnostic
   pages) now done by direct DB/registry edits, or a tool outside this decompile entirely?
   `modules/M22-platform-admin.md` open question 1; `PROGRESS.md` open question 1. `[NEEDS-HUMAN]`
4. **Licensing (partly resolved 2026-12-09 — see §2.2):** (a) ~~is the "CAL" server-startup license check
   actually enforced anywhere at runtime~~ — **resolved: yes**, it caps concurrent sessions via
   `MembershipManager.SetTokenGrantedStatus`; (b) ~~was `Group.LicensingProductName` ever meant to gate Setting
   visibility~~ — **resolved: it gates at the page level** (25-ish `ClockWorkWeb` pages via
   `CheckIsModuleLicensed`), though it still does not gate Setting visibility specifically, which may or may not
   have been the original intent; still genuinely open: (c) is `LicenseSystem_ProductInfo` vs.
   `LicensingSystem_ProductInfo` genuinely two different tables or a typo in one DAO method.
   `modules/M22-platform-admin.md` open questions 6/7 (7 now resolved); `PROGRESS.md` open question 29.
   `[NEEDS-HUMAN]` for (c) only.
5. **Row counts for the licensing/config tables** (`websettings2`, `misc`, `miscsafe`, `LicenseSystem_LicenseInfo`)
   from Phase 4's DB export would show how many of the ~878 Settings and how many license products are
   actually customized/active at UVic versus left at coded defaults — directly useful for scoping a
   rebuild's configuration and licensing surface. `modules/M22-platform-admin.md` open question 8.
   `[NEEDS-HUMAN]`
6. **Is the REST client mode (`Common.Rest.ClientManager.Core`) actually consumed by any real production
   client** (mobile app, external integration)? No such consumer was found anywhere in the 23-module survey,
   despite 143 files of REST implementation mirroring nearly the whole domain surface. `00-assembly-map.md`
   §6.5; `PROGRESS.md` open question 5. `[NEEDS-HUMAN]`

## Pain points and improvement ideas (observations, not recommendations)

- **Corrected 2026-12-09 — licensing enforcement is NOT largely vestigial.** Two real mechanisms exist: a
  page-level module-license gate (`Group.LicensingProductName` → `CheckIsModuleLicensed`, reachable from 24
  `ClockWorkWeb` pages) and a concurrent-session CAL-license cap (`MembershipManager.SetTokenGrantedStatus`),
  alongside M17's `"Pdf Template"` check. Only M14's Alt-Format fourth gate is a genuine hardcoded-true no-op —
  a narrow, real defect, not evidence of a systemic pattern. A rebuild wanting real per-module licensing can
  carry forward the page-level gate and the CAL cap as working examples, rather than designing from scratch.
  *(observation, `[CODE]`)*
- **Server/client connectivity configuration is split three ways** (Windows registry, `OldUserSetting`, the
  Setting catalog) with no single source of truth — this is a deployment-automation obstacle independent of
  the licensing question. *(observation, `[CODE]`)*
- **No permission check exists on any update-distribution or license-management WCF operation**
  (`IUpdater`/`IUpdaterRequired`/`IClientUpdate`, `ILicensing`) — any authenticated caller could in principle
  push update files or import a license key, extending the systemic no-permission-check pattern already
  logged for M18/M19/M20/M22's other powerful operations into the deployment/licensing surface itself.
  *(observation, `[CODE]`)*
- **The missing desktop-client `.exe` and missing WCF activation config are the two biggest blind spots in
  this entire deployment picture** — both are structural unknowns that block fully specifying "how would you
  stand up an equivalent system," not just incomplete detail. Both need direct confirmation from UVic/vendor
  staff before a rebuild's deployment architecture can be finalized. *(observation, `[CODE]`/`[NEEDS-HUMAN]`)*
