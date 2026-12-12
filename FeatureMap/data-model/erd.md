# Global entity-relationship diagram (Phase 4, confirmed against the live database)

Split by module, per the plan. Each diagram was built or corrected by reading the live schema export
(`data-model/db-export/`) — real column names, real primary/foreign keys where declared, and an explicit
note wherever two tables are linked only by naming convention rather than an enforced foreign key (this
distinction matters: a large share of this codebase's relationships turn out to be convention-only, not
database-enforced — see each module's own file for the full discussion).

This file is an assembly of the diagrams already embedded in each `modules/Mxx-*.md` file — read the source
module file for full column lists, business-rule cross-references, and evidence citations. What follows is
the diagram layer only, for a single at-a-glance view of the whole system's live data shape.

**Shared/cross-module tables** (appear in more than one module's diagram, owned by the module listed):
`People`/`PeopleGroups`/`Groups` (M01), `Appointments`/`Attendees` (M05), `DynamicControls`/`Screens` (M16),
`LUCourses`/`LUCourseData` (M11), `AppointmentTypes`/`AppointmentTypeGroups` (M05). Modules that merely read
these are noted as such in their own diagrams below, not re-declared as owners.

---

## M01 — People, accounts and identity

```mermaid
erDiagram
    PEOPLE ||--o{ PEOPLEGROUPS : "PersonID (FK_PeopleGroups_People)"
    GROUPS ||--o{ PEOPLEGROUPS : "GroupID (FK_PeopleGroups_Groups)"
    PEOPLE ||--o{ USERINFO : "personid (FK_userinfo_People) -- 0..n per person"
    PEOPLE ||--o{ PEOPLEDATESADDED : "personID + whoAdded (FK x2: FK_PeopleDatesAdded_People/_People1)"
    PEOPLE ||--o{ PEOPLEPREVIOUSYEARS : "personid (FK_PeoplePreviousYears_People)"
    PEOPLE ||--o| DATETIMEINFOACCOMMODATIONPS : "PersonID (FK_DateTimeInfoAccommodationPS_People) -- M04-owned table, read here for email/expiry-cid lookups"
    PEOPLE ||--o| USERLOGINS : "PersonId -- naming convention only, NO declared FK"
    PEOPLE ||--o| CLOCKWORKSERVER_AUTHENTICATIONSESSION : "no linking column at all -- session keys off an encrypted Username blob, not PersonID"

    PEOPLE {
        int PersonID PK
        varbinary firstName "encrypted at rest"
        varbinary lastName "encrypted at rest"
        varbinary student_no "encrypted at rest"
        varbinary middleName "encrypted at rest, nullable"
        bit isActive
        datetime dateAdded
    }
    GROUPS {
        int GroupID PK
        varchar description
        bit isPrimary
        bit viewAppsVisible
        varchar fullDescription "UI 'container' grouping -- string match only, no FK"
        int ordernum
    }
    PEOPLEGROUPS {
        int PersonGroupID PK
        int GroupID FK
        int PersonID FK
        bit isPrimaryGroup
        tinyint ordernum
    }
    USERINFO {
        varbinary username PK "IX_username is the real PK, NOT personid"
        varbinary pass
        int personid FK
        bit requirepasswordchange
        datetime lastpasswordchangedate
        datetime passwordexpirydate
        bit isencrypted
    }
    USERLOGINS {
        int PersonId PK "PK IS the person id: one upsert row per person, not a history log"
        datetime LoginDate
        varbinary ip
        varchar ClockWorkVersion
        varchar NetVersion
    }
    PEOPLEDATESADDED {
        int PeopleDatesAddedID PK
        int personID FK
        datetime dateAdded
        int whoAdded FK
    }
    PEOPLEPREVIOUSYEARS {
        int peoplePreviousYearsID PK
        int personid FK
        datetime dateactive "read, UNION'd with People.dateAdded, by view StudentActivationDates"
    }
    DATETIMEINFOACCOMMODATIONPS {
        int DataID PK
        int PersonID FK
        int ControlID FK
        datetime controlValue
        datetime expirydate
    }
    CLOCKWORKSERVER_AUTHENTICATIONSESSION {
        varchar ID PK "varchar(50), not a GUID-typed column"
        datetime IssuedOn
        bit NeverExpires
        varbinary Username "encrypted/binary -- no FK to People possible"
        varbinary ClientParameters
    }
```

## M02 — Permissions and user settings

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
        int permissionValue "polarity depends on sign of permissionCode"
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
        int misccode "single global row per eMiscCode -- only 8 of 15 declared codes have a live row; corrected 2026-12-09: NOT a real PK -- the live misc table has no primary key and no index of any kind (convention-enforced uniqueness only, not DB-enforced)"
        varchar miscstring
    }
    MISCSAFE {
        varchar safekey PK "free-text, uppercased, no enum catalog"
        varchar safevalue
    }
```
*(`Setting`/`AppSetting`/`websettings2` — the "modern Setting catalog," ~878 codes, 293 live rows — is
documented in `settings-catalog.md` rather than re-drawn here; it's a fourth, separate mechanism from the
four tables above.)*

## M03 — Intake, cases and student files

```mermaid
erDiagram
    PEOPLE_INTAKE }o..|| PEOPLE_INTAKE_STATUS : "IntakeStatusId (naming convention only - no FK declared)"
    PEOPLE_INTAKE ..|| PEOPLE : "same student_no once converted (no FK - personid here is a pre-account pseudo-id)"
    PEOPLE_INTAKE ||..o{ INTAKE_DYNAMIC_VALUES : "personid (convention only - zero FKs on any *Intake value table)"
    INTAKE_DYNAMIC_VALUES }o..|| DYNAMICCONTROLS : "controlid (decoded by view intakedata2 or perintakedata2 - two parallel views)"

    INFOPC ||--o{ INFOPCPEOPLE : "FK_infopcpeople_infopc_Personid (infopcpeople.infopcid -> infopc.personid)"
    INFOPCPEOPLE }o--|| PEOPLE : "FK_infopcpeople_people_Personid"
    INFOPC ||--o{ CASE_DYNAMIC_VALUES : "FK on Main/Other/DateTimeInfoPC personid; ImageInfoPC has NO such FK (inconsistent)"
    CASE_DYNAMIC_VALUES }o--|| DYNAMICCONTROLS : "controlid -- corrected 2026-12-09: real declared FK on all 4 flavour tables (FK_maininfopc/otherinfopc/datetimeinfopc/imageinfopc_DynamicControls_ControlId), not convention-only; also decoded by view pcdata2, incl. the 'status' caption lookup"
    INFOPC ||--o{ APPS : "apps.caseid (no declared FK)"

    STUDENT_CONFIDENTIALITYAGREEMENT }o--|| PEOPLE : "declared FK, ON DELETE CASCADE - table has 0 rows live"

    STUDENTFILETASKS_TASK }o--|| STUDENTFILETASKS_COMPLETED : "FK_task_completed"
    STUDENTFILETASKS_TASK }o..|| PEOPLE : "personid, convention only (nullable) - table has 0 rows live"
    STUDENTFILETASKS_NOTE }o..|| PEOPLE : "personid, convention only (nullable) - table has 0 rows live"

    OTHERINFOPSFILEUPLOAD }o..|| PEOPLE : "FK_PersonId - column name implies a FK, none is actually declared"
    OTHERINFOPSFILEUPLOAD ||..o{ OTHERINFOPS : "same PersonID + a setting-chosen ControlID (the upload control) - convention only"
    MAININFOPS }o--|| PEOPLE : "FK_MainInfoPS_People - staff drop-list / 'assigned counsellor' field, settingcode=99671"
    OTHERINFOPS }o..|| PEOPLE : "PersonID, convention only (unlike MainInfoPS, OtherInfoPS has NO declared FK to People)"

    PEOPLE_INTAKE {
        int personid "PK, identity"
        string firstname "varbinary(8000), encrypted"
        string lastname "varbinary(8000), encrypted"
        string student_no "varbinary(8000), encrypted"
        string email "varbinary(8000), encrypted"
        bool isactive
        string ip "varchar(255)"
        datetime dateadded "newest live row: 2022-07-13 -- see Open questions"
        guid IntakeStatusId "nullable, no FK"
        string note "varbinary(max), encrypted"
        guid IntakeUniqueId "default newid(); zero references found anywhere in the decompiled C#"
    }
    PEOPLE_INTAKE_STATUS {
        guid IntakeStatusId "PK, default newid()"
        string Title "varchar(255)"
        string Description "varchar(max)"
        int BackgroundColor "nullable"
        bool IsInActive
        int OrderNum
    }
    INTAKE_DYNAMIC_VALUES {
        int DataID "PK identity; one of maininfoIntake/otherinfoIntake/datetimeinfoIntake/imageinfoIntake"
        int personid "the intake pseudo-personid, not people.personid"
        int controlid
        variant controlvalue
    }
    INFOPC {
        int personid "PK, identity = InfoPcId -- only 3 rows live, 0 people ever attached"
        string student_no "varbinary(8000), encrypted = CaseNumber"
        datetime dateentered "default getdate()"
        int whoentered
        string description "text"
        string title "varchar(8000)"
        bool isactive "default 1"
    }
    INFOPCPEOPLE {
        int infopcid "PK (composite), FK -> INFOPC.personid"
        int personid "PK (composite), FK -> PEOPLE.PersonID"
        int usertype "eCaseClientType, default 0"
    }
    CASE_DYNAMIC_VALUES {
        int DataID "PK identity; one of MainInfoPC/OtherInfoPC/DateTimeInfoPC/ImageInfoPC"
        int personid "= infopc.personid"
        int controlid
        variant controlvalue
        int screennum "default 0"
    }
    STUDENT_CONFIDENTIALITYAGREEMENT {
        int StudentConfidentialityAgreementId "PK, identity"
        int PersonId "FK -> PEOPLE, ON DELETE CASCADE"
        datetime SignedConfidentialityAgreementOn "default getdate()"
        string ModuleName "varchar(500)"
    }
    STUDENTFILETASKS_TASK {
        int taskid "PK, identity"
        int personid "nullable, convention only"
        int completedid "FK -> STUDENTFILETASKS_COMPLETED"
    }
    STUDENTFILETASKS_NOTE {
        int noteid "PK, identity"
        int personid "nullable, convention only"
    }
    STUDENTFILETASKS_COMPLETED {
        int completedid "PK, identity"
        string title "varchar(5000)"
        bool meanscomplete
    }
    OTHERINFOPSFILEUPLOAD {
        int OtherInfoPsFileUploadId "PK, identity"
        int FK_PersonId "name implies a FK - none is actually declared"
        bool IsAtLeastOneFileStatusOpen
        datetime LastUpdated
    }
