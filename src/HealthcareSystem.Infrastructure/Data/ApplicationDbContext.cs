using System;
using System.Text;
using HealthcareSystem.Domain.Enums;
using HealthcareSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace HealthcareSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Admin> Admins { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Availability> Availabilities { get; set; }
    public DbSet<Appointment> Appointments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>().HasKey(e => e.Id);
        modelBuilder.Entity<User>().HasIndex(e => e.Email).IsUnique();
        modelBuilder.Entity<User>().Property(e => e.Email).IsRequired().HasMaxLength(255);
        modelBuilder.Entity<User>().Property(e => e.FirstName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<User>().Property(e => e.LastName).IsRequired().HasMaxLength(100);
        modelBuilder.Entity<User>().HasOne(u => u.Patient)
            .WithOne(p => p.User)
            .HasForeignKey<Patient>(p => p.UserId);
        modelBuilder.Entity<User>().HasOne(u => u.Doctor)
            .WithOne(d => d.User)
            .HasForeignKey<Doctor>(d => d.UserId);
        modelBuilder.Entity<User>().HasOne(u => u.Admin)
            .WithOne(a => a.User)
            .HasForeignKey<Admin>(a => a.UserId);

        // Appointment configuration
        modelBuilder.Entity<Appointment>().HasKey(e => e.Id);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>().HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Add seed data
        SeedData(modelBuilder);
    }

    private void SeedData(ModelBuilder modelBuilder)
    {
        // Seed departments
        var cardiology = new Department 
        { 
            Id = Guid.NewGuid(), 
            Name = "Cardiology", 
            Description = "Heart and cardiovascular care" 
        };
        
        modelBuilder.Entity<Department>().HasData(cardiology);

        // Seed an admin user
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@healthcare.com",
            PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes("admin123")),
            FirstName = "Admin",
            LastName = "User",
            Role = UserRole.Admin,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        modelBuilder.Entity<User>().HasData(adminUser);

        var admin = new Admin
        {
            Id = Guid.NewGuid(),
            UserId = adminUser.Id
        };
        modelBuilder.Entity<Admin>().HasData(admin);
    }
}