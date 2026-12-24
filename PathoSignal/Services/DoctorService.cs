using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class DoctorService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DoctorService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Search by FullName or Specialty. Order by FullName.</summary>
    public async Task<List<Doctor>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Doctors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.FullName.Contains(search) || d.Specialty.Contains(search));

        return await query.OrderBy(d => d.FullName).ToListAsync();
    }

    public async Task<Doctor?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.DoctorID == id);
    }

    public async Task CreateAsync(Doctor item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Doctors.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Doctor item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>DELETE without cascade: blocked if the doctor has medical visits.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.MedicalVisits.AnyAsync(v => v.DoctorID == id))
            return "This doctor cannot be deleted because they have medical visits.";

        var doctor = await db.Doctors.FindAsync(id);
        if (doctor is null)
            return "Doctor not found.";

        db.Doctors.Remove(doctor);
        await db.SaveChangesAsync();
        return null;
    }
}
