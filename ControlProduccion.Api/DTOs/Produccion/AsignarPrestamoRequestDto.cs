using System.ComponentModel.DataAnnotations;

namespace ControlProduccion.Api.DTOs.Produccion;

public class AsignarPrestamoRequestDto
{
    [Required]
    public int IdUsuario { get; set; }

    [Required]
    public int IdLinea { get; set; }

    [Required]
    public DateTime FechaFin { get; set; }
}