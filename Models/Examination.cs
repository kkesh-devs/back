using KKESH_ROP.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace KKESH_ROP.Models;

public class EyeExamination
{
    
    [BsonElement("pupilDilation")]
    public PupilDilation PupilDilation { get; set; }
    
    [BsonElement("engoredIrisVasculature")]
    public EngorgedIrisVasculature EngoredIrisVasculature { get; set; }
    
    [BsonElement("imageQuality")]
    public ImageQuality ImageQuality { get; set; }
    
    [BsonElement("media")]
    public Media? Media { get; set; }
    
    [BsonElement("opticNerve")]
    public OpticNerve? OpticNerve { get; set; }
    
    [BsonElement("abnormalComment")]
    public string AbnormalComment { get; set; }
    
    [BsonElement("zone")]
    public Zone? Zone { get; set; }
    
    [BsonElement("stage")]
    public Stage? Stage { get; set; }
    
    [BsonElement("extentHours")]
    public int? ExtentHours { get; set; }
    
    [BsonElement("plusDisease")]
    public PlusDisease? PlusDisease { get; set; }
    
    [BsonElement("aprop")]
    public bool? APROP { get; set; }
    
    [BsonElement("regressedROP")]
    public RegressedROP? RegressedROP { get; set; }
    
    [BsonElement("plan")]
    public Plan? Plan { get; set; }
    
    [BsonElement("eyeSide")]
    public EyeSide? EyeSide { get; set; }
    
    [BsonElement("antiVEGF")]
    public AntiVEGF? AntiVEGF { get; set; }
    
    [BsonElement("numberOfDays")]
    public int? NumberOfDays { get; set; }
    
    [BsonElement("secondOpinion")]
    public bool SecondOpinion { get; set; }
    
    [BsonElement("note")]
    public string Note { get; set; }
    
    [BsonElement("noteToScreener")]
    public string NoteToScreener { get; set; }
    
    [BsonElement("noteToConsultant")]
    public string NoteToConsultant { get; set; }
}

public class Examination
{
    [BsonId]
    public ObjectId _id { get; set; }
    
    [BsonElement("status")]
    public ExaminationStatus Status { get; set; }
        
    [BsonElement("leftEye")]
    public EyeExamination LeftEye { get; set; }
    
    [BsonElement("rightEye")]
    public EyeExamination RightEye { get; set; }
    
    [BsonElement("secondOpinion")]
    public bool SecondOpinion { get; set; }
    
    [BsonElement("note")]
    public string Note { get; set; }
    
    [BsonElement("noteToScreener")]
    public string NoteToScreener { get; set; }
    
    [BsonElement("noteToConsultant")]
    public string NoteToConsultant { get; set; }
    
    [BsonElement("timestamp")]
    public Timestamp Timestamp { get; set; }
    
    [BsonElement("createdBy")]
    public string CreatedBy { get; set; }
    
    [BsonElement("updatedBy")]
    public string UpdatedBy { get; set; }
}