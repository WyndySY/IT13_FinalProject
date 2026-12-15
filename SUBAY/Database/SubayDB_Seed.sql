/*
    SUBAY Realistic Seed Data Script
    Safe to run multiple times (idempotent): every insert checks IF NOT EXISTS
    using natural keys so existing records are preserved without duplicates.
*/

USE SubayDB;
GO

SET NOCOUNT ON;
SET QUOTED_IDENTIFIER ON;
GO

-- =========================================================================
-- 1. USERS (Replace generic demo names & ensure realistic accounts exist)
-- =========================================================================
UPDATE Users
SET FullName = 'Elena M. Villanueva'
WHERE Username = 'registrar' AND FullName = 'Demo Registrar';

UPDATE Users
SET FullName = 'Prof. Marco R. Santos'
WHERE Username = 'instructor' AND FullName = 'Demo Instructor';

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
    INSERT INTO Users (Username, PasswordHash, FullName, Role, Status)
    VALUES ('admin', 'admin123', 'System Administrator', 'Admin', 'Active');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'registrar')
    INSERT INTO Users (Username, PasswordHash, FullName, Role, Status)
    VALUES ('registrar', 'registrar123', 'Elena M. Villanueva', 'Registrar', 'Active');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'instructor')
    INSERT INTO Users (Username, PasswordHash, FullName, Role, Status)
    VALUES ('instructor', 'instructor123', 'Prof. Marco R. Santos', 'Instructor', 'Active');

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'a.reyes')
    INSERT INTO Users (Username, PasswordHash, FullName, Role, Status)
    VALUES ('a.reyes', 'instructor123', 'Prof. Andrea L. Reyes', 'Instructor', 'Active');
GO

-- =========================================================================
-- 2. PROGRAMS
-- =========================================================================
IF NOT EXISTS (SELECT 1 FROM Programs WHERE ProgramCode = 'BSIT')
    INSERT INTO Programs (ProgramCode, ProgramName, Description, Status)
    VALUES ('BSIT', 'Bachelor of Science in Information Technology',
            'Focuses on software development, networking, systems administration, and enterprise IT solutions.', 'Active');

IF NOT EXISTS (SELECT 1 FROM Programs WHERE ProgramCode = 'BSCS')
    INSERT INTO Programs (ProgramCode, ProgramName, Description, Status)
    VALUES ('BSCS', 'Bachelor of Science in Computer Science',
            'Focuses on algorithms, software engineering, artificial intelligence, and computing theory.', 'Active');

IF NOT EXISTS (SELECT 1 FROM Programs WHERE ProgramCode = 'BSIS')
    INSERT INTO Programs (ProgramCode, ProgramName, Description, Status)
    VALUES ('BSIS', 'Bachelor of Science in Information Systems',
            'Bridges business processes and information technology through enterprise systems and analytics.', 'Active');
GO

-- =========================================================================
-- 3. INSTRUCTORS
-- =========================================================================
IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2021-001')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2021-001', 'Marco', 'Santos', 'Information Technology', 'm.santos@subay.edu.ph', '09171234501', 'Active');

IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2021-002')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2021-002', 'Andrea', 'Reyes', 'Information Technology', 'a.reyes@subay.edu.ph', '09171234502', 'Active');

IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2022-003')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2022-003', 'Roberto', 'Cruz', 'Computer Science', 'r.cruz@subay.edu.ph', '09181234503', 'Active');

IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2022-004')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2022-004', 'Clarissa', 'Mendoza', 'Information Systems', 'c.mendoza@subay.edu.ph', '09191234504', 'Active');

IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2023-005')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2023-005', 'Daniel', 'Bautista', 'Computer Science', 'd.bautista@subay.edu.ph', '09201234505', 'Active');

IF NOT EXISTS (SELECT 1 FROM Instructors WHERE EmployeeNo = 'EMP-2024-006')
    INSERT INTO Instructors (EmployeeNo, FirstName, LastName, Department, Email, ContactNo, Status)
    VALUES ('EMP-2024-006', 'Patricia', 'Navarro', 'Information Systems', 'p.navarro@subay.edu.ph', '09211234506', 'Active');
