// DoctorsController
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Application.DTOs;

namespace HealthcareSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    public async Task<IActionResult> GetDoctors(
        [FromQuery] string? department,
        [FromQuery] string? specialization)
    {
        var doctors = await _doctorService.GetDoctorsAsync(department, specialization);
        return Ok(doctors);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetDoctor(Guid id)
    {
        var doctor = await _doctorService.GetDoctorByIdAsync(id);
        return Ok(doctor);
    }

    [HttpGet("{id}/availability")]
    public async Task<IActionResult> GetAvailability(
        Guid id,
        [FromQuery] DateTime date)
    {
        var slots = await _doctorService.GetAvailableSlots(id, date);
        return Ok(slots);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorDto dto)
    {
        var doctor = await _doctorService.CreateDoctorAsync(dto);
        return CreatedAtAction(nameof(GetDoctor), new { id = doctor.Id }, doctor);
    }
}