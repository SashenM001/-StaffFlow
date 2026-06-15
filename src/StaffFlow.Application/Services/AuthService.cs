using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StaffFlow.Application.DTOs;
using StaffFlow.Application.Interfaces;
using StaffFlow.Domain.Interfaces;

namespace StaffFlow.Application.Services;

public class AuthService(IEmployeeRepository repo, IConfiguration config) : IAuthService
{
    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var employee = await repo.GetByEmailAsync(dto.Email);
        if (employee is null || !BCrypt.Net.BCrypt.Verify(dto.Password, employee.PasswordHash))
            return null;

        var token = GenerateToken(employee.Id, employee.Email, employee.Role.ToString());

        return new AuthResponseDto(token, employee.Email, employee.FullName, employee.Role, employee.Id);
    }

    private string GenerateToken(int employeeId, string email, string role)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, employeeId.ToString()),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
