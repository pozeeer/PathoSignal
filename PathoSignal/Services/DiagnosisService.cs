using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Business rule from our report for Create: a diagnosis is allowed only if every lab test of that visit is 'Completed' or 'Cancelled'; otherwise throw InvalidOperationException with a clear message.
/// </summary>
public class DiagnosisService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DiagnosisService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Visit).ThenInclude(Patient) and Include(Pathogen). Search by patient name or pathogen name. Order by DiagnosisDate DESC.</summary>
    public Task<List<Diagnosis>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Yagmur): DiagnosisService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<Diagnosis?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): DiagnosisService.GetByIdAsync");

    /// <summary>CREATE: db.Diagnoses.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(Diagnosis item)
        => throw new NotImplementedException("TODO (Yagmur): DiagnosisService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(Diagnosis item)
        => throw new NotImplementedException("TODO (Yagmur): DiagnosisService.UpdateAsync");

    /// <summary>DELETE (no cascade!): Block if the diagnosis has TreatmentPlans. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): DiagnosisService.DeleteAsync");
}
