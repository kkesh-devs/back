using KKESH_ROP.DTO.Treatment;
using KKESH_ROP.Helpers;

namespace KKESH_ROP.Interfaces.IRepositories;

public interface ITreatmentRepository
{
    Task<Response<Pagination<TreatmentDto>>> GetAllAsync(int page, int pageSize);
    Task<Response<TreatmentDto>> GetByIdAsync(string id);
    Task<Response<TreatmentDto>> CreateAsync(CreateTreatmentDto dto);
    Task<Response<bool>> UpdateAsync(string id, UpdateTreatmentDto dto);
}