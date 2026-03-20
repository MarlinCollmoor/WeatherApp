using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Controllers.Extensions;
using WeatherAppBackend.Services.WeatherEntries.GetFromSelectedCity;

namespace WeatherAppBackend.Controllers.WeatherEntries;

[ApiController]
[Route("api/[controller]")]
public class WeatherEntriesController(IWeatherEntryGetFromSelectedCityService weatherEntryGetFromSelectedCityService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCurrent()
    {
        var result = await weatherEntryGetFromSelectedCityService.GetFromSelectedCity();
        return result.ToHttpResponse();
    }
}