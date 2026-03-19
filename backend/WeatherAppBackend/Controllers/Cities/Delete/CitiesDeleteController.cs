using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Services.Cities.Delete;

namespace WeatherAppBackend.Controllers.Cities.Delete;

[ApiController]
[Route("api/cities")]
public class CitiesDeleteController(ICityDeleteService cityDeleteService) : ControllerBase
{
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var deleted = await cityDeleteService.Delete(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}