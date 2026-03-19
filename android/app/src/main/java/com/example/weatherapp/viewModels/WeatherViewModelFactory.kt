package com.example.weatherapp.viewModels

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityGetAllRepository
import com.example.weatherapp.data.CitySelectRepository
import com.example.weatherapp.data.WeatherEntryGetCurrentRepository

class WeatherViewModelFactory(private val cityCreateRepository: CityCreateRepository,
                              private val cityGetAllRepository: CityGetAllRepository,
                              private val citySelectRepository: CitySelectRepository,
                              private val weatherEntryGetCurrentRepository: WeatherEntryGetCurrentRepository) : ViewModelProvider.Factory {
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        return if (modelClass.isAssignableFrom(WeatherViewModel::class.java)) {
            @Suppress("UNCHECKED_CAST")
            WeatherViewModel(cityCreateRepository, cityGetAllRepository, citySelectRepository, weatherEntryGetCurrentRepository) as T
        } else {
            throw IllegalArgumentException("Unknown ViewModel class")
        }
    }
}
