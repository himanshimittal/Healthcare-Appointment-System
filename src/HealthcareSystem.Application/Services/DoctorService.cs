using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;
using HealthcareSystem.Application.Interfaces;

namespace HealthcareSystem.Application.Services;

public class DoctorService : IDoctorService
{
	private readonly IUnitOfWork _unitOfWork;

	public DoctorService(IUnitOfWork unitOfWork)
	{
		_unitOfWork = unitOfWork;
	}

	public async Task<List<Doctor>> GetDoctorsAsync(string department, string specialization)
	{
		var doctors = (await _unitOfWork.Doctors.GetAllAsync()).ToList();
		if (!string.IsNullOrEmpty(department))
			doctors = doctors.Where(d => d.Department != null && d.Department.Name == department).ToList();
		if (!string.IsNullOrEmpty(specialization))
			doctors = doctors.Where(d => d.Specialization == specialization).ToList();
		return doctors;
	}

	public async Task<Doctor> GetDoctorByIdAsync(Guid id)
	{
		return await _unitOfWork.Doctors.GetByIdAsync(id);
	}

	public async Task<List<TimeSpan>> GetAvailableSlots(Guid doctorId, DateTime date)
	{
		// Simplified: find availabilities for that day and return 30-min slots that are not booked
		var dayOfWeek = (int)date.DayOfWeek;
		var availabilities = (await _unitOfWork.Availabilities.FindAsync(a => a.DoctorId == doctorId && a.DayOfWeek == dayOfWeek)).ToList();
		var appointments = (await _unitOfWork.Appointments.FindAsync(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date)).ToList();

		var slots = new List<TimeSpan>();
		foreach (var availability in availabilities)
		{
			var start = availability.StartTime;
			while (start + TimeSpan.FromMinutes(30) <= availability.EndTime)
			{
				if (!appointments.Any(a => a.StartTime == start))
					slots.Add(start);
				start = start.Add(TimeSpan.FromMinutes(30));
			}
		}
		return slots;
	}

	public async Task<Doctor> CreateDoctorAsync(CreateDoctorDto dto)
	{
		var doctor = new Doctor
		{
			Id = Guid.NewGuid(),
			UserId = dto.UserId,
			Specialization = dto.Specialization,
			DepartmentId = dto.DepartmentId,
			LicenseNumber = dto.LicenseNumber,
			Experience = dto.Experience,
			ConsultationFee = dto.ConsultationFee
		};

		await _unitOfWork.Doctors.AddAsync(doctor);
		await _unitOfWork.CommitAsync();
		return doctor;
	}
}

