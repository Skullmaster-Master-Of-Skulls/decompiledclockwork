# Deep-dive pass — Group F (M21, M22, M23)

Scope: M21 (audit/snapshots/data lifecycle), M22 (platform and administration), M23 (billing/invoicing).
Sources read in full for this pass: `FeatureMap/modules/M21-audit-snapshots-lifecycle.md`,
`M22-platform-admin.md`, `M23-billing-invoicing.md`; `FeatureMap/PROGRESS.md` (Open questions log + the
Session log addenda); `FeatureMap/synthesis/improvement-opportunities.md` (in full). Part 3 traces concrete
implementation classes behind interfaces named in M21/M22 (and confirms M23 has none to trace).

---

## Part 1 — NEEDS-HUMAN register

Deduplicated across each module's own "Open questions `[NEEDS-HUMAN]`" section and `PROGRESS.md`'s central
"Open questions log". Generic cross-module boilerplate ("every screen's layout is `[NEEDS-HUMAN]`") is
excluded per instructions. 19 distinct items (M21: 9, M22: 7, M23: 3).

### M21 — Audit, snapshots and data lifecycle (9 items; module file only — no `(M21)`-tagged item exists in
`PROGRESS.md`'s central Open questions log; confirmed by grepping the log for the literal tag)

1. **Is `ClockWorkAudit` actually run today?** Zero callers were found anywhere in this decompile (web,
   WinForms, jobs). Could TechnoPro support run it manually during a remote session via a tool not included
   in this decompile? If it does run, it currently (a) emails TechnoPro's own address
   (`admin@clockworks.ca`) and (b) renders a real accommodation letter as side effects every time.
   *Context: `FeatureMap/modules/M21-audit-snapshots-lifecycle.md` Open question 1; also underlies Business
   rules 3-4 and Pain points 1-2 in the same file.*
2. **Does the (missing-from-this-decompile) WinForms desktop client have a "view appointment history" button**,
   and if so, which of the three independent, overlapping readers does it call: `ClockWorkAPI.HistoryLog`,
   `ILegacyAppointment`, `AppointmentHistoryManager`'s richer reconstruction, more than one, or none?
   *Context: M21 module file, Open question 2.*
3. **Was either Snapshot mechanism** (`SnapshotDAO`'s SQL-script generator, or `ClockWorkSnapshotManager`'s
   binary export/restore) **ever used operationally** — e.g. to clone configuration onto a new institution's
   instance, or for disaster recovery — and is either expected to work today? Both are fully built at the
   DAO/Core layer with zero WCF contract, UI, or job trigger found anywhere.
   *Context: M21 module file, Open question 3.*
4. **Is `MarkedForDeletion` planned to be finished, or was it abandoned mid-build?** Practically: does
   storage for exam files, alt-format files, notetaker files, or archived appointments/reports grow
   unbounded today because no purge mechanism has ever actually run (confirmed: the orchestration layer
   that would run it is unimplemented, and — per Part 3 below — nothing calls the dispatch factory at all)?
   *Context: M21 module file, Open question 4.*
5. **Why do two near-duplicate generic "who/when" metadata types exist** (`ModificationHistoryItem` with
   full `PersonBase` objects, zero consumers; `ModificationHistoryItemBase` with raw person-id ints, exactly
   one consumer) — confirm with vendor/engineering history if available.
   *Context: M21 module file, Open question 5.*
6. **Were `MarkedForDeletionTypeAttribute` and `MarkedForDeletionRule`** (both completely empty classes)
   **meant to carry per-type title/description/configuration data**, mirroring `ClockWorkAuditTypeAttribute`'s
   pattern, before work on this feature stopped?
   *Context: M21 module file, Open question 6.*
7. **Partially resolved by Phase 4 — remainder still open.** The live `DeletedAppointments` view confirms
   `'DEL'` is a real, actively-queried `archive_appointments.auditaction` value with a dedicated
   reconstruction view built around it. Still unresolved: which specific M05 appointment-deletion code path
   writes that `'DEL'` value (a C#-side trace, not visible from the view's own SQL), and whether any third
   `auditaction` value besides `'PRE'`/`'DEL'` exists.
   *Context: M21 module file, Open question 7 (and the related Phase 4 finding earlier in the same file).*
8. **Does `IAppointmentLog`'s production endpoint actually activate over MSMQ** (real
   `MsmqServiceHost`/`MsmqAdapter` infrastructure exists and looks purpose-built for its `BaseMsmqMessageReq`-
   shaped DTOs), **or over a normal WCF binding with the MSMQ-shaped DTOs simply unused?** No `.svc`/binding
   config was found to confirm either way.
   *Context: M21 module file, Open question 8.*
