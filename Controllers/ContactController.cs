using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using LumiereClinicAPI.DTOs;
using LumiereClinicAPI.Models;
using LumiereClinicAPI.Services;
namespace LumiereClinicAPI.Controllers;

[EnableCors("AllowAll")]
[ApiController]
[Route("api/[controller]")]
public class ContactController(IContactService contactService) : ControllerBase
{
    private readonly IContactService _contactService = contactService;

    // POST: api/Contact/SendMessage
    [HttpPost("SendMessage")]
    public async Task<ActionResult> SendMessage(ContactMessageRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName))
            return BadRequest("Full name is required.");

        if (string.IsNullOrWhiteSpace(dto.Email))
            return BadRequest("Email is required.");

        if (string.IsNullOrWhiteSpace(dto.Message))
            return BadRequest("Message is required.");

        var message = new ContactMessage
        {
            FullName = dto.FullName.Trim(),
            Email = dto.Email.Trim(),
            Subject = string.IsNullOrWhiteSpace(dto.Subject) ? null : dto.Subject.Trim(),
            Message = dto.Message.Trim(),
            CreatedAtUtc = DateTime.UtcNow
        };

        await _contactService.AddMessageAsync(message);

        return Ok("Message saved successfully.");
    }
    // GET: api/Contact/GetAllMessages
    [HttpGet("GetAllMessages")]
    public async Task<ActionResult> GetAllMessages()
    {
        var messages = await _contactService.GetAllMessagesAsync();
        return Ok(messages);
    }

}