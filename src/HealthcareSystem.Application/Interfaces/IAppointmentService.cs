using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using HealthcareSystem.Domain.Enums;
using HealthcareSystem.Application.DTOs;

namespace HealthcareSystem.Application.Interfaces;

public interface IAppointmentService
{
    Task<AppointmentDto> BookAppointmentAsync(Guid patientId, BookAppointmentDto dto);
    Task<List<AppointmentDto>> GetAppointmentsAsync(Guid userId, UserRole role);
    Task<AppointmentDto> GetAppointmentByIdAsync(Guid appointmentId);
    Task CancelAppointmentAsync(Guid appointmentId);
    Task RescheduleAppointmentAsync(Guid appointmentId, RescheduleDto dto);
    Task CompleteAppointmentAsync(Guid appointmentId);
}
