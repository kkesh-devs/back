using KKESH_ROP.DTO.Subscription;
using KKESH_ROP.Helpers;

namespace KKESH_ROP.Interfaces.IRepositories;

public interface ISubscriptionRepository
{
    Task<Response<Pagination<SubscriptionDto>>> GetAllAsync(int page, int pageSize);
    Task<Response<SubscriptionDto>> GetByIdAsync(string id);
    Task<Response<SubscriptionDto>> CreateAsync(CreateSubscriptionDto dto);
    Task<Response<bool>> UpdateAsync(string id, UpdateSubscriptionDto dto);
}