using System.Collections.Generic;
using HealthcareSystem.Domain.Interfaces;
namespace HealthcareSystem.Domain.Entities;

public class Doctor : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public string Specialization { get; set; }
    public Guid DepartmentId { get; set; }
    public Department Department { get; set; }
    public string LicenseNumber { get; set; }
    public int Experience { get; set; }
    public decimal? ConsultationFee { get; set; }
    
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
