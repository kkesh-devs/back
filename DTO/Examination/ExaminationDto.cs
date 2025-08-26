using KKESH_ROP.Enums;
using KKESH_ROP.Models;

namespace KKESH_ROP.DTO.Examination;

public class EyeExaminationDto
{
    public PupilDilation PupilDilation { get; set; }
    public EngorgedIrisVasculature EngoredIrisVasculature { get; set; }
    public ImageQuality ImageQuality { get; set; }
    public Media Media { get; set; }
    public OpticNerve OpticNerve { get; set; }
    public string AbnormalComment { get; set; }
    public Zone Zone { get; set; }
    public Stage Stage { get; set; }
    public int ExtentHours { get; set; }
    public PlusDisease PlusDisease { get; set; }
    public bool APROP { get; set; }
    public RegressedROP RegressedROP { get; set; }
    public Plan Plan { get; set; }
    public EyeSide EyeSide { get; set; }
    public AntiVEGF? AntiVEGF { get; set; }
    public int? NumberOfDays { get; set; }
}

public class CreateEyeExaminationDto
{
    public PupilDilation PupilDilation { get; set; }
    public EngorgedIrisVasculature EngoredIrisVasculature { get; set; }
    public ImageQuality ImageQuality { get; set; }
    public Media Media { get; set; }
    public OpticNerve OpticNerve { get; set; }
    public string AbnormalComment { get; set; }
    public Zone Zone { get; set; }
    public Stage Stage { get; set; }
    public int ExtentHours { get; set; }
    public PlusDisease PlusDisease { get; set; }
    public bool APROP { get; set; }
    public RegressedROP RegressedROP { get; set; }
    public Plan Plan { get; set; }
    public EyeSide EyeSide { get; set; }
    public AntiVEGF? AntiVEGF { get; set; }
    public int? NumberOfDays { get; set; }
   
}

public class UpdateEyeExaminationDto
{
    public PupilDilation? PupilDilation { get; set; }
    public EngorgedIrisVasculature? EngoredIrisVasculature { get; set; }
    public ImageQuality? ImageQuality { get; set; }
    public Media? Media { get; set; }
    public OpticNerve? OpticNerve { get; set; }
    public string AbnormalComment { get; set; }
    public Zone? Zone { get; set; }
    public Stage? Stage { get; set; }
    public int? ExtentHours { get; set; }
    public PlusDisease? PlusDisease { get; set; }
    public bool? APROP { get; set; }
    public RegressedROP? RegressedROP { get; set; }
    public Plan? Plan { get; set; }
    public EyeSide? EyeSide { get; set; }
    public AntiVEGF? AntiVEGF { get; set; }
    public int? NumberOfDays { get; set; }
}

public class ExaminationDto
{
    public string Id { get; set; }    
    public bool? SecondOpinion { get; set; }
    public string Note { get; set; }
    public string NoteToScreener { get; set; }
    public string NoteToConsultant { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    public Timestamp Timestamp { get; set; }
    public ExaminationStatus Status { get; set; }
    public EyeExaminationDto LeftEye { get; set; }
    public EyeExaminationDto RightEye { get; set; }
}

public class CreateExaminationDto
{
    public bool? SecondOpinion { get; set; }
    public string Note { get; set; }
    public string NoteToScreener { get; set; }
    public string NoteToConsultant { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    public Timestamp Timestamp { get; set; }
    
    public CreateEyeExaminationDto LeftEye { get; set; }
    public CreateEyeExaminationDto RightEye { get; set; }
}

public class UpdateExaminationDto
{
    public bool? SecondOpinion { get; set; }
    public string Note { get; set; }
    public string NoteToScreener { get; set; }
    public string NoteToConsultant { get; set; }
    public string UpdatedBy { get; set; }
    public Timestamp Timestamp { get; set; }
    public UpdateEyeExaminationDto LeftEye { get; set; }
    public UpdateEyeExaminationDto RightEye { get; set; }
}
