using System.Text.Json.Serialization;

namespace WeatherAppBackend.Services.DTOs;

public class OpenMeteoCityDtoWrapper
{
    [JsonPropertyName("results")]
    public List<OpenMeteoCityDto> Results { get; set; }
}

public class OpenMeteoCityDto
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }
    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}