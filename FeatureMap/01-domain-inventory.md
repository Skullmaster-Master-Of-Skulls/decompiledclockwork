# 01: Domain Inventory

Two parallel domain trees were enumerated: the **Entity** tree (`Common.Public/TechnoPro/Common/Public/Entities/`,
93 domains including the separate `NewBooker/Entities/AutoTestBooking` subtree) and the **DTO** tree
(`ClockWorkServer.Contracts/ClockWorkServer/Contracts/DTO/`, 83 domains — the wire-format/WCF-contract shapes
of the entities). Every domain in both trees is assigned to exactly one module below; **no domain is
unassigned**. One new module, **M23 Billing/Invoicing**, is proposed because `Invoicing` genuinely doesn't
fit M01–M22.

Evidence tags: `[CODE]` = confirmed by opening files. `[INFERRED]` = reasonable inference from names/structure.

---

## 1. Entity domain table (93 domains)

Scope: `Common.Public/TechnoPro/Common/Public/Entities/*` (92 domains) + `Common.Public/NewBooker/Entities/AutoTestBooking` (1, separate tree).

| Domain | Files | Key entity names | Key enums | Purpose | Module |
|---|---|---|---|---|---|
| Academic | 1 | Semester | none | Academic term/semester record used to date-scope registrations and accommodations. | M11 |
| Accommodations | 4 | AccommodationData, ExtendedAccommodationInfo | eAccommodationGroup, eAccommodationType | Catalogue of approved accommodation types/groups and the student-linked data record. | M04 |
| ActionPlan | 3 | ActionTask, ActionTaskCompletionStatus | eWhoResponsible | Follow-up to-do/task tied to a student's case file. | M03 |
| Adapters | 45 | PersonBaseAdapter, UserAccountAdapters, DynamicDataAdapter, AuthenticationAdapter, AppointmentAdapter | none | Cross-cutting serialization/mapping layer spanning nearly every domain. | M22 |
| AlertTrigger | 22 | AlertTriggerDefinition(+subtypes), AlertTriggerForUser | eAlertTriggerType | Rule definitions detecting conditions needing staff attention (expired accommodations, missing info). | M09 |
| AlternativeFormat | 45 | MediaContent, MediaJob, StudentMediaRequest, MediaVendor, MediaPublisher, AlternateFormatVolunteer | eMediaContentCategory, eMediaJobPriority, eStudentMediaContentFileStatus, eBookSearchProviderName (+5 more) | Accessible/alternative-format textbook and media production pipeline. | M14 |
| AppointmentBookingStudent | 14 | Channel, ChannelAvailability, AppointmentBookingReq/Res, CutoffTime | eStudentAppointmentBookingRuleAppliesTo, eStudentAppointmentBookingRuleType, eTimeInterval | Student self-service appointment booking: channels, rules, cutoffs. | M05 |
| AppointmentSync | 38 | ClockWorkSyncAppointment, ExternalAppointment, ExternalAttendee, SyncApplicationConnection | eApplicationSyncProviderName, eSyncAppointmentChangeType (+8 more) | Two-way external calendar sync (Exchange/Google) incl. change detection/duplicate resolution. | M10 |
| Appointments | 31 | BaseBasicAppointment, BaseExtendedAppointment, AppType, Attendee, AppCancelInfo, Holiday | eAppointmentChangeLogEntryType, eHowModifiedCode (+3 more) | Foundational appointment entities: types/groups, attendees, cancellation, free-time search, history. | M05 |
| AppointmentsCalendar | 10 | Appointment, AppointmentBasicSlot, AppointmentTimetableItem | eAppointmentPermissionRestriction(+Result) | Calendar-view projection of appointments for the scheduling UI. | M05 |
| AppointmentsList | 4 | ListAppointment, ListAppointmentOrAvailability, ClosedDay | eAvailabilityCode | Grid/list projection of appointments/availability + closed-day records. | M05 |
| AppointmentsPointOfContact | 2 | PointOfContact | ePointOfContactContext | All-day appointment type recording a point-of-contact meeting with notes. | M05 |
| AppointmentsRecurring | 5 | RecurringAppointment, RecurringInstance | eRecurringInstanceSetPropertyModifyBehaviour | Recurrence rules/instances for repeating appointments. | M05 |
| AppointmentsReminder | 1 | AppointmentReminder | none | Reminder attached to an appointment to notify before it occurs. | M09 |
| AppointmentsTestBooking | 80 | Test, ClassTest, Sitting, Proctor, ExamRequest, StudentClassTest | eClassTestType, eProctorSubType, eTestExamSeatType, eAutoTestBookingContext (+11 more) | Largest single domain: exam/test definitions, sittings, proctors, auto-booking, exam-mgmt views. | M08 |
| AppointmentsTestExamViews | 12 | TestBookingsViewFull/Light, FinalExamsViewLight, PotentialFinalExamBooking | eTestBookingsStatus | Read-model views summarizing test bookings/final exams. | M08 |
| AppointmentsWorkshops | 4 | WorkshopDefinition, WorkshopAppointment | none | Workshop (group session) definitions and scheduled instances. | M07 |
| Authentication | 31 | AuthenticationContext, ClockWorkUser, LdapConnectionInfo, CASAuthenticationResult, AdfsAuthenticationResult | eAdfsAuthenticationResultStatus, eAuthenticationContextItemType, eAuthenticationMode (+4 more) | Login/SSO mechanics (native/LDAP/CAS/ADFS) and resulting auth/authz context. | M01 |
| AvailabilitySchedule | 12 | AvailabilityScheduleContext, AvailabilityGroup, AvailabilityScheduleItemInfo | eAvailabilityScheduleAction(+FailureReason) | Staff/resource recurring availability-schedule definitions. | M06 |
| AvailabilitySchedule2 | 4 | Availability2Item, Availability2Marker, Availability2Note | none | Second-generation availability-item model alongside v1 `[INFERRED relationship]`. | M06 |
| Azure | 8 | AzureStorageConnectionInfo, CloudBlobInfo, StreamingCloudBlob | none | Azure Blob Storage connectivity/credential primitives. | M22 |
| Caching | 2 | ServerCacheItem | eServerCacheItemType | Generic server-side cache item wrapper. | M22 |
| Cards | 5 | CardInfo, CardLayout, CardInfoVetsApplicationsStudent | eCardType | Dashboard "card" widgets (announcements, notifications, my-account, vets, reports) filtered by role. | M22 |
| Cases | 5 | Case, CaseBase, CaseClient, CaseForDisplay | eCaseClientType | The student "case" record — central case-management file. | M03 |
| ClockWorkAudit | 5 | AuditCheck, AuditResult | eAuditStatus, eClockWorkAuditType | System self-diagnostic/config health checks — **not** a user-action audit trail. | M21 |
| ClockWorkDailyJob | 2 | DailyJobTask, DailyJobTaskResult | none | Scheduled daily background task record + execution result. | M20 |
| ClockWorkServer | 3 | ClockWorkServerInfo, ServerInstanceOptions, ServiceDiscoveryInfo | none | Server instance registration/config and service-discovery metadata. | M22 |
| ClockWorkServerConnection | 5 | ClockWorkServerConnectionInfo, ClockWorkClientConnectionInfo, CertificateInfo | eBindingType | Client↔server network connection and cert/binding configuration. | M22 |
| ClockWorkServerJob | 11 | ClockWorkServerJobInfo/Schedule/Step/ExecutionLog | eClockWorkServerJobResult | Generic background-job scheduling engine underlying all automated server tasks. | M20 |
| ClockWorkSnapshot | 4 | ClockWorkSnapshotTable, ClockWorkSnapshotRestoreResult | eSnapshotDataGroup | Database snapshot/restore mechanism grouped by data area. | M21 |
| Common | 2 | File, MonthOfYear | MonthOfYear | Minimal shared primitives used across domains. | M22 |
| Communications | 4 | Communication, CommunicationBase, StudentCommunicationHistory | eCommunicationSendMethod | Log of communications sent to a student — correspondence history. | M09 |
| ConfidentialityAgreement | 1 | StudentConfidentialityAgreement | none | Record of a student's signed confidentiality agreement per module. | M03 |
| ConnectionString | 2 | ClockWorkConnectionString, ClockWorkApplicationConnectionString | none | Database connection-string value objects. | M22 |
| CourseRegistrations | 9 | CourseRegistration, CourseRegistrationWithAccommodations, StudentCourseList | eRegistrationStatus | A student's course/section registration, optionally joined with active accommodations. | M11 |
| CustomForms | 26 | CustomForm, CustomDataSet, CustomDataHolder, CustomListItem | eCustomDataStringTextType, eCustomControlType (+2 more) | XML-defined custom-form engine — possibly parallel/earlier system vs. `DynamicForms` `[INFERRED]`. | M16 |
| Data | 2 | StaffDropListAssignment, ReassignStaffDropListResult | none | Reassigning a staff member referenced in a "staff drop-list" field. | M22 |
| DataMigration | 33 | MigrationStudent, MigrationAppointment, MigrationFile, MigrationCourse, MigrationTestExam | eMigrationAppointmentItemStatus, eMigrationCreateStudentStatus (+2 more) | One-time migration entities for importing legacy accommodations-system data. | M19 |
| DataSync | 51 | DataSyncExternalCourse(+Instructor/StudentSpecific), DataSyncInfo, DataSyncResult/Error | eDataSyncDataItemChangeStatus, eDataSyncActionResultType (+8 more) | Ongoing sync of course/registration/instructor data from the SIS/registrar feed. | M19 |
| Database | 1 | DbConnectionInfo | none | Database connection-info value object. | M22 |
| DropBox | 4 | DropBox_User, DropBox_IM, DropBox_Attachment | none | Internal secure messaging between ClockWork users (IM + attachments, read-receipts) — **not** file-sharing despite the name. See flag below. | M09* |
| DynamicCompile | 1 | DynamicCompileAssembly | none | Wraps a runtime-compiled C# string + loaded Assembly (custom test-booking rules etc). | M22 |
| DynamicForms | 121 | DynamicForm, DynamicField, DynamicData(+~15 typed items), AccommodationLetterGenerateContext, FormApprovalForAppointment | eDynamicFormType, eControlCode, eFormApprovalState, 4x eAccommodationLetterGeneration* (+15 more) | Largest/richest domain: dynamic/custom-field engine, accommodation-letter generation, session-notes approval workflow. | M16 |
| Emailing | 2 | EmailHistoryLoggerItem, EmailListSendCompletedInfo | none | Log entries for sent emails and bulk send completion. | M17 |
| FTP | 2 | FtpConnectionInfo, FtpFileInfo | none | Generic FTP/SFTP connection and remote-file-info value objects. | M22 |
| FileStorage | 7 | BasicFileInfo, FileIdentifier, InMemoryFile, StreamingFile | eFileSource, eServerStorageSpecialFolders | Storage-backend-agnostic file abstraction used by many higher-level file features. | M22 |
| Files | 10 | BinaryFile, SignedBinaryFile, BinaryFileDescription, TempFileContext | eFileFormat, eExcelListFileFormat, eTempFileUsage | Low-level binary file/blob storage and upload primitives. | M17 |
| General | 2 | ModificationHistoryItem(Base) | none | Shared base capturing who created/modified a record and when. | M21 |
| GoogleSync | 1 | *(enum only)* | eEventEntryVisibility | Google Calendar event-entry visibility on sync `[INFERRED]`. | M10 |
| InstanceInfo | 4 | ClockWorkInstanceInfo, ServerInstanceInfo, WebInstanceInfo | none | Identifies a running server/web/client instance for licensing/diagnostics. | M22 |
| Intake | 11 | IntakeEntry, IntakePerson, IntakeUserAccount, IntakeEntryQueueItem | ePreIntakeStatus, eCreateRealStudentAccountFromIntakeStatus | Prospective-student pre-intake registration before a full account/case exists. | M03 |
| Inventory | 23 | InventoryProduct, InventoryCatalog, InventoryLoan, InventoryReservation, InventoryLocation | eInventoryProductSnapshotReason, InventoryProductBookingType | Loanable assistive-technology/equipment products, locations, loan/reservation history. | M14 |
| Invoicing | 9 | Invoice, InvoiceItem, InvoicePayment, Payment, TaxRule | ePaymentMethod | Invoices, line items, payments, tax rules for billed services. No M01–M22 module fits. | **M23 (new)** |
| Legacy | 9 | ActionPlanNote/Task, AppointmentModifiedHistoryItem, LegacyStudentNote, LegacyServiceProviderRequestDetail | none | Deprecated structures kept for migration/back-compat. | M21 |
| Login | 1 | *(enum only)* | eLoginMethod | Login method used (local vs SSO/ADFS) `[INFERRED]`. | M01 |
| LookupCourses | 22 | LookupCourse, LookupInstructor, LookupSubject, AcademicTerm, Session | eSessionListValidationResult, ePermissionForCourse, eCourseUsageType | Read-only lookup views of university courses/terms/instructors/sessions. | M11 |
| MailMergeEntities | 38 | MailMergeTemplate, MailMergeContext, MailMergeCode, LabelTemplate | eMailMergeCodeGroup, eMailMergeCode, eMailMergeDocumentOutputFormat (+4 more) | Engine merging student/course/accommodation data into letter/label templates. | M17 |
| MarkedForDeletion | 13 | MarkedForDeletionItem, MarkedForDeletionJob, MarkedForDeletionRule | eMarkItemForDeletionActionType, eMarkedForDeletionType/RuleType | Soft-delete queueing: rules/jobs that mark/move/purge records across tables. | M21 |
| Membership | 10 | User, Role, AuthTicket, AuthenticationSession, LogonUserInfo | eSessionTokenStatus | Core login session/authentication entities. | M01 |
| MergeDuplicates | 25 | DuplicateStudent/Course(Set), PotentialDuplicateStudentSet | eDuplicateItemToUse, eClockWorkTable/Column (+3 more) | Admin tooling to detect/merge duplicate student/course records. | M22* |
| MonitoringLists | 1 | MonitorList | none | Named saved list tied to a report, used to watch matching records `[INFERRED]`. | M09* |
| Notetaking | 13 | LectureNote, DownloadedLectureNote, NotetakerBase, NotetakeeCourseRegistration | none | Peer-notetaker assignment per course registration. | M13 |
| Notifications | 4 | Notification, NotificationContext | eNotificationType, eNotificationPriority | In-app notification messages with type/priority/context. | M09 |
| OnlineForms | 7 | OnlineForm, OnlineFormStatus, OnlineFormQueueItem | eOnlineFormStatusType | Self-service web forms and their processing status/queue. | M16 |
| OperationContexts | 7 | ApplicationPoolOperationContext, AzureStorageOperationContext, DataSyncOperationContext, FileStorageOperationContext | none | Context objects tagging which subsystem performed an action, for audit correlation. | M21 |
| People | 21 | BasicPerson, PersonBase, StudentCommonInfo, StaffCommonInfo, UserGroupObject, Group | eGender, eCoreGroup, eUserGroupObjectType | Core person/staff/student records and user-group membership. | M01 |
| PerformanceTesting | 3 | PerformanceTestResult, PerformanceTestTimeTaken | none | Internal automated performance-test timing results (dev/QA tooling). | M22 |
| Reports | 68 | Report, ReportFunction, ReportResult, ReportParameter, RunReportResult | eFunctionType (~160 members), eReportSource, eReportExecutedFromLocation (+9 more) | Custom report-builder engine: definitions, parameters, compiled execution, results. | M18 |
| RequiredSessionForm | 1 | RequiredSessionFormItem | none | A required screen/step with its own email template shown during intake/orientation `[INFERRED]`. | M03 |
| Room | 5 | Seat, SeatAsset, SeatGroup, SeatCollection | none | Seats and seat-mounted assets for exam-room seating/seat-level accommodations. | M06 |
| ServiceProvider | 18 | SPProvider, SPRequest, SPApplication, SPRequestCourse | eProviderTypeBehaviourCode | Current model of outside service providers (interpreters, scribes) and requests. | M13 |
| ServiceProvidersOriginal | 22 | ServiceProvider, ServiceProviderApplication, ServiceProviderAssignment | eServiceProviderRequestDetailLegacyItemStatus (+3 more) | Legacy service-provider request/assignment model, superseded by `ServiceProvider`. | M13 |
| Settings | 18 | AppSetting, LookupSetting | SettingSemantic, FormSettingType | System-wide configuration key/value settings and lookup/grouping. | M22 |
| SettingsPermissionsGeneral | 1 | *(enum only)* | eSettingLevel | Visibility/permission level of a setting (system/group/user) `[INFERRED]`. | M02 |
| Snapshot | 28 | SnapshotAppointmentType, SnapshotPeople, SnapshotGroup, SnapshotPermission, SnapshotDynamicControl | eSnapshotArea | Point-in-time export/snapshot of settings/permissions/people/templates for migration/rollback. | M21 |
| Startup | 3 | ClockWorkClientStartup, CacheClusterFull | eClockWorkStartupMode | Client/server bootstrap entities controlling startup mode/cache-cluster init. | M22 |
| StudentAccommodationRequests | 24 | StudentCourseAccommodationRequest(+History), CourseRegistrationWithAccommodationRequest | eStudentCourseAccommodationRequestStatus (+5 more) | Per-course accommodation requests/self-registration with approval/change history. | M04 |
| StudentFiles | 14 | StudentFileCategory(+Field), StudentFilesQueueItems, StudentFilesStatus | eStudentFileStatusType (+2 more) | Categorized documents attached to a student's case file, with upload-queue tracking. | M03 |
| SummaryManagement | 2 | SummaryManagementInstance | eSummaryManagementType | Ties a saved report to dynamic-form screens so a rolled-up summary/email regenerates `[INFERRED]`. | M18* |
| Surveys | 6 | Survey, SurveyForDisplay, SurveyStatus, SurveyQueueItem | eSurveyStatusType | Student/staff surveys, display state, submission/send queue. | M16 |
| TPMailMan | 12 | TPMailMessage, TPMailAddress, TPMailAttachment, TPSmtpClient | eTPMailResultStatus, eTPMessagePriority (+4 more) | ClockWork's own SMTP email-sending engine. | M17 |
| Tasks | 7 | Task, TaskGroup, TaskNote, TaskClient | eTaskPriority, eTaskPart | Generic staff to-do items — manual follow-up/reminder `[INFERRED module fit]`. | M09* |
| Templates | 8 | Template, BaseTemplate, TemplateGroup, TemplateCollection | eTemplateType, eTemplateGroupMeaning | Reusable document/letter templates consumed by the mail-merge engine. | M17 |
| Timers | 1 | ClockWorkServerTimer | none | Named recurring timer triggering server-side scheduled work. | M20 |
| Tutoring | 8 | Tutor, MyTutor, TutorAppointment, TutorInfo | eTutorStatus, eTuteeStatus | Tutor/tutee assignment and tutoring appointments. | M13 |
| UnivDataAccess | 3 | QueryRequest, QueryResult, CommonParameter | none | Generic parameterized SQL query wrapper against the university's own systems. | M19 |
| Updates | 27 | UpdateFileInfo, CurrentVersionInfo, UpdateStatus, AvailableUpdatesResp | eUpdateFileTypes, eExecuteUpdateStatus (+3 more) | Distributing/versioning/applying Clockwork patch updates across server/client/web tiers. | M22 |
| UserAccount | 3 | PasswordPolicy, UserInfoPassword, LoginInfo | none | Password policy rules and stored login/password metadata. | M01 |
| UserSettingsPermissions | 36 | UserSetting, UserPermission(Set), LookupUserSetting, OldUserSetting | UserSettingGroup, eSettingCode, eUserPermissionType (+10 more) | Fine-grained per-user/role permission flags and settings, incl. a parallel legacy "OldUserSettings" model. | M02 |
| Veteran | 5 | BenefitApplication, ChangeInBenefitRequest, VeteranChapter | eVeteranRequestStatus | Earlier/simpler veteran benefit-application model, superseded by `Vets`. | M15 |
| Vets | 20 | VetsBenefitApplication(+Agreement), VetsChapter, VetsStudentCardInfo | eVetsRequestStatus, eVetsBenefitApplicationStep (+2 more) | Fuller veteran-benefits model superseding `Veteran`. | M15 |
| Workflows | 4 | Workflow, ProgressStep | eWorkflowType | Generic multi-step workflow/progress-step definitions, reused across processes. | M16 |
| **AutoTestBooking** *(separate `NewBooker` tree)* | 30 | TryToBookContext/Room/Rule/Result/Availability/SpecialAccommodation | eTryToBookFailureType, eTryToBookWarningType, eSpecialAccommodationType (+5 more) | Second-generation ("Booker2") automated test-booking algorithm with richer structured success/fail/warning diagnostics — same domain as `AppointmentsTestBooking/AutoTestBookingHelper`, not a parallel system. | M08 |

