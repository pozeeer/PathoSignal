using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Efe): implement. Specialization Pathogen -> Bacteria / Virus.
/// CreateAsync / UpdateAsync must save the Pathogen row AND exactly one subtype row (Bacteria OR Virus)
/// inside ONE transaction (good answer for the "transaction management" question):
///   await using var tx = await db.Database.BeginTransactionAsync();
///   ... SaveChangesAsync() ... await tx.CommitAsync();
/// </summary>
public class PathogenService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PathogenService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>Include(Bacteria) and Include(Virus). Search by name, optional filter by PathogenType. Order by PathogenName.</summary>
    public Task<List<Pathogen>> GetAllAsync(string? search = null, string? type = null)
        => throw new NotImplementedException("TODO (Efe): PathogenService.GetAllAsync");

    /// <summary>With Include(Bacteria) and Include(Virus), so the edit form can show the subtype field.</summary>
    public Task<Pathogen?> GetByIdAsync(int id)
        => throw new NotImplementedException("TODO (Efe): PathogenService.GetByIdAsync");

    /// <summary>gramType is used when PathogenType = Bacteria, genomeType when PathogenType = Virus.</summary>
    public Task CreateAsync(Pathogen pathogen, string? gramType, string? genomeType)
        => throw new NotImplementedException("TODO (Efe): PathogenService.CreateAsync");

    public Task UpdateAsync(Pathogen pathogen, string? gramType, string? genomeType)
        => throw new NotImplementedException("TODO (Efe): PathogenService.UpdateAsync");

    /// <summary>Block if used in Diagnoses or RegionalAlerts. Otherwise delete the subtype row first, then Pathogen (one transaction).</summary>
    public Task<string?> DeleteAsync(int id)
        => throw new NotImplementedException("TODO (Efe): PathogenService.DeleteAsync");
}
