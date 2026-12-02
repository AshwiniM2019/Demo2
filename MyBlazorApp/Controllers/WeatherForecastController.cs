using Microsoft.AspNetCore.Mvc;
using MyBlazorApp.Models;
using MyBlazorApp.Services;

namespace MyBlazorApp.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WeatherForecastController(
    IWeatherForecastService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<WeatherForecast>>> Get(
        CancellationToken cancellationToken)
    {
        var forecasts = await service.GetForecastsAsync(cancellationToken);
        return Ok(forecasts);
    }
}
