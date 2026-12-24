using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

public class LabTestService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public LabTestService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: JOIN Visit -> Patient. Search by TestName or patient name, filter by status. Order by TestDate DESC.</summary>
    public async Task<List<LabTest>> GetAllAsync(string? search = null, string? status = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.LabTests.AsNoTracking()
            .Include(t => t.Visit).ThenInclude(v => v!.Patient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(t => t.TestName.Contains(search) || t.Visit!.Patient!.FullName.Contains(search));

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(t => t.TestStatus == status);

        return await query.OrderByDescending(t => t.TestDate).ToListAsync();
    }

    public async Task<LabTest?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.LabTests.AsNoTracking().FirstOrDefaultAsync(t => t.LabTestID == id);
    }

    public async Task CreateAsync(LabTest item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.LabTests.Add(item);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAsync(LabTest item)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        db.Entry(item).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>No child tables - simply delete.</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var test = await db.LabTests.FindAsync(id);
        if (test is null)
            return "Lab test not found.";

        db.LabTests.Remove(test);
        await db.SaveChangesAsync();
        return null;
    }
}