GO

-- Link instructor user accounts & seed active term
IF COL_LENGTH('dbo.Users', 'InstructorID') IS NOT NULL
BEGIN
    UPDATE u SET u.InstructorID = i.InstructorID
    FROM Users u INNER JOIN Instructors i ON i.EmployeeNo = 'EMP-2021-001'
    WHERE u.Username = 'instructor' AND u.InstructorID IS NULL;

    UPDATE u SET u.InstructorID = i.InstructorID
    FROM Users u INNER JOIN Instructors i ON i.EmployeeNo = 'EMP-2021-002'
    WHERE u.Username = 'a.reyes' AND u.InstructorID IS NULL;
END

IF OBJECT_ID('dbo.AcademicTerms', 'U') IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = '1st Semester')
        INSERT INTO AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', '1st Semester', 1);
    IF NOT EXISTS (SELECT 1 FROM AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = '2nd Semester')
        INSERT INTO AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', '2nd Semester', 0);
    IF NOT EXISTS (SELECT 1 FROM AcademicTerms WHERE SchoolYear = '2026-2027' AND Semester = 'Summer')
        INSERT INTO AcademicTerms (SchoolYear, Semester, IsActive) VALUES ('2026-2027', 'Summer', 0);
END
GO

-- =========================================================================
-- 4. SUBJECTS
-- =========================================================================
DECLARE @BSIT INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIT');
DECLARE @BSCS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSCS');
DECLARE @BSIS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIS');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 101')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 101', 'Introduction to Computing', 3.0, @BSIT, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 102')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 102', 'Computer Programming 1', 3.0, @BSIT, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 103')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 103', 'Discrete Structures for IT', 3.0, @BSIT, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 201')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 201', 'Object-Oriented Programming', 3.0, @BSIT, 2, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 202')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 202', 'Information Management', 3.0, @BSIT, 2, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 301')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 301', 'Integrative Programming & Technologies', 3.0, @BSIT, 3, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IT 302')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IT 302', 'Networking and Communications', 3.0, @BSIT, 3, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'CS 101')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('CS 101', 'Fundamentals of Programming', 3.0, @BSCS, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'CS 102')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('CS 102', 'Discrete Mathematics', 3.0, @BSCS, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'CS 201')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('CS 201', 'Data Structures and Algorithms', 3.0, @BSCS, 2, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IS 101')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IS 101', 'Fundamentals of Information Systems', 3.0, @BSIS, 1, '1st Semester');

IF NOT EXISTS (SELECT 1 FROM Subjects WHERE SubjectCode = 'IS 102')
    INSERT INTO Subjects (SubjectCode, SubjectTitle, Units, ProgramID, YearLevel, Semester)
    VALUES ('IS 102', 'Business Process Management', 3.0, @BSIS, 1, '1st Semester');
GO

-- =========================================================================
-- 5. SECTIONS (SchoolYear = '2026-2027', Semester = '1st Semester')
-- =========================================================================
DECLARE @BSIT INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIT');
DECLARE @BSCS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSCS');
DECLARE @BSIS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIS');

IF NOT EXISTS (SELECT 1 FROM Sections WHERE SectionName = '1-A' AND ProgramID = @BSIT AND SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity)
    VALUES ('1-A', @BSIT, 1, '2026-2027', '1st Semester', 40);

IF NOT EXISTS (SELECT 1 FROM Sections WHERE SectionName = '2-A' AND ProgramID = @BSIT AND SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity)
    VALUES ('2-A', @BSIT, 2, '2026-2027', '1st Semester', 40);

IF NOT EXISTS (SELECT 1 FROM Sections WHERE SectionName = '2-B' AND ProgramID = @BSIT AND SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity)
    VALUES ('2-B', @BSIT, 2, '2026-2027', '1st Semester', 40);

IF NOT EXISTS (SELECT 1 FROM Sections WHERE SectionName = '1-A' AND ProgramID = @BSCS AND SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity)
    VALUES ('1-A', @BSCS, 1, '2026-2027', '1st Semester', 40);

