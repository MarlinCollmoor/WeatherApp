using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

namespace WeatherAppBackend.Controllers.WeatherEntries;

[ApiController]
[Route("api/[controller]")]
public class WeatherEntriesController(IWeatherEntryGetFromSelectedCityService weatherEntryGetFromSelectedCityService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCurrent()
    {
        var weatherEntry = await weatherEntryGetFromSelectedCityService.GetFromSelectedCity();
        return Ok(weatherEntry);
    }
}