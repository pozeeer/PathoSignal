using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class PatientService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PatientService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Region). Search by FullName. Order by FullName.</summary>
    public Task<List<Patient>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Yagmur): PatientService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<Patient?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): PatientService.GetByIdAsync");

    /// <summary>CREATE: db.Patients.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(Patient item)
        => throw new NotImplementedException("TODO (Yagmur): PatientService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(Patient item)
        => throw new NotImplementedException("TODO (Yagmur): PatientService.UpdateAsync");

    /// <summary>DELETE (no cascade!): Block (return a message) if the patient has MedicalVisits. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): PatientService.DeleteAsync");
}
