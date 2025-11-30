using System;
using System.Collections.Generic;
using HealthcareSystem.Domain.Interfaces;

namespace HealthcareSystem.Domain.Entities;

public class Department : IEntity
{
	public Guid Id { get; set; }
	public string Name { get; set; }
	public string Description { get; set; }
	public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}