```

## M04 — Accommodations and requests

```mermaid
erDiagram
    DYNAMIC_CONTROL ||--|| ACCOMMODATION_CATALOG : "FK_Accommodations_DynamicControls"
    STUDENT ||..o{ ACCOMMODATION_VALUE : "personid - corrected 2026-12-09: FK declared except on the image flavour (same asymmetry as controlid below), not convention-only across the board"
    DYNAMIC_CONTROL ||..o{ ACCOMMODATION_VALUE : "controlid - FK declared except on the image flavour"
    COURSE ||..o{ ACCOMMODATION_VALUE : "courseid (0=template), convention only"
    ACCOMMODATION_VALUE ||..o{ ACCOMMODATION_CHANGE_LOG : "archived into, convention only (no FK)"
    ACCOMMODATION_VALUE ||..o{ ACCOMMODATIONSTEST : "seeded from, at first selection, via dbo.AccommodationsCourseOrTemplate()"
    COURSE ||..o{ ACCOMMODATIONSTEST : "via appointmentcourses.lucourseid (M08/M11 boundary)"
    STUDENT ||..o{ STUDENT_COURSE_ACCOMMODATION_REQUEST : "personid, convention only"
    COURSE ||..o{ STUDENT_COURSE_ACCOMMODATION_REQUEST : "lucourseid, convention only"
    STUDENT_COURSE_ACCOMMODATION_REQUEST ||--o{ REQUEST_MODIFICATION_ITEM : "declared FK"
    STUDENT_COURSE_ACCOMMODATION_REQUEST ||..o{ REQUEST_HISTORY_ARCHIVE : "audited in a separate database (ClockWorkTracking)"

    ACCOMMODATION_CATALOG {
        int AccommodationID "PK, identity"
        int ControlID "FK -> DynamicControls; -1 default"
        string longDescription "varchar(2000)"
        string shortCode "varchar(25)"
        int showOnLetter "int, NOT bool - bit-flags"
        int showOnEmail "int"
        bool extraTime
        bool needsComputer
        bool needsReaderScribe
        int groupID "not traced to eAccommodationGroup, but selected live"
    }
    DYNAMIC_CONTROL {
        int ControlID "PK"
        int ScreenNum "4 = Accommodations"
    }
    ACCOMMODATION_VALUE {
        int DataID "PK identity; one of MainInfoAccommodationPS/OtherInfoAccommodationPS/DateTimeInfoAccommodationPS/imageinfoaccommodationps -- MainInfo alone has 294,419 rows; corrected 2026-12-09: NOT the single largest table in the system -- at least 8 tables are bigger (DateTimeInfoPsArchive2 6,333,745; AppointmentMappingsClockWorkOutlook_Archive 2,036,750; archive_appointments 1,642,346; AppointmentsModifiedDates 1,231,830; Attendees 521,559; archive_MainInfoAccommodationPS 361,566; AppointmentsLastDateModified 348,708; Appointments 323,687)"
        int PersonID "corrected 2026-12-09: declared FK to People on 3 of 4 flavour tables (FK_MainInfoAccommodationPS_People/OtherInfoAccommodationPS_People/DateTimeInfoAccommodationPS_People) -- only imageinfoaccommodationps lacks it, same Main/Other/DateTime-vs-image asymmetry as the ControlID row below, not convention-only across the board"
        int ControlID "FK -> DynamicControls (declared on Main/Other/DateTime; NOT on image flavour)"
        int CourseID "0 = template; default -1 on insert, not 0"
        int Flavour "default -1 - purpose not traced"
        bool offline
        bool approved
        datetime expirydate
        int showonletter "per-VALUE override of the catalogue's showOnLetter, default 1"
        bool recommendedbutdeclined
    }
    ACCOMMODATION_CHANGE_LOG {
        int AccommodationsApprovalId "PK identity"
        int status "eDynamicDataChangeAction, default 1"
        bool requiresapproval "default 0 - the only one of the 4 approval columns actually written by any code found"
        bool approvedstatus "default 0 - confirmed ZERO C# references anywhere"
        int approvedby "nullable - confirmed ZERO C# references anywhere"
        datetime approveddate "nullable - confirmed ZERO C# references anywhere"
    }
    ACCOMMODATIONSTEST {
        int ExamId "no PK declared; app-level NOT EXISTS check prevents duplicates -- 225,755 rows, previously undocumented"
        int personid
        int controlid
        int AppointmentId
        int whoselected "nullable"
        datetime datemodified
    }
    STUDENT_COURSE_ACCOMMODATION_REQUEST {
        int StudentCourseAccommodationRequestId "PK identity -- 57,904 rows live"
        int personid "convention only, no FK; default 0"
        int lucourseid "convention only, no FK; default 0"
        int status "eStudentCourseAccommodationRequestStatus, default 0"
        int WhoApprovedPersonId "nullable - confirmed ZERO C# references anywhere"
        datetime DateApproved "nullable"
        bool isactive "default 1"
    }
    REQUEST_MODIFICATION_ITEM {
        int StudentCourseAccommodationModificationRequestItemId "PK identity -- 0 rows despite 57,904 parent requests"
        int StudentCourseAccommodationRequestId "FK -> STUDENT_COURSE_ACCOMMODATION_REQUEST"
        int modificationtype "Remove or Change, default 0"
    }
    REQUEST_HISTORY_ARCHIVE {
        string note "lives in a SEPARATE ClockWorkTracking database/connection - not present in this export"
    }
    STUDENT {
        int PersonID "PK"
    }
    COURSE {
        int LUCourseID "PK"
    }
```
*(A separate, undocumented `cal_acoms` schema — 6 tables, 0 rows, 0 code references — coexists in the same
live database. Almost certainly the staging side of the "CAL ACOMS" sync the plan names as a known pain
point (see M19 below and `PROGRESS.md`). Deliberately not drawn as part of this ER — it has no confirmed
relationship to anything in M04's schema, live or otherwise.)*

## M05 — Appointments core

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
        int miscCode "In/Confirmed bit code"
    }
    APPOINTMENTS ||--o{ ATTENDEES : "AppointmentID [FK_Attendees_Appointments]"
    APPOINTMENTS ||--o| APP_TYPE : "AppTypeID [FK_Appointments_AppointmentTypes]"
    BASE_EXTENDED_APPOINTMENT ||--|| APPOINTMENTS : "extends (adds appointmentmemos/room/cancelinfo via joins)"
    BASE_EXTENDED_APPOINTMENT ||--o| APPOINTMENT_ROOM : "room"
    APPOINTMENT_ROOM {
        int RoomId PK "= people.personid, NOT a dedicated table"
        string RoomTitle "= people.firstname"
    }
    BASE_EXTENDED_APPOINTMENT ||--o| APP_CANCEL_INFO : "cancelinfo (table appointmentcancelledreason)"
    APP_CANCEL_INFO ||--o| APP_CANCEL_REASON : "cancelreasonid [FK_AppointmentCancelledReason_Appointments_cancelreason]"
    APP_TYPE ||--o| APP_TYPE_GROUP : "appointmentTypeGroupID [FK_AppointmentTypes_AppointmentTypeGroups]"
    CALENDAR_APPOINTMENT ||--|| BASE_EXTENDED_APPOINTMENT : "extends"
    CALENDAR_APPOINTMENT ||--o{ APPOINTMENT_ICON : "icons [FK_AppointmentIcons_Appointments]"
    RECURRING_APPOINTMENT ||--|| APPOINTMENTS : "extends"
    RECURRING_APPOINTMENT }o--|| APPOINTMENT_RECURRING_INFO : "set (groupcode)"
    WAITING_LIST {
        int WaitingListId PK
        int personid "convention only - no declared FK (corrected 2026-12-09)"
        int appointmentid "the full session someone is waiting for; convention only - no declared FK (corrected 2026-12-09, matches the relationship line below)"
        int apptypeid "generic, not workshop-specific"
        string skippedreason "write-only in practice - always an empty string, a confirmed bug"
    }
    APPOINTMENTS ||--o{ WAITING_LIST : "appointmentid [table dbo.waitinglist, no DB-level FK found] -- 0 rows live: fully built FIFO waitlist, never used"
    WAITING_LIST ||--o| PER_WAITING_LIST_DYNAMIC_DATA : "personid+appointmentid [MainInfoWL/OtherInfoWL/DateTimeInfoWL/ImageInfoWL]"
    APPOINTMENT_VIRTUAL_MEETINGS {
        int AppointmentVirtualMeetingsId PK
        int FK_AppointmentId FK
        string JoinUrl "nullable"
        string StartUrl "nullable"
        bit WaitingRoom
    }
    APPOINTMENTS ||--o| APPOINTMENT_VIRTUAL_MEETINGS : "FK_AppointmentId [FK_appointmentvirtualmeetings_appointmentid] -- 0 rows live: Zoom/Teams-shaped schema, no code caller, never used"
```
*(Full diagram, including `LIST_APPOINTMENT`/`POINT_OF_CONTACT`/`CHANNEL`/`CHANNEL_AVAILABILITY`/
`CLOSED_DAY`/`FREE_TIME_SEARCH_CONTEXT` blocks, is in `modules/M05-appointments-core.md`.)*

## M06 — Availability, rooms and resources

```mermaid
erDiagram
    AVAILABILITY_SCHEDULE_V1 {
        int availabilityscheduleid PK
        int personid FK
        datetime availabilitydate
        int availabilitygroupid FK "default 1"
        binary availability "36-byte compressed time bitmap"
    }
    AVAILABILITY_GROUP {
        int availabilitygroupid PK
        string availabilitytitle
        int pattern "round-trips, no confirmed consumer"
    }
    PERSON ||--o{ AVAILABILITY_SCHEDULE_V1 : "personid [FK_AvailabilitySchedule_People] -- 6,952 rows, the only genuinely live part of this module"
    AVAILABILITY_GROUP ||--o{ AVAILABILITY_SCHEDULE_V1 : "availabilitygroupid [FK_AvailabilitySchedule_AvailabilityGroup]"
    AVAILABILITY2_ITEM {
        int Availability2ItemId PK
        int personid "no DB-level FK found, convention only"
        int appointmentid "nullable; booked-into FK, M05, no DB-level FK constraint found"
        bit isactive "write-only true"
        bit isavailable "write-only true"
    }
    PERSON ||--o{ AVAILABILITY2_ITEM : "personid (convention only) -- 0 rows live"
    AVAILABILITY2_ITEM ||--o| APPOINTMENT : "appointmentid (booked-into, M05; convention only)"
    AVAILABILITY2_MARKER {
        int Availability2MarkerId PK
        string MarkerText
    }
    SEAT {
        int PersonId PK "= people.personid, Rooms core-group"
        int ParentSeatGroupId "nullable; no DB-level FK to SeatGroup found either"
    }
    SEAT_GROUP {
        int SeatGroupId PK
        string SeatGroupTitle
        bit IsActive
    }
    PERSON ||--o| SEAT : "personid = PersonId [table dbo.Seat] -- 0 rows live"
    SEAT ||--o{ SEAT_ASSET : "AssetIds (derived from M08 Asset config)"
    SEAT_ASSET ||--o{ SEAT_ASSET_ACCOMMODATION : "AccommodationsBehind (derived from M08 Accommodation config)"
    SEAT }o--o| SEAT_GROUP : "ParentSeatGroupId -- table exists but 0 rows live and no DB-level FK"
```
*(`AVAILABILITY2_MARKER` is deliberately drawn with no relationships — it remains a free-standing label
list.)*

## M07 — Workshops

```mermaid
erDiagram
    WORKSHOP_DEFINITION {
        int WorkshopID PK
        int AppTypeID FK "default -1"
        string workshopTitle
        int MaxAttendees "default 1"
        float WorkshopFee
        int personID "facilitator 1, default -1"
        bit availableForOnlineBooking "dead at app layer"
        int waitingListMaxUsers "dead at app layer"
    }
    WORKSHOP_APPOINTMENT_LINK {
        int AppWorkshopID PK
        int AppointmentID FK
        int WorkshopID FK
        bit PublishOnline "not previously documented"
        datetime PublishStartRegDateTime "nullable, not previously documented"
        int maxattendees "per-session override"
    }
    APP_TYPE ||--o{ WORKSHOP_DEFINITION : "AppTypeID [FK not found — app-layer convention only]"
    WORKSHOP_DEFINITION ||--o{ WORKSHOP_APPOINTMENT_LINK : "WorkshopID [FK_AppointmentWorkshops_Workshops] (template -> instances) -- 2 template rows produced 28,158 instance rows"
    WORKSHOP_DEFINITION }o--o{ PERSON_BASE : "up to 3 facilitators (personID/2/3 columns, no FK constraint)"
    WORKSHOP_APPOINTMENT ||--|| BASE_EXTENDED_APPOINTMENT : "extends (M05 chassis, table dbo.appointments)"
    WORKSHOP_APPOINTMENT ||--|| WORKSHOP_APPOINTMENT_LINK : "AppointmentID [FK_AppointmentWorkshops_Appointments]"
    WORKSHOP_APPOINTMENT ||--o{ ATTENDEE : "attendees = roster / enrollment (table dbo.attendees)"
    WORKSHOP_PURPOSE_LOOKUP {
        int Workshops_purpose_lookupID PK
        string title
    }
    WORKSHOP_TARGET_LOOKUP {
        int Workshops_target_lookupID PK
        string title
    }
    WORKSHOP_DEFINITION }o--o{ WORKSHOP_PURPOSE_LOOKUP : "Workshops_purpose junction -- 0 rows, zero C# references at all"
    WORKSHOP_DEFINITION }o--o{ WORKSHOP_TARGET_LOOKUP : "Workshops_target junction -- 0 rows, zero C# references at all"
    WORKSHOP_DEFINITION ||--o{ WORKSHOP_FEES_PAID : "WorkshopID [table dbo.WorkshopFeesPaid] -- 0 rows, confirmed fully dead"
    WORKSHOP_FEES_PAID {
        int WorkshopFeesPaidID PK
        int amountPaid
        int FK_PaymentMethodId FK "the only real link PaymentMethods has anywhere in the system"
    }
```

## M08 — Test and exam booking

```mermaid
erDiagram
    LOOKUP_COURSE ||--o{ CLASS_TEST : "exams.lucourseid (soft — no FK constraint)"
    CLASS_TEST ||--o{ TEST : "appointments.examid (FK_Appointments_Exams_examid)"
    TEST ||--|| APPOINTMENT : "extends (M05) — appointments.appointmentid (PK)"
    TEST ||--|| STUDENT_CLASS_TEST : "appointmentcourses.appointmentid (FK_AppointmentCourses_Appointments)"
    STUDENT_CLASS_TEST }o--o| EXAM_STATUS : "appointmentcourses.examstatuslookupid, nullable"
    TEST }o--o| SITTING : "appointments.sittingid, nullable (soft) -- ExamSitting has 0 rows: never used"
    SITTING }o--o| PROCTOR : "examsitting.invigilatorpid -> people.personid (soft)"
    TEST ||--o{ EXAM_FILE : "examfiles.examid (FK_exams_examfiles) -- 12,961 rows, heavily used"
    LOOKUP_COURSE ||--o{ EXAM_REQUEST : "examrequest.lucourseid (soft) -- 0 rows: never used"
    EXAM_REQUEST }o--o| TEST : "examrequest.appointmentid, nullable"
    EXAM_REQUEST ||--o{ EXAM_REQUEST_ACCOMMODATION : "examrequestaccommodations.ExamRequestId (soft)"
    EXAM_REQUEST }o--|| PERSON_STUDENT : "examrequest.personid (soft, M01)"
    TEST }o--|| PERSON_STUDENT : "attendees.personid, via Attendees (M05/M01)"
```
*(`sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`/`ClassTestDefinition*` — the procs the staff
booking grid still calls in C# — do not exist in this live schema at all; see Security findings in
`PROGRESS.md`. A completely separate, fully-retired legacy "TestBooking" product schema — 6 tables, 4
views, all 0 rows — also exists and is deliberately omitted from this diagram; see
`modules/M08-test-exam-booking.md` for detail.)*

## M09 — Reminders, notifications, alerts

```mermaid
erDiagram
    APPOINTMENT_REMINDER {
        int AppointmentReminderID PK
        datetime NotificationDatetime
        bool AlreadyNotified "sp_ChangeAppointmentsReminderStatus confirmed absent live -- nothing can ever mark this true"
        bool WasDeleted
    }
    COMMUNICATION {
        int CommunicationId PK "NEVER PROVISIONED - table absent from live DB"
    }
    NOTIFICATION {
        string UniqueId PK "no table - design only"
    }
    DROPBOX_USER {
        string Username PK "no backing table, confirmed live"
    }
    DROPBOX_IM {
        int Id PK "table Messaging_IMDropBox, 0 rows live"
        bool WasRead
    }
    DROPBOX_ATTACHMENT_INFO {
        int Id PK "table Messaging_AttachmentDropBox, 2 rows live -- something used this in production"
        string Filename
    }
    TASK {
        int TaskId PK "table Tasks, 41 rows live"
        bool IsCompleted
        int TaskGroupId FK
    }
    TASK_GROUP {
        int TaskGroupId PK "table TaskGroups, 0 rows live"
    }
    TASK_NOTE {
        int TaskNoteId PK "table TaskNotes, 3 rows live"
    }
    TASK_CLIENT {
        int TaskClientId PK "table TaskClients, 2 rows live"
    }

    TASK }o--|| TASK_GROUP : "filed under (FK enforced)"
    TASK ||--o{ TASK_NOTE : "has (name-convention join)"
    TASK ||--o{ TASK_CLIENT : "links (name-convention join)"
    DROPBOX_IM }o--|| DROPBOX_USER : "From (no backing table for DROPBOX_USER)"
    DROPBOX_ATTACHMENT_INFO }o--|| DROPBOX_USER : "From (no backing table for DROPBOX_USER)"
```

## M10 — Calendar sync

```mermaid
erDiagram
    CLOCKWORK_SYNC_APPOINTMENT ||--o{ CLOCKWORK_SYNC_ATTENDEE : "attendees (table: attendees)"
    CLOCKWORK_SYNC_APPOINTMENT ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING : "Mapping"
    EXTERNAL_APPOINTMENT ||--o{ EXTERNAL_ATTENDEE : "Attendees (incl. Organizer)"
    EXTERNAL_APPOINTMENT ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING : "Mapping"
    CLOCKWORK_EXTERNAL_APP_MAPPING {
        int AppointmentMappingsClockWorkOutlookid PK
        datetime ClockWorkLastModifiedDate "nullable; live rows max out 2020-09-29"
        datetime OutlookLastModifiedDate "nullable; live rows max out 2020-09-29"
    }
    CLOCKWORK_EXTERNAL_APP_MAPPING }o--|| CLOCKWORK_SYNC_APPOINTMENT : "ClockWorkAppointmentId -- 83,236 rows, ran for years, dormant since 2020-09-29"
    CLOCKWORK_EXTERNAL_APP_MAPPING ||--o| CLOCKWORK_EXTERNAL_APP_MAPPING_GLOBAL_ID : "OutlookGlobalAppointmentId -- 85,198 rows"

    %% Second, newer DB-confirmed mechanism (created ~Jan 2025) — confirmed genuinely foreign to this
    %% entire decompile (absent even from the vendor's own self-update resource bundle). Drawn disconnected
    %% deliberately — whether it's currently active cannot be settled from a single zero-row snapshot.
    CALENDARSYNC_EXTERNAL_APPOINTMENT_INFO {
        int ExtAppInfoId PK
        string ExtAppId "staging key, not a FK to anything in this decompile"
        datetime LastModifiedDate "purge key, see proc_CalendarSync_RemoveOldExternalAppointments"
    }
    CALENDARSYNC_EXTERNAL_APPOINTMENT_ATTENDEES {
        int ExtAppAttendeeId PK
    }
    CALENDARSYNC_EXTERNAL_APPOINTMENT_INFO ||--o{ CALENDARSYNC_EXTERNAL_APPOINTMENT_ATTENDEES : "ExtAppId (naming-convention only) -- both tables 0 rows live, [NEEDS-HUMAN]"
```

## M11 — Courses, terms and registrations

```mermaid
erDiagram
    LUCOURSEDATA ||--o{ LUCOURSES : "subjectid (FK_LUCourses_LUCourseData)"
    LUCOURSEDATA ||--o{ LUCOURSES : "instructorid (FK_LUCourses_LUCourseData1) -- same table as subject"
    LUCOURSES ||--o{ LUCOURSEINSTRUCTOR : "lucourseid -- NO declared FK (naming convention only) -- 35,466 rows"
    LUCOURSES ||--o{ TIMETABLE : "lucourseid (FK_timetable_lucourses)"
    LUCOURSES ||--o{ COURSES : "LUCourseID (FK_Courses_LUCourses)"
    LUCOURSES ||--o{ LUCOURSEALTCONTACT : "lucourseid -- NO declared FK -- 0 rows live"
    PEOPLE ||--o{ COURSES : "personID (FK_Courses_People)"

    LUCOURSES {
        int LUCourseID PK
        int SubjectID FK
        int InstructorID FK "primary instructor"
        int instructorpermissionlevel "default 256 -- outside ePermissionForCourse's 0-7 range"
        int CrossListCode "default -1; drives function EquivalentCoursesAlt"
        string department "plain string, never FK'd to Departments"
    }
    LUCOURSEDATA {
        int luCourseDataID PK
        int lookupListType "0=subject, 1=instructor -- shared table"
        string username "legacy credential column, read-only use found"
        string passwordhash "legacy credential column, read-only use found"
    }
    LUCOURSEINSTRUCTOR {
        int lucourseid "no FK; composite PK (lucourseid, instructorid) -- added 2026-12-09, previously omitted"
        int instructorid "no FK; composite PK (lucourseid, instructorid) -- added 2026-12-09, previously omitted"
        bit ExemptAssignmentFromDataSync
    }
    TIMETABLE {
        int timetableid PK
        int lucourseid FK
        char timetabletype "'C' = course meeting pattern"
    }
    SEMESTER {
        int SemesterId PK "0 rows live - never reachable from any UI, confirmed"
    }
    COURSES {
        int CoursesID PK
        int personID FK
        int luCourseID FK
        int registrationstatus "eRegistrationStatus"
    }
```
*(`dbo.InstructorAllowed`'s live bitmask check was found commented out as of a 2026-10-08 schema change —
see Security findings in `PROGRESS.md`. `Departments` confirmed 0 rows, dead.)*

## M12 — Instructor portal

```mermaid
erDiagram
    USERINSTRUCTOR {
        int userinstructorid PK
        string password "legacy SHA1 hash"
        string token "unused -- an abandoned password-reset-by-token feature"
        datetime tokenexpiry "unused"
        datetime datelastloggedin
    }
    LOOKUP_COURSE ||--o| LOOKUP_INSTRUCTOR : "lucourses.instructorid, nullable (soft — M11)"
    LOOKUP_COURSE ||--o{ LOOKUP_INSTRUCTOR : "LuCourseInstructor junction -- 35,466 rows live"
    LOOKUP_COURSE ||--o| ALTERNATE_CONTACT : "lucourses.alternatecontactid, nullable (soft — M11)"
    LOOKUP_COURSE ||--o{ ALTERNATE_CONTACT : "LuCourseAltContact junction -- 0 rows live"
    ALTERNATE_CONTACT {
        int alternatecontactid PK "1 row ever, created 2015, never touched since"
        int altpermissionlevel "ePermissionForCourse bits -- still correctly enforced by AltContactAllowed"
    }
    LOOKUP_COURSE ||--o{ TEST : "appointmentcourses.lucourseid (M08, soft)"
    TEST {
        int InstructorAcknowledgeValue "written by this module's upload wizard"
        datetime InstructorAcknowledgeDate "written by this module's upload wizard"
    }
```

## M13 — Service providers (notetaking, tutoring)

```mermaid
erDiagram
    SERVICEPROVIDERS {
        int ServiceProviderId PK
        bit isactive
    }
    SERVICEPROVIDERAPPLICATIONS {
        int ServiceProviderApplicationId PK
        int ServiceProviderId "no enforced FK"
        int serviceprovidertype
    }
    SERVICEPROVIDERAPPLICATIONCOURSES {
        int ServiceProviderApplicationCourseId PK
        int lucourseid "no enforced FK"
    }
    SERVICEPROVIDERREQUESTS {
        int ServiceProviderRequestID PK
        int ServiceProviderId FK
        bit IsActive
    }
    SERVICEPROVIDERREQUESTSHISTORY {
        int serviceproviderrequesthistoryid PK
        int ServiceProviderId FK "0 rows live; corrected 2026-12-09: NOT zero C# references -- NotetakingDAO.CancelNotetakerAssignment writes to this table (INSERT...SELECT * FROM #t1) and is wired end-to-end (INotetaking WCF contract -> real caller user_NotetakingStudents_DontRequireNotetaker.cs); QS_Select_StudentsCourses also reads it live via a LEFT JOIN/COUNT"
    }
    NOTETAKERDOCUMENT {
        int NotetakerDocumentID PK "0 rows live"
    }
    NOTETAKERDOCUMENTSTUDENTDOWNLOADS {
        int personid "0 rows live"
    }
    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERAPPLICATIONS : "applies (name-convention join)"
    SERVICEPROVIDERAPPLICATIONS ||--o{ SERVICEPROVIDERAPPLICATIONCOURSES : "registers for (name-convention join)"
    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERREQUESTS : "assigned to (FK enforced) -- 7/23 rows: real but very light usage"
    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERREQUESTSHISTORY : "history shadow (FK enforced, 0 rows live)"
    SERVICEPROVIDERS ||--o{ NOTETAKERDOCUMENT : "uploads, Notetaking (name-convention join, 0 rows live)"
    NOTETAKERDOCUMENT ||--o{ NOTETAKERDOCUMENTSTUDENTDOWNLOADS : "downloaded by (name-convention join, 0 rows live)"
```
*(The "current" ServiceProvider model — `SPProvider`/`SPRequest`/`SPRequestCourse`/`SPRequestEvent` —
is confirmed absent from the live schema entirely, not merely unused; omitted from this diagram. See
`modules/M13-service-providers.md` for that design-only diagram, kept for the record.)*

## M14 — Alternative format and inventory

**Alternative Format** (19 tables; confirmed **zero rows in every table** except the seeded status lookup —
the most elaborately built sub-system in the codebase, essentially unused in production):

```mermaid
erDiagram
    AlternativeFormat_Publisher {
        int PublisherID PK
    }
    AlternativeFormat_MediaContent {
        uniqueidentifier MediaContentID PK
        int PublisherID FK
        varchar ISBN
    }
    AlternativeFormat_MediaContent_x_MediaContentFormat {
        int MediaContentPerFormatID PK
        uniqueidentifier FKMediaContentID FK
    }
    AlternativeFormat_MediaContentFile {
        int MediaContentFileID PK
        int FKMediaContentFormatID FK
        bit IsReusable
        int UniqueOwner
    }
    AlternativeFormat_StudentMediaRequest {
        int StudentMediaRequestID PK
    }
    AlternativeFormat_StudentMediaRequestDetail {
        int StudentMediaRequestDetailId PK
        int FKStudentMediaRequestID FK
        uniqueidentifier FKMediaContentID FK
    }
    AlternativeFormat_ProofOfPurchaseInfo {
        int ProofOfPurchaseID PK
        bit IsActive "a recycled singleton row - silently un-rejects on re-upload"
    }
    AlternativeFormat_MediaJob {
        int MediaJobID PK
        int FKMediaContentPerFormatID FK
    }
    AlternativeFormat_Cancelled_MediaJob {
        int MediaJobID PK "real physical table - current DAO writes here, not the old Archive table"
    }
    AlternativeFormat_Completed_MediaJob {
        int MediaJobID PK "real physical table - current DAO writes here, not the old Archive table"
    }
    AlternativeFormat_MediaJob_x_Volunteer {
        int JobVolunteerId PK
        bit IsActive
    }

    AlternativeFormat_Publisher ||--o{ AlternativeFormat_MediaContent : "PublisherID, SET_NULL"
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_MediaContent_x_MediaContentFormat : "FKMediaContentID, CASCADE"
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_MediaContentFile : FKMediaContentFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_MediaJob : FKMediaContentPerFormatID
    AlternativeFormat_MediaContent_x_MediaContentFormat ||--o{ AlternativeFormat_StudentMediaRequestDetail : FKMediaContentPerFormatId
    AlternativeFormat_MediaContent ||--o{ AlternativeFormat_ProofOfPurchaseInfo : FK_MediaContentUniqueID
    AlternativeFormat_StudentMediaRequest ||--o{ AlternativeFormat_StudentMediaRequestDetail : FKStudentMediaRequestID
    AlternativeFormat_ProofOfPurchaseInfo ||--o{ AlternativeFormat_StudentMediaRequestDetail : "FKProofOfPurchaseID, SET_NULL"
```

**Inventory** (15 tables — almost entirely real, enforced FKs, in contrast to Alt-Format above; confirmed
**live** with real recent data despite zero UI callers anywhere in the decompiled code):

```mermaid
erDiagram
    InventoryV2_Product {
        uniqueidentifier ProductUniqueID PK "142 rows live"
        varchar CategoryName FK
        int LocationID FK
        varchar BarCode
    }
    InventoryV2_ProductSnapshot {
        int ProductSnapshotID PK "852 rows, most recently modified 2026-04-07"
        uniqueidentifier ProductUniqueID "naming-convention only, deliberately not FK'd so history survives deletion"
    }
    InventoryV2_LoanGroup {
        int LoanGroupId PK
        int LocationID FK
    }
    InventoryV2_ActiveLoan {
        int LoanID PK
        uniqueidentifier ProductUniqueID FK
    }
    InventoryV2_ReturnedLoan {
        int LoanID PK
        uniqueidentifier ProductUniqueID "naming-convention only"
    }
    InventoryV2_Reservation {
        int ReservationID PK
        uniqueidentifier ProductUniqueId FK
    }

    InventoryV2_LoanGroup ||--o{ InventoryV2_ActiveLoan : LoanGroupId
    InventoryV2_Product ||--o{ InventoryV2_ActiveLoan : ProductUniqueID
    InventoryV2_Product ||--o{ InventoryV2_Reservation : ProductUniqueId
    InventoryV2_LoanGroup ||--o{ InventoryV2_ReturnedLoan : LoanGroupId
```
*(Full 19-entity and 15-entity diagrams, with every lookup/status table, are in
`modules/M14-altformat-inventory.md`.)*

## M15 — Veterans

```mermaid
erDiagram
    PERSON ||--o{ InfoPM : "LIVE, confirmed in prod: one PerDate 'package' row per term"
    InfoPM ||--o{ MainInfoPM : "chapter/benefit-form/agreement/review field values -- 11,229 rows"
    InfoPM ||--o{ DateTimeInfoPM : "date-typed field values -- 3,524 rows"
    PERSON ||--o{ MainInfoPS : "LIVE, confirmed in prod: static per-student fields"

    InfoPM { int appointmentid PK int personid FK int screennum }
    MainInfoPM { int DataID PK int appointmentid FK int controlid int controlvalue }
    DateTimeInfoPM { int DataID PK int appointmentid FK datetime controlvalue }

    VETS_BENEFIT_APPLICATION { guid BenefitApplicationId PK "NEVER PROVISIONED - table absent from live DB entirely" }
    VETS_CHAPTER { guid ChapterId PK "NEVER PROVISIONED" }
    VETS_BENEFIT_APPLICATION ||--o| VETS_CHAPTER : "NEVER PROVISIONED"
```

## M16 — Forms, surveys, workflows (the dynamic-forms engine)

```mermaid
erDiagram
    SCREEN {
        int ScreenNum PK
        string FormType "eDynamicFormType - selects which postfix's table family"
    }
    DYNAMIC_CONTROL {
        int ControlId PK
        string ControlCode "eControlCode - selects StorageLocation"
    }
    SCREEN_DATA {
        int ScreenDataID PK
        int ScreenNum FK
        int PersonID "convention only - no declared FK to People (corrected 2026-12-09; only ScreenNum has a real FK, FK_ScreenData_Screens1)"
        datetime DateModified
    }
    VALUE_TABLE_FAMILY {
        int DataId PK
        int PersonId FK
        int ControlId FK
        variant ControlValue "int/varbinary/datetime/varbinary+metadata depending on which of the 4 tables"
    }
    ARCHIVE_VALUE_TABLE_FAMILY {
        int ArchiveDataId PK
        bool WasDeleted
    }
    ONLINE_FORM_SUBMISSION {
        int PeopleOnlineFormId PK
        int PersonId FK "nullable - anonymous allowed"
    }
    FORM_APPROVAL {
        guid FormApprovalId PK
        string CurrentState "eFormApprovalState - 0 live rows"
    }
    CUSTOM_FORM {
        guid CustomFormId PK
        string Xml "whole schema, one document - 0 live rows"
    }
    PERSON { int PersonId PK }

    SCREEN ||--o{ DYNAMIC_CONTROL : "placed on"
    SCREEN ||--o{ SCREEN_DATA : "existence/freshness tracker -- 75,013 rows live"
    DYNAMIC_CONTROL ||--o{ VALUE_TABLE_FAMILY : "value in maininfo{postfix}/otherinfo{postfix}/datetimeinfo{postfix}/imageinfo{postfix}"
    VALUE_TABLE_FAMILY ||--o{ ARCHIVE_VALUE_TABLE_FAMILY : "edit/delete history - up to 3 uncoordinated generations for PS"
    PERSON ||--o{ VALUE_TABLE_FAMILY : owns
    SCREEN ||--o{ FORM_APPROVAL : "gates sign-off for - 0 live rows"
    CUSTOM_FORM ||--o{ ONLINE_FORM_SUBMISSION : "(illustrative - see file for full CustomForm chain, 0 live rows)"
```
*(This is the generic infrastructure every `*PS`/`*PM`/`*PC`/etc. dynamic-form table family in every other
module's diagram is an instance of. Full resolved postfix-to-entity-type table — `PS`, `PA`, `AN`,
`AccommodationPS`, `PM`, `InstructorPM`, `PC`, `WL`, `PI`, `Survey`, `OnlineForm`, `PAF`, `PJA`, `Intake`,
plus the debunked `PJC` and the unresolved `Hide`/`Hide2`/`pie` — is in
`modules/M16-forms-surveys-workflows.md`.)*

## M17 — Documents, templates, email

```mermaid
erDiagram
    EMAILTEMPLATEGROUPS ||--o{ EMAILTEMPLATES : "templategroupid FK - confirmed live FK"
    EMAILTEMPLATES ||--o| EMAILBASEDTEMPLATES : "is-an-email-template flag/content (VIEW, not a table)"
    EMAILHISTORY }o..|| EMAILTEMPLATES : "templateid -- 105,574 rows, heaviest-used mechanism in the system; corrected 2026-12-09: no FK constraint exists (EmailHistory's only 2 real FKs are personid/sentby -> People) -- should be dotted, not solid"
    %% Corrected 2026-12-09: removed a drawn "TEMPFILES }o--|| TEMPFILECONTEXT" relationship -- TEMPFILECONTEXT
    %% is not a table under any name/casing in the live schema. TempFiles' own UsageCode/GroupName columns
    %% (added to its entity block below) already provide the "scope" this phantom relationship implied.

    EMAILTEMPLATES { int templateid PK int templategroupid FK bit isactive }
    EMAILTEMPLATEGROUPS { int templategroupid PK varchar templategroupname }
    EMAILHISTORY { int personid FK int templateid "no FK constraint, corrected 2026-12-09" datetime datesent bit successful }
    TEMPFILES { int TempFileId PK varbinary FileBytes string UsageCode "corrected 2026-12-09: scope lives on this one real table itself" string GroupName "corrected 2026-12-09: scope lives on this one real table itself" }
```
*(FileStorage — `FileStorage_Files`/`FileStorage_TempFiles` plus the 4 `sp_FileStorage_*` procedures — is
owned by M22, confirmed dead at the DB layer (metadata tables empty, byte tables and all 4 procs absent
from the live database); see M22 below rather than here, to avoid documenting it twice.)*

## M18 — Reports engine

```mermaid
erDiagram
    SearchGroupInfo ||--o{ SearchInfo : "SearchGroupID FK"
    SearchInfo ||--o{ SearchFunctions : "SearchInfoID FK"
    SearchFunctions }o--|| SearchFunctionCodes : "FunctionCode FK - only 11 rows vs 128 enum members (corrected 2026-12-09 from ~156 -- direct count of ReportFunctions.FunctionCode)"
    SearchInfo }o--|| SearchChartInfo : "searchChartInfoID FK, defaults to 1 - undocumented charting feature, only 1 row exists"
    SearchInfo ||..o{ ReportFileReportIdMatching : "reportid -- corrected 2026-12-09: no FK constraint exists, should be dotted not solid"
    ReportFileReportIdMatching }o..|| ReportFiles : "reportfileid -- 0 rows, fully built, never used; corrected 2026-12-09: no FK constraint exists, should be dotted not solid"
    SearchInfo ||..o{ SearchInfoExecuteLog : "119,337 rows, heavily used -- sharpens the no-permission-check concern; corrected 2026-12-09: no FK constraint exists (SearchInfoExecuteLog.ReportId is a name-convention join, not enforced), should be dotted not solid"

    SearchInfo { int SearchInfoID PK int SearchGroupID FK varbinary BuiltByTpro "tamper check lives here, not a separate archive table" }
    SearchGroupInfo { int SearchGroupInfoID PK varchar GroupTitle }
    SearchFunctions { int SearchFunctionID PK int FunctionCode FK bit RunOnClient }
    SearchFunctionCodes { int FunctionCode PK varchar FunctionDescription }
    SearchChartInfo { int SearchChartInfoID PK varchar ChartTitle }
```

## M19 — Data sync and integration

```mermaid
erDiagram
    PEOPLE_INTAKE ||..o{ MAININFOINTAKE : "staged PerStudent fields; corrected 2026-12-09: no FK constraint exists (app-level join on personid only), should be dotted not solid"
    PEOPLE_INTAKE ||..o{ OTHERINFOINTAKE : "staged PerStudent fields (encrypted); corrected 2026-12-09: no FK constraint exists (app-level join on personid only), should be dotted not solid"
    MAININFOINTAKE }o..o{ MAININFOPS : "copied by (personid,controlid) - no dataid scoping, confirmed defect: can silently overwrite all historical rows, not just the latest"

    PEOPLE_INTAKE { int personid "fake/intake person id" bit isactive "soft-deactivated on finalize" }

    CAL_ACOMS_LETTERS { int letter_id PK varchar term_code varchar student_number datetime2 released }
    CAL_ACOMS_STUDENT_ADVISORS { int student_advisor_id PK varchar spriden_id "Banner SIS surrogate key" }
    CAL_ACOMS_ACCOMMODATIONS { int accommodation_id PK }
```
*(The `cal_acoms` block is drawn with no relationship lines to anything — zero FKs exist, confirmed, and
zero references anywhere in any live stored procedure/view/function body either. Almost certainly the
staging side of the plan's known "CAL ACOMS" sync, but currently empty and with no visible write path —
`[NEEDS-HUMAN]`, see `PROGRESS.md`.)*

## M20 — Jobs and scheduling

```mermaid
erDiagram
    ClockWorkServerJobInfo ||--o{ ClockWorkServerJobStep : "FK_JobId, ON DELETE CASCADE"
    ClockWorkServerJobInfo ||--o{ ClockWorkServerJobExecutionLog : "FK_JobId, ON DELETE CASCADE -- 15,323 rows, ran again the same day as this export"
    DailyJobTask ..o{ DailyJobTaskResult : "convention only, no FK constraint"

    ClockWorkServerJobInfo { int JobId PK datetime LastRunStartDatetime "live: 2026-11-04, confirmed active" }
    ClockWorkServerJobExecutionLog { int JobLogId PK varchar JobExecutionStatus "most recent 200 rows: 100% Success" }
    DailyJobTask { int WindowsTaskJobID PK datetime lastrunstartdate "live: NULL, table is EMPTY - confirmed retired, not just dormant" }
    DailyJobTaskResult { int WindowsTaskJobResultId PK "1,549 rows - history preserved even though config was removed" }
```

## M21 — Audit, snapshots, lifecycle

```mermaid
erDiagram
    APPOINTMENTS_MODIFIED_DATES ||--|| APPOINTMENT_LAST_MODIFIED_DATE_VIEW : "GROUP BY MAX -- confirmed M21's, not M05's"
    ARCHIVE_APPOINTMENTS ||--|| DELETED_APPOINTMENTS_VIEW : "WHERE auditaction='DEL' -- confirmed M21's, not M05's"
    DELETED_APPOINTMENTS_VIEW ||--o{ APPOINTMENT_NOTES_ARCHIVE : "joined for archived custom-field values"

    APPOINTMENTS_MODIFIED_DATES { int AppointmentsModifiedDatesID PK "1,231,830 rows" bool changed_room bool changed_memo }
    ARCHIVE_APPOINTMENTS { int AppointmentID FK "1,642,346 rows, no PK found - append-only" string auditaction "'PRE' (this module) and 'DEL' (M05, confirmed via view)" }
    APPOINTMENT_LAST_MODIFIED_DATE_VIEW { int appointmentid "view AppointmentLastModifiedDate" }
    DELETED_APPOINTMENTS_VIEW { int appointmentid "view DeletedAppointments" }
    APPOINTMENT_NOTES_ARCHIVE { int ArchiveDataID PK "table AppointmentNotesArchive - not previously documented, 311 rows" }
```
*(`MarkedForDeletionItem`/`Job` run on a separate `ClockWorkTracking` connection outside this export's
scope — confirmed absent here as expected, not a contradiction. Full diagram in
`modules/M21-audit-snapshots-lifecycle.md`.)*

## M22 — Platform and administration

```mermaid
erDiagram
    LICENSEKEY ..o{ DEADLICENSEKEYINFO : "confirmed dead"
    DEADLICENSEKEYINFO { int ID PK "table LicenseSystem_LicenseKeyInfo - CONFIRMED DEAD, 0 rows, no code reference, traced to a 2010 schema-upgrade script" }
```
*(Full diagram — `SETTINGGROUP`/`SETTING`/`AppSetting`/`MISCTABLE`/`MISCSAFE`/`LICENSEKEY`
(`LicenseSystem_LicenseInfo`/`_ProductInfo`, 21 rows each)/`UPDATESTATUS`/`MULTIACCESSINFO` — is in
`modules/M22-platform-admin.md`. FileStorage (`FileStorage_Files`/`_TempFiles` + 4 `sp_FileStorage_*`
procedures) is also documented here as this module's, confirmed dead at the DB layer.)*

## M23 — Billing and invoicing

```mermaid
erDiagram
    INVOICE ||--o{ INVOICEITEM : "line items"
    INVOICEITEM }o--|| INVOICABLEITEM : "catalog reference"
    INVOICE ||--o{ INVOICEPAYMENT : "payments applied"
    INVOICEPAYMENT }o--|| PAYMENT : "allocated from"
    PAYMENT ||--o{ PAYMENTITEM : "method/amount slices"
    INVOICABLEITEM ||--|| TAXRULE : "per-item tax bitmask"
    TAXRULE }o..o{ TAXAMOUNT : "matched by slot index, never populated"
```
*(None of these 8 entities (corrected 2026-12-09 from "7" — Invoice, InvoiceItem, InvoicableItem,
InvoicePayment, Payment, PaymentItem, TaxRule, TaxAmount) exist as tables in the live database — confirmed via full-text search of the
complete schema and object inventory. The one nearby object, `PaymentMethods` (3 rows), is not this
domain's at all — it's M07 Workshops' fee-tracking lookup. This diagram is kept unchanged from Phase 3,
annotated as confirmed design-only, because nothing here has ever had live backing.)*

---

*Assembled 2026-11-05 from the Phase 4 step 3 subagent reports. See `PROGRESS.md`'s session log for the
full narrative and `synthesis/rebuild-scope-draft.md` for what this usage evidence implies for scope.*
