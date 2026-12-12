# M14: Alternative format and inventory

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{AlternativeFormat,Inventory}` (all 44 + 23
files read), `Common.ICore/ICore/{AlternativeFormat,AlternativeFormat/BookSearch,Inventory}` (all 9 + 11 interfaces
read), `Common.Core/TechnoPro/Common/Core/{AlternativeFormat,AlternativeFormat/BookSearch,AlternativeFormat/Adapters,Inventory,Inventory/Adapters}`
(all 14 + 12 manager classes read in full), `Common.DAO/DAO/{AlternativeFormat,Inventory}` (interfaces
existence-checked), `Common.DAO.Impl/Common/DAO/Impl/{AlternativeFormat,Inventory}` incl. `QueryStorage/*`
(DAO impls read for business-rule-relevant methods; full SQL/stored-proc text grepped for every table and
`sp_*` name), `Common.Barcode/ProductBarcodeAdapter.cs`, `Common.Core.GoogleBooks` (existence-confirmed per
Phase 1, not re-read), `Common.Web.Security/Authorization/Requirement/Inventory/*` (all 6 files read),
`ClockWorkWeb/TechnoPro/ClockWorkWeb/Areas/AlternateFormat/**` (all 44 files enumerated; all 5 `Infrastructure`
gate attributes and `AlternateFormatHomeController`/`StudentConfidentialityAgreementController`/
`MessageHandlerController` read in full, the other 4 controllers read for action-method surface and
representative bodies), `Common.Core.Mailmerging.MailMergingManager.cs` (grepped for `Inventory*`/`Media*`
mail-merge codes), `Common.Core.Jobs` (grepped, no hit), `Common.ClientManager.Core/ClientManager/Core/Inventory`,
`Common.Rest.ClientManager.Core/Inventory`, `ClockWorkAPI`, `DynamicScreens`, `ReportFunctions` (all
existence/caller-searched for Inventory and AlternativeFormat, confirmed no hits beyond the Area above).
Cross-referenced (not re-read in depth): M01 (`People`/`Group`/`eCoreGroup`), M03 (`ConfidentialityAgreement`),
M04 (`AccommodationsManager`/`AccommodationData`), M05/M09 (`PointOfContact`), M16 (`DynamicForms`), M17
(`MailMergingManager`, mail-merge document generation), M18 (`ReportManager`/`eRunStatusStep`), M21
(`MarkedForDeletion`).
Coverage: all 9 `AlternativeFormat`-domain WCF service contracts and all 12 `Inventory`-domain WCF service
contracts traced to their manager methods; every manager method in both domains enumerated; all enums listed
in full; every stored procedure and table name referenced by both domains' DAO layers extracted by full-text
grep (not sampled).

## Purpose

This module covers two accessibility-office operations that are organizationally adjacent in Clockwork (same
`eClockWorkModules`/settings-prefix family, same decompile folders) but functionally unrelated: **(1)
alternative-format production** — converting course textbooks and materials into accessible formats (Braille,
e-text, audio, large print, etc.) for students with print-related disabilities, from student request through
in-house/volunteer/vendor conversion to delivery — and **(2) assistive-technology equipment inventory** —
cataloguing, loaning, and reserving physical loanable equipment (e.g. FM systems, recorders, magnifiers) to
students and staff. `[CODE]`/`[INFERRED]`

The single most important architectural finding of this module is a sharp split in how "done" each half is.
Alternative format has a genuinely live, fully-built **student-facing** self-service web portal
(`ClockWorkWeb/Areas/AlternateFormat`), but its entire **staff-facing** half (job creation/assignment, status
tracking, volunteer/vendor/publisher management) — despite being completely implemented down to the SQL — has
**no UI caller found anywhere in this decompile** (web, WinForms, or reports). Inventory goes one step further:
**neither half** has a UI caller — the whole catalog/product/loan/reservation feature is a complete,
production-quality WCF+Core+DAO stack (implemented in all three client-connection modes: WCF-through-server,
REST, and local) with zero confirmed consumer. See "Open questions" and "Pain points" below. `[CODE]`

**Phase 4 update (live DB export, 2026-11-04) sharpens — and in one place inverts — this picture.** Inventory's
data is confirmed live and real, not a theoretical unused stack: `InventoryV2_Product` holds 142 rows and
`InventoryV2_ProductSnapshot` holds 852 audit rows, most recently modified 2026-04-07 (~7 months before this
export); plus a light but real transaction history (3 loan transactions covering 5 product-loans, all now
returned; 1 reservation; 33 categories across 2 catalogs; 19 locations; 16 attached-file records). Zero
code-side UI callers plus real, recently-touched data means Inventory is almost certainly managed through a
client outside this decompile (most likely the missing WinForms desktop host — see "Open questions"), not dead
code; it needs a replacement UI in any rebuild, not a removal. **Alternative format's data tells the opposite
story**: every one of its 19 live tables except the admin-configured `AlternativeFormat_MediaJobStatus` lookup
(21 rows, presumably seeded during setup) has **zero rows** — no `MediaContent`, `StudentMediaRequest`,
`MediaJob`, `Vendor`, or `Publisher` row has ever existed in this production database, despite a complete,
polished, student-facing portal. So while Alternative Format is the half with a found UI and Inventory is the
half with none, the row counts suggest Inventory is the half that is actually *used* day to day, and
Alternative Format — UI and all — may never have been used in production at all. See "Open questions".
`[CODE: 06-row-counts.csv, 07-last-modified-dates.csv]`

## Actors and roles

- **Student** — searches the alt-format catalog, submits requests for course materials in an accessible
  format, uploads proof-of-purchase receipts when required, downloads completed files from "My Files". Gated
  behind four stacked MVC authorization filters (registered student → has the alt-format accommodation → has
  signed the module's confidentiality agreement → module is licensed). `[CODE]`
- **Accessibility-office staff ("in-house" producer)** — implied owner of `MediaJob`/`StudentMediaRequest`
  approval, job-status changes, and proof-of-purchase accept/reject; the proof-of-purchase accept operation
  explicitly checks the caller is Staff-core-group. **No screen was found that a staff member would use for
  any of this** (see Purpose). `[CODE]`/`[NEEDS-HUMAN]`
- **Alternate-format volunteer** (`AlternateFormatVolunteer`) — a `Staff`-type person record tagged with the
  group title `"MediaVolunteer"` (reused People/Group mechanism from M01, not a separate account type);
  assigned to `MediaJob`s and logs working hours against them. `[CODE]`
- **Vendor / Publisher contact** — not system users; `MediaVendor`/`MediaPublisher` are address-book-style
  records (name/phone/email/address/notes) referenced by a job or a catalog entry when conversion or original
  content is sourced externally. `[CODE]`
- **Inventory admin** — a per-user flag (`SETTING_Inventory_IsInventoryAdmin`) or general ClockWork admin
  (`PeopleGroupManager.IsAdmin`); can see/manage every catalog, create/update/delete products, categories, and
  catalogs. `[CODE]`
- **Inventory user (non-admin staff)** — restricted to the catalogs listed in their own
  `SETTING_Inventory_AllowedCatalogIds` (defaults to catalog id `1` if the setting was never set); can
  search/loan/reserve products inside those catalogs only. **No UI caller found for this role either.** `[CODE]`
- **Borrower** (`InventoryLoan.LoanedTo`/`InventoryReservation`'s implicit recipient) — any `PersonBase`
  (student or staff); not necessarily a disability-services client — the entity model places no restriction on
  who a product can be loaned to. `[CODE]`/`[INFERRED]`
- **System/job** — no scheduled job specific to either sub-domain was found (`Common.Core.Jobs/ExecutingJobs`
  grepped, zero hits for `Media`/`Inventory`), despite DAO-level support for overdue-loan and job-due-date
  queries (see Pain points). `[CODE]`

## Features

### Alternative format

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M14-001 | Catalog search by course (equivalent-courses aware) | Student, staff | Searches already-catalogued `MediaContent` for a given `lucourseid`; two SQL variants exist — the standard `...UsingEquivalentCoursesAlt` and a per-institution `...UsingEquivalentCoursesAlt_UserDefined`, chosen by setting `SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction`. Lets a request for one course surface material already converted for a cross-listed/equivalent course, avoiding re-conversion. | `MediaContentManager.GetMediaContentMatching/LoadMediaContentByCourse`; `sp_AlternateFormat_SearchMediaContentUsingEquivalentCoursesAlt(_UserDefined)`, `sp_AlternateFormat_MediaContentByCourseUsingEquivalentCoursesAlt(_UserDefined)` | [CODE] |
| CW-M14-002 | Catalog search by ISBN / title / publisher / category / free text | Student, staff | Direct lookups against the local catalog. | `MediaContentManager.LoadMediaContentByISBN/ByTitle/ByPublisher/ByCategory`; `sp_AlternateFormat_MediaContentByISBN/ByTitle/ByPublisher/ByCategory` | [CODE] |
| CW-M14-003 | External book search (Google Books) | Student | `GoogleBookSearchProvider` (Phase 1 finding) maps Google Books API hits into `EBookSearchResult`, used when the local catalog has no match. | `BookSearchProviderFactory.GetBookSearchProvider(eBookSearchProviderName.Google)` | [CODE] |
| CW-M14-004 | External book search (institution-defined "School Book Provider") | Student | **Second external search provider, not previously identified**: not a real vendor API — it runs a staff-configured Reports-engine report (id in setting `SETTING_AlternateFormat_SchoolBookSearchProviderReportId`), passing `searchtext`/`isbn`/`externalid` as report parameters, and maps the report's result-set columns (`externalid,isbn,authors,publisher,publisheddate,summary,title,url,thumbnailurl`) into `EBookSearchResult` rows. Lets a university wire its own bookstore/library catalog into the search without code changes. | `SchoolBookSearchProvider` (`Common.Core.AlternativeFormat.BookSearch`), connects to M18 (`IReportManager.ExecuteReport2`) | [CODE] |
| CW-M14-005 | Combined/filtered book search | Student | `BookSearchManager` fans a search out to one, both, or neither external provider per `eBookSearchProviderType` (`ExternalOnly`=Google, `LocalOnly`=SchoolBookProvider, `All`=both); ID/ISBN lookups short-circuit on first hit. | `BookSearchManager.SearchForVolumes/GetVolumeByISBN/GetVolumeById` | [CODE] |
| CW-M14-006 | New catalog entry creation (by student or staff, on demand) | Student, staff | If neither the local catalog nor an external search has the title, a new `MediaContent` record is created inline as part of submitting a request, auto-creating the publisher too if it's new. Also auto-fetches and caches a thumbnail image async. | `StudentMediaRequestManager.CreateStudentMediaRequest` → `MediaContentManager.CreateMediaContent`; `sp_AlternateFormat_CreateMediaContent` | [CODE] |
| CW-M14-007 | Per-category custom metadata via Dynamic Forms | Staff (catalog data entry) | Each `eMediaContentCategory` value (AlternateTextBook/AudioFile/VideoFile/CoursePack/Document/Article/Exam/Other) maps via `[DynamicFormSetting]` to a configurable Dynamic Form setting key, connects to M16 — but not each to its *own* key: only `AlternateTextBook`/`AudioFile`/`VideoFile`/`CoursePack` have distinct keys (`SETTING_AlternativeFormat_<Category>DynamicFormId`); `Document`/`Article`/`Exam`/`Other` are all tagged with the same key as `CoursePack` rather than having their own. | `eMediaContentCategory`, `DynamicFormSettingAttribute` | [CODE] |
| CW-M14-008 | Shopping-cart style request submission | Student | Student builds a multi-item cart (`PendingRequestsCart`, session-scoped) across multiple browse/search sessions, then submits it as one `StudentMediaRequest` containing N `MediaContentRequestedInfo` lines (one per book+format). | `PendingRequestsCartController` (`Index`/`Index_Post`/`AddContentToCart`/`RemoveAllFromConfirmation`), `StudentMediaRequestManager.CreateStudentMediaRequest` | [CODE] |
| CW-M14-009 | Format-eligibility restriction by accommodation | Student | If setting `ALTERNATEFORMAT_AllowStudentsToSelectPreferredFormatTypeWhenSubmittingAltFormatRequest` is on, the formats a student may pick are filtered by a JSON setting (`ALTERNATEFORMAT_Accommodation_to_FormatTypes_Mappings`, an array of `{AccommodationControlId, AltFormatTypes[]}`) matched against the student's actual accommodations for that course — connects directly to M04. | `StudentMediaRequestManager.GetAllowedMediaContentFormatsForStudentToRequest` | [CODE] |
| CW-M14-010 | Proof-of-purchase requirement and upload | Student | A `MediaContent`/request can require the student to prove they bought the original textbook (`ProofOfPurchaseRequired`); student uploads a receipt file (`ProofOfPurchaseInfo`, stores raw bytes + filename/extension). | `StudentMediaRequestManager.UploadProofOfPurchase(Async)`; `sp_AlternateFormat_UploadProofOfPurchase`; global toggle `SETTING_AlternateFormat_MediaContentRequireProofOfPurchase` | [CODE] |
| CW-M14-011 | Proof-of-purchase accept / reject | Staff only | Accept requires the acting person to resolve to a `Staff`-core-group `PersonBase` (silently no-ops otherwise); accepting or rejecting cascades a status change to every request line sharing that same book (see state machine). Reject only works if no one has accepted yet. | `StudentMediaRequestManager.AcceptProofOfPurchaseReceipt/RejectProofOfPurchaseReceipt` | [CODE] |
| CW-M14-012 | Student request status list / "My Files" | Student | Paginated, term-filtered list of the student's own past/active requests and of their completed, downloadable files. | `StudentRequestsController.List`, `StudentFilesController.List/GetStudentMediaContentFilesAsync` | [CODE] |
| CW-M14-013 | Confidentiality agreement gate (per module) | Student | Reuses the generic confidentiality-agreement mechanism (M03) parameterized by `eClockWorkModules.Alternate_Format`; student must sign before reaching any request/file screen. | `AlternateFormatConfidentialityAgreementRequiredAttribute`, `StudentConfidentialityAgreementController` | [CODE] |
| CW-M14-014 | Accommodation gate on the whole module | Student | A student may only enter the Alt-Format area if they have at least one saved Dynamic-Data item against one of the accommodation "template" control IDs in setting `ALTERNATEFORMAT_Accommodation_Template_Control_Id`; result cached 8h per session. | `AlternateFormatAccommodationRequiredAttribute` | [CODE] |
| CW-M14-015 | Module license gate | Student | `AlternateFormatLicenseRequiredAttribute.AuthorizeCore` always `return true` — the attribute and its "not licensed" redirect page exist but the check itself is a no-op. | `AlternateFormatLicenseRequiredAttribute` | [CODE] |
| CW-M14-016 | Media-job creation | Staff (no UI found) | Creates a `MediaJob` (one conversion task against one `MediaContent`+format), defaulting its general status to `"Created"`. | `MediaJobManager.CreateMediaJob` | [CODE] |
| CW-M14-017 | Media-job priority | Staff (no UI found) | `eMediaJobPriority` (`Low`/`Normal`/`High`) is a plain field set at job creation/update; no code was found that auto-computes or enforces priority from any business rule (e.g. deadline proximity) — it's a manually-set field. | `MediaJob.JobPriority`, `eMediaJobPriority` | [CODE]/[INFERRED] |
| CW-M14-018 | Four-track job status | Staff (no UI found) | A job carries four independent free-text status fields — general, publisher-facing, vendor-facing, in-house — each drawn from an admin-defined `MediaJobStatus` lookup grouped by `MediaJobStatusGroup`; setting the general status clears it automatically if any of the other three tracks get a value. | `MediaJobManager.ChangeMediaJobStatus`; `sp_AlternateFormat_ChangeMediaJobStatus`; `MediaJobStatusManager` | [CODE] |
| CW-M14-019 | Media-job cancellation | Staff (no UI found) | Cancels the job and cascades `Rejected_by_Staff` + a cancellation email to every linked request line. | `MediaJobManager.CancelMediaJob`; `sp_AlternateFormat_CancelMediaJob` | [CODE] |
| CW-M14-020 | Media-job completion | Staff (no UI found) | Marks the job complete and, per linked request line, computes the next `MediaRequestStatus` from whether proof-of-purchase is required/uploaded/accepted (see Business rules). | `MediaJobManager.MarkMediaJobAsCompleted`; `sp_AlternateFormat_MarkMediaJobAsCompleted` | [CODE] |
| CW-M14-021 | Volunteer roster management | Staff (no UI found) | CRUD on `AlternateFormatVolunteer` via the generic Staff-with-group mechanism (group title `"MediaVolunteer"`); delete routes through the generic `PeopleManager.DeleteUser`. | `MediaVolunteerManager.GetAllMediaJobVolunteers/AddMediaJobVolunteer/UpdateMediaJobVolunteer/DeleteMediaJobVolunteer` | [CODE] |
| CW-M14-022 | Volunteer job assignment + active/inactive flag | Staff (no UI found) | Assigns a volunteer to a job (`MediaJobVolunteerInfo`), can bulk-(de)activate assignments. | `MediaVolunteerManager.CreateMediaJobVolunteer/ChangeMediaJobVolunteerActiveStatus` (3 overloads); `sp_AlternateFormat_AssignedJobVolunteer` | [CODE] |
| CW-M14-023 | Volunteer working-hours logging | Staff/volunteer (no UI found) | Per-volunteer, per-job start/end working-time entries (`MediaJobVolunteerWorkingHoursInfo`) for tracking volunteer effort. | `MediaVolunteerManager.*WorkingHours*`; `sp_AlternateFormat_LoadVolunteerWorkingHoursByVolunteerAndJobId`, `...LoadAllVolunteerWorkingHoursByVolunteerId` | [CODE] |
| CW-M14-024 | Vendor directory | Staff (no UI found) | Simple CRUD address-book for outside conversion vendors (Braille houses, recording studios, etc.). | `MediaVendorManager` | [CODE] |
| CW-M14-025 | Publisher directory | Staff (no UI found; auto-created from catalog entry too) | CRUD address-book for publishers; also auto-created/looked-up by name whenever a new `MediaContent` names a publisher that doesn't exist yet. | `MediaPublisherManager` | [CODE] |
| CW-M14-026 | Media-content file storage and per-format completion aggregation | Staff (upload, no UI found) / Student (download) | A `MediaContentFormat` of a `MediaContent` can have 0..N actual files (`MediaContentFileWithoutData`); `GetMediaContentPerFormatStatus` rolls up "no files / in-progress / partially complete / complete / already requested by this student" from active+completed jobs and file counts — this is the mechanism that lets a second student's request for the same book+format be satisfied from an already-produced file instead of a new job. | `MediaContentFileManager`, `MediaContentManager.GetMediaContentPerFormatStatus(List)` | [CODE] |
| CW-M14-027 | Thumbnail/cover image resolution (local-first, external fallback) | Student, staff | Looks for a locally stored thumbnail/cover first; falls back to fetching from whichever external book-search provider the content's `ExternalSourceProvider` names. | `MediaContentManager.GetMediaContentThumbnail(Bytes)(Async)/GetMediaContentCoverImage(Bytes)` | [CODE] |
| CW-M14-028 | Alt-format request/job email notifications | Student (recipient) | 5 mail-merge-templated notification points (see Notifications). | `StudentMediaRequestManager`, `MediaJobManager`, `Setting.ALTERNATEFORMAT_Email_*` | [CODE] |

### Inventory (assistive-technology equipment)

| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M14-029 | Multi-catalog / category tree | Inventory admin (no UI found) | Multiple named `InventoryCatalog`s, each with a flat list of dot-delimited hierarchical `InventoryCategory` names (e.g. `"AT.Recorders.Digital"`); each category optionally links one Dynamic Form for category-specific product fields. | `InventoryCatalogManager`, `InventoryCategoryManager.CreateCategory` (builds every ancestor segment) | [CODE] |
| CW-M14-030 | Catalog export/import as XML template | Inventory admin (no UI found) | A catalog's categories + their linked Dynamic Form field definitions can be serialized to/from XML, including a template-library mode (`GetTemplateCatalogs`/`ImportFromTemplate` reading `.xml` files from a configured folder) — looks like a TechnoPro-shipped starter-catalog mechanism. | `InventoryCatalogManager.ExportToXML/GetTemplateCatalog(s)`, `InventoryAdminCatalogManager.ImportFromXML/ImportFromTemplate` | [CODE] |
| CW-M14-031 | Catalog/category access control | Inventory admin, inventory user (no UI found) | Non-admin staff are restricted to the catalog IDs in their own `SETTING_Inventory_AllowedCatalogIds` (defaults to catalog `1` if never configured); every product query is additionally filtered to the categories belonging to catalogs the caller may see. | `OperationContextAdapter.GetAllowedCatalogIds/IsCatalogAllowedForUser`, enforced in `InventoryProductManager`/`InventoryCatalogManager` | [CODE] |
| CW-M14-032 | Product CRUD with server-generated barcode | Inventory admin (no UI found) | Create/update a product; the barcode value itself is generated inside the stored procedure from a configurable prefix (`INVENTORYSYSTEM_ProductBarcodePrefix`), not in C#. | `InventoryProductManager.CreateProduct/UpdateProduct`; `sp_Inventory_CreateProduct`/`sp_Inventory_UpdateProduct` | [CODE] |
| CW-M14-033 | Barcode image rendering (Code-39) | Staff (via mail merge, M17) | Renders the stored barcode text as a Code-39 barcode image for printing (e.g. on an asset tag or loan slip). | `Common.Barcode.ProductBarcodeAdapter.Encode` (confirmed Phase 1), called from `MailMergingManager` cases `InventoryProducts_ProductBarcode`/`...BarcodeImage` | [CODE] |
| CW-M14-034 | Product search | Inventory admin/user (no UI found) | Search by name/serial/barcode/category/group, bit-flag field selection (`InventoryProductSearchByField`), with both a `LIKE` and a SQL full-text-search variant of each query. | `InventoryProductDAO` (`QueryStorageInventoryProduct`) | [CODE] |
| CW-M14-035 | Product grouping | Inventory admin (no UI found) | Independent of category — a free-form `InventoryGroup` products can be bulk-assigned to (e.g. "Lab kit A"). | `InventoryGroupManager`, `InventoryProductManager.AssignProduct(s)ToGroup` | [CODE] |
| CW-M14-036 | Product accessories, photo, and attachments | Inventory admin (no UI found) | A product carries a thumbnail image, a list of named accessories, a separate full "picture", and arbitrary binary file attachments with metadata. | `InventoryProductAccessory`, `InventoryAttachmentManager` | [CODE] |
| CW-M14-037 | Product status (admin-defined lookup) | Inventory admin (no UI found) | `InventoryProductStatus` is a plain admin-CRUD lookup table (e.g. would hold values like Available/In Repair/Retired), not a fixed enum. | `InventoryProductStatusManager` | [CODE] |
| CW-M14-038 | Product history / audit snapshot | Inventory admin (no UI found) | Every create, property change, location change, loan, return, and delete writes an `InventoryProductSnapshot` row tagged with a `[Flags]` reason; queryable per product by reason. | `InventoryProductManager.GetProductHistory`; `InventoryProductDAO.UpdateProductSnapshot`; `eInventoryProductSnapshotReason` | [CODE] |
| CW-M14-039 | Equipment loan creation | Staff/inventory user (no UI found) | One `InventoryLoanGroup` transaction (due date, location, notes, loaned-to/loaned-by people) can cover N products at once (N `InventoryLoan` rows); on success, a case-management "point of contact" entry is created asynchronously for the loan event — connects to M05/M09. | `InventoryLoanManager.MakeLoan`; `InventoryProductDAO.GetProductSnapshotByLoanGroup`; `PointOfContactManager.CreatePointOfContact` | [CODE] |
| CW-M14-040 | Equipment loan return (formal archive step) | Staff/inventory user (no UI found) | `ReturnLoan` moves the row from the active-loan table to a returned/archived table via a dedicated stored procedure, records who returned it, notes, and a staff-chosen `InventoryLoanStatus`; also fires a "returned" point-of-contact entry. | `InventoryLoanManager.ReturnLoan`; `sp_Inventory_ReturnLoan` (Phase 1 finding, confirmed) | [CODE] |
| CW-M14-041 | Overdue / due-soon loan detection | Staff/inventory user (no UI found) | DAO methods exist to list active loans overdue today or due within a given `TimeSpan`, but **no scheduled job, reminder email, or UI caller uses them** — see Pain points. | `InventoryLoanManager.GetOverDueDateActiveLoans/GetActiveLoansByDueDateInLessThan` | [CODE] |
| CW-M14-042 | Equipment reservation | Staff/inventory user (no UI found) | Same one-transaction/many-products shape as loans (`InventoryReservationGroup`→`InventoryReservation`); supports an optional notify-by-email list and a `BeNotified` flag, cancel, and mark-completed. **No server-side overlap/double-booking check found** — see Pain points. | `InventoryReservationManager.MakeReservation/CancelReservation/MarkReservationAsCompleted` | [CODE] |
| CW-M14-043 | Combined availability calendar | Staff/inventory user (no UI found) | One query unions active loans and open reservations for a product over a date range, used (presumably) to render a per-product booking calendar. | `InventoryProductManager.GetProductAvailability`; `QueryStorageInventoryProduct.SQ_PRODUCT_AVAILABILITY*` | [CODE] |
| CW-M14-044 | Inventory mail-merge fields | Staff (via mail merge, M17) | ~25 mail-merge codes expose product, loan, location, and vendor-purchase fields (incl. barcode image) for loan-agreement/letter templates. | `MailMergingManager` cases `InventoryProducts_*`/`InventoryProductLoan_*` | [CODE] |

## Business rules

1. A student's eligible alt-format output formats can be restricted to only those tied to accommodations they
   actually have, via a JSON setting mapping `AccommodationControlId → MediaContentFormat[]`; this check is
   skipped entirely (student can pick any format) unless
   `ALTERNATEFORMAT_AllowStudentsToSelectPreferredFormatTypeWhenSubmittingAltFormatRequest` is enabled. `[CODE]`
   (`StudentMediaRequestManager.GetAllowedMediaContentFormatsForStudentToRequest`)
2. A request line's status after its `MediaJob` completes depends solely on proof-of-purchase state, not on
   anything format- or content-specific: no proof required → `Ready_To_Download`; required and not yet
   uploaded → `Completed_but_Pending_of_Proof_of_Purchase`; uploaded but not yet staff-accepted →
   `Completed_but_Pending_of_Proof_of_Purchase_Acceptance`; uploaded and accepted → `Ready_To_Download`. `[CODE]`
   (`InventoryLoanManager`... actually `MediaJobManager.MarkMediaJobAsCompleted`)
3. Only a person resolving to `eCoreGroup.Staff` (directly or via group membership) may accept a
   proof-of-purchase receipt or have their upload auto-marked accepted; a non-staff (or unauthenticated,
   `WhoAmI<=0`) caller's "accept" silently fails (returns `null`) rather than erroring. `[CODE]`
   (`StudentMediaRequestManager.AcceptProofOfPurchaseReceipt/UploadProofOfPurchase`)
4. A proof-of-purchase receipt can only be rejected while it is still un-accepted; once a staff member has
   accepted it, `RejectProofOfPurchaseReceipt` is a no-op (returns `false`). `[CODE]`
5. Accepting or rejecting one proof-of-purchase receipt cascades to **every** request line for that same
   `MediaContentUniqueId` + student that is currently waiting on it, not just the line the receipt was
   attached to — i.e. proof of purchase is per book+student, shared across every format/request for that
   book. `[CODE]` (`StudentMediaRequestManager.OnProofOfPurchaseUpdatedAsync/OnProofOfPurchaseDeletedAsync`)
6. Deleting/cancelling a single request line cascades: if it was the last active (non-completed,
   non-cancelled) line pointing at a given `MediaJob`, that job is auto-cancelled too; if it was the last
   active line in its parent `StudentMediaRequest`, the whole request is marked completed. `[CODE]`
   (`StudentMediaRequestManager.DeleteStudentContentMediaRequestInfo`)
7. Cancelling a `MediaJob` directly (staff action) cascades the opposite direction: every request line linked
   to that job is force-set to `Rejected_by_Staff` and cancelled, each triggering a cancellation email.
   `[CODE]` (`MediaJobManager.CancelMediaJob`)
8. A new catalog `MediaContent` created inline from a request only gets persisted if the publisher resolves or
   is auto-created successfully and the resulting identifier is non-empty; any failure anywhere in that chain
   is logged and the request line is skipped (not retried, not surfaced to the student as a hard error).
   `[CODE]` (`StudentMediaRequestManager.CreateStudentMediaRequest`)
9. Which "equivalent courses" SQL function runs (built-in vs. institution-defined) is a **per-user** setting
   (`SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction`), not a global toggle — in principle two
   staff accounts could see different course-equivalency results for the same search. `[CODE]`/`[INFERRED]`
10. Setting the general job-status text to anything while clearing it is suppressed if the caller is trying to
    set it to `"created"` at the same time one of the publisher/vendor/in-house tracks has a value — i.e. a
    job can't be shown as freshly-"Created" once any of its three specialised tracks has started moving.
    `[CODE]` (`MediaJobManager.ChangeMediaJobStatus`)
11. Inventory catalog/category visibility and the inventory-admin bypass are resolved the same way in three
    independent places (web-tier `OperationContextAdapter`, and the ASP.NET-Core authorization handlers) —
    general ClockWork admin OR the per-user `SETTING_Inventory_IsInventoryAdmin` flag always grants full
    access; otherwise access is restricted to the catalog IDs in `SETTING_Inventory_AllowedCatalogIds`,
    defaulting to catalog `1` only when that setting has never been set for the user at all (an explicit
    empty list is *not* the same as "never set"). `[CODE]`
12. `DeleteProduct` is the one inventory write operation gated by a hard permission check in the manager layer
    itself (`IsInventoryAdmin`, throws `PermissionDeniedException` otherwise) — every other inventory write
    (create/update product, make loan, make reservation, etc.) has no such check in the `Common.Core` layer;
    enforcement for those would have to live entirely in whatever UI/API layer calls them. `[CODE]`
13. `MakeLoan`/`MakeReservation` perform a plain `INSERT` with no server-side check that the product isn't
    already loaned/reserved for an overlapping period — any overlap check must happen in the (unfound) caller
    via `GetProductAvailability` first. `[CODE]`/`[INFERRED]`
14. A single loan or reservation "transaction" (`InventoryLoanGroup`/`InventoryReservationGroup`) can cover
    multiple physical products at once, sharing one due date / date range and one set of notes — individual
    per-product rows (`InventoryLoan`/`InventoryReservation`) only carry the product link. `[CODE]`

**The following (15-30) were found only by reading the live stored-procedure bodies in Phase 4 — none of this
logic was visible from the C# call sites alone, which just pass parameters through to these procedures.**

15. The `MediaContentBy{Category,ISBN,Publisher,Title,Id}` and `MediaContentByCourseUsingEquivalentCoursesAlt
    (_UserDefined)` procedures, plus `AllMediaContent` and `SearchMediaContent(UsingEquivalentCoursesAlt
    [_UserDefined])`, all share one query shape: two staging temp tables roll up every format and every linked
    course per content item, then one final `SELECT` uses `STUFF`/`FOR XML PATH` string-concatenation to
    flatten formats/course-ids/course-descriptions into comma-separated columns, with only the final
    `WHERE`/lookup differing between procedures. This confirms they are pure catalog lookups with no
    access-control logic beyond `IsActive=1`. The free-text search variants additionally cap results at
    `TOP(100)` with no paging mechanism — a broad search term silently drops any matches beyond the 100th.
    `[CODE: stored procedures sp_AlternateFormat_AllMediaContent, MediaContentByCategory, MediaContentByISBN,
    MediaContentByPublisher, MediaContentByTitle, MediaContentById,
    MediaContentByCourseUsingEquivalentCoursesAlt(_UserDefined), SearchMediaContent(UsingEquivalentCoursesAlt
    [_UserDefined])]`
16. `CreateMediaContent` is a disguised upsert: it only inserts a new `AlternativeFormat_MediaContent` row if no
    existing row matches by non-blank ISBN, by non-blank (ExternalSourceProvider+ExternalId) pair, or by exact
    MediaContentID; otherwise it resolves the existing row's internal id and delegates to `UpdateMediaContent`
    instead (forcing `IsActive=1` on that path). `UpdateMediaContent` re-syncs the content's linked courses as
    a true set difference (deletes links no longer in the submitted course list, inserts new ones) rather than
    only appending, so resubmitting an already-catalogued book under a different course cleanly moves the
    course link instead of duplicating it. `[CODE: stored procedures sp_AlternateFormat_CreateMediaContent,
    sp_AlternateFormat_UpdateMediaContent]`
17. `MediaContentFileByContentId`/`MediaContentFileByFormatId` gate which files they return with
    `(IsReusable = 1 OR @studentid = 0 OR UniqueOwner = @studentid)` — a file produced specifically for one
    student (`IsReusable=0`, owned) is visible only to that student or to a caller passing the staff sentinel
    `@studentid=0`; every other caller sees only the shared/reusable pool. This student-exclusive-file
    visibility rule exists only at the SQL level. `[CODE: stored procedures
    sp_AlternateFormat_MediaContentFileByContentId, sp_AlternateFormat_MediaContentFileByFormatId]`
18. The three "available files" procedures (`LoadAvailableMediaContentFiles`, `...ByMediaContent`,
    `LoadMediaContentFilesByStudentId`) compute `eStudentMediaContentFileStatus` identically
    (`Pending_Of_Proof_Of_Purchase_Acceptance` if an active, not-yet-accepted proof-of-purchase row exists for
    that student+book; `Pending_Of_Proof_Of_Purchase` if proof is required but no such row exists/is
    active/belongs to another student; else `Ready_For_Download`) — confirming business rule 2 at the SQL
    level — but the three are not otherwise equivalent: only `LoadAvailableMediaContentFiles` (by date range)
    excludes hard-copy items (`HardCopy=0`) *and* enforces the request's `AvailableStartTime`/`AvailableEndTime`
    window; `...ByMediaContent` enforces the same time window but does **not** exclude hard-copy items; and
    `LoadMediaContentFilesByStudentId` excludes hard-copy items but enforces **no** time window at all.
    `[CODE: stored procedures sp_AlternateFormat_LoadAvailableMediaContentFiles,
    sp_AlternateFormat_LoadAvailableMediaContentFilesByMediaContent,
    sp_AlternateFormat_LoadMediaContentFilesByStudentId]`
19. `UploadProofOfPurchase` recycles a single `AlternativeFormat_ProofOfPurchaseInfo` row per (student, book)
    rather than ever inserting a new history row on re-upload: a second upload for the same student+book finds
    the existing row and overwrites its note/accepted-by/accepted-when/filename/extension with the
    caller-supplied values, unconditionally forcing `IsActive=1` — so a previously-rejected receipt is silently
    reactivated (and its rejection history lost) the moment the student uploads again. `[CODE: stored procedure
    sp_AlternateFormat_UploadProofOfPurchase]`
20. `RemoveStudentMediaRequestInfo` (single line) and `RemoveStudentMediaRequestInfoList` (bulk, a CSV of ids
    split via the `SplitOrderIDs` helper function) both archive the removed detail row(s) into
    `AlternativeFormat_Archive_StudentMediaRequestDetail` and delete them from the live table, but only the
    **singular** procedure re-checks afterward whether its parent `StudentMediaRequest` has any detail rows
    left and, if not, marks the parent completed — the **bulk** variant never performs this check, so
    bulk-cancelling every remaining line of a request (plausible from a multi-select staff screen) would leave
    that request's `CompletedDateTime` unset. `[CODE: stored procedures
    sp_AlternateFormat_RemoveStudentMediaRequestInfo, sp_AlternateFormat_RemoveStudentMediaRequestInfoList]`
21. `AssignedJobVolunteer` (the live procedure behind "CreateMediaJobVolunteer") is an upsert keyed by
    (VolunteerId, MediaJobId): a brand-new pairing inserts; a pairing that exists and is currently inactive is
    reactivated with refreshed notes/who-assigned; a pairing that exists and is **already active** is left
    completely untouched — reassigning an already-active volunteer to the same job is a silent no-op, including
    any new notes passed in. `[CODE: stored procedure sp_AlternateFormat_AssignedJobVolunteer]`
22. The six volunteer/working-hours lookup procedures (`LoadJobVolunteer{ById,ByVolunteerAndJobId,
    ByVolunteerId,AssignedToJobId}`, `Load{AllVolunteerWorkingHoursByVolunteerId,
    VolunteerWorkingHoursByVolunteerAndJobId}`) all resolve the volunteer's and the assigning staff member's
    email/phone through the generic Dynamic-Forms "other info" field store (`otherinfops`), keyed by four
    hardcoded setting-codes (428=email, 429=phone, 443=title, 99719=signature control id) with each field
    independently flagged encrypted-or-not via `dynamiccontrols.setting3` — volunteer contact info is not a
    plain `People`/`AlternateFormatVolunteer` column, it is read through the same per-institution-configurable,
    independently-encryptable field mechanism used for custom accommodation/category data (M16). Two of the six
    (`ByVolunteerAndJobId`, `ById`) do **not** filter on `IsActive`, so they also surface deactivated
    assignments; the other two listing variants (`AssignedToJobId`, `ByVolunteerId`) filter to `IsActive=1`
    only. `[CODE: stored procedures sp_AlternateFormat_LoadJobVolunteerById, LoadJobVolunteerByVolunteerAndJobId,
    LoadJobVolunteerByVolunteerId, LoadJobVolunteerAssignedToJobId, LoadAllVolunteerWorkingHoursByVolunteerId,
    LoadVolunteerWorkingHoursByVolunteerAndJobId]`
23. **Corrects CW-M14-019/020 and the data model's `CancelledMediaJob`/`CompletedMediaJob` subclasses.**
    `sp_AlternateFormat_CancelMediaJob` and `sp_AlternateFormat_MarkMediaJobAsCompleted` — the procedures the
    Phase 1-3 pass cited as evidence — are each headed by a literal `-- DEPRECATED!!!` comment in the live
    database and are no longer called by the current DAO; `MediaJobDAO.cs` calls `CancelMediaJob2`/
    `MarkMediaJobAsCompleted2` instead. The "2" procedures are a table-split refactor of the same
    archive-then-delete pattern: instead of writing into the one shared `AlternativeFormat_Archive_MediaJob`
    table (with `IsCompleted`/`IsCancelled` flag columns) that the deprecated v1 procedures used, they write
    into dedicated `AlternativeFormat_Cancelled_MediaJob`/`AlternativeFormat_Completed_MediaJob` tables (status
    implied by which table the row lands in, no flag columns needed) — meaning `CancelledMediaJob`/
    `CompletedMediaJob` are **not** C#-side read-only views/filters as the existing data model note assumed;
    they are genuinely separate physical tables, confirmed live. Both v1 and v2 still close out the shared
    `AlternativeFormat_Archive_MediaJob_x_MediaJobStatus` status-history rows and insert a final status-history
    row the same way — only the job-row destination table changed. `[CODE: stored procedures
    sp_AlternateFormat_CancelMediaJob, sp_AlternateFormat_CancelMediaJob2, sp_AlternateFormat_MarkMediaJobAsCompleted,
    sp_AlternateFormat_MarkMediaJobAsCompleted2]`
24. `MarkMediaContentRequestedAsCompleted` (per-line completion) checks afterward whether its parent request has
    any line left with `IsCompleted=0 AND IsCancelled=0` and marks the parent completed if not — i.e. a request
    is "completed" once every line is either completed or cancelled, not only once every line is completed.
    `[CODE: stored procedure sp_AlternateFormat_MarkMediaContentRequestedAsCompleted]`
25. `EquivalentCoursesAlt` and `EquivalentCoursesAlt_UserDefined` — the pair chosen per business rule 9 by
    `SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction` — currently have **byte-identical bodies** in
    the live database (crosslist-code match OR equivalent-code match OR same term/subject/course/time-of-day
    with date overlap; the per-section `campus` match is commented out in both). The `_UserDefined` copy exists
    for an institution's DBA to customize, but at this institution it has never been edited away from the stock
    default, so today the per-user setting choice has no observable effect. This differs from the plain
    `EquivalentCourses`/`2`/`3`/`4` function family (selected elsewhere via a numeric
    `EquivalentCoursesChooser(lucourseid, choosernum)` dispatcher, **not used by any M14 procedure**):
    `EquivalentCourses` matches by instructor instead of crosslist/equivalent codes, `EquivalentCourses2`
    additionally requires an identical weekly meeting schedule, `EquivalentCourses3`'s matching logic is
    entirely commented out (degenerate — matches any date-overlapping course, a dead/broken variant), and
    `EquivalentCourses4` is the broadest (schedule-slot match OR crosslist OR equivalent-code OR same course
    id). `[CODE: functions EquivalentCoursesAlt, EquivalentCoursesAlt_UserDefined, EquivalentCourses,
    EquivalentCourses2, EquivalentCourses3, EquivalentCourses4, EquivalentCoursesChooser]`
26. Inventory barcode auto-generation (CW-M14-032) is now fully confirmed: when the caller passes a blank
    barcode, both `sp_Inventory_CreateProduct` and `sp_Inventory_UpdateProduct` compute it as
    `UPPER(prefix + LEFT(categoryname, 3) + productdynamicdataid)` — the configured prefix, the first three
    characters of the product's category name, and its internal integer row id, concatenated and uppercased.
    `[CODE: stored procedures sp_Inventory_CreateProduct, sp_Inventory_UpdateProduct]`
27. `sp_Inventory_UpdateProduct`'s audit-snapshot `Reason` is a binary choice, not a combination: it compares
    the product's *current* `LocationID` to the incoming one and writes `'Location_Changed'` if they differ,
    else `'Properties_Changed'` — an update that changes both location and other fields in the same call is
    recorded only as `Location_Changed`, losing the fact that other properties changed too (the
    `eInventoryProductSnapshotReason` enum is `[Flags]`-capable in C#, but this procedure never combines
    reasons). `[CODE: stored procedure sp_Inventory_UpdateProduct]`
28. `sp_Inventory_ReturnLoan` clears the product's `LoanID` with `WHERE ProductUniqueID=@productuniqueid AND
    LoanID=@loanid` — a safety check that silently no-ops the product-side update (while still archiving the
    loan and deleting the active-loan row regardless) if the product's current `LoanID` no longer matches the
    loan being returned, e.g. a stale or concurrent return attempt. `[CODE: stored procedure
    sp_Inventory_ReturnLoan]`
29. `sp_Inventory_Delete_Category`'s safety guard only checks for **active** (`IsActive=1`) products anywhere in
    the category's dot-path subtree before allowing deletion; if the guard passes, the procedure then
    hard-deletes every product in that subtree regardless of `IsActive` (an inactive/soft-deleted product is
    removed for real as a side effect of deleting its category) and cleans up only the *completed-or-past-end-
    date* reservation groups for those products. Cross-referencing the live foreign keys: `InventoryV2_ActiveLoan`
    and `InventoryV2_Reservation_x_Product` both reference `InventoryV2_Product` with `NO_ACTION` (not cascade),
    and neither is cleaned up by this procedure — so deleting a category containing an inactive product that
    still has an active loan, or any non-completed/future reservation, would fail with an unhandled
    foreign-key-violation error (no `TRY/CATCH` in the procedure) rather than a clean validation message.
    `[CODE: stored procedure sp_Inventory_Delete_Category; foreign keys FK_InventoryV2_ActiveLoan_InventoryV2_Product,
    FK_InventoryV2_Reservation_x_Item_InventoryV2_Item]`
30. Reservation notification data (open question 5) exists in **two** live shapes at two different
    granularities: a per-group `varchar(2000)` plain-text `NotificationEmails` + `bit BeNotified` on
    `InventoryV2_ReservationGroup` (populated — the one live reservation has these set), and a
    per-product-per-reservation `varbinary(8000)` `NotificationEmails` + `bit BeNotified` on
    `InventoryV2_Reservation_x_Product` (schema-only: confirmed **zero rows**, ever). The group-level columns
    are what the data actually lives in; the per-product-line columns appear to be an unused or superseded
    alternate design. Who, if anyone, actually sends to either list is still not found in code. `[CODE: table
    columns InventoryV2_ReservationGroup.NotificationEmails/BeNotified,
    InventoryV2_Reservation_x_Product.NotificationEmails/BeNotified; row counts from 06-row-counts.csv]`

## Data model

### Alternative format

| Entity | Key fields | Notes |
|---|---|---|
| `MediaContentIdentifier` | `MediaContentUniqueId (Guid?)`, `MediaContentId (int)`, `ISBN`, `ExternalId`, `ExternalSourceProvider` | Composite identity value type shared by every content reference; four different ways to match the "same" book (unique id, legacy int id, ISBN, or external-provider+external-id), with custom `Equals`/hash logic trying each in turn. `[CODE]` |
| `BasicMediaContent` / `MediaContent` | `Identifier`, `ShortTitle`, `LongTitle`, `Authors[]`, `Edition`, `Summary`, `Publisher`, `PublishedDate`, `ProofOfPurchaseRequired`, `ThumbnailImageUrl`, `WebSite`, `ContentCategory (eMediaContentCategory)`, `CourseIdList[]`, `IsActive` | `MediaContent` extends `BasicMediaContent` with catalog bookkeeping (`WhoEntered`, `DateCreated`) and course linkage. `[CODE]` |
| `MediaContentFormat` | *(enum, 16 values — see Statuses)* | Not an entity — the enum itself carries `[MediaContentFormatInfo(displayName, description)]` metadata per value. `[CODE]` |
| `MediaContentPerFormatInfo` / `...StatusInfo` | `MediaContentPerFormatId`, `MediaContentFormat`, `Status (eMediaContentPerFormatStatus)`, `CompletedJobIds[]`, `InProgressJobIds[]` | The per-(content,format) row that jobs and files hang off of; status is computed on read, not stored. `[CODE]` |
| `MediaContentFileWithoutData` | `MediaContentFileId`, `MediaContentFileUniqueId`, `MediaContent`, `ContentFormat`, `Size`, `ContentLanguage (eMediaContentLanguage)`, `SourceProvider`, `UniqueStudentOwner`, `Filename`, `HardCopy (bool)`, `WhoUploadFile`, `DateCreated` | The produced artifact (binary payload stored/streamed separately — not in this class). `HardCopy` distinguishes a physical item (e.g. Braille volume) from a downloadable file. `[CODE]` |
| `StudentMediaContentFileWithProofOfPurchaseInfo` / `...TrackingInfo` | adds `StudentPersonId`, `FileStatus (eStudentMediaContentFileStatus)` / `FileDownloadTime` | Two different per-student views of the same file: one for the pending-purchase-gate state, one for a download-audit log. `[CODE]` |
| `StudentMediaRequest` | `StudentMediaRequestId`, `RequestMadeFromStudent`, `CreatedDatetime`, `CompletedDateTime?`, `ContentRequestedList[]`, `Campus` | The parent "order"; one per cart checkout. `[CODE]` |
| `MediaContentRequestedInfo` / `...Extended` | `MediaContentRequestedInfoID`, `ProofOfPurchase`, `RequestStatus (MediaRequestStatus)`, `IsApproved`, `IsCompleted`, `IsCancelled`, `ContentDetailRequested (MediaContentDetail)`, `MediaJobId`, `StudentRequestId`, `AvailableStartTime/EndTime`, `CompletionNotes` | One line item = one book+format a student wants; `Extended` adds `FileSize`. `[CODE]` |
| `ProofOfPurchaseInfo` | `ProofOfPurchaseId`, `ProofOfPurchaseReceipt (byte[])`, `Filename`, `Extension`, `WhoAcceptedProofOfPurchase`, `WhenWasAccepted`, `MediaContentUniqueId`, `StudentPersonId` | Keyed by (student, book), not by request line — shared across all of that student's lines for that book. `[CODE]` |
| `MediaJob` / `CancelledMediaJob` / `CompletedMediaJob` | `MediaJobId`, `JobTitle`, `MediaContent`, `MediaContentFormat`, `JobStartTime`, `JobDueDate`, `JobCurrentStatusNameAbout{Publisher,Vendor,InHouse}`, `JobCurrentStatusNameGeneral`, `AssignedTo`, `IsCompleted`, `IsCancelled`, `WhoCreatedJob`, `JobPriority (eMediaJobPriority)`, `Campus`, `StartPageIndex/EndPageIndex` | The two subclasses are read-only "views" (override `IsCompleted`/`IsCancelled` to constants) adding `CancelledOn/CancelledBy/CancellationReason` or `CompletedOn/CompletedBy/CompletedNotes`. `[CODE]` |
| `MediaJobStatus` / `MediaJobStatusGroup` | `MediaJobStatusId`, `JobStatusName`, `JobStatusDescription`, `JobStatusGroup` | **Admin-editable lookup table**, not a hardcoded enum (`MediaJobStatusGroup` enum only names the 4 *groups*: Publisher/Vendor/InHouse/General). `[CODE]` |
| `MediaJobVolunteerInfo` / `...WorkingHoursInfo` | `JobVolunteerId`, `Volunteer`, `MediaJobId`, dates, `JobVolunteerNotes`, `IsActive` / `JobVolunteerWorkingHoursId`, `StartWorkingTime`, `EndWorkingTime`, `WhoAddWorkingHours` | `[CODE]` |
| `MediaJobRunningNote` | `NoteId`, `Notes`, `LastModifiedDatetime`, `WhoModified` | Free-text staff notes thread on a job. `[CODE]` |
| `AlternateFormatVolunteer` | *(empty subclass of `StaffWithCommonInfo`)* | No extra fields of its own — purely a type tag. `[CODE]` |
| `MediaVendor` / `MediaPublisher` | `Name`, `Phone`, `Cellphone`(vendor only)/—, `Address`, `Fax`, `Email`, `Website`, `Description`, `Notes` | Near-identical address-book shapes. `[CODE]` |
| `EBookSearchRequest` / `EBookSearchResult` | Request: `SearchText`, `ISBN`, `Title`, `Author`, `Publisher`, `MaxNumberOfBooksToReturn`, `SearchProviderType`. Result: `ISBN`, `Url`, `Title`, `Authors[]`, `Publisher`, `PublisherDate`, `Summary`, `PageCount`, `Language`, `ThumbnailUrl`, `CoverImageUrl`, `SearchEngine (eBookSearchProviderName)` | External-search DTOs, not persisted as-is (converted to `MediaContent` on save). `[CODE]` |
| `AccommodationAltFormatTypesMapping` | `AccommodationControlId`, `AltFormatTypes[] (MediaContentFormat[])` | The shape serialized into setting `ALTERNATEFORMAT_Accommodation_to_FormatTypes_Mappings`. `[CODE]` |
| `ContactInfo` | `Name`, `Phone`, `CellPhone`, `Address`, `Fax`, `Email`, `Website`, `Position`, `Notes` | Generic contact record; purpose/caller not traced in this pass. `[CODE]`/`[NEEDS-HUMAN]` |

### Entity <-> table mapping (alternative format)

Confirmed against the live schema export (Phase 4). `[CODE]` unless noted.

| C# entity | Live table(s) | Notes |
|---|---|---|
| `MediaContent`/`BasicMediaContent` | `AlternativeFormat_MediaContent` | |
| `MediaContentFormat` (enum) | value stored in `AlternativeFormat_MediaContent_x_MediaContentFormat.MediaContentFormat` (varchar) | not its own lookup table |
| `MediaContentPerFormatInfo` | `AlternativeFormat_MediaContent_x_MediaContentFormat` | `Status` is computed on read (see Statuses), not stored |
| `MediaContentFileWithoutData` | `AlternativeFormat_MediaContentFile` | |
| `StudentMediaContentFileWithProofOfPurchaseInfo`/`...TrackingInfo` | computed join of `AlternativeFormat_MediaContentFile` + `AlternativeFormat_ProofOfPurchaseInfo`, no dedicated table | `FileStatus` is computed per-query (business rule 18), not stored |
| course linkage (`MediaContent.CourseIdList[]`) | `AlternativeFormat_MediaContent_x_Course` | no corresponding named C# entity beyond the list property |
| `StudentMediaRequest` | `AlternativeFormat_StudentMediaRequest` | |
| `MediaContentRequestedInfo`/`...Extended` | `AlternativeFormat_StudentMediaRequestDetail` (live/active) and `AlternativeFormat_Archive_StudentMediaRequestDetail` (removed/cancelled history) | |
| `ProofOfPurchaseInfo` | `AlternativeFormat_ProofOfPurchaseInfo` | recycled singleton per (student, book) — see business rule 19 |
| `MediaJob` | `AlternativeFormat_MediaJob` (live/active only) | |
| `CancelledMediaJob` | `AlternativeFormat_Cancelled_MediaJob` | **correction**: a real physical table, not a C#-side read-only view (business rule 23) |
| `CompletedMediaJob` | `AlternativeFormat_Completed_MediaJob` | same correction |
| *(no distinct C# entity)* | `AlternativeFormat_Archive_MediaJob` | legacy destination table, now fed only by the two deprecated v1 procedures (business rule 23) |
| `MediaJobStatus` | `AlternativeFormat_MediaJobStatus` | live lookup, 21 rows |
| *(no distinct C# entity — status-change history)* | `AlternativeFormat_Archive_MediaJob_x_MediaJobStatus` | one open/closed-dated row per status track per job; linked to job tables by `MediaJobID` value only, no FK (see naming-convention-only links below) |
| `MediaJobVolunteerInfo` | `AlternativeFormat_MediaJob_x_Volunteer` | |
| `MediaJobVolunteerWorkingHoursInfo` | `AlternativeFormat_VolunteerWorkingHours` | |
| `MediaJobRunningNote` | `AlternativeFormat_MediaJobNote` | |
| `MediaVendor` | `AlternativeFormat_Vendor` | **correction**: confirmed isolated — no FK anywhere in the live schema links this table to `MediaContent`, `MediaJob`, or anything else (see ER note below); the existing "`MediaContent` optionally produced by `MediaVendor`" relationship is not backed by any live column |
| `MediaPublisher` | `AlternativeFormat_Publisher` | |
| `EBookSearchRequest`/`Result`, `AccommodationAltFormatTypesMapping`, `ContactInfo` | no backing table | transient DTOs / JSON setting values, not persisted as entities |
| *(C#/SQL-referenced, not found live)* | `AlternativeFormat_MediaContentImage` | **table does not exist in the live schema export** — the local-first thumbnail cache (CW-M14-027) has no live storage to read from, so lookups must always fall through to the external provider. `[CODE: table absent from 01-tables-and-columns.csv, 04-all-procedures-views-functions.csv]` |
| *(C#/SQL-referenced, not found live)* | `AlternativeFormat_Student_MediaContentFile_Download` | **table does not exist in the live schema export** — the per-student download-audit log (`...TrackingInfo`/`FileDownloadTime`) has no live storage. `[CODE: table absent from live schema export]` |

The diagram below replaces the earlier C#-entity-level sketch with the live schema's real tables, primary keys,
and foreign keys (Phase 4 DB export). `[CODE: 01-tables-and-columns.csv, 02-primary-keys.csv,
02-foreign-keys.csv]`

```mermaid
erDiagram
    AlternativeFormat_Publisher {
        int PublisherID PK
        varchar PublisherName
    }
    AlternativeFormat_Vendor {
        int VendorID PK
        varchar VendorName
    }
    AlternativeFormat_MediaContent {
        uniqueidentifier MediaContentID PK
        int PublisherID FK
        varchar ISBN
        varchar MediaContentCategory
        bit IsActive
    }
    AlternativeFormat_MediaContent_x_Course {
        uniqueidentifier FK_MediaContentID PK
        int FK_CourseId PK
    }
    AlternativeFormat_MediaContent_x_MediaContentFormat {
        int MediaContentPerFormatID PK
        uniqueidentifier FKMediaContentID FK
        varchar MediaContentFormat
    }
    AlternativeFormat_MediaContentFile {
        int MediaContentFileID PK
        uniqueidentifier MediaContentFileUniqueID
        int FKMediaContentFormatID FK
        bit HardCopy
        bit IsReusable
        int UniqueOwner
    }
    AlternativeFormat_StudentMediaRequest {
        int StudentMediaRequestID PK
        int RequestMadeFromStudentNo
        datetime CompletedDateTime
    }
    AlternativeFormat_StudentMediaRequestDetail {
        int StudentMediaRequestDetailId PK
        int FKStudentMediaRequestID FK
        uniqueidentifier FKMediaContentID FK
        int FKMediaContentPerFormatId FK
        int FKProofOfPurchaseID FK
        int FKMediaJobId
        bit IsCompleted
        bit IsCancelled
    }
    AlternativeFormat_Archive_StudentMediaRequestDetail {
        int StudentMediaRequestDetailId PK
        int FKStudentMediaRequestID FK
        uniqueidentifier FKMediaContentID FK
        int FKMediaContentPerFormatId FK
        int FKProofOfPurchaseID FK
    }
    AlternativeFormat_ProofOfPurchaseInfo {
        int ProofOfPurchaseID PK
        uniqueidentifier FK_MediaContentUniqueID FK
        int StudentPersonID
        int WhoAcceptedProofOfPurchase
        bit IsActive
    }
    AlternativeFormat_MediaJob {
        int MediaJobID PK
        int FKMediaContentPerFormatID FK
        int CampusId FK
        varchar General_JobActiveStatusName
    }
    AlternativeFormat_Archive_MediaJob {
        int MediaJobID PK
        int FKMediaContentPerFormatID FK
        bit IsCompleted
        bit IsCancelled
    }
    AlternativeFormat_Cancelled_MediaJob {
        int MediaJobID PK
        int FKMediaContentPerFormatID FK
        datetime CancelledOn
        int CancelledBy
    }
    AlternativeFormat_Completed_MediaJob {
        int MediaJobID PK
        int FKMediaContentPerFormatID FK
        datetime CompletedOn
        int CompletedBy
    }
    AlternativeFormat_MediaJobStatus {
        int MediaJobStatusID PK
        varchar MediaJobStatusName
        varchar MediaJobStatusGroupName
    }
    AlternativeFormat_MediaJobNote {
        int MediaJobNoteId PK
        int MediaJobId
    }
    AlternativeFormat_MediaJob_x_Volunteer {
        int JobVolunteerId PK
        int VolunteerId
        int MediaJobId
        bit IsActive
    }
    AlternativeFormat_VolunteerWorkingHours {
        int JobVolunteerWorkingHoursId PK
        int VolunteerId
        int MediaJobId
    }
    AlternativeFormat_Archive_MediaJob_x_MediaJobStatus {
        int MediaJobStatusArchiveID PK
        int MediaJobID
        varchar MediaJobStatusName
    }

    AlternativeFormat_Publisher ||--o{ AlternativeFormat_MediaContent : "PublisherID, SET_NULL"
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_MediaContent_x_Course : "FK_MediaContentID, CASCADE"
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_MediaContent_x_MediaContentFormat : "FKMediaContentID, CASCADE"
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_MediaContentFile : FKMediaContentFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_MediaJob : FKMediaContentPerFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_Archive_MediaJob : FKMediaContentPerFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_Cancelled_MediaJob : FKMediaContentPerFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_Completed_MediaJob : FKMediaContentPerFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_StudentMediaRequestDetail : FKMediaContentPerFormatId
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_Archive_StudentMediaRequestDetail : FKMediaContentPerFormatId
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_ProofOfPurchaseInfo : FK_MediaContentUniqueID
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_StudentMediaRequestDetail : FKMediaContentID
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_Archive_StudentMediaRequestDetail : FKMediaContentID
    AlternativeFormat_StudentMediaRequest ||--o{ AlternativeFormat_StudentMediaRequestDetail : FKStudentMediaRequestID
    AlternativeFormat_StudentMediaRequest ||--o{ AlternativeFormat_Archive_StudentMediaRequestDetail : FKStudentMediaRequestID
    AlternativeFormat_ProofOfPurchaseInfo ||--o{ AlternativeFormat_StudentMediaRequestDetail : "FKProofOfPurchaseID, SET_NULL"
    AlternativeFormat_ProofOfPurchaseInfo ||--o{ AlternativeFormat_Archive_StudentMediaRequestDetail : "FKProofOfPurchaseID, SET_NULL"
```

**Naming-convention-only links (no enforced FK in the live schema) — note these explicitly, per Phase 4
instructions:** `AlternativeFormat_MediaJob.MediaJobID` ↔ `AlternativeFormat_MediaJob_x_Volunteer.MediaJobId`;
`AlternativeFormat_MediaJob.MediaJobID` ↔ `AlternativeFormat_MediaJobNote.MediaJobId`;
`AlternativeFormat_MediaJob.MediaJobID` ↔ `AlternativeFormat_VolunteerWorkingHours.MediaJobId`;
`AlternativeFormat_MediaJob.MediaJobID` ↔ `AlternativeFormat_Archive_MediaJob_x_MediaJobStatus.MediaJobID` (this
status-history table tracks a job's id by value across its whole lifecycle, including after the job row itself
has moved into `Cancelled_MediaJob`/`Completed_MediaJob`); `AlternativeFormat_MediaJobStatus.MediaJobStatusName`
↔ `Archive_MediaJob_x_MediaJobStatus.MediaJobStatusName` (matched by name string, not even by id); and
`VolunteerId`/`WhoAssignedVolunteer`/`WhoAddWorkingHours` columns ↔ `people.PersonID` throughout (People is
never FK'd from feature tables in this schema, consistent with other modules). `AlternativeFormat_Vendor` has
**no** link of any kind, enforced or by convention, to any other table in this sub-domain — confirmed by
grepping the live foreign-key list — correcting the earlier ERD's `MediaContent}o--o|MediaVendor` edge (see
Entity <-> table mapping above). `[CODE: 02-foreign-keys.csv]`

### Inventory

| Entity | Key fields | Notes |
|---|---|---|
| `InventoryCatalog` | `InventoryCatalogId`, `Name`, `Description`, `Categories[]`, `WhoCreated`, `CreationDate` | Top-level grouping; access-controlled per user. `[CODE]` |
| `InventoryCategory` | `CategoryName (PK, string, dot-hierarchical)`, `CatalogId`, `DynamicFormId` | Products reference categories **by name string**, not by FK id. `[CODE]` |
| `InventoryProduct` | `UniqueId (Guid)`, `Name`, `SerialNumber`, `BarCode`, `IsLoaned`, `Status`, `CategoryName`, `Description`, `Notes`, `Thumbnail`, `Vendor`, `Location`, `LocationDatetime`, `InChargePerson`, `Group`, `ProductDynamicDataId`, `Accessories[]` | One physical/serialized item. Implements `IDisposable` for its `Thumbnail` image. `[CODE]` |
| `InventoryProductStatus` | `ProductStatusId`, `Name`, `Description` | Admin-editable lookup (e.g. Available/Repair/Retired), not a fixed enum. `[CODE]` |
| `InventoryGroup` | `ProductGroupId`, `Name`, `Notes` | Free-form bulk grouping, independent of category. `[CODE]` |
| `InventoryVendorInfo` | `VendorName (PK)`, `PurchaseDate`, `PurchaseAmount`, `WarrantyExpDate`, `PurchaseInfo` | Purchase/warranty record, one per product. `[CODE]` |
| `InventoryLocation` | `LocationId`, `Campus`, `Building`, `RoomNumber`, `Seat`, `Notes` | `[CODE]` |
| `ProductBarCode` | `BarCodeId (PK, string)`, `BarCodeImage`, `BarCodeDescription` | Rendered barcode image wrapper; `IDisposable`. `[CODE]` |
| `InventoryProductAccessory` | `Name (PK)`, `Description` | `[CODE]` |
| `InventoryAttachedFile(Info)` | `Name`, `SizeInBytes`, `CreatedDatetime`, `Notes` / binary data | Split info/data classes, standard pattern. `[CODE]` |
| `InventoryProductSnapshot` | `ProductSnapshotId`, `ProductUniqueId`, every denormalized product+loan field at the time of the event, `Reason (eInventoryProductSnapshotReason)`, `WhoModified`, `ModifiedDate` | The audit-trail row; also doubles as the data source for the point-of-contact push on loan/return. `[CODE]` |
| `InventoryLoanGroup` / `InventoryLoan` | Group: `LoanGroupId`, `LoanedDate`, `DueDate`, `LoanNotes`, `LoanedTo`, `WhoLoaned`, `Location`. Loan: `LoanId`, `LoanedProduct`, `Group` | One group transaction → many per-product loan rows. `[CODE]` |
| `InventoryArchivedLoan` / `InventoryReturnedLoan` | adds `WhoReturned`, `ReturnedNotes`, `ReturnedDate`, `ReturnedStatus (InventoryLoanStatus)` | `ArchivedLoan` embeds a full `InventoryProductSnapshot`; `ReturnedLoan` extends `InventoryLoan` directly — two different shapes used by different read paths. `[CODE]` |
| `InventoryLoanStatus` | `LoanStatusId`, `Name`, `Description` | Admin-editable lookup for how a loan was closed. `[CODE]` |
| `InventoryReservationGroup` / `InventoryReservation` | Group: `ReservationGroupId`, `StartDate`, `EndDate`, `ReservationNotes`, `WhoMadeReservation`, `WhoReservedStaffPerson`, `CreationDate`, `NotificationEmails[]`, `BeNotified`. Reservation: `ReservationId`, `ReservedProduct`, `Group` | Same one-group/many-products shape as loans. `[CODE]` |
| `InventoryProductBookedTime` | `ProductUniqueId`, `StartDate`, `EndDate`, `To`, `From`, `BookingType (InventoryProductBookingType)` | Unified row shape returned by the combined loan+reservation availability query. `[CODE]` |

### Entity <-> table mapping (inventory)

Confirmed against the live schema export (Phase 4). `[CODE]` unless noted.

| C# entity | Live table(s) | Notes |
|---|---|---|
| `InventoryCatalog` | `InventoryV2_Catalog` | |
| `InventoryCategory` | `InventoryV2_Category` | PK is the `CategoryName` string itself |
| `InventoryProduct` | `InventoryV2_Product` | |
| `InventoryProductStatus` | `InventoryV2_ProductStatus` | live lookup, 5 rows |
| `InventoryGroup` | `InventoryV2_ProductGroup` | |
| `InventoryVendorInfo` | columns embedded directly on `InventoryV2_Product` (`Vendor`, `PurchaseDate`, `PurchaseAmount`, `WarrantyExpirationDate`, `PurchaseInfo`) | **correction**: not a separate table despite the distinct entity name — one row per product, inline |
| `InventoryLocation` | `InventoryV2_Location` | |
| `ProductBarCode` | no dedicated table — `InventoryV2_Product.BarCode` is a plain `varchar` column | the rendered barcode *image* is generated on demand by `ProductBarcodeAdapter` and never persisted |
| `InventoryProductAccessory` | no dedicated table — `InventoryV2_Product.Accessories` is a single `xml` column holding all of that product's accessories | **correction**: not a child entity/table, an embedded document |
| `InventoryAttachedFile(Info)` | `InventoryV2_AttachedFile` (metadata: name/size/notes/date only) | see missing-table note below |
| `InventoryProductSnapshot` | `InventoryV2_ProductSnapshot` | deliberately **not** FK'd to `Product` — an audit row must survive product deletion |
| `InventoryLoanGroup` | `InventoryV2_LoanGroup` | |
| `InventoryLoan` (active) | `InventoryV2_ActiveLoan` | naming mismatch: C# "`Loan`" = live "`ActiveLoan`" |
| `InventoryArchivedLoan` | no distinct table — a computed read joining `InventoryV2_ReturnedLoan` + `InventoryV2_ProductSnapshot` | matches the entity's own "embeds a full snapshot" shape |
| `InventoryReturnedLoan` | `InventoryV2_ReturnedLoan` | not FK'd to `Product` either (same audit-survives-deletion reasoning) |
| `InventoryLoanStatus` | `InventoryV2_LoanStatus` | live lookup, 4 rows |
| `InventoryReservationGroup` | `InventoryV2_ReservationGroup` | |
| `InventoryReservation` | `InventoryV2_Reservation` | |
| `InventoryProductBookedTime` | computed read (union of active loans + open reservations), no backing table | |
| *(no C# entity found)* | `InventoryV2_Reservation_x_Product` | per-product-per-reservation notification columns, confirmed **zero rows ever** — see business rule 30 |
| *(C#/SQL-referenced, not found live)* | `InventoryV2_ProductImage` | **table does not exist in the live schema export** — almost certainly the backing store for the "separate full picture" field noted under CW-M14-036, so that part of the feature is non-functional in production right now. `[CODE: table absent from 01-tables-and-columns.csv]` |
| *(C#/SQL-referenced, not found live)* | `InventoryV2_AttachedFileData` | **table does not exist in the live schema export** — `InventoryV2_AttachedFile` holds only attachment metadata (name/size/notes/date); no live table was found holding the actual attached-file bytes, so this part of CW-M14-036 may also be non-functional. `[NEEDS-HUMAN]` |

```mermaid
erDiagram
    InventoryV2_Catalog {
        int CatalogID PK
        nvarchar CatalogName
        bit IsActive
    }
    InventoryV2_Category {
        varchar CategoryName PK
        int CatalogId FK
        int DynamicFormID
    }
    InventoryV2_ProductStatus {
        int ProductStatusID PK
        nvarchar ProductStatusName
    }
    InventoryV2_ProductGroup {
        int ProductGroupID PK
        nvarchar GroupName
    }
    InventoryV2_Location {
        int LocationID PK
        nvarchar Campus
        nvarchar Building
    }
    InventoryV2_Product {
        uniqueidentifier ProductUniqueID PK
        varchar CategoryName FK
        int ProductStatusID FK
        int LocationID FK
        int GroupID FK
        int LoanID
        varchar BarCode
    }
    InventoryV2_AttachedFile {
        int AttachmentID PK
        uniqueidentifier ItemID FK
    }
    InventoryV2_ProductSnapshot {
        int ProductSnapshotID PK
        uniqueidentifier ProductUniqueID
        varchar Reason
    }
    InventoryV2_LoanGroup {
        int LoanGroupId PK
        int LocationID FK
        int LoanedToID
        int WhoLoanedID
    }
    InventoryV2_ActiveLoan {
        int LoanID PK
        uniqueidentifier ProductUniqueID FK
        int LoanGroupId FK
    }
    InventoryV2_ReturnedLoan {
        int LoanID PK
        int LoanGroupId FK
        int ReturnedStatusID FK
        uniqueidentifier ProductUniqueID
    }
    InventoryV2_LoanStatus {
        int LoanStatusID PK
        varchar LoanStatusName
    }
    InventoryV2_ReservationGroup {
        int ReservationGroupId PK
        varchar NotificationEmails
        bit BeNotified
    }
    InventoryV2_Reservation {
        int ReservationID PK
        uniqueidentifier ProductUniqueId FK
        int ReservationGroupId FK
        bit IsCompleted
    }
    InventoryV2_Reservation_x_Product {
        uniqueidentifier ProductUniqueID PK
        int ReservationID PK
        varbinary NotificationEmails
        bit BeNotified
    }

    InventoryV2_LoanGroup ||--o{ InventoryV2_ActiveLoan : LoanGroupId
    InventoryV2_Product ||--o{ InventoryV2_ActiveLoan : ProductUniqueID
    InventoryV2_Product ||--o{ InventoryV2_AttachedFile : "ItemID, CASCADE"
    InventoryV2_Catalog ||--o{ InventoryV2_Category : CatalogId
    InventoryV2_Location ||--o{ InventoryV2_LoanGroup : "LocationID, SET_NULL"
    InventoryV2_Location ||--o{ InventoryV2_Product : "LocationID, SET_NULL"
    InventoryV2_ProductGroup ||--o{ InventoryV2_Product : "GroupID, SET_NULL"
    InventoryV2_ProductStatus ||--o{ InventoryV2_Product : ProductStatusID
    InventoryV2_Category ||--o{ InventoryV2_Product : CategoryName
    InventoryV2_Product ||--o{ InventoryV2_Reservation : ProductUniqueId
    InventoryV2_ReservationGroup ||--o{ InventoryV2_Reservation : "ReservationGroupId, CASCADE"
    InventoryV2_Product ||--o{ InventoryV2_Reservation_x_Product : ProductUniqueID
    InventoryV2_Reservation ||--o{ InventoryV2_Reservation_x_Product : "ReservationID, CASCADE"
    InventoryV2_LoanGroup ||--o{ InventoryV2_ReturnedLoan : LoanGroupId
    InventoryV2_LoanStatus ||--o{ InventoryV2_ReturnedLoan : ReturnedStatusID
```

**Naming-convention-only links:** Inventory's internal referential integrity is, by contrast, almost entirely
real FKs — the only two value-only (no-FK) links are `InventoryV2_ProductSnapshot.ProductUniqueID` and
`InventoryV2_ReturnedLoan.ProductUniqueID` back to `InventoryV2_Product`, and both are deliberate: an audit/
history row must remain queryable after its product is deleted, so no FK was added. `InventoryV2_LoanGroup`'s
`LoanedToID`/`WhoLoanedID` and `InventoryV2_Product.InChargePersonID` all reference `people.PersonID` by
convention only, same as elsewhere. This tight-FK pattern is the opposite of Alternative Format's loosely-FK'd
job/volunteer tables (previous page) — one more data point for the existing "built by different hands or in
different eras" note. `[CODE: 02-foreign-keys.csv]`

## Statuses and state machines

- **`eMediaContentCategory`** (8): `AlternateTextBook`, `AudioFile`, `VideoFile`, `CoursePack`, `Document`,
  `Article`, `Exam`, `Other`. `[CODE]`
- **`MediaContentFormat`** (16): `UNSPECIFIED`, `DIGITAL_TEXTBOOK_PDF`, `DIGITAL_TEXTBOOK_ETEXT`,
  `DIGITAL_TEXTBOOK_ePub`, `DIGITAL_TEXTBOOK_Wynn`, `DIGITAL_TEXTBOOK_KESI3000`, `DIGITAL_TEXTBOOK_KESI1000`,
  `DIGITAL_TEXTBOOK_Word`, `DIGITAL_TEXTBOOK_OpenBook`, `DIGITAL_TEXTBOOK_DAISY`, `AUDIO_TRANSCRIPTION`,
  `VIDEO_CAPTIONING`, `LARGE_PRINT`, `BRAILLE`, `DIGITAL_TEXTBOOK_SCANNED`, `DIGITAL_TEXTBOOK_PUBLISHER`. `[CODE]`
- **`eMediaJobPriority`** (3): `Low (-1)`, `Normal (0)`, `High (1)`. `[CODE]`
- **`eMediaContentPerFormatStatus`** (5, computed on read): `No_files_available`, `Files_in_progress`,
  `Partially_completed`, `Completed`, `Request_already_done_by_student`. `[CODE]`
- **`eMediaContentLanguage`** (3): `English`, `French`, `Spanish`. `[CODE]`
- **`eBookSearchProviderName`** (2+default): `Google`, `SchoolBookProvider`, `Default=0`. `[CODE]`
- **`eBookSearchProviderType`** (`[Flags]`, 3): `ExternalOnly=1`, `LocalOnly=2`, `All=3`. `[CODE]`
- **`MediaJobStatusGroup`** (4, dimension for an admin-editable lookup, not the statuses themselves):
  `PublisherActionStatus`, `VendorActionStatus`, `InHouseActionStatus`, `GeneralActionStatus`. `[CODE]`
- **`eStudentMediaContentFileStatus`** (3, per produced *file*): `Ready_For_Download`,
  `Pending_Of_Proof_Of_Purchase`, `Pending_Of_Proof_Of_Purchase_Acceptance`. `[CODE]`
- **`MediaRequestStatus`** (9, per request *line* — the main lifecycle enum): `Created`, `In_Progress`,
  `Completed_but_Pending_of_Proof_of_Purchase`, `Completed_but_Pending_of_Proof_of_Purchase_Acceptance`,
  `Cancelled_by_Student`, `Rejected_by_Staff`, `Ready_To_Pick_Up_or_Download`, `Ready_To_Download`,
  `Delivered`. `[CODE]`
- **`MediaContentFilter`** (4, UI filter selector): `MediaContentCategory`, `PublisherName`, `MediaContentID`,
  `ShortTitle`. `[CODE]`
- **`InventoryProductBookingType`** (2): `Active_Loan`, `Reservation`. `[CODE]`
- **`InventoryProductSearchByField`** (`[Flags]`, 6): `None=0`, `ProductName=1`, `SerialNumber=2`, `BarCode=4`,
  `CategoryName=8`, `GroupName=16`, `All=31`. `[CODE]`
- **`eInventoryProductSnapshotReason`** (`[Flags]`, 7): `None=0`, `Product_Deleted=1`, `Product_Created=2`,
  `Location_Changed=4`, `Properties_Changed=8`, `Returned_Loan=16`, `Product_Loaned=32`, `All=63`. `[CODE]`
- **`InventoryProductStatus`/`InventoryLoanStatus`/`MediaJobStatus`** — all three are **admin-editable
  database lookup tables** with full CRUD managers, not C# enums. Phase 4 confirms live row *counts* —
  `AlternativeFormat_MediaJobStatus` 21, `InventoryV2_ProductStatus` 5, `InventoryV2_LoanStatus` 4 — but the
  export captured schema/counts, not row contents, so the actual status label text is still
  `[NEEDS-HUMAN]`. `[CODE: 06-row-counts.csv]`/`[NEEDS-HUMAN]`

```mermaid
stateDiagram-v2
    [*] --> Created : student submits request (default)
    Created --> In_Progress : staff links/creates a MediaJob [INFERRED - no direct code assignment found]
    In_Progress --> Completed_but_Pending_of_Proof_of_Purchase : job completed AND proof required AND not yet uploaded
    In_Progress --> Completed_but_Pending_of_Proof_of_Purchase_Acceptance : job completed AND proof uploaded but not accepted
    In_Progress --> Ready_To_Download : job completed AND proof not required
    Completed_but_Pending_of_Proof_of_Purchase --> Completed_but_Pending_of_Proof_of_Purchase_Acceptance : student uploads receipt
    Completed_but_Pending_of_Proof_of_Purchase_Acceptance --> Completed_but_Pending_of_Proof_of_Purchase : staff rejects receipt
    Completed_but_Pending_of_Proof_of_Purchase --> Ready_To_Download : staff accepts receipt
    Completed_but_Pending_of_Proof_of_Purchase_Acceptance --> Ready_To_Download : staff accepts receipt
    Created --> Cancelled_by_Student : student cancels own request
    Created --> Rejected_by_Staff : staff rejects / cancels the linked job
    In_Progress --> Rejected_by_Staff : staff cancels the linked job
    Ready_To_Download --> Delivered : [NEEDS-HUMAN] no code path found for this transition
    Ready_To_Download --> Ready_To_Pick_Up_or_Download : [NEEDS-HUMAN] no code path found; likely hard-copy pickup
    Rejected_by_Staff --> [*]
    Cancelled_by_Student --> [*]
    Delivered --> [*]
```

```mermaid
stateDiagram-v2
    [*] --> OpenLoan : MakeLoan
    [*] --> Reserved : MakeReservation
    Reserved --> OpenLoan : MakeLoan against the reserved product [INFERRED, no linkage enforced in code]
    Reserved --> Cancelled : CancelReservation
    Reserved --> Completed : MarkReservationAsCompleted
    OpenLoan --> ReturnedArchived : ReturnLoan (sp_Inventory_ReturnLoan; row moves Active table to Returned/Archive table)
    Cancelled --> [*]
    Completed --> [*]
    ReturnedArchived --> [*]
```

## Workflows

### Alternative-format request → delivery pipeline

```mermaid
sequenceDiagram
    actor Student
    participant Area as Areas/AlternateFormat (web)
    participant SMRM as StudentMediaRequestManager
    participant MCM as MediaContentManager
    participant BSM as BookSearchManager
    participant Job as MediaJobManager (staff side - no UI caller found)
    participant Mail as MailMergingEmailManager

    Student->>Area: browse by course / search by title-ISBN
    Area->>MCM: GetMediaContentMatching / LoadMediaContentByCourse (EquivalentCoursesAlt)
    Area->>BSM: SearchForVolumes (Google + SchoolBookProvider) if no local hit
    Student->>Area: add item(s) to cart, choose format (filtered by accommodation mapping)
    Student->>Area: submit cart
    Area->>SMRM: CreateStudentMediaRequest(StudentMediaRequest)
    SMRM->>MCM: CreateMediaContent (if brand-new book)
    SMRM->>Mail: notify student "request received" (ALTERNATEFORMAT_Email_StudentAlternateMediaRequestsNotification)
    Note over Job: No UI caller found for any of this - staff side is stub-free but unreachable
    Job->>Job: CreateMediaJob / assign volunteer / ChangeMediaJobStatus (x4 tracks)
    Job->>SMRM: MarkMediaJobAsCompleted(job, availableStart, availableEnd)
    SMRM->>SMRM: compute next MediaRequestStatus per line (proof-of-purchase rule)
    alt proof of purchase required
        SMRM->>Mail: notify "pending proof of purchase"
        Student->>SMRM: UploadProofOfPurchase(receipt)
        Job->>SMRM: AcceptProofOfPurchaseReceipt (staff only)
        SMRM->>Mail: notify "ready to download"
    else no proof required
        SMRM->>Mail: notify "ready to download"
    end
    Student->>Area: StudentFiles/List - download file
```

### Equipment loan and return

```mermaid
flowchart LR
    A[Staff/inventory user picks product(s)] --> B{Available in requested window?}
    B -- "caller must check via GetProductAvailability<br/>(no server-side enforcement)" --> C[MakeLoan: one InventoryLoanGroup + N InventoryLoan rows]
    C --> D[InventoryProductSnapshot reason=Product_Loaned]
    D --> E[async: CreatePointOfContact on student's case record]
    C --> F[Product in use]
    F --> G[ReturnLoan: sp_Inventory_ReturnLoan]
    G --> H[Row moves Active table -> Returned/Archive table<br/>ReturnedStatus = admin-defined InventoryLoanStatus]
    H --> I[InventoryProductSnapshot reason=Returned_Loan]
    I --> J[async: CreatePointOfContact 'returned']
    G --> K[Product available again]
```

## Notifications and documents

| Trigger | Recipient | Setting / template | Notes |
|---|---|---|---|
| Student submits an alt-format request | Student | `ALTERNATEFORMAT_Email_StudentAlternateMediaRequestsNotification` | Lists every book/ISBN just requested. `[CODE]` |
| A request line becomes ready to download | Student | `ALTERNATEFORMAT_Email_ReadyToDownloadFileStudentNotification` | Fired both from direct job completion and from proof-of-purchase acceptance. `[CODE]` |
| A request line becomes pending proof-of-purchase | Student | `ALTERNATEFORMAT_Email_FilePendingOfProofOfPurchaseStudentNotification` | `[CODE]` |
| A proof-of-purchase receipt is rejected | Student | `ALTERNATEFORMAT_Email_ProofOfPurchaseReceiptRejectedNotification` | `[CODE]` |
| A request line is cancelled (job cancelled by staff) | Student | `ALTERNATEFORMAT_Email_CancelledStudentRequestNotification` | `[CODE]` |
| Inventory reservation made | `NotificationEmails` list on the reservation, if `BeNotified` | *(no `Setting`/mail-merge code found; Phase 4 confirms the data lives in `InventoryV2_ReservationGroup.NotificationEmails`/`BeNotified` — populated on the one live reservation — not in the parallel, always-empty per-product `InventoryV2_Reservation_x_Product` columns of the same name; no sender code was located for either)* | `[CODE]`/`[NEEDS-HUMAN]` |
| Equipment loan agreement / asset-tag label | Printed document, not email | `MailMergingManager` codes `InventoryProductLoan_*`/`InventoryProducts_*` (incl. barcode image) | Connects to M17; this module only supplies the field values. `[CODE]` |

All alt-format emails route through the generic `MailMergingEmailManager`/`EmailManager` (M17), sent as the
system (`OpContext.WhoAmI = 0`), and are silently skipped (logged as a warning, not an error) if the
mail-merge template for that `Setting` is inactive. `[CODE]`

## Permissions and settings

**Student-side web gates** (stacked `AuthorizeAttribute`s on the `AlternateFormat` MVC Area, evaluated in this
effective order): `ClockWorkRegisteredStudentRequired` → `AlternateFormatAccommodationRequired` →
`AlternateFormatConfidentialityAgreementRequired` → `AlternateFormatLicenseRequired` (always passes — see
Pain points). `[CODE]`

**Alt-format settings** (`Setting` enum, module `ALTERNATEFORMAT_*`/`INVENTORYSYSTEM_*`, plus legacy
per-user `eSettingCode.SETTING_*`):

| Key | Purpose |
|---|---|
| `SETTING_AlternateFormat_EnableAlternateFormat` | per-user, module enable flag `[NEEDS-HUMAN: confirm scope - per-user vs. effectively global]` |
| `SETTING_AlternateFormat_User` | per-user, marks a staff account as an alt-format user (mirrors `Inventory_User`) |
| `SETTING_AlternateFormat_MediaContentRequireProofOfPurchase` | default proof-of-purchase requirement |
| `SETTING_AlternateFormat_SchoolBookSearchProviderReportId` | Reports-engine report id backing the "local" book search provider |
| `SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction` | per-user toggle: built-in vs. institution-defined course-equivalency SQL |
| `SETTING_AlternativeFormat_{AlternateTextBook,Article,AudioFile,CoursePack,Document,Exam,Other,VideoFile}DynamicFormId` | per-category Dynamic Form id (note the inconsistent `AlternateFormat_`/`AlternativeFormat_` prefixing between the two setting families - likely a legacy naming drift, see Pain points) |
| `ALTERNATEFORMAT_Accommodation_Template_Control_Id` | comma-list of accommodation control IDs that grant module access |
| `ALTERNATEFORMAT_Accommodation_to_FormatTypes_Mappings` | JSON: accommodation → allowed formats |
| `ALTERNATEFORMAT_AllowStudentsToSelectPreferredFormatTypeWhenSubmittingAltFormatRequest` | master toggle for rule above |
| `ALTERNATEFORMAT_Email_{StudentAlternateMediaRequestsNotification,ReadyToDownloadFileStudentNotification,FilePendingOfProofOfPurchaseStudentNotification,ProofOfPurchaseReceiptRejectedNotification,CancelledStudentRequestNotification}` | mail-merge template selectors |
| `ALTERNATEFORMAT_{Welcome,StudentConfidentialityAgreement,StudentFiles,StudentRequestByCourse,StudentRequestBySearching,StudentRequests,NewMediaContentRequest,RequestsSubmittedThankYou,RequestsSubmittedFailed}PageText`/`...PageTitleText` | CMS-style editable copy for every portal screen |
| `ALTERNATEFORMAT_StudentConfidentialityAgreementText` | the agreement text itself |
| `ALTERNATEFORMAT_LastModifiedTime` | cache-invalidation timestamp |

**Inventory settings:**

| Key | Purpose |
|---|---|
| `SETTING_Inventory_User` | per-user, marks a staff account as an inventory user |
| `SETTING_Inventory_IsInventoryAdmin` | per-user, full-access override for all catalogs/categories/admin ops |
| `SETTING_Inventory_AllowedCatalogIds` | per-user, concatenated-int-list ACL of catalog IDs; defaults to `[1]` only if truly never set |
| `INVENTORYSYSTEM_ProductBarcodePrefix` | prefix used server-side (in the stored procedure) when generating a new product's barcode |
| `INVENTORYSYSTEM_TempFilesPath` | scratch-file path (purpose not traced further) |
| `INVENTORYSYSTEM_LastModifiedTime` | cache-invalidation timestamp |

**Inventory authorization (ASP.NET Core policy-based, distinct mechanism from the web gates above):**
`InventoryAdminRequirement`/`Handler`, `InventoryCatalogAllowedRequirement`/`Handler` (parameterized by
catalog id), `InventoryCategoryAllowedRequirement`/`Handler` (parameterized by category) — all three defer to
`PeopleGroupManager.IsAdmin` first, then `SETTING_Inventory_IsInventoryAdmin`, then (catalog/category variants
only) the allowed-ID list. These use `Microsoft.AspNetCore.Authorization`, a different framework from
`ClockWorkWeb`'s classic ASP.NET `System.Web.Mvc`/OWIN stack — strong evidence this permission model targets
an ASP.NET Core API surface not present in this decompile (see Open questions). `[CODE]`

## Integrations and jobs

- **Google Books API** — `GoogleBookSearchProvider` (Phase 1 finding, confirmed in use via
  `BookSearchProviderFactory`). `[CODE]`
- **Institution-defined "local" book search** — not a real external integration; delegates to the Reports
  engine (M18) via a staff-configured report id, so it can be wired to any data source a report can reach
  (including, transitively, the university SIS via `UnivDataAccess`/`eExternalQueryDatabaseType` — not
  confirmed, inferred from the general Reports capability). `[CODE]`/`[INFERRED]`
- **BarcodeLib (Code-39 rendering)** — `Common.Barcode.ProductBarcodeAdapter`, invoked only from the mail-merge
  engine (M17), not called directly by any Inventory manager method. `[CODE]`
- **Case-management point-of-contact log** (M05/M09) — every `MakeLoan`/`ReturnLoan` fires an async
  `PointOfContactManager.CreatePointOfContact` built from the `InventoryProductSnapshot` just taken, so an
  equipment loan/return shows up in a student's/staff's contact history. `[CODE]`
- **Dynamic Forms** (M16) — both sub-domains attach custom per-type metadata forms: alt-format per
  `eMediaContentCategory`, inventory per `InventoryCategory`. `[CODE]`
- **Scheduled jobs: none found.** `Common.Core.Jobs/ExecutingJobs` (the complete list of 7 Hangfire jobs from
  Phase 1) contains nothing for either sub-domain, despite the DAO layer explicitly supporting overdue-loan and
  job-due-date queries. No reminder email setting for an overdue loan or an approaching job due date was found
  either. `[CODE]`
- **Data lifecycle / "marked for deletion"** (M21) — `MarkedForDeletionInventoryFiles` is a registered but
  **completely empty** implementation class (no members at all); Inventory participates in the generic
  marked-for-deletion registry in name only. `[CODE]`

## DB objects referenced

**Phase 4 note:** the full live-DB export (`04-all-procedures-views-functions.csv`, `01-tables-and-columns.csv`)
lets this section be corrected rather than just expanded. Two things changed: (1) the live procedure count for
Alternative Format is **38, not 32** — four procedures exist in the database with no match in the Phase 1-3
C#-grep pass (`sp_AlternateFormat_CancelMediaJob2`, `MarkMediaJobAsCompleted2`, `MediaContentWithFormats`,
`RemoveStudentMediaRequestInfoList` — all four are genuinely called by the current C#, just missed by the
earlier text search; see business rule 23); and (2) four tables referenced by the decompiled C#/SQL text do
**not exist** in the live schema at all (`AlternativeFormat_MediaContentImage`,
`AlternativeFormat_Student_MediaContentFile_Download`, `InventoryV2_ProductImage`,
`InventoryV2_AttachedFileData` — see open question 11), while four tables exist live that weren't previously
named (`AlternativeFormat_Archive_MediaJob`, `AlternativeFormat_Cancelled_MediaJob`,
`AlternativeFormat_Completed_MediaJob`, `InventoryV2_Reservation_x_Product`). All 36 procedures named in the
Phase 4 task (32 `sp_AlternateFormat_*` + 4 `sp_Inventory_*`, now reconciled to the live 38+4) were read in
full; see Business rules 15-30 and the Entity <-> table mapping tables above for what they show. `[CODE]`

**Alternative format tables (19 live):** `AlternativeFormat_MediaContent`, `AlternativeFormat_MediaContent_x_Course`,
`AlternativeFormat_MediaContent_x_MediaContentFormat`, `AlternativeFormat_MediaContentFile`,
`AlternativeFormat_StudentMediaRequest`, `AlternativeFormat_StudentMediaRequestDetail`,
`AlternativeFormat_Archive_StudentMediaRequestDetail`, `AlternativeFormat_ProofOfPurchaseInfo`,
`AlternativeFormat_MediaJob`, `AlternativeFormat_Archive_MediaJob`, `AlternativeFormat_Cancelled_MediaJob`,
`AlternativeFormat_Completed_MediaJob`, `AlternativeFormat_MediaJobStatus`, `AlternativeFormat_MediaJobNote`,
`AlternativeFormat_MediaJob_x_Volunteer`, `AlternativeFormat_Archive_MediaJob_x_MediaJobStatus`,
`AlternativeFormat_VolunteerWorkingHours`, `AlternativeFormat_Vendor`, `AlternativeFormat_Publisher`. **Not
found live** despite being referenced in decompiled code: `AlternativeFormat_MediaContentImage`,
`AlternativeFormat_Student_MediaContentFile_Download`.

**Alternative format stored procedures (38 live):** the full list from the task brief, all read in Phase 4 —
`sp_AlternateFormat_AllMediaContent`, `AssignedJobVolunteer`, `CancelMediaJob` (**deprecated**),
`CancelMediaJob2`, `ChangeMediaJobStatus`, `CreateMediaContent`, `LoadAllVolunteerWorkingHoursByVolunteerId`,
`LoadAvailableMediaContentFiles`, `LoadAvailableMediaContentFilesByMediaContent`,
`LoadJobVolunteerAssignedToJobId`, `LoadJobVolunteerById`, `LoadJobVolunteerByVolunteerAndJobId`,
`LoadJobVolunteerByVolunteerId`, `LoadMediaContentFilesByStudentId`,
`LoadVolunteerWorkingHoursByVolunteerAndJobId`, `MarkMediaContentRequestedAsCompleted`,
`MarkMediaJobAsCompleted` (**deprecated**), `MarkMediaJobAsCompleted2`, `MediaContentByCategory`,
`MediaContentByCourseUsingEquivalentCoursesAlt(_UserDefined)`, `MediaContentById`, `MediaContentByISBN`,
`MediaContentByPublisher`, `MediaContentByTitle`, `MediaContentFileByContentId`, `MediaContentFileByFormatId`,
`MediaContentWithFormats`, `RemoveStudentMediaRequestInfo`, `RemoveStudentMediaRequestInfoList`,
`SearchMediaContent`, `SearchMediaContentFile`, `SearchMediaContentFileUsingEquivalentCoursesAlt(_UserDefined)`,
`SearchMediaContentUsingEquivalentCoursesAlt(_UserDefined)`, `UpdateMediaContent`, `UploadProofOfPurchase`.
Also calls the generic CSV-splitting table-valued function `SplitOrderIDs(csv, delimiter)` (course-id lists and
bulk request-detail-id lists) and the course-equivalency functions `EquivalentCoursesAlt`/
`EquivalentCoursesAlt_UserDefined` (currently byte-identical — business rule 25).

**Inventory tables (15 live):** `InventoryV2_Catalog`, `InventoryV2_Category`, `InventoryV2_Product`,
`InventoryV2_ProductGroup`, `InventoryV2_ProductStatus`, `InventoryV2_ProductSnapshot`, `InventoryV2_Location`,
`InventoryV2_ActiveLoan`, `InventoryV2_LoanGroup`, `InventoryV2_LoanStatus`, `InventoryV2_ReturnedLoan`,
`InventoryV2_Reservation`, `InventoryV2_Reservation_x_Product`, `InventoryV2_ReservationGroup`,
`InventoryV2_AttachedFile`. Also joins the shared `people`/`peoplemingroup` tables (M01) for display names.
**Not found live**: `InventoryV2_ProductImage`, `InventoryV2_AttachedFileData`.

**Inventory stored procedures (4 live, unchanged from Phase 1):** `sp_Inventory_CreateProduct`,
`sp_Inventory_UpdateProduct`, `sp_Inventory_ReturnLoan`, `sp_Inventory_Delete_Category`. Also calls a shared
table-valued helper function, `SplitStrings2(csv, delimiter)`, to turn the caller's allowed-category CSV into a
joinable set — a different generic CSV-splitter than Alternative Format's `SplitOrderIDs`, one more small
sign the two sub-domains were built separately.

**Architectural note (expanded in Phase 4):** AlternativeFormat is almost entirely stored-procedure-driven (38
procs, very little inline SQL seen); Inventory is almost entirely inline-ADO.NET-driven (4 procs total, every
search/list query is a hand-built `SELECT` in `QueryStorageInventory*.cs`). The live foreign-key list shows the
same split in miniature: nearly every Inventory table relationship is a real, enforced FK, while several
Alternative Format job/volunteer tables (`MediaJob_x_Volunteer`, `MediaJobNote`, `VolunteerWorkingHours`,
`Archive_MediaJob_x_MediaJobStatus`) are linked to `MediaJob` by column-name convention only, with no FK
constraint at all — the two sub-domains were evidently built by different hands or in different eras, and that
shows up in referential-integrity discipline as well as in SQL style. `[CODE]`

## UI entry points

### Alternative format (web `Areas/AlternateFormat` — real, live, student-facing)

| Controller | Role | Purpose |
|---|---|---|
| `AlternateFormatHomeController` | Student | Landing/welcome page (`[AllowAnonymous]`, settings-driven title/body text). Layout = `[NEEDS-HUMAN]` |
| `StudentConfidentialityAgreementController` | Student | Display + record signature of the module confidentiality agreement; gate for everything below. Layout = `[NEEDS-HUMAN]` |
| `StudentRequestsController` | Student | New request by course / by free-text search, create-new-catalog-content form, request list, proof-of-purchase upload (two-step: metadata then file). Layout = `[NEEDS-HUMAN]` |
| `PendingRequestsCartController` | Student | Session cart: view/add/submit/clear pending request lines before final checkout. Layout = `[NEEDS-HUMAN]` |
| `StudentFilesController` | Student | "My Files" — paginated, term-filtered list of completed/downloadable files. Layout = `[NEEDS-HUMAN]` |
| `MediaContentController` | Student | Single action: streams a content item's thumbnail image. Layout = `[NEEDS-HUMAN]` |
| `MessageHandlerController` | Student | Terminal redirect targets for the four gate-failure cases (not registered / no accommodation / no license). Layout = `[NEEDS-HUMAN]` |

**No staff-facing screen was found** for any job/volunteer/vendor/publisher/catalog operation, in
`ClockWorkWeb` (`admin`, `staff`, `ctrls/Staff`, or any other Area), in `ClockWorkAPI`, or in `DynamicScreens`
— all grepped and empty. `[CODE]`/`[NEEDS-HUMAN]`

### Inventory

**No UI entry point of any kind was found** — not in `ClockWorkWeb` (no controller or view-model references
any `Inventory*Manager`/`Inventory*ClientManager` type anywhere in the project), not in the WinForms client
code present in this decompile (`ClockWorkAPI`, `DynamicScreens`, `ReportFunctions` all grepped, zero hits),
and not in `ReportFunctions`. The full three-mode client-manager stack
(`Common.ClientManager.Core.Inventory.*` for WinForms-through-WCF, `Common.Rest.ClientManager.Core.Inventory.*`
for REST, plus the ASP.NET-Core claims-based authorization handlers in `Common.Web.Security`) is completely
implemented with no caller. `[CODE]`/`[NEEDS-HUMAN]`

## Open questions [NEEDS-HUMAN]

1. **Is there a staff screen for alt-format job/volunteer/vendor/publisher management anywhere outside this
   decompile** (a separate app, an undecompiled WinForms project, or a manual/SQL-only workflow)? Every
   operation needed to actually run the conversion pipeline exists in code but has zero confirmed caller.
2. **Is Inventory used at all at UVic?** `[RESOLVED — Phase 4 DB export, 2026-11-04]` **Yes.** `InventoryV2_Product`
   holds 142 rows and `InventoryV2_ProductSnapshot` holds 852 audit rows, most recently modified 2026-04-07
   (~7 months before this export), plus a light real transaction history (3 loan transactions/5 product-loans
   all returned, 1 reservation, 33 categories, 19 locations). Zero code-side UI callers across all three
   client modes plus real, recently-touched data means it is almost certainly managed through a client outside
   this decompile — most likely the missing WinForms desktop host (see question 1). Remaining question: confirm
   which external client is actually in use, so a rebuild can scope a replacement UI rather than treat this as
   a removal candidate. `[CODE]`
3. What are the actual live values in the three admin-editable lookup tables — `MediaJobStatus`,
   `InventoryProductStatus`, `InventoryLoanStatus`? `[PARTIALLY RESOLVED — Phase 4]` Row *counts* are now known
   (21 / 5 / 4 respectively), but the export captured schema and counts, not row contents — the actual status
   label text (e.g. whether `MediaJobStatus` has a row literally named `"Created"`/`"Completed"`/`"Cancelled"`
   to match the hardcoded strings the "2" procedures insert) is still `[NEEDS-HUMAN]`.
4. What triggers `MediaRequestStatus.In_Progress`, `Ready_To_Pick_Up_or_Download`, and `Delivered`? No C#
   call site sets any of these three explicitly in this pass — plausibly a staff screen that wasn't found, or
   values only ever set by direct DB/SQL edits. Still open after Phase 4: none of the 36 stored procedures read
   set these three values either.
5. Who (if anyone) receives the `InventoryReservationGroup.NotificationEmails` when `BeNotified` is true?
   `[PARTIALLY RESOLVED — Phase 4]` We now know *where* the data actually lives — the group-level
   `varchar`/`bit` columns, populated on the one live reservation, not the parallel per-product-line columns on
   `InventoryV2_Reservation_x_Product` (confirmed zero rows ever, business rule 30) — but no sender code was
   found for either, so "who/what sends it" is still `[NEEDS-HUMAN]`.
6. Confirm whether `SETTING_AlternateFormat_EnableAlternateFormat` is actually read anywhere as a hard gate
   (it was found declared but a caller was not traced in this pass) or if the module is effectively always on
   once a student clears the accommodation gate.
7. What does `INVENTORYSYSTEM_TempFilesPath` actually get used for? Declared but caller not traced.
8. Confirm the intended purpose of `Common.Public.Entities.AlternativeFormat.ContactInfo` — a generic contact
   shape with no confirmed reader/writer found in this pass.
9. **New from Phase 4 — is Alternative Format actually used at all?** Every live table in this sub-domain is
   empty except the admin-configured `MediaJobStatus` lookup (21 rows, plausibly seeded at setup rather than
   hand-entered) — no student has ever submitted a request, no catalog entry, vendor, or publisher has ever
   been created, in this production database. Confirm with staff whether the portal has simply never launched,
   whether it ran briefly and was later purged, or whether this export is from an environment that predates
   go-live. This changes the rebuild calculus: if truly never used, the whole student-and-staff stack may be
   better treated as a reference implementation to adapt than as a live system with data to migrate.
10. **New from Phase 4 — does anything enforce licensing/authorization where `AlternateFormatLicenseRequiredAttribute`
    (CW-M14-015) hardcodes `return true`?** None of the 36 Alternative Format/Inventory procedures reference
    licensing, so this pass found no SQL-level check filling that specific gap — but the live database does
    hold a real, populated, generic per-product license mechanism (`LicenseSystem_LicenseInfo`/`LicenseKeyInfo`/
    `ProductInfo`, 21 product rows, read through `Common.DAO.Impl.LicenseKeyDAO.GetProductKey(productName)`,
    entirely separate from this module's tables) that other ClockWork modules may call instead. Confirm whether
    any module actually calls this generic check, and if so, whether "Alternate Format" was simply never
    registered as one of its product names — which would mean the gate is a plain omission, not a deliberate
    design choice. `[CODE: table LicenseSystem_ProductInfo has 21 rows; class Common.DAO.Impl.LicenseKeyDAO]`
11. **New from Phase 4 — four C#/SQL-referenced tables do not exist in the live schema**:
    `AlternativeFormat_MediaContentImage`, `AlternativeFormat_Student_MediaContentFile_Download`,
    `InventoryV2_ProductImage`, `InventoryV2_AttachedFileData`. Were these ever actually deployed to this
    database, dropped in a past migration, or does this database simply predate them? This bears directly on
    whether local thumbnail caching (CW-M14-027), student download-audit logging, the Inventory product
    "picture" field, and attached-file binary storage (CW-M14-036) are silently non-functional in production
    right now, or whether the export is simply incomplete. `[CODE: tables absent from 01-tables-and-columns.csv
    and 04-all-procedures-views-functions.csv]`

## Pain points and improvement ideas

- **Whole-feature "dead" staff UI, twice over.** This module repeats the "complete layered stack, zero UI
  caller" pattern found in M12/M13, but at a larger scale: here it's the entire staff half of Alt-Format *and*
  the entire Inventory feature (both halves), not just a sub-screen. A rebuild should treat "does anyone
  actually use this" as the first question for both, before re-implementing any of it. Observation.
- **No double-booking protection for equipment.** `MakeLoan`/`MakeReservation` are bare inserts; nothing in
  the DAO/Core layer stops the same product being loaned and reserved for overlapping windows, or loaned
  twice. Any caller must remember to check `GetProductAvailability` first and there is no DB constraint as a
  backstop. Observation.
- **Overdue-loan detection exists but is wired nowhere.** `GetOverDueDateActiveLoans`/
  `GetActiveLoansByDueDateInLessThan` have no scheduled job, no reminder email setting, and no confirmed UI
  caller — overdue equipment would silently sit overdue forever unless someone manually queries for it.
  Observation.
- **Permission checks are inconsistent across write operations.** Only `InventoryProductManager.DeleteProduct`
  enforces `IsInventoryAdmin` in the manager layer itself; create/update product, make-loan, and
  make-reservation have no equivalent check in `Common.Core` — any enforcement depends entirely on a caller
  layer that, per the UI findings above, doesn't appear to exist. Observation.
- **Two different legacy setting-key prefixes for the same sub-domain** (`SETTING_AlternateFormat_*` for
  feature toggles vs. `SETTING_AlternativeFormat_*` for per-category dynamic-form IDs, alongside the newer
  `ALTERNATEFORMAT_*` prefix for the `Setting` enum family) suggests at least three separate rounds of
  settings-system evolution touching this one module. A rebuild should normalize this to one naming scheme.
  Observation.
- **Proof-of-purchase failures fail silently.** `CreateStudentMediaRequest` logs and `continue`s past any
  failure to create/resolve a new catalog entry or to look up an external search result, leaving that request
  line un-persisted (`MediaContentRequestedInfoID = 0`) with no error surfaced to the student or the caller
  beyond a log line. Observation.
- **Category membership by string, not foreign key.** `InventoryProduct.CategoryName` and
  `InventoryCategory.CategoryName` (its primary key) are plain strings matched by exact/`LIKE`/prefix queries
  throughout the DAO layer (including a `SplitStrings2(csv,...)` table-valued-function join for ACL
  filtering) rather than an integer FK — renaming a category would require a careful cascading string update
  across every product row. Observation.
- **Two near-duplicate "returned loan" shapes** (`InventoryArchivedLoan` embedding a full
  `InventoryProductSnapshot`, vs. `InventoryReturnedLoan` extending `InventoryLoan` directly) exist for what
  is conceptually the same "closed loan" record, read by different DAO methods. Observation.
- **The live schema has drifted from what the decompiled C#/SQL text predicts, in both sub-domains, in a
  symmetric way.** Four tables the code references do not exist in the live database (two image/cache tables,
  one download-audit table, one attached-file-bytes table — open question 11), while a handful of tables exist
  live that aren't named anywhere in the earlier C#-grep pass (`AlternativeFormat_Archive_MediaJob`/
  `Cancelled_MediaJob`/`Completed_MediaJob`, `InventoryV2_Reservation_x_Product`) because they were only added
  through a later refactor (business rule 23) or were never wired up to any live feature. A rebuild should
  verify every table/procedure name against a fresh schema export rather than trust the decompiled source
  alone — this module is clean proof that the two can disagree. Observation.
- **Two deprecated stored procedures are still live and still work, right next to their replacements.**
  `sp_AlternateFormat_CancelMediaJob` and `sp_AlternateFormat_MarkMediaJobAsCompleted` are headed
  `-- DEPRECATED!!!` in the database itself but were never dropped; nothing stops a future direct-SQL script,
  report, or rediscovered caller from invoking the old pair and writing into the now-legacy
  `AlternativeFormat_Archive_MediaJob` table instead of the `Cancelled_MediaJob`/`Completed_MediaJob` tables
  the current C# actually reads. A rebuild migration should drop (or at least document as inert) the v1 pair.
  Observation.
- **Silent result truncation in catalog search.** `SearchMediaContent`/`SearchMediaContentFile` and their
  equivalent-courses variants all cap at `TOP(100)` with no count returned and no paging — a broad search term
  would silently drop matches beyond the 100th with no indication to the caller that results were cut off.
  Observation.
