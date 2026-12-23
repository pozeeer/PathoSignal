using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class MedicalVisitService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public MedicalVisitService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Patient) and Include(Doctor). Search by patient or doctor name. Order by VisitDate DESC.</summary>
    public Task<List<MedicalVisit>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Yagmur): MedicalVisitService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<MedicalVisit?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): MedicalVisitService.GetByIdAsync");

    /// <summary>CREATE: db.MedicalVisits.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(MedicalVisit item)
        => throw new NotImplementedException("TODO (Yagmur): MedicalVisitService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(MedicalVisit item)
        => throw new NotImplementedException("TODO (Yagmur): MedicalVisitService.UpdateAsync");

    /// <summary>DELETE (no cascade!): Block if the visit has PatientSymptoms, LabTests or Diagnoses. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): MedicalVisitService.DeleteAsync");
}
