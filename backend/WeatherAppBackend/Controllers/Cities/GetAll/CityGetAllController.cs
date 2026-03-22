using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Controllers.Extensions;
using WeatherAppBackend.Services.Cities.GetAll;

namespace WeatherAppBackend.Controllers.Cities.GetAll;

[ApiController]
[Route("api/cities")]
public class CityGetAllController(ICityGetAllService cityGetAllService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAll()
    {
        var result = await cityGetAllService.GetAll();
        return result.ToHttpResponse();
    }
}