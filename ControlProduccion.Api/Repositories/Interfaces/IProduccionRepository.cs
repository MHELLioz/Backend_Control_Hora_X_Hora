using ControlProduccion.Api.DTOs.Common;
using ControlProduccion.Api.DTOs.Produccion;

namespace ControlProduccion.Api.Repositories;

public interface IProduccionRepository
{
    Task<OperacionResponseDto> GuardarRegistroHoraAsync(int idUsuario, GuardarRegistroRequestDto dto);
    Task RegistrarParoYRecalcularAsync(int idRegistro, int idUsuario, RegistrarParoRequestDto dto);
    Task ActualizarEstandarLineaAsync(int idLinea, int nuevaMetaHora);
    Task AsignarLiderPrestadoAsync(AsignarPrestamoRequestDto dto);
}