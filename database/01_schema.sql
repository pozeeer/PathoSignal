-- PathoSignal - CMPE 232
-- STEP 1 of 3: tables, indexes, views, triggers (original script by Efe)
-- Run in SQL Server Management Studio on a new, empty database.
-- Then run 02_seed_data.sql and 03_verification.sql.

IF DB_ID(N'PathoSignal') IS NULL
    CREATE DATABASE PathoSignal;
GO

USE PathoSignal;
GO

-- 1. TABLES

CREATE TABLE Region (
    RegionID INT IDENTITY(1,1) NOT NULL,
    City NVARCHAR(80) NOT NULL,
    District NVARCHAR(80) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Region PRIMARY KEY (RegionID),
    CONSTRAINT UQ_Region_CityDistrict UNIQUE (City, District)
);

CREATE TABLE Doctor (
    DoctorID INT IDENTITY(1,1) NOT NULL,
    FullName NVARCHAR(120) NOT NULL,
    Specialty NVARCHAR(100) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Doctor PRIMARY KEY (DoctorID)
);

CREATE TABLE Patient (
    PatientID INT IDENTITY(1,1) NOT NULL,
    RegionID INT NOT NULL,
    FullName NVARCHAR(120) NOT NULL,
    DateOfBirth DATE NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Patient PRIMARY KEY (PatientID),
    CONSTRAINT FK_Patient_RegionID FOREIGN KEY (RegionID)
        REFERENCES Region(RegionID)
);

CREATE TABLE Pathogen (
    PathogenID INT IDENTITY(1,1) NOT NULL,
    PathogenName NVARCHAR(120) NOT NULL,
    PathogenType VARCHAR(8) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Pathogen PRIMARY KEY (PathogenID),
    CONSTRAINT CK_Pathogen_Type CHECK
        (PathogenType IN ('Bacteria', 'Virus'))
);

CREATE TABLE Symptom (
    SymptomID INT IDENTITY(1,1) NOT NULL,
    SymptomName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Symptom PRIMARY KEY (SymptomID),
    CONSTRAINT UQ_Symptom_Name UNIQUE (SymptomName)
);

CREATE TABLE MedicalVisit (
    VisitID INT IDENTITY(1,1) NOT NULL,
    PatientID INT NOT NULL,
    DoctorID INT NOT NULL,
    VisitDate DATETIME2 NOT NULL,
    Notes NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_MedicalVisit PRIMARY KEY (VisitID),
    CONSTRAINT FK_MedicalVisit_PatientID FOREIGN KEY (PatientID)
        REFERENCES Patient(PatientID),
    CONSTRAINT FK_MedicalVisit_DoctorID FOREIGN KEY (DoctorID)
        REFERENCES Doctor(DoctorID)
);

CREATE TABLE Bacteria (
    PathogenID INT NOT NULL,
    GramType VARCHAR(15) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Bacteria PRIMARY KEY (PathogenID),
    CONSTRAINT FK_Bacteria_PathogenID FOREIGN KEY (PathogenID)
        REFERENCES Pathogen(PathogenID),
    CONSTRAINT CK_Bacteria_Gram CHECK
        (GramType IS NULL OR GramType IN
        ('Positive', 'Negative', 'Variable', 'Unknown'))
);

CREATE TABLE Virus (
    PathogenID INT NOT NULL,
    GenomeType NVARCHAR(40) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Virus PRIMARY KEY (PathogenID),
    CONSTRAINT FK_Virus_PathogenID FOREIGN KEY (PathogenID)
        REFERENCES Pathogen(PathogenID)
);

CREATE TABLE PatientSymptom (
    VisitID INT NOT NULL,
    SymptomNo INT NOT NULL,
    SymptomID INT NOT NULL,
    Severity TINYINT NOT NULL,
    DurationDays INT NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_PatientSymptom PRIMARY KEY (VisitID, SymptomNo),
    CONSTRAINT FK_PatientSymptom_VisitID FOREIGN KEY (VisitID)
        REFERENCES MedicalVisit(VisitID),
    CONSTRAINT FK_PatientSymptom_SymptomID FOREIGN KEY (SymptomID)
        REFERENCES Symptom(SymptomID),
    CONSTRAINT CK_PatientSymptom_Severity CHECK
        (Severity BETWEEN 1 AND 5),
    CONSTRAINT CK_PatientSymptom_Duration CHECK
        (DurationDays >= 0)
);

CREATE TABLE LabTest (
    LabTestID INT IDENTITY(1,1) NOT NULL,
    VisitID INT NOT NULL,
    TestName NVARCHAR(120) NOT NULL,
    TestDate DATETIME2 NOT NULL,
    TestResult NVARCHAR(500) NULL,
    TestStatus VARCHAR(12) NOT NULL DEFAULT 'Ordered',
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_LabTest PRIMARY KEY (LabTestID),
    CONSTRAINT FK_LabTest_VisitID FOREIGN KEY (VisitID)
        REFERENCES MedicalVisit(VisitID),
    CONSTRAINT CK_LabTest_Status CHECK
        (TestStatus IN ('Ordered', 'InProgress', 'Completed', 'Cancelled'))
);

