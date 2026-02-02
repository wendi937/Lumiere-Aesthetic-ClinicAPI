namespace LumiereClinicAPI.Services;
using LumiereClinicAPI.Models;
public interface IContactService
{
    Task<ContactMessage> AddMessageAsync(ContactMessage message);
    Task<List<ContactMessage>> GetAllMessagesAsync();
}