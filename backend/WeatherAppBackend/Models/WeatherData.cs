namespace WeatherAppBackend.Models
{
    public class WeatherData
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid CityId { get; set; }
        public City? City { get; set; }
        public double? TemperatureInCelsius { get; set; }
        public double? WindSpeedInKilometersPerHour { get; set; }
        public double? HumidityInPercent { get; set; }
        public double? PrecipitationProbabilityInPercent { get; set; }
        public DateTime RetrievedAtUtc { get; set; } = DateTime.UtcNow;
    }
}