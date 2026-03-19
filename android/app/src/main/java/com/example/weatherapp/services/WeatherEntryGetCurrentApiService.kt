package com.example.weatherapp.services

import com.example.weatherapp.data.models.WeatherEntry
import retrofit2.Response
import retrofit2.http.*

interface WeatherEntryGetCurrentApiService {
    @GET("api/weatherEntries")
    suspend fun getCurrent(): Response<WeatherEntry>
}
