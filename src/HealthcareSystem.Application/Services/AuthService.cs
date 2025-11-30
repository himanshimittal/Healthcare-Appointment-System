using System;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using HealthcareSystem.Domain.Enums;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Microsoft.IdentityModel.Tokens;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Application.DTOs;
using HealthcareSystem.Domain.Entities;

namespace HealthcareSystem.Application.Services;

public class AuthService : IAuthService
{
	private readonly IUnitOfWork _unitOfWork;
	private readonly IConfiguration _configuration;

	public AuthService(IUnitOfWork unitOfWork, IConfiguration configuration)
	{
		_unitOfWork = unitOfWork;
		_configuration = configuration;
	}

	public async Task<object> RegisterAsync(RegisterDto dto)
	{
		var user = new User
		{
			Id = Guid.NewGuid(),
			Email = dto.Email,
			PasswordHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password)),
			FirstName = dto.FirstName,
			LastName = dto.LastName,
			Phone = dto.Phone,
			CreatedAt = DateTime.UtcNow,
			UpdatedAt = DateTime.UtcNow,
			Role = UserRole.Patient
		};

		await _unitOfWork.Users.AddAsync(user);
		await _unitOfWork.CommitAsync();

		return new { success = true, id = user.Id };
	}

	public async Task<object> LoginAsync(LoginDto dto)
	{
		var users = await _unitOfWork.Users.FindAsync(u => u.Email == dto.Email);
		var user = users.FirstOrDefault();
		if (user == null)
			return new { success = false, error = "Invalid credentials" };

		// Simple comparison for demo; replace with secure compare in production
		var pwHash = Convert.ToBase64String(Encoding.UTF8.GetBytes(dto.Password));
		if (pwHash != user.PasswordHash)
			return new { success = false, error = "Invalid credentials" };

		var tokenHandler = new JwtSecurityTokenHandler();
		var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);
		var tokenDescriptor = new SecurityTokenDescriptor
		{
			Subject = new ClaimsIdentity(new[] {
				new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
				new Claim(ClaimTypes.Email, user.Email),
				new Claim(ClaimTypes.Role, user.Role.ToString())
			}),
			Expires = DateTime.UtcNow.AddHours(2),
			SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
			Issuer = _configuration["Jwt:Issuer"],
			Audience = _configuration["Jwt:Audience"]
		};

		var token = tokenHandler.CreateToken(tokenDescriptor);
		var jwt = tokenHandler.WriteToken(token);

		return new { token = jwt };
	}

	public async Task<User> GetUserByIdAsync(Guid id)
	{
		return await _unitOfWork.Users.GetByIdAsync(id);
	}
}

