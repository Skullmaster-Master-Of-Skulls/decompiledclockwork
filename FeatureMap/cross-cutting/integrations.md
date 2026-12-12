# Cross-cutting: External integrations

Status: done | Synthesized from (not re-derived): `modules/M10-calendar-sync.md`, `modules/M19-data-sync-integration.md`,
`modules/M17-documents-templates-email.md`, `modules/M14-altformat-inventory.md`, `modules/M22-platform-admin.md`,
`modules/M18-reports-engine.md`, `00-assembly-map.md` §2–4. No new source code was read for this file; every claim below
carries its originating module's evidence tag forward unchanged.

## Purpose

This file is the single consolidated answer to "what does Clockwork talk to outside of itself, and how." Phase 2 found that
several integrations Phase 1 treated as architecturally distinct turned out, on tracing, to be either dead code, generic
infrastructure misclassified as a feature, or indirect (routed through the Reports engine rather than a dedicated client).
The table below reflects the corrected picture, not the plan's original working assumptions.

## Consolidated integration table

| External system | Direction | Protocol / library | What data | Frequency / trigger | Status | Evidence |
|---|---|---|---|---|---|---|
| **University SIS** (student/course data) | In (both directions for course-registration add/drop state) | Whatever a staff-authored **Report** (M18) is configured to use underneath — SQL-against-external-DB, Oracle, or flat-file import; Clockwork's own code never talks to the SIS directly | Student personal data, course registrations, course catalog (subject/instructor/timetable/campus/department), final-exam dates, notetaker course lists | Nightly batch job (`ClockWorkServerBatchDataSyncJob`, schedule owned by M20) for the full student population; on-demand single-student sync fired by 5 self-registration web pages (Intake, Vet, Workshop2, TutoringTutors, TutorSchedule) at account-creation time | **Live** (the batch + on-demand paths are real and traced end to end), but the integration *point* is not a dedicated connector — it is "whatever the staff-configured report queries" | `[CODE]` M19 §Purpose/Business rule 15, CW-M19-001/003/004 |
| **Microsoft Exchange** (calendar sync) | Both (push ClockWork appointment changes out, pull external changes in) | Microsoft.Exchange.WebServices (EWS Managed API) — `ExchangeService`, `GetDelegates`, `FindAppointments`, EWS sync-collection tokens | Appointments: start/end, subject, location, memo, attendees, cancelled/private/all-day flags | Intended: slow sync (full reconciliation, chunked 14 days × 2) + fast sync (incremental, Exchange only) on settings-defined frequencies — **but no scheduler, job, timer, or UI trigger of any kind was found calling either** | **Built, fully wired to the real EWS API, zero confirmed trigger** — the most extreme "built but zero exposure surface" case found in the whole project (no WCF contract, no DTO folder, no client-manager, no job, no timer, no audit check). See security findings below. | `[CODE]` M10 §"What happened to the missing DTO domain?", CW-M10-002/003 |
| **Google Calendar** (calendar sync) | Both | Google.Apis.Calendar.v3 / Google.Apis.Auth.OAuth2 — `CalendarService`, `Events.List/Get`, `CalendarList.List`, service-account auth (not per-user OAuth) | Same appointment fields as Exchange, translated through the same provider-neutral `ExternalAppointment` shape | Same engine as Exchange (`CalendarSyncManager`), slow sync only — Google does not support fast sync (`SupportsFastSync()` returns false) | **Built, fully wired to the real Calendar API v3, zero confirmed trigger** — same module, same "no exposure surface" finding as Exchange | `[CODE]` M10 CW-M10-001/022, `eApplicationSyncProviderName.GoogleCalendar` |
| **Google Books** (alt-format textbook search) | Out (query) / In (results) | Google Books API via `GoogleBookSearchProvider` / `BookSearchProviderFactory` | ISBN/title/author search → `EBookSearchResult` matches, used when the local Alt-Format media catalog has no hit | On-demand, per student search in the live Alt-Format catalog area | **Live** — confirmed real caller (`BookSearchManager.SearchForVolumes`), part of a working, reachable student-facing feature | `[CODE]` M14 CW-M14-003/005, §Integrations and jobs |
| **MailBee.NET / SMTP** (outbound email) | Out only | MailBee.NET `Smtp`/`SmtpServer`, built from `TPSmtpClient` settings; licensed (hard-coded license key in `EmailDAO`'s constructor) | Every system email: accommodation letters (as attachments), reminders, notifications, batch-send summaries, confirmation emails for forms/surveys, etc. — anything any module sends | Continuous — every `EmailManager.SendEmail(s)` call across the whole application funnels through this one path | **Live — the one confirmed, unambiguously-working integration in this table.** Single send engine; two legacy email mechanisms (`EmailClassLibrary`'s Outlook/mailto composer, `MeetingRequest`'s raw-SMTP calendar invite) are dead/disconnected, not alternate live paths | `[CODE]` M17 §"Also resolved: how do TPMailMan, MailBeeEmail and EmailClassLibrary relate?", CW-M17-020 |
| **SFTP** (Renci.SshNet) | Not determined (generic utility, direction depends on caller) | Renci.SshNet, wrapped by `SFtpClientDAO` / `Common.Core.Ftp.FtpManager` | Generic file-transfer value objects (`FtpConnectionInfo`/`FtpFileInfo`) — no fixed payload, no module wires a specific file type to it | None found | **Built, confirmed real SFTP implementation (not plain FTP despite the naming), but no live caller found anywhere in Phase 2** — M22 catalogued it as a standalone platform utility; M03/M13 (intake/files, service providers — the plausible consumers) were checked and show no reference to it at all | `[CODE]` `00-assembly-map.md` §4 (Renci.SshNet row), M22 CW-M22-024 — caller search came up empty |
| **PGP file encryption** (BouncyCastle) | N/A (local crypto operation, not a network integration) | BouncyCastle.Crypto, via `Common.DAO.FileSign.Impl` (`IFileSignDAO`) — full encrypt+sign / decrypt+verify | Arbitrary files passed through `IFileSign.DecryptAndVerify(UsingFileSystem)` for secure file exchange | On demand, whenever a caller invokes the `Storages` DTOs' decrypt/verify operations | **Confirmed implemented** (Phase 1 finding, reconfirmed in M22) — exposed over WCF (`Storages/DecryptAndVerifyReq/Resp`), but this pass did not trace a specific business-module caller beyond the generic infrastructure listing. **Security finding carried forward: a hardcoded PGP keypair + passphrase literal exists in source** — see Security findings below. | `[CODE]` `00-assembly-map.md` §2.3 (`Common.DAO.FileSign.Impl` row), M22 CW-M22-022 |
| **Oracle database** | In (query only, as far as traced) | Oracle.DataAccess (unmanaged ODP.NET), via `Common.OracleDatabase.OracleQuery`; `Oracle.ManagedDataAccess` reachable indirectly through the dynamic-compiler's runtime namespace substitution for custom report scripts | Whatever an Oracle-backed institutional data source exposes — used as one of the Reports engine's SQL-step source types (`Execute_Basic_Oracle_Query`, `eOracleQueryType`: Query/StoredProcedure/Function) | On demand, whenever a staff-authored report contains an Oracle step | **Confirmed used** — a real, traced caller inside the Reports engine (M18), not dead code; this is one of the concrete mechanisms by which "the SIS feed" (see first row) can actually be implemented at a given institution | `[CODE]` M18 §Statuses (`eOracleQueryType`), "Oracle" bullet under Integrations and jobs; `00-assembly-map.md` §4 Oracle rows |
| **Azure Blob Storage** | Both (upload/download) | `Common.Core.Azure` (`AzureStorageManager`/`AzureFilesStorageManager`, wrapping `CloudBlockBlob`); `IClockWorkSasTokenProvider` issues short-lived SAS tokens so clients can talk to blob storage without proxying through the server | (a) Software-update packages for the client-updater distribution mechanism (M22); (b) generic swappable backend for the cross-module binary-file-storage abstraction (`IFilesStorageManager`, alongside a DB-blob alternative, `DbFilesStorageManager`) | On demand — update checks/downloads, and whenever any module's file upload is routed through `ILargeFileStreaming`/`IFilesStorageManager` and that backend happens to be the Azure implementation | **Confirmed implemented for both uses.** Which concrete backend (DB-blob vs. Azure) is actually bound at runtime for the generic file store is a Unity container registration that was not located in this pass — flagged `[NEEDS-HUMAN]` by M17 | `[CODE]` M22 CW-M22-021, §Integrations and jobs ("Azure Blob Storage"); M17 §"Key open question... where does FileStorage belong?" items 3–4 |
| **Legacy ASMX/SOAP web-service calling** (`Common.WebServices.WsProxy`) | Out (client calling a partner service) | Hand-wrapped WSE3-era SOAP client (`WsProxy.CallWebService`) — dynamic proxy for classic ASMX/WSDL partner services, with WS-Security tokens | A staff-configured Reports-engine (M18) step: `eFunctionType.Consume_Web_Service` (`[ReportFunctionType("Legacy: Consume_Web_Service", "LegacyOperation", ...)]`), dispatched via `Common.DAO.Reports.Impl/Legacy/ReportFunction.cs`'s `ConsumeWebService`/`ConsumeWebService0`, which calls `WsProxy.CallWebService(url, serviceName, methodName, extraInfo, array)` directly | Whenever a staff-authored report contains a `Consume_Web_Service` step (confirmation that any institution has actually configured one is `[NEEDS-HUMAN]`) | **Corrected 2026-12-09 — this is WRONG as previously stated.** A real, wired, reachable caller exists: M18's own Reports engine, via its `LegacyOperation` step-type dispatch. The earlier "no business module references it at all" conclusion was itself based on `WsProxy` not appearing in any of the 23 module write-ups by name — but the module write-up for M18 (`reports-engine.md`'s own `eFunctionType` catalog) lists `Consume_Web_Service` without naming `WsProxy` as its underlying implementation, so the connection was missed by both documents until this pass traced the step's dispatch code directly. | `[CODE]` `Common.Public/.../Reports/eFunctionType.cs`, `Common.DAO.Reports.Impl/Legacy/ReportFunction.cs` (~line 10575) |

## Notes on direction/protocol for the three "university connectivity" mechanisms Phase 1 expected

Phase 1 named three mechanisms it expected to be the live SIS connectivity: `FlatFileDataSync`, `UnivDataAccess`, and
`ClockWorkBridge`. M19 traced all three in full and found **all three are dead or unreached**:

- `Common.Core.FlatFileDataSync.FlatFileSyncUtility` — hardcoded to two legacy tables, zero callers anywhere; superseded
  internally by `DataSyncManager`'s own generalized `Copy*ToCustomTable` methods. `[CODE]` M19 CW-M19-021.
- `IUnivDataAccess`/`UnivDataAccessManager` — a generic, caller-supplied-SQL WCF facade with no query validation and no
  permission check; **defaults to Clockwork's own database**, not an external one, because nothing in the decompile ever
  populates the app-wide cache slot (`"da"`) its DAO checks first. No confirmed live caller. `[CODE]` M19 CW-M19-022,
  Business rule 6.
- `Common.Core.ClockWorkBridge.DataSyncBridgeClientManager` — a WCF client over an unsecured named pipe
  (`net.pipe://localhost/ClockWorkBridge/DataSyncBridge.svc`); zero callers, including from a Hangfire job whose *name*
  merely resembles the bridge's own operation (that job actually calls `DataSyncManager.RunMoveDataIntoClockWork()`
  instead — a direct correction of Phase 1's tentative assumption). `[CODE]` M19 CW-M19-024.

**The actual live SIS connectivity runs entirely through the Reports engine (M18)**: a staff-configured report —
built from any mix of SQL-against-an-external-database steps, Oracle steps, or flat-file-to-staging-table import
steps — produces a result table that `DataSyncManager`/`DataSyncCourseManager` then parses and diffs against
Clockwork's own tables. This means "the SIS integration" is, by design, configuration rather than code: which
protocol, which database, which server it actually reaches is a report-authoring decision made per institution,
invisible to source-code tracing. The same Reports-engine indirection is also how Alt-Format's "local book search"
(SchoolBookProvider, M14) and the Oracle row above actually connect to any given institution's systems. `[CODE]`
M19 §Purpose, Business rule 15; M18 §Statuses.

## Security findings worth repeating here

These were found during the Phase 2 module deep-dives and are logged in full in `PROGRESS.md`'s dedicated
security-findings section; they are repeated here because each one sits directly on an external-system integration
point, which makes this file the natural second place to flag them before a rebuild is scoped.

1. **Calendar sync (M10): TLS certificate validation is unconditionally disabled for every Exchange EWS call.**
   `SyncOperationContextAdapter.GetExchangeService` sets `ServicePointManager.ServerCertificateValidationCallback`
   to a lambda that always returns `true` — any EWS endpoint, including one impersonated by an attacker, is
   implicitly trusted. `[CODE]`

2. **Calendar sync (M10): one shared delegate/service-account credential accesses every synced person's calendar**
   — there is no per-user OAuth consent flow on either provider. A person's calendar is synced only because an
   admin listed their `personid` against an external mailbox/calendar username in a single admin-maintained roster
   setting; the person themselves does nothing and authorizes nothing. `[CODE]`

3. **Calendar sync (M10): a failed delegate-permission *lookup* silently becomes Read+Write via a fallback
   "can-I-read-it" probe.** Both the Exchange and Google permission-check implementations treat "I was able to
   read a few appointments from this calendar" as proof of *write* access too, not just read — on Exchange this
   fallback also fires inside a broad outer `catch (Exception)`, so a transient EWS error on the permission check
   followed by one successful read is enough to grant write access. `[CODE]`

4. **PGP file encryption (M22 / Phase 1): a hardcoded PGP keypair and passphrase literal exists in
   `Common.DAO.FileSign.Impl`'s source.** This is the encryption mechanism intended for secure file exchange
   (`IFileSign.DecryptAndVerify`) — a hardcoded keypair defeats the purpose of per-deployment key management and
   means anyone with access to the decompiled/compiled assembly has the private key and passphrase needed to
   decrypt anything encrypted with it. `[CODE]` `00-assembly-map.md` §2.3, M22 CW-M22-022.

5. **Reports engine / data-sync (M18, M19): the two most powerful "integration" surfaces have no server-side
   permission check at all.** `IUnivDataAccess.ExecuteNonQuery`/`Fill`/`ExecuteScalar` accept arbitrary
   caller-supplied SQL text with zero query validation and zero permission check on the WCF operation (and, per
   the note above, default to running against Clockwork's own production database); the Reports engine's
   "Execute C#" step type is similarly unsandboxed (no AppDomain isolation, no code allow-list) with zero
   permission checks on any of its 26 WCF operations. Both are logged in `PROGRESS.md` as part of one systemic
   finding (also covering M20/M22); repeated here because both are, mechanically, how Clockwork reaches external
   systems. `[CODE]` M18 §Business rules/Security findings, M19 CW-M19-022/Business rule 7.

## What is *not* a real external integration (naming traps to avoid in a rebuild)

- **`IFileStorage` / `Common.Core.FileStorageManager`** sound like the generic cross-module file-storage
  abstraction but actually resolve to the M22 software-**update**-distribution mechanism (serving/storing
  client/web/server update packages) — a naming collision with the genuinely generic blob-storage abstraction
  (`ILargeFileStreaming`/`IFilesStorageManager`, plural "Files"), which is the one that's Azure/DB-blob-backed and
  cross-module. `[CODE]` M17 §"Key open question... where does FileStorage belong?"
- **"SchoolBookProvider"** (M14's second alt-format search provider, alongside Google Books) is not a second real
  vendor API — it is a thin adapter that runs a staff-configured Reports-engine report, i.e. the same
  configuration-is-the-integration pattern described above, not a distinct external connector. `[CODE]` M14
  §Integrations and jobs.
- **`Common.Core.Ftp.FtpManager`**, despite its name and its entity domain's name (`FTP`), always wires up SFTP
  (`SFtpClientDAO`/Renci.SshNet) — it never actually speaks plain FTP. `[CODE]` `00-assembly-map.md` §2.2,
  M22 CW-M22-024.

## Open questions `[NEEDS-HUMAN]`

Carried forward from the originating modules (see each module file's own Open Questions section for full detail):

1. Is calendar sync (Exchange and/or Google) actually in use at this institution today? No trigger of any kind
   was found for either provider — confirm with staff whether appointments currently appear on an Outlook or
   Google calendar, and if so, who holds the shared delegate credential / service-account key file. (M10)
2. Does `IUnivDataAccess` ever reach a genuinely external university database in any live deployment, or has it,
   in practice, always pointed at Clockwork's own database (per its default-connection behaviour)? (M19)
3. Is the `ClockWorkBridge`/`DataSyncBridge.svc` named-pipe process actually deployed/running anywhere? (M19)
4. Is `Common.Core.Ftp`/SFTP actually used operationally by this institution via a caller outside this decompile
   (e.g. the undecompiled WinForms desktop client), or has it never been wired to a live feature? (M22, cross-ref
   M03/M13 — neither traced a caller)
5. Which concrete backend (`DbFilesStorageManager` vs. `AzureFilesStorageManager`) is actually bound to the
   generic file-storage interface at this institution — the Unity container registration that decides this was
   not located. (M17)
6. Is the PGP encrypt/decrypt capability (`IFileSign`) actually exercised by any live business workflow today,
   given this pass did not trace a specific module-level caller beyond its generic WCF exposure? If it is live,
   the hardcoded-keypair finding above should be treated as urgent. (M22 / Phase 1)
7. ~~Is `Common.WebServices.WsProxy` (the legacy SOAP client) used by any current partner integration, given it
   has zero appearances across all 23 module deep-dives?~~ **PARTLY RESOLVED 2026-12-09:** it is code-reachable,
   via M18's `Consume_Web_Service` report-function step (see the table above) — that much is no longer an open
   question. What remains genuinely open: confirm whether any institution has actually configured a
   `Consume_Web_Service` report step in production, and if so, whether any ASMX/WSDL partner service is still
   called from Clockwork today. (Phase 1 assembly map; connection to M18 found only in this full-coverage audit
   pass)
