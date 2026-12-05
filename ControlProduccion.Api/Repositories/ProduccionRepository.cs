using System.Data;
using ControlProduccion.Api.DTOs;
using ControlProduccion.Api.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace ControlProduccion.Api.Repositories;

public class ProduccionRepository : IProduccionRepository
{
    private readonly string _connectionString;

    public ProduccionRepository()
    {
        _connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                            ?? throw new InvalidOperationException("DB_CONNECTION_STRING no configurada.");
    }

    public async Task GuardarRegistroHoraAsync(int idUsuario, GuardarRegistroDto dto)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_GuardarRegistroHora", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@id_celda", dto.IdCelda);
        command.Parameters.AddWithValue("@id_usuario", idUsuario);
        command.Parameters.AddWithValue("@fecha", dto.Fecha.ToDateTime(TimeOnly.MinValue));
        command.Parameters.AddWithValue("@turno", dto.Turno);
        command.Parameters.AddWithValue("@bloque_horario", dto.BloqueHorario);
        command.Parameters.AddWithValue("@cantidad_real", dto.CantidadReal);
        command.Parameters.AddWithValue("@piezas_calidad", dto.PiezasCalidad);
        command.Parameters.AddWithValue("@minutos_tiempo_muerto", dto.MinutosTiempoMuerto);
        command.Parameters.AddWithValue("@seguridad_ok", dto.SeguridadOk);
        command.Parameters.AddWithValue("@calidad_ok", dto.CalidadOk);
        command.Parameters.AddWithValue("@observaciones_sq", (object?)dto.ObservacionesSq ?? DBNull.Value);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task RegistrarParoYRecalcularAsync(int idRegistro, int idUsuario, RegistrarParoDto dto)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_RegistrarParoYRecalcular", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@id_registro", idRegistro);
        command.Parameters.AddWithValue("@id_usuario", idUsuario);
        command.Parameters.AddWithValue("@motivo", dto.Motivo);
        command.Parameters.AddWithValue("@minutos", dto.Minutos);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task ActualizarEstandarLineaAsync(int idLinea, int idUsuario, int nuevaMetaHora)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_ActualizarEstandarLinea", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@id_linea", idLinea);
        command.Parameters.AddWithValue("@nueva_meta_hora", nuevaMetaHora);
        command.Parameters.AddWithValue("@id_usuario", idUsuario);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task AsignarLiderPrestadoAsync(AsignarPrestamoDto dto)
    {
        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand("sp_AsignarLiderPrestado", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.AddWithValue("@id_usuario", dto.IdUsuario);
        command.Parameters.AddWithValue("@id_linea", dto.IdLinea);
        command.Parameters.AddWithValue("@fecha_fin", dto.FechaFin);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}