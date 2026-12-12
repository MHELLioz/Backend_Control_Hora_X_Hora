namespace ControlProduccion.Api.Repositories;

public interface IAuthRepository
{
    Task<UsuarioAuthData?> ObtenerPorNumeroEmpleadoAsync(string numeroEmpleado);
}