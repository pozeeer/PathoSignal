using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Yagmur): implement this service. Follow RegionService.cs exactly (same pattern, same method names).
/// Do NOT rename the methods - the pages call them by these names.
/// Rules are written on each method.
/// </summary>
public class DoctorService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DoctorService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Search by FullName or Specialty. Order by FullName.</summary>
    public Task<List<Doctor>> GetAllAsync(string? search = null)
        => throw new NotImplementedException("TODO (Yagmur): DoctorService.GetAllAsync");

    /// <summary>Single row by id (AsNoTracking, no Include needed - used by Edit forms).</summary>
    public Task<Doctor?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): DoctorService.GetByIdAsync");

    /// <summary>CREATE: db.Doctors.Add(item); await db.SaveChangesAsync();</summary>
    public Task CreateAsync(Doctor item)
        => throw new NotImplementedException("TODO (Yagmur): DoctorService.CreateAsync");

    /// <summary>UPDATE: db.Entry(item).State = EntityState.Modified; await db.SaveChangesAsync();</summary>
    public Task UpdateAsync(Doctor item)
        => throw new NotImplementedException("TODO (Yagmur): DoctorService.UpdateAsync");

    /// <summary>DELETE (no cascade!): Block if the doctor has MedicalVisits. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Yagmur): DoctorService.DeleteAsync");
}
