using LumiereClinicAPI.DTOs;
using LumiereClinicAPI.Services;
using Microsoft.AspNetCore.Mvc; 
namespace LumiereClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController : ControllerBase
{
    private readonly IStaffService _staffService;

    public StaffController(IStaffService staffService)
    {
        _staffService = staffService;
    }
    
    [HttpGet]
    public async Task<ActionResult<List<StaffResponseDto>>> GetAll()
    {
        var staff = await _staffService.GetAllStaffAsync();
        return Ok(staff);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StaffResponseDto>> GetById(int id)
    {
        var staff = await _staffService.GetStaffByIdAsync(id);
        if (staff == null)
            return NotFound();

        return Ok(staff);
    }
    
    [HttpPost]
    public async Task<ActionResult<StaffResponseDto>> Create(StaffRequestDto dto)
    {
        var createdStaff = await _staffService.CreateStaffAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdStaff.Id }, createdStaff);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<StaffResponseDto>> Update(int id, StaffRequestDto dto)
    {
        var updatedStaff = await _staffService.UpdateStaffAsync(id, dto);
        if (updatedStaff == null)
            return NotFound();

        return Ok(updatedStaff);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _staffService.DeleteStaffAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }
    [HttpGet("by-service/{serviceId}")]
    public async Task<ActionResult<List<StaffResponseDto>>> GetStaffByService(int serviceId)
    {
        var staff = await _staffService.GetStaffByServiceAsync(serviceId);
        return Ok(staff);
    }

}