using RentGuard.API.Extensions;
using RentGuard.API.Middleware;
using RentGuard.Infrastructure.Logging;
using RentGuard.Persistence.Seeders;
using Serilog;

// ─── Bootstrap Logger ────────────────────────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

Log.Information("Starting RentGuard Finance API...");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ─── Serilog ─────────────────────────────────────────────────────────────
    builder.Host.UseSerilog(SerilogConfiguration.ConfigureSerilog);

    // ─── Services ────────────────────────────────────────────────────────────
    builder.Services
        .AddApiServices(builder.Configuration)
        .AddSwaggerServices()
        .AddHealthCheckServices(builder.Configuration);

    var app = builder.Build();

    // ─── Database Seeding ────────────────────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        await DatabaseSeeder.SeedAsync(app.Services);
    }

    // ─── Middleware Pipeline ──────────────────────────────────────────────────
    app.UseGlobalExceptionHandler();
    app.UseSerilogRequestLogging(options =>
    {
        options.MessageTemplate = "HTTP {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000}ms";
    });

    if (app.Environment.IsDevelopment())
    {
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseCors("RentGuardPolicy");
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks();

    Log.Information("RentGuard Finance API started successfully on {Environment}", app.Environment.EnvironmentName);

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "RentGuard Finance API terminated unexpectedly.");
}
finally
{
    Log.CloseAndFlush();
}
