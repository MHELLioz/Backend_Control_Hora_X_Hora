namespace ControlProduccion.Api.DTOs.Dashboard;

public class ResumenLineaDto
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