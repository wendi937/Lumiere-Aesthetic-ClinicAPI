using System.ComponentModel.DataAnnotations;
namespace LumiereClinicAPI.Models;
    public class Service
    {
        public int Id { get; set; }
        
        [Required]
        public string Name { get; set; }
        public string? Category { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public int? Duration { get; set; }
        
        public List<StaffService>? StaffServices { get; set; }
}