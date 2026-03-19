using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Services.Cities.GetAll;

namespace WeatherAppBackend.Controllers.Cities;

[ApiController]
[Route("api/cities")]
public class CitiesGetAllController(ICityGetAllService cityGetAllService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var cities = await cityGetAllService.GetAll();
        return Ok(cities);
    }
}