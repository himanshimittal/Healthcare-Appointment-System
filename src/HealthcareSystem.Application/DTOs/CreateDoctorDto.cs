using System;

namespace HealthcareSystem.Application.DTOs;

public class CreateDoctorDto
{
    public Guid UserId { get; set; }
    public string Specialization { get; set; }
    public Guid DepartmentId { get; set; }
    public string LicenseNumber { get; set; }
    public int Experience { get; set; }
    public decimal? ConsultationFee { get; set; }
}
