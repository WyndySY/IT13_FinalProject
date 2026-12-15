/*
    SUBAY Schema Migration v3 (Idempotent)
    Applies:
      1. Allow 'Student' in dbo.Users(Role)
      2. Add dbo.Users.StudentID FK -> dbo.Students(StudentID) ON DELETE SET NULL
      3. Filtered unique index UX_Users_StudentID so one Student maps to at most one login
      4. Link seeded '2026-0001' student account if both records already exist
*/

USE SubayDB;
GO

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- 1. Allow 'Student' in Users.Role CHECK constraint
-- =========================================================================
DECLARE @dropRoleCheckSql NVARCHAR(MAX) = N'';

SELECT @dropRoleCheckSql = @dropRoleCheckSql +
    N'ALTER TABLE dbo.Users DROP CONSTRAINT ' + QUOTENAME(cc.name) + N';' + CHAR(10)
FROM sys.check_constraints cc
WHERE cc.parent_object_id = OBJECT_ID('dbo.Users')
  AND cc.definition LIKE '%Role%'
  AND cc.name <> 'CK_Users_Role';

IF @dropRoleCheckSql <> N''
    EXEC sp_executesql @dropRoleCheckSql;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID('dbo.Users')
      AND name = 'CK_Users_Role'
      AND definition LIKE '%Student%'
)
BEGIN
    IF EXISTS (
        SELECT 1 FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID('dbo.Users') AND name = 'CK_Users_Role'
    )
        ALTER TABLE dbo.Users DROP CONSTRAINT CK_Users_Role;

    ALTER TABLE dbo.Users
    ADD CONSTRAINT CK_Users_Role
        CHECK (Role IN ('Admin', 'Registrar', 'Instructor', 'Student'));
END
GO

-- =========================================================================
-- 2. Add Users.StudentID -> Students(StudentID)
-- =========================================================================
IF COL_LENGTH('dbo.Users', 'StudentID') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD StudentID INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Users_Students')
BEGIN
    ALTER TABLE dbo.Users
    ADD CONSTRAINT FK_Users_Students
        FOREIGN KEY (StudentID) REFERENCES dbo.Students(StudentID)
        ON DELETE SET NULL;
END
GO

IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID('dbo.Users')
      AND name = 'UX_Users_StudentID'
)
BEGIN
    CREATE UNIQUE INDEX UX_Users_StudentID
        ON dbo.Users(StudentID)
        WHERE StudentID IS NOT NULL;
END
GO

-- =========================================================================
-- 3. Link demo student account if matching student & user exist
-- =========================================================================
UPDATE u
SET u.StudentID = s.StudentID
FROM dbo.Users u
INNER JOIN dbo.Students s ON s.StudentNo = '2026-0001'
WHERE u.Username = '2026-0001'
  AND u.Role = 'Student'
  AND u.StudentID IS NULL;
GO

PRINT 'SubayDB_Migrate_v3 completed successfully.';
