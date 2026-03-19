package com.example.weatherapp.data.models

data class WeatherEntry(
    val id: String,
    val cityId: String,
    val temperatureInCelsius: Double,
    val windSpeedInKilometersPerHour: Double,
    val humidityInPercent: Double,
    val precipitationProbabilityInPercent: Double,
    val retrievedAtUtc: String
)
