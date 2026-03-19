package com.example.weatherapp.viewModels

import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.weatherapp.data.models.City
import com.example.weatherapp.data.CityCreateRepository
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.launch
import kotlin.onFailure

data class WeatherUiState(
    val isLoading: Boolean = false,
    val error: String? = null
)

class WeatherViewModel(private val repository: CityCreateRepository) : ViewModel() {
    private val _uiState = MutableStateFlow(WeatherUiState())
    val uiState: StateFlow<WeatherUiState> = _uiState

    fun addCity(name: String) {
        viewModelScope.launch {
            _uiState.value = _uiState.value.copy(isLoading = true, error = null)
            val newCity = City(name = name)
            val result = repository.createCity(newCity)
            result.onSuccess {
                _uiState.value = _uiState.value.copy(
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

    fun clearError() {
        _uiState.value = _uiState.value.copy(error = null)
    }
}
