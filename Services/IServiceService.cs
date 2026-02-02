using LumiereClinicAPI.DTOs;

namespace LumiereClinicAPI.Services;

public interface IServiceService
{
    //CRUD
    Task<List<ServiceResponseDto>> GetAllServicesAsync();
    Task<ServiceResponseDto?> GetServiceByIdAsync(int id);
    Task<ServiceResponseDto> CreateServiceAsync(ServiceRequestDto service);
    Task<ServiceResponseDto?> UpdateServiceAsync(int id, ServiceRequestDto service);
    Task<bool> DeleteServiceAsync(int id);
    
    //Prices page
    Task<List<CategoryPriceListDto>> GetPricesByCategoryAsync();
    

}