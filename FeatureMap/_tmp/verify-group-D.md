## Verification fragment — Group D (M13-M16)

Scope: `### New (interface/implementation tracing)` subsections only, for M13 (Service providers),
M14 (Alternative format and inventory), M15 (Veterans), M16 (Forms, surveys and workflows). Baseline
entries in these modules were explicitly out of scope and were not reviewed. Module boundaries were
re-confirmed via `grep -n "^## M" FeatureMap/synthesis/bug-register.md`: M13 at line 671, M14 at 735,
M15 at 789, M16 at 820, M17 at 858. No entry in this slice used the "see Most Severe #N" shorthand, so
the Most-severe section (lines 25-124) did not need to be consulted for resolving any citation.

---

### BUG-M13-011
**Verdict:** CONFIRMED
**Register claim:** `NotetakingDAO.LoadMatchingNotetakersWithLectureNoteUploadsByCourse` never calls `.Read()` on its reader and discards its result on every path, so any caller gets an exception or always `null`, never actual matches.
**What I independently read:** `NotetakingDAO.cs`'s `LoadMatchingNotetakersWithLectureNoteUploadsByCourse` (builds a one-record result, then falls through to a hardcoded `return null` after the `using` block disposes the reader) and `GetNotetakerBaseFromRecord` (reads `record["serviceproviderid"]` via indexer with no preceding `.Read()`); contrasted with the very next method in the same file, `LoadEquivalentCourses`, which does call `dataReader.Read()` in a `while` loop against the same connection/reader pattern.
**Finding:** Confirmed exactly as written. The method never advances the reader, so field-indexer access on an unpositioned `IDataReader` throws (ADO.NET readers require `Read()` before any column access); even if that didn't throw, the locally built `list` is never returned — the only `return` reachable after a non-null reader is the unconditional `return null` after the `using` block. Either way, the method cannot produce real matches.

### BUG-M13-012
**Verdict:** CONFIRMED
**Register claim:** `AssignNotetaker` only emails the notetaker on the first student assigned to a given notetaker+course; later students assigned to the same pair get no notification even though the assignment succeeds.
**What I independently read:** `NotetakingDAO.cs`'s `AssignNotetaker` (one UPDATE + one SELECT in a single batch; the SELECT picks up every active student already pointed at the same `@spid`+`@splucid`, including the one just updated); `NotetakingManager.cs`'s `AssignNotetaker` (confirmed a direct 1:1 forward to the DAO method, no extra logic); `user_NotetakingStudents_ChooseNotetaker.cs` (calls `notetakingClientManager.AssignNotetaker(...)`, then calls `SendEmailToNotetaker` only `if (flag9)` where `flag9` is that same returned bool).
**Finding:** Confirmed exactly as written. The UPDATE (the actual assignment) always runs unconditionally. The returned bool is `array3.Length < 1`, where `array3` is the set of *other* students (excluding the current one) already assigned to this notetaker+course; that is true only when the current student is the sole/first one, which is precisely when the caller fires the email.

### BUG-M13-013
**Verdict:** CONFIRMED-WITH-CORRECTION
**Register claim:** `NotetakingManager.CreateNotetakerAccount` throws an unhandled `NullReferenceException` for null-`Provider`/null-`Provider.Person` instead of its documented graceful-reject path, because a separate, unconditional validation line runs regardless of which earlier branch fired. Backs a WCF-exposed operation, so reachable by any caller sending an incomplete payload. Tagged VERIFIED for the defect; UNVERIFIED whether every real caller avoids it.
**What I independently read:** `NotetakingManager.cs`'s `CreateNotetakerAccount` (the full if/else null-check chain, followed by the unconditional line `Provider.UserName.Length < 1 && Provider.Person.Student_no.Length < 1`); `SPProvider.cs` (`UserName` is a plain auto-property with no initializer, so it is `null` unless a caller sets it); the WCF chain `INotetaking.CreateNotetakerAccount` → `NotetakingServiceManager.CreateNotetakerAccount` → `NotetakingManager`; and the one UI caller found, `user_NotetakingNotetakers_NotetakerAppNew.cs` (its `RequiredFieldValidator`s on first/last/student number, plus its own logic that defaults `Notetaker.UserName` before ever calling `CreateNotetakerAccount`).
**Finding:** The central mechanism is confirmed: the validation line does run unconditionally after the if/else chain, regardless of which branch set the rejection message. Two corrections: (1) The crash is unconditional only for a null `Provider` itself (`Provider.UserName` dereferences a null receiver immediately). For null `Provider.Person` specifically, the crash additionally requires `Provider.UserName` to be null/empty for the `&&` to reach `Provider.Person.Student_no` — true by default (no initializer) but not literally "unconditional" the way the register's phrasing implies. (2) Pushing the UNVERIFIED tag one hop further: the only UI caller found (the notetaker-signup wizard) is **not** exposed in practice — its page-level `RequiredFieldValidator`s and its own UserName-defaulting code already guarantee non-null `Person` and non-empty `UserName` by the time it calls in. Corrected tag: "VERIFIED for the defect, and VERIFIED that the one discovered UI caller already avoids it; still UNVERIFIED for any caller that invokes the WCF operation (or its REST mirror, `notetaking/createnotetakeraccount`) directly, bypassing that UI."

