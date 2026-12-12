namespace ControlProduccion.Api.DTOs.Common;

public class OperacionResponseDto
{
    public bool Exito { get; set; }
    public string Mensaje { get; set; } = string.Empty;
    public int? IdGenerado { get; set; }
}