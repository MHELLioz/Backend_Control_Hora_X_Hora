using System.Data;
using ControlProduccion.Api.DTOs;
using ControlProduccion.Api.Repositories.Interfaces;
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

    public async Task<DashboardRespuestaDto> ObtenerTablaDashboardAsync(int idLinea, DateOnly fecha, string turno)
    {
        var respuesta = new DashboardRespuestaDto();

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_ObtenerTablaDashboard", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@id_linea", idLinea);
        command.Parameters.AddWithValue("@fecha", fecha.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@turno", turno);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        // 1. Leer ResultSet 1: Detalle por celda
        while (await reader.ReadAsync())
        {
            respuesta.DetalleCeldas.Add(new CeldaHoraDto
            {
                IdRegistro = reader.GetInt32("id_registro"),
                IdCelda = reader.GetInt32("id_celda"),
                NombreCelda = reader.GetString("nombre_celda"),
                BloqueHorario = reader.GetString("bloque_horario"),
                CantidadEsperada = reader.GetInt32("cantidad_esperada"),
                MinutosTiempoMuerto = reader.GetInt32("minutos_tiempo_muerto"),
                MetaAjustada = reader.GetDecimal("meta_ajustada"),
                CantidadReal = reader.GetInt32("cantidad_real"),
                PiezasCalidad = reader.GetInt32("piezas_calidad"),
                AcumuladoBuenas = reader.GetInt32("acumulado_buenas"),
                AcumuladoCalidad = reader.GetInt32("acumulado_calidad"),
                PorcentajeEficiencia = reader.GetDecimal("porcentaje_eficiencia"),
                SeguridadOk = reader.GetBoolean("seguridad_ok"),
                CalidadOk = reader.GetBoolean("calidad_ok"),
                ObservacionesSq = reader.IsDBNull("observaciones_sq") ? null : reader.GetString("observaciones_sq"),
                RegistradoPor = reader.GetString("registrado_por")
            });
        }

        // 2. Avanzar al ResultSet 2: Consolidado de la Línea por hora
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                respuesta.ResumenLinea.Add(new LineaHoraResumenDto
                {
                    BloqueHorario = reader.GetString("bloque_horario"),
                    TotalEsperadoLinea = reader.GetInt32("total_esperado_linea"),
                    TotalMinutosParoLinea = reader.GetInt32("total_minutos_paro_linea"),
                    TotalMetaAjustadaLinea = reader.GetDecimal("total_meta_ajustada_linea"),
                    TotalRealLinea = reader.GetInt32("total_real_linea"),
                    TotalCalidadLinea = reader.GetInt32("total_calidad_linea"),
                    AcumuladoBuenasLinea = reader.GetInt32("acumulado_buenas_linea"),
                    PorcentajeEficienciaLinea = reader.GetDecimal("porcentaje_eficiencia_linea"),
                    SeguridadLineaOk = reader.GetInt32("seguridad_linea_ok") == 1,
                    CalidadLineaOk = reader.GetInt32("calidad_linea_ok") == 1
                });
            }
        }

        return respuesta;
    }
}