CREATE TABLE Diagnosis (
    DiagnosisID INT IDENTITY(1,1) NOT NULL,
    VisitID INT NOT NULL,
    PathogenID INT NOT NULL,
    DiagnosisDate DATE NOT NULL,
    DiagnosisNotes NVARCHAR(1000) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Diagnosis PRIMARY KEY (DiagnosisID),
    CONSTRAINT FK_Diagnosis_VisitID FOREIGN KEY (VisitID)
        REFERENCES MedicalVisit(VisitID),
    CONSTRAINT FK_Diagnosis_PathogenID FOREIGN KEY (PathogenID)
        REFERENCES Pathogen(PathogenID)
);

CREATE TABLE TreatmentPlan (
    PlanID INT IDENTITY(1,1) NOT NULL,
    DiagnosisID INT NOT NULL,
    TreatmentDetails NVARCHAR(2000) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_TreatmentPlan PRIMARY KEY (PlanID),
    CONSTRAINT FK_TreatmentPlan_DiagnosisID FOREIGN KEY (DiagnosisID)
        REFERENCES Diagnosis(DiagnosisID),
    CONSTRAINT CK_TreatmentPlan_Dates CHECK
        (EndDate IS NULL OR EndDate >= StartDate)
);

CREATE TABLE RegionalAlert (
    AlertID INT IDENTITY(1,1) NOT NULL,
    RegionID INT NOT NULL,
    PathogenID INT NOT NULL,
    AlertDate DATE NOT NULL,
    ThresholdCount INT NOT NULL,
    CaseCount7Days INT NOT NULL,
    ReviewStatus VARCHAR(12) NOT NULL DEFAULT 'Pending',
    PublishedAt DATETIME2 NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_RegionalAlert PRIMARY KEY (AlertID),
    CONSTRAINT FK_RegionalAlert_RegionID FOREIGN KEY (RegionID)
        REFERENCES Region(RegionID),
    CONSTRAINT FK_RegionalAlert_PathogenID FOREIGN KEY (PathogenID)
        REFERENCES Pathogen(PathogenID),
    CONSTRAINT CK_Alert_Status CHECK
        (ReviewStatus IN ('Pending', 'Approved', 'Rejected')),
    CONSTRAINT CK_Alert_Counts CHECK
        (CaseCount7Days >= 0 AND ThresholdCount >= 0),
    CONSTRAINT CK_Alert_Published CHECK
        (PublishedAt IS NULL OR ReviewStatus = 'Approved')
);
GO

-- 2. INDEXES

CREATE INDEX IX_Patient_RegionID
ON Patient(RegionID);

CREATE INDEX IX_MedicalVisit_Patient_Date
ON MedicalVisit(PatientID, VisitDate DESC);

CREATE INDEX IX_LabTest_Visit_Status
ON LabTest(VisitID, TestStatus);

CREATE INDEX IX_Diagnosis_Pathogen_Date
ON Diagnosis(PathogenID, DiagnosisDate);

CREATE INDEX IX_RegionalAlert_Region_Pathogen_Date
ON RegionalAlert(RegionID, PathogenID, AlertDate DESC);
GO

-- 3. VIEWS

CREATE VIEW vw_VisitSummary AS
SELECT
    v.VisitID,
    v.VisitDate,
    p.PatientID,
    p.FullName AS PatientName,
    d.DoctorID,
    d.FullName AS DoctorName,
    r.City,
    r.District
FROM MedicalVisit v
JOIN Patient p ON p.PatientID = v.PatientID
JOIN Doctor d ON d.DoctorID = v.DoctorID
JOIN Region r ON r.RegionID = p.RegionID;
GO

CREATE VIEW vw_PublicRegionalAlerts AS
SELECT
    a.AlertID,
    r.City,
    r.District,
    pa.PathogenName,
    a.AlertDate,
    a.CaseCount7Days,
    a.PublishedAt
FROM RegionalAlert a
JOIN Region r ON r.RegionID = a.RegionID
JOIN Pathogen pa ON pa.PathogenID = a.PathogenID
WHERE a.ReviewStatus = 'Approved'
AND a.PublishedAt IS NOT NULL;
GO

-- 4. TRIGGERS

CREATE TRIGGER trg_LabTest_UpdatedAt
ON LabTest
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF TRIGGER_NESTLEVEL() > 1 RETURN;

    UPDATE t
    SET UpdatedAt = SYSUTCDATETIME()
    FROM LabTest t
    JOIN inserted i ON i.LabTestID = t.LabTestID;
END;
GO

CREATE TRIGGER trg_Alert_PublicationCheck
ON RegionalAlert
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM inserted
        WHERE PublishedAt IS NOT NULL
        AND ReviewStatus <> 'Approved'
    )
    BEGIN
        THROW 50001,
        'Only approved alerts may be published.', 1;
    END;
END;
GO
