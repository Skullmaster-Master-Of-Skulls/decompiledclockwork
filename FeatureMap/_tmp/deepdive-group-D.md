# Deep-dive pass — Group D (M13 service providers, M14 alt-format/inventory, M15 veterans, M16 forms/surveys/workflows)

Scope and method per the governing plan and this pass's brief: read-only outside `FeatureMap/`; this is the only
file written. Part 3 traces concrete implementation classes behind the WCF/manager/DAO interfaces the existing
module docs mostly treated as black boxes, in the spirit of the `UnivDataAccessDAO` worked example.

---

## Part 1 — NEEDS-HUMAN register

Deduplicated across the four module files' own "Open questions" sections (plus inline `[NEEDS-HUMAN]` tags
found elsewhere in each file's body) and `PROGRESS.md`'s "Open questions log". Generic "every screen's layout is
`[NEEDS-HUMAN]`" rows are omitted (handled centrally). Where this pass's own Part 3 research materially answers
or narrows a question, that is noted inline rather than silently dropping the item.

### M13 — Service providers

1. **[M13] Interpreter/captioning/other non-notetaking provider types were planned but never built — is there
   real institutional demand, and how is this handled today (paper process, a tool outside this decompile, not
   at all)?** The data model has carried `eServiceProviderType.Interpreter`/`Real_time_captioner`/`Teamer`/
   `Coach`/`Custom1-5` since the oldest schema generation found, but no business logic, WCF operation, or UI
   screen for any of them was ever found, in any of three successive rewrite generations. Code alone cannot
   answer "does UVic offer this some other way" — it can only show the gap. *Cited in:*
   `M13-service-providers.md` ("Also resolved: does `Common.UI.Web.Interpreters` ever get used" section, Open
   question 1), `PROGRESS.md` Open questions log item 15.
2. **[M13] Is provider-to-request matching (notetaker/tutor/generic service-provider) actually performed
   manually by staff day to day?** Every method that would *propose or create* a match — on both the current
   and legacy generic-provider models — is an unimplemented stub; even the one live, correct candidate-listing
   SQL (`ActiveServiceProvidersByCourse`/`AssignedServiceProvidersByCourse`/
   `sp_ServiceProviders_PotentialByCourseWithAssigned`) has no reachable C# caller anywhere in this decompile.
   Yet `ServiceProviderRequests` has 23 live rows, so assignments evidently happen somehow. Whether that is a
   human calling/emailing a provider directly with no record in Clockwork, or a WinForms screen not in this
   decompile, cannot be determined from source. *Cited in:* `M13-service-providers.md` "Key open question"
   section, Business rule 13, Open questions 1 (second half) and 3; `PROGRESS.md` Open questions log item 14.
3. **[M13] No staff-facing screen for approving a new notetaker/tutor application or managing the roster was
   found anywhere.** Confirm whether this happens through a generic DynamicForms/per-student-data edit screen
   elsewhere, through the WinForms desktop client (whose host `.exe` is itself missing from this decompile), or
   not at all today. *Cited in:* `M13-service-providers.md` Actors and roles, Permissions and settings, Open
   question 2 (same question restated three times in the file).
