package com.example.weatherapp.ui.screen

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.Add
import androidx.compose.material.icons.filled.Close
import androidx.compose.material.icons.filled.Delete
import androidx.compose.material.icons.filled.ExpandLess
import androidx.compose.material.icons.filled.ExpandMore
import androidx.compose.material.icons.filled.Refresh
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.runtime.getValue
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import com.example.weatherapp.data.models.WeatherEntry
import com.example.weatherapp.models.City
import com.example.weatherapp.viewModels.WeatherViewModel
import java.time.format.DateTimeFormatter
import java.util.Locale

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun WeatherScreen(
    viewModel: WeatherViewModel
) {
    val uiState by viewModel.uiState.collectAsStateWithLifecycle()

    Scaffold (
        topBar = {
            TopAppBar(
                title = { Text("Wetter-App") },
                actions = {
                    IconButton(onClick = { viewModel.getCurrentWeather() }) {
                        Icon(
                            imageVector = Icons.Default.Refresh,
                            contentDescription = "Aktualisieren"
                        )
                    }
                }
            )
        }
    ){ paddingValues ->
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(paddingValues)
                .verticalScroll(rememberScrollState())
                .padding(16.dp)
        ) {
            if (uiState.error != null) {
                ErrorCard(
                    error = uiState.error!!,
                    onDismiss = { viewModel.clearError() }
                )
                Spacer(modifier = Modifier.height(16.dp))
            }

            if (uiState.isLoading) {
                LoadingCard()
                Spacer(modifier = Modifier.height(16.dp))
            }

            if (uiState.cities.isNotEmpty()) {
                CityDropdown(
                    cities = uiState.cities,
                    selectedCity = uiState.selectedCity,
                    onCitySelected = { viewModel.selectCity(it) }
                )
                Spacer(modifier = Modifier.height(16.dp))
            }

            if (uiState.currentWeather != null && uiState.selectedCity != null) {
                WeatherCard(weatherEntry = uiState.currentWeather!!, selectedCity = uiState.selectedCity!!)
                Spacer(modifier = Modifier.height(16.dp))
            }

            if (uiState.cities.isNotEmpty()) {
                Text(
                    text = "Meine Städte",
                    style = MaterialTheme.typography.titleMedium,
                    fontWeight = FontWeight.Bold
                )
                Spacer(modifier = Modifier.height(8.dp))

                uiState.cities.forEach { city ->
                    CityManagementItem(
                        city = city,
                        onDelete = { viewModel.selectCityToDelete(city) }
                    )
                    Spacer(modifier = Modifier.height(8.dp))
                }
            }

            Spacer(modifier = Modifier.height(16.dp))

            Button(
                onClick = { viewModel.openAddCityDialog() },
                modifier = Modifier.fillMaxWidth(),
                colors = ButtonDefaults.buttonColors(
                    containerColor = MaterialTheme.colorScheme.primary
                )
            ) {
                Icon(
                    imageVector = Icons.Default.Add,
                    contentDescription = "Stadt hinzufügen",
                    modifier = Modifier.size(20.dp)
                )
                Spacer(modifier = Modifier.width(8.dp))
                Text("Stadt hinzufügen")
            }
        }
    }

    if (uiState.showAddCityDialog) {
        AddCityDialog(
            onDismiss = { viewModel.closeAddCityDialog() },
            onAddCity = { name ->
                viewModel.addCity(name)
                viewModel.closeAddCityDialog()
            },
            isLoading = false
        )
    }

    if (uiState.cityToDelete != null) {
        DeleteCityDialog(
            cityName = uiState.cityToDelete!!.name,
            onDismiss = { viewModel.deselectCityToDelete() },
            onConfirm = {
                viewModel.deleteCity(uiState.cityToDelete!!.id)
                viewModel.deselectCityToDelete()
            },
            isLoading = false
        )
    }
}

@Composable
private fun WeatherCard(weatherEntry: WeatherEntry, selectedCity: City) {
    val locale = Locale.GERMANY
    val formatter = DateTimeFormatter.ofLocalizedTime(java.time.format.FormatStyle.MEDIUM).withLocale(locale)
    val retrievedTime = try {
        val instant = java.time.Instant.parse(weatherEntry.retrievedAtUtc)
        val localDateTime = java.time.LocalDateTime.ofInstant(
            instant,
            java.time.ZoneId.systemDefault()
        )
        localDateTime.format(formatter)
    } catch (e: Exception) {
        "Unbekannt"
    }

    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.primaryContainer
        ),
        elevation = CardDefaults.cardElevation(defaultElevation = 4.dp)
    ) {
        Column(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp)
        ) {
            Text(
                text = selectedCity.name,
                style = MaterialTheme.typography.headlineSmall,
                fontWeight = FontWeight.Bold
            )
            Spacer(modifier = Modifier.height(12.dp))

            WeatherRow(
                label = "Temperatur",
                value = String.format(locale, "%.1f °C", weatherEntry.temperatureInCelsius)
            )
            WeatherRow(
                label = "Luftfeuchtigkeit",
                value = String.format(locale, "%.1f %%", weatherEntry.humidityInPercent)
            )
            WeatherRow(
                label = "Regenwahrscheinlichkeit",
                value = String.format(locale, "%.1f %%", weatherEntry.precipitationProbabilityInPercent)
            )
            WeatherRow(
                label = "Windgeschwindigkeit",
                value = String.format(locale, "%.1f km/h", weatherEntry.windSpeedInKilometersPerHour)
            )

            Spacer(modifier = Modifier.height(12.dp))
            Text(
                text = "Daten von: $retrievedTime",
                style = MaterialTheme.typography.bodySmall,
                color = MaterialTheme.colorScheme.onPrimaryContainer.copy(alpha = 0.7f)
            )
        }
    }
}

