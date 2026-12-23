using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Efe): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class SymptomService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public SymptomService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Search by SymptomName. Order by SymptomName.</summary>
    public Task<List<Symptom>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Efe): SymptomService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<Symptom?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Efe): SymptomService.GetByIdAsync");

    /// <summary>CREATE: db.Symptoms.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(Symptom item)
        => throw new NotImplementedException("TODO (Efe): SymptomService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(Symptom item)
        => throw new NotImplementedException("TODO (Efe): SymptomService.UpdateAsync");

    /// <summary>DELETE (no cascade!): Block if the symptom is used in PatientSymptoms. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Efe): SymptomService.DeleteAsync");
}
