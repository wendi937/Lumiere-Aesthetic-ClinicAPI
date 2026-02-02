using Microsoft.EntityFrameworkCore;
using LumiereClinicAPI.Data;
using LumiereClinicAPI.Models;
namespace LumiereClinicAPI.Services;


public class ContactService : IContactService
{
    private readonly AppDbContext _context;

    public ContactService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ContactMessage> AddMessageAsync(ContactMessage message)
    {
        _context.ContactMessages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public Task<List<ContactMessage>> GetAllMessagesAsync()
    {
        return _context.ContactMessages
            .OrderByDescending(m => m.CreatedAtUtc)
            .ToListAsync();
    }
}
