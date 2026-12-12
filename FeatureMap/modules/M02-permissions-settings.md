# M02: Permissions and user settings
Status: done | Sources: `Common.Public/.../Entities/UserSettingsPermissions/**`, `Common.Public/.../Entities/SettingsPermissionsGeneral/**`, `Common.Core/.../UserSettingsPermissions/**`, `Common.ICore/ICore/UserSettingsPermissions/**`, `Common.DAO/DAO/UserSettingsPermissions/**`, `Common.DAO.Impl/.../UserSettingsPermissions/**` (incl. `QueryStorage/*`), `Common.Core.Mappers/UserSettingsPermissions/**`, `ClockWorkServer.Contracts/.../IPermissions.cs`, `IOldUserSetting.cs`, `DTO/UserSettingsPermissions/**`, `ClockWorkServer.Common.Services.Impl/PermissionsServiceManager.cs`, `ClockWorkServer.Client.Services/Proxies/Permissions*`, `Common.ClientManager.ICore/ICore/UserSettingsPermissions/**`, `Common.ClientManager.Core/.../UserSettingsPermissions/**`, `Common.Rest.ClientManager.Core/UserSettingsPermissions/**`, `Common.Web.Security/Authorization/Requirement/{Inventory,UserAccount}/**`, `ClockWorkWeb/.../admin/settings/**`, `ClockWorkAPI/AppPermissionsManager.cs`, `Common.Core.ClockWorkAudit/AuditHandlers/**`, `Common.Core.Exchange/ExchangeSyncAdministrationManager.cs`, `Common.Core/.../AppointmentsCalendar/AppointmentHolidayManager.cs`, `Common.Core/.../Membership/MembershipManager.cs`, `Common.Public/.../Entities/Snapshot/OldSettingsAndPermissions/**` | Coverage: 15 of 15 `IPermissions`+`IOldUserSetting` WCF operations mapped, plus all internal (non-WCF) manager/DAO methods and every enum in scope

## Purpose
This module stores and evaluates **who is allowed to do what** (permissions) and **how the application behaves for a given person/group/everyone** (settings), at the per-user and per-group level — distinct from the system-wide platform configuration covered by M22. It is consumed by staff/admin tooling (permission grants, feature toggles, UI customization) and, less obviously, by the REST authorization pipeline and several other modules that read individual setting codes to decide their own behaviour (test booking, alt-format, data sync, accommodation letters, appointments). `[CODE]`

## Actors and roles
- **Admin staff** — members of the admin group (`IPeopleGroupManager.IsAdmin`, M01) bypass essentially all non-screen permission checks and are the only ones who can view/edit another person's or group's permissions/settings. `[CODE]` `PermissionManager.LoadUserPermissionSet`, `OldUserSettingManager.LoadAllUserSettings`
- **Regular staff/instructor/service-provider users** — subject to the person→group→everyone permission and setting resolution described below; what they see/can do (screens, buttons, admin sections) is gated by their resolved `UserPermission`/`OldUserSetting` values. `[CODE]`
- **Students** — have at least one personal self-service setting (`SETTING_StudentOption_UseAccessibleViewsOnWeb`); the bulk of the ~560 declared setting codes are staff/admin-facing. `[CODE]`/`[INFERRED]`
- **System/background processes** — the server bootstrap (`ClockWorkServer.Core.Impl.ServerExecutingContext`), the self-diagnostic audit (`Common.Core.ClockWorkAudit`), the accommodation-letter mail-merge manager (`Common.Core.SpireDoc`), the Exchange sync admin manager, and the holiday-conversion one-time-migration logic all read `OldUserSetting`/`MiscCode` values to configure their own runtime behaviour — these are not "users" but are real consumers of this module's data. `[CODE]`
- **REST API clients** — gated in several places by ASP.NET Core `AuthorizationHandler`s that read an Old-setting boolean directly as the authorization decision (see Business rule 11). `[CODE]`
- **Desktop (WinForms) admin tool** — the only UI that edits raw permission/old-setting rows per person/group/everyone, via the WCF `IPermissions`/`IOldUserSetting` contracts. The `.exe` shell itself is not present in this decompile (see `00-assembly-map.md` §1.1/§6); only the contracts, proxies, and (unused) editor-control class-name strings referencing a missing `Common.UI.Admin.WinForms` assembly survive. `[CODE]`/`[NEEDS-HUMAN]`

