using ControlProduccion.Api.DTOs.Common;
using ControlProduccion.Api.DTOs.Dashboard;
using ControlProduccion.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IDashboardRepository _dashboardRepo;

    public DashboardController(IDashboardRepository dashboardRepo)
    {
        _dashboardRepo = dashboardRepo;
    }

    [HttpGet]
    [ProducesResponseType(typeof(DashboardResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DashboardResponseDto>> GetDashboard(
        [FromQuery(Name = "id_linea")] int idLinea,
        [FromQuery] DateTime fecha,
        [FromQuery] string turno)
    {
        if (idLinea <= 0 || string.IsNullOrWhiteSpace(turno))
        {
            return BadRequest(new OperacionResponseDto
            {
                Exito = false,
                Mensaje = "Los parámetros id_linea, fecha y turno son obligatorios."
            });
        }

        var data = await _dashboardRepo.ObtenerDashboardAsync(idLinea, fecha, turno);
        return Ok(data);
    }

    [HttpGet("/api/lineas")]
    [ProducesResponseType(typeof(List<LineaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<LineaDto>>> GetLineas()
    {
        var lineas = await _dashboardRepo.ObtenerLineasConCeldasAsync();
        return Ok(lineas);
    }
}