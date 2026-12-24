using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class MedicalVisitService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public MedicalVisitService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: JOIN Patient and Doctor. Search by patient or doctor name. Order by VisitDate DESC.</summary>
    public async Task<List<MedicalVisit>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.MedicalVisits.AsNoTracking()
            .Include(v => v.Patient)
            .Include(v => v.Doctor)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v => v.Patient!.FullName.Contains(search) || v.Doctor!.FullName.Contains(search));

        return await query.OrderByDescending(v => v.VisitDate).ToListAsync();
    }

    public async Task<MedicalVisit?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.MedicalVisits.AsNoTracking().FirstOrDefaultAsync(v => v.VisitID == id);
    }

    public async Task CreateAsync(MedicalVisit item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.MedicalVisits.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(MedicalVisit item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>DELETE without cascade: blocked if the visit has symptoms, lab tests or diagnoses.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.PatientSymptoms.AnyAsync(ps => ps.VisitID == id))
            return "This visit cannot be deleted because it has recorded symptoms.";

        if (await db.LabTests.AnyAsync(t => t.VisitID == id))
            return "This visit cannot be deleted because it has lab tests.";

        if (await db.Diagnoses.AnyAsync(d => d.VisitID == id))
            return "This visit cannot be deleted because it has diagnoses.";

        var visit = await db.MedicalVisits.FindAsync(id);
        if (visit is null)
            return "Visit not found.";

        db.MedicalVisits.Remove(visit);
        await db.SaveChangesAsync();
        return null;
    }
}
