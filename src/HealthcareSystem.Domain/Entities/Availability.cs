using System;
using HealthcareSystem.Domain.Interfaces;

namespace HealthcareSystem.Domain.Entities;

public class Availability : IEntity
{
	public Guid Id { get; set; }
	public Guid DoctorId { get; set; }
	public Doctor Doctor { get; set; }
	public int DayOfWeek { get; set; }
	public TimeSpan StartTime { get; set; }
	public TimeSpan EndTime { get; set; }
	public bool IsAvailable { get; set; } = true;
}

