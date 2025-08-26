using AutoMapper;
using KKESH_ROP.Data;
using KKESH_ROP.DTO.Treatment;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Models;
using MongoDB.Bson;

namespace KKESH_ROP.Repositories;

public class TreatmentRepository (IMapper mapper, ApplicationDbContext context) : ITreatmentRepository
{
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<TreatmentDto>>> GetAllAsync(int page , int pageSize)
    {
        try
        {
            if (page <= 0 || pageSize <= 0)
            {
                page = 1;
                pageSize = 5;
            }
            
            var treatments = await context.Treatments.ToListAsync();
            
            var total = treatments.Count;
            
            treatments = treatments.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            var result = mapper.Map<List<TreatmentDto>>(treatments);
            
            var pagination = new Pagination<TreatmentDto>
            {
                Page = page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<TreatmentDto>>(true, "Data retrieved successfully", pagination);
        }
        catch (Exception exception)
        {
            return new Response<Pagination<TreatmentDto>>(true, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<TreatmentDto>> GetByIdAsync(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<TreatmentDto>(false, "Invalid ID format", null);

            var treatment = await context.Treatments.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (treatment == null)
                return new Response<TreatmentDto>(false, "Consultant not found", null);

            var result = mapper.Map<TreatmentDto>(treatment);
            return new Response<TreatmentDto>(true, "Data retrieved successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<TreatmentDto>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<TreatmentDto>> CreateAsync(CreateTreatmentDto dto)
    {
        try
        {
            dto ??= new CreateTreatmentDto
            {
                IsPatientTreated = false,
                EyeSelection = null,
                TreatmentType = null,
                AntiVEGFType = null,
                Dosage = null,
                DoctorId = null,
                PatientId = null,
                CreatedBy = null,
                TreatmentDate = null
            };
            
            var treatment = mapper.Map<Treatment>(dto);
            await context.Treatments.AddAsync(treatment);
            await context.SaveChangesAsync();

            var result = mapper.Map<TreatmentDto>(treatment);
            return new Response<TreatmentDto>(true, "Consultant created successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<TreatmentDto>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> UpdateAsync(string id, UpdateTreatmentDto dto)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<bool>(false, "Invalid ID format", false);

            var treatment = await context.Treatments.FirstOrDefaultAsync(x => x._id == objectId);
            if (treatment == null)
                return new Response<bool>(false, "Consultant not found", false);

            mapper.Map(dto, treatment);
            context.Treatments.Update(treatment);
            await context.SaveChangesAsync();

            return new Response<bool>(true, "Consultant updated successfully", true);
        }
        catch (Exception exception)
        {
            return new Response<bool>(false, "Error " + exception.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________
}