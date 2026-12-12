# Capability overview (Phase 7)

A plain-language summary of everything Clockwork does today, for stakeholders who don't need the
module-by-module evidence trail (see `FeatureMap/modules/Mxx-*.md` and `synthesis/feature-catalog.md` for
that). Clockwork is a disability-services and student-accommodations management system built for higher
education, serving UVic specifically in this deployment. It coordinates five groups of people — students
with accommodation needs, the accessibility-office staff who manage their cases, course instructors, a set
of support-service providers (notetakers, tutors), and IT/platform administrators — around one core job:
making sure a student's documented accommodations actually get applied, on time, to the courses, tests, and
exams they're registered for.

## What it actually does, by area

**Identity and accounts.** Everyone — students, staff, instructors, notetakers, tutors, veterans — logs in
through one shared engine that can speak nine different authentication protocols (native password, LDAP/AD,
CAS, Shibboleth, ADFS, PortalGuard, a custom hash-token scheme, and two more), so the system adapts to
whatever single-sign-on the institution already runs rather than forcing its own. Student and staff accounts,
course rosters, and registrations are mostly **not typed in by hand** — a nightly sync pulls them from the
university's student-information system, and the handful of self-registration portals (workshops, tutoring,
intake) trigger an immediate version of the same sync for a new person.

**Accommodations — the core of the product.** Staff define what accommodations a student has (extra time,
separate room, assistive technology, and dozens more), either as a standing template or per course. Students
can self-register their accommodations for a specific course online; the system runs an automatic
approve/send-back/escalate decision and, when approved, emails the instructor a secure link to a formatted
letter. Every accommodation type is actually a configurable form field under the hood — the same generic
"dynamic forms" engine the rest of the system reuses for intake forms, veteran applications, and surveys.

**Scheduling.** A full staff calendar (create, edit, cancel, recur, room-assign, point-of-contact logging)
underlies everything else that involves an appointment: counselling meetings, workshops, tutoring sessions,
and proctored tests/exams. Students can self-book into configured time "channels," subject to a pluggable
rule engine (double-booking checks, no-show limits, date/time windows) that every booking path — general
appointments, workshops, tutoring — shares.

**Test and exam booking.** The single most elaborate subsystem: an automated booking engine finds a room
and time slot for a student's test or exam, automatically computing the right amount of extra time and
break time from their accommodations, checking room/seat availability, and avoiding conflicts — the kind of
multi-constraint scheduling problem that would otherwise take a staff member real time to solve by hand.
Instructors upload the actual exam file and class-test details through their own portal; staff proctor from
scheduling/worklist screens.

**Reports and data integration.** A general-purpose, staff-configurable reporting engine doubles as the
system's extensibility mechanism: a report can run SQL, run arbitrary C#, send batch emails, sync data with
the university's SIS, or feed another module — several modules (test booking, service providers, alt
format, data sync itself) are built by pointing a setting at a report id rather than writing new code. This
is also how Clockwork talks to the outside world at all: there is no separate "integration layer" in active
use — the Reports engine *is* the integration layer.

**Support services.** Notetaking (matching a student who can't take their own notes with a notetaker who
uploads them) and tutoring (searching for and booking a tutor through the same scheduling engine as everyone
else) are both live, lightly-used features with their own self-service portals and logins. An equivalent
feature for sign-language/live-captioning interpreters was designed into the data model from the start but
never built.

**Alternative-format materials and equipment.** Students can request course materials in an accessible
format (large print, audio, braille) through a catalog-and-cart self-service portal; a parallel feature
manages equipment inventory and loans (assistive devices, recording equipment). Both are fully built, but
the Phase 4 database export shows the opposite usage pattern for each: the materials-request side is the
most elaborately engineered sub-system in the entire codebase and shows essentially zero real use, while
equipment-loan management shows real, recently-updated data despite having no screen anywhere in this
decompile — it's evidently run through a desktop tool not included in it.

**Veterans benefits.** A seven-step wizard walks a student veteran through registering, selecting a VA
benefit chapter, submitting a benefit request, and getting it reviewed by a counselor and then an
administrator. The institution also built — but never connected — a second, architecturally cleaner version
of this entire flow.

**Calendar sync, notifications, and messaging.** Clockwork can two-way sync a staff member's appointments
with their Exchange or Google calendar; the Phase 4 export shows this ran in earnest for years and then went
completely dormant around September 2020. A reminder/alert/internal-messaging subsystem exists end-to-end in
the data model but has no working delivery path in this decompile — notifications, in practice, mostly
travel as ordinary email through the mail-merge engine instead.

**Jobs, platform, and administration.** A background job scheduler (Hangfire-based, with an older Windows
Task Scheduler predecessor still partly in use) runs the nightly data sync, email-reminder batches, and
maintenance tasks. Administration — settings, permissions, licensing, software updates, server
configuration — is managed almost entirely through a Windows desktop client that is not included in this
decompile; the web portal has only a handful of narrow, locally-gated administrative pages.

**Billing.** A billing/invoicing data model was designed (invoices, payments, tax rules) but was never
implemented at any layer — no working code, no database tables, nothing an institution could actually use.

## Who uses what

| Role | What they do in Clockwork |
|---|---|
| Student | Requests accommodations, registers for courses (via sync), books tests/exams/appointments/workshops/tutoring, requests alt-format materials, manages veteran benefits, uploads/downloads files |
| Instructor / Alternate contact | Views rosters and accommodation letters, acknowledges them, uploads exam files, (rarely) proposes final-exam dates |
| Accessibility-office staff | The system's primary operator: manages cases, accommodations, bookings, reports, and most of the day-to-day configuration |
| Notetaker / Tutor | Self-service portals for signing up, managing availability, and delivering their respective service |
| Veteran benefit counselor / Administrator | Reviews and approves veteran benefit applications |
| IT / platform admin | Configures settings, permissions, licensing, and server infrastructure — mostly through the desktop client |
| System (background jobs) | Runs the nightly SIS sync, scheduled reports, and (historically) the calendar sync |

## The honest caveat

A sizeable fraction of what's described above as "built" is **not what's actually running in production**.
Repeatedly across this review (15+ of 23 modules), a fully-engineered, modern version of a feature exists in
the code with no confirmed caller, while an older, simpler, or more direct implementation is what students
and staff actually touch. See `synthesis/improvement-opportunities.md` for the full breakdown — the short
version is: trust the code path with a confirmed live UI caller or confirmed live database activity, not the
one that merely looks architecturally "correct."
