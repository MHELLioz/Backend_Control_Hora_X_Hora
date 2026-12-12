using ControlProduccion.Api.DTOs.Dashboard;

namespace ControlProduccion.Api.Repositories;

public interface IDashboardRepository
{
    Task<DashboardResponseDto> ObtenerDashboardAsync(int idLinea, DateTime fecha, string turno);
    Task<List<LineaDto>> ObtenerLineasConCeldasAsync();
}