# M05: Appointments core

Status: done | Sources: `ClockWorkServer.Contracts` (`IAppointment`, `IListAppointment`, `IPointOfContact`,
`IRecurringAppointment`, `IAppointmentBookingStudent` + their `DTO/Appointments*`, `DTO/AppointmentBookingStudent`
folders), `ClockWorkServer.Common.Services.Impl` (`AppointmentServiceManager`*, `ListAppointmentServiceManager`,
`PointOfContactServiceManager`, `RecurringAppointmentServiceManager`, `AppointmentBookingStudentServiceManager`),
`Common.Core/TechnoPro/Common/Core/{Appointments,AppointmentsCalendar,AppointmentsList,AppointmentsPointOfContact,
AppointmentsRecurring}` (incl. `AppointmentsCalendar/AppointmentBookingStudentRules/*`), matching
`Common.ICore/ICore/*`, `Common.DAO`+`Common.DAO.Impl` `Appointments*` subfolders (incl.
`Appointments/QueryStorageApps`), `Common.Public/.../Entities/{Appointments,AppointmentsCalendar,AppointmentsList,
AppointmentsPointOfContact,AppointmentsRecurring,AppointmentBookingStudent}`, `Common.Core.Mappers` equivalents,
`Common.UI.Web.Appointments`, `Common.UI.Web.ClockWork`, `ClockWorkWeb/ctrls/Staff/Calendar`,
`ClockWorkWeb/staff/schedule`, `ClockWorkWeb/user/appt`, `ClockWorkWeb/ctrls/MyUpcomingAppointmentsControl.cs`,
`Common.ClientManager.Notifications/AppointmentNotifications`. Cross-referenced but **not** deep-dived here
(owned by other modules per the plan): `Common.Core/AppointmentLog` + `eAppointmentChangeLogEntryType`/
`eHowModifiedCode` sinks (M21 audit), `AppointmentsReminder` (M09), `AppointmentsWorkshops` (M07),
`AppointmentsTestBooking`/`AppointmentsTestExamViews` (M08), `AvailabilitySchedule`/`AvailabilitySchedule2`/
rooms (M06), `AppointmentSync`/Exchange/Google (M10 — see the module-fit decision below). |
Coverage: 76 of 76 WCF service operations mapped across the 5 service contracts in scope
(`IAppointment` 24, `IListAppointment` 33, `IPointOfContact` 6, `IRecurringAppointment` 7,
`IAppointmentBookingStudent` 6).

## Module-fit decision: `AppointmentsCalendar` belongs in M05, not M10

Phase 1's two inventory passes disagreed on this domain. Having read the actual code, the conclusion is
unambiguous: **`AppointmentsCalendar` is purely an internal calendar/timetable rendering and CRUD domain.
It has nothing to do with external calendar sync (Exchange/Google).** It belongs entirely in M05.

Evidence:
- `Common.Core/TechnoPro/Common/Core/AppointmentsCalendar/` contains exactly four manager classes:
  `AppointmentManager` (the `IAppointment` contract's implementation — `CreateAppointment`, `UpdateAppointment`,
  `CancelAppointment`, `DeleteAppointment` via `BaseAppointmentManager`, `FreeTimeSearch`'s calendar-merge
  wrapper, `LoadAppointmentsAndAvailability`), `AppointmentBookingStudentManager` (the student self-service
  booking engine), `AppointmentFastLoadManager` (a performance cache refresh, see Pain points), and
  `AppointmentHolidayManager` (statutory-holiday list used to block free-time search / student booking on
  closed days). `[CODE]`
- A grep of this folder and its DAO counterpart (`Common.DAO.Impl/.../AppointmentsCalendar/`) for
  `Exchange|GoogleCalendar|eApplicationSyncProviderName|ApplicationSyncFactory` returns **zero hits**. `[CODE]`
- The `Appointment` entity in this namespace (`TechnoPro.Common.Public.Entities.AppointmentsCalendar.Appointment :
  BaseExtendedAppointment`) is the one and only shape bound to the staff RadScheduler calendar
  (`ctrls_Staff_Calendar_CtrlStaffCalendar.RadScheduler1`) and to `IAppointment.LoadAppointmentsAndAvailability` —
  it exists to merge an appointment list with `AvailabilitySchedule` items, `Holiday` rows and course
  `AppointmentTimetableItem` rows into one feed for a calendar-grid UI (hence the name). `[CODE]`
- `eAppointmentPermissionRestriction`/`...Result` (also in this namespace) encode **who may view/edit/delete a
  given calendar cell**, not anything about synchronization. `[CODE]`
- By contrast, calendar **sync** (`AppointmentSync` entity/DTO domain, `eApplicationSyncProviderName`,
  `Common.Core.Exchange`/`Common.Core.GoogleCalendar`/`Common.DAO.Exchange.Impl`/`Common.DAO.GoogleCalendar.Impl`)
  is a completely separate code tree that happens to *read* `AppointmentsCalendar.Appointment` rows (via
  `IAppointment.UpdateAppointmentExternalId`/`LoadBasicAppointmentInformationByUserAndDateRange`, both mapped
  under CW-M05 below) in order to push/pull them to Exchange/Google — but the push/pull logic itself, the
  `ClockWorkSyncAppointment`/`ExternalAppointment` DTOs, and the whole `eSyncAppointmentChangeType` family live
  outside this folder entirely. That confirms the Phase 1 DTO-pass assignment of the 64-file DTO-tree domain
  *also called* `AppointmentsCalendar` (`AppointmentDTO`, `AppointmentsWithAvailabilityAndTimetableDTO`) to M10
  was a naming collision, not a real finding: those 64 DTO files are the wire-format twins of the exact
  entities documented in this module, not of the sync engine. **Conclusion: the entire `AppointmentsCalendar`
  domain (entities and DTOs) is documented here in M05.** M10 remains correctly scoped to `AppointmentSync`/
  `GoogleSync`/`Common.Core.Exchange`/`Common.Core.GoogleCalendar` only, as the task brief anticipated. `[CODE]`

## Purpose

This module is the scheduling core of Clockwork: the shared appointment "chassis" (`BaseBasicAppointment`/
`BaseExtendedAppointment`, attendees, types, cancellation, free-time search) that every other booking feature
in the product (test/exam booking, workshops, tutoring) is built on top of, plus four feature areas built
directly on that chassis for the accessibility office's own day-to-day scheduling: the staff calendar/grid view
(`AppointmentsCalendar`, `AppointmentsList`), the recurring-series engine (`AppointmentsRecurring`), quick
contact-logging for interactions that aren't really meetings (`AppointmentsPointOfContact`), and student
self-service online booking against configured "channels" of staff availability (`AppointmentBookingStudent`).
`[CODE]`

## Actors and roles

- **Staff (counsellor/advisor/admin)** — creates, edits, cancels, deletes and views appointments on their own
  and others' calendars (subject to the permission/privacy rules in Business rules below); manages recurring
  series; logs points of contact (including by dragging an email onto a student record); defines appointment
  types, rooms, cancel reasons, show-time-as colours and holidays. `[CODE]`
- **Student (self-service web portal)** — browses configured booking "channels," sees available slots, books
  and is subject to a pluggable set of booking-rule checks (cutoff, double-booking, max-per-day/week/future,
  no-show history, ban status); views their own upcoming appointments. `[CODE]`
- **System/job** — the "fast load" cache refresher (`AppointmentFastLoadManager`), the merge-duplicate-students
  flow (`MergeAllAppointments`, cross-ref M01), and (as a consumer, not an owner) the calendar-sync job in M10
  that reads/writes the external-id field this module stores. `[CODE]`/`[INFERRED]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M05-001 | Create an appointment | Staff, System | Creates a calendar appointment (`AppointmentsCalendar.Appointment`); an "ensure not double booked" variant takes a list of person ids and is *intended* to fail if any of them already has a conflicting appointment — but see BUG-M05-014: the underlying check has no real atomicity. | `[CODE]` `IAppointment.CreateAppointment`, `AppointmentManager.CreateAppointment/CreateAppointmentEnsureUsersNotDoubleBooked` | [CODE] |
| CW-M05-002 | Update an appointment | Staff | Full update of an appointment's fields (type, time, subtitle, location, memo, room, attendees, show-time-as, cancel/lock/private flags); always pre-logs the prior state before the change commits (cross-ref M21). | `[CODE]` `IAppointment.UpdateAppointment`, `AppointmentManager.UpdateAppointment` | [CODE] |
| CW-M05-003 | Update specific date/time or a named part of an appointment | Staff | Narrower update paths: `UpdateAppointmentDateAndTime` (just the time window) and `UpdateCalendarAppointmentParts`/`UpdateAppointmentParts(eAppointmentPart)` (date/time and/or the recurring group code only), used when the caller doesn't have (or doesn't want to re-send) the full appointment object. | `[CODE]` `IAppointment.UpdateAppointmentDateAndTime/UpdateCalendarAppointmentParts`, `BaseAppointmentManager.UpdateDateAndTime/UpdateAppointmentParts` | [CODE] |
| CW-M05-004 | Delete an appointment | Staff | Hard-deletes an appointment and all its dependent rows (memo, cancel reason, icons, attendees, workshop info, test/exam info, per-app dynamic-form data) in one call; if the deleted appointment was the only remaining member of a recurring group, clears that group's recurring flag on the group. | `[CODE]` `IAppointment.DeleteAppointment`, `BaseAppointmentManager.DeleteAppointment` | [CODE] |
| CW-M05-005 | Cancel / un-cancel an appointment | Staff | Sets/clears the cancelled flag and records `AppCancelInfo` (reason, who, when) rather than deleting the row; a workshop appointment is special-cased to remove just that one attendee instead of cancelling the whole session. | `[CODE]` `IAppointment.CancelAppointment/UnCancelAppointment/CancelAttendeeAppointment`, `AppointmentManager.CancelAppointment/CancelAttendeeAppointment` | [CODE] |
| CW-M05-006 | Mark / un-mark an appointment tentative | Staff | Toggles a "tentative" show-time-as colour by setting the appointment's app-code to -1 (encoded in `AppShowTimeAsType.IsTentative`), without changing any other field. | `[CODE]` `IAppointment.MarkAppointmentTentative/UnMarkAppointmentTentative` | [CODE] |
| CW-M05-007 | Recover a deleted appointment | Staff | Restores a previously hard-deleted appointment from its archived snapshot (cross-ref M21's archive tables). | `[CODE]` `IAppointment.LoadDeletedAppointmentById`, `AppointmentManager.LoadDeletedAppointmentById/RecoverDeletedAppointment` | [CODE] |
| CW-M05-008 | Load appointments for the calendar grid, with privacy redaction | Staff | The core calendar read: appointments for a set of people/types/date range, with cancelled ones optionally hidden; results are passed through a redaction pass (Business rule 1) before being returned. | `[CODE]` `IAppointment.LoadAppointments`, `AppointmentManager.LoadAppointments`, `BaseAppointmentManager.HideAppointmentInfoBasedOnPermissions` | [CODE] |
| CW-M05-009 | Load one appointment / a batch, with explicit permission-restriction codes | Staff | Variants of the load that, instead of silently redacting, return an explicit list of `eAppointmentPermissionRestriction` reasons per appointment (private/locked/cutoff/no-app-type/can't-delete/etc.) so the UI can show *why* an action is disabled. | `[CODE]` `IAppointment.LoadAppointmentWithSpecialPermissions/LoadAppointmentsWithSpecialPermissions`, `AppointmentManager.LoadAppointmentsSpecialPermissions` | [CODE] |
| CW-M05-010 | Merge the calendar with availability, holidays and course timetables | Staff | `LoadAppointmentsAndAvailability` (sync and async forms) assembles one feed combining appointments, each person's recurring availability schedule (optionally scoped to specific availability groups per person), statutory holidays, and — for student attendees — their registered-course timetable blocks, all for a date range; this is what actually feeds the staff calendar UI. | `[CODE]` `IAppointment.LoadAppointmentsAndAvailability(Async)`, `AppointmentManager.LoadAppointmentsAndAvailability(Async)` | [CODE] |
| CW-M05-011 | Free-time search across one or more people | Staff | Walks forward in fixed-size slots (default 60 min) from a start time to a search-window end, optionally constrained to specific recurring day/time windows, and returns every slot where either "the first available person" or "everyone" (per `eFreeTimeSearchMethod`) has no conflicting appointment; hard-capped at 100,000 iterations (see Pain points). | `[CODE]` `IAppointment.FreeTimeSearch`, `BaseAppointmentManager.FreeTimeSearch`, `FreeTimeSearchContext`, `eFreeTimeSearchMethod` | [CODE] |
| CW-M05-012 | Load basic appointment info by user and date range | Staff, System (M10) | A lighter read used by (among others) the calendar-sync job to enumerate what's on a person's calendar without pulling full extended detail. | `[CODE]` `IAppointment.LoadBasicAppointmentInformationByUserAndDateRange` | [CODE] |
| CW-M05-013 | Track an appointment's external id | System (M10) | Stores/updates a foreign id (e.g. an Exchange/Google event id) against a ClockWork appointment row; this module only owns the storage field, not the sync logic that populates it. | `[CODE]` `IAppointment.UpdateAppointmentExternalId`, `BaseAppointmentManager.UpdateAppointmentExternalId` | [CODE] |
| CW-M05-014 | Count appointments by type / bulk-retype all appointments of one type | Staff/Admin | `GetNumberOfAppointmentsWithAppType` supports "can I delete this appointment type" checks; `SwapAppointmentTypeForAllAppointments` re-points every appointment from one type to another in bulk (used when merging/retiring an appointment type). | `[CODE]` `IAppointment.GetNumberOfAppointmentsWithAppType/SwapAppointmentTypeForAllAppointments` | [CODE] |
| CW-M05-015 | Insert/update an appointment memo | Staff | Free-text note on an appointment, stored and logged separately from the main row. | `[CODE]` `IAppointment.InsertOrUpdateAppointmentMemo`, `BaseAppointmentManager.InsertOrUpdateAppointmentMemo` | [CODE] |
| CW-M05-016 | Count non-cancelled appointments / consecutive no-shows for a person | Staff, student self-service rules | Building-block queries reused directly by three of the student booking rules below (max-per-day/week/future, max-no-shows). | `[CODE]` `AppointmentManager.GetNumberOfNonCancelledAppointments/GetNumberOfConsecutiveNoshows` | [CODE] |
| CW-M05-017 | Load every uncancelled booked slot for a set of people over N days | Staff | Feeds UI widgets that need a compact "busy/free" map rather than full appointment detail. | `[CODE]` `AppointmentManager.LoadUncancelledBookedSlots` | [CODE] |
| CW-M05-018 | Load every distinct person a student has had at least one appointment with | Staff | Used to populate "who has this student seen before" pickers, optionally scoped to a staff group. | `[CODE]` `IListAppointment.LoadDistinctUsersAStudentHasHadAtLeastOneAppointmentWith`, `BaseAppointmentManager.LoadDistinctUsersAStudentHasHadAtLeastOneAppointmentWith` | [CODE] |
| CW-M05-019 | Merge appointments when two student records are merged | System/Staff (cross-ref M01) | Re-points every appointment from the duplicate person id onto the surviving person id. | `[CODE]` `AppointmentManager.MergeAllAppointments` | [CODE] |
| CW-M05-020 | Maintain appointment types and type groups | Staff/Admin | CRUD for `AppType`/`AppTypeGroup`, including active/inactive lists and an "orphan types" bucket for types with no group; `LoadAllAppTypesWithGroups` caches for 3 hours, while `LoadAllAppTypes`/`LoadAllInactiveAppTypes` each cache for only 10 minutes. | `[CODE]` `AppointmentTypeManager.LoadAllAppTypesWithGroups/LoadAllAppTypes/LoadAllInactiveAppTypes`, `AppTypeGroupWithAppTypes` | [CODE] |
| CW-M05-021 | Compute which appointment types a given user is allowed to see | Staff | `GetAllowedAppTypeIds` unions the point-of-contact-allowed types with (by inference) a user's group-level type permissions, cached per person; a caller may only ask this for *another* person if they hold group id 10 (hard-coded "super admin" — see Pain points). | `[CODE]` `AppointmentTypeManager.GetAllowedAppTypeIds/GetAllowedAppTypeIdsAsync` | [CODE] |
| CW-M05-022 | Maintain rooms, cancel reasons/groups, icons, show-time-as colours | Staff/Admin | Supporting lookup-list CRUD consumed by the appointment edit screen: `AppointmentRoom`, `AppCancelReason`/`AppCancelReasonGroup`/`AppCancelReasonOrGroup`, `AppointmentIcon` (tied to a dynamic-forms screen + icon), `AppShowTimeAsType` (colour + tentative flag via app-code -1). | `[CODE]` `AppointmentRoomManager`, `AppointmentCancelReasonManager`, `AppointmentIconManager`, `AppointmentShowTimeAsManager` | [CODE] |
| CW-M05-023 | Assign/remove a room on an appointment | Staff | Narrow update path distinct from the full appointment update, logged as a `Room`-type modification. | `[CODE]` `BaseAppointmentManager.InsertOrUpdateAppointmentRoom/DeleteAppointmentRoom` | [CODE] |
| CW-M05-024 | Refresh the "fast load" appointment cache tables | System (internal) | A maintenance routine that checks a stored cutoff date against a hard-coded 3-point semester-boundary calendar (Jan 1 / May 1 / Sep 1) and, if stale, calls `sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate` to roll the fast-load window forward. Not exposed on any WCF contract found — likely invoked from a scheduled job or admin action outside this decompile's traced call graph. | `[CODE]` `AppointmentFastLoadManager.RefreshAppointmentFastLoadTables` | [CODE]/[NEEDS-HUMAN] |
| CW-M05-025 | Maintain and load statutory holidays | Staff/Admin, System | CRUD-ish holiday list (date/title/description) used to block free-time search and student self-service slots on closed days; includes a one-time migration path that converts the legacy `OldRecurringSchedule` table's weekly/monthly/yearly recurrence codes into concrete `Holiday` date rows. | `[CODE]` `AppointmentHolidayManager.LoadHolidays`, `ConvertOldRecurringScheduleToHoliday` | [CODE] |
| CW-M05-026 | Create / update / cancel / un-cancel / delete a List-view appointment | Staff | A parallel appointment-lifecycle surface scoped to the staff scheduling **grid** (as opposed to the calendar), built on the same underlying `appointments` table via `BaseAppointmentManager`; distinct DTO (`ListAppointment`) adds grid-specific derived flags. | `[CODE]` `IListAppointment.CreateListAppointment/UpdateListAppointment/CancelListAppointment/UnCancelListAppointment/DeleteListAppointment`, `ListAppointmentManager` | [CODE] |
| CW-M05-027 | Mark in / no-show / confirmed on the grid | Staff | Three booleans piggy-backed onto the student attendee's `MiscCode` field (2=In, 4=Confirmed, 0=neither) plus a separate `IsNoShow` bool on the attendee; only works if a student attendee exists on the appointment (logs a warning and no-ops otherwise). | `[CODE]` `IListAppointment.MarkIn/MarkNoShow/MarkConfirmed`, `ListAppointmentManager.MarkIn/MarkNoShow/MarkConfirmed` | [CODE] |
| CW-M05-028 | Free-time search (grid variant) | Staff | A second, simpler free-time search endpoint scoped to the List view, delegated straight to the DAO (no recurring-rule support, unlike CW-M05-011). | `[CODE]` `IListAppointment.FreeTimeSearch`, `ListAppointmentManager.FreeTimeSearch` | [CODE] |
| CW-M05-029 | Closed-day management | Staff | CRUD for marking a specific staff person's day fully closed (no bookable slots), with a note; `IsDayClosed` is a single-day convenience wrapper over the list load. | `[CODE]` `IListAppointment.LoadClosedDays/IsDayClosed/CreateClosedDay/DeleteClosedDay`, `ListAppointmentManager` | [CODE] |
| CW-M05-030 | Availability-2 marker management | Staff | CRUD for free-floating calendar "markers" (annotations) distinct from bookable availability slots; lives on `IListAppointment` despite the name overlap with M06's `AvailabilitySchedule2`. | `[CODE]` `IListAppointment.LoadAvailability2Markers/CreateAvailability2Marker/DeleteAvailability2Marker/UpdateAvailability2Marker` | [CODE] |
| CW-M05-031 | Generate the "medical calendar" print document | Staff | Builds a `DocumentPrintItem` sequence (one logical per-staff-book document, grouped by date, with per-day appointment/in-office/no-show/confirmed counts) by joining list-view appointments with per-student dynamic-form fields (Medicare number, birth date, phone, "important information") whose control ids come from settings; a thin wrapper then hands this to M17's print/merge pipeline. | `[CODE]` `IListAppointment.PrintMedicalCalendar`, `ListAppointmentManager.GenerateMedicalCalendarDocumentPrintItems/GeneratePrintCode` | [CODE] |
| CW-M05-032 | Fix availability/appointment mapping | Staff/Admin (maintenance) | Re-derives, for a date range, which availability slot (if any) each appointment actually overlaps and corrects the stored `AppointmentId` link on the availability row wherever it has drifted out of sync. | `[CODE]` `IListAppointment.FixAvailabilityAppointmentMappings`, `ListAppointmentManager.FixAvailabilityAppointmentMappings` | [CODE] |
| CW-M05-033 | Load / create a point-of-contact record | Staff | A point of contact is a `BaseExtendedAppointment` subtype pinned to a synthetic 00:00–01:00 slot (so `BaseBasicAppointment.IsPointOfContact` can recognize it generically) used to log a non-meeting interaction (e.g. a phone call or email) against a student; notes are auto-routed into the dynamic-forms screen/control configured for that appointment type if the caller didn't supply structured session-notes data. | `[CODE]` `IPointOfContact.CreatePointOfContact/LoadPointOfContactById`, `PointOfContactManager.FixPointOfContactForSaving`, `BaseBasicAppointment.IsPointOfContact` | [CODE] |
| CW-M05-034 | Update / delete a point-of-contact record | Staff | Standard update (re-runs the same note-routing fixup) and delete (delegates to the generic appointment delete). | `[CODE]` `IPointOfContact.UpdatePointOfContact/DeletePointOfContact` | [CODE] |
| CW-M05-035 | Create a point of contact from a free-text message | Staff | Quick-log path: wraps plain text as RTF and creates a point of contact tagged `ePointOfContactContext.Normal`, booked by/for the student themself at "now." | `[CODE]` `IPointOfContact.CreatePointOfContactFromMessage`, `PointOfContactManager.CreatePointOfContactFromMessage` | [CODE] |
| CW-M05-036 | Save an email as a point of contact | Staff | Drag-an-email-onto-a-student workflow: saves each attachment to the document store (de-duplicating filenames), converts the `TPMailMessage` to a `PointOfContact`, and tags it `ePointOfContactContext.AutomaticSystemCreated` to distinguish system-captured contacts from manually-logged ones. | `[CODE]` `IPointOfContact.SaveEmailAsPointOfContact`, `PointOfContactManager.SaveEmailAsPointOfContact`, `ePointOfContactContext` | [CODE] |
| CW-M05-037 | Determine which appointment types are allowed for points of contact | Staff | Reads the configured point-of-contact app-type-group setting and returns every (active or inactive) `AppType` under those groups, so the point-of-contact UI only offers relevant types. | `[CODE]` `PointOfContactManager.LoadAllowedPOCAppointmentTypes(Async)`, Setting `SETTING_PointOfContactAppointmentTypeGroupIds` | [CODE] |
| CW-M05-038 | Load the current recurring-appointment set | Staff | Given a master group code, loads every appointment currently sharing it, plus the resolved master group code itself. | `[CODE]` `IRecurringAppointment.LoadCurrentRecurringAppointmentsSet`, `RecurringAppointmentManager.LoadCurrentRecurringAppointmentsSet` | [CODE] |
| CW-M05-039 | Replace a recurring series' membership and dates in one operation | Staff | Given a target `AppointmentRecurringInfo` (a list of appointments + a master group code), creates any brand-new instances, updates date/time on existing ones, and deletes any instance that's no longer in the set; a single-instance result demotes the series back to non-recurring (group code -1). | `[CODE]` `IRecurringAppointment.UpdateRecurringAppointmentGroupInformationAndDates`, `RecurringAppointmentManager.UpdateRecurringAppointmentGroupInformationAndDates/RemoveAllRecurringAppointmentsExceptionMaster` | [CODE] |
| CW-M05-040 | Edit one instance vs. the whole series, per field group | Staff | `UpdateRecurringAppointmentInstances` propagates a master appointment's common fields (memo, type, show-time-as, colour, subtitle, location, cancelled/locked/private flags, room, attendees, extra-attendee count) onto every other instance in the group — **except** that `IsLocked`, `IsPrivate` and the attendee list are each independently gated by a `RecurringInstanceSetModifyBehaviour` flag (`LockedChangeBehaviour`/`PrivateChangeBehaviour`/`AttendeesChangeBehaviour`): `Default` or `ApplyChangeToAllAppointmentsInSet` applies the change to the whole set, `ApplyChangeToPrimaryAppointmentOnly` leaves that one property untouched on every instance except the one being edited (enforced at the SQL layer via `COALESCE(@param, existingColumn)`). | `[CODE]` `IRecurringAppointment.UpdateRecurringAppointmentInstances`, `RecurringAppointmentManager.UpdateRecurringAppointmentInstances`, `eRecurringInstanceSetPropertyModifyBehaviour`, `BaseAppointmentDAO.UpdateBaseBasicAppointment(..., RecurringInstanceSetModifyBehaviour, ...)` | [CODE] |
| CW-M05-041 | Check per-user edit permission across an entire recurring set | Staff | Returns a per-appointment-id true/false map of whether a given person may edit each instance, and a convenience "can edit all of them" boolean built from that map. | `[CODE]` `IRecurringAppointment.LoadAppointmentsInARecurringSetWithPermissionsToEditForASpecificUser/IsUserAllowedToEditAllAppointmentsInARecurringSet` | [CODE] |
| CW-M05-042 | Propagate attendee changes across a recurring set | Staff | Applies an attendee add/modify/remove to every instance in the group except the one already updated by the caller, and returns, per affected instance, enough info (`AppointmentForNotification`: id, start/end, merged attendee id list) for the desktop client to raise a calendar-refresh / double-booking push notification (see Notifications). | `[CODE]` `IRecurringAppointment.UpdateRecurringAppointmentAttendees`, `RecurringAppointmentManager.UpdateRecurringAppointmentAttendees` | [CODE] |
| CW-M05-043 | Propagate a recurring workshop's max-attendee count | Staff (cross-ref M07) | After the generic instance update (CW-M05-040), also re-applies the workshop's max-attendees setting to every instance in the set. | `[CODE]` `IRecurringAppointment.UpdateRecurringWorkshopAppointmentInstances`, `RecurringAppointmentManager.UpdateRecurringWorkshopAppointmentInstances` | [CODE] |
| CW-M05-044 | Discover configured self-service booking "channels" | Student | A "channel" (e.g. "Learning Strategist," "Advisor") bundles one or more named "availabilities," each a set of staff/calendars plus a slot size and the appointment type to book; channel definitions live entirely in two settings values as XML (see Pain points), not in a normalized table. A student only sees channels flagged active, and (if any channel availability is configured to use "the student's assigned advisor" instead of a fixed person list) the active list is further resolved per-student via a dynamic-forms lookup and cached 30 minutes. | `[CODE]` `IAppointmentBookingStudent.GetActiveChannelsForStudent`, `AppointmentBookingStudentManager.GetActiveChannelsForStudent/GetAllActiveChannels`, `AppointmentBookingStudentDAO.GetAllChannels` | [CODE] |
| CW-M05-045 | Load bookable availability slots for a channel | Student | For a channel (optionally filtered to one named calendar within it), computes concrete bookable slots by combining each underlying person's unbooked recurring-availability schedule with the channel's slot size, excluding holiday dates and any slot that falls before the configured booking cutoff — a slot straddling the cutoff is trimmed forward to the next whole slot boundary rather than dropped outright. | `[CODE]` `IAppointmentBookingStudent.LoadAvailabilityForChannel`, `AppointmentBookingStudentManager.LoadAvailabilityForChannel`, Setting `APPOINTMENTBOOKING_CutoffForBooking` | [CODE] |
| CW-M05-046 | Book a self-service appointment | Student | Runs the full pluggable rule chain (CW-M05-048) in `MinStudent → MinDateOfAppointment → MinStartEndOfAppointment` order, then re-validates the chosen slot is still open, then for `MinStaffToBookWith` tries each candidate staff person on that slot in turn until one passes the staff-double-booking check, then creates the appointment (optionally with the double-booking guard applied to student and/or staff) — the first staff person to pass wins the slot. | `[CODE]` `IAppointmentBookingStudent.TryToBookStudentAppointment`, `AppointmentBookingStudentManager.TryToBookStudentAppointment` | [CODE] |
| CW-M05-047 | Validate a prospective booking without committing it | Student (UI pre-check) | Runs the same `MinStudent`/`MinDateOfAppointment`/`MinStartEndOfAppointment` rule groups (but never the staff-double-booking check, since no staff person is chosen yet) so a wizard-style UI can reject an invalid date/time before the student picks a slot. | `[CODE]` `IAppointmentBookingStudent.ValidateBookStudentAppointment`, `AppointmentBookingStudentManager.ValidateBookStudentAppointment` | [CODE] |
| CW-M05-048 | Pluggable student-booking rule chain | Student (system enforcement) | Ten rule managers, each tagged with an `eStudentAppointmentBookingRuleType` and an `eStudentAppointmentBookingRuleAppliesTo` phase, are discovered by reflection and run in phase order; every rule returns a pass/fail plus a public (student-facing) and private (log) message. See Statuses/state machines for the full value list and Business rule 8 for a confirmed bug in one rule's phase tagging. | `[CODE]` `StudentAppointmentBookingRuleFactory.GetAllStudentRuleManagers/ExecuteBookingFilters`, the ten `StudentAppointmentBookingRule*Manager` classes | [CODE] |
| CW-M05-049 | Ban / check-ban a student from online booking | Staff (ban), Student (checked automatically) | Bans are not a dedicated flag — they're a dynamic-forms date value (the control id comes from a setting) set to "now + N days"; "is banned" is simply "does that date value exist and is it still in the future." If no ban-field setting is configured, banning is a no-op and the check always passes. | `[CODE]` `IAppointmentBookingStudent.MarkStudentBannedFromOnlineAppointmentBooking/IsStudentBannedFromOnlineAppointmentBooking`, Setting `APPOINTMENTBOOKING_bannedExpiryDateCid`/`bannedNumDays` | [CODE] |
| CW-M05-050 | Reusable double-booking check | Staff, Student (via rules) | A single low-level check (any non-cancelled appointment for this person overlapping this window) reused by both the staff-double-booked and student-double-booked rule managers and by the direct booking path. | `[CODE]` `AppointmentAttendeeManager.CheckIfDoubleBooked` | [CODE] |
| CW-M05-051 | Join a general appointment waiting list | Student (web, implicit) | Not previously documented. A real, fully-wired general-purpose appointment waitlist, gated by setting `APPOINTMENTBOOKING_useWaitingList` (default off/hidden) and capped by `APPOINTMENTBOOKING_waitingListMaxEntries`; adds a `waitinglist` row (`personid`,`appointmentid`,`apptypeid`) via `QS_INSERT_AddToWaitingList`. Confirmed present in both `ClockWorkAPI` (WinForms desktop) and `ClockWorkWebAPI`/`ClockWorkWeb` (web) query-storage layers — this is a shared, non-workshop-specific mechanism, distinct from the dead per-workshop `Workshops.waitingListMaxUsers` column M07 documents. | `[CODE]` `ClockWorkWebAPI.QueryStorage.QS_INSERT_AddToWaitingList`, table `dbo.waitinglist`, Setting `APPOINTMENTBOOKING_useWaitingList` | [CODE] |
| CW-M05-052 | View / remove own waiting-list entries | Student (web) | `MyUpcomingAppointmentsControl`'s `grid_waitingList_NeedDataSource`/`_ItemCommand` (cached per-student) lists a student's own waitlist rows (joined to the target appointment's date/type) and lets them self-remove one (`DELETE FROM waitinglist`). | `[CODE]` `ClockWorkWeb/ctrls/MyUpcomingAppointmentsControl.cs` | [CODE] |
| CW-M05-053 | Automatic FIFO waitlist-to-booking promotion on cancellation | System (web event handler) | Not previously documented — a genuinely new, important finding. When a booked appointment is cancelled through the "my upcoming appointments" surface, `AppsControl1_AppointmentCancelled` loads everyone on that appointment's waitlist in `waitinglistid` order (oldest first) and walks the list: for each candidate it **re-runs the same eligibility checks used for ordinary booking** (`Appointment.IsUserAllowedToBook` against `APPOINTMENTBOOKING_maxNumApptsInFuture`/`MaxNumAppsPerWeek`/banned-status/no-consecutive-overlap); the first eligible candidate is, in one transaction, swapped in as the new `attendees` row on that same appointment id, their held `*WL` dynamic-form answers (`MainInfoWL`/`OtherInfoWL`/`DateTimeInfoWL`/`ImageInfoWL`) are copied into the live per-appointment tables, and their waiting-list row is deleted — then the loop stops (only one promotion per cancellation). Any candidate who fails the eligibility re-check is skipped (their row is updated, not deleted) and the loop continues to the next. | `[CODE]` `ClockWorkWeb/user/appt/user_TutorSchedule_MyUpcomingAppts.cs: AppsControl1_AppointmentCancelled` | [CODE] |

## Business rules

1. **Private/locked/type-restricted appointments are redacted, not filtered out, for an unauthorized viewer.**
   `HideAppointmentInfoBasedOnPermissions` keeps the appointment's id and time slot but strips subtitle,
   memo, room, etc., down to a bare `BaseBasicAppointment` whose attendee list is further trimmed to only the
   ids the caller is allowed to see — this is why a staff calendar can show "busy" blocks for colleagues
   without leaking what the appointment is about. A viewer sees full detail only if they booked it, are an
   attendee, or the appointment's type is in their `GetAllowedAppTypeIds` list (non-private case). `[CODE]`
   `BaseAppointmentManager.HideAppointmentInfoBasedOnPermissions`
2. **A point of contact is an appointment pinned to a fixed dummy time slot.** `PointOfContact.StartDateTime`'s
   setter always normalizes to midnight and forces `EndDateTime` to exactly one hour later; this is also how
   `BaseBasicAppointment.IsPointOfContact` recognizes one generically (`Hour==0,Minute==0` start,
   `Hour==1,Minute==0` end), and how `AppCancelInfo`'s sibling field `OverrideColour` is quietly repurposed to
   store `ePointOfContactContext` (Normal/AutomaticSystemCreated) rather than an actual colour override — see
   Pain points. `[CODE]`
3. **Deleting the last member of a recurring group demotes it to non-recurring**, both via the generic delete
   path (`BaseAppointmentManager.DeleteAppointment`) and via `UpdateRecurringAppointmentInstances` (which also
   demotes a group down to one member). `GroupCode` of `-1` (not `0`/`null`) is the sentinel for "not part of a
   recurring set." `[CODE]`
4. **Editing a recurring series lets the caller choose, per property group, whether the change applies to one
   instance or the whole set.** `RecurringInstanceSetModifyBehaviour` carries three independent flags
   (`PrivateChangeBehaviour`, `LockedChangeBehaviour`, `AttendeesChangeBehaviour`), but they aren't implemented
   uniformly: for `PrivateChangeBehaviour`/`LockedChangeBehaviour`, "apply to primary only" is implemented at the
   SQL layer by passing `DBNull` for that column so `COALESCE(@param, existingColumn)` leaves the other
   instances' values untouched. `AttendeesChangeBehaviour` is different — "apply to primary only" is implemented
   by a plain C# `if` that skips calling the attendee-update DAO methods entirely for the other instances, not by
   a SQL `COALESCE`. All other fields (date/time, type, memo, location, etc.) always apply to every instance
   uniformly — there is no equivalent per-field opt-out for them. `[CODE]` `BaseAppointmentDAO.UpdateBaseBasicAppointment`
5. **Student self-service booking runs four rule phases in a fixed order, short-circuiting on first failure:**
   `MinStudent` (banned, no-show count) → `MinDateOfAppointment` (max/day, max/week, max/future) →
   `MinStartEndOfAppointment` (cutoff, valid date/time, student-double-booked) → `MinStaffToBookWith`
   (staff-double-booked, evaluated once per candidate staff person on the chosen slot, trying each until one
   succeeds). `ValidateBookStudentAppointment` runs only the first three phases (no staff chosen yet).
   `[CODE]` `AppointmentBookingStudentManager.TryToBookStudentAppointment/ValidateBookStudentAppointment`
6. **A cutoff "before" window blocks both viewing-permission-based editing and self-service booking**, but
   via two independently-configured settings: `SETTING_Appointments_DisallowCreatingEditingDeletingCutoff`
   (staff-side, read in `LoadAppointmentsSpecialPermissions`) and `APPOINTMENTBOOKING_CutoffForBooking`
   (student self-service). Nothing keys them to the same `CutoffTime` value, so staff and student cutoffs can
   drift independently. `[CODE]`/`[INFERRED]`
7. **A channel-booking slot that straddles the cutoff instant is trimmed forward, not dropped**, as long as
   the trimmed slot still fits before the availability window's end; otherwise it is excluded entirely.
   `[CODE]` `AppointmentBookingStudentManager.LoadAvailabilityForChannel`
8. **Confirmed bug: the `CheckValidDateTime` booking rule is mis-tagged with the wrong phase.**
   `StudentAppointmentBookingRuleStudentCheckValidDateTimeManager.RuleType` returns
   `eStudentAppointmentBookingRuleType.MaxNumberOfNoShows` (copy-paste from the no-show rule class) instead of
   `.CheckValidDateTime`. Since `StudentAppointmentBookingRuleFactory.ExecuteBookingFilters` groups rule
   instances by `RuleType.GetAttribute<...>().AppliesTo`, this rule's "past date" / "end before start" /
   "zero-or-negative duration" checks run during the `MinStudent` phase (alongside the no-show check) instead
   of the `MinStartEndOfAppointment` phase its own enum value declares — functionally harmless today because
   `MinStudent` always runs before any date/time field is consulted, but any future refactor that reorders or
   conditionally skips phases would silently stop validating the request's date/time sanity. `[CODE]`
   `StudentAppointmentBookingRuleStudentCheckValidDateTimeManager.cs` (line ~18)
9. **Booking "ban" status is stored as a dynamic-forms date field, not a dedicated column**, and the whole
   mechanism is inert unless `APPOINTMENTBOOKING_bannedExpiryDateCid` is configured to point at a real control
   id — an unconfigured instance silently never bans anyone, with no error raised anywhere in the chain.
   `[CODE]` `AppointmentBookingStudentManager.MarkStudentBannedFromOnlineAppointmentBooking/
   IsStudentBannedFromOnlineAppointmentBooking`
10. **A caller may only ask `GetAllowedAppTypeIds` for a person other than themself if they belong to group id
    `10`** — a hard-coded magic number rather than a named "super admin" constant/enum value (cross-ref M02).
    `[CODE]` `AppointmentTypeManager.GetAllowedAppTypeIds`
11. **`ListAppointment`'s In/No-show/Confirmed flags are encoded as three states of one attendee `MiscCode`
    integer** (0 = neither, 2 = In, 4 = Confirmed) plus a separate boolean (`IsNoShow`) on the same attendee —
    not three independent booleans, and only meaningful if a student attendee exists on the appointment.
    `[CODE]` `ListAppointment.IsIn/IsConfirmed/IsNoShow`
12. **Free-time search enumerates in fixed `SearchAppointmentDuration` steps (default 60 minutes if zero) from
    the search start to the search end, hard-capped at 100,000 iterations** regardless of how that compares to
    the actual requested window — a safety valve against a misconfigured search, not a meaningful business
    limit. `[CODE]` `BaseAppointmentManager.FreeTimeSearch`
13. **The general waitlist feature is fully built and wired end-to-end but confirmed unused in production.**
    `[CODE: table dbo.waitinglist]` — the live DB export shows **0 rows** in `waitinglist` and in all four of
    its `*WL` dynamic-form shadow tables (`MainInfoWL`/`OtherInfoWL`/`DateTimeInfoWL`/`ImageInfoWL`), consistent
    with `APPOINTMENTBOOKING_useWaitingList` being off at this installation (the setting is marked
    `IsHidden=true` with no default-on evidence). Unlike most "dead code" findings elsewhere in this app, this
    one is not a UI/caller gap — the feature (join, insert, FIFO promotion-on-cancel, skip-and-continue) is
    completely implemented and reachable from both the web and the legacy desktop-API query-storage layers; it
    is simply switched off / never adopted at this site. **Confirmed bug found while tracing it**: the
    promotion loop's "skip" branch (`AppsControl1_AppointmentCancelled`) always writes an **empty string** to
    `waitinglist.skippedreason`, not the actual rejection message `Appointment.IsUserAllowedToBook` produced
    (captured in a local `text` variable that is never used) — so even if the feature were turned on, nobody
    waitlisted-but-skipped would ever see or have logged *why*. `[CODE]`
    `ClockWorkWeb/user/appt/user_TutorSchedule_MyUpcomingAppts.cs` (line ~85)
14. **`AppointmentVirtualMeetings` is a fully-modelled, Zoom/Teams-shaped table (host/join URLs, waiting room,
    mute-on-entry, join-before-host) with zero rows and zero references of any kind anywhere in the C# source**
    — a repo-wide search for the table name or `virtualmeeting` returns no hits at all, including in
    `AppointmentDAO.RecoverDeletedAppointment`'s generic delete-recovery rename list (which *does* cover ~24
    other appointment-related tables, e.g. `WaitingList`/`Availability2Items`/`WorkshopFeesPaid` — this table is
    not among them). This is pure schema-only dead weight, not a wired-but-unused feature. `[CODE: table
    dbo.AppointmentVirtualMeetings]`/`[NEEDS-HUMAN]` whether this was ever turned on via some other product
    (e.g. a newer release not in this decompile, paralleling the M10 calendar-sync-v2 finding below).

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **BaseBasicAppointment** (table `appointments`) | AppointmentId | int (PK) | Identity (aliases `Id`) | required | |
| | AppType | AppType | Appointment type/category | optional | FK `apptypeid` |
| | ShowTimeAs | AppShowTimeAsType | Colour/tentative code | optional | app-code -1 = tentative |
| | StartDateTime / EndDateTime | DateTime | Appointment window | required | |
| | SubTitle | string | Short label (encrypted at rest) | optional | |
| | IsCancelled / IsLocked / IsPrivate | bool | Lifecycle/visibility flags | required | see Business rule 1 |
| | GroupCode | int | Recurring-series id, -1 = none | required | see Business rule 3 |
| | Attendees | List\<Attendee\> | Who's on the appointment | required | |
| | Location | string | Free-text location (encrypted) | optional | |
| | *(derived)* IsTentative/IsRecurring/IsPointOfContact/IsAllDay | bool | Computed from the above | n/a | see Business rule 2 |
| **BaseExtendedAppointment** (extends BaseBasicAppointment) | Memo | string | Rich-text note | optional | separate table `appointmentmemos` |
| | WhoBooked | PersonBase | Who created it | optional | |
| | DateBooked | DateTime | When created | optional | |
| | ExtraAttendeesCount | int | Headcount beyond listed attendees | optional | |
| | Room | AppointmentRoom | Assigned room | optional | |
| | CancelInfo | AppCancelInfo | Reason/who/when if cancelled | optional | |
| | OverrideColour | int? | Colour override — **also doubles as `PointOfContact.PocContext` storage** | optional | see Business rule 2 |
| | ActualStartDateTime / ActualEndDateTime | DateTime? | Actual (vs. scheduled) times | optional | |
| **AppointmentsCalendar.Appointment** (= BaseExtendedAppointment) | Icons | List\<AppointmentIcon\> | Visual icon badges | optional | |
| | CaseInfo | CaseBase | Linked case (cross-ref M03) | optional | |
| | TestExamInfo | BasicAppointmentTestExamInfo | Cross-ref M08 | optional | |
| | WorkshopInfo | AppointmentWorkshopInfo | Cross-ref M07 | optional | |
| **Attendee** (table `attendees`) | AttendeeId | int (PK) | Identity | required | |
| | Person | PersonBase | The attendee | required | |
| | IsNoShow | bool | No-show flag | optional | |
| | MiscCode | int | In/Confirmed bit code (list view) | optional | see Business rule 11 |
| **AppType** (table `appointmenttypes`) | AppTypeId | int (PK) | Identity | required | |
| | Description | string | Display name | optional | |
| | Group | AppTypeGroup | Parent group | optional | |
| | DefaultColourArgb | int | Default calendar colour | optional | |
| | IsTestOrExam / IsWorkshop | bool | Cross-module flags | optional | drives M07/M08 behaviour |
| | IsActive | bool? | Active/inactive | optional | |
| **AppointmentRoom** (table, name not confirmed in this pass) | RoomId | int (PK) | Identity | required | |
| | RoomUniqueId / RoomTitle / RoomDescription / RoomInfo | string | Display/identifying info | optional | |
| **AppCancelInfo** (embedded, table `appointmentcancelledreason`) | CancelReasonText | string | Free-text reason | optional | |
| | CancelReason | AppCancelReason | Structured reason | optional | |
| | CancelledBy | PersonBase | Who cancelled | optional | |
| | CancelledDate | DateTime | When | required | |
| **AppCancelReason** (table `cancelreason`) | CancelReasonId | int (PK) | Identity | required | |
| | CancelReasonGroup | AppCancelReasonGroup | Parent group | optional | |
| | CancelReasonTitle | string | Display text | optional | |
| | Colour / OrderNum / IsActive | — | Display/ordering/lifecycle | optional | |
| **Holiday** (table `appointmentsholidays`) | HolidayId | int (PK) | Identity | required | |
| | Date | DateTime | Holiday date | required | |
| | Title / Description | string | Display info | optional | |
| **FreeTimeSearchContext** (request shape, not persisted) | PersonIds | IList\<int\> | Who to search for | required | |
| | SearchMethod | eFreeTimeSearchMethod | FindFirstAvailablePerson / FindForEveryoneAtTheSameTime | required | |
| | SearchStartDateTime / SearchEnd | DateTime / TimeSpan | Search window | required | |
| | SearchAppointmentDuration | TimeSpan | Slot size | required | 0 defaults to 60 min |
| | RecurringRules | IList\<FreeTimeSearchRecurringRule\> | Day-of-week/time constraints | optional | |
| **AppointmentRecurringInfo** (request/response shape) | Appointments | List\<RecurringAppointment\> | Instances in the set | required | `RecurringAppointment : BaseBasicAppointment` |
| | MasterGroupCode | int | The set's group code | required | |
| **RecurringInstance** (request shape) | AppointmentId | int | Existing (>0) or new (0) instance | required | |
| | StartDateTime / EndDateTime | DateTime | Instance's own window | required | |
| **RecurringInstanceSetModifyBehaviour** (request shape) | PrivateChangeBehaviour / LockedChangeBehaviour / AttendeesChangeBehaviour | eRecurringInstanceSetPropertyModifyBehaviour | Per-field apply-scope | required | see Business rule 4 |
| **PointOfContact** (= BaseExtendedAppointment) | Student / Staff | Attendee | The two parties | optional | derived from `Attendees` |
| | SessionNotesData | List\<DynamicData\> | Structured notes (cross-ref M16) | optional | |
| | PocContext | ePointOfContactContext | Normal / AutomaticSystemCreated | derived | stored in `OverrideColour` |
| **ListAppointment** (= BaseExtendedAppointment) | IsStudentsFirstApp | bool | "New patient" flag | optional | |
| | IsIn / IsConfirmed / IsNoShow | bool (derived) | See Business rule 11 | n/a | |
| **ClosedDay** (table `Availability2ItemsClosedDays`) | Availability2ItemsClosedDaysId | int (PK) | Identity | required | |
| | DateClosed | DateTime | The closed date | required | |
| | Note | string | Free-text reason | optional | |
| | Staff | PersonBase | Whose calendar is closed | required | |
| **WaitingList** (table `waitinglist`) `[CODE]` | WaitingListId | int (PK) | Identity | required | not previously documented — see Business rule 13/14 |
| | PersonId | int | Who's waiting | required | FK-by-convention to `people` |
| | AppointmentId | int | The specific booked session they're waiting for a seat on | required | FK-by-convention to `appointments` |
| | AppTypeId | int | Appointment type, default 0 | optional | generic, not workshop-specific |
| | SkippedReason | string | Why a candidate was passed over | optional | always written `''`/empty in the one traced caller — see Pain points |
| **AppointmentVirtualMeetings** (table `AppointmentVirtualMeetings`) `[CODE]` | AppointmentVirtualMeetingsId | int (PK) | Identity | required | not previously documented |
| | VirtualMeetingId / Password / StartUrl / JoinUrl | string | Zoom/Teams-style meeting identifiers | optional | |
| | HostPersonId | int | Meeting host | optional | FK-by-convention to `people` |
| | HostVideo / ParticipantVideo / JoinBeforeHost / MuteUponEntry / WaitingRoom | bool | Meeting-provider settings | optional | |
| | IsCancelled | bool | | optional | |
| **Channel** (XML-encoded Setting value, no table) | Id / Title / Description | string | Channel identity | required | |
| | Availabilities | IList\<ChannelAvailability\> | One or more bookable pools | required | |
| | OverrideBookingFilterParameters | AppointmentBookingFilterParameters | Per-channel rule-parameter override | optional | |
| **ChannelAvailability** (nested in Channel) | AvailabilityGroupId | int | Links to M06 availability schedule | required | |
| | AppTypeIdToBookWith | int | Type stamped on the resulting appointment | required | |
| | SlotSizeInMinutes | int | Bookable granularity | required | |
| | PersonCollection | IList\<ChannelPersonCollection\> | Named sub-calendars (staff lists) | optional | |
| | UseAssignedAdvisorInsteadOfPersonCollection(+OverrideCids) | bool/int[] | Per-student advisor resolution | optional | see CW-M05-044 |
| **CutoffTime** (embedded in settings) | Enabled | bool | Whether a cutoff applies | required | |
| | Amount / Interval | int / eTimeInterval | Magnitude + unit | required | |
| **AppointmentBookingFilterParameters** (computed per request) | AllowDoubleBookingStaff/Student | bool | Double-booking tolerance | required | |
| | MaxNumberOfAppointmentsInFuture/PerWeek/PerDay(+AppTypeIds) | int(+int[]) | Rule thresholds | optional | 0/null = rule disabled |
| | MaxNumberOfNoShows(+AppTypeIds) | int(+int[]) | No-show threshold | optional | |
| | CutoffTime | CutoffTime | Booking cutoff | optional | |
| | BannedExpiryDateCid | int | Dynamic-field control id for ban date | optional | 0 = banning disabled |

```mermaid
erDiagram
    APPOINTMENTS {
        int AppointmentID PK
        int AppTypeID FK
        datetime startDate
        datetime endDate
        bit cancelled
        int personID "whoadded/whoBooked"
        int groupCode "recurring set id, -1=none"
        int ExternalGroupCode "nullable, M10 external-group id"
        int ExternalId "nullable, M10 external-event id"
        int examid FK "nullable, cross-ref M08"
        int sittingid "nullable, cross-ref M08 ExamSitting"
        int CaseId "nullable, cross-ref M03"
    }
    ATTENDEES {
        int AttendeeID PK
        int PersonID FK
        int AppointmentID FK
        bit noShow
        int miscCode "In/Confirmed bit code, Business rule 11"
    }
    APPOINTMENTS ||--o{ ATTENDEES : "AppointmentID [CODE: FK_Attendees_Appointments]"
    APPOINTMENTS ||--o| APP_TYPE : "AppTypeID [CODE: FK_Appointments_AppointmentTypes]"
    APPOINTMENTS ||--o| APP_SHOW_TIME_AS_TYPE : "appcode (object-model only, no DB FK found)"
    BASE_EXTENDED_APPOINTMENT ||--|| APPOINTMENTS : "extends (adds appointmentmemos/room/cancelinfo via joins)"
    BASE_EXTENDED_APPOINTMENT ||--o| APPOINTMENT_ROOM : "room"
    APPOINTMENT_ROOM {
        int RoomId PK "= people.personid, NOT a dedicated table"
        string RoomTitle "= people.firstname [CODE: AppointmentRoomDAO]"
        string RoomDescription "= people.lastname"
        string RoomUniqueId "= people.student_no"
        string RoomInfo "= people.middlename"
    }
    BASE_EXTENDED_APPOINTMENT ||--o| APP_CANCEL_INFO : "cancelinfo (table appointmentcancelledreason)"
    APP_CANCEL_INFO ||--o| APP_CANCEL_REASON : "cancelreasonid [CODE: FK_AppointmentCancelledReason_Appointments_cancelreason]"
    APP_CANCEL_REASON ||--o| APP_CANCEL_REASON_GROUP : "group"
    APP_TYPE ||--o| APP_TYPE_GROUP : "appointmentTypeGroupID [CODE: FK_AppointmentTypes_AppointmentTypeGroups]"
    CALENDAR_APPOINTMENT ||--|| BASE_EXTENDED_APPOINTMENT : "extends (AppointmentsCalendar.Appointment)"
    CALENDAR_APPOINTMENT ||--o{ APPOINTMENT_ICON : "icons [CODE: FK_AppointmentIcons_Appointments]"
    LIST_APPOINTMENT ||--|| BASE_EXTENDED_APPOINTMENT : "extends"
    POINT_OF_CONTACT ||--|| BASE_EXTENDED_APPOINTMENT : "extends (fixed 1hr slot)"
    RECURRING_APPOINTMENT ||--|| APPOINTMENTS : "extends"
    RECURRING_APPOINTMENT }o--|| APPOINTMENT_RECURRING_INFO : "set (groupcode)"
    APPOINTMENT_RECURRING_INFO ||--o| RECURRING_INSTANCE_SET_MODIFY_BEHAVIOUR : "per-edit, not persisted"
    CHANNEL ||--o{ CHANNEL_AVAILABILITY : "availabilities (XML setting, not a table)"
    CHANNEL_AVAILABILITY }o--o{ PERSON_BASE : "underlying staff"
    CLOSED_DAY ||--|| PERSON_BASE : "staff"
    FREE_TIME_SEARCH_CONTEXT }o--o{ PERSON_BASE : "personids (request shape)"
    WAITING_LIST {
        int WaitingListId PK
        int personid FK
        int appointmentid FK "the full session someone is waiting for"
        int apptypeid "generic, not workshop-specific"
        datetime dateadded
        string skippedreason "write-only in practice, see Business rule 13"
    }
    APPOINTMENTS ||--o{ WAITING_LIST : "appointmentid [CODE: table dbo.waitinglist, no DB-level FK found]"
    WAITING_LIST ||--o| PER_WAITING_LIST_DYNAMIC_DATA : "personid+appointmentid [CODE: MainInfoWL/OtherInfoWL/DateTimeInfoWL/ImageInfoWL, eDynamicFormType.PerWaitingList=210]"
    APPOINTMENT_VIRTUAL_MEETINGS {
        int AppointmentVirtualMeetingsId PK
        int FK_AppointmentId FK
        string VirtualMeetingId "nullable"
        string JoinUrl "nullable"
        string StartUrl "nullable"
        int FK_HostPersonId "nullable FK to people"
        bit WaitingRoom
        bit IsCancelled
    }
    APPOINTMENTS ||--o| APPOINTMENT_VIRTUAL_MEETINGS : "FK_AppointmentId [CODE: FK_appointmentvirtualmeetings_appointmentid] — 0 rows live, see Business rule 14"
```

### Entity <-> table mapping

Confirmed against the live schema export (`FeatureMap/data-model/db-export/`), not just the decompiled C#:

| Entity | Table(s) | PK | Notes |
|---|---|---|---|
| BaseBasicAppointment / BaseExtendedAppointment / CalendarAppointment / ListAppointment / RecurringAppointment / PointOfContact | `dbo.appointments` | `AppointmentID` | One physical table backs every appointment "subtype" in this module; `apps` (view) is a read-only convenience join of `appointments`+`attendees`+`appointmenttypes`+`appointmenttypegroups`+`people` — confirmed trivial, not a second concept. `[CODE: view dbo.apps]` |
| Attendee | `dbo.attendees` | `AttendeeID` | FK `AppointmentID`→`appointments`, FK `PersonID`→`people`. `[CODE]` |
| AppType | `dbo.appointmenttypes` | `AppTypeID` | FK `appointmentTypeGroupID`→`appointmenttypegroups`. `[CODE]` |
| AppointmentRoom | **no dedicated table** — `dbo.people` | `personid` | Confirmed via `AppointmentRoomDAO`/`BaseAppointmentDAO`/`TestBookingDAO`: `RoomId=personid`, `RoomTitle=firstname`, `RoomDescription=lastname`, `RoomUniqueId=student_no`, `RoomInfo=middlename`. Resolves Open question 4 — there is no `AppointmentRoom`/`Rooms` table anywhere in the live schema (confirmed by grepping every table name for "room": the only hit is the unrelated, 0-row `AccommodationsRooms`). This is the exact same "a resource is a `people` row with its name columns repurposed" pattern M06 documents for `Seat`/rooms-as-people — now confirmed to also apply one layer up, at the generic `AppointmentRoom` level M05 itself defines. `[CODE]` |
| AppCancelInfo / AppCancelReason / AppCancelReasonGroup | `dbo.appointmentcancelledreason`, `dbo.cancelreason` | `appointmentid` (1:1 with appointments) / `cancelreasonid` | `[CODE]` |
| Holiday | `dbo.appointmentsholidays` | `HolidayId` | `[CODE]` |
| ClosedDay | `dbo.Availability2ItemsClosedDays` | `Availability2ItemsClosedDaysId` | Cross-ref M06 table family. `[CODE]` |
| *(new, not previously documented)* WaitingList | `dbo.waitinglist` | `WaitingListId` | See new Business rule 13/14 and Features below — a real, end-to-end-wired general appointment waitlist, **not** workshop-specific despite living next to M07 in the schema. `[CODE: table dbo.waitinglist]` |
| *(new)* Per-waiting-list dynamic data | `dbo.MainInfoWL`/`OtherInfoWL`/`DateTimeInfoWL`/`ImageInfoWL` | — | `eDynamicFormType.PerWaitingList=210`, keyed by PersonId+AppointmentId (cross-ref M16); holds a waitlisted person's dynamic-form answers until they're promoted, at which point they're copied into the live `*pa` per-appointment tables and the `*wl` rows are abandoned (no delete was found — see Pain points). `[CODE]` |
| *(new, not previously documented)* AppointmentVirtualMeetings | `dbo.AppointmentVirtualMeetings` | `AppointmentVirtualMeetingsId` | See new Business rule 14. `[CODE: table dbo.AppointmentVirtualMeetings]` |

## Statuses and state machines

**`eAppointmentChangeLogEntryType`**: `Unknown`, `Added`, `Deleted`, `Modified`. (Consumed by M21's audit log —
cross-referenced only, not re-diagrammed here.) `[CODE]`

**`eHowModifiedCode`**: `Unknown`, `InsertUpdate`, `Delete`. (Also M21.) `[CODE]`

**`eAppointmentModifiedItemType`** (`[Flags]`): `None`=0, `DateTime`=1, `AppType`=2, `Cancelled`=4, `Locked`=8,
`Private`=16, `SubTitle`=32, `Attendees`=64, `Room`=128, `Location`=256, `ShowTimeAs`=512, `Memo`=1024,
`Icons`=2048, `TestInfo`=4096, `WorkshopInfo`=8192, `ExtraAttendeesCount`=16384, `NoShow`=32768,
`RecurringInfo`=65536, `MainAppointment`=131072 — passed to the audit log (M21) to say *which* fields changed
on a given update. `[CODE]`

**`eAppointmentPart`** (`[Flags]`): `None`=0, `DateTimeAndDuration`=1, `RecurringGroupCode`=2 — selects which
narrow field(s) `UpdateAppointmentParts` touches. `[CODE]`

**`eFreeTimeSearchMethod`**: `FindFirstAvailablePerson`, `FindForEveryoneAtTheSameTime`. `[CODE]`

**`eAppointmentPermissionRestriction`**: `Unknown`, `PrivateNotInAttendeesOrBooker`, `LockedNotInAttendeesOrBooker`,
`UserNotAllowedToViewStudents`, `ExternalAppointmentReadOnly`, `UserNotAllowedToModifyAppointments`,
`UserNotAllowedToModifyAppointmentsWithNoAppType`, `UserNotAllowedToModifyAppointmentsCutoffPassed`,
`UserNotAllowedToDeleteAppointments`, `UserNotAllowedToDeleteAppointmentsTheyDidntCreate`,
`UserNotAllowedToViewOthersSchedules`. Each value carries (via attribute) one of three results and a
human-readable message (see next enum). `[CODE]`

**`eAppointmentPermissionRestrictionResult`**: `NotAllowedToModifyOrDelete`, `NotAllowedToView`,
`NotAllowedToDelete`. `[CODE]`

**`eAvailabilityCode`**: `Empty`, `AtLeastOneAvailable`, `Full`, `ClosedDay` — per-day status used by
`LoadSingleDayAvailabilityStatusesByUser` to colour-code a mini-calendar. `[CODE]`

**`ePointOfContactContext`**: `Normal`, `AutomaticSystemCreated`. `[CODE]`

**`eRecurringInstanceSetPropertyModifyBehaviour`**: `Default`, `ApplyChangeToAllAppointmentsInSet`,
`ApplyChangeToPrimaryAppointmentOnly`. `[CODE]`

**`eStudentAppointmentBookingRuleAppliesTo`** (the four rule-execution phases, in the order they run):
`Unknown`, `MinStudent`, `MinDateOfAppointment`, `MinStartEndOfAppointment`, `MinStaffToBookWith`. `[CODE]`

**`eStudentAppointmentBookingRuleType`** (ten values, each attributed with its phase and implementing-class
name): `Unknown`→(none), `MaxNumberInFuture`→MinDateOfAppointment, `MaxNumberInAWeek`→MinDateOfAppointment,
`MaxNumberPerday`→MinDateOfAppointment, `MaxNumberOfNoShows`→MinStudent, `CheckCutoffTime`→MinStartEndOfAppointment,
`CheckStudentDoubleBooked`→MinStartEndOfAppointment, `CheckStaffDoubleBooked`→MinStaffToBookWith,
`CheckStudentBanned`→MinStudent, `CheckValidDateTime`→MinStartEndOfAppointment (**but see Business rule 8 — the
implementing class actually reports `MinStudent`**). `[CODE]`

**`eTimeInterval`**: `Days`=1, `WeekDays`, `Months`, `Years` (each tagged `[TimeInterval(true)]`, i.e.
date-granularity), `Minutes`, `Hours` (each tagged `[TimeInterval(false)]`, i.e. time-granularity) — the unit
for a `CutoffTime.Amount`. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> Scheduled : CreateAppointment
    Scheduled --> Tentative : MarkAppointmentTentative
    Tentative --> Scheduled : UnMarkAppointmentTentative
    Scheduled --> Cancelled : CancelAppointment
    Tentative --> Cancelled : CancelAppointment
    Cancelled --> Scheduled : UnCancelAppointment
    Scheduled --> Deleted : DeleteAppointment
    Cancelled --> Deleted : DeleteAppointment
    Deleted --> Scheduled : RecoverDeletedAppointment
```
`[CODE]` — note this is a state machine *reconstructed from the operations available*, not an explicit status
column: `IsCancelled`/`IsTentative` are independent booleans in the data, and "Deleted" is a hard delete with a
separate archive/recovery path (cross-ref M21), not a status value.

## Workflows

**Student self-service booking:**
```mermaid
sequenceDiagram
    participant S as Student (web)
    participant ABS as AppointmentBookingStudentManager
    participant Rules as StudentAppointmentBookingRuleFactory
    participant AM as AppointmentManager

    S->>ABS: GetActiveChannelsForStudent
    ABS-->>S: Channel list (from XML settings)
    S->>ABS: LoadAvailabilityForChannel(channel, date range)
    ABS-->>S: Bookable slots (holiday/cutoff filtered)
    S->>ABS: TryToBookStudentAppointment(channel, slot)
    ABS->>Rules: ExecuteBookingFilters(MinStudent) — banned? no-show count?
    Rules-->>ABS: pass/fail
    ABS->>Rules: ExecuteBookingFilters(MinDateOfAppointment) — max/day,week,future
    ABS->>Rules: ExecuteBookingFilters(MinStartEndOfAppointment) — cutoff, valid time, student double-booked
    ABS->>ABS: re-confirm slot still available
    loop for each candidate staff on the slot
        ABS->>Rules: ExecuteBookingFilters(MinStaffToBookWith) — staff double-booked?
        alt passes
            ABS->>AM: CreateAppointment / CreateAppointmentEnsureUsersNotDoubleBooked
            AM-->>ABS: AppointmentId
            ABS-->>S: Booked
        else fails
            Note over ABS: try next candidate staff
        end
    end
```

**Staff creates/modifies/cancels an appointment (calendar):**
```mermaid
flowchart TD
    A[Staff opens calendar: RadScheduler] --> B[IAppointment.LoadAppointmentsAndAvailability]
    B --> C[Appointments + availability + holidays + course timetable merged]
    C --> D{Action}
    D -->|New slot| E[CreateAppointment]
    D -->|Edit existing| F{Caller allowed?}
    F -->|No| G[eAppointmentPermissionRestriction returned, action blocked in UI]
    F -->|Yes| H[UpdateAppointment / UpdateAppointmentDateAndTime / UpdateAppointmentParts]
    D -->|Cancel| I[CancelAppointment: sets IsCancelled + AppCancelInfo]
    D -->|Delete| J[DeleteAppointment: cascading hard delete]
    E --> K[AppointmentLogManager.LogAppModifications — M21]
    H --> K
    I --> K
    J --> K
```

**Editing a recurring series (one instance vs. whole set):**
```mermaid
flowchart TD
    A[Staff edits an appointment that is part of a recurring group] --> B{Edit scope chosen in UI}
    B -->|Whole series| C[UpdateRecurringAppointmentInstances with Default/ApplyChangeToAllAppointmentsInSet]
    B -->|This instance only, for Private/Locked/Attendees| D[Same call, with ApplyChangeToPrimaryAppointmentOnly for that field]
    C --> E[Common fields propagated to every instance; gated fields also propagated]
    D --> F[Common fields propagated to every instance; Private/Locked left untouched via SQL COALESCE, Attendees skipped via a C# if instead]
    E --> G[Instances no longer in the set are deleted; new ones created]
    F --> G
    G --> H[UpdateRecurringAppointmentAttendees notifies desktop client of affected instances]
```

## Notifications and documents

This module does not send student/staff email itself for ordinary appointment create/cancel — that is M09's
subject (reminder emails keyed off `AppointmentsReminder`, triggered separately and out of scope here). What
this module *does* own:
- **Desktop client push notifications.** `UpdateRecurringAppointmentAttendees` returns a list of
  `AppointmentForNotification` (appointment id, start/end, merged attendee ids) specifically so a connected
  WinForms desktop client can raise `AppointmentNotificationManager.OnCalendarRefreshRequired`/
  `OnCheckIfAlreadyBookingNewAppointmentSlot` over its duplex WCF callback channel — a same-second "someone
  else changed/booked this" warning, not an email. `[CODE]` `Common.ClientManager.Notifications.
  AppointmentNotifications.AppointmentNotificationManager`
- **Point-of-contact capture of real emails.** `SaveEmailAsPointOfContact` persists a staff member's email
  (and its attachments, via the document store) as a point-of-contact record when dragged onto a student —
  this module is the *destination* of that capture, not an email sender. `[CODE]`
- **Print document generation.** `PrintMedicalCalendar`/`GenerateMedicalCalendarDocumentPrintItems` builds a
  structured print document (not a PDF/Word file itself — a `DocumentPrintItem` sequence consumed by M17's
  rendering pipeline) summarizing a date range's appointments per staff book. `[CODE]`
- **Trigger points other modules hang off of:** every create/update/cancel/delete call ends by invoking
  `AppointmentLogManager.LogAppModifications` (fire-and-forget `Task.Run`, not awaited) — this is the hook
  M21's audit trail is built on; and `AppointmentsReminder`'s eligibility (M09) is computed from the same
  `appointments` rows this module writes, though the reminder *send* mechanism lives there. `[CODE]`/`[INFERRED]`

## Permissions and settings

- **`eAppointmentPermissionRestriction`** (not a true ACL — a set of computed reasons, see Business rule 1/
  CW-M05-009) plus four `UserPermissionEnum` checks consulted directly in `LoadAppointmentsSpecialPermissions`:
  `DeleteAppointments`, `DeleteAppointmentsIDidntCreate`, `CreateModifyAppWithNoAppType`, `ModifyAppointments`,
  `ViewOthersSchedlue` [sic] (cross-ref M02 for the permission system itself). `[CODE]`
- **Hard-coded group id `10`** gates `GetAllowedAppTypeIds` when asking about someone other than yourself
  (see Business rule 10; cross-ref M02). `[CODE]`
- **Settings** (all in the single `Setting` enum, `Common.Public.Entities.Settings`), forwarded for the
  centrally-merged `settings-catalog.md`:
  - `SETTING_Appointments_DisallowCreatingEditingDeletingCutoff` (old-style per-user setting; staff edit cutoff)
  - `APPOINTMENTBOOKING_CutoffForBooking`, `APPOINTMENTBOOKING_CutoffForCancelling` (student self-service cutoffs)
  - `APPOINTMENTBOOKING_Channels`, `APPOINTMENTBOOKING_availabilitygroupidsdurations` (legacy) — the XML-encoded
    channel/availability configuration itself (see Pain points)
  - `APPOINTMENTBOOKING_maxNumApptsInFuture`, `APPOINTMENTBOOKING_MaxNumAppsPerWeek`,
    `APPOINTMENTBOOKING_MaxNumAppsPerDay`, `APPOINTMENTBOOKING_NoConsecutiveOrOverlapping`,
    `APPOINTMENTBOOKING_bannedExpiryDateCid`, `APPOINTMENTBOOKING_bannedNumDays`,
    `APPOINTMENTBOOKING_bannedNumNoshows` — the booking-rule thresholds
  - `APPOINTMENTBOOKING_EnableBookingAppointments`, `APPOINTMENTBOOKING_ReadOnlyBookingFormForFacilitators`,
    `APPOINTMENTBOOKING_ShowBookedAppointmentsOnSchedule`, `APPOINTMENTBOOKING_MakeStudentsConfirmTentativeApps`,
    `APPOINTMENTBOOKING_PreCalendarQuestionnaire` — behaviour toggles for the booking UI
  - `SETTING_UsePointsOfContact`, `SETTING_PointOfContactAppointmentTypeGroupIds`,
    `SETTING_DragAndDropEmailsRTBDestinationControlId` — point-of-contact configuration
  - `SETTING_MedicalScheduler_MedicareControlId`/`BirthDateControlId`/`PhoneControlId`/`ImportantInformationCid`
    — fields pulled into the medical-calendar print document
  - `SETTING_AssignedCounsellorCid` — the per-student advisor-assignment dynamic field used by
    "use assigned advisor instead of person collection" channels
  `[CODE]` — forwarded for `settings-catalog.md`.

## Integrations and jobs

- **M02 (Permissions)** underlies every `UserPermissionEnum`/group-id check documented above. `[CODE]`
- **M06 (Availability, rooms, resources)** supplies the `AvailabilitySchedule`/`AvailabilitySchedule2` data this
  module merges into the calendar feed and channel-booking slots; `AvailabilityGroupId` is the join key.
  `[CODE]`
- **M07 (Workshops)** reuses this module's recurring-instance engine (CW-M05-043) and the generic
  cancel-attendee path (CW-M05-005). `[CODE]`
- **M08 (Test/exam booking)** reuses `AppType.IsTestOrExam` and the same `appointments` table; this module's
  `AppointmentManager`/`BaseAppointmentManager` is the shared chassis underneath M08's own booking engine.
  `[INFERRED]` (not traced in this pass — M08's scope)
- **M09 (Reminders)** reads this module's appointment rows to decide reminder eligibility; the send mechanism
  is entirely M09's. `[CODE]`/`[INFERRED]`
- **M10 (Calendar sync)** is the consumer of `UpdateAppointmentExternalId`/
  `LoadBasicAppointmentInformationByUserAndDateRange` (CW-M05-012/013) — the only two points where this module
  exposes a seam for external Exchange/Google sync; see the module-fit decision above for why the rest of
  `AppointmentsCalendar` stays here. `[CODE]`
- **M11 (Courses)** supplies the `LookupTimetableItem`/`LookupCourse` data merged into
  `LoadAppointmentsAndAvailability`'s `TimetableItems` output. `[CODE]`
- **M16 (Dynamic forms)** backs point-of-contact session notes, the booking-ban date field, and the
  assigned-advisor lookup. `[CODE]`
- **M17 (Documents/mail merge)** renders the `DocumentPrintItem` sequence from `PrintMedicalCalendar`.
  `[CODE]`
- **M21 (Audit)** is the destination of every `AppointmentLogManager.LogAppModifications` call fired from this
  module. `[CODE]`
- No background job in this module's own code was found (the fast-load cache refresher, CW-M05-024, has no
  WCF contract or located scheduler entry — flagged as `[NEEDS-HUMAN]` below).

## DB objects referenced

(Also forwarded for the centrally-merged `db-objects-referenced.md`.)

**Tables:** `appointments` (main row for every appointment subtype — calendar, list, recurring instance, point
of contact; confirmed live columns include `ExternalGroupCode`/`ExternalId` [nullable int] — the field M10's
`UpdateAppointmentExternalId` writes, `examid`/`sittingid` cross-ref M08, `CaseId` cross-ref M03), `attendees`,
`appointmentmemos`, `appointmentcancelledreason`, `cancelreason` (cancel reasons),
`appointmenttypes`, `appointmenttypegroups`, `appointmenticons`, `appointmenticoninfo`, `appointmentshowtimeas`,
`appointmentsholidays`, `appointmentsmodifieddates`, `recurringschedule` (legacy, migrated into
`appointmentsholidays` by `ConvertOldRecurringScheduleToHoliday`), `Availability2Items`,
`Availability2ItemsClosedDays`, `availability2marker`, `appointmentcourses` (read-only join into M11 timetable),
`appointmentworkshops` (read/write join into M07), `accommodationstest`/`examfiles`/`exams`/`examsitting`
(read-only joins into M04/M08), `perappdata2`/`maininfopa`/`otherinfopa`/`imageinfopa`/`datetimeinfopa`
(per-appointment dynamic-form data, owned by M16), `archive_appointments`/`archive_attendees`/
`archive_appointmentMemos`/`archive_appointmentCourses`/`archive_appointmentWorkshops`/
`appointmentsdeleteddates`/`AppointmentNotesArchive` (deleted-appointment recovery snapshots, owned by M21),
`people`/`peoplegroups`/`Groups` (read-only joins into M01/M02), `lucourses`/`lucoursedata`/
`lucoursealternatecontact` (read-only joins into M11), `dynamiccontrols`/`dynamicscreencontrols`/`screens`
(read-only joins into M16). **Confirmed via the Phase 4 DB export, not previously documented:** `waitinglist`
(+`MainInfoWL`/`OtherInfoWL`/`DateTimeInfoWL`/`ImageInfoWL`) — see Business rule 13; `AppointmentVirtualMeetings`
— see Business rule 14; `miscsafedate` (generic datetime key/value store; holds exactly 1 row live, consistent
with it being the single `AppFastLoadCutoffDate` key read by `LoadAppointments`/`LoadAppointmentsFastLoad`,
below); the whole parallel **"FastLoad" shadow-table family** behind CW-M05-024 —
`AppointmentsFastLoad`/`AttendeesFastLoad`/`AppointmentMemosFastLoad`/`AppointmentIconsFastLoad`/
`AppointmentWorkshopsFastLoad`/`AppointmentCoursesFastLoad`/`ExamsFastLoad` — confirmed **live but only
lightly/unevenly populated**: `AppointmentsFastLoad`=254 rows, `AttendeesFastLoad`=297, `AppointmentMemosFastLoad`=216,
`AppointmentIconsFastLoad`=2, but `AppointmentWorkshopsFastLoad`/`AppointmentCoursesFastLoad`/`ExamsFastLoad`=**0**
— the base appointment cache is real and current, but the workshop/course/exam side-tables of that same cache
never get refreshed, so a fast-loaded workshop or course-linked appointment would silently read back without
its workshop/course detail. `[CODE]` Two further tables were found (via FK scan) that are schema-only/dead and
worth a one-line record rather than a feature write-up: `OnlineAppBookingAppTypeCounsellorMatching`
(personid+apptypeid) and `web_counsellingbooking_studentallowedapptypes` (counsellorpid+personid+apptypeid) —
both 0 rows, no C# caller found anywhere — look like an earlier, normalized predecessor of today's
XML-settings-blob `Channel`/`ChannelAvailability` config (Pain points item 1), abandoned in its favour.
`[CODE]`

**Views:** `apps` — confirmed trivial convenience view (`appointments` LEFT JOIN `attendees`/`appointmenttypes`/
`appointmenttypegroups`/`people`), not a second concept. `[CODE: view dbo.apps]` `AppointmentLastModifiedDate`
— `SELECT appointmentid, MAX(datemodified) FROM appointmentsmodifieddates GROUP BY appointmentid`; trivial, but
consumed by M10's sync-load procedures (cross-ref M10). `[CODE: view dbo.AppointmentLastModifiedDate]`
`DeletedAppointments` — backs CW-M05-007/`LoadDeletedAppointmentById`; confirmed to read
`archive_appointments`/`archive_attendees`/`archive_AppointmentMemos`/`AppointmentNotesArchive` (M21-owned
archive tables) joined back to live `AppointmentTypes`/`CancelReason`/`AppointmentShowTimeAs` (joined via
`ast.extraiconid=a.appcode` — confirms the tentative/show-time-as app-code join key referenced in Business
rule 6) and `People`, filtered to `auditaction='DEL'`. `[CODE: view dbo.DeletedAppointments]`
`caching_AccommodationsModified` — investigated per the task brief's M04/M05 boundary question: this view is
entirely about `archive_MainInfoAccommodationPS`/course-accommodation data with no appointment involvement at
all — **it belongs to M04, not M05**; noted here only, not built out. `[CODE: view dbo.caching_AccommodationsModified]`

**Functions:** `ActiveClients` and `ChangedDeletedApps` — investigated per the task brief's M05/M07 (and
M05/M21) boundary questions. Both are confirmed **vendor-shipped "user functions"** (their own defining
comments, preserved verbatim in `Common.Core.Updates/Resources/UpdateResources.resx`'s idempotent
`IF NOT EXISTS...CREATE FUNCTION` schema-update script, say so: `ActiveClients` = "user function to determine
which pids are active clients within the specified date range" over `people`/`peoplegroups` `GroupID=1`
(`eCoreGroup.Students`) and `appointments`/`attendees`; `ChangedDeletedApps` = "user function to retrieve a
list of all appointmentids that have been modified since a specified date" over `appointmentsmodifieddates`).
**Neither has any caller anywhere in the traced C# source** (repo-wide grep, zero hits in both `*.cs` and the
update-resource text beyond their own definitions) — they are not called by M05's own managers, by M07, or by
M10's sync engine (which reimplements equivalent logic as its own inline SQL instead, see M10's Business rule
5). They read like prebuilt building blocks exposed to the ad hoc Reports engine (M18), not business logic
owned by this module or M07. This resolves the M05/M07 boundary question: **neither module owns them.**
`[CODE]`

**Stored procedures:**
- `LoadAppointments` — confirmed as the actual read-path proc behind `IAppointment.LoadAppointments`/the
  calendar grid read (not previously confirmed by object name). Its body shows the fast-load **read-time**
  decision explicitly: it reads the single cutoff value `(SELECT TOP 1 safevalue FROM miscsafedate WHERE
  safekey='AppFastLoadCutoffDate')` and, if the query's start date is on/after it, delegates entirely to
  `LoadAppointmentsFastLoad` (reading the FastLoad shadow tables above); otherwise it joins the live tables
  directly. This is the companion, previously-unconfirmed *read* half of CW-M05-024 (`RefreshAppointmentFastLoadTables`/
  `sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate` is the *write* half that rolls the cutoff forward). `[CODE:
  proc dbo.LoadAppointments]`
- `LoadAppointmentsFastLoad` — the FastLoad-table-only counterpart called by the above. `[CODE: proc
  dbo.LoadAppointmentsFastLoad]`
- `sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate` — `AppointmentFastLoadDAO.RefreshAppointmentFastLoadTables`
- `sp_Calendar_AllowedAppointmentsToEditFromRecurringSet` —
  `RecurringAppointmentDAO` / `IRecurringAppointment.LoadAppointmentsInARecurringSetWithPermissionsToEditForASpecificUser`

A third, undocumented proc, bare `LoadAppointmentsSync` (no `sp_` prefix, distinct from M10's own
`sp_AppSync_LoadAppointmentSync(s)`), was found with a near-identical shape (same join list, same
point-of-contact exclusion filter) but **no caller found anywhere in this decompile** and a create date
(2013-04-05, one later edit 2015-05-06) that predates M10's properly-namespaced sync procs (created
2015-10-29) — almost certainly an abandoned early prototype of the sync load query, superseded before this
decompile's code was written and never dropped. Cross-ref M10, which owns the sync domain. `[CODE]`/`[INFERRED]`

All other data access in this module's scope is inline ad-hoc SQL through `Databases.DatabaseLayer`, following
the dominant pattern noted in `00-assembly-map.md`. `[CODE]`

## UI entry points

(Layout = `[NEEDS-HUMAN]` for all rows — only code-behind/control classes are confirmed here.)

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/ctrls/Staff/Calendar/ctrls_Staff_Calendar_CtrlStaffCalendar` | Staff | Main staff calendar, a Telerik `RadScheduler` bound to `AppointmentsCalendar.Appointment`; handles create/edit/cancel/recurring-edit-scope prompts. `[CODE]` |
| `ClockWorkWeb/ctrls/Staff/Calendar/ctrls_Staff_Calendar_CtrlAppointmentEdit` | Staff | The appointment edit panel/dialog launched from the calendar. `[CODE]` |
| `ClockWorkWeb/ctrls/Staff/Calendar/ctrls_Staff_Calendar_CtrlStaffCalendarListView` | Staff | The List-view alternative to the calendar grid (backs `IListAppointment`). `[CODE]` |
| `ClockWorkWeb/staff/schedule/staff_schedule_StaffCalendar`, `staff_schedule_StaffCalendarList` | Staff | Page hosts for the two calendar/list controls above. `[CODE]` |
| `ClockWorkWeb/ctrls/Common/ctrls_Common_CtrlCalendarSingleDayNavigator` | Staff | Shared day-navigation widget reused by the calendar screens. `[CODE]` |
| `ClockWorkWeb/user/appt/user_appt_book` | Student | Self-service booking landing page — `LoadAvailability`/`GetAvailableFors` AJAX `WebMethod`s drive the channel/slot picker; stores the in-progress selection in session state under `AppointmentBookingCalendarContext_*` keys. `[CODE]` |
| `ClockWorkWeb/user/appt/bookfrm` | Student | The booking confirmation form (pre-calendar questionnaire options, final submit). `[CODE]` |
| `ClockWorkWeb/user/appt/avfeed` | Student | A feed endpoint supporting the booking calendar widget (not opened in depth this pass). `[NEEDS-HUMAN]` |
| `ClockWorkWeb/user/appt/user_appt_bookList` | Student | List-style alternative to the calendar picker. `[NEEDS-HUMAN]` (not opened in depth) |
| `ClockWorkWeb/ctrls/MyUpcomingAppointmentsControl`, `ClockWorkWeb/user/misc/user_misc_MyUpcomingAppointments` | Student, Staff | "My upcoming appointments" widget/page, with cancel action wired to mail-merge/email (cross-ref M09/M17). `[CODE]` |
| `ClockWorkWeb/ctrls/appt/ctrls_appt_CtrlAppointmentMultiChooser` | Staff | Multi-select appointment picker control used elsewhere in the app. `[CODE]` |
| `ClockWorkWeb/ctrls/ctrls_AppointmentNotes` | Staff | Appointment notes/memo control. `[CODE]` |
| `Common.UI.Web.Appointments/Controls/CtrlAppointmentCalendar`, `CtrlUpcomingAppointments` | Staff/Student (shared toolkit) | Reusable calendar/upcoming-appointments controls referenced by the above pages. `[CODE]` |
| No dedicated point-of-contact entry page was found | Staff | Points of contact appear to be created either from the same appointment-edit surface (tagged with a POC-group app type) or via the drag-an-email-onto-a-student flow; no standalone "log a point of contact" page/control was located in this pass. `[NEEDS-HUMAN]` |

## Open questions `[NEEDS-HUMAN]`

1. **[REFINED by Phase 4 DB export]** Where/when is `AppointmentFastLoadManager.RefreshAppointmentFastLoadTables`
   (the *write*/cutoff-roll-forward half of the fast-load cache) actually invoked? Still no WCF contract,
   scheduled-job registration, or other call site was found — but the export shows the mechanism is not
   theoretical: `miscsafedate` holds exactly 1 row (consistent with being the single `AppFastLoadCutoffDate`
   key `LoadAppointments`/`sp_AppSync_LoadAppointmentsSync` both read at query time) and the base
   `AppointmentsFastLoad`/`AttendeesFastLoad`/`AppointmentMemosFastLoad`/`AppointmentIconsFastLoad` tables hold
   real (if modest, ~250-row) data — so the cache is configured and at least partially current. Its
   workshop/course/exam side-tables are at 0 rows, though (see DB objects referenced), so the refresh is at
   best partial. Still confirm with staff/IT whether this runs on a timer, on login, or via some out-of-decompile
   mechanism (same category of gap already flagged for M10's calendar sync).
2. `avfeed.cs` and `user_appt_bookList.cs` (both under `ClockWorkWeb/user/appt`) were found but not opened in
   depth — confirm what they add beyond `user_appt_book.cs`/`bookfrm.cs`. (Also note: a fourth, previously
   uncatalogued UI entry point was found in the same folder — `user_TutorSchedule_MyUpcomingAppts.cs` — which
   is where the new waiting-list promotion-on-cancel logic, Business rule 13, actually lives.)
3. No standalone "create a point of contact" staff page/control was located — confirm whether staff log points
   of contact from the ordinary appointment-edit screen (with a POC-flagged appointment type) or from some
   other screen not captured by this pass's folder scope.
4. **[RESOLVED by Phase 4 DB export]** `AppointmentRoom`'s backing table name is now confirmed: there is no
   dedicated table. `AppointmentRoomDAO`/`BaseAppointmentDAO`/`TestBookingDAO` all build it straight from
   `people` rows (`RoomId=personid`, `RoomTitle=firstname`, `RoomDescription=lastname`,
   `RoomUniqueId=student_no`, `RoomInfo=middlename`) — confirmed by the live schema, which has no table with
   "room" in its name other than the unrelated, 0-row `AccommodationsRooms`. Same pattern M06 already
   documents for `Seat`.
5. Confirm whether `SETTING_Appointments_DisallowCreatingEditingDeletingCutoff` (staff) and
   `APPOINTMENTBOOKING_CutoffForBooking`/`CutoffForCancelling` (student) are deliberately independent per
   institution, or whether UVic in practice keeps them in sync by convention.
6. Confirm with staff whether the `eStudentAppointmentBookingRuleType.CheckValidDateTime` mis-tagging
   (Business rule 8) has ever caused an observed symptom, or whether it's purely latent.
7. `IPointOfContact`'s six operations and `IListAppointment`'s `Availability2Marker` operations were mapped
   from the contract + manager layer only; the corresponding DAO SQL text for `PointOfContactDAO` and
   `Availability2MarkerDAO`-equivalent was not read line-by-line in this pass — spot-check against the Phase 4
   DB export for any business logic hiding in that SQL.
8. **[NEW]** Was the general waiting-list feature (`APPOINTMENTBOOKING_useWaitingList`, Business rule 13) ever
   turned on at this institution, or anywhere else? It is fully built, correctly wired end-to-end (join →
   eligibility re-check → FIFO promotion → dynamic-form carry-over), and reachable from both the web and the
   legacy desktop-API layers, yet the live DB shows 0 rows in `waitinglist` and all four of its dynamic-form
   shadow tables. Confirm with staff whether this was deliberately never adopted, or whether a rebuild should
   still carry it forward as a wanted-but-unused feature.
9. **[NEW]** Was `AppointmentVirtualMeetings` (Business rule 14) ever wired up on the client/UI side in a
   version of the product not captured by this decompile? Its schema is fully Zoom/Teams-shaped but zero rows
   exist and no creating/reading business logic was found anywhere in the traced source — the same "newer
   mechanism outside this decompile" pattern flagged for M10's second calendar-sync finding is worth checking
   here too.

## Pain points and improvement ideas

*(Observations from the code only — not confirmed with staff.)*

1. **Self-service booking "channels" are configured as hand-maintained XML blobs inside two Setting values**
   (`APPOINTMENTBOOKING_Channels` plus a "legacy" `APPOINTMENTBOOKING_availabilitygroupidsdurations` that is
   still merged in for durations/app-type-to-book-with), not a normalized table — `AppointmentBookingStudentDAO.
   GetAllChannels` does no database query at all, it only parses these two strings. There is no referential
   integrity between a channel's `AvailabilityGroupId` and the actual M06 availability schedule it names, and
   no UI/table in this decompile to edit the XML other than presumably a raw settings-text editor.
2. **`PointOfContact.OverrideColour` is overloaded to store `ePointOfContactContext`**, repurposing a field
   whose name and sibling usage (on every other `BaseExtendedAppointment`) is "calendar colour override." A
   schema/rebuild should give this its own column.
3. **Confirmed bug:** `StudentAppointmentBookingRuleStudentCheckValidDateTimeManager.RuleType` returns the
   wrong enum value (copy-paste from the no-show rule) — see Business rule 8. Low impact today, but a quiet
   trap for future maintenance.
4. **Free-time search is a naive single-threaded linear scan** stepping one slot-duration at a time across the
   whole search window for every call, capped at 100,000 iterations as a blunt safety valve rather than a
   calculated bound — for a long search window with a small slot size this is a lot of in-memory work per
   request, done synchronously inside the WCF call.
5. **Three nearly-identical appointment-lifecycle surfaces exist for the same underlying `appointments`
   table** — `IAppointment` (calendar), `IListAppointment` (grid), and the recurring/point-of-contact variants
   layered on `BaseAppointmentManager` — each with its own Create/Update/Cancel/Delete method names and DTOs
   that ultimately call the same handful of `BaseAppointmentDAO` methods. A rebuild could likely collapse these
   into one appointment service with view-specific projections instead of three parallel method families.
6. **The booking-rule plugin mechanism resolves manager classes by a hard-coded, namespace-qualified string**
   (`"TechnoPro.Common.Core.AppointmentsCalendar.AppointmentBookingStudentRules." + ManagerClassName + ",
   Common.Core"` via `Type.GetType` + `Activator.CreateInstance`) rather than a typed factory/DI registration —
   a rename of any rule class silently breaks the chain at runtime with no compile-time check, and (per Business
   rule 8) a rule can be registered under the wrong phase with no error either.
7. **`GetAllowedAppTypeIds`'s super-admin check is a magic number (`10`)** rather than a named constant —
   fragile if group ids are ever renumbered (cross-ref M02's permission model).
8. **The "fast load" cache (CW-M05-024) re-derives semester boundaries with hard-coded month constants (Jan 1 /
   May 1 / Sep 1)** that duplicate, without referencing, the `AcademicTerm` concept M11 already models
   properly with configurable month/day windows — another un-normalized duplication of a concept that exists
   correctly elsewhere in the system.
9. **`AppointmentNotesArchive`/`archive_*` tables exist purely to support `RecoverDeletedAppointment`**, i.e.
   this module re-implements its own narrow undo/audit mechanism alongside the general-purpose audit log
   (M21) fed by the same create/update/cancel/delete calls — two different "what happened to this appointment"
   trails for two different purposes (full recovery vs. change history) that a rebuild could likely unify.
10. **Two confirmed-dead, normalized predecessor tables for self-service booking config** —
    `OnlineAppBookingAppTypeCounsellorMatching` and `web_counsellingbooking_studentallowedapptypes` (both
    0 rows live, no C# caller found) — sit in the schema next to today's XML-blob `Channel`/`ChannelAvailability`
    settings (Pain point 1), suggesting an earlier, properly-normalized design for the same "which appointment
    types can this counsellor/student book" concept was built, abandoned, and never cleaned up before the
    current XML-blob approach was adopted. A rebuild should treat the XML-blob config as the one source of
    truth and drop both legacy tables rather than trying to reconcile them.
11. **The waiting-list "skip" path silently discards its own rejection reason** (Business rule 13) — a small
    but concrete bug: `IsUserAllowedToBook`'s out-parameter message is computed and then never used; the
    column it should populate (`skippedreason`) is always written empty.