IF NOT EXISTS (SELECT 1 FROM Sections WHERE SectionName = '1-A' AND ProgramID = @BSIS AND SchoolYear = '2026-2027' AND Semester = '1st Semester')
    INSERT INTO Sections (SectionName, ProgramID, YearLevel, SchoolYear, Semester, MaxCapacity)
    VALUES ('1-A', @BSIS, 1, '2026-2027', '1st Semester', 40);
GO

-- =========================================================================
-- 6. STUDENTS
-- =========================================================================
DECLARE @BSIT INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIT');
DECLARE @BSCS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSCS');
DECLARE @BSIS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIS');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0001')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0001', 'Juan', 'Salazar', 'Dela Cruz', 'Male', '2007-04-12', 'juan.delacruz@student.subay.edu.ph', '09175550101', '124 Mabini St., Tagum City', @BSIT, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0002')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0002', 'Maria', 'Ramos', 'Santos', 'Female', '2007-08-23', 'maria.santos@student.subay.edu.ph', '09175550102', '58 Rizal Ave., Davao City', @BSIT, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0003')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0003', 'Gabriel', 'Torres', 'Aquino', 'Male', '2007-11-05', 'gabriel.aquino@student.subay.edu.ph', '09175550103', '90 Bonifacio St., Panabo City', @BSIT, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0004')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0004', 'Sofia', 'Castillo', 'Mercado', 'Female', '2008-01-19', 'sofia.mercado@student.subay.edu.ph', '09175550104', '14 Laurel St., Tagum City', @BSIT, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0005')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0005', 'Miguel', 'Diaz', 'Villanueva', 'Male', '2007-06-30', 'miguel.villanueva@student.subay.edu.ph', '09185550105', '72 Quezon Blvd., Davao City', @BSCS, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0006')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0006', 'Camille', 'Navarro', 'Alvarez', 'Female', '2007-09-14', 'camille.alvarez@student.subay.edu.ph', '09185550106', '31 Roxas St., Digos City', @BSCS, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0007')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0007', 'Ethan', 'Flores', 'Pascual', 'Male', '2007-02-27', 'ethan.pascual@student.subay.edu.ph', '09195550107', '45 Quirino Ave., Davao City', @BSIS, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2026-0008')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2026-0008', 'Bea', 'Morales', 'Gonzales', 'Female', '2007-12-03', 'bea.gonzales@student.subay.edu.ph', '09195550108', '88 Magallanes St., Tagum City', @BSIS, 1, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0012')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0012', 'Rafael', 'Ocampo', 'Reyes', 'Male', '2006-05-11', 'rafael.reyes@student.subay.edu.ph', '09205550109', '19 Jacinto St., Davao City', @BSIT, 2, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0013')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0013', 'Alyssa', 'Domingo', 'Garcia', 'Female', '2006-07-22', 'alyssa.garcia@student.subay.edu.ph', '09205550110', '64 Luna St., Panabo City', @BSIT, 2, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0014')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0014', 'Christian', 'Tan', 'Lim', 'Male', '2006-03-09', 'christian.lim@student.subay.edu.ph', '09215550111', '22 Claveria St., Davao City', @BSIT, 2, 'Irregular');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0015')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0015', 'Trisha', 'Velasco', 'Mendoza', 'Female', '2006-10-18', 'trisha.mendoza@student.subay.edu.ph', '09215550112', '105 Pioneer Ave., Tagum City', @BSIT, 2, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0016')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0016', 'Carlo', 'Hernandez', 'Bautista', 'Male', '2006-01-25', 'carlo.bautista@student.subay.edu.ph', '09225550113', '17 Ponciano St., Davao City', @BSCS, 2, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0017')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0017', 'Liza', 'Pineda', 'Fernandez', 'Female', '2005-11-29', 'liza.fernandez@student.subay.edu.ph', '09225550114', '51 Apokon Rd., Tagum City', @BSIT, 3, 'Active');

IF NOT EXISTS (SELECT 1 FROM Students WHERE StudentNo = '2025-0018')
    INSERT INTO Students (StudentNo, FirstName, MiddleName, LastName, Gender, BirthDate, Email, ContactNo, Address, ProgramID, YearLevel, AcademicStatus)
    VALUES ('2025-0018', 'Joshua', 'Soriano', 'Castro', 'Male', '2005-08-04', 'joshua.castro@student.subay.edu.ph', '09235550115', '39 Matina Crossing, Davao City', @BSIS, 2, 'Irregular');

