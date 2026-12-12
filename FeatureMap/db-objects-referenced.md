# DB Objects Referenced

Running list of database objects (tables, stored procedures, views) called from first-party code, keyed by
module once Phase 2 assigns them. This file is seeded from Phase 1 evidence (the `Common.DAO`/`Common.DAO.Impl`
survey) and will be appended to as each Phase 2 module is written — see `CLOCKWORK_FEATURE_MAP_PLAN.md` §2
step 5 and §5 (Phase 4 export-query generation consumes this file).

## Access pattern summary

- **Dominant**: raw ADO.NET with inline, hand-written SQL text through `Databases.DatabaseLayer`
  (`DatabaseLayerFactory.GetDatabaseLayer(eDatabaseConnectionStringName.ClockWork, tenantId)`). 173 of 382
  files in `Common.DAO.Impl` call `ExecuteQueryReader`/`ExecuteNonQuery`/`ExecuteScalar` directly with inline
  SQL (lower-case table/column names, e.g. `appointmenttypes`, `screens`, `dynamiccontrols`, `websettings2`,
  `people`, `userinfo`, `groups`, `peoplegroups`, `settings`, `permissions`). Identity values returned via
  `SCOPE_IDENTITY()` output parameters.
- **Secondary**: named stored procedures (`sp_<Area>_<Verb>` convention), ~20 files, reserved for
  complex/multi-step or performance-sensitive operations (list below).
- **No ORM**: Entity Framework is present as a dependency but zero first-party code derives from `DbContext`.
- **External DB support**: `Common.DAO.Reports.Impl.ReportDAO.RunReportSqlExternal` can run arbitrary SQL
  against an external SQL Server/OLEDB/ODBC source selected by `eExternalQueryDatabaseType` — relevant for
  the Reports module (M18) and for understanding what data can leave/enter ClockWork via custom reports.
- **University-system access**: three separate mechanisms, not one (see `00-assembly-map.md` §1.9) —
  `FlatFileDataSync` (CSV→`CUSTOM_*` tables via OLEDB), `UnivDataAccess` (generic ad-hoc OLEDB), and
  `ClockWorkBridge` (WCF over a local named pipe to a separate `DataSyncBridge.svc` process).

## Stored procedures found (Phase 1 evidence — not exhaustive, Phase 2 will add more)

