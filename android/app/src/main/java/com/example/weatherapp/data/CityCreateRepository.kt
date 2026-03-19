package com.example.weatherapp.data

import com.example.weatherapp.data.models.City
import com.example.weatherapp.services.CityCreateApiService

class CityCreateRepository(private val apiService: CityCreateApiService) {
    suspend fun createCity(city: City): Result<City> = try {
        val response = apiService.createCity(city)
        if (response.isSuccessful) {
            Result.success(response.body() ?: city)
        } else {
            Result.failure(Exception("Error: ${response.code()} ${response.message()}"))
        }
    } catch (e: Exception) {
        Result.failure(e)
    }
}