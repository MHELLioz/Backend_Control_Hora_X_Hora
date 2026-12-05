using ControlProduccion.Api.DTOs;
using ControlProduccion.Api.Repositories.Interfaces;
using ControlProduccion.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthRepository _authRepository;
    private readonly JwtService _jwtService;

    public AuthController(IAuthRepository authRepository, JwtService jwtService)
    {
        _authRepository = authRepository;
        _jwtService = jwtService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var usuario = await _authRepository.ObtenerUsuarioPorEmpleadoAsync(request.NumeroEmpleado);
        if (usuario == null)
            return Unauthorized(new { mensaje = "Número de empleado o contraseña incorrectos." });

        var hasher = new PasswordHasher<object>();
        var resultado = hasher.VerifyHashedPassword(new object(), usuario.PasswordHash, request.Password);

        if (resultado == PasswordVerificationResult.Failed)
            return Unauthorized(new { mensaje = "Número de empleado o contraseña incorrectos." });

        var token = _jwtService.GenerarToken(
            usuario.IdUsuario,
            usuario.NumeroEmpleado,
            usuario.Nombre,
            usuario.Rol
        );

        return Ok(new LoginResponseDto
        {
            Token = token,
            Usuario = new UsuarioRespuestaDto
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                NumeroEmpleado = usuario.NumeroEmpleado,
                Rol = usuario.Rol
            }
        });
    }
}