| Procedure | Called from | Module (tentative) |
|---|---|---|
| `sp_AlternateFormat_SearchMediaContent` | `Common.DAO.Impl/AlternativeFormat/MediaContentDAO.cs` | M14 |
| `sp_AlternateFormat_SearchMediaContentUsingEquivalentCoursesAlt` (+`_UserDefined`) | same | M14 |
| `sp_AlternateFormat_MediaContentById` | same | M14 |
| `sp_AlternateFormat_MediaContentByISBN` | same | M14 |
| `sp_AlternateFormat_MediaContentByCourseUsingEquivalentCoursesAlt` (+`_UserDefined`) | same | M14 |
| `sp_TestBooking_ClassTestDefinitionByExamId` | `Common.DAO.Impl/AppointmentsTestBooking/TestExamBookingViewDAO.cs` | M08 |
| `sp_TestBooking_ClassTestDefinitionWithExtendedInfo` (+`ByExamId`) | same | M08 |
| `sp_TestBooking_LoadBookingsFull` (+`ByAppId`) | same | M08 |
| `sp_TestBooking_LoadBookingsSmall` (+`ByAppId`) | same | M08 |
| `sp_TestBooking_UnbookedStudents` | same | M08 |
| `sp_TestBooking_UnbookedFinalExams` | `Common.DAO.Impl/AppointmentsTestExamViews/FinalExamsViewDAO.cs` | M08 |
| `sp_AppSync_LoadAppointmentSync` (+`s`) | `Common.DAO.Impl/AppointmentSync/ClockWorkSyncDAO.cs` | M10 |
| `sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate` | `Common.DAO.Impl/AppointmentsCalendar/AppointmentFastLoadDAO.cs` | M05 |
| `sp_ChangeAppointmentsReminderStatus` | `Common.DAO.Impl/AppointmentsReminder/AppointmentsReminderDAO.cs` | M09 |
| `sp_ClockWorkServerJob_AddJobStep` (+`RemoveJobStep`, `UpdateJobStep`, `UpdateJob`) | `Common.DAO.Impl/ClockWorkServerJob/ClockWorkServerJobDAO.cs` | M20 |
| `sp_CourseReg_GetStudentsWithAccommInfosForCourses` | `Common.DAO.Impl/CourseRegistrations/CourseRegistrationDAO.cs` | M11 |
| `sp_FileStorage_DeleteTempFilesData` (+`MoveTempFileDataToPersistentStorage`, `MoveTempFileToPersistentStorage`, `DeleteTempFilesOlderThan`) | `Common.DAO.Impl/FileStorages/DbFilesStorageDAO.cs` | M17 |
| `sp_Inventory_ReturnLoan` | `Common.DAO.Impl/Inventory/InventoryLoanDAO.cs` | M14 |
| `sp_Inventory_CreateProduct` (+`UpdateProduct`) | `Common.DAO.Impl/Inventory/InventoryProductDAO.cs` | M14 |
| `sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved` | `Common.DAO.Impl/LookupCourses/LookupInstructorDAO.cs` | M12 |
| `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` | `Common.DAO.Impl/MarkedForDeletion/MarkedForDeletionItemDAO.cs` | M21 |
| `sp_SelfReg_AccommodationRequestHistory` | `Common.DAO.Impl/StudentAccommodationRequests/StudentAccommodationRequestDAO.cs` | M04 |
| `sp_Tutoring_MyTutors` | `Common.DAO.Impl/Tutoring/StudentTuteeDAO.cs` | M13 |
| `sp_Tutoring_AllTutors` (+`TutorByPersonId`, `TutorSearch`) | `Common.DAO.Impl/Tutoring/TutorDAO.cs` | M13 |
| `sp_Students_MyStudents` | `Common.DAO.Impl/People/*` (M01) | M01 |
| `LoadPersonByPersonId` (+`LoadPersonsByPersonIds`, `LoadPersonByStudentNumber`) | `Common.DAO.Impl/People/*` (M01) | M01 |
| `CommonStaff` (+`CommonStaffByGroup`) | `Common.DAO.Impl/People/*` (M01) | M01 |
| `ActiveStudentPids` | `Common.DAO.Impl/People/*` (M01); also called from M11 | M01/M11 |
| `LoadUserSettings` (optional/existence-checked) | `Common.DAO.Impl/UserSettingsPermissions/*` (M02) | M02 |
| `sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved` | *(confirmed again independently by M11 — same proc as above, cross-referenced from `LookupCourses`)* | M11 |
| `sp_Calendar_AllowedAppointmentsToEditFromRecurringSet` | `Common.DAO.Impl/AppointmentsRecurring/*` (M05) | M05 |
| `sp_TestBooking_*` (7 total, see M08 module file for full list — includes the 6 already seeded above) | `Common.DAO.Impl/AppointmentsTestBooking/*`, `Common.DAO.Impl/AppointmentsTestExamViews/*` | M08 |
| `sp_SelfReg_AccommodationRequestHistory` *(confirmed again independently by M04)* | `Common.DAO.Impl/StudentAccommodationRequests/*` | M04 |

## Tables observed (inline SQL, non-exhaustive sample from Phase 1 + M01/M02/M11/M05/M06/M08/M03/M04/M07)

**Phase 1 sample**: `appointmenttypes`, `appointmenttypegroups`, `screens`, `dynamiccontrols`, `websettings2`, `people`,
`userinfo`, `groups`, `peoplegroups`, `settings`, `permissions`, `CUSTOM_courses`, `CUSTOM_data` (written by
`FlatFileSyncUtility`, OLEDB).

