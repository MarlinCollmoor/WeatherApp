package com.example.weatherapp.services
import retrofit2.Response
import retrofit2.http.*

interface CityDeleteApiService {
    @DELETE("api/city/{id}")
    suspend fun deleteCity(@Path("id") cityId: String): Response<Unit>
}
