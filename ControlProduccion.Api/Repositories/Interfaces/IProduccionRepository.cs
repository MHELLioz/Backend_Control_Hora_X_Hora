using ControlProduccion.Api.DTOs;

namespace ControlProduccion.Api.Repositories.Interfaces;

public interface IProduccionRepository
{
    Task GuardarRegistroHoraAsync(int idUsuario, GuardarRegistroDto dto);
    Task RegistrarParoYRecalcularAsync(int idRegistro, int idUsuario, RegistrarParoDto dto);
    Task ActualizarEstandarLineaAsync(int idLinea, int idUsuario, int nuevaMetaHora);
    Task AsignarLiderPrestadoAsync(AsignarPrestamoDto dto);
}