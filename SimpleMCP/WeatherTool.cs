using System.ComponentModel;
using ModelContextProtocol.Server;

namespace SimpleMCP;

[McpServerToolType]
public static class WeatherTool
{
    [
        McpServerTool(Name = "weather_forecast"),
        Description("Gets weather.")
    ]
    public static IEnumerable<WeatherForecast> GetWeather(
        WeatherService service,
        CancellationToken cancellationToken
    ) =>
        service
            .GetWeather(cancellationToken)
            .ToBlockingEnumerable();
}
