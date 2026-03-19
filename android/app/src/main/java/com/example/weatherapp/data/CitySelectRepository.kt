package com.example.weatherapp.data

import com.example.weatherapp.services.CitySelectApiService

class CitySelectRepository(private val apiService: CitySelectApiService) {
    suspend fun selectCity(cityId: String): Result<Unit> = try {
        val response = apiService.selectCity(cityId)
        if (response.isSuccessful) {
            Result.success(Unit)
        } else {
            Result.failure(Exception("Error: ${response.code()} ${response.message()}"))
        }
    } catch (e: Exception) {
        Result.failure(e)
    }
}