**M01 (People/accounts/identity)**: `people`, `peoplegroups`, `groups`/`Groups`, `common`, `perstudentdata`,
`userinfo`, `Messaging_Users`, `UserLogins`, `peoplelastaddition`, `peopledatesadded`, `peoplepreviousyears`,
`uniqueids`, `ClockWorkServer_AuthenticationSession`, `DynamicScreenControls`, `DynamicControls`,
`DateTimeInfoAccommodationPS`; function `splitorderids`.

**M02 (Permissions/user settings)**: `permissions`, `permissionsgroups`, `settings`, `settingsgroups`,
`groups` (join-only), `peoplegroups` (join-only), `misc`.

**M11 (Courses/terms/registrations)**: tables `lucourses`, `lucoursedata`, `lucourseinstructor`,
`lucoursealternatecontact`, `lucoursealtcontact`/`LuCourseAltContact`, `timetable`, `lucoursesessiondate`,
`semester`, `courses`, `Departments` (orphaned — see M11 module file); views `vInstructorList`,
`vAlternateContactList`; functions `dbo.InstructorAllowed`, `dbo.AltContactAllowed`, `splitorderids`
(confirms this function is shared across modules, not module-specific).

**M05 (Appointments core)**: tables `appointments`, `attendees`, `appointmentmemos`, `cancelreason`,
`appointmenttypes`/`appointmenttypegroups`, `appointmentsholidays`, `Availability2Items`/
`Availability2ItemsClosedDays`, plus `archive_*` tables, with cross-module joins into M11/M16/M21 tables.

**M06 (Availability/rooms/resources)**: tables `availabilityschedule`, `availabilitygroup`,
`Availability2Items`, `availability2marker`, `Seat` (plus read-joins to `people`/`peoplegroups`/`apps`);
function `splitorderids` (shared, confirmed again). No stored procedures in this module.

**M08 (Test/exam booking/proctoring)**: ~20 tables incl. `exams`, `appointmentcourses`, `examsitting`,
`examstatuslookup`, `examfiles`, `examrequest`; 3 views; 2 table-valued functions (names in
`modules/M08-test-exam-booking.md`).

**M03 (Intake/cases/student files)**: `infopc`, `infopcpeople`, `pcdata2`, `people_intake`,
`people_intake_status`, `Student_ConfidentialityAgreement`, `maininfops`, `OtherInfoPS`/`otherinfops`,
`OtherInfoPsFileUpload`, `studentfiletasks_task/note/completed`, plus dynamic-forms tables
(`DynamicScreenControls`, `lookuplists`, `maininfoIntake`).

**M04 (Accommodations/requests)**: `accommodations`, `accommodationdata`, the four `*infoaccommodationps`
value tables (`maininfo`/`otherinfo`/`datetimeinfo`/`imageinfo`), `accommodationsapproval`,
`accommodationloaissued`, `StudentCourseAccommodationRequest`(+`ModificationRequestItem`),
`archive_StudentCourseAccommodationRequest` (on a **separate `ClockWorkTracking` connection**, not the main
DB — note for Phase 4 export-query generation), function `dbo.AccommodationsCourseOrTemplate`.

**M07 (Workshops)**: `Workshops`, `appointmentworkshops`, `appointments`/`apps`, `attendees`,
`appointmenttypes`, `appointmenttypegroups`, `people`, `peoplegroups`, `otherinfops`; function
`splitorderids` (shared, confirmed again).

**M12 (Instructor portal)**: table `userinstructor` (legacy password column); inline SQL constants
`QS_Select_CourseInfo`, `QS_Select_InstructorByEmail2`, `QS_UPDATE_UpdateInstructorPassword`,
`QS_Update_ExamInfo`; stored proc `sp_Instructor_GetStudentsCoursesLettersAllowed`; plus read/write touches
on M08/M11-owned tables (`exams`, `examfiles`, `appointmentcourses`, `lucoursedata`,
`lucoursealternatecontact`) — no new tables of its own, confirming M12's presentation-only scope.

