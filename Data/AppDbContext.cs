using LumiereClinicAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LumiereClinicAPI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<Service> Services { get; set; }
    public DbSet<Staff> Staff { get; set; }
    public DbSet<Booking> Booking { get; set; }
    public DbSet<StaffService> StaffService { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StaffService>().HasKey(ss => new { ss.StaffId, ss.ServiceId });
    base.OnModelCreating(modelBuilder);    
    }
}