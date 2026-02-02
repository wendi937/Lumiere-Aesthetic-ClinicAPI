using LumiereClinicAPI.DTOs;

namespace LumiereClinicAPI.Services;

public interface IBookingService
{
    Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto dto);
    Task<List<BookingResponseDto>> GetAllBookingsAsync();
    Task<BookingResponseDto?> GetBookingByIdAsync(int id);
    Task<bool> DeleteBookingAsync(int id);
}