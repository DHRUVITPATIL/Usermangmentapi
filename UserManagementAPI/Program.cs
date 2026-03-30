using Microsoft.EntityFrameworkCore;
using UserManagementAPI.Data;
using UserManagementAPI.Middleware;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// ─────────────────────────────────────────────────────────────────────────────
// Services
// ─────────────────────────────────────────────────────────────────────────────

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Swagger / OpenAPI
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "User Management API",
        Version = "v1",
        Description = "A .NET 8 Web API for managing users with CRUD operations, " +
                      "input validation, logging middleware, and API key authentication."
    });

    // Add API Key header to Swagger UI
    c.AddSecurityDefinition("ApiKey", new()
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Name = "X-Api-Key",
        Description = "API key required for all endpoints. Default: supersecretkey123"
    });
    c.AddSecurityRequirement(new()
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new() { Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme, Id = "ApiKey" }
            },
            []
        }
    });
});

// In-memory database (swap to SQL Server / PostgreSQL for production)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("UserManagementDb"));

// Register application services
builder.Services.AddScoped<IUserService, UserService>();

// ─────────────────────────────────────────────────────────────────────────────
// App pipeline
// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

// Seed in-memory database
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Swagger (always on for demo; restrict to Development in production)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "User Management API v1");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "User Management API";
});

// ── Custom Middleware ──────────────────────────────────────────────────────
app.UseRequestLogging();   // 1. Log every request/response
app.UseApiKeyAuth();        // 2. Validate API key

app.UseHttpsRedirection();
app.MapControllers();

// Root redirect to Swagger
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();
