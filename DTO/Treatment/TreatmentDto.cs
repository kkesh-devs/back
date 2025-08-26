using KKESH_ROP.Enums;
using KKESH_ROP.Models;

namespace KKESH_ROP.DTO.Treatment;

public class TreatmentDto
{

    public string _id { get; set; }
    
    public bool IsPatientTreated { get; set; }
    
    public EyeSelection EyeSelection { get; set; }
    
    public TreatmentType TreatmentType { get; set; }
    
    public AntiVEGFType? AntiVEGFType { get; set; }
    
    public string Dosage { get; set; }
    
    public string DoctorId { get; set; }
    
    public string PatientId { get; set; }
    
    public DateTime TreatmentDate { get; set; }
    
    public string CreatedBy { get; set; }
    
    public string UpdatedBy { get; set; }
    
    public Timestamp Timestamp { get; set; }
}


public class CreateTreatmentDto
{
    public bool IsPatientTreated { get; set; } = false;

    public EyeSelection? EyeSelection { get; set; }
    public TreatmentType? TreatmentType { get; set; }
    public AntiVEGFType? AntiVEGFType { get; set; }

    public string Dosage { get; set; }
    public string DoctorId { get; set; }
    public string PatientId { get; set; }
    public string CreatedBy { get; set; }

    public DateTime? TreatmentDate { get; set; }

}


public class UpdateTreatmentDto
{
    public bool IsPatientTreated { get; set; }
    
    public EyeSelection EyeSelection { get; set; }
    
    public TreatmentType TreatmentType { get; set; }
    
    public AntiVEGFType? AntiVEGFType { get; set; }
    
    public string Dosage { get; set; }
    
    public string DoctorId { get; set; }
    
    public string PatientId { get; set; }
    
    public string UpdatedBy { get; set; }
    
    public DateTime TreatmentDate { get; set; }
}