`*` = module assignment is the closest fit, not a clean match — see §4 (flagged domains) before finalizing M09/M18/M22 module scope in Phase 2.

Enum total for this tree: **120 distinct enums** across all 93 domains (heaviest: `DynamicForms` 23, `AppointmentsTestBooking` 15, `AlternativeFormat`/`AppointmentSync`/`DataSync` 11 each).

---

## 2. DTO domain table (83 domains)

Scope: `ClockWorkServer.Contracts/ClockWorkServer/Contracts/DTO/*`. "Service operations" column names the
`[ServiceContract]` interface(s) that operate on this domain's DTOs, confirmed by matching method signatures
(not guessed from filenames) unless flagged `[INFERRED]`.

| Domain | Files | Key DTOs | Key enums | Service operations | Purpose | Module |
|---|---|---|---|---|---|---|
| Academic | 1 | SemesterDTO | none | `IAcademicTerm` | Academic term/semester lookups. | M11 |
| Accommodations | 4 | AccommodationDataDTO, ExtendedAccommodationInfoDTO | eAccommodationGroupDTO/TypeDTO | `IAccommodations` (ops take DynamicForms-namespace DTOs — tight coupling) | Accommodation type/group lookups + per-student summary. | M04 |
| ActionPlan | 3 | ActionTaskDTO, ActionTaskCompletionStatusDTO | eWhoResponsibleDTO | `ILegacyActionPlan` [INFERRED, name match only] | Follow-up tasks on a case/accommodation plan. | M03 |
| Adapters | 23 | PersonBaseAdapter, AppointmentAdapter, DynamicFormsAdapter, ServiceProviderAdapter, RoomAdapter | none | not found — cross-cutting, referenced by many services | Entity⇄DTO translation helpers. | M22 |
| AlertTrigger | 7 | AlertTriggerForUserDTO(+Group/Set) | none | `IAlertTrigger` | Alerts/warnings triggered for a user or group. | M09 |
| AlternativeFormat | 303 | MediaContentDTO, MediaJobDTO, StudentMediaRequestDTO, MediaVendorDTO, AlternateFormatVolunteerDTO | none | `IMediaContent`, `IMediaJob`, `IMediaJobVolunteer`, `IStudentMediaRequest`, `IBookSearch`, `IMediaVendor`, `IMediaPublisher` | Alt-format production pipeline: catalog, jobs, volunteers, requests. | M14 |
| AppointmentBookingStudent | 8 | AppointmentBookingReqDTO/ResDTO, ChannelDTO, CutoffTimeDTO | none | `IAppointmentBookingStudent.ValidateBookStudentAppointment`, `TryToBookStudentAppointment` | Student self-service booking flow. | M05 |
| AppointmentLog | 4 | LogAppCreationReq, LogAppModificationsReq, LogAppDeletionReq | none | `IAppointmentLog` | Change log for appointment create/modify/delete. | M21 |
| Appointments | 125 | BaseBasicAppointmentDTO, AttendeeDTO, AppTypeDTO, AppointmentRoomDTO, FreeTimeSearchContextDTO | none | `IAppointment` (`AppointmentService`) | Shared appointment building blocks across all sub-domains. | M05 |
| AppointmentsCalendar | 64 | AppointmentDTO, AppointmentsWithAvailabilityAndTimetableDTO | none | `IAppointment` | Calendar-rendering view merging appointments + availability + timetable. | M10 |
| AppointmentsList | 57 | ListAppointmentDTO, ClosedDayDTO, FreeTimeSearchReq/Resp | none | `IListAppointment.LoadAppointments/CreateListAppointment/FreeTimeSearch` | Staff scheduling grid view + closed-day + free-time search. | M05 |
| AppointmentsPointOfContact | 13 | PointOfContactDTO, CreatePointOfContactReq/Resp | none | `IPointOfContact` | Point-of-contact record from an appointment/email/loan interaction. | M05 |
| AppointmentsRecurring | 17 | RecurringAppointmentDTO, RecurringInstanceDTO | none | `IRecurringAppointment` | Recurring appointment series management. | M05 |
| AppointmentsReminder | 6 | AddMeToExclusionListReq, IsAppointmentReminderEnableReq/Resp | none | `IAppointmentsReminder` | Opt-out/exclusion-list management for reminders. | M09 |
| AppointmentsTestBooking | 255 | TestDTO, ClassTestDTO, SittingDTO, ProctorDTO, ExamRequestDTO | none | `ITestBooking`, `IAutoTestBooking`, `IClassTestDefinition`, `ISitting`, `ITestProctor`, `IExamRequest` | Test/exam proctoring and booking (largest DTO domain). | M08 |
| AppointmentsTestExamViews | 9 | FinalExamsViewLightDTO, PotentialFinalExamBookingDTO | none | `IFinalExamsView`, `ITestExamBookingView`, `ITestExamBrowser`, `ITestExamSeat` | Read-only views of final exams for booking screens. | M08 |
| AppointmentsWorkshops | 38 | WorkshopAppointmentDTO, WorkshopDefinitionDTO | none | `IWorkshopAppointment`, `IWorkshopDefinition` | Workshop session definitions + bookable instances. | M07 |
| Authentication | 24 | ClockWorkUserDTO, AuthenticationArgsDTO, CASAuthenticationResultDTO, LdapAuthenticationResultDTO | none | `IClockWorkAuthentication`, `ICASAuthentication`, `ILdap` | Login/auth results across native/CAS/LDAP providers. | M01 |
| AvailabilitySchedule | 32 | AvailabilityScheduleItemInfoDTO, AvailabilityGroupDTO | none | `IAvailabilitySchedule` | Staff/resource availability by date/time context. | M06 |
| AvailabilitySchedule2 | 3 | Availability2ItemDTO/MarkerDTO/NoteDTO | none | `IListAppointment.LoadAvailability2Markers` (confirmed, not a separate v2 interface) | Second-gen availability marker/note model. | M06 |
| Azure | 7 | GetBlobSasUriReq/Resp, TokenBasedClientCredentialsDTO | none | `IClockWorkSasTokenProvider` | SAS token issuance for Azure Blob client access. | M22 |
| Caching | 5 | ServerCacheItemDTO, ClearServerCacheReq, ClearAllUsersCacheReq | none | `IServerCache`, `IPeopleCache` | Server-side cache inspection/invalidation. | M22 |
| Cards | 5 | CardInfoDTO, CardLayoutDTO | none | `ICardHub` | Dashboard card widgets for the logged-in user. | M01 |
| Cases | 14 | CaseDTO, CaseBaseDTO, CaseForDisplayDTO | none | `ICases.LoadCasesForDisplayForStudent/CreateCase/UpdateCase/DeleteCase` | Student accommodations case file. | M03 |
| ClockWorkAudit | 4 | AuditCheckDTO, AuditResultDTO, ExecuteAuditReq/Resp | none | `IClockWorkAudit` | Runs built-in data-integrity audit checks. | M21 |
| ClockWorkDailyJob | 13 | DailyJobTaskDTO, DailyJobTaskResultDTO | none | `IDailyJob` | Scheduled daily job tasks — distinct from `ClockWorkServerJob`. | M20 |
| ClockWorkServer | 1 | ClockWorkServerInfoDTO | none | not found [INFERRED] | Server identity/version info for compatibility checks. | M22 |
| ClockWorkServerConnection | 7 | ClockWorkServerPreferredConnectionInfoDTO, CertificateInfoDTO | InternetInformationServicesVersionDTO | `IClockWorkServerConnection` | Endpoint discovery info for locating the right server instance. | M22 |
| ClockWorkServerJob | 61 | ClockWorkServerJobInfoDTO, ...StepDTO, ...ScheduleDTO, ...ExecutionLogDTO | none | `IClockWorkServerJob.CreateClockWorkServerJob/GetActiveClockWorkServerJobs/RunClockWorkServerJobNow` | General-purpose server job scheduler (definitions, steps, schedules, logs). | M20 |
| Common | 2 | FileDTO | eConfirmDenyStatusDTO | not found — shared generic types | Small shared/generic primitives. | M22 |
| ConfidentialityAgreement | 9 | StudentConfidentialityAgreementDTO, SignedConfidentialityAgreementReq/Resp | none | `IStudentConfidentialityAgreement` | Tracks signed confidentiality agreement before service use. | M03 |
| CourseRegistrations | 27 | CourseRegistrationBaseDTO, CourseRegistrationWithAccommodationsDTO | none | `ICourseRegistration` | Student course/section registration + accommodation/status info. | M11 |
| CustomForms | 73 | CustomFormDTO, CustomControlBaseDTO, CustomDataSetDTO | eCustomControlValidationType | `ICustomForm`, `ICustomData`, `ICustomField`, `ICustomFormListItem` | Configurable custom-form builder, distinct from `DynamicForms`. | M16 |
| Data | 6 | StaffDropListAssignmentDTO, ReassignStaffDropListResultDTO | none | `IDataMaintenance.LoadAssignmentsForStaffDropList/ReassignStaffDropList` | Staff caseload/drop-list reassignment. | M03* |
| DataMigration | 19 | MigrationStudentDTO, MigrationAppointmentDTO, MigrateAccommodationsReq/Resp | none | `IDataMigration` | One-time import of legacy student/appointment/accommodation data. | M19 |
| DataSync | 54 | DataSyncExternalCourseDTO, DataSyncInfoDTO, DataSyncResultDTO | eDataSyncStatusDTO (+5 more) | `IDataSync`, `IDataSyncCourse` | Ongoing SIS course/registration/instructor sync. | M19 |
| Database | 1 | DbConnectionInfoDTO | none | not found [INFERRED] | DB connection config used internally by the server. | M22 |
| Department | 1 | DepartmentDTO | none | not found [INFERRED] | University department/faculty grouping for courses/instructors/staff. | M11 |
| DynamicForms | 216 | DynamicFormDTO, DynamicDataDTO, DynamicFieldDTO, PerDateEntryDTO | eDynamicFormTypeDTO, eDynamicDataChangeActionDTO, eEnforceTypeDTO | `IDynamicForm.LoadDynamicFormById/FindFormByTitleSubstringMatch/LoadAllForms`, `IDynamicData`, `IDynamicField`, `IDynamicDataForReports` | Original configurable dynamic-forms engine + captured data. | M16 |
| Email | 2 | LoadAttachmentReq/Resp | none | `IEmailAttachment` | Email attachment content/metadata retrieval. | M17 |
| Encryption | 14 | EncryptReq/Resp, DecryptReq/Resp, DecryptLegacyDataItemsNeedingDecryptionReq/Resp | none | `ILegacyEncryption` | Server-side encrypt/decrypt utility ops incl. legacy batch decryption. | M22 |
| FileStorage | 18 | BasicFileInfoDTO, SaveFileReq/Resp, GetFileReq/Resp, StreamingFileDTO | none | `IFileStorage.GetFile/SaveFile`, `ILargeFileStreaming` | Generic binary file upload/download transport over WCF. | M17 |
| Files | 5 | BinaryFileDTO, FileStructureDTO, TempFileContextDTO | eFileFormatDTO | not found — embedded types | Low-level file/format value objects shared by other domains. | M17 |
| General | 2 | ModificationHistoryItemDTO(Base) | none | not found | Generic "who/when changed this record" base type. | M21 |
| Intake | 31 | IntakeEntryDTO, IntakeEntryQueueItemDTO, CreateNewIntakeAccountReq/Resp | none | `IIntakeAccount.CreateNewIntakeAccount/CreateRealStudentAccountFromIntake/RemoveIntake` | Pre-registration intake queue before a full student account/case exists. | M03 |
| Inventory | 226 | InventoryProductDTO, InventoryCatalogDTO, InventoryLoanDTO, InventoryReservationDTO | none | `IInventoryCatalog`, `IInventoryProduct`, `IInventoryLoan`, `IInventoryReservation` | Assistive-tech equipment catalog, loans, reservations. | M14 |
| Legacy | 37 | LegacyServiceProviderRequestDetailDTO, LegacyStudentNoteDTO, DynamicDataDecryptedPreviewItemDTO | none | `ILegacyServiceProvider`, `ILegacyActionPlan`, `ILegacyDynamicData`, `ILegacyWebSettings` | Back-compat shims bridging old-schema data into the current system. | M19 |
| Licensing | 10 | GetLicenseStateReq/Resp, LicensingKeysReq/Resp | none | `ILicensing` | Software license activation/validation for the application itself. | M22 |
| Login | 1 | *(enum only)* | eLoginMethodDTO | `IMiscTableSettings.GetLoginMethod/SetLoginMethod` | Supported auth method(s) the server is configured to use. | M01 |
| LookupCourses | 147 | LookupCourseDTO, AcademicTermDTO, LookupInstructorDTO, SessionDTO | ePermissionForCourseDTO, eRegistrationStatusDTO | `ILookupCourse`, `ILookupInstructor`, `ILookupSubject` | Read-mostly course/term/instructor/subject/timetable catalog from the SIS. | M11 |
| MailMergeEntities | 85 | MailMergeTemplateDTO, MailMergeContextDTO, MailMergeCodeDTO, LabelTemplateDTO | eValueFormatTypeDTO, ePageOrientationDTO | `IMailMerging`, `IMailMergingDoc`, `IMailMergingEmail` | Mail-merge engine for letters/labels/documents. | M17 |
| MergeDuplicates | 10 | DuplicateStudentDTO(Set), FindPotentialDuplicateStudentsReq/Resp | none | `IMergeDuplicateStudent.FindPotentialDuplicateStudents/MergeDuplicateStudents` | Detects/merges duplicate student identity records. | M01* |
| MiscTableSettings | 9 | LoadMiscSettingValueReq/Resp, LoadLdapConnectionInfoReq/Resp | none | `IMiscTableSettings` | Grab-bag system-wide config values (LDAP info, login method, misc settings). | M22 |
| MonitoringLists | 1 | MonitorListDTO | none | not found [INFERRED] | Dashboard "monitoring list" widget linked to a Report/SubReport id. | M18* |
| Notetaking | 62 | NotetakerBaseDTO, LectureNoteDTO, AssignNotetakerReq/Resp | none | `INotetaking.CreateNotetakerAccount/AssignNotetaker`, `INotetakerNotes` | Peer-notetaking: recruiting/assigning notetakers, note upload/download. | M13** |
| Notifications | 3 | MultiAccessContext, MultiAccessInfo | eMultiAccessType | not found | **Not** alerts — concurrent-edit detection for simultaneous record access. See flag below. | M22* |
| OnlineForms | 39 | OnlineFormDTO, OnlineFormQueueItemDTO, CreateNewOnlineFormReq/Resp | none | `IOnlineForm.CreateNewOnlineForm`, `IOnlineFormQueue` | Custom online forms + submission review queue. | M16 |
| People | 138 | BasicPersonDTO, PersonBaseDTO, StaffCommonInfoDTO, GroupDTO | eCoreGroupDTO | `IPeople`, `IPeopleGroup`, `IAdminPeople`, `IStaffCommonInfo`/`IStudentCommonInfo` | Central person registry + group/role containers. | M01 |
| PerformanceTesting | 7 | LoadAppointmentsPerformanceTestReq/Resp, PerformanceTestResultDTO | none | `IPerformanceTest` | Internal load/stress-testing harness, not user-facing. | M22 |
| Reports | 95 | ReportDTO, ReportParameterDTO, ExecuteReportResultDTO, FormattedReportDTO | eRunStatusStepDTO | `IReport`, `IDynamicDataForReports` | Custom reporting engine: define/parameterize/execute/format reports. | M18 |
| RequiredSessionForm | 5 | RequiredSessionFormItemDTO, LoadInfoPmIdForSessionReq/Resp | none | `IRequiredSessionForm` | Session-gating form check before a student/staff session proceeds. | M03** |
| Room | 12 | SeatDTO, SeatGroupDTO, SeatAssetDTO, LoadAllSeatsReq/Resp | none | `IRoom.LoadAllSeats` | Physical room/seat inventory incl. seat-asset links for exam seating. | M06 |
| ServiceProvider | 109 | SPProviderDTO, SPRequestDTO, SPApplicationDTO | none | `IServiceProvider.CreateProvider`, `IServiceRequest.CreateRequest`, `IServiceProviderApplication` | Current service-provider domain (interpreters/scribes): apps, roster, requests. | M13 |
| ServiceProviderOriginal | 17 | ServiceProviderDTO, ServiceProviderAssignmentDTO, ServiceRequestDTO | none | `IServiceProviderOriginalProvider/Matching/ApplicationCourse` | Older service-provider matching model, apparently superseded. | M13 |
| Settings | 4 | GetValuesFromColumnReq/Resp(s) | none | `IReferenceTableSetting.GetValuesFromColumn` | Generic reference-value lookup for a DB column (powers dropdowns). | M22 |
| Startup | 8 | ClockWorkClientStartupDTO, CacheClusterFullDTO, GetClockWorkServerCertificateReq/Resp | none | `IClockWorkClientStartup.GetClockWorkClientStartup` | Client bootstrap/handshake: config, server cert, cache-cluster state. | M22 |
| Storages | 3 | DecryptAndVerifyReq/Resp | none | `IFileSign.DecryptAndVerify(UsingFileSystem)` | Crypto decrypt/signature-verification of stored signed files. | M22 |
| StudentAccommodationRequests | 34 | StudentCourseAccommodationRequestDTO, AddRequestReq/Resp | eStudentCourseAccommodationRequestStatusDTO (+1 more) | `IStudentAccommodationReq.AddRequest/UpdateRequestStatus` | Per-course accommodation requests + approval/status history. | M04 |
| StudentFiles | 24 | StudentFileCategoryDTO, StudentFilesQueueItemsDTO, UploadStudentFileReq/Resp | none | `IStudentFile`, `IStudentFilesQueue` | Student document upload + staff review/categorization queue. | M03 |
| SummaryManagement | 1 | SummaryManagementInstanceDTO | none | not found [INFERRED] | Dashboard "summary button" tied to a Report id + refresh screens/email. | M18* |
| Surveys | 34 | SurveyDTO, SurveyQueueItemDTO, CreateNewSurveyReq/Resp | none | `ISurvey.CreateNewSurvey`, `ISurveyQueue` | Custom surveys + submission queue. | M16 |
| TPMailMan | 16 | TPMailMessageDTO, TPMailAddressDTO, SendEmailsReq/Resp | eTPMailResultStatusDTO (+2 more) | `IMailing.SendEmails/SendEmailsReturnResult/SendEmailWithOverrideSettings` | Outbound system email dispatch engine. | M17 |
| Tasks | 31 | TaskDTO, TaskGroupDTO, CreateTaskReq/Resp | eTaskPartDTO, eTaskPriorityDTO | `ITask.CreateTask`, `ITaskGroup` | Internal staff to-do/task tracking — not background job scheduling. | M22* |
| TempFiles | 9 | AddNewTempFileReq/Resp, DeleteOldTempFilesReq | none | `ITempFile` | Short-lived scratch-file staging before attaching to a final record. | M22 |
| Templates | 26 | TemplateDTO, TemplateGroupDTO, CreateNewTemplateReq/Resp | none | `ITemplate.CreateNewTemplate` | Document template library backing mail-merge generation. | M17 |
| Tutoring | 38 | TutorDTO, MyTutorDTO, TutorAppointmentDTO, CreateTutorReq/Resp | none | `ITutor.CreateTutor` | Peer tutoring: roster, matching, tutor appointment booking. | M13 |
| UnivDataAccess | 19 | CommonParameterDTO, QueryRequestDTO/ResultDTO, ExecuteNonQueryReq/Resp | none | `IUnivDataAccess.ExecuteNonQuery` | Generic raw-SQL execution bridge against the university's SIS DB. | M19 |
| Updates | 19 | ApplyUpdateReq/Resp, GetClientUpdateReq/Resp | none | `IUpdater.ApplyUpdate`, `IUpdaterRequired`, `IClientUpdate` | Software update distribution/check for the Clockwork client app. | M22 |
| UserAccount | 27 | PasswordPolicyDTO, CreatePasswordReq/Resp, UpdatePasswordReq/Resp | none | `IUserAccount.CreatePassword` | Login-credential/password management distinct from the core person record. | M01 |
| UserSettingsPermissions | 36 | UserPermissionDTO(Set), OldUserSettingDTO, LoadAllUserSettingsReq/Resp | none | `IPermissions.LoadJustUserPermissions`, `IOldUserSetting.LoadAllUserSettings` | Role/permission grants + per-user/group settings. | M02 |
| Veteran | 5 | BenefitApplicationDTO, ChangeInBenefitRequestDTO | none | `IVeteran.LoadChangeInBenefitRequests` | Veteran benefit application/change tracking — smaller/older counterpart to `Vets`. | M15 |
| Vets | 33 | VetsBenefitApplicationDTO, VetsChapterDTO, VetsStudentCardInfoDTO | none | `IVetsBenefitApplication.CreateVetsBenefitApplicationAsync/SaveVetsChapterAsync` | Full VA benefits workflow (applications, chapters, consent, status). | M15 |
| Workflows | 2 | WorkflowDTO, ProgressStepDTO | none | not found | Generic reusable multi-step progress tracker (used by Vets). | M16 |

