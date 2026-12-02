using MyBlazorApp.Models;
using MyBlazorApp.Repositories;

namespace MyBlazorApp.Services;

public sealed class WeatherForecastService(
    IWeatherForecastRepository repository) : IWeatherForecastService
{
    public Task<IReadOnlyList<WeatherForecast>> GetForecastsAsync(
        CancellationToken cancellationToken = default) =>
        repository.GetForecastsAsync(cancellationToken);
}
