namespace ControlProduccion.Api.DTOs;

public class GuardarRegistroDto
{
    public int IdCelda { get; set; }
    public DateOnly Fecha { get; set; }
    public string Turno { get; set; } = string.Empty;
    public string BloqueHorario { get; set; } = string.Empty;
    public int CantidadReal { get; set; }
    public int PiezasCalidad { get; set; } = 0;
    public int MinutosTiempoMuerto { get; set; } = 0;
    public bool SeguridadOk { get; set; } = true;
    public bool CalidadOk { get; set; } = true;
    public string? ObservacionesSq { get; set; }
}

public class RegistrarParoDto
{
    public string Motivo { get; set; } = string.Empty;
    public int Minutos { get; set; }
}

public class ActualizarEstandarDto
{
    public int NuevaMetaHora { get; set; }
}

public class AsignarPrestamoDto
{
    public int IdUsuario { get; set; }
    public int IdLinea { get; set; }
    public DateTime FechaFin { get; set; }
}