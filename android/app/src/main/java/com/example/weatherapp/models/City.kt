package com.example.weatherapp.models

import com.example.weatherapp.data.models.WeatherEntry
import java.util.UUID

data class City(
    val id: String = UUID.randomUUID().toString(),
    val name: String,
    val latitude: Double = 0.0,
    val longitude: Double = 0.0,
    val isSelected: Boolean = false,
    val weatherEntry: WeatherEntry? = null
)
