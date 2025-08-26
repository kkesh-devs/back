using AutoMapper;
using KKESH_ROP.Data;
using KKESH_ROP.DTO.Examination;
using KKESH_ROP.Enums;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Models;
using MongoDB.Bson;

namespace KKESH_ROP.Repositories;

public class ExaminationRepository(IMapper mapper, ApplicationDbContext context) : IExaminationRepository
{
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<ExaminationDto>>> GetAllAsync(int page , int pageSize)
    {
        try
        {
            if (page <= 0 || pageSize <= 0)
            {
                page = 1;
                pageSize = 5;
            }
            
            var examinations = await context.Examinations.ToListAsync();
            
            var total = examinations.Count;
            
            examinations = examinations.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            
            var result = mapper.Map<List<ExaminationDto>>(examinations);
            
            var pagination = new Pagination<ExaminationDto>
            {
                Page = page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<ExaminationDto>>(true, "Data retrieved successfully", pagination);
        }
        catch (Exception exception)
        {
            return new Response<Pagination<ExaminationDto>>(false, "Error " + exception.Message, null);
        }
    }

//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<ExaminationDto>> GetByIdAsync(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<ExaminationDto>(false, "Invalid ID format", null);

            var item = await context.Examinations.FirstOrDefaultAsync(x => x._id == objectId);
            if (item == null)
                return new Response<ExaminationDto>(false, "Examination not found", null);

            var result = mapper.Map<ExaminationDto>(item);
            return new Response<ExaminationDto>(true, "Data retrieved successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<ExaminationDto>(false, "Error " + exception.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<ExaminationDto>> CreateAsync(CreateExaminationDto dto, string requestId)
    {
        try
        {
            if (!ObjectId.TryParse(requestId, out var objectId))
                return new Response<ExaminationDto>(false, "Invalid ID format", null);

            var request = await context.DiagnoseRequests.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (request == null)
                return new Response<ExaminationDto>(false, "Request not found", null);
            
            var entity = mapper.Map<Examination>(dto);

            // ensure both eyes exist (defensive)
            entity.LeftEye ??= new EyeExamination();
            entity.RightEye ??= new EyeExamination();

            entity.Status = request.Status switch
            {
                DiagnoseReqStatusEnum.New => ExaminationStatus.Initial,
                DiagnoseReqStatusEnum.SecondOpinionRequired => ExaminationStatus.SecondOpinion,
                _ => entity.Status
            };

            entity.Timestamp.CreatedAt = DateTime.Now;
            entity.Timestamp.UpdatedAt = null;

            await context.Examinations.AddAsync(entity);
            await context.SaveChangesAsync();

            var result = mapper.Map<ExaminationDto>(entity);
            return new Response<ExaminationDto>(true, "Examination created successfully", result);
        }
        catch (Exception exception)
        {
            return new Response<ExaminationDto>(false, "Error " + exception.Message, null);
        }
    }

//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> UpdateAsync(string id, UpdateExaminationDto dto)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<bool>(false, "Invalid ID format", false);

            var entity = await context.Examinations
                .Include(examination => examination.LeftEye)
                .Include(examination => examination.RightEye)
                .Include(examination => examination.Timestamp)
                .FirstOrDefaultAsync(x => x._id == objectId);
            
            
            if (entity == null)
                return new Response<bool>(false, "Examination not found", false);

            // Ensure nested objects exist before mapping partial updates
            entity.LeftEye ??= new EyeExamination();
            entity.RightEye ??= new EyeExamination();

            // Map only provided (non-null) sub-objects
            if (dto.LeftEye != null)
                mapper.Map(dto.LeftEye, entity.LeftEye);

            if (dto.RightEye != null)
                mapper.Map(dto.RightEye, entity.RightEye);
            
            entity.Timestamp.UpdatedAt = DateTime.Now;

            context.Examinations.Update(entity);
            await context.SaveChangesAsync();

            return new Response<bool>(true, "Examination updated successfully", true);
        }
        catch (Exception exception)
        {
            return new Response<bool>(false, "Error " + exception.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> ChangeExaminationStatus(string id, ExaminationStatus status)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<bool>(false, "Invalid ID format", false);

            var item = await context.Examinations.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (item == null)
                return new Response<bool>(false, "Examination not found", false);

            item.Status = status;
            await context.Examinations.AddAsync(item);
            await context.SaveChangesAsync();
            
            return new Response<bool>(true, "Status updated successfully", true);
        }
        catch (Exception exception)
        {
            return new Response<bool>(false, "Error " + exception.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________
}
