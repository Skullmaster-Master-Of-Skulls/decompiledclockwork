/* ============================================================================
   Clockwork Feature Map — Phase 4 export queries
   ============================================================================
   Purpose: reconstruct the live database schema and get usage signals (row
   counts, last-modified dates) to confirm which features found in code are
   actually used, lightly used, or unused at this institution.

   SAFETY: every query below is READ-ONLY (SELECT only — no INSERT/UPDATE/
   DELETE/DDL). Run these against the live Clockwork SQL Server database with
   a read-only account if one is available. Nothing here modifies data.

   HOW TO RUN: execute each numbered section separately (SSMS "Results to
   Grid", or sqlcmd with -o to a file). Save each result as its own file
   under FeatureMap/data-model/db-export/, e.g.:
     01-tables-and-columns.csv
     02-foreign-keys.csv
     03-indexes.csv
     04-all-procedures-views-functions.csv
     05-object-definitions.txt          (or split per object if huge)
     06-row-counts.csv
     07-last-modified-dates.csv
     08-targeted-checks.csv
   Then tell the agent to resume Phase 4 step 3 (ERD + entity<->table mapping,
   folding DB-sourced business logic back into the module files).

   If a query times out on a huge table (`AppointmentsReminder_Notification`,
   `AppointmentLog`-adjacent archive tables, etc.), that itself is useful
   signal — note it rather than killing the whole run.
   ============================================================================ */


/* ----------------------------------------------------------------------------
   1. Full schema dump: every table and its columns
   ---------------------------------------------------------------------------- */
SELECT
    s.name  AS schema_name,
    t.name  AS table_name,
    c.column_id,
    c.name  AS column_name,
    ty.name AS data_type,
    c.max_length,
    c.precision,
    c.scale,
    c.is_nullable,
    c.is_identity,
    dc.definition AS default_value
FROM sys.tables t
JOIN sys.schemas s   ON s.schema_id = t.schema_id
JOIN sys.columns c   ON c.object_id = t.object_id
JOIN sys.types ty     ON ty.user_type_id = c.user_type_id
LEFT JOIN sys.default_constraints dc ON dc.object_id = c.default_object_id
ORDER BY s.name, t.name, c.column_id;


/* ----------------------------------------------------------------------------
   2. Primary keys and foreign keys (relationships — the real ER diagram)
   ---------------------------------------------------------------------------- */
-- Primary keys
SELECT
    s.name AS schema_name,
    t.name AS table_name,
    i.name AS pk_name,
    c.name AS column_name,
    ic.key_ordinal
FROM sys.indexes i
JOIN sys.tables t  ON t.object_id = i.object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE i.is_primary_key = 1
ORDER BY s.name, t.name, ic.key_ordinal;

-- Foreign keys
SELECT
    fk.name AS fk_name,
    sp.name AS parent_schema, tp.name AS parent_table, cp.name AS parent_column,
    sr.name AS ref_schema,    tr.name AS ref_table,    cr.name AS ref_column,
    fk.delete_referential_action_desc,
    fk.update_referential_action_desc
FROM sys.foreign_keys fk
JOIN sys.foreign_key_columns fkc ON fkc.constraint_object_id = fk.object_id
JOIN sys.tables  tp ON tp.object_id = fk.parent_object_id
JOIN sys.schemas sp ON sp.schema_id = tp.schema_id
JOIN sys.columns cp ON cp.object_id = tp.object_id AND cp.column_id = fkc.parent_column_id
JOIN sys.tables  tr ON tr.object_id = fk.referenced_object_id
JOIN sys.schemas sr ON sr.schema_id = tr.schema_id
JOIN sys.columns cr ON cr.object_id = tr.object_id AND cr.column_id = fkc.referenced_column_id
ORDER BY parent_schema, parent_table;

-- Note: many Clockwork tables appear (from code evidence) to link by convention
-- (e.g. a `personid` column with no declared FK) rather than declared constraints.
-- A near-empty foreign-key result here would confirm that — itself useful signal
-- for the ERD step and for a rebuild's data-integrity design.


/* ----------------------------------------------------------------------------
   3. Indexes (for understanding query-pattern intent, and spotting missing
      indexes on the large archive/log tables flagged in Phase 2)
   ---------------------------------------------------------------------------- */
