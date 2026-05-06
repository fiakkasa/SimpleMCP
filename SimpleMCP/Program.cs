using SimpleMCP;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;

services.AddOpenApi();
services
    .AddMcpServer()
    .WithHttpTransport(options => options.Stateless = true)
    .WithToolsFromAssembly();
services.AddSingleton<WeatherService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapMcp();
app.MapGet(
    "/weatherforecast", 
    (WeatherService service, CancellationToken cancellationToken) => 
        service.GetWeather(cancellationToken)
)
.WithName("GetWeatherForecast");

app.Run();
