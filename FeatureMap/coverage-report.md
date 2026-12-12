# Coverage Report (Phase 6 — Verification)

Produced by an independent reviewer who did not write any of the 23 module files, per the plan's
§7 requirement. This report is generated from a script that re-derives four inventories directly
from the decompiled first-party C# source, then checks whether each extracted item is mentioned
anywhere in `FeatureMap/modules/M01-*.md` … `M23-*.md`.

Script: `FeatureMap/_tmp/coverage-check.py` (Python 3, stdlib only). Run it with:

```
python -I FeatureMap/_tmp/coverage-check.py > FeatureMap/_tmp/coverage-output.json
```

A copy of its JSON output from this run is kept at `FeatureMap/_tmp/coverage-output.json` for
anyone who wants the raw, un-triaged, line-by-line miss list behind the summarized tables below.

## 1. Methodology

**Extraction (reads source only, never touches `FeatureMap/modules/`):**

1. **WCF operations** — every `.cs` file directly under
   `ClockWorkServer.Contracts/ClockWorkServer/Contracts/` (excluding the `DTO/`, `DataContracts/`,
   `Faults/` subfolders) that carries `[ServiceContract]` is parsed for its interface name, then
   every `[OperationContract]`-tagged method signature inside it.
2. **Enums** — every first-party folder (the 128 folders listed in `00-assembly-map.md` §2 that
   still exist on disk) is scanned for `enum Name { … }` blocks; member identifiers are extracted
   from the body.
3. **Entity/DTO domains** — parsed directly out of the two tables in
   `FeatureMap/01-domain-inventory.md` (93 Entity domains, 83 DTO domains), not re-derived from
   disk, since that file *is* the authoritative Phase-1 enumeration this plan asks Phase 6 to check
   against.
4. **Web pages / controller actions** — every `.cs` file under
   `ClockWorkWeb/TechnoPro/ClockWorkWeb/{user,staff,admin,ctrls,custom,Areas}` (excluding
   `Models/`/`Controllers/` subfolders, which are handled separately) is treated as one "page" unit
   keyed by its file stem and primary class name. Every `public …Controller.cs` under `Controllers/`
   (top-level and `Areas/*/Controllers/`) is parsed for its class name and public action-shaped
   methods.

**Coverage check:** for each extracted item, a plain **substring search** (case-sensitive) of its
identifier against the concatenated text of all 23 module files — exactly the "simple
substring/name search" the plan's §7 calls sufficient. No semantic matching was attempted.

**Known limitations of substring matching (read before the numbers below — they explain most of
the apparent shortfall):**

- **Naming-convention mismatches, not missing content.** C# interfaces are conventionally named
  `IFoo`; module prose almost universally drops the leading `I` ("the `AppointmentType` lookup",
  not "`IAppointmentType`"). DTO-side enums are conventionally named `eFooDTO`, mirroring an
  Entity-side `eFoo`; module prose cites the Entity-side name once and doesn't repeat the DTO
  mirror. Both conventions make strict substring matching under-count real coverage. The script's
  output was re-checked against both conventions where it mattered (§2–3 below).
- **Folder-level summarization in "UI entry points" sections.** The module template documents a
  feature area as "`ClockWorkWeb/user/test` (18 pages)" rather than naming every boilerplate
  login/help/thank-you/master page inside that folder. A page not individually named is not
  necessarily undocumented — the folder/feature usually is. Checked explicitly in §4.
- **Generic/shared method and class names can produce false *positive* hits** in the other
  direction — e.g. `IQuerying.ExecuteNonQuery` registers as "covered" only because a *different*
  interface's identically-named `ExecuteNonQuery` is discussed in M19. This cuts against the
  numbers below being inflated, so it is not a reason to distrust a high score, but it means a few
  of the literal "hits" are coincidental.
- **Enum *value*-level coverage was not checked, only enum *name*-level.** Several enums have
  hundreds of members (`eSettingCode` ~563, `eAuthenticationContextItemParameter` 133,
  `eFunctionType` ~160) and the module template explicitly collapses long lists ("+15 more"). Per
  the plan's own instruction not to chase diminishing returns, this script reports whether an enum
  is *named*, not whether every one of its values is individually listed.
