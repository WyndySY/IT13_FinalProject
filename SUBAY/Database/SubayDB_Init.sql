
CREATE DATABASE SubayDB;
GO

USE SubayDB;
GO

-- 1. USERS & ACCESS CONTROL (Auth & Accounts)

CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    Role VARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN ('Admin', 'Registrar', 'Instructor', 'Student')),
    InstructorID INT NULL,
    StudentID INT NULL,
    Status VARCHAR(15) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive')),
    CreatedAt DATETIME DEFAULT GETDATE()
);

-- 1b. ACADEMIC TERMS
CREATE TABLE AcademicTerms (
    TermID INT IDENTITY(1,1) PRIMARY KEY,
    SchoolYear VARCHAR(20) NOT NULL,
    Semester VARCHAR(20) NOT NULL CHECK (Semester IN ('1st Semester', '2nd Semester', 'Summer')),
    IsActive BIT NOT NULL DEFAULT 0,
    CONSTRAINT UQ_AcademicTerms_Term UNIQUE (SchoolYear, Semester)
);

-- 2. PROGRAMS / COURSES (e.g., BSIT, BSCS)

CREATE TABLE Programs (
    ProgramID INT IDENTITY(1,1) PRIMARY KEY,
    ProgramCode VARCHAR(20) NOT NULL UNIQUE,
    ProgramName VARCHAR(150) NOT NULL,
    Description VARCHAR(255) NULL,
    Status VARCHAR(15) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive'))
);

-- 3. STUDENTS (Registration & Profile)

CREATE TABLE Students (
    StudentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentNo VARCHAR(20) NOT NULL UNIQUE,
    FirstName VARCHAR(50) NOT NULL,
    MiddleName VARCHAR(50) NULL,
    LastName VARCHAR(50) NOT NULL,
    Gender VARCHAR(10) NOT NULL CHECK (Gender IN ('Male', 'Female', 'Other')),
    BirthDate DATE NOT NULL,
    Email VARCHAR(100) NULL,
    ContactNo VARCHAR(20) NOT NULL,
    Address VARCHAR(255) NOT NULL,
    ProgramID INT NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 5),
    AcademicStatus VARCHAR(20) NOT NULL DEFAULT 'Active' CHECK (AcademicStatus IN ('Active', 'Irregular', 'Inactive', 'Graduated')),
    DateRegistered DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Students_Programs FOREIGN KEY (ProgramID) REFERENCES Programs(ProgramID)
);

ALTER TABLE Users
ADD CONSTRAINT FK_Users_Students FOREIGN KEY (StudentID) REFERENCES Students(StudentID) ON DELETE SET NULL;

-- 4. INSTRUCTORS

CREATE TABLE Instructors (
    InstructorID INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeNo VARCHAR(20) NOT NULL UNIQUE,
    FirstName VARCHAR(50) NOT NULL,
    LastName VARCHAR(50) NOT NULL,
    Department VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NULL,
    ContactNo VARCHAR(20) NULL,
    Status VARCHAR(15) NOT NULL DEFAULT 'Active' CHECK (Status IN ('Active', 'Inactive'))
);

ALTER TABLE Users
ADD CONSTRAINT FK_Users_Instructors FOREIGN KEY (InstructorID) REFERENCES Instructors(InstructorID) ON DELETE SET NULL;

-- 5. SUBJECTS

CREATE TABLE Subjects (
    SubjectID INT IDENTITY(1,1) PRIMARY KEY,
    SubjectCode VARCHAR(20) NOT NULL UNIQUE,
    SubjectTitle VARCHAR(150) NOT NULL,
    Units DECIMAL(3,1) NOT NULL CHECK (Units > 0),
    ProgramID INT NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 5),
    Semester VARCHAR(20) NOT NULL CHECK (Semester IN ('1st Semester', '2nd Semester', 'Summer')),
    CONSTRAINT FK_Subjects_Programs FOREIGN KEY (ProgramID) REFERENCES Programs(ProgramID)
);

-- 6. SECTIONS