4. **[M13] Is the WinForms-era `ClockWorkAPI.ServiceProviders.*` tree, and separately
   `ClockWorkWebAPI.ClockWorkAPIReplacement.ServiceProvider`, actually exercised by the undecompiled desktop
   client?** Specifically: does a WinForms "match a provider to a request" screen exist/have existed that calls
   `sp_ServiceProviders_PotentialByCourseWithAssigned` directly (a 2014-vintage, fully-coherent stored procedure
   with zero C# callers anywhere in this decompile — a strong candidate for exactly this)? *Cited in:*
   `M13-service-providers.md` Open question 3.
5. **[M13] No confirmed scheduler wiring for the lecture-note deletion-purge operations**
   (`DeleteAllNotesMarkedForDeletionTodayOrEarlier`) was found — confirm whether a Hangfire job (cross-ref M20)
   actually calls these, or stale rows simply accumulate (moot in practice today since `NotetakerDocument` has 0
   live rows, but relevant the moment the feature is ever used). *Cited in:* `M13-service-providers.md` Actors
   and roles, Integrations and jobs, Open question 4.
6. **[M13] `user/appt/TutorSchedule_*` and `user/test/TutorSchedule_MyUpcomingAppts2`** look like an older or
   parallel tutoring-appointment area, not reconciled with `TutoringStudents`/`TutoringTutors` in this project.
   Confirm whether dead/superseded or serving a distinct purpose. *Cited in:* `M13-service-providers.md` UI
   entry points, Open question 5.
7. **[M13] Confirm ownership of the `common` table** referenced by the legacy matching query
   (`c.email`/`c.assignedcounsellorpid`/`c.advisortitle`) — likely M01/M03, not confirmed. *Cited in:*
   `M13-service-providers.md` DB objects referenced, Open question 6.
8. **[M13] `serviceproviderrequestshistory` — partially resolved by this pass.** The module doc says "no
   DAO/query reference found anywhere in the decompiled C#" for this table and asks whether a DB trigger
   populates it. **This pass's Part 3 research found a direct C# writer**: `NotetakingDAO.CancelNotetakerAssignment`
   archives the current row into `serviceproviderrequestshistory` before clearing the live assignment (see Part
   3, finding M13-N6). So the write path is application code, not a trigger — that half of the question is
   answered. What remains open: the table has 0 live rows despite this method existing, consistent with the
   "cancel an assigned notetaker" feature (`NOTETAKINGB_AllowStudentsToCancelNotetaker`-gated) apparently never
   having been exercised in production — worth a direct confirmation with staff rather than inferring it.
   *Cited in:* `M13-service-providers.md` Open question 8, DB objects referenced table; this file's Part 3
   finding M13-N6.
9. **[M13] Does zero lecture notes ever uploaded/downloaded** (`NotetakerDocument`/
   `NotetakerDocumentStudentDownloads` both 0 rows, despite the notetaker-identity/request side having light
   real usage) mean no institution using this database has ever had a notetaker upload notes *through
   Clockwork* (as opposed to e-mailing them, or using a different system)? Changes the rebuild-scope calculus
   for the whole upload/download/sample-notes/soft-delete machinery considerably if true. *Cited in:*
   `M13-service-providers.md` Open question 9.
10. **[M13] Is the Tutoring authorization-check inconsistency between `sp_Tutoring_AllTutors` (checks the
    configured flag's *value*) and `sp_Tutoring_TutorSearch` (checks only that a row *exists* for the control
    id, regardless of value) actually reachable in practice** — i.e., would a tutor whose "authorized" flag was
    explicitly set to false/0 really show up in search results? And separately, would an unconfigured
    `@activecid=0` cause `sp_Tutoring_TutorSearch` to return zero tutors from every search? Neither was re-traced
    to a live caller's actual parameter value in this pass. *Cited in:* `M13-service-providers.md` Business rule
    20 (trailing clause, not restated in the numbered Open questions list).
11. **[M13] Is the light real-world usage of Notetaking/Tutoring (`ServiceProviders`=7 rows,
    `ServiceProviderRequests`=23 rows) because the program is genuinely small at this institution, or because it
    is underused/declining relative to how many students could use it?** Not answerable from code or schema
    alone. *Cited in:* `PROGRESS.md` Open questions log, unnumbered Phase-4 addendum under item 31 ("(M13)
    `spprovider`/`sprequest`/... — ... with very light real-world usage (small program, or underused — worth
    asking staff which)").

### M14 — Alternative format and inventory

12. **[M14] Is there a staff screen for Alt-Format job/volunteer/vendor/publisher management anywhere outside
    this decompile** (a separate app, an undecompiled WinForms project, a manual/SQL-only workflow)? Every
    operation needed to run the conversion pipeline exists in code with zero confirmed caller, and the data
    confirms it (every Alt-Format table but one seeded lookup has 0 live rows). *Cited in:*
    `M14-altformat-inventory.md` Actors and roles, UI entry points, Open question 1.
13. **[M14] Which external client actually manages Inventory day to day?** Largely resolved already: Inventory
    has real, recently-touched live data (`InventoryV2_Product`=142 rows, `InventoryV2_ProductSnapshot`=852 rows,
    last modified ~7 months before the Phase 4 export) despite zero UI callers found across all three
    client-connection modes in this decompile — almost certainly a client outside this decompile, most likely
    the missing WinForms desktop host. The residual, unresolved piece is *which* client, so a rebuild can scope
    a replacement UI rather than mistakenly treat Inventory as a removal candidate. *Cited in:*
    `M14-altformat-inventory.md` Open question 2 (marked `[RESOLVED — Phase 4]` for the "is it used" half only);
    `PROGRESS.md` Open questions log item 17.
14. **[M14] What are the actual live label values in the three admin-editable lookup tables** —
    `MediaJobStatus` (21 rows), `InventoryProductStatus` (5 rows), `InventoryLoanStatus` (4 rows)? Row *counts*
    are known from the Phase 4 export; the text labels are not, and matter for confirming e.g. whether
    `MediaJobStatus` has rows literally named to match the hardcoded strings the "2" stored procedures insert.
    *Cited in:* `M14-altformat-inventory.md` Statuses and state machines, Open question 3.
15. **[M14] What sets `MediaRequestStatus.In_Progress`, `Ready_To_Pick_Up_or_Download`, and `Delivered`?** No
    C# call site and none of the 36 stored procedures read in Phase 4 sets any of these three values explicitly
    — plausibly a staff screen not found, or direct DB edits only. *Cited in:* `M14-altformat-inventory.md`
    state diagram, Open question 4.
16. **[M14] Who, if anyone, actually receives `InventoryV2_ReservationGroup.NotificationEmails` when
    `BeNotified=1`?** The data's storage location is now confirmed (the group-level columns, populated on the
    one live reservation — not the always-empty per-product-line columns of the same name), but no sender code
    was found for either shape. *Cited in:* `M14-altformat-inventory.md` Notifications and documents, Open
    question 5.
17. **[M14] Is `SETTING_AlternateFormat_EnableAlternateFormat` read anywhere as an actual hard gate**, and is its
    scope per-user or effectively global? Declared but no caller was traced in this pass; if it isn't read, the
    module is effectively always-on once a student clears the accommodation gate. *Cited in:*
    `M14-altformat-inventory.md` Permissions and settings table, Open question 6.
18. **[M14] What does `INVENTORYSYSTEM_TempFilesPath` actually get used for?** Declared, no caller traced.
    *Cited in:* `M14-altformat-inventory.md` Permissions and settings, Open question 7.
19. **[M14] What is `Common.Public.Entities.AlternativeFormat.ContactInfo` actually for?** A generic contact
    shape with zero confirmed reader/writer. *Cited in:* `M14-altformat-inventory.md` Data model table (marked
    `[NEEDS-HUMAN]` inline), Open question 8.
20. **[M14] Is Alternative Format actually used at all, or has the portal simply never launched at this
    institution** (vs. ran briefly and was purged, vs. this export predating go-live)? Every live table in this
    sub-domain is empty except the admin-seeded `MediaJobStatus` lookup — no student request, catalog entry,
    vendor, or publisher row has ever existed. Changes whether a rebuild treats the whole student+staff stack as
    a live system with data to migrate or as a reference implementation to adapt. *Cited in:*
    `M14-altformat-inventory.md` Open question 9.
21. **[M14] Does anything actually enforce licensing where `AlternateFormatLicenseRequiredAttribute` hardcodes
    `return true`?** This is a genuine security/access-control gap as written (see Part 2, baseline bug), but
    the live database also holds a real, populated, generic per-product license mechanism
    (`LicenseSystem_LicenseInfo`/`LicenseKeyInfo`/`ProductInfo`, 21 product rows) that other modules may call
    instead — confirm whether any module actually calls it, and whether "Alternate Format" was simply never
    registered as one of its product names (a plain omission) rather than a deliberate no-op. *Cited in:*
    `M14-altformat-inventory.md` Open question 10; `PROGRESS.md` Open questions log item 16 (the original,
    pre-Phase-4 framing of the same gap) and Security findings section.
22. **[M14] Were `AlternativeFormat_MediaContentImage`, `AlternativeFormat_Student_MediaContentFile_Download`,
    `InventoryV2_ProductImage`, and `InventoryV2_AttachedFileData` ever actually deployed to this database,
    dropped in a past migration, or does the export simply predate them?** Bears directly on whether local
    thumbnail caching, student download-audit logging, the Inventory product "picture" field, and attached-file
    binary storage are silently non-functional in production right now. *Cited in:*
    `M14-altformat-inventory.md` Entity↔table mapping notes, Open question 11.

### M15 — Veterans

23. **[M15] Where do a benefit counselor and an administrator actually set their status/note fields today?** No
    web page, WinForms screen, or `DynamicScreens` tool referencing `VETERANS_CounselorStatusCid`/`AdminStatusCid`
    (by setting key or literal control name) was found anywhere. Options not ruled out: a generic staff
    "view/edit this student's dynamic-form data for screen N" tool elsewhere in the portal, the missing WinForms
    desktop client, or direct DB/report edits. *Cited in:* `M15-veterans.md` Actors and roles, Open question 2;
    `PROGRESS.md` Open questions log item 21.
24. **[M15] Is the Reports-based username→student-number lookup in `register.aspx`
    (`VETERANS_DataSync_PreviewNotetakerDataReportId`, falling back to the *Notetaking* module's
    `NOTETAKINGB_ReportIdToRetreiveNotetakerStudentNumberFromUsername` if unset) intentional reuse, or a
    copy-paste leftover from the Notetaking registration flow?** The fallback setting's name has nothing to do
    with Veterans. *Cited in:* `M15-veterans.md` Open question 3.
25. **[M15] Are `VeteranDynamicFormIds`/`VeteranImportantAnswers` (zero consumers found) genuinely dead
    leftovers from an earlier, more explicit version of `ben.aspx`, or does some other part of the system (a
    report, an export) expect to populate/read them?** *Cited in:* `M15-veterans.md` Open question 4.
26. **[M15] What are the actual VA chapters/program types in use today?** Chapter values live entirely in
    DB-configured lookup-list rows (not code), so the rebuild's chapter list can't be confirmed from source; the
    unused `VeteranDynamicFormIds` class names 30/33/35/1606/1607 as a hint only. *Cited in:* `M15-veterans.md`
    Open question 5.

### M16 — Forms, surveys and workflows

27. **[M16] Is the session-notes form-approval workflow (`FormApproval`/`FormApprovalTrainee`/
    `FormApprovalSupervisor`) actually used at this institution, and if so where does the UI live?** No web,
    WinForms, or `DynamicScreens` caller was found for any of the three contracts; `FormApproval`,
    `FormApprovalComment`, and `FormApprovalSignature` are all confirmed 0 live rows, which strongly supports
    "not used" but doesn't fully rule out a recently-reset/migrated database. *Cited in:*
    `M16-forms-surveys-workflows.md` CW-M16-012, Open question 1.
28. **[M16] Has any institution ever defined a Custom Form through the running application**, or was every live
    `CustomForm`/`CustomDataInstance` row (currently: none — both are 0 rows) inserted directly, e.g. by
    TechnoPro during setup, rather than through a traceable UI? No `ICustomForm`/`ICustomField`/
    `ICustomFormListItem` caller was found anywhere. *Cited in:* `M16-forms-surveys-workflows.md` CW-M16-015/016,
    Business rule 3, Open question 2.
29. **[M16] Resolved by this pass's own research.** The module doc flagged as open whether `DynamicFieldDAO`'s
    hardcoded SQL for `perinstructordata`/`perinventorydata`/`perinvigilatordata`/`pjadata`/`pjcdata` (bare, no
    "2") is a latent bug (querying tables absent from the live schema) or whether the C# literal already
    includes the "2". **This pass read `DynamicFieldDAO.IsListItemSavedSomewhere` directly and additionally
    grepped the entire decompiled codebase for every bare form of all 7 names: zero bare occurrences of
    `perinstructordata`, `perinventorydata`, `perinvigilatordata`, `pjadata`, or `pjcdata` exist anywhere in the
    C# source — every live reference already uses the confirmed-live "2"-suffixed table/view name.** No DAO
    method would throw today from this. See Part 3 finding M16-N4 for detail. *Cited in:*
    `M16-forms-surveys-workflows.md` Business rule 11, Open question 3 (residual clause), Pain points; this
    file's Part 3.
30. **[M16] Where/when does `Common.DynamicCompiler`'s compiled code for `DynamicForm.CSharp_FormLoad/FormSave/Misc`
    actually get invoked during a form's lifecycle?** The compile scenario itself is confirmed (Phase 1); the
    invocation site at form load/save time was not located in this or any prior pass. *Cited in:*
    `M16-forms-surveys-workflows.md` CW-M16-009, Open question 4.
31. **[M16] Where do staff actually triage Online Form/Survey submissions today?** The manager operations
    (`OnlineFormQueueManager`/`SurveyQueueManager`) are fully implemented and clearly staff-shaped, but no
    ASPX/controller referencing them was located anywhere in `ClockWorkWeb`. *Cited in:*
    `M16-forms-surveys-workflows.md` UI entry points, Open question 5.
32. **[M16] Does Surveys have its own module-enabled/licensing gate** mirroring Online Forms'
    `Setting.MODULES_ENABLED_OnlineForms` + `Group.ONLINEFORMS` licensing check? Not found in `survey.cs` in any
    pass. Largely moot in practice at this institution — the live `Survey` table has 0 rows (never configured)
    — but still an open code-level question. *Cited in:* `M16-forms-surveys-workflows.md` Permissions and
    settings, Open question 6.
33. **[M16] What is the initial `eFormApprovalState` actually set to by `FormApprovalDAO.CreateFormApproval`,
    and does `UnApproveFormApproval` really reset `CurrentState` away from `Approved`** (it removes the
    supervisor signature and adds a comment, but no explicit status-field update was observed in the manager
    method)? If it doesn't, a form could display "Approved" with no valid signature behind it — flagged for
    human verification before treating as a confirmed bug, since this project's own module doc held it to that
    standard. *Cited in:* `M16-forms-surveys-workflows.md` Open question 7, Pain points.
34. **[M16] Is `WorkflowManager`/`WorkflowDAO` truly 100% unused in production**, or does some other module
    (M17 documents, M18 reports, or a web Area not grepped by name) call it? Zero instantiation sites were found
    anywhere in the decompile, including inside Vets, which reimplements the same idea independently instead of
    calling this manager. *Cited in:* `M16-forms-surveys-workflows.md` Business rule 4, Open question 8.
35. **[M16] Confirm the exact `eDynamicFormType` member name(s)/values behind two DB-confirmed-but-code-unconfirmed
    postfixes**: `Hide`/`Hide2` (backing the `people_hide` suppress-a-person-record workflow — most plausibly
    M01's) and the postfix spelled `pie` in table names (backing `perinvigilatordata2` — most plausibly M08's
    invigilator/proctor domain). Both have the full generic 4-table shape but 0 live rows and were not in the
    Phase 1-3 enum read. *Cited in:* `M16-forms-surveys-workflows.md` Business rule 12, Open question 9.
36. **[M16] Which generation of the PerStudent dynamic-form edit-history archive is actually authoritative?**
    Three uncoordinated table families exist (`archive_maininfops`-style, `MainInfoPSArchive`-style,
    `MainInfoPsArchive2`-style); the only confirmed reporting view (`perstudentarchivedata2`) reads the *middle*
    generation, not the largest/newest-looking one (`DateTimeInfoPsArchive2` alone has 6.3M rows). Confirm with
    staff/DBA which is current, and whether any report is silently reading stale history. *Cited in:*
    `M16-forms-surveys-workflows.md` Business rule 13, Open question 10.
37. **[M16] Is `LegacyDynamicDataSaveLoadManager` (CW-M16-013) ever actually used by anything beyond its own WCF
    service-manager registration** — the same "built but bypassed" shape already seen for other `Legacy*`
    classes in M03/M04? Not among the module's own numbered Open questions, but flagged inline with
    `[NEEDS-HUMAN]` and never resolved. Related: the module separately flags that the accommodation batch-letter
    run (CW-M16-011) and this same Legacy shim both "look job-shaped" but have no confirmed scheduled trigger —
    worth confirming together whether either runs on a schedule or is purely staff-triggered on demand. *Cited
    in:* `M16-forms-surveys-workflows.md` CW-M16-013, Integrations and jobs section.
38. **[M16] Is the Online Form/Survey anonymous-submission-plus-raw-SQL-bypass architecture a known, accepted
    design, or an unintended gap?** This pass's Part 3 research materially informs but does not fully settle
    this: the raw INSERT itself is safely parameterized (not a SQL-injection gap as such), but the same code
    paths have a confirmed TOCTOU bypass of "can only be filled in once" and a confirmed non-transactional
    header+field-data save (see Part 3 findings M16-N2/M16-N3) — neither of which reads as a deliberate design
    choice. Whether the institution considers the residual risk (duplicate "once-only" submissions, orphaned
    partial submissions) acceptable is a judgment call for staff, not something code alone can answer. *Cited
    in:* `PROGRESS.md` Open questions log item 18; this file's Part 3.

Two inline `[NEEDS-HUMAN]`/`[INFERRED]` tags recur in M16 without being distinct questions and are intentionally
*not* listed above: the missing `Common.UI.WinForms.DynamicFormsControls` project (Business rule 10) is the same
"is the WinForms desktop client still installed" question already tracked project-wide in `PROGRESS.md`'s
general Open questions log item 1, not a new M16-specific question; and the M01/M08 cross-reference notes for
`Hide`/`pie` are folded into item 35 above rather than restated separately.

---

## Part 2 — Bug register baseline (already-documented, VERIFIED)

Pulled from `synthesis/improvement-opportunities.md` §1 (Security), §5 (Correctness/data-integrity), §6
(per-module Pain points), §7 (Functional gaps) for M13/M14/M15/M16, plus each module file's own "Pain points and
improvement ideas" section for items not already folded into the synthesis doc. All tags **VERIFIED** (each was
originally derived from reading the actual implementation, several reinforced by the Phase 4 live-DB export).

