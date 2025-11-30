using System;
using HealthcareSystem.Domain.Interfaces;

namespace HealthcareSystem.Domain.Entities;

public class Admin : IEntity
{
	public Guid Id { get; set; }
	public Guid UserId { get; set; }
	public User User { get; set; }
}

