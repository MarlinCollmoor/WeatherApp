using System.Text.Json.Serialization;

namespace WeatherAppBackend.Services.DTOs;

public class OpenMeteoWeatherDtoWrapper
{
    [JsonPropertyName("current")]
    public OpenMeteoWeatherDto CurrentWeather { get; set; }
}

public class OpenMeteoWeatherDto
{
    [JsonPropertyName("temperature_2m")]
    public double TemperatureInCelsius { get; set; }
    [JsonPropertyName("relative_humidity_2m")]
    public double WindSpeedInKilometersPerHour { get; set; }
    [JsonPropertyName("wind_speed_10m")]
    public double HumidityInPercent { get; set; }
    [JsonPropertyName("precipitation_probability")]
    public double PrecipitationProbabilityInPercent { get; set; }
}