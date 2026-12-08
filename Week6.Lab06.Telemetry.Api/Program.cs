using Microsoft.AspNetCore.Mvc.RazorPages;
using Serilog;
using Week6.Lab06.Telemetry.Api.Middleware;
using Week6.Lab06.Telemetry.Api.Services;
var builder = WebApplication.CreateBuilder(args);


builder.Host.UseSerilog((context, services, configuration) =>
configuration
.ReadFrom.Configuration(context.Configuration)
.ReadFrom.Services(services)
.Enrich.FromLogContext()
.Enrich.WithProperty("Application", "Week6.Lab06.Telemetry.Api")
.Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName)
.Enrich.When(
    _ => context.HostingEnvironment.IsDevelopment(),
    development => development.WithProperty("LogLevelContext", "Development-Diagnostics")));


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<OrderService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("BlazorClient", policy =>
    {
        policy.WithOrigins("https://localhost:7223", "http://localhost:5129")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
// Correlation middleware first so request-completion logging also sees the ID.
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors("BlazorClient");
app.MapControllers();
try
{
    Log.Information("Week6 Telemetry API starting.");
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Week6 Telemetry API terminated unexpectedly.");
}
finally
{
    await Log.CloseAndFlushAsync();
}