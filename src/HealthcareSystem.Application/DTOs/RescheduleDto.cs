using System;

namespace HealthcareSystem.Application.DTOs;

public class RescheduleDto
{
    public DateTime AppointmentDate { get; set; }
    public TimeSpan StartTime { get; set; }
}