`*` / `**` = flagged assignment, see §4. Enum total for this tree: **31 distinct enums** across all 83 domains
(most domains define none — the DTO layer is flatter than the Entity layer).

---

## 3. Cross-tree correspondence and naming mismatches

These pairs/groups surfaced independently in both the Entity and DTO passes and matter for Phase 2 (don't
treat them as two unrelated features):

- **`ServiceProvidersOriginal` (Entities, plural) / `ServiceProviderOriginal` (DTOs, singular)** — same legacy
  service-provider domain, naming differs by one letter between the two trees.
- **`Veteran` vs. `Vets`** (both trees) — `Veteran` is the older/smaller model, `Vets` the fuller one that
  appears to supersede it. Both currently map to M15; Phase 2 should determine whether `Veteran` is dead code.
- **`CustomForms` vs. `DynamicForms`** (both trees) — two parallel custom-field engines; `DynamicForms` is far
  larger (121/216 files vs. 26/73) and looks like the actively-used engine. Relationship not confirmed by
  reading manager/business-logic code — Phase 2 (M16) should trace whether `CustomForms` is legacy, a subset,
  or serves a distinct purpose.
- **`AvailabilitySchedule` vs. `AvailabilitySchedule2`** (both trees) — v2 appears to be a newer, lighter
  slot/marker/note model; confirmed (DTO side) that v2 CRUD actually lives on `IListAppointment`, not a
  separate v2 service contract.
