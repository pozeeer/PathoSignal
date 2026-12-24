using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// Weak entity -> the key is (VisitID, SymptomNo), so methods take BOTH values.
/// CreateAsync sets SymptomNo itself: next number inside the visit.
/// </summary>
public class PatientSymptomService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PatientSymptomService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>JOIN Visit -> Patient and Symptom. Search by patient or symptom name, optional filter by visit.</summary>
    public async Task<List<PatientSymptom>> GetAllAsync(string? search = null, int? visitId = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.PatientSymptoms.AsNoTracking()
            .Include(ps => ps.Visit).ThenInclude(v => v!.Patient)
            .Include(ps => ps.Symptom)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(ps => ps.Visit!.Patient!.FullName.Contains(search) || ps.Symptom!.SymptomName.Contains(search));

        if (visitId.HasValue)
            query = query.Where(ps => ps.VisitID == visitId.Value);

        return await query.OrderBy(ps => ps.VisitID).ThenBy(ps => ps.SymptomNo).ToListAsync();
    }

    public async Task<PatientSymptom?> GetByIdAsync(int visitId, int symptomNo)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.PatientSymptoms.AsNoTracking()
            .FirstOrDefaultAsync(ps => ps.VisitID == visitId && ps.SymptomNo == symptomNo);
    }

    public async Task CreateAsync(PatientSymptom item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        // Partial key: 1, 2, 3 ... inside one visit
        item.SymptomNo = (await db.PatientSymptoms
            .Where(ps => ps.VisitID == item.VisitID)
            .MaxAsync(ps => (int?)ps.SymptomNo) ?? 0) + 1;

        db.PatientSymptoms.Add(item);
        await db.SaveChangesAsync();
    }

    /// <summary>The key (VisitID, SymptomNo) cannot change - only SymptomID, Severity and DurationDays.</summary>
    public async Task UpdateAsync(PatientSymptom item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>No child tables - simply delete.</summary>
    public async Task<string?> DeleteAsync(int visitId, int symptomNo)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var item = await db.PatientSymptoms.FindAsync(visitId, symptomNo);
        if (item is null)
            return "Patient symptom not found.";

        db.PatientSymptoms.Remove(item);
        await db.SaveChangesAsync();
        return null;
    }
}