### M13 — Service providers

- **Five to six independent, overlapping representations of "service provider"** across three rewrite
  generations (WinForms-era raw ADO; a legacy layered WCF model partially live; a current layered WCF model
  that is essentially entirely stub methods and whose tables were never even provisioned live; two web-side
  static ADO helper classes). `improvement-opportunities.md` §4/§6-M13.
- **The actual automatic service-provider-matching algorithm was never implemented in either generation** —
  every method that would propose/create a match throws `NotImplementedException`, and the one DB-level
  candidate-listing mechanism that exists is unreachable from any C# path found. `improvement-opportunities.md`
  §6-M13, §7.
- **`MergeDuplicateRequestsForTwoStudents` (current model) writes to the legacy `serviceproviderrequests` table**
  instead of its own model's `sprequest` table — moot in practice since `sprequest` doesn't exist in the live
  database at all, but a real design confusion if the legacy model is ever kept. Exact citation, confirmed by
  this pass: `ServiceRequestDAO.MergeDuplicateRequestsForTwoStudents`
  (`Common.DAO.Impl/Common/DAO/Impl/ServiceProvider/ServiceRequestDAO.cs`) — a single parameterized
  `UPDATE serviceproviderrequests SET personid=@pidnew WHERE personid=@pidold`. `improvement-opportunities.md`
  §5 item 6, §6-M13.
- **Despite extensive upload/download/sample-notes/soft-delete machinery, the live database shows zero lecture
  notes have ever actually been uploaded or downloaded.** `improvement-opportunities.md` §6-M13.
