using ControlProduccion.Api.DTOs;

namespace ControlProduccion.Api.Repositories.Interfaces;

public interface IAuthRepository
{
    Task<UsuarioInfoDto?> ObtenerUsuarioPorEmpleadoAsync(string numeroEmpleado);
}