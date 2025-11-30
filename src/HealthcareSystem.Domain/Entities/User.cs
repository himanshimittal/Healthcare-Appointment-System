using System;
using HealthcareSystem.Domain.Enums;
using HealthcareSystem.Domain.Interfaces;

namespace HealthcareSystem.Domain.Entities;

public class User : IEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public string PasswordHash { get; set; }
    public UserRole Role { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    
    // Navigation properties
    public Patient? Patient { get; set; }
    public Doctor? Doctor { get; set; }
    public Admin? Admin { get; set; }
}
