using WeatherAppBackend.Shared;

namespace WeatherAppBackend.Data.Cities.Delete;

public interface ICityDeleteRepository
{
    Task<Result<bool>> Delete(Guid id);
}