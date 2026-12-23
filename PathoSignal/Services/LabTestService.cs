using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class LabTestService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public LabTestService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Visit).ThenInclude(Patient). Search by TestName or patient name, filter by TestStatus if given. Order by TestDate DESC.</summary>
    public Task<List<LabTest>> GetAllAsync(string? search = null, string? status = null)
        => throw new NotImplementedException("TODO (Yagmur): LabTestService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<LabTest?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): LabTestService.GetByIdAsync");

    /// <summary>CREATE: db.LabTests.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(LabTest item)
        => throw new NotImplementedException("TODO (Yagmur): LabTestService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(LabTest item)
        => throw new NotImplementedException("TODO (Yagmur): LabTestService.UpdateAsync");

    /// <summary>DELETE (no cascade!): No child tables - simply delete. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): LabTestService.DeleteAsync");
}
