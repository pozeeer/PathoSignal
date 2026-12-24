using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// Statistics for the Home page (course question: "Data grouping - describe the Home Page with a LINQ query").
/// </summary>
public class DashboardService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DashboardService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>Total rows: patients, visits, diagnoses, pending lab tests, pending alerts.</summary>
    public async Task<DashboardTotals> GetTotalsAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return new DashboardTotals(
            Patients: await db.Patients.CountAsync(),
            Visits: await db.MedicalVisits.CountAsync(),
            Diagnoses: await db.Diagnoses.CountAsync(),
            PendingLabTests: await db.LabTests.CountAsync(t => t.TestStatus == "Ordered" || t.TestStatus == "InProgress"),
            PendingAlerts: await db.RegionalAlerts.CountAsync(a => a.ReviewStatus == "Pending"));
    }

    /// <summary>GroupBy: number of diagnoses per city (Diagnosis -> Visit -> Patient -> Region).</summary>
    public async Task<List<CountItem>> GetCasesByCityAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return await db.Diagnoses
            .GroupBy(d => d.Visit!.Patient!.Region!.City)
            .Select(g => new { Label = g.Key, Count = g.Count() })   // anonymous type: translatable to SQL
            .OrderByDescending(x => x.Count)
            .Select(x => new CountItem(x.Label, x.Count))
            .ToListAsync();
    }

    /// <summary>GroupBy: number of diagnoses per pathogen type (Bacteria vs Virus).</summary>
    public async Task<List<CountItem>> GetCasesByPathogenTypeAsync()
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return await db.Diagnoses
            .GroupBy(d => d.Pathogen!.PathogenType)
            .Select(g => new { Label = g.Key, Count = g.Count() })   // anonymous type: translatable to SQL
            .OrderByDescending(x => x.Count)
            .Select(x => new CountItem(x.Label, x.Count))
            .ToListAsync();
    }

    /// <summary>GroupBy: most common symptoms.</summary>
    public async Task<List<CountItem>> GetTopSymptomsAsync(int top = 5)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        return await db.PatientSymptoms
            .GroupBy(ps => ps.Symptom!.SymptomName)
            .Select(g => new { Label = g.Key, Count = g.Count() })   // anonymous type: translatable to SQL
            .OrderByDescending(x => x.Count)
            .Take(top)
            .Select(x => new CountItem(x.Label, x.Count))
            .ToListAsync();
    }
}

public record CountItem(string Label, int Count);

public record DashboardTotals(int Patients, int Visits, int Diagnoses, int PendingLabTests, int PendingAlerts);
