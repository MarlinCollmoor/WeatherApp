using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.Cities.Create;

namespace WeatherAppBackend.Controllers.Cities.Create
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesCreateController(ICityCreateService cityCreateService) : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] City dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Name)) return BadRequest("Name is required.");

            var city = await cityCreateService.Create(new City
            { 
                Name = dto.Name
            });

            return Ok(city);
        }
    }
}