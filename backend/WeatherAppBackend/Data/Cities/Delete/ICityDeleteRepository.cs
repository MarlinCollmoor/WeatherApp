namespace WeatherAppBackend.Data.Cities.Delete;

public interface ICityDeleteRepository
{
    Task<bool> Delete(Guid id);
}