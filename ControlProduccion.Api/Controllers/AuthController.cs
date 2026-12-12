using ControlProduccion.Api.DTOs.Auth;
using ControlProduccion.Api.DTOs.Common;
using ControlProduccion.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto request)
    {
        var resultado = await _authService.AutenticarAsync(request);

        if (resultado == null)
        {
            return Unauthorized(new OperacionResponseDto
            {
                Exito = false,
                Mensaje = "Número de empleado o contraseña incorrectos."
            });
        }

        return Ok(resultado);
    }
}