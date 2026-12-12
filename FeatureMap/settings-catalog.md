# Settings Catalog

Every configuration key/flag that changes Clockwork's behavior, found while writing each Phase 2 module and
finalized in Phase 3. **Status: finalized** — all 23 modules' settings merged below, and the top-level
question of how many settings systems exist has been definitively answered by M22 (§ "M22 — Platform and
administration" below is the authoritative section; read it first). See
`cross-cutting/permissions-model.md` for the separate (and much larger — 10 mechanisms, not just the
settings question) finding about how *authorization* works, which is distinct from configuration/settings.

## Key finding: the settings system itself — 4 real mechanisms, not 2 (resolved definitively by M22)

- **`OldUserSetting`/`eSettingCode`** (563 declared codes) — person/group/"everyone"-scoped. Wired
  end-to-end through DAO/manager/mapper/WCF, and even used as a live REST-authorization gate in
  `Common.Web.Security.InventoryAdminHandler`. `[CODE]`, confirmed in M02. The **dominant mechanism for
  per-user/role behavior**.
- The `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` model has **zero wiring**
  anywhere in the 127 first-party folders (no DAO, no manager, no WCF) — dead scaffold, likely an abandoned
  rewrite. **Do not carry this model forward into a rebuild's data model.** `[CODE]`
- **`misc`/`eMiscCode`** — a single global row per code, hit by **four separate, uncoordinated DAOs**
  (M02's `MiscCodeDAO`, M22's WCF-exposed `MiscTableSettingsDAO`, a third standalone `Misc/MiscDAO`, and
  inline ad hoc SQL in `LookupCourses/SessionDAO`). `[CODE]`, confirmed in M22.
- **The "modern Setting catalog"** (`Setting`/`AppSetting`/`Group`/`LookupSetting`, table `websettings2`) —
  the one M09 and M16 each found settings under and couldn't place. Confirmed by M22: scoped **per server
  instance** (not per-user), ~878 codes across 33 licensable `Group`s, full WCF/REST/WinForms exposure,
  heavily used live (146 files in `ClockWorkWeb` alone — this exact figure/method wasn't reproducible on a
  2026-12-09 recheck; see §3 item 3 below for the corrected detail). `[CODE]`
- **`MiscSafe`** — a fourth store, free-text uppercased string keys, no enum catalog at all. `[CODE]`,
  confirmed in M22.
- **`IReferenceTableSetting`** — not actually a settings store; a generic dropdown-population helper only.
  Flagged so it isn't mistaken for a fifth mechanism. `[CODE]`, confirmed in M22.

**For a rebuild**: treat the four real mechanisms above as four genuinely separate systems to either
consolidate deliberately or keep separate by scope (per-user / global-flat / per-instance-licensed /
free-text) — don't assume any single one is "the" settings system. Full detail in
`modules/M22-platform-admin.md` and its section below.
- Settings are stored per-scope: user, group, or "everyone" (institution-wide) — a chunk of the `System`
  group of `eSettingCode` (SMTP server/port/credentials, default DB name, ClockWork server URL, web base
  URL, data-sync toggles) is genuinely institution-wide config at the "everyone" scope, overlapping
  conceptually with M22's `AppSetting`/`MiscTableSettings` domains. Flag for Phase 3 to reconcile.
- Permission checks are **not centralized** — three independent, non-interoperating mechanisms exist:
  `UserPermissionEnum`/`IPermissionManager` (the primary one), ad hoc `OldUserSetting` boolean reads inside
  individual `Common.Web.Security` REST authorization handlers, and a third legacy bitmask cache
  (`ClockWorkAPI.AppPermissionsManager`) in the WinForms desktop layer. `[CODE]`
- Permission polarity is sign-encoded and undocumented in code: negative `UserPermissionEnum` values are
  deny-style (default-allow), positive values are grant-style (default-deny) — easy to get backwards when
  adding a new permission. `[CODE]`

## Settings found per module

### M01 — People, accounts and identity

| Setting | Purpose |
|---|---|
| `LOGIN_AuthenticationContext` | Configures which authentication chain item(s) are active (native/LDAP/AD/CAS/Shibboleth/Portal/PortalGuard/ADFS). |
| `LOGIN_AuthorizationContext` | Post-authentication authorization context configuration. |
| `LOGIN_PostAuthenticationReport` | Optional custom report that can override the authenticated username/student number after login. |
| `LOGIN_CollectCredentialsUrl` | URL used to collect credentials for certain SSO flows. |
| `LOGIN_CAS_ServiceValidateUrl` | CAS `serviceValidate` endpoint URL. |
| `LOGIN_EnableVerboseLoggingForAuthenticationAuthorization` | Debug/verbose logging toggle for the auth pipeline. |
| `LOGIN_LoginFirstWithoutCredenntials` *(sic — typo in source)* | Allows a login flow that doesn't start by prompting for credentials (e.g. SSO-first). |
| `GENERAL_InPortalEnvironment` | Flags that the app is running inside a university portal/SSO wrapper context. |
| `INSTRUCTOR_LoginProblems_{Enabled,Email,Message}` | Instructor-login-problem reporting: on/off, contact email, display message. |
| `MODULES_ENABLED_{Instructor,Notetaking(b),Veterans}` | Per-module feature toggles. |
| `eMiscCode.LoginMethod` | Active login method selector (see Entities `eLoginMethod`/DTO `eLoginMethodDTO`). |
| `eMiscCode.LdapSettings` | LDAP connection settings bundle. |
| `eSettingCode.SETTING_GroupWith{Student,Staff,Room,Resource,GroupIds}ForDropList[_SQL]` | Controls which "drop list" grouping options are shown and whether custom SQL drives them. |
| `SETTING_Use_Restrictive_Default_Settings_and_Permissions` | Global toggle for a more restrictive default permission posture. |
| `SETTING_EmailControlID` | Identifies which dynamic-form control holds a person's email for notification purposes. |

### M02 — Permissions and user settings

~90 of the 563 declared `eSettingCode` values were confirmed as actually read/written in code (grouped by
`eOldUserSettingGroup` — full enumeration left in source `eSettingCode.cs` for Phase 4's automated
extraction rather than hand-transcribed here given the size). Key permission gates:

| Permission (`UserPermissionEnum`) | Gates |
|---|---|
| `UseAdminProgram` | Access to the admin program/area at all. |
| `Admin_UsersResources` | Managing users/resources in admin. |
| `Admin_ManageStudents` | Managing student records in admin. |
| `ViewScreen` / `ModifyScreen` / `CreateScreen` | Dynamic-screen (form) view/edit/create rights. |

Hard-coded bypasses found (not settings, but behaviorally equivalent — flag for security review in Phase 3):
group id `10` and Role id `10` both act as an admin bypass in different code paths.

### M11 — Courses, terms and registrations

| Setting | Purpose |
|---|---|
| `SELFREGC_CourseEndDateAuthorizationExtensionInDays` | Days past a course's end date that self-registration accommodation actions remain authorized. |
| `TESTBOOKING_CourseEndDateAuthorizationExtensionInDays` | Same, for test booking. |
| `TESTBOOKING_SpecialAccommodations` | Special-accommodation toggle/config for test booking. |
| `TESTBOOKING_AccommodationsExpiryDateCid` | Which dynamic-form control holds the accommodation expiry date, for test-booking checks. |
| `EXAMBOOKING_CourseEndDateAuthorizationExtensionInDays` | Same extension concept, for exam booking. |
| `EXAMBOOKING_SpecialAccommodations` | Special-accommodation toggle/config for exam booking. |
| `INSTRUCTOR_AccommodationLetterCourseEndDateAuthorizationExtensionInDays` | Same extension concept, for instructor accommodation-letter visibility. |
| `INSTRUCTOR_TestExamCourseEndDateAuthorizationExtensionInDays` | Same, for instructor test/exam visibility. |
| `INSTRUCTOR_DontShowStudentAccommodationCid` | Which dynamic-form control(s) to hide from instructor view of student accommodations. |

Note: `eCourseUsageType` (8 values) drives these per-action day-extension settings, but only 6 of 8 values
have a mapped setting found so far — gap noted in `modules/M11-courses-terms-registrations.md`.

### M05 — Appointments core

~25 settings under `APPOINTMENTBOOKING_*` controlling student self-service booking cutoffs, booking-rule
thresholds, and channel configuration — **channels themselves are not a database table; they're XML blobs
stored inside setting values**, parsed at runtime with zero DB queries (see `modules/M05-appointments-core.md`
for the full list and channel-XML structure). Plus point-of-contact and "medical scheduler" settings. Full
enumeration left in the module file given the count.

### M06 — Availability, rooms and resources

| Setting | Purpose |
|---|---|
| `TUTORING_Availability_Schedule_Id` (default 3) | Which `AvailabilitySchedule` (v1) record tutoring availability is read from. |
| `TUTORING_Availability_DurationsAvailable` | Allowed tutoring-session duration options. |

No dedicated permission flag exists anywhere for editing availability or room/seat layouts — `[CODE]`,
confirmed gap, flag for Phase 3's `permissions-model.md`.

### M08 — Test/exam booking and proctoring

Over 150 settings under near-mirrored `TESTBOOKING_*`/`EXAMBOOKING_*` namespaces (booking windows, room/seat
rules, extra-time calculation parameters) plus `INSTRUCTOR_*` acknowledgement/upload settings. Key one to
highlight: **`TESTBOOKING_UseOldPotentialRoomAlgorithm`** — per-instance toggle between the legacy `Booker.cs`
algorithm and the newer `AutoBooker2Manager`/Booker2 engine; both are live production code paths, not
legacy-vs-current. Full list left in `modules/M08-test-exam-booking.md` given the count.

### M03 — Intake, cases and student files

~25 settings under `INTAKE_*`, `STUDENTFILES_*`, `ALTERNATEFORMAT_StudentConfidentialityAgreement*`,
`REQUIREDSESSIONFORM_*`, plus the shared `SETTING_EmailControlID`. Worth flagging: the confidentiality
agreement's enforcement gate is only wired up for Alternate Format, and its displayed *text* ignores the
per-module parameter entirely (hard-wired to an Alt-Format setting) despite the mechanism being designed as
genuinely per-module. Full list in `modules/M03-intake-cases-files.md`.

### M04 — Accommodations and requests

~25 `SELFREGC_*` settings (eligibility windows, hidden/auto-approve control-id lists, a custom
email-logic-rules XML blob, wording overrides) — cross-references `TESTBOOKING_AccommodationsExpiryDateCid`
(M08) and `INSTRUCTOR_DontShowStudentAccommodationCid` (M12). Full list in
`modules/M04-accommodations-requests.md`.

### M07 — Workshops

Full `Group.WORKSHOPS` catalog (12 settings) plus two borrowed M05 (`APPOINTMENTBOOKING_*`) settings, the
`MODULES_ENABLED_Workshops` toggle, a licensing gate, and the per-user old-setting
`SETTING_ButtonHide_Workshops`. **Note**: the self-registration "allowed" gate is checked via two different,
inconsistent settings across different pages — flag for correctness review. Full list in
`modules/M07-workshops.md`.

### M12 — Instructor portal

~56 `INSTRUCTOR_*` keys (login, accommodation letters, tests/exams, notifications) — cross-references
settings already catalogued under M01/M04/M08/M11. Full categorized list in
`modules/M12-instructor-portal.md`.

### M09 — Reminders, notifications and alerts

Three unrelated settings mechanisms found side by side: modern `Setting` (`REQUIREDSESSIONFORM_*`), legacy
per-user `OldUserSettings` (`SETTING_AlertsCode`/`SETTING_AlertsDisabled`), and raw `IMiscSafeManager` keys
(`AppointmentsReminder.Enable`/`.Interval`). Full list in `modules/M09-reminders-notifications.md`.

### M13 — Service providers

~50 `NOTETAKINGB_*` keys, ~20 `TUTORING_*` keys (several with sub-key families), 4 shared
`SETTING_ServiceProviders_*` old-settings codes. Full list in `modules/M13-service-providers.md`.

### M14 — Alternative format and inventory

~35 settings total. Notable: two inconsistent legacy prefixes for the same sub-domain
(`SETTING_AlternateFormat_*` vs `SETTING_AlternativeFormat_*` — flag for correctness review),
`SETTING_Inventory_IsInventoryAdmin`/`AllowedCatalogIds` (per-user catalog ACL, defaults to catalog 1 only
if unset), `INVENTORYSYSTEM_ProductBarcodePrefix`, and a JSON setting mapping accommodation-control-id →
allowed alt-formats (direct M04 connection). Full list in `modules/M14-altformat-inventory.md`.

### M16 — Forms, surveys and workflows

`Group.SURVEYS`/`Group.ONLINEFORMS`, `SETTING_FormApprovalOptions` and
`SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue` (both legacy `OldUserSetting`, not the newer
catalog), `MODULES_ENABLED_OnlineForms` + licensing. No settings namespace exists for
DynamicForms/CustomForms/Workflows themselves. Full list in `modules/M16-forms-surveys-workflows.md`.

### M17 — Documents, templates and email

SMTP settings (`SETTING_SMTP_SETTINGS` + 5 legacy keys), a 12-deep from-address fallback chain,
accommodation-letter template-chooser settings (incl. an admin override-SQL option), batch-letter
enable/time-frame settings, and a `"Pdf Template"` product-license gate that Word/Text templates don't
need. Full list in `modules/M17-documents-templates-email.md`.

### M10 — Calendar sync

~24 settings under Settings-Group `CLOCKWORKAPPOINTMENTSYNC`, including the admin-maintained
`ClockWorkUsersToSync` XML roster (which ClockWork person maps to which external mailbox), shared
Exchange-delegate/Google-service-account credentials, and 3 confirmed-orphaned settings
(`ConnectToExchangeServer`, `LastModifiedTime`, `LastSyncDate` — defined, never read anywhere). Full list
in `modules/M10-calendar-sync.md`.

### M15 — Veterans

18 `VETERANS_*` settings for the live (`Veteran`) system. The dead `Vets` model has zero settings of its
own. Full list in `modules/M15-veterans.md`.

### M18 — Reports engine and extensibility

~20 Reports-related settings, including 3 that look like they should gate report create/visibility
(`SETTING_Reports_CreateOrEditReports`, `SETTING_AvailableReports`, `SETTING_Reports_AvailableReportGroups`)
but are **never actually read by any code** — the permission gap noted above. Also `SETTING_RunDataSyncReportsLocally`,
and the cross-module "point a setting at a report ID" hooks for M03/M08/M13/M14/M19. Full list in
`modules/M18-reports-engine.md`.

### M19 — Data sync and integration

Six `DataSyncInfo` report-id settings (which report performs each sync role), plus
`SETTING_DataSync_DropCourseEndDateBuffer`, `SETTING_DataSync_DisableFinalExamSync`, and per-course/
per-registration/per-assignment data-sync exemption flags (`IsExemptFromDataSync`,
`NormalAndExemptFromDataSync`, `IsExemptAssignmentFromDataSync` — these are data flags, not settings, but
function the same way). All plain `OldUserSetting` values; no dedicated DataSync settings UI was found.
Full list in `modules/M19-data-sync-integration.md`.

### M20 — Jobs and scheduling engine

`MiscTableSettings` id 1340 (operator flag indicating which job system — `ClockWorkDailyJob` or
`ClockWorkServerJob` — *should* be live; no runtime code actually enforces it), raw `IMiscSafeManager`
keys `AppointmentsReminder.Enable`/`AppointmentsReminder.TotalSecondsBetweenCheckingForAppsReminder` (gate
the separate lightweight `ClockWorkServerTimer`/`TimerManager` mechanism — 3 named timers). Full list in
`modules/M20-jobs-scheduling.md`.

### M21 — Audit, snapshots and data lifecycle

No dedicated settings/permissions found for any of this module's 7 mechanisms.

### M22 — Platform and administration (the settings-system itself — read this first)

**Four real, mostly uncoordinated settings/configuration mechanisms were found to exist side by side,
plus one misleadingly-named unrelated helper** — this resolves a question several earlier modules (M02,
M09, M16, M19, M20) each partially bumped into without the full picture:

1. **`OldUserSetting`/`eSettingCode`** (documented under M02 above) — person/group/"everyone" scoped,
   ~563 declared codes, tables `settings`/`settingsgroups`. Confirmed by M02 as the dominant mechanism for
   per-user/role behavior.
2. **`misc`/`eMiscCode`** — a single global row per code, table `misc`. Hit by **four separate,
   uncoordinated DAOs**: M02's `MiscCodeDAO`, M22's own WCF-exposed `MiscTableSettingsDAO`/
   `IMiscTableSettings` (LDAP connection info + active login method), a third standalone `Misc/MiscDAO`,
   and inline ad hoc SQL inside `LookupCourses/SessionDAO`. No single owner.
3. **The "modern Setting catalog"** (`Setting`/`AppSetting`/`Group`/`LookupSetting`/`SettingSemantic`,
   table `websettings2`) — this is the one M09 and M16 each found settings under and couldn't place.
   Confirmed: scoped **per server instance** (not per-user), ~878 codes across 33 licensable `Group`s
   (`Group.cs` has 35 total members; 33 = 35 minus the 2 non-product placeholder categories `Unknown`/
   `Custom` — noted 2026-12-09 as a derivation worth spelling out, since it isn't 35-minus-the-9-inactive-ones,
   which would give 26, not 33),
   full WCF (`IWebSettings`)/REST/WinForms exposure via `WebSettingManager` (current;
   `SettingManager`/`ISettingManager` is deprecated). Confirmed heavily used live (a broad search for the
   modern-Settings namespace/manager across `ClockWorkWeb` finds 174 files; the narrower "146 files" figure
   and its exact method could not be reproduced as of a 2026-12-09 recheck — `WebSettingManager` itself has
   zero direct references inside `ClockWorkWeb`, which appears to go through an intermediate layer instead —
   but the qualitative "heavily used, in the hundreds of files" picture, spanning
   TestBooking/DataSync/Intake/MailMerging/Notetaking/StudentFiles/Updates, is corroborated either way).
   Default values can embed full HTML pages or XML email templates directly in the
   enum attributes. **Corrected 2026-12-09:** each `Group`'s `LicensingProductName` is NOT "zero code anywhere
   reads" / purely decorative — `LicensingClientManager.GetProductStatus`/`LicensingRestClientManager.
   GetProductStatus` both read it directly, feeding a live license-status check (`LicensingClientWebClientManager.
   CheckIsModuleLicensed`/`IsModuleLicensed`) that gates 24+ first-party `ClockWorkWeb` pages, redirecting to a
   "not licensed" page when a module's product is unlicensed. See `cross-cutting/multi-tenancy-and-deployment.md`
   §2.2 for the full citation trail.
4. **`MiscSafe`** (`IMiscSafeManager`/`MiscSafeDAO`, table `miscsafe`) — a fourth store, no enum catalog at
   all, free-text uppercased string keys (e.g. `AppointmentsReminder.Enable`, already found by M09/M20).
5. **`IReferenceTableSetting`** — **not actually a settings store** despite the name; just a generic
   "distinct values from an arbitrary DB column" dropdown-population helper. Flagged so it isn't mistaken
   for a fifth real mechanism.

**For a rebuild**: treat mechanisms 1–4 as four genuinely separate systems to either consolidate or
deliberately keep separate by scope (per-user / global-flat / per-instance-licensed / free-text) — don't
assume any one of them is "the" settings system. Full detail in `modules/M22-platform-admin.md`.

### M23 — Billing/Invoicing

None — no settings or permissions exist for this module; it has no reachable entry point for any to gate.

## Next steps

Phase 2 is complete (all 23 modules merged above). Phase 3's `cross-cutting/settings-catalog.md` and
`cross-cutting/permissions-model.md` deliverables (plan §4) should now consolidate this file — in
particular, formalizing the M22 finding that four separate settings mechanisms exist — into the final
cross-cutting writeup, including a role×permission matrix.
