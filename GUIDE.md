# Guide to this repository

This repository holds the decompiled source code for **Clockwork**, a university scheduling and
accommodation-management system built by TechnoPro, plus a large body of documentation (under
`FeatureMap/`) that explains what the code actually does. That documentation was produced by an AI
coding agent (Claude) reading the decompiled source directly, under a human's direction and review. This
guide explains how the repository is laid out, what's safe to ignore, and what Claude has actually done
to it.

**The single most important thing to know:** Claude has not changed, moved, or deleted a single line of
the decompiled application. Every folder you see outside `FeatureMap/` — `ClockWorkServer.*`,
`Common.*`, `ClockWorkWeb`, and the rest — is the original decompiled output, untouched. Everything
Claude produced is new documentation, and it all lives in `FeatureMap/` plus three files at this root
(`README.md`, this guide, and `QUESTIONS-FOR-HUMANS.md`).

## The two halves of this repository

1. **The decompiled application** (every top-level folder except `FeatureMap/`). This is Clockwork's
   actual source code, pulled out of its compiled assemblies. It's read-only material as far as this
   project is concerned — nobody has edited it, and the documentation project's own ground rules
   explicitly forbid touching it. Treat it the same way you'd treat any third-party codebase you're
   studying rather than authoring.
2. **`FeatureMap/`** — a from-scratch functional specification of Clockwork, written in plain language
   and built entirely by reading that source code (plus the live database schema and some production
   data exports a human ran and handed back). This is the actual deliverable. See
   [`README.md`](README.md) for a tour of what's inside it and what order to read things in.

## Where to start

- **[`README.md`](README.md)** — the front door. What to read first, what the evidence/severity/priority
  tags mean, and what you can skip.
- **[`QUESTIONS-FOR-HUMANS.md`](QUESTIONS-FOR-HUMANS.md)** — 181 things the code couldn't answer, meant
  to be handed to someone who actually knows Clockwork (UVic staff or TechnoPro).
- **This file** — how the project unfolded and what's changed, if you want the history rather than just
  the current state.

## Why this exists

The code behind Clockwork is large (over 250 first- and third-party folders) and, like most long-lived
enterprise software, nobody has a complete, up-to-date picture of everything it does — which features are
actually used, which are dormant, where the rough edges are. The goal of the `FeatureMap/` project is to
produce that picture from the ground up, with every claim traceable back to a specific line of code, a
database row count, or a named screen — so that a future rebuild can deliberately decide what to keep,
fix, or drop, instead of guessing.

Everything in `FeatureMap/` is tagged by how it was established:

- **`[CODE]`** — confirmed by directly reading the decompiled source, the live database schema, or a
  config file.
- **`[INFERRED]`** — a reasonable conclusion from naming or structure, but not directly traced.
- **`[NEEDS-HUMAN]`** — can't be settled from code or data at all. These are what fill
  `QUESTIONS-FOR-HUMANS.md`.

## What Claude has actually done, session by session

The short version: read the entire decompiled codebase, wrote a complete functional specification of it
module by module, had that specification independently re-checked twice, then ran two dedicated passes
looking specifically for bugs and for things that need a human to answer. No application code was written
or changed at any point — this was a reading and documentation exercise from start to finish.

The longer version, condensed from the project's own session log (`FeatureMap/PROGRESS.md`):

- **Session 1 — first full pass.** Classified every one of the ~255 code folders, catalogued all of
  Clockwork's data domains, and split the application into 23 functional modules (things like
  accommodations, appointments, test/exam booking, workshops, billing). Wrote one detailed file per
  module — 765 individual features catalogued in total — plus 8 "cross-cutting" write-ups for concerns
  that span many modules at once (authentication, permissions, jobs/scheduling, notifications,
  integrations, auditing, multi-tenancy, reporting). Headline discoveries at this stage: Clockwork
  enforces permissions through **10 separate, mostly uncoordinated mechanisms** rather than one central
  system; it has **4 different settings/configuration stores**; and it's built to run **one institution
  per deployment**, not multiple institutions sharing one install.
