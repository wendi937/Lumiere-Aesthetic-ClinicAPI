using LumiereClinicAPI.DTOs;
using LumiereClinicAPI.Models;
using LumiereClinicAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace LumiereClinicAPI.Services;

public class StaffService : IStaffService
{
    private readonly AppDbContext _context;
    public StaffService(AppDbContext context)
    {
        _context = context;
    }
    
    public async Task<List<StaffResponseDto>> GetAllStaffAsync()
    {
        return await _context.Staff
            .Select(s => new StaffResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Role = s.Role,
                Email = s.Email
            })
            .ToListAsync();    }

    public async Task<StaffResponseDto?> GetStaffByIdAsync(int id)
    {
        return await _context.Staff
            .Where(s => s.Id == id)
            .Select(s => new StaffResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Role = s.Role,
                Email = s.Email
            })
            .FirstOrDefaultAsync();    }

    public async Task<StaffResponseDto> CreateStaffAsync(StaffRequestDto dto)
    {
        var staff = new Staff
        {
            Name = dto.Name,
            Role = dto.Role,
            Email = dto.Email
        };

        _context.Staff.Add(staff);
        await _context.SaveChangesAsync();

        return new StaffResponseDto
        {
            Id = staff.Id,
            Name = staff.Name,
            Role = staff.Role,
            Email = staff.Email
        };
    }

    public async Task<StaffResponseDto?> UpdateStaffAsync(int id, StaffRequestDto dto)
    {
        var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Id == id);
        if (staff == null)
            return null;

        staff.Name = dto.Name;
        staff.Role = dto.Role;
        staff.Email = dto.Email;

        await _context.SaveChangesAsync();

        return new StaffResponseDto
        {
            Id = staff.Id,
            Name = staff.Name,
            Role = staff.Role,
            Email = staff.Email
        };    }

    public async Task<bool> DeleteStaffAsync(int id)
    {
        var staff = await _context.Staff.FirstOrDefaultAsync(s => s.Id == id);
        if (staff == null)
            return false;

        _context.Staff.Remove(staff);
        await _context.SaveChangesAsync();
        return true;    }
    public async Task<List<StaffResponseDto>> GetStaffByServiceAsync(int serviceId)
    {
        return await _context.StaffService
            .Where(ss => ss.ServiceId == serviceId)
            .Include(ss => ss.Staff)
            .Select(ss => new StaffResponseDto
            {
                Id = ss.Staff.Id,
                Name = ss.Staff.Name,
                Role = ss.Staff.Role,
                Email = ss.Staff.Email
            })
            .ToListAsync();
    }

}