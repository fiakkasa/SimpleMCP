using System.Runtime.CompilerServices;

namespace SimpleMCP;

public class WeatherService
{
    private readonly string[] _summaries =
    [
        "Freezing",
        "Bracing",
        "Chilly",
        "Cool",
        "Mild",
        "Warm",
        "Balmy",
        "Hot",
        "Sweltering",
        "Scorching"
    ];
    public async IAsyncEnumerable<WeatherForecast> GetWeather([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        for (var i = 0; i < 10; i++)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                yield break;
            }

            yield return new WeatherForecast
            (
                DateOnly.FromDateTime(DateTime.Now.AddDays(i)),
                Random.Shared.Next(-20, 55),
                _summaries[Random.Shared.Next(_summaries.Length)]
            );
        }
    }
}