- **Session 2 — grounding it in real data.** A human ran a set of read-only SQL scripts Claude had
  prepared against UVic's actual live database and shared the results back. Claude used that data to
  settle a long list of "is this feature actually used?" questions with real row counts and
  last-modified dates instead of guesswork, and corrected the module write-ups accordingly. This is also
  where a live security issue was first spotted: a permission check controlling instructor course access
  had been silently disabled in the live database since October 2026.
- **Session 3 — rounding out the picture.** Finished documenting all 235 screens/entry points and typical
  user journeys by role, then wrote the higher-level summary documents: a plain-language capability
  overview, a draft of what a rebuild should keep/fix/drop, a running list of improvement opportunities,
  and the full feature catalog. A separate, independent check of the whole map at this point found 100%
  coverage of the application's data types and ~98%+ coverage of its service operations, with a 30-item
  spot check confirming every sampled claim was accurate.
- **Session 4 — the first bug hunt and open-questions list.** At the user's request, Claude went back
  through the whole codebase a second time with a narrower, sharper focus: trace every reference to a
  shared piece of code all the way down to what it actually does, rather than trusting that a function
  call does what its name suggests. This produced the first version of the bug register (280 specific,
  cited defects) and the open-questions register (the predecessor to today's 181-question list).
  Highlights included a hardcoded encryption key shared by every installation, a missing configuration
  value that crashes the server with no useful error, and a booking tool that can double-book a room
  under normal use.
- **Session 5 — checking session 4's work.** A second, independent pass re-verified every new bug found
  in session 4 from scratch, with no knowledge of how the first pass reached its conclusions. Result:
  nothing was made up or mislocated — a handful of findings got small wording corrections, none were
  retracted.
- **Session 6 — checking everything else.** The user asked to double-check the entire project, not just
  the newest findings. Claude re-verified all of the originally-documented bugs too (176 of them) and
  scaled the same spot-check process up to cover essentially every factual claim in every file. The
  single biggest correction: three different files had concluded Clockwork's software-licensing checks
  were "declared but never actually enforced." That conclusion was wrong — re-reading the code directly
  showed the licensing checks are real and do run, gating over two dozen pages and capping how many
  people can be logged in at once. (Only one, unrelated license check turned out to be a genuine
  do-nothing stub.) This session also added the severity ratings (Critical/High/Medium/Low) to every bug
  and the priority ratings (Blocking/High/Medium/Low) to every open question, so a reader knows where to
  look first in either list.
- **Session 7 — catching a loose end.** While figuring out what to hand to a subject-matter expert,
  Claude re-checked the summary documents for internal consistency and found that two of session 6's
  corrections — the licensing fix above, and a smaller one about how many operations a particular service
  contract exposes — had been fixed in most places but missed in a few others, including one document
  that was still telling a future rebuild team to "drop" the licensing checks as dead weight. All five
  stale spots were fixed.
- **Today — making this easier to actually use.** Added this guide, pulled the open-questions list out
  into its own plain-language file (`QUESTIONS-FOR-HUMANS.md`), and moved the project's front-door
  README up to the repository root so it's the first thing anyone sees here.

## A note on how seriously to take any of this

Every factual claim in `FeatureMap/` has been checked at least once, and the two big registers (bugs and
open questions) have each been independently re-verified by a separate pass with no memory of how the
original conclusion was reached. That's a real, demonstrated level of rigor — but it's still a single AI
system reading code without running it, and the session log above is deliberately candid about every
correction found along the way, including in this most recent session. Treat specific numbers and claims
as "verified against the code as of the date in `FeatureMap/PROGRESS.md`," not as infallible, and treat
anything tagged `[NEEDS-HUMAN]` as genuinely open until someone — you — answers it.
