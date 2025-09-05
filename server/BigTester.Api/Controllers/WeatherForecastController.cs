using BigTester.Application.DTOs;
using BigTester.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BigTester.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly IWeatherForecastService _weatherForecastService;
    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(
        IWeatherForecastService weatherForecastService,
        ILogger<WeatherForecastController> logger)
    {
        _weatherForecastService = weatherForecastService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeatherForecastDto>>> GetWeatherForecasts(CancellationToken cancellationToken)
    {
        try
        {
            var forecasts = await _weatherForecastService.GetWeatherForecastsAsync(cancellationToken);
            return Ok(forecasts);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving weather forecasts");
            return StatusCode(500, "An error occurred while retrieving weather forecasts");
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<WeatherForecastDto>> GetWeatherForecast(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var forecast = await _weatherForecastService.GetWeatherForecastByIdAsync(id, cancellationToken);
            return forecast != null ? Ok(forecast) : NotFound();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving weather forecast with ID {Id}", id);
            return StatusCode(500, "An error occurred while retrieving the weather forecast");
        }
    }

    [HttpPost]
    public async Task<ActionResult<WeatherForecastDto>> CreateWeatherForecast(
        WeatherForecastDto weatherForecast, 
        CancellationToken cancellationToken)
    {
        try
        {
            var createdForecast = await _weatherForecastService.CreateWeatherForecastAsync(weatherForecast, cancellationToken);
            return CreatedAtAction(nameof(GetWeatherForecast), new { id = createdForecast.Id }, createdForecast);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating weather forecast");
            return StatusCode(500, "An error occurred while creating the weather forecast");
        }
    }
}
