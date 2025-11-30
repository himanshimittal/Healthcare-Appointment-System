using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using AutoMapper;
using Hangfire;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;
using HealthcareSystem.Domain.Enums;
// Removed Infrastructure references to keep Application project independent

namespace HealthcareSystem.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IBackgroundJobClient _jobClient;

    public AppointmentService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IBackgroundJobClient jobClient)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _jobClient = jobClient;
    }

    public async Task<AppointmentDto> BookAppointmentAsync(Guid patientId, BookAppointmentDto dto)
    {
        // Validate slot availability
        var isAvailable = await ValidateSlotAvailability(
            dto.DoctorId,
            dto.AppointmentDate,
            dto.StartTime
        );

        if (!isAvailable)
            throw new InvalidOperationException("Time slot not available");

        // Create appointment
        var appointment = new Appointment
        {
            Id = Guid.NewGuid(),
            PatientId = patientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            StartTime = dto.StartTime,
            EndTime = dto.StartTime.Add(TimeSpan.FromMinutes(30)),
            Status = AppointmentStatus.Scheduled,
            Reason = dto.Reason,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Appointments.AddAsync(appointment);
        await _unitOfWork.CommitAsync();

        // Queue notification job via INotificationService
        _jobClient.Enqueue<INotificationService>(x => x.SendAppointmentConfirmation(appointment.Id));

        // Schedule reminder for 24 hours before
        var reminderTime = appointment.AppointmentDate
            .Add(appointment.StartTime)
            .AddHours(-24);

        _jobClient.Schedule<INotificationService>(
            x => x.SendAppointmentReminder(appointment.Id),
            reminderTime
        );

        return _mapper.Map<AppointmentDto>(appointment);
    }

    public async Task<List<AppointmentDto>> GetAppointmentsAsync(Guid userId, UserRole role)
    {
        var appointments = new List<Appointment>();

        if (role == UserRole.Patient)
        {
            appointments = (await _unitOfWork.Appointments.FindAsync(a => a.PatientId == userId)).ToList();
        }
        else if (role == UserRole.Doctor)
        {
            appointments = (await _unitOfWork.Appointments.FindAsync(a => a.DoctorId == userId)).ToList();
        }

        return appointments.Select(a => _mapper.Map<AppointmentDto>(a)).ToList();
    }

    public async Task<AppointmentDto> GetAppointmentByIdAsync(Guid appointmentId)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        return _mapper.Map<AppointmentDto>(appointment);
    }

    public async Task CancelAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        appointment.Status = AppointmentStatus.Cancelled;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Appointments.UpdateAsync(appointment);
        await _unitOfWork.CommitAsync();
    }

    public async Task RescheduleAppointmentAsync(Guid appointmentId, RescheduleDto dto)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        appointment.AppointmentDate = dto.AppointmentDate;
        appointment.StartTime = dto.StartTime;
        appointment.EndTime = dto.StartTime.Add(TimeSpan.FromMinutes(30));
        appointment.UpdatedAt = DateTime.UtcNow;
        appointment.Status = AppointmentStatus.Rescheduled;
        await _unitOfWork.Appointments.UpdateAsync(appointment);
        await _unitOfWork.CommitAsync();
    }

    public async Task CompleteAppointmentAsync(Guid appointmentId)
    {
        var appointment = await _unitOfWork.Appointments.GetByIdAsync(appointmentId);
        appointment.Status = AppointmentStatus.Completed;
        appointment.UpdatedAt = DateTime.UtcNow;
        await _unitOfWork.Appointments.UpdateAsync(appointment);
        await _unitOfWork.CommitAsync();
    }

    private async Task<bool> ValidateSlotAvailability(
        Guid doctorId,
        DateTime date,
        TimeSpan startTime)
    {
        // Check if doctor is available on this day/time
        var dayOfWeek = (int)date.DayOfWeek;
        var availability = await _unitOfWork.Availabilities
            .FindAsync(a => a.DoctorId == doctorId
                && a.DayOfWeek == dayOfWeek
                && a.IsAvailable);

        if (availability == null || !availability.Any())
            return false;

        // Check for conflicts
        var conflictingAppointments = await _unitOfWork.Appointments
            .FindAsync(a => a.DoctorId == doctorId
                && a.AppointmentDate.Date == date.Date
                && a.StartTime == startTime
                && a.Status == AppointmentStatus.Scheduled);

        return !conflictingAppointments.Any();
    }
}
