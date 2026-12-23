# PathoSignal – CMPE 232 (Section 2, Group 10)

Infectious disease detection, treatment management and regional monitoring.

**Stack:** Blazor Web App (.NET 8, interactive server) · Entity Framework Core 8 · LINQ · Microsoft SQL Server

**Demo:** Saturday 26 December, 12:00–12:20, room G003. Bring your own laptop with the project running.

---

## 1. Setup (every team member, ~20 min)

1. Install **Visual Studio 2022 (17.8 or newer) or Visual Studio 2026** with the workload **"ASP.NET and web development"**.
2. Install **SQL Server (Developer edition)** and **SSMS**, if you don't have them yet.
3. In SSMS run the scripts in `database/` **in this order**:
   1. `01_schema.sql` – tables, indexes, views, triggers
   2. `02_seed_data.sql` – sample data (10+ rows in every table)
   3. `03_verification.sql` – must show 13 tables, 2 views, 2 triggers, 5 indexes and ≥10 rows per table
4. Open `PathoSignal.sln` in Visual Studio.
5. Check the connection string in `PathoSignal/appsettings.json`:
   - default SQL Server instance: `Server=localhost;...` (already set)
   - SQL Server Express: change it to `Server=.\\SQLEXPRESS;...` (in JSON the backslash is written twice)
6. Press **F5**. The site opens in the browser. The **Regions** page already works end to end – use it to check that the database connection is OK.

> If the database already exists from an older script, drop it first (`DROP DATABASE PathoSignal;`) and run the three scripts again, so the IDs in the seed data match.

---

## 2. How the project is organised

```
database/                 SQL scripts (schema, seed data, verification)
PathoSignal/
  Models/                 one C# class per table (+ ViewModels.cs for the 2 SQL views)
  Data/PathoSignalContext.cs   EF Core DbContext: relationships, composite key, triggers,
                               NO cascade delete, automatic CreatedAt/UpdatedAt
  Services/               one service per table – ALL database code (LINQ) lives here
  Components/Pages/       one .razor page per table – UI only, calls the services
  Components/Layout/      main layout + side menu
  Program.cs              registers the DbContext factory and all services
```

**Flow:** `Page (.razor)` → `Service` → `PathoSignalContext (EF Core)` → `SQL Server`

### The pattern – copy it, don't invent a new one
- `Services/RegionService.cs` and `Components/Pages/Regions.razor` are a **complete working example** of list + search + sort + create + edit + delete + validation + error messages.
- Every other service already has the **method names and parameters fixed** (`GetAllAsync`, `GetByIdAsync`, `CreateAsync`, `UpdateAsync`, `DeleteAsync`). Pages call exactly these names, so **do not rename them**. Just replace each `throw new NotImplementedException(...)` with real code.
- Every placeholder page says who builds it and which services it uses.

### Rules from the course
- **No cascade delete.** Already enforced in `PathoSignalContext`. `DeleteAsync` must check for related rows first and **return an error message** instead of deleting (see `RegionService.DeleteAsync`).
- **At least 10 rows in every table** – `02_seed_data.sql` already does this. Don't delete seed data before the demo.
- **Foreign keys are chosen from dropdowns** (`InputSelect`), never typed as numbers.
- **Modification date is saved automatically** – done in `PathoSignalContext.SaveChanges` (and by the LabTest trigger).

---

## 3. Tasks

### Vladislav – project skeleton ✅ + pages
- [x] Project skeleton, models, DbContext, example Regions page/service, seed data
- [ ] `Doctors.razor`
- [ ] `MedicalVisits.razor` (dropdowns: patient, doctor)
- [ ] `LabTests.razor` (status filter, status dropdown)
- [ ] `Diagnoses.razor` (dropdowns: visit, pathogen)
- [ ] `Treatments.razor` (dropdown: diagnosis)

### Yağmur – services + Patients page
- [ ] `PatientService.cs`
- [ ] `DoctorService.cs`
- [ ] `MedicalVisitService.cs`
- [ ] `LabTestService.cs`
- [ ] `DiagnosisService.cs` (rule: diagnosis only when all tests of the visit are completed)
- [ ] `TreatmentPlanService.cs`
- [ ] `Patients.razor` (dropdown: region, show calculated Age)

### Efe – everything else
- [ ] `SymptomService.cs` + `Symptoms.razor`
- [ ] `PatientSymptomService.cs` + `PatientSymptoms.razor` (weak entity, composite key)
- [ ] `PathogenService.cs` + `Pathogens.razor` (Bacteria/Virus subtype, one transaction)
- [ ] `RegionalAlertService.cs` + `RegionalAlerts.razor` (approve / reject / publish)
- [ ] `PublicAlerts.razor` (reads the SQL view `vw_PublicRegionalAlerts`)
- [ ] `DashboardService.cs` + `Home.razor` (statistics with LINQ `GroupBy`)

### Everyone – before Saturday
- [ ] Run the full demo once on **each laptop** (Friday evening)
- [ ] Each member can explain one Create, Edit, Delete, List (filter/sort) and Join query in our code (see the question list)

---

## 4. Git workflow

```bash
git clone <repo-url>
git pull                      # ALWAYS before you start working
# ... work on YOUR files only ...
git add .
git commit -m "Doctors page: list, search, create, edit, delete"
git pull                      # get the others' changes first
git push
```
Work only on the files assigned to you – then there are no merge conflicts.

---

## 5. Notes for the questions

- **Database connectivity / EDMX:** EF Core does not support EDMX (that was the old Entity Framework 6). We use the **database-first** approach: the database is created by our SQL scripts and the C# model classes + `DbContext` map to it. (`Scaffold-DbContext` is the EF Core tool that generates the same classes automatically.)
- **DbContext factory:** in Blazor Server one user connection lives for a long time, so each service method creates a short-lived `DbContext` from `IDbContextFactory`.
- **Triggers + EF Core:** tables with triggers are declared with `HasTrigger(...)`, otherwise EF Core 8 generates an `OUTPUT` clause that SQL Server rejects.
- **Transactions:** `SaveChangesAsync()` is already one transaction. For several steps (Pathogen + Bacteria/Virus row) we use `BeginTransactionAsync()` / `CommitAsync()`.
