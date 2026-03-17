namespace WeatherAppBackend.Models
{
    public class City
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool IsSelected { get; set; }
        public List<WeatherData> WeatherEntries { get; set; } = new();
    }
}