using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;

namespace HealthcareSystem.Application.Interfaces;

public interface IDoctorService
{
	Task<List<Doctor>> GetDoctorsAsync(string department, string specialization);
	Task<Doctor> GetDoctorByIdAsync(Guid id);
	Task<List<TimeSpan>> GetAvailableSlots(Guid doctorId, DateTime date);
	Task<Doctor> CreateDoctorAsync(CreateDoctorDto dto);
}

