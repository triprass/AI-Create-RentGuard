using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

namespace RentGuard.Infrastructure.Logging;

/// <summary>
/// Serilog structured logging configuration.
/// Outputs to Console (dev) and rolling File (production).
/// </summary>
public static class SerilogConfiguration
{
    public static void ConfigureSerilog(HostBuilderContext context, LoggerConfiguration loggerConfig)
    {
        var environment = context.HostingEnvironment.EnvironmentName;
        var configuration = context.Configuration;

        loggerConfig
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProperty("Application", "RentGuard.API")
            .Enrich.WithProperty("Environment", environment);

        // Console sink for development
        if (context.HostingEnvironment.IsDevelopment())
        {
            loggerConfig.WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
                restrictedToMinimumLevel: LogEventLevel.Debug);
        }
        else
        {
            loggerConfig.WriteTo.Console(
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                restrictedToMinimumLevel: LogEventLevel.Information);
        }

        // Rolling file sink
        loggerConfig.WriteTo.File(
            path: "logs/rentguard-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 30,
            outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj} {Properties:j}{NewLine}{Exception}",
            restrictedToMinimumLevel: LogEventLevel.Information);
    }
}
