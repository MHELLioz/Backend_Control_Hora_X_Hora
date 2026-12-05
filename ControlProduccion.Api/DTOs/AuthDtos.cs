namespace ControlProduccion.Api.DTOs;

public class LoginRequestDto
{
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UsuarioInfoDto
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;
    public UsuarioRespuestaDto Usuario { get; set; } = new();
}

public class UsuarioRespuestaDto
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}