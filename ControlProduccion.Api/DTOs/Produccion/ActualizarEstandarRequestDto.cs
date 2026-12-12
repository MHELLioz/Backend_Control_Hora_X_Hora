using System.ComponentModel.DataAnnotations;

namespace ControlProduccion.Api.DTOs.Produccion;

public class ActualizarEstandarRequestDto
{
    [Range(1, 100000)]
    public int NuevaMetaHora { get; set; }
}