9. **What is the `ClockWorkTracking` database used for in full?** It backs this module's one genuinely
   working operation (`MarkItemsForDeletion`'s stored procedure) plus unrelated tracking in M04
   (self-registration) and M22 (instance-info/DB-patch tracking) — the full scope wasn't traced in this
   project.
   *Context: M21 module file, Open question 9; cross-referenced from M21's own Integrations section.*

### M22 — Platform and administration (7 items; 2 deduplicated against `PROGRESS.md`'s central log)

1. **Is the WinForms desktop admin tool** (absent `.exe`/`Common.UI.Admin.WinForms`/`Common.UI.WinForms`
   assemblies) **still how UVic manages the `Setting`/`AppSetting` catalog, licenses, and server connection
   info today** — or has this moved to direct DB/registry edits, or a tool not in this decompile?
   *Context: M22 module file, Open question 1.*
2. **Are this module's WCF contracts** (`IWebSettings`, `ILicensing`, `IUpdater`, etc.) **hosted differently**
   from the rest of the product, bearing on the still-open "what is the actual WCF service-activation
   mechanism" question from Phase 1?
   *Context: M22 module file, Open question 2.*
3. **Is the confirmed-missing Hangfire bootstrap (M20) also meant to run any of this module's scheduled work**
   (`IUpdater.GetOnScheduleUpdates`/`CancelOnScheduleUpdates` imply a job-like scheduling concept) — or is
   update scheduling entirely separate from Hangfire/`ClockWorkServerJob`?
   *Context: M22 module file, Open question 3.*
4. **Is the REST client mode** (`WebSettingsRestClientManager`, etc.) **for this module's services actually
   consumed by any real external client**, consistent with the product-wide open question about whether the
   REST mode has any confirmed production consumer?
   *Context: M22 module file, Open question 4.*
5. **Does UVic rely on the "someone else is editing" advisory warning (CW-M22-038) today?** It depends on
   the `IMessaging` channel M09 confirmed has no server-side implementation, so staff may already be
   experiencing silent concurrent-edit conflicts (last-write-wins) with no warning ever appearing — worth
   checking against recent support tickets. **[Deduplicated: same question, two locations.]**
   *Context: M22 module file, Open question 5, **and** `PROGRESS.md` Open questions log item 30 ("Was the
   multi-access 'editing collision' warning ever reliable in practice...").*
6. **Is the "CAL" product key** (server-startup client-access-license check) **actually enforced anywhere at
   runtime**, or — like `Group.LicensingProductName`'s metadata and M14's hardcoded-true license gate — is
   it loaded and cached but never actually consulted to block anything? **[Deduplicated: same question, two
   locations.]**
   *Context: M22 module file, Open question 7, **and** `PROGRESS.md` Open questions log item 29 ("What was
   `Group.LicensingProductName` ever meant to gate... is the server-startup 'CAL' license check actually
   enforced anywhere...").*
7. **Why was `LicenseSystem_LicenseKeyInfo` created** (by a 2010-dated schema-update script embedded in
   `Common.Core.Updates/Resources/UpdateResources.resx`) **if no code anywhere subsequently reads or writes
   it?** Abandoned redesign (adding `SupportStartDate`/`SupportEndDate` tracking), or a leftover from a
   different TechnoPro product line's update script that happened to get bundled into ClockWork's own
   updater?
   *Context: M22 module file, Open question 9 ("New from Phase 4").*

   *(Not re-listed as separate NEEDS-HUMAN items because the module file itself marks them fully
   **RESOLVED** by the Phase 4 DB export, leaving no outstanding question: M22 Open question 6
   — the `LicensingSystem_ProductInfo`/`LicenseSystem_ProductInfo` naming split is a confirmed typo in
   `LicenseKeyDAO.GetProductNames` — and M22 Open question 8 — concrete row-count numbers for every
   settings/license table. Both resolved findings are carried into Part 2 below as baseline bugs/facts
   instead.)*

### M23 — Billing/Invoicing (3 items; 1 deduplicated against `PROGRESS.md`, including the `[CONFIRMED via
Phase 4]` addendum as context per instructions)

1. **Is Billing/Invoicing used by UVic (or any TechnoPro customer) at all, through any mechanism outside this
   decompile** — e.g. does invoicing happen through the university's own financial/ERP system (lab fees,
   deposits, lost-equipment replacement costs) and Clockwork's `Invoicing` entities were an abandoned attempt
   to bring that in-house? Confirmed at the code, WCF, UI, *and* live-database-schema layers that nothing in
   Clockwork itself implements this, which narrows the question to "does billing happen elsewhere" rather
   than "is this code reachable."
   *Context: M23 module file, Open question 1.*
2. **What was this domain actually meant to bill?** The data model never says. Three candidates were
   considered and none could be confirmed by any shared code/enum/table-name evidence: equipment loans (M14
   Inventory entities carry no cost/fee/fine/deposit field at all), paid service-provider compensation (M13's
   `eServiceProviderRateOfPayType` is thematically similar but has zero code connection — and M13's own
   rate-of-pay write paths are themselves unimplemented stubs), or direct fee-for-service billing to students/
   departments for accommodations (exam proctoring, interpreter/captioning pass-through, alt-format
   production costs — plausible by field shape alone, zero corroborating evidence). **Ask accessibility-office
   staff directly: does UVic bill anyone, for anything, through Clockwork, ever? [Deduplicated: the same
   underlying question, with its DB-layer confirmation, is restated as `PROGRESS.md` Open questions log item
   31; include that item's `[CONFIRMED via Phase 4 DB export, 2026-11-04]` addendum as context even though
   the "no table exists" half is resolved — the "what was this ever meant to bill" half it opens with is
   still open.]**
   *Context: M23 module file, Open question 2 (with its sub-bullets on Inventory/M14 and Service
   Providers/M13 being ruled out as confirmed connections), **and** `PROGRESS.md` Open questions log item 31
   ("What was `Invoicing` ever meant to bill... Phase 4's DB export is the only way left to check whether
   invoice/payment-shaped tables even exist with real data in them. **[CONFIRMED via Phase 4 DB export...]**
   no invoice/payment/billing/taxrule/taxamount-shaped table exists anywhere in the live schema... Billing/
   Invoicing is confirmed dead at every layer — code, UI, and now schema."), **and** the closing "Summary of
   open `[NEEDS-HUMAN]` items" section of `PROGRESS.md` which restates the same open question alongside M15.*
3. **Was this ever wired up in an older version of Clockwork and then deliberately stripped down to
   entities + interfaces during a refactor** (leaving orphaned scaffolding), **or was it always aspirational
   and never built further than this?** The clean, consistent five-interface shape (one manager per entity,
   consistent `OperationContext` base) weakly favors "started and abandoned" over "never begun," but this is
   a guess, not a finding.
   *Context: M23 module file, Open question 4.*

   *(M23 module Open question 3 is excluded here — it is itself explicitly marked "**RESOLVED by Phase 4**"
   with no remaining open sub-part, unlike question 2's addendum.)*

---

## Part 2 — Bug register baseline (already-documented, VERIFIED)

Pulled from `synthesis/improvement-opportunities.md` §1/§5/§6, cross-checked against each module file's own
"Pain points and improvement ideas" section for anything not already folded into the synthesis doc (found
several; marked below). All entries here are pre-existing findings from the governing project, repeated for
completeness of the register — Part 3 is where this pass's new work is.

### M21 — from `improvement-opportunities.md` §6

1. **ClockWorkAudit's accommodation-letter check renders a real PDF mail-merge using a hardcoded dummy
   `PersonId=1`** every time it runs, touching real data if that id is a real person. Evidence:
   `AuditHandlers.AccommodationLetters`. **VERIFIED** (re-confirmed directly in Part 3 below, exact line cited).
2. **`eAppointmentModifiedItemType` defines far more change-types than `AppointmentLogDAO` ever persists**
   (5 of 11 `changed_*` columns tracked) — a date/time move or no-show mark is invisible to every history
   viewer. Evidence: `AppointmentLogDAO.LogAppModifications`. **VERIFIED** (re-confirmed directly in Part 3,
   exact SQL text cited).
3. **9 of 10 `MarkedForDeletionImplementations` type-handler classes don't implement their own interface** —
   the factory's cast would throw `InvalidCastException` for any of them. Evidence:
   `MarkedForDeletionFactory.GetInstance`. **VERIFIED** (re-confirmed in Part 3, with a refinement: the
   factory itself has zero callers anywhere).
4. **The generic `ModificationHistoryItem` mechanism is used by exactly one entity** out of ~1,375 in the
   domain model, and even that usage is never displayed in the web UI. **VERIFIED** (not re-traced this
   pass; module doc's own citation stands).
5. **Both Snapshot export mechanisms** (SQL-script and binary) **are fully built at the DAO/Core layer but
   have no WCF contract, UI, or job trigger anywhere**. **VERIFIED** (spot-checked `SnapshotDAO.cs` in this
   pass; parameterized SQL confirmed, no new defect found beyond what's documented).

### M21 — additional items from the module file's own Pain points section, not folded into the synthesis doc

6. **`ClockWorkAudit`'s SMTP check hardcodes a TechnoPro-owned destination address** (`admin@clockworks.ca`)
   rather than a configurable one — if this check is ever actually run by an institution, it silently emails
   the vendor every time. Evidence: `AuditHandlers.Smtp`. **VERIFIED** (exact lines cited in Part 3).
7. **`MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem`/`UnExemptMarkedForDeletionItem` and essentially
   all of `MarkedForDeletionJobDAO` execute literally empty SQL command-text strings** — not merely
   unimplemented (which fails loudly), but silently "successful" no-ops. **VERIFIED** (module doc's own
   citation; not re-opened this pass).
8. **Even the one semi-complete type handler (`ExamFiles`) can only find/mark candidates** (and only for 2
   of its 5 possible rule types) — "move to temp" and "permanently delete" are unimplemented stubs, so no
   code path in this product can ever actually reclaim storage. **VERIFIED** (re-confirmed directly in Part
   3, with its own additional new defect found on top).
9. **Two independent, un-synchronized copies of the same appointment-history SQL query exist**
   (`LegacyAppointmentDAO.LoadAsAppointmentModifiedHistory` reached via WCF; `ClockWorkAPI.HistoryLog` called
   directly in the WinForms tier) — a future fix applied to one would silently not apply to the other. A
   **third**, richer, independent reconstruction (`AppointmentHistoryManager.LoadAppointmentChangeLog`) exists
   alongside both, with no WCF contract of its own. **VERIFIED** (module doc's own citation).
10. **`AppointmentHistoryDAO`'s "who made this change" attribution is a nearest-timestamp match within a
    2-second window** between two tables with no foreign key between them — fragile under clock skew,
    latency, or near-simultaneous edits by different staff. **VERIFIED** (module doc's own citation).

### M22 — from `improvement-opportunities.md` §6

1. **Four independent, uncoordinated code paths write the identical `misc` table**
   (`MiscCodeDAO`/`MiscTableSettingsDAO`/`Misc.MiscDAO`/inline SQL in `SessionDAO`). **VERIFIED** (re-traced
   in full in Part 3 below — all 4 confirmed, plus a genuine race condition demonstrated, which is new work).
2. **`Group.LicensingProductName` and the server-startup "CAL" license cache are both loaded/declared but
   have no confirmed enforcement point** — license enforcement is largely vestigial/decorative. **VERIFIED**
   (not re-traced this pass; module doc's own citation stands; also Part 1 Open question 6 above).
3. **`CacheClusterFull`'s name promises a distributed cache; the actual implementation
   (`CacheStorageManager`) is a single in-process `Dictionary`** with no cross-instance coordination.
   **VERIFIED** (not re-traced this pass).
4. **Server connection info comes from the Windows registry rather than the database or a config file** — an
   unusual, easy-to-miss deployment dependency. **VERIFIED** (re-traced in full in Part 3 below — exact
   registry path now nailed down, plus a severe unhandled-crash bug found on top, which is new work).

### M22 — additional items from the module file's own Pain points section, not folded into the synthesis doc

5. **Five total settings/config mechanisms (four real + one misleadingly-named lookup helper) with no shared
   abstraction, naming convention, or admin surface** make "where would this config value live" genuinely
   hard to answer from source alone — independently validated by three *other* modules' Phase 2 passes
   (M09/M16/M20) each referencing "the modern Setting catalog" without being able to place it until M22
   traced it. **VERIFIED** (module doc's own citation).
6. **The multi-access "someone else is editing" warning mechanism appears non-functional in practice**
   because it depends on `IMessaging`, which M09 confirmed has no server-side implementation at all — the
   advisory dialog likely never appears today, leaving concurrent edits to silently last-write-win.
   **VERIFIED at the code level** (the transport's absence is independently confirmed; whether this matters
   to UVic in practice is Part 1's Open question 5 above). *(Note: §1 Security findings and §6 both carry
   this module's "two ad hoc raw-SQL re-auth admin pages" finding already — not repeated here as "missing
   from synthesis" since it is already present, just filed under §1 rather than the §6 M22 subsection.)*

### M23 — from `improvement-opportunities.md` §6

1. **`InvoiceItem.Quantity` is captured but never used in any cost calculation** — both `Subtotal()` and
   `TotalCostWithTaxes()` would ignore it entirely if this module were ever exercised. **VERIFIED** (module
   doc's own citation; module confirmed dead at every layer so this is a latent/moot defect, not a live one).
2. **The whole module should be treated as a reference sketch of a plausible shape only**, never exercised
   end-to-end — untested assumptions (single currency, no refund/void/credit-note concept) should be
   revisited, not inherited, if the institution wants real billing in a rebuild. **VERIFIED** (module doc's
   own citation).

### M23 — additional items from the module file's own Pain points section, not folded into the synthesis doc

3. **`TaxRule`/`TaxAmount` address tax jurisdictions by bare array index** with no corresponding lookup of
   what index N means (no `TaxJurisdictionId`, no name, no code) — "multi-slot tax calculation," not true
   multi-jurisdiction tax calculation. **VERIFIED** (module doc's own citation; moot in practice since the
   module is unreachable at every layer).
4. **`InvoicePayment.PaymentId` is a plain `int`, not a navigation property to `Payment`**, unlike every
   other relationship in the same small file set (`Invoice.Items`, `Invoice.InvoicePayments`,
   `Payment.Payments` are all typed collections) — an inconsistency to resolve before any rebuild. **VERIFIED**
   (module doc's own citation; moot in practice for the same reason).

---

## Part 3 — New findings (interface/implementation tracing)

Per the plan's calibration example (`UnivDataAccessManager` → `UnivDataAccessDAO`), this section opens the
concrete implementation classes behind M21/M22 interfaces and reads them like a debugger, not a black box.
Time was concentrated on M21 and M22 as instructed; M23 gets a confirmation-only check at the end.

### M21 findings

#### F1. `ClockWorkAuditManager.ExecuteAudit` — exact reflection/dispatch mechanics (file+method citation, as requested)

`Common.Core.ClockWorkAudit/ClockWorkAuditManager.cs`, private `ExecuteAudit(eClockWorkAuditType, ClockWorkAuditTypeAttribute)`
(lines 47-72): builds the type name `"TechnoPro.Common.Core.ClockWorkAudit.AuditHandlers.{AuditType}"`,
`Type.GetType(text)`, `Activator.CreateInstance(type, new object[] { this.OpContext })`, casts to
`IClockWorkAuditHandler`, calls `.ExecuteAudit()` — all inside one `try/catch (Exception ex)` that turns
*any* failure (type not found, constructor failure, the handler's own logic throwing) into a single
synthetic `AuditCheck("Basic audit handler execution failed", eAuditStatus.Failed, ...)`. **VERIFIED.**

#### F2. The dummy-identity pattern recurs in exactly two sibling handlers, not literally as `PersonId=1` but as the same design shape

Grepped all 12 files in `Common.Core.ClockWorkAudit/AuditHandlers/` for hardcoded identity-shaped literals.
Within `AccommodationLetters.cs` itself, the `PersonId = 1` trick (line 74, inside a
`MailMergeContextWithCustomDictionary.Context`) is used **once**, reused across the loop over every template
in the "accommodations" group — it does not recur a second time *within that same class*. But the broader
pattern — fabricate a plausible-looking identifier and feed it into a live subsystem call, not a passive
read — recurs in two other handlers:

- **`AuditHandlers/Smtp.cs`, `ExecuteAudit()` (lines 32-88)**: hardcoded `From`/`To` both set to the literal
  `"admin@clockworks.ca"`, then a real `EmailManager.SendEmail(new TPMailMessage{...})` call — an actual
  outbound email is sent every time this check runs (subject `"ClockWork Audit Test Email"`, body `"Test"`).
  **VERIFIED**, exact lines cited (this is the precise citation for the already-documented SMTP pain point).
- **`AuditHandlers/DataSyncReports.cs`, `ExecuteAudit()`/`CheckDataSyncReport()` (lines 40-144)**: five
  separate checks each hardcode a dummy identity value — `studentno="1234567"` (three checks) and
  `username="technopro"` (one check) — as literal `ReportParameter`s, then call
  `IReportManager.ExecuteReport2(rid, ..., parameters)` against whichever report id the institution has
  configured for `SETTING_DataSync_BatchImportReportId`,
  `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase`,
  `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase`,
  `SETTING_ReportNumberToRunForImportingStudentCourses`, and
  `NOTETAKINGB_ReportIdToRetreiveNotetakerStudentNumberFromUsername`. **VERIFIED** that fabricated input
  drives a real, generically-extensible report execution exactly as `AccommodationLetters` drives a real
  mail-merge. **UNVERIFIED** whether any of these specific reports (by design, several are literally
  *import* reports) perform writes keyed off the dummy student number/username when actually invoked —
  that depends on each report's configured steps, which is M18/M19 territory and wasn't traced this pass; it
  is flagged here as a plausible, non-trivial extension of the already-confirmed
  "diagnostic checks have live side effects" finding, not a confirmed write.
- Ruled out as a false lead: `LoginSettings.cs` lines 60/87 (`int num = 1; ... array[num] = text2;`) looked
  like a candidate on first grep but are plain array indices, unrelated to any identity trick. Checked and
  dismissed.

#### F3. `MarkedForDeletionFactory.GetInstance` — exact cast mechanics, PLUS: this factory has zero callers anywhere, PLUS a second, distinct failure mode the module doc didn't separate out

`Common.Core/TechnoPro/Common/Core/MarkedForDeletion/MarkedForDeletionFactory.cs`, `GetInstance` (lines
12-30): builds `"TechnoPro.Common.Core.MarkedForDeletion.MarkedForDeletionImplementations.MarkedForDeletion" + job.MarkedForDeletionType.ToString()`,
`Type.GetType(text2)`, and if non-null, `(MarkedForDeletion_Base)Activator.CreateInstance(type)` — this
literal cast is what throws `InvalidCastException` for any of the 9 stub classes (confirmed one of them,
`MarkedForDeletionStudents.cs`, is exactly `public class MarkedForDeletionStudents { }` — no base class, no
interface). **VERIFIED**, precise citation.

**Refinement of the existing finding**: a repo-wide grep for `MarkedForDeletionFactory`/`.GetInstance(`
returns exactly one hit — the factory's own definition file. **Nothing anywhere in this decompile calls
this factory.** Read `MarkedForDeletionItemManager.cs` and `MarkedForDeletionJobManager.cs` in full to
confirm: neither references `MarkedForDeletionFactory`, and `MarkedForDeletionJobManager`'s three
orchestration methods (`ExecuteAllActiveMarkedForDeletionJobs`, the private
`FigureOutNewItemsThatShouldBeMarkedForDeletionNow`, `ExecuteMarkedForDeletionJob`) are all bare
`throw new NotImplementedException();` — the layer that conceptually *should* call the factory to dispatch
per-type handlers doesn't exist yet either. So the InvalidCastException scenario is not merely "would throw
if ever dispatched" — it is unreachable from any confirmed call path in this codebase, full stop.
**VERIFIED.**

**A second, distinct failure mode, not previously separated out**: `eMarkedForDeletionType` has 11
non-`Unknown` values; only 10 implementation classes exist (the module doc already notes `Exams` has no
handler class at all, distinct from `ExamFiles`, which does). For `Exams` specifically, `Type.GetType(...)`
returns `null` (the class literally doesn't exist to find), and `GetInstance`'s own `bool flag = type == null`
branch returns **`null`**, not an exception. This is a *different* bug shape than the InvalidCastException
the other 9 types would hit: a hypothetical future caller that dispatches on `Exams` and doesn't null-check
the result would get a `NullReferenceException` on its *next* call instead of an `InvalidCastException` on
*this* one. **VERIFIED** by reading the exact method body; useful precision for anyone who eventually wires
the orchestration layer back up.

#### F4. `MarkedForDeletionExamFiles` — the one handler that does implement its interface correctly still has its own bug, and confirms the "constructs then abandons" detail precisely

`Common.Core/.../MarkedForDeletionImplementations/MarkedForDeletionExamFiles.cs`:

- `FigureOutNewItemsToBeMarkedForDeletion(MarkedForDeletionJob job, bool runInProductionMode)` (lines 22-75):
  for `RuleType.AfterCourseEndDate`, calls `examFileManager.LoadExamFileIdsWhereCourseEndDateIsInThePast(job.NumDays)`
  (an `int`, safe). For `RuleType.EntryOrCreationDate`, calls
  `examFileManager.LoadExamFileIdsOlderThanDate(job.CutoffDate.Value)` — **an unchecked `.Value` on a
  nullable `DateTime?`**. `MarkedForDeletionJob.CutoffDate` is documented (and typed) as optional
  (`DateTime?`, "absolute threshold alternative to `NumDays`"). If a job is ever configured with
  `RuleType=EntryOrCreationDate` but `CutoffDate` left null, `.Value` throws `InvalidOperationException`
  ("Nullable object must have a value"). This *is* caught by the method's own
  `catch (Exception ex2) { return new MarkItemsForDeletionResult { ErrorMessage = ex2.ToString() } }` — so it
  degrades to a result object rather than crashing the caller — but the "error message" a caller would see is
  a raw exception dump/stack trace, not a clean "CutoffDate is required for this rule type" validation
  message. **VERIFIED** — new defect, distinct from the already-documented InvalidCastException issue, found
  by reading the one handler the task asked whether "actually works." Answer: partially — it has genuine
  discovery logic unlike its 9 empty siblings, but that logic has its own unvalidated-precondition bug, and
  (per the next two methods) still can't complete the lifecycle even when discovery succeeds.
- `MoveMarkedItemsToTemp(MarkedForDeletionJob job, bool runInProductionMode)` (lines 78-82): `IMarkedForDeletionArchiveManager markedForDeletionArchiveManager = new MarkedForDeletionArchiveManager(base.OpContext); throw new NotImplementedException();` — confirms, with exact line citation, that the manager is constructed and then the method throws without ever calling anything on it. **VERIFIED.**
- `DeleteTempItems(...)` (lines 85-88): bare `throw new NotImplementedException();`. **VERIFIED.**

#### F5. `MarkedForDeletionArchiveManager.MoveExamFilesToArchives` — exact empty-body citation

`Common.Core/TechnoPro/Common/Core/MarkedForDeletion/MarkedForDeletionArchiveManager.cs`, lines 29-31:
```
public void MoveExamFilesToArchives(IList<int> examIds)
{
}
```
Confirmed literally empty — no `NotImplementedException`, no logging, nothing. **VERIFIED**, precise
citation (fulfils the task's "find the exact files/methods for all three" ask alongside F3/F4).

#### F6. `AppointmentLogDAO` — exact SQL confirmed, PLUS a new no-exception-handling finding

`Common.DAO.Impl/Common/DAO/Impl/Appointments/AppointmentLogDAO.cs`:

- `LogAppModifications(int AppointmentId, eHowModifiedCode howModifiedCode, eAppointmentModifiedItemType modifiedItems)`
  (lines 27-54): the literal upsert SQL only ever sets `changed_room`, `changed_memo`, `changed_attendees`,
  `changed_cancelled`, `changed_icons` (5 of 11 columns) and coalesces via
  `DATEDIFF(s,datemodified,getdate())<=2` — both numbers (5 columns, 2-second window) confirmed exactly
  against the module doc's claim, with the literal SQL text now on record. **VERIFIED.**
- **New finding**: neither `LogAppModifications` nor `LogAppModificationsPreChangeCommitted` (lines 57-68)
  has *any* try/catch — both call `databaseLayer.ExecuteNonQuery(...)` directly with no exception handling
  of any kind, unlike the defensive pattern seen elsewhere in this project's audit-adjacent code (e.g.
  `ClockWorkAuditManager.ExecuteAudit`'s catch-all). Per the module doc, `LogAppModificationsPreChangeCommitted`
  is called *directly, synchronously, in-transaction* from 10+ appointment-mutating Core managers across
  M05/M06/M07/M08/M10. Because there is no isolation between this "write a pre-change audit snapshot" side
  effect and the primary business operation it accompanies, a transient failure writing to
  `archive_appointments` (lock timeout, deadlock, constraint violation) would propagate up and abort the
  *entire* appointment create/update/cancel/delete call, not just fail to log it. **VERIFIED** (read the
  full class; confirmed zero try/catch anywhere in it) — a concrete failure-coupling risk the module doc's
  black-box-level treatment of `IAppointmentLog` didn't surface.

#### M21 mapping note

`Common.Core/TechnoPro/Common/Core/Data/DataMaintenanceManager.cs` (one of the task's suggested M21 source
paths) is **not** an M21 concern — it implements `IDataMaintenanceManager`/`LoadAssignmentsForStaffDropList`/
`ReassignStaffDropList`, which is the staff drop-list caseload-reassignment tool already attributed to
**M03** (`PROGRESS.md` module checklist and Open questions log item 6, "`IDataMaintenance`"). Confirmed by
reading the file; not investigated further here since it's out of this group's assigned scope. Flagged as a
mapping deviation in the final summary.

---

### M22 findings

#### F7 (headline). Registry-missing-value handling: the module doc's "returns null if either value is missing" is, traced to its caller, an unhandled server-bootstrap crash, not a silent misconfiguration

Full exact registry path, nailed down precisely:
`HKLM\Software\TechnoPro\ClockWorkServer Application\<VirtualDirectory>\{TcpHostname, HttpHostname, TcpPort,
HttpPort, IdentityDNS, CertificatePublicKey, CertificateSubjectName, CertificateThumbprint, IISVersion}`,
always read/written through the `KEY_WOW64_32KEY` view (`Common.Win32/RegistryHelper.cs`), regardless of the
hosting process's actual bitness.

- `Common.Core/TechnoPro/Common/Core/ClockWorkServerConnection/ClockWorkServerConnectionInfoManager.cs`,
  `GetClockWorkServerConnectionInfo()` (lines 32-117): returns `null` for the *entire* object if the
  `TcpHostname`/`HttpHostname` string reads come back null/empty. **VERIFIED**, confirms the module doc's
  claim with the exact file/method.
- Underlying `Common.Win32/RegistryHelper.cs`, private `ReadRegistry<T>` (lines 258-273): if any subkey in
  the path is missing, or the final value name doesn't exist, **silently returns `default(T)`** — no
  exception, no log entry. For the two `int`-typed reads (`TcpPort`/`HttpPort`), which
  `GetClockWorkServerConnectionInfo()` never null/zero-checks, a simply-absent registry value resolves to
  `0` with zero indication anything is wrong — a non-null connection-info object carrying a bogus port
  number. **VERIFIED.**
- **The actual bug, fully traced across two files**: `ClockWorkServer.Core.Impl/ServerExecutingContext.cs`,
  `InitServerConnectionInfo()` (lines 275-308) calls `GetClockWorkServerConnectionInfo()` and *immediately*
  dereferences the result (`clockWorkServerConnectionInfo.VirtualDirectory`, `.Certificate`, `.HttpHostname`,
  `.HttpPort`, `.TcpHostname`, `.TcpPort`, `.IISVersion`, `.IdentityDNS` — lines 294-301) with **no null
  check whatsoever**. `InitServerConnectionInfo()` is called from `Init()` (line 264), which has no
  try/catch around any of its five initialization steps. `Init()` itself is called from two places, neither
  wrapped in a try/catch: the constructor's DB-connectivity-success branch (`ServerExecutingContext()`, line
  129) and the 30-second DB-retry timer's elapsed callback (`CheckDatabaseConnectivity()`, line 380).
  **If the registry's `TcpHostname`/`HttpHostname` values are ever missing for the configured virtual
  directory** — a fresh install before the installer populates them, a manually deleted registry value, or a
  virtual-directory-name/registry-subkey mismatch — **server bootstrap crashes with an unhandled
  `NullReferenceException`**, either preventing the constructor from ever completing, or (worse) throwing
  unhandled inside a `System.Timers.Timer` elapsed-event callback on a ThreadPool thread, which in a hosted
  IIS/ASP.NET process is a notoriously dangerous place for an unhandled exception to surface. **VERIFIED**,
  traced end-to-end across `ClockWorkServerConnectionInfoManager.cs` and `ServerExecutingContext.cs` with
  exact line numbers. This directly answers and corrects the task's own framing (registry-missing →
  "silently misconfigure" was the hypothesis to check): the actual behavior is a crash, not a silent
  misconfiguration.

#### F8. Two independent implementations resolve the same `SETTING_ClockWorkServer_PreferredBindingType` setting with two different fallback defaults and two different scopes

- `ServerExecutingContext.InitServerConnectionInfo()` (`ClockWorkServer.Core.Impl/ServerExecutingContext.cs`,
  lines 284-291): reads with **hardcoded `WhoAmI=0`**; on empty/unparseable, defaults to
  **`eBindingType.NetTcpBinding`**. This is the value the server actually boots with and caches process-wide
  (`cClockWorkServerPreferredConnectionInfo`).
- `ClockWorkServerConnectionInfoManager.GetClockWorkServerPreferedBindingType()`
  (`Common.Core/.../ClockWorkServerConnection/ClockWorkServerConnectionInfoManager.cs`, lines 256-267): reads
  with **the caller's own `OpContext.WhoAmI`** (not hardcoded); on empty/unparseable, defaults to
  **`eBindingType.Unspecified`**. This is exposed through `GetClockWorkServerInfo()` →
  `ClockWorkServerInfo.PreferredBindingType`, callable independently, per-request, by any caller with an
  `OperationContext`.

If the underlying setting is ever unset or unparseable, a client asking "what binding should I use?" via
`GetClockWorkServerInfo()` could be told `Unspecified`, while the server already bootstrapped itself
assuming `NetTcpBinding` — two independently-maintained reimplementations of the identical "resolve this
one setting" logic that have silently drifted to disagree with each other, with no shared helper between
them. **VERIFIED**, both exact method bodies read.

#### F9. The four `misc`-table writers: confirmed exact sites, confirmed genuine race condition (not merely "could theoretically race" — the schema has no PK to even catch it), plus one more inconsistency found along the way

All four, precisely:

1. `Common.DAO.Impl/Common/DAO/Impl/UserSettingsPermissions/MiscCodeDAO.cs`, `SaveMiscCodeValue`/
   `SaveMiscCodeValueAsync` (lines 90-115): `"IF EXISTS(SELECT misccode FROM misc WHERE misccode=@misccode) UPDATE ... ELSE INSERT ..."`.
2. `Common.DAO.Impl/Common/DAO/Impl/Settings/MiscTableSettingsDAO.cs`, `SaveMiscSettingValue` (lines 49-57),
   SQL text in `QueryStorageMiscTable.cs` (`QI_MISC_SETTING_VALUE`, line 12): identical
   `IF EXISTS(...)...ELSE INSERT...` shape, parameterized as `@code`/`@value`.
3. `Common.DAO.Impl/Common/DAO/Impl/Misc/MiscDAO.cs`, `Save` (lines 30-38): `"if not exists(select 1 from misc where misccode=@misckey) ... insert ... else ... update ..."`.
4. `Common.DAO.Impl/Common/DAO/Impl/LookupCourses/SessionDAO.cs`, `SetSessionChooserDefaultValue` (lines
   34-46): identical shape, hardcoded `misccode=1135` — confirmed this is the live backing store for
   `ClockWorkClientStartup.SessionChooserDefaultValue` (CW-M22-003's bootstrap payload field).

**Race condition — VERIFIED, with a concrete mechanism**: all four use the identical unguarded
check-then-act pattern, with **no transaction wrapping** and (per the module doc's own live-schema export)
**no primary key or unique constraint on `misc.misccode`**. Two concurrent writers targeting the same
`misccode` — whether two threads hitting the same DAO, or two of the four *different* DAOs ever targeting
the same code number — can both pass the `EXISTS` check before either commits its `INSERT`, and because
there is no uniqueness constraint, the second `INSERT` does not fail with a duplicate-key error the way it
would on a properly-keyed table: it just silently succeeds, leaving **two live rows for the same
`misccode`** with potentially different `miscstring` values. Every subsequent single-row read
(`MiscCodeDAO.LoadMiscCodeValue`'s `ExecuteQueryReader`+`.Read()`, `MiscDAO.GetValue`'s `ExecuteScalar`) then
returns whichever of the ambiguous duplicate rows the query plan happens to surface first — non-deterministic
from the application's point of view, and nothing ever cleans up the duplicate. This is a stronger claim than
"could race" — the lack of a PK means a race doesn't just risk an error, it risks silent, permanent,
undetectable duplication. **VERIFIED.**

**Additional, independent defect found while reading these**: `MiscTableSettingsDAO.SaveMiscSettingValue`
declares its `@code` parameter as `DbType.String` —
`this.DatabaseManager.GetParameter("@code", DbType.String, code)` — even though `code` is a C# `int` and the
sibling read method `LoadMiscSettingValue` correctly declares the identical parameter as `DbType.Int32` for
the same `misccode` column. **VERIFIED** as an inconsistency between two methods of the same class against
the same int column; **UNVERIFIED** whether this actually causes a runtime failure versus being silently
tolerated by the ADO provider's own int→string coercion (not executed to confirm either way) — flagged as a
real, found inconsistency with an honestly-hedged severity.

#### F10 (headline). Encryption: a confirmed-live hardcoded shared TripleDES key, a dormant hardcoded AES passphrase, a dead retry path, two silent-failure sentinel values, and two parsers that disagree on whether AES is even reachable

This is the most severe cluster found this pass, directly in the family the task asked to check for
(alongside M01's fail-open plaintext-password fallback and M14's hardcoded-true license check).

**F10a — `TripleDES()` parameterless constructor: a hardcoded, shared, static key — and this path is
CONFIRMED LIVE, not theoretical.**
`EncryptionClassLibrary/TripleDES.cs`, lines 36-45:
```
public TripleDES()
{
    this.key = new byte[] { 253, 112, 200, 23, 1, 145, 221, 98, 89, 12, 14, 56, 19, 230, 101, 71, 201, 231, 4, 32, 154, 245, 123, 1 };
    this.iv = new byte[] { 1, 59, 131, 251, 210, 187, 26, 59 };
}
```
A literal 24-byte key and 8-byte IV, hardcoded in the shared `EncryptionClassLibrary` assembly. Traced the
call chain and confirmed this is reachable in production, not dead code:
`EncryptionClassLibrary/EncryptionFactory.cs`'s one-argument `GetEncryption(EncryptionType)` overload (no
password) routes `EncryptionType.TripleDES_192bit`/`TripleDES_128bit` straight to `new TripleDES()`. This
exact one-arg call is made as a **field initializer** — so it runs on every instantiation — in both:
- `Common.ClientManager.Core/ClientManager/Core/ClockWorkServerConnection/ClockWorkClientConnectionInfoClientManager.cs:357`:
  `private readonly IEncryption StaticEncryption = EncryptionFactory.GetEncryption(EncryptionType.TripleDES_192bit);`
- `Common.DAO.Impl/Common/DAO/Impl/ClockWorkClientConnectionInfo/ClockWorkClientConnectionInfoDAO.cs:16`: the
  identical pattern.

Both classes are, in turn, confirmed instantiated by real production infrastructure:
`ClockWorkServer.Client.Configuration/WCFClientConfigManager.cs` (WCF client bootstrap configuration),
`Common.ClientManager.Core/.../ClockWorkServerConnectionsClientManager.cs` (server-connection discovery), and
`Common.Core.Updates/ClockWorkServerUpdateExecuter.cs` (the auto-update mechanism). **This means every
Clockwork desktop client's connection-info encryption, and the update-executor's use of the same, relies on
a single static key baked into a DLL that ships to every installation — anyone who decompiles
`EncryptionClassLibrary.dll` (trivial; this is exactly how this finding was made) obtains the complete key
material for every Clockwork installation everywhere, with zero per-institution variation.** **VERIFIED**,
full call chain cited.

**F10b — `AESEncryption()` parameterless constructor: the same anti-pattern, for AES-256 — found hardcoded,
but its one-arg live-caller could not be confirmed this pass.**
`EncryptionClassLibrary/AESEncryption.cs`, lines 34-41: a hardcoded ~150-character literal passphrase
(`"]sBnQM)jj$K<wd]Ry_Ep'Uf_..."`) is fed into `EncryptionFactory.GetBytes(text, 32)`/`GetBytes(text, 16)` to
derive both the AES-256 key and the IV. Reachable via the same one-arg
`EncryptionFactory.GetEncryption(EncryptionType.AES_256bit)` overload. A repo-wide grep for every call site of
`EncryptionFactory.GetEncryption(` found no caller invoking the one-arg overload with `EncryptionType.AES_256bit`
specifically (the only one-arg caller found anywhere uses `TripleDES_192bit`, covered in F10a) — **VERIFIED**
that the hardcoded passphrase exists in shipped code; **UNVERIFIED/likely-dormant** that it is actually
invoked anywhere in this decompile today. Flagged because (a) the secret is real and extractable regardless
of current reachability, and (b) nothing structurally prevents a future caller from using this constructor
or overload.

**F10c — the same hardcoded-salt pattern one level down, in key derivation itself.**
`EncryptionClassLibrary/EncryptionFactory.cs`:
- `GetBytes(string password, int nBytes)` (lines 74-79): PBKDF2 (`Rfc2898DeriveBytes`) using the hardcoded
  literal salt `Encoding.ASCII.GetBytes("Cl0ckW0rk Ent3rpr1$3")` — shared by every installation that derives
  an AES key from an actual per-institution password (the normal, non-F10b path:
  `Databases/DatabaseLayer.cs:43/73`, `Common.DAO.Snapshot/SnapshotDAO.cs`, `LicenseKeyDAO.cs`, all use the
  two-arg overload with a real password, but *still* run that password through this hardcoded-salt
  derivation). Also derives the key and IV from the identical password+salt stream, rather than using an
  independent, random IV. **VERIFIED.**
- `GetBytesLegacy(string password, int nKeyBytes, int nBlockBytes)` (lines 82-93): used for the TripleDES
  variants; an even weaker hardcoded salt, the literally sequential `{0,1,2,3,4,5,6,7}`, fed through the
  obsolete `PasswordDeriveBytes` API (SHA-1, 1000 iterations). **VERIFIED.**

**F10d — dead retry logic that silently turns decryption failures into `""`.**
`Common.DAO.Impl/Common/DAO/Impl/Encryption/LegacyEncryptionDAO.cs`, `DecryptData` (lines 48-80): on any
exception from `batchDecryptor.Decrypt(bytes)`, the `catch` block logs the error via `CWLogger.Logger.Error`
and **re-fetches a fresh `IBatchDecryptor` into the local `batchDecryptor` variable — then never calls it
again.** Execution falls straight through to `text = ""`. The re-fetch is complete dead code; the clear
intent (fetch a fresh decryptor, presumably to retry once) was never finished. Any decryption failure (key
rotation, corrupted ciphertext, algorithm mismatch) silently becomes an empty string, indistinguishable from
"this field was legitimately blank" — for fields including `PrivateNote`, `RecommendedToStudentButDeclinedDetail`,
and `TextForLetter` (sensitive accommodation/counseling-adjacent free text, per the method's own DTO shape).
**VERIFIED**, exact lines cited; this is the same code-smell family as the calibration example's
`ExecuteScalar`-silently-coerces-to-0 pattern, now found concretely in this module's own Encryption layer as
the task specifically asked to check.

**F10e — two more silent "fake success" sentinels in the same area.**
`EncryptionClassLibrary/BaseEncryptionClass.cs` (the common base class): unoverridden `Decrypt(string)`/
`Decrypt(byte[])` return `""`, `Encrypt(string)` returns `null`, by design (lines 39-48) — the same
silent-empty-value-on-failure shape as F10d, one layer up. `EncryptionClassLibrary/TripleDES.cs`, `Decrypt`
(lines 98-133): a three-level fallback (normal decrypt → no-padding retry → single-byte "repair" retry for
ciphertext exactly one byte short of a block multiple) that, if *all three* fail, returns the literal string
`".?."` rather than throwing or returning null — a different flavor of the identical "silent, innocuous-
looking fake value on total failure" anti-pattern, found a third time in this same area. **VERIFIED.**

**F10f — two independent string→`EncryptionType` parsers have drifted apart; one has no path to AES at all.**
`EncryptionClassLibrary/BaseEncryptionClass.cs`, static `ParseEncryptionType(string)` (lines 51-79): handles
`"tripledes_128bit"`/`"tripledes_192bit"`/`"tripledes_192bit_randomiv"` explicitly; **any other string —
including the literal `"aes_256bit"` — falls through to the `else` default of `EncryptionType.TripleDES_192bit`.**
There is no code path in this method that can ever produce `EncryptionType.AES_256bit`. The sibling
`EncryptionClassLibrary/Adapters/EncryptionTypeAdapter.cs`, extension method `ParseEncryptionType(this string)`
(lines 9-54), *does* correctly map `"aes_256bit"` → `EncryptionType.AES_256bit` — so the two parsers,
living in the same assembly, disagree on the same input. **VERIFIED**, both method bodies read in full. A
third, independent inline reimplementation of the identical logic exists in the legacy report engine
(`Common.DAO.Reports.Impl/Legacy/ReportFunction.cs`, lines 1557-1578 — M18 territory, noted here only as a
cross-reference, not re-investigated) and reproduces the same AES-blind-spot default-to-`TripleDES_192bit`
behavior. Within this pass's M21/M22 scope, the only confirmed *callers* of the broken
`BaseEncryptionClass.ParseEncryptionType` are itself and the two `ReportFunction.cs` copies (M18's engine) —
**VERIFIED** that the inconsistency exists in checked-in code; **UNVERIFIED/out of scope** whether any M22
call path specifically (as opposed to M18's) ever reaches it with a live "aes_256bit" configuration string.

#### F11. ConnectionString storage — confirms a second, independent registry subtree; ruled out a plaintext-credential concern after checking rather than assuming

`Common.DAO.Impl/Common/DAO/Impl/ConnectionString/ClockWorkConnectionStringDAO.cs`: `CreateConnectionString`/
`UpdateConnectionString`/`GetConnectionString`/`GetConnectionStringList`/`AssignConnectionString` all go
through the same `RegistryHelper` as F7/F8, under a **separate** subtree:
`HKLM\Software\TechnoPro\Connections\ConnectionStrings\<name>` and
`HKLM\Software\TechnoPro\Connections\ApplicationConnections\<appId>`. This confirms the "config lives in the
registry" pattern is broader than the single call-out in the module doc (server connection info *and*
named-connection-string routing both live there, as two independent registry subtrees using the identical
`RegistryHelper.ReadRegistry<T>` silently-defaults-on-missing behavior documented in F7). **VERIFIED.**

Checked, rather than assumed, whether this specific DAO stores credentials in plaintext in the registry (the
module doc's own data-model table groups `ClockWorkConnectionString` with `DbConnectionInfo` as entities that
"carry... credential fields"): read
`Common.Public/TechnoPro/Common/Public/Entities/ConnectionString/ClockWorkConnectionString.cs` in full — its
only fields are `Name`, `Server`, `InstanceName`, `Port`, `BindingType`; no username/password field exists on
this specific class, and `ToString()` (lines 124-134) only serializes those five fields. **This specific
entity/DAO pair is not a plaintext-credential-storage issue** — the module doc's grouping applies to
`DbConnectionInfo` (a different, not-read-this-pass class), not to this one. Reported as a checked-and-ruled-
out finding rather than an asserted one, per the task's evidence standard.

#### M22 scope note

Per the task's own prioritization, `Common.Web.Deploy`/`Common.Web.Deploy.ClientUpdater`/
`Common.Web.Deploy.ClientUpdaterService`/`Common.Security` were not deep-traced this pass — triage pointed
at Registry/misc-race/Encryption as the highest-yield targets (confirmed: F7 and F10 are both severe,
confirmed-live findings), and the time budget was spent there instead, consistent with "triage first, then
deep-read the highest-risk subset."

---

### M23 — confirmation only, as instructed

Ran a fresh repo-wide, case-insensitive grep for any class matching `*Invoice*Manager`, `*Payment*Manager`,
`*Billing*`, or `*TaxRule*` across the entire solution (not just the files already cited in the module doc).
**Result: zero implementing classes found anywhere.** The only match at all is the already-documented dead
entity file itself, `Common.Public/TechnoPro/Common/Public/Entities/Invoicing/TaxRule.cs` — no manager, DAO,
service, or WCF class of any kind. **This re-confirms, directly and independently, the module doc's
"0 of 15 interface operations have any implementing class anywhere in the decompile" claim.**

**Nothing new was found for M23 this pass — stating this explicitly per instructions rather than padding
the report.** The module was already fully traced in Phase 2 and independently reconfirmed dead at the live-
database-schema layer in Phase 4; there is no deeper "concrete implementation" layer to open for a module
with zero implementing classes, so the interface-to-implementation tracing method this pass used for M21/M22
has no object to apply to here.
