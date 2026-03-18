namespace WeatherAppBackend.Services.Cities.Delete;

public interface ICityDeleteService
{
    Task<bool> Delete(Guid id);
}