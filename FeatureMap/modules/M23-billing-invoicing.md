# M23: Billing/Invoicing

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/Invoicing` (all 9 files read in full),
`Common.ICore/ICore/Invoicing` (all 5 manager interfaces read in full — one more than Phase 1's domain
inventory anticipated: `IPaymentManager`/`IPaymentItemManager` in addition to the three it named),
`Common.ICore/Common.ICore.csproj` (confirms exactly these 5 files are compiled, nothing else).
Repo-wide `Grep` sweeps (case-sensitive namespace match `using TechnoPro.Common.Public.Entities.Invoicing`,
and separately for the literal strings `Invoic`, `Billing`, `PaymentManager`, `InvoiceManager`,
`RateOfPay`/`eServiceProviderRateOfPayType`) across `Common.Core`, `Common.Core.Mappers`, `Common.DAO`,
`Common.DAO.Impl`, `Common.Unity`, `ClockWorkServer.Contracts` (all ~3226 files), `ClockWorkServer.Common.Services.Impl`,
`ClockWorkServer.Client.Services`, `ClockWorkWeb` (394 files), `ClockWorkController`, `ClockWorkWebAPI`,
`ClockWorkAPI` (155 files), `DynamicScreens`, `ReportFunctions`. Also read `Common.Public/.../Entities/BusinessBase.cs`
and `Common.DataStructure/Money/*.cs` (the two shared base types every Invoicing entity depends on) to confirm
they are generic infrastructure, not Invoicing-specific. Cross-checked `FeatureMap/modules/M13-service-providers.md`
(for `eServiceProviderRateOfPayType`/`SPRateOfPayType`, a differently-named, differently-modeled concept with
no code path connecting it to this domain) and `FeatureMap/modules/M14-altformat-inventory.md` plus the raw
Inventory entity files (`Common.Public/.../Entities/Inventory*`, 22 files) for any cost/fee/price field that
might feed an invoice (none found).
Coverage: 9/9 entity files traced in full; 5/5 `Common.ICore` manager-interface files traced in full; 0 of 17
interface operations (corrected from 15) have any implementing class anywhere in the decompile (0 of 17 mapped to a working
business-logic/DAO/WCF/UI path — this *is* full coverage of the domain, because there is nothing further
to trace).

## Purpose

On paper, this domain models billing a party (student or department, inferred from field shapes — never
confirmed) for a service: an itemized `Invoice` made of `InvoiceItem`s pointing at reusable `InvoicableItem`
catalog entries, optionally taxed per-item via a bitmask `TaxRule` against a shared jurisdiction `TaxAmount`
table, paid off by one or more `Payment`s (cash/credit card/cheque) whose `PaymentItem`s are applied against
one or more invoices via `InvoicePayment` link rows. `[CODE]`/`[INFERRED]`

**In practice, this module does nothing in the running application.** Every finding below points the same
way: a complete, internally-consistent entity model and a matching five-interface business-logic contract
exist in source, but there is no implementing class, no data-access code, no WCF exposure, no UI, and no
reference from any other module anywhere in this 255-folder decompile. This is the most thoroughly
unimplemented feature found across all 23 modules — more so than M13's `ServiceProvider`/SP-model (which at
least has `NotImplementedException` stub classes wired through real WCF contracts) because here even the
stub layer is missing. `[CODE]`

**Phase 4 live-database confirmation**: a full export of the live production schema (`data-model/db-export/
01-tables-and-columns.csv` and `04-all-procedures-views-functions.csv`) settles this at the data layer too —
**no table, view, procedure, or function anywhere in the database matches `invoice`/`payment`/`billing`/
`taxrule`/`taxamount`** (case-insensitive search across all object names). The one surviving hit anywhere
near this domain is a small lookup table, `PaymentMethods` (`PaymentMethodID` int identity PK,
`PaymentMethodTitle` varchar(50); 3 rows) — but it belongs to a completely different, non-`Invoicing` table,
`WorkshopFeesPaid` (M07 Workshops' schema, FK `WorkshopFeesPaid.howPaid -> PaymentMethods.PaymentMethodID`),
not to anything in this module's entity set. `WorkshopFeesPaid` itself has 0 rows in production and the only
code reference to it found in this decompile (`Common.DAO.Impl/AppointmentsCalendar/AppointmentDAO.cs`) is a
generic list of tables to clean up when an appointment is deleted, not a fee-collection feature — so this is
not a hidden, working billing mechanism either, just a second, unrelated, equally-unused schema artifact.
Net result: **this confirms the module is unimplemented at every layer — C#, WCF, UI, and live database
schema — not merely "removed" or "turned off" at the data layer; it was designed in code but never
provisioned in the database, the same pattern M15 found independently for its `Vets` model.**
`[CODE: live schema export]`

## Actors and roles

No actor interacts with this module today, because nothing exposes it. Inferred from field shapes only,
had it been built out:
- **Staff (inferred)** — `Invoice.WhoEntered` and `Payment.WhoCollected` are both typed `PersonBase`, the
  same base type used for Clockwork staff/person records elsewhere — suggesting a staff user would have
  created invoices and recorded payment collection. `[INFERRED]`
- **Student or department (inferred, unconfirmed)** — no field on any Invoicing entity names a payer/billed
  party at all (no `BilledTo`, `StudentId`, `DepartmentId`, etc.) — so even the inferred "who is this invoice
  for" is `[NEEDS-HUMAN]`.
- **System/job** — no scheduled job, batch process, or report step anywhere in the decompile references any
  Invoicing type. `[CODE]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M23-001 | *(Built, zero callers)* Create/delete invoice; add payment to invoice; close invoice | — | `IInvoiceManager` declares `CreateInvoice`, `DeleteInvoice`, `AddPayment`, `UpdateInvoiceClosed` — a full interface signature exists, but no class anywhere implements `IInvoiceManager`, so none of these operations can run. | `[CODE]` `Common.ICore/ICore/Invoicing/IInvoiceManager.cs`; zero implementing-class hits repo-wide | [CODE] |
| CW-M23-002 | *(Built, zero callers)* Create/update/delete a billable catalog item | — | `IInvoicableItemManager.CreateInvoicableItem/UpdateInvoicableItem/DeleteInvoicableItem` — same pattern: interface only, no implementation. | `[CODE]` `IInvoicableItemManager.cs` | [CODE] |
| CW-M23-003 | *(Built, zero callers)* Attach/remove a payment against a specific invoice | — | `IInvoicePaymentManager.CreateInvoicePayment(invoiceId, payment)/DeleteInvoicePayment` — links a `Payment` to an `Invoice` via `InvoicePayment`; interface only, no implementation. | `[CODE]` `IInvoicePaymentManager.cs` | [CODE] |
| CW-M23-004 | *(Built, zero callers)* Create/update/delete a standalone payment | — | `IPaymentManager.CreatePayment/UpdatePayment/DeletePayment` — interface only, no implementation. | `[CODE]` `IPaymentManager.cs` | [CODE] |
| CW-M23-005 | *(Built, zero callers)* CRUD + load line items within a payment | — | `IPaymentItemManager.CreatePaymentItem/UpdatePaymentItem/DeletePaymentItem/LoadPaymentItemById/LoadPaymentItemsByPaymentId` — the only manager with any read operations at all; still interface-only, no implementation. | `[CODE]` `IPaymentItemManager.cs` | [CODE] |
| CW-M23-006 | *(Entity-only, self-contained)* Outstanding-balance and taxed-cost calculation logic | System (if ever called) | The only genuine "business logic" that exists in this domain lives directly on the entity classes, not in a manager: `Invoice.TotalAmountDue` sums each item's `CostWithTaxes` minus payments already applied; `InvoicableItem.CostWithTaxes` delegates to `TaxRule.Calculate`, which multiplies cost by only the tax-jurisdiction percentages flagged "on" in a per-item boolean bitmask against a shared `TaxAmount` percentage list. This is real, working, self-consistent code — it is simply never invoked by anything outside its own class hierarchy. | `[CODE]` `Invoice.TotalAmountDue`, `InvoicableItem.CostWithTaxes`, `TaxRule.Calculate`, `TaxAmount.Calculate/GetTaxAmountsOnlyForUseTaxItems` | [CODE] |

No feature in this module has a confirmed live caller. All six rows above represent code that exists but
cannot run in the shipped application as decompiled — there is no DI/Unity registration, no DAO, no WCF
service manager, and no UI page that could ever invoke any of these interfaces.

## Business rules

1. An invoice's outstanding balance is zero once it has a `DateClosed`; otherwise it is the sum of every line
   item's taxed cost minus the sum of every linked payment's `AmountPaidToThisInvoice`. `[CODE]` `Invoice.TotalAmountDue`.
2. Tax calculation is per-item, not per-invoice: each `InvoicableItem` carries its own `TaxRule` (a bitmask of
   which jurisdictions in the shared `TaxAmount` percentage table apply to it), so two items on the same
   invoice can be taxed under different jurisdiction combinations. `[CODE]` `InvoicableItem.TaxInfo`, `TaxRule`.
3. `TaxAmount` and `TaxRule` are positional/index-based (a tax jurisdiction is "slot N" in a list, matched by
   array index between the two classes), not keyed by a named jurisdiction id or code — so this is "multi-slot
   tax calculation," not true multi-jurisdiction tax calculation with named jurisdictions (no `TaxJurisdiction`
   entity, no jurisdiction name/code/rate-effective-date anywhere). `[CODE]`/`[INFERRED]` — the shared
   `TaxAmount` list that assigns meaning to each slot index is never populated or read by anything, so even
   this interpretation is unconfirmed. `[NEEDS-HUMAN]`
4. A payment can be split across multiple `PaymentItem`s, each with its own `ePaymentMethod` (`Cash`,
   `CreditCard`, `Cheque`) and amount — i.e. one payment transaction can record a mixed-method payment (part
   cash, part cheque). `[CODE]` `Payment.Payments: IList<PaymentItem>`, `Payment.TotalPaid`.
5. A single payment can be applied across multiple invoices (`InvoicePayment.PaymentId` + `AmountPaidToThisInvoice`
   is a many-to-many link with its own allocated amount), not a strict one-payment-one-invoice model.
   `[CODE]` `InvoicePayment`.
6. None of rules 1–5 can currently execute end-to-end in the shipped system: there is no code path that
   constructs an `Invoice`/`Payment` graph from persisted data (no DAO), so these calculation rules are
   dead code reachable only by unit tests or future callers that do not exist in this decompile. `[CODE]`/`[INFERRED]`

## Data model

| Entity | Key fields | Meaning | Required | Notes |
|---|---|---|---|---|
| `InvoicableItem` | `InvoicableItemId` (=`Id`), `Title`, `Description`, `Cost` (`Money`), `TaxInfo` (`TaxRule`) | A reusable billable line-item definition (a catalog entry: "what can be charged"). | — | Constructor defaults `TaxInfo = new TaxRule()`, `Cost = new Money(0)`. `[CODE]` |
| `Invoice` | `InvoiceId` (=`Id`), `DateEntered`, `InvoiceDate`, `WhoEntered` (`PersonBase`), `DateClosed` (nullable), `Items` (`IList<InvoiceItem>`), `InvoicePayments` (`IList<InvoicePayment>`) | One billing document. | — | `TotalAmountDue` computed, not persisted. `[CODE]` |
| `InvoiceItem` | `InvoiceItemId` (=`Id`), `Item` (`InvoicableItem`), `Quantity` | One line on an invoice, referencing a catalog item. | — | `Quantity` is not actually multiplied into `Subtotal()`/`TotalCostWithTaxes()` in the code read — both delegate straight to `Item.Cost`/`Item.CostWithTaxes`, ignoring `Quantity` entirely. `[CODE]` (see Pain points). |
| `InvoicePayment` | `InvoicePaymentId` (=`Id`), `PaymentId` (plain `int`, not a navigation property), `AmountPaidToThisInvoice` (`Money`) | Many-to-many link: how much of a given payment was allocated to this invoice. | — | `[CODE]` |
| `Payment` | `PaymentId`, `DatePaid`, `WhoCollected` (`PersonBase`), `Payments` (`IList<PaymentItem>`) | One payment transaction, possibly split across methods. | — | `TotalPaid()` computed. `[CODE]` |
| `PaymentItem` | `PaymentItemId` (=`Id`), `AmountPaid` (`Money`, nullable), `PaymentMethod` (`ePaymentMethod`) | One method/amount slice of a payment. | — | `[CODE]` |
| `TaxRule` | indexer `this[int index]` over a private `IList<bool> UseTaxes` | Per-item bitmask of which tax-table slots apply. | — | Not a persisted-looking entity (no `Id`, doesn't extend `BusinessBase`); looks like a value object embedded in `InvoicableItem`. `[CODE]` |
| `TaxAmount` | indexer `this[int index]` over a private `IList<decimal> TaxPercentages`, `Count` | Shared list of tax percentages by slot index. | — | Also not a persisted-looking entity; no code anywhere constructs a populated, meaningful `TaxAmount` (every call site seen is `TaxAmount.GetTaxAmountsOnlyForUseTaxItems`/`Calculate`, operating on whatever is passed in — nothing supplies real data). `[CODE]` |
| `ePaymentMethod` | enum | `Cash`, `CreditCard`, `Cheque`. | — | **Name collision**: a completely unrelated `ClockWorkAPI.ServiceProviders.ePaymentMethod` and a third `ClockWorkWebAPI.ClockWorkAPIReplacement.ePaymentMethod` exist elsewhere in the decompile (service-provider timesheet payment methods, M13), sharing only the name — already flagged from the M13 side in `modules/M13-service-providers.md`. `[CODE]` |

All nine classes derive from or depend only on two pieces of shared, generic infrastructure also used
throughout the rest of Clockwork, not anything Invoicing-specific: `TechnoPro.Common.Public.Entities.BusinessBase<T>`
(generic `Id`-based equality base class) and `TechnoPro.Common.DataStructure.Money` (currency-aware money
value type). `[CODE]`

No database table names were found for this domain in code — there is no DAO, so no SQL text exists anywhere
to confirm or infer physical table names. **Resolved by Phase 4 live-schema export**: no such tables exist
in production either (`invoice`, `invoiceitem`, `payment`, `paymentitem`, `invoicableitem`, `taxrule`,
`taxamount` — none present under any capitalization). `[CODE: live schema export]`

### Entity <-> table mapping

| Entity (C#) | Expected table (by convention) | Live DB status | Evidence |
|---|---|---|---|
| `InvoicableItem` | `InvoicableItem`/`invoicableitem` | Not present | `[CODE: live schema export]` |
| `Invoice` | `Invoice`/`invoice` | Not present | `[CODE: live schema export]` |
| `InvoiceItem` | `InvoiceItem`/`invoiceitem` | Not present | `[CODE: live schema export]` |
| `InvoicePayment` | `InvoicePayment`/`invoicepayment` | Not present | `[CODE: live schema export]` |
| `Payment` | `Payment`/`payment` | Not present | `[CODE: live schema export]` |
| `PaymentItem` | `PaymentItem`/`paymentitem` | Not present | `[CODE: live schema export]` |
| `TaxRule` | `TaxRule`/`taxrule` | Not present | `[CODE: live schema export]` |
| `TaxAmount` | `TaxAmount`/`taxamount` | Not present | `[CODE: live schema export]` |
| `ePaymentMethod` (this module's enum) | — | No matching table; the live `PaymentMethods` lookup table (3 rows) belongs to `WorkshopFeesPaid` (M07), not this domain — naming similarity only, no code or FK connection to anything in `Invoicing` | `[CODE: live schema export]` |

Every row above is "not present," confirming the entity model has no live backing at all — this table exists
only to make that confirmation explicit and auditable, not to show real mappings.

```mermaid
erDiagram
    INVOICE ||--o{ INVOICEITEM : "line items"
    INVOICEITEM }o--|| INVOICABLEITEM : "catalog reference"
    INVOICE ||--o{ INVOICEPAYMENT : "payments applied"
    INVOICEPAYMENT }o--|| PAYMENT : "allocated from (by PaymentId, not a navigation property)"
    PAYMENT ||--o{ PAYMENTITEM : "method/amount slices"
    INVOICABLEITEM ||--|| TAXRULE : "per-item tax bitmask"
    TAXRULE }o..o{ TAXAMOUNT : "matched by slot index, never populated"
```

**None of the seven entities above exist as tables in the live database** `[CODE: live schema export]` — this
diagram documents the C#-only entity graph exactly as designed; it has no live-database counterpart to
reconcile against, unlike every other module's ER diagram in this spec.

## Statuses and state machines

- **`ePaymentMethod`** (`TechnoPro.Common.Public.Entities.Invoicing`): `Cash`, `CreditCard`, `Cheque`. `[CODE]`
  No state machine: nothing transitions an invoice or payment through statuses — there is no `eInvoiceStatus`,
  `ePaymentStatus`, or similar enum anywhere in this domain. An invoice's only "state" is the presence/absence
  of `DateClosed` (open vs. closed), handled as a nullable date comparison, not an enum. `[CODE]`

## Workflows

None confirmed — there is no code path (manager implementation, DAO, WCF operation, UI page, or job) that
constructs, persists, or displays an `Invoice`/`Payment` graph anywhere in this decompile. The only
"workflow" that can be described is the pure-calculation chain that would run *if* something supplied data:
`InvoicableItem.CostWithTaxes(taxes)` → `TaxRule.Calculate(cost, taxAmount)` → `TaxAmount.GetTaxAmountsOnlyForUseTaxItems`
→ `TaxAmount.Calculate(amount)`, rolled up by `InvoiceItem.TotalCostWithTaxes` and summed by
`Invoice.TotalAmountDue`, netted against `InvoicePayment.AmountPaidToThisInvoice`. `[CODE]`

## Notifications and documents

None found. No email template, mail-merge, or letter anywhere in the decompile references any Invoicing
type or an invoice/payment/receipt concept by name. `[CODE]`

## Permissions and settings

None found. No permission key, settings-catalog entry, or DynamicForms field references `Invoic`, `Payment`
(in this module's sense), `TaxRule`, or `TaxAmount`. There is nothing to gate because there is no reachable
operation. `[CODE]`

## Integrations and jobs

None found. No Hangfire job (`Common.Core.Jobs`), no report step (`eFunctionType`), no data-sync mechanism
(M19), and no external system touches this domain. `[CODE]`

## DB objects referenced

None, confirmed at both layers. No DAO exists for this domain, so no SQL text, stored procedure, view, or
table name was ever observed in code — and the Phase 4 live-database export confirms no `invoice`/`payment`/
`billing`/`taxrule`/`taxamount`-shaped table, view, procedure, or function exists in production either
(`data-model/db-export/01-tables-and-columns.csv`, `04-all-procedures-views-functions.csv`, both searched
case-insensitively for every name in this module's entity list). The only nearby object, `PaymentMethods`
(3 rows: `PaymentMethodID` PK, `PaymentMethodTitle`), is not this module's — it is FK'd only from
`WorkshopFeesPaid` (M07 Workshops' schema; 0 rows; referenced in code only by a generic appointment-deletion
cleanup list in `AppointmentDAO.cs`, not a fee-collection feature). `[CODE: live schema export]`

## UI entry points

None found. No WinForms screen (`ClockWorkAPI`, `DynamicScreens`), no web page or control
(`ClockWorkWeb`, any `Common.UI.Web.*`), and no report dialog (`ReportFunctions`) references any Invoicing
type. Layout = [NEEDS-HUMAN] is moot here: there is no screen to describe.

## Open questions [NEEDS-HUMAN]

1. **Is Billing/Invoicing used by UVic (or any TechnoPro customer) at all, through any mechanism outside this
   decompile?** Everything found points to this being source-complete-but-never-wired-up scaffolding, and
   this is now confirmed at the database layer too (see below) — but still confirm with TechnoPro/staff
   whether invoicing happens through an entirely separate system (e.g. the university's own financial/ERP
   system billing lab fees, deposits, or replacement costs for lost equipment) and Clockwork's `Invoicing`
   entities were an abandoned attempt to bring that in-house.
2. **What was this actually meant to bill?** The data model does not say. Plausible candidates considered and
   ruled out as *confirmed* connections (no shared code, no shared enum, no shared table-name evidence):
   - **Equipment loans (M14, Inventory)** — `InventoryLoan`/`InventoryProduct`/`InventoryReservation` carry
     no cost, fee, fine, deposit, or price field anywhere in their 22 entity files; nothing suggests overdue
     or lost-equipment billing was ever modeled, in Invoicing or elsewhere. `[CODE]`
   - **Paid service providers (M13)** — `eServiceProviderRateOfPayType` (`Unknown`/`PerHour`/`Stipend`/`Volunteer`)
     and the current model's `SPRateOfPayType` lookup table describe *how a provider is compensated*, but
     no code anywhere constructs an `Invoice`/`Payment` from a provider's rate of pay, and M13's own deep
     dive found the entire rate-of-pay-bearing `ServiceProviderApplication`/`SPApplication` write paths are
     themselves unimplemented stubs. The connection is thematic only, not a code dependency. `[CODE]`
   - A third real possibility — direct fee-for-service billing to students or academic departments for
     accommodations (e.g. exam proctoring fees, interpreter/captioning costs passed through, printing/
     alt-format production costs) — fits the generic shape (`InvoicableItem.Title`/`Description`/`Cost`) at
     least as well as the other two, but has zero corroborating evidence either. `[INFERRED]`
   - **Refined by Phase 4 live-schema evidence**: the live database does show one genuine, independent
     attempt at fee collection somewhere in Clockwork — `WorkshopFeesPaid` (M07 Workshops: `amountPaid`,
     `datePaid`, `whoCollected`, `howPaid` FK to `PaymentMethods`) — but it has 0 rows in production and its
     only code reference is a generic cleanup list, not a working feature. So the honest live-evidence
     answer is still "no confirmed billing happens anywhere in Clockwork today," but it is worth knowing the
     institution evidently considered charging a fee for workshops specifically, independently of this
     `Invoicing` domain, and never turned that on either. `[CODE: live schema export]`
   Ask accessibility-office staff directly: does UVic bill anyone, for anything, through Clockwork, ever?
3. **RESOLVED by Phase 4.** No matching database tables exist in the live Clockwork SQL Server database for
   `invoice`/`invoiceitem`/`payment`/`paymentitem`/`invoicableitem`/`taxrule`/`taxamount`, under any
   capitalization (`data-model/db-export/01-tables-and-columns.csv`, cross-checked against
   `04-all-procedures-views-functions.csv` for views/procs/functions too — none found). This settles
   question 1 at the data layer: Billing/Invoicing is unimplemented in the live database just as thoroughly
   as in the code, service layer, and UI — not removed, never provisioned. `[CODE: live schema export]`
4. **Was this ever wired up in an older version of Clockwork** and then deliberately stripped down to
   entities + interfaces during a refactor (leaving orphaned scaffolding), or was it always aspirational and
   never built further than this? The clean, consistent five-interface shape (one manager per entity,
   consistent `OperationContext` base) suggests deliberate design rather than a quick stub, which weakly
   favors "started and abandoned" over "never begun" — but this is a guess. `[INFERRED]`

## Pain points and improvement ideas

*(Observations from the code only — this module is not live, so these are about the artifact found in
source, not about any running behaviour UVic experiences today.)*

1. **`InvoiceItem.Quantity` is captured but never used in any cost calculation.** Both `InvoiceItem.Subtotal()`
   and `InvoiceItem.TotalCostWithTaxes()` return `Item.Cost`/`Item.CostWithTaxes(taxes)` directly, with no
   multiplication by `Quantity` anywhere in the read code — a line item billed for quantity 5 would compute
   the same total as quantity 1. If this had ever gone live, it is a billing-correctness bug. `[CODE]` observation.
2. **`TaxRule`/`TaxAmount` address tax jurisdictions by bare array index with no corresponding lookup of what
   index N means** (no `TaxJurisdictionId`, no name, no code) — a rebuild that wants real multi-jurisdiction
   tax support should model jurisdictions as first-class rows with stable ids, not positional slots matched
   by convention between two otherwise-unrelated lists. `[CODE]` observation.
3. **`InvoicePayment.PaymentId` is a plain `int`, not a navigation property to `Payment`**, unlike every other
   relationship in this same small file set (`Invoice.Items`, `Invoice.InvoicePayments`, `Payment.Payments`
   are all typed collections) — an inconsistency that would need resolving before this could be safely
   rebuilt. `[CODE]` observation.
4. **If a rebuild wants genuine billing/invoicing for the accommodations office** (candidate use cases:
   accommodation-related service fees, equipment deposits/fines, interpreter/captioning cost pass-through —
   see Open questions), this module should be treated as a *reference sketch of a plausible shape*, not as
   a foundation to extend — it has never been exercised end-to-end, so its untested assumptions (one
   currency, no invoice status enum beyond open/closed-by-date, no payment-method-specific validation, no
   refund/void/credit-note concept) should all be revisited rather than inherited. `[INFERRED]` recommendation.
