using BigTester.Application.DTOs;

namespace BigTester.Application.Interfaces;

public interface IWeatherForecastService
{
    Task<IEnumerable<WeatherForecastDto>> GetWeatherForecastsAsync(CancellationToken cancellationToken = default);
    Task<WeatherForecastDto?> GetWeatherForecastByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<WeatherForecastDto> CreateWeatherForecastAsync(WeatherForecastDto weatherForecast, CancellationToken cancellationToken = default);
}
