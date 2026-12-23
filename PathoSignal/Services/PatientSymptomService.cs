using Microsoft.EntityFrameworkCore;
using PathoSignal.Data;
using PathoSignal.Models;

namespace PathoSignal.Services;

/// <summary>
/// TODO (Efe): implement. Weak entity -> the key is (VisitID, SymptomNo), so methods take BOTH values.
/// CreateAsync must set SymptomNo itself: next number inside the visit, e.g.
///   item.SymptomNo = (await db.PatientSymptoms.Where(x => x.VisitID == item.VisitID).MaxAsync(x => (int?)x.SymptomNo) ?? 0) + 1;
/// </summary>
public class PatientSymptomService
{
    private readonly IDbContextFactory<PathoSignalContext> _dbFactory;

    public PatientSymptomService(IDbContextFactory<PathoSignalContext> dbFactory) => _dbFactory = dbFactory;

    /// <summary>Include(Visit).ThenInclude(Patient) and Include(Symptom). Optional filter by visit. Order by VisitID, SymptomNo.</summary>
    public Task<List<PatientSymptom>> GetAllAsync(string? search = null, int? visitId = null)
        => throw new NotImplementedException("TODO (Efe): PatientSymptomService.GetAllAsync");

    public Task<PatientSymptom?> GetByIdAsync(int visitId, int symptomNo)
        => throw new NotImplementedException("TODO (Efe): PatientSymptomService.GetByIdAsync");

    public Task CreateAsync(PatientSymptom item)
        => throw new NotImplementedException("TODO (Efe): PatientSymptomService.CreateAsync");

    public Task UpdateAsync(PatientSymptom item)
        => throw new NotImplementedException("TODO (Efe): PatientSymptomService.UpdateAsync");

    /// <summary>No child tables - simply delete. Return null on success, otherwise an error message.</summary>
    public Task<string?> DeleteAsync(int visitId, int symptomNo)
        => throw new NotImplementedException("TODO (Efe): PatientSymptomService.DeleteAsync");
}
