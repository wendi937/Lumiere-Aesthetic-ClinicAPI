using LumiereClinicAPI.DTOs;
using LumiereClinicAPI.Services;
using Microsoft.AspNetCore.Mvc; 

namespace LumiereClinicAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController : ControllerBase
{
    private readonly IServiceService _serviceService;

    public ServicesController(IServiceService serviceService)
    {
        _serviceService = serviceService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ServiceResponseDto>>> GetAll()
    {
        var services = await _serviceService.GetAllServicesAsync();
        return Ok(services);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ServiceResponseDto>> GetById(int id)
    {
        var service = await _serviceService.GetServiceByIdAsync(id);
        if (service == null)
            return NotFound();
        
        return Ok(service);
    }

    [HttpPost]
    public async Task<ActionResult<ServiceResponseDto>> Create(ServiceRequestDto dto)
    {
        var createdService = await _serviceService.CreateServiceAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = createdService.Id }, createdService);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ServiceResponseDto>> Update(int id, ServiceRequestDto dto)
    {
        var updatedService = await _serviceService.UpdateServiceAsync(id, dto);
        if(updatedService == null)
            return NotFound();
        
        return Ok(updatedService);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _serviceService.DeleteServiceAsync(id);
        if(!deleted)
            return NotFound();
        return NoContent();
    }

    [HttpGet("prices")]
    public async Task<ActionResult<List<CategoryPriceListDto>>> GetPricesByCategory()
    {
        var prices = await _serviceService.GetPricesByCategoryAsync();
        return Ok(prices);
    }
}