@Composable
private fun WeatherRow(label: String, value: String) {
    Row(
        modifier = Modifier
            .fillMaxWidth()
            .padding(vertical = 6.dp),
        horizontalArrangement = Arrangement.SpaceBetween,
        verticalAlignment = Alignment.CenterVertically
    ) {
        Text(
            text = label,
            style = MaterialTheme.typography.bodyMedium,
            color = MaterialTheme.colorScheme.onPrimaryContainer
        )
        Text(
            text = value,
            style = MaterialTheme.typography.bodyMedium,
            fontWeight = FontWeight.SemiBold,
            color = MaterialTheme.colorScheme.onPrimaryContainer
        )
    }
}

@Composable
private fun CityDropdown(
    cities: List<City>,
    selectedCity: City?,
    onCitySelected: (City) -> Unit
) {
    val expanded = remember { androidx.compose.runtime.mutableStateOf(false) }

    Box {
        OutlinedButton(
            onClick = { expanded.value = !expanded.value },
            modifier = Modifier.fillMaxWidth(),
            shape = MaterialTheme.shapes.medium
        ) {
            Text(
                text = selectedCity?.name ?: "Stadt auswählen",
                modifier = Modifier.weight(1f),
                textAlign = androidx.compose.ui.text.style.TextAlign.Start
            )
            Icon(
                imageVector = if (expanded.value) Icons.Default.ExpandLess else Icons.Default.ExpandMore,
                contentDescription = "Dropdown"
            )
        }

        if (expanded.value) {
            DropdownMenu(
                expanded = expanded.value,
                onDismissRequest = { expanded.value = false },
                modifier = Modifier.fillMaxWidth()
            ) {
                cities.forEach { city ->
                    DropdownMenuItem(
                        text = { Text(city.name) },
                        onClick = {
                            onCitySelected(city)
                            expanded.value = false
                        }
                    )
                }
            }
        }
    }
}

@Composable
private fun CityManagementItem(
    city: City,
    onDelete: () -> Unit
) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.surface
        ),
        elevation = CardDefaults.cardElevation(defaultElevation = 2.dp)
    ) {
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(12.dp),
            horizontalArrangement = Arrangement.SpaceBetween,
            verticalAlignment = Alignment.CenterVertically
        ) {
            Column(modifier = Modifier.weight(1f)) {
                Text(
                    text = city.name,
                    style = MaterialTheme.typography.bodyLarge,
                    fontWeight = FontWeight.SemiBold
                )
                Text(
                    text = "${city.latitude}, ${city.longitude}",
                    style = MaterialTheme.typography.bodySmall,
                    color = MaterialTheme.colorScheme.onSurfaceVariant
                )
            }
            IconButton(onClick = onDelete) {
                Icon(
                    imageVector = Icons.Default.Delete,
                    contentDescription = "Stadt löschen",
                    tint = MaterialTheme.colorScheme.error
                )
            }
        }
    }
}

@Composable
private fun LoadingCard() {
    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.surfaceVariant
        )
    ) {
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            horizontalArrangement = Arrangement.Center,
            verticalAlignment = Alignment.CenterVertically
        ) {
            CircularProgressIndicator(
                modifier = Modifier.size(24.dp),
                strokeWidth = 2.dp
            )
            Spacer(modifier = Modifier.width(12.dp))
            Text("Laden...")
        }
    }
}

@Composable
private fun ErrorCard(
    error: String,
    onDismiss: () -> Unit
) {
    Card(
        modifier = Modifier.fillMaxWidth(),
        colors = CardDefaults.cardColors(
            containerColor = MaterialTheme.colorScheme.errorContainer
        ),
        elevation = CardDefaults.cardElevation(defaultElevation = 4.dp)
    ) {
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(16.dp),
            horizontalArrangement = Arrangement.SpaceBetween,
            verticalAlignment = Alignment.CenterVertically
        ) {
            Column(modifier = Modifier.weight(1f)) {
                Text(
                    text = "Fehler",
                    style = MaterialTheme.typography.titleSmall,
                    fontWeight = FontWeight.Bold,
                    color = MaterialTheme.colorScheme.error
                )
                Spacer(modifier = Modifier.height(4.dp))
                Text(
                    text = error,
                    style = MaterialTheme.typography.bodySmall,
                    color = MaterialTheme.colorScheme.onErrorContainer
                )
            }
            IconButton(onClick = onDismiss) {
                Icon(
                    imageVector = Icons.Default.Close,
                    contentDescription = "Schließen",
                    tint = MaterialTheme.colorScheme.error
                )
            }
        }
    }
}
