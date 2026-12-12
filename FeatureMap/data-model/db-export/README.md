# DB Export Results — drop files here

Save the results of running `../export-queries.sql` (against the live Clockwork SQL Server database, with
a read-only account if available) as files in this folder. Suggested names, matching the query numbering:

- `01-tables-and-columns.csv`
- `02-primary-keys.csv` / `02-foreign-keys.csv`
- `03-indexes.csv`
- `04-all-procedures-views-functions.csv`
- `05-object-definitions.txt` (or split per object if the full dump is too large for one file/export)
- `06-row-counts.csv`
- `07-last-modified-dates.csv`
- `08a` through `08i` — the targeted checks, one file each or combined into `08-targeted-checks.csv`

Once these exist, tell the agent to resume Phase 4 step 3 (build the ERD, map entities to tables, fold any
DB-sourced business logic found in stored procedures back into the relevant module files) and Phase 7
(the usage-signal-based rebuild-scope draft depends on the row counts and last-modified dates here).
