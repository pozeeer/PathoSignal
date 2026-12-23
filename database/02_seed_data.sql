-- PathoSignal - STEP 2 of 3: sample data
-- Run right after 01_schema.sql on the fresh database (IDs below assume IDENTITY starts at 1).
-- Every table gets at least 10 rows (course requirement).
-- Dates are relative to "today", so the 7-day statistics always look realistic during the demo.

USE PathoSignal;
GO

-- REGIONS (12)
INSERT INTO Region (City, District) VALUES
('Ankara', 'Cankaya'),        -- 1
('Ankara', 'Kecioren'),       -- 2
('Ankara', 'Yenimahalle'),    -- 3
('Istanbul', 'Kadikoy'),      -- 4
('Istanbul', 'Besiktas'),     -- 5
('Istanbul', 'Uskudar'),      -- 6
('Izmir', 'Konak'),           -- 7
('Izmir', 'Bornova'),         -- 8
('Bursa', 'Osmangazi'),       -- 9
('Antalya', 'Muratpasa'),     -- 10
('Eskisehir', 'Tepebasi'),    -- 11
('Konya', 'Selcuklu');        -- 12

-- DOCTORS (10)
INSERT INTO Doctor (FullName, Specialty) VALUES
('Mehmet Demir', 'Infectious Diseases'),   -- 1
('Elif Yildiz', 'Internal Medicine'),      -- 2
('Ahmet Celik', 'Pulmonology'),            -- 3
('Zeynep Arslan', 'Family Medicine'),      -- 4
('Can Ozturk', 'Pediatrics'),              -- 5
('Selin Aydin', 'Infectious Diseases'),    -- 6
('Burak Kaya', 'Emergency Medicine'),      -- 7
('Deniz Sahin', 'Gastroenterology'),       -- 8
('Ayse Korkmaz', 'Microbiology'),          -- 9
('Emre Polat', 'Internal Medicine');       -- 10

-- PATIENTS (12)
INSERT INTO Patient (RegionID, FullName, DateOfBirth) VALUES
(1, 'Ayse Kaya', '2002-05-15'),       -- 1
(1, 'Mert Yilmaz', '1995-11-02'),     -- 2
(1, 'Hande Ozdemir', '1988-03-21'),   -- 3
(2, 'Kerem Acar', '1979-07-30'),      -- 4
(3, 'Ebru Gunes', '2010-01-12'),      -- 5
(4, 'Onur Tekin', '1992-09-05'),      -- 6
(5, 'Gizem Erdem', '1985-12-18'),     -- 7
(6, 'Serkan Dogan', '1970-04-25'),    -- 8
(7, 'Nisa Cakir', '2001-08-09'),      -- 9
(8, 'Tolga Bulut', '1998-02-14'),     -- 10
(9, 'Derya Kurt', '1965-06-03'),      -- 11
(10, 'Berk Aksoy', '2015-10-27');     -- 12

-- PATHOGENS (20): IDs 1-10 are viruses, IDs 11-20 are bacteria
INSERT INTO Pathogen (PathogenName, PathogenType) VALUES
('Influenza A', 'Virus'),                    -- 1
('Influenza B', 'Virus'),                    -- 2
('SARS-CoV-2', 'Virus'),                     -- 3
('Measles virus', 'Virus'),                  -- 4
('Hepatitis A virus', 'Virus'),              -- 5
('Hepatitis B virus', 'Virus'),              -- 6
('Norovirus', 'Virus'),                      -- 7
('Rotavirus', 'Virus'),                      -- 8
('Varicella-zoster virus', 'Virus'),         -- 9
('Respiratory syncytial virus', 'Virus'),    -- 10
('Escherichia coli', 'Bacteria'),            -- 11
('Salmonella enterica', 'Bacteria'),         -- 12
('Streptococcus pneumoniae', 'Bacteria'),    -- 13
('Mycobacterium tuberculosis', 'Bacteria'),  -- 14
('Staphylococcus aureus', 'Bacteria'),       -- 15
('Neisseria meningitidis', 'Bacteria'),      -- 16
('Haemophilus influenzae', 'Bacteria'),      -- 17
('Bordetella pertussis', 'Bacteria'),        -- 18
('Legionella pneumophila', 'Bacteria'),      -- 19
('Clostridioides difficile', 'Bacteria');    -- 20

