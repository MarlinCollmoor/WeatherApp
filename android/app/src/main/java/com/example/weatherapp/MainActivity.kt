package com.example.weatherapp

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.setValue
import androidx.lifecycle.ViewModelProvider
import com.example.weatherapp.services.RetrofitClient
import com.example.weatherapp.data.CityCreateRepository
import com.example.weatherapp.data.CityGetAllRepository
import com.example.weatherapp.data.CitySelectRepository
import com.example.weatherapp.data.WeatherEntryGetCurrentRepository
import com.example.weatherapp.ui.screen.AddCityDialog
import com.example.weatherapp.ui.screen.WeatherScreen
import com.example.weatherapp.viewModels.WeatherViewModel
import com.example.weatherapp.viewModels.WeatherViewModelFactory
import com.example.weatherapp.ui.theme.WeatherAppTheme

class MainActivity : ComponentActivity() {
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        val cityCreateRepository = CityCreateRepository(RetrofitClient.cityCreateApiService)
        val cityGetAllRepository = CityGetAllRepository(RetrofitClient.cityGetAllApiService)
        val citySelectRepository = CitySelectRepository(RetrofitClient.citySelectApiService)
        val weatherEntryGetCurrentRepository =
            WeatherEntryGetCurrentRepository(RetrofitClient.weatherEntryGetCurrentApiService)
        val viewModel = ViewModelProvider(
            this,
            WeatherViewModelFactory(cityCreateRepository, cityGetAllRepository, citySelectRepository, weatherEntryGetCurrentRepository)
        )[WeatherViewModel::class.java]

        setContent {
            WeatherAppTheme {
                var showAddCityDialog by remember { mutableStateOf(false) }

                WeatherScreen(
                    viewModel = viewModel,
                    onAddCityClick = { showAddCityDialog = true },
                )

                if (showAddCityDialog) {
                    AddCityDialog(
                        onDismiss = { showAddCityDialog = false },
                        onAddCity = { name ->
                            viewModel.addCity(name)
                            showAddCityDialog = false
                        },
                        isLoading = false
                    )
                }
            }
        }
    }
}