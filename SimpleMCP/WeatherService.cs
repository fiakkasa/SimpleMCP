using System.Runtime.CompilerServices;

namespace SimpleMCP;

public class WeatherService
{
    private readonly (string, int[])[] _summaries =
    [
        ("Freezing", [-20, 0]),
        ("Bracing", [0, 10]),
        ("Chilly", [10, 15]),
        ("Cool", [15, 20]),
        ("Mild", [20, 25]),
        ("Warm", [25, 30]),
        ("Balmy", [30, 35]),
        ("Hot", [35, 40]),
        ("Sweltering", [40, 45]),
        ("Scorching", [45, 50])
    ];
    public async IAsyncEnumerable<WeatherForecast> GetWeather([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (var i = 0; i < 10; i++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                yield break;
            }

            var (summary, temperatureRange) = _summaries[Random.Shared.Next(_summaries.Length)];
            yield return new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                Random.Shared.Next(temperatureRange[0], temperatureRange[1]),
                summary
            );
        }
    }
}
