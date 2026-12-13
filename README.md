# Clockwork Feature Map

An evidence-backed functional specification of Clockwork (vendor: TechnoPro), reverse-engineered from
its decompiled source — covering *what it does*, not *how its code is written* — so that a new
university scheduling and accommodation system can be designed to match and improve on it. Produced by
an AI coding agent (Claude) working directly from the decompiled `.cs` source, live database schema, and
production data exports, under human review.

This file is the map's front door: what to read first, what the tags mean, and what you can safely skip.
For a narrative walkthrough of the whole repository and a plain-language changelog of what's been done
here, see **[`GUIDE.md`](GUIDE.md)**.

## Start here, in order

1. **[`FeatureMap/synthesis/capability-overview.md`](FeatureMap/synthesis/capability-overview.md)** —
   plain-language tour of everything Clockwork does, written for stakeholders who don't need the
   module-by-module evidence trail. Read this first for the 10-minute version.
2. **[`QUESTIONS-FOR-HUMANS.md`](QUESTIONS-FOR-HUMANS.md)** — 181 open questions that only a human can
   answer, because the answer isn't in the code (how staff actually use a feature, whether a behavior is
   intentional, institutional history). **This is the main thing we need from a subject-matter expert.**
   It's tagged by priority (see below) — start with the 3 items tagged `[BLOCKING]`. A denser version
   with full source citations for every item lives at
   [`FeatureMap/synthesis/needs-human-register.md`](FeatureMap/synthesis/needs-human-register.md), if
   you need to trace a specific question back to its exact evidence.
3. **[`FeatureMap/synthesis/rebuild-scope-draft.md`](FeatureMap/synthesis/rebuild-scope-draft.md)** —
   draft keep/fix/drop recommendations per module, for anyone weighing what a rebuild should carry
   forward.
4. **[`FeatureMap/synthesis/improvement-opportunities.md`](FeatureMap/synthesis/improvement-opportunities.md)**
   — things noticed along the way that aren't bugs exactly, but look worth improving in a rebuild.
5. **[`FeatureMap/synthesis/bug-register.md`](FeatureMap/synthesis/bug-register.md)** — 281 concrete
   defects found in the code, severity-tagged. Technical and code-citation-heavy; bring this in only if
   whoever's reading is also triaging at the code level (see "Who to ask," below).

One more synthesis file,
**[`FeatureMap/synthesis/feature-catalog.md`](FeatureMap/synthesis/feature-catalog.md)**, is a single
765-row table of every feature across all 23 modules with a usage signal (used heavily / used lightly /
unused / unknown) for each. It's not meant to be read start to end — use it to look up a specific feature
or to see usage signals at a glance.

## How to read the tags

Three different tagging systems show up across these documents — they answer different questions:

- **Evidence tags** (`[CODE]` / `[INFERRED]` / `[NEEDS-HUMAN]`), used throughout every document: how
  confident the claim is. `[CODE]` = read directly in the decompiled source, live schema, or config.
  `[INFERRED]` = reasoned from naming/structure but not directly traced. `[NEEDS-HUMAN]` = can't be
  determined from code at all; these feed `QUESTIONS-FOR-HUMANS.md`.
- **Bug severity** (`[CRITICAL]` / `[HIGH]` / `[MEDIUM]` / `[LOW]`), in `bug-register.md` only: how bad
  the bug is *if it fires*, judged against the code as it stands today.
- **Question priority** (`[BLOCKING]` / `[HIGH]` / `[MEDIUM]` / `[LOW]` / `[RESOLVED]`), in
  `needs-human-register.md` only: how urgent or valuable it is to go *ask* the question — a different
  axis from severity. Answer `[BLOCKING]` and `[HIGH]` items first regardless of where else you start.

Both the severity and priority scales are one reader's calibrated judgment call, documented as such in
each file's own key section — treat relative ordering (is A worse/more urgent than B) as more reliable
than the absolute label on any single entry.

## Who to ask

The questions in `QUESTIONS-FOR-HUMANS.md` are a mix of two audiences, and the register doesn't yet
label which is which for every entry:

- **Institutional/operational** — people who use or administer Clockwork day to day (e.g. "is the
  WinForms desktop client still installed and used," "which SSO modes actually run today"). UVic staff
  would know these.
- **Vendor/technical** — questions about why the code behaves a certain way (e.g. "was a specific
  permission regression intentional"). TechnoPro, or whoever maintained the original code, would know
  these.

A handful of entries call this out explicitly in their own text (e.g. "is TechnoPro or local staff the
right one to ask"); most don't yet. If you're routing this register to more than one person, it's worth
splitting it by audience first — ask and we can do that pass.

## What's here but not in the "start here" list

`FeatureMap/modules/M01`–`M23` (23 files) and `FeatureMap/cross-cutting/*.md` (8 files:
`audit-and-retention`, `auth`, `integrations`, `jobs`, `multi-tenancy-and-deployment`, `notifications`,
`permissions-model`, `reports-engine`) are the underlying evidence trail every synthesis document is
built from — one deep, citation-heavy file per module or cross-cutting concern. Not meant for a first
read; use them to verify a specific claim (every synthesis doc's claims cite back to these by module ID)
or to go deep on one area.

`FeatureMap/data-model/erd.md`, `FeatureMap/db-objects-referenced.md`, and
`FeatureMap/settings-catalog.md` are reference material for the schema and configuration surface.
`FeatureMap/data-model/db-export/README.md` is a narrower readme scoped just to the raw database export
files in that folder, not this project as a whole.

`FeatureMap/ui/*.md` covers screen inventory, role-based journeys, and a walkthrough checklist — useful
if you're validating UI behavior that couldn't be confirmed from code alone (the decompiled project has
no `.aspx`/`.cshtml` markup, only code-behind).

## What's excluded entirely

`FeatureMap/PROGRESS.md`, `CLOCKWORK_FEATURE_MAP_PLAN.md` (this project's internal plan — see
[`GUIDE.md`](GUIDE.md) instead for the human-readable version of what it describes),
`FeatureMap/coverage-report.md`, `FeatureMap/verification-log.md`, and `FeatureMap/_tmp/*` are this
project's own internal process and QA record — how the map was built and checked, not findings about
Clockwork. Not useful outside the team producing this map; skip them.

## Status

As of session 7 (2026-12-10): all 23 modules mapped and re-verified, 281 entries in the bug register
(6 Critical, 44 High, 97 Medium, 134 Low), 181 open questions logged in `QUESTIONS-FOR-HUMANS.md`
(3 Blocking, 29 High, 59 Medium, 89 Low, 1 Resolved). See [`GUIDE.md`](GUIDE.md) for a readable
changelog, or [`FeatureMap/PROGRESS.md`](FeatureMap/PROGRESS.md) for the full session-by-session detail
behind how this was produced and checked.
