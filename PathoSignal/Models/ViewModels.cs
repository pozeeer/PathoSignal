namespace PathoSignal.Models;

/// <summary>Read-only row of the SQL view vw_VisitSummary (MedicalVisit + Patient + Doctor + Region).</summary>
public class VisitSummary
{
    public int VisitID { get; set; }
    public DateTime VisitDate { get; set; }
    public int PatientID { get; set; }
    public string PatientName { get; set; } = "";
    public int DoctorID { get; set; }
    public string DoctorName { get; set; } = "";
    public string City { get; set; } = "";
    public string District { get; set; } = "";
}

/// <summary>Read-only row of the SQL view vw_PublicRegionalAlerts (approved and published alerts, no patient data).</summary>
public class PublicRegionalAlert
{
    public int AlertID { get; set; }
    public string City { get; set; } = "";
    public string District { get; set; } = "";
    public string PathogenName { get; set; } = "";
    public DateTime AlertDate { get; set; }
    public int CaseCount7Days { get; set; }
    public DateTime? PublishedAt { get; set; }
}
