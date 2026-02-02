namespace LumiereClinicAPI.Models;
using System.ComponentModel.DataAnnotations;
public class Staff
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    
    public string? Role { get; set; }
    public string? Email { get; set; }
    
    public List<StaffService>? StaffServices { get; set; }
}