-- Demo Student Portal account (linked to 2026-0001)
IF COL_LENGTH('dbo.Users', 'StudentID') IS NOT NULL
BEGIN
    DECLARE @DemoStudentID INT = (SELECT StudentID FROM Students WHERE StudentNo = '2026-0001');
    IF @DemoStudentID IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM Users WHERE Username = '2026-0001' OR StudentID = @DemoStudentID)
    BEGIN
        INSERT INTO Users (Username, PasswordHash, FullName, Role, StudentID, Status)
        VALUES ('2026-0001', 'student123', 'Juan Dela Cruz', 'Student', @DemoStudentID, 'Active');
    END
END
GO

-- =========================================================================
-- 7. CLASS SCHEDULES (Conflict-free across section, instructor, and room)
-- =========================================================================
DECLARE @BSIT INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIT');
DECLARE @BSCS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSCS');
DECLARE @BSIS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIS');

DECLARE @SecIT1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIT AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecIT2A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIT AND SectionName = '2-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecIT2B INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIT AND SectionName = '2-B' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecCS1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSCS AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecIS1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIS AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');

DECLARE @InstSantos   INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2021-001');
DECLARE @InstReyes    INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2021-002');
DECLARE @InstCruz     INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2022-003');
DECLARE @InstMendoza  INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2022-004');
DECLARE @InstBautista INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2023-005');
DECLARE @InstNavarro  INT = (SELECT InstructorID FROM Instructors WHERE EmployeeNo = 'EMP-2024-006');

DECLARE @SubIT101 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IT 101');
DECLARE @SubIT102 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IT 102');
DECLARE @SubIT103 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IT 103');
DECLARE @SubIT201 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IT 201');
DECLARE @SubIT202 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IT 202');
DECLARE @SubCS101 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'CS 101');
DECLARE @SubCS102 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'CS 102');
DECLARE @SubIS101 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IS 101');
DECLARE @SubIS102 INT = (SELECT SubjectID FROM Subjects WHERE SubjectCode = 'IS 102');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT1A AND SubjectID = @SubIT101)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT1A, @SubIT101, @InstSantos, 'Monday', '08:00', '09:30', 'IT Lab 1');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT1A AND SubjectID = @SubIT102)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT1A, @SubIT102, @InstReyes, 'Tuesday', '08:00', '09:30', 'IT Lab 2');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT1A AND SubjectID = @SubIT103)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT1A, @SubIT103, @InstCruz, 'Wednesday', '10:00', '11:30', 'Room 201');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT2A AND SubjectID = @SubIT201)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT2A, @SubIT201, @InstSantos, 'Monday', '10:00', '11:30', 'IT Lab 1');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT2A AND SubjectID = @SubIT202)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT2A, @SubIT202, @InstMendoza, 'Thursday', '13:00', '14:30', 'IT Lab 2');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIT2B AND SubjectID = @SubIT201)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIT2B, @SubIT201, @InstReyes, 'Friday', '08:00', '09:30', 'IT Lab 1');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecCS1A AND SubjectID = @SubCS101)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecCS1A, @SubCS101, @InstBautista, 'Tuesday', '10:00', '11:30', 'CS Lab 1');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecCS1A AND SubjectID = @SubCS102)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecCS1A, @SubCS102, @InstCruz, 'Thursday', '10:00', '11:30', 'CS Lab 1');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIS1A AND SubjectID = @SubIS101)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIS1A, @SubIS101, @InstNavarro, 'Wednesday', '13:00', '14:30', 'Room 204');

IF NOT EXISTS (SELECT 1 FROM ClassSchedules WHERE SectionID = @SecIS1A AND SubjectID = @SubIS102)
    INSERT INTO ClassSchedules (SectionID, SubjectID, InstructorID, DayOfWeek, TimeStart, TimeEnd, Room)
    VALUES (@SecIS1A, @SubIS102, @InstMendoza, 'Friday', '13:00', '14:30', 'Room 204');