**M09 (Reminders/notifications/alerts)**: stored procs `sp_LoadAppointmentsReminder`,
`sp_ChangeAppointmentsReminderStatus` (confirmed again); tables
`AppointmentsReminder_Notification`/`_PeopleExclusionList`/`_GroupInclusionList`, `Communications`
(confirmed dead — no writer or reader found), `Tasks`/`TaskGroups`/`TaskNotes`/`TaskClients`.

**M13 (Service providers)**: legacy/live tables `serviceproviders`, `serviceproviderrequests`,
`serviceproviderapplications`, `serviceproviderapplicationcourses`, `notetakerdocument`,
`NotetakerDocumentStudentDownloads`; a fully-built but **confirmed-absent-from-the-live-schema-entirely**
parallel "current" architecture whose C# DAOs contain real inline SQL naming `spprovider`, `sprequest`,
`sprequestcourse`, `sprequestevent` (+7 more SP-prefixed lookup tables) — corrected 2026-12-09: these are
*not* "current-but-unused tables" (that phrasing is easily misread as live DB presence); `erd.md`'s M13
footer independently confirms none of these names exist as a table under any name/casing in the live
schema — the code evidence is real, the DB-level existence is not; stored procs
`sp_Tutoring_TutorSearch`/`TutorByPersonId`/`AllTutors`/`MyTutors` (confirmed live again),
`SPRequestsWithoutSubItems`/`SPRequestWithSubItems` (implemented but unused). **Bug flagged**: the current
model's `MergeDuplicateRequestsForTwoStudents` writes to the legacy `serviceproviderrequests` table
instead of its own `sprequest`.

**M14 (Alt format/inventory)**: 19 `AlternativeFormat_*` tables (corrected 2026-12-09 from 18) + 38
`sp_AlternateFormat_*` stored procedures (corrected from 32) (confirms and expands the 6 found in Phase 1 —
heavily proc-driven sub-domain); 15 `InventoryV2_*` tables (corrected from 16) but only 4
`sp_Inventory_*` procedures — the one figure in this bullet that was already exactly right (heavily inline-SQL-driven instead — an
architectural inconsistency between the two sub-domains, noted by the module agent as likely built by
different hands).

**M16 (Forms/surveys/workflows)**: `screens`, `dynamiccontrols`, `dynamicscreencontrols`,
`lookupgroups`/`lookuplists`, the 4×18 `maininfo*`/`otherinfo*`/`datetimeinfo*`/`imageinfo*` table family
(confirms this pattern generalizes across all `eDynamicFormType` values, not just accommodations — see
M16 module file for the full postfix list), a second, unreconciled `per*data` table family (flagged
`[NEEDS-HUMAN]`), `CustomForm`, `CustomDataPerStudent/PerSemester/PerDate`, `FormApproval`/
`FormApprovalComment`, `OnlineForm`/`people_onlineForm`, `Survey`/`people_survey`.

**M17 (Documents/templates/email)**: `emailtemplates`, `emailtemplategroups`, `EmailBasedTemplates`,
`emailhistory`, `emailtemplatefiles`, `tempfiles`; plus `FileStorage_Files/FilesData/TempFiles/TempFilesData`
and `sp_FileStorage_DeleteTempFilesData`/`DeleteTempFilesOlderThan`/`MoveTempFileDataToPersistentStorage`/
`MoveTempFileToPersistentStorage` (confirmed again, flagged M22-owned per M17's resolution of the
`FileStorage` module-fit question).

