using StaffFlow.Application.DTOs;

namespace StaffFlow.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}