- **Tutor/tutee "active"/"authorized" status is a configurable-but-optional flag** — if an institution never
  configures `TUTORING_TutorIsAuthorizedCid`/`StudentIsAuthorizedCid`, every group member/student is implicitly
  treated as authorized ("secure by configuration, not by default"). `improvement-opportunities.md` §6-M13.
- **Interpreter/captioning services were planned from the earliest schema generation but never built** — a real
  functional gap, not a removed feature. `improvement-opportunities.md` §7.
- *(Not in the synthesis doc — from the module file's own Pain points, folded in here.)* **Within Notetaking
  itself the same data is fetched via (at least) four independent raw-SQL/contract paths that could silently
  drift out of sync**: the clean `INotetaking` contract, a raw-SQL path in `ClockWorkWebAPI.QueryStorage` for the
  notetaker's own course list, a second raw-SQL path for the student's "choose a notetaker" screen, and
  `sp_Notetaking_StudentNotes` called directly by the download-notes page. `M13-service-providers.md` Pain
  points.
- *(Not in the synthesis doc.)* **A previously-undocumented, FK-linked, fully-empty shadow table**
  (`serviceproviderrequestshistory`) exists live with no DAO/query reference found in the Phase 1-3 pass — this
  pass's Part 3 research found the actual writer (see Part 1 item 8 / Part 3 M13-N6). `M13-service-providers.md`
  Pain points.
- *(Not in the synthesis doc.)* **`sp_Tutoring_TutorSearch` and `sp_Tutoring_AllTutors` test "is this tutor
  authorized" differently at the SQL level** — one checks the configured flag's value, the other only checks
  that a row exists for the control id. `M13-service-providers.md` Business rule 20, Pain points.
- *(Not in the synthesis doc.)* **Lecture notes have their own bespoke soft-delete mechanism**
  (`NotetakerDocument.DeletionDate` plus dedicated mark/unmark/purge operations) duplicating, rather than
  reusing, the system-wide `MarkedForDeletion` engine documented for M21. `M13-service-providers.md` Pain
  points.

### M14 — Alternative format and inventory

- **Security: the Alt-Format student portal's 4th-of-4 authorization gate ("licensed") is hardcoded
  `return true`** — a permanent no-op. `improvement-opportunities.md` §1 item 3; `PROGRESS.md` Security findings.
  (See Part 1 item 21 for the residual human question about whether a different, generic license mechanism
  covers this gap in practice.)
- **No double-booking protection for equipment loans/reservations at the DB/DAO layer as originally framed**
  — refined with precision by this pass's Part 3 research (see M14-N1): the row-creation itself for both
  `MakeLoan` and `MakeReservation` *is* wrapped in a transaction, but neither checks for an existing overlapping
  active loan/reservation on the same product before inserting, and no unique constraint backs this up either.
  `improvement-opportunities.md` §5 item 12, §6-M14.
- **Whole-feature "dead" staff UI, twice over** — the entire staff half of Alt-Format and the entirety of
  Inventory (both roles) have zero UI callers found anywhere in this decompile, at a larger scale than any other
  module's instance of this pattern. `improvement-opportunities.md` §6-M14.
- **Permission checks are inconsistent across Inventory write operations** — only
  `InventoryProductManager.DeleteProduct` enforces `IsInventoryAdmin`; create/update product, make-loan, and
  make-reservation have no equivalent check in `Common.Core` (confirmed directly by this pass's reading of
  `InventoryProductManager.cs`). `improvement-opportunities.md` §6-M14.
- **Two deprecated stored procedures, headed `-- DEPRECATED!!!` in the database itself, are still live next to
  their "2" replacements** (`sp_AlternateFormat_CancelMediaJob`/`MarkMediaJobAsCompleted` vs. `...2`) and were
  never dropped — nothing stops a future direct-SQL script or rediscovered caller from invoking the old pair and
  writing into the now-legacy archive table instead of the current one. `improvement-opportunities.md` §6-M14.
- **Silent result truncation in catalog search** — `SearchMediaContent`/`SearchMediaContentFile` and their
  equivalent-courses variants cap at `TOP(100)` with no count returned and no paging. Confirmed by this pass at
  the C# layer too: `MediaContentDAO.GetMediaContentMatchingUsingEquivalentCoursesAlt` (and its
  `UserDefined`/`Async` siblings) read whatever the stored procedure returns via a plain read loop with no
  awareness of, or signal for, a cap. `improvement-opportunities.md` §6-M14.
- *(Not in the synthesis doc.)* **Two different legacy setting-key prefixes for the same sub-domain**
  (`SETTING_AlternateFormat_*` for feature toggles vs. `SETTING_AlternativeFormat_*` for per-category
  dynamic-form IDs, alongside the newer `ALTERNATEFORMAT_*` enum family) — at least three rounds of settings
  evolution touching one module. `M14-altformat-inventory.md` Pain points.
- *(Not in the synthesis doc.)* **Proof-of-purchase/catalog-creation failures fail silently** —
  `CreateStudentMediaRequest` logs and `continue`s past any failure to create/resolve a new catalog entry,
  leaving that request line un-persisted with no error surfaced to the student beyond a log line.
  `M14-altformat-inventory.md` Pain points.
- *(Not in the synthesis doc.)* **Inventory category membership is matched by string, not foreign key**
  (`InventoryProduct.CategoryName` against `InventoryCategory.CategoryName`, its own primary key) — renaming a
  category requires a careful cascading string update across every product row. `M14-altformat-inventory.md`
  Pain points.
- *(Not in the synthesis doc.)* **Two near-duplicate "returned loan" shapes** (`InventoryArchivedLoan` embedding
  a full snapshot vs. `InventoryReturnedLoan` extending `InventoryLoan` directly) exist for the same conceptual
  "closed loan" record, read by different DAO methods. `M14-altformat-inventory.md` Pain points.
- *(Not in the synthesis doc.)* **The live schema has drifted from what the decompiled C#/SQL predicts in both
  sub-domains**: four referenced tables don't exist live (two image/cache tables, a download-audit table, an
  attached-file-bytes table), while several tables exist live that weren't named in the earlier C#-only pass
  (`AlternativeFormat_Archive_MediaJob`/`Cancelled_MediaJob`/`Completed_MediaJob`,
  `InventoryV2_Reservation_x_Product`). `M14-altformat-inventory.md` Pain points.

### M15 — Veterans

- **An entire fuller, architecturally cleaner "Model B" (`Vets`) was built and never wired up** — own tables
  (confirmed absent from the live database entirely, not merely unused), its own step enum, Custom Forms
  integration, staff screener/certifier fields — and its one entry point (creating an application) has no
  caller, so nothing downstream can ever run. `improvement-opportunities.md` §6-M15.
- **Approval/denial is detected by a case-insensitive text match on free-text status display text, in two
  independent places** — refined with precision by this pass (see M15-N1/M15-N2): the module doc characterizes
  this as a "prefix" match, but the actual code in `VeteranClientManager.CounselorResult`/`AdministratorResult`
  is a true substring-anywhere match (`IndexOf`, not `StartsWith`), which is materially more bug-prone than a
  prefix match would be. `improvement-opportunities.md` §6-M15.
- **The live wizard's step-unlock logic has no persisted audit trail** — `CtrlTaskCheckList` recomputes
  everything from current data on every page view, with no record of who set the counselor/admin status, when,
  or what it changed from. `improvement-opportunities.md` §6-M15.
- *(Not in the synthesis doc.)* **Three different mechanisms exist for "locate which Dynamic Forms control is
  this" within the same handful of live pages**: Setting-configured control id (the majority), literal control
  name queried directly against `dynamiccontrols` (`agreement.aspx`), and literal control name through
  `IDynamicFieldClientManager.LoadFieldByName` cached in `ClientCache` (`benchange.aspx`). `M15-veterans.md` Pain
  points.
- *(Not in the synthesis doc.)* **`agreement.aspx`'s "mark package for review" write bypasses
  `DynamicScreenLayout.SaveDynamicData`/any manager**, running a hand-built `IF EXISTS...UPDATE...ELSE INSERT`
  directly against `datetimeinfopm` from the ASPX code-behind — the same raw-SQL-bypass pattern M16 flagged for
  Online Forms/Surveys, but for an authenticated student's own data. `M15-veterans.md` Pain points.
