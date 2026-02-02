using LumiereClinicAPI.Data;
using LumiereClinicAPI.Models;
using LumiereClinicAPI.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LumiereClinicAPI.Services;

public class ServiceService : IServiceService
{
    private readonly AppDbContext _context;
    public ServiceService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<ServiceResponseDto>> GetAllServicesAsync()
    {
        return await _context.Services.Select(s => new ServiceResponseDto()
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Description =  s.Description,
            Price = s.Price,
            Duration =  s.Duration
        }).ToListAsync();
    }

    public async Task<ServiceResponseDto?> GetServiceByIdAsync(int id)
    {
        return await _context.Services.Where(s=> s.Id == id).Select(s=> new ServiceResponseDto()
        {
            Id = s.Id,
            Name = s.Name,
            Category = s.Category,
            Description = s.Description,
            Price = s.Price,
            Duration = s.Duration
        }).FirstOrDefaultAsync();
    }

    public async Task<ServiceResponseDto> CreateServiceAsync(ServiceRequestDto dto)
    {
        var service = new Service
        {
            Name = dto.Name,
            Category = dto.Category,
            Description = dto.Description,
            Price = dto.Price,
            Duration = dto.Duration
        };
    _context.Services.Add(service);
    await _context.SaveChangesAsync();

    return new ServiceResponseDto
    {
        Id = service.Id,
        Name = service.Name,
        Category = service.Category,
        Description = service.Description,
        Price = service.Price,
        Duration = service.Duration
    }; 
 }

    public async Task<ServiceResponseDto?> UpdateServiceAsync(int id, ServiceRequestDto dto)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service==null)
            return null;
        
        service.Name = dto.Name;
        service.Category = dto.Category;
        service.Description = dto.Description;
        service.Price = dto.Price;
        service.Duration = dto.Duration;
        
        await _context.SaveChangesAsync();

        return new ServiceResponseDto
        {
            Id = service.Id,
            Name = service.Name,
            Category = service.Category,
            Description = service.Description,
            Price = service.Price,
            Duration = service.Duration
        };
    }

    public async Task<bool> DeleteServiceAsync(int id)
    {
        var service = await _context.Services.FirstOrDefaultAsync(s => s.Id == id);
        if (service == null)
            return false;
        
        _context.Services.Remove(service);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<CategoryPriceListDto>> GetPricesByCategoryAsync()
    {
        return await _context.Services.Where(s => s.Price != null).GroupBy(s=> s.Category).Select(g=>new CategoryPriceListDto
        {
            Category = g.Key ?? "Other",
            Items = g.Select(s=> new PriceItemDto{
            Name = s.Name,
            Price = s.Price
        }).ToList()
        }).ToListAsync();
    }
}