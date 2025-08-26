using AutoMapper;
using KKESH_ROP.Data;
using KKESH_ROP.DTO.Screening;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Models;
using MongoDB.Bson;
using MongoDB.Driver;

namespace KKESH_ROP.Repositories;

public class ScreeningRepository(ApplicationDbContext context, IMapper mapper) : IScreeningRepository
{
    
//____________________________________________________________________________________________________________________________________________________

   public async Task<Response<Pagination<ScreeningDto>>> GetAllAsync(int page , int pageSize)
    {
        try
        {
            if (page <= 0 || pageSize <= 0)
            {
                page = 1;
                pageSize = 5;
            }
            
            var screenings = await context.Screenings.ToListAsync();
            
            var total = screenings.Count;
            
            screenings = screenings.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            var result = mapper.Map<List<ScreeningDto>>(screenings);
            
            var pagination = new Pagination<ScreeningDto>
            {
                Page = page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<ScreeningDto>>(true, "Screening retrieved successfully", pagination);
        }
        catch (Exception ex)
        {
            return new Response<Pagination<ScreeningDto>>(false, "Error: " + ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<ScreeningDto>> GetByIdAsync(string id)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return new Response<ScreeningDto>(false, "Invalid ID format", null);

        var item = await context.Screenings.FirstOrDefaultAsync(x => x._id == objectId);
        
        if (item == null)
            return new Response<ScreeningDto>(false, "Screening not found", null);

        var result = mapper.Map<ScreeningDto>(item);
        return new Response<ScreeningDto>(true, "Data retrieved successfully", result);
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<ScreeningDto>> CreateAsync(CreateScreeningDto dto)
    {
        try
        {
            var diagnose = mapper.Map<Screening>(dto);
            await context.Screenings.AddAsync(diagnose);
            await context.SaveChangesAsync();

            var result = mapper.Map<ScreeningDto>(diagnose);
            return new Response<ScreeningDto>(true, "Screening Created successfully", result);
        }
        catch (Exception ex)
        {
            return new Response<ScreeningDto>(false, "Error: " + ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> UpdateAsync(string id, UpdateScreeningDto dto)
    {
        if (!ObjectId.TryParse(id, out var objectId))
            return new Response<bool>(false, "Invalid ID format", false);

        var diagnose = await context.Screenings.FirstOrDefaultAsync(x => x._id == objectId);
        if (diagnose == null)
            return new Response<bool>(false, "Screening not found", false);

        mapper.Map(dto, diagnose);
        context.Screenings.Update(diagnose);
        await context.SaveChangesAsync();

        return new Response<bool>(true, "Screening updated successfully", true);
    }
//____________________________________________________________________________________________________________________________________________________

}