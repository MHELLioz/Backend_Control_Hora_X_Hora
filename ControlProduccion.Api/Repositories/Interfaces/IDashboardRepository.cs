using ControlProduccion.Api.DTOs;

namespace ControlProduccion.Api.Repositories.Interfaces;

public interface IDashboardRepository
{
    Task<DashboardRespuestaDto> ObtenerTablaDashboardAsync(int idLinea, DateOnly fecha, string turno);
}