- **"Pages" extraction also swept up some non-page helper/wrapper classes** that happen to live in
  a page folder (e.g. `CalendarEvent`, `AvailabilityWrapper`, `FileIconExtension`). These are
  visible in the per-folder breakdown in §4 and should not be read as missing screens.

## 2. Summary table

| Category | Extracted | Strict substring hit | Strict % | Refined/contextualized hit | Refined % | Plan's 100% target met? |
|---|---|---|---|---|---|---|
| Entity domains (01-domain-inventory.md) | 93 | 93 | **100%** | — | — | **Yes** |
| DTO domains (01-domain-inventory.md) | 83 | 83 | **100%** | — | — | **Yes** |
| WCF service-contract operations | 1,292 (170 interfaces) | 698 | 54.0% | 1,271 (interface/domain represented somewhere) | **98.4%** | No — 21 ops / 5 interfaces with zero trace (see §3) |
| Public enums — broad sweep, all 128 first-party folders | 481 | 274 | 57.0% | n/a (see domain-scoped row — broad sweep includes large volumes of UI/plumbing enums outside the plan's functional-spec intent) | — | No, but see next row |
| Public enums — domain-model scope only (`Common.Public/.../Entities` + `ClockWorkServer.Contracts/.../DTO`, matching `01-domain-inventory.md`'s own stated scope) | 275 | 231 | 84.0% | 251 (after `DTO`-suffix-aware check) | **91.3%** | No — 24 enums genuinely unmentioned (see §3) |
| Web pages (page-folder `.cs` files) | 313 | 137 | 43.8% | 312 (folder/feature-area represented somewhere) | **99.7%** | n/a (not one of the plan's three 100%-target categories) |
| MVC controller actions | 50 | 23 | 46.0% | 50 (controller class represented somewhere) | **100%** | n/a |

**Bottom line against the plan's explicit "100% of operations, enums and domains" target:**
domains are genuinely at 100%. Operations and enums are **not** at 100% on a literal reading, but
the great majority of the raw shortfall is naming-convention and folder-summarization noise, not
missing content — real, actionable gaps are a short, specific list (45 items total: 21 WCF
operations + 24 enums), given in full below.

## 3. WCF service-contract operations — detail

1,292 operations were found across 170 `[ServiceContract]` interfaces (matches the project's own
count: PROGRESS.md's M09 entry independently describes "the only one of 170+ WCF contracts with
none found"). Literal method-name substring matching hits 698/1,292 (54.0%).

Triage of the 594 literal misses:
- **305** belong to an interface whose name (with the `I` prefix) is itself quoted somewhere in the
  modules.
- **268 more** belong to an interface whose name *without* the leading `I` is quoted (the
  documented naming convention above).
- **21** belong to an interface with **zero trace of the interface name under either form,
  anywhere in the 23 module files.** These are the real candidates for a follow-up pass:

| Interface | Missing operations | Likely owning module (by domain) |
|---|---|---|
| `IAppointmentShowTimeAsType` | `LoadAllShowTimeAsTypes`, `LoadShowTimeAsTypeByAppCode`, `LoadShowTimeAsTypeById`, `DeleteShowTimeAsTypeByAppCode`, `DeleteShowTimeAsTypeById`, `UpdateShowTimeAsType`, `CreateShowTimeAsType` | M05 (Appointments) — small lookup-table CRUD sibling of the main `IAppointment` contract |
| `IClockWorkServerDiscovery` | `GetClockWorkServerInfo`, `GetClockWorkServerInfoAsync` | M22 (Platform/admin) — sibling of the documented `IClockWorkServerConnection` |
| `IInMemoryFilesStorage` | `DownloadFileAsync`, `UploadFileAsync`, `DownloadTempFile`, `DownloadTempFileAsync`, `UploadTempFile`, `UploadTempFileAsync`, `DeleteFile`, `DeleteFileAsync`, `DeleteTempFileAsync` (`DownloadFile`/`DeleteTempFile` happen to string-match elsewhere, see limitations) | M17/M22 — third sibling of the documented `IFileStorage`/`ILargeFileStreaming` pair |
| `IInventoryProductSnapshotAsyncActions` | `SaveAsPointOfContact`, `SaveListAsPointOfContact` | M14 (Inventory) — small sibling of the extensively-documented Inventory contract family |
| `IQuerying` | `ExecuteQuery` (`ExecuteNonQuery` string-matches coincidentally, see limitations) | M19 (Data sync/integration) — sibling of the documented `IUnivDataAccess` |

All five sit inside domains/modules that **are** otherwise well documented (Appointments/M05,
Platform/M22, FileStorage/M17-or-M22, Inventory/M14, UnivDataAccess/M19) — these are small
peripheral interfaces inside an already-covered area that were never individually named, not
undiscovered feature areas.

A further **31 interfaces** have *no single operation* individually name-matched, but the
interface/domain itself **is** discussed elsewhere in the modules (so not real gaps, just
operations that were summarized rather than enumerated one-by-one, consistent with the module
template's stated practice — e.g. M08 explicitly notes "9 `ITestExamBookingView` load variants
collapse into CW-M08-031/032/033/035"):

`IAppointmentCancelInfo`(3), `IAppointmentCancelReason`(6), `IAppointmentIcon`(8),
`IAppointmentNotes`(7), `ICampus`(4), `IClientStartup`(2), `IClientUpdate`(1),
`IClockWorkServerConnection`(1), `ICustomFormListItem`(10), `IFinalExamsView`(2), `IGroup`(6),
`IInventoryAttachment`(9), `IInventoryGroup`(5), `IInventoryLoanStatus`(4),
`IInventoryLocation`(7), `IInventoryProductStatus`(4), `ILegacyAccommodation`(1),
`ILegacyDynamicDataSaveLoad`(1), `ILookupInstructorManagement`(3), `ILookupSubject`(7),
`IMediaContentFile`(12), `IMediaJobStatus`(4), `IMediaPublisher`(6), `IMediaVendor`(6),
`IMessagingDropBox`(4), `IReferenceTableSetting`(2), `IServiceProviderApplication`(8),
`IServiceProviderType`(6), `IStartup`(1), `ISurveyQueue`(9), `IUpdaterRequired`(1)
*(parenthetical = operation count; full per-operation detail for these is in the JSON artifact)*.

The remaining ~91 interfaces with partial misses had at least one operation individually
name-matched; their full per-operation miss list (563 more lines) is in
`FeatureMap/_tmp/coverage-output.json` under `misses.wcf_ops` and is not reproduced line-by-line
here, per the plan's instruction not to over-invest in the last few percent once misses stop
looking like genuine gaps.

## 4. Enums — detail

**Broad sweep** (all 128 first-party folders): 481 enums found, 274 (57.0%) literal hits. Breaking
this down by source folder shows where the "noise" comes from:

| Source folder | Enums found | Missed | Note |
|---|---|---|---|
| `Common.Public` (Entities domain-model tree) | 244 | 22 | Core business-rule enums — the ones that matter most |
| `ClockWorkServer.Contracts` (DTO tree + DataContracts) | 41 | 28 | Mostly `...DTO`-suffixed mirrors of an already-covered Entity enum |
| `AutoComboBox` | 34 | 33 | Third-party-style UI combo-box control wrapper — widget styling enums, not business features |
| `ClockWorkAPI` | 26 | 19 | WinForms desktop client API layer |
| `Common.UI.Web.Entity` | 23 | 16 | Web UI data-binding helper layer |
| `DynamicScreens` | 19 | 17 | WinForms designer screens project |
| (24 smaller folders) | 94 | 72 | Each ≤14 enums; mostly internal plumbing (`Common.Win32`, `Common.Core`, report-rendering helpers, etc.) |

Restricting to the **domain-model scope that `01-domain-inventory.md` itself uses** (the Entities
tree under `Common.Public` + the DTO tree under `ClockWorkServer.Contracts/.../DTO`) — i.e. the
enums that are actually candidates for a module's "Statuses and state machines" section — gives
275 enums, 231 literal hits (84.0%), rising to **251/275 (91.3%)** once the `...DTO`-suffix
convention is accounted for (an enum counts as covered if either `eFoo` or `eFooDTO` is quoted).

The remaining **24 enums, with zero trace under either naming convention, anywhere in the
modules** — the genuine, actionable miss list for this category:

| Enum | File | Values | Likely module |
|---|---|---|---|
| `AzureSharedAccessBlobPermissions` | `Entities/Azure/Storage/` | 7 | M22 |
| `InternetInformationServicesVersionDTO` | `DTO/ClockWorkServerConnection/` | 8 | M22 |
| `MonthOfYear` | `Entities/Common/` | 12 | M22 |
| `ReportNodeType` | `Entities/Reports/` | 2 | M18 |
| `eADFSVersion` | `Entities/Authentication/ADFS/` | 3 | M01 |
| `eAddressSize` | `Entities/` | 2 | M01 |
| `eAdfsAuthenticationResultStatus` | `Entities/Authentication/ADFS/` | 3 | M01 |
| `eAuthenticationContextItemParameter` | `Entities/Authentication/Authentication/` | 133 | M01 |
| `eAuthenticationMode` | `Entities/Authentication/` | 2 | M01 |
| `eConfirmDenyStatusDTO` | `DTO/Common/` | 3 | M22 |
| `eCustomControlValidationType` | `DTO/CustomForms/Controls/` | 3 | M16 |
| `eDynamicDataSpecialType` | `Entities/DynamicForms/DynamicDataForReports/` | 2 | M16 |
| `eDynamicFieldAvailableConversion` | `Entities/DynamicForms/DynamicFieldConversion/` | 8 | M16 |
| `eDynamicFieldConversionFieldInfo` | `Entities/DynamicForms/DynamicFieldConversion/` | 4 | M16 |
| `eDynamicFileTypeCode` | `Entities/DynamicForms/DynamicLists/` | 2 | M16 |
| `eGender` | `Entities/People/` | 3 | M01 *(the field "Gender" is documented in M01; the enum identifier itself isn't)* |
| `eLegacyDynamicDataRowState` | `Entities/DynamicForms/Legacy/` | 5 | M16 |
| `eLegacyDynamicDataType` | `Entities/DynamicForms/Legacy/` | 4 | M16 |
| `eMyStudentFilterMethod` | `Entities/People/` | 3 | M01 |
| `eTechnoProProductNames` | `Entities/` | 18 | M22 |
| `eUpdateFileTypes` | `Entities/Updates/` | 18 | M22 |
| `eUpdateFolderAccess` | `Entities/Updates/` | 5 | M22 |
| `eUpdaterServiceCommand` | `Entities/Updates/` | 2 | M22 |
| `eUserGroupObjectType` | `Entities/People/` | 7 | M01 |

Note `eAuthenticationContextItemParameter` (133 values) is the single largest true gap by value
count — worth a specific follow-up look in M01, since it likely encodes meaningful per-item
authentication-context semantics rather than being boilerplate.

## 5. Web pages — detail

313 page-folder `.cs` files found (after excluding MVC `Models`/`Controllers` subfolders, which
are out of scope for this category), 137 (43.8%) literal stem/class-name hits. Grouping the 176
misses by immediate parent folder, and flagging whether that folder's *name* appears anywhere in
the modules (i.e. whether the feature area is discussed at all, even if this specific page isn't
individually named):

| Folder | Missed / Total in folder | Folder name appears in modules? |
|---|---|---|
| `TutoringStudents` | 20/22 | yes |
| `TutoringTutors` | 16/21 | yes |
| `misc` | 14/22 | yes |
| `NotetakingNotetakers` | 14/21 | yes |
| `NotetakingStudents` | 12/16 | yes |
| `schedule` | 9/13 | yes |
| `SelfRegC` | 8/10 | yes |
| `appt` | 7/14 | yes |
| `Forms` | 7/13 | yes |
| `user` (top-level shared pages) | 6/7 | yes |
| `Intake` | 6/8 | yes |
| `test` | 6/18 | yes |
| `ctrls` | 5/9 | yes |
| `ScheduleAppointmentWizard` | 5/5 | yes |
| `Tutor` | 5/8 | yes |
| `student` | 4/10 | yes |
| `survey` | 4/6 | yes |
| `staff` | 3/3 | yes |
| `DynamicForms` (web controls) | 3/3 | yes |
| `instructor` | 2/21 | yes |
| `workshop2` | 2/13 | yes |
| `Captcha` | 2/2 | yes |
| `Calendar` | 2/6 | yes |
| `Tutoring` | 2/2 | yes |
| `Tutee` | 2/2 | yes |
| `Infrastructure` | 2/5 | yes |
| `vet` | 1/10 | yes |
| `Courses` | 1/2 | yes |
| `Staff` | 1/1 | yes |
| `AlternateFormat` | 1/1 | yes |
| `ExternalAccess` | 1/1 | yes |
| `Loa` | 1/1 | yes |
| `custom` | 1/1 | yes |
| **`SmallControls`** | **1/1** | **NO** |

**175 of the 176 missed pages are in a folder that the modules do discuss** — mostly shared
boilerplate (login/help/thank-you/master/not-allowed pages, wizard sub-steps, and a handful of
non-page helper/wrapper classes the extraction incidentally swept up, e.g. `CalendarEvent`,
`AvailabilityWrapper`). This is consistent with the module template's instruction to record "every
page/control/controller" but, in practice, module authors cited representative/key pages per
folder rather than every boilerplate file — a reasonable editorial choice, not a coverage gap.

**The one genuine, folder-level gap:** `ctrls/SmallControls/ctrls_SmallControls_DurationControl.cs`
— a small generic duration-picker UI control with no mention anywhere. Low-priority; almost
certainly a trivial shared input control, not a feature.

## 6. MVC controller actions — detail

50 action-shaped methods found across 12 controller classes (`Controllers/` + `Areas/*/Controllers/`),
23 (46.0%) literal hits. All 27 misses belong to 5 controllers in the `AlternateFormat` MVC Area —
`MediaContentController`, `MessageHandlerController`, `PendingRequestsCartController`,
`StudentFilesController`, `StudentRequestsController` — and **every one of those 5 classes is named
by name in `M14-altformat-inventory.md`** (confirmed by direct grep), consistent with PROGRESS.md's
own description of that Area as "a real, fully live MVC Area" that M14 documents. No miss belongs
to an undocumented controller; the gap here is purely "action method not individually spelled out,"
not a missing controller.

## 7. Overall assessment

- **Domains: 100%/100%, target met.** Both the 93 Entity and 83 DTO domains in
  `01-domain-inventory.md` are mentioned in the module files. This is the plan's cleanest result.
- **WCF operations: literal 54%, but only 21 operations (across 5 small sibling interfaces) show
  zero trace of their owning interface anywhere in the modules.** Target not met on a literal
  reading, but the real punch list is short (see §3 table) and every one sits inside an
  already-documented module.
- **Enums: literal 57% broad / 84% domain-scoped, 91.3% once the `DTO`-suffix convention is
  allowed for.** Target not met; 24 enums (see §4 table) are genuine candidates for a follow-up
  pass, concentrated in M01 (Authentication/People, 8 enums), M22 (Updates/platform, 7 enums), and
  M16 (DynamicForms/CustomForms, 6 enums).
- **Pages and controller actions** (not one of the plan's three 100%-target categories) look weak
  on a literal per-file basis but resolve to effectively complete folder/controller-level coverage
  (99.7% and 100% respectively) once boilerplate-page summarization is accounted for; only one
  trivial shared control (`ctrls_SmallControls_DurationControl`) has zero trace at any level.

**Recommended minimal follow-up** (small, concrete, not a re-audit of any module): fold the 21 WCF
operations (§3) into M05/M14/M17/M19/M22 as appropriate, and the 24 enums (§4) into M01/M16/M22 as
appropriate. Everything else flagged by the raw script run is a documentation-style artifact
(naming convention or folder-level summarization), not missing content.
