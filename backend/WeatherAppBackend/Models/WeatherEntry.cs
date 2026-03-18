namespace WeatherAppBackend.Models
{
    public class WeatherEntry
    {
        public Guid Id { get; set; }
        public Guid CityId { get; set; }
        public City? City { get; set; }
        public double? TemperatureInCelsius { get; set; }
        public double? WindSpeedInKilometersPerHour { get; set; }
        public double? HumidityInPercent { get; set; }
        public double? PrecipitationProbabilityInPercent { get; set; }
        public DateTime RetrievedAtUtc { get; set; } = DateTime.UtcNow;
    }
}