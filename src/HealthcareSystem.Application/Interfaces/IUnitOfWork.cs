using System;
using System.Threading.Tasks;
using HealthcareSystem.Domain.Entities;

namespace HealthcareSystem.Application.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IRepository<User> Users { get; }
    IRepository<Patient> Patients { get; }
    IRepository<Doctor> Doctors { get; }
    IRepository<Admin> Admins { get; }
    IRepository<Department> Departments { get; }
    IRepository<Availability> Availabilities { get; }
    IRepository<Appointment> Appointments { get; }
    Task CommitAsync();
}
