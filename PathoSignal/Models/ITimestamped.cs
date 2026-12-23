namespace PathoSignal.Models;

/// <summary>
/// Every table has CreatedAt / UpdatedAt.
/// PathoSignalContext.SaveChanges fills them automatically (requirement: modification date is saved automatically).
/// </summary>
public interface ITimestamped
{
    DateTime CreatedAt { get; set; }
    DateTime UpdatedAt { get; set; }
}
