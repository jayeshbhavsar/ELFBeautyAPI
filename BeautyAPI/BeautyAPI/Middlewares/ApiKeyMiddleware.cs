using System.Net;

namespace BeautyAPI.Middlewares
{
    /// <summary>
    /// Middleware that validates an API key from request headers before allowing access
    /// to protected endpoints. Designed for lightweight API key–based authentication.
    /// </summary>
    public class ApiKeyMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyMiddleware> _logger;
        private readonly IConfiguration _configuration;

        private const string ApiKeyHeaderName = "X-API-KEY";

        // Endpoints that should bypass API key validation
        private static readonly string[] WhitelistedPaths =
        {
            "/swagger",
            "/swagger/index.html",
            "/swagger/v1/swagger.json",
            "/swagger-ui",
            "/swagger-resources",
            "/favicon.ico",
            "/health"
        };

        public ApiKeyMiddleware(RequestDelegate next, ILogger<ApiKeyMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value ?? string.Empty;

            // 1️⃣ Skip API key validation for Swagger or health endpoints
            if (WhitelistedPaths.Any(p => path.StartsWith(p, StringComparison.OrdinalIgnoreCase)))
            {
                await _next(context);
                return;
            }

            var configuredApiKey = _configuration["ApiKey"];

            // If no API key is configured, skip validation (useful for development)
            if (string.IsNullOrWhiteSpace(configuredApiKey))
            {
                _logger.LogWarning("API key not configured. Skipping authentication for request: {Path}", context.Request.Path);
                await _next(context);
                return;
            }

            // Check if the header exists
            if (!context.Request.Headers.TryGetValue(ApiKeyHeaderName, out var extractedApiKey))
            {
                _logger.LogWarning("Missing API key for request: {Path}", context.Request.Path);
                await WriteErrorResponse(context, HttpStatusCode.Unauthorized, "API key is missing.");
                return;
            }

            // Validate key
            if (!configuredApiKey.Equals(extractedApiKey, StringComparison.Ordinal))
            {
                _logger.LogWarning("Invalid API key for request: {Path}", context.Request.Path);
                await WriteErrorResponse(context, HttpStatusCode.Forbidden, "Invalid API key.");
                return;
            }

            // Valid key — continue the pipeline
            await _next(context);
        }

        private static async Task WriteErrorResponse(HttpContext context, HttpStatusCode statusCode, string message)
        {
            context.Response.StatusCode = (int)statusCode;
            context.Response.ContentType = "application/json";

            var errorResponse = new
            {
                statusCode = context.Response.StatusCode,
                message,
                path = context.Request.Path,
                timestamp = DateTime.UtcNow
            };

            var json = System.Text.Json.JsonSerializer.Serialize(errorResponse, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
