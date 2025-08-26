using KKESH_ROP.DTO.Screener;
using KKESH_ROP.DTO.Screening;
using KKESH_ROP.DTO.Treatment;
using KKESH_ROP.Enums;
using KKESH_ROP.Models;

namespace KKESH_ROP.DTO.DiagnoseRequest;

public class CreateDiagnoseRequestDto
{
    public string MedicalId { get; set; }
    public CreateScreeningDto ScreeningDto { get; set; }
    public CreateTreatmentDto TreatmentDto { get; set; }
    public string CreatedBy { get; set; }
    public string HospitalId { get; set; }
}

public class DiagnoseRequestDto
{
    public string Id { get; set; }
    public int RequestNumber { get; set; }
    public DiagnoseReqStatusEnum Status { get; set; }
    public string MedicalId { get; set; }
    public string DiagnoseId { get; set; }
    public string VisitId { get; set; }
    public string AssignedTo { get; set; }
    public string SecondOpinionDrId { get; set; }
    public string CreatedBy { get; set; }
    public string UpdatedBy { get; set; }
    public Timestamp Timestamp { get; set; }
}

public class GetAllPaginatedByIdDto
{
    public string _id { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public DiagnoseReqStatusEnum Status { get; set; }
}

public class GetAllPaginatedDto
{
    public int Page { get; set; }
    public int PageSize { get; set; }
    public DiagnoseReqStatusEnum Status { get; set; }
}