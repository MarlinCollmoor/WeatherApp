using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Controllers.Extensions;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.Cities.Create;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Controllers.Cities.Create;

[ApiController]
[Route("api/cities")]
public class CitiesCreateController(ICityCreateService cityCreateService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] City dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            return BadRequest(new { message = "Name is required." });
        }

        var result = await cityCreateService.Create(new City { Name = dto.Name });
        return result.ToHttpResponse();
    }
}