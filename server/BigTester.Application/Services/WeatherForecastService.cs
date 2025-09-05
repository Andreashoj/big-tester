using BigTester.Application.DTOs;
using BigTester.Application.Interfaces;
using BigTester.Domain.Entities;

namespace BigTester.Application.Services;

public class WeatherForecastService : IWeatherForecastService
{
    private static readonly string[] Summaries = [
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    ];

    private readonly List<WeatherForecast> _forecasts = [];

    public async Task<IEnumerable<WeatherForecastDto>> GetWeatherForecastsAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken); // Simulate async operation
        
        // Generate sample data if empty
        if (!_forecasts.Any())
        {
            var random = new Random();
            for (int i = 1; i <= 5; i++)
            {
                _forecasts.Add(new WeatherForecast
                {
                    Date = DateOnly.FromDateTime(DateTime.Now.AddDays(i)).ToDateTime(TimeOnly.MinValue),
                    TemperatureC = random.Next(-20, 55),
                    Summary = Summaries[random.Next(Summaries.Length)]
                });
            }
        }
        
        return _forecasts.Select(ToDto);
    }

    public async Task<WeatherForecastDto?> GetWeatherForecastByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken); // Simulate async operation
        
        var forecast = _forecasts.FirstOrDefault(f => f.Id == id);
        return forecast != null ? ToDto(forecast) : null;
    }

    public async Task<WeatherForecastDto> CreateWeatherForecastAsync(WeatherForecastDto weatherForecastDto, CancellationToken cancellationToken = default)
    {
        await Task.Delay(1, cancellationToken); // Simulate async operation
        
        var forecast = new WeatherForecast
        {
            Date = weatherForecastDto.Date,
            TemperatureC = weatherForecastDto.TemperatureC,
            Summary = weatherForecastDto.Summary
        };
        
        _forecasts.Add(forecast);
        return ToDto(forecast);
    }

    private static WeatherForecastDto ToDto(WeatherForecast forecast) => new()
    {
        Id = forecast.Id,
        Date = forecast.Date,
        TemperatureC = forecast.TemperatureC,
        TemperatureF = forecast.TemperatureF,
        Summary = forecast.Summary,
        CreatedAt = forecast.CreatedAt
    };
}
