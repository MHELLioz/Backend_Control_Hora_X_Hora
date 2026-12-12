namespace ControlProduccion.Api.DTOs.Dashboard;

public class LineaDto
{
    public int IdLinea { get; set; }
    public string NombreLinea { get; set; } = string.Empty;
    public int MetaEstandarHora { get; set; }
    public List<CeldaDto> Celdas { get; set; } = new();
}