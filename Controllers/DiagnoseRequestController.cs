using KKESH_ROP.DTO.DiagnoseRequest;
using KKESH_ROP.Interfaces.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace KKESH_ROP.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DiagnoseRequestController(IDiagnoseRequestRepository diagnoseRequestRepository) : ControllerBase
{
    
//____________________________________________________________________________________________________________________________________________________

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] GetAllPaginatedDto dto)
    {
        var response = await diagnoseRequestRepository.GetAllAsync(dto);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpGet("hospital")]
    public async Task<IActionResult> GetAllForHospital([FromQuery] GetAllPaginatedByIdDto dto)
    {
        var response = await diagnoseRequestRepository.GetAllForHospitalAsync(dto);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpGet("physician")]
    public async Task<IActionResult> GetAllForPhysician([FromQuery] GetAllPaginatedByIdDto dto)
    {
        var response = await diagnoseRequestRepository.GetAllForPhysicianAsync(dto);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpGet("secondOpinion")]
    public async Task<IActionResult> GetAllForSecondOpinion([FromQuery] GetAllPaginatedByIdDto dto)
    {
        var response = await diagnoseRequestRepository.GetAllForSecondOpinionAsync(dto);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var response = await diagnoseRequestRepository.GetByIdAsync(id);
        if (!response.Success) return NotFound(response);
        return Ok(response); 
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPost]
    public async Task<IActionResult> Create(CreateDiagnoseRequestDto dto)
    {
        var response = await diagnoseRequestRepository.CreateAsync(dto);
        if (!response.Success) return NotFound(response);
        return Ok(response); 
    }
//____________________________________________________________________________________________________________________________________________________


    [HttpPut("{id}/manualAssigment")]
    public async Task<IActionResult> AssignAndSetInProgress(string id, string assignedTo)
    {

        var response = await diagnoseRequestRepository.ManualAssigment(id, assignedTo);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________
   
    [HttpPut("{id}/status/in-progress")]
    public async Task<IActionResult> SetStatusInProgress(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusInProgress(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/not-possible")]
    public async Task<IActionResult> SetStatusNotPossible(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusNotPossible(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/second-opinion-required")]
    public async Task<IActionResult> SetStatusSecondOpinionRequired(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusSecondOpinionRequired(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/follow-up-scheduled")] 
    public async Task<IActionResult> SetStatusFollowUpScheduled(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusFollowUpScheduled(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/retake-imaging")]
    public async Task<IActionResult> SetStatusRetakeImaging(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusRetakeImaging(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/post-imaging-review")]
    public async Task<IActionResult> SetStatusPostImagingReview(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusPostImagingReview(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/completed")]
    public async Task<IActionResult> SetStatusCompleted(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusCompleted(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/neglected")]
    public async Task<IActionResult> SetStatusNeglected(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusNeglected(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

    [HttpPut("{id}/status/cancelled")]
    public async Task<IActionResult> SetStatusCancelled(string id)
    {
        var response = await diagnoseRequestRepository.SetStatusCancelled(id);
        return Ok(response);
    }
//____________________________________________________________________________________________________________________________________________________

}