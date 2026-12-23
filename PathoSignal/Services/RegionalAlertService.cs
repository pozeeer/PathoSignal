using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Efe): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Extra methods to add: ApproveAsync(int id) and PublishAsync(int id) (publish only when Approved - the DB CHECK + trigger also enforce it), and optionally a method that counts Diagnosis rows per region+pathogen in the last 7 days to propose new alerts.
/// </summary>
public class RegionalAlertService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public RegionalAlertService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Region) and Include(Pathogen). Filter by ReviewStatus if given. Order by AlertDate DESC.</summary>
    public Task<List<RegionalAlert>> GetAllAsync(string? search = null, string? status = null)
        => throw new NotImplementedException("TODO (Efe): RegionalAlertService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<RegionalAlert?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Efe): RegionalAlertService.GetByIdAsync");

    /// <summary>CREATE: db.RegionalAlerts.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(RegionalAlert item)
        => throw new NotImplementedException("TODO (Efe): RegionalAlertService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(RegionalAlert item)
        => throw new NotImplementedException("TODO (Efe): RegionalAlertService.UpdateAsync");

    /// <summary>DELETE (no cascade!): No child tables - simply delete. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Efe): RegionalAlertService.DeleteAsync");
}
