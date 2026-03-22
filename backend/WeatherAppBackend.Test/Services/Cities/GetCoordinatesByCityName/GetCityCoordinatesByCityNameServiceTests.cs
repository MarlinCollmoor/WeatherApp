using System.Net;
using System.Text.Json;
using WeatherAppBackend.Services.Cities.GetCoordinatesByCityName;
using WeatherAppBackend.Services.DTOs;
using WeatherAppBackend.Shared;
using WeatherAppBackend.Test.Helpers;

namespace WeatherAppBackend.Test.Services.Cities.GetCoordinatesByCityName;

[TestFixture]
public class GetCityCoordinatesByCityNameServiceTests
{
    private IGetCityCoordinatesByCityNameService _service;
    private HttpClient _httpClient;
    private HttpMessageHandlerMock _httpMessageHandlerMock;

    [SetUp]
    public void Setup()
    {
        _httpMessageHandlerMock = new HttpMessageHandlerMock();
        _httpClient = new HttpClient(_httpMessageHandlerMock);
        _service = new GetCityCoordinatesByCityNameService(_httpClient);
    }

    [TearDown]
    public void TearDown()
    {
        _httpClient.Dispose();
        _httpMessageHandlerMock.Dispose();
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithValidCity_ReturnsSuccessWithCoordinates()
    {
        const string cityName = "Berlin";
        const double expectedLatitude = 52.52;
        const double expectedLongitude = 13.40;

        var responseDto = new OpenMeteoCityDtoWrapper
        {
            Results = [new OpenMeteoCityDto { Latitude = expectedLatitude, Longitude = expectedLongitude }]
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);

        var result = await _service.GetCityCoordinatesByCityName(cityName);

        Assert.That(result, Is.InstanceOf<Success<CityCoordinates>>());
        var successResult = result as Success<CityCoordinates>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(successResult.Data.Latitude, Is.EqualTo(expectedLatitude));
            Assert.That(successResult.Data.Longitude, Is.EqualTo(expectedLongitude));
        });
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithNonexistentCity_ReturnsNotFound()
    {
        const string cityName = "NonexistentCityXYZ";
        var responseDto = new OpenMeteoCityDtoWrapper();

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);

        var result = await _service.GetCityCoordinatesByCityName(cityName);

        Assert.That(result, Is.InstanceOf<NotFound<CityCoordinates>>());
        var notFoundResult = result as NotFound<CityCoordinates>;
        Assert.That(notFoundResult, Is.Not.Null);
        Assert.That(notFoundResult.Message, Contains.Substring(cityName));
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithApiError_ReturnsExternalServiceError()
    {
        const string cityName = "Berlin";
        var response = new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetCityCoordinatesByCityName(cityName);
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<CityCoordinates>>());
        var errorResult = result as ExternalServiceError<CityCoordinates>;
        Assert.That(errorResult, Is.Not.Null);
        Assert.That(errorResult.Message, Contains.Substring("ServiceUnavailable"));
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithInvalidJson_ReturnsExternalServiceError()
    {
        const string cityName = "Berlin";
        var content = new StringContent("invalid json", System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetCityCoordinatesByCityName(cityName);
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<CityCoordinates>>());
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithNullResults_ReturnsNotFound()
    {
        const string cityName = "Berlin";
        var responseDto = new OpenMeteoCityDtoWrapper();

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetCityCoordinatesByCityName(cityName);
        
        Assert.That(result, Is.InstanceOf<NotFound<CityCoordinates>>());
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_EscapesCityNameProperly()
    {
        const string cityName = "São Paulo";
        var responseDto = new OpenMeteoCityDtoWrapper
        {
            Results = [new OpenMeteoCityDto { Latitude = -23.55, Longitude = -46.63 }]
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetCityCoordinatesByCityName(cityName);
        
        Assert.That(result, Is.InstanceOf<Success<CityCoordinates>>());
        var url = _httpMessageHandlerMock.LastRequestUri;
        Assert.That(url, Contains.Substring(Uri.EscapeDataString(cityName)));
    }

    [Test]
    public async Task GetCityCoordinatesByCityName_WithMultipleResults_ReturnsFirstResult()
    {
        const string cityName = "Berlin";
        var responseDto = new OpenMeteoCityDtoWrapper
        {
            Results =
            [
                    new OpenMeteoCityDto { Latitude = 52.52, Longitude = 13.40 },
                    new OpenMeteoCityDto { Latitude = 40.71, Longitude = -74.01 }
            ]
        };

        var json = JsonSerializer.Serialize(responseDto);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };

        _httpMessageHandlerMock.SetResponse(response);
        
        var result = await _service.GetCityCoordinatesByCityName(cityName);
        
        Assert.That(result, Is.InstanceOf<Success<CityCoordinates>>());
        var successResult = result as Success<CityCoordinates>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(successResult.Data.Latitude, Is.EqualTo(52.52));
            Assert.That(successResult.Data.Longitude, Is.EqualTo(13.40));
        });
    }
}