**M10 (Calendar sync)**: `AppointmentMappingsClockWorkOutlook`(+`GlobalAppointmentId`), shared
`appointments`/`attendees`/`appointmentmemos`/`archive_*` tables (cross-ref M05/M21),
`appointmentsmodifieddates`, `AppointmentsFastLoad` (cross-ref M05's fast-load cache), generic `miscsafe`
key/value table; stored procs `sp_AppSync_LoadAppointmentSync`/`sp_AppSync_LoadAppointmentsSync`
(confirmed again, 120s timeout noted).

**M15 (Veterans)**: live system uses generic `infopm`/`maininfopm`/`maininfops` PerDate/PerStudent tables
(DynamicForms-backed, no dedicated tables). Dead `Vets` model has its own real but unused tables:
`VetsBenefitApplication`, `VetsChapter`, write-only `VetsBenefitApplicationHistory`,
read-only-no-writer `VetsBenefitApplicationStatusDetailNotes`. No stored procedures either side.

**M18 (Reports engine)**: tables `searchinfo` (Report), `searchgroupinfo` (ReportGroup), `searchfunctions`
(ReportFunction), `reportfiles`/`ReportFileReportIdMatching` (FormattedReport), `ReportLastExecutions`,
`SearchInfoExecuteLog`, `SearchInfoArchive`, `websettings2`; utility tables `splitorderids`/
`splitstrings2`/`UniqueDatabaseName2` (confirms `splitorderids` is genuinely shared infrastructure, now
seen in 5+ modules).

**M19 (Data sync/integration)**: `CUSTOM_<name>` (dynamically named, e.g. `CUSTOM_courses`, `CUSTOM_data`),
`CUSTOM_ExternalInternalMappings`, `BatchDataSyncLog`, `LUCourses`/`lucourses`, `lucourseinstructor`,
`lucoursedata`, `timetable`, `lucoursealternatecontact`/`LuCourseAltContact`, `courses`,
`serviceproviderapplicationcourses`, plus ~24 tables touched by `MergeDuplicateCoursesDAO.
ExecuteCourseMergeActions` (full list in `modules/M19-data-sync-integration.md`), `otherinfops`/
`otherinfopa`/`otherinfoaccommodationps` (legacy dynamic-data re-encryption), `imageinfops`,
`websettings2` (confirmed shared with M18 again); functions `splitstrings2`, `splitorderids` (both
confirmed shared infrastructure, now seen in 6+ modules).

**M20 (Jobs/scheduling)**: `ClockWorkServerJob_JobInfo`/`_JobSteps`/`_ExecutionLogs`, `windowstaskjob`/
`windowstaskjobsetresults`/`WindowsTaskJobResult` (the older Windows-Task-Scheduler-based
`ClockWorkDailyJob` system); stored procs `sp_ClockWorkServerJob_{AddJobStep,RemoveJobStep,UpdateJobStep,
UpdateJob}` (confirmed again).

**M21 (Audit/snapshots/lifecycle)**: `sp_MAINT_MARKEDFORDELETION_MarkForDeletion` (confirmed again, noted
to run on a **separate `ClockWorkTracking` connection**, not the main DB — same separate-connection
pattern M04 found for `archive_StudentCourseAccommodationRequest`); `appointmentsmodifieddates`/
`appointmentsdeleteddates`/`archive_appointments`; `sp_helpuser`.

**M22 (Platform/administration)**: `websettings2` (the "modern Setting catalog" — confirmed heavily used
live, ~878 codes), `misc` (hit by 4 separate, uncoordinated DAOs — confirmed architectural inconsistency),
`miscsafe`, `LicenseSystem_LicenseInfo`, `LicenseSystem_ProductInfo`/`LicensingSystem_ProductInfo`
(inconsistent naming between two DAO methods for the same table), `UpdatingSystem_UpdateStatus`; read-only
use of `people`/`userinfo`/`peoplegroups` by two admin diagnostic pages implementing their own ad hoc
re-authentication. **Not a DB object but noted for Phase 4/5**: server connection info is read from the
**Windows registry** (`HKLM\...\ClockWorkServer Application\<instance>\...`), not the database — a
deployment dependency that won't show up in any SQL export.

**M23 (Billing/Invoicing)**: none found — no DAO exists for this domain at all, so no SQL text, stored
procedure, or table name was ever observed in code. **Phase 4 action item**: the export-queries.sql should
specifically check `INFORMATION_SCHEMA.TABLES` for any `invoice`/`payment`/`invoicableitem`-shaped table
names in the live DB — that's the only remaining way to determine whether this feature was ever actually
turned on at any site, since the code gives no further evidence either way.

## Phase 4: live-database objects confirmed, not previously known from code (2026-11-05)

Phase 2 could only see what first-party C# code referenced by name. The live database export
(`data-model/db-export/`) exposed roughly 150 stored procedures/views/functions total — a large share of
them never named in any C# source anywhere, because T-SQL isn't visible in a .NET decompile. Full detail,
business-rule fold-in, and evidence tags are in each module's own file; this is just the object inventory,
so a future search for "does X exist" starts here instead of re-deriving it. (Phase 4's targeted checks
also resolved every open question this file previously flagged for M23/M20/M10/M15/M14/M21 — see
`PROGRESS.md`'s Open questions log rather than duplicating the resolutions here.)

- **M01**: `sp_DATABASE_DeleteStudent`/`sp_DATABASE_DeleteStudentData` (the real ~70-table cascading hard
  delete behind "permanently delete student," confirmed actively called, not DBA-only tooling);
  `ActiveStudentPersonIds`/`ActiveStudentPersonIdsCustomFilter`; `CommonStaff`/`CommonStaffByGroup`; views
  `Staff`/`staffinfo`/`PeopleMinGroup`/`peoplestudents`/`StudentActivationDates`; confirmed `Messaging_Users`
  is a VIEW, not a table; **corrected 2026-12-09:** `common`/`perstudentdata` (read by
  `StudentCommonInfoManager`) are WRONG as previously stated here — both DO exist live, as views (not base
  tables), and their bodies contain exactly the columns the C# code's read-only `SELECT`s select
  (`common.assignedcounsellorpid`; `perstudentdata.{PersonID,ControlID,valbytes}`) — those C# paths are not
  dead; if anything the evidence shows they would execute successfully. (Contrast with the correctly-worded
  sibling claim just above, that `Messaging_Users` "is a VIEW, not a table" — this entry should have matched
  that phrasing instead of asserting non-existence.)
- **M02**: no new objects; `LoadUserSettings`'s body confirmed to implement the documented
  person>group>everyone precedence exactly.
- **M03**: `intakedata2` (view), `LoadIntakeData` + `sp_intake_dataSyncIntakeData` (+4 helper procs) exposed
  as Reports-engine "Report Functions" — the likely answer to "how does staff process the intake queue";
  `sp_studentfiles_getfilesqueue`(`_bystudent`) (zero C# callers); `MainInfoPC`/`OtherInfoPC`/
  `DateTimeInfoPC`/`ImageInfoPC` (the real per-case value tables).
- **M04**: `AccommodationsTest` (225,755 rows — a major previously-undocumented M04/M08-boundary table) +
  its decode view `accommodationstestdata`; `accommodationdataactive`/`accommodationtemplateorcourse`/
  `studentcourseaccommodations` (three more independent "template or per-course" implementations);
  `caching_AccommodationsModified` (confirmed copy-paste bug — unions the wrong archive table three times);
  `archive_MainInfoAccommodationPS`/`_OtherInfoAccommodationPS`/`_DateTimeInfoAccommodationPS`;
  `AccommodationsRooms` (0 rows, 0 callers); the `cal_acoms` schema (see M19 below).
- **M05**: `waitinglist` + its dynamic-form tables (`eDynamicFormType.PerWaitingList=210`) — a complete FIFO
  general-appointment waitlist, 0 rows live; `AppointmentVirtualMeetings` (Zoom/Teams-shaped, 0 rows, no
  caller); `LoadAppointments`/`LoadAppointmentsFastLoad` (the real FastLoad read-path, revealing a full
  shadow-table family); views `apps`/`AppointmentLastModifiedDate`(M21's)/`DeletedAppointments`(M21's).
- **M06**: no new tables; confirmed `Availability2Items`/`Availability2Marker`/`Seat`/`SeatGroup` are all
  0 rows live (not just "no caller found") — only v1 `AvailabilitySchedule` (6,952 rows) is genuinely live.
- **M07**: `WorkshopFeesPaid` (0 rows — the real target of M23's only "nearby" object, `PaymentMethods`);
  `Workshops_purpose`/`Workshops_target`(+`_lookup`) junction tables (0 rows, zero C# references at all).
- **M08**: `LoadTestsExams`/`LoadTestsExams2`/`CUSTOM_LoadTestsExams2` (the real FastLoad-routing read path);
  a completely separate, fully-retired legacy "TestBooking" product schema (6 tables + 4 views, all 0
  rows); **confirmed the live booking-grid procs `sp_TestBooking_LoadBookingsFull`/`LoadBookingsSmall`/
  `ClassTestDefinition*` no longer exist** — see Security findings in `PROGRESS.md`.
- **M09**: `Messaging_IMDropBox`/`Messaging_AttachmentDropBox` + their DAOs/managers (`DropBox_IM_DAO`,
  `MessagingDropBoxManager`, etc.) — a complete persistence layer missed in Phase 2; confirmed
  `sp_ChangeAppointmentsReminderStatus` **does not exist live** (nothing can ever mark a reminder sent).
- **M10**: `proc_CalendarSync_DeleteExternalAppointmentBackup`/`RemoveOldExternalAppointments` +
  `CalendarSync_ExternalAppointmentInfo`/`ExternalAppointmentAttendees` — confirmed genuinely foreign to
  this entire decompile (absent even from the vendor's own self-update resource bundle), created ~Jan 2025.
- **M11**: `vInstructorPrimaryList`/`courseemailcontact`/`lookup_courses` (views); `EquivalentCourses`
  function family confirmed to have no consumer inside M11 itself (M13/M14 are the real consumers);
  **confirmed `dbo.InstructorAllowed`'s bitmask check was commented out in a 2026-10-08 schema change** —
  see Security findings in `PROGRESS.md`.
- **M12**: `dbo.InstructorAllowed`/`AltContactAllowed` read in full (independently corroborating M11's
  finding above from the caller side); `sp_Instructor_GetStudentsCoursesLettersAllowed` fully read;
  `courseemailcontact`; confirmed `lucoursealternatecontact` has 1 row total, created 2015.
- **M13**: `serviceproviderrequestshistory` (0 rows, 0 callers); `ActiveServiceProvidersByCourse`/
  `AssignedServiceProvidersByCourse`/`sp_ServiceProviders_PotentialByCourseWithAssigned` (real,
  correct matching-candidate SQL with no working C# bridge to it); `sp_Notetaking_StudentNotes`.
- **M14**: all 42 `sp_AlternateFormat_*`/`sp_Inventory_*` procedures read (corrected 2026-12-09 from "36" —
  the true combined total is 38+4; see the corrected counts above); confirmed **Alternative Format
  has zero rows in every one of its 19 tables** except a seeded lookup, while **Inventory is confirmed live**
  (142 products, modified as recently as 2026-04-07) — the inverse of what UI-caller analysis alone
  suggested. Two procedures are marked `-- DEPRECATED!!!` in their own header comments; the current DAO
  calls their `*2` successors, which write to real, previously-undocumented tables (`Cancelled_MediaJob`,
  `Completed_MediaJob`). Four tables referenced in code/SQL do not exist live at all
  (`AlternativeFormat_MediaContentImage`, `_Student_MediaContentFile_Download`, `InventoryV2_ProductImage`,
  `_AttachedFileData`).
- **M15**: confirmed zero `Vets*`/`Veteran*` objects of any kind exist live — never provisioned, not merely
  unused.
- **M16**: the full dynamic-form-type postfix inventory resolved — see
  `modules/M16-forms-surveys-workflows.md` for the complete postfix-to-entity-type table (`PM`, `PJA`, `PC`,
  `PI`, `Hide`/`Hide2`, `pie` identified or flagged `[NEEDS-HUMAN]`; `PJC` debunked as not a real distinct
  type — it reads the same tables as `PM`). Also newly found: a generic `ScreenData`/`ScreenDataAnonymous`/
  `ScreenDataAnonymous2` existence/freshness-tracker family (75,013 live rows).
- **M17**: `EmailBasedTemplates` confirmed a VIEW, not a table; FileStorage ownership resolved to M22 (see
  below), confirmed dead at the DB layer on both sides.
- **M18**: `SearchFunctionCodes` (only 11 rows vs. 128 enum members, corrected 2026-12-09 from ~156 — direct count of `ReportFunctions.FunctionCode`); `SearchChartInfo` — an entirely
  undocumented per-report charting feature where everyone shares one default row (only 1 row exists, no
  corresponding C# entity found anywhere); confirmed `SearchInfoArchive` **does not exist live** (the
  tamper-check mechanism's real storage is `SearchInfo.BuiltByTpro`/`TproNote` columns directly).
- **M19**: `sp_DataSync_dataSyncIntakeData_{Main,Other,Date,Image}_InsertOrUpdate` (confirmed live and
  called; confirmed defect: selects most-recent row by `dataid DESC` but updates with no `dataid` filter,
  so could silently overwrite every historical row, not just the latest); `sp_DataSync_LoadCustomCourses`
  confirmed live but its body is unrelated to courses (`SELECT personid, firstname, lastname FROM people`) —
  stale since 2014. **The `cal_acoms` schema** (6 tables: `accommodations`, `advisors`, `course_netlinks`,
  `letter_accommodations`, `letters`, `student_advisors`) is almost certainly the staging side of the
  one-way "CAL ACOMS" sync `CLOCKWORK_FEATURE_MAP_PLAN.md` itself names as a known pain point (column
  evidence: `spriden_id` is a Banner SIS surrogate key) — but confirmed 0 rows, 0 FK constraints, and 0
  references in any live SQL object or first-party C# code. `[NEEDS-HUMAN]` — see `PROGRESS.md`.
- **M20**: job-system migration resolved decisively — `ClockWorkServerJob` ran again the same day as this
  export; legacy `WindowsTaskJob`'s task table is completely empty (retired, not dormant), though its
  result-history tables (`WindowsTaskJobResult`/`WindowsTaskJobSetResults`) remain populated.
- **M21**: resolved module ownership — `AppointmentLastModifiedDate` and `DeletedAppointments` (both
  previously ambiguous) are confirmed this module's, built directly on its own `AppointmentLog` write-side
  tables, not M05's live appointment tables. New table `AppointmentNotesArchive` (311 rows). Confirmed
  `sp_helpuser` is a genuine SQL Server **system** procedure, not custom code.
- **M22**: confirmed `LicensingSystem_ProductInfo` (the typo'd name in one DAO method) **does not exist
  live** — only `LicenseSystem_ProductInfo` does; that one DAO method would throw if ever called. New table
  `LicenseSystem_LicenseKeyInfo` (0 rows, traced to a 2010 schema-upgrade script, never read by any
  business logic). FileStorage (`FileStorage_Files`/`_TempFiles` + 4 `sp_FileStorage_*` procedures)
  confirmed this module's, and confirmed dead at the DB layer on both the metadata and byte-storage sides.
- **M23**: confirmed no `invoice`/`payment`/`billing`/`taxrule`/`taxamount`-shaped object exists live. The
  one nearby object, `PaymentMethods` (3 rows), turns out to belong to M07 (Workshops' fee tracking), not
  this domain at all.
