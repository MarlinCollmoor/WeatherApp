package com.example.weatherapp.viewModels

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.weatherapp.models.City
import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityDeleteRepository
import com.example.weatherapp.data.CityGetAllRepository
import com.example.weatherapp.data.CitySelectRepository
import com.example.weatherapp.data.WeatherEntryGetCurrentRepository
import com.example.weatherapp.data.models.WeatherEntry
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlin.onFailure

data class WeatherUiState(
    val cities: List<City> = emptyList(),
    val currentWeather: WeatherEntry? = null,
    val selectedCity: City? = null,
    val isLoading: Boolean = false,
    val error: String? = null,
    val showAddCityDialog: Boolean = false,
    val cityToDelete: City? = null
)

class WeatherViewModel(private val cityCreateRepository: CityCreateRepository,
                       private val cityGetAllRepository: CityGetAllRepository,
                       private val citySelectRepository: CitySelectRepository,
                       private val weatherEntryGetCurrentRepository: WeatherEntryGetCurrentRepository,
                       private val cityDeleteRepository: CityDeleteRepository
) : ViewModel() {
    private val _uiState = MutableStateFlow(WeatherUiState())
    val uiState: StateFlow<WeatherUiState> = _uiState

    init {
        getAllCities()
        getCurrentWeather()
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
                selectCity(createdCity)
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
                val selectedCity = cities.find { it.isSelected }
                _uiState.value = _uiState.value.copy(
                    selectedCity = selectedCity,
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
                getCurrentWeather()
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Auswählen der Stadt: ${exception.message}"
                )
            }
        }
    }

    fun getCurrentWeather() {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val result = weatherEntryGetCurrentRepository.getCurrentWeather()
            result.onSuccess { weatherEntry ->
                _uiState.value = _uiState.value.copy(
                    currentWeather = weatherEntry,
                    isLoading = false,
                    error = null
                )
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Laden des aktuellen Wetters. Fehler: ${exception.message}"
                )
            }
        }
    }

    fun deleteCity(cityId: String) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val result = cityDeleteRepository.deleteCity(cityId)
            result.onSuccess {
                val cities = _uiState.value.cities.filter { it.id != cityId }
                var selectedCity = _uiState.value.selectedCity
                var currentWeather = _uiState.value.currentWeather

                if (selectedCity?.id == cityId) {
                    currentWeather = null
                    selectedCity = null
                }
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    currentWeather = currentWeather,
                    cities = cities,
                    selectedCity = selectedCity
                )
            }
            result.onFailure { exception ->
                _uiState.value = _uiState.value.copy(
                    isLoading = false,
                    error = "Fehler beim Löschen der Stadt: ${exception.message}"
                )
            }
        }
    }

    fun openAddCityDialog() {
        _uiState.value = _uiState.value.copy(
            showAddCityDialog = true
        )
    }

    fun closeAddCityDialog() {
        _uiState.value = _uiState.value.copy(
            showAddCityDialog = false
        )
    }

    fun selectCityToDelete(city: City) {
        _uiState.value = _uiState.value.copy(
            cityToDelete = city
        )
    }

    fun deselectCityToDelete() {
        _uiState.value = _uiState.value.copy(
            cityToDelete = null
        )
    }

    fun clearError() {
        _uiState.value = _uiState.value.copy(error = null)
    }
}