GO

-- =========================================================================
-- 8. ENROLLMENTS & ENROLLMENT DETAILS (2026-2027, 1st Semester)
-- =========================================================================
DECLARE @BSIT INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIT');
DECLARE @BSCS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSCS');
DECLARE @BSIS INT = (SELECT ProgramID FROM Programs WHERE ProgramCode = 'BSIS');

DECLARE @SecIT1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIT AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecIT2A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIT AND SectionName = '2-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecCS1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSCS AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');
DECLARE @SecIS1A INT = (SELECT SectionID FROM Sections WHERE ProgramID = @BSIS AND SectionName = '1-A' AND SchoolYear = '2026-2027' AND Semester = '1st Semester');

DECLARE @EnrollMap TABLE (StudentNo VARCHAR(20), SectionID INT);
INSERT INTO @EnrollMap VALUES
    ('2026-0001', @SecIT1A),
    ('2026-0002', @SecIT1A),
    ('2026-0003', @SecIT1A),
    ('2026-0004', @SecIT1A),
    ('2026-0005', @SecCS1A),
    ('2026-0006', @SecCS1A),
    ('2026-0007', @SecIS1A),
    ('2026-0008', @SecIS1A),
    ('2025-0012', @SecIT2A),
    ('2025-0013', @SecIT2A);

INSERT INTO Enrollments (StudentID, SectionID, SchoolYear, Semester, EnrollmentStatus)
SELECT s.StudentID, m.SectionID, '2026-2027', '1st Semester', 'Enrolled'
FROM @EnrollMap m
INNER JOIN Students s ON s.StudentNo = m.StudentNo
WHERE NOT EXISTS (
    SELECT 1 FROM Enrollments e
    WHERE e.StudentID = s.StudentID AND e.SchoolYear = '2026-2027' AND e.Semester = '1st Semester'
);

-- Populate EnrollmentDetails for all schedules belonging to each student's enrolled section
INSERT INTO EnrollmentDetails (EnrollmentID, ScheduleID)
SELECT e.EnrollmentID, cs.ScheduleID
FROM Enrollments e
INNER JOIN ClassSchedules cs ON cs.SectionID = e.SectionID
WHERE e.SchoolYear = '2026-2027'
  AND e.Semester = '1st Semester'
  AND NOT EXISTS (
      SELECT 1 FROM EnrollmentDetails ed
      WHERE ed.EnrollmentID = e.EnrollmentID AND ed.ScheduleID = cs.ScheduleID
  );
GO

-- =========================================================================
-- 9. ATTENDANCE (Recent class dates <= 2026-12-13)
-- =========================================================================
-- Monday classes (2026-12-07)
INSERT INTO Attendance (DetailID, AttendanceDate, Status, Remarks)
SELECT ed.DetailID, '2026-12-07',
       CASE WHEN s.StudentNo = '2026-0003' THEN 'Late'
            WHEN s.StudentNo = '2026-0004' THEN 'Absent'
            ELSE 'Present' END,
       CASE WHEN s.StudentNo = '2026-0003' THEN 'Arrived 10 mins late'
            WHEN s.StudentNo = '2026-0004' THEN 'Medical leave'
            ELSE NULL END
FROM EnrollmentDetails ed
INNER JOIN Enrollments e     ON ed.EnrollmentID = e.EnrollmentID
INNER JOIN Students s        ON e.StudentID = s.StudentID
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
WHERE cs.DayOfWeek = 'Monday'
  AND NOT EXISTS (
      SELECT 1 FROM Attendance a WHERE a.DetailID = ed.DetailID AND a.AttendanceDate = '2026-12-07'
  );

-- Tuesday classes (2026-12-08)
INSERT INTO Attendance (DetailID, AttendanceDate, Status, Remarks)
SELECT ed.DetailID, '2026-12-08',
       CASE WHEN s.StudentNo = '2026-0002' THEN 'Excused' ELSE 'Present' END,
       CASE WHEN s.StudentNo = '2026-0002' THEN 'School competition' ELSE NULL END
