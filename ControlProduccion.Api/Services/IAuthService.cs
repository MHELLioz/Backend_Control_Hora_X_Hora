using ControlProduccion.Api.DTOs.Auth;

namespace ControlProduccion.Api.Services;

public interface IAuthService
{
    Task<LoginResponseDto?> AutenticarAsync(LoginRequestDto request);
}