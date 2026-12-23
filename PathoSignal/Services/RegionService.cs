using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// COMPLETE EXAMPLE SERVICE - copy this pattern for every other service.
/// Every method opens its own short-lived DbContext from the factory.
/// </summary>
public class RegionService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public RegionService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>LIST: filtering (search) + sorting with LINQ.</summary>
    public async Task<List<Region>> GetAllAsync(string? search = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Regions.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(r => r.City.Contains(search) || r.District.Contains(search));

        return await query
            .OrderBy(r => r.City)
            .ThenBy(r => r.District)
            .ToListAsync();
    }

    public async Task<Region?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Regions.AsNoTracking().FirstOrDefaultAsync(r => r.RegionID == id);
    }

    /// <summary>CREATE: Add + SaveChanges. RegionID (IDENTITY) and timestamps are filled automatically.</summary>
    public async Task CreateAsync(Region region)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await EnsureUniqueAsync(db, region);
        db.Regions.Add(region);
        await db.SaveChangesAsync();
    }

    /// <summary>UPDATE: mark only this row as modified (not its navigation properties) + SaveChanges.</summary>
    public async Task UpdateAsync(Region region)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await EnsureUniqueAsync(db, region);
        db.Entry(region).State = EntityState.Modified;
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// DELETE without cascade: if related rows exist, return an error message and delete nothing.
    /// Returns null when the row was deleted.
    /// </summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.Patients.AnyAsync(p => p.RegionID == id))
            return "This region cannot be deleted because patients are registered in it.";

        if (await db.RegionalAlerts.AnyAsync(a => a.RegionID == id))
            return "This region cannot be deleted because it has regional alerts.";

        var region = await db.Regions.FindAsync(id);
        if (region is null)
            return "Region not found.";

        db.Regions.Remove(region);
        await db.SaveChangesAsync();
        return null;
    }

    // Same rule as the UNIQUE (City, District) constraint, but with a friendly message.
    private static async Task EnsureUniqueAsync(PathoSignalContext db, Region region)
    {
        bool exists = await db.Regions.AnyAsync(r =>
            r.City == region.City && r.District == region.District && r.RegionID != region.RegionID);

        if (exists)
            throw new InvalidOperationException($"Region {region.City} / {region.District} already exists.");
    }
}
