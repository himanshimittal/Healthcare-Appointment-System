using System;
using System.Security.Claims;
using HealthcareSystem.Domain.Enums;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Infrastructure.Repositories;
using HealthcareSystem.Application.DTOs;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
 
 namespace HealthcareSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly IAppointmentService _appointmentService;
    private readonly IUnitOfWork _unitOfWork;

    public AppointmentsController(IAppointmentService appointmentService, IUnitOfWork unitOfWork)
    {
        _appointmentService = appointmentService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAppointments()
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();
        Guid idToUse = userId;
        if (role == UserRole.Patient)
        {
            var patients = (await _unitOfWork.Patients.FindAsync(p => p.UserId == userId));
            var patient = patients.FirstOrDefault();
            if (patient != null) idToUse = patient.Id;
        }
        else if (role == UserRole.Doctor)
        {
            var doctors = (await _unitOfWork.Doctors.FindAsync(d => d.UserId == userId));
            var doctor = doctors.FirstOrDefault();
            if (doctor != null) idToUse = doctor.Id;
        }

        var appointments = await _appointmentService.GetAppointmentsAsync(idToUse, role);
        return Ok(appointments);
    }

    [HttpPost]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> BookAppointment([FromBody] BookAppointmentDto dto)
    {
        var userId = GetCurrentUserId();
        var patient = (await _unitOfWork.Patients.FindAsync(p => p.UserId == userId)).FirstOrDefault();
        if (patient == null) return BadRequest("Patient not found");
        var patientId = patient.Id;
        var appointment = await _appointmentService.BookAppointmentAsync(patientId, dto);
        return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelAppointment(Guid id)
    {
        await _appointmentService.CancelAppointmentAsync(id);
        return NoContent();
    }

    [HttpPut("{id}/reschedule")]
    public async Task<IActionResult> RescheduleAppointment(
        Guid id,
        [FromBody] RescheduleDto dto)
    {
        await _appointmentService.RescheduleAppointmentAsync(id, dto);
        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetAppointment(Guid id)
    {
        var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
        return Ok(appointment);
    }

    private Guid GetCurrentUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.Parse(claim);
    }

    private UserRole GetCurrentUserRole()
    {
        var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value;
        return Enum.TryParse<UserRole>(roleClaim, out var role) ? role : UserRole.Patient;
    }
}