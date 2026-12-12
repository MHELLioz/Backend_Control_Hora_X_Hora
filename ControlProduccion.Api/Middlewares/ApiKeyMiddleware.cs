using System.Data;
using Microsoft.Data.SqlClient;

namespace ControlProduccion.Api.Middlewares;

public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private const string API_KEY_HEADER = "X-Api-Key";

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/openapi"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey) || string.IsNullOrWhiteSpace(extractedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { code = "0", message = "Falta el encabezado X-Api-Key." });
            return;
        }

        var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
            ?? throw new InvalidOperationException("DB_CONNECTION_STRING no configurada.");

        using var conn = new SqlConnection(connectionString);
        await conn.OpenAsync();

        using var cmd = new SqlCommand("sp_SeguridadYCatalogos", conn);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@method", "ValidateApiKey");
        cmd.Parameters.AddWithValue("@key_value", extractedApiKey.ToString());

        using var reader = await cmd.ExecuteReaderAsync();
        if (!await reader.ReadAsync() || reader["code"].ToString() != "1")
        {
            var msg = reader.HasRows ? reader["message"].ToString() : "La API Key no es válida o no está activa.";
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { code = "0", message = msg });
            return;
        }

        await _next(context);
    }
}