- **`AppointmentsTestBooking`/`AppointmentsTestExamViews` (Entities+DTO) vs. `NewBooker/AutoTestBooking`
  (Entities only)** — the `NewBooker` tree is a second-generation ("Booker2") rewrite of the same automated
  test-booking algorithm with richer structured diagnostics, not an unrelated or abandoned system.
- **`Common.DAO.Snapshot`/`ClockWorkSnapshot` (Entities) is a config/data export-and-clone tool, not a
  per-record audit trail** — don't confuse with `General`/`ModificationHistoryItem` (both trees), which *is*
  the generic "who/when changed this record" audit base class.

---

## 4. Flagged domains — module fit needs a Phase 2/3 decision

These domains were placed in the closest-available module but are genuine mismatches, not confident fits.
Flagged with `*`/`**` in the tables above.

1. **`DropBox`** (Entities, M09) — internal secure staff-to-staff messaging (IM + attachments with
   read-receipts), not file storage and not really "reminders/notifications" either. Consider a dedicated
   module (e.g. "Secure messaging") if Phase 2 reveals more surface area.
2. **`Notifications`** (DTO, M22) — despite the name, this is multi-user concurrent-edit detection
   (`MultiAccessContext`/`MultiAccessInfo`), **not** the same concept as the Entities-tree `Notifications`
   domain (which genuinely is in-app alert messages, M09). The two "Notifications" domains across the two
   trees are **not** the same feature — flag this explicitly so Phase 2 doesn't conflate them.
