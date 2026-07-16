using AmbientWeatherPPGMEC.Service;
using AmbientWeatherPPGMEC.Service.Interfaces;
using AmbientWeatherPPGMEC.Utils;

var builder = WebApplication.CreateBuilder(args);

AmbientWeatherEnvironments.Load(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddApiVersioning(options =>
{
    options.ReportApiVersions = true;
});
builder.Services.AddOpenApi();
builder.Services.AddScoped<IMqttServices, MqttService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();
app.MapControllers();

app.Run();