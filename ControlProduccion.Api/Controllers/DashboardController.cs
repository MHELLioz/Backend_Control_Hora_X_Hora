using ControlProduccion.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardRepository _dashboardRepository;

    public DashboardController(IDashboardRepository dashboardRepository)
    {
        _dashboardRepository = dashboardRepository;
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerDashboard(
        [FromQuery(Name = "id_linea")] int idLinea,
        [FromQuery] DateOnly fecha,
        [FromQuery] string turno)
    {
        if (idLinea <= 0 || string.IsNullOrWhiteSpace(turno))
            return BadRequest(new { mensaje = "Los parámetros id_linea, fecha y turno son obligatorios." });

        var resultado = await _dashboardRepository.ObtenerTablaDashboardAsync(idLinea, fecha, turno);
        return Ok(resultado);
    }
}