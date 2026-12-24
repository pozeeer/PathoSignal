using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class SymptomService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public SymptomService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: Search by SymptomName. Order by SymptomName.</summary>
    public async Task<List<Symptom>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Symptoms.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(s => s.SymptomName.Contains(search));

        return await query.OrderBy(s => s.SymptomName).ToListAsync();
    }

    public async Task<Symptom?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Symptoms.AsNoTracking().FirstOrDefaultAsync(s => s.SymptomID == id);
    }

    public async Task CreateAsync(Symptom item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await EnsureUniqueAsync(db, item);
        db.Symptoms.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Symptom item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await EnsureUniqueAsync(db, item);
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>DELETE without cascade: blocked if the symptom is used by patient symptoms.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.PatientSymptoms.AnyAsync(ps => ps.SymptomID == id))
            return "This symptom cannot be deleted because it is recorded for patients.";

        var symptom = await db.Symptoms.FindAsync(id);
        if (symptom is null)
            return "Symptom not found.";

        db.Symptoms.Remove(symptom);
        await db.SaveChangesAsync();
        return null;
    }

    // Same rule as UNIQUE (SymptomName), but with a friendly message.
    private static async Task EnsureUniqueAsync(PathoSignalContext db, Symptom item)
    {
        if (await db.Symptoms.AnyAsync(s => s.SymptomName == item.SymptomName && s.SymptomID != item.SymptomID))
            throw new InvalidOperationException($"Symptom '{item.SymptomName}' already exists.");
    }
}