-- VIRUS subtype rows (10)
INSERT INTO Virus (PathogenID, GenomeType) VALUES
(1, 'RNA'), (2, 'RNA'), (3, 'RNA'), (4, 'RNA'), (5, 'RNA'),
(6, 'DNA'), (7, 'RNA'), (8, 'RNA'), (9, 'DNA'), (10, 'RNA');

-- BACTERIA subtype rows (10)
INSERT INTO Bacteria (PathogenID, GramType) VALUES
(11, 'Negative'), (12, 'Negative'), (13, 'Positive'), (14, 'Variable'), (15, 'Positive'),
(16, 'Negative'), (17, 'Negative'), (18, 'Negative'), (19, 'Negative'), (20, 'Positive');

-- SYMPTOM catalog (12)
INSERT INTO Symptom (SymptomName, Description) VALUES
('Fever', 'High body temperature'),                       -- 1
('Cough', 'Dry or productive cough'),                     -- 2
('Sore throat', 'Pain or irritation in the throat'),      -- 3
('Headache', 'Pain in the head'),                         -- 4
('Fatigue', 'Tiredness and lack of energy'),              -- 5
('Diarrhea', 'Frequent loose or watery stools'),          -- 6
('Nausea', 'Feeling of sickness'),                        -- 7
('Rash', 'Red spots or patches on the skin'),             -- 8
('Shortness of breath', 'Difficulty breathing'),          -- 9
('Muscle pain', 'Aches in the muscles'),                  -- 10
('Vomiting', 'Throwing up stomach contents'),             -- 11
('Abdominal pain', 'Pain in the stomach area');           -- 12

-- MEDICAL VISITS (15)
INSERT INTO MedicalVisit (PatientID, DoctorID, VisitDate, Notes) VALUES
(1, 1, DATEADD(DAY, -2, SYSUTCDATETIME()), 'Patient has fever'),            -- 1
(2, 1, DATEADD(DAY, -3, SYSUTCDATETIME()), 'High fever and cough'),         -- 2
(3, 6, DATEADD(DAY, -4, SYSUTCDATETIME()), 'Fever and muscle pain'),        -- 3
(4, 2, DATEADD(DAY, -5, SYSUTCDATETIME()), 'Persistent cough'),             -- 4
(5, 5, DATEADD(DAY, -6, SYSUTCDATETIME()), 'Child with fever and rash'),    -- 5
(6, 3, DATEADD(DAY, -8, SYSUTCDATETIME()), 'Shortness of breath'),          -- 6
(7, 4, DATEADD(DAY, -9, SYSUTCDATETIME()), 'Diarrhea and nausea'),          -- 7
(8, 8, DATEADD(DAY, -10, SYSUTCDATETIME()), 'Abdominal pain and vomiting'), -- 8
(9, 7, DATEADD(DAY, -12, SYSUTCDATETIME()), 'Fever and sore throat'),       -- 9
(10, 2, DATEADD(DAY, -14, SYSUTCDATETIME()), 'Headache and fatigue'),       -- 10
(11, 3, DATEADD(DAY, -16, SYSUTCDATETIME()), 'Chronic cough'),              -- 11
(12, 5, DATEADD(DAY, -18, SYSUTCDATETIME()), 'Diarrhea'),                   -- 12
(1, 1, DATEADD(DAY, -1, SYSUTCDATETIME()), 'Follow-up visit'),              -- 13
(2, 6, DATEADD(DAY, -1, SYSUTCDATETIME()), 'Follow-up visit'),              -- 14
(6, 10, DATEADD(DAY, -20, SYSUTCDATETIME()), 'Routine check');              -- 15

-- PATIENT SYMPTOMS (20) - weak entity, key = (VisitID, SymptomNo)
INSERT INTO PatientSymptom (VisitID, SymptomNo, SymptomID, Severity, DurationDays) VALUES
(1, 1, 1, 3, 2),
(2, 1, 1, 4, 3), (2, 2, 2, 3, 3),
(3, 1, 1, 3, 2), (3, 2, 10, 2, 2),
(4, 1, 2, 3, 10),
(5, 1, 1, 4, 2), (5, 2, 8, 3, 1),
(6, 1, 9, 4, 4),
(7, 1, 6, 3, 2), (7, 2, 7, 2, 2),
(8, 1, 12, 4, 1), (8, 2, 11, 3, 1),
(9, 1, 1, 3, 3), (9, 2, 3, 3, 3),
(10, 1, 4, 2, 5), (10, 2, 5, 2, 5),
(11, 1, 2, 3, 30),
(12, 1, 6, 3, 3),
(15, 1, 5, 1, 7);

