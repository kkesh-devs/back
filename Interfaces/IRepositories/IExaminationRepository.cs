using KKESH_ROP.DTO.Examination;
using KKESH_ROP.Enums;
using KKESH_ROP.Helpers;

namespace KKESH_ROP.Interfaces.IRepositories;

public interface IExaminationRepository
{
    Task<Response<Pagination<ExaminationDto>>> GetAllAsync(int page, int pageSize);
    Task<Response<ExaminationDto>> GetByIdAsync(string id);
    Task<Response<ExaminationDto>> CreateAsync(CreateExaminationDto dto, string requestId);
    Task<Response<bool>> UpdateAsync(string id, UpdateExaminationDto dto);
    Task<Response<bool>> ChangeExaminationStatus(string id, ExaminationStatus status);
}