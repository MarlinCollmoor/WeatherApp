package com.example.weatherapp.data

import com.example.weatherapp.services.CityDeleteApiService

class CityDeleteRepository(private val apiService: CityDeleteApiService) {
    suspend fun deleteCity(cityId: String): Result<Unit> = try {
        val response = apiService.deleteCity(cityId)
        if (response.isSuccessful) {
            Result.success(Unit)
        } else {
            Result.failure(Exception("Error: ${response.code()} ${response.message()}"))
        }
    } catch (e: Exception) {
        Result.failure(e)
    }
}