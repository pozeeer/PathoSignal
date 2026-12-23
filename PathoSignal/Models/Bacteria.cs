using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PathoSignal.Models;

/// <summary>Subtype of Pathogen. PathogenID is both the primary key and the foreign key.</summary>
[Table("Bacteria")]
public class Bacteria : ITimestamped
{
    public static readonly string[] GramTypes = { "Positive", "Negative", "Variable", "Unknown" };

    [Key]
    public int PathogenID { get; set; }

    [StringLength(15), Unicode(false)]
    public string? GramType { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Pathogen? Pathogen { get; set; }
}
