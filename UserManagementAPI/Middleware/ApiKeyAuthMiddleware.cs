namespace UserManagementAPI.Middleware
{
    /// <summary>
    /// Middleware that validates a static API Key passed via the X-Api-Key header.
    /// Requests without a valid key receive 401 Unauthorized.
    /// The expected key is read from configuration: ApiSettings:ApiKey.
    /// </summary>
    public class ApiKeyAuthMiddleware
    {
        private const string API_KEY_HEADER = "X-Api-Key";
        private readonly RequestDelegate _next;
        private readonly IConfiguration _config;
        private readonly ILogger<ApiKeyAuthMiddleware> _logger;

        public ApiKeyAuthMiddleware(RequestDelegate next, IConfiguration config, ILogger<ApiKeyAuthMiddleware> logger)
        {
            _next = next;
            _config = config;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Allow Swagger UI through without auth
            if (context.Request.Path.StartsWithSegments("/swagger"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.TryGetValue(API_KEY_HEADER, out var extractedKey))
            {
                _logger.LogWarning("Request rejected: missing {Header} header. Path: {Path}",
                    API_KEY_HEADER, context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = $"API Key is missing. Include '{API_KEY_HEADER}' header."
                });
                return;
            }

            var apiKey = _config["ApiSettings:ApiKey"];
            if (string.IsNullOrEmpty(apiKey) || !apiKey.Equals(extractedKey))
            {
                _logger.LogWarning("Request rejected: invalid API Key. Path: {Path}", context.Request.Path);

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Unauthorized",
                    message = "Invalid API Key."
                });
                return;
            }

            await _next(context);
        }
    }

    public static class ApiKeyAuthMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuth(this IApplicationBuilder app)
            => app.UseMiddleware<ApiKeyAuthMiddleware>();
    }
}
