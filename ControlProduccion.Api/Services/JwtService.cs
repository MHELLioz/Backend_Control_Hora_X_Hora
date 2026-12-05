using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace ControlProduccion.Api.Services;

public class JwtService
{
    public string GenerarToken(int idUsuario, string numeroEmpleado, string nombre, string rol)
    {
        var secretKey = Environment.GetEnvironmentVariable("JWT_SECRET_KEY") 
                        ?? throw new InvalidOperationException("JWT_SECRET_KEY no configurada.");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, idUsuario.ToString()),
            new Claim("id_usuario", idUsuario.ToString()),
            new Claim("numero_empleado", numeroEmpleado),
            new Claim(ClaimTypes.Name, nombre),
            new Claim(ClaimTypes.Role, rol)
        };

        var token = new JwtSecurityToken(
            issuer: Environment.GetEnvironmentVariable("JWT_ISSUER"),
            audience: Environment.GetEnvironmentVariable("JWT_AUDIENCE"),
            claims: claims,
            expires: DateTime.UtcNow.AddHours(10), // Duración suficiente para cubrir un turno completo
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}