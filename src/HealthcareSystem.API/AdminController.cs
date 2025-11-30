using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;
using HealthcareSystem.Infrastructure.Repositories;

namespace HealthcareSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IDoctorService _doctorService;
    private readonly IUnitOfWork _unitOfWork;

    public AdminController(IDoctorService doctorService, IUnitOfWork unitOfWork)
    {
        _doctorService = doctorService;
        _unitOfWork = unitOfWork;
    }

    [HttpPost("departments")]
    public async Task<IActionResult> CreateDepartment([FromBody] Department dto)
    {
        await _unitOfWork.Departments.AddAsync(dto);
        await _unitOfWork.CommitAsync();
        return CreatedAtAction(nameof(GetDepartment), new { id = dto.Id }, dto);
    }

    [HttpGet("departments/{id}")]
    public async Task<IActionResult> GetDepartment(Guid id)
    {
        var dept = await _unitOfWork.Departments.GetByIdAsync(id);
        return Ok(dept);
    }

    [HttpPost("doctors")]
    public async Task<IActionResult> CreateDoctor([FromBody] CreateDoctorDto dto)
    {
        var doctor = await _doctorService.CreateDoctorAsync(dto);
        return CreatedAtAction(nameof(CreateDoctor), new { id = doctor.Id }, doctor);
    }

    [HttpPost("doctors/{id}/availability")]
    public async Task<IActionResult> AddAvailability(Guid id, [FromBody] Availability availability)
    {
        availability.DoctorId = id;
        await _unitOfWork.Availabilities.AddAsync(availability);
        await _unitOfWork.CommitAsync();
        return CreatedAtAction(nameof(AddAvailability), new { id = availability.Id }, availability);
    }
}
