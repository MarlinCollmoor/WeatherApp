package com.example.weatherapp.viewModels

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.weatherapp.models.City
import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityGetAllRepository
import com.example.weatherapp.data.CitySelectRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlin.onFailure

data class WeatherUiState(
    val cities: List<City> = emptyList(),
    val selectedCity: City? = null,
    val isLoading: Boolean = false,
    val error: String? = null
)

class WeatherViewModel(private val cityCreateRepository: CityCreateRepository, private val cityGetAllRepository: CityGetAllRepository, private val citySelectRepository: CitySelectRepository) : ViewModel() {
    private val _uiState = MutableStateFlow(WeatherUiState())
    val uiState: StateFlow<WeatherUiState> = _uiState

    init {
        getAllCities()
    }

    fun addCity(name: String) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val newCity = City(name = name)
            val result = cityCreateRepository.createCity(newCity)
            result.onSuccess { createdCity ->
                _uiState.value = _uiState.value.copy(
                    cities = _uiState.value.cities + createdCity,
                    isLoading = false,
                    error = null
                )
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Hinzufügen der Stadt: ${exception.message}"
                )
            }
        }
    }

    fun getAllCities() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val result = cityGetAllRepository.getAllCities()
            result.onSuccess { cities ->
                _uiState.value = _uiState.value.copy(
                    cities = cities,
                    isLoading = false,
                    error = null
                )
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Laden der Städte. Fehler: ${exception.message}"
                )
            }
        }
    }

    fun selectCity(city: City) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val result = citySelectRepository.selectCity(city.id)
            result.onSuccess {
                val selectedCity = _uiState.value.cities.find { it.id == city.id }
                _uiState.value = _uiState.value.copy(
                    selectedCity = selectedCity,
                    isLoading = false
                )
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Auswählen der Stadt: ${exception.message}"
                )
            }
        }
    }

    fun clearError() {
        _uiState.value = _uiState.value.copy(error = null)
    }
}