## Features
| ID | Feature | Actor | Description | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M02-001 | Person→group→everyone permission resolution | System (any user) | `IsUserAllowed(pid, permission)` loads all permission rows for the person and their groups, giving a person-level row priority over group/everyone rows for the same code. | `PermissionManager.IsUserAllowed/GetIsAllowedResult` | [CODE] |
| CW-M02-002 | Screen-level view/modify/create permission resolution | System | Three dedicated "screen number" permission codes (`ViewScreen`/`ModifyScreen`/`CreateScreen`) are resolved into per-screen-number allow-lists rather than a single bool. | `PermissionManager.IsUserAllowedToViewScreen/ModifyScreen/CreateScreen`, `GetPermissionScreenNums` | [CODE] |
| CW-M02-003 | Admin bypass of general permissions | Admin | Admins get every non-hidden, non-screen permission marked allowed without consulting stored rows at all. | `PermissionManager.LoadUserPermissionSet` | [CODE] |
| CW-M02-004 | Per-user permission result caching | System | Resolved permission rows and the computed allow-set are cached per person for 10 minutes (`"userPermissions"`/`"userPermissionsSet"`). | `PermissionManager.LoadUserPermissions/LoadUserPermissionSet` | [CODE] |
| CW-M02-005 | Load raw permission grants for a person or group | Admin | Returns the literal stored rows (not resolved/merged) for editing, split into general permissions and the three screen-number lists. | `IPermissions.LoadJustUserPermissions/LoadJustGroupPermissions`, `PermissionDAO` | [CODE] |
| CW-M02-006 | Replace all permission grants for a person or group | Admin | Deletes all existing rows for the target and re-inserts from the submitted set, inside one DB transaction. | `IPermissions.UpdateJustUserOrGroupPermissions`, `PermissionDAO.UpdateJustUserOrGroupPermissions` | [CODE] |
| CW-M02-007 | Legacy bulk permission table load | Admin (desktop) | A second, older query path returning raw `DataTable`s of person/group permissions (not the `UserPermission` object model). | `PermissionDAO.LegacyLoadUserAndGroupPermissionTables` | [CODE] |
| CW-M02-008 | Person→group→everyone old-setting resolution (optionally via a DB stored procedure override) | System | `LoadAllUserSettings` runs `EXEC LoadUserSettings @pid` if that stored procedure exists in the DB, otherwise falls back to an inline `UNION` query with the same semantics — i.e. a site/DBA can override resolution at the DB layer without a code change. | `OldSettingDAO.LoadAllUserSettings`, `QueryStorageOldSetting.QS_LOAD_USER_SETTINGS` | [CODE] |
| CW-M02-009 | Typed setting-value accessors with default fallback | System | `GetSettingValue_String/Int/Bool/ConcatenatedIntList` read the resolved setting list and fall back to the `[OldUserSetting]` attribute's declared default when no row exists. | `OldUserSettingAdapter.cs`, `OldUserSettingManager` | [CODE] |
| CW-M02-010 | Per-user personal setting get/set | Staff/Student (self), Admin (others) | Single-code read/write for one person; writing an empty/zero value deletes the row instead of storing it. | `OldUserSettingManager.GetUserPersonalSettingValue/SetUserPersonalSettingValue`, `OldSettingDAO.SetUserPersonalSettingValue` | [CODE] |
| CW-M02-011 | Group and "everyone" (global default) setting management | Admin | Settings can be set at the group level, or at a synthetic "everyone" level (`groupid = -1`) as the global default when no person/group override exists. | `OldUserSettingManager.UpdateGroupSettings/LoadGroupSettings/LoadEveryoneSettings` | [CODE] |
| CW-M02-012 | Admin-only guard on viewing another person's/group's settings | System | Loading anyone else's settings (or a group's, for a non-member) throws `PermissionDeniedException` unless the caller is an admin. | `OldUserSettingManager.LoadAllUserSettings/LoadPersonSettings/LoadGroupSettings` | [CODE] |
| CW-M02-013 | Old-setting cache with broad invalidation | System | Per-person cache for 30 minutes (`"uUserSettings"`); any save through `SaveSettings` clears a fixed list of 6 related cache keys — corrected 2026-12-09: this includes person-level bulk saves (`UpdateUserSettings`), not just group-/everyone-level changes. | `OldUserSettingManager.SaveSettings/UpdateGroupSettings/UpdateUserSettings`, `cacheKeys` | [CODE] |
| CW-M02-014 | Cross-user/cross-group settings report for one setting code | Admin | Returns every person/group/everyone value currently stored for a given setting code, sorted — an admin diagnostic/audit view. | `OldUserSettingManager.LoadUserSettingReportForUserSet` | [CODE] |
| CW-M02-015 | Ribbon/menu button visibility feature-gating | Admin (config) | Dedicated settings (`SETTING_ButtonHide_*`, `SETTING_Show*Button`) turn whole feature areas (Workshops, Notetaking, Tests, Inventory, Tutoring, Accommodation Requests, Tasks, …) on/off per person/group. | `eSettingCode` (Buttons/Ribbon group) | [CODE] |
| CW-M02-016 | Field/control-level UI customization via settings | Admin (config) | Settings hold comma-separated control-id/screen-number/group-id lists used to hide, make read-only, or re-order fields and drop-lists elsewhere in the app. | `eSettingCode` (Users/Forms groups, e.g. `SETTING_HiddenCids`, `SETTING_OverrideVisibleCids`, `SETTING_GroupWithStudentForDropList`) | [CODE] |
| CW-M02-017 | REST API authorization built directly on an Old-setting boolean | System | `InventoryAdminHandler`/`InventoryCatalogAllowedHandler`/`InventoryCategoryAllowedHandler` call `IOldUserSettingManager.GetSettingValue_Bool` as part of the ASP.NET Core authorization decision, alongside (not through) the `IPermissionManager` model. | `Common.Web.Security/Authorization/Requirement/Inventory/InventoryAdminHandler.cs` | [CODE] |
| CW-M02-018 | System-wide config stored as "everyone" old-settings | System | Several `System`-group setting codes are institution-wide config, not per-user preferences: SMTP server/port/credentials, default DB/department name, ClockWork server URL, web base URL, data-sync toggles. Functionally overlaps with M22's `AppSetting`. | `eSettingCode` (System group, e.g. `SETTING_SMTP_SETTINGS`, `SETTING_WebBaseUrl`, `SETTING_DATABASE_NAME`) | [CODE] |
| CW-M02-019 | Misc system flag store | System | A tiny separate key/value store (`eMiscCode`/`misc` table) holds one-time migration-completion flags and a couple of config pointers (login method, pointer to LDAP settings blob, Exchange sync state). | `MiscCodeManager`, `QueryStorageMiscCode`, usages in `MembershipManager`, `AppointmentHolidayManager`, `ExchangeSyncAdministrationManager` | [CODE] |
| CW-M02-020 | Legacy bitmask "appointment schedule view" permission cache | Admin/Staff (desktop) | A third, independent permission mechanism in the legacy WinForms business layer: an in-memory `Dictionary<personId,intBitmask>` with `IsWhoAmIAllowed_allMatch/anyMatch` bitwise checks, fed by a static `App.GetPersonPermissionsForUser` call — unrelated to `UserPermissionEnum`. | `ClockWorkAPI/AppPermissionsManager.cs` | [CODE] |
| CW-M02-021 | Three parallel client-access modes | Desktop client / Web / (unidentified REST consumer) | Permissions and old-settings each have a WCF "through-server" client manager, a REST client manager, and are also reachable in-process by the web app — mirroring the app-wide 3-mode architecture documented in `00-assembly-map.md` §1.6. | `Common.ClientManager.Core/.../UserSettingsPermissions/*ClientManager.cs`, `Common.Rest.ClientManager.Core/UserSettingsPermissions/*RestClientManager.cs` | [CODE] |
| CW-M02-022 | Config-snapshot cloning of permission/setting tables | Admin (cross-instance config cloning, M21) | The config/data "Snapshot" export tool explicitly includes permissions, permission groups, settings and settings-groups among the tables it can clone from one ClockWork instance to another. | `Common.Public/.../Entities/Snapshot/OldSettingsAndPermissions/*` | [CODE] |
| CW-M02-023 | "Next-generation" UserSetting data model (unused) | — | A parallel `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` entity set exists with no DAO, no manager, no AutoMapper profile and no WCF exposure anywhere in the codebase. | absence confirmed by repo-wide search; see Open questions | [CODE] |