3. **`Tasks`** (both trees, M09/M22) — internal staff to-do/task list, distinct from M20's background/cron
   jobs. No listed module cleanly covers "staff productivity tooling." Consider folding into M22 permanently
   or carving out a narrow module if more domains like it turn up (none did in this pass).
4. **`MonitoringLists`** and **`SummaryManagement`** (both trees, M09/M18) — single-file, dashboard-widget-style
   configs tied to a `ReportId`, no dedicated service interface found. Tentatively under M18 (Reports) — confirm
   in the M18 deep dive.
5. **`MergeDuplicates`** (Entities M22 / DTO M01) — the two passes disagreed slightly (data-quality tooling
   vs. person-identity management); it's genuinely borderline between M01, M19 (duplicates often originate
   from data sync), and M22. Resolve during the M01 or M19 deep dive, whichever is scheduled first.
6. **`Cards`** (DTO, M01; Entities, M22) — the two passes also disagreed here (dashboard UI shell vs.
   logged-in-user personalization). Low-stakes either way; resolve when M01 or M22 is written.
7. **`Data`** (Entities/DTO, M22/M03) — generic folder name, narrow actual content (staff drop-list
   reassignment); the DTO pass's stronger evidence (`IDataMaintenance`) points to M03 (staff caseload
   ownership) rather than generic M22. Prefer M03.
8. **`Notetaking`/`RequiredSessionForm`** module numbers differ slightly between the Entity pass (M13/M03)
   and DTO pass (M04/M03**) for `Notetaking` — both M13 (service providers) and M04 (accommodations/requests)
   are defensible since notetaking is itself an accommodation delivered via a provider-like assignment model;
   default to **M13** (consistent with `Tutoring`/`ServiceProvider`) and flag it for confirmation in M13.

---

## 5. Proposed new module: M23 Billing/Invoicing

The `Invoicing` domain (Entities: `Invoice`, `InvoiceItem`, `InvoicePayment`, `Payment`, `TaxRule`, `TaxAmount`,
`ePaymentMethod`, 9 files) models billing for services rendered to students/departments and does not fit any
of M01–M22. No corresponding DTO-tree domain of the same name was found in the DTO batches reviewed — Phase 2
should confirm whether `Invoicing` has WCF-contract coverage at all, or is Entities-only (unexposed/unused)
functionality. **Added to the Phase 2 module list in `PROGRESS.md` as M23, last in processing order** given
its small size (9 files) and apparent peripheral role.
