using KKESH_ROP.DTO.JoinMedicalCenter;
using KKESH_ROP.DTO.MedicalCenter;
using KKESH_ROP.Enums;
using KKESH_ROP.Helpers;
using KKESH_ROP.Interfaces.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace KKESH_ROP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JoinMedicalCenterController(IJoinMedicalCenterRepository joinMedicalCenterRepository, 
    IMedicalCenterRepository medicalCenterRepository) : ControllerBase
{
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var response = await joinMedicalCenterRepository.GetAllAsync();
        return Ok(response);
    }

    
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var response = await joinMedicalCenterRepository.GetByIdAsync(id);
        if (!response.Success) return NotFound(response);
        return Ok(response);
    }

    
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetByUserId(string userId)
    {
        var response = await joinMedicalCenterRepository.GetByUserIdAsync(userId);
        if (!response.Success) return NotFound(response);
        return Ok(response);
    }

    
    [HttpGet("status/{status}")]
    public async Task<IActionResult> GetByStatus(JoinMedicalCenterStatus status)
    {
        var response = await joinMedicalCenterRepository.GetByStatusAsync(status);
        return Ok(response);
    }

    
    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingRequests()
    {
        var response = await joinMedicalCenterRepository.GetPendingRequestsAsync();
        return Ok(response);
    }

    
    [HttpGet("integration")]
    public async Task<IActionResult> GetIntegrationRequests()
    {
        var response = await joinMedicalCenterRepository.GetByStatusAsync(JoinMedicalCenterStatus.Integration);
        return Ok(response);
    }

    
    [HttpGet("validation")]
    public async Task<IActionResult> GetValidationRequests()
    {
        var response = await joinMedicalCenterRepository.GetByStatusAsync(JoinMedicalCenterStatus.Validation);
        return Ok(response);
    }

    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJoinMedicalCenterRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(false, "Invalid model", null));

        var response = await joinMedicalCenterRepository.CreateAsync(dto);
        if (!response.Success)
            return BadRequest(response);

        return Ok(response);
    }

    
    [HttpPut("{id}/process")]
    public async Task<IActionResult> Process(string id, [FromBody] ProcessJoinMedicalCenterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new Response<string>(false, "Invalid model", null));

        // Process the join request
        var processResponse = await joinMedicalCenterRepository.ProcessAsync(id, dto);
        if (!processResponse.Success)
            return NotFound(processResponse);

        // If approved, update the medical center status to Approved
        if (dto.Status == JoinMedicalCenterStatus.Approved)
        {
            var joinRequestResponse = await joinMedicalCenterRepository.GetByIdAsync(id);
            if (joinRequestResponse.Success)
            {
                // Get the medical center by userId first
                var medicalCenterResponse = await medicalCenterRepository.GetByUserIdAsync(joinRequestResponse.Data.UserId);
                if (medicalCenterResponse.Success)
                {
                    // Update medical center status to Approved
                    var updateMedicalCenterDto = new UpdateMedicalCenterDto
                    {
                        Status = MedicalCenterStatus.Approved
                    };

                    var medicalCenterUpdateResponse = await medicalCenterRepository.UpdateAsync(medicalCenterResponse.Data.Id, updateMedicalCenterDto);
                    
                    return Ok(new Response<object>(true, 
                        "Join request approved and medical center activated successfully", 
                        new { JoinRequest = processResponse, MedicalCenterUpdate = medicalCenterUpdateResponse }));
                }
            }
        }
        else if (dto.Status == JoinMedicalCenterStatus.Rejected)
        {
            var joinRequestResponse = await joinMedicalCenterRepository.GetByIdAsync(id);
            if (joinRequestResponse.Success)
            {
                // Get the medical center by userId first
                var medicalCenterResponse = await medicalCenterRepository.GetByUserIdAsync(joinRequestResponse.Data.UserId);
                if (medicalCenterResponse.Success)
                {
                    // Update medical center status to Rejected
                    var updateMedicalCenterDto = new UpdateMedicalCenterDto
                    {
                        Status = MedicalCenterStatus.Rejected
                    };

                    var medicalCenterUpdateResponse = await medicalCenterRepository.UpdateAsync(medicalCenterResponse.Data.Id, updateMedicalCenterDto);
                    
                    return Ok(new Response<object>(true, 
                        "Join request rejected and medical center status updated", 
                        new { JoinRequest = processResponse, MedicalCenterUpdate = medicalCenterUpdateResponse }));
                }
            }
        }

        return Ok(processResponse);
    }

    
    [HttpPut("{id}/move-to-integration")]
    public async Task<IActionResult> MoveToIntegration(string id, [FromBody] ProcessJoinMedicalCenterActionDto dto)
    {
        var processDto = new ProcessJoinMedicalCenterDto
        {
            Status = JoinMedicalCenterStatus.Integration,
            ProcessedBy = dto.ProcessedBy
        };
        return await Process(id, processDto);
    }

    
    [HttpPut("{id}/move-to-validation")]
    public async Task<IActionResult> MoveToValidation(string id, [FromBody] ProcessJoinMedicalCenterActionDto dto)
    {
        var processDto = new ProcessJoinMedicalCenterDto
        {
            Status = JoinMedicalCenterStatus.Validation,
            ProcessedBy = dto.ProcessedBy
        };
        return await Process(id, processDto);
    }

    
    [HttpPut("{id}/approve")]
    public async Task<IActionResult> Approve(string id, [FromBody] ProcessJoinMedicalCenterActionDto dto)
    {
        var processDto = new ProcessJoinMedicalCenterDto
        {
            Status = JoinMedicalCenterStatus.Approved,
            ProcessedBy = dto.ProcessedBy
        };
        return await Process(id, processDto);
    }

    
    [HttpPut("{id}/reject")]
    public async Task<IActionResult> Reject(string id, [FromBody] ProcessJoinMedicalCenterActionDto dto)
    {
        var processDto = new ProcessJoinMedicalCenterDto
        {
            Status = JoinMedicalCenterStatus.Rejected,
            ProcessedBy = dto.ProcessedBy,
            RejectionReason = dto.Comments
        };
        return await Process(id, processDto);
    }

    
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var response = await joinMedicalCenterRepository.DeleteAsync(id);
        if (!response.Success) return NotFound(response);
        return Ok(response);
    }
}
