using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Services.Cities.Delete;

public interface ICityDeleteService
{
    Task<Result<bool>> Delete(Guid id);
}