-- LAB TESTS (15)
INSERT INTO LabTest (VisitID, TestName, TestDate, TestResult, TestStatus) VALUES
(1, 'Influenza Test', DATEADD(DAY, -2, SYSUTCDATETIME()), 'Positive', 'Completed'),
(2, 'Influenza Test', DATEADD(DAY, -3, SYSUTCDATETIME()), 'Positive', 'Completed'),
(3, 'Influenza Test', DATEADD(DAY, -4, SYSUTCDATETIME()), 'Positive', 'Completed'),
(4, 'Chest X-Ray', DATEADD(DAY, -5, SYSUTCDATETIME()), 'Signs of pneumonia', 'Completed'),
(4, 'Sputum Culture', DATEADD(DAY, -5, SYSUTCDATETIME()), 'Streptococcus pneumoniae detected', 'Completed'),
(5, 'Measles IgM Antibody', DATEADD(DAY, -6, SYSUTCDATETIME()), 'Positive', 'Completed'),
(6, 'RSV PCR', DATEADD(DAY, -8, SYSUTCDATETIME()), 'Positive', 'Completed'),
(7, 'Stool Culture', DATEADD(DAY, -9, SYSUTCDATETIME()), 'Salmonella detected', 'Completed'),
(8, 'Stool Culture', DATEADD(DAY, -10, SYSUTCDATETIME()), 'E. coli detected', 'Completed'),
(9, 'Influenza Test', DATEADD(DAY, -12, SYSUTCDATETIME()), 'Positive (Influenza B)', 'Completed'),
(10, 'SARS-CoV-2 PCR', DATEADD(DAY, -14, SYSUTCDATETIME()), 'Positive', 'Completed'),
(11, 'Tuberculin Skin Test', DATEADD(DAY, -16, SYSUTCDATETIME()), 'Positive', 'Completed'),
(12, 'Rotavirus Antigen Test', DATEADD(DAY, -18, SYSUTCDATETIME()), 'Positive', 'Completed'),
(13, 'Influenza Test', DATEADD(DAY, -1, SYSUTCDATETIME()), NULL, 'Ordered'),
(14, 'Complete Blood Count', DATEADD(DAY, -1, SYSUTCDATETIME()), NULL, 'InProgress');

-- DIAGNOSES (12)
INSERT INTO Diagnosis (VisitID, PathogenID, DiagnosisDate, DiagnosisNotes) VALUES
(1, 1, CONVERT(date, DATEADD(DAY, -2, SYSUTCDATETIME())), 'Influenza infection'),           -- 1
(2, 1, CONVERT(date, DATEADD(DAY, -3, SYSUTCDATETIME())), 'Influenza A, high fever'),       -- 2
(3, 1, CONVERT(date, DATEADD(DAY, -4, SYSUTCDATETIME())), 'Influenza A'),                  -- 3
(4, 13, CONVERT(date, DATEADD(DAY, -5, SYSUTCDATETIME())), 'Community-acquired pneumonia'), -- 4
(5, 4, CONVERT(date, DATEADD(DAY, -6, SYSUTCDATETIME())), 'Measles'),                      -- 5
(6, 10, CONVERT(date, DATEADD(DAY, -8, SYSUTCDATETIME())), 'RSV infection'),               -- 6
(7, 12, CONVERT(date, DATEADD(DAY, -9, SYSUTCDATETIME())), 'Salmonellosis'),               -- 7
(8, 11, CONVERT(date, DATEADD(DAY, -10, SYSUTCDATETIME())), 'E. coli gastroenteritis'),    -- 8
(9, 2, CONVERT(date, DATEADD(DAY, -12, SYSUTCDATETIME())), 'Influenza B'),                 -- 9
(10, 3, CONVERT(date, DATEADD(DAY, -14, SYSUTCDATETIME())), 'COVID-19, mild'),             -- 10
(11, 14, CONVERT(date, DATEADD(DAY, -16, SYSUTCDATETIME())), 'Latent tuberculosis'),       -- 11
(12, 8, CONVERT(date, DATEADD(DAY, -18, SYSUTCDATETIME())), 'Rotavirus gastroenteritis');  -- 12

