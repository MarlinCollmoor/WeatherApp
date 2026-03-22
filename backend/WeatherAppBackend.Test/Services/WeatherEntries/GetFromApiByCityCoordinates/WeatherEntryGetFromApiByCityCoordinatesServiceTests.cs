using System.Net;
using System.Text.Json;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.DTOs;
using WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;
using WeatherAppBackend.Shared;
using WeatherAppBackend.Test.Helpers;

namespace WeatherAppBackend.Test.Services.WeatherEntries.GetFromApiByCityCoordinates;

[TestFixture]
public class WeatherEntryGetFromApiByCityCoordinatesServiceTests
{
    private IWeatherEntryGetFromApiByCityCoordinatesService _service;
    private HttpClient _httpClient;
    private HttpMessageHandlerMock _httpMessageHandlerMock;

    [SetUp]
    public void Setup()
    {
        _httpMessageHandlerMock = new HttpMessageHandlerMock();
        _httpClient = new HttpClient(_httpMessageHandlerMock);
        _service = new WeatherEntryGetFromApiByCityCoordinatesService(_httpClient);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient.Dispose();
        _httpMessageHandlerMock.Dispose();
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_WithValidCoordinates_ReturnsSuccessWithWeatherEntry()
    {
        const double latitude = 52.52;
        const double longitude = 13.40;
        const double temperature = 15.5;
        const double humidity = 75.0;
        const double windSpeed = 12.3;
        const double precipitation = 25.0;

        var responseDto = new OpenMeteoWeatherDtoWrapper
        {
            CurrentWeather = new OpenMeteoWeatherDto
            {
                TemperatureInCelsius = temperature,
                HumidityInPercent = humidity,
                WindSpeedInKilometersPerHour = windSpeed,
                PrecipitationProbabilityInPercent = precipitation
            }
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<Success<WeatherEntry>>());
        var successResult = result as Success<WeatherEntry>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(successResult.Data.TemperatureInCelsius, Is.EqualTo(temperature));
            Assert.That(successResult.Data.HumidityInPercent, Is.EqualTo(humidity));
            Assert.That(successResult.Data.WindSpeedInKilometersPerHour, Is.EqualTo(windSpeed));
            Assert.That(successResult.Data.PrecipitationProbabilityInPercent, Is.EqualTo(precipitation));
            Assert.That(successResult.Data.RetrievedAtUtc, Is.GreaterThan(DateTime.UtcNow.AddSeconds(-1)));
        });
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_WithApiError_ReturnsExternalServiceError()
    {
        const double latitude = 52.52;
        const double longitude = 13.40;
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<WeatherEntry>>());
        var errorResult = result as ExternalServiceError<WeatherEntry>;
        Assert.That(errorResult, Is.Not.Null);
        Assert.That(errorResult.Message, Contains.Substring("InternalServerError"));
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_WithNullCurrentWeather_ReturnsExternalServiceError()
    {
        const double latitude = 52.52;
        const double longitude = 13.40;

        var responseDto = new OpenMeteoWeatherDtoWrapper();

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<WeatherEntry>>());
        var errorResult = result as ExternalServiceError<WeatherEntry>;
        Assert.That(errorResult, Is.Not.Null);
        Assert.That(errorResult.Message, Contains.Substring("Invalid response format"));
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_WithInvalidJson_ReturnsExternalServiceError()
    {
        const double latitude = 52.52;
        const double longitude = 13.40;
        var content = new StringContent("invalid json", System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<WeatherEntry>>());
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_FormatsCoordinatesCorrectly()
    {
        const double latitude = 52.5244;
        const double longitude = 13.4059;

        var responseDto = new OpenMeteoWeatherDtoWrapper
        {
            CurrentWeather = new OpenMeteoWeatherDto
            {
                TemperatureInCelsius = 15.0,
                HumidityInPercent = 70.0,
                WindSpeedInKilometersPerHour = 10.0,
                PrecipitationProbabilityInPercent = 20.0
            }
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<Success<WeatherEntry>>());
        var url = _httpMessageHandlerMock.LastRequestUri;
        Assert.That(url, Contains.Substring("52.52"));
        Assert.That(url, Contains.Substring("13.41"));
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_WithNegativeCoordinates_HandlesCorrectly()
    {
        const double latitude = -23.5505;
        const double longitude = -46.6333;

        var responseDto = new OpenMeteoWeatherDtoWrapper
        {
            CurrentWeather = new OpenMeteoWeatherDto
            {
                TemperatureInCelsius = 25.0,
                HumidityInPercent = 65.0,
                WindSpeedInKilometersPerHour = 8.0,
                PrecipitationProbabilityInPercent = 10.0
            }
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        
        Assert.That(result, Is.InstanceOf<Success<WeatherEntry>>());
        var successResult = result as Success<WeatherEntry>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.That(successResult.Data.TemperatureInCelsius, Is.EqualTo(25.0));
    }

    [Test]
    public async Task GetFromApiByCityCoordinates_SetsRetrievedAtUtcToCurrentTime()
    {
        const double latitude = 52.52;
        const double longitude = 13.40;
        var beforeCall = DateTime.UtcNow;

        var responseDto = new OpenMeteoWeatherDtoWrapper
        {
            CurrentWeather = new OpenMeteoWeatherDto
            {
                TemperatureInCelsius = 15.0,
                HumidityInPercent = 70.0,
                WindSpeedInKilometersPerHour = 10.0,
                PrecipitationProbabilityInPercent = 20.0
            }
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetFromApiByCityCoordinates(latitude, longitude);
        var afterCall = DateTime.UtcNow;
        
        Assert.That(result, Is.InstanceOf<Success<WeatherEntry>>());
        var successResult = result as Success<WeatherEntry>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.That(successResult.Data.RetrievedAtUtc, Is.GreaterThanOrEqualTo(beforeCall));
        Assert.That(successResult.Data.RetrievedAtUtc, Is.LessThanOrEqualTo(afterCall));
    }
}