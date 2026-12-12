namespace ControlProduccion.Api.Repositories;

public class UsuarioAuthData
{
    public int IdUsuario { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string NumeroEmpleado { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool Activo { get; set; }
    public string NombreRol { get; set; } = string.Empty;
}