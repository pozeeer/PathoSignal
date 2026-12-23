using Microsoft.EntityFrameworkCore;
using PathoSignal.Models;

namespace PathoSignal.Data;

/// <summary>
/// EF Core database context (database-first: the tables already exist, created by database/01_schema.sql).
/// The model classes in /Models were written to match that script exactly.
/// </summary>
public class PathoSignalContext : DbContext
{
    public PathoSignalContext(DbContextOptions<PathoSignalContext> options) : base(options) { }

    // 13 tables
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Pathogen> Pathogens => Set<Pathogen>();
    public DbSet<Bacteria> Bacteria => Set<Bacteria>();
    public DbSet<Virus> Viruses => Set<Virus>();
    public DbSet<Symptom> Symptoms => Set<Symptom>();
    public DbSet<MedicalVisit> MedicalVisits => Set<MedicalVisit>();
    public DbSet<PatientSymptom> PatientSymptoms => Set<PatientSymptom>();
    public DbSet<LabTest> LabTests => Set<LabTest>();
    public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
    public DbSet<TreatmentPlan> TreatmentPlans => Set<TreatmentPlan>();
    public DbSet<RegionalAlert> RegionalAlerts => Set<RegionalAlert>();

    // 2 SQL views (read-only)
    public DbSet<VisitSummary> VisitSummaries => Set<VisitSummary>();
    public DbSet<PublicRegionalAlert> PublicRegionalAlerts => Set<PublicRegionalAlert>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Tables with triggers must be declared, otherwise EF Core 8 uses an OUTPUT clause
        // that SQL Server rejects on tables with triggers.
        mb.Entity<LabTest>().ToTable(tb => tb.HasTrigger("trg_LabTest_UpdatedAt"));
        mb.Entity<RegionalAlert>().ToTable(tb => tb.HasTrigger("trg_Alert_PublicationCheck"));

        // Weak entity: composite key, SymptomNo is entered by the application (not IDENTITY).
        mb.Entity<PatientSymptom>().HasKey(ps => new { ps.VisitID, ps.SymptomNo });
        mb.Entity<PatientSymptom>().Property(ps => ps.SymptomNo).ValueGeneratedNever();

        // Specialization: Bacteria / Virus share the primary key of Pathogen (1 : 0..1).
        mb.Entity<Bacteria>().Property(b => b.PathogenID).ValueGeneratedNever();
        mb.Entity<Bacteria>()
            .HasOne(b => b.Pathogen).WithOne(p => p.Bacteria)
            .HasForeignKey<Bacteria>(b => b.PathogenID);

        mb.Entity<Virus>().Property(v => v.PathogenID).ValueGeneratedNever();
        mb.Entity<Virus>()
            .HasOne(v => v.Pathogen).WithOne(p => p.Virus)
            .HasForeignKey<Virus>(v => v.PathogenID);

        // The 11 one-to-many relationships of the ER model
        mb.Entity<Patient>().HasOne(p => p.Region).WithMany(r => r.Patients).HasForeignKey(p => p.RegionID);                     // LivesIn
        mb.Entity<MedicalVisit>().HasOne(v => v.Patient).WithMany(p => p.MedicalVisits).HasForeignKey(v => v.PatientID);       // HasVisit
        mb.Entity<MedicalVisit>().HasOne(v => v.Doctor).WithMany(d => d.MedicalVisits).HasForeignKey(v => v.DoctorID);         // Conducts
        mb.Entity<PatientSymptom>().HasOne(ps => ps.Visit).WithMany(v => v.PatientSymptoms).HasForeignKey(ps => ps.VisitID);   // HasSymptom
        mb.Entity<PatientSymptom>().HasOne(ps => ps.Symptom).WithMany(s => s.PatientSymptoms).HasForeignKey(ps => ps.SymptomID); // Describes
        mb.Entity<LabTest>().HasOne(t => t.Visit).WithMany(v => v.LabTests).HasForeignKey(t => t.VisitID);                     // HasTest
        mb.Entity<Diagnosis>().HasOne(d => d.Visit).WithMany(v => v.Diagnoses).HasForeignKey(d => d.VisitID);                 // HasDiagnosis
        mb.Entity<Diagnosis>().HasOne(d => d.Pathogen).WithMany(p => p.Diagnoses).HasForeignKey(d => d.PathogenID);           // Causes
        mb.Entity<TreatmentPlan>().HasOne(t => t.Diagnosis).WithMany(d => d.TreatmentPlans).HasForeignKey(t => t.DiagnosisID); // HasPlan
        mb.Entity<RegionalAlert>().HasOne(a => a.Region).WithMany(r => r.RegionalAlerts).HasForeignKey(a => a.RegionID);       // HasAlert
        mb.Entity<RegionalAlert>().HasOne(a => a.Pathogen).WithMany(p => p.RegionalAlerts).HasForeignKey(a => a.PathogenID);  // AlertFor

        // Views
        mb.Entity<VisitSummary>().HasNoKey().ToView("vw_VisitSummary");
        mb.Entity<PublicRegionalAlert>().HasNoKey().ToView("vw_PublicRegionalAlerts");

        // Course rule: NO cascade delete. Deleting a parent that still has children is blocked;
        // services must check for related records and show a message instead.
        foreach (var fk in mb.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }

    public override int SaveChanges()
    {
        ApplyTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        ApplyTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    /// <summary>Sets CreatedAt on insert and UpdatedAt on insert/update for every table.</summary>
    private void ApplyTimestamps()
    {
        var now = DateTime.UtcNow;
        foreach (var entry in ChangeTracker.Entries<ITimestamped>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = now;
                entry.Entity.UpdatedAt = now;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAt = now;
                entry.Property(nameof(ITimestamped.CreatedAt)).IsModified = false;
            }
        }
    }
}
