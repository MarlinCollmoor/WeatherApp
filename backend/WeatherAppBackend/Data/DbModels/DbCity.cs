namespace WeatherAppBackend.Data.DbModels;

public class DbCity
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool IsSelected { get; set; }
    
    public virtual DbWeatherEntry? WeatherEntry { get; set; }
}