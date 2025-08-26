using AutoMapper;
using KKESH_ROP.Data;
using KKESH_ROP.DTO.DiagnoseRequest;
using KKESH_ROP.Enums;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using KKESH_ROP.Models;
using MongoDB.Bson;

namespace KKESH_ROP.Repositories;

public class DiagnoseRequestRepository(
    ApplicationDbContext context, ITreatmentRepository treatmentRepository, 
    IScreeningRepository screeningRepository,
    IMapper mapper) : IDiagnoseRequestRepository
{
   
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<DiagnoseRequestDto>>> GetAllAsync(GetAllPaginatedDto dto)
    {
        try
        {
            
            if (dto.Page <= 0 || dto.PageSize <= 0)
            {
                dto.Page = 1;
                dto.PageSize = 5;
            }
            
            var requests = await context.DiagnoseRequests.ToListAsync();
            
            var total = requests.Count;

            requests = requests.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();
            
            var result = mapper.Map<List<DiagnoseRequestDto>>(requests);
            
            var pagination = new Pagination<DiagnoseRequestDto>
            {
                Page = dto.Page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<DiagnoseRequestDto>>(true, "Requests retrieved successfully", pagination);
        }
        catch (Exception ex)
        {
            return new Response<Pagination<DiagnoseRequestDto>>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForHospitalAsync(GetAllPaginatedByIdDto dto)
    {
        try
        {
            
            if (dto.Page <= 0 || dto.PageSize <= 0)
            {
                dto.Page = 1;
                dto.PageSize = 5;
            }
            
            
            var requests = await context.DiagnoseRequests
                    .Where(x => x.HospitalId == dto._id && x.Status == dto.Status)
                    .ToListAsync();

            
            var total = requests.Count;

            requests = requests.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();
            
            var result = mapper.Map<List<DiagnoseRequestDto>>(requests);
            
            var pagination = new Pagination<DiagnoseRequestDto>
            {
                Page = dto.Page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<DiagnoseRequestDto>>(true, "Requests retrieved successfully", pagination);
        }
        catch (Exception ex)
        {
            return new Response<Pagination<DiagnoseRequestDto>>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForSecondOpinionAsync(GetAllPaginatedByIdDto dto)
    {
        try
        {
            
            if (dto.Page <= 0 || dto.PageSize <= 0)
            {
                dto.Page = 1;
                dto.PageSize = 5;
            }
            
            
            var requests = await context.DiagnoseRequests
                .Where(x => x.SecondOpinionDrId == dto._id && x.Status == dto.Status)
                .ToListAsync();

            
            var total = requests.Count;

            requests = requests.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();
            
            var result = mapper.Map<List<DiagnoseRequestDto>>(requests);
            
            var pagination = new Pagination<DiagnoseRequestDto>
            {
                Page = dto.Page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<DiagnoseRequestDto>>(true, "Requests retrieved successfully", pagination);
        }
        catch (Exception ex)
        {
            return new Response<Pagination<DiagnoseRequestDto>>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<Pagination<DiagnoseRequestDto>>> GetAllForPhysicianAsync(GetAllPaginatedByIdDto dto)
    {
        try
        {
            
            if (dto.Page <= 0 || dto.PageSize <= 0)
            {
                dto.Page = 1;
                dto.PageSize = 5;
            }
            
            
            var requests = await context.DiagnoseRequests
                .Where(x => x.AssignedTo == dto._id && x.Status == dto.Status)
                .ToListAsync();
            
            
            var total = requests.Count;

            requests = requests.Skip((dto.Page - 1) * dto.PageSize).Take(dto.PageSize).ToList();
            
            var result = mapper.Map<List<DiagnoseRequestDto>>(requests);
            
            var pagination = new Pagination<DiagnoseRequestDto>
            {
                Page = dto.Page,
                Total = total,
                Items = result
            };
            
            return new Response<Pagination<DiagnoseRequestDto>>(true, "Requests retrieved successfully", pagination);
        }
        catch (Exception ex)
        {
            return new Response<Pagination<DiagnoseRequestDto>>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<DiagnoseRequestDto>> GetByIdAsync(string id)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<DiagnoseRequestDto>(false, "Invalid ID format", null);

            var request = await context.DiagnoseRequests.FirstOrDefaultAsync(x => x._id == objectId);
            
            if (request == null)
                return new Response<DiagnoseRequestDto>(false, "Request not found", null);

            var dto = mapper.Map<DiagnoseRequestDto>(request);
            
            return new Response<DiagnoseRequestDto>(true, "Request retrieved successfully", dto);
        }
        catch (Exception ex)
        {
            return new Response<DiagnoseRequestDto>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    //TO DO: Add Visit ID From The Other Database Here
    // TO DO: Add and check for request number and increment it automatically
    public async Task<Response<DiagnoseRequestDto>> CreateAsync(CreateDiagnoseRequestDto dto)
    {
        try
        {
            var request = mapper.Map<DiagnoseRequest>(dto);

            request.RequestNumber = 69;
            request.VisitId = Guid.NewGuid().ToString();

            var screening = await screeningRepository.CreateAsync(dto.ScreeningDto);
            
            if (!screening.Success)
            {
                return new Response<DiagnoseRequestDto>(false, "Failed to create screening: " + screening.Message, null);
            }
            
            request.ScreeningId = screening.Data._id;

            var treatment = await treatmentRepository.CreateAsync(dto.TreatmentDto);
                
            if (!treatment.Success)
            { 
                return new Response<DiagnoseRequestDto>(false, "Failed to create treatment: " + treatment.Message, null);
            }
            
            request.TreatmentId = treatment.Data._id;
            
            await context.DiagnoseRequests.AddAsync(request);
            await context.SaveChangesAsync();

            var result = mapper.Map<DiagnoseRequestDto>(request);
            return new Response<DiagnoseRequestDto>(true, "Consultant created successfully", result);
        }
        catch (Exception ex)
        {
            return new Response<DiagnoseRequestDto>(false, ex.Message, null);
        }
    }
//____________________________________________________________________________________________________________________________________________________


    public async Task<Response<bool>> ManualAssigment(string id, string assignedTo)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var reqObjectId))
                return new Response<bool>(false, "Invalid Request ID format", false);
            
            if (!ObjectId.TryParse(id, out var physicianObjectId))
                return new Response<bool>(false, "Invalid Physician ID format", false);

            // Check if request exists and is in New status
            var existingRequest = await context.DiagnoseRequests.Include(diagnoseRequest => diagnoseRequest.Timestamp)
                .FirstOrDefaultAsync(x => x._id == reqObjectId);
            
            if (existingRequest == null)
                return new Response<bool>(false, "Request not found", false);

            if (existingRequest.Status != DiagnoseReqStatusEnum.New)
                return new Response<bool>(false, "Request must be in 'New' status to assign and set to InProgress", false);
            
            var existingPhysician = await context.Physicians.FirstOrDefaultAsync(x => x._id == physicianObjectId);
            
            if (existingPhysician == null)
                return new Response<bool>(false, "Physician not found", false);

            existingRequest.AssignedTo = assignedTo;
            existingRequest.Status = DiagnoseReqStatusEnum.InProgress;
            existingRequest.Timestamp.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            
            existingPhysician.LastAssignedDate = DateTime.UtcNow;
            await context.SaveChangesAsync();

            return new Response<bool>(true, "Request assigned and set to InProgress successfully", true);
        }
        catch (Exception ex)
        {
            return new Response<bool>(false, ex.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusInProgress(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.InProgress);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusNotPossible(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.NotPossible);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusSecondOpinionRequired(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.SecondOpinionRequired);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusFollowUpScheduled(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.FollowUpScheduled);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusRetakeImaging(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.RetakeImaging);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusPostImagingReview(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.PostImagingReview);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusCompleted(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.Completed);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusNeglected(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.Neglected);
//____________________________________________________________________________________________________________________________________________________

    public async Task<Response<bool>> SetStatusCancelled(string id) => 
        await UpdateRequestStatus(id, DiagnoseReqStatusEnum.Cancelled);
//____________________________________________________________________________________________________________________________________________________

    private async Task<Response<bool>> UpdateRequestStatus(string id, DiagnoseReqStatusEnum status)
    {
        try
        {
            if (!ObjectId.TryParse(id, out var objectId))
                return new Response<bool>(false, "Invalid ID format", false);
            
            var request = await context.DiagnoseRequests.Include(diagnoseRequest => diagnoseRequest.Timestamp)
                .FirstOrDefaultAsync(x => x._id == objectId);
            
            if (request == null)
                return new Response<bool>(false, "Request not found", false);
            
            request.Status = status;
            request.Timestamp.UpdatedAt = DateTime.UtcNow;
            await context.SaveChangesAsync();
            

            return new Response<bool>(true, "Request status updated successfully", true);
        }
        catch (Exception ex)
        {
            return new Response<bool>(false, ex.Message, false);
        }
    }
//____________________________________________________________________________________________________________________________________________________

}
