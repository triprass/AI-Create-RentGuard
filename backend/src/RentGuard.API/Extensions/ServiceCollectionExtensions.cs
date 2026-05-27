using RentGuard.Application;
using RentGuard.Infrastructure;
using RentGuard.Persistence;

namespace RentGuard.API.Extensions;

/// <summary>
/// Extension methods for IServiceCollection to keep Program.cs clean.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Clean Architecture layers
        services.AddApplication();
        services.AddInfrastructure(configuration);
        services.AddPersistence(configuration);

        // Controllers
        services.AddControllers(options =>
        {
            options.SuppressAsyncSuffixInActionNames = false;
        })
        .AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
            options.JsonSerializerOptions.DefaultIgnoreCondition =
                System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        });

        // API Versioning
        services.AddApiVersioning(options =>
        {
            options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
            options.AssumeDefaultVersionWhenUnspecified = true;
            options.ReportApiVersions = true;
        })
        .AddApiExplorer(options =>
        {
            options.GroupNameFormat = "'v'VVV";
            options.SubstituteApiVersionInUrl = true;
        });

        // CORS
        services.AddCors(options =>
        {
            options.AddPolicy("RentGuardPolicy", policy =>
            {
                policy
                    .WithOrigins(
                        configuration.GetSection("AllowedOrigins").Get<string[]>()
                        ?? ["http://localhost:3000", "http://localhost:5173"])
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        return services;
    }

    public static IServiceCollection AddHealthCheckServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddHealthChecks()
            .AddNpgSql(
                connectionString: configuration.GetConnectionString("DefaultConnection")!,
                name: "postgresql",
                tags: ["database", "postgresql"]);

        return services;
    }
}
