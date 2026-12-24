using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// Specialization Pathogen -> Bacteria / Virus (total, disjoint).
/// Create / Update / Delete change the Pathogen row AND exactly one subtype row inside ONE transaction.
/// </summary>
public class PathogenService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PathogenService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>Include(Bacteria) and Include(Virus). Search by name, optional filter by PathogenType.</summary>
    public async Task<List<Pathogen>> GetAllAsync(string? search = null, string? type = null)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        var query = db.Pathogens.AsNoTracking()
            .Include(p => p.Bacteria)
            .Include(p => p.Virus)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(p => p.PathogenName.Contains(search));

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(p => p.PathogenType == type);

        return await query.OrderBy(p => p.PathogenName).ToListAsync();
    }

    public async Task<Pathogen?> GetByIdAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        return await db.Pathogens.AsNoTracking()
            .Include(p => p.Bacteria)
            .Include(p => p.Virus)
            .FirstOrDefaultAsync(p => p.PathogenID == id);
    }

    public async Task CreateAsync(Pathogen pathogen, string? gramType, string? genomeType)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();

        var entity = new Pathogen { PathogenName = pathogen.PathogenName, PathogenType = pathogen.PathogenType };
        db.Pathogens.Add(entity);
        await db.SaveChangesAsync();             // step 1: Pathogen row -> PathogenID is generated

        AddSubtype(db, entity.PathogenID, entity.PathogenType, gramType, genomeType);
        await db.SaveChangesAsync();             // step 2: Bacteria OR Virus row with the same PathogenID

        await tx.CommitAsync();                  // both rows or nothing
        pathogen.PathogenID = entity.PathogenID;
    }

    public async Task UpdateAsync(Pathogen pathogen, string? gramType, string? genomeType)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();
        await using var tx = await db.Database.BeginTransactionAsync();

        var entity = await db.Pathogens
            .Include(p => p.Bacteria)
            .Include(p => p.Virus)
            .FirstOrDefaultAsync(p => p.PathogenID == pathogen.PathogenID)
            ?? throw new InvalidOperationException("Pathogen not found.");

        entity.PathogenName = pathogen.PathogenName;
        entity.PathogenType = pathogen.PathogenType;

        // Remove the old subtype row (the type may have changed), then add the correct one.
        if (entity.Bacteria is not null) db.Bacteria.Remove(entity.Bacteria);
        if (entity.Virus is not null) db.Viruses.Remove(entity.Virus);
        await db.SaveChangesAsync();

        AddSubtype(db, entity.PathogenID, entity.PathogenType, gramType, genomeType);
        await db.SaveChangesAsync();

        await tx.CommitAsync();
    }

    /// <summary>Blocked if used in Diagnoses or RegionalAlerts. Otherwise subtype row first, then Pathogen (one transaction).</summary>
    public async Task<string?> DeleteAsync(int id)
    {
        await using var db = await _dbFactory.CreateDbContextAsync();

        if (await db.Diagnoses.AnyAsync(d => d.PathogenID == id))
            return "This pathogen cannot be deleted because it is used in diagnoses.";

        if (await db.RegionalAlerts.AnyAsync(a => a.PathogenID == id))
            return "This pathogen cannot be deleted because it has regional alerts.";

        var entity = await db.Pathogens
            .Include(p => p.Bacteria)
            .Include(p => p.Virus)
            .FirstOrDefaultAsync(p => p.PathogenID == id);
        if (entity is null)
            return "Pathogen not found.";

        await using var tx = await db.Database.BeginTransactionAsync();

        if (entity.Bacteria is not null) db.Bacteria.Remove(entity.Bacteria);
        if (entity.Virus is not null) db.Viruses.Remove(entity.Virus);
        await db.SaveChangesAsync();

        db.Pathogens.Remove(entity);
        await db.SaveChangesAsync();

        await tx.CommitAsync();
        return null;
    }

    private static void AddSubtype(PathoSignalContext db, int pathogenId, string type, string? gramType, string? genomeType)
    {
        if (type == "Bacteria")
            db.Bacteria.Add(new Bacteria { PathogenID = pathogenId, GramType = string.IsNullOrWhiteSpace(gramType) ? null : gramType });
        else
            db.Viruses.Add(new Virus { PathogenID = pathogenId, GenomeType = string.IsNullOrWhiteSpace(genomeType) ? null : genomeType });
    }
}
