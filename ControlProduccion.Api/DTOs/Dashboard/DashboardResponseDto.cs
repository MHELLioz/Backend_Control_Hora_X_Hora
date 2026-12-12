namespace ControlProduccion.Api.DTOs.Dashboard;

public class DashboardResponseDto
{
    public List<DetalleCeldaDto> DetalleCeldas { get; set; } = new();
    public List<ResumenLineaDto> ResumenLinea { get; set; } = new();
}