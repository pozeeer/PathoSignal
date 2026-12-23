using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

/// <summary>Subtype of Pathogen. PathogenID is both the primary key and the foreign key.</summary>
[Table("Virus")]
public class Virus : ITimestamped
{
    [Key]
    public int PathogenID { get; set; }

    [StringLength(40)]
    public string? GenomeType { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Pathogen? Pathogen { get; set; }
}
