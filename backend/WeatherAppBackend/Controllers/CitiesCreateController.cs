using Microsoft.AspNetCore.Mvc;
using WeatherAppBackend.Models;
using WeatherAppBackend.Services.Cities.Create;

namespace WeatherAppBackend.Controllers
{
    [ApiController]
    [Route("api/cities")]
    public class CitiesCreateController(ICityCreateService cityCreateService) : ControllerBase
    {
        public class CreateCityDto { public string Name { get; set; } = null!; }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateCityDto dto)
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