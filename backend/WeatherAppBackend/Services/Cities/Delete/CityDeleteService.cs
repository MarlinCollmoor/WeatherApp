using WeatherAppBackend.Data.Cities.Delete;

namespace WeatherAppBackend.Services.Cities.Delete;

public class CityDeleteService(ICityDeleteRepository cityDeleteRepository) : ICityDeleteService
{
    public async Task<bool> Delete(Guid id)
    {
        return await cityDeleteRepository.Delete(id);
    }
}