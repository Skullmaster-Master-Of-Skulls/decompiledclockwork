# M13: Service providers (notetakers, tutors, interpreters)

Status: done | Sources: `Common.Public/TechnoPro/Common/Public/Entities/{ServiceProvider,ServiceProvidersOriginal,Notetaking,Tutoring}` (all ~61 files read),
`Common.ICore/ICore/{ServiceProviders,ServiceProvidersOriginal,Notetaking,Tutoring,Legacy/ILegacyServiceProviderManager}`,
`Common.Core/TechnoPro/Common/Core/{ServiceProvider,ServiceProvidersOriginal,Notetaking,Tutoring,Legacy/LegacyServiceProviderManager}` (all manager classes read in full),
`Common.DAO`/`Common.DAO.Impl` equivalents (DAO interfaces + impl + QueryStorage SQL text read for all four domains),
`ClockWorkServer.Contracts/.../{IServiceProvider*,IServiceRequest,ILegacyServiceProvider,INotetaking,INotetakerNotes,ITutor,IStudentTutee}` (all contracts read),
`ClockWorkServer.Common.Services.Impl` (service-manager wrapper classes, existence-checked),
`Common.ClientManager.Core/ClientManager/Core/{ServiceProvider,ServiceProviderOriginal,Notetaking,Tutoring,Legacy}` (existence + caller search),
`Common.UI.ClientManager.Web.Core(.Impl.Local)/{Notetaking,Tutoring}` (read in full; confirmed **no** web-tier "Local" layer exists for ServiceProvider/ServiceProvidersOriginal),
`ClockWorkWeb/TechnoPro/ClockWorkWeb/user/{NotetakingNotetakers,NotetakingStudents,TutoringStudents,TutoringTutors,appt/TutorSchedule_*}` and `ctrls/Tutoring/**` (all 70 files enumerated; 5 key pages read in full: `NotetakerApp.aspx.cs`, `NotetakerAppNew.aspx.cs`, `ChooseNotetaker.aspx.cs`, `AdminTest.aspx.cs`, plus targeted greps of the rest for client-manager usage),
`Common.UI.Web.Notetaking` (all 9 control classes read — confirmed dead scaffold), `Common.UI.Web.Interpreters` (confirmed empty stub),
`ClockWorkAPI/ServiceProviders/**` (all 15 files enumerated, 5 read), `ClockWorkController/ServiceProvider.cs`, `ClockWorkWebAPI/ClockWorkAPIReplacement/ServiceProvider.cs` (existence-confirmed, not fully read),
`Common.Public/.../Entities/Settings` and `UserSettingsPermissions` (grepped for `NOTETAKINGB_`/`TUTORING_`/`SETTING_ServiceProviders_` keys).
Cross-referenced (not re-read in depth): M01 (`People`/`Group`/`MergeDuplicateStudent`), M03 (`ConfidentialityAgreement`), M04 (`StudentCourseAccommodationRequest`), M05 (shared appointment-booking engine), M16 (`DynamicForms`/`DynamicData`), M18 (`Report` ids referenced by Notetaking settings), M19 (`DataSync`), M21 (`MarkedForDeletion`), M23 (`Invoicing`).
Coverage: every `[ServiceContract]` operation on the 10 contracts above traced to its manager method and (where one exists) its UI caller; all 7 enums the plan asked for read in full, plus 4 bonus enums from a previously-unknown fifth model.

**Phase 4 addendum**: folded in confirmed evidence from a read-only export of the *live* production database
(`FeatureMap/data-model/db-export/`) — live schema (`01-tables-and-columns.csv`, `02-*-keys.csv`,
`03-indexes.csv`), the complete live object list (`04-all-procedures-views-functions.csv`), stored
procedure/view/function bodies (`05-object-definitions*.json`), and row-count/last-modified usage signals
(`06-row-counts.csv`, `07-last-modified-dates.csv`), cross-checked where useful against the C# source already
read above. This did not require re-deriving anything from scratch; it confirmed, corrected, or sharpened
several findings below, each marked `[CODE: <object>]`.

## Purpose

This module covers three distinct ways Clockwork connects a student to someone who delivers an accommodation
or support service outside the regular staff/case-management flow: **notetaking** (a peer who shares lecture
notes with a student who can't take their own), **tutoring** (academic peer tutoring, including appointment
booking), and a generic **service provider** abstraction that was evidently meant to cover a wider range of
outside providers — interpreters, captioners, coaches, "teamers" — but was only ever fully built out for
notetaking. `[CODE]`/`[INFERRED]`

The most important finding of this module is architectural, not functional: there is not one "service
provider" system but **five** overlapping representations of the same real-world concept, built across what
looks like three successive rewrite attempts, plus two ad hoc raw-SQL helper classes that bypass all of
them. Only two of the five are genuinely exercised by a live UI today — and one of those two (**Notetaking**)
is itself a thin, purpose-built wrapper around the physical tables of the *oldest still-present* generic
model (`ServiceProvidersOriginal`), not around the newer model that was apparently meant to replace it. See
"Key open question" below for the full trace. `[CODE]`

## Actors and roles

- **Student (notetakee)** — requests/receives lecture notes for a course where they can't take their own
  notes; identified by the normal `PersonBase`/`PersonId` used everywhere else in Clockwork. `[CODE]`
- **Notetaker** — a *separate* identity, not a `PersonId`-based account: a row in the legacy `serviceproviders`
  table (`NotetakerBase.ServiceProviderId`), created through its own signup flow, logged in via its own
  resolved identity field (`ClockWorkIdentity`'s notetaker id, distinct from `PersonId`/`InstructorId`/
  `AlternateContactId` seen in other modules). Usually (not always, per settings) a fellow student in the
  same course, recruited as a volunteer or paid peer notetaker. `[CODE]`
- **Student (tutee)** — searches for and books appointments with a tutor; uses the ordinary `PersonId`.
  `[CODE]`
- **Tutor** — unlike a notetaker, a tutor *is* an ordinary Clockwork person record, distinguished only by
  `CoreGroup = eCoreGroup.Tutors` and membership in group id 5 ("Tutors"). A tutor can be an existing student
  (added to the group) or a brand-new person created purely to be a tutor. `[CODE]`
- **Accessibility-office staff** — implicitly the recipient of signup/can't-find-tutor notification emails;
  no dedicated staff-facing approval or roster-management screen was found anywhere in this module's source
  (see Open questions — this is the same "no UI caller found for the staff side" pattern flagged in M03/M04/
  M06/M07). `[CODE]`/`[NEEDS-HUMAN]`
- **System/job** — no scheduled job specific to this module's live features was found; the one
  deletion-cleanup operation that exists (`DeleteAllNotesMarkedForDeletionTodayOrEarlier`) is exposed only as
  a callable WCF operation, with no confirmed scheduler wiring found in this pass (cross-ref M20). `[CODE]`/
  `[NEEDS-HUMAN]`

## Key open question from Phase 1, resolved: is `ServiceProvider(s)Original` dead or live?

**Conclusion: neither fully dead nor fully live — partially live, and alive for a reason the plan's framing
didn't anticipate.** Five distinct C#/SQL representations of "service provider" exist in this decompile:

1. **`ClockWorkAPI.ServiceProviders.*`** (15 files, WinForms-era) — the oldest layer found: plain classes with
   inline hand-written ADO.NET SQL directly against `serviceproviders`/`serviceproviderrequests`
   (`ServiceProviderRequest.cs` builds a large hand-written join across `serviceproviderrequests`, `people`,
   `lucourses`, `lucoursedata`). Carries the richest type enum found anywhere (`eServiceProviderType`, see
   below) and its own matching/payment/entry-method enums. **No caller found anywhere in this decompile** —
   no WinForms `Form` references it, no web page references it. `[CODE]`
2. **`TechnoPro.Common.Public.Entities.ServiceProvidersOriginal`** (22 entity files) + matching `Common.ICore`/
   `Common.Core`/`Common.DAO(.Impl)` layers + **3** WCF contracts (`IServiceProviderOriginalProvider`,
   `IServiceProviderOriginalMatching`, `IServiceProviderOriginalApplicationCourse`) — a proper layered rewrite
   of #1 using the same physical tables (`serviceproviders`, `serviceproviderrequests`,
   `serviceproviderapplications`, `serviceproviderapplicationcourses`). **This is the one that turned out to
   be partially live**, see next section. `[CODE]`
3. **`TechnoPro.Common.Public.Entities.ServiceProvider`** (the "SP"-prefixed current model, 18 entity files) +
   matching `Common.ICore`/`Common.Core`/`Common.DAO(.Impl)` layers + **6** WCF contracts (`IServiceProvider`,
   `IServiceProviderApplication`, `IServiceProviderCourseRegistration`, `IServiceProviderMatching`,
   `IServiceProviderType`, `IServiceRequest`) over a brand-new, entirely separate set of tables
   (`spprovider`, `spapplication`, `sprequest`, `sprequestcourse`, `sprequestevent`, `spprovidertype`,
   `sprateofpaytype`, and three more lookup tables). This is the newest, most "modern-looking" layer — and
   the most thoroughly dead. `[CODE]`
4. **`ClockWorkController.ServiceProvider`** (295-line static ADO helper, web-side) — confirmed **actually
   called** by live Notetaking UI (`ChooseNotetaker.aspx`'s `SendEmailToNotetaker` calls
   `ServiceProvider.LoadServiceProvider(spid)`, which runs `SELECT ... FROM serviceproviders sp WHERE
   sp.serviceproviderid=@spid`). `[CODE]`
5. **`ClockWorkWebAPI.ClockWorkAPIReplacement.ServiceProvider`** (299 lines) — a parallel, apparently
   in-progress rewrite of #4 inside the already-known "`ClockWorkAPIReplacement`" subtree (see
   `00-assembly-map.md` §2.1). Not confirmed called from anywhere in this pass. `[CODE]`/`[NEEDS-HUMAN]`