CREATE TABLE Sections (
    SectionID INT IDENTITY(1,1) PRIMARY KEY,
    SectionName VARCHAR(50) NOT NULL,
    ProgramID INT NOT NULL,
    YearLevel INT NOT NULL CHECK (YearLevel BETWEEN 1 AND 5),
    SchoolYear VARCHAR(20) NOT NULL,
    Semester VARCHAR(20) NOT NULL CHECK (Semester IN ('1st Semester', '2nd Semester', 'Summer')),
    MaxCapacity INT NOT NULL DEFAULT 40 CHECK (MaxCapacity > 0),
    CONSTRAINT UQ_Section_Term UNIQUE (SectionName, ProgramID, SchoolYear, Semester),
    CONSTRAINT FK_Sections_Programs FOREIGN KEY (ProgramID) REFERENCES Programs(ProgramID)
);

-- 7. CLASS SCHEDULES & INSTRUCTOR ASSIGNMENT

CREATE TABLE ClassSchedules (
    ScheduleID INT IDENTITY(1,1) PRIMARY KEY,
    SectionID INT NOT NULL,
    SubjectID INT NOT NULL,
    InstructorID INT NOT NULL,
    DayOfWeek VARCHAR(20) NOT NULL,
    TimeStart TIME NOT NULL,
    TimeEnd TIME NOT NULL,
    Room VARCHAR(30) NOT NULL,
    CONSTRAINT CK_Schedule_Time CHECK (TimeEnd > TimeStart),
    CONSTRAINT FK_Schedules_Sections FOREIGN KEY (SectionID) REFERENCES Sections(SectionID),
    CONSTRAINT FK_Schedules_Subjects FOREIGN KEY (SubjectID) REFERENCES Subjects(SubjectID),
    CONSTRAINT FK_Schedules_Instructors FOREIGN KEY (InstructorID) REFERENCES Instructors(InstructorID)
);

-- 8. ENROLLMENTS (Header)

CREATE TABLE Enrollments (
    EnrollmentID INT IDENTITY(1,1) PRIMARY KEY,
    StudentID INT NOT NULL,
    SectionID INT NULL,
    SchoolYear VARCHAR(20) NOT NULL,
    Semester VARCHAR(20) NOT NULL,
    DateEnrolled DATETIME DEFAULT GETDATE(),
    EnrollmentStatus VARCHAR(20) NOT NULL DEFAULT 'Enrolled' CHECK (EnrollmentStatus IN ('Enrolled', 'Dropped', 'Completed')),
    CONSTRAINT UQ_Student_Enrollment UNIQUE (StudentID, SchoolYear, Semester),
    CONSTRAINT FK_Enrollments_Students FOREIGN KEY (StudentID) REFERENCES Students(StudentID),
    CONSTRAINT FK_Enrollments_Sections FOREIGN KEY (SectionID) REFERENCES Sections(SectionID)
);

-- 9. ENROLLMENT DETAILS (Enrolled Subjects)

CREATE TABLE EnrollmentDetails (
    DetailID INT IDENTITY(1,1) PRIMARY KEY,
    EnrollmentID INT NOT NULL,
    ScheduleID INT NOT NULL,
    CONSTRAINT UQ_Enrollment_Schedule UNIQUE (EnrollmentID, ScheduleID),
    CONSTRAINT FK_Details_Enrollments FOREIGN KEY (EnrollmentID) REFERENCES Enrollments(EnrollmentID) ON DELETE CASCADE,
    CONSTRAINT FK_Details_Schedules FOREIGN KEY (ScheduleID) REFERENCES ClassSchedules(ScheduleID)
);

-- 10. STUDENT ATTENDANCE MONITORING

CREATE TABLE Attendance (
    AttendanceID INT IDENTITY(1,1) PRIMARY KEY,
    DetailID INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    Status VARCHAR(15) NOT NULL CHECK (Status IN ('Present', 'Absent', 'Late', 'Excused')),
    Remarks VARCHAR(150) NULL,
    CONSTRAINT UQ_Attendance_Daily UNIQUE (DetailID, AttendanceDate),
    CONSTRAINT FK_Attendance_Details FOREIGN KEY (DetailID) REFERENCES EnrollmentDetails(DetailID) ON DELETE CASCADE
);

