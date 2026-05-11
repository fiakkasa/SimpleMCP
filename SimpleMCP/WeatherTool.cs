using System.ComponentModel;

using ModelContextProtocol.Server;

namespace SimpleMCP;

[McpServerToolType]
public static class WeatherTool
{
    [
        McpServerTool(Name = "weather_forecast"),
        Description("Gets weather for a location and a number of days.")
    ]
    public static IEnumerable<WeatherForecast> GetWeather(
        WeatherService service,
        [Description("Location to get weather for")] string? location = null,
        [Description("Number of days to get weather for")] int days = 10,
        CancellationToken cancellationToken = default
    ) =>
        service
            .GetWeather(
                location,
                days,
                cancellationToken
            )
            .ToBlockingEnumerable();
}
