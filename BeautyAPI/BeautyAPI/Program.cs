using BeautyAPI.Interfaces;
using BeautyAPI.Middlewares;
using BeautyAPI.Repositories;
using BeautyAPI.Services;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using BeautyAPI.Configuration;

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------
// Logging Configuration
// ------------------------------------------------------------
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

// ------------------------------------------------------------
// Configuration & Services
// ------------------------------------------------------------

// Memory cache for 10-minute API data caching
builder.Services.AddMemoryCache();

// HTTP Client (used by BreweryService to fetch from OpenBrewery API)
builder.Services.AddHttpClient<IBreweryService, BreweryService>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(30);
});

//Binding the External API section of appsettings
builder.Services.Configure<ExternalApiSettings>(
    builder.Configuration.GetSection("ExternalApis"));

// Dependency Injection for repositories and services
builder.Services.AddSingleton<IBreweryRepository, InMemoryBreweryRepository>();
builder.Services.AddScoped<IBreweryService, BreweryService>();

// API Controllers
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        opts.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        opts.JsonSerializerOptions.WriteIndented = true;
    });

// API Versioning
builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
});

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Brewery API", Version = "v1" });

    // Define the ApiKey scheme that's sent in the header X-API-KEY
    var apiKeyScheme = new OpenApiSecurityScheme
    {
        Description = "API Key needed to access the endpoints. Enter the key in the value field below.",
        Name = "X-API-KEY",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "ApiKeyScheme" // arbitrary name
    };

    c.AddSecurityDefinition("ApiKey", apiKeyScheme);

    // Require the ApiKey for all operations (adds the lock icon / Authorize button)
    var securityReq = new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                },
                In = ParameterLocation.Header
            },
            new string[] { }
        }
    };

    c.AddSecurityRequirement(securityReq);
});

// ------------------------------------------------------------
// Build Application
// ------------------------------------------------------------
var app = builder.Build();

// ------------------------------------------------------------
// Middleware Pipeline
// ------------------------------------------------------------

// Global error handling middleware (catches all exceptions)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Simple API key authentication middleware (optional)
app.UseMiddleware<ApiKeyMiddleware>();

// HTTPS Redirection
app.UseHttpsRedirection();

// Swagger UI (for development / testing)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Routing & Controllers
app.MapControllers();

// ------------------------------------------------------------
// Run the App
// ------------------------------------------------------------
app.Run();