- *(Not in the synthesis doc.)* **`benchange.aspx`'s confirmation email uses a different `SendEmail` overload
  than `register.aspx`/`agreement.aspx`** and does not set the `eWebModule.Veterans` default from-address/
  signature the other two set explicitly — likely still works but an inconsistency worth checking.
  `M15-veterans.md` Pain points.

### M16 — Forms, surveys and workflows

- **Two fully-built, zero-caller feature surfaces**: Custom Forms' authoring CRUD, and the entire Workflows
  engine. `improvement-opportunities.md` §6-M16.
- **Public self-service submission pages bypass their own application's layering** with raw inline `INSERT` SQL
  run directly in the ASPX code-behind instead of through `OnlineFormManager`/`SurveyManager`. Confirmed and
  refined by this pass (see M16-N1/M16-N2/M16-N3): the raw INSERT itself is properly parameterized (not a SQL
  injection vector), but the bypass pattern does carry two other concrete consequences — a TOCTOU "once only"
  bypass and a non-transactional header+field-data save. `improvement-opportunities.md` §6-M16.
- **Three different mechanisms exist for "a student fills in a configurable form"** (general Dynamic Forms
  directly; the Online Form/Survey self-service wrapper; the legacy hard-coded "Form A/B/C" pattern) with no
  shared validation/status-transition model. `improvement-opportunities.md` §6-M16.
- **Status fields (`eOnlineFormStatusType`/`eSurveyStatusType`) have no enforced transitions** — staff can jump
  a submission to any status from any other at any time. `improvement-opportunities.md` §6-M16.