## Business rules
1. **Permission precedence is person > group > everyone.** If any person-level row exists for a permission code, group/everyone rows for that code are ignored entirely (not merged). `[CODE]` `PermissionManager.GetIsAllowedResult`, `GetPermissionScreenNums`
2. **Stored value polarity depends on the sign of the enum code.** For "deny-style" permission codes (negative values, e.g. `BookAppointments=-4`, `DeleteAppointments=-6`, `EditStudent=-8`) a stored `PermissionValue` of `0` means *allowed* and non-zero means *denied*. For "grant-style" codes (positive values, e.g. `ViewScreen`, `ModifyScreen`, `CreateScreen`, `UseAdminProgram`, `AddWorkshop`) a non-zero value means *allowed*. The DAO's insert/read helpers (`GetIsAllowedFromPermission`/`GetPermissionValueFromIsAllowed`) invert accordingly. `[CODE]` `PermissionDAO.cs`
3. **Default-allow vs. default-deny split by sign, when no row exists at all.** With zero matching rows at any level, negative (deny-style) codes default to **allowed**; positive (grant-style) codes — screens, admin sections, workshop/course management — default to **denied**. This means a brand-new permission added to the enum with a positive value is locked down for everyone until explicitly granted, while one added with a negative value is open for everyone until explicitly denied. `[CODE]` `PermissionManager.IsUserAllowed` (third branch: `IsAllowed = permissionCode < UserPermissionEnum.AddCustomLUCourses`)
4. **Admins bypass all non-screen, non-hidden permission checks** without a stored-row lookup. `[CODE]` `PermissionManager.LoadUserPermissionSet`
5. **Permission cache invalidation is asymmetric.** Updating a person's own permissions clears that person's cached permission set; updating a *group's* permissions does not proactively clear the cached permission sets of that group's members — they will only refresh after the 10-minute TTL expires. `[CODE]`/`[INFERRED]` `PermissionManager.UpdateJustUserOrGroupPermissions` (only removes cache when `PermissionType == Person`)
6. **Old-setting resolution order is person > ordered groups > "everyone" (`groupid = -1`).** Group settings are ordered by the group's `ordernum`. `[CODE]` `QueryStorageOldSetting.QS_LOAD_USER_SETTINGS` — **confirmed live** `[CODE: stored procedure dbo.LoadUserSettings]`: the proc's final `ORDER BY x.personid DESC, x.groupid DESC, x.ordernum` produces exactly this precedence (person-level rows carry a nonzero `personid` and sort first; among the remaining group/everyone rows, named groups — positive `groupid` — sort before the `-1` "everyone" row; ties broken by the group's `ordernum`).
7. **Old-setting resolution can be overridden at the database layer.** `LoadAllUserSettings` checks for a stored procedure literally named `LoadUserSettings` and calls it if present, otherwise falls back to the inline UNION query with equivalent logic. `[CODE]` `OldSettingDAO.LoadAllUserSettings` — **confirmed live**: `LoadUserSettings` exists in the production database (created 2013-09-09, unchanged since) and its body is a 3-way `UNION` over `settings`(person) / `peoplegroups`+`settingsgroups`(person's groups) / `settingsgroups WHERE groupid=-1`(everyone) — i.e. at this institution the override path is the one actually active, not merely a theoretical fallback-avoidance case. It was also the *only* object anywhere in the live database whose name matches a Permission/Setting/Misc pattern that wasn't already catalogued from the C# pass — confirming no other hidden M02 stored procedures/views/functions exist. `[CODE: stored procedure dbo.LoadUserSettings]`
8. **Only the owner or an admin may load another person's/group's settings.** Loading another person's settings, or a group's settings by a non-member, throws `PermissionDeniedException` unless the caller is an admin. `[CODE]` `OldUserSettingManager.LoadAllUserSettings/LoadPersonSettings/LoadGroupSettings`
9. **Writing an empty/zero personal setting deletes the row rather than storing it.** `SetUserPersonalSettingValue` treats `IntVal == 0 && (StringVal null/blank)` as "no override" and deletes instead of inserting/updating. `[CODE]` `OldSettingDAO.SetUserPersonalSettingValue`
10. **Any save that goes through `OldUserSettingManager.SaveSettings` invalidates a fixed set of 6 related caches** (`uAllowedAppointmentTypes`, `uUserSettings`, `uAllowedResourcePids`, `uAllowedRoomPids`, `uAllowedStaffPids`, `uAllowedStudentPids`), suggesting several other modules' "allowed X" lists are themselves derived from old-settings and treated as needing joint invalidation. **Corrected 2026-12-09:** not limited to group-/everyone-level changes as originally stated — `SaveSettings` is shared by `UpdateGroupSettings` (group/everyone) **and** `UpdateUserSettings` (a person-level bulk-settings save), so a person-level bulk save triggers the identical full clear; only the narrower single-value `SetUserPersonalSettingValue` path bypasses it. `[CODE]` `OldUserSettingManager.cacheKeys`
11. **At least one REST authorization decision is made directly from an Old-setting boolean, bypassing `IPermissionManager` entirely.** `InventoryAdminHandler` succeeds if the caller is an admin *or* `SETTING_Inventory_IsInventoryAdmin` is true for them — i.e. enforcement for this feature area lives in the settings system, not the permissions system. `[CODE]` `Common.Web.Security/.../InventoryAdminHandler.cs`
12. **The `misc` key/value store is single-row-per-code, not per-person.** It is used for global one-time migration flags and a couple of config pointers, never for per-user data. `[CODE]` `QueryStorageMiscCode`, `MiscCodeManager`
13. **The "next-generation" `UserSetting` model is fully inert.** No DAO, manager, mapper, or WCF contract references `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` anywhere in the 127 first-party folders; they cannot be read or written by any traced code path. `[CODE]` (absence confirmed by exhaustive grep)

## Data model

### Entities (live model)
| Entity | Field | Type | Meaning | Notes |
|---|---|---|---|---|
| `UserPermission` | PersonOrGroupId | int | person or group id the row applies to | sign/value of `-1` on group side = "everyone" |
| | PermissionType | `eUserPermissionType` | Person / Group / Everyone | |
| | Permission | `UserPermissionEnum` | which permission | |
| | PermissionValue | int | raw stored value | polarity depends on sign of `Permission` (Rule 2) |
| | OrderNum | int | group ordering for inheritance | |
| `UserPermissionSet` | PersonId | int | | |
| | PersonPermissions / GroupPermissions | `IList<UserPermission>` | split raw rows | used by legacy callers |
| `UserPermissionIsAllowed` | Permission (=Id) | `UserPermissionEnum` | | |
| | IsAllowed | bool | resolved result | |
| | PermissionType | `eUserPermissionType` | which level resolved the answer | |
| `UserPermissionIsAllowedSet` | PersonId | int | | cached as `"userPermissionsSet"` |
| | GeneralPermissionsAllowed | `IList<UserPermissionIsAllowed>` | all non-screen permissions, resolved | |
| | ScreenNumsAllowed{View,Modify,Create}Screen | `IList<int>` | resolved screen-number allow-lists | |
| `UserOrGroupJustPermission` | Id | int | row id (`permissionid`/`permissiongroupid`) | |
| | Permission | `UserPermissionEnum` | | |
| | IsAllowed | bool | | "just" = raw, unresolved, for editor UI |
| `UserOrGroupJustPermissionSet` | PermissionType, PersonOrGroupId | | target of the edit | |
| | GeneralPermissions | `IList<UserOrGroupJustPermission>` | | |
| | ScreenNumsAllowed{View,Modify,Create}Screen | `IList<int>` | | |
| `OldUserSetting` | SettingIdOrSettingGroupId (=Id) | int | row id (`settingid` or `settinggroupid`) | |
| | SettingCode | `eSettingCode` | which setting (~563 declared codes) | |
| | StringVal / IntVal | string / int | the stored value | |
| | SettingType | `eOldUserSettingType` | Person / Group / Everyone | |
| | PersonOrGroupId | int | | |
| | ModificationStatus | `eDataItemModificationStatus` (external, generic) | pending save/delete state for batched edits | |
| | OrderNum | int | group ordering | |
| `OldUserSettingReportForUserSet` | PersonId | int | | admin report root |
| `OldUserSettingReportForUser` | SettingCode | `eSettingCode` | | one per distinct code |
| `OldUserSettingReportForUserItem` | PersonOrGroupId, SettingType, IntVal, StringVal | | | one per contributing row |
| Misc value | key = `eMiscCode`, value = string | | single global row per code | table `misc` |

### Entities (dead scaffold — not wired to any manager/DAO/mapper)
`UserSetting` (LookupSetting, Value, UserComment), `LookupUserSetting` (Setting: `UserLookupSetting`, Group: `UserSettingGroup`, Name, SubGroup, Description, SemanticType, HasDefaultValue, IsHidden), `UserSettingGroup` (12 groups: APPOINTMENTS, MISCELLANEOUS, FORMS, BUTTONS, USERS, STUDENTS, PERSONALOPTIONS, ACCOMMODATIONS, SYSTEM, EXAMS, COURSES, USERINTERFACE, plus UNKNOWN), `LookupUserPermission` (empty stub class). `[CODE]`

### ER diagram

Confirmed against the live schema export. `[CODE: live schema export]` **Correction to the diagram previously
here:** person-scope and group/everyone-scope are not one unified table with a type discriminator — they are
**four separate physical tables** (`Permissions`/`PermissionsGroups`, `Settings`/`SettingsGroups`), each pair split
along the person/group axis. The abstract `PERSON_OR_GROUP` node has been replaced with the real tables below.

```mermaid
erDiagram
    PEOPLE ||--o{ PERMISSIONS : "personID (FK_Permissions_People)"
    GROUPS ||--o{ PERMISSIONSGROUPS : "groupID (FK_PermissionsGroups_Groups)"
    PEOPLE ||--o{ SETTINGS : "personID (FK_Settings_People)"
    GROUPS ||--o{ SETTINGSGROUPS : "groupID (FK_SettingsGroups_Groups)"

    PERMISSIONS {
        int PermissionID PK
        int personID FK
        int permissionCode "UserPermissionEnum"
        int permissionValue "polarity depends on sign of permissionCode -- Business rule 2"
    }
    PERMISSIONSGROUPS {
        int PermissionGroupID PK
        int groupID FK "-1 = synthetic 'everyone' row"
        int permissionCode
        int permissionValue
    }
    SETTINGS {
        int SettingID PK
        int personID FK
        int settingCode "eSettingCode, ~563 declared"
        int settingValue
        varchar settingStringValue
    }
    SETTINGSGROUPS {
        int SettingGroupID PK
        int groupID FK "-1 = synthetic 'everyone' row"
        int settingCode
        int settingValue
        varchar settingStringValue
    }
    MISC {
        int misccode PK "single global row per eMiscCode -- only 8 of 15 declared codes have a live row"
        varchar miscstring
    }
    MISCSAFE {
        varchar safekey PK "free-text, uppercased, no enum catalog"
        varchar safevalue
    }
```

**Footnotes** (`[CODE: live schema export]` unless noted):
- `MISC`/`MISCSAFE` are drawn standalone — neither has any FK to `People`/`Groups` (confirmed: no `FK_misc_*`/
  `FK_miscsafe_*` row exists in the live FK export), matching their documented "single global row per code" shape.
- `PermissionsGroups.groupID`/`SettingsGroups.groupID` carry a declared, enforced FK to `Groups.GroupID` — for the
  `-1` ("everyone") rows to satisfy that FK as declared (delete/update action `NO_ACTION`, not flagged as
  untrusted/disabled in the export), `Groups` would need an actual `GroupID = -1` row inserted via `IDENTITY INSERT`.
  Plausible given the FK is real, but not independently confirmed since row-level data wasn't exported — flagged in
  Open questions. `[INFERRED]`
- `websettings2` (M22-owned, not one of this module's own tables) was sanity-checked per the Phase 4 brief: **293**
  live rows, confirming the figure already on file; its override-value column (`settingstringvalue`) is SQL type
  `image` (binary LOB), not `varchar` — stored overrides are binary-encoded, not plain text, which the C#-only pass
  couldn't see.

### Live row counts (Phase 4 sanity check)

Requested by the Phase 4 brief: confirm `websettings2`'s 293-row figure and that `Settings`/`SettingsGroups`/`misc`/
`miscsafe` counts are consistent with the "4 real mechanisms, all actually live" finding. `[CODE: live schema export]`

| Table | Live rows | Note |
|---|---|---|
| `Settings` (person-scope OldUserSetting) | 3,534 | |
| `PermissionsGroups` (group-scope permission) | 638 | |
| `Permissions` (person-scope permission) | 1,056 | |
| `websettings2` (modern Setting catalog) | 293 | Matches the figure already on file. |
| `SettingsGroups` (group+everyone-scope OldUserSetting) | 88 | |
| `miscsafe` | 65 | |
| `misc` | 8 | Only 8 of the 15 declared `eMiscCode` values have a stored row — the rest are presumably never-set/default. |

All four mechanisms are confirmed live/populated, consistent with the existing finding — nothing here contradicts
it. **What is surprising**: the dramatic scope skew between the two OldUserSetting tables — `Settings` (person-level)
has **40x** the rows of `SettingsGroups` (group **and** "everyone" level combined, i.e. institution-wide config per
Business rule 18 is a small fraction of this table's 88 rows) — meaning in practice, almost all of this
institution's Old-setting customization is per-person, not per-group/global policy. `Permissions`/`PermissionsGroups`
are far less skewed (1,056 vs. 638), so person-vs-group usage is not uniformly lopsided across both mechanisms.

### Entity <-> table mapping

Entities from `01-domain-inventory.md`'s `UserSettingsPermissions`/`SettingsPermissionsGeneral` rows, against the
confirmed live tables. `[CODE: live schema export]`

| Entity (domain) | Live table(s) | Notes |
|---|---|---|
| `UserPermission` (person-scope) | `Permissions` | PK `PermissionID`; FK `personID` -> `People.PersonID` (`FK_Permissions_People`). |
| `UserPermission` (group/everyone-scope) | `PermissionsGroups` | PK `PermissionGroupID`; FK `groupID` -> `Groups.GroupID` (`FK_PermissionsGroups_Groups`); `-1` = everyone. |
| `OldUserSetting` (person-scope) | `Settings` | PK `SettingID`; FK `personID` -> `People.PersonID` (`FK_Settings_People`); 3,534 live rows. |
| `OldUserSetting` (group/everyone-scope) | `SettingsGroups` | PK `SettingGroupID`; FK `groupID` -> `Groups.GroupID` (`FK_SettingsGroups_Groups`); 88 live rows. |
| Misc value (`eMiscCode`) | `misc` | PK `misccode`; no FK (global, not person/group scoped); 8 live rows. |
| `MiscSafe` value | `miscsafe` | PK `safekey` (free text); no FK; 65 live rows. |
| `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` (dead scaffold) | None — confirmed no corresponding table was targeted by any procedure/view/function definition in the live DB either (only `LoadUserSettings` matched a Permission/Setting/Misc name search across the full live object list) | Reinforces the existing "fully inert" finding with DB-side evidence, not just C#-side absence. |
| `UserPermissionIsAllowed(Set)`, `UserOrGroupJustPermission(Set)`, `OldUserSettingReportForUser*` | Computed/resolved shapes, not stored — derived from `Permissions`/`PermissionsGroups`/`Settings`/`SettingsGroups` at query time | |

## Statuses and state machines
None of this module's enums represent a lifecycle with code-enforced transitions — they are classification/lookup enums. Full values below (clean-room: names only, no decompiled bodies).

- **`eUserPermissionType`** (3): `Person`, `Group`, `Everyone`
- **`eOldUserSettingType`** (4): `Unknown`, `PersonSetting`, `GroupSetting`, `EveryoneSetting`
- **`eSettingLevel`** (4, shared with M22's generic `Setting`/`AppSetting` via `Common.Public/.../Entities/Settings/Setting.cs`): `Basic`, `Medium`, `Advanced`, `TechnoProOnly`
- **`eMiscCode`** (15): `unknown`, `LoginMethod`=101, `LdapSettings`=1101, `CompletedAlternateTestBookingInitialization`=1130, `DefaultSessionChooserDtpNowAdjusted`=1135, `FixedTestBookingAccommodations`=1137, `CustomClient`=9991, `StartupScreen`=1155, `AccommodationExpiryPresetDates`=1256, `ActiveStudentsDefinitionCode`=1300, `FinishedConvertingOldRecurringScheduleToHolidays`=1310, `IsAppointmentSyncUniqueId2MappingFilled`=1333, `DatabaseEncryptionPasswordPrefix`, `UseEmbeddedClockWorkServerJobSystemInsteadOfWindowsTask`=1340, `PreBuiltByTechnoProReportIds`=1349
- **`eOldUserSettingGroup`** (14, with declared setting counts found in `eSettingCode`): `Unknown`(154, hidden), `Appointments`(57), `Forms`(55), `System`(48), `Users`(40), `Accommodations`(32), `Students`(29), `Exams`(25), `Buttons`/Ribbon(13), `AlternativeFormat`(13), `Courses`(8), `PersonalOptions`(7), `Misc`(5), `Inventory`(3)
- **`eOldUserSettingInputType`** (24 distinct, some obsolete numeric aliases): `unknown`, `numeric`, `text`, `truefalse`, `password`, `numberArray`, `stringArray`, `textBig`, `yesno`, `numberArray_screennum`, `numberArray_screennum_perapp`, `numberArray_groupids`, `numberArray_apptypeids`, `numeric_controlid`, `Colour`, `numberArray_controlids`, `accommodationExtraTimeType`, `SummaryManagementViews`, `numberArray_reportids`, `filename`, `numeric_reportid`, `numeric_screenNum`, `SslProtocol`, `smtpSettings`, `CutoffTime`, `custom`, `numberArray_catalogIds`, `ClockWork_Startup_Mode_XML`, `AlertTriggersListXml`, `FormApprovalOptionsXml`, `MultiDepartmentIntake`, `numberArray_onlineFormIds` — each carries a `WinFormsEditControlClass` string pointing at the missing `Common.UI.Admin.WinForms` assembly (see Open questions).
- **`eOldUserSettingStorageLocation`** (3): `Unknown`, `Int`, `String`
- **`eOldUserSettingVisibilityLevel`** (5) — **dead enum, zero references outside its own file**: `Unknown`, `Basic`, `Intermediate`, `Advanced`=4, `TechnoProOnly`=8
- **`UserPermissionEnum`** (73 values, corrected 2026-12-09 from "~52" — exact count via `[UserPermission(...)]` attribute count, not each individually re-listed below), grouped by `UserPermissionGroup`:
  - *USERSANDSTUDENTS*: `ViewOthersSchedlue`(-1), `SeeStudentList`(-2), `SeeStaffList`(-3), `AddStudent`(-7), `EditStudent`(-8), `SeeGroup`(-9, unused/hidden), `SeePerson`(-10, unused/hidden), `SendSocketMessages`(-11), `ImportFromKiosk`(-14), `EditStudentNameAndNumber`(-28), `DeleteStudent`, `ViewStaffInfo`, `UseTPEmailer`, `UseStudentFiles`(obsolete, hidden), `UseContacts`(hidden, unused), `DisableStudentAlerts`, `ViewOtherStaff_StudentsInMyAppsListing`, `ManuallyImportAndUpdateStudents`, `MergeTwoStudents`, `EditMailMergeTemplates`, `UseFileUploadsQueue`, `UseOnlineFormsQueue`, `UseSurveyQueue`(hidden)
  - *DISABILITY*: `AddCustomLUCourses`(1, obsolete), `UseNotetakingScannerSoftware`(-13), `DenyGenerateAccommodationLetters`(-16), `DenyAssignNotetakee`(-17), `DenyMarkDateLetterReturned`(-18), `ViewStudentsAltFormatInfo`(-29), `EditLookupCourse`(-31), `AddLookupCourse`(-32), `ViewCourses`, `ViewAccommodations`, `ViewNotetaking`, `ViewTutoring`(hidden), `AddCourseManually`(obsolete, hidden), `ManageCrossListedCourses`, `UseTestsScreen`, `ModifyAccommodationTemplates`
  - *APPOINTMENTS*: `BookAppointments`(-4), `ModifyAppointments`(-5), `DeleteAppointments`(-6), `CreateModifyAppWithNoAppType`(-15), `DenyChangeShowTimeAs`(-19), `BookMultipleAppointments`(-20), `DeletePOC`(-25), `DeleteAppointmentsIDidntCreate`(-26), `ModifyOwnAvailabilitySchedule`(-27), `ModifyAvailabilityGroups`, `ViewAppointmentModificationsHistory`
  - *EVENTSANDWORKSHOPS*: `ViewWorkshopGroupInWorkshopsScreen`(-12, semantic=Workshop), `AddWorkshop`, `DeleteWorkshop`
  - *MISC*: `UseReports`, `ChangeCurrentSessionChooserDefaultForEveryone`
  - *CLOCKWORKADMIN*: `UseAdminProgram`, `Admin_UsersResources`, `Admin_Appointments`, `Admin_Courses`, `Admin_Forms`, `Admin_Security`, `Admin_Misc`, `Admin_StudentWeb`, `Admin_ManageStudents`, `Admin_Diagnostic`, `Admin_SoftwareUpdates`, `Admin_Inventory`, `Admin_ClockWorkMainSettings`, `Admin_ToolsMenuItems`, `Admin_ManageRooms`
  - *FORMS* (`IsScreenViewModifyCreatePermissions = true`, semantic=Form): `ViewScreen`, `ModifyScreen`, `CreateScreen`
- **`UserPermissionGroup`** (7): `USERSANDSTUDENTS`, `DISABILITY`, `APPOINTMENTS`, `EVENTSANDWORKSHOPS`, `MISC`, `CLOCKWORKADMIN`, `FORMS`
- **`PermissionSemantic`** (3): `Unknown`, `Workshop`, `Form`

### `eSettingCode` (~563 declared values — size-managed listing)
Transcribing all 563 names was judged out of proportion for this document; the group/count breakdown above (from `eOldUserSettingGroup` tags) and the list below of **every code this decompile actually reads or writes somewhere** (not merely declared) are given as the thorough-but-practical record. The full declared list is in `Common.Public/TechnoPro/Common/Public/Entities/UserSettingsPermissions/OldUserSettings/eSettingCode.cs` for Phase 4 automated extraction. `[CODE]`

Actually-consumed codes (grouped by rough topic, ~90 total):
- **System / platform-wide config (overlaps M22 `AppSetting` — see Business rule 18 / Open questions):** `SETTING_ClockWorkServer_PreferredBindingType`, `SETTING_DATABASE_NAME`, `SETTING_Department_Description`, `SETTING_EmailControlID`, `SETTING_EmailControlIDSecondary`, `SETTING_EmailDefaultFromAddress`, `SETTING_EmailOutgoingSmtpPort`, `SETTING_EmailOutgoingSmtpServer`, `SETTING_EmailUseSSL`, `SETTING_EmailUserName`, `SETTING_EmailUserPassword`, `SETTING_OkToEmailControlID`, `SETTING_SMTP_SETTINGS`, `SETTING_UseClockWorkServer`, `SETTING_WebBaseUrl`, `SETTING_ClockWorkServerUrl`, `SETTING_DataSync_DropCourseEndDateBuffer`, `SETTING_DataSync_DisableFinalExamSync`, `SETTING_DataSync_BatchImportReportId`, `SETTING_DataSync_MoveDataIntoClockWorkReportid`, `SETTING_UseExecuteSqlInMainClockWorkSoftware`, `SETTING_Use_Restrictive_Default_Settings_and_Permissions`
- **Appointments:** `SETTING_Appointments_DisallowCreatingEditingDeletingCutoff`, `SETTING_PointOfContactAppointmentTypeGroupIds`, `SETTING_UsePointsOfContact`, `SETTING_VisibleAppTypeIds`
- **Accommodations:** `SETTING_Accommodations_CidsToHideFromCourseTabsOnly`, `SETTING_AssignedCounsellorCid`, `SETTING_CounsellorEmail_controlid`, `SETTING_CounsellorPhone_controlid`, `SETTING_CounsellorSignature_controlid`, `SETTING_CounsellorTitle_controlid`, `SETTING_BATCH_ACCOMMODATION_LETTERS_ENABLED`, `SETTING_BATCH_ACCOMMODATION_LETTERS_TIME_FRAMES`, `SETTING_UseAccommodationRequests`
- **Exams/Tests:** `SETTING_TestsExams_ExtendedInfoReportId`, `SETTING_TestsGridTemplateOverride`, `SETTING_Tests_DateFormat`, `SETTING_Tests_TimeFormat`, `SETTING_Tests_InstructorFormCidsToShowInMasterList`, `SETTING_Tests_OnlyShowLetterIssued`, `SETTING_Tests_RoomGroupsToShow`, `SETTING_UseOldTestScreen`
- **Alternative Format:** `SETTING_AlternateFormat_SchoolBookSearchProviderReportId`, `SETTING_AlternateFormat_UserDefinedEquivalentCoursesFunction`, `SETTING_AlternativeFormat_AlternateTextBookDynamicFormId`, `SETTING_AlternativeFormat_AudioFileDynamicFormId`, `SETTING_AlternativeFormat_CoursePackDynamicFormId`, `SETTING_AlternativeFormat_VideoFileDynamicFormId`
- **Courses:** `SETTING_CoursesDurationOverrideName`, `SETTING_CoursesTermOverrideName`, `SETTING_CoursesTimeOfDayOverrideName`, `SETTING_CoursesUseDuration`, `SETTING_CoursesUseTimeOfDay`
- **UI customization / user & group filters:** `SETTING_GroupWithGroupIdsForGroupsDropList`, `SETTING_GroupWithResourceForDropList`, `SETTING_GroupWithRoomForDropList`, `SETTING_GroupWithStaffForDropList`, `SETTING_GroupWithStudentForDropList`, `SETTING_GroupWithStudentForDropList_SQL`, `SETTING_HiddenCids`, `SETTING_OverrideVisibleCids`, `SETTING_ScreenNumsToHide`, `SETTING_StudentOption_UseAccessibleViewsOnWeb`, `SETTING_UseStudentMiddleNames`
- **Forms/queues:** `SETTING_FormApprovalOptions`, `SETTING_Intake_DisableAutoIntakeDataSync`, `SETTING_Intake_MultiDepartmentIntakeSettings`, `SETTING_OnlineForms_AllowedOnlineFormsInOnlineFormsQueue`, `SETTING_Survey_AllowedSurveysInOnlineSurveyQueue`, `SETTING_DragAndDropEmailsRTBDestinationControlId`, `SETTING_DocumentsControlId`, `SETTING_GenderControlId`
- **Buttons/ribbon toggles:** `SETTING_ButtonHide_NotifyStaff`, `SETTING_ButtonHide_Workshops` (plus ~11 more declared-but-not-grepped-as-consumed siblings in the same family: `SETTING_ButtonHide_{Accommodations,Courses,Files,IntakeQueue,Notetaking,Tests}`, `SETTING_Show{Inventory,ServiceProviders,Tutoring}Button(s)`, `SETTING_UseAccommodationRequests`, `SETTING_UseTasks`)
- **Inventory:** `SETTING_Inventory_AllowedCatalogIds`, `SETTING_Inventory_IsInventoryAdmin`
- **Medical/Rec-Centre scheduler:** `SETTING_MedicalScheduler_BirthDateControlId`, `SETTING_MedicalScheduler_Enabled`, `SETTING_MedicalScheduler_ImportantInformationCid`, `SETTING_MedicalScheduler_MedicareControlId`, `SETTING_MedicalScheduler_PhoneControlId`
- **Service providers:** `SETTING_ServiceProviders_EquivalentCourseMatchingNum`, `SETTING_ServiceProviders_ServiceTypeDescriptions`, `SETTING_ShowServiceProviders`
- **Misc/alerts/external-DB report pointers:** `SETTING_AlertsCode`, `SETTING_AlertsDisabled`, `SETTING_ReportNumberToRunForGettingGroupMembershipsForStudentsFromExternalDatabase`, `SETTING_ReportNumberToRunForImportingStudentCourses`, `SETTING_ReportNumberToRunForImportingStudentsFromExternalDatabase`, `SETTING_ReportNumberToRunForPreviewingStudentsFromExternalDatabase`

## Workflows

**Permission check with caching and admin bypass**
```mermaid
flowchart TD
    A[Caller: IsUserAllowed(pid, permission)] --> B{Cached UserPermissionIsAllowedSet<br/>for pid? (10 min TTL)}
    B -- yes --> Z[Return cached result]
    B -- no --> C{Is pid an admin?<br/>IPeopleGroupManager.IsAdmin}
    C -- yes --> D[Mark every non-hidden,<br/>non-screen permission = Allowed]
    C -- no --> E[Load raw rows:<br/>person ∪ person's groups ∪ everyone(groupid<=0)]
    E --> F{Any person-level row<br/>for this code?}
    F -- yes --> G[Use person-level rows only]
    F -- no --> H{Any group/everyone row?}
    H -- yes --> I[Use group/everyone rows]
    H -- no --> J[Default by sign of enum code:<br/>negative=allowed, positive=denied]
    D & G & I & J --> K[Cache UserPermissionIsAllowedSet, 10 min]
    K --> Z
```

**Old-setting resolution**
```mermaid
flowchart TD
    A[Caller: GetSettingValue_X(WhoAmI, settingCode)] --> B{Cached List&lt;OldUserSetting&gt;<br/>for WhoAmI? (30 min TTL)}
    B -- yes --> F[Pick first match in<br/>person > group(ordered) > everyone order]
    B -- no --> C{Stored proc 'LoadUserSettings'<br/>exists in DB?}
    C -- yes --> D[EXEC LoadUserSettings @pid]
    C -- no --> E[Inline UNION query:<br/>settings(person) ∪ settingsgroups(person's groups) ∪ settingsgroups(groupid=-1)]
    D & E --> G[Cache list, 30 min]
    G --> F
    F --> H{Match found?}
    H -- yes --> I[Return typed value]
    H -- no --> J[Return [OldUserSetting] attribute's declared default]
```

**Admin edits a person's permissions (desktop client only)**
```mermaid
sequenceDiagram
    participant Admin as Admin (WinForms desktop)
    participant Proxy as PermissionsClientBaseProxy (WCF)
    participant Svc as PermissionsServiceManager
    participant Mgr as PermissionManager
    participant DAO as PermissionDAO / permissions table

    Admin->>Proxy: LoadJustUserPermissions(pid)
    Proxy->>Svc: WCF call
    Svc->>Mgr: LoadJustUserPermissions(pid)
    Mgr->>DAO: SELECT raw rows for pid
    DAO-->>Admin: UserOrGroupJustPermissionSet (editable)
    Admin->>Admin: edits grants in UI
    Admin->>Proxy: UpdateJustUserOrGroupPermissions(set)
    Proxy->>Svc: WCF call
    Svc->>Mgr: UpdateJustUserOrGroupPermissions(set)
    Mgr->>DAO: BEGIN TRAN: DELETE all rows for pid; INSERT new rows
    DAO-->>Mgr: commit
    Mgr->>Mgr: clear cached "userPermissionsSet" for pid
```

## Notifications and documents
None found. No email, letter, or document template is triggered directly by a permission or setting change in this module. `[CODE]` (absence confirmed; several *other* modules read Old-settings to configure their own notifications/documents — see CW-M02-018/019 and cross-reference the owning module's notifications section).

## Permissions and settings
This module **is** the permissions/settings system for the rest of the application, so most of the substantive content is in Business rules and the Statuses/`eSettingCode` sections above. Two points specifically worth carrying into Phase 3:
- **`permissions-model.md`**: the authoritative enforcement path is `IPermissionManager.IsUserAllowed`/`IsUserAllowedTo{View,Modify,Create}Screen`, but it is **not** universally used — `Common.Web.Security`'s REST authorization handlers for Inventory read `IOldUserSettingManager` booleans directly (CW-M02-017), and the legacy WinForms layer has its own, third, bitmask-based mechanism (CW-M02-020) that is unrelated to either. A role × permission matrix needs to account for all three paths, not just `UserPermissionEnum`.
- **`settings-catalog.md`**: **the scope split between M02 (`UserSettingsPermissions`/`OldUserSetting`) and M22 (`Settings`/`AppSetting`) is structurally clean (separate files, namespaces, DAOs, managers — confirmed, no shared code) but not functionally clean.** A material subset of `eSettingCode`'s `System` group — SMTP transport, default DB/department name, ClockWork server URL, web base URL, data-sync toggles — is institution-wide configuration conceptually identical to what `AppSetting` is for, just stored as "everyone"-level rows in the Old-setting tables instead. **Recommendation for the rebuild:** treat "system-wide config" and "per-user/per-role preference" as one axis to collapse during redesign, regardless of which legacy table currently holds a given value.

## Integrations and jobs
- No job is scheduled *by* this module. `[CODE]`
- This module is read *by* several jobs/diagnostics owned elsewhere: `Common.Core.ClockWorkAudit`'s self-diagnostic handlers (`ControlIdsInSettings`, `DailyJob`, `DataSyncReports`, `Misc`, `PointOfContact`, `SelfRegButton`, `UsingClockWorkServer`) all resolve Old-settings to check configuration health (M21 territory). `[CODE]`
- `Common.Core.SpireDoc` (`MailMergingDocManager`, `AccommodationBatchLetterEmailsManager`) reads Old-settings to drive accommodation-letter mail-merge behaviour (M17 territory). `[CODE]`
- `Common.Core.Exchange.ExchangeSyncAdministrationManager` and `Common.Core.AppointmentsCalendar.AppointmentHolidayManager` each use one `eMiscCode` flag as a one-time "have I already migrated/initialized this" marker (M10/M05 territory). `[CODE]`
- `Common.Core.Membership.MembershipManager` reads `eMiscCode.LoginMethod`/`LdapSettings` to decide the authentication mode (M01/auth cross-cutting territory). `[CODE]`
- `ClockWorkServer.Core.Impl.ServerExecutingContext` (server bootstrap) resolves `IOldUserSettingManager` at startup. `[CODE]`/`[NEEDS-HUMAN]` exact settings read not traced in this pass.

## DB objects referenced
| Object | Type | Used by | Read/Write |
|---|---|---|---|
| `permissions` (live: `Permissions`) | table — PK `PermissionID`; FK `personID` -> `People.PersonID` (`FK_Permissions_People`); **1,056 live rows** | `PermissionDAO.LoadUserPermissions/LegacyLoadUserAndGroupPermissionTables/LoadJustUserPermissions/UpdateJustUserOrGroupPermissions` | R/W |
| `permissionsgroups` (live: `PermissionsGroups`) | table — PK `PermissionGroupID`; FK `groupID` -> `Groups.GroupID` (`FK_PermissionsGroups_Groups`); **638 live rows** | `PermissionDAO` (same methods, group side) | R/W |
| `settings` (live: `Settings`) | table — PK `SettingID`; FK `personID` -> `People.PersonID` (`FK_Settings_People`); **3,534 live rows** | `OldSettingDAO.LoadPersonSettings/LoadAllUserSettings/CreateOrUpdatePersonSettingValue/DeletePersonSettingValue/GetUserPersonalSettingValue/SetUserPersonalSettingValue` | R/W |
| `settingsgroups` (live: `SettingsGroups`) | table — PK `SettingGroupID`; FK `groupID` -> `Groups.GroupID` (`FK_SettingsGroups_Groups`); **88 live rows** | `OldSettingDAO.LoadGroupSettings/LoadAllUserSettings/CreateOrUpdateGroupSettingValue/DeleteGroupSettingValue` | R/W |
| `groups` (live: `Groups`) | table | `OldSettingDAO` (join, for group ordernum), `PermissionDAO.LegacyLoadUserAndGroupPermissionTables` | R (join only) |
| `peoplegroups` (live: `PeopleGroups`) | table | `PermissionDAO.LoadUserPermissions` (temp-table join), `OldSettingDAO.LoadAllUserSettings` (join) | R (join only) |
| `misc` | table — PK `misccode`, no FK; **8 live rows** (of 15 declared `eMiscCode` values) | `MiscCodeDAO.LoadMiscCodeValue/SaveMiscCodeValue` | R/W |
| `LoadUserSettings` | stored procedure (optional; existence-checked at runtime) — **confirmed to exist live**, created 2013-09-09, unchanged since; body is the 3-way person/group/everyone `UNION` described in Business rule 6/7 | `OldSettingDAO.LoadAllUserSettings(Async)` | R |

No other stored procedures, views, or functions were found for this module in the live database — a full scan of
`04-all-procedures-views-functions.csv` for any Permission/Setting/Misc-shaped name turned up only `LoadUserSettings`,
already known. All other access is inline parameterized SQL through `Databases.DatabaseLayer`. `[CODE: live schema export]`

## UI entry points
- **Desktop WinForms admin tool** — the only place `UserPermission`/`OldUserSetting` per-person/group/everyone grants are edited, reached via the WCF `IPermissions`/`IOldUserSetting` contracts and their generated proxies (`PermissionsClientBaseProxy`, `OldUserSettingClientBaseProxy`-equivalent). The `.exe` project itself is absent from this decompile (see `00-assembly-map.md` §1.1/§6); the per-input-type editor control class names (e.g. `CtrlOldSettingTrueFalse`, `CtrlOldSettingReportIdEditor`) point at a `Common.UI.Admin.WinForms` assembly that is likewise absent. Layout = `[NEEDS-HUMAN]`. `[CODE]`/`[NEEDS-HUMAN]`
- **`ClockWorkWeb/admin/settings/*`** (`admin_settings_Default`, `admin_settings_AppSettingsMaster`, `admin_settings_InstallCheck`, `admin_settings_report`, `admin_settings_update`) — all thin WebForms code-behind; by class name and the one piece of logic found (`admin_settings_AppSettingsMaster` calling `NavigatorClientManager`) these belong to M22's `AppSetting` system, not this module. **No web UI for per-user/group permission or Old-setting management was found.** Layout = `[NEEDS-HUMAN]`. `[CODE]`
- Everywhere else, this module is consumed invisibly (as a gate), not presented as a screen — e.g. the Inventory REST authorization handlers, button/field visibility elsewhere in the web app.

## Open questions `[NEEDS-HUMAN]`
1. Does the institution still use the WinForms desktop admin tool to manage permissions/old-settings, given the whole client project and the `Common.UI.Admin.WinForms` editor-control assembly are both absent from this decompile? If not, how are permissions/settings actually being changed today (direct DB edits? a tool not in scope?).
2. Is the `eSettingCode.System`-group / M22-`AppSetting` overlap (CW-M02-018) historical duplication that's safe to collapse in the rebuild, or are there cases where the same concept intentionally differs between the two (e.g. per-tenant override of a value that's otherwise global)?
3. Confirm whether `eOldUserSettingVisibilityLevel` and the "next-generation" `UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission` model were an abandoned in-flight rewrite (and if so, whether any design intent behind it — e.g. richer metadata via `SettingSemantic`/`SemanticType` — should inform the rebuild) or simply dead scaffolding safe to ignore entirely.
4. Confirm the exact settings read by `ServerExecutingContext` at server bootstrap (not fully traced in this pass) — likely `SETTING_UseClockWorkServer`/`SETTING_ClockWorkServer_PreferredBindingType` but not confirmed line-by-line.
5. Confirm with staff whether the legacy bitmask `AppPermissionsManager` (CW-M02-020) "view others' schedule" permission is still meaningfully in use alongside the negative-valued `UserPermissionEnum` schedule-related codes, or whether it's fully superseded.
6. ~~Row counts / last-modified dates for `permissions`, `permissionsgroups`, `settings`, `settingsgroups`, `misc`
   (Phase 4 DB export)~~ **Resolved** `[CODE: live schema export]`: `Settings`=3,534, `Permissions`=1,056,
   `PermissionsGroups`=638, `SettingsGroups`=88, `misc`=8 (of 15 declared codes). All four mechanisms are
   confirmed live and populated; the standout fact is that per-person Old-setting overrides (`Settings`) outnumber
   group+everyone-level ones (`SettingsGroups`) roughly 40:1 — see the "Live row counts" table above for detail.
7. **New** `[INFERRED]`+`[NEEDS-HUMAN]`: `PermissionsGroups.groupID`/`SettingsGroups.groupID` both carry a declared,
   seemingly-enforced FK to `Groups.GroupID`. For a `groupID = -1` ("everyone") row to satisfy that FK, `Groups`
   would need an actual row with `GroupID = -1` (requiring `IDENTITY INSERT`, since `GroupID` is an identity column).
   Row-level data wasn't exported, so this couldn't be directly confirmed — ask a DBA to check whether `Groups`
   contains a literal `-1` row, or whether the FK is in fact disabled/untrusted for these tables.

## Pain points and improvement ideas
- **Three independent, non-interoperating permission mechanisms** (`UserPermissionEnum` via `IPermissionManager`; ad hoc `OldUserSetting` boolean reads in REST authorization handlers; the legacy bitmask `AppPermissionsManager`) make "what can this user do" impossible to answer from one place today. A rebuild should converge on a single permission model. *(observation, [CODE])*
- **Sign-of-enum-value as implicit polarity** (Business rule 2/3) is a subtle, undocumented-in-code convention: adding a new permission with the "wrong" sign silently flips its default-allow/default-deny behaviour for every existing user with no explicit grant. *(observation, [CODE])*
- **Group-permission updates don't proactively invalidate member caches** (Business rule 5), so a permission revoked from a group can still appear "allowed" to already-cached users for up to 10 minutes. *(observation, [CODE])*
- **Broad, same-key cache invalidation on every group/everyone setting change** (Business rule 10) clears unrelated-looking cache entries (allowed appointment types, allowed room/staff/student person-id lists) together — a sign these lists were historically implemented as settings reads rather than first-class queries, and a candidate for a cleaner, narrower caching design in the rebuild. *(observation, [CODE])*
- **~563 declared setting codes in one flat enum**, mixing true per-user preferences, per-institution feature toggles, UI-control-id wiring, and system-wide infrastructure config (SMTP, DB name, server URLs) in a single undifferentiated list — a strong candidate for re-modelling into clearly separated categories (user preference / feature flag / UI layout / platform config) in the rebuild, rather than one `eSettingCode` enum with an `eOldUserSettingGroup` tag bolted on. *(observation, [CODE])*
- **A fully-built but entirely unused parallel data model** (`UserSetting`/`LookupUserSetting`/`UserSettingGroup`/`LookupUserPermission`) was left in the codebase with no cleanup — not itself a runtime risk, but a maintenance/clarity hazard for anyone reading the code cold (as this exercise found). *(observation, [CODE])*
