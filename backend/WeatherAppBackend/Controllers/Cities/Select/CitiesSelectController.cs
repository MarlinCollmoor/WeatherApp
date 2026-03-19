using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Services.Cities.Select;

namespace WeatherAppBackend.Controllers.Cities.Select;

[ApiController]
[Route("api/cities")]
public class CitiesSelectController(ICitySelectService citySelectService) : ControllerBase
{
    [HttpPut("{id:guid}/select")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Select([FromRoute] Guid id)
    {
        var city = await citySelectService.Select(id);
        if (city == null) return NotFound();
        return NoContent();
    }
}