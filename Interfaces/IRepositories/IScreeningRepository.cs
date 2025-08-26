using KKESH_ROP.DTO.Screening;
using KKESH_ROP.Helpers;

namespace KKESH_ROP.Interfaces.IRepositories;

public interface IScreeningRepository
{

    Task<Response<Pagination<ScreeningDto>>> GetAllAsync(int page, int pageSize);
    Task<Response<ScreeningDto>> CreateAsync(CreateScreeningDto dto);
    Task<Response<ScreeningDto>> GetByIdAsync(string id);
    Task<Response<bool>> UpdateAsync(string id, UpdateScreeningDto dto);
}