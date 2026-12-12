# M07: Workshops

Status: done | Sources: `ClockWorkServer.Contracts` (`IWorkshopDefinition`, `IWorkshopAppointment` +
`DTO/AppointmentsWorkshops` — all 38 files read/scanned), `ClockWorkServer.Common.Services.Impl`
(`WorkshopDefinitionServiceManager`, `WorkshopAppointmentServiceManager`), `Common.Core/TechnoPro/Common/Core/
AppointmentsWorkshops` (`WorkshopDefinitionManager`, `WorkshopAppointmentManager`), matching
`Common.ICore/ICore/AppointmentsWorkshops`, `Common.DAO/DAO/AppointmentsWorkshops` (interfaces),
`Common.DAO.Impl/Common/DAO/Impl/AppointmentsWorkshops` (`WorkshopDefinitionDAO`, two dead `QueryStorageWorkshop*`
constant classes) **and** `Common.DAO.Impl/Common/DAO/Impl/Appointments/WorkshopAppointmentDAO.cs` (the actual
workshop-appointment DAO — note it lives under the `Appointments` DAO folder, not `AppointmentsWorkshops`),
`Common.Public/TechnoPro/Common/Public/Entities/AppointmentsWorkshops` (all 4 entity files),
`Common.Core.Mappers/AppointmentsWorkshops`, `Common.ClientManager.Core`/`Common.ClientManager.ICore`/
`Common.Rest.ClientManager.Core` AppointmentsWorkshops proxy classes, `ClockWorkAPI/Workshops.cs` (WinForms
legacy helper), `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/workshop2/*` (all 13 code-behind files — the real
student-facing booking portal), `Common.Public/.../Entities/Settings/Setting.cs` and `.../UserSettingsPermissions/
OldUserSettings/eSettingCode.cs` and `.../UserSettingsPermissions/UserPermissionEnum.cs` (settings/permissions),
`Common.Public/.../Entities/Snapshot/AppointmentTypes/SnapshotWorkshop.cs` (M21 export shape, used to confirm
hidden DB columns). Cross-referenced but owned elsewhere: base appointment chassis, cancel/delete, recurring
series, calendar permissions (M05); `eAppointmentModifiedItemType.WorkshopInfo` audit flag (M21); appointment-type
permission scoping via `GetAllowedAppTypeIds` (M05/M02); `MyUpcomingAppointmentsControl` (M05).
Coverage: 19 of 19 WCF operations mapped across the 2 service contracts in scope (`IWorkshopDefinition` 8,
`IWorkshopAppointment` 11), plus the 3 `WorkshopAppointmentManager` methods with no WCF exposure
(`GetWorkshopGroups`, `UpdateWorkshopAppointmentMaxAttendees`, `IsAppointmentAWorkshop`), plus the entire
non-WCF student self-service surface in `ClockWorkWeb/user/workshop2`.

## Headline finding: this module is really two unconnected systems

Before the feature list: the single most important fact about this module, confirmed by reading every file in
scope, is that **the modern `Common.Core`/DAO/WCF stack and the actual student-facing booking website are two
separate code paths that do not call each other**, even though they read/write the same three database tables
(`Workshops`, `appointmentworkshops`, `attendees`). `[CODE]`

- **Path A — the modern stack** (`WorkshopDefinitionManager`/`WorkshopAppointmentManager` →
  `WorkshopDefinitionDAO`/`WorkshopAppointmentDAO` → `IWorkshopDefinition`/`IWorkshopAppointment` WCF contracts
  → `WorkshopDefinitionClientManager`/`WorkshopAppointmentClientManager`/their REST twins) has **zero callers
  inside `ClockWorkWeb`** (a repo-wide search for the client-manager class names outside their own project
  files found nothing). The only plausible consumer is the WinForms staff desktop client
  (`ClockWorkAPI`/`DynamicScreens`, via `Common.ClientManager.Core`), which is how staff presumably create
  workshop definitions and schedule sessions today. `[CODE]`/`[INFERRED]` (desktop screen itself not in this
  decompile — see Open questions).
- **Path B — the live student portal** (`ClockWorkWeb/user/workshop2/*.aspx.cs`) talks **directly to
  `Databases.DatabaseLayer` with hand-written SQL**, bypassing `WorkshopAppointmentManager`,
  `BaseAppointmentDAO`, `AppointmentAttendeeManager` and `AppointmentLogManager` entirely. A student "signing
  up" for a workshop is a raw `INSERT INTO attendees` statement run straight from the code-behind of
  `workshopbook.aspx`. `[CODE]` `user_workshop2_workshopbook.btn_submit_Click`

Every business rule below that talks about capacity, permissions or auditing should be read with this split in
mind: rules enforced in Path A (the manager layer) are **not** automatically enforced for a student using Path
B, and vice versa.

## Purpose

Workshops are group sessions (orientation sessions, study-skills workshops, etc.) that the accessibility office
runs for multiple students at once, as opposed to the one-on-one meetings the rest of the Appointments module
(M05) is built around. A **`WorkshopDefinition`** is a reusable template (title, description, default capacity,
fee, up to three facilitators, location, notes) tied to one appointment type; staff schedule one or more actual
calendar appointments against that template — each such appointment is a **`WorkshopAppointment`**, i.e. a
normal M05 appointment whose `AppType.IsWorkshop` is true and which is linked to a `WorkshopDefinition` row via
the `appointmentworkshops` table. Students "attend" a session simply by being added as an `Attendee` on that
shared appointment, the same `Attendee` entity every other appointment type uses — there is no separate
enrollment/registration entity. `[CODE]`

## Actors and roles

