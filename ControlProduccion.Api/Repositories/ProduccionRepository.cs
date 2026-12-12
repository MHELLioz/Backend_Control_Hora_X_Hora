using System.Data;
using ControlProduccion.Api.DTOs.Common;
using ControlProduccion.Api.DTOs.Produccion;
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

    public async Task<OperacionResponseDto> GuardarRegistroHoraAsync(int idUsuario, GuardarRegistroRequestDto dto)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_GuardarRegistroHora", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_celda", dto.IdCelda);
        cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
        cmd.Parameters.AddWithValue("@fecha", dto.Fecha.Date);
        cmd.Parameters.AddWithValue("@turno", dto.Turno);
        cmd.Parameters.AddWithValue("@bloque_horario", dto.BloqueHorario);
        cmd.Parameters.AddWithValue("@cantidad_real", dto.CantidadReal);
        cmd.Parameters.AddWithValue("@piezas_calidad", dto.PiezasCalidad);
        cmd.Parameters.AddWithValue("@minutos_tiempo_muerto", dto.MinutosTiempoMuerto);
        cmd.Parameters.AddWithValue("@seguridad_ok", dto.SeguridadOk);
        cmd.Parameters.AddWithValue("@calidad_ok", dto.CalidadOk);
        cmd.Parameters.AddWithValue("@observaciones_sq", (object?)dto.ObservacionesSq ?? DBNull.Value);

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            bool exito = reader["code"].ToString() == "1";
            string mensaje = reader["message"].ToString() ?? string.Empty;
            int? idGenerado = exito && reader["IdRegistro"] != DBNull.Value
                ? Convert.ToInt32(reader["IdRegistro"])
                : null;

            return new OperacionResponseDto
            {
                Exito = exito,
                Mensaje = mensaje,
                IdGenerado = idGenerado
            };
        }

        return new OperacionResponseDto { Exito = false, Mensaje = "No se recibió respuesta de la base de datos." };
    }

    public async Task RegistrarParoYRecalcularAsync(int idRegistro, int idUsuario, RegistrarParoRequestDto dto)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_RegistrarParoYRecalcular", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_registro", idRegistro);
        cmd.Parameters.AddWithValue("@id_usuario", idUsuario);
        cmd.Parameters.AddWithValue("@motivo", dto.Motivo);
        cmd.Parameters.AddWithValue("@minutos", dto.Minutos);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ActualizarEstandarLineaAsync(int idLinea, int nuevaMetaHora)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_ActualizarEstandarLinea", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_linea", idLinea);
        cmd.Parameters.AddWithValue("@nueva_meta_hora", nuevaMetaHora);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AsignarLiderPrestadoAsync(AsignarPrestamoRequestDto dto)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_AsignarLiderPrestado", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@id_usuario", dto.IdUsuario);
        cmd.Parameters.AddWithValue("@id_linea", dto.IdLinea);
        cmd.Parameters.AddWithValue("@fecha_fin", dto.FechaFin);

        await cmd.ExecuteNonQueryAsync();
    }
}