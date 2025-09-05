namespace BigTester.Application.DTOs;

public record WeatherForecastDto
{
    public Guid Id { get; init; }
    public DateTime Date { get; init; }
    public int TemperatureC { get; init; }
    public int TemperatureF { get; init; }
    public string? Summary { get; init; }
    public DateTime CreatedAt { get; init; }
}
