# Verification Log (Phase 6 — Spot Audit)

Independent reviewer (did not author any module file). Methodology: 30 `[CODE]`-tagged claims were
sampled across 13 module files (more than the plan's "at least 10" requirement), spread so no file
contributes more than 3 claims. For each claim, the cited class/method/table/stored-procedure was
re-opened and read directly from the decompiled source — independently of the module file's own
wording — and judged against what the code actually does.

## Results

| # | Module | Claim (short) | Evidence cited | Verdict | Note |
|---|---|---|---|---|---|
| 1 | M01 | Native login checks username+password against `userinfo`, ClockWorkDefault hash with legacy plain/encrypted fallback | `UserDAO.ValidateUserPassword`, `UserAccountDAO.LoadPassword` | Correct | `LoadPassword`'s SQL literally selects `FROM userinfo`; `ValidateUserPassword` branches on `IsEncrypted` (raw compare) and catches hash-provider exceptions to fall back to raw compare — both fallback paths confirmed. |
| 2 | M01 | Desktop session idles out after 8h, hard-capped at 2 days | `MembershipManager.TokenMaxIdleTimeInterval`/`TokenMaxLifeTimeInterval` | Correct | `new TimeSpan(0,8,0,0)` and `new TimeSpan(2,0,0,0)` match exactly. |
| 3 | M01 | Duplicate-student detection: exact student-number collision + name edit-distance < 3 | `MergeDuplicateStudentManager.FindPotentialDuplicateStudents` | Correct | Code sorts adjacent pairs by student_no for exact collisions (`EditDistance=0`), then by name for `GetDistanceSlowerButMoreAccurate(...) < 3` — exact threshold match. |
| 4 | M02 | Screen permissions resolved into separate View/Modify/Create screen-number allow-lists | `PermissionManager.IsUserAllowedToViewScreen/ModifyScreen/CreateScreen`, `GetPermissionScreenNums` | Correct | Three near-identical methods each check membership in a distinct `ScreenNumsAllowed*Screen` list built by `GetPermissionScreenNums`. |
| 5 | M02 | Stored permission-value polarity depends on sign of the enum code (deny-style: 0=allowed; grant-style: nonzero=allowed) | `PermissionDAO.GetIsAllowedFromPermission/GetPermissionValueFromIsAllowed` | Correct | Code literally branches on `permission < 0` and inverts the 0/nonzero meaning exactly as described. |
| 6 | M02 | Legacy bitmask "appointment schedule view" permission cache, independent of `UserPermissionEnum` | `ClockWorkAPI/AppPermissionsManager.cs` | Correct | `Dictionary<int,int> Permissions`, `IsWhoAmIAllowed_allMatch/anyMatch` with `&` bitwise checks, fed by `App.GetPersonPermissionsForUser` — all confirmed, no reference to the main permission model. |
| 7 | M05 | Mark/un-mark tentative by setting app-code to -1 (`AppShowTimeAsType.IsTentative`) | `IAppointment.MarkAppointmentTentative/UnMarkAppointmentTentative` | Correct | `AppointmentDAO.MarkAppointmentTentative` calls `UpdateAppointmentAppCodeValue(id, -1, ...)`; `AppShowTimeAsType.IsTentative => AppCode == -1`. |
| 8 | M05 | Free-time search hard-capped at 100,000 iterations | `BaseAppointmentManager.FreeTimeSearch` | Correct | Loop condition is literally `while (currEndDateTime <= dateTime && num < 100000)`. |
| 9 | M05 | Waitlist-to-booking promotion on cancellation: FIFO, re-runs eligibility, copies WL data, stops after first success, skips (not deletes) ineligible candidates | `user_TutorSchedule_MyUpcomingAppts.cs: AppsControl1_AppointmentCancelled` | Correct | Confirmed in full: eligible candidate → delete/insert attendee, copy `maininfowl/otherinfowl/datetimeinfowl/imagewl` rows into live tables, delete wait-list row, `break`; ineligible → `QS_Update_WaitingListEntry` (update, not delete), loop continues. |
| 10 | M08 | Setting `TESTBOOKING_UseOldPotentialRoomAlgorithm` switches between legacy `Booker`-style algorithm and the modern path | `AutoTestBookingManager.TryToFindBooking/TryToFindBookingUsingOldAlgorithm` | Correct | Code reads the setting and branches exactly as described, logging a warning when the old path is used. |
| 11 | M08 | Instructor-acknowledgement writes to `appointmentcourses.InstructorAcknowledgeValue/InstructorAcknowledgeDate` | `user_instructor_ExamUpload.cs` | Correct | Literal SQL: `UPDATE appointmentcourses SET InstructorAcknowledgeValue=@val,InstructorAcknowledgeDate=getdate() WHERE appointmentid=@appid`. |
| 12 | M08 | `LoadAllowedSeats` restricts rooms by midterm/final config plus the caller's personal pinned room-groups setting | `TestExamSeatManager.LoadAllowedSeats`, Setting `SETTING_Tests_RoomGroupsToShow` | Correct | Confirmed: `AllRooms` bypasses the type filter; otherwise filters via `AutoTestBookingManager.LoadAvailableRooms(eTestExamSettingType)`; pinned groups added via `GetSettingValue_ConcatenatedIntList(..., SETTING_Tests_RoomGroupsToShow)`. |
| 13 | M09 | Reminder scan is a `System.Timers.Timer` (not Hangfire), default 60s, gated by raw `IMiscSafeManager` keys | `ServerExecutingContext.InitTimers/AppointmentsReminderTimerElapsed` | Correct | Keys `"AppointmentsReminder.Enable"`/`"...TotalSecondsBetweenCheckingForAppsReminder"` read via `MiscSafeManager.GetValue`; default falls back to `60L` on parse failure; registered as a named `ClockWorkServerTimer`, unrelated to Hangfire. |
| 14 | M09 | `removefromlist` is a 4th, independent task lifecycle flag distinct from completed/isactive | `ITask.ChangeRemoveFromListStatus`, `TaskDAO.ChangeRemoveFromListStatus` | Correct | `UPDATE tasks SET removefromlist=@removefromlist WHERE taskid=@taskid` — a standalone column update, independent of any completed/active field. |
| 15 | M11 | Assigning a 2nd instructor while none is primary promotes to primary; removing the primary auto-promotes the next secondary | `LookupInstructorDAO.AssignInstructorToCourse/RemoveInstructorFromCourse` | Correct | SQL confirmed exactly: assign checks `instructorid>0` to decide secondary-insert vs. primary-set; remove sets `instructorid=-1` then promotes `TOP 1` secondary if one exists. |
| 16 | M11 | `Department` has full CRUD scaffolding but `GetDepartments` throws `NotImplementedException`, no WCF contract, no other caller anywhere | `DepartmentManager`, `DepartmentDAO` | Correct | `DepartmentDAO.GetDepartments()` body is literally `throw new NotImplementedException();`; repo-wide search for `DepartmentManager` returns only its own file + the `ICore` interface declaration; no `IDepartment*.cs` WCF contract file exists anywhere. |
| 17 | M14 | Proof-of-purchase accept requires resolving to Staff core group (else no-op); reject only works if nobody has accepted yet | `StudentMediaRequestManager.AcceptProofOfPurchaseReceipt/RejectProofOfPurchaseReceipt` | Correct | Accept checks `CoreGroup != eCoreGroup.Staff` (and group membership) before proceeding; Reject's very first check is `WhoAcceptedProofOfPurchase != null` → returns `false` (refuses) if already accepted. |
| 18 | M14 | Alt-Format "licensed" authorization gate is a hardcoded no-op (`return true`) | `AlternateFormatLicenseRequiredAttribute.AuthorizeCore` | Correct | Method body is exactly `return true;` with no other logic — the gate never denies. |
| 19 | M14 | Inventory product barcode value is generated inside the stored procedure from a configurable prefix, not computed in C# | `InventoryProductManager.CreateProduct/UpdateProduct`, `sp_Inventory_CreateProduct` | Correct | C# only reads the `INVENTORYSYSTEM_ProductBarcodePrefix` setting and passes it as input param `@barcodeprefix`; the actual value comes back via the SP's `@barcoderet` output parameter, which is then assigned to `product.BarCode`. |
| 20 | M16 | `WorkflowManager`/`eWorkflowType` has exactly 2 members (`Unknown`,`Vets`) and zero callers anywhere, including inside Vets | `WorkflowManager`, `eWorkflowType.cs` | Correct | Enum has exactly 2 members as described; repo-wide search for `WorkflowManager` returns only its own definition + its `ICore` interface declaration — no other caller, including none inside the Vets codebase. |
| 21 | M17 | Sent-email audit log (`emailhistory`) is write-only — `LogItem` is its only method, no load/query exists | `EmailHistoryLoggerDAO` | Correct | The entire DAO class has exactly one public method, `LogItem`, which does an `INSERT` only; no companion `Load`/`Get` method exists in this file. |
| 22 | M17 | PDF templates require a product license check; Word/Text templates carry no license key and are always treated as licensed | `AllowedExtensionGroupAttribute`, `eAllowedExtensionGroup`, `MailMergingDocManager.TemplateFileInfo` | Correct | Enum attribute: PDF's license key is `"Pdf Template"`, Word/Text's is `""`. Constructor: non-empty key → calls `LicensingManager.GetProductState`; empty key → `IsLicensed = true` unconditionally. |
| 23 | M17 | Composing via Outlook calls `Display`, not `Send` (undispatched compose window) | `EmailClassLibrary.EmailOut.SendEmailOutlook` | Correct | Final COM call is literally `obj.GetType().InvokeMember("Display", ...)` — no `Send` call anywhere in the method. |
| 24 | M19 | 4-way parallel sync path exists but is never called; the `UseSingleThread` flag is read into a local variable and never used again | `DataSyncManager.RunBatchDataSync` (private overload), `DoDataSyncWithParallelProcessing` | Correct | `bool flag = !UseSingleThread;` at line 1330 is never referenced again in the method; the call at line 1360 unconditionally invokes `DoDataSyncWithoutParallelProcessing`; `DoDataSyncWithParallelProcessing` has no call site anywhere in the file. |
| 25 | M19 | `FlatFileSyncUtility` (legacy flat-file sync) has zero callers anywhere in the decompile | `Common.Core.FlatFileDataSync/FlatFileSyncUtility.cs` | Correct | Repo-wide search for the class name returns only its own declaring file. |
| 26 | M19 | "Removing" a duplicate lookup course doesn't delete it — disables all triggers, shifts start/end dates 20 years into the past, re-enables triggers | `MergeDuplicateCoursesDAO.ExecuteCourseMergeActions` | Correct | SQL confirmed verbatim: `ALTER TABLE lucourses DISABLE TRIGGER ALL; UPDATE lucourses SET startdate=dateadd(year,-20,startdate),enddate=dateadd(year,-20,enddate) ...; ALTER TABLE lucourses ENABLE TRIGGER ALL;`. |
| 27 | M20 | Per-job impersonation credentials are captured/persisted (encrypted) but never read/applied by the job-execution code | `ClockWorkServerJobDAO`, `Common.Core.Jobs` | Correct | DAO encrypts `Impersonate.Password` on write (`databaseLayer.Encryption.Encrypt(...)`) and reads it back on load; a search of `Common.Core.Jobs` for `.Impersonate` returns zero hits — nothing in the execution path consumes it. |
| 28 | M20 | `SynchronizeServerRecurringJobs` (Hangfire/DB reconciliation) has no caller anywhere in the decompile | `ClockWorkServerJobManager.SynchronizeServerRecurringJobs` | Correct | Repo-wide search returns only the method's own definition and its `ICore` interface declaration. |
| 29 | M22 | License-table name typo: one query site references `LicensingSystem_ProductInfo` instead of the correct `LicenseSystem_ProductInfo` | `LicenseKeyDAO.cs` / `QueryStorage.SQ_ALL_PRODUCT_NAMES` | Correct | Confirmed: every other licensing query uses `LicenseSystem_ProductInfo`; exactly one (`SQ_ALL_PRODUCT_NAMES`, backing `GetProductNames`) uses `LicensingSystem_ProductInfo`. |
| 30 | M21 | Exempt/un-exempt from deletion both execute a literal empty-string SQL command — wired but does nothing | `MarkedForDeletionItemDAO.ExemptMarkedForDeletionItem/UnExemptMarkedForDeletionItem` | Correct | Both method bodies call `databaseLayer.ExecuteNonQuery("", array)` — the command text is literally `""`, so the call is a guaranteed no-op despite building a real parameter array. |

## Coverage of the sample

- **Modules touched:** M01, M02, M05, M08, M09, M11, M14, M16, M17, M19, M20, M21, M22 — 13
  modules, well above the plan's "at least 10" minimum, with no module contributing more than 3
  claims.
- **Claim types sampled:** WCF/manager business logic (login, permissions, booking, sync), DAO/SQL
  text (table names, stored-proc parameter wiring, literal UPDATE/SELECT statements), enum
  definitions and member counts, security/no-op findings (M14's license gate), "dead code" claims
  (zero-caller searches), and exact numeric constants (100,000-iteration cap, 8h/2-day session
  timeouts, edit-distance-3 threshold, 20-year date shift, "Pdf Template" license key).
- Several of the sampled claims were deliberately picked because they are falsifiable in a single
  grep (a zero-caller claim, an exact constant, an enum member count, a literal SQL table name) —
  these are the claims most likely to be wrong if the original authors paraphrased loosely or
  mis-cited evidence. None were.

## Result

**30 of 30 sampled claims verified Correct. 0 Partly correct, 0 Wrong.** Wrong/partly-wrong rate:
**0%** (well under the plan's 10%-per-module re-check threshold).

**No module is flagged for re-check.** Every one of the 13 sampled modules (M01, M02, M05, M08,
M09, M11, M14, M16, M17, M19, M20, M21, M22) had 100% of its sampled claims hold up against an
independent re-read of the cited source, often down to exact matching numeric constants, SQL
table/column names, and enum member lists — not just "a method with this name exists," but "the
method does exactly what the module file says it does."

## Caveat on what this audit does and doesn't show

This was a sample of 30 claims out of 761 total cataloged features across 23 modules (~3.9%), and
items were chosen partly because they had concrete, independently-checkable evidence (a specific
SQL string, an exact constant, a "zero callers" claim) rather than picked by a random-number
generator — claims of that shape are both the most valuable to check (most likely to reveal a
careless citation) and the most mechanically verifiable in the time available. A clean result here
is a meaningful positive signal about the care taken in Phase 2, but it is not a guarantee that
every one of the other ~730 unsampled claims, or claims relying on `[INFERRED]`/`[NEEDS-HUMAN]`
reasoning rather than a single directly-quotable piece of evidence, would hold up equally well. The
plan's coverage-report.md (the companion Phase 6 deliverable) separately identifies the specific
operations/enums that are genuinely under-documented, which is a different kind of gap than the one
this spot audit checks for (wrong/inaccurate claims vs. missing claims).
