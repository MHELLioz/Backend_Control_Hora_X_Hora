namespace ControlProduccion.Api.DTOs;

public class DashboardRespuestaDto
{
    public List<CeldaHoraDto> DetalleCeldas { get; set; } = new();
    public List<LineaHoraResumenDto> ResumenLinea { get; set; } = new();
}

public class CeldaHoraDto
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

public class LineaHoraResumenDto
{
    public string BloqueHorario { get; set; } = string.Empty;
    public int TotalEsperadoLinea { get; set; }
    public int TotalMinutosParoLinea { get; set; }
    public decimal TotalMetaAjustadaLinea { get; set; }
    public int TotalRealLinea { get; set; }
    public int TotalCalidadLinea { get; set; }
    public int AcumuladoBuenasLinea { get; set; }
    public decimal PorcentajeEficienciaLinea { get; set; }
    public bool SeguridadLineaOk { get; set; }
    public bool CalidadLineaOk { get; set; }
}