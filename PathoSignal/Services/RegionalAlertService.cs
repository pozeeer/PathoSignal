using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// Regional alerts: CRUD + review workflow (Approve / Reject / Publish).
/// Publishing a non-approved alert is blocked by the database (CHECK CK_Alert_Published + trigger trg_Alert_PublicationCheck).
/// </summary>
public class RegionalAlertService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public RegionalAlertService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: JOIN Region and Pathogen. Search by city/district/pathogen, filter by ReviewStatus. Order by AlertDate DESC.</summary>
    public async Task<List<RegionalAlert>> GetAllAsync(string? search = null, string? status = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.RegionalAlerts.AsNoTracking()
            .Include(a => a.Region)
            .Include(a => a.Pathogen)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Region!.City.Contains(search)
                                  || a.Region!.District.Contains(search)
                                  || a.Pathogen!.PathogenName.Contains(search));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => a.ReviewStatus == status);

        return await query.OrderByDescending(a => a.AlertDate).ThenByDescending(a => a.AlertID).ToListAsync();
    }

    public async Task<RegionalAlert?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.RegionalAlerts.AsNoTracking().FirstOrDefaultAsync(a => a.AlertID == id);
    }

    public async Task CreateAsync(RegionalAlert item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.RegionalAlerts.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(RegionalAlert item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>No child tables - simply delete.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var alert = await db.RegionalAlerts.FindAsync(id);
        if (alert is null)
            return "Alert not found.";

        db.RegionalAlerts.Remove(alert);
        await db.SaveChangesAsync();
        return null;
    }

    public async Task ApproveAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var alert = await FindAsync(db, id);
        alert.ReviewStatus = "Approved";
        await db.SaveChangesAsync();
    }

    /// <summary>A rejected alert can't stay published (CHECK), so PublishedAt is cleared.</summary>
    public async Task RejectAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var alert = await FindAsync(db, id);
        alert.ReviewStatus = "Rejected";
        alert.PublishedAt = null;
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Sets PublishedAt. No check in C# on purpose: if the alert is not Approved,
    /// the database rejects it (CHECK + trigger) and the page shows that SQL Server error.
    /// </summary>
    public async Task PublishAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var alert = await FindAsync(db, id);
        alert.PublishedAt = DateTime.Now;
        await db.SaveChangesAsync();
    }

    /// <summary>Number of diagnoses in the last 7 days for patients of this region with this pathogen (JOIN over 3 tables).</summary>
    public async Task<int> CountCasesLast7DaysAsync(int regionId, int pathogenId)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        var from = DateTime.Today.AddDays(-7);

        return await db.Diagnoses.CountAsync(d =>
            d.PathogenID == pathogenId &&
            d.Visit!.Patient!.RegionID == regionId &&
            d.DiagnosisDate >= from);
    }

    private static async Task<RegionalAlert> FindAsync(PathoSignalContext db, int id) =>
        await db.RegionalAlerts.FindAsync(id) ?? throw new InvalidOperationException("Alert not found.");
}
