using System;
using System.Threading.Tasks;
using HealthcareSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using HealthcareSystem.Infrastructure.Data;
using HealthcareSystem.Infrastructure.Repositories;

namespace HealthcareSystem.Infrastructure.Repositories;

using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Domain.Entities;

public class UnitOfWork : IUnitOfWork
{
	private readonly ApplicationDbContext _context;
	private bool _disposed;

	public HealthcareSystem.Application.Interfaces.IRepository<User> Users { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Patient> Patients { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Doctor> Doctors { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Admin> Admins { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Department> Departments { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Availability> Availabilities { get; }
	public HealthcareSystem.Application.Interfaces.IRepository<Appointment> Appointments { get; }

	public UnitOfWork(ApplicationDbContext context)
	{
		_context = context;
		Users = (HealthcareSystem.Application.Interfaces.IRepository<User>)new Repository<User>(context);
		Patients = (HealthcareSystem.Application.Interfaces.IRepository<Patient>)new Repository<Patient>(context);
		Doctors = (HealthcareSystem.Application.Interfaces.IRepository<Doctor>)new Repository<Doctor>(context);
		Admins = (HealthcareSystem.Application.Interfaces.IRepository<Admin>)new Repository<Admin>(context);
		Departments = (HealthcareSystem.Application.Interfaces.IRepository<Department>)new Repository<Department>(context);
		Availabilities = (HealthcareSystem.Application.Interfaces.IRepository<Availability>)new Repository<Availability>(context);
		Appointments = (HealthcareSystem.Application.Interfaces.IRepository<Appointment>)new Repository<Appointment>(context);
	}

	public async Task CommitAsync()
	{
		await _context.SaveChangesAsync();
	}

	public void Dispose()
	{
		if (!_disposed)
		{
			_context.Dispose();
			_disposed = true;
		}
		GC.SuppressFinalize(this);
	}
}