### BUG-M13-014
**Verdict:** CONFIRMED
**Register claim:** `CreateOrRetrieveSpAppIdForCourses` uses `@@identity` instead of `SCOPE_IDENTITY()` and hardcodes `whoentered=1` regardless of the real actor, inside the confirmed-live "register interest in additional courses" flow.
**What I independently read:** `NotetakingDAO.cs`'s `CreateOrRetrieveSpAppIdForCourses` SQL text.
**Finding:** Confirmed exactly as written: the INSERT's value list contains a literal `1` for `whoentered`, and the new id is retrieved via `WHERE serviceproviderapplicationid=@@identity`, not `SCOPE_IDENTITY()`.

### BUG-M13-015
**Verdict:** CONFIRMED
**Register claim:** `RegisterNotetakerInCourse` is a second, previously-undocumented "register for a course" method with a literal `TODO!!!` token in its SQL, unbound parameters, a wrong table name, and an unconditional downstream `NotImplementedException`; confirmed zero callers anywhere.
**What I independently read:** `NotetakingDAO.cs`'s `RegisterNotetakerInCourse` (SQL text and its 4-member `DbParameter[]`) and `LoadCourseRegistration` (a bare `throw new NotImplementedException()`); a repository-wide grep for `RegisterNotetakerInCourse`; and `FeatureMap/data-model/db-export/01-tables-and-columns.csv` for the live table name.
**Finding:** Confirmed on all four points. The SQL literally contains a `TODO!!!` line (would be a syntax error if executed). The SQL references `@serviceproviderid` and `@pid`, neither of which is bound (the array only binds `@spid`, `@lucid`, `@whoami`, `@isexempt`). The IF-branch SELECT queries `ServiceProviderApplicationCourse` (singular); the live schema export confirms only `ServiceProviderApplicationCourses` (plural) exists. The success path unconditionally calls `LoadCourseRegistration`, which always throws. A codebase-wide grep for `RegisterNotetakerInCourse` turns up only the DAO/interface/manager-passthrough plumbing — no WCF, REST, or UI caller — confirming it is dormant.

### BUG-M13-016
**Verdict:** CONFIRMED
**Register claim:** `CancelNotetakerAssignment` is the actual writer of `serviceproviderrequestshistory`, but runs its archive-then-clear sequence as one untransacted multi-statement batch, so an interruption between steps could leave the two tables inconsistent. Tagged VERIFIED the write path; UNVERIFIED whether this has ever actually caused an inconsistency (table has 0 live rows).
**What I independently read:** `NotetakingDAO.cs`'s `CancelNotetakerAssignment` SQL text (`SELECT...INTO #t1`, `INSERT INTO serviceproviderrequestshistory SELECT * FROM #t1`, `UPDATE serviceproviderrequests`, a final `SELECT`, `DROP TABLE #t1` — all one string, no `BEGIN TRAN`/`COMMIT`); `FeatureMap/data-model/db-export/06-row-counts.csv`.
**Finding:** Confirmed. No explicit transaction wraps the archive-insert and the later clear-update, so a mid-batch failure would not roll back the already-applied statements. I independently confirmed the parenthetical "0 live rows" against the row-count export — `serviceproviderrequestshistory` is listed at exactly 0 rows — so the UNVERIFIED tag is correctly scoped: there is no live data to inspect for an actual inconsistency. I found no further way to push this past UNVERIFIED (it is an inherently historical/runtime question) within reasonable time.

### BUG-M13-017
**Verdict:** CONFIRMED
**Register claim:** `AssignNotetaker`'s overwrite of an existing assignment is not archived to `serviceproviderrequestshistory`, unlike the cancel path, so a reassignment leaves no trace of the prior assignment.
**What I independently read:** `NotetakingDAO.cs`'s `AssignNotetaker` SQL text (a plain `UPDATE serviceproviderrequests ... SET serviceproviderid=@spid`, no `INSERT INTO serviceproviderrequestshistory` anywhere), contrasted with `CancelNotetakerAssignment`'s explicit archive-insert.
**Finding:** Confirmed exactly as written; minor severity, as the register itself characterizes it.

### BUG-M13-018
**Verdict:** CONFIRMED
**Register claim:** `NotetakingDAO.CreateNotetakerAccount` logs the normal "already registered" outcome at `Error` level, indistinguishable from a genuine failure.
**What I independently read:** `NotetakingDAO.cs`'s `CreateNotetakerAccount` (the SQL's `ELSE` branch sets the output `@serviceproviderid` to `0` when a matching `altid`/`student_no` already exists; the C# then treats any output value `< 1` — including this deliberate `0` — as the single branch that calls `CWLogger.Logger.Error(...)`).
**Finding:** Confirmed exactly as written; both the "already registered" case and a genuine insert failure fall through the identical `Error`-level log call with nothing to distinguish them.

### BUG-M14-012
**Verdict:** CONFIRMED
**Register claim:** `MakeLoan`/`MakeReservation` are transactionally safe for the rows they write, but neither checks for an existing overlapping active loan/reservation on the same product before inserting, and no unique constraint backs this up; two concurrent calls for the same product can both commit.
**What I independently read:** `InventoryLoanDAO.cs`'s `MakeLoan` and `InventoryReservationDAO.cs`'s `MakeReservation` (both wrap their inserts in `BeginDbTransaction`/`CommitDbTransaction`/`RollbackDbTransaction`, but neither runs any pre-insert existence/overlap check); `InventoryLoanManager.cs`/`InventoryReservationManager.cs` (both pass straight through to the DAO, no added check); `FeatureMap/data-model/db-export/02-primary-keys.csv` and `03-indexes.csv` for `InventoryV2_ActiveLoan` and `InventoryV2_Reservation`/`InventoryV2_Reservation_x_Product`.
**Finding:** Confirmed exactly as written. `InventoryV2_ActiveLoan`'s only key is its own identity `LoanID` (nothing constrains `ProductUniqueID`); `InventoryV2_Reservation_x_Product`'s composite PK is `(ProductUniqueID, ReservationID)`, which only blocks a duplicate row under the *same* `ReservationID` — it does nothing to stop two different reservation groups from both claiming the same product. Verified at both the manager layer (no added check) and against the live schema (no constraint).

### BUG-M14-013
**Verdict:** CONFIRMED
**Register claim:** `MakeLoan`'s post-commit audit-snapshot loop silently skips a product with no log if its record can't be re-read immediately after being inserted; that loan gets no audit snapshot, with zero error surfaced. Tagged UNVERIFIED real-world frequency; code-level gap confirmed.
**What I independently read:** `InventoryLoanDAO.cs`'s `MakeLoan` (the post-commit `for` loop calling `inventoryProductDAO.GetProductById(guid2)` behind an `if (flag3)` guard with no `else`); `FeatureMap/data-model/db-export/02-foreign-keys.csv` (`FK_InventoryV2_ActiveLoan_InventoryV2_Product`).
**Finding:** Confirmed. If `GetProductById` returns null for a given product id, the loop body skips to the next iteration silently — no log, no exception, no snapshot. One clarification: the record that fails to "be re-read" is the pre-existing product row (looked up by `ProductUniqueID`), not a row `MakeLoan` itself just inserted — the product must already exist for the `InventoryV2_ActiveLoan` insert to succeed at all, since that table carries a live FK to `InventoryV2_Product`. That FK is exactly why the register's own "UNVERIFIED real-world frequency" framing is apt: the lookup can only fail if the product was deleted/altered in the narrow window between the loan transaction's commit and this read, so the gap is real but necessarily rare. I could not push this further within reasonable time; real-world frequency remains unverifiable from code alone.

### BUG-M14-014
**Verdict:** CONFIRMED
**Register claim:** Inventory's point-of-contact creation uses the same unawaited, unobserved `Task.Run` fire-and-forget pattern already flagged for M04's audit log; if the call throws, the loan/return has already committed but the contact-history entry silently never gets created.
**What I independently read:** `InventoryLoanManager.cs`'s `MakeLoan` and `ReturnLoan` (both call `this.InventoryLoanDAO.MakeLoan`/`ReturnLoan` synchronously first — already committed — then wrap the `PointOfContactManager.CreatePointOfContact` call in `Task.Run(delegate {...})` with no `await`, no stored `Task`, no continuation, no exception handler).
**Finding:** Confirmed exactly as written for both methods.

### BUG-M14-015
**Verdict:** CONFIRMED
**Register claim:** `GoogleBookSearchProvider`'s constructor is `this.OpContext = this.OpContext;`, a self-assignment typo that discards the real `opContext` parameter, so `OpContext` is always `null`; no current method reads it back; the sibling `SchoolBookSearchProvider` does this correctly.
**What I independently read:** `GoogleBookSearchProvider.cs`'s constructor and `OpContext` property (confirmed `OpContext` appears nowhere else in the file — only its declaration and the broken self-assignment); `SchoolBookSearchProvider.cs`'s constructor (`this.OpContext = opContext;` followed by immediate real use via `this.OpContext.WhoAmI`); `BookSearchProviderFactory.cs` (the sole instantiation site, `new GoogleBookSearchProvider(opContext)`, with no property fixup afterward).
**Finding:** Confirmed exactly as written, including the "no observed effect today" framing — `OpContext` is written once (to itself) and never read anywhere else in the class, and the only factory that constructs the class does not patch the property afterward either.

### BUG-M14-016
**Verdict:** CONFIRMED
**Register claim:** the `TOP(100)` catalog-search truncation is invisible at every C# layer above the stored procedure — no row-count check, no truncation flag, no paging parameters sent.
**What I independently read:** `MediaContentDAO.cs`'s `GetMediaContentMatchingUsingEquivalentCoursesAlt`/`GetMediaContentMatchingUsingUserDefinedEquivalentCoursesAlt` (bind only `@searchtext`/`@lucourseid`, call `ExecuteStoredProcedureReader` against `sp_AlternateFormat_SearchMediaContent*`, then loop `while (dataReader.Read())` with no count/paging logic anywhere); the live stored-procedure text in `FeatureMap/data-model/db-export/05-object-definitions.csv` for `sp_AlternateFormat_SearchMediaContent` (parameter list is only `@searchtext varchar(500)`; the result-returning SELECT is `Select distinct TOP(100) ...`).
**Finding:** Confirmed exactly as written; verified independently at both the C# layer and the live stored-procedure definition itself.

### BUG-M15-006
**Verdict:** CONFIRMED
**Register claim:** `VeteranClientManager.CounselorResult`/`AdministratorResult` use a true substring-anywhere match (`IndexOf`), not a prefix match, so status text like "Not Approved" or "Disapproved" would report as approved.
**What I independently read:** `VeteranClientManager.cs`'s `CounselorResult` and `AdministratorResult` (both compute `dynamicDataDTO.Value.ToString().IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0`).
**Finding:** Confirmed exactly as written; independently checked that "Not Approved", "Disapproved", and "Previously Approved, Now Under Review" all satisfy a case-insensitive `IndexOf("approved") >= 0` test.

### BUG-M15-007
**Verdict:** CONFIRMED
**Register claim:** the sibling change-in-benefit check, `VeteranDAO.GetStatus`, correctly uses `StartsWith`, but any non-blank status that doesn't literally start with "approved" collapses to `Denied`; only a completely empty value ever shows as Pending.
**What I independently read:** `VeteranDAO.cs`'s `GetStatus` (empty/whitespace text → `Unspecified`; otherwise `StartsWith("approved", OrdinalIgnoreCase) ? Approved : Denied`); `eVeteranRequestStatus.cs` (the `Unspecified` member is decorated `[VeteranRequestStatus("Pending")]`).
**Finding:** Confirmed exactly as written, including that the enum member actually displayed as "Pending" is `Unspecified`, reachable only from empty/whitespace input.

### BUG-M16-007
**Verdict:** CONFIRMED
**Register claim:** (Non-finding/correction) the anonymous-facing Online Form/Survey submission `INSERT` is fully parameterized; the "raw SQL" framing is about architecture (bypassing the Manager layer), not an injection vulnerability.
**What I independently read:** `Form.cs`'s `btn_submit_Click` and `survey.cs`'s `btn_submit_Click` (both `INSERT` statements use only `@pid`/`@onlineformid`(or `@surveyid`)/`@captchaenabled`/`@isdeleted` `DbParameter`s, with `getdate()` as the only non-parameter literal; no concatenation of request/user input into the SQL text anywhere in either method).
**Finding:** Confirmed exactly as written; no injection vector in either submission path.

### BUG-M16-008
**Verdict:** CONFIRMED
**Register claim:** "Can only be filled in once" is checked only at `Page_Init` and never re-checked at submission time, so a second tab, a stale reload, or back/forward navigation lets a once-only form be submitted twice; confirmed in both Online Forms and Surveys.
**What I independently read:** `Form.cs`'s `Page_Init` (the `CanOnlyBeFilledInOnce` branch queries `people_onlineform` and redirects if a prior non-deleted submission exists) versus its `btn_submit_Click` (no equivalent query anywhere before the `INSERT`); the identical pair in `survey.cs` (`Page_Init`'s `people_survey` check vs. `btn_submit_Click` with no re-check).
**Finding:** Confirmed exactly as written for both Online Forms and Surveys; the guard exists only in the page-load path, never in the postback/submit path.

### BUG-M16-009
**Verdict:** CONFIRMED
**Register claim:** the submission header row and its field-value data are written as two separate, non-transactional operations; a failure saving field data leaves an orphaned, field-incomplete header row while the student never reaches the thank-you page.
**What I independently read:** `Form.cs`'s `btn_submit_Click` (`INSERT INTO people_onlineForm` via a standalone `ExecuteNonQuery`, then a separate, later call to `DynamicScreenLayout.SaveOnlineFormDynamicData`, with `Response.Redirect("thankyou.aspx")` only after both complete) and `survey.cs`'s `btn_submit_Click` (the identical pattern with `people_survey`/`SaveSurveyDynamicData`).
**Finding:** Confirmed exactly as written for both pages; the header insert and the field-data save are two independent, unwrapped calls, and the thank-you redirect is reached only if both succeed.

### BUG-M16-010
**Verdict:** CONFIRMED
**Register claim:** every DAO method querying the `per*data` table family already uses the live "2"-suffixed names; an exhaustive whole-codebase grep found zero bare (non-"2") references to any of the five previously-uncertain table names, so no DAO method would throw today.
**What I independently read:** `DynamicFieldDAO.cs`'s `IsListItemSavedSomewhere` (queries `perstudentdata2`, `perappdata2`, `accommodationdata`, `perinstructordata2`, `perinventorydata2`, `perinvigilatordata2`, `pjadata2`, `pjcdata2`, `pmdata2` — all "2"-suffixed or otherwise unrelated); and I independently re-ran a fresh, whole-repository, case-insensitive, word-bounded grep for the bare forms of the five names the module doc flags as not live (`perinstructordata`, `perinventorydata`, `perinvigilatordata`, `pjadata`, `pjcdata`).
**Finding:** Confirmed exactly as written. My own grep for `\b(perinstructordata|perinventorydata|perinvigilatordata|pjadata|pjcdata)\b` across every `.cs` file in the repository returned zero matches, while the "2"-suffixed forms of the same five names are in active use across five `DynamicForms` DAO files (`QueryStorageDataForReports.cs`, `QueryStorageDynamicField.cs`, `QueryStorageDynamicData.cs`, `DynamicFieldDAO.cs`, `DynamicDataDAO.cs`). This independently reproduces the claimed result.

---

## Summary

19 "New" entries checked across M13-M16: **18 CONFIRMED**, **1 CONFIRMED-WITH-CORRECTION** (BUG-M13-013 — the null-`Provider.Person` crash path is conditional on an empty `UserName`, not strictly unconditional, and the one discovered UI caller was independently verified to already avoid the defect via its own field validators, narrowing — but not fully resolving — the original UNVERIFIED tag), **0 NOT-REPRODUCIBLE**. Both entries that carried an UNVERIFIED sub-tag going in (BUG-M13-016, BUG-M14-013) were pushed one hop further against the live schema export (row counts and foreign keys respectively); both held up as genuine, correctly-scoped code-level gaps whose real-world frequency/impact remains legitimately unverifiable from static code alone. Two claims that independently re-derived data outside the cited source files (BUG-M13-015's "wrong table name" against `01-tables-and-columns.csv`, and BUG-M16-010's "zero bare references" via a fresh whole-repo grep) were both reproduced exactly. No defect in this slice turned out to be a misread, a phantom method/file, or already guarded against elsewhere.
