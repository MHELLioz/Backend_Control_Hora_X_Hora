namespace ControlProduccion.Api.DTOs.Auth;

public class UsuarioInfoDto
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
}