-- TREATMENT PLANS (12)
INSERT INTO TreatmentPlan (DiagnosisID, TreatmentDetails, StartDate, EndDate) VALUES
(1, 'Rest and follow-up', CONVERT(date, DATEADD(DAY, -2, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, 3, SYSUTCDATETIME()))),
(2, 'Oseltamivir 75 mg twice daily for 5 days', CONVERT(date, DATEADD(DAY, -3, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, 2, SYSUTCDATETIME()))),
(3, 'Oseltamivir 75 mg twice daily, fluids', CONVERT(date, DATEADD(DAY, -4, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, 1, SYSUTCDATETIME()))),
(4, 'Amoxicillin 1 g three times daily for 7 days', CONVERT(date, DATEADD(DAY, -5, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, 2, SYSUTCDATETIME()))),
(5, 'Supportive care, vitamin A, isolation', CONVERT(date, DATEADD(DAY, -6, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, 4, SYSUTCDATETIME()))),
(6, 'Supportive care, oxygen if needed', CONVERT(date, DATEADD(DAY, -8, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -1, SYSUTCDATETIME()))),
(7, 'Oral rehydration, monitoring', CONVERT(date, DATEADD(DAY, -9, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -4, SYSUTCDATETIME()))),
(8, 'Oral rehydration, light diet', CONVERT(date, DATEADD(DAY, -10, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -5, SYSUTCDATETIME()))),
(9, 'Rest, fluids, antipyretics', CONVERT(date, DATEADD(DAY, -12, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -7, SYSUTCDATETIME()))),
(10, 'Isolation, symptomatic treatment', CONVERT(date, DATEADD(DAY, -14, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -7, SYSUTCDATETIME()))),
(11, 'Isoniazid daily for 6 months', CONVERT(date, DATEADD(DAY, -16, SYSUTCDATETIME())), NULL),
(12, 'Oral rehydration therapy', CONVERT(date, DATEADD(DAY, -18, SYSUTCDATETIME())), CONVERT(date, DATEADD(DAY, -14, SYSUTCDATETIME())));

-- REGIONAL ALERTS (10)
-- Rule from CHECK + trigger: PublishedAt may be set only when ReviewStatus = 'Approved'.
INSERT INTO RegionalAlert (RegionID, PathogenID, AlertDate, ThresholdCount, CaseCount7Days, ReviewStatus, PublishedAt) VALUES
(1, 1, CONVERT(date, SYSUTCDATETIME()), 5, 8, 'Approved', SYSUTCDATETIME()),
(2, 1, CONVERT(date, DATEADD(DAY, -1, SYSUTCDATETIME())), 5, 6, 'Pending', NULL),
(4, 3, CONVERT(date, DATEADD(DAY, -2, SYSUTCDATETIME())), 10, 12, 'Approved', DATEADD(DAY, -1, SYSUTCDATETIME())),
(5, 12, CONVERT(date, DATEADD(DAY, -3, SYSUTCDATETIME())), 4, 5, 'Rejected', NULL),
(7, 7, CONVERT(date, DATEADD(DAY, -4, SYSUTCDATETIME())), 6, 9, 'Approved', DATEADD(DAY, -3, SYSUTCDATETIME())),
(8, 4, CONVERT(date, DATEADD(DAY, -5, SYSUTCDATETIME())), 3, 4, 'Pending', NULL),
(9, 14, CONVERT(date, DATEADD(DAY, -6, SYSUTCDATETIME())), 2, 3, 'Approved', NULL),
(10, 8, CONVERT(date, DATEADD(DAY, -7, SYSUTCDATETIME())), 5, 7, 'Approved', DATEADD(DAY, -6, SYSUTCDATETIME())),
(11, 2, CONVERT(date, DATEADD(DAY, -8, SYSUTCDATETIME())), 5, 5, 'Rejected', NULL),
(3, 10, CONVERT(date, DATEADD(DAY, -9, SYSUTCDATETIME())), 4, 6, 'Pending', NULL);
GO
