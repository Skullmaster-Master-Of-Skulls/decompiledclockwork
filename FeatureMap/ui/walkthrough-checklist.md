# Walkthrough checklist (Phase 5)

A checklist for a human to work through on a **TEST instance only**, one test account per role, to capture
what the decompiled code cannot show: actual page layout, which fields are visible, and anything present on
screen that no module file or `ui/screen-inventory.md` row accounts for. This is the plan's explicit
mitigation for ground rule 8 ("don't guess UI layout") — the `.aspx`/`.cshtml` markup and JavaScript are not
in the DLLs, so every row in the screen inventory is layout-`[NEEDS-HUMAN]` regardless of how confidently
its *behaviour* is documented.

**For each screen below:** navigate to it with the matching test account, then record:
1. A screenshot.
2. The fields/controls actually shown (compare against the module file's Data model/Business rules —
   note any field that's visible but undocumented, or documented but not actually shown).
3. Anything on screen not traceable to any code evidence (a button, a message, a help link).
4. Whether the screen is reachable at all today (several rows below are marked **confirmed dead/unreachable
   in code** — worth a quick check that nothing else routes to them in practice, e.g. via a bookmark or an
   old link).

Work one role section at a time; each section is one test-account login. Cross off (or annotate) each row
as it's completed — this becomes `verification-log.md`-style ground truth once filled in.

## Section 1 — Student (general self-service portal)

- [ ] Login (`ClockWorkLoginControl` / `logins.aspx` / `LoginSelect.aspx`) — M01
- [ ] Self-registration courses list (`user/SelfRegC/courses.aspx`) — M04/M11
- [ ] Accommodation self-reg request form (`user/SelfRegC/request.aspx` + `CtrlAccommodationRequestGroup`) — M04
- [ ] Accommodation letter view/download (`user/test/AccommodationsLetter(s).aspx`, `user/misc/StudentLetters.aspx`) — M17
- [ ] Test-booking landing (`user/test/user_test_Default.aspx`) — M08
- [ ] Midterm booking wizard (`user/test/user_test_book.aspx`, 8 steps) — M08
- [ ] Final-exam booking wizard (`user/test/user_test_bookexam.aspx` / `bookexam2.aspx` / `bookexams.aspx`) — M08
- [ ] Calendar/appointment self-booking (`user/appt/user_appt_book.aspx`, `bookfrm.aspx`) — M05
- [ ] My upcoming appointments / waitlist self-remove (`ctrls/MyUpcomingAppointmentsControl`) — M05
- [ ] Workshops browse/book (`user/workshop2/workshops.aspx`, `workshopbook.aspx`) — M07
- [ ] Workshop self-register new account (`user/workshop2/Newuser.aspx`) — M07
- [ ] Student files upload/list (`user/student/files.aspx`, `filesupload.ashx`) — M03
- [ ] Required Session Form interstitial (`user/student/ReqForm.aspx`) — M03
- [ ] Alternative-format catalog search/request/cart (`AlternateFormatHomeController`, `StudentRequestsController`, `PendingRequestsCartController`) — M14
- [ ] Alt-Format confidentiality agreement (`StudentConfidentialityAgreementController`) — M03/M14
- [ ] Alt-Format "My Files" (`StudentFilesController`) — M14
- [ ] Notetaking: course status / choose notetaker / download notes (`user/NotetakingStudents/*`) — M13
- [ ] Tutoring: search tutor / my tutors / book (`user/TutoringStudents/*`) — M13
- [ ] Intake self-registration (`user/Intake/user_Intake_register.aspx`) — M03
- [ ] Online Forms list + submission (`user/Forms/FormList.aspx`, `Form.aspx`) — M16
- [ ] Survey submission (`user/survey/survey.aspx`) — M16
- [ ] Legacy Form A/B/C (`user/Forms/FormA.aspx` etc., if reachable) — M16

## Section 2 — Veteran student (separate login/skin)

- [ ] Veterans login (`user/vet/Login.aspx`) — M15
- [ ] Task checklist landing (`user/vet/Default.aspx` + `CtrlTaskCheckList`) — M15
- [ ] Register (`user/vet/register.aspx`) — M15
- [ ] Benefit-request form (`user/vet/ben.aspx`) — M15
- [ ] Agreement/consent (`user/vet/agreement.aspx`) — M15
- [ ] Change-in-benefit request + history (`user/vet/benchange.aspx`, `CtrlVetChangeInRequestSummary`) — M15
- [ ] Dashboard card for veteran applications (confirm whether it ever shows real data — code says it's
  always empty) — M15

## Section 3 — Instructor / Alternate contact (separate login/skin)

- [ ] Instructor login (`user/instructor/Login.aspx`) — M12
- [ ] Landing/help page (`DefaultAuth.aspx`) — M12
- [ ] Legacy password change (`ChangePwd.aspx`) — confirm whether this visibly does anything (code says the
  read path is hard-disabled) — M12
- [ ] Own courses list (`courses.aspx`) — M12
- [ ] Students-in-course + letter list (`istudent.aspx`, `letters.aspx`) — M12
- [ ] View accommodation letter (PDF: `iletter.aspx`; HTML: `ilettercontent.aspx`) + acknowledgement control — M12/M17
- [ ] Create/edit class test + upload exam file (`ExamUpload.aspx` + `CtrlInstructorExamUpload`) — M08/M12
- [ ] Previously uploaded exams list (`UploadedExams.aspx`) — M08/M12
- [ ] Final-exam "request mode" wizard (`FinalExamUploadChooseCourse.aspx`, `FinalExamUpload.aspx`) — M12

## Section 4 — Accessibility-office staff (the dominant internal role)

- [ ] Staff login — M01
- [ ] Main staff calendar (`CtrlStaffCalendar`) + appointment edit panel — M05
- [ ] List-view calendar alternative (`CtrlStaffCalendarListView`) — M05
- [ ] Staff exam-management grids — **confirm whether these are reachable at all**: code shows two of them
  (`Bookings` full/small view, `ClassTestDefinitions` view) call stored procedures **confirmed absent from
  the live database**; if a screen for this exists it would error — M08
- [ ] Unbooked-students worklist / final-exams nag list (CW-M08-033/034/039) — M08
- [ ] Case management — confirm this is the WinForms desktop dialog (`CaseDetail`), not a web screen — M03
- [ ] Accommodation request approve/deny worklist — **confirm whether this screen exists at all**; no web
  or desktop UI caller was found in code for `UpdateRequestStatus` — M04
- [ ] Staff drop-list ("caseload") bulk reassignment tool — confirm location (web/desktop/doesn't exist) — M03/M16
- [ ] Report builder / report runner — confirm whether staff use the WinForms tool, the one web admin page
  (`admin_settings_report.aspx`), or both — M18
- [ ] Online Form / Survey submission triage queue — confirm location — M16
- [ ] Session-notes trainee/supervisor approval screen — confirm whether this exists anywhere — M16
- [ ] Notetaking/tutoring staff-facing approval or roster screens — confirm location (code found none) — M13
- [ ] Alt-Format staff job/volunteer/vendor/publisher screens — confirm whether these exist anywhere — M14
- [ ] Inventory (equipment loan) management screens — confirm location; live data proves *someone* manages
  this today even though no code-level UI was found — M14
- [ ] Veteran benefit counselor/administrator review screen — confirm location — M15

## Section 5 — Notetaker (separate login)

- [ ] Login / profile (`user/NotetakingNotetakers/Login.aspx`, `profile.aspx`) — M13
- [ ] Signup wizard (`NotetakerApp.aspx`/`NotetakerAppNew.aspx`) — M13
- [ ] Course list + add/drop course (`AddCourse.aspx`, `DontRequireNotetaker.aspx`) — M13
- [ ] Upload lecture notes / sample notes (`NotesNotetaker.aspx`, `SampleNotesNotetaker.aspx`) — confirm
  whether upload actually works; live data shows **zero notes ever uploaded** — M13

## Section 6 — Tutor (separate login)

- [ ] Login / registration / pending-approval (`user/TutoringTutors/Login.aspx`, `registration.aspx`,
  `WaitForApproval.aspx`) — M13
- [ ] Set/remove availability (`availability.aspx`, `availabilityRemove.aspx`) — M06/M13
- [ ] Own calendar (`TutorCalendar.aspx`, `TutorCalendarList.aspx`) — M13
- [ ] Bio/profile (`bio.aspx`) — M13
- [ ] Confidentiality agreement (`agreement.aspx`) — M13

## Section 7 — Admin / IT

- [ ] Local-only install/connectivity diagnostic console (`admin_settings_InstallCheck.aspx`, must be run
  from the server box itself) — M22
- [ ] Cache-reset page (`admin_settings_update.aspx`) — M22
- [ ] Ad hoc report-runner admin page (`admin_settings_report.aspx`) — M18/M22
- [ ] Settings/AppSetting catalog editor, license import, job administration — **confirm these exist only
  in the WinForms desktop client** (no web equivalent found in code) — M02/M20/M22

## Section 8 — Prospective / anonymous / external (no normal login)

- [ ] Public intake self-registration (`user/Intake/register.aspx`) — M03
- [ ] Workshop self-registration for a new account (`user/workshop2/Newuser.aspx`) — M07
- [ ] Anonymous/public Online Form or Survey submission (if the institution has any configured without a
  login requirement) — M16
- [ ] External hashed-link accommodation letter download (needs a real emailed link to test) — M04/M17
- [ ] `Areas/ExternalAccess/.../ExtAccommodationSingleLetterController` — purpose not confirmed in code at
  all; worth opening with a sample link if one can be generated — M04

## Section 9 — Screens/features with no code-level UI found anywhere (existence check, not a walkthrough)

These have no `.aspx`/controller/WinForms caller in the decompile at all. For each, the goal isn't a
screenshot — it's a yes/no answer: **does this exist somewhere (desktop client, a tool not in this
decompile, or genuinely nowhere)?**

- [ ] Admin people/group management screen (`IAdminPeople`/`IAdminGroup`) — M01
- [ ] Permission/setting editor beyond the WinForms tool — M02
- [ ] `ICases` web UI — M03
- [ ] Student-files staff review queue — M03
- [ ] Accommodation request approve/deny screen — M04
- [ ] Room/Seat seating-chart management — M06
- [ ] Workshop "Path A" staff management screens — M07
- [ ] Staff exam-management grids (confirm reachability given the dropped stored procedures) — M08
- [ ] Any screen for `AlertTrigger`, staff IM/chat, personal task list (desktop-client features) — M09
- [ ] Any calendar-sync configuration screen beyond the generic settings editor — M10
- [ ] Alternate-contact and Department management screens — M11
- [ ] Final-exam "request mode" staff-side review — M12
- [ ] Service-provider roster/application management (current SP model) — M13
- [ ] Alt-Format staff job/volunteer/vendor/publisher screens; Inventory management (both roles) — M14
- [ ] Veteran benefit counselor/administrator review screen; Vets chapter-catalog admin — M15
- [ ] Custom Forms designer; Workflows engine; session-notes approval screen — M16
- [ ] Template authoring screen; email-history viewer — M17
- [ ] Report-builder desktop tool (confirm it's the one actually used) — M18
- [ ] Any UI for `IDataMigration`, `MergeDuplicateCoursesManager`, `IUnivDataAccess` — M19
- [ ] `ClockWorkServerJob` administration screen of any kind — M20
- [ ] `ClockWorkAudit` runner; Snapshot export/restore; `MarkedForDeletion` admin — M21
- [ ] Setting/AppSetting catalog editor, license import, server connection info editor — M22
- [ ] Anything at all for Billing/Invoicing — M23 (expected answer: does not exist anywhere, including the
  live database schema)