- **Staff (facilitator/admin)** — defines workshop templates, schedules sessions (single or recurring, the
  latter via M05's recurring-appointment engine), links/relinks a scheduled "workshop-type" appointment to a
  definition, cancels a session, removes a single attendee without cancelling the whole session, views
  rosters. Reachable today only through the WinForms desktop client surface (`ClockWorkAPI/Workshops.cs` is the
  one fragment of that surface present in this decompile — see Open questions). `[CODE]`/`[INFERRED]`
- **Student (self-service web portal, `user/workshop2`)** — browses published workshops with live seat counts,
  books a seat (adds themselves as an attendee), optionally fills in a per-booking dynamic form, receives a
  confirmation email, can self-register a brand-new ClockWork account if the institution allows it. `[CODE]`
- **Prospective/non-ClockWork student** — can create a minimal student account through the workshop portal's
  own registration wizard (`NewUser.aspx`) if `WORKSHOPS_allowNonClockWorkStudentsToRegister` is on, without
  going through the normal intake process (cross-ref M03). `[CODE]`
- **System** — no scheduled job specific to this module was found; the only "system" behaviour is the
  confirmation email sent synchronously from the booking postback. `[CODE]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M07-001 | Create a workshop definition | Staff (Path A) | Creates a `WorkshopDefinition` template: title, description, default max attendees, fee, up to 3 facilitators, location, notes — tied to one appointment type. | `[CODE]` `IWorkshopDefinition.CreateWorkshopDefinition`, `WorkshopDefinitionManager.CreateWorkshopDefinition`, `WorkshopDefinitionDAO.CreateWorkshopDefinition` | [CODE] |
| CW-M07-002 | Update a workshop definition | Staff | Full update of the same fields. | `[CODE]` `IWorkshopDefinition.UpdateWorkshopDefinition` | [CODE] |
| CW-M07-003 | Delete a workshop definition | Staff | Soft-deletes (`isactive=0`) if any scheduled session (`appointmentworkshops` row) already references it; hard-deletes the `Workshops` row only if it was never scheduled. | `[CODE]` `IWorkshopDefinition.DeleteWorkshopDefinition`, `WorkshopDefinitionDAO.DeleteWorkshopDefinition` | [CODE] |
| CW-M07-004 | Load one workshop definition by id | Staff | | `[CODE]` `IWorkshopDefinition.LoadWorkshopDefinitionById` | [CODE] |
| CW-M07-005 | List all workshop definitions visible to the caller | Staff | Returns an empty list outright if the caller has the "Hide Workshops / Events" old-user-setting on; otherwise filtered to appointment types the caller is allowed to see (M05/M02's `GetAllowedAppTypeIds`). | `[CODE]` `IWorkshopDefinition.LoadWorkshopDefinitions`, `WorkshopDefinitionManager.LoadWorkshopDefinitions`, setting `SETTING_ButtonHide_Workshops` | [CODE] |
| CW-M07-006 | List workshop definitions under one appointment type | Staff | | `[CODE]` `IWorkshopDefinition.LoadWorkshopDefinitionsByAppType` | [CODE] |
| CW-M07-007 | List appointment types flagged as workshop types | Staff/Admin | Returns every `AppType` with `IsWorkshop=true`, used to populate "which appointment type is this workshop under" pickers. | `[CODE]` `IWorkshopDefinition.LoadAllWorkshopAppTypes`, `WorkshopDefinitionManager.LoadAllWorkshopAppTypes` | [CODE] |
| CW-M07-008 | Build a tree of workshop appointment types → their definitions | Staff | Returns a `Forest<WorkshopDefinitionOrAppType>` (appointment-type nodes, each with its definitions as children, alphabetized), for a grouped tree-view UI. Also empty if "Hide Workshops" is set. | `[CODE]` `IWorkshopDefinition.LoadAppTypesWithWorkshopDefinitions`, `WorkshopDefinitionManager.LoadAppTypesWithWorkshopDefinitions` | [CODE] |
| CW-M07-009 | Create a scheduled workshop session | Staff (Path A) | Creates the underlying M05 appointment (`BaseAppointmentDAO.CreateBaseExtendedAppointment`) then links it to a workshop definition and stamps an (optional) per-instance max-attendee override in `appointmentworkshops`. | `[CODE]` `IWorkshopAppointment.CreateWorkshopAppointment`, `WorkshopAppointmentManager.CreateWorkshopAppointment`, `WorkshopAppointmentDAO.CreateWorkshopAppointment/UpdateWorkshopAppointmentInfo` | [CODE] |
| CW-M07-010 | Update a scheduled workshop session | Staff | Full update of the appointment plus its workshop link/icons/per-instance max-attendees. | `[CODE]` `IWorkshopAppointment.UpdateWorkshopAppointment` | [CODE] |
| CW-M07-011 | Load one workshop session by appointment id | Staff | Returns null if the session's appointment type isn't in the caller's allowed-type list (same scoping as CW-M07-005). | `[CODE]` `IWorkshopAppointment.LoadWorkshopAppointment`, `WorkshopAppointmentDAO.LoadWorkshopAppointmentById` | [CODE] |
| CW-M07-012 | Delete a scheduled workshop session | Staff | Delegates to the generic M05 cascading hard delete (memo, icons, attendees, cancel info, etc. all removed in one call). | `[CODE]` `IWorkshopAppointment.DeleteWorkshopAppointment`, `BaseAppointmentManager.DeleteAppointment` | [CODE] |
| CW-M07-013 | List sessions scheduled under one workshop definition, by date range | Staff | | `[CODE]` `IWorkshopAppointment.LoadWorkshopAppointmentsByWorkshopId` | [CODE] |
| CW-M07-014 | List "orphan" workshop-type appointments not yet linked to a definition | Staff | Supports a clean-up workflow: find workshop-type appointments that were booked (e.g. by mistake, or before a definition existed) but never attached to a `WorkshopDefinition`, then link them (CW-M07-017). Results pass through M05's standard permission redaction. | `[CODE]` `IWorkshopAppointment.LoadWorkshopAppointmentsWithNoWorkshopId`, `WorkshopAppointmentManager.LoadWorkshopAppointmentsWithNoWorkshopId`, `BaseAppointmentManager.HideAppointmentInfoBasedOnPermissions` | [CODE] |
| CW-M07-015 | Cancel a workshop session | Staff | Sets `IsCancelled`/`AppCancelInfo` on the session appointment — identical semantics to cancelling any M05 appointment; cancels the whole session for every attendee at once (contrast with CW-M07-016). | `[CODE]` `IWorkshopAppointment.CancelWorkshopAppointment`, `AppointmentManager.CancelAppointment` | [CODE] |
| CW-M07-016 | Remove one attendee from a workshop session without cancelling it | Staff | `AppointmentManager.CancelAttendeeAppointment` special-cases any appointment where `IsAppointmentAWorkshop()` is true: instead of cancelling the shared appointment, it deletes just that one `Attendee` row, leaving the session and every other attendee untouched — the opposite of CW-M07-015. For a non-workshop appointment the same call falls through to a normal cancel. | `[CODE]` `AppointmentManager.CancelAttendeeAppointment`, `WorkshopAppointmentManager.IsAppointmentAWorkshop` (documented fully under M05 CW-M05-005; cross-referenced here as the workshop-specific branch) | [CODE] |
| CW-M07-017 | Un-cancel a workshop session | Staff | | `[CODE]` `IWorkshopAppointment.UncancelWorkshopAppointment` | [CODE] |
| CW-M07-018 | Re-link / move a session between workshop definitions | Staff | `UpdateAppointmentWorkshopId`: deletes the `appointmentworkshops` row if the new id is < 1, otherwise upserts it. Used both to attach an orphan appointment (CW-M07-014) and to move an existing session to a different definition. | `[CODE]` `IWorkshopAppointment.UpdateAppointmentWorkshopId`, `WorkshopAppointmentDAO.UpdateAppointmentWorkshopId` | [CODE] |
| CW-M07-019 | Override the max-attendee count for one scheduled session | Staff/System (recurring propagation) | Upserts `appointmentworkshops.maxattendees` for a single appointment id; if no link row exists yet it looks up the row's recurring "primary" appointment and copies *its* workshop id across — a defensive fallback for a not-yet-linked recurring instance. Also invoked by M05's `RecurringAppointmentManager.UpdateRecurringWorkshopAppointmentInstances` (CW-M05-043) to fan a capacity change out to every instance in a recurring series. | `[CODE]` `WorkshopAppointmentManager.UpdateWorkshopAppointmentMaxAttendees`, `WorkshopAppointmentDAO.UpdateWorkshopAppointmentMaxAttendees` (not exposed on its own WCF operation — reached only via `IRecurringAppointment` today) | [CODE] |
| CW-M07-020 | Update narrow parts (date/time, recurring group) of a workshop session | Staff | Delegates straight to M05's generic `BaseAppointmentManager.UpdateAppointmentParts`; not workshop-specific logic, just exposed on the same WCF contract for client convenience. | `[CODE]` `IWorkshopAppointment.UpdateWorkshopAppointmentParts` | [CODE] |
| CW-M07-021 | Insert/update a workshop session's memo | Staff | Delegates to M05's generic `BaseAppointmentManager.InsertOrUpdateAppointmentMemo`. | `[CODE]` `IWorkshopAppointment.InsertOrUpdateAppointmentMemo` | [CODE] |
| CW-M07-022 | List appointment types usable as "workshop groups" | Staff/Admin | `GetWorkshopGroups`: every `AppType` with `IsWorkshop=true` — functionally identical to CW-M07-007 but living on the appointment-manager rather than the definition-manager, and not exposed on any WCF contract found. | `[CODE]` `WorkshopAppointmentManager.GetWorkshopGroups` (internal-only) | [CODE] |
| CW-M07-023 | Browse published workshops with live seat counts (Path B) | Student | `workshops.aspx`: lists only the workshops named in the `WORKSHOPS_PublishedWorkshops` reference-array setting, computing `AvailableSpots = maxattendees − COUNT(non-cancelled attendees)` per session via raw SQL, hiding the "Book" button once spots reach zero (a render-time UI hint only — see Pain points), and hiding any session whose start time is already past the configured booking cutoff (`WORKSHOPS_CutoffTimeForStudentToBookWorkshop`, default effectively "disabled" unless explicitly turned on). | `[CODE]` `user_workshop2_workshops.RadGrid1_NeedDataSource` | [CODE] |
| CW-M07-024 | Book a workshop seat (Path B) | Student | `workshopbook.aspx`: on submit, runs a raw `INSERT INTO attendees ... WHERE NOT EXISTS(...)` (idempotent — won't double-book the same student twice) directly against the database, completely bypassing `WorkshopAppointmentManager`/`AppointmentAttendeeManager`/`AppointmentLogManager`; optionally captures a per-booking dynamic form (`WORKSHOPS_BookFormNumber`); sends the `WORKSHOPS_StudentEmailConfirmation` mail-merge email; redirects to "my upcoming appointments." **No server-side capacity re-check at submit time** — see Business rule 4. | `[CODE]` `user_workshop2_workshopbook.btn_submit_Click` | [CODE] |
| CW-M07-025 | Self-register a new (non-ClockWork) student account (Path B) | Prospective student | `NewUser.aspx`: gated by `WORKSHOPS_allowNonClockWorkStudentsToRegister`; pulls name/email/student number from an existing SIS preview record if available, creates the account via `ClockWorkController.Student.CreateUser`, captures a confidentiality-agreement checkbox and a registration dynamic form (reusing several `APPOINTMENTBOOKING_*` settings borrowed from M05 — see Business rule 7), sends a registration confirmation email, then logs the new session out so the student can log back in as themself. | `[CODE]` `user_workshop2_Newuser.btn_submit_click` | [CODE] |
| CW-M07-026 | View upcoming workshop bookings | Student | Reuses the shared `MyUpcomingAppointmentsControl` (M05) inside the workshop portal's own master page/menu context. | `[CODE]` `user_workshop2_MyUpcomingAppts` | [CODE] |
| CW-M07-027 | Submit a general comment/question | Student | Reuses the shared `user_SubmitComment` control (also used by the Notetaking portal — note its page-enum tag is `NotetakingStudents_SubmitComment` even inside the workshop area, a copy-paste leftover). | `[CODE]` `user_workshop2_SubmitComment` | [CODE] |
| CW-M07-028 | Facilitator attendance screen, apply screen, post-booking survey screen | Staff (facilitator) / Student | `workshopattendance.aspx` (mark no-shows, see attendee email list), `workshopapply.aspx` and `workshoppost.aspx` (dynamic-form-driven "apply to attend" / "post-session follow-up" flows) all exist in code with real queries and controls — but **every one of them is unreachable**: each page's `Page_Load` unconditionally calls `Response.Redirect("workshops.aspx", true)` as its very first statement, before any of the rest of the method runs. Dead/broken in the current build. | `[CODE]` `user_workshop2_workshopattendance.Page_Load`, `user_workshop2_workshopapply.Page_Load`, `user_workshop2_workshoppost.Page_Load` | [CODE] |

## Business rules

1. **A workshop definition is a reusable template; a workshop appointment is one scheduled, bookable instance
   of it.** Many `WorkshopAppointment` rows (`appointmentworkshops.appointmentid`) can point at the same
   `WorkshopDefinition` (`appointmentworkshops.workshopid`) — this is exactly the template/instance
   relationship the task brief asked about confirming. A recurring series of sessions (e.g. "every Tuesday")
   is just M05's ordinary recurring-appointment group applied to workshop-type appointments; CW-M05-043
   propagates a capacity change to every instance in the series. `[CODE]`
2. **Capacity defaults from the definition but can be overridden per session.** `WorkshopDefinition.
   MaxAttendeeDefaultCount` (`Workshops.maxattendees`) is the template default; each scheduled session can carry
   its own override in `appointmentworkshops.maxattendees`, and every read path that needs an effective capacity
   uses `COALESCE(appointmentworkshops.maxattendees, Workshops.maxattendees)`. `[CODE]`
3. **Attendance is an ordinary `Attendee` row — there is no dedicated enrollment/registration entity.** A
   student "signing up" and a staff member "booking someone into" a session are the same operation: add a row
   to `attendees` for that appointment. Capacity is therefore only ever a *count* of attendee rows, not a
   constraint enforced by a foreign key, trigger, or application-layer guard. `[CODE]`
4. **Capacity is never enforced server-side at booking time, in either path.** Neither `WorkshopAppointmentDAO`
   nor `AppointmentAttendeeManager` (the generic M05 attendee-add path) checks the attendee count against
   `MaxAttendeeCount`/`MaxAttendeeDefaultCount` before inserting. The only place "available spots" is computed
   is the read-only listing query in `workshops.aspx`, which only hides the Book button in that page's own
   render — it does not stop `workshopbook.aspx`'s own `btn_submit_Click` from inserting an attendee row even
   if the session is already full (e.g. two students submitting concurrently, or a student navigating straight
   to the booking URL). This is a genuine race condition / missing validation, not a deliberate soft limit.
   `[CODE]`
5. **There is no *workshop-specific* waitlist feature despite schema support for one — and the one general
   waitlist mechanism that does exist elsewhere in the app is never used by this module either.** The
   `Workshops` table has an `availableForOnlineBooking` bit and a `waitingListMaxUsers` int column — confirmed
   present because they are selected by every `WorkshopDefinitionDAO`/`WorkshopAppointmentDAO` SQL query *and*
   because the M21 export shape `SnapshotWorkshop` exposes them as `AvailableForOnlineBooking`/
   `WaitingListMaxUsers` — but neither column is ever mapped onto the live `WorkshopDefinition`/
   `WorkshopAppointment` C# entities, and no code anywhere reads or writes them outside the raw
   `SELECT *`-style queries and the snapshot/export path. The "online booking" toggle and waitlist capacity are
   therefore dead at the application layer: every workshop is effectively always available for online booking
   (gated only by the `WORKSHOPS_PublishedWorkshops` setting instead) and no student is ever placed on a
   waitlist when a workshop session fills up through the live student portal (`user/workshop2`, Path B).
   **Phase 4 cross-check against M05:** a real, generic, apptype-agnostic appointment waitlist mechanism
   *does* exist in this codebase (`dbo.waitinglist`, gated by setting `APPOINTMENTBOOKING_useWaitingList` —
   fully documented in M05's Business rule 13/CW-M05-051..053) — but it belongs entirely to M05's self-service
   channel-booking surface, not this module's workshop portal: a repo-wide grep confirms nothing under
   `ClockWorkWeb/user/workshop2/*` references `waitinglist`/`WaitingList` in any form. Even if that general
   mechanism were turned on, it would not help a workshop booked through Path B hit capacity — it is wired only
   to the separate M05 booking flow. (It is moot in practice either way: M05's Phase 4 pass found `waitinglist`
   at 0 rows live, so no waitlist of any kind is currently in use anywhere in this application.) `[CODE]`
6. **Cancelling the whole session vs. removing one attendee are deliberately different operations.**
   `CancelWorkshopAppointment` cancels the shared appointment for everyone; `CancelAttendeeAppointment`
   (reached through the generic M05 `IAppointment` contract, not a workshop-specific operation) detects
   `IsAppointmentAWorkshop()` and instead deletes just the one `Attendee` row, so one student dropping out
   never affects the rest of the roster. `[CODE]`
7. **The self-registration flow for brand-new students is split across two settings namespaces.** The "allow
   non-ClockWork students to register" gate is checked as `WORKSHOPS_allowNonClockWorkStudentsToRegister` in
   `workshopbook.aspx`, `Newuser.aspx` and `workshopapply.aspx`, but as the *unrelated* M05 setting
   `APPOINTMENTBOOKING_allowNonClockWorkStudentsToRegister` in `workshopattendance.aspx`, `workshoppost.aspx`
   **and the live `MyUpcomingAppts.aspx`**. An administrator who enables one setting but not the other gets
   inconsistent self-registration behaviour across pages of the same feature. Likely a copy-paste artifact from
   M05's own student-booking registration flow (the dynamic-form screen number, confidentiality-agreement text,
   "I agree" table, and registration email template settings used by `NewUser.aspx` are all literally the
   `APPOINTMENTBOOKING_*` settings owned by M05, not workshop-specific ones — only the screen-number setting
   `WORKSHOPS_registrationScreenNum` is workshop-owned). `[CODE]`
8. **A workshop definition can have at most 3 facilitators**, because they are stored as three fixed
   `personID`/`personID2`/`personID3` columns on `Workshops` rather than a normalized join table —
   `WorkshopDefinition.Facilitators` is a `List<PersonBase>` in the object model but is hard-capped at index
   0–2 by every DAO read/write method. `[CODE]`
9. **Deleting a workshop definition is soft if it has ever been scheduled, hard otherwise.**
   `DeleteWorkshopDefinition` checks `appointmentworkshops` for any row referencing the definition; if found it
   sets `Workshops.isactive=0` (preserving history for sessions already run) instead of deleting the row.
   `[CODE]`
10. **Workshop definitions/types are visibility-scoped the same way ordinary appointment types are.** Both
    `LoadWorkshopDefinitions` and `LoadAppTypesWithWorkshopDefinitions` filter through M05's
    `AppointmentTypeManager.GetAllowedAppTypeIds` (cross-ref M05 Business rule 10 — group id `10` can query on
    behalf of someone else) and both short-circuit to an empty result if the caller has the per-user "Hide
    Workshops / Events" setting on. Neither `Create`/`Update`/`DeleteWorkshopDefinition` nor
    `Create`/`Update`/`DeleteWorkshopAppointment` perform any comparable permission check in the traced manager
    code, even though dedicated `AddWorkshop`/`DeleteWorkshop` permission-catalog entries exist
    (`UserPermissionEnum`, cross-ref M02) — enforcement of those two permissions, if it happens at all, must
    live in a UI layer not present in this decompile (see Open questions). `[CODE]`
11. **The entire module can be switched off at three independent levels**: per-staff-user (old setting
    `SETTING_ButtonHide_Workshops`, hides the button/menu only), per-installation feature toggle
    (`Setting.MODULES_ENABLED_Workshops`, checked by the `Workshop2` web master page — redirects to a generic
    "not allowed" page if off), and per-installation license (`LicensingClientWebClientManager.
    CheckIsModuleLicensed(Group.WORKSHOPS)`, also in the master page). `[CODE]`
12. **A student booking via the portal is never recorded in the M21 appointment change-audit log.** Every other
    attendee-add path in the system that mutates appointment data funnels through `BaseAppointmentManager`/
    `AppointmentLogManager`, which pre- and post-logs the change (cross-ref M05). The raw-SQL `INSERT INTO
    attendees` in `workshopbook.aspx` does not, so self-service workshop signups are invisible to that audit
    trail. `[CODE]`
13. **Heavy real-world usage confirmed, but concentrated in very few templates.** `[CODE]` The Phase 4 DB
    export's row counts: `Workshops` (templates) = **2 rows**, `appointmentworkshops` (scheduled-session links)
    = **28,158 rows**, `archive_appointmentWorkshops` (deleted sessions) = **2,410 rows**. This resolves Open
    question 2 at the "is this feature used at all" level unambiguously — the module has seen heavy,
    sustained real-world use — while confirming Business rule 1's template/instance model in the most extreme
    form possible: effectively just one or two workshop templates have been scheduled and re-scheduled (very
    likely via M05's recurring-appointment engine, CW-M05-043) thousands of times over the institution's
    history. Row counts alone cannot distinguish how many of the 28,158 links were created via Path A (the
    `Common.Core` manager stack) vs. Path B (the raw-SQL student portal) — see Open question 1/2 for that
    narrower, still-open question.
14. **Two more schema-only, fully dead features found alongside the already-documented waitlist columns.**
    `[CODE]` `WorkshopFeesPaid` (`WorkshopID`, `AppointmentID`, `personID`, `amountPaid`, `datePaid`,
    `whoCollected`, `howPaid`) is a complete fee-payment-tracking table — confirmed **0 rows** live — that
    directly answers Open question 5: fee collection was *built for* at the schema level but has never
    actually been used to record a payment. It is not entirely invisible to the C# layer, though: M05's
    generic `AppointmentDAO` appointment-id-renumbering utility (used by `RecoverDeletedAppointment`,
    cross-ref M05) lists `WorkshopFeesPaid` among the tables it knows to keep in sync by `appointmentid` — so
    the application is schema-aware of it even though nothing populates it. Separately, `Workshops_purpose`/
    `Workshops_target` (plus their `_lookup` tables) are small many-to-many junction tables that would tag a
    workshop definition with a "purpose" and "target audience" category — confirmed **0 rows** in all four
    tables, **and, unlike `WorkshopFeesPaid`, zero references anywhere in the traced C# source at all** (not
    even a generic utility list) — these look like an even earlier-abandoned idea than the waitlist/fee
    columns, never wired to any manager, DAO, or maintenance routine.

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **WorkshopDefinition** (table `Workshops`) | WorkshopId | int (PK, aliases `Id`) | Identity | required | |
| | AppTypeParent | AppType | Parent appointment type (cross-ref M05) | required | |
| | WorkshopTitle / WorkshopDescription | string | Display text | optional | |
| | MaxAttendeeDefaultCount | int | Default capacity for new sessions | optional | 0 = unlimited in practice (never enforced anyway) |
| | Fee | double | Workshop fee | optional | no billing/invoicing integration found (cross-ref M23 Invoicing — not connected) |
| | Facilitators | List\<PersonBase\> | Up to 3 facilitating staff | optional | hard-capped at 3, see Business rule 8 |
| | WorkshopLocation | string | Free-text location | optional | |
| | WorkshopNotes | string | Free-text notes | optional | |
| | *(DB-only, not mapped)* AvailableForOnlineBooking | bool | `Workshops.availableForOnlineBooking` | n/a | dead at the application layer, see Business rule 5 |
| | *(DB-only, not mapped)* WaitingListMaxUsers | int | `Workshops.waitingListMaxUsers` | n/a | dead at the application layer, see Business rule 5 |
| | *(DB-only)* IsActive | bool | Soft-delete flag | n/a | see Business rule 9 |
| **WorkshopAppointment** (extends M05 `BaseExtendedAppointment`; table `apps`/`appointments` + link table `appointmentworkshops`) | *(inherited)* AppointmentId, StartDateTime, EndDateTime, Attendees, IsCancelled, etc. | — | Full M05 appointment chassis | — | not re-documented here |
| | Icons | IList\<AppointmentIcon\> | Visual badges (cross-ref M05) | optional | |
| | MaxAttendeeCount | int | Effective capacity for this one session | optional | `appointmentworkshops.maxattendees`, falls back to the definition default — see Business rule 2 |
| | WorkshopDefinition | WorkshopDefinition | The template this session belongs to | optional | null for an "orphan" session (CW-M07-014) |
| **AppointmentWorkshopInfo** (lightweight summary embedded on the plain M05 `AppointmentsCalendar.Appointment.WorkshopInfo`) | WorkshopId | int | | optional | populated whenever a calendar appointment's type `IsWorkshop` | 
| | WorkshopTitle | string | | optional | |
| | MaxAttendeeCount | int | | optional | same per-session override concept as above, written straight from the generic M05 calendar save path (`AppointmentDAO`) as well as from `WorkshopAppointmentDAO` |
| **WorkshopDefinitionOrAppType** (transient tree-node shape, not persisted) | AppType | AppType | Set when the node represents an appointment-type grouping header | optional | mutually exclusive with the next field |
| | WorkshopDefinition | WorkshopDefinition | Set when the node represents a leaf definition | optional | assembled into a `Forest<WorkshopDefinitionOrAppType>` by `WorkshopDefinitionManager.ToForest` |

```mermaid
erDiagram
    WORKSHOP_DEFINITION {
        int WorkshopID PK
        int AppTypeID FK "default -1"
        string workshopTitle
        string workshopDescription
        int MaxAttendees "default 1"
        float WorkshopFee
        int personID "facilitator 1, default -1"
        int personID2 "facilitator 2, default -1"
        int personID3 "facilitator 3, default -1"
        bit availableForOnlineBooking "dead at app layer, Business rule 5"
        int waitingListMaxUsers "dead at app layer, Business rule 5"
        bit IsActive
    }
    WORKSHOP_APPOINTMENT_LINK {
        int AppWorkshopID PK
        int AppointmentID FK
        int WorkshopID FK
        bit PublishOnline "not previously documented, see new Business rule 13"
        datetime PublishStartRegDateTime "nullable, not previously documented"
        string location
        int maxattendees "per-session override, Business rule 2"
    }
    APP_TYPE ||--o{ WORKSHOP_DEFINITION : "AppTypeID [CODE: FK not found — app-layer convention only] (one appt type can have many templates)"
    WORKSHOP_DEFINITION ||--o{ WORKSHOP_APPOINTMENT_LINK : "WorkshopID [CODE: FK_AppointmentWorkshops_Workshops] (template -> instances)"
    WORKSHOP_DEFINITION }o--o{ PERSON_BASE : "up to 3 facilitators (personID/2/3 columns, no FK constraint)"
    WORKSHOP_APPOINTMENT ||--|| BASE_EXTENDED_APPOINTMENT : "extends (M05 chassis, table dbo.appointments)"
    WORKSHOP_APPOINTMENT ||--|| WORKSHOP_APPOINTMENT_LINK : "AppointmentID [CODE: FK_AppointmentWorkshops_Appointments]"
    WORKSHOP_APPOINTMENT ||--o{ ATTENDEE : "attendees = roster / enrollment (no separate entity, table dbo.attendees)"
    WORKSHOP_APPOINTMENT ||--o| APPOINTMENT_WORKSHOP_INFO : "lightweight summary on the plain calendar Appointment"
    WORKSHOP_DEFINITION_OR_APP_TYPE }o--|| APP_TYPE : "tree header node"
    WORKSHOP_DEFINITION_OR_APP_TYPE }o--|| WORKSHOP_DEFINITION : "tree leaf node"
    WORKSHOP_PURPOSE_LOOKUP {
        int Workshops_purpose_lookupID PK
        string title
    }
    WORKSHOP_TARGET_LOOKUP {
        int Workshops_target_lookupID PK
        string title
    }
    WORKSHOP_DEFINITION }o--o{ WORKSHOP_PURPOSE_LOOKUP : "Workshops_purpose junction [CODE: table dbo.Workshops_purpose] — 0 rows, no C# caller, see new finding below"
    WORKSHOP_DEFINITION }o--o{ WORKSHOP_TARGET_LOOKUP : "Workshops_target junction [CODE: table dbo.Workshops_target] — 0 rows, no C# caller"
    WORKSHOP_DEFINITION ||--o{ WORKSHOP_FEES_PAID : "WorkshopID [CODE: table dbo.WorkshopFeesPaid] — 0 rows, see Business rule 13/Open question 5"
    WORKSHOP_FEES_PAID {
        int WorkshopFeesPaidID PK
        int WorkshopID
        int AppointmentID
        int personID
        int amountPaid
        datetime datePaid
    }
    WORKSHOP_APPOINTMENT ||--o{ WORKSHOP_FEES_PAID : "AppointmentID (convention only, no DB FK found)"
```
Note: `dbo.waitinglist` (the general appointment waitlist, table confirmed via M05's Phase 4 pass) is
**deliberately not drawn here** — it is a generic, apptype-agnostic mechanism owned by M05, not a
workshop-specific table, and the live `user/workshop2` portal never references it (confirmed by repo-wide
grep). See new Business rule 13.

### Entity <-> table mapping

Confirmed against the live schema export (`FeatureMap/data-model/db-export/`):

| Entity | Table | PK | Notes |
|---|---|---|---|
| WorkshopDefinition | `dbo.Workshops` | `WorkshopID` | Columns confirmed exactly as already documented, plus live-data confirmation: **2 rows**. No DB-level FK from `AppTypeID` to `AppointmentTypes` was found (convention only). `[CODE]` |
| WorkshopAppointment (link) | `dbo.AppointmentWorkshops` | `AppWorkshopID` | FKs `AppointmentID`→`appointments` and `WorkshopID`→`Workshops` are real DB constraints. **28,158 rows live.** Two columns exist on the live table that are not mentioned in this module's existing Data model table — `PublishOnline` (bit) and `PublishStartRegDateTime` (datetime, nullable) — both are written by at least one traced code path (`AppointmentDAO.RecoverDeletedAppointment`'s restore-from-archive INSERT, cross-ref M05), so this is schema richer than the documented object model, not a dead column; worth confirming with staff whether this is a per-session "publish to the student portal starting at this date/time" control distinct from the all-or-nothing `WORKSHOPS_PublishedWorkshops` setting. `[CODE]`/`[NEEDS-HUMAN]` |
| *(new)* WorkshopFeesPaid | `dbo.WorkshopFeesPaid` | `WorkshopFeesPaidID` | See Business rule 14. 0 rows live. `[CODE]` |
| *(new)* Workshop purpose/target tags | `dbo.Workshops_purpose`/`Workshops_target` (+ `_lookup` tables) | composite (`WorkshopID`+lookup id) | See Business rule 14. 0 rows live in all four tables. `[CODE]` |

## Statuses and state machines

**Confirmed: zero enums are declared in either the `AppointmentsWorkshops` entity domain (4 files, all read) or
the `AppointmentsWorkshops` DTO domain (38 files, all scanned).** Phase 1's "none found" call for the Entities
side is correct, and the DTO side matches it — this is one of the very few domains in the whole application
with no status/type/option enum of its own. `[CODE]`

What looks like "workshop status" is entirely inherited or reused from elsewhere:
- Session lifecycle (scheduled/tentative/cancelled/deleted) is the ordinary M05 `BaseBasicAppointment` state
  machine (see M05's Statuses section) — a workshop session has no additional states.
- The one workshop-specific audit signal is the `[Flags]` value `eAppointmentModifiedItemType.WorkshopInfo`
  (=8192, owned by M05/M21), set whenever `UpdateWorkshopAppointment`/`UpdateAppointmentWorkshopId` change a
  session's workshop link, so the change-history viewer can say "workshop info changed" alongside the other
  flags.
- "Soft-deleted definition" is a plain `IsActive` boolean on `Workshops`, not an enum.

## Workflows

**Staff defines a workshop and schedules sessions (Path A, inferred UI):**
```mermaid
flowchart TD
    A[Staff creates a WorkshopDefinition] --> B[CreateWorkshopDefinition: title, default capacity, fee, up to 3 facilitators]
    B --> C[Staff schedules one or more sessions]
    C --> D[CreateWorkshopAppointment: creates the base M05 appointment + appointmentworkshops link + optional per-session capacity override]
    D --> E{Recurring series?}
    E -->|Yes| F[M05 RecurringAppointmentManager.UpdateRecurringWorkshopAppointmentInstances propagates capacity to every instance]
    E -->|No| G[Single session]
    C --> H[Orphan appointment exists with no link]
    H --> I[LoadWorkshopAppointmentsWithNoWorkshopId finds it]
    I --> J[UpdateAppointmentWorkshopId links/re-links it to a definition]
```

**Student books a seat (Path B, the actual live flow):**
```mermaid
sequenceDiagram
    participant S as Student (browser)
    participant List as workshops.aspx
    participant Book as workshopbook.aspx
    participant DB as Databases.DatabaseLayer (raw SQL)
    participant Mail as EmailClientManager

    S->>List: GET workshops.aspx
    List->>DB: SELECT ... computed AvailableSpots per session
    DB-->>List: rows (Book button hidden client-side if AvailableSpots <= 0)
    S->>Book: click Book -> workshopbook.aspx?appid=...
    Book->>DB: load session title/time/description for display
    S->>Book: submit (optionally fills dynamic form)
    Book->>DB: INSERT INTO attendees ... WHERE NOT EXISTS (no capacity re-check)
    Book->>Mail: SendEmail(WORKSHOPS_StudentEmailConfirmation)
    Book-->>S: redirect to myupcomingappts.aspx
```

## Notifications and documents

- **Student booking confirmation email** — `Setting.WORKSHOPS_StudentEmailConfirmation`, a mail-merge email
  template (merge codes: `workshoptitle`, `workshopdescription`, `date`, `time`, `appointmentid`, `personid`),
  sent synchronously from `workshopbook.aspx`'s submit handler via `EmailClientManager.SendEmail`. `[CODE]`
- **New-account registration confirmation email** — sent from `Newuser.aspx` using the M05-owned setting
  `APPOINTMENTBOOKING_email_registration` (not a workshop-specific template — see Business rule 7). `[CODE]`
- No reminder-style notification specific to workshops was found; if workshop sessions get the standard
  appointment-reminder email, that is entirely M09's generic `AppointmentsReminder` mechanism acting on any
  appointment type, not something this module triggers itself. `[INFERRED]`

## Permissions and settings

**Permissions** (catalog entries exist; no enforcement found in the traced manager/DAO code — see Business rule
10; full catalog cross-ref M02):
- `ViewWorkshopGroupInWorkshopsScreen` (-12, `UserPermissionGroup.EVENTSANDWORKSHOPS`, `PermissionSemantic.
  Workshop`)
- `AddWorkshop`, `DeleteWorkshop` (same group)

**Settings** (`Group.WORKSHOPS = 140000`, all confirmed read in code):

| Setting | Purpose |
|---|---|
| `WORKSHOPS_WelcomeMessage` | Welcome-page HTML shown on the portal's `Default.aspx` |
| `WORKSHOPS_PublishedWorkshops` | Reference array of which `Workshops` rows appear on the student listing |
| `WORKSHOPS_WorkshopsListingPageInstructions` | Instructional text on the listing page |
| `WORKSHOPS_CutoffTimeForStudentToBookWorkshop` | Cutoff before a session's start time after which it's hidden from booking |
| `WORKSHOPS_BookFormNumber` | Dynamic-form screen captured at booking time |
| `WORKSHOPS_PostBookFormNumber` | Dynamic-form screen for the (dead) post-booking follow-up page |
| `WORKSHOPS_ApplyFormNum` | Dynamic-form screen for the (dead) apply page |
| `WORKSHOPS_FacilitatorWorkshopFormNumber` | Dynamic-form screen for the (dead) facilitator attendance page |
| `WORKSHOPS_registrationScreenNum` | Dynamic-form screen shown during new-student self-registration |
| `WORKSHOPS_allowNonClockWorkStudentsToRegister` | Gate for self-registration — checked inconsistently, see Business rule 7 |
| `WORKSHOPS_StudentEmailConfirmation` | Booking confirmation email template |
| `WORKSHOPS_LastModifiedTime` | Auto-stamped group last-modified marker |
| `APPOINTMENTBOOKING_allowNonClockWorkStudentsToRegister` (M05-owned) | The *other*, inconsistently-checked self-registration gate — see Business rule 7 |
| `APPOINTMENTBOOKING_confidentialityAgreement`, `_registrationScreenNum`, `_registrationIAgreeTableCid`, `_clientGid`, `_email_registration` (all M05-owned) | Borrowed wholesale by `NewUser.aspx` instead of having workshop-specific equivalents |
| `MODULES_ENABLED_Workshops` | Whole-module on/off switch, enforced in the `Workshop2` web master page |
| `SETTING_ButtonHide_Workshops` (old per-user/group setting) | Hides the workshops button/menu for one staff user; also makes `LoadWorkshopDefinitions`/`LoadAppTypesWithWorkshopDefinitions` return empty |
| `Group.WORKSHOPS` (licensing group) | Module license gate via `LicensingClientWebClientManager.CheckIsModuleLicensed` |
| `GENERAL_DefaultFrom_Workshops` | Default "from" address for the shared comment-submission control when used in this area |

## Integrations and jobs

- No scheduled/background job specific to workshops was found anywhere in `Common.Core.Jobs` or the
  `ClockWorkServerJob` system. `[CODE]`
- Recurring scheduling, calendar permission redaction, cancel/delete cascades, and the appointment change-audit
  log are all M05/M21 machinery this module calls into rather than owns (see cross-references throughout).
  `[CODE]`
- `Fee` on `WorkshopDefinition` has no traced connection to the `Invoicing` domain (proposed M23) — a fee value
  can be recorded on the template but nothing in this decompile bills or collects it. `[CODE]`/`[NEEDS-HUMAN]`

## DB objects referenced

| Object | Type | Read/Write | Used by |
|---|---|---|---|
| `Workshops` | Table | R/W | `WorkshopDefinitionDAO` (all methods); columns confirmed exactly via Phase 4 export: `WorkshopID (PK), AppTypeID, workshopTitle, workshopDescription, MaxAttendees, WorkshopFee, personID, personID2, personID3, partners, note, location, availableForOnlineBooking, waitingListMaxUsers, IsActive`. **2 rows live.** |
| `appointmentworkshops` | Table (link table: session ↔ template) | R/W | `WorkshopAppointmentDAO`, `AppointmentDAO` (M05 generic calendar save path), `workshops.aspx`/`workshopbook.aspx` raw SQL; columns confirmed via Phase 4 export: `AppWorkshopID (PK), AppointmentID, WorkshopID, PublishOnline, PublishStartRegDateTime, location, maxattendees` — the last two match the already-documented `appointmentid, workshopid, maxattendees` plus two not-previously-documented columns (`PublishOnline`/`PublishStartRegDateTime`, see Entity↔table mapping) and a per-link `location` distinct from `Workshops.location`. **28,158 rows live**, `archive_appointmentWorkshops` (M21-owned archive) **2,410 rows live**. |
| `WorkshopFeesPaid` | Table | — (schema-aware only) | Not previously documented. Fee-payment record: `WorkshopFeesPaidID (PK), WorkshopID, AppointmentID, personID, amountPaid, datePaid, whoCollected, howPaid`. **0 rows live.** Only referenced in the traced C# source by M05's generic `AppointmentDAO` appointment-id-renumbering utility list (cross-ref M05) — no actual insert/read workflow found anywhere. See Business rule 14/Open question 5. |
| `Workshops_purpose` / `Workshops_target` (+ `_lookup` tables) | Tables (many-to-many tag junctions) | — (unreferenced) | Not previously documented. `Workshops_purpose(WorkshopID, Workshops_purpose_lookupID)` / `Workshops_target(WorkshopsID, Workshops_target_lookupID)`, each FK'd to a small `_lookup` table (`*_lookupID (PK), title, description`). **0 rows in all four tables**, and **zero references anywhere in the traced C# source** (not even a generic utility list, unlike `WorkshopFeesPaid`). See Business rule 14/Open question 7. |
| `appointments` / `apps` | Table (base appointment, cross-ref M05) | R/W | every workshop-session query, filtered by `AppointmentTypes.isworkshop=1` |
| `attendees` | Table (roster = enrollment) | R/W | `workshopbook.aspx` (raw `INSERT`), `workshopattendance.aspx` (raw `UPDATE ... SET noshow`), M05's generic attendee DAO |
| `appointmenttypes` / `appointmenttypegroups` | Table | R | joined into every workshop query for description/grouping |
| `people` / `peoplegroups` | Table | R | facilitator lookup, attendee name/group lookup |
| `otherinfops` | Table (dynamic per-student field storage) | R/W | `Newuser.aspx` writes the captured email control value here; `workshopattendance.aspx` reads it back for the attendee email list |
| `splitorderids(@csv, ',')` | Table-valued function | call | every "load by list of allowed ids" query (`LoadWorkshopDefinitions`, `LoadWorkshopAppointmentsByWorkshopId`, etc.) |
| (dead/orphaned) SQL constants in `QueryStorageWorkshopAppointments` | Code constants, not DB objects | n/a | see Pain points — defined but never executed |

## UI entry points

| Page/control/class | Role | Purpose | Layout |
|---|---|---|---|
| `ClockWorkWeb/user/workshop2/Default.aspx` (`user_workshop2_Default`) | Student | Portal landing/welcome page | `[NEEDS-HUMAN]` |
| `.../workshop2/workshops.aspx` (`user_workshop2_workshops`) | Student | Live list of bookable sessions with seat counts | `[NEEDS-HUMAN]` |
| `.../workshop2/workshopbook.aspx` (`user_workshop2_workshopbook`) | Student | Booking form / confirmation | `[NEEDS-HUMAN]` |
| `.../workshop2/MyUpcomingAppts.aspx` (`user_workshop2_MyUpcomingAppts`) | Student | Upcoming bookings (shared M05 control) | `[NEEDS-HUMAN]` |
| `.../workshop2/Newuser.aspx` (`user_workshop2_Newuser`) | Prospective student | Self-register a new account | `[NEEDS-HUMAN]` |
| `.../workshop2/login.aspx` (`user_workshop2_login`) | Student | Area-specific login (exempted from the normal auth wall) | `[NEEDS-HUMAN]` |
| `.../workshop2/SubmitComment.aspx` (`user_workshop2_SubmitComment`) | Student | General comment/question form (shared control) | `[NEEDS-HUMAN]` |
| `.../workshop2/thankyou.aspx` / `Message.aspx` | Student | Static confirmation / parameterized message page | `[NEEDS-HUMAN]` |
| `.../workshop2/workshopattendance.aspx`, `workshopapply.aspx`, `workshoppost.aspx` | Facilitator/Student | Attendance tracking, apply flow, post-booking survey — **all three unreachable**, see CW-M07-028 | `[NEEDS-HUMAN]` |
| `.../workshop2/Workshop2.Master` (`user_workshop2_Workshop2`) | — | Area master page: module-enabled check, license check, menu | `[NEEDS-HUMAN]` |
| `ClockWorkAPI/Workshops.cs` (`ClockWorkAPI.Workshops`) | Staff (WinForms) | One static helper, `GetAllAppTypeIdsWithUnmarkedWorkshops` — supports a desktop-client "find orphan workshop appointment types" screen not itself present in this decompile | `[NEEDS-HUMAN]` |
| `IWorkshopDefinition`/`IWorkshopAppointment` WCF contracts + `WorkshopDefinitionClientManager`/`WorkshopAppointmentClientManager` proxies | Staff (WinForms desktop client, inferred) | The "Path A" management surface — no caller found inside `ClockWorkWeb` | `[NEEDS-HUMAN]` |

## Open questions [NEEDS-HUMAN]

1. Which WinForms desktop-client screen(s) actually call `WorkshopDefinitionClientManager`/
   `WorkshopAppointmentClientManager` to create/edit workshop definitions and sessions? None of that UI is
   present in this decompile (cross-ref `00-assembly-map.md`'s note that the desktop client `.exe` shell wasn't
   found at all) — confirm with staff whether workshop definitions today are actually maintained through the
   desktop client, or through some other mechanism not captured here.
2. **[REFINED by Phase 4 DB export]** Is the `user/workshop2` student portal still the live, in-use booking
   surface at this institution, or has it been retired in favour of something else (e.g. folded into the
   general M05 self-service "channel" booking)? The presence of hard-coded "Writing & Learning Centre" /
   OCAD-specific text in `Message.aspx` suggests this code is old, shared boilerplate across TechnoPro's
   customer base, not written for this institution specifically. **The module as a whole is confirmed heavily
   used** — `appointmentworkshops`=28,158 rows, `archive_appointmentWorkshops`=2,410 rows (Business rule 13)
   — but row counts can't distinguish which path (A: desktop-client `Common.Core` stack, or B: this raw-SQL
   portal) produced them; still worth confirming with staff which surface staff/students actually use today.
3. Are `workshopattendance.aspx`, `workshopapply.aspx` and `workshoppost.aspx` deliberately disabled (a
   feature intentionally pulled), or is the unconditional redirect a regression? If the facilitator attendance
   screen is actually needed, it will need to be rebuilt from scratch functionally — the code that would run
   (grid of attendees, no-show toggle, email-list building) is present and readable, just unreachable.
4. Does any permission check for `AddWorkshop`/`DeleteWorkshop` actually happen somewhere outside the traced
   `Common.Core` layer (e.g., only as UI button visibility in the desktop client), or are these permissions
   effectively decorative today?
5. **[STRENGTHENED by Phase 4 DB export]** Is the `Fee` field on a workshop definition used by any institution
   for actual billing, or is it vestigial? No connection to the `Invoicing` domain was found — and now
   confirmed further: the dedicated `WorkshopFeesPaid` payment-tracking table (Business rule 14) exists in the
   schema and is schema-aware to the app layer, yet holds **0 rows** live. Fee collection was built for but has
   never actually been used at this institution.
6. **[REFINED by Phase 4 DB export]** Confirm with staff whether a waitlist is wanted for the rebuild — the
   current system has schema columns for one on `Workshops` (`waitingListMaxUsers`) that were apparently
   started and abandoned, **and** a separate, fully-built, general-purpose waitlist mechanism elsewhere in the
   app (M05's `dbo.waitinglist`, Business rule 5/cross-ref M05 Business rule 13) that was never connected to
   this module's portal and is itself confirmed unused (0 rows) system-wide. Either could be a starting point
   for a rebuild if a waitlist is actually wanted.
7. **[NEW]** Was the `Workshops_purpose`/`Workshops_target` tagging feature (Business rule 14) ever used by
   any version of the admin/desktop tooling not captured in this decompile? It has zero C# references of any
   kind — confirm whether categorizing workshops by purpose/target audience is a wanted capability for the
   rebuild, since there's no existing code to carry forward for it either way.

## Pain points and improvement ideas

*Observations from the code, not recommendations to copy.*

- **Two unconnected implementations of the same feature.** The biggest structural issue: a rebuild should not
  copy both the `Common.Core`/WCF "Path A" stack and the raw-SQL `user/workshop2` "Path B" portal — pick one
  data-access/business-rule path and make every UI go through it, which the current system conspicuously does
  not (see Headline finding above).
- **No server-side capacity enforcement anywhere.** `MaxAttendeeCount` is read/written faithfully everywhere
  but never compared against the live attendee count before an insert, in either path. A rebuild should add a
  real capacity check (ideally atomic, e.g. inside the same transaction/stored procedure as the attendee
  insert) to close the race condition described in Business rule 4.
- **Dead code left in the DAO layer.** `Common.DAO.Impl/.../AppointmentsWorkshops/QueryStorageWorkshopAppointments.cs`
  declares **10** SQL-constant fields (corrected 2026-12-09 from "six") that are never referenced by any caller
  (confirmed by a repo-wide search). Of those 10, 6 have a `WorkshopAppointmentDAO` method with an exact,
  verbatim-duplicate inline copy of the same SQL text (corrected from "slightly different" — identical down to
  whitespace and inline comments); the other 4 have no DAO counterpart of any kind. Likely a leftover from an
  earlier refactor to extract query text into named constants that was only half-finished.
- **Two schema columns (`availableForOnlineBooking`, `waitingListMaxUsers`) are selected by every query but
  never surface in the object model.** Either finish wiring them up (per-workshop online-booking toggle and a
  real waitlist) or drop them — carrying unused columns through every SQL statement is pure noise. The same
  applies, more completely, to `WorkshopFeesPaid` and `Workshops_purpose`/`Workshops_target` (+ their
  `_lookup` tables, Business rule 14) — all confirmed 0 rows live, with `Workshops_purpose`/`Workshops_target`
  carrying no C# reference of any kind to even half-wire them up.
- **Settings-namespace confusion for "allow self-registration."** Two different settings
  (`WORKSHOPS_...` vs `APPOINTMENTBOOKING_...`) gate the same conceptual behaviour across different pages of
  the same portal (Business rule 7) — a config mistake here silently produces inconsistent behaviour with no
  error or warning anywhere.
- **Facilitator hard-capped at 3 by schema design** (`personID`/`personID2`/`personID3` columns rather than a
  join table) — a larger-than-3-facilitator workshop simply cannot be modelled.
- **Student bookings bypass the audit trail.** Every other way of adding an attendee to an appointment goes
  through `AppointmentLogManager`; the student self-service booking path does not, so there is no change-history
  record of who booked what, when, through the online portal (Business rule 12).
- **Unreachable pages left fully implemented.** `workshopattendance.aspx`/`workshopapply.aspx`/
  `workshoppost.aspx` represent real, non-trivial functionality (attendance grids, dynamic-form flows, email
  list building) that is currently 100% dead due to a one-line redirect bug at the top of `Page_Load` — a
  trivial but high-impact fix if the feature is actually wanted, or dead weight to simply not rebuild if it
  isn't (see Open question 3).
