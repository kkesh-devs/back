using AutoMapper;
using KKESH_ROP.Data;
using KKESH_ROP.DTO.Subscription;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Models;
using MongoDB.Bson;

namespace KKESH_ROP.Repositories;

public class SubscriptionRepository(IMapper mapper, ApplicationDbContext context) : ISubscriptionRepository
{

//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<SubscriptionDto>>> GetAllAsync(int page, int pageSize)
    {
        try
        {
            if (page <= 0 || pageSize <= 0)
            {
                page = 1;
                pageSize = 5;
            }
            
            var subscriptions = await context.Subscriptions.ToListAsync();
            
            var total = subscriptions.Count;
            
            subscriptions = subscriptions.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            var result = mapper.Map<List<SubscriptionDto>>(subscriptions);
            
            var pagination = new Pagination<SubscriptionDto>
            {
                Page = page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<SubscriptionDto>>(true, "Data retrieved successfully", pagination);
        }
        catch (Exception exception)
        {
            return new Response<Pagination<SubscriptionDto>>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<SubscriptionDto>> GetByIdAsync(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<SubscriptionDto>(false, "Invalid ID format", null);

            var subscription = await context.Subscriptions.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (subscription == null)
                return new Response<SubscriptionDto>(false, "Subscription not found", null);

            var result = mapper.Map<SubscriptionDto>(subscription);
            return new Response<SubscriptionDto>(true, "Data retrieved successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<SubscriptionDto>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<SubscriptionDto>> CreateAsync(CreateSubscriptionDto dto)
    {
        try
        {
            var subscription = mapper.Map<Subscription>(dto);
            await context.Subscriptions.AddAsync(subscription);
            await context.SaveChangesAsync();

            var result = mapper.Map<SubscriptionDto>(subscription);
            return new Response<SubscriptionDto>(true, "Subscription created successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<SubscriptionDto>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> UpdateAsync(string id, UpdateSubscriptionDto dto)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<bool>(false, "Invalid ID format", false);

            var subscription = await context.Subscriptions.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (subscription == null)
                return new Response<bool>(false, "Subscription not found", false);

            mapper.Map(dto, subscription);
            context.Subscriptions.Update(subscription);
            await context.SaveChangesAsync();

            return new Response<bool>(true, "Subscription updated successfully", true);
        }
        catch (Exception exception)
        {
            return new Response<bool>(false, "Error " + exception.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________

}