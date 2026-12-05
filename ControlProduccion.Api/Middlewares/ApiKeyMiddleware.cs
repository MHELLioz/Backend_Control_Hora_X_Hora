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
        // Permitir acceso libre a la ruta de OpenAPI/Swagger en desarrollo
        if (context.Request.Path.StartsWithSegments("/openapi"))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new { mensaje = "Falta el encabezado X-Api-Key." });
            return;
        }

        var expectedApiKey = Environment.GetEnvironmentVariable("APP_API_KEY");
        if (string.IsNullOrEmpty(expectedApiKey) || !expectedApiKey.Equals(extractedApiKey))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.Response.WriteAsJsonAsync(new { mensaje = "API Key inválida." });
            return;
        }

        await _next(context);
    }
}