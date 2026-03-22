package com.example.weatherapp.services

import com.example.weatherapp.models.City
import retrofit2.Response
import retrofit2.http.*

interface CityCreateApiService {
    @POST("api/city")
    suspend fun createCity(@Body city: City): Response<City>
}
