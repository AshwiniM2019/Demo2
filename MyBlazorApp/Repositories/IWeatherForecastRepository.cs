using MyBlazorApp.Models;

namespace MyBlazorApp.Repositories;

public interface IWeatherForecastRepository
{
    Task<IReadOnlyList<WeatherForecast>> GetForecastsAsync(
        CancellationToken cancellationToken = default);
}
