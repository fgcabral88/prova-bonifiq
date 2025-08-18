using Serilog;
using ProvaPub.Extensions;
using ProvaPub.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

IoC.ConfigureSerilog(builder.Configuration);

builder.Host.UseSerilog();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddInfrastructure(builder.Configuration)
    .AddApplicationServices()
    .AddApiDocumentation(builder.Configuration);

var app = builder.Build();

app.UseSerilogRequestLogging();

app.UseCustomExceptionHandling();

if (app.Environment.IsDevelopment())
{
    app.UseApiDocumentation();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
