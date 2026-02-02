namespace LumiereClinicAPI.DTOs;

public class BookingResponseDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public int StaffId { get; set; }
    public DateTime Date { get; set; }
    public string Time { get; set; }
    public string ClientName { get; set; }
    public string ClientEmail { get; set; }
    public string ClientPhone { get; set; }
}