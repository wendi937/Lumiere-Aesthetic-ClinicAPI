using LumiereClinicAPI.Data;
using LumiereClinicAPI.DTOs;
using LumiereClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LumiereClinicAPI.Services;

public class BookingService : IBookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto dto)
    {
        // Optional safety checks (recommended)
        var serviceExists = await _context.Services.AnyAsync(s => s.Id == dto.ServiceId);
        var staffExists = await _context.Staff.AnyAsync(s => s.Id == dto.StaffId);

        if (!serviceExists || !staffExists)
            throw new InvalidOperationException("Invalid service or staff.");

        var booking = new Booking
        {
            ServiceId = dto.ServiceId,
            StaffId = dto.StaffId,
            Date = dto.Date,
            Time = dto.Time,
            ClientName = dto.ClientName,
            ClientEmail = dto.ClientEmail,
            ClientPhone = dto.ClientPhone
        };

        _context.Booking.Add(booking);
        await _context.SaveChangesAsync();

        return new BookingResponseDto
        {
            Id = booking.Id,
            ServiceId = booking.ServiceId,
            StaffId = booking.StaffId,
            Date = booking.Date,
            Time = booking.Time,
            ClientName = booking.ClientName,
            ClientEmail = booking.ClientEmail,
            ClientPhone = booking.ClientPhone
        };
    }

    public async Task<List<BookingResponseDto>> GetAllBookingsAsync()
    {
        return await _context.Booking
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                ServiceId = b.ServiceId,
                StaffId = b.StaffId,
                Date = b.Date,
                Time = b.Time,
                ClientName = b.ClientName,
                ClientEmail = b.ClientEmail,
                ClientPhone = b.ClientPhone
            })
            .ToListAsync();
    }

    public async Task<BookingResponseDto?> GetBookingByIdAsync(int id)
    {
        return await _context.Booking
            .Where(b => b.Id == id)
            .Select(b => new BookingResponseDto
            {
                Id = b.Id,
                ServiceId = b.ServiceId,
                StaffId = b.StaffId,
                Date = b.Date,
                Time = b.Time,
                ClientName = b.ClientName,
                ClientEmail = b.ClientEmail,
                ClientPhone = b.ClientPhone
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DeleteBookingAsync(int id)
    {
        var booking = await _context.Booking.FirstOrDefaultAsync(b => b.Id == id);
        if (booking == null)
            return false;

        _context.Booking.Remove(booking);
        await _context.SaveChangesAsync();
        return true;
    }
}
