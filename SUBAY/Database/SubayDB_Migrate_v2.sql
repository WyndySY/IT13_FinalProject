/*
    SUBAY Schema Migration v2 (Idempotent)
    Applies:
      1. Users.InstructorID FK -> Instructors(InstructorID) (for #2 Instructor login scoping)
      2. AcademicTerms table + active term seed (for #5 Active Term)
      3. Nullable Enrollments.SectionID + updated vw_StudentCOR (for #6 Per-Subject Enrollment)
*/

USE SubayDB;
GO

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- 1. Link Users -> Instructors
-- =========================================================================
IF COL_LENGTH('dbo.Users', 'InstructorID') IS NULL
BEGIN
    ALTER TABLE dbo.Users ADD InstructorID INT NULL;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Users_Instructors')
BEGIN
    ALTER TABLE dbo.Users
    ADD CONSTRAINT FK_Users_Instructors
        FOREIGN KEY (InstructorID) REFERENCES dbo.Instructors(InstructorID)
        ON DELETE SET NULL;
END
GO

-- Link seeded instructor accounts if matching employee numbers exist
UPDATE u
SET u.InstructorID = i.InstructorID
FROM dbo.Users u
INNER JOIN dbo.Instructors i ON i.EmployeeNo = 'EMP-2021-001'
WHERE u.Username = 'instructor' AND u.InstructorID IS NULL;

UPDATE u
SET u.InstructorID = i.InstructorID
FROM dbo.Users u
INNER JOIN dbo.Instructors i ON i.EmployeeNo = 'EMP-2021-002'
WHERE u.Username = 'a.reyes' AND u.InstructorID IS NULL;
GO

-- =========================================================================
-- 2. AcademicTerms table (Active Term support)
-- =========================================================================
IF OBJECT_ID('dbo.AcademicTerms', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.AcademicTerms (
        TermID     INT IDENTITY(1,1) PRIMARY KEY,
        SchoolYear VARCHAR(20) NOT NULL,
        Semester   VARCHAR(20) NOT NULL CHECK (Semester IN ('1st Semester', '2nd Semester', 'Summer')),
        IsActive   BIT NOT NULL DEFAULT 0,
        CONSTRAINT UQ_AcademicTerms_Term UNIQUE (SchoolYear, Semester)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO dbo.AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', '1st Semester', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = '2nd Semester')
    INSERT INTO dbo.AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', '2nd Semester', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = 'Summer')
    INSERT INTO dbo.AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', 'Summer', 0);

-- Ensure at least one term is active
IF NOT EXISTS (SELECT 1 FROM dbo.AcademicTerms WHERE IsActive = 1)
BEGIN
    UPDATE dbo.AcademicTerms
    SET IsActive = 1
    WHERE SchoolYear = '2026-2027' AND Semester = '1st Semester';
END
GO

-- =========================================================================
-- 3. Per-Subject Enrollment: make Enrollments.SectionID nullable
-- =========================================================================
IF EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Enrollments')
      AND name = 'SectionID'
      AND is_nullable = 0
)
BEGIN
    ALTER TABLE dbo.Enrollments ALTER COLUMN SectionID INT NULL;
END
GO

-- Update vw_StudentCOR so it joins Sections via ClassSchedules (works even when Enrollments.SectionID IS NULL)
CREATE OR ALTER VIEW dbo.vw_StudentCOR AS
SELECT
    e.EnrollmentID,
    s.StudentNo,
    CONCAT(s.LastName, ', ', s.FirstName) AS StudentFullName,
    p.ProgramCode,
    p.ProgramName,
    s.YearLevel,
    sec.SectionName,
    cp.ProgramCode AS SectionProgramCode,
    e.SchoolYear,
    e.Semester,
    e.DateEnrolled,
    sub.SubjectCode,
    sub.SubjectTitle,
    sub.Units,
    cs.DayOfWeek,
    cs.TimeStart,
    cs.TimeEnd,
    cs.Room,
    CONCAT(i.FirstName, ' ', i.LastName) AS InstructorName
FROM dbo.Enrollments e
INNER JOIN dbo.Students s           ON e.StudentID = s.StudentID
INNER JOIN dbo.Programs p           ON s.ProgramID = p.ProgramID
INNER JOIN dbo.EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID
INNER JOIN dbo.ClassSchedules cs    ON ed.ScheduleID = cs.ScheduleID
INNER JOIN dbo.Sections sec         ON cs.SectionID = sec.SectionID
INNER JOIN dbo.Programs cp          ON sec.ProgramID = cp.ProgramID
INNER JOIN dbo.Subjects sub         ON cs.SubjectID = sub.SubjectID
INNER JOIN dbo.Instructors i        ON cs.InstructorID = i.InstructorID;
GO

PRINT 'SubayDB_Migrate_v2 completed successfully.';
