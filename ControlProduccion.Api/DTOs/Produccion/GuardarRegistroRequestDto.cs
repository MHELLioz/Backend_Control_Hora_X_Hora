using System.ComponentModel.DataAnnotations;

namespace ControlProduccion.Api.DTOs.Produccion;

public class GuardarRegistroRequestDto
{
    [Required]
    public int IdCelda { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Required]
    public string Turno { get; set; } = string.Empty;

    [Required]
    public string BloqueHorario { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int CantidadReal { get; set; }

    [Range(0, 100000)]
    public int PiezasCalidad { get; set; }

    [Range(0, 60)]
    public int MinutosTiempoMuerto { get; set; }

    public bool SeguridadOk { get; set; } = true;
    public bool CalidadOk { get; set; } = true;
    public string? ObservacionesSq { get; set; }
}