FROM EnrollmentDetails ed
INNER JOIN Enrollments e     ON ed.EnrollmentID = e.EnrollmentID
INNER JOIN Students s        ON e.StudentID = s.StudentID
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
WHERE cs.DayOfWeek = 'Tuesday'
  AND NOT EXISTS (
      SELECT 1 FROM Attendance a WHERE a.DetailID = ed.DetailID AND a.AttendanceDate = '2026-12-08'
  );

-- Wednesday classes (2026-12-09)
INSERT INTO Attendance (DetailID, AttendanceDate, Status, Remarks)
SELECT ed.DetailID, '2026-12-09', 'Present', NULL
FROM EnrollmentDetails ed
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
WHERE cs.DayOfWeek = 'Wednesday'
  AND NOT EXISTS (
      SELECT 1 FROM Attendance a WHERE a.DetailID = ed.DetailID AND a.AttendanceDate = '2026-12-09'
  );
GO

-- =========================================================================
-- 10. GRADES (Prelim 30% + Midterm 30% + Finals 40%)
-- =========================================================================
DECLARE @GradeRows TABLE (
    StudentNo  VARCHAR(20),
    SubjectCode VARCHAR(20),
    Prelim     DECIMAL(5,2),
    Midterm    DECIMAL(5,2),
    Finals     DECIMAL(5,2)
);

INSERT INTO @GradeRows VALUES
    ('2026-0001', 'IT 101', 89.00, 91.00, 92.00),
    ('2026-0001', 'IT 102', 87.00, 88.50, 90.00),
    ('2026-0001', 'IT 103', 85.00, 86.00, 88.00),
    ('2026-0002', 'IT 101', 93.00, 94.00, 95.00),
    ('2026-0002', 'IT 102', 90.00, 91.00, 92.50),
    ('2026-0003', 'IT 101', 78.00, 76.00, 79.00),
    ('2026-0003', 'IT 102', 71.00, 72.00, 70.00),   -- Failed sample
    ('2026-0004', 'IT 101', 84.00, 82.00, NULL),    -- INC sample
    ('2026-0005', 'CS 101', 91.00, 90.00, 93.00),
    ('2026-0006', 'CS 101', 88.00, 89.00, 90.00),
    ('2026-0007', 'IS 101', 86.00, 87.00, 88.50),
    ('2026-0008', 'IS 101', 92.00, 91.50, 94.00),
    ('2025-0012', 'IT 201', 88.00, 90.00, 91.00),
    ('2025-0013', 'IT 201', 91.00, 92.00, 93.00);

INSERT INTO Grades (DetailID, Prelim, Midterm, Finals, FinalGrade, Remarks)
SELECT ed.DetailID,
       gr.Prelim,
       gr.Midterm,
       gr.Finals,
       CASE WHEN gr.Prelim IS NOT NULL AND gr.Midterm IS NOT NULL AND gr.Finals IS NOT NULL
            THEN ROUND(gr.Prelim * 0.30 + gr.Midterm * 0.30 + gr.Finals * 0.40, 2)
            ELSE NULL END,
       CASE WHEN gr.Prelim IS NULL OR gr.Midterm IS NULL OR gr.Finals IS NULL THEN 'INC'
            WHEN ROUND(gr.Prelim * 0.30 + gr.Midterm * 0.30 + gr.Finals * 0.40, 2) >= 75.00 THEN 'Passed'
            ELSE 'Failed' END
FROM @GradeRows gr
INNER JOIN Students s        ON s.StudentNo = gr.StudentNo
INNER JOIN Enrollments e     ON e.StudentID = s.StudentID
INNER JOIN EnrollmentDetails ed ON ed.EnrollmentID = e.EnrollmentID
INNER JOIN ClassSchedules cs ON ed.ScheduleID = cs.ScheduleID
INNER JOIN Subjects sub      ON cs.SubjectID = sub.SubjectID AND sub.SubjectCode = gr.SubjectCode
WHERE NOT EXISTS (
    SELECT 1 FROM Grades g WHERE g.DetailID = ed.DetailID
);
GO

PRINT 'SubayDB seed completed successfully.';
