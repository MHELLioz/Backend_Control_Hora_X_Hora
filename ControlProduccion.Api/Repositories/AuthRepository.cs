using System.Data;
using ControlProduccion.Api.DTOs;
using ControlProduccion.Api.Repositories.Interfaces;
using Microsoft.Data.SqlClient;

namespace ControlProduccion.Api.Repositories;

public class AuthRepository : IAuthRepository
{
    private readonly string _connectionString;

    public AuthRepository()
    {
        _connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
                            ?? throw new InvalidOperationException("DB_CONNECTION_STRING no configurada.");
    }

    public async Task<UsuarioInfoDto?> ObtenerUsuarioPorEmpleadoAsync(string numeroEmpleado)
    {
        const string query = @"
            SELECT u.id_usuario, u.nombre, u.numero_empleado, u.password_hash, r.nombre_rol
            FROM usuarios u
            INNER JOIN roles r ON u.id_rol = r.id_rol
            WHERE u.numero_empleado = @numero_empleado AND u.activo = 1;";

        await using var connection = new SqlConnection(_connectionString);
        await using var command = new SqlCommand(query, connection);
        command.Parameters.AddWithValue("@numero_empleado", numeroEmpleado);

        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new UsuarioInfoDto
        {
            IdUsuario = reader.GetInt32("id_usuario"),
            Nombre = reader.GetString("nombre"),
            NumeroEmpleado = reader.GetString("numero_empleado"),
            PasswordHash = reader.GetString("password_hash"),
            Rol = reader.GetString("nombre_rol")
        };
    }
}