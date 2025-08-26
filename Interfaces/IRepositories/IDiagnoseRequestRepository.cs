using KKESH_ROP.DTO.DiagnoseRequest;
using KKESH_ROP.DTO.Screening;
using KKESH_ROP.Enums;
using KKESH_ROP.Helpers;

namespace KKESH_ROP.Interfaces.IRepositories;

public interface IDiagnoseRequestRepository
{
    Task<Response<Pagination<DiagnoseRequestDto>>> GetAllAsync(GetAllPaginatedDto dto);
    Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForHospitalAsync(GetAllPaginatedByIdDto dto);
    Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForSecondOpinionAsync(GetAllPaginatedByIdDto dto);
    Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForPhysicianAsync(GetAllPaginatedByIdDto dto);
    Task<Response<DiagnoseRequestDto>> GetByIdAsync(string id);
    Task<Response<DiagnoseRequestDto>> CreateAsync(CreateDiagnoseRequestDto dto);
    
    // Status-specific methods
    Task<Response<bool>> SetStatusInProgress(string id);
    Task<Response<bool>> SetStatusSecondOpinionRequired(string id);
    Task<Response<bool>> SetStatusFollowUpScheduled(string id);
    Task<Response<bool>> SetStatusRetakeImaging(string id);
    Task<Response<bool>> SetStatusPostImagingReview(string id);
    Task<Response<bool>> SetStatusCompleted(string id);
    Task<Response<bool>> SetStatusNeglected(string id);
    Task<Response<bool>> SetStatusCancelled(string id);
    Task<Response<bool>> SetStatusNotPossible(string id);
    Task<Response<bool>> ManualAssigment(string id, string assignedTo);
}