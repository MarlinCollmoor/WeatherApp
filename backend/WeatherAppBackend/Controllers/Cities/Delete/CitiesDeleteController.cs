using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Controllers.Extensions;
using WeatherAppBackend.Services.Cities.Delete;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Controllers.Cities.Delete;

[ApiController]
[Route("api/cities")]
public class CitiesDeleteController(ICityDeleteService cityDeleteService) : ControllerBase
{
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        var result = await cityDeleteService.Delete(id);
        
        return result switch
        {
            Success<bool> => NoContent(),
            NotFound<bool> notFound => NotFound(new { message = notFound.Message }),
            InternalError<bool> internalError => StatusCode(StatusCodes.Status500InternalServerError, new { message = internalError.Message }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = "Unknown error occurred" })
        };
    }
}