**Evidence that #2 (`ServiceProvidersOriginal`) is genuinely, if narrowly, live:**
`ClockWorkWeb/user/NotetakingNotetakers/NotetakerApp.aspx.cs` (the notetaker's "my courses" page) calls `new
ServiceProviderOriginalProviderClientManager().LoadProviderBaseById(pid)` to check
`NOTETAKINGB_NotetakerOnlyAllowAccessIfRegistrationIsComplete` before showing the page. Tracing the manager
(`ServiceProviderOriginalProviderManager`) shows `LoadProviderBaseById`/`LoadProviderBaseByStudentNumber`/
`LoadProviderBaseByUsername`/`LoadProviderById`/`LoadProviderByStudentNumber`/`LoadProviderByUsername` are all
genuinely implemented (not stubbed) and delegate to real SQL. **But every write operation on that same
manager — `CreateProvider`, `UpdateProvider`, `DeleteProvider`, plus all of
`LoadProvidersByProviderTypeAndDate` and `LoadAppointmentsByProviderAndType` — is `throw new
NotImplementedException()`.** The sibling `ServiceProviderOriginalApplicationManager` ("apply to become a
provider") is **100% unimplemented** (every method throws). The sibling
`ServiceProviderOriginalMatchingManager` ("automatically match a provider to a request") has only
`LoadAssignmentsByProviderAndAssignedDate` implemented (a pure read of *already-made* assignments); the
methods that would actually perform matching — `AssignProviderToRequest`, `AssignPrivateProviderToRequest`,
`CancelProvider`, all four `FindPotentialMatchings*` overloads, both `FindRequestsWithAtLeastOnePotentialMatchings`
overloads — **all throw `NotImplementedException`.** The third WCF-exposed operation,
`ServiceProviderOriginalApplicationCourseManager.GetProviderCourses`, is implemented but no caller for it was
found anywhere in this pass. `[CODE]`

**Evidence that #3 (current `ServiceProvider`/SP-model) is essentially dead on arrival:** `ServiceProviderManager`
(every method), `ServiceProviderApplicationManager` (every method) and `ServiceProviderMatchingManager`
(which has *no methods at all* beyond its constructor — matching its WCF contract `IServiceProviderMatching`,
which declares **zero operations**) are entirely `NotImplementedException` stubs. Only `ServiceRequestManager`
has real, working implementations (backed by real SQL against `sprequest`/`sprequestcourse`/`sprequestevent`
and by two real stored procedures, `SPRequestsWithoutSubItems`/`SPRequestWithSubItems`) — but **no UI
caller, web or WinForms, was found anywhere in this decompile** for any `SPProvider`/`SPRequest`/`SPApplication`
entity, DTO, client manager, or WCF operation. The only place `SPProvider`/`SPApplication`/
`SPApplicationAvailabilityType` types are used by anything with a confirmed live UI caller is as plain
**parameter/DTO shapes** passed into `INotetaking.CreateNotetakerAccount` — i.e. Notetaking reuses the
*current* model's entity classes as data carriers while writing to the *legacy* model's physical tables,
without ever going through the current model's own service layer. `[CODE]`

**Phase 4 DB export confirms #3's physical schema was never provisioned at all, settling what C# alone could
only infer.** `spprovider`, `spapplication`, `sprequest`, `sprequestcourse`, `sprequestevent`,
`spprovidertype`, `sprateofpaytype`, and the rest of the SP-prefixed lookup tables **do not exist anywhere in
the live database** — not empty, genuinely absent from the live schema (`01-tables-and-columns.csv`, the
complete live table/column list; also absent from the complete live object list,
`04-all-procedures-views-functions.csv`). `ServiceRequestManager`'s "real, working implementation" was real
working *code* that was never backed by a real table in production — the live system cannot have ever
executed it successfully end to end. Framing throughout this module should read "designed and coded, but
never actually provisioned in production," not "built but unused." `[CODE]`

**The DB export also pins down the one credible "matching" idea anywhere in the generic model — and confirms
it never got further than a candidate-listing query, one layer deeper than C# but still unreachable.** Two
live table-valued functions, `ActiveServiceProvidersByCourse(@startdate,@enddate,@sptype)` and
`AssignedServiceProvidersByCourse(@startdate,@enddate,@sptype)`, plus one live stored procedure,
`sp_ServiceProviders_PotentialByCourseWithAssigned(@pid,@lucid,@sptype)`, are real, coherent SQL against the
***legacy*** tables (`serviceproviderapplications`/`serviceproviderapplicationcourses`/`serviceproviders`/
`serviceproviderrequests`) — not the current SP-model's (absent) tables. All three do the same kind of thing:
list which providers have applied/registered for a course (`ActiveServiceProvidersByCourse`,
`...PotentialByCourseWithAssigned`) versus which are already assigned to one
(`AssignedServiceProvidersByCourse`), and the proc additionally flags a specific student's own existing
assignment and a per-provider assigned-count. **None of the three proposes, scores, or creates a new
assignment** — they are read-only candidate lists, the same kind of thing Notetaking's own raw-SQL "potential
notetaker" queries already do (CW-M13-010/014), just written once, earlier, for the generic model. And even
this limited capability is orphaned at the C# layer: the only SQL-text constant that references the two
functions, `QueryStorageServiceProviderOriginalApplications.QS_PROVIDERS_BY_TYPE_AND_DATE`, exists solely to
back `ServiceProviderOriginalProviderManager.LoadProvidersByProviderTypeAndDate` — and *that* method is a
`NotImplementedException` stub at **both** the manager and DAO layer
(`ServiceProviderOriginalProviderDAO.LoadProvidersByProviderTypeAndDate` also throws), so the one constant
that would run the query is itself dead code with no path to execution. `sp_ServiceProviders_PotentialByCourseWithAssigned`
has **zero references anywhere in the decompiled C#** at all — not even a dead constant.
**Conclusion: this refines the finding, it does not reverse it.** This is *not* a case of "implemented at the
DB level, the UI/C# layer just doesn't call it yet" — every C# bridge found to this SQL is itself unimplemented
or entirely absent, so none of it is reachable from any code in this decompile. What it does show is that the
matching *concept*, at its most basic (list candidates, flag who's already assigned), was carried through to
real, correct, executable SQL at least once for the legacy model — one layer deeper than C#, and still one
missing bridge short of reachable. Whether the undecompiled WinForms desktop client calls
`sp_ServiceProviders_PotentialByCourseWithAssigned` directly is unconfirmed (it is old — 2014 — and plain
enough to be a WinForms-era helper, consistent with `ClockWorkAPI.ServiceProviders.*`'s era); see Open
questions. `[CODE]` `ActiveServiceProvidersByCourse`, `AssignedServiceProvidersByCourse`,
`sp_ServiceProviders_PotentialByCourseWithAssigned`, `QueryStorageServiceProviderOriginalApplications`,
`ServiceProviderOriginalProviderManager.LoadProvidersByProviderTypeAndDate`,
`ServiceProviderOriginalProviderDAO.LoadProvidersByProviderTypeAndDate`

**Bottom line:** this is a fourth, more nuanced pattern beyond the three the plan called out (fully dead like
M03's `ILegacyActionPlan`; fully orphaned like M11's `Department`; both-live-side-by-side like M08's two
booking algorithms). Here, a legacy model (#2) survives only because a specific, narrower feature
(Notetaking) was built as a thin veneer directly on its tables and borrows a few of its read-only WCF
operations — while the model's own generic purpose (a general outside-service-provider roster with
application and automatic-matching workflows) was never actually finished, in either its legacy (#2) or
current (#3) incarnation. **Recommendation for a rebuild: do not carry forward `ServiceProvider`/SP-model
(#3) at all; `ServiceProvidersOriginal` (#2) only matters insofar as its physical tables are Notetaking's real
tables.**

## Also resolved: does `Common.UI.Web.Interpreters` ever get used, and does the data model support interpreters?

**No UI was ever built, but the data model explicitly planned for interpreting (and captioning) as service-provider
types from its earliest generation found in this decompile.** `Common.UI.Web.Interpreters` is confirmed, as
Phase 1 found, a genuinely empty project (only `Common.UI.Web.Interpreters.csproj` + `Properties/AssemblyInfo.cs`,
zero classes), and a repo-wide search of `ClockWorkWeb` for "interpreter" returns nothing. `[CODE]`

But the type model says otherwise:
- The oldest layer's `ClockWorkAPI.ServiceProviders.eServiceProviderType` (a `[Flags]`-style bit enum) is:
  `Unknown`, `Interpreter`, `Teamer`, `Professional_notetaker=4`, `Coach=8`, `Specialized_tutor=16`,
  `Real_time_captioner=32`, `Peer_assistant=64`, `Peer_notetaker=128`, `Peer_tutor=256`, `Custom1=512`,
  `Custom2=1024`, `Custom3=2048`, `Custom4=4096`, `Custom5=8192`. `[CODE]`
- The legacy layer's `eSpecializedServiceProviderType` is: `General`, `Notetaking`, `HearingInterpreter`,
  `Captioning`. `[CODE]`
- The current layer's `eProviderTypeBehaviourCode` keeps only two values: `Unknown`, `Notetaking = 128`
  (note: `128` is the exact same bit value as `Peer_notetaker` in the oldest enum above — the three
  generations share one numbering scheme even though "Interpreter"/"Real_time_captioner" never made it past
  generation one). `[CODE]`

So: **interpreting (and live captioning) were modeled as provider types across two generations of the data
model, but no business-logic manager method, no WCF operation, and no UI screen for creating, matching, or
managing an interpreter-type (or captioner-type, or coach-type) provider was ever found** — every generic
Create/Update/Delete/Match method on every model is either unimplemented or has zero confirmed callers (see
above). Tutoring did get built, but as a structurally unrelated feature (core `People`/`Group` membership,
not this provider-type enum at all — "Specialized_tutor"/"Peer_tutor" bit values are themselves unused by the
live Tutoring feature). **Only the notetaking type was ever carried all the way through to a working,
UI-reachable feature.** `[CODE]`/`[INFERRED]` (that this means UVic does not currently offer interpreting
through Clockwork — confirm with staff: `[NEEDS-HUMAN]`).

## Notetaking's module placement (M13 vs. M04) — partially confirmed, partially a correction

Phase 1 defaulted `Notetaking` to M13. Having traced it, **both passes were half right**: the actual
notetaker-roster mechanics (identity, application, course registration, matching, assignment, lecture-note
upload/download) are a self-contained provider-roster system, correctly grouped here with `ServiceProvider`/
`Tutoring`. But a student's *eligibility* to even see/request/choose a notetaker for a specific course is
computed almost entirely from **M04** data: `NotetakeeCourseRegistrationStudentCourseInfo` carries
`SelfRegistrationRequestId`, `SelfRegistrationRequestStatus` (typed as M04's own
`eStudentCourseAccommodationRequestStatus`), and `IsSelfRegRequestApproved`; the derived
`NotetakeeCourseRegistrationStudentCourseStatus` flags (`RequiresApprovedSelfRegistrationRequest`,
`RequiresLoaGeneration`, `AllowedToViewExistingNotes`, `AllowedToAutoCreateServiceProviderRequest`,
`AllowedToSelectNotetaker`) are all gated on that M04 status; and the live SQL behind the notetakee's course
view (`QueryStorageNotetakee`) directly joins `ServiceProviderRequests` with **`StudentCourseAccommodationRequest`**
(M04's table). **Recommendation: keep Notetaking in M13 (the provider/roster half dominates the file count
and the business logic), but flag the dependency explicitly — M04's module file should note that notetaking
eligibility is downstream of its accommodation self-registration/approval and expiry-date logic, and a
rebuild must not model notetaking eligibility independently of accommodations.** `[CODE]`

## Also resolved: `Common.UI.Web.Notetaking` is dead scaffold, same as M12's `Common.UI.Web.Instructors.Controls`

Phase 1 classified `Common.UI.Web.Notetaking` as "real controls" (profile/confidentiality, course list,
lecture-notes upload/sample notes, potential-notetaker list). **This is wrong, and the mistake is identical
in shape to the one M12 caught in `Common.UI.Web.Instructors.Controls`.** All 9 non-`AssemblyInfo.cs` classes
in the project (`CtrlLectureNotes`, `CtrlNotetakerConfidentialityAgreement`, `CtrlNotetakerCourseList`,
`CtrlNotetakerCourseListFromDataSync`, `CtrlNotetakerProfile`, `CtrlPotentialNotetakersListForStudents`,
`CtrlSampleNotes`, `CtrlStudentCourseList`, `CtrlUploadLectureNotes`) are byte-identical, 43-line unbuilt
Visual Studio "Web Custom Control" scaffolding — a single bindable `Text` property backed by `ViewState` and
a `RenderContents` override that writes it back out — with no first-party project references (only
`mscorlib`/`System`/`System.Web`). The class names map almost 1:1 onto real, working screens, but none of
them implement any of it: the actual, working Notetaking UI lives entirely in
`ClockWorkWeb/user/NotetakingNotetakers/*` and `ClockWorkWeb/user/NotetakingStudents/*` (ASP.NET WebForms
pages with their own code-behind), exactly the same "scaffolded-then-abandoned-for-direct-pages" pattern
M12 found. `[CODE]`

## Features

| ID | Feature | Actor | Description (behaviour, plain language) | Evidence | Tag |
|---|---|---|---|---|---|
| CW-M13-001 | Notetaker signup / new account creation | Notetaker | A prospective notetaker (already an external SIS record, pulled via M19 DataSync) fills a wizard (profile, confidentiality checkbox, mandatory-field settings per institution, course picker) that creates a new notetaker identity (a `serviceproviders` row) and records their course interest. | `[CODE]` `user_NotetakingNotetakers_NotetakerAppNew`, `NotetakingManager.CreateNotetakerAccount`, `AddPotentialCoursesForNotetaker` | [CODE] |
| CW-M13-002 | Notetaker registration-completeness gate | Notetaker, System | Before showing a returning notetaker their course list, the system checks `RegistrationIsComplete` via the *legacy* `ServiceProviderOriginalProviderClientManager`, redirecting to an incomplete-registration page if the setting `NOTETAKINGB_NotetakerOnlyAllowAccessIfRegistrationIsComplete` is on and the check fails. | `[CODE]` `user_NotetakingNotetakers_NotetakerApp.Page_Load` | [CODE] |
| CW-M13-003 | Notetaker registers interest in additional courses | Notetaker | A notetaker already in the system can add more courses to their "potential" list (matched against synced external course data), independent of the signup wizard. | `[CODE]` `user_NotetakingNotetakers_AddCourse`, `INotetaking.AddPotentialCoursesForNotetaker` | [CODE] |
| CW-M13-004 | Notetaker marks self unavailable / removes a course | Notetaker | A notetaker can drop a course they registered interest in (`DontRequireNotetaker.aspx`) or mark themselves unavailable going forward (`NotetakerBecomeUnavailable.aspx`), gated by `NOTETAKINGB_AllowNotetakersToCancelThemselves`. | `[CODE]` `user_NotetakingNotetakers_DontRequireNotetaker`, `..._NotetakerBecomeUnavailable` | [CODE] |
| CW-M13-005 | Notetaker uploads lecture notes for a course | Notetaker | Uploads a document (name, page count, size, lecture date, comment) tied to a course, stored as a BLOB in `notetakerdocument`. `CheckLectureNoteValidity` is called first, but its result only triggers a log warning — both `CreateLectureNote`/`UpdateLectureNote` save unconditionally afterward regardless of the outcome, so an invalid note (null description, invalid spid/lucid) is still persisted; there is no real validation gate. | `[CODE]` `user_NotetakingNotetakers_NotesNotetaker`, `NotetakingManager.CreateLectureNote/UpdateLectureNote/CheckLectureNoteValidity` | [CODE] |
| CW-M13-006 | Notetaker/notetakee upload or view sample notes | Notetaker, Student | A separate "sample notes" flow lets a prospective notetaker demonstrate note quality before being chosen. The "Max" setting is read inside the notetaker's own upload page, but that check resolves to an empty `if` block with no enforcement branch — it isn't actually applied as a cap, only used elsewhere to parameterize a display-query row limit. The "Min" setting cited here is a citation error: it is read only on the student/`ChooseNotetaker` side (a list filter, correctly attributed under Business rule 5 / CW-M13-010), never in the notetaker's own upload/view code. | `[CODE]` `user_NotetakingNotetakers_SampleNotesNotetaker`, `..._NotetakingStudents_SampleNotesStudent`, `NOTETAKINGB_MaxSampleNotesUploadCount` | [CODE] |
| CW-M13-007 | Notetaker views own course list and upload status | Notetaker | Lists the notetaker's courses for the selected term with assigned/applied flags and a sample-notes count, read via **raw inline SQL** (`ClockWorkWebAPI.QueryStorage.QS_Select_NotetakerCourses`), bypassing the `INotetaking` contract entirely even though it is fully implemented. | `[CODE]` `user_NotetakingNotetakers_NotetakerApp.LoadCourses` | [CODE] |
| CW-M13-008 | Notetaker confidentiality agreement | Notetaker | A configurable confidentiality-agreement message with an "I agree" checkbox is shown during signup (and optionally the profile page), gated by `NOTETAKINGB_showNotetakerConfidentiality`. | `[CODE]` `user_NotetakingNotetakers_NotetakerAppNew`, `NOTETAKINGB_ConfidentialityAgreement`/`notetakerConfidentialityIAgreeWording` | [CODE] |
| CW-M13-009 | Student views their courses needing/having a notetaker | Student | Lists the student's courses with notetaker-assignment status, the entry point into choosing or viewing notes. | `[CODE]` `user_NotetakingStudents_courses` | [CODE] |
| CW-M13-010 | Student chooses their own notetaker | Student | If `NOTETAKINGB_AllowStudentsToChooseTheirOwnNotetakers` is on, the student picks from a list of potential notetakers for the course (optionally including equivalent/cross-listed sections, optionally anonymized, optionally filtered by minimum sample-notes count), built via a **second raw-inline-SQL path** (`QS_Select_PotentialNotetakers_With_Upload_Count`) independent of both `INotetaking.LoadMatchingNotetakersWithLectureNoteUploadsByCourse` and of CW-M13-007's query. `LoadMatchingNotetakersWithLectureNoteUploadsByCourse` is **not** "fully implemented but unused" as previously stated — it builds a one-row list inside its `using(reader)` block but then returns `null` unconditionally right after, so every call to it returns null on every path, not real matches. | `[CODE]` `user_NotetakingStudents_ChooseNotetaker` | [CODE] |
| CW-M13-011 | Assign a notetaker to a notetakee | Student (self-service), System | Recorded via `INotetaking.AssignNotetaker(studentPid, studentLucid, providerId, providerLucid)`, the one operation in this whole flow that *does* go through the clean modern contract; triggers a notification email to the notetaker. | `[CODE]` `NotetakingManager.AssignNotetaker`, `user_NotetakingStudents_ChooseNotetaker.gv_courses_ItemCommand` | [CODE] |
| CW-M13-012 | Cancel an assigned notetaker | Student | A student can un-assign their current notetaker for a course, gated by `NOTETAKINGB_AllowStudentsToCancelNotetaker`. | `[CODE]` `INotetaking.CancelNotetakerAssignment`, `NotetakingManager.CancelNotetakerAssignment` | [CODE] |
| CW-M13-013 | Student downloads lecture notes; download history tracked | Student | The downloadable-notes list itself is built by a **fourth** raw-SQL path (`sp_Notetaking_StudentNotes`, called directly by the page, not through `INotetaking`) implementing the equivalent-course widening logic in Business rule 19; every download is then logged per student/course/document (`RecordStudentDownloadedLectureNote`, through `INotetaking` this time); a history page shows prior downloads and last-downloaded-per-note via the view `NotetakingStudentDownloadHistoryMaxDatePerLectureNote`. Both `NotetakerDocument` and `NotetakerDocumentStudentDownloads` have **0 rows** in the live database — no lecture note has ever actually been uploaded or downloaded in production, despite the extensive machinery. | `[CODE]` `user_NotetakingStudents_notesStudent`, `sp_Notetaking_StudentNotes`, `..._DownloadHistory`, `INotetaking.RecordStudentDownloadedLectureNote/LoadStudentDownloadedLectureNoteHistory(...LastDateDownloadedForEachLectureNote)` | [CODE] |
| CW-M13-014 | Equivalent-course notetaker/notes matching | System | Both the "choose a notetaker" list and the modern `LoadMatchingNotetakersWithLectureNoteUploadsByCourse`/`LoadEquivalentCourses` operations can widen matching to a configurable number of "equivalent" cross-listed course sections, via a shared setting (`SETTING_ServiceProviders_EquivalentCourseMatchingNum`, old-settings system) that two *different* code paths read under two different names. Since `LoadMatchingNotetakersWithLectureNoteUploadsByCourse` always returns null (see CW-M13-010), its share of this widening has no observable effect for any real caller — the widened SQL executes but the result is discarded before any caller could see it. | `[CODE]` `NotetakingManager.LoadEquivalentCourses`, `NOTETAKINGB_EquivalentCourseStoredProcedureNumber` | [CODE] |
| CW-M13-015 | Scheduled/manual purge of notes marked for deletion | System, Staff | `NotetakerDocument` rows get a `DeletionDate`; separate operations mark, unmark, or permanently purge rows whose deletion date has passed — a Notetaking-private soft-delete mechanism, distinct from the system-wide `MarkedForDeletion` engine (M21). | `[CODE]` `INotetakerNotes.{Add,Remove}NotesDeletionMarks(TodayOrEarlier)`, `DeleteAllNotesMarkedForDeletion(TodayOrEarlier)` | [CODE] |
| CW-M13-016 | Admin DataSync self-test for notetaking | Staff (admin) | A diagnostic page (admin-group gated) that re-runs the notetaker's course-list query and logs the result for troubleshooting sync issues — not an approval/roster screen. | `[CODE]` `user_NotetakingNotetakers_AdminTest` | [CODE] |
| CW-M13-017 | Student searches for a tutor | Student (tutee) | Searches tutors first narrowed by the student's own course (subject+number text match against a tutor's specialization text); if that yields nothing, silently falls back to a course-agnostic keyword search. | `[CODE]` `ITutor.SearchForTutors`, `TutorManager.SearchForTutors`, proc `sp_Tutoring_TutorSearch` | [CODE] |
| CW-M13-018 | Student views "My Tutors" | Student | Lists tutors the student has previously met with/booked, with last-met date, scoped to an optional date range. | `[CODE]` `IStudentTutee.GetStudentMyTutors`, proc `sp_Tutoring_MyTutors` | [CODE] |
| CW-M13-019 | Student books a tutoring appointment | Student | Books an appointment with a chosen tutor through the **shared M05 student-appointment-booking rule engine** (max appointments in future/per week/per day, no-show limits, scheduling cutoff), creating a normal double-booking-checked appointment. | `[CODE]` `ITutor.TryToBookTutorAppointment`, `TutorManager.TryToBookTutorAppointment` → `StudentAppointmentBookingRuleFactory` (M05) | [CODE] |
| CW-M13-020 | Tutor/tutee confidentiality agreement | Tutor, Student | Both sides must sign a confidentiality agreement before using tutoring; re-signature is required after a configurable expiry window. | `[CODE]` `ITutor.RecordConfidentialityAgreementSignedByTutor`/`IsConfidentialityAgreementSigningRequiredForTutor`, `IStudentTutee`'s equivalents, `TUTORING_TutorConfidentialityResignPolicy`/`StudentConfidentialityResignPolicy` | [CODE] |
| CW-M13-021 | Student reports "can't find a tutor" / "can't find availability" | Student | Two distinct complaint actions, each sending a different mail-merged email to staff with the search context (course/keyword, or the specific tutors tried). | `[CODE]` `IStudentTutee.MarkStudentCantFindTutor/MarkStudentCantFindAvailability`, `StudentTuteeManager.SendCantFindTutorEmail/SendCantFindAvailabilityEmail` | [CODE] |
| CW-M13-022 | New tutor registration (as a new person, or from an existing student) | Tutor, Staff | `CreateTutor` creates a brand-new person record with `CoreGroup=Tutors`/group 5, rejecting the request if the student number already belongs to someone; `RegisterTutorByExistingPersonId` instead just adds group 5 to an existing person. | `[CODE]` `ITutor.CreateTutor`/`RegisterTutorByExistingPersonId`, `TutorManager.CreateTutor` | [CODE] |
| CW-M13-023 | Tutor sets/edits/removes availability | Tutor | Tutor-side screens to declare, edit, and remove recurring availability windows (built on M06's `AvailabilitySchedule`, not a tutoring-specific table). | `[CODE]` `user_TutoringTutors_availability`/`availabilityEdit`/`availabilityRemove` | [CODE] |
| CW-M13-024 | Tutor manages bio/profile | Tutor | A free-text bio/specializations/public-note profile shown to students searching for tutors. | `[CODE]` `user_TutoringTutors_bio`, `Tutor.Specializations`/`PublicNoteFromTutor` | [CODE] |
| CW-M13-025 | Tutor views own appointment calendar | Tutor | A calendar/list view of the tutor's own booked tutoring appointments (reuses the M05 appointment model typed as `TutorAppointment`). | `[CODE]` `user_TutoringTutors_TutorCalendar`/`TutorCalendarList`, `TutorManager.LoadTutorAppointment` | [CODE] |
| CW-M13-026 | Staff/system activates or deactivates a tutor | Staff, System | Flips a configurable DynamicForms boolean field (not a dedicated column) that gates whether a tutor counts as currently active. | `[CODE]` `ITutor.ActivateTutor/DeActivateTutor`, `TutorManager.UpdateTutorIsActiveCheckbox`, `TUTORING_TutorIsAuthorizedCid` | [CODE] |
| CW-M13-027 | Tutor eligibility/status resolution | System | Computes one of `NotATutor`/`TutorNotActive`/`TutorActiveNeedsConfidentiality`/`TutorActive` from group membership, the configurable "authorized" DynamicForms flag, and confidentiality-resign status; a bulk variant resolves many tutors at once for list screens. **The bulk variant disagrees with the singular one**: when the "authorized" flag is unconfigured, `GetTutorStatus` treats the tutor as implicitly active, but `GetTutorStatuses` returns `TutorNotActive` for every tutor instead — see BUG-M13-005. | `[CODE]` `ITutor.GetTutorStatus/GetTutorStatuses`, `TutorManager.GetTutorStatus/GetTutorStatuses` | [CODE] |
| CW-M13-028 | Tutee eligibility/status resolution | System | Computes `NotAllowedToUseTutoring`/`ActiveNeedsConfidentiality`/`Active` from an optional per-student "authorized to use tutoring" DynamicForms flag plus confidentiality status. | `[CODE]` `IStudentTutee.GetTuteeStatus`, `StudentTuteeManager.GetTuteeStatus`, `TUTORING_StudentIsAuthorizedCid` | [CODE] |
| CW-M13-029 | *(Built, unimplemented)* Generic service-provider roster CRUD | — | `IServiceProvider`'s full surface (`LoadProviderBy*`, `CreateProvider`, `UpdateProvider`, `DeleteProvider`, course-registration CRUD, `LoadAllProvidersWithAtLeastOneActiveApplication`) exists end-to-end through WCF/manager/DAO layers for the current SP-model, but every manager method is an unimplemented stub and no UI references it. | `[CODE]` `ServiceProviderManager` (all methods `NotImplementedException`) | [CODE] |
| CW-M13-030 | *(Built, unimplemented)* Generic provider-application workflow | — | Both the current (`IServiceProviderApplication`) and legacy (`ServiceProviderOriginalApplicationManager`) "apply to become a provider" workflows exist as WCF-exposed/managed operations but are fully unimplemented stubs. | `[CODE]` `ServiceProviderApplicationManager`, `ServiceProviderOriginalApplicationManager` (all methods `NotImplementedException`) | [CODE] |
| CW-M13-031 | *(Partially live)* Legacy provider identity lookup | Notetaking (indirect) | `LoadProviderBaseById`/`ByUsername`/`ByStudentNumber` and `LoadProviderById`/`ByUsername`/`ByStudentNumber` on the legacy model are real, working reads — the one piece of the generic model that production code (Notetaking) actually calls. | `[CODE]` `ServiceProviderOriginalProviderManager` (read methods only) | [CODE] |
| CW-M13-032 | *(Built, unimplemented)* Automatic provider-to-request matching | — | Every "find a potential match" / "assign a provider to a request automatically" method on both the current (`ServiceProviderMatchingManager`, whose WCF contract has **zero operations**) and legacy (`ServiceProviderOriginalMatchingManager`) matching managers throws `NotImplementedException`; only a read of already-made assignments (`LoadAssignmentsByProviderAndAssignedDate`) works. | `[CODE]` both matching managers | [CODE] |
| CW-M13-033 | *(Built, zero UI callers)* Generic service-request CRUD (current model) | — | `IServiceRequest`'s full CRUD (requests, request-courses, request-events, assignment/unassignment, two real stored procedures `SPRequestsWithoutSubItems`/`SPRequestWithSubItems`) is genuinely implemented and working SQL — but no web or WinForms caller was found anywhere. | `[CODE]` `ServiceRequestManager`, `ServiceRequestDAO` | [CODE] |
| CW-M13-034 | Merge duplicate students' service-provider requests | Staff (indirect, via M01 merge) | When two duplicate student records are merged, open service-provider requests are re-pointed to the surviving student — but the current model's own method updates the **legacy** `serviceproviderrequests` table, not its own `sprequest` table (see Pain points). | `[CODE]` `IServiceRequest.MergeDuplicateRequestsForTwoStudents`, `QU_MERGE_REQUESTS` | [CODE] |

## Business rules

1. A student's eligibility to see/request/choose a notetaker for a specific course is derived almost entirely
   from **M04** data — the course's self-registration accommodation-request status/approval
   (`eStudentCourseAccommodationRequestStatus`) and its accommodation expiry date/treat-empty-as-expired
   setting — not from an independent notetaking-specific eligibility flag. `[CODE]`
   `NotetakeeCourseRegistrationStudentCourseInfo`/`Status`/`Rules`, `QueryStorageNotetakee` joining
   `StudentCourseAccommodationRequest`.
2. Whether students pick their own notetaker or are assigned one is a single institution-wide toggle
   (`NOTETAKINGB_AllowStudentsToChooseTheirOwnNotetakers`), not configurable per course or accommodation
   type. `[CODE]`
3. The "potential notetaker" list can widen to a configurable number of equivalent/cross-listed course
   sections (`SETTING_ServiceProviders_EquivalentCourseMatchingNum` / `NOTETAKINGB_EquivalentCourseStoredProcedureNumber`,
   which select among a family of pre-built `equivalentcoursesN` SQL objects by number) — two different code
   paths read the same underlying setting under two different keys. `[CODE]`
4. A student can optionally be blocked from picking a *different* notetaker for what the system treats as
   "the same class" if they already have an active notetaker in another section
   (`NOTETAKINGB_Dont_Allow_Students_To_Pick_Different_Notetakers_For_the_Same_Class`). `[CODE]`
5. Notetakers shown to a student can be filtered to only those with at least a configured minimum number of
   sample notes already uploaded (`NOTETAKINGB_NotetakersMinSampleNotesUploadCount`), and can be anonymized
   to "Notetaker #<id>" instead of a real name (`NOTETAKINGB_AllowStudentsToSeeNotetakerContactInfoAndName`).
   `[CODE]`
6. A new notetaker account requires a first name, last name, and either a username or a student number;
   `CreateNotetakerAccount` rejects and logs (without throwing) otherwise. `[CODE]`
   `NotetakingManager.CreateNotetakerAccount`.
7. The notetaker registration-completeness check on one specific page (`NotetakerApp.aspx`) is answered by
   the **legacy** `ServiceProviderOriginalProviderClientManager`, not by the Notetaking contract itself — a
   direct cross-model dependency inside a feature that otherwise presents as self-contained. `[CODE]`
8. A tutor's usability gates evaluate in order — core-group/table membership (`GroupId=5`), then a
   configurable "is authorized" DynamicForms flag (if none is configured, any group member counts as active),
   then (only if authorized) confidentiality-resign status — and short-circuit on the first failure. This holds
   for the singular `GetTutorStatus`, but the bulk variant `GetTutorStatuses` (used for staff list screens)
   inverts the polarity on the unconfigured case — see BUG-M13-005.
   `[CODE]` `TutorManager.GetTutorStatus/GetTutorStatuses`.
9. A tutee's usability similarly gates on an optional "authorized to use tutoring" DynamicForms flag (if
   unconfigured, every student is implicitly authorized) then confidentiality-resign status. `[CODE]`
   `StudentTuteeManager.GetTuteeStatus`.
10. Confidentiality agreements for both tutors and tutees expire and must be re-signed per a configurable
    resign-policy window, using the same shared confidentiality mechanism referenced elsewhere in Clockwork
    (cross-ref M03), not a Tutoring-specific table. `[CODE]`
11. Booking a tutoring appointment runs through the exact same student-appointment-booking rule pipeline used
    for other self-service bookings (max future/per-week/per-day counts, consecutive no-show limit,
    scheduling cutoff, double-booking checks) — cross-ref M05; tutoring has no booking rules of its own.
    `[CODE]` `TutorManager.TryToBookTutorAppointment` → `StudentAppointmentBookingRuleFactory`.
12. Tutor search degrades gracefully: course-scoped search first (subject + course number text against the
    tutor's specialization text), and only if that returns zero results does it silently re-run as a
    course-agnostic keyword search. `[CODE]` `TutorManager.SearchForTutors`.
13. The generic service-provider **matching algorithm does not exist** in working form in either model:
    every method that would propose or create a match (not just read one already made) throws
    `NotImplementedException` on both the current and legacy matching managers; the current model's own WCF
    contract for matching (`IServiceProviderMatching`) declares zero operations at all. **DB-level confirmation
    (Phase 4 export) adds one more layer of evidence**: no stored procedure, view, or function in the live
    schema proposes or creates a provider assignment either — the closest SQL found
    (`ActiveServiceProvidersByCourse`/`AssignedServiceProvidersByCourse`/
    `sp_ServiceProviders_PotentialByCourseWithAssigned`) only lists/flags candidates, and even that is
    unreachable from any C# path found — see "Key open question" above for the full trace. `[CODE]`
14. Creating, updating, or deleting a provider, or applying to become one, is unimplemented across the board
    except for three narrow legacy **read** paths (`LoadProviderBase*`/`LoadProvider*`) — and those three are
    exactly the ones Notetaking's own signup/registration flows reimplement independently via raw SQL
    (`ClockWorkController.ServiceProvider`, `ClockWorkWebAPI.QueryStorage`) rather than calling them. `[CODE]`
15. Merging two duplicate student records re-points open requests to the surviving student, but the current
    model's `MergeDuplicateRequestsForTwoStudents` updates the table name `serviceproviderrequests` (the
    **legacy** schema) rather than `sprequest` (its own schema) — apparent copy-paste leftover from the
    legacy DAO, or evidence the new schema was never actually populated with real data to merge. **Now
    confirmed as the latter, definitively**: `sprequest` does not exist anywhere in the live database (Phase
    4 export — see "Key open question" above), so the method could not update it even if the table name were
    fixed as written. This isn't a live bug so much as a tell that the current schema was never provisioned,
    full stop. `[CODE]`
16. `NotetakerDocument` rows use their own soft-delete lifecycle (`DeletionDate` + explicit mark/unmark/purge
    operations), separate from and not integrated with the system-wide `MarkedForDeletion` engine documented
    for M21. `[CODE]`
17. A notetaker's course list is seeded by matching externally-synced course data (M19 `DataSync`) against
    the institution's own course catalog (`DataSyncCourseManager.FindMatchingLookupCourses`), then persisted
    as `serviceproviderapplicationcourses` rows — it is not hand-typed. `[CODE]`
    `NotetakingManager.AddPotentialCoursesForNotetaker`.
18. Tutoring introduces **no schema of its own**: tutor identity is core `People`/`Group` membership, "active"/
    "authorized" flags are DynamicForms per-student fields (M16), and tutoring appointments are ordinary M05
    appointments distinguished only by attendee core-group (`eCoreGroup.Tutors`). Notetaking, by contrast,
    introduces its own identity (`serviceproviders`) entirely outside the core `People` model. These are two
    fundamentally different integration strategies for the same kind of problem. `[CODE]`/`[INFERRED]`
19. **Student note-downloading can be widened to notes from *other* notetakers of an equivalent/cross-listed
    course, gated by a stack of three independent settings**, confirmed directly from `sp_Notetaking_StudentNotes`'s
    body: the student's own assigned-notetaker notes always come first; if `NOTETAKINGB_AllowStudentsToAccessNotesFromOtherNotetakers`
    is on **and** (either the student already has an assigned notetaker **or**
    `NOTETAKINGB_AllowStudentsToAccessNotesEvenIfTheyDontHaveAnAssignedNotetaker` is on), the set widens to
    every note uploaded for an equivalent course (per `NOTETAKINGB_EquivalentCourseStoredProcedureNumber` —
    the proc's own SQL does its own independent inline UNION-dispatch directly to `EquivalentCourses`/`2`/`3`/`4`,
    rather than calling the `EquivalentCoursesChooser` dispatcher function the C#/`INotetaking` path uses for
    the same choice; two independent reimplementations of the same dispatch idea, not one shared one) — further gated,
    per note, on whether that equivalent-course notetaker is "active" for it, unless a third setting,
    `NOTETAKINGB_AllowStudentsToAccessNotesFromOtherNotetakers_IncludeUnassignedNotetakersNotes` (previously
    undocumented), waives that last check too. `[CODE: sp_Notetaking_StudentNotes]` — called directly by
    `user_NotetakingStudents_notesStudent.gv_courses_NeedDataSource` via raw ADO (`EXEC sp_Notetaking_StudentNotes
    @pid,@lucid,@equiv,@allowothernotetakers,@allowunassignednotetakers,@showsamplenotes,
    @allowStudentToGetNotesEvenIfNoAssignedNotetaker`) — making this a **fourth** independent raw-SQL path in
    Notetaking, alongside the three already documented in Pain points, and not previously named in this
    module or in `db-objects-referenced.md`.
20. **Tutoring's own two "is this tutor authorized" checks are inconsistent with each other at the SQL level.**
    `sp_Tutoring_AllTutors`'s `IsActivated` column is computed as `CASE WHEN aa.controlvalue IS NULL OR
    aa.controlvalue=0 THEN 0 ELSE 1 END` — it checks the *value* of the configured `maininfops` flag.
    `sp_Tutoring_TutorSearch`'s authorization filter instead does `o.PersonID IN (SELECT personid FROM
    maininfops WHERE controlid=@activecid)` — it checks only that a row **exists** for that control id,
    regardless of its value, so a tutor whose "authorized" flag was explicitly set to false/0 would still be
    *findable* in search (though they would correctly show as not-activated in the all-tutors list). Separately,
    both procs receive `@activecid`/`TutorIsActiveCid` as a plain `int = 0` default with no special-casing
    visible in the SQL itself; whether the C# caller ever substitutes a sentinel for "not configured" before
    the value reaches `sp_Tutoring_TutorSearch` (where an unmatched `controlid=0` filter would return zero
    tutors from every search) was not re-traced in this pass. `[CODE: sp_Tutoring_AllTutors,
    sp_Tutoring_TutorSearch]` / `[NEEDS-HUMAN]` whether this is reachable in practice.

## Data model

This module spans four structurally different sub-models that do not share a common base, despite the plan's
framing suggesting one unified "service provider" entity family.

### Notetaking (live feature; physically built on the legacy `ServiceProvidersOriginal` tables)

| Entity | Key fields | Meaning | Notes |
|---|---|---|---|
| `NotetakerBase` | `ServiceProviderId` (=`Id`), `FirstName`, `MiddleName`, `LastName`, `Username`, `Student_no`, `Email` | A notetaker's identity — literally a row of the legacy `serviceproviders` table, re-shaped. | `[CODE]` |
| `NotetakerBaseWithLookupCourseBase` | `Notetaker`, `Course` | Pairs a notetaker with one course (e.g. search result row). | `[CODE]` |
| `LectureNoteDescription` | `NotetakerDocumentId`, `LectureDate`, `DateUploaded`, `NotetakerBaseInfo`, `CourseBaseInfo`, `Comment`, `Filename`, `FileSizeInBytes`, `MarkedForDeletionDate` | Metadata for one uploaded set of notes. | `[CODE]` |
| `LectureNote` | `NotetakerDocumentId`, `LectureNoteDescription`, `LectureNoteDocument` (`BinaryFile`) | The description plus the actual file bytes. | `[CODE]` |
| `DownloadedLectureNote` | (`LectureNote` +) `LastDateDownloaded` | A lecture note annotated with a student's last-download date. | `[CODE]` |
| `NotetakeeCourseRegistration` | `CourseBase`, `CourseInfo`, `CourseStatus` | A notetakee's (student's) per-course notetaking record, bundling M04-derived eligibility info. | `[CODE]` |
| `NotetakeeCourseRegistrationStudentCourseInfo` | `AssignedProviderServiceProviderRequestId`, `AssignedProviderId`, `SelfRegistrationRequestId`, `SelfRegistrationRequestStatus` (M04 enum), `DateLetterIssued`, `IsSelfRegRequestApproved` | Raw per-course facts, several sourced from M04. | `[CODE]` |
| `NotetakeeCourseRegistrationStudentCourseStatus` | `RequiresApprovedSelfRegistrationRequest`, `RequiresLoaGeneration`, `AllowedToViewExistingNotes`, `AllowedToAutoCreateServiceProviderRequest`, `AllowedToSelectNotetaker`, `AllowedToCancelNotetaker`, `HasAtLeastOnePotentialNotetakerAvailable` | Computed capability flags, not persisted — the actual eligibility gate. | `[CODE]` |
| `NotetakerCourseRegistration` | `ServiceProviderApplicationCourseId` (=`Id`), `RegistrationStatus`, `Student` (`NotetakerBase`), `Course`, `DateAdded`, `DateLetterIssued`/`Returned`, `IsExemptFromDataSync` | A notetaker's registration for one course — its id *is* the legacy `serviceproviderapplicationcourses` row id. | `[CODE]` |

Physical tables observed in queries, **all confirmed live** (Phase 4 export) with current row counts/PKs:
`ServiceProviders` (PK `ServiceProviderId`, 7 rows), `ServiceProviderRequests` (PK `ServiceProviderRequestID`,
23 rows, FK `ServiceProviderId`→`ServiceProviders` — the one enforced FK anywhere in this sub-model),
`ServiceProviderApplications` (PK `ServiceProviderApplicationId`, 7 rows), `ServiceProviderApplicationCourses`
(PK `ServiceProviderApplicationCourseId`, 8 rows), `NotetakerDocument` (PK `NotetakerDocumentID`, **0 rows**),
`NotetakerDocumentStudentDownloads` (**0 rows**), plus reads of `lucourses`/`lucoursedata`/`people`/`courses`/
`StudentCourseAccommodationRequest` (M04) and the equivalent-course function family — now confirmed by exact
name: `EquivalentCourses`/`EquivalentCourses2`/`EquivalentCourses3`/`EquivalentCourses4` plus a dispatcher,
`EquivalentCoursesChooser(@lucourseid,@choosernum)`, that `IF`/`ELSE IF`s between them by the configured
number (Business rule 3) — and a *separate* `EquivalentCoursesAlt`/`EquivalentCoursesAlt_UserDefined` pair
shared with M14's Alternate Format. `[CODE]`

Three corrections from the live schema export:
- **`NotetakingStudentDownloadHistoryMaxDatePerLectureNote` is a VIEW, not a table** — it joins
  `NotetakerDocumentStudentDownloads` to `NotetakerDocument` and groups by student/course/document to compute
  `MAX(DateDownloaded)` per note, exactly matching `LoadStudentDownloadedLectureNoteHistory`'s stated purpose.
  `[CODE: NotetakingStudentDownloadHistoryMaxDatePerLectureNote]`
- **A previously-undocumented table, `serviceproviderrequestshistory`, exists live** — same shape as
  `ServiceProviderRequests` (plus a `stillactive` flag and an `fsOtherFile` column, minus a couple of others),
  with its own enforced FK to `ServiceProviders`. It has **0 rows**, no DAO/manager/query referencing it was
  found anywhere in the decompiled C#, and no trigger definition was exported to show whether the database
  itself populates it on update. Likely a history/audit shadow table wired up once (DB-side) and never
  actually used. `[CODE: serviceproviderrequestshistory]` / `[NEEDS-HUMAN]` whether a trigger populates it.
- **`NotetakerDocument`/`NotetakerDocumentStudentDownloads` both have 0 rows live** — despite the upload
  wizard, sample-notes flow, download page, download-history view, and dedicated soft-delete mechanism all
  being fully built (CW-M13-005/006/013/015), **no lecture note has ever actually been uploaded or
  downloaded in this production database.** Only the notetaker *identity* and *request* side of Notetaking
  (`ServiceProviders`/`ServiceProviderRequests`/`ServiceProviderApplications(Courses)`, 7–23 rows each) shows
  any real usage at all. `[CODE]`

### `ServiceProvidersOriginal` (legacy generic model — mostly unimplemented, see above)

| Entity | Key fields | Meaning |
|---|---|---|
| `ServiceProviderBase`/`ServiceProvider` | Name fields, `StudentNumber`, `Username`, `RegistrationIsComplete`, `Specialization`, `Phone1/2`, `Address`, `IsActive` | A generic outside provider's profile. |
| `ServiceProviderType` | `MatchingMethod` (`eServiceProviderMatchingMethod`), `SpecializedServiceProviderType` (`eSpecializedServiceProviderType`) | What kind of provider and how they'd be matched. |
| `ServiceProviderApplication`(`Base`) | `ServiceProvider`, `ProviderType`, `Status`, `RateOfPay`, `RateOfPayType` (`eServiceProviderRateOfPayType`), `Courses`, `Availabilities` | An application to become/renew as a provider of a given type. |
| `ServiceProviderApplicationCourse` | `CourseBase`, `RegistrationStatus`, `DateCancelled` | One course on an application. |
| `ServiceRequest`(`Base`)/`ServiceProviderAssignment` | `Student`, `CourseBase`, `AssignedServiceProviderId`, `ProviderType`, dates, `Notes`, `SubRequestParts` | A request for a provider, optionally already assigned. |
| `ServiceProviderRequestDetail`(`Base`)/`ServiceProviderRequestLegacyInfo` | `Rationale`, `SpecialRequest`, `Plan`, plus Ontario funding-program flags (`fsBSWD`, `fsOsapStatus`, `fsWSIB`, `fsFirstNations`, `fsInterpreterFund(Code)`, `fsSsd`, each with an `eServiceProviderRequestDetailLegacyItemStatus`) | The case-notes/funding-eligibility detail behind a request — the one place "interpreter fund" is modeled, as a funding-source flag, not a bookable interpreter-type provider. |

### `ServiceProvider`/SP-model (current generic model — built, essentially unused)

| Entity | Key fields | Meaning |
|---|---|---|
| `SPProvider` | `Person`, `UserName`, `ExternalId`, `Specializations`, contact fields, `IsActive` | A provider profile (parallel to `ServiceProviderBase` above, different table). |
| `SPProviderType` | `Title`, `Description`, `BehaviourCode` (`eProviderTypeBehaviourCode`) | Type lookup; only "Notetaking" has a behaviour meaning. |
| `SPApplication` | `Provider`, `ProviderType`, `ApplicationAvailabilityType`, `RateOfPay`, `RateOfPayType` (`SPRateOfPayType` lookup table, not an enum) | Application to become a provider of a type. |
| `SPRequest` | `ProviderType`, `Student`, `RequestStatus`/`AssignmentStatus`/`UrgencyLevel` (all DB-driven lookup-table rows, not hardcoded enums) | A generic request header. |
| `SPRequestCourse`/`SPRequestEvent` | `Course`/time range, status fields, `Assignment` | The two kinds of sub-items a request can carry (course-based or date/time-based), each separately assignable to a provider. |
| `SPRequestCourseAssignment`/`SPRequestEventAssignment` | `Provider`, `Notes`, `IsActive`, `DateCancelled` | The assignment record linking a sub-item to a provider. |
| `SPProviderCourseRegistration` | `Provider`, `Course`, `RegistrationStatus`, `IsExemptFromDataSync` | A provider's course registration (parallel concept to `NotetakerCourseRegistration`, different table). |

Designed physical tables: `spprovider`, `spprovidertype`, `spapplication`, `spapplicationavailabilitytype`,
`sprateofpaytype`, `sprequest`, `sprequestcourse`, `sprequestevent`, `sprequestcourseassignment`,
`sprequesteventassignment`, `sprequeststatustype`, `sprequestassignmentstatustype`, `spurgencyleveltype` —
a complete, normalized schema in C# that (per the tracing above) is not populated or read by anything with a
confirmed live caller. **Phase 4 export confirms all of the above, with no exception, genuinely do not exist
in the live database** — absent from the live schema and from the complete live object list, not merely
empty. Every table in this subsection is **never provisioned**, full stop; none of it is a "dead but present"
table the way `NotetakerDocument` is. `[CODE]`

### Tutoring (live feature; no schema of its own)

| Entity | Key fields | Meaning |
|---|---|---|
| `TutorBase` | (extends `PersonBase`) | A tutor *is* a person record; no separate identity table. |
| `Tutor` | (+) `Specializations`, `PublicNoteFromTutor`, `Email` | Profile fields layered onto the person. |
| `TutorWithActiveStatus` | (+) `Status` (`eTutorStatus`) | Tutor with computed eligibility status attached. |
| `TutorInfo` | `TutorId`, `IsAuthorized`, `ConfidentialitySignedDate` | Compact projection used for bulk status resolution. |
| `MyTutor` | `Tutor`, `StudentPersonId`, `LastDateMetWith` | One row of a student's "my tutors" list. |
| `TutorAppointment` | (extends `BaseExtendedAppointment`) computed `Tutor`/`Student` attendees, `StudentNoteToTutor` | An ordinary M05 appointment, re-typed; tutor/student are picked out of `Attendees` by `CoreGroup`. |

No tutoring-specific table was found; "active"/"authorized" flags live in M16's `DynamicData`, and
availability reuses M06's `AvailabilitySchedule`. Stored procedures: `sp_Tutoring_TutorSearch`,
`sp_Tutoring_TutorByPersonId`, `sp_Tutoring_AllTutors`, `sp_Tutoring_MyTutors` — all four confirmed live and
read in full against the Phase 4 export; bodies match the documented behaviour (group 5 = Tutors,
specialization/public-note/email resolved through `DynamicControls` rows flagged `SpecialControlType=3`/`=4`
rather than fixed columns, "authorized" resolved through a caller-supplied `maininfops` control id) with one
inconsistency now confirmed between two of the four procs — see Business rule 20. `sp_Tutoring_AllTutors` and
`sp_Tutoring_TutorSearch` show a 2026-10-08 modify date in the live object list (vs. 2014-11-21 for the other
two) — consistent with a recent redeploy/recompile sweep touching many objects at once (see also
`ActiveServiceProvidersByCourse`/`AssignedServiceProvidersByCourse` below, modified the same way on
2026-07-23), not necessarily evidence of a business-logic change; not read as a meaningful usage signal on
its own. `[CODE]`/`[INFERRED]`

All confirmed live, with real columns/PKs/FKs from the Phase 4 export (`01-tables-and-columns.csv`,
`02-primary-keys.csv`, `02-foreign-keys.csv`). Only one FK is actually enforced by the database in this
diagram (`ServiceProviderRequests.ServiceProviderId`→`ServiceProviders.ServiceProviderId`, plus the same FK
shape on the newly-found `serviceproviderrequestshistory`); every other link below is a naming-convention
join seen in SQL text only, labelled explicitly:

```mermaid
erDiagram
    SERVICEPROVIDERS {
        int ServiceProviderId PK
        varbinary firstname
        varbinary lastname
        varbinary student_no
        varbinary email
        bit isactive
        bit RegistrationComplete
    }
    SERVICEPROVIDERAPPLICATIONS {
        int ServiceProviderApplicationId PK
        int ServiceProviderId "no enforced FK"
        int serviceprovidertype
        float rateofpay
        int rateofpaytype
        int status
    }
    SERVICEPROVIDERAPPLICATIONCOURSES {
        int ServiceProviderApplicationCourseId PK
        int ServiceProviderApplicationId "no enforced FK"
        int serviceprovidertype
        int lucourseid "no enforced FK"
        int registrationstatus
        datetime DateCancelled
    }
    SERVICEPROVIDERREQUESTS {
        int ServiceProviderRequestID PK
        int personid "no enforced FK"
        int lucourseid "no enforced FK"
        int serviceprovidertype
        int ServiceProviderId FK
        bit IsActive
        bit studentrequested
    }
    SERVICEPROVIDERREQUESTSHISTORY {
        int serviceproviderrequesthistoryid PK
        int ServiceProviderRequestID "no enforced FK, 0 rows live"
        int personid
        int ServiceProviderId FK
        bit stillactive
    }
    NOTETAKERDOCUMENT {
        int NotetakerDocumentID PK
        varchar docName
        int NotetakerID "no enforced FK, 0 rows live"
        int LUCourseId "no enforced FK, 0 rows live"
        datetime lectureDate
        bit issamplenotes
        datetime DeletionDate
    }
    NOTETAKERDOCUMENTSTUDENTDOWNLOADS {
        int personid "no enforced FK, 0 rows live"
        int lucourseid "no enforced FK"
        int notetakerdocumentid "no enforced FK"
        datetime DateDownloaded
    }

    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERAPPLICATIONS : "applies (name-convention join)"
    SERVICEPROVIDERAPPLICATIONS ||--o{ SERVICEPROVIDERAPPLICATIONCOURSES : "registers for (name-convention join)"
    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERREQUESTS : "assigned to (FK enforced)"
    SERVICEPROVIDERS ||--o{ SERVICEPROVIDERREQUESTSHISTORY : "history shadow (FK enforced, 0 rows live, no C# caller found)"
    SERVICEPROVIDERAPPLICATIONCOURSES }o--|| LUCOURSES : "course (name-convention join, M11)"
    SERVICEPROVIDERREQUESTS }o--|| LUCOURSES : "course (name-convention join, M11)"
    SERVICEPROVIDERREQUESTS }o--|| STUDENTCOURSEACCOMMODATIONREQUEST : "gated by (M04, name-convention join)"
    SERVICEPROVIDERS ||--o{ NOTETAKERDOCUMENT : "uploads, Notetaking (name-convention join, 0 rows live)"
    NOTETAKERDOCUMENT ||--o{ NOTETAKERDOCUMENTSTUDENTDOWNLOADS : "downloaded by (name-convention join, 0 rows live)"
```

**The current SP-model's entire schema below is confirmed absent from the live database — drawn here only to
document the C#-only design that was never provisioned, per the "Key open question" section above. None of
these boxes exist as real tables today.**

```mermaid
erDiagram
    %% NEVER PROVISIONED IN PRODUCTION — every table below is absent from the live schema (Phase 4 export),
    %% not merely empty. Diagram kept for the C#-only design record; do not carry forward as-is.
    SPPROVIDER ||--o{ SPAPPLICATION : "applies (never provisioned)"
    SPPROVIDERTYPE ||--o{ SPAPPLICATION : "of type (never provisioned)"
    SPPROVIDER ||--o{ SPPROVIDERCOURSEREGISTRATION : "registers (never provisioned)"
    SPREQUEST ||--o{ SPREQUESTCOURSE : "course items (never provisioned)"
    SPREQUEST ||--o{ SPREQUESTEVENT : "event items (never provisioned)"
    SPREQUESTCOURSE ||--o| SPREQUESTCOURSEASSIGNMENT : "assigned (never provisioned)"
    SPREQUESTEVENT ||--o| SPREQUESTEVENTASSIGNMENT : "assigned (never provisioned)"
```

```mermaid
erDiagram
    PEOPLE ||--o{ PEOPLEGROUPS : "Tutors = group 5 (FK enforced, M01)"
    PEOPLE ||--o{ DYNAMICDATA : "IsAuthorized / IsActive / confidentiality (M16, maininfops/perstudentdata2)"
    PEOPLE ||--o{ TUTORAPPOINTMENT : "attends (shared M05 appointment/attendees tables)"
```
No new tables confirmed or refuted anything here — Tutoring genuinely has no schema of its own, as before;
included for completeness of the "real columns/PKs/FKs" pass.

### Entity <-> table mapping

| Entity/concept (C#) | Table/view (live DB) | Status (Phase 4 export) |
|---|---|---|
| `NotetakerBase`/`ServiceProviderBase` | `ServiceProviders` | Live, 7 rows |
| `ServiceProviderApplication(Base)` | `ServiceProviderApplications` | Live, 7 rows |
| `NotetakerCourseRegistration`/`ServiceProviderApplicationCourse` | `ServiceProviderApplicationCourses` | Live, 8 rows |
| `ServiceRequestBase`/`ServiceProviderAssignment` | `ServiceProviderRequests` | Live, 23 rows |
| *(no C# entity found for this table)* | `serviceproviderrequestshistory` | Live table, **0 rows**, newly found, unmapped |
| `LectureNoteDescription`/`LectureNote` | `NotetakerDocument` | Live table, **0 rows** |
| `DownloadedLectureNote` | `NotetakerDocumentStudentDownloads` | Live table, **0 rows** |
| (download-history query result) | `NotetakingStudentDownloadHistoryMaxDatePerLectureNote` | **VIEW** (corrected from "table") |
| `SPProvider` | `spprovider` | **Never provisioned** |
| `SPProviderType` | `spprovidertype` | **Never provisioned** |
| `SPApplication` | `spapplication` | **Never provisioned** |
| `SPRequest` | `sprequest` | **Never provisioned** |
| `SPRequestCourse` | `sprequestcourse` | **Never provisioned** |
| `SPRequestEvent` | `sprequestevent` | **Never provisioned** |
| `SPRequestCourseAssignment`/`SPRequestEventAssignment` | `sprequestcourseassignment`/`sprequesteventassignment` | **Never provisioned** |
| `SPProviderCourseRegistration`, lookup entities | `spprovidertype`, `sprateofpaytype`, `sprequeststatustype`, `sprequestassignmentstatustype`, `spurgencyleveltype`, `spapplicationavailabilitytype` | **Never provisioned** |
| `TutorBase`/`Tutor`/`TutorWithActiveStatus` | `People` + `PeopleGroups` (group 5) | Live (M01-owned) |
| "authorized"/"active" flags | `maininfops` (DynamicForms control, M16) | Live (M16-owned) |
| `Tutor.Specializations`/`PublicNoteFromTutor`/`Email` | `perstudentdata2` rows keyed by `DynamicControls.SpecialControlType` 3/4, and the `GENERAL_DefaultFrom`-style email cid | Live (M16-owned), confirmed via `sp_Tutoring_*` bodies |
| `TutorAppointment` | `appointments`/`attendees` | Live (M05-owned) |

## Statuses and state machines

- **`eProviderTypeBehaviourCode`** (current model): `Unknown`, `Notetaking = 128`. `[CODE]`
- **`eSpecializedServiceProviderType`** (legacy model): `General`, `Notetaking`, `HearingInterpreter`,
  `Captioning`. `[CODE]`
- **`eServiceProviderMatchingMethod`** (legacy model): `Unknown`, `None`, `ByCourse`,
  `ByAvailabilityAndCourseTimetable = 4`. `[CODE]`
- **`eServiceProviderRateOfPayType`** (legacy model): `Unknown`, `PerHour`, `Stipend`, `Volunteer = 4`.
  `[CODE]`
- **`eServiceProviderRequestDetailLegacyItemStatus`** (legacy model, used per funding-source flag): `Unknown`,
  `Confirmed`, `Denied`. `[CODE]`
- **`eServiceProviderType`** (oldest/`ClockWorkAPI` model, `[Flags]`-style): `Unknown`, `Interpreter`,
  `Teamer`, `Professional_notetaker = 4`, `Coach = 8`, `Specialized_tutor = 16`, `Real_time_captioner = 32`,
  `Peer_assistant = 64`, `Peer_notetaker = 128`, `Peer_tutor = 256`, `Custom1 = 512`, `Custom2 = 1024`,
  `Custom3 = 2048`, `Custom4 = 4096`, `Custom5 = 8192`. `[CODE]`
- **`eMatchingMethod`** (oldest model): `Unknown`, `Course_registration`, `Timetable`. `[CODE]`
- **`ePaymentMethod`** (oldest model — **name-collision warning**: unrelated to M23 `Invoicing.ePaymentMethod`):
  `Unknown`, `Manual_one_time`, `Manual_timesheets`, `Online_timesheets = 4`. `[CODE]`
- **`eHowServiceProviderEnteredIntoClockWork`** (oldest model): `Unknown`, `Manual_entry`, `Online_application`.
  `[CODE]`
- **`eTutorStatus`**: `Unknown`, `NotATutor`, `TutorNotActive`, `TutorActiveNeedsConfidentiality`,
  `TutorActive`. `[CODE]`
- **`eTuteeStatus`**: `Unknown`, `NotAllowedToUseTutoring`, `ActiveNeedsConfidentiality`, `Active`. `[CODE]`
- Several "status" concepts (`SPRequestStatusType`, `SPRequestAssignmentStatusType`, `SPUrgencyLevelType`,
  `ServiceProviderApplicationStatus`, `SPProviderType`, `SPRateOfPayType`) are **configurable database
  lookup tables** (rows with a `Title`/`Description`/boolean flags), not fixed C# enums — there is no
  enforced transition graph between their values anywhere in the code read for this module. `[CODE]`

```mermaid
stateDiagram-v2
    [*] --> NotATutor: not in Tutors group
    NotATutor --> TutorNotActive: added to Tutors group (CreateTutor / RegisterTutorByExistingPersonId)
    TutorNotActive --> TutorActiveNeedsConfidentiality: "authorized" flag turned on, confidentiality not current
    TutorNotActive --> TutorActive: "authorized" flag turned on, confidentiality current or not required
    TutorActiveNeedsConfidentiality --> TutorActive: RecordConfidentialityAgreementSignedByTutor
    TutorActive --> TutorNotActive: DeActivateTutor
```

```mermaid
stateDiagram-v2
    [*] --> NotAllowedToUseTutoring: "authorized" flag off (if configured)
    [*] --> ActiveNeedsConfidentiality: authorized, confidentiality not current
    [*] --> Active: authorized (or no gate configured), confidentiality current
    ActiveNeedsConfidentiality --> Active: RecordConfidentialityAgreementSignedByStudent
```

## Workflows

**Becoming a notetaker and getting matched to a notetakee:**

```mermaid
flowchart TD
    A[Prospective notetaker opens NotetakerAppNew.aspx] --> B["DataSync pulls external SIS record + current course list<br/>(GetNotetakerAndCourseInfo, M19)"]
    B --> C[Fill profile, confidentiality checkbox, pick courses]
    C --> D["INotetaking.CreateNotetakerAccount<br/>writes legacy 'serviceproviders' row"]
    D --> E["AddPotentialCoursesForNotetaker<br/>matches synced courses, writes 'serviceproviderapplicationcourses'"]
    E --> F["Emails: NewNotetakerSignup (staff), RequestSampleNotes (notetaker)"]
    F --> G{"AllowStudentsToChooseTheirOwnNotetakers?"}
    G -- yes --> H["Notetakee: courses.aspx -> ChooseNotetaker.aspx<br/>potential-notetaker list, eligibility gated by M04 self-reg/accommodation status"]
    H --> I["AssignNotetaker records the assignment"]
    I --> J["Email: SelectedAsNotetaker (to notetaker)"]
    G -- no --> K["[NEEDS-HUMAN] no UI caller found for a staff-side assignment screen"]
    J --> L["Notetaker uploads notes -> CreateLectureNote/UpdateLectureNote ('notetakerdocument')"]
    L --> M["Notetakee downloads notes -> RecordStudentDownloadedLectureNote logged"]
```

**Student searches for and books a tutoring appointment:**

```mermaid
sequenceDiagram
    actor S as Student (Tutee)
    participant UI as TutoringStudents pages
    participant TM as TutorManager
    participant ABE as Shared appointment-booking rule engine (M05)
    participant Mail as Email engine (M17)

    S->>UI: Search for a tutor by course/keyword
    UI->>TM: SearchForTutors(course, keyword)
    TM-->>UI: matching Tutor list (course-narrowed, else keyword-only fallback)
    S->>UI: Pick a tutor and a time, submit booking
    UI->>TM: TryToBookTutorAppointment
    TM->>ABE: run student booking rule filters (max/day/week, no-shows, cutoff, double-booking)
    alt all rules pass
        ABE-->>TM: appointment created
        TM-->>UI: PassedChecks = true
    else a rule fails
        TM-->>UI: PassedChecks = false, reason
    end
    opt student can't find a suitable tutor or time
        S->>TM: MarkStudentCantFindTutor / MarkStudentCantFindAvailability
        TM->>Mail: mail-merged notification to staff
    end
```

## Notifications and documents

All sending goes through M17's email/mail-merge engine; this module decides when and with which
setting-keyed template:

- **New notetaker signup** → `NOTETAKINGB_Email_NewNotetakerSignup` (staff) and
  `NOTETAKINGB_Email_RequestSampleNotes` (notetaker), both fired on successful `NotetakerAppNew.aspx`
  submission. `[CODE]`
- **Notetaker selected by a student** → `NOTETAKINGB_Email_SelectedAsNotetaker`, fired from
  `ChooseNotetaker.aspx` after a successful `AssignNotetaker` call. `[CODE]`
- **Notetaker marked available/unavailable** → inline confirmation message, not traced to a separate email
  template in this pass.
- **Can't find a tutor** → `TUTORING_TuteeEmail_CantFindTutor`, to staff (`GENERAL_DefaultFrom_Tutoring`
  as sender), with the searched course/keyword in the merge context. `[CODE]`
- **Can't find tutor availability** → `TUTORING_TuteeEmail_CantFindAvailability`, to staff, listing the
  specific tutors the student tried. `[CODE]`

## Permissions and settings

**Access control.** Notetaker identity and tutor identity are resolved completely differently: a notetaker is
a distinct `ClockWorkIdentity` field (notetaker id) with no M02 permission model involvement found; a tutor
is an ordinary person with `CoreGroup=Tutors`/group-5 membership, gated additionally by a configurable
DynamicForms "authorized" flag per tutor and per tutee. **No staff-facing screen for approving a new
notetaker or tutor application, or for assigning/managing the roster, was found anywhere in this module's
source** — the same "built but no visible staff UI" pattern already flagged for M03/M04/M06/M07; whatever
sets `NOTETAKINGB_NotetakerApprovedForAllCoursesCid`/`TUTORING_TutorIsAuthorizedCid`-controlled flags
presumably happens through a generic per-student DynamicForms edit screen outside this module. `[NEEDS-HUMAN]`

**Notetaking settings** (`NOTETAKINGB_*`, ~50 keys; representative groups): module/login
(`RestrictLoginTo`, login debug mode), eligibility/choice (`AllowStudentsToChooseTheirOwnNotetakers`,
`AllowStudentsToAccessNotesEvenIfTheyDontHaveAnAssignedNotetaker`, `AllowStudentsToAccessNotesFromOtherNotetakers`,
`AllowStudentsToCancelNotetaker`, `Dont_Allow_Students_To_Pick_Different_Notetakers_For_the_Same_Class`,
`AllowStudentsToSeeNotetakerContactInfoAndName`), signup (`NotetakerMandatoryEmail/Phone/Address`,
`NotetakerOnlyAllowAccessIfRegistrationIsComplete`, `UsernameIsActuallyStudentNumber`), sample notes
(`AllowNotetakersToUploadSampleNotes`, `NotetakersMin/MaxSampleNotesUploadCount`, `ShowSampleNotesInDownloadNotesList`),
matching (`EquivalentCourseStoredProcedureNumber`, `NotetakerApprovedForAllCoursesCid`), reports integration
(`ReportIdToPreviewNotetakerRegisteredCourses`, `ReportIdToRetreiveNotetakerStudentNumberFromUsername` — cross-ref
M18), retention (`NumberOfDaysLectureNoteDownloadsWillBeAvailableAfterCourseEndDate`), and numerous text/message
settings (`welcomeMsg*`, `*Faq`, `ConfidentialityAgreement`, `ChooseNotetakerInfo*`). `[CODE]`

**Tutoring settings** (`TUTORING_*`): eligibility (`StudentIsAuthorizedCid`, `TutorIsAuthorizedCid`),
confidentiality (`TutorConfidentialityResignPolicy`, `StudentConfidentialityResignPolicy`,
`TutorConfidentialityAgreement`, `StudentConfidentialityAgreement`), booking rules
(`BookingRules_MaxNumberInFuture/PerWeek/PerDay/MaxNumberConsecutiveNoShowsEndingWithLastAppointment`,
`BookingRules_CutoffForSchedulingNewAppointments`), cancellation cutoffs
(`CutoffForStudentCancellingAppointments`, `CutoffForTutorCancellingAppointments`), notification emails
(`TuteeEmail_CantFindTutor`, `TuteeEmail_CantFindAvailability`), and a dynamic-form number for the tutor bio
screen (`BioFormNum`). `[CODE]`

**Shared/legacy settings** (old-settings `eSettingCode`, used by both the legacy generic model and
Notetaking): `SETTING_ServiceProviders_EnableRequestParts`, `SETTING_ServiceProviders_EquivalentCourseMatchingNum`,
`SETTING_ServiceProviders_ServiceProviderTypesMatchingByCourses`, `SETTING_ServiceProviders_ServiceTypeDescriptions`.
`[CODE]`

## Integrations and jobs

- **M19 DataSync** — a notetaker's candidate course list is built by matching externally-synced course data
  against the institution catalog (`NotetakingClientDataSyncWebClientManager.GetNotetakerAndCourseInfo`,
  `DataSyncCourseManager.FindMatchingLookupCourses`). `[CODE]`
- **M05 appointment booking** — tutoring appointments are created and rule-checked through the shared student
  booking engine, not a tutoring-specific one. `[CODE]`
- **M06 availability** — tutor availability windows reuse `AvailabilitySchedule`, confirmed already in M06's
  module file as a live consumer of that v1 model. `[CODE]` (cross-ref, not re-traced here)
- **M16 DynamicForms** — tutor/tutee "active"/"authorized" flags and (by setting key pattern) notetaker
  approval flags are stored as configurable per-person dynamic fields, not dedicated columns. `[CODE]`
- **M18 Reports** — two Notetaking settings point at report ids used to preview a notetaker's registered
  courses and to resolve a notetaker's student number from their username, i.e. part of Notetaking's data
  resolution is delegated to the generic custom-report engine rather than hard-coded. `[CODE]`
- **M23 Billing/Invoicing** — `SPApplication.RateOfPay`/`RateOfPayType` and the legacy
  `ServiceProviderApplication.RateOfPay`/`RateOfPayType` model a provider's pay rate, implying the original
  design intended paid providers to connect into billing — but since the application/provider managers that
  would populate these fields are unimplemented stubs with no UI caller, **no working connection to M23 was
  found**; this is a dormant design link, not an active integration. `[CODE]`/`[INFERRED]`
- **No scheduled job** specific to this module was confirmed; `INotetakerNotes`'s deletion-purge operations
  are callable WCF methods with no scheduler wiring found in this pass (cross-ref M20 — flag for that
  module's deep dive). `[NEEDS-HUMAN]`

## DB objects referenced

(Also to be merged into `db-objects-referenced.md` centrally.)

| Object | Type | Read/Write | Caller |
|---|---|---|---|
| `serviceproviders` | Table, **live, 7 rows** | Read/Write | `ClockWorkAPI.ServiceProviders.*` (no caller), `ClockWorkController.ServiceProvider` (live, Notetaking), `ServiceProviderOriginalProviderDAO`, `NotetakingDAO`/`QueryStorageNotetaking` |
| `serviceproviderrequests` | Table, **live, 23 rows** | Read/Write | `QueryStorageNotetakee`, `QueryStorageMatching` (legacy), `ServiceRequestDAO.QU_MERGE_REQUESTS` (current model, writes the *legacy* table — see Business rule 15) |
| `serviceproviderapplications` | Table, **live, 7 rows** | Read/Write | `NotetakingDAO`/`QueryStorageNotetaking` |
| `serviceproviderapplicationcourses` | Table, **live, 8 rows** | Read/Write | `NotetakingDAO.AddServiceProviderApplicationCourse`/`ChangeCourseRegistrationStatus`, `ServiceProviderOriginalApplicationCourseDAO` |
| `serviceproviderrequestshistory` | Table, **live, 0 rows — newly found via Phase 4 export, not previously documented** | None found | No DAO/query reference found anywhere in the decompiled C#; FK to `serviceproviders`. `[NEEDS-HUMAN]` whether a DB trigger populates it |
| `notetakerdocument` | Table, **live, 0 rows** | Read/Write | `NotetakingDAO` (create/update/delete lecture note), `NotetakerNotesDAO` (deletion marks) |
| `NotetakerDocumentStudentDownloads` | Table, **live, 0 rows** | Read/Write | `NotetakingDAO.RecordStudentDownloadedLectureNote` |
| `NotetakingStudentDownloadHistoryMaxDatePerLectureNote` | **VIEW (confirmed via Phase 4 export — corrected from "Table/view")** | Read | `QueryStorageNotetaking` |
| `sp_Notetaking_StudentNotes` | Stored procedure, **newly found via Phase 4 export, not previously documented** | Read | `user_NotetakingStudents_notesStudent.gv_courses_NeedDataSource` via raw ADO — the download-notes list query itself (see Business rule 19) |
| `EquivalentCourses`/`EquivalentCourses2`/`EquivalentCourses3`/`EquivalentCourses4` (the `equivalentcoursesN` family, exact names confirmed) | Table-valued functions | Read | `QueryStorageNotetaking`, `ChooseNotetaker.aspx` (`QS_Select_PotentialNotetakers_With_Upload_Count`), `sp_Notetaking_StudentNotes`, dispatched via `EquivalentCoursesChooser` |
| `EquivalentCoursesChooser` | Table-valued function, **newly found via Phase 4 export** | Read | Dispatches to one of the four functions above by `@choosernum` (Business rule 3) |
| `ActiveServiceProvidersByCourse` | Table-valued function, **newly found via Phase 4 export** | Read | Referenced only by the dead SQL-text constant `QueryStorageServiceProviderOriginalApplications.QS_PROVIDERS_BY_TYPE_AND_DATE`, which itself has no caller (see "Key open question") |
| `AssignedServiceProvidersByCourse` | Table-valued function, **newly found via Phase 4 export** | Read | Same as above — dead constant, no live caller |
| `sp_ServiceProviders_PotentialByCourseWithAssigned` | Stored procedure, **newly found via Phase 4 export** | Read | **Zero references anywhere in the decompiled C#** — candidate for undecompiled-WinForms-client-only usage, see "Key open question" / Open questions |
| `spprovider`, `spprovidertype`, `spapplication`, `spapplicationavailabilitytype`, `sprateofpaytype` | Tables | **Never provisioned — confirmed absent from the live database (Phase 4 export), not merely unused** | `ServiceProviderDAO`/`ServiceProviderApplicationDAO` (implemented DAO, unreachable manager) |
| `sprequest`, `sprequestcourse`, `sprequestevent`, `sprequestcourseassignment`, `sprequesteventassignment`, `sprequeststatustype`, `sprequestassignmentstatustype`, `spurgencyleveltype` | Tables | **Never provisioned — confirmed absent from the live database (Phase 4 export), not merely unused** | `ServiceRequestDAO` (fully implemented, zero UI callers) |
| `SPRequestsWithoutSubItems` | Stored procedure | Read | `ServiceRequestDAO.LoadRequests` (unused in practice; backing tables don't exist live) |
| `SPRequestWithSubItems` | Stored procedure | Read | `ServiceRequestDAO.LoadRequestById`/`LoadRequestWithSubItemsById` (unused in practice; backing tables don't exist live) |
| `sp_Tutoring_TutorSearch` | Stored procedure, confirmed live, body read | Read | `TutorDAO.SearchForTutors` |
| `sp_Tutoring_TutorByPersonId` | Stored procedure, confirmed live, body read | Read | `TutorDAO.LoadTutorByPersonId` |
| `sp_Tutoring_AllTutors` | Stored procedure, confirmed live, body read | Read | `TutorDAO.LoadAllTutors` |
| `sp_Tutoring_MyTutors` | Stored procedure, confirmed live, body read | Read | `StudentTuteeDAO.GetStudentMyTutors` |
| `lucourses`, `lucoursedata`, `people`, `courses` | Tables (M11/M01-owned) | Read | multiple Notetaking queries |
| `StudentCourseAccommodationRequest` | Table (M04-owned) | Read | `QueryStorageNotetakee` (joined directly — confirms the M04 eligibility dependency) |
| `common` | Table (ownership not confirmed this pass — likely M01/M03) | Read | `QueryStorageMatching` (legacy), via `c.email`/`c.assignedcounsellorpid`/etc. |

## UI entry points

Layout = `[NEEDS-HUMAN]` throughout (no `.aspx` markup in the decompile — code-behind only).

| Page/control | Role | Purpose |
|---|---|---|
| `user/NotetakingNotetakers/Login.aspx`, `profile.aspx`, `Default.aspx`, `help.aspx`, `err.aspx` | Notetaker | Login (shared `ClockWorkLoginControl`), profile edit, landing, help, generic error page. |
| `NotetakerApp.aspx` / `NotetakerAppNew.aspx` | Notetaker | Returning-notetaker course list (CW-M13-007) / new-notetaker signup wizard (CW-M13-001). |
| `AddCourse.aspx` | Notetaker | Register interest in an additional course (CW-M13-003). |
| `DontRequireNotetaker.aspx` / `NotetakerBecomeUnavailable.aspx` | Notetaker | Drop a course / mark self unavailable (CW-M13-004). |
| `NotesNotetaker.aspx` | Notetaker | Upload/manage lecture notes for a course (CW-M13-005). |
| `SampleNotesNotetaker.aspx` | Notetaker | Upload sample notes (CW-M13-006). |
| `Notetakingb.aspx` / `NotetakingB_nomenu.aspx` | Notetaker | Section master/landing pages. |
| `notetakererrcreate.aspx` | Notetaker | Error page specific to account-creation failure. |
| `SubmitComment.aspx` | Notetaker | Feedback/comment form. |
| `AdminTest.aspx` | Staff (admin) | DataSync diagnostic tool (CW-M13-016), not an approval screen. |
| `user/NotetakingStudents/Login.aspx`, `Default.aspx`, `help.aspx` | Student | Login, landing, help. |
| `courses.aspx` | Student | Student's per-course notetaker status list (CW-M13-009). |
| `ChooseNotetaker.aspx` | Student | Pick a notetaker from the potential list (CW-M13-010/011). |
| `notesStudent.aspx` | Student | Download lecture notes (CW-M13-013). |
| `DownloadHistory.aspx` | Student | Download history (CW-M13-013). |
| `NotetakerInfo.aspx` | Student | View assigned notetaker's info (subject to anonymization setting). |
| `SampleNotesStudent.aspx` | Student | View a notetaker's sample notes before choosing them. |
| `DontRequireNotetaker.aspx` | Student | Student-initiated "I don't need a notetaker" for a course. |
| `SubmitComment.aspx` | Student | Feedback/comment form. |
| **`Common.UI.Web.Notetaking.Controls.*`** (9 classes) | — | **Dead scaffold — not used by any page above.** |
| **`Common.UI.Web.Interpreters`** | — | **Empty project — no interpreter feature of any kind.** |
| `user/TutoringStudents/Login.aspx`, `Default.aspx`, `Help.aspx`, `TutoringStudents.aspx`(`_nomenu`) | Student | Login, landing, help, section master. |
| `TutoringStudents.aspx` search area / `ctrls/Tutoring/CtrlChooseCourseOrTutor` | Student | Search for a tutor (CW-M13-017). |
| `MyTutors.aspx` | Student | "My tutors" list (CW-M13-018). |
| `TutorProfile.aspx` / `ctrls/Tutoring/Tutee/FrmTutorProfileViewForStudent` | Student | View a tutor's profile before booking. |
| `book.aspx`, `Calendar.aspx`, `ConfirmBooking.aspx`, `TutorCalendarConfirmBooking.aspx` + `ctrls/Tutoring/Tutee/ScheduleAppointmentWizard/*` (3 controls) | Student | Booking wizard (CW-M13-019). |
| `agreement.aspx` | Student | Tutee confidentiality agreement (CW-M13-020). |
| `SubmitComment.aspx` | Student | Feedback form. |
| `user/TutoringTutors/Login.aspx`, `Default.aspx`, `WaitForApproval.aspx` | Tutor | Login, landing, pending-approval holding page. |
| `registration.aspx` / `app.aspx` | Tutor | New tutor registration / application (CW-M13-022). |
| `agreement.aspx` | Tutor | Tutor confidentiality agreement (CW-M13-020). |
| `bio.aspx` | Tutor | Bio/profile edit (CW-M13-024). |
| `availability.aspx`, `availabilityEdit.aspx`, `availabilityRemove.aspx` + `ctrls/Tutoring/Tutor/CtrlSelectedAvailabilityTime{Edit,View}` | Tutor | Availability management (CW-M13-023). |
| `TutorCalendar.aspx`, `TutorCalendarList.aspx` + `ctrls/Tutoring/Tutor/CtrlTutor{Calendar,ListCalendar}` | Tutor | Own appointment calendar (CW-M13-025). |
| `ctrls/Tutoring/Tutor/CtrlTutorMenu`, `TutorMenuItem.cs` | Tutor | Shared navigation chrome. |
| `ctrls/Tutoring/Tutee/CtrlSubmitCommentTutee`, `Tutor/CtrlSubmitCommentTutor` | Student, Tutor | Shared feedback-form controls. |
| `user/appt/TutorSchedule_Default/ConfirmBooking/Message/MyUpcomingAppts/NewUser/TutorMaster`, `user/test/TutorSchedule_MyUpcomingAppts2` | Student, Tutor | An older/parallel tutoring-appointment area under `user/appt` and `user/test`, not traced in depth this pass — `[NEEDS-HUMAN]` confirm whether still live or superseded by `TutoringStudents`/`TutoringTutors`. |
| `ctrls/Staff/Calendar/CtrlStaffCalendar` | Staff | Staff calendar control that also resolves tutor appointments (shared with M05/M06, not tutoring-specific). |
| (non-UI) `ClockWorkAPI/ServiceProviders/*`, `ClockWorkController/ServiceProvider.cs`, `ClockWorkWebAPI/ClockWorkAPIReplacement/ServiceProvider.cs` | — | Backing classes for the generic service-provider concept; only `ClockWorkController.ServiceProvider` was confirmed called (by `ChooseNotetaker.aspx`), the other two have no confirmed caller in this decompile. |

## Open questions `[NEEDS-HUMAN]`

1. Confirm with staff whether ASL/sign-language interpreting, real-time captioning, or any of the other
   `eServiceProviderType` values (`Teamer`, `Coach`, `Peer_assistant`, `Custom1-5`) are offered today through
   any mechanism at all (paper process, a WinForms screen not in this decompile, a spreadsheet) — the data
   model planned for them twice but no working business logic or UI was ever found for any of them.
   **Refined by Phase 4**: this is not just "no UI was found" — the one DB-level mechanism that could have
   supported matching a provider to a request at all (`ActiveServiceProvidersByCourse`/
   `AssignedServiceProvidersByCourse`/`sp_ServiceProviders_PotentialByCourseWithAssigned`) is generic across
   provider *type* (`@sptype`), so it would have worked for an interpreter/captioner/coach type exactly as
   well as for notetaking — but, per the "Key open question" section above, it has no reachable C# caller
   either, so this door was never actually open in production. **Is matching ever done manually for these
   other provider types (e.g. a case manager emailing an interpreter directly, with no record in Clockwork at
   all)?** That remains the live open question — the DB export answers "was there working automated matching
   anywhere" (no) but not "how does UVic/any institution actually arrange an interpreter today."
2. No staff-facing screen for approving a new notetaker/tutor application, or for managing the notetaker/tutor
   roster, was found anywhere in this module. Confirm whether this happens through a generic DynamicForms/
   per-student-data edit screen elsewhere (candidate: wherever `NOTETAKINGB_NotetakerApprovedForAllCoursesCid`/
   `TUTORING_TutorIsAuthorizedCid`-controlled fields get edited), through the WinForms desktop client not in
   this decompile, or not at all today.
3. Is the WinForms-era `ClockWorkAPI.ServiceProviders.*` tree (richest type enum, zero confirmed caller in
   this decompile) actually exercised by the undecompiled desktop client, or is it dead code left behind from
   an earlier product generation? Same question for `ClockWorkWebAPI.ClockWorkAPIReplacement.ServiceProvider`.
   **Sharpened by Phase 4**: `sp_ServiceProviders_PotentialByCourseWithAssigned` (2014-vintage, zero C#
   callers anywhere in this decompile, but a real working proc against the legacy tables) is a strong
   candidate for being called *directly* by this same undecompiled WinForms layer — confirm with staff
   whether a WinForms "match a provider to a request" screen exists/existed and, if so, whether it is still
   in use.
4. No confirmed scheduler wiring was found for the lecture-note deletion-purge operations
   (`DeleteAllNotesMarkedForDeletionTodayOrEarlier`) — confirm whether a Hangfire job (M20) actually calls
   these, or whether stale `NotetakerDocument` rows simply accumulate.
5. `user/appt/TutorSchedule_*` and `user/test/TutorSchedule_MyUpcomingAppts2` look like an older or parallel
   tutoring-appointment area, not reconciled with `TutoringStudents`/`TutoringTutors` in this pass — confirm
   whether it's dead/superseded or serves a distinct purpose (e.g. combined student/tutor "my upcoming
   appointments across all appointment types" view).
6. Confirm the exact ownership/ongoing use of the `common` table referenced by the legacy matching query
   (`c.email`, `c.assignedcounsellorpid`, `c.advisortitle`, etc.) — likely M01/M03 but not confirmed in this
   pass.
7. Screen layout for every page above is unknown (`.aspx` markup not in the decompile) — add all pages in the
   table above to the Phase 5 walkthrough checklist.
8. *(New, Phase 4)* `serviceproviderrequestshistory` exists live (same shape as `ServiceProviderRequests`,
   FK-linked to `ServiceProviders`) but has 0 rows and no C# reference anywhere. Is it populated by a database
   trigger not visible in a C#-only read (trigger definitions were not part of this export), a decommissioned
   batch job, or is it simply an unused provisioned-but-never-wired artifact? Low priority, but worth a
   one-line confirmation.
9. *(New, Phase 4)* `NotetakerDocument`/`NotetakerDocumentStudentDownloads` both have 0 rows in production,
   while `ServiceProviders`/`ServiceProviderRequests`/`ServiceProviderApplications(Courses)` have light but
   real usage (7–23 rows). Does this mean no institution using this database has ever actually had a
   notetaker upload notes through Clockwork (as opposed to e-mailing them, or using a different system), even
   though people clearly have signed up as notetakers and been requested/assigned? Worth confirming directly
   with staff — it changes the rebuild-scope calculus for the upload/download/sample-notes/soft-delete
   machinery (CW-M13-005/006/013/015) considerably if true.

## Pain points and improvement ideas

- **Five independent, overlapping representations of "service provider" exist simultaneously** (WinForms-era
  raw ADO, a legacy layered WCF model, a current layered WCF model, and two separate web-side static ADO
  helper classes), spanning what looks like three rewrite attempts, none of which replaced its predecessor
  cleanly — a rebuild should model this as *one* concept from the start (observation, confirmed by reading
  all five).
- **The current "SP"-model's entire generic CRUD/application/matching surface is unimplemented stub code**
  (`NotImplementedException` on essentially every manager method, and a WCF contract — `IServiceProviderMatching`
  — with literally zero operations), yet it has full WCF contracts, DAOs, and real working SQL for the one
  piece (`ServiceRequestManager`) that nothing calls — a large amount of apparently-complete-looking
  "coverage" that does nothing (observation).
- **The actual automatic service-provider-matching algorithm — the core idea the whole abstraction seems
  built around — was never implemented in either generation.** Every method whose name promises to find or
  propose a match throws `NotImplementedException`; only reading already-made assignments works
  (observation). **Confirmed one layer deeper by Phase 4**: the live database itself has no stored
  procedure/view/function that proposes or creates a match either — the closest it gets is a
  candidate-*listing* proc/function pair (`ActiveServiceProvidersByCourse`/`AssignedServiceProvidersByCourse`/
  `sp_ServiceProviders_PotentialByCourseWithAssigned`) that is itself unreachable from any C# path found (see
  "Key open question"). The matching algorithm isn't just unimplemented in the WCF layer — it doesn't exist,
  reachably, anywhere in this system.
- **Within Notetaking itself, the same data is fetched (at least) four different ways, not three as C#
  alone suggested**: the clean `INotetaking` WCF contract (fully implemented, e.g.
  `LoadMatchingNotetakersWithLectureNoteUploadsByCourse`), a raw-inline-SQL path in
  `ClockWorkWebAPI.QueryStorage` used by the notetaker's own course list, a *second*, different
  raw-inline-SQL path used by the student's "choose a notetaker" screen, and now a **fourth**,
  previously-unnamed path confirmed by the Phase 4 export: the stored procedure `sp_Notetaking_StudentNotes`,
  called directly by the student's "download notes" page — four independent code paths that could silently
  drift out of sync with each other over time (observation, strengthened by DB evidence).
- **A student-record merge updates the legacy `serviceproviderrequests` table from inside the *current*
  model's merge method**, instead of updating `sprequest` (its own table) — looks like an unfixed copy-paste
  from the legacy DAO, or further evidence the current schema was never populated with real data worth
  merging (observation; see Business rule 15). **Confirmed by Phase 4**: `sprequest` does not exist in the
  live database at all, so this was never fixable in production as written.
- **A previously-undocumented, FK-linked, fully-empty shadow table (`serviceproviderrequestshistory`)
  exists live with no C# reference anywhere** — found only via the Phase 4 live-schema export, not via any
  code path (observation; see Open question 8).
- **Despite extensive upload/download/sample-notes/soft-delete machinery, the live database shows zero
  lecture notes have ever actually been uploaded or downloaded** (`NotetakerDocument`/
  `NotetakerDocumentStudentDownloads` both 0 rows), even though the notetaker-identity/request side of the
  same feature has light real usage (7–23 rows across `ServiceProviders`/`ServiceProviderRequests`/
  `ServiceProviderApplications(Courses)`) — a concrete, DB-confirmed usage split worth factoring into
  rebuild-scope decisions (observation; see Open question 9).
- **`sp_Tutoring_TutorSearch` and `sp_Tutoring_AllTutors` test "is this tutor authorized" differently at the
  SQL level** — one checks the configured flag's *value*, the other only checks that a row *exists* for that
  control id — a small, concrete inconsistency only visible by reading both stored procedure bodies
  (observation; see Business rule 20).
- **`Common.UI.Web.Notetaking` is an entire abandoned control-library project** (9 byte-identical dead
  scaffold classes), pure dead weight in the codebase, mirroring the exact same mistake already found in
  `Common.UI.Web.Instructors.Controls` during M12 — worth checking whether this "scaffold a control library,
  then build the real thing as WebForms pages instead" pattern recurs in still more `Common.UI.Web.*`
  projects not yet reviewed (observation).
- **Lecture notes have their own bespoke soft-delete mechanism** (`NotetakerDocument.DeletionDate` plus
  dedicated mark/unmark/purge WCF operations) that duplicates, rather than reuses, the system-wide
  `MarkedForDeletion` engine documented for M21 (observation).
- **Tutor/tutee "active"/"authorized" status is a configurable-but-optional DynamicForms flag**: if the
  institution never configures `TUTORING_TutorIsAuthorizedCid`/`StudentIsAuthorizedCid`, every group-5
  member/every student is implicitly treated as authorized — an easy-to-miss "secure by configuration, not by
  default" gap (observation).