SELECT
    s.name AS schema_name,
    t.name AS table_name,
    i.name AS index_name,
    i.type_desc,
    i.is_unique,
    i.is_primary_key,
    STUFF((
        SELECT ', ' + c2.name + CASE WHEN ic2.is_descending_key = 1 THEN ' DESC' ELSE '' END
        FROM sys.index_columns ic2
        JOIN sys.columns c2 ON c2.object_id = ic2.object_id AND c2.column_id = ic2.column_id
        WHERE ic2.object_id = i.object_id AND ic2.index_id = i.index_id
        ORDER BY ic2.key_ordinal
        FOR XML PATH('')
    ), 1, 2, '') AS columns
FROM sys.indexes i
JOIN sys.tables t  ON t.object_id = i.object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE i.name IS NOT NULL
ORDER BY s.name, t.name, i.name;


/* ----------------------------------------------------------------------------
   4. Every stored procedure, view, and scalar/table-valued function in the
      database (NOT limited to the names found in decompiled code — this is
      the cross-check: does the live DB have procs/views the code never
      called, or does the code reference procs that don't exist live?)
   ---------------------------------------------------------------------------- */
SELECT
    s.name AS schema_name,
    o.name AS object_name,
    o.type_desc,
    o.create_date,
    o.modify_date
FROM sys.objects o
JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE o.type IN ('P', 'V', 'FN', 'IF', 'TF')   -- Proc, View, Scalar/Inline/Table function
ORDER BY o.type_desc, s.name, o.name;


/* ----------------------------------------------------------------------------
   5. Full definitions for every object named above (the actual T-SQL text —
      Phase 2 found business logic sometimes lives in procs, not C#; this is
      how we'd catch it). If this result set is too large for one export,
      split by object_name LIKE filters below instead of running it whole.
   ---------------------------------------------------------------------------- */
SELECT
    s.name AS schema_name,
    o.name AS object_name,
    o.type_desc,
    OBJECT_DEFINITION(o.object_id) AS definition
FROM sys.objects o
JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE o.type IN ('P', 'V', 'FN', 'IF', 'TF')
ORDER BY o.type_desc, s.name, o.name;

-- Narrower, code-confirmed-object-only version (faster if the full dump above
-- is too slow) — every stored procedure name actually found referenced in the
-- decompiled C# across all 23 modules (see db-objects-referenced.md for the
-- source citation of each):
SELECT s.name AS schema_name, o.name AS object_name, OBJECT_DEFINITION(o.object_id) AS definition
FROM sys.objects o JOIN sys.schemas s ON s.schema_id = o.schema_id
WHERE o.name IN (
    'sp_AlternateFormat_SearchMediaContent','sp_AlternateFormat_SearchMediaContentUsingEquivalentCoursesAlt',
    'sp_AlternateFormat_SearchMediaContentUsingEquivalentCoursesAlt_UserDefined','sp_AlternateFormat_MediaContentById',
    'sp_AlternateFormat_MediaContentByISBN','sp_AlternateFormat_MediaContentByCourseUsingEquivalentCoursesAlt',
    'sp_AlternateFormat_MediaContentByCourseUsingEquivalentCoursesAlt_UserDefined',
    'sp_TestBooking_ClassTestDefinitionByExamId','sp_TestBooking_ClassTestDefinitionWithExtendedInfo',
    'sp_TestBooking_ClassTestDefinitionWithExtendedInfoByExamId','sp_TestBooking_LoadBookingsFull',
    'sp_TestBooking_LoadBookingsFullByAppId','sp_TestBooking_LoadBookingsSmall','sp_TestBooking_LoadBookingsSmallByAppId',
    'sp_TestBooking_UnbookedStudents','sp_TestBooking_UnbookedFinalExams',
    'sp_AppSync_LoadAppointmentSync','sp_AppSync_LoadAppointmentsSync',
    'sp_APPFASTLOAD_ChangeAppFastLoadCutoffDate','sp_ChangeAppointmentsReminderStatus','sp_LoadAppointmentsReminder',
    'sp_ClockWorkServerJob_AddJobStep','sp_ClockWorkServerJob_RemoveJobStep','sp_ClockWorkServerJob_UpdateJobStep',
    'sp_ClockWorkServerJob_UpdateJob',
    'sp_CourseReg_GetStudentsWithAccommInfosForCourses',
    'sp_FileStorage_DeleteTempFilesData','sp_FileStorage_MoveTempFileDataToPersistentStorage',
    'sp_FileStorage_MoveTempFileToPersistentStorage','sp_FileStorage_DeleteTempFilesOlderThan',
    'sp_Inventory_ReturnLoan','sp_Inventory_CreateProduct','sp_Inventory_UpdateProduct',
    'sp_Instructor_LoadStudentsAndCoursesWithSelfRegApproved','sp_Instructor_GetStudentsCoursesLettersAllowed',
    'sp_MAINT_MARKEDFORDELETION_MarkForDeletion',
    'sp_SelfReg_AccommodationRequestHistory',
    'sp_Tutoring_MyTutors','sp_Tutoring_AllTutors','sp_Tutoring_TutorByPersonId','sp_Tutoring_TutorSearch',
    'sp_Students_MyStudents','LoadPersonByPersonId','LoadPersonsByPersonIds','LoadPersonByStudentNumber',
    'CommonStaff','CommonStaffByGroup','ActiveStudentPids','LoadUserSettings',
    'sp_Calendar_AllowedAppointmentsToEditFromRecurringSet',
    'sp_helpuser','SPRequestsWithoutSubItems','SPRequestWithSubItems'
)
ORDER BY o.name;


