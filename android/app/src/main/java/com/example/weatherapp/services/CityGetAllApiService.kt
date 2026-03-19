package com.example.weatherapp.services

import com.example.weatherapp.data.models.City
import retrofit2.Response
import retrofit2.http.*

interface CityGetAllApiService {
    @GET("api/cities")
    suspend fun getAllCities(): Response<List<City>>
}
