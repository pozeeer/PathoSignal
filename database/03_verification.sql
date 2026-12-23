-- PathoSignal - STEP 3 of 3: verification
USE PathoSignal;
GO

-- Object counts (expected: 13 tables, 2 views, 2 triggers, 5 custom indexes)

SELECT
    (SELECT COUNT(*)
     FROM sys.tables
     WHERE name IN (
       'Region','Doctor','Patient','Pathogen','Symptom',
       'MedicalVisit','Bacteria','Virus','PatientSymptom',
       'LabTest','Diagnosis','TreatmentPlan','RegionalAlert'
     )) AS TotalTables,

    (SELECT COUNT(*)
     FROM sys.views
     WHERE name IN (
       'vw_VisitSummary','vw_PublicRegionalAlerts'
     )) AS TotalViews,

    (SELECT COUNT(*)
     FROM sys.triggers
     WHERE name IN (
       'trg_LabTest_UpdatedAt',
       'trg_Alert_PublicationCheck'
     )) AS TotalTriggers,

    (SELECT COUNT(*)
     FROM sys.indexes
     WHERE name IN (
       'IX_Patient_RegionID',
       'IX_MedicalVisit_Patient_Date',
       'IX_LabTest_Visit_Status',
       'IX_Diagnosis_Pathogen_Date',
       'IX_RegionalAlert_Region_Pathogen_Date'
     )) AS TotalCustomIndexes;

SELECT * FROM vw_VisitSummary;

SELECT * FROM vw_PublicRegionalAlerts;
GO
-- Row counts (requirement: at least 10 rows in every table)
SELECT 'Region' AS TableName, COUNT(*) AS RowCnt FROM Region
UNION ALL SELECT 'Doctor', COUNT(*) FROM Doctor
UNION ALL SELECT 'Patient', COUNT(*) FROM Patient
UNION ALL SELECT 'Pathogen', COUNT(*) FROM Pathogen
UNION ALL SELECT 'Bacteria', COUNT(*) FROM Bacteria
UNION ALL SELECT 'Virus', COUNT(*) FROM Virus
UNION ALL SELECT 'Symptom', COUNT(*) FROM Symptom
UNION ALL SELECT 'MedicalVisit', COUNT(*) FROM MedicalVisit
UNION ALL SELECT 'PatientSymptom', COUNT(*) FROM PatientSymptom
UNION ALL SELECT 'LabTest', COUNT(*) FROM LabTest
UNION ALL SELECT 'Diagnosis', COUNT(*) FROM Diagnosis
UNION ALL SELECT 'TreatmentPlan', COUNT(*) FROM TreatmentPlan
UNION ALL SELECT 'RegionalAlert', COUNT(*) FROM RegionalAlert;
GO
