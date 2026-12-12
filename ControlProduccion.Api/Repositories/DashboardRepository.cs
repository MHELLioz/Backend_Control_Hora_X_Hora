using System.Data;
using ControlProduccion.Api.DTOs.Dashboard;
using Microsoft.Data.SqlClient;


namespace ControlProduccion.Api.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly string _connectionString;

    public DashboardRepository()
    {
        _connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
            ?? throw new InvalidOperationException("DB_CONNECTION_STRING no configurada.");
    }

    public async Task<DashboardResponseDto> ObtenerDashboardAsync(int idLinea, DateTime fecha, string turno)
    {
        var respuesta = new DashboardResponseDto();

        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_ObtenerTablaDashboard", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_linea", idLinea);
        cmd.Parameters.AddWithValue("@fecha", fecha.Date);
        cmd.Parameters.AddWithValue("@turno", turno);

        using var reader = await cmd.ExecuteReaderAsync();

        // ResultSet 1: Detalle por celda y hora
        while (await reader.ReadAsync())
        {
            respuesta.DetalleCeldas.Add(new DetalleCeldaDto
            {
                IdRegistro = reader.GetInt32(reader.GetOrdinal("id_registro")),
                IdCelda = reader.GetInt32(reader.GetOrdinal("id_celda")),
                NombreCelda = reader.GetString(reader.GetOrdinal("nombre_celda")),
                BloqueHorario = reader.GetString(reader.GetOrdinal("bloque_horario")),
                CantidadEsperada = reader.GetInt32(reader.GetOrdinal("cantidad_esperada")),
                MinutosTiempoMuerto = reader.GetInt32(reader.GetOrdinal("minutos_tiempo_muerto")),
                MetaAjustada = reader.GetDecimal(reader.GetOrdinal("meta_ajustada")),
                CantidadReal = reader.GetInt32(reader.GetOrdinal("cantidad_real")),
                PiezasCalidad = reader.GetInt32(reader.GetOrdinal("piezas_calidad")),
                AcumuladoBuenas = reader.GetInt32(reader.GetOrdinal("acumulado_buenas")),
                AcumuladoCalidad = reader.GetInt32(reader.GetOrdinal("acumulado_calidad")),
                PorcentajeEficiencia = reader.GetDecimal(reader.GetOrdinal("porcentaje_eficiencia")),
                SeguridadOk = reader.GetBoolean(reader.GetOrdinal("seguridad_ok")),
                CalidadOk = reader.GetBoolean(reader.GetOrdinal("calidad_ok")),
                ObservacionesSq = reader.IsDBNull(reader.GetOrdinal("observaciones_sq"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("observaciones_sq")),
                RegistradoPor = reader.GetString(reader.GetOrdinal("registrado_por"))
            });
        }

        // ResultSet 2: Resumen consolidado por línea
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                respuesta.ResumenLinea.Add(new ResumenLineaDto
                {
                    BloqueHorario = reader.GetString(reader.GetOrdinal("bloque_horario")),
                    TotalEsperadoLinea = reader.GetInt32(reader.GetOrdinal("total_esperado_linea")),
                    TotalMinutosParoLinea = reader.GetInt32(reader.GetOrdinal("total_minutos_paro_linea")),
                    TotalMetaAjustadaLinea = reader.GetDecimal(reader.GetOrdinal("total_meta_ajustada_linea")),
                    TotalRealLinea = reader.GetInt32(reader.GetOrdinal("total_real_linea")),
                    TotalCalidadLinea = reader.GetInt32(reader.GetOrdinal("total_calidad_linea")),
                    AcumuladoBuenasLinea = reader.GetInt32(reader.GetOrdinal("acumulado_buenas_linea")),
                    PorcentajeEficienciaLinea = reader.GetDecimal(reader.GetOrdinal("porcentaje_eficiencia_linea")),
                    SeguridadLineaOk = reader.GetInt32(reader.GetOrdinal("seguridad_linea_ok")) == 1,
                    CalidadLineaOk = reader.GetInt32(reader.GetOrdinal("calidad_linea_ok")) == 1
                });
            }
        }

        return respuesta;
    }

    

    public async Task<List<LineaDto>> ObtenerLineasConCeldasAsync()
    {
    var lineasDict = new Dictionary<int, LineaDto>();

    using var conn = new SqlConnection(_connectionString);
    await conn.OpenAsync();

    using var cmd = new SqlCommand("sp_SeguridadYCatalogos", conn);
    cmd.CommandType = CommandType.StoredProcedure;
    cmd.Parameters.AddWithValue("@method", "GetLineasConCeldas");

    using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        if (reader["code"].ToString() != "1")
            break;

        int idLinea = Convert.ToInt32(reader["IdLinea"]);

        if (!lineasDict.TryGetValue(idLinea, out var linea))
        {
            linea = new LineaDto
            {
                IdLinea = idLinea,
                NombreLinea = reader["NombreLinea"].ToString() ?? string.Empty,
                MetaEstandarHora = Convert.ToInt32(reader["MetaEstandarHora"])
            };
            lineasDict.Add(idLinea, linea);
        }

        if (reader["IdCelda"] != DBNull.Value)
        {
            linea.Celdas.Add(new CeldaDto
            {
                IdCelda = Convert.ToInt32(reader["IdCelda"]),
                NombreCelda = reader["NombreCelda"].ToString() ?? string.Empty
            });
        }
    }

    return lineasDict.Values.ToList();
    }
}