- **5 of 7 bare `per*data` table/view names a DAO references were thought possibly not to exist live** — **fully
  resolved by this pass**: they do exist, just always under their "2"-suffixed name in the actual C# (see Part 1
  item 29 and Part 3 M16-N4). `improvement-opportunities.md` §6-M16 (as originally framed, now superseded by this
  pass's direct-code-read resolution).
- *(Not in the synthesis doc.)* **`eCustomDataPurposeCode` hard-codes three Vets-specific values into a
  supposedly generic Custom Forms enum** (`VeteranChapter`, `VeteranAdministratorStatus`,
  `VeteranCounsellorStatus` out of 6 total values) — confirms the "generic" engine was in practice purpose-built
  for one consumer. `M16-forms-surveys-workflows.md` Pain points.
- *(Not in the synthesis doc.)* **PerStudent dynamic-form edit history is split across three uncoordinated
  archive-table generations, and the one confirmed reporting view reads the stale(r) one** — see Part 1 item 36
  for the open human-confirmation question this feeds. `M16-forms-surveys-workflows.md` Business rule 13, Pain
  points.

---

## Part 3 — New findings (interface/implementation tracing)

Triage note: effort was weighted toward the paths each module's own doc and this pass's brief flagged as either
*currently live and real-traffic-bearing* (Notetaking's live methods; Inventory's loan/reservation writes, which
Phase 4 confirmed are the one part of M14 with real production data; the Veteran counselor/admin status read;
the anonymous-facing Online Form/Survey submission code) or *explicitly named by the brief* (`Common.Core.GoogleBooks`,
the `ServiceProvidersOriginal` "partially live" read methods). Lower-value targets already known to be fully
unreached with zero live rows (the current SP-model's stub managers, `FormApproval`, Custom Forms authoring,
Workflows) were spot-checked at most, consistent with the existing module docs' own findings, rather than
re-read in full.

**Mapping deviation to flag:** for M13, `ServiceProviderOriginalProviderDAO`/`ApplicationDAO`/`MatchingDAO`/
`RequestDAO`/`RequestDetailDAO`/`ApplicationCourseDAO`/`ApplicationAvailabilityDAO` do **not** live at
`Common.DAO.Impl/Common/DAO/Impl/ServiceProvidersOriginal/` as the manager/DAO directory-correspondence heuristic
would suggest — they are at `Common.DAO.Impl/Common/Core/ServiceProvidersOriginal/*.cs` (note `Common/Core`, not
`Common/DAO/Impl`, in the path under that project). Only `ServiceProviderOriginalNotesDAO.cs` and the
`QueryStorageServiceProvidersOriginal/*` SQL-text classes are at the "expected" path. Found via `Glob`/`Grep`,
not the listed path. All other M13/M14/M15/M16 directories named in the brief matched exactly.

### M13 — Service providers

**M13-N1. `NotetakingDAO.LoadMatchingNotetakersWithLectureNoteUploadsByCourse` can never return data — corrects
the module doc's "fully implemented" characterization.**
File: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.LoadMatchingNotetakersWithLectureNoteUploadsByCourse`.
The method opens a reader over a `SELECT DISTINCT` of matching notetaker+course rows, but never calls
`IDataReader.Read()` before reading column values, and has no loop at all — every sibling method in the same
file explicitly calls `.Read()` or loops with `while (dataReader.Read())` first. Worse, even the one row it
attempts to build is assembled into a local `list` that is then discarded: all three possible exit paths in the
method (reader null, the one record parsed to null, and the "success" path after the `using` block closes) return
`null`, never the populated list. **Concrete failure scenario:** any caller of `INotetaking.LoadMatchingNotetakersWithLectureNoteUploadsByCourse`
(the manager-level wrapper is a pure pass-through) gets back either an exception (most likely, since reading an
un-advanced reader's columns typically throws `InvalidOperationException` in ADO.NET) or, in the best case, always
`null` — never actual matches, regardless of what data exists. The module doc cites this method as "fully
implemented but not used" by the live "choose a notetaker" screen (which uses a separate raw-SQL path instead) —
that framing is accurate about *reachability* but not about *correctness*: had anything ever called this method,
it would not have worked. **VERIFIED** — read directly; the missing `.Read()` and the `return null` after the
`using` block are unambiguous in the decompiled source. The only soft point is whether it throws vs. silently
returns null on the "success" path, which depends on the ADO wrapper's exact behavior and doesn't change the
conclusion that the method is non-functional either way.

**M13-N2. `AssignNotetaker` only emails the notetaker the *first* time they're picked for a course — every
subsequent student assigned to the same notetaker+course gets no notification sent.**
Files: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.AssignNotetaker`;
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/NotetakingStudents/user_NotetakingStudents_ChooseNotetaker.cs` (around
the `"Select"` command-name branch of the grid's `ItemCommand` handler). `AssignNotetaker` updates the student's
request row to point at the chosen notetaker, then runs a second query listing every student currently actively
assigned to that same notetaker for that same course, and returns a bool that is `true` only when **no other
student** shares that notetaker+course pairing (i.e., this was the first/only assignment). The calling page reads
that bool and sends the "you've been selected" email to the notetaker *only when it is true* — so the moment a
second student picks a notetaker who is already assigned to someone else for the same course, the UPDATE still
succeeds, but the notetaker is never emailed about that second (or any later) student. **Concrete failure
scenario:** a notetaker who agreed to take notes for one student in a course is quietly also assigned to a second
student in the same course with zero notification — they would only find out by checking their own course list
in the portal, if they think to. **VERIFIED** — traced end to end from the DAO's return-value semantics through
to the exact UI call site that branches on it.

**M13-N3. `NotetakingManager.CreateNotetakerAccount` throws an unhandled `NullReferenceException` for the two
input-validation cases it was clearly written to handle gracefully.**
File: `Common.Core/TechnoPro/Common/Core/Notetaking/NotetakingManager.cs` → `NotetakingManager.CreateNotetakerAccount`.
The method builds a `text` variable naming the problem ("Null provider", "Null Provider.Person", "Missing first
name", "Missing last name") through a chain of `if`/`else` checks, intending to log-and-return-0 instead of
throwing (matching the module doc's Business rule 6, "rejects and logs ... without throwing"). But after that
chain, a **separate, unconditional** statement — `Provider.UserName.Length < 1 && Provider.Person.Student_no.Length < 1`
— runs regardless of which branch was taken above, with no guard checking whether `text` is already non-null and
no early return. **Concrete failure scenario:** if `Provider` is `null`, or `Provider.Person` is `null`, this line
dereferences a null reference before the method ever reaches its own logging code, and a `NullReferenceException`
propagates out of `CreateNotetakerAccount` instead of the documented graceful "logged and return 0" behavior. Since
`CreateNotetakerAccount` backs a WCF-exposed operation (`INotetaking.CreateNotetakerAccount`), this is reachable
by any caller that sends a payload missing the `Person` element, not just the one web wizard this decompile
contains. **VERIFIED** for the code defect itself (the control flow is unambiguous); whether it is actually hit
in production depends on whether every real caller always constructs a non-null `Provider`/`Provider.Person`,
which was not independently confirmed for every possible caller.

**M13-N4. `CreateOrRetrieveSpAppIdForCourses` uses `@@identity` instead of `SCOPE_IDENTITY()`, and hardcodes
`whoentered=1` for every application it creates — regardless of who the actual notetaker or acting user is.**
File: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.CreateOrRetrieveSpAppIdForCourses`.
The insert into `serviceproviderapplications` supplies only `@spid`/`@sptype` as parameters; the `whoentered`
column is written as the literal integer `1` directly in the SQL text, not from `OpContext.WhoAmI` or any
parameter — so every notetaker's course-interest application is permanently attributed to person id 1, never the
real actor. The new row's id is then read back via `@@identity`, the same "last identity inserted in this
session, not necessarily this statement" anti-pattern already flagged for `UnivDataAccessDAO` in the governing
worked example — if `serviceproviderapplications` or a trigger on it ever gains a secondary identity-bearing
insert, this could silently return the wrong id. **Concrete failure scenario:** the `whoentered` column on every
`serviceproviderapplications` row is useless for audit purposes (it always says "1"), and the id-return path is
one schema change away from silently returning the wrong row's id. **VERIFIED** — read directly; this is the one
call site inside `AddPotentialCoursesForNotetaker` (CW-M13-003's confirmed-live "register interest in additional
courses" flow), so it executes on every real course-registration event for every notetaker.

**M13-N5. `RegisterNotetakerInCourse` is unreachable dead code with multiple independent defects — a
previously-undocumented second "register for a course" method inside the otherwise-live Notetaking model.**
File: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.RegisterNotetakerInCourse`
(wrapped unchanged by `NotetakingManager.RegisterNotetakerInCourse`). This is a *different* method from the one
the module doc documents for CW-M13-003 (`CreateOrRetrieveSpAppIdForCourses`/`AddServiceProviderApplicationCourse`)
and was not mentioned anywhere in the module file. Reading it directly: the "not already registered" branch's
raw SQL text contains a literal `TODO!!!` token left in place (not a comment — a bare statement that is not
valid T-SQL and would error if reached), an extra unmatched closing parenthesis after one of its sub-selects, and
a reference to a singular `ServiceProviderApplicationCourse` table name where the rest of the file consistently
uses the plural `ServiceProviderApplicationCourses`. Independently of all of that, the SQL text in both branches
references `@serviceproviderid` and `@pid` parameters that the method never actually binds (only `@spid`,
`@lucid`, `@whoami`, and `@isexempt` are supplied) — so even syntactically-valid-looking parts would fail with a
"must declare the scalar variable" error. Finally, both branches end by calling `this.LoadCourseRegistration(...)`,
which is a separate, unconditional `throw new NotImplementedException()` at both the DAO layer and the manager
layer above it — so the method cannot complete successfully through *either* branch even disregarding the SQL
defects. A repository-wide search confirms `RegisterNotetakerInCourse`/`LoadCourseRegistration` have **zero
callers anywhere** outside their own manager/DAO/contract declarations — no UI, no other manager. **VERIFIED**
that the method is broken in multiple independent ways and VERIFIED (via `Grep`) that it is currently unreached,
so this is a dormant defect inside an otherwise-live model, not one biting real users today.

**M13-N6. `CancelNotetakerAssignment` writes to `serviceproviderrequestshistory` directly — resolving the
module's own open question about that table, and doing so with no transaction around a three-statement
archive-then-clear sequence.**
File: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.CancelNotetakerAssignment`
(backs `INotetaking.CancelNotetakerAssignment`, CW-M13-012). The method copies the student's current active
`serviceproviderrequests` row into a temp table, inserts that temp table's contents into
`serviceproviderrequestshistory`, then clears the assignment fields on the live row, then does a final joined
`SELECT` for the return value — all as one multi-statement batch with no `BeginDbTransaction`/`CommitDbTransaction`
wrapping it, unlike the sibling `MakeLoan`/`MakeReservation` writes found in M14 (see M14-N1) which *do* use an
explicit transaction for their own multi-row inserts. **Concrete failure scenario:** if the batch is interrupted
between the history-archive insert and the live-row update (a connection drop, a constraint violation specific to
one statement), the two tables could end up inconsistent — e.g., a history row archived for an assignment that
was never actually cleared on the live table, or vice versa. This is the same risk shape as M14's missing-overlap-check
finding, just for a different operation (archive+clear vs. loan-row creation). Separately, this resolves Part 1
item 8: the module doc said no C# reference to `serviceproviderrequestshistory` was found and asked whether a DB
trigger populates it — it does not; this method does, directly. **VERIFIED** that the method writes to this
table (read directly); **UNVERIFIED** whether the missing transaction has ever actually caused an inconsistency,
since that requires a failure landing in the narrow window between statements, and the table's 0 live rows mean
this path may never have executed in production at all.

**M13-N7. `AssignNotetaker`'s overwrite of an existing assignment is not archived, unlike the cancel path.**
File: same as M13-N2. The `UPDATE serviceproviderrequests SET serviceproviderid=@spid, ...` in `AssignNotetaker`
unconditionally overwrites whatever `ServiceProviderId` (if any) was previously on that row, with no prior insert
into `serviceproviderrequestshistory` — only `CancelNotetakerAssignment` does that. **Concrete failure scenario:**
if a student is reassigned from one notetaker to another (rather than cancelled outright), the prior assignment
leaves no trace in the one history table this model has. **VERIFIED**, minor severity.

**M13-N8. `NotetakingDAO.CreateNotetakerAccount` logs the normal "this person already registered" outcome as an
error, identically to a genuine failure.**
File: `Common.DAO.Impl/Common/DAO/Impl/Notetaking/NotetakingDAO.cs` → `NotetakingDAO.CreateNotetakerAccount`. The
insert's own `IF NOT EXISTS(...) ... ELSE SET @serviceproviderid=0` design deliberately returns `0` as a normal,
expected outcome when a notetaker with that username/student number already exists — but the C# wrapper treats
*any* non-positive return value as "unable to create" and logs it via `CWLogger.Logger.Error`, with no way to
distinguish "already registered" (expected) from an actual insert failure. **Concrete failure scenario:** the
error log fills with "UnableToCreateNotetakerAccount" entries for routine duplicate signups, obscuring genuine
failures in the same log. **VERIFIED**, minor/observability-only.

### M14 — Alternative format and inventory

**M14-N1. `MakeLoan`/`MakeReservation` are transactionally safe for the rows they write, but have no overlap or
double-booking check at all — refining, not just repeating, the module doc's finding.**
Files: `Common.DAO.Impl/Common/DAO/Impl/Inventory/InventoryLoanDAO.cs` → `InventoryLoanDAO.MakeLoan`;
`Common.DAO.Impl/Common/DAO/Impl/Inventory/InventoryReservationDAO.cs` → `InventoryReservationDAO.MakeReservation`.
Reading both directly: each opens an explicit `DbTransaction` and inserts the group row (`InventoryV2_LoanGroup`/
`InventoryV2_ReservationGroup`) plus one row per product (`InventoryV2_ActiveLoan`/`InventoryV2_Reservation`)
inside that transaction, rolling back if any per-product insert fails to return an id — so the *module doc's*
framing of these as "bare inserts" undersells what's actually there: the multi-row write itself is atomic. What
is genuinely missing, in both methods, is any query checking whether the product already has an active loan or an
overlapping reservation *before* inserting — no `WHERE NOT EXISTS` guard, no unique constraint on
`(ProductUniqueID)` in `InventoryV2_ActiveLoan`, nothing. **Concrete failure scenario:** two concurrent `MakeLoan`
calls for the same product (or a `MakeLoan` racing a `MakeReservation` for an overlapping window) can both commit
successfully, leaving the same physical item simultaneously "loaned" in two different active-loan rows, or loaned
and reserved for the same dates — a real check-then-act race, not a missing-transaction bug. Any caller must
remember to call `GetProductAvailability` first and interpret it correctly, with no backstop if it doesn't.
**VERIFIED** — read both methods directly; the transaction exists, the overlap check does not.

**M14-N2. `MakeLoan`'s post-commit audit-snapshot loop silently skips a product with no log if its record can't
be re-read, and runs with no transaction of its own.**
File: `Common.DAO.Impl/Common/DAO/Impl/Inventory/InventoryLoanDAO.cs` → `InventoryLoanDAO.MakeLoan` (the loop
after `CommitDbTransaction`); also `Common.Core/TechnoPro/Common/Core/Inventory/InventoryLoanManager.cs` →
`InventoryLoanManager.MakeLoan`. After the loan rows are committed, the DAO loops over the just-loaned product
ids, calls `InventoryProductDAO.GetProductById` for each, and — only `if (productById != null)` — builds and
inserts an `InventoryProductSnapshot` row (`Reason=Product_Loaned`). If `GetProductById` returns `null` for any
reason, that product's loan silently gets **no** audit snapshot, with no error, warning, or log line of any kind.
The manager layer then separately re-queries `GetProductSnapshotByLoanGroup` per product to build the
case-management point-of-contact entry — so a missing snapshot for one product also means that product's loan
event never shows up in the student's/staff's contact history, again with no error surfaced anywhere.
**Concrete failure scenario:** a transient read failure or any edge case causing `GetProductById` to momentarily
miss a product that was just loaned leaves that one loan with a permanently incomplete audit trail and no
point-of-contact record, while the loan itself (already committed in a separate, earlier transaction) is
otherwise completely normal and the staff user sees no error at all. **UNVERIFIED** as to real-world frequency —
the triggering condition (a product lookup failing immediately after a successful insert referencing that exact
id) should be rare — but the code-level gap itself is confirmed by direct reading.

**M14-N3. Inventory's point-of-contact creation uses the same unawaited, unobserved `Task.Run` fire-and-forget
pattern already flagged as a risk elsewhere in the project (M04), newly confirmed here for M14.**
File: `Common.Core/TechnoPro/Common/Core/Inventory/InventoryLoanManager.cs` →
`InventoryLoanManager.MakeLoan`/`ReturnLoan`. Both methods wrap the actual `PointOfContactManager.CreatePointOfContact`
call in `Task.Run(delegate { ... })` with no `await`, no `.ContinueWith`, and no try/catch inside the delegate.
**Concrete failure scenario:** if `CreatePointOfContact` throws for any reason (a DB blip, a mapping failure in
`ToPointOfContact()`), the exception is simply lost — the loan/return itself has already fully succeeded and
committed, but there is no log, no retry, and no way for staff to know the contact-history entry never got
created. This exact pattern (and exact risk) is already documented for M04's accommodation-request audit log in
`improvement-opportunities.md` §6-M04 ("every request audit-log write is a detached, unawaited `Task.Run`"), but
had not been identified for M14's Inventory loan/return path before this pass. **VERIFIED** — the code pattern is
unambiguous.

**M14-N4. `GoogleBookSearchProvider`'s constructor silently discards its `OpContext` parameter via a
self-assignment typo.**
File: `Common.Core.GoogleBooks/GoogleBookSearchProvider.cs` → `GoogleBookSearchProvider(OperationContext opContext)`.
The constructor body is `this.OpContext = this.OpContext;` — assigning the property to itself rather than
`this.OpContext = opContext;`. The constructor parameter is never actually stored anywhere; every instance's
`OpContext` property is left at its default (`null`) regardless of what the caller (`BookSearchProviderFactory.GetBookSearchProvider`,
itself called from `BookSearchManager`) passes in. Checked against every method in the class
(`SearchForVolumes`/`GetVolumeByISBN`/`GetVolumeById` and their `Async` twins): none of them actually reads
`this.OpContext` for anything — they only build a Google Books API URL string and call a `GetObjectFromWeb<T>()`
extension method, so **this bug currently has no observed behavioral effect**. It is exactly the kind of defect
that would resurface silently the moment anyone adds tenant-aware or request-scoped behavior to this class (e.g.,
per-tenant API keys, request logging keyed by `OpContext.WhoAmI`), since `OpContext` would then always read
`null`. Confirmed as isolated to this one class: the structurally-sibling `SchoolBookSearchProvider`'s
constructor (`Common.Core/TechnoPro/Common/Core/AlternativeFormat/BookSearch/SchoolBookSearchProvider.cs`)
correctly assigns `this.OpContext = opContext;` and goes on to actually use it
(`OpContext.WhoAmI`) to resolve its own settings — this is not a copy-paste pattern repeated across both
providers, just a one-off typo in the Google provider. **VERIFIED.**
*Minor secondary observation, same file:* `SchoolBookSearchProvider.SearchForVolumes` guards against an
unconfigured report id (`BooksProviderReportId == 0`) before calling the Reports engine, but
`GetVolumeByISBN`/`GetVolumeById` do not — they would call `ExecuteReport2(0, ...)` directly. This likely degrades
gracefully through the same "report not found" failure path the methods already handle (`ReportStatus.LastStatusStep
!= CompletedSuccessfully` → logged and `null` returned), so it is **UNVERIFIED**/low-severity, noted only for
completeness.

**M14-N5. Confirms, with exact C# citations, that the catalog-search `TOP(100)` truncation is invisible at every
layer of the call chain above the stored procedure.**
File: `Common.DAO.Impl/Common/DAO/Impl/AlternativeFormat/MediaContentDAO.cs` →
`MediaContentDAO.GetMediaContentMatchingUsingEquivalentCoursesAlt`/`GetMediaContentMatchingUsingUserDefinedEquivalentCoursesAlt`
(and their `Async` twins). All four methods call one of `sp_AlternateFormat_SearchMediaContent`/
`...UsingEquivalentCoursesAlt`/`...UsingEquivalentCoursesAlt_UserDefined` and then simply loop
`while (dataReader.Read())`/`while (await reader.ReadAsync())` with no row-count check, no "were results
truncated" flag, and no paging parameters sent to the procedure. This directly confirms the module doc's existing
`TOP(100)`-truncation finding is not mitigated anywhere in the C# — a caller has no way to tell a complete result
set from a truncated one. **VERIFIED**, supporting/refining an existing baseline finding rather than introducing
a new one.

### M15 — Veterans

**M15-N1. `VeteranClientManager.CounselorResult`/`AdministratorResult` use a true substring-anywhere match, not
a prefix match as the module doc states — confirming the task's exact "not approved contains approved" scenario.**
File: `Common.ClientManager.Core/ClientManager/Core/Veteran/VeteranClientManager.cs` →
`VeteranClientManager.CounselorResult` and `VeteranClientManager.AdministratorResult`. Both methods resolve
"approved?" with the identical test: `dynamicDataDTO.Value.ToString().IndexOf("approved", StringComparison.OrdinalIgnoreCase) >= 0`.
`IndexOf` returns a non-negative index if the substring occurs **anywhere** in the string, not only at the start —
so this is not the "prefix" match the module doc's Business rule 6 describes; it is strictly more permissive and
more bug-prone than a prefix check would be. **Concrete failure scenario:** if a staff member configures (or
later renames) a status drop-list option to anything containing the literal substring "approved" — e.g. "Not
Approved", "Previously Approved, Now Under Review", "Disapproved" — both `CounselorResult` and `AdministratorResult`
report the student as **approved**, even though the option's plain-language meaning is the opposite or something
else entirely. Since the status options themselves are plain admin-configurable lookup-list rows with no
constraint on their wording, nothing in the system prevents this phrasing from ever being chosen, and nothing
would flag the mismatch when it happens. **VERIFIED** — read directly; this is the exact scenario this pass was
asked to check for, confirmed in both of the two places this logic is duplicated.

**M15-N2. The sibling status-check used for "change in benefit" requests uses a safer match (`StartsWith`) but
has a different bug: any non-blank, non-"approved" status collapses to "Denied", with no reachable "Pending"
state from real text.**
File: `Common.DAO.Impl/Common/DAO/Impl/Veteran/VeteranDAO.cs` → `VeteranDAO.GetStatus` (private, called from
`VeteranDAO.LoadBenefitRequests`, which backs `IVeteran.LoadChangeInBenefitRequests` / CW-M15-011 — the one real
WCF round trip in this whole module). This method resolves the *change-in-benefit* status drop-list value — a
separate control from `CounselorResult`/`AdministratorResult`'s — via
`text.StartsWith("approved", StringComparison.OrdinalIgnoreCase) ? Approved : Denied`, only after first checking
whether the text is blank (→ `Unspecified`, displayed as "Pending"). This correctly rejects "Not Approved" (it
doesn't *start with* "approved"), unlike M15-N1's bug — but it means the **only** way a change-in-benefit request
can ever show as "Pending" is if the underlying dynamic-data value is completely empty. Any real, non-blank status
text a staff member chooses that isn't literally "approved..." — e.g. "Pending", "In Review", "Awaiting
Decision" — is read as **Denied**, even though `eVeteranRequestStatus` has a dedicated `Unspecified`/"Pending"
value that this code path can never actually produce from configured text. **Concrete failure scenario:** a
student whose change-in-benefit request is still genuinely under review, with a staff-set status of "In Review" or
similar, would see it listed as "Denied" in `CtrlVetChangeInRequestSummary`. **VERIFIED** — read directly;
confirmed this is a distinct control/code path from M15-N1, not the same bug restated.

### M16 — Forms, surveys and workflows

**M16-N1. The anonymous-facing Online Form/Survey submission INSERT is fully parameterized — no SQL-injection
vulnerability found, correcting the implied risk in how this area is usually described.**
Files: `ClockWorkWeb/TechnoPro/ClockWorkWeb/user/Forms/Form.cs` → `Form.btn_submit_Click`;
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/survey/survey.cs` → `survey.btn_submit_Click` (structurally identical).
Both build their `INSERT INTO people_onlineForm(...)`/`INSERT INTO people_survey(...)` statements entirely from
`DbParameter` objects (`@pid`, `@onlineFormid`/`@surveyid`, `@captchaenabled`, `@isdeleted`), with no string
concatenation of caller-supplied values into the SQL text anywhere in either method, and both correctly read the
new row's id back via `SCOPE_IDENTITY()` rather than `@@identity`. Having been specifically asked to "read it
directly for injection risk" as the highest-value target in this group: **there is no classical SQL-injection
defect here.** The "raw SQL" framing in the module doc is accurate about *architecture* (this bypasses
`OnlineFormManager`/`SurveyManager` entirely) but should not be read as implying an injection vulnerability — it
does not have one. **VERIFIED** (non-finding/correction).

**M16-N2. The "can only be filled in once" rule is enforced only at page-load time and never re-checked at
submission time — a real, concrete bypass, duplicated in both Online Forms and Surveys.**
Files: same two as M16-N1, specifically `Form.Page_Init` vs. `Form.btn_submit_Click`, and `survey.Page_Init` vs.
`survey.btn_submit_Click`. In both pages, `Page_Init` (which runs on every page *load*, i.e. every `GET`) checks
`onlineFormDTO.RequiresLogin && onlineFormDTO.CanOnlyBeFilledInOnce`, and if so, queries for an existing,
non-deleted submission for that student+form and redirects away if one exists. **`btn_submit_Click` (the actual
submission handler, run on `POST`) never performs this check again** — a repository-wide read of both methods
shows `CanOnlyBeFilledInOnce` is referenced exactly once per file, only inside `Page_Init`. **Concrete failure
scenario:** a student opens a "once only" form, and before (or instead of) submitting through that exact page
load, submits again — via a second browser tab opened before the first submission, a stale cached page reloaded
and resubmitted, or simply a slow connection where the student navigates back and forward — and the second
submission goes through cleanly, because nothing at `btn_submit_Click` time re-verifies the one-time constraint.
This produces two (or more) `people_onlineForm`/`people_survey` rows for a form explicitly configured to allow
only one, silently violating a rule the staff who configured `CanOnlyBeFilledInOnce=true` were explicitly relying
on. **VERIFIED** — confirmed absent in both `btn_submit_Click` methods by direct reading.

**M16-N3. The submission header row and its field-value data are written as two separate, non-transactional
operations — a failure in the second step leaves an orphaned, field-incomplete submission with no notification
sent.**
Files: same two as M16-N1. In both `btn_submit_Click` methods, the sequence is: (1) run the parameterized header
`INSERT` and capture the new id via an output parameter; (2) call
`DynamicScreenLayout.SaveOnlineFormDynamicData`/`SaveSurveyDynamicData` to persist the actual field answers, keyed
by that new id; (3) conditionally send confirmation email(s); (4) redirect to a thank-you page. Steps 1 and 2 are
two independent calls against the database with no transaction spanning both, and no compensating cleanup (no
delete of the header row) if step 2 throws. **Concrete failure scenario:** if saving any one field's dynamic data
fails partway through step 2 (a validation exception, a transient DB error on one of potentially many field
writes), the header row from step 1 has already been committed and is now sitting in the staff triage queue as a
real, visible submission — but with partial or zero field data attached — while the student, who never reaches
the thank-you redirect, has no way to know whether their submission "worked." This is the same missing-transaction
shape flagged elsewhere in this project for multi-step writes (e.g. M07's workshop booking), newly confirmed for
this specific, anonymous-reachable code path. **VERIFIED** — the two calls are unambiguously separate and
unguarded in both methods.

**M16-N4. Definitively resolves the module's own open question: every DAO method that queries the second
`per*data` table family already uses the live, "2"-suffixed table names — none would throw today.**
File: `Common.DAO.Impl/Common/DAO/Impl/DynamicForms/DynamicFieldDAO.cs` → `DynamicFieldDAO.IsListItemSavedSomewhere`.
This is the one method in the file that queries the `per*data`-family tables the module doc flagged as uncertain.
Read directly, its SQL text checks `perstudentdata2`, `perappdata2`, `accommodationdata`, `perinstructordata2`,
`perinventorydata2`, `perinvigilatordata2`, `pjadata2`, and `pmdata2` — **every one already carries the "2" suffix
that the Phase 4 live-schema export confirmed actually exists.** To settle this beyond one method, a
repository-wide search for every *bare* (non-"2") form of the five previously-uncertain names —
`perinstructordata`, `perinventorydata`, `perinvigilatordata`, `pjadata`, `pjcdata` — returns **zero matches
anywhere in the entire decompiled C# codebase**, not even as a substring inside another identifier. The two names
the module doc already confirmed exist live in bare form (`perappdata`, `perstudentdata`) do still appear bare in
a handful of unrelated files (`ClockWorkWebAPIWeb/Club.cs`, `Common.DAO.Impl/Common/DAO/Impl/People/PeopleDAO.cs`
and `QueryStoragePeople.cs`, two legacy `ReportFunction.cs` files) — consistent with those two, and only those
two, genuinely having a live bare-named object to query. **Conclusion: this is a fully resolved non-issue.** No
DAO method anywhere references a bare, non-existent `per*data` table name; the module's residual uncertainty
("is the Phase 1-3 read missing a trailing digit, or does the C# genuinely target a missing object") is answered
in favor of the former — the C# was always correct, and no latent bug exists here. **VERIFIED**, definitively (one
direct method read plus an exhaustive whole-codebase negative-match grep).
