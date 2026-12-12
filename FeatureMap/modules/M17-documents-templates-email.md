# M17: Documents, templates and email

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{Emailing,Files,MailMergeEntities,TPMailMan,Templates,FileStorage}`
(all 97 entity/enum files read in full), `ClockWorkServer.Contracts/.../{IMailing,IFileStorage,ILargeFileStreaming,ITemplate,IMailMerging,
IMailMergingDoc,IMailMergingEmail,IEmailAttachment,IAccommodationBatchLetterEmails,ITempFile}` (all contracts read in full),
`ClockWorkServer.Common.Services.Impl/{MailingServiceManager,FileStorageServiceManager,LargeFileStreamingServiceManager,
TemplateServiceManager,MailMergingServiceManager,MailMergingDocServiceManager,MailMergingEmailServiceManager,
EmailAttachmentServiceManager,AccommodationBatchLetterEmailsServiceManager}` (all read),
`Common.Core/TechnoPro/Common/Core/{EmailManager,FileStorageManager,Templates/TemplateManager,MailMerging/MailMergingManager,
MailMerging/MailMergingEmailManager,Emailing/EmailHistoryLoggerManager,Emailing/EmailAttachmentManager,TempFiles/TempFileManager,
FileStorages/*}` (read; `MailMergingManager.cs`, 7115 lines, read in large representative part — first ~1400 lines plus targeted
greps across the rest — not every one of its ~250 per-merge-code branches individually verified, see note under Business rules),
`Common.Core.SpireDoc/{MailMergingDocManager,AccommodationBatchLetterEmailsManager,MailMergeListManager}` (all read in full),
`Common.DAO.SpireDoc.Impl/{MailMergingDocDAO,MailMergingListDAO}` (MailMergingDocDAO read in full; MailMergingListDAO existence-
confirmed/partially read), `Common.DAO.Impl/Common/DAO/Impl/{MailMerging/*,Templates/TemplateDAO,Email/*,FileStorages/*,TempFiles/TempFileDAO}`
(SQL text read for all), `Common.DAO.MailBeeEmail/EmailDAO.cs` (read), `Common.DAO.MergedDocumentWord/Text/Pdf` and
`Common.MergedDocumentWord/Text/Pdf` (purpose and reference graph confirmed via `AllowedExtensionGroupAttribute`/`MergedDocumentFactory`
and `.csproj` reference search, not fully read line-by-line — Aspose implementation bodies are mechanical field-fill code),
`Common.Pdf/PdfFormUtility.cs` (read in full), `EmailClassLibrary/*` (`EmailOut.cs`, `EmailSoftware.cs`, `MeetingRequest.cs` read;
`MAPI.cs`/`MapiMessage.cs`/`MapiFileDesc.cs`/`MapiRecipDesc.cs`/`EmailTemplate.cs`/`SmtpSettings.cs`/`MailToClass.cs` existence-confirmed,
not individually read), `Common.Lookup` (existence-confirmed per Phase 1, not re-read). Cross-referenced (not re-read in depth): M04
(accommodation business rules/letter-trigger conditions), M08 (test/exam file uploads), M09 (reminder emails, `ClockWorkServerEmailReminderJob`),
M13 (lecture-note file uploads), M14 (alt-format/inventory file uploads and vendor emails), M16 (DynamicForms/CustomForms file uploads,
Online Forms/Surveys confirmation-email templates), M18 (Reports-engine batch-email function step), M20 (job scheduling — no confirmed
wiring found for this module's cleanup jobs), M22 (Updates file distribution, generic FileStorage/TempFile infrastructure — see resolved
question below).
Coverage: all 55 operations across the 9 WCF contracts above traced to a manager/DAO implementation (100%); all 20 enums across the
`Emailing`/`Files`/`MailMergeEntities`/`TPMailMan`/`Templates` domains plus the two `FileStorage` enums read and listed in full (the one
exception, `eMailMergeCode`, is a 254-member placeholder-code catalog rather than a status/type enum — its full value list is not
reproduced here; see Statuses section for why and where to find it).

## Purpose

This module is Clockwork's document-and-correspondence engine: it lets the accessibility office define reusable letter/email
**templates**, fill them with live student/course/appointment/accommodation data through a **mail-merge** placeholder-code system,
turn the result into an output **document** (Word/PDF/HTML/plain text) or an outgoing **email**, and **send** that email through a
single institution-configured SMTP server. Its single most important real-world job is generating and delivering the accommodation
letter that tells an instructor or student what accommodations apply to a course — everything else (mailing labels, exam sheets,
batch notifications, confirmation emails for other modules' forms) reuses the same engine. `[CODE]`/`[INFERRED]`

## Actors and roles

- **Student / Instructor** — download their own generated accommodation letter from the web portal, with or without logging in
  (a hashed-link "external access" variant exists). An instructor can confirm they have reviewed a letter. `[CODE]`
- **Accessibility-office staff** — the implicit audience for almost everything else: they are the recipients of most automatically
  generated notification emails (cross-ref every other module's "Notifications" section), and — per the evidence below — appear to be
  the only people who can create or edit a template, and then only through the WinForms desktop client (or whatever calls
  `TemplateClientManager` on the client side), not through any web screen found in this decompile. `[CODE]`/`[NEEDS-HUMAN]`
- **System/other modules** — by far the heaviest "actor." Every other business module that needs to notify someone or produce a
  letter/label/report calls into this module's `EmailManager`/`MailMergingManager`/`MailMergingEmailManager`/`MailMergingDocManager`
  rather than owning its own send logic. `[CODE]`
- **TechnoPro support (desktop client only, confirmed partially outside this decompile)** — the one write path to the Template
  library (`ITemplate.CreateNewTemplate`/`UpdateTemplate`/etc.) has a confirmed caller only in `Common.ClientManager.Core`'s
  `TemplateClientManager`, which is the WinForms "through-server" client-manager layer; no `.aspx`/MVC page, WinForms `Form`, or
  "Local" web-tier implementation calling it was found. `[CODE]`/`[NEEDS-HUMAN]` (cross-ref the still-open Phase 1 question of
  whether the desktop client itself is still installed/used at this institution).

## Key open question (per Phase 1): where does `FileStorage` belong?

**Conclusion: M22 is correct. `FileStorage` (the `BasicFileInfo`/`FileIdentifier`/`InMemoryFile`/`StreamingFile` entities,
`eFileSource`/`eServerStorageSpecialFolders` enums, and the `IFileStorage`/`ILargeFileStreaming` WCF contracts) is generic
platform file-transport infrastructure, not a document/email feature, and this module's own code never actually calls it.**
Traced in full, for both the entity-tree and DTO-tree halves Phase 1 disagreed about:

1. **The `eFileSource` tag list itself is the first piece of evidence.** Of its 12 values —
   `AlternativeFormat_MediaContentFile/CoverImage/Thumbnail/ProofOfPurchaseReceipt`, `Inventory_ProductAttachment/ProductImage`,
   `TestBooking_ClassTestDefinition`, `ServiceProvider_LectureNote`, `DynamicForms_SingleFile/FileList`, `Email_TemplateAttachment`,
   `CustomForms_Files` — **only one (`Email_TemplateAttachment`) names this module**; the other eleven belong to M14, M08, M13 and
   M16. `[CODE]`
2. **`IFileStorage` (`GetFile`/`SaveFile`) is not even about the generic blob store.** Tracing `FileStorageServiceManager`
   (its WCF implementation) shows it delegates straight to `FileSystemStorageManager`, keyed either by a raw server folder path or
   by `eServerStorageSpecialFolders` — whose only two non-trivial values, `UpdatesComputer`/`UpdatesPublic`, resolve (via
   `ServerStorageSpecialFolderAdapter`) to `ClockWorkUpdateSystemPathVariables.UPDATES_COMPUTER_PATH`/`UPDATES_PUBLIC_PATH` —
   i.e. this WCF operation's real job is **serving/storing client and web software-update package files**, the M22
   `Common.Core.Updates` subsystem. `[CODE]`
3. **A same-named-but-unrelated class makes this easy to misread**: `TechnoPro.Common.Core.FileStorageManager` (singular "File"),
   which implements `IFileStorageManager` (also singular) and is unrelated to item 2's `FileSystemStorageManager` despite the
   similar name — it is a *third*, separate class whose `LoadFile`/`SaveFile`/`GetFileVersion` operate on `FileStructure`/`FileType`
   objects from the `Updates` entity domain. **This is flagged explicitly so a rebuild doesn't conflate three different
   "file storage manager" classes that happen to share near-identical names**: (a) `Common.Core.FileStorageManager`/
   `IFileStorageManager` — Updates file-type registry; (b) `Common.Core.FileStorages.FileSystemStorageManager` — implements that
   *same* `IFileStorageManager` interface (confirmed: `FileSystemStorageManager : IFileSystemStorageManager, IFileStorageManager`)
   plus its own `IFileSystemStorageManager`, and backs the WCF `IFileStorage` contract; (c) `Common.Core.FileStorages.
   DbFilesStorageManager`/`Common.Core.Azure.AzureFilesStorageManager` — implement a *fourth*, differently-named interface,
   `IFilesStorageManager` (**plural** "Files"), and back `ILargeFileStreaming` and the generic cross-module blob store described
   next. `[CODE]`
4. **`ILargeFileStreaming` (`Download/UploadLargeFile`, `Download/UploadLargeTempFile`, all ×2 for async) is the genuine generic
   blob-storage transport**, implemented by `LargeFileStreamingServiceManager` which resolves `IFilesStorageManager` from the IoC
   container and calls straight through. Its real implementations — `DbFilesStorageManager` (DB-blob) and
   `AzureFilesStorageManager` (Azure Blob) — are confirmed to exist side by side behind the same interface; which one is actually
   selected at runtime is a Unity container registration this pass did not locate (`[NEEDS-HUMAN]`). Both store file *bytes*
   (`FileStorage_FilesData`/`FileStorage_TempFilesData` tables, or Azure blobs) separately from file *metadata*
   (`FileStorage_Files`/`FileStorage_TempFiles`, handled by a third DAO, `FilesStorageDAO`) — a metadata-index-plus-swappable-backend
   design, confirmed by the stored procedures named in the Phase 1 brief
   (`sp_FileStorage_DeleteTempFilesData`/`DeleteTempFilesOlderThan`/`MoveTempFileDataToPersistentStorage`/
   `MoveTempFileToPersistentStorage`, all in `DbFilesStorageDAO.cs`). This is unambiguously **reusable platform storage
   infrastructure**, architected to be backend-agnostic, not a feature of any one module. `[CODE]`
5. **A confirmed caller outside M17 exists**: `Common.Core.CustomForms.CustomDataManager` (M16) resolves
   `IFilesStorageManager` directly to store a custom-form file upload. Combined with `Common.DAO.Impl.DynamicForms.
   DynamicFileStorageDAO`/`IDynamicFileStorageDAO` (also M16), this confirms the abstraction is genuinely consumed by at least one
   other module's business logic, not merely referenced by a shared enum. `[CODE]`
6. **The clincher: this module's own code never calls any of it.** A targeted search of every Templates/MailMerging/Emailing
   manager and DAO (`Common.Core/Templates`, `Common.Core/MailMerging`, `Common.Core/Emailing`, `Common.DAO.Impl/Templates`,
   `Common.DAO.Impl/Email`, `Common.DAO.SpireDoc.Impl`) for `IFilesStorageManager`/`FilesStorageDAO`/`DbFilesStorageManager`/
   `FileSystemStorageManager` found **zero hits**. Templates store their document/email content in their own dedicated columns
   (`emailtemplates.emisc`/`ebodypdf`, see Data model), and email attachments live in their own dedicated table
   (`emailtemplatefiles`) — this module built its own narrow persistence rather than reusing the generic one. `[CODE]`

**Phase 4 live-database confirmation**: the production schema export settles this further and, per the ground rule against
documenting the same object twice, the full write-up of what it means lives in M22's own module file (cross-reference only
here). In short: `FileStorage_Files`/`FileStorage_TempFiles` (the metadata tables) exist but hold **0 rows** each; the
corresponding bytes tables `FileStorage_FilesData`/`FileStorage_TempFilesData` **do not exist in the live schema at all**;
and **none of the four `sp_FileStorage_*` stored procedures this module's own DAO calls
(`DeleteTempFilesData`/`DeleteTempFilesOlderThan`/`MoveTempFileDataToPersistentStorage`/`MoveTempFileToPersistentStorage`)
exist in the live database either** (`04-all-procedures-views-functions.csv` has zero hits for `*filestorage*`). This confirms
the FileStorage abstraction belongs in M22 (not here) and is itself unused/unprovisioned in production — see M22's module
file for the full finding and its bearing on Open question 6 below. `[CODE: live schema export]`

**Recommendation for the rebuild: keep `FileStorage` entirely in M22** (platform/generic infrastructure), and treat M17's actual
file-carrying types (`BinaryFile`/`SignedBinaryFile`/`TempFileContext`, the `Files` entity/DTO domain Phase 1 already placed here)
as this module's own, narrower concern — they are the types `Template.Document` and `TPMailAttachment.FileBytes` actually use, and
they persist through M17's own tables, not through `FileStorage`. **One more nuance worth flagging for a rebuild**: Phase 1's DTO
table separately assigned the `TempFiles` domain (`ITempFile`, 9 files) to M22, even though its Entities-side twin
(`TempFileContext`/`eTempFileUsage`, under the `Files` domain) was placed here. Tracing `ITempFile`'s implementation
(`TempFileManager`/`TempFileDAO`, backed by its own `tempfiles` table) shows it is used specifically by instructor exam-upload
staging (M08) and custom-file-upload staging (M16) — i.e. it is a *second*, smaller example of the same "generic staging utility
mis-filed under a feature module" pattern as `FileStorage` itself. This pass leaves Phase 1's `Files`-domain-to-M17 assignment as
given (it was not the question asked), but flags the inconsistency for whoever reconciles M17/M22's boundary. `[CODE]`/`[INFERRED]`

## Also resolved: which mail-merge pipeline is actually live — Aspose, or Spire?

**Neither "replaced" the other — they do two different jobs inside the same orchestration code, and the Phase-1-flagged
near-duplicate Aspose pair is genuinely dead.** Traced end to end:

- **Letter/document template merging — the main real-world use case — runs on Aspose, dynamically loaded by file extension,
  confirmed live.** `Common.Public.Entities.MailMergeEntities.Output.eAllowedExtensionGroup`'s `AllowedExtensionGroupAttribute`
  hard-codes, per group: Word (`.doc/.docx/.rtf/.txt`) → assembly `Common.MergedDocumentWord.dll`, class
  `TechnoPro.Common.MergedDocumentWord.WordMergedDocument`; Text/HTML (`.html/.htm/.txt`) → `Common.MergedDocumentText.dll`,
  `TextMergedDocument`; PDF (`.pdf`) → `Common.MergedDocumentPdf.dll`, `PdfMergedDocument` (with a `"Pdf Template"` license-key
  string — see Business rules). `Common.DAO.Impl.MailMerging.MergedDocumentFactory.GetMergedDocument` reads this attribute and
  does a literal `Assembly.LoadFrom` + `CreateInstanceAndUnwrap` — a **runtime plugin load**, not a compile-time project reference,
  which is why no `.csproj` references these assemblies. `[CODE]`
- **The Phase-1-flagged near-duplicate — `Common.DAO.MergedDocumentWord/Text/Pdf` — is confirmed dead.** The attribute names
  `Common.MergedDocumentWord.dll` (no `.DAO.` in the name); nothing anywhere names or loads the `Common.DAO.MergedDocumentWord/
  Text/Pdf` trio. A repo-wide `.csproj` reference search found no project referencing either family (expected — both are loaded by
  reflection, not referenced), but only the non-`DAO` family's class/assembly names appear in the one place that actually decides
  which to load. The `Common.DAO.*` trio is an abandoned, structurally identical copy. `[CODE]`
- **The actual caller of `MergedDocumentFactory` is `Common.DAO.SpireDoc.Impl.MailMergingDocDAO`** — i.e. the class living in the
  "SpireDoc" project is the one that invokes the *Aspose* engine for template merging, PDF-conversion of the final Word document
  (`ConvertDocxToPdf`, via `Aspose.Words.Document.Save(..., SaveFormat.Pdf)`), and inserted-sub-document handling. Spire.Doc inside
  that same class is used for exactly two narrower things: `GenerateOutputFileMailingLabels` (filling a label grid laid out as a
  Word table) and `GenerateDocumentFromPrintCodes` (building an arbitrary tabular document from structured print items — see Pain
  points for a striking piece of evidence about where this method came from). `[CODE]`
- **`Common.Pdf.PdfFormUtility`** (Aspose.Pdf AcroForm field-name discovery, the piece Phase 1 flagged as "distinct from the
  merge/render engines") is real, working code — and **confirmed to have zero callers anywhere in this decompile.** It is not used
  by the live PDF-template pipeline above (that path discovers codes via `IMergedDocument.ExtractUniqueCodes`, implemented inside
  `PdfMergedDocument` itself, presumably scanning for `#<code>#` text rather than AcroForm field names). `PdfFormUtility` looks
  like a standalone utility built for a fillable-PDF-form scenario that was never wired up to anything. `[CODE]`

**Bottom line for a rebuild:** model this as one pipeline with two renderer back ends chosen by output type (Aspose for anything
that is "fill a template with merge codes and produce Word/HTML/PDF," Spire.Doc only for the label-grid and raw-tabular print
layouts), not as two competing systems. Drop the `Common.DAO.MergedDocumentWord/Text/Pdf` trio and `Common.Pdf.PdfFormUtility`
entirely — neither is reachable.

## Also resolved: how do TPMailMan, MailBeeEmail and EmailClassLibrary relate?

**They are not three competing send mechanisms. There is exactly one live, server-side send engine; `EmailClassLibrary` is a
disconnected legacy desktop-tool helper; and a third, raw-SMTP calendar-invite class inside `EmailClassLibrary` has no caller at
all.**

- **`TPMailMan` (`TPMailMessage`/`TPMailAddress`/`TPMailAttachment`/`TPSmtpClient`/`TPMailResult`) is not an SMTP engine — it is
  this module's own DTO/value-object vocabulary for "an email" and "SMTP connection settings."** The one place that actually talks
  SMTP is `Common.DAO.MailBeeEmail.EmailDAO` (`IEmailDAO`), which every `EmailManager` operation delegates to, and which builds a
  MailBee.NET `Smtp`/`SmtpServer` directly from the fields of a `TPSmtpClient` object. `TPSmtpClient` having `Server`/`Port`/
  `Username`/`Password`/`SslProtocol` fields reads like a standalone SMTP client's config, but it is purely a settings carrier
  consumed by `EmailDAO`; no second, native (`System.Net.Mail`) SMTP path was found anywhere under `Common.Core`/`Common.DAO.Impl`.
  `[CODE]`
- **Call chain, confirmed end to end**: `IMailing.SendEmails` (WCF) → `MailingServiceManager` → `Common.Core.EmailManager`
  (builds/validates `TPSmtpClient` settings, resolves a default "from" address) → `IEmailDAO`/`EmailDAO`
  (`Common.DAO.MailBeeEmail`) → MailBee.NET `Smtp.Send`. `[CODE]`
- **`EmailClassLibrary` is a separate, legacy project with zero reference from any modern layer** (`ClockWorkWeb`, `Common.Core`,
  `ClockWorkController` all have no dependency on it). Its only referencing projects are `ClockWorkAPI` (WinForms-era business
  helpers), `ReportFunctions` (the WinForms staff reporting tool's `BatchEmailDialog`), and `ImportExportClassLibrary`. Tracing its
  `EmailOut.SendEmail(EmailSoftware, ...)` entry point shows it does not send mail server-side at all: for `EmailSoftware.Outlook`
  it drives the staff member's own installed Outlook via late-bound COM automation and calls the message's `Display` method (not
  `Send`) — i.e. it **pops open a pre-filled compose window and leaves sending to the human** — and for `EmailSoftware.MailTo` it
  builds a `mailto:` URI and shell-launches it. The enum also declares `Thunderbird`/`Groupwise`/`ClockWork`/`Smtp` values that the
  method's own logic never branches on — those paths silently do nothing. `[CODE]`
- **`EmailClassLibrary.MeetingRequest`** is a third, independent implementation again — raw `System.Net.Mail.SmtpClient`,
  building its own iCalendar (`.ics`)/`.vcs` MIME body for a calendar invite — but a repo-wide search found **no caller anywhere**
  in this decompile. It appears to be dead code; calendar invites/sync in this product are handled by the Exchange/Google-Calendar
  integrations documented in M10, not by this class. `[CODE]`

**Bottom line for a rebuild:** one send engine to carry forward (`EmailManager`/`TPMailMessage` vocabulary over MailBee.NET-style
SMTP), and two dead ends to leave behind (`EmailClassLibrary`'s Outlook/mailto helper — useful only if the desktop tools it serves
are themselves still used — and the unreferenced `MeetingRequest` class).

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M17-001 | Mail-merge placeholder-code catalog | System | ~254 predefined named codes (`#<code>#`), grouped into 13 categories (Courses, Appointments, Student, Exams, Tests, Accommodations, BaseCodes, InventoryProducts, InventoryProductLoans, AlternateFormatRequests/Publishers/MediaContent, ServiceProviders), each with a description, example output, expected .NET type, and optional alias names; plus free-form codes for DynamicForms fields, custom reports, web settings and a per-call custom dictionary that aren't baked into the enum. | `[CODE]` `eMailMergeCode`, `MailMergeCodeAttribute` | [CODE] |
| CW-M17-002 | Resolve merge-code values against live data | System | Given a context (student/course/appointment/exam/etc. id) and a list of codes, looks up each code's real value by querying the relevant module (Accommodations, Courses, Appointments, TestBooking, Inventory, AlternativeFormat, ServiceProvidersOriginal, People, Settings, Reports, or the caller-supplied custom dictionary), in a large per-code dispatch. | `[CODE]` `IMailMerging.LookupCodeValues`, `MailMergingManager` | [CODE] |
| CW-M17-003 | Discover which codes a template uses | Staff, System | Scans an uploaded Word/Text/PDF document template (via the live Aspose renderer for that format) or a stored email-template's XML for every `#<code>#`/`#~code~#` placeholder it contains, so the UI can show which fields need values. | `[CODE]` `IMailMerging.ExtractCodes`, `MailMergingDocManager.ExtractUniqueCodes`, `MailMergingEmailManager.ExtractUniqueCodes` | [CODE] |
| CW-M17-004 | Preview/test all codes against a sample record | Staff | Runs every known code against a sample student/appointment context so staff can see what a template would actually produce before using it live. | `[CODE]` `IMailMerging.TestAllMailMergeCodes`, `IMailMergingDAO.LoadSampleContextFromDatabase` | [CODE] |
| CW-M17-005 | Merge codes into a plain string/HTML fragment | System | A lighter-weight merge operation that returns merged text/HTML directly rather than a whole document or email — used where another module needs a merged snippet inline (e.g. a report cell). | `[CODE]` `IMailMerging.OutputText/MailMergeText` | [CODE] |
| CW-M17-006 | Generate a mail-merged document from a template | Staff, System | Fills an uploaded Word/Text/PDF/label template with merge-code values and returns a finished document in the requested output format. | `[CODE]` `IMailMergingDoc.MailMergeFromTemplate/FromDocument`, `MailMergingDocManager.OutputFile` | [CODE] |
| CW-M17-007 | Auto-generate a student's accommodation letter | Student, Instructor, Staff, System | Picks the right template automatically from settings (plain template-id setting, or an admin-configurable override-SQL lookup keyed by student/course), based on who the letter is for (student/instructor/staff) and whether an HTML or PDF variant is wanted (HTML only supported for the instructor variant), merges it, and — depending on who it's for — records a point-of-contact note (student), a "last viewed by instructor" timestamp (instructor), or stores a copy in the student's documents list (staff). | `[CODE]` `IMailMergingDoc.AutoMailMergeAccommodationLetter`, `MailMergingDocManager.AutoMailMergeAccommodationLetter/FigureOutWhichTemplateToUse` | [CODE] |
| CW-M17-008 | Generate one combined document across several courses | Staff, System | Produces a single document containing one merged "page"/section per course for a student with accommodations in multiple courses, or combines several unrelated merge contexts into one document. | `[CODE]` `MailMergingDocManager.MailMergeAccommodationLetter/MailMergeMultipleItemsToOneDocument` | [CODE] |
| CW-M17-009 | Generate mailing labels | Staff | Fills a label-grid template (modeled as a Word table) with one merged cell per recipient, using Spire.Doc rather than Aspose; clears unused trailing cells. | `[CODE]` `IMailMergingDoc.MailMergeMailingLabels`, `MailMergingDocDAO.GenerateOutputFileMailingLabels`, `LabelTemplate`/`MailMergeDefaultPrinterSettings` | [CODE] |
| CW-M17-010 | Generate exam-day "exam sheet" documents | Staff | A variant of the multi-context merge specifically for test/exam sittings, applying the institution's configured date/time display format (from Settings) to each sheet. | `[CODE]` `IMailMergingDoc.MailMergeExamSheets`, `MailMergingDocManager.MailMergeExamSheets` | [CODE] |
| CW-M17-011 | *(Built, apparently unrelated hard-coded layout)* Generate a tabular document from print items | Staff | Builds an arbitrary multi-section tabular Word/PDF document (header/footer page numbers, repeating table sections) from a list of typed "print items" (table start/row/footer, page title/break) rather than from a merge template — see Pain points for why its hard-coded column headers look out of place for an accessibility-office product. | `[CODE]` `IMailMergingDoc`/`MailMergingDocManager.GenerateDocumentFromPrintCodes`, `DocumentPrintItem`/`eDocumentPrintItemType` | [CODE] |
| CW-M17-012 | Mail-merge and store a signed/generated file on a student's record | Staff | Merges a template and stores the resulting file directly into a per-student dynamic-forms document/file-list field (used for the "signature button" workflow on a form), auto-detecting which file-list field to use from a setting if one isn't passed explicitly. | `[CODE]` `IMailMergingDoc.MailMergeAndStoreSignatureButtonFileInDocuments` | [CODE] |
| CW-M17-013 | *(Narrow, name suggests external integration)* Generate an accommodation letter for an "external logic rules" user | System | A WCF operation distinct from the normal `AutoMailMergeAccommodationLetter` path; its exact trigger/caller was not traced in this pass. | `[CODE]` `IMailMergingDoc.GenerateAccommodationLetterForExternalLogicRulesUser` | [CODE]/[NEEDS-HUMAN] |
| CW-M17-014 | Student/instructor downloads their own accommodation letter (logged in) | Student, Instructor | Web pages that call into the same auto-merge pipeline to let the logged-in user view/download the current letter for a course. | `[CODE]` `user/test/AccommodationsLetter(s).aspx`, `user/instructor/iletter(content).aspx` | [CODE] |
| CW-M17-015 | Download an accommodation letter via an unauthenticated hashed link | Student, Instructor (external) | An MVC "external access" area lets a letter be downloaded from an emailed link without a normal login, using a hashed student-id parameter instead of a session; matches the `instructorurl`/`studenturl` merge codes that put exactly this kind of link into an email. | `[CODE]` `Areas/Loa/Controllers/LoaLogicController.DownloadLetter(s)` (cross-ref M04 `Loa`/`ExternalAccess` area) | [CODE] |
| CW-M17-016 | Instructor confirms having reviewed a letter | Instructor | A control that records the instructor's acknowledgement/confirmation of having viewed a student's accommodation letter. | `[CODE]` `ctrls/Instructor/CtrlInstructorConfirmViewedLetter` | [CODE] |
| CW-M17-017 | Build an outgoing email from a stored template | System | Loads a template's email content (or its "email behind document" variant) as the base message, then replaces its merge-code placeholders. | `[CODE]` `IMailMergingEmail.MailMergeFromTemplateXml/FromTemplate/FromTemplateInWebSettings`, `MailMergingEmailManager.MailMerge` | [CODE] |
| CW-M17-018 | Generate an accommodation-letter email with the letter attached | Staff, System | Builds the notification email *and* the merged letter document in one call and attaches the document to the message — used by both the single-letter and multi-course batch paths. | `[CODE]` `IMailMergingDoc.MailMergeAccommodationSingleEmailWithLetterAsAttachment/MailMergeAccommodationEmailsWithLettersAsAttachments` | [CODE] |
| CW-M17-019 | Batch-generate the same templated email across many recipients/contexts | System | Runs one template against a list of merge contexts (e.g. one per row of a data table) and returns one finished message per context, keeping the original source row attached for traceability. | `[CODE]` `IMailMergingEmail.MailMergeMultipleEmailsFromTemplateXml/FromTemplateId/FromTemplateInWebSettings`, `MailMergingEmailManager.MailMergeAndReturnOriginalDataRows` | [CODE] |
| CW-M17-020 | Compose and send a system email directly | System | The base send operation: given a fully-formed message (or `to/from/subject/body` strings), resolves SMTP settings and sends through MailBee.NET. | `[CODE]` `IMailing.SendEmails`, `EmailManager.SendEmail(s)` | [CODE] |
| CW-M17-021 | Send with an explicit SMTP override | System, Staff | Sends using caller-supplied SMTP settings instead of the institution's configured default — e.g. for testing a different mail server. | `[CODE]` `IMailing.SendEmailWithOverrideSettings`, `EmailManager.SendEmail(TPSmtpClient,...)` | [CODE] |
| CW-M17-022 | Resolve the default "from" address | System | Checks an explicit default-from setting first, then a term-specific chain of twelve feature-area settings (appointment booking, instructor, intake, notetaking, self-registration, student accommodations, surveys, online forms, test/exam, workshops, plus two general ones), and finally falls back to the sending staff member's own email. | `[CODE]` `EmailManager.GetDefaultFromAddress` | [CODE] |
| CW-M17-023 | Batch email send with reporting/throttling | System | A batch-send wrapper used by other modules' bulk-notification features: optional test mode (redirects every message to an admin address and prefixes the subject/body), optional per-message delay, optional appointment-icon marking, and an optional end-of-run summary email (with per-message pass/fail) sent to an admin address. | `[CODE]` `EmailManager.SendEmails(IDictionary<MailMergeContext,TPMailMessage>, BatchEmailSendParameters)` | [CODE] |
| CW-M17-024 | *(Built, no confirmed trigger — see Open questions)* Scheduled/manual batch send of accommodation-expiry letters | Staff, System | Finds students whose accommodation letter for a course has never been sent, or (as *designed* — see BUG-M17-016, Business rule 9) was sent before the accommodations were last modified, within a configurable set of calendar date-range "campaign windows," and sends each a letter-attached email; a test mode runs the whole pass without actually sending or marking anything. | `[CODE]` `AccommodationBatchLetterEmailsManager.SendLetters/GetPotentialLettersToSendOut`, settings `SETTING_BATCH_ACCOMMODATION_LETTERS_ENABLED/TIME_FRAMES` | [CODE] |
| CW-M17-025 | Track per-student/course last-sent date for the batch run | System | Records and later queries the date a batch accommodation letter was last sent for a given student/course — intended to avoid re-sending unnecessarily, though per BUG-M17-016 the re-send branch this feeds is itself dead, so in practice this date is only ever checked, never usefully acted on; this read side (but not the send side) is exposed over WCF. | `[CODE]` `IAccommodationBatchLetterEmails.GetBatchLetterSentDates`, `AccommodationBatchLetterEmailsManager.MarkLetterSent/GetBatchLetterSentDates` | [CODE] |
| CW-M17-026 | Write-only sent-email audit log | System | Every send through the batch-email path (and anywhere else that supplies an "email type code") writes one encrypted-body row recording who/what/when/success, keyed by an institution-defined type code, template id, student, course and sender; no load/query/view operation exists anywhere in the traced code. | `[CODE]` `IEmailHistoryLoggerManager.LogItem` (single method), `EmailHistoryLoggerDAO` → table `emailhistory` | [CODE] |
| CW-M17-027 | Retrieve a previously saved email attachment | Staff, System | Loads a stored attachment's bytes/filename by id — e.g. so a web page can re-offer a file that was attached to a template-based email without resending the whole message. | `[CODE]` `IEmailAttachment.LoadAttachment`, `EmailAttachmentManager`/`EmailAttachmentDAO` → table `emailtemplatefiles` | [CODE] |
| CW-M17-028 | Template library: create/load/update/replace/delete | Staff (desktop client only — see Open questions) | Full CRUD on a reusable document-or-email template: title, group, a document file *and/or* a stand-alone email *and/or* an "email behind the document" (sent alongside a generated document), plus a free-text field-mapping dictionary used when extracted codes don't match the template's own placeholder names. | `[CODE]` `ITemplate` (14 operations), `TemplateManager`/`TemplateDAO` → table `emailtemplates` | [CODE] |
| CW-M17-029 | Template groups with a fixed "meaning" taxonomy | Staff, System | Templates are organized into named groups; a fixed C# enum of 15 well-known "meanings" (reminder emails, alt-format publisher/vendor/request emails, accommodation letters, service-provider emails/documents, appointment/workshop emails, inventory product/loan templates, the generic "generate document" button, dynamic file-list templates, test/exam campus emails) lets other features ask "give me the group for X" by a stable key instead of a raw, admin-renameable group id — see Pain points for how fragile that string-matching binding is. | `[CODE]` `eTemplateGroupMeaning`, `TemplateGroup.Meaning`, `TemplateManager.LoadAllTemplateGroups` (auto-creates a group for any meaning with no matching group yet) | [CODE] |
| CW-M17-030 | Other modules load a template by id for their own confirmation emails | System | Online Forms and Surveys (M16) both look up a configured "student email confirmation" template by id to build their own confirmation emails; a DynamicScreens control similarly loads a template purely to offer its attached document file for download. All three are read-only `LoadTemplate` lookups, not authoring. | `[CODE]` `ClockWorkWeb/user/Forms/Form.cs`, `ClockWorkWeb/user/survey/survey.cs`, `DynamicScreens/Controls/CtrlLinkLabel.cs`, all via `ITemplateClientManager.LoadTemplate` | [CODE] |
| CW-M17-031 | PDF document templates require a separate product license | Staff, System | Loading a `.pdf` template checks a licensing key (`"Pdf Template"`) through the Licensing subsystem before proceeding; Word and Text/HTML templates carry no license key and are always treated as licensed. | `[CODE]` `AllowedExtensionGroupAttribute.ClockWorkLicenseKey`, `MailMergingDocManager.TemplateFileInfo` ctor → `LicensingManager.GetProductState` | [CODE] |
| CW-M17-032 | *(Legacy, desktop tools only — disconnected from the rest of this module)* Compose an email via the user's own mail client | Staff | Opens the staff member's installed Outlook in a pre-filled, undispatched compose window (via COM automation — the method literally calls Outlook's `Display`, not `Send`) or builds/launches a `mailto:` link; used only by the old WinForms `ClockWorkAPI`/`ReportFunctions` tools. | `[CODE]` `EmailClassLibrary.EmailOut.SendEmail/SendEmailOutlook`, `MailToClass` | [CODE] |
| CW-M17-033 | *(Built, zero confirmed callers)* PDF AcroForm field-name discovery | — | Loads a PDF and lists its fillable form-field names via Aspose.Pdf's `Form` facade — a plausible building block for a fillable-PDF-template feature that nothing in this decompile actually calls. | `[CODE]` `Common.Pdf.PdfFormUtility.ExtractUniqueCodes` | [CODE] |
| CW-M17-034 | *(Built, zero confirmed callers)* Standalone calendar-invite email generator | — | Builds `.ics`/`.vcs` calendar-invite content and sends it through a raw, independent `System.Net.Mail.SmtpClient` connection — a third, fully separate send mechanism with no caller found anywhere; calendar sync in this product runs through M10's Exchange/Google integrations instead. | `[CODE]` `EmailClassLibrary.MeetingRequest` | [CODE] |
| CW-M17-035 | *(Cross-module infrastructure, not an M17 feature — see resolved question above)* Generic binary file storage/streaming | System (many modules) | DB-blob or Azure-Blob-backed upload/download/delete of arbitrary files, with separate temporary-vs-persistent staging and a promote/purge lifecycle, tagged by an `eFileSource` enum spanning M08/M13/M14/M16/M17. Documented here in full per the Phase 1 brief; recommended home is M22. | `[CODE]` `ILargeFileStreaming`, `IFilesStorageManager`, `DbFilesStorageDAO`/`FilesStorageDAO` | [CODE] |
| CW-M17-036 | *(Cross-module infrastructure, naming-collision with #035 — see resolved question above)* Server update-file get/save | System | Despite sharing the `IFileStorage` WCF contract name with this module's domain, this operation's real implementation reads/writes client/web/server software-update package files from special update folders — it is M22 `Updates` functionality, not a document feature. | `[CODE]` `IFileStorage.GetFile/SaveFile` → `FileSystemStorageManager`, `eServerStorageSpecialFolders.UpdatesComputer/UpdatesPublic` | [CODE] |

## Business rules

1. A template id of 10,000,000 or higher is treated as a TechnoPro-provided "stock" template (`Template.IsTproTemplate`); below
   that range, it's institution-authored. `[CODE]` `Template.IsTemplateIdTproTemplate`.
2. A template group's "meaning" is resolved purely by case-insensitive string match between the group's free-text `Title` and a
   fixed list of expected titles baked into `eTemplateGroupMeaning`'s attributes — there is no stored foreign key linking a group
   to its meaning. Renaming a group's title in the data breaks every feature that looks the group up by meaning. `[CODE]`
   `TemplateGroup.Meaning`.
3. **Confirmed code defect**: `TemplateGroupMeaningAttribute`'s constructor accepts a `TemplateType` parameter (declaring whether a
   meaning is nominally an email-template group or a document-template group) but its body unconditionally sets the stored field to
   `eTemplateType.Unknown` regardless of what was passed in — so reading `TemplateGroupMeaningAttribute.TemplateType` back at
   runtime always yields `Unknown`, never the value each of the 15 `eTemplateGroupMeaning` entries actually declares. No caller of
   that property was found in this pass, so the practical impact could not be confirmed, but the declared intent (e.g. "reminder
   emails must be an email-type group") is silently unenforceable as written. `[CODE]`/`[NEEDS-HUMAN]` impact.
4. Loading a `.pdf` document template checks the `"Pdf Template"` product license; `.doc(x)`/`.rtf`/`.txt`/`.html`/`.htm` templates
   do not check any license and are always treated as licensed. `[CODE]` `AllowedExtensionGroupAttribute`.
5. SMTP connection settings are resolved in two tiers: the new, single serialized setting (`SETTING_SMTP_SETTINGS`) is tried first;
   only if that's missing or has no server configured does the code fall back to five separate legacy settings
   (`SETTING_EmailOutgoingSmtpServer/Port/UseSSL/UserName/UserPassword`). `[CODE]` `EmailManager.GetSmtpSettings/
   GetSmtpSettingsLegacy`.
6. The default "from" address for a send resolves through an ordered chain: explicit per-call setting →
   `SETTING_EmailDefaultFromAddress` → the first non-empty of twelve feature-area `GENERAL_DefaultFrom_*`/`GENERAL_FromEmailAddress`/
   `GENERAL_AdminEmail` settings, in a fixed priority order → the sending staff member's own stored email address as a last resort.
   `[CODE]` `EmailManager.GetDefaultFromAddress`.
7. In a batch send's test mode, every message is redirected to a single admin address, with a banner prepended to the body (and a
   separate, HTML-encoded banner for the HTML body) listing the real intended To/Cc/Bcc, and the subject is prefixed
   `"TEST MODE: "`. `[CODE]` `EmailManager.SendEmails`/`SendEmailsReturnResult`.
8. A scheduled accommodation letter is only considered for the batch-expiry-notification run if today falls inside one of the
   institution's configured calendar date-range "time frames" (month/day pairs, re-evaluated against the current year every run);
   outside those windows the whole run is a no-op. A master on/off setting additionally gates the whole feature. `[CODE]`
   `AccommodationBatchLetterEmailsManager.SendLetters`, `BatchAccommodationLetterTimeFrame`.
9. Within that run, a student/course is only sent a letter if their accommodation expiry date is today or later, **and** either no
   letter has ever been sent for that course, or the accommodations were modified after the last letter was sent — a letter sent
   after the most recent modification is never re-sent. **Corrected 2026-12-09 — confirmed code defect (BUG-M17-016):** this
   describes the *intended* design only. In the actual code, the nested condition meant to implement the "modified after last
   sent → resend" half sets `ShouldSend = false` in **both** branches of the if/else (the "not modified" branch correctly, but
   also the "was modified" branch, incorrectly) — so once a letter has been sent once for a student/course, it is *never*
   re-sent again regardless of any later accommodation modification. `[CODE]` `AccommodationBatchLetterEmailsManager.SendLetters`.
10. `AutoMailMergeAccommodationLetter`'s HTML output option is only honored for the instructor variant; requesting HTML for the
    student or staff variant logs a warning and silently falls back to a PDF template instead. `[CODE]`
    `MailMergingDocManager.FigureOutWhichTemplateToUse`.
11. Which template id is used for an automatic accommodation letter can itself be overridden per student/course by an
    admin-configured raw SQL statement (one setting per for-whom/output-type combination); if that SQL returns nothing, the code
    falls back to a plain template-id setting (or an explicitly preferred id passed by the caller). `[CODE]`
    `MailMergingDocManager.FigureOutWhichTemplateToUse/GetTemplateIdFromOverrideSql`.
12. A sent email is only written to the write-only history log if the caller supplied a non-empty "email type code" — ad hoc sends
    without a type code leave no history row. `[CODE]` `EmailManager.SendEmails`.
13. The email body stored in the history log is encrypted (via the shared database-layer encryption provider) and
    Base64-encoded before being written; nothing in the traced code decrypts/reads it back. `[CODE]` `EmailHistoryLoggerDAO.LogItem`.
14. Email-template content inside the `emailtemplates` table uses two different placeholder syntaxes depending on source: codes
    freshly extracted from a document template use `#<code>#`; codes read back out of a stored email template's XML use
    `#~code~#` (the code auto-detects which is present and converts the document-style syntax to the XML style when mixing the
    two). `[CODE]` `MailMergingEmailManager.ExtractUniqueCodes/EmailHasXmlMailMergeCodes`.
15. `IMailMerging`'s `LookupCodeValues` resolution order, where more than one source could plausibly answer the same code name
    (e.g. a web-setting-backed code vs. a DynamicForms-backed code), is determined by the order of `TryToMailMerge*` checks inside
    `MailMergingManager` and was not exhaustively re-verified for every one of its ~250 branches in this pass — see Sources note.
    `[INFERRED]` general pattern, `[NEEDS-HUMAN]` exhaustive precedence confirmation.
16. The DTO-tree's confirmed service operations for `IMailing` (`SendEmails`, `GetDefaultFromAddress`,
    `SendEmailWithOverrideSettings`, `SendEmailsReturnResult`) match the Phase 1 brief exactly, and all four were traced to
    `EmailManager`. `[CODE]`.
17. The DTO-tree's confirmed `IMailMerging`/`IMailMergingDoc`/`IMailMergingEmail` and `ITemplate.CreateNewTemplate` operations
    named in the Phase 1 brief were all located and traced; see Features and Coverage above. `[CODE]`.

## Data model

### Emailing (log/result wrappers)

| Entity | Key fields | Meaning |
|---|---|---|
| `EmailHistoryLoggerItem` | `HistoryCode`, `PersonId`, `TemplateId`, `InfoPcId`, `LuCourseId`, `WasSuccessfullySent`, `Note`, `EmailMessage`, `SentByPersonId` | One write-only row of the sent-email audit log. |
| `EmailListSendCompletedInfo` | `SendEmailResult` (`TPMailResult`), `MailMessages` (`List<TPMailMessage>`) | Summary + per-message detail returned after a batch send. |

### Files (binary payload primitives used throughout this module)

| Entity | Key fields | Meaning |
|---|---|---|
| `BinaryFile` | `FileName`, `FileSize`, `ByteArray` | The generic "a file's bytes" carrier — `Template.Document`'s type, and the return type of every document-generation operation. |
| `SignedBinaryFile` (`: BinaryFile`) | `DigitalSignature` | A `BinaryFile` with an attached digital signature (no confirmed caller traced in this pass). |
| `BinaryFileDescription` | `FileName`, `FileSize` | Metadata-only projection of a `BinaryFile` (no bytes). |
| `TempFileContext` | `Usage` (`eTempFileUsage`), `GroupId` | Scopes a temp-file operation to a usage bucket (instructor exam upload vs. generic custom-form upload) and an arbitrary grouping id. |
| `FileFormatAttribute`/`TempFileUsageAttribute` | `Extension` / `UsageCode` | Attach a file extension or a short DB code to each `eFileFormat`/`eTempFileUsage` enum value. |
| `PositionWrapperStream` (`: Stream`) | wraps another `Stream`, tracks position | Write-only stream wrapper that tracks bytes written (read/seek unsupported). |

### MailMergeEntities (the merge engine's own working data)

| Entity | Key fields | Meaning |
|---|---|---|
| `MailMergeCode` | `Name`, `OriginalCode`, `Args` (dict), `ValueFormat`, `DefaultValue`, `AltPersonIdIndex`, internal typed value list | One placeholder occurrence: its name, any `key=value` arguments parsed out of the placeholder text, and its resolved value(s), stored through a small typed-value hierarchy (see below) so one code can hold a string, int, bool, date, double, byte array, `MailMergeCheckedItem`, `DynamicData`, or `AccommodationData` — including lists of each. |
| `MailMergeValueBase` (+ `…Bool/ByteArray/DateTime/DateTimeNullable/Double/DynamicData/Int/String/AccommodationData/CheckedItem`) | `Value` (typed) | A hand-written type-safe variant: one small subclass per supported value type, each just adding a strongly-typed `Value` property over the base's object-typed `SetValue`/`GetValue`. |
| `MailMergeCodeForExcel` (`: MailMergeCode`) | `RowIndex`, `ColIndex`, `IsLooseMailMergeCode` | A code's position when extracted from an Excel/mailing-list template. |
| `MailMergeContext` | `PersonId`, `AppointmentId`, `LuCourseId`, `LuCourseIds`, `InstructorId`, `CaseId`, `PerDateId`, `CourseId`, `ExamId`, `ServiceProviderId`, `CatalogId`, `LoanId`, `AlternateFormatRequestId/PublisherId/VendorId`, `AlternateFormatMediaContentId`, `PeopleOnlineFormId`, `DefaultDateFormat/TimeFormat` | The "who/what is this merge about" bag of ids passed into `LookupCodeValues` — one field per module that can supply merge data. |
| `MailMergeCustomDictionary` / `MailMergeContextWithCustomDictionary` | `Args` (dict) / `Context` + `CustomDictionary` | A caller-supplied name→value override dictionary, checked before any built-in lookup; paired with a context for a single merge call. |
| `MailMergeTemplate` | `Template` (raw text), `FontName`, `FontSize`, `AllCaps` | A label template's literal text + default font formatting. |
| `LabelTemplate` | `Name`, `Template` (`MailMergeTemplate`), `DefaultPrinterSettings` | A named mailing-label layout. |
| `MailMergeDefaultPrinterSettings` | `PrinterName`, `DefaultPageSize`, `Orientation`, `CopyCount`, 4 margins | Default print settings bundled with a label template. |
| `MailMergeValueFormat` | `ValueFormatType` (`eValueFormatType`), `CustomFormat` | How to render a resolved value as text (date style, list style, custom .NET format string, etc.). |
| `MailMergeCodesWithTemplate` | `Codes` (`List<MailMergeCode>`), `Template` | A template plus the resolved codes needed to merge it — the common currency passed between `ExtractUniqueCodes` and `OutputFile`. |
| `MailMergeOutputOperationContext` (`: OperationContext`) | `Template`, `CodeLists` | Operation-context variant carrying a template and the per-item code lists for a batch document run. |
| `MailMergedEmailWithOriginalRowAndDictionary` | `ContextWithCustomDictionary`, `MergedEmail`, `OriginalRows` | One merged email plus the source `DataRow`(s) it came from — used when merging from a data table. |
| `DocumentPrintItem` | `ItemType` (`eDocumentPrintItemType`), `ColumnText[]` | One structural unit (table row, page title, page break, etc.) of a non-template "print codes" document. |
| `MailMergeCheckedItem` | `Title`, `IsChecked`, `HideCheckboxTitle` | A boolean merge value rendered as a checkbox-style item. |
| `InsertedDocumentInfo` | `TemplateId` | Marker that one merge code's value is "insert this other template's merged output here" (max one level of nesting observed). |
| `TempCache`/`TempCacheObject` (`: Dictionary<string,TempCacheObject>`) | `IsGlobal`, `Object` | A per-document scratch cache (e.g. running counters for numbered lists) that can be cleared per-item while keeping "global" entries across items in a batch. |

### TPMailMan (email message/transport value objects)

| Entity | Key fields | Meaning |
|---|---|---|
| `TPMailMessage` | `UniqueId` (guid), `To/Cc/Bcc` (`List<TPMailAddress>`), `From`, `Subject`, `Body`, `BodyType`, `BodyHtml` (obsolete), `Attachments`, `DeliveryMethod`, `Priority`, `IsActive`, `ErrorMessage(Html)`, `WasSent` | The canonical "one email" object used everywhere in this module. |
| `TPMailAddress` | `EmailAddress` | One address. |
| `TPMailAttachment` | `FileNameForDisplay`, `FileBytes`, `FileIdForSavedAttachment`, `FileAttachmentId` | One attachment, either inline bytes or a reference to a saved `emailtemplatefiles` row. |
| `TPMailResult` | `Status` (`eTPMailResultStatus`), `ErrorMessage(Html)` | Outcome of a send attempt. |
| `TPSmtpClient` | `Server`, `Port`, `SslProtocol`, `Username`, `Password`, `AuthenticationMethods/Options`, `SslStartupMode`, `ServerTimeoutSeconds`, `ExtendedSmtpOptions`, `EnableNonFipsAlgorithms`, `HelloDomain` | SMTP connection settings consumed by `EmailDAO`/MailBee.NET. |
| `BatchEmailSendParameters` (`: BusinessBase<int>`) | `EmailTemplateId`, `Title`, `SendReport`, `TestMode`, `EmailTypeCode`, `AdminEmail`, `EmailDelay`, `AppIconEmailSent` | Controls for one batch-send run (see Features CW-M17-023). |

### Templates

| Entity | Key fields | Meaning |
|---|---|---|
| `BaseTemplate` (`: BusinessBase<int>`) | `TemplateId`, `TemplateTitle`, `Group`, `TemplateType`, `OrderNum` | Shared template identity/metadata. |
| `Template` (`: BaseTemplate`) | `Document` (`BinaryFile`), `EmailTemplate`, `EmailBehindDocumentTemplate` (both `TPMailMessage`), `FieldMappings` (dict) | A template can carry a document, a stand-alone email, and/or an email sent alongside a generated document, all at once; `IsEmpty` is true only if none of the three are set. |
| `TemplateGroup` (`: BusinessBase<string>`) | `TemplateGroupId`, `Title`, `OrderNum`, computed `Meaning` | A named folder of templates. |
| `TemplateCollection` | `Templates`, `Groups` | A loaded set of templates plus the groups they belong to. |
| `TemplateOrGroup` | `Template`, `Group`, computed `Item` | Either/or wrapper used when rendering a mixed template/group tree. |

### FileStorage (documented in full per the resolved open question; recommended home M22)

| Entity | Key fields | Meaning |
|---|---|---|
| `FileIdentifier` | `FileUniqueId` (guid?), `Source` (`eFileSource`), `LegacyId` | Looks a file up either by its own guid, or by a (legacy-id, source) pair for records migrated before the guid-based system existed. |
| `BasicFileInfo` | `FileIdentifier`, `FileName`, `Length`, `FileUri` | Metadata row — maps to `FileStorage_Files`/`FileStorage_TempFiles`. |
| `InMemoryFile` (`: BasicFileInfo`) | `FileData` (bytes) | Whole-file-in-memory variant. |
| `StreamingFile` (`: BasicFileInfo`) | `FileByteStream` | Streamed variant, backs `ILargeFileStreaming`. |

### Entity <-> table mapping

| Entity/concept (C#) | Live table/view | Confirmed PK / FK | Row count | Notes |
|---|---|---|---|---|
| `Template`/`BaseTemplate` | `EmailTemplates` | PK `templateid`; FK `templategroupid -> EmailTemplateGroups.templategroupid` (**real FK, not naming-convention-only**) | 61 | `[CODE: live schema export]` — 22 live columns, several reused for different meanings than their names suggest (Pain points); confirms templates are actively configured in production despite no authoring UI being found (Open question 1) |
| `TemplateGroup` | `EmailTemplateGroups` | PK `templategroupid` | 6 | `[CODE: live schema export]` — also has `templategroupdescription`, not previously listed |
| Email-type template subset | `EmailBasedTemplates` | — (it's a **VIEW**, not a base table — corrects this file's earlier "Table" labeling) | n/a (view) | `[CODE: live schema export]` |
| `EmailHistoryLoggerItem` | `EmailHistory` | **No primary key defined at all** — consistent with "write-only, no read path ever needs row identity" | 105,574 | `[CODE: live schema export]` — heavily populated in production (see Open question 3 refinement below); also has `etoccbcc`/`attachments` columns beyond what was previously listed |
| `TempFileContext` | `TempFiles` | PK `TempFileId` | 0 | `[CODE: live schema export]` — present in the main schema (this institution is not using a separate `ClockWorkFiles` database, or TempFiles doesn't participate in that split); currently empty |
| `TPMailAttachment` (saved-attachment reference) | `emailtemplatefiles` | — | — | **Not present in this export** — consistent with this module's own finding that the table lives on a separate `ClockWorkFiles` database with no fallback (out of scope for a main-DB schema dump), not a contradiction `[CODE: live schema export]` |
| `BasicFileInfo`/`InMemoryFile` (FileStorage, M22's domain) | `FileStorage_Files`/`FileStorage_TempFiles` | PK `FileID` (uniqueidentifier) each | 0 / 0 | `[CODE: live schema export]` — see resolved-question note above; full analysis in M22 |

```mermaid
erDiagram
    EMAILTEMPLATEGROUPS ||--o{ EMAILTEMPLATES : "templategroupid FK - confirmed live FK"
    EMAILTEMPLATES ||--o| EMAILBASEDTEMPLATES : "is-an-email-template flag/content (view)"
    EMAILHISTORY }o--|| EMAILTEMPLATES : "templateid (sent-email audit row, no PK of its own)"
    EMAILTEMPLATEFILES ||--o{ TPMAILATTACHMENT : "FileAttachmentId references (separate ClockWorkFiles DB, not in this export)"
    TEMPFILES }o--|| TEMPFILECONTEXT : "usagecode + groupname scope"

    EMAILTEMPLATES {
        int templateid PK
        int templategroupid FK
        varchar templatename
        nvarchar efrom
        text ebodypdf "document filename"
        text emisc "document bytes, hex/XML-encoded"
        bit isactive
    }
    EMAILTEMPLATEGROUPS {
        int templategroupid PK
        varchar templategroupname
        varchar TemplateGroupTitle
    }
    EMAILHISTORY {
        int personid FK "no PK column on this table"
        int templateid FK
        datetime datesent
        bit successful
    }
    TEMPFILES {
        int TempFileId PK
        char UsageCode
        varchar GroupName
        varbinary FileBytes
    }
```

```mermaid
erDiagram
    FILESTORAGE_FILES ||--|| FILESTORAGE_FILESDATA : "FileID (metadata / bytes split)"
    FILESTORAGE_TEMPFILES ||--|| FILESTORAGE_TEMPFILESDATA : "FileID (metadata / bytes split)"
    FILESTORAGE_TEMPFILES ..> FILESTORAGE_FILES : "MoveTempFileToPersistentStorage"
    FILESTORAGE_TEMPFILESDATA ..> FILESTORAGE_FILESDATA : "MoveTempFileDataToPersistentStorage"
```

## Statuses and state machines

- **`eTPMailResultStatus`**: `Unknown`, `Pending`, `CompletedSuccess`, `CompletedWithWarnings`, `Failed`,
  `NotSentBecauseTemplateIsDisabled`, `NotSentBecausePreviewMode`, `NotSentBecauseSendFirstEmailOnly`. `[CODE]` — this is a
  synchronous outcome code returned from one send attempt, not a persisted status a row transitions through over time; no
  "pending → sent" row-level lifecycle was found (sends are synchronous MailBee.NET calls).
- **`eTPMessagePriority`**: `Unknown`, `Highest = 1`, `High = 2`, `Normal = 3`, `Low = 4`, `Lowest = 5`. `[CODE]`
- **`eEmailBodyType`**: `Unknown`, `PlainText`, `Html`. `[CODE]`
- **`eExtendedSmtpOptions`** (`[Flags]`): `Unknown = 0`, `NoChunking = 1`. `[CODE]`
- **`eSslProtocol`**: `None`, `Auto`, `Ssl2`, `Ssl3`, `Tls`, `Tls1`, `Tls11`, `Tls12`, `TlsAuto`. `[CODE]`
- **`eTPMessageDeliveryMethod`**: `Unknown`, `PlainText`, `Html`, `HtmlAndPlainText = 4`. `[CODE]`
- **`eFileFormat`**: `Unknown` (""), `Word` (".doc"), `WordX` (".docx"), `PDF = 4` (".pdf"), `Html = 8` (".html"), `Text = 16`
  (".txt") — each value carries its file extension via `FileFormatAttribute`. `[CODE]`
- **`eExcelListFileFormat`**: `Excel = 1`, `ExcelX`, `PDF = 4`, `Html = 8`. `[CODE]`
- **`eTempFileUsage`**: `Unknown` ("UNK"), `InstructorUpload` ("PRF"), `CustomFileUpload` ("CUF") — each with a short DB code via
  `TempFileUsageAttribute`. `[CODE]`
- **`eTemplateType`**: `Unknown`, `EmailTemplate`, `DocumentTemplate`. `[CODE]`
- **`eTemplateGroupMeaning`** (16 members incl. `Unknown`): `Unknown`, `ReminderEmails`, `AlternateFormatPublisherEmails`,
  `AlternateFormatVendorEmails`, `AlternateFormatRequestEmails`, `InventoryProduct`, `InventoryLoan`, `GenerateDocument`,
  `AccommodationsRequest`, `ServiceProviderEmails`, `ServiceProviderDocuments`, `AppointmentEmails`, `EmailStudent`,
  `DynamicFileList`, `Accommodations`, `TestExamCampusEmails`. `[CODE]` (note: `InventoryProduct` and `EmailStudent` both declare
  the matching-group-title `"inventory"` — a second, separate ambiguity in this same enum beyond the constructor bug in Business
  rule 3).
- **`ePageOrientation`**: `Portrait`, `Landscape`. `[CODE]`
- **`eValueFormatType`**: `DefaultToStringFormat`, `CustomFormat`, `DateSmall`, `DateLarge`, `TimeAmPm`, `TimeMilitary`,
  `BooleanYesNo`, `BooleanTrueFalse`, `BulletedList`, `CommaSeparatedList`, `NumberedList`, `InsertedMailMergeDocument`,
  `AccommodationsListWithCaptionAndLongDescription`. `[CODE]`
- **`eDocumentPrintItemType`**: `DocumentStart`, `Regular`, `TableFooter`, `NewLine`, `PageTitle`, `PageFooter`, `TableStart`,
  `TableEnd`, `TableHeader`, `PageBreak`. `[CODE]`
- **`eMailMergeDocumentOutputFormat`**: `Text`, `Html`, `Word`, `Email`. `[CODE]`
- **`eAllowedExtensionGroup`**: `Unknown`, `AllowedWordExtensions` (.doc/.docx/.rtf/.txt → Aspose Word), `AllowedTextExtensions`
  (.html/.htm/.txt → Aspose Text), `AllowedPdfExtensions` (.pdf → Aspose Pdf, licensed). `[CODE]`
- **`eMailMergeCodeGroup`** (14 members): `Exams`, `Tests`, `Appointments`, `Student`, `DynamicData`, `Accommodations`,
  `BaseCodes`, `Courses`, `InventoryProducts`, `InventoryProductLoans`, `AlternateFormatRequests`, `AlternateFormatPublishers`,
  `ServiceProviders`, `AlternateFormatMediaContent`. `[CODE]` (the `DynamicData` group is declared but currently has zero
  `eMailMergeCode` members using it — DynamicForms-sourced codes are resolved dynamically by field name instead, not enumerated).
- **`eMailMergeCode`** — **not reproduced value-by-value**: a 254-member placeholder-code catalog (counted per group: Courses 38,
  Appointments 38, Student 27, InventoryProducts 26, Exams 21, Accommodations 20, ServiceProviders 17, BaseCodes 16, Tests 14,
  AlternateFormatPublishers 14, AlternateFormatRequests 12, InventoryProductLoans 8, AlternateFormatMediaContent 3). This is a
  reference-data catalog of named merge fields (comparable in kind to M18's `eFunctionType`), not a status/type/option enum — see
  CW-M17-001 for its behaviour and `Common.Public/.../MailMergeEntities/MailMergeCodes/eMailMergeCode.cs` for the complete list.
  `[CODE]`
- **`eFileSource`** (12 members, FileStorage domain): `Unknown`, `AlternativeFormat_MediaContentFile`,
  `AlternativeFormat_MediaContentCoverImage`, `AlternativeFormat_MediaContentThumbnail`, `AlternativeFormat_ProofOfPurchaseReceipt`,
  `Inventory_ProductAttachment`, `Inventory_ProductImage`, `TestBooking_ClassTestDefinition`, `ServiceProvider_LectureNote`,
  `DynamicForms_SingleFile`, `DynamicForms_FileList`, `Email_TemplateAttachment`, `CustomForms_Files`. `[CODE]`
- **`eServerStorageSpecialFolders`** (4 members, FileStorage domain): `None`, `FileSystemStorage`, `UpdatesComputer`,
  `UpdatesPublic`. `[CODE]`

## Workflows

**Auto-generating and delivering a student's accommodation letter:**

```mermaid
flowchart TD
    A["Trigger: self-registration approval (M04), instructor/student portal view,\nor batch expiry run (CW-M17-024)"] --> B["FigureOutWhichTemplateToUse:\nplain setting, or admin override-SQL by student/course"]
    B --> C["ExtractUniqueCodes: MergedDocumentFactory loads the live\nAspose renderer for the template's file extension"]
    C --> D["LookupCodeValues: MailMergingManager pulls values from\nAccommodations/Courses/Settings/Reports/etc."]
    D --> E["OutputFile: Aspose merges the template;\nWord->PDF conversion also via Aspose if needed"]
    E --> F{"Who is it for?"}
    F -- Student --> G["Point-of-contact note recorded"]
    F -- Instructor --> H["'Last viewed by instructor' timestamp set"]
    F -- Staff --> I["Copy stored in student's DynamicForms documents list"]
    G & H & I --> J["Available for download:\nlogged-in web page, or hashed external link (LoaLogicController)"]
```

**Scheduled/manual batch accommodation-expiry letter run (no confirmed trigger found — see Open questions):**

```mermaid
sequenceDiagram
    actor Trigger as (unconfirmed trigger)
    participant ABE as AccommodationBatchLetterEmailsManager
    participant MMD as MailMergingDocManager
    participant Mail as EmailManager -> MailBeeEmail -> SMTP

    Trigger->>ABE: SendLetters(templateId, testingMode)
    ABE->>ABE: today inside a configured time-frame window?
    alt not in window
        ABE-->>Trigger: no-op
    else in window
        ABE->>ABE: GetPotentialLettersToSendOut (expiry >= today,\nnever sent OR modified since last sent)
        loop each student/course
            ABE->>MMD: MailMergeAccommodationEmailsWithLettersAsAttachments
            MMD-->>ABE: TPMailMessage with PDF letter attached
            alt testingMode
                ABE->>ABE: mark "successful but not sent (testing)"
            else
                ABE->>Mail: SendEmail
                Mail-->>ABE: TPMailResult
                ABE->>ABE: MarkLetterSent + SaveEmailAsPointOfContact +\nMarkAccommodationLetterIssued (M04)
            end
        end
    end
```

**General outbound system email:**

```mermaid
sequenceDiagram
    actor Caller as Any module's manager
    participant MM as MailMergingEmailManager (optional)
    participant EM as EmailManager
    participant DAO as EmailDAO (MailBeeEmail)
    participant SMTP as MailBee.NET -> SMTP server

    opt built from a template/XML/web-setting
        Caller->>MM: MailMerge(context, templateId|xml|setting)
        MM-->>Caller: TPMailMessage
    end
    Caller->>EM: SendEmail(s)
    EM->>EM: GetSmtpSettings (new setting, else legacy settings)
    EM->>EM: GetDefaultFromAddress (if From not set)
    EM->>DAO: SendEmails(smtpSettings, from, messages)
    DAO->>SMTP: connect, authenticate, send
    SMTP-->>DAO: success/failure
    DAO-->>EM: TPMailMessage[] with WasSent/ErrorMessage
    opt EmailTypeCode supplied
        EM->>EM: EmailHistoryLoggerManager.LogItem (encrypted body)
    end
```

## Notifications and documents

This module *is* the notification/document mechanism other modules trigger; what follows is what M17 itself sends or produces
unconditionally, plus the shape every other module's notification takes when it flows through here (cross-ref each module's own
"Notifications" section for the business trigger):

- **Accommodation letter** (PDF/HTML/Word) — the central document this whole module exists to produce; see Workflows. Recipient:
  student, instructor, or staff depending on the generation context. `[CODE]`
- **Accommodation-expiry batch notification email** with the letter attached — recipient: student; trigger: the (currently
  unreachable-in-this-decompile) batch run. `[CODE]`
- **Batch-send summary report email** — recipient: an admin address; content: pass/fail count and a full dump of every message
  sent in the run; triggered only if the caller's `BatchEmailSendParameters.SendReport` is set. `[CODE]`
- **Mailing labels** and **exam-sheet documents** — not emailed, produced as downloadable/printable documents. `[CODE]`
- Every other module's templated notification emails (reminders, notetaking signup, tutoring complaints, alt-format vendor/
  publisher correspondence, veteran benefit updates, survey/online-form confirmations, etc. — see each module's own file) are
  *generated* by this module's `MailMergingEmailManager`/`TemplateManager` and *sent* by this module's `EmailManager`, selecting
  content either from a `Template` row (by id, looked up via a setting) or from a raw XML string stored directly in a web setting.
  `[CODE]`/`[INFERRED]` (pattern confirmed; not every other module's specific trigger re-verified here).

## Permissions and settings

**Access control.** No `eUserPermissionType`-keyed permission code or `Common.Web.Security` `Requirement`/`Handler` pair specific
to templates, mail-merging, email, or file storage was found in this pass (cross-ref M02 for the generic settings/permission
screens these features presumably sit behind). The one access-control fact this pass *did* confirm precisely: **template
authoring (`CreateNewTemplate`/`UpdateTemplate`/`DeleteTemplate`/`ReplaceTemplateFile`/`ReplaceTemplateEmail(BehindDocument)`/
`CreateTemplateGroup`/`DeleteTemplateGroup`) has no confirmed caller anywhere except the generic WinForms/REST/local client-manager
plumbing (`TemplateClientManager`/`TemplateRestClientManager`) — no `.aspx` page, MVC controller, or WinForms `Form` that invokes
any of them was located.** Every web-tier reference to templates found in this decompile (Online Forms, Surveys, the DynamicScreens
link-label control, letter generation/viewing) only ever **reads** a template by a pre-configured id. `[CODE]`/`[NEEDS-HUMAN]`.

**Document-template licensing.** PDF document templates require the `"Pdf Template"` product license (checked via
`LicensingManager`); Word/Text/HTML templates do not. `[CODE]`

**Email/SMTP settings**: `SETTING_SMTP_SETTINGS` (preferred, single serialized value) or the legacy
`SETTING_EmailOutgoingSmtpServer`/`SETTING_EmailOutgoingSmtpPort`/`SETTING_EmailUseSSL`/`SETTING_EmailUserName`/
`SETTING_EmailUserPassword`; `SETTING_EmailDefaultFromAddress`; the from-address fallback chain
`GENERAL_FromEmailAddress`/`GENERAL_AdminEmail`/`GENERAL_DefaultFrom_AppointmentBooking`/`_Instructor`/`_Intake`/`_Notetaking`/
`_SelfRegistration`/`_StudentAccommodations`/`_Surveys`/`_OnlineForms`/`_TestExam`/`_Workshops`. `[CODE]`

**Accommodation-letter settings**: `ACCOMMODATIONS_LetterTemplateId`, `ACCOMMODATIONS_TemplateChooserForStudent_OverrideSql`,
`ACCOMMODATIONS_TemplateChooserForInstructor_OverrideSql`, `ACCOMMODATIONS_TemplateChooserForInstructorHtml_OverrideSql`,
`INSTRUCTOR_AccommodationLetterTemplateId`, `INSTRUCTOR_AccommodationLetterHTMLTemplateId`,
`TESTBOOKING_AccommodationsExpiryDateCid` (which dynamic-forms field holds the expiry date used by the batch run),
`SETTING_DocumentsControlId` (default per-student file-list field to store a mail-merged "signature button" file in),
`SETTING_BATCH_ACCOMMODATION_LETTERS_ENABLED`, `SETTING_BATCH_ACCOMMODATION_LETTERS_TIME_FRAMES`. `[CODE]`

**Reports integration setting**: the "rid" argument syntax inside a merge code's args lets a template author point a code's value
at an arbitrary custom report id, run with the current merge context's ids as report parameters. `[CODE]`
`MailMergingManager.MailMergeReportInfo`.

## Integrations and jobs

- **MailBee.NET** (licensed, hard-coded license key in `EmailDAO`'s constructor) — the actual SMTP transport for every system
  email. `[CODE]`
- **Aspose.Words / Aspose.Pdf** (licensed; referenced but not decompiled, per Phase 1) — the live document-template merge engine
  (`Common.MergedDocumentWord/Text/Pdf`), loaded dynamically by file extension, including Word→PDF conversion. `[CODE]`
- **Spire.Doc** (licensed via an inline key literal) — used narrowly for mailing-label generation and the stand-alone
  `GenerateDocumentFromPrintCodes` tabular-document builder; **not** used for the main letter/template pipeline despite living in
  the same `SpireDoc`-named project as the class that orchestrates the Aspose pipeline. `[CODE]`
- **Spire.XLS** (`MailMergingListDAO`, existence-confirmed, not traced in depth this pass) — the Excel/mail-merge-list side of
  `IMailMergeListManager.ExtractCodesFromExcelTemplate`; `MailMergeExcel` itself is a `NotImplementedException` stub. `[CODE]`
- **M18 Reports engine** — a report "function" step type (`BatchEmailWithMailMerge3 : IReportFunctionExecute`) lets a
  custom report trigger a batch mail-merged email send through this module's own `EmailManager`/mail-merge machinery; and any
  merge code can pull its value from an arbitrary report id (see Permissions/Settings above). `[CODE]`
- **M16 DynamicForms/CustomForms, M08 TestBooking, M13 ServiceProvider (lecture notes), M14 AlternativeFormat/Inventory** — all
  tag their uploaded files with an `eFileSource` value and (at least `CustomDataManager`, confirmed) call the generic
  `IFilesStorageManager` abstraction directly; this module's own Templates/Email code never does (see resolved FileStorage
  question). `[CODE]`
- **M22 Updates** — the WCF `IFileStorage` contract's real implementation is the client/web/server update-package file
  distribution mechanism, a naming collision with this module's domain rather than a real integration (see resolved question).
  `[CODE]`
- **No scheduled job was confirmed for any of this module's own cleanup/batch operations.** `ITempFile.DeleteOldTempFiles`,
  `IFilesStorageManager.DeleteTempFilesOlderThan`, and `AccommodationBatchLetterEmailsManager.SendLetters` are all fully
  implemented, callable operations with **no caller found anywhere in `Common.Core.Jobs`** (the Hangfire job engine) or any other
  scheduler in this decompile. `[NEEDS-HUMAN]`, cross-ref M20. (`ClockWorkServerEmailReminderJob`, confirmed to exist in
  `Common.Core.Jobs.ExecutingJobs` per Phase 1, is M09's trigger logic; it presumably calls into this module's `EmailManager` to
  actually send, but that hand-off was not re-traced here.)

## DB objects referenced

(Also to be merged into `db-objects-referenced.md` centrally.)

| Object | Type | Read/Write | Caller |
|---|---|---|---|
| `emailtemplates` (live: `EmailTemplates`) | Table — **confirmed live**, PK `templateid`, 61 rows | Read/Write | `TemplateDAO` (all template CRUD). Columns observed: `templateid`, `efrom` (packed `group_title` string), `eto`/`ecc`/`ebcc`/`eattachments`/`ebody`/`warningifmissingcodes`/`bodytype`/`blankreplacements`/`MessageDeliveryMethod` (email-template fields — several are reused for different meanings than their names suggest, see Pain points), `ebodypdf` (document filename), `emisc` (document bytes, hex/XML-encoded text), `errorifmissingcodes` (doubles as the field-mappings store), `isactive`, `datecreated`. Live schema also confirms a real FK `templategroupid -> EmailTemplateGroups` and bookkeeping columns (`templatename`, `emode`, `whocreated`, `wholastmodified`, `datelastmodified`) not previously listed. `[CODE: live schema export]` |
| `emailtemplategroups` (live: `EmailTemplateGroups`) | Table — **confirmed live**, PK `templategroupid`, 6 rows | Read/Write | `TemplateDAO.LoadAllTemplateGroups/CreateTemplateGroup/DeleteTemplateGroup`. Columns: `templategroupname`, `templategrouptitle`, `isactive`, plus `templategroupdescription` (confirmed live, not previously listed). `[CODE: live schema export]` |
| `EmailBasedTemplates` | **Confirmed to be a VIEW**, not a base table | Read | `TemplateDAO` (joined for `EmailTemplate`/`IsEmailTemplate` columns). `[CODE: live schema export]` |
| `emailhistory` (live: `EmailHistory`) | Table — **confirmed live, no primary key defined**, 105,574 rows | Write only | `EmailHistoryLoggerDAO.LogItem`. Columns: `personid`, `templateid`, `datesent`, `sentby`, `ebody` (encrypted+Base64), `enote`, `successful`, `infopcid`, `emailtypecode`, `lucourseid`, plus `etoccbcc`/`attachments` (confirmed live, not previously listed). No read path found anywhere in code; the live row count confirms this write-only log is actively and heavily populated in production, not a theoretical/rarely-hit path (refines Open question 3). `[CODE: live schema export]` |
| `emailtemplatefiles` | Table — **not present in this database export** | Read/Write | `EmailAttachmentDAO.LoadAttachment/CreateAttachment/DeleteAttachment`. Columns: `fileid`, `filename`, `filebytes`. Absence here is expected, not contradictory — this module already documented that this table lives on a separate `ClockWorkFiles` database with no fallback, which is outside this export's scope. `[CODE: live schema export]` |
| `tempfiles` (live: `TempFiles`) | Table — **confirmed live** in the main schema, PK `TempFileId`, 0 rows | Read/Write | `TempFileDAO` (`AddNewTempFile`/`GetTempFile`/`DeleteTempFile(s)`/`DeleteOldTempFiles`/`CopyTempFilesToInstructorExamUploadAndDeleteTempFile`). Columns: `TempFileId`, `Filename`, `FileBytes`, `UsageCode`, `GroupName`, `DateCreated` (documented elsewhere as `dateentered` — live column is actually named `DateCreated`). Currently empty in production. `[CODE: live schema export]` |
| `FileStorage_Files` | Table — **confirmed live**, PK `FileID` (uniqueidentifier), **0 rows** | Read/Write | `FilesStorageDAO.GetFileInfo/AddFileInfo` (metadata). Columns: `FileID`, `LegacyID`, `Source`, `Filename`, `FileLength`, `FileUri`, `WhoUploaded`, `DateCreated`. *(FileStorage domain — see resolved question, recommended home M22; full live-data finding documented there.)* `[CODE: live schema export]` |
| `FileStorage_TempFiles` | Table — **confirmed live**, PK `FileID`, **0 rows** | Read/Write | `FilesStorageDAO.GetTempFileInfo/AddTempFileInfo` (metadata). Same column shape as `FileStorage_Files`. *(FileStorage domain, M22.)* `[CODE: live schema export]` |
| `FileStorage_FilesData` | Table — **does not exist in the live schema** | Read/Write | `DbFilesStorageDAO` (actual bytes, upsert-by-exists pattern, 30-min command timeout). *(FileStorage domain, M22 — full finding there.)* `[CODE: live schema export]` |
| `FileStorage_TempFilesData` | Table — **does not exist in the live schema** | Read/Write | `DbFilesStorageDAO` (actual temp bytes, 10-min command timeout). *(FileStorage domain, M22.)* `[CODE: live schema export]` |
| `sp_FileStorage_DeleteTempFilesOlderThan` | Stored procedure — **does not exist in the live database** | Read | `DbFilesStorageDAO` (lists temp files past a cutoff). *(FileStorage domain, M22 — full finding there.)* `[CODE: live schema export]` |
| `sp_FileStorage_DeleteTempFilesData` | Stored procedure — **does not exist in the live database** | Write | `DbFilesStorageDAO` (bulk-deletes the above). *(FileStorage domain, M22.)* `[CODE: live schema export]` |
| `sp_FileStorage_MoveTempFileDataToPersistentStorage` | Stored procedure — **does not exist in the live database** | Write | `DbFilesStorageDAO` (promotes temp bytes to persistent). *(FileStorage domain, M22.)* `[CODE: live schema export]` |
| `sp_FileStorage_MoveTempFileToPersistentStorage` | Stored procedure — **does not exist in the live database** | Write | `DbFilesStorageDAO` (promotes temp metadata to persistent). *(FileStorage domain, M22.)* `[CODE: live schema export]` |

## UI entry points

Layout = `[NEEDS-HUMAN]` throughout (no `.aspx`/view markup in the decompile — code-behind/controllers only).

| Page/control | Role | Purpose |
|---|---|---|
| `user/instructor/iletter.aspx` / `ilettercontent.aspx` | Instructor | View/download a student's current accommodation letter for a course (CW-M17-007/014). |
| `ctrls/Instructor/CtrlInstructorConfirmViewedLetter` | Instructor | Confirm having reviewed/received the letter (CW-M17-016). |
| `user/test/AccommodationsLetter.aspx` / `AccommodationsLetters.aspx` | Student | View/download own accommodation letter(s) (CW-M17-014). |
| `user/misc/StudentLetters.aspx` | Student/Staff (role not confirmed) | A letters list/landing page distinct from the two above — purpose not fully traced this pass. `[NEEDS-HUMAN]` |
| `Areas/Loa/Controllers/LoaLogicController` (`DownloadLetter`/`DownloadLetters` actions) | Student, Instructor (unauthenticated, hashed link) | External-access letter download without a normal login (CW-M17-015; cross-ref M04 `Loa`/`ExternalAccess`). |
| `user/Forms/Form.cs`, `user/survey/survey.cs` | System (M16) | Load a confirmation-email template by id and send it after a form/survey submission (CW-M17-030). |
| `DynamicScreens/Controls/CtrlLinkLabel` | Staff (WinForms) | A dynamic-screen control that downloads a template's attached document file. |
| (no UI found) `ITemplate` write operations | — | **No confirmed UI caller anywhere** for creating/editing/deleting a template or group — only the generic `TemplateClientManager`/`TemplateRestClientManager` plumbing was found (see Permissions and Open questions). |
| (no UI found) email-history viewing | — | **No confirmed UI or API caller** reads `emailhistory` back — `IEmailHistoryLoggerManager` exposes only `LogItem`. |
| (no UI found) `AccommodationBatchLetterEmailsManager.SendLetters` | — | **No confirmed caller at all** — not WCF-exposed (only `GetBatchLetterSentDates` is), not found in Reports, not found in any job. |
| `ReportFunctions.BatchEmailDialog`/`ReportFunctionParameterControl_BatchEmail3` (WinForms, `ReportFunctions` project) | Staff | The old desktop reporting tool's batch-email configuration screen, backing `BatchEmailWithMailMerge3`'s report-function step; not re-traced in depth this pass. |

## Open questions `[NEEDS-HUMAN]`

1. **No UI caller was found anywhere for template authoring** (create/update/delete a template or group, replace its file/email
   content) — only the client-manager plumbing (`TemplateClientManager`) that such a UI would call. Confirm whether this happens
   through a WinForms screen not present in this decompile, through direct database administration by TechnoPro support, or not
   at all at this institution (i.e. the institution's templates were seeded once and are never edited in-app). **Refined by
   Phase 4**: the live database holds 61 real template rows across 6 groups, so templates are genuinely in active use — this
   doesn't resolve *how* they get authored, but rules out "this feature was never actually turned on." `[CODE: live schema
   export]`
2. **`AccommodationBatchLetterEmailsManager.SendLetters` (the batch accommodation-expiry-letter send) has no confirmed trigger of
   any kind** — not WCF-exposed, no Reports-engine caller, no job-engine caller, no UI caller. Confirm whether this feature is
   actually run today (perhaps via the undecompiled desktop client, or a mechanism this pass didn't locate) or is dormant/unused.
3. **No UI or API reads the `emailhistory` write-only audit log back.** Confirm whether staff ever view sent-email history today
   (e.g. via a custom Report against the raw table, or a screen not in this decompile), or whether the log is purely a forensic
   trail nobody looks at. **Refined by Phase 4**: the live table holds 105,574 rows with no primary key defined at all — this is
   a large, heavily-written production log, which makes "is anyone actually reading this back" a more consequential question
   (either a lot of forensic value is going unused, or a reader exists outside this decompile, e.g. a custom Report against the
   raw table). `[CODE: live schema export]`
4. `IMailMergingDoc.GenerateAccommodationLetterForExternalLogicRulesUser`'s caller/trigger was not traced — confirm what "external
   logic rules user" refers to and when this path (as opposed to the normal `AutoMailMergeAccommodationLetter`) is used.
5. `user/misc/StudentLetters.aspx`'s exact role/relationship to `AccommodationsLetter(s).aspx` was not resolved in this pass.
6. Which concrete backend (`DbFilesStorageManager` vs. `AzureFilesStorageManager`) is actually bound to `IFilesStorageManager` at
   this institution was not found (a Unity container registration this pass didn't locate) — relevant to M22's eventual writeup,
   not re-derived here since FileStorage's recommended home is M22. **Narrowed, not fully resolved, by Phase 4**: the live
   database has zero rows in the DB-blob metadata tables and is missing the DB-blob bytes tables and all four supporting
   procedures entirely (see Features/DB objects referenced above) — by elimination this rules out `DbFilesStorageManager` ever
   having run successfully in production (it has nothing to write to), leaving `AzureFilesStorageManager` or "the abstraction is
   simply unused" as the only live-evidence-consistent options. Full write-up in M22. `[CODE: live schema export]`
7. Whether the `EmailClassLibrary` legacy desktop helpers (Outlook-automation / `mailto:` composer) are still exercised today
   depends on whether the WinForms-era tools that reference them (`ClockWorkAPI`, `ReportFunctions`) are still in use — same open
   question as the desktop client generally (cross-ref `00-assembly-map.md` §6.1).
8. Screen layout for every page/control above is unknown (`.aspx`/view markup not in the decompile) — add all pages in the table
   above to the Phase 5 walkthrough checklist.

## Pain points and improvement ideas

- **A constructor bug silently discards each template-group-meaning's declared email-vs-document type**:
  `TemplateGroupMeaningAttribute`'s constructor takes a `TemplateType` argument but always stores `eTemplateType.Unknown`
  regardless — every one of the 15 `eTemplateGroupMeaning` entries' declared type is unreadable at runtime (observation,
  confirmed by reading the constructor body; see Business rule 3).
- **The physical `emailtemplates` table has drifted badly from its column names**: `UpdateTemplate`'s SQL writes the attachments
  list into the column literally named `eattachments`... except it doesn't — it writes the *subject* into `eattachments` and the
  *attachments* XML into `warningifmissingcodes`, and separately reuses `errorifmissingcodes` (a column whose name suggests a
  validation flag) to store the template's field-mapping dictionary. A rebuild's schema should not inherit any of these names
  (observation, confirmed by reading `TemplateDAO`'s literal SQL text).
- **The document's bytes are stored as hex-encoded text, not a binary column**: `emailtemplates.emisc` is read back via
  `CAST('<data>' + CAST(emisc AS varchar(max)) + '</data>' AS xml).value(..., 'varbinary(max)')` — a SQL Server text-to-binary
  decoding trick, rather than a native `varbinary(max)`/`image` column holding the bytes directly (observation).
- **`eTemplateGroupMeaning.InventoryProduct` and `eTemplateGroupMeaning.EmailStudent` both match the group title `"inventory"`**,
  so `TemplateGroup.Meaning`'s first-match lookup can only ever resolve to whichever one is earlier in the enum's declaration
  order for a group actually titled "inventory" — the two meanings are not actually distinguishable from stored data alone
  (observation).
- **Two structurally identical Aspose-based document-merge implementations exist, and one of them — the `Common.DAO.*` family —
  is entirely dead**, never named by the one attribute that decides which implementation to load. A rebuild should not carry
  forward the dead copy, and should note that the live one's project name (`Common.MergedDocumentWord/Text/Pdf`, no "DAO") is the
  less obviously "real" of the two at a glance (observation; see resolved question above).
- **A whole standalone utility (`Common.Pdf.PdfFormUtility`) and a whole standalone class (`EmailClassLibrary.MeetingRequest`,
  with its own independent raw-SMTP send path) have zero confirmed callers anywhere in this decompile** — built, working code that
  nothing reaches (observation).
- **The batch accommodation-letter-expiry-notification feature (`AccommodationBatchLetterEmailsManager.SendLetters`) is fully
  implemented against real settings and real SQL, but has no confirmed trigger of any kind** — not even exposed over its own
  WCF contract (which exposes only the read side, `GetBatchLetterSentDates`). This is a different, more extreme version of the
  "built but unreachable" pattern already seen in other modules — here the entire feature, not just one write path, appears
  unreachable (observation; see Open questions).
- **The email-history audit log is architecturally write-only**: its manager interface has exactly one method
  (`LogItem`), with no load/query counterpart anywhere in the traced code, despite the data being encrypted at rest as if it were
  meant to be retrievable (observation).
- **`GenerateDocumentFromPrintCodes`'s hard-coded column headers (`"Time", "Name", "Patient ID", "Medicare", "Birthdate",
  "Telephone"`) read like a medical/clinic scheduling screen, not an accessibility office** — likely copy-pasted from a different
  TechnoPro product sharing this codebase and never adapted to ClockWork's own domain; worth flagging as evidence of
  cross-product code reuse elsewhere in this decompile too (observation).
- **Two different DAOs in the same email/file-attachment feature make opposite assumptions about whether the optional separate
  "Files" database exists**: `TempFileDAO` defensively falls back to the main `ClockWork` connection if `ClockWorkFiles` isn't
  configured; `EmailAttachmentDAO` calls `DatabaseLayerFactory.ClockWorkFiles` directly with no fallback, and would presumably
  throw at an institution that never configured that second database (observation).
- **`MailMergingManager` (7,115 lines) is a single class with on the order of 250 near-identical per-merge-code switch branches**,
  one manager instance reaching into a dozen other modules' managers directly — a maintainability concern independent of
  correctness, and a strong argument for a rebuild to model "a merge code's value source" as data/configuration rather than a
  hand-written branch per code (observation).
