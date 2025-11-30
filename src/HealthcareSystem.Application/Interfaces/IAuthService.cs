using System;
using System.Threading.Tasks;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;

namespace HealthcareSystem.Application.Interfaces;

public interface IAuthService
{
	Task<object> RegisterAsync(RegisterDto dto);
	Task<object> LoginAsync(LoginDto dto);
	Task<User> GetUserByIdAsync(Guid id);
}

