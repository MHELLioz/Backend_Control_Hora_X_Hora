using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ControlProduccion.Api.DTOs.Auth;
using ControlProduccion.Api.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ControlProduccion.Api.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepository _authRepository;
    private readonly PasswordHasher<object> _passwordHasher;

    public AuthService(IAuthRepository authRepository)
    {
        _authRepository = authRepository;
        _passwordHasher = new PasswordHasher<object>();
    }

    public async Task<LoginResponseDto?> AutenticarAsync(LoginRequestDto request)
    {
        var numeroEmpleado = request.NumeroEmpleado.Trim();
        var usuario = await _authRepository.ObtenerPorNumeroEmpleadoAsync(numeroEmpleado);

        if (usuario == null || !usuario.Activo)
            return null;

        var verificacion = _passwordHasher.VerifyHashedPassword(new object(), usuario.PasswordHash, request.Password);
        if (verificacion == PasswordVerificationResult.Failed)
            return null;

        var expiraEn = DateTime.UtcNow.AddHours(8);
        var token = GenerarJwt(usuario, expiraEn);

        return new LoginResponseDto
        {
            Token = token,
            ExpiraEn = expiraEn,
            Usuario = new UsuarioInfoDto
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                NumeroEmpleado = usuario.NumeroEmpleado,
                Rol = usuario.NombreRol
            }
        };
    }

    private static string GenerarJwt(UsuarioAuthData usuario, DateTime expiraEn)
    {
        var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY")
            ?? throw new InvalidOperationException("JWT_SECRET_KEY no configurada.");
        var issuer = Environment.GetEnvironmentVariable("JWT_ISSUER") ?? "ControlProduccionApi";
        var audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? "ControlProduccionFrontend";

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Name, usuario.Nombre),
            new Claim("numero_empleado", usuario.NumeroEmpleado),
            new Claim(ClaimTypes.Role, usuario.NombreRol)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiraEn,
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}