-- 11. GRADE RECORDING & COMPUTATION

CREATE TABLE Grades (
    GradeID INT IDENTITY(1,1) PRIMARY KEY,
    DetailID INT NOT NULL UNIQUE,
    Prelim DECIMAL(5,2) NULL CHECK (Prelim BETWEEN 0 AND 100),
    Midterm DECIMAL(5,2) NULL CHECK (Midterm BETWEEN 0 AND 100),
    Finals DECIMAL(5,2) NULL CHECK (Finals BETWEEN 0 AND 100),
    FinalGrade DECIMAL(5,2) NULL CHECK (FinalGrade BETWEEN 0 AND 100),
    Remarks VARCHAR(20) NULL CHECK (Remarks IN ('Passed', 'Failed', 'INC', 'Dropped')),
    DateUpdated DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Grades_Details FOREIGN KEY (DetailID) REFERENCES EnrollmentDetails(DetailID) ON DELETE CASCADE
);
GO

-- Filtered unique indexes allow multiple NULL emails while keeping non-empty emails unique
SET QUOTED_IDENTIFIER ON;
GO
CREATE UNIQUE INDEX UX_Students_Email ON dbo.Students(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_Instructors_Email ON dbo.Instructors(Email) WHERE Email IS NOT NULL;
CREATE UNIQUE INDEX UX_Users_StudentID ON dbo.Users(StudentID) WHERE StudentID IS NOT NULL;
GO

-- PRE-BUILT SQL VIEWS (For DataGrids & Crystal Reports)

CREATE VIEW vw_ClassSchedules AS
SELECT 
    cs.ScheduleID,
    sec.SectionName,
    p.ProgramCode,
    sub.SubjectCode,
    sub.SubjectTitle,
    sub.Units,
    CONCAT(i.FirstName, ' ', i.LastName) AS InstructorName,
    cs.DayOfWeek,
    cs.TimeStart,
    cs.TimeEnd,
    cs.Room,
    sec.SchoolYear,
    sec.Semester
FROM ClassSchedules cs
INNER JOIN Sections sec ON cs.SectionID = sec.SectionID
INNER JOIN Programs p ON sec.ProgramID = p.ProgramID
INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID
INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID;
GO

CREATE VIEW vw_StudentCOR AS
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
FROM Enrollments e
INNER JOIN Students s ON e.StudentID = s.StudentID
INNER JOIN Programs p ON s.ProgramID = p.ProgramID
INNER JOIN EnrollmentDetails ed ON e.EnrollmentID = ed.EnrollmentID
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
INNER JOIN Sections sec ON cs.SectionID = sec.SectionID
INNER JOIN Programs cp ON sec.ProgramID = cp.ProgramID
INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID
INNER JOIN Instructors i ON cs.InstructorID = i.InstructorID;
GO

CREATE VIEW vw_StudentGrades AS
SELECT 
    s.StudentNo,
    CONCAT(s.LastName, ', ', s.FirstName) AS StudentFullName,
    p.ProgramCode,
    e.SchoolYear,
    e.Semester,
    sub.SubjectCode,
    sub.SubjectTitle,
    sub.Units,
    g.Prelim,
    g.Midterm,
    g.Finals,
    g.FinalGrade,
    g.Remarks
FROM Grades g
INNER JOIN EnrollmentDetails ed ON g.DetailID = ed.DetailID
INNER JOIN Enrollments e ON ed.EnrollmentID = e.EnrollmentID
INNER JOIN Students s ON e.StudentID = s.StudentID
INNER JOIN Programs p ON s.ProgramID = p.ProgramID
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
INNER JOIN Subjects sub ON cs.SubjectID = sub.SubjectID;
GO

INSERT INTO Users (Username, PasswordHash, FullName, Role) 
VALUES ('admin', 'admin123', 'System Administrator', 'Admin');
GO
