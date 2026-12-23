using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PathoSignal.Models;

[Table("Patient")]
public class Patient : ITimestamped
{
    [Key]
    public int PatientID { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Please select a region.")]
    public int RegionID { get; set; }

    [Required, StringLength(120)]
    public string FullName { get; set; } = "";

    [Column(TypeName = "date")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public Region? Region { get; set; }
    public ICollection<MedicalVisit> MedicalVisits { get; set; } = new List<MedicalVisit>();

    /// <summary>Derived attribute: calculated from DateOfBirth, not stored in the database.</summary>
    [NotMapped]
    public int Age
    {
        get
        {
            var today = DateTime.Today;
            var age = today.Year - DateOfBirth.Year;
            if (DateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
