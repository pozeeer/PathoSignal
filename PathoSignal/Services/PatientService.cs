using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class PatientService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PatientService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Include(Region) (JOIN). Search by FullName. Order by FullName.</summary>
    public async Task<List<Patient>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Patients.AsNoTracking().Include(p => p.Region).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.FullName.Contains(search));

        return await query.OrderBy(p => p.FullName).ToListAsync();
    }

    public async Task<Patient?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Patients.AsNoTracking().FirstOrDefaultAsync(p => p.PatientID == id);
    }

    public async Task CreateAsync(Patient item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Patients.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Patient item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>DELETE without cascade: blocked if the patient has medical visits.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.MedicalVisits.AnyAsync(v => v.PatientID == id))
            return "This patient cannot be deleted because they have medical visits.";

        var patient = await db.Patients.FindAsync(id);
        if (patient is null)
            return "Patient not found.";

        db.Patients.Remove(patient);
        await db.SaveChangesAsync();
        return null;
    }
}
