using System.ComponentModel.DataAnnotations;

namespace ControlProduccion.Api.DTOs.Produccion;

public class RegistrarParoRequestDto
{
    [Required]
    public string Motivo { get; set; } = string.Empty;

    [Range(1, 60)]
    public int Minutos { get; set; }
}