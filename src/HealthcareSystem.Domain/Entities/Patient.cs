using System.Collections.Generic;
using HealthcareSystem.Domain.Interfaces;
namespace HealthcareSystem.Domain.Entities;

public class Patient : IEntity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public User User { get; set; }

	public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}

