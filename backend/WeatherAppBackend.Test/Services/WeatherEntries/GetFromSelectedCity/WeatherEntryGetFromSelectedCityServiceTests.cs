using Moq;
using WeatherAppBackend.Data.Cities.GetSelected;
using WeatherAppBackend.Data.WeatherEntries.Create;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.WeatherEntries.GetFromApiByCityCoordinates;
using WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Test.Services.WeatherEntries.GetFromSelectedCity;

[TestFixture]
public class WeatherEntryGetFromSelectedCityServiceTests
{
    private IWeatherEntryGetFromSelectedCityService _service;
    private Mock<ICityGetSelectedRepository> _mockCityRepository;
    private Mock<IWeatherEntryGetFromApiByCityCoordinatesService> _mockWeatherApiService;
    private Mock<IWeatherEntryCreateRepository> _mockWeatherEntryRepository;

    [SetUp]
    public void Setup()
    {
        _mockCityRepository = new Mock<ICityGetSelectedRepository>();
        _mockWeatherApiService = new Mock<IWeatherEntryGetFromApiByCityCoordinatesService>();
        _mockWeatherEntryRepository = new Mock<IWeatherEntryCreateRepository>();

        _service = new WeatherEntryGetFromSelectedCityService(
            _mockCityRepository.Object,
            _mockWeatherApiService.Object,
            _mockWeatherEntryRepository.Object);
    }

    [Test]
    public async Task GetFromSelectedCity_WithValidSetup_ReturnsSuccessWithWeatherEntry()
    {
        var cityId = Guid.NewGuid();
        var city = new City { Id = cityId, Name = "Berlin", Latitude = 52.52, Longitude = 13.40 };
        var weatherEntry = new WeatherEntry
        {
            Id = Guid.NewGuid(),
            CityId = cityId,
            TemperatureInCelsius = 15.0,
            HumidityInPercent = 70.0,
            WindSpeedInKilometersPerHour = 10.0,
            PrecipitationProbabilityInPercent = 20.0,
            RetrievedAtUtc = DateTime.UtcNow
        };

        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new Success<City>(city));

