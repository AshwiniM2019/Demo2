using MyBlazorApp.Models;

namespace MyBlazorApp.Services;

public interface IWeatherForecastService
{
    Task<IReadOnlyList<WeatherForecast>> GetForecastsAsync(
        CancellationToken cancellationToken = default);
}
