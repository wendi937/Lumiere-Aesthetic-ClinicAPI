using LumiereClinicAPI.DTOs;
namespace LumiereClinicAPI.Services;

public interface IStaffService
{
    Task<List<StaffResponseDto>> GetAllStaffAsync();
    Task<StaffResponseDto?> GetStaffByIdAsync(int id);
    Task<StaffResponseDto> CreateStaffAsync(StaffRequestDto dto);
    Task<StaffResponseDto?> UpdateStaffAsync(int id, StaffRequestDto dto);
    Task<bool> DeleteStaffAsync(int id);
    Task<List<StaffResponseDto>> GetStaffByServiceAsync(int serviceId);

}