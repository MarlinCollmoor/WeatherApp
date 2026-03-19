package com.example.weatherapp.services
import retrofit2.Response
import retrofit2.http.*

interface CitySelectApiService {
    @PUT("api/cities/{id}/select")
    suspend fun selectCity(@Path("id") cityId: String): Response<Unit>
}
