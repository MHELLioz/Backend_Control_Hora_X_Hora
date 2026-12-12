namespace ControlProduccion.Api.DTOs.Dashboard;

public class DetalleCeldaDto
{
    public int IdRegistro { get; set; }
    public int IdCelda { get; set; }
    public string NombreCelda { get; set; } = string.Empty;
    public string BloqueHorario { get; set; } = string.Empty;
    public int CantidadEsperada { get; set; }
    public int MinutosTiempoMuerto { get; set; }
    public decimal MetaAjustada { get; set; }
    public int CantidadReal { get; set; }
    public int PiezasCalidad { get; set; }
    public int AcumuladoBuenas { get; set; }
    public int AcumuladoCalidad { get; set; }
    public decimal PorcentajeEficiencia { get; set; }
    public bool SeguridadOk { get; set; }
    public bool CalidadOk { get; set; }
    public string? ObservacionesSq { get; set; }
    public string RegistradoPor { get; set; } = string.Empty;
}