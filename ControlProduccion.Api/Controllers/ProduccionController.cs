using ControlProduccion.Api.DTOs;
using ControlProduccion.Api.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ProduccionController : ControllerBase
{
    private readonly IProduccionRepository _produccionRepository;

    public ProduccionController(IProduccionRepository produccionRepository)
    {
        _produccionRepository = produccionRepository;
    }

    private int ObtenerIdUsuarioAutenticado()
    {
        var claim = User.FindFirst("id_usuario")?.Value;
        return int.TryParse(claim, out var id) ? id : 0;
    }

    [HttpPost("registros")]
    [Authorize(Roles = "Operador,Lider,Supervisor,Admin")]
    public async Task<IActionResult> GuardarRegistro([FromBody] GuardarRegistroDto dto)
    {
        try
        {
            var idUsuario = ObtenerIdUsuarioAutenticado();
            await _produccionRepository.GuardarRegistroHoraAsync(idUsuario, dto);
            return Ok(new { mensaje = "Registro horario guardado y eficiencia calculada correctamente." });
        }
        catch (SqlException ex)
        {
            return ManejarErrorSql(ex);
        }
    }

    [HttpPost("registros/{id:int}/paros")]
    [Authorize(Roles = "Operador,Lider,Supervisor,Admin")]
    public async Task<IActionResult> RegistrarParo(int id, [FromBody] RegistrarParoDto dto)
    {
        try
        {
            var idUsuario = ObtenerIdUsuarioAutenticado();
            await _produccionRepository.RegistrarParoYRecalcularAsync(id, idUsuario, dto);
            return Ok(new { mensaje = "Tiempo muerto registrado y eficiencia recalculada." });
        }
        catch (SqlException ex)
        {
            return ManejarErrorSql(ex);
        }
    }

    [HttpPut("lineas/{id:int}/estandar")]
    [Authorize(Roles = "Supervisor,Gerente,Admin")]
    public async Task<IActionResult> ActualizarEstandar(int id, [FromBody] ActualizarEstandarDto dto)
    {
        try
        {
            var idUsuario = ObtenerIdUsuarioAutenticado();
            await _produccionRepository.ActualizarEstandarLineaAsync(id, idUsuario, dto.NuevaMetaHora);
            return Ok(new { mensaje = $"Estándar de producción actualizado a {dto.NuevaMetaHora} piezas/hora." });
        }
        catch (SqlException ex)
        {
            return ManejarErrorSql(ex);
        }
    }

    [HttpPost("asignaciones/prestamo")]
    [Authorize(Roles = "Supervisor,Gerente,Admin")]
    public async Task<IActionResult> AsignarPrestamo([FromBody] AsignarPrestamoDto dto)
    {
        try
        {
            await _produccionRepository.AsignarLiderPrestadoAsync(dto);
            return Ok(new { mensaje = "Asignación temporal registrada exitosamente." });
        }
        catch (SqlException ex)
        {
            return ManejarErrorSql(ex);
        }
    }

    private IActionResult ManejarErrorSql(SqlException ex)
    {
        return ex.Number switch
        {
            50001 or 50002 => StatusCode(StatusCodes.Status403Forbidden, new { mensaje = ex.Message }),
            50003 => BadRequest(new { mensaje = ex.Message }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { mensaje = "Error en base de datos.", detalle = ex.Message })
        };
    }
}