/* ----------------------------------------------------------------------------
   6. Usage signal: row count per table (fast method via partition stats,
      not COUNT(*), so this is safe to run against a large production DB)
   ---------------------------------------------------------------------------- */
SELECT
    s.name AS schema_name,
    t.name AS table_name,
    SUM(p.rows) AS approx_row_count
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0, 1)
GROUP BY s.name, t.name
ORDER BY approx_row_count DESC;


/* ----------------------------------------------------------------------------
   7. Usage signal: most recent created/modified date per table, where such
      a column exists. Generic scan — builds and runs one query per table
      that has a column matching common "when was this touched" patterns.
      This directly answers several Phase 2 [NEEDS-HUMAN] questions: is a
      feature's table still being written to, or has it gone stale?
   ---------------------------------------------------------------------------- */
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql = @sql +
    N'SELECT ''' + s.name + N'.' + t.name + N''' AS table_name, ''' + c.name + N''' AS date_column, ' +
    N'MAX([' + c.name + N']) AS most_recent_value, COUNT(*) AS row_count ' +
    N'FROM [' + s.name + N'].[' + t.name + N'] WITH (NOLOCK) ' +
    N'UNION ALL '
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.columns c ON c.object_id = t.object_id
JOIN sys.types ty ON ty.user_type_id = c.user_type_id
WHERE ty.name IN ('datetime', 'datetime2', 'smalldatetime', 'date')
  AND (
       c.name LIKE '%modif%' OR c.name LIKE '%updat%' OR c.name LIKE '%creat%' OR
       c.name LIKE '%added%' OR c.name LIKE '%dateadd%' OR c.name LIKE 'lastrun%' OR
       c.name LIKE '%lastsync%' OR c.name LIKE '%timestamp%'
      );

IF LEN(@sql) > 0
BEGIN
    SET @sql = LEFT(@sql, LEN(@sql) - LEN(' UNION ALL '));
    EXEC sp_executesql @sql;
END
-- If this times out or the server disallows dynamic SQL, run it table-by-table
-- instead, or skip straight to the targeted checks in section 8, which cover
-- the specific tables Phase 2 most needs an answer for.


/* ----------------------------------------------------------------------------
   8. Targeted checks — these directly resolve specific open questions raised
      in PROGRESS.md. Run each; a 0-row or 0-count result is itself the answer.
   ---------------------------------------------------------------------------- */

-- 8a. (M23 Billing/Invoicing) Does ANY invoice/payment-shaped table exist at all?
--     Code has zero DAO/manager for this domain — this is the only remaining
--     way to check whether the feature was ever turned on anywhere.
SELECT s.name AS schema_name, t.name AS table_name
FROM sys.tables t JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE t.name LIKE '%invoic%' OR t.name LIKE '%payment%' OR t.name LIKE '%billing%'
   OR t.name LIKE '%taxrule%' OR t.name LIKE '%taxamount%';

-- 8b. (M20 Jobs) Are job failures actually happening and going unnoticed?
--     The batch-job chain always force-writes Success regardless of real
--     per-step outcome — check the real execution logs for evidence of
--     failed steps that the summary status hid.
SELECT TOP 200 *
FROM ClockWorkServerJob_ExecutionLogs
ORDER BY 1 DESC;  -- adjust ORDER BY column to whatever the actual date/id column is named

-- 8c. (M10 Calendar sync) Is calendar sync actually used? No trigger of any
--     kind was found in code — row counts/last-modified on these tables
--     settle whether it's dead or just has a trigger mechanism outside this
--     decompile.
SELECT 'AppointmentMappingsClockWorkOutlook' AS tbl, COUNT(*) AS row_count FROM AppointmentMappingsClockWorkOutlook
UNION ALL
SELECT 'AppointmentMappingsClockWorkOutlookGlobalAppointmentId', COUNT(*) FROM AppointmentMappingsClockWorkOutlookGlobalAppointmentId;

-- 8d. (M15 Veterans) Is the "Vets" model (found to have zero UI callers) truly
--     unused, or does it have real historical data?
SELECT 'VetsBenefitApplication' AS tbl, COUNT(*) AS row_count FROM VetsBenefitApplication
UNION ALL
SELECT 'VetsChapter', COUNT(*) FROM VetsChapter
UNION ALL
SELECT 'VetsBenefitApplicationHistory', COUNT(*) FROM VetsBenefitApplicationHistory
UNION ALL
SELECT 'VetsBenefitApplicationStatusDetailNotes', COUNT(*) FROM VetsBenefitApplicationStatusDetailNotes;

-- 8e. (M14 Inventory) Is Inventory (equipment loans) used at all? Zero UI
--     callers were found for either role across all three client modes.
SELECT 'InventoryV2_Products' AS tbl, COUNT(*) AS row_count FROM InventoryV2_Products
-- NOTE: substitute the real table names from section 1's output once you have
-- them — the exact InventoryV2_* names weren't fully enumerated in code, only
-- confirmed to exist as a family of 16 tables. Re-run this block once section
-- 1's results are in hand.
;

-- 8f. (M21 Audit/snapshots) Confirm the two snapshot/export tools are truly
--     unreachable in practice (not just in this decompile) by checking
--     whether their target tables have ever been written to.
--     (Table names for the SQL-script-generator and binary-export tools were
--     not fully enumerated in code — the mechanism writes ad hoc generated
--     SQL rather than to its own fixed table. Skip this one; there is no
--     fixed table to check. Note in the ERD step instead.)

-- 8g. (M13 Service providers) Confirm the "current" SP-prefixed model
--     (found to be almost entirely stub methods) really has no real data,
--     vs. the legacy tables which are confirmed live.
SELECT 'spprovider' AS tbl, COUNT(*) AS row_count FROM spprovider
UNION ALL SELECT 'sprequest', COUNT(*) FROM sprequest
UNION ALL SELECT 'sprequestcourse', COUNT(*) FROM sprequestcourse
UNION ALL SELECT 'sprequestevent', COUNT(*) FROM sprequestevent
UNION ALL SELECT 'serviceproviders', COUNT(*) FROM serviceproviders
UNION ALL SELECT 'serviceproviderrequests', COUNT(*) FROM serviceproviderrequests;

-- 8h. (M11/M19) Confirm `Department` and `CourseRegistrationStatus` are truly
--     orphaned (zero code callers found) — if these tables have real rows,
--     some other process (not in this decompile) must be writing to them.
SELECT 'Departments' AS tbl, COUNT(*) AS row_count FROM Departments;
-- CourseRegistrationStatus's real table name wasn't confirmed in code — check
-- section 1's output for a plausibly-matching table name.

-- 8i. (M09) Confirm `Communications` log is truly dead (no writer or reader
--     found in code).
SELECT 'Communications' AS tbl, COUNT(*) AS row_count FROM Communications;

/* ============================================================================
   End of export queries. See db-objects-referenced.md for the full evidence
   trail (which module/class/method referenced each object) behind every name
   used above.
   ============================================================================ */
