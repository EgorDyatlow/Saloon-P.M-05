using Microsoft.EntityFrameworkCore;
using BeautySalonApp.Models;
namespace BeautySalonApp.Data;
public class BeautySalonContext : DbContext
{
    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<LoginAttempt> LoginAttempts { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Master> Masters { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<Appointment> Appointments { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database\saloon.mdf;Integrated Security=True;MultipleActiveResultSets=True;TrustServerCertificate=True;Encrypt=False;Connect Timeout=30;",
                sqlServerOptions => sqlServerOptions.EnableRetryOnFailure()
            );
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Client).WithMany(c => c.Appointments).HasForeignKey(a => a.ClientId);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Master).WithMany(m => m.Appointments).HasForeignKey(a => a.MasterId);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Service).WithMany(s => s.Appointments).HasForeignKey(a => a.ServiceId);
        base.OnModelCreating(modelBuilder);
    }
}
