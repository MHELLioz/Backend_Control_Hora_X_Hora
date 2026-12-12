using System.Security.Claims;
using ControlProduccion.Api.DTOs.Common;
using ControlProduccion.Api.DTOs.Produccion;
using ControlProduccion.Api.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ControlProduccion.Api.Controllers;

[ApiController]
[Route("api")]
[Authorize]
public class ProduccionController : ControllerBase
{
    private readonly IProduccionRepository _produccionRepo;

    public ProduccionController(IProduccionRepository produccionRepo)
    {
        _produccionRepo = produccionRepo;
    }

    private int ObtenerIdUsuarioAutenticado()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(claim, out var id) ? id : 0;
    }

    [HttpPost("registros")]
    [Authorize(Roles = "Operador,Lider")]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OperacionResponseDto>> GuardarRegistro([FromBody] GuardarRegistroRequestDto dto)
    {
        int idUsuario = ObtenerIdUsuarioAutenticado();
        var resultado = await _produccionRepo.GuardarRegistroHoraAsync(idUsuario, dto);

        if (!resultado.Exito)
        {
            if (resultado.Mensaje.Contains("Solo una Líder") || resultado.Mensaje.Contains("asignación titular"))
                return StatusCode(StatusCodes.Status403Forbidden, resultado);

            return BadRequest(resultado);
        }

        return Ok(resultado);
    }

    [HttpPost("registros/{id:int}/paros")]
    [Authorize(Roles = "Lider")]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<OperacionResponseDto>> RegistrarParo(int id, [FromBody] RegistrarParoRequestDto dto)
    {
        try
        {
            int idUsuario = ObtenerIdUsuarioAutenticado();
            await _produccionRepo.RegistrarParoYRecalcularAsync(id, idUsuario, dto);

            return Ok(new OperacionResponseDto
            {
                Exito = true,
                Mensaje = "Tiempo muerto registrado y eficiencia recalculada."
            });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return BadRequest(new OperacionResponseDto
            {
                Exito = false,
                Mensaje = ex.Message
            });
        }
    }

    [HttpPut("lineas/{id:int}/estandar")]
    [Authorize(Roles = "Supervisor,Gerente")]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<OperacionResponseDto>> ActualizarEstandar(int id, [FromBody] ActualizarEstandarRequestDto dto)
    {
        await _produccionRepo.ActualizarEstandarLineaAsync(id, dto.NuevaMetaHora);

        return Ok(new OperacionResponseDto
        {
            Exito = true,
            Mensaje = "Meta estándar actualizada para registros futuros."
        });
    }

    [HttpPost("asignaciones/prestamo")]
    [Authorize(Roles = "Supervisor,Gerente")]
    [ProducesResponseType(typeof(OperacionResponseDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<OperacionResponseDto>> AsignarPrestamo([FromBody] AsignarPrestamoRequestDto dto)
    {
        await _produccionRepo.AsignarLiderPrestadoAsync(dto);

        return Ok(new OperacionResponseDto
        {
            Exito = true,
            Mensaje = "Líder asignado temporalmente a la línea."
        });
    }
}