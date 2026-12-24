using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// Business rule from our report: a diagnosis is allowed only if every lab test of that visit
/// is 'Completed' or 'Cancelled'; otherwise InvalidOperationException with a clear message.
/// </summary>
public class DiagnosisService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public DiagnosisService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: JOIN Visit -> Patient and Pathogen. Search by patient or pathogen name. Order by DiagnosisDate DESC.</summary>
    public async Task<List<Diagnosis>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Diagnoses.AsNoTracking()
            .Include(d => d.Visit).ThenInclude(v => v!.Patient)
            .Include(d => d.Pathogen)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(d => d.Visit!.Patient!.FullName.Contains(search) || d.Pathogen!.PathogenName.Contains(search));

        return await query.OrderByDescending(d => d.DiagnosisDate).ToListAsync();
    }

    public async Task<Diagnosis?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Diagnoses.AsNoTracking().FirstOrDefaultAsync(d => d.DiagnosisID == id);
    }

    public async Task CreateAsync(Diagnosis item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await EnsureTestsFinishedAsync(db, item.VisitID);
        db.Diagnoses.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Diagnosis item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        // If the diagnosis is moved to another visit, the rule must hold for that visit too.
        var oldVisitId = await db.Diagnoses.Where(d => d.DiagnosisID == item.DiagnosisID)
            .Select(d => d.VisitID).FirstOrDefaultAsync();
        if (oldVisitId != item.VisitID)
            await EnsureTestsFinishedAsync(db, item.VisitID);

        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>DELETE without cascade: blocked if the diagnosis has treatment plans.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.TreatmentPlans.AnyAsync(t => t.DiagnosisID == id))
            return "This diagnosis cannot be deleted because it has treatment plans.";

        var diagnosis = await db.Diagnoses.FindAsync(id);
        if (diagnosis is null)
            return "Diagnosis not found.";

        db.Diagnoses.Remove(diagnosis);
        await db.SaveChangesAsync();
        return null;
    }

    private static async Task EnsureTestsFinishedAsync(PathoSignalContext db, int visitId)
    {
        int unfinished = await db.LabTests.CountAsync(t =>
            t.VisitID == visitId && t.TestStatus != "Completed" && t.TestStatus != "Cancelled");

        if (unfinished > 0)
            throw new InvalidOperationException(
                $"A diagnosis cannot be added yet: {unfinished} lab test(s) of visit #{visitId} are not completed.");
    }
}
