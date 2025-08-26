using KKESH_ROP.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace KKESH_ROP.Models;

public class Treatment
{
    [BsonId]
    public ObjectId _id { get; set; }

    [BsonElement("isPatientTreated")]
    public bool IsPatientTreated { get; set; }
    
    [BsonElement("eyeSelection")]
    public EyeSelection EyeSelection { get; set; }
    
    [BsonElement("treatmentType")]
    public TreatmentType TreatmentType { get; set; }
    
    [BsonElement("antiVEGFType")]
    public AntiVEGFType? AntiVEGFType { get; set; }
    
    [BsonElement("dosage")]
    public string Dosage { get; set; }
    
    [BsonElement("doctorId")]
    public string DoctorId { get; set; }
    
    [BsonElement("patientId")]
    public string PatientId { get; set; }
    
    [BsonElement("treatmentDate")]
    public DateTime TreatmentDate { get; set; }
    
    [BsonElement("createdBy")]
    public string CreatedBy { get; set; }
    
    [BsonElement("updatedBy")]
    public string UpdatedBy { get; set; }
    
    [BsonElement("timestamp")]
    public Timestamp Timestamp { get; set; }
}