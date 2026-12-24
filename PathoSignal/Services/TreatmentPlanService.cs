using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class TreatmentPlanService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public TreatmentPlanService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: JOIN Diagnosis -> Visit -> Patient and Diagnosis -> Pathogen. Order by StartDate DESC.</summary>
    public async Task<List<TreatmentPlan>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.TreatmentPlans.AsNoTracking()
            .Include(t => t.Diagnosis).ThenInclude(d => d!.Visit).ThenInclude(v => v!.Patient)
            .Include(t => t.Diagnosis).ThenInclude(d => d!.Pathogen)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.Diagnosis!.Visit!.Patient!.FullName.Contains(search)
                                  || t.TreatmentDetails.Contains(search));

        return await query.OrderByDescending(t => t.StartDate).ToListAsync();
    }

    public async Task<TreatmentPlan?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.TreatmentPlans.AsNoTracking().FirstOrDefaultAsync(t => t.PlanID == id);
    }

    public async Task CreateAsync(TreatmentPlan item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.TreatmentPlans.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(TreatmentPlan item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>No child tables - simply delete.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var plan = await db.TreatmentPlans.FindAsync(id);
        if (plan is null)
            return "Treatment plan not found.";

        db.TreatmentPlans.Remove(plan);
        await db.SaveChangesAsync();
        return null;
    }
}
