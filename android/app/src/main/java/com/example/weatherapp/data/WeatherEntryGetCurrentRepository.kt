package com.example.weatherapp.data

import com.example.weatherapp.data.models.WeatherEntry
import com.example.weatherapp.services.WeatherEntryGetCurrentApiService

class WeatherEntryGetCurrentRepository(private val apiService: WeatherEntryGetCurrentApiService) {
    suspend fun getCurrentWeather(): Result<WeatherEntry?> = try {
        val response = apiService.getCurrent()
        if (response.isSuccessful) {
            Result.success(response.body())
        } else {
            Result.failure(Exception("Error: ${response.code()} ${response.message()}"))
        }
    } catch (e: Exception) {
        Result.failure(e)
    }
}