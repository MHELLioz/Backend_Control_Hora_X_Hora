using System.Data;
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

    public async Task<UsuarioAuthData?> ObtenerPorNumeroEmpleadoAsync(string numeroEmpleado)
    {
        using var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_SeguridadYCatalogos", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@method", "GetUserForLogin");
        cmd.Parameters.AddWithValue("@numero_empleado", numeroEmpleado);

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync() || reader["code"].ToString() != "1")
            return null;

        return new UsuarioAuthData
        {
            IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
            Nombre = reader["Nombre"].ToString() ?? string.Empty,
            NumeroEmpleado = reader["NumeroEmpleado"].ToString() ?? string.Empty,
            PasswordHash = reader["PasswordHash"].ToString() ?? string.Empty,
            Activo = true,
            NombreRol = reader["Rol"].ToString() ?? string.Empty
        };
    }
}