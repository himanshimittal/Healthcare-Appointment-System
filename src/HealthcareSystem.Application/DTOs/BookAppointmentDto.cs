using System;

namespace HealthcareSystem.Application.DTOs;

public class BookAppointmentDto
{
    public Guid DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
    public string? Reason { get; set; }
}
