using WeatherAppBackend.Data.Cities.Delete;
using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Delete;

public class CityDeleteService(ICityDeleteRepository cityDeleteRepository) : ICityDeleteService
{
    public async Task<Result<bool>> Delete(Guid id)
    {
        return await cityDeleteRepository.Delete(id);
    }
}