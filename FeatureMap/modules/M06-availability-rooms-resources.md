# M06: Availability, rooms and resources

Status: done | Sources: `Common.Public/.../Entities/AvailabilitySchedule`, `Entities/AvailabilitySchedule2`,
`Entities/Room`, `Common.Core/.../Core/AvailabilitySchedule`, `Common.ICore/ICore/AvailabilitySchedule`,
`Common.DAO(.Impl)/.../AvailabilitySchedule` (incl. `Common.DAO.Entity/AvailabilitySchedule`,
`AvailabilityTimeStorage`), `Common.Core/.../Core/Room`, `Common.ICore/ICore/Room`,
`Common.DAO(.Impl)/.../Room` (incl. `QueryStorageRoom`), `Common.Core/.../Core/AppointmentsList`
(`ListAppointmentManager`, the `Availability2*` slice only), `Common.ICore/ICore/AppointmentsList`
(`IListAppointmentManager`, same slice), `Common.DAO(.Impl)/.../AppointmentsList` (`IListAppointmentDAO`,
`ListAppointmentDAO`, `QueryStorageListAppointments`, same slice), `ClockWorkServer.Contracts`
(`IAvailabilitySchedule`, `IRoom`, and the `Availability2*`/marker operations on `IListAppointment`, plus
`DTO/AvailabilitySchedule`, `DTO/AvailabilitySchedule2`, `DTO/Room`, `DTO/Adapters/RoomAdapter`),
`ClockWorkServer.Common.Services.Impl` (`AvailabilityScheduleServiceManager`, `RoomServiceManager`,
`ListAppointmentServiceManager` — same slice), `Common.ClientManager.Core`/`.ICore`
(`AvailabilitySchedule`, `Room`, `AppointmentsList` — same slice), `Common.Rest.ClientManager.Core`
(`AvailabilitySchedule`, `Room`), `Common.Core.Mappers` (`AvailabilitySchedule`, `AvailabilitySchedule2`,
`Room`), cross-module reads of `Common.Core/.../Core/AppointmentsCalendar` (`AppointmentManager`,
`AppointmentBookingStudentManager`) and `Common.Core/.../Core/AppointmentsTestBooking`
(`AutoBooker2Manager`, `RoomManager`'s dependency on `AutoTestBookingManager`), and `ClockWorkWeb`
UI code-behind under `ctrls/Tutoring`, `user/TutoringStudents`, `user/TutoringTutors`,
`ctrls/Staff/Calendar`. |
Coverage: 26 of 26 service operations mapped — 11 on `IAvailabilitySchedule` (fully owned), 1 on `IRoom`
(fully owned), and 14 Availability2/marker-related operations carried on `IListAppointment` (shared wire
contract with M05; the appointment-CRUD/appointment-log operations on that same contract belong to M05 and
are not re-documented here). Two further DAO-level operations (`MarkAvailabilityWithAppointment`,
`LoadOverlappingAvailabilitiesWithAppointment`) are internal side effects invoked by M05's booking/cancel
logic, not separate WCF operations — covered under Business rules/Integrations instead of as features.

## Purpose

This module gives the accessibility/accommodations office two things it needs to schedule anything else:
**when is a person (or a room) open for booking**, and **what physical seats/rooms exist to book into**. It
owns two independent, concurrently-used mechanisms for recording "when" — a per-date windowed-availability
model (`AvailabilitySchedule`, "v1") and a discrete bookable-time-block model (`Availability2*`, "v2") — plus
a read-only projection of the exam-seating inventory (`Room`/`Seat*`) used to render seating charts. `[CODE]`
It does not itself decide *who* gets booked into a slot (that is M05's `IListAppointment`/booking-channel
logic) or *which room a given exam needs* (that is M08's auto-test-booking engine) — this module supplies the
raw availability/seat data both of those consume. `[CODE]`/`[INFERRED]`

## Actors and roles

- **Staff (general)** — defines their own v1 availability windows (used, among other things, as a background
  layer when the combined appointment+availability calendar DTO is built) and, where wired up, v2 time-blocks
  on the scheduling grid. `[CODE]` (`AvailabilityScheduleServiceManager`, `ListAppointmentServiceManager`)
- **Tutor** (M13) — the only **confirmed web-UI actor** for v1: sets/clears their own per-date availability
  windows, scoped to a dedicated "Tutor" `AvailabilityGroup`, from the student- and tutor-facing Tutoring
  pages. `[CODE]` (`ClockWorkWeb/ctrls/Tutoring/**`, `user/TutoringTutors/**`)
- **Student/Tutee** (M13) — reads a tutor's *unbooked* v1 availability (already net of their existing booked
  appointments) to self-book a tutoring session. `[CODE]` (`user_TutoringStudents_book.cs`)
- **System/auto-booker** (M08's `AutoBooker2Manager`) — reads a room's v1 availability (rooms are modelled as
  people, see Business rule 1) as one of the constraints when automatically assigning an exam sitting to a
  room. `[CODE]`
- **System/booking channel** (M05's `AppointmentBookingStudentManager`) — reads a staff/resource v1
  `AvailabilityGroup`'s unbooked windows to compute what a student-facing self-service "channel" can offer.
  `[CODE]`
- **Staff (scheduling grid)** — the only confirmed actor for v2 is reached through
  `Common.ClientManager.Core` (the WCF "through-server" client-manager layer used by the WinForms desktop
  client), not through any web-tier code found in this decompile — see Open questions. `[CODE]`/`[NEEDS-HUMAN]`
- **Exam-seating UI** (intended actor, no confirmed consumer) — would read `IRoom.LoadAllSeats` to render a
  seating chart grouped by exam type/campus/seat group; no such screen was found in the web or available
  WinForms projects — see Pain points. `[CODE]`/`[NEEDS-HUMAN]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M06-001 | Define availability windows for a specific date | Staff, Tutor | Given a person+`AvailabilityGroup` context and one date, add one or more start/end time windows; if any proposed window overlaps a window already on that date, the whole add is reported per-window as a conflict rather than silently merged, and the caller can choose to abort the whole batch if any window fails. | `[CODE]` `IAvailabilitySchedule.AddAvailabilityTimesByContextAndDate`, `AvailabilityScheduleManager.AddAvailabilityTimesByContextAndDate` | [CODE] |
| CW-M06-002 | Apply the same set of time windows across many dates in one call | Staff, Tutor | Repeats CW-M06-001 once per date in a supplied date list, accumulating all per-date results into one combined result — this is how a UI can offer "apply this weekly pattern to these 10 dates" even though nothing is stored as a recurring rule (see Business rule 2). | `[CODE]` `IAvailabilitySchedule.AddAvailabilityDatesAndTimesByContext`, `AvailabilityScheduleManager.AddAvailabilityDatesAndTimesByContext` | [CODE] |
| CW-M06-003 | Delete one specific availability window | Staff, Tutor | Removes exactly the window matching a given date+start/end time for a context; if no exact match exists, reports `InvalidParametersItemNotFound` rather than silently no-opping. | `[CODE]` `IAvailabilitySchedule.DeleteAvailabilityTimeByContext` | [CODE] |
| CW-M06-004 | Delete many specific availability windows in one call | Staff, Tutor | Batch form of CW-M06-003 over a list of date+time pairs. | `[CODE]` `IAvailabilitySchedule.DeleteAvailabilityDatesAndTimesByContext` | [CODE] |
| CW-M06-005 | Clear all availability for an entire day (or days) | Staff, Tutor | Removes every window for a context on the given date(s) in one step — used for "I'm out all day" rather than deleting windows one at a time. | `[CODE]` `IAvailabilitySchedule.ClearAvailabilityForTheDay` | [CODE] |
| CW-M06-006 | Load a person's/room's availability windows for a date range or an explicit date list | Staff, System, M08, M13 | Two query shapes: a contiguous N-day range from a start date, or an arbitrary list of specific dates. | `[CODE]` `IAvailabilitySchedule.LoadAvailabilityItemsByContextAndDateRange(Async)`, `...ByContextAndDates` | [CODE] |
| CW-M06-007 | Load availability for many people/rooms and many `AvailabilityGroup`s at once | Staff, M05, M08 | Bulk variant scoped by a list of person ids and (optionally) a list of `AvailabilityGroup` ids, over a date range — the shape the calendar-rendering and auto-booking code actually calls, as opposed to the single-context query. | `[CODE]` `IAvailabilitySchedule.LoadAvailabilityItemsByMultipleContextsAndDateRange`, `AvailabilityScheduleManager.LoadAvailabilityForMultipleContextsAndDates(Async)` (two overloads: numDays or endDate) | [CODE] |
| CW-M06-008 | Compute *unbooked* availability by subtracting already-booked appointment slots | Student self-booking (M05/M13), System | The core slot-computation rule of v1: loads raw availability windows for a set of contexts, loads each person's non-cancelled booked appointment slots over the same range via `AppointmentManager.LoadUncancelledBookedSlots`, and for each window subtracts every overlapping booked slot (minute-by-minute, via an internal 1440-slot boolean "`TimeRange`" bitmap), re-splitting the window into the remaining free sub-ranges. This is what a self-service booking screen or an auto-booker actually needs ("when is this person *free right now*"), not just "when did they say they're generally open." | `[CODE]` `AvailabilityScheduleManager.LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRange`, inner class `TimeRange` | [CODE] |
| CW-M06-009 | List which days in a range have any availability defined | Staff, UI widgets | Returns the distinct dates (not times) on which a person has at least one window in a given `AvailabilityGroup` set — used to decorate a date picker (e.g. bold the days a tutor has set availability) without loading full time detail. | `[CODE]` `IAvailabilitySchedule.LoadDaysWithAvailability` | [CODE] |
| CW-M06-010 | Maintain `AvailabilityGroup` categories (named, coloured buckets of availability) | Staff/Admin (implied — no create/update/delete operation was found) | `AvailabilityGroup` (title, description, ARGB colour, a `Pattern` int) is the bucket every availability window belongs to — e.g. a dedicated group exists for "Tutor availability" (see Permissions/settings). Only a **load-all** operation was found; no create/update/delete operation exists anywhere in this module for the group list itself — see Open questions. | `[CODE]` `IAvailabilitySchedule.LoadAllAvailabilityGroups` | [CODE] |
| CW-M06-011 | Treat a physical exam room as a schedulable "person" for availability purposes | System (M08 auto-booking) | A room/seat is itself a row in the `people` table tagged into the `Rooms` core-group (`eCoreGroup.Rooms`, `peoplegroups.GroupID=3`), so the exact same v1 `AvailabilityScheduleContext`/`LoadAvailabilityItemsByContextAndDateRange` machinery used for staff/tutor availability is reused, unmodified, to represent "this exam room is open these hours" for the automated test-booking algorithm. | `[CODE]` `AutoBooker2Manager.GetRoomSchedule`/`IsRoomAvailable` (calls `AvailabilityScheduleManager` keyed by the room's person id), `RoomDAO.LoadAllSeats` (`peoplegroups pg ... WHERE pg.GroupID=3`), `eCoreGroup.Rooms` | [CODE] |
| CW-M06-012 | Create discrete bookable availability time-blocks (v2) | Staff (desktop-client-only, see Open questions) | Inserts one or more exact-datetime (not just time-of-day) availability blocks for a person, each optionally carrying a free-text note and an ARGB colour. A new block is **silently dropped** (not inserted, no error surfaced) if it overlaps any existing block for that person — see Business rule 5. | `[CODE]` `IListAppointment.CreateAvailabilities`, `ListAppointmentDAO.CreateAvailabilities` (`WHERE NOT EXISTS` overlap guard) | [CODE] |
| CW-M06-013 | Update / delete discrete availability time-blocks (v2) | Staff | Edits a block's start/end/colour/note, or hard-deletes it by id. Despite an `isactive` column existing on the table, delete is an unconditional `DELETE`, not a soft-delete flip — see Pain points. | `[CODE]` `IListAppointment.UpdateAvailability/DeleteAvailability` | [CODE] |
| CW-M06-014 | Free-time search and overlap queries against v2 blocks | M05 booking logic, Staff | `FreeTimeSearch` returns a person's open (not-yet-linked-to-an-appointment, active) blocks in a window; `LoadOverlappingAvailabilities` returns blocks overlapping an arbitrary window regardless of booked state; an internal, non-WCF variant (`LoadOverlappingAvailabilitiesWithAppointment`) finds blocks already linked to a specific appointment, used when that appointment is deleted (Business rule 6). | `[CODE]` `IListAppointment.FreeTimeSearch/LoadOverlappingAvailabilities`, `ListAppointmentDAO.LoadOverlappingAvailabilitiesWithAppointment` | [CODE] |
| CW-M06-015 | Load v2 blocks for calendar rendering, merged with appointments | Staff scheduling grid | Loads all v2 blocks for a set of people over N days, then merges them with that same period's appointments into one timeline shape (`ListAppointmentOrAvailability`) so a scheduling grid can show "open block," "booked block" and "appointment with no matching block" in one pass; a single-block lookup by id and an "all unique blocks with linked appointment id, across everyone" bulk query also exist. | `[CODE]` `IListAppointment.LoadAvailability/LoadAppointmentsWithAvailability/LoadAvailabilityById`, `ListAppointmentDAO.LoadUniqueAvailabilitiesForAllPeopleWithAppointmentIds` | [CODE] |
| CW-M06-016 | Link/unlink a v2 block to the appointment booked into it | M05 booking/cancel logic (internal) | Not a standalone WCF operation: when M05 cancels or deletes a `ListAppointment`, it looks up the v2 block(s) overlapping that appointment and clears their `appointmentid` FK back to null, freeing the block for re-booking; the reverse link (setting `appointmentid`) happens as part of booking, also DAO-internal. | `[CODE]` `ListAppointmentDAO.MarkAvailabilityWithAppointment`, called from `ListAppointmentManager.DeleteListAppointment` | [CODE] |
| CW-M06-017 | Repair stale block-to-appointment links | Staff/Admin (maintenance tool) | Loads every v2 block in a window that has a non-null `appointmentid`, re-checks whether that appointment still actually overlaps the block in time, and if not, looks for a different appointment that now does overlap and re-points the link (or clears it) — a drift-correction tool, implying the link can and does get out of sync with reality during normal operation. | `[CODE]` `IListAppointment.FixAvailabilityAppointmentMappings`, `ListAppointmentManager.FixAvailabilityAppointmentMappings` | [CODE] |
| CW-M06-018 | Maintain calendar "markers" (coloured, ordered label list) | Staff (no UI consumer found) | Full CRUD (load-all, create, update, delete) over a flat, person-independent, date-independent list of `(text, ARGB colour, order number)` rows — a legend/label palette, not tied to any specific date or availability block by foreign key. No create/edit screen or any consumer of these four operations was found anywhere in `ClockWorkWeb`. | `[CODE]` `IListAppointment.LoadAvailability2Markers/CreateAvailability2Marker/UpdateAvailability2Marker/DeleteAvailability2Marker` | [CODE] |
| CW-M06-019 | Load the full exam seat/room inventory for seating-chart display | Intended: staff seating-chart UI (no confirmed consumer) | Loads every `Seat` (room/seat marked into the `Rooms` core-group), cross-references each against M08's configured midterm/final exam room+asset lists to tag a seat type (`Midterm`/`Final`/`AllRooms`), attaches the compatible assistive-technology assets (each asset carrying which accommodation types it behind-supports), expands a seat into one row per campus if it serves multiple campuses, and sorts the result by seat type → campus → parent seat group → order number → title. Result is cached in-process for 30 minutes unless the caller asks to bypass the cache. | `[CODE]` `IRoom.LoadAllSeats`, `RoomManager.LoadAllSeats` (depends on `AutoTestBookingManager.LoadAvailableAssets/LoadAvailableRooms`, M08) | [CODE] |
| CW-M06-020 | Project the seat inventory into a hierarchical tree for UI binding | Intended: a tree/forest-style seating-chart control (no confirmed consumer) | A DTO-layer adapter reshapes the flat `SeatCollectionDTO` into a `Forest<ForestSeatBaseDTO>` nested as SeatType → Campus → Seat, suitable for binding to a tree control. `SeatGroup`/`ForestSeatGroupDTO` exist as types but this adapter does not use them at all — grouping is by seat type and campus string only. | `[CODE]` `RoomAdapter.ConvertSeatCollectionToForest` | [CODE] |

## Business rules

1. **Rooms/seats are "people."** A room is a row in the `people` table joined into `peoplegroups` with
   `GroupID=3` (`eCoreGroup.Rooms`); a `Seat` row attaches seat-specific fields (`ParentSeatGroupId`,
   `Campus`, `OrderNum`) to that same person id. This is why the v1 availability engine — built for
   staff/tutor people — can be reused unmodified to represent room open-hours for auto-booking (CW-M06-011).
   `[CODE]` `RoomDAO.LoadAllSeats`, `eCoreGroup`
2. **v1 availability is stored per concrete calendar date, not as a recurring weekly pattern.** Each
   `availabilityschedule` row is keyed by `(personid, availabilitygroupid, availabilitydate)`, with the
   day's time windows compressed into a `varbinary` bitmap (`AvailabilityTimeStorage` — one bit/flag per
   minute-range boundary, not a textual list). "Repeating" availability is achieved purely at the call site
   by invoking the date-range add operation (CW-M06-002) with the same time list against many explicit
   dates — there is no server-side rule or definition object representing "every Monday 9–5." `[CODE]`
   `AvailabilityScheduleDAO.ResetAvailabilityByContextAndDate`, `AvailabilityTimeStorage`
3. **A v1 "reset" fully replaces the day, it never merges.** Adding, deleting, or clearing any window for a
   given context+date always ends in `ResetAvailabilityByContextAndDate` recomputing and rewriting the
   *entire* day's window set (insert if no row exists yet, else overwrite the stored bitmap) — the add/delete
   operations compute the new full set in C# first (checking for conflicts against the existing set) and only
   then persist it in one shot. `[CODE]` `AvailabilityScheduleManager.AddAvailabilityTimesByContextAndDate/DeleteAvailabilityTimeByContext`
4. **v1 windows within one add batch may not overlap existing windows on that date**; a conflicting proposed
   window is rejected with `eAvailabilityScheduleActionFailureReason.ConflictWithExistingSchedule` and a
   message naming the conflicting existing window(s). The `abortIfAnyProblems` flag's name is misleading: the
   actual condition (`list.All(result => failed)`) only voids the whole batch when **every** window in it
   failed — in a mixed batch, the successful windows are still persisted and `AbortedEntireProcess` stays
   `false` regardless of the flag's value. It does not mean "one bad window voids the whole batch." `[CODE]`
   `AvailabilityScheduleManager.DoTimeSpansOverlap/AddAvailabilityTimesByContextAndDate`
5. **v2 blocks enforce a stronger, silent no-overlap rule at the SQL level.** `CreateAvailabilities`' insert
   statement is itself guarded by `WHERE NOT EXISTS (… overlapping row for this person …)` — a block that
   overlaps an existing one for the same person is simply **not inserted and no error or indicator is
   returned to the caller** (contrast with v1's explicit per-window failure reporting in rule 4). `[CODE]`
   `QueryStorageListAppointments.QI_AVAILABILITY`
6. **A v2 block becomes "booked" by FK, not by flipping its own availability flag.** Booking an appointment
   into a block sets `availability2items.appointmentid` to that appointment's id (the `isavailable` column
   itself is always written `1` at insert and no code path was found that ever sets it to `0` — see Pain
   points); cancelling/deleting that appointment clears the FK back to null via
   `MarkAvailabilityWithAppointment`, making the block available again. `[CODE]`
7. **v2 queries filter "free" blocks by `appointmentid IS NULL`**, not by any available/unavailable flag —
   e.g. `FreeTimeSearch`'s underlying query explicitly requires `a.appointmentid IS NULL`. `[CODE]`
   `QueryStorageListAppointments.QS_AVAILABILITY_WITHOUT_APPOINTMENTS_BY_USERS_AND_DATE`
8. **The block↔appointment link is a best-effort cache, not a hard invariant**, which is why
   `FixAvailabilityAppointmentMappings` (CW-M06-017) exists at all: normal booking/reschedule/cancel flows can
   leave a block pointing at an appointment that no longer overlaps it in time, or leave an appointment with
   no block pointing at it; the fix routine re-derives the correct link from actual time overlap and corrects
   drift. `[CODE]`/`[INFERRED]` (existence of a repair tool implies the condition it repairs occurs in practice)
9. **No permission or role check exists in either availability contract's service-manager layer**
   (`AvailabilityScheduleServiceManager`, `RoomServiceManager`, and the Availability2 methods on
   `ListAppointmentServiceManager` are all thin pass-throughs with no authorization code); any caller that can
   reach the WCF endpoint at all can read or write any person's/room's availability. Enforcement, if any,
   relies entirely on the general login/session gate (M02). `[CODE]`
10. **The exam-room seat/asset catalogue is not this module's own master data.** `RoomManager.LoadAllSeats`
    (CW-M06-019) derives `SeatType`/`OrderNum`/`Campus` and every `SeatAsset`/`SeatAssetAccommodation`
    entirely from M08's `AutoTestBookingManager.LoadAvailableAssets/LoadAvailableRooms` (itself driven by
    Settings), re-shaping that data for display; this module owns no independent room/asset-configuration
    CRUD. `[CODE]`/`[INFERRED]`
11. **Every piece of this module already flagged "desktop-client-only, no web consumer confirmed" is also
    confirmed empty in the live production database — only v1 availability has real data.** `[CODE]` The
    Phase 4 DB export's row counts: `availabilityschedule` (v1) = **6,952 rows** (confirmed live/growing,
    consistent with it being the one confirmed end-to-end web flow — Tutoring, CW-M06 Workflows) and
    `availabilitygroup` = 26 rows (several buckets genuinely configured, not just the one Tutoring group).
    But `Availability2Items` (v2 blocks) = **0 rows**, `Availability2Marker` = **0 rows**, `Seat` = **0 rows**,
    `SeatGroup` = **0 rows**. This resolves Open question 1 and sharpens Open question 2 from "no consumer was
    found in the decompiled code" to the stronger claim: **even if a desktop-client consumer for v2
    blocks/markers or the seating chart exists outside this decompile, nobody is currently using it** — there
    is no live v2 or seat data at this installation at all. v1 (staff/tutor per-date windows) is the only
    availability mechanism with any real data behind it.

## Data model

| Entity | Field | Type | Meaning | Required | Notes |
|---|---|---|---|---|---|
| **AvailabilityScheduleContext** (v1, not a table — a key) | PersonId | int | Who/what this availability belongs to (staff, tutor, or a room's person id) | required | Alias for `Id` |
| | AvailabilityGroupId | int | Which bucket (see AvailabilityGroup) | required | Alias for `SecondId` |
| **AvailabilityGroup** (table `availabilitygroup`) | AvailabilityGroupId | int (PK) | Identity | required | |
| | Title, Description | string | Display labels | optional | |
| | ColourArgB | int | Display colour | optional | |
| | Pattern | int | Display pattern/hatch id | optional | No consumer of this specific field found beyond round-tripping it |
| **AvailabilityScheduleItemInfo** (not a table — one computed window) | DayAndTime | AvailabilityScheduleDateAndTime | The date + one time window | required | |
| **AvailabilityScheduleDateAndTime** | Date | DateTime | Calendar date (time-of-day ignored) | required | |
| | Time | AvailabilityScheduleTime | Start/end time-of-day | required | |
| **AvailabilityScheduleTime** | StartTime, EndTime | TimeSpan | Window bounds | required | |
| **AvailabilityScheduleItemsForContext** (response shape) | Context | AvailabilityScheduleContext | Echo of the query key | required | |
| | AvailabilityScheduleItems | List\<AvailabilityScheduleItemInfo\> | The resolved windows | required | |
| **AddAvailabilitiesActionResult / AddAvailabilityActionResult** (operation results, not persisted) | AbortedEntireProcess | bool | Whether a conflict aborted the whole batch | n/a | |
| | Results[].Status | AvailabilityScheduleItemActionResult | Per-window outcome | n/a | `ActionTaken` + `FailureReason` + `PublicMessage` |
| **DeleteAvailabilityActionResult** | Status, Date, Time | — | Mirrors Add's per-item result shape for deletes | n/a | |
| **Availability2Item** (v2, table `Availability2Items`) | Availability2ItemId | int (PK) | Identity | required | |
| | PersonId | int | Whose block | required | FK into `people` |
| | StartDateTime / EndDateTime | DateTime | Exact block bounds (full datetime, not time-of-day) | required | |
| | IsActive | bool | Written `true` on insert; delete is hard-delete regardless (see Pain points) | n/a | |
| | IsAvailable | bool | Always written `true`; no code path sets it `false` (see Pain points) | n/a | |
| | AvailabilityNote | Availability2Note | Optional colour+text note | optional | Not a FK to `Availability2Marker` |
| | *(db-only)* appointmentid | int? | The appointment currently booked into this block | n/a | Null = free; set by `MarkAvailabilityWithAppointment` |
| **Availability2ItemWithAppointmentId** (query-result shape) | AppointmentId | int | Non-nullable echo of the above, for the "all blocks with their linked appointment" bulk query | n/a | |
| **Availability2Marker** (table `availability2marker`) | Availability2MarkerId | int (PK) | Identity | required | |
| | MarkerText | string | Label text | required | |
| | MarkerColourArgB | int? | Display colour | optional | |
| | OrderNum | int | Sort order | optional | |
| **Availability2Note** (embedded, not its own table) | ColourArgB | int? | Colour | optional | |
| | Text | string | Note text | optional | |
| **Seat** (table `Seat`, extends `AppointmentRoom`) | RoomId | int (PK, = person id) | Identity | required | Inherited from `AppointmentRoom` |
| | RoomTitle, RoomDescription, RoomUniqueId, RoomInfo | string | Display/identity fields | optional | Inherited |
| | Campus | string | Campus label | optional | |
| | ParentSeatGroupId | int | Intended group FK | optional | No `SeatGroup` row is ever loaded/saved — see Pain points |
| | AssetIds | IList\<string\> | Ids of assets mounted at this seat | optional | |
| | SeatType | eTestExamSeatType | Midterm / Final / AllRooms, computed at load time | derived | Not stored |
| | OrderNum | int | Sort priority | optional | Derived from M08's Room.PriorityNumber |
| **SeatAsset** (not a table — derived from M08's `Asset`) | SeatAssetId | string (PK) | Identity | required | |
| | Title, Score, IsActive | — | Display/ranking fields | optional | |
| | AccommodationsBehind | List\<SeatAssetAccommodation\> | Which accommodation types this asset supports | optional | |
| **SeatAssetAccommodation** (not a table — derived from M08's `Accommodation`) | ControlId | int (PK) | Identity | required | |
| | Title, LookupText, SubText | string | Display fields | optional | |
| | Level | int | Accommodation level/tier | optional | |
| **SeatGroup** (table and DAO never found/called) | SeatGroupId, Title, PrimaryRoomPersonId, ParentSeatGroupId | — | Intended seat-grouping hierarchy | n/a | Entity+DTO+mapper exist; `SeatCollection.AllSeatGroups` is always an empty list — dead, see Pain points |
| **SeatCollection** (response shape) | AllSeatGroups | List\<SeatGroup\> | Always empty | n/a | See above |
| | AllAssets | List\<SeatAsset\> | Every asset usable at midterm or final exams | n/a | |
| | Seats | List\<Seat\> | The seat inventory, sorted | n/a | |
| **ForestSeatBaseDTO / ForestSeatTypeDTO / ForestSeatCampusDTO / ForestSeatDTO / ForestSeatGroupDTO** (DTO-only tree nodes, not entities) | Title | string | Node label | n/a | `ForestSeatGroupDTO` is defined but never instantiated by the one adapter that builds this tree |

```mermaid
erDiagram
    AVAILABILITY_SCHEDULE_V1 {
        int availabilityscheduleid PK
        int personid FK
        datetime availabilitydate
        int availabilitygroupid FK "default 1"
        binary availability "36-byte compressed time bitmap"
        binary AvailabilityBoundaries "36-byte, nullable"
    }
    AVAILABILITY_GROUP {
        int availabilitygroupid PK
        string availabilitytitle
        int colour
        int pattern "round-trips, no confirmed consumer, Open question 6"
    }
    PERSON ||--o{ AVAILABILITY_SCHEDULE_V1 : "personid [CODE: FK_AvailabilitySchedule_People]"
    AVAILABILITY_GROUP ||--o{ AVAILABILITY_SCHEDULE_V1 : "availabilitygroupid [CODE: FK_AvailabilitySchedule_AvailabilityGroup]"
    AVAILABILITY2_ITEM {
        int Availability2ItemId PK
        int personid "no DB-level FK found, convention only"
        datetime startdatetime
        datetime enddatetime
        int appointmentid "nullable; booked-into FK, M05, no DB-level FK constraint found"
        bit isactive "write-only true, Pain point 4"
        bit isavailable "write-only true, Pain point 5"
    }
    PERSON ||--o{ AVAILABILITY2_ITEM : "personid (convention only, [CODE] no FK constraint in live schema)"
    AVAILABILITY2_ITEM ||--o| APPOINTMENT : "appointmentid (booked-into, M05; convention only, no FK constraint)"
    AVAILABILITY2_ITEM ||--o| AVAILABILITY2_NOTE : "embedded"
    AVAILABILITY2_MARKER {
        int Availability2MarkerId PK
        string MarkerText
        int MarkerColourArgB
        int OrderNum
    }
    SEAT {
        int PersonId PK "= people.personid, Rooms core-group"
        int ParentSeatGroupId "nullable; [CODE] no DB-level FK to SeatGroup found either"
        string Campus
        int OrderNum
    }
    SEAT_GROUP {
        int SeatGroupId PK
        string SeatGroupTitle
        string SeatGroupDescription
        bit IsActive
        int OrderNum
    }
    PERSON ||--o| SEAT : "personid = PersonId [CODE: table dbo.Seat] (peoplegroups GroupID=3, Rooms core-group)"
    SEAT ||--o{ SEAT_ASSET : "AssetIds (derived from M08 Asset config)"
    SEAT_ASSET ||--o{ SEAT_ASSET_ACCOMMODATION : "AccommodationsBehind (derived from M08 Accommodation config)"
    SEAT }o--o| SEAT_GROUP : "ParentSeatGroupId — table exists [CODE: table dbo.SeatGroup] but 0 rows live and no DB-level FK; see Open question 2/3"
```
`AVAILABILITY2_MARKER` is drawn with no relationships deliberately — it is a free-standing label list with no
foreign key from `AVAILABILITY2_ITEM` or anywhere else. `[CODE]` Confirmed against the live schema export: none
of `Availability2Items.personid`, `.appointmentid`, or `Seat.ParentSeatGroupId` carry an actual DB-level FOREIGN
KEY constraint (`02-foreign-keys.csv` has zero rows naming any of `Availability2Items`/`Seat`/`SeatGroup` on
either side) — every relationship drawn above for those three is an application-convention join, not a
database-enforced one, consistent with Business rule 5's "silent overlap guard" and Business rule 9's "no
authorization layer" findings (this module's tables are lightly constrained generally). `[CODE]`

### Entity <-> table mapping

Confirmed against the live schema export (`FeatureMap/data-model/db-export/`):

| Entity | Table | PK | Notes |
|---|---|---|---|
| AvailabilityScheduleContext / AvailabilityScheduleItemInfo (v1) | `dbo.availabilityschedule` | `availabilityscheduleid` | FK `personid`→`people` and `availabilitygroupid`→`availabilitygroup` are real DB constraints (`FK_AvailabilitySchedule_People`, `FK_AvailabilitySchedule_AvailabilityGroup`). `availability`/`AvailabilityBoundaries` are both `binary(36)`, confirming the "compressed bitmap, not a textual list" claim in Business rule 2. `[CODE]` |
| AvailabilityGroup | `dbo.availabilitygroup` | `availabilitygroupid` | No FK anywhere constrains who may create a row — matches Open question 3 (load-all only, no create/update/delete found). `[CODE]` |
| Availability2Item (v2) | `dbo.Availability2Items` | `Availability2ItemId` | **Not** FK-constrained to `people` or `appointments` at the DB level — purely an application-layer join by convention. No unique/overlap constraint exists either, confirming Business rule 5's "silently un-enforced at the DB layer, only a `WHERE NOT EXISTS` in the insert text" claim with harder evidence (checked `03-indexes.csv`: the only index on this table is its clustered PK). `[CODE]` |
| Availability2Marker | `dbo.Availability2Marker` | `Availability2MarkerId` | Free-standing, confirmed no incoming FK from any table. `[CODE]` |
| Seat | `dbo.Seat` | `PersonId` (= `people.personid`) | Confirmed **0 rows** live. `ParentSeatGroupId` is nullable with no FK constraint to `SeatGroup` at the DB level either (not just unused at the DAO layer) — see Open question 3. `[CODE]` |
| SeatGroup | `dbo.SeatGroup` | `SeatGroupId` | The table genuinely exists in the live schema (columns: `SeatGroupTitle`, `SeatGroupDescription`, `IsActive` default 1, `OrderNum`) — refines the existing Pain point 2 wording ("table... never found") to **"table exists, confirmed 0 rows, still no DAO loads/saves it."** `[CODE]` |

## Statuses and state machines

No persisted lifecycle/status enum exists for either availability model — availability either exists for a
given date/time or it doesn't (v1), or a block exists and is linked/unlinked to an appointment (v2, by FK
nullability, not a status enum). The two enums in this module describe **operation outcomes**, not record
state:

**`eAvailabilityScheduleAction`** (v1, result of an add/delete call): `None` = 0, `DeletedItem` = 1,
`AddedItem` = 2, `UpdatedItem` = 3 (`UpdatedItem` is defined but no code path in this module was found to set
it — adds always report `AddedItem`, deletes always report `DeletedItem` or `None`). `[CODE]`

**`eAvailabilityScheduleActionFailureReason`** (v1, populated only when `ActionTaken == None`): `Unknown` = 0,
`ConflictWithExistingSchedule` = 1, `InvalidParameters` = 2, `AuthenticationProblem` = 3,
`InvalidParametersItemNotFound` = 4. `AuthenticationProblem` is defined but — consistent with Business rule 9
— no authorization check exists anywhere in this module that could actually produce it. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> AddedItem : AddAvailability...(no overlap)
    [*] --> None_Conflict : AddAvailability...(overlaps existing window)
    None_Conflict : None (FailureReason=ConflictWithExistingSchedule)
    AddedItem --> DeletedItem : DeleteAvailability...(exact match found)
    AddedItem --> None_NotFound : DeleteAvailability...(no exact match)
    None_NotFound : None (FailureReason=InvalidParametersItemNotFound)
```

**v2 block "booked" state** (by FK, not an enum):
```mermaid
stateDiagram-v2
    [*] --> Free : CreateAvailabilities (no overlap found)
    Free --> Booked : appointmentid set (M05 booking flow / MarkAvailabilityWithAppointment)
    Booked --> Free : appointmentid cleared (appointment cancelled/deleted)
    Booked --> Booked : FixAvailabilityAppointmentMappings (re-points to the appointment that actually overlaps)
    Free --> [*] : DeleteAvailability (hard delete)
```

## Workflows

**Tutor sets availability, tutee books into it (v1, the one confirmed end-to-end web flow):**
```mermaid
flowchart TD
    A[Tutor opens availability page] --> B[AvailabilityScheduleClientManager.AddAvailabilityTimesByContextAndDate<br/>context.AvailabilityGroupId = TUTORING_Availability_Schedule_Id setting]
    B --> C{Overlaps an existing window for that date?}
    C -- yes --> D[Window rejected, ConflictWithExistingSchedule]
    C -- no --> E[Window stored, whole day's bitmap rewritten]
    F[Tutee opens booking page] --> G[LoadUnbookedAvailabilityItemsByMultipleContextsAndDateRange<br/>across candidate tutors' AvailabilityGroup]
    G --> H[Subtract each tutor's already-booked appointment slots]
    H --> I[Tutee sees only genuinely free sub-windows and books one]
```

**Automated exam-room booking consults room availability (v1 reused for rooms, cross-ref M08):**
```mermaid
flowchart TD
    A[AutoBooker2Manager evaluating a candidate room for a sitting] --> B[Resolve room's person id<br/>Seat/people row tagged Rooms core-group]
    B --> C[AvailabilityScheduleManager.LoadAvailabilityItemsByContextAndDateRange keyed by room's person id]
    C --> D{Requested exam time window inside an open window, net of buffer minutes?}
    D -- no --> E[Room rejected for this sitting]
    D -- yes --> F[Room usable, continue other M08 capacity checks]
```

**v2 block lifecycle on the scheduling grid (desktop-client-reached, see Open questions):**
```mermaid
flowchart TD
    A[Staff creates a block: CreateAvailabilities] --> B{Overlaps an existing block for that person?}
    B -- yes --> C[Silently not inserted, no error returned]
    B -- no --> D[Block stored, appointmentid=NULL]
    D --> E[Student/staff books an appointment matching the block]
    E --> F[MarkAvailabilityWithAppointment sets appointmentid]
    F --> G{Appointment later cancelled/deleted?}
    G -- yes --> H[MarkAvailabilityWithAppointment clears appointmentid -> block free again]
    G -- no --> I[Block stays linked]
    I --> J[Periodic/manual FixAvailabilityAppointmentMappings re-validates the link against real overlap]
```

## Notifications and documents

This module sends no email and generates no documents itself. It supplies availability/seat data consumed by
notification- and document-producing logic elsewhere (M05 appointment confirmations, M09 reminders, M13
tutoring confirmation emails which read the booked slot's time but are triggered by M13's own booking
manager, not by this module). `[CODE]`/`[INFERRED]`

## Permissions and settings

- **No dedicated permission flag exists** for editing availability or room/seat layout — `eUserPermissionType`
  (M02's permission enum) has no Room/Seat/Availability-specific value, and no authorization check was found
  in any service-manager class in this module (Business rule 9). Access control, if any, is whatever general
  staff-login gate gets the caller to the page/proxy at all. `[CODE]`
- **`TUTORING_Availability_Schedule_Id`** (Settings, `Group.TUTORING`, default `3`) — the `AvailabilityGroupId`
  that scopes every tutor's v1 availability; read as `TutoringClientWebClientManager.TutorAvailabilityScheduleGroupId`
  by every Tutoring web page in this module's scope. `[CODE]`
- **`TUTORING_Availability_DurationsAvailable`** (Settings, default `"60,30,45"`) — comma-separated minute
  durations a tutor is allowed to offer when defining availability slots. `[CODE]`
- **`ChannelAvailability.AvailabilityGroupId`** — M05's student self-booking "channel" construct stores its
  own `AvailabilityGroupId` per channel (not a global Setting), letting different self-service booking flows
  draw from different v1 availability buckets. `[CODE]` (cross-ref M05)
- **`eCoreGroup.Rooms` (`peoplegroups.GroupID=3`)** is the de-facto "permission"/classification boundary that
  makes a person-record a bookable room rather than a staff/student/tutor — not a permission in the M02 sense,
  but functionally the gate on which `people` rows this module's room features operate over. `[CODE]`

## Integrations and jobs

- **M05 (Appointments core)** owns the appointment half of the v2 merged calendar
  (`LoadAppointmentsWithAvailability`) and the booking/cancel flows that set/clear a v2 block's
  `appointmentid`; `ClosedDay`/`eAvailabilityCode` (a same-contract, same-table-family concept —
  `Availability2ItemsClosedDays`) is M05-owned and only cross-referenced here, not re-documented. `[CODE]`
- **M08 (Test/exam booking and proctoring)** is both a consumer (room-as-person v1 availability feeds
  `AutoBooker2Manager`'s room-capacity checks) and a supplier (the `Room`/`Seat` read-model in this module is
  entirely derived from M08's `AutoTestBookingManager`/Settings-driven room+asset configuration — this module
  owns no independent room master data). `[CODE]`
- **M13 (Service providers — Tutoring)** is the only confirmed web-facing consumer of v1 availability: tutor
  self-service availability-setting and tutee self-booking both go through
  `AvailabilityScheduleClientManager` (the WCF client-manager layer), not an in-process manager call — an
  exception to this codebase's general pattern of `ClockWorkWeb` calling `Common.Core` managers directly
  in-process (see `00-assembly-map.md` §1.4). `[CODE]`
- **M14 (Inventory)**: `SeatAssetAccommodation`/`SeatAsset` describe assistive-technology equipment mounted at
  a seat and which accommodation types it supports, but the actual asset/equipment records are owned and
  configured through M08's settings-driven asset list, not through M14's `InventoryProduct` model — no direct
  code-level link between the two was found in this pass. `[CODE]`/`[NEEDS-HUMAN]`
- No scheduled job in this module was found; `FixAvailabilityAppointmentMappings` (CW-M06-017) is exposed only
  as an on-demand WCF operation, not wired to any Hangfire recurring job found in `Common.Core.Jobs`. `[CODE]`/
  `[NEEDS-HUMAN]` (confirm whether any client calls it on a schedule rather than ad hoc).

## DB objects referenced

(Also forwarded for the centrally-merged `db-objects-referenced.md`.)

**Tables, with Phase 4-confirmed row counts/PKs:** `availabilityschedule` (v1 windows, PK
`availabilityscheduleid`, one row per person+group+date, compressed binary time columns
`availability`/`AvailabilityBoundaries`, both `binary(36)` — **6,952 rows live**), `availabilitygroup` (v1
buckets, PK `availabilitygroupid` — **26 rows live**), `Availability2Items` (v2 blocks, PK
`Availability2ItemId`, `appointmentid` convention-joined to `appointments`, no DB-level FK — **0 rows live**),
`availability2marker`/`Availability2Marker` (v2 label list, PK `Availability2MarkerId` — **0 rows live**),
`Availability2ItemsClosedDays` (M05-owned, read-joined here only), `Seat` (room/seat attributes, PK
`PersonId`, joined to `people`/`peoplegroups`, no DB-level FK to `SeatGroup` — **0 rows live**), `SeatGroup`
(confirmed to exist as a real table, PK `SeatGroupId` — **0 rows live**, see Open question 3),
`people`/`peoplegroups` (read-only join, owned by M01 — `GroupID=3` selects the Rooms core-group), `apps`
(read-only join, owned by M05).

**Functions:** `splitorderids` (table-valued, CSV id splitting — used throughout this module's bulk queries).

**Stored procedures:** none found — all data access in this module is inline ad-hoc SQL through
`Databases.DatabaseLayer`. Re-confirmed against the complete live list of every proc/view/function in the
database (`04-all-procedures-views-functions.csv`, 189 objects total): no object name matching this module's
domain (`Availability*`, `Seat*`, `Room*`) exists anywhere in the live schema beyond the tables/views already
listed above and in M05 (`apps`). `[CODE]`

## UI entry points

(Layout = `[NEEDS-HUMAN]` for all rows — only code-behind/control classes are confirmed here.)

| Page/control | Role | Purpose |
|---|---|---|
| `ClockWorkWeb/user/TutoringTutors/user_TutoringTutors_availability` | Tutor | Add v1 availability windows for upcoming dates. `[CODE]` |
| `ClockWorkWeb/user/TutoringTutors/user_TutoringTutors_availabilityRemove` | Tutor | Remove/clear v1 availability windows. `[CODE]` |
| `ClockWorkWeb/ctrls/Tutoring/Tutor/ctrls_Tutoring_Tutor_CtrlSelectedAvailabilityTimeEdit` | Tutor | Edit a single selected availability window (used inside the tutor calendar). `[CODE]` |
| `ClockWorkWeb/ctrls/Tutoring/Tutor/ctrls_Tutoring_Tutor_CtrlTutorCalendar`, `CtrlTutorListCalendar` | Tutor | Calendar/list view combining the tutor's own v1 availability with their booked appointments. `[CODE]` |
| `ClockWorkWeb/ctrls/Tutoring/Tutee/ScheduleAppointmentWizard/...CtrlAvailabil` | Tutee/Student | Step of the booking wizard that shows a chosen tutor's unbooked v1 availability. `[CODE]` |
| `ClockWorkWeb/user/TutoringStudents/user_TutoringStudents_book` | Student | Lists unbooked availability across candidate tutors (`LoadAvailabilitySchedule` helper) to pick a slot. `[CODE]` |
| `ClockWorkWeb/ctrls/Staff/Calendar/ctrls_Staff_Calendar_CtrlStaffCalendar` | Staff | The general staff scheduling grid; confirmed to load appointments via `IAppointmentClientManager.LoadAppointments` — **no reference to v2 `Availability2*`/block-editing operations was found in this control**, consistent with v2 being reached only through the WinForms/desktop client path in this decompile. `[CODE]`/`[NEEDS-HUMAN]` |
| *(none found)* | Staff | No web page/control anywhere in `ClockWorkWeb` references `IRoom.LoadAllSeats`, `SeatCollection`, `RoomClientManager`, `Availability2Marker` CRUD, or `RoomAdapter.ConvertSeatCollectionToForest` — see Open questions and Pain points. `[CODE]` |

## Open questions `[NEEDS-HUMAN]`

1. **[RESOLVED by Phase 4 DB export — reclassify from "no consumer found" to "confirmed zero live data"]**
   Where is v2 (`Availability2*` blocks, markers) actually edited? No `ClockWorkWeb` page/control
   references `CreateAvailabilities`/`UpdateAvailability`/`DeleteAvailability`/any `Availability2Marker`
   operation; the only confirmed consumer path is `Common.ClientManager.Core` (the WCF client layer used by
   the WinForms desktop client), whose literal `.exe` host project was already flagged as missing from this
   decompile in `00-assembly-map.md`. **The live DB export settles the practical question even without
   finding that desktop screen: `Availability2Items`=0 rows and `Availability2Marker`=0 rows.** Whether or not
   a desktop client capable of editing v2 exists, nobody is currently using it at this institution. Still worth
   confirming with staff whether a desktop client is installed at all, for the separate question of whether v2
   is a feature to keep (currently unused but wanted) or drop in a rebuild.
2. **[REFINED by Phase 4 DB export — now the stronger of the two possible answers]** Is the
   `Room`/`Seat`/`SeatCollection`/`Forest*` seating-chart stack used at all? It is fully built end
   to end (WCF contract, service manager, business manager, DAO, 3 client-manager modes, DTO mapper, and a
   tree-adapter) but **zero consumers were found anywhere in this decompile** — not in `ClockWorkWeb`, not in
   any available WinForms project. **`Seat`=0 rows and `SeatGroup`=0 rows in the live DB** — there is no seat
   inventory to display even if a consumer were found, so this is confirmed dead/unused in practice today,
   not merely unreached-but-potentially-populated. Still worth confirming with staff whether this was ever
   adopted anywhere, purely to decide whether a rebuild should carry the concept forward at all.
3. **[REFINED by Phase 4 DB export]** Does any CRUD for `AvailabilityGroup` or `SeatGroup` exist anywhere
   outside this decompile? Only load-all was found for `AvailabilityGroup` (no create/update/delete) — the
   live table has **26 rows**, so groups clearly were created *somehow* (direct DB edit, a missing admin
   screen, or seeded once per installation — still unconfirmed which). `SeatGroup` has no load/save anywhere
   in the traced code, and now confirmed **0 rows** live too — consistent with it being wholly unused rather
   than maintained by some other means.
4. **Is `IsAvailable` on `Availability2Item` ever actually used/intended to be false?** Every write path found
   sets it `true`; no query result is ever filtered or branched on it being `false`. Confirm whether this is a
   vestigial column (like the `isactive`-on-alt-contact pattern already found in M11) or whether some other,
   un-found code path flips it.
5. **Is there a scheduled/recurring call to `FixAvailabilityAppointmentMappings`?** No Hangfire job in
   `Common.Core.Jobs` was found calling it; confirm whether staff run it manually, whether the (possibly
   missing) desktop client calls it automatically, or whether it is effectively unused.
6. **What is `AvailabilityGroup.Pattern` for?** The field round-trips through every layer (entity → DTO →
   mapper) but no consumer was found reading it for anything (e.g. a hatch/stripe pattern applied to a
   calendar cell) — confirm its intended UI meaning.
7. **Confirm the relationship between this module's `SeatAsset`/`SeatAssetAccommodation` (equipment mounted
   at an exam seat, sourced from M08's asset configuration) and M14's `InventoryProduct`/loanable-equipment
   model** — no direct code link was found between the two in this pass; are these the same physical items
   tracked twice, or genuinely separate catalogues (fixed-in-room equipment vs. loanable equipment)?

## Pain points and improvement ideas

*(Observations from the code only — not confirmed with staff.)*

1. **The entire `Room`/`Seat`/`SeatCollection`/`Forest*` stack appears to be orphaned.** A full vertical slice
   — WCF contract, service manager, business manager, DAO, three parallel client-manager implementations
   (WCF/REST/local), a DTO mapper, and a dedicated tree-shaping adapter — exists with **no confirmed UI
   consumer anywhere in this decompile**. That is a large amount of code to carry forward into a rebuild
   without first confirming anyone actually uses it (see Open question 2).
2. **`SeatGroup` is a second, fully-dead lookup entity**, in the same pattern already seen in M11
   (`Department`, `CourseRegistrationStatus`): entity, DTO, and AutoMapper profile all exist, and the table
   itself is real and present in the live schema (`SeatGroupId`/`SeatGroupTitle`/`SeatGroupDescription`/
   `IsActive`/`OrderNum`, confirmed 0 rows), but no DAO method anywhere loads or saves a `SeatGroup` row, and
   `RoomManager.LoadAllSeats` hard-codes
   `SeatCollection.AllSeatGroups = new List<SeatGroup>()` and never populates it. Even the one place that
   builds a grouped tree view (`RoomAdapter.ConvertSeatCollectionToForest`) bypasses `SeatGroup` entirely and
   groups by seat-type+campus string instead, while `ForestSeatGroupDTO` sits completely unused alongside it.
3. **v2's overlap guard fails silently.** `CreateAvailabilities`' insert is gated by a `WHERE NOT EXISTS`
   clause with no feedback: if a proposed block overlaps an existing one, the row is simply never written and
   the caller gets no error, no partial-result entry, and no indication anything was skipped — contrast with
   v1's explicit, itemized `ConflictWithExistingSchedule` failure reporting for the same situation. A caller
   naively assuming "no exception means it was created" will silently lose data.
4. **`isactive` is write-only on `Availability2Items`**, same pattern already flagged in M11 for
   `lucoursealternatecontact.isactive`: every insert sets it `1`, every read filters on `=1`, but the actual
   delete operation (`DeleteAvailability`) is an unconditional hard `DELETE`, never a flip to `0` — so the
   column's only observed function is to silently exclude any row some unfound code path might someday set to
   `0`, which nothing currently does.
5. **`IsAvailable` on `Availability2Item` looks like dead weight for a related reason** — always `true` at
   write time, never written `false` anywhere. **Corrected 2026-12-09:** it IS read as a filter condition, in
   two queries (`LoadOverlappingAvailabilitiesWithAppointment`, `LoadOverlappingAvailabilities` — both filter on
   `a.isavailable=1`); two other queries (`FreeTimeSearch`, `LoadAvailability`) don't filter on it at all.
   Because the column is never written `false`, that filter is currently a no-op either way — the substantive
   "does no real work" conclusion stands, but "never read as a filter condition in any query found" overstated
   it (see BUG-M06-005). Free/booked state is derived purely from `appointmentid IS NULL` regardless.
6. **The v1 "weekly pattern" UX is reconstructed per-call, not modelled.** Because availability is stored
   per concrete date with no recurrence definition, any "repeat this schedule weekly" behaviour visible to a
   tutor must be the calling UI expanding "next N weeks" into an explicit date list and calling
   `AddAvailabilityDatesAndTimesByContext` once — the server has no concept of "recurring availability" to
   later bulk-edit or cancel; changing one week's pattern going forward means the client re-deriving and
   re-sending every future date individually.
7. **No authorization check exists in this module's service layer at all** (Business rule 9) — for a feature
   that controls who can see/edit another person's calendar availability and could, in principle, read a
   room's or another staff member's schedule via a bare person id, this is a thin layer of defence relying
   entirely on whatever gate got the caller to a valid session in the first place.