        _mockWeatherApiService.Setup(service => service.GetFromApiByCityCoordinates(city.Latitude, city.Longitude))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));

        _mockWeatherEntryRepository.Setup(repo => repo.Create(It.IsAny<WeatherEntry>()))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));
        
        var result = await _service.GetFromSelectedCity();
        
        Assert.That(result, Is.InstanceOf<Success<WeatherEntry>>());
        var successResult = result as Success<WeatherEntry>;
        Assert.That(successResult, Is.Not.Null);
        Assert.That(successResult.Data, Is.Not.Null);
        Assert.Multiple(() =>
        {
            Assert.That(successResult.Data.CityId, Is.EqualTo(cityId));
            Assert.That(successResult.Data.TemperatureInCelsius, Is.EqualTo(15.0));
        });

        _mockCityRepository.Verify(repo => repo.GetSelected(), Times.Once);
        _mockWeatherApiService.Verify(service => service.GetFromApiByCityCoordinates(52.52, 13.40), Times.Once);
        _mockWeatherEntryRepository.Verify(repo => repo.Create(It.IsAny<WeatherEntry>()), Times.Once);
    }

    [Test]
    public async Task GetFromSelectedCity_WithNoCitySelected_ReturnsNotFound()
    {
        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new NotFound<City>("No city is currently selected"));
        
        var result = await _service.GetFromSelectedCity();
        
        Assert.That(result, Is.InstanceOf<NotFound<WeatherEntry>>());
        var notFoundResult = result as NotFound<WeatherEntry>;
        Assert.That(notFoundResult, Is.Not.Null);
        Assert.That(notFoundResult.Message, Contains.Substring("No city is currently selected"));

        _mockWeatherApiService.Verify(service => service.GetFromApiByCityCoordinates(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
    }

    [Test]
    public async Task GetFromSelectedCity_WhenCityRepositoryFails_ReturnsInternalError()
    {
        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new InternalError<City>("Database connection failed"));
        
        var result = await _service.GetFromSelectedCity();
        
        Assert.That(result, Is.InstanceOf<InternalError<WeatherEntry>>());
    }

    [Test]
    public async Task GetFromSelectedCity_WhenApiCallFails_ReturnsExternalServiceError()
    {
        var cityId = Guid.NewGuid();
        var city = new City { Id = cityId, Name = "Berlin", Latitude = 52.52, Longitude = 13.40 };

        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new Success<City>(city));

        _mockWeatherApiService.Setup(service => service.GetFromApiByCityCoordinates(city.Latitude, city.Longitude))
            .ReturnsAsync(new ExternalServiceError<WeatherEntry>("API is unavailable"));
        
        var result = await _service.GetFromSelectedCity();
        
        Assert.That(result, Is.InstanceOf<ExternalServiceError<WeatherEntry>>());
        var errorResult = result as ExternalServiceError<WeatherEntry>;
        Assert.That(errorResult, Is.Not.Null);
        Assert.That(errorResult.Message, Contains.Substring("API is unavailable"));

        _mockWeatherEntryRepository.Verify(repo => repo.Create(It.IsAny<WeatherEntry>()), Times.Never);
    }

    [Test]
    public async Task GetFromSelectedCity_WhenCreateRepositoryFails_ReturnsInternalError()
    {
        var cityId = Guid.NewGuid();
        var city = new City { Id = cityId, Name = "Berlin", Latitude = 52.52, Longitude = 13.40 };
        var weatherEntry = new WeatherEntry
        {
            TemperatureInCelsius = 15.0,
            HumidityInPercent = 70.0,
            WindSpeedInKilometersPerHour = 10.0,
            PrecipitationProbabilityInPercent = 20.0
        };

        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new Success<City>(city));

        _mockWeatherApiService.Setup(service => service.GetFromApiByCityCoordinates(city.Latitude, city.Longitude))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));

        _mockWeatherEntryRepository.Setup(repo => repo.Create(It.IsAny<WeatherEntry>()))
            .ReturnsAsync(new InternalError<WeatherEntry>("Database error"));
        
        var result = await _service.GetFromSelectedCity();
        
        Assert.That(result, Is.InstanceOf<InternalError<WeatherEntry>>());
    }

    [Test]
    public async Task GetFromSelectedCity_SetsCityIdOnWeatherEntry()
    {
        var cityId = Guid.NewGuid();
        var city = new City { Id = cityId, Name = "Berlin", Latitude = 52.52, Longitude = 13.40 };
        var weatherEntry = new WeatherEntry
        {
            TemperatureInCelsius = 15.0,
            HumidityInPercent = 70.0,
            WindSpeedInKilometersPerHour = 10.0,
            PrecipitationProbabilityInPercent = 20.0
        };

        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new Success<City>(city));

        _mockWeatherApiService.Setup(service => service.GetFromApiByCityCoordinates(city.Latitude, city.Longitude))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));

        var capturedWeatherEntry = new WeatherEntry();
        _mockWeatherEntryRepository.Setup(repo => repo.Create(It.IsAny<WeatherEntry>()))
            .Callback<WeatherEntry>(entry => capturedWeatherEntry = entry)
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));
        
        await _service.GetFromSelectedCity();
        
        Assert.That(capturedWeatherEntry.CityId, Is.EqualTo(cityId));
    }

    [Test]
    public async Task GetFromSelectedCity_PassesCorrectCoordinatesToApiService()
    {
        var city = new City { Id = Guid.NewGuid(), Name = "Berlin", Latitude = 52.52, Longitude = 13.40 };
        var weatherEntry = new WeatherEntry
        {
            TemperatureInCelsius = 15.0,
            HumidityInPercent = 70.0,
            WindSpeedInKilometersPerHour = 10.0,
            PrecipitationProbabilityInPercent = 20.0
        };

        _mockCityRepository.Setup(repo => repo.GetSelected())
            .ReturnsAsync(new Success<City>(city));

        _mockWeatherApiService.Setup(service => service.GetFromApiByCityCoordinates(It.IsAny<double>(), It.IsAny<double>()))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));

        _mockWeatherEntryRepository.Setup(repo => repo.Create(It.IsAny<WeatherEntry>()))
            .ReturnsAsync(new Success<WeatherEntry>(weatherEntry));
        
        await _service.GetFromSelectedCity();
        
        _mockWeatherApiService.Verify(service => service.GetFromApiByCityCoordinates(52.52, 13.40), Times.Once);
    }
}