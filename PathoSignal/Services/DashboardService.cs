using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Efe): statistics for the Home page (course question: "Data grouping - describe the Home Page with a LINQ query").
/// Example of a grouping query:
///   db.Diagnoses
///     .Where(d => d.DiagnosisDate >= DateTime.Today.AddDays(-30))
///     .GroupBy(d => d.Visit!.Patient!.Region!.City)
///     .Select(g => new CountItem(g.Key, g.Count()))
///     .OrderByDescending(x => x.Count)
///     .ToListAsync();
/// </summary>
public class DashboardService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DashboardService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>Total rows: patients, visits, diagnoses, pending lab tests, pending alerts.</summary>
    public Task<DashboardTotals> GetTotalsAsync()
        => throw new NotImplementedException("TODO (Efe): DashboardService.GetTotalsAsync");

    /// <summary>GroupBy: number of diagnoses per city.</summary>
    public Task<List<CountItem>> GetCasesByCityAsync()
        => throw new NotImplementedException("TODO (Efe): DashboardService.GetCasesByCityAsync");

    /// <summary>GroupBy: number of diagnoses per pathogen type (Bacteria vs Virus).</summary>
    public Task<List<CountItem>> GetCasesByPathogenTypeAsync()
        => throw new NotImplementedException("TODO (Efe): DashboardService.GetCasesByPathogenTypeAsync");

    /// <summary>GroupBy: most common symptoms.</summary>
    public Task<List<CountItem>> GetTopSymptomsAsync(int top = 5)
        => throw new NotImplementedException("TODO (Efe): DashboardService.GetTopSymptomsAsync");
}

public record CountItem(string Label, int Count);

public record DashboardTotals(int Patients, int Visits, int Diagnoses, int PendingLabTests, int PendingAlerts);
