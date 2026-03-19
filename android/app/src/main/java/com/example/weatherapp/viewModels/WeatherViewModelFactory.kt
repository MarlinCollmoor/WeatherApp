package com.example.weatherapp.viewModels

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityGetAllRepository

class WeatherViewModelFactory(private val cityCreateRepository: CityCreateRepository, private val cityGetAllRepository: CityGetAllRepository) : ViewModelProvider.Factory {
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        return if (modelClass.isAssignableFrom(WeatherViewModel::class.java)) {
            @Suppress("UNCHECKED_CAST")
            WeatherViewModel(cityCreateRepository, cityGetAllRepository) as T
        } else {
            throw IllegalArgumentException("Unknown ViewModel class")
        }
    }
}
