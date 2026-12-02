/*
    FIX: allow MANY instructors/students without an email.

    PROBLEM
      In SubayDB_Init.sql the Email columns are declared as:
          Email VARCHAR(100) NULL UNIQUE
      SQL Server treats NULL (empty) as a value for UNIQUE constraints,
      so only ONE row may have an empty email. The 2nd one fails.

    SOLUTION
      Remove the UNIQUE constraint and replace it with a "filtered" unique
      index that only checks rows WHERE Email IS NOT NULL.
      -> Real emails must still be unique.
      -> Any number of rows may leave Email empty.

    HOW TO RUN
      Open this file in SQL Server Management Studio and click Execute.
      It is safe to run once; it finds the constraint names automatically.
*/

USE SubayDB;
GO

DECLARE @name SYSNAME, @sql NVARCHAR(400);

-- ---- Instructors.Email ----
SELECT @name = kc.name
FROM sys.key_constraints kc
JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
JOIN sys.columns c        ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE kc.parent_object_id = OBJECT_ID('dbo.Instructors') AND kc.type = 'UQ' AND c.name = 'Email';

IF @name IS NOT NULL
BEGIN
    SET @sql = N'ALTER TABLE dbo.Instructors DROP CONSTRAINT ' + QUOTENAME(@name);
    EXEC (@sql);
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Instructors_Email')
    CREATE UNIQUE INDEX UX_Instructors_Email ON dbo.Instructors(Email) WHERE Email IS NOT NULL;

-- ---- Students.Email ----
SET @name = NULL;
SELECT @name = kc.name
FROM sys.key_constraints kc
JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
JOIN sys.columns c        ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE kc.parent_object_id = OBJECT_ID('dbo.Students') AND kc.type = 'UQ' AND c.name = 'Email';

IF @name IS NOT NULL
BEGIN
    SET @sql = N'ALTER TABLE dbo.Students DROP CONSTRAINT ' + QUOTENAME(@name);
    EXEC (@sql);
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Students_Email')
    CREATE UNIQUE INDEX UX_Students_Email ON dbo.Students(Email) WHERE Email IS NOT NULL;
GO

PRINT 'Done: Email columns now allow many empty values, but real emails stay unique.';
