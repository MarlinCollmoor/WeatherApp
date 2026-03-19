package com.example.weatherapp.data

import com.example.weatherapp.data.models.City
import com.example.weatherapp.services.CityGetAllApiService

class CityGetAllRepository(private val apiService: CityGetAllApiService) {
    suspend fun getAllCities(): Result<List<City>> = try {
        val response = apiService.getAllCities()
        if (response.isSuccessful) {
            Result.success(response.body() ?: emptyList())
        } else {
            Result.failure(Exception("Error: ${response.code()} ${response.message()}"))
        }
    } catch (e: Exception) {
        Result.failure(e)
    }
}