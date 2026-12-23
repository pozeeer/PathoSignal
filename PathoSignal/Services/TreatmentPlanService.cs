using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class TreatmentPlanService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public TreatmentPlanService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Diagnosis).ThenInclude(Visit).ThenInclude(Patient) and Include(Diagnosis).ThenInclude(Pathogen). Search by patient name or TreatmentDetails. Order by StartDate DESC.</summary>
    public Task<List<TreatmentPlan>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Yagmur): TreatmentPlanService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<TreatmentPlan?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): TreatmentPlanService.GetByIdAsync");

    /// <summary>CREATE: db.TreatmentPlans.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(TreatmentPlan item)
        => throw new NotImplementedException("TODO (Yagmur): TreatmentPlanService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(TreatmentPlan item)
        => throw new NotImplementedException("TODO (Yagmur): TreatmentPlanService.UpdateAsync");

    /// <summary>DELETE (no cascade!): No child tables - simply delete. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): TreatmentPlanService.DeleteAsync");
}
