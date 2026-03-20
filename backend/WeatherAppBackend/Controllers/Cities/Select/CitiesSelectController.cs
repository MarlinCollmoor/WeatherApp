using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Controllers.Extensions;
using WeatherAppBackend.Services.Cities.Select;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Controllers.Cities.Select;

[ApiController]
[Route("api/cities")]
public class CitiesSelectController(ICitySelectService citySelectService) : ControllerBase
{
    [HttpPut("{id:guid}/select")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Select([FromRoute] Guid id)
    {
        var result = await citySelectService.Select(id);
        
        return result switch
        {
            Success<Models.City> => NoContent(),
            NotFound<Models.City> notFound => NotFound(new { message = notFound.Message }),
            InternalError<Models.City> internalError => StatusCode(StatusCodes.Status500InternalServerError, new { message = internalError.Message }),
            _ => StatusCode(StatusCodes.Status500InternalServerError, new { message = "Unknown error occurred" })
        };
    }
}