namespace LumiereClinicAPI.Models;
using System.ComponentModel.DataAnnotations;
public class Booking
{
    public int Id { get; set; }
    
    [Required]
    public int ServiceId { get; set; }
    public Service? Service { get; set; }
    [Required]
    public int StaffId { get; set; }
    public Staff? Staff { get; set; }
    
    [Required]
    public DateTime Date { get; set; }
    [Required]
    public string Time { get; set; }
    [Required]
    public string ClientName { get; set; }
    [Required]
    [EmailAddress]
    public string ClientEmail { get; set; }
    [Required]
    [Phone]